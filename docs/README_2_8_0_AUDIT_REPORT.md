# WallpaperControl 2.8.0 – README-Bestandsprüfung und Überarbeitung

Stand: 08.12.2026. Zur persönlichen Dokumentationsfreigabe; noch nicht committed.

## 1. Umfang und Ausgangspunkt

Überarbeitet wurden ausschließlich die fünf Haupt-READMEs in Englisch, Deutsch,
Französisch, Spanisch und Japanisch sowie dieser Bericht. Grundlage ist der
veröffentlichte master-Stand `d21b63d9f651154db1f36d30dc032a9e86d2256b`.
Der separate Arbeitsbranch heißt `feature/readme-2-8-0-cleanup`.

Der Release-Tag `v2.8.0` verweist auf
`30c4f5da73302fef329fdd106aa4310cf72411f0`. Der Vergleich von Release und
Ausgangsstand zeigt keine Unterschiede an C#-Quellen, Projektdateien,
Lokalisierungsressourcen oder Installer-Dateien. Damit wurden aktuelle
Produktquellen gegen den tatsächlich veröffentlichten Stand abgeglichen,
nicht gegen lediglich geplante spätere Funktionen.

Quellen waren außerdem die fünf bisherigen READMEs, alle fünf Strings-Ressourcen,
[Changelog](../CHANGELOG.md), [Release Notes](release-notes-2.8.0.md),
[Anforderungsnachweise](QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md),
[Architekturentscheidungen](QUICKLAUNCHER_20_ARCHITECTURE.md), die darin
referenzierten Phasen-/Abnahmeunterlagen und die
[Release-Vorbereitung](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md).
Historische Berichte wurden nicht geändert oder gelöscht.

Es handelt sich um eine Dokumentationsprüfung anhand von Quellen und vorhandenen
Nachweisen. Es wurden keine neuen Produkt-Builds, Desktop-Regressionen,
Installationen oder produktiven Funktionsprüfungen durchgeführt. Die produktive
Instanz und reale Benutzerdateien wurden nicht bedient oder verändert.

## 2. Wesentliche Befunde und Korrekturen

| Befund | Ergebnis in allen fünf Sprachen |
|---|---|
| Release-Historie statt aktueller Produktbeschreibung | Historischen 2.7.0-Hauptabschnitt entfernt; weiterhin gültige Funktionen in reguläre Abschnitte übernommen. |
| Überholter Schnellstarter mit alten Grenzen | Eigenständige vollständige Beschreibung von Schnellstarter 2.0 mit Widgets, Ordnern, Minis, Multistartern, Drag & Drop und Umwandlungen. |
| Pinnzettel nur im historischen Abschnitt | Eigenständiger Widget-Abschnitt und Eintrag in der Übersicht; deutlich von Aufgaben/Remindern getrennt. |
| Installationsbeispiel mit 2.0.2 | Versionsneutrale Installationsschritte; konkrete aktuelle Downloads zentral am Anfang. |
| Video/Paketverfolgung mit historischer 2.1.0-Einleitung | Aktuelle Funktionen ohne damalige Release-Einleitung. |
| Doppelte Videomodus-Absätze unter Paketverfolgung | Entfernt; Ausblenden der beiden bildbezogenen Widgets einmal unter Video beschrieben. |
| Alte Testzahlen, Android-Fehlerhistorie, entfernte Bedienelemente, Redesign-Erzählung | Aus den Haupt-READMEs entfernt; historische Quellen bleiben zugänglich. |
| Interner PriceWatch-Offlinetestmodus | Aus Benutzerbeschreibungen entfernt. Preisverlauf und lokale SQLite-Beobachtungen bleiben dokumentiert. |
| Deutsche englische Satzteile, etwa Kalender-Styles | Übersetzt; Produktnamen und tatsächliche Designbezeichnungen bleiben erhalten. |
| Spanischer Diagnoseabschnitt mit zusätzlicher Twitch-/Ship24-Datenschutzkopie | Diagnose neu gefasst; dienstbezogener Datenschutz im gemeinsamen Datenschutzabschnitt. |
| Allgemeines Verwerfen konnte vollständiges Rückgängigmachen suggerieren | Sofort bestätigte Struktur-/Datenoperationen von verwerfbarer Darstellungsvorschau getrennt. |
| Statistikschutz nur in Release-Ergänzungen | Regulärer Statistikabschnitt beschreibt Laden vor Schreibverbrauchern, geschützte Originale, Sicherungen und Fehlerzustände. |
| Pauschale Aussagen über Passwortspeicherung/lokale Daten | Browserprofil, Dienstverbindungen, geschützte Geheimnisse und unverschlüsselte Inhaltsdaten differenziert beschrieben. |

