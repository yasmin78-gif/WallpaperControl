using System.Text.Json;
using System.Text.Json.Serialization;

namespace WallpaperControl;

internal enum PowerAction { Shutdown, Sleep, Hibernate, Restart, Lock, SignOut }

internal sealed class PowerWidgetSettings
{
    [JsonRequired] public Guid Id { get; set; } = Guid.NewGuid();
    public bool Enabled { get; set; } = true;
    public bool Locked { get; set; }
    [JsonRequired] public PowerAction Action { get; set; }
    public string Title { get; set; } = "";
    public bool ShowTitle { get; set; } = true;
    public bool Confirm { get; set; } = true;
    public Point Location { get; set; } = new(80, 180);
    public int IconSize { get; set; } = 24;
    public int ButtonSize { get; set; } = 58;
    public int? IconArgb { get; set; }
    public int? BackgroundArgb { get; set; }
    public int OpacityPercent { get; set; } = 100;
    public SystemWidgetStyle Style { get; set; } = SystemWidgetStyle.Minimal;

    internal PowerWidgetSettings Clone() => (PowerWidgetSettings)MemberwiseClone();
    internal PowerWidgetSettings Duplicate()
    {
        var copy = Clone(); copy.Id = Guid.NewGuid(); copy.Location = new(Location.X + 24, Location.Y + 24); return copy;
    }
    internal string Caption(string language) => string.IsNullOrWhiteSpace(Title) ? Localization.Get("Power" + Action, language) : Title;
    internal static List<PowerWidgetSettings> Parse(string json)
    {
        var values = JsonSerializer.Deserialize<List<PowerWidgetSettings>>(json) ?? throw new JsonException("Missing Power-Widget collection.");
        HashSet<Guid> ids = [];
        foreach (var value in values)
        {
            // Do not silently turn an unknown saved action into a shutdown button.
            if (value == null || value.Id == Guid.Empty || !ids.Add(value.Id) || !Enum.IsDefined(value.Action))
                throw new JsonException("Invalid Power-Widget identity/action.");
            value.Title = (value.Title ?? "")[..Math.Min(value.Title?.Length ?? 0, 120)];
            value.IconSize = Math.Clamp(value.IconSize, 16, 96);
            value.ButtonSize = Math.Clamp(value.ButtonSize, 40, 160);
            value.OpacityPercent = Math.Clamp(value.OpacityPercent, 0, 100);
            if (!Enum.IsDefined(value.Style)) value.Style = SystemWidgetStyle.Minimal;
        }
        return values;
    }
}
