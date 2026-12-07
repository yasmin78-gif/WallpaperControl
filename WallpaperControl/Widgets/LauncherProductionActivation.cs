using System.Security.Principal;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace WallpaperControl;

// A concrete, explicit activation decision. No file is created or enabled by normal startup.
internal sealed class LauncherProductionApproval
{
    public int FormatVersion { get; set; } = 1;
    public string? MigrationContextHash { get; set; }
    public long MinimumRevision { get; set; }
    public Guid? MigrationAnchor { get; set; }
    public bool ActivationApproved { get; set; }
    public bool MigrationApproved { get; set; }
    public string Acknowledgement { get; set; } = "";
    public string TargetSid { get; set; } = "";
    public string ProfileDirectory { get; set; } = "";
    public string ResourceRoot { get; set; } = "";
    public string RegistryPath { get; set; } = "";
    public string? LegacyHash { get; set; }
    public string? PreviewSignature { get; set; }
    public Guid[] WidgetIds { get; set; } = [];
    internal const string Confirmation="Activate this exact WallpaperControl V2 profile after preview approval";
    internal static LauncherProductionApproval Read(string path)
    {
        if(!Path.IsPathFullyQualified(path))throw new IOException("An explicit absolute approval file is required.");
        using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(path)!,false);
        var bytes=directory.Read(Path.GetFileName(path),64*1024);
        using var json=JsonDocument.Parse(bytes);
        if(json.RootElement.ValueKind!=JsonValueKind.Object||json.RootElement.EnumerateObject().GroupBy(p=>p.Name,StringComparer.OrdinalIgnoreCase).Any(g=>g.Count()!=1))throw new IOException("Ambiguous activation approval.");
        return JsonSerializer.Deserialize<LauncherProductionApproval>(bytes,new JsonSerializerOptions { UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow })??throw new IOException("Missing activation approval.");
    }
    internal void ValidateProfile(string sid,string profile,string root)
    {
        if(FormatVersion is not (1 or 2)||!ActivationApproved||Acknowledgement!=Confirmation)throw new InvalidOperationException("Explicit activation approval is required.");
        if(FormatVersion==2&&(MigrationAnchor==null||MigrationAnchor==Guid.Empty||MigrationApproved||MinimumRevision<0||MigrationContextHash?.Length!=64))throw new InvalidOperationException("Format 2 binds an existing completed lineage, never a new migration.");
        if(TargetSid!=sid||!Same(ProfileDirectory,profile)||!Same(ResourceRoot,root)||RegistryPath!=WidgetSettings.RegistryPath)
            throw new InvalidOperationException("Approved target profile or resource identity does not match this process.");
        if(WidgetIds==null||WidgetIds.Any(id=>id==Guid.Empty)||WidgetIds.Distinct().Count()!=WidgetIds.Length)throw new InvalidOperationException("Invalid approved widget identities.");
        if(LegacyHash!=null&&(LegacyHash.Length!=64||!LegacyHash.All(Uri.IsHexDigit)))throw new InvalidOperationException("Invalid approved legacy hash.");
    }
    private static bool Same(string a,string b)=>Path.TrimEndingDirectorySeparator(Path.GetFullPath(a)).Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(b)),StringComparison.OrdinalIgnoreCase);
    internal string RecoveryBinding(string root)=>LauncherBackupStore.Hash(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {TargetSid,Profile=Path.TrimEndingDirectorySeparator(Path.GetFullPath(ProfileDirectory)).ToUpperInvariant(),Root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)).ToUpperInvariant(),Store=new LauncherRegistryDocumentStore(RegistryPath).Identity,MigrationAnchor,MigrationContextHash,LegacyHash})));
    internal void VerifyState(LauncherRepositoryState state,LauncherStoredValue? legacy,LauncherManagedAssets assets,string language,string root,bool allowPreparedBackup=false)
    {
        if(FormatVersion==2)LauncherRecoveryCheckpoint.RequireFinished(root,Directory.Exists(Path.Combine(root,LauncherRecoverySafety.Folder))?RecoveryBinding(root):null);
        if(legacy?.Hash!=LegacyHash)throw new LauncherRecoveryException("LauncherRecoveryForeign");
        if(FormatVersion==1&&LauncherRecoveryJournal.Exists(root))throw new LauncherRecoveryException("LauncherRecoveryUnsupported");
        if(state.Status==LauncherLoadStatus.Valid)
        {
            if(FormatVersion==2)
            {
                var lineage=state.GetDocument()!.Migration;
                if(MigrationAnchor==null||MigrationAnchor==Guid.Empty||lineage==null||lineage.MigrationId!=MigrationAnchor||lineage.SourceHash!=LegacyHash||lineage.Status!="Completed"||lineage.PlanReference!=MigrationAnchor.Value.ToString("N")+"/plan.json")throw new LauncherRecoveryException("LauncherRecoveryForeign");
                if(state.Version!.Revision<MinimumRevision)throw new LauncherRecoveryException("LauncherRecoveryForeign");
                if(LauncherRecoveryBasis.Exists(root)){var original=new LauncherBackupStore(Path.Combine(root,"Backups"),assets).Read(MigrationAnchor!.Value);using var plan0=JsonDocument.Parse(original.MigrationPlanJson!);if(!original.Manifest.Protected||original.Stored!=legacy||plan0.RootElement.GetProperty("ContextHash").GetString()!=MigrationContextHash)throw new LauncherRecoveryException("LauncherRecoveryForeign");new LauncherRecoveryJournal(root,RecoveryBinding(root)).Inspect(state,allowPreparedBackup);return;}
                string catalogRoot=Path.Combine(root,"Backups");
                if(!Directory.Exists(catalogRoot))throw new LauncherRecoveryException("LauncherRecoveryMissing");
                bool anchorVerified=false;
                if(Directory.Exists(catalogRoot))
                {
                    using var directory=new LauncherSafeDirectory(catalogRoot,false);
                    if(directory.Files().Length!=0)throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
                    var catalog=new LauncherBackupStore(catalogRoot,assets);
                    long latest=-1;var equalBackups=new List<LauncherBackupPackage>();var normalBackups=new List<LauncherBackupPackage>();
                    IReadOnlyList<LauncherRecoveryJournal.Evidence> evidence=LauncherRecoveryJournal.Exists(root)?new LauncherRecoveryJournal(root,RecoveryBinding(root)).Inspect(state,allowPreparedBackup):[];
                    foreach(string child in directory.Directories())
                    {
                        if(!Guid.TryParseExact(child,"N",out var id))throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
                        LauncherBackupPackage package;try {package=catalog.Read(id);}catch(IOException) {throw new LauncherRecoveryException("LauncherRecoveryCorrupt");}
                        if(package.Manifest.FormatVersion==2&&package.Manifest.Protected&&package.Manifest.Id==MigrationAnchor&&package.Stored==legacy)
                        {
                            using var plan=JsonDocument.Parse(package.MigrationPlanJson!);
                            anchorVerified=plan.RootElement.GetProperty("ContextHash").GetString()==MigrationContextHash;
                        }
                        if(package.Manifest.FormatVersion==1&&package.Manifest.Revision is long revision) {normalBackups.Add(package);latest=Math.Max(latest,revision);if(revision==state.Version.Revision)equalBackups.Add(package);}
                    }
                    if(evidence.Count>0&&!evidence.Any(e=>normalBackups.Any(b=>b.Manifest.Id==e.Intent.BackupId&&b.Stored.Hash==e.Intent.OldHash)&&(e.Completion?.ObservedHash==state.Stored!.Hash||allowPreparedBackup&&e.Completion==null&&(e.Intent.OldHash==state.Stored!.Hash||e.Intent.NewHash==state.Stored!.Hash))))throw new LauncherRecoveryException("LauncherRecoveryMissing");
                    if(state.Version.Revision<latest)throw new LauncherRecoveryException("LauncherRecoveryForeign");
                    if(!allowPreparedBackup&&equalBackups.Any(package=>package.Stored!=state.Stored||!LauncherRecoveryJournal.ConfirmsUnchanged(evidence,package.Manifest.Id,state.Stored!,state.Version.Revision)))throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
                }
                if(!anchorVerified)throw new LauncherRecoveryException("LauncherRecoveryMissing");
                return;
            }
            if(!state.GetDocument()!.Widgets.Select(w=>w.Id).Order().SequenceEqual(WidgetIds.Order()))throw new IOException("Approved widget identities changed.");
            return;
        }
        if(FormatVersion==2)throw new LauncherRecoveryException(state.Status==LauncherLoadStatus.Unsupported?"LauncherRecoveryUnsupported":state.Status==LauncherLoadStatus.StorageError?"LauncherRecoveryStorage":"LauncherRecoveryCorrupt");
        if(state.Status!=LauncherLoadStatus.Missing)throw new IOException("Existing V2 is damaged, unsupported or unknown.");
        if(!MigrationApproved||string.IsNullOrEmpty(PreviewSignature))throw new IOException("Concrete migration preview has not been approved.");
        var preview=LauncherMigrationPreview.Analyze(legacy,state,assets,Localization.Get("LauncherTitle",language),root);
        if(!preview.CanMigrate||preview.Signature!=PreviewSignature||!preview.Plan!.GetCandidate()!.Widgets.Select(w=>w.Id).Order().SequenceEqual(WidgetIds.Order()))
            throw new IOException("Approved migration preview no longer matches; review again.");
    }
}

