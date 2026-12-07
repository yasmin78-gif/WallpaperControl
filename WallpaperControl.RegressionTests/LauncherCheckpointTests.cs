extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
internal static partial class LauncherCheckpointTests
{
    internal static int Child(string root,string key,string point)
    {
        App.LauncherAggregateContext.ValidateIsolation(key,root);var store=new App.LauncherRegistryDocumentStore(key);var legacy=new App.LauncherRegistryLegacySource(key);var identity=new App.LauncherStartupIdentity("fixture-sid",root,root,key);
        App.LauncherRecoveryBasis.Transition(identity,store,legacy,()=>true,p=>{if(p==point)Environment.Exit(73);});
        var assets=new App.LauncherManagedAssets(Path.Combine(root,"Shortcuts"),Path.Combine(root,"Icons"));var origin=App.LauncherRecoveryOrigin.Read(identity,legacy.Read(),assets);new App.LauncherRecoveryBasis(root,origin.Binding(root),p=>{if(p==point)Environment.Exit(73);}).FinishPublication(store,true);return 0;
    }
    internal static void Compatibility(Action<bool,string> check,string oldAssembly,bool approvedStartup=false)
    {
        using var f=new LauncherRecoveryTests.Profile(true);string input=Path.Combine(f.Root,"compatibility.json");File.WriteAllText(input,System.Text.Json.JsonSerializer.Serialize(new{f.Root,Raw=f.Store.Read()!.Raw,Legacy=f.Legacy.Read()!.Raw,Approval=f.Origin.Session.Approval}));
        int Probe(){var start=new System.Diagnostics.ProcessStartInfo("dotnet"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};start.ArgumentList.Add(Path.GetFullPath("tools/RecoveryCompatibilityProbe/bin/Release/net10.0-windows10.0.17763.0/RecoveryCompatibilityProbe.dll"));start.ArgumentList.Add(Path.GetFullPath(oldAssembly));start.ArgumentList.Add(input);using var process=System.Diagnostics.Process.Start(start)!;var outputTask=process.StandardOutput.ReadToEndAsync();var errorTask=process.StandardError.ReadToEndAsync();if(!process.WaitForExit(60000)){process.Kill();process.WaitForExit();throw new TimeoutException("Isolated compatibility validator");}string output=outputTask.GetAwaiter().GetResult();string error=errorTask.GetAwaiter().GetResult();if(process.ExitCode is not (0 or 3))throw new Exception("Compatibility probe failed: "+error);Console.WriteLine(output.Trim());return process.ExitCode;}
        check(Probe()==0,"Actual old executable accepts the healthy synthetic pre-transition profile");var rawInput=File.ReadAllText(input);var format1=System.Text.Json.Nodes.JsonNode.Parse(rawInput)!;format1["Approval"]!["FormatVersion"]=1;format1["Approval"]!["WidgetIds"]=System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(App.LauncherRepositoryState.Decode(f.Store.Read()).GetDocument()!.Widgets.Select(w=>w.Id)));File.WriteAllText(input,format1.ToJsonString());check(Probe()==0,"Actual old Format-1 validator accepts its healthy unmoved synthetic origin");File.WriteAllText(input,rawInput);
        string? approvalPath=null;
        try
        {
        if(approvedStartup)
        {
            var plan=App.LauncherRecoveryBasis.PreviewTransition(f.Identity,f.Store,f.Legacy);var approval=new App.LauncherRecoveryTransitionApproval(1,App.LauncherRecoveryTransitionApproval.RequiredPurpose,true,true,App.LauncherRecoveryTransitionApproval.Confirmation,f.Identity,plan.Binding,plan.SourceHash,plan.LegacyHash,plan.InventoryHash,new string('A',64),[App.LauncherRecoveryTransitionApproval.BuildHash]);approvalPath=App.LauncherRecoveryTransitionApproval.Location(f.Identity);File.WriteAllBytes(approvalPath,App.LauncherRecoveryCodec.Encode(approval));App.LauncherRecoveryBasis.TransitionApproved(f.Identity,f.Store,f.Legacy,()=>true);
        }
        else App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);check(Probe()==3,"Actual old executable refuses the new catalog before destructive evidence release");new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);check(Probe()==3,"Actual old executable remains blocked after old journal release");File.WriteAllText(input,format1.ToJsonString());check(Probe()==3,"Permanent legacy fence also blocks actual old Format-1 activation after release");
        }finally{if(approvalPath!=null)File.Delete(approvalPath);}

    }
    internal static void FullBudget(Action<bool,string> check)
    {
        using var f=new LauncherRecoveryTests.Profile();f.Change("Budget seed");var state=App.LauncherRepositoryState.Decode(f.Store.Read());var copy=state.GetDocument()!;copy.Revision++;copy.Widgets[0].Name="Not applied";var candidate=new App.LauncherStoredValue(App.LauncherDocumentJson.Write(copy));var backups=new App.LauncherBackupStore(Path.Combine(f.Root,"Backups"),f.Assets);Guid id=backups.Create(state.Stored!);var old=new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true);old.Complete(old.Begin(state,candidate,id,false),false,state.Stored!);
        App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);engine.FinishPublication(f.Store,true);var journal=new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true);long initial=engine.Current().Sequence;var measurements=new List<object>();
        for(int cycle=1;cycle<=2;cycle++)
        {
            for(int n=0;n<4096;n++){var intent=journal.Begin(state,candidate,id,false);journal.Complete(intent,false,state.Stored!);}
            check(journal.Inspect(state).Count==4096,"4096 actual persisted OldConfirmed transactions validate with equal-revision backup");var before=engine.MeasureStorage();var timer=System.Diagnostics.Stopwatch.StartNew();if(!f.Starts())throw new IOException("Full budget startup failed");double startMs=timer.Elapsed.TotalMilliseconds;timer.Restart();if(!f.Service().Diagnose().Healthy)throw new IOException("Full budget diagnosis failed");double diagnoseMs=timer.Elapsed.TotalMilliseconds;timer.Restart();journal.RequireWritable(state,f.Store);double rotateMs=timer.Elapsed.TotalMilliseconds;measurements.Add(new{Cycle=cycle,Transactions=4096,Before=before,After=engine.MeasureStorage(),StartValidationMs=startMs,DiagnosisMs=diagnoseMs,CheckpointAndReleaseMs=rotateMs});check(engine.Current().Sequence==initial+cycle&&journal.Inspect(state).Count==0&&f.Store.Read()==state.Stored&&f.Starts(),"Production budget creates full independent checkpoint "+cycle+" without changing data/revision");
        }
        string output=Path.Combine("docs","validation","quicklauncher-07c2b");Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"production-budget.json"),System.Text.Json.JsonSerializer.Serialize(new{SyntheticOnly=true,Outcome="OldConfirmed",Samples=measurements},new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
    }
    internal static void Continuations(Action<bool,string> check)
    {
        foreach(bool migrated in new[]{false,true})foreach(string boundary in new[]{"RecoveryPrepared","BeforeReadback"})
        {
            using var f=new LauncherRecoveryTests.Profile(migrated);f.Change("Continuation seed");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);
            f.Change("Interrupted exact outcome",point:p=>{if(p==boundary)throw new IOException("Isolated incomplete structure transaction");});string current=f.Store.Read()!.Raw;
            var service=f.Service();var diagnosis=service.Diagnose();check(diagnosis.ContinueKind==(boundary=="RecoveryPrepared"?"CompleteOld":"CompleteNew")&&!diagnosis.Healthy,"New basis offers exact old/new continuation with deferred prior evidence release");
            check(service.Execute(diagnosis).Confirmed&&f.Store.Read()!.Raw==current&&f.Starts(),"Exact continuation preserves observed raw data and completes deferred release without replay");
        }
    }
    internal static void Run(Action<bool,string> check)
    {
        Continuations(check);
        Faults(check);
        foreach(bool migrated in new[]{false,true})
        {
            using var f=new LauncherRecoveryTests.Profile(migrated);f.Change("Before transition");string raw=f.Store.Read()!.Raw;string originalEvidence=Directory.GetFiles(Path.Combine(f.Root,"Recovery"),"*.intent.json").First();
            try{App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>false);}catch(OperationCanceledException){}
            check(!App.LauncherRecoveryBasis.Exists(f.Root)&&f.Store.Read()!.Raw==raw,"Declined independent checkpoint transition changes nothing");
            App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);
            var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding);var head=engine.Current();
            check(head.Id!=head.Reserve&&f.Store.Read()!.Raw==raw&&f.Starts(),"Two full independent generations preserve exact native/migrated document and regular start");
            bool blocked=false;try{engine.FinishPublication(f.Store,false);}catch(IOException){blocked=true;}
            check(blocked&&File.Exists(originalEvidence),"Unproven downgrade gate cannot release old evidence");
            engine.FinishPublication(f.Store,true);
            check(!File.Exists(originalEvidence)&&f.Starts()&&f.Change("After basis").Confirmed&&f.Starts(),"Central writer and regular startup use independent basis without old journal evidence");
        }
        foreach(bool migrated in new[]{false,true})
        {
            using var f=new LauncherRecoveryTests.Profile(migrated);f.Change("Seed");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);
            for(int n=0;n<12;n++)check(f.Change("Rotation "+n,2).Confirmed&&f.Starts(),"Bounded checkpoint rotation preserves normal writer and restart");
            check(Directory.GetDirectories(Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder)).Count(p=>Guid.TryParseExact(Path.GetFileName(p),"N",out _))==2,"Only two complete basis generations remain after repeated rotations");
        }
        foreach(bool migrated in new[]{false,true})
        {
            using var f=new LauncherRecoveryTests.Profile(migrated);f.Change("Seed");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);f.Change("After checkpoint");f.Store.Write("{broken");var service=f.Service();var diagnosis=service.Diagnose();check(diagnosis.CanRestore&&diagnosis.Backups.Count>0,"New recovery basis offers independently attested backups after corrupt current data");check(service.Execute(diagnosis,diagnosis.Backups.First().Id).Confirmed&&f.Starts(),"Explicit basis restore creates a monotonic independent checkpoint without old journal replay");
        }
        foreach(string point in new[]{"BasisIntentWritten","BasisPayloadWritten","BasisCandidateWritten","BasisIndependentlyVerified","BasisPublished:head0.json","BasisPublished:head1.json","BasisConfirmed","BasisBeforeRelease","BasisAfterRelease","BasisReleaseCompleted"})
        {
            using var f=new LauncherRecoveryTests.Profile();f.Change("Process interruption");if(point=="BasisPayloadWritten"){string path=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");Directory.CreateDirectory(Path.GetDirectoryName(path)!);using(var bitmap=new System.Drawing.Bitmap(2,2))bitmap.Save(path,System.Drawing.Imaging.ImageFormat.Png);using var repo=f.Repository();if(!repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Root.Items.Add(new App.SingleLauncherItem{Id=Guid.NewGuid(),Name="Payload",CustomIcon=path,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"}});return App.LauncherOperationDecision.Applied;}).Confirmed)throw new IOException();}string before=f.Store.Read()!.Raw;var start=new System.Diagnostics.ProcessStartInfo("dotnet"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};foreach(string argument in new[]{typeof(LauncherCheckpointTests).Assembly.Location,"--launcher-checkpoint-child",f.Root,f.Key,point})start.ArgumentList.Add(argument);using var process=System.Diagnostics.Process.Start(start)!;process.WaitForExit();check(process.ExitCode==73,"Real isolated child terminates abruptly at "+point);
            Guid? frozenGeneration=null;if(point=="BasisPublished:head0.json"){frozenGeneration=App.LauncherRecoveryCodec.Decode<App.LauncherRecoveryBasis.Head>(File.ReadAllBytes(Path.Combine(f.Root,App.LauncherRecoveryBasis.Folder,"head0.json"))).Id;start.ArgumentList[start.ArgumentList.Count-1]="BasisConfirmed";using var second=System.Diagnostics.Process.Start(start)!;second.WaitForExit();check(second.ExitCode==73,"Second abrupt process termination retains same frozen checkpoint generation");}
            App.LauncherRegularStartup.Prepare(f.Identity,f.Store,f.Legacy,"de",_=>throw new Exception("No remigration"));if(frozenGeneration is {} expectedGeneration)check(new App.LauncherRecoveryBasis(f.Root,f.Binding).Current().Id==expectedGeneration,"Repeated publication interruption never recalculates target generation");check(f.Starts()&&f.Store.Read()!.Raw==before,"Normal isolated startup resumes metadata publication/release without replay at "+point);
        }
        foreach(string point in new[]{"BasisRecoveryPrepared","RecoveryActionBeforeWrite","RecoveryActionAfterWrite","RecoveryActionReadback","BasisRecoveryConfirmed"})
        {
            using var f=new LauncherRecoveryTests.Profile();f.Change("Seed");App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);f.Change("Changed");f.Store.Write("{broken");var service=f.Service(p=>{if(p==point)throw new IOException("Interrupted basis restore");});var diagnosis=service.Diagnose();try{service.Execute(diagnosis,diagnosis.Backups.First().Id);}catch(IOException){}
            var retry=f.Service();var pending=retry.Diagnose();check((pending.Healthy||pending.PendingAction!=null&&retry.Execute(pending).Confirmed)&&f.Starts(),"Interrupted independent restore either confirms exact completed outcome or resumes frozen target at "+point);
        }
        foreach(string point in new[]{"BasisIntentWritten","BasisCandidateWritten","BasisIndependentlyVerified","BasisPublished:head0.json","BasisPublished:head1.json","BasisPublished:published.json","BasisConfirmed"})
        {
            using var f=new LauncherRecoveryTests.Profile();f.Change("Interrupted synthetic transition");string before=f.Store.Read()!.Raw;
            try{App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true,p=>{if(p==point)throw new IOException("Isolated interruption");});}catch(IOException){}
            App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>throw new Exception("Must not reconfirm or recalculate"));
            check(f.Starts()&&f.Store.Read()!.Raw==before,"Interrupted checkpoint publication resumes frozen basis at "+point);
        }
    }
}
