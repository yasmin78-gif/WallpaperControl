extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;
using System.Diagnostics;
internal static class LauncherAppearanceTests
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static T Field<T>(object value,string name)=>(T)value.GetType().GetField(name,Private)!.GetValue(value)!;
    static void Pump(Task task) {var timer=Stopwatch.StartNew();while(!task.IsCompleted){Application.DoEvents();Thread.Sleep(1);if(timer.ElapsedMilliseconds>45000)throw new TimeoutException();}task.GetAwaiter().GetResult();Application.DoEvents();}
    static T Wait<T>(Task<T> task){Pump(task);return task.GetAwaiter().GetResult();}
    static bool Reject(Action operation){try{operation();return false;}catch(IOException){return true;}}
    internal static void Run(Action<bool,string> check){Exception? error=null;var t=new Thread(()=>{try{Ui(check);}catch(Exception ex){error=ex;}});t.SetApartmentState(ApartmentState.STA);t.Start();t.Join();if(error!=null)throw new Exception("Appearance integration",error);}
    sealed class Store(string path):App.ILauncherDocumentStore
    {
        readonly App.LauncherRegistryDocumentStore inner=new(path);internal bool Fail;
        public string Identity=>inner.Identity;public IDisposable Acquire()=>inner.Acquire();public App.LauncherStoredValue? Read()=>inner.Read();public void Write(string json){if(Fail)throw new IOException("Synthetic failure");inner.Write(json);}
    }
    sealed class Fixture:IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N"),Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal readonly Store Storage;internal readonly App.LauncherManagedAssets Assets;internal App.LauncherAggregateContext Context;
        internal Fixture(bool migration=false){Directory.CreateDirectory(Root);Storage=new(Key);Assets=new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"));using(var k=Registry.CurrentUser.CreateSubKey(Key)){k.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings {Enabled=true}));k.SetValue("OtherWidgetSentinel","unchanged");}if(!migration)using(var repo=Repository()) {if(!repo.Initialize(new(){Widgets=Enumerable.Range(0,3).Select(i=>new App.LauncherWidgetSettings {Id=Guid.NewGuid(),Name="Schnellstarter "+(i+1),Enabled=true}).ToList()}).Confirmed)throw new IOException();}Context=Open();Wait(Context.InitializeAsync());}
        internal App.LauncherAggregateContext Open(bool show=false)=>App.LauncherAggregateContext.CreateIsolated(Key,Root,Storage,showWindows:show);
        internal App.LauncherRepository Repository()=>new(Storage,new App.LauncherBackupStore(Path.Combine(Root,"Backups"),Assets),Assets);
        internal App.LauncherSettings Project(Guid id)=>Context.ProjectWidget(id);
        internal void External(Action<App.LauncherDocument> change){using var repo=Repository();var state=repo.Load();if(!repo.Commit(state.Version!,d=>{change(d);return App.LauncherOperationDecision.Applied;}).Confirmed)throw new IOException();Wait(Context.RefreshAsync());}
        public void Dispose(){Pump(Context.StopAsync());Registry.CurrentUser.DeleteSubKeyTree(Key,false);if(Directory.Exists(Root))Directory.Delete(Root,true);}
    }
    static void Ui(Action<bool,string> check)
    {
        App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        foreach(var title in new[]{"","   ","bad\nname",new string('x',161),"bad\uD800","\u202Ehidden"})check(!App.LauncherAppearance.ValidTitle(title),"Invalid title rejected: "+title.Length);
        foreach(var title in new[]{"Entwürfe 📌 – 日本語","A\u0308 und العربية",new string('長',160)})check(App.LauncherAppearance.ValidTitle(title),"Unicode title accepted without identity conversion");
        using(var f=new Fixture())
        {
            var c=f.Context;var ids=c.Widgets.Select(w=>w.Id).ToArray();var a=ids[0];var b=ids[1];string other=App.LauncherDocumentJson.Write(new(){Widgets=[c.Widgets[2]]});
            c.BeginPresentation(a);var p=f.Project(a);p.DisplayTitle="Entwürfe 📌 – 日本語";p.ShowTitle=false;p.IconSize=64;p.LegacyLayout=false;p.LogicalSize=new(360,650);p.Locked=true;c.Preview(p);
            check(f.Project(a).DisplayTitle==p.DisplayTitle&&f.Project(a).IconSize==64&&f.Project(b).IconSize==32,"Extended draft affects only selected widget");
            c.BeginPresentation(b);var q=f.Project(b);q.DisplayTitle=p.DisplayTitle;q.IconSize=24;c.Preview(q);c.CancelPresentation(a);
            check(f.Project(a).ShowTitle&&f.Project(a).LegacyLayout&&f.Project(b).IconSize==24,"Cancel A preserves B draft and A legacy rendering");
            check(Wait(c.CommitPresentationAsync(b)).Confirmed&&c.Widgets.Single(w=>w.Id==b).Name==q.DisplayTitle,"Unicode title commits using stable widget ID");
            c.BeginPresentation(a);p=f.Project(a);p.DisplayTitle=q.DisplayTitle;p.ShowTitle=false;p.IconSize=48;p.LegacyLayout=false;p.LogicalSize=new(280,620);c.Preview(p);
            Wait(f.Project(a).Binding!.AddAsync(new(Guid.NewGuid(),"Concurrent entry","https://example.invalid/a")));Wait(c.PositionAsync(a,c.State.Version,new(80,90)));
            check(Wait(c.CommitPresentationAsync(a)).Confirmed&&f.Project(a).Entries.Count==1&&f.Project(a).Location==new Point(80,90),"Appearance commit preserves concurrent content and confirmed position");
            check(c.Widgets.Count(w=>w.Name==q.DisplayTitle)==2&&c.Widgets.Select(w=>w.Id).Distinct().Count()==3,"Duplicate custom titles preserve independent identities");
            check(other==App.LauncherDocumentJson.Write(new(){Widgets=[c.Widgets[2]]}),"Third widget byte-equivalent after other appearance commits");
            c.BeginPresentation(a);p=f.Project(a);p.LogicalSize=new(500,620);c.Preview(p);f.External(d=>d.Widgets.Single(w=>w.Id==a).Geometry.Height=710);
            check(Wait(c.CommitPresentationAsync(a)).Confirmed&&f.Project(a).LogicalSize==new Size(500,710),"Width-only draft preserves concurrent independent height change");
            c.BeginPresentation(a);p=f.Project(a);p.ShowTitle=true;c.Preview(p);f.Storage.Fail=true;var failed=Wait(c.CommitPresentationAsync(a));f.Storage.Fail=false;
            check(!failed.Confirmed&&!c.Widgets.Single(w=>w.Id==a).Presentation.ShowTitle,"Failed write preserves confirmed presentation");c.CancelPresentation(a);
            var snapshot=f.Project(a);check(Wait(c.ResizeWidgetAsync(a,c.State.Version,snapshot.LogicalSize,false,new(20,30))).Confirmed&&f.Project(a).LogicalSize==new Size(180,120),"Direct resize clamps independent minimum dimensions");
            f.External(d=>d.Widgets.Single(w=>w.Id==a).Locked=true);check(!Wait(c.ResizeWidgetAsync(a,c.State.Version,new(180,120),false,new(400,500))).Confirmed,"Locked widget rejects direct resize");f.External(d=>d.Widgets.Single(w=>w.Id==a).Locked=false);
            check(!Wait(c.ResizeWidgetAsync(a,c.State.Version,new(500,710),false,new(400,500))).Confirmed,"Stale direct geometry cannot overwrite new geometry");
            c.BeginPresentation(a);p=f.Project(a);p.LegacyLayout=true;c.Preview(p);check(Wait(c.CommitPresentationAsync(a)).Confirmed&&f.Project(a).LegacyLayout,"Return to automatic layout remains explicit and persisted");
            c.BeginPresentation(b);q=f.Project(b);q.DisplayTitle="Pending removal";c.Preview(q);var owner=c.Widgets.Single(w=>w.Id==b);Wait(c.RemoveWidgetAsync(b,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(owner)));check(!c.HasPresentationChanges&&!c.Widgets.Any(w=>w.Id==b),"Removal cancels appearance draft without recreating owner");
            var expected=App.LauncherDocumentJson.Write(c.State.GetDocument()!);Pump(c.StopAsync());f.Context=f.Open();Wait(f.Context.InitializeAsync());check(expected==App.LauncherDocumentJson.Write(f.Context.State.GetDocument()!),"All appearance fields and identities roundtrip after restart");
            using var k=Registry.CurrentUser.OpenSubKey(f.Key);check((string?)k!.GetValue("OtherWidgetSentinel")=="unchanged","Appearance operations leave other widget store sentinel unchanged");
        }
        using(var empty=new Fixture())
        {
            var c=empty.Context;foreach(var w in c.Widgets.ToArray())Wait(c.RemoveWidgetAsync(w.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(w)));
            using var manager=new App.WidgetManager(()=>{},registryPath:empty.Key,launcherContext:c);manager.LauncherMessageSink=_=>{};manager.Start();Pump(manager.LauncherReady);
            check(Wait(manager.CommitPreviewAsync(manager.Settings))&&c.Widgets.Count==0,"Global settings save remains valid with intentionally empty widget collection");Pump(manager.StopLauncherAsync());
        }
        RenderMatrix(check);Caches(check);EditorAndVisual(check);ActivationAmbiguity(check);
    }
    static void RenderMatrix(Action<bool,string> check)
    {
        check(App.LauncherAppearance.VisibleLocation(new(1900,1000),new(600,500),new(0,0,1920,1080))==new Point(1320,580),"Individual geometry remains fully inside working area");
        check(App.LauncherAppearance.VisibleLocation(new(-2500,-200),new(600,500),new(-1920,0,1920,1080))==new Point(-1920,0),"Screen bounds honor negative monitor origin");
        var baseline=new App.LauncherSettings {Enabled=true,DisplayTitle="Schnellstarter",Entries=Enumerable.Range(0,60).Select(i=>new App.LauncherEntry(Guid.NewGuid(),"Synthetic "+i,"https://example.invalid/"+i)).ToList()};
        foreach(int icon in new[]{24,32,48,64})foreach(bool title in new[]{true,false})foreach(bool names in new[]{true,false})foreach(int cols in new[]{2,4,6})foreach(bool legacy in new[]{true,false})foreach(int dpi in new[]{96,120,144,192})
        {
            var s=baseline.Clone();s.IconSize=icon;s.ShowTitle=title;s.ShowNames=names;s.Columns=cols;s.LegacyLayout=legacy;s.LogicalSize=new(280,370);
            using var form=new App.LauncherWidgetForm(s,"de",_=>{},_=>{},()=>{});using var bitmap=form.RenderBitmap(900,dpi,1600);
            var v=Field<App.CalendarViewport>(form,"viewport");var cells=Field<List<(RectangleF Bounds,App.LauncherEntry? Entry)>>(form,"cells");
            bool inside=cells.All(cell=>cell.Bounds.Left>=v.ContentBounds.Left&&cell.Bounds.Right<=v.ContentBounds.Right+.1f);
            bool hit=cells.All(cell=>cell.Bounds.Width>=icon&&cell.Bounds.Height>=icon);
            check(inside&&hit&&bitmap.Width<=1600&&bitmap.Height<=900&&v.CanScroll,$"Layout {icon}/{title}/{names}/{cols}/{legacy}/{dpi} fits icons, hitboxes, screen and scrolls");
            v.SetOffset(float.MaxValue);using var end=form.RenderBitmap(900,dpi,1600);check(cells.Last().Bounds.IntersectsWith(v.ContentBounds),"Final new-entry button remains reachable after scrolling");
        }
        using var original=new App.LauncherWidgetForm(baseline,"de",_=>{},_=>{},()=>{});using var bitmap32=original.RenderBitmap();check(bitmap32.Width==440&&bitmap32.Height==500,"Unmodified 32px legacy layout retains exact dimensions");
        var longTitle=baseline.Clone();longTitle.DisplayTitle=new string('長',160);using(var longForm=new App.LauncherWidgetForm(longTitle,"de",_=>{},_=>{},()=>{})) {using var image=longForm.RenderBitmap();_=longForm.Handle;typeof(App.LauncherWidgetForm).GetMethod("OnMouseMove",Private)!.Invoke(longForm,[new MouseEventArgs(MouseButtons.None,0,20,20,0)]);check(Field<ToolTip>(longForm,"tooltip").GetToolTip(longForm)==longTitle.DisplayTitle,"Ellipsized long Unicode title retains full tooltip");}
        var compact=baseline.Clone();compact.ShowTitle=false;compact.Entries=[];compact.ShowNames=false;
        using var small=new App.LauncherWidgetForm(compact,"de",_=>{},_=>{},()=>{});using var render=small.RenderBitmap();var view=Field<App.CalendarViewport>(small,"viewport");check(view.ContentBounds.Top==28&&view.TotalContentHeight==50,"Hidden root title removes separator/header space while retaining visible menu band");
        _=small.Handle;var move=new Point(8,8);typeof(App.LauncherWidgetForm).GetMethod("OnMouseDown",Private)!.Invoke(small,[new MouseEventArgs(MouseButtons.Left,1,move.X,move.Y,0)]);check(small.Capture,"Untitled unlocked menu band remains draggable");typeof(App.LauncherWidgetForm).GetMethod("OnMouseUp",Private)!.Invoke(small,[new MouseEventArgs(MouseButtons.Left,1,8,8,0)]);
        typeof(App.LauncherWidgetForm).GetMethod("OnMouseDown",Private)!.Invoke(small,[new MouseEventArgs(MouseButtons.Right,1,8,8,0)]);var menu=Field<ContextMenuStrip>(small,"menu");check(menu.Items.Count>0,"Untitled widget retains context menu");menu.Close();
    }
    static void Caches(Action<bool,string> check)
    {
        using var source=new Bitmap(512,512);using(var g=Graphics.FromImage(source)){g.Clear(Color.Blue);g.FillRectangle(Brushes.Gold,250,0,12,512);}using var bytes=new MemoryStream();source.Save(bytes,System.Drawing.Imaging.ImageFormat.Png);
        using var large=Wait(App.LauncherWebsiteIcons.DecodeAsync(bytes.ToArray(),resolution:256));using var standard=Wait(App.LauncherWebsiteIcons.DecodeAsync(bytes.ToArray()));
        check(large.Width==256&&standard.Width==128,"High-resolution source supports 256px new cache while legacy decoder API retains 128px");
        using var shell=App.LauncherIcons.Load(new(Guid.NewGuid(),"Windows synthetic target",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe")),128);check(shell.Width>=128,"High-resolution Windows Shell source supplies requested detail");check(shell.GetPixel(0,0).A<255,"Large Shell image preserves transparent corners");
    }
    static void EditorAndVisual(Action<bool,string> check)
    {
        using var f=new Fixture();f.External(d=>
        {
            for(int i=0;i<3;i++)
            {
                var w=d.Widgets[i];w.Name=new[]{"Recherche 🌐","Werkzeuge","Entwürfe 日本語"}[i];w.Geometry.X=40+i*340;w.Geometry.Y=30+i*40;w.Presentation.LegacyLayout=false;w.Geometry.Width=new[]{650,240,290}[i];w.Geometry.Height=new[]{350,600,200}[i];w.Presentation.Columns=new[]{6,4,3}[i];w.Presentation.IconSize=new[]{48,64,24}[i];w.Presentation.ShowTitle=i!=2;w.Presentation.ShowNames=i!=2;
                w.Root.Items=Enumerable.Range(0,i==1?24:8).Select(n=>(App.LauncherItem)new App.SingleLauncherItem {Id=Guid.NewGuid(),Name="Synthetisch "+(n+1),LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+i+"/"+n}}).ToList();
            }
        });
        Pump(f.Context.StopAsync());f.Context=f.Open(true);Wait(f.Context.InitializeAsync());var c=f.Context;
        using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:c);var messages=new List<string>();manager.LauncherMessageSink=messages.Add;manager.Start();Pump(manager.LauncherReady);manager.SetEditing(true);
        using var host=new Form {ClientSize=new(1100,1000),ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,Location=new(100,50)};
        using var editor=new App.WidgetSettingsEditor(manager.Settings,preview:manager.Preview) {Dock=DockStyle.Fill};editor.ConfigureLauncher(()=>manager.LauncherEntries,manager.SaveLauncherEntries,c,manager.SelectLauncherWidget);manager.LauncherEntriesChanged+=editor.RefreshLauncherEntries;host.Controls.Add(editor);host.Show();editor.SelectWidget("LauncherTitle");host.PerformLayout();Application.DoEvents();
        var title=Field<TextBox>(editor,"launcherTitle");var choices=Field<ComboBox>(editor,"launcherWidgetChoice");var ids=c.Widgets.Select(w=>w.Id).ToArray();title.Text="Gemeinsam 📌";
        check(c.ProjectWidget(ids[0]).DisplayTitle==title.Text&&c.Widgets[0].Name=="Recherche 🌐","Real editor title changes preview without confirmed write");
        choices.SelectedIndex=1;title.Text="Gemeinsam 📌";
        check(choices.Items.Cast<object>().Select(o=>o.ToString()!).Take(2).All(t=>t.Contains('[')),"Collection distinguishes equal draft titles using collection numbers before the title");
        title.Text="";check(Field<Label>(editor,"launcherTitleError").Text.Length>0&&c.ProjectWidget(ids[1]).DisplayTitle=="Gemeinsam 📌","Invalid empty title has visible feedback and preserves last valid preview");
        title.Text="Werkzeuge";choices.SelectedIndex=0;check(title.Text=="Gemeinsam 📌","Switching widgets restores previous title draft");
        manager.CancelPreview(manager.Settings);editor.RefreshLauncherEntries();check(!c.HasPresentationChanges&&title.Text=="Recherche 🌐","Global cancel removes only independent presentation drafts");
        check(Field<CheckBox>(editor,"launcherEnabled").Parent==null&&Field<CheckBox>(editor,"launcherToggle").Parent!=null&&Field<CheckBox>(editor,"launcherToggle").Checked==c.Widgets.First(w=>w.Id==manager.SelectedLauncherWidgetId).Enabled,"V2 activation has one nonredundant control");
        check(manager.LauncherWindowsForChecks.Count==3&&manager.LauncherWindowsForChecks.Values.All(w=>w.Visible),"Three differently configured synthetic windows really visible together");
        manager.SetEditing(true);var current=f.Project(ids[0]);var window=manager.LauncherWindowsForChecks[ids[0]];var resize=Field<Action<Size,Size,bool>>(window,"resized");
        resize(new(current.LogicalSize.Width+20,current.LogicalSize.Height),current.LogicalSize,current.LegacyLayout);
        check(c.HasPresentationChanges&&c.Widgets[0].Geometry.Width==650,"Desktop corner callback during settings produces a draft only");manager.CancelPreview(manager.Settings);editor.RefreshLauncherEntries();
        manager.SetEditing(false);resize(new(670,350),new(650,350),false);Pump(c.DrainAsync());check(c.Widgets[0].Geometry.Width==670,"Desktop resize outside settings commits geometry through writer");
        resize(new(650,350),new(670,350),false);Pump(c.DrainAsync());manager.SetEditing(true);
        var output=Path.GetFullPath("docs/validation/quicklauncher-02b");Directory.CreateDirectory(output);
        using(var composite=new Bitmap(1500,1000))
        using(var g=Graphics.FromImage(composite))
        using(var font=new Font("Segoe UI",12))
        {
            g.Clear(Color.FromArgb(30,34,42));g.DrawString("02B: unverändertes LegacyLayout und unabhängige individuelle Widgets",font,Brushes.White,18,8);
            using var legacy=new App.LauncherWidgetForm(new(){Enabled=true,Entries=Enumerable.Range(0,5).Select(i=>new App.LauncherEntry(Guid.NewGuid(),"Legacy "+i,"https://example.invalid/legacy"+i)).ToList()},"de",_=>{},_=>{},()=>{});using var before=legacy.RenderBitmap(900,96);g.DrawImage(before,18,54);g.DrawString("LegacyLayout · 32 px · automatisch",font,Brushes.White,18,30);
            int x=18;int y=before.Height+100;foreach(var w in manager.LauncherWindowsForChecks.Values){using var image=w.RenderBitmap(700,96);if(x+image.Width>1480){x=18;y+=image.Height+40;}g.DrawString(c.ProjectWidget(manager.LauncherWindowsForChecks.First(p=>ReferenceEquals(p.Value,w)).Key).DisplayTitle+" · "+Field<App.LauncherSettings>(w,"settings").IconSize+" px",font,Brushes.White,x,y-24);g.DrawImage(image,x,y);x+=image.Width+20;}composite.Save(Path.Combine(output,"01-layout-comparison.png"));
        }
        using(var settings=new Bitmap(editor.Width,editor.Height)){editor.DrawToBitmap(settings,new(Point.Empty,settings.Size));settings.Save(Path.Combine(output,"02-settings.png"));}
        var page=Descendants(editor).OfType<TabPage>().First(t=>Equals(t.Tag,"LauncherTitle"));page.AutoScrollPosition=new(0,650);Application.DoEvents();using(var lower=new Bitmap(editor.Width,editor.Height)){editor.DrawToBitmap(lower,new(Point.Empty,lower.Size));lower.Save(Path.Combine(output,"04-settings-entries.png"));}page.AutoScrollPosition=Point.Empty;
        var selected=manager.LauncherWindowsForChecks[ids[0]];using(var dpi=selected.RenderBitmap(1100,144,1800))dpi.Save(Path.Combine(output,"03-dpi-150.png"));
        host.ClientSize=new(760,520);host.PerformLayout();Application.DoEvents();check(editor.Controls.OfType<TabControl>().SelectMany(t=>t.TabPages.Cast<TabPage>()).Any(t=>t.AutoScroll)||Descendants(editor).OfType<TabPage>().Any(t=>t.AutoScroll),"Small settings page retains scrollable content");
        File.WriteAllText(Path.Combine(output,"preview.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,RealWindowsShown=true,ProductionDesktopAttachment=false,Widgets=c.Widgets.Select(w=>new{w.Id,w.Name,w.Geometry,w.Presentation})},new JsonSerializerOptions{WriteIndented=true}));
        manager.LauncherEntriesChanged-=editor.RefreshLauncherEntries;host.Close();Pump(manager.StopLauncherAsync());manager.Dispose();check(messages.Count==0,"Advanced supported layouts trigger no obsolete unsupported-view warning");
    }
    static IEnumerable<Control> Descendants(Control c){foreach(Control child in c.Controls){yield return child;foreach(var descendant in Descendants(child))yield return descendant;}}
    static void ActivationAmbiguity(Action<bool,string> check)
    {
        using var f=new Fixture(true);var c=f.Context;var original=c.State.GetDocument()!;var legacy=new App.LauncherRegistryLegacySource(f.Key);var plan=new App.LauncherLegacyMigrationReader(f.Assets).Analyze(legacy.Read()!,App.Localization.Get("LauncherTitle","de"));
        var approval=new App.LauncherProductionApproval {FormatVersion=2,LegacyHash=legacy.Read()!.Hash,MigrationAnchor=original.Migration!.MigrationId,MigrationContextHash=plan.ContextHash,MinimumRevision=original.Revision,WidgetIds=original.Widgets.Select(w=>w.Id).ToArray()};
        check(!Reject(()=>approval.VerifyState(c.State,legacy.Read(),f.Assets,"de",f.Root)),"Format 2 accepts completed untouched migrated baseline");
        var id=c.Widgets[0].Id;c.BeginPresentation(id);var p=f.Project(id);p.DisplayTitle="Failure proof";c.Preview(p);f.Storage.Fail=true;var result=Wait(c.CommitPresentationAsync(id));f.Storage.Fail=false;c.CancelPresentation(id);
        check(result.Status==App.LauncherCommitStatus.WriteFailed&&result.ErrorCode=="OldValueConfirmed","Failed write with verified readback distinguishes unchanged value during this process");
        check(Reject(()=>approval.VerifyState(c.State,legacy.Read(),f.Assets,"de",f.Root)),"Restart fails closed for equal-revision backup without durable outcome evidence");
        check(!Reject(()=>approval.VerifyState(c.State,legacy.Read(),f.Assets,"de",f.Root,allowPreparedBackup:true)),"Runtime permits verified preparation without weakening stricter startup policy");
        var altered=App.LauncherDocumentJson.DeepCopy(original);altered.Migration!.MigrationId=Guid.NewGuid();var foreign=App.LauncherRepositoryState.Decode(new(App.LauncherDocumentJson.Write(altered)));
        check(Reject(()=>approval.VerifyState(foreign,legacy.Read(),f.Assets,"de",f.Root,true)),"Foreign lineage is blocked even in prepared runtime mode");
        approval.FormatVersion=1;check(!Reject(()=>approval.VerifyState(c.State,legacy.Read(),f.Assets,"de",f.Root)),"Existing format 1 contract remains compatible after unchanged failed write");
    }
}
