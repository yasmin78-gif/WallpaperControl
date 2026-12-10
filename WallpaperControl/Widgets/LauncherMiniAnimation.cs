using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace WallpaperControl;

// Creating/updating a layered topmost form can activate it when another window
// on this UI thread is foreground. Restore only activation caused by this exact
// surface, never a deliberate switch to a different application/window.
internal sealed class LauncherMiniFocusScope : IDisposable
{
    private readonly Form surface;
    private readonly IntPtr foreground;
    internal LauncherMiniFocusScope(Form surface) { this.surface=surface;foreground=GetForegroundWindow(); }
    public void Dispose()
    {
        if(foreground!=IntPtr.Zero&&surface.IsHandleCreated&&GetForegroundWindow()==surface.Handle&&foreground!=surface.Handle&&IsWindow(foreground))SetForegroundWindow(foreground);
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [System.Runtime.InteropServices.DllImport("user32.dll")] [return:System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)] private static extern bool SetForegroundWindow(IntPtr window);
    [System.Runtime.InteropServices.DllImport("user32.dll")] [return:System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)] private static extern bool IsWindow(IntPtr window);
}

internal static class LauncherMiniAnimation
{
    internal const int DurationMilliseconds = 180;

    internal static float Progress(double elapsedMilliseconds)
    {
        float time = (float)Math.Clamp(elapsedMilliseconds / DurationMilliseconds, 0, 1);
        return 1 - (1 - time) * (1 - time) * (1 - time);
    }

    internal static Rectangle Bounds(Rectangle origin, Rectangle target, float progress)
    {
        progress = Math.Clamp(progress, 0, 1);
        int Blend(int start, int end) => (int)Math.Round(start + ((double)end - start) * progress);
        return new(Blend(origin.X, target.X), Blend(origin.Y, target.Y), Math.Max(1, Blend(origin.Width, target.Width)), Math.Max(1, Blend(origin.Height, target.Height)));
    }

    // A separate transparent surface spans the icon and the final mini. The real
    // mini retains its final bounds and hit testing throughout the visual motion.
    internal static Bitmap Frame(Bitmap source, float progress, Rectangle origin, Rectangle target)
    {
        progress = Math.Clamp(progress, 0, 1);
        var canvas = Rectangle.Union(origin, target);
        var frame = new Bitmap(canvas.Width, canvas.Height, PixelFormat.Format32bppPArgb);
        using var graphics = Graphics.FromImage(frame);
        graphics.Clear(Color.Transparent);
        graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        using var attributes = new ImageAttributes();
        attributes.SetColorMatrix(new ColorMatrix { Matrix33 = MathF.Sqrt(progress) });
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        if (progress is <= 0 or >= 1)
        {
            var destination = Bounds(origin, target, progress);
            destination.Offset(-canvas.X, -canvas.Y);
            graphics.DrawImage(source, destination, 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
            return frame;
        }
        bool vertical = Math.Abs(target.Top + target.Height / 2d - origin.Top - origin.Height / 2d)
            >= Math.Abs(target.Left + target.Width / 2d - origin.Left - origin.Width / 2d);
        bool originBefore = vertical ? origin.Top < target.Top : origin.Left < target.Left;
        float Curve(float fraction)
        {
            float far = originBefore ? fraction : 1 - fraction;
            return Math.Clamp(progress + MathF.Sin(MathF.PI * progress) * .18f * (2 * far - 1), 0, 1);
        }
        float Axis(float fraction)
        {
            float start = vertical ? origin.Top + fraction * origin.Height : origin.Left + fraction * origin.Width;
            float end = vertical ? target.Top + fraction * target.Height : target.Left + fraction * target.Width;
            return start + (end - start) * Curve(fraction);
        }
        // Thin bands let the edge nearest the icon travel first, creating a soft
        // funnel rather than merely translating a uniformly scaled rectangle.
        int length = vertical ? source.Height : source.Width;
        const int step = 3;
        for (int offset = 0; offset < length; offset += step)
        {
            int count = Math.Min(step, length - offset);
            float fraction = (offset + count / 2f) / length;
            float local = Curve(fraction);
            float first = Axis((float)offset / length), last = Axis((float)(offset + count) / length);
            float center = vertical
                ? origin.Left + origin.Width / 2f + (target.Left + target.Width / 2f - origin.Left - origin.Width / 2f) * local
                : origin.Top + origin.Height / 2f + (target.Top + target.Height / 2f - origin.Top - origin.Height / 2f) * local;
            float breadth = vertical ? origin.Width + (target.Width - origin.Width) * local : origin.Height + (target.Height - origin.Height) * local;
            var destination = vertical
                ? new RectangleF(center - breadth / 2 - canvas.X, first - canvas.Y, breadth, Math.Max(.1f, last - first))
                : new RectangleF(first - canvas.X, center - breadth / 2 - canvas.Y, Math.Max(.1f, last - first), breadth);
            RectangleF sourceBand = vertical ? new(0, offset, source.Width, count) : new(offset, 0, count, source.Height);
            PointF[] points = [new(destination.Left, destination.Top), new(destination.Right, destination.Top), new(destination.Left, destination.Bottom)];
            graphics.DrawImage(source, points, sourceBand, GraphicsUnit.Pixel, attributes);
        }
        return frame;
    }
}

internal class LauncherMiniAnimationSurface : Form
{
    internal LauncherMiniAnimationSurface(bool topMost)
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        TopMost = topMost;
        Enabled = false;
    }

