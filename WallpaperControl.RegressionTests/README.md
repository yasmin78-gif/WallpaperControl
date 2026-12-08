# Regression checks

Display-position recovery for Calendar and Notes has a focused entry point:

```powershell
dotnet run --project WallpaperControl.RegressionTests -- --widget-display-position-checks
```

It simulates temporary resolution/work-area changes through the actual widget
rendering/message paths, with invisible windows, an isolated notes store and a fake
calendar provider. It does not change the real monitor configuration or user widget
settings. It covers restoring locked widgets after 3440 → 1920 → 3440 changes,
monitor disconnect/reconnect with negative coordinates, repeated changes, DPI-sized
fallbacks, explicit settings restoration and the shared drag-completion callback.
Run `-- --calendar-scroll-checks` and `-- --notes` for the existing calendar and
notes interaction/rendering suites.

Visitor mode has focused entry points:

```powershell
dotnet run --project WallpaperControl.RegressionTests -- --visitor-mode-checks
dotnet run --project WallpaperControl.RegressionTests -- --visitor-ui-checks
dotnet run --project WallpaperControl.RegressionTests -- --visitor-regression-checks
dotnet run --project WallpaperControl.RegressionTests -- --visitor-playback-checks
dotnet run --project WallpaperControl.RegressionTests -- --visitor-flash-checks
```

The playback entry point covers visitor-folder Next/Previous, Next-widget visibility,
manual/fullscreen pause separation, remaining timer time, real automatic timer ticks,
interval/shuffle updates without reloading media, unchanged normal resume snapshots,
and normal-image copying into an existing visitor folder. Copy tests verify original
bytes, collision handling, non-folder/active-mode guards and damaged-image rejection.

The flash entry point exercises the real visitor presentation path with a simulated
desktop host: the old safe wallpaper is retained until composition is ready, the
native checkpoint is updated under the same cover, and repeated Next does not
dispose/recreate the renderer. It also checks cancellation and native handoff before
renderer disposal on exit. It does not take over the actual desktop; GPU/DWM output
requires manual visual acceptance.

The first covers serialized toggles, persistence, startup snapshots, error safety,
ownership leases and hotkey policy. The second exercises the actual main form and
widget with isolated preferences, image fixtures and a fake video backend, including
pending-video cancellation, source changes, timer restoration and UI scaling. Image
decoding is real; desktop image application is disabled by the existing isolated
main-form construction path. It does not set a desktop wallpaper or register a
global shortcut. A transparent test window is rendered to
`%TEMP%\WallpaperControl-Visitor-Validation\visitor-ui.png` for visual inspection.

The third runs these checks together with existing scheduler, native advance,
layout, hotkey, settings, fullscreen, widget navigation, shared UI and wallpaper
presentation suites. The normal full run also includes the visitor checks; no
existing package or reminder tests are skipped or relaxed. Run UI suites sequentially
and finish a running test process before rebuilding its assemblies on Windows.

See [visitor-mode.md](../docs/visitor-mode.md) for implementation
details, technical limits and the manual desktop acceptance checklist.

Run from the repository root:

```powershell
dotnet run --project WallpaperControl.RegressionTests
```

The checks use a dedicated temporary statistics directory and unique mutex and pipe names. They do not start the wallpaper application or change real user statistics.

`-- --skip-pipe` runs all checks except named-pipe integration checks when the execution environment blocks Windows named-pipe connections. A full run is still required to verify command forwarding in that environment.

Remote command checks cover the 64-character limit, incomplete lines, the two-second read deadline, shutdown cancellation, and listener recovery after idle or oversized input. Test failures are printed to stderr and return exit code 1; they are caught before reaching Windows error reporting.

Calendar checks use simulated HTTP responses without contacting real feeds. They cover full and partial outages, repeated failures, recovery, empty feeds, and source changes.

Statistics service checks cover duplicate suppression, day rollover, recurrence, removal, reset, loading saved data, and save triggers. They use a controlled clock and do not modify real user statistics.

Hotkey checks simulate native registration and release calls. They cover disabled combinations, conflicts, swapped combinations, unchanged bindings, cleanup, and labels without taking over real global hotkeys.

Settings checks use a unique temporary key under HKCU\\Software\\WallpaperControl.RegressionTests-<GUID> and remove it afterward. They verify defaults, legacy value types, round trips, bounds, and invalid values without touching production settings.

Transition checks include legacy numeric indices, named effects, duration fallback, and direction/zoom persistence. Position checks cover negative coordinates, invalid values, and the existing visibility threshold for disconnected monitors.

Fullscreen tests cover monitor bounds (including secondary monitors), automatic pause state, Alt-Tab grace periods, manual pause preservation, and persisted opt-out. Native foreground detection, rendering suspension, and actual game frame times still need a desktop smoke test.

Shared UI checks reference the built application with an assembly alias, alongside the existing linked service tests. They construct an unshown settings dialog on an STA thread and exercise the actual shared settings reader, image helpers, geometry, bitmap upload, and drag handler. The checks cover all editable widget values, independent snapshots, the save-only default weather location, accepted image extensions, metadata fallback, empty drawing bounds, drag locking/button rules, disposal, and GDI resource counts after repeated uploads. Floating-point drawing bounds use a small tolerance.

