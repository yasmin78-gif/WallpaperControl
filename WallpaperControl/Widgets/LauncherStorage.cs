using Microsoft.Win32;
using System.Security.Cryptography;
using System.Text;

namespace WallpaperControl;

internal sealed record LauncherStoredValue(string Raw, bool IsJsonString = true, string NativeKind = "String")
{
    internal string Hash => Convert.ToHexString(SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes((NativeKind + "\n" + IsJsonString + "\n" + Raw).AsSpan())));
}
internal interface ILauncherDocumentStore
{
    string Identity { get; }
    IDisposable Acquire();
    LauncherStoredValue? Read();
    void Write(string json);
}

// A fresh handle per acquisition avoids sharing a thread-owned Mutex object.
internal static class LauncherStorageGate
{
    internal static IDisposable Acquire(string identity)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(identity)));
        var mutex = new Mutex(false, @"Global\WallpaperControl.LauncherV2." + SingleInstanceGuard.UserKey + "." + hash);
        bool held;
        try { held = mutex.WaitOne(TimeSpan.FromSeconds(15)); }
        catch (AbandonedMutexException) { held = true; }
        if (!held) { mutex.Dispose(); throw new TimeoutException("Launcher storage is busy."); }
        return new Lease(mutex);
    }
    private sealed class Lease(Mutex mutex) : IDisposable
    {
        public void Dispose() { mutex.ReleaseMutex(); mutex.Dispose(); }
    }
}

// Explicit path only. Nothing constructs this adapter in the production launcher in Phase 01B.
internal sealed class LauncherRegistryDocumentStore : ILauncherDocumentStore
{
    internal const string ValueName = "LauncherWidgetConfigurationV2";
    private readonly string registryPath;
    public string Identity => "HKCU\\" + registryPath.ToUpperInvariant() + "\\" + ValueName.ToUpperInvariant();
    internal LauncherRegistryDocumentStore(string registryPath)
    {
        if (string.IsNullOrWhiteSpace(registryPath) || registryPath.StartsWith('\\') || registryPath.EndsWith('\\') || registryPath.Contains("\\\\"))
            throw new ArgumentException("A canonical registry subkey is required.");
        this.registryPath = registryPath;
    }
    public IDisposable Acquire() => LauncherStorageGate.Acquire(Identity);
    public LauncherStoredValue? Read()
    {
        using var key = Registry.CurrentUser.OpenSubKey(registryPath);
        if (key == null || !key.GetValueNames().Contains(ValueName, StringComparer.OrdinalIgnoreCase)) return null;
        var kind = key.GetValueKind(ValueName);
        var value = key.GetValue(ValueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        return kind == RegistryValueKind.String && value is string json
            ? new(json) : new(System.Text.Json.JsonSerializer.Serialize(value), false, kind.ToString());
    }
    public void Write(string json)
    {
        using var key = Registry.CurrentUser.CreateSubKey(registryPath);
        key.SetValue(ValueName, json, RegistryValueKind.String);
    }
}

internal enum LauncherLoadStatus { Missing, Valid, Corrupt, Unsupported, StorageError, Indeterminate }
internal sealed record LauncherVersion(long Revision, string Hash);
internal sealed record LauncherRepositoryState(LauncherLoadStatus Status, LauncherStoredValue? Stored,
    IReadOnlyList<LauncherValidationIssue> Issues)
{
    // Every call materializes a caller-owned tree, never the repository's internal DTO.
    internal LauncherDocument? GetDocument() => Status == LauncherLoadStatus.Valid ? LauncherDocumentJson.Read(Stored!.Raw).Document : null;
    internal LauncherVersion? Version => Status == LauncherLoadStatus.Valid ? new(GetDocument()!.Revision, Stored!.Hash) : null;
    internal static LauncherRepositoryState Decode(LauncherStoredValue? stored)
    {
        if (stored == null) return new(LauncherLoadStatus.Missing, null, []);
        if (!stored.IsJsonString) return new(LauncherLoadStatus.Unsupported, stored, [new("UnsupportedRegistryType", "$")]);
        var parsed = LauncherDocumentJson.Read(stored.Raw);
        if (parsed.CanEdit) return new(LauncherLoadStatus.Valid, stored, []);
        var unsupported = parsed.Issues.Any(i => i.Code is "UnsupportedSchemaVersion" or "UnknownElementType");
        return new(unsupported ? LauncherLoadStatus.Unsupported : LauncherLoadStatus.Corrupt, stored, parsed.Issues);
    }
}
internal enum LauncherCommitStatus
{
    Committed, Unchanged, Conflict, Missing, Blocked, Invalid, OperationFailed, SerializationFailed,
    BackupFailed, WriteFailed, Indeterminate, ReadFailed, RevisionOverflow, RestoreFailed
}
internal sealed record LauncherCommitResult(LauncherCommitStatus Status, LauncherRepositoryState? State = null,
    string? ErrorCode = null, Guid? BackupId = null, bool NotificationFailed = false, Guid? CreatedWidgetId = null)
{
    internal bool Confirmed => Status is LauncherCommitStatus.Committed or LauncherCommitStatus.Unchanged;
}
internal sealed record LauncherOperationDecision(bool Success, string? ErrorCode = null)
{
    internal static LauncherOperationDecision Applied => new(true);
    internal static LauncherOperationDecision Reject(string code) => new(false, code);
}
