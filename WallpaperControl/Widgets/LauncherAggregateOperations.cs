namespace WallpaperControl;

internal sealed record LauncherAssetTicket(Guid Id, string Target, string Name, string? CustomIcon, string? Favicon, string? FaviconFor, long Generation, LauncherVersion Version);
internal sealed partial class LauncherAggregateContext
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<Guid, long> generations = new();
    private readonly object previewLock = new();
    private PresentationDraft? preview;
    private long previewSerial;
    private IDisposable? previewLease;
    private sealed record Values(bool Enabled, bool Locked, SystemWidgetStyle Style, bool Names, int Columns, int Height)
    {
        internal static Values Read(LauncherSettings s) => new(s.Enabled, s.Locked, s.Style, s.ShowNames, s.Columns, s.MaximumHeight);
    }
    private sealed record PresentationDraft(Guid WidgetId, LauncherVersion Version, Values Baseline, Values Desired, long Serial);
    private static LauncherCommitResult Rejected => new(LauncherCommitStatus.Blocked, ErrorCode: "ContextStopping");
    internal static (LauncherWidgetSettings Owner, LauncherContainer Container, SingleLauncherItem Item)? Find(LauncherDocument? document, Guid id)
    {
        if (document == null) return null;
        foreach (var owner in document.Widgets)
        {
            var stack = new Stack<LauncherContainer>(); stack.Push(owner.Root);
            while (stack.TryPop(out var container)) foreach (var item in container.Items)
            {
                if (item is SingleLauncherItem single && item.Id == id) return (owner, container, single);
                if (item is FolderLauncherItem folder) stack.Push(folder.Content);
            }
        }
        return null;
    }
    private void Advance(Guid id) => generations.AddOrUpdate(id, 1, (_, old) => checked(old + 1));
    private LauncherCommitResult Execute(LauncherVersion? expected, Func<LauncherDocument, LauncherOperationDecision> operation, bool requireFlat = true)
    {
        LauncherCommitResult result = Rejected;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            var current = repository.Load();
            if (expected == null || current.Status != LauncherLoadStatus.Valid || (requireFlat && !CanPresent(current)))
            { result = new(LauncherCommitStatus.Blocked, current, "ViewOrStoreNotEditable"); break; }
            // Every retry invokes the domain guard again on a fresh tree. Never retry a whole legacy list.
            result = repository.Commit(current.Version!, operation);
            if (result.Confirmed && current.Version != expected) result = result with { ErrorCode = "RebasedById" };
            if (result.Status != LauncherCommitStatus.Conflict) break;
        }
        Publish(repository.Load(), result); return result;
    }
    private LauncherEntry Prepare(LauncherEntry entry)
    {
        if (!entry.Target.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)) return entry with { ManagedShortcut = false };
        if (Assets.Owns(entry.Target, LauncherResourceKind.ManagedShortcut)) return entry with { ManagedShortcut = true };
        RequireSyntheticFile(entry.Target);
        using var source = new LauncherSafeDirectory(Path.GetDirectoryName(Path.GetFullPath(entry.Target))!, false);
        if (!source.Exists(Path.GetFileName(entry.Target))) return entry with { ManagedShortcut = false };
        var bytes = source.Read(Path.GetFileName(entry.Target), 64L * 1024 * 1024);
        var asset = new LauncherBackupAsset(entry.Target, LauncherResourceKind.ManagedShortcut, LauncherBackupAssetState.Owned, null, LauncherBackupStore.Hash(bytes), bytes.Length);
        string copy = Assets.Import(asset, bytes); Retain([copy]); return entry with { Target = copy, ManagedShortcut = true };
    }
    private static LauncherLaunchTarget Target(LauncherEntry entry) => new()
    {
        Target = entry.Target, Arguments = entry.Arguments, ManagedShortcut = entry.ManagedShortcut,
        Kind = LauncherTargets.IsWebsite(entry.Target) ? LauncherLaunchTargetKind.Website : entry.Target.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) ? LauncherLaunchTargetKind.ShellShortcut
            : entry.Target.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? LauncherLaunchTargetKind.Program : LauncherTargets.Kind(entry.Target) == LauncherTargetKind.Folder ? LauncherLaunchTargetKind.Folder : LauncherLaunchTargetKind.File,
        Favicon = entry.Favicon, FaviconFor = entry.FaviconFor
    };
    private static IEnumerable<string?> Paths(LauncherEntry e) => new[] { e.ManagedShortcut || e.Target.EndsWith(".lnk",StringComparison.OrdinalIgnoreCase) ? e.Target : null, e.CustomIcon, e.Favicon };
    internal Task<LauncherCommitResult> AddAsync(Guid widgetId, LauncherVersion? version, LauncherEntry entry)
    {
        Advance(entry.Id);
        return Enqueue(() =>
        {
            try
            {
                var prepared = Prepare(entry);
                return Execute(version, d =>
                {
                    var owner = d.Widgets.FirstOrDefault(w => w.Id == widgetId);
                    if (owner == null || Find(d, prepared.Id) != null) return LauncherOperationDecision.Reject("MissingOwnerOrDuplicateId");
                    owner.Root.Items.Add(new SingleLauncherItem { Id = prepared.Id, Name = prepared.Name, CustomIcon = prepared.CustomIcon, LaunchTarget = Target(prepared) });
                    return LauncherOperationDecision.Applied;
                });
            }
            catch (Exception ex) { var failed = new LauncherCommitResult(LauncherCommitStatus.OperationFailed, ErrorCode: ex.GetType().Name); Publish(repository.Load(), failed); return failed; }
        }, Rejected, HoldPaths(Paths(entry)));
    }
    private static bool SameUserFields(LauncherEntry a, LauncherEntry b) => a.Id == b.Id && a.Name == b.Name && a.Target == b.Target && a.Arguments == b.Arguments && a.CustomIcon == b.CustomIcon;
    internal Task<LauncherCommitResult> EditAsync(LauncherVersion? version, LauncherEntry original, LauncherEntry updated, bool iconIntent = false)
    {
        Advance(original.Id);
        return Enqueue(() =>
        {
            try
            {
                var next = updated.Target == original.Target ? updated : Prepare(updated);
                return Execute(version, d =>
                {
                    var found = Find(d, original.Id); if (found == null) return LauncherOperationDecision.Reject("MissingItem");
                    var item = found.Value.Item; var current = ToEntry(item);
                    bool name = next.Name != original.Name, target = next.Target != original.Target, args = next.Arguments != original.Arguments, custom = iconIntent || next.CustomIcon != original.CustomIcon;
                    if ((name && current.Name != original.Name) || (target && current.Target != original.Target) || (args && current.Arguments != original.Arguments) || (custom && current.CustomIcon != original.CustomIcon)) return LauncherOperationDecision.Reject("UserFieldsChanged");
                    if (name) item.Name = next.Name;
                    if (target)
                    {
                        var replacement = Target(next);
                        if (replacement.Kind == LauncherLaunchTargetKind.Program)
                        {
                            replacement.WorkingDirectory = item.LaunchTarget.WorkingDirectory;
                            if(!args)replacement.Arguments=current.Arguments;
                        }
                        else if(!args && current.Arguments!=original.Arguments) return LauncherOperationDecision.Reject("UserFieldsChanged");
                        item.LaunchTarget = replacement;
                    }
                    else
                    {
                        if (args) item.LaunchTarget.Arguments = next.Arguments;
                        // Late editor favicon is optional: never clobber a newer completed request.
                        if (current.Target == original.Target && current.Favicon == original.Favicon && current.FaviconFor == original.FaviconFor
                            && next.FaviconFor == next.Target && next.Favicon != null)
                        { item.LaunchTarget.Favicon = next.Favicon; item.LaunchTarget.FaviconFor = next.FaviconFor; }
                    }
                    if (custom) { item.CustomIcon = next.CustomIcon; item.LaunchTarget.CustomIcon = null; }
                    return LauncherOperationDecision.Applied;
                });
            }
            catch (Exception ex) { var failed = new LauncherCommitResult(LauncherCommitStatus.OperationFailed, ErrorCode: ex.GetType().Name); Publish(repository.Load(), failed); return failed; }
        }, Rejected, HoldPaths(Paths(updated)));
    }
    internal Task<LauncherCommitResult> RemoveAsync(LauncherVersion? version, LauncherEntry original)
    {
        Advance(original.Id);
        return Enqueue(() => Execute(version, d =>
        {
            var found = Find(d, original.Id);
            if (found == null || !SameUserFields(ToEntry(found.Value.Item), original)) return LauncherOperationDecision.Reject("MissingOrChangedItem");
            found.Value.Container.Items.Remove(found.Value.Item); return LauncherOperationDecision.Applied;
        }), Rejected);
    }
    internal Task<LauncherCommitResult> MoveAsync(LauncherVersion? version, Guid widgetId, Guid itemId, Guid neighborId, int direction)
        => Enqueue(() => Execute(version, d =>
        {
            var root = d.Widgets.FirstOrDefault(w => w.Id == widgetId)?.Root;
            if (root == null || direction is not (-1 or 1)) return LauncherOperationDecision.Reject("MissingOwner");
            int index = root.Items.FindIndex(i => i.Id == itemId), next = index + direction;
            if (index < 0 || next < 0 || next >= root.Items.Count || root.Items[next].Id != neighborId) return LauncherOperationDecision.Reject("NeighborsChanged");
            (root.Items[index], root.Items[next]) = (root.Items[next], root.Items[index]); return LauncherOperationDecision.Applied;
        }), Rejected);
    internal Task<LauncherCommitResult> PositionAsync(Guid widgetId, LauncherVersion? version, Point point)
        => Enqueue(() => Execute(version, d =>
        {
            var w = d.Widgets.FirstOrDefault(w => w.Id == widgetId); if (w == null) return LauncherOperationDecision.Reject("MissingOwner");
            w.Geometry.X = point.X; w.Geometry.Y = point.Y; return LauncherOperationDecision.Applied;
        }), Rejected);
    internal void BeginPresentation()
    {
        var projected = Project(); if (projected.Binding?.Editable != true) return;
        lock (previewLock)
        {
            if (preview != null) return;
            var values = Values.Read(projected);
            preview = new(projected.Binding.WidgetId, projected.Binding.Version!, values, values, ++previewSerial);
            previewLease = protection.Hold(State.GetDocument());
        }
    }
    internal void Preview(LauncherSettings requested)
    {
        BeginPresentation();
        lock (previewLock) if (preview != null && preview.Desired != Values.Read(requested))
            preview = preview with { Desired = Values.Read(requested), Serial = ++previewSerial };
    }
    private void ApplyOverlay(Guid widgetId, LauncherSettings settings)
    {
        lock (previewLock)
        {
            if (preview?.WidgetId != widgetId) return;
            var b = preview.Baseline; var v = preview.Desired;
            if (v.Enabled != b.Enabled) settings.Enabled = v.Enabled; if (v.Locked != b.Locked) settings.Locked = v.Locked;
            if (v.Style != b.Style) settings.Style = v.Style; if (v.Names != b.Names) settings.ShowNames = v.Names;
            if (v.Columns != b.Columns) settings.Columns = v.Columns; if (v.Height != b.Height) settings.MaximumHeight = v.Height;
        }
    }
    internal void CancelPresentation()
    {
        lock (previewLock) { preview = null; previewSerial++; previewLease?.Dispose(); previewLease = null; }
    }
    internal Task<LauncherCommitResult> CommitPresentationAsync()
    {
        PresentationDraft? captured; lock (previewLock) captured = preview;
        if (captured == null || captured.Baseline == captured.Desired) { CancelPresentation(); return Task.FromResult(new LauncherCommitResult(LauncherCommitStatus.Unchanged, State)); }
        return Enqueue(() =>
        {
            var result = Execute(captured.Version, d =>
            {
                lock (previewLock) if (preview?.Serial != captured.Serial) return LauncherOperationDecision.Reject("PreviewCanceled");
                var w = d.Widgets.FirstOrDefault(w => w.Id == captured.WidgetId); if (w == null) return LauncherOperationDecision.Reject("MissingOwner");
                var current = new Values(w.Enabled, w.Locked, w.Presentation.Style, w.Presentation.ShowNames, w.Presentation.Columns, (int)w.Presentation.MaximumHeight);
                var b = captured.Baseline; var v = captured.Desired;
                bool Conflict<T>(T was, T desired, T now) => !Equals(was, desired) && !Equals(now, was) && !Equals(now, desired);
                if (Conflict(b.Enabled, v.Enabled, current.Enabled) || Conflict(b.Locked, v.Locked, current.Locked) || Conflict(b.Style, v.Style, current.Style)
                    || Conflict(b.Names, v.Names, current.Names) || Conflict(b.Columns, v.Columns, current.Columns) || Conflict(b.Height, v.Height, current.Height)) return LauncherOperationDecision.Reject("PresentationFieldChanged");
                if (v.Enabled != b.Enabled) w.Enabled = v.Enabled; if (v.Locked != b.Locked) w.Locked = v.Locked;
                if (v.Style != b.Style) w.Presentation.Style = v.Style; if (v.Names != b.Names) w.Presentation.ShowNames = v.Names;
                if (v.Columns != b.Columns) w.Presentation.Columns = v.Columns; if (v.Height != b.Height) w.Presentation.MaximumHeight = v.Height;
                return LauncherOperationDecision.Applied;
            });
            if (result.Confirmed) { lock (previewLock) if (preview?.Serial == captured.Serial) { preview = null; previewLease?.Dispose(); previewLease = null; } }
            return result;
        }, Rejected);
    }
    internal LauncherAssetTicket? Ticket(Guid id)
    {
        var snapshot = State; var found = Find(snapshot.GetDocument(), id); if (found == null || snapshot.Version == null) return null;
        var item = ToEntry(found.Value.Item);
        return new(id, item.Target, item.Name, item.CustomIcon, item.Favicon, item.FaviconFor, generations.GetValueOrDefault(id), snapshot.Version);
    }
    internal Task<LauncherCommitResult> ApplyAssetAsync(LauncherAssetTicket ticket, string? file, string? automaticName = null, bool nameAllowed = false)
        => Enqueue(() => Execute(ticket.Version, d =>
        {
            var found = Find(d, ticket.Id);
            if (found == null || generations.GetValueOrDefault(ticket.Id) != ticket.Generation) return LauncherOperationDecision.Reject("SupersededAsset");
            var item = found.Value.Item; var current = ToEntry(item);
            if (current.Target != ticket.Target || current.CustomIcon != ticket.CustomIcon || current.Favicon != ticket.Favicon || current.FaviconFor != ticket.FaviconFor) return LauncherOperationDecision.Reject("SupersededAsset");
            if (file != null && item.LaunchTarget.Kind == LauncherLaunchTargetKind.Website && item.CustomIcon == null)
            { item.LaunchTarget.Favicon = file; item.LaunchTarget.FaviconFor = ticket.Target; }
            if (nameAllowed && automaticName != null && item.Name == ticket.Name) item.Name = automaticName;
            return LauncherOperationDecision.Applied;
        }, requireFlat: false), Rejected, HoldPaths([file]));
}
