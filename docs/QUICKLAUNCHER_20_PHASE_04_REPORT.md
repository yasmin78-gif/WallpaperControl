# Phase 04A/B/C – gemeinsamer Abschlussbericht

Historischer Implementierungsabschluss, 06.12.2026: **Ausschließlich isoliert umgesetzt, zum damaligen Zeitpunkt persönliche Freigabe offen.** Kein produktiver Wechsel und keine produktive Funktionsabnahme dieses Standes. Aktueller Folgestand: isolierte Umsetzung und Vorschauen freigegeben, Implementierung als `4328dc1` gesichert. Kandidat und private Sicherung vorbereitet; gesonderte Wechsel-Freigabe und produktive Funktionsabnahme offen. Siehe [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md).

## Ausgangsbasis und Git

Der Benutzer hat Phase 03F mit 8/8 persönlichen Prüfpunkten und damit Phase 03 vollständig abgenommen. Die Implementierungscommits `d0ad147`, `be3b8a0`, `dfc03cd` und `fd5d099` wurden auf Vollständigkeit und Abstammung geprüft. Zugehöriger Abschlussbericht und aktive Statusdokumentation wurden auf `feature/quicklauncher-20-phase-03` separat als `23f1ae4` gesichert. Danach war der Git-Status sauber; von diesem Stand wurde `feature/quicklauncher-20-phase-04` erstellt.

HEAD bleibt `23f1ae4`. Die gesamte Phase-04-Implementierung einschließlich Tests, Dokumentation und synthetischer Vorschauen ist **uncommittet und unstaged**; der Index ist leer. Kein Merge, Rebase oder Push. Historische Vorschauen, die bestehende Prüfgruppen neu erzeugt hatten, wurden auf ihren versionierten Stand zurückgesetzt. Private Daten und Aktivierungsdateien gehören nicht zum Diff.

## Funktionen und Bedienung – 04A

„Neu → Multistarter“ ist im Hauptwidget und in beliebig tiefen Minis aktiv. Eigener Typ und automatische Symbolvorschau aus bis zu vier Aufträgen unterscheiden ihn von Einzelstarter und Launcher-Ordner. Ein eigenes Symbol ist optional. Bearbeiten, Duplizieren und namensbezogen bestätigtes Löschen verwenden die zentralen Operationen. Die bestehenden Verschiebe-, Reihenfolge-, Unterbaumkopier- und gezielten Ordnerauflösungsoperationen unterstützen Multistarter innerhalb derselben Widget-Familie.

Der eigene Editor bietet Name, automatische/eigene Symbolvorschau, Aufträge hinzufügen/bearbeiten/duplizieren/entfernen, Hoch/Runter und internes Drag & Drop. Eine fremde Drag-Sitzung wird nicht übernommen. Ein separater Auftragsdialog bietet Name, wiederverwendeten Zieleditor, Wartezeit und optionales Überspringen direkter Programme. Die fünf Zieltypen Programm, Datei, Dateisystemordner, Website und Shell-Verknüpfung sind unterstützt. Launcher-Ordner und rekursive Multistarter werden nicht als Aufträge angeboten.

Argumente und Arbeitsverzeichnis sind nur für geeignete direkte Programmziele verfügbar; auch ein in Anführungszeichen eingegebener EXE-Pfad wird erkannt. Shell-Verknüpfungen behalten ihre eingebetteten Werte. Continue ist Standard, Abort optional. Speichern bestätigt den gesamten Entwurf atomar; Abbrechen verändert den bestätigten Bestand nicht. Ein leerer Multistarter wird nicht gespeichert oder ausgeführt.

Alle eigenen, untergeordneten und nativen Auswahldialoge verwenden den vorhandenen LauncherDialogs-Service. Design, Tastaturbedienung sowie deutsche und englische Texte sind integriert. Der Ressourcenschutz bleibt während asynchroner Symbolimporte aktiv; Speichern ist bis zum Importabschluss gesperrt.

## Ausführung und Rückmeldungen – 04B

Der zentrale `LauncherMultiRunner` erhält eine tiefe Laufkopie des bestätigten Multistarters. Der ID-Guard wird vor dem ersten Await gesetzt. Wiederholte Klicks starten keinen zweiten Lauf derselben ID; andere Multistarter laufen unabhängig. Änderungen gelten erst im nächsten Lauf. Der Produktionsadapter führt den nativen Start auf einem eigenen STA-Hintergrundthread aus, nicht auf dem UI-Thread.

