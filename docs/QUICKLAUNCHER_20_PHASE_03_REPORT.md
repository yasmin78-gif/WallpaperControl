# Schnellstarter 2.0 – gemeinsamer Abschluss Phase 03A/B/C

> Historischer Umsetzungsabschluss; inzwischen zur Abnahmevorbereitung freigegeben und als `d0ad147` gesichert. Aktueller Status: [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_PREPARATION_REPORT.md). Keine produktive Aktivierung/Funktionsabnahme.

Stand: 06.12.2026. **03A, 03B und 03C gemeinsam isoliert umgesetzt und geprüft.** Keine manuellen Zwischenhalte zwischen den Teilphasen. Gesamte Implementierung uncommittet/unstaged zur gemeinsamen manuellen Freigabe. Keine produktive Aktivierung und keine Phase 04.

## Ausgangsfreigabe, Git und Planung

Der Benutzer hat Phase 02D einschließlich aller vier persönlichen Kurzabnahmepunkte bestätigt. Phase 02 ist damit mit allen 14 ursprünglichen und vier zusätzlichen persönlichen Prüfpunkten abgeschlossen. Nicht vorhandene Monitor-/DPI-Konfigurationen werden nicht als persönlich geprüft dargestellt.

Zu Beginn tatsächlich elf offene Phase-02-Dokumentationsdateien, kein offener Anwendungscode, Index leer. Ausschließlich diese Unterlagen wurden auf `feature/quicklauncher-20-phase-02` als **`b6e0134`** (`docs: close phase 02D activation and personal acceptance`) gesichert. Danach aus diesem vollständig freigegebenen Stand der neue Branch **`feature/quicklauncher-20-phase-03`** erstellt. Ausgangscode Phase 02D: `a38034f`.

Aktive Übersicht, Umsetzungsplan, Bestandsaufnahme, Architektur, Anforderungen, Test- und Migrationskonzept sowie AGENTS.md fortgeschrieben. Die Abhängigkeitskette enthält die gemeinsame Umsetzung 03A → 03B → 03C und erst anschließend die gemeinsame manuelle Abnahme. Phase 04 benötigt einen eigenen Auftrag. R20 Journal-Fortführung und R21 Wiederherstellungsassistent bleiben verpflichtende Phase-07-Release-Gates, hier ausschließlich Planung.

## 03A – Ordner, Navigation und Verwaltung

### Komponenten und zentrale Operationen

- `LauncherTreeOperations.cs` erweitert die vorhandene `LauncherOperations`-Schicht (deren Widget-/Item-Auflösung weiterverwendet wird): Containerauflösung, Pfad-/Parent-Ermittlung, Subtree-Zählung, gezielte Folder-CRUD-, Move- und Combine-Operationen.
- `LauncherAggregateContext` akzeptiert in widgetbezogenen Ansichten rekursiv Einzelstarter und vorhandene `FolderLauncherItem`-Knoten. Multistarter/Unknown bleiben nicht bearbeitbare Zukunftstypen. Die alte flache Kompatibilitätsfassade bleibt ausdrücklich flach und kann keinen Baum überschreiben.
- `LauncherUiBinding.ContainerId` ist eine interne Laufzeitfähigkeit: Wurzel = bestehende Widget-ID, Untercontainer = bestehende Ordner-ID. Keine zusätzliche persistente Container-ID und keine zweite autoritative Baumstruktur.
- `LauncherFolderForm` / `LauncherFolderUi` verwenden bestehenden Dialogstil, Bildauswahl, `LauncherWebsiteIcons.ImportAsync`, Draft-Leases, Retention und zentrale Operationen. Leerordner zulässig; Name mit bestehender Unicode-/Titelprüfung und 160-Zeichen-Grenze. Eigenes Icon auswählen oder wieder entfernen, Speichern/Abbrechen und native DPI-/Tastaturbehandlung.
- Neue Texte in `Strings.resx` und `Strings.en.resx`; vorhandene Sprach-Fallbacks unverändert.

