using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("WallpaperControl.RegressionTests")]
[assembly: InternalsVisibleTo("WallpaperControl.Remote.Tests")]
#if MARKETING_EXPORT
[assembly: InternalsVisibleTo("WallpaperControl.MarketingWidgetExport")]
[assembly: System.Reflection.AssemblyMetadata("MarketingExport", "true")]
#endif
