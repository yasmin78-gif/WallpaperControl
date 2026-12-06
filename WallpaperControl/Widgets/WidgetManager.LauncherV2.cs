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
    private readonly Dictionary<Guid,LauncherWidgetForm> launcherWindows=[];
    private readonly Dictionary<Guid,string> launcherRendered=[];
    private Guid selectedLauncherId;
    internal Func<LauncherWidgetSettings,bool>? ConfirmLauncherRemovalForChecks;
    internal Action<Guid>? LauncherSelectionRequested {get;set;}
    internal Guid SelectedLauncherWidgetId => launcherContext?.Widgets.Any(w=>w.Id==selectedLauncherId)==true ? selectedLauncherId : launcherContext?.Widgets.FirstOrDefault()?.Id ?? Guid.Empty;
    internal LauncherSettings CurrentLauncherProjection => launcherContext?.ProjectWidget(SelectedLauncherWidgetId) ?? settings.Launcher.Clone();
    internal IReadOnlyDictionary<Guid,LauncherWidgetForm> LauncherWindowsForChecks => launcherWindows;
    internal LauncherWidgetForm? LauncherFormForChecks => launcherContext==null?launcherWidget:launcherWindows.GetValueOrDefault(SelectedLauncherWidgetId);
    internal void SelectLauncherWidget(Guid id) { if(launcherContext?.Widgets.Any(w=>w.Id==id)!=true)return; selectedLauncherId=id;settings.Launcher=CurrentLauncherProjection; if(previewMode)launcherContext.BeginPresentation(id); }
    private void ForEachLauncher(Action<LauncherWidgetForm> apply) { if(launcherContext==null) { if(launcherWidget!=null)apply(launcherWidget); } else foreach(var window in launcherWindows.Values.ToArray())apply(window); }
    private bool IsLauncherWindow(Form window)=>ReferenceEquals(window,launcherWidget)||launcherWindows.Values.Any(w=>ReferenceEquals(w,window));
    private Point LauncherWindowLocation(Form window)
    {
        var id=launcherWindows.FirstOrDefault(p=>ReferenceEquals(p.Value,window)).Key;var projection=launcherContext?.ProjectWidget(id)??settings.Launcher;
        return projection.LegacyLayout?projection.Location:LauncherAppearance.VisibleLocation(projection.Location,window.Size,Screen.FromPoint(projection.Location).WorkingArea);
    }
    private void CloseLauncherWindow(Guid id) { if(launcherWindows.Remove(id,out var window)) { window.Close();window.Dispose(); } launcherRendered.Remove(id); }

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
        else LauncherDialogs.Message(LauncherDialogs.OwnerFor(launcherContext,LauncherFormForChecks),message, Localization.Get("LauncherTitle", settings.ClockLanguageCode), MessageBoxButtons.OK, MessageBoxIcon.Warning,binding:LauncherDialogs.BindingFor(launcherContext));
    }
    private void LauncherContextChanged(LauncherContextNotice notice)
    {
        if (launcherManagerDisposed || launcherMarshal?.IsHandleCreated != true) return;
        try { launcherMarshal.BeginInvoke((Action)(() =>
        {
            if (launcherManagerDisposed || notice.Sequence <= launcherNoticeSequence) return;
            launcherNoticeSequence = notice.Sequence;
            settings.Launcher = CurrentLauncherProjection; ApplyV2Launcher(false); LauncherEntriesChanged?.Invoke();
            if (notice.MessageKey != null) launcherContext!.Report(notice.MessageKey, settings.ClockLanguageCode);
        })); } catch (InvalidOperationException) { }
    }
    private async Task StartLauncherAsync()
    {
        await launcherContext!.InitializeAsync();
        if (launcherManagerDisposed) return;
        settings.Launcher = CurrentLauncherProjection;
        if(launcherContext.UsesProductionHost)
        { previewMode=false; visitorWidgetsStarted=true; ApplyVisualState(settings,true); UpdateVisitorWidget(); }
        else ApplyV2Launcher(true);
        LauncherEntriesChanged?.Invoke();
    }
    private void ApplyV2Launcher(bool restoreLocations)
    {
        if(launcherManagerDisposed)return;
        var context=launcherContext!; var widgets=context.Widgets;
        var visible=widgets.Select(w=>context.ProjectWidget(w.Id)).Where(p=>p.Enabled&&p.Binding?.Editable==true).ToArray();
        foreach(var id in launcherWindows.Keys.Except(visible.Select(p=>p.Binding!.WidgetId)).ToArray())CloseLauncherWindow(id);
        foreach(var projected in visible)
        {
            Guid id=projected.Binding!.WidgetId;
            string fingerprint=System.Text.Json.JsonSerializer.Serialize(new { projected.Enabled,projected.Locked,projected.Style,projected.ShowNames,projected.Columns,projected.MaximumHeight,projected.Location,projected.DisplayTitle,projected.ShowTitle,projected.IconSize,projected.LegacyLayout,projected.LogicalSize,projected.Entries,Tree=widgets.First(w=>w.Id==id).Root,Language=settings.ClockLanguageCode });
            if(!launcherWindows.TryGetValue(id,out var window)||window.IsDisposed)
            {
                window=new(projected,settings.ClockLanguageCode,point=>
                {
                    var binding=context.ProjectWidget(id).Binding!;
                    context.ObserveUiOperation(context.PositionAsync(id,binding.Version,point),settings.ClockLanguageCode);
                },SaveLauncherEntries,()=>ShowLauncherManagerFor(id,launcherWindows.GetValueOrDefault(id)?.ManagerContainerId),(size,was,wasLegacy)=>
                {
                    var current=context.ProjectWidget(id);var confirmed=context.Widgets.FirstOrDefault(w=>w.Id==id);if(confirmed==null)return;
                    if(previewMode) {current.LegacyLayout=false;current.LogicalSize=size;context.Preview(current);ApplyV2Launcher(false);LauncherEntriesChanged?.Invoke();}
                    else
                    {
                        async Task<LauncherCommitResult> Resize()
                        {
                            var result=await context.ResizeWidgetAsync(id,current.Binding!.Version,was,wasLegacy,size);
                            if(!launcherManagerDisposed) {launcherRendered.Remove(id);ApplyV2Launcher(false);}
                            return result;
                        }
                        context.ObserveUiOperation(Resize(),settings.ClockLanguageCode);
                    }
                });
                if(context.AllowsWidgetStructureChanges)window.DuplicateWidget=()=>
                {
                    async Task<LauncherCommitResult> Duplicate()
                    {
                        var result=await context.DuplicateWidgetAsync(id,context.State.Version,Screen.FromControl(window).WorkingArea,window.DeviceDpi);
                        if(!launcherManagerDisposed&&result.Confirmed) {SelectLauncherWidget(result.CreatedWidgetId!.Value);LauncherSelectionRequested?.Invoke(result.CreatedWidgetId!.Value);LauncherEntriesChanged?.Invoke();}
                        return result;
                    }
                    context.ObserveUiOperation(Duplicate(),settings.ClockLanguageCode);
                };
                if(context.AllowsWidgetStructureChanges)window.RemoveWidget=()=>
                {
                    var widget=context.Widgets.FirstOrDefault(w=>w.Id==id);if(widget==null)return;
                    var version=context.State.Version;var expected=LauncherAggregateContext.WidgetFingerprint(widget);
                    bool confirmed=context.Mode==LauncherOperatingMode.IsolatedV2&&ConfirmLauncherRemovalForChecks!=null
                        ? ConfirmLauncherRemovalForChecks(widget)
                        : LauncherDialogs.Message(window,string.Format(Localization.Get("LauncherInstanceRemoveConfirm",settings.ClockLanguageCode),widget.Name),Localization.Get("LauncherTitle",settings.ClockLanguageCode),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
                    if(confirmed)context.ObserveUiOperation(context.RemoveWidgetAsync(id,version,expected),settings.ClockLanguageCode);
                };
                launcherWindows[id]=window;window.Location=projected.Location;
                window.SetActivitySuspended(activitySuspended);window.SetPowerSuspended(packagePowerSuspended);
                if(context.DesktopHost is { } desktop)
                {
                    RegisterDesktopWidget(window);desktop.Show(window);
                    if(!desktop.Attach(window,projected.LegacyLayout?projected.Location:LauncherAppearance.VisibleLocation(projected.Location,window.Size,Screen.FromPoint(projected.Location).WorkingArea))) {window.Hide();LauncherFeedback(Localization.Get("LauncherV2DesktopFailed",settings.ClockLanguageCode));}
                }
                else if(context.ShowWindows)window.Show();
            }
            else if(restoreLocations||launcherRendered.GetValueOrDefault(id)!=fingerprint)
            {
                window.Apply(projected,settings.ClockLanguageCode);
                window.Location=!projected.LegacyLayout?LauncherAppearance.VisibleLocation(projected.Location,window.Size,Screen.FromPoint(projected.Location).WorkingArea):context.UsesProductionHost?WidgetSettings.EnsureVisible(projected.Location,window.Size):projected.Location;
                if(context.DesktopHost is { } desktop&&!desktop.Keep(window)) {desktop.Show(window);if(!desktop.Attach(window,projected.LegacyLayout?projected.Location:LauncherAppearance.VisibleLocation(projected.Location,window.Size,Screen.FromPoint(projected.Location).WorkingArea)))window.Hide();}
            }
            launcherRendered[id]=fingerprint;if(previewMode)context.DesktopHost?.Interact(window);
        }
        settings.Launcher=CurrentLauncherProjection;
        if(widgets.Any(w=>w.Root.Items.OfType<SingleLauncherItem>().Any(e=>LauncherTargets.IsWebsite(e.LaunchTarget.Target))))
        {
            if(launcherFaviconRetryTimer==null) {launcherFaviconRetryTimer=new() {Interval=60_000};launcherFaviconRetryTimer.Tick+=(_,_)=>context.QueueMissingFavicons();}
            launcherFaviconRetryTimer.Start();
        }
        else launcherFaviconRetryTimer?.Stop();
        context.QueueMissingFavicons();
    }
    internal async Task<bool> CommitPreviewAsync(WidgetSettings value)
    {
        if (launcherContext == null) { long before = SettingsPersistence.FailureRevision; CommitPreview(value); return before == SettingsPersistence.FailureRevision; }
        if(value.Launcher.Binding?.Editable==true&&!LauncherAppearance.ValidTitle(value.Launcher.DisplayTitle)) {launcherContext.Report("LauncherInvalidTitle",settings.ClockLanguageCode);return false;}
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
