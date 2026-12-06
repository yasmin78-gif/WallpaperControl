extern alias WallpaperApp;
using App=WallpaperApp::WallpaperControl;
using System.Drawing;
using System.Windows.Forms;
using static LauncherPhase03DTests;

internal static partial class LauncherPhase04UiTests
{
    static void ExternalDrops(Action<bool,string> check)
    {
        foreach(string language in new[]{"de","en"})foreach(bool dark in new[]{false,true})
        using(var f=Seed(language))using(var root=Window(f,dark))
        {
            string exe=Path.Combine(f.Root,"Programm.exe"),link=Path.Combine(f.Root,"Verknüpfung.lnk"),file=Path.Combine(f.Root,"Dokument.txt"),folder=Path.Combine(f.Root,"Ablage");
            File.WriteAllText(exe,"Synthetic program, never executed");byte[] linkBytes=[1,3,7,9];File.WriteAllBytes(link,linkBytes);File.WriteAllText(file,"Synthetic document");Directory.CreateDirectory(folder);
            string before=Raw(f),other=System.Text.Json.JsonSerializer.Serialize(f.Context.Widgets[1]);
            using var editor=new App.LauncherMultiForm(null,f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,dark);editor.Show(root);Application.DoEvents();
            var list=Field<ListBox>(editor,"list");var value=Field<App.MultiLauncherItem>(editor,"value");var data=new DataObject();data.SetData(DataFormats.FileDrop,new[]{exe,link,file,folder});
            DragEventArgs Drop(IDataObject payload,int y,DragDropEffects allowed=DragDropEffects.Copy|DragDropEffects.Move)
            {var p=list.PointToScreen(new(6,y));var e=new DragEventArgs(payload,0,p.X,p.Y,allowed,DragDropEffects.None);Invoke(list,"OnDragEnter",e);Invoke(list,"OnDragOver",e);Invoke(list,"OnDragDrop",e);return e;}
            var drop=Drop(data,5);
            check(drop.Effect==DragDropEffects.Copy&&value.Jobs.Count==4,"Real editor file-drop event imports multiple jobs as copy, never moves source files");
            check(value.Jobs.Select(j=>j.LaunchTarget.Kind).SequenceEqual(new[]{App.LauncherLaunchTargetKind.Program,App.LauncherLaunchTargetKind.ShellShortcut,App.LauncherLaunchTargetKind.File,App.LauncherLaunchTargetKind.Folder}),"Dropped executable, shortcut, document and filesystem folder retain distinct target kinds");
            check(value.Jobs.Select(j=>j.Id).Distinct().Count()==4&&value.Jobs.All(j=>j.Id!=value.Id&&j.SkipIfRunning&&j.DelayAfterMs==0&&string.IsNullOrEmpty(j.LaunchTarget.Arguments)),"Dropped jobs receive fresh IDs, skip-running enabled by default and no delay or arguments");
            check(value.Jobs[0].Name=="Programm"&&value.Jobs[1].Name=="Verknüpfung"&&File.ReadAllBytes(link).SequenceEqual(linkBytes)&&File.Exists(exe)&&File.Exists(file)&&Directory.Exists(folder),"Dropped job names derive from source and original files/shortcut bytes remain untouched");
            check(Raw(f)==before&&f.Starts==0,"Dropping changes only editor draft: no persistence or program launch");
            var website=new DataObject();website.SetData(DataFormats.UnicodeText,"https://example.invalid/synthetic");Drop(website,list.GetItemRectangle(0).Bottom-1);
            check(value.Jobs.Count==5&&value.Jobs[1].LaunchTarget.Kind==App.LauncherLaunchTargetKind.Website,"Website text drops insert at the indicated job position");
            int count=value.Jobs.Count;check(Drop(data,5,DragDropEffects.Move).Effect==DragDropEffects.None&&value.Jobs.Count==count,"Move-only external drops are rejected rather than removing source programs");
            var foreign=new DataObject();foreign.SetData("WallpaperControl.Multi.JobOrder",false,"foreign");foreign.SetData(DataFormats.FileDrop,new[]{exe});check(Drop(foreign,5).Effect==DragDropEffects.None&&value.Jobs.Count==count,"Foreign reorder payload cannot disguise itself as an external file import");
            var text=new DataObject();text.SetData(DataFormats.UnicodeText,"cmd.exe /c unsafe-command");check(Drop(text,5).Effect==DragDropEffects.None&&value.Jobs.Count==count,"Arbitrary command text is not accepted as a dragged target");
            bool failed=false;try{editor.AddDroppedJobs(new[]{exe,Path.Combine(f.Root,"missing.exe")},0);}catch(IOException){failed=true;}
            check(failed&&value.Jobs.Count==count&&Raw(f)==before,"Invalid batch leaves all draft jobs and confirmed document unchanged");
            var repeat=new DataObject();repeat.SetData(DataFormats.FileDrop,new[]{exe});Drop(repeat,list.ClientSize.Height-3);
            check(value.Jobs.Count==6&&value.Jobs[^1].LaunchTarget.Target==exe&&value.Jobs[^1].Id!=value.Jobs[0].Id,"Repeated intentional drops append an independent job with a new ID");
            if(language=="de"&&dark)
            {string output=Path.GetFullPath("docs/validation/quicklauncher-04-drop");Directory.CreateDirectory(output);using var image=new Bitmap(editor.Width,editor.Height);editor.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(Path.Combine(output,"01-imported-jobs-dark.png"));}
            ((Button)editor.AcceptButton!).PerformClick();check(editor.Result?.Jobs.Count==6&&Raw(f)==before,"Editor Save yields complete dropped draft without writing before the central operation");
            check(Wait(f.Context.SaveMultiAsync(f.Context.Widgets[0].Id,f.Context.Widgets[0].Id,f.Context.State.Version,null,editor.Result!)).Confirmed,"Dropped batch persists through existing central multistarter operation");
            var stored=f.Context.Widgets[0].Root.Items.OfType<App.MultiLauncherItem>().Single();var shortcut=stored.Jobs.Single(j=>j.LaunchTarget.Kind==App.LauncherLaunchTargetKind.ShellShortcut).LaunchTarget;
            check(shortcut.ManagedShortcut&&shortcut.Target!=link&&File.ReadAllBytes(shortcut.Target).SequenceEqual(linkBytes)&&File.ReadAllBytes(link).SequenceEqual(linkBytes),"Existing writer imports shortcut bytes without altering its embedded settings or source");
            check(System.Text.Json.JsonSerializer.Serialize(f.Context.Widgets[1])==other&&f.Starts==0,"Saving dropped jobs preserves unrelated widget and launches no program");
            string confirmed=Raw(f);using(var cancel=new App.LauncherMultiForm(stored,f.Context.CreateDraft(),language,App.SystemWidgetStyle.Glow,dark)){cancel.Show(root);cancel.AddDroppedJobs(new[]{exe},0);((Button)cancel.CancelButton!).PerformClick();check(cancel.Result==null,"Cancel discards additional dropped jobs");}
            check(Raw(f)==confirmed,"Cancel leaves the complete persisted multistarter unchanged");
        }
    }
}
