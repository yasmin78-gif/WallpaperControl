using System.Drawing.Imaging;

namespace WallpaperControl;
internal enum PinnedPinColor { Red, Blue, Green, Purple, Orange, Teal }
internal static class PinnedPinColors
{
    internal static PinnedPinColor Choose() => (PinnedPinColor)Random.Shared.Next(Enum.GetValues<PinnedPinColor>().Length);
    internal static PinnedPinColor Normalize(PinnedPinColor color) => Enum.IsDefined(color) ? color : PinnedPinColor.Red;
    internal static ImageAttributes Attributes(PinnedPinColor color, float opacity)
    {
        // Transform the original red plastic in the renderer. Each output channel's
        // coefficients sum to one, preserving neutral metal, shadows and white highlights.
        float[][] channels = Normalize(color) switch
        {
            PinnedPinColor.Blue => new[] { new[] {0f,0f,1f}, new[] {1f,0f,0f}, new[] {0f,1f,0f} },
            PinnedPinColor.Green => new[] { new[] {0f,1f,0f}, new[] {0f,0f,1f}, new[] {1f,0f,0f} },
            PinnedPinColor.Purple => new[] { new[] {.7f,0f,1f}, new[] {.3f,1f,0f}, new[] {0f,0f,0f} },
            PinnedPinColor.Orange => new[] { new[] {1f,.55f,0f}, new[] {0f,.45f,0f}, new[] {0f,0f,1f} },
            PinnedPinColor.Teal => new[] { new[] {0f,1f,.8f}, new[] {1f,0f,0f}, new[] {0f,0f,.2f} },
            _ => new[] { new[] {1f,0f,0f}, new[] {0f,1f,0f}, new[] {0f,0f,1f} }
        };
        var attributes = new ImageAttributes();
        attributes.SetColorMatrix(new ColorMatrix(new[] {
            new[] { channels[0][0],channels[0][1],channels[0][2],0f,0f },
            new[] { channels[1][0],channels[1][1],channels[1][2],0f,0f },
            new[] { channels[2][0],channels[2][1],channels[2][2],0f,0f },
            new[] {0f,0f,0f,Math.Clamp(opacity,0,1),0f}, new[] {0f,0f,0f,0f,1f}
        }));
        return attributes;
    }
}
