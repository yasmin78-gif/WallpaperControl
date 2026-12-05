extern alias WallpaperApp;
using App = WallpaperApp::WallpaperControl;
using Microsoft.Win32;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Text.Json;

internal static class LauncherIntegrationTests
{
    private static T Wait<T>(Task<T> task) { Pump(task); return task.GetAwaiter().GetResult(); }
    private static void Pump(Task task) { var watch=Stopwatch.StartNew(); while(!task.IsCompleted) { Application.DoEvents(); Thread.Sleep(1); if(watch.Elapsed>TimeSpan.FromSeconds(45))throw new TimeoutException("Isolated integration timeout"); } task.GetAwaiter().GetResult(); Application.DoEvents(); }
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null;
        var thread=new Thread(()=> { try { Ui(check); } catch(Exception ex) { error=ex; } });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join(); if(error!=null)throw new Exception("V2 integration",error);
    }
    private sealed class Fixture : IDisposable
    {
        internal readonly string Key=App.LauncherAggregateContext.RegistryPrefix+Guid.NewGuid().ToString("N");
        internal readonly string Root=Path.Combine(Path.GetTempPath(),"WallpaperControl.LauncherIntegration-"+Guid.NewGuid().ToString("N"));
        internal App.LauncherAggregateContext Context=null!;
        internal readonly List<ProcessStartInfo> Starts=[];
        internal Store Storage=null!;
        internal Fixture(int count=3,bool initialize=true,string language="de",Func<HttpMessageHandler>? http=null)
        {
            Directory.CreateDirectory(Root); Storage=new(Key);
            using(var key=Registry.CurrentUser.CreateSubKey(Key)) { key.SetValue("LauncherWidgetConfiguration","legacy sentinel"); key.SetValue("OtherWidgetSentinel","unchanged"); }
            if(initialize) { using var repo=Repository(); var result=repo.Initialize(Document(count)); if(!result.Confirmed)throw new Exception("Fixture initialize: "+result); }
            Context=App.LauncherAggregateContext.CreateIsolated(Key,Root,Storage,start:Starts.Add,language:language,httpFactory:http); if(initialize)Wait(Context.InitializeAsync());
        }
        internal App.LauncherAggregateContext Open(string language="de")=>App.LauncherAggregateContext.CreateIsolated(Key,Root,Storage,start:Starts.Add,language:language);
        internal App.LauncherRepository Repository()=>new(Storage,new App.LauncherBackupStore(Path.Combine(Root,"Backups"),new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons"))),new(Path.Combine(Root,"Shortcuts"),Path.Combine(Root,"Icons")));
        internal App.LauncherDocument Document(int count)=>new() { Widgets=[new() { Id=Guid.NewGuid(),Name="Synthetischer Schnellstarter",Enabled=true, Root=new() { Items=Enumerable.Range(0,count).Select(i=>(App.LauncherItem)new App.SingleLauncherItem { Id=Guid.NewGuid(),Name="Test "+i,LaunchTarget=new() { Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/"+i } }).ToList() } }] };
        internal App.LauncherSettings Settings=>Context.Project();
        internal void External(Action<App.LauncherDocument> change) { using var repo=Repository(); var state=repo.Load(); var result=repo.Commit(state.Version!,d=> { change(d); return App.LauncherOperationDecision.Applied; }); if(!result.Confirmed)throw new Exception("External fixture: "+result); }
        public void Dispose() { Pump(Context.StopAsync()); Registry.CurrentUser.DeleteSubKeyTree(Key,false); if(Directory.Exists(Root))Directory.Delete(Root,true); }
    }
    private sealed class Store(string path) : App.ILauncherDocumentStore
    {
        private readonly App.LauncherRegistryDocumentStore inner=new(path);
        internal int Writes, DelayMs; internal bool FailWrite,UnknownWrite;
        public string Identity=>inner.Identity;
        public IDisposable Acquire()=>inner.Acquire();
        public App.LauncherStoredValue? Read()=>inner.Read();
        public void Write(string json) { Interlocked.Increment(ref Writes); if(DelayMs>0)Thread.Sleep(DelayMs); if(FailWrite)throw new IOException("Synthetic disk full"); if(UnknownWrite) { inner.Write("{synthetic unknown"); throw new IOException("Synthetic uncertain write"); } inner.Write(json); }
    }
    private static App.LauncherEntry Entry(string name="Neu",string target="https://example.invalid/new")=>new(Guid.NewGuid(),name,target);
    private static void Ui(Action<bool,string> check)
    {
        App.Localization.RefreshAvailableLanguages();
        using var owner=new Control(); _=owner.Handle;
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        bool blocked=false; try { App.LauncherAggregateContext.RequireMode(App.LauncherOperatingMode.ProductionV2); } catch(NotSupportedException) { blocked=true; }
        check(blocked,"Production V2 activation remains explicitly unavailable");
        blocked=false; try { App.LauncherAggregateContext.CreateIsolated(@"Software\WallpaperControl",Path.GetTempPath()); } catch(ArgumentException) { blocked=true; }
        check(blocked,"Production key and non-fixture root rejected before access");
        using(var f=new Fixture())
        {
            var c=f.Context; var s=f.Settings; var binding=s.Binding!;
            check(c.Mode==App.LauncherOperatingMode.IsolatedV2&&binding.Editable&&s.Enabled&&s.Entries.Count==3,"Isolated snapshot loads into existing flat launcher projection");
            blocked=false; try { using var duplicate=f.Open(); } catch(InvalidOperationException) { blocked=true; }
            check(blocked,"Duplicate authoritative aggregate for same store rejected");
            var detached=c.State.GetDocument()!; detached.Widgets.Clear(); s.Entries.Clear();
            check(f.Settings.Entries.Count==3&&c.State.GetDocument()!.Widgets.Count==1,"Caller DTO and projection mutations cannot alter confirmed state");
            var initial=f.Settings; var added=Entry();
            check(Wait(initial.Binding!.AddAsync(added)).Confirmed,"ID add commits through writer");
            check(Wait(initial.Binding.AddAsync(Entry("Concurrent"))).Confirmed&&f.Settings.Entries.Count==5,"Stale add revalidates owner and preserves concurrent entries");
            var stale=f.Settings; var original=stale.Entries[0];
            check(Wait(stale.Binding!.EditAsync(original,original with { Name="Name geändert" })).Confirmed,"ID name edit persists");
            check(Wait(stale.Binding.EditAsync(original,original with { Target="https://example.invalid/changed" })).Confirmed,"Independent stale target patch preserves newer name");
            check(f.Settings.Entries[0].Name=="Name geändert","No whole-list rollback after independent edit");
            var programEntry=Entry("Program",Path.Combine(f.Root,"synthetic.exe")) with { Arguments="--old" };
            Wait(f.Settings.Binding!.AddAsync(programEntry)); var programSnapshot=f.Settings;
            Wait(programSnapshot.Binding!.EditAsync(programEntry,programEntry with { Arguments="--new" }));
            check(Wait(programSnapshot.Binding.EditAsync(programEntry,programEntry with { Target=Path.Combine(f.Root,"replacement.exe") })).Confirmed
                &&f.Settings.Entries.Single(e=>e.Id==programEntry.Id).Arguments=="--new","Stale target patch preserves independently updated program arguments");
            check(!Wait(stale.Binding.EditAsync(original,original with { Name="Stale name" })).Confirmed,"Overlapping stale name edit rejected");
            var current=f.Settings;
            check(Wait(current.Binding!.MoveAsync(current.Entries,0,1)).Confirmed&&f.Settings.Entries[1].Id==original.Id,"ID neighbor reorder persists");
            check(!Wait(current.Binding.MoveAsync(current.Entries,0,1)).Confirmed,"Stale neighbor order safely rejected");
            current=f.Settings; var doomed=current.Entries[0]; var ticket=c.Ticket(doomed.Id)!;
            check(Wait(current.Binding!.RemoveAsync(doomed)).Confirmed,"ID remove persists");
            check(!Wait(c.ApplyAssetAsync(ticket,Path.Combine(f.Root,"late.png"))).Confirmed&&!f.Settings.Entries.Any(e=>e.Id==doomed.Id),"Late download cannot recreate deleted item");
            var settings=App.WidgetSettings.LoadWithLauncherContext(f.Key,c); var clone=settings.Clone(); clone.Launcher.Entries.Clear();
            check(ReferenceEquals(clone.LauncherContext,c)&&settings.Launcher.Entries.Count==f.Settings.Entries.Count,"Settings clone shares service and detaches mutable projection");
            check(!settings.SaveLauncherEntries([],f.Key),"Opaque old whole-list save refused in V2");
            settings.Save(f.Key);
            using(var key=Registry.CurrentUser.OpenSubKey(f.Key)) check((string?)key!.GetValue("LauncherWidgetConfiguration")=="legacy sentinel"&&(string?)key.GetValue("OtherWidgetSentinel")=="unchanged","Generic settings save never writes Legacy launcher or unrelated sentinel");
            var hash=c.State.Stored!.Hash; int writes=f.Storage.Writes;
            c.BeginPresentation(); var preview=f.Settings; preview.Columns=6; preview.Locked=true; c.Preview(preview);
            check(f.Settings.Columns==6&&c.State.GetDocument()!.Widgets[0].Presentation.Columns==4,"Presentation preview is nonpersistent overlay");
            current=f.Settings; Wait(current.Binding!.AddAsync(Entry("During preview")));
            Wait(c.PositionAsync(binding.WidgetId,binding.Version,new Point(44,55)));
            current=f.Settings; doomed=current.Entries[0]; Wait(current.Binding!.RemoveAsync(doomed));
            var live=c.State.Stored!.Hash; writes=f.Storage.Writes; c.CancelPresentation();
            check(c.State.Stored!.Hash==live&&f.Storage.Writes==writes&&f.Settings.Location==new Point(44,55)&&!f.Settings.Entries.Any(e=>e.Id==doomed.Id),"Cancel preserves live position/content/deletion without persistent write");
            c.BeginPresentation(); preview=f.Settings; preview.Columns=5; preview.ShowNames=false; preview.Enabled=false; c.Preview(preview);
            current=f.Settings; Wait(current.Binding!.AddAsync(Entry("Commit overlay"))); Wait(c.PositionAsync(binding.WidgetId,binding.Version,new Point(88,99)));
            check(Wait(c.CommitPresentationAsync()).Confirmed&&f.Settings.Columns==5&&!f.Settings.ShowNames&&!f.Settings.Enabled&&f.Settings.Location==new Point(88,99)&&f.Settings.Entries.Any(e=>e.Name=="Commit overlay"),"Preview commit patches changed fields onto latest revision");
            c.BeginPresentation(); preview=f.Settings; preview.Columns=3; c.Preview(preview); f.External(d=>d.Widgets[0].Presentation.Columns=2);
            check(!Wait(c.CommitPresentationAsync()).Confirmed&&c.State.GetDocument()!.Widgets[0].Presentation.Columns==2,"Concurrent same presentation field conflict does not overwrite external writer"); c.CancelPresentation();
            current=f.Settings; var assetEntry=current.Entries[0]; ticket=c.Ticket(assetEntry.Id)!;
            var icon=Path.Combine(f.Root,"retained.png"); using(var image=new Bitmap(16,16))image.Save(icon);
            c.BeginPresentation(); preview=f.Settings; preview.Locked=!preview.Locked; c.Preview(preview);
            check(Wait(c.ApplyAssetAsync(ticket,icon,"Metadata",true)).Confirmed,"Async favicon and automatic name join current preview document");
            c.CancelPresentation(); check(f.Settings.Entries.Single(e=>e.Id==assetEntry.Id).Favicon==icon,"Cancel preserves confirmed asynchronous asset");
            check(!Wait(c.ApplyAssetAsync(ticket,icon+"2")).Confirmed,"Competing older icon result rejected by favicon contract");
            ticket=c.Ticket(assetEntry.Id)!; current=f.Settings; var before=current.Entries.Single(e=>e.Id==assetEntry.Id);
            Wait(current.Binding!.EditAsync(before,before with { Name="Manual",CustomIcon=icon },true));
            check(!Wait(c.ApplyAssetAsync(ticket,icon,"Late metadata",true)).Confirmed&&f.Settings.Entries.Single(e=>e.Id==assetEntry.Id).Name=="Manual","Newer user icon/name action supersedes late metadata");
            ticket=c.Ticket(assetEntry.Id)!; current=f.Settings; before=current.Entries.Single(e=>e.Id==assetEntry.Id); Wait(current.Binding!.EditAsync(before,before with { Target="https://example.invalid/replaced" }));
            check(!Wait(c.ApplyAssetAsync(ticket,icon)).Confirmed,"Late result after target change rejected");
            using(var draft=c.CreateDraft()) { draft.Track(icon); check(Wait(c.InspectResourcesAsync()).RetainedPaths.Contains(icon),"Active draft resource held by lease"); }
            check(File.Exists(icon)&&Wait(c.InspectResourcesAsync()).RetainedPaths.Contains(icon),"Canceled draft conservatively retains imported asset");
            var gate=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var assetWork=c.AssetWorkAsync(async token=> { await gate.Task.WaitAsync(token); return true; },CancellationToken.None);
            check(!Wait(c.InspectResourcesAsync()).CanConsiderCleanup,"Unknown running import blocks cleanup proof"); gate.SetResult(true); Wait(assetWork);
            current=f.Settings; ticket=c.Ticket(current.Entries[0].Id)!;
            f.External(d=> { var w=d.Widgets[0]; var item=w.Root.Items.Single(i=>i.Id==ticket.Id); w.Root.Items.Remove(item); w.Root.Items.Add(new App.FolderLauncherItem { Id=Guid.NewGuid(),Name="Future folder",Content=new() { Items=[item] } }); });
            check(Wait(c.ApplyAssetAsync(ticket,null,"Moved metadata",true)).Confirmed,"Async result resolves current owner after move into future container");
            check(!f.Settings.Binding!.Editable&&c.State.GetDocument()!.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().Single().Content.Items[0].Name=="Moved metadata","Unsupported container preserved and flat editing blocked");
            check(!Wait(binding.AddAsync(Entry())).Confirmed,"Old editable projection cannot overwrite newly unsupported document");
            Pump(c.StopAsync()); f.Context=f.Open(); Wait(f.Context.InitializeAsync());
            check(f.Context.State.Status==App.LauncherLoadStatus.Valid&&!f.Settings.Binding!.Editable,"Restart preserves future container and unsupported-view guard");
        }
        Errors(check); LargeAndVisual(check); UiAndLaunch(check); Initialization(check); DialogsAndEditor(check);
    }
    private static void Errors(Action<bool,string> check)
    {
        using(var f=new Fixture())
        {
            var s=f.Settings; var hash=f.Context.State.Stored!.Hash;
            f.Storage.FailWrite=true;
            var result=Wait(s.Binding!.AddAsync(Entry()));
            check(!result.Confirmed&&f.Context.State.Stored!.Hash==hash&&f.Settings.Entries.Count==3,"Write failure never publishes candidate or false success");
            f.Storage.FailWrite=false; f.Storage.UnknownWrite=true;
            result=Wait(s.Binding.AddAsync(Entry()));
            check(result.Status==App.LauncherCommitStatus.Indeterminate,"Unknown write outcome latches structured indeterminate status");
            int writes=f.Storage.Writes;
            check(!Wait(s.Binding.AddAsync(Entry())).Confirmed&&f.Storage.Writes==writes,"Unknown write outcome blocks subsequent writes");
            check(!Wait(f.Context.InspectResourcesAsync()).CanConsiderCleanup,"Unknown storage outcome prohibits cleanup");
        }
        using(var f=new Fixture())
        {
            var backup=Path.Combine(f.Root,"Backups"); if(Directory.Exists(backup))Directory.Delete(backup,true); File.WriteAllText(backup,"synthetic obstruction");
            var result=Wait(f.Settings.Binding!.AddAsync(Entry()));
            check(result.Status==App.LauncherCommitStatus.BackupFailed&&f.Settings.Entries.Count==3,"Backup failure prevents mutation before writer");
        }
        foreach(var status in new[]{App.LauncherCommitStatus.Conflict,App.LauncherCommitStatus.BackupFailed,App.LauncherCommitStatus.Indeterminate,App.LauncherCommitStatus.Invalid,App.LauncherCommitStatus.WriteFailed})
        {
            var key=App.LauncherAggregateContext.ErrorKey(new(status)); var de=App.Localization.Get(key,"de"); var en=App.Localization.Get(key,"en");
            check(de!=key&&en!=key&&de!=en,"Structured localized DE/EN error: "+status);
        }
    }
    private static void LargeAndVisual(Action<bool,string> check)
    {
        using var f=new Fixture(125); var c=f.Context; var s=f.Settings;
        check(s.Entries.Count==125&&s.EntryLimit==int.MaxValue,"V2 projection retains more than 100 entries");
        var burst=Stopwatch.StartNew(); var operations=Enumerable.Range(0,20).Select(i=>s.Binding!.AddAsync(Entry("Burst "+i))).ToArray();
        Pump(Task.WhenAll(operations)); burst.Stop();
        check(operations.All(t=>t.Result.Confirmed)&&f.Settings.Entries.Count==145,"Serialized rapid stale-token adds lose no entries");
        f.Storage.DelayMs=250; var slow=f.Settings.Binding!.AddAsync(Entry("Slow synthetic store")); bool posted=false;
        SynchronizationContext.Current!.Post(_=>posted=true,null);
        var response=Stopwatch.StartNew(); while(!posted&&response.ElapsedMilliseconds<150) { Application.DoEvents(); Thread.Sleep(1); } check(posted&&!slow.IsCompleted,"UI message loop responds while synchronous storage waits on worker"); Wait(slow); f.Storage.DelayMs=0;
        Directory.CreateDirectory(c.IconDirectory);
        for(int i=0;i<80;i++) using(var image=new Bitmap(24,24)) { using(var g=Graphics.FromImage(image))g.Clear(Color.FromArgb(255,i*3,80,140)); image.Save(Path.Combine(c.IconDirectory,Guid.NewGuid().ToString("N")+".png")); }
        var pool=Directory.GetFiles(c.IconDirectory); f.External(d=> { for(int i=0;i<d.Widgets[0].Root.Items.Count;i++)d.Widgets[0].Root.Items[i].CustomIcon=pool[i%pool.Length]; }); Wait(c.RefreshAsync());
        var timings=new List<double>(); for(int i=0;i<10;i++) { var sw=Stopwatch.StartNew(); Wait(f.Settings.Binding!.AddAsync(Entry("Pool "+i))); timings.Add(sw.Elapsed.TotalMilliseconds); }
        Console.WriteLine($"METRIC burst20={burst.Elapsed.TotalMilliseconds:F1}ms; pool80/entries{f.Settings.Entries.Count} commit median={timings.Order().ElementAt(5):F1}ms max={timings.Max():F1}ms; synthetic delayed store=250ms UI-responsive");
        var output=Path.GetFullPath(Path.Combine("docs","validation","quicklauncher-01c2")); Directory.CreateDirectory(output);
        Bitmap? left=null,right=null;
        int comparisons=0;
        foreach(int dpi in new[]{96,144,192}) foreach(int columns in new[]{2,4,6}) foreach(bool names in new[]{false,true}) foreach(var style in Enum.GetValues<App.SystemWidgetStyle>())
        {
            var v2=f.Settings; v2.Columns=columns; v2.ShowNames=names; v2.MaximumHeight=300; v2.Style=style;
            var legacy=v2.Clone(); legacy.Binding=null;
            using var oldForm=new App.LauncherWidgetForm(legacy,"de",_=>{},_=>throw new Exception("Unexpected legacy write"),()=>{});
            using var newForm=new App.LauncherWidgetForm(v2,"de",_=>{},_=>throw new Exception("Unexpected whole-list write"),()=>{});
            SeedIcons(oldForm,legacy); SeedIcons(newForm,v2);
            using var a=oldForm.RenderBitmap(900,dpi); using var b=newForm.RenderBitmap(900,dpi);
            if(a.Size!=b.Size||!PixelsEqual(a,b))throw new Exception("Synthetic render mismatch"); comparisons++;
            if(dpi==96&&columns==4&&names&&style==App.SystemWidgetStyle.Glow) { left=(Bitmap)a.Clone(); right=(Bitmap)b.Clone(); }
        }
        check(comparisons==3*3*2*Enum.GetValues<App.SystemWidgetStyle>().Length,"Legacy/V2 synthetic frame, title, spacing, scroll and DPI render matrix matches");
        using(left)using(right)using(var comparison=new Bitmap(left!.Width*2+30,left.Height+36))
        { using var g=Graphics.FromImage(comparison); g.Clear(Color.FromArgb(35,35,40)); using var font=new Font("Segoe UI",10); g.DrawString("Legacy fixture",font,Brushes.White,8,6); g.DrawString("Isolated V2 fixture",font,Brushes.White,left.Width+24,6); g.DrawImage(left,0,36); g.DrawImage(right!,left.Width+30,36); comparison.Save(Path.Combine(output,"legacy-v2-comparison.png")); }
        File.WriteAllText(Path.Combine(output,"measurements.txt"),$"Synthetic host run; {comparisons} paired bitmap renders (96/144/192 DPI, 2/4/6 columns, names on/off, all styles).\nBurst20={burst.Elapsed.TotalMilliseconds:F1}ms\n80 shared PNGs; 10 commits median={timings.Order().ElementAt(5):F1}ms max={timings.Max():F1}ms\nNo general pixel-identity or real-desktop claim.\n");
        var wait=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending=c.AssetWorkAsync(async token=> { wait.SetResult(true); await Task.Delay(Timeout.Infinite,token); return true; },CancellationToken.None); Wait(wait.Task);
        f.Storage.DelayMs=100; var queued=f.Settings.Binding!.AddAsync(Entry("Shutdown drain")); Pump(c.StopAsync());
        check(queued.IsCompleted&&queued.Result.Confirmed&&pending.IsCompleted&&c.IsStopping,"Shutdown cancels owned downloads and drains queued commit before disposal");
    }
    private static bool PixelsEqual(Bitmap a,Bitmap b)
    { for(int y=0;y<a.Height;y++)for(int x=0;x<a.Width;x++)if(a.GetPixel(x,y)!=b.GetPixel(x,y))return false; return true; }
    private static void SeedIcons(App.LauncherWidgetForm form,App.LauncherSettings settings)
    {
        var icons=(Dictionary<string,Bitmap>)typeof(App.LauncherWidgetForm).GetField("icons",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(form)!;
        foreach(var entry in settings.Entries) { var key=entry.WebsiteIcon??entry.Target; if(icons.ContainsKey(key))continue; var image=new Bitmap(32,32); using(var g=Graphics.FromImage(image)) { g.Clear(Color.CornflowerBlue); g.FillEllipse(Brushes.Gold,5,5,22,22); } icons[key]=image; }
    }
    private static void UiAndLaunch(Action<bool,string> check)
    {
        using var f=new Fixture(); var c=f.Context;
        foreach(var language in new[]{"de","en"})
        {
            var projection=f.Settings; var legacy=projection.Clone(); legacy.Binding=null;
            using var oldForm=new App.LauncherWidgetForm(legacy,language,_=>{},_=>{},()=>{});
            using var newForm=new App.LauncherWidgetForm(projection,language,_=>{},_=>{},()=>{});
            typeof(App.LauncherWidgetForm).GetMethod("PopulateMenu",Private)!.Invoke(oldForm,[legacy.Entries[0]]);
            typeof(App.LauncherWidgetForm).GetMethod("PopulateMenu",Private)!.Invoke(newForm,[projection.Entries[0]]);
            var oldMenu=Field<ContextMenuStrip>(oldForm,"menu"); var newMenu=Field<ContextMenuStrip>(newForm,"menu");
            check(oldMenu.Items.Cast<ToolStripItem>().Select(i=>i.Text).SequenceEqual(newMenu.Items.Cast<ToolStripItem>().Select(i=>i.Text)),"Legacy/V2 existing context menu labels and order preserved: "+language);
        }
        using(var form=new App.LauncherWidgetForm(f.Settings,"en",_=>{},_=>throw new Exception("Forbidden whole-list write"),()=>{}))
        {
            form.EntryEditorForChecks=(_,target)=>Entry("UI added",target??"https://example.invalid/ui");
            Pump(form.AddForChecksAsync()); check(f.Settings.Entries.Any(e=>e.Name=="UI added"),"Existing launcher Add path uses ID binding without old save callback");
        }
        using(var owner=new Control())
        {
            _=owner.Handle; var gate=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously); bool began=false; int cleaned=0;
            string staging=Path.Combine(f.Root,"staged.lnk"); File.WriteAllText(staging,"synthetic exact bytes");
            check(App.LauncherDropDispatch.TryPostAsync(owner,async ()=> { began=true; await gate.Task; var result=await f.Settings.Binding!.AddAsync(Entry("Dropped",staging)); if(!result.Confirmed)throw new Exception("Drop import"); },()=> { cleaned++; File.Delete(staging); },out var completion),"Async drop accepted and deferred");
            Application.DoEvents(); check(began&&File.Exists(staging)&&cleaned==0,"OLE staging retained across asynchronous persistence"); owner.Dispose();
            check(File.Exists(staging),"Closing owner during active drop does not remove import source"); gate.SetResult(true); Pump(completion);
            var entry=f.Settings.Entries.Single(e=>e.Name=="Dropped");
            check(cleaned==1&&!File.Exists(staging)&&entry.ManagedShortcut&&File.ReadAllText(entry.Target)=="synthetic exact bytes","Drop copies shortcut bytes once and cleans staging after confirmed import");
            var same=f.Settings; Wait(same.Binding!.EditAsync(entry,entry with { Name="Dropped renamed" }));
            check(f.Settings.Entries.Single(e=>e.Id==entry.Id).Target==entry.Target,"Editing existing managed shortcut does not recreate or resolve it");
        }
        string file=Path.Combine(f.Root,"test document.txt"); File.WriteAllText(file,"test");
        foreach(var target in new[]{file,f.Root,"https://example.invalid/start",Environment.ProcessPath!})
        {
            var entry=Entry("Controlled target",target); Wait(f.Settings.Binding!.AddAsync(entry)); c.Start(entry.Id);
            check(f.Starts[^1].FileName==target&&f.Starts[^1].UseShellExecute,"Controlled shell adapter preserves target: "+Path.GetFileName(target));
        }
        var program=f.Settings.Entries.Last(); f.External(d=> { var item=App.LauncherAggregateContext.Find(d,program.Id)!.Value.Item; item.LaunchTarget.Arguments="--launcher-child"; item.LaunchTarget.WorkingDirectory=f.Root; }); Wait(c.RefreshAsync()); c.Start(program.Id);
        check(f.Starts[^1].Arguments=="--launcher-child"&&f.Starts[^1].WorkingDirectory==f.Root,"Program arguments and hidden working directory survive UI projection");
        check(f.Starts.Count==5,"No real program or website started: injected adapter records only");
        using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:c); var messages=new List<string>(); manager.LauncherMessageSink=messages.Add;
        manager.Start(); Pump(manager.LauncherReady);
        check(manager.LauncherFormForChecks!=null&&!manager.LauncherFormForChecks.Visible,"WidgetManager creates existing renderer without productive desktop attachment");
        manager.SetEditing(true); var settings=manager.Settings; settings.Launcher.Locked=true; settings.Launcher.Enabled=false; manager.Preview(settings);
        check(manager.LauncherFormForChecks==null,"Preview disable closes isolated launcher window");
        manager.CancelPreview(manager.Settings); check(manager.LauncherFormForChecks!=null&&manager.Settings.Launcher.Entries.Count==f.Settings.Entries.Count,"Cancel reopens current confirmed content");
        manager.SetEditing(true); settings=manager.Settings; settings.Launcher.Locked=true;
        check(Wait(manager.CommitPreviewAsync(settings))&&manager.Settings.Launcher.Locked,"Manager asynchronous presentation commit confirms lock state");
        Pump(manager.StopLauncherAsync());
    }
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private static T Field<T>(object instance,string name)=>(T)instance.GetType().GetField(name,Private)!.GetValue(instance)!;
    private static void Until(Func<bool> ready) { var sw=Stopwatch.StartNew(); while(!ready()) { Application.DoEvents(); Thread.Sleep(2); if(sw.ElapsedMilliseconds>8000)throw new TimeoutException("UI fixture condition"); } }
    private sealed class SyntheticHttp(byte[] png,Task? gate=null,bool broken=false) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)
        {
            if(gate!=null)await gate.WaitAsync(token);
            bool image=request.RequestUri!.AbsolutePath.EndsWith(".png")||request.RequestUri.AbsolutePath.EndsWith(".ico");
            var content=image?new ByteArrayContent(broken?[1,2,3]:png):(HttpContent)new StringContent("<html><title>Synthetic website title</title><link rel='icon' href='/fixture.png'></html>");
            content.Headers.ContentType=new(image?"image/png":"text/html");
            return new(System.Net.HttpStatusCode.OK) { Content=content };
        }
    }
    private static void DialogsAndEditor(Action<bool,string> check)
    {
        byte[] png; using(var image=new Bitmap(24,24))using(var stream=new MemoryStream()) { image.Save(stream,System.Drawing.Imaging.ImageFormat.Png); png=stream.ToArray(); }
        using(var f=new Fixture(http:()=>new SyntheticHttp(png)))
        {
            using(var dialog=new App.LauncherEntryForm(null,"en",App.SystemWidgetStyle.Glow,false,dropped:"https://example.invalid/dialog",draftSession:f.Context.CreateDraft()))
            {
                _=dialog.Handle; typeof(App.LauncherEntryForm).GetMethod("RefreshIconPreview",Private)!.Invoke(dialog,null);
                Until(()=>Field<Dictionary<string,string>>(dialog,"automaticIcons").Count>0&&Field<TextBox>(dialog,"name").Text=="Synthetic website title");
                check(true,"Actual entry dialog applies synthetic favicon and asynchronous website title");
                Field<TextBox>(dialog,"name").Text="User name";
                string source=Path.Combine(f.Root,"selected.png"); File.WriteAllBytes(source,png); Pump(dialog.SelectCustomIconAsync(source));
                string imported=Field<string>(dialog,"customIcon");
                check(dialog.IconIntent&&File.Exists(imported)&&Wait(f.Context.InspectResourcesAsync()).RetainedPaths.Contains(imported),"Actual custom icon import is held in draft lease");
                Field<TextBox>(dialog,"target").Text="https://example.invalid/another";
                check(Field<TextBox>(dialog,"name").Text=="User name","Target refresh cannot overwrite manually entered website name");
                dialog.Dispose(); check(File.Exists(imported),"Closing actual icon dialog retains canceled import");
            }
            using var manager=new App.WidgetManager(()=>{},registryPath:f.Key,launcherContext:f.Context); manager.LauncherMessageSink=_=>{};
            manager.Start(); Pump(manager.LauncherReady);
            App.WidgetEditSession? session=null;
            using var editor=new App.WidgetSettingsEditor(manager.Settings,preview:value=>session!.Preview(value));
            editor.ConfigureLauncher(()=>manager.LauncherEntries.ToList(),_=>throw new Exception("Forbidden opaque save"),f.Context);
            manager.LauncherEntriesChanged+=editor.RefreshLauncherEntries;
            session=new(manager,editor.ReadWidgetSettings,editor.LoadSettings); session.Begin();
            check(!session.IsDirty,"Actual settings editor begins with clean V2 presentation draft");
            Wait(f.Settings.Binding!.AddAsync(Entry("Immediate UI content"))); Wait(f.Context.PositionAsync(f.Settings.Binding!.WidgetId,f.Settings.Binding.Version,new Point(11,22)));
            check(!session.IsDirty,"Immediate content and position commits do not dirty presentation session");
            Field<NumericUpDown>(editor,"launcherColumns").Value=6;
            check(session.IsDirty&&f.Settings.Columns==6&&f.Context.State.GetDocument()!.Widgets[0].Presentation.Columns==4,"Actual settings controls preview presentation without persistence");
            session.Discard(); check(!session.IsDirty&&f.Settings.Columns==4&&f.Settings.Location==new Point(11,22)&&f.Settings.Entries.Any(e=>e.Name=="Immediate UI content"),"Actual Discard preserves immediate content and position");
            Field<CheckBox>(editor,"launcherLocked").Checked=true;
            check(Wait(session.SaveAsync())&&!session.IsDirty&&f.Settings.Locked,"Actual async settings Save confirms lock and clean baseline");
            var list=Field<App.LauncherEntryList>(editor,"launcherList"); var entries=Field<ListBox>(list,"list"); var actions=Field<List<Button>>(list,"actions");
            entries.SelectedIndex=0; var selected=(App.LauncherEntry)entries.SelectedItem!; var staleOrder=f.Settings;
            Wait(staleOrder.Binding!.MoveAsync(staleOrder.Entries,0,1));
            // Deliberately restore displayed stale rows: UI actions must use displayed IDs, not current indices.
            entries.Items.Clear(); foreach(var e in staleOrder.Entries)entries.Items.Add(e); entries.SelectedIndex=0;
            typeof(App.LauncherEntryList).GetMethod("Act",Private)!.Invoke(list,[2]); Until(()=>!f.Settings.Entries.Any(e=>e.Id==selected.Id));
            check(f.Settings.Entries.Any(e=>e.Id==staleOrder.Entries[1].Id),"Existing list Delete resolves displayed ID even after concurrent reorder");
            session.TryLeaveAsync(()=>App.WidgetEditDecision.Discard).GetAwaiter().GetResult();
            manager.LauncherEntriesChanged-=editor.RefreshLauncherEntries;
            Pump(manager.StopLauncherAsync());
        }
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using(var f=new Fixture(http:()=>new SyntheticHttp(png,release.Task)))
        {
            using var dialog=new App.LauncherEntryForm(null,"de",App.SystemWidgetStyle.Glow,false,dropped:"https://example.invalid/pending",draftSession:f.Context.CreateDraft());
            _=dialog.Handle; typeof(App.LauncherEntryForm).GetMethod("RefreshIconPreview",Private)!.Invoke(dialog,null);
            var pause=Task.Delay(500); Pump(pause); int writes=f.Storage.Writes; dialog.Dispose(); release.SetResult(); Pump(f.Context.StopAsync());
            check(f.Storage.Writes==writes,"Closing dialog during delayed download produces no orphan document commit");
        }
        using(var f=new Fixture(http:()=>new SyntheticHttp(png,broken:true)))
        {
            using var icons=f.Context.CreateIconStore(); string? result=Wait(f.Context.AssetWorkAsync(token=>icons.FetchAsync("https://example.invalid/bad",token),CancellationToken.None));
            check(result==null&&f.Settings.Entries.Count==3,"Invalid downloaded image leaves confirmed content unchanged");
        }
    }
    private static void Initialization(Action<bool,string> check)
    {
        foreach(var raw in new[]{"{broken","{\"SchemaVersion\":99,\"Revision\":0,\"Widgets\":[]}"})
        {
            using var f=new Fixture(initialize:false); f.Storage.Write(raw); var result=Wait(f.Context.InitializeAsync());
            check((result.Status is App.LauncherLoadStatus.Corrupt or App.LauncherLoadStatus.Unsupported)&&!f.Settings.Binding!.Editable&&f.Context.MigrationResult==null,"Invalid/future V2 never falls back to Legacy migration");
        }
        using(var f=new Fixture(initialize:false,language:"en"))
        {
            using(var key=Registry.CurrentUser.CreateSubKey(f.Key))key.DeleteValue("LauncherWidgetConfiguration");
            check(Wait(f.Context.InitializeAsync()).Status==App.LauncherLoadStatus.Missing&&f.Context.MigrationResult!.Outcome==App.LauncherMigrationOutcome.NoConfiguration,"Missing V2 and Legacy remains missing, without invented defaults");
        }
        using(var f=new Fixture(initialize:false,language:"en"))
        {
            using(var key=Registry.CurrentUser.CreateSubKey(f.Key))key.SetValue("LauncherWidgetConfiguration",JsonSerializer.Serialize(new App.LauncherSettings { Enabled=true,Entries=[Entry()] }));
            check(Wait(f.Context.InitializeAsync()).Status==App.LauncherLoadStatus.Valid&&f.Context.MigrationResult!.Outcome==App.LauncherMigrationOutcome.Migrated,"Synthetic startup migration uses approved coordinator and protected baseline");
            check(f.Context.State.GetDocument()!.Widgets[0].Name==App.Localization.Get("LauncherTitle","en"),"Migrated title uses initialized English language context");
            check(Directory.EnumerateFiles(Path.Combine(f.Root,"Backups"),"manifest.json",SearchOption.AllDirectories).Any(),"Startup migration creates independently retained archive");
        }
        using(var f=new Fixture(initialize:false))
        {
            check(Wait(f.Context.InitializeAsync()).Status==App.LauncherLoadStatus.Missing&&f.Context.MigrationResult!.Outcome==App.LauncherMigrationOutcome.SourceArchivedAndBlocked,"Uninterpretable Legacy archived and migration blocked");
        }
        using(var f=new Fixture(initialize:false))
        {
            using(var repo=f.Repository()) { var empty=new App.LauncherDocument(); if(!repo.Initialize(empty).Confirmed)throw new Exception("Empty init"); }
            check(Wait(f.Context.InitializeAsync()).Status==App.LauncherLoadStatus.Valid&&f.Context.MigrationResult==null&&f.Context.State.GetDocument()!.Widgets.Count==0,"Intentionally empty V2 never treated as missing or remigrated");
        }
        foreach(bool multiple in new[]{false,true})using(var f=new Fixture())
        {
            f.External(d=> { if(multiple)d.Widgets.Add(f.Document(1).Widgets[0]); else d.Widgets[0].Root.Items.Add(new App.MultiLauncherItem { Id=Guid.NewGuid(),Name="Future multi",Jobs=[new() { Id=Guid.NewGuid(),LaunchTarget=new() { Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/job" } }] }); });
            Wait(f.Context.RefreshAsync()); var hash=f.Context.State.Stored!.Hash;
            check(!f.Settings.Binding!.Editable&&!Wait(f.Settings.Binding.AddAsync(Entry())).Confirmed&&f.Context.State.Stored.Hash==hash,"Future "+(multiple?"multiple widgets":"multistarter")+" remain intact behind flat-view guard");
        }
        using(var f=new Fixture())
        {
            f.External(d=>d.AdditionalData=new() { ["FutureResource"]=JsonSerializer.SerializeToElement("unknown-resource.png") }); Wait(f.Context.RefreshAsync());
            check(!Wait(f.Context.InspectResourcesAsync()).CanConsiderCleanup,"Unknown extension reference propagates into aggregate cleanup prohibition");
        }
        using(var f=new Fixture())
        {
            var ticket=f.Context.Ticket(f.Settings.Entries[0].Id)!;
            f.External(d=> { var moved=d.Widgets[0].Root.Items[0]; d.Widgets[0].Root.Items.RemoveAt(0); var other=f.Document(0).Widgets[0]; other.Root.Items.Add(moved); d.Widgets.Add(other); });
            check(Wait(f.Context.ApplyAssetAsync(ticket,null,"New owner metadata",true)).Confirmed
                &&f.Context.State.GetDocument()!.Widgets[1].Root.Items.Single().Name=="New owner metadata","Late result resolves ID after external move to another widget owner");
        }
    }
}
