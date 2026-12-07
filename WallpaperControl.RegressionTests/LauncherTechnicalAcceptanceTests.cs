extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Diagnostics;
using System.Reflection;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static class LauncherTechnicalAcceptanceTests
{
    private static readonly List<object> Measurements=[];
    private static App.SingleLauncherItem Single(int i)=>new(){Id=Guid.NewGuid(),Name="Synthetic "+i,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+i}};
    private static App.MultiLauncherItem Multi()=>new(){Id=Guid.NewGuid(),Name="Synthetic sequence",Jobs=[new(){Id=Guid.NewGuid(),LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"}}]};
    private sealed class OfflineHandler:HttpMessageHandler
    {protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage message,CancellationToken token)=>Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.NotFound){Content=new StringContent("")});}
    internal static void Privacy(Action<bool,string> check)
    {
        using var f=new LauncherRecoveryTests.Profile();using var client=new HttpClient(new OfflineHandler());using var icons=new App.LauncherWebsiteIcons(Path.Combine(f.Root,"Icons"),client);
        Pump(icons.FetchAsync("https://private-synthetic-host.invalid/private-synthetic-token",downloadIcon:false));
        string log=File.ReadAllText(App.AppLogger.LogFilePath);
        check(!log.Contains("private-synthetic-host")&&!log.Contains("private-synthetic-token"),"Actual offline favicon pipeline omits identifying URL host and path from diagnostics");
    }
    internal static void Leak(Action<bool,string> check)
    {
        using var f=Seed();var c=f.Context;c.ConfigureMultiForChecks((_,_)=>Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),(_,_)=>Task.CompletedTask);
        var multi=Multi();f.External(d=>d.Widgets[0].Root.Items.Add(multi));Wait(c.StartMulti(multi.Id).Completion);
        check(c.MultiRunner.Status(multi.Id)?.Results.Count==1,"Existing multistarter retains its last outcome");
        f.External(d=>d.Widgets[0].Root.Items.RemoveAll(i=>i.Id==multi.Id));
        check(c.MultiRunner.Status(multi.Id)==null,"Removed multistarter does not retain unreachable job outcomes");
        var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        c.ConfigureMultiForChecks(async(_,_)=>{entered.TrySetResult();await release.Task;},(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),(_,_)=>Task.CompletedTask);
        multi=Multi();f.External(d=>d.Widgets[0].Root.Items.Add(multi));var run=c.StartMulti(multi.Id);Pump(entered.Task);f.External(d=>d.Widgets[0].Root.Items.RemoveAll(i=>i.Id==multi.Id));release.SetResult();Wait(run.Completion);
        check(c.MultiRunner.Status(multi.Id)==null,"Completion racing with item removal cannot resurrect cached outcomes");
    }
    internal static void Run(Action<bool,string> check)
    {
        check(!typeof(App.MainForm).Assembly.GetCustomAttributes<System.Reflection.AssemblyMetadataAttribute>().Any(a=>a.Key=="MarketingExport"&&a.Value=="true"),"Normal development assembly contains no marketing export marker");
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());Leak(check);Privacy(check);Performance(check);Soak(check);History(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(600000))throw new TimeoutException("Technical acceptance");if(error!=null)throw new Exception("Technical acceptance",error);
        Directory.CreateDirectory("docs/validation/quicklauncher-07c");File.WriteAllText("docs/validation/quicklauncher-07c/measurements.json",JsonSerializer.Serialize(new{SyntheticOnly=true,Runtime=Environment.Version.ToString(),OS=Environment.OSVersion.VersionString,Processors=Environment.ProcessorCount,Architecture=RuntimeInformation.ProcessArchitecture.ToString(),StopwatchFrequency=Stopwatch.Frequency,Measurements},new JsonSerializerOptions{WriteIndented=true}));
    }
    private static void Measure(string name,int size,Action action,int repeats=5)
    {
        var times=new List<double>();for(int i=0;i<repeats;i++){var watch=Stopwatch.StartNew();action();times.Add(watch.Elapsed.TotalMilliseconds);}var sorted=times.Order().ToArray();Measurements.Add(new{Name=name,Size=size,Repeats=repeats,Milliseconds=times,MedianMs=sorted[sorted.Length/2],MaximumMs=times.Max()});
    }
    private static void Performance(Action<bool,string> check)
    {
        foreach(int count in new[]{20,100,500,1000})using(var f=new LauncherRecoveryTests.Profile())
        {
            using(var repo=f.Repository())check(repo.Commit(repo.Load().Version!,d=>{d.Widgets[0].Enabled=true;d.Widgets[0].Root.Items=Enumerable.Range(0,count).Select(i=>(App.LauncherItem)Single(i)).ToList();return App.LauncherOperationDecision.Applied;}).Confirmed,"Synthetic size committed without truncation: "+count);
            string raw=f.Store.Read()!.Raw;Measure("DocumentDecode",count,()=>{if(App.LauncherDocumentJson.Read(raw).Document!.Widgets[0].Root.Items.Count!=count)throw new Exception("Truncation");});
            Measure("RegularStartupValidation",count,()=>{if(!f.Starts())throw new Exception("Restart blocked");});
            Measure("RegularContextInitialization",count,()=>{using var context=App.LauncherAggregateContext.CreateRegularFixture(f.Key,f.Root,"de",_=>false);if(Wait(context.InitializeAsync()).Status!=App.LauncherLoadStatus.Valid)throw new Exception();Pump(context.StopAsync());},3);
            int n=0;Measure("CommitWithBackup",count,()=>{if(!f.Change("Bench "+n++).Confirmed)throw new Exception();},3);
            Measure("RecoveryDiagnosis",count,()=>{if(!f.Service().Diagnose().Healthy)throw new Exception();},3);
            var widget=App.LauncherRepositoryState.Decode(f.Store.Read()).GetDocument()!.Widgets[0];Measure("DeepCopyNewIds",count,()=>{var copy=App.LauncherDocumentJson.Duplicate(widget);if(copy.Id==widget.Id||copy.Root.Items[0].Id==widget.Root.Items[0].Id)throw new Exception();});
            Measure("MoveWithBackup",count,()=>{using var repo=f.Repository();var state=repo.Load();var id=state.GetDocument()!.Widgets[0].Id;var item=state.GetDocument()!.Widgets[0].Root.Items[0].Id;if(!repo.Commit(state.Version!,d=>App.LauncherOperations.Move(d.Widgets[0],id,item,id,count)).Confirmed)throw new Exception();},3);
            check(f.Starts(),"Regular restart after measured structural moves: "+count);
        }
        using(var many=new LauncherRecoveryTests.Profile())
        {
            using(var repo=many.Repository())check(repo.Commit(repo.Load().Version!,d=>{d.Widgets=Enumerable.Range(0,20).Select(w=>new App.LauncherWidgetSettings{Id=Guid.NewGuid(),Name="Synthetic widget "+w,Enabled=true,Root=new(){Items=Enumerable.Range(0,20).Select(i=>(App.LauncherItem)Single(i)).ToList()}}).ToList();var folder=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Depth 1"};d.Widgets[0].Root.Items.Add(folder);for(int depth=2;depth<=10;depth++){var child=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Depth "+depth};folder.Content.Items.Add(child);folder=child;}folder.Content.Items.Add(Single(1000));return App.LauncherOperationDecision.Applied;}).Confirmed,"Twenty independent widgets and ten nested folders survive one structural commit");
            Measure("TwentyWidgetTenLevelStartup",401,()=>{if(!many.Starts())throw new Exception();},3);
            Measure("TwentyWidgetHistoryDiagnosis",401,()=>{if(!many.Service().Diagnose().Healthy)throw new Exception();},3);
            using var context=App.LauncherAggregateContext.CreateRegularFixture(many.Key,many.Root,"de",_=>false);Wait(context.InitializeAsync());
            Measure("TwentyWidgetNativeWindows",401,()=>{var forms=new List<App.LauncherWidgetForm>();try{foreach(var widget in context.Widgets){var form=new App.LauncherWidgetForm(context.ProjectWidget(widget.Id),"de",_=>{},_=>throw new IOException("No legacy writes"),()=>{});forms.Add(form);form.Show();}Application.DoEvents();}finally{foreach(var form in forms){form.Close();form.Dispose();}Application.DoEvents();}},3);
            Pump(context.StopAsync());
        }
        var large=Multi();large.Jobs=Enumerable.Range(0,1000).Select(i=>new App.LauncherLaunchJob{Id=Guid.NewGuid(),Name="Job "+i,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+i}}).ToList();
        var runner=new App.LauncherMultiRunner((_,_)=>Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),(_,_)=>Task.CompletedTask,_=>new EmptyLease());
        Measure("ThousandJobAdapterRun",1000,()=>{if(runner.Start(Guid.Empty,large).Completion.GetAwaiter().GetResult().Results.Count!=1000)throw new Exception();},3);runner.StopAsync().GetAwaiter().GetResult();
        check(runner.ActiveCount==0,"Large ordered sequence uses only test adapters and drains completely");
        using var tree=LauncherPhase03ETests.Nested();using var root=Window(tree);var folder=tree.Context.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().First();
        Measure("MiniOpenClose",1,()=>{Open(root,folder.Id);Invoke(root,"CloseMini");Application.DoEvents();},20);
    }
    private sealed class EmptyLease:IDisposable{public void Dispose(){}}
    [DllImport("user32.dll")] private static extern int GetGuiResources(IntPtr process,int flag);
    private static object Sample(int cycle){using var p=Process.GetCurrentProcess();return new{Cycle=cycle,PrivateBytes=p.PrivateMemorySize64,WorkingSet=p.WorkingSet64,Handles=p.HandleCount,Threads=p.Threads.Count,Gdi=GetGuiResources(p.Handle,0),User=GetGuiResources(p.Handle,1),ManagedBytes=GC.GetTotalMemory(false)};}
    private static void Soak(Action<bool,string> check)
    {
        using var f=Seed();using var root=Window(f);var folder=f.Context.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().First();var samples=new List<object>();
        for(int i=0;i<150;i++){Open(root,folder.Id);Invoke(root,"CloseMini");using(var dialog=new App.LauncherFolderForm(null,f.Context.CreateDraft(),"de",App.SystemWidgetStyle.Glow,true)){dialog.Show(root);dialog.Close();}if(i%25==0){Application.DoEvents();GC.Collect();GC.WaitForPendingFinalizers();samples.Add(Sample(i));}}
        check(f.Starts==0&&f.Context.State.Status==App.LauncherLoadStatus.Valid,"150 mini/editor cancel cycles leave confirmed data usable and start no programs");
        f.Context.ConfigureMultiForChecks((_,_)=>Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),(_,_)=>Task.CompletedTask);
        for(int i=0;i<100;i++){var multi=Multi();f.External(d=>d.Widgets[0].Root.Items.Add(multi));Wait(f.Context.StartMulti(multi.Id).Completion);f.External(d=>d.Widgets[0].Root.Items.RemoveAll(x=>x.Id==multi.Id));if(f.Context.MultiRunner.Status(multi.Id)!=null)throw new Exception("Retained deleted outcomes");}
        check(f.Context.MultiRunner.ActiveCount==0&&Field<System.Collections.IDictionary>(f.Context.MultiRunner,"last").Count==0,"100 create/run/remove cycles drain active jobs and deleted result history");
        Application.DoEvents();GC.Collect();GC.WaitForPendingFinalizers();samples.Add(Sample(250));
        int subscriptions=Field<Delegate>(f.Context,"Changed")?.GetInvocationList().Length??0;
        root.Close();root.Dispose();Pump(f.Context.StopAsync());Application.DoEvents();GC.Collect();GC.WaitForPendingFinalizers();
        int remainingSubscriptions=Field<Delegate>(f.Context,"Changed")?.GetInvocationList().Length??0;
        int leases=Field<System.Collections.IDictionary>(Field<App.LauncherResourceProtection>(f.Context,"protection"),"leases").Count;
        int jobs=Field<HashSet<Task>>(f.Context,"jobs").Count;
        check(root.IsDisposed&&remainingSubscriptions==0&&leases==0&&jobs==0,"Soak shutdown releases window subscriptions, resource leases and tracked tasks");
        samples.Add(Sample(251));Measurements.Add(new{Name="MiniEditorMultiSoak",Cycles=250,SubscriptionsWhileOpen=subscriptions,SubscriptionsAfterClose=remainingSubscriptions,LeasesAfterStop=leases,TrackedTasksAfterStop=jobs,RemainingFixtureFiles=Directory.GetFiles(f.Root,"*",SearchOption.AllDirectories).Length,Samples=samples});
    }
    private static void History(Action<bool,string> check)
    {
        using var f=new LauncherRecoveryTests.Profile();for(int i=0;i<25;i++){var watch=Stopwatch.StartNew();if(!f.Change("History "+i,2).Confirmed)throw new Exception("History seed");double commitMs=watch.Elapsed.TotalMilliseconds;if(i is 0 or 8 or 16 or 24){int files=Directory.GetFiles(f.Root,"*",SearchOption.AllDirectories).Length;long bytes=Directory.GetFiles(f.Root,"*",SearchOption.AllDirectories).Sum(p=>new FileInfo(p).Length);Measurements.Add(new{Name="ArchiveGrowth",Transactions=i+1,SegmentBudget=2,Files=files,Bytes=bytes,CommitIncludingRotationMs=commitMs});Measure("HistoryDiagnosis",i+1,()=>{if(!f.Service().Diagnose().Healthy)throw new Exception();},3);}}
        check(f.Starts(),"Twelve archived small segments preserve normal restart");
    }
}
