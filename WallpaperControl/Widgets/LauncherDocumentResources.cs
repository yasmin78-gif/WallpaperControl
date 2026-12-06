namespace WallpaperControl;
internal enum LauncherResourceKind { ManagedShortcut, CustomIcon, Favicon }
internal sealed record LauncherResourceReference(Guid OwnerId, LauncherResourceKind Kind, string Path);
internal static class LauncherDocumentResources
{
    // References only; never reads, writes or deletes a file, or proves ownership.
    internal static IReadOnlyList<LauncherResourceReference> Collect(LauncherDocument document)
    {
        LauncherDocumentValidation.RequireValid(document);
        var result = new List<LauncherResourceReference>();
        void Add(Guid owner, LauncherResourceKind kind, string? path)
        { if (!string.IsNullOrWhiteSpace(path)) result.Add(new(owner, kind, path)); }
        void Target(Guid owner, LauncherLaunchTarget target)
        {
            if (target.ManagedShortcut) Add(owner, LauncherResourceKind.ManagedShortcut, target.Target);
            Add(owner, LauncherResourceKind.CustomIcon, target.CustomIcon);
            Add(owner, LauncherResourceKind.Favicon, target.Favicon);
        }
        var containers = new Stack<LauncherContainer>();
        foreach (var widget in document.Widgets) {containers.Push(widget.Root);Add(widget.Id,LauncherResourceKind.CustomIcon,widget.Conversion?.FolderIcon);}
        while (containers.TryPop(out var container))
            foreach (var item in container.Items)
            {
                Add(item.Id, LauncherResourceKind.CustomIcon, item.CustomIcon);
                switch (item)
                {
                    case SingleLauncherItem single: Target(single.Id, single.LaunchTarget); break;
                    case FolderLauncherItem folder: Add(folder.Id,LauncherResourceKind.CustomIcon,folder.Conversion?.FolderIcon);containers.Push(folder.Content); break;
                    case MultiLauncherItem multi:
                        foreach (var job in multi.Jobs) Target(job.Id, job.LaunchTarget);
                        break;
                }
            }
        return result;
    }
}
