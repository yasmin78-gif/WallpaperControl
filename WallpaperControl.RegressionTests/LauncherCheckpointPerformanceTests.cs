extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Diagnostics;
using System.Text.Json;
internal static partial class LauncherCheckpointTests
{
    private static (int Files,int Directories,long Bytes) Inventory(string path)
    {int files=0,dirs=0;long bytes=0;void Walk(string current){using var directory=new App.LauncherSafeDirectory(current,false);foreach(var name in directory.Files()){files++;bytes=checked(bytes+directory.Length(name));}foreach(var name in directory.Directories()){dirs++;Walk(Path.Combine(current,name));}}Walk(path);return(files,dirs,bytes);}
    internal static void Performance(Action<bool,string> check,bool finalSmoke=false)
    {
        var rows=new List<object>();var timings=new List<object>();
        foreach(int size in new[]{20,100,500,1000})
        {
            using var f=new LauncherRecoveryTests.Profile();using(var repository=f.Repository())check(repository.Commit(repository.Load().Version!,d=>{d.Widgets[0].Root.Items=Enumerable.Range(0,size).Select(i=>(App.LauncherItem)new App.SingleLauncherItem{Id=Guid.NewGuid(),Name="Synthetic "+i,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+i}}).ToList();return App.LauncherOperationDecision.Applied;}).Confirmed,"Synthetic performance profile seeded without real targets");
            App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);
            for(int warmup=0;warmup<21;warmup++)if(!f.Change("Warmup "+warmup.ToString("D4")).Confirmed)throw new IOException("Normal-pool warmup failed");new App.LauncherRecoveryBasis(f.Root,f.Binding).Rotate(f.Store,App.LauncherRepositoryState.Decode(f.Store.Read()),new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true).ReadEvidence());
            for(int cycle=1;cycle<=(finalSmoke?10:1000);cycle++)
            {
                long peak=0;double ready=0,releaseStart=-1;var watch=new Stopwatch();var engine=new App.LauncherRecoveryBasis(f.Root,f.Binding,p=>{if(p=="BasisIndependentlyVerified"){ready=watch.Elapsed.TotalMilliseconds;peak=Math.Max(peak,Inventory(f.Root).Bytes);}if(p=="BasisBeforeRelease"&&releaseStart<0)releaseStart=watch.Elapsed.TotalMilliseconds;});var journal=new App.LauncherRecoveryJournal(f.Root,f.Binding,allowNativeLineage:true);
                watch.Start();engine.Rotate(f.Store,App.LauncherRepositoryState.Decode(f.Store.Read()),journal.ReadEvidence());watch.Stop();double checkpoint=watch.Elapsed.TotalMilliseconds;
                if(cycle is not (1 or 10 or 100 or 1000))continue;var inventory=Inventory(f.Root);watch.Restart();bool starts=f.Starts();watch.Stop();double startup=watch.Elapsed.TotalMilliseconds;watch.Restart();bool healthy=f.Service().Diagnose().Healthy;watch.Stop();double diagnose=watch.Elapsed.TotalMilliseconds;
                rows.Add(new{Size=size,Cycle=cycle,Storage=engine.MeasureStorage(),inventory.Files,inventory.Directories,inventory.Bytes,PeakBytes=peak,TemporaryExtraBytes=peak-inventory.Bytes,CheckpointAndReleaseMs=checkpoint,CheckpointReadyMs=ready,ReleaseMs=releaseStart<0?0:checkpoint-releaseStart,StartValidationMs=startup,DiagnosisMs=diagnose});check(starts&&healthy,"Bounded healthy checkpoint sample "+size+" entries / "+cycle+" cycles");Console.WriteLine("MEASURE "+JsonSerializer.Serialize(rows.Last()));
            }
            foreach(string name in new[]{"RegularContextInitialization","CommitWithBackup"})
            {
                var values=new List<double>();for(int repeat=0;repeat<3;repeat++){var timer=Stopwatch.StartNew();if(name=="RegularContextInitialization"){using var context=App.LauncherAggregateContext.CreateRegularFixture(f.Key,f.Root,"de",_=>false);if(context.InitializeAsync().GetAwaiter().GetResult().Status!=App.LauncherLoadStatus.Valid)throw new IOException("Context failed");context.StopAsync().GetAwaiter().GetResult();}else if(!f.Change("Timing "+repeat).Confirmed)throw new IOException("Commit failed");values.Add(timer.Elapsed.TotalMilliseconds);}timings.Add(new{Name=name,Size=size,Repeats=3,Milliseconds=values,MedianMs=values.Order().ElementAt(1),MaximumMs=values.Max()});
            }
        }
        string output=Path.Combine("docs","validation","quicklauncher-07c2b");Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,finalSmoke?"measurements-current-smoke.json":"measurements.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,FinalSmokeOnly=finalSmoke,Cycles=finalSmoke?10:1000,Implementation="separate-document-raw-with-legacy-fence",WarmupCommits=21,NormalBackupPool=20,AssemblySHA256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(typeof(App.LauncherRecoveryBasis).Assembly.Location))),Runtime=Environment.Version.ToString(),OS=Environment.OSVersion.ToString(),Samples=rows,Timings=timings},new JsonSerializerOptions{WriteIndented=true}));
    }
}
