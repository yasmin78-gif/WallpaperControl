using System.Security.Principal;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace WallpaperControl;

// A concrete, explicit activation decision. No file is created or enabled by normal startup.
internal sealed class LauncherProductionApproval
{
    public int FormatVersion { get; set; } = 1;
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
        if(FormatVersion!=1||!ActivationApproved||Acknowledgement!=Confirmation)throw new InvalidOperationException("Explicit activation approval is required.");
        if(TargetSid!=sid||!Same(ProfileDirectory,profile)||!Same(ResourceRoot,root)||RegistryPath!=WidgetSettings.RegistryPath)
            throw new InvalidOperationException("Approved target profile or resource identity does not match this process.");
        if(WidgetIds==null||WidgetIds.Any(id=>id==Guid.Empty)||WidgetIds.Distinct().Count()!=WidgetIds.Length)throw new InvalidOperationException("Invalid approved widget identities.");
        if(LegacyHash!=null&&(LegacyHash.Length!=64||!LegacyHash.All(Uri.IsHexDigit)))throw new InvalidOperationException("Invalid approved legacy hash.");
    }
    private static bool Same(string a,string b)=>Path.TrimEndingDirectorySeparator(Path.GetFullPath(a)).Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(b)),StringComparison.OrdinalIgnoreCase);
    internal void VerifyState(LauncherRepositoryState state,LauncherStoredValue? legacy,LauncherManagedAssets assets,string language,string root)
    {
        if(legacy?.Hash!=LegacyHash)throw new IOException("Approved Legacy source changed; an old writer may have run.");
        if(state.Status==LauncherLoadStatus.Valid)
        {
            if(!state.GetDocument()!.Widgets.Select(w=>w.Id).Order().SequenceEqual(WidgetIds.Order()))throw new IOException("Approved widget identities changed.");
            return;
        }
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
    string? legacyHash,SingleInstanceGuard instance) : ILauncherDocumentStore
{
    public string Identity=>inner.Identity;
    private void Verify()
    {
        if(!instance.HoldsProductionInstance)throw new IOException("Primary instance ownership lost.");
        if(legacy.Read()?.Hash!=legacyHash)throw new IOException("Approved legacy source changed.");
    }
    public IDisposable Acquire() { Verify(); return inner.Acquire(); }
    public LauncherStoredValue? Read() { Verify(); return inner.Read(); }
    public void Write(string json) { Verify(); inner.Write(json); }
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
        var store=new LauncherProductionStore(new(WidgetSettings.RegistryPath),legacy,frozen.LegacyHash,instance);
        var assets=new LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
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