### Präzisierte Grenzen des Schnellstarters

- Spalteneinstellung weiterhin 2–6; schmale Widgets können weniger Spalten anzeigen.
  Die alte 100-Einträge-Grenze gilt nicht für das aktive V2-Dokument; daraus folgt
  keine unbegrenzte Kapazität.
- Automatische Ordnerauflösung nur beim tatsächlichen Rückgang von zwei auf einen
  Eintrag durch Entfernung/Verschieben. Kein automatisches Auflösen leerer oder
  vorhandener einzelner Ordner beim Laden, Hinzufügen, Kopieren oder Umwandeln.
- Prozessprüfung vergleicht direkte EXE-Pfade, keine Argumente/Profilidentitäten.
  Verknüpfungen werden nicht als zuverlässig erkannte Prozesse ausgegeben;
  unbekannter Zustand führt zum Start. Überspringen ist für neue Aufträge aktiv.
- Multistarter arbeiten asynchron mit Reihenfolge, Wartezeiten, Fehlerstrategie,
  Fortschritt und Ergebnis. Gleiche laufende Sequenz wird nicht doppelt gestartet.
  Beenden/Entfernen des Besitzers beendet ausstehende Starts/Wartezeiten,
  nicht bereits gestartete Programme. Kein nicht vorhandener Abbruchknopf erfunden.
- Verschieben ohne Taste, Strg-Kopieren, Moduswechsel beim Ziehen und Esc-Abbruch
  gelten auch zwischen Widgets/Minis. Tiefe Kopien sind unabhängig; unveränderliche
  Bild-/Shortcut-Ressourcen können gemeinsam genutzt werden.
- Widgetübergreifendes Herausverschieben und Umwandeln eines laufenden Besitzers
  sind beschränkt. Keine pauschale Sperre jeder Kopieroperation behauptet.
- Umwandlungen erhalten Inhalte und relevante Darstellung, auch bei leeren und
  einzelnen Ordnern. Originalquelle wird erst nach erfolgreicher Operation entfernt.

## 3. Abgleich der Funktionsbereiche

Die Tabelle nennt maßgebliche Implementierungsstellen; sie ist keine neue
Release-Abnahme und kein Ersatz für die technischen Phasenberichte.
Pfadangaben beziehen sich auf das Repository.

