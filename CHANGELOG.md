# Changelog

## 2.8.2 — 2026-12-11

[GitHub release / GitHub-Release](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.2).

### Added / Neu

- Notes: custom **Interval from completion** recurrence calculates the next due date from the actual completion day, retaining time and day/week/month/year interval. Fixed schedules remain the default. New-mode notes use document version 5 with explicit rejection by older readers.
- Notizen: **Intervall ab Abhaken** berechnet den nächsten Termin aus dem tatsächlichen Erledigungstag; Uhrzeit und Tages-/Wochen-/Monats-/Jahresintervall bleiben erhalten. Feste Termine bleiben Standard. Neuer Modus mit Notiz-Dokumentversion 5 und ausdrücklicher Ablehnung durch ältere Leser.

### Improved / Verbessert

- Faster launcher adding, moving, folder creation and bidirectional folder/widget conversion, plus faster regular startup preparation, by reusing fully verified evidence inside a single inspection. Full backups, integrity/durability checks, independent recovery checkpoints and fresh validation at operation/write boundaries remain. Launcher schema unchanged.
- Schnellere Schnellstarter-Strukturaktionen und reguläre Startvorbereitung durch Wiederverwendung vollständig geprüfter Belege innerhalb eines Prüfdurchlaufs. Vollständige Sicherungen, Integritäts-/Dauerhaftigkeitsprüfungen, unabhängige Recovery-Checkpoints und frische Prüfung je Aktion/Schreibgrenze bleiben erhalten. Schnellstarter-Schema unverändert.
- Debug-only startup phase timings in Visual Studio output; all five READMEs and download links updated.
- Startzeitmarken ausschließlich im Debug-Ausgabefenster; alle fünf READMEs und Downloadlinks aktualisiert.

Android remains / bleibt **1.1.7**. Installer unsigned / unsigniert. Keep a complete backup before updating or downgrading / vor Update oder Rückwechsel vollständig sichern. [Release notes EN/DE](docs/release-notes-2.8.2.md).

## 2.8.1 — 2026-12-10

[GitHub release / GitHub-Release](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.1).

### Added / Neu

- **Power-Widget:** independent desktop buttons for shutdown, sleep, hibernate,
  restart, lock and sign-out. Per-instance appearance, title, size, transparency,
  position/lock, activation, duplication and removal; Save/Discard preview,
  default confirmation, availability checks and shared repeat-click protection.
- **Animated folder minis:** about 180 ms from the owning folder icon to the mini
  and back, including nested levels, with zoom/fade and a soft funnel effect.
- **Power-Widget:** unabhängige Desktop-Schaltflächen für Herunterfahren, Energie
  sparen, Ruhezustand, Neustart, Sperren und Abmelden. Eigene Darstellung, Titel,
  Größe, Transparenz, Position/Fixierung, Aktivierung, Duplizieren und Löschen;
  Vorschau mit Speichern/Verwerfen, standardmäßige Bestätigung, Verfügbarkeitsprüfung
  und gemeinsame Mehrfachklicksperre.
- **Animierte Ordner-Minis:** etwa 180 ms vom eigenen Ordnersymbol zum Mini und
  zurück, auch verschachtelt, mit Zoom, Ein-/Ausblenden und weichem Trichtereffekt.

### Fixed / Behoben

- Folder switches finish closing before the last selected target opens. Esc and
  outside clicks cancel queued openings. Fixed immediate dismissal with the main
  window active; animations preserve focus without undoing deliberate switches.
- Windows restart/shutdown/sign-out no longer enters the ordinary asynchronous
  close-to-tray flow and unintentionally vetoes session termination. Cancellation
  leaves the app running; confirmed termination saves/drains existing state without
  applying unsaved settings or showing blocking statistics dialogs.
- Power-Widget: readable empty management state, adaptive preview height,
  monitor-bounded confirmation/error dialogs, action tooltips only without a visible
  title (also while inactive), and corrected restart icon.
- Ordnerwechsel schließen erst vollständig und öffnen danach das letzte Ziel.
  Esc/Außenklick brechen vorgemerkte Öffnungen ab. Sofortiges Schließen bei aktivem
  Hauptfenster behoben; bewusste Fokuswechsel bleiben erhalten.
- Windows-Neustart/Herunterfahren/Abmelden durchlaufen nicht mehr den gewöhnlichen
  asynchronen Tray-Schließpfad mit unbeabsichtigtem Veto. Bei Abbruch läuft die App
  weiter; bestätigtes Sitzungsende sichert/beendet den Bestand ohne Übernahme offener
  Einstellungsentwürfe oder blockierende Statistikdialoge.
- Power-Widget: lesbarer leerer Verwaltungsbereich, passende Vorschauhöhe,
  bildschirmbegrenzte Sicherheits-/Fehlerdialoge, Aktions-Tooltips nur bei verborgenem
  Titel (auch inaktiv) und korrigiertes Neustart-Symbol.

### Documentation / Dokumentation

All five READMEs reorganized and updated: current features/downloads, privacy,
installation, statistics/recovery and removal of outdated/repeated release history.
Alle fünf READMEs neu gegliedert und aktualisiert: aktuelle Funktionen/Downloads,
Datenschutz, Installation, Statistik/Wiederherstellung; veraltete/doppelte Historie entfernt.

Android remains / bleibt **1.1.7**. The Windows installer is unsigned / Windows-Installer
unsigniert. [Full release notes EN/DE](docs/release-notes-2.8.1.md).

## 2.8.0 — 2026-12-08

[Published GitHub release / veröffentlichter GitHub-Release](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0).

### Added / Neu

Quick Launcher 2.0: independent widgets, individual titles/appearance, folders and nested mini launchers, multistarters with delays, cross-widget move and Ctrl-copy with Esc cancellation, and bidirectional folder/widget conversion. Protected legacy takeover, backups and recovery assistant.

Schnellstarter 2.0: unabhängige Widgets, eigene Titel/Darstellung, Ordner und verschachtelte Minis, Multistarter mit Wartezeiten, widgetübergreifendes Verschieben/Strg-Kopieren mit Esc-Abbruch sowie bidirektionale Ordner-/Widget-Umwandlung. Geschützte Altbestandsübernahme, Sicherungen und Wiederherstellungsassistent.

### Fixed / Behoben

Statistics are loaded before startup consumers can save. Existing counts and tracking dates are retained; previously lost history is not reconstructed.

Statistiken werden vor schreibenden Startverbrauchern geladen. Vorhandene Zähler und Tracking-Anfänge bleiben erhalten; bereits verlorene Historie wird nicht rekonstruiert.

Android remains / bleibt **1.1.7**. [Full release notes EN/DE](docs/release-notes-2.8.0.md).

## Earlier releases / Frühere Veröffentlichungen

[2.7.0](docs/release-notes-2.7.0.md) · [2.6.1](docs/release-notes-2.6.1.md) · [2.5.0](docs/release-notes-2.5.0.md) · [2.4.0](docs/release-notes-2.4.0.md). Existing README feature sections and historical evidence are retained.