These checks never start MainForm, show their test windows, invoke SaveAndClose, change the desktop wallpaper, move the real pointer, fetch calendars/weather, or persist application preferences. Settings initialization can read the existing language and Windows theme. Image fixtures use unique temporary paths and are deleted afterward. Actual widget appearance, manual interactions, and fullscreen/game behavior still require a desktop smoke test.

Next-widget style checks cover all three styles, missing/invalid legacy values, cloned settings, live-preview callbacks, language changes, default reset, transparent corners, and hover rendering. Persistence uses a unique temporary registry key, passed explicitly to `WidgetSettings.Load/Save` and removed afterward; the production settings key is not written.

## Quick launcher V2 model checks (Phase 01A)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-document-checks
```

These pure in-memory checks cover the isolated V2 model, versioned JSON, validation,
deep copies and duplication, unknown raw data, resource references and protection
budgets. They do not read user launcher configuration, touch the registry, migrate
data, start applications or activate V2 persistence. The group also runs in the full
regression runner. Keep the existing `--launcher-widget-checks` and
`--launcher-website-icon-checks` suites for the unchanged production launcher.

See [the Phase 01A report](../docs/QUICKLAUNCHER_20_PHASE_01A_REPORT.md) for the JSON
contract, limits, results and approval boundary before Phase 01B.

## Quick launcher V2 persistence checks (Phase 01B)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-persistence-checks
```

This isolated suite covers repository state classification, revision/hash conflicts,
concurrent writers, DTO isolation, commit/readback faults, backup integrity and
retention, restore, resource leases and filesystem containment. It uses unique
`Software\WallpaperControl.LauncherPersistence-<GUID>` test keys and temporary
fixture directories only. Controlled subprocesses are killed at six checkpoints;
a separate two-process race verifies the named store mutex. A local junction and
hardlink are created only within fixture directories and removed afterward.
The child entry point rejects non-fixture paths. No production V2 activation,
legacy migration, real user configuration or active resource cleanup is involved.
The group is also included in the full runner. Run native/UI suites serially.

See [the Phase 01B report](../docs/QUICKLAUNCHER_20_PHASE_01B_REPORT.md) for the store
contract, backup limits, fault matrix and manual approval boundary before Phase 01C.

## Quick launcher legacy migration checks (Phase 01C.1)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-migration-checks
```

Synthetic raw legacy data, deterministic ID repair, per-record quarantine,
UTF-16 code-unit preservation and protected migration archives are tested with
isolated `Software\WallpaperControl.LauncherMigration-<GUID>` keys and temporary
asset roots. Five controlled subprocess kill/restart checkpoints cover safe resume
and deliberate blocking of incomplete backups. Production configuration and the
live launcher are never accessed or switched. The group also runs in the full
runner. Existing model, persistence, widget and website-icon suites stay intact.

`--launcher-migration-plan-example` prints a fixed synthetic plan using the same
reader, without filesystem or registry access. See the [complete example](../docs/QUICKLAUNCHER_20_MIGRATION_PLAN_EXAMPLE.json)
and [Phase 01C.1 report](../docs/QUICKLAUNCHER_20_PHASE_01C1_REPORT.md).

## Quick launcher isolated V2 integration (Phase 01C.2)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-integration-checks
```

This STA suite exercises the aggregate worker, ID operations, stale tokens,
presentation overlays, actual launcher/dialog/settings controls, queued OLE drop
imports, asynchronous names/icons, resource leases, fault outcomes, shutdown and
restart. It uses only `Software\WallpaperControl.LauncherIntegration-<GUID>` keys
and temporary roots with the same prefix; an injected shell adapter records
controlled starts without opening user applications. HTTP responses are synthetic.
Normal startup remains Legacy and ProductionV2 is unavailable. The five prior
launcher suites are unchanged. Run UI suites serially.

From the repository root, the suite also refreshes the paired synthetic render
and timing artifacts in `docs/validation/quicklauncher-01c2/`. Its 54 paired
renders cover 96/144/192 DPI, 2/4/6 columns, names on/off and all existing styles.
These are controlled bitmap fixtures, not proof of general desktop pixel parity.
The full runner includes this group; targeted execution avoids unrelated suites
that may use broader application fixtures. See the [integration report](../docs/QUICKLAUNCHER_20_PHASE_01C2_REPORT.md)
and [manual rollout plan](../docs/QUICKLAUNCHER_20_PHASE_01C3_RUNBOOK.md).

