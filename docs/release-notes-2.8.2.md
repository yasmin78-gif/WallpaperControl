# WallpaperControl 2.8.2 – Completion-based notes and faster launchers

Windows x64 · Android Remote unchanged / unverändert **1.1.7** · 2026-12-11.

## Downloads

- [Windows x64 installer / Installer](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe)
- [SHA-256 checksums / Prüfsummen](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/SHA256SUMS.txt)
- [Release manifest / Manifest](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/RELEASE-MANIFEST.json)
- [Unchanged Android 1.1.7 APK / unveränderte APK](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk)

The installer is **unsigned**; hashes verify integrity, not publisher identity. / Der Installer ist **unsigniert**; Prüfsummen ersetzen keine Herausgebersignatur.

## English

### Notes: interval from completion

In **Repeat → Custom**, choose **Fixed dates from start date** (the existing default) or **Interval from completion**. The new option calculates the next due date from the actual completion day, including early or late completion. For example, a seven-day interval checked off on December 10 is next due December 17. Custom day/week/month/year intervals retain the selected time and local-calendar semantics. The first due date stays as configured; unfinished notes stay overdue. Completing a note hides it until the next due day. Edits and restarts retain the calculated date.

Existing fixed schedules retain their behavior. Notes using the new mode require **note-document version 5**; older applications reject this format instead of silently interpreting it as fixed recurrence. Files without the new mode keep their existing document version.

### Faster launcher actions and startup preparation

Adding programs or folders, moving entries, combining entries into folders and converting folders to/from launcher widgets now perform fewer redundant full validations. Verified origin, checkpoint and backup results are reused only within the same synchronous inspection. Each new operation and write boundary still validates freshly.

Immediate confirmed saving, full resource-inclusive backups, hashes, durable writes/readback, independent recovery checkpoints, protected migration originals, retention rules and resource leases remain intact. The launcher schema stays unchanged. No migration or resource cleanup is introduced.

An isolated 40-entry/20-backup sample reduced the median structural action from about **5.93 to 0.80 seconds** for a migrated profile, and its regular launcher startup preparation from **3.48 to 0.49 seconds**. These are synthetic component measurements, not guaranteed times or complete cold application startup. Original runs varied with system load. The existing 1.5-second desktop-composition wait before widgets remains unchanged. Debug builds additionally show non-sensitive `Startup |` phase timings in Visual Studio output.

## Deutsch

### Notizen: Intervall ab Abhaken

Unter **Wiederholung → Individuell** stehen **Feste Termine ab Startdatum** (bisheriger Standard) und **Intervall ab Abhaken** zur Wahl. Die neue Variante berechnet den nächsten Termin aus dem tatsächlichen Erledigungstag, auch bei frühem oder spätem Abhaken: sieben Tage, am 10. Dezember erledigt → 17. Dezember. Individuelle Tages-/Wochen-/Monats-/Jahresintervalle erhalten Uhrzeit und lokale Kalenderlogik. Der erste Termin bleibt das eingestellte Datum; unerledigte Notizen bleiben überfällig. Nach dem Abhaken verschwindet die Notiz bis zum nächsten Fälligkeitstag. Änderungen und Neustarts erhalten den berechneten Termin.

Feste Wiederholungen bleiben unverändert. Der neue Modus benötigt **Notiz-Dokumentversion 5**; ältere Anwendungen lehnen dieses Format ab, statt es als feste Termine fehlzuinterpretieren. Dateien ohne neuen Modus behalten ihre bisherige Dokumentversion.

### Schnellere Schnellstarter-Aktionen und Startvorbereitung

Programme/Ordner hinzufügen, Einträge verschieben, Ordner bilden und zwischen Ordner und Schnellstarter-Widget umwandeln verursachen weniger redundante vollständige Prüfungen. Geprüfte Herkunfts-, Checkpoint- und Sicherungswerte werden nur innerhalb desselben synchronen Prüfdurchlaufs wiederverwendet. Jede neue Aktion und Schreibgrenze wird weiterhin frisch geprüft.

Sofortige bestätigte Speicherung, vollständige Sicherungen einschließlich Ressourcen, Hashprüfung, dauerhaftes Schreiben/Rücklesen, unabhängige Recovery-Checkpoints, geschützte Migrationsoriginale, Aufbewahrung und Ressourcen-Leases bleiben erhalten. Schnellstarter-Schema unverändert; keine neue Migration oder Ressourcenbereinigung.

Ein isoliertes Beispiel mit 40 Einträgen und 20 Backups reduzierte den Median einer Strukturaktion im migrierten Profil von etwa **5,93 auf 0,80 Sekunden**, die reguläre Schnellstarter-Startvorbereitung von **3,48 auf 0,49 Sekunden**. Synthetische Komponentenmessungen, keine garantierten Zeiten oder vollständige Kaltstartmessung. Die Ausgangswerte schwankten mit der Systemlast. Die bestehende 1,5-Sekunden-Kompositionswartezeit vor den Widgets bleibt erhalten. Debug-Builds zeigen zusätzlich datensparsame `Startup |`-Zeitmarken in der VS-Ausgabe.

## Update, compatibility and validation / Kompatibilität und Nachweise

Exit normally through the tray before updating and keep a complete profile backup. Do not treat a downgrade as universally lossless, especially after using note-document version 5 or newer recovery checkpoints. Existing launchers, folders, resources and settings are retained by a normal update. Android stays 1.1.7; no new APK is needed.

Vor dem Update regulär über das Tray beenden und eine vollständige Profilsicherung behalten. Ein Rückwechsel ist insbesondere nach Nutzung von Notiz-Dokumentversion 5 oder neueren Recovery-Checkpoints kein allgemein verlustfreier Weg. Normales Update erhält Schnellstarter, Ordner, Ressourcen und Einstellungen. Android bleibt 1.1.7; keine neue APK erforderlich.

Completion-based notes and the launcher optimization were personally accepted. Isolated regression tests and package checks are documented in the [release report](https://github.com/yasmin78-gif/WallpaperControl/blob/master/docs/RELEASE_2_8_2_REPORT.md). A pre-existing automated multistarter custom-icon-import timeout was reproduced with unchanged original code and is disclosed there; no fully green default suite or universal hardware/DPI coverage is claimed. No real power actions, productive installation, profile migration or statistics repair was performed by the agent.
