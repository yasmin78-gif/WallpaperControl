using System.Text.Json;
using System.Text.Json.Serialization;
namespace WallpaperControl;

// Isolated V2 DTOs: no production persistence or UI integration in Phase 01A.
internal abstract class LauncherData
{
    [JsonExtensionData] public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
internal sealed class LauncherDocument : LauncherData
{
    internal const int CurrentSchemaVersion = 2;
    public int SchemaVersion { get; set; } = CurrentSchemaVersion;
    [JsonRequired] public long Revision { get; set; }
    [JsonRequired] public List<LauncherWidgetSettings> Widgets { get; set; } = [];
    public LauncherMigrationMetadata? Migration { get; set; }
}
internal sealed class LauncherMigrationMetadata : LauncherData
{
    [JsonRequired] public Guid MigrationId { get; set; }
    [JsonRequired] public string SourceHash { get; set; } = "";
    [JsonRequired] public string PlanReference { get; set; } = "";
    [JsonRequired] public string Status { get; set; } = "";
}
internal sealed class LauncherWidgetSettings : LauncherData
{
    [JsonRequired] public Guid Id { get; set; }
    [JsonRequired] public string Name { get; set; } = "";
    public bool Enabled { get; set; }
    public bool Locked { get; set; }
    public LauncherPresentation Presentation { get; set; } = new();
    public LauncherGeometry Geometry { get; set; } = new();
    [JsonRequired] public LauncherContainer Root { get; set; } = new();
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LauncherConversionMetadata? Conversion {get;set;}
}
internal sealed class LauncherPresentation : LauncherData
{
    public SystemWidgetStyle Style { get; set; } = SystemWidgetStyle.Glow;
    public bool ShowNames { get; set; } = true;
    public bool ShowTitle { get; set; } = true;
    public double IconSize { get; set; } = 32;
    public bool LegacyLayout { get; set; } = true;
    public int Columns { get; set; } = 4;
    public double MaximumHeight { get; set; } = 500;
}
internal sealed class LauncherGeometry : LauncherData
{
    public double X { get; set; } = 700;
    public double Y { get; set; } = 500;
    public double Width { get; set; } = 440;
    public double Height { get; set; } = 500;
}
internal sealed class LauncherContainer : LauncherData
{
    [JsonRequired] public List<LauncherItem> Items { get; set; } = [];
}
[JsonConverter(typeof(LauncherItemJsonConverter))]
internal abstract class LauncherItem : LauncherData
{
    [JsonRequired] public Guid Id { get; set; }
    [JsonRequired] public string Name { get; set; } = "";
    public string? CustomIcon { get; set; }
}
internal sealed class SingleLauncherItem : LauncherItem
{
    [JsonRequired] public LauncherLaunchTarget LaunchTarget { get; set; } = new();
}
internal sealed class FolderLauncherItem : LauncherItem
{
    [JsonRequired] public LauncherContainer Content { get; set; } = new();
    public LauncherPresentation? OriginPresentation { get; set; }
    public LauncherGeometry? OriginGeometry { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LauncherConversionMetadata? Conversion {get;set;}
}
// Optional Schema-2 extension. Provenance IDs are not active element identities.
// No content tree is stored here, so repeated conversions do not grow a recursive history.
internal sealed class LauncherConversionProperties:LauncherData { }
internal sealed class LauncherConversionMetadata:LauncherData
{
    [JsonRequired] public int FormatVersion {get;set;}=1;
    public Guid? PreviousWidgetId {get;set;}
    public string? PreviousWidgetName {get;set;}
    public bool? PreviousEnabled {get;set;}
    public bool? PreviousLocked {get;set;}
    public string? FolderIcon {get;set;}
    public LauncherConversionProperties? WidgetProperties {get;set;}
    public LauncherConversionProperties? FolderProperties {get;set;}
}
internal enum LauncherErrorPolicy { Continue, Abort }
internal sealed class MultiLauncherItem : LauncherItem
{
    [JsonRequired] public List<LauncherLaunchJob> Jobs { get; set; } = [];
    public LauncherErrorPolicy ErrorPolicy { get; set; } = LauncherErrorPolicy.Continue;
}
internal sealed class UnknownLauncherItem : LauncherItem
{
    public JsonElement Raw { get; set; }
}
internal sealed class LauncherLaunchJob : LauncherData
{
    [JsonRequired] public Guid Id { get; set; }
    public string? Name { get; set; }
    [JsonRequired] public LauncherLaunchTarget LaunchTarget { get; set; } = new();
    public int DelayAfterMs { get; set; }
    public bool SkipIfRunning { get; set; }
}
internal enum LauncherLaunchTargetKind { Program, Folder, File, Website, ShellShortcut }
internal sealed class LauncherLaunchTarget : LauncherData
{
    [JsonRequired] public LauncherLaunchTargetKind Kind { get; set; }
    [JsonRequired] public string Target { get; set; } = "";
    public string Arguments { get; set; } = "";
    public string? WorkingDirectory { get; set; }
    public bool ManagedShortcut { get; set; }
    public string? CustomIcon { get; set; }
    public string? Favicon { get; set; }
    public string? FaviconFor { get; set; }
}
