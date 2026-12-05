using System;
using System.Security.Principal;
using System.Threading;

namespace WallpaperControl
{
    internal sealed class SingleInstanceGuard : IDisposable
    {
        internal static string UserKey
        {
            get
            {
                using var identity = WindowsIdentity.GetCurrent();
                return identity.User!.Value;
            }
        }
        private readonly Mutex mutex;
        private readonly bool productionIdentity;
        private readonly int ownerThread = Environment.CurrentManagedThreadId;
        private bool disposed;
        internal bool IsPrimary { get; }
        internal bool HoldsProductionInstance => productionIdentity && IsPrimary && !disposed;
        internal void RequireProductionOwnership()
        {
            if(!HoldsProductionInstance || Environment.CurrentManagedThreadId!=ownerThread)
                throw new InvalidOperationException("The primary application instance must own production activation.");
        }

        /// <summary>
        /// Attempts to acquire the named mutex that identifies the primary application instance.
        /// </summary>
        /// <param name="mutexName">An optional mutex name, allowing tests to isolate instance ownership.</param>
        internal SingleInstanceGuard(string? mutexName = null)
        {
            productionIdentity = mutexName == null;
            mutex = new Mutex(false, mutexName ?? @"Global\WallpaperControl.Instance." + UserKey);
            try { IsPrimary = mutex.WaitOne(0); }
            catch (AbandonedMutexException) { IsPrimary = true; }
        }

        /// <summary>
        /// Releases the instance mutex when this process owns it and disposes the handle.
        /// </summary>
        public void Dispose()
        {
            if(disposed)return;
            disposed=true;
            if (IsPrimary) mutex.ReleaseMutex();
            mutex.Dispose();
        }
    }
}
