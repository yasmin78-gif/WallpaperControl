using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace WallpaperControl;
internal sealed class LauncherRecoveryException(string key):IOException(key) {internal string MessageKey=>Message;}
// Append-only metadata, never raw targets/resources. No replay or automatic restore.
internal sealed class LauncherRecoveryJournal(string root,string binding,int maximumTransactions=LauncherRecoveryJournal.MaximumTransactions,bool allowNativeLineage=false)
{
    internal const int MaximumTransactions=4096;
    private int Budget {get;}=maximumTransactions is >=1 and <=MaximumTransactions?maximumTransactions:throw new ArgumentOutOfRangeException(nameof(maximumTransactions));
    private string DirectoryPath=>Path.Combine(root,"Recovery");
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
    internal IReadOnlyList<Evidence> Inspect(LauncherRepositoryState state,bool allowPending=false)
    {
        if(!System.IO.Directory.Exists(DirectoryPath))return [];
        using var directory=new LauncherSafeDirectory(DirectoryPath,false);
        if(directory.Directories().Length!=0)throw Error();
        var files=directory.Files();if(files.Length>Budget*2)throw Error("LauncherRecoveryStorage");
        var intents=new Dictionary<Guid,(Intent Value,string Hash)>();var completions=new Dictionary<Guid,Completion>();
        foreach(string file in files)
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
                if(!allowPending||state.Stored?.Hash!=intent.OldHash&&state.Stored?.Hash!=intent.NewHash)throw Error("LauncherRecoveryUnresolved");
            }
            else
            {
                if(completion.IntentHash!=pair.Value.Hash||completion.Outcome is not ("OldConfirmed" or "NewConfirmed")||completion.ObservedHash!=(completion.Outcome=="OldConfirmed"?intent.OldHash:intent.NewHash))throw Error();
                long revision=completion.Outcome=="OldConfirmed"?intent.OldRevision:intent.NewRevision;
                if(state.Version==null||state.Version.Revision<revision||state.Version.Revision==revision&&state.Stored!.Hash!=completion.ObservedHash)throw Error("LauncherRecoveryForeign");
            }
            result.Add(new(intent,completion));
        }
        if(result.Count>0&&!result.Any(e=>e.Completion is { } done&&done.ObservedHash==state.Stored?.Hash&&(done.Outcome=="NewConfirmed"?e.Intent.NewRevision:e.Intent.OldRevision)==state.Version?.Revision||allowPending&&e.Completion==null&&(e.Intent.OldHash==state.Stored?.Hash||e.Intent.NewHash==state.Stored?.Hash)))throw Error("LauncherRecoveryForeign");
        return result;
    }
    internal void RequireWritable(LauncherRepositoryState state)
    {if(Inspect(state).Count>=Budget)throw Error("LauncherRecoveryStorage");}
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
