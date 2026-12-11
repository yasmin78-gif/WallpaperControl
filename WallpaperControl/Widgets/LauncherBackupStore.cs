using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WallpaperControl;

internal sealed class LauncherBackupManifest
{
    [JsonRequired] public int FormatVersion { get; set; } = 1;
    [JsonRequired] public Guid Id { get; set; }
    [JsonRequired] public DateTimeOffset CreatedUtc { get; set; }
    [JsonRequired] public bool Protected { get; set; }
    [JsonRequired] public string NativeKind { get; set; } = "String";
    [JsonRequired] public bool IsJsonString { get; set; } = true;
    [JsonRequired] public string RawHash { get; set; } = "";
    [JsonRequired] public int? SchemaVersion { get; set; }
    [JsonRequired] public long? Revision { get; set; }
    [JsonRequired] public bool ResourcesComplete { get; set; }
    public string RawEncoding { get; set; } = "utf8";
    public string? MigrationPlanHash { get; set; }
    public string? MigrationSourceHash { get; set; }
    [JsonRequired] public List<LauncherBackupAsset> Assets { get; set; } = [];
}
internal sealed record LauncherBackupPackage(LauncherBackupManifest Manifest, LauncherStoredValue Stored,
    IReadOnlyDictionary<string, byte[]> Files, string? MigrationPlanJson = null);
internal sealed record LauncherBackupRetention(int MaximumCount = 20, long MaximumBytes = 256L * 1024 * 1024);

