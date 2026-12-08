using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace WallpaperControl;

/// <summary>Exact Windows requests; never enables hibernation, elevates, or forces applications closed.</summary>
internal sealed class WindowsPowerActionService : IPowerActionService
{
    public string? UnavailableReason(PowerAction action)
    {
        if (!Enum.IsDefined(action) || !Environment.UserInteractive) return "PowerUnavailable";
        try
        {
            if (Policy("System", "DisableLockWorkstation") && action == PowerAction.Lock
                || Policy("Explorer", "NoLogoff") && action == PowerAction.SignOut
                || Policy("Explorer", "NoClose") && action is PowerAction.Shutdown or PowerAction.Restart or PowerAction.Sleep or PowerAction.Hibernate)
                return "PowerPolicy";
            if (action is PowerAction.Lock or PowerAction.SignOut) return null;
            if (!HasShutdownPrivilege()) return "PowerPrivilege";
            PowerCapabilities caps = new();
            if (!GetPwrCapabilities(out caps)) return "PowerUnavailable";
            return Supports(action, caps) ? null : "PowerUnavailable";
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or Win32Exception)
        { return "PowerUnavailable"; }
    }

    internal static bool Supports(PowerAction action, PowerCapabilities caps) => action switch
    {
        PowerAction.Sleep => caps.S1 != 0 || caps.S2 != 0 || caps.S3 != 0 || caps.AoAc != 0,
        PowerAction.Hibernate => caps.S4 != 0 && caps.HiberFile != 0 && caps.HiberFileType == 2,
        PowerAction.Shutdown => caps.S5 != 0,
        PowerAction.Restart or PowerAction.Lock or PowerAction.SignOut => true,
        _ => false
    };
    private static bool Policy(string area, string name)
    {
        foreach (var hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            using var key = hive.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Policies\" + area);
            if (key?.GetValue(name) is int value && value != 0) return true;
        }
        return false;
    }
    private static bool HasShutdownPrivilege()
    {
        if (!OpenProcessToken(new IntPtr(-1), 8, out var token)) return false;
        using (token)
        {
            if (!LookupPrivilegeValue(null, "SeShutdownPrivilege", out var luid)) return false;
            GetTokenInformation(token, 3, IntPtr.Zero, 0, out int length);
            if (length <= 0) return false;
            IntPtr buffer = Marshal.AllocHGlobal(length);
            try
            {
                if (!GetTokenInformation(token, 3, buffer, length, out _)) return false;
                int count = Marshal.ReadInt32(buffer);
                for (int i = 0; i < count; i++)
                {
                    int offset = 4 + i * 12;
                    if (Marshal.ReadInt64(buffer, offset) == luid && (Marshal.ReadInt32(buffer, offset + 8) & 4) == 0) return true;
                }
                return false;
            }
            finally { Marshal.FreeHGlobal(buffer); }
        }
    }
    public Task ExecuteAsync(PowerAction action) => Task.Run(() =>
    {
        if (UnavailableReason(action) is string reason) throw new InvalidOperationException(reason);
        if (action == PowerAction.Lock) { Check(LockWorkStation()); return; }
        if (action == PowerAction.SignOut) { Check(ExitWindowsEx(0, 0)); return; }
        Check(OpenProcessToken(new IntPtr(-1), 0x28, out var token));
        using (token)
        {
            Check(LookupPrivilegeValue(null, "SeShutdownPrivilege", out var luid));
            TokenPrivileges requested = new() { Count = 1, Luid = luid, Attributes = 2 };
            Check(AdjustTokenPrivileges(token, false, ref requested, Marshal.SizeOf<TokenPrivileges>(), out var previous, out _));
            int error = Marshal.GetLastWin32Error();
            try
            {
                if (error != 0) throw new Win32Exception(error);
                if (action is PowerAction.Sleep or PowerAction.Hibernate)
                    Check(SetSuspendState(action == PowerAction.Hibernate, false, false));
                else Check(ExitWindowsEx(ExitFlags(action), 0x80000000));
            }
            finally
            {
                if (!AdjustTokenPrivileges(token, false, ref previous, 0, IntPtr.Zero, IntPtr.Zero))
                    AppLogger.Warning("Power-Widget privilege restore", new Win32Exception());
            }
        }
    });
    // Neither EWX_FORCE nor EWX_FORCEIFHUNG: Windows retains its unsaved-document protection.
    internal static uint ExitFlags(PowerAction action) => action switch
    { PowerAction.Shutdown => 8, PowerAction.Restart => 2, PowerAction.SignOut => 0, _ => throw new ArgumentOutOfRangeException(nameof(action)) };
    private static void Check(bool success) { if (!success) throw new Win32Exception(Marshal.GetLastWin32Error()); }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct TokenPrivileges { internal uint Count; internal long Luid; internal uint Attributes; }
    // Stable WinSDK layout on supported Windows 10+: BOOLEAN is one byte.
    [StructLayout(LayoutKind.Explicit, Size = 76)]
    internal struct PowerCapabilities
    {
        [FieldOffset(3)] internal byte S1;
        [FieldOffset(4)] internal byte S2;
        [FieldOffset(5)] internal byte S3;
        [FieldOffset(6)] internal byte S4;
        [FieldOffset(7)] internal byte S5;
        [FieldOffset(8)] internal byte HiberFile;
        [FieldOffset(20)] internal byte AoAc;
        [FieldOffset(22)] internal byte HiberFileType;
    }
    [DllImport("powrprof.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool GetPwrCapabilities(out PowerCapabilities capabilities);
    [DllImport("powrprof.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.U1)]
    private static extern bool SetSuspendState([MarshalAs(UnmanagedType.U1)] bool hibernate, [MarshalAs(UnmanagedType.U1)] bool force, [MarshalAs(UnmanagedType.U1)] bool disableWakeEvents);
    [DllImport("user32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool ExitWindowsEx(uint flags, uint reason);
    [DllImport("user32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool LockWorkStation();
    [DllImport("advapi32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool OpenProcessToken(IntPtr process, uint access, out SafeAccessTokenHandle token);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool LookupPrivilegeValue(string? system, string name, out long luid);
    [DllImport("advapi32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GetTokenInformation(SafeAccessTokenHandle token, int informationClass, IntPtr information, int length, out int returnedLength);
    [DllImport("advapi32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool AdjustTokenPrivileges(SafeAccessTokenHandle token, bool disableAll, ref TokenPrivileges state, int length, IntPtr previous, IntPtr returnedLength);
    [DllImport("advapi32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool AdjustTokenPrivileges(SafeAccessTokenHandle token, bool disableAll, ref TokenPrivileges state, int length, out TokenPrivileges previous, out int returnedLength);
}