## Production launcher host preparation (Phase 01C.3)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-production-host-checks
dotnet run --project WallpaperControl.RegressionTests -c Release -- --widget-navigation-checks
```

The host suite uses only integration GUID keys/temp roots and a fake desktop
adapter. The real production factory is tested only for refusal before real
access; profile/source/preview policy uses synthetic inputs. MainForm now binds
its AppSettingsStore to an injected manager's explicit key before any reads, and
nonproduction manager Twitch stores use that same isolated key. The unchanged
navigation suite can therefore run without real application preferences.

Normal/tray startup remains Legacy. Production mode requires one explicit
`--launcher-v2-approval=ABSOLUTE_PRIVATE_FILE` request, a separately approved
profile/source/resource fingerprint and ownership of the real primary instance.
No approval file is created automatically. The live installed app is never
started/stopped by these suites. Marketing builds cannot activate ProductionV2.

`--launcher-production-preview ABSOLUTE_PRIVATE_AUDIT_DIRECTORY` is a separate,
explicitly authorized read-only audit command, never part of any test suite or
normal/full runner. It requires existing process/SID/profile evidence in a local
`.codex/private-audits` directory and writes private analysis files only there.
It reads actual launcher configuration/resources and must not be used without
explicit permission. No registry/resource directories, backups or V2 values are
created. Do not copy its outputs into the repository.

## Explicit migration verification helpers

The following opt-in commands support the approved controlled migration; they
are never called by the normal/full test runner:

- `--launcher-product-build-check ABSOLUTE_DLL`: reads PE metadata only; requires
  productive host components and refuses marketing surface/assembly metadata.
- `--launcher-migrated-profile-verify PRIVATE_AUDIT_DIRECTORY`: reads the actual
  approved profile, strictly verifies the initial revision-0 candidate, protected
  backup and original resources, and writes only a private verification result.
  This is an initial-migration proof, not a general health check after intentional
  later user edits. Requires explicit permission to read the actual profile.
- `--launcher-private-render-compare PRIVATE_AUDIT_DIRECTORY`: reads actual Legacy/
  V2 data and cached/shell icons and renders a private paired comparison without
  showing windows or invoking entry actions. It writes no productive data and is
  not a live desktop screenshot. Do not copy its private PNG into Git.

The production-host suite additionally protects existing notes-store routing:
ProductionV2 uses the existing normal store, IsolatedV2 uses only its temporary
root. Its independent feed-save check verifies no Legacy launcher write during
V2 preview. No productive entries are mutated by these regression checks.

## Independent launcher widgets (Phase 02A)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-multi-widget-checks
```

This isolated STA suite covers collection operations, owner-bound entry actions,
independent presentation drafts, shared leases, lifecycle/scroll, settings UI,
and the format-2 production approval policy against synthetic migrated fixtures.
It opens three synthetic launcher windows briefly, exercises create/remove through
the actual settings handler, and closes all fixture windows. It writes the three
rendered preview composites and synthetic measurements into
`docs/validation/quicklauncher-02a/`; these are rendered controls, not desktop
screenshots. No productive activation file or profile is changed. The new suite
also participates in the full runner. The existing nine focused suites remain
unchanged. See [the Phase 02A report](../docs/QUICKLAUNCHER_20_PHASE_02A_REPORT.md)
for results, approval limits, and the required manual stop before Phase 02B.

## Individual launcher appearance and geometry (Phase 02B)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-appearance-checks
```

The isolated STA group exercises Unicode/invalid/duplicate titles, per-widget
presentation field patches, direct resize versus settings preview, restart and
write failures. Its rendering matrix covers 24/32/48/64 logical pixels, title and
entry-name visibility, 2/4/6 preferred columns, both layouts and 96/120/144/192 DPI.
It checks that icon/hitbox columns fit and that the final entry remains reachable.
Additional checks exercise high-resolution caches, the real editor, shared writer
and conservative activation handling after a failed commit. The suite briefly
opens three synthetic widgets and a synthetic editor, closes them, and generates
`docs/validation/quicklauncher-02b/` without productive data. PNGs are rendered
controls/composites, not desktop screenshots. The new group also runs in the full
runner. See [the report](../docs/QUICKLAUNCHER_20_PHASE_02B_REPORT.md).

## Launcher duplication and recovery (Phase 02C)

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-completion-checks
```

This isolated STA group covers confirmed deep duplication, names/IDs/resources,
copy-on-write edits, preview preservation, UI/menu selection and shared downloads.
It tests optional format-2 recovery metadata with repeated failed writes, verified
old/new outcomes, backup retention, explicit valid-lineage restore, malformed or
missing evidence and unresolved reads. Eight child-process checkpoints are
actually terminated and verified on restart. The child entry point is internal
test support and accepts only strict synthetic integration key/root identities.
The suite briefly opens synthetic widgets/editor/context menus and writes four
rendered previews plus synthetic metadata to `docs/validation/quicklauncher-02c/`.
It never activates a productive profile or changes a real approval. The group
also participates in the full runner; all eleven previous groups remain intact.
See [the report](../docs/QUICKLAUNCHER_20_PHASE_02C_REPORT.md) and
[prepared acceptance runbook](../docs/QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md).

## Focused cross-widget drag domain gate

`--launcher-06-domain-checks` executes the existing Phase-06 domain and safety assertions in isolation, including move/copy identities, full trees, rejected targets and uncertain persistence. It deliberately does not run native OLE UI automation. The original `--launcher-06-checks` and all of its native assertions/timeouts remain unchanged. Use `--statistics-isolated-group` with this entry point to redirect test HKCU; run UI suites sequentially.
