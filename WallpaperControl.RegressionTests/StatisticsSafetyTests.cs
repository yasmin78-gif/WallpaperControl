extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;

// Set before the first Localization/Settings access in the selected process.
internal sealed class StatisticsRegressionIsolation : IDisposable
{
    internal const string InheritedHiveVariable = "WALLPAPERCONTROL_REGRESSION_HKCU";
    private readonly string keyPath;
    private readonly bool ownsHive;
    private readonly RegistryKey key;
    private static readonly IntPtr Hkcu = new(unchecked((int)0x80000001));
    [DllImport("advapi32.dll")] private static extern int RegOverridePredefKey(IntPtr source, IntPtr replacement);
    internal StatisticsRegressionIsolation()
    {
        var inherited = Environment.GetEnvironmentVariable(InheritedHiveVariable);
        ownsHive = inherited == null;
        keyPath = inherited ?? "Software\\WallpaperControl.StatisticsIsolation-" + Guid.NewGuid().ToString("N");
        const string prefix = "Software\\WallpaperControl.StatisticsIsolation-";
        if (!keyPath.StartsWith(prefix, StringComparison.Ordinal) || !Guid.TryParseExact(keyPath[prefix.Length..], "N", out _)) throw new ArgumentException("Isolated inherited test hive required.");
        key = ownsHive ? Registry.CurrentUser.CreateSubKey(keyPath) : Registry.CurrentUser.OpenSubKey(keyPath, true) ?? throw new IOException("Inherited test hive missing");
        int error = RegOverridePredefKey(Hkcu, key.Handle.DangerousGetHandle());
        if (error != 0) throw new System.ComponentModel.Win32Exception(error);
        Environment.SetEnvironmentVariable(InheritedHiveVariable, keyPath);
    }
    public void Dispose()
    {
        int error = RegOverridePredefKey(Hkcu, IntPtr.Zero);
        if (error != 0) throw new System.ComponentModel.Win32Exception(error);
        key.Dispose();
        if (ownsHive) { Environment.SetEnvironmentVariable(InheritedHiveVariable, null); Registry.CurrentUser.DeleteSubKeyTree(keyPath, false); }
    }
}

