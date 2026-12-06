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
        source.Items.RemoveAt(old);target.Items.Insert(index,item);return LauncherOperationDecision.Applied;
    }
    internal static LauncherOperationDecision Combine(LauncherWidgetSettings w,Guid containerId,Guid sourceId,Guid targetId,FolderLauncherItem folder)
    {
        var c=Container(w,containerId);var source=c?.Items.SingleOrDefault(i=>i.Id==sourceId) as SingleLauncherItem;var target=c?.Items.SingleOrDefault(i=>i.Id==targetId) as SingleLauncherItem;
        if(c==null||source==null||target==null||sourceId==targetId||folder.Content.Items.Count!=0||!LauncherAppearance.ValidTitle(folder.Name)||Locate(w,folder.Id)!=null)return LauncherOperationDecision.Reject("InvalidFolderPair");
        int index=c.Items.IndexOf(target);if(c.Items.IndexOf(source)<index)index--;c.Items.Remove(source);c.Items.Remove(target);var created=new FolderLauncherItem{Id=folder.Id,Name=folder.Name,CustomIcon=folder.CustomIcon,Content=new(){Items=[target,source]}};c.Items.Insert(index,created);return LauncherOperationDecision.Applied;
    }
}
internal sealed partial class LauncherAggregateContext
{
    internal Task<LauncherCommitResult> TreeAsync(Guid widgetId,LauncherVersion? version,Func<LauncherWidgetSettings,LauncherOperationDecision> patch)
        =>Enqueue(()=>{var result=version==null||!AllowsWidgetStructureChanges?Rejected:repository.Commit(version,d=>{var w=LauncherOperations.Widget(d,widgetId);return w==null||!CanPresentWidget(w)?LauncherOperationDecision.Reject("MissingOwner"):patch(w);});Publish(repository.Load(),result);return result;},Rejected);
    internal Task<LauncherCommitResult> AddFolderAsync(Guid widget,Guid container,LauncherVersion? version,FolderLauncherItem folder)
        =>TreeAsync(widget,version,w=>{var c=LauncherOperations.Container(w,container);if(c==null||!LauncherAppearance.ValidTitle(folder.Name)||folder.Content.Items.Count!=0)return LauncherOperationDecision.Reject("InvalidFolder");c.Items.Add(new FolderLauncherItem{Id=folder.Id,Name=folder.Name,CustomIcon=folder.CustomIcon});return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> EditFolderAsync(Guid widget,LauncherVersion? version,FolderLauncherItem original,string name,string? icon)
        =>TreeAsync(widget,version,w=>{var item=LauncherOperations.Locate(w,original.Id)?.Item as FolderLauncherItem;if(item==null||LauncherOperations.Fingerprint(item)!=LauncherOperations.Fingerprint(original)||!LauncherAppearance.ValidTitle(name))return LauncherOperationDecision.Reject("FolderChanged");item.Name=name;item.CustomIcon=icon;return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> RemoveFolderAsync(Guid widget,LauncherVersion? version,FolderLauncherItem original)
        =>TreeAsync(widget,version,w=>{var found=LauncherOperations.Locate(w,original.Id);if(found?.Item is not FolderLauncherItem item||LauncherOperations.Fingerprint(item)!=LauncherOperations.Fingerprint(original))return LauncherOperationDecision.Reject("FolderChanged");found.Value.Parent.Items.Remove(item);return LauncherOperationDecision.Applied;});
    internal Task<LauncherCommitResult> MoveTreeAsync(Guid widget,LauncherVersion? version,Guid source,Guid item,Guid target,int index)
        =>TreeAsync(widget,version,w=>LauncherOperations.Move(w,source,item,target,index));
    internal Task<LauncherCommitResult> CombineAsync(Guid widget,LauncherVersion? version,Guid container,Guid source,Guid target,FolderLauncherItem folder)
        =>TreeAsync(widget,version,w=>LauncherOperations.Combine(w,container,source,target,folder));
}