    internal void Present(Bitmap source, float progress, Rectangle origin, Rectangle target)
    {
        using var focus=new LauncherMiniFocusScope(this);
        var canvas = Rectangle.Union(origin, target);
        Bounds = canvas;
        using var frame = LauncherMiniAnimation.Frame(source, progress, origin, target);
        LayeredWidgetBitmap.Update(Handle, canvas.Location, frame);
    }

    protected override bool ShowWithoutActivation => true;
    internal void ShowInactive()
    {
        using var focus=new LauncherMiniFocusScope(this);
        Show();
    }
    protected override CreateParams CreateParams
    {
        get { var value = base.CreateParams; value.ExStyle |= 0x80000 | 0x80 | 0x08000000 | 0x20; return value; }
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == 0x0084) { message.Result = new IntPtr(-1); return; }
        base.WndProc(ref message);
    }
}

// Only pixels survive dismissal. The real mini (including drop target/events) is
// disposed immediately, preserving the existing navigation and dialog lifetime.
internal sealed class LauncherMiniClosingAnimation : LauncherMiniAnimationSurface
{
    private readonly Bitmap snapshot;
    private readonly float initialProgress;
    private readonly Rectangle origin, target;
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };

    internal LauncherMiniClosingAnimation(Bitmap snapshot, Rectangle origin, Rectangle target, bool topMost, float initialProgress) : base(topMost)
    {
        this.snapshot = snapshot;
        this.initialProgress = initialProgress;
        this.origin = origin;
        this.target = target;
        Bounds = Rectangle.Union(origin, target);
        timer.Tick += (_, _) => PaintFrame();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        clock.Restart();
        PaintFrame();
        timer.Start();
    }

    private void PaintFrame()
    {
        if (clock.Elapsed.TotalMilliseconds >= LauncherMiniAnimation.DurationMilliseconds) { Dispose(); return; }
        float progress = initialProgress * LauncherMiniAnimation.Progress(LauncherMiniAnimation.DurationMilliseconds - clock.Elapsed.TotalMilliseconds);
        Present(snapshot, progress, origin, target);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { timer.Dispose(); snapshot.Dispose(); }
        base.Dispose(disposing);
    }
}

internal sealed partial class LauncherWidgetForm
{
    private readonly System.Windows.Forms.Timer miniAnimationTimer = new() { Interval = 16 };
    private readonly Stopwatch miniAnimationClock = new();
    private readonly List<LauncherMiniClosingAnimation> closingMiniAnimations = [];
    private Bitmap? miniAnimationBitmap;
    private LauncherMiniAnimationSurface? miniOpeningSurface;
    private Rectangle miniAnimationOrigin;
    private bool miniOpening;

    private void PrepareMiniOpening()
    {
        miniOpening = SystemInformation.IsMenuAnimationEnabled && activeDragSource == null && FamilyRoot.dragSource == null;
        miniAnimationOrigin = FolderAnimationOrigin();
        miniAnimationClock.Restart();
        miniAnimationTimer.Tick += MiniAnimationTick;
    }

    private void MiniAnimationTick(object? sender, EventArgs e)
    {
        if (disposed || !Visible) { FinishMiniOpening(); return; }
        if (miniAnimationClock.Elapsed.TotalMilliseconds >= LauncherMiniAnimation.DurationMilliseconds) { FinishMiniOpening(); return; }
        if (miniAnimationBitmap is {} source)
        {
            miniOpeningSurface?.Present(source, LauncherMiniAnimation.Progress(miniAnimationClock.Elapsed.TotalMilliseconds), miniAnimationOrigin, Bounds);
        }
    }

