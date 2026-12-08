using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using WallpaperControl;

namespace WallpaperControl.MarketingWidgetExport;

internal static class Program
{
    private static readonly Size Canvas = new(3440, 1440);
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 3)
                throw new ArgumentException("Usage: exporter <website-root> <new-output-directory> <demo-snapshot.json>");
            if (!typeof(ClockWidgetForm).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .Any(a => a.Key == "MarketingExport" && a.Value == "true"))
                throw new InvalidOperationException("Refusing to use a regular product build.");
            // Fixed logical 96-DPI rendering, independent of host display scaling.
            Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
            // Resource discovery only: Initialize/SetLanguage would read/write host preferences.
            Localization.RefreshAvailableLanguages();
            if (!Localization.IsLanguageAvailable("de") || !Localization.IsLanguageAvailable("en") ||
                Localization.Get("CalendarWidgetTitle", "de") == Localization.Get("CalendarWidgetTitle", "en"))
                throw new InvalidOperationException("DE/EN satellite resources are missing or not initialized.");
            string website = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
            string allowed = Path.Combine(website, "marketing", "hero-widget-export") + Path.DirectorySeparatorChar;
            if (!output.StartsWith(allowed, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Output must be a NEW directory below website/marketing/hero-widget-export/.");
            if (Directory.Exists(output) || File.Exists(output))
                throw new IOException("Output already exists; choose a fresh directory to preserve previous exports.");
            Demo demo = JsonSerializer.Deserialize<Demo>(File.ReadAllText(args[2]))
                ?? throw new InvalidDataException("Missing demo snapshot.");
            if (demo.Schema != 1 || demo.Now.Kind != DateTimeKind.Unspecified)
                throw new InvalidDataException("Expected schema 1 and a timezone-free, frozen marketing clock.");
            // Validate all explicit inputs before creating output. No registry or AppData loading.
            foreach (string language in new[] { "de", "en" })
            {
                using Profile p = new(website, language);
                p.Validate();
                NotesDocument notes = JsonSerializer.Deserialize<NotesDocument>(File.ReadAllText(p.NotesPath))!;
                if (notes.Version != 4 || notes.Entries.Count != 4 || notes.Entries.Any(e => !e.IsValid))
                    throw new InvalidDataException("Invalid or unexpected marketing notes fixture.");
            }
            Directory.CreateDirectory(output);
            File.Copy(args[2], Path.Combine(output, "demo-snapshot.json"));
            foreach (string slug in new[] { "cosmic-horizon", "mystic-forest", "neon-metropolis" })
            {
                using Image source = Image.FromFile(Path.Combine(website, $"marketing/assets/originals/{slug}.png"));
                using Bitmap background = Cover(source);
                background.Save(Path.Combine(output, $"background-{slug}.png"), ImageFormat.Png);
            }
            var manifest = new List<object>();
            foreach (string language in new[] { "de", "en" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(language);
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
                using Profile p = new(website, language);
                using Bitmap overlay = Render(p, demo, output, out var placements);
                string path = Path.Combine(output, $"hero-widgets-{language}.png");
                overlay.Save(path, ImageFormat.Png);
                // Repeat complete rendering, including new forms/providers, and compare native pixels.
                using Bitmap repeat = Render(p, demo, output, out var repeatedPlacements);
                if (!Pixels(overlay).SequenceEqual(Pixels(repeat)) ||
                    JsonSerializer.Serialize(placements) != JsonSerializer.Serialize(repeatedPlacements))
                    throw new InvalidOperationException("Non-deterministic export.");
                using Bitmap reference = new(Path.Combine(output, "background-cosmic-horizon.png"));
                using (Graphics g = Graphics.FromImage(reference)) g.DrawImageUnscaled(overlay, 0, 0);
                reference.Save(Path.Combine(output, $"hero-reference-{language}.png"), ImageFormat.Png);
                manifest.Add(new { language, placements, reproduciblePixels = true,
                    localizedText = new { calendar = Localization.Get("CalendarWidgetTitle", language),
                        notes = Localization.Get("NotesTitle", language), visitor = Localization.Get("VisitorTitle", language) },
                    profileSha256 = Hash(p.Path), notesSha256 = Hash(p.NotesPath),
                    calendarSha256 = Hash(p.CalendarPath), overlaySha256 = Hash(path),
                    pngBytes = new FileInfo(path).Length });
            }
            File.WriteAllText(Path.Combine(output, "export-manifest.json"), JsonSerializer.Serialize(new {
                schema = 1, productVersion = "2.8.0", sourceProfileVersion = "2.6.1", width = Canvas.Width,
                height = Canvas.Height, dpi = 96, method = "native-renderers-direct-rgba",
                frozenTime = demo.Now, demoMetrics = demo.Metrics, zOrderBackToFront = demo.ZOrder,
                widgets = manifest }, Json));
            Console.WriteLine($"Export complete: {output}");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex.ToString()); return 1; }
    }

    private static Bitmap Render(Profile p, Demo demo, string output, out List<object> placements)
    {
        // Reuse the production ICS parser, without constructing its HTTP provider.
        var all = IcsCalendarProvider.ParseSource(File.ReadAllText(p.CalendarPath), "DEMO", demo.Now, default);
        var upcoming = all.Where(e => e.End > demo.Now).OrderBy(e => e.Start)
            .Select(e => e with { SourceId = Guid.Parse("30000000-0000-4000-8000-000000000001"),
                SourceColorArgb = demo.CalendarColorArgb }).ToList();
        var days = upcoming.Select(e => e.Start.Date).Distinct().Take(p.Int("CalendarWidgetMaxEntries")).ToHashSet();
        upcoming = upcoming.Where(e => days.Contains(e.Start.Date)).ToList();
        FrozenCalendar provider = new(upcoming, demo.Now);
        using ClockWidgetForm clock = new(p.Int("ClockWidgetSize"), p.Bool("ClockWidgetLocked"),
            p.Bool("ClockWidgetShowSeconds"), (ClockWidgetStyle)p.Int("ClockWidgetStyle"),
            p.Language, p.Point("Clock"), _ => { });
        clock.SetActivitySuspended(true);
        clock.AutoScaleMode = AutoScaleMode.None;
        using SystemWidgetForm system = new(p.Bool("SystemWidgetLocked"), 5,
            (SystemWidgetStyle)p.Int("SystemWidgetStyle"), true, true, p.Bool("SystemWidgetShowGpu"),
            p.Bool("SystemWidgetShowVram"), p.Bool("SystemWidgetShowNetwork"), p.Bool("SystemWidgetShowDrives"),
            p.Point("System"), _ => { }, ["C:"], 10, p.Language);
        system.SetMarketingSnapshot(demo.Metrics);
        using CalendarWidgetForm calendar = new(p.Bool("CalendarWidgetLocked"),
            (SystemWidgetStyle)p.Int("CalendarWidgetStyle"), p.Int("CalendarWidgetMaxEntries"),
            p.Bool("CalendarWidgetShowLocation"), 120, p.Language, provider, p.Point("Calendar"), _ => { },
            p.Int("CalendarWidgetMaximumHeight"));
        calendar.MarketingToday = demo.Now;
        string fixtures = Path.Combine(output, "fixtures");
        Directory.CreateDirectory(fixtures);
        string notesCopy = Path.Combine(fixtures, $"notes.{p.Language}.json");
        if (!File.Exists(notesCopy)) File.Copy(p.NotesPath, notesCopy);
        NotesStore store = new(notesCopy, () => demo.Now);
        if (store.LoadIssue) throw new InvalidDataException("Marketing notes failed to load.");
        WidgetSettings settings = new() {
            ClockLanguageCode = p.Language, NotesEnabled = true, NotesLocked = p.Bool("NotesWidgetLocked"),
            NotesStyle = (SystemWidgetStyle)p.Int("NotesWidgetStyle"), NotesMaximumHeight = p.Int("NotesWidgetMaximumHeight"),
            NotesLocation = p.Point("Notes") };
        using NotesWidgetForm notes = new(store, settings, _ => { }, _ => { }, () => demo.Now);
        VisitorModeService service = new(new() { Active = false }, _ => throw new InvalidOperationException("Persistence blocked."),
            () => throw new InvalidOperationException("Playback blocked."),
            () => throw new InvalidOperationException("Activation blocked."),
            _ => throw new InvalidOperationException("Restore blocked."));
        using VisitorModeWidgetForm visitor = new(service, _ => { });
        visitor.Apply(p.Visitor, p.Language);
        using Bitmap clockImage = clock.RenderMarketingBitmap(demo.Now);
        using Bitmap systemImage = system.RenderBitmap();
        using Bitmap calendarImage = calendar.RenderBitmap(upcoming, Canvas.Height - p.Point("Calendar").Y, 96);
        using Bitmap notesImage = notes.RenderBitmap(Canvas.Height - p.Point("Notes").Y, 96);
        using Bitmap visitorImage = visitor.RenderBitmap(96);
        var layers = new Dictionary<string, (Bitmap image, Point position)> {
            ["clock"] = (clockImage, p.Point("Clock")), ["system"] = (systemImage, p.Point("System")),
            ["calendar"] = (calendarImage, p.Point("Calendar")), ["notes"] = (notesImage, p.Point("Notes")),
            ["visitor"] = (visitorImage, p.Visitor.Location) };
        if (demo.ZOrder.Length != layers.Count || demo.ZOrder.Distinct().Count() != layers.Count ||
            demo.ZOrder.Any(name => !layers.ContainsKey(name)))
            throw new InvalidDataException("ZOrder must contain each of the five Layout-A widgets exactly once.");
        if (new Form[] { clock, system, calendar, notes, visitor }.Any(f => f.Visible || f.IsHandleCreated))
            throw new InvalidOperationException("Export must not create desktop windows.");
        Bitmap canvas = new(Canvas.Width, Canvas.Height, PixelFormat.Format32bppPArgb);
        canvas.SetResolution(96, 96);
        placements = new();
        try
        {
            using Graphics g = Graphics.FromImage(canvas);
            g.Clear(Color.Transparent);
            foreach (string name in demo.ZOrder)
            {
                var (image, nativePoint) = layers[name];
                int padding = MarketingRenderSurface.Padding;
                Point point = new(nativePoint.X - padding, nativePoint.Y - padding);
                if (point.X < 0 || point.Y < 0 || point.X + image.Width > Canvas.Width || point.Y + image.Height > Canvas.Height)
                    throw new InvalidDataException($"Widget {name} extends outside the canvas.");
                g.DrawImageUnscaled(image, point);
                placements.Add(new { name, x = point.X, y = point.Y, width = image.Width, height = image.Height,
                    nativeX = nativePoint.X, nativeY = nativePoint.Y,
                    nativeWidth = image.Width - padding * 2, nativeHeight = image.Height - padding * 2, padding });
                string layerPath = Path.Combine(output, $"layer-{name}-{p.Language}.png");
                if (!File.Exists(layerPath)) image.Save(layerPath, ImageFormat.Png);
            }
            return canvas;
        }
        catch { canvas.Dispose(); throw; }
    }

    internal static Bitmap Cover(Image source)
    {
        Bitmap result = new(Canvas.Width, Canvas.Height, PixelFormat.Format32bppArgb);
        result.SetResolution(96, 96);
        using Graphics g = Graphics.FromImage(result);
        g.CompositingMode = CompositingMode.SourceCopy;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        double scale = Math.Max((double)Canvas.Width / source.Width, (double)Canvas.Height / source.Height);
        int width = (int)Math.Round(source.Width * scale), height = (int)Math.Round(source.Height * scale);
        g.DrawImage(source, new Rectangle((Canvas.Width - width) / 2, (Canvas.Height - height) / 2, width, height));
        return result;
    }

    private static byte[] Pixels(Bitmap bitmap)
    {
        BitmapData data = bitmap.LockBits(new Rectangle(Point.Empty, bitmap.Size), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try {
            byte[] pixels = new byte[bitmap.Width * bitmap.Height * 4];
            for (int y = 0; y < bitmap.Height; y++)
                System.Runtime.InteropServices.Marshal.Copy(data.Scan0 + y * data.Stride, pixels, y * bitmap.Width * 4, bitmap.Width * 4);
            return pixels;
        } finally { bitmap.UnlockBits(data); }
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));

    private sealed class FrozenCalendar(IReadOnlyList<CalendarEvent> events, DateTime now) : ICalendarProvider
    {
        public string ProviderName => "Marketing fixture";
        public string StatusResourceKey => "CalendarStatusConnected";
        public DateTime? LastRefresh => now;
        public Task RefreshAsync(CancellationToken cancellationToken = default) => throw new InvalidOperationException("Refresh blocked.");
        public IReadOnlyList<CalendarEvent> GetUpcoming(DateTime from, int maxEntries, string languageCode) => events;
    }

    private sealed class Profile : IDisposable
    {
        internal string Path { get; }
        internal string NotesPath { get; }
        internal string CalendarPath { get; }
        internal string Language { get; }
        private readonly JsonDocument json;
        internal Profile(string root, string language)
        {
            Language = language;
            Path = System.IO.Path.Combine(root, $"marketing/demo-environment/profiles/native/A-{language}.json");
            NotesPath = System.IO.Path.Combine(root, $"marketing/demo-environment/fixtures/notes.{language}.json");
            CalendarPath = System.IO.Path.Combine(root, "marketing/demo-environment/fixtures/calendar.ics");
            json = JsonDocument.Parse(File.ReadAllText(Path));
        }
        internal int Int(string name) => json.RootElement.GetProperty("Values").GetProperty(name).GetProperty("Value").GetInt32();
        internal bool Bool(string name) => Int(name) == 1;
        internal string Text(string name) => json.RootElement.GetProperty("Values").GetProperty(name).GetProperty("Value").GetString()!;
        internal Point Point(string name) => new(Int(name + "WidgetX"), Int(name + "WidgetY"));
        internal VisitorWidgetSettings Visitor => JsonSerializer.Deserialize<VisitorWidgetSettings>(Text("VisitorWidgetConfiguration"))!;
        internal void Validate()
        {
            if (json.RootElement.GetProperty("Layout").GetString() != "A" || Text("Language") != Language)
                throw new InvalidDataException("Expected native Layout A profile.");
            foreach (string name in new[] { "Clock", "System", "Calendar", "Notes" })
                if (!Bool(name + "WidgetEnabled")) throw new InvalidDataException($"Missing hero widget {name}.");
            if (!Visitor.Enabled) throw new InvalidDataException("Missing visitor widget.");
            foreach (string name in new[] { "Weather", "Twitch", "Package", "Next", "WallpaperInfo" })
                if (Bool(name + "WidgetEnabled")) throw new InvalidDataException($"Unsupported additional widget {name}; add an exporter adapter first.");
            foreach (string name in new[] { "ClipboardWidgetConfiguration", "EmailWatcherConfiguration", "FeedWidgetConfiguration",
                "LauncherWidgetConfiguration", "NowPlayingConfiguration", "PriceWatchWidgetConfiguration", "WebWidgetConfiguration" })
            {
                using JsonDocument config = JsonDocument.Parse(Text(name));
                if (config.RootElement.GetProperty("Enabled").GetBoolean())
                    throw new InvalidDataException($"Unsupported additional widget {name}; add an exporter adapter first.");
            }
        }
        public void Dispose() => json.Dispose();
    }
    private sealed class Demo
    {
        public int Schema { get; set; }
        public DateTime Now { get; set; }
        public int CalendarColorArgb { get; set; }
        public SystemMonitorSnapshot Metrics { get; set; } = new();
        public string[] ZOrder { get; set; } = [];
    }
}
