using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WallpaperControl
{
    /// <summary>
    /// Defines the persisted JSON statistics document; property names are part of the file format.
    /// </summary>
    internal sealed class PersistentStatisticsData
    {
        public DateTime StartedAt { get; set; }
        public DateTime DailyTrackingStartedAt { get; set; }
        public DateTime RecurrenceTrackingStartedAt { get; set; }
        // Retain this path across restarts so the already visible image is not counted twice.
        public string? LastCountedWallpaperPath { get; set; }
        public List<PersistentWallpaperStatistics> Wallpapers { get; set; } = new();
    }

    /// <summary>
    /// Stores one wallpaper's view counts and accumulated repeat-appearance intervals.
    /// </summary>
    internal sealed class PersistentWallpaperStatistics
    {
        public string Path { get; set; } = "";
        public int Views { get; set; }
        public DateTime LastShown { get; set; }
        // Keys are local calendar dates formatted as yyyy-MM-dd, independent of UI language.
        public Dictionary<string, int> DailyViews { get; set; } = new();
        public int RecurrenceCount { get; set; }
        public double TotalRecurrenceSeconds { get; set; }
    }

    internal enum StatisticsLoadState { NotLoaded, Primary, Backup, FirstProfile, Unavailable }
    internal sealed record StatisticsLoadResult(StatisticsLoadState State, PersistentStatisticsData? Data, string? PrimaryHash)
    {
        internal bool CanWrite => State is StatisticsLoadState.Primary or StatisticsLoadState.Backup or StatisticsLoadState.FirstProfile;
    }

    internal static class StatisticsStorage
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
        private static readonly object WriteGate = new();
        internal static string StatisticsFilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WallpaperControl", "statistics.json");
        internal static string Hash(byte[] bytes) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
        private static byte[]? ReadOptional(string path)
        {
            try { return File.ReadAllBytes(path); }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
        }
        internal static PersistentStatisticsData Load(string path)
        {
            var result = LoadResult(path);
            return result.CanWrite ? result.Data! : throw new IOException("Statistics unavailable; writes are disabled.");
        }
        internal static StatisticsLoadResult LoadResult(string path)
        {
            bool primaryAbsent = false, backupAbsent = false;
            string? primaryHash = null;
            foreach (bool backup in new[] { false, true })
            {
                string candidate = backup ? path + ".bak" : path;
                try
                {
                    var bytes = ReadOptional(candidate);
                    if (bytes == null) { if (backup) backupAbsent = true; else primaryAbsent = true; continue; }
                    if (!backup) primaryHash = Hash(bytes);
                    try { return new(backup ? (primaryAbsent || primaryHash != null ? StatisticsLoadState.Backup : StatisticsLoadState.Unavailable) : StatisticsLoadState.Primary, ReadData(bytes), primaryHash); }
                    catch (JsonException)
                    {
                        // Copy rather than move: failed loads must never look like a new profile on retry.
                        PreserveDamagedFile(candidate, bytes);
                        throw;
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException or JsonException)
                { AppLogger.Warning("Could not load persistent statistics.", ex); }
            }
            if (primaryAbsent && backupAbsent)
            {
                try
                {
                    string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
                    string ancestor = directory;
                    bool originalDirectoryPresent;
                    while (true)
                    {
                        try
                        {
                            if ((File.GetAttributes(ancestor) & FileAttributes.Directory) == 0) throw new IOException("Statistics parent is not a directory.");
                            using var entries = Directory.EnumerateFileSystemEntries(ancestor).GetEnumerator();
                            entries.MoveNext(); // Verify access; Directory.Exists would hide access failures.
                            originalDirectoryPresent = ancestor == directory;
                            break;
                        }
                        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
                        { ancestor = Path.GetDirectoryName(ancestor) ?? throw new IOException("No accessible statistics ancestor."); }
                    }
                    if (!originalDirectoryPresent || !Directory.EnumerateFiles(directory, Path.GetFileName(path) + "*.corrupt-*").Any())
                        return new(StatisticsLoadState.FirstProfile, CreateEmpty(), null);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
                { AppLogger.Warning("Could not establish an empty statistics profile.", ex); }
            }
            return new(StatisticsLoadState.Unavailable, null, primaryHash);
        }
        // Match the old reader's supported BOM encodings without silently replacing invalid
        // bytes inside a wallpaper identity. Malformed encoding is preserved like damaged JSON.
        private static string DecodeText(byte[] bytes)
        {
            System.Text.Encoding encoding = new System.Text.UTF8Encoding(false, true);
            int skip = 0;
            if (bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xFE, 0, 0 })) { encoding = new System.Text.UTF32Encoding(false, true, true); skip = 4; }
            else if (bytes.AsSpan().StartsWith(new byte[] { 0, 0, 0xFE, 0xFF })) { encoding = new System.Text.UTF32Encoding(true, true, true); skip = 4; }
            else if (bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xFE })) { encoding = new System.Text.UnicodeEncoding(false, true, true); skip = 2; }
            else if (bytes.AsSpan().StartsWith(new byte[] { 0xFE, 0xFF })) { encoding = new System.Text.UnicodeEncoding(true, true, true); skip = 2; }
            else if (bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF })) skip = 3;
            try { return encoding.GetString(bytes, skip, bytes.Length - skip); }
            catch (System.Text.DecoderFallbackException ex) { throw new JsonException("Invalid statistics text encoding.", ex); }
        }
        private static PersistentStatisticsData ReadData(byte[] bytes)
        {
            using var json = JsonDocument.Parse(DecodeText(bytes));
            void Require(JsonElement value, string[] fields)
            {
                if (value.ValueKind != JsonValueKind.Object) throw new JsonException("Statistics object required.");
                var names = value.EnumerateObject().Select(p => p.Name).ToArray();
                if (names.Length != fields.Length || !names.ToHashSet(StringComparer.Ordinal).SetEquals(fields))
                    throw new JsonException("Incomplete, duplicate or unknown statistics fields.");
            }
            Require(json.RootElement, ["StartedAt", "DailyTrackingStartedAt", "RecurrenceTrackingStartedAt", "LastCountedWallpaperPath", "Wallpapers"]);
            if (json.RootElement.GetProperty("Wallpapers").ValueKind != JsonValueKind.Array) throw new JsonException("Statistics list required.");
            foreach (var item in json.RootElement.GetProperty("Wallpapers").EnumerateArray())
            {
                Require(item, ["Path", "Views", "LastShown", "DailyViews", "RecurrenceCount", "TotalRecurrenceSeconds"]);
                var daily = item.GetProperty("DailyViews");
                if (daily.ValueKind != JsonValueKind.Object || daily.EnumerateObject().Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != daily.EnumerateObject().Count()) throw new JsonException("Invalid daily statistics.");
            }
            var data = JsonSerializer.Deserialize<PersistentStatisticsData>(json.RootElement, JsonOptions) ?? throw new JsonException("Null statistics.");
            ValidateData(data); return data;
        }
        internal static void ValidateData(PersistentStatisticsData data)
        {
            if (data.StartedAt == default || data.DailyTrackingStartedAt == default || data.RecurrenceTrackingStartedAt == default || data.Wallpapers == null || data.LastCountedWallpaperPath != null && string.IsNullOrWhiteSpace(data.LastCountedWallpaperPath)) throw new JsonException("Invalid tracking metadata.");
            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in data.Wallpapers)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.Path) || !paths.Add(item.Path) || item.Views <= 0 || item.LastShown == default || item.DailyViews == null || item.RecurrenceCount < 0 || !double.IsFinite(item.TotalRecurrenceSeconds) || item.TotalRecurrenceSeconds < 0 || (item.RecurrenceCount == 0) != (item.TotalRecurrenceSeconds == 0)) throw new JsonException("Invalid historical statistics; no partial import.");
                foreach (var day in item.DailyViews)
                    if (day.Value <= 0 || !DateTime.TryParseExact(day.Key, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _)) throw new JsonException("Invalid daily count; no partial import.");
            }
        }
        private static void PreserveDamagedFile(string path, byte[] bytes)
        {
            string hash = Hash(bytes);
            string? existing = Directory.EnumerateFiles(Path.GetDirectoryName(Path.GetFullPath(path))!, Path.GetFileName(path) + ".corrupt-*-" + hash).FirstOrDefault();
            if (existing != null) { if (!File.ReadAllBytes(existing).SequenceEqual(bytes)) throw new IOException("Statistics evidence differs."); return; }
            string evidence = path + ".corrupt-" + DateTime.UtcNow.ToString("yyyyMMddTHHmmssfffffff", System.Globalization.CultureInfo.InvariantCulture) + "-" + hash;
            using var file = new FileStream(evidence, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            file.Write(bytes); file.Flush(true);
        }
        internal static void SaveData(string path, PersistentStatisticsData data) => WriteData(path, data, null, false);
        internal static string SaveData(string path, PersistentStatisticsData data, string? expectedHash) => WriteData(path, data, expectedHash, true);
        private static string WriteData(string path, PersistentStatisticsData data, string? expectedHash, bool compare)
        {
            ValidateData(data);
            lock (WriteGate)
            {
                // The normal application has a single process owner. This additionally rejects
                // stale independent in-process snapshots without changing the JSON schema.
                var previous = ReadOptional(path);
                if (compare && (previous == null ? null : Hash(previous)) != expectedHash) throw new IOException("Statistics changed since load; refusing stale write.");
                var bytes = JsonSerializer.SerializeToUtf8Bytes(data, JsonOptions);
                if (previous != null && previous.SequenceEqual(bytes)) return Hash(bytes);
                bool previousValid = false;
                if (previous != null)
                {
                    try { ReadData(previous); previousValid = true; }
                    catch (JsonException) { PreserveDamagedFile(path, previous); }
                }
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
                string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                string backupTemporary = temporary + ".bak";
                try
                {
                    using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { file.Write(bytes); file.Flush(true); }
                    if (previousValid)
                    {
                        var oldBackup = ReadOptional(path + ".bak");
                        if (oldBackup != null)
                            try { ReadData(oldBackup); }
                            catch (JsonException) { PreserveDamagedFile(path + ".bak", oldBackup); }
                        using (var file = new FileStream(backupTemporary, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { file.Write(previous!); file.Flush(true); }
                        File.Move(backupTemporary, path + ".bak", true);
                    }
                    File.Move(temporary, path, true);
                    return Hash(bytes);
                }
                finally { if (File.Exists(temporary)) File.Delete(temporary); if (File.Exists(backupTemporary)) File.Delete(backupTemporary); }
            }
        }
        internal static PersistentStatisticsData Snapshot(DateTime started, DateTime dailyStarted, DateTime recurrenceStarted, string? last,
            IReadOnlyDictionary<string, int> counts, IReadOnlyDictionary<string, DateTime> shown,
            IReadOnlyDictionary<string, Dictionary<string, int>> daily, IReadOnlyDictionary<string, int> recurrences, IReadOnlyDictionary<string, double> seconds) => new()
        {
            StartedAt = started, DailyTrackingStartedAt = dailyStarted, RecurrenceTrackingStartedAt = recurrenceStarted, LastCountedWallpaperPath = last,
            Wallpapers = counts.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase).Select(p => new PersistentWallpaperStatistics
            {
                Path = p.Key, Views = p.Value, LastShown = shown.GetValueOrDefault(p.Key),
                DailyViews = daily.TryGetValue(p.Key, out var days) ? days.OrderBy(day => day.Key, StringComparer.Ordinal).ToDictionary(day => day.Key, day => day.Value, StringComparer.Ordinal) : new(),
                RecurrenceCount = recurrences.GetValueOrDefault(p.Key), TotalRecurrenceSeconds = seconds.GetValueOrDefault(p.Key)
            }).ToList()
        };
        private static PersistentStatisticsData CreateEmpty() => new() { StartedAt = DateTime.Now, DailyTrackingStartedAt = DateTime.Now, RecurrenceTrackingStartedAt = DateTime.Now };
    }
}
