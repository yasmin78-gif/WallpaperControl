extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Text.Json;
using static LauncherPhase03DTests;

internal static class LauncherPhase03FTests
{
    static readonly string Output=Path.GetFullPath("docs/validation/quicklauncher-03f");
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());Hierarchy(check);EntryEditors(check);RemovalRoutes(check);ActualManagement(check);FeedbackOwnership(check);NativeDialogs(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(180000))throw new TimeoutException("Phase 03F isolated UI");if(error!=null)throw new Exception("Phase 03F",error);
    }
    static Dictionary<IntPtr,int> Order()
    {var result=new Dictionary<IntPtr,int>();int n=0;for(var h=GetTopWindow(IntPtr.Zero);h!=IntPtr.Zero;h=GetWindow(h,2)){if(!result.TryAdd(h,n++))break;}return result;}
    static bool Above(Form dialog,IEnumerable<Form> family)
    {var order=Order();return order.TryGetValue(dialog.Handle,out int d)&&family.All(f=>order.TryGetValue(f.Handle,out int rank)&&d<rank);}
    static void During(Action action,Action body)
    {
        Exception? error=null;using var timer=new System.Windows.Forms.Timer{Interval=35};timer.Tick+=(_,_)=>{timer.Stop();try{action();}catch(Exception ex){error=ex;foreach(var form in Application.OpenForms.Cast<Form>().Where(f=>f.Modal).Reverse().ToArray())form.Close();}};timer.Start();body();if(error!=null)throw error;
    }
    static void Hierarchy(Action<bool,string> check)
    {
        foreach(bool dark in new[]{false,true})foreach(int source in new[]{0,1,3})using(var f=LauncherPhase03ETests.Nested())using(var root=Window(f,dark))
        {
            var chain=LauncherPhase03ETests.Cascade(f,root,3);var caller=chain[source];var flags=chain.Select(x=>x.TopMost).ToArray();string stable=Raw(f);using var independent=new Form{TopMost=true,ShowInTaskbar=false};independent.Show();
            foreach(bool save in new[]{false,true})
            {
                var originalOrder=Order();var originalFamilyOrder=chain.OrderBy(f=>originalOrder[f.Handle]).Select(f=>f.Handle).ToArray();
                using var editor=new Form{Text="Synthetischer Editor",ClientSize=new(460,220),ShowInTaskbar=false};var input=new TextBox{Text="synthetic",Dock=DockStyle.Top};editor.Controls.Add(input);App.NotesDialogStyle.Apply(editor,App.SystemWidgetStyle.Glow,dark);
                During(()=>
                {
                    check(editor.Owner==caller&&GetWindow(editor.Handle,4)==caller.Handle,"Dialog has actual native and WinForms caller ownership from level "+source);
                    check(Above(editor,chain)&&chain.Skip(1).All(w=>!w.TopMost)&&independent.TopMost,"Actual dialog z-order is above full family without changing independent topmost window");
                    Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,true,editor.Handle);check(root.FamilySurfaces.Count()==4&&App.LauncherDialogs.IsActive(root),"Modal family guard retains full cascade during focus and outside polling");
                    input.Focus();using var nested=new Form{Text="Synthetische Bestätigung",ClientSize=new(260,120),ShowInTaskbar=false};
                    During(()=>{check(nested.Owner==editor&&Above(nested,chain.Append(editor))&&App.LauncherDialogs.IsActive(root),"Nested modal inherits exact editor ownership and remains above entire hierarchy");nested.DialogResult=save?DialogResult.OK:DialogResult.Cancel;},()=>App.LauncherDialogs.Show(nested,editor));
                    check(editor.ActiveControl==input&&root.FamilySurfaces.Count()==4&&chain.Skip(1).All(w=>!w.TopMost),"Nested close restores editor focus and does not restore topmost too early");
                    editor.DialogResult=save?DialogResult.OK:DialogResult.Cancel;
                },()=>App.LauncherDialogs.Show(editor,caller));
                check(chain.Select(w=>w.TopMost).SequenceEqual(flags)&&!App.LauncherDialogs.IsActive(root)&&Raw(f)==stable&&root.FamilySurfaces.Count()==4,"Save/cancel restores exact topmost flags and retains data and cascade");var restoredOrder=Order();check(chain.OrderBy(f=>restoredOrder[f.Handle]).Select(f=>f.Handle).SequenceEqual(originalFamilyOrder),"Original relative family z-order is restored after save/cancel");
            }
        }
    }
    static void EntryEditors(Action<bool,string> check)
    {
        foreach(float scale in new[]{1f,1.25f,1.5f,2f})foreach(bool edit in new[]{false,true})using(var f=LauncherPhase03ETests.Nested())using(var root=Window(f))
        {
            var chain=LauncherPhase03ETests.Cascade(f,root,3);var caller=chain[edit?3:0];var entry=edit?App.LauncherAggregateContext.ToEntry(f.Context.Widgets[0].Root.Items.OfType<App.SingleLauncherItem>().First()):null;
            using var editor=new App.LauncherEntryForm(entry,"de",App.SystemWidgetStyle.Glow,true,draftSession:f.Context.CreateDraft());editor.Scale(new SizeF(scale,scale));
            During(()=>{check(editor.Owner==caller&&Above(editor,chain)&&Screen.FromControl(editor).WorkingArea.Contains(editor.Bounds),"Actual add/edit entry form remains owned visible and foremost at synthetic scale "+scale);editor.DialogResult=DialogResult.Cancel;},()=>App.LauncherDialogs.Show(editor,caller));
            check(chain.Skip(1).All(w=>w.TopMost)&&root.FamilySurfaces.Count()==4,"Entry editor cancellation restores complete family at each scale");
        }
    }
    static void RemovalRoutes(Action<bool,string> check)
    {
        for(int route=0;route<5;route++)foreach(bool empty in new[]{false,true})foreach(var choice in new[]{App.LauncherFolderRemoval.MoveEntries,App.LauncherFolderRemoval.DeleteContents,App.LauncherFolderRemoval.Cancel})using(var f=LauncherPhase03ETests.Nested())using(var root=Window(f,route%2==0))
        {
            var chain=LauncherPhase03ETests.Cascade(f,root,3);var c=f.Context;var target=route==1?LauncherPhase03ETests.Folder(f,chain[1]):LauncherPhase03ETests.Folder(f,chain[2]);
            if(empty){Invoke(root,"CloseMini");f.External(d=>((App.FolderLauncherItem)App.LauncherOperations.Locate(d.Widgets[0],target.Id)!.Value.Item).Content.Items.Clear());chain=LauncherPhase03ETests.Cascade(f,root,route==1?1:2);target=(App.FolderLauncherItem)App.LauncherOperations.Locate(c.Widgets[0],target.Id)!.Value.Item;}
            var location=App.LauncherOperations.Locate(c.Widgets[0],target.Id)!.Value;Guid parent=App.LauncherOperations.PathTo(c.Widgets[0],target.Id)[^2];int index=location.Parent.Items.IndexOf(location.Item);string[] expected=target.Content.Items.Select(App.LauncherOperations.Fingerprint).ToArray();string stable=Raw(f),other=JsonSerializer.Serialize(c.Widgets[1]);int backups=Backups(f);int seen=0;
            using var host=new Form{Text=route==4?"Synthetische Haupteinstellungen":"Synthetische Einträgeverwaltung",ClientSize=new(650,350),ShowInTaskbar=false};
            using var list=new App.LauncherEntryList(()=>c.ProjectWidget(c.Widgets[0].Id).Entries,_=>throw new Exception("Legacy write"),"de",App.SystemWidgetStyle.Glow,true,c,c.Widgets[0].Id){Dock=DockStyle.Fill};
            if(route>=3){host.Controls.Add(list);host.Show();list.SelectContainer(parent);var box=Field<ListBox>(list,"list");box.SelectedIndex=box.Items.Cast<App.LauncherEntry>().ToList().FindIndex(e=>e.Id==target.Id);}
            During(()=>
            {
                var dialog=Application.OpenForms.OfType<App.LauncherFolderRemovalForm>().Single();seen++;
                check(dialog.Owner==(route>=3?host:route==0?chain[2]:route==1?root:chain[1])&&Above(dialog,root.FamilySurfaces),"Unified removal route "+route+" has correct native visible hierarchy");
                check(((Button)dialog.AcceptButton!).Name==(empty?"Cancel":"MoveEntries"),"Every removal access path has same safe default");
                if(!empty&&choice==App.LauncherFolderRemoval.MoveEntries&&(route==1||route==2||route==0))Capture(root,dialog,route==1?"04-root-folder-removal.png":route==2?"05-mini-folder-removal.png":"01-removal-before-cascade.png");
                Descendants(dialog).OfType<Button>().Single(b=>b.Name==(choice==App.LauncherFolderRemoval.Cancel?"Cancel":empty?"DeleteContents":choice.ToString())).PerformClick();
            },()=>
            {
                if(route>=3){Invoke(list,"Act",2);return;}
                var surface=route==0?chain[2]:route==1?root:chain[1];
                if(route==0){Pump((Task)Invoke(surface,"RemoveMiniFolderAsync")!);return;}
                Invoke(surface,"PopulateMenu",new App.LauncherEntry(target.Id,target.Name,""){Folder=target});var menu=Field<ContextMenuStrip>(surface,"menu");menu.Items.OfType<ToolStripMenuItem>().Single(b=>b.Text==App.Localization.Get("LauncherDelete","de")).PerformClick();
            });
            Pump(c.DrainAsync());Application.DoEvents();
            check(seen==1,"Exactly one shared removal dialog on route "+route);
            check(choice==App.LauncherFolderRemoval.Cancel?Raw(f)==stable:App.LauncherOperations.Locate(c.Widgets[0],target.Id)==null,"Every route applies or cancels only its selected folder");
            if(choice==App.LauncherFolderRemoval.MoveEntries&&!empty)check(App.LauncherOperations.Container(c.Widgets[0],parent)!.Items.Skip(index).Take(expected.Length).Select(App.LauncherOperations.Fingerprint).SequenceEqual(expected),"All routes promote exact ordered children and complete subtrees at original slot");
            check(JsonSerializer.Serialize(c.Widgets[1])==other&&Backups(f)==backups+(choice==App.LauncherFolderRemoval.Cancel?0:1)&&Directory.GetFiles(Path.Combine(f.Root,"Icons")).Length==1,"One atomic commit or no write, unrelated family and resource files unchanged");
        }
        using(var f=LauncherPhase03ETests.Nested())using(var root=Window(f))
        {
            var chain=LauncherPhase03ETests.Cascade(f,root,3);var folder=LauncherPhase03ETests.Folder(f,chain[2]);string stable=Raw(f);f.Storage.Fail=true;
            During(()=>Descendants(Application.OpenForms.OfType<App.LauncherFolderRemovalForm>().Single()).OfType<Button>().Single(b=>b.Name=="MoveEntries").PerformClick(),()=>Pump(App.LauncherFolderUi.RemoveAsync(f.Context.ProjectWidget(f.Context.Widgets[0].Id).Binding!,folder,"de",chain[1])));f.Storage.Fail=false;
            check(Raw(f)==stable&&root.FamilySurfaces.Count()==4,"Shared dialog persistence failure keeps complete data and open branch");
        }
    }
    static void ActualManagement(Action<bool,string> check)
    {
        foreach(bool settingsPage in new[]{false,true})using(var f=LauncherPhase03ETests.Nested())using(var root=Window(f))
        {
            var chain=LauncherPhase03ETests.Cascade(f,root,3);var c=f.Context;var target=LauncherPhase03ETests.Folder(f,chain[2]);var parent=chain[1].CurrentContainerId!.Value;bool seen=false;
            void Remove(App.LauncherEntryList list)
            {
                list.SelectContainer(parent);var box=Field<ListBox>(list,"list");box.SelectedIndex=box.Items.Cast<App.LauncherEntry>().ToList().FindIndex(e=>e.Id==target.Id);
                During(()=>{var dialog=Application.OpenForms.OfType<App.LauncherFolderRemovalForm>().Single();seen=true;check(dialog.Owner==list.FindForm()&&Above(dialog,root.FamilySurfaces),"Real manager/settings component gives removal correct parent and native z-order");Descendants(dialog).OfType<Button>().Single(b=>b.Name=="MoveEntries").PerformClick();},()=>Invoke(list,"Act",2));Pump(c.DrainAsync());
            }
            if(settingsPage)
            {
                using var host=new Form{Text="Synthetische Einstellungen",ClientSize=new(1100,820),ShowInTaskbar=false};using var editor=new App.WidgetSettingsEditor(App.WidgetSettings.LoadWithLauncherContext(f.Key,c)){Dock=DockStyle.Fill};editor.ConfigureLauncher(()=>c.ProjectWidget(c.Widgets[0].Id).Entries,_=>throw new Exception("Legacy write"),c);host.Controls.Add(editor);host.Show();editor.SelectWidget("LauncherTitle");Remove(Field<App.LauncherEntryList>(editor,"launcherList"));
                string unchanged=Raw(f);During(()=>{var message=NativeOwned(host.Handle);check(message!=IntPtr.Zero&&root.FamilySurfaces.Skip(1).All(w=>!w.TopMost),"Settings whole-widget confirmation also uses modal family hierarchy");SendMessage(GetDlgItem(message,7),0xF5,IntPtr.Zero,IntPtr.Zero);},()=>Pump((Task)Invoke(editor,"ManageLauncherAsync",1)!));check(Raw(f)==unchanged,"Cancel whole-widget confirmation remains distinct from folder deletion");
            }
            else
            {
                using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:c);manager.LauncherMessageSink=_=>{};
                During(()=>{var host=Application.OpenForms.Cast<Form>().Single(w=>w.Controls.OfType<App.LauncherEntryList>().Any());Remove(host.Controls.OfType<App.LauncherEntryList>().Single());host.DialogResult=DialogResult.OK;},()=>Invoke(manager,"ShowLauncherManagerFor",c.Widgets[0].Id,parent));
            }
            check(seen&&App.LauncherOperations.Locate(c.Widgets[0],target.Id)==null,"Real manager and settings page both use atomic promote-children removal");
        }
    }
    static void FeedbackOwnership(Action<bool,string> check)
    {
        using var f=LauncherPhase03ETests.Nested();using var root=Window(f);var chain=LauncherPhase03ETests.Cascade(f,root,3);var c=f.Context;
        f.External(d=>d.Widgets[1].Root.Items=[new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Independent"}]);
        using var other=new App.LauncherWidgetForm(c.ProjectWidget(c.Widgets[1].Id),"de",_=>{},_=>throw new Exception(),()=>{});other.Location=new(1800,700);other.Show();Click(other,c.Widgets[1].Root.Items[0].Id);
        check(ReferenceEquals(App.LauncherDialogs.OwnerFor(c,root),other),"Feedback resolves recently used family rather than unrelated selected root");check(App.LauncherDialogs.BindingFor(c)?.WidgetId==c.Widgets[1].Id,"Feedback retains matching transient widget capability for manager/settings hosts");
        During(()=>{var message=NativeOwned(other.Handle);check(message!=IntPtr.Zero&&other.MiniForChecks?.TopMost==false&&chain.Skip(1).All(w=>w.TopMost),"Native feedback belongs to calling family and does not demote other launcher family");PostMessage(message,0x10,IntPtr.Zero,IntPtr.Zero);},()=>App.LauncherDialogs.Message(App.LauncherDialogs.OwnerFor(c,root),"Synthetischer Hinweis","Synthetisch"));
        other.Dispose();check(ReferenceEquals(App.LauncherDialogs.OwnerFor(c,root),root),"Disposed transient feedback owner safely falls back without retained window");
    }
    static void NativeDialogs(Action<bool,string> check)
    {
        using var f=LauncherPhase03ETests.Nested();using var root=Window(f);var chain=LauncherPhase03ETests.Cascade(f,root,3);var caller=chain[3];using var editor=new App.LauncherFolderForm(LauncherPhase03ETests.Folder(f,caller),f.Context.CreateDraft(),"de",App.SystemWidgetStyle.Glow,true);
        During(()=>
        {
            check(Above(editor,chain)&&editor.Owner==caller,"Actual folder editor is above full cascade");Capture(root,editor,"02-folder-editor-before-cascade.png");
            using var watcher=new System.Windows.Forms.Timer{Interval=35};Exception? error=null;bool found=false;
            watcher.Tick+=(_,_)=>{var window=NativeOwned(editor.Handle);if(window==IntPtr.Zero)return;watcher.Stop();try{found=true;check(GetWindow(window,4)==editor.Handle,"Actual native icon picker has editor owner");var order=Order();check(order[window]<order[editor.Handle]&&chain.All(w=>order[window]<order[w.Handle]),"Native picker is above editor and entire cascade");CaptureNative(root,editor,window,"03-nested-icon-picker.png");}catch(Exception ex){error=ex;}finally{PostMessage(window,0x10,IntPtr.Zero,IntPtr.Zero);}};watcher.Start();
            using(var picker=new OpenFileDialog{AutoUpgradeEnabled=false,AddToRecent=false,RestoreDirectory=true,InitialDirectory=Path.Combine(f.Root,"Icons"),FileName="synthetic.png",Filter="Synthetische Symbole|*.png",CheckFileExists=true})App.LauncherDialogs.Pick(picker,editor);
            if(error!=null)throw error;check(found&&App.LauncherDialogs.IsActive(root)&&root.FamilySurfaces.Count()==4,"Native picker cancellation returns to active modal family without closing minis");
            bool messageSeen=false;using var messageTimer=new System.Windows.Forms.Timer{Interval=35};messageTimer.Tick+=(_,_)=>{var window=NativeOwned(editor.Handle);if(window==IntPtr.Zero)return;messageTimer.Stop();messageSeen=true;PostMessage(window,0x10,IntPtr.Zero,IntPtr.Zero);};messageTimer.Start();App.LauncherDialogs.Message(editor,"Synthetischer Hinweis","Synthetisch");check(messageSeen&&root.FamilySurfaces.Count()==4,"Nested native hint is owned and preserves cascade");
            foreach(bool folderPicker in new[]{false,true})
            {
                bool nativeSeen=false;using var nativeTimer=new System.Windows.Forms.Timer{Interval=35};nativeTimer.Tick+=(_,_)=>{var window=NativeOwned(editor.Handle);if(window==IntPtr.Zero)return;nativeTimer.Stop();nativeSeen=true;var order=Order();if(!(order[window]<order[editor.Handle]&&chain.All(w=>order[window]<order[w.Handle])))throw new Exception("Native hierarchy");PostMessage(window,0x10,IntPtr.Zero,IntPtr.Zero);};nativeTimer.Start();
                using CommonDialog picker=folderPicker?new FolderBrowserDialog{SelectedPath=f.Root,Description="Synthetische Auswahl",UseDescriptionForTitle=true}:new OpenFileDialog{InitialDirectory=f.Root,AddToRecent=false,RestoreDirectory=true};App.LauncherDialogs.Pick(picker,editor);check(nativeSeen&&App.LauncherDialogs.IsActive(root),"Modern file/folder picker is truly owned and above full family");
            }
            editor.DialogResult=DialogResult.Cancel;
        },()=>App.LauncherDialogs.Show(editor,caller));
        check(chain.Skip(1).All(w=>w.TopMost)&&!App.LauncherDialogs.IsActive(root),"Actual nested native dialogs restore all original topmost flags");
        using(var alreadyVisible=new Form{ShowInTaskbar=false})
        {
            alreadyVisible.Show();bool rejected=false;try{App.LauncherDialogs.Show(alreadyVisible,caller);}catch(InvalidOperationException){rejected=true;}
            check(rejected&&!App.LauncherDialogs.IsActive(root)&&chain.Skip(1).All(w=>w.TopMost),"Failed modal show restores exact family state in finally");
        }
        Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"preview.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,ActualNativeOwnerAndZOrder=true,ActualWinFormsRendering=true,NoProductionFactory=true,NoRealProgramsStarted=true},new JsonSerializerOptions{WriteIndented=true}));
    }
    static IntPtr NativeOwned(IntPtr owner)
    {IntPtr found=IntPtr.Zero;EnumThreadWindows(GetCurrentThreadId(),(h,_)=>{if(GetWindow(h,4)==owner&&IsWindowVisible(h)){found=h;return false;}return true;},IntPtr.Zero);return found;}
    static void Capture(App.LauncherWidgetForm root,Form dialog,string name)
    {using var image=Composite(root,dialog);Directory.CreateDirectory(Output);image.Save(Path.Combine(Output,name));}
    static Bitmap Composite(App.LauncherWidgetForm root,Form dialog)
    {
        var forms=root.FamilySurfaces.Cast<Form>().Append(dialog).ToArray();var bounds=forms.Select(f=>f.Bounds).Aggregate(Rectangle.Union);var image=new Bitmap(bounds.Width+40,bounds.Height+40);using var g=Graphics.FromImage(image);g.Clear(Color.FromArgb(29,33,40));foreach(var form in forms){using var bitmap=new Bitmap(form.Width,form.Height);if(form is App.LauncherWidgetForm launcher){using var rendered=launcher.RenderBitmap();g.DrawImage(rendered,form.Left-bounds.Left+20,form.Top-bounds.Top+20);}else {form.DrawToBitmap(bitmap,new(Point.Empty,bitmap.Size));g.DrawImage(bitmap,form.Left-bounds.Left+20,form.Top-bounds.Top+20);}}return image;
    }
    static void CaptureNative(App.LauncherWidgetForm root,Form editor,IntPtr window,string name)
    {GetWindowRect(window,out var rect);using var native=new Bitmap(rect.Right-rect.Left,rect.Bottom-rect.Top);using(var g=Graphics.FromImage(native)){var dc=g.GetHdc();try{if(!PrintWindow(window,dc,2))throw new Exception("Native picker capture failed");}finally{g.ReleaseHdc(dc);}}using var background=Composite(root,editor);using var image=new Bitmap(Math.Max(background.Width,native.Width+40),Math.Max(background.Height,native.Height+40));using(var g=Graphics.FromImage(image)){g.Clear(Color.FromArgb(29,33,40));g.DrawImage(background,0,0);g.DrawImage(native,20,20);}Directory.CreateDirectory(Output);image.Save(Path.Combine(Output,name));}
    private delegate bool EnumWindow(IntPtr h,IntPtr state);
    [StructLayout(LayoutKind.Sequential)] private struct Rect {public int Left,Top,Right,Bottom;}
    [DllImport("user32.dll")] private static extern IntPtr GetTopWindow(IntPtr h);
    [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr h,uint command);
    [DllImport("user32.dll")] private static extern bool EnumThreadWindows(uint id,EnumWindow callback,IntPtr state);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr h,uint message,IntPtr w,IntPtr l);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr h,out Rect rect);
    [DllImport("user32.dll")] private static extern IntPtr GetDlgItem(IntPtr h,int id);
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr h,uint message,IntPtr w,IntPtr l);
    [DllImport("user32.dll")] private static extern bool PrintWindow(IntPtr h,IntPtr dc,uint flags);
}

