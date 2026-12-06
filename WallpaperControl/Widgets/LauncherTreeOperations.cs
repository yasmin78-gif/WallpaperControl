namespace WallpaperControl;
// Container identities are existing widget IDs (root) and folder item IDs (content).
internal static partial class LauncherOperations
{
    internal static LauncherContainer? Container(LauncherWidgetSettings w,Guid id)=>id==w.Id?w.Root:(Item(new LauncherDocument {Widgets=[w]},w.Id,id) as FolderLauncherItem)?.Content;
    internal static (LauncherContainer Parent,LauncherItem Item)? Locate(LauncherWidgetSettings w,Guid id)
    {
        var stack=new Stack<LauncherContainer>();stack.Push(w.Root);
        while(stack.TryPop(out var c))foreach(var item in c.Items){if(item.Id==id)return(c,item);if(item is FolderLauncherItem f)stack.Push(f.Content);}return null;
    }
    internal static Guid[] PathTo(LauncherWidgetSettings w,Guid id)
    {
        List<Guid>? Walk(LauncherContainer c,List<Guid> path){if(path[^1]==id)return path;foreach(var f in c.Items.OfType<FolderLauncherItem>()){var result=Walk(f.Content,[..path,f.Id]);if(result!=null)return result;}return null;}
        return Walk(w.Root,[w.Id])?.ToArray()??[];
    }
    internal static int Descendants(FolderLauncherItem f)=>f.Content.Items.Sum(i=>1+(i is FolderLauncherItem child?Descendants(child):0));
    internal static string Fingerprint(LauncherItem item)=>System.Text.Json.JsonSerializer.Serialize<LauncherItem>(item);
    internal static LauncherOperationDecision Move(LauncherWidgetSettings w,Guid sourceContainer,Guid itemId,Guid targetContainer,int index)
    {
        var source=Container(w,sourceContainer);var target=Container(w,targetContainer);var item=source?.Items.FirstOrDefault(i=>i.Id==itemId);
        if(source==null||target==null||item==null||index<0||index>target.Items.Count)return LauncherOperationDecision.Reject("MissingContainerOrItem");
        if(item is FolderLauncherItem&&PathTo(w,targetContainer).Contains(item.Id))return LauncherOperationDecision.Reject("CyclicMove");
        int old=source.Items.IndexOf(item);if(ReferenceEquals(source,target)&&index>old)index--;
        if(ReferenceEquals(source,target)&&index==old)return LauncherOperationDecision.Applied;
        int sourceCount=source.Items.Count;source.Items.RemoveAt(old);target.Items.Insert(index,item);if(!ReferenceEquals(source,target))DissolveReducedFolder(w,source,sourceCount);return LauncherOperationDecision.Applied;
    }
    // Only the container reduced by this operation is eligible; never normalize on load/add.
    internal static void DissolveReducedFolder(LauncherWidgetSettings w,LauncherContainer reduced,int previousCount)
    {
        if(previousCount!=2||reduced.Items.Count!=1||ReferenceEquals(reduced,w.Root))return;
        var stack=new Stack<LauncherContainer>();stack.Push(w.Root);
        while(stack.TryPop(out var parent))foreach(var folder in parent.Items.OfType<FolderLauncherItem>().ToArray())
        {
            if(ReferenceEquals(folder.Content,reduced)){parent.Items[parent.Items.IndexOf(folder)]=reduced.Items[0];return;}stack.Push(folder.Content);
        }
    }
    internal static LauncherOperationDecision Combine(LauncherWidgetSettings w,Guid containerId,Guid sourceId,Guid targetId,FolderLauncherItem folder)
        =>Combine(w,containerId,containerId,sourceId,targetId,folder);
    internal static LauncherOperationDecision Combine(LauncherWidgetSettings w,Guid sourceContainer,Guid targetContainer,Guid sourceId,Guid targetId,FolderLauncherItem folder)
    {
        var from=Container(w,sourceContainer);var into=Container(w,targetContainer);var source=from?.Items.SingleOrDefault(i=>i.Id==sourceId) as SingleLauncherItem;var target=into?.Items.SingleOrDefault(i=>i.Id==targetId) as SingleLauncherItem;
        if(from==null||into==null||source==null||target==null||sourceId==targetId||folder.Content.Items.Count!=0||!LauncherAppearance.ValidTitle(folder.Name)||Locate(w,folder.Id)!=null)return LauncherOperationDecision.Reject("InvalidFolderPair");
        int oldCount=from.Items.Count,index=into.Items.IndexOf(target);if(ReferenceEquals(from,into)&&from.Items.IndexOf(source)<index)index--;
        from.Items.Remove(source);into.Items.Remove(target);var created=new FolderLauncherItem{Id=folder.Id,Name=folder.Name,CustomIcon=folder.CustomIcon,Content=new(){Items=[target,source]}};into.Items.Insert(index,created);
        if(!ReferenceEquals(from,into))DissolveReducedFolder(w,from,oldCount);return LauncherOperationDecision.Applied;
    }

}
internal sealed partial class LauncherAggregateContext
{
    internal Task<LauncherCommitResult> TreeAsync(Guid widgetId,LauncherVersion? version,Func<LauncherWidgetSettings,LauncherOperationDecision> patch,Action? prepare=null,IDisposable? lease=null)
        =>Enqueue(()=>{LauncherCommitResult result;try{prepare?.Invoke();result=version==null||!AllowsWidgetStructureChanges?Rejected:repository.Commit(version,d=>{var w=LauncherOperations.Widget(d,widgetId);return w==null||!CanPresentWidget(w)?LauncherOperationDecision.Reject("MissingOwner"):patch(w);});}catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or System.Security.SecurityException){result=new(LauncherCommitStatus.OperationFailed,ErrorCode:ex.GetType().Name);}Publish(repository.Load(),result);return result;},Rejected,lease);
    internal Task<LauncherCommitResult> AddFolderAsync(Guid widget,Guid container,LauncherVersion? version,FolderLauncherItem folder)
        =>TreeAsync(widget,version,w=>{var c=LauncherOperations.Container(w,container);if(c==null||!LauncherAppearance.ValidTitle(folder.Name)||folder.Content.Items.Count!=0)return LauncherOperationDecision.Reject("InvalidFolder");c.Items.Add(new FolderLauncherItem{Id=folder.Id,Name=folder.Name,CustomIcon=folder.CustomIcon});return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> EditFolderAsync(Guid widget,LauncherVersion? version,FolderLauncherItem original,string name,string? icon)
        =>TreeAsync(widget,version,w=>{var item=LauncherOperations.Locate(w,original.Id)?.Item as FolderLauncherItem;if(item==null||LauncherOperations.Fingerprint(item)!=LauncherOperations.Fingerprint(original)||!LauncherAppearance.ValidTitle(name))return LauncherOperationDecision.Reject("FolderChanged");item.Name=name;item.CustomIcon=icon;return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> RemoveFolderAsync(Guid widget,LauncherVersion? version,FolderLauncherItem original,bool keepEntries=false)
        =>TreeAsync(widget,version,w=>{var found=LauncherOperations.Locate(w,original.Id);if(found?.Item is not FolderLauncherItem item||LauncherOperations.Fingerprint(item)!=LauncherOperations.Fingerprint(original))return LauncherOperationDecision.Reject("FolderChanged");int count=found.Value.Parent.Items.Count,index=found.Value.Parent.Items.IndexOf(item);found.Value.Parent.Items.RemoveAt(index);if(keepEntries)found.Value.Parent.Items.InsertRange(index,item.Content.Items);LauncherOperations.DissolveReducedFolder(w,found.Value.Parent,count);return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> MoveTreeAsync(Guid widget,LauncherVersion? version,Guid source,Guid item,Guid target,int index)
        =>TreeAsync(widget,version,w=>LauncherOperations.Move(w,source,item,target,index));
    internal Task<LauncherCommitResult> CombineAsync(Guid widget,LauncherVersion? version,Guid container,Guid source,Guid target,FolderLauncherItem folder)
        =>CombineAsync(widget,version,container,container,source,target,folder);
    internal Task<LauncherCommitResult> CombineAsync(Guid widget,LauncherVersion? version,Guid sourceContainer,Guid targetContainer,Guid source,Guid target,FolderLauncherItem folder)
        =>TreeAsync(widget,version,w=>LauncherOperations.Combine(w,sourceContainer,targetContainer,source,target,folder));
    internal Task<LauncherCommitResult> DuplicateFolderAsync(Guid widget,LauncherVersion? version,FolderLauncherItem original)
        =>TreeAsync(widget,version,w=>{var found=LauncherOperations.Locate(w,original.Id);if(found?.Item is not FolderLauncherItem folder||LauncherOperations.Fingerprint(folder)!=LauncherOperations.Fingerprint(original))return LauncherOperationDecision.Reject("FolderChanged");
            // Reuse the established deep copier, including nested item/job identity renewal.
            var copy=(FolderLauncherItem)LauncherDocumentJson.Duplicate(new LauncherWidgetSettings{Id=Guid.NewGuid(),Name=folder.Name,Root=new(){Items=[folder]}}).Root.Items.Single();
            copy.Name=CopyName(folder.Name,found.Value.Parent.Items.Select(i=>i.Name),Language);found.Value.Parent.Items.Insert(found.Value.Parent.Items.IndexOf(folder)+1,copy);return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> DuplicateSingleAsync(Guid widget,LauncherVersion? version,LauncherEntry original)
        =>TreeAsync(widget,version,w=>{var found=LauncherOperations.Locate(w,original.Id);if(found?.Item is not SingleLauncherItem item||!SameUserFields(ToEntry(item),original))return LauncherOperationDecision.Reject("ItemChanged");
            var copy=LauncherDocumentJson.Duplicate(new LauncherWidgetSettings{Id=Guid.NewGuid(),Name=item.Name,Root=new(){Items=[item]}}).Root.Items.Single();copy.Name=CopyName(item.Name,found.Value.Parent.Items.Select(i=>i.Name),Language);found.Value.Parent.Items.Insert(found.Value.Parent.Items.IndexOf(item)+1,copy);return LauncherOperationDecision.Applied;});

}
