extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

internal static class LauncherPersistenceTests
{
    private static App.LauncherDocument Document(string name = "old") => new()
    {
        Widgets = [new() { Id = Guid.NewGuid(), Name = name, Root = new() { Items = [new App.SingleLauncherItem
        { Id = Guid.NewGuid(), Name = "test", LaunchTarget = new() { Kind = App.LauncherLaunchTargetKind.Program, Target = @"C:\synthetic-missing.exe" } }] } }]
    };
    private sealed class MemoryStore : App.ILauncherDocumentStore
    {
        public string Identity { get; } = "memory-" + Guid.NewGuid();
        internal App.LauncherStoredValue? Value;
        internal int Writes, Reads, ReadFailures;
        internal Action<MemoryStore, string>? Writing;
        public IDisposable Acquire() => App.LauncherStorageGate.Acquire(Identity);
        public App.LauncherStoredValue? Read()
        {
            Reads++; if (ReadFailures-- > 0) throw new IOException("synthetic read failure"); return Value;
        }
        public void Write(string json)
        {
            Writes++;
            if (Writing != null) Writing(this, json); else Value = new(json);
        }
    }
    private sealed class FaultBackups(App.ILauncherBackupStore inner) : App.ILauncherBackupStore
    {
        internal bool Fail;
        public Guid Create(App.LauncherStoredValue value, bool protect = false, IReadOnlyList<App.LauncherResourceReference>? knownResources = null) => Fail ? throw new IOException("synthetic backup error") : inner.Create(value, protect, knownResources);
        public App.LauncherBackupPackage Read(Guid id) => inner.Read(id);
        public App.LauncherResourceProof InspectResources() => inner.InspectResources();
    }
    private sealed class Context : IDisposable
    {
        internal string Root { get; } = Path.Combine(Path.GetTempPath(), "WallpaperControl.LauncherPersistence-" + Guid.NewGuid().ToString("N"));
        internal string Icons => Path.Combine(Root, "icons");
        internal string Shortcuts => Path.Combine(Root, "shortcuts");
        internal string BackupPath => Path.Combine(Root, "backups");
        internal MemoryStore Store { get; } = new();
        internal App.LauncherManagedAssets Assets { get; }
        internal App.LauncherBackupStore Backups { get; }
        internal Context()
        {
            Directory.CreateDirectory(Root); Assets = new(Shortcuts, Icons); Backups = new(BackupPath, Assets);
        }
        internal App.LauncherRepository Repository(App.ILauncherDocumentStore? store = null, App.ILauncherBackupStore? backups = null,
            App.LauncherResourceProtection? protection = null, Action<string>? checkpoint = null)
            => new(store ?? Store, backups ?? Backups, Assets, protection, checkpoint);
        internal string Icon(byte[]? bytes = null)
        {
            Directory.CreateDirectory(Icons); var path = Path.Combine(Icons, Guid.NewGuid().ToString("N") + ".png"); File.WriteAllBytes(path, bytes ?? [1, 2, 3, 4]); return path;
        }
        public void Dispose() => Directory.Delete(Root, true);
    }
    private static App.LauncherOperationDecision Rename(App.LauncherDocument doc)
    { doc.Widgets[0].Name = "new"; return App.LauncherOperationDecision.Applied; }
    internal static void Run(Action<bool, string> check)
    {
        Basics(check); Faults(check); Backups(check); Security(check); RegistryAndProcesses(check);
    }
    private static void Basics(Action<bool, string> check)
    {
        using var c = new Context(); using var repo = c.Repository();
        check(new App.LauncherStoredValue("\ud800").Hash != new App.LauncherStoredValue("\ufffd").Hash, "Raw state hashes distinguish even malformed UTF16 originals");
        var missing = repo.Load();
        check(missing.Status == App.LauncherLoadStatus.Missing && c.Store.Writes == 0 && missing.GetDocument() == null, "Missing is explicit, reads never initialize defaults");
        check(repo.Commit(new(0, "none"), Rename).Status == App.LauncherCommitStatus.Missing, "Ordinary edit cannot initialize missing data");
        var initial = Document(); var initialized = repo.Initialize(initial);
        check(initialized.Status == App.LauncherCommitStatus.Committed && initialized.State!.Version!.Revision == 0 && c.Store.Writes == 1, "Explicit initialization writes one validated V2 document and verifies it");
        initial.Widgets.Clear(); var handedOut = initialized.State!.GetDocument()!; handedOut.Widgets.Clear();
        check(repo.Snapshot!.GetDocument()!.Widgets.Count == 1 && repo.Load().GetDocument()!.Widgets.Count == 1, "Input and returned DTO mutation cannot affect confirmed or persisted snapshots");
        var token = repo.Load().Version!; int writes = c.Store.Writes;
        check(repo.Commit(token, _ => App.LauncherOperationDecision.Applied).Status == App.LauncherCommitStatus.Unchanged && c.Store.Writes == writes && !Directory.Exists(c.BackupPath), "Unchanged candidate does not write, increment or back up");
        check(repo.Commit(token, _ => App.LauncherOperationDecision.Reject("MissingItem")).ErrorCode == "MissingItem" && c.Store.Writes == writes, "Operation rejection is structured and leaves state intact");
        App.LauncherDocument? retained = null;
        var changed = repo.Commit(token, d => { retained = d; return Rename(d); });
        retained!.Widgets[0].Name = "late mutation";
        check(changed.Status == App.LauncherCommitStatus.Committed && changed.State!.Version!.Revision == 1 && repo.Snapshot!.GetDocument()!.Widgets[0].Name == "new", "Commit increments once and freezes caller-retained candidate before publication");
        check(repo.Commit(token, Rename).Status == App.LauncherCommitStatus.Conflict, "Stale snapshot rejected");
        check(repo.Commit(new(1, "different hash"), Rename).Status == App.LauncherCommitStatus.Conflict, "Expected raw hash prevents same-revision ABA overwrite");
        var point = c.Backups.Read(changed.BackupId!.Value);
        check(point.Stored.Raw == initialized.State.Stored!.Raw && point.Manifest.Revision == 0, "Backup preserves exact previous raw document and revision");
        var candidate = repo.Load(); var widget = candidate.GetDocument()!.Widgets[0];
        check(repo.Commit(candidate.Version!, d => { App.LauncherOperations.Widget(d, widget.Id)!.Name = "by ID"; return App.LauncherOperationDecision.Applied; }).Confirmed, "Operations address exclusive candidates by stable ID");
        check(repo.Commit(repo.Load().Version!, d => { var found = App.LauncherOperations.Item(d, widget.Id, widget.Root.Items[0].Id); return found != null ? App.LauncherOperationDecision.Applied : App.LauncherOperationDecision.Reject("NotFound"); }).Status == App.LauncherCommitStatus.Unchanged, "Item addressing and no-op detection compose");
        using var peer = c.Repository(); var expected = repo.Load().Version!;
        using var start = new ManualResetEventSlim();
        var a = Task.Run(() => { start.Wait(); return repo.Commit(expected, d => { d.Widgets[0].Name = "A"; return App.LauncherOperationDecision.Applied; }); });
        var b = Task.Run(() => { start.Wait(); return peer.Commit(expected, d => { d.Widgets[0].Name = "B"; return App.LauncherOperationDecision.Applied; }); });
        start.Set(); Task.WaitAll(a, b);
        check(new[] { a.Result.Status, b.Result.Status }.Count(s => s == App.LauncherCommitStatus.Committed) == 1 && new[] { a.Result.Status, b.Result.Status }.Count(s => s == App.LauncherCommitStatus.Conflict) == 1, "Concurrent repository instances serialize writes; one stale writer conflicts");
        check(repo.Load().Version!.Revision == expected.Revision + 1, "Concurrency never loses an update or increments twice");
        foreach (var raw in new[] { "{", "{\"SchemaVersion\":99,\"Future\":[1,2]}" })
        {
            using var broken = new Context(); broken.Store.Value = new(raw); using var r = broken.Repository(); var read = r.Load();
            check(read.Status == (raw == "{" ? App.LauncherLoadStatus.Corrupt : App.LauncherLoadStatus.Unsupported) && read.Stored!.Raw == raw, "Corrupt/unsupported original raw data retained distinctly");
            check(r.Initialize(Document()).Status == App.LauncherCommitStatus.Blocked && r.Commit(new(0, "x"), Rename).Status == App.LauncherCommitStatus.Blocked && broken.Store.Writes == 0, "Normal writes cannot replace corrupt/unknown data");
            check(!r.InspectResources().CanConsiderCleanup, "Unknown resources block cleanup proof");
        }
        using var max = new Context(); max.Store.Value = new(App.LauncherDocumentJson.Write(new() { Revision = long.MaxValue - 1, Widgets = Document().Widgets })); using var maxRepo = max.Repository();
        check(maxRepo.Commit(maxRepo.Load().Version!, Rename).Status == App.LauncherCommitStatus.RevisionOverflow && max.Store.Writes == 0, "Revision overflow is rejected before persistent mutation");
    }
    private static void Faults(Action<bool, string> check)
    {
        using var c = new Context(); var failing = new FaultBackups(c.Backups); using var repo = c.Repository(backups: failing);
        repo.Initialize(Document()); var token = repo.Load().Version!; var old = c.Store.Value;
        check(repo.Commit(token, d => { d.Widgets[0].Id = Guid.Empty; return App.LauncherOperationDecision.Applied; }).Status == App.LauncherCommitStatus.Invalid && c.Store.Value == old, "Validation failure leaves confirmed state intact");
        check(repo.Commit(token, d => { d.Revision++; return App.LauncherOperationDecision.Applied; }).Status == App.LauncherCommitStatus.Invalid, "Caller cannot set document revision");
        check(repo.Commit(token, _ => throw new InvalidOperationException()).Status == App.LauncherCommitStatus.OperationFailed && c.Store.Value == old, "Thrown candidate mutation is isolated");
        check(repo.Commit(token, d => { d.AdditionalData = new() { ["Widgets"] = JsonSerializer.SerializeToElement("collision") }; return App.LauncherOperationDecision.Applied; }).Status == App.LauncherCommitStatus.SerializationFailed && c.Store.Value == old, "Serialization failure is explicit and pre-commit");
        check(repo.Commit(token, d =>
        {
            ((App.SingleLauncherItem)d.Widgets[0].Root.Items[0]).LaunchTarget = new() { Kind = App.LauncherLaunchTargetKind.ShellShortcut, Target = @"C:\external.lnk", ManagedShortcut = true };
            return App.LauncherOperationDecision.Applied;
        }).Status == App.LauncherCommitStatus.Invalid && c.Store.Value == old, "Candidate cannot claim shortcut ownership outside its trusted store");
        failing.Fail = true;
        check(repo.Commit(token, Rename).Status == App.LauncherCommitStatus.BackupFailed && c.Store.Value == old, "Required backup failure prevents write"); failing.Fail = false;
        c.Store.Writing = (_, _) => throw new IOException();
        check(repo.Commit(token, Rename).Status == App.LauncherCommitStatus.WriteFailed && c.Store.Value == old && repo.Snapshot!.Stored == old, "Thrown write plus old readback confirms unchanged state");
        c.Store.Writing = (store, json) => { store.Value = new(json); throw new IOException(); };
        check(repo.Commit(token, Rename).Status == App.LauncherCommitStatus.Committed && repo.Load().Version!.Revision == 1, "Thrown write after persistence resolves as successful new revision");
        repo.Committed = s => { s.GetDocument()!.Widgets.Clear(); throw new IOException(); };
        var success = repo.Commit(repo.Load().Version!, d => { d.Widgets[0].Name = "after"; return App.LauncherOperationDecision.Applied; });
        check(success.Status == App.LauncherCommitStatus.Committed && success.NotificationFailed && repo.Snapshot!.GetDocument()!.Widgets.Count == 1, "Failure after confirmed commit never rolls back and callback has no mutable aliases");
        c.Store.Writing = (store, json) => { store.Value = new(json); store.ReadFailures = 1; };
        var transient = repo.Commit(repo.Load().Version!, d => { d.Widgets[0].Name = "transient"; return App.LauncherOperationDecision.Applied; });
        check(transient.Status == App.LauncherCommitStatus.Committed, "Transient readback failure resolves through a second read");
        c.Store.Writing = (store, json) => { store.Value = new(json); store.ReadFailures = 2; };
        var lastConfirmed = repo.Load().Stored;
        var uncertain = repo.Commit(repo.Load().Version!, d => { d.Widgets[0].Name = "uncertain"; return App.LauncherOperationDecision.Applied; });
        check(uncertain.Status == App.LauncherCommitStatus.Indeterminate && repo.Snapshot!.Stored == lastConfirmed, "Unresolved readback leaves old runtime snapshot and latches indeterminate");
        check(repo.Commit(new(0, "x"), Rename).Status == App.LauncherCommitStatus.Blocked && !repo.InspectResources().CanConsiderCleanup, "Indeterminate outcome blocks future writes and cleanup");
        check(repo.ResolveUncertain().Status == App.LauncherLoadStatus.Valid && repo.Snapshot!.GetDocument()!.Widgets[0].Name == "uncertain", "Explicit resolution publishes only a recognized old/new hash");
        c.Store.Writing = (store, _) => store.Value = new("unexpected third value");
        var mismatch = repo.Commit(repo.Load().Version!, d => { d.Widgets[0].Name = "mismatch"; return App.LauncherOperationDecision.Applied; });
        check(mismatch.Status == App.LauncherCommitStatus.Indeterminate && repo.ResolveUncertain().Status == App.LauncherLoadStatus.Indeterminate, "Unexpected readback cannot be treated as old or new");
        using var unread = new Context(); unread.Store.ReadFailures = 1; using var unreadRepo = unread.Repository();
        check(unreadRepo.Load().Status == App.LauncherLoadStatus.StorageError && unread.Store.Writes == 0, "Storage read error is not missing or empty data");
        using var reentrant = new Context(); using var rr = reentrant.Repository(); rr.Initialize(Document());
        var result = rr.Commit(rr.Load().Version!, d => { check(rr.Commit(rr.Snapshot!.Version!, Rename).Status == App.LauncherCommitStatus.Blocked, "Reentrant commits cannot interleave candidate preparation"); return Rename(d); });
        check(result.Status == App.LauncherCommitStatus.Committed, "Outer commit survives rejected reentrancy");
        using var rp = reentrant.Repository(); var expected = rr.Load().Version!;
        var crossReentrant = rr.Commit(expected, d =>
        {
            var inner = rp.Commit(expected, innerDoc => { innerDoc.Widgets[0].Name = "inner"; return App.LauncherOperationDecision.Applied; });
            check(inner.Status == App.LauncherCommitStatus.Committed, "Separate repository can reenter a thread-recursive OS mutex");
            d.Widgets[0].Name = "outer"; return App.LauncherOperationDecision.Applied;
        });
        check(crossReentrant.Status == App.LauncherCommitStatus.Conflict && rr.Load().GetDocument()!.Widgets[0].Name == "inner", "Final source recheck prevents nested-repository lost update");
    }
    private static void Backups(Action<bool, string> check)
    {
        using var c = new Context(); var icon = c.Icon();
        Directory.CreateDirectory(c.Shortcuts); var link = Path.Combine(c.Shortcuts, Guid.NewGuid().ToString("N") + ".lnk"); File.WriteAllBytes(link, [4, 5, 6]);
        var doc = Document(); var single = (App.SingleLauncherItem)doc.Widgets[0].Root.Items[0];
        single.CustomIcon = icon; single.LaunchTarget = new() { Kind = App.LauncherLaunchTargetKind.ShellShortcut, Target = link, ManagedShortcut = true, Favicon = icon };
        doc.Widgets[0].Root.Items.Add(new App.FolderLauncherItem { Id = Guid.NewGuid(), Name = "folder", CustomIcon = icon });
        using var protection = new ProtectionScope(new App.LauncherResourceProtection());
        using var repo = c.Repository(protection: protection.Value); var first = repo.Initialize(doc);
        var committed = repo.Commit(repo.Load().Version!, Rename); var id = committed.BackupId!.Value;
        var backup = c.Backups.Read(id);
        var trailingRoots = new App.LauncherManagedAssets(c.Shortcuts + Path.DirectorySeparatorChar, c.Icons + Path.DirectorySeparatorChar);
        check(trailingRoots.Owns(icon, App.LauncherResourceKind.CustomIcon), "Trusted resource roots normalize trailing separators");
        check(backup.Manifest.Assets.Count == 3 && backup.Files.Count == 3 && backup.Manifest.ResourcesComplete, "Backup copies independent owned shortcut/icon bytes and includes complete manifest");
        File.Delete(icon); File.Delete(link);
        check(c.Backups.Read(id).Files.Values.Sum(b => b.Length) == 11, "Backup remains valid after source asset deletion");
        var restore = repo.Restore(id, repo.Load().Stored!.Hash);
        check(restore.Status == App.LauncherCommitStatus.Committed && restore.State!.Version!.Revision == 2, "Restore commits through central writer at a new revision");
        var restored = restore.State!.GetDocument()!; var restoredSingle = (App.SingleLauncherItem)restored.Widgets[0].Root.Items[0];
        check(restoredSingle.CustomIcon != icon && File.ReadAllBytes(restoredSingle.CustomIcon!).SequenceEqual(new byte[] { 1, 2, 3, 4 }) && File.ReadAllBytes(restoredSingle.LaunchTarget.Target).SequenceEqual(new byte[] { 4, 5, 6 }), "Restore imports assets under fresh GUIDs, preserving exact bytes");
        check(restoredSingle.CustomIcon == ((App.FolderLauncherItem)restored.Widgets[0].Root.Items[1]).CustomIcon && restoredSingle.LaunchTarget.Favicon == restoredSingle.CustomIcon, "Shared resource references are rewritten to the same restored file");
        check(repo.Restore(id, "stale raw hash").Status == App.LauncherCommitStatus.Conflict, "Restore rejects changed active raw state");
        using (var draft = protection.Value.Hold(DocumentWithIcon("draft.png")))
            check(repo.InspectResources().RetainedPaths.Contains("draft.png"), "Active draft lease retains its resources");
        check(!protection.Value.Inspect().RetainedPaths.Contains("draft.png"), "Closing a draft releases only its own proof lease");
        var proof = repo.InspectResources();
        check(proof.CanConsiderCleanup && proof.RetainedPaths.Contains(icon) && proof.RetainedPaths.Contains(restoredSingle.CustomIcon!), "Current document and valid backup references remain retained together");
        var unknown = Document(); unknown.AdditionalData = new() { ["Future"] = JsonSerializer.SerializeToElement(new { Asset = "unknown" }) };
        using (var hold = protection.Value.Hold(unknown)) check(!repo.InspectResources().CanConsiderCleanup, "Unknown extension semantics conservatively block resource clearance");

        string file = Path.Combine(c.Root, "not-a-directory"); File.WriteAllText(file, "block import");
        var badImporter = new App.LauncherManagedAssets(file, file);
        using var importRepo = new App.LauncherRepository(c.Store, c.Backups, badImporter);
        var before = c.Store.Value;
        check(importRepo.Restore(id, before!.Hash).Status == App.LauncherCommitStatus.RestoreFailed && c.Store.Value == before, "Resource import preparation failure leaves active document unchanged");
        // Explicit recovery archives corrupt current raw data; ordinary commits still cannot replace it.
        c.Store.Value = new("{corrupt current");
        var recovered = repo.Restore(id, c.Store.Value.Hash);
        check(recovered.Status == App.LauncherCommitStatus.Committed && c.Backups.Read(recovered.BackupId!.Value).Stored.Raw == "{corrupt current", "Explicit restore first archives exact corrupt current data");
        check(!repo.InspectResources().CanConsiderCleanup, "Archive of unknown resource semantics keeps cleanup blocked");

        using var retention = new Context(); var catalog = new App.LauncherBackupStore(retention.BackupPath, retention.Assets, new(2, 1024 * 1024));
        var legacyIcon = retention.Icon();
        var protectedId = catalog.Create(new("{\"Entries\":[],\"UnknownLegacyField\":true}"), true,
            [new(Guid.NewGuid(), App.LauncherResourceKind.CustomIcon, legacyIcon)]);
        var baseline = catalog.Read(protectedId);
        check(baseline.Files.Count == 1 && baseline.Manifest.Protected && !baseline.Manifest.ResourcesComplete && baseline.Stored.Raw.Contains("UnknownLegacyField"), "Future legacy baseline can archive raw data and explicitly planned owned assets without claiming completeness");
        for (int i = 0; i < 5; i++) catalog.Create(new(App.LauncherDocumentJson.Write(Document(i.ToString()))));
        check(Directory.GetDirectories(retention.BackupPath).Length == 2 && catalog.Read(protectedId).Manifest.Protected, "Retention bounds revisions and preserves protected first backup");
        bool secondProtected = false; try { catalog.Create(new(App.LauncherDocumentJson.Write(Document())), true); } catch (IOException) { secondProtected = true; }
        check(secondProtected, "Second protected baseline is refused instead of unbounded permanent growth");
        using var repeated = new Context();
        var failedStages = new App.LauncherBackupStore(repeated.BackupPath, repeated.Assets, new(2, 1024 * 1024), checkpoint: _ => throw new IOException());
        for (int i = 0; i < 6; i++) try { failedStages.Create(new(App.LauncherDocumentJson.Write(Document()))); } catch (IOException) { }
        check(Directory.GetDirectories(repeated.BackupPath).Length <= 3, "Interrupted attempts cannot accumulate unbounded empty staging directories");

        using var quota = new Context(); var big = quota.Icon(new byte[4096]);
        var small = new App.LauncherBackupStore(quota.BackupPath, quota.Assets, new(2, 2048));
        bool noSpace = false; try { small.Create(new(App.LauncherDocumentJson.Write(DocumentWithIcon(big)))); } catch (IOException) { noSpace = true; }
        check(noSpace && Directory.GetDirectories(quota.BackupPath).Length == 0, "Quota failure is controlled before package preparation");
        var unfinished = new App.LauncherBackupStore(quota.BackupPath, quota.Assets, checkpoint: stage => { if (stage == "BackupFilesPrepared") throw new IOException(); });
        bool interrupted = false; try { unfinished.Create(new(App.LauncherDocumentJson.Write(Document()))); } catch (IOException) { interrupted = true; }
        check(interrupted && Directory.GetDirectories(quota.BackupPath).All(p => Path.GetFileName(p).StartsWith(".pending-")) && !unfinished.InspectResources().CanConsiderCleanup, "Interrupted backup is unpublished and conservatively retained");
        using var lastPoint = new Context();
        var bounded = new App.LauncherBackupStore(lastPoint.BackupPath, lastPoint.Assets, new(2, 64 * 1024));
        bounded.Create(new(App.LauncherDocumentJson.Write(Document())));
        var largeOwned = lastPoint.Icon(new byte[48 * 1024]);
        var lastId = bounded.Create(new(App.LauncherDocumentJson.Write(DocumentWithIcon(largeOwned))));
        bool retainedLast = false;
        try { bounded.Create(new(App.LauncherDocumentJson.Write(DocumentWithIcon(largeOwned)))); } catch (IOException) { retainedLast = true; }
        check(retainedLast && bounded.Read(lastId).Manifest.Id == lastId, "Byte quota refusal never removes the last valid restore point");
        var rootAsFile = Path.Combine(quota.Root, "denied"); File.WriteAllText(rootAsFile, "x");
        using var denied = quota.Repository(backups: new App.LauncherBackupStore(rootAsFile, quota.Assets)); denied.Initialize(Document());
        check(denied.Commit(denied.Load().Version!, Rename).Status == App.LauncherCommitStatus.BackupFailed, "Filesystem access failure prevents persistent update");
    }
    private static App.LauncherDocument DocumentWithIcon(string icon)
    { var doc = Document(); doc.Widgets[0].Root.Items[0].CustomIcon = icon; return doc; }
    private sealed class ProtectionScope(App.LauncherResourceProtection value) : IDisposable
    { internal App.LauncherResourceProtection Value => value; public void Dispose() { } }
    private static void RewriteManifest(string directory, Action<JsonNode> mutation)
    {
        string path = Path.Combine(directory, "manifest.json"); var node = JsonNode.Parse(File.ReadAllText(path))!; mutation(node);
        var bytes = Encoding.UTF8.GetBytes(node.ToJsonString()); File.WriteAllBytes(path, bytes); File.WriteAllText(Path.Combine(directory, "manifest.sha256"), App.LauncherBackupStore.Hash(bytes), new UTF8Encoding(false));
    }
    private static void Security(Action<bool, string> check)
    {
        using var c = new Context(); string icon = c.Icon();
        var id = c.Backups.Create(new(App.LauncherDocumentJson.Write(DocumentWithIcon(icon)))); var dir = Path.Combine(c.BackupPath, id.ToString("N"));
        var manifestBytes = File.ReadAllBytes(Path.Combine(dir, "manifest.json"));
        File.WriteAllText(Path.Combine(dir, "manifest.json"), "{}");
        bool hash = false; try { c.Backups.Read(id); } catch (IOException) { hash = true; }
        check(hash && !c.Backups.InspectResources().CanConsiderCleanup, "Corrupt manifest hash invalidates backup and blocks cleanup");
        using (var repo = c.Repository())
        {
            repo.Initialize(Document()); var before = c.Store.Value;
            check(repo.Restore(id, before!.Hash).Status == App.LauncherCommitStatus.RestoreFailed && c.Store.Value == before, "Invalid backup cannot partially restore active state");
        }
        File.WriteAllBytes(Path.Combine(dir, "manifest.json"), manifestBytes);
        var package = c.Backups.Read(id); string assetName = package.Manifest.Assets[0].StoredName!;
        File.WriteAllBytes(Path.Combine(dir, assetName), [0]);
        bool assetHash = false; try { c.Backups.Read(id); } catch (IOException) { assetHash = true; }
        check(assetHash, "Invalid asset hash or length rejects restore point");
        File.WriteAllBytes(Path.Combine(dir, assetName), package.Files[assetName]);
        RewriteManifest(dir, n => n["Assets"]![0]!["StoredName"] = "../outside.png");
        bool traversal = false; try { c.Backups.Read(id); } catch (IOException) { traversal = true; }
        check(traversal, "Even checksum-consistent manifest path traversal is rejected");
        File.WriteAllBytes(Path.Combine(dir, "manifest.json"), manifestBytes);
        File.WriteAllText(Path.Combine(dir, "manifest.sha256"), App.LauncherBackupStore.Hash(manifestBytes), new UTF8Encoding(false));
        File.AppendAllText(Path.Combine(dir, "document.json"), " ");
        bool rawHash = false; try { c.Backups.Read(id); } catch (IOException) { rawHash = true; }
        check(rawHash, "Exact raw JSON hash detects even whitespace corruption");
        string external = Path.Combine(c.Root, "external-document.png"); File.WriteAllBytes(external, [9, 8, 7]);
        var externalId = c.Backups.Create(new(App.LauncherDocumentJson.Write(DocumentWithIcon(external))));
        check(c.Backups.Read(externalId).Files.Count == 0 && c.Backups.Read(externalId).Manifest.Assets[0].State == App.LauncherBackupAssetState.External, "External documents/programs are not copied as owned icons");
        var malicious = Document(); ((App.SingleLauncherItem)malicious.Widgets[0].Root.Items[0]).LaunchTarget = new() { Kind = App.LauncherLaunchTargetKind.ShellShortcut, Target = external, ManagedShortcut = true };
        bool outside = false; try { c.Backups.Create(new(App.LauncherDocumentJson.Write(malicious))); } catch (IOException) { outside = true; }
        check(outside, "Managed shortcut flag cannot authorize arbitrary file access");
        var futureId = c.Backups.Create(new("{\"SchemaVersion\":99,\"Revision\":17,\"Future\":[1,2]}"));
        check(c.Backups.Read(futureId).Manifest.SchemaVersion == 99 && c.Backups.Read(futureId).Manifest.Revision == 17 && !c.Backups.Read(futureId).Manifest.ResourcesComplete, "Unsupported backup retains source version, revision and uncertainty");
        using (var closed = c.Repository()) { closed.Load(); closed.Dispose(); check(!closed.InspectResources().CanConsiderCleanup, "Disposed repository cannot authorize resource clearance"); }

        var junction = Path.Combine(c.Root, "junction");
        var actual = Path.Combine(c.Root, "actual"); Directory.CreateDirectory(actual);
        var info = new ProcessStartInfo("cmd.exe") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        info.ArgumentList.Add("/d"); info.ArgumentList.Add("/c"); info.ArgumentList.Add("mklink"); info.ArgumentList.Add("/J"); info.ArgumentList.Add(junction); info.ArgumentList.Add(actual);
        using (var process = Process.Start(info)!) { process.WaitForExit(); if (process.ExitCode != 0) throw new Exception("Cannot create isolated junction fixture: " + process.StandardError.ReadToEnd()); }
        try
        {
            bool refused = false; try { using var guard = new App.LauncherSafeDirectory(junction, false); } catch (IOException) { refused = true; }
            check(refused, "Junction/reparse directory is rejected before file access");
            using var brokenRootRepo = c.Repository(backups: new App.LauncherBackupStore(junction, c.Assets)); brokenRootRepo.Initialize(Document());
            check(brokenRootRepo.Commit(brokenRootRepo.Load().Version!, Rename).Status == App.LauncherCommitStatus.BackupFailed, "Backup cannot write through a redirected directory");
        }
        finally { Directory.Delete(junction); }
        string hardlink = Path.Combine(c.Icons, Guid.NewGuid().ToString("N") + ".png");
        if (!CreateHardLink(hardlink, icon, IntPtr.Zero)) throw new Exception("Cannot create isolated hardlink fixture.");
        bool hardlinkRefused = false; try { c.Backups.Create(new(App.LauncherDocumentJson.Write(DocumentWithIcon(hardlink)))); } catch (IOException) { hardlinkRefused = true; }
        check(hardlinkRefused && File.ReadAllBytes(icon).SequenceEqual(new byte[] { 1, 2, 3, 4 }), "Hardlinked managed asset is refused without modifying its target");
    }
    private const string RegistryPrefix = @"Software\WallpaperControl.LauncherPersistence-";
    private static void RegistryAndProcesses(Action<bool, string> check)
    {
        using (var c = new Context())
        {
            var keyPath = RegistryPrefix + Guid.NewGuid().ToString("N");
            try
            {
                var store = new App.LauncherRegistryDocumentStore(keyPath); using var repo = c.Repository(store);
                check(repo.Load().Status == App.LauncherLoadStatus.Missing && Registry.CurrentUser.OpenSubKey(keyPath) == null, "Registry read never creates a key/value");
                using (var key = Registry.CurrentUser.CreateSubKey(keyPath)) { key.SetValue("LauncherWidgetConfiguration", "synthetic legacy"); key.SetValue("EmailWatcherConfiguration", "synthetic other"); }
                repo.Initialize(Document()); var result = repo.Commit(repo.Load().Version!, Rename);
                using (var key = Registry.CurrentUser.OpenSubKey(keyPath)!)
                    check(result.Confirmed && key.GetValue("LauncherWidgetConfiguration") as string == "synthetic legacy" && key.GetValue("EmailWatcherConfiguration") as string == "synthetic other", "V2 adapter writes only its isolated V2 value, never legacy or another widget");
                using (var key = Registry.CurrentUser.CreateSubKey(keyPath)) key.SetValue(App.LauncherRegistryDocumentStore.ValueName, new byte[] { 1, 2 }, RegistryValueKind.Binary);
                var native = repo.Load();
                check(native.Status == App.LauncherLoadStatus.Unsupported && native.Stored!.NativeKind == "Binary" && native.Stored.Raw == "\"AQI=\"" && repo.Initialize(Document()).Status == App.LauncherCommitStatus.Blocked, "Unsupported registry types are retained with native kind and blocked");
            }
            finally { Registry.CurrentUser.DeleteSubKeyTree(keyPath, false); }
        }
        foreach (var boundary in new[] { "BackupFilesPrepared", "BackupValidated", "BackupPublished", "BeforeWrite", "AfterWrite", "CommitConfirmed" })
        {
            using var c = new Context(); string keyPath = RegistryPrefix + Guid.NewGuid().ToString("N");
            try
            {
                var store = new App.LauncherRegistryDocumentStore(keyPath);
                using (var repo = c.Repository(store)) repo.Initialize(Document());
                string old = store.Read()!.Raw;
                using var process = Launch(c.Root, keyPath, boundary);
                try
                {
                    WaitMarker(Path.Combine(c.Root, "ready-" + boundary), process); process.Kill(); process.WaitForExit(10000);
                    using var recovered = c.Repository(new App.LauncherRegistryDocumentStore(keyPath)); var state = recovered.Load();
                    bool afterWrite = boundary is "AfterWrite" or "CommitConfirmed";
                    check(state.Status == App.LauncherLoadStatus.Valid && state.Version!.Revision == (afterWrite ? 1 : 0)
                        && state.GetDocument()!.Widgets[0].Name == (afterWrite ? "new" : "old") && (afterWrite || state.Stored!.Raw == old), "Killed process recovers complete old/new document at " + boundary);
                    check(recovered.Commit(state.Version!, d => { d.Widgets[0].Name = "resumed"; return App.LauncherOperationDecision.Applied; }).Confirmed,
                        "Abandoned process mutex is safely reacquired at " + boundary);
                }
                finally { if (!process.HasExited) { process.Kill(); process.WaitForExit(); } }
            }
            finally { Registry.CurrentUser.DeleteSubKeyTree(keyPath, false); }
        }
        using (var c = new Context())
        {
            string keyPath = RegistryPrefix + Guid.NewGuid().ToString("N");
            try
            {
                var store = new App.LauncherRegistryDocumentStore(keyPath); using var repo = c.Repository(store); repo.Initialize(Document());
                using var first = Launch(c.Root, keyPath, "Racer-a"); using var second = Launch(c.Root, keyPath, "Racer-b");
                try
                {
                    WaitMarker(Path.Combine(c.Root, "ready-Racer-a"), first); WaitMarker(Path.Combine(c.Root, "ready-Racer-b"), second);
                    File.WriteAllText(Path.Combine(c.Root, "go"), "go");
                    check(first.WaitForExit(15000) && second.WaitForExit(15000), "Competing writer subprocesses finish within bounded time");
                    check(new[] { first.ExitCode, second.ExitCode }.Order().SequenceEqual(new[] { 0, 2 }) && repo.Load().Version!.Revision == 1,
                        "Cross-process mutex/revision contract permits exactly one winner");
                }
                finally
                {
                    if (!first.HasExited) { first.Kill(); first.WaitForExit(); }
                    if (!second.HasExited) { second.Kill(); second.WaitForExit(); }
                }
            }
            finally { Registry.CurrentUser.DeleteSubKeyTree(keyPath, false); }
        }
    }
    private static Process Launch(string root, string registry, string boundary)
    {
        var start = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        if (string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase)) start.ArgumentList.Add(typeof(LauncherPersistenceTests).Assembly.Location);
        start.ArgumentList.Add("--launcher-persistence-child"); start.ArgumentList.Add(root); start.ArgumentList.Add(registry); start.ArgumentList.Add(boundary);
        return Process.Start(start)!;
    }
    private static void WaitMarker(string marker, Process process)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (!File.Exists(marker) && !process.HasExited && DateTime.UtcNow < deadline) Thread.Sleep(20);
        if (!File.Exists(marker)) throw new Exception("Child did not reach checkpoint: " + marker + (process.HasExited ? process.StandardError.ReadToEnd() : " timeout"));
    }
    internal static int Child(string root, string registry, string boundary)
    {
        if (!registry.StartsWith(RegistryPrefix, StringComparison.Ordinal) || !Path.GetFileName(root).StartsWith("WallpaperControl.LauncherPersistence-", StringComparison.Ordinal)) throw new ArgumentException("Isolated fixture required.");
        void Checkpoint(string stage)
        {
            if (stage != boundary) return;
            File.WriteAllText(Path.Combine(root, "ready-" + boundary), "ready"); Thread.Sleep(Timeout.Infinite);
        }
        var assets = new App.LauncherManagedAssets(Path.Combine(root, "shortcuts"), Path.Combine(root, "icons"));
        var backups = new App.LauncherBackupStore(Path.Combine(root, "backups"), assets, checkpoint: Checkpoint);
        using var repo = new App.LauncherRepository(new App.LauncherRegistryDocumentStore(registry), backups, assets, checkpoint: Checkpoint);
        var state = repo.Load();
        if (boundary.StartsWith("Racer-"))
        {
            File.WriteAllText(Path.Combine(root, "ready-" + boundary), "ready");
            var deadline = DateTime.UtcNow.AddSeconds(15);
            while (!File.Exists(Path.Combine(root, "go")) && DateTime.UtcNow < deadline) Thread.Sleep(20);
            var raced = repo.Commit(state.Version!, d => { d.Widgets[0].Name = boundary; return App.LauncherOperationDecision.Applied; });
            return raced.Status == App.LauncherCommitStatus.Committed ? 0 : raced.Status == App.LauncherCommitStatus.Conflict ? 2 : 3;
        }
        return repo.Commit(state.Version!, Rename).Confirmed ? 0 : 3;
    }
    [DllImport("kernel32.dll", EntryPoint = "CreateHardLinkW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateHardLink(string newName, string existingName, IntPtr security);
}
