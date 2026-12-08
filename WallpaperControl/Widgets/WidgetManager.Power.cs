namespace WallpaperControl;

internal sealed partial class WidgetManager
{
    private readonly Dictionary<Guid, PowerWidgetForm> powerWindows = [];
    private readonly PowerActionController powerController;
    private bool powerDarkTheme;
    internal Action<Guid, string>? PowerEditRequested { get; set; }
    internal IReadOnlyDictionary<Guid, PowerWidgetForm> PowerWindowsForChecks => powerWindows;

    private void ApplyPowerWidgets(bool restoreLocations)
    {
        foreach (var id in powerWindows.Keys.Except(settings.PowerWidgets.Where(w => w.Enabled).Select(w => w.Id)).ToArray())
        { var window = powerWindows[id]; powerWindows.Remove(id); window.Close(); window.Dispose(); }
        foreach (var value in settings.PowerWidgets.Where(w => w.Enabled))
        {
            if (!powerWindows.TryGetValue(value.Id, out var window))
            {
                Guid id = value.Id;
                window = new(powerController, () => previewMode || activitySuspended || packagePowerSuspended || launcherManagerDisposed, point =>
                {
                    var current = settings.PowerWidgets.FirstOrDefault(w => w.Id == id);
                    if (current == null) return;
                    current.Location = point;
                    if (!previewMode) settings.Save(registryPath);
                });
                window.Apply(value, settings.ClockLanguageCode);
                // Render once before using the actual size for monitor visibility.
                using (var image = window.RenderBitmap(window.DeviceDpi)) window.ClientSize = image.Size;
                window.Location = WidgetSettings.EnsureVisible(value.Location, window.Size);
                RegisterDesktopWidget(window); powerWindows.Add(id, window);
            }
            window.Apply(value, settings.ClockLanguageCode);
            window.ApplyTheme(powerDarkTheme);
            if (restoreLocations) window.Location = WidgetSettings.EnsureVisible(value.Location, window.Size);
            window.ContextMenuStrip?.Dispose();
            ContextMenuStrip menu = new();
            foreach (var (key, command) in new[] { ("PowerConfigure", "configure"), ("PowerDuplicate", "duplicate"), ("PowerDeactivate", "toggle"), ("PowerDelete", "delete") })
                menu.Items.Add(Localization.Get(key, settings.ClockLanguageCode), null, (_, _) => PowerEditRequested?.Invoke(value.Id, command));
            window.ContextMenuStrip = menu;
            ContextMenuTheme.Apply(menu, powerDarkTheme);
            ShowWallpaperWidget(window, window.Location);
        }
    }
    private static List<PowerWidgetSettings> CopyPowerSettings(IEnumerable<PowerWidgetSettings> source, IEnumerable<PowerWidgetSettings>? geometry = null)
    {
        var points = geometry?.ToDictionary(w => w.Id, w => w.Location);
        return source.Select(w => { var copy = w.Clone(); if (points?.TryGetValue(w.Id, out var point) == true) copy.Location = point; return copy; }).ToList();
    }
    private void DisposePowerWidgets()
    {
        foreach (var window in powerWindows.Values) { window.Close(); window.Dispose(); }
        powerWindows.Clear(); PowerEditRequested = null;
    }
    private void ApplyPowerTheme(bool dark)
    {
        powerDarkTheme = dark;
        foreach (var window in powerWindows.Values)
        { window.ApplyTheme(dark); if (window.ContextMenuStrip is { } menu) ContextMenuTheme.Apply(menu, dark); }
    }
}
