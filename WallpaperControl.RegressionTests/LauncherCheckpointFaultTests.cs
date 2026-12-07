extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Text.Json;
internal static partial class LauncherCheckpointTests
{
    private static void Enable(LauncherRecoveryTests.Profile f){f.Change("Seed");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);}
    private static bool Refuses(Action action){try{action();return false;}catch(IOException){return true;}}
    private static void Faults(Action<bool,string> check)
    {
        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Known before deferred release");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);var originalFiles=engine.ReleaseFiles;
            var foreign=App.LauncherRepositoryState.Decode(f.Store.Read()).GetDocument()!;foreign.Revision++;foreign.Widgets[0].Name="Unknown valid-looking write";f.Store.Write(App.LauncherDocumentJson.Write(foreign));string raw=f.Store.Read()!.Raw;
            check(Refuses(()=>engine.FinishPublication(f.Store,true))&&originalFiles.All(p=>File.Exists(Path.Combine(f.Root,p.Path)))&&f.Store.Read()!.Raw==raw,"Deferred release refuses an unknown valid-looking store outcome and preserves every old evidence file");
        }

        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Known journal source");string path=Path.Combine(f.Root,"Recovery-unrecognized");Directory.CreateDirectory(path);string unknown=Path.Combine(path,"segment.json");File.WriteAllText(unknown,"Unknown non-attested evidence");
            App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);
            check(File.ReadAllText(unknown)=="Unknown non-attested evidence"&&f.Starts(),"Transition never releases an unrecognized journal-like directory based on its prefix alone");
        }

        using(var f=new LauncherRecoveryTests.Profile())
        {
            Enable(f);var backups=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets,new(3,1024*1024));var value=f.Store.Read()!;Guid heldPackage=backups.Create(value);backups.Create(value);var protection=new App.LauncherResourceProtection();using var held=protection.HoldPaths([Path.Combine(f.Root,"Backups",heldPackage.ToString("N"),"document.json")]);using var guarded=backups.ProtectResources(protection.Inspect);backups.Create(value);backups.Create(value);check(Directory.Exists(Path.Combine(f.Root,"Backups",heldPackage.ToString("N")))&&Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Length==3,"Normal retention preserves package files referenced by live leases");using var unknown=protection.Hold(null,true);check(Refuses(()=>backups.Create(value))&&Directory.Exists(Path.Combine(f.Root,"Backups",heldPackage.ToString("N"))),"Unknown live resource semantics prevent backup quota deletion");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Known state");string unknown=Path.Combine(f.Root,"unknown-evidence.raw");File.WriteAllText(unknown,"Synthetic unknown data");Guid safety=App.LauncherRecoverySafety.Capture(f.Root,f.Binding,f.Store.Read());File.Delete(unknown);App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);engine.FinishPublication(f.Store,true);check(File.Exists(Path.Combine(App.LauncherRecoverySafety.Location(f.Root,safety),"payload","unknown-evidence.raw"))&&f.Starts(),"Unknown historical safety payload remains protected outside normal checkpoint retention");var usage=engine.MeasureStorage();check(usage.Bytes.GetValueOrDefault("ProtectedSafety")>0&&usage.TotalBytes==Directory.GetFiles(f.Root,"*",SearchOption.AllDirectories).Sum(p=>new FileInfo(p).Length),"Separate storage classes account for all files including protected unknown exceptions");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            Enable(f);string before=f.Store.Read()!.Raw;var backups=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets,checkpoint:p=>{if(p=="BackupPublished")throw new IOException("Interrupted after backup publication");});using(var repository=new App.LauncherRepository(f.Store,backups,f.Assets,recovery:new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true)))check(!repository.Commit(repository.Load().Version!,d=>{d.Widgets[0].Name="Must not run";return App.LauncherOperationDecision.Applied;}).Confirmed&&f.Store.Read()!.Raw==before,"Interrupted backup publication never applies a structure mutation");var service=f.Service();var diagnosis=service.Diagnose();check(!diagnosis.Healthy&&diagnosis.CanRestore&&service.Execute(diagnosis,diagnosis.Backups.OrderByDescending(b=>b.Revision).First().Id).Confirmed&&f.Starts(),"Explicit reviewed recovery attests matching-current prepared backup without replay");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Torn staging");try{App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true,p=>{if(p=="BasisIntentWritten")throw new IOException("Before payload");});}catch(IOException){}string home=Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder);using var envelope=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(home,"publish.json")));using var plan=JsonDocument.Parse(envelope.RootElement.GetProperty("Payload").GetString()!);Guid id=plan.RootElement.GetProperty("Candidate").GetProperty("Id").GetGuid();string generation=Path.Combine(home,id.ToString("N"));Directory.CreateDirectory(generation);var expected=App.LauncherMigrationEncoding.Encode(f.Store.Read()!.Raw);File.WriteAllBytes(Path.Combine(generation,"document.raw"),expected[..(expected.Length/2)]);App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);check(f.Starts()&&File.ReadAllBytes(Path.Combine(generation,"document.raw")).SequenceEqual(expected),"Strict torn prefix of intent-owned unpublished raw payload resumes from frozen source");File.WriteAllBytes(Path.Combine(generation,"document.raw"),expected[..(expected.Length/2)]);check(Refuses(()=>App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true))&&!f.Starts()&&File.ReadAllBytes(Path.Combine(generation,"document.raw")).Length==expected.Length/2,"Published damaged checkpoint is never silently rebuilt as staging");
        }
        using(var f=new LauncherRecoveryTests.Profile(true))
        {
            Enable(f);string original=f.Origin.MigrationPackage!.Stored.Hash;for(int n=0;n<30;n++)if(!f.Change("Retention "+n).Confirmed)throw new IOException("Retention commit failed");var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);var journal=new App.LauncherRecoveryJournal(f.Root,f.Binding);check(engine.Catalog(journal.ReadEvidence()).Count==20&&f.Origin.MigrationPackage!.Stored.Hash==original&&Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Length==21&&f.Starts(),"Normal pool retains twenty packages separately from immutable migration origin");
            using var unknownRepository=f.Repository();var expected=unknownRepository.Load().Version!;string unknown=Path.Combine(f.Root,"Backups","unknown-evidence");Directory.CreateDirectory(unknown);File.WriteAllText(Path.Combine(unknown,"keep.raw"),"Synthetic unknown evidence");string raw=f.Store.Read()!.Raw;check(!unknownRepository.Commit(expected,d=>{d.Widgets[0].Name="Must not write";return App.LauncherOperationDecision.Applied;}).Confirmed&&f.Store.Read()!.Raw==raw&&File.Exists(Path.Combine(unknown,"keep.raw")),"Unknown backup data blocks writes and is never quota-deleted");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            using(var repository=f.Repository())if(!repository.Commit(repository.Load().Version!,d=>{d.AdditionalData=new(){{"futureResource",JsonSerializer.SerializeToElement("unknown")}};return App.LauncherOperationDecision.Applied;}).Confirmed)throw new IOException();string raw=f.Store.Read()!.Raw;check(Refuses(()=>App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true))&&f.Store.Read()!.Raw==raw,"Unknown extension resource semantics prevent evidence release without truncation");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            using(var repository=f.Repository())check(repository.Commit(repository.Load().Version!,d=>{d.Widgets[0].Name=new string('x',5*1024*1024);return App.LauncherOperationDecision.Applied;}).Confirmed,"Valid document larger than former embedded checkpoint limit commits under existing schema budget");string raw=f.Store.Read()!.Raw;App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);engine.FinishPublication(f.Store,true);var head=engine.Current();check(f.Starts()&&engine.Read(head.Id,head.Hash).Value.Raw==raw&&new FileInfo(Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,head.Id.ToString("N"),"basis.json")).Length<64*1024,"Document bytes are separate from bounded metadata without an artificial four-MiB document cap");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Disk-full boundary");string raw=f.Store.Read()!.Raw;try{App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true,p=>{if(p=="BasisIntentWritten")throw new IOException("Synthetic disk-full I/O",unchecked((int)0x80070070));});}catch(IOException){}check(f.Store.Read()!.Raw==raw,"Simulated disk-full publication failure preserves exact source data");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);check(f.Starts(),"Checkpoint resumes from frozen intent after simulated storage failure");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            Enable(f);var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);var head=engine.Current();string raw=f.Store.Read()!.Raw;
            check(Refuses(()=>new App.LauncherRecoveryBasis(f.Root,"foreign-binding").Current()),"Foreign profile binding refuses independent heads");
            File.Delete(Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,"head0.json"));check(!f.Starts()&&f.Store.Read()!.Raw==raw,"Missing current head never silently chooses reserve or resets document");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            Enable(f);var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);var head=engine.Current();string path=Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,"head1.json");File.WriteAllBytes(path,App.LauncherRecoveryCodec.Encode(head with{Id=Guid.NewGuid()}));check(!f.Starts(),"Conflicting head slots remain blocked without a matching publish intent");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Seed");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);string old=Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.intent.json").First();
            var releaseFiles=engine.ReleaseFiles;var locks=new List<FileStream>();try{foreach(var file in releaseFiles)locks.Add(new FileStream(Path.Combine(f.Root,file.Path),FileMode.Open,FileAccess.Read,FileShare.None));check(f.Starts()&&f.Service().Diagnose().Healthy,"Regular validation and diagnosis do not read any inaccessible obsolete source");var service=f.Service();var diagnosis=service.Diagnose();check(diagnosis.Backups.All(b=>diagnosis.CanRestore)&&service.Execute(diagnosis,diagnosis.Backups.First().Id).Confirmed&&f.Starts(),"Attested backup restores with access to every obsolete source refused");}finally{foreach(var locked in locks)locked.Dispose();}
            var protection=new App.LauncherResourceProtection();using(var held=protection.HoldPaths([Path.Combine(f.Root,"Recovery","..","Recovery",Path.GetFileName(old))]))check(Refuses(()=>engine.FinishPublication(f.Store,true,protection.Inspect()))&&File.Exists(old),"Resource lease prevents release of a referenced old evidence file");engine.FinishPublication(f.Store,true,protection.Inspect());check(!File.Exists(old)&&f.Starts(),"Release proceeds only after evidence lease ends");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            Enable(f);var diagnosis=f.Service().Diagnose();var backup=diagnosis.Backups.First();File.WriteAllText(Path.Combine(f.Root,"Backups",backup.Id.ToString("N"),"manifest.json"),"{broken");check(!f.Starts()&&!f.Service().Diagnose().Healthy,"Corrupt attested backup is not silently discarded or accepted");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            string icon=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");Directory.CreateDirectory(Path.GetDirectoryName(icon)!);using(var bitmap=new System.Drawing.Bitmap(2,2))bitmap.Save(icon,System.Drawing.Imaging.ImageFormat.Png);
            using(var repo=f.Repository())check(repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Root.Items.Add(new App.SingleLauncherItem{Id=Guid.NewGuid(),Name="Shared immutable resource",CustomIcon=icon,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/",Favicon=icon}});return App.LauncherOperationDecision.Applied;}).Confirmed,"Shared file with different icon reference kinds seeds normally");
            App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);check(f.Starts()&&File.Exists(icon),"Checkpoint preserves shared immutable icon bytes across reference kinds");f.Change("Resource backup");File.Delete(icon);check(!f.Starts(),"Missing current owned resource blocks normal start");var service=f.Service();var diagnosis=service.Diagnose();check(diagnosis.CanRestore&&service.Execute(diagnosis,diagnosis.Backups.OrderByDescending(b=>b.Revision).First().Id).Confirmed&&f.Starts(),"Independent backup restores missing shared resource without deleted historical sources");
        }
    }
}
