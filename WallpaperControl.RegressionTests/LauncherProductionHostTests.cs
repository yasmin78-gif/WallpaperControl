extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Reflection;
using System.Text.Json;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;

internal static class LauncherProductionHostTests
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private static T Field<T>(object instance,string name)=>(T)instance.GetType().GetField(name,Private)!.GetValue(instance)!;
    private static void Pump(Task task) { var sw=Stopwatch.StartNew(); while(!task.IsCompleted) { Application.DoEvents(); Thread.Sleep(1); if(sw.ElapsedMilliseconds>30000)throw new TimeoutException("Host fixture timeout"); } task.GetAwaiter().GetResult(); Application.DoEvents(); }
    private static T Wait<T>(Task<T> task) { Pump(task); return task.GetAwaiter().GetResult(); }
    private static bool Reject(Action action) { try { action(); return false; } catch(Exception ex) when(ex is IOException or ArgumentException or InvalidOperationException or JsonException) { return true; } }
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null; var thread=new Thread(()=> { try { Ui(check); } catch(Exception ex) { error=ex; } });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join(); if(error!=null)throw new Exception("Production host fixture",error);
    }
    private sealed class Desktop : App.ILauncherDesktopHost
    {
        internal int Shows,Attachments,Keeps,Interactions; internal bool Healthy=true;
        public void Show(Form window) { Shows++; _=window.Handle; }
        public bool Attach(Form window,Point point) { Attachments++; window.Location=point; return Healthy; }
        public bool Keep(Form window) { Keeps++; return Healthy; }
        public void Interact(Form window)=>Interactions++;
    }
    private sealed class Fixture : IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N");
        internal readonly string Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal readonly App.LauncherRegistryDocumentStore Store;
        internal readonly App.LauncherRegistryLegacySource Legacy;
        internal readonly App.LauncherManagedAssets Assets;
        internal readonly Desktop Desktop=new();
        internal App.LauncherAggregateContext? Context;
        internal Fixture()
        {
            Directory.CreateDirectory(Root); Store=new(Key); Legacy=new(Key); Assets=new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));
            using var key=Registry.CurrentUser.CreateSubKey(Key); key.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings { Enabled=true,Entries=[new(Guid.NewGuid(),"Synthetic","https://example.invalid/fixture")] })); key.SetValue("OtherWidgetSentinel","unchanged");
        }
        internal App.LauncherRepository Repository()=>new(Store,new App.LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets);
        internal App.LauncherMigrationPreview Preview()=>App.LauncherMigrationPreview.Analyze(Legacy.Read(),App.LauncherRepositoryState.Decode(Store.Read()),Assets,App.Localization.Get("LauncherTitle","de"),Root);
        internal App.LauncherAggregateContext Open()=>Context=App.LauncherAggregateContext.CreateHostFixture(Key,Root,Desktop);
        public void Dispose() { if(Context!=null)Pump(Context.StopAsync()); Registry.CurrentUser.DeleteSubKeyTree(Key,false); if(Directory.Exists(Root))Directory.Delete(Root,true); }
    }
    private static void Ui(Action<bool,string> check)
    {
        App.Localization.RefreshAvailableLanguages(); using var marshal=new Control(); _=marshal.Handle;
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        check(typeof(App.MainForm).Assembly.GetType("WallpaperControl.MarketingRenderSurface")==null
            &&!typeof(App.MainForm).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Any(a=>a.Key=="MarketingExport"),"Normal Release assembly excludes marketing render surface and export marker");
        check(App.LauncherActivationArguments.ExplicitApproval([])==null&&App.LauncherActivationArguments.ExplicitApproval(["--tray"])==null,"Normal/tray startup supplies no explicit compatibility approval override");
        check(Reject(()=>App.LauncherActivationArguments.ExplicitApproval(["--launcher-v2"]))&&Reject(()=>App.LauncherActivationArguments.ExplicitApproval(["--launcher-v2-approval=relative.json"])) ,"Malformed or relative activation request rejected");
        string explicitFile=Path.Combine(Path.GetTempPath(),"synthetic-approval.json");
        check(App.LauncherActivationArguments.ExplicitApproval(["--launcher-v2-approval="+explicitFile])==explicitFile,"Only explicit absolute approval path selects production request");
        check(Reject(()=>App.LauncherActivationArguments.ExplicitApproval(["--launcher-v2-approval="+explicitFile,"--launcher-v2-approval="+explicitFile])),"Multiple activation requests rejected");
        string instanceName=@"Local\WallpaperControl.HostFixture-"+Guid.NewGuid().ToString("N");
        using(var instance=new App.SingleInstanceGuard(instanceName))
        {
            check(instance.IsPrimary&&!instance.HoldsProductionInstance&&Reject(instance.RequireProductionOwnership),"Synthetic instance ownership never authorizes productive factory");
            check(Reject(()=>App.LauncherAggregateContext.CreateProduction(new(),instance,"de")),"Production factory refuses unapproved fixture guard before real access");
            var start=new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute=false }; start.ArgumentList.Add("--probe"); start.ArgumentList.Add(instanceName);
            using var child=Process.Start(start)!;
            check(child.WaitForExit(10000)&&child.ExitCode==20,"Separate process cannot become writer while primary fixture instance owns mutex");
        }
        using(var f=new Fixture())
        {
            string hash=f.Legacy.Read()!.Hash; var preview=f.Preview();
            check(preview.CanMigrate&&preview.Plan!.ImportedCount==1&&preview.Plan.RepairedCount==0,"Read-only preview validates synthetic candidate before initialization");
            check(!Directory.Exists(Path.Combine(f.Root,"Icons"))&&!Directory.Exists(Path.Combine(f.Root,"Shortcuts"))&&!Directory.Exists(Path.Combine(f.Root,"Backups"))&&f.Store.Read()==null,"Preview creates no resource directories, backup or V2 value");
            var approval=new App.LauncherProductionApproval { ActivationApproved=true,Acknowledgement=App.LauncherProductionApproval.Confirmation,TargetSid="fixture-sid",ProfileDirectory=f.Root,ResourceRoot=f.Root,RegistryPath=App.WidgetSettings.RegistryPath,LegacyHash=hash,WidgetIds=preview.Plan!.GetCandidate()!.Widgets.Select(w=>w.Id).ToArray() };
            check(!Reject(()=>approval.ValidateProfile("fixture-sid",f.Root,f.Root)),"Explicit approval binds SID/profile/resource/store identity");
            approval.ActivationApproved=false;
            check(Reject(()=>approval.ValidateProfile("fixture-sid",f.Root,f.Root)),"Inactive approval draft never enables production mode"); approval.ActivationApproved=true;
            string acknowledgement=approval.Acknowledgement; approval.Acknowledgement="";
            check(Reject(()=>approval.ValidateProfile("fixture-sid",f.Root,f.Root)),"Missing explicit acknowledgement blocks activation"); approval.Acknowledgement=acknowledgement;
            check(Reject(()=>approval.ValidateProfile("other-sid",f.Root,f.Root)),"Approval cannot select another Windows account");
            check(Reject(()=>approval.ValidateProfile("fixture-sid",f.Root,Path.GetTempPath())),"Approval cannot select another resource root");
            var missing=App.LauncherRepositoryState.Decode(null);
            check(Reject(()=>approval.VerifyState(missing,f.Legacy.Read(),f.Assets,"de",f.Root)),"Activation approval alone cannot authorize missing-V2 migration");
            approval.MigrationApproved=true; approval.PreviewSignature=preview.Signature;
            check(!Reject(()=>approval.VerifyState(missing,f.Legacy.Read(),f.Assets,"de",f.Root)),"Concrete matching preview approval accepts exact missing-V2 candidate");
            check(Reject(()=>approval.VerifyState(missing,new("changed"),f.Assets,"de",f.Root)),"Changed Legacy raw hash invalidates concrete approval");
            approval.PreviewSignature="changed";
            check(Reject(()=>approval.VerifyState(missing,f.Legacy.Read(),f.Assets,"de",f.Root)),"Changed preview fingerprint invalidates migration approval");
            approval.PreviewSignature=preview.Signature;
            using(var repo=f.Repository()) { var initial=repo.Initialize(preview.Plan.GetCandidate()!); if(!initial.Confirmed)throw new Exception(initial.ToString()); }
            approval.MigrationApproved=false; approval.PreviewSignature=null;
            check(!Reject(()=>approval.VerifyState(App.LauncherRepositoryState.Decode(f.Store.Read()),f.Legacy.Read(),f.Assets,"de",f.Root)),"Existing valid approved V2 starts without rerunning Legacy migration");
            check(f.Preview().Plan==null,"Read-only preview never plans remigration of valid V2");
            using(var repo=f.Repository()) { var state=repo.Load(); repo.Commit(state.Version!,d=> { d.Widgets[0].Root.Items[0].Name="Later content"; return App.LauncherOperationDecision.Applied; }); }
            check(!Reject(()=>approval.VerifyState(App.LauncherRepositoryState.Decode(f.Store.Read()),f.Legacy.Read(),f.Assets,"de",f.Root)),"Regular restart accepts changed V2 revision under stable approved widget identity");
            check(Reject(()=>approval.VerifyState(App.LauncherRepositoryState.Decode(new("{corrupt")),f.Legacy.Read(),f.Assets,"de",f.Root)),"Corrupt V2 blocks production policy with no Legacy fallback");
        }
        Host(check); StartupFailures(check);
        using(var f=new Fixture())
        {
            string normal=Path.Combine(f.Root,"existing-normal-notes.json");
            var note=new App.NoteEntry { Title="Existing synthetic note" };
            var original=new App.NotesStore(normal); if(!original.SaveEntry(note))throw new IOException("Synthetic note fixture failed");
            var production=App.WidgetManager.CreateLauncherNotesStore(App.LauncherOperatingMode.ProductionV2,f.Root,normal);
            var legacy=App.WidgetManager.CreateLauncherNotesStore(App.LauncherOperatingMode.Legacy,f.Root,normal);
            var isolated=App.WidgetManager.CreateLauncherNotesStore(App.LauncherOperatingMode.IsolatedV2,f.Root,normal);
            check(production.Entries.Single().Id==note.Id&&legacy.Entries.Single().Id==note.Id,"Productive V2 retains existing non-launcher notes store exactly as Legacy");
            check(isolated.Entries.Count==0&&Field<string>(isolated,"path")==Path.Combine(f.Root,"notes.json"),"Only isolated V2 redirects notes into its synthetic fixture root");
        }
        using(var f=new Fixture())
        {
            var before=f.Preview();
            var backups=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets);
            backups.PrepareMigration(f.Legacy.Read()!,before.Plan!.ToJson(),before.Plan.BackupReferences(),before.Plan.MigrationId);
            var after=f.Preview();
            check(after.CanMigrate&&before.Signature==after.Signature,"Read-only preview recognizes exact verified protected archive for safe resume");
        }
        using(var f=new Fixture())
        {
            string icon=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png"); Directory.CreateDirectory(Path.GetDirectoryName(icon)!);
            File.WriteAllBytes(icon,[1,2,3]);
            using(var key=Registry.CurrentUser.CreateSubKey(f.Key))key.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings { Entries=[new(Guid.NewGuid(),"Icon fixture","https://example.invalid/icon",CustomIcon:icon)] }));
            var before=f.Preview(); File.WriteAllBytes(icon,[4,5,6]); var after=f.Preview();
            check(before.SourceHash==after.SourceHash&&before.Signature!=after.Signature,"Changed resource bytes invalidate preview fingerprint even with unchanged Legacy raw value");
        }
    }
    private static void Host(Action<bool,string> check)
    {
        using var f=new Fixture(); var source=f.Legacy.Read(); var context=f.Open();
        using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:context); var messages=new List<string>(); manager.LauncherMessageSink=messages.Add;
        manager.Start(); Pump(manager.LauncherReady);
        check(context.Mode==App.LauncherOperatingMode.IsolatedV2&&context.UsesProductionHost,"Production host seam retains strict isolated store capabilities");
        check(context.State.Status==App.LauncherLoadStatus.Valid&&f.Legacy.Read()==source&&context.MigrationResult!.Outcome==App.LauncherMigrationOutcome.Migrated,"Host initializes through approved coordinator without Legacy writes");
        var form=manager.LauncherFormForChecks!;
        manager.SetEditing(true);
        typeof(App.WidgetManager).GetField("feeds",Private)!.SetValue(manager,new App.FeedService(startTimer:false,notificationHistoryPath:Path.Combine(f.Root,"feed-history.json")));
        typeof(App.WidgetManager).GetMethod("SaveFeedContents",Private)!.Invoke(manager,[new App.FeedWidgetSettings()]);
        check(f.Legacy.Read()==source,"Independent feed save during V2 preview cannot invoke a Legacy launcher writer");
        manager.CancelPreview(manager.Settings);
        check(f.Desktop.Shows>0&&f.Desktop.Attachments>0&&Field<HashSet<Form>>(manager,"desktopWidgets").Contains(form),"Host registers existing launcher for desktop lifecycle and attaches through adapter");
        typeof(App.WidgetManager).GetMethod("RestoreDesktopWidgetBand",Private)!.Invoke(manager,null);
        check(f.Desktop.Keeps>0,"Explorer/Show-Desktop repair reuses registered launcher host adapter");
        manager.SetActivitySuspended(true); check(Field<bool>(form,"suspended"),"Existing activity suspension propagates into productive host path");
        manager.SetActivitySuspended(false); manager.SetTwitchPowerSuspended(true); check(Field<bool>(form,"powerSuspended"),"Existing power suspension propagates into productive host path"); manager.SetTwitchPowerSuspended(false);
        manager.SetWallpaperMode(App.WallpaperOperatingMode.Visitor); check(ReferenceEquals(form,manager.LauncherFormForChecks),"Wallpaper mode change preserves launcher instance"); manager.SetWallpaperMode(App.WallpaperOperatingMode.ImageSlideshow);
        manager.SetEditing(true); var settings=manager.Settings; settings.Launcher.Columns=5; manager.Preview(settings);
        check(f.Desktop.Interactions>0&&manager.Settings.Launcher.Columns==5,"Host preview enables existing desktop interaction and presentation overlay"); manager.CancelPreview(settings);
        using(var main=new App.MainForm(manager))
        {
            var store=Field<App.AppSettingsStore>(main,"appSettings");
            check(Field<string>(store,"registryPath")==f.Key,"MainForm app preferences use isolated manager key before first read");
            var select=(Task)typeof(App.MainForm).GetMethod("SelectMainSectionAsync",Private)!.Invoke(main,[true])!; Pump(select);
            check(Field<bool>(main,"showingWidgets")&&Field<App.WidgetEditSession>(main,"widgetEditSession").Active,"MainForm navigation awaits V2 initialization and opens current edit session");
            var editor=Field<App.WidgetSettingsEditor>(main,"widgetEditor"); Field<CheckBox>(editor,"launcherLocked").Checked=true;
            check(Wait(Field<App.WidgetEditSession>(main,"widgetEditSession").SaveAsync())&&manager.Settings.Launcher.Locked,"MainForm settings integration commits V2 through asynchronous session");
            Field<App.WidgetEditSession>(main,"widgetEditSession").TryLeaveAsync(()=>App.WidgetEditDecision.Discard).GetAwaiter().GetResult();
            main.Close(); Pump(context.StopAsync());
            check(context.IsStopping&&manager.LauncherReady.IsCompleted,"Regular MainForm close drains launcher before ending isolated host");
        }
        using var key=Registry.CurrentUser.OpenSubKey(f.Key);
        check((string?)key!.GetValue("OtherWidgetSentinel")=="unchanged"&&f.Legacy.Read()==source,"Host lifecycle and MainForm settings preserve unrelated widgets and Legacy raw source");
    }
    private static void StartupFailures(Action<bool,string> check)
    {
        foreach(var raw in new[]{"{corrupt","{\"SchemaVersion\":999,\"Revision\":0,\"Widgets\":[]}"})using(var f=new Fixture())
        {
            f.Store.Write(raw); var context=f.Open(); using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:context); var notices=new List<string>(); manager.LauncherMessageSink=notices.Add;
            manager.Start(); Pump(manager.LauncherReady);
            check(context.State.Status is App.LauncherLoadStatus.Corrupt or App.LauncherLoadStatus.Unsupported&&manager.LauncherFormForChecks==null&&context.MigrationResult==null&&notices.Count>0,"Production host reports blocked existing V2 without fallback or window");
        }
        using(var f=new Fixture())
        {
            using(var key=Registry.CurrentUser.CreateSubKey(f.Key))key.SetValue("LauncherWidgetConfiguration","{bad legacy");
            var context=f.Open(); using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:context); manager.LauncherMessageSink=_=>{};
            manager.Start(); Pump(manager.LauncherReady);
            check(manager.LauncherFormForChecks==null&&context.MigrationResult!.Outcome==App.LauncherMigrationOutcome.SourceArchivedAndBlocked,"Host keeps blocked migration disabled and preserves archived source");
        }
        using(var f=new Fixture())
        {
            using(var key=Registry.CurrentUser.CreateSubKey(f.Key))key.DeleteValue("LauncherWidgetConfiguration");
            var context=f.Open(); using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:context); manager.LauncherMessageSink=_=>{};
            manager.Start(); Pump(manager.LauncherReady);
            check(context.State.Status==App.LauncherLoadStatus.Missing&&manager.LauncherFormForChecks==null,"Host missing configuration does not invent an initialized V2");
        }
        using(var f=new Fixture())
        {
            File.WriteAllText(Path.Combine(f.Root,"Backups"),"synthetic failure");
            var context=f.Open(); using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:context); manager.LauncherMessageSink=_=>{};
            manager.Start(); Pump(manager.LauncherReady);
            check(context.MigrationResult!.Outcome==App.LauncherMigrationOutcome.BackupFailed&&f.Store.Read()==null&&manager.LauncherFormForChecks==null,"Host initialization backup failure cannot publish or display a candidate");
        }
    }
}
