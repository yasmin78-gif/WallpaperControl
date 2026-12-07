using System.Collections.Concurrent;
using System.Net;
namespace WallpaperControl;

internal enum LauncherOperatingMode { Legacy, IsolatedV2, ProductionV2 }
internal sealed record LauncherContextNotice(long Sequence, LauncherCommitResult? Result, string? MessageKey);
internal sealed partial class LauncherAggregateContext : IDisposable
{
    private static readonly object ownersLock = new();
    private static readonly HashSet<string> owners = new(StringComparer.OrdinalIgnoreCase);
    internal const string RegistryPrefix = @"Software\WallpaperControl.LauncherIntegration-";
    private readonly BlockingCollection<Action> queue = new();
    private readonly object lifecycle = new();
    private readonly Task worker;
    private Task? stopTask;
    private Task<LauncherRepositoryState>? initialization;
    private bool stopping;
    private readonly CancellationTokenSource lifetime = new();
    private readonly CancellationToken stoppingToken;
    private readonly HashSet<Task> jobs = [];
    private readonly SemaphoreSlim assetSlots = new(2);
    private readonly List<IDisposable> retained = [];
    private readonly LauncherRepository repository;
    private readonly LauncherNativeProfile? nativeProfile;
    private readonly LauncherMigrationCoordinator migration;
    private readonly LauncherResourceProtection protection = new();
    private readonly ILauncherDocumentStore store;
    private readonly Func<HttpMessageHandler> httpFactory;
    private readonly Action<System.Diagnostics.ProcessStartInfo>? start;
    private LauncherRepositoryState state = new(LauncherLoadStatus.StorageError, null, [new("NotInitialized", "$")]);
    private long sequence;
    internal LauncherOperatingMode Mode { get; }
    internal bool UsesProductionHost { get; private set; }
    internal string RegistryPath { get; }
    internal string Root { get; }
    internal string IconDirectory => Path.Combine(Root, "Icons");
    internal string ShortcutDirectory => Path.Combine(Root, "Shortcuts");
    internal LauncherManagedAssets Assets { get; }
    internal LauncherBackupStore Backups { get; }
    internal bool ShowWindows { get; }
    internal string Language { get; }
    internal LauncherMigrationResult? MigrationResult { get; private set; }
    internal LauncherCommitResult? LastResult { get; private set; }
    internal event Action<LauncherContextNotice>? Changed;
    internal LauncherRepositoryState State => Volatile.Read(ref state);
    internal bool AllowsWidgetStructureChanges => Mode!=LauncherOperatingMode.ProductionV2 || productionApproval?.FormatVersion==2 || nativeProfile!=null;
    internal bool IsStopping { get { lock (lifecycle) return stopping; } }
    internal static LauncherAggregateContext CreateIsolated(string registryPath, string root, ILauncherDocumentStore? store = null,
        ILauncherLegacySource? legacy = null, Func<HttpMessageHandler>? httpFactory = null,
        Action<System.Diagnostics.ProcessStartInfo>? start = null, string language = "de", bool showWindows = false)
    {
        ValidateIsolation(registryPath, root);
        if (legacy != null && legacy.Identity != new LauncherRegistryLegacySource(registryPath).Identity) throw new ArgumentException("Injected legacy source must identify the explicit isolated key.");
        var actual = store ?? new LauncherRegistryDocumentStore(registryPath);
        if (actual.Identity != new LauncherRegistryDocumentStore(registryPath).Identity) throw new ArgumentException("Injected store must identify the explicit isolated key.");
        lock (ownersLock)
        {
            if (!owners.Add(actual.Identity)) throw new InvalidOperationException("One aggregate context per store is required.");
            try { return new(registryPath, root, actual, legacy ?? new LauncherRegistryLegacySource(registryPath), httpFactory, start, language, showWindows); }
            catch { owners.Remove(actual.Identity); throw; }
        }
    }
    internal static void RequireMode(LauncherOperatingMode mode)
    { if (mode == LauncherOperatingMode.ProductionV2) throw new NotSupportedException("Explicit production approval and primary instance ownership are required."); }
    internal static void ValidateIsolation(string registryPath, string root)
    {
        if (!registryPath.StartsWith(RegistryPrefix, StringComparison.Ordinal) || !Guid.TryParseExact(registryPath[RegistryPrefix.Length..], "N", out _)) throw new ArgumentException("Explicit integration test registry required.");
        var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        const string prefix = "WallpaperControl.LauncherIntegration-";
        if (!full.StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath())) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            || !Path.GetFileName(full).StartsWith(prefix, StringComparison.Ordinal) || !Guid.TryParseExact(Path.GetFileName(full)[prefix.Length..], "N", out _)) throw new ArgumentException("Explicit temporary integration root required.");
    }
    private LauncherAggregateContext(string registryPath, string root, ILauncherDocumentStore store, ILauncherLegacySource legacy,
        Func<HttpMessageHandler>? factory, Action<System.Diagnostics.ProcessStartInfo>? start, string language, bool showWindows,
        LauncherOperatingMode mode=LauncherOperatingMode.IsolatedV2, LauncherProductionApproval? approval=null, LauncherNativeProfile? nativeProfile=null)
    {
        stoppingToken = lifetime.Token;
        Mode=mode; UsesProductionHost=mode==LauncherOperatingMode.ProductionV2;
        DesktopHost=UsesProductionHost ? new WindowsLauncherDesktopHost() : null;
        productionApproval=approval; this.nativeProfile=nativeProfile; productionLegacy=approval==null&&nativeProfile==null?null:legacy;
        RegistryPath = registryPath; Root = Path.GetFullPath(root); this.store = store; this.start = start; Language = language; ShowWindows = showWindows;
        using (var safe = new LauncherSafeDirectory(Root, true)) { }
        httpFactory = factory ?? (() => new OfflineHandler());
        Assets = new(ShortcutDirectory, IconDirectory); Backups = new(Path.Combine(Root, "Backups"), Assets);
        repository = new(store, Backups, Assets, protection,recovery:approval?.FormatVersion==2?new LauncherRecoveryJournal(Root,approval.RecoveryBinding(Root)):nativeProfile!=null?new LauncherRecoveryJournal(Root,nativeProfile.RecoveryBinding,allowNativeLineage:true):null);
        migration = new(legacy, store, Backups, Assets, Localization.Get("LauncherTitle", language), repository: repository);
        InitializeMultiRunner();
        worker = Task.Factory.StartNew(() => { foreach (var action in queue.GetConsumingEnumerable()) action(); }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }
    private Task<T> Enqueue<T>(Func<T> operation, T rejected, IDisposable? lease = null)
    {
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (lifecycle)
        {
            if (stopping) { lease?.Dispose(); return Task.FromResult(rejected); }
            queue.Add(() =>
            {
                try { completion.SetResult(operation()); }
                catch (Exception ex) { completion.SetException(ex); }
                finally { lease?.Dispose(); }
            });
        }
        return completion.Task;
    }
    internal Task<LauncherRepositoryState> InitializeAsync()
    {
        lock (lifecycle) return initialization ??= Enqueue(() =>
        {
            var loaded = repository.Load();
            if(productionApproval!=null)
            {
                try { productionApproval.VerifyState(loaded,productionLegacy!.Read(),Assets,Language,Root); }
                catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidOperationException)
                { Publish(new(LauncherLoadStatus.StorageError,loaded.Stored,[new("ProductionApprovalMismatch","$")]),new(LauncherCommitStatus.Blocked,ErrorCode:ex.GetType().Name),true); return State; }
            }
            if(nativeProfile!=null)nativeProfile.Verify(loaded,productionLegacy!.Read(),Assets,Root);
            if (loaded.Status == LauncherLoadStatus.Missing) MigrationResult = migration.Run(productionApproval?.LegacyHash);
            Publish(repository.Load(), null, true); return State;
        }, State);
    }
    internal Task<LauncherRepositoryState> RefreshAsync() => Enqueue(() => { Publish(repository.Load(), null, false); return State; }, State);
    internal Task DrainAsync() => Enqueue(() => true, false);
    private void Publish(LauncherRepositoryState snapshot, LauncherCommitResult? result, bool initializing = false)
    {
        foreach(var previous in state.GetDocument()?.Widgets??[])
            if(snapshot.GetDocument()?.Widgets.FirstOrDefault(w=>w.Id==previous.Id) is not { } current||current.Enabled!=previous.Enabled)widgetGenerations.AddOrUpdate(previous.Id,1,(_,old)=>checked(old+1));
        Volatile.Write(ref state, snapshot); LastResult = result;
        MultiRunner.CancelMissingWidgets(snapshot.GetDocument()?.Widgets.Select(w=>w.Id)??[]);
        if(snapshot.GetDocument() is {} confirmedDocument)MultiRunner.RetainHistory(confirmedDocument);
        if(snapshot.Status==LauncherLoadStatus.Valid)lock(previewLock)foreach(var id in previews.Keys.ToArray())
            if(!snapshot.GetDocument()!.Widgets.Any(w=>w.Id==id))CancelPresentation(id);
        string? key = result != null && !result.Confirmed && result.ErrorCode is not ("SupersededAsset" or "PreviewCanceled") ? ErrorKey(result) : null;
        if (!initializing && snapshot.Status != LauncherLoadStatus.Valid) key ??= "LauncherV2Blocked";
        if (!initializing && snapshot.Status == LauncherLoadStatus.Valid && snapshot.GetDocument()!.Widgets.Any(w=>!CanPresentWidget(w))) key ??= "LauncherV2UnsupportedView";
        if (initializing)
        {
            if (snapshot.Status != LauncherLoadStatus.Valid) key = MigrationResult?.Outcome is LauncherMigrationOutcome.SourceArchivedAndBlocked or LauncherMigrationOutcome.SourceConflict or LauncherMigrationOutcome.SourceReadFailed or LauncherMigrationOutcome.BackupFailed or LauncherMigrationOutcome.InitializationFailed or LauncherMigrationOutcome.Indeterminate
                ? "LauncherV2MigrationBlocked" : snapshot.Status == LauncherLoadStatus.Missing ? "LauncherV2Missing" : "LauncherV2Blocked";
            else if (snapshot.GetDocument()!.Widgets.Any(w=>!CanPresentWidget(w))) key = "LauncherV2UnsupportedView";
            else if (MigrationResult?.Plan is { } plan && (plan.RepairedCount > 0 || plan.ArchivedCount > 0)) key = "LauncherV2MigrationInfo";
        }
        var notice = new LauncherContextNotice(Interlocked.Increment(ref sequence), result, key);
        foreach (var handler in Changed?.GetInvocationList() ?? []) try { ((Action<LauncherContextNotice>)handler)(notice); } catch { /* Subscriber failure cannot roll back confirmed state. */ }
    }
    internal static string ErrorKey(LauncherCommitResult result) => (result.ErrorCode?.StartsWith("LauncherRecovery",StringComparison.Ordinal)==true||result.ErrorCode is "LauncherConversionRunning" or "LauncherDragRunning")?result.ErrorCode:result.Status switch
    {
        LauncherCommitStatus.Conflict or LauncherCommitStatus.OperationFailed => "LauncherV2Conflict",
        LauncherCommitStatus.BackupFailed => "LauncherV2BackupFailed",
        LauncherCommitStatus.Indeterminate or LauncherCommitStatus.Blocked => "LauncherV2Blocked",
        LauncherCommitStatus.Invalid or LauncherCommitStatus.SerializationFailed => "LauncherV2Invalid",
        _ => "LauncherV2WriteFailed"
    };
    internal static bool CanPresent(LauncherRepositoryState snapshot)
    {
        var document = snapshot.GetDocument(); if (document?.Widgets.Count != 1) return false;
        var w = document.Widgets[0];
        return w.Presentation.LegacyLayout && w.Presentation.ShowTitle && w.Presentation.IconSize == 32
            && w.Presentation.Columns is >= 2 and <= 6 && w.Presentation.MaximumHeight is >= 300 and <= 1400
            && w.Root.Items.All(i => i is SingleLauncherItem);
    }
    internal static bool CanPresentWidget(LauncherWidgetSettings w) => (w.Presentation.LegacyLayout || w.Geometry.Width is >=180 and <=2400 && w.Geometry.Height is >=120 and <=1400) && w.Presentation.IconSize is 24 or 32 or 48 or 64
        && w.Presentation.Columns is >= 2 and <= 6 && w.Presentation.MaximumHeight is >= 300 and <= 1400 && SupportedContainer(w.Root);
    private static bool SupportedContainer(LauncherContainer c)=>c.Items.All(i=>i is SingleLauncherItem||i is MultiLauncherItem||i is FolderLauncherItem f&&SupportedContainer(f.Content));
    internal IReadOnlyList<LauncherWidgetSettings> Widgets => State.GetDocument()?.Widgets ?? [];
    // Compatibility facade: old single-view callers never flatten a multi-widget document.
    internal LauncherSettings Project() => CanPresent(State) ? ProjectWidget(State.GetDocument()!.Widgets[0].Id) : BlockedProjection(Guid.Empty);
    private LauncherSettings BlockedProjection(Guid id) => new() { Binding=new(this,id,State.Version,false) };
    internal LauncherSettings ProjectWidget(Guid id)
    {
        var snapshot=State; var w=snapshot.GetDocument()?.Widgets.FirstOrDefault(w=>w.Id==id);
        if(w==null||!CanPresentWidget(w))return BlockedProjection(id);
        var settings = new LauncherSettings { DisplayTitle=w.Name, ShowTitle=w.Presentation.ShowTitle, IconSize=(int)w.Presentation.IconSize, LegacyLayout=w.Presentation.LegacyLayout, LogicalSize=new((int)w.Geometry.Width,(int)w.Geometry.Height), Enabled=w.Enabled,Locked=w.Locked,Style=w.Presentation.Style,
            ShowNames=w.Presentation.ShowNames,Columns=w.Presentation.Columns,MaximumHeight=(int)w.Presentation.MaximumHeight,
            Location=new((int)w.Geometry.X,(int)w.Geometry.Y),Entries=w.Root.Items.OfType<SingleLauncherItem>().Select(ToEntry).ToList(),
            Binding=new(this,w.Id,snapshot.Version,!IsStopping) };
        ApplyOverlay(w.Id,settings);return settings;
    }
    internal static LauncherEntry ToEntry(SingleLauncherItem item) => new(item.Id, item.Name, item.LaunchTarget.Target, item.LaunchTarget.Arguments,
        item.LaunchTarget.ManagedShortcut, item.CustomIcon ?? item.LaunchTarget.CustomIcon, item.LaunchTarget.Favicon, item.LaunchTarget.FaviconFor);
    internal Task<LauncherResourceProof> InspectResourcesAsync() => Enqueue(() => repository.InspectResources(), new(false, new HashSet<string>()));
    internal IDisposable HoldPaths(IEnumerable<string?> paths, bool unknown = false) => protection.HoldPaths(paths, unknown);
    internal void Retain(IEnumerable<string?> paths) { lock (retained) retained.Add(HoldPaths(paths)); }
    internal void RequireSyntheticFile(string path)
    { if (Mode==LauncherOperatingMode.IsolatedV2 && !Path.GetFullPath(path).StartsWith(Path.TrimEndingDirectorySeparator(Root) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new IOException("Isolated imports must remain inside their fixture root."); }
    internal LauncherWebsiteIcons CreateIconStore() => Mode==LauncherOperatingMode.ProductionV2
        ? new(IconDirectory,retainFiles:true) // Preserve the existing User-Agent and controlled 403 fallback.
        : new(IconDirectory, new HttpClient(httpFactory()) { Timeout = Timeout.InfiniteTimeSpan }, retainFiles: true);
    internal LauncherDraftSession CreateDraft() => IsStopping ? throw new ObjectDisposedException(nameof(LauncherAggregateContext)) : new(this);
    internal System.Diagnostics.ProcessStartInfo StartInfo(Guid id, bool parent = false)
    {
        var found = Find(State.GetDocument(), id)?.Item ?? throw new InvalidOperationException("Missing launcher item.");
        var info = LauncherTargets.StartInfo(ToEntry(found), parent);
        if (!parent && found.LaunchTarget.Kind == LauncherLaunchTargetKind.Program && found.LaunchTarget.WorkingDirectory != null) info.WorkingDirectory = found.LaunchTarget.WorkingDirectory;
        return info;
    }
    internal void Start(Guid id, bool parent = false)
    { if (start == null) throw new InvalidOperationException("Isolated start adapter required."); start(StartInfo(id, parent)); }
    internal Task StopAsync()
    {
        lock (lifecycle)
        {
            if (stopTask != null) return stopTask;
            stopping = true; lifetime.Cancel();
            return stopTask = FinishAsync();
        }
    }
    private async Task FinishAsync()
    {
        await MultiRunner.StopAsync().ConfigureAwait(false);
        Task[] pending; lock (jobs) pending = jobs.ToArray();
        try { await Task.WhenAll(pending).ConfigureAwait(false); } catch { }
        queue.CompleteAdding(); await worker.ConfigureAwait(false);
        repository.Dispose();
        lock (retained) { foreach (var lease in retained) lease.Dispose(); retained.Clear(); }
        CancelPresentation();
        lock (ownersLock) owners.Remove(store.Identity);
        lifetime.Dispose(); queue.Dispose(); assetSlots.Dispose();
    }
    public void Dispose() { StopAsync(); }
    private sealed class OfflineHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("") });
    }
}
