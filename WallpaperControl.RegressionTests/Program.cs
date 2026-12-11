extern alias WallpaperApp;
using System.Diagnostics;
using System.Collections.Concurrent;
using WallpaperControl;
using System.Text;
using System.IO.Pipes;

WallpaperApp::WallpaperControl.AppLogger.UseIsolatedDirectory(Path.Combine(Path.GetTempPath(),"WallpaperControl.RegressionLogs-"+Guid.NewGuid().ToString("N")));
try
{
    using var statisticsIsolation = args.Contains("--statistics-isolated-group") || Environment.GetEnvironmentVariable(StatisticsRegressionIsolation.InheritedHiveVariable) != null ? new StatisticsRegressionIsolation() : null;
    args = args.Where(a => a != "--statistics-isolated-group").ToArray();
    if(args.Length==3&&args[0]=="--launcher-05-startup-child")return LauncherRegularStartupTests.Child(args[1],args[2]);
    if(args.Length==5&&args[0]=="--launcher-completion-child")return LauncherCompletionTests.Child(args[1],args[2],args[3],args[4]);
    if(args.Length==2&&args[0]=="--launcher-private-render-compare") { LauncherMigrationVerificationCommand.Render(args[1]); return 0; }
    if(args.Length==2&&args[0]=="--launcher-product-build-check") { LauncherMigrationVerificationCommand.Build(args[1]); return 0; }
    if(args.Length==2&&args[0]=="--launcher-migrated-profile-verify") { LauncherMigrationVerificationCommand.Verify(args[1]); return 0; }
    if(args.Length==2&&args[0]=="--launcher-production-preview") { LauncherProductionPreviewCommand.Run(args[1]); return 0; }
    if(args.Length==3&&args[0]=="--visitor-handoff-kill-child") return VisitorHandoffTests.KillChild(args[1], args[2]);
    if(args.Length==1&&args[0]=="--launcher-migration-plan-example") { Console.WriteLine(LauncherMigrationTests.ExamplePlan()); return 0; }
    if(args.Length==4&&args[0]=="--launcher-migration-child")return LauncherMigrationTests.Child(args[1],args[2],args[3]);
    if(args.Length==4&&args[0]=="--launcher-persistence-child")return LauncherPersistenceTests.Child(args[1],args[2],args[3]);
    if(args.Length==1&&args[0]=="--launcher-child")return 0;
    if(args.Length==3&&args[0]=="--pinned-note-reload") return PinnedNoteTests.Reload(args[1],args[2]);
    if(args.Length>=1&&args[0]=="--pinned-note-checks") { PinnedNoteTests.Run(args.Length>1?args[1]:"artifacts/pinned-note"); return 0; }
    if (args.Contains("--fail-test")) throw new Exception("Intentional test failure.");
    if (args.Length == 5 && args[0] == "--mpv-application-loop")
    { MpvApplicationLoopProbe.Run(args[1], args[2], args[3], int.Parse(args[4])); return 0; }
    if (args.Length == 5 && args[0] == "--mpv-production")
    { MpvProductionNativeChecks.Run(args[1], args[2], args[3], int.Parse(args[4])); return 0; }
    if (args.Length == 3 && args[0] == "--libmpv-audio-handoff-checks")
    {
        LibMpvAudioHandoffChecks.Run(args[1],args[2]); return 0;
    }
    if (args.Length == 3 && args[0] == "--libmpv-fill-checks")
    {
        LibMpvPreparationChecks.Fill(args[1],args[2]); return 0;
    }
    if (args.Length == 3 && args[0] == "--libmpv-test-surface")
    {
        LibMpvDesktopChecks.Surface(args[1]=="full",int.Parse(args[2])); return 0;
    }
    if (args.Length == 3 && args[0] == "--libmpv-preparation-checks")
    {
        LibMpvPreparationChecks.Run(args[1],args[2]); return 0;
    }
    if (args.Length == 3 && args[0] == "--libmpv-desktop-checks")
    {
        LibMpvDesktopChecks.Run(args[1],args[2]); return 0;
    }
    if (args.Length is 5 or 6 && args[0] == "--libmpv-switch")
    {
        LibMpvSwitchDiagnostics.Run(args[1], args[2], args[3], int.Parse(args[4]),args.Length==6 && args[5]=="idle");
        return 0;
    }
    if (args.Length == 4 && args[0] == "--libmpv-desktop-loop")
    {
        LibMpvLoopDiagnostics.Run(args[1], args[2], int.Parse(args[3]), desktop: true);
        return 0;
    }
    if (args.Length == 4 && args[0] == "--libmpv-desktop")
    {
        LibMpvDesktopDiagnostics.Run(args[1], args[2], int.Parse(args[3]));
        return 0;
    }
    if (args.Length == 2 && args[0] == "--audio-background-check")
    {
        LoopAudioProbe.MeasureBackground(int.Parse(args[1]));
        return 0;
    }
    if (args.Length is 4 or 5 && args[0] == "--libmpv-loop")
    {
        LibMpvLoopDiagnostics.Run(args[1], args[2], int.Parse(args[3]), args.Length == 5 ? double.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture) : 21.54434690031884);
        return 0;
    }
    if(args.Length>0 && args[0].StartsWith("--libmpv",StringComparison.Ordinal))
        throw new ArgumentException("Invalid isolated libmpv diagnostic arguments");
    if (args.Length == 3 && args[0] == "--media-engine-loop")
    {
        MediaEngineLoopDiagnostics.Run(args[1], int.Parse(args[2]));
        return 0;
    }
    if (args.Length is 3 or 4 && args[0] == "--video-loop-timing")
    {
        VideoLoopTimingDiagnostics.Run(args[1], int.Parse(args[2]), args.Length == 4 ? args[3] : null);
        return 0;
    }
    if (args.Length == 2 && args[0] == "--video-handle-count-pid")
    {
        Console.WriteLine($"Kernel handles for pid={args[1]}: {NativeHandleSnapshot.Capture(int.Parse(args[1])).Total}");
        return 0;
    }
    if (args.Length == 5 && args[0] == "--video-handle-stress")
    {
        VideoHandleStressDiagnostics.Run(args[1], args[2], int.Parse(args[3]), args[4]);
        return 0;
    }

    if (args.Contains("--probe"))
    {
        using var probe = new SingleInstanceGuard(args[1]);
        return probe.IsPrimary ? 10 : 20;
    }

    string instanceName = @"Local\WallpaperControl.Tests." + Guid.NewGuid().ToString("N");
    int passed = 0;
    if(args.Length==1&&args[0]=="--launcher-buildidentity-checks") {using var profile=new StatisticsRegressionIsolation(); LauncherBuildIdentityTests.Run(Check);Console.WriteLine($"All {passed} build identity checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--statistics-consumer-checks") { using var profile = new StatisticsRegressionIsolation(); WallpaperInfoTests.Run(Check); Console.WriteLine($"All {passed} statistics consumer checks passed."); return 0; }
    if(args.Length==2&&args[0]=="--statistics-270-compatibility") { using var profile = new StatisticsRegressionIsolation(); StatisticsVersionCompatibilityTests.Run(args[1],Check); Console.WriteLine($"All {passed} actual 2.7.0 statistics compatibility checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--statistics-safety-checks") { using var profile = new StatisticsRegressionIsolation(); StatisticsSafetyTests.Run(Check); StatisticsTests.Run(Check); StatisticsLegacyStorageTests.Run(Check); Console.WriteLine($"All {passed} statistics and active-startup safety checks passed."); return 0; }
    if (args.Contains("--recurrence-preview")) { ExtendedRecurrenceTests.Preview(); return 0; }
    if (args.Contains("--recurrence-core")) { ExtendedRecurrenceTests.Run(Check); Console.WriteLine($"All {passed} recurrence core checks passed."); return 0; }
    if (args.Contains("--note-recurrence-checks")) { ExtendedRecurrenceTests.Run(Check); Console.WriteLine($"All {passed} note recurrence checks passed."); return 0; }
    if (args.Contains("--extended-recurrence")) { ExtendedRecurrenceTests.Run(Check); NotesTests.Run(Check); DailyNotesTests.Run(Check); NoteReminderTests.Run(Check); Console.WriteLine($"All {passed} extended recurrence checks passed."); return 0; }
    if(args.Length==3&&args[0]=="--visitor-handoff-native-checks") { VisitorHandoffTests.Native(args[1], args[2], Check); Console.WriteLine($"All {passed} native visitor handoff checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--visitor-flash-checks") { VisitorFlashTests.Run(Check); Console.WriteLine($"All {passed} visitor flash checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--visitor-playback-checks") { VisitorPlaybackTests.Run(Check); Console.WriteLine($"All {passed} visitor playback checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--visitor-handoff-checks") { VisitorHandoffTests.Run(Check); Console.WriteLine($"All {passed} visitor handoff checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--visitor-revision-checks") { VisitorRevisionTests.Run(Check); Console.WriteLine($"All {passed} visitor revision checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--visitor-regression-checks")
    {
        VisitorModeTests.Run(Check); VisitorModeTests.Ui(Check); VisitorRevisionTests.Run(Check); VisitorHandoffTests.Run(Check); VisitorPlaybackTests.Run(Check); VisitorFlashTests.Run(Check);
        SchedulerDiagnosticsTests.Run(Check); NativeSlideshowAdvanceTests.Run(Check); LayoutEngineActivationTests.Run(Check);
        HotkeyTests.Run(Check); SettingsTests.Run(Check); FullscreenTests.Run(Check);
        StabilizationTests.Run(Check);
        WallpaperWidgetModeTests.Run(Check); WidgetNavigationTests.Run(Check); SharedUiTests.Run(Check);
        SlideshowStatusUiTests.Run(Check); WallpaperLayoutTests.Run(Check);
        Console.WriteLine($"All {passed} visitor and existing playback/widget regression checks passed."); return 0;
    }
    if(args.Length==1&&args[0]=="--visitor-ui-checks") { VisitorModeTests.Ui(Check); Console.WriteLine($"All {passed} visitor UI checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--visitor-mode-checks") { VisitorModeTests.Run(Check); Console.WriteLine($"All {passed} visitor mode checks passed."); return 0; }
    if(args.Length==2&&args[0]=="--email-package-checks") { EmailWatcherIntegrationTests.Package(args[1],Check); Console.WriteLine($"All {passed} published email package checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--email-watcher-integration-checks") { EmailWatcherIntegrationTests.Run(Check); Console.WriteLine($"All {passed} email watcher integration checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--email-watcher-foundation-checks") { EmailWatcherFoundationTests.Run(Check); Console.WriteLine($"All {passed} email watcher foundation checks passed."); return 0; }
    if(args.Length==3&&args[0]=="--favicon-probe") { LauncherWebsiteIconTests.Probe(args[1],args[2]); return 0; }
    if(args.Length==1&&args[0]=="--shared-ui-checks") { SharedUiTests.Run(Check); Console.WriteLine($"All {passed} shared UI checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--widget-snapping-checks") { WidgetSnappingTests.Run(Check); Console.WriteLine($"All {passed} widget snapping checks passed."); return 0; }
    // Records an assertion result and reports the named regression check.
    void Check(bool ok, string name)
    {
        if (!ok) throw new Exception("FAIL: " + name);
        Console.WriteLine("PASS: " + name);
        passed++;
    }
    if (args.Length == 1 && args[0] == "--mpv-controller-checks") { MpvControllerIntegrationTests.Run(Check); Console.WriteLine($"All {passed} mpv controller checks passed."); return 0; }
    if (args.Length >= 2 && args[0] == "--video-native") { VideoNativeSmokeTests.Run(args[1], Check); Console.WriteLine($"All {passed} native video checks passed."); return 0; }
    if (args.Length >= 2 && args[0] == "--video-native-phase2") { VideoNativeSmokeTests.Run(args[1], Check, phase2Only: true); Console.WriteLine($"All {passed} Phase 2 native video checks passed."); return 0; }
    if (args.Length >= 2 && args[0] == "--video-desktop") { VideoDesktopSmokeTests.Run(args[1], Check); Console.WriteLine($"All {passed} desktop video checks passed."); return 0; }
    if (args.Length >= 2 && args[0] == "--video-desktop-phase2") { VideoDesktopSmokeTests.Run(args[1], Check, phase2Only: true); Console.WriteLine($"All {passed} Phase 2 desktop video checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--production-video-checks")
    { ProductionVideoIntegrationChecks.Run(Check); MpvProfileChecks.Run(); CandidatePackageChecks.Run(Path.Combine(AppContext.BaseDirectory, "video-runtime", "package")); Console.WriteLine($"All {passed} production integration checks passed."); return 0; }
    if (args.Length == 2 && args[0] == "--production-video-native")
    { ProductionVideoIntegrationChecks.Native(args[1], Check); Console.WriteLine($"All {passed} production native checks passed."); return 0; }
    if (args.Length is 1 or 2 && args[0] == "--package-delivered-checks")
    { PackageDeliveredGroupTests.Run(Check, args.Length == 2 ? args[1] : null); Console.WriteLine($"All {passed} delivered package widget checks passed."); return 0; }
    if (args.Length is 1 or 2 && args[0] == "--twitch-compact-checks")
    { TwitchCompactTests.Run(Check, args.Length == 2 ? args[1] : null); Console.WriteLine("All focused Twitch compact/avatar checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--twitch-notification-checks")
    { TwitchNotificationTests.Run(Check); Console.WriteLine($"All {passed} focused Twitch startup/notification checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--wallpaper-widget-mode-checks")
    { WallpaperWidgetModeTests.Run(Check); Console.WriteLine($"All {passed} focused wallpaper widget mode checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-website-icon-checks") { LauncherWebsiteIconTests.Run(Check); Console.WriteLine($"All {passed} website icon checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--widget-display-position-checks") { WidgetDisplayPositionTests.Run(Check); Console.WriteLine($"All {passed} widget display position checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--calendar-scroll-checks") { CalendarScrollTests.Run(Check); Console.WriteLine($"All {passed} calendar scroll checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-production-host-checks") { LauncherProductionHostTests.Run(Check); Console.WriteLine($"All {passed} production host checks passed."); return 0; }
    if(args.Length==1&&args[0] is "--launcher-03a-checks" or "--launcher-03b-checks" or "--launcher-03c-checks") {LauncherPhase03Tests.Run(args[0][13]-'a'+1,Check);Console.WriteLine($"All {passed} phase {args[0]} checks passed.");return 0;}
    if(args.Length==5&&args[0]=="--launcher-07-child")return LauncherRecoveryTests.Child(args[1],args[2],args[3],args[4]);
    if(args.Length==1&&args[0]=="--launcher-07-crash-checks") {LauncherRecoveryTests.Crashes(Check);LauncherRecoveryTests.FullBudget(Check);Console.WriteLine($"All {passed} recovery crash/budget checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-recovery-preview") {LauncherRecoveryTests.Preview();return 0;}
    if(args.Length==1&&args[0]=="--launcher-07-ui-checks") {LauncherRecoveryTests.Ui(Check);Console.WriteLine($"All {passed} recovery UI checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-persistence-optimization-checks"){LauncherPersistenceOptimizationTests.Run(Check);Console.WriteLine($"All {passed} persistence optimization checks passed.");return 0;}
    if(args.Length==2&&args[0]=="--launcher-startup-performance"){LauncherPersistencePerformanceTests.Measure(args[1],Check,true);Console.WriteLine($"All {passed} isolated startup performance checks passed.");return 0;}
    if(args.Length==2&&args[0]=="--launcher-persistence-performance"){LauncherPersistencePerformanceTests.Measure(args[1],Check);Console.WriteLine($"All {passed} persistence performance checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-checkpoint-budget-checks"){LauncherCheckpointTests.FullBudget(Check);Console.WriteLine($"All {passed} production checkpoint budget checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-checkpoint-ui-checks"){LauncherCheckpointTests.Ui(Check);Console.WriteLine($"All {passed} checkpoint UI checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-checkpoint-preview"){LauncherCheckpointTests.Preview();return 0;}
    if(args.Length==4&&args[0]=="--launcher-transition-child")return LauncherTransitionPreparationTests.Child(args[1],args[2],args[3]);
    if(args.Length==4&&args[0]=="--launcher-checkpoint-child")return LauncherCheckpointTests.Child(args[1],args[2],args[3]);
    if(args.Length==1&&args[0]=="--launcher-checkpoint-performance-smoke"){LauncherCheckpointTests.Performance(Check,true);Console.WriteLine($"All {passed} final checkpoint smoke checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-checkpoint-performance"){LauncherCheckpointTests.Performance(Check);Console.WriteLine($"All {passed} checkpoint performance checks passed.");return 0;}
    if(args.Length==2&&args[0]=="--launcher-checkpoint-compatibility"){LauncherCheckpointTests.Compatibility(Check,args[1]);Console.WriteLine($"All {passed} old executable compatibility checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-checkpoint-continuation-checks"){LauncherCheckpointTests.Continuations(Check);Console.WriteLine($"All {passed} continuation checks passed.");return 0;}
    if(args.Length==2&&args[0]=="--launcher-transition-comparable-checks"){LauncherTransitionPreparationTests.Comparable(args[1],Check);Console.WriteLine($"All {passed} comparable transition checks passed.");return 0;}
    if(args.Length==2&&args[0]=="--launcher-transition-compatibility"){LauncherCheckpointTests.Compatibility(Check,args[1],true);Console.WriteLine($"All {passed} approved-transition compatibility checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-transition-preparation-checks"){LauncherTransitionPreparationTests.Run(Check);Console.WriteLine($"All {passed} transition preparation checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-checkpoint-checks"){LauncherCheckpointTests.Run(Check);Console.WriteLine($"All {passed} independent checkpoint checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-07c-privacy-checks"){LauncherTechnicalAcceptanceTests.Privacy(Check);Console.WriteLine($"All {passed} privacy checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-07c-leak-checks"){LauncherTechnicalAcceptanceTests.Leak(Check);Console.WriteLine($"All {passed} retention checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-07c-checks"){LauncherTechnicalAcceptanceTests.Run(Check);Console.WriteLine($"All {passed} technical acceptance checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-07-checks") {LauncherRecoveryTests.Run(Check);Console.WriteLine($"All {passed} phase07 recovery checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-06-domain-checks") {LauncherConversionTests.RunDragDomain(Check);Console.WriteLine($"All {passed} phase06 domain/safety checks passed; native OLE is NOT included.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-06-checks") {LauncherConversionTests.RunDrag(Check);Console.WriteLine($"All {passed} phase06 checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-05-checks") {LauncherConversionTests.Run(Check);Console.WriteLine($"All {passed} conversion checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-05-startup-checks") {LauncherRegularStartupTests.Run(Check);Console.WriteLine($"All {passed} regular startup checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--windows-session-checks") { WindowsSessionTests.Run(Check); Console.WriteLine($"All {passed} Windows session checks passed."); return 0; }
    if(args.Length==2&&args[0]=="--power-widget-checks") { PowerWidgetTests.Run(Check, args[1]); Console.WriteLine($"All {passed} Power-Widget checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--localization-checks") {LocalizationResourceTests.Run(Check);Console.WriteLine($"All {passed} localization checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-04-checks") {LauncherPhase04Tests.Run(Check);Console.WriteLine($"All {passed} phase 04 checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-03f-checks") {LauncherPhase03FTests.Run(Check);Console.WriteLine($"All {passed} phase 03F checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-03e-checks") {LauncherPhase03ETests.Run(Check);Console.WriteLine($"All {passed} phase 03E checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-03d-checks") {LauncherPhase03DTests.Run(Check);Console.WriteLine($"All {passed} phase 03D checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-usability-checks") {LauncherUsabilityTests.Run(Check);Console.WriteLine($"All {passed} launcher usability checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-completion-checks") {LauncherCompletionTests.Run(Check);Console.WriteLine($"All {passed} launcher completion checks passed.");return 0;}
    if(args.Length==1&&args[0]=="--launcher-appearance-checks") { LauncherAppearanceTests.Run(Check); Console.WriteLine($"All {passed} launcher appearance checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-multi-widget-checks") { LauncherMultiWidgetTests.Run(Check); Console.WriteLine($"All {passed} multi-widget checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-integration-checks") { LauncherIntegrationTests.Run(Check); Console.WriteLine($"All {passed} launcher integration checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-migration-checks") { LauncherMigrationTests.Run(Check); Console.WriteLine($"All {passed} launcher migration checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-persistence-checks") { LauncherPersistenceTests.Run(Check); Console.WriteLine($"All {passed} launcher persistence checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-document-checks") { LauncherDocumentTests.Run(Check); Console.WriteLine($"All {passed} launcher document checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--launcher-widget-checks") { LauncherWidgetTests.Run(Check); Console.WriteLine($"All {passed} launcher widget checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--clipboard-native-image-checks") { ClipboardNativeImageTests.Run(Check); Console.WriteLine($"All {passed} native clipboard image checks passed."); return 0; }
    if(args.Length==1&&args[0]=="--clipboard-screenshot-checks") { ClipboardScreenshotTests.Run(Check); Console.WriteLine($"All {passed} clipboard screenshot checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--clipboard-widget-checks") { ClipboardWidgetTests.Run(Check); Console.WriteLine($"All {passed} clipboard widget checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--system-drive-checks") { SystemDriveTests.Run(Check); Console.WriteLine($"All {passed} system drive checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--now-playing-checks") { NowPlayingTests.Run(Check); Console.WriteLine($"All {passed} Now Playing checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--now-playing-native-checks") { NowPlayingTests.Native(Check); Console.WriteLine($"All {passed} native Now Playing checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--pricewatch-checks")
    { PriceWatchTests.Run(Check); Console.WriteLine($"All {passed} PriceWatch checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--feed-notification-checks")
    { FeedNotificationTests.Run(Check); Console.WriteLine($"All {passed} focused feed notification and tone checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--widget-navigation-checks")
    { WidgetNavigationTests.Run(Check); Console.WriteLine($"All {passed} focused widget navigation checks passed."); return 0; }
    if (args.Length is 1 or 2 && args[0] == "--feed-checks")
    { FeedTests.Run(Check, args.Length == 2 ? args[1] : null); Console.WriteLine($"All {passed} focused feed checks passed."); return 0; }
    if (args.Length == 1 && args[0] == "--notification-feature-checks")
    { NotificationFeatureTests.Run(Check); Console.WriteLine($"All {passed} focused sound/package notification checks passed."); return 0; }
    if (args.Length is 1 or 2 && args[0] == "--twitch-checks")
    { TwitchTests.Run(Check, args.Length == 2 ? args[1] : null); Console.WriteLine("All focused Twitch checks passed."); return 0; }
    bool recoveryTailOnly=args.Length==1&&args[0]=="--regression-after-phase06";
    if(recoveryTailOnly)Console.WriteLine("PARTIAL RUN: only default groups after Phase06; native OLE and preceding groups are NOT included.");
    if(!recoveryTailOnly)
    {
    LoopAudioProbeTests.Run(Check);
    MpvControllerIntegrationTests.Run(Check);
    VideoAudioTests.Run(Check);
    VideoPresentationTests.Run(Check);
    RuntimeResourceTelemetryTests.Run(Check);
    VideoPhase2Tests.Run(Check);
    if (args.Contains("--video")) { VideoWallpaperTests.Run(Check); Console.WriteLine($"All {passed} video checks passed."); return 0; }
    VideoWallpaperTests.Run(Check);
    VisitorModeTests.Run(Check); VisitorModeTests.Ui(Check); VisitorRevisionTests.Run(Check); VisitorHandoffTests.Run(Check); VisitorPlaybackTests.Run(Check); VisitorFlashTests.Run(Check);
    if (args.Contains("--wallpaper-layout"))
    {
        WallpaperLayoutTests.Run(Check);
        Console.WriteLine($"All {passed} wallpaper layout checks passed.");
        return 0;
    }
    if (args.Contains("--status-ui"))
    {
        SlideshowStatusUiTests.Run(Check);
        Console.WriteLine($"All {passed} status UI checks passed.");
        return 0;
    }
    if (args.Contains("--web")) { WebWidgetTests.Run(Check); Console.WriteLine($"All {passed} Web checks passed."); return 0; }
    if (args.Contains("--notes")) { NotesTests.Run(Check); DailyNotesTests.Run(Check); Console.WriteLine($"All {passed} notes checks passed."); return 0; }
    if (args.Contains("--daily-notes")) { DailyNotesTests.Run(Check); Console.WriteLine($"All {passed} daily notes checks passed."); return 0; }
    if (args.Contains("--scheduler")) { SchedulerDiagnosticsTests.Run(Check); Console.WriteLine($"All {passed} scheduler checks passed."); return 0; }
    if (args.Contains("--note-reminders")) { NoteReminderTests.Run(Check); Console.WriteLine($"All {passed} reminder checks passed."); return 0; }
    if (args.Contains("--widget-navigation")) { WidgetNavigationTests.Run(Check); Console.WriteLine($"All {passed} navigation checks passed."); return 0; }
    if (args.Contains("--ship24")) { Ship24Tests.Run(Check); Console.WriteLine($"All {passed} Ship24 checks passed."); return 0; }
    if (args.Contains("--packages")) { PackageTrackingTests.Run(Check); Console.WriteLine($"All {passed} package checks passed."); return 0; }
    if (args.Contains("--amazon")) { AmazonLogisticsTests.Run(Check); Console.WriteLine($"All {passed} Amazon checks passed."); return 0; }
    if (args.Contains("--package-refresh")) { PackageRefreshTests.Run(Check); Console.WriteLine($"All {passed} package refresh checks passed."); return 0; }
    LauncherRecoveryTests.Run(Check);
    LauncherRecoveryTests.Ui(Check);
    LauncherRecoveryTests.Crashes(Check);
    LauncherRecoveryTests.FullBudget(Check);
    LauncherConversionTests.Run(Check);
    LauncherConversionTests.RunDrag(Check);
    }
    LauncherRegularStartupTests.Run(Check);
    LocalizationResourceTests.Run(Check);
    LauncherPhase03DTests.Run(Check);
    LauncherPhase03ETests.Run(Check);
    LauncherPhase03FTests.Run(Check);
    LauncherPhase04Tests.Run(Check);
    LauncherPhase03Tests.Run(1,Check);LauncherPhase03Tests.Run(2,Check);LauncherPhase03Tests.Run(3,Check);
    LauncherUsabilityTests.Run(Check);
    LauncherMultiWidgetTests.Run(Check);
    PowerWidgetTests.Run(Check, Path.Combine(Path.GetTempPath(), "WallpaperControl-PowerChecks-" + Guid.NewGuid().ToString("N")));
    LauncherAppearanceTests.Run(Check);
    LauncherCompletionTests.Run(Check);
    LauncherProductionHostTests.Run(Check);
    LauncherIntegrationTests.Run(Check);
    LauncherDocumentTests.Run(Check);
    LauncherPersistenceTests.Run(Check);
    LauncherMigrationTests.Run(Check);
    PostRefreshTests.Run(Check);
    PackageRefreshTests.Run(Check);
    AmazonLogisticsTests.Run(Check);
    PackageTrackingTests.Run(Check);
    ExtendedRecurrenceTests.Run(Check);
    NoteReminderTests.Run(Check);
    TrackingTests.Run(Check);
    Ship24Tests.Run(Check);
    SchedulerDiagnosticsTests.Run(Check);
    NativeSlideshowAdvanceTests.Run(Check);
    LayoutEngineActivationTests.Run(Check);
    WebWidgetTests.Run(Check);
    CalendarTests.Run(Check);
    StatisticsTests.Run(Check);
    HotkeyTests.Run(Check);
    SettingsTests.Run(Check);
    FullscreenTests.Run(Check);
    SharedUiTests.Run(Check);
    StabilizationTests.Run(Check);
    CalendarSourceTests.Run(Check);
    CalendarScrollTests.Run(Check);
    WidgetDisplayPositionTests.Run(Check);
    WallpaperInfoTests.Run(Check);
    NotesTests.Run(Check);
    DailyNotesTests.Run(Check);
    WidgetNavigationTests.Run(Check);
    SlideshowStatusUiTests.Run(Check);
    WallpaperLayoutTests.Run(Check);
    StatisticsLegacyStorageTests.Run(Check);
    // Runs a child process to verify single-instance ownership and returns its exit code.
    int Probe()
    {
        using var child = Process.Start(new ProcessStartInfo(Environment.ProcessPath!) { ArgumentList = { "--probe", instanceName }, UseShellExecute = false })!;
        if (!child.WaitForExit(5000)) { child.Kill(); throw new Exception("Probe timed out"); }
        return child.ExitCode;
    }
    using (var primary = new SingleInstanceGuard(instanceName))
    {
        Check(primary.IsPrimary && Probe() == 20, "Second process cannot own instance lock");
    }
    Check(Probe() == 10, "Lock released after primary exits");
    // Parses a command from an in-memory UTF-8 stream.
    string? Parse(string text)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
        return RemoteCommandServer.ReadCommandAsync(stream, CancellationToken.None).GetAwaiter().GetResult();
    }
    Check(Parse("next\n") == "next" && Parse("show\r\n") == "show", "LF and CRLF accepted");
    Check(Parse(new string('x', 64) + "\n")?.Length == 64, "Length limit accepted");
    Check(Parse(new string('x', 65) + "\n") == null, "Oversized command rejected");
    Check(Parse("next") == null, "Incomplete command rejected");
    using (var silent = new SilentStream())
    {
        var watch = Stopwatch.StartNew();
        Check(RemoteCommandServer.ReadCommandAsync(silent, CancellationToken.None).GetAwaiter().GetResult() == null &&
            watch.Elapsed < TimeSpan.FromSeconds(5), "Silent input times out");
    }
    using (var silent = new SilentStream())
    using (var stop = new CancellationTokenSource(50))
    {
        bool cancelled = false;
        try { RemoteCommandServer.ReadCommandAsync(silent, stop.Token).GetAwaiter().GetResult(); }
        catch (OperationCanceledException) { cancelled = true; }
        Check(cancelled, "Shutdown cancellation propagates");
    }
    using (var child = Process.Start(new ProcessStartInfo(Environment.ProcessPath!)
    {
        ArgumentList = { "--fail-test" }, UseShellExecute = false, RedirectStandardError = true
    })!)
    {
        if (!child.WaitForExit(5000)) { child.Kill(); throw new Exception("Failure test timed out"); }
        Check(child.ExitCode == 1 && child.StandardError.ReadToEnd().Contains("Intentional test failure"),
            "Test failure returns exit code 1 and console diagnostic");
    }
    if (!args.Contains("--skip-pipe"))
    {
    string pipeName = "WallpaperControl.Tests." + Guid.NewGuid().ToString("N");
    var received = new BlockingCollection<string>();
    using (var server = new RemoteCommandServer(received.Add, pipeName))
    {
        server.Start();
        // Verifies that the command pipe delivers the expected next-wallpaper request.
        void ExpectNext(string label)
        {
            bool sent = false;
            for (int i = 0; i < 30 && !sent; i++)
            {
                sent = RemoteCommandServer.TrySend("next", pipeName);
                if (!sent) Thread.Sleep(50);
            }
            Check(sent && received.TryTake(out var command, 3000) && command == "next", label);
        }
        // Connects a test client to the command pipe with a bounded timeout.
        NamedPipeClientStream Connect()
        {
            var client = new NamedPipeClientStream(".", pipeName, PipeDirection.Out);
            client.Connect(5000);
            return client;
        }
        using (var idle = Connect())
        {
            Thread.Sleep(RemoteCommandServer.CommandTimeout + TimeSpan.FromMilliseconds(200));
            ExpectNext("Listener continues after idle timeout");
        }
        using (var oversized = Connect())
        {
            oversized.Write(Encoding.UTF8.GetBytes(new string('x', RemoteCommandServer.MaxCommandLength + 1)));
            oversized.Flush();
            ExpectNext("Listener continues after oversized command");
        }
        using (var incomplete = Connect())
            incomplete.Write(Encoding.UTF8.GetBytes("show"));
        ExpectNext("Incomplete command ignored and listener continues");
        foreach (var command in new[] { "show", "next" })
        {
            bool sent = false;
            for (int i = 0; i < 20 && !sent; i++) { sent = RemoteCommandServer.TrySend(command, pipeName); if (!sent) Thread.Sleep(50); }
            Check(sent && received.TryTake(out var actual, 3000) && actual == command, "Remote command forwarded: " + command);
        }
    }
    }
    Console.WriteLine($"All {passed} checks passed. Test data: isolated test-data directories");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine("FAIL: " + ex);
    return 1;
}

internal sealed class SilentStream : Stream
{
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    /// <summary>
    /// Simulates a client that sends no data until the read is canceled.
    /// </summary>
    /// <param name="buffer">The destination or source buffer for the stream operation.</param>
    /// <param name="cancellationToken">The token used to cancel the operation.</param>
    /// <returns>A pending read task that completes by cancellation rather than receiving data.</returns>
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);
        return 0;
    }
    /// <summary>
    /// Rejects synchronous reads because this fixture models an asynchronous silent connection.
    /// </summary>
    /// <param name="buffer">The destination or source buffer for the stream operation.</param>
    /// <param name="offset">The offset required by the stream operation.</param>
    /// <param name="count">The maximum number of bytes or characters to process.</param>
    /// <returns>No value; synchronous reads are not supported by this test fixture.</returns>
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    /// <summary>
    /// Performs no work because the fixture has no output buffer.
    /// </summary>
    public override void Flush() => throw new NotSupportedException();
    /// <summary>
    /// Rejects seeking on the non-seekable test stream.
    /// </summary>
    /// <param name="offset">The offset required by the stream operation.</param>
    /// <param name="origin">The reference point for the requested seek operation.</param>
    /// <returns>No value; seeking is not supported by this test fixture.</returns>
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    /// <summary>
    /// Rejects length changes on the read-only test stream.
    /// </summary>
    /// <param name="value">The requested stream length required by the stream contract.</param>
    public override void SetLength(long value) => throw new NotSupportedException();
    /// <summary>
    /// Rejects writes on the read-only test stream.
    /// </summary>
    /// <param name="buffer">The destination or source buffer for the stream operation.</param>
    /// <param name="offset">The offset required by the stream operation.</param>
    /// <param name="count">The maximum number of bytes or characters to process.</param>
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}

namespace WallpaperControl
{
    internal static class AppLogger
    {
        /// <summary>
        /// Records a recoverable problem with its context and exception details.
        /// </summary>
        /// <param name="message">The warning message to append to the application log.</param>
        /// <param name="ex">The exception associated with the failure.</param>
        internal static void Warning(string message, Exception ex) => Console.WriteLine("Diagnostic: " + message + " " + ex.Message);
    }
}
