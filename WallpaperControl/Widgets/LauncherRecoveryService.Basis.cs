using System.Text;
namespace WallpaperControl;
internal sealed partial class LauncherRecoveryService
{
    private sealed record BasisAction(int FormatVersion,Guid Id,string Binding,LauncherStoredValue? Expected,LauncherStoredValue Target,Guid? Transaction,bool NewOutcome,Guid? Backup,LauncherRecoveryBasis.Head Head,string OriginHash,Guid Safety);
    private string BasisActionPath=>Path.Combine(Root,LauncherRecoveryBasis.Folder,"Action");
    private BasisAction? ReadBasisAction(string binding)
    {
        if(!Directory.Exists(BasisActionPath))return null;
        using var directory=new LauncherSafeDirectory(BasisActionPath,false);if(directory.Files().Length==0&&directory.Directories().Length==0)return null;var action=LauncherRecoveryCodec.Decode<BasisAction>(directory.Read(directory.Exists("action.json")?"action.json":"done.json",LauncherDocumentLimits.MaximumJsonBytes*4L));
        if(action.FormatVersion!=2||action.Binding!=binding||action.Id==Guid.Empty||action.OriginHash!=LauncherRecoveryBasis.OriginHash(Root)||LauncherRepositoryState.Decode(action.Target).Status!=LauncherLoadStatus.Valid)throw new IOException("Invalid frozen basis action");
        LauncherRecoverySafety.Read(Root,action.Safety,binding);
        if(!directory.Exists("done.json")&&!directory.Read("current.raw",LauncherDocumentLimits.MaximumJsonBytes*2L).SequenceEqual(LauncherMigrationEncoding.Encode(action.Expected?.Raw??"")))throw new IOException("Recovery raw evidence differs");
        return action;
    }
    private LauncherRecoveryDiagnosis DiagnoseBasis()
    {
        var raw=store.Read();var old=legacy.Read();var state=LauncherRepositoryState.Decode(raw);var origin=LauncherRecoveryOrigin.Read(identity,old,Assets);string binding=origin.Binding(Root);var engine=new LauncherRecoveryBasis(Root,binding);var head=engine.Current();
        var journal=new LauncherRecoveryJournal(Root,binding,allowNativeLineage:origin.Session.Native!=null);var evidence=journal.ReadEvidence();var action=ReadBasisAction(binding);string signature=Signature(raw,old);
        if(action!=null){if(raw!=action.Expected&&raw!=action.Target)throw new IOException("Unknown frozen action outcome");return new(signature,"LauncherRecoveryUnresolved",false,state.Status==LauncherLoadStatus.Valid,false,LauncherRecoveryCounts.Of(state.GetDocument()),[],"ResumeAction",action.Id,0,false,LauncherRecoveryCounts.Of(LauncherRepositoryState.Decode(action.Target).GetDocument()),action.Backup!=null,ActiveTransactions:evidence.Count);}
        if(state.Status==LauncherLoadStatus.Valid)engine.Validate(state,evidence,true,verifyResources:false);
        var packages=engine.Catalog(evidence,state.Status==LauncherLoadStatus.Valid,raw);
        var backups=packages.Select(p=>new LauncherRecoveryBackup(p.Manifest.Id,p.Manifest.CreatedUtc,p.Manifest.Revision!.Value,LauncherRecoveryCounts.Of(LauncherRepositoryState.Decode(p.Stored).GetDocument())!,p.Manifest.Assets.Count(a=>a.State==LauncherBackupAssetState.Owned),p.Manifest.Assets.Any(a=>a.State==LauncherBackupAssetState.External))).OrderByDescending(b=>b.Created).ToArray();
        bool healthy=false;try{LauncherRegularStartup.InspectExisting(identity,state,old,Assets,language);healthy=true;}catch(IOException){}
        string? continuation=null;var open=evidence.Where(e=>e.Completion==null).ToArray();if(open.Length==1&&state.Status==LauncherLoadStatus.Valid&&Resources(state.GetDocument()!,Assets)){try{journal.Inspect(state,true);continuation=raw!.Hash==open[0].Intent.OldHash?"CompleteOld":"CompleteNew";}catch(IOException){}}
        return new(signature,healthy?"RecoveryHealthy":"LauncherRecoveryUnresolved",healthy,state.Status==LauncherLoadStatus.Valid,state.GetDocument() is {} document&&Resources(document,Assets),LauncherRecoveryCounts.Of(state.GetDocument()),backups,continuation,null,0,state.Status!=LauncherLoadStatus.Unsupported&&backups.Length>0,ActiveTransactions:evidence.Count);
    }
    private LauncherCommitResult ExecuteBasis(LauncherRecoveryDiagnosis ticket,Guid? backupId)
    {
        var fresh=DiagnoseBasis();if(fresh.Signature!=ticket.Signature)return new(LauncherCommitStatus.Conflict);
        var origin=LauncherRecoveryOrigin.Read(identity,legacy.Read(),Assets);string binding=origin.Binding(Root);var engine=new LauncherRecoveryBasis(Root,binding,checkpoint);var journal=new LauncherRecoveryJournal(Root,binding,allowNativeLineage:origin.Session.Native!=null);var action=ReadBasisAction(binding);
        if(action==null)
        {
            var raw=store.Read();LauncherStoredValue target;Guid? transaction=null;bool newOutcome=false;
            if(backupId is {} id)
            {
                if(!fresh.CanRestore||!fresh.Backups.Any(b=>b.Id==id))throw new IOException("Unattested recovery backup");var package=engine.Catalog(journal.ReadEvidence(),true,raw).Single(p=>p.Manifest.Id==id);var document=LauncherRepositoryState.Decode(package.Stored).GetDocument()!;var head=engine.Current();var basis=engine.Read(head.Id,head.Hash);
                long maximum=journal.ReadEvidence().Select(e=>e.Intent.NewRevision).Append(LauncherRepositoryState.Decode(basis.Value).Version!.Revision).Append(LauncherRepositoryState.Decode(raw).Version?.Revision??0).Concat(fresh.Backups.Select(b=>b.Revision)).Max();if(maximum>=long.MaxValue-1)throw new IOException("Revision budget");document.Revision=maximum+1;
                var map=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);foreach(var asset in package.Manifest.Assets.Where(a=>a.State==LauncherBackupAssetState.Owned)){bool valid=false;if(File.Exists(asset.OriginalPath)){using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(asset.OriginalPath)!,false);valid=LauncherBackupStore.Hash(directory.Read(Path.GetFileName(asset.OriginalPath),64L*1024*1024))==asset.Hash;}if(!valid)map[asset.OriginalPath]=Assets.Import(asset,package.Files[asset.StoredName!]);}LauncherRepository.RewriteResources(document,map);target=new(LauncherDocumentJson.Write(document));
            }
            else {if(fresh.ContinueKind is not ("CompleteOld" or "CompleteNew"))throw new IOException("No exact continuation");target=raw!;transaction=journal.ReadEvidence().Single(e=>e.Completion==null).Intent.TransactionId;newOutcome=fresh.ContinueKind=="CompleteNew";}
            Guid safety=engine.CaptureActionSafety(raw,legacy.Read(),checkpoint);
            action=new(2,Guid.NewGuid(),binding,raw,target,transaction,newOutcome,backupId,engine.Current(),LauncherRecoveryBasis.OriginHash(Root),safety);using var directory0=new LauncherSafeDirectory(BasisActionPath,true);directory0.WriteNew("current.raw",LauncherMigrationEncoding.Encode(raw?.Raw??""));directory0.WriteNew("action.json",LauncherRecoveryCodec.Encode(action));checkpoint?.Invoke("BasisRecoveryPrepared");
        }
        bool releaseDeferred=false;var frozen=action;using var repository=new LauncherRepository(store,new LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets,checkpoint:checkpoint);
        var result=repository.RecoverExact(frozen.Expected,frozen.Target,()=>{owner();var snapshot=LauncherRecoverySafety.Read(Root,frozen.Safety,binding);var oldBackups=snapshot.Files.Where(f=>f.Path.StartsWith("Backups"+Path.DirectorySeparatorChar,StringComparison.Ordinal)).ToArray();var actualBackups=LauncherRecoverySafety.Inventory(Path.Combine(Root,"Backups")).Select(f=>f with{Path=Path.Combine("Backups",f.Path)}).ToArray();if(LauncherRecoverySafety.Signature(oldBackups)!=LauncherRecoverySafety.Signature(actualBackups))throw new IOException("Frozen backup sources changed");foreach(var resource in LauncherDocumentResources.Collect(LauncherRepositoryState.Decode(frozen.Target).GetDocument()!).Where(r=>Assets.Owns(r.Path,r.Kind))){string relative=Path.GetRelativePath(Root,resource.Path);var proof=snapshot.Files.SingleOrDefault(f=>f.Path.Equals(relative,StringComparison.OrdinalIgnoreCase))??throw new IOException("Missing frozen resource witness");var bytes=LauncherRecoverySafety.ReadFile(Root,relative);if(bytes.LongLength!=proof.Length||LauncherBackupStore.Hash(bytes)!=proof.Hash)throw new IOException("Frozen target resource changed");}if(ReadBasisAction(binding)!=frozen||(engine.Current()!=frozen.Head&&!(engine.Current().Sequence==frozen.Head.Sequence+1&&engine.Read(engine.Current().Id,engine.Current().Hash).Value==frozen.Target))||!origin.Accepts(LauncherRepositoryState.Decode(frozen.Target).GetDocument()!)||!Resources(LauncherRepositoryState.Decode(frozen.Target).GetDocument()!,Assets))throw new IOException("Recovery source changed");},observed=>
        {
            if(frozen.Transaction is {} transaction){var intent=journal.ReadEvidence().Single(e=>e.Intent.TransactionId==transaction).Intent;journal.Complete(intent,frozen.NewOutcome,observed);}
            else if(engine.Current()==frozen.Head)engine.AdoptRestore(store,observed,journal.ReadEvidence(),frozen.Expected);
            engine.CompleteSafety(frozen.Safety,observed.Hash);
            try{engine.FinishPublication(store,true);}catch(IOException error) when(error.InnerException is System.ComponentModel.Win32Exception native&&native.NativeErrorCode is 5 or 32 or 33){releaseDeferred=true;AppLogger.Info("Recovery evidence release deferred: protected access conflict.");}
            checkpoint?.Invoke("BasisRecoveryConfirmed");using var directory=new LauncherSafeDirectory(BasisActionPath,false);if(!directory.Exists("done.json"))directory.WriteNew("done.json",LauncherRecoveryCodec.Encode(frozen));if(directory.Exists("current.raw"))directory.DeleteFile("current.raw");if(directory.Exists("action.json"))directory.DeleteFile("action.json");directory.DeleteFile("done.json");directory.Dispose();using var parent=new LauncherSafeDirectory(Path.GetDirectoryName(BasisActionPath)!,false);parent.DeleteEmptyDirectory("Action");
        });
        return releaseDeferred&&result.Confirmed?result with{NotificationFailed=true,ErrorCode="RecoveryReleaseDeferred"}:result;
    }
}
