namespace WallpaperControl;
internal sealed partial class LauncherAggregateContext
{
    internal LauncherMultiRunner MultiRunner {get;private set;}=null!;
    private void InitializeMultiRunner()
    {
        MultiRunner=new(DispatchMultiAsync,(target,token)=>Task.Run(()=>Mode==LauncherOperatingMode.IsolatedV2?LauncherRunningState.Unknown:LauncherProcessProbe.Check(target),token),(ms,token)=>Task.Delay(ms,token),HoldMulti,stoppingToken);
    }
    private IDisposable HoldMulti(MultiLauncherItem item)=>protection.Hold(new(){Widgets=[new(){Id=Guid.NewGuid(),Name="running",Root=new(){Items=[item]}}]});
    internal void ConfigureMultiForChecks(Func<LauncherLaunchTarget,CancellationToken,Task> dispatch,Func<LauncherLaunchTarget,CancellationToken,Task<LauncherRunningState>> probe,Func<int,CancellationToken,Task> delay)
    {
        if(Mode!=LauncherOperatingMode.IsolatedV2||MultiRunner.ActiveCount!=0)throw new InvalidOperationException("Isolated fixture required");
        MultiRunner=new(dispatch,probe,delay,HoldMulti,stoppingToken);
    }
    private Task DispatchMultiAsync(LauncherLaunchTarget target,CancellationToken token)
    {
        var done=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread=new Thread(()=>{try{token.ThrowIfCancellationRequested();if(start==null)throw new InvalidOperationException("Explicit start adapter required");start(LauncherMultiTargets.StartInfo(target));done.SetResult();}catch(OperationCanceledException){done.TrySetCanceled(token);}catch(Exception ex){done.TrySetException(ex);}}){IsBackground=true,Name="Launcher shell dispatch"};thread.SetApartmentState(ApartmentState.STA);thread.Start();return done.Task;
    }
    internal LauncherMultiStart StartMulti(Guid id)
        =>MultiRunner.Start(()=> {
        var document=State.GetDocument();var owner=document?.Widgets.FirstOrDefault(w=>LauncherOperations.Locate(w,id)?.Item is MultiLauncherItem);
        if(owner==null||!owner.Enabled||IsStopping||LauncherOperations.Locate(owner,id)?.Item is not MultiLauncherItem multi||multi.Jobs.Count==0)throw new InvalidOperationException("Missing confirmed multistarter");
        return (owner.Id,multi);
    });
    internal Task<LauncherCommitResult> SaveMultiAsync(Guid widget,Guid container,LauncherVersion? version,MultiLauncherItem? original,MultiLauncherItem value)
    {
        var copy=LauncherMultiRunner.Copy(value);
        return TreeAsync(widget,version,w=>
        {
            if(!LauncherAppearance.ValidTitle(copy.Name)||copy.Jobs.Count==0)return LauncherOperationDecision.Reject("InvalidMultistarter");
            if(original==null){var target=LauncherOperations.Container(w,container);if(target==null)return LauncherOperationDecision.Reject("MissingContainer");target.Items.Add(copy);}
            else {var found=LauncherOperations.Locate(w,original.Id);if(found?.Item is not MultiLauncherItem multi||copy.Id!=original.Id||LauncherOperations.Fingerprint(multi)!=LauncherOperations.Fingerprint(original))return LauncherOperationDecision.Reject("ItemChanged");found.Value.Parent.Items[found.Value.Parent.Items.IndexOf(multi)]=copy;}
            return LauncherOperationDecision.Applied;
        },prepare:()=>{foreach(var job in copy.Jobs)if(job.LaunchTarget.Kind==LauncherLaunchTargetKind.ShellShortcut){var prepared=Prepare(new(job.Id,job.Name??"",job.LaunchTarget.Target));job.LaunchTarget.Target=prepared.Target;job.LaunchTarget.ManagedShortcut=prepared.ManagedShortcut;}},lease:HoldMulti(copy));
    }
    internal Task<LauncherCommitResult> DuplicateMultiAsync(Guid widget,LauncherVersion? version,MultiLauncherItem original)
        =>TreeAsync(widget,version,w=>{var found=LauncherOperations.Locate(w,original.Id);if(found?.Item is not MultiLauncherItem multi||LauncherOperations.Fingerprint(multi)!=LauncherOperations.Fingerprint(original))return LauncherOperationDecision.Reject("ItemChanged");var copy=(MultiLauncherItem)LauncherDocumentJson.Duplicate(new(){Id=Guid.NewGuid(),Name=multi.Name,Root=new(){Items=[multi]}}).Root.Items[0];copy.Name=CopyName(multi.Name,found.Value.Parent.Items.Select(i=>i.Name),Language);found.Value.Parent.Items.Insert(found.Value.Parent.Items.IndexOf(multi)+1,copy);return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> RemoveMultiAsync(Guid widget,LauncherVersion? version,MultiLauncherItem original)
        =>TreeAsync(widget,version,w=>{var found=LauncherOperations.Locate(w,original.Id);if(found?.Item is not MultiLauncherItem multi||LauncherOperations.Fingerprint(multi)!=LauncherOperations.Fingerprint(original))return LauncherOperationDecision.Reject("ItemChanged");int count=found.Value.Parent.Items.Count;found.Value.Parent.Items.Remove(multi);LauncherOperations.DissolveReducedFolder(w,found.Value.Parent,count);return LauncherOperationDecision.Applied;});
}
internal static class LauncherMultiTargets
{
    internal static LauncherLaunchTarget FromEntry(LauncherEntry entry,string? workingDirectory=null)
    {
        var verified=LauncherTargets.Create(entry.Name,entry.Target,entry.Arguments,entry.Id);
        var kind=LauncherTargets.IsWebsite(verified.Target)?LauncherLaunchTargetKind.Website:verified.Target.EndsWith(".lnk",StringComparison.OrdinalIgnoreCase)?LauncherLaunchTargetKind.ShellShortcut:LauncherTargets.Kind(verified.Target) switch {LauncherTargetKind.Program=>LauncherLaunchTargetKind.Program,LauncherTargetKind.Folder=>LauncherLaunchTargetKind.Folder,_=>LauncherLaunchTargetKind.File};
        if(kind!=LauncherLaunchTargetKind.Program&&(!string.IsNullOrEmpty(entry.Arguments)||!string.IsNullOrEmpty(workingDirectory)))throw new ArgumentException("LauncherArgumentsOnly");
        if(!string.IsNullOrEmpty(workingDirectory)&&(!Path.IsPathFullyQualified(workingDirectory)||!Directory.Exists(workingDirectory)))throw new ArgumentException("LauncherInvalidWorkingDirectory");
        return new(){Kind=kind,Target=verified.Target,Arguments=verified.Arguments,WorkingDirectory=string.IsNullOrWhiteSpace(workingDirectory)?null:Path.GetFullPath(workingDirectory),ManagedShortcut=entry.ManagedShortcut,CustomIcon=entry.CustomIcon,Favicon=entry.Favicon,FaviconFor=entry.FaviconFor};
    }
    internal static System.Diagnostics.ProcessStartInfo StartInfo(LauncherLaunchTarget target)
    {
        var entry=new LauncherEntry(Guid.NewGuid(),"",target.Target,target.Arguments);var info=LauncherTargets.StartInfo(entry);
        if(target.Kind==LauncherLaunchTargetKind.Program&&LauncherTargets.Kind(info.FileName)==LauncherTargetKind.Program)info.WorkingDirectory=target.WorkingDirectory??"";
        else if(!string.IsNullOrEmpty(target.Arguments)||!string.IsNullOrEmpty(target.WorkingDirectory))throw new ArgumentException("LauncherArgumentsOnly");
        return info;
    }
}
