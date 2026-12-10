# WallpaperControl 2.8.1 – Power-Widget and animated folder minis

Windows x64 · Android Remote unchanged / unverändert **1.1.7** · 2026-12-10.

## Downloads

- [Windows x64 installer / Installer](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/WallpaperControl-2.8.1-Setup-x64.exe)
- [SHA-256 checksums / Prüfsummen](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/SHA256SUMS.txt)
- [Release manifest / Manifest](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/RELEASE-MANIFEST.json)
- [Unchanged Android 1.1.7 APK / unveränderte APK](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk)

The Windows installer is **unsigned**. Checksums verify integrity, not publisher
identity. / Der Windows-Installer ist **unsigniert**. Prüfsummen ersetzen keine
Herausgebersignatur.

## English

### Power-Widget

- Add independent desktop buttons for **Shut down, Sleep, Hibernate, Restart,
  Lock computer and Sign out**. Add, duplicate, activate/deactivate and remove
  instances; each has its own title, position/lock, sizes, colors, style and
  background opacity including 0%.
- Live preview uses Save/Discard. Configuration and dragging never execute actions.
  Confirmation is on by default, names the action and defaults to Cancel. A shared
  guard prevents repeated execution across instances.
- Windows availability, rights and policies are checked. Hibernate is not enabled
  automatically; unsupported actions are not replaced with another action.
  Shutdown/restart/sign-out do not force other programs to close.
- Readable empty management state, adaptive preview height, consistent button
  styling, fully monitor-bounded confirmation/error dialogs and corrected restart
  icon. With captions hidden, the localized tooltip identifies the real action even
  while another app is active; visible captions suppress redundant tooltips.

### Animated folder minis and fixes

- Minis grow out of their owning folder icon and return there, with an approximately
  180-ms zoom/fade and soft funnel effect, including nested minis.
- Folder switches finish closing first, then open the last selected target.
  Esc/outside clicks cancel queued openings. Hover-open during drag & drop remains
  immediate; Windows menu-animation preferences are respected.
- Fixed opening with the main window active: animation surfaces retain foreground
  focus correctly. Deliberate window switches still dismiss the mini as intended.
- Windows restart/shutdown/sign-out no longer enters the ordinary asynchronous
  tray-close flow that could veto session termination. Cancellation keeps the app
  alive; confirmed session end saves window position/statistics and drains
  launcher/media work without applying unsaved settings or blocking on statistics
  dialogs. Other applications can still block shutdown.
- All five READMEs now consistently describe current features, privacy, installation
  and recovery, with obsolete/repeated history removed.

### Upgrade and known limits

Exit every copy through **Tray → Exit** before installing; X may only hide it.
Keep a full profile backup. Installation remains per-user with .NET 10 and the
pinned external video runtime included. WebView2 is a separate prerequisite.
Existing settings/statistics and the stable installer identity are retained.
An enabled autostart entry is redirected; absent/empty autostart stays disabled.
No new launcher schema or remigration is introduced by this release. Older
versions may not represent new widget settings; a downgrade is not generally
lossless. Previously lost statistics are not reconstructed. Android remains 1.1.7;
no new APK or pairing change is required.

