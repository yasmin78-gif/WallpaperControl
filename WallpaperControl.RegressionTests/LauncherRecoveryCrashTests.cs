extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Diagnostics;
using static LauncherPhase03DTests;

internal static partial class LauncherRecoveryTests
{
    private static void FixturePath(string key,string root)
    {
        string full=Path.GetFullPath(root);string name=Path.GetFileName(full);if(!key.StartsWith(App.LauncherAggregateContext.RegistryPrefix,StringComparison.Ordinal)||!Guid.TryParseExact(key[App.LauncherAggregateContext.RegistryPrefix.Length..],"N",out _)||!name.StartsWith("WallpaperControl.LauncherIntegration-",StringComparison.Ordinal)||!Guid.TryParseExact(name["WallpaperControl.LauncherIntegration-".Length..],"N",out _)||!string.Equals(Path.GetDirectoryName(full),Path.TrimEndingDirectorySeparator(Path.GetTempPath()),StringComparison.OrdinalIgnoreCase))throw new IOException("Isolated profile required");
    }
    internal static int Child(string key,string root,string mode,string point)
    {
        FixturePath(key,root);var store=new App.LauncherRegistryDocumentStore(key);var legacy=new App.LauncherRegistryLegacySource(key);var identity=new App.LauncherStartupIdentity("fixture-sid",root,root,key);var assets=new App.LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
        void Checkpoint(string reached){if(reached!=point)return;File.WriteAllText(Path.Combine(root,"recovery-child-ready.txt"),point);Thread.Sleep(Timeout.Infinite);}
        var origin=App.LauncherRecoveryOrigin.Read(identity,legacy.Read(),assets);
        if(mode=="rotate"||mode=="commit")
        {using var repo=new App.LauncherRepository(store,new App.LauncherBackupStore(Path.Combine(root,"Backups"),assets),assets,checkpoint:Checkpoint,recovery:new App.LauncherRecoveryJournal(root,origin.Binding(root),mode=="rotate"?2:4096,origin.Session.Native!=null,Checkpoint));repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Name="Child target";return App.LauncherOperationDecision.Applied;});}
        else{var service=new App.LauncherRecoveryService(identity,store,legacy,()=>App.LauncherAggregateContext.RequireRecoveryOwner(store.Identity),"de",Checkpoint);var diagnosis=service.Diagnose();service.Execute(diagnosis,diagnosis.PendingAction==null&&mode=="restore"?diagnosis.Backups.OrderByDescending(b=>b.Revision).First().Id:null);}
        return 2;
    }
    private static void KillAt(Profile f,string mode,string point)
    {
        string oldMarker=Path.Combine(f.Root,"recovery-child-ready.txt");if(File.Exists(oldMarker))File.Delete(oldMarker);
        var start=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};foreach(string argument in new[]{"--launcher-07-child",f.Key,f.Root,mode,point})start.ArgumentList.Add(argument);
        using var child=Process.Start(start)??throw new IOException("Test child could not start");var timeout=Stopwatch.StartNew();string marker=Path.Combine(f.Root,"recovery-child-ready.txt");while(!File.Exists(marker)&&!child.HasExited&&timeout.ElapsedMilliseconds<25000)Thread.Sleep(10);
        if(!File.Exists(marker)){if(!child.HasExited)child.Kill(true);throw new IOException("Child missed "+point+": "+child.StandardError.ReadToEnd());}child.Kill(true);if(!child.WaitForExit(10000))throw new IOException("Fixture child did not exit");
    }
    internal static void Crashes(Action<bool,string> check)
    {
        foreach(bool migrated in new[]{false,true})
        {
            foreach(string point in new[]{"RecoverySafetyVerified","RecoverySegmentSealed","RecoverySegmentArchived"})using(var f=new Profile(migrated))
            {f.Change("Eins",2);f.Change("Zwei",2);string raw=f.Store.Read()!.Raw;KillAt(f,"rotate",point);check(f.Starts()&&f.Store.Read()!.Raw==raw,"Actual process kill preserves healthy metadata-only rotation at "+point);check(f.Change("Danach",2).Confirmed&&f.Starts(),"Interrupted segment rotation continues without data replay");}
            foreach(string point in new[]{"RecoveryPrepared","BeforeWrite","AfterWrite","BeforeReadback"})using(var f=new Profile(migrated))
            {KillAt(f,"commit",point);check(!f.Starts(),"Actual process kill leaves original journal fail-closed at "+point);var service=f.Service();var d=service.Diagnose();string raw=f.Store.Read()!.Raw;check(d.ContinueKind!=null&&service.Execute(d).Confirmed&&f.Starts()&&f.Store.Read()!.Raw==raw,"Original interrupted intent completes without rewriting data after process kill");}
            foreach(string point in new[]{"RecoverySafetyVerified","RecoveryActionPrepared","RecoveryActionBeforeWrite","RecoveryActionAfterWrite","RecoveryActionReadback","RecoveryActionCompleted","RecoveryCheckpointPublished"})using(var f=new Profile(migrated))
            {f.Change("Eins");f.Change("Zwei");f.Store.Write("{broken");KillAt(f,"restore",point);var service=f.Service();var d=service.Diagnose();if(!d.Healthy){var selected=d.PendingAction==null?d.Backups.OrderByDescending(b=>b.Revision).First().Id:(Guid?)null;check(service.Execute(d,selected).Confirmed&&f.Starts(),"Actual recovery kill safely finishes frozen operation at "+point);}else check(f.Starts(),"Completed recovery remains verified after process kill at "+point);check(App.LauncherRepositoryState.Decode(f.Store.Read()).Version!.Revision==3,"Repeated recovery never duplicates the mutation or increments revision twice");}
        }
        using(var f=new Profile())
        {f.Change("Eins");f.Change("Zwei");f.Store.Write("{broken");KillAt(f,"restore","RecoveryActionAfterWrite");string frozen=f.Store.Read()!.Hash;KillAt(f,"resume","RecoveryActionReadback");var service=f.Service();check(service.Execute(service.Diagnose()).Confirmed&&f.Store.Read()!.Hash==frozen&&f.Starts(),"A second process kill during the recovery retry preserves the same frozen revision and identities");}
    }
    internal static void FullBudget(Action<bool,string> check)
    {
        using var f=new Profile();var catalog=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets);var journal=new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true);var state=App.LauncherRepositoryState.Decode(f.Store.Read());
        // Seed all 8192 actual envelope files and registry readbacks. Historical packages
        // may be pruned under the existing contract; retain the current required witness.
        for(int i=0;i<4096;i++)
        {var d=state.GetDocument()!;d.Revision++;d.Widgets[0].Name="Budget "+i;var next=new App.LauncherStoredValue(App.LauncherDocumentJson.Write(d));Guid backup=i==4095?catalog.Create(state.Stored!):Guid.NewGuid();var intent=journal.Begin(state,next,backup,false);f.Store.Write(next.Raw);var observed=f.Store.Read()!;if(observed!=next)throw new IOException("Seed readback");journal.Complete(intent,true,observed);state=App.LauncherRepositoryState.Decode(observed);}
        check(journal.Inspect(state).Count==4096&&f.Starts(),"Real 4096-transaction journal remains completely verifiable");check(f.Change("Beyond 4096").Confirmed&&f.Starts(),"Real 4096 boundary archives intact history and accepts transaction 4097");check(new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true).Inspect(App.LauncherRepositoryState.Decode(f.Store.Read())).Count==4097&&Directory.GetDirectories(f.Root,"RecoveryHistory-*").Length==1,"Full history and current witness survive actual production-sized segment rotation");
    }
}