„+ Neu“, Widget-Hinzufügen und Verwaltung-Hinzufügen öffnen die Typauswahl Einzelstarter / Ordner / sichtbar deaktivierter Multistarter (Phase 04). Dateisystemordner bleiben reguläre Einzelstarterziele, organisatorische Ordner sind echte Modellknoten. Neue Elemente werden in den zum Aktions-/Dropzeitpunkt gebundenen Container aufgenommen. Der bestehende Einzelstartereditor bleibt erhalten.

Ordner-Kontextmenü: Öffnen, Bearbeiten, Löschen. Die Löschabfrage nennt den bestätigten Namen und die Anzahl sämtlicher enthaltener Knoten einschließlich verschachtelter Ordner/Inhalte; Abbrechen erzeugt keine Transaktion. Entfernen eines Teilbaums verwendet eine einzige zentrale strukturelle Operation mit Versions-/Fingerabdruckprüfung. Keine Ressourcenlöschung.

### Laufzeitnavigation

`LauncherNavigation` hält ausschließlich stabile Pfad-IDs und Scrollpositionen. Inhalte stammen bei jeder Auflösung aus dem bestätigten Aggregate-Snapshot, nicht aus einem parallel gepflegten Baum.

Einfacher Klick öffnet den Ordner im selben Widget. Innerhalb von Ordnern immer Zurück-Pfeil links, Ordnername und Kontextmenü, auch bei ausgeblendetem Root-Titel. Zurück genau eine Ebene, zusätzlich Backspace / Alt+Links; Root bleibt unverändert. Navigation unabhängig pro Widget, neue Laufzeit beginnt an der Wurzel. Scrollpositionen pro Container werden beim Verlassen gesichert und beim Zurückkehren restauriert. Nach Entfernen des geöffneten Ordners wird zum nächsten erhaltenen Vorfahren repariert, bei ungültiger Identität sicher zur Wurzel.

Reine Navigation und Scrollen erzeugen weder Revision noch Backup/Journaltransaktion. Feste Widget-Abmessungen bleiben beim Navigieren erhalten; automatisches Layout verwendet den bestehenden Höhen-/Arbeitsbereichsvertrag.

### Hierarchische Verwaltung

`LauncherEntryList.Hierarchy.cs` ergänzt aktuelle Containeranzeige, Zurück, Ordner öffnen (Doppelklick / Enter), Folder-CRUD und Typauswahl. Einzelstarter werden weiter mit dem bestehenden Editor bearbeitet. Hoch/Runter bleibt auf den aktuellen Container begrenzt; Knoten werden visuell durch unterschiedliche Glyphen unterschieden. Verwaltung aus einem geöffneten Widgetordner startet dort; Hauptverwaltung beginnt bei der Wurzel des gewählten Widgets. Ergebnisse asynchroner Operationen werden für UI-Aktualisierung auf den UI-Thread gestellt.

### Icon- und Vorschaukonzept

Ordner werden mit erkennbarem Ordnersymbol gerendert. Ein individuelles Icon liegt auf diesem Ordnersymbol und verdrängt die automatische Vorschau, der Ordnertyp bleibt sichtbar. Automatische Vorschau: höchstens vier direkte Einträge, 2×2; direkte Unterordner nur als einfaches Ordnersymbol. Kein rekursives Thumbnail-Rendering und keine dauerhaft erzeugten Vorschaubilddateien.

Die vorhandenen asynchronen Icon-Caches werden für sichtbare Knoten und maximal vier direkte Vorschaukinder verwendet. Der Manager-Fingerprint umfasst nun auch den bestätigten Root-Baum; Änderungen enthaltenen Inhalts aktualisieren die betroffene Ansicht/Vorschau. ShowNames, alle vorhandenen Stile, Icongrößen 24/32/48/64 und bestehende Skalierung bleiben erhalten.

## 03B – internes Drag & Drop

### Zustandsmodell und Klickschutz

