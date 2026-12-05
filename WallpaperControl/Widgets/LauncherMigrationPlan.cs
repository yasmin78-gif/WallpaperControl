using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace WallpaperControl;

internal sealed record LauncherMigrationRepair(string Path, string Code, string OriginalUtf16Base64, string Action);
internal sealed record LauncherMigrationRecord(int Index, string RawUtf16Base64, string? OriginalId, Guid AssignedId,
    string Disposition, List<string> Reasons);
internal sealed record LauncherMigrationResource(string Path, LauncherResourceKind Kind, string OriginalPath, string Ownership);
internal sealed class LauncherMigrationPlan
{
    public int PlanVersion { get; set; } = 1;
    public Guid MigrationId { get; set; }
    public string SourceHash { get; set; } = "";
    public string ContextHash { get; set; } = "";
    public string SourceStructure { get; set; } = "Unknown";
    public string SourceNativeKind { get; set; } = "";
    public string NativePayloadEncoding { get; set; } = "LogicalUtf16Text";
    public int? EntryCount { get; set; }
    public int ImportedCount { get; set; }
    public int RepairedCount { get; set; }
    public int ArchivedCount { get; set; }
    public string CandidateValidationStatus { get; set; } = "NotConstructed";
    public bool CanInitialize { get; set; }
    public string? CandidateJson { get; set; }
    public List<string> Blockers { get; set; } = [];
    public List<LauncherMigrationRepair> Repairs { get; set; } = [];
    public List<LauncherMigrationRecord> Records { get; set; } = [];
    public List<LauncherMigrationResource> Resources { get; set; } = [];
    public List<string> Uncertainties { get; set; } = [];
    public List<string> RequiredSafeguards { get; set; } = ["ProtectedExactUtf16AndNativeKind", "VerifiedOwnedAssetCopies", "VerifiedPlanAndRecordArchive", "SourceHashRecheckBeforeInitialize", "NoLegacyWriteOrCleanup"];
    public List<LauncherValidationIssue> Validation { get; set; } = [];
    internal string ToJson() => JsonSerializer.Serialize(this);
    internal LauncherDocument? GetCandidate() => CandidateJson == null ? null : LauncherDocumentJson.Read(CandidateJson).Document;
    internal IReadOnlyList<LauncherResourceReference> BackupReferences() => Resources.Select(r => new LauncherResourceReference(MigrationId, r.Kind, r.OriginalPath)).ToArray();
}
internal static class LauncherMigrationIdentity
{
    internal static Guid Create(string sourceHash, string role, HashSet<Guid> reserved)
    {
        for (int attempt = 0; ; attempt++)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes("WallpaperControl.LegacyMigration.v1\n" + sourceHash + "\n" + role + "\n" + attempt.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            var id = new Guid(hash.AsSpan(0, 16));
            if (id != Guid.Empty && reserved.Add(id)) return id;
        }
    }
}
