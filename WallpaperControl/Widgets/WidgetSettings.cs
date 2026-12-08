using Microsoft.Win32;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WallpaperControl
{
    internal sealed class WidgetSettings
    {
        internal const string RegistryPath = @"Software\WallpaperControl";
        private bool loadFailed;
        internal LauncherAggregateContext? LauncherContext { get; set; }
        public bool PinnedComposerEnabled { get; set; }
        public bool PinnedComposerLocked { get; set; }
        public SystemWidgetStyle PinnedComposerStyle { get; set; } = SystemWidgetStyle.Minimal;
        public Point PinnedComposerLocation { get; set; } = new(420, 540);
        public List<PinnedNoteEntry> PinnedNotes { get; set; } = new();
        public WebWidgetSettings Web { get; set; } = new();
        public NotificationSoundKind NotificationSound { get; set; } = NotificationSoundKind.Chime;
        public NotificationSoundPreferences NotificationTones { get; set; } = new();
        public PriceWatchWidgetSettings PriceWatch { get; set; } = new();
        public FeedWidgetSettings Feed { get; set; } = new();
        public NowPlayingSettings NowPlaying { get; set; } = new();
        public ClipboardWidgetSettings Clipboard { get; set; } = new();
        public LauncherSettings Launcher { get; set; } = new();
        public EmailWatcherSettings EmailWatcher { get; set; } = new();
        public bool PackageStatusNotifications { get; set; }

        public bool TwitchEnabled { get; set; }
        public bool TwitchLocked { get; set; }
        public bool TwitchLiveNotifications { get; set; }
        public SystemWidgetStyle TwitchStyle { get; set; } = SystemWidgetStyle.Minimal;
        public int TwitchMaximumHeight { get; set; } = 500;
        public int TwitchRefreshMinutes { get; set; } = 5;
        public Point TwitchLocation { get; set; } = new(1100, 400);
        public bool PackageEnabled { get; set; }
        public bool PackageLocked { get; set; }
        public bool PackageAutomaticRefresh { get; set; } = true;
        public int PackageRefreshMinutes { get; set; } = 30;
        public SystemWidgetStyle PackageStyle { get; set; } = SystemWidgetStyle.Minimal;
        public int PackageMaximumHeight { get; set; } = 500;
        public Point PackageLocation { get; set; } = new(1100, 40);
        public bool NotesEnabled { get; set; }
        public bool NotesLocked { get; set; }
        public int NotesMaximumHeight { get; set; } = 500;
        public SystemWidgetStyle NotesStyle { get; set; } = SystemWidgetStyle.Minimal;
        public Point NotesLocation { get; set; } = new(740, 40);
        public int WallpaperInfoFontSize { get; set; } = 13;
        public List<PowerWidgetSettings> PowerWidgets { get; set; } = new();
        public VisitorWidgetSettings Visitor { get; set; } = new();
        public bool ClockEnabled { get; set; }
        public bool ClockLocked { get; set; }
        public int ClockSize { get; set; } = 150;
        public bool ClockShowSeconds { get; set; }
        public ClockWidgetStyle ClockStyle { get; set; } = ClockWidgetStyle.Chrome;
        public string ClockLanguageCode { get; set; } = Localization.CurrentLanguage;
        public Point ClockLocation { get; set; } = new(40, 40);
        public bool WallpaperInfoEnabled { get; set; }
        public bool WallpaperInfoLocked { get; set; }
        public bool WallpaperInfoShowAdvanced { get; set; }
        public bool WallpaperInfoShowExtension { get; set; }
        public string WallpaperInfoHiddenSuffix { get; set; } = "_3440x1440";
        public SystemWidgetStyle WallpaperInfoStyle { get; set; } = SystemWidgetStyle.Minimal;
        public Point WallpaperInfoLocation { get; set; } = new(220, 40);
        public bool NextEnabled { get; set; }
        public bool NextLocked { get; set; }
        public SystemWidgetStyle NextStyle { get; set; } = SystemWidgetStyle.Minimal;
        public Point NextLocation { get; set; } = new(40, 330);
        public bool SystemEnabled { get; set; }
        public bool SystemLocked { get; set; }
        public int SystemRefreshSeconds { get; set; } = 2;
        public SystemWidgetStyle SystemStyle { get; set; } = SystemWidgetStyle.Glow;
        public bool SystemShowCpu { get; set; } = true;
        public bool SystemShowRam { get; set; } = true;
        public bool SystemShowGpu { get; set; } = true;
        public bool SystemShowVram { get; set; } = true;
        public bool SystemShowNetwork { get; set; } = true;
        public bool SystemShowDrives { get; set; } = true;
        public string[] SystemSelectedDrives { get; set; } = SystemDriveSelection.Default;
        public int SystemDriveWarningPercent { get; set; } = 10;
        public Point SystemLocation { get; set; } = new(40, 400);
        public bool WeatherEnabled { get; set; }
        public bool WeatherLocked { get; set; }
        public int WeatherRefreshMinutes { get; set; } = 30;
        public SystemWidgetStyle WeatherStyle { get; set; } = SystemWidgetStyle.Glow;
        public string WeatherLocationName { get; set; } = "Karlsruhe";
        public bool WeatherShowForecast { get; set; } = true;
        public Point WeatherLocation { get; set; } = new(390, 400);
        public bool CalendarEnabled { get; set; }
        public bool CalendarLocked { get; set; }
        public SystemWidgetStyle CalendarStyle { get; set; } = SystemWidgetStyle.Glow;
        public int CalendarMaximumHeight { get; set; } = CalendarViewport.DefaultMaximumHeight;
        public int CalendarMaxEntries { get; set; } = 9;
        public bool CalendarShowLocation { get; set; } = true;
        public int CalendarRefreshMinutes { get; set; } = 30;
        public List<CalendarSource> CalendarSources { get; set; } = new();
        public Point CalendarLocation { get; set; } = new(740, 400);

        /// <summary>
        /// Loads widget preferences; an alternate registry path isolates persistence tests.
        /// </summary>
        /// <param name="registryPath">The registry subkey containing these preferences; tests use an isolated subkey.</param>
        /// <returns>The loaded widget preferences with safe defaults for unavailable values.</returns>
        public static WidgetSettings Load(string registryPath = RegistryPath) => LoadWithLauncherContext(registryPath, null);
        internal static WidgetSettings LoadWithLauncherContext(string registryPath, LauncherAggregateContext? launcherContext)
        {
            if (launcherContext != null && launcherContext.RegistryPath != registryPath) throw new ArgumentException("Launcher context/store mismatch.");
            WidgetSettings result = new() { LauncherContext = launcherContext, ClockLanguageCode = launcherContext?.Language ?? Localization.CurrentLanguage };
            if (launcherContext != null) result.Launcher = launcherContext.Project();
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(registryPath);
                if (key == null) return result;
                result.Visitor = VisitorWidgetSettings.Load(key);
                result.EmailWatcher=EmailWatcherSettings.Parse(key.GetValue("EmailWatcherConfiguration") as string ?? "{}");
                if (launcherContext == null) result.Launcher = LauncherSettings.Parse(key.GetValue("LauncherWidgetConfiguration") as string ?? "{}");
                result.PinnedComposerEnabled = ReadBool(key, "PinnedComposerEnabled", false);
                result.PinnedComposerLocked = ReadBool(key, "PinnedComposerLocked", false);
                result.PinnedComposerStyle = ReadSystemStyle(key, "PinnedComposerStyle", SystemWidgetStyle.Minimal);
                result.PinnedComposerLocation = new(ReadInt(key, "PinnedComposerX", 420), ReadInt(key, "PinnedComposerY", 540));
                if (key.GetValue("PinnedNotes") is string notes) result.PinnedNotes = PinnedNotePlacement.Parse(notes);
                else if (key.GetValue("PinnedMessage") is string legacy && !string.IsNullOrWhiteSpace(legacy))
                    result.PinnedNotes.Add(new(Guid.NewGuid(), legacy, ReadInt(key,"PinnedX",420),ReadInt(key,"PinnedY",180)));
                result.Clipboard = ClipboardWidgetSettings.Parse(key.GetValue("ClipboardWidgetConfiguration") as string ?? "{}");
                result.NowPlaying = NowPlayingSettings.Parse(key.GetValue("NowPlayingConfiguration") as string ?? "{}");
                result.PriceWatch = key.GetValue("PriceWatchWidgetConfiguration") is string priceWatch
                    ? PriceWatchWidgetSettings.Parse(priceWatch) : new();
                result.Feed = FeedWidgetSettings.Parse(key.GetValue("FeedWidgetConfiguration") as string ?? "{}");
                result.Web = WebWidgetSettings.Parse(key.GetValue("WebWidgetConfiguration") as string ?? "{}");
                result.NotificationSound = NotificationSounds.Normalize(ReadInt(key, "NotificationSound", (int)NotificationSoundKind.Chime));
                result.NotificationTones = NotificationSoundPreferences.Parse(key.GetValue("NotificationTones") as string, result.NotificationSound);
                result.PackageStatusNotifications = ReadBool(key, "PackageStatusNotifications", false);

                result.TwitchEnabled = ReadBool(key, "TwitchWidgetEnabled", false);
                result.TwitchLocked = ReadBool(key, "TwitchWidgetLocked", false);
                result.TwitchLiveNotifications = ReadBool(key, "TwitchLiveNotifications", false);
                result.TwitchStyle = ReadSystemStyle(key, "TwitchWidgetStyle", SystemWidgetStyle.Minimal);
                result.TwitchMaximumHeight = CalendarViewport.NormalizeMaximum(ReadInt(key, "TwitchWidgetMaximumHeight", 500));
                result.TwitchRefreshMinutes = TwitchRefreshScheduler.NormalizeInterval(ReadInt(key, "TwitchRefreshMinutes", 5));
                result.TwitchLocation = new Point(ReadInt(key, "TwitchWidgetX", 1100), ReadInt(key, "TwitchWidgetY", 400));
                result.PackageEnabled = ReadBool(key, "PackageWidgetEnabled", false);
                result.PackageLocked = ReadBool(key, "PackageWidgetLocked", false);
                result.PackageAutomaticRefresh = ReadBool(key, "PackageAutomaticRefresh", true);
                result.PackageRefreshMinutes = PackageRefreshScheduler.NormalizeInterval(ReadInt(key, "PackageRefreshMinutes", 30));
                result.PackageStyle = ReadSystemStyle(key, "PackageWidgetStyle", SystemWidgetStyle.Minimal);
                result.PackageMaximumHeight = CalendarViewport.NormalizeMaximum(ReadInt(key, "PackageWidgetMaximumHeight", 500));
                result.PackageLocation = new Point(ReadInt(key, "PackageWidgetX", 1100), ReadInt(key, "PackageWidgetY", 40));
                result.NotesEnabled = ReadInt(key, "NotesWidgetEnabled", 0) == 1;
                result.NotesLocked = ReadInt(key, "NotesWidgetLocked", 0) == 1;
                result.NotesMaximumHeight = Math.Clamp(ReadInt(key, "NotesWidgetMaximumHeight", 500), 300, 1000);
                result.NotesStyle = ReadSystemStyle(key, "NotesWidgetStyle", SystemWidgetStyle.Minimal);
                result.NotesLocation = new Point(ReadInt(key, "NotesWidgetX", 740), ReadInt(key, "NotesWidgetY", 40));
                result.WallpaperInfoFontSize = Math.Clamp(ReadInt(key, "WallpaperInfoWidgetFontSize", 13), 10, 24);
                result.ClockEnabled = ReadBool(key, "ClockWidgetEnabled", false);
                result.ClockLocked = ReadBool(key, "ClockWidgetLocked", false);
                result.ClockSize = Math.Clamp(ReadInt(key, "ClockWidgetSize", 150), 70, 240);
                result.ClockShowSeconds = ReadBool(key, "ClockWidgetShowSeconds", false);
                result.ClockStyle = ReadClockStyle(key, "ClockWidgetStyle", ClockWidgetStyle.Chrome);
                result.ClockLanguageCode = launcherContext?.Language ?? Localization.CurrentLanguage;
                result.ClockLocation = new Point(ReadInt(key, "ClockWidgetX", 40), ReadInt(key, "ClockWidgetY", 40));
                result.WallpaperInfoEnabled = ReadInt(key, "WallpaperInfoWidgetEnabled", 0) == 1;
                result.WallpaperInfoLocked = ReadInt(key, "WallpaperInfoWidgetLocked", 0) == 1;
                result.WallpaperInfoShowAdvanced = ReadInt(key, "WallpaperInfoWidgetShowAdvanced", 0) == 1;
                result.WallpaperInfoShowExtension = ReadInt(key, "WallpaperInfoWidgetShowExtension", 0) == 1;
                result.WallpaperInfoHiddenSuffix = key.GetValue("WallpaperInfoWidgetHiddenSuffix") as string ?? "_3440x1440";
                result.WallpaperInfoStyle = ReadSystemStyle(key, "WallpaperInfoWidgetStyle", SystemWidgetStyle.Minimal);
                result.WallpaperInfoLocation = new Point(ReadInt(key, "WallpaperInfoWidgetX", 220), ReadInt(key, "WallpaperInfoWidgetY", 40));
                result.NextEnabled = ReadBool(key, "NextWidgetEnabled", false);
                result.NextLocked = ReadBool(key, "NextWidgetLocked", false);
                result.NextStyle = ReadSystemStyle(key, "NextWidgetStyle", SystemWidgetStyle.Minimal);
                result.NextLocation = new Point(ReadInt(key, "NextWidgetX", 40), ReadInt(key, "NextWidgetY", 330));
                result.SystemEnabled = ReadBool(key, "SystemWidgetEnabled", false);
                result.SystemLocked = ReadBool(key, "SystemWidgetLocked", false);
                result.SystemRefreshSeconds = Math.Clamp(ReadInt(key, "SystemWidgetRefreshSeconds", 2), 1, 5);
                result.SystemStyle = ReadSystemStyle(key, "SystemWidgetStyle", SystemWidgetStyle.Glow);
                result.SystemShowCpu = ReadBool(key, "SystemWidgetShowCpu", true);
                result.SystemShowRam = ReadBool(key, "SystemWidgetShowRam", true);
                result.SystemShowGpu = ReadBool(key, "SystemWidgetShowGpu", true);
                result.SystemShowVram = ReadBool(key, "SystemWidgetShowVram", true);
                result.SystemShowNetwork = ReadBool(key, "SystemWidgetShowNetwork", true);
                result.SystemShowDrives = ReadBool(key, "SystemWidgetShowDrives", true);
                result.SystemSelectedDrives = SystemDriveSelection.Parse(key.GetValue("SystemWidgetSelectedDrives") as string);
                result.SystemDriveWarningPercent = Math.Clamp(ReadInt(key, "SystemWidgetDriveWarningPercent", 10),1,50);
                result.SystemLocation = new Point(ReadInt(key, "SystemWidgetX", 40), ReadInt(key, "SystemWidgetY", 400));
                result.WeatherEnabled = ReadBool(key, "WeatherWidgetEnabled", false);
                result.WeatherLocked = ReadBool(key, "WeatherWidgetLocked", false);
                result.WeatherRefreshMinutes = Math.Clamp(ReadInt(key, "WeatherWidgetRefreshMinutes", 30), 15, 120);
                result.WeatherStyle = ReadSystemStyle(key, "WeatherWidgetStyle", SystemWidgetStyle.Glow);
                result.WeatherLocationName = Convert.ToString(key.GetValue("WeatherWidgetLocation", "Karlsruhe"))?.Trim() ?? "Karlsruhe";
                if (string.IsNullOrWhiteSpace(result.WeatherLocationName)) result.WeatherLocationName = "Karlsruhe";
                result.WeatherShowForecast = ReadBool(key, "WeatherWidgetShowForecast", true);
                result.WeatherLocation = new Point(ReadInt(key, "WeatherWidgetX", 390), ReadInt(key, "WeatherWidgetY", 400));
                result.CalendarEnabled = ReadBool(key, "CalendarWidgetEnabled", false);
                result.CalendarLocked = ReadBool(key, "CalendarWidgetLocked", false);
                result.CalendarStyle = ReadSystemStyle(key, "CalendarWidgetStyle", SystemWidgetStyle.Glow);
                int storedCalendarDays = ReadInt(key, "CalendarWidgetMaxEntries", 9);
                object? storedMaximum = key.GetValue("CalendarWidgetMaximumHeight");
                result.CalendarMaximumHeight = storedMaximum is int height ? CalendarViewport.NormalizeMaximum(height) : CalendarViewport.DefaultMaximumHeight;
                result.CalendarMaxEntries = storedCalendarDays <= 3 ? 3 : storedCalendarDays <= 5 ? 5 : 9;
                result.CalendarShowLocation = ReadBool(key, "CalendarWidgetShowLocation", true);
                result.CalendarRefreshMinutes = Math.Clamp(ReadInt(key, "CalendarWidgetRefreshMinutes", 30), 15, 120);
                result.CalendarSources = CalendarSourceStore.Load(key, registryPath);
                result.CalendarLocation = new Point(ReadInt(key, "CalendarWidgetX", 740), ReadInt(key, "CalendarWidgetY", 400));
                // Parse the new collection last so damaged Power data cannot hide existing widgets.
                result.PowerWidgets = PowerWidgetSettings.Parse(key.GetValue("PowerWidgetConfigurations") as string ?? "[]");
            }
            catch (Exception ex)
            {
                result.loadFailed = true;
                AppLogger.Warning("Widget settings could not be loaded.", ex);
            }
            return result;
        }

        /// <summary>
        /// Saves widget preferences to the application key or an explicitly supplied test key.
        /// </summary>
        /// <param name="registryPath">The registry subkey containing these preferences; tests use an isolated subkey.</param>
        internal bool SaveLauncherEntries(List<LauncherEntry> entries, string registryPath)
        {
            // V2 projections are read-only capabilities. All actual UI actions use ID commands.
            if (LauncherContext != null) return false;
            if(loadFailed) { SettingsPersistence.ReportFailure("Launcher entries were not saved after an incomplete load.",new InvalidOperationException()); return false; }
            try
            {
                var value=Launcher.Clone(); value.Entries=entries.ToList();
                using var key=Registry.CurrentUser.CreateSubKey(registryPath);
                // One registry value: failed writes cannot leave partial entry lists referencing rolled-back copies.
                key.SetValue("EmailWatcherConfiguration", System.Text.Json.JsonSerializer.Serialize(EmailWatcher), RegistryValueKind.String);
                key.SetValue("LauncherWidgetConfiguration",System.Text.Json.JsonSerializer.Serialize(value),RegistryValueKind.String);
                return true;
            }
            catch(Exception ex) when(ex is UnauthorizedAccessException or System.Security.SecurityException or IOException)
            { SettingsPersistence.ReportFailure("Launcher entries could not be saved.",ex); return false; }
        }
        internal bool SavePinnedNotes(List<PinnedNoteEntry> notes, string registryPath)
        {
            if(loadFailed)
            {
                SettingsPersistence.ReportFailure("Pinned notes were not saved after an incomplete load.",new InvalidOperationException());
                return false;
            }
            try
            {
                using var key=Registry.CurrentUser.CreateSubKey(registryPath);
                key.SetValue("PinnedNotes",System.Text.Json.JsonSerializer.Serialize(notes),RegistryValueKind.String);
                PinnedNotes=notes.ToList();
                return true;
            }
            catch(Exception ex) { SettingsPersistence.ReportFailure("Pinned notes could not be saved.",ex); return false; }
        }
        public void Save(string registryPath = RegistryPath)
        {
            if (LauncherContext != null && LauncherContext.RegistryPath != registryPath) throw new ArgumentException("Launcher context/store mismatch.");
            // A partial read must never replace preferences that were not read.
            if (loadFailed)
            {
                SettingsPersistence.ReportFailure("Widget settings were not saved after an incomplete load.",
                    new InvalidOperationException());
                return;
            }
            try
            {
                using RegistryKey key = Registry.CurrentUser.CreateSubKey(registryPath);
                key.SetValue("PinnedComposerEnabled", PinnedComposerEnabled ? 1 : 0);
                key.SetValue("PinnedComposerLocked", PinnedComposerLocked ? 1 : 0);
                key.SetValue("PinnedComposerStyle", (int)PinnedComposerStyle);
                key.SetValue("PinnedComposerX", PinnedComposerLocation.X); key.SetValue("PinnedComposerY", PinnedComposerLocation.Y);
                key.SetValue("PinnedNotes", System.Text.Json.JsonSerializer.Serialize(PinnedNotes), RegistryValueKind.String);
                key.DeleteValue("PinnedMessage", false); key.DeleteValue("PinnedX", false); key.DeleteValue("PinnedY", false);
                Web.Normalize();
                key.SetValue("NotificationSound", (int)NotificationSounds.Normalize((int)NotificationSound), RegistryValueKind.DWord);
                key.SetValue("NotificationTones", System.Text.Json.JsonSerializer.Serialize(NotificationTones), RegistryValueKind.String);
                key.SetValue("EmailWatcherConfiguration", System.Text.Json.JsonSerializer.Serialize(EmailWatcher), RegistryValueKind.String);
                if (LauncherContext == null) key.SetValue("LauncherWidgetConfiguration", System.Text.Json.JsonSerializer.Serialize(Launcher), RegistryValueKind.String);
                key.SetValue("ClipboardWidgetConfiguration", System.Text.Json.JsonSerializer.Serialize(Clipboard), RegistryValueKind.String);
                key.SetValue("NowPlayingConfiguration", System.Text.Json.JsonSerializer.Serialize(NowPlaying), RegistryValueKind.String);
                key.SetValue("PriceWatchWidgetConfiguration", System.Text.Json.JsonSerializer.Serialize(PriceWatch), RegistryValueKind.String);
                key.SetValue("FeedWidgetConfiguration", System.Text.Json.JsonSerializer.Serialize(Feed), RegistryValueKind.String);
                key.SetValue("PackageStatusNotifications", PackageStatusNotifications ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WebWidgetConfiguration", System.Text.Json.JsonSerializer.Serialize(Web), RegistryValueKind.String);
                key.SetValue("TwitchWidgetEnabled", TwitchEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("TwitchWidgetLocked", TwitchLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("TwitchLiveNotifications", TwitchLiveNotifications ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("TwitchWidgetStyle", (int)TwitchStyle, RegistryValueKind.DWord);
                key.SetValue("TwitchWidgetMaximumHeight", CalendarViewport.NormalizeMaximum(TwitchMaximumHeight), RegistryValueKind.DWord);
                key.SetValue("TwitchRefreshMinutes", TwitchRefreshScheduler.NormalizeInterval(TwitchRefreshMinutes), RegistryValueKind.DWord);
                key.SetValue("TwitchWidgetX", TwitchLocation.X, RegistryValueKind.DWord);
                key.SetValue("TwitchWidgetY", TwitchLocation.Y, RegistryValueKind.DWord);
                key.SetValue("PackageWidgetEnabled", PackageEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("PackageWidgetLocked", PackageLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("PackageAutomaticRefresh", PackageAutomaticRefresh ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("PackageRefreshMinutes", PackageRefreshScheduler.NormalizeInterval(PackageRefreshMinutes), RegistryValueKind.DWord);
                key.SetValue("PackageWidgetStyle", (int)PackageStyle, RegistryValueKind.DWord);
                key.SetValue("PackageWidgetMaximumHeight", CalendarViewport.NormalizeMaximum(PackageMaximumHeight), RegistryValueKind.DWord);
                key.SetValue("PackageWidgetX", PackageLocation.X, RegistryValueKind.DWord);
                key.SetValue("PackageWidgetY", PackageLocation.Y, RegistryValueKind.DWord);
                key.SetValue("NotesWidgetEnabled", NotesEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("NotesWidgetLocked", NotesLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("NotesWidgetMaximumHeight", Math.Clamp(NotesMaximumHeight, 300, 1000), RegistryValueKind.DWord);
                key.SetValue("NotesWidgetStyle", (int)NotesStyle, RegistryValueKind.DWord);
                key.SetValue("NotesWidgetX", NotesLocation.X, RegistryValueKind.DWord);
                key.SetValue("NotesWidgetY", NotesLocation.Y, RegistryValueKind.DWord);
                key.SetValue("WallpaperInfoWidgetFontSize", Math.Clamp(WallpaperInfoFontSize, 10, 24), RegistryValueKind.DWord);
                key.SetValue("ClockWidgetEnabled", ClockEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("ClockWidgetLocked", ClockLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("ClockWidgetSize", Math.Clamp(ClockSize, 70, 240), RegistryValueKind.DWord);
                key.SetValue("ClockWidgetShowSeconds", ClockShowSeconds ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("ClockWidgetStyle", (int)ClockStyle, RegistryValueKind.DWord);
                key.SetValue("ClockWidgetX", ClockLocation.X, RegistryValueKind.DWord);
                key.SetValue("ClockWidgetY", ClockLocation.Y, RegistryValueKind.DWord);
                WallpaperInfoHiddenSuffix = WallpaperInfoHiddenSuffix?.Trim() ?? "";
                key.SetValue("WallpaperInfoWidgetEnabled", WallpaperInfoEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WallpaperInfoWidgetLocked", WallpaperInfoLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WallpaperInfoWidgetShowAdvanced", WallpaperInfoShowAdvanced ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WallpaperInfoWidgetShowExtension", WallpaperInfoShowExtension ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WallpaperInfoWidgetHiddenSuffix", WallpaperInfoHiddenSuffix, RegistryValueKind.String);
                key.SetValue("WallpaperInfoWidgetStyle", (int)WallpaperInfoStyle, RegistryValueKind.DWord);
                key.SetValue("WallpaperInfoWidgetX", WallpaperInfoLocation.X, RegistryValueKind.DWord);
                key.SetValue("WallpaperInfoWidgetY", WallpaperInfoLocation.Y, RegistryValueKind.DWord);
                key.SetValue("NextWidgetEnabled", NextEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("NextWidgetLocked", NextLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("NextWidgetStyle", (int)NextStyle, RegistryValueKind.DWord);
                key.SetValue("NextWidgetX", NextLocation.X, RegistryValueKind.DWord);
                key.SetValue("NextWidgetY", NextLocation.Y, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetEnabled", SystemEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetLocked", SystemLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetRefreshSeconds", Math.Clamp(SystemRefreshSeconds, 1, 5), RegistryValueKind.DWord);
                key.SetValue("SystemWidgetStyle", (int)SystemStyle, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetShowCpu", SystemShowCpu ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetShowRam", SystemShowRam ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetShowGpu", SystemShowGpu ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetShowVram", SystemShowVram ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetShowNetwork", SystemShowNetwork ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetShowDrives", SystemShowDrives ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetSelectedDrives", System.Text.Json.JsonSerializer.Serialize(SystemDriveSelection.Normalize(SystemSelectedDrives)), RegistryValueKind.String);
                key.SetValue("SystemWidgetDriveWarningPercent",Math.Clamp(SystemDriveWarningPercent,1,50),RegistryValueKind.DWord);
                key.SetValue("SystemWidgetX", SystemLocation.X, RegistryValueKind.DWord);
                key.SetValue("SystemWidgetY", SystemLocation.Y, RegistryValueKind.DWord);
                key.SetValue("WeatherWidgetEnabled", WeatherEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WeatherWidgetLocked", WeatherLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WeatherWidgetRefreshMinutes", Math.Clamp(WeatherRefreshMinutes, 15, 120), RegistryValueKind.DWord);
                key.SetValue("WeatherWidgetStyle", (int)WeatherStyle, RegistryValueKind.DWord);
                key.SetValue("WeatherWidgetLocation", WeatherLocationName?.Trim() ?? "", RegistryValueKind.String);
                key.SetValue("WeatherWidgetShowForecast", WeatherShowForecast ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("WeatherWidgetX", WeatherLocation.X, RegistryValueKind.DWord);
                key.SetValue("WeatherWidgetY", WeatherLocation.Y, RegistryValueKind.DWord);
                key.SetValue("CalendarWidgetEnabled", CalendarEnabled ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("CalendarWidgetLocked", CalendarLocked ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("PowerWidgetConfigurations", System.Text.Json.JsonSerializer.Serialize(PowerWidgets), RegistryValueKind.String);
                key.SetValue("VisitorWidgetConfiguration", System.Text.Json.JsonSerializer.Serialize(Visitor), RegistryValueKind.String);
                key.SetValue("CalendarWidgetStyle", (int)CalendarStyle, RegistryValueKind.DWord);
                key.SetValue("CalendarWidgetMaximumHeight", CalendarViewport.NormalizeMaximum(CalendarMaximumHeight), RegistryValueKind.DWord);
                key.SetValue("CalendarWidgetMaxEntries", CalendarMaxEntries <= 3 ? 3 : CalendarMaxEntries <= 5 ? 5 : 9, RegistryValueKind.DWord);
                key.SetValue("CalendarWidgetShowLocation", CalendarShowLocation ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("CalendarWidgetRefreshMinutes", Math.Clamp(CalendarRefreshMinutes, 15, 120), RegistryValueKind.DWord);
                CalendarSourceStore.Save(key, CalendarSources);
                key.SetValue("CalendarWidgetX", CalendarLocation.X, RegistryValueKind.DWord);
                key.SetValue("CalendarWidgetY", CalendarLocation.Y, RegistryValueKind.DWord);
            }
            catch (Exception ex)
            {
                SettingsPersistence.ReportFailure("Widget settings could not be saved.", ex);
            }
        }

        /// <summary>
        /// Copies all widget preferences and locations into an independent settings object.
        /// </summary>
        /// <returns>An independent settings object containing the same preferences and positions.</returns>
        public WidgetSettings Clone() => new()
        {
            loadFailed = loadFailed, LauncherContext = LauncherContext,
            PinnedNotes = PinnedNotes.ToList(),
            PinnedComposerEnabled = PinnedComposerEnabled, PinnedComposerLocked = PinnedComposerLocked,
            PinnedComposerStyle = PinnedComposerStyle, PinnedComposerLocation = PinnedComposerLocation,
            PowerWidgets = PowerWidgets.Select(w => w.Clone()).ToList(),
            Visitor = Visitor.Clone(),
            Web = Web.Clone(),
            PriceWatch = PriceWatch.Clone(),
            EmailWatcher = EmailWatcher.Clone(),
            Launcher = Launcher.Clone(), Clipboard = Clipboard.Clone(), NowPlaying = NowPlaying.Clone(), Feed = Feed.Clone(), NotificationTones = NotificationTones with { },
            NotificationSound = NotificationSounds.Normalize((int)NotificationSound), PackageStatusNotifications = PackageStatusNotifications,
            TwitchEnabled = TwitchEnabled, TwitchLocked = TwitchLocked, TwitchStyle = TwitchStyle, TwitchMaximumHeight = TwitchMaximumHeight, TwitchLocation = TwitchLocation,
            TwitchRefreshMinutes = TwitchRefreshScheduler.NormalizeInterval(TwitchRefreshMinutes),
            TwitchLiveNotifications = TwitchLiveNotifications,
            PackageEnabled = PackageEnabled, PackageLocked = PackageLocked, PackageMaximumHeight = PackageMaximumHeight, PackageLocation = PackageLocation,
            PackageStyle = PackageStyle, PackageAutomaticRefresh = PackageAutomaticRefresh, PackageRefreshMinutes = PackageRefreshScheduler.NormalizeInterval(PackageRefreshMinutes),
            NotesEnabled = NotesEnabled,
            NotesLocked = NotesLocked,
            NotesMaximumHeight = NotesMaximumHeight,
            NotesStyle = NotesStyle,
            NotesLocation = NotesLocation,
            WallpaperInfoFontSize = WallpaperInfoFontSize,
            ClockEnabled = ClockEnabled,
            ClockLocked = ClockLocked,
            ClockSize = ClockSize,
            ClockShowSeconds = ClockShowSeconds,
            ClockStyle = ClockStyle,
            ClockLanguageCode = ClockLanguageCode,
            ClockLocation = ClockLocation,
            WallpaperInfoEnabled = WallpaperInfoEnabled,
            WallpaperInfoLocked = WallpaperInfoLocked,
            WallpaperInfoShowAdvanced = WallpaperInfoShowAdvanced,
            WallpaperInfoShowExtension = WallpaperInfoShowExtension,
            WallpaperInfoHiddenSuffix = WallpaperInfoHiddenSuffix,
            WallpaperInfoStyle = WallpaperInfoStyle,
            WallpaperInfoLocation = WallpaperInfoLocation,
            NextEnabled = NextEnabled,
            NextLocked = NextLocked,
            NextStyle = NextStyle,
            NextLocation = NextLocation,
            SystemEnabled = SystemEnabled,
            SystemLocked = SystemLocked,
            SystemRefreshSeconds = SystemRefreshSeconds,
            SystemStyle = SystemStyle,
            SystemShowCpu = SystemShowCpu,
            SystemShowRam = SystemShowRam,
            SystemShowGpu = SystemShowGpu,
            SystemShowVram = SystemShowVram,
            SystemShowNetwork = SystemShowNetwork,
            SystemShowDrives = SystemShowDrives,
            SystemSelectedDrives = SystemDriveSelection.Normalize(SystemSelectedDrives), SystemDriveWarningPercent = Math.Clamp(SystemDriveWarningPercent,1,50),
            SystemLocation = SystemLocation,
            WeatherEnabled = WeatherEnabled,
            WeatherLocked = WeatherLocked,
            WeatherRefreshMinutes = WeatherRefreshMinutes,
            WeatherStyle = WeatherStyle,
            WeatherLocationName = WeatherLocationName,
            WeatherShowForecast = WeatherShowForecast,
            WeatherLocation = WeatherLocation,
            CalendarEnabled = CalendarEnabled,
            CalendarLocked = CalendarLocked,
            CalendarStyle = CalendarStyle,
            CalendarMaxEntries = CalendarMaxEntries,
            CalendarMaximumHeight = CalendarMaximumHeight,
            CalendarShowLocation = CalendarShowLocation,
            CalendarRefreshMinutes = CalendarRefreshMinutes,
            CalendarSources = new(CalendarSources),
            CalendarLocation = CalendarLocation
        };

        /// <summary>
        /// Keeps a widget at its saved position when visible or moves it into an available monitor&apos;s working area.
        /// </summary>
        /// <param name="location">The widget position in screen coordinates.</param>
        /// <param name="size">The widget dimensions in pixels.</param>
        /// <returns>The saved position when visible, or a position inside an available screen area.</returns>
        public static Point EnsureVisible(Point location, Size size)
        {
            Rectangle candidate = new(location, size);
            foreach (Screen screen in Screen.AllScreens)
            {
                if (Rectangle.Intersect(candidate, screen.WorkingArea).Width >= 30 &&
                    Rectangle.Intersect(candidate, screen.WorkingArea).Height >= 30)
                    return location;
            }

            Rectangle area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
            return new Point(area.Left + 30, area.Top + 30);
        }

        /// <summary>
        /// Reads a widget boolean preference with a fallback for unavailable or invalid values.
        /// </summary>
        /// <param name="key">The registry key containing the setting.</param>
        /// <param name="name">The registry value name.</param>
        /// <param name="fallback">The value to use when the saved setting is absent or invalid.</param>
        /// <returns>The stored boolean or the supplied fallback.</returns>
        private static bool ReadBool(RegistryKey key, string name, bool fallback) =>
            ReadInt(key, name, fallback ? 1 : 0) != 0;

        /// <summary>
        /// Reads an integer widget preference with a fallback for unavailable or invalid values.
        /// </summary>
        /// <param name="key">The registry key containing the setting.</param>
        /// <param name="name">The registry value name.</param>
        /// <param name="fallback">The value to use when the saved setting is absent or invalid.</param>
        /// <returns>The stored integer or the supplied fallback.</returns>
        private static int ReadInt(RegistryKey key, string name, int fallback)
        {
            return key.GetValue(name) switch
            {
                int value => value,
                long value when value >= int.MinValue && value <= int.MaxValue => (int)value,
                string value when int.TryParse(value, out int parsed) => parsed,
                _ => fallback
            };
        }

        /// <summary>
        /// Reads a defined clock-style value or returns the supplied fallback.
        /// </summary>
        /// <param name="key">The registry key containing the setting.</param>
        /// <param name="name">The registry value name.</param>
        /// <param name="fallback">The value to use when the saved setting is absent or invalid.</param>
        /// <returns>A defined clock style or the supplied fallback.</returns>
        private static ClockWidgetStyle ReadClockStyle(RegistryKey key, string name, ClockWidgetStyle fallback)
        {
            int value = ReadInt(key, name, (int)fallback);
            return Enum.IsDefined(typeof(ClockWidgetStyle), value)
                ? (ClockWidgetStyle)value
                : fallback;
        }

        /// <summary>
        /// Reads a defined shared widget-style value or returns the supplied fallback.
        /// </summary>
        /// <param name="key">The registry key containing the setting.</param>
        /// <param name="name">The registry value name.</param>
        /// <param name="fallback">The value to use when the saved setting is absent or invalid.</param>
        /// <returns>A defined widget style or the supplied fallback.</returns>
        private static SystemWidgetStyle ReadSystemStyle(RegistryKey key, string name, SystemWidgetStyle fallback)
        {
            int value = ReadInt(key, name, (int)fallback);
            return Enum.IsDefined(typeof(SystemWidgetStyle), value)
                ? (SystemWidgetStyle)value
                : fallback;
        }
    }
}
