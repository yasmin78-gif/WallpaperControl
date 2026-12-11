using System.Diagnostics;
using System.Globalization;

namespace WallpaperControl;

// F5 diagnostics only: no files, profile values, native calls or release-path timing work.
internal static class StartupTiming
{
#if DEBUG
    private static Stopwatch? clock;
    private static double previous;
#endif
    [Conditional("DEBUG")]
    internal static void Begin()
    {
#if DEBUG
        clock=Stopwatch.StartNew();previous=0;
#endif
    }
    [Conditional("DEBUG")]
    internal static void Mark(string phase)
    {
#if DEBUG
        if(clock==null)return;
        double elapsed=clock.Elapsed.TotalMilliseconds;
        Debug.WriteLine(string.Create(CultureInfo.InvariantCulture,$"Startup | {phase} | stage={elapsed-previous:F1} ms | total={elapsed:F1} ms"));
        previous=elapsed;
#endif
    }
}
