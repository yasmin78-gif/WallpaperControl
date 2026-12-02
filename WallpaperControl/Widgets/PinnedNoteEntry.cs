using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WallpaperControl;
internal sealed record PinnedNoteEntry(Guid Id, string Message, int X, int Y)
{
    public PinnedPinColor PinColor { get; init; } = PinnedPinColor.Red;
    [JsonIgnore] public Point Location => new(X,Y);
}
internal readonly record struct PinnedNoteDisplay(Rectangle WorkingArea, int Dpi);
internal static class PinnedNotePlacement
{
    internal static IReadOnlyList<PinnedNoteDisplay> Displays() => Screen.AllScreens.Select(screen =>
    {
        Rectangle area=screen.WorkingArea;
        IntPtr monitor=MonitorFromPoint(new Point(area.Left+area.Width/2,area.Top+area.Height/2),2);
        int dpi=GetDpiForMonitor(monitor,0,out uint x,out _) == 0 ? (int)x : 96;
        return new PinnedNoteDisplay(area, Math.Max(96,dpi));
    }).ToArray();
    internal static IReadOnlyList<Rectangle> Slots(IEnumerable<PinnedNoteDisplay> displays)
    {
        var slots=new List<Rectangle>();
        foreach(var display in displays)
        {
            var area=display.WorkingArea;
            int width=(int)Math.Ceiling(420*display.Dpi/96f), height=(int)Math.Ceiling(320*display.Dpi/96f);
            for(int y=area.Top+16;y+height<=area.Bottom-16;y+=height+16)
                for(int x=area.Left+16;x+width<=area.Right-16;x+=width+16)
                    slots.Add(new Rectangle(x,y,width,height));
        }
        return slots;
    }
    internal static int Capacity => Slots(Displays()).Count;
    internal static Point FindLocation(IReadOnlyList<PinnedNoteEntry> notes, IEnumerable<PinnedNoteDisplay> displays, Point preferred)
    {
        var screens=displays.ToArray();
        var occupied=notes.Select(note =>
        {
            var display=screens.FirstOrDefault(d=>d.WorkingArea.Contains(note.Location));
            float scale=Math.Max(96,display.Dpi)/96f;
            return new Rectangle(note.X,note.Y,(int)Math.Ceiling(420*scale),(int)Math.Ceiling(320*scale));
        }).ToArray();
        return Slots(screens).OrderBy(slot => occupied.Sum(bounds =>
            { Rectangle overlap=Rectangle.Intersect(slot,bounds); return (long)overlap.Width*overlap.Height; }))
            .ThenBy(slot=>Math.Abs((long)slot.X-preferred.X)+Math.Abs((long)slot.Y-preferred.Y))
            .Select(slot=>slot.Location).FirstOrDefault(preferred);
    }
    internal static List<PinnedNoteEntry> Parse(string json)
    {
        var entries=JsonSerializer.Deserialize<List<PinnedNoteEntry>>(json) ?? throw new JsonException("Missing pinned notes.");
        if(entries.Any(e=>e==null||e.Id==Guid.Empty||string.IsNullOrWhiteSpace(e.Message)||e.Message.Length>4000)
            ||entries.Select(e=>e.Id).Distinct().Count()!=entries.Count) throw new JsonException("Invalid pinned notes.");
        return entries.Select(note => note with { PinColor=PinnedPinColors.Normalize(note.PinColor) }).ToList();
    }
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromPoint(Point point,uint flags);
    // Effective DPI includes the Windows scaling selected for this specific monitor.
    [DllImport("shcore.dll")] private static extern int GetDpiForMonitor(IntPtr monitor,int type,out uint x,out uint y);
}