D07: Nach jedem nicht abschließenden Auftrag wird dessen Wartezeit berücksichtigt, auch nach Skip und fortsetzbarem Fehler. Nach dem letzten Auftrag gibt es keine Wartezeit. Continue führt nach Fehlern fort; Abort beendet die verbleibende Folge. Die UI bleibt bedienbar.

D08: Das Entfernen des besitzenden Widgets und das reguläre Beenden der Anwendung brechen ausstehende Aufträge und Wartezeiten ab. Bereits gestartete Programme werden nicht beendet. Der Runner ist unabhängig von Mini-Fenstern; ein Start aus einem Mini schließt die ganze Familie, der Lauf bleibt aktiv.

Ein kompaktes Badge am betroffenen Eintrag zeigt den Laufzustand und Fortschritt. Tooltip und abrufbare Ergebnisübersicht fassen gestartete, übersprungene, fehlgeschlagene und nicht ausgeführte Aufträge zusammen. Fehler-/Skip-Hinweise erscheinen nur an der besitzenden Widget-Familie und einmal je Abschluss. Erfolgreiche Läufe erzeugen keine modale Abschlussmeldung. Ergebnisse enthalten sichere Fehlerkategorien und Auftragsnamen, keine Zielpfade, Argumente oder ungefilterten Exceptions. Laufstatus erzeugt keine Persistenztransaktionen.

## Prozessprüfung – 04C

`LauncherProcessProbe` liefert Running, NotRunning oder Unknown. Bei direkten EXE-Zielen wird der tatsächliche ausführbare Prozesspfad normalisiert und verglichen. Der Name grenzt lediglich Kandidaten ein; ein Name allein reicht nie zum Überspringen. Ein gleichnamiger Prozess an anderem Pfad ist kein Treffer. Nicht lesbare Prozessinformationen werden Unknown; ein nachgewiesener Pfadtreffer bleibt Running. Probe-Fehler unterdrücken den Start nicht.

Nur Running überspringt einen entsprechend konfigurierten Auftrag. Unknown startet normal. Für Websites, Dateien, Ordner und Shell-Verknüpfungen wird keine unbegründete Running-Aussage getroffen. Es gibt keine Prozessbeendigung oder Manipulation fremder Anwendungen.

## Persistenz, IDs und Ressourcen

Das vorhandene V2-Modell und **Schema 2 bleiben unverändert**. Keine Schemaänderung oder Migration. Strukturänderungen laufen über den bestehenden zentralen Writer mit strikter Versions-/Fingerprint-Prüfung. Bestehende globale ID-Validierung bleibt verbindlich; Duplikate von Multistartern, Jobs und Ordnerunterbäumen erhalten neue IDs. Reihenfolge und Eigenschaften werden tief kopiert.

Importe von Shell-Verknüpfungen verwenden die vorhandene Vorbereitung innerhalb der zentralen Schreibfolge. Bestehende Referenzsammlung, Entwurfs-, Backup- und Recovery-Verträge werden wiederverwendet. Laufende Snapshots halten eigene Ressourcenleases bis zum Ende, auch wenn der gespeicherte Eintrag inzwischen entfernt wurde. Keine produktive Ressourcenbereinigung aktiviert.

## Automatisierte Prüfung und Build

**3.398 Prüfungen erfolgreich:** 208 neue Phase-04-Prüfungen und 3.190 Prüfungen der bestehenden relevanten Gruppen. Ausführung ausschließlich mit synthetischen Profilen, kontrollierbaren Zeitgebern und isolierten Startadaptern; keine realen Benutzerprogramme für Multistartertests gestartet.

| Prüfgruppe | Erfolgreich |
| --- | ---: |
| Phase 04 (`--launcher-04-checks`) | 208 |
| Phase 03A / 03B / 03C | 146 / 24 / 20 |
| Phase 03D / 03E / 03F | 93 / 260 / 275 |
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Widget / Website-Icon / Integration | 135 / 114 / 92 |
| Production-Host / Mehrinstanz | 46 / 70 |
| Darstellung / Completion / Usability | 820 / 99 / 112 |
| Shared UI / Widget-Navigation | 30 / 572 |

Abgedeckt sind CRUD, Cancel/Save/Neustart, fünf Zieltypen, importierte Shortcut-Rohbytes, IDs und Ressourcenleases, D07 und Fehlerregeln, parallele Läufe/Mehrfachklick, Snapshotänderungen, D08 inklusive synchroner Abbruch-Callbacks, exakte/abweichende/unlesbare Prozesspfade sowie Unknown. Tatsächliche isolierte WinForms-Prüfungen ergänzen reale Menüs, Job-Reihenfolge per OLE-Drag, tiefe Minis, Ordneroperationen, native Owner-/Z-Reihenfolge, Fokus, hell/dunkel, Deutsch/Englisch und Skalierungsfaktoren 1/1,25/1,5/2.

