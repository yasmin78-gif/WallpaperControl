using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace WallpaperControl;
internal static class PinnedNoteRenderer
{
    internal const int Width = 420, Height = 320;
    private static readonly RectangleF TextBounds = new(48, 101, 326, 163);
    private static readonly Lazy<Bitmap> Paper = new(() => Load("Paper"));
    private static readonly Lazy<Bitmap> Pin = new(() => Load("Pin"));
    private static Bitmap Load(string name)
    {
        using var stream = typeof(PinnedNoteRenderer).Assembly.GetManifestResourceStream("WallpaperControl.PinnedNote." + name + ".png")!;
        using var original = new Bitmap(stream); return new Bitmap(original);
    }
    internal static StringFormat Format() => new() { FormatFlags = StringFormatFlags.LineLimit, Trimming = StringTrimming.None };
    internal const int MinimumFontSize = 22;
    internal readonly record struct NoteLayout(int FontSize, bool Fits);
    internal static NoteLayout Layout(string message)
    {
        string text = message.Trim();
        if (text.Length == 0 || text.Length > 4000) return new(MinimumFontSize, false);
        using var bitmap = new Bitmap(1,1); bitmap.SetResolution(96,96);
        using var g = Graphics.FromImage(bitmap); using var format = Format();
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        // Use the largest readable handwriting size that fits the complete message.
        for (int size = 44; size >= MinimumFontSize; size--)
        {
            using var font = new Font("Segoe Print", size, FontStyle.Regular, GraphicsUnit.Pixel);
            g.MeasureString(text,font,TextBounds.Size,format,out int characters,out _);
            if (characters == text.Length) return new(size, true);
        }
        return new(MinimumFontSize, false);
    }
    internal static bool Fits(string message) => Layout(message).Fits;
    internal static Bitmap Render(string message, int dpi = 96, bool hover = false, float removal = 0, PinnedPinColor pinColor = PinnedPinColor.Red)
    {
        NoteLayout layout = Layout(message);
        float scale = dpi / 96f;
        var result = new Bitmap((int)Math.Ceiling(Width*scale), (int)Math.Ceiling(Height*scale), PixelFormat.Format32bppPArgb);
        result.SetResolution(96,96);
        using var g = Graphics.FromImage(result); g.Clear(Color.Transparent); g.ScaleTransform(scale,scale);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        // Alpha-zero pixels pass mouse input through layered windows. A visually imperceptible
        // alpha-one area makes the full pin target clickable above the paper as well.
        using (var hitArea = new SolidBrush(Color.FromArgb(1, 255, 255, 255))) g.FillRectangle(hitArea,184,0,90,96);
        using var attributes = new ImageAttributes(); attributes.SetColorMatrix(new ColorMatrix { Matrix33 = 1-removal });
        var state = g.Save(); g.TranslateTransform(0, removal*55);
        g.DrawImage(Paper.Value, new Rectangle(8,38,404,274),0,0,Paper.Value.Width,Paper.Value.Height,GraphicsUnit.Pixel,attributes);
        g.TranslateTransform(210,160); g.RotateTransform(-2); g.TranslateTransform(-210,-160);
        using var font = new Font("Segoe Print", layout.FontSize, FontStyle.Regular, GraphicsUnit.Pixel); using var ink = new SolidBrush(Color.FromArgb((int)(255*(1-removal)),43,37,23)); using var format = Format();
        g.DrawString(message.Trim(),font,ink,TextBounds,format); g.Restore(state);
        using var pinAttributes = PinnedPinColors.Attributes(pinColor,1-removal);
        g.DrawImage(Pin.Value,new Rectangle(197,(hover ? 0 : 4)-(int)(removal*55),64,89),0,0,Pin.Value.Width,Pin.Value.Height,GraphicsUnit.Pixel,pinAttributes);
        return result;
    }
}

