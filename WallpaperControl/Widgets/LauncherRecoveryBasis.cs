using System.Text;
namespace WallpaperControl;

// Format 2 is a recovery format, not a document schema or activation format.
// This backend is selected by an explicit durable basis marker only.
internal sealed class LauncherRecoveryBasis(string root,string binding,Action<string>? point=null)
{
    internal const int Format=2;
    internal const long JournalBytes=16L*1024*1024;
    internal const long BasisMetadataBytes=32L*1024*1024;
    internal const long PublishMetadataBytes=64L*1024*1024;
    internal const long CheckpointBytes=256L*1024*1024+LauncherDocumentLimits.MaximumJsonBytes+BasisMetadataBytes;
    internal const string Folder="RecoveryBasis";
    internal static readonly byte[] Guard=Encoding.UTF8.GetBytes("WallpaperControl Recovery Format 2: approved-transition-v1; older writers must refuse this catalog.\n");
    private string Home=>Path.Combine(root,Folder);
    internal static bool Exists(string root){string path=Path.Combine(root,Folder);return File.Exists(path)||Directory.Exists(path)&&Directory.GetFileSystemEntries(path).Length!=0;}
    internal sealed record Attestation(Guid Id,string ManifestHash,string RawHash,long Revision);
    internal sealed record Asset(string Original,string Stored,LauncherResourceKind Kind,long Length,string Hash);
    internal sealed record Basis(int FormatVersion,Guid Id,string Binding,long Sequence,LauncherStoredValue Value,string OriginHash,Attestation[] Backups,Asset[] Assets,string StateHash);
    private sealed record BasisWire(int FormatVersion,Guid Id,string Binding,long Sequence,string NativeKind,bool IsJsonString,string StateHash,string OriginHash,Attestation[] Backups,Asset[] Assets);
    private sealed record PublishWire(int FormatVersion,Guid Id,string Binding,Head? Old,Head Next,string ExpectedHash,FileProof[] Release,bool LegacyConfirmed,BasisWire Candidate,BasisWire? InitialReserve,LauncherRecoveryTransitionConsent? Consent=null);
    private static BasisWire Wire(Basis value)=>new(value.FormatVersion,value.Id,value.Binding,value.Sequence,value.Value.NativeKind,value.Value.IsJsonString,value.StateHash,value.OriginHash,value.Backups,value.Assets);
    private static Basis Materialize(BasisWire wire,LauncherStoredValue? value=null)=>new(wire.FormatVersion,wire.Id,wire.Binding,wire.Sequence,value??new("",wire.IsJsonString,wire.NativeKind),wire.OriginHash,wire.Backups,wire.Assets,wire.StateHash);
    internal sealed record Head(int FormatVersion,string Binding,Guid Id,long Sequence,string Hash,Guid Reserve,string ReserveHash,string? ConsentHash=null);
    internal sealed record FileProof(string Path,long Length,string Hash);
    internal sealed record Publish(int FormatVersion,Guid Id,string Binding,Head? Old,Head Next,string ExpectedHash,FileProof[] Release,bool LegacyConfirmed,Basis Candidate,Basis? InitialReserve,LauncherRecoveryTransitionConsent? Consent=null);
    private static byte[] Encode<T>(T value)=>value switch{Basis basis=>LauncherRecoveryCodec.Encode(Wire(basis)),Publish publish=>LauncherRecoveryCodec.Encode(new PublishWire(publish.FormatVersion,publish.Id,publish.Binding,publish.Old,publish.Next,publish.ExpectedHash,publish.Release,publish.LegacyConfirmed,Wire(publish.Candidate),publish.InitialReserve is {} reserve?Wire(reserve):null,publish.Consent)),_=>LauncherRecoveryCodec.Encode(value)};
    private static T Decode<T>(byte[] value)=>LauncherRecoveryCodec.Decode<T>(value);
    private static string Hash(byte[] value)=>LauncherBackupStore.Hash(value);
    private static IOException Error()=>new LauncherRecoveryException("LauncherRecoveryCorrupt");
    private string Generation(Guid id)=>Path.Combine(Home,id.ToString("N"));
    internal string ActiveDirectory=>Path.Combine(Home,"Active-"+Current().Id.ToString("N"));
    private static LauncherManagedAssets Assets(string root)=>new(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));
    private static LauncherBackupStore Backups(string root)=>new(Path.Combine(root,"Backups"),Assets(root));
    internal static string OriginHash(string root) => OriginHash(root,out _);
    private static string OriginHash(string root,out IReadOnlyDictionary<Guid,LauncherBackupPackage>? packages,bool retainPackages=false)
    {
        packages=null;
        using var directory=new LauncherSafeDirectory(root,false);
        if(directory.Exists(LauncherNativeProfile.OriginFile))return Hash(directory.Read(LauncherNativeProfile.OriginFile,64*1024));
        using var catalog=new LauncherSafeDirectory(Path.Combine(root,"Backups"),false);
        IEnumerable<LauncherBackupPackage> read=catalog.Directories().Where(n=>Guid.TryParseExact(n,"N",out _)).Select(n=>Backups(root).Read(Guid.ParseExact(n,"N")));
        if(retainPackages){packages=read.ToDictionary(p=>p.Manifest.Id);read=packages.Values;}
        var origins=read.Where(p=>p.Manifest.Protected&&p.Manifest.FormatVersion==2).ToArray();
        if(origins.Length!=1)throw Error();using var original=new LauncherSafeDirectory(Path.Combine(catalog.PathName,origins[0].Manifest.Id.ToString("N")),false);return Hash(original.Read("manifest.json",4*1024*1024));
    }
    private Head? ReadSlot(string name)
    {using var directory=new LauncherSafeDirectory(Home,false);return directory.Exists(name)?Decode<Head>(directory.Read(name,16*1024)):null;}
    private Publish? Intent(string name="publish.json")
    {using var directory=new LauncherSafeDirectory(Home,false);if(!directory.Exists(name))return null;var wire=Decode<PublishWire>(directory.Read(name,PublishMetadataBytes));if(wire.Candidate==null||wire.Next==null||wire.Release==null||wire.Release.Any(f=>f==null||string.IsNullOrWhiteSpace(f.Path)||f.Length<0||f.Hash?.Length!=64))throw Error();return new(wire.FormatVersion,wire.Id,wire.Binding,wire.Old,wire.Next,wire.ExpectedHash,wire.Release,wire.LegacyConfirmed,Materialize(wire.Candidate),wire.InitialReserve is {} reserve?Materialize(reserve):null,wire.Consent);}
    private void Replace(string name,byte[] bytes)
    {
        using var directory=new LauncherSafeDirectory(Home,false);string temporary=name+".tmp";
        WriteStaged(directory,temporary,bytes,PublishMetadataBytes,true);
        if(directory.Exists(name))directory.Read(name,PublishMetadataBytes); // no-follow / no hardlinks
        File.Move(Path.Combine(Home,temporary),Path.Combine(Home,name),true);
        if(!directory.Read(name,PublishMetadataBytes).SequenceEqual(bytes))throw Error();point?.Invoke("BasisPublished:"+name);
    }
    private void RequireAuthorization(ILauncherDocumentStore? store=null,LauncherRecoveryTransitionConsent? frozen=null,string? expectedConsentHash=null)
    {
        if(frozen!=null){frozen.Verify(root,binding,store?.Identity);return;}
        using var home=new LauncherSafeDirectory(Home,false);
        if(home.Exists(LauncherRecoveryTransitionConsent.FileName))
        {
            var bytes=home.Read(LauncherRecoveryTransitionConsent.FileName,64*1024);if(expectedConsentHash!=null&&Hash(bytes)!=expectedConsentHash)throw Error();
            LauncherRecoveryCodec.Decode<LauncherRecoveryTransitionConsent>(bytes).Verify(root,binding,store?.Identity);
        }
        else if(expectedConsentHash!=null||!LauncherRecoveryTransitionApproval.IsFixture(root))throw new IOException("Productive recovery transition has no confirmed authorization");
    }
    internal Head Current() => Current(out _,out _);
    // Reuse fully verified values only inside this synchronous inspection. No cross-operation cache.
    private Head Current(out Basis current,out IReadOnlyDictionary<Guid,LauncherBackupPackage>? packages,bool retainPackages=false)
    {
        var a=ReadSlot("head0.json");var b=ReadSlot("head1.json");if(a!=null&&a.Binding!=binding||b!=null&&b.Binding!=binding)throw new LauncherRecoveryException("LauncherRecoveryForeign");if(a==null||a!=b||a.FormatVersion!=Format||a.Binding!=binding||a.Id==Guid.Empty||a.Reserve==Guid.Empty)throw Error();
        if(a.ConsentHash==null&&!LauncherRecoveryTransitionApproval.IsFixture(root))throw Error();
        RequireAuthorization(expectedConsentHash:a.ConsentHash);
        using var directory=new LauncherSafeDirectory(Home,false);
        if(!directory.Exists("published.json")||Decode<Head>(directory.Read("published.json",16*1024))!=a)throw new LauncherRecoveryException("LauncherRecoveryUnresolved");
        using(var catalog=new LauncherSafeDirectory(Path.Combine(root,"Backups"),false))if(!catalog.Read("recovery-format2.guard",1024).SequenceEqual(Guard))throw Error();
        using(var fence=new LauncherSafeDirectory(Path.Combine(root,"Recovery"),false))if(!fence.Read("format2.guard",1024).SequenceEqual(Guard))throw Error();
        string origin=OriginHash(root,out packages,retainPackages);current=Read(a.Id,a.Hash,origin);var reserve=Read(a.Reserve,a.ReserveHash,origin);if(current.Sequence!=a.Sequence||reserve.Sequence>a.Sequence||LauncherRepositoryState.Decode(reserve.Value).Version!.Revision>LauncherRepositoryState.Decode(current.Value).Version!.Revision)throw Error();return a;
    }
    internal Basis Read(Guid id,string expected) => Read(id,expected,OriginHash(root));
    private Basis Read(Guid id,string expected,string origin)
    {
        using var directory=new LauncherSafeDirectory(Generation(id),false);var bytes=directory.Read("basis.json",BasisMetadataBytes);if(Hash(bytes)!=expected)throw Error();var wire=Decode<BasisWire>(bytes);var documentRaw=LauncherMigrationEncoding.Decode(directory.Read("document.raw",LauncherDocumentLimits.MaximumJsonBytes*2L));var value=Materialize(wire,new(documentRaw,wire.IsJsonString,wire.NativeKind));if(value.Value.Hash!=value.StateHash)throw Error();
        if(value.FormatVersion!=Format||value.Id!=id||value.Binding!=binding||value.Sequence<1||value.OriginHash!=origin||value.Assets==null||value.Backups==null||value.Backups.Length>20)throw Error();
        var state=LauncherRepositoryState.Decode(value.Value);if(state.Status!=LauncherLoadStatus.Valid)throw Error();
        var allowed=new HashSet<string>(StringComparer.OrdinalIgnoreCase){"basis.json","document.raw"};var assets=Assets(root);var references=LauncherDocumentResources.Collect(state.GetDocument()!).Where(r=>assets.Owns(r.Path,r.Kind)).DistinctBy(r=>(r.Path.ToUpperInvariant(),r.Kind)).ToArray();
        if(references.Length!=value.Assets.Length||value.Assets.Select(a=>(a.Original.ToUpperInvariant(),a.Kind)).Distinct().Count()!=value.Assets.Length)throw Error();
        long length=bytes.LongLength+LauncherMigrationEncoding.Encode(value.Value.Raw).LongLength;foreach(var asset in value.Assets){LauncherSafeDirectory.FileName(asset.Stored);if(!allowed.Add(asset.Stored)||!references.Any(r=>r.Path==asset.Original&&r.Kind==asset.Kind))throw Error();var raw=directory.Read(asset.Stored,64L*1024*1024);length=checked(length+raw.LongLength);if(raw.LongLength!=asset.Length||Hash(raw)!=asset.Hash||length>CheckpointBytes)throw Error();}
        if(directory.Directories().Length!=0||!directory.Files().Order().SequenceEqual(allowed.Order()))throw Error();return value;
    }
    internal string RelevantSignature(LauncherStoredValue? current,LauncherStoredValue? legacy)
    {
        var head=Current();var records=new List<string>();
        void Capture(string path){using var directory=new LauncherSafeDirectory(path,false);foreach(var name in directory.Files().Order()){var bytes=directory.Read(name,64L*1024*1024);records.Add(Path.GetRelativePath(root,Path.Combine(path,name))+":"+Hash(bytes));}foreach(var name in directory.Directories().Order())Capture(Path.Combine(path,name));}
        using(var home=new LauncherSafeDirectory(Home,false))foreach(var name in home.Files().Order()){var bytes=home.Read(name,PublishMetadataBytes);records.Add(Folder+"/"+name+":"+Hash(bytes));}
        Capture(Generation(head.Id));Capture(Generation(head.Reserve));if(Directory.Exists(ActiveDirectory))Capture(ActiveDirectory);Capture(Path.Combine(root,"Backups"));string action=Path.Combine(Home,"Action");if(Directory.Exists(action))Capture(action);
        using(var directory=new LauncherSafeDirectory(root,false))foreach(var name in new[]{LauncherNativeProfile.OriginFile,LauncherNativeProfile.CompleteFile})if(directory.Exists(name))records.Add(name+":"+Hash(directory.Read(name,64*1024)));
        return Hash(Encoding.UTF8.GetBytes((current?.Hash??"missing")+"\n"+(legacy?.Hash??"missing")+"\n"+string.Join("\n",records.Order())));
    }
    internal IReadOnlyList<LauncherBackupPackage> Catalog(IEnumerable<LauncherRecoveryJournal.Evidence> evidence,bool allowPrepared=false,LauncherStoredValue? current=null)
    {
        Current(out var basis,out var packages,true);return Catalog(basis,evidence,allowPrepared,current,packages);
    }
    private IReadOnlyList<LauncherBackupPackage> Catalog(Basis basis,IEnumerable<LauncherRecoveryJournal.Evidence> evidence,bool allowPrepared,LauncherStoredValue? current,IReadOnlyDictionary<Guid,LauncherBackupPackage>? verifiedPackages)
    {
        var result=new List<LauncherBackupPackage>();string path=Path.Combine(root,"Backups");using var directory=new LauncherSafeDirectory(path,false);
        if(directory.Files().Any(n=>n!="recovery-format2.guard"))throw Error();
        foreach(var name in directory.Directories())
        {
            if(!Guid.TryParseExact(name,"N",out var id))throw Error();var package=verifiedPackages!=null&&verifiedPackages.TryGetValue(id,out var verified)?verified:Backups(root).Read(id);if(package.Manifest.Protected){if(package.Manifest.FormatVersion!=2)throw Error();continue;}
            if(package.Manifest.FormatVersion!=1||!package.Manifest.ResourcesComplete||package.Manifest.Revision is not long revision||package.Manifest.Assets.Any(a=>a.State==LauncherBackupAssetState.Missing))throw Error();
            using var child=new LauncherSafeDirectory(Path.Combine(path,name),false);string manifest=Hash(child.Read("manifest.json",4*1024*1024));
            bool proven=basis.Backups.Any(a=>a.Id==id&&a.ManifestHash==manifest&&a.RawHash==package.Stored.Hash&&a.Revision==revision)||evidence.Any(e=>e.Intent.BackupId==id&&e.Intent.OldHash==package.Stored.Hash&&e.Intent.OldRevision==revision);
            if(!proven&&!(allowPrepared&&package.Stored==current))throw Error();result.Add(package);
        }
        return result;
    }
    internal void Validate(LauncherRepositoryState state,IReadOnlyList<LauncherRecoveryJournal.Evidence> evidence,bool allowPending,bool verifyResources=true)
    {
        Current(out var basis,out var packages,true);Validate(basis,state,evidence,allowPending,verifyResources,packages);
    }
    internal IReadOnlyList<LauncherRecoveryJournal.Evidence> Inspect(LauncherRepositoryState state,bool allowPending,Func<string,IReadOnlyList<LauncherRecoveryJournal.Evidence>> readEvidence)
    {
        var head=Current(out var basis,out var packages,true);
        var evidence=readEvidence(Path.Combine(Home,"Active-"+head.Id.ToString("N")));
        Validate(basis,state,evidence,allowPending,true,packages);return evidence;
    }
    private void Validate(Basis basis,LauncherRepositoryState state,IReadOnlyList<LauncherRecoveryJournal.Evidence> evidence,bool allowPending,bool verifyResources,IReadOnlyDictionary<Guid,LauncherBackupPackage>? packages)
    {
        if(state.Status!=LauncherLoadStatus.Valid||state.Version!.Revision<LauncherRepositoryState.Decode(basis.Value).Version!.Revision)throw Error();
        var known=new Dictionary<long,string>{{LauncherRepositoryState.Decode(basis.Value).Version!.Revision,basis.Value.Hash}};
        long revision=LauncherRepositoryState.Decode(basis.Value).Version!.Revision;string hash=basis.Value.Hash;var remaining=evidence.ToList();int pending=0;
        while(remaining.Count>0)
        {
            var next=remaining.Where(e=>e.Intent.OldRevision==revision&&e.Intent.OldHash==hash).ToArray();
            var canceled=next.Where(e=>e.Completion?.Outcome=="OldConfirmed").ToArray();foreach(var e in canceled)remaining.Remove(e);
            next=next.Except(canceled).ToArray();if(next.Length!=1){if(next.Length==0&&remaining.Count==0)break;throw Error();}var item=next[0];remaining.Remove(item);
            if(item.Completion==null){pending++;if(!allowPending||remaining.Count>0||state.Stored!.Hash!=item.Intent.OldHash&&state.Stored.Hash!=item.Intent.NewHash)throw new LauncherRecoveryException("LauncherRecoveryUnresolved");hash=state.Stored!.Hash;revision=state.Version.Revision;}
            else {if(item.Completion.Outcome!="NewConfirmed")throw Error();hash=item.Intent.NewHash;revision=item.Intent.NewRevision;}
            if(known.TryGetValue(revision,out var other)&&other!=hash)throw Error();known[revision]=hash;
        }
        if(pending>1||hash!=state.Stored!.Hash||revision!=state.Version!.Revision)throw Error();Catalog(basis,evidence,allowPending,state.Stored,packages);
        if(!verifyResources)return;
        var assets=Assets(root);foreach(var reference in LauncherDocumentResources.Collect(state.GetDocument()!).Where(r=>assets.Owns(r.Path,r.Kind)).DistinctBy(r=>(r.Path,r.Kind))){using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(reference.Path)!,false);var bytes=directory.Read(Path.GetFileName(reference.Path),64L*1024*1024);var witness=basis.Assets.FirstOrDefault(a=>a.Original==reference.Path);if(witness!=null&&Hash(bytes)!=witness.Hash)throw Error();}
    }
    internal sealed record TransitionPlan(string Binding,string SourceHash,string? LegacyHash,string InventoryHash,long Revision,LauncherRecoveryCounts Counts,int NormalBackups,int ProtectedOrigins,int JournalTransactions,long DocumentRawBytes,long ManagedAssetBytes,long ConservativeAdditionalBytes,FileProof[] ExistingReleaseFiles,LauncherRecoveryFile[] CompleteInventory);
    internal static TransitionPlan PreviewTransition(LauncherStartupIdentity identity,ILauncherDocumentStore store,ILauncherLegacySource legacy)
    {
        LauncherRecoveryTransitionApproval.RequireIdentity(identity);LauncherAggregateContext.RequireRecoveryOwner(store.Identity);
        if(store.Identity!=identity.StoreIdentity||legacy.Identity!=new LauncherRegistryLegacySource(identity.RegistryPath).Identity)throw new IOException("Preview stores differ");
        using var gate=store.Acquire();using var source=legacy.Acquire();if(Exists(identity.ResourceRoot))throw new IOException("Profile already has a recovery basis");
        var assets=Assets(identity.ResourceRoot);var state=LauncherRepositoryState.Decode(store.Read());var old=legacy.Read();var origin=LauncherRecoveryOrigin.Read(identity,old,assets);string binding=origin.Binding(identity.ResourceRoot);
        LauncherRegularStartup.InspectExisting(identity,state,old,assets,"de");var journal=new LauncherRecoveryJournal(identity.ResourceRoot,binding,allowNativeLineage:origin.Session.Native!=null);var evidence=journal.Inspect(state);var diagnosis=new LauncherRecoveryService(identity,store,legacy,()=>{},"de").Diagnose();if(!diagnosis.Healthy||evidence.Any(e=>e.Completion==null))throw Error();
        var inventory=LauncherRecoveryTransitionApproval.CompleteInventory(identity.ResourceRoot).ToList();var directories=journal.ConfirmedTransitionDirectories();var release=inventory.Where(f=>directories.Contains(f.Path.Split(Path.DirectorySeparatorChar)[0])).Select(f=>new FileProof(f.Path,f.Length,f.Hash)).ToList();
        string safety=Path.Combine(identity.ResourceRoot,LauncherRecoverySafety.Folder);var engine=new LauncherRecoveryBasis(identity.ResourceRoot,binding);
        if(Directory.Exists(safety))
        {
            using var directory=new LauncherSafeDirectory(safety,false);foreach(var name in directory.Directories()){if(!Guid.TryParseExact(name,"N",out var id))throw Error();if(engine.KnownSafety(id,LauncherRecoverySafety.Read(identity.ResourceRoot,id,binding)))release.AddRange(LauncherRecoveryTransitionApproval.CompleteInventory(Path.Combine(safety,name)).Select(f=>new FileProof(Path.Combine(LauncherRecoverySafety.Folder,name,f.Path),f.Length,f.Hash)));}
        }
        long managed=0;foreach(var resource in LauncherDocumentResources.Collect(state.GetDocument()!).DistinctBy(r=>(r.Path.ToUpperInvariant(),r.Kind)).Where(r=>assets.Owns(r.Path,r.Kind))){using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(resource.Path)!,false);managed=checked(managed+directory.Read(Path.GetFileName(resource.Path),64L*1024*1024).LongLength);}
        long raw=LauncherMigrationEncoding.Encode(state.Stored!.Raw).LongLength;long additional=checked(LauncherRecoverySafety.Inventory(identity.ResourceRoot).Sum(f=>f.Length)+raw+LauncherMigrationEncoding.Encode(old?.Raw??"").LongLength+32L*1024*1024+2*CheckpointBytes+PublishMetadataBytes+JournalBytes+1024*1024);
        int protectedOrigins=1; // native origin or immutable migration package
        return new(binding,state.Stored.Hash,old?.Hash,LauncherRecoverySafety.Signature(inventory),state.Version!.Revision,LauncherRecoveryCounts.Of(state.GetDocument())!,diagnosis.Backups.Count,protectedOrigins,evidence.Count,raw,managed,additional,release.ToArray(),inventory.ToArray());
    }
    // Existing fixture API remains isolated; productive entry requires a separate concrete local approval.

    internal static void Transition(LauncherStartupIdentity identity,ILauncherDocumentStore store,ILauncherLegacySource legacy,IWin32Window owner,string language,bool dark)
        =>Transition(identity,store,legacy,()=>{using var dialog=new LauncherRecoveryTransitionForm(language,dark);return LauncherDialogs.Show(dialog,owner)==DialogResult.OK;});
    internal static void Transition(LauncherStartupIdentity identity,ILauncherDocumentStore store,ILauncherLegacySource legacy,Func<bool> confirm,Action<string>? point=null)
    {
        LauncherAggregateContext.ValidateIsolation(identity.RegistryPath,identity.ResourceRoot);
        if(identity.Sid!="fixture-sid")throw new IOException("Explicit productive authorization is required");
        TransitionCore(identity,store,legacy,confirm,point,null);
    }
    internal static void TransitionApproved(LauncherStartupIdentity identity,ILauncherDocumentStore store,ILauncherLegacySource legacy,Func<bool> confirm,Action<string>? point=null)
    {
        var approval=LauncherRecoveryTransitionApproval.ReadApproved(identity)??throw new IOException("Recovery transition is not approved");
        TransitionCore(identity,store,legacy,confirm,point,approval);
    }
    private static void TransitionCore(LauncherStartupIdentity identity,ILauncherDocumentStore store,ILauncherLegacySource legacy,Func<bool> confirm,Action<string>? point,LauncherRecoveryTransitionApproval? approval)
    {
        if(store.Identity!=identity.StoreIdentity||legacy.Identity!=new LauncherRegistryLegacySource(identity.RegistryPath).Identity)throw new IOException("Transition stores differ from profile identity");
        LauncherAggregateContext.RequireRecoveryOwner(store.Identity);
        using var gate=store.Acquire();using var source=legacy.Acquire();
        var origin=LauncherRecoveryOrigin.Read(identity,legacy.Read(),Assets(identity.ResourceRoot));var engine=new LauncherRecoveryBasis(identity.ResourceRoot,origin.Binding(identity.ResourceRoot),point);
        if(Exists(identity.ResourceRoot)){engine.Resume(store);return;}
        var state=LauncherRepositoryState.Decode(store.Read());LauncherRegularStartup.InspectExisting(identity,state,legacy.Read(),Assets(identity.ResourceRoot),"de");
        approval?.VerifySource(store,legacy,origin.Binding(identity.ResourceRoot));
        if(!confirm())throw new OperationCanceledException("Legacy evidence release declined");
        approval?.VerifySource(store,legacy,origin.Binding(identity.ResourceRoot));
        var journal=new LauncherRecoveryJournal(identity.ResourceRoot,origin.Binding(identity.ResourceRoot),allowNativeLineage:origin.Session.Native!=null);var evidence=journal.Inspect(state);if(evidence.Any(e=>e.Completion==null))throw Error();
        var diagnosis=new LauncherRecoveryService(identity,store,legacy,()=>{},"de").Diagnose();if(!diagnosis.Healthy)throw Error();
        var packages=diagnosis.Backups.Select(b=>Backups(identity.ResourceRoot).Read(b.Id)).ToArray();
        // Complete immutable old inventory before establishing the new marker.
        LauncherRecoverySafety.Capture(identity.ResourceRoot,origin.Binding(identity.ResourceRoot),state.Stored,legacy.Read(),point);
        var confirmedDirectories=journal.ConfirmedTransitionDirectories();
        var release=LauncherRecoverySafety.Inventory(identity.ResourceRoot).Where(f=>confirmedDirectories.Contains(f.Path.Split(Path.DirectorySeparatorChar)[0])).Select(f=>new FileProof(f.Path,f.Length,f.Hash)).ToArray();
        string safetyRoot=Path.Combine(identity.ResourceRoot,LauncherRecoverySafety.Folder);
        if(Directory.Exists(safetyRoot)){using var safetyDirectory=new LauncherSafeDirectory(safetyRoot,false);foreach(var name in safetyDirectory.Directories()){if(!Guid.TryParseExact(name,"N",out var id))throw Error();var snapshot=LauncherRecoverySafety.Read(identity.ResourceRoot,id,origin.Binding(identity.ResourceRoot));if(engine.KnownSafety(id,snapshot))release=release.Concat(LauncherRecoveryTransitionApproval.CompleteInventory(Path.Combine(safetyRoot,name)).Select(f=>new FileProof(Path.Combine(LauncherRecoverySafety.Folder,name,f.Path),f.Length,f.Hash))).ToArray();}}
        using(var home=new LauncherSafeDirectory(engine.Home,true)){}
        using(var catalog=new LauncherSafeDirectory(Path.Combine(identity.ResourceRoot,"Backups"),true)){}
        engine.Prepare(store,state,null,packages,release,true,approval?.Freeze());
    }
    private void Prepare(ILauncherDocumentStore store,LauncherRepositoryState state,Head? old,IReadOnlyList<LauncherBackupPackage> packages,FileProof[] release,bool legacy,LauncherRecoveryTransitionConsent? consent=null)
    {
        var protection=new LauncherResourceProtection();using var lease=protection.Hold(state.GetDocument());if(!protection.Inspect().CanConsiderCleanup)throw new IOException("Unknown resource semantics prevent checkpoint evidence release");
        if(packages.Count>20)throw Error();var attest=new List<Attestation>();foreach(var package in packages){using var directory=new LauncherSafeDirectory(Path.Combine(root,"Backups",package.Manifest.Id.ToString("N")),false);attest.Add(new(package.Manifest.Id,Hash(directory.Read("manifest.json",4*1024*1024)),package.Stored.Hash,package.Manifest.Revision!.Value));}
        Guid id=Guid.NewGuid();var resources=new List<Asset>();var assets=Assets(root);long bytes=LauncherMigrationEncoding.Encode(state.Stored!.Raw).LongLength;
        foreach(var reference in LauncherDocumentResources.Collect(state.GetDocument()!).DistinctBy(r=>(r.Path.ToUpperInvariant(),r.Kind)))
        {var captured=assets.Capture(reference);if(captured.Asset.State==LauncherBackupAssetState.Missing)throw Error();if(captured.Bytes is {} content){string name=captured.Asset.StoredName!;bytes=checked(bytes+content.LongLength);if(bytes>CheckpointBytes)throw Error();resources.Add(new(reference.Path,name,reference.Kind,content.LongLength,Hash(content)));}}
        var basis=new Basis(Format,id,binding,(old?.Sequence??0)+1,state.Stored!,OriginHash(root),attest.ToArray(),resources.ToArray(),state.Stored!.Hash);var manifest=Encode(basis);if(manifest.LongLength>BasisMetadataBytes||new DriveInfo(Path.GetPathRoot(root)!).AvailableFreeSpace<checked((bytes+manifest.LongLength)*(old==null?2:1)+JournalBytes))throw new IOException("Insufficient checkpoint storage");
        var reserve=old==null?basis with{Id=Guid.NewGuid()}:null;
        var next=new Head(Format,binding,id,basis.Sequence,Hash(manifest),old?.Id??reserve!.Id,old?.Hash??Hash(Encode(reserve!)),old?.ConsentHash??(consent==null?null:Hash(Encode(consent))));
        var priorRelease=Intent("release.json");if(priorRelease!=null){if(priorRelease.Binding!=binding)throw Error();release=release.Concat(priorRelease.Release).GroupBy(f=>f.Path,StringComparer.OrdinalIgnoreCase).Select(g=>g.Distinct().Count()==1?g.First():throw Error()).ToArray();}
        var intent=new Publish(Format,Guid.NewGuid(),binding,old,next,state.Stored!.Hash,release,legacy,basis,reserve,consent);
        var intentBytes=Encode(intent);if(intentBytes.LongLength>PublishMetadataBytes)throw new IOException("Checkpoint publication metadata budget");
        using(var directory=new LauncherSafeDirectory(Home,false))directory.WriteNew("publish.json",intentBytes);point?.Invoke("BasisIntentWritten");Resume(store);
    }
    private static void WriteStaged(LauncherSafeDirectory directory,string name,byte[] bytes,long maximum,bool allowIncomplete)
    {
        if(directory.Exists(name))
        {
            var existing=directory.Read(name,maximum);if(existing.SequenceEqual(bytes))return;
            if(!allowIncomplete||existing.Length>=bytes.Length||!bytes.AsSpan(0,existing.Length).SequenceEqual(existing))throw Error();
            // Only a strict prefix of this intent-owned unpublished object can be a torn write.
            directory.DeleteFile(name);
        }
        directory.WriteNew(name,bytes);
    }
    private void Build(Basis basis,bool allowIncomplete)
    {
        using var directory=new LauncherSafeDirectory(Generation(basis.Id),true);
        foreach(var asset in basis.Assets){using var source=new LauncherSafeDirectory(Path.GetDirectoryName(asset.Original)!,false);var bytes=source.Read(Path.GetFileName(asset.Original),64L*1024*1024);if(bytes.LongLength!=asset.Length||Hash(bytes)!=asset.Hash)throw Error();WriteStaged(directory,asset.Stored,bytes,64L*1024*1024,allowIncomplete);point?.Invoke("BasisPayloadWritten");}
        var document=LauncherMigrationEncoding.Encode(basis.Value.Raw);if(basis.Value.Hash!=basis.StateHash)throw Error();WriteStaged(directory,"document.raw",document,LauncherDocumentLimits.MaximumJsonBytes*2L,allowIncomplete);
        WriteStaged(directory,"basis.json",Encode(basis),BasisMetadataBytes,allowIncomplete);point?.Invoke("BasisCandidateWritten");
    }
    internal FileProof[] ReleaseFiles=>Intent("release.json")?.Release??[];
    internal void Resume(ILauncherDocumentStore store)
    {
        using var gate=store.Acquire();var intent=Intent();if(intent==null){Current();return;}
        RequireAuthorization(store,intent.Consent,intent.Old?.ConsentHash);
        if(intent.Consent!=null&&intent.Next.ConsentHash!=Hash(Encode(intent.Consent)))throw Error();
        if(intent.FormatVersion!=Format||intent.Binding!=binding||intent.Next.Binding!=binding||intent.Next.Sequence!=(intent.Old?.Sequence??0)+1||store.Read()?.Hash!=intent.ExpectedHash)throw Error();
        using(var catalog=new LauncherSafeDirectory(Path.Combine(root,"Backups"),true)){if(!catalog.Exists("recovery-format2.guard"))catalog.WriteNew("recovery-format2.guard",Guard);else if(!catalog.Read("recovery-format2.guard",1024).SequenceEqual(Guard))throw Error();}
        using(var fence=new LauncherSafeDirectory(Path.Combine(root,"Recovery"),true)){if(!fence.Exists("format2.guard"))fence.WriteNew("format2.guard",Guard);else if(!fence.Read("format2.guard",1024).SequenceEqual(Guard))throw Error();}
        if(intent.Candidate.Id!=intent.Next.Id||intent.Candidate.Sequence!=intent.Next.Sequence||intent.Candidate.Binding!=binding||intent.Candidate.StateHash!=intent.ExpectedHash||Hash(Encode(intent.Candidate))!=intent.Next.Hash)throw Error();
        bool unpublished=ReadSlot("head0.json")!=intent.Next&&ReadSlot("head1.json")!=intent.Next;
        Build(intent.Candidate with{Value=store.Read()!},unpublished);if(intent.InitialReserve is {} reserve){if(reserve.Id!=intent.Next.Reserve||Hash(Encode(reserve))!=intent.Next.ReserveHash)throw Error();Build(reserve with{Value=store.Read()!},unpublished);}
        Read(intent.Next.Id,intent.Next.Hash);Read(intent.Next.Reserve,intent.Next.ReserveHash);point?.Invoke("BasisIndependentlyVerified");
        if(intent.Consent is {} consent)using(var home=new LauncherSafeDirectory(Home,false))WriteStaged(home,LauncherRecoveryTransitionConsent.FileName,Encode(consent),64*1024,unpublished);
        foreach(string name in new[]{"head0.json","head1.json"}){var slot=ReadSlot(name);if(slot!=intent.Old&&slot!=intent.Next)throw Error();if(slot!=intent.Next)Replace(name,Encode(intent.Next));}
        Replace("published.json",Encode(intent.Next));point?.Invoke("BasisConfirmed");
        Replace("release.json",Encode(intent));using(var directory=new LauncherSafeDirectory(Home,false))directory.DeleteFile("publish.json");
        // Release remains explicit until downgrade behavior is independently proven.
    }
    internal void FinishPublication(ILauncherDocumentStore store,bool compatibilityProven,LauncherResourceProof? leases=null)
    {
        RequireAuthorization(store,Intent()?.Consent);
        using var gate=store.Acquire();Resume(store);var intent=Intent("release.json");if(intent==null)return;var head=Current();
        if(!compatibilityProven)throw new IOException("Downgrade gate not proven; no evidence release");
        if(intent.Binding!=binding||intent.FormatVersion!=Format||head.Sequence<intent.Next.Sequence)throw Error();Read(head.Id,head.Hash);Read(head.Reserve,head.ReserveHash);string activeJournal=Path.Combine(Home,"Active-"+head.Id.ToString("N"));var activeEvidence=Directory.Exists(activeJournal)?new LauncherRecoveryJournal(root,binding,allowNativeLineage:true).ReadEvidence():[];var currentState=LauncherRepositoryState.Decode(store.Read());Validate(currentState,activeEvidence,false);var packages=Catalog(activeEvidence);
        if(leases?.CanConsiderCleanup==false)throw new IOException("Uncertain resource leases protect recovery evidence");
        var currentDocument=currentState.GetDocument()??throw Error();
        var held=(leases?.RetainedPaths??new HashSet<string>()).Concat(LauncherDocumentResources.Collect(currentDocument).Select(r=>r.Path)).Concat(LauncherDocumentResources.Collect(Read(head.Id,head.Hash).Value is {} value?LauncherRepositoryState.Decode(value).GetDocument()!:throw Error()).Select(r=>r.Path)).Concat(LauncherDocumentResources.Collect(LauncherRepositoryState.Decode(Read(head.Reserve,head.ReserveHash).Value).GetDocument()!).Select(r=>r.Path)).Concat(packages.SelectMany(p=>p.Manifest.Assets.Select(a=>a.OriginalPath))).Select(LauncherSafeDirectory.CanonicalResourcePath).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if(held.Count>0&&intent.Release.Any(f=>held.Contains(LauncherSafeDirectory.CanonicalResourcePath(Path.Combine(root,f.Path)))))throw new IOException("Required recovery resource is still referenced");
        foreach(var file in intent.Release)
        {
            string relative=file.Path;if(Path.IsPathFullyQualified(relative))throw Error();foreach(var part in relative.Split(Path.DirectorySeparatorChar))LauncherSafeDirectory.FileName(part);
            string top=relative.Split(Path.DirectorySeparatorChar)[0];bool oldJournal=LauncherRecoveryCheckpoint.IsJournalDirectory(top);bool active=relative.StartsWith(Folder+Path.DirectorySeparatorChar+"Active-",StringComparison.Ordinal)&&relative.Split(Path.DirectorySeparatorChar).Length==3&&relative.Split(Path.DirectorySeparatorChar)[1]!="Active-"+head.Id.ToString("N");bool safety=top==LauncherRecoverySafety.Folder;bool retired=top==Folder&&relative.Split(Path.DirectorySeparatorChar).Length==3&&Guid.TryParseExact(relative.Split(Path.DirectorySeparatorChar)[1],"N",out var retiredId)&&retiredId!=head.Id&&retiredId!=head.Reserve;if(!oldJournal&&!active&&!safety&&!retired)throw Error();
            string path=Path.Combine(root,relative);if(!Directory.Exists(Path.GetDirectoryName(path)!)){if(File.Exists(Path.GetDirectoryName(path)!))throw Error();continue;}using var directory=new LauncherSafeDirectory(Path.GetDirectoryName(path)!,false);string name=Path.GetFileName(path);
            if(directory.Exists(name)){var bytes=directory.Read(name,64L*1024*1024);if(bytes.LongLength!=file.Length||Hash(bytes)!=file.Hash)throw Error();point?.Invoke("BasisBeforeRelease");directory.DeleteFile(name);point?.Invoke("BasisAfterRelease");}
        }
        foreach(var path in intent.Release.Select(f=>Path.GetDirectoryName(Path.Combine(root,f.Path))!).SelectMany(path=>Ancestors(path)).Distinct(StringComparer.OrdinalIgnoreCase).OrderByDescending(p=>p.Length))
        {if(!Directory.Exists(path))continue;using var parent=new LauncherSafeDirectory(Path.GetDirectoryName(path)!,false);using(var child=new LauncherSafeDirectory(path,false))if(child.Files().Length!=0||child.Directories().Length!=0)continue;parent.DeleteEmptyDirectory(Path.GetFileName(path));}
        using(var directory=new LauncherSafeDirectory(Home,false))directory.DeleteFile("release.json");point?.Invoke("BasisReleaseCompleted");

    }
    internal void AdoptRestore(ILauncherDocumentStore store,LauncherStoredValue target,IReadOnlyList<LauncherRecoveryJournal.Evidence> evidence,LauncherStoredValue? reviewedSource)
    {
        if(Intent()!=null){Resume(store);FinishPublication(store,true);return;}
        var old=Current();var packages=Catalog(evidence,true,reviewedSource);var release=CompletedSafetyFiles().ToList();
        if(Directory.Exists(ActiveDirectory))using(var directory=new LauncherSafeDirectory(ActiveDirectory,false))foreach(var name in directory.Files()){var data=directory.Read(name,16*1024);release.Add(new(Path.Combine(Folder,Path.GetFileName(ActiveDirectory),name),data.LongLength,Hash(data)));}
        if(old.Reserve!=old.Id){Read(old.Reserve,old.ReserveHash);using var directory=new LauncherSafeDirectory(Generation(old.Reserve),false);foreach(var name in directory.Files()){var data=directory.Read(name,64L*1024*1024);release.Add(new(Path.Combine(Folder,old.Reserve.ToString("N"),name),data.LongLength,Hash(data)));}}
        Prepare(store,LauncherRepositoryState.Decode(target),old,packages,release.ToArray(),false);
    }
    internal Guid CaptureActionSafety(LauncherStoredValue? current,LauncherStoredValue? legacy,Action<string>? checkpoint)
    {
        var head=Current();
        bool Include(string relative)
        {
            var parts=relative.Split(Path.DirectorySeparatorChar);string top=parts[0];if(top is "Backups" or "Icons" or "Shortcuts")return true;
            if(top==LauncherNativeProfile.OriginFile||top==LauncherNativeProfile.CompleteFile)return true;
            if(top!=Folder)return false;if(parts.Length==1)return true;
            if(parts[1]==head.Id.ToString("N")||parts[1]==head.Reserve.ToString("N"))return parts.Length==2||parts.Length==3&&parts[2] is "basis.json" or "document.raw";
            // Managed originals and complete retained backup packages are copied above;
            // avoid duplicating the same immutable checkpoint asset payload again.
            return parts[1]=="Active-"+head.Id.ToString("N")||parts.Length==2&&parts[1].EndsWith(".json",StringComparison.Ordinal);
        }
        return LauncherRecoverySafety.Capture(root,binding,current,legacy,checkpoint,Include);
    }
    internal sealed record StorageUsage(int Files,int Directories,IReadOnlyDictionary<string,long> Bytes)
    {internal long TotalBytes=>Bytes.Values.Sum();}
    // Explicit accounting only; never part of startup validation or a cleanup authorization.
    internal StorageUsage MeasureStorage()
    {
        var head=Current();var totals=new Dictionary<string,long>(StringComparer.Ordinal);int files=0,dirs=0;var originalIds=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var normalIds=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var basis=Read(head.Id,head.Hash);var evidence=new LauncherRecoveryJournal(root,binding).ReadEvidence();
        string backups=Path.Combine(root,"Backups");using(var catalog=new LauncherSafeDirectory(backups,false))foreach(var name in catalog.Directories())if(Guid.TryParseExact(name,"N",out var id)){try{var package=Backups(root).Read(id);if(package.Manifest.Protected)originalIds.Add(name);else if(package.Manifest.FormatVersion==1&&package.Manifest.ResourcesComplete&&(basis.Backups.Any(a=>a.Id==id&&a.RawHash==package.Stored.Hash)||evidence.Any(e=>e.Intent.BackupId==id&&e.Intent.OldHash==package.Stored.Hash)))normalIds.Add(name);}catch(Exception error) when(error is IOException or System.Text.Json.JsonException or UnauthorizedAccessException){}}
        void Walk(string relative)
        {
            using var directory=new LauncherSafeDirectory(Path.Combine(root,relative),false);
            foreach(var name in directory.Files())
            {
                string path=Path.Combine(relative,name);var parts=path.Split(Path.DirectorySeparatorChar);string kind="ProtectedUnknown";
                if(parts[0] is "Icons" or "Shortcuts")kind="ManagedResources";
                else if(parts[0]==LauncherNativeProfile.OriginFile||parts[0]==LauncherNativeProfile.CompleteFile)kind="Origin";
                else if(parts[0]=="Backups"&&parts.Length>=3)kind=originalIds.Contains(parts[1])?"Origin":normalIds.Contains(parts[1])?"NormalBackupPool":"ProtectedUnknown";
                else if(parts[0]==Folder&&parts.Length>=3)kind=parts[1]==head.Id.ToString("N")?"CurrentCheckpoint":parts[1]==head.Reserve.ToString("N")?"ReserveCheckpoint":parts[1]=="Active-"+head.Id.ToString("N")?"ActiveJournal":"PendingOrProtected";
                else if(parts[0]==Folder||parts[0]=="Recovery"&&name=="format2.guard"||parts[0]=="Backups"&&name=="recovery-format2.guard")kind="PublicationAndFence";
                else if(parts[0]==LauncherRecoverySafety.Folder)kind="ProtectedSafety";
                totals[kind]=checked(totals.GetValueOrDefault(kind)+directory.Length(name));files++;
            }
            foreach(var name in directory.Directories()){dirs++;Walk(Path.Combine(relative,name));}
        }
        Walk("");return new(files,dirs,totals);
    }
    private static bool KnownJournalFile(string name)
    {if(name is "segment.json" or "format2.guard")return true;var parts=name.Split('.');return parts.Length==3&&Guid.TryParseExact(parts[0],"N",out _)&&parts[1] is "intent" or "complete"&&parts[2]=="json";}
    private bool KnownSafety(Guid id,LauncherRecoverySnapshot snapshot)
    {
        string location=LauncherRecoverySafety.Location(root,id);using var directory=new LauncherSafeDirectory(location,false);
        if(Directory.Exists(Path.Combine(location,"quarantine")))return false;
        var wrapperFiles=new HashSet<string>(StringComparer.Ordinal){"snapshot.json"};
        if(snapshot.CurrentPresent)wrapperFiles.Add("current.raw");if(snapshot.LegacyPresent)wrapperFiles.Add("legacy.raw");
        if(directory.Exists("basis-complete.json"))
        {
            var done=Decode<CompletedSafety>(directory.Read("basis-complete.json",16*1024));if(done.FormatVersion!=2||done.Id!=id||done.Binding!=binding||done.SnapshotHash!=Hash(directory.Read("snapshot.json",32L*1024*1024))||done.TargetHash?.Length!=64)return false;
            wrapperFiles.Add("basis-complete.json");
        }
        // Legacy action wrappers and unknown additions remain protected: their payload
        // inventory alone does not prove that every wrapper file is dispensable.
        if(directory.Files().Any(name=>!wrapperFiles.Contains(name))||directory.Directories().Any(name=>name!="payload"))return false;
        if(snapshot.CurrentPresent&&LauncherRepositoryState.Decode(LauncherRecoverySafety.Stored(directory,snapshot.CurrentKind!,snapshot.CurrentJson,"current.raw")).Status!=LauncherLoadStatus.Valid)return false;
        foreach(var file in snapshot.Files)
        {
            var parts=file.Path.Split(Path.DirectorySeparatorChar);string top=parts[0];bool known=false;
            if(top==LauncherNativeProfile.OriginFile||top==LauncherNativeProfile.CompleteFile)known=parts.Length==1;
            else if(top=="Backups")known=true;
            else if(top is "Icons" or "Shortcuts")known=Assets(root).Owns(Path.Combine(root,file.Path),top=="Icons"?LauncherResourceKind.CustomIcon:LauncherResourceKind.ManagedShortcut);
            else if(LauncherRecoveryCheckpoint.IsJournalDirectory(top))known=parts.Length==2&&(top=="Recovery"||Guid.TryParseExact(top[(top.StartsWith("RecoveryHistory-",StringComparison.Ordinal)?16:9)..],"N",out _))&&KnownJournalFile(parts[1]);
            else if(top.StartsWith("recovery-head.",StringComparison.Ordinal))known=parts.Length==1&&top.Length==51&&top.EndsWith(".json",StringComparison.Ordinal)&&Guid.TryParseExact(top[14..^5],"N",out _);
            else if(top==Folder)
            {
                if(parts.Length==2)known=parts[1] is "head0.json" or "head1.json" or "published.json" or "publish.json" or "release.json" or LauncherRecoveryTransitionConsent.FileName;
                else if(parts.Length==3&&Guid.TryParseExact(parts[1],"N",out _))known=parts[2] is "basis.json" or "document.raw"||Guid.TryParseExact(Path.GetFileNameWithoutExtension(parts[2]),"N",out _)&&Path.GetExtension(parts[2]) is ".png" or ".lnk";
                else if(parts.Length==3&&parts[1].StartsWith("Active-",StringComparison.Ordinal)&&Guid.TryParseExact(parts[1][7..],"N",out _))known=KnownJournalFile(parts[2]);
            }
            if(!known)return false;
        }
        string copied=Path.Combine(location,"payload","Backups");if(Directory.Exists(copied))
        {
            using var catalog=new LauncherSafeDirectory(copied,false);if(catalog.Files().Any(n=>n!="recovery-format2.guard"))return false;
            foreach(var name in catalog.Directories()){if(!Guid.TryParseExact(name,"N",out var packageId))return false;try{new LauncherBackupStore(copied,Assets(root)).Read(packageId);}catch(Exception error) when(error is IOException or System.Text.Json.JsonException or UnauthorizedAccessException){return false;}}
        }
        return true;
    }
    internal sealed record CompletedSafety(int FormatVersion,Guid Id,string Binding,string SnapshotHash,string TargetHash);
    internal void CompleteSafety(Guid id,string targetHash)
    {
        var snapshot=LauncherRecoverySafety.Read(root,id,binding);using var directory=new LauncherSafeDirectory(LauncherRecoverySafety.Location(root,id),false);
        var bytes=Encode(new CompletedSafety(2,id,binding,Hash(directory.Read("snapshot.json",32L*1024*1024)),targetHash));LauncherRecoveryCodec.Write(directory,"basis-complete.json",bytes);
    }
    private IEnumerable<FileProof> CompletedSafetyFiles()
    {
        string path=Path.Combine(root,LauncherRecoverySafety.Folder);if(!Directory.Exists(path))return [];using var directory=new LauncherSafeDirectory(path,false);var files=new List<FileProof>();
        foreach(var name in directory.Directories())
        {
            if(!Guid.TryParseExact(name,"N",out var id))continue;using var child=new LauncherSafeDirectory(Path.Combine(path,name),false);if(!child.Exists("basis-complete.json"))continue;
            var done=Decode<CompletedSafety>(child.Read("basis-complete.json",16*1024));if(done.FormatVersion!=2||done.Id!=id||done.Binding!=binding||done.SnapshotHash!=Hash(child.Read("snapshot.json",32L*1024*1024))||done.TargetHash.Length!=64)throw Error();var snapshot=LauncherRecoverySafety.Read(root,id,binding);if(!KnownSafety(id,snapshot))continue;
            foreach(var file in LauncherRecoverySafety.Inventory(Path.Combine(path,name)))files.Add(new(Path.Combine(LauncherRecoverySafety.Folder,name,file.Path),file.Length,file.Hash));
        }
        return files;
    }
    private IEnumerable<string> Ancestors(string path)
    {while(path!=root&&path!=Home){yield return path;path=Path.GetDirectoryName(path)!;}}
    internal void Rotate(ILauncherDocumentStore store,LauncherRepositoryState state,IReadOnlyList<LauncherRecoveryJournal.Evidence> evidence,LauncherResourceProof? leases=null)
    {
        Validate(state,evidence,false);var old=Current();var packages=Catalog(evidence);var release=CompletedSafetyFiles().ToList();
        if(Directory.Exists(ActiveDirectory))using(var directory=new LauncherSafeDirectory(ActiveDirectory,false))foreach(var name in directory.Files()){var data=directory.Read(name,16*1024);release.Add(new(Path.Combine(Folder,Path.GetFileName(ActiveDirectory),name),data.LongLength,Hash(data)));}
        if(old.Reserve!=old.Id){Read(old.Reserve,old.ReserveHash);using var directory=new LauncherSafeDirectory(Generation(old.Reserve),false);foreach(var name in directory.Files()){var data=directory.Read(name,64L*1024*1024);release.Add(new(Path.Combine(Folder,old.Reserve.ToString("N"),name),data.LongLength,Hash(data)));}}
        Prepare(store,state,old,packages,release.ToArray(),false);
        // Only a fixture can reach the new backend in this development phase.
        FinishPublication(store,true,leases);
    }
}
