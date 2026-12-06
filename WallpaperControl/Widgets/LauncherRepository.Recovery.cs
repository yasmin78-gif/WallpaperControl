namespace WallpaperControl;
internal sealed partial class LauncherRepository
{
    // Used only by the primary, exclusive recovery owner, never a normal aggregate.
    // The target is already frozen in a protected action intent; no structural patch is replayed.
    internal LauncherCommitResult RecoverExact(LauncherStoredValue? expected,LauncherStoredValue target,Action verify,Action<LauncherStoredValue> complete)
    {
        lock(sync)
        {
            if(disposed||busy||blocked)return new(LauncherCommitStatus.Blocked);busy=true;
            try
            {
                using var gate=store.Acquire();verify();var current=store.Read();
                if(!Same(current,expected)&&!Same(current,target))return new(LauncherCommitStatus.Conflict);
                var parsed=LauncherRepositoryState.Decode(target);if(parsed.Status!=LauncherLoadStatus.Valid)return new(LauncherCommitStatus.Invalid);
                using var resources=protection.Hold(parsed.GetDocument());checkpoint?.Invoke("RecoveryActionBeforeWrite");
                if(!Same(current,target)){verify();if(!Same(store.Read(),expected))return new(LauncherCommitStatus.Conflict);try{store.Write(target.Raw);checkpoint?.Invoke("RecoveryActionAfterWrite");}catch(Exception){}}
                var observed=store.Read();if(!Same(observed,target)){blocked=true;uncertainLease??=protection.Hold(null,true);return new(LauncherCommitStatus.Indeterminate);}
                checkpoint?.Invoke("RecoveryActionReadback");complete(observed!);Publish(parsed);return new(LauncherCommitStatus.Committed,parsed);
            }
            catch(Exception){blocked=true;uncertainLease??=protection.Hold(null,true);return new(LauncherCommitStatus.Indeterminate);}
            finally{busy=false;}
        }
    }
}
