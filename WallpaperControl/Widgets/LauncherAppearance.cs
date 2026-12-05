namespace WallpaperControl;
// One layout contract shared by rendering, hit testing, settings and direct resize.
internal static class LauncherAppearance
{
    internal const int MaximumTitleLength=160;
    internal static bool ValidTitle(string? title)=>!string.IsNullOrWhiteSpace(title)&&title.Length<=MaximumTitleLength&&WellFormed(title)&&!title.Any(char.IsControl)&&!title.Any(c=>c is '\u202A' or '\u202B' or '\u202D' or '\u202E' or '\u202C');
    private static bool WellFormed(string title)
    {
        for(int i=0;i<title.Length;i++)if(char.IsSurrogate(title[i])) {if(!char.IsHighSurrogate(title[i])||i+1==title.Length||!char.IsLowSurrogate(title[++i]))return false;}
        return true;
    }
    internal static Point VisibleLocation(Point point,Size size,Rectangle area)=>new(Math.Clamp(point.X,area.Left,Math.Max(area.Left,area.Right-size.Width)),Math.Clamp(point.Y,area.Top,Math.Max(area.Top,area.Bottom-size.Height)));
    internal static Size NormalizeSize(Size value)=>new(Math.Clamp(value.Width,180,2400),Math.Clamp(value.Height,120,1400));
    internal static int CellWidth(LauncherSettings s)=>s.ShowNames?Math.Max(99,s.IconSize+36):Math.Max(76,s.IconSize+28);
    internal static int CellHeight(LauncherSettings s)=>s.IconSize+(s.ShowNames?46:18);
    internal static int HeaderHeight(LauncherSettings s)=>s.ShowTitle?54:28; // Root only; folder navigation will own its own header.
    internal static int Width(LauncherSettings s)=>s.LegacyLayout?Math.Clamp(s.Columns,2,6)*CellWidth(s)+44:NormalizeSize(s.LogicalSize).Width;
    internal static int EffectiveColumns(LauncherSettings s,int width)=>Math.Min(Math.Clamp(s.Columns,2,6),Math.Max(1,(width-44)/CellWidth(s)));
}
internal sealed partial class LauncherAggregateContext
{
    internal Task<LauncherCommitResult> ResizeWidgetAsync(Guid id,LauncherVersion? version,Size was,bool wasLegacy,Size desired)
        =>Enqueue(()=>Execute(version,d=>
        {
            var w=d.Widgets.FirstOrDefault(w=>w.Id==id);
            if(w==null||w.Locked||!CanPresentWidget(w)||w.Geometry.Width!=was.Width||w.Geometry.Height!=was.Height||w.Presentation.LegacyLayout!=wasLegacy)return LauncherOperationDecision.Reject("GeometryChanged");
            var size=LauncherAppearance.NormalizeSize(desired);w.Geometry.Width=size.Width;w.Geometry.Height=size.Height;w.Presentation.LegacyLayout=false;return LauncherOperationDecision.Applied;
        }),Rejected);
}
