using System.Text;
using System.Text.Json;
namespace WallpaperControl;

// Read-only analysis: never creates resource directories, backups or registry values.
internal sealed class LauncherMigrationPreview
{
    public string V2Status { get; init; } = "";
    public string? SourceHash { get; init; }
    public LauncherMigrationPlan? Plan { get; init; }
    public List<string> Blockers { get; } = [];
    public List<LauncherBackupAsset> Assets { get; } = [];
    public long ArchivePayloadBytes { get; private set; }
    public long ConservativeRequiredBytes { get; private set; }
    public long AvailableBytes { get; private set; }
    public string Signature { get; private set; } = "";
    public bool CanMigrate => Plan?.CanInitialize==true && Blockers.Count==0;
    internal static LauncherMigrationPreview Analyze(LauncherStoredValue? legacy, LauncherRepositoryState v2, LauncherManagedAssets assets, string title, string root)
    {
        var preview=new LauncherMigrationPreview { V2Status=v2.Status.ToString(),SourceHash=legacy?.Hash,
            Plan=v2.Status==LauncherLoadStatus.Missing&&legacy!=null ? new LauncherLegacyMigrationReader(assets).Analyze(legacy,title) : null };
        if(v2.Status==LauncherLoadStatus.Valid) return preview; // An intentional empty V2 is also authoritative.
        if(v2.Status!=LauncherLoadStatus.Missing)preview.Blockers.Add("ExistingV2NotEditable");
        if(legacy==null)preview.Blockers.Add("MissingLegacySource");
        if(preview.Plan is { } plan)
        {
            preview.Blockers.AddRange(plan.Blockers);
            foreach(var reference in plan.BackupReferences().DistinctBy(r=>(r.Path,r.Kind)))
            {
                try
                {
                    if(!assets.AllowsLegacy(reference.Path,reference.Kind)) { preview.Assets.Add(new(reference.Path,reference.Kind,LauncherBackupAssetState.External,null,null,0)); continue; }
                    string folder=Path.GetDirectoryName(Path.GetFullPath(reference.Path))!;
                    if(!Directory.Exists(folder)) { preview.Assets.Add(new(reference.Path,reference.Kind,LauncherBackupAssetState.Missing,null,null,0)); continue; }
                    using var directory=new LauncherSafeDirectory(folder,false);
                    string name=Path.GetFileName(reference.Path);
                    if(!directory.Exists(name)) { preview.Assets.Add(new(reference.Path,reference.Kind,LauncherBackupAssetState.Missing,null,null,0)); continue; }
                    var bytes=directory.Read(name,64L*1024*1024);
                    preview.Assets.Add(new(reference.Path,reference.Kind,LauncherBackupAssetState.Owned,null,LauncherBackupStore.Hash(bytes),bytes.LongLength));
                }
                catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException) { preview.Blockers.Add("UnsafeOrUnreadableResource:"+ex.GetType().Name); }
            }
            preview.ArchivePayloadBytes=checked((legacy!.Raw.Length+plan.ToJson().Length)*2L+preview.Assets.Sum(a=>a.Length));
            // Source/plan/assets plus ample manifest allowance and a full transient-copy reserve.
            preview.ConservativeRequiredBytes=checked((preview.ArchivePayloadBytes+4L*1024*1024)*2);
            try { preview.AvailableBytes=new DriveInfo(Path.GetPathRoot(Path.GetFullPath(root))!).AvailableFreeSpace; }
            catch(IOException) { preview.Blockers.Add("FreeSpaceUnavailable"); }
            if(preview.ConservativeRequiredBytes>preview.AvailableBytes)preview.Blockers.Add("InsufficientFreeSpace");
            if(preview.ArchivePayloadBytes+4L*1024*1024>256L*1024*1024)preview.Blockers.Add("ArchiveQuotaExceeded");
            string backups=Path.Combine(root,"Backups");
            if(File.Exists(backups))preview.Blockers.Add("BackupCatalogPathIsFile");
            if(Directory.Exists(backups))
            {
                // Read only independently validated packages. Never call retention/cleanup.
                using var catalog=new LauncherSafeDirectory(backups,false);
                if(catalog.Files().Length!=0)preview.Blockers.Add("ExistingBackupCatalogRequiresReview");
                var packages=new LauncherBackupStore(backups,assets);
                foreach(string child in catalog.Directories())
                {
                    try
                    {
                        if(!Guid.TryParseExact(child,"N",out var id))throw new IOException("Unrecognized backup directory.");
                        var package=packages.Read(id);
                        if(!package.Manifest.Protected||package.Manifest.FormatVersion!=2||package.Stored!=legacy||package.MigrationPlanJson!=plan.ToJson()||package.Manifest.Id!=plan.MigrationId)
                            preview.Blockers.Add("ExistingBackupCatalogRequiresReview");
                    }
                    catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException) { preview.Blockers.Add("ExistingBackupCatalogRequiresReview"); }
                }
            }
        }
        preview.Signature=LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { preview.SourceHash, Plan=preview.Plan?.ToJson(), preview.Assets })));
        return preview;
    }
}
