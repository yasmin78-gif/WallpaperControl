extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Text.Json;
internal static class LauncherTransitionPreparationTests
{
    private sealed class PermitFile:IDisposable
    {
        internal readonly string PathName;
        internal PermitFile(LauncherRecoveryTests.Profile f,App.LauncherRecoveryTransitionApproval value){App.LauncherAggregateContext.ValidateIsolation(f.Key,f.Root);PathName=App.LauncherRecoveryTransitionApproval.Location(f.Identity);File.WriteAllBytes(PathName,App.LauncherRecoveryCodec.Encode(value));}
        public void Dispose(){File.Delete(PathName);}
    }
    private static App.LauncherRecoveryTransitionApproval Approval(LauncherRecoveryTests.Profile f,bool approved=true)
    {var plan=App.LauncherRecoveryBasis.PreviewTransition(f.Identity,f.Store,f.Legacy);return new(1,App.LauncherRecoveryTransitionApproval.RequiredPurpose,approved,approved,App.LauncherRecoveryTransitionApproval.Confirmation,f.Identity,plan.Binding,plan.SourceHash,plan.LegacyHash,plan.InventoryHash,new string('A',64),[App.LauncherRecoveryTransitionApproval.BuildHash]);}
    private static bool Refuses(Action action){try{action();return false;}catch(IOException){return true;}}
    internal static void Run(Action<bool,string> check)
    {
        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Known preview");string raw=f.Store.Read()!.Raw;string inventory=App.LauncherRecoveryTransitionApproval.InventorySignature(f.Root);var plan=App.LauncherRecoveryBasis.PreviewTransition(f.Identity,f.Store,f.Legacy);
            check(plan.SourceHash==f.Store.Read()!.Hash&&plan.JournalTransactions>0&&plan.ExistingReleaseFiles.Length>0&&f.Store.Read()!.Raw==raw&&App.LauncherRecoveryTransitionApproval.InventorySignature(f.Root)==inventory,"Transition preview is fully read-only and accounts for known old evidence");
            App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>throw new Exception("No migration"),()=>throw new Exception("No permit, no prompt"));check(!App.LauncherRecoveryBasis.Exists(f.Root),"Regular startup without a separate approval never converts or prompts");
            using var permit=new PermitFile(f,Approval(f,false));App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>false,()=>throw new Exception("Unarmed draft must not prompt"));check(!App.LauncherRecoveryBasis.Exists(f.Root),"Unarmed approval draft cannot cause productive-style transition");
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            using var permit=new PermitFile(f,Approval(f));File.WriteAllText(permit.PathName,"{invalid");string raw=f.Store.Read()!.Raw;
            check(Refuses(()=>App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>false,()=>true))&&!App.LauncherRecoveryBasis.Exists(f.Root)&&f.Store.Read()!.Raw==raw,"Malformed one-time approval reports review-required without changing the profile");
        }
        foreach(bool migrated in new[]{false,true})
        {
            using var f=new LauncherRecoveryTests.Profile(migrated);f.Change("Approved source");string raw=f.Store.Read()!.Raw;string inventory=App.LauncherRecoveryTransitionApproval.InventorySignature(f.Root);using var permit=new PermitFile(f,Approval(f));
            bool canceled=false;try{App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>false,()=>false);}catch(OperationCanceledException){canceled=true;}check(canceled&&!App.LauncherRecoveryBasis.Exists(f.Root)&&f.Store.Read()!.Raw==raw&&App.LauncherRecoveryTransitionApproval.InventorySignature(f.Root)==inventory,"Declining the one-time startup dialog preserves every original source byte");
            int prompts=0;App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>throw new Exception("No remigration"),()=>{prompts++;return true;});check(prompts==1&&f.Starts()&&f.Store.Read()!.Raw==raw&&File.Exists(System.IO.Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,App.LauncherRecoveryTransitionConsent.FileName)),"Approved regular startup publishes bound consent and exact native/migrated data");
            string receipt=System.IO.Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,App.LauncherRecoveryTransitionConsent.FileName);var receiptBytes=File.ReadAllBytes(receipt);File.Delete(receipt);check(!f.Starts(),"Approved head cannot silently lose its bound consent receipt");File.WriteAllBytes(receipt,receiptBytes);
            var changed=App.LauncherRecoveryCodec.Decode<App.LauncherRecoveryTransitionConsent>(receiptBytes) with{OriginalSourceHash=new string('B',64)};File.WriteAllBytes(receipt,App.LauncherRecoveryCodec.Encode(changed));check(!f.Starts(),"Head hash rejects a different otherwise valid-looking consent receipt");File.WriteAllBytes(receipt,receiptBytes);
            File.Delete(permit.PathName);App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>false,()=>throw new Exception("No repeated prompt"));check(f.Change("Ordinary later write",2).Confirmed&&f.Change("Later rotation",2).Confirmed&&f.Change("After rotation",2).Confirmed&&f.Starts(),"Established consent supports later ordinary starts and rotations without an activation file");
        }
        foreach(string mutation in new[]{"source","inventory","build","binding","identity"})
        {
            using var f=new LauncherRecoveryTests.Profile();f.Change("Frozen input");var value=Approval(f);if(mutation=="build")value=value with{BuildHashes=[new string('B',64)]};if(mutation=="binding")value=value with{Binding=new string('B',64)};if(mutation=="identity")value=value with{Identity=value.Identity with{Sid="foreign-sid"}};using var permit=new PermitFile(f,value);if(mutation=="source")f.Change("Changed since review");if(mutation=="inventory")File.WriteAllText(System.IO.Path.Combine(f.Root,"unknown-evidence.raw"),"Synthetic new evidence");string raw=f.Store.Read()!.Raw;
            check(Refuses(()=>App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>false,()=>true))&&!App.LauncherRecoveryBasis.Exists(f.Root)&&f.Store.Read()!.Raw==raw,"Changed or foreign transition approval refuses before any profile mutation: "+mutation);
        }
        foreach(string boundary in new[]{"BasisIntentWritten","BasisIndependentlyVerified","BasisPublished:head0.json","BasisBeforeRelease"})
        {
            using var f=new LauncherRecoveryTests.Profile(true);f.Change("Frozen approved transition");string raw=f.Store.Read()!.Raw;using var permit=new PermitFile(f,Approval(f));
            try{App.LauncherRecoveryBasis.TransitionApproved(f.Identity,f.Store,f.Legacy,()=>true,p=>{if(p==boundary)throw new IOException("Isolated approved transition interruption");});new App.LauncherRecoveryBasis(f.Root,f.Binding,p=>{if(p==boundary)throw new IOException("Isolated release interruption");}).FinishPublication(f.Store,true);}catch(IOException){}
            File.Delete(permit.PathName);App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>false,()=>throw new Exception("Do not reconfirm frozen intent"));check(f.Starts()&&f.Store.Read()!.Raw==raw,"Frozen consent resumes approved publication/release without replay at "+boundary);
        }
        foreach(string boundary in new[]{"BasisIntentWritten","BasisPublished:head0.json","BasisAfterRelease"})
        {
            using var f=new LauncherRecoveryTests.Profile(true);f.Change("Approved abrupt process boundary");string raw=f.Store.Read()!.Raw;using var permit=new PermitFile(f,Approval(f));
            var start=new System.Diagnostics.ProcessStartInfo("dotnet"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};foreach(string argument in new[]{typeof(LauncherTransitionPreparationTests).Assembly.Location,"--launcher-transition-child",f.Root,f.Key,boundary})start.ArgumentList.Add(argument);using var process=System.Diagnostics.Process.Start(start)!;process.WaitForExit();check(process.ExitCode==73,"Actual isolated approved-transition process stops without finally at "+boundary);
            File.Delete(permit.PathName);App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>throw new Exception("No migration"),()=>throw new Exception("Frozen consent already confirmed"));check(f.Starts()&&f.Store.Read()!.Raw==raw,"Normal startup resumes approved abrupt process outcome without an external approval file at "+boundary);
        }
        using(var f=new LauncherRecoveryTests.Profile())
        {
            f.Change("Wrapper protection");Guid snapshot=App.LauncherRecoverySafety.Capture(f.Root,f.Binding,f.Store.Read());string unknown=System.IO.Path.Combine(App.LauncherRecoverySafety.Location(f.Root,snapshot),"unknown-wrapper.raw");File.WriteAllText(unknown,"Synthetic unknown wrapper evidence");var plan=App.LauncherRecoveryBasis.PreviewTransition(f.Identity,f.Store,f.Legacy);check(!plan.ExistingReleaseFiles.Any(p=>p.Path.Contains(snapshot.ToString("N"))),"Preview protects snapshots containing unproven wrapper files");using var permit=new PermitFile(f,Approval(f));App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>false,()=>true);check(File.ReadAllText(unknown)=="Synthetic unknown wrapper evidence"&&f.Starts(),"Unknown snapshot wrapper bytes are never released after approved transition");
        }
    }
    internal static int Child(string root,string key,string boundary)
    {
        App.LauncherAggregateContext.ValidateIsolation(key,root);var store=new App.LauncherRegistryDocumentStore(key);var legacy=new App.LauncherRegistryLegacySource(key);var identity=new App.LauncherStartupIdentity("fixture-sid",root,root,key);
        void Point(string value){if(value==boundary)Environment.Exit(73);}
        App.LauncherRecoveryBasis.TransitionApproved(identity,store,legacy,()=>true,Point);var assets=new App.LauncherManagedAssets(System.IO.Path.Combine(root,"Shortcuts"),System.IO.Path.Combine(root,"Icons"));string binding=App.LauncherRecoveryOrigin.Read(identity,legacy.Read(),assets).Binding(root);new App.LauncherRecoveryBasis(root,binding,Point).FinishPublication(store,true);return 0;
    }
    internal static void Comparable(string shapePath,Action<bool,string> check)
    {
        using var shape=JsonDocument.Parse(File.ReadAllBytes(shapePath));var input=shape.RootElement;using var f=new LauncherRecoveryTests.Profile(input.GetProperty("Migrated").GetBoolean());var singles=new List<App.SingleLauncherItem>();int serial=0;
        App.LauncherItem Item(JsonElement node)
        {
            App.LauncherItem item=node.GetProperty("Kind").GetString() switch
            {
                "folder"=>new App.FolderLauncherItem{Content=new(){Items=node.GetProperty("Children").EnumerateArray().Select(Item).ToList()}},
                "single"=>new App.SingleLauncherItem{LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/synthetic"}},
                "multi"=>new App.MultiLauncherItem{Jobs=Enumerable.Range(0,node.GetProperty("Jobs").GetInt32()).Select(_=>new App.LauncherLaunchJob{Id=Guid.NewGuid(),Name="Synthetic job",LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/job"}}).ToList()},
                _=>throw new IOException("Unsupported sanitized shape")
            };
            item.Id=Guid.NewGuid();item.Name="Synthetic item "+serial++;if(item is App.SingleLauncherItem single)singles.Add(single);return item;
        }
        var widgets=input.GetProperty("WidgetTrees").EnumerateArray().Select((tree,index)=>new App.LauncherWidgetSettings{Id=Guid.NewGuid(),Name="Synthetic widget "+index,Enabled=true,Locked=index%2==1,Geometry=new(){X=120+index*100,Y=180+index*100},Presentation=new(){ShowTitle=index%2==0,ShowNames=index%2==0,LegacyLayout=false},Root=new(){Items=tree.EnumerateArray().Select(Item).ToList()}}).ToList();
        Directory.CreateDirectory(System.IO.Path.Combine(f.Root,"Shortcuts"));Directory.CreateDirectory(System.IO.Path.Combine(f.Root,"Icons"));
        int shortcuts=Math.Min(11,singles.Count-1);dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")!)!;
        for(int n=0;n<shortcuts;n++){string path=System.IO.Path.Combine(f.Root,"Shortcuts",Guid.NewGuid().ToString("N")+".lnk");dynamic link=shell.CreateShortcut(path);link.TargetPath=System.IO.Path.Combine(f.Root,"synthetic-not-existing.exe");link.Arguments="--synthetic";link.Save();singles[n].LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.ShellShortcut,Target=path,ManagedShortcut=true};System.Runtime.InteropServices.Marshal.FinalReleaseComObject(link);}System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
        string icon=System.IO.Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");using(var bitmap=new System.Drawing.Bitmap(2,2))bitmap.Save(icon,System.Drawing.Imaging.ImageFormat.Png);singles.Last().LaunchTarget.Favicon=icon;singles.Last().LaunchTarget.FaviconFor=singles.Last().LaunchTarget.Target;
        using(var repository=f.Repository())if(!repository.Commit(repository.Load().Version!,d=>{d.Widgets=widgets;return App.LauncherOperationDecision.Applied;}).Confirmed)throw new IOException("Synthetic shape seed failed");
        for(int n=1;n<input.GetProperty("JournalTransactions").GetInt32();n++)if(!f.Change("Synthetic confirmed revision "+n).Confirmed)throw new IOException("Comparable journal seed failed");
        using(var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(f.Key))key.SetValue("OtherWidgetCanary",new byte[]{0,1,2,255},Microsoft.Win32.RegistryValueKind.Binary);
        var plan=App.LauncherRecoveryBasis.PreviewTransition(f.Identity,f.Store,f.Legacy);string raw=f.Store.Read()!.Raw;var before=App.LauncherRecoverySafety.Inventory(f.Root).Where(p=>p.Path.StartsWith("Icons")||p.Path.StartsWith("Shortcuts")).ToArray();using var permit=new PermitFile(f,Approval(f));var timer=System.Diagnostics.Stopwatch.StartNew();App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>throw new Exception("No migration"),()=>true);double transition=timer.Elapsed.TotalMilliseconds;
        check(plan.JournalTransactions==input.GetProperty("JournalTransactions").GetInt32()&&plan.Counts.Widgets==widgets.Count&&plan.Counts.Singles==singles.Count,"Comparable sanitized widgets, nested items, resources and full old journal seeded");
        check(f.Store.Read()!.Raw==raw&&f.Starts()&&App.LauncherRecoverySafety.Signature(before)==App.LauncherRecoverySafety.Signature(App.LauncherRecoverySafety.Inventory(f.Root).Where(p=>p.Path.StartsWith("Icons")||p.Path.StartsWith("Shortcuts"))),"Comparable approved startup preserves exact IDs, revision, presentation, positions and resource bytes");
        using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(f.Key))check(((byte[])key!.GetValue("OtherWidgetCanary")!).SequenceEqual(new byte[]{0,1,2,255}),"Unrelated synthetic widget registry values remain byte-exact");
        var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);var first=engine.MeasureStorage();var rotationTimes=new List<double>();for(int n=0;n<10;n++){timer.Restart();engine.Rotate(f.Store,App.LauncherRepositoryState.Decode(f.Store.Read()),new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true).ReadEvidence());rotationTimes.Add(timer.Elapsed.TotalMilliseconds);}var last=engine.MeasureStorage();
        check(first.Files==last.Files&&first.Directories==last.Directories&&f.Store.Read()!.Raw==raw&&f.Starts(),"Approved consent and protected history do not create growing normal metadata over ten routine checkpoints");
        string output="docs/validation/quicklauncher-07c2c";Directory.CreateDirectory(output);File.WriteAllText(System.IO.Path.Combine(output,"comparable-transition.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,AssemblySHA256=App.LauncherRecoveryTransitionApproval.BuildHash,Counts=plan.Counts,JournalTransactions=plan.JournalTransactions,ManagedReferences=shortcuts+1,NormalBackups=plan.NormalBackups,TransitionMs=transition,CheckpointMilliseconds=rotationTimes,BeforeCheckpoints=first,AfterCheckpoints=last,RawAndResourcesExact=true,OtherWidgetCanaryExact=true},new JsonSerializerOptions{WriteIndented=true}));
    }

}