| Bereich | Geprüfte Implementierungs-/Nachweisstellen | In den READMEs berücksichtigt |
|---|---|---|
| Diashow, Übergänge, Verlauf, Aussortieren | `WallpaperControl/Forms/MainForm/`, `WallpaperControl/Wallpaper/WallpaperTransitionService.cs` | Uhrzeitausrichtung, manuelles Weiterschalten, Zufall, Pause/Anheften, Effekte, Anzeigemodi, Verlauf und Rücknahme des letzten Aussortierens. |
| Video | `WallpaperControl/Wallpaper/Video/`, Installer-Runtime-Dokumentation | Lokale MP4/H.264-Dateien, libmpv/D3D11, MFPlay, Ton, Loops, sofortige Moduswahl, sichere Ersatzdarstellung und begrenzte Desktop-Wiederanbindung. |
| Besuchermodus | `VisitorModeService.cs`, `VisitorSlideshowClock.cs`, `VisitorWallpaperHandoff.cs`, `VisitorFolderCopy.cs` in `WallpaperControl/Services/` | Bild/Video/Ordner, eigene Steuerung, Wiederherstellungszustand, sicheres Kopieren, Checkpoints, Widget/Hotkey. |
| Vollbildpause | `FullscreenActivityDetector.cs`, MainForm-/WidgetManager-Integration | Alle Monitore, pausierte Aktualisierungen, zurückgestellte Updateprüfungen, fortlaufende Clipboard-/Mailüberwachung. |
| Uhr, System, Wetter | `WallpaperControl/Widgets/`, `SystemMonitorService.cs`, `WeatherService.cs` | Uhrdesigns/Datum/Sekunden; Sensoren und ausgewählte Laufwerke einschließlich 10-%-Warnschwelle; Open-Meteo und optionale Dreitagesvorhersage. |
| Kalender/Feiertage | `IcsCalendarProvider.cs`, `CalendarSourceStore.cs`, Kalenderformen/-Widget | Mehrere schreibgeschützte Quellen, Farben/Typen, wiederkehrende und mehrtägige Termine, Feiertage, Scrollen, Fehler-/Cachezustand, geschützte private URLs. |
| Web | `WallpaperControl/Widgets/WebWidgetForm.cs`, Web-Einstellungen | WebView2, Zoom/Interaktion, unabhängige Sperre, Größenänderung/Einklappen, persistentes Profil, blockierte Popups/Downloads. |
| Wallpaper-Info, Weiter, Snapping | Entsprechende Formen in `WallpaperControl/Widgets/`, `WidgetSnapEngine.cs` | Statistikzeile, Schrift-/Namensanzeige, Weiter-Stile, Kanten/Mittellinien/Abstand, Alt-Ausnahme und DPI. |
| Pakete/Amazon | `PackageTrackingService.cs`, `PackageRefreshScheduler.cs`, `AmazonLogistics.cs` | Ship24, Aktualisierungsintervalle, Quoten-/Verbindungsfehler, Zustellgruppe ab Folgetag, Benachrichtigungen, lokale Amazon-Klassifikation. |
| Twitch | `TwitchService.cs`, `TwitchApi.cs`, Token-/Avatar-/Notification-Komponenten | Geräteautorisierung, gefolgte Live-Kanäle, Zeitraster, Start-/Deduplizierungsverhalten, Profilbilder und Scrollen. |
| Aufgaben/Reminder | `WallpaperControl/Data/NotesStore.cs`, `NoteReminderService.cs`, `NoteRecurrence.cs`, zugehörige Formen | Aufgabenstatus, Wiederholungen und Datumsgrenzen, Fälligkeit, erledigte Aufgaben, Snooze, Fokus/Vollbild und lokale Sicherung. |
| Pinnzettel | `WidgetManager.PinnedNote.cs`, `PinnedNoteEntry.cs`, `PinnedNoteWidgetForm.cs`, Composer/Editor | Mehrere Nachrichten, eigene Positionen, Papier/Pin, Doppelklick, Entfernen, Enter/Shift+Enter, Textanpassung, Speicherung und Bildschirm-/DPI-Kapazität. |
| PriceWatch | `PriceWatchClient.cs`, `PriceWatchMonitor.cs`, History-/Cover-/Notification-Komponenten | Sieben Händler, Topangebote/Details, Zielpreise, 08-/20-Uhr-Prüfung, Historie 7/30/90 Tage, Filter/Chart/Keyboard, SQLite. |
| RSS/Atom | `FeedService.cs`, `FeedParser.cs`, `FeedNotifications.cs`, Widget/Verwaltung | Mehrere Feeds, kombinierte Ansicht, Bild-/Titelansichten, Zeitfilter und Benachrichtigungen. |
| Aktuelle Wiedergabe | NowPlaying-Komponenten in `WallpaperControl/Widgets/` | Windows-Sitzungen, Wiedergabesteuerung, Quellenauswahl, Cover/Fortschritt, optionale Lautstärke, verzögertes Ausblenden. |
| Zwischenablage | Clipboard-Komponenten in `WallpaperControl/Widgets/` | RAM-Text, PNG-Bilder, Mengen/Fristen, tatsächliche Standardwerte, Neustartbehalt, Löschung, Pause und Datenschutzflags. |
| E-Mail | `EmailWatcherService.cs`, `EmailRuleMatcher.cs`, `EmailInboxLauncher.cs`, State-/Credential-Komponenten | Ein IMAP-Konto, TLS/STARTTLS, Regeln, Vorschau/Benachrichtigungen, Posteingang öffnen, Lesemodus und Authentifizierungsgrenzen. |
| Launcher-Ziele, Verwaltung, Aussehen | `LauncherAppearance.cs`, Launcher-Editoren und WidgetSettingsEditor | Zieltypen, Import einschließlich Startmenü, individuelle Widgets, Titel, Aktivierung, Maße/Symbole/Spalten und D12-Speicherung. |
| Ordner/Minis/Umwandlungen | `LauncherTreeOperations.cs`, `LauncherConversions.cs`, Launcher-/Mini-Formen | Navigation/Kaskaden, Entfernen mit Inhaltserhalt, genaue Auflösungsbedingungen und bidirektionale Umwandlung. |
| Multistarter | `LauncherMultiRunner.cs`, `LauncherMultiForm.Drop.cs`, Job-Editor | Reihenfolge/Import, Wartezeiten, Parallelität, Snapshots, Fehler-/Prozessprüfung und Lebenszyklus. |
| Drag & Drop/Symbole | `LauncherDragOperations.cs`, Launcher-Formen/GlobalDrag, Ressourcen-/Icon-Komponenten | Move/Copy/Esc, tiefe Kopien, Laufzeitsperren, Vorschau, eigene Bilder und Websiteabrufe. |
| Launcher-Datensicherheit | `LauncherRepository.Recovery.cs`, `LauncherRecoveryService*.cs`, `LauncherRecoveryForm.cs`, Architektur-/07C-/07D-Nachweise | Übernahme, geschützte Originale, lokale Sicherungen, Diagnose, geprüfte Wiederherstellungspunkte und ausdrückliche Bestätigung; Downgradegrenzen. |
| Statistiken | `WallpaperControl/Data/StatisticsStorage.cs`, `WallpaperStatistics.cs`, `MainForm.Statistics.cs`, 07C.1B-Nachweise | Dashboard, Trackingzeiträume, Startreihenfolge, Backup/Originalschutz, gesperrte unsichere Schreibzugriffe und verständliche Fehler. |
| Windows/UI/Tray/Hotkeys | MainForm-Integration, `GlobalHotkeyManager.cs`, AppSettings | Feste DPI-skalierte Oberfläche, Designs/Transparenz, Tray-Ende, Autostart, einzelne primäre Instanz, Hotkeys/Fehlermeldungen, `--next` und gespeicherter Uhrzustand. |
| Updates/Benachrichtigungen/Diagnose | `UpdateService.cs`, `DesktopNotifications.cs`, `NotificationSoundPreferences.cs`, `AppLogger.cs` | GitHub-Prüfung ohne automatisches Installieren; dienstbezogene Töne, Warteschlange/Verfall; lokale Logs und sensible Exporte. |
| Android Remote 1.1.7 | Android-Projekt und Remote-Integration, bestehende Remote-Dokumentation und APK-Release | Android 12+/ARM64, deutsche Oberfläche, lokale HTTPS-Verbindung, Adapterwahl, Pairing/Rechte/TLS-Pinning, Widgets und Offlinezustände. |
| Installation/Runtime/Lizenz | `installer/WallpaperControl.iss`, `installer/README.md`, Projektdateien, `LICENSE`, veröffentlichte Assets | Per-user x64, Windows-Minimum vs. getestetes System, .NET 10 enthalten, WebView2 separat, native Video-Runtime, Upgrade/Uninstall und GPL-3.0-only. |

