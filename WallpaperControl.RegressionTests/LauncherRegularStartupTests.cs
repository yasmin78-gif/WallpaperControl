extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static class LauncherRegularStartupTests
{
    sealed class Profile:IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N");
        internal readonly string Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal App.LauncherRegistryDocumentStore Store=>new(Key);
        internal App.LauncherRegistryLegacySource Legacy=>new(Key);
        internal App.LauncherManagedAssets Assets=>new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));
        internal App.LauncherStartupIdentity Identity=>new("fixture-sid",Root,Root,Key);
        internal Profile(){Directory.CreateDirectory(Root);using var k=Registry.CurrentUser.CreateSubKey(Key);k.SetValue("OtherWidgetSentinel","unchanged");}
        internal App.LauncherAggregateContext Open(Func<App.LauncherMigrationPreview,bool>? confirm=null)=>App.LauncherAggregateContext.CreateRegularFixture(Key,Root,"de",confirm??(_=>throw new Exception("Unexpected migration")));
        internal void LegacyData(string value){using var k=Registry.CurrentUser.CreateSubKey(Key);k.SetValue(App.LauncherRegistryLegacySource.ValueName,value);}
        public void Dispose(){Registry.CurrentUser.DeleteSubKeyTree(Key,false);if(Directory.Exists(Root))Directory.Delete(Root,true);}
    }
    static bool Reject(Action action){try{action();return false;}catch(Exception ex) when(ex is IOException or InvalidOperationException or JsonException or ArgumentException){return true;}}
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());Fresh(check);Legacy(check);Blocked(check);Ownership(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(180000))throw new TimeoutException("Regular startup suite");if(error!=null)throw new Exception("Regular startup",error);
    }
    static void Fresh(Action<bool,string> check)
    {
        using var f=new Profile();string? raw;
        using(var c=f.Open())
        {
            check(Wait(c.InitializeAsync()).Status==App.LauncherLoadStatus.Valid&&c.Widgets.Count==1,"Fresh normal startup initializes one valid native V2 widget without approval file");
            check(f.Legacy.Read()==null&&c.State.GetDocument()!.Migration==null,"Fresh native origin does not fabricate Legacy source or migration");
            check(File.Exists(Path.Combine(f.Root,App.LauncherNativeProfile.OriginFile))&&File.Exists(Path.Combine(f.Root,App.LauncherNativeProfile.CompleteFile)),"Native bootstrap origin and completion are durably verified");
            var w=c.Widgets[0];var folder=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Ordner"};
            check(Wait(c.AddFolderAsync(w.Id,w.Id,c.State.Version,folder)).Confirmed,"Native profile first mutation uses existing central writer and journal");
            var nested=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Unterordner"};check(Wait(c.AddFolderAsync(w.Id,folder.Id,c.State.Version,nested)).Confirmed,"Regular profile supports nested folder operations");
            var multi=new App.MultiLauncherItem{Id=Guid.NewGuid(),Name="Multistarter",Jobs=[new(){Id=Guid.NewGuid(),Name="Website",SkipIfRunning=true,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/synthetic"}}]};
            check(Wait(c.SaveMultiAsync(w.Id,nested.Id,c.State.Version,null,multi)).Confirmed,"Regular profile persists multistarter with stable jobs in deep container");
            check(Wait(c.DuplicateMultiAsync(w.Id,c.State.Version,multi)).Confirmed,"Regular profile retains phase04 duplication and ID semantics");
            raw=f.Store.Read()!.Raw;check(Directory.GetFiles(Path.Combine(f.Root,"Recovery")).Length==8&&Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Length==4,"Native commits preserve full backup and recovery witnesses");
            App.LauncherRegularStartup.InspectExisting(f.Identity,c.State,f.Legacy.Read(),f.Assets,"en");check(true,"Regular native restart validates origin, all backups and recovery after edits");
            Pump(c.StopAsync());
        }
        using(var c=f.Open())
        {
            check(Wait(c.InitializeAsync()).Stored!.Raw==raw,"Normal restart preserves exact confirmed nested document and all IDs");
            check(c.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().Single().Content.Items.OfType<App.FolderLauncherItem>().Single().Content.Items.OfType<App.MultiLauncherItem>().Count()==2,"Folders and independent multis survive parameterless policy restart");
            Pump(c.StopAsync());
        }
        var psi=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};psi.ArgumentList.Add("--launcher-05-startup-child");psi.ArgumentList.Add(f.Key);psi.ArgumentList.Add(f.Root);
        using(var process=Process.Start(psi)!) {check(process.WaitForExit(20000)&&process.ExitCode==0,"Separate Debug/Release test process uses regular startup with no activation parameters");}
        check(f.Store.Read()!.Raw==raw,"Separate regular startup does not rewrite an existing document");
        using(var key=Registry.CurrentUser.OpenSubKey(f.Key))check((string?)key!.GetValue("OtherWidgetSentinel")=="unchanged","Regular startup leaves other widget configuration untouched");
    }
    static void Legacy(Action<bool,string> check)
    {
        using var f=new Profile();var settings=new App.LauncherSettings{Enabled=true,Entries=[new(Guid.NewGuid(),"Synthetisch","https://example.invalid")]};f.LegacyData(JsonSerializer.Serialize(settings));var original=f.Legacy.Read();int asked=0;
        bool declined=false;try{using var cancel=f.Open(p=>{asked++;return false;});}catch(OperationCanceledException){declined=true;}
        check(declined&&asked==1&&f.Store.Read()==null&&!Directory.EnumerateFileSystemEntries(f.Root).Any()&&f.Legacy.Read()==original,"Declined in-app Legacy migration makes no writes and never falls back");
        string? raw,binding;
        using(var c=f.Open(p=>{asked++;return p.CanMigrate&&p.Plan!.ImportedCount==1;}))
        {
            check(Wait(c.InitializeAsync()).Status==App.LauncherLoadStatus.Valid&&c.State.GetDocument()!.Migration!.Status=="Completed","Confirmed Legacy first use reuses protected exact-source migration");
            check(f.Legacy.Read()==original&&c.Widgets[0].Root.Items[0].Id==settings.Entries[0].Id,"Legacy raw data and existing entry identity are unchanged");
            var session=App.LauncherRegularStartup.InspectExisting(f.Identity,c.State,original,f.Assets,"en");binding=session.Approval!.RecoveryBinding(f.Root);raw=f.Store.Read()!.Raw;
            var prior=new App.LauncherProductionApproval{TargetSid=f.Identity.Sid,ProfileDirectory=f.Identity.ProfileDirectory,RegistryPath=f.Key,ResourceRoot=f.Root,MigrationAnchor=c.State.GetDocument()!.Migration!.MigrationId,MigrationContextHash=session.Approval.MigrationContextHash,LegacyHash=original!.Hash};
            check(binding==prior.RecoveryBinding(f.Root),"Derived regular migration binding is identical to former Format2 binding");
            check(Wait(c.DuplicateWidgetAsync(c.Widgets[0].Id,c.State.Version,new System.Drawing.Rectangle(0,0,1920,1080))).Confirmed,"Regular migrated profile allows multi-widget structure operations");raw=f.Store.Read()!.Raw;Pump(c.StopAsync());
        }
        using(var c=f.Open())
        {
            check(Wait(c.InitializeAsync()).Stored!.Raw==raw&&asked==2,"Existing migrated restart needs neither private file nor new consent/remigration");
            check(App.LauncherRegularStartup.InspectExisting(f.Identity,c.State,original,f.Assets,"ja").Approval!.RecoveryBinding(f.Root)==binding,"Changing UI language does not recompute or invalidate protected migration origin");
            Pump(c.StopAsync());
        }
        check(f.Legacy.Read()==original,"Legacy source remains immutable after regular restarts and writes");
        using(var changed=new Profile())
        {
            changed.LegacyData(JsonSerializer.Serialize(settings));
            check(Reject(()=>{using var context=changed.Open(_=>{changed.LegacyData("{}");return true;});})&&changed.Store.Read()==null&&!Directory.EnumerateFileSystemEntries(changed.Root).Any(),"Legacy change during consent invalidates exact preview before any archive or write");
        }
        using(var malformed=new Profile())
        {
            malformed.LegacyData(JsonSerializer.Serialize(settings));using(var context=malformed.Open(_=>true)){Wait(context.InitializeAsync());Pump(context.StopAsync());}
            var before=malformed.Store.Read();string directory=Directory.GetDirectories(Path.Combine(malformed.Root,"Backups")).Single();
            var plan=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(directory,"plan.json")))!;plan["ContextHash"]=null;File.WriteAllText(Path.Combine(directory,"plan.json"),plan.ToJsonString());
            var manifest=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(directory,"manifest.json")))!;manifest["MigrationPlanHash"]=App.LauncherBackupStore.Hash(File.ReadAllBytes(Path.Combine(directory,"plan.json")));File.WriteAllText(Path.Combine(directory,"manifest.json"),manifest.ToJsonString());File.WriteAllText(Path.Combine(directory,"manifest.sha256"),App.LauncherBackupStore.Hash(File.ReadAllBytes(Path.Combine(directory,"manifest.json"))));
            check(Reject(()=>{using var context=malformed.Open();})&&malformed.Store.Read()==before,"Checksummed but semantically invalid migration origin is blocked without null dereference or writes");
        }
    }
    static void Blocked(Action<bool,string> check)
    {
        foreach(var value in new[]{"{broken","{\"SchemaVersion\":999,\"Revision\":0,\"Widgets\":[]}"})
        {
            using var f=new Profile();f.Store.Write(value);f.LegacyData(JsonSerializer.Serialize(new App.LauncherSettings()));var before=f.Store.Read();check(Reject(()=>{using var c=f.Open(_=>true);})&&f.Store.Read()==before&&!Directory.EnumerateFileSystemEntries(f.Root).Any(),"Corrupt/unsupported existing V2 blocks without Legacy fallback or filesystem writes");
        }
        using(var f=new Profile())
        {
            f.Store.Write(App.LauncherDocumentJson.Write(new(){Widgets=[]}));var before=f.Store.Read();check(Reject(()=>{using var c=f.Open();})&&f.Store.Read()==before,"Unproven V2 document without origin cannot silently acquire write authority");
        }
        using(var f=new Profile())
        {
            using(var c=f.Open()){Wait(c.InitializeAsync());Pump(c.StopAsync());}
            using(var k=Registry.CurrentUser.OpenSubKey(f.Key,true))k!.DeleteValue(App.LauncherRegistryDocumentStore.ValueName);
            check(Reject(()=>{using var c=f.Open();})&&f.Store.Read()==null,"Missing native V2 with existing origin is recovery case, never automatic reset");
        }
        using(var f=new Profile())
        {
            App.LauncherNativeProfile.Begin(f.Identity,new(){Widgets=[new(){Id=Guid.NewGuid(),Name="Anfang"}]});
            check(Reject(()=>{using var c=f.Open();})&&f.Store.Read()==null,"Interrupted native bootstrap intent blocks without automatic replay");
        }
        foreach(string mutation in new[]{"origin","complete","legacy","journal","backup","profile"})using(var f=new Profile())
        {
            using(var c=f.Open()){Wait(c.InitializeAsync());check(Wait(c.AddFolderAsync(c.Widgets[0].Id,c.Widgets[0].Id,c.State.Version,new(){Id=Guid.NewGuid(),Name="Sicher"})).Confirmed,"Prepare native protected edit for corruption scenario");Pump(c.StopAsync());}
            var before=f.Store.Read();
            if(mutation=="origin")File.AppendAllText(Path.Combine(f.Root,App.LauncherNativeProfile.OriginFile),"broken");
            if(mutation=="complete")File.Delete(Path.Combine(f.Root,App.LauncherNativeProfile.CompleteFile));
            if(mutation=="legacy")f.LegacyData("{}");
            if(mutation=="journal")File.Delete(Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.complete.json").Single());
            if(mutation=="backup")File.AppendAllText(Directory.GetFiles(Path.Combine(f.Root,"Backups"),"manifest.json",SearchOption.AllDirectories).Single(),"broken");
            if(mutation=="profile")
            {check(Reject(()=>App.LauncherRegularStartup.InspectExisting(f.Identity with{Sid="foreign-sid"},App.LauncherRepositoryState.Decode(before),null,f.Assets,"de")),"Copied native evidence fails foreign SID/profile binding");continue;}
            check(Reject(()=>{using var c=f.Open();})&&f.Store.Read()==before,"Changed origin/Legacy/backup/unresolved recovery blocks restart: "+mutation);
        }
        using(var f=new Profile())
        {
            f.LegacyData(JsonSerializer.Serialize(new App.LauncherSettings()));using(var c=f.Open(_=>true)){Wait(c.InitializeAsync());Pump(c.StopAsync());}
            using(var k=Registry.CurrentUser.OpenSubKey(f.Key,true))k!.DeleteValue(App.LauncherRegistryDocumentStore.ValueName);
            check(Reject(()=>{using var c=f.Open(_=>true);})&&f.Store.Read()==null,"Missing migrated V2 with protected original never triggers remigration");
        }
        using(var f=new Profile())using(var c=f.Open())
        {
            Wait(c.InitializeAsync());var before=f.Store.Read();File.AppendAllText(Path.Combine(f.Root,App.LauncherNativeProfile.OriginFile),"broken");
            check(!Wait(c.AddFolderAsync(c.Widgets[0].Id,c.Widgets[0].Id,c.State.Version,new(){Id=Guid.NewGuid(),Name="Nicht speichern"})).Confirmed&&f.Store.Read()==before,"Changed origin is detected before writes even within an already running regular context");Pump(c.StopAsync());
        }
    }
    static void Ownership(Action<bool,string> check)
    {
        check(App.AppLogger.LogFilePath.StartsWith(Path.GetTempPath(),StringComparison.OrdinalIgnoreCase)&&App.AppLogger.LogFilePath.Contains("WallpaperControl.RegressionLogs-"),"All application diagnostics are routed to explicit isolated test logs");
        check(Reject(()=>App.AppLogger.UseIsolatedDirectory(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData))),"Log override rejects real profile directories");
        foreach(var args in new[]{Array.Empty<string>(),new[]{"--tray"},new[]{"--next"}})
        {
            using var profile=new Profile();int regular=0,compatibility=0;
            using var normal=App.LauncherRegularStartup.Select(args,()=>{regular++;return profile.Open();},_=>{compatibility++;throw new Exception("Unexpected private override");});
            check(Wait(normal.InitializeAsync()).Status==App.LauncherLoadStatus.Valid&&regular==1&&compatibility==0,"Actual Program dispatch selects regular V2 without private override: "+string.Join(' ',args));Pump(normal.StopAsync());
        }
        check(Reject(()=>App.LauncherRegularStartup.Select(new[]{"--launcher-v2"},()=>true,_=>true)),"Malformed compatibility argument cannot silently select regular startup");
        using var instance=new App.SingleInstanceGuard(@"Local\WallpaperControl.RegularStartupFixture-"+Guid.NewGuid().ToString("N"));
        check(Reject(()=>App.LauncherAggregateContext.CreateRegular(instance,"de",_=>true)),"Untrusted synthetic mutex cannot authorize real regular factory");
        check(Reject(()=>App.LauncherAggregateContext.CreateRegularFixture(App.WidgetSettings.RegistryPath,Path.GetTempPath(),"de",_=>true)),"Fixture entry point refuses real profile paths before IO");
        using var f=new Profile();using var c=f.Open();Wait(c.InitializeAsync());check(Reject(()=>{using var other=f.Open();}),"Only one aggregate writer per isolated regular store");Pump(c.StopAsync());
    }
    internal static int Child(string key,string root)
    {
        try{App.Localization.RefreshAvailableLanguages();using var context=App.LauncherAggregateContext.CreateRegularFixture(key,root,"de",_=>throw new IOException("No remigration in child"));return context.InitializeAsync().GetAwaiter().GetResult().Status==App.LauncherLoadStatus.Valid?0:1;}catch{return 2;}
    }
}
