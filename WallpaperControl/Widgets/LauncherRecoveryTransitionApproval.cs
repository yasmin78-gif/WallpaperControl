using System.Security.Principal;
using System.Security.Cryptography;
namespace WallpaperControl;
internal sealed class LauncherRecoveryTransitionApprovalException():IOException("Recovery transition approval requires review");

// A one-time local authorization, never created or armed by ordinary startup.
// This is recovery-transition consent, not document schema or Format-2 activation.
internal sealed record LauncherRecoveryTransitionApproval(int FormatVersion,string Purpose,bool TransitionApproved,bool EvidenceReleaseApproved,string Acknowledgement,LauncherStartupIdentity Identity,string Binding,string SourceHash,string? LegacyHash,string InventoryHash,string BackupVerificationHash,string[] BuildHashes)
{
    internal const string RequiredPurpose="WallpaperControl.RecoveryCheckpointTransition.v1";
    internal const string Confirmation="Explicitly approved productive recovery transition and evidence release";
    internal static string Location(LauncherStartupIdentity identity)=>Path.GetFullPath(identity.ResourceRoot)+".recovery-transition.json";
    internal static string BuildHash=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(LauncherRecoveryTransitionApproval).Assembly.Location)));
    internal static bool IsFixture(string root)
    {
        string full=Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));string name=Path.GetFileName(full);const string prefix="WallpaperControl.LauncherIntegration-";
        return full.StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath()))+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)&&name.StartsWith(prefix,StringComparison.Ordinal)&&Guid.TryParseExact(name[prefix.Length..],"N",out _);
    }
    internal static void RequireIdentity(LauncherStartupIdentity identity)
    {
        if(identity==null||string.IsNullOrWhiteSpace(identity.Sid)||string.IsNullOrWhiteSpace(identity.ProfileDirectory)||string.IsNullOrWhiteSpace(identity.ResourceRoot)||string.IsNullOrWhiteSpace(identity.RegistryPath))throw new LauncherRecoveryException("LauncherRecoveryForeign");
        if(identity.Sid=="fixture-sid") {LauncherAggregateContext.ValidateIsolation(identity.RegistryPath,identity.ResourceRoot);if(identity.ProfileDirectory!=identity.ResourceRoot)throw new IOException("Fixture profile differs");return;}
        using var current=WindowsIdentity.GetCurrent();
        string expectedRoot=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WallpaperControl","Launcher");
        if(identity.Sid!=current.User?.Value||!Same(identity.ProfileDirectory,Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))||!Same(identity.ResourceRoot,expectedRoot)||identity.RegistryPath!=WidgetSettings.RegistryPath)throw new LauncherRecoveryException("LauncherRecoveryForeign");
    }
    private static bool Same(string a,string b)=>Path.TrimEndingDirectorySeparator(Path.GetFullPath(a)).Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(b)),StringComparison.OrdinalIgnoreCase);
    private static bool Hash(string? value)=>value?.Length==64&&value.All(Uri.IsHexDigit);
    internal static LauncherRecoveryTransitionApproval? ReadApproved(LauncherStartupIdentity identity)
    {
        RequireIdentity(identity);string path=Location(identity);if(!File.Exists(path))return null;
        try
        {
        using var parent=new LauncherSafeDirectory(Path.GetDirectoryName(path)!,false);
        var approval=LauncherRecoveryCodec.Decode<LauncherRecoveryTransitionApproval>(parent.Read(Path.GetFileName(path),64*1024));
        if(!approval.TransitionApproved&&!approval.EvidenceReleaseApproved)return null;
        if(approval.FormatVersion!=1||approval.Purpose!=RequiredPurpose||!approval.TransitionApproved||!approval.EvidenceReleaseApproved||approval.Acknowledgement!=Confirmation||approval.Identity!=identity||!Hash(approval.Binding)||!Hash(approval.SourceHash)||approval.LegacyHash!=null&&!Hash(approval.LegacyHash)||!Hash(approval.InventoryHash)||!Hash(approval.BackupVerificationHash)||approval.BuildHashes==null||!approval.BuildHashes.Contains(BuildHash,StringComparer.OrdinalIgnoreCase))throw new LauncherRecoveryException("LauncherRecoveryForeign");
        return approval;
        }
        catch(Exception error) when(error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or ArgumentException)
        {throw new LauncherRecoveryTransitionApprovalException();}
    }
    internal void VerifySource(ILauncherDocumentStore store,ILauncherLegacySource legacy,string binding)
    {
        try
        {
        if(store.Identity!=Identity.StoreIdentity||legacy.Identity!=new LauncherRegistryLegacySource(Identity.RegistryPath).Identity||Binding!=binding||store.Read()?.Hash!=SourceHash||legacy.Read()?.Hash!=LegacyHash||InventoryHash!=InventorySignature(Identity.ResourceRoot))throw new IOException("Approved transition source changed");
        }
        catch(Exception error) when(error is IOException or UnauthorizedAccessException or ArgumentException)
        {throw new LauncherRecoveryTransitionApprovalException();}
    }
    // One-time read-only inventory. Existing per-snapshot write budgets remain unchanged;
    // protected snapshots are not given a new aggregate size cap merely to hash them.
    internal static LauncherRecoveryFile[] CompleteInventory(string root)
    {
        var files=new List<LauncherRecoveryFile>();
        void Walk(string relative)
        {
            using var directory=new LauncherSafeDirectory(Path.Combine(root,relative),false);
            foreach(var name in directory.Files()){var proof=directory.HashFile(name);files.Add(new(Path.Combine(relative,name),proof.Length,proof.Hash));}
            foreach(var name in directory.Directories())Walk(Path.Combine(relative,name));
        }
        Walk("");return files.OrderBy(f=>f.Path,StringComparer.Ordinal).ToArray();
    }
    internal static string InventorySignature(string root)=>LauncherRecoverySafety.Signature(CompleteInventory(root));
    internal LauncherRecoveryTransitionConsent Freeze()=>new(1,RequiredPurpose,Identity,Binding,SourceHash,InventoryHash,BackupVerificationHash,LauncherBackupStore.Hash(LauncherRecoveryCodec.Encode(this)));
}
internal sealed record LauncherRecoveryTransitionConsent(int FormatVersion,string Purpose,LauncherStartupIdentity Identity,string Binding,string OriginalSourceHash,string OriginalInventoryHash,string BackupVerificationHash,string ApprovalHash)
{
    internal const string FileName="transition-consent.json";
    internal void Verify(string root,string binding,string? storeIdentity=null)
    {
        LauncherRecoveryTransitionApproval.RequireIdentity(Identity);
        bool Hash(string? value)=>value?.Length==64&&value.All(Uri.IsHexDigit);
        if(FormatVersion!=1||Purpose!=LauncherRecoveryTransitionApproval.RequiredPurpose||Path.GetFullPath(Identity.ResourceRoot)!=Path.GetFullPath(root)||Binding!=binding||storeIdentity!=null&&Identity.StoreIdentity!=storeIdentity||!Hash(OriginalSourceHash)||!Hash(OriginalInventoryHash)||!Hash(BackupVerificationHash)||!Hash(ApprovalHash))throw new LauncherRecoveryException("LauncherRecoveryForeign");
    }
}
