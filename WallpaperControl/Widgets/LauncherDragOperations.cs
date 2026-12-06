namespace WallpaperControl;

internal sealed record LauncherTreeDrop(Guid SessionId,Guid SourceWidget,Guid SourceContainer,Guid ItemId,string Fingerprint,
    Guid TargetWidget,Guid TargetContainer,Guid? AnchorId,bool After,bool Copy,bool Combine=false,string FolderName="");

internal static class LauncherDragOperations
{
    internal static LauncherOperationDecision Apply(LauncherDocument d,LauncherTreeDrop drop)
    {
        var source=d.Widgets.FirstOrDefault(w=>w.Id==drop.SourceWidget);var target=d.Widgets.FirstOrDefault(w=>w.Id==drop.TargetWidget);
        if(source==null||target==null||!LauncherAggregateContext.CanPresentWidget(source)||!LauncherAggregateContext.CanPresentWidget(target))return LauncherOperationDecision.Reject("MissingOwner");
        var from=LauncherOperations.Container(source,drop.SourceContainer);var into=LauncherOperations.Container(target,drop.TargetContainer);
        var item=from?.Items.FirstOrDefault(i=>i.Id==drop.ItemId);
        if(item==null||into==null||LauncherOperations.Fingerprint(item)!=drop.Fingerprint)return LauncherOperationDecision.Reject("DragSourceChanged");
        if(source.Id==target.Id&&item is FolderLauncherItem&&LauncherOperations.PathTo(target,drop.TargetContainer).Contains(item.Id))return LauncherOperationDecision.Reject("CyclicDrop");
        int index=into.Items.Count;
        if(drop.AnchorId is {} anchor){index=into.Items.FindIndex(i=>i.Id==anchor);if(index<0)return LauncherOperationDecision.Reject("MissingDropAnchor");if(drop.After)index++;}
        if(drop.Combine&&(item is not SingleLauncherItem||drop.AnchorId==item.Id||into.Items.FirstOrDefault(i=>i.Id==drop.AnchorId) is not SingleLauncherItem||!LauncherAppearance.ValidTitle(drop.FolderName)))return LauncherOperationDecision.Reject("InvalidFolderPair");
        LauncherItem value=item;
        if(drop.Copy)
        {
            value=LauncherDocumentJson.Duplicate(new(){Id=Guid.NewGuid(),Name="copy",Root=new(){Items=[item]}}).Root.Items[0];
            var ids=new HashSet<Guid>(d.Widgets.Select(w=>w.Id));var stack=new Stack<LauncherContainer>(d.Widgets.Select(w=>w.Root));
            while(stack.TryPop(out var c))foreach(var i in c.Items){ids.Add(i.Id);if(i is FolderLauncherItem f)stack.Push(f.Content);if(i is MultiLauncherItem m)foreach(var j in m.Jobs)ids.Add(j.Id);}
            Guid Fresh(){Guid id;do{id=Guid.NewGuid();}while(!ids.Add(id));return id;}
            void Renew(LauncherItem i){i.Id=Fresh();if(i is FolderLauncherItem f)foreach(var child in f.Content.Items)Renew(child);if(i is MultiLauncherItem m)foreach(var j in m.Jobs)j.Id=Fresh();}Renew(value);
        }
        int old=from!.Items.IndexOf(item),oldCount=from.Items.Count;
        if(!drop.Copy&&ReferenceEquals(from,into)&&!drop.Combine){if(index>old)index--;if(index==old)return LauncherOperationDecision.Applied;}
        if(!drop.Copy){from.Items.RemoveAt(old);if(drop.Combine&&ReferenceEquals(from,into)&&old<index)index--;}
        if(drop.Combine)
        {
            var other=into.Items.Single(i=>i.Id==drop.AnchorId);index=into.Items.IndexOf(other);into.Items.RemoveAt(index);
            var occupied=new HashSet<Guid>(d.Widgets.Select(w=>w.Id));
            void Collect(LauncherItem child){occupied.Add(child.Id);if(child is FolderLauncherItem f)foreach(var nested in f.Content.Items)Collect(nested);if(child is MultiLauncherItem m)foreach(var job in m.Jobs)occupied.Add(job.Id);}
            foreach(var w in d.Widgets)foreach(var child in w.Root.Items)Collect(child);Collect(value);
            Guid folderId;do{folderId=Guid.NewGuid();}while(!occupied.Add(folderId));
            into.Items.Insert(index,new FolderLauncherItem{Id=folderId,Name=drop.FolderName,Content=new(){Items=[other,value]}});
        }
        else into.Items.Insert(index,value);
        if(!drop.Copy&&!ReferenceEquals(from,into))LauncherOperations.DissolveReducedFolder(source,from,oldCount);
        return LauncherOperationDecision.Applied;
    }
}
internal sealed partial class LauncherAggregateContext
{
    private readonly HashSet<Guid> completedDragSessions=[];
    internal Task<LauncherCommitResult> DropTreeAsync(LauncherTreeDrop drop)=>Enqueue(()=>
    {
        if(!AllowsWidgetStructureChanges||drop.SessionId==Guid.Empty||!completedDragSessions.Add(drop.SessionId))return Rejected;
        using var guard=!drop.Copy&&drop.SourceWidget!=drop.TargetWidget?MultiRunner.TryReserveConversion(drop.SourceWidget):null;
        if(!drop.Copy&&drop.SourceWidget!=drop.TargetWidget&&guard==null)return new(LauncherCommitStatus.OperationFailed,State,"LauncherDragRunning");
        var current=repository.Load();if(current.Version==null){var blocked=new LauncherCommitResult(LauncherCommitStatus.Blocked,current,"DragDocumentNotWritable");Publish(current,blocked);return blocked;}
        var result=repository.Commit(current.Version,d=>LauncherDragOperations.Apply(d,drop));Publish(repository.Load(),result);return result;
    },Rejected);
}
