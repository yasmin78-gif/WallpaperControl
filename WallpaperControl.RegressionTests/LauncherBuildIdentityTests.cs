extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using System.Security.Cryptography;

internal static class LauncherBuildIdentityTests
{
    internal static void Run(Action<bool, string> check) => Checks(check, false);
    internal static void RunBundled(Action<bool, string> check) => Checks(check, true);
    private static void Checks(Action<bool, string> check, bool bundled)
    {
        var product = typeof(App.LauncherRecoveryTransitionApproval).Assembly;
        string actual = App.LauncherRecoveryTransitionApproval.BuildHash;
        string expectedPath = bundled ? Environment.ProcessPath! : product.Location;
        check(actual == Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(expectedPath))),
            bundled ? "Bundled identity hashes the actual running product EXE" : "Ordinary identity preserves the original product DLL hash");
        bool Refuses(Action action) { try { action(); return false; } catch (IOException) { return true; } }
        foreach (string? path in new string?[] { null, "", "WallpaperControl.exe", Path.Combine(Path.GetTempPath(), "dotnet.exe") })
            check(Refuses(() => App.LauncherBuildIdentity.BundledPath(product, product, path)), "Unreliable or foreign executable path rejected");
        check(Refuses(() => App.LauncherBuildIdentity.BundledPath(product, null, expectedPath)), "Missing entry assembly rejected");
        check(Refuses(() => App.LauncherBuildIdentity.BundledPath(product, typeof(LauncherBuildIdentityTests).Assembly, expectedPath)), "Foreign testhost entry assembly rejected");
        string root = Path.Combine(Path.GetTempPath(), "WC-BuildHash-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(root);
        check(Refuses(() => App.LauncherBuildIdentity.ReadHash(Path.Combine(root, "missing.exe"))), "Missing build bytes cannot produce a fallback hash");
        string locked = Path.Combine(root, "locked.exe"); File.WriteAllText(locked, "synthetic bytes");
        using (var stream = new FileStream(locked, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            check(Refuses(() => App.LauncherBuildIdentity.ReadHash(locked)), "Unreadable build bytes remain blocked");
        using var f = new LauncherRecoveryTests.Profile(); f.Change("Synthetic approved identity");
        var plan = App.LauncherRecoveryBasis.PreviewTransition(f.Identity, f.Store, f.Legacy);
        var approval = new App.LauncherRecoveryTransitionApproval(1, App.LauncherRecoveryTransitionApproval.RequiredPurpose, true, true,
            App.LauncherRecoveryTransitionApproval.Confirmation, f.Identity, plan.Binding, plan.SourceHash, plan.LegacyHash,
            plan.InventoryHash, new string('A', 64), [actual]);
        string permit = App.LauncherRecoveryTransitionApproval.Location(f.Identity);
        try
        {
            File.WriteAllBytes(permit, App.LauncherRecoveryCodec.Encode(approval));
            check(App.LauncherRecoveryTransitionApproval.ReadApproved(f.Identity) == approval ||
                App.LauncherRecoveryTransitionApproval.ReadApproved(f.Identity)?.BuildHashes.Single() == actual, "Matching concrete build approval accepted");
            File.WriteAllBytes(permit, App.LauncherRecoveryCodec.Encode(approval with { BuildHashes = [new string('B', 64)] }));
            check(Refuses(() => App.LauncherRecoveryTransitionApproval.ReadApproved(f.Identity)), "Different build approval rejected without reinterpretation");
            File.WriteAllBytes(permit, App.LauncherRecoveryCodec.Encode(approval));
            string raw = f.Store.Read()!.Raw;
            App.LauncherRegularStartup.Prepare(f.Identity, f.Store, f.Legacy, "de", _ => throw new Exception("No migration"), () => true);
            File.Delete(permit);
            App.LauncherRegularStartup.Prepare(f.Identity, f.Store, f.Legacy, "de", _ => throw new Exception("No migration"), () => throw new Exception("No renewed approval"));
            check(f.Store.Read()!.Raw == raw && App.LauncherRecoveryBasis.Exists(f.Root), "Healthy established basis restarts without a new approval or migration");
        }
        finally { File.Delete(permit); }
    }
}