// Every access also detects changes made by a non-V2 Legacy writer. The primary
// global per-SID instance guard remains owned by Program for the entire UI lifetime.
internal sealed class LauncherProductionStore(LauncherRegistryDocumentStore inner,ILauncherLegacySource legacy,
    string? legacyHash,SingleInstanceGuard instance,Action<LauncherStoredValue?>? verifyDocument=null) : ILauncherDocumentStore
{
    public string Identity=>inner.Identity;
    private void Verify()
    {
        if(!instance.HoldsProductionInstance)throw new IOException("Primary instance ownership lost.");
        if(legacy.Read()?.Hash!=legacyHash)throw new IOException("Approved legacy source changed.");
    }
    public IDisposable Acquire() { Verify(); return inner.Acquire(); }
    public LauncherStoredValue? Read() { Verify();var value=inner.Read();verifyDocument?.Invoke(value);return value; }
    public void Write(string json) { Verify();verifyDocument?.Invoke(new(json));inner.Write(json); }
}
internal sealed partial class LauncherAggregateContext
{
    private readonly LauncherProductionApproval? productionApproval;
    private readonly ILauncherLegacySource? productionLegacy;
    internal static LauncherAggregateContext CreateProduction(LauncherProductionApproval approval,SingleInstanceGuard instance,string language)
    {
#if MARKETING_EXPORT
        throw new InvalidOperationException("Marketing export builds cannot activate a production launcher.");
#else
        instance.RequireProductionOwnership();
        using var identity=WindowsIdentity.GetCurrent();
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WallpaperControl","Launcher");
        // Freeze approval before retaining it: callers cannot mutate the authorization after validation.
        var frozen=JsonSerializer.Deserialize<LauncherProductionApproval>(JsonSerializer.Serialize(approval))!;
        frozen.ValidateProfile(identity.User!.Value,Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),root);
        var legacy=new LauncherRegistryLegacySource(WidgetSettings.RegistryPath);
        var assets=new LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
        var store=new LauncherProductionStore(new(WidgetSettings.RegistryPath),legacy,frozen.LegacyHash,instance,
            frozen.FormatVersion==2 ? value=>frozen.VerifyState(LauncherRepositoryState.Decode(value),legacy.Read(),assets,language,root,allowPreparedBackup:true) : null);
        // Read-only, before any directory creation or migration. No fallback to a Legacy host on failure.
        frozen.VerifyState(LauncherRepositoryState.Decode(store.Read()),legacy.Read(),assets,language,root);
        lock(ownersLock)
        {
            if(!owners.Add(store.Identity))throw new InvalidOperationException("One aggregate context per store is required.");
            try
            {
                return new(WidgetSettings.RegistryPath,root,store,legacy,()=>new HttpClientHandler { AllowAutoRedirect=false,UseCookies=false },
                    info=> { using var process=System.Diagnostics.Process.Start(info); },language,true,
                    mode:LauncherOperatingMode.ProductionV2,approval:frozen);
            }
            catch { owners.Remove(store.Identity); throw; }
        }
#endif
    }
}
