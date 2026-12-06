extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static partial class LauncherPhase04UiTests
{
    internal static void Run(Action<bool,string> check){StartMenuDrops(check);ExternalDrops(check);Jobs(check);MenuAndDrag(check);NativeHierarchy(check);Failures(check);FeedbackScope(check);}
    static void During(Action action,Action body)
    {Exception? error=null;using var timer=new System.Windows.Forms.Timer{Interval=30};timer.Tick+=(_,_)=>{timer.Stop();try{action();}catch(Exception ex){error=ex;foreach(var f in Application.OpenForms.Cast<Form>().Where(f=>f.Modal).Reverse().ToArray())f.Close();}};timer.Start();body();if(error!=null)throw error;}
    static void Jobs(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en"})foreach(bool dark in new[]{false,true})using(var f=Seed(language))using(var root=Window(f,dark))
        {
            using(var fresh=new App.LauncherJobForm(null,f.Context,language,App.SystemWidgetStyle.Glow,dark))
                check(Field<CheckBox>(fresh,"skip").Checked,"New manually created job defaults to skip-running enabled");
            foreach(bool preference in new[]{false,true})foreach(var kind in new[]{App.LauncherLaunchTargetKind.Program,App.LauncherLaunchTargetKind.ShellShortcut})
            {
                var existing=LauncherPhase04Tests.Multi(f).Jobs[0];existing.SkipIfRunning=preference;if(kind==App.LauncherLaunchTargetKind.ShellShortcut){string shortcut=Path.Combine(f.Root,"skip-preference.lnk");File.WriteAllText(shortcut,"Synthetic shortcut");existing.LaunchTarget=new(){Kind=kind,Target=shortcut};}
                using var edit=new App.LauncherJobForm(existing,f.Context,language,App.SystemWidgetStyle.Glow,dark);
                check(Field<CheckBox>(edit,"skip").Checked==preference&&Field<CheckBox>(edit,"skip").Enabled,"Existing confirmed skip choice stays editable and unchanged for program/shortcut");
            }
            var sample=LauncherPhase04Tests.Multi(f).Jobs[0];string file=Path.Combine(f.Root,"synthetic.txt"),link=Path.Combine(f.Root,"synthetic.lnk");File.WriteAllText(file,"synthetic");File.WriteAllText(link,"synthetic");
            foreach(var kind in Enum.GetValues<App.LauncherLaunchTargetKind>())
            {
                var target=kind switch{App.LauncherLaunchTargetKind.Program=>sample.LaunchTarget,App.LauncherLaunchTargetKind.File=>new(){Kind=kind,Target=file},App.LauncherLaunchTargetKind.Folder=>new(){Kind=kind,Target=f.Root},App.LauncherLaunchTargetKind.ShellShortcut=>new(){Kind=kind,Target=link},_=>new App.LauncherLaunchTarget{Kind=kind,Target="https://example.invalid/synthetic"}};
                var job=new App.LauncherLaunchJob{Id=Guid.NewGuid(),Name="Synthetischer Auftrag",LaunchTarget=target,DelayAfterMs=17,SkipIfRunning=true};string original=System.Text.Json.JsonSerializer.Serialize(job);
                using var editor=new App.LauncherJobForm(job,f.Context,language,App.SystemWidgetStyle.Glow,dark);editor.Show(root);Application.DoEvents();
                check(Field<TextBox>(editor,"working").Enabled==(kind==App.LauncherLaunchTargetKind.Program)&&Field<CheckBox>(editor,"skip").Enabled==(kind is App.LauncherLaunchTargetKind.Program or App.LauncherLaunchTargetKind.ShellShortcut),"Working directory is program-only; skip preference is editable for programs and shell shortcuts");
                Field<NumericUpDown>(editor,"delay").Value=29;((Button)editor.AcceptButton!).PerformClick();check(editor.Result?.Id==job.Id&&editor.Result.DelayAfterMs==29&&editor.Result.LaunchTarget.Kind==kind,"Job editor preserves ID and target kind with editable delay");
                check(editor.Result!.LaunchTarget.Arguments==(kind==App.LauncherLaunchTargetKind.Program?sample.LaunchTarget.Arguments:"")&&editor.Result.LaunchTarget.WorkingDirectory==(kind==App.LauncherLaunchTargetKind.Program?f.Root:null),"Program options retained while shell and non-program targets keep embedded/default options");check(System.Text.Json.JsonSerializer.Serialize(job)==original,"Editing job draft never mutates its original target object");
            }
            using var multi=new App.LauncherMultiForm(LauncherPhase04Tests.Multi(f),f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,dark);multi.Show(root);Application.DoEvents();var draft=Field<App.MultiLauncherItem>(multi,"value");var list=Field<ListBox>(multi,"list");var before=draft.Jobs.Select(j=>j.Id).ToArray();var data=new DataObject();data.SetData("WallpaperControl.Multi.JobOrder",false,Field<string>(multi,"dragSession")+":"+before[0].ToString("N"));var point=list.PointToScreen(new(5,list.GetItemRectangle(2).Bottom-1));
            var drag=new DragEventArgs(data,0,point.X,point.Y,DragDropEffects.Move,DragDropEffects.None);Invoke(list,"OnDragEnter",drag);Invoke(list,"OnDragOver",drag);Invoke(list,"OnDragDrop",drag);
            check(draft.Jobs.Select(j=>j.Id).SequenceEqual(new[]{before[1],before[2],before[0]})&&drag.Effect==DragDropEffects.Move,"Actual editor OLE event path reorders jobs with stable IDs");
            var foreign=new DataObject();foreign.SetData("WallpaperControl.Multi.JobOrder",false,Guid.NewGuid().ToString("N")+":"+before[0].ToString("N"));drag=new(foreign,0,point.X,point.Y,DragDropEffects.Move,DragDropEffects.Move);Invoke(list,"OnDragEnter",drag);check(drag.Effect==DragDropEffects.None,"Foreign/editor-external payload never imports launcher folders or recursive multis as jobs");
            string path=Path.Combine(f.Root,"Icons","synthetic.png");var import=multi.SelectIconAsync(path);check(!((Button)multi.AcceptButton!).Enabled,"Save disabled during pending custom-icon import");Pump(import);check(((Button)multi.AcceptButton!).Enabled&&File.Exists(draft.CustomIcon)&&Wait(f.Context.InspectResourcesAsync()).RetainedPaths.Contains(draft.CustomIcon!),"Imported multi custom icon is protected by draft and save re-enables");
        }
    }
    static void MenuAndDrag(Action<bool,string> check)
    {
        using var f=LauncherPhase03ETests.Nested();var c=f.Context;using var root=Window(f);root.MultiEditorForChecks=_=>LauncherPhase04Tests.Multi(f,2);Invoke(root,"ShowNewTypes");var types=Field<ContextMenuStrip>(root,"newTypes");types.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherMultiType","de")).PerformClick();Pump(c.DrainAsync());Until(()=>!Field<bool>(root,"entryActionPending"));var multi=c.Widgets[0].Root.Items.OfType<App.MultiLauncherItem>().Single();check(multi.Jobs.Count==2,"Actual New-Multistarter menu commits through central writer");types.Close();
        var chain=LauncherPhase03ETests.Cascade(f,root,3);var last=Cells(chain[3]).Last();Drag(root,multi.Id,chain[3],new(last.Bounds.Left+10,last.Bounds.Top+10));Pump(c.DrainAsync());Application.DoEvents();check(App.LauncherOperations.Container(c.Widgets[0],chain[3].CurrentContainerId!.Value)!.Items.Any(i=>i.Id==multi.Id),"Actual root-to-deep-mini drag moves multi within family");
        var cell=Cells(chain[3]).First(i=>i.Entry?.Id==multi.Id);Invoke(chain[3],"PopulateMenu",cell.Entry);var menu=Field<ContextMenuStrip>(chain[3],"menu");menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherDuplicate","de")).PerformClick();Pump(c.DrainAsync());Application.DoEvents();var items=App.LauncherOperations.Container(c.Widgets[0],chain[3].CurrentContainerId!.Value)!.Items;var copy=items.OfType<App.MultiLauncherItem>().Single(m=>m.Id!=multi.Id);check(copy.Jobs.All(j=>!multi.Jobs.Any(o=>o.Id==j.Id))&&c.Widgets.Count==2,"Multi context duplicate copies item/jobs rather than widget");
        chain[3].MultiEditorForChecks=original=>{var edit=App.LauncherMultiRunner.Copy(original!);edit.Name="Bearbeitet";return edit;};Invoke(chain[3],"PopulateMenu",cell.Entry);menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherEdit","de")).PerformClick();Pump(c.DrainAsync());Until(()=>!Field<bool>(chain[3],"entryActionPending"));check(App.LauncherOperations.Locate(c.Widgets[0],multi.Id)!.Value.Item.Name=="Bearbeitet","Actual multi context Edit preserves identity and saves definition");
        var updated=Cells(chain[3]).First(i=>i.Entry?.Id==multi.Id).Entry;chain[3].MultiRemovalForChecks=_=>true;Invoke(chain[3],"PopulateMenu",updated);menu.Items.OfType<ToolStripMenuItem>().Single(i=>i.Text==App.Localization.Get("LauncherDelete","de")).PerformClick();Pump(c.DrainAsync());Until(()=>!Field<bool>(chain[3],"entryActionPending"));check(App.LauncherOperations.Locate(c.Widgets[0],multi.Id)==null&&File.Exists(copy.Jobs[0].LaunchTarget.CustomIcon),"Multi context Delete removes only selected launcher node and protects resources");
        var folder=new App.FolderLauncherItem{Id=Guid.NewGuid(),Name="Zwei Multistarter",Content=new(){Items=[App.LauncherDocumentJson.Duplicate(new(){Id=Guid.NewGuid(),Name="copy",Root=new(){Items=[copy]}}).Root.Items[0],LauncherPhase04Tests.Multi(f,1)]}};f.External(d=>d.Widgets[0].Root.Items.Add(folder));var before=folder.Content.Items[0];var remaining=folder.Content.Items[1];check(Wait(c.MoveTreeAsync(c.Widgets[0].Id,c.State.Version,folder.Id,before.Id,c.Widgets[0].Id,0)).Confirmed&&App.LauncherOperations.Locate(c.Widgets[0],folder.Id)==null&&App.LauncherOperations.Locate(c.Widgets[0],remaining.Id) is not null,"Targeted folder dissolution promotes complete remaining multi subtree");
    }
    static void NativeHierarchy(Action<bool,string> check)
    {
        foreach(float scale in new[]{1f,1.25f,1.5f,2f})using(var f=LauncherPhase03ETests.Nested())using(var root=Window(f))
        {
            var chain=LauncherPhase03ETests.Cascade(f,root,3);using var multi=new App.LauncherMultiForm(LauncherPhase04Tests.Multi(f),f.Context.CreateDraft(),"en",App.SystemWidgetStyle.Glow,true);multi.Scale(new SizeF(scale,scale));
            During(()=>
            {
                check(multi.Owner==chain[3]&&Above(multi,chain)&&Screen.FromControl(multi).WorkingArea.Contains(multi.Bounds),"Multi editor is truly owned and above full cascade at synthetic DPI scale "+scale);
                using var job=new App.LauncherJobForm(LauncherPhase04Tests.Multi(f).Jobs[0],f.Context,"en",App.SystemWidgetStyle.Glow,true);
                During(()=>
                {
                    check(job.Owner==multi&&Above(job,chain.Cast<Form>().Append(multi))&&App.LauncherDialogs.IsActive(root),"Nested job editor inherits modal family hierarchy");
                    During(()=>{var target=Application.OpenForms.OfType<App.LauncherEntryForm>().Single();check(target.Owner==job&&Above(target,chain.Cast<Form>().Append(multi).Append(job)),"Reused launch-target editor remains above multi/job editors and minis");Field<TextBox>(target,"target").Text='"'+LauncherPhase04Tests.Multi(f).Jobs[0].LaunchTarget.Target+'"';check(Descendants(target).OfType<Label>().Single(l=>l.Text==App.Localization.Get("LauncherArguments","en")).Visible,"Quoted direct executable still offers arguments in reused job target editor");target.DialogResult=DialogResult.Cancel;},()=>Invoke(job,"EditTarget"));
                    job.DialogResult=DialogResult.Cancel;
                },()=>App.LauncherDialogs.Show(job,multi));
                multi.DialogResult=DialogResult.Cancel;
            },()=>App.LauncherDialogs.Show(multi,chain[3]));
            check(root.FamilySurfaces.Count()==4&&chain.Skip(1).All(w=>w.TopMost)&&!App.LauncherDialogs.IsActive(root),"Cancel nested multi hierarchy restores original topmost and open family");
        }
    }
    static void Failures(Action<bool,string> check)
    {
        using var f=Seed();var c=f.Context;var original=LauncherPhase04Tests.Add(f,LauncherPhase04Tests.Multi(f));string stable=Raw(f);var stale=c.State.Version;var changed=App.LauncherMultiRunner.Copy(original);changed.Jobs.Reverse();f.Storage.Fail=true;var result=Wait(c.SaveMultiAsync(c.Widgets[0].Id,c.Widgets[0].Id,c.State.Version,original,changed));f.Storage.Fail=false;check(!result.Confirmed&&Raw(f)==stable,"Failed definition edit leaves complete original snapshot intact");f.External(d=>d.Widgets[1].Name="New revision");stable=Raw(f);check(!Wait(c.SaveMultiAsync(c.Widgets[0].Id,c.Widgets[0].Id,stale,original,changed)).Confirmed&&Raw(f)==stable,"Stale multi editor remains strictly rejected");
        var bad=App.LauncherMultiRunner.Copy(original);bad.Jobs[1].Id=bad.Jobs[0].Id;bool rejected=false;try{Wait(c.SaveMultiAsync(c.Widgets[0].Id,c.Widgets[0].Id,c.State.Version,original,bad));}catch(App.LauncherDocumentException){rejected=true;}check(rejected&&Raw(f)==stable,"Duplicate job identities never reach persistence");
        var multi=App.LauncherMultiRunner.Copy(original);multi.Id=Guid.NewGuid();foreach(var job in multi.Jobs)job.Id=Guid.NewGuid();multi.Jobs[0].LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.Website,Target="https://example.invalid/synthetic"};multi.Jobs[1].LaunchTarget=new(){Kind=App.LauncherLaunchTargetKind.File,Target=Path.Combine(f.Root,"file.txt")};File.WriteAllText(multi.Jobs[1].LaunchTarget.Target,"synthetic");multi.Jobs.ForEach(j=>j.DelayAfterMs=0);multi=LauncherPhase04Tests.Add(f,multi);var dispatched=new System.Collections.Concurrent.ConcurrentQueue<string>();int probes=0;
        c.ConfigureMultiForChecks((t,_)=>{dispatched.Enqueue(t.Target);return Task.CompletedTask;},(t,_)=>{Interlocked.Increment(ref probes);throw new UnauthorizedAccessException();},(_,_)=>Task.CompletedTask);var run=Wait(c.StartMulti(multi.Id).Completion);check(run.Results.All(r=>r.Outcome==App.LauncherJobOutcome.Started)&&probes==1&&dispatched.Count==3,"Probe failure becomes Unknown and non-program targets never ask unreliable running probe");
    }
    static void FeedbackScope(Action<bool,string> check)
    {
        using var f=Seed();var c=f.Context;var multi=LauncherPhase04Tests.Add(f,LauncherPhase04Tests.Multi(f,1));c.ConfigureMultiForChecks((_,_)=>Task.FromException(new IOException("synthetic")),(_,_)=>Task.FromResult(App.LauncherRunningState.Unknown),(_,_)=>Task.CompletedTask);
        using var root=Window(f);using var other=new App.LauncherWidgetForm(c.ProjectWidget(c.Widgets[1].Id),"de",_=>{},_=>throw new Exception(),()=>{});other.Location=new(1800,700);other.Show();Wait(c.StartMulti(multi.Id).Completion);Until(()=>Field<App.LauncherMultiProgress?>(root,"lastAnnouncedMulti")!=null);
        check(Field<App.LauncherMultiProgress?>(other,"lastAnnouncedMulti")==null,"Failure summary is announced once only on the owning widget family");
    }
    static bool Above(Form dialog,IEnumerable<Form> family)
    {var rank=new Dictionary<IntPtr,int>();int i=0;for(var h=GetTopWindow(IntPtr.Zero);h!=IntPtr.Zero;h=GetWindow(h,2)){if(!rank.TryAdd(h,i++))break;}return rank.TryGetValue(dialog.Handle,out var d)&&family.All(f=>rank.TryGetValue(f.Handle,out var r)&&d<r);}
    [DllImport("user32.dll")] private static extern IntPtr GetTopWindow(IntPtr h);
    [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr h,uint command);
}
