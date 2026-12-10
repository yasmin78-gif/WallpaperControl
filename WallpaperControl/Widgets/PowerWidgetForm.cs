using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace WallpaperControl;

internal sealed class PowerWidgetForm : Form
{
    private readonly PowerActionController controller;
    private readonly Func<bool> blocked;
    private readonly WidgetDragHandler drag;
    private readonly ToolTip tooltip = new() { ShowAlways = true };
    private PowerWidgetSettings settings = new();
    private string language = "de";
    private Rectangle buttonBounds;
    private Point pressPoint, pressWindowLocation;
    private bool pressed, moved, hover, rendering, dark;

    internal PowerWidgetForm(PowerActionController controller, Func<bool> blocked, Action<Point> onMoved)
    {
        this.controller = controller; this.blocked = blocked;
        FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None;
        AccessibleRole = AccessibleRole.PushButton;
        MouseDown += (_, e) =>
        {
            pressed = e.Button == MouseButtons.Left && buttonBounds.Contains(e.Location);
            moved = false; pressPoint = PointToScreen(e.Location); pressWindowLocation = Location; Render();
        };
        drag = new(this, () => settings.Locked || controller.Busy, Render, point =>
        {
            if (point == pressWindowLocation) return;
            moved = true; onMoved(point);
        });
        MouseMove += (_, e) =>
        {
            var point = PointToScreen(e.Location);
            if (Math.Abs(point.X - pressPoint.X) >= 4 || Math.Abs(point.Y - pressPoint.Y) >= 4) moved = true;
            bool inside = buttonBounds.Contains(e.Location);
            if (inside != hover) { hover = inside; Render(); }
        };
        MouseLeave += (_, _) => { hover = false; Render(); };
        MouseUp += async (_, e) =>
        {
            var releasePoint = PointToScreen(e.Location);
            bool invoke = pressed && !moved && Math.Abs(releasePoint.X - pressPoint.X) < 4 && Math.Abs(releasePoint.Y - pressPoint.Y) < 4
                && e.Button == MouseButtons.Left && buttonBounds.Contains(e.Location);
            pressed = false; Render();
            if (invoke) await ActivateAsync();
        };
    }
    internal void Apply(PowerWidgetSettings value, string languageCode)
    {
        settings = value.Clone(); language = languageCode;
        AccessibleName = settings.Caption(language);
        AccessibleDescription = Localization.Get("Power" + settings.Action, language);
        tooltip.SetToolTip(this, settings.ShowTitle ? null : AccessibleDescription); Render();
    }
    internal void ApplyTheme(bool darkMode) => dark = darkMode;
    internal async Task<PowerActionResult> ActivateAsync()
    {
        var result = await controller.RequestAsync(settings, () => IsDisposed || blocked(), action =>
            Task.FromResult(PowerActionDialog.Confirm(action, language, RectangleToScreen(ClientRectangle), dark)));
        if (!IsDisposed && result is PowerActionResult.Unavailable or PowerActionResult.Failed)
            PowerActionDialog.ShowError(controller.LastError ?? "PowerFailed", settings.Action, language, RectangleToScreen(ClientRectangle), dark);
        return result;
    }
    protected override bool ShowWithoutActivation => true;
    protected override void OnShown(EventArgs e) { base.OnShown(e); Render(); }
    protected override void OnDpiChanged(DpiChangedEventArgs e) { base.OnDpiChanged(e); Render(); }
    internal Bitmap RenderBitmap(int dpi = 96) => PowerWidgetRenderer.Draw(settings, language, dpi, hover, pressed, out buttonBounds);
    private void Render()
    {
        if (rendering || !IsHandleCreated || IsDisposed) return;
        rendering = true;
        try { using var image = RenderBitmap(DeviceDpi); ClientSize = image.Size; LayeredWidgetBitmap.Update(Handle, Location, image); }
        finally { rendering = false; }
    }
    protected override void WndProc(ref Message m)
    { if (!DesktopWidgetNative.HandleMouseActivation(ref m)) base.WndProc(ref m); }
    protected override CreateParams CreateParams
    { get { var cp = base.CreateParams; cp.ExStyle |= 0x80 | 0x08000000 | 0x00080000; return cp; } }
    protected override void Dispose(bool disposing)
    { if (disposing) { drag.Dispose(); tooltip.Dispose(); ContextMenuStrip?.Dispose(); } base.Dispose(disposing); }
}