## 4. Datenschutzkorrekturen

- PriceWatch wird nicht als direkte Abfrage aller sieben Händler dargestellt:
  Desktopanfragen gehen authentifiziert an `https://api.nightmahr.de/`.
  Der Client akzeptiert die Antwortquelle `IsThereAnyDeal` und keine Fixture-Antwort.
  Suchbegriffe, Spielkennungen und Händler-/Historienauswahl sowie Bildabrufe und
  lokale Beobachtungen werden benannt.
- Feed-/Bildhosts, Open-Meteo, ICS-Quellen, Twitch, Ship24, GitHub und automatische
  Website-Symbole sind als optionale Netzwerkverbindungen aufgeführt.
- Amazon-Logistics-Erkennung ist lokal; Live-Details im Browser kontaktieren Amazon.
- WebView2 hat ein persistentes Browserprofil. Die alte Zusicherung, es würden
  keine Websitepasswörter gespeichert, ist entfernt. Ein eigener Passworttresor
  wird nicht implementiert; daraus folgt keine Abwesenheit von Browser-Zugangsdaten.
- Clipboard-Text ist flüchtig, Bilder sind lokale Dateien. Die aktivierten
  Standardwerte für Bildaufnahme/Neustartbehalt, 20 Bilder und 24 Stunden werden
  ausdrücklich genannt. Keine zuverlässige Passworterkennung versprochen.
