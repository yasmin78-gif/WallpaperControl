using System.Text.Json;
using System.Text;
namespace WallpaperControl;
internal sealed partial class LauncherAggregateContext
{
    internal static string WidgetFingerprint(LauncherWidgetSettings widget)=>LauncherBackupStore.Hash(Encoding.UTF8.GetBytes(LauncherDocumentJson.Fingerprint(widget)));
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
    internal Task<LauncherCommitResult> DuplicateWidgetAsync(Guid sourceId,LauncherVersion? version,Rectangle workArea,int dpi=96)
        =>Enqueue(()=>
        {
            Guid created=Guid.Empty;
            var result=Execute(version,d=>
            {
                if(!AllowsWidgetStructureChanges)return LauncherOperationDecision.Reject("ActivationContractUpgradeRequired");
                var source=d.Widgets.FirstOrDefault(w=>w.Id==sourceId);
                if(source==null||!CanPresentWidget(source))return LauncherOperationDecision.Reject("MissingOwner");
                // Clone latest confirmed tree under the writer gate; overlays never enter this path.
                var copy=LauncherDocumentJson.Duplicate(source);copy.Name=CopyName(source.Name,d,Language);copy.Enabled=true;copy.Locked=false;
                var point=NewWidgetPosition(d,workArea,copy,dpi);copy.Geometry.X=point.X;copy.Geometry.Y=point.Y;d.Widgets.Add(copy);created=copy.Id;
                return LauncherOperationDecision.Applied;
            },requireFlat:false);
            if(result.Confirmed&&created!=Guid.Empty) {result=result with {CreatedWidgetId=created};Publish(State,result);}
            return result;
        },Rejected);
    private static string CopyName(string title,LauncherDocument document,string language)
        =>CopyName(title,document.Widgets.Select(w=>w.Name),language);
    private static string CopyName(string title,IEnumerable<string> names,string language)
    {
        string word=Localization.Get("LauncherCopyWord",language);
        string stem=System.Text.RegularExpressions.Regex.Replace(title,@" \("+System.Text.RegularExpressions.Regex.Escape(word)+@"(?: [0-9]+)?\)$","");
        for(int number=1;;number++)
        {
            string suffix=" ("+word+(number==1?"":" "+number)+")";int limit=LauncherAppearance.MaximumTitleLength-suffix.Length;
            string start=stem;var elements=System.Globalization.StringInfo.ParseCombiningCharacters(stem);
            if(start.Length>limit)start=stem[..elements.LastOrDefault(index=>index<=limit)];
            if(string.IsNullOrWhiteSpace(start))start=Localization.Get("LauncherTitle",language);
            string candidate=start+suffix;if(!LauncherAppearance.ValidTitle(candidate))candidate=Localization.Get("LauncherTitle",language)+suffix;
            if(LauncherAppearance.ValidTitle(candidate)&&!names.Contains(candidate))return candidate;
        }
    }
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
    private static Point NewWidgetPosition(LauncherDocument document,Rectangle area,LauncherWidgetSettings? template=null,int dpi=96)
    {
        if(area.Width<120||area.Height<120)area=new(0,0,1200,900);
        float scale=Math.Clamp(dpi,48,768)/96f;
        Size SizeOf(LauncherWidgetSettings w)
        {
            var p=w.Presentation;var settings=new LauncherSettings {ShowNames=p.ShowNames,Columns=p.Columns,IconSize=(int)p.IconSize,LegacyLayout=p.LegacyLayout,LogicalSize=new((int)w.Geometry.Width,(int)w.Geometry.Height)};
            int width=LauncherAppearance.Width(settings),columns=LauncherAppearance.EffectiveColumns(settings,width);
            int height=p.LegacyLayout?Math.Min((int)p.MaximumHeight,Math.Max(120,(p.ShowTitle?54:28)+25+((w.Root.Items.Count+columns)/columns)*LauncherAppearance.CellHeight(settings))):(int)w.Geometry.Height;
            return new(Math.Min(area.Width,(int)Math.Ceiling(width*scale)),Math.Min(area.Height,(int)Math.Ceiling(height*scale)));
        }
        var size=SizeOf(template??new());var occupied=document.Widgets.Select(w=>new Rectangle((int)w.Geometry.X,(int)w.Geometry.Y,SizeOf(w).Width,SizeOf(w).Height)).ToArray();
        for(int y=area.Top+16;y<=area.Bottom-size.Height;y+=32)for(int x=area.Left+16;x<=area.Right-size.Width;x+=32)
            if(occupied.All(r=>!r.IntersectsWith(new Rectangle(new Point(x,y),size))))return new(x,y);
        return LauncherAppearance.VisibleLocation(new(area.Left+16+(document.Widgets.Count*32)%Math.Max(1,area.Width-64),area.Top+16+(document.Widgets.Count*32)%Math.Max(1,area.Height-64)),size,area);
    }
}
