using System.Reflection;
using System.Security.Cryptography;
namespace WallpaperControl;

internal static class LauncherBuildIdentity
{
    internal static string Hash
    {
        get
        {
            var product = typeof(LauncherBuildIdentity).Assembly;
#if WALLPAPERCONTROL_SINGLE_FILE
            string path = BundledPath(product, Assembly.GetEntryAssembly(), Environment.ProcessPath);
#else
            // Preserve the established DLL hash contract for ordinary builds.
            string path = product.Location;
#endif
            return ReadHash(path);
        }
    }
    internal static string BundledPath(Assembly product, Assembly? entry, string? processPath)
    {
        if (!ReferenceEquals(product, entry) || product.GetName().Name != "WallpaperControl" ||
            string.IsNullOrWhiteSpace(processPath) || !Path.IsPathFullyQualified(processPath) ||
            !Path.GetFileName(processPath).Equals("WallpaperControl.exe", StringComparison.OrdinalIgnoreCase))
            throw new IOException("The running product executable cannot be identified reliably.");
        return processPath;
    }
    internal static string ReadHash(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path))
            throw new IOException("An explicit readable build identity is required.");
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
}
