namespace WallpaperControl;
internal enum LauncherDropKind {None,Reorder,IntoFolder,ToParent,WaitingForFolder,Combine,Invalid}
internal sealed record LauncherDropTarget(LauncherDropKind Kind,Guid ContainerId,int Index,Guid? TargetId=null,RectangleF Bounds=default);
internal sealed class LauncherInternalDrag
{
    internal const int Threshold=6,DwellMilliseconds=550,ScrollEdge=24,ScrollStep=16,TickMilliseconds=40;
    private readonly PointF start;
    private Guid? dwellTarget;
    private long dwellStart;
    internal Guid SourceId {get;}
    internal Guid ContainerId {get;}
    internal LauncherVersion Version {get;}
    internal bool Dragging {get;private set;}
    internal LauncherDropTarget Target {get;private set;}=new(LauncherDropKind.None,Guid.Empty,0);
    internal LauncherInternalDrag(Guid source,Guid container,LauncherVersion version,PointF start){SourceId=source;ContainerId=container;Version=version;this.start=start;}
    internal void Update(PointF p,long milliseconds,LauncherWidgetSettings w,IReadOnlyList<(RectangleF Bounds,LauncherEntry? Entry)> cells,RectangleF content,Guid? parent,Guid? viewedContainer=null,LauncherWidgetSettings? sourceWidget=null)
    {
        if(!Dragging&&Math.Max(Math.Abs(p.X-start.X),Math.Abs(p.Y-start.Y))<Threshold)return;Dragging=true;
        Guid view=viewedContainer??ContainerId;
        var source=LauncherOperations.Container(sourceWidget??w,ContainerId)?.Items.FirstOrDefault(i=>i.Id==SourceId);
        var hit=cells.Select((c,i)=>(Cell:c,Index:i)).FirstOrDefault(c=>c.Cell.Bounds.Contains(p));
        Target=new(LauncherDropKind.None,view,0);
        if(source==null){Target=new(LauncherDropKind.Invalid,view,0);dwellTarget=null;return;}
        if(parent is Guid up&&p.X>=0&&p.X<42&&p.Y>=0&&p.Y<54){Target=new(LauncherDropKind.ToParent,up,LauncherOperations.Container(w,up)?.Items.Count??0,Bounds:new(2,2,38,48));dwellTarget=null;return;}
        if(!content.Contains(p)){dwellTarget=null;return;}if(hit.Cell.Bounds==RectangleF.Empty){Target=new(LauncherDropKind.Reorder,view,LauncherOperations.Container(w,view)?.Items.Count??0);dwellTarget=null;return;}
        var entry=hit.Cell.Entry;var box=hit.Cell.Bounds;
        if(entry?.Id==SourceId){Target=entry.Folder!=null&&new RectangleF(box.X+box.Width*.25f,box.Y+box.Height*.15f,box.Width*.5f,box.Height*.65f).Contains(p)?new(LauncherDropKind.Invalid,view,0,entry.Id,box):new(LauncherDropKind.Reorder,view,hit.Index,entry.Id,new(box.Left,box.Top,0,box.Height));dwellTarget=null;return;}
        var center=new RectangleF(box.X+box.Width*.25f,box.Y+box.Height*.15f,box.Width*.5f,box.Height*.65f);
        if(entry!=null&&center.Contains(p))
        {
            if(entry.Folder is {} folder){bool valid=source is not FolderLauncherItem||!LauncherOperations.PathTo(w,folder.Id).Contains(source.Id);Target=new(valid?LauncherDropKind.IntoFolder:LauncherDropKind.Invalid,folder.Id,folder.Content.Items.Count,folder.Id,box);dwellTarget=null;return;}
            if(source is SingleLauncherItem&&entry.Multi==null){if(dwellTarget!=entry.Id){dwellTarget=entry.Id;dwellStart=milliseconds;}Target=new(milliseconds-dwellStart>=DwellMilliseconds?LauncherDropKind.Combine:LauncherDropKind.WaitingForFolder,view,hit.Index,entry.Id,box);return;}
        }
        dwellTarget=null;bool after=entry!=null&&(p.Y>=box.Top+box.Height*.8f||p.Y>=box.Top+box.Height*.15f&&p.X>box.Left+box.Width/2);int index=hit.Index+(after?1:0);Target=new(LauncherDropKind.Reorder,view,index,entry?.Id,new(after?box.Right:box.Left,box.Top,0,box.Height));
    }
    internal void Invalidate(){Target=Target with{Kind=LauncherDropKind.Invalid};}
    internal static int ScrollDelta(PointF p,RectangleF content,bool canScroll)=>!canScroll||p.X<content.Left||p.X>content.Right||p.Y<content.Top||p.Y>content.Bottom?0:p.Y<content.Top+ScrollEdge?-ScrollStep:p.Y>content.Bottom-ScrollEdge?ScrollStep:0;
}
