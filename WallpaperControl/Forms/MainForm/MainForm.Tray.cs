using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WallpaperControl
{
    // Main-window tray responsibilities; see README.md in this directory for the code map.
    public partial class MainForm
    {
        /// <summary>
        /// Toggles manual slideshow pause from the tray menu.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data supplied by WinForms or the event source.</param>
        private async void TrayPauseItem_Click(
            object? sender,
            EventArgs e)
        {
            await ToggleSlideshowPauseAsync(refreshDisplay: true);
        }

        private void HideMainWindowToTray()
        {
            // Retain an unsaved draft on minimize. A clean editor session can
            // end now and start again only when the Widgets page is visible.
            widgetEditSession?.TryLeave(() => WidgetEditDecision.Cancel);
            Hide();
            ShowInTaskbar = false;
        }

        /// <summary>
        /// Restores and activates the main window while preventing overlapping restore operations.
        /// </summary>
        private void RestoreFromTray()
        {
            if (IsDisposed ||
                Disposing)
            {
                return;
            }

            // Defer restoration until the NotifyIcon event has completed to avoid
            // reentrant WinForms visibility and resize changes.
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed ||
                    Disposing)
                {
                    return;
                }

                restoringFromTray = true;

                try
                {
                    ShowInTaskbar = true;

                    if (!Visible)
                    {
                        Show();
                    }

                    WindowState =
                        FormWindowState.Normal;

                    // Explicitly restore the native window from its minimized state.
                    ShowWindow(
                        Handle,
                        SW_RESTORE);

                    BringToFront();
                    Activate();

                    SetForegroundWindow(
                        Handle);

                    if (showingWidgets && !showingVisitor) widgetEditSession?.Begin();
                    UpdateCurrentWallpaperDisplay();
                    // Repaint the entire restored surface, including child controls.
                    // The layered window can retain stale pixels after hiding and
                    // recreating its taskbar handle; the widget sidebar needs this
                    // just as the native folder edit does. Preserve focus and selection.
                    Refresh();
                }
                finally
                {
                    restoringFromTray = false;
                }
            }));
        }

        /// <summary>
        /// Updates the tray action text to match the user&apos;s manual pause state.
        /// </summary>
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal bool RecoveryRequested {get;private set;}
        private ToolStripItem? launcherRecoveryItem;
        private void OpenLauncherRecovery()
        {
            var context=widgetManager.LauncherContext;var scopes=context?.Widgets.Select(w=>LauncherDialogs.Begin(null,context.ProjectWidget(w.Id).Binding)).ToArray()??[];
            try{if(LauncherDialogs.Message(this,Localization.Get("RecoveryOpenConfirm"),Localization.Get("RecoveryTitle"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            RecoveryRequested=true;exitRequested=true;Close();if(!IsDisposed){RecoveryRequested=false;exitRequested=false;}}
            finally{foreach(var scope in scopes.Reverse())scope.Dispose();}
        }
        private void UpdateTrayPauseText()
        {
            if (VisitorFolderActive) { trayPauseItem.Text = Localization.Get(visitorMode!.Settings.SlideshowPaused ? "ResumeSlideshow" : "PauseSlideshow"); return; }
            if (wallpaperOwnership.Mode == WallpaperOperatingMode.VideoWallpaper)
            {
                trayPauseItem.Text = Localization.Get(((videoWallpaper?.PauseReasons ?? VideoPauseReason.None) & VideoPauseReason.Manual) != 0 ? "VideoResume" : "VideoPause");
                return;
            }
            trayPauseItem.Text =
                slideshowPaused
                ? Localization.Get("ResumeSlideshow")
                : Localization.Get("PauseSlideshow");
        }
    }
}