`LauncherInternalDrag` definiert Pending / Dragging sowie None, Reorder, IntoFolder, ToParent, WaitingForFolder, Combine und Invalid als Ziele. `LauncherWidgetForm.Tree.cs` bindet diese Zustände an tatsächliche gerenderte Zellrechtecke, Mouse-Capture und den WinForms-Timer.

Ein Programmstart oder Öffnen erfolgt erst beim normalen Loslassen auf dem gedrückten Eintrag. Ein Drag beginnt erst ab **6 logischen Pixeln** Bewegung. Nach begonnenem Drag kein Start; außerhalb gültiger Geometrie, bei Capture-Verlust oder Escape wird verworfen. Escape wird zusätzlich im laufenden Drag-Timer erfasst, da Desktop-Widgets ohne Aktivierung arbeiten.

Interne Drag-Daten verlassen das Widget nicht als OLE-Payload. Externe File-/Website-/Shell-Drops bleiben der vorhandene separate OLE-Pfad; sie erfassen die Containerfähigkeit vor verzögerten Dialogen. Widgetübergreifendes internes Drag & Drop ist nicht implementiert und erhält keinen Zielpfad.

### Umsortieren und Verschieben

- Randbereiche ergeben eine Einfügeposition in der tatsächlichen zeilenweisen Rasterordnung; linke/obere Kante davor, rechte/untere Kante danach. Nach Entfernen des Quellknotens wird derselbe-Container-Index korrekt angepasst. Einfügelinie sichtbar, kein Kopieren und keine neuen IDs.
- Ordnerzentrum nimmt Einzelstarter oder Ordner auf. Selbst-/Nachfahren-Ziele werden verworfen. Inhalte, IDs, Eigenschaften und Ressourcenreferenzen wandern unverändert.
- Zurück-Pfeil ist ein hervorgehobenes Drop-Ziel: in den unmittelbaren Parent, standardmäßig ans Ende. Hover bewirkt keine Navigation oder Speicherung.
- Ungültige Ziele werden abgesetzt rot dargestellt. Feedback und Timer enden unmittelbar beim Abbruch; Feedback ist auf den sichtbaren Inhaltsbereich beziehungsweise den Zurück-Bereich begrenzt.

Die Ausgangsrevision gehört zum Drag-Ticket. Zwischenzeitliche Dokumentrevision, fehlende Quelle oder verlorener Zielcontainer führen zum sicheren Abbruch. Der Writer verwendet die exakte erwartete Version, keine stille Rebase-Umordnung. Wirkungslose Moves liefern `Unchanged`, ohne zusätzliche Backups. Speicherfehler lassen den bestätigten Baum unverändert; keine optimistische dauerhafte Strukturänderung.

## 03C – Ordner durch Zusammenziehen

### Zielbereiche und Verweildauer

Zentral definiert in `LauncherInternalDrag`:

| Parameter | Wert |
| --- | --- |
| Drag-Schwelle | 6 logische Pixel |
| Zentralbereich | horizontal 25–75 %, vertikal 15–80 % der tatsächlichen Zelle |
| Verweildauer für Einzelstarterpaar | 550 ms, monotone Zeit |
| Auto-Scroll-Randzone | 24 logische Pixel |
| Timer | 40 ms |
| Scrollschritt | höchstens 16 logische Pixel/Tick (400 Pixel/s) |

Einzelstarter auf Einzelstarter im Zentrum wartet zunächst (gepunktete Markierung), nach Verweildauer klare Markierung mit Plus. Verlassen des Zentrums setzt die Verweildauer zurück. Rand = Umsortieren. Einzelstarter/Ordner auf Ordner = Verschieben in vorhandenen Ordner. Ordner auf Einzelstarter = ausschließlich Umsortieren. Zurück-Pfeil = Parent-Move.

### Atomare logische Ordnererstellung

Erst bestätigter Drop öffnet den gemeinsamen kompakten Ordnerdialog mit lokalisiertem Vorschlag. Abbrechen verändert nichts. Bei Bestätigung `CombineAsync` über denselben zentralen Writer: neuer Ordner mit neuer globaler ID an der bisherigen Zielposition, ursprünglicher Zieleintrag zuerst und gezogener Eintrag danach. Beide behalten ihre IDs, Metadaten und Ressourcenreferenzen. Kein Teilzustand wird gespeichert. Caller-Draft und Repository-Kandidat teilen kein veränderliches Containerobjekt.