- Windows-Benutzerschutz/DPAPI gilt für die entsprechenden Geheimnisse, nicht
  pauschal für alle Inhalte, Ziele, Pinnzettel, Statistiken oder Backups.
- IMAP ist lesend, ohne lokales Mailarchiv; Regel-/Synchronisationszustand wird
  dennoch gespeichert. Androids lokaler Server ist standardmäßig deaktiviert;
  Pairing, Gerätegeheimnisse und Netzverantwortung sind beschrieben.
- Logs enthalten nicht nur Fehler. Pfade/technischer Zustand in Logs oder
  Diagnoseexporten können sensibel sein; vor Weitergabe prüfen.

## 5. Aufbau und ausgelagerte Informationen

Alle Sprachen verwenden Produktvorstellung plus dieselben 19 Hauptabschnitte
entsprechend der gewünschten 20-Punkte-Struktur. Website und aktuelle Downloads
stehen vorn. Ein gemeinsames Inhaltsverzeichnis führt zu stabilen expliziten
ASCII-Ankern; eine kompakte Übersicht verlinkt alle 18 Widget-/Besuchermodusbereiche.
Schnellstarter und Android besitzen eigene Hauptabschnitte.

Ausführliche interne Testzahlen, Aktivierungsprotokolle, Architektur und
Installer-Bauanleitungen werden nicht im Benutzertext wiederholt. Stattdessen
führen Links zu vorhandenen Anforderungen, Architektur, Release-Prüfung,
Testanleitung und Installer-Dokumentation. Es wurden hierfür keine historischen
Dateien umgeschrieben oder neue Produktverträge geschaffen.

| Datei | Vorher | Nachher | Differenz |
|---|---:|---:|---:|
| README.md | 952 | 786 | -166 |
| README.de.md | 993 | 808 | -185 |
| README.fr.md | 996 | 805 | -191 |
| README.es.md | 976 | 795 | -181 |
| README.ja.md | 813 | 717 | -96 |

Gezählt wurden logische Textzeilen einschließlich Leerzeilen. Kürzung war kein
Zielwert; die aktuelle Funktionsbeschreibung hat Vorrang.

## 6. Dokumentationsprüfungen

- Alle fünf Sprachen vollständig bearbeitet: gleiche Reihenfolge von
  Hauptabschnitten, dieselben 41 expliziten Anker und gleich aufgebaute
  Download-/Widget-/Dokumentationsverweise. Neue Launcher-, Pinnzettel-, Statistik-,
  Recovery-, Datenschutz- und Installationstexte sind in allen Sprachen vorhanden.
- Widgettitel und zentrale Bedienbegriffe wurden gegen die jeweiligen
  `Strings*.resx` abgeglichen, unter anderem Speichern/Verwerfen und Pinnzettel.
  Beispielsweise heißt das deutsche Weiterschaltwidget in der UI **Weiter**.
  Designnamen, Protokolle und Produktnamen bleiben absichtlich unverändert.
- Inhaltliche Gegenprüfung nach Funktionsbereich; keine Gleichsetzung einer
  maschinellen Strukturkontrolle mit einer unabhängigen muttersprachlichen Abnahme.
