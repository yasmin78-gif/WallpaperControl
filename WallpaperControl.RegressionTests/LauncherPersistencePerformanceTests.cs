extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Diagnostics;
using System.Drawing;
using System.Text.Json;

internal static class LauncherPersistencePerformanceTests
{
    internal static void Measure(string output, Action<bool,string> check,bool startupOnly=false)
    {
        var rows=new List<object>();
        foreach(bool migrated in new[]{false,true})
        {
            using var f=new LauncherRecoveryTests.Profile(migrated);
            Directory.CreateDirectory(Path.Combine(f.Root,"Icons"));
            using(var repo=f.Repository())
                check(repo.Commit(repo.Load().Version!,d=> {
                    d.Widgets[0].Root.Items=Enumerable.Range(0,40).Select(i=> {
                        string path=Path.Combine(f.Root,"Icons",Guid.NewGuid().ToString("N")+".png");
                        File.WriteAllBytes(path,Enumerable.Range(0,4096).Select(n=>(byte)(n+i)).ToArray());
                        return (App.LauncherItem)new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Synthetic "+i,CustomIcon=path,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+i}};
                    }).ToList();return App.LauncherOperationDecision.Applied;
                }).Confirmed,"Isolated 40-item / 160 KiB asset profile seeded");
            for(int i=0;i<20;i++)check(f.Change("Warmup "+i).Confirmed,"Warmup structural commit");
            App.LauncherRecoveryBasis.Transition(f.Identity,f.Store,f.Legacy,()=>true);
            new App.LauncherRecoveryBasis(f.Root,f.Binding).FinishPublication(f.Store,true);
            if(startupOnly)
            {
                string raw=f.Store.Read()!.Raw;
                string signature=App.LauncherRecoverySafety.Signature(App.LauncherRecoverySafety.Inventory(f.Root));
                for(int repeat=0;repeat<3;repeat++)
                {
                    var timer=Stopwatch.StartNew();
                    using var context=App.LauncherAggregateContext.CreateRegularFixture(f.Key,f.Root,"de",_=>false);
                    double prepare=timer.Elapsed.TotalMilliseconds;
                    var loaded=context.InitializeAsync().GetAwaiter().GetResult();
                    double ready=timer.Elapsed.TotalMilliseconds;
                    check(loaded.Status==App.LauncherLoadStatus.Valid,"Regular isolated startup reaches confirmed state");
                    context.StopAsync().GetAwaiter().GetResult();
                    var row=new{Migrated=migrated,Repeat=repeat,PrepareMs=prepare,InitializeMs=ready-prepare,TotalMs=ready};
                    rows.Add(row);Console.WriteLine("MEASURE "+JsonSerializer.Serialize(row));
                }
                check(f.Store.Read()!.Raw==raw&&App.LauncherRecoverySafety.Signature(App.LauncherRecoverySafety.Inventory(f.Root))==signature,"Healthy repeated startups leave fixture document and recovery inventory byte-identical");
                continue;
            }
            using var c=App.LauncherAggregateContext.CreateRegularFixture(f.Key,f.Root,"de",_=>false);
            check(c.InitializeAsync().GetAwaiter().GetResult().Status==App.LauncherLoadStatus.Valid,"Regular isolated context initialized");
            for(int repeat=0;repeat<3;repeat++)
            {
                Guid owner=c.Widgets[0].Id;
                void Time(string name,Func<App.LauncherCommitResult> action)
                {
                    var timer=Stopwatch.StartNew();var result=action();timer.Stop();
                    check(result.Confirmed,name+" confirmed");
                    var row=new {Migrated=migrated,Repeat=repeat,Operation=name,Milliseconds=timer.Elapsed.TotalMilliseconds};
                    rows.Add(row);Console.WriteLine("MEASURE "+JsonSerializer.Serialize(row));
                }
                Time("Add",()=>c.TreeAsync(owner,c.State.Version,w=>{w.Root.Items.Add(new App.SingleLauncherItem{Id=Guid.NewGuid(),Name="Synthetic added",LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/new"}});return App.LauncherOperationDecision.Applied;}).GetAwaiter().GetResult());
                Time("Move",()=>c.MoveTreeAsync(owner,c.State.Version,owner,c.Widgets[0].Root.Items[0].Id,owner,c.Widgets[0].Root.Items.Count).GetAwaiter().GetResult());
                var folder=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Synthetic folder",Content=new()};
                Time("CreateFolder",()=>c.AddFolderAsync(owner,owner,c.State.Version,folder).GetAwaiter().GetResult());
                var ids=c.Widgets[0].Root.Items.OfType<App.SingleLauncherItem>().Take(2).Select(i=>i.Id).ToArray();
                var combined=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Synthetic combined",Content=new()};
                Time("Combine",()=>c.CombineAsync(owner,c.State.Version,owner,ids[0],ids[1],combined).GetAwaiter().GetResult());
                var selected=(App.FolderLauncherItem)c.Widgets[0].Root.Items.Single(i=>i.Id==combined.Id);Guid extracted=Guid.NewGuid();
                Time("FolderToWidget",()=>c.FolderToWidgetAsync(owner,c.State.Version,selected,extracted,new Rectangle(0,0,1920,1080)).GetAwaiter().GetResult());
                var widget=c.Widgets.Single(w=>w.Id==extracted);
                Time("WidgetToFolder",()=>c.WidgetToFolderAsync(extracted,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(widget),owner,owner,Guid.NewGuid(),"Synthetic return").GetAwaiter().GetResult());
            }
            c.StopAsync().GetAwaiter().GetResult();
            check(f.Starts()&&f.Service().Diagnose().Healthy,"Measured profile restarts and passes independent recovery diagnosis");
        }
        File.WriteAllText(output,JsonSerializer.Serialize(new{SyntheticOnly=true,StartupOnly=startupOnly,Entries=40,AssetBytes=163840,NormalBackups=20,Rows=rows},new JsonSerializerOptions{WriteIndented=true}));
    }
}
