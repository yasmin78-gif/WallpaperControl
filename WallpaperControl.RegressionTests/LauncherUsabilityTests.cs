extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;
using System.Diagnostics;
internal static class LauncherUsabilityTests
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static T Field<T>(object value,string name)=>(T)value.GetType().GetField(name,Private)!.GetValue(value)!;
    static void Pump(Task task) {var timer=Stopwatch.StartNew();while(!task.IsCompleted){Application.DoEvents();Thread.Sleep(1);if(timer.ElapsedMilliseconds>45000)throw new TimeoutException();}task.GetAwaiter().GetResult();Application.DoEvents();}
    static T Wait<T>(Task<T> task){Pump(task);return task.GetAwaiter().GetResult();}
    internal static void Run(Action<bool,string> check){Exception? error=null;var t=new Thread(()=>{try{Ui(check);}catch(Exception ex){error=ex;}});t.SetApartmentState(ApartmentState.STA);t.Start();t.Join();if(error!=null)throw new Exception("Usability integration",error);}
    sealed class Store(string path):App.ILauncherDocumentStore
    {
        readonly App.LauncherRegistryDocumentStore inner=new(path);internal bool Fail;
        public string Identity=>inner.Identity;public IDisposable Acquire()=>inner.Acquire();public App.LauncherStoredValue? Read()=>inner.Read();public void Write(string json){if(Fail)throw new IOException("Synthetic failure");inner.Write(json);}
    }
    sealed class Fixture:IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N"),Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal readonly Store Storage;internal readonly App.LauncherManagedAssets Assets;internal App.LauncherAggregateContext Context;
        internal Fixture(string language="de"){Directory.CreateDirectory(Root);Storage=new(Key);Assets=new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));using(var k=Registry.CurrentUser.CreateSubKey(Key)){k.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings {Enabled=true}));k.SetValue("OtherWidgetSentinel","unchanged");}using(var repo=Repository()) {if(!repo.Initialize(new(){Widgets=Enumerable.Range(0,3).Select(i=>new App.LauncherWidgetSettings {Id=Guid.NewGuid(),Name="Schnellstarter "+(i+1),Enabled=true}).ToList()}).Confirmed)throw new IOException();}Language=language;Context=Open();Wait(Context.InitializeAsync());}
        internal readonly string Language;
        internal App.LauncherAggregateContext Open(bool show=false)=>App.LauncherAggregateContext.CreateIsolated(Key,Root,Storage,showWindows:show,language:Language);
        internal App.LauncherRepository Repository()=>new(Storage,new App.LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets);
        internal App.LauncherSettings Project(Guid id)=>Context.ProjectWidget(id);
        internal void External(Action<App.LauncherDocument> change){using var repo=Repository();var state=repo.Load();if(!repo.Commit(state.Version!,d=>{change(d);return App.LauncherOperationDecision.Applied;}).Confirmed)throw new IOException();Wait(Context.RefreshAsync());}
        public void Dispose(){Pump(Context.StopAsync());Registry.CurrentUser.DeleteSubKeyTree(Key,false);if(Directory.Exists(Root))Directory.Delete(Root,true);}
    }
    static void Ui(Action<bool,string> check)
    {
        App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        string output=Path.GetFullPath("docs/validation/quicklauncher-02d");Directory.CreateDirectory(output);
        foreach(string language in new[]{"de","en"})foreach(bool dark in new[]{false,true})
        {
            using var f=new Fixture(language:language);var c=f.Context;
            string shared=Path.Combine(f.Root,"Icons","shared.png");Directory.CreateDirectory(Path.GetDirectoryName(shared)!);using(var b=new Bitmap(32,32))b.Save(shared);
            byte[] sharedBytes=File.ReadAllBytes(shared);
            f.External(d=> {d.Widgets=d.Widgets.Take(2).ToList();for(int i=0;i<2;i++){var w=d.Widgets[i];w.Name=i==0?"Recherche":"Werkzeuge";w.Enabled=i==0;w.Presentation.ShowTitle=false;w.Root.Items=[new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Synthetischer Eintrag",CustomIcon=shared,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Program,Target="synthetic.exe"}}];}});
            var ids=c.Widgets.Select(w=>w.Id).ToArray();string other=JsonSerializer.Serialize(c.Widgets[1]);
            using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:c);var messages=new List<string>();manager.LauncherMessageSink=messages.Add;manager.Start();Pump(manager.LauncherReady);
            using var host=new Form {ClientSize=new(1100,1000),StartPosition=FormStartPosition.Manual,Location=new(60,40),ShowInTaskbar=false};
            using var editor=new App.WidgetSettingsEditor(manager.Settings,preview:manager.Preview){Dock=DockStyle.Fill};editor.ConfigureLauncher(()=>manager.LauncherEntries,manager.SaveLauncherEntries,c,manager.SelectLauncherWidget);manager.LauncherEntriesChanged+=editor.RefreshLauncherEntries;
            host.Controls.Add(editor);host.Show();editor.SelectWidget("LauncherTitle");editor.ApplyPresentation(dark,language);manager.SetEditing(true);Application.DoEvents();
            var active=Field<CheckBox>(editor,"launcherToggle");var names=Field<RadioButton>(editor,"launcherNames");var symbols=Field<RadioButton>(editor,"launcherSymbolsOnly");var choice=Field<ComboBox>(editor,"launcherWidgetChoice");
            check(active.Text==App.Localization.Get("LauncherInstanceEnabled",language)&&active.Checked,"Localized checkbox shows confirmed selected widget state");
            check(Field<CheckBox>(editor,"launcherEnabled").Parent==null&&!Controls(editor).OfType<Button>().Any(b=>b.Text==App.Localization.Get("LauncherInstanceDeactivate",language)),"No redundant activation button or legacy checkbox");
            check(names.Parent==symbols.Parent&&names.Checked&&!symbols.Checked&&names.Top<symbols.Top,"Vertical common RadioButton group initially selects exactly one option");
            check(names.Text==App.Localization.Get("LauncherNamesVisible",language)&&symbols.Text==App.Localization.Get("LauncherSymbolsOnly",language),"Name options use localized resources");
            if(language=="de"&&!dark)Capture(editor,Path.Combine(output,"02-activation-checkbox.png"));
            check(names.AutoCheck&&symbols.AutoCheck&&names.TabStop&&!symbols.TabStop,"Native keyboard radio navigation retains one tab stop in the shared group");
            string initial=App.LauncherDocumentJson.Write(c.State.GetDocument()!);symbols.Checked=true;
            check(symbols.Checked&&!names.Checked&&!c.ProjectWidget(ids[0]).ShowNames&&c.Widgets[0].Presentation.ShowNames,"Radio change previews only selected widget without immediate write");
            check(JsonSerializer.Serialize(c.Widgets[1])==other,"Other widget confirmed settings unchanged during live preview");
            choice.SelectedIndex=1;check(!active.Checked&&names.Checked&&!symbols.Checked,"Widget switch loads its confirmed activation and independent names state");
            choice.SelectedIndex=0;check(active.Checked&&symbols.Checked&&!names.Checked,"Widget switch restores own radio draft and actual activation");
            if(language=="de"&&dark)Capture(editor,Path.Combine(output,"03-name-radio-buttons.png"));
            manager.CancelPreview(manager.Settings);editor.RefreshLauncherEntries();check(names.Checked&&!symbols.Checked&&c.ProjectWidget(ids[0]).ShowNames&&!c.HasPresentationChanges,"Cancel restores confirmed radio state without touching document");
            check(initial==App.LauncherDocumentJson.Write(c.State.GetDocument()!),"Cancel preserves complete confirmed document");
            symbols.Checked=true;check(Wait(manager.CommitPreviewAsync(editor.ReadWidgetSettings(false)))&&!c.Widgets[0].Presentation.ShowNames,"Apply commits selected ShowNames through existing D12 writer");editor.RefreshLauncherEntries();
            check(JsonSerializer.Serialize(c.Widgets[1])==other,"Apply preserves all settings and entries of other widget");
            active.Checked=false;Pump(c.DrainAsync());Settle(editor);Application.DoEvents();check(!c.Widgets[0].Enabled&&!active.Checked&&!manager.LauncherWindowsForChecks.ContainsKey(ids[0]),"Unchecking immediately persists and hides only selected widget");
            check(c.Widgets[0].Root.Items.Count==1&&!c.Widgets[0].Presentation.ShowNames,"Deactivation retains entries and display settings");
            choice.SelectedIndex=1;check(!active.Checked,"Inactive widget selection remains unchecked");choice.SelectedIndex=0;
            active.Checked=true;Pump(c.DrainAsync());Settle(editor);Application.DoEvents();check(c.Widgets[0].Enabled&&active.Checked&&manager.LauncherWindowsForChecks.ContainsKey(ids[0]),"Checking immediately persists and restores widget");
            f.Storage.Fail=true;active.Checked=false;Pump(c.DrainAsync());Settle(editor);Application.DoEvents();f.Storage.Fail=false;
            check(c.Widgets[0].Enabled&&active.Checked&&active.Enabled&&manager.LauncherWindowsForChecks.ContainsKey(ids[0]),"Failed deactivation restores actual confirmed checkbox and window");
            active.Checked=false;Pump(c.DrainAsync());Settle(editor);Application.DoEvents();f.Storage.Fail=true;active.Checked=true;Pump(c.DrainAsync());Settle(editor);Application.DoEvents();f.Storage.Fail=false;
            check(!c.Widgets[0].Enabled&&!active.Checked&&active.Enabled&&!manager.LauncherWindowsForChecks.ContainsKey(ids[0]),"Failed activation restores confirmed inactive checkbox and keeps window hidden");
            active.Checked=true;Pump(c.DrainAsync());Settle(editor);Application.DoEvents();messages.Clear();
            var window=manager.LauncherWindowsForChecks[ids[0]];
            var titled=c.ProjectWidget(ids[0]);titled.ShowTitle=true;window.Apply(titled,language);typeof(App.LauncherWidgetForm).GetMethod("PopulateMenu",Private)!.Invoke(window,[null]);
            check(Field<ContextMenuStrip>(window,"menu").Items.Cast<ToolStripItem>().Any(item=>item.Text==App.Localization.Get("LauncherDelete",language)),"Context deletion is also available with visible title");
            window.Apply(c.ProjectWidget(ids[0]),language);typeof(App.LauncherWidgetForm).GetMethod("PopulateMenu",Private)!.Invoke(window,[null]);var menu=Field<ContextMenuStrip>(window,"menu");
            check(menu.Items.Count==6&&menu.Items[0].Text==App.Localization.Get("LauncherDuplicate",language)&&menu.Items[1].Text==App.Localization.Get("LauncherConvertWidgetToFolder",language)&&menu.Items[2].Text==App.Localization.Get("LauncherAdd",language)&&menu.Items[3].Text==App.Localization.Get("LauncherManage",language)&&menu.Items[4] is ToolStripSeparator&&menu.Items[5].Text==App.Localization.Get("LauncherDelete",language),"Untitled widget root menu retains exact order with conversion and Delete");
            if(language=="de"&&dark){menu.Show(host,new Point(450,150));Application.DoEvents();Capture(menu,Path.Combine(output,"01-context-menu-delete.png"));menu.Close();}
            string stable=App.LauncherDocumentJson.Write(c.State.GetDocument()!);string? confirmedName=null;manager.ConfirmLauncherRemovalForChecks=w=>{confirmedName=w.Name;return false;};menu.Items[5].PerformClick();Pump(c.DrainAsync());
            check(confirmedName=="Recherche"&&App.Localization.Get("LauncherInstanceRemoveConfirm",language).Contains("{0}"),"Confirmation receives exact selected widget name and localized prompt contains placeholder");
            check(stable==App.LauncherDocumentJson.Write(c.State.GetDocument()!)&&File.Exists(shared)&&File.ReadAllBytes(shared).SequenceEqual(sharedBytes)&&manager.LauncherWindowsForChecks.ContainsKey(ids[0]),"Cancelling context deletion leaves complete document, resources and widget unchanged");
            manager.ConfirmLauncherRemovalForChecks=_=>true;f.Storage.Fail=true;menu.Items[5].PerformClick();Pump(c.DrainAsync());Settle(editor);Application.DoEvents();f.Storage.Fail=false;
            check(stable==App.LauncherDocumentJson.Write(c.State.GetDocument()!)&&manager.LauncherWindowsForChecks.ContainsKey(ids[0]),"Failed context deletion leaves confirmed widget intact");messages.Clear();
            menu.Items[5].PerformClick();Pump(c.DrainAsync());Settle(editor);Application.DoEvents();
            check(c.Widgets.Count==1&&c.Widgets[0].Id==ids[1]&&!manager.LauncherWindowsForChecks.ContainsKey(ids[0]),"Confirmed context deletion removes selected untitled widget with all entries immediately");
            check(JsonSerializer.Serialize(c.Widgets[0])==other&&File.Exists(shared)&&File.ReadAllBytes(shared).SequenceEqual(sharedBytes),"Deletion preserves other widget bytes and shared resource");
            using(var repository=f.Repository())check(repository.Load().GetDocument()!.Widgets.Single().Id==ids[1],"Context deletion is immediately durable without settings Apply");
            check(messages.Count==0,"Successful UI operations produce no unexpected diagnostics");
            manager.LauncherEntriesChanged-=editor.RefreshLauncherEntries;host.Close();Pump(manager.StopLauncherAsync());
        }
    }
    static void Settle(object editor){var timer=Stopwatch.StartNew();while(Field<bool>(editor,"launcherManagementPending")){Application.DoEvents();Thread.Sleep(1);if(timer.ElapsedMilliseconds>45000)throw new TimeoutException("Pending management operation");}Application.DoEvents();}
    static IEnumerable<Control> Controls(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(var nested in Controls(child))yield return nested;}}
    static void Capture(Control control,string path){using var image=new Bitmap(control.Width,control.Height);control.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(path,System.Drawing.Imaging.ImageFormat.Png);}
}
