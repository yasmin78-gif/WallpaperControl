extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;

internal static class LauncherMultiWidgetTests
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private static T Field<T>(object instance,string name)=>(T)instance.GetType().GetField(name,Private)!.GetValue(instance)!;
    private static void Pump(Task task) { var watch=Stopwatch.StartNew();while(!task.IsCompleted) {Application.DoEvents();Thread.Sleep(1);if(watch.ElapsedMilliseconds>45000)throw new TimeoutException("Multi-widget fixture timeout");}task.GetAwaiter().GetResult();Application.DoEvents(); }
    private static T Wait<T>(Task<T> task) {Pump(task);return task.GetAwaiter().GetResult();}
    private static bool Reject(Action operation) {try {operation();return false;}catch(Exception ex) when(ex is IOException or InvalidOperationException or ArgumentException) {return true;}}
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=> {try {Ui(check);}catch(Exception ex){error=ex;}});thread.SetApartmentState(ApartmentState.STA);thread.Start();thread.Join();if(error!=null)throw new Exception("Multi-widget integration",error);
    }
    private sealed class Store(string path):App.ILauncherDocumentStore
    {
        private readonly App.LauncherRegistryDocumentStore inner=new(path);
        internal bool Fail;internal int Writes;
        public string Identity=>inner.Identity;public IDisposable Acquire()=>inner.Acquire();public App.LauncherStoredValue? Read()=>inner.Read();
        public void Write(string json) {Writes++;if(Fail)throw new IOException("Synthetic write failure");inner.Write(json);}
    }
    private sealed class Desktop:App.ILauncherDesktopHost
    {
        internal readonly HashSet<Form> Attached=[];internal int Keeps;
        public void Show(Form window) {_=window.Handle;}
        public bool Attach(Form window,Point point){Attached.Add(window);window.Location=point;return true;}
        public bool Keep(Form window){Keeps++;return true;}
        public void Interact(Form window){}
    }
    private sealed class Fixture:IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N");
        internal readonly string Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal readonly Store Storage;internal readonly App.LauncherManagedAssets Assets;internal readonly App.LauncherRegistryLegacySource Legacy;
        internal App.LauncherAggregateContext Context;internal readonly Desktop Desktop=new();
        internal Fixture(int widgets=1,bool migrate=false)
        {
            Directory.CreateDirectory(Root);Storage=new(Key);Assets=new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));Legacy=new(Key);
            using(var key=Registry.CurrentUser.CreateSubKey(Key)){key.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings {Enabled=true,Entries=[Entry("Legacy synthetic")] }));key.SetValue("OtherWidgetSentinel","unchanged");}
            if(!migrate)using(var repo=Repository()) {var doc=new App.LauncherDocument {Widgets=Enumerable.Range(0,widgets).Select(i=>Widget(i)).ToList()};if(!repo.Initialize(doc).Confirmed)throw new IOException("Fixture init");}
            Context=Open();Wait(Context.InitializeAsync());
        }
        internal App.LauncherAggregateContext Open()=>App.LauncherAggregateContext.CreateHostFixture(Key,Root,Desktop,Storage);
        internal App.LauncherRepository Repository()=>new(Storage,new App.LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets);
        internal App.LauncherDocument Document=>Context.State.GetDocument()!;
        internal App.LauncherSettings Projection(Guid id)=>Context.ProjectWidget(id);
        internal void External(Action<App.LauncherDocument> mutate){using var repo=Repository();var before=repo.Load();var result=repo.Commit(before.Version!,d=> {mutate(d);return App.LauncherOperationDecision.Applied;});if(!result.Confirmed)throw new IOException("External fixture: "+result);Wait(Context.RefreshAsync());}
        public void Dispose(){Pump(Context.StopAsync());Registry.CurrentUser.DeleteSubKeyTree(Key,false);if(Directory.Exists(Root))Directory.Delete(Root,true);}
    }
    private static App.LauncherEntry Entry(string name="Synthetic",string target="https://example.invalid/synthetic")=>new(Guid.NewGuid(),name,target);
    private static App.LauncherWidgetSettings Widget(int n)=>new() {Id=Guid.NewGuid(),Name=n==0?"Schnellstarter":"Schnellstarter "+(n+1),Enabled=true,Geometry=new() {X=30+n*400,Y=40+n*30},Root=new() {Items=[new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Synthetic "+n,LaunchTarget=new() {Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+n}}]}};
    private static void Ui(Action<bool,string> check)
    {
        App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        using(var f=new Fixture(0))
        {
            var c=f.Context;check(c.State.Status==App.LauncherLoadStatus.Valid&&c.Widgets.Count==0,"Empty V2 remains a valid widget collection without defaults");
            Guid id=Guid.NewGuid();var version=c.State.Version;var create=Wait(c.CreateWidgetAsync(version,id,new(0,0,1600,1000)));
            check(create.Confirmed&&c.Widgets.Count==1&&c.Widgets[0].Id==id&&c.Widgets[0].Root.Items.Count==0,"Explicit create writes one empty stable-ID widget");
            check(c.Widgets[0].Enabled&&c.Widgets[0].Name==App.Localization.Get("LauncherTitle","de"),"New widget is enabled and uses localized default name");
            check(!Wait(c.CreateWidgetAsync(c.State.Version,id,new(0,0,1600,1000))).Confirmed&&c.Widgets.Count==1,"Duplicate widget identity rejected without overwrite");
            var w=c.Widgets.Single();check(Wait(c.RemoveWidgetAsync(id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(w))).Confirmed&&c.Widgets.Count==0,"Remove last widget preserves intentionally empty document");
            Pump(c.StopAsync());f.Context=f.Open();Wait(f.Context.InitializeAsync());check(f.Context.Widgets.Count==0&&f.Context.MigrationResult==null,"Empty collection survives restart without automatic remigration");
        }
        using(var f=new Fixture(3))
        {
            var c=f.Context;var ids=c.Widgets.Select(w=>w.Id).ToArray();var original=c.Widgets.Select(w=>App.LauncherAggregateContext.WidgetFingerprint(w)).ToArray();
            check(ids.Distinct().Count()==3&&ids.All(id=>f.Projection(id).Binding!.Editable),"Every representable widget gets its own projection capability");
            var a=f.Projection(ids[0]);var b=f.Projection(ids[1]);
            var entry=Entry("Only A");check(Wait(a.Binding!.AddAsync(entry)).Confirmed&&f.Projection(ids[0]).Entries.Count==2&&f.Projection(ids[1]).Entries.Count==1,"ID add changes only selected widget list");
            check(!Wait(b.Binding!.EditAsync(entry,entry with {Name="Wrong owner"})).Confirmed,"A widget binding cannot edit an element owned by another widget");
            check(!Wait(b.Binding.RemoveAsync(entry)).Confirmed&&f.Projection(ids[0]).Entries.Any(e=>e.Id==entry.Id),"A widget binding cannot delete another widget's element");
            a=f.Projection(ids[0]);b=f.Projection(ids[1]);var ea=a.Entries[0];var eb=b.Entries[0];
            var parallel=Task.WhenAll(a.Binding!.EditAsync(ea,ea with {Name="Changed A"}),b.Binding!.EditAsync(eb,eb with {Name="Changed B"}));Pump(parallel);
            check(parallel.Result.All(r=>r.Confirmed)&&f.Projection(ids[0]).Entries[0].Name=="Changed A"&&f.Projection(ids[1]).Entries[0].Name=="Changed B","Concurrent stale-token changes revalidate distinct widgets without lost changes");
            check(App.LauncherAggregateContext.WidgetFingerprint(c.Widgets.Single(w=>w.Id==ids[2]))==original[2],"Unrelated third widget remains byte-equivalent");
            var beforeB=App.LauncherAggregateContext.WidgetFingerprint(c.Widgets.Single(w=>w.Id==ids[1]));
            check(Wait(c.PositionAsync(ids[0],c.State.Version,new(111,222))).Confirmed&&f.Projection(ids[0]).Location==new Point(111,222),"Position command targets exactly one stable widget identity");
            check(App.LauncherAggregateContext.WidgetFingerprint(c.Widgets.Single(w=>w.Id==ids[1]))==beforeB,"Positioning A never changes B geometry or presentation");
            c.BeginPresentation(ids[0]);c.BeginPresentation(ids[1]);a=f.Projection(ids[0]);b=f.Projection(ids[1]);a.Columns=2;a.Locked=true;b.Columns=6;b.Style=App.SystemWidgetStyle.Minimal;c.Preview(a);c.Preview(b);
            check(f.Projection(ids[0]).Columns==2&&f.Projection(ids[1]).Columns==6&&f.Document.Widgets.All(w=>w.Presentation.Columns==4),"Independent presentation overlays do not persist or overwrite one another");
            Wait(f.Projection(ids[0]).Binding!.AddAsync(Entry("During A preview")));Wait(c.PositionAsync(ids[1],c.State.Version,new(333,444)));
            c.CancelPresentation(ids[0]);
            check(f.Projection(ids[0]).Columns==4&&f.Projection(ids[0]).Entries.Any(e=>e.Name=="During A preview")&&f.Projection(ids[1]).Columns==6,"Cancel A drops only A overlay and retains live content plus B draft");
            check(Wait(c.CommitPresentationAsync(ids[1])).Confirmed&&f.Projection(ids[1]).Columns==6&&f.Projection(ids[1]).Style==App.SystemWidgetStyle.Minimal&&f.Projection(ids[1]).Location==new Point(333,444),"Commit B patches only B presentation onto its current position/content");
            c.BeginPresentation(ids[0]);a=f.Projection(ids[0]);a.Columns=3;c.Preview(a);
            var removed=c.Widgets.Single(w=>w.Id==ids[0]);Wait(c.RemoveWidgetAsync(ids[0],c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(removed)));
            check(!c.HasPresentationChanges&&Wait(c.CommitPresentationAsync(ids[0])).Confirmed&&!c.Widgets.Any(w=>w.Id==ids[0]),"Removing widget cancels its own draft and cannot resurrect it on later commit");
            c.BeginPresentation(ids[1]);b=f.Projection(ids[1]);b.Locked=true;c.Preview(b);
            check(Wait(c.SetWidgetEnabledAsync(ids[1],c.State.Version,true,false)).Confirmed&&!f.Projection(ids[1]).Enabled&&!f.Projection(ids[1]).Locked&&!c.HasPresentationChanges,"Immediate deactivate supersedes only that widget's active draft");
            check(f.Projection(ids[2]).Enabled&&f.Projection(ids[2]).Entries.Count==1,"Deactivate/remove A and B never affect independent C");
            Wait(c.SetWidgetEnabledAsync(ids[1],c.State.Version,false,true));
            var beforeRestart=App.LauncherDocumentJson.Write(f.Document);Pump(c.StopAsync());f.Context=f.Open();Wait(f.Context.InitializeAsync());
            check(App.LauncherDocumentJson.Write(f.Document)==beforeRestart&&f.Projection(ids[1]).Columns==6,"Restart preserves IDs, independent lists, positions, state and presentation");
        }
        using(var f=new Fixture(0))
        {
            var version=f.Context.State.Version;var tasks=Enumerable.Range(0,24).Select(_=>f.Context.CreateWidgetAsync(version,Guid.NewGuid(),new(0,0,1800,1000))).ToArray();Pump(Task.WhenAll(tasks));
            check(tasks.All(t=>t.Result.Confirmed)&&f.Document.Widgets.Count==24,"Rapid stale-token widget creates serialize without lost additions");
            check(f.Document.Widgets.Select(w=>w.Id).Distinct().Count()==24&&f.Document.Widgets.Select(w=>w.Name).Distinct().Count()==24,"Created widget IDs and localized display distinctions stay unique");
            check(f.Document.Widgets.Take(2).Select(w=>(w.Geometry.X,w.Geometry.Y)).Distinct().Count()==2,"New widgets choose distinct visible start positions when space exists");
        }
        using(var f=new Fixture(133))check(f.Context.Widgets.Count==133&&f.Context.Widgets.All(App.LauncherAggregateContext.CanPresentWidget),"Collection has no artificial widget-count cap; existing technical budgets remain authoritative");
        Failures(check);Resources(check);HostAndEditor(check);Activation(check);Visual(check);
    }
    private static void Failures(Action<bool,string> check)
    {
        using var f=new Fixture(2);var c=f.Context;string before=App.LauncherDocumentJson.Write(f.Document);f.Storage.Fail=true;
        check(!Wait(c.CreateWidgetAsync(c.State.Version,Guid.NewGuid(),new(0,0,1600,1000))).Confirmed&&App.LauncherDocumentJson.Write(f.Document)==before,"Failed create never publishes a phantom widget");
        var w=c.Widgets[0];check(!Wait(c.RemoveWidgetAsync(w.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(w))).Confirmed&&App.LauncherDocumentJson.Write(f.Document)==before,"Failed remove retains original widget and all entries");f.Storage.Fail=false;
        var old=c.State.Version;string fingerprint=App.LauncherAggregateContext.WidgetFingerprint(w);f.External(d=>d.Widgets[0].Root.Items.Add(new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="External change",LaunchTarget=new() {Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/external"}}));
        check(!Wait(c.RemoveWidgetAsync(w.Id,old,fingerprint)).Confirmed&&c.Widgets[0].Root.Items.Count==2,"Stale delete confirmation cannot discard newer widget content");
        var other=c.Widgets[1];string otherFingerprint=App.LauncherAggregateContext.WidgetFingerprint(other);
        check(Wait(c.RemoveWidgetAsync(other.Id,old,otherFingerprint)).Confirmed&&c.Widgets.Single().Id==w.Id,"Independent stale remove safely revalidates only the affected widget");
        check(!Wait(c.SetWidgetEnabledAsync(w.Id,old,false,true)).Confirmed&&c.Widgets[0].Enabled,"Stale enabled-state guard rejects conflicting user intent");
        f.External(d=>d.Widgets[0].Root.Items.Add(new App.MultiLauncherItem {Id=Guid.NewGuid(),Name="Future multi-launcher",Jobs=[new(){Id=Guid.NewGuid(),LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/future"}}]}));
        check(f.Projection(w.Id).Binding!.Editable,"Phase-04 multistarters are now representable without data loss");
        f.External(d=>d.Widgets[0].Presentation.IconSize=31);check(!f.Projection(w.Id).Binding!.Editable,"Unsupported presentation still blocks only its own projection without data loss");
        Guid fresh=Guid.NewGuid();Wait(c.CreateWidgetAsync(c.State.Version,fresh,new(0,0,1600,1000)));
        check(Wait(f.Projection(fresh).Binding!.AddAsync(Entry())).Confirmed&&f.Document.Widgets[0].Root.Items.OfType<App.MultiLauncherItem>().Count()==1,"Other representable widget remains independently editable beside unsupported container");
    }
    private static void Resources(Action<bool,string> check)
    {
        using var f=new Fixture(2);var c=f.Context;var ids=c.Widgets.Select(w=>w.Id).ToArray();Directory.CreateDirectory(Path.Combine(f.Root,"Icons"));Directory.CreateDirectory(Path.Combine(f.Root,"Shortcuts"));
        string icon=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");using(var image=new Bitmap(24,24))image.Save(icon);string link=Path.Combine(f.Root,"Shortcuts",Guid.NewGuid().ToString("N")+".lnk");File.WriteAllText(link,"synthetic shortcut bytes");
        foreach(var id in ids)Wait(f.Projection(id).Binding!.AddAsync(Entry("Shared",link) with {ManagedShortcut=true,CustomIcon=icon}));
        var ticket=c.Ticket(f.Projection(ids[0]).Entries[0].Id)!;using var draft=c.CreateDraft();draft.Track(icon);
        var removed=c.Widgets[0];Wait(c.RemoveWidgetAsync(removed.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(removed)));
        check(!Wait(c.ApplyAssetAsync(ticket,icon,"Too late",true)).Confirmed&&!f.Document.Widgets.SelectMany(w=>w.Root.Items).Any(i=>i.Id==ticket.Id),"Download result after widget removal cannot target another widget or resurrect its element");
        Wait(c.SetWidgetEnabledAsync(ids[1],c.State.Version,true,false));var proof=Wait(c.InspectResourcesAsync());
        check(proof.RetainedPaths.Contains(icon)&&proof.RetainedPaths.Contains(link)&&File.Exists(icon)&&File.Exists(link),"Shared resources retained for inactive owner, draft and backups after another widget is removed");
        Guid replacement=Guid.NewGuid();Wait(c.CreateWidgetAsync(c.State.Version,replacement,new(0,0,1800,1000)));
        Wait(f.Projection(replacement).Binding!.AddAsync(new App.LauncherEntry(ticket.Id,"Reused identity",ticket.Target)));
        check(!Wait(c.ApplyAssetAsync(ticket,icon,"Wrong owner",true)).Confirmed&&f.Projection(replacement).Entries.Single().Name=="Reused identity","Late result cannot attach to a reused element identity in a new widget");
        var replacementWidget=c.Widgets.Single(w=>w.Id==replacement);Wait(c.RemoveWidgetAsync(replacement,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(replacementWidget)));
        var last=c.Widgets.Single();Wait(c.RemoveWidgetAsync(last.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(last)));
        check(File.Exists(icon)&&File.Exists(link)&&Wait(c.InspectResourcesAsync()).RetainedPaths.Contains(icon),"Removing last owner does not activate resource deletion or release active draft file");
    }
    private static void HostAndEditor(Action<bool,string> check)
    {
        using var f=new Fixture(3);var c=f.Context;using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:c);var messages=new List<string>();manager.LauncherMessageSink=messages.Add;manager.Start();Pump(manager.LauncherReady);
        var ids=c.Widgets.Select(w=>w.Id).ToArray();var a=manager.LauncherWindowsForChecks[ids[0]];var b=manager.LauncherWindowsForChecks[ids[1]];var third=manager.LauncherWindowsForChecks[ids[2]];
        check(manager.LauncherWindowsForChecks.Count==3&&f.Desktop.Attached.Count==3,"Manager creates three ID-keyed independent windows through shared desktop lifecycle");
        Wait(f.Projection(ids[0]).Binding!.AddAsync(Entry("A-only refresh")));
        check(ReferenceEquals(b,manager.LauncherWindowsForChecks[ids[1]])&&ReferenceEquals(third,manager.LauncherWindowsForChecks[ids[2]]),"Unrelated window identities survive another widget's entry update");
        f.External(d=> {for(int i=0;i<30;i++)d.Widgets[1].Root.Items.Add(new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Scroll "+i,LaunchTarget=new() {Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/scroll"+i}});});Application.DoEvents();
        using(var render=b.RenderBitmap(900,96)){}var viewport=Field<App.CalendarViewport>(b,"viewport");viewport.SetOffset(100);float scroll=viewport.ScrollOffset;
        Wait(c.PositionAsync(ids[0],c.State.Version,new(120,140)));
        check(scroll>0&&viewport.ScrollOffset==scroll&&ReferenceEquals(b,manager.LauncherWindowsForChecks[ids[1]]),"Updating A preserves B window and independent scroll offset");
        manager.SetActivitySuspended(true);check(manager.LauncherWindowsForChecks.Values.All(w=>Field<bool>(w,"suspended")),"Activity pause reaches every launcher window");manager.SetActivitySuspended(false);
        manager.SetTwitchPowerSuspended(true);check(manager.LauncherWindowsForChecks.Values.All(w=>Field<bool>(w,"powerSuspended")),"Power pause reaches every launcher window");manager.SetTwitchPowerSuspended(false);
        int keeps=f.Desktop.Keeps;typeof(App.WidgetManager).GetMethod("RestoreDesktopWidgetBand",Private)!.Invoke(manager,null);check(f.Desktop.Keeps>=keeps+3,"Desktop/Explorer repair includes every registered launcher");
        manager.SetWallpaperMode(App.WallpaperOperatingMode.Visitor);check(manager.LauncherWindowsForChecks.Count==3,"Visitor mode preserves independent launcher instances");manager.SetWallpaperMode(App.WallpaperOperatingMode.ImageSlideshow);
        Wait(c.SetWidgetEnabledAsync(ids[1],c.State.Version,true,false));check(b.IsDisposed&&manager.LauncherWindowsForChecks.Count==2&&ReferenceEquals(a,manager.LauncherWindowsForChecks[ids[0]]),"Deactivation disposes only its own window");
        Wait(c.SetWidgetEnabledAsync(ids[1],c.State.Version,false,true));check(manager.LauncherWindowsForChecks.Count==3&&!ReferenceEquals(b,manager.LauncherWindowsForChecks[ids[1]]),"Reactivation restores only the targeted persisted widget");
        App.WidgetEditSession? session=null;using var editor=new App.WidgetSettingsEditor(manager.Settings,preview:value=>session!.Preview(value));editor.ConfigureLauncher(()=>manager.LauncherEntries,manager.SaveLauncherEntries,c,manager.SelectLauncherWidget);manager.LauncherEntriesChanged+=editor.RefreshLauncherEntries;
        session=new(manager,editor.ReadWidgetSettings,editor.LoadSettings);session.Begin();var chooser=Field<ComboBox>(editor,"launcherWidgetChoice");check(chooser.Items.Count==3&&!session.IsDirty,"Settings show the complete collection without dirtying the draft");
        chooser.SelectedIndex=1;Field<NumericUpDown>(editor,"launcherColumns").Value=6;chooser.SelectedIndex=0;Field<NumericUpDown>(editor,"launcherColumns").Value=2;
        check(f.Projection(ids[0]).Columns==2&&f.Projection(ids[1]).Columns==6&&session.IsDirty,"Settings selection retains independent drafts while switching widgets");
        session.Discard();check(f.Projection(ids[0]).Columns==4&&f.Projection(ids[1]).Columns==4&&!session.IsDirty,"Global Discard drops only presentation drafts, not committed widget contents");
        chooser.SelectedIndex=1;Field<CheckBox>(editor,"launcherLocked").Checked=true;check(Wait(session.SaveAsync())&&f.Projection(ids[1]).Locked&&!f.Projection(ids[0]).Locked,"Settings Save commits selected independent lock without cross-widget overwrite");
        var create=(Task)typeof(App.WidgetSettingsEditor).GetMethod("ManageLauncherAsync",Private)!.Invoke(editor,[0])!;Pump(create);Guid added=c.Widgets.Last().Id;
        check(c.Widgets.Count==4&&manager.LauncherWindowsForChecks.ContainsKey(added)&&Field<ComboBox>(editor,"launcherWidgetChoice").Items.Count==4,"Settings create action publishes new empty widget and updates collection only after commit");
        editor.ConfirmLauncherRemovalForChecks=_=>true;Pump((Task)typeof(App.WidgetSettingsEditor).GetMethod("ManageLauncherAsync",Private)!.Invoke(editor,[1])!);
        check(c.Widgets.Count==3&&!manager.LauncherWindowsForChecks.ContainsKey(added)&&ids.All(id=>c.Widgets.Any(w=>w.Id==id)),"Confirmed settings remove deletes only selected new widget");
        using(var key=Registry.CurrentUser.OpenSubKey(f.Key))check((string?)key!.GetValue("OtherWidgetSentinel")=="unchanged"&&f.Legacy.Read()!.Raw.Contains("Legacy synthetic"),"Collection settings leave Legacy source and other widget values untouched");
        manager.LauncherEntriesChanged-=editor.RefreshLauncherEntries;Pump(manager.StopLauncherAsync());manager.Dispose();check(manager.LauncherWindowsForChecks.Count==0&&c.IsStopping,"Shutdown drains shared context and disposes every launcher window");
        check(messages.Count==0,"Multiple supported widgets do not trigger obsolete single-view errors");
    }
    private static void Activation(Action<bool,string> check)
    {
        using var f=new Fixture(migrate:true);var c=f.Context;var original=f.Document;var plan=new App.LauncherLegacyMigrationReader(f.Assets).Analyze(f.Legacy.Read()!,App.Localization.Get("LauncherTitle","de"));
        var approval=new App.LauncherProductionApproval {FormatVersion=2,ActivationApproved=true,MigrationApproved=false,Acknowledgement=App.LauncherProductionApproval.Confirmation,TargetSid="fixture",ProfileDirectory=f.Root,ResourceRoot=f.Root,RegistryPath=App.WidgetSettings.RegistryPath,LegacyHash=f.Legacy.Read()!.Hash,MigrationAnchor=original.Migration!.MigrationId,MigrationContextHash=plan.ContextHash,MinimumRevision=original.Revision,WidgetIds=original.Widgets.Select(w=>w.Id).ToArray()};
        check(!Reject(()=>approval.ValidateProfile("fixture",f.Root,f.Root)),"New activation format explicitly binds existing completed migration/context/profile");
        check(!Reject(()=>approval.VerifyState(c.State,f.Legacy.Read(),f.Assets,"de",f.Root)),"Completed original migrated collection passes format-2 lineage validation");
        Guid added=Guid.NewGuid();Wait(c.CreateWidgetAsync(c.State.Version,added,new(0,0,1800,1000)));
        check(!Reject(()=>approval.VerifyState(c.State,f.Legacy.Read(),f.Assets,"de",f.Root)),"Legitimate created widget needs no new per-ID startup approval");
        foreach(var w in c.Widgets.ToArray())Wait(c.RemoveWidgetAsync(w.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(w)));
        check(c.Widgets.Count==0&&!Reject(()=>approval.VerifyState(c.State,f.Legacy.Read(),f.Assets,"de",f.Root)),"Legitimate removal including last widget preserves restart authorization");
        var foreign=App.LauncherDocumentJson.DeepCopy(f.Document);foreign.Migration!.MigrationId=Guid.NewGuid();var state=App.LauncherRepositoryState.Decode(new(App.LauncherDocumentJson.Write(foreign)));
        check(Reject(()=>approval.VerifyState(state,f.Legacy.Read(),f.Assets,"de",f.Root)),"Foreign migration identity rejected despite well-formed document");
        foreign=App.LauncherDocumentJson.DeepCopy(f.Document);foreign.Migration=null;state=App.LauncherRepositoryState.Decode(new(App.LauncherDocumentJson.Write(foreign)));
        check(Reject(()=>approval.VerifyState(state,f.Legacy.Read(),f.Assets,"de",f.Root)),"Unrelated valid collection without approved lineage is rejected");
        check(Reject(()=>approval.VerifyState(App.LauncherRepositoryState.Decode(new("{corrupt")),f.Legacy.Read(),f.Assets,"de",f.Root)),"Corrupt collection never falls back to migration");
        approval.MigrationApproved=true;check(Reject(()=>approval.VerifyState(App.LauncherRepositoryState.Decode(null),f.Legacy.Read(),f.Assets,"de",f.Root)),"Format 2 refuses automatic remigration even with a stray migration flag");approval.MigrationApproved=false;
        state=App.LauncherRepositoryState.Decode(new(App.LauncherDocumentJson.Write(original)));check(Reject(()=>approval.VerifyState(state,f.Legacy.Read(),f.Assets,"de",f.Root)),"Older exchanged snapshot is blocked against newer verified backup history");
        string? contextHash=approval.MigrationContextHash;approval.MigrationContextHash=new string('A',64);check(Reject(()=>approval.VerifyState(c.State,f.Legacy.Read(),f.Assets,"de",f.Root)),"Wrong protected migration-context binding rejected");approval.MigrationContextHash=contextHash;
        approval.FormatVersion=1;check(Reject(()=>approval.VerifyState(c.State,f.Legacy.Read(),f.Assets,"de",f.Root)),"Existing format-1 approval keeps its original strict widget-ID contract");
        check(Reject(()=>approval.ValidateProfile("other-profile",f.Root,f.Root)),"Profile boundary remains unchanged across activation versions");
    }
    private static void Visual(Action<bool,string> check)
    {
        using var f=new Fixture(3);f.External(d=>
        {
            for(int i=0;i<3;i++)
            {
                var w=d.Widgets[i];w.Geometry.X=40+i*390;w.Geometry.Y=40+i*20;w.Presentation.Columns=2+i;w.Presentation.ShowNames=i!=2;w.Presentation.Style=(App.SystemWidgetStyle)(2-i);
                w.Root.Items.Clear();for(int n=0;n<i+2;n++)w.Root.Items.Add(new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Entwurf "+(i+1)+"."+(n+1),LaunchTarget=new() {Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/demo/"+i+"/"+n}});
            }
        });
        Pump(f.Context.StopAsync());f.Context=App.LauncherAggregateContext.CreateIsolated(f.Key,f.Root,f.Storage,showWindows:true);Wait(f.Context.InitializeAsync());
        using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:f.Context);manager.LauncherMessageSink=_=>{};manager.Start();Pump(manager.LauncherReady);
        using var host=new Form {Text="Schnellstarter 02A – isolierte synthetische Vorschau",ClientSize=new(1100,820),StartPosition=FormStartPosition.Manual,Location=new(1200,100),ShowInTaskbar=false};
        using var editor=new App.WidgetSettingsEditor(manager.Settings,preview:manager.Preview) {Dock=DockStyle.Fill};editor.ConfigureLauncher(()=>manager.LauncherEntries,manager.SaveLauncherEntries,f.Context,manager.SelectLauncherWidget);manager.LauncherEntriesChanged+=editor.RefreshLauncherEntries;
        host.Controls.Add(editor);host.Show();editor.SelectWidget("LauncherTitle");Application.DoEvents();
        check(manager.LauncherWindowsForChecks.Count==3&&manager.LauncherWindowsForChecks.Values.All(w=>w.Visible),"Isolated preview really shows three simultaneous independent launcher windows");
        var output=Path.GetFullPath(Path.Combine("docs","validation","quicklauncher-02a"));Directory.CreateDirectory(output);
        Capture("01-three-widgets.png","Drei unabhängige synthetische Schnellstarter",manager,editor,output);
        Pump((Task)typeof(App.WidgetSettingsEditor).GetMethod("ManageLauncherAsync",Private)!.Invoke(editor,[0])!);
        check(manager.LauncherWindowsForChecks.Count==4&&f.Context.Widgets.Last().Root.Items.Count==0,"Visual management create adds a fourth visible empty widget");
        Capture("02-created-widget.png","Erstellen: 3 → 4 Schnellstarter",manager,editor,output);
        editor.ConfirmLauncherRemovalForChecks=_=>true;Pump((Task)typeof(App.WidgetSettingsEditor).GetMethod("ManageLauncherAsync",Private)!.Invoke(editor,[1])!);
        check(manager.LauncherWindowsForChecks.Count==3,"Visual confirmed remove returns to three original widgets");
        Capture("03-removed-widget.png","Entfernen: 4 → 3 Schnellstarter",manager,editor,output);
        File.WriteAllText(Path.Combine(output,"preview.json"),JsonSerializer.Serialize(new {SyntheticOnly=true,RealWindowsShown=true,ProductionDesktopAttachment=false,Stages=new[]{3,4,3},Widgets=f.Context.Widgets.Select(w=>new {w.Id,w.Name,w.Geometry.X,w.Geometry.Y,Count=w.Root.Items.Count,w.Presentation.Columns,w.Presentation.ShowNames,Style=w.Presentation.Style.ToString()})},new JsonSerializerOptions {WriteIndented=true}));
        manager.LauncherEntriesChanged-=editor.RefreshLauncherEntries;host.Close();Pump(manager.StopLauncherAsync());
    }
    private static void Capture(string name,string title,App.WidgetManager manager,App.WidgetSettingsEditor editor,string output)
    {
        using var result=new Bitmap(1540,1160);using var g=Graphics.FromImage(result);g.Clear(Color.FromArgb(30,34,42));using var font=new Font("Segoe UI",12);g.DrawString(title,font,Brushes.White,18,8);
        int x=18;foreach(var pair in manager.LauncherWindowsForChecks)
        {
            var settings=manager.LauncherContext!.ProjectWidget(pair.Key);var cache=Field<Dictionary<string,Bitmap>>(pair.Value,"icons");
            foreach(var entry in settings.Entries) {if(cache.ContainsKey(entry.Target))continue;var icon=new Bitmap(32,32);using(var graphics=Graphics.FromImage(icon)) {graphics.Clear(Color.FromArgb(255,(x*3)%200+40,120));graphics.FillEllipse(Brushes.Gold,7,7,18,18);}cache[entry.Target]=icon;}
            using var bitmap=pair.Value.RenderBitmap(900,96);g.DrawImage(bitmap,x,58);g.DrawString($"Position ({settings.Location.X}, {settings.Location.Y})",font,Brushes.White,x,34);x+=bitmap.Width+22;
        }
        editor.Size=new(1100,820);editor.PerformLayout();using var ui=new Bitmap(editor.Width,editor.Height);editor.DrawToBitmap(ui,new(Point.Empty,ui.Size));g.DrawImage(ui,18,320);result.Save(Path.Combine(output,name));
    }
}
