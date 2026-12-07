extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Runtime.InteropServices;

// Process-local HKCU redirection for the legacy notification UI fixture only.
// SettingsForm.SaveAndClose still exercises its real persistence implementation.
// No production registry value is read, written or restored by this fixture.
internal sealed class NotificationRegistryIsolation:IDisposable
{
    private readonly string path="Software\\WallpaperControl.NotificationIsolation-"+Guid.NewGuid().ToString("N");
    private readonly RegistryKey key;
    private readonly string language=App.Localization.CurrentLanguage;
    private static readonly IntPtr CurrentUser=new(unchecked((int)0x80000001));
    [DllImport("advapi32.dll")] private static extern int RegOverridePredefKey(IntPtr predefined,IntPtr replacement);
    internal NotificationRegistryIsolation()
    {
        key=Registry.CurrentUser.CreateSubKey(path);
        int error=RegOverridePredefKey(CurrentUser,key.Handle.DangerousGetHandle());
        if(error!=0){key.Dispose();Registry.CurrentUser.DeleteSubKeyTree(path,false);throw new System.ComponentModel.Win32Exception(error);}
    }
    public void Dispose()
    {
        int error=RegOverridePredefKey(CurrentUser,IntPtr.Zero);
        if(error!=0)throw new System.ComponentModel.Win32Exception(error);
        key.Dispose();Registry.CurrentUser.DeleteSubKeyTree(path,false);
        typeof(App.Localization).GetMethod("ApplyLanguage",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.Invoke(null,[language,false]);
    }
}
