extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;
using System.Diagnostics;
internal static class LauncherCompletionTests
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static T Field<T>(object value,string name)=>(T)value.GetType().GetField(name,Private)!.GetValue(value)!;
    static void Pump(Task task) {var timer=Stopwatch.StartNew();while(!task.IsCompleted){Application.DoEvents();Thread.Sleep(1);if(timer.ElapsedMilliseconds>45000)throw new TimeoutException();}task.GetAwaiter().GetResult();Application.DoEvents();}
    static T Wait<T>(Task<T> task){Pump(task);return task.GetAwaiter().GetResult();}
    static bool Reject(Action operation){try{operation();return false;}catch(IOException){return true;}}
    internal static void Run(Action<bool,string> check){Exception? error=null;var t=new Thread(()=>{try{Ui(check);}catch(Exception ex){error=ex;}});t.SetApartmentState(ApartmentState.STA);t.Start();t.Join();if(error!=null)throw new Exception("Completion integration",error);}
    sealed class Store(string path):App.ILauncherDocumentStore
    {
        readonly App.LauncherRegistryDocumentStore inner=new(path);internal bool Fail,ThrowAfter,UnreadableAfter;private bool written;internal void ArmUnreadable(){written=false;UnreadableAfter=true;}
        public string Identity=>inner.Identity;public IDisposable Acquire()=>inner.Acquire();public App.LauncherStoredValue? Read(){if(written&&UnreadableAfter)throw new IOException("Unresolved readback");return inner.Read();}public void Write(string json){if(Fail)throw new IOException("Synthetic failure");inner.Write(json);written=true;if(ThrowAfter)throw new IOException("Thrown after write");}
    }
    sealed class Fixture:IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N"),Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal readonly Store Storage;internal readonly App.LauncherManagedAssets Assets;internal App.LauncherAggregateContext Context;
        internal Fixture(bool migration=false,string language="de"){Directory.CreateDirectory(Root);Storage=new(Key);Assets=new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));using(var k=Registry.CurrentUser.CreateSubKey(Key)){k.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings {Enabled=true}));k.SetValue("OtherWidgetSentinel","unchanged");}if(!migration)using(var repo=Repository()) {if(!repo.Initialize(new(){Widgets=Enumerable.Range(0,3).Select(i=>new App.LauncherWidgetSettings {Id=Guid.NewGuid(),Name="Schnellstarter "+(i+1),Enabled=true}).ToList()}).Confirmed)throw new IOException();}Language=language;Context=Open();Wait(Context.InitializeAsync());}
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
        using(var f=new Fixture())
        {
            var c=f.Context;var original=c.Widgets[0];var id=original.Id;
            check(Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,1900,1100))).Confirmed&&c.Widgets.Last().Root.Items.Count==0,"Empty widget duplicates in one confirmed collection transaction");
            f.External(d=> {var w=d.Widgets[0];w.Name="Entwicklung 📌";w.Enabled=false;w.Locked=true;w.Presentation=new(){Style=App.SystemWidgetStyle.Minimal,ShowTitle=false,ShowNames=false,IconSize=64,Columns=6,LegacyLayout=false,MaximumHeight=750};w.Geometry.Width=650;w.Geometry.Height=520;for(int n=0;n<150;n++)w.Root.Items.Add(new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Synthetic "+n,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Program,Target=Path.Combine(f.Root,"synthetic.exe"),Arguments="--synthetic",WorkingDirectory=f.Root}});});
            string before=JsonSerializer.Serialize(c.Widgets[0]);c.BeginPresentation(id);var draft=f.Project(id);draft.DisplayTitle="Unconfirmed name";draft.IconSize=24;draft.ShowTitle=true;c.Preview(draft);
            var result=Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,2200,1400)));var copy=c.Widgets.Single(w=>w.Id==result.CreatedWidgetId);
            check(result.Confirmed&&copy.Root.Items.Count==150&&copy.Enabled&&!copy.Locked,"Large copy is complete, enabled and unlocked");
            check(copy.Name=="Entwicklung 📌 (Kopie)"&&copy.Presentation.IconSize==64&&!copy.Presentation.ShowTitle&&copy.Geometry.Width==650&&copy.Geometry.Height==520,"Copy uses confirmed properties rather than presentation overlay");
            check(JsonSerializer.Serialize(c.Widgets[0])==before&&f.Project(id).DisplayTitle=="Unconfirmed name","Original confirmed bytes and its open preview remain unchanged");
            var a=c.Widgets[0];var b=copy;check(JsonSerializer.Serialize(a.Presentation)==JsonSerializer.Serialize(b.Presentation)&&a.Root.Items.Cast<App.SingleLauncherItem>().Zip(b.Root.Items.Cast<App.SingleLauncherItem>()).All(pair=>JsonSerializer.Serialize(pair.First.LaunchTarget)==JsonSerializer.Serialize(pair.Second.LaunchTarget)),"Copy preserves every presentation, target, argument and working-directory field");
            var all=c.Widgets.Select(w=>w.Id).Concat(c.Widgets.SelectMany(w=>w.Root.Items.Select(i=>i.Id))).ToArray();check(all.Distinct().Count()==all.Length,"All copied widget and item identities globally unique");
            copy.Root.Items[0].Name="Detached";copy.Presentation.IconSize=24;check(c.Widgets.Single(w=>w.Id==copy.Id).Root.Items[0].Name!="Detached"&&c.Widgets[0].Presentation.IconSize==64,"Copy model objects are independent and detached");
            check(copy.Geometry.X>=0&&copy.Geometry.Y>=0&&copy.Geometry.X+650<=2200&&copy.Geometry.Y+520<=1400,"Placement honors actual individual dimensions and screen bounds");
            result=Wait(c.DuplicateWidgetAsync(copy.Id,c.State.Version,new(0,0,2200,1400)));check(c.Widgets.Single(w=>w.Id==result.CreatedWidgetId).Name=="Entwicklung 📌 (Kopie 2)","Copy of copy increments localized copy suffix without nesting");
            f.External(d=>d.Widgets[0].Name=new string('長',158)+"📌");result=Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,2200,1400)));check(App.LauncherAppearance.ValidTitle(c.Widgets.Single(w=>w.Id==result.CreatedWidgetId).Name),"Long Unicode copy name fits title budget without splitting grapheme");
            f.External(d=>d.Widgets[0].Name="Invalid\nTitle");result=Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,2200,1400)));check(result.Confirmed&&App.LauncherAppearance.ValidTitle(c.Widgets.Single(w=>w.Id==result.CreatedWidgetId).Name)&&c.Widgets[0].Name=="Invalid\nTitle","Invalid legacy source title gets a valid localized copy name without mutating original");
            int count=c.Widgets.Count;string stable=App.LauncherDocumentJson.Write(c.State.GetDocument()!);f.Storage.Fail=true;result=Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,2200,1400)));f.Storage.Fail=false;check(!result.Confirmed&&c.Widgets.Count==count&&stable==App.LauncherDocumentJson.Write(c.State.GetDocument()!),"Failed duplicate creates no phantom or partial copy and changes no original");
            c.CancelPresentation();var pending1=c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,2200,1400));var pending2=c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,2200,1400));var one=Wait(pending1);var two=Wait(pending2);check(one.Confirmed&&two.Confirmed&&one.CreatedWidgetId!=two.CreatedWidgetId,"Concurrent duplication results carry their own created identity");
            string expected=App.LauncherDocumentJson.Write(c.State.GetDocument()!);Pump(c.StopAsync());f.Context=f.Open();Wait(f.Context.InitializeAsync());check(expected==App.LauncherDocumentJson.Write(f.Context.State.GetDocument()!),"Complete duplicate collection persists after restart");
        }
        using(var en=new Fixture(language:"en")){var result=Wait(en.Context.DuplicateWidgetAsync(en.Context.Widgets[0].Id,en.Context.State.Version,new(0,0,1800,1000)));check(en.Context.Widgets.Single(w=>w.Id==result.CreatedWidgetId).Name.EndsWith(" (Copy)"),"English localized copy name");}
        NestedIds(check);ResourcesAndTickets(check);Recovery(check);Diagnostics(check);Crashes(check);Visual(check);
    }
    static void NestedIds(Action<bool,string> check)
    {
        var single=new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Nested synthetic",LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/nested"}};
        var multi=new App.MultiLauncherItem {Id=Guid.NewGuid(),Name="Future model fixture",Jobs=[new(){Id=Guid.NewGuid(),LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Program,Target="synthetic.exe",Arguments="--fixture"}}]};
        var folder=new App.FolderLauncherItem {Id=Guid.NewGuid(),Name="Model fixture only",Content=new(){Items=[single,multi]}};var widget=new App.LauncherWidgetSettings {Id=Guid.NewGuid(),Name="Model fixture",Root=new(){Items=[folder]}};
        var copy=App.LauncherDocumentJson.Duplicate(widget);var copied=(App.FolderLauncherItem)copy.Root.Items[0];var copiedMulti=(App.MultiLauncherItem)copied.Content.Items[1];
        check(copy.Id!=widget.Id&&copied.Id!=folder.Id&&copied.Content.Items[0].Id!=single.Id&&copiedMulti.Id!=multi.Id&&copiedMulti.Jobs[0].Id!=multi.Jobs[0].Id,"Existing deep-copy helper renews nested item and job identities without implementing folder UI");
        copiedMulti.Jobs[0].LaunchTarget.Arguments="changed";check(multi.Jobs[0].LaunchTarget.Arguments=="--fixture","Nested copied target objects are detached");
    }
    static void Diagnostics(Action<bool,string> check)
    {
        foreach(string key in new[]{"LauncherRecoveryCorrupt","LauncherRecoveryForeign","LauncherRecoveryMissing","LauncherRecoveryUnresolved","LauncherRecoveryUnsupported","LauncherRecoveryStorage"})check(App.Localization.Get(key,"de")!=key&&App.Localization.Get(key,"en")!=key,"Privacy-safe DE/EN diagnostic available: "+key);
        using var f=new Fixture(true);var approval=Approval(f);Pump(f.Context.StopAsync());using(var repo=new App.LauncherRepository(f.Storage,new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets),f.Assets,recovery:new(f.Root,approval.RecoveryBinding(f.Root)))) {f.Storage.Fail=true;repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name="Failure";return App.LauncherOperationDecision.Applied;});f.Storage.Fail=false;}
        var backups=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets);
        foreach(string directory in Directory.GetDirectories(Path.Combine(f.Root,"Backups")))if(backups.Read(Guid.Parse(Path.GetFileName(directory))).Manifest.FormatVersion==1){if(!Path.GetFullPath(directory).StartsWith(Path.GetFullPath(f.Root)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new IOException();Directory.Delete(directory,true);}
        check(Reject(()=>Verify(f,approval)),"Missing retained backup witness cannot be replaced by journal hashes alone");
        using(var key=Registry.CurrentUser.CreateSubKey(f.Key))key.SetValue("LauncherWidgetConfigurationV2","{broken");check(Reject(()=>Verify(f,approval)),"Damaged document is not remigrated despite valid legacy original");
    }
    static void ResourcesAndTickets(Action<bool,string> check)
    {
        using var f=new Fixture();var c=f.Context;string link=Path.Combine(f.Root,"Shortcuts",Guid.NewGuid().ToString("N")+".lnk"),icon=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");Directory.CreateDirectory(Path.GetDirectoryName(link)!);Directory.CreateDirectory(Path.GetDirectoryName(icon)!);File.WriteAllText(link,"Synthetic shortcut bytes");using(var image=new Bitmap(32,32))image.Save(icon);
        f.External(d=> {d.Widgets[0].Root.Items=[new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Shared",CustomIcon=icon,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.ShellShortcut,Target=link,ManagedShortcut=true}}];});
        var id=c.Widgets[0].Id;var result=Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,1800,1000)));Guid copied=result.CreatedWidgetId!.Value;var entry=f.Project(copied).Entries.Single();
        check(entry.Target==link&&entry.CustomIcon==icon&&Directory.GetFiles(Path.GetDirectoryName(link)!).Length==1,"Duplicate references immutable owned resources without redundant files");
        string next=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");File.Copy(icon,next);check(Wait(f.Project(copied).Binding!.EditAsync(entry,entry with{CustomIcon=next},true)).Confirmed&&f.Project(id).Entries.Single().CustomIcon==icon,"Changing copied custom icon is copy-on-write and preserves original");
        string incoming=Path.Combine(f.Root,"new-source.lnk");File.WriteAllText(incoming,"New synthetic shortcut");entry=f.Project(copied).Entries.Single();check(Wait(f.Project(copied).Binding!.EditAsync(entry,entry with{Target=incoming})).Confirmed&&f.Project(id).Entries.Single().Target==link&&File.ReadAllText(link)=="Synthetic shortcut bytes","Changing copied managed shortcut imports new file rather than mutating shared source");
        var web=new App.LauncherEntry(Guid.NewGuid(),"Website","https://example.invalid/shared");Wait(f.Project(id).Binding!.AddAsync(web));var ticket=c.Ticket(web.Id)!;result=Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,1800,1000)));var webCopy=f.Project(result.CreatedWidgetId!.Value).Entries.Single(e=>e.Target==web.Target);
        check(Wait(c.ApplyAssetAsync(ticket,icon)).Confirmed&&f.Project(result.CreatedWidgetId.Value).Entries.Single(e=>e.Id==webCopy.Id).Favicon==null,"Old async result updates original identity only, never fresh duplicate IDs");
        ticket=c.Ticket(web.Id)!;Wait(c.SetWidgetEnabledAsync(id,c.State.Version,true,false));Wait(c.SetWidgetEnabledAsync(id,c.State.Version,false,true));check(!Wait(c.ApplyAssetAsync(ticket,next)).Confirmed,"Activation generation invalidates request across disable and re-enable");
        var program=new App.LauncherEntry(Guid.NewGuid(),"Program",Path.Combine(f.Root,"synthetic.exe"));Wait(f.Project(id).Binding!.AddAsync(program));ticket=c.Ticket(program.Id)!;f.External(d=>((App.SingleLauncherItem)d.Widgets[0].Root.Items.Single(i=>i.Id==program.Id)).LaunchTarget.WorkingDirectory=f.Root);check(!Wait(c.ApplyAssetAsync(ticket,null,"Wrong metadata",true)).Confirmed,"Full target definition guard rejects intervening metadata change");
        var owner=c.Widgets.Single(w=>w.Id==id);Wait(c.RemoveWidgetAsync(id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(owner)));check(File.Exists(icon)&&File.Exists(link)&&Wait(c.InspectResourcesAsync()).RetainedPaths.Contains(icon),"Removing original retains copied, draft and backup resources");
        owner=c.Widgets.Single(w=>w.Id==copied);Wait(c.RemoveWidgetAsync(copied,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(owner)));check(File.Exists(icon)&&File.Exists(link),"Removing copy never activates resource cleanup");
        using var k=Registry.CurrentUser.OpenSubKey(f.Key);check((string?)k!.GetValue("OtherWidgetSentinel")=="unchanged","Duplication leaves other widget configuration intact");
    }
    static App.LauncherProductionApproval Approval(Fixture f)
    {
        var d=f.Context.State.GetDocument()!;var legacy=new App.LauncherRegistryLegacySource(f.Key);var plan=new App.LauncherLegacyMigrationReader(f.Assets).Analyze(legacy.Read()!,App.Localization.Get("LauncherTitle","de"));
        return new(){FormatVersion=2,TargetSid="fixture",ProfileDirectory=f.Root,ResourceRoot=f.Root,RegistryPath=f.Key,LegacyHash=legacy.Read()!.Hash,MigrationAnchor=d.Migration!.MigrationId,MigrationContextHash=plan.ContextHash,MinimumRevision=d.Revision,WidgetIds=d.Widgets.Select(w=>w.Id).ToArray()};
    }
    static void Verify(Fixture f,App.LauncherProductionApproval approval)
    {using var repo=f.Repository();approval.VerifyState(repo.Load(),new App.LauncherRegistryLegacySource(f.Key).Read(),f.Assets,"de",f.Root);}
    static void Recovery(Action<bool,string> check)
    {
        using(var fresh=new Fixture(true)){var legacyApproval=Approval(fresh);legacyApproval.FormatVersion=1;check(!Reject(()=>Verify(fresh,legacyApproval)),"Format 1 remains compatible with its original nonjournalled profile");}
        using(var f=new Fixture(true))
        {
            var approval=Approval(f);Pump(f.Context.StopAsync());var journal=new App.LauncherRecoveryJournal(f.Root,approval.RecoveryBinding(f.Root));
            using(var repo=new App.LauncherRepository(f.Storage,new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets),f.Assets,recovery:journal))
            {
                f.Storage.Fail=true;for(int n=0;n<25;n++){var state=repo.Load();var result=repo.Commit(state.Version!,d=>{d.Widgets[0].Name="Try "+n;return App.LauncherOperationDecision.Applied;});check(result.Status==App.LauncherCommitStatus.WriteFailed&&result.ErrorCode=="OldValueConfirmed","Repeated failed write has durable unchanged readback outcome");}
                f.Storage.Fail=false;check(!Reject(()=>Verify(f,approval)),"Format 2 restarts after repeated ordinary failed writes despite retained equal revisions");
                check(Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Length<=20,"Normal backup retention remains bounded with completed journal history");
                f.Storage.ThrowAfter=true;var next=repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name="Confirmed";return App.LauncherOperationDecision.Applied;});f.Storage.ThrowAfter=false;check(next.Confirmed&&!Reject(()=>Verify(f,approval)),"Write that throws after actual storage is confirmed by readback and completion evidence");
                var backup=Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Select(p=>new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets).Read(Guid.Parse(Path.GetFileName(p)))).First(p=>p.Manifest.FormatVersion==1&&p.Manifest.Revision==0);
                var restored=repo.Restore(backup.Manifest.Id,repo.Load().Stored!.Hash);check(restored.Confirmed&&repo.Load().Version!.Revision==2&&!Reject(()=>Verify(f,approval)),"Explicit valid-lineage restore uses new monotonic revision and its own completion evidence");
            }
            var record=Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.complete.json").First();var bytes=File.ReadAllBytes(record);File.WriteAllText(record,"{broken");check(Reject(()=>Verify(f,approval)),"Corrupt completion evidence blocks startup");File.WriteAllBytes(record,bytes);
            File.Delete(record);check(Reject(()=>Verify(f,approval)),"Missing completion remains unresolved even when document hash matches");File.WriteAllBytes(record,bytes);
            check(new App.LauncherRecoveryJournal(f.Root,"different-binding").GetType()!=null&&Reject(()=>new App.LauncherRecoveryJournal(f.Root,"different-binding").Inspect(App.LauncherRepositoryState.Decode(f.Storage.Read()))),"Foreign store or migration binding rejected");
            var file=Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.intent.json").First();var raw=File.ReadAllBytes(file);var envelope=JsonSerializer.Deserialize<Dictionary<string,string>>(raw)!;var payload=System.Text.Json.Nodes.JsonNode.Parse(envelope["Payload"])!;payload["NewRevision"]=999;string json=payload.ToJsonString();File.WriteAllText(file,JsonSerializer.Serialize(new{Payload=json,Hash=App.LauncherBackupStore.Hash(System.Text.Encoding.UTF8.GetBytes(json))}));check(Reject(()=>Verify(f,approval)),"Checksummed but contradictory transition is still rejected");File.WriteAllBytes(file,raw);
            string recovery=Path.Combine(f.Root,"Recovery");check(!Directory.GetFiles(recovery).Any(p=>File.ReadAllText(p).Contains("example.invalid")||File.ReadAllText(p).Contains("--synthetic")),"Recovery evidence contains hashes and technical identities, no private launch definitions");
        }
        using(var f=new Fixture(true))
        {
            var approval=Approval(f);Pump(f.Context.StopAsync());using var repo=new App.LauncherRepository(f.Storage,new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets),f.Assets,recovery:new(f.Root,approval.RecoveryBinding(f.Root),2));f.Storage.Fail=true;
            for(int n=0;n<2;n++)repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name="Budget "+n;return App.LauncherOperationDecision.Applied;});
            int before=Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Length;var blocked=repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name="Beyond";return App.LauncherOperationDecision.Applied;});f.Storage.Fail=false;
            check(blocked.Status==App.LauncherCommitStatus.WriteFailed&&Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Length==before+1&&Directory.GetDirectories(f.Root,"RecoveryHistory-*").Length==1&&!Reject(()=>Verify(f,approval)),"R20 archives a full proven segment and continues without losing restart evidence");
        }
        using(var f=new Fixture(true))
        {
            var approval=Approval(f);Pump(f.Context.StopAsync());using var repo=new App.LauncherRepository(f.Storage,new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets),f.Assets,recovery:new(f.Root,approval.RecoveryBinding(f.Root)));f.Storage.ArmUnreadable();
            var result=repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name="Unknown";return App.LauncherOperationDecision.Applied;});f.Storage.UnreadableAfter=false;
            check(result.Status==App.LauncherCommitStatus.Indeterminate&&Reject(()=>Verify(f,approval)),"Unresolved readback is never treated as confirmed or automatically replayed");
            check(repo.ResolveUncertain().Status==App.LauncherLoadStatus.Indeterminate,"Journal cannot be cleared by merely rereading a matching document");
            approval.FormatVersion=1;check(Reject(()=>Verify(f,approval)),"Format 1 cannot bypass an existing format-2 recovery history");
        }
    }
    internal static int Child(string key,string root,string checkpoint,string behavior)
    {
        App.LauncherAggregateContext.ValidateIsolation(key,root);var approval=JsonSerializer.Deserialize<App.LauncherProductionApproval>(File.ReadAllText(Path.Combine(root,"test-approval.json")))!;
        var store=new Store(key){Fail=behavior=="fail"};var assets=new App.LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
        using var repo=new App.LauncherRepository(store,new App.LauncherBackupStore(Path.Combine(root,"Backups"),assets),assets,checkpoint:point=>{if(point==checkpoint){File.WriteAllText(Path.Combine(root,"kill-ready.txt"),point);Thread.Sleep(Timeout.Infinite);}},recovery:new(root,approval.RecoveryBinding(root)));
        var result=repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name="Child synthetic change";return App.LauncherOperationDecision.Applied;});return result.Confirmed?0:1;
    }
    static void Crashes(Action<bool,string> check)
    {
        foreach(var point in new[]{"BackupComplete","RecoveryPrepared","BeforeWrite","AfterWrite","BeforeReadback","RecoveryNewConfirmed","RecoveryOldConfirmed","CommitConfirmed"})
        {
            using var f=new Fixture(true);var approval=Approval(f);Pump(f.Context.StopAsync());File.WriteAllText(Path.Combine(f.Root,"test-approval.json"),JsonSerializer.Serialize(approval));
            var start=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden};if(Path.GetFileNameWithoutExtension(start.FileName).Equals("dotnet",StringComparison.OrdinalIgnoreCase))start.ArgumentList.Add(typeof(LauncherCompletionTests).Assembly.Location);
            foreach(var arg in new[]{"--launcher-completion-child",f.Key,f.Root,point,point=="RecoveryOldConfirmed"?"fail":"write"})start.ArgumentList.Add(arg);
            using var process=Process.Start(start)!;var timer=Stopwatch.StartNew();while(!File.Exists(Path.Combine(f.Root,"kill-ready.txt"))&&!process.HasExited&&timer.ElapsedMilliseconds<25000){Application.DoEvents();Thread.Sleep(10);}bool reached=File.Exists(Path.Combine(f.Root,"kill-ready.txt"));if(!process.HasExited){process.Kill(true);process.WaitForExit();}check(reached,"Controlled process reaches "+point);
            bool accepted=!Reject(()=>Verify(f,approval));check(accepted==(point is "RecoveryNewConfirmed" or "RecoveryOldConfirmed" or "CommitConfirmed"),"Crash restart requires durable terminal evidence at "+point);
        }
    }
    sealed class Counter {internal int Requests;internal bool Invalid;internal readonly byte[] Image;internal Counter(){using var image=new Bitmap(32,32);using var stream=new MemoryStream();image.Save(stream,System.Drawing.Imaging.ImageFormat.Png);Image=stream.ToArray();}}
    sealed class Http(Counter counter):HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)
        {
            Interlocked.Increment(ref counter.Requests);await Task.Delay(20,token);var response=new HttpResponseMessage(System.Net.HttpStatusCode.OK);
            response.Content=request.RequestUri!.AbsolutePath.EndsWith(".ico")?new ByteArrayContent(counter.Invalid?[]:counter.Image):new StringContent("<html><title>Synthetic</title></html>");return response;
        }
    }
    static void SharedDownloads(Action<bool,string> check)
    {
        using var f=new Fixture();Pump(f.Context.StopAsync());var counter=new Counter();f.Context=App.LauncherAggregateContext.CreateIsolated(f.Key,f.Root,f.Storage,httpFactory:()=>new Http(counter));Wait(f.Context.InitializeAsync());var c=f.Context;var id=c.Widgets[0].Id;
        Wait(f.Project(id).Binding!.AddAsync(new(Guid.NewGuid(),"Same site","https://shared.example.test/")));var duplicate=Wait(c.DuplicateWidgetAsync(id,c.State.Version,new(0,0,1800,1000)));c.QueueMissingFavicons();
        var jobs=Field<HashSet<Task>>(c,"jobs");Task[] pending;lock(jobs)pending=jobs.ToArray();Pump(Task.WhenAll(pending));Pump(c.DrainAsync());
        check(counter.Requests==2,"Concurrent identical website needs one page/icon fetch across original and duplicate");
        check(f.Project(id).Entries.Single().Favicon!=null&&f.Project(id).Entries.Single().Favicon==f.Project(duplicate.CreatedWidgetId!.Value).Entries.Single().Favicon,"Shared immutable download applied through each current entry identity");
        string oldFile=f.Project(id).Entries.Single().Favicon!;File.WriteAllText(oldFile,"Synthetic corrupt cache fault");var shared=typeof(App.LauncherAggregateContext).GetMethod("SharedFaviconAsync",Private)!;string? replacement=Wait((Task<string?>)shared.Invoke(c,["https://shared.example.test/",CancellationToken.None])!);
        check(counter.Requests==4&&replacement!=null&&replacement!=oldFile&&File.Exists(oldFile),"Corrupt shared cached image requests a fresh immutable file without overwriting old resource");
        counter.Invalid=true;int before=counter.Requests;Wait((Task<string?>)shared.Invoke(c,["https://missing.example.test/",CancellationToken.None])!);int failed=counter.Requests;Wait((Task<string?>)shared.Invoke(c,["https://missing.example.test/",CancellationToken.None])!);
        check(failed>before&&counter.Requests==failed,"Failed URL results are coalesced during retry cooldown");
    }
    static void Visual(Action<bool,string> check)
    {
        SharedDownloads(check);
        using var f=new Fixture();f.External(d=>{d.Widgets=d.Widgets.Take(1).ToList();var w=d.Widgets[0];w.Name="Entwicklung";w.Geometry.X=30;w.Geometry.Y=30;w.Geometry.Width=360;w.Geometry.Height=300;w.Presentation.LegacyLayout=false;w.Presentation.Columns=3;w.Presentation.IconSize=48;w.Root.Items=Enumerable.Range(1,4).Select(n=>(App.LauncherItem)new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Synthetisch "+n,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+n}}).ToList();});
        Pump(f.Context.StopAsync());f.Context=f.Open(true);Wait(f.Context.InitializeAsync());var c=f.Context;var source=c.Widgets[0].Id;string original=JsonSerializer.Serialize(c.Widgets[0]);
        using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:c);var messages=new List<string>();manager.LauncherMessageSink=messages.Add;manager.Start();Pump(manager.LauncherReady);
        using var host=new Form {ClientSize=new(1100,1000),StartPosition=FormStartPosition.Manual,Location=new(100,50),ShowInTaskbar=false};using var editor=new App.WidgetSettingsEditor(manager.Settings,preview:manager.Preview){Dock=DockStyle.Fill};editor.ConfigureLauncher(()=>manager.LauncherEntries,manager.SaveLauncherEntries,c,manager.SelectLauncherWidget);manager.LauncherEntriesChanged+=editor.RefreshLauncherEntries;manager.LauncherSelectionRequested=editor.SelectLauncherWidget;host.Controls.Add(editor);host.Show();editor.SelectWidget("LauncherTitle");manager.SetEditing(true);Application.DoEvents();
        var sourceWindow=manager.LauncherWindowsForChecks[source];typeof(App.LauncherWidgetForm).GetMethod("ShowMenu",Private)!.Invoke(sourceWindow,[null]);var menu=Field<ContextMenuStrip>(sourceWindow,"menu");
        var action=menu.Items.OfType<ToolStripMenuItem>().Single(item=>item.Text==App.Localization.Get("LauncherDuplicate","de"));action.PerformClick();menu.Close();Pump(c.DrainAsync());Application.DoEvents();
        check(c.Widgets.Count==2&&manager.SelectedLauncherWidgetId!=source,"Desktop context-menu duplication selects confirmed copy in open settings");
        Guid copy=manager.SelectedLauncherWidgetId;var output=Path.GetFullPath("docs/validation/quicklauncher-02c");Directory.CreateDirectory(output);Capture("01-original-and-copy.png",source,copy,manager,output);
        c.BeginPresentation(copy);var p=f.Project(copy);p.DisplayTitle="Individuelle Kopie";p.ShowTitle=false;p.IconSize=24;p.ShowNames=false;p.LogicalSize=new(280,190);c.Preview(p);check(Wait(c.CommitPresentationAsync(copy)).Confirmed&&JsonSerializer.Serialize(c.Widgets.Single(w=>w.Id==source))==original,"Individually edited copy preserves original confirmed bytes");Application.DoEvents();Capture("02-edited-copy.png",source,copy,manager,output);
        var copyWindow=manager.LauncherWindowsForChecks[copy];typeof(App.LauncherWidgetForm).GetMethod("ShowMenu",Private)!.Invoke(copyWindow,[null]);menu=Field<ContextMenuStrip>(copyWindow,"menu");check(menu.Items.OfType<ToolStripMenuItem>().Any(item=>item.Text==App.Localization.Get("LauncherDuplicate","de")),"Duplicate context action remains available without root title");using(var image=new Bitmap(menu.Width,menu.Height)){menu.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(Path.Combine(output,"04-untitled-context-menu.png"));}menu.Close();
        editor.SelectLauncherWidget(source);Pump((Task)typeof(App.WidgetSettingsEditor).GetMethod("ManageLauncherAsync",Private)!.Invoke(editor,[3])!);check(c.Widgets.Count==3&&Field<ComboBox>(editor,"launcherWidgetChoice").SelectedIndex==2,"Settings duplication selects newly confirmed widget");
        using(var image=new Bitmap(editor.Width,editor.Height)){editor.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(Path.Combine(output,"03-settings-duplicate.png"));}
        f.Storage.Fail=true;sourceWindow.DuplicateWidget!();var pendingJobs=Field<HashSet<Task>>(c,"jobs");Task[] pending;lock(pendingJobs)pending=pendingJobs.ToArray();Pump(Task.WhenAll(pending));Pump(c.DrainAsync());f.Storage.Fail=false;
        check(c.Widgets.Count==3&&manager.LauncherWindowsForChecks.Count==3&&messages.Count==1,"Failed observed context-menu operation creates no phantom and reports exactly once");messages.Clear();
        File.WriteAllText(Path.Combine(output,"preview.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,RealWindowsShown=true,SourceId=source,Copies=c.Widgets.Where(w=>w.Id!=source).Select(w=>new{w.Id,w.Name,w.Presentation,w.Geometry})},new JsonSerializerOptions{WriteIndented=true}));
        manager.LauncherEntriesChanged-=editor.RefreshLauncherEntries;host.Close();Pump(manager.StopLauncherAsync());manager.Dispose();check(messages.Count==0,"Duplication UI has no unexpected warnings or phantom windows");
    }
    static void Capture(string name,Guid source,Guid copy,App.WidgetManager manager,string output)
    {
        using var image=new Bitmap(1100,600);using var g=Graphics.FromImage(image);using var font=new Font("Segoe UI",12);g.Clear(Color.FromArgb(30,34,42));int x=20;foreach(var id in new[]{source,copy}){using var render=manager.LauncherWindowsForChecks[id].RenderBitmap(700,96,1100);g.DrawString(id==source?"Original – unverändert":"Bestätigte Kopie",font,Brushes.White,x,12);g.DrawImage(render,x,44);x+=render.Width+30;}image.Save(Path.Combine(output,name));
    }
}
