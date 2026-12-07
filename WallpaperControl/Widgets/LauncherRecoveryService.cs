using System.Security.Principal;
using System.Text;
using System.Text.Json;
namespace WallpaperControl;
internal sealed record LauncherRecoveryCounts(int Widgets,int Singles,int Folders,int Multis)
{
    internal static LauncherRecoveryCounts? Of(LauncherDocument? d){if(d==null)return null;int singles=0,folders=0,multis=0;void Walk(LauncherContainer c){foreach(var i in c.Items){if(i is SingleLauncherItem)singles++;else if(i is MultiLauncherItem)multis++;else if(i is FolderLauncherItem f){folders++;Walk(f.Content);}}}foreach(var w in d.Widgets)Walk(w.Root);return new(d.Widgets.Count,singles,folders,multis);}
}
internal sealed record LauncherRecoveryBackup(Guid Id,DateTimeOffset Created,long Revision,LauncherRecoveryCounts Counts,int Resources,bool External);
internal sealed record LauncherRecoveryDifference(int RemovedWidgets,int AddedWidgets,int RemovedItems,int AddedItems,int ChangedItems,int ChangedPresentation);
internal sealed record LauncherRecoveryDiagnosis(string Signature,string Status,bool Healthy,bool Readable,bool ResourcesComplete,LauncherRecoveryCounts? Counts,IReadOnlyList<LauncherRecoveryBackup> Backups,string? ContinueKind,Guid? PendingAction,int InvalidBackups,bool CanRestore,LauncherRecoveryCounts? FrozenCounts=null,bool ResumingRestore=false,string? BasisStatus=null,int? ActiveTransactions=null);
internal sealed partial class LauncherRecoveryService
{
    private readonly LauncherStartupIdentity identity;private readonly ILauncherDocumentStore store;private readonly ILauncherLegacySource legacy;private readonly Action owner;private readonly string language;private readonly Action<string>? checkpoint;
    private string Root=>identity.ResourceRoot;
    private LauncherManagedAssets Assets=>new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));
    internal LauncherRecoveryService(LauncherStartupIdentity identity,ILauncherDocumentStore store,ILauncherLegacySource legacy,Action owner,string language,Action<string>? checkpoint=null){this.identity=identity;this.store=store;this.legacy=legacy;this.owner=owner;this.language=language;this.checkpoint=checkpoint;if(store.Identity!=identity.StoreIdentity||legacy.Identity!=new LauncherRegistryLegacySource(identity.RegistryPath).Identity)throw new IOException("Profile/store mismatch");}
    internal static LauncherRecoveryService Production(SingleInstanceGuard instance,string language)
    {
#if MARKETING_EXPORT
        throw new InvalidOperationException("Marketing builds cannot access production recovery");
#else
        instance.RequireProductionOwnership();using var user=WindowsIdentity.GetCurrent();var identity=new LauncherStartupIdentity(user.User!.Value,Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WallpaperControl","Launcher"),WidgetSettings.RegistryPath);
        return new(identity,new LauncherRegistryDocumentStore(identity.RegistryPath),new LauncherRegistryLegacySource(identity.RegistryPath),()=>{if(!instance.HoldsProductionInstance)throw new IOException("Primary ownership lost");LauncherAggregateContext.RequireRecoveryOwner(identity.StoreIdentity);},language);
#endif
    }
    private string Signature(LauncherStoredValue? current,LauncherStoredValue? old)
    {
        if(LauncherRecoveryBasis.Exists(Root)){var origin=LauncherRecoveryOrigin.Read(identity,old,Assets);return new LauncherRecoveryBasis(Root,origin.Binding(Root)).RelevantSignature(current,old);}
        return LauncherBackupStore.Hash(Encoding.UTF8.GetBytes((current?.Hash??"missing")+"\n"+(old?.Hash??"missing")+"\n"+LauncherRecoverySafety.Signature(LauncherRecoverySafety.Inventory(Root))));
    }

    private static bool Resources(LauncherDocument d,LauncherManagedAssets assets,IEnumerable<LauncherBackupPackage>? witnesses=null)
    {
        foreach(var reference in LauncherDocumentResources.Collect(d))if(assets.Owns(reference.Path,reference.Kind))
        {if(!File.Exists(reference.Path))return false;using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(reference.Path)!,false);var bytes=directory.Read(Path.GetFileName(reference.Path),64L*1024*1024);if(witnesses!=null&&!witnesses.SelectMany(p=>p.Manifest.Assets).Any(a=>a.OriginalPath==reference.Path&&a.State==LauncherBackupAssetState.Owned&&a.Hash==LauncherBackupStore.Hash(bytes)))return false;}
        return true;
    }
    private (List<LauncherBackupPackage> Packages,List<string> Invalid) Catalog()
    {
        var packages=new List<LauncherBackupPackage>();var invalid=new List<string>();string path=Path.Combine(Root,"Backups");if(!Directory.Exists(path))return(packages,invalid);using var directory=new LauncherSafeDirectory(path,false);if(directory.Files().Length!=0)throw new IOException("Unknown catalog files");var catalog=new LauncherBackupStore(path,Assets);
        foreach(var name in directory.Directories()){if(!Guid.TryParseExact(name,"N",out var id)){invalid.Add(name);continue;}try{var package=catalog.Read(id);if(!package.Manifest.Protected&&package.Manifest.FormatVersion==1&&(!package.Manifest.ResourcesComplete||package.Manifest.Revision==null))invalid.Add(name);else packages.Add(package);}catch(Exception ex) when(ex is IOException or JsonException or UnauthorizedAccessException){invalid.Add(name);}}
        return(packages,invalid);
    }
    private Guid? Pending(string binding)
    {
        string path=Path.Combine(Root,LauncherRecoverySafety.Folder);if(!Directory.Exists(path))return null;using var directory=new LauncherSafeDirectory(path,false);var pending=new List<Guid>();
        foreach(var name in directory.Directories()){if(!Guid.TryParseExact(name,"N",out var id))throw new IOException("Unknown recovery safety entry");using var child=new LauncherSafeDirectory(Path.Combine(path,name),false);if(!child.Exists("action.json"))continue;var action=LauncherRecoveryCheckpoint.Action(Root,id,binding);if(!child.Exists("action.complete.json")||action.Kind=="Restore"&&!File.Exists(Path.Combine(Root,"recovery-head."+id.ToString("N")+".json")))pending.Add(id);}
        if(pending.Count>1)throw new IOException("Multiple pending recoveries");return pending.SingleOrDefault() is var value&&value!=Guid.Empty?value:null;
    }
    internal LauncherRecoveryDiagnosis Diagnose()
    {
        owner();try{return ExplainBasis(DiagnoseCore());}catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException or TimeoutException or System.Security.SecurityException){return ExplainBasis(new("unavailable",ex is LauncherRecoveryException recoveryError?recoveryError.MessageKey:"LauncherRecoveryStorage",false,false,false,null,[],null,null,0,false));}
    }
    private LauncherRecoveryDiagnosis ExplainBasis(LauncherRecoveryDiagnosis diagnosis)
    {
        try
        {
            if(!LauncherRecoveryBasis.Exists(Root))return diagnosis;
            using var directory=new LauncherSafeDirectory(Path.Combine(Root,LauncherRecoveryBasis.Folder),false);
            string key=directory.Exists("publish.json")?"RecoveryCheckpointPublishing":directory.Exists("release.json")&&diagnosis.Healthy?"RecoveryCheckpointReleasePending":diagnosis.Healthy?"RecoveryCheckpointConfirmed":"RecoveryCheckpointReview";
            return diagnosis with{BasisStatus=key};
        }
        catch(IOException){return diagnosis;}
        catch(UnauthorizedAccessException){return diagnosis;}
    }
    private LauncherRecoveryDiagnosis DiagnoseCore()
    {
        owner();using var gate=store.Acquire();using var legacyGate=legacy.Acquire();if(LauncherRecoveryBasis.Exists(Root))return DiagnoseBasis();var raw=store.Read();var old=legacy.Read();var state=LauncherRepositoryState.Decode(raw);string signature=Signature(raw,old);var counts=LauncherRecoveryCounts.Of(state.GetDocument());
        try
        {
            var origin=LauncherRecoveryOrigin.Read(identity,old,Assets);string binding=origin.Binding(Root);var journal=new LauncherRecoveryJournal(Root,binding,allowNativeLineage:origin.Session.Native!=null);var evidence=journal.ReadEvidence();ValidateRelations(evidence);var allEvidence=journal.ReadAllBoundEvidence();
            var catalog=Catalog();if(catalog.Packages.Any(p=>p.Manifest.Protected&&p.Manifest.Id!=origin.MigrationPackage?.Manifest.Id))throw new LauncherRecoveryException("LauncherRecoveryForeign");
            if(state.GetDocument() is {} doc&&!origin.Accepts(doc))throw new LauncherRecoveryException("LauncherRecoveryForeign");
            Guid? pending=Pending(binding);if(pending!=null){var action=LauncherRecoveryCheckpoint.Action(Root,pending.Value,binding);if(raw?.Hash!=action.ExpectedHash&&raw?.Hash!=action.TargetHash)throw new LauncherRecoveryException("LauncherRecoveryForeign");var frozen=LauncherRepositoryState.Decode(LauncherRecoveryCheckpoint.Target(Root,pending.Value));LauncherRecoveryBackup[] retained=[];if(action.Kind=="Restore"){var package=new LauncherBackupStore(Path.Combine(LauncherRecoverySafety.Location(Root,pending.Value),"payload","Backups"),Assets).Read(action.BackupId!.Value);retained=[new(package.Manifest.Id,package.Manifest.CreatedUtc,package.Manifest.Revision!.Value,LauncherRecoveryCounts.Of(LauncherRepositoryState.Decode(package.Stored).GetDocument())!,package.Manifest.Assets.Count(a=>a.State==LauncherBackupAssetState.Owned),package.Manifest.Assets.Any(a=>a.State==LauncherBackupAssetState.External))];}return new(signature,"LauncherRecoveryUnresolved",false,counts!=null,false,counts,retained,"ResumeAction",pending,catalog.Invalid.Count,false,LauncherRecoveryCounts.Of(frozen.GetDocument()),action.Kind=="Restore");}
            bool healthy=false;string status="LauncherRecoveryUnresolved";try{LauncherRegularStartup.InspectExisting(identity,state,old,Assets,language);healthy=true;status="RecoveryHealthy";}catch(Exception ex){if(ex is LauncherRecoveryException r)status=r.MessageKey;}
            var initial=new LauncherStoredValue(LauncherDocumentJson.Write(origin.Initial));bool initialCurrent=raw?.Hash==initial.Hash;
            bool currentProven=state.Version!=null&&(raw!.Hash==initial.Hash||LauncherRecoveryCheckpoint.Confirms(Root,binding,state)||evidence.Any(e=>e.Completion?.ObservedHash==raw.Hash&&(e.Completion.Outcome=="NewConfirmed"?e.Intent.NewRevision:e.Intent.OldRevision)==state.Version.Revision&&catalog.Packages.Any(p=>p.Manifest.Id==e.Intent.BackupId&&p.Stored.Hash==e.Intent.OldHash)));
            bool Proven(LauncherBackupPackage p)=>p.Manifest.FormatVersion==1&&p.Manifest.ResourcesComplete&&p.Manifest.Revision!=null&&origin.Accepts(LauncherRepositoryState.Decode(p.Stored).GetDocument()!)&&!p.Manifest.Assets.Any(a=>a.State==LauncherBackupAssetState.Missing)&&(p.Stored.Hash==initial.Hash||currentProven&&p.Stored==raw||allEvidence.Any(e=>e.Intent.BackupId==p.Manifest.Id&&e.Intent.OldHash==p.Stored.Hash&&e.Intent.OldRevision==p.Manifest.Revision)||LauncherRecoveryCheckpoint.Confirms(Root,binding,LauncherRepositoryState.Decode(p.Stored)));
            var backups=catalog.Packages.Where(Proven).Select(p=>new LauncherRecoveryBackup(p.Manifest.Id,p.Manifest.CreatedUtc,p.Manifest.Revision!.Value,LauncherRecoveryCounts.Of(LauncherRepositoryState.Decode(p.Stored).GetDocument())!,p.Manifest.Assets.Count(a=>a.State==LauncherBackupAssetState.Owned),p.Manifest.Assets.Any(a=>a.State==LauncherBackupAssetState.External))).OrderByDescending(b=>b.Created).ToArray();
            bool resources=state.GetDocument() is {} document&&Resources(document,Assets);string? continuation=null;var open=evidence.Where(e=>e.Completion==null).ToArray();
            if(open.Length==1&&state.Version!=null&&resources&&Resources(state.GetDocument()!,Assets,catalog.Packages)&&catalog.Packages.Any(p=>p.Manifest.Id==open[0].Intent.BackupId&&p.Stored.Hash==open[0].Intent.OldHash))
            {try{journal.Inspect(state,true);if(raw!.Hash==open[0].Intent.OldHash)continuation="CompleteOld";else if(raw.Hash==open[0].Intent.NewHash)continuation="CompleteNew";}catch(IOException){}}
            bool virgin=evidence.Count==0&&catalog.Packages.All(p=>p.Manifest.FormatVersion==2)&&catalog.Invalid.All(n=>origin.PendingArchive&&n==".pending-"+origin.MigrationPackage!.Manifest.Id.ToString("N"));
            if(virgin&&(state.Status==LauncherLoadStatus.Missing||initialCurrent)&&origin.Session.Native!=null&&!File.Exists(Path.Combine(Root,LauncherNativeProfile.CompleteFile)))continuation="NativeInitialize";
            if(!healthy&&virgin&&(state.Status==LauncherLoadStatus.Missing||initialCurrent)&&origin.MigrationPackage!=null&&Resources(origin.Initial,Assets,[origin.MigrationPackage]))continuation="MigrationInitialize";
            bool canRestore=state.Status!=LauncherLoadStatus.Unsupported&&backups.Length>0&&(origin.Session.Native==null||File.Exists(Path.Combine(Root,LauncherNativeProfile.CompleteFile)));
            return new(signature,status,healthy,counts!=null,resources,counts,backups,continuation,null,catalog.Invalid.Count+catalog.Packages.Count(p=>p.Manifest.FormatVersion==1&&!Proven(p)),canRestore,continuation is "NativeInitialize" or "MigrationInitialize"?LauncherRecoveryCounts.Of(origin.Initial):null);
        }
        catch(Exception ex) when(ex is IOException or JsonException or ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {return new(signature,ex is LauncherRecoveryException r?r.MessageKey:"LauncherRecoveryCorrupt",false,counts!=null,false,counts,[],null,null,0,false);}
    }
    private static void ValidateRelations(IReadOnlyList<LauncherRecoveryJournal.Evidence> evidence)
    {
        var confirmed=new Dictionary<long,string>();void Add(long revision,string hash){if(confirmed.TryGetValue(revision,out var other)&&other!=hash)throw new IOException("Conflicting journal branches");confirmed[revision]=hash;}
        foreach(var e in evidence){Add(e.Intent.OldRevision,e.Intent.OldHash);if(e.Completion?.Outcome=="NewConfirmed")Add(e.Intent.NewRevision,e.Intent.NewHash);}
        if(evidence.Count(e=>e.Completion==null)>1)throw new IOException("Ambiguous pending operations");
    }
    internal LauncherCommitResult Execute(LauncherRecoveryDiagnosis ticket,Guid? backupId=null)
    {
        owner();using var gate=store.Acquire();using var sourceGate=legacy.Acquire();if(LauncherRecoveryBasis.Exists(Root))return ExecuteBasis(ticket,backupId);var fresh=Diagnose();if(fresh.Signature!=ticket.Signature)return new(LauncherCommitStatus.Conflict);
        var raw=store.Read();var old=legacy.Read();var origin=LauncherRecoveryOrigin.Read(identity,old,Assets);string binding=origin.Binding(Root);LauncherRecoveryAction action;
        if(fresh.PendingAction is {} pending)action=LauncherRecoveryCheckpoint.Action(Root,pending,binding);
        else
        {
            string kind=backupId!=null?"Restore":fresh.ContinueKind??throw new IOException("No safe continuation");if(kind=="Restore"&&(!fresh.CanRestore||!fresh.Backups.Any(b=>b.Id==backupId)))throw new IOException("Backup is not eligible");
            Guid safety=LauncherRecoverySafety.Capture(Root,binding,raw,old,checkpoint);var currentHead=LauncherRecoveryCheckpoint.Active(Root,binding);var map=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);LauncherStoredValue target;Guid? transaction=null;var catalog=Catalog();string[] quarantine=[];
            if(kind=="Restore")
            {
                var package=new LauncherBackupStore(Path.Combine(LauncherRecoverySafety.Location(Root,safety),"payload","Backups"),Assets).Read(backupId!.Value);var candidate=LauncherRepositoryState.Decode(package.Stored).GetDocument()!;var journal=new LauncherRecoveryJournal(Root,binding,allowNativeLineage:origin.Session.Native!=null);var evidence=journal.ReadEvidence();
                long maximum=Math.Max(currentHead?.Revision??0,Math.Max(LauncherRepositoryState.Decode(raw).Version?.Revision??0,catalog.Packages.Where(p=>p.Manifest.Revision!=null).Select(p=>p.Manifest.Revision!.Value).DefaultIfEmpty().Max()));maximum=Math.Max(maximum,evidence.Select(e=>e.Intent.NewRevision).DefaultIfEmpty().Max());if(maximum>=long.MaxValue-1)throw new IOException("Revision budget");candidate.Revision=maximum+1;
                foreach(var asset in package.Manifest.Assets.Where(a=>a.State==LauncherBackupAssetState.Owned))
                {if(map.ContainsKey(asset.OriginalPath))continue;bool same=false;if(File.Exists(asset.OriginalPath)){using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(asset.OriginalPath)!,false);same=LauncherBackupStore.Hash(directory.Read(Path.GetFileName(asset.OriginalPath),64L*1024*1024))==asset.Hash;}if(!same)map[asset.OriginalPath]=Assets.Import(asset,package.Files[asset.StoredName!]);}
                LauncherRepository.RewriteResources(candidate,map);target=new(LauncherDocumentJson.Write(candidate));quarantine=catalog.Invalid.ToArray();
            }
            else if(kind is "NativeInitialize" or "MigrationInitialize")target=new(LauncherDocumentJson.Write(origin.Initial));
            else{target=raw??throw new IOException("Missing current value");transaction=new LauncherRecoveryJournal(Root,binding,allowNativeLineage:origin.Session.Native!=null).ReadEvidence().Single(e=>e.Completion==null).Intent.TransactionId;}
            action=new(1,safety,binding,kind,currentHead?.Hash??"",raw?.Hash,target.Hash,LauncherRepositoryState.Decode(target).Version!.Revision,backupId,transaction,map,quarantine);
            using var directory0=new LauncherSafeDirectory(LauncherRecoverySafety.Location(Root,safety),false);directory0.WriteNew("target.json",Encoding.UTF8.GetBytes(target.Raw));directory0.WriteNew("action.json",LauncherRecoveryCodec.Encode(action));checkpoint?.Invoke("RecoveryActionPrepared");LauncherRecoveryCheckpoint.Action(Root,safety,binding);
        }
        var frozen=LauncherRecoveryCheckpoint.Target(Root,action.Id);var snapshot=LauncherRecoverySafety.Read(Root,action.Id,binding);LauncherStoredValue? expected;
        using(var directory=new LauncherSafeDirectory(LauncherRecoverySafety.Location(Root,action.Id),false))expected=snapshot.CurrentPresent?LauncherRecoverySafety.Stored(directory,snapshot.CurrentKind!,snapshot.CurrentJson,"current.raw"):null;
        void Verify()
        {
            owner();if(legacy.Read()?.Hash!=snapshot.LegacyHash)throw new IOException("Legacy source changed");var checkedOrigin=LauncherRecoveryOrigin.Read(identity,legacy.Read(),Assets);if(checkedOrigin.Binding(Root)!=binding||!checkedOrigin.Accepts(LauncherRepositoryState.Decode(frozen).GetDocument()!))throw new IOException("Origin changed");LauncherRecoveryCheckpoint.Action(Root,action.Id,binding);if(action.Kind is "NativeInitialize" or "MigrationInitialize"&&new LauncherStoredValue(LauncherDocumentJson.Write(checkedOrigin.Initial)).Hash!=action.TargetHash)throw new IOException("Initialization differs from recorded origin");if(!Resources(LauncherRepositoryState.Decode(frozen).GetDocument()!,Assets))throw new IOException("Recovery resources missing");
            if(action.Kind=="Restore")
            {
                var package=new LauncherBackupStore(Path.Combine(LauncherRecoverySafety.Location(Root,action.Id),"payload","Backups"),Assets).Read(action.BackupId!.Value);
                foreach(var asset in package.Manifest.Assets.Where(a=>a.State==LauncherBackupAssetState.Owned)){string path=action.ResourceMap.GetValueOrDefault(asset.OriginalPath,asset.OriginalPath);using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(path)!,false);if(LauncherBackupStore.Hash(directory.Read(Path.GetFileName(path),64L*1024*1024))!=asset.Hash)throw new IOException("Target resource differs");}
            }
            var beforeJournal=snapshot.Files.Where(f=>LauncherRecoveryCheckpoint.IsJournalDirectory(f.Path.Split(Path.DirectorySeparatorChar)[0])).ToArray();var nowJournal=LauncherRecoverySafety.Inventory(Root).Where(f=>LauncherRecoveryCheckpoint.IsJournalDirectory(f.Path.Split(Path.DirectorySeparatorChar)[0])).ToArray();
            if(action.Kind is "CompleteOld" or "CompleteNew")nowJournal=nowJournal.Where(f=>Path.GetFileName(f.Path)!=action.TransactionId!.Value.ToString("N")+".complete.json").ToArray();
            if(LauncherRecoverySafety.Signature(beforeJournal)!=LauncherRecoverySafety.Signature(nowJournal))throw new IOException("Journal changed since recovery preparation");
        }
        if(action.Kind=="MigrationInitialize"&&origin.PendingArchive)new LauncherBackupStore(Path.Combine(Root,"Backups"),Assets).PublishPrepared(origin.MigrationPackage!);
        foreach(var name in action.Quarantine)
        {LauncherSafeDirectory.FileName(name);string from=Path.Combine(Root,"Backups",name),to=Path.Combine(LauncherRecoverySafety.Location(Root,action.Id),"quarantine",name);var expectedFiles=snapshot.Files.Where(f=>f.Path.StartsWith(Path.Combine("Backups",name)+Path.DirectorySeparatorChar,StringComparison.Ordinal)).Select(f=>f with{Path=Path.GetRelativePath(Path.Combine("Backups",name),f.Path)}).ToArray();
        string existing=Directory.Exists(from)?from:to;if(!Directory.Exists(existing)||LauncherRecoverySafety.Signature(LauncherRecoverySafety.Inventory(existing))!=LauncherRecoverySafety.Signature(expectedFiles))throw new IOException("Quarantined package differs");if(Directory.Exists(from)){using var parents=new LauncherSafeDirectory(Path.GetDirectoryName(from)!,false);using var destination=new LauncherSafeDirectory(Path.GetDirectoryName(to)!,true);Directory.Move(from,to);}}
        using var repo=new LauncherRepository(store,new LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets,checkpoint:checkpoint);
        var result=repo.RecoverExact(expected,frozen,Verify,observed=>
        {
            if(action.Kind is "CompleteOld" or "CompleteNew"){var journal=new LauncherRecoveryJournal(Root,binding,allowNativeLineage:origin.Session.Native!=null);var intent=journal.ReadEvidence().Single(e=>e.Intent.TransactionId==action.TransactionId).Intent;journal.Complete(intent,action.Kind=="CompleteNew",observed);checkpoint?.Invoke("RecoveryIntentCompleted");}
            if(action.Kind=="NativeInitialize")origin.Session.Native!.Complete(Root,LauncherRepositoryState.Decode(observed));
            using(var directory=new LauncherSafeDirectory(LauncherRecoverySafety.Location(Root,action.Id),false)){LauncherRecoveryCodec.Write(directory,"action.complete.json",LauncherRecoveryCodec.Encode(new LauncherRecoveryActionDone(LauncherBackupStore.Hash(directory.Read("action.json",1024*1024)),observed.Hash)));}checkpoint?.Invoke("RecoveryActionCompleted");
            if(action.Kind=="Restore")LauncherRecoveryCheckpoint.Publish(Root,action,checkpoint);
            LauncherRegularStartup.InspectExisting(identity,LauncherRepositoryState.Decode(observed),legacy.Read(),Assets,language);
        });return result;
    }
    internal object Export(LauncherRecoveryDiagnosis diagnosis)=>new{FormatVersion=1,Status=diagnosis.Status,diagnosis.Healthy,diagnosis.Readable,diagnosis.ResourcesComplete,diagnosis.Counts,VerifiedBackups=diagnosis.Backups.Count,diagnosis.InvalidBackups,CanContinue=diagnosis.ContinueKind!=null,diagnosis.CanRestore};
    internal LauncherRecoveryDifference? Compare(LauncherRecoveryDiagnosis diagnosis,Guid backup)
    {
        owner();using var gate=store.Acquire();var raw=store.Read();if(!diagnosis.Backups.Any(b=>b.Id==backup)||Signature(raw,legacy.Read())!=diagnosis.Signature)return null;var current=LauncherRepositoryState.Decode(raw).GetDocument();if(current==null)return null;var selected=LauncherRepositoryState.Decode(new LauncherBackupStore(Path.Combine(Root,"Backups"),Assets).Read(backup).Stored).GetDocument()!;
        Dictionary<Guid,string> Items(LauncherDocument document){var items=new Dictionary<Guid,string>();void Walk(Guid ownerId,Guid parent,LauncherContainer container){for(int i=0;i<container.Items.Count;i++){var item=container.Items[i];items.Add(item.Id,ownerId+"/"+parent+"/"+i+"/"+LauncherOperations.Fingerprint(item));if(item is FolderLauncherItem f)Walk(ownerId,item.Id,f.Content);}}foreach(var w in document.Widgets)Walk(w.Id,w.Id,w.Root);return items;}
        var oldItems=Items(current);var newItems=Items(selected);int presentations=current.Widgets.Count(w=>selected.Widgets.FirstOrDefault(b=>b.Id==w.Id) is {} other&&LauncherDocumentJson.Fingerprint(new{w.Name,w.Enabled,w.Locked,w.Presentation,w.Geometry,w.Conversion,w.AdditionalData})!=LauncherDocumentJson.Fingerprint(new{Name=other.Name,Enabled=other.Enabled,Locked=other.Locked,Presentation=other.Presentation,Geometry=other.Geometry,Conversion=other.Conversion,AdditionalData=other.AdditionalData}));
        return new(current.Widgets.Count(w=>selected.Widgets.All(b=>b.Id!=w.Id)),selected.Widgets.Count(w=>current.Widgets.All(b=>b.Id!=w.Id)),oldItems.Keys.Except(newItems.Keys).Count(),newItems.Keys.Except(oldItems.Keys).Count(),oldItems.Count(p=>newItems.TryGetValue(p.Key,out var value)&&value!=p.Value),presentations);
    }
}
internal sealed partial class LauncherAggregateContext
{
    internal static void RequireRecoveryOwner(string identity){lock(ownersLock)if(owners.Contains(identity))throw new IOException("Normal aggregate must be stopped before recovery");}
}
