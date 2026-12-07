namespace WallpaperControl;
internal sealed record LauncherRecoveryAction(int FormatVersion,Guid Id,string Binding,string Kind,string PreviousHeadHash,string? ExpectedHash,string TargetHash,long Revision,Guid? BackupId,Guid? TransactionId,Dictionary<string,string> ResourceMap,string[] Quarantine);
internal sealed record LauncherRecoveryActionDone(string IntentHash,string TargetHash);
internal sealed record LauncherRecoveryHead(int FormatVersion,Guid Id,string Binding,string PreviousHash,string ActionHash,string TargetHash,long Revision);
internal sealed record LauncherRecoveryHeadInfo(LauncherRecoveryHead Value,string Hash,string[] PriorDirectories)
{
    internal string DirectoryName=>"Recovery-"+Value.Id.ToString("N");internal long Revision=>Value.Revision;internal string TargetHash=>Value.TargetHash;
}
internal static class LauncherRecoveryCheckpoint
{
    internal static LauncherRecoveryAction Action(string root,Guid id,string binding)
    {
        var snapshot=LauncherRecoverySafety.Read(root,id,binding);using var directory=new LauncherSafeDirectory(LauncherRecoverySafety.Location(root,id),false);var action=LauncherRecoveryCodec.Decode<LauncherRecoveryAction>(directory.Read("action.json",1024*1024));
        if(action.FormatVersion!=1||action.Id!=id||action.Binding!=binding||action.Kind is not ("Restore" or "CompleteOld" or "CompleteNew" or "NativeInitialize" or "MigrationInitialize")||action.ResourceMap==null||action.Quarantine==null)throw new IOException("Invalid recovery action");
        var target=new LauncherStoredValue(System.Text.Encoding.UTF8.GetString(directory.Read("target.json",LauncherDocumentLimits.MaximumJsonBytes)));var state=LauncherRepositoryState.Decode(target);if(state.Status!=LauncherLoadStatus.Valid||state.Version!.Revision!=action.Revision||target.Hash!=action.TargetHash||action.ExpectedHash!=snapshot.CurrentHash)throw new IOException("Frozen recovery target differs");
        if(action.Kind=="Restore")
        {
            var assets=new LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));var backup=new LauncherBackupStore(Path.Combine(directory.PathName,"payload","Backups"),assets).Read(action.BackupId??throw new IOException("Missing selected backup"));
            var document=LauncherRepositoryState.Decode(backup.Stored).GetDocument()??throw new IOException("Invalid source backup");if(backup.Manifest.FormatVersion!=1||backup.Manifest.Assets.Any(a=>a.State==LauncherBackupAssetState.Missing))throw new IOException("Incomplete recovery source");
            foreach(var pair in action.ResourceMap)if(!backup.Manifest.Assets.Any(a=>a.State==LauncherBackupAssetState.Owned&&a.OriginalPath==pair.Key&&assets.Owns(pair.Value,a.Kind)))throw new IOException("Invalid recovery resource map");
            var evidence=LauncherRecoveryJournal.FrozenEvidence(root,snapshot,binding);bool proven=evidence.Any(e=>e.Intent.BackupId==backup.Manifest.Id&&e.Intent.OldHash==backup.Stored.Hash&&e.Intent.OldRevision==backup.Manifest.Revision);
            if(!proven&&snapshot.CurrentHash==backup.Stored.Hash)foreach(var e in evidence.Where(e=>e.Completion?.ObservedHash==backup.Stored.Hash&&(e.Completion.Outcome=="NewConfirmed"?e.Intent.NewRevision:e.Intent.OldRevision)==backup.Manifest.Revision))
            {try{var witness=new LauncherBackupStore(Path.Combine(directory.PathName,"payload","Backups"),assets).Read(e.Intent.BackupId);if(witness.Stored.Hash==e.Intent.OldHash)proven=true;}catch(IOException){}}
            string nativePath=Path.Combine(directory.PathName,"payload",LauncherNativeProfile.OriginFile);
            if(!proven&&File.Exists(nativePath)){var bytes=LauncherRecoverySafety.ReadFile(Path.Combine(directory.PathName,"payload"),LauncherNativeProfile.OriginFile);var origin=LauncherRecoveryCodec.Decode<LauncherNativeProfile.Origin>(bytes);string nativeBinding=LauncherBackupStore.Hash(System.Text.Encoding.UTF8.GetBytes("WallpaperControl.NativeV2.v1\n"+origin.ProfileBinding+"\n"+origin.Id+"\n"+LauncherBackupStore.Hash(bytes)));proven=nativeBinding==binding&&new LauncherStoredValue(origin.InitialJson).Hash==backup.Stored.Hash;}
            if(!proven)foreach(var entry in snapshot.Files.Where(f=>Path.GetFileName(f.Path)=="manifest.json"&&f.Path.StartsWith("Backups"+Path.DirectorySeparatorChar,StringComparison.Ordinal)))
            {string name=entry.Path.Split(Path.DirectorySeparatorChar)[1];if(!Guid.TryParseExact(name,"N",out var originId))continue;var original=new LauncherBackupStore(Path.Combine(directory.PathName,"payload","Backups"),assets).Read(originId);if(original.Manifest.FormatVersion!=2||!original.Manifest.Protected||original.Stored.Hash!=snapshot.LegacyHash)continue;var plan=System.Text.Json.JsonSerializer.Deserialize<LauncherMigrationPlan>(original.MigrationPlanJson!);var initial=plan?.GetCandidate();if(initial?.Migration==null)continue;initial.Migration.Status="Completed";if(new LauncherStoredValue(LauncherDocumentJson.Write(initial)).Hash==backup.Stored.Hash)proven=true;}
            long maximum=evidence.Select(e=>e.Intent.NewRevision).Append(backup.Manifest.Revision!.Value).Max();if(snapshot.CurrentPresent){var before=LauncherRecoverySafety.Stored(directory,snapshot.CurrentKind!,snapshot.CurrentJson,"current.raw");maximum=Math.Max(maximum,LauncherRepositoryState.Decode(before).Version?.Revision??0);}if(!proven||action.Revision<=maximum)throw new IOException("Unproven recovery source or revision");
            LauncherRepository.RewriteResources(document,action.ResourceMap);document.Revision=action.Revision;if(LauncherDocumentJson.Write(document)!=target.Raw)throw new IOException("Backup/target relationship differs");
            foreach(var name in action.Quarantine)
            {
                LauncherSafeDirectory.FileName(name);if(!snapshot.Files.Any(f=>f.Path.StartsWith(Path.Combine("Backups",name)+Path.DirectorySeparatorChar,StringComparison.Ordinal)))throw new IOException("Uncaptured quarantine source");
                if(Guid.TryParseExact(name,"N",out var id0))
                {LauncherBackupPackage? package=null;try{package=new LauncherBackupStore(Path.Combine(directory.PathName,"payload","Backups"),assets).Read(id0);}catch(Exception ex) when(ex is IOException or System.Text.Json.JsonException){}if(package!=null&&(package.Manifest.Protected||package.Manifest.FormatVersion==1&&package.Manifest.ResourcesComplete&&package.Manifest.Revision!=null))throw new IOException("Valid or protected package cannot be quarantined");}
            }
        }
        else if(action.Kind is "CompleteOld" or "CompleteNew")
        {var pending=LauncherRecoveryJournal.FrozenEvidence(root,snapshot,binding).Single(e=>e.Intent.TransactionId==action.TransactionId&&e.Completion==null);if(action.TargetHash!=action.ExpectedHash||action.TargetHash!=(action.Kind=="CompleteOld"?pending.Intent.OldHash:pending.Intent.NewHash))throw new IOException("Wrong resumed outcome");}
        else if(action.Kind=="NativeInitialize")
        {var bytes=LauncherRecoverySafety.ReadFile(Path.Combine(directory.PathName,"payload"),LauncherNativeProfile.OriginFile);var origin=LauncherRecoveryCodec.Decode<LauncherNativeProfile.Origin>(bytes);if(origin.FormatVersion!=1||origin.Id==Guid.Empty||new LauncherStoredValue(origin.InitialJson).Hash!=target.Hash||binding!=LauncherBackupStore.Hash(System.Text.Encoding.UTF8.GetBytes("WallpaperControl.NativeV2.v1\n"+origin.ProfileBinding+"\n"+origin.Id+"\n"+LauncherBackupStore.Hash(bytes))))throw new IOException("Initialization origin differs");}
        else if(action.Kind=="MigrationInitialize")
        {
            bool matches=false;var assets=new LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
            foreach(var entry in snapshot.Files.Where(f=>Path.GetFileName(f.Path)=="manifest.json"&&f.Path.StartsWith("Backups"+Path.DirectorySeparatorChar,StringComparison.Ordinal)))
            {string name=entry.Path.Split(Path.DirectorySeparatorChar)[1];bool pending=name.StartsWith(".pending-",StringComparison.Ordinal);if(!Guid.TryParseExact(pending?name[9..]:name,"N",out var originId))continue;var catalog=new LauncherBackupStore(Path.Combine(directory.PathName,"payload","Backups"),assets);var original=pending?catalog.ReadPrepared(originId):catalog.Read(originId);if(original.Manifest.FormatVersion!=2||!original.Manifest.Protected||original.Stored.Hash!=snapshot.LegacyHash)continue;var plan=System.Text.Json.JsonSerializer.Deserialize<LauncherMigrationPlan>(original.MigrationPlanJson!);var initial=plan?.GetCandidate();if(plan?.CanInitialize!=true||initial?.Migration==null)continue;initial.Migration.Status="Completed";matches|=new LauncherStoredValue(LauncherDocumentJson.Write(initial)).Hash==target.Hash;}
            if(!matches)throw new IOException("Recorded migration target differs");
        }
        return action;
    }
    internal static LauncherStoredValue Target(string root,Guid id){using var directory=new LauncherSafeDirectory(LauncherRecoverySafety.Location(root,id),false);return new(System.Text.Encoding.UTF8.GetString(directory.Read("target.json",LauncherDocumentLimits.MaximumJsonBytes)));}
    internal static void RequireFinished(string root,string? binding=null)
    {
        if(LauncherRecoveryBasis.Exists(root)){if(binding!=null)new LauncherRecoveryBasis(root,binding).Current();string actionPath=Path.Combine(root,LauncherRecoveryBasis.Folder,"Action");if(Directory.Exists(actionPath)){using var actions=new LauncherSafeDirectory(actionPath,false);if(actions.Files().Length!=0||actions.Directories().Length!=0)throw new LauncherRecoveryException("LauncherRecoveryUnresolved");}return;}
        string path=Path.Combine(root,LauncherRecoverySafety.Folder);if(!Directory.Exists(path)){if(File.Exists(path))throw new LauncherRecoveryException("LauncherRecoveryStorage");return;}using var directory=new LauncherSafeDirectory(path,false);
        foreach(var name in directory.Directories())
        {
            if(!Guid.TryParseExact(name,"N",out var id))throw new IOException("Unknown safety directory");using var child=new LauncherSafeDirectory(Path.Combine(path,name),false);if(!child.Exists("action.json"))continue;
            var action=LauncherRecoveryCodec.Decode<LauncherRecoveryAction>(child.Read("action.json",1024*1024));if(binding!=null&&action.Binding!=binding)throw new LauncherRecoveryException("LauncherRecoveryForeign");Action(root,id,action.Binding);if(action.Id!=id||!child.Exists("action.complete.json"))throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
            var done=LauncherRecoveryCodec.Decode<LauncherRecoveryActionDone>(child.Read("action.complete.json",4096));if(done.IntentHash!=LauncherBackupStore.Hash(child.Read("action.json",1024*1024))||done.TargetHash!=action.TargetHash||action.Kind=="Restore"&&!File.Exists(Path.Combine(root,"recovery-head."+id.ToString("N")+".json")))throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
        }
    }
    internal static LauncherRecoveryHeadInfo? Active(string root,string binding)
    {
        if(!Directory.Exists(root))return null;using var directory=new LauncherSafeDirectory(root,false);var heads=new List<LauncherRecoveryHeadInfo>();
        foreach(var name in directory.Files().Where(n=>n.StartsWith("recovery-head.",StringComparison.Ordinal)))
        {
            var bytes=directory.Read(name,16*1024);var head=LauncherRecoveryCodec.Decode<LauncherRecoveryHead>(bytes);if(head.FormatVersion!=1||head.Binding!=binding||name!="recovery-head."+head.Id.ToString("N")+".json")throw new IOException("Foreign checkpoint");
            var action=Action(root,head.Id,binding);using var safety=new LauncherSafeDirectory(LauncherRecoverySafety.Location(root,head.Id),false);var done=LauncherRecoveryCodec.Decode<LauncherRecoveryActionDone>(safety.Read("action.complete.json",4096));
            if(action.Kind!="Restore"||head.ActionHash!=LauncherBackupStore.Hash(safety.Read("action.json",1024*1024))||done.IntentHash!=head.ActionHash||done.TargetHash!=head.TargetHash||head.TargetHash!=action.TargetHash||head.Revision!=action.Revision||head.PreviousHash!=action.PreviousHeadHash)throw new IOException("Unconfirmed checkpoint");
            var snapshot=LauncherRecoverySafety.Read(root,head.Id,binding);var prior=snapshot.Files.Select(f=>f.Path.Split(Path.DirectorySeparatorChar)[0]).Where(IsJournalDirectory).Distinct().ToArray();
            foreach(var previous in prior)
            {
                var expected=snapshot.Files.Where(f=>f.Path.Split(Path.DirectorySeparatorChar)[0]==previous).ToArray();var actual=LauncherRecoverySafety.Inventory(Path.Combine(root,previous)).Select(f=>f with{Path=Path.Combine(previous,f.Path)}).ToArray();
                if(LauncherRecoverySafety.Signature(expected)!=LauncherRecoverySafety.Signature(actual))throw new IOException("Historical evidence changed");
            }
            heads.Add(new(head,LauncherBackupStore.Hash(bytes),prior));
        }
        LauncherRecoveryHeadInfo? latest=null;string hash="";while(heads.Count>0){var next=heads.Where(h=>h.Value.PreviousHash==hash).ToArray();if(next.Length!=1||latest!=null&&next[0].Revision<=latest.Revision)throw new IOException("Checkpoint fork or rollback");latest=next[0];heads.Remove(latest);hash=latest.Hash;}
        if(latest!=null)foreach(var name in directory.Directories().Where(n=>n=="Recovery"||n.StartsWith("Recovery-",StringComparison.Ordinal)))if(name!=latest.DirectoryName&&!latest.PriorDirectories.Contains(name)){using var child=new LauncherSafeDirectory(Path.Combine(root,name),false);if(child.Files().Length!=0||child.Directories().Length!=0)throw new IOException("Unknown prior generation");}
        return latest;
    }
    internal static bool IsJournalDirectory(string name)=>name=="Recovery"||name.StartsWith("Recovery-",StringComparison.Ordinal)||name.StartsWith("RecoveryHistory-",StringComparison.Ordinal);
    internal static bool Confirms(string root,string binding,LauncherRepositoryState state){var head=Active(root,binding);return head!=null&&state.Stored?.Hash==head.TargetHash&&state.Version?.Revision==head.Revision;}
    internal static void Publish(string root,LauncherRecoveryAction action,Action<string>? checkpoint)
    {
        using var safety=new LauncherSafeDirectory(LauncherRecoverySafety.Location(root,action.Id),false);string hash=LauncherBackupStore.Hash(safety.Read("action.json",1024*1024));using var directory=new LauncherSafeDirectory(root,false);
        LauncherRecoveryCodec.Write(directory,"recovery-head."+action.Id.ToString("N")+".json",LauncherRecoveryCodec.Encode(new LauncherRecoveryHead(1,action.Id,action.Binding,action.PreviousHeadHash,hash,action.TargetHash,action.Revision)));checkpoint?.Invoke("RecoveryCheckpointPublished");Active(root,action.Binding);
    }
}
