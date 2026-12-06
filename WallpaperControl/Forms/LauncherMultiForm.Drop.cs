namespace WallpaperControl;
internal sealed partial class LauncherMultiForm
{
    private readonly List<string> dropStaging=[];
    private static string[] ReadDropTargets(IDataObject? data)
    {
        // A foreign reorder session must never be treated as an external import.
        if(data?.GetDataPresent("WallpaperControl.Multi.JobOrder",false)==true)return [];
        return LauncherWidgetForm.DropTargets(data,int.MaxValue);
    }
    private DragDropEffects DropEffect(IDataObject? data,DragDropEffects allowed,bool ownOrder)
    {
        if(released||draft.Context.IsStopping)return DragDropEffects.None;
        if(ownOrder)return allowed&DragDropEffects.Move;
        try{return LauncherWidgetForm.DropEffect(allowed,data?.GetDataPresent("WallpaperControl.Multi.JobOrder",false)!=true&&(ReadDropTargets(data).Length>0||LauncherShellDrop.Offered(data)));}
        catch(Exception ex) when(ex is ArgumentException or System.Runtime.InteropServices.ExternalException or NotSupportedException){return DragDropEffects.None;}
    }
    internal string[] ResolveDropTargets(IDataObject? data)
    {
        if(data==null||data.GetDataPresent("WallpaperControl.Multi.JobOrder",false))return [];
        var paths=ReadDropTargets(data);
        if(paths.Length>0&&paths.All(p=>LauncherTargets.IsWebsite(p)||File.Exists(p)||Directory.Exists(p)))return paths;
        if(!LauncherShellDrop.Offered(data))return paths;
        // Consume OLE data during Drop, never retain it for the later save operation.
        string directory=Path.Combine(draft.Context.Root,"WallpaperControl.MultiDrop-"+Guid.NewGuid().ToString("N"));
        dropStaging.Add(directory);
        return LauncherShellDrop.Materialize(data,directory).ToArray();
    }
    private void ReleaseDropStaging()
    {
        string root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(draft.Context.Root))+Path.DirectorySeparatorChar;
        foreach(var directory in dropStaging)
        {
            // Only our own transient drop directories, never managed/user resources.
            string path=Path.GetFullPath(directory);
            if(!path.StartsWith(root,StringComparison.OrdinalIgnoreCase)||!Path.GetFileName(path).StartsWith("WallpaperControl.MultiDrop-",StringComparison.Ordinal))continue;
            try{if(Directory.Exists(path))Directory.Delete(path,true);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        dropStaging.Clear();
    }
    private int DropInsertion(int x,int y)
    {
        var point=list.PointToClient(new(x,y));int index=list.IndexFromPoint(point);
        return index<0?value.Jobs.Count:index+(point.Y>list.GetItemRectangle(index).Top+list.ItemHeight/2?1:0);
    }
    internal void AddDroppedJobs(IReadOnlyList<string> paths,int insertion)
    {
        if(released||draft.Context.IsStopping)throw new ObjectDisposedException(nameof(LauncherMultiForm));
        if(insertion<0||insertion>value.Jobs.Count)throw new ArgumentOutOfRangeException(nameof(insertion));
        // Validate the entire batch before changing the draft. Nothing is launched or persisted here.
        var jobs=new List<LauncherLaunchJob>();
        foreach(var path in paths)
        {
            var entry=LauncherTargets.Create("",path,"");
            if(!LauncherTargets.IsWebsite(entry.Target))draft.Context.RequireSyntheticFile(entry.Target);
            jobs.Add(new(){Id=entry.Id,Name=entry.Name,SkipIfRunning=true,LaunchTarget=LauncherMultiTargets.FromEntry(entry)});
        }
        foreach(var job in jobs)if(job.LaunchTarget.Kind==LauncherLaunchTargetKind.ShellShortcut)draft.Track(job.LaunchTarget.Target);
        value.Jobs.InsertRange(insertion,jobs);
        if(jobs.Count>0)RefreshJobs(insertion);
    }
}