Repository speichert dies als eine logische Transaktion, eine Revision und ein Backup (mit unveränderten Recovery-Verträgen). Validierungs-/Versions-/Speicherfehler hinterlassen beide ursprünglichen Einträge und keinen halbfertigen Ordner.

### Automatisches Scrollen

Nicht blockierender WinForms-Timer scrollt nur während aktivem Drag in der oberen/unteren Randzone. Geschwindigkeit begrenzt. Nach jeder Offsetänderung wird zunächst das tatsächliche Raster neu gerendert und dann das Ziel aus den neuen Zellrechtecken berechnet. Außerhalb der Randzone kein Scrollen; Abbruch/Drop beendet den Timer. Hover, Scrollen und Feedback schreiben nichts.

## Persistenz, Ressourcen und Kompatibilität

Vorhandenes Schema **2 unverändert**. `LauncherDocument`, JSON-Modell, Storage, Repository, Backup-, Recovery- und Produktionsfreigabevertrag unverändert. Keine Migration und keine parallele Persistenzarchitektur. Neue Baumoperationen laufen über denselben Aggregate-Queue/Repository-Writer, mit strikter erwarteter Revision und finaler Modellvalidierung. Technische Modellbudgets einschließlich Tiefe und globaler ID-Eindeutigkeit bleiben verbindlich.

D12 unverändert: Struktur sofort nach bestätigter Speicherung; Darstellung weiterhin widgetbezogene Live-Vorschau mit Übernehmen/Abbrechen. Keine Gesamtsnapshot-Rückschreibung aus UI-Komponenten und keine direkten Registry-Schreibzugriffe in den neuen UI-Komponenten. Neue Laufzeitfähigkeiten/Ordnerprojektionen werden nicht ins Persistenzschema aufgenommen.

Globale Ressourcenreferenzen und asynchrone Tickets lösen Einzelstarter weiterhin rekursiv per stabiler ID auf. Nach Move eintreffende gültige Metadaten können dem Eintrag folgen; Benutzeränderungen oder entfernte IDs blockieren veraltete Ergebnisse. Gemeinsame Ressourcen bleiben erhalten, keine produktive Bereinigung. Widget-Duplizierung verwendet unverändert die tiefe Modellkopie und erneuert sämtliche Widget-/Folder-/Leaf-IDs.

Bestehende flache Schnellstarter, Startzielarten, externe Imports, Icons/Favicons, Duplizieren, individuelle Darstellung, Aktivierungscheckbox, Widget-Löschen und D12-Vorschauen bleiben erhalten. Desktop-/Explorer-/Tray-/Besucher-/Power-Lifecycle wird weiter über vorhandene Managerpfade geführt.

## Automatisierte Prüfungen

Ausschließlich zufällige isolierte Test-Registry, synthetische Dokumente und temporäre Ressourcen. Keine produktive Factory in den neuen Fixtures. Klickprüfung verwendet einen injizierten Startadapter; kein synthetisches Programm wird ausgeführt. Ein anfangs wegen fehlender Fixture-Datei erschienener „Werkzeug“-Hinweis wurde durch Beenden ausschließlich des isolierten Testprozesses und Korrektur der Fixture behoben, nicht durch Änderung des Produktivstands.

Die neuen UI-Prüfungen bedienen tatsächliche WinForms-Ereignispfade/Steuerelemente und zentrale Operationen, einschließlich Bestätigen/Abbrechen, Speicherfehlern, Stale-Version, Navigation, Scrollrestauration, tiefer Kopie, Icons/Leases, gegenseitiger Widget-Isolation, late Assets und tatsächlichem Drop. Kein bestehender Test entfernt oder abgeschwächt. Die frühere „zukünftiger Ordner“-Fixture der Mehrinstanz-Schutzprüfung verwendet jetzt einen weiterhin nicht unterstützten Phase-04-Multistarter: der ursprüngliche Schutz gegen unbekannte Zukunftstypen bleibt geprüft; echte Ordner werden zusätzlich vollständig geprüft. Die alte flache Kompatibilitätsfassade bleibt gegen Baumüberschreibung geschützt.