internal interface ILauncherBackupStore
{
    Guid Create(LauncherStoredValue value, bool protect = false, IReadOnlyList<LauncherResourceReference>? knownResources = null);
    LauncherBackupPackage Read(Guid id);
    LauncherResourceProof InspectResources();
}
internal sealed partial class LauncherBackupStore : ILauncherBackupStore
{
    private static readonly UTF8Encoding utf8 = new(false, true);
    private static readonly JsonSerializerOptions options = new() { Converters = { new JsonStringEnumConverter(allowIntegerValues: false) } };
    private readonly string root;
    private readonly LauncherManagedAssets assets;
    private readonly LauncherBackupRetention retention;
    private readonly Action<string>? checkpoint;
    internal LauncherBackupStore(string root, LauncherManagedAssets assets, LauncherBackupRetention? retention = null, Action<string>? checkpoint = null)
    {
        this.root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)); this.assets = assets; this.retention = retention ?? new(); this.checkpoint = checkpoint;
        if (this.retention.MaximumCount < 2 || this.retention.MaximumBytes < 1024) throw new ArgumentOutOfRangeException(nameof(retention));
    }
    internal static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    private readonly Dictionary<Guid,Func<LauncherResourceProof>> resourceGuards=[];
    internal IDisposable ProtectResources(Func<LauncherResourceProof> inspect)
    {using var gate=Acquire();Guid id=Guid.NewGuid();resourceGuards.Add(id,inspect);return new ResourceGuard(this,id);}
    private sealed class ResourceGuard(LauncherBackupStore owner,Guid id):IDisposable
    {public void Dispose(){using var gate=owner.Acquire();owner.resourceGuards.Remove(id);}}
    private bool Referenced(Guid id)
    {
        if(!LauncherRecoveryBasis.Exists(Path.GetDirectoryName(root)!))return false;
        string path=LauncherSafeDirectory.CanonicalResourcePath(Path.Combine(root,id.ToString("N")));
        foreach(var inspect in resourceGuards.Values){var proof=inspect();if(!proof.CanConsiderCleanup)return true;foreach(var held in proof.RetainedPaths){string canonical;try{canonical=LauncherSafeDirectory.CanonicalResourcePath(held);}catch(Exception error) when(error is ArgumentException or NotSupportedException or PathTooLongException){return true;}if(canonical.Equals(path,StringComparison.OrdinalIgnoreCase)||canonical.StartsWith(path+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))return true;}}
        return false;
    }
    private IDisposable Acquire() => LauncherStorageGate.Acquire("backup:" + root.ToUpperInvariant());
    public Guid Create(LauncherStoredValue value, bool protect = false, IReadOnlyList<LauncherResourceReference>? knownResources = null)
        => CreateCore(value, protect, knownResources, null, null);
    private Guid CreateCore(LauncherStoredValue value, bool protect, IReadOnlyList<LauncherResourceReference>? knownResources, string? migrationPlan, Guid? migrationId)
    {
        using var gate = Acquire(); using var directory = new LauncherSafeDirectory(root, true);
        if (migrationPlan == null && utf8.GetByteCount(value.Raw) > LauncherDocumentLimits.MaximumJsonBytes) throw new IOException("Backup raw JSON budget exceeded.");
        if (migrationPlan != null && value.Raw.Length > LauncherDocumentLimits.MaximumJsonBytes / 2) throw new IOException("Migration UTF16 source budget exceeded.");
        var doc = migrationPlan == null ? LauncherRepositoryState.Decode(value).GetDocument() : null;
        var rawBytes = migrationPlan == null ? utf8.GetBytes(value.Raw) : LauncherMigrationEncoding.Encode(value.Raw);
        if (rawBytes.Length > LauncherDocumentLimits.MaximumJsonBytes) throw new IOException("Backup raw budget exceeded.");
        var header = Header(value);
        var manifest = new LauncherBackupManifest
        {
            Id = migrationId ?? Guid.NewGuid(), CreatedUtc = DateTimeOffset.UtcNow, Protected = protect,
            NativeKind = value.NativeKind, IsJsonString = value.IsJsonString,
            RawHash = Hash(rawBytes), SchemaVersion = header.Schema, Revision = header.Revision,
            ResourcesComplete = doc != null, FormatVersion = migrationPlan == null ? 1 : 2,
            RawEncoding = migrationPlan == null ? "utf8" : "utf16le",
            MigrationPlanHash = migrationPlan == null ? null : Hash(utf8.GetBytes(migrationPlan)),
            MigrationSourceHash = migrationPlan == null ? null : value.Hash
        };
        var files = new Dictionary<string, byte[]> { ["document.json"] = rawBytes };
        if (files["document.json"].Length > LauncherDocumentLimits.MaximumJsonBytes) throw new IOException("Backup raw JSON budget exceeded.");
        if (migrationPlan != null)
        {
            files["plan.json"] = utf8.GetBytes(migrationPlan);
            if (files["plan.json"].Length > LauncherDocumentLimits.MaximumJsonBytes) throw new IOException("Migration plan budget exceeded.");
        }
        long capturedBytes = files.Values.Sum(b => b.LongLength);
        if (doc != null && knownResources != null) throw new ArgumentException("V2 references must be derived from its document.");
        var references = doc != null ? LauncherDocumentResources.Collect(doc) : knownResources ?? [];
        foreach (var reference in references.DistinctBy(r => (r.Path.ToUpperInvariant(), r.Kind)))
            {
                var captured = migrationPlan == null ? assets.Capture(reference) : assets.CaptureLegacy(reference);
                capturedBytes = checked(capturedBytes + (captured.Bytes?.LongLength ?? 0));
                if (capturedBytes > retention.MaximumBytes) throw new IOException("Backup package size budget exceeded.");
                manifest.Assets.Add(captured.Asset);
                if (captured.Bytes != null) files.Add(captured.Asset.StoredName!, captured.Bytes);
            }
        var valid = ValidPackages(directory);
        if (protect && valid.Any(p => p.Manifest.Protected)) throw new IOException("A protected backup already exists.");
        files["manifest.json"] = JsonSerializer.SerializeToUtf8Bytes(manifest, options);
        files["manifest.sha256"] = utf8.GetBytes(Hash(files["manifest.json"]));
        if (files["manifest.json"].Length > 4 * 1024 * 1024) throw new IOException("Backup manifest budget exceeded.");
        long needed = files.Values.Sum(b => (long)b.Length);
        MakeRoom(directory, valid, needed);
        string pending = ".pending-" + manifest.Id.ToString("N");
        using (var staging = new LauncherSafeDirectory(Path.Combine(root, pending), true))
        {
            foreach (var file in files.Where(p => p.Key != "manifest.json" && p.Key != "manifest.sha256")) staging.WriteNew(file.Key, file.Value);
            checkpoint?.Invoke("BackupFilesPrepared");
            staging.WriteNew("manifest.json", files["manifest.json"]);
            staging.WriteNew("manifest.sha256", files["manifest.sha256"]);
        }
        // Validate every byte before and after publication; unfinished directories are never restore points.
        ReadDirectory(pending, manifest.Id);
        checkpoint?.Invoke("BackupValidated");
        directory.MoveDirectory(pending, manifest.Id.ToString("N"));
        ReadDirectory(manifest.Id.ToString("N"), manifest.Id);
        checkpoint?.Invoke("BackupPublished");
        valid = ValidPackages(directory);
        PruneCount(directory, valid, manifest.Id);
        return manifest.Id;
    }
    public LauncherBackupPackage Read(Guid id)
    {
        using var gate = Acquire(); return ReadDirectory(id.ToString("N"), id);
    }
    private LauncherBackupPackage ReadDirectory(string child, Guid expectedId)
    {
        LauncherSafeDirectory.FileName(child);
        using var directory = new LauncherSafeDirectory(Path.Combine(root, child), false);
        if (directory.Directories().Length != 0) throw new IOException("Nested backup paths are not allowed.");
        var manifestBytes = directory.Read("manifest.json", 4 * 1024 * 1024);
        if (utf8.GetString(directory.Read("manifest.sha256", 64)) != Hash(manifestBytes)) throw new IOException("Manifest hash mismatch.");
        // Reuse the duplicate-key detector without assuming a launcher document schema.
        RejectDuplicateKeys(manifestBytes);
        var manifest = JsonSerializer.Deserialize<LauncherBackupManifest>(manifestBytes, options) ?? throw new IOException("Missing manifest.");
        if (manifest.FormatVersion is not (1 or 2) || manifest.Id == Guid.Empty || manifest.Id != expectedId || manifest.CreatedUtc == default || manifest.Assets == null || manifest.Assets.Any(a => a == null) || string.IsNullOrEmpty(manifest.NativeKind))
            throw new IOException("Invalid manifest metadata.");
        var raw = directory.Read("document.json", LauncherDocumentLimits.MaximumJsonBytes);
        if (Hash(raw) != manifest.RawHash) throw new IOException("Backup JSON hash mismatch.");
        if (manifest.FormatVersion == 1 && (manifest.RawEncoding != "utf8" || manifest.MigrationPlanHash != null || manifest.MigrationSourceHash != null)) throw new IOException("Invalid V1 encoding.");
        if (manifest.FormatVersion == 2 && manifest.RawEncoding != "utf16le") throw new IOException("Invalid migration encoding.");
        var value = new LauncherStoredValue(manifest.RawEncoding == "utf16le" ? LauncherMigrationEncoding.Decode(raw) : utf8.GetString(raw), manifest.IsJsonString, manifest.NativeKind);
        var doc = manifest.FormatVersion == 1 ? LauncherRepositoryState.Decode(value).GetDocument() : null;
        string? plan = null;
        long planLength = 0;
        if (manifest.FormatVersion == 2)
        {
            var bytes = directory.Read("plan.json", LauncherDocumentLimits.MaximumJsonBytes); planLength = bytes.LongLength;
            if (Hash(bytes) != manifest.MigrationPlanHash || value.Hash != manifest.MigrationSourceHash) throw new IOException("Migration plan/source hash mismatch.");
            plan = utf8.GetString(bytes);
            using var parsedPlan = JsonDocument.Parse(plan);
            if (parsedPlan.RootElement.GetProperty("MigrationId").GetGuid() != manifest.Id || parsedPlan.RootElement.GetProperty("SourceHash").GetString() != value.Hash) throw new IOException("Migration identity mismatch.");
        }
        var header = Header(value);
        if (manifest.ResourcesComplete != (doc != null) || manifest.SchemaVersion != header.Schema || manifest.Revision != header.Revision)
            throw new IOException("Backup metadata/document mismatch.");
        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "document.json", "manifest.json", "manifest.sha256" };
        if (plan != null) allowed.Add("plan.json");
        var files = new Dictionary<string, byte[]>();
        // An explicitly supplied raw/legacy plan can archive known assets without claiming completeness.
        var expected = doc == null
            ? manifest.Assets.Select(a => new LauncherResourceReference(Guid.Empty, a.Kind, a.OriginalPath)).ToList()
            : LauncherDocumentResources.Collect(doc).DistinctBy(r => (r.Path.ToUpperInvariant(), r.Kind)).ToList();
        if (expected.Count != manifest.Assets.Count) throw new IOException("Incomplete resource manifest.");
        long packageBytes = raw.LongLength + manifestBytes.LongLength + planLength + 64;
        foreach (var asset in manifest.Assets)
        {
            if (asset == null || string.IsNullOrWhiteSpace(asset.OriginalPath) || asset.Length < 0 || !Enum.IsDefined(asset.Kind) || !Enum.IsDefined(asset.State) || !expected.Any(r => r.Path == asset.OriginalPath && r.Kind == asset.Kind))
                throw new IOException("Unexpected resource reference.");
            expected.RemoveAll(r => r.Path == asset.OriginalPath && r.Kind == asset.Kind);
            bool owned = manifest.FormatVersion == 2 ? assets.AllowsLegacy(asset.OriginalPath, asset.Kind) : assets.Owns(asset.OriginalPath, asset.Kind);
            if ((asset.State == LauncherBackupAssetState.External) == owned || (manifest.FormatVersion == 1 && asset.Kind == LauncherResourceKind.ManagedShortcut && !owned))
                throw new IOException("Resource ownership mismatch.");
            if (asset.State == LauncherBackupAssetState.Owned)
            {
                var name = asset.StoredName ?? throw new IOException("Missing resource name.");
                LauncherSafeDirectory.FileName(name);
                if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "N", out _) || Path.GetExtension(name) != (asset.Kind == LauncherResourceKind.ManagedShortcut ? ".lnk" : ".png") || !allowed.Add(name))
                    throw new IOException("Invalid resource filename.");
                // Read checks the length on the same no-follow handle before allocation.
                // Avoid a second open just to obtain a length that is checked again by Read.
                long remaining = retention.MaximumBytes - packageBytes;
                if (remaining < 0) throw new IOException("Backup package size budget exceeded.");
                var bytes = directory.Read(name, Math.Min(64L * 1024 * 1024, remaining));
                packageBytes = checked(packageBytes + bytes.LongLength);
                if (bytes.LongLength != asset.Length || Hash(bytes) != asset.Hash) throw new IOException("Backup asset hash mismatch.");
                files.Add(name, bytes);
            }
            else if (asset.StoredName != null || asset.Hash != null || asset.Length != 0) throw new IOException("Invalid non-owned resource metadata.");
        }
        if (manifest.Assets.Where(a => a.State == LauncherBackupAssetState.Owned).GroupBy(a => a.OriginalPath, StringComparer.OrdinalIgnoreCase).Any(g => g.Select(a => a.Hash).Distinct().Count() != 1))
            throw new IOException("Shared resource captured with inconsistent bytes.");
        if (expected.Count != 0 || directory.Files().Any(f => !allowed.Contains(f))) throw new IOException("Unexpected or missing backup file.");
        return new(manifest, value, files, plan);
    }
    private static (int? Schema, long? Revision) Header(LauncherStoredValue value)
    {
        if (!value.IsJsonString) return (null, null);
        try
        {
            using var json = JsonDocument.Parse(value.Raw, new() { MaxDepth = LauncherDocumentLimits.MaximumJsonDepth });
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return (null, null);
            int? schema = root.TryGetProperty("SchemaVersion", out var s) && s.ValueKind == JsonValueKind.Number && s.TryGetInt32(out int version) ? version : null;
            long? revision = root.TryGetProperty("Revision", out var r) && r.ValueKind == JsonValueKind.Number && r.TryGetInt64(out long number) ? number : null;
            return (schema, revision);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException) { return (null, null); }
    }
    private static void RejectDuplicateKeys(byte[] bytes)
    {
        using var document = JsonDocument.Parse(bytes);
        var nodes = new Stack<JsonElement>(); nodes.Push(document.RootElement);
        while (nodes.TryPop(out var node))
            if (node.ValueKind == JsonValueKind.Object)
            {
                var keys = new HashSet<string>();
                foreach (var p in node.EnumerateObject()) { if (!keys.Add(p.Name)) throw new IOException("Duplicate manifest key."); nodes.Push(p.Value); }
            }
            else if (node.ValueKind == JsonValueKind.Array) foreach (var c in node.EnumerateArray()) nodes.Push(c);
    }
    private List<LauncherBackupPackage> ValidPackages(LauncherSafeDirectory directory)
    {
        var list = new List<LauncherBackupPackage>();
        foreach (var name in directory.Directories())
            if (Guid.TryParseExact(name, "N", out var id))
                try { list.Add(ReadDirectory(name, id)); }
                catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { }
        return list.OrderBy(p => p.Manifest.CreatedUtc).ThenBy(p => p.Manifest.Id).ToList();
    }
    private long TotalBytes(LauncherSafeDirectory directory)
    {
        long bytes = 0;
        foreach (var name in directory.Files()) bytes = checked(bytes + directory.Length(name));
        foreach (var name in directory.Directories())
        {
            using var child = new LauncherSafeDirectory(Path.Combine(root, name), false);
            if (child.Directories().Length != 0) throw new IOException("Unexpected nested backup directory.");
            foreach (var file in child.Files()) bytes = checked(bytes + child.Length(file));
        }
        return bytes;
    }
    private long PackageBytes(Guid id){using var directory=new LauncherSafeDirectory(Path.Combine(root,id.ToString("N")),false);return directory.Files().Sum(directory.Length);}
    private void MakeRoom(LauncherSafeDirectory directory, List<LauncherBackupPackage> valid, long needed)
    {
        // Protected, malformed and incomplete packages are never automatically deleted.
        while (LauncherRecoveryBasis.Exists(Path.GetDirectoryName(root)!) ? checked(valid.Where(p=>!p.Manifest.Protected).Sum(p=>PackageBytes(p.Manifest.Id))+needed)>retention.MaximumBytes||valid.Count(p=>!p.Manifest.Protected)>=retention.MaximumCount : checked(TotalBytes(directory) + needed) > retention.MaximumBytes || directory.Directories().Length >= retention.MaximumCount + 1)
        {
            var normal=valid.Where(p=>!p.Manifest.Protected&&p.Manifest.ResourcesComplete).ToList();
            var remove = LauncherRecoveryBasis.Exists(Path.GetDirectoryName(root)!) ? normal.Take(Math.Max(0,normal.Count-1)).FirstOrDefault(p=>!Referenced(p.Manifest.Id)) : valid.Take(Math.Max(0, valid.Count - 1)).FirstOrDefault(p => !p.Manifest.Protected && p.Manifest.ResourcesComplete&&!Referenced(p.Manifest.Id));
            if (remove == null) throw new IOException("Backup quota exceeded; last/protected/unknown restore points retained.");
            DeletePackage(directory, remove); valid.Remove(remove);
        }
    }
    private void PruneCount(LauncherSafeDirectory directory, List<LauncherBackupPackage> valid, Guid latest)
    {
        while ((LauncherRecoveryBasis.Exists(Path.GetDirectoryName(root)!)?valid.Count(p=>!p.Manifest.Protected):valid.Count) > retention.MaximumCount)
        {
            var remove = valid.FirstOrDefault(p => p.Manifest.Id != latest && !p.Manifest.Protected && p.Manifest.ResourcesComplete&&!Referenced(p.Manifest.Id));
            if (remove == null) throw new IOException("Protected backup count quota exceeded.");
            DeletePackage(directory, remove); valid.Remove(remove);
        }
    }
    private void DeletePackage(LauncherSafeDirectory rootDirectory, LauncherBackupPackage package)
    {
        var id = package.Manifest.Id;if(Referenced(id))throw new IOException("Backup still has live resource references."); ReadDirectory(id.ToString("N"), id);
        using (var directory = new LauncherSafeDirectory(Path.Combine(root, id.ToString("N")), false))
            foreach (var file in directory.Files()) directory.DeleteFile(file);
        rootDirectory.DeleteEmptyDirectory(id.ToString("N"));
    }
    public LauncherResourceProof InspectResources()
    {
        using var gate = Acquire();
        if (!Directory.Exists(root)) return new(true, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        using var directory = new LauncherSafeDirectory(root, false);
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase); bool certain = directory.Files().Length == 0;
        foreach (var name in directory.Directories())
        {
            if (!Guid.TryParseExact(name, "N", out var id)) { certain = false; continue; }
            try
            {
                var package = ReadDirectory(name, id); certain &= package.Manifest.ResourcesComplete;
                foreach (var asset in package.Manifest.Assets) paths.Add(asset.OriginalPath);
                var doc = package.Manifest.FormatVersion == 1 ? LauncherRepositoryState.Decode(package.Stored).GetDocument() : null;
                if (doc != null) { var protection = new LauncherResourceProtection(); using var held = protection.Hold(doc); certain &= protection.Inspect().CanConsiderCleanup; }
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException) { certain = false; }
        }
        return new(certain, paths);
    }
}
