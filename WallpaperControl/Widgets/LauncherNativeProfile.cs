using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WallpaperControl;

internal sealed record LauncherStartupIdentity(string Sid,string ProfileDirectory,string ResourceRoot,string RegistryPath)
{
    internal string StoreIdentity=>new LauncherRegistryDocumentStore(RegistryPath).Identity;
    internal string Binding=>LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
        Sid,Profile=Path.TrimEndingDirectorySeparator(Path.GetFullPath(ProfileDirectory)).ToUpperInvariant(),
        Root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(ResourceRoot)).ToUpperInvariant(),StoreIdentity})));
}

// Origin evidence for a genuinely new V2 profile, not a fabricated Legacy migration.
// Immutable intent + completion; an interrupted bootstrap blocks instead of resetting data.
internal sealed class LauncherNativeProfile
{
    internal const string OriginFile="native-profile.json",CompleteFile="native-profile.complete.json";
    internal sealed record Origin(int FormatVersion,Guid Id,string ProfileBinding,string InitialJson);
    private sealed record Completion(string OriginHash,string InitialHash);
    private sealed record Envelope(string Payload,string Hash);
    private static readonly JsonSerializerOptions Options=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    private readonly Origin origin;
    private readonly string originHash,initialHash;
    internal string RecoveryBinding {get;}
    private LauncherNativeProfile(Origin origin,string originHash)
    {
        this.origin=origin;this.originHash=originHash;initialHash=new LauncherStoredValue(origin.InitialJson).Hash;
        RecoveryBinding=LauncherBackupStore.Hash(Encoding.UTF8.GetBytes("WallpaperControl.NativeV2.v1\n"+origin.ProfileBinding+"\n"+origin.Id+"\n"+originHash));
    }
    private static byte[] Encode<T>(T value)
    {
        string payload=JsonSerializer.Serialize(value,Options);
        return JsonSerializer.SerializeToUtf8Bytes(new Envelope(payload,LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(payload))),Options);
    }
    private static T Decode<T>(byte[] bytes)
    {
        void Unique(JsonElement e)
        {
            if(e.ValueKind==JsonValueKind.Object){if(e.EnumerateObject().GroupBy(p=>p.Name,StringComparer.OrdinalIgnoreCase).Any(g=>g.Count()!=1))throw new LauncherRecoveryException("LauncherRecoveryCorrupt");foreach(var p in e.EnumerateObject())Unique(p.Value);}
            else if(e.ValueKind==JsonValueKind.Array)foreach(var c in e.EnumerateArray())Unique(c);
        }
        using(var json=JsonDocument.Parse(bytes))Unique(json.RootElement);
        var envelope=JsonSerializer.Deserialize<Envelope>(bytes,Options)??throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
        if(envelope.Hash!=LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(envelope.Payload)))throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
        using(var json=JsonDocument.Parse(envelope.Payload))Unique(json.RootElement);
        return JsonSerializer.Deserialize<T>(envelope.Payload,Options)??throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
    }
    internal static LauncherNativeProfile Begin(LauncherStartupIdentity identity,LauncherDocument initial)
    {
        var bytes=Encode(new Origin(1,Guid.NewGuid(),identity.Binding,LauncherDocumentJson.Write(initial)));
        using var root=new LauncherSafeDirectory(identity.ResourceRoot,true);
        root.WriteNew(OriginFile,bytes);
        if(!root.Read(OriginFile,64*1024).SequenceEqual(bytes))throw new IOException("Native origin verification failed");
        return new(Decode<Origin>(bytes),LauncherBackupStore.Hash(bytes));
    }
    internal void Complete(string root,LauncherRepositoryState state)
    {
        if(state.Stored?.Hash!=initialHash)throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
        var bytes=Encode(new Completion(originHash,initialHash));
        using var directory=new LauncherSafeDirectory(root,false);if(!directory.Exists(CompleteFile))directory.WriteNew(CompleteFile,bytes);
        if(!directory.Read(CompleteFile,64*1024).SequenceEqual(bytes))throw new IOException("Native completion verification failed");
    }
    internal string InitialJson=>origin.InitialJson;
    internal static LauncherNativeProfile Read(LauncherStartupIdentity identity,bool allowIncomplete=false)
    {
        using var root=new LauncherSafeDirectory(identity.ResourceRoot,false);
        if(!root.Exists(OriginFile)||!allowIncomplete&&!root.Exists(CompleteFile))throw new LauncherRecoveryException("LauncherRecoveryMissing");
        var bytes=root.Read(OriginFile,64*1024);var origin=Decode<Origin>(bytes);
        if(origin.FormatVersion!=1)throw new LauncherRecoveryException("LauncherRecoveryUnsupported");
        var initial=LauncherRepositoryState.Decode(new(origin.InitialJson));
        if(origin.Id==Guid.Empty||origin.ProfileBinding!=identity.Binding||initial.Status!=LauncherLoadStatus.Valid||initial.Version!.Revision!=0||initial.GetDocument()!.Migration!=null||initial.GetDocument()!.Widgets.Any(w=>w.Root.Items.Count!=0))throw new LauncherRecoveryException("LauncherRecoveryForeign");
        var profile=new LauncherNativeProfile(origin,LauncherBackupStore.Hash(bytes));
        if(root.Exists(CompleteFile)&&Decode<Completion>(root.Read(CompleteFile,64*1024))!=new Completion(profile.originHash,profile.initialHash))throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
        return profile;
    }
    internal void Verify(LauncherRepositoryState state,LauncherStoredValue? legacy,LauncherManagedAssets assets,string root,bool allowPending=false)
    {
        LauncherRecoveryCheckpoint.RequireFinished(root,RecoveryBinding);
        using(var directory=new LauncherSafeDirectory(root,false))
            if(LauncherBackupStore.Hash(directory.Read(OriginFile,64*1024))!=originHash||Decode<Completion>(directory.Read(CompleteFile,64*1024))!=new Completion(originHash,initialHash))throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
        if(legacy!=null||state.Status!=LauncherLoadStatus.Valid||state.GetDocument()!.Migration!=null)throw new LauncherRecoveryException("LauncherRecoveryForeign");
        if(state.Version!.Revision==0&&state.Stored!.Hash!=initialHash)throw new LauncherRecoveryException("LauncherRecoveryForeign");
        var evidence=new LauncherRecoveryJournal(root,RecoveryBinding,allowNativeLineage:true).Inspect(state,allowPending);
        if(LauncherRecoveryBasis.Exists(root))return;
        var packages=new List<LauncherBackupPackage>();string path=Path.Combine(root,"Backups");
        if(Directory.Exists(path))
        {
            using var directory=new LauncherSafeDirectory(path,false);
            if(directory.Files().Length!=0)throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
            var catalog=new LauncherBackupStore(path,assets);
            foreach(var child in directory.Directories())
            {
                if(!Guid.TryParseExact(child,"N",out var id))throw new LauncherRecoveryException("LauncherRecoveryCorrupt");
                var package=catalog.Read(id);
                if(package.Manifest.FormatVersion!=1||package.Manifest.Revision is not long revision||revision>state.Version.Revision)throw new LauncherRecoveryException("LauncherRecoveryForeign");
                if(!allowPending&&revision==state.Version.Revision&&(package.Stored!=state.Stored||!LauncherRecoveryJournal.ConfirmsUnchanged(evidence,id,state.Stored!,revision)))throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
                packages.Add(package);
            }
        }
        else if(File.Exists(path))throw new LauncherRecoveryException("LauncherRecoveryStorage");
        if(state.Version.Revision>0&&evidence.Count==0&&!LauncherRecoveryCheckpoint.Confirms(root,RecoveryBinding,state))throw new LauncherRecoveryException("LauncherRecoveryMissing");
        if(evidence.Count>0&&!evidence.Any(e=>packages.Any(p=>p.Manifest.Id==e.Intent.BackupId&&p.Stored.Hash==e.Intent.OldHash)&&(e.Completion?.ObservedHash==state.Stored!.Hash||allowPending&&e.Completion==null&&(e.Intent.OldHash==state.Stored!.Hash||e.Intent.NewHash==state.Stored!.Hash))))throw new LauncherRecoveryException("LauncherRecoveryMissing");
    }
}