- Je Datei 65 Markdown-Verweise geprüft: explizite Abschnittsanker und relative
  Dateiziele vorhanden. Keine doppelten expliziten IDs, unaufgelösten Platzhalter
  oder unausgeglichenen Codeblöcke. Überschriften-/Tabellenstruktur kontrolliert.
- Keine identischen längeren Textabsätze innerhalb einer README; die bekannten
  semantischen Video-Dubletten wurden zusätzlich manuell beseitigt. Kurze
  Übersichten und Datenschutzbezüge bleiben absichtlich als Verweise erhalten.
- Kein alter Windows-Downloadlink, 2.0.2-Installationsname, historischer
  2.6.1-/2.7.0-Testzähler oder interner Offlinetestmodus in den Haupt-READMEs.
  Einzige alte Release-Downloadbasis ist die ausdrücklich unveränderte Android-APK.
- Anonyme GitHub-API-Abfragen für `v2.8.0` und `v2.7.0`: Assetnamen und
  Downloadziele vorhanden. Die sechs externen Linkziele aller READMEs
  (Website, Release, Windows-Installer, Android-APK, Prüfsummen, Manifest)
  liefern bei erneuter HTTP-HEAD-Prüfung jeweils **200**.
- Das Windows-Asset heißt `WallpaperControl-2.8.0-Setup-x64.exe`;
  `SHA256SUMS.txt` und `RELEASE-MANIFEST.json` sind die veröffentlichten Namen.
  Release Notes verlinken auf die vorhandene Repository-Datei.
- Unsignierter Installer in allen fünf Sprachen deutlich gekennzeichnet;
  Integritätsprüfung nicht mit Herausgebersignatur gleichgesetzt.
- `git diff --check` ohne Befund; ausschließlich die sechs genannten
  Dokumentationsdateien geändert beziehungsweise neu hinzugefügt.

Private Ausgangskopien und maschinelle Einzelbelege bleiben außerhalb Git.
Es wurden keine Zugangsdaten, Aktivierungsdateien oder Benutzerbestände übernommen.

## 7. Verbleibende Grenzen und Unklarheiten

- Ein Dokumentationsaudit ist keine erneute Laufzeit-, Hardware-, Monitor-,
  DPI-, Stromausfall- oder Installerabnahme. Windows 11 ist nachgewiesen;
  das Installer-Minimum Windows 10 1809 wird nicht als persönlich getestet verkauft.
- Externe Dienste/Händler können Erreichbarkeit und Inhalt ändern. Der Desktopcode
  belegt PriceWatch-Ziel und Antwortvertrag, nicht unabhängig die vollständige
  serverseitige Verarbeitungskette des Dienstes. Keine Live-Preisabnahme behauptet.
- Die Website war per anonymem GET/HEAD erreichbar; die gelieferte SPA-Einstiegsseite
  ist kein Nachweis einer vollständigen visuell geprüften Website.
- Sprachtexte wurden redaktionell und anhand gleicher Funktionsstruktur geprüft;
  eine zusätzliche unabhängige muttersprachliche Begutachtung ist nicht erfolgt.
- Historisch verlorene Statistiken werden nicht rekonstruiert. Backups/Assistent
  garantieren weder universelle Wiederherstellung noch verlustfreie Downgrades.

## 8. Git-Status und Haltepunkt

Branch: `feature/readme-2-8-0-cleanup`; HEAD weiterhin
`d21b63d9f651154db1f36d30dc032a9e86d2256b`.

Geänderte, nicht gestagte Dateien: `README.md`, `README.de.md`, `README.fr.md`,
`README.es.md`, `README.ja.md`. Neuer, nicht gestagter Bericht:
`docs/README_2_8_0_AUDIT_REPORT.md`.

Kein Commit, Merge, Rebase oder Push. Release-Tag, Assets, Programmversion,
Anwendungscode, Installer, Website und produktive Installation bleiben unverändert.
Die Dokumentation liegt zur persönlichen Freigabe vor; Übernahme nach master und
Veröffentlichung erfolgen erst nach dieser Freigabe.