Isolated checks and prior personal acceptances are distinct evidence: Power-Widget
and animation behavior were personally accepted. Real shutdown/power operations
were not triggered by automated tests; no new personal Windows-restart acceptance,
universal hardware/DPI coverage or physical power-loss guarantee is claimed.
The complete default regression suite was not run. See
[release validation](https://github.com/yasmin78-gif/WallpaperControl/blob/master/docs/RELEASE_2_8_1_REPORT.md).

## Deutsch

### Power-Widget

- Unabhängige Desktop-Schaltflächen für **Herunterfahren, Energie sparen,
  Ruhezustand, Neustart, Computer sperren und Abmelden**. Instanzen hinzufügen,
  duplizieren, aktivieren/deaktivieren und löschen; eigene Titel, Position/Fixierung,
  Größen, Farben, Stile und Hintergrunddeckkraft einschließlich 0 %.
- Live-Vorschau mit Speichern/Verwerfen; Konfiguration und Ziehen führen keine
  Aktion aus. Standardmäßig aktive Sicherheitsabfrage mit Aktionsnamen und
  Abbrechen als Vorgabe. Eine gemeinsame Sperre verhindert Mehrfachausführungen.
- Verfügbarkeit, Rechte und Windows-Richtlinien werden geprüft. Ruhezustand wird
  nicht automatisch aktiviert, fehlende Aktionen werden nicht ersetzt.
  Herunterfahren/Neustart/Abmelden erzwingen kein Beenden anderer Programme.
- Lesbarer leerer Verwaltungsbereich, passende Vorschauhöhe, einheitliche
  Knopfdarstellung, vollständig im Monitorarbeitsbereich liegende Sicherheits-/
  Fehlerdialoge und korrigiertes Neustart-Symbol. Bei verborgenem Titel nennt ein
  lokalisierter Tooltip die tatsächliche Aktion, auch bei inaktivem Widget;
  bei sichtbarem Titel entfällt der zusätzliche Tooltip.

### Animierte Ordner-Minis und Fehlerkorrekturen

- Minis wachsen aus ihrem jeweiligen Ordnersymbol und kehren dorthin zurück:
  ungefähr 180 ms mit Zoom, Ein-/Ausblenden und weichem Trichtereffekt, auch bei
  verschachtelten Minis.
- Beim Ordnerwechsel erst vollständig schließen, dann das zuletzt gewählte Ziel
  öffnen. Esc/Außenklick brechen vorgemerkte Öffnungen ab. Aufklappen während
  Drag & Drop bleibt unmittelbar; die Windows-Menüanimationseinstellung wird beachtet.
- Öffnen bei aktivem Hauptfenster korrigiert: Animationsflächen erhalten den Fokus
  korrekt. Bewusste Fensterwechsel schließen Minis weiterhin wie vorgesehen.
- Windows-Neustart/Herunterfahren/Abmelden durchlaufen nicht mehr den gewöhnlichen
  asynchronen Tray-Schließpfad mit unbeabsichtigtem Veto. Bei Abbruch läuft die App
  weiter; bestätigtes Sitzungsende sichert Fensterposition/Statistik und beendet
  Launcher-/Medienarbeit, ohne offene Einstellungsentwürfe zu übernehmen oder durch
  Statistikdialoge zu blockieren. Andere Programme können weiterhin den Vorgang stoppen.
- Alle fünf READMEs beschreiben Funktionen, Datenschutz, Installation und
  Wiederherstellung konsistent; veraltete und doppelte Historie wurde entfernt.

### Upgrade und bekannte Grenzen

Vor Installation alle Instanzen über **Tray → Beenden** schließen; X kann nur
ausblenden. Vollständige Profilsicherung behalten. Installation weiterhin für den
aktuellen Benutzer mit .NET 10 und festgelegter externer Video-Runtime; WebView2
bleibt eine separate Voraussetzung. Einstellungen/Statistik und stabile
Installer-Identität bleiben erhalten. Aktivierter Autostart wird umgeleitet,
fehlender/leerer bleibt deaktiviert. Dieser Release führt kein neues
Schnellstarter-Schema und keine erneute Migration ein. Ältere Versionen können neue
Widget-Einstellungen nicht allgemein erhalten; ein Downgrade ist nicht verlustfrei
garantiert. Historisch verlorene Statistiken werden nicht rekonstruiert. Android
bleibt 1.1.7; keine neue APK oder Änderung der Kopplung erforderlich.

Isolierte Prüfungen und persönliche Abnahmen bleiben getrennte Nachweise:
Power-Widget und Animationen wurden persönlich freigegeben. Automatisierte Tests
führten keine realen Energie-/Sitzungsaktionen aus. Keine neue persönliche
Windows-Neustartabnahme, universelle Hardware-/DPI-Abdeckung oder physische
Stromausfallsicherheit behauptet. Keine vollständige Default-Regressionssuite.
Siehe [Release-Prüfbericht](https://github.com/yasmin78-gif/WallpaperControl/blob/master/docs/RELEASE_2_8_1_REPORT.md).
