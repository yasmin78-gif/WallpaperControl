namespace WallpaperControl;

// All methods are synchronous so the OS mutex is released on its acquiring thread.
// Regular V2 contexts and explicit recovery use this central writer.
internal sealed partial class LauncherRepository : IDisposable
{
    private readonly object sync = new();
    private readonly ILauncherDocumentStore store;
    private readonly ILauncherBackupStore backups;
    private readonly LauncherManagedAssets assets;
    private readonly LauncherResourceProtection protection;
    private readonly Action<string>? checkpoint;
    private readonly LauncherRecoveryJournal? recovery;
    private LauncherRepositoryState? confirmed;
    private IDisposable? confirmedLease, uncertainLease;
    private LauncherStoredValue? possibleOld, possibleNew;
    private bool blocked, busy, disposed;
    internal Action<LauncherRepositoryState>? Committed { get; set; }
    internal LauncherRepository(ILauncherDocumentStore store, ILauncherBackupStore backups, LauncherManagedAssets assets,
        LauncherResourceProtection? protection = null, Action<string>? checkpoint = null,LauncherRecoveryJournal? recovery = null)
    { this.store = store; this.backups = backups; this.assets = assets; this.protection = protection ?? new(); this.checkpoint = checkpoint;this.recovery=recovery; }
    internal LauncherRepositoryState? Snapshot
    {
        get { lock (sync) return confirmed == null ? null : LauncherRepositoryState.Decode(confirmed.Stored); }
    }
    private void Publish(LauncherRepositoryState state)
    {
        var lease = protection.Hold(state.GetDocument(), state.Status is not (LauncherLoadStatus.Valid or LauncherLoadStatus.Missing));
        confirmedLease?.Dispose(); confirmedLease = lease; confirmed = state;
    }
    internal LauncherRepositoryState Load()
    {
        lock (sync)
        {
            if (disposed || busy) return new(LauncherLoadStatus.StorageError, null, [new("RepositoryBusyOrDisposed", "$")]);
            try
            {
                using var gate = store.Acquire(); var state = LauncherRepositoryState.Decode(store.Read());
                if (blocked) return state with { Status = LauncherLoadStatus.Indeterminate, Issues = [new("UnresolvedCommit", "$")] };
                recovery?.Inspect(state);Publish(state); return state;
            }
            catch (Exception ex) { uncertainLease ??= protection.Hold(null, true); return new(LauncherLoadStatus.StorageError, null, [new(ex.GetType().Name, "$")]); }
        }
    }
    internal LauncherRepositoryState ResolveUncertain()
    {
        lock (sync)
        {
            if (disposed || busy) return new(LauncherLoadStatus.StorageError, null, [new("RepositoryBusyOrDisposed", "$")]);
            if (!blocked) return Load();
            if(recovery!=null)return new(LauncherLoadStatus.Indeterminate,null,[new("RecoveryRequiresExplicitReview","$")]);
            try
            {
                using var gate = store.Acquire(); var actual = store.Read();
                if (!Same(actual, possibleOld) && !Same(actual, possibleNew)) return new(LauncherLoadStatus.Indeterminate, actual, [new("UnresolvedCommit", "$")]);
                var state = LauncherRepositoryState.Decode(actual);
                blocked = false; uncertainLease?.Dispose(); uncertainLease = null; Publish(state); return state;
            }
            catch (Exception ex) { return new(LauncherLoadStatus.Indeterminate, null, [new(ex.GetType().Name, "$")]); }
        }
    }
    internal LauncherCommitResult Initialize(LauncherDocument initial) => Run(null, initial, null, null, null);
    internal LauncherCommitResult Commit(LauncherVersion expected, Func<LauncherDocument, LauncherOperationDecision> change)
        => Run(expected, null, change, null, null);
    internal LauncherCommitResult Restore(Guid backupId, string? expectedStoredHash)
        => Run(null, null, null, backupId, expectedStoredHash);
    private LauncherCommitResult Run(LauncherVersion? expected, LauncherDocument? initial,
        Func<LauncherDocument, LauncherOperationDecision>? change, Guid? restore, string? recoveryHash)
    {
        lock (sync)
        {
            if (disposed || blocked || busy) return new(LauncherCommitStatus.Blocked, ErrorCode: "RepositoryBlockedBusyOrDisposed");
            busy = true;
            LauncherCommitResult? completed = null;
            LauncherRecoveryJournal.Intent? transaction=null;
            try
            {
                using var gate = store.Acquire();
                LauncherRepositoryState current;
                try { current = LauncherRepositoryState.Decode(store.Read()); }
                catch (Exception ex) { return new(LauncherCommitStatus.ReadFailed, ErrorCode: ex.GetType().Name); }
                if (restore == null)
                {
                    if (current.Status is LauncherLoadStatus.Corrupt or LauncherLoadStatus.Unsupported) return new(LauncherCommitStatus.Blocked, current, "ExistingDataNotEditable");
                    if (initial != null)
                    { if (current.Status != LauncherLoadStatus.Missing) return new(LauncherCommitStatus.Conflict, current, "ExpectedMissing"); }
                    else
                    {
                        if (current.Status == LauncherLoadStatus.Missing) return new(LauncherCommitStatus.Missing, current);
                        if (current.Version != expected) return new(LauncherCommitStatus.Conflict, current, "StaleRevisionOrHash");
                    }
                }
                else if (current.Stored?.Hash != recoveryHash) return new(LauncherCommitStatus.Conflict, current, "RestoreSourceChanged");

                if(recovery!=null)try {recovery.RequireWritable(current,store,protection.Inspect());}catch(LauncherRecoveryException error) {return new(LauncherCommitStatus.BackupFailed,current,error.MessageKey);}
                LauncherDocument candidate; Guid? backupId = null;
                try
                {
                    if (restore is Guid id)
                    {
                        var package = backups.Read(id);
                        if (package.Manifest.FormatVersion != 1) throw new InvalidOperationException("Migration archives require explicit legacy recovery, not V2 restore.");
                        candidate = LauncherRepositoryState.Decode(package.Stored).GetDocument() ?? throw new InvalidOperationException("Unsupported restore point.");
                        // Archive even corrupt/unsupported current raw data before any resource preparation.
                        if (current.Stored != null) backupId = backups.Create(current.Stored);
                        var replacements = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var asset in package.Manifest.Assets.Where(a => a.State == LauncherBackupAssetState.Owned))
                            if (!replacements.ContainsKey(asset.OriginalPath)) replacements[asset.OriginalPath] = assets.Import(asset, package.Files[asset.StoredName!]);
                        RewriteResources(candidate, replacements);
                        candidate.Revision = current.GetDocument()?.Revision ?? candidate.Revision;
                    }
                    else candidate = LauncherDocumentJson.DeepCopy(initial ?? current.GetDocument()!);
                }
                catch (Exception ex) { return new(restore != null ? LauncherCommitStatus.RestoreFailed : LauncherCommitStatus.Invalid, current, ex.GetType().Name); }
                long originalRevision = candidate.Revision;
                if (change != null)
                {
                    try { var decision = change(candidate); if (!decision.Success) return new(LauncherCommitStatus.OperationFailed, current, decision.ErrorCode); }
                    catch (Exception ex) { return new(LauncherCommitStatus.OperationFailed, current, ex.GetType().Name); }
                }
                if (candidate.Revision != originalRevision || (initial != null && candidate.Revision != 0))
                    return new(LauncherCommitStatus.Invalid, current, "RevisionIsWriterOwned");
                var validation = LauncherDocumentValidation.Validate(candidate);
                if (validation.Count != 0) return new(LauncherCommitStatus.Invalid, current, string.Join(",", validation.Select(i => i.Code).Distinct()));
                if (LauncherDocumentResources.Collect(candidate).Any(r => r.Kind == LauncherResourceKind.ManagedShortcut && !assets.Owns(r.Path, r.Kind)))
                    return new(LauncherCommitStatus.Invalid, current, "ManagedShortcutOutsideTrustedStorage");
                string content;
                try { content = LauncherDocumentJson.Write(candidate); }
                catch (Exception ex) { return new(LauncherCommitStatus.SerializationFailed, current, ex.GetType().Name); }
                if (current.Status == LauncherLoadStatus.Valid && content == LauncherDocumentJson.Write(current.GetDocument()!))
                    return new(LauncherCommitStatus.Unchanged, current);
                if (initial == null)
                {
                    if (candidate.Revision >= long.MaxValue - 1) return new(LauncherCommitStatus.RevisionOverflow, current);
                    candidate.Revision++;
                }
                string serialized;
                try { serialized = LauncherDocumentJson.Write(candidate); }
                catch (Exception ex) { return new(LauncherCommitStatus.SerializationFailed, current, ex.GetType().Name); }
                // Freeze caller-retained candidates into an independent serialized value before I/O.
                var frozen = LauncherDocumentJson.Read(serialized).Document!;
                using var inFlight = protection.Hold(frozen);
                using var backupResources=(backups as LauncherBackupStore)?.ProtectResources(protection.Inspect);
                try
                {
                    recovery?.RequireWritable(current,store,protection.Inspect());
                    if (current.Stored != null && backupId == null) backupId = backups.Create(current.Stored);
                    checkpoint?.Invoke("BackupComplete");
                }
                catch (Exception ex) { return new(LauncherCommitStatus.BackupFailed, current, ex.GetType().Name); }
                var requested = new LauncherStoredValue(serialized);
                if(recovery!=null)
                {
                    try {transaction=recovery.Begin(current,requested,backupId??throw new IOException("Missing backup evidence"),restore!=null);checkpoint?.Invoke("RecoveryPrepared");}
                    catch {blocked=true;uncertainLease??=protection.Hold(null,true);return new(LauncherCommitStatus.Indeterminate,ErrorCode:"LauncherRecoveryStorage",BackupId:backupId);}
                }
                try
                {
                    checkpoint?.Invoke("BeforeWrite");
                    // A Mutex is recursive on one thread. A callback may have used a different repository.
                    // Check the source again after all candidate/backup callbacks before the write.
                    var latest = store.Read();
                    if (!Same(latest, current.Stored)&&transaction!=null) {blocked=true;uncertainLease??=protection.Hold(null,true);return new(LauncherCommitStatus.Indeterminate,ErrorCode:"LauncherRecoveryForeign",BackupId:backupId);}
                    if (!Same(latest, current.Stored)) return new(LauncherCommitStatus.Conflict, LauncherRepositoryState.Decode(latest), "SourceChangedDuringPreparation", backupId);
                }
                catch (Exception ex) { return new(LauncherCommitStatus.ReadFailed, current, ex.GetType().Name, backupId); }
                try { store.Write(serialized); checkpoint?.Invoke("AfterWrite"); }
                catch (Exception) { /* A thrown write is not evidence that the old value is still active. */ }
                LauncherStoredValue? observed = null; bool readSucceeded = false;
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    try
                    {
                        checkpoint?.Invoke("BeforeReadback"); observed = store.Read(); readSucceeded = true;
                        if (Same(observed, requested))
                        {
                            var verified = LauncherRepositoryState.Decode(observed);
                            if (verified.Status != LauncherLoadStatus.Valid || verified.Version!.Revision != frozen.Revision) break;
                            if(transaction!=null) {recovery!.Complete(transaction,true,observed!);checkpoint?.Invoke("RecoveryNewConfirmed");}
                            Publish(verified);
                            bool notificationFailed = false;
                            try { checkpoint?.Invoke("CommitConfirmed"); Committed?.Invoke(LauncherRepositoryState.Decode(observed)); }
                            catch (Exception) { notificationFailed = true; }
                            return completed = new(LauncherCommitStatus.Committed, verified, BackupId: backupId, NotificationFailed: notificationFailed);
                        }
                    }
                    catch (Exception) { }
                }
                if (readSucceeded && Same(observed, current.Stored))
                {
                    if(transaction!=null)try {recovery!.Complete(transaction,false,observed!);checkpoint?.Invoke("RecoveryOldConfirmed");}
                    catch {blocked=true;uncertainLease??=protection.Hold(null,true);return new(LauncherCommitStatus.Indeterminate,ErrorCode:"LauncherRecoveryUnresolved",BackupId:backupId);}
                    return new(LauncherCommitStatus.WriteFailed, current, "OldValueConfirmed", backupId);
                }
                possibleOld = current.Stored; possibleNew = requested; blocked = true;
                uncertainLease ??= protection.Hold(null, true);
                return new(LauncherCommitStatus.Indeterminate, ErrorCode: "WriteOutcomeUnknown", BackupId: backupId);
            }
            catch (Exception ex) {if(transaction!=null&&completed==null) {blocked=true;uncertainLease??=protection.Hold(null,true);return new(LauncherCommitStatus.Indeterminate,ErrorCode:"LauncherRecoveryUnresolved");} return completed != null ? completed with { NotificationFailed = true } : new(LauncherCommitStatus.OperationFailed, ErrorCode: ex.GetType().Name); }
            finally { busy = false; }
        }
    }
    private static bool Same(LauncherStoredValue? left, LauncherStoredValue? right)
        => left == null ? right == null : right != null && left.Hash == right.Hash && left.Raw == right.Raw && left.NativeKind == right.NativeKind && left.IsJsonString == right.IsJsonString;
    internal static void RewriteResources(LauncherDocument document, Dictionary<string, string> replacements)
    {
        string? Replace(string? path) => path != null && replacements.TryGetValue(path, out var updated) ? updated : path;
        void Target(LauncherLaunchTarget target)
        {
            if (target.ManagedShortcut) target.Target = Replace(target.Target)!;
            target.CustomIcon = Replace(target.CustomIcon); target.Favicon = Replace(target.Favicon);
        }
        var stack = new Stack<LauncherContainer>(); foreach (var widget in document.Widgets) {stack.Push(widget.Root);if(widget.Conversion!=null)widget.Conversion.FolderIcon=Replace(widget.Conversion.FolderIcon);}
        while (stack.TryPop(out var container)) foreach (var item in container.Items)
        {
            item.CustomIcon = Replace(item.CustomIcon);
            switch (item)
            {
                case SingleLauncherItem single: Target(single.LaunchTarget); break;
                case FolderLauncherItem folder: if(folder.Conversion!=null)folder.Conversion.FolderIcon=Replace(folder.Conversion.FolderIcon);stack.Push(folder.Content); break;
                case MultiLauncherItem multi: foreach (var job in multi.Jobs) Target(job.LaunchTarget); break;
            }
        }
    }
    internal LauncherResourceProof InspectResources()
    {
        lock (sync)
        {
            var held = protection.Inspect();
            try
            {
                using var gate = store.Acquire(); var active = store.Read(); var archived = backups.InspectResources();
                return new(!disposed && !busy && !blocked && confirmed?.Status == LauncherLoadStatus.Valid && Same(active, confirmed.Stored)
                    && held.CanConsiderCleanup && archived.CanConsiderCleanup && recovery?.HoldsRecoveryResources!=true,
                    held.RetainedPaths.Concat(archived.RetainedPaths).ToHashSet(StringComparer.OrdinalIgnoreCase));
            }
            catch (Exception) { return new(false, held.RetainedPaths); }
        }
    }
    public void Dispose()
    {
        lock (sync) { disposed = true; confirmedLease?.Dispose(); uncertainLease?.Dispose(); }
    }
}
