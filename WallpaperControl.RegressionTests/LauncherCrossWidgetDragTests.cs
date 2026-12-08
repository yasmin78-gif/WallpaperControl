extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static partial class LauncherConversionTests
{
    // Focused release gate; the complete native OLE suite remains unchanged.
    internal static void RunDragDomain(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());DragDomain(check);DragSafety(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(240000))throw new TimeoutException("Phase06 domain/safety suite");if(error!=null)throw new Exception("Phase06 domain/safety",error);
    }
    internal static void RunDrag(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());DragDomain(check);DragSafety(check);DragUi(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(240000))throw new TimeoutException("Phase06 suite");if(error!=null)throw new Exception("Phase06",error);
    }
    static App.LauncherTreeDrop Request(Fixture f,App.LauncherWidgetSettings source,Guid from,App.LauncherItem item,App.LauncherWidgetSettings target,Guid into,bool copy,Guid? anchor=null,bool after=false,bool combine=false)
        =>new(Guid.NewGuid(),source.Id,from,item.Id,App.LauncherOperations.Fingerprint(item),target.Id,into,anchor,after,copy,combine,"Gemeinsamer Ordner");
    static IEnumerable<Guid> Ids(App.LauncherItem item){yield return item.Id;if(item is App.FolderLauncherItem f)foreach(var i in f.Content.Items)foreach(var id in Ids(i))yield return id;if(item is App.MultiLauncherItem m)foreach(var j in m.Jobs)yield return j.Id;}
    static string WithoutIds(App.LauncherItem item){var node=JsonNode.Parse(App.LauncherOperations.Fingerprint(item))!;void Walk(JsonNode? n){if(n is JsonObject o)foreach(var key in o.Select(p=>p.Key).ToArray()){if(key=="Id")o[key]=Guid.Empty.ToString();else Walk(o[key]);}else if(n is JsonArray a)foreach(var child in a)Walk(child);}Walk(node);return node.ToJsonString();}
    static void DragDomain(Action<bool,string> check)
    {
        foreach(bool copy in new[]{false,true})foreach(bool cross in new[]{false,true})foreach(int type in new[]{0,1,2})using(var f=Example())
        {
            var c=f.Context;var source=c.Widgets[0];var folder=Selected(f);var item=folder.Content.Items[type];var target=cross?c.Widgets[1]:source;Guid into=cross?target.Id:source.Id;string before=App.LauncherOperations.Fingerprint(item),appearance=Json(new{target.Presentation,target.Geometry});var ids=Ids(item).ToHashSet();
            var request=Request(f,source,folder.Id,item,target,into,copy);var result=Wait(c.DropTreeAsync(request));check(result.Confirmed,"Atomic drag supports single/folder/multi and copy/move within/across widgets");
            var stored=c.Widgets.Single(w=>w.Id==target.Id).Root.Items.Last();check(copy?!Ids(stored).Any(ids.Contains):Ids(stored).SequenceEqual(Ids(item)),"Copy renews every active child/job ID; move preserves all IDs");
            check(copy?App.LauncherOperations.Locate(c.Widgets.Single(w=>w.Id==source.Id),item.Id)!=null:App.LauncherOperations.Container(c.Widgets.Single(w=>w.Id==source.Id),folder.Id)?.Items.All(i=>i.Id!=item.Id)==true,"Source is retained only for copy");
            var actualTarget=c.Widgets.Single(w=>w.Id==target.Id);check(Json(new{actualTarget.Presentation,actualTarget.Geometry})==appearance&&f.Starts==0,"Drag leaves widget appearance unchanged and starts no program");
            check(WithoutIds(stored)==WithoutIds(item),"All nested properties, resources and options survive copy/move unchanged");
            string raw=Raw(f);check(!Wait(c.DropTreeAsync(request)).Confirmed&&Raw(f)==raw,"Duplicate session cannot perform a second transaction");
            if(copy){var clone=stored;f.External(d=>App.LauncherOperations.Locate(d.Widgets.Single(w=>w.Id==target.Id),clone.Id)!.Value.Item.Name="Kopie geändert");check(App.LauncherOperations.Fingerprint(App.LauncherOperations.Locate(c.Widgets.Single(w=>w.Id==source.Id),item.Id)!.Value.Item)==before,"Editing deep copy leaves original unchanged");}
        }
        foreach(bool copy in new[]{false,true})using(var f=Example())
        {
            var c=f.Context;var source=c.Widgets[0];var folder=Selected(f);string raw=Raw(f);
            check(!Wait(c.DropTreeAsync(Request(f,source,source.Id,folder,source,folder.Id,copy))).Confirmed&&Raw(f)==raw,"Both copy and move reject folder self-container");
            var child=folder.Content.Items.OfType<App.FolderLauncherItem>().Single();check(!Wait(c.DropTreeAsync(Request(f,source,source.Id,folder,source,child.Id,copy))).Confirmed&&Raw(f)==raw,"Both copy and move reject own descendants");
            var other=c.Widgets[1];check(!Wait(c.DropTreeAsync(Request(f,source,source.Id,folder,other,Guid.NewGuid(),copy))).Confirmed&&Raw(f)==raw,"Removed target never changes confirmed source");
            var request=Request(f,source,source.Id,folder,other,other.Id,copy,Guid.NewGuid());check(!Wait(c.DropTreeAsync(request)).Confirmed&&Raw(f)==raw,"Removed insertion anchor cannot reuse stale index");
            f.Storage.Fail=true;check(!Wait(c.DropTreeAsync(Request(f,source,source.Id,folder,other,other.Id,copy))).Confirmed&&Raw(f)==raw,"Failed aggregate write preserves both widgets");f.Storage.Fail=false;
            request=Request(f,source,folder.Id,folder.Content.Items[0],other,other.Id,copy);f.External(d=>d.Widgets[1].Name="Zwischenzeitlich geändert");check(Wait(c.DropTreeAsync(request)).Confirmed,"Unrelated revision change is revalidated by stable source/target identities");
        }
        foreach(bool copy in new[]{false,true})using(var f=Example(1,1))
        {
            var c=f.Context;var source=c.Widgets[0];var folder=Selected(f);var item=folder.Content.Items[0];var target=c.Widgets[1];f.External(d=>d.Widgets[1].Root.Items.Add(Single("Zielstarter")));target=c.Widgets[1];var anchor=target.Root.Items.Last();
            var result=Wait(c.DropTreeAsync(Request(f,source,folder.Id,item,target,target.Id,copy,anchor.Id,combine:true)));check(result.Confirmed,"Cross-widget folder formation is one transaction");var formed=c.Widgets.Single(w=>w.Id==target.Id).Root.Items.OfType<App.FolderLauncherItem>().Last();check(formed.Content.Items.Count==2&&formed.Content.Items[0].Id==anchor.Id,"Folder formation preserves target-first order");
        }
        using(var f=Example())
        {
            var c=f.Context;var source=c.Widgets[0];var item=source.Root.Items[0];string raw=Raw(f);int backups=Backups(f);check(Wait(c.DropTreeAsync(Request(f,source,source.Id,item,source,source.Id,false,item.Id))).Status==App.LauncherCommitStatus.Unchanged&&Raw(f)==raw&&Backups(f)==backups,"No-op move causes no revision or backup");
            var clock=new LauncherPhase04Tests.Clock();c.ConfigureMultiForChecks((_,_)=>Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),clock.Delay);var multi=Selected(f).Content.Items.OfType<App.MultiLauncherItem>().Single();var run=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);
            var target=c.Widgets[1];check(Wait(c.DropTreeAsync(Request(f,source,source.Id,item,target,target.Id,false))).ErrorCode=="LauncherDragRunning","Running source owner safely blocks cross-widget move");
            check(Wait(c.DropTreeAsync(Request(f,source,source.Id,item,target,target.Id,true))).Confirmed,"Running source can be copied without transferring execution state");var copied=c.Widgets.Single(w=>w.Id==target.Id).Root.Items.OfType<App.FolderLauncherItem>().Last().Content.Items.OfType<App.MultiLauncherItem>().Single();check(c.MultiRunner.Status(copied.Id)==null&&!c.StartMulti(multi.Id).Started,"Copy has no progress/results and original running-ID guard remains");for(int i=0;i<multi.Jobs.Count-1;i++)clock.Next();check(!Wait(run.Completion).Canceled,"Drag never cancels original sequence or programs");
        }
    }
    static void DragUi(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en","fr","es","ja"})foreach(bool dark in new[]{false,true})using(var f=Example(3,0,language))using(var source=Window(f,dark))using(var target=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[1].Id),language,_=>{},_=>{},()=>{}))
        {
            source.Location=new(30,40);target.Location=new(650,40);target.ApplyTheme(dark);target.Show();Application.DoEvents();var item=f.Context.Widgets[0].Root.Items.Last();var cell=Cells(source).Single(x=>x.Entry?.Id==item.Id);Mouse(source,"OnMouseDown",Center(cell.Bounds));var session=Field<Guid>(source,"dragSession");var data=new DataObject();data.SetData(App.LauncherWidgetForm.InternalDragFormat,false,session.ToString("N"));
            var at=Cells(target).First().Bounds;var point=target.PointToScreen(new((int)at.Left+1,(int)at.Top+15));var e=new DragEventArgs(data,0,point.X,point.Y,DragDropEffects.Move|DragDropEffects.Copy,DragDropEffects.None);
            Invoke(target,"OnDragEnter",e);check(e.Effect==DragDropEffects.Move,"Actual OLE Enter accepts authenticated cross-widget move");
            e=new(data,8,point.X,point.Y,e.AllowedEffect,DragDropEffects.None);Invoke(target,"OnDragOver",e);check(e.Effect==DragDropEffects.Copy,"Actual OLE Over immediately switches Ctrl mode to copy");
            if(language=="de"){Directory.CreateDirectory("docs/validation/quicklauncher-06");using var bitmap=target.RenderBitmap();bitmap.Save("docs/validation/quicklauncher-06/"+(dark?"02-copy-dark.png":"01-copy-light.png"));}
            e=new(data,0,point.X,point.Y,e.AllowedEffect,DragDropEffects.None);Invoke(target,"OnDragDrop",e);Pump(f.Context.DrainAsync());check(e.Effect==DragDropEffects.Move&&App.LauncherOperations.Locate(f.Context.Widgets[1],item.Id)!=null&&f.Starts==0,"Drop-time modifier overrides earlier Ctrl state without accidental launch");
            string raw=Raw(f);Invoke(target,"OnDragDrop",e);Pump(f.Context.DrainAsync());check(Raw(f)==raw,"Repeated OLE Drop after completion is rejected");
            var foreign=new DataObject();foreign.SetData(App.LauncherWidgetForm.InternalDragFormat,false,Guid.NewGuid().ToString("N"));e=new(foreign,8,point.X,point.Y,e.AllowedEffect,DragDropEffects.Copy);Invoke(target,"OnDragEnter",e);check(e.Effect==DragDropEffects.None,"Foreign internal nonce cannot become an external file drop");
        }
        DragMatrix(check);
        DragDpi(check);
        foreach(string mode in new[]{"move","copy","cancel"})NativeOle(check,mode);
        DragVisuals(check);
    }
    [DllImport("user32.dll")]static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
    [DllImport("user32.dll")]static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
    static void NativeOle(Action<bool,string> check,string mode)
    {
        using var f=Example();using var source=Window(f);using var target=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[1].Id),"de",_=>{},_=>{},()=>{});source.Location=new(25,40);target.Location=new(700,40);target.Show();Application.DoEvents();
        var item=f.Context.Widgets[0].Root.Items.Last();var cell=Cells(source).Single(x=>x.Entry?.Id==item.Id);var original=Cursor.Position;var p=Center(cell.Bounds);Cursor.Position=source.PointToScreen(Point.Round(p));
        string raw=Raw(f);using var timer=new System.Windows.Forms.Timer{Interval=80};int stage=0;bool timeout=false;timer.Tick+=(_,_)=>{stage++;if(stage==1){var b=Cells(target).First().Bounds;Cursor.Position=target.PointToScreen(new((int)b.Left+2,(int)b.Top+16));}else if(stage==2&&mode=="copy")keybd_event(17,0,0,UIntPtr.Zero);else if(stage==2&&mode=="cancel"){keybd_event(27,0,0,UIntPtr.Zero);}else if(stage==3)mouse_event(4,0,0,0,UIntPtr.Zero);else if(stage>40){timeout=true;keybd_event(27,0,0,UIntPtr.Zero);keybd_event(27,0,2,UIntPtr.Zero);}};
        try{mouse_event(2,0,0,0,UIntPtr.Zero);Application.DoEvents();Mouse(source,"OnMouseDown",p);Invoke(source,"MoveInternalPointer",new PointF(p.X+12,p.Y));timer.Start();Invoke(source,"StartInternalOle");timer.Stop();Pump(f.Context.DrainAsync());var destination=f.Context.Widgets[1];check(!timeout&&(mode=="cancel"?Raw(f)==raw:mode=="copy"?destination.Root.Items.Any(i=>i.Name==item.Name&&i.Id!=item.Id)&&App.LauncherOperations.Locate(f.Context.Widgets[0],item.Id)!=null:App.LauncherOperations.Locate(destination,item.Id)!=null),"Native Windows DoDragDrop handles "+mode+" across real isolated window handles");check(f.Starts==0,"Native drag never executes a real program");}
        finally{timer.Stop();mouse_event(4,0,0,0,UIntPtr.Zero);keybd_event(27,0,2,UIntPtr.Zero);keybd_event(17,0,2,UIntPtr.Zero);Cursor.Position=original;Invoke(source,"CancelInternalPointer");}
    }
    static void DragVisuals(Action<bool,string> check)
    {
        string output="docs/validation/quicklauncher-06";Directory.CreateDirectory(output);
        foreach(bool dark in new[]{false,true})foreach(string mode in new[]{"move-folder","copy-multi","combine","invalid","mini-cross"})using(var f=Example())using(var root=Window(f,dark))using(var target=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[1].Id),"de",_=>{},_=>{},()=>{}))
        {
            f.External(d=>d.Widgets[1].Root.Items.Add(Single("Zielstarter")));root.Apply(f.Context.ProjectWidget(f.Context.Widgets[0].Id),"de");target.Apply(f.Context.ProjectWidget(f.Context.Widgets[1].Id),"de");root.Location=new(25,40);target.Location=new(700,40);target.ApplyTheme(dark);target.Show();Application.DoEvents();var source=root;var destination=target;var folder=Selected(f);App.LauncherItem item=folder;
            if(mode=="copy-multi"){Open(root,folder.Id);source=root.MiniForChecks!;item=folder.Content.Items.OfType<App.MultiLauncherItem>().Single();}
            if(mode=="combine")item=f.Context.Widgets[0].Root.Items.Last();
            if(mode=="mini-cross"){Open(root,folder.Id);source=root.MiniForChecks!;item=folder.Content.Items[0];var top=(App.FolderLauncherItem)f.Context.Widgets[1].Root.Items[0];Open(target,top.Id);destination=target.MiniForChecks!;}
            if(mode=="invalid")destination=root;
            var cell=Cells(source).Single(x=>x.Entry?.Id==item.Id);Mouse(source,"OnMouseDown",Center(cell.Bounds));if(mode=="invalid")Invoke(source,"MoveInternalPointer",new PointF(Center(cell.Bounds).X+12,Center(cell.Bounds).Y));source.FolderEditorForChecks=_=>new(){Id=Guid.NewGuid(),Name="Widgetübergreifende Gruppe"};
            var data=new DataObject();data.SetData(App.LauncherWidgetForm.InternalDragFormat,false,Field<Guid>(source,"dragSession").ToString("N"));var box=mode=="combine"?Cells(destination).Single(x=>x.Entry?.Name=="Zielstarter").Bounds:Cells(destination).First().Bounds;var local=mode is "combine" or "invalid"?Center(box):new PointF(box.Left+1,box.Top+15);var point=destination.PointToScreen(Point.Round(local));var e=new DragEventArgs(data,mode=="copy-multi"?8:0,point.X,point.Y,DragDropEffects.Copy|DragDropEffects.Move,DragDropEffects.None);
            Invoke(destination,"OnDragOver",e);if(mode=="combine"){var until=Environment.TickCount64+600;while(Environment.TickCount64<until){Application.DoEvents();Thread.Sleep(5);}Invoke(destination,"OnDragOver",e);}
            using(var left=source.RenderBitmap())using(var right=destination.RenderBitmap())using(var combined=new Bitmap(left.Width+right.Width+24,Math.Max(left.Height,right.Height)+24)){using var g=Graphics.FromImage(combined);g.Clear(dark?Color.FromArgb(20,25,30):Color.WhiteSmoke);g.DrawImageUnscaled(left,0,12);g.DrawImageUnscaled(right,left.Width+24,12);combined.Save(Path.Combine(output,mode+(dark?"-dark.png":"-light.png")));}
            if(mode=="invalid"){check(e.Effect==DragDropEffects.None,"Invalid self-folder target is visibly forbidden");Invoke(source,"CancelInternalPointer");}
            else{Invoke(destination,"OnDragDrop",e);Pump(f.Context.DrainAsync());check(e.Effect!=DragDropEffects.None,"Synthetic visual scenario commits intended "+mode);}
        }
    }
    static void DragMatrix(Action<bool,string> check)
    {
        foreach(bool cross in new[]{false,true})foreach(bool fromMini in new[]{false,true})foreach(bool toMini in new[]{false,true})foreach(bool copy in new[]{false,true})using(var f=Example())using(var root=Window(f))using(var other=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[1].Id),"de",_=>{},_=>{},()=>{}))
        {
            root.Location=new(20,40);other.Location=new(700,40);other.Show();Application.DoEvents();
            var source=root;var folder=Selected(f);if(fromMini){Open(root,folder.Id);source=root.MiniForChecks!;}
            var target=cross?other:root;
            if(toMini){if(cross){var top=(App.FolderLauncherItem)f.Context.Widgets[1].Root.Items[0];Open(other,top.Id);target=other.MiniForChecks!;Open(target,((App.FolderLauncherItem)top.Content.Items[0]).Id);target=target.MiniForChecks!;}else{if(root.MiniForChecks==null)Open(root,folder.Id);target=root.MiniForChecks!;if(fromMini){Open(target,folder.Content.Items.OfType<App.FolderLauncherItem>().Single().Id);target=target.MiniForChecks!;}}}
            var sourceItems=App.LauncherOperations.Container(f.Context.Widgets[0],source.CurrentContainerId!.Value)!.Items;var item=fromMini?sourceItems[0]:sourceItems.Last();var cell=Cells(source).Single(x=>x.Entry?.Id==item.Id);Mouse(source,"OnMouseDown",Center(cell.Bounds));
            var data=new DataObject();data.SetData(App.LauncherWidgetForm.InternalDragFormat,false,Field<Guid>(source,"dragSession").ToString("N"));var box=Cells(target).First().Bounds;var point=target.PointToScreen(new((int)box.Left+1,(int)box.Top+15));var e=new DragEventArgs(data,copy?8:0,point.X,point.Y,DragDropEffects.Copy|DragDropEffects.Move,DragDropEffects.None);
            Invoke(target,"OnDragOver",e);check(e.Effect==(copy?DragDropEffects.Copy:DragDropEffects.Move),"Root/mini and own/foreign family matrix provides correct OLE effect");
            Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,false,new IntPtr(424242));Invoke(other,"CheckMiniDismissal",new Point(-9999,-9999),true,false,new IntPtr(424242));check((!fromMini||!source.IsDisposed)&&(!toMini||!target.IsDisposed),"Both relevant mini families survive drag focus/bounds changes");
            Guid container=target.CurrentContainerId!.Value,owner=(cross?f.Context.Widgets[1]:f.Context.Widgets[0]).Id;
            Invoke(target,"OnDragDrop",e);Pump(f.Context.DrainAsync());var stored=App.LauncherOperations.Container(f.Context.Widgets.Single(w=>w.Id==owner),container)!;
            check(copy?stored.Items.Any(i=>i.Name==item.Name&&i.Id!=item.Id):stored.Items.Any(i=>i.Id==item.Id),"Every root/mini source-destination combination stores exact intended move/copy");
            check(f.Starts==0,"Matrix drag never triggers click launch");
        }
    }
    static void DragDpi(Action<bool,string> check)
    {
        foreach(int fromDpi in new[]{96,120,144,192})foreach(int toDpi in new[]{96,120,144,192})using(var f=Example())using(var source=Window(f))using(var target=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[1].Id),"de",_=>{},_=>{},()=>{}))
        {
            source.Location=new(20,40);target.Location=new(700,40);target.Show();Application.DoEvents();using var a=source.RenderBitmap(dpi:fromDpi);using var b=target.RenderBitmap(dpi:toDpi);source.ClientSize=a.Size;target.ClientSize=b.Size;
            var item=f.Context.Widgets[0].Root.Items.Last();var cell=Cells(source).Single(x=>x.Entry?.Id==item.Id);Invoke(source,"BeginInternalPointer",cell.Entry!,Center(cell.Bounds));using var sourceLayout=source.RenderBitmap(dpi:fromDpi);using var targetLayout=target.RenderBitmap(dpi:toDpi);var data=new DataObject();data.SetData(App.LauncherWidgetForm.InternalDragFormat,false,Field<Guid>(source,"dragSession").ToString("N"));var box=Field<List<(RectangleF Bounds,App.LauncherEntry? Entry)>>(target,"cells").First().Bounds;var point=target.PointToScreen(new((int)((box.Left+1)*toDpi/96f),(int)((box.Top+15)*toDpi/96f)));var e=new DragEventArgs(data,8,point.X,point.Y,DragDropEffects.Copy|DragDropEffects.Move,DragDropEffects.None);
            var scaleBefore=Field<App.CalendarViewport>(target,"viewport").Scale;var contentBefore=Field<App.CalendarViewport>(target,"viewport").ContentBounds;var localBefore=target.PointToClient(point);Invoke(target,"OnDragOver",e);var pointer=Field<App.LauncherInternalDrag>(source,"itemPointer");check(scaleBefore==toDpi/96f&&e.Effect==DragDropEffects.Copy&&pointer.Target.Index==0&&pointer.Target.TargetId==f.Context.Widgets[1].Root.Items[0].Id,"Synthetic mixed-DPI OLE hit-test resolves stable logical insertion anchor "+fromDpi+"→"+toDpi);
            Invoke(source,"EndInternalPointer");Pump(f.Context.DrainAsync());check(f.Context.Widgets[1].Root.Items[0].Name==item.Name&&f.Context.Widgets[1].Root.Items[0].Id!=item.Id,"Mixed-DPI drop preserves selected before-anchor placement");
        }
    }
}
