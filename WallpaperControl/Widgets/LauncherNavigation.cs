namespace WallpaperControl;
// Runtime IDs and scroll offsets only. All tree content comes from the current aggregate.
internal sealed class LauncherNavigation(LauncherAggregateContext context,Guid widgetId)
{
    private Guid[] path=[widgetId];
    private readonly Dictionary<Guid,float> offsets=[];
    internal Guid CurrentId=>path[^1];
    internal Guid? ParentId=>path.Length>1?path[^2]:null;
    internal bool IsRoot=>path.Length==1;
    internal LauncherWidgetSettings? Widget=>context.Widgets.FirstOrDefault(w=>w.Id==widgetId);
    internal LauncherContainer? Current=>Widget is {} w?LauncherOperations.Container(w,CurrentId):null;
    internal string Title=>Widget is {} w?(IsRoot?w.Name:(LauncherOperations.Locate(w,CurrentId)?.Item.Name??w.Name)):"";
    internal void Repair(){if(Widget is not {} w){path=[widgetId];return;}for(int i=path.Length-1;i>=0;i--){var valid=LauncherOperations.PathTo(w,path[i]);if(valid.Length>0){path=valid;return;}}path=[widgetId];}
    internal bool Open(Guid id){if(Current?.Items.OfType<FolderLauncherItem>().Any(f=>f.Id==id)!=true)return false;path=[..path,id];return true;}
    internal bool Back(){if(IsRoot)return false;path=path[..^1];return true;}
    internal bool Select(Guid id){if(Widget is not {} w)return false;var next=LauncherOperations.PathTo(w,id);if(next.Length==0)return false;path=next;return true;}
    internal void SaveOffset(float value)=>offsets[CurrentId]=value;
    internal float Offset=>offsets.GetValueOrDefault(CurrentId);
    internal List<LauncherEntry> Entries=>Current?.Items.Select(i=>i is SingleLauncherItem s?LauncherAggregateContext.ToEntry(s):new LauncherEntry(i.Id,i.Name,"folder:"+i.Id,CustomIcon:i.CustomIcon){Folder=i as FolderLauncherItem,Multi=i as MultiLauncherItem}).ToList()??[];
}
