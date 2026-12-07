using System.Text;
using System.Text.Json;
namespace WallpaperControl;
internal sealed record LauncherRecoveryOrigin(LauncherRegularSession Session,LauncherDocument Initial,LauncherBackupPackage? MigrationPackage,bool PendingArchive)
{
    internal string Binding(string root)=>Session.Native?.RecoveryBinding??Session.Approval!.RecoveryBinding(root);
    internal static LauncherRecoveryOrigin Read(LauncherStartupIdentity identity,LauncherStoredValue? legacy,LauncherManagedAssets assets)
    {
        string root=identity.ResourceRoot;
        if(File.Exists(Path.Combine(root,LauncherNativeProfile.OriginFile))||File.Exists(Path.Combine(root,LauncherNativeProfile.CompleteFile)))
        {if(legacy!=null)throw new LauncherRecoveryException("LauncherRecoveryForeign");var native=LauncherNativeProfile.Read(identity,true);return new(new(null,native),LauncherDocumentJson.Read(native.InitialJson).Document!,null,false);}
        if(legacy==null)throw new LauncherRecoveryException("LauncherRecoveryMissing");
        var catalog=new LauncherBackupStore(Path.Combine(root,"Backups"),assets);var candidates=new List<(LauncherBackupPackage Package,bool Pending)>();using(var directory=new LauncherSafeDirectory(Path.Combine(root,"Backups"),false))
        {
            if(directory.Files().Any(n=>!LauncherRecoveryBasis.Exists(root)||n!="recovery-format2.guard"))throw new IOException("Unrecognized backup catalog");
            foreach(var name in directory.Directories())
            {
                bool pending=name.StartsWith(".pending-",StringComparison.Ordinal);if(!Guid.TryParseExact(pending?name[9..]:name,"N",out var id))throw new IOException("Unknown backup directory");
                LauncherBackupPackage package;try{package=pending?catalog.ReadPrepared(id):catalog.Read(id);}catch(IOException){continue;}if(package.Manifest.FormatVersion==2&&package.Manifest.Protected)candidates.Add((package,pending));
            }
        }
        if(candidates.Count!=1)throw new LauncherRecoveryException("LauncherRecoveryMissing");var selected=candidates[0];var package0=selected.Package;
        var plan=JsonSerializer.Deserialize<LauncherMigrationPlan>(package0.MigrationPlanJson!)??throw new IOException("Missing origin plan");var initial=plan.GetCandidate();
        if(package0.Stored!=legacy||plan.PlanVersion!=1||plan.MigrationId!=package0.Manifest.Id||plan.SourceHash!=legacy.Hash||!plan.CanInitialize||initial==null||initial.Widgets.Count!=1||initial.Migration?.MigrationId!=plan.MigrationId||initial.Migration.SourceHash!=legacy.Hash||plan.ContextHash!=LauncherBackupStore.Hash(Encoding.UTF8.GetBytes("reader-v1\n"+initial.Widgets[0].Name+"\n"+assets.MigrationPolicyKey)))throw new LauncherRecoveryException("LauncherRecoveryForeign");
        initial.Migration.Status="Completed";
        var approval=new LauncherProductionApproval{FormatVersion=2,ActivationApproved=true,Acknowledgement=LauncherProductionApproval.Confirmation,TargetSid=identity.Sid,ProfileDirectory=identity.ProfileDirectory,ResourceRoot=root,RegistryPath=identity.RegistryPath,LegacyHash=legacy.Hash,MigrationAnchor=plan.MigrationId,MigrationContextHash=plan.ContextHash,MinimumRevision=0};
        return new(new(approval,null),initial,package0,selected.Pending);
    }
    internal bool Accepts(LauncherDocument document)=>JsonSerializer.Serialize(document.Migration)==JsonSerializer.Serialize(Initial.Migration);
}
internal sealed partial class LauncherBackupStore
{
    internal LauncherBackupPackage ReadPrepared(Guid id){using var gate=Acquire();return ReadDirectory(".pending-"+id.ToString("N"),id);}
    internal void PublishPrepared(LauncherBackupPackage package)
    {using var gate=Acquire();using var directory=new LauncherSafeDirectory(root,false);if(!directory.Directories().Contains(package.Manifest.Id.ToString("N"))){var checkedPackage=ReadPrepared(package.Manifest.Id);if(checkedPackage.Stored!=package.Stored||checkedPackage.MigrationPlanJson!=package.MigrationPlanJson)throw new IOException("Prepared original differs");directory.MoveDirectory(".pending-"+package.Manifest.Id.ToString("N"),package.Manifest.Id.ToString("N"));}Read(package.Manifest.Id);}
}
