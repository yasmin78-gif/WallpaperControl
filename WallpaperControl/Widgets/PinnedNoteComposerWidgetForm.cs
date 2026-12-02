using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace WallpaperControl;

/// <summary>Persistent desktop entry point for writing a note without opening the main window.</summary>
internal sealed class PinnedNoteComposerWidgetForm : Form
{
    private WidgetSettings settings;
    private readonly Action compose;
    private readonly Func<int> capacity;
    private readonly WidgetDragHandler drag;
    private readonly WidgetDisplayPosition displayPosition;
    private bool hover, pressed;
    internal static RectangleF ComposeBounds => new(16, 51, 298, 40);
    internal PinnedNoteComposerWidgetForm(WidgetSettings settings, Action compose, Action<Point> moved, Func<int>? capacity = null)
    {
        this.settings = settings.Clone(); this.compose = compose; this.capacity = capacity ?? (() => PinnedNotePlacement.Capacity);
        displayPosition = new(settings.PinnedComposerLocation);
        AutoScaleMode = AutoScaleMode.None; FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; ClientSize = new(330,108);
        Location = WidgetSettings.EnsureVisible(settings.PinnedComposerLocation, Size);
        drag = new(this, () => this.settings.PinnedComposerLocked, Render, p => { displayPosition.Remember(p); moved(p); });
        Apply(settings);
    }
    protected override bool ShowWithoutActivation => true;
    protected override CreateParams CreateParams { get { var cp = base.CreateParams; cp.ExStyle |= 0x00080000 | 0x00000080 | 0x08000000; return cp; } }
    internal void Apply(WidgetSettings value) { settings = value.Clone(); Text = Localization.Get("PinnedTitle",settings.ClockLanguageCode); Render(); }
    internal void RestoreLocation(Point point) { displayPosition.Remember(point); Location = displayPosition.Resolve(Size, displayPosition.WorkingArea(Size)); Render(); }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Render(); }
    protected override void OnDpiChanged(DpiChangedEventArgs e) { base.OnDpiChanged(e); RestoreLocation(displayPosition.Preferred); }
    internal Bitmap RenderBitmap(int dpi = 96)
    {
        float scale = dpi / 96f;
        var bitmap = new Bitmap((int)Math.Ceiling(330*scale), (int)Math.Ceiling(108*scale), PixelFormat.Format32bppPArgb);
        bitmap.SetResolution(96,96);
        using var g = Graphics.FromImage(bitmap); g.Clear(Color.Transparent); g.ScaleTransform(scale,scale);
        g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        var palette = WidgetDrawing.GetPalette(settings.PinnedComposerStyle);
        using var panel = WidgetDrawing.RoundedRectangle(new RectangleF(1,1,328,106),12);
        using var fill = new SolidBrush(palette.panel); using var border = new Pen(palette.border);
        g.FillPath(fill,panel); g.DrawPath(border,panel);
        WidgetHeader.Draw(g, Localization.Get("PinnedTitle",settings.ClockLanguageCode),settings.ClockLanguageCode,settings.PinnedComposerStyle,330,80,palette.title,palette.accent);
        using(var countFont = new Font("Segoe UI",12,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var countInk = new SolidBrush(palette.muted))
        using(var countFormat = new StringFormat { Alignment=StringAlignment.Far, LineAlignment=StringAlignment.Center })
            g.DrawString($"{settings.PinnedNotes.Count} / {capacity()}",countFont,countInk,new RectangleF(235,12,78,26),countFormat);
        using var action = WidgetDrawing.RoundedRectangle(ComposeBounds,7);
        using var actionFill = new SolidBrush(Color.FromArgb(hover ? 65 : 28,palette.accent));
        g.FillPath(actionFill,action);
        WidgetDrawing.DrawAddIcon(g,new RectangleF(23,58,25,25),palette.accent);
        using var font = new Font("Segoe UI",13,FontStyle.Regular,GraphicsUnit.Pixel);
        using var ink = new SolidBrush(palette.text);
        using var format = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        g.DrawString(Localization.Get("PinnedEdit",settings.ClockLanguageCode),font,ink,new RectangleF(55,51,247,40),format);
        return bitmap;
    }
    private void Render()
    {
        if (!IsHandleCreated || IsDisposed) return;
        using var bitmap = RenderBitmap(DeviceDpi); ClientSize = bitmap.Size;
        LayeredWidgetBitmap.Update(Handle,Location,bitmap);
    }
    private bool OnCompose(Point point) => ComposeBounds.Contains(point.X*96f/DeviceDpi,point.Y*96f/DeviceDpi);
    protected override void OnMouseMove(MouseEventArgs e)
    {
        bool value = OnCompose(e.Location);
        if(value!=hover) { hover=value; Cursor=hover?Cursors.Hand:Cursors.Default; Render(); }
        base.OnMouseMove(e);
    }
    protected override void OnMouseLeave(EventArgs e) { hover=false; Render(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if(e.Button==MouseButtons.Left && OnCompose(e.Location)) { pressed=true; Capture=true; return; }
        base.OnMouseDown(e);
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        if(pressed && e.Button==MouseButtons.Left)
        {
            pressed=false; Capture=false;
            if(OnCompose(e.Location)) { compose(); if(!IsDisposed) DesktopWidgetNative.KeepOnDesktop(this); }
            return;
        }
        base.OnMouseUp(e);
    }
    protected override void OnMouseCaptureChanged(EventArgs e) { if(!Capture)pressed=false; base.OnMouseCaptureChanged(e); }
    protected override void WndProc(ref Message m)
    {
        if(DesktopWidgetNative.HandleMouseActivation(ref m)) return;
        base.WndProc(ref m);
        if(m.Msg is 0x007E or 0x001A && IsHandleCreated) RestoreLocation(displayPosition.Preferred);
    }
    protected override void Dispose(bool disposing) { if(disposing)drag.Dispose(); base.Dispose(disposing); }
}
