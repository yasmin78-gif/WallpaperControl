namespace WallpaperControl;
internal static class LauncherActivationArguments
{
    internal static string? ExplicitApproval(IEnumerable<string> arguments)
    {
        var args=arguments.Where(a=>a.StartsWith("--launcher-v2",StringComparison.OrdinalIgnoreCase)).ToArray();
        if(args.Length==0)return null;
        const string prefix="--launcher-v2-approval=";
        if(args.Length!=1||!args[0].StartsWith(prefix,StringComparison.Ordinal)||!Path.IsPathFullyQualified(args[0][prefix.Length..]))
            throw new ArgumentException("One explicit absolute V2 approval file is required.");
        return args[0][prefix.Length..];
    }
}