internal sealed class PinnedNoteWidgetForm : Form
{
    private string message, language;
    private PinnedPinColor pinColor;
    private readonly WidgetDragHandler drag;
    private readonly WidgetDisplayPosition displayPosition;
    private readonly Func<bool> remove;
    private readonly Action? edit;
    private readonly ToolTip tooltip = new();
    private readonly System.Windows.Forms.Timer animation = new() { Interval = 16 };
    private bool hover, pressed, removing;
    private long started;
    private float progress;
    internal PinnedNoteWidgetForm(string message, string language, Point location, Action<Point> moved, Func<bool> remove, Action? edit = null, PinnedPinColor pinColor = PinnedPinColor.Red)
    {
        this.message = message; this.language = language; this.remove = remove; this.edit = edit;
        displayPosition = new(location); AutoScaleMode = AutoScaleMode.None; FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; ClientSize = new(420,320);
        Location = WidgetSettings.EnsureVisible(location,Size);
        drag = new(this, () => hover || removing, Render, p => { displayPosition.Remember(p); moved(p); });
        animation.Tick += (_,_) => { progress = Math.Clamp((Environment.TickCount64-started)/280f,0,1); Render(); if(progress>=1) { animation.Stop(); Hide(); } };
        Apply(message,language,pinColor);
    }
    protected override bool ShowWithoutActivation => true;
    protected override CreateParams CreateParams { get { var cp = base.CreateParams; cp.ExStyle |= 0x00080000 | 0x00000080 | 0x08000000; return cp; } }
    internal void Apply(string value, string lang, PinnedPinColor color = PinnedPinColor.Red) { pinColor=PinnedPinColors.Normalize(color); animation.Stop(); removing = false; progress = 0; message = value; language = lang; Text = Localization.Get("PinnedTitle",lang); tooltip.SetToolTip(this, Localization.Get("PinnedEditHint",lang)); Render(); }
    internal void RestoreLocation(Point point) { displayPosition.Remember(point); Location=displayPosition.Resolve(Size,displayPosition.WorkingArea(Size)); Render(); }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Render(); }
    protected override void OnDpiChanged(DpiChangedEventArgs e) { base.OnDpiChanged(e); Render(); }
    private void Render()
    {
        if (!IsHandleCreated || IsDisposed) return;
        using var bitmap = PinnedNoteRenderer.Render(message, DeviceDpi, hover, progress, pinColor);
        bool resized = ClientSize != bitmap.Size;
        ClientSize = bitmap.Size;
        if (resized) Location = displayPosition.Resolve(Size, displayPosition.WorkingArea(Size));
        LayeredWidgetBitmap.Update(Handle,Location,bitmap);
    }
    private bool OnPin(Point p) => new RectangleF(184,0,90,96).Contains(p.X*96f/DeviceDpi,p.Y*96f/DeviceDpi);
    protected override void OnMouseMove(MouseEventArgs e)
    {
        bool next = OnPin(e.Location); if(next!=hover) { hover=next; Cursor=hover?Cursors.Hand:Cursors.Default; tooltip.SetToolTip(this,hover?Localization.Get("PinnedRemove",language):Localization.Get("PinnedEditHint",language)); Render(); }
        base.OnMouseMove(e);
    }
    protected override void OnMouseLeave(EventArgs e) { hover=false; tooltip.SetToolTip(this,""); Render(); base.OnMouseLeave(e); }
    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        if(e.Button==MouseButtons.Left&&!OnPin(e.Location)&&!removing)edit?.Invoke();
        base.OnMouseDoubleClick(e);
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if(e.Button==MouseButtons.Left && OnPin(e.Location)) { pressed=true; Capture=true; return; }
        base.OnMouseDown(e);
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if(pressed && e.Button==MouseButtons.Left)
        {
            pressed=false; Capture=false;
            if(!removing && OnPin(e.Location) && remove()) { removing=true; tooltip.Hide(this); started=Environment.TickCount64; animation.Start(); }
            return;
        }
        base.OnMouseUp(e);
    }
    protected override void WndProc(ref Message m)
    {
        if(DesktopWidgetNative.HandleMouseActivation(ref m)) return;
        base.WndProc(ref m);
        if(m.Msg is 0x007E or 0x001A && IsHandleCreated) { Location=displayPosition.Resolve(Size,displayPosition.WorkingArea(Size)); Render(); }
    }
    protected override void Dispose(bool disposing) { if(disposing) { animation.Dispose(); tooltip.Dispose(); drag.Dispose(); } base.Dispose(disposing); }
}