### Getrennte neue Prüfgruppen

- `--launcher-03a-checks`: **146/146 erfolgreich**.
- `--launcher-03b-checks`: **24/24 erfolgreich**.
- `--launcher-03c-checks`: **20/20 erfolgreich**.

### Bisherige Launcher-Prüfgruppen

| Gruppe | Erfolgreich |
| --- | ---: |
| Dokument | 100 |
| Persistenz | 92 |
| Migration | 90 |
| Widget | 135 |
| Website-Icons | 114 |
| Integration | 92 |
| Produktiver Host (isolierte Fixtures) | 46 |
| Mehrinstanz | 69 |
| Darstellung | 820 |
| Completion / Recovery | 99 |
| Phase-02D-Bedienung | 112 |

### Bisherige UI-Prüfgruppen

| Gruppe | Erfolgreich |
| --- | ---: |
| Shared UI | 30 |
| Widget-Navigation | 572 |

**Gesamt: 2561 erfolgreiche Prüfungen = 2371 bisherige + 190 neue.** Frühere Vorschauartefakte wurden nach den Regressionen auf ihren vorherigen Stand zurückgesetzt. Keine historischen Medienänderungen Teil von Phase 03.

## Normaler Release-Build

`dotnet build WallpaperControl/WallpaperControl.csproj -c Release -p:MarketingExport=false --nologo -v quiet`

Erfolgreich, **0 Warnungen / 0 Fehler**. Auch Regressionstestprojekt in Release erfolgreich ohne Warnungen/Fehler. Keine Veröffentlichung/Installation und kein Austausch des separaten Phase-02D-Kandidaten. Version unverändert 2.7.0 / 2.7.0.0.

## Visuelle Abnahme

Alle 14 PNGs stammen aus tatsächlich gerenderten synthetischen WinForms-Komponenten und wurden gesichtet. Die Icon-Ladebereitschaft wird vor Aufnahme begrenzt abgewartet; keine privaten Namen, Ziele, Pfade oder Bildinhalte in Medien.

1. [Schnellstarter mit Einzelstartern und mehreren Ordnern](validation/quicklauncher-03/01-root-folders.png).
2. [Typauswahl über + Neu](validation/quicklauncher-03/02-new-type-menu.png).
3. [Ordnerdialog](validation/quicklauncher-03/03-folder-dialog.png).
4. [Geöffneter Ordner mit Zurück-Pfeil](validation/quicklauncher-03/04-open-folder.png).
5. [Geöffneter Unterordner](validation/quicklauncher-03/05-subfolder.png).
6. [Ordnernavigation bei ausgeblendetem Root-Titel](validation/quicklauncher-03/06-hidden-root-title-navigation.png).
7. [Leerer Ordner, zusammengesetzte Vorschau, individuelles Icon](validation/quicklauncher-03/07-folder-icon-comparison.png).
8. [Hierarchische Eintragsverwaltung](validation/quicklauncher-03/08-hierarchical-management.png).
9. [Umsortieren mit Einfügemarkierung](validation/quicklauncher-03/09-reorder-marker.png).
10. [Hervorgehobener Zielordner](validation/quicklauncher-03/10-target-folder.png).
11. [Zurück-Pfeil als Drop-Ziel](validation/quicklauncher-03/11-parent-drop-target.png).
12. [Ordnererstellung nach Verweildauer](validation/quicklauncher-03/12-pending-folder-creation.png).
13. [Erstellter Ordner mit beiden ursprünglichen Einträgen](validation/quicklauncher-03/13-created-folder.png).
14. [Automatisches Scrollen beim Ziehen](validation/quicklauncher-03/14-drag-auto-scroll.png).

