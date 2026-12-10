namespace WallpaperControl;

public partial class MainForm
{
    private bool windowsSessionEnding;
    private Task? windowsSessionCloseTask;

    private bool HandleWindowsSessionEnd(ref Message message)
    {
        // A cancelled session end must leave the application and writer alive.
        if (message.Msg != 0x0016 || message.WParam == IntPtr.Zero) return false;
        message.Result = IntPtr.Zero;
        if (windowsSessionEnding) return true;
        windowsSessionEnding = true;
        Enabled = false;
        // A native notification is not guaranteed to have a managed context.
        // All cleanup continuations must retain the owning STA/UI thread.
        var previousContext = SynchronizationContext.Current;
        using var sessionContext = new WindowsFormsSynchronizationContext();
        SynchronizationContext.SetSynchronizationContext(sessionContext);
        try
        {
            windowsSessionCloseTask = FinishWindowsSessionAsync(message.LParam);
            // Windows may terminate the process once WM_ENDSESSION returns.
            // Finish persistence/draining before returning, while guarded UI
            // callbacks keep tracked work alive instead of deadlocking a join.
            while (!windowsSessionCloseTask.IsCompleted)
            { Application.DoEvents(); Thread.Sleep(1); }
            windowsSessionCloseTask.GetAwaiter().GetResult();
        }
        finally { SynchronizationContext.SetSynchronizationContext(previousContext); }
        return true;
    }

    private async Task FinishWindowsSessionAsync(IntPtr flags)
    {
        // Assign the owned task before it can complete synchronously.
        await Task.Yield();
        Task launcherDrain = Task.CompletedTask;
        try
        {
            launcherDrain = widgetManager.StopLauncherAsync();
            StopRemoteAccepting();
            SaveWindowPosition();
            if (!statistics.Save()) AppLogger.Info("Windows session end: statistics save failed; existing recovery data retained.");
            wallpaperRefreshTimer.Stop(); automaticUpdateCheckTimer.Stop();
            customSlideshowPreciseTimer.Change(Timeout.Infinite, Timeout.Infinite);
            widgetManager.SetActivitySuspended(true);
            if (servicesEnabled)
            {
                if (visitorMode?.Active == true) await StopVisitorForCloseAsync();
                else
                {
                    ++wallpaperModeRequest; wallpaperOwnership.Close();
                    if (videoWallpaper != null) await videoWallpaper.StopAsync();
                    PersistentDesktopTransitionManager.Shutdown();
                }
            }
        }
        catch (Exception ex) { AppLogger.Warning("Windows session end cleanup failed.", ex); }
        finally
        {
            try { await launcherDrain; }
            catch (Exception ex) { AppLogger.Warning("Windows session end launcher drain failed.", ex); }
            if (!IsDisposed)
            {
                // Complete confirmed session-end, not Close(): Close() would
                // re-enter ordinary async closing and close-to-tray handling.
                Message end = Message.Create(Handle, 0x0016, new IntPtr(1), flags);
                base.WndProc(ref end);
            }
        }
    }
}