Die bisherige Mehrinstanzprüfung für einen noch nicht unterstützten Multi-Typ wurde an dessen jetzt vorhandene Unterstützung angepasst und um eine weiterhin nicht darstellbare Einstellung ergänzt (69 → 70 Prüfungen). Keine bestehende Prüfung entfernt oder Schutzbedingung abgeschwächt.

Release-Build der Anwendung und des Regressionstestprojekts erfolgreich: **0 Warnungen, 0 Fehler**. Abschließender Anwendungsbuild: `dotnet build WallpaperControl/WallpaperControl.csproj -c Release --no-restore`. Diff-Whitespace-Prüfung erfolgreich. Keine Versionsanhebung.

## Synthetische visuelle Nachweise

Die tatsächlichen WinForms-Oberflächen wurden mit synthetischen Inhalten erzeugt und visuell geprüft:

1. [Multistarter im Hauptwidget](validation/quicklauncher-04/01-multi-root.png)
2. [Multistarter im Mini](validation/quicklauncher-04/02-multi-mini.png)
3. [Editor hell, fünf unterschiedliche Zieltypen](validation/quicklauncher-04/03-editor-light.png)
4. [Editor dunkel](validation/quicklauncher-04/04-editor-dark.png)
5. [Automatische Symbolvorschau](validation/quicklauncher-04/05-automatic-symbol.png)
6. [Laufender Auftrag und Fortschritt](validation/quicklauncher-04/06-running-progress.png)
7. [Fehlerzusammenfassung](validation/quicklauncher-04/07-error-summary.png)
8. [Auftragsoptionen](validation/quicklauncher-04/08-job-options.png)
9. [Kurze GIF-Demonstration](validation/quicklauncher-04/09-multi-demo.gif)

Die GIF ist eine beschriftete Folge der synthetischen Aufnahmen, keine Aufzeichnung produktiver Bedienung. Die angezeigten Beispielpfade sind synthetisch; keine privaten Benutzerinhalte.

## Geänderte Dateien

- Neu: `Widgets/LauncherMultiRunner.cs`, `LauncherMultiOperations.cs`, `LauncherMultiIcons.cs`, `LauncherWidgetForm.Multi.cs`; `Forms/LauncherMultiForm.cs`, `LauncherJobForm.cs`, `LauncherMultiUi.cs`.
- Integration: `LauncherAggregateContext`, `LauncherTreeOperations`, `LauncherInternalDrag`, `LauncherNavigation`, `LauncherSettings`, `LauncherWidgetForm` samt Tree/Mini-Teilen; `LauncherEntryList` samt Hierarchie, `LauncherEntryForm`, `LauncherFolderUi`.
- Lokalisierung: `Strings.resx`, `Strings.en.resx`.
- Tests: neue `LauncherPhase04Tests.cs`, `LauncherPhase04UiTests.cs`; Registrierung in `Program.cs`, Mehrinstanzprüfung in `LauncherMultiWidgetTests.cs`.
- Aktive Unterlagen: `AGENTS.md`, Architektur, Anforderungen, Umsetzungsplan; dieser Bericht, [kompakter persönlicher Abnahmeplan](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md), synthetische Dateien unter `validation/quicklauncher-04`.

## Grenzen und Haltepunkt

Ein EXE-Pfadtreffer unterscheidet keine Profile oder Argumentvarianten; der Dialog benennt diese Grenze. Ein erfolgreicher Shell-Start bestätigt die Übergabe, nicht die spätere Betriebsbereitschaft einer fremden Anwendung. Bereits begonnene native Startaufrufe und gestartete Programme werden nicht gewaltsam beendet; D08 betrifft ausstehende Aufträge. Vorhandene Dokument-/Ressourcenbudgets bleiben bestehen.

Die isolierten Skalierungs-/Fensterprüfungen ersetzen keine persönliche Prüfung nicht vorhandener Monitor- oder Mixed-DPI-Konfigurationen. Persönliche Abnahme ist noch offen. Der frühere produktive Statistikbefund bleibt separat offen und wurde weder korrigiert noch als behoben bewertet. R20/R21 bleiben verpflichtende Phase-07-Release-Gates.

Keine produktive Aktivierung, Änderung realer Konfigurationen oder Statistikdaten, Remigration, Installation, Autostartänderung, Ressourcenbereinigung oder Versionsanhebung. Phase 05/06 nicht begonnen. **Halt zur manuellen Freigabe; alle Phase-04-Änderungen bleiben uncommittet und unstaged.**
