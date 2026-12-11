using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WallpaperControl
{
    // Coordinates window startup, shutdown, and lifetime. Feature-specific members live in Forms/MainForm.
    public partial class MainForm : Form
    {
        private readonly bool servicesEnabled;
        private bool initializingDesktop;
        /// <summary>
        /// Warms up the desktop renderer before starting widgets and scheduled update checks.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data supplied by WinForms or the event source.</param>
        private async void MainForm_Shown(
            object? sender,
            EventArgs e)
        {
            if (!servicesEnabled) return;
            ShowStatisticsFailureIfNeeded();
            if (statisticsIsolation != null) return;
            StartupTiming.Mark("main-window-shown");
            if (visitorMode?.Active == true)
            {
                FitMainWindowToMonitor();
                await UpdateFullscreenPauseAsync();
                await visitorMode.SetActiveAsync(true, startup: true);
                if (!IsDisposed) { widgetManager.Start(); StartupTiming.Mark("widgets-started"); }
                InitializeRemote();
                await CheckForUpdatesAutomaticallyAsync();
                if (!IsDisposed) automaticUpdateCheckTimer.Start();
                return;
            }
            FitMainWindowToMonitor();
            await UpdateFullscreenPauseAsync();
            while (wallpaperOwnership.AllowsImages && fullscreenPolicy.IsPaused && !IsDisposed)
            {
                await Task.Delay(1000);
                await UpdateFullscreenPauseAsync();
            }
            if (IsDisposed) return;
            // Initialize the persistent desktop renderer before the first
            // wallpaper transition, so Explorer/DWM's one-time taskbar refresh
            // happens during startup instead of inside the first wipe.
            initializingDesktop = true;
            nextWallpaperButton.Enabled = false;

            try
            {
                string? developmentVideo = Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith("--video-file=", StringComparison.Ordinal))?[13..];
                bool explicitBackend = Environment.GetCommandLineArgs().Any(a => a.StartsWith("--video-backend=", StringComparison.Ordinal));
                if (explicitBackend && developmentVideo != null)
                {
                    videoPathText.Text = developmentVideo;
                    videoUiLoading = true; wallpaperModeCombo.SelectedIndex = 1; videoUiLoading = false;
                    await RestoreStartupVideoAsync(WallpaperOperatingMode.VideoWallpaper, videoPathText.Text);
                    // Ephemeral measurement overrides: never save sound/volume.
                    string? testVolume = Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith("--video-test-audio=", StringComparison.Ordinal))?[19..];
                    if (int.TryParse(testVolume, out int volume)) videoWallpaper?.SetAudio(true, volume);
                    string? testSeconds = Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith("--video-test-seconds=", StringComparison.Ordinal))?[21..];
                    if (int.TryParse(testSeconds, out int seconds) && seconds is > 0 and <= 3600) _ = EndDevelopmentVideoRunAsync(seconds);
                }
                else if (appSettings.LoadWallpaperOperatingMode() == WallpaperOperatingMode.VideoWallpaper)
                {
                    videoPathText.Text = appSettings.LoadVideoWallpaperPath();
                    await RestoreStartupVideoAsync(WallpaperOperatingMode.VideoWallpaper, videoPathText.Text);
                }
                else
                {
                string? current =
                    GetCurrentWallpaperPath();

                await PersistentDesktopTransitionManager.InitializeHostAsync(
                    current);
                }
            }
            catch (Exception ex)
            {
                // A failed warm-up must not prevent normal startup.
                // ApplyAsync can still retry the initialization later.
                AppLogger.Warning("Persistent desktop host warm-up failed.", ex);
            }
            finally
            {
                initializingDesktop = false;
                StartupTiming.Mark("desktop-preparation-finished");
                if (!IsDisposed)
                {
                    // Widgets belong to the persistent desktop host. Starting
                    // them only after the host warm-up prevents the full-screen
                    // wallpaper surface from being placed in front of them.
                    widgetManager.Start();
                    StartupTiming.Mark("widgets-started");
                    if (widgetEditSession?.Active == true) widgetManager.SetEditing(true);
                    CheckSlideshowStatus();
                }
            }

            InitializeRemote();
            await CheckForUpdatesAutomaticallyAsync();

            if (!IsDisposed)
            {
                // Every application start performs its own update check.
                // While Wallpaper Control remains running, repeat the check
                // every 24 hours. No timestamp is carried across restarts.
                automaticUpdateCheckTimer.Start();
            }
        }

        /// <summary>
        /// Restores the native slideshow and releases timers, watchers, widgets, menus, and owned fonts.
        /// </summary>
        /// <param name="disposing">True when managed resources should be released during explicit disposal.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                statistics.PersistenceFailed -= StatisticsPersistenceFailed;
                DisposeRemote();
                visitorClosing = true; visitorTimer.Stop(); visitorTimer.Dispose(); visitorMode?.Close();
                visitorCheckpointCancellation?.Cancel();
                if (!visitorTransitionCancellation.IsCancellationRequested) visitorTransitionCancellation.Cancel();
                visitorTransitionCancellation.Dispose();
                visitorImageSnapshot?.Dispose(); visitorImageSnapshot = null;
                runtimeResources?.Dispose(); runtimeResources = null;
                DisposeVideoWallpaper();
                StopVideoLiveTest();
                wallpaperLayoutReady = false;
                customWallpaperCancellation?.Cancel();
                if (visitorMode?.Active != true && nativeSlideshowAutoPaused && !slideshowPaused)
                {
                    try { RestoreNativeSlideshowAfterFullscreen(); }
                    catch (Exception ex) { AppLogger.Warning("Could not restore Windows slideshow on exit.", ex); }
                }
                ReleaseComObject(fullscreenSavedSlideshow);
                fullscreenSavedSlideshow = null;
                SystemEvents.UserPreferenceChanged -=
                    SystemEvents_UserPreferenceChanged;

                if (IsHandleCreated)
                {
                    UnregisterHotKeys();
                }

                wallpaperRefreshTimer.Stop();
                wallpaperRefreshTimer.Dispose();

                LogScheduler("stopped: dispose");
                customSlideshowPreciseTimer.Dispose();

                automaticUpdateCheckTimer.Stop();
                automaticUpdateCancellation?.Cancel();
                automaticUpdateCheckTimer.Tick -=
                    AutomaticUpdateCheckTimer_Tick;
                automaticUpdateCheckTimer.Dispose();

                slideshowHeading.Dispose(); displayHeading.Dispose();
                slideshowCard.Dispose(); displayCard.Dispose(); currentWallpaperCard.Dispose();
                widgetEditor?.Dispose(); widgetsPage?.Dispose(); wallpaperContent?.Dispose(); wallpaperPage?.Dispose();
                wallpaperNavigation?.Dispose(); widgetsNavigation?.Dispose(); mainNavigation?.Dispose();
                toolTip.Dispose();
                widgetManager.Dispose();

                wallpaperCountDebounceTimer.Stop();
                wallpaperCountDebounceTimer.Dispose();

                if (wallpaperFolderWatcher != null)
                {
                    wallpaperFolderWatcher.EnableRaisingEvents = false;
                    wallpaperFolderWatcher.Dispose();
                    wallpaperFolderWatcher = null;
                }

                if (wallpaperPreviewPictureBox.Image != null)
                {
                    wallpaperPreviewPictureBox.Image.Dispose();
                    wallpaperPreviewPictureBox.Image = null;
                }

                wallpaperPreviewForm.Dispose();

                historyMenu.Dispose();
                rejectMenu.Dispose();

                trayIcon.Visible = false;
                desktopNotifications.Dispose();
                trayIcon.Dispose();
                trayMenu.Dispose();

                foreach (Font font in ownedFonts)
                {
                    font.Dispose();
                }
                ownedFonts.Clear();
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// Applies the title-bar theme and registers global hotkeys for the new window handle.
        /// </summary>
        /// <param name="e">The event data supplied by WinForms or the event source.</param>
        protected override void OnHandleCreated(
            EventArgs e)
        {
            base.OnHandleCreated(e);

            ApplyTitleBarTheme();
            if (servicesEnabled && statisticsIsolation == null) RegisterHotKeys(showErrors: false);
        }

        /// <summary>
        /// Persists the current window position through the settings store.
        /// </summary>
        private void SaveWindowPosition()
        {
            Rectangle bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            appSettings.SaveWindowPosition(bounds.Location);
        }

        /// <summary>
        /// Restores a saved position only when it remains visible on the current monitors.
        /// </summary>
        private void RestoreWindowPosition()
        {
            StartPosition = FormStartPosition.Manual;

            Point? saved = appSettings.LoadWindowPosition();
            if (saved is Point position && AppSettingsStore.IsWindowPositionVisible(
                new Rectangle(position, ClientSize), Screen.AllScreens.Select(screen => screen.WorkingArea)))
            {
                Location = position;
                return;
            }
            Screen screen =
                Screen.PrimaryScreen ??
                Screen.AllScreens[0];

            Rectangle area = screen.WorkingArea;

            Location = new Point(
                area.Left + Math.Max(0, (area.Width - Width) / 2),
                area.Top + Math.Max(0, (area.Height - Height) / 2));
        }

        /// <summary>
        /// Hides a minimized window to the tray unless a restore operation is in progress.
        /// </summary>
        /// <param name="e">The event data supplied by WinForms or the event source.</param>
        protected override void OnResize(
            EventArgs e)
        {
            base.OnResize(e);

            if (!restoringFromTray &&
                WindowState ==
                    FormWindowState.Minimized)
            {
                HideMainWindowToTray();
            }
        }

        /// <summary>
        /// Handles close-to-tray behavior and coordinates slideshow restoration before exiting.
        /// </summary>
        /// <param name="e">The event data supplied by WinForms or the event source.</param>
        private bool videoShutdownStarted, videoShutdownFinished;
        private bool launcherCloseReady;
        private Task? launcherCloseTask;
        private async Task FinishLauncherCloseAsync()
        {
            await Task.Yield(); // Assign the owned task before navigation can complete synchronously.
            if (windowsSessionEnding) return;
            if(!await ResolveWidgetNavigationAsync()) { launcherCloseTask=null; return; }
            if (windowsSessionEnding) return;
            if(!(closeToTrayEnabled&&!exitRequested))await widgetManager.StopLauncherAsync();
            launcherCloseReady=true; if(!IsDisposed)Close();
        }
        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            // Query only: no async-close veto, draft dialog or playback restore.
            // Persistence/draining starts only after WM_ENDSESSION(true).
            if (e.CloseReason == CloseReason.WindowsShutDown)
            {
                base.OnFormClosing(e); return;
            }
            if (windowsSessionEnding)
            {
                e.Cancel = true; base.OnFormClosing(e); return;
            }
            if(widgetManager.LauncherContext!=null&&!launcherCloseReady)
            {
                e.Cancel=true; launcherCloseTask ??= FinishLauncherCloseAsync(); base.OnFormClosing(e); return;
            }
            if (!servicesEnabled) { base.OnFormClosing(e); return; }
            if (!ResolveWidgetNavigation())
            {
                e.Cancel = true; exitRequested = false; base.OnFormClosing(e); return;
            }
            SaveWindowPosition();

            if (closeToTrayEnabled &&
                !exitRequested &&
                e.CloseReason ==
                    CloseReason.UserClosing)
            {
                e.Cancel = true;

                HideMainWindowToTray();
                launcherCloseReady=false; launcherCloseTask=null;
                base.OnFormClosing(e);
                return;
            }

            if (visitorMode?.Active == true && !videoShutdownFinished)
            {
                StopRemoteAccepting();
                e.Cancel = true;
                if (!visitorClosing) { visitorClosing = true; _ = StopVisitorAndCloseAsync(); }
                base.OnFormClosing(e); return;
            }

            StopRemoteAccepting();
            if (visitorMode?.Active != true && slideshowPaused &&
                !closingAfterPauseResume)
            {
                e.Cancel = true;
                base.OnFormClosing(e);

                _ = ResumeSlideshowAndCloseAsync();
                return;
            }

            // Keep the real UI message loop alive while native Win32 output
            // retires on its worker. No synchronous join or DoEvents on exit.
            if (videoWallpaper != null && !videoShutdownFinished)
            {
                e.Cancel = true;
                if (!videoShutdownStarted)
                {
                    videoShutdownStarted = true;
                    _ = StopVideoAndCloseAsync();
                }
                base.OnFormClosing(e);
                return;
            }

            // Return slideshow ownership to Windows on exit. Its last native image
            // may become visible; a synthetic handoff is unreliable on Windows 11.
            if (visitorMode?.Active != true && customSlideshowEngineActive)
            {
                string? folder = appSettings.LoadLastWallpaperFolder();

                customSlideshowEngineActive = false;
                PersistentDesktopTransitionManager.Shutdown();

                if (!string.IsNullOrWhiteSpace(folder) &&
                    Directory.Exists(folder))
                {
                    SetWallpaperFolder(folder);
                }
            }

            if (!statistics.Save()) ShowStatisticsFailureIfNeeded();

            base.OnFormClosing(e);
        }
        private async Task EndDevelopmentVideoRunAsync(int seconds)
        {
            await Task.Delay(TimeSpan.FromSeconds(seconds));
            if (!IsDisposed)
            {
                await ApplyWallpaperModeAsync(WallpaperOperatingMode.ImageSlideshow);
                exitRequested = true; Close();
            }
        }
        private async Task StopVideoAndCloseAsync()
        {
            wallpaperModeRequest++; wallpaperOwnership.Close();
            if (videoWallpaper != null) await videoWallpaper.StopAsync();
            videoShutdownFinished = true;
            if (!IsDisposed) Close();
        }

        /// <summary>
        /// Returns slideshow ownership to Windows before completing an explicit application exit.
        /// </summary>
        /// <returns>A task representing completion of the asynchronous operation.</returns>
        private async Task ResumeSlideshowAndCloseAsync()
        {
            if (closingAfterPauseResume)
            {
                return;
            }

            closingAfterPauseResume = true;

            try
            {
                bool resumed =
                    await ResumeSlideshowAsync(
                        showError: true);

                if (resumed &&
                    !IsDisposed &&
                    !Disposing)
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed &&
                    !Disposing)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Wallpaper Control",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                closingAfterPauseResume = false;
            }
        }
    }
}
