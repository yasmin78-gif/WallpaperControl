extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Collections.Concurrent;
using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static class LauncherPhase04Tests
{
    static readonly string Output=Path.GetFullPath("docs/validation/quicklauncher-04");
    internal static void Run(Action<bool,string> check)
    {
        Exception? error=null;var thread=new Thread(()=>{try{App.Localization.RefreshAvailableLanguages();using var marshal=new Control();_=marshal.Handle;SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());Domain(check);Runner(check);Cancellation(check);DispatchBoundary(check);Processes(check);Editor(check);Integration(check);LauncherPhase04UiTests.Run(check);Visual(check);}catch(Exception ex){error=ex;}}){IsBackground=true};thread.SetApartmentState(ApartmentState.STA);thread.Start();if(!thread.Join(180000))throw new TimeoutException("Phase 04 isolated UI suite");if(error!=null)throw new Exception("Phase 04",error);
    }
    internal sealed class Clock
    {
        internal readonly ConcurrentQueue<(int Ms,TaskCompletionSource Done)> Pending=new();
        internal Task Delay(int ms,CancellationToken token){var done=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var registration=token.Register(()=>done.TrySetCanceled(token));Pending.Enqueue((ms,done));return done.Task.ContinueWith(t=>{registration.Dispose();t.GetAwaiter().GetResult();},CancellationToken.None,TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);}
        internal int Next(){Until(()=>Pending.Count>0);if(!Pending.TryDequeue(out var step))throw new Exception();step.Done.TrySetResult();return step.Ms;}
    }
    internal static App.MultiLauncherItem Multi(Fixture f,int count=3)
    {
        string icon=Path.Combine(f.Root,"Icons","synthetic.png");return new(){Id=Guid.NewGuid(),Name="Synthetischer Arbeitsplatz",Jobs=Enumerable.Range(0,count).Select(i=>{string path=Path.Combine(f.Root,"tool-"+i+".exe");File.WriteAllText(path,"isolated adapter only");return new App.LauncherLaunchJob{Id=Guid.NewGuid(),Name="Werkzeug "+(i+1),DelayAfterMs=(i+1)*10,SkipIfRunning=true,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Program,Target=path,Arguments="--private-fixture",WorkingDirectory=f.Root,CustomIcon=icon}};}).ToList()};
    }
    internal static App.MultiLauncherItem Add(Fixture f,App.MultiLauncherItem multi,Guid? container=null)
    {var c=f.Context;var w=c.Widgets[0];if(!Wait(c.SaveMultiAsync(w.Id,container??w.Id,c.State.Version,null,multi)).Confirmed)throw new Exception("Seed multistarter failed");return (App.MultiLauncherItem)App.LauncherOperations.Locate(c.Widgets[0],multi.Id)!.Value.Item;}
    static void Domain(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en"})using(var f=LauncherPhase03ETests.Nested(language))
        {
            var c=f.Context;var w=c.Widgets[0];var nested=FirstFolder(FirstFolder(w.Root.Items).Content.Items);var original=Add(f,Multi(f),nested.Id);string fingerprint=App.LauncherOperations.Fingerprint(original);string other=JsonSerializer.Serialize(c.Widgets[1]);
            check(c.ProjectWidget(w.Id).Binding!.Editable&&App.LauncherOperations.Container(c.Widgets[0],nested.Id)!.Items.Any(i=>i.Id==original.Id),"Multistarter is editable in existing schema and nested container");
            var edited=App.LauncherMultiRunner.Copy(original);edited.Name="Arbeitsplatz geändert";edited.ErrorPolicy=App.LauncherErrorPolicy.Abort;edited.Jobs[0].DelayAfterMs=123;check(Wait(c.SaveMultiAsync(w.Id,nested.Id,c.State.Version,original,edited)).Confirmed,"Multistarter edit uses central strict writer");original=(App.MultiLauncherItem)App.LauncherOperations.Locate(c.Widgets[0],original.Id)!.Value.Item;
            check(Wait(c.DuplicateMultiAsync(w.Id,c.State.Version,original)).Confirmed,"Multistarter duplicate succeeds");var items=App.LauncherOperations.Container(c.Widgets[0],nested.Id)!.Items;int index=items.FindIndex(i=>i.Id==original.Id);var copy=(App.MultiLauncherItem)items[index+1];
            check(copy.Name==original.Name+(language=="de"?" (Kopie)":" (Copy)")&&copy.Id!=original.Id&&!copy.Jobs.Select(j=>j.Id).Intersect(original.Jobs.Select(j=>j.Id)).Any(),"Multi and all job identities renewed with localized sibling copy name");
            check(copy.Jobs.Select(j=>(j.Name,j.DelayAfterMs,j.SkipIfRunning,JsonSerializer.Serialize(j.LaunchTarget))).SequenceEqual(original.Jobs.Select(j=>(j.Name,j.DelayAfterMs,j.SkipIfRunning,JsonSerializer.Serialize(j.LaunchTarget))))&&JsonSerializer.Serialize(c.Widgets[1])==other,"Copy preserves job order/options/resources and unrelated widget");
            string stable=Raw(f);f.Storage.Fail=true;var result=Wait(c.RemoveMultiAsync(w.Id,c.State.Version,copy));f.Storage.Fail=false;check(!result.Confirmed&&Raw(f)==stable,"Failed multi removal publishes no partial structure");
            check(Wait(c.RemoveMultiAsync(w.Id,c.State.Version,copy)).Confirmed&&App.LauncherOperations.Locate(c.Widgets[0],copy.Id)==null,"Multi removal deletes selected item only");
            Pump(c.StopAsync());f.Context=f.Open();Wait(f.Context.InitializeAsync());var reloaded=(App.MultiLauncherItem)App.LauncherOperations.Locate(f.Context.Widgets[0],original.Id)!.Value.Item;check(App.LauncherOperations.Fingerprint(reloaded)==App.LauncherOperations.Fingerprint(original),"Saved multistarter roundtrips through isolated restart exactly");
        }
        using(var f=Seed())
        {
            var c=f.Context;var multi=Multi(f);string shortcut=Path.Combine(f.Root,"source.lnk");File.WriteAllText(shortcut,"synthetic shortcut bytes");multi.Jobs.Add(new(){Id=Guid.NewGuid(),Name="Verknüpfung",LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.ShellShortcut,Target=shortcut}});var saved=Add(f,multi);
            check(saved.Jobs[^1].LaunchTarget.ManagedShortcut&&c.Assets.Owns(saved.Jobs[^1].LaunchTarget.Target,App.LauncherResourceKind.ManagedShortcut)&&File.ReadAllBytes(saved.Jobs[^1].LaunchTarget.Target).SequenceEqual(File.ReadAllBytes(shortcut)),"Shell job materializes existing immutable shortcut asset without modifying original");
            var duplicateIds=App.LauncherDocumentJson.DeepCopy(c.State.GetDocument()!);((App.MultiLauncherItem)duplicateIds.Widgets[0].Root.Items.Last()).Jobs[0].Id=duplicateIds.Widgets[0].Id;check(App.LauncherDocumentValidation.Validate(duplicateIds).Any(i=>i.Code=="DuplicateId"),"Job identities remain in global document namespace");
        }
    }
    static App.FolderLauncherItem FirstFolder(IEnumerable<App.LauncherItem> items)=>items.OfType<App.FolderLauncherItem>().First();
    static void Runner(Action<bool,string> check)
    {
        using var f=Seed();var c=f.Context;var clock=new Clock();var dispatch=new ConcurrentQueue<string>();var multi=Add(f,Multi(f));var ids=multi.Jobs.Select(j=>j.Id).ToArray();
        c.ConfigureMultiForChecks((t,_)=>{dispatch.Enqueue(t.Target);if(t.Target==multi.Jobs[1].LaunchTarget.Target)throw new UnauthorizedAccessException("private arguments must not appear");return Task.CompletedTask;},(t,_)=>Task.FromResult(t.Target==multi.Jobs[0].LaunchTarget.Target?App.LauncherRunningState.Running:App.LauncherRunningState.Unknown),clock.Delay);
        var started=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);check(started.Started&&!c.StartMulti(multi.Id).Started&&c.MultiRunner.IsRunning(multi.Id),"Guard is set before first await and prevents repeated clicks");
        check(dispatch.IsEmpty&&c.MultiRunner.Status(multi.Id)!.Results[0].Outcome==App.LauncherJobOutcome.Skipped&&clock.Next()==10,"Running skip still gets D07 delay after non-final job");Until(()=>clock.Pending.Count>0);
        var changed=App.LauncherMultiRunner.Copy(multi);changed.Jobs[2].Name="Next-run-only";string next=Path.Combine(f.Root,"next.exe");File.WriteAllText(next,"never executed");changed.Jobs[2].LaunchTarget.Target=next;check(Wait(c.SaveMultiAsync(c.Widgets[0].Id,c.Widgets[0].Id,c.State.Version,multi,changed)).Confirmed,"Editing confirmed configuration while runner waits is allowed");
        check(clock.Next()==20,"Continuable error also receives non-final delay");var result=Wait(started.Completion);check(result.Results.Select(r=>r.Outcome).SequenceEqual(new[]{App.LauncherJobOutcome.Skipped,App.LauncherJobOutcome.Failed,App.LauncherJobOutcome.Started})&&result.Results.Select(r=>r.Id).SequenceEqual(ids),"Snapshot runner preserves order and continues after errors");
        check(dispatch.Last()==multi.Jobs[2].LaunchTarget.Target&&result.Results[2].Name==multi.Jobs[2].Name&&clock.Pending.IsEmpty,"Running snapshot ignores edits and has no final delay");
        check(!JsonSerializer.Serialize(result).Contains("private")&&!JsonSerializer.Serialize(result).Contains(f.Root)&&result.Results[1].Error=="AccessDenied","Results expose safe error codes without arguments paths or exception text");
        var again=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);clock.Next();Until(()=>clock.Pending.Count>0);clock.Next();Wait(again.Completion);check(dispatch.Last()==next,"Next run uses newly confirmed jobs");
        var abort=App.LauncherMultiRunner.Copy(changed);abort.ErrorPolicy=App.LauncherErrorPolicy.Abort;abort.Jobs[0].SkipIfRunning=false;abort.Jobs[0].LaunchTarget.Target=multi.Jobs[1].LaunchTarget.Target;var original=(App.MultiLauncherItem)App.LauncherOperations.Locate(c.Widgets[0],multi.Id)!.Value.Item;check(Wait(c.SaveMultiAsync(c.Widgets[0].Id,c.Widgets[0].Id,c.State.Version,original,abort)).Confirmed,"Abort policy can be persisted");var aborted=Wait(c.StartMulti(multi.Id).Completion);check(aborted.Results[0].Outcome==App.LauncherJobOutcome.Failed&&aborted.Results.Skip(1).All(r=>r.Outcome==App.LauncherJobOutcome.NotRun)&&clock.Pending.IsEmpty,"Abort policy starts no later job and schedules no delay");
    }
    static void Cancellation(Action<bool,string> check)
    {
        foreach(bool deleteWidget in new[]{false,true})using(var f=Seed())
        {
            var c=f.Context;var clock=new Clock();int calls=0;var multi=Add(f,Multi(f));c.ConfigureMultiForChecks((_,_)=>{Interlocked.Increment(ref calls);return Task.CompletedTask;},(_,_)=>Task.FromResult(App.LauncherRunningState.NotRunning),clock.Delay);
            var run=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);if(deleteWidget){var w=c.Widgets[0];check(Wait(c.RemoveWidgetAsync(w.Id,c.State.Version,App.LauncherAggregateContext.WidgetFingerprint(w))).Confirmed,"Widget deletion is confirmed while multi waits");}else Pump(c.StopAsync());
            var result=Wait(run.Completion);check(result.Canceled&&calls==1&&result.Results.Skip(1).All(j=>j.Outcome==App.LauncherJobOutcome.NotRun),"App stop/widget deletion cancels pending jobs and never undoes started process");
        }
        using(var f=Seed())
        {
            var c=f.Context;var clock=new Clock();var multi=Multi(f,2);string unique=Path.Combine(f.Root,"Icons","running-only.png");File.Copy(multi.Jobs[0].LaunchTarget.CustomIcon!,unique);multi.CustomIcon=unique;multi=Add(f,multi);var protection=Field<App.LauncherResourceProtection>(c,"protection");
            c.ConfigureMultiForChecks((_,_)=>Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),clock.Delay);var a=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);check(protection.Inspect().RetainedPaths.Contains(unique),"Running snapshot independently holds custom icon resource lease");
            var other=App.LauncherMultiRunner.Copy(multi);other.Id=Guid.NewGuid();foreach(var job in other.Jobs)job.Id=Guid.NewGuid();other.Name="Parallel";other.CustomIcon=null;other=Add(f,other);var b=c.StartMulti(other.Id);Until(()=>clock.Pending.Count==2);check(c.MultiRunner.ActiveCount==2,"Independent multistarters run concurrently");
            check(Wait(c.RemoveMultiAsync(c.Widgets[0].Id,c.State.Version,multi)).Confirmed&&protection.Inspect().RetainedPaths.Contains(unique),"Deleting item does not invalidate running snapshot resources");clock.Next();clock.Next();Wait(a.Completion);Wait(b.Completion);check(c.MultiRunner.ActiveCount==0&&!protection.Inspect().RetainedPaths.Contains(unique),"Completed runs release snapshot leases without deleting files");
        }
    }
    sealed class NoopLease:IDisposable {public void Dispose(){}}
    static void DispatchBoundary(Action<bool,string> check)
    {
        using var f=Seed();var multi=Add(f,Multi(f,1));var empty=Multi(f,0);string unchanged=Raw(f);check(!Wait(f.Context.SaveMultiAsync(f.Context.Widgets[0].Id,f.Context.Widgets[0].Id,f.Context.State.Version,null,empty)).Confirmed&&Raw(f)==unchanged,"Empty multistarter draft cannot be committed");
        Pump(f.Context.StopAsync());ApartmentState apartment=ApartmentState.Unknown;System.Diagnostics.ProcessStartInfo? info=null;
        f.Context=App.LauncherAggregateContext.CreateIsolated(f.Key,f.Root,f.Storage,start:value=>{apartment=Thread.CurrentThread.GetApartmentState();info=value;});Wait(f.Context.InitializeAsync());var c=f.Context;string raw=Raw(f);int backups=Backups(f);var result=Wait(c.StartMulti(multi.Id).Completion);
        check(apartment==ApartmentState.STA&&info?.UseShellExecute==true&&info.WorkingDirectory==f.Root&&result.Results[0].Outcome==App.LauncherJobOutcome.Started,"Default dispatch invokes only injected start adapter on dedicated STA thread");
        check(Raw(f)==raw&&Backups(f)==backups,"Runtime progress and completion create no document revisions or persistence transactions");
        var pending=new ConcurrentQueue<TaskCompletionSource>();var runner=new App.LauncherMultiRunner((_,_)=>Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.NotRunning),(_,token)=>{var done=new TaskCompletionSource();token.Register(()=>done.TrySetCanceled(token));pending.Enqueue(done);return done.Task;},_=>new NoopLease());
        var a=runner.Start(Guid.NewGuid(),Multi(f,2));var b=runner.Start(Guid.NewGuid(),Multi(f,2));Until(()=>pending.Count==2);runner.CancelMissingWidgets([]);check(Wait(a.Completion).Canceled&&Wait(b.Completion).Canceled&&runner.ActiveCount==0,"Synchronous cancellation continuations cannot mutate active enumeration or deadlock");Pump(runner.StopAsync());
    }
    static void Processes(Action<bool,string> check)
    {
        string target=@"C:\Tools\editor.exe";
        check(App.LauncherProcessProbe.Compare(target,[new(@"C:\Other\editor.exe")])==App.LauncherRunningState.NotRunning,"Same executable name with different path is not a running match");
        check(App.LauncherProcessProbe.Compare(target,[new(@"c:\tools\EDITOR.exe")])==App.LauncherRunningState.Running,"Actual normalized path match is Running");
        check(App.LauncherProcessProbe.Compare(target,[new(null)])==App.LauncherRunningState.Unknown,"Inaccessible or exited process is Unknown");
        check(App.LauncherProcessProbe.Compare(target,[new(null),new(target)])==App.LauncherRunningState.Running,"Proven matching image wins despite unrelated unknown candidate");
        foreach(var kind in new[]{App.LauncherLaunchTargetKind.Website,App.LauncherLaunchTargetKind.File,App.LauncherLaunchTargetKind.Folder,App.LauncherLaunchTargetKind.ShellShortcut})check(App.LauncherProcessProbe.Check(new(){Kind=kind,Target="synthetic"})==App.LauncherRunningState.Unknown,"Non-direct target makes no unfounded running assertion: "+kind);
        check(App.LauncherProcessProbe.Check(new(){Kind=App.LauncherLaunchTargetKind.Program,Target=Environment.ProcessPath!})==App.LauncherRunningState.Running,"Read-only native probe recognizes this isolated test process by executable image");
        using var f=Seed();string program=Path.Combine(f.Root,"app.exe"),file=Path.Combine(f.Root,"doc.txt"),link=Path.Combine(f.Root,"link.lnk");foreach(string path in new[]{program,file,link})File.WriteAllText(path,"isolated");
        foreach(string path in new[]{program,file,link,f.Root,"https://example.invalid/synthetic"}){var targetValue=App.LauncherMultiTargets.FromEntry(new(Guid.NewGuid(),"Synthetic",path,path==program?"--synthetic":""),path==program?f.Root:null);var info=App.LauncherMultiTargets.StartInfo(targetValue);check(info.UseShellExecute&&info.FileName==path&&info.Arguments==(path==program?"--synthetic":""),"Dispatch preserves supported target without command shell: "+targetValue.Kind);}
        foreach(string path in new[]{file,link,f.Root,"https://example.invalid/synthetic"}){bool rejected=false;try{App.LauncherMultiTargets.FromEntry(new(Guid.NewGuid(),"Synthetic",path,"--forbidden"),f.Root);}catch(ArgumentException){rejected=true;}check(rejected,"Non-direct targets reject separate arguments and working directory");}
    }
    static void Editor(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en"})foreach(bool dark in new[]{false,true})using(var f=Seed(language))using(var root=Window(f,dark))
        {
            var source=Multi(f);string fingerprint=App.LauncherOperations.Fingerprint(source);using var form=new App.LauncherMultiForm(source,f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,dark);form.Show(root);Application.DoEvents();
            form.MoveJob(0,3);check(Field<App.MultiLauncherItem>(form,"value").Jobs.Last().Id==source.Jobs[0].Id,"Editor up/down insertion reorders draft only");form.DuplicateJob();var draft=Field<App.MultiLauncherItem>(form,"value");check(draft.Jobs.Select(j=>j.Id).Distinct().Count()==4&&App.LauncherOperations.Fingerprint(source)==fingerprint,"Job duplicate renews ID without editing original");
            Field<TextBox>(form,"name").Text="Geprüfter Multistarter";((Button)form.AcceptButton!).PerformClick();check(form.Result?.Jobs.Count==4&&form.Result.Name=="Geprüfter Multistarter"&&App.LauncherOperations.Fingerprint(source)==fingerprint,"Save yields independent complete draft result");
            using var cancel=new App.LauncherMultiForm(source,f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,dark);cancel.Show(root);Application.DoEvents();((Button)cancel.CancelButton!).PerformClick();check(cancel.Result==null&&App.LauncherOperations.Fingerprint(source)==fingerprint,"Cancel editor leaves confirmed model untouched");
        }
    }
    static void Integration(Action<bool,string> check)
    {
        using var f=LauncherPhase03ETests.Nested();var c=f.Context;var clock=new Clock();c.ConfigureMultiForChecks((_,_)=>Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),clock.Delay);using var root=Window(f);var chain=LauncherPhase03ETests.Cascade(f,root,3);var source=Add(f,Multi(f,2),chain[3].CurrentContainerId);root.Apply(c.ProjectWidget(c.Widgets[0].Id),"de");
        Click(chain[3],source.Id);Until(()=>clock.Pending.Count>0);check(root.MiniForChecks==null&&chain.Skip(1).All(w=>w.IsDisposed)&&c.MultiRunner.IsRunning(source.Id),"Starting deep multi closes entire mini family while execution remains independent");
        int ticks=0;using var timer=new System.Windows.Forms.Timer{Interval=15};timer.Tick+=(_,_)=>ticks++;timer.Start();Until(()=>ticks>=3);check(c.MultiRunner.IsRunning(source.Id),"UI timers remain responsive throughout controlled delay");clock.Next();Pump(c.MultiRunner.Status(source.Id)!.Running?WaitFor(c,source.Id):Task.CompletedTask);
        var folder=FirstFolder(c.Widgets[0].Root.Items);var multi=(App.MultiLauncherItem)App.LauncherOperations.Locate(c.Widgets[0],source.Id)!.Value.Item;
        check(Wait(c.DuplicateFolderAsync(c.Widgets[0].Id,c.State.Version,folder)).Confirmed,"Folder duplication remains available with nested multi-capable model");
        var copy=c.Widgets[0].Root.Items.OfType<App.FolderLauncherItem>().Single(x=>x.Name.Contains("Kopie"));var copiedMulti=All(copy.Content.Items).OfType<App.MultiLauncherItem>().Single();check(copiedMulti.Id!=multi.Id&&!copiedMulti.Jobs.Select(j=>j.Id).Intersect(multi.Jobs.Select(j=>j.Id)).Any(),"Deep folder copy renews nested multi and job IDs");
        check(Wait(c.MoveTreeAsync(c.Widgets[0].Id,c.State.Version,chain[3].CurrentContainerId!.Value,multi.Id,c.Widgets[0].Id,0)).Confirmed,"Existing tree writer moves multi over several levels");
        Invoke(root,"ShowNewTypes");var menu=Field<ContextMenuStrip>(root,"newTypes");check(menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherMultiType","de")).Enabled,"Actual New menu enables Multistarter");menu.Close();
    }
    static async Task WaitFor(App.LauncherAggregateContext c,Guid id){while(c.MultiRunner.IsRunning(id))await Task.Delay(1);}
    static void Visual(Action<bool,string> check)
    {
        Directory.CreateDirectory(Output);using var f=Seed();var c=f.Context;var clock=new Clock();var prototype=Multi(f);string document=Path.Combine(f.Root,"synthetic.txt"),shortcut=Path.Combine(f.Root,"synthetic.lnk");File.WriteAllText(document,"synthetic");File.WriteAllText(shortcut,"synthetic shortcut");prototype.Jobs[1].Name="Dokument";prototype.Jobs[1].LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.File,Target=document};prototype.Jobs[2].Name="Dateisystemordner";prototype.Jobs[2].LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Folder,Target=f.Root};prototype.Jobs.Add(new(){Id=Guid.NewGuid(),Name="Website",DelayAfterMs=10,LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/synthetic"}});prototype.Jobs.Add(new(){Id=Guid.NewGuid(),Name="Verknüpfung",LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.ShellShortcut,Target=shortcut}});var multi=Add(f,prototype);c.ConfigureMultiForChecks((t,_)=>t.Target.EndsWith("synthetic.txt")?Task.FromException(new IOException("synthetic")):Task.CompletedTask,(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),clock.Delay);using var root=Window(f);
        root.Apply(c.ProjectWidget(c.Widgets[0].Id),"de");Frame(root,"01-multi-root.png");var folder=FirstFolder(c.Widgets[0].Root.Items);check(Wait(c.MoveTreeAsync(c.Widgets[0].Id,c.State.Version,c.Widgets[0].Id,multi.Id,folder.Id,0)).Confirmed,"Preview multi moved through real tree writer");Click(root,folder.Id);Frame(root.MiniForChecks!,"02-multi-mini.png");Invoke(root,"CloseMini");
        foreach(bool dark in new[]{false,true})using(var editor=new App.LauncherMultiForm(multi,c.CreateDraft(),"de",App.SystemWidgetStyle.Glow,dark)){editor.Show(root);Application.DoEvents();Capture(editor,dark?"04-editor-dark.png":"03-editor-light.png");editor.Close();}
        var syntheticJob=App.LauncherMultiRunner.Copy(multi).Jobs[0];syntheticJob.LaunchTarget.Target=@"C:\SynthetischeVorschau\Werkzeug.exe";syntheticJob.LaunchTarget.WorkingDirectory=@"C:\SynthetischeVorschau";
        using(var job=new App.LauncherJobForm(syntheticJob,c,"de",App.SystemWidgetStyle.Glow,true)){job.Show(root);Application.DoEvents();var work=Field<TextBox>(job,"working");check(job.ClientRectangle.Contains(job.RectangleToClient(work.RectangleToScreen(work.ClientRectangle)))&&work.Visible,"Actual job editor keeps working-directory control within client area");Capture(job,"08-job-options.png");job.Close();}
        using(var preview=App.LauncherMultiIcons.Bitmap(multi,128))preview.Save(Path.Combine(Output,"05-automatic-symbol.png"));
        var run=c.StartMulti(multi.Id);Until(()=>clock.Pending.Count>0);Click(root,folder.Id);Frame(root.MiniForChecks!,"06-running-progress.png");Invoke(root,"CloseMini");for(int i=0;i<multi.Jobs.Count-1;i++)clock.Next();var result=Wait(run.Completion);using(var summary=App.LauncherMultiUi.SummaryForm(result,"de",App.SystemWidgetStyle.Glow,true)){summary.Show(root);Application.DoEvents();Capture(summary,"07-error-summary.png");summary.Close();}
        File.WriteAllText(Path.Combine(Output,"preview.json"),JsonSerializer.Serialize(new{SyntheticOnly=true,SchemaVersion=2,NoProductionFactory=true,NoRealProgramsStarted=true,ControlledClock=true,ActualWinFormsRendering=true},new JsonSerializerOptions{WriteIndented=true}));
    }
    static void Frame(App.LauncherWidgetForm form,string name){Invoke(form,"RequestIcons");Until(()=>Field<HashSet<string>>(form,"pending").Count==0);using var image=form.RenderBitmap();image.Save(Path.Combine(Output,name));}
    static void Capture(Form form,string name){using var image=new Bitmap(form.Width,form.Height);form.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(Path.Combine(Output,name));}
}
