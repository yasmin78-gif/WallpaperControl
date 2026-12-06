namespace WallpaperControl;

internal sealed record LauncherAssetTicket(Guid Id, string Target, string Name, string? CustomIcon, string? Favicon, string? FaviconFor, long Generation, LauncherVersion Version, Guid WidgetId, string DefinitionHash, long WidgetGeneration, bool EnabledAtCapture);
internal sealed partial class LauncherAggregateContext
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<Guid, long> generations = new();
    private readonly System.Collections.Concurrent.ConcurrentDictionary<Guid,long> widgetGenerations=new();
    private readonly object previewLock = new();
    private readonly Dictionary<Guid,PresentationDraft> previews = [];
    private long previewSerial;
    private readonly Dictionary<Guid,IDisposable> previewLeases = [];
    private sealed record Values(bool Enabled, bool Locked, SystemWidgetStyle Style, bool Names, int Columns, int Height, string? Title, bool ShowTitle, int IconSize, bool LegacyLayout, int Width, int FixedHeight)
    {
        internal static Values Read(LauncherSettings s) => new(s.Enabled, s.Locked, s.Style, s.ShowNames, s.Columns, s.MaximumHeight, s.DisplayTitle, s.ShowTitle, s.IconSize, s.LegacyLayout, s.LogicalSize.Width, s.LogicalSize.Height);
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
            if (expected == null || current.Status != LauncherLoadStatus.Valid)
            { result = new(LauncherCommitStatus.Blocked, current, "ViewOrStoreNotEditable"); break; }
            // Every retry invokes the domain guard again on a fresh tree. Never retry a whole legacy list.
            result = repository.Commit(current.Version!, candidate=>
            {
                string anchor=System.Text.Json.JsonSerializer.Serialize(candidate.Migration);
                var decision=operation(candidate);
                if(System.Text.Json.JsonSerializer.Serialize(candidate.Migration)!=anchor)return LauncherOperationDecision.Reject("ImmutableAggregateLineage");
                return decision;
            });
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
    internal Task<LauncherCommitResult> AddAsync(Guid widgetId, LauncherVersion? version, LauncherEntry entry, Guid? containerId=null)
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
                    if (owner == null || !CanPresentWidget(owner) || containerId==null&&owner.Root.Items.Any(i=>i is not SingleLauncherItem) || Find(d, prepared.Id) != null) return LauncherOperationDecision.Reject("MissingOwnerOrDuplicateId");
                    var container=LauncherOperations.Container(owner,containerId??widgetId);if(container==null)return LauncherOperationDecision.Reject("MissingContainer");
                    container.Items.Add(new SingleLauncherItem { Id = prepared.Id, Name = prepared.Name, CustomIcon = prepared.CustomIcon, LaunchTarget = Target(prepared) });
                    return LauncherOperationDecision.Applied;
                });
            }
            catch (Exception ex) { var failed = new LauncherCommitResult(LauncherCommitStatus.OperationFailed, ErrorCode: ex.GetType().Name); Publish(repository.Load(), failed); return failed; }
        }, Rejected, HoldPaths(Paths(entry)));
    }
    private static bool SameUserFields(LauncherEntry a, LauncherEntry b) => a.Id == b.Id && a.Name == b.Name && a.Target == b.Target && a.Arguments == b.Arguments && a.CustomIcon == b.CustomIcon;
    internal Task<LauncherCommitResult> EditAsync(LauncherVersion? version, LauncherEntry original, LauncherEntry updated, bool iconIntent = false, Guid? expectedWidgetId = null)
    {
        Advance(original.Id);
        return Enqueue(() =>
        {
            try
            {
                var next = updated.Target == original.Target ? updated : Prepare(updated);
                return Execute(version, d =>
                {
                    var found = Find(d, original.Id); if (found == null || !CanPresentWidget(found.Value.Owner) || (expectedWidgetId!=null&&found.Value.Owner.Id!=expectedWidgetId)) return LauncherOperationDecision.Reject("MissingItem");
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
    internal Task<LauncherCommitResult> RemoveAsync(LauncherVersion? version, LauncherEntry original, Guid? expectedWidgetId = null)
    {
        Advance(original.Id);
        return Enqueue(() => Execute(version, d =>
        {
            var found = Find(d, original.Id);
            if (found == null || !CanPresentWidget(found.Value.Owner) || (expectedWidgetId!=null&&found.Value.Owner.Id!=expectedWidgetId) || !SameUserFields(ToEntry(found.Value.Item), original)) return LauncherOperationDecision.Reject("MissingOrChangedItem");
            int beforeCount=found.Value.Container.Items.Count;found.Value.Container.Items.Remove(found.Value.Item);LauncherOperations.DissolveReducedFolder(found.Value.Owner,found.Value.Container,beforeCount); return LauncherOperationDecision.Applied;
        }), Rejected);
    }
    internal Task<LauncherCommitResult> MoveAsync(LauncherVersion? version, Guid widgetId, Guid itemId, Guid neighborId, int direction)
        => Enqueue(() => Execute(version, d =>
        {
            var owner=d.Widgets.FirstOrDefault(w=>w.Id==widgetId);
            var root=owner!=null&&CanPresentWidget(owner)?owner.Root:null;
            if (root == null || direction is not (-1 or 1)) return LauncherOperationDecision.Reject("MissingOwner");
            int index = root.Items.FindIndex(i => i.Id == itemId), next = index + direction;
            if (index < 0 || next < 0 || next >= root.Items.Count || root.Items[next].Id != neighborId) return LauncherOperationDecision.Reject("NeighborsChanged");
            (root.Items[index], root.Items[next]) = (root.Items[next], root.Items[index]); return LauncherOperationDecision.Applied;
        }), Rejected);
    internal Task<LauncherCommitResult> PositionAsync(Guid widgetId, LauncherVersion? version, Point point)
        => Enqueue(() => Execute(version, d =>
        {
            var w = d.Widgets.FirstOrDefault(w => w.Id == widgetId); if (w == null || !CanPresentWidget(w)) return LauncherOperationDecision.Reject("MissingOwner");
            w.Geometry.X = point.X; w.Geometry.Y = point.Y; return LauncherOperationDecision.Applied;
        }), Rejected);
    internal bool HasPresentationChanges { get { lock(previewLock)return previews.Values.Any(p=>p.Baseline!=p.Desired); } }
    internal void BeginPresentation(Guid? widgetId=null)
    {
        var projected=widgetId is Guid id?ProjectWidget(id):Project(); if(projected.Binding?.Editable!=true)return;
        lock(previewLock)
        {
            var key=projected.Binding.WidgetId;if(previews.ContainsKey(key))return;
            var values=Values.Read(projected);previews[key]=new(key,projected.Binding.Version!,values,values,++previewSerial);
            previewLeases[key]=protection.Hold(State.GetDocument());
        }
    }
    internal void Preview(LauncherSettings requested)
    {
        if(!LauncherAppearance.ValidTitle(requested.DisplayTitle))return;
        Guid? id=requested.Binding?.WidgetId;BeginPresentation(id);
        lock(previewLock)
        {
            if(id==null)id=previews.Count==1?previews.Keys.Single():null;
            if(id is Guid key&&previews.TryGetValue(key,out var draft)&&draft.Desired!=Values.Read(requested))
                previews[key]=draft with { Desired=Values.Read(requested),Serial=++previewSerial };
        }
    }
    private void ApplyOverlay(Guid widgetId,LauncherSettings settings)
    {
        lock(previewLock)
        {
            if(!previews.TryGetValue(widgetId,out var p))return;
            var b=p.Baseline;var v=p.Desired;
            if(v.Enabled!=b.Enabled)settings.Enabled=v.Enabled;if(v.Locked!=b.Locked)settings.Locked=v.Locked;
            if(v.Style!=b.Style)settings.Style=v.Style;if(v.Names!=b.Names)settings.ShowNames=v.Names;
            if(v.Columns!=b.Columns)settings.Columns=v.Columns;if(v.Height!=b.Height)settings.MaximumHeight=v.Height;
            if(v.Title!=b.Title)settings.DisplayTitle=v.Title;if(v.ShowTitle!=b.ShowTitle)settings.ShowTitle=v.ShowTitle;
            if(v.IconSize!=b.IconSize)settings.IconSize=v.IconSize;if(v.LegacyLayout!=b.LegacyLayout)settings.LegacyLayout=v.LegacyLayout;
            settings.LogicalSize=new(v.Width!=b.Width?v.Width:settings.LogicalSize.Width,v.FixedHeight!=b.FixedHeight?v.FixedHeight:settings.LogicalSize.Height);
        }
    }
    internal void CancelPresentation(Guid? widgetId=null)
    {
        lock(previewLock)foreach(var id in previews.Keys.Where(id=>widgetId==null||id==widgetId).ToArray())
        { previews.Remove(id);if(previewLeases.Remove(id,out var lease))lease.Dispose();previewSerial++; }
    }
    internal Task<LauncherCommitResult> CommitPresentationAsync(Guid? widgetId=null)
    {
        PresentationDraft[] captured;lock(previewLock)captured=previews.Values.Where(p=>widgetId==null||p.WidgetId==widgetId).ToArray();
        if(captured.All(p=>p.Baseline==p.Desired)) {CancelPresentation(widgetId);return Task.FromResult(new LauncherCommitResult(LauncherCommitStatus.Unchanged,State));}
        return Enqueue(()=>
        {
            var result=Execute(captured[0].Version,d=>
            {
                foreach(var p in captured)
                {
                    lock(previewLock)if(!previews.TryGetValue(p.WidgetId,out var active)||active.Serial!=p.Serial)return LauncherOperationDecision.Reject("PreviewCanceled");
                    var w=d.Widgets.FirstOrDefault(w=>w.Id==p.WidgetId);if(w==null||!CanPresentWidget(w))return LauncherOperationDecision.Reject("MissingOwner");
                    var c=new Values(w.Enabled,w.Locked,w.Presentation.Style,w.Presentation.ShowNames,w.Presentation.Columns,(int)w.Presentation.MaximumHeight,w.Name,w.Presentation.ShowTitle,(int)w.Presentation.IconSize,w.Presentation.LegacyLayout,(int)w.Geometry.Width,(int)w.Geometry.Height);
                    var b=p.Baseline;var v=p.Desired;
                    bool Conflict<T>(T was,T desired,T now)=>!Equals(was,desired)&&!Equals(now,was)&&!Equals(now,desired);
                    if(Conflict(b.Enabled,v.Enabled,c.Enabled)||Conflict(b.Locked,v.Locked,c.Locked)||Conflict(b.Style,v.Style,c.Style)||Conflict(b.Names,v.Names,c.Names)||Conflict(b.Columns,v.Columns,c.Columns)||Conflict(b.Height,v.Height,c.Height)||Conflict(b.Title,v.Title,c.Title)||Conflict(b.ShowTitle,v.ShowTitle,c.ShowTitle)||Conflict(b.IconSize,v.IconSize,c.IconSize)||Conflict(b.LegacyLayout,v.LegacyLayout,c.LegacyLayout)||Conflict(b.Width,v.Width,c.Width)||Conflict(b.FixedHeight,v.FixedHeight,c.FixedHeight))return LauncherOperationDecision.Reject("PresentationFieldChanged");
                    if(v.Enabled!=b.Enabled)w.Enabled=v.Enabled;if(v.Locked!=b.Locked)w.Locked=v.Locked;
                    if(v.Style!=b.Style)w.Presentation.Style=v.Style;if(v.Names!=b.Names)w.Presentation.ShowNames=v.Names;
                    if(v.Columns!=b.Columns)w.Presentation.Columns=v.Columns;if(v.Height!=b.Height)w.Presentation.MaximumHeight=v.Height;
                    if(!LauncherAppearance.ValidTitle(v.Title)||v.IconSize is not (24 or 32 or 48 or 64)||!v.LegacyLayout&&(v.Width<180||v.FixedHeight<120||v.Width>2400||v.FixedHeight>1400))return LauncherOperationDecision.Reject("InvalidAppearance");
                    if(v.Title!=b.Title)w.Name=v.Title!;
                    if(v.ShowTitle!=b.ShowTitle)w.Presentation.ShowTitle=v.ShowTitle;
                    if(v.IconSize!=b.IconSize)w.Presentation.IconSize=v.IconSize;
                    if(v.LegacyLayout!=b.LegacyLayout)w.Presentation.LegacyLayout=v.LegacyLayout;
                    if(v.Width!=b.Width)w.Geometry.Width=v.Width;
                    if(v.FixedHeight!=b.FixedHeight)w.Geometry.Height=v.FixedHeight;

                }
                return LauncherOperationDecision.Applied;
            });
            if(result.Confirmed)lock(previewLock)foreach(var p in captured)
                if(previews.TryGetValue(p.WidgetId,out var active)&&active.Serial==p.Serial)CancelPresentation(p.WidgetId);
            return result;
        },Rejected);
    }
    private static string TargetDefinitionHash(SingleLauncherItem item)=>LauncherBackupStore.Hash(System.Text.Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(item.LaunchTarget)));
    internal LauncherAssetTicket? Ticket(Guid id)
    {
        var snapshot = State; var found = Find(snapshot.GetDocument(), id); if (found == null || snapshot.Version == null) return null;
        var item = ToEntry(found.Value.Item);
        return new(id, item.Target, item.Name, item.CustomIcon, item.Favicon, item.FaviconFor, generations.GetValueOrDefault(id), snapshot.Version,found.Value.Owner.Id,TargetDefinitionHash(found.Value.Item),widgetGenerations.GetValueOrDefault(found.Value.Owner.Id),found.Value.Owner.Enabled);
    }
    internal Task<LauncherCommitResult> ApplyAssetAsync(LauncherAssetTicket ticket, string? file, string? automaticName = null, bool nameAllowed = false)
        => Enqueue(() => Execute(ticket.Version, d =>
        {
            var found = Find(d, ticket.Id);
            if (found == null || found.Value.Owner.Enabled!=ticket.EnabledAtCapture || widgetGenerations.GetValueOrDefault(ticket.WidgetId)!=ticket.WidgetGeneration || TargetDefinitionHash(found.Value.Item)!=ticket.DefinitionHash || generations.GetValueOrDefault(ticket.Id) != ticket.Generation) return LauncherOperationDecision.Reject("SupersededAsset");
            var item = found.Value.Item; var current = ToEntry(item);
            if (current.Target != ticket.Target || current.CustomIcon != ticket.CustomIcon || current.Favicon != ticket.Favicon || current.FaviconFor != ticket.FaviconFor) return LauncherOperationDecision.Reject("SupersededAsset");
            if (file != null && item.LaunchTarget.Kind == LauncherLaunchTargetKind.Website && item.CustomIcon == null)
            { item.LaunchTarget.Favicon = file; item.LaunchTarget.FaviconFor = ticket.Target; }
            if (nameAllowed && automaticName != null && item.Name == ticket.Name) item.Name = automaticName;
            return LauncherOperationDecision.Applied;
        }, requireFlat: false), Rejected, HoldPaths([file]));
}
