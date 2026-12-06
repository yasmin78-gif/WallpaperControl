extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Text.Json;
using static LauncherPhase03DTests;

internal static partial class LauncherRecoveryTests
{
    internal sealed class Profile:IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N"),Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal App.LauncherRegistryDocumentStore Store=>new(Key);internal App.LauncherRegistryLegacySource Legacy=>new(Key);internal App.LauncherStartupIdentity Identity=>new("fixture-sid",Root,Root,Key);internal App.LauncherManagedAssets Assets=>new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));
        internal Profile(bool migrated=false){Directory.CreateDirectory(Root);if(migrated){using var key=Registry.CurrentUser.CreateSubKey(Key);key.SetValue(App.LauncherRegistryLegacySource.ValueName,JsonSerializer.Serialize(new App.LauncherSettings{Enabled=true,Entries=[new(Guid.NewGuid(),"Synthetisch","https://example.invalid")] }));}App.LauncherRegularStartup.Prepare(Identity,Store,Legacy,"de",_=>true);}
        internal App.LauncherRecoveryOrigin Origin=>App.LauncherRecoveryOrigin.Read(Identity,Legacy.Read(),Assets);internal string Binding=>Origin.Binding(Root);
        internal App.LauncherRecoveryService Service(Action<string>? point=null)=>new(Identity,Store,Legacy,()=>App.LauncherAggregateContext.RequireRecoveryOwner(Store.Identity),"de",point);
        internal App.LauncherRepository Repository(int budget=4096,Action<string>? point=null)=>new(Store,new App.LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets,checkpoint:point,recovery:new App.LauncherRecoveryJournal(Root,Binding,budget,Origin.Session.Native!=null,point));
        internal App.LauncherCommitResult Change(string text,int budget=4096,Action<string>? point=null){using var repo=Repository(budget,point);return repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name=text;return App.LauncherOperationDecision.Applied;});}
        internal bool Starts(){try{App.LauncherRegularStartup.InspectExisting(Identity,App.LauncherRepositoryState.Decode(Store.Read()),Legacy.Read(),Assets,"en");return true;}catch(Exception){return false;}}
        public void Dispose(){Registry.CurrentUser.DeleteSubKeyTree(Key,false);if(Directory.Exists(Root))Directory.Delete(Root,true);}
    }
    internal static void Run(Action<bool,string> check)
    {
        foreach(bool migrated in new[]{false,true})
        {
            using(var f=new Profile(migrated))
            {
                string raw=f.Store.Read()!.Raw;var inventory=App.LauncherRecoverySafety.Signature(App.LauncherRecoverySafety.Inventory(f.Root));var d=f.Service().Diagnose();check(d.Healthy&&f.Store.Read()!.Raw==raw&&App.LauncherRecoverySafety.Signature(App.LauncherRecoverySafety.Inventory(f.Root))==inventory,"Healthy diagnosis is fully read-only and does not migrate or create backups");
                for(int n=0;n<7;n++)check(f.Change("Rotation "+n,2).Confirmed,"R20 passes active segment budget without losing monotonic commits");
                check(Directory.GetDirectories(f.Root,"RecoveryHistory-*").Length==3&&new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:!migrated).Inspect(App.LauncherRepositoryState.Decode(f.Store.Read())).Count==7&&f.Starts(),"R20 retains all sealed history and full restart evidence across generations");
            }
            foreach(string point in new[]{"RecoveryPrepared","BeforeReadback"})using(var f=new Profile(migrated))
            {
                string before=f.Store.Read()!.Raw;f.Change("Nach Unterbrechung",point:p=>{if(p==point)throw new IOException("Isolated interruption");});check(!f.Starts(),"Unfinished original transaction remains blocked before explicit review");
                var service=f.Service();var d=service.Diagnose();check(d.ContinueKind==(point=="RecoveryPrepared"?"CompleteOld":"CompleteNew"),"Diagnosis offers only exact proven old/new completion");string current=f.Store.Read()!.Raw;check(service.Execute(d).Confirmed&&f.Store.Read()!.Raw==current&&f.Starts(),"Explicit continuation confirms original intent without replaying or rewriting data");check(point!="RecoveryPrepared"||current==before,"Old confirmation never applies the interrupted structural mutation");
            }
            using(var f=new Profile(migrated))
            {
                f.Change("Sicherung eins");f.Change("Sicherung zwei");f.Store.Write("{broken");var service=f.Service();var d=service.Diagnose();check(!d.Healthy&&!d.Readable&&d.CanRestore&&d.Backups.Count>0,"Damaged current data offers only verified profile-linked backups");var selected=d.Backups.OrderByDescending(b=>b.Revision).First();var result=service.Execute(d,selected.Id);check(result.Confirmed&&f.Starts(),"Explicit protected checkpoint restore repairs corrupt data and passes normal startup");long revision=App.LauncherRepositoryState.Decode(f.Store.Read()).Version!.Revision;check(revision>2&&f.Change("Nach Recovery").Confirmed&&f.Starts(),"Restored state is monotonic and regular central writer continues in new generation");
                var export=JsonSerializer.Serialize(service.Export(service.Diagnose()));check(!export.Contains(f.Root)&&!export.Contains("example.invalid")&&!export.Contains("--"),"Explicit diagnosis export contains no raw values, private paths or program arguments");
            }
        }
        Faults(check);Matrix(check);
    }
    static void Faults(Action<bool,string> check)
    {
        using(var f=new Profile())
        {
            f.Change("Alt");var service=f.Service();var d=service.Diagnose();f.Change("Geändert");string raw=f.Store.Read()!.Raw;check(service.Execute(d,d.Backups.First().Id).Status==App.LauncherCommitStatus.Conflict&&f.Store.Read()!.Raw==raw,"Changed data invalidates an old recovery preview before writes");
        }
        foreach(string point in new[]{"RecoveryActionPrepared","RecoveryActionAfterWrite","RecoveryActionReadback","RecoveryActionCompleted","RecoveryCheckpointPublished"})using(var f=new Profile())
        {
            f.Change("Alt");f.Change("Neu");f.Store.Write("{broken");var service=f.Service(p=>{if(p==point)throw new IOException("Interrupted recovery");});var d=service.Diagnose();try{service.Execute(d,d.Backups.OrderByDescending(b=>b.Revision).First().Id);}catch(IOException){}
            var retry=f.Service();var next=retry.Diagnose();if(!next.Healthy)check(next.PendingAction!=null&&retry.Execute(next).Confirmed&&f.Starts(),"Interrupted recovery resumes same frozen target safely at "+point);else check(f.Starts(),"Already completed recovery remains healthy at "+point);
        }
    }
}
