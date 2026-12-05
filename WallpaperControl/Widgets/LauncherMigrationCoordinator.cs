using Microsoft.Win32;
using System.Text.Json;
namespace WallpaperControl;

internal interface ILauncherLegacySource
{
    string Identity { get; }
    IDisposable Acquire();
    LauncherStoredValue? Read();
}
internal sealed class LauncherRegistryLegacySource : ILauncherLegacySource
{
    internal const string ValueName = "LauncherWidgetConfiguration";
    private readonly string path;
    internal LauncherRegistryLegacySource(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || path.StartsWith('\\') || path.EndsWith('\\') || path.Contains("\\\\")) throw new ArgumentException("Explicit registry path required.");
        this.path = path;
    }
    public string Identity => "legacy:HKCU\\" + path.ToUpperInvariant();
    public IDisposable Acquire() => LauncherStorageGate.Acquire(Identity);
    public LauncherStoredValue? Read()
    {
        using var key = Registry.CurrentUser.OpenSubKey(path);
        if (key == null || !key.GetValueNames().Contains(ValueName, StringComparer.OrdinalIgnoreCase)) return null;
        var kind = key.GetValueKind(ValueName); var value = key.GetValue(ValueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        if (value is string raw) return new(raw, kind == RegistryValueKind.String, kind.ToString());
        // MultiString is archived as per-string UTF16 base64, avoiding serializer replacement of bad surrogates.
        if (value is string[] multi) return new(JsonSerializer.Serialize(multi.Select(LauncherMigrationEncoding.Base64)), false, kind.ToString());
        return new(JsonSerializer.Serialize(value), false, kind.ToString());
    }
}
internal enum LauncherMigrationOutcome
{
    NoConfiguration, ExistingV2, ExistingV2Blocked, Migrated, SourceArchivedAndBlocked,
    SourceConflict, SourceReadFailed, BackupFailed, InitializationFailed, Indeterminate, InterruptedAfterCommit
}
internal sealed record LauncherMigrationResult(LauncherMigrationOutcome Outcome, LauncherMigrationPlan? Plan = null,
    Guid? BackupId = null, LauncherCommitResult? Commit = null, string? ErrorCode = null);

internal sealed class LauncherMigrationCoordinator(ILauncherLegacySource legacy, ILauncherDocumentStore v2,
    LauncherBackupStore backups, LauncherManagedAssets assets, string localizedTitle, Action<string>? checkpoint = null, LauncherRepository? repository = null)
{
    // Explicit invocation only. No startup hook, no live WidgetSettings/WidgetManager dependency.
    internal LauncherMigrationResult Run(string? expectedSourceHash = null)
    {
        LauncherMigrationPlan? plan = null; Guid? backupId = null; LauncherCommitResult? committed = null;
        try
        {
            using var storeGate = v2.Acquire();
            using var ownedRepository = repository == null ? new LauncherRepository(v2, backups, assets) : null;
            var activeRepository = repository ?? ownedRepository!;
            var state = activeRepository.Load();
            if (state.Status == LauncherLoadStatus.Valid) return new(LauncherMigrationOutcome.ExistingV2);
            if (state.Status != LauncherLoadStatus.Missing) return new(LauncherMigrationOutcome.ExistingV2Blocked, ErrorCode: state.Status.ToString());
            using var sourceGate = legacy.Acquire();
            LauncherStoredValue? source;
            try { source = legacy.Read(); }
            catch (Exception ex) { return new(LauncherMigrationOutcome.SourceReadFailed, ErrorCode: ex.GetType().Name); }
            if (source == null) return new(LauncherMigrationOutcome.NoConfiguration);
            if (expectedSourceHash != null && expectedSourceHash != source.Hash) return new(LauncherMigrationOutcome.SourceConflict, ErrorCode: "SourceHashChanged");
            plan = new LauncherLegacyMigrationReader(assets).Analyze(source, localizedTitle);
            try
            {
                checkpoint?.Invoke("MigrationBeforeBackup");
                backupId = backups.PrepareMigration(source, plan.ToJson(), plan.BackupReferences(), plan.MigrationId);
                var verified = backups.Read(backupId.Value);
                if (verified.Stored != source || verified.MigrationPlanJson != plan.ToJson() || !verified.Manifest.Protected) throw new IOException("Unverified migration archive.");
                checkpoint?.Invoke("MigrationAfterBackup");
            }
            catch (LauncherMigrationArchiveException ex)
            { return new(ex.Code == "ProtectedSourceChanged" ? LauncherMigrationOutcome.SourceConflict : LauncherMigrationOutcome.BackupFailed, plan, backupId, ErrorCode: ex.Code); }
            catch (Exception ex) { return new(LauncherMigrationOutcome.BackupFailed, plan, backupId, ErrorCode: ex.GetType().Name); }
            if (legacy.Read() != source) return new(LauncherMigrationOutcome.SourceConflict, plan, backupId, ErrorCode: "SourceChangedAfterBackup");
            if (!plan.CanInitialize) return new(LauncherMigrationOutcome.SourceArchivedAndBlocked, plan, backupId);
            checkpoint?.Invoke("MigrationBeforeInitialize");
            if (legacy.Read() != source) return new(LauncherMigrationOutcome.SourceConflict, plan, backupId, ErrorCode: "SourceChangedBeforeInitialize");
            var candidate = plan.GetCandidate()!;
            candidate.Migration!.Status = "Completed";
            committed = activeRepository.Initialize(candidate);
            if (!committed.Confirmed) return new(committed.Status == LauncherCommitStatus.Indeterminate ? LauncherMigrationOutcome.Indeterminate : LauncherMigrationOutcome.InitializationFailed, plan, backupId, committed);
            checkpoint?.Invoke("MigrationAfterInitialize");
            if (legacy.Read() != source) return new(LauncherMigrationOutcome.SourceConflict, plan, backupId, committed, "SourceChangedAfterConfirmedInitialization");
            return new(LauncherMigrationOutcome.Migrated, plan, backupId, committed);
        }
        catch (Exception ex)
        {
            return new(committed?.Confirmed == true ? LauncherMigrationOutcome.InterruptedAfterCommit : LauncherMigrationOutcome.InitializationFailed,
                plan, backupId, committed, ex.GetType().Name);
        }
    }
}
