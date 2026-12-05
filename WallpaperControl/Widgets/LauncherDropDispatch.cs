namespace WallpaperControl;

/// <summary>Return to the OLE source before opening modal launcher dialogs.</summary>
internal static class LauncherDropDispatch
{
    internal static bool TryPost(Control owner, Action work, Action cleanup)
    {
        bool cleaned = false;
        EventHandler? onDisposed = null;
        void Complete()
        {
            if (cleaned) return;
            cleaned = true;
            owner.Disposed -= onDisposed;
            cleanup();
        }
        onDisposed = (_, _) => Complete();
        if (owner.IsDisposed || !owner.IsHandleCreated) { Complete(); return false; }
        owner.Disposed += onDisposed;
        try {
            owner.BeginInvoke((Action)(() => {
                try { if (!owner.IsDisposed && !cleaned) work(); }
                finally { Complete(); }
            }));
            return true;
        }
        catch (InvalidOperationException) { Complete(); return false; }
    }
    internal static bool TryPostAsync(Control owner, Func<Task> work, Action cleanup, out Task completion)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); completion = done.Task;
        bool started=false,cleaned=false; EventHandler? disposed=null;
        void Finish() { if(cleaned)return; cleaned=true; owner.Disposed-=disposed; try { cleanup(); done.TrySetResult(); } catch(Exception ex) { done.TrySetException(ex); } }
        disposed=(_,_)=> { if(!started)Finish(); };
        if(owner.IsDisposed||!owner.IsHandleCreated) { Finish(); return false; }
        owner.Disposed+=disposed;
        try
        {
            owner.BeginInvoke((Action)(async ()=>
            {
                if(cleaned)return; started=true;
                try { if(!owner.IsDisposed)await work(); }
                catch(Exception ex) { AppLogger.Info($"Launcher async drop failed: type={ex.GetType().Name}"); }
                finally { Finish(); }
            })); return true;
        }
        catch(InvalidOperationException) { Finish(); return false; }
    }
}
