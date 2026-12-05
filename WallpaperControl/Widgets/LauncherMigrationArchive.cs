using System.Text.Json;
namespace WallpaperControl;

internal sealed class LauncherMigrationArchiveException(string code) : IOException(code)
{
    internal string Code { get; } = code;
}
internal static class LauncherMigrationEncoding
{
    // Explicit code units, not an Encoder with replacement fallback. Includes unpaired surrogates.
    internal static byte[] Encode(string value)
    {
        var bytes = new byte[checked(value.Length * 2)];
        for (int i = 0; i < value.Length; i++) { bytes[2 * i] = (byte)value[i]; bytes[2 * i + 1] = (byte)(value[i] >> 8); }
        return bytes;
    }
    internal static string Decode(byte[] bytes)
    {
        if (bytes.Length % 2 != 0) throw new IOException("Odd UTF16 archive byte count.");
        var chars = new char[bytes.Length / 2];
        for (int i = 0; i < chars.Length; i++) chars[i] = (char)(bytes[2 * i] | (bytes[2 * i + 1] << 8));
        return new string(chars);
    }
    internal static string Base64(string value) => Convert.ToBase64String(Encode(value));
}
internal sealed partial class LauncherManagedAssets
{
    internal string MigrationPolicyKey => shortcuts.ToUpperInvariant() + "\n" + icons.ToUpperInvariant();
    // Deliberately confined to the isolated migration archive, never regular cleanup/ownership.
    internal bool AllowsLegacy(string path, LauncherResourceKind kind)
    {
        try
        {
            if (!Path.IsPathFullyQualified(path)) return false;
            var full = Path.GetFullPath(path); var name = Path.GetFileName(full);
            LauncherSafeDirectory.FileName(name);
            if (name.Contains(':')) return false;
            string extension = Path.GetExtension(full).ToLowerInvariant();
            return string.Equals(Path.GetDirectoryName(full), kind == LauncherResourceKind.ManagedShortcut ? shortcuts : icons, StringComparison.OrdinalIgnoreCase)
                && (kind == LauncherResourceKind.ManagedShortcut ? extension == ".lnk" : new[] { ".png", ".ico", ".jpg", ".jpeg", ".webp" }.Contains(extension));
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException) { return false; }
    }
    internal (LauncherBackupAsset Asset, byte[]? Bytes) CaptureLegacy(LauncherResourceReference reference)
    {
        if (!AllowsLegacy(reference.Path, reference.Kind)) return (new(reference.Path, reference.Kind, LauncherBackupAssetState.External, null, null, 0), null);
        var folder = reference.Kind == LauncherResourceKind.ManagedShortcut ? shortcuts : icons;
        using var directory = new LauncherSafeDirectory(folder, true);
        string name = Path.GetFileName(reference.Path);
        if (!directory.Exists(name)) return (new(reference.Path, reference.Kind, LauncherBackupAssetState.Missing, null, null, 0), null);
        var bytes = directory.Read(name, 64L * 1024 * 1024);
        string archived = Guid.NewGuid().ToString("N") + (reference.Kind == LauncherResourceKind.ManagedShortcut ? ".lnk" : ".png");
        return (new(reference.Path, reference.Kind, LauncherBackupAssetState.Owned, archived, LauncherBackupStore.Hash(bytes), bytes.LongLength), bytes);
    }
}
internal sealed partial class LauncherBackupStore
{
    internal Guid PrepareMigration(LauncherStoredValue source, string planJson, IReadOnlyList<LauncherResourceReference> knownResources, Guid migrationId)
    {
        using var gate = Acquire(); using var directory = new LauncherSafeDirectory(root, true);
        string published = migrationId.ToString("N"), pending = ".pending-" + published;
        if (directory.Files().Length != 0) throw new LauncherMigrationArchiveException("UnrecognizedBackupCatalogFiles");
        string? selected = null;
        foreach (var name in directory.Directories())
        {
            bool isPending = name == pending;
            if (!Guid.TryParseExact(name, "N", out var id) && !isPending) throw new LauncherMigrationArchiveException("IncompleteOrUnknownBackupBlocksMigration");
            if (isPending) id = migrationId;
            var package = ReadDirectory(name, id);
            if (!package.Manifest.Protected) continue;
            if (selected != null) throw new LauncherMigrationArchiveException("ConflictingProtectedArchives");
            if (package.Manifest.FormatVersion != 2) throw new LauncherMigrationArchiveException("ProtectedArchiveMissingMigrationPlan");
            if (package.Stored != source) throw new LauncherMigrationArchiveException("ProtectedSourceChanged");
            if (package.MigrationPlanJson != planJson) throw new LauncherMigrationArchiveException("ProtectedMigrationContextChanged");
            if (id != migrationId) throw new LauncherMigrationArchiveException("MigrationIdentityConflict");
            selected = name;
        }
        if (selected != null)
        {
            if (selected == pending) { directory.MoveDirectory(pending, published); ReadDirectory(published, migrationId); }
            return migrationId;
        }
        return CreateCore(source, true, knownResources, planJson, migrationId);
    }
}
