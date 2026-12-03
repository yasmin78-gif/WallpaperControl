#if MARKETING_EXPORT
using System.Drawing.Imaging;

namespace WallpaperControl;

// Exists only in internal builds. Padding keeps native pen/glow coverage outside
// the original window rectangle; the compositor subtracts it from the origin.
internal static class MarketingRenderSurface
{
    internal const int Padding = 8;
    internal static Bitmap Create(int width, int height) =>
        new(width + Padding * 2, height + Padding * 2, PixelFormat.Format32bppPArgb);
    internal static void Offset(Graphics graphics) => graphics.TranslateTransform(Padding, Padding);
}
#endif
