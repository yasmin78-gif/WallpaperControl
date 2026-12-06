namespace WallpaperControl;

// A projection capability carries a version, not an editable aggregate or a save-list callback.
internal sealed record LauncherUiBinding(LauncherAggregateContext Context, Guid WidgetId, LauncherVersion? Version, bool Editable, Guid? ContainerId=null)
{
    internal Task<LauncherCommitResult> AddAsync(LauncherEntry entry) => Editable ? Context.AddAsync(WidgetId, Version, entry,ContainerId) : Task.FromResult(new LauncherCommitResult(LauncherCommitStatus.Blocked));
    internal Task<LauncherCommitResult> EditAsync(LauncherEntry before, LauncherEntry after, bool iconIntent = false) => Editable ? Context.EditAsync(Version, before, after, iconIntent, WidgetId) : Task.FromResult(new LauncherCommitResult(LauncherCommitStatus.Blocked));
    internal Task<LauncherCommitResult> RemoveAsync(LauncherEntry entry) => Editable ? Context.RemoveAsync(Version, entry, WidgetId) : Task.FromResult(new LauncherCommitResult(LauncherCommitStatus.Blocked));
    internal Task<LauncherCommitResult> MoveAsync(IReadOnlyList<LauncherEntry> entries, int index, int direction)
    {
        int next = index + direction;
        return Editable && index >= 0 && next >= 0 && next < entries.Count
            ? Context.MoveAsync(Version, WidgetId, entries[index].Id, entries[next].Id, direction)
            : Task.FromResult(new LauncherCommitResult(LauncherCommitStatus.OperationFailed));
    }
    internal void Report(LauncherCommitResult result, string language)
    { if (!Context.UiHostAttached && !result.Confirmed && result.ErrorCode is not ("SupersededAsset" or "PreviewCanceled")) Context.Report(LauncherAggregateContext.ErrorKey(result), language); }
}
internal sealed class LauncherDraftSession : IDisposable
{
    internal LauncherAggregateContext Context { get; }
    private readonly object sync = new();
    private readonly List<IDisposable> leases = [];
    private readonly List<string> files = [];
    private bool closed;
    internal bool IconIntent { get; set; }
    internal LauncherDraftSession(LauncherAggregateContext context) => Context = context;
    internal Task<T> WorkAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken token) => Context.AssetWorkAsync(work, token);
    internal void Track(string? file)
    {
        if (file == null) return;
        lock (sync)
        {
            if (closed) { Context.Retain([file]); return; }
            files.Add(file); leases.Add(Context.HoldPaths([file]));
        }
    }
    public void Dispose()
    {
        lock (sync)
        {
            if (closed) return; closed = true;
            Context.Retain(files); foreach (var lease in leases) lease.Dispose(); leases.Clear();
        }
    }
}
internal sealed partial class LauncherAggregateContext
{
    internal Action<string>? Feedback { get; set; }
    internal bool UiHostAttached { get; set; }
    internal CancellationToken StoppingToken => stoppingToken;
    internal void TrackUiWork(Task task)
    {
        lock (lifecycle)
        {
            if (!stopping) { lock (jobs) jobs.Add(task); }
            task.ContinueWith(done => { _ = done.Exception; lock (jobs) jobs.Remove(done); }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }
    }
    internal void ObserveUiOperation(Task<LauncherCommitResult> operation, string language)
    {
        var ui = SynchronizationContext.Current;
        async Task Observe()
        {
            try
            {
                var result = await operation.ConfigureAwait(false);
                if (!UiHostAttached && !result.Confirmed && ui != null) ui.Post(_ => { if (!IsStopping) Report(ErrorKey(result), language); }, null);
            }
            catch { if (ui != null) ui.Post(_ => { if (!IsStopping) Report("LauncherV2WriteFailed", language); }, null); }
        }
        TrackUiWork(Observe());
    }
    internal void Report(string key, string language)
    {
        string message = Localization.Get(key, language);
        if (key == "LauncherV2MigrationInfo" && MigrationResult?.Plan is { } plan) message = string.Format(message, plan.RepairedCount, plan.ArchivedCount);
        if (Feedback != null) Feedback(message);
        else LauncherDialogs.Message(LauncherDialogs.OwnerFor(this,LauncherDialogs.ActiveDialog),message, Localization.Get("LauncherTitle", language), MessageBoxButtons.OK, MessageBoxIcon.Warning,binding:LauncherDialogs.BindingFor(this)??Project().Binding);
    }
    internal Task<T> AssetWorkAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken token)
    {
        lock (lifecycle)
        {
            if (stopping) return Task.FromCanceled<T>(new CancellationToken(true));
            var linked = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token, token);
            var lease = HoldPaths([], true);
            var task = Task.Run(async () =>
            {
                bool entered=false;
                try
                {
                    await assetSlots.WaitAsync(linked.Token).ConfigureAwait(false); entered=true;
                    return await work(linked.Token).ConfigureAwait(false);
                }
                finally { if(entered)assetSlots.Release(); linked.Dispose(); lease.Dispose(); }
            });
            lock (jobs) jobs.Add(task);
            task.ContinueWith(done => { _ = done.Exception; lock (jobs) jobs.Remove(done); }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            return task;
        }
    }
    private readonly HashSet<(Guid Id, string Url)> downloading = [];
    private readonly Dictionary<(Guid Id, string Url), DateTimeOffset> retryAfter = [];
    internal void QueueMissingFavicons()
    {
        if (IsStopping) return;
        var document = State.GetDocument(); if (document == null) return;
        foreach (var item in Singles(document))
        {
            if (!LauncherTargets.IsWebsite(item.LaunchTarget.Target) || item.CustomIcon != null || item.LaunchTarget.CustomIcon != null) continue;
            using var cached = item.LaunchTarget.FaviconFor == item.LaunchTarget.Target ? LauncherWebsiteIcons.Read(item.LaunchTarget.Favicon) : null;
            if (cached != null) continue;
            var key = (item.Id, item.LaunchTarget.Target);
            lock (downloading)
            {
                if (downloading.Contains(key) || (retryAfter.TryGetValue(key, out var retry) && retry > DateTimeOffset.UtcNow)) continue;
                downloading.Add(key);
            }
            var ticket = Ticket(item.Id); if (ticket == null) continue;
            // This complete task, including its queued commit, belongs to the context's shutdown set.
            AssetWorkAsync(async token =>
            {
                try
                {
                    var file = await SharedFaviconAsync(ticket.Target,token).ConfigureAwait(false);
                    if (file == null) return false;
                    Retain([file]); await ApplyAssetAsync(ticket, file).ConfigureAwait(false); return true;
                }
                catch (Exception ex) when (ex is OperationCanceledException or IOException or HttpRequestException or ArgumentException) { return false; }
                finally { lock (downloading) { downloading.Remove(key); retryAfter[key] = DateTimeOffset.UtcNow.AddMinutes(5); } }
            }, StoppingToken);
        }
    }
    private readonly Dictionary<string,Task<string?>> faviconRequests=new(StringComparer.Ordinal);
    private readonly Dictionary<string,DateTimeOffset> faviconRequestedAt=new(StringComparer.Ordinal);
    private Task<string?> SharedFaviconAsync(string target,CancellationToken token)
    {
        lock(faviconRequests)
        {
            if(faviconRequests.TryGetValue(target,out var existing))
            {
                if(!existing.IsCompleted)return existing;
                if(existing.Status==TaskStatus.RanToCompletion)
                {
                    if(existing.Result==null&&DateTimeOffset.UtcNow-faviconRequestedAt[target]<TimeSpan.FromMinutes(5))return existing;
                    using var cached=LauncherWebsiteIcons.Read(existing.Result);if(cached!=null)return existing;
                }
            }
            if(faviconRequests.Count>=256)foreach(var old in faviconRequestedAt.OrderBy(pair=>pair.Value).Where(pair=>faviconRequests[pair.Key].IsCompleted).Take(faviconRequests.Count-255).Select(pair=>pair.Key).ToArray()) {faviconRequests.Remove(old);faviconRequestedAt.Remove(old);}
            faviconRequestedAt[target]=DateTimeOffset.UtcNow;
            async Task<string?> Fetch() {using var icons=CreateIconStore();var file=await icons.FetchAsync(target,token).ConfigureAwait(false);if(file!=null)Retain([file]);return file;}
            return faviconRequests[target]=Fetch();
        }
    }
    private static IEnumerable<SingleLauncherItem> Singles(LauncherDocument document)
    {
        foreach (var w in document.Widgets.Where(w=>w.Enabled))
        {
            var stack = new Stack<LauncherContainer>(); stack.Push(w.Root);
            while (stack.TryPop(out var c)) foreach (var i in c.Items)
            { if (i is SingleLauncherItem s) yield return s; else if (i is FolderLauncherItem f) stack.Push(f.Content); }
        }
    }
}
