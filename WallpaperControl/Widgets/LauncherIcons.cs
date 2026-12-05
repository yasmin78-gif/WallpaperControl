using System.Runtime.InteropServices;
namespace WallpaperControl;
internal static class LauncherIcons
{
    // Run on a worker. The owned HICON is always freed after making a managed copy.
    internal static Bitmap Load(LauncherEntry entry,int pixels=32)
    {
        if(LauncherTargets.IsWebsite(entry.Target))return SystemIcons.Information.ToBitmap();
        var info=new ShellInfo();
        int initialized=CoInitializeEx(IntPtr.Zero,0);
        try
        {
            if(pixels>32)
            {
                object? factory=null;IntPtr bitmap=IntPtr.Zero;
                try
                {
                    var iid=typeof(IShellItemImageFactory).GUID;
                    if(SHCreateItemFromParsingName(entry.Target,IntPtr.Zero,ref iid,out factory)==0&&factory is IShellItemImageFactory image&&image.GetImage(new(){Width=pixels,Height=pixels},5,out bitmap)==0&&bitmap!=IntPtr.Zero)
                        return CopyShellBitmap(bitmap);
                }
                catch(COMException) { }
                finally {if(bitmap!=IntPtr.Zero)DeleteObject(bitmap);if(factory!=null&&Marshal.IsComObject(factory))Marshal.ReleaseComObject(factory);}
            }
            if(SHGetFileInfo(entry.Target,0,ref info,(uint)Marshal.SizeOf<ShellInfo>(),0x100)!=IntPtr.Zero&&info.Icon!=IntPtr.Zero)
            { using var icon=Icon.FromHandle(info.Icon); return icon.ToBitmap(); }
        }
        finally { if(info.Icon!=IntPtr.Zero)DestroyIcon(info.Icon); if(initialized>=0)CoUninitialize(); }
        return SystemIcons.Application.ToBitmap();
    }
    private static Bitmap CopyShellBitmap(IntPtr handle)
    {
        using var dimensions=Image.FromHbitmap(handle);
        var result=new Bitmap(dimensions.Width,dimensions.Height,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        var data=result.LockBits(new(0,0,result.Width,result.Height),System.Drawing.Imaging.ImageLockMode.WriteOnly,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        IntPtr dc=CreateCompatibleDC(IntPtr.Zero);
        try
        {
            var info=new BitmapHeader {Size=(uint)Marshal.SizeOf<BitmapHeader>(),Width=result.Width,Height=-result.Height,Planes=1,BitCount=32};
            // Shell image-factory DIBs contain premultiplied BGRA; FromHbitmap alone drops alpha.
            if(GetDIBits(dc,handle,0,(uint)result.Height,data.Scan0,ref info,0)!=result.Height)throw new COMException("Shell bitmap read failed");
        }
        catch {result.UnlockBits(data);result.Dispose();throw;}
        finally {if(dc!=IntPtr.Zero)DeleteDC(dc);}
        result.UnlockBits(data);return result;
    }
    [StructLayout(LayoutKind.Sequential)] private struct BitmapHeader
    {public uint Size;public int Width,Height;public ushort Planes,BitCount;public uint Compression,SizeImage;public int XPelsPerMeter,YPelsPerMeter;public uint ClrUsed,ClrImportant;}
    [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] [return:MarshalAs(UnmanagedType.Bool)] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern int GetDIBits(IntPtr dc,IntPtr bitmap,uint start,uint lines,IntPtr bits,ref BitmapHeader info,uint usage);
    [StructLayout(LayoutKind.Sequential)] private struct NativeSize {public int Width;public int Height;}
    [ComImport,Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellItemImageFactory { [PreserveSig] int GetImage(NativeSize size,uint flags,out IntPtr bitmap); }
    [DllImport("shell32.dll",CharSet=CharSet.Unicode)] private static extern int SHCreateItemFromParsingName(string path,IntPtr bind,ref Guid iid,[MarshalAs(UnmanagedType.IUnknown)] out object? factory);
    [DllImport("gdi32.dll")] [return:MarshalAs(UnmanagedType.Bool)] private static extern bool DeleteObject(IntPtr bitmap);
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] private struct ShellInfo
    { public IntPtr Icon; public int Index; public uint Attributes; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)] public string DisplayName; [MarshalAs(UnmanagedType.ByValTStr,SizeConst=80)] public string TypeName; }
    [DllImport("shell32.dll",EntryPoint="SHGetFileInfoW",CharSet=CharSet.Unicode)] private static extern IntPtr SHGetFileInfo(string path,uint attributes,ref ShellInfo info,uint size,uint flags);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool DestroyIcon(IntPtr icon);
    [DllImport("ole32.dll")] private static extern int CoInitializeEx(IntPtr reserved,uint flags);
    [DllImport("ole32.dll")] private static extern void CoUninitialize();
}
