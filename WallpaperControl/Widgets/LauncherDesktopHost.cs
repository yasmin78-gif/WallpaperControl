namespace WallpaperControl;
internal interface ILauncherDesktopHost
{
    void Show(Form window);
    bool Attach(Form window,Point location);
    bool Keep(Form window);
    void Interact(Form window);
}
internal sealed class WindowsLauncherDesktopHost : ILauncherDesktopHost
{
    public void Show(Form window)=>window.Show();
    public bool Attach(Form window,Point location)=>DesktopWidgetNative.AttachToDesktop(window,location);
    public bool Keep(Form window)=>DesktopWidgetNative.KeepOnDesktop(window);
    public void Interact(Form window)=>DesktopWidgetNative.EnableInteraction(window);
}
internal sealed partial class LauncherAggregateContext
{
    internal ILauncherDesktopHost? DesktopHost { get; private set; }
    // Same host path, deliberately bound to the strict synthetic key/root and a fake
    // desktop adapter. Never grants production store, process or shell capabilities.
    internal static LauncherAggregateContext CreateHostFixture(string key,string root,ILauncherDesktopHost desktop,
        ILauncherDocumentStore? store=null,ILauncherLegacySource? legacy=null)
    {
        var context=CreateIsolated(key,root,store,legacy);
        context.UsesProductionHost=true; context.DesktopHost=desktop; return context;
    }
}
