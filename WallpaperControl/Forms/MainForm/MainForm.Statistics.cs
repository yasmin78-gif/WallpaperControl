namespace WallpaperControl;

// An explicit internal fixture; no command-line option or global profile override.
internal sealed record MainFormStatisticsIsolation(string Root, WallpaperStatistics Statistics,
    Func<string?> CurrentWallpaper, Action<MainForm>? Initialized = null, Action<string>? Warning = null)
{
    internal void Validate(WidgetManager widgets)
    {
        LauncherAggregateContext.ValidateIsolation(widgets.SettingsRegistryPath, Root);
        string prefix = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Root)) + Path.DirectorySeparatorChar;
        if (!Path.GetFullPath(Statistics.StoragePath).StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Statistics fixture must use its isolated root.");
    }
}

public partial class MainForm
{
    private readonly MainFormStatisticsIsolation? statisticsIsolation;
    private bool statisticsWarningShown;

    private void StatisticsPersistenceFailed()
    {
        // Early load failures are presented after construction, never as an empty successful load.
        if (!windowsSessionEnding && !statisticsWarningShown && IsHandleCreated && !IsDisposed)
            BeginInvoke(() => ShowStatisticsFailureIfNeeded());
    }

    private void ShowStatisticsFailureIfNeeded()
    {
        if (windowsSessionEnding) return;
        bool failed = !statistics.CanWrite || statistics.LastSaveSucceeded == false;
        if (statisticsWarningShown || !failed && statistics.LoadState != StatisticsLoadState.Backup) return;
        statisticsWarningShown = true;
        string message = Localization.Get(failed ? "StatisticsPersistenceUnavailable" : "StatisticsBackupLoaded");
        if (statisticsIsolation != null) { statisticsIsolation.Warning?.Invoke(message); return; }
        MessageBox.Show(this, message, Localization.Get("StatisticsTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