internal static class StatisticsSafetyTests
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private sealed class Profile : IDisposable
    {
        internal readonly string Root = Path.Combine(Path.GetTempPath(), "WallpaperControl.LauncherIntegration-" + Guid.NewGuid().ToString("N"));
        internal string PathName => Path.Combine(Root, "statistics.json");
        internal string Key => App.LauncherAggregateContext.RegistryPrefix + System.IO.Path.GetFileName(Root).Split('-').Last();
        internal Profile() { Directory.CreateDirectory(Root); }
        internal string Image(string name)
        {
            string path = Path.Combine(Root, name + ".png");
            if (!File.Exists(path)) using (var bitmap = new System.Drawing.Bitmap(2, 2)) bitmap.Save(path);
            return path;
        }
        internal App.PersistentStatisticsData Seed()
        {
            var data = new App.PersistentStatisticsData
            {
                StartedAt = new DateTime(2020, 1, 1), DailyTrackingStartedAt = new DateTime(2020, 1, 2),
                RecurrenceTrackingStartedAt = new DateTime(2020, 1, 3), LastCountedWallpaperPath = Image("A"),
                Wallpapers = new[] { ("A", 37), ("B", 12), ("C", 8) }.Select((x, i) => new App.PersistentWallpaperStatistics
                {
                    Path = Image(x.Item1), Views = x.Item2, LastShown = new DateTime(2020, 2, i + 1),
                    DailyViews = new() { ["2020-02-01"] = x.Item2 - 1, ["2020-02-02"] = 1 },
                    RecurrenceCount = 2, TotalRecurrenceSeconds = 1234 + i
                }).ToList()
            };
            App.StatisticsStorage.SaveData(PathName, data); return data;
        }
        internal App.WallpaperStatistics Stats() => new(storagePath: PathName);
        public void Dispose() { Registry.CurrentUser.DeleteSubKeyTree(Key, false); Directory.Delete(Root, true); }
    }
    private static object? Invoke(object target, string method, params object?[] values) => target.GetType().GetMethod(method, Flags)!.Invoke(target, values);
    private static void Set(object target, string name, object value) => target.GetType().GetField(name, Flags)!.SetValue(target, value);
    private static bool Historical(App.WallpaperStatistics s, App.PersistentStatisticsData data) =>
        s.StartedAt == data.StartedAt && s.DailyStartedAt == data.DailyTrackingStartedAt && s.RecurrenceStartedAt == data.RecurrenceTrackingStartedAt &&
        data.Wallpapers.All(w => s.ViewCounts[w.Path] == w.Views && s.LastShown[w.Path] == w.LastShown &&
            s.DailyViewCounts[w.Path].OrderBy(p => p.Key).SequenceEqual(w.DailyViews.OrderBy(p => p.Key)) &&
            s.RecurrenceCounts[w.Path] == w.RecurrenceCount && s.RecurrenceSeconds[w.Path] == w.TotalRecurrenceSeconds);

    internal static void Run(Action<bool, string> check)
    {
        App.Localization.RefreshAvailableLanguages();
        using (var f = new Profile())
        {
            var seed = f.Seed(); var before = File.ReadAllBytes(f.PathName); var s = f.Stats();
            s.RecordView(f.Image("early")); s.Remove(seed.Wallpapers[0].Path); s.Reset(null);
            check(s.LoadState == App.StatisticsLoadState.NotLoaded && !s.Save() && s.ViewCounts.Count == 0 && before.SequenceEqual(File.ReadAllBytes(f.PathName)), "All early operations are inert and cannot persist or queue counts");
            s.Load(); check(s.LoadState == App.StatisticsLoadState.Primary && Historical(s, seed), "Full historical fields load before any counting");
            s.RecordView(seed.LastCountedWallpaperPath!.ToUpperInvariant());
            check(Historical(s, seed) && s.Save() && !File.Exists(f.PathName + ".bak"), "Known current image is not recounted and clean shutdown does not rotate backup");
            s.RecordView(f.Image("new")); check(s.LastSaveSucceeded == true && Historical(s, seed) && s.ViewCounts.Count == 4, "Exactly one new image is added without changing any historical field");
            var backup = File.ReadAllBytes(f.PathName + ".bak");
            for (int i = 0; i < 4; i++) { s = f.Stats(); s.Load(); s.RecordView(f.Image("new")); check(s.Save() && Historical(s, seed) && backup.SequenceEqual(File.ReadAllBytes(f.PathName + ".bak")), "Repeated start/exit preserves fields and the older meaningful backup " + i); }
            File.Delete(seed.Wallpapers[2].Path);
            s = f.Stats(); s.Load();
            check(Historical(s, seed), "Missing external image retains all historical fields on load");
            s.RecordView(f.Image("renamed")); check(s.ViewCounts.Count == 5 && s.ViewCounts.ContainsKey(seed.Wallpapers[0].Path), "Changed path creates independent identity; absent files are not deleted");
        }
        using (var f = new Profile())
        {
            var s = f.Stats(); s.Load(); check(s.LoadState == App.StatisticsLoadState.FirstProfile && s.CanWrite && !File.Exists(f.PathName) && s.Save() && App.StatisticsStorage.Load(f.PathName).Wallpapers.Count == 0, "Only verified missing files form a writable first profile; clean exit persists its tracking beginnings");
            s.RecordView(f.Image("first")); check(s.LastSaveSucceeded == true && App.StatisticsStorage.LoadResult(f.PathName).State == App.StatisticsLoadState.Primary, "First real view creates a complete compatible document");
        }
        using (var f = new Profile())
        {
            var seed = f.Seed(); File.Copy(f.PathName, f.PathName + ".bak"); File.WriteAllText(f.PathName, "broken-primary");
            var backup = File.ReadAllBytes(f.PathName + ".bak"); var s = f.Stats(); s.Load();
            check(s.LoadState == App.StatisticsLoadState.Backup && Historical(s, seed) && File.ReadAllText(f.PathName) == "broken-primary", "Backup load preserves damaged primary evidence in place");
            s.RecordView(f.Image("recovered")); check(s.LastSaveSucceeded == true && backup.SequenceEqual(File.ReadAllBytes(f.PathName + ".bak")), "First recovered save cannot rotate damaged primary over good backup");
            s.Save(); s.Save(); check(backup.SequenceEqual(File.ReadAllBytes(f.PathName + ".bak")) && Directory.GetFiles(f.Root, "*.corrupt-*").Length == 1, "Clean repeated saves retain good backup and one independent damaged copy");
        }
        foreach (string mutation in new[] { "syntax", "empty", "null", "missing", "invalid-date", "invalid-day", "duplicate-path", "negative-views", "partial-recurrence", "unknown-field", "duplicate-json", "null-list", "invalid-utf8" })
        using (var f = new Profile())
        {
            f.Seed(); var node = JsonNode.Parse(File.ReadAllText(f.PathName))!;
            switch (mutation)
            {
                case "syntax": File.WriteAllText(f.PathName, "broken"); break;
                case "empty": File.WriteAllText(f.PathName, "{}"); break;
                case "null": File.WriteAllText(f.PathName, "null"); break;
                case "missing": node.AsObject().Remove("DailyTrackingStartedAt"); break;
                case "invalid-date": node["StartedAt"] = "0001-01-01T00:00:00"; break;
                case "invalid-day": node["Wallpapers"]![0]!["DailyViews"]!["bad"] = 0; break;
                case "duplicate-path": node["Wallpapers"]!.AsArray().Add(node["Wallpapers"]![0]!.DeepClone()); break;
                case "negative-views": node["Wallpapers"]![0]!["Views"] = -1; break;
                case "partial-recurrence": node["Wallpapers"]![0]!["RecurrenceCount"] = 0; break;
                case "unknown-field": node["FutureHistory"] = 1; break;
                case "duplicate-json": File.WriteAllText(f.PathName, File.ReadAllText(f.PathName).Replace("\"Views\": 37", "\"Views\": 37, \"Views\": 1")); break;
                case "null-list": node["Wallpapers"] = null; break;
                case "invalid-utf8":
                    node["LastCountedWallpaperPath"] = "BADENCODING_SENTINEL";
                    var bytes = System.Text.Encoding.UTF8.GetBytes(node.ToJsonString());
                    int marker = bytes.AsSpan().IndexOf(System.Text.Encoding.UTF8.GetBytes("BADENCODING_SENTINEL"));
                    bytes[marker] = 255; File.WriteAllBytes(f.PathName, bytes); break;
            }
            if (mutation is not ("syntax" or "empty" or "null" or "duplicate-json" or "invalid-utf8")) File.WriteAllText(f.PathName, node.ToJsonString());
            var original = File.ReadAllBytes(f.PathName); var s = f.Stats(); s.Load();
            check(s.LoadState == App.StatisticsLoadState.Unavailable && !s.CanWrite, "Invalid or incomplete history is unavailable, not first profile: " + mutation);
            for (int i = 0; i < 3; i++) { s.RecordView(f.Image("blocked")); s.Remove("any"); s.Reset(null); check(!s.Save() && original.SequenceEqual(File.ReadAllBytes(f.PathName)), "Blocked operation retains exact damaged original " + mutation + "/" + i); s.Load(); }
            check(Directory.GetFiles(f.Root, "*.corrupt-*").Length == 1, "Retry does not multiply damage evidence: " + mutation);
        }
        using (var f = new Profile())
        {
            f.Seed(); File.Copy(f.PathName, f.PathName + ".bak"); var original = File.ReadAllBytes(f.PathName); var backup = File.ReadAllBytes(f.PathName + ".bak"); var s = f.Stats();
            using (var hold = new FileStream(f.PathName, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            { s.Load(); check(!s.CanWrite && s.LoadState == App.StatisticsLoadState.Unavailable && !s.Save(), "Unreadable primary cannot acquire an assumed missing-file write token, even with readable backup"); }
            s.Load(); check(s.LoadState == App.StatisticsLoadState.Primary && s.CanWrite, "Explicit retry after transient read error loads confirmed history");
            using (var hold = new FileStream(f.PathName, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { s.RecordView(f.Image("pending")); check(s.LastSaveSucceeded == false, "Write lock yields observable failure"); }
            check(original.SequenceEqual(File.ReadAllBytes(f.PathName)) && backup.SequenceEqual(File.ReadAllBytes(f.PathName + ".bak")), "Failed write retains both original generations");
            check(s.Save() && App.StatisticsStorage.Load(f.PathName).Wallpapers.Count == 4 && Directory.GetFiles(f.Root, "*.tmp").Length == 0, "Retry saves pending complete state after lock release");
            using (var main = new FileStream(f.PathName, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            using (var back = new FileStream(f.PathName + ".bak", FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { var blocked = f.Stats(); blocked.Load(); check(!blocked.CanWrite && !blocked.Save(), "Both locked files remain unavailable without mutation"); }
        }
        using (var f = new Profile())
        {
            f.Seed(); var first = f.Stats(); var stale = f.Stats(); first.Load(); stale.Load(); first.RecordView(f.Image("first")); var confirmed = File.ReadAllBytes(f.PathName); var backup = File.ReadAllBytes(f.PathName + ".bak");
            stale.RecordView(f.Image("stale")); check(stale.LastSaveSucceeded == false && confirmed.SequenceEqual(File.ReadAllBytes(f.PathName)) && backup.SequenceEqual(File.ReadAllBytes(f.PathName + ".bak")), "Deterministic independent stale writer is rejected before primary or backup mutation");
            check(!stale.Save() && confirmed.SequenceEqual(File.ReadAllBytes(f.PathName)), "Repeated stale save cannot replace confirmed history");
            stale.Load(); stale.RecordView(f.Image("after-reload")); check(stale.LastSaveSucceeded == true && App.StatisticsStorage.Load(f.PathName).Wallpapers.Count == 5, "Explicit fresh load acquires current token; early stale count is not blindly replayed");
        }
        using (var f = new Profile())
        {
            f.Seed(); var s = f.Stats(); s.Load(); s.Remove(f.Image("B").ToUpperInvariant());
            var reloaded = f.Stats(); reloaded.Load(); check(reloaded.ViewCounts.Count == 2 && !reloaded.ViewCounts.ContainsKey(f.Image("B")), "Confirmed removal persists only selected identity");
            s.Reset(f.Image("A")); reloaded = f.Stats(); reloaded.Load(); reloaded.RecordView(f.Image("A")); check(reloaded.ViewCounts.Count == 0 && reloaded.StartedAt == s.StartedAt, "Explicit reset persists tracking dates and last-counted suppression");
        }
        foreach (var encoding in new System.Text.Encoding[] { new System.Text.UTF8Encoding(true), new System.Text.UnicodeEncoding(false, true), new System.Text.UnicodeEncoding(true, true), new System.Text.UTF32Encoding(false, true), new System.Text.UTF32Encoding(true, true) })
        using (var f = new Profile())
        {
            var seed = f.Seed(); string json = File.ReadAllText(f.PathName); File.WriteAllText(f.PathName, json, encoding);
            var original = File.ReadAllBytes(f.PathName); var s = f.Stats(); s.Load();
            check(s.CanWrite && Historical(s, seed) && s.Save() && original.SequenceEqual(File.ReadAllBytes(f.PathName)), "Existing BOM encoding retains old loader compatibility and exact bytes: " + encoding.WebName);
        }
        using (var f = new Profile())
        {
            var seed = f.Seed(); DateTime now = new(2026, 12, 7, 9, 0, 0); var s = new App.WallpaperStatistics(() => now, storagePath: f.PathName); s.Load(); s.RecordView(f.Image("B"));
            var old = seed.Wallpapers[1];
            check(s.ViewCounts[old.Path] == old.Views + 1 && s.LastShown[old.Path] == now && s.DailyViewCounts[old.Path]["2026-12-07"] == 1 && old.DailyViews.All(p => s.DailyViewCounts[old.Path][p.Key] == p.Value) && s.RecurrenceCounts[old.Path] == old.RecurrenceCount + 1 && s.RecurrenceSeconds[old.Path] == old.TotalRecurrenceSeconds + (now - old.LastShown).TotalSeconds, "Different already-known image adds exactly one view/day/recurrence while retaining prior aggregates");
            check(App.StatisticsStorage.Load(f.PathName).LastCountedWallpaperPath == old.Path && s.StartedAt == seed.StartedAt, "Last-counted identity and historical tracking beginning survive changed image");
        }
        using (var f = new Profile())
        {
            f.Seed(); File.WriteAllText(f.PathName + ".bak", "damaged-backup"); var s = f.Stats(); s.Load(); s.RecordView(f.Image("next"));
            check(s.LastSaveSucceeded == true && Directory.GetFiles(f.Root, "statistics.json.bak.corrupt-*").Any(p => File.ReadAllText(p) == "damaged-backup") && App.StatisticsStorage.Load(f.PathName + ".bak").Wallpapers.Count == 3, "Rotating a valid primary preserves an independently damaged backup as evidence");
        }
        using (var f = new Profile())
        {
            File.WriteAllText(f.PathName, "broken"); var s = f.Stats(); s.Load(); File.Delete(f.PathName); s.Load();
            check(!s.CanWrite && s.LoadState == App.StatisticsLoadState.Unavailable, "Damage evidence prevents a later missing-file retry from silently becoming a first profile");
        }
        using (var f = new Profile())
        {
            Directory.CreateDirectory(f.PathName); var s = f.Stats(); s.Load(); check(!s.CanWrite && !s.Save(), "Directory/access failure at document path is never a missing first profile");
        }
        using (var f = new Profile())
        {
            f.Seed(); using var loaded = new Barrier(2); using var firstDone = new ManualResetEventSlim(); bool firstSaved = false, staleRejected = false;
            var first = Task.Run(() => { var s = f.Stats(); s.Load(); if (!loaded.SignalAndWait(5000)) throw new TimeoutException(); s.RecordView(f.Image("thread-first")); firstSaved = s.LastSaveSucceeded == true; firstDone.Set(); });
            var stale = Task.Run(() => { var s = f.Stats(); s.Load(); if (!loaded.SignalAndWait(5000) || !firstDone.Wait(5000)) throw new TimeoutException(); s.RecordView(f.Image("thread-stale")); staleRejected = s.LastSaveSucceeded == false; });
            check(Task.WaitAll([first, stale], 10000) && firstSaved && staleRejected && App.StatisticsStorage.Load(f.PathName).Wallpapers.Count == 4, "Independent thread-owned snapshots deterministically interleave load/save without losing the winner");
        }
        Exception? failure = null; var thread = new Thread(() => { try { ActiveStartup(check); Dialogs(check); } catch (Exception ex) { failure = ex; } });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join(); if (failure != null) throw new Exception("Active MainForm/confirmation regression failed", failure);
    }

    private static void ActiveStartup(Action<bool, string> check)
    {
        foreach (bool same in new[] { true, false })
        using (var f = new Profile())
        {
            var seed = f.Seed(); string current = same ? f.Image("A") : f.Image("new"); var s = f.Stats(); int queries = 0;
            for (int cycle = 0; cycle < 3; cycle++)
            {
                using var manager = new App.WidgetManager(() => { }, registryPath: f.Key, notesStore: new App.NotesStore(Path.Combine(f.Root, "notes.json")));
                using var main = new App.MainForm(manager, new App.MainFormStatisticsIsolation(f.Root, s, () =>
                {
                    queries++; if (s.LoadState != App.StatisticsLoadState.Primary) throw new Exception("Wallpaper callback before confirmed statistics load"); return current;
                }));
                check((bool)main.GetType().GetField("servicesEnabled", Flags)!.GetValue(main)! && queries > 0 && Historical(s, seed), "Real constructor and visitor/status chain execute with active statistics after load " + same + "/" + cycle);
                check(s.ViewCounts.Count == (same ? 3 : 4) && (same || s.ViewCounts[current] == 1), "Active startup current image counted exactly as required " + same + "/" + cycle);
                byte[] raw = File.ReadAllBytes(f.PathName); byte[]? backup = File.Exists(f.PathName + ".bak") ? File.ReadAllBytes(f.PathName + ".bak") : null;
                for (int i = 0; i < 5; i++) Invoke(main, "RefreshWallpaperUi");
                check(raw.SequenceEqual(File.ReadAllBytes(f.PathName)), "Actual UI polling without image change performs no statistics write");
                Set(main, "exitRequested", true); var closing = new FormClosingEventArgs(CloseReason.ApplicationExitCall, false); Invoke(main, "OnFormClosing", closing);
                check(!closing.Cancel && raw.SequenceEqual(File.ReadAllBytes(f.PathName)) && (backup == null ? !File.Exists(f.PathName + ".bak") : backup.SequenceEqual(File.ReadAllBytes(f.PathName + ".bak"))), "Real closing path keeps unchanged document and meaningful backup");
                s = f.Stats();
            }
        }
        using (var f = new Profile())
        {
            File.WriteAllText(f.PathName, "{}"); var s = f.Stats(); int warnings = 0;
            using var manager = new App.WidgetManager(() => { }, registryPath: f.Key, notesStore: new App.NotesStore(Path.Combine(f.Root, "notes.json")));
            using var main = new App.MainForm(manager, new App.MainFormStatisticsIsolation(f.Root, s, () => f.Image("visible"), Warning: text => { if (text == "StatisticsPersistenceUnavailable") throw new Exception("Unlocalized warning"); warnings++; }));
            Invoke(main, "ShowStatisticsFailureIfNeeded"); Invoke(main, "ShowStatisticsFailureIfNeeded");
            check(warnings == 1 && !((Button)main.GetType().GetField("statisticsButton", Flags)!.GetValue(main)!).Enabled && !s.CanWrite && File.ReadAllText(f.PathName) == "{}", "Invalid statistics show one localized failure, not a usable empty dashboard");
        }
        using (var f = new Profile())
        {
            var seed = f.Seed(); File.Copy(f.PathName, f.PathName + ".bak"); File.WriteAllText(f.PathName, "broken"); var s = f.Stats(); string? warning = null;
            using var manager = new App.WidgetManager(() => { }, registryPath: f.Key, notesStore: new App.NotesStore(Path.Combine(f.Root, "notes.json")));
            using var main = new App.MainForm(manager, new App.MainFormStatisticsIsolation(f.Root, s, () => f.Image("A"), Warning: text => warning = text));
            Invoke(main, "ShowStatisticsFailureIfNeeded");
            check(s.LoadState == App.StatisticsLoadState.Backup && Historical(s, seed) && warning == App.Localization.Get("StatisticsBackupLoaded") && warning != "StatisticsBackupLoaded", "Fallback informs user of backup provenance and possible missing newer counts");
        }
    }

    private static void Dialogs(Action<bool, string> check)
    {
        using var f = new Profile(); var seed = f.Seed(); var s = f.Stats(); s.Load();
        using var form = new App.StatisticsForm(false, 100, s.ViewCounts, s.LastShown, s.DailyViewCounts,
            s.RecurrenceCounts, s.RecurrenceSeconds, f.Root, seed.StartedAt, seed.DailyTrackingStartedAt, seed.RecurrenceTrackingStartedAt,
            removeFromStatistics: s.Remove, resetStatistics: () => s.Reset(f.Image("A")));
        // Selection is exercised through the real ListView/row projection, not a service substitute.
        var list = (ListView)form.GetType().GetFields(Flags).First(field => typeof(ListView).IsAssignableFrom(field.FieldType)).GetValue(form)!;
        _ = list.Handle; list.Items[0].Selected = true;
        byte[] before = File.ReadAllBytes(f.PathName);
        form.ConfirmStatisticsChangeForTests = (_, _) => DialogResult.No;
        Invoke(form, "RemoveSelectedWallpaperFromStatistics"); Invoke(form, "ResetButton_Click", null, EventArgs.Empty);
        check(before.SequenceEqual(File.ReadAllBytes(f.PathName)) && Historical(s, seed), "Real remove/reset confirmation cancellation changes no fields or files");
        form.ConfirmStatisticsChangeForTests = (_, _) => DialogResult.Yes;
        Invoke(form, "RemoveSelectedWallpaperFromStatistics"); check(s.ViewCounts.Count == 2 && App.StatisticsStorage.Load(f.PathName).Wallpapers.Count == 2, "Real remove confirmation persists one selected identity");
        Invoke(form, "ResetButton_Click", null, EventArgs.Empty); check(s.ViewCounts.Count == 0 && App.StatisticsStorage.Load(f.PathName).Wallpapers.Count == 0, "Real reset confirmation persists intentional clear");
    }
}
