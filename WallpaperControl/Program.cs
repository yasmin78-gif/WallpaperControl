using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace WallpaperControl
{
    internal static class Program
    {
        /// <summary>
        /// Starts the primary application instance or forwards the requested command to the existing instance.
        /// </summary>
        [STAThread]
        static void Main()
        {
            StartupTiming.Begin();
            if (VideoWallpaperTest.VideoTestEntry.TryRun(Environment.GetCommandLineArgs())) return;
            string? remoteCommand = GetRemoteCommand();

            using SingleInstanceGuard instance = new();
            if (!instance.IsPrimary)
            {
                if(Environment.GetCommandLineArgs().Any(a=>a.StartsWith("--launcher-v2",StringComparison.OrdinalIgnoreCase)))
                {
                    ApplicationConfiguration.Initialize(); Localization.Initialize();
                    MessageBox.Show(Localization.Get("LauncherV2ActivationBlocked"),"Wallpaper Control",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return; // Activation must never be forwarded to an existing Legacy process.
                }
                // The first process may still be creating its window and pipe.
                DateTime deadline = DateTime.UtcNow.AddSeconds(5);
                do
                {
                    if (RemoteCommandServer.TrySend(remoteCommand ?? "show"))
                        return;
                    System.Threading.Thread.Sleep(100);
                } while (DateTime.UtcNow < deadline);

                ApplicationConfiguration.Initialize();
                Localization.Initialize();
                MessageBox.Show(
                    Localization.Get("MsgInstanceNotResponding"),
                    "Wallpaper Control", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    AppLogger.Error("Unhandled application exception.", ex);
                }
            };

            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                AppLogger.Error("Unobserved task exception.", e.Exception);
            };

            ApplicationConfiguration.Initialize();
            Localization.Initialize();
            StartupTiming.Mark("localization-ready");

            bool recoveryRequested=Environment.GetCommandLineArgs().Any(a=>a=="--launcher-recovery");
            while(true)
            {
            if(recoveryRequested)
            {
                using var recovery=new LauncherRecoveryForm(LauncherRecoveryService.Production(instance,Localization.CurrentLanguage),Localization.CurrentLanguage,NotesDialogStyle.ResolveDarkMode());
                if(LauncherDialogs.Show(recovery,null)!=DialogResult.OK)return;recoveryRequested=false;
            }
            LauncherAggregateContext? launcher = null;
            try
            {
                launcher=LauncherRegularStartup.Select(Environment.GetCommandLineArgs().Skip(1),
                    ()=>LauncherAggregateContext.CreateRegular(instance,Localization.CurrentLanguage,ConfirmRegularMigration,ConfirmRecoveryTransition),
                    path=>LauncherAggregateContext.CreateProduction(LauncherProductionApproval.Read(path),instance,Localization.CurrentLanguage));
                var ready=launcher.InitializeAsync().GetAwaiter().GetResult();
                if(ready.Status!=LauncherLoadStatus.Valid||launcher.Widgets.Any(w=>!LauncherAggregateContext.CanPresentWidget(w)))throw new LauncherRecoveryException("LauncherRecoveryUnsupported");
            }
            catch(OperationCanceledException){return;}
            catch(LauncherRecoveryTransitionApprovalException)
            {
                AppLogger.Info("Recovery transition approval refused; review required.");
                LauncherDialogs.Message(null,Localization.Get("RecoveryTransitionApprovalBlocked"),Localization.Get("RecoveryBasisTransitionTitle"),MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
            }
            catch(Exception ex) when(ex is IOException or InvalidOperationException or ArgumentException or System.Text.Json.JsonException or UnauthorizedAccessException or TimeoutException or System.Security.SecurityException)
            {
                if(launcher!=null){launcher.StopAsync().GetAwaiter().GetResult();launcher.Dispose();launcher=null;}
                AppLogger.Info($"Launcher production activation refused: type={ex.GetType().Name}");
                if(Environment.GetCommandLineArgs().Any(a=>a.StartsWith("--launcher-v2-approval=",StringComparison.OrdinalIgnoreCase)))
                {MessageBox.Show(Localization.Get("LauncherV2ActivationBlocked"),"Wallpaper Control",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;}
                // No aggregate/writer exists here. Recovery retains the same primary instance guard.
                using var recovery=new LauncherRecoveryForm(LauncherRecoveryService.Production(instance,Localization.CurrentLanguage),Localization.CurrentLanguage,NotesDialogStyle.ResolveDarkMode());
                if(LauncherDialogs.Show(recovery,null)!=DialogResult.OK)return;continue;
            }
            StartupTiming.Mark("launcher-ready");
            using var launcherLifetime=launcher;
            MainForm form = new MainForm(launcher!);
            StartupTiming.Mark("main-window-constructed");
            using RemoteCommandServer remoteServer =
                new RemoteCommandServer(form.ExecuteRemoteCommand);

            // Start only after the UI handle exists, so remote callbacks can
            // reliably marshal to the UI thread.
            form.Shown += (_, _) => remoteServer.Start();

            if (Environment.GetCommandLineArgs()
                .Any(a => string.Equals(
                    a,
                    "--tray",
                    StringComparison.OrdinalIgnoreCase)))
            {
                form.Shown += (_, _) =>
                {
                    form.WindowState =
                        FormWindowState.Minimized;
                };
            }

            // If Wallpaper Control was not running yet, start normally and
            // execute the requested command once the window is ready.
            if (remoteCommand != null)
            {
                form.Shown += (_, _) =>
                    form.BeginInvoke(() =>
                        form.ExecuteRemoteCommand(remoteCommand));
            }

            Application.Run(form);
            if(!form.RecoveryRequested)return;
            var stop=launcher!.StopAsync();while(!stop.IsCompleted){Application.DoEvents();Thread.Sleep(1);}stop.GetAwaiter().GetResult();
            recoveryRequested=true;
            }
        }

        private static bool ConfirmRecoveryTransition()
        {
            using var dialog=new LauncherRecoveryTransitionForm(Localization.CurrentLanguage,NotesDialogStyle.ResolveDarkMode());
            return LauncherDialogs.Show(dialog,null)==DialogResult.OK;
        }

        private static bool ConfirmRegularMigration(LauncherMigrationPreview preview)
            =>LauncherDialogs.Message(null,string.Format(Localization.Get("LauncherRegularMigrationConfirm"),preview.Plan!.ImportedCount,preview.Plan.RepairedCount,preview.Plan.ArchivedCount),Localization.Get("LauncherRegularMigrationTitle"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;

        /// <summary>
        /// Recognizes the supported command-line action for the primary application instance.
        /// </summary>
        /// <returns>The supported remote command, or null when no recognized action is requested.</returns>
        private static string? GetRemoteCommand()
        {
            foreach (string arg in Environment.GetCommandLineArgs().Skip(1))
            {
                if (string.Equals(arg, "--next", StringComparison.OrdinalIgnoreCase))
                    return "next";
            }

            return null;
        }
    }
}
