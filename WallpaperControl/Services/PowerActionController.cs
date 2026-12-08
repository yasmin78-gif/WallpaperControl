namespace WallpaperControl;

internal interface IPowerActionService
{
    // Returns a localization key, or null when supported. Execution must recheck.
    string? UnavailableReason(PowerAction action);
    Task ExecuteAsync(PowerAction action);
}

internal enum PowerActionResult { Suppressed, Cancelled, Unavailable, Requested, Failed }

/// <summary>One gate shared by all instances; never queue a second system action.</summary>
internal sealed class PowerActionController(IPowerActionService service)
{
    private int busy;
    private long nextAllowed;
    internal bool Busy => Volatile.Read(ref busy) != 0;
    internal string? LastError { get; private set; }
    internal async Task<PowerActionResult> RequestAsync(PowerWidgetSettings value, Func<bool> blocked,
        Func<PowerAction, Task<bool>> confirm)
    {
        if (blocked() || !value.Enabled || !Enum.IsDefined(value.Action) || Environment.TickCount64 < Interlocked.Read(ref nextAllowed)
            || Interlocked.CompareExchange(ref busy, 1, 0) != 0) return PowerActionResult.Suppressed;
        var snapshot = value.Clone();
        try
        {
            LastError = service.UnavailableReason(snapshot.Action);
            if (LastError != null) return PowerActionResult.Unavailable;
            if (snapshot.Confirm && !await confirm(snapshot.Action)) return PowerActionResult.Cancelled;
            if (blocked()) return PowerActionResult.Suppressed;
            LastError = service.UnavailableReason(snapshot.Action);
            if (LastError != null) return PowerActionResult.Unavailable;
            await service.ExecuteAsync(snapshot.Action);
            return PowerActionResult.Requested;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or UnauthorizedAccessException)
        { LastError = "PowerFailed"; AppLogger.Warning("Power-Widget request", ex); return PowerActionResult.Failed; }
        finally
        {
            Interlocked.Exchange(ref nextAllowed, Environment.TickCount64 + 1500);
            Volatile.Write(ref busy, 0);
        }
    }
}
