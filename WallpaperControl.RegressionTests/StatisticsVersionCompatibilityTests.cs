extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

internal static class StatisticsVersionCompatibilityTests
{
    internal static void Run(string oldManagedAssembly, Action<bool, string> check)
    {
        string root = Path.Combine(Path.GetTempPath(), "WallpaperControl.Statistics270-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var context = new AssemblyLoadContext("statistics-270-" + Guid.NewGuid().ToString("N"), true);
        try
        {
            // Only old explicit-path storage methods are invoked, never its app entry point.
            var old = context.LoadFromAssemblyPath(Path.GetFullPath(oldManagedAssembly));
            check(old.GetName().Version == new Version(2, 7, 0, 0), "Inspected old statistics assembly is 2.7.0");
            var model = old.GetType("WallpaperControl.PersistentStatisticsData", true)!;
            var store = old.GetType("WallpaperControl.StatisticsStorage", true)!;
            var seed = new App.PersistentStatisticsData
            {
                StartedAt = new(2020, 1, 1), DailyTrackingStartedAt = new(2020, 1, 2), RecurrenceTrackingStartedAt = new(2020, 1, 3), LastCountedWallpaperPath = "synthetic-missing.png",
                Wallpapers = [new() { Path = "synthetic-missing.png", Views = 17, LastShown = new(2020, 2, 1), DailyViews = new() { ["2020-02-01"] = 17 }, RecurrenceCount = 3, TotalRecurrenceSeconds = 12345 }]
            };
            var oldData = JsonSerializer.Deserialize(JsonSerializer.Serialize(seed), model)!;
            string path = Path.Combine(root, "statistics.json");
            store.GetMethod("SaveData", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, [path, oldData]);
            byte[] original = File.ReadAllBytes(path);
            var current = new App.WallpaperStatistics(storagePath: path); current.Load(); current.RecordView("SYNTHETIC-MISSING.PNG");
            check(current.CanWrite && current.ViewCounts[seed.LastCountedWallpaperPath] == 17 && current.StartedAt == seed.StartedAt && current.DailyStartedAt == seed.DailyTrackingStartedAt && current.RecurrenceStartedAt == seed.RecurrenceTrackingStartedAt, "Actual 2.7.0 JSON loads without migration, date reset or recount");
            check(current.Save() && original.SequenceEqual(File.ReadAllBytes(path)), "Unchanged 2.7.0 document remains byte-exact on shutdown");
            current.RecordView("new-synthetic.png");
            var data = App.StatisticsStorage.Load(path); var historical = data.Wallpapers.Single(w => w.Path == seed.LastCountedWallpaperPath);
            check(historical.Views == 17 && historical.LastShown == seed.Wallpapers[0].LastShown && historical.DailyViews["2020-02-01"] == 17 && historical.RecurrenceCount == 3 && historical.TotalRecurrenceSeconds == 12345 && original.SequenceEqual(File.ReadAllBytes(path + ".bak")), "Version change preserves every historical field and original backup");
            object roundTrip = store.GetMethod("ReadData", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, [path])!;
            check(JsonSerializer.Serialize(roundTrip, model).Contains("new-synthetic.png", StringComparison.Ordinal), "Old 2.7.0 reader still understands unchanged JSON format after new save");
        }
        finally { context.Unload(); Directory.Delete(root, true); }
    }
}
