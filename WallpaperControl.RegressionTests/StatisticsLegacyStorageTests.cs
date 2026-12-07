using WallpaperControl;
internal static class StatisticsLegacyStorageTests
{
    internal static void Run(Action<bool,string> Check)
    {
    var root = Path.Combine(AppContext.BaseDirectory, "test-data", Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(root);
    var path = Path.Combine(root, "statistics.json");
    // Creates a statistics fixture containing one wallpaper with the requested view count.
    PersistentStatisticsData Data(int views) => new()
    {
        StartedAt = new DateTime(2020,1,1), DailyTrackingStartedAt = new DateTime(2020,1,2), RecurrenceTrackingStartedAt = new DateTime(2020,1,3),
        Wallpapers = new() { new() { Path = @"C:\wallpapers\test.jpg", Views = views, LastShown = new DateTime(2020,2,1) } }
    };
    Check(StatisticsStorage.Load(path).Wallpapers.Count == 0, "Missing files start empty");
    StatisticsStorage.SaveData(path, Data(1));
    Check(StatisticsStorage.Load(path).Wallpapers.Single().Views == 1, "First save round-trips");
    StatisticsStorage.SaveData(path, Data(2));
    Check(StatisticsStorage.Load(path).Wallpapers.Single().Views == 2 &&
          StatisticsStorage.Load(path + ".bak").Wallpapers.Single().Views == 1, "Replacement retains previous version");
    File.WriteAllText(path, "broken json");
    Check(StatisticsStorage.Load(path).Wallpapers.Single().Views == 1, "Corrupt primary recovers backup");
    Check(Directory.GetFiles(root, "statistics.json.corrupt-*").Any(p => File.ReadAllText(p) == "broken json"), "Corrupt bytes preserved");
    StatisticsStorage.SaveData(path, Data(3));
    Check(StatisticsStorage.Load(path).Wallpapers.Single().Views == 3 &&
          StatisticsStorage.Load(path + ".bak").Wallpapers.Single().Views == 1, "Save after recovery preserves good backup");
    File.WriteAllText(path, "null");
    StatisticsStorage.SaveData(path, Data(4));
    Check(StatisticsStorage.Load(path + ".bak").Wallpapers.Single().Views == 1, "Save never backs up corrupt data");
    File.WriteAllText(path, "{\"Wallpapers\":[null]}");
    File.WriteAllText(path + ".bak", "invalid backup");
    Check(StatisticsStorage.LoadResult(path).State == StatisticsLoadState.Unavailable && File.Exists(path) && File.Exists(path + ".bak") &&
          Directory.GetFiles(root, "*.corrupt-*").Length == 4, "Both invalid files and all preserved bytes remain blocked instead of empty fallback");
    StatisticsStorage.SaveData(path, Data(5));
    using (var locked = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
    {
        bool failed = false;
        try { StatisticsStorage.SaveData(path, Data(6)); }
        catch (IOException) { failed = true; }
        Check(failed, "Locked primary is not replaced");
    }
    Check(StatisticsStorage.Load(path).Wallpapers.Single().Views == 5 && Directory.GetFiles(root, "*.tmp").Length == 0,
        "Failed save retains original and cleans temporary file");
    }
}
