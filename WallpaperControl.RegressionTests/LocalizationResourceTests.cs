extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Globalization;
using System.Reflection;

internal static class LocalizationResourceTests
{
    internal static void Run(Action<bool,string> check)
    {
        // Run exactly the audit used by Debug startup, without initializing the real profile or UI.
        App.Localization.RefreshAvailableLanguages();
        check(App.Localization.AvailableLanguages.Select(l=>l.Code).Order().SequenceEqual(new[]{"de","en","es","fr","ja"}),"All five supported satellite resource sets are available");
        var audit=typeof(App.Localization).GetMethod("ValidateResources",BindingFlags.Static|BindingFlags.NonPublic)??throw new MissingMethodException("Localization audit");
        try{audit.Invoke(null,null);}catch(TargetInvocationException ex){throw new InvalidOperationException("Startup localization audit failed",ex.InnerException??ex);}
        check(true,"Actual Debug startup audit accepts all translated keys and placeholder signatures");
        foreach(var language in App.Localization.AvailableLanguages)
        {
            var culture=CultureInfo.GetCultureInfo(language.Code);
            var confirm=string.Format(culture,App.Localization.Get("LauncherFolderRemoveConfirm",language.Code),"SYNTHETIC",17);
            check(confirm.Contains("SYNTHETIC")&&confirm.Contains("17")&&!confirm.Contains("{0}"),"Localized folder deletion confirmation retains name and count: "+language.Code);
            var summary=string.Format(culture,App.Localization.Get("LauncherMultiFinishedSummary",language.Code),11,22,33,44);
            check(new[]{"11","22","33","44"}.All(summary.Contains),"Localized multistarter result formats all four outcome counts: "+language.Code);
        }
    }
}
