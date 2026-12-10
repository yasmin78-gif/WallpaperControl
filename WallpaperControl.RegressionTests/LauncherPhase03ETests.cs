extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static class LauncherPhase03ETests
{
    static readonly string Output=Path.GetFullPath("docs/validation/quicklauncher-03e");
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null;
        var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());LauncherMiniAnimationTests.Run(check);Domain(check);Placement(check);Lifecycle(check);BlankClicks(check);Drags(check);RemovalDialogs(check);ExtraFamilyChecks(check);Visual(check);}catch(Exception ex){error=ex;}}){IsBackground=true};
        thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(180000))throw new TimeoutException("Phase 03E isolated UI suite");if(error!=null)throw new Exception("Phase 03E",error);
    }
    internal static Fixture Nested(string language="de")
    {
        var f=Seed(language);
        f.External(d=>
        {
            var sample=(App.SingleLauncherItem)d.Widgets[0].Root.Items[0];
            App.SingleLauncherItem S(string name)=>new(){Id=Guid.NewGuid(),Name=name,CustomIcon=sample.CustomIcon,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Program,Target=sample.LaunchTarget.Target,Arguments="--isolated",WorkingDirectory=f.Root}};
            App.FolderLauncherItem F(string name,params App.LauncherItem[] items)=>new(){Id=Guid.NewGuid(),Name=name,Content=new(){Items=items.ToList()}};
            d.Widgets[0].Root.Items[2]=F("Projekte",S("Projekt A"),S("Projekt B"),F("Entwicklung",S("Werkzeug A"),S("Werkzeug B"),F("Unterordner",S("Detail A"),S("Detail B"),F("Vierte Ebene",S("Detail C")))),F("Anderer Zweig",S("Notiz")));
        });return f;
    }
    static App.FolderLauncherItem FirstFolder(IEnumerable<App.LauncherItem> items)=>items.OfType<App.FolderLauncherItem>().First();
    internal static App.LauncherWidgetForm[] Cascade(Fixture f,App.LauncherWidgetForm root,int depth=3)
    {
        var result=new List<App.LauncherWidgetForm>{root};IEnumerable<App.LauncherItem> items=f.Context.Widgets[0].Root.Items;
        for(int i=0;i<depth;i++){var folder=FirstFolder(items);Click(result[^1],folder.Id);Until(()=>result[^1].MiniForChecks!=null);result.Add(result[^1].MiniForChecks??throw new Exception("Missing cascade level "+i));items=folder.Content.Items;}
        return result.ToArray();
    }
    internal static App.FolderLauncherItem Folder(Fixture f,App.LauncherWidgetForm form)=>(App.FolderLauncherItem)App.LauncherOperations.Locate(f.Context.Widgets[0],form.CurrentContainerId!.Value)!.Value.Item;
    static void Domain(Action<bool,string> check)
    {
        foreach(int count in new[]{0,1,3})foreach(bool keep in new[]{false,true})using(var f=Nested())
        {
            var c=f.Context;f.External(d=>{var folder=FirstFolder(d.Widgets[0].Root.Items);folder.Content.Items=folder.Content.Items.Take(count).ToList();});
            var w=c.Widgets[0];var folder=FirstFolder(w.Root.Items);int index=w.Root.Items.IndexOf(folder),backups=Backups(f);var expected=folder.Content.Items.Select(App.LauncherOperations.Fingerprint).ToArray();string other=JsonSerializer.Serialize(c.Widgets[1]);var originalIds=All(w.Root.Items).Select(i=>i.Id).ToHashSet();long revision=c.State.Version!.Revision;
            var result=Wait(c.RemoveFolderAsync(w.Id,c.State.Version,folder,keep));var current=c.Widgets[0];
            check(result.Confirmed&&App.LauncherOperations.Locate(current,folder.Id)==null,"Folder removal is confirmed for empty/single/filled and both choices");
            check(keep?current.Root.Items.Skip(index).Take(count).Select(App.LauncherOperations.Fingerprint).SequenceEqual(expected):!All(current.Root.Items).Any(i=>All(folder.Content.Items).Any(old=>old.Id==i.Id)),"Keep-entries preserves exact order and complete properties; delete removes only subtree");
            check(All(current.Root.Items).Select(i=>i.Id).Distinct().Count()==All(current.Root.Items).Count()&&All(current.Root.Items).All(i=>originalIds.Contains(i.Id))&&JsonSerializer.Serialize(c.Widgets[1])==other,"Removal creates no identities or duplicates and leaves unrelated family exact");
            check(Backups(f)==backups+1&&c.State.Version!.Revision==revision+1&&All(folder.Content.Items).OfType<App.SingleLauncherItem>().All(i=>File.Exists(i.CustomIcon)),"Removal and promotion share one revision/backup and never clean resources");
        }
        foreach(bool keep in new[]{false,true})using(var f=Nested())
        {
            var c=f.Context;var folder=FirstFolder(c.Widgets[0].Root.Items);string stable=Raw(f);var version=c.State.Version;f.Storage.Fail=true;var result=Wait(c.RemoveFolderAsync(c.Widgets[0].Id,version,folder,keep));f.Storage.Fail=false;
            check(!result.Confirmed&&Raw(f)==stable,"Persistence failure publishes no partial folder removal or promoted children");
            f.External(d=>d.Widgets[1].Name="New revision");stable=Raw(f);check(!Wait(c.RemoveFolderAsync(c.Widgets[0].Id,version,folder,keep)).Confirmed&&Raw(f)==stable,"Stale removal remains strictly rejected");
        }
    }
    static void Placement(Action<bool,string> check)
    {
        foreach(int dpi in new[]{96,120,144,192})foreach(var work in new[]{new Rectangle(0,0,1920,1080),new Rectangle(-1920,-200,1920,1080),new Rectangle(0,0,800,600)})
        {
            var owner=new Rectangle(work.Left+10,work.Bottom-220,260,200);var firstArea=App.LauncherMiniLayout.Available(owner,work);var size=new Size(Math.Min(220,firstArea.Width),Math.Min(160,firstArea.Height));var first=new Rectangle(App.LauncherMiniLayout.Position(owner,size,firstArea),size);var ancestors=new List<Rectangle>{first,owner};
            for(int i=0;i<4;i++)
            {
                var area=App.LauncherMiniLayout.CascadeArea(ancestors[0],ancestors,work,dpi);check(!area.IsEmpty&&work.Contains(area)&&!area.IntersectsWith(owner),"Cascade placement stays in negative/positive work area and preserves root at "+dpi+" DPI");
                var nextSize=new Size(Math.Min((int)(210*dpi/96f),area.Width),Math.Min((int)(160*dpi/96f),area.Height));var rect=new Rectangle(App.LauncherMiniLayout.CascadePosition(ancestors[0],nextSize,area),nextSize);check(work.Contains(rect),"Cascade window fits available area without depth-two limit");ancestors.Insert(0,rect);
            }
        }
        var dpiOwner=new Rectangle(10,200,350,200);var workArea=new Rectangle(0,0,1000,1000);
        check(App.LauncherMiniLayout.Available(dpiOwner,workArea,192).Top>dpiOwner.Bottom&&App.LauncherMiniLayout.Available(dpiOwner,workArea,96).Bottom<dpiOwner.Top,"High-DPI minimum viewport skips unusable top strip and uses available lower space");
        check(App.LauncherMiniLayout.Available(new(0,0,300,200),new(0,0,300,200),192).IsEmpty,"No usable physical area yields no popup instead of zero-content high-DPI window");
        var parent=new Rectangle(300,100,200,200);var areaRight=App.LauncherMiniLayout.CascadeArea(parent,[parent,new Rectangle(10,700,250,250)],new(0,0,1600,1000),96);check(areaRight.Left>parent.Right,"Child prefers free right side");
        parent=new(1300,100,250,250);var areaLeft=App.LauncherMiniLayout.CascadeArea(parent,[parent,new Rectangle(1300,700,250,250)],new(0,0,1600,1000),96);check(areaLeft.Right<parent.Left,"Child falls back to free left side at right monitor edge");
    }
    static void Lifecycle(Action<bool,string> check)
    {
        foreach(bool dark in new[]{false,true})using(var f=Nested())using(var root=Window(f,dark))
        {
            string stable=Raw(f);int backups=Backups(f),handlers=HandlerCount(f.Context);var chain=Cascade(f,root,4);
            check(chain.Length==5&&chain.All(w=>w.Visible)&&chain.Select(w=>w.CurrentContainerId).Distinct().Count()==5,"At least four folder levels are simultaneously visible, root unchanged");
            check(Raw(f)==stable&&Backups(f)==backups&&f.Context.Widgets.Count==2,"Cascade creates no persisted widget IDs positions or transactions");
            check(chain.Skip(1).All(w=>Field<App.LauncherSettings>(w,"settings").ShowNames==Field<App.LauncherSettings>(root,"settings").ShowNames&&Field<App.LauncherSettings>(w,"settings").Style==Field<App.LauncherSettings>(root,"settings").Style),"Every cascade level inherits owner presentation");
            foreach(var form in chain){Invoke(root,"CheckMiniDismissal",form.PointToScreen(new(25,65)),false,false,form.Handle);check(root.FamilySurfaces.Count()==5,"Focus transition inside family never closes cascade");}
            Invoke(root,"CheckMiniDismissal",chain[2].PointToScreen(new(25,65)),true,false,chain[2].Handle);check(root.FamilySurfaces.Count()==5,"Click inside any ancestor is not outside click");
            Invoke(root,"CheckMiniDismissal",Point.Empty,false,true,root.Handle);check(chain[4].IsDisposed&&!chain[3].IsDisposed&&root.FamilySurfaces.Count()==4,"Escape closes only deepest level");
            Invoke(root,"CheckMiniDismissal",Point.Empty,false,true,root.Handle);check(root.FamilySurfaces.Count()==4,"Held Escape does not drain multiple cascade levels");
            Invoke(root,"CheckMiniDismissal",Point.Empty,false,false,root.Handle);Invoke(root,"CheckMiniDismissal",Point.Empty,false,true,root.Handle);check(chain[3].IsDisposed&&root.FamilySurfaces.Count()==3,"Next Escape closes next deepest level");
            var parentFolder=Folder(f,chain[1]);var alternate=parentFolder.Content.Items.OfType<App.FolderLauncherItem>().Last();Click(chain[1],alternate.Id);Until(()=>chain[1].MiniForChecks?.CurrentContainerId==alternate.Id);check(chain[2].IsDisposed&&!chain[1].IsDisposed&&chain[1].MiniForChecks?.CurrentContainerId==alternate.Id,"Sibling switch replaces only descendant branch");
            var branch=chain[1].MiniForChecks!;Mouse(branch,"OnMouseDown",new(branch.Width-16,20));check(branch.IsDisposed&&!chain[1].IsDisposed&&root.MiniForChecks==chain[1],"Closing mini retains parent and root");
            Invoke(root,"CloseMini");chain=Cascade(f,root,3);
            var repeated=Message.Create(root.Handle,0x100,new IntPtr(0x1B),new IntPtr(1L<<30));Invoke(root,"ProcessCmdKey",repeated,Keys.Escape);check(root.FamilySurfaces.Count()==4,"Native keyboard autorepeat does not drain cascade");
            var press=Message.Create(root.Handle,0x100,new IntPtr(0x1B),IntPtr.Zero);Invoke(root,"ProcessCmdKey",press,Keys.Escape);check(chain[3].IsDisposed&&root.FamilySurfaces.Count()==3,"Native Escape closes one deepest level");
            Invoke(root,"CloseMini");chain=Cascade(f,root,3);var deepest=chain[^1];var leaf=Folder(f,deepest).Content.Items.OfType<App.SingleLauncherItem>().First();Click(deepest,leaf.Id);check(f.Starts==1&&root.MiniForChecks==null&&chain.Skip(1).All(w=>w.IsDisposed),"Successful deep program start closes entire cascade exactly once");
            chain=Cascade(f,root,3);Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,false,root.Handle);check(root.MiniForChecks==null&&chain.Skip(1).All(w=>w.IsDisposed),"Outside click closes complete cascade");
            for(int i=0;i<30;i++){chain=Cascade(f,root,3);Invoke(root,"CloseMini");if(chain.Skip(1).Any(w=>!w.IsDisposed))throw new Exception("Orphan cascade");}check(HandlerCount(f.Context)==handlers,"Thirty nested open/close cycles retain no aggregate handlers or orphan minis");
            chain=Cascade(f,root,3);check(Wait(f.Context.SetWidgetEnabledAsync(f.Context.Widgets[0].Id,f.Context.State.Version,true,false)).Confirmed,"Owner disable persists centrally");Until(()=>root.MiniForChecks==null);check(chain.Skip(1).All(w=>w.IsDisposed),"Owner disable disposes every descendant");
        }
        using(var f=Nested())
        {
            var root=Window(f);var chain=Cascade(f,root,3);root.Dispose();check(chain.All(w=>w.IsDisposed),"Owner dispose cannot leave orphan cascade windows");
        }
    }
    static void BlankClicks(Action<bool,string> check)
    {
        foreach(bool unlocked in new[]{false,true})using(var f=Nested())
        {
            if(unlocked)f.External(d=>d.Widgets[0].Locked=false);int saves=0;
            using var root=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[0].Id),"de",_=>saves++,_=>throw new Exception("Legacy write"),()=>{});
            var work=Screen.PrimaryScreen!.WorkingArea;root.Location=new(work.Left+40,work.Bottom-370);root.Show();Application.DoEvents();var chain=Cascade(f,root,3);string stable=Raw(f);var blank=new PointF(80,root.Height-40);
            Mouse(root,"OnMouseDown",blank);check(root.MiniForChecks!=null,"Free-space mouse down alone does not close cascade");Mouse(root,"OnMouseUp",blank);check(root.MiniForChecks==null&&chain.Skip(1).All(w=>w.IsDisposed)&&Raw(f)==stable&&f.Starts==0&&saves==0,"Simple blank click closes only family without launch structure or position save");
            chain=Cascade(f,root,3);var origin=root.Location;Point syntheticCursor=new(100,100);
            typeof(App.WidgetDragHandler).GetField("cursorPosition",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(Field<App.WidgetDragHandler>(root,"drag"),(Func<Point>)(()=>syntheticCursor));
            Mouse(root,"OnMouseDown",blank);syntheticCursor=new(120,100);Mouse(root,"OnMouseMove",new(blank.X+20,blank.Y));Mouse(root,"OnMouseUp",new(blank.X+20,blank.Y));check(root.MiniForChecks!=null&&Raw(f)==stable,"Blank drag gesture is not a blank click, locked or movable");
            check(unlocked?root.Left==origin.X+20&&saves==1:root.Location==origin&&saves==0,"Real synthetic widget drag moves only unlocked root and publishes position once");
            Invoke(root,"CloseMini");
        }
        using(var f=Nested())
        {
            f.External(d=>d.Widgets[0].Locked=false);int resized=0;using var root=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[0].Id),"de",_=>{},_=>throw new Exception(),()=>{},(_,_,_)=>resized++);root.Location=new(40,700);root.Show();Application.DoEvents();Cascade(f,root,3);Mouse(root,"OnMouseDown",new(root.Width-4,root.Height-4));Mouse(root,"OnMouseUp",new(root.Width-4,root.Height-4));check(root.MiniForChecks!=null&&resized==1,"Resize grip does not trigger blank-area dismissal");
        }
    }
    static void Drags(Action<bool,string> check)
    {
        // Every pair of open surfaces, including skips across multiple levels.
        for(int source=0;source<4;source++)for(int target=0;target<4;target++)using(var f=Nested())using(var root=Window(f))
        {
            var chain=Cascade(f,root,3);var c=f.Context;var from=App.LauncherOperations.Container(c.Widgets[0],chain[source].CurrentContainerId!.Value)!;var item=from.Items.OfType<App.SingleLauncherItem>().First();var cells=Cells(chain[target]);var end=cells.Last();var p=Center(end.Bounds);
            if(source==target){var last=cells.Last(x=>x.Entry!=null);p=new(last.Bounds.Right-1,last.Bounds.Top+last.Bounds.Height/2);}
            var down=Cells(chain[source]).First(x=>x.Entry?.Id==item.Id);Mouse(chain[source],"OnMouseDown",Center(down.Bounds));
            Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,false,new IntPtr(123456));check(root.FamilySurfaces.Count()==4,"Full cascade remains open throughout drag from level "+source);
            Invoke(chain[source],"CancelInternalPointer");Drag(chain[source],item.Id,chain[target],p);Settle(f,root);
            var dest=App.LauncherOperations.Container(c.Widgets[0],chain[target].CurrentContainerId!.Value)!;check(dest.Items.Any(i=>i.Id==item.Id)&&f.Starts==0&&root.FamilySurfaces.Count()==4,"Actual mouse drag level "+source+" to "+target+" uses correct central container");
        }
        using(var f=Nested())using(var root=Window(f))
        {
            var chain=Cascade(f,root,3);var c=f.Context;var outer=Folder(f,chain[1]);string stable=Raw(f);var target=Center(Cells(chain[3]).Last().Bounds);Drag(root,outer.Id,chain[3],target);Settle(f,root);check(Raw(f)==stable&&root.FamilySurfaces.Count()==4,"Actual folder drag into own descendant is rejected without closing cascade");
            var closed=Folder(f,chain[1]).Content.Items.OfType<App.FolderLauncherItem>().Last();var leaf=c.Widgets[0].Root.Items.OfType<App.SingleLauncherItem>().First();Drag(root,leaf.Id,chain[1],Center(Cells(chain[1]).First(x=>x.Entry?.Id==closed.Id).Bounds));Settle(f,root);check(App.LauncherOperations.Container(c.Widgets[0],closed.Id)!.Items.Any(i=>i.Id==leaf.Id),"Drop onto closed folder works without replacing current cascade");
        }
        using(var f=Nested())using(var root=Window(f))
        {
            f.External(d=>{var outer=FirstFolder(d.Widgets[0].Root.Items);var inner=FirstFolder(outer.Content.Items);inner.Content.Items.RemoveAt(0);});var chain=Cascade(f,root,3);var c=f.Context;var dissolving=Folder(f,chain[2]);var moved=dissolving.Content.Items.OfType<App.SingleLauncherItem>().Single();var remaining=FirstFolder(dissolving.Content.Items);string subtree=App.LauncherOperations.Fingerprint(remaining);Drag(chain[2],moved.Id,root,Center(Cells(root).Last().Bounds));Settle(f,root);
            check(App.LauncherOperations.Locate(c.Widgets[0],dissolving.Id)==null&&App.LauncherOperations.Fingerprint(App.LauncherOperations.Locate(c.Widgets[0],remaining.Id)!.Value.Item)==subtree,"Nested drag dissolution promotes remaining complete subtree atomically");check(chain[2].IsDisposed&&chain[3].IsDisposed&&!chain[1].IsDisposed&&root.FamilySurfaces.Count()==2,"Dissolved anchor closes only affected branch and updates surviving parent");
        }
    }
    static void RemovalDialogs(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en"})foreach(bool dark in new[]{false,true})foreach(bool empty in new[]{false,true})using(var f=Nested(language))using(var root=Window(f,dark))
        {
            var w=f.Context.Widgets[0];var folder=empty?w.Root.Items.OfType<App.FolderLauncherItem>().Single(i=>i.Content.Items.Count==0):FirstFolder(w.Root.Items);Click(root,folder.Id);var popup=root.MiniForChecks!;
            using(var dialog=new App.LauncherFolderRemovalForm(folder.Name,folder.Content.Items.Count,language,w.Presentation.Style,dark))
            {
                var buttons=Descendants(dialog).OfType<Button>().ToArray();check(buttons.Length==(empty?2:3)&&((Button)dialog.AcceptButton!).Name==(empty?"Cancel":"MoveEntries")&&((Button)dialog.CancelButton!).Name=="Cancel","Localized light/dark removal has safe default, cancel and expected options");
                var label=Descendants(dialog).OfType<Label>().Single();check(label.Text.Contains(folder.Name)&&(empty||label.Text.Contains(folder.Content.Items.Count.ToString())),"Removal prompt names folder and direct-entry count, not descendant count");
            }
            string stable=Raw(f);popup.MiniRemovalForChecks=_=>App.LauncherFolderRemoval.Cancel;Pump((Task)Invoke(popup,"RemoveMiniFolderAsync")!);check(Raw(f)==stable&&!popup.IsDisposed,"Cancelled mini removal leaves contents and windows unchanged");
            if(!empty){f.Storage.Fail=true;popup.MiniRemovalForChecks=_=>App.LauncherFolderRemoval.MoveEntries;Pump((Task)Invoke(popup,"RemoveMiniFolderAsync")!);Settle(f,root);f.Storage.Fail=false;check(Raw(f)==stable&&!popup.IsDisposed,"Failed mini removal preserves complete cascade and data");}
            popup.MiniRemovalForChecks=null;using var timer=new System.Windows.Forms.Timer{Interval=25};timer.Tick+=(_,_)=>{var dialog=Application.OpenForms.OfType<App.LauncherFolderRemovalForm>().FirstOrDefault(d=>ReferenceEquals(d.Owner,popup));if(dialog==null)return;timer.Stop();Invoke(root,"CheckMiniDismissal",new Point(-9999,-9999),true,true,new IntPtr(123456));if(root.MiniForChecks!=popup)throw new Exception("Modal family dismissed");Descendants(dialog).OfType<Button>().Single(b=>b.Name==(empty?"DeleteContents":"MoveEntries")).PerformClick();};timer.Start();Pump((Task)Invoke(popup,"RemoveMiniFolderAsync")!);Settle(f,root);
            check(popup.IsDisposed&&root.MiniForChecks==null&&App.LauncherOperations.Locate(f.Context.Widgets[0],folder.Id)==null,"Real modal remove commits choice then disposes affected branch");
        }
        using(var f=Nested())using(var root=Window(f))
        {
            var chain=Cascade(f,root,3);var folder=Folder(f,chain[2]);chain[2].MiniRemovalForChecks=_=>App.LauncherFolderRemoval.DeleteContents;Invoke(chain[2],"PopulateMenu",(object?)null);var menu=Field<ContextMenuStrip>(chain[2],"menu");menu.Items.OfType<ToolStripMenuItem>().Single(b=>b.Text==App.Localization.Get("LauncherDelete","de")).PerformClick();Settle(f,root);check(chain[2].IsDisposed&&chain[3].IsDisposed&&!chain[1].IsDisposed&&App.LauncherOperations.Locate(f.Context.Widgets[0],folder.Id)==null,"Mini background Delete removes current folder, not root widget or ancestors");
        }
    }
    static void ExtraFamilyChecks(Action<bool,string> check)
    {
        foreach(var choice in new[]{App.LauncherFolderRemoval.Cancel,App.LauncherFolderRemoval.DeleteContents})using(var f=Nested())using(var root=Window(f))
        {
            var chain=Cascade(f,root,3);var folder=Folder(f,chain[2]);string stable=Raw(f);using var timer=new System.Windows.Forms.Timer{Interval=25};
            timer.Tick+=(_,_)=>{var dialog=Application.OpenForms.OfType<App.LauncherFolderRemovalForm>().FirstOrDefault(d=>ReferenceEquals(d.Owner,chain[2]));if(dialog==null)return;timer.Stop();Descendants(dialog).OfType<Button>().Single(b=>b.Name==(choice==App.LauncherFolderRemoval.Cancel?"Cancel":"DeleteContents")).PerformClick();};timer.Start();Pump((Task)Invoke(chain[2],"RemoveMiniFolderAsync")!);Settle(f,root);
            check(choice==App.LauncherFolderRemoval.Cancel?Raw(f)==stable&&root.FamilySurfaces.Count()==4:App.LauncherOperations.Locate(f.Context.Widgets[0],folder.Id)==null&&chain[2].IsDisposed&&!chain[1].IsDisposed,"Real modal cancel/destructive choice has exact scoped outcome");
        }
        using(var f=Nested())using(var root=Window(f))
        {
            var chain=Cascade(f,root,3);f.External(d=>d.Widgets[1].Root.Items=[new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Independent"}]);
            using var other=new App.LauncherWidgetForm(f.Context.ProjectWidget(f.Context.Widgets[1].Id),"de",_=>{},_=>throw new Exception(),()=>{});other.Location=new(1800,700);other.Show();Application.DoEvents();Click(other,f.Context.Widgets[1].Root.Items[0].Id);string stable=Raw(f);
            var source=f.Context.Widgets[0].Root.Items.OfType<App.SingleLauncherItem>().First();Drag(root,source.Id,other,Center(Cells(other).Last().Bounds));Settle(f,root);check(Raw(f)!=stable&&App.LauncherOperations.Locate(f.Context.Widgets[0],source.Id)==null&&App.LauncherOperations.Locate(f.Context.Widgets[1],source.Id)!=null&&root.FamilySurfaces.Count()==4&&other.MiniForChecks!=null,"Independent-family drag moves exactly one entry and preserves both cascades");
            Mouse(root,"OnMouseDown",new(80,root.Height-40));Mouse(root,"OnMouseUp",new(80,root.Height-40));check(root.MiniForChecks==null&&other.MiniForChecks!=null,"Root blank click closes only its own family");
        }
        using(var f=Nested())using(var root=Window(f))
        {
            var chain=Cascade(f,root,3);var w=f.Context.Widgets[0];check(Wait(f.Context.RemoveWidgetAsync(w.Id,f.Context.State.Version,App.LauncherAggregateContext.WidgetFingerprint(w))).Confirmed,"Root widget removal is confirmed centrally");Until(()=>root.MiniForChecks==null);check(chain.Skip(1).All(w=>w.IsDisposed),"Root widget removal closes full cascade");
        }
    }
    static void BeginDrag(App.LauncherWidgetForm source,App.LauncherWidgetForm target)
    {
        var cell=Cells(source).First(x=>x.Entry!=null);var dest=Cells(target).First(x=>x.Entry!=null);Mouse(source,"OnMouseDown",Center(cell.Bounds));var screen=target.PointToScreen(new((int)(dest.Bounds.Left+1),(int)(dest.Bounds.Top+10)));var client=source.PointToClient(screen);Mouse(source,"OnMouseMove",new(client.X,client.Y));
    }
    static void Capture(App.LauncherWidgetForm root,string name)
    {
        Directory.CreateDirectory(Output);var forms=root.FamilySurfaces.ToArray();foreach(var form in forms){Invoke(form,"RequestIcons");Until(()=>Field<HashSet<string>>(form,"pending").Count==0);}
        var bounds=forms.Select(f=>f.Bounds).Aggregate(Rectangle.Union);using var image=new Bitmap(bounds.Width+40,bounds.Height+40);using(var g=Graphics.FromImage(image)){g.Clear(Color.FromArgb(29,33,40));foreach(var form in forms){using var bitmap=form.RenderBitmap();g.DrawImage(bitmap,form.Left-bounds.Left+20,form.Top-bounds.Top+20);}}image.Save(Path.Combine(Output,name));
    }
    static void Visual(Action<bool,string> check)
    {
        using var f=Nested();using var root=Window(f);var chain=Cascade(f,root,2);Capture(root,"01-two-minis.png");var third=FirstFolder(Folder(f,chain[2]).Content.Items);Click(chain[2],third.Id);chain=root.FamilySurfaces.ToArray();Capture(root,"02-three-level-cascade.png");BeginDrag(chain[3],chain[1]);Capture(root,"03-child-to-parent-drag.png");Invoke(chain[3],"CancelInternalPointer");BeginDrag(chain[3],root);Capture(root,"04-child-to-root-drag.png");Invoke(chain[3],"CancelInternalPointer");
        using var timer=new System.Windows.Forms.Timer{Interval=30};timer.Tick+=(_,_)=>{var dialog=Application.OpenForms.OfType<App.LauncherFolderRemovalForm>().FirstOrDefault(d=>ReferenceEquals(d.Owner,chain[2]));if(dialog==null)return;timer.Stop();using var bitmap=new Bitmap(dialog.Width,dialog.Height);dialog.DrawToBitmap(bitmap,new(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(Output,"05-filled-folder-delete-dialog.png"));Descendants(dialog).OfType<Button>().Single(b=>b.Name=="MoveEntries").PerformClick();};timer.Start();Pump((Task)Invoke(chain[2],"RemoveMiniFolderAsync")!);Settle(f,root);Capture(root,"06-delete-move-result.png");check(chain[2].IsDisposed&&chain[3].IsDisposed&&root.MiniForChecks!=null,"Synthetic visual removal uses real modal choice and atomic writer");
        File.WriteAllText(Path.Combine(Output,"preview.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,SchemaVersion=2,NoProductionFactory=true,NoRealProgramsStarted=true,MaximumShownFolderDepth=3,ActualWinFormsRendering=true},new JsonSerializerOptions{WriteIndented=true}));
    }
}

