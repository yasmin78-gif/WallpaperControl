namespace WallpaperControl;
internal sealed partial class WidgetManager
{
    private readonly LauncherAggregateContext? launcherContext;
    private Control? launcherMarshal;
    private bool launcherManagerDisposed;
    private long launcherNoticeSequence;
    private Task? launcherStartTask;
    internal LauncherAggregateContext? LauncherContext => launcherContext;
    internal Action<string>? LauncherMessageSink { get; set; }
    internal Task LauncherReady => launcherStartTask ?? Task.CompletedTask;
    internal LauncherWidgetForm? LauncherFormForChecks => launcherWidget;
    private void ConnectLauncherContext()
    {
        if (launcherContext == null) return;
        if (launcherContext.UiHostAttached) throw new InvalidOperationException("One launcher UI host per aggregate context is required.");
        launcherContext.UiHostAttached = true;
        launcherMarshal = new Control(); _ = launcherMarshal.Handle;
        launcherContext.Feedback = LauncherFeedback;
        launcherContext.Changed += LauncherContextChanged;
    }
    private void LauncherFeedback(string message)
    {
        if (launcherManagerDisposed) return;
        if (LauncherMessageSink != null) LauncherMessageSink(message);
        else MessageBox.Show(message, Localization.Get("LauncherTitle", settings.ClockLanguageCode), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    private void LauncherContextChanged(LauncherContextNotice notice)
    {
        if (launcherManagerDisposed || launcherMarshal?.IsHandleCreated != true) return;
        try { launcherMarshal.BeginInvoke((Action)(() =>
        {
            if (launcherManagerDisposed || notice.Sequence <= launcherNoticeSequence) return;
            launcherNoticeSequence = notice.Sequence;
            settings.Launcher = launcherContext!.Project(); ApplyV2Launcher(false); LauncherEntriesChanged?.Invoke();
            if (notice.MessageKey != null) launcherContext.Report(notice.MessageKey, settings.ClockLanguageCode);
        })); } catch (InvalidOperationException) { }
    }
    private async Task StartLauncherAsync()
    {
        await launcherContext!.InitializeAsync();
        if (launcherManagerDisposed) return;
        settings.Launcher = launcherContext.Project();
        if(launcherContext.UsesProductionHost)
        { previewMode=false; visitorWidgetsStarted=true; ApplyVisualState(settings,true); UpdateVisitorWidget(); }
        else ApplyV2Launcher(true);
        LauncherEntriesChanged?.Invoke();
    }
    private void ApplyV2Launcher(bool restoreLocations)
    {
        if (launcherManagerDisposed) return;
        var projected = launcherContext!.Project(); settings.Launcher = projected;
        if (!projected.Enabled || projected.Binding?.Editable != true) { DisposeLauncher(); return; }
        if (launcherWidget == null || launcherWidget.IsDisposed)
        {
            launcherWidget = new(projected, settings.ClockLanguageCode, point =>
            {
                var binding = launcherContext.Project().Binding!;
                launcherContext.ObserveUiOperation(launcherContext.PositionAsync(binding.WidgetId, binding.Version, point), settings.ClockLanguageCode);
            }, SaveLauncherEntries, ShowLauncherManager);
            launcherWidget.Location = projected.Location;
            launcherWidget.SetActivitySuspended(activitySuspended); launcherWidget.SetPowerSuspended(packagePowerSuspended);
            if (launcherContext.DesktopHost is { } desktop)
            {
                RegisterDesktopWidget(launcherWidget); desktop.Show(launcherWidget);
                if(!desktop.Attach(launcherWidget,projected.Location)) { launcherWidget.Hide(); LauncherFeedback(Localization.Get("LauncherV2DesktopFailed",settings.ClockLanguageCode)); }
            }
            else if (launcherContext.ShowWindows) launcherWidget.Show(); // Isolated top-level window.
        }
        else
        {
            launcherWidget.Apply(projected, settings.ClockLanguageCode);
            if (restoreLocations || !previewMode) launcherWidget.Location = launcherContext.UsesProductionHost ? WidgetSettings.EnsureVisible(projected.Location,launcherWidget.Size) : projected.Location;
            if(launcherContext.DesktopHost is { } desktop && !desktop.Keep(launcherWidget))
                { desktop.Show(launcherWidget); if(!desktop.Attach(launcherWidget,projected.Location))launcherWidget.Hide(); }
        }
        if(previewMode)launcherContext.DesktopHost?.Interact(launcherWidget);
        if (projected.Entries.Any(e=>LauncherTargets.IsWebsite(e.Target)))
        {
            if(launcherFaviconRetryTimer==null) { launcherFaviconRetryTimer=new() { Interval=60_000 }; launcherFaviconRetryTimer.Tick+=(_,_)=>launcherContext.QueueMissingFavicons(); }
            launcherFaviconRetryTimer.Start();
        }
        else launcherFaviconRetryTimer?.Stop();
        launcherContext.QueueMissingFavicons();
    }
    internal async Task<bool> CommitPreviewAsync(WidgetSettings value)
    {
        if (launcherContext == null) { long before = SettingsPersistence.FailureRevision; CommitPreview(value); return before == SettingsPersistence.FailureRevision; }
        launcherContext.Preview(value.Launcher);
        var result = await launcherContext.CommitPresentationAsync();
        if (launcherManagerDisposed) return false;
        if (!result.Confirmed) return false; // Ordered context notice owns the error message.
        long persistenceBefore = SettingsPersistence.FailureRevision;
        CommitPreviewCore(value); return persistenceBefore == SettingsPersistence.FailureRevision;
    }
    internal Task StopLauncherAsync() => launcherContext?.StopAsync() ?? Task.CompletedTask;
    private void DisconnectLauncherContext()
    {
        launcherManagerDisposed = true;
        if (launcherContext != null) { launcherContext.Changed -= LauncherContextChanged; launcherContext.Feedback = null; launcherContext.UiHostAttached = false; launcherContext.Dispose(); }
        launcherMarshal?.Dispose(); launcherMarshal = null;
    }
}