Zusätzlich [animierte Zustandsfolge der Ordnererstellung](validation/quicklauncher-03/15-folder-creation-demo.gif): drei tatsächliche synthetische WinForms-Renderzustände (Ausgangsbestand → gültiges Combine-Feedback → atomar bestätigter Root-Ordner). Zusammengesetzte Demonstration, keine Aufnahme des produktiven Desktops.

## Bekannte Grenzen und Voraussetzungen für Phase 04

- Gemeinsame persönliche Phase-03-Abnahme gemäß [Abnahmeplan](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md) noch offen; keine Behauptung persönlicher Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen. Synthetische DPI-Matrix ersetzt keine native persönliche Prüfung.
- Verweildauer und Zielbereiche sind bewusst zentrale feste Anfangswerte, ohne zusätzliche Einstellung; Ergonomie gehört in die gemeinsame persönliche Abnahme.
- Strikte Drop-Version: auch eine zwischenzeitliche unabhängige Dokumentrevision kann einen Drag sicher abbrechen; kein automatisches Wiederholen mit geändertem Zielbestand.
- Multistarter-Editor/-Ausführung, Widget-/Folder-Umwandlungen, widgetübergreifender interner Drag, Journal-Kompaktierung und Recovery-Assistent bleiben außerhalb dieses Auftrags.
- Vor Phase 04: gemeinsame Phase-03-Abnahme und eigener Auftrag. Ein späterer produktiver Wechsel ist separat zu autorisieren und muss den aktuellen tatsächlichen Bestand sowie dieselben Freigabe-/Backup-/Recovery-Verträge respektieren. Ein alter flacher Stand ist nach neuen Ordnern kein verlustfreier allgemeiner Rückkehrweg.

## Produktiver Stand und Git-Haltepunkt

Keine eigenen produktiven CRUD-/Fehlertests, Datenänderungen, Migration, Aktivierung, Installation, Versionsanhebung, Autostartänderung oder Ressourcenbereinigung. Der separate Phase-02D-EXE-/DLL-Stand ist anhand der vorhandenen Paketbelege unverändert; installierte Version weiterhin 2.7.0.0, Legacy-Run-Eintrag weiterhin nicht vorhanden.

Die abschließende rein lesende Prozessprüfung zeigte **keine laufende produktive WallpaperControl-Instanz**. Phase 03 hat keinen produktiven Prozess beendet oder gestartet; dieser Zustand wird unverändert gelassen. Keine Behauptung, dass ein produktiver Kandidat aktuell läuft. Private Startpfade, Aktivierungsdateien und Belege bleiben außerhalb Git.

Branch `feature/quicklauncher-20-phase-03`, HEAD `b6e0134`. Gesamte Phase-03-Implementierung, aktive Planung, neuer gemeinsamer Bericht/Abnahmeplan und synthetische Medien **uncommittet und unstaged**, Index leer. Keine privaten Daten oder Aktivierungsdateien in Git, kein Merge/Rebase/Push. Abschließender Status: **46 offene Dateien (21 geändert, 25 neu), alle unstaged; Index leer.** `git diff --check` erfolgreich. Keine historischen Medienänderungen.

**Gemeinsamer Haltepunkt nach vollständiger 03A/B/C-Umsetzung. Keine produktive Phase-03-Aktivierung und keine Phase 04.**

## Freigabe zur Abnahmevorbereitung – 06.12.2026

Der Benutzer hat Bericht und visuelle Vorschauen geprüft und die isolierte Implementierung zur Sicherung und Vorbereitung der persönlichen Abnahme freigegeben. Keine produktive Funktionsabnahme, kein produktiver Start und keine Phase 04. Der obige uncommittete Status beschreibt den ursprünglichen Umsetzungsabschluss. Jetzt werden alle 46 zugehörigen Dateien gesichert und ein separater normaler Kandidat vorbereitet. Visuelle Hinweise zu Zurück-Pfeil, dessen Drop-Ziel und heller Scrollbar werden nur in die spätere Checkliste aufgenommen; keine Designänderung.
