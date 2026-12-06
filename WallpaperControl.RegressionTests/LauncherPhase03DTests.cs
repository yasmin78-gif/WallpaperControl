extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;
using System.Diagnostics;
internal static class LauncherPhase03DTests
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    internal static T Field<T>(object value,string name)=>(T)value.GetType().GetField(name,Private)!.GetValue(value)!;
    internal static void Pump(Task task) {var timer=Stopwatch.StartNew();while(!task.IsCompleted){Application.DoEvents();Thread.Sleep(1);if(timer.ElapsedMilliseconds>45000)throw new TimeoutException();}task.GetAwaiter().GetResult();Application.DoEvents();}
    internal static T Wait<T>(Task<T> task){Pump(task);return task.GetAwaiter().GetResult();}
    internal static void Run(Action<bool,string> check){Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());Domain(check);Popup(check);Gestures(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(120000))throw new TimeoutException("Phase 03D isolated UI suite");if(error!=null)throw new Exception("Phase 03D",error);}
    internal sealed class Store(string path):App.ILauncherDocumentStore
    {
        readonly App.LauncherRegistryDocumentStore inner=new(path);internal bool Fail;
        public string Identity=>inner.Identity;public IDisposable Acquire()=>inner.Acquire();public App.LauncherStoredValue? Read()=>inner.Read();public void Write(string json){if(Fail)throw new IOException("Synthetic failure");inner.Write(json);}
    }
    internal sealed class Fixture:IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N"),Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal readonly Store Storage;internal readonly App.LauncherManagedAssets Assets;internal App.LauncherAggregateContext Context;
        internal Fixture(string language="de"){Directory.CreateDirectory(Root);Storage=new(Key);Assets=new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));using(var k=Registry.CurrentUser.CreateSubKey(Key)){k.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings {Enabled=true}));k.SetValue("OtherWidgetSentinel","unchanged");}using(var repo=Repository()) {if(!repo.Initialize(new(){Widgets=Enumerable.Range(0,3).Select(i=>new App.LauncherWidgetSettings {Id=Guid.NewGuid(),Name="Schnellstarter "+(i+1),Enabled=true}).ToList()}).Confirmed)throw new IOException();}Language=language;Context=Open();Wait(Context.InitializeAsync());}
        internal readonly string Language;internal int Starts;
        internal App.LauncherAggregateContext Open(bool show=false)=>App.LauncherAggregateContext.CreateIsolated(Key,Root,Storage,showWindows:show,language:Language,start:_=>Starts++);
        internal App.LauncherRepository Repository()=>new(Storage,new App.LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets);
        internal App.LauncherSettings Project(Guid id)=>Context.ProjectWidget(id);
        internal void External(Action<App.LauncherDocument> change){using var repo=Repository();var state=repo.Load();if(!repo.Commit(state.Version!,d=>{change(d);return App.LauncherOperationDecision.Applied;}).Confirmed)throw new IOException();Wait(Context.RefreshAsync());}
        public void Dispose(){Pump(Context.StopAsync());Registry.CurrentUser.DeleteSubKeyTree(Key,false);if(Directory.Exists(Root))Directory.Delete(Root,true);}
    }
    internal static readonly string Output=Path.GetFullPath("docs/validation/quicklauncher-03d");
    internal static object? Invoke(object value,string name,params object?[] args)=>value.GetType().GetMethod(name,Private)!.Invoke(value,args);
    internal static void Until(Func<bool> ready){var timer=Stopwatch.StartNew();while(!ready()){Application.DoEvents();Thread.Sleep(1);if(timer.ElapsedMilliseconds>10000)throw new TimeoutException("Synthetic popup/operation");}Application.DoEvents();}
    internal static string Raw(Fixture f)=>App.LauncherDocumentJson.Write(f.Context.State.GetDocument()!);
    internal static int Backups(Fixture f)=>Directory.GetDirectories(Path.Combine(f.Root,"Backups")).Length;
    internal static IEnumerable<App.LauncherItem> All(IEnumerable<App.LauncherItem> items){foreach(var i in items){yield return i;if(i is App.FolderLauncherItem folder)foreach(var child in All(folder.Content.Items))yield return child;}}
    internal static Fixture Seed(string language="de")
    {
        var f=new Fixture(language);File.WriteAllText(Path.Combine(f.Root,"synthetic.exe"),"Never executed: isolated start adapter");Directory.CreateDirectory(Path.Combine(f.Root,"Icons"));string icon=Path.Combine(f.Root,"Icons","synthetic.png");using(var image=new Bitmap(48,48)){using var g=Graphics.FromImage(image);g.Clear(Color.MediumPurple);g.FillEllipse(Brushes.Gold,10,10,28,28);image.Save(icon);}
        f.External(d=>{d.Widgets=d.Widgets.Take(2).ToList();var w=d.Widgets[0];w.Name="Synthetische Sammlung";w.Enabled=true;w.Locked=true;w.Geometry.Width=350;w.Geometry.Height=350;w.Presentation.LegacyLayout=false;w.Presentation.Columns=3;
        App.SingleLauncherItem Single(string name)=>new(){Id=Guid.NewGuid(),Name=name,CustomIcon=icon,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Program,Target=Path.Combine(f.Root,"synthetic.exe"),Arguments="--fixture",WorkingDirectory=f.Root}};
        w.Root.Items=[Single("Editor"),Single("Werkzeug"),new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Projekte",Content=new(){Items=[Single("Projekt A"),Single("Projekt B"),new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Unterordner",Content=new(){Items=[Single("Detail")]}}]}},new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Ablage",Content=new(){Items=[Single("Notiz A"),Single("Notiz B")]}},new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Leer"},Single("Terminal"),Single("Notizen"),Single("Hilfsprogramm")];});f.Context.Feedback=_=>{};return f;
    }
    internal static App.LauncherWidgetForm Window(Fixture f,bool dark=true)
    {
        var form=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[0].Id),f.Language,_=>{},_=>throw new IOException("No legacy writes"),()=>{});var area=Screen.PrimaryScreen!.WorkingArea;form.Location=new(area.Left+40,Math.Max(area.Top,area.Bottom-370));form.ApplyTheme(dark);form.Show();Application.DoEvents();return form;
    }
    internal static List<(RectangleF Bounds,App.LauncherEntry? Entry)> Cells(App.LauncherWidgetForm form){using var image=form.RenderBitmap();return Field<List<(RectangleF Bounds,App.LauncherEntry? Entry)>>(form,"cells");}
    internal static PointF Center(RectangleF r)=>new(r.Left+r.Width/2,r.Top+r.Height/2);
    internal static void Mouse(App.LauncherWidgetForm form,string method,PointF p)=>Invoke(form,method,new MouseEventArgs(MouseButtons.Left,1,(int)p.X,(int)p.Y,0));
    internal static void Click(App.LauncherWidgetForm form,Guid id){var cell=Cells(form).First(c=>c.Entry?.Id==id);Mouse(form,"OnMouseDown",Center(cell.Bounds));Mouse(form,"OnMouseUp",Center(cell.Bounds));Application.DoEvents();}
    internal static void Open(App.LauncherWidgetForm form,Guid id){Invoke(form,"NavigateFolder",id);Application.DoEvents();}
    internal static void Settle(Fixture f,App.LauncherWidgetForm root){Pump(f.Context.DrainAsync());Until(()=>!Field<bool>(root,"structuralPending"));}
    internal static void Drag(App.LauncherWidgetForm source,Guid id,App.LauncherWidgetForm target,PointF targetLogical)
    {
        var from=Cells(source).First(c=>c.Entry?.Id==id);Mouse(source,"OnMouseDown",Center(from.Bounds));var screen=target.PointToScreen(new((int)(targetLogical.X*Field<App.CalendarViewport>(target,"viewport").Scale),(int)(targetLogical.Y*Field<App.CalendarViewport>(target,"viewport").Scale)));var client=source.PointToClient(screen);float scale=Field<App.CalendarViewport>(source,"viewport").Scale;var p=new PointF(client.X/scale,client.Y/scale);Mouse(source,"OnMouseMove",p);Mouse(source,"OnMouseUp",p);
    }
    internal static void Domain(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en"})using(var f=Seed(language))
        {
            var c=f.Context;var w=c.Widgets[0];var folder=w.Root.Items.OfType<App.FolderLauncherItem>().First();string original=App.LauncherOperations.Fingerprint(folder);string other=JsonSerializer.Serialize(c.Widgets[1]);int count=c.Widgets.Count;int backups=Backups(f);var result=Wait(c.DuplicateFolderAsync(w.Id,c.State.Version,folder));var items=c.Widgets[0].Root.Items;int index=items.FindIndex(i=>i.Id==folder.Id);var copy=(App.FolderLauncherItem)items[index+1];
            check(result.Confirmed&&c.Widgets.Count==count&&copy.Name==folder.Name+(language=="de"?" (Kopie)":" (Copy)"),"Folder duplication copies only selected subtree with localized suffix");
            check(App.LauncherOperations.Fingerprint(items[index])==original&&JsonSerializer.Serialize(c.Widgets[1])==other,"Folder duplication leaves original and other widget exact");
            var oldIds=All([folder]).Select(i=>i.Id).ToHashSet();var newIds=All([copy]).Select(i=>i.Id).ToArray();check(newIds.Length==oldIds.Count&&newIds.Distinct().Count()==newIds.Length&&!newIds.Any(oldIds.Contains),"All nested copied identities renewed globally");
            check(All([copy]).OfType<App.SingleLauncherItem>().All(i=>File.Exists(i.CustomIcon))&&Backups(f)==backups+1,"Copied resources remain shared and protected; one transaction");
            string stable=Raw(f);f.Storage.Fail=true;result=Wait(c.DuplicateFolderAsync(w.Id,c.State.Version,folder));f.Storage.Fail=false;check(!result.Confirmed&&Raw(f)==stable,"Failed subtree duplication leaves entire collection unchanged");
        }
        using(var f=Seed())
        {
            var c=f.Context;var w=c.Widgets[0];var folder=w.Root.Items.OfType<App.FolderLauncherItem>().First(x=>x.Name=="Ablage");var moved=folder.Content.Items[0];var remaining=folder.Content.Items[1];string kept=App.LauncherOperations.Fingerprint(remaining);int index=w.Root.Items.FindIndex(i=>i.Id==folder.Id),backups=Backups(f);long revision=c.State.Version!.Revision;
            check(Wait(c.MoveTreeAsync(w.Id,c.State.Version,folder.Id,moved.Id,w.Id,w.Root.Items.Count)).Confirmed,"Move out of two-entry folder succeeds");var current=c.Widgets[0];check(current.Root.Items[index].Id==remaining.Id&&current.Root.Items.Last().Id==moved.Id&&App.LauncherOperations.Locate(current,folder.Id)==null,"Folder dissolves in place while moved entry reaches requested insertion position");
            check(App.LauncherOperations.Fingerprint(current.Root.Items[index])==kept&&c.State.Version!.Revision==revision+1&&Backups(f)==backups+1,"Dissolution preserves all remaining properties in same atomic revision/backup");
            var empty=current.Root.Items.OfType<App.FolderLauncherItem>().Single(x=>x.Name=="Leer");var entry=new App.LauncherEntry(Guid.NewGuid(),"Erster Inhalt",Path.Combine(f.Root,"synthetic.exe"));check(Wait((c.ProjectWidget(w.Id).Binding! with {ContainerId=empty.Id}).AddAsync(entry)).Confirmed,"First filling of intentional empty folder accepted");
            check(App.LauncherOperations.Locate(c.Widgets[0],empty.Id)?.Item is App.FolderLauncherItem one&&one.Content.Items.Count==1,"First-filled one-entry folder is not globally dissolved");
        }
        using(var f=Seed())
        {
            var c=f.Context;var w=c.Widgets[0];var folder=w.Root.Items.OfType<App.FolderLauncherItem>().Single(x=>x.Name=="Ablage");var leaf=(App.SingleLauncherItem)folder.Content.Items[0];var retained=folder.Content.Items[1];int index=w.Root.Items.FindIndex(x=>x.Id==folder.Id);check(Wait(c.ProjectWidget(w.Id).Binding!.RemoveAsync(App.LauncherAggregateContext.ToEntry(leaf))).Confirmed&&c.Widgets[0].Root.Items[index].Id==retained.Id,"Deleting a child dissolves only its reduced containing folder");
        }
        using(var f=Seed())
        {
            var c=f.Context;f.External(d=>{var outer=(App.FolderLauncherItem)d.Widgets[0].Root.Items[2];outer.Content.Items=outer.Content.Items.Skip(1).ToList();});var w=c.Widgets[0];var outer=(App.FolderLauncherItem)w.Root.Items[2];var source=(App.SingleLauncherItem)outer.Content.Items[0];var subtree=(App.FolderLauncherItem)outer.Content.Items[1];string exact=App.LauncherOperations.Fingerprint(subtree);check(Wait(c.ProjectWidget(w.Id).Binding!.RemoveAsync(App.LauncherAggregateContext.ToEntry(source))).Confirmed&&App.LauncherOperations.Fingerprint(c.Widgets[0].Root.Items[2])==exact,"Remaining nested folder is promoted with complete exact subtree");
        }
        using(var f=Seed())
        {
            var c=f.Context;var w=c.Widgets[0];var folder=(App.FolderLauncherItem)w.Root.Items[3];string stable=Raw(f);var version=c.State.Version;f.Storage.Fail=true;var result=Wait(c.MoveTreeAsync(w.Id,version,folder.Id,folder.Content.Items[0].Id,w.Id,0));f.Storage.Fail=false;check(!result.Confirmed&&Raw(f)==stable,"Failed move plus dissolution commits no partial structure");
            check(Wait(c.MoveTreeAsync(w.Id,c.State.Version,folder.Id,folder.Content.Items[0].Id,folder.Id,2)).Confirmed&&App.LauncherOperations.Locate(c.Widgets[0],folder.Id)?.Item is App.FolderLauncherItem intact&&intact.Content.Items.Count==2,"Reordering within folder never dissolves it");check(!Wait(c.MoveTreeAsync(w.Id,version,folder.Id,folder.Content.Items[0].Id,w.Id,0)).Confirmed,"Stale structural gesture remains strictly rejected");
        }
    }
    internal static void Popup(Action<bool,string> check)
    {
        foreach(bool dark in new[]{false,true})using(var f=Seed())using(var root=Window(f,dark))
        {
            var c=f.Context;var w=c.Widgets[0];var folder=(App.FolderLauncherItem)w.Root.Items[2];string stable=Raw(f);int backups=Backups(f);using var before=root.RenderBitmap();Open(root,folder.Id);var popup=root.MiniForChecks!;
            using var after=root.RenderBitmap();check(root.CurrentContainerId==w.Id&&popup.CurrentContainerId==folder.Id&&before.Size==after.Size,"Root remains root and unchanged size while mini shows folder");check(root.Visible&&popup.Visible&&c.Widgets.Count==2&&Raw(f)==stable&&Backups(f)==backups,"Popup opening creates no persistent widget/position/transaction");
            var p=Field<App.LauncherSettings>(popup,"settings");check(p.Style==w.Presentation.Style&&p.IconSize==w.Presentation.IconSize&&p.ShowNames==w.Presentation.ShowNames,"Mini inherits style icon size and names from owner");check(popup.Height!=root.Height&&Screen.FromControl(popup).WorkingArea.Contains(popup.Bounds)&&!popup.Bounds.IntersectsWith(root.Bounds),$"Automatic mini dimensions fit actual work area popup={popup.Bounds} root={root.Bounds} work={Screen.FromControl(popup).WorkingArea}");
            var nested=folder.Content.Items.OfType<App.FolderLauncherItem>().Single();Open(popup,nested.Id);var child=popup.MiniForChecks!;check(child.CurrentContainerId==nested.Id&&popup.CurrentContainerId==folder.Id&&root.CurrentContainerId==w.Id,"Subfolder opens child mini while parent and root containers remain intact");Invoke(child,"NavigateBack");check(child.IsDisposed&&popup.MiniForChecks==null&&popup.CurrentContainerId==folder.Id,"Mini back closes child branch without replacing root or parent");
            Open(root,folder.Id);check(root.MiniForChecks==null&&popup.IsDisposed,"Repeated click on same root folder closes and disposes mini");Open(root,folder.Id);popup=root.MiniForChecks!;Open(root,w.Root.Items[3].Id);check(popup.IsDisposed&&root.MiniForChecks?.CurrentContainerId==w.Root.Items[3].Id,"Opening another folder replaces old mini");
            Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),false,true,Field<IntPtr>(root,"foregroundAtOpen"));check(root.MiniForChecks==null,"Escape dismisses popup");Open(root,folder.Id);Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,false,Field<IntPtr>(root,"foregroundAtOpen"));check(root.MiniForChecks==null,"Outside click dismisses popup");
            Open(root,folder.Id);Invoke(root,"CheckMiniDismissal",Point.Empty,false,false,new IntPtr(424242));check(root.MiniForChecks==null,"Foreground/focus change dismisses popup without drag");
            Open(root,folder.Id);popup=root.MiniForChecks!;var leaf=folder.Content.Items.OfType<App.SingleLauncherItem>().First();Click(popup,leaf.Id);check(f.Starts==1&&root.MiniForChecks==null&&popup.IsDisposed,"Single click launches once via isolated adapter then closes mini");
            Open(root,folder.Id);popup=root.MiniForChecks!;int duplicateWidget=0;root.DuplicateWidget=()=>duplicateWidget++;var entry=Cells(root).First(x=>x.Entry?.Id==folder.Id).Entry!;Invoke(root,"PopulateMenu",entry);var menu=Field<ContextMenuStrip>(root,"menu");menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherDuplicate","de")).PerformClick();Settle(f,root);check(duplicateWidget==0&&c.Widgets.Count==2&&c.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().Count()==4,"Folder context-menu Duplicate never calls widget duplication");
            Invoke(root,"PopulateMenu",(object?)null);check(Field<ContextMenuStrip>(root,"menu").Items[0].Text==App.Localization.Get("LauncherDuplicate","de"),"Widget context menu retains widget duplication");
            root.DuplicateWidget=null;Invoke(root,"CloseMini");int handlers=HandlerCount(c);for(int i=0;i<30;i++){Open(root,folder.Id);Invoke(root,"CloseMini");}check(HandlerCount(c)==handlers&&root.MiniForChecks==null,"Repeated open/close does not accumulate aggregate handlers or live minis");
            Open(root,folder.Id);popup=root.MiniForChecks!;check(Wait(c.SetWidgetEnabledAsync(w.Id,c.State.Version,true,false)).Confirmed,"Owner disable commits centrally");Until(()=>root.MiniForChecks==null);check(popup.IsDisposed,"Owner disable closes its mini");
        }
        foreach(int dpi in new[]{96,120,144,192})foreach(var area in new[]{new Rectangle(0,0,1920,1080),new Rectangle(-1280,-100,1280,720),new Rectangle(0,0,320,240)})
        {
            var settings=new App.LauncherSettings{Columns=3,IconSize=64};int width=App.LauncherMiniLayout.Width(settings,30,area.Width,dpi);var size=new Size(Math.Min(area.Width,(int)Math.Ceiling(width*dpi/96f)),Math.Min(area.Height,300));foreach(var anchor in new[]{new Rectangle(area.Left,area.Top,60,60),new Rectangle(area.Right-60,area.Bottom-60,60,60)}){var point=App.LauncherMiniLayout.Position(anchor,size,area);check(area.Contains(new Rectangle(point,size)),"Popup placement fits monitor bounds at "+dpi+" DPI including negative origin");}
        }
    }
    internal static int HandlerCount(App.LauncherAggregateContext c)=>c.GetType().GetField("Changed",Private)?.GetValue(c) is Delegate d?d.GetInvocationList().Length:0;
    internal static void CombineGesture(Fixture f,App.LauncherWidgetForm root,Guid first,Guid second,bool cancel=false,bool actualDialog=false)
    {
        var cells=Cells(root);var source=cells.First(x=>x.Entry?.Id==first);var target=cells.First(x=>x.Entry?.Id==second);Mouse(root,"OnMouseDown",Center(source.Bounds));Mouse(root,"OnMouseMove",new(target.Bounds.Left+1,target.Bounds.Top+target.Bounds.Height/2));var drag=Field<App.LauncherInternalDrag>(root,"itemPointer");var view=Field<App.CalendarViewport>(root,"viewport");var w=f.Context.Widgets[0];drag.Update(Center(target.Bounds),0,w,cells,view.ContentBounds,null,root.CurrentContainerId);drag.Update(Center(target.Bounds),550,w,cells,view.ContentBounds,null,root.CurrentContainerId);Mouse(root,"OnMouseMove",Center(target.Bounds));
        root.FolderEditorForChecks=actualDialog?null:_=>cancel?null:new(){Id=Guid.NewGuid(),Name="Neue Gruppe"};using var timer=new System.Windows.Forms.Timer{Interval=30};if(actualDialog){timer.Tick+=(_,_)=>{var dialog=Application.OpenForms.OfType<App.LauncherFolderForm>().FirstOrDefault(d=>ReferenceEquals(d.Owner,root));if(dialog==null)return;timer.Stop();if(cancel){dialog.DialogResult=DialogResult.Cancel;dialog.Close();}else {var save=Descendants(dialog).OfType<Button>().Single(b=>b.Text==App.Localization.Get("LauncherSave","de"));save.PerformClick();}};timer.Start();}
        Mouse(root,"OnMouseUp",Center(target.Bounds));Settle(f,root);
    }
    internal static IEnumerable<Control> Descendants(Control c){foreach(Control child in c.Controls){yield return child;foreach(var n in Descendants(child))yield return n;}}
    internal static void Gestures(Action<bool,string> check)
    {
        using(var f=Seed())using(var root=Window(f))
        {
            var c=f.Context;var w=c.Widgets[0];var folder=(App.FolderLauncherItem)w.Root.Items[2];Open(root,folder.Id);var popup=root.MiniForChecks!;var first=folder.Content.Items[0];var from=Cells(popup).First(x=>x.Entry?.Id==first.Id);Mouse(popup,"OnMouseDown",Center(from.Bounds));Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,false,new IntPtr(424242));check(root.MiniForChecks==popup,"Mini survives bounds/focus loss while shared drag is active");Invoke(popup,"CancelInternalPointer");
            var rootCell=Cells(root).First(x=>x.Entry?.Id==w.Root.Items[1].Id);Drag(popup,first.Id,root,new(rootCell.Bounds.Left+1,rootCell.Bounds.Top+10));Settle(f,root);check(c.Widgets[0].Root.Items[1].Id==first.Id&&f.Starts==0,"Popup-to-root drag inserts at actual requested root position without launch");
            var moved=w.Root.Items[0];var newTarget=Cells(popup).Last();Drag(root,moved.Id,popup,Center(newTarget.Bounds));Settle(f,root);check(App.LauncherOperations.Container(c.Widgets[0],folder.Id)!.Items.Any(i=>i.Id==moved.Id),"Root-to-open-mini drop uses the mini container");
            var pc=Cells(popup).Where(x=>x.Entry!=null).ToArray();var lead=pc[0].Entry!;var end=pc[^1];Drag(popup,lead.Id,popup,new(end.Bounds.Right-1,end.Bounds.Top+end.Bounds.Height/2));Settle(f,root);check(App.LauncherOperations.Container(c.Widgets[0],folder.Id)!.Items.Last().Id==lead.Id,"Internal popup reorder shares stable-ID writer");
        }
        using(var f=Seed())using(var root=Window(f))
        {
            var c=f.Context;var w=c.Widgets[0];var f2=(App.FolderLauncherItem)w.Root.Items[3];Open(root,f2.Id);var popup=root.MiniForChecks!;var target=Cells(root).Last();Drag(popup,f2.Content.Items[0].Id,root,Center(target.Bounds));Settle(f,root);check(App.LauncherOperations.Locate(c.Widgets[0],f2.Id)==null&&popup.IsDisposed&&root.MiniForChecks==null,"Dissolution closes popup anchored to removed wrapper");
        }
        foreach(bool cancel in new[]{false,true})using(var f=Seed())using(var root=Window(f))
        {
            var c=f.Context;var w=c.Widgets[0];string stable=Raw(f);CombineGesture(f,root,w.Root.Items[0].Id,w.Root.Items[1].Id,cancel,actualDialog:true);check(cancel?Raw(f)==stable:c.Widgets[0].Root.Items[0] is App.FolderLauncherItem created&&created.Content.Items.Count==2,"Actual modal folder dialog "+(cancel?"cancel":"save")+" gives correct atomic outcome");
            check(Field<App.LauncherInternalDrag?>(root,"itemPointer")==null&&!root.Capture&&!Field<System.Windows.Forms.Timer>(root,"internalTimer").Enabled&&Field<string?>(root,"hover")==null,"Modal completion clears pointer capture timer and hover");
            if(cancel)CombineGesture(f,root,w.Root.Items[0].Id,w.Root.Items[1].Id,false);var folder=c.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().First(x=>x.Name=="Neue Gruppe"||x.Content.Items.Any(i=>i.Id==w.Root.Items[0].Id));var extra=c.Widgets[0].Root.Items.OfType<App.SingleLauncherItem>().First();var cell=Cells(root).First(x=>x.Entry?.Id==folder.Id);Drag(root,extra.Id,root,Center(cell.Bounds));Settle(f,root);check(App.LauncherOperations.Container(c.Widgets[0],folder.Id)!.Items.Any(i=>i.Id==extra.Id)&&f.Starts==0,"Next drag works immediately after real modal completion without restart");
            var stale=Field<App.LauncherSettings>(root,"settings").Clone();f.External(d=>d.Widgets[1].Name="Unrelated change");typeof(App.LauncherWidgetForm).GetField("settings",Private)!.SetValue(root,stale);var remaining=Cells(root).First(x=>x.Entry!=null);Mouse(root,"OnMouseDown",Center(remaining.Bounds));check(Field<App.LauncherInternalDrag>(root,"itemPointer").Version==c.State.Version,"New gesture refreshes cached global capability instead of self-cancelling");Invoke(root,"CancelInternalPointer");
        }
        Visual(check);
    }
    internal static void Visual(Action<bool,string> check)
    {
        using var f=Seed();using var root=Window(f);var c=f.Context;var w=c.Widgets[0];var folder=(App.FolderLauncherItem)w.Root.Items[2];Open(root,folder.Id);var popup=root.MiniForChecks!;CaptureFamily(root,"01-main-and-mini.png");var nested=folder.Content.Items.OfType<App.FolderLauncherItem>().Single();Open(popup,nested.Id);CaptureFamily(root,"02-subfolder.png");Invoke(popup.MiniForChecks!,"NavigateBack");var cell=Cells(popup).First(x=>x.Entry!=null);Mouse(popup,"OnMouseDown",Center(cell.Bounds));var target=Cells(root).First(x=>x.Entry!=null);var screen=root.PointToScreen(Point.Round(new PointF(target.Bounds.Left+1,target.Bounds.Top+10)));var client=popup.PointToClient(screen);Mouse(popup,"OnMouseMove",new(client.X,client.Y));CaptureFamily(root,"03-drag-from-mini.png");Invoke(popup,"CancelInternalPointer");Invoke(root,"CloseMini");var f2=(App.FolderLauncherItem)c.Widgets[0].Root.Items[3];check(Wait(c.MoveTreeAsync(w.Id,c.State.Version,f2.Id,f2.Content.Items[0].Id,w.Id,c.Widgets[0].Root.Items.Count)).Confirmed,"Visual dissolution fixture uses real atomic operation");Application.DoEvents();CaptureFamily(root,"04-dissolved-folder.png");var current=(App.FolderLauncherItem)c.Widgets[0].Root.Items[2];check(Wait(c.DuplicateFolderAsync(w.Id,c.State.Version,current)).Confirmed,"Visual duplicate fixture uses real subtree operation");Application.DoEvents();CaptureFamily(root,"05-folder-duplicate.png");
        File.WriteAllText(Path.Combine(Output,"preview.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,SchemaVersion=2,NoProductionFactory=true,NoRealProgramsStarted=true,PopupIsTransient=true},new JsonSerializerOptions{WriteIndented=true}));
    }
    internal static void CaptureFamily(App.LauncherWidgetForm root,string name)
    {
        Directory.CreateDirectory(Output);foreach(var form in new[]{root,root.MiniForChecks}.Where(x=>x!=null)){Invoke(form!,"RequestIcons");Until(()=>Field<HashSet<string>>(form!,"pending").Count==0);}
        using var main=root.RenderBitmap();var mini=root.MiniForChecks;using var popup=mini?.RenderBitmap();using var image=new Bitmap(main.Width+200,main.Height+330);using(var g=Graphics.FromImage(image)){g.Clear(Color.FromArgb(29,33,40));if(popup!=null&&mini!=null)g.DrawImage(popup,40+mini.Left-root.Left,300+mini.Top-root.Top);g.DrawImage(main,40,300);}image.Save(Path.Combine(Output,name));
    }
}
