# WallpaperControl 2.8.0 — prepared release notes / vorbereitete Release Notes

Status: local release preparation completed; D2-B01/D2-B02 corrected and verified. No release tag, upload or publication without separate approval. [Current report](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md).

## English

- Create multiple independent launcher widgets with their own titles, positions, sizes and appearance. Hide a title or choose icons only / icons with names.
- Organize programs, Windows shortcuts, files, folders and HTTP/HTTPS websites in folders and subfolders. Mini launchers open as a connected navigation cascade.
- Create multistarters with ordered launch jobs, individual delays, optional executable arguments and working directories. Already-running programs are skipped by default for new jobs; unknown status still starts the target.
- Drag entries within a launcher, through its minis or between independent widgets: drag to move, **Ctrl+drag** to copy, **Esc** to cancel. Change Ctrl during the drag; folders and multistarters are copied in full.
- Turn a folder into an independent widget, or move a widget into another launcher as a folder.
- Existing launcher configurations are taken over through the built-in upgrade flow, with protected originals, backups and a recovery assistant. Review and confirm the migration when requested; uncertain data is protected instead of silently discarded.
- **Important fix:** statistics are loaded before startup consumers can save them. Existing statistics and tracking start dates are preserved; previously lost history is **not** reconstructed.

**Before upgrading:** exit from the tray and keep a complete backup of your profile. An older application cannot safely represent new folders, multistarters, widgets or recovery checkpoints; launching 2.7.0 is not a lossless downgrade. Restore a matching full backup only through a separately planned return procedure. Android Remote remains **1.1.7**; no Android update is required.

Version 2.8.0 is locally prepared, not published yet. The 2.7.0 links below remain the previous public downloads until publication.

### Installation, compatibility and integrity

Windows x64, Windows 10 version 1809 or newer. The existing per-user, self-contained Inno Setup installer includes the .NET runtime and the pinned external video runtime. Exit all copies through the tray before installing. The stable installer identity is retained. An enabled autostart entry is redirected to the installed application; an absent/empty entry stays disabled. Uninstall retains user settings and statistics and removes autostart only if it still belongs to this installation.

No new Android APK is built or versioned. The existing Android 1.1.7 APK and pairing remain independent. Other desktop widgets, pinned notes, wallpaper/video and Visitor Mode features remain available.

The Windows installer is unsigned unless separately signed later; do not infer a publisher signature from checksums. The local release manifest and SHA-256 files identify the exact prepared artifacts and their source commit. Publication requires a separate approval.

### Validation and known limits

See the final local [integration report](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) and [release-preparation report](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md) for actual builds, regression counts, packaging/upgrade evidence and gaps. Native OLE automation did not pass; native drag and drop was personally accepted. No universal hardware/DPI coverage, abrupt VM-restart proof or physical power-loss guarantee is claimed. Historical statistics recovery is deferred and is not included in this release.

## Deutsch

- Mehrere unabhängige Schnellstarter mit eigenen Titeln, Positionen, Größen und Darstellungen. Titel bei Bedarf ausblenden; nur Symbole oder Symbole mit Namen anzeigen.
- Programme, Windows-Verknüpfungen, Dateien, Ordner und HTTP-/HTTPS-Websites in Ordnern und Unterordnern organisieren. Mini-Schnellstarter öffnen sich als zusammenhängende Navigationskaskade.
- Multistarter führen mehrere Startaufträge geordnet mit individuellen Wartezeiten aus. Direkte Programme unterstützen Argumente und Arbeitsverzeichnis. Bei neuen Aufträgen ist „Bereits laufendes Programm überspringen“ standardmäßig aktiv; bei unbekanntem Zustand wird gestartet.
- Einträge innerhalb eines Schnellstarters, zwischen seinen Minis und zwischen unabhängigen Widgets ziehen: ohne Taste verschieben, mit **Strg** kopieren, mit **Esc** abbrechen. Strg kann während des Ziehens geändert werden. Ordner und Multistarter werden vollständig kopiert.
- Ordner als eigenständige Widgets auslagern oder Widgets als Ordner in einen anderen Schnellstarter verschieben.
- Bestehende Schnellstarter werden über den integrierten Übernahmeablauf erhalten. Geschützte Originale, Sicherungen und ein Wiederherstellungsassistent verbessern die Datensicherheit; eine angeforderte Übernahme bitte prüfen und bestätigen. Unklare Bestände werden nicht still verworfen.
- **Wichtige Fehlerkorrektur:** Statistiken werden vor den schreibenden Startverbrauchern geladen. Vorhandene Statistiken und Tracking-Anfänge bleiben erhalten; bereits verlorene Historie wird **nicht** rekonstruiert.

**Vor dem Upgrade:** über das Tray beenden und eine vollständige Profilsicherung behalten. Alte Programmstände können neue Ordner, Multistarter, Widgets und Recovery-Checkpoints nicht verlustfrei abbilden. Ein Start von 2.7.0 ist kein sicherer Downgrade; ein Rückwechsel benötigt eine passende vollständige Sicherung und einen gesonderten Ablauf. Android Remote bleibt **1.1.7**; kein Android-Update erforderlich.

Version 2.8.0 ist lokal vorbereitet und noch nicht veröffentlicht. Die folgenden 2.7.0-Links bleiben bis zur Veröffentlichung die bisherigen öffentlichen Downloads.

### Installation, Kompatibilität und Integrität

Windows x64, Windows 10 ab Version 1809. Der bestehende benutzerbezogene Inno-Setup-Installer enthält .NET sowie die festgelegte externe Video-Laufzeit. Vor dem Installieren alle Instanzen über das Tray beenden. Die stabile Installer-Identität bleibt erhalten. Ein aktivierter Autostarteintrag wird auf die installierte Anwendung umgestellt; ein fehlender/leerer Eintrag bleibt deaktiviert. Die Deinstallation erhält Einstellungen und Statistiken und entfernt nur den noch zu dieser Installation gehörenden Autostart.

Android bleibt bei 1.1.7, ohne neuen APK-Build oder Änderung der Kopplung. Andere Widgets einschließlich Pinnzetteln sowie Wallpaper-/Video- und Besuchermodusfunktionen bleiben verfügbar.

Der Windows-Installer ist ohne gesonderte spätere Signierung unsigniert. Prüfsummen sind keine Herausgebersignatur. Manifest und SHA-256-Dateien ordnen die lokalen Artefakte eindeutig dem Quellcommit zu. Eine Veröffentlichung erfordert eine separate Freigabe.

### Prüfungen und Grenzen

Die tatsächlichen Ergebnisse und Lücken stehen im [Integrationsbericht](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) und [Release-Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md). Native OLE-Automation nicht bestanden, native Drag-&-Drop-Praxis persönlich abgenommen. Keine universelle Hardware-/DPI-Abdeckung, kein abrupter VM-Neustartnachweis und keine physische Stromausfallsicherheitsgarantie. Historische Statistikrettung ist zurückgestellt und nicht Bestandteil dieses Releases.