internal static class PowerWidgetRenderer
{
    internal static Bitmap Draw(PowerWidgetSettings value, string language, int dpi, bool hover, bool pressed, out Rectangle buttonBounds)
    {
        float scale = Math.Clamp(dpi / 96f, 1, 8);
        int side = Math.Clamp(value.ButtonSize, 40, 160), width = Math.Max(side + 16, value.ShowTitle ? 172 : side + 16);
        int height = side + (value.ShowTitle ? 38 : 16);
        Bitmap bitmap = new((int)Math.Ceiling(width * scale), (int)Math.Ceiling(height * scale), PixelFormat.Format32bppPArgb);
        using Graphics g = Graphics.FromImage(bitmap);
        g.Clear(Color.Transparent); g.ScaleTransform(scale, scale); g.SmoothingMode = SmoothingMode.AntiAlias;
        g.CompositingMode = CompositingMode.SourceOver;
        g.CompositingQuality = CompositingQuality.HighQuality;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        var palette = WidgetDrawing.GetPalette(value.Style);
        var colors = NextWidgetRenderer.GetButtonColors(value.Style, hover);
        Color background = value.BackgroundArgb is int custom ? Color.FromArgb(255, Color.FromArgb(custom)) : colors.fill;
        int opacity = Math.Clamp(value.OpacityPercent, 0, 100);
        int alpha = background.A * opacity / 100;
        Rectangle box = new((width - side) / 2, 8, side, side);
        buttonBounds = Rectangle.Round(new RectangleF(box.X * scale, box.Y * scale, box.Width * scale, box.Height * scale));
        using (var path = WidgetDrawing.RoundedRectangle(new RectangleF(box.X + .5f, box.Y + .5f, box.Width - 1, box.Height - 1), 12))
        using (var brush = new SolidBrush(Color.FromArgb(alpha, pressed ? ControlPaint.Dark(background) : value.BackgroundArgb.HasValue && hover ? ControlPaint.Light(background, .15f) : background)))
        using (var border = new Pen(Color.FromArgb(colors.border.A * opacity / 100, colors.border)))
        { g.FillPath(brush, path); g.DrawPath(border, path); }
        Color ink = value.IconArgb is int color ? Color.FromArgb(255, Color.FromArgb(color)) : value.Action switch
        {
            PowerAction.Shutdown => Color.FromArgb(255, 112, 115),
            PowerAction.Sleep => Color.FromArgb(119, 183, 255),
            PowerAction.Restart => Color.FromArgb(116, 218, 180),
            PowerAction.Lock => Color.FromArgb(199, 175, 255),
            PowerAction.Hibernate => Color.FromArgb(139, 173, 255),
            _ => Color.FromArgb(255, 194, 120)
        };
        if (hover) ink = ControlPaint.Light(ink, .12f);
        float icon = Math.Min(Math.Clamp(value.IconSize, 16, 96), side - 16);
        var state = g.Save();
        g.TranslateTransform(box.X + (side - icon) / 2, box.Y + (side - icon) / 2 + (pressed ? 1 : 0));
        g.ScaleTransform(icon / 24, icon / 24);
        using Pen pen = new(ink, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        switch (value.Action)
        {
            case PowerAction.Shutdown:
                g.DrawArc(pen, 2, 2, 20, 20, -55, 290); g.DrawLine(pen, 12, 0, 12, 11); break;
            case PowerAction.Sleep:
                using (GraphicsPath moon = new())
                {
                    // Approved reference: circular crescent, open toward the upper right.
                    moon.AddArc(1, 1, 22, 22, -92.55f, -264.9f);
                    moon.AddArc(11, -5, 18, 18, 70.6f, 128.8f);
                    moon.CloseFigure(); g.DrawPath(pen, moon);
                } break;
            case PowerAction.Restart:
                using (GraphicsPath restart = new())
                {
                    restart.AddArc(2, 2, 20, 20, 30, 300);
                    restart.AddLine(20.66f, 7, 22, 8);
                    g.DrawPath(pen, restart);
                }
                g.DrawLines(pen, [new(22, 1), new(22, 8), new(15, 8)]); break;
            case PowerAction.Lock:
                g.DrawArc(pen, 7, 0, 10, 15, 180, 180); g.DrawRectangle(pen, 3, 10, 18, 13); g.DrawLine(pen, 12, 15, 12, 19); break;
            case PowerAction.Hibernate:
                g.DrawLine(pen, 2, 2, 10, 2); g.DrawLine(pen, 10, 2, 2, 11); g.DrawLine(pen, 2, 11, 10, 11);
                g.DrawLine(pen, 13, 13, 22, 13); g.DrawLine(pen, 22, 13, 13, 23); g.DrawLine(pen, 13, 23, 22, 23); break;
            case PowerAction.SignOut:
                g.DrawLines(pen, [new(10, 2), new(2, 2), new(2, 22), new(10, 22)]);
                g.DrawLine(pen, 8, 12, 23, 12); g.DrawLines(pen, [new(17, 6), new(23, 12), new(17, 18)]); break;
        }
        g.Restore(state);
        if (value.ShowTitle)
        {
            using Font font = new("Segoe UI", 8.5f);
            using SolidBrush text = new(palette.title);
            using StringFormat format = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            g.DrawString(value.Caption(language), font, text, new RectangleF(0, side + 12, width, 23), format);
        }
        return bitmap;
    }
}
