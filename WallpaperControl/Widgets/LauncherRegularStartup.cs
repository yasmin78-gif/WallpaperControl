using System.Security.Principal;
using System.Text.Json;

namespace WallpaperControl;

internal sealed record LauncherRegularSession(LauncherProductionApproval? Approval,LauncherNativeProfile? Native);
internal sealed class LauncherStartupFixtureStore(ILauncherDocumentStore inner,Action<LauncherStoredValue?> verify):ILauncherDocumentStore
{
    public string Identity=>inner.Identity;
    public IDisposable Acquire()=>inner.Acquire();
    public LauncherStoredValue? Read(){var value=inner.Read();verify(value);return value;}
    public void Write(string json){verify(new(json));inner.Write(json);}
}
internal static class LauncherRegularStartup
{
    // Shared dispatch for normal/F5/tray/command starts; the old explicit parameter is compatibility only.
    internal static T Select<T>(IEnumerable<string> args,Func<T> regular,Func<string,T> compatibility)
    {
        string? path=LauncherActivationArguments.ExplicitApproval(args);
        return path==null?regular():compatibility(path);
    }
    internal static LauncherRegularSession InspectExisting(LauncherStartupIdentity identity,LauncherRepositoryState state,LauncherStoredValue? legacy,LauncherManagedAssets assets,string language)
    {
        LauncherRecoveryCheckpoint.RequireFinished(identity.ResourceRoot);
        if(state.Status!=LauncherLoadStatus.Valid)throw new LauncherRecoveryException(state.Status==LauncherLoadStatus.Unsupported?"LauncherRecoveryUnsupported":"LauncherRecoveryCorrupt");
        if(state.GetDocument()!.Migration is not { } lineage)
        {
            var native=LauncherNativeProfile.Read(identity);native.Verify(state,legacy,assets,identity.ResourceRoot);return new(null,native);
        }
        // Derive the existing Format-2 binding from verified profile-owned origin evidence.
        // Never reconstruct a migration plan from today's contents or a translated widget name.
        var package=new LauncherBackupStore(Path.Combine(identity.ResourceRoot,"Backups"),assets).Read(lineage.MigrationId);
        if(package.Manifest.FormatVersion!=2||!package.Manifest.Protected||package.Stored!=legacy||package.MigrationPlanJson==null)throw new LauncherRecoveryException("LauncherRecoveryForeign");
        var plan=JsonSerializer.Deserialize<LauncherMigrationPlan>(package.MigrationPlanJson)??throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
        if(plan.PlanVersion!=1||plan.MigrationId!=lineage.MigrationId||plan.SourceHash!=legacy?.Hash||!plan.CanInitialize||plan.GetCandidate()==null||plan.ContextHash?.Length!=64||!plan.ContextHash.All(Uri.IsHexDigit))throw new LauncherRecoveryException("LauncherRecoveryForeign");
        var original=plan.GetCandidate()!;
        if(original.Widgets.Count!=1||original.Migration?.MigrationId!=lineage.MigrationId||original.Migration.SourceHash!=legacy!.Hash||plan.ContextHash!=LauncherBackupStore.Hash(System.Text.Encoding.UTF8.GetBytes("reader-v1\n"+original.Widgets[0].Name+"\n"+assets.MigrationPolicyKey)))throw new LauncherRecoveryException("LauncherRecoveryForeign");
        var approval=new LauncherProductionApproval {
            FormatVersion=2,ActivationApproved=true,Acknowledgement=LauncherProductionApproval.Confirmation,
            TargetSid=identity.Sid,ProfileDirectory=identity.ProfileDirectory,ResourceRoot=identity.ResourceRoot,RegistryPath=identity.RegistryPath,
            LegacyHash=legacy!.Hash,MigrationAnchor=lineage.MigrationId,MigrationContextHash=plan.ContextHash,MinimumRevision=state.Version!.Revision,
            MigrationApproved=false
        };
        approval.VerifyState(state,legacy,assets,language,identity.ResourceRoot);
        if(File.Exists(Path.Combine(identity.ResourceRoot,LauncherNativeProfile.OriginFile))||File.Exists(Path.Combine(identity.ResourceRoot,LauncherNativeProfile.CompleteFile)))throw new LauncherRecoveryException("LauncherRecoveryForeign");
        return new(approval,null);
    }
    internal static LauncherRegularSession Prepare(LauncherStartupIdentity identity,ILauncherDocumentStore store,ILauncherLegacySource legacy,string language,Func<LauncherMigrationPreview,bool> confirm,Func<bool>? confirmRecovery=null)
    {
        if(store.Identity!=identity.StoreIdentity||legacy.Identity!=new LauncherRegistryLegacySource(identity.RegistryPath).Identity)throw new ArgumentException("Startup stores must match profile identity");
        using var storeGate=store.Acquire();using var legacyGate=legacy.Acquire();
        var state=LauncherRepositoryState.Decode(store.Read());var source=legacy.Read();
        var assets=new LauncherManagedAssets(Path.Combine(identity.ResourceRoot,"Shortcuts"),Path.Combine(identity.ResourceRoot,"Icons"));
        if(!LauncherRecoveryBasis.Exists(identity.ResourceRoot)&&LauncherRecoveryTransitionApproval.ReadApproved(identity)!=null)
        {
            if(confirmRecovery==null)throw new IOException("Explicit recovery transition confirmation is required");
            LauncherRecoveryBasis.TransitionApproved(identity,store,legacy,confirmRecovery);
        }
        if(LauncherRecoveryBasis.Exists(identity.ResourceRoot))
        {
            LauncherAggregateContext.RequireRecoveryOwner(store.Identity);
            var recorded=LauncherRecoveryOrigin.Read(identity,source,assets);var basis=new LauncherRecoveryBasis(identity.ResourceRoot,recorded.Binding(identity.ResourceRoot));basis.Resume(store);basis.FinishPublication(store,true);
        }
        if(state.Status!=LauncherLoadStatus.Missing)return InspectExisting(identity,state,source,assets,language);
        if(source!=null)
        {
            if(File.Exists(Path.Combine(identity.ResourceRoot,LauncherNativeProfile.OriginFile)))throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
            // Existing V2 evidence plus an absent document is a recovery case, never remigration.
            if(Directory.Exists(Path.Combine(identity.ResourceRoot,"Recovery"))||Directory.Exists(Path.Combine(identity.ResourceRoot,"Backups")))throw new LauncherRecoveryException("LauncherRecoveryMissing");
            var preview=LauncherMigrationPreview.Analyze(source,state,assets,Localization.Get("LauncherTitle",language),identity.ResourceRoot);
            if(!preview.CanMigrate)throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
            if(!confirm(preview))throw new OperationCanceledException("Migration declined");
            var rechecked=LauncherMigrationPreview.Analyze(legacy.Read(),LauncherRepositoryState.Decode(store.Read()),assets,Localization.Get("LauncherTitle",language),identity.ResourceRoot);
            if(!rechecked.CanMigrate||rechecked.Signature!=preview.Signature)throw new LauncherRecoveryException("LauncherRecoveryForeign");
            var migration=new LauncherMigrationCoordinator(legacy,store,new(Path.Combine(identity.ResourceRoot,"Backups"),assets),assets,Localization.Get("LauncherTitle",language));
            var result=migration.Run(source.Hash);
            if(result.Outcome!=LauncherMigrationOutcome.Migrated)throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
            return InspectExisting(identity,LauncherRepositoryState.Decode(store.Read()),legacy.Read(),assets,language);
        }
        // Truly fresh profile only. Existing evidence with a missing document is not a new install.
        if(Directory.Exists(identity.ResourceRoot))
        {
            using var root=new LauncherSafeDirectory(identity.ResourceRoot,false);
            if(root.Files().Length!=0||root.Directories().Length!=0)throw new LauncherRecoveryException("LauncherRecoveryMissing");
        }
        else if(File.Exists(identity.ResourceRoot))throw new LauncherRecoveryException("LauncherRecoveryStorage");
        var initial=new LauncherDocument{Widgets=[new(){Id=Guid.NewGuid(),Name=Localization.Get("LauncherTitle",language)}]};
        var profile=LauncherNativeProfile.Begin(identity,initial);
        using(var repository=new LauncherRepository(store,new LauncherBackupStore(Path.Combine(identity.ResourceRoot,"Backups"),assets),assets))
        {
            var result=repository.Initialize(initial);
            if(!result.Confirmed)throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
        }
        profile.Complete(identity.ResourceRoot,LauncherRepositoryState.Decode(store.Read()));
        return InspectExisting(identity,LauncherRepositoryState.Decode(store.Read()),legacy.Read(),assets,language);
    }
}

