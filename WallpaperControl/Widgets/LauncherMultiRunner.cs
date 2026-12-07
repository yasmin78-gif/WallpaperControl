using System.Diagnostics;
namespace WallpaperControl;

internal enum LauncherRunningState { Running, NotRunning, Unknown }
internal enum LauncherJobOutcome { Started, Skipped, Failed, NotRun }
internal sealed record LauncherJobResult(Guid Id,string Name,LauncherJobOutcome Outcome,string? Error=null);
internal sealed record LauncherMultiProgress(Guid WidgetId,Guid Id,string Name,int Total,bool Running,IReadOnlyList<LauncherJobResult> Results,bool Canceled)
{
    internal int Completed=>Results.Count(r=>r.Outcome!=LauncherJobOutcome.NotRun);
}
internal sealed record LauncherMultiStart(bool Started,Task<LauncherMultiProgress> Completion);
internal sealed record LauncherProcessImage(string? Path);
internal static class LauncherProcessProbe
{
    // Unknown candidates must never turn into evidence that suppresses a launch.
    internal static LauncherRunningState Compare(string target,IEnumerable<LauncherProcessImage> images)
    {
        bool unknown=false;string desired;
        try{desired=Path.GetFullPath(target);}catch{return LauncherRunningState.Unknown;}
        foreach(var image in images)
        {
            if(image.Path==null){unknown=true;continue;}
            try{if(string.Equals(Path.GetFullPath(image.Path),desired,StringComparison.OrdinalIgnoreCase))return LauncherRunningState.Running;}catch{unknown=true;}
        }
        return unknown?LauncherRunningState.Unknown:LauncherRunningState.NotRunning;
    }
    internal static LauncherRunningState Check(LauncherLaunchTarget target)
    {
        if(target.Kind!=LauncherLaunchTargetKind.Program||!Path.IsPathFullyQualified(target.Target)||!target.Target.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))return LauncherRunningState.Unknown;
        try
        {
            var images=new List<LauncherProcessImage>();
            foreach(var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(target.Target)))using(process)
            {try{images.Add(new(process.MainModule?.FileName));}catch{images.Add(new(null));}}
            return Compare(target.Target,images);
        }
        catch{return LauncherRunningState.Unknown;}
    }
}
internal sealed class LauncherMultiRunner
{
    private sealed class Run(Guid widget,MultiLauncherItem item,CancellationTokenSource cancel,IDisposable lease)
    {
        internal readonly CancellationTokenSource Cancel=cancel;
        internal readonly IDisposable Lease=lease;
        internal readonly TaskCompletionSource<LauncherMultiProgress> Done=new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal LauncherMultiProgress Progress=new(widget,item.Id,item.Name,item.Jobs.Count,true,[],false);
    }
    private readonly object gate=new();
    private readonly Dictionary<Guid,Run> active=[];
    private readonly HashSet<Guid> conversionOwners=[];
    internal bool OwnerBusy(Guid widget){lock(gate)return active.Values.Any(r=>r.Progress.WidgetId==widget)||conversionOwners.Contains(widget);}
    internal IDisposable? TryReserveConversion(Guid widget)
    {
        lock(gate){if(stopping||active.Values.Any(r=>r.Progress.WidgetId==widget)||!conversionOwners.Add(widget))return null;return new ConversionLease(this,widget);}
    }
    private sealed class ConversionLease(LauncherMultiRunner owner,Guid widget):IDisposable
    {public void Dispose(){lock(owner.gate)owner.conversionOwners.Remove(widget);}}
    // Resolve the confirmed owner under the same gate as conversion reservation.
    // A caller must not carry a pre-conversion owner across a completed commit.
    internal LauncherMultiStart Start(Func<(Guid Owner,MultiLauncherItem Item)> resolve)
    {lock(gate){var source=resolve();return Start(source.Owner,source.Item);}}
    private readonly Dictionary<Guid,LauncherMultiProgress> last=[];
    private HashSet<Guid>? confirmedItems;
    // Keep tooltips for existing entries, but never retain histories of deleted IDs.
    // Completion checks the same set under gate, so removal cannot race with publication.
    internal void RetainHistory(LauncherDocument document)
    {
        var ids=new HashSet<Guid>();var containers=new Stack<LauncherContainer>(document.Widgets.Select(w=>w.Root));
        while(containers.TryPop(out var container))foreach(var item in container.Items)
        {if(item is MultiLauncherItem)ids.Add(item.Id);else if(item is FolderLauncherItem folder)containers.Push(folder.Content);}
        lock(gate){confirmedItems=ids;foreach(var id in last.Keys.Where(id=>!ids.Contains(id)).ToArray())last.Remove(id);}
    }
    private readonly Func<LauncherLaunchTarget,CancellationToken,Task> dispatch;
    private readonly Func<LauncherLaunchTarget,CancellationToken,Task<LauncherRunningState>> probe;
    private readonly Func<int,CancellationToken,Task> delay;
    private readonly Func<MultiLauncherItem,IDisposable> protect;
    private readonly CancellationToken lifetime;
    private bool stopping;
    internal event Action<Guid>? Changed;
    internal LauncherMultiRunner(Func<LauncherLaunchTarget,CancellationToken,Task> dispatch,Func<LauncherLaunchTarget,CancellationToken,Task<LauncherRunningState>> probe,Func<int,CancellationToken,Task> delay,Func<MultiLauncherItem,IDisposable> protect,CancellationToken lifetime=default)
    {this.dispatch=dispatch;this.probe=probe;this.delay=delay;this.protect=protect;this.lifetime=lifetime;}
    internal LauncherMultiProgress? Status(Guid id){lock(gate)return active.TryGetValue(id,out var run)?run.Progress:last.GetValueOrDefault(id);}
    internal bool IsRunning(Guid id)=>Status(id)?.Running==true;
    internal int ActiveCount {get {lock(gate)return active.Count;}}
    private void Notify(Guid id){foreach(var handler in Changed?.GetInvocationList()??[])try{((Action<Guid>)handler)(id);}catch{}}
    internal static MultiLauncherItem Copy(MultiLauncherItem item)=>(MultiLauncherItem)LauncherDocumentJson.DeepCopy(new(){Widgets=[new(){Id=Guid.NewGuid(),Name="snapshot",Root=new(){Items=[item]}}]}).Widgets[0].Root.Items[0];
    internal LauncherMultiStart Start(Guid widget,MultiLauncherItem source)
    {
        Run run;MultiLauncherItem snapshot;
        lock(gate)
        {
            if(conversionOwners.Contains(widget))throw new InvalidOperationException("LauncherConversionRunning");
            if(active.TryGetValue(source.Id,out var existing))return new(false,existing.Done.Task);
            if(stopping||lifetime.IsCancellationRequested)return new(false,Task.FromResult(new LauncherMultiProgress(widget,source.Id,source.Name,source.Jobs.Count,false,[],true)));
            snapshot=Copy(source);run=new(widget,snapshot,CancellationTokenSource.CreateLinkedTokenSource(lifetime),protect(snapshot));active.Add(source.Id,run);
        }
        Notify(source.Id);_=Task.Run(()=>Execute(snapshot,run));return new(true,run.Done.Task);
    }
    private async Task Execute(MultiLauncherItem snapshot,Run run)
    {
        var results=new List<LauncherJobResult>();bool canceled=false;var token=run.Cancel.Token;
        try
        {
            for(int i=0;i<snapshot.Jobs.Count;i++)
            {
                token.ThrowIfCancellationRequested();var job=snapshot.Jobs[i];LauncherJobResult result;
                try
                {
                    var state=LauncherRunningState.Unknown;
                    if(job.SkipIfRunning&&job.LaunchTarget.Kind==LauncherLaunchTargetKind.Program&&Path.IsPathFullyQualified(job.LaunchTarget.Target))
                    {try{state=await probe(job.LaunchTarget,token).ConfigureAwait(false);}catch(OperationCanceledException) when(token.IsCancellationRequested){throw;}catch{state=LauncherRunningState.Unknown;}}
                    token.ThrowIfCancellationRequested();
                    if(state==LauncherRunningState.Running)result=new(job.Id,job.Name??"",LauncherJobOutcome.Skipped);
                    else {await dispatch(job.LaunchTarget,token).ConfigureAwait(false);result=new(job.Id,job.Name??"",LauncherJobOutcome.Started);}
                }
                catch(OperationCanceledException) when(token.IsCancellationRequested){throw;}
                catch(Exception ex){result=new(job.Id,job.Name??"",LauncherJobOutcome.Failed,ex is UnauthorizedAccessException or System.Security.SecurityException?"AccessDenied":ex is FileNotFoundException or DirectoryNotFoundException?"MissingTarget":"StartFailed");}
                results.Add(result);Update(run,results,true,false);
                if(result.Outcome==LauncherJobOutcome.Failed&&snapshot.ErrorPolicy==LauncherErrorPolicy.Abort)break;
                if(i<snapshot.Jobs.Count-1&&job.DelayAfterMs>0)await delay(job.DelayAfterMs,token).ConfigureAwait(false);
            }
        }
        catch(OperationCanceledException) when(token.IsCancellationRequested){canceled=true;}
        catch {canceled=true;}
        finally
        {
            foreach(var job in snapshot.Jobs.Skip(results.Count))results.Add(new(job.Id,job.Name??"",LauncherJobOutcome.NotRun));
            Update(run,results,false,canceled);
            run.Lease.Dispose();
            lock(gate){run.Cancel.Dispose();active.Remove(snapshot.Id);if(confirmedItems==null||confirmedItems.Contains(snapshot.Id))last[snapshot.Id]=run.Progress;run.Done.TrySetResult(run.Progress);}
            Notify(snapshot.Id);
        }
    }
    private void Update(Run run,List<LauncherJobResult> results,bool running,bool canceled)
    {lock(gate)run.Progress=run.Progress with {Results=results.ToArray(),Running=running,Canceled=canceled};Notify(run.Progress.Id);}
    private static void Cancel(IEnumerable<CancellationTokenSource> sources){foreach(var source in sources)try{source.Cancel();}catch(ObjectDisposedException){}}
    internal void CancelMissingWidgets(IEnumerable<Guid> widgets)
    {var present=widgets.ToHashSet();CancellationTokenSource[] sources;lock(gate)sources=active.Values.Where(r=>!present.Contains(r.Progress.WidgetId)).Select(r=>r.Cancel).ToArray();Cancel(sources);}
    internal async Task StopAsync()
    {Task[] pending;CancellationTokenSource[] sources;lock(gate){stopping=true;sources=active.Values.Select(r=>r.Cancel).ToArray();pending=active.Values.Select(r=>(Task)r.Done.Task).ToArray();}Cancel(sources);await Task.WhenAll(pending).ConfigureAwait(false);}
}
