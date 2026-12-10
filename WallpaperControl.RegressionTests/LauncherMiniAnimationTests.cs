extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static class LauncherMiniAnimationTests
{
    internal static void Run(Action<bool, string> check)
    {
        ActiveMainWindow(check);
        SequentialSwitches(check);
        check(App.LauncherMiniAnimation.Progress(-10) == 0 && App.LauncherMiniAnimation.Progress(180) == 1 && App.LauncherMiniAnimation.Progress(500) == 1, "Mini animation clamps endpoints and completes in 180 ms");
        float previous = 0;
        for (int time = 0; time <= 180; time++)
        {
            float value = App.LauncherMiniAnimation.Progress(time);
            if (value < previous) throw new Exception("Nonmonotonic animation");
            previous = value;
        }
        check(App.LauncherMiniAnimation.Progress(90) > .5f, "Opening zoom decelerates toward its final state");
        foreach (int dpi in new[] { 96, 144, 192 })
        {
            using var source = new Bitmap(200 * dpi / 96, 160 * dpi / 96);
            using (var graphics = Graphics.FromImage(source)) graphics.Clear(Color.Red);
            var target = new Rectangle(-320, 80, source.Width, source.Height);
            foreach (var origin in new[] { new Rectangle(-400, 400, 32, 32), new Rectangle(-300, -80, 48, 48), new Rectangle(160, 100, 32, 32), new Rectangle(-500, 140, 32, 32) })
            {
                check(App.LauncherMiniAnimation.Bounds(origin, target, 0) == origin && App.LauncherMiniAnimation.Bounds(origin, target, 1) == target, "Motion starts at the folder icon and ends exactly at the mini in every direction");
                using var start = App.LauncherMiniAnimation.Frame(source, 0, origin, target);
                using var middle = App.LauncherMiniAnimation.Frame(source, .5f, origin, target);
                using var end = App.LauncherMiniAnimation.Frame(source, 1, origin, target);
                var canvas = Rectangle.Union(origin, target);
                var center = App.LauncherMiniAnimation.Bounds(origin, target, .5f);
                check(start.Size == canvas.Size && middle.Size == canvas.Size && end.Size == canvas.Size, "Travel canvas covers both icon and mini at " + dpi + " DPI");
                check(start.GetPixel(origin.X - canvas.X, origin.Y - canvas.Y).A == 0 && middle.GetPixel(center.X + center.Width / 2 - canvas.X, center.Y + center.Height / 2 - canvas.Y).A > 100 && end.GetPixel(target.X - canvas.X, target.Y - canvas.Y).A == 255, "Travelling funnel fades in and arrives opaque at its exact target");
            }
            check(source.GetPixel(0, 0).ToArgb() == Color.Red.ToArgb(), "Animation never modifies its source snapshot");
        }
        foreach (bool dark in new[] { false, true })
        {
            using var fixture = LauncherPhase03ETests.Nested();
            var root = Window(fixture, dark);
            try
            {
                string stable = Raw(fixture);
                var chain = LauncherPhase03ETests.Cascade(fixture, root, 3);
                Field<System.Windows.Forms.Timer>(root, "miniGuard").Stop();
                check(chain.Skip(1).Select((surface, index) => chain[index].Bounds.Contains(Field<Rectangle>(surface, "miniAnimationOrigin"))).All(value => value), "Every nested mini originates inside its immediate parent folder, not the root or its final window center");
                var bounds = chain.Select(f => f.Bounds).ToArray();
                Until(() => chain.All(f => !Field<bool>(f, "miniOpening")));
                check(chain.Select(f => f.Bounds).SequenceEqual(bounds) && chain.All(f => Field<Bitmap?>(f, "miniAnimationBitmap") == null && Field<App.LauncherMiniAnimationSurface?>(f, "miniOpeningSurface") == null), "Nested opening finishes at exact bounds and releases snapshots in both themes");
                Invoke(root, "CloseMini");
                check(root.MiniForChecks == null && chain.Skip(1).All(f => f.IsDisposed), "Closing immediately removes all real mini windows and drop targets");
                var closing = Application.OpenForms.OfType<App.LauncherMiniClosingAnimation>().ToArray();
                check(closing.All(f => !f.Enabled && !f.AllowDrop && !f.ShowInTaskbar), "Closing visuals cannot receive input, drops or taskbar entries");
                Until(() => closing.All(f => f.IsDisposed));
                check(Raw(fixture) == stable, "Opening and reverse closing never persist widget or folder changes");

                // Reopen while closing, then dispose the owner before timers complete.
                chain = LauncherPhase03ETests.Cascade(fixture, root, 3);
                Invoke(root, "CloseMini");
                var oldVisuals = Application.OpenForms.OfType<App.LauncherMiniClosingAnimation>().ToArray();
                chain = LauncherPhase03ETests.Cascade(fixture, root, 2);
                root.Dispose();
                check(chain.All(f => f.IsDisposed) && oldVisuals.All(f => f.IsDisposed) && !Application.OpenForms.OfType<App.LauncherMiniAnimationSurface>().Any(), "Rapid reopen and owner disposal cancel every animation without orphan windows");
                check(Raw(fixture) == stable, "Rapid animation cancellation leaves confirmed data unchanged");
            }
            finally { root.Dispose(); }
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    private static void ActiveMainWindow(Action<bool,string> check)
    {
        using var fixture=LauncherPhase03ETests.Nested();
        using var root=Window(fixture);
        App.DesktopWidgetNative.AttachToDesktop(root,root.Location);
        using var main=new Form { Text="Synthetic main window",ClientSize=new(360,220),StartPosition=FormStartPosition.Manual,Location=new(600,180) };
        main.Show();main.Activate();Application.DoEvents();
        check(GetForegroundWindow()==main.Handle,"Synthetic main window is actually foreground before opening a desktop folder");
        var folder=fixture.Context.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().First();
        Click(root,folder.Id);
        var popup=root.MiniForChecks;
        check(popup!=null,"Folder accepts click while a same-thread main window is active");
        Until(()=>popup!.IsDisposed||!Field<bool>(popup,"miniOpening"));
        // Let the real dismissal guard run after the animation surface is destroyed.
        var clock=System.Diagnostics.Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds<250){Application.DoEvents();Thread.Sleep(1);}
        check(!popup!.IsDisposed&&root.MiniForChecks==popup,"Folder remains open after the animation with the main window active");
        check(GetForegroundWindow()==main.Handle,"Mini and its animation do not take focus from the active main window");
        var sibling=fixture.Context.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().Skip(1).First();
        Click(root,sibling.Id);
        Until(()=>root.MiniForChecks?.CurrentContainerId==sibling.Id);
        Until(()=>!Field<bool>(root.MiniForChecks!,"miniOpening"));
        check(GetForegroundWindow()==main.Handle,"Sequential close/open retains the active main window focus");
        Click(root,folder.Id);
        Until(()=>root.MiniForChecks?.CurrentContainerId==folder.Id);
        var parent=root.MiniForChecks!;
        var nested=folder.Content.Items.OfType<App.FolderLauncherItem>().First();
        Click(parent,nested.Id);
        Until(()=>parent.MiniForChecks!=null);
        Until(()=>!Field<bool>(parent.MiniForChecks!,"miniOpening"));
        check(!parent.IsDisposed&&parent.MiniForChecks!=null&&GetForegroundWindow()==main.Handle,"Nested mini opening also retains the active main window and full cascade");
        using var other=new Form {Text="Deliberate foreground switch",ClientSize=new(200,100)};
        other.Show();other.Activate();Application.DoEvents();
        Until(()=>root.MiniForChecks==null);
        check(GetForegroundWindow()==other.Handle,"Deliberate foreground changes still dismiss minis and are never reversed by the closing animation");
    }

    private static void SequentialSwitches(Action<bool,string> check)
    {
        using var fixture=LauncherPhase03ETests.Nested();
        using var root=Window(fixture);
        var folders=fixture.Context.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().ToArray();
        string stable=Raw(fixture);
        Invoke(root,"OpenMini",folders[0].Id);
        var original=root.MiniForChecks!;
        Invoke(original,"FinishMiniOpening");
        Invoke(root,"OpenMini",folders[1].Id);
        var visuals=Application.OpenForms.OfType<App.LauncherMiniClosingAnimation>().ToArray();
        if(SystemInformation.IsMenuAnimationEnabled)
            check(original.IsDisposed&&root.MiniForChecks==null&&Field<Guid?>(root,"pendingMiniOpen")==folders[1].Id&&visuals.Length>0,"Sibling selection disposes the first mini and waits for its entire closing animation");
        bool overlap=false;
        foreach(var visual in visuals)visual.Disposed+=(_,_)=>overlap|=root.MiniForChecks!=null;
        Until(()=>root.MiniForChecks?.CurrentContainerId==folders[1].Id);
        check(!overlap&&visuals.All(v=>v.IsDisposed),"The second mini is shown only after every old closing surface is gone");

        // No message pumping between these requests: only the last choice may open.
        Invoke(root,"OpenMini",folders[0].Id);
        Invoke(root,"OpenMini",folders[2].Id);
        Until(()=>root.MiniForChecks?.CurrentContainerId==folders[2].Id);
        check(Field<Guid?>(root,"pendingMiniOpen")==null,"Rapid sibling choices coalesce to the last selected folder");

        Invoke(root,"OpenMini",folders[1].Id);
        Invoke(root,"CloseDeepestMini");
        Until(()=>!Application.OpenForms.OfType<App.LauncherMiniClosingAnimation>().Any());
        Application.DoEvents();
        check(root.MiniForChecks==null&&Field<Guid?>(root,"pendingMiniOpen")==null,"Escape during the switch cancels the queued opening instead of opening it later");

        Invoke(root,"OpenMini",folders[0].Id);
        Until(()=>root.MiniForChecks!=null);
        Invoke(root,"OpenMini",folders[1].Id);
        Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,false,root.Handle);
        Until(()=>!Application.OpenForms.OfType<App.LauncherMiniClosingAnimation>().Any());
        check(root.MiniForChecks==null&&Field<Guid?>(root,"pendingMiniOpen")==null,"Outside click during the closing gap cancels the queued folder");
        check(Raw(fixture)==stable,"Sequential switches and cancellation never change confirmed folder data");

        Invoke(root,"OpenMini",folders[0].Id);
        Until(()=>root.MiniForChecks!=null);
        Invoke(root,"OpenMini",folders[1].Id);
        root.Dispose();
        check(!Application.OpenForms.OfType<App.LauncherMiniAnimationSurface>().Any()&&Field<Guid?>(root,"pendingMiniOpen")==null,"Owner disposal cancels pending switches and releases their timer and visuals");
    }
}
