namespace WallpaperControl;
internal sealed partial class LauncherRecoveryJournal
{
    private sealed record Seal(int FormatVersion,Guid Id,string Binding,string Generation,string PreviousHash,long Revision,string StateHash,Guid SafetyId,LauncherRecoveryFile[] Files);
    private string Generation=>LauncherRecoveryCheckpoint.Active(root,binding)?.Hash??"";
    internal static bool Exists(string root)=>Directory.Exists(Path.Combine(root,"Recovery"))||Directory.Exists(root)&&Directory.GetDirectories(root).Any(p=>Path.GetFileName(p).StartsWith("RecoveryHistory-",StringComparison.Ordinal)||Path.GetFileName(p).StartsWith("Recovery-",StringComparison.Ordinal))||Directory.Exists(root)&&Directory.GetFiles(root,"recovery-head.*.json").Length!=0;
    private Seal ReadSeal(string path)
    {
        using var directory=new LauncherSafeDirectory(path,false);var seal=LauncherRecoveryCodec.Decode<Seal>(directory.Read("segment.json",4*1024*1024));if(seal.FormatVersion!=1||seal.Id==Guid.Empty||seal.Binding!=binding||seal.Files==null||seal.Files.Length>Budget*2||seal.Files.Select(f=>f.Path).Distinct().Count()!=seal.Files.Length||directory.Directories().Length!=0||!directory.Files().Order().SequenceEqual(seal.Files.Select(f=>f.Path).Append("segment.json").Order()))throw Error();
        foreach(var file in seal.Files){var bytes=directory.Read(file.Path,16*1024);if(bytes.LongLength!=file.Length||LauncherBackupStore.Hash(bytes)!=file.Hash)throw Error();}
        var snapshot=LauncherRecoverySafety.Read(root,seal.SafetyId,binding);if(!snapshot.CurrentPresent||snapshot.CurrentHash!=seal.StateHash)throw Error();using(var safety=new LauncherSafeDirectory(LauncherRecoverySafety.Location(root,seal.SafetyId),false))if(LauncherRepositoryState.Decode(LauncherRecoverySafety.Stored(safety,snapshot.CurrentKind!,snapshot.CurrentJson,"current.raw")).Version?.Revision!=seal.Revision)throw Error();return seal;
    }
    private List<(string Path,Seal Seal,string Hash)> ArchivedSegments()
    {
        var result=new List<(string Path,Seal Seal,string Hash)>();if(!Directory.Exists(root))return result;using var directory=new LauncherSafeDirectory(root,false);
        foreach(var name in directory.Directories().Where(n=>n.StartsWith("RecoveryHistory-",StringComparison.Ordinal))){string path=Path.Combine(root,name);var seal=ReadSeal(path);if(name!="RecoveryHistory-"+seal.Id.ToString("N"))throw Error();if(seal.Generation!=Generation&&LauncherRecoveryCheckpoint.Active(root,binding)?.PriorDirectories.Contains(name)!=true)throw Error();if(seal.Generation==Generation){using var child=new LauncherSafeDirectory(path,false);result.Add((path,seal,LauncherBackupStore.Hash(child.Read("segment.json",4*1024*1024))));}}
        var ordered=new List<(string Path,Seal Seal,string Hash)>();string previous="";while(result.Count>0){var next=result.Where(r=>r.Seal.PreviousHash==previous).ToArray();if(next.Length!=1)throw Error();ordered.Add(next[0]);result.Remove(next[0]);previous=next[0].Hash;}return ordered;
    }
    private void Archive(LauncherRepositoryState state)
    {
        var history=ArchivedSegments();string previous=history.LastOrDefault().Hash??"";string active=DirectoryPath;Seal seal;
        if(File.Exists(Path.Combine(active,"segment.json")))seal=ReadSeal(active);
        else
        {
            var assets=new LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
            foreach(var reference in LauncherDocumentResources.Collect(state.GetDocument()!))if(assets.Owns(reference.Path,reference.Kind)&&(!File.Exists(reference.Path)||assets.Capture(reference).Asset.State!=LauncherBackupAssetState.Owned))throw Error("LauncherRecoveryMissing");
            Guid safety=LauncherRecoverySafety.Capture(root,binding,state.Stored,checkpoint:checkpoint);LauncherRecoveryFile[] files;
            using(var directory=new LauncherSafeDirectory(active,false))files=directory.Files().Select(n=>{var b=directory.Read(n,16*1024);return new LauncherRecoveryFile(n,b.LongLength,LauncherBackupStore.Hash(b));}).ToArray();
            seal=new(1,Guid.NewGuid(),binding,Generation,previous,state.Version!.Revision,state.Stored!.Hash,safety,files);
            using(var directory=new LauncherSafeDirectory(active,false))directory.WriteNew("segment.json",LauncherRecoveryCodec.Encode(seal));ReadSeal(active);checkpoint?.Invoke("RecoverySegmentSealed");
        }
        if(seal.PreviousHash!=previous||seal.Generation!=Generation||seal.StateHash!=state.Stored!.Hash||seal.Revision!=state.Version!.Revision)throw Error();
        using(var directory=new LauncherSafeDirectory(root,false))directory.MoveDirectory(Path.GetFileName(active),"RecoveryHistory-"+seal.Id.ToString("N"));checkpoint?.Invoke("RecoverySegmentArchived");
        Inspect(state);
    }
    internal bool HoldsRecoveryResources=>Directory.Exists(Path.Combine(root,LauncherRecoverySafety.Folder));
}
