# Windows installer

The installer packages a self-contained Release build for Windows x64, including
the .NET runtime. It installs for the current user under
`%LOCALAPPDATA%\Programs\Wallpaper Control`, without requesting administrator rights.
The setup offers English, German, French, Spanish, and Japanese.

## Build

Install the .NET 10 SDK and [Inno Setup](https://jrsoftware.org/isdl.php)
(6.3 or later), then run from the repository root:

```powershell
./installer/Build-Installer.ps1
# For a compiler outside the standard installation directories:
./installer/Build-Installer.ps1 -InnoCompiler 'C:\Tools\Inno Setup\ISCC.exe'
```

The script reads the version from the application project, publishes to a clean
temporary directory, compiles the setup, and writes a SHA-256 checksum alongside it
in `artifacts/installer`. Do not change the stable `AppId` between releases: it
allows later installers to reuse the existing installation and uninstall entry.

The accepted Standard video runtime stays external in `video-runtime/package`,
including all four pinned DLLs and its manifest. The single-file application still
includes the .NET runtime, while the video package retains its required on-disk
layout. The build checks every video DLL hash before compiling the installer.
SBOM, notices, licenses and corresponding-source materials are installed alongside it.

## Installation and upgrades

- Exit Wallpaper Control from its tray menu before installation, including any
  portable copy. Closing the main window may only minimize it to the tray.
- A Start menu shortcut is created; a desktop shortcut is optional.
- Launching the application at the end is optional and unchecked by default.
- An existing enabled `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`
  value named `WallpaperControl` is redirected to the installed executable.
  An absent or empty entry stays disabled. New users enable autostart in the app.
- Application preferences, encrypted calendar sources, statistics, and wallpaper
  files are preserved. The installer does not delete older portable folders.
- Uninstall removes the installed files and shortcuts. It removes autostart only
  when it still matches this installation, and retains user settings and statistics.

The generated installer is unsigned unless a separate code-signing process is
configured. Windows may display a publisher or SmartScreen warning.

## Isolated installation tests

Using PowerShell 7, pass the compiler and an existing self-contained publish folder:

```powershell
./installer/Test-Installer.ps1 -InnoCompiler 'C:\Tools\Inno Setup\ISCC.exe' -PublishDir 'C:\Build\WallpaperControl'
```

The test compiles the same setup script with a unique application identity and a
test registry key in place of the Windows autostart key. It checks fresh installation,
payload hashes, shortcut creation, repeated installation, autostart migration, and
uninstallation. The application is never launched. Logs stay in the ignored artifacts
directory; the temporary installation and test registry key are removed.

## 2.8.0 local release preparation

The regular publish disables managed debug symbols for the product and referenced projects and maps repository paths to `/_/WallpaperControl`. This does not change ordinary developer Debug builds. `-SourceRevision <full-40-character-commit>` binds an archive-based build to its exact committed source in assembly metadata; record the same commit in the external artifact manifest. No private source directory belongs in a public manifest. The existing pinned runtime and license/provenance checks remain unchanged. No signing step is configured: the installer remains unsigned.

Prepared user-facing upgrade/downgrade guidance: [release notes EN/DE](../docs/release-notes-2.8.0.md). No productive installation is part of preparation.

Pass `-PreviousPublishDir <verified-2.7.0-publish>` to additionally install the real old payload under the same unique test identity, upgrade it to the new payload, and verify settings/data sentinels through upgrade and uninstall. These sentinels prove installer preservation, not application-level migration; the regression harness separately tests real legacy migration and statistics loading. The test never launches the product, changes its production identity, or accesses real user data.

The shared `Read-ReleaseVersion.ps1` requires exactly one unconditional Version and FileVersion element. Multiple unrelated PropertyGroups are supported; missing, conditional, conflicting or duplicate declarations are rejected. `Test-ReleaseVersion.ps1` checks the real product project and synthetic invalid variants. The normal builder emits an external `.manifest.json` containing the source commit (when explicitly supplied), installer hash/size and every payload hash/size. It contains relative paths only.

## 2.8.1 release preparation

Version 2.8.1 uses the same normal per-user installer identity and pinned runtime.
Build from the committed source with `-SourceRevision <full-commit>`.
`-KeepPublish` optionally retains the exact fresh payload for isolated installer
tests and hash inspection; the default still removes the temporary publish.
Use this switch only in a private build checkout. It does not install or start the
application. The version-parser regression now checks the actual 2.8.1 project;
its synthetic invalid/ambiguous-version cases are retained.

Current user-facing changes and upgrade limits: [2.8.1 release notes](../docs/release-notes-2.8.1.md).

Recovery transition build identities retain the product DLL hash in ordinary builds. Single-file publication compiles a separate branch that requires the product to be the entry assembly and the running executable to be WallpaperControl.exe, then hashes that exact file. A dotnet/testhost, absent/relative path or unreadable file cannot supply an alternative identity. Approval generation and checking use the same BuildHash property; old DLL approvals are not reinterpreted as EXE approvals. A healthy established recovery basis does not require a new transition approval.
