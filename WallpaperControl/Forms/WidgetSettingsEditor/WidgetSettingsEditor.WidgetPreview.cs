using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WallpaperControl
{
    // Widget editor WidgetPreview members.
    internal sealed partial class WidgetSettingsEditor
    {
        /// <summary>
        /// Clones the initial widget settings, applies the dialog values, and publishes a live preview.
        /// </summary>
        private void NotifyWidgetPreviewChanged()
        {
            if (!loadingControls && widgetPreviewChanged != null)
                {
                    WidgetSettings value = ReadWidgetSettings(applySaveDefaults: false);
                    value.Web.Url = appliedWebUrl;
                    widgetPreviewChanged(value);
                }
        }
        /// <summary>
        /// Reads editable widget values into a clone, preserving positions and unexposed settings.
        /// </summary>
        /// <param name="applySaveDefaults">True to apply save-only defaults; false to retain live-preview values.</param>
        /// <returns>A settings snapshot built from the controls, optionally applying save-time defaults.</returns>
        internal WidgetSettings ReadWidgetSettings(bool applySaveDefaults)
        {
            WidgetSettings preview = initialWidgetSettings.Clone();
            preview.Visitor = ReadVisitorControls();
            preview.PowerWidgets = ReadPowerControls();
            preview.EmailWatcher=ReadEmailControls();
            if(initialWidgetSettings.LauncherContext is { } launcherContext)preview.Launcher=launcherContext.ProjectWidget(launcherSelection);
            if(initialWidgetSettings.LauncherContext!=null) {preview.Launcher.DisplayTitle=launcherTitle.Text;preview.Launcher.ShowTitle=launcherShowTitle.Checked;preview.Launcher.IconSize=launcherIconSize.SelectedItem is int size?size:32;preview.Launcher.LegacyLayout=launcherAutoLayout.Checked;if(!launcherAutoLayout.Checked)preview.Launcher.LogicalSize=new((int)launcherWidth.Value,(int)launcherFixedHeight.Value);}
            else preview.Launcher.Enabled=launcherEnabled.Checked; preview.Launcher.Locked=launcherLocked.Checked; preview.Launcher.Style=(SystemWidgetStyle)Math.Max(0,launcherStyle.SelectedIndex); preview.Launcher.ShowNames=launcherNames.Checked; preview.Launcher.Columns=(int)launcherColumns.Value; preview.Launcher.MaximumHeight=(int)launcherHeight.Value; preview.Launcher.Entries=initialWidgetSettings.LauncherContext?.ProjectWidget(launcherSelection).Entries??launcherRead?.Invoke()??launcherEntries.ToList();
            preview.Clipboard.Enabled = clipboardEnabled.Checked; preview.Clipboard.Locked = clipboardLocked.Checked; preview.Clipboard.Style = (SystemWidgetStyle)Math.Max(0,clipboardStyle.SelectedIndex); preview.Clipboard.Capacity = clipboardCapacity.SelectedItem is int count ? count : 10; preview.Clipboard.MaximumHeight = (int)clipboardHeight.Value;
            preview.Clipboard.CaptureScreenshots=clipboardCaptureScreenshots.Checked; preview.Clipboard.KeepScreenshots=clipboardKeepScreenshots.Checked;
            preview.Clipboard.ScreenshotCapacity=clipboardScreenshotCapacity.SelectedItem is int imageCount?imageCount:20;
            preview.Clipboard.ScreenshotLifetimeHours=ClipboardWidgetSettings.ScreenshotLifetimes[Math.Max(0,clipboardScreenshotLifetime.SelectedIndex)];
            preview.NowPlaying.Enabled = nowPlayingEnabled.Checked; preview.NowPlaying.Locked = nowPlayingLocked.Checked; preview.NowPlaying.HideEmpty = nowPlayingHideEmpty.Checked; preview.NowPlaying.WheelVolume = nowPlayingWheel.Checked; preview.NowPlaying.Style = (SystemWidgetStyle)Math.Max(0, nowPlayingStyle.SelectedIndex);
            preview.PriceWatch.Enabled = priceWatchEnabled.Checked;
            preview.PriceWatch.Locked = priceWatchLocked.Checked;
            preview.PriceWatch.DetailSizeLocked = priceWatchDetailSizeLocked.Checked;
            preview.PriceWatch.ShopIds = PriceWatchShops.Normalize(initialWidgetSettings.PriceWatch.ShopIds
                .Concat(PriceWatchShops.Supported.Select(shop => shop.Id))
                .Where(id => priceWatchShops.TryGetValue(id, out var check) && check.Checked));
            preview.PriceWatch.Live = priceWatchLive.Checked;
            preview.PriceWatch.AutomaticMonitoring = priceWatchAutomatic.Checked;
            preview.PriceWatch.PriceNotifications = priceWatchNotifications.Checked;
            preview.PriceWatch.Style = (SystemWidgetStyle)Math.Max(0, priceWatchStyle.SelectedIndex);
            preview.Feed.Enabled = feedEnabled.Checked; preview.Feed.Locked = feedLocked.Checked; preview.Feed.Style = (SystemWidgetStyle)Math.Max(0, feedStyle.SelectedIndex); preview.Feed.MaximumHeight = (int)feedHeight.Value;
            preview.PackageStatusNotifications = packageNotifications.Checked;
            ReadWebControls(preview.Web);
            preview.TwitchEnabled = twitchEnabled.Checked; preview.TwitchLocked = twitchLocked.Checked;
            preview.TwitchStyle = (SystemWidgetStyle)Math.Max(0, twitchStyle.SelectedIndex); preview.TwitchMaximumHeight = (int)twitchMaximum.Value;
            preview.TwitchRefreshMinutes = TwitchIntervalMinutes;
            preview.TwitchLiveNotifications = twitchNotifications.Checked;
            preview.PackageEnabled = packageEnabled.Checked; preview.PackageLocked = packageLocked.Checked; preview.PackageMaximumHeight = (int)packageMaximum.Value;
            preview.PackageStyle = (SystemWidgetStyle)Math.Max(0, packageStyle.SelectedIndex);
            preview.PackageAutomaticRefresh = packageAutomatic.Checked; preview.PackageRefreshMinutes = PackageIntervalMinutes;
            preview.PinnedComposerEnabled = pinnedComposerEnabled.Checked;
            preview.PinnedComposerLocked = pinnedComposerLocked.Checked;
            preview.PinnedComposerStyle = (SystemWidgetStyle)Math.Max(0, pinnedComposerStyle.SelectedIndex);
            preview.NotesEnabled = notesEnabled.Checked;
            preview.NotesLocked = notesLocked.Checked;
            preview.NotesMaximumHeight = (int)notesMaximumHeight.Value;
            preview.NotesStyle = (SystemWidgetStyle)Math.Max(0, notesStyle.SelectedIndex);
            preview.WallpaperInfoFontSize = (int)wallpaperInfoFontSize.Value;
            preview.ClockEnabled = clockEnabledCheckBox.Checked;
            preview.ClockLocked = clockLockedCheckBox.Checked;
            preview.ClockSize = (int)clockSizeNumeric.Value;
            preview.ClockShowSeconds = clockSecondsCheckBox.Checked;
            preview.ClockStyle = GetSelectedClockStyle();
            preview.ClockLanguageCode = previewLanguageCode;
            preview.WallpaperInfoEnabled = wallpaperInfoEnabled.Checked;
            preview.WallpaperInfoLocked = wallpaperInfoLocked.Checked;
            preview.WallpaperInfoShowAdvanced = wallpaperInfoAdvanced.Checked;
            preview.WallpaperInfoShowExtension = wallpaperInfoExtension.Checked;
            preview.WallpaperInfoHiddenSuffix = applySaveDefaults ? wallpaperInfoSuffix.Text.Trim() : wallpaperInfoSuffix.Text;
            preview.WallpaperInfoStyle = GetWallpaperInfoStyle();
            preview.NextEnabled = nextWidgetEnabledCheckBox.Checked;
            preview.NextLocked = nextWidgetLockedCheckBox.Checked;
            preview.NextStyle = GetSelectedNextStyle();
            preview.SystemEnabled = systemWidgetEnabledCheckBox.Checked;
            preview.SystemLocked = systemWidgetLockedCheckBox.Checked;
            preview.SystemRefreshSeconds = GetSystemRefreshSeconds();
            preview.SystemStyle = GetSelectedSystemStyle();
            preview.SystemShowCpu = systemShowCpuCheckBox.Checked;
            preview.SystemShowRam = systemShowRamCheckBox.Checked;
            preview.SystemShowGpu = systemShowGpuCheckBox.Checked;
            preview.SystemShowVram = systemShowVramCheckBox.Checked;
            preview.SystemShowNetwork = systemShowNetworkCheckBox.Checked;
            preview.SystemShowDrives = systemShowDrivesCheckBox.Checked;
            preview.SystemSelectedDrives = SystemDriveSelection.Normalize(selectedSystemDrives); preview.SystemDriveWarningPercent = (int)systemDriveWarning.Value;
            preview.WeatherEnabled = weatherWidgetEnabledCheckBox.Checked;
            preview.WeatherLocked = weatherWidgetLockedCheckBox.Checked;
            preview.WeatherRefreshMinutes = GetWeatherRefreshMinutes();
            preview.WeatherStyle = GetSelectedWeatherStyle();
            // Live previews retain an empty location; saving uses the historical default.
            preview.WeatherLocationName = applySaveDefaults && string.IsNullOrWhiteSpace(weatherLocationTextBox.Text)
                ? "Karlsruhe"
                : weatherLocationTextBox.Text.Trim();
            preview.WeatherShowForecast = weatherShowForecastCheckBox.Checked;
            preview.CalendarEnabled = calendarWidgetEnabledCheckBox.Checked;
            preview.CalendarLocked = calendarWidgetLockedCheckBox.Checked;
            preview.CalendarStyle = GetSelectedCalendarStyle();
            preview.CalendarMaximumHeight = (int)calendarMaximumHeightNumeric.Value;
            preview.CalendarMaxEntries = GetCalendarMaxEntries();
            preview.CalendarShowLocation = calendarShowLocationCheckBox.Checked;
            preview.CalendarRefreshMinutes = GetCalendarRefreshMinutes();
            preview.CalendarSources = new(calendarSources);

            return preview;
        }

    }
}
