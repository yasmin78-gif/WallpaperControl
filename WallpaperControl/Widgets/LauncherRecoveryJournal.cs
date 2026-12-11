using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace WallpaperControl;
internal sealed class LauncherRecoveryException(string key):IOException(key) {internal string MessageKey=>Message;}
// Append-only metadata, never raw targets/resources. No replay or automatic restore.
internal sealed partial class LauncherRecoveryJournal(string root,string binding,int maximumTransactions=LauncherRecoveryJournal.MaximumTransactions,bool allowNativeLineage=false,Action<string>? checkpoint=null)
{
    internal const int MaximumTransactions=4096;
    private int Budget {get;}=maximumTransactions is >=1 and <=MaximumTransactions?maximumTransactions:throw new ArgumentOutOfRangeException(nameof(maximumTransactions));
    private LauncherRecoveryBasis? Basis=>LauncherRecoveryBasis.Exists(root)?new(root,binding,checkpoint):null;
    private string DirectoryPath=>Basis?.ActiveDirectory??Path.Combine(root,LauncherRecoveryCheckpoint.Active(root,binding)?.DirectoryName??"Recovery");
    private static readonly JsonSerializerOptions Options=new() {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    internal sealed record Intent(int FormatVersion,Guid TransactionId,string Binding,long OldRevision,string OldHash,long NewRevision,string NewHash,Guid BackupId,string Operation);
    internal sealed record Completion(Guid TransactionId,string IntentHash,string Outcome,string ObservedHash);
    private sealed record Envelope(string Payload,string Hash);
    internal sealed record Evidence(Intent Intent,Completion? Completion);
    private static LauncherRecoveryException Error(string key="LauncherRecoveryCorrupt")=>new(key);
    private static byte[] Encode<T>(T value)
    {
        string payload=JsonSerializer.Serialize(value,Options);
        return JsonSerializer.SerializeToUtf8Bytes(new Envelope(payload,LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(payload))),Options);
    }
    private static T Decode<T>(byte[] bytes)
    {
        static void Unique(JsonElement e)
        {
            if(e.ValueKind==JsonValueKind.Object){if(e.EnumerateObject().GroupBy(p=>p.Name,StringComparer.OrdinalIgnoreCase).Any(g=>g.Count()!=1))throw Error();foreach(var p in e.EnumerateObject())Unique(p.Value);}
            if(e.ValueKind==JsonValueKind.Array)foreach(var child in e.EnumerateArray())Unique(child);
        }
        try
        {
            using(var doc=JsonDocument.Parse(bytes))Unique(doc.RootElement);
            var envelope=JsonSerializer.Deserialize<Envelope>(bytes,Options)??throw Error();
            if(envelope.Hash!=LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(envelope.Payload)))throw Error();
            using(var doc=JsonDocument.Parse(envelope.Payload))Unique(doc.RootElement);
            return JsonSerializer.Deserialize<T>(envelope.Payload,Options)??throw Error();
        }
        catch(JsonException){throw Error();}
        catch(ArgumentException){throw Error();}
    }
    private static bool Hash(string value)=>value?.Length==64&&value.All(Uri.IsHexDigit);
    private IReadOnlyList<Evidence> ReadSegment(string path,bool allowPending)
    {
        if(!System.IO.Directory.Exists(path))return [];
        using var directory=new LauncherSafeDirectory(path,false);if(directory.Directories().Length!=0)throw Error();
        var files=directory.Files();if(files.Count(f=>f!="segment.json")>Budget*2)throw Error("LauncherRecoveryStorage");
        var intents=new Dictionary<Guid,(Intent Value,string Hash)>();var completions=new Dictionary<Guid,Completion>();
        foreach(string file in files.Where(f=>f!="segment.json"))
        {
            string[] name=file.Split('.');if(name.Length!=3||name[2]!="json"||!Guid.TryParseExact(name[0],"N",out var id))throw Error();
            byte[] bytes=directory.Read(file,16*1024);
            if(name[1]=="intent")
            {
                var intent=Decode<Intent>(bytes);
                if(intent.FormatVersion!=1)throw Error("LauncherRecoveryUnsupported");
                if(intent.TransactionId!=id||id==Guid.Empty||intent.BackupId==Guid.Empty||intent.Binding!=binding||intent.OldRevision<0||intent.OldRevision==long.MaxValue||intent.NewRevision!=intent.OldRevision+1||!Hash(intent.OldHash)||!Hash(intent.NewHash)||intent.Operation is not ("Commit" or "Restore"))throw Error("LauncherRecoveryForeign");
                intents.Add(id,(intent,LauncherBackupStore.Hash(bytes)));
            }
            else if(name[1]=="complete") {var completion=Decode<Completion>(bytes);if(completion.TransactionId!=id)throw Error();completions.Add(id,completion);}
            else throw Error();
        }
        if(completions.Keys.Except(intents.Keys).Any())throw Error();
        var result=new List<Evidence>();
        foreach(var pair in intents)
        {
            var intent=pair.Value.Value;completions.TryGetValue(pair.Key,out var completion);
            if(completion==null)
            {
                if(!allowPending)throw Error("LauncherRecoveryUnresolved");
            }
            else
            {
                if(completion.IntentHash!=pair.Value.Hash||completion.Outcome is not ("OldConfirmed" or "NewConfirmed")||completion.ObservedHash!=(completion.Outcome=="OldConfirmed"?intent.OldHash:intent.NewHash))throw Error();

            }
            result.Add(new(intent,completion));
        }
        return result;
    }
    internal IReadOnlyList<Evidence> ReadEvidence()
    {
        if(Basis!=null)return ReadSegment(DirectoryPath,true);
        if(File.Exists(Path.Combine(DirectoryPath,"segment.json"))){ReadSeal(DirectoryPath);if(ReadSegment(DirectoryPath,true).Any(e=>e.Completion==null))throw Error();}
        var result=new List<Evidence>();foreach(var segment in ArchivedSegments())result.AddRange(ReadSegment(segment.Path,false));result.AddRange(ReadSegment(DirectoryPath,true));
        if(result.Select(e=>e.Intent.TransactionId).Distinct().Count()!=result.Count)throw Error();return result;
    }
    internal IReadOnlySet<string> ConfirmedTransitionDirectories()
    {
        if(Basis!=null)throw new IOException("Transition source is already converted");
        var names=ArchivedSegments().Select(s=>Path.GetFileName(s.Path)).Append(Path.GetFileName(DirectoryPath)).Concat(LauncherRecoveryCheckpoint.Active(root,binding)?.PriorDirectories??[]).ToHashSet(StringComparer.Ordinal);
        foreach(var name in names)
        {
            string path=Path.Combine(root,name);if(!Directory.Exists(path))continue;
            ReadSegment(path,false);if(File.Exists(Path.Combine(path,"segment.json")))ReadSeal(path);
        }
        return names;
    }
    internal IReadOnlyList<Evidence> ReadAllBoundEvidence()
    {if(Basis!=null)return ReadEvidence();if(!Directory.Exists(root))return [];using var directory=new LauncherSafeDirectory(root,false);return directory.Directories().Where(LauncherRecoveryCheckpoint.IsJournalDirectory).SelectMany(n=>ReadSegment(Path.Combine(root,n),true)).ToArray();}
    internal static IReadOnlyList<Evidence> FrozenEvidence(string root,LauncherRecoverySnapshot snapshot,string binding)
    {
        string payload=Path.Combine(LauncherRecoverySafety.Location(root,snapshot.Id),"payload");var intents=new Dictionary<Guid,(Intent Intent,string Hash)>();var completions=new Dictionary<Guid,Completion>();
        foreach(var file in snapshot.Files.Where(f=>LauncherRecoveryCheckpoint.IsJournalDirectory(f.Path.Split(Path.DirectorySeparatorChar)[0])))
        {
            if(file.Path.Split(Path.DirectorySeparatorChar).Length!=2)throw Error();if(Path.GetFileName(file.Path)=="segment.json")continue;var name=Path.GetFileName(file.Path).Split('.');if(name.Length!=3||name[2]!="json"||name[1] is not ("intent" or "complete")||!Guid.TryParseExact(name[0],"N",out var id))throw Error();var bytes=LauncherRecoverySafety.ReadFile(payload,file.Path);
            if(name[1]=="intent"){var intent=Decode<Intent>(bytes);if(intent.FormatVersion!=1||intent.Binding!=binding||intent.TransactionId!=id||id==Guid.Empty||intent.BackupId==Guid.Empty||intent.OldRevision<0||intent.OldRevision==long.MaxValue||intent.NewRevision!=intent.OldRevision+1||!Hash(intent.OldHash)||!Hash(intent.NewHash)||intent.Operation is not ("Commit" or "Restore"))throw Error();intents.Add(id,(intent,LauncherBackupStore.Hash(bytes)));}
            else if(name[1]=="complete")completions.Add(id,Decode<Completion>(bytes));
        }
        if(completions.Keys.Except(intents.Keys).Any())throw Error();var result=new List<Evidence>();foreach(var entry in intents){completions.TryGetValue(entry.Key,out var done);if(done!=null&&(done.TransactionId!=entry.Key||done.IntentHash!=entry.Value.Hash||done.Outcome is not ("NewConfirmed" or "OldConfirmed")||done.ObservedHash!=(done.Outcome=="NewConfirmed"?entry.Value.Intent.NewHash:entry.Value.Intent.OldHash)))throw Error();result.Add(new(entry.Value.Intent,done));}return result;
    }
    internal IReadOnlyList<Evidence> Inspect(LauncherRepositoryState state,bool allowPending=false)
    {
        if(Basis is {} basis)return basis.Inspect(state,allowPending,path=>ReadSegment(path,true));
        var head=LauncherRecoveryCheckpoint.Active(root,binding);var result=ReadEvidence();
        if(File.Exists(Path.Combine(DirectoryPath,"segment.json"))){var seal=ReadSeal(DirectoryPath);if(seal.Generation!=Generation||seal.StateHash!=state.Stored?.Hash||seal.Revision!=state.Version?.Revision)throw Error();}
        if(head!=null&&(state.Version==null||state.Version.Revision<head.Revision||state.Version.Revision==head.Revision&&state.Stored!.Hash!=head.TargetHash))throw Error("LauncherRecoveryForeign");
        foreach(var e in result){if(e.Completion is {} done){long revision=done.Outcome=="OldConfirmed"?e.Intent.OldRevision:e.Intent.NewRevision;if(state.Version==null||state.Version.Revision<revision||state.Version.Revision==revision&&state.Stored!.Hash!=done.ObservedHash)throw Error("LauncherRecoveryForeign");}else if(!allowPending||state.Stored?.Hash!=e.Intent.OldHash&&state.Stored?.Hash!=e.Intent.NewHash)throw Error("LauncherRecoveryUnresolved");}
        if(result.Count>0&&!result.Any(e=>e.Completion is {} done&&done.ObservedHash==state.Stored?.Hash&&(done.Outcome=="NewConfirmed"?e.Intent.NewRevision:e.Intent.OldRevision)==state.Version?.Revision||allowPending&&e.Completion==null&&(e.Intent.OldHash==state.Stored?.Hash||e.Intent.NewHash==state.Stored?.Hash)))throw Error("LauncherRecoveryForeign");
        return result;
    }
    internal void RequireWritable(LauncherRepositoryState state,ILauncherDocumentStore? store=null,LauncherResourceProof? leases=null)
    {
        if(Basis is {} basis)
        {
            string path="";
            var evidence=basis.Inspect(state,false,active=>{path=active;return ReadSegment(active,true);});
            long bytes=0;
            if(Directory.Exists(path))using(var directory=new LauncherSafeDirectory(path,false))foreach(var name in directory.Files())bytes=checked(bytes+directory.Length(name));
            if(evidence.Count>=Budget||bytes+32*1024>LauncherRecoveryBasis.JournalBytes)
                basis.Rotate(store??throw new IOException("Checkpoint requires exclusive store"),state,evidence,leases);
            return;
        }
        Inspect(state);if(ReadSegment(DirectoryPath,false).Count>=Budget||File.Exists(Path.Combine(DirectoryPath,"segment.json")))Archive(state);
    }
    internal Intent Begin(LauncherRepositoryState old,LauncherStoredValue next,Guid backupId,bool restore)
    {
        var newer=LauncherRepositoryState.Decode(next);
        if(old.Status!=LauncherLoadStatus.Valid||newer.Status!=LauncherLoadStatus.Valid||old.Version!.Revision+1!=newer.Version!.Revision||old.GetDocument()!.Migration==null&&!allowNativeLineage||JsonSerializer.Serialize(old.GetDocument()!.Migration)!=JsonSerializer.Serialize(newer.GetDocument()!.Migration))throw Error("LauncherRecoveryForeign");
        var intent=new Intent(1,Guid.NewGuid(),binding,old.Version.Revision,old.Stored!.Hash,newer.Version.Revision,next.Hash,backupId,restore?"Restore":"Commit");
        using var directory=new LauncherSafeDirectory(DirectoryPath,true);var bytes=Encode(intent);string name=intent.TransactionId.ToString("N")+".intent.json";directory.WriteNew(name,bytes);if(!directory.Read(name,16*1024).SequenceEqual(bytes))throw Error();return intent;
    }
    internal void Complete(Intent intent,bool changed,LauncherStoredValue observed)
    {
        if(observed.Hash!=(changed?intent.NewHash:intent.OldHash))throw Error();
        using var directory=new LauncherSafeDirectory(DirectoryPath,false);string stem=intent.TransactionId.ToString("N");var raw=directory.Read(stem+".intent.json",16*1024);
        if(Decode<Intent>(raw)!=intent)throw Error();
        var bytes=Encode(new Completion(intent.TransactionId,LauncherBackupStore.Hash(raw),changed?"NewConfirmed":"OldConfirmed",observed.Hash));string name=stem+".complete.json";
        if(!directory.Exists(name))directory.WriteNew(name,bytes);
        if(!directory.Read(name,16*1024).SequenceEqual(bytes))throw Error();
    }
    internal static bool ConfirmsUnchanged(IEnumerable<Evidence> evidence,Guid backup,LauncherStoredValue value,long revision)
        =>evidence.Any(e=>e.Intent.BackupId==backup&&e.Intent.OldRevision==revision&&e.Intent.OldHash==value.Hash&&e.Completion?.Outcome=="OldConfirmed");
}
