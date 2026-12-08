using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

// Test-only, external startup hook. No reference from the product or installer.
public static class StartupHook
{
    public static void Initialize()
    {
        int result = Run();
        Environment.Exit(result); // Never enter product Main, mutex, real settings or UI.
    }
    private static int Run()
    {
        try
        {
            string path = Environment.GetEnvironmentVariable("WC_BUILDIDENTITY_TEST_ASSEMBLY") ?? throw new IOException("Explicit test assembly required");
            if (!Path.IsPathFullyQualified(path)) throw new IOException("Absolute test assembly required");
            Environment.SetEnvironmentVariable("DOTNET_STARTUP_HOOKS", null);
            var tests = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
            using var hive = (IDisposable)Activator.CreateInstance(tests.GetType("StatisticsRegressionIsolation", true)!, true)!;
            var product = Assembly.GetEntryAssembly() ?? throw new IOException("Missing product entry assembly");
            var flags = BindingFlags.Static | BindingFlags.NonPublic;
            product.GetType("WallpaperControl.AppLogger", true)!.GetMethod("UseIsolatedDirectory", flags)!.Invoke(null,
                [Path.Combine(Path.GetTempPath(), "WallpaperControl.RegressionLogs-" + Guid.NewGuid().ToString("N"))]);
            int count = 0;
            Action<bool, string> check = (ok, name) => { if (!ok) throw new Exception(name); count++; Console.WriteLine("PASS: " + name); };
            tests.GetType("LauncherBuildIdentityTests", true)!.GetMethod("RunBundled", flags)!.Invoke(null, [check]);
            var hash = product.GetType("WallpaperControl.LauncherRecoveryTransitionApproval", true)!.GetProperty("BuildHash", flags)!.GetValue(null);
            Console.WriteLine(JsonSerializer.Serialize(new { Checks = count, BuildHash = hash, ProductMainEntered = false }));
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
