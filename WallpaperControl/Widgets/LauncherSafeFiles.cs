using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace WallpaperControl;

// Windows-only, pinned ancestor handles, no directory rename/delete sharing, no-follow files.
// This guards path operations; it is not an ACL sandbox against a hostile process with the same SID.
internal sealed class LauncherSafeDirectory : IDisposable
{
    private readonly List<SafeFileHandle> parents = [];
    internal string PathName { get; }
    internal LauncherSafeDirectory(string path, bool create)
    {
        PathName = Path.GetFullPath(path);
        if (!Path.IsPathFullyQualified(path) || PathName.StartsWith(@"\") || PathName.IndexOf(':', 2) >= 0)
            throw new IOException("Only absolute local drive paths are supported.");
        var root = Path.GetPathRoot(PathName)!;
        var parts = PathName[root.Length..].Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);
        string current = root;
        try
        {
            Pin(current, false);
            foreach (var part in parts) { current = Path.Combine(current, part); Pin(current, create); }
        }
        catch { Dispose(); throw; }
    }
    private static string NativePath(string path)=>@"\\?\"+Path.GetFullPath(path);
    internal static string CanonicalResourcePath(string path)
    {
        if(path.StartsWith(@"\\?\",StringComparison.Ordinal))path=path[4..];path=Path.GetFullPath(path);
        if(path.StartsWith(@"\\",StringComparison.Ordinal))throw new IOException("Unresolved remote resource alias protects cleanup");
        using var handle=CreateFile(NativePath(path),0,7,IntPtr.Zero,3,0x02000000,IntPtr.Zero);
        if(handle.IsInvalid){int error=Marshal.GetLastWin32Error();if(error is 2 or 3)return path;throw new IOException("Cannot establish resource identity",new Win32Exception(error));}
        var buffer=new System.Text.StringBuilder(512);uint length=GetFinalPathNameByHandle(handle,buffer,(uint)buffer.Capacity,0);if(length>=buffer.Capacity&&length<32768){buffer=new System.Text.StringBuilder(checked((int)length+1));length=GetFinalPathNameByHandle(handle,buffer,(uint)buffer.Capacity,0);}if(length==0||length>=buffer.Capacity)throw new IOException("Cannot normalize resource identity");string value=buffer.ToString();return value.StartsWith(@"\\?\",StringComparison.Ordinal)?value[4..]:value;
    }
    private void Pin(string directory, bool create)
    {
        if (create && !Directory.Exists(directory)) Directory.CreateDirectory(directory);
        var handle = CreateFile(NativePath(directory), 0, 3, IntPtr.Zero, 3, 0x02200000, IntPtr.Zero);
        try
        {
            Verify(handle, true); parents.Add(handle);
        }
        catch { handle.Dispose(); throw; }
    }
    internal static void FileName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name is "." or ".." || name != Path.GetFileName(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new IOException("Unsafe child name.");
    }
    private string Child(string name) { FileName(name); return Path.Combine(PathName, name); }
    private static void Verify(SafeFileHandle handle, bool directory)
    {
        if (handle.IsInvalid || !GetFileInformationByHandle(handle, out var info)) throw new IOException("Cannot inspect filesystem handle.", new Win32Exception(Marshal.GetLastWin32Error()));
        if ((info.Attributes & 0x400) != 0 || ((info.Attributes & 0x10) != 0) != directory || (!directory && info.Links != 1))
            throw new IOException("Reparse points, hardlinks or unexpected node types are not permitted.");
    }
    private FileStream OpenRead(string name)
    {
        var handle = CreateFile(NativePath(Child(name)), 0x80000000, 1, IntPtr.Zero, 3, 0x08200000, IntPtr.Zero);
        try { Verify(handle, false); return new FileStream(handle, FileAccess.Read); }
        catch { handle.Dispose(); throw; }
    }
    internal bool Exists(string name)
    {
        try
        {
            var attributes = File.GetAttributes(Child(name));
            if ((attributes & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0) throw new IOException("Unexpected resource node.");
            return true;
        }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
    }
    internal byte[] Read(string name, long maximum)
    {
        using var stream = OpenRead(name);
        if (stream.Length > maximum) throw new IOException("File size budget exceeded.");
        var bytes = new byte[checked((int)stream.Length)]; stream.ReadExactly(bytes); return bytes;
    }
    internal (long Length,string Hash) HashFile(string name)
    {using var stream=OpenRead(name);return(stream.Length,Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)));}
    internal long Length(string name) { using var stream = OpenRead(name); return stream.Length; }
    internal void WriteNew(string name, byte[] bytes)
    {
        using var stream = new FileStream(Child(name), FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
        stream.Write(bytes); stream.Flush(true);
    }
    internal string[] Files() => Directory.GetFiles(PathName).Select(Path.GetFileName).Cast<string>().ToArray();
    internal string[] Directories() => Directory.GetDirectories(PathName).Select(Path.GetFileName).Cast<string>().ToArray();
    internal void MoveDirectory(string source, string destination) => Directory.Move(Child(source), Child(destination));
    internal void DeleteFile(string name)
    {
        // Inspect before deletion; ancestor handles remain pinned. Never recurse or follow a reparse point.
        using (var stream = OpenRead(name)) { }
        File.Delete(Child(name));
    }
    internal void DeleteEmptyDirectory(string name) => Directory.Delete(Child(name), false);
    public void Dispose() { for (int i = parents.Count - 1; i >= 0; i--) parents[i].Dispose(); parents.Clear(); }
    [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr security, uint creation, uint flags, IntPtr template);
    [DllImport("kernel32.dll",EntryPoint="GetFinalPathNameByHandleW",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern uint GetFinalPathNameByHandle(SafeFileHandle file,System.Text.StringBuilder path,uint size,uint flags);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetFileInformationByHandle(SafeFileHandle handle, out FileInfoNative info);
    [StructLayout(LayoutKind.Sequential)]
    private struct FileInfoNative
    {
        internal uint Attributes;
        internal System.Runtime.InteropServices.ComTypes.FILETIME Created, Accessed, Written;
        internal uint Volume, SizeHigh, SizeLow, Links, IndexHigh, IndexLow;
    }
}

internal enum LauncherBackupAssetState { Owned, Missing, External }
internal sealed record LauncherBackupAsset(string OriginalPath, LauncherResourceKind Kind, LauncherBackupAssetState State,
    string? StoredName, string? Hash, long Length);
internal sealed partial class LauncherManagedAssets
{
    private readonly string shortcuts, icons;
    internal LauncherManagedAssets(string shortcuts, string icons)
    { this.shortcuts = Path.TrimEndingDirectorySeparator(Path.GetFullPath(shortcuts)); this.icons = Path.TrimEndingDirectorySeparator(Path.GetFullPath(icons)); }
    internal bool Owns(string path, LauncherResourceKind kind)
    {
        try
        {
            if (!Path.IsPathFullyQualified(path)) return false;
            var full = Path.GetFullPath(path);
            return string.Equals(Path.GetDirectoryName(full), kind == LauncherResourceKind.ManagedShortcut ? shortcuts : icons, StringComparison.OrdinalIgnoreCase)
                && Path.GetExtension(full).Equals(kind == LauncherResourceKind.ManagedShortcut ? ".lnk" : ".png", StringComparison.OrdinalIgnoreCase)
                && Guid.TryParseExact(Path.GetFileNameWithoutExtension(full), "N", out _);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException) { return false; }
    }
    internal (LauncherBackupAsset Asset, byte[]? Bytes) Capture(LauncherResourceReference reference)
    {
        if (!Owns(reference.Path, reference.Kind))
        {
            if (reference.Kind == LauncherResourceKind.ManagedShortcut) throw new IOException("Managed shortcut outside trusted storage.");
            return (new(reference.Path, reference.Kind, LauncherBackupAssetState.External, null, null, 0), null);
        }
        var root = reference.Kind == LauncherResourceKind.ManagedShortcut ? shortcuts : icons;
        // A missing root means a missing resource; existing ancestors still must be safe.
        using var directory = new LauncherSafeDirectory(root, true);
        var name = Path.GetFileName(reference.Path);
        if (!directory.Exists(name)) return (new(reference.Path, reference.Kind, LauncherBackupAssetState.Missing, null, null, 0), null);
        var bytes = directory.Read(name, 64L * 1024 * 1024);
        var storedName = Guid.NewGuid().ToString("N") + Path.GetExtension(name).ToLowerInvariant();
        return (new(reference.Path, reference.Kind, LauncherBackupAssetState.Owned, storedName, LauncherBackupStore.Hash(bytes), bytes.Length), bytes);
    }
    internal string Import(LauncherBackupAsset asset, byte[] bytes)
    {
        var root = asset.Kind == LauncherResourceKind.ManagedShortcut ? shortcuts : icons;
        using var directory = new LauncherSafeDirectory(root, true);
        string path = Guid.NewGuid().ToString("N") + (asset.Kind == LauncherResourceKind.ManagedShortcut ? ".lnk" : ".png");
        if (bytes.LongLength != asset.Length || LauncherBackupStore.Hash(bytes) != asset.Hash) throw new IOException("Restore source hash mismatch.");
        directory.WriteNew(path, bytes);
        if (LauncherBackupStore.Hash(directory.Read(path, 64L * 1024 * 1024)) != asset.Hash) throw new IOException("Restored resource readback mismatch.");
        return Path.Combine(root, path);
    }
}
