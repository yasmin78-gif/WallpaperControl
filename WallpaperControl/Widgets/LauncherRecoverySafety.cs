using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace WallpaperControl;

internal static class LauncherRecoveryCodec
{
    private sealed record Envelope(string Payload,string Hash);
    private static readonly JsonSerializerOptions Options=new(){MaxDepth=LauncherDocumentLimits.MaximumJsonDepth,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    internal static byte[] Encode<T>(T value){string payload=JsonSerializer.Serialize(value,Options);return JsonSerializer.SerializeToUtf8Bytes(new Envelope(payload,LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(payload))),Options);}
    internal static T Decode<T>(byte[] bytes)
    {
        void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){if(e.EnumerateObject().GroupBy(p=>p.Name,StringComparer.OrdinalIgnoreCase).Any(g=>g.Count()!=1))throw new IOException("Ambiguous recovery evidence");foreach(var p in e.EnumerateObject())Unique(p.Value);}else if(e.ValueKind==JsonValueKind.Array)foreach(var c in e.EnumerateArray())Unique(c);}
        using(var doc=JsonDocument.Parse(bytes,new(){MaxDepth=LauncherDocumentLimits.MaximumJsonDepth}))Unique(doc.RootElement);
        var envelope=JsonSerializer.Deserialize<Envelope>(bytes,Options)??throw new IOException("Missing envelope");if(envelope.Hash!=LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(envelope.Payload)))throw new IOException("Recovery checksum");
        using(var doc=JsonDocument.Parse(envelope.Payload,new(){MaxDepth=LauncherDocumentLimits.MaximumJsonDepth}))Unique(doc.RootElement);
        return JsonSerializer.Deserialize<T>(envelope.Payload,Options)??throw new IOException("Missing payload");
    }
    internal static void Write(LauncherSafeDirectory directory,string name,byte[] bytes){if(!directory.Exists(name))directory.WriteNew(name,bytes);if(!directory.Read(name,64L*1024*1024).SequenceEqual(bytes))throw new IOException("Recovery publication differs");}
}
internal sealed record LauncherRecoveryFile(string Path,long Length,string Hash);
internal sealed record LauncherRecoverySnapshot(int FormatVersion,Guid Id,string Binding,DateTimeOffset CreatedUtc,bool CurrentPresent,string? CurrentKind,bool CurrentJson,string? CurrentHash,bool LegacyPresent,string? LegacyKind,bool LegacyJson,string? LegacyHash,LauncherRecoveryFile[] Files);
internal static class LauncherRecoverySafety
{
    internal const string Folder="RecoverySafety";
    internal static string Location(string root,Guid id)=>Path.Combine(root,Folder,id.ToString("N"));
    internal static string Signature(IEnumerable<LauncherRecoveryFile> files)=>LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(string.Join("\n",files.OrderBy(f=>f.Path,StringComparer.Ordinal).Select(f=>f.Path+"\n"+f.Length+"\n"+f.Hash))));
    internal static byte[] ReadFile(string root,string relative)
    {
        if(Path.IsPathFullyQualified(relative))throw new IOException("Absolute snapshot member");foreach(var part in relative.Split([Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar]))LauncherSafeDirectory.FileName(part);
        string path=Path.Combine(root,relative);using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(path)!,false);return directory.Read(Path.GetFileName(path),64L*1024*1024);
    }
    internal static LauncherRecoveryFile[] Inventory(string root,Func<string,bool>? include=null)
    {
        var files=new List<LauncherRecoveryFile>();long total=0;
        void Walk(string relative){using var directory=new LauncherSafeDirectory(Path.Combine(root,relative),false);foreach(var name in directory.Files()){if(include!=null&&!include(Path.Combine(relative,name)))continue;var data=directory.Read(name,64L*1024*1024);total=checked(total+data.LongLength);if(total>1024L*1024*1024||files.Count>=200000)throw new IOException("Recovery snapshot budget");files.Add(new(Path.Combine(relative,name),data.LongLength,LauncherBackupStore.Hash(data)));}foreach(var name in directory.Directories()){if(relative.Length==0&&name==Folder||include!=null&&!include(Path.Combine(relative,name)))continue;Walk(Path.Combine(relative,name));}}
        if(Directory.Exists(root))Walk("");else if(File.Exists(root))throw new IOException("Invalid profile root");return files.OrderBy(f=>f.Path,StringComparer.Ordinal).ToArray();
    }
    internal static Guid Capture(string root,string binding,LauncherStoredValue? current,LauncherStoredValue? legacy=null,Action<string>? checkpoint=null,Func<string,bool>? include=null)
    {
        var files=Inventory(root,include);Guid id=Guid.NewGuid();string location=Location(root,id);using var directory=new LauncherSafeDirectory(location,true);
        foreach(var file in files){var bytes=ReadFile(root,file.Path);if(LauncherBackupStore.Hash(bytes)!=file.Hash)throw new IOException("Snapshot source changed");string path=Path.Combine(location,"payload",file.Path);using var dest=new LauncherSafeDirectory(Path.GetDirectoryName(path)!,true);dest.WriteNew(Path.GetFileName(path),bytes);if(!dest.Read(Path.GetFileName(path),64L*1024*1024).SequenceEqual(bytes))throw new IOException("Snapshot copy differs");}
        if(current!=null)directory.WriteNew("current.raw",LauncherMigrationEncoding.Encode(current.Raw));if(legacy!=null)directory.WriteNew("legacy.raw",LauncherMigrationEncoding.Encode(legacy.Raw));
        if(Signature(Inventory(root,include))!=Signature(files))throw new IOException("Snapshot inventory changed");
        var manifest=new LauncherRecoverySnapshot(1,id,binding,DateTimeOffset.UtcNow,current!=null,current?.NativeKind,current?.IsJsonString??false,current?.Hash,legacy!=null,legacy?.NativeKind,legacy?.IsJsonString??false,legacy?.Hash,files);
        directory.WriteNew("snapshot.json",LauncherRecoveryCodec.Encode(manifest));Read(root,id,binding);checkpoint?.Invoke("RecoverySafetyVerified");return id;
    }
    internal static LauncherRecoverySnapshot Read(string root,Guid id,string binding)
    {
        using var directory=new LauncherSafeDirectory(Location(root,id),false);var manifest=LauncherRecoveryCodec.Decode<LauncherRecoverySnapshot>(directory.Read("snapshot.json",32L*1024*1024));if(manifest.FormatVersion!=1||manifest.Id!=id||id==Guid.Empty||manifest.Binding!=binding||manifest.Files==null||manifest.Files.Select(f=>f.Path).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=manifest.Files.Length)throw new IOException("Snapshot identity");
        if(Signature(Inventory(Path.Combine(directory.PathName,"payload")))!=Signature(manifest.Files))throw new IOException("Snapshot inventory differs");
        foreach(var file in manifest.Files){var bytes=ReadFile(Path.Combine(directory.PathName,"payload"),file.Path);if(bytes.LongLength!=file.Length||LauncherBackupStore.Hash(bytes)!=file.Hash)throw new IOException("Snapshot member differs");}
        if(manifest.CurrentPresent&&Stored(directory,manifest.CurrentKind!,manifest.CurrentJson,"current.raw").Hash!=manifest.CurrentHash||manifest.LegacyPresent&&Stored(directory,manifest.LegacyKind!,manifest.LegacyJson,"legacy.raw").Hash!=manifest.LegacyHash)throw new IOException("Snapshot raw value differs");return manifest;
    }
    internal static LauncherStoredValue Stored(LauncherSafeDirectory directory,string kind,bool json,string name)=>new(LauncherMigrationEncoding.Decode(directory.Read(name,LauncherDocumentLimits.MaximumJsonBytes*2L)),json,kind);
}