internal sealed partial class LauncherAggregateContext
{
    internal static LauncherAggregateContext CreateRegular(SingleInstanceGuard instance,string language,Func<LauncherMigrationPreview,bool> confirm,Func<bool>? confirmRecovery=null)
    {
#if MARKETING_EXPORT
        throw new InvalidOperationException("Marketing builds cannot activate the regular launcher");
#else
        instance.RequireProductionOwnership();
        using var user=WindowsIdentity.GetCurrent();
        var identity=new LauncherStartupIdentity(user.User!.Value,Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WallpaperControl","Launcher"),WidgetSettings.RegistryPath);
        var legacy=new LauncherRegistryLegacySource(identity.RegistryPath);var inner=new LauncherRegistryDocumentStore(identity.RegistryPath);
        var session=LauncherRegularStartup.Prepare(identity,inner,legacy,language,confirm,confirmRecovery);
        if(session.Approval!=null)return CreateProduction(session.Approval,instance,language);
        var profile=session.Native!;var assets=new LauncherManagedAssets(Path.Combine(identity.ResourceRoot,"Shortcuts"),Path.Combine(identity.ResourceRoot,"Icons"));
        var store=new LauncherProductionStore(inner,legacy,null,instance,value=>profile.Verify(LauncherRepositoryState.Decode(value),legacy.Read(),assets,identity.ResourceRoot,true));
        lock(ownersLock)
        {
            if(!owners.Add(store.Identity))throw new InvalidOperationException("One aggregate context per store is required");
            try{return new(identity.RegistryPath,identity.ResourceRoot,store,legacy,()=>new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false},info=>{using var process=System.Diagnostics.Process.Start(info);},language,true,mode:LauncherOperatingMode.ProductionV2,nativeProfile:profile);}
            catch{owners.Remove(store.Identity);throw;}
        }
#endif
    }
    internal static LauncherAggregateContext CreateRegularFixture(string key,string root,string language,Func<LauncherMigrationPreview,bool> confirm,Func<bool>? confirmRecovery=null)
    {
        ValidateIsolation(key,root);
        var store=new LauncherRegistryDocumentStore(key);var legacy=new LauncherRegistryLegacySource(key);
        var session=LauncherRegularStartup.Prepare(new("fixture-sid",root,root,key),store,legacy,language,confirm,confirmRecovery);
        var assets=new LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
        var guarded=new LauncherStartupFixtureStore(store,value=> {
            if(session.Approval!=null)session.Approval.VerifyState(LauncherRepositoryState.Decode(value),legacy.Read(),assets,language,root,true);
            else session.Native!.Verify(LauncherRepositoryState.Decode(value),legacy.Read(),assets,root,true);
        });
        lock(ownersLock)
        {
            if(!owners.Add(store.Identity))throw new InvalidOperationException("One aggregate context per store is required");
            try{return new(key,root,guarded,legacy,null,_=>throw new IOException("No real programs in startup fixture"),language,false,approval:session.Approval,nativeProfile:session.Native);}
            catch{owners.Remove(store.Identity);throw;}
        }
    }
}
