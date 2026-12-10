extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
using Microsoft.Win32;

internal static class WindowsSessionTests
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, Private)!.GetValue(target)!;
    private static void Set(object target, string name, object value) => target.GetType().GetField(name, Private)!.SetValue(target, value);
    private static void Pump(Task task)
    {
        var watch = Stopwatch.StartNew();
        while (!task.IsCompleted)
        {
            Application.DoEvents(); Thread.Sleep(1);
            if (watch.ElapsedMilliseconds > 30000) throw new TimeoutException("Isolated Windows session fixture timed out.");
        }
        task.GetAwaiter().GetResult(); Application.DoEvents();
    }
    // Invoke only the fixture's WndProc. No native broadcast, shutdown API,
    // ExitWindowsEx, power service or real Windows session is involved.
    private static Message Dispatch(App.MainForm form, int id, int value, int flags = 0)
    {
        object[] arguments = [Message.Create(form.Handle, id, new IntPtr(value), new IntPtr(flags))];
        typeof(App.MainForm).GetMethod("WndProc", Private)!.Invoke(form, arguments);
        return (Message)arguments[0];
    }
    private sealed class Desktop : App.ILauncherDesktopHost
    {
        public void Show(Form window) { _ = window.Handle; }
        public bool Attach(Form window, Point point) { window.Location = point; return true; }
        public bool Keep(Form window) => true;
        public void Interact(Form window) { }
    }
    private sealed class Fixture : IDisposable
    {
        internal readonly string Key = App.LauncherAggregateContext.RegistryPrefix + Guid.NewGuid().ToString("N");
        internal readonly string Root = Path.Combine(Path.GetTempPath(), "WallpaperControl.LauncherIntegration-" + Guid.NewGuid().ToString("N"));
        internal readonly App.LauncherAggregateContext? Context;
        internal readonly App.WidgetManager Manager;
        internal readonly App.WallpaperStatistics Statistics;
        internal readonly App.MainForm Main;
        internal int Warnings;
        internal Fixture(bool launcher, bool failedStatistics = false)
        {
            Directory.CreateDirectory(Root);
            using (var key = Registry.CurrentUser.CreateSubKey(Key))
            {
                key.SetValue("LauncherWidgetConfiguration", JsonSerializer.Serialize(new App.LauncherSettings { Entries = [] }));
                key.SetValue("SessionSentinel", "unchanged");
            }
            if (launcher) Context = App.LauncherAggregateContext.CreateHostFixture(Key, Root, new Desktop());
            Manager = new(() => { }, registryPath: Key, launcherContext: Context, notesStore: new App.NotesStore(Path.Combine(Root, "notes.json")));
            Manager.Start(); Pump(Manager.LauncherReady);
            string path = Path.Combine(Root, "statistics.json");
            if (failedStatistics) File.WriteAllText(path, "{}");
            Statistics = new(storagePath: path);
            Main = new(Manager, new App.MainFormStatisticsIsolation(Root, Statistics, () => null, Warning: _ => Warnings++));
            _ = Main.Handle;
        }
        public void Dispose()
        {
            if (!Main.IsDisposed) Main.Dispose();
            if (Context != null) Pump(Context.StopAsync());
            Manager.Dispose(); Registry.CurrentUser.DeleteSubKeyTree(Key, false);
            // Keep the synthetic files in their private temp directory for inspection.
        }
    }
    internal static void Run(Action<bool, string> check)
    {
        if (Environment.GetEnvironmentVariable(StatisticsRegressionIsolation.InheritedHiveVariable) == null)
            throw new InvalidOperationException("Use --statistics-isolated-group for the process-local test HKCU.");
        foreach (bool launcher in new[] { false, true })
        foreach (bool tray in new[] { false, true }) OnSta(() => QueryCancelAndConfirm(check, launcher, tray));
        OnSta(() => StatisticsFailure(check));
        OnSta(() => VisitorQuery(check));
        OnSta(() => OrdinaryClose(check));
    }
    private static void OnSta(Action run)
    {
        // A confirmed WM_ENDSESSION ends WinForms' native thread context.
        // Each independent simulated Windows session therefore owns its STA.
        Exception? error = null;
        Thread thread = new(() =>
        {
            try
            {
                App.Localization.RefreshAvailableLanguages();
                using Control marshal = new(); _ = marshal.Handle;
                SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
                run();
            }
            catch (Exception ex) { error = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join();
        if (error != null) throw new InvalidOperationException("Windows session regression failed.", error);
    }
    private static void QueryCancelAndConfirm(Action<bool, string> check, bool launcher, bool tray)
    {
        using Fixture f = new(launcher);
        string prefix = $"Session {launcher}/{tray}: ";
        Set(f.Main, "closeToTrayEnabled", tray);
        Set(f.Main, "slideshowPaused", true);
        var intentionalCancel = new FormClosingEventArgs(CloseReason.WindowsShutDown, true);
        typeof(App.MainForm).GetMethod("OnFormClosing", Private)!.Invoke(f.Main, [intentionalCancel]);
        check(intentionalCancel.Cancel, prefix + "existing validation/owned-editor cancellation is not overridden");
        f.Statistics.RecordView("synthetic-seed");
        f.Statistics.RecordView("synthetic-pending");
        var statsBefore = File.ReadAllBytes(f.Statistics.StoragePath);
        // A pending in-memory update must only be saved after confirmed end.
        Field<Dictionary<string, int>>(f.Statistics, "wallpaperViewCounts")["synthetic-pending"] = 7;
        Set(f.Statistics, "dirty", true);
        var editor = Field<App.WidgetSettingsEditor>(f.Main, "widgetEditor");
        var session = Field<App.WidgetEditSession>(f.Main, "widgetEditSession");
        session.Begin(); var draft = f.Manager.Settings; draft.Visitor.FontSize = 17; session.Preview(draft);
        foreach (int flags in new[] { 0, 1, 0x40000000, unchecked((int)0x80000000) })
        {
            var queryTime = Stopwatch.StartNew();
            var query = Dispatch(f.Main, 0x0011, 0, flags);
            check(query.Result != IntPtr.Zero && queryTime.ElapsedMilliseconds < 1000, prefix + "query promptly accepts restart/logoff/critical/closeapp flags " + flags);
        }
        check(Field<Task?>(f.Main, "launcherCloseTask") == null && Field<Task?>(f.Main, "windowsSessionCloseTask") == null,
            prefix + "query schedules no local close or shutdown task");
        check(session.Active && session.IsDirty && File.ReadAllBytes(f.Statistics.StoragePath).SequenceEqual(statsBefore),
            prefix + "query preserves dirty draft and does not save/alter statistics");
        Dispatch(f.Main, 0x0016, 0);
        check(!f.Main.IsDisposed && !Field<bool>(f.Main, "windowsSessionEnding") && f.Context?.IsStopping != true,
            prefix + "cancelled Windows shutdown retains application, writer and session");
        TaskCompletionSource gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Guid committed = Guid.NewGuid();
        if (f.Context != null)
        {
            var write = f.Context.CreateWidgetAsync(f.Context.State.Version, committed, new Rectangle(0, 0, 1200, 900)); Pump(write);
            check(write.Result.Confirmed, prefix + "writer remains usable after cancelled shutdown");
            f.Context.TrackUiWork(gate.Task);
        }
        CloseReason? closedReason = null;
        f.Main.FormClosed += (_, e) => closedReason = e.CloseReason;
        Exception? duringDrain = null;
        using System.Windows.Forms.Timer probe = new() { Interval = 20 };
        probe.Tick += (_, _) =>
        {
            try
            {
                if (f.Context?.IsStopping != true) return;
                probe.Stop();
                var pending = Field<Task>(f.Main, "windowsSessionCloseTask");
                check(!pending.IsCompleted && !f.Main.IsDisposed, prefix + "confirmed end processes UI callbacks while waiting for tracked work");
                Dispatch(f.Main, 0x0016, 1);
                check(ReferenceEquals(pending, Field<Task>(f.Main, "windowsSessionCloseTask")), prefix + "reentrant confirmed notification reuses single cleanup task");
            }
            catch (Exception ex) { duringDrain = ex; }
            finally { if (f.Context?.IsStopping == true) gate.TrySetResult(); }
        };
        if (f.Context != null) probe.Start();
        SynchronizationContext.SetSynchronizationContext(null);
        Dispatch(f.Main, 0x0016, 1);
        if (duringDrain != null) throw duringDrain;
        var task = Field<Task>(f.Main, "windowsSessionCloseTask");
        check(task.IsCompleted, prefix + "confirmed notification returns only after persistence and drain complete");
        Pump(task);
        check(f.Main.IsDisposed && closedReason == CloseReason.WindowsShutDown, prefix + "confirmed end disposes as Windows shutdown, never hides to tray");
        var saved = new App.WallpaperStatistics(storagePath: f.Statistics.StoragePath); saved.Load();
        check(saved.ViewCounts.GetValueOrDefault("synthetic-pending") == 7 && saved.ViewCounts.GetValueOrDefault("synthetic-seed") == 1,
            prefix + "confirmed end safely persists pending statistics");
        check(App.WidgetSettings.Load(f.Key).Visitor.FontSize != 17 && f.Warnings == 0, prefix + "unapplied widget draft is not silently committed or prompted");
        using var key = Registry.CurrentUser.OpenSubKey(f.Key);
        check((string?)key!.GetValue("SessionSentinel") == "unchanged", prefix + "unrelated settings retained");
        if (f.Context != null)
        {
            var raw = new App.LauncherRegistryDocumentStore(f.Key).Read();
            check(raw != null && raw.Raw.Contains(committed.ToString(), StringComparison.OrdinalIgnoreCase), prefix + "accepted launcher commit retained after drained close");
        }
    }
    private static void StatisticsFailure(Action<bool, string> check)
    {
        using Fixture f = new(true, failedStatistics: true);
        var before = File.ReadAllBytes(f.Statistics.StoragePath);
        check(Dispatch(f.Main, 0x0011, 0).Result != IntPtr.Zero, "Session: unreadable statistics do not veto query");
        Dispatch(f.Main, 0x0016, 1); Pump(Field<Task>(f.Main, "windowsSessionCloseTask"));
        check(f.Main.IsDisposed && f.Warnings == 0 && File.ReadAllBytes(f.Statistics.StoragePath).SequenceEqual(before),
            "Session: failed statistics stay protected; shutdown closes without a modal repair/warning");
    }
    private static void VisitorQuery(Action<bool, string> check)
    {
        using Fixture f = new(false);
        using var main = new App.MainForm(f.Manager, visitorSettings: new App.VisitorModeSettings { Active = true });
        _ = main.Handle;
        check(Dispatch(main, 0x0011, 0).Result != IntPtr.Zero && !Field<bool>(main, "visitorClosing"),
            "Session: active visitor playback does not veto query or begin handoff before confirmation");
        Dispatch(main, 0x0016, 0);
        check(!main.IsDisposed && Field<App.VisitorModeService>(main, "visitorMode").Active,
            "Session: cancelled end preserves active visitor mode without a real device action");
    }
    private static void OrdinaryClose(Action<bool, string> check)
    {
        using Fixture f = new(true); Set(f.Main, "closeToTrayEnabled", true); f.Main.Show();
        f.Main.Close(); Pump(Field<Task>(f.Main, "launcherCloseTask"));
        check(!f.Main.IsDisposed && !f.Main.Visible && !f.Context!.IsStopping, "Ordinary close still hides to tray and preserves launcher");
        Set(f.Main, "exitRequested", true); f.Main.Close(); Pump(Field<Task>(f.Main, "launcherCloseTask"));
        check(f.Main.IsDisposed && f.Context!.IsStopping, "Explicit ordinary exit still drains launcher and closes normally");
    }
}
