using System.Text.Json;
using System.Text;
namespace WallpaperControl;
internal sealed partial class LauncherAggregateContext
{
    internal static string WidgetFingerprint(LauncherWidgetSettings widget)=>LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(widget)));
    internal Task<LauncherCommitResult> CreateWidgetAsync(LauncherVersion? version,Guid id,Rectangle workArea)
        =>Enqueue(()=>Execute(version,d=>
        {
            if(!AllowsWidgetStructureChanges)return LauncherOperationDecision.Reject("ActivationContractUpgradeRequired");
            if(id==Guid.Empty||d.Widgets.Any(w=>w.Id==id))return LauncherOperationDecision.Reject("DuplicateWidgetId");
            string title=Localization.Get("LauncherTitle",Language);string name=title;int n=2;
            while(d.Widgets.Any(w=>w.Name==name))name=title+" "+n++;
            var location=NewWidgetPosition(d,workArea);
            d.Widgets.Add(new() { Id=id,Name=name,Enabled=true,Geometry=new() { X=location.X,Y=location.Y },Root=new() });
            return LauncherOperationDecision.Applied;
        },requireFlat:false),Rejected);
    internal Task<LauncherCommitResult> RemoveWidgetAsync(Guid id,LauncherVersion? version,string expectedFingerprint)
        =>Enqueue(()=>
        {
            var result=Execute(version,d=>
            {
                if(!AllowsWidgetStructureChanges)return LauncherOperationDecision.Reject("ActivationContractUpgradeRequired");
                var w=d.Widgets.FirstOrDefault(w=>w.Id==id);
                if(w==null||WidgetFingerprint(w)!=expectedFingerprint)return LauncherOperationDecision.Reject("WidgetChanged");
                d.Widgets.Remove(w);return LauncherOperationDecision.Applied;
            },requireFlat:false);
            if(result.Confirmed) {CancelPresentation(id);Publish(State,result);}return result;
        },Rejected);
    internal Task<LauncherCommitResult> SetWidgetEnabledAsync(Guid id,LauncherVersion? version,bool was,bool enabled)
        =>Enqueue(()=>
        {
            var result=Execute(version,d=>
            {
                var w=d.Widgets.FirstOrDefault(w=>w.Id==id);if(w==null||w.Enabled!=was)return LauncherOperationDecision.Reject("WidgetChanged");
                w.Enabled=enabled;return LauncherOperationDecision.Applied;
            },requireFlat:false);
            if(result.Confirmed) {CancelPresentation(id);Publish(State,result);}return result;
        },Rejected);
    private static Point NewWidgetPosition(LauncherDocument document,Rectangle area)
    {
        if(area.Width<120||area.Height<120)area=new(0,0,1200,900);
        var occupied=document.Widgets.Select(w=>new Rectangle((int)w.Geometry.X,(int)w.Geometry.Y,w.Presentation.Columns*(w.Presentation.ShowNames?99:76)+44,Math.Min((int)w.Presentation.MaximumHeight,79+((w.Root.Items.Count+1+w.Presentation.Columns-1)/w.Presentation.Columns)*(w.Presentation.ShowNames?78:50)))).ToArray();
        for(int y=area.Top+16;y<=area.Bottom-157;y+=48)for(int x=area.Left+16;x<=area.Right-440;x+=48)
            if(occupied.All(r=>!r.IntersectsWith(new Rectangle(x,y,440,157))))return new(x,y);
        return new(area.Left+16+(document.Widgets.Count*32)%Math.Max(1,area.Width-64),area.Top+16+(document.Widgets.Count*32)%Math.Max(1,area.Height-64));
    }
}