    private void PresentMiniBitmap(Bitmap bitmap)
    {
        using var focus=new LauncherMiniFocusScope(this);
        if (!miniOpening) { LayeredWidgetBitmap.Update(Handle, Location, bitmap); return; }
        miniAnimationBitmap?.Dispose();
        miniAnimationBitmap = (Bitmap)bitmap.Clone();
        // Keep the final native mini visually empty until its travelling image arrives.
        using var transparent = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format32bppPArgb);
        LayeredWidgetBitmap.Update(Handle, Location, transparent);
        if (miniOpeningSurface == null)
        {
            miniOpeningSurface = new(TopMost);
            miniOpeningSurface.Present(bitmap, 0, miniAnimationOrigin, Bounds);
            miniOpeningSurface.ShowInactive();
        }
        miniOpeningSurface.Present(bitmap, LauncherMiniAnimation.Progress(miniAnimationClock.Elapsed.TotalMilliseconds), miniAnimationOrigin, Bounds);
    }

    private void FinishMiniOpening()
    {
        using var focus=new LauncherMiniFocusScope(this);
        miniOpening = false;
        miniAnimationTimer.Stop();
        if (miniAnimationBitmap is {} bitmap)
        {
            if (!disposed && IsHandleCreated) LayeredWidgetBitmap.Update(Handle, Location, bitmap);
            miniAnimationBitmap = null;
            bitmap.Dispose();
        }
        miniOpeningSurface?.Dispose();
        miniOpeningSurface = null;
    }

    private Rectangle FolderAnimationOrigin()
    {
        if (popupOwner == null || miniAnchor is not Guid anchor) return Bounds;
        var cell = popupOwner.cells.FirstOrDefault(c => c.Entry?.Id == anchor).Bounds;
        if (cell.IsEmpty) return miniAnimationOrigin.IsEmpty ? popupOwner.Bounds : miniAnimationOrigin;
        int pixels = Math.Max(1, (int)Math.Ceiling(popupOwner.settings.IconSize * popupOwner.viewport.Scale));
        var point = popupOwner.ToScreenPoint(new(cell.X + (popupOwner.CellWidth - popupOwner.settings.IconSize) / 2f, cell.Y + 6));
        var work = Screen.FromControl(popupOwner).WorkingArea;
        point.X = Math.Clamp(point.X, work.Left, Math.Max(work.Left, work.Right - pixels));
        point.Y = Math.Clamp(point.Y, work.Top, Math.Max(work.Top, work.Bottom - pixels));
        return new(point, new Size(pixels, pixels));
    }

    private void ShowMiniClosingAnimation(LauncherWidgetForm root)
    {
        if (disposed || !Visible || !SystemInformation.IsMenuAnimationEnabled || root.disposed || root.suspended || root.powerSuspended) return;
        // Bound transient resources even when many folders are toggled without pumping messages.
        while (root.closingMiniAnimations.Count >= 12) root.closingMiniAnimations[0].Dispose();
        float progress = miniOpening ? LauncherMiniAnimation.Progress(miniAnimationClock.Elapsed.TotalMilliseconds) : 1;
        var snapshot = miniAnimationBitmap is {} bitmap ? (Bitmap)bitmap.Clone() : RenderBitmap(Screen.FromControl(this).WorkingArea.Height, DeviceDpi, Screen.FromControl(this).WorkingArea.Width);
        var origin = miniOpening ? miniAnimationOrigin : FolderAnimationOrigin();
        var animation = new LauncherMiniClosingAnimation(snapshot, origin, Bounds, TopMost, progress);
        root.closingMiniAnimations.Add(animation);
        animation.Disposed += (_, _) => root.closingMiniAnimations.Remove(animation);
        try { animation.ShowInactive(); }
        catch { animation.Dispose(); throw; }
    }

    private void DisposeMiniAnimations()
    {
        miniAnimationTimer.Dispose();
        miniAnimationBitmap?.Dispose();
        miniAnimationBitmap = null;
        miniOpeningSurface?.Dispose();
        miniOpeningSurface = null;
        foreach (var animation in closingMiniAnimations.ToArray()) animation.Dispose();
    }
}
