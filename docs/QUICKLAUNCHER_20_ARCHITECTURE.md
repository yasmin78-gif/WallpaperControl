# Schnellstarter 2.0 – Zielarchitektur

> **Aktueller Stand 07D.3, 08.12.2026:** [WallpaperControl 2.8.0 – Schnellstarter 2.0](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0) stabil auf GitHub veröffentlicht und anonym unabhängig heruntergeladen/verifiziert. Unveränderlicher Release-Commit `30c4f5da73302fef329fdd106aa4310cf72411f0`, annotierter Tag `v2.8.0`; fünf öffentliche Originalassets bytegenau bestätigt. D2-B01/D2-B02 geschlossen. Nachgelagerte Dokumentation darf separat regulär committed/gepusht werden; Tag nicht verschieben. **Website separat beauftragt, keine Website-Dateien oder Deployments.** Produktive Instanz und Benutzerdaten unverändert lassen. Frühere Freigabehalte/NO-GOs unten sind historische Stände.


> Aktueller Auftrag 08.12.2026: 07C.3 akzeptiert; lokale Integration und Release-Vorbereitung **2.8.0** ausdrücklich freigegeben. Vollständiger Featurestand per Fast-forward lokal in `master` integriert (194b9a3), origin/master durch Fetch/Serverabgleich auf 5ffe617 bestätigt. [07D.1](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) · [07D.2](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md). Frühere Halte-/Versions-/Branchangaben unten sind historische Phasenstände. **Keine Veröffentlichungsfreigabe**; nach lokaler Vorbereitung auf 07D.3 warten. Android unverändert 1.1.7, produktive Instanz unverändert weiterlaufen lassen.


> Aktueller Endstand 07C.3 (07.12.2026), Commit `9ec4f4f`: **CONDITIONAL GO** für den später gesondert freizugebenden regulären Release-Abschluss 07D. C-B01 als verursachender Programmfehler und C-H01 im freigegebenen Recovery-/Betriebsumfang geschlossen; kombinierte persönliche Abnahme 5/5. Historische Statistikrettung 07C.1C zurückgestellt und keine Release-Voraussetzung. Keine neue Produkt-/Architekturänderung. Frühere offene Statusangaben unten sind historische Phasenstände. [Endbericht](QUICKLAUNCHER_20_PHASE_07C3_REPORT.md) · [Gitplan](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md) · [persönliche Übersicht](QUICKLAUNCHER_20_PERSONAL_ACCEPTANCE_OVERVIEW.md). 07D noch nicht begonnen; vorgeschlagen 2.8.0, Version unverändert.


> Stand 07.12.2026: **07C.1B produktiv technisch und persönlich 5/5 abgenommen.** Beide normalen Benutzerstarts, reguläres Beenden, zusätzliche ruhende Aufnahme und Neustartvergleich erfolgreich. **C-B01 hinsichtlich des Programmfehlers und C-H01 hinsichtlich der freigegebenen neuen Recovery-Architektur/des regulären Betriebs geschlossen.** Unterbrochene persönliche 07C.2C-Restabnahme abgeschlossen. Keine historische Statistik repariert. OLE-Automationsfehlschlag bleibt akzeptierte Testeinschränkung, VM-Neustart fehlt weiterhin; keine physische Stromausfallsicherheit oder nicht vorhandene Hardware-/DPI-Abnahme behaupten. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_07C1B_PRODUCTION_ACCEPTANCE_REPORT.md). Aktueller Haltepunkt: keine Folgephase oder Git-Integration ohne neuen Auftrag; ältere offene Vorbereitungs-/Unterbrechungsangaben sind historisch.

> Aktueller technischer Stand 07.12.2026: Produktiver Recovery-Metadatenübergang erfolgreich, Launcher-Bestand unverändert; persönliche Kurzabnahme wegen Statistikbefund unterbrochen. C-H01 und C-B01 offen. Ältere Vorbereitungs-/Freigabeaussagen unten sind historische Stände. [Übergangsbericht](QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md).

> Verbindlicher Folgeauftrag 07C.2C, 07.12.2026: 07C.2B persönlich 9/9 einschließlich nativer Drag&Drop-Praxis und vier alter 07C-Punkte abgenommen. Automatisierter OLE-Timeout bleibt fehlgeschlagen, als Testeinschränkung akzeptiert; keine weitere OLE-Suche. Abrupter VM-Neustart bleibt fehlender Nachweis, ist kein verpflichtendes Release-Kriterium mehr. Bestehende Tests/Assertions und Prozessabbruch-/Integritäts-/Persistenz-/Recovery-Nachweise erhalten. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten. Autorisiert sind Sicherung des abgenommenen Stands und Vorbereitung des regulären einmaligen Produktivübergangs, **keine reale Umstellung oder Altbeleglöschung**. C-H01 noch nicht endgültig schließen; C-B01 separat offen; 07C.3/07D gesperrt. Frühere offene persönliche Kriterien unten sind historische Vorabstände.

> 07.12.2026 – Phase 07C.2B: Variante B und R20-N1–N3/R21-N1–N3 sind ausdrücklich zur isolierten Umsetzung freigegeben: begrenztes Journal, zwei selbstständige Checkpoints, profilgebundene Sicherungen und kontrollierte wiederaufnehmbare Belegfreigabe ersetzen die Pflicht zur ewigen Vollhistorie. D01–D12 und Dokument-Schema 2 bleiben unverändert. Historische R20/R21-Abnahme bleibt gültig, neue Architektur technisch/persönlich separat nachweisen. Keine produktive Umstellung; 07C.3/07D gesperrt, C-B01 offen. [Verträge und Vorschlag](QUICKLAUNCHER_20_RECOVERY_SIMPLIFICATION_PROPOSAL.md#6-konkrete-anforderungsänderungen-zur-ausdrücklichen-freigabe).


> Verbindlicher Stand 06.12.2026 – Phase 07C: Phasen 01–06 und 07A/B persönlich abgenommen (A 4/4, B 11/11). R20/R21 mit technischen und persönlichen Nachweisen geschlossen; Abschlusscommit `b2d8343`. Die technische Gesamtabnahme bewertet den Gesamtstand als **NO-GO für 07D**: ungeklärter produktiver Statistikbefund und langfristig überlinearer Archiv-/Validierungsaufwand. Begrenzte Launcher-Korrekturen und Testharness-Absicherung sind uncommittet/unstaged. Keine produktive Instanz durch den Agenten starten/beenden, keine produktive Recovery oder Bereinigung. [07C-Bericht](QUICKLAUNCHER_20_PHASE_07C_REPORT.md), [Nachweismatrix](QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [Release-Entscheidung](QUICKLAUNCHER_20_RELEASE_READINESS.md), [verpflichtender späterer Git-Abschluss](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md). Frühere zeitbezogene Statusangaben unten sind historische Phasenstände; aktuelle Freigaben werden ausschließlich hier und in den verlinkten Berichten geführt.


> Aktuell: Phase 07A/B persönlich vollständig abgenommen: Bereich A 4/4, Bereich B 11/11. R20 und R21 sind mit 4.504 technischen Release-Checks, 305 Debug-Checks und persönlicher Abnahme als Recovery-Release-Gates geschlossen. Dies ist keine öffentliche Release-Freigabe; Phase 07C ist zur kritischen technischen Gesamtabnahme beauftragt, 07D und Veröffentlichung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.
>
> [Phase-04-Bericht](QUICKLAUNCHER_20_PHASE_04_REPORT.md) · [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md) · [Wechselbericht](QUICKLAUNCHER_20_PHASE_04_ACTIVATION_REPORT.md) · [kompakter Abnahmeplan](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md).

## Historische Phase-00-Basis und fortgeschriebene Planung

Ausgangsbefunde und damalige Freigabegrenzen im folgenden Text sind historisch. Spätere, noch nicht beauftragte Phasen bleiben Planung; aktuelle Freigaben stehen oben.

Stand: 05.12.2026. Architekturvorschlag, noch nicht implementiert.
Grundlage: [Bestandsaufnahme](QUICKLAUNCHER_20_CURRENT_STATE.md), [Anforderungen](QUICKLAUNCHER_20_REQUIREMENTS.md).

## 1. Leitentscheidung und Zuständigkeiten

Die Erweiterung bleibt Teil des bestehenden WinForms-/WidgetManager-Systems. Kein neues allgemeines Widget-Framework, kein zweiter Theme-, Lokalisierungs- oder Desktop-Host. Nur der Launcher erhält ein zusammenhängendes versioniertes Aggregat mit validierten Operationen.

```mermaid
flowchart TD
  Editor[Widget-Verwaltung und Dialoge] --> Operations[LauncherOperations]
  View[LauncherWidgetForm je Instanz] --> Operations
  Operations --> Validation[Validierung und Revision]
  Validation --> Store[LauncherRepository: Gesamtdokument]
  Store --> Manager[WidgetManager: Fenster nach Widget-ID abgleichen]
  Manager --> View
  View --> Runner[LauncherExecutionService]
  Runner --> Targets[LauncherTargets und Windows Shell]
  Store --> Assets[Globale Ressourcenreferenzen]
```

Die neuen Namen sind Arbeitsnamen. `LauncherRepository` kapselt Lesen, Versionen, Backup und Commit. `LauncherOperations` bietet Create/Edit/Delete/Move/Reorder/Duplicate/Convert und gibt Erfolg oder strukturierten Fehler zurück. `LauncherExecutionService` startet Aufträge unabhängig vom Fenster. `WidgetManager` verwaltet Fenster, Desktop-Anbindung und bestehende Betriebsmodi. Formulare ändern keine gemeinsam genutzten Listen direkt.

## 2. Datenmodell

| Vorgeschlagener Typ | Persistente Felder / Bedeutung |
|---|---|
| `LauncherDocument` | `SchemaVersion=2`, `Revision`, `Migration`-Metadaten, geordnete `Widgets` |
| `LauncherWidgetSettings` | `Id`, `Name`, `Enabled`, `Locked`, `Style`, `ShowNames`, `ShowTitle`, `IconSize`, Geometrie, `Root: LauncherContainer` |
| `LauncherContainer` | Geordnete `Items`; identische Struktur für Root und Ordnerinhalt |
| `LauncherItem` | `Kind`, `Id`, `Name`, optional `CustomIcon`; gemeinsame Basiseigenschaften |
| `SingleLauncherItem` | `Kind=single`, `LaunchTarget` |
| `FolderLauncherItem` | `Kind=folder`, `Content: LauncherContainer`, optional Herkunfts-/Darstellungsmetadaten |
| `MultiLauncherItem` | `Kind=multi`, geordnete `Jobs`, `ErrorPolicy` |
| `LaunchJob` | Eigene `Id`, optional Anzeigename, `LaunchTarget`, `DelayAfterMs`, `SkipIfRunning` |
| `LaunchTarget` | Zieltyp Program/Folder/File/Website/ShellShortcut, Zielstring, Argumente, optional Arbeitsverzeichnis, Besitz-/Icon-/Favicon-Metadaten |

Einzelstarter und Multistart-Auftrag verwenden denselben Startziel-Werttyp. Favicon und `FaviconFor` bleiben zielgebunden; CustomIcon hat Vorrang. Startaufträge sind vollständige Kopien ihrer Konfiguration, keine Fremdschlüssel auf Einzelstarter. Löschen eines Einzelstarters verändert keinen Multistarter.

Widget-, Element- und Auftrag-IDs sind nichtleere GUIDs und im Gesamtdokument eindeutig. Ein Ordner erhält seine Identität durch das Element; ein Root durch die Widget-ID. Ein Container benötigt keine zusätzliche persistente ID. Containeradressen sind `(WidgetId, FolderId?)`; Parent/Index werden aus einem transienten Index abgeleitet. Keine serialisierten Parent-Verweise, geteilten Kindobjekte oder `ReferenceHandler.Preserve`-Graphen.

Listenposition ist die Reihenfolge; kein zusätzliches widersprüchliches Sortierfeld. Tiefe Kopien erzeugen beim Duplizieren neue IDs für Widget, alle Nachfahren und Aufträge. Moves behalten Identitäten und Reihenfolge. Derselbe Zielpfad darf mehrfach vorkommen, dieselbe Element-ID nicht.

## 3. Serialisierung und Validierung

Explizite kleine Discriminator-Allowlist (`single`, `folder`, `multi`), vorzugsweise ein gekapselter `System.Text.Json`-Converter, der unbekannte Knoten als Roh-JSON erhalten kann. Keine CLR-Typnamen im Format. Eine DTO-Schicht trennt Dateiformat und UI-Runtime. Unbekannte Typen/Versionen werden nicht als leere Konfiguration interpretiert: Rohdaten erhalten, verständlich melden, Schreibzugriff sperren oder kontrollierte Wiederherstellung anbieten. Ein unbekannter Knoten wird nicht gestartet.

Vor Annahme eines Dokuments: Schema, GUIDs, Eindeutigkeit, Ein-Eltern-Invariante, Zieltypen, vollständige Werte und gültige Reihenfolge prüfen. Auch im Speicher Objektzyklen erkennen. Sicherheitsbudgets für JSON-Bytes, Tiefe, Knotenzahl, Delay-Überlauf und Bildgrößen gelten als Eingabeschutz, nicht als stilles `Take` oder künstliche Widgetgrenze. Konkrete Budgets mit Lasttests festlegen; Überschreitung erhält Original und meldet Fehler. Bestehende fehlende Startdateien bleiben konfiguriert und reparierbar.

Renderer und Indexaufbau sollen große Bäume iterativ traversieren. Konverter-/JSON-Tiefengrenze ausdrücklich konfigurieren und testen. Keine behauptete Unterstützung unendlicher Verschachtelung. Für Geometrie explizite numerische DTOs verwenden; Roundtrip alter `Point`-Werte über Fixtures absichern.

## 4. Persistenz und Transaktionen

Empfehlung: neuer Wert `LauncherWidgetConfigurationV2` unter dem vorhandenen Registry-Schlüssel, alle Widgets in einem JSON-Dokument. `LauncherWidgetConfiguration` bleibt als unveränderter Legacy-Stand erhalten. Keine verteilten Werte pro Widget, weil ein Move sonst Quelle und Ziel getrennt schreiben müsste. Andere Widgetarten bleiben in ihrem bestehenden Speicher.

Ein zentraler Writer serialisiert alle Launcher-Änderungen. Jede Operation enthält erwartete Revision und IDs statt alter Objektlisten. Unter einem Commit-Gate wird der aktuelle Stand geprüft, eine tiefe Kandidatenkopie bearbeitet, global validiert und vollständig serialisiert. Erst nach erfolgreichem persistentem Commit werden Runtime-Snapshot, Revision und UI aktualisiert. Ein veralteter Auftrag wird neu gegen die aktuelle Revision geprüft oder mit Konflikt abgewiesen. Icon-Ergebnisse führen nur einen zielgebundenen Patch aus; sie überschreiben keinen gesamten alten Snapshot.

Commit-Protokoll:

1. Ressourcenimporte in eindeutig benannten eigenen Entwurfsdateien vorbereiten; alte Ressourcen behalten.
2. Kandidat im Speicher vollständig validieren und serialisieren.
3. Vorherigen bestätigten Zustand einschließlich referenzierter verwalteter Ressourcen sichern; Fehler beim erforderlichen Backup verhindert Commit.
4. Gesamtes JSON in einem V2-Wert schreiben. Fehler: Runtime unverändert, neue unreferenzierte Entwurfsdateien aufräumen.
5. Bei unklarem Schreibausgang Wert erneut lesen und anhand Revision/Hash auf alten oder neuen vollständigen Stand auflösen; niemals Ressourcen im unklaren Zustand löschen.
6. Bestätigten Snapshot veröffentlichen; Fenster nach IDs abgleichen. UI-Fehler rollen einen bereits bestätigten Commit nicht durch einen unkontrollierten Gegenschreibvorgang zurück. Fenster aus dem bestätigten Dokument erneut aufbauen und Fehler melden.
7. Ressourcen erst danach und nur mit globalem Referenznachweis bereinigen; von Backups/Entwürfen gehaltene Ressourcen bleiben geschützt.

Ein Registry-Wert vermeidet anwendungsseitige halbe Quellen-/Zielstände. Das ersetzt keine nachgewiesene Stromausfall-Durabilität: Fehler-/Kill-Tests und Wiederherstellung aus unabhängiger Sicherung sind Release-Bedingung. Keine angenommene Transaktion über Registry und Dateisystem. Backup-Dateien zunächst temporär im selben Verzeichnis fertigstellen, validieren und anschließend veröffentlichen; Manifest zuletzt. Details im Migrationskonzept.

`WidgetSettings.Save`, `SaveLauncherEntries`, `Clone`, Load und Preview müssen auf denselben Repository-Vertrag umgestellt werden; kein verbleibender Legacy-Writer darf V2 überschreiben. Der bisherige EmailWatcher-Schreibzugriff gehört nicht in neue Launcher-Transaktionen. Änderungen an fremden Funktionen auf diese notwendige Entkopplung begrenzen.

## 5. Verschieben, Konvertieren und Duplizieren

| Operation | Kandidatenänderung und Bedingungen |
|---|---|
| Move/Reorder | Quelle einmal finden, aus altem Parent entfernen und an gültigem Zielindex einsetzen; bei gleicher Liste Index nach Entfernung korrigieren; No-op erkennen |
| Ordner erzeugen | Nur zwei verschiedene Einzelstarter; beide in neuer geordneter Kindliste, neuer Ordner-ID; Ausgangsposition/Reihenfolge deterministisch definieren |
| Ordner auslagern | Quellordner entfernen, neue Widget-ID/Root mit seinen vollständigen Kindern; Name übernehmen, Kind-/Auftrag-IDs und Ressourcen erhalten; nur leere Ordnerhülle entfällt |
| Widget einlagern | Anderes vorhandenes Ziel, neuer Ordner mit Quelltitel und allen Root-Kindern; Quelle in derselben Kandidatenänderung entfernen |
| Duplizieren | Tiefe Kopie mit frischen IDs; Ressourcen dürfen unverändert geteilt werden, solange globale Lebensdauer und Unveränderlichkeit gesichert sind |

Jede Operation ist ein Commit über das gesamte Dokument. Keine Quelle vor Zielvalidierung oder vor erfolgreichem Speichern verändern. Ein Ordner darf weder in sich selbst noch in einen Nachfahren verschoben werden. Beim Einlagern dürfen Quelle und Ziel nicht identisch sein; kein Ziel deaktiviert den Menüpunkt. Eine deaktivierte, aber existierende Zielinstanz ist konzeptionell zulässig und in der UI deutlich zu benennen.

## 6. Fenster, Vorschau und Navigation

`Dictionary<Guid, LauncherWidgetForm>` folgt dem vorhandenen PinnedNote-Muster. Erstellen, Schließen, Dispose, Theme, Power/Activity, Desktop-Reparatur, Snapping und Preview werden über alle Instanzen geführt. Ein deaktiviertes Widget behält Inhalt und Identität. Callbacks tragen Widget-ID, nicht eingefangene alte Settings. Keine künstliche Instanzkapazität übernehmen.

Persistente Inhalte/Struktur und verwerfbare Darstellungsentwürfe pro Widget bleiben getrennt. Preview ist ein Overlay auf dem aktuellen bestätigten Dokument; Discard entfernt nur das Overlay. Entfernte Widgets dürfen durch alte Vorschau-Baselines nicht auferstehen. Positionen folgen dem aktuellen Live-Zustand, nicht veralteten Editorständen. Neu/Duplizieren/Entfernen benötigen explizit gekennzeichnete sofortige Aktionen (D12).

Historischer Stand vor 03D: Navigation ist pro Fenster flüchtig: Pfad aus Folder-IDs, Scrollposition pro besuchtem Container. Wird ein Ordner verschoben/gelöscht, Pfad auf letzten gültigen Vorfahren zurücksetzen. Root-Titel nutzt Instanzname; Ordnerkopf nutzt Zurück/Ordnername, auch bei ausgeblendetem Root-Titel (D05). Header-Zonen dürfen nicht versehentlich Elemente starten oder Fenster ziehen.

## 7. Interaktion und Drag & Drop

Einzelklick erst nach Auflösung „Klick oder Drag“ ausführen; der bisherige unmittelbare Start auf MouseDown ist dafür anzupassen. Interne Payload enthält Sitzungskennung, Quell-Widget, Element-ID, Quellcontainer und Ausgangsrevision. Payload ist keine autoritative Elementkopie; fremde Prozesse/abgelaufene Sitzungen werden abgewiesen.

Randzone = Einfügemarke, Ordnerfläche = Hineinverschieben, Mitte eines Einzelstarters nach Verweildauer = Ordner-Vorschau. Escape, DragLeave, ungültiges Ziel, verlorenes Fenster oder Revisionkonflikt beseitigen nur Vorschau. Erst Drop ruft eine validierte Move-Operation auf. Herausziehen über Zurück-Zone/Elternziel und Auto-Scroll sind explizite Abnahmeszenarien. Ein akzeptierter interner Move wird genau einmal bestätigt; doppelte OLE-Callbacks müssen anhand Operationskennung wirkungslos bleiben.

Externe Explorer-Imports bleiben Copy/Link mit Bestätigung und vorhandener Materialisierung/Dispatch; niemals Dateien außerhalb des Launchers verschieben. Interne und externe Datenformate zuerst unterscheiden. Unterschiedliche Prozessintegrität kann Explorer-Drops verhindern; manuelle Desktop-Abnahme bleibt erforderlich.

## 8. Multistart und Prozessidentifikation

Ein Klick nimmt einen unveränderlichen Auftragssnapshot. Ein ID-basierter Running-Guard wird vor dem ersten Await gesetzt und im Finally entfernt; ein zweiter Klick zeigt „wird gestartet“. Sequenzielle Dispatches laufen außerhalb blockierender UI-Arbeit, mit `Task.Delay` für Wartezeiten und Cancellation. Reihenfolge bedeutet Reihenfolge der Startaufrufe, keine Garantie der Betriebsbereitschaft gestarteter Programme. Kein automatischer Start durch Laden, Editieren, Drop oder Migration.

`LauncherTargets` bleibt Adapter für Windows-Shell-Start, erweitert um explizites WorkingDirectory bei unterstützten direkten Programmzielen. URL/Ordner und `.lnk` bewahren bestehende Shell-Semantik; Parameter-/Arbeitsverzeichnis-Overrides für `.lnk` nicht still anwenden. Shell-/COM-Schritte verwenden bei Bedarf dedizierten STA-Worker; nicht pauschal jede COM-Operation in einen beliebigen ThreadPool-Thread verschieben. Windows-Dialoge/UAC können trotz asynchroner Dispatches vom Betriebssystem erscheinen.

Already-running ist dreistufig: `Running`, `NotRunning`, `Unknown`. Nur nachgewiesen passender normalisierter EXE-Pfad darf überspringen, nicht bloß Prozessname. Zugriff verweigert, Prozessexit während Prüfung, geschützte Prozesse, AppsFolder, `.lnk`, Browser/Launcher-Weiterleitung und Shell-Aktivierung ergeben ggf. Unknown und starten normal. Auch ein EXE-Pfad unterscheidet keine Profile/Argumente; diese Grenze muss im Dialog sichtbar sein. Keine zuverlässige universelle Prozessidentität behaupten.

Fehler je Auftrag erfassen, je Policy fortsetzen/abbrechen, Ergebnis als gestartete/übersprungene/fehlgeschlagene/nicht ausgeführte Aufträge darstellen. Shell-Annahme ist kein Beweis für späteren Anwendungserfolg. Cancellation beendet nur noch ausstehende Aufträge, keine bereits gestarteten Prozesse. Laufzustand wird nicht als automatisch wiederaufzunehmender Auftrag persistiert.

## 9. Icons, Ressourcen und Leistung

Vorhandene Shell-Extraktion, Website-Downloadlimits, Decoder, manuelle Imports, HTTP-Schutz und Disposal weiterverwenden. Erweiterung des CustomIcon auf alle Elementtypen. Vorschau für Ordner aus wenigen direkten Kindern, begrenzt und ohne rekursives Rendering des ganzen Baums; Multistarter erhält eigenes erkennbares Symbol.

Ein globaler Ressourcenindex traversiert alle Einzelstarter, Ordnericons und Multistart-Aufträge, außerdem aktive Entwürfe und gültige Backups. `.lnk`-/Icon-Dateien bleiben unveränderliche Assets; Löschen nur innerhalb bestehender Eigentums-/Reparse-Schutzregeln und erst ohne Referenz. Backups dürfen keine Pfadlisten auf Dateien sein, die die normale Bereinigung später entfernt. Kein vollständiger Dateisystem-Sweep.

Ein gemeinsamer begrenzter Icon-Cache mit expliziten Leases/Disposal vermeidet N-fache Bitmaps bei vielen Widgets; LRU darf keine gerade verwendete Bitmap freigeben. Schlüssel berücksichtigt Quelle, Icon-Revision und Rendergröße/DPI. Downloads deduplizieren, begrenzte Worker verwenden, verspätete Ergebnisse gegen Element-/Zielrevision prüfen. Nur sichtbaren Container rendern und bevorzugt sichtbare Icons laden. Transienter ID-/Parent-Index vermeidet vollständige Baumsuche pro MouseMove.

Layout wird in logischen Pixeln gerechnet, Hit-Tests genau einmal zurücktransformiert. Bestehende Auto-Geometrie zunächst als LegacyLayout erhalten; eine Migration darf nicht implizit Pixelpositionen durch DPI dividieren. Neue freie Größen/Icon-Größen getrennt von temporärer Bildschirmbegrenzung speichern. Sichtbare Auslagerungsposition anhand WorkingArea und bevorzugter Quellposition ermitteln; bei Monitorwechsel Wunschposition erhalten.

## 10. Offene Verifikation

Die konkrete Converter-Implementierung, Registry-Fehler-/Durabilitätseigenschaften, Worker-Apartmentwahl, Performance-Budgets und Größenregeln sind durch Phase-01-Prototypen bzw. spätere Integrationsprüfungen nachzuweisen. Sie sind hier als Designvertrag formuliert, nicht als gemessene Eigenschaften. Produktentscheidungen D01–D12 stehen in der Anforderungsliste; kein neues externes Paket ist für diese Planung erforderlich.

## Verbindliche Release-Gates für Phase 07 (Freigabe 02C)

- **R20 – Sichere Journal-Fortführung:** Vor öffentlichem Release eine sichere
  Kompaktierungs-, Archivierungs- oder Checkpoint-Fortführung implementieren und
  prüfen. Die Grenze von 4096 Transaktionen darf im regulären Betrieb keine
  dauerhaft unauflösbare Schreibsperre verursachen. Sicherheits-, Backup-,
  Revisions- und Herkunftsverträge bleiben vollständig erhalten.
- **R21 – Benutzerfreundliche Wiederherstellung:** Vor öffentlichem Release ein
  verständlicher Diagnose-/Wiederherstellungsassistent für unaufgelöste
  Transaktionen und vergleichbare Startsperren. Gewöhnliche Fälle müssen ohne
  Codex, manuelle Registry-Bearbeitung oder Manipulation von Journaldateien
  behandelbar sein; Fail-closed und kein stiller Datenverlust bleiben verbindlich.

Gesonderte Freigabe für Phase 07A/B liegt vor; R20/R21 sind isoliert umgesetzt, persönliche Abnahme und vollständiger Release-Nachweis noch offen. Release-Abnahme benötigt automatisierte Budget-/Crash-/Retention-/
Herkunfts-/Recovery-Nachweise und persönliche Bedienungsprüfung beider Gates.

## Phase 03E: aktuelle Mini-Kaskaden

Das Hauptwidget bleibt sichtbar auf Root. Jeder Mini zeigt genau den Inhalt seines Ankerordners; Unterordner öffnen einen weiteren Mini. Pro Familie besteht ein zusammenhängender Zweig: jeder Parent hat höchstens ein direktes Kindfenster, ohne künstliche Zwei-Ebenen-Grenze. Das ersetzt die frühere Navigation innerhalb eines einzelnen Minis. Widget-ID, Position und Darstellung der Minis bleiben vollständig flüchtig; Schema 2 unverändert. Stil, Farben, Transparenz, ShowNames und Icongröße werden weiterhin vom Hauptwidget geerbt.

Der erste Mini nutzt freie Fläche über dem Hauptwidget, alternativ darunter/seitlich. Weitere Ebenen bevorzugen rechts, dann links beziehungsweise andere freie Arbeitsfläche. Rechtecksubtraktion der Vorfahren begrenzt Größe/Scrollen; wenn kein kollisionsfreier Platz bleibt, dürfen Minis als letzte Alternative überlappen, das Hauptwidget bleibt frei. Keine persistierten Mini-Positionen oder eigenen Widget-Identitäten. Während eines internen Drags bleibt die Platzierung stabil.

Eine Root-Familienprüfung erfasst alle Fenster für Außenklick, Fokus und laufende Bearbeitungen. Escape schließt pro Tastendruck nur die tiefste Ebene; ein gehaltener Tastendruck leert nicht die Kaskade. Schließen eines Minis entsorgt dessen gesamten Unterzweig und erhält die Eltern. Anderer Ordner derselben Ebene ersetzt nur den bisherigen Unterzweig. Erfolgreicher Programmstart, Außenklick, einfacher Leerflächenklick im Hauptwidget und Owner-Disable/Delete/Dispose schließen die ganze Kaskade. Ein Maus-Down allein, Widget-Verschieben, Resize, Scrollbar, Einträge und Bedieneinrichtungen sind keine Leerflächenklicks. Ein einfacher Leerflächenklick speichert keine unveränderte Widget-Position.

Root und alle Minis teilen eine interne Drag-Sitzung, die Quelle behält Capture; Hit-Testing und Feedback folgen der Zieloberfläche. Jede neue Geste verwendet die aktuelle bestätigte Version, laufende Gesten validieren Quelle, Container und Fingerprint; der Writer prüft aktuelle bestätigte Revision und stabile Zielanker. Alle Ebenen bleiben während des Drags geöffnet; seit Phase 06 sind unabhängige Widgets ebenfalls interne Ziele im selben bestätigten Kontext. Aufgelöste/entfernte/verschobene Anker schließen den betroffenen Fensterzweig, gültige Vorfahren werden aktualisiert. Dialogabschluss wird auf dem langlebigen Root abgewickelt.

Die gezielte 03D-Regel bleibt: Reduktion 2→1 durch Herausziehen oder Löschen ersetzt den betroffenen Ordner an seinem Parent-Slot durch das verbleibende Element samt Unterbaum. Keine globale Normalisierung beim Laden/Hinzufügen/Umsortieren. Ordner-Duplizieren kopiert nur den Unterbaum mit neuen IDs; Widget-Duplizieren bleibt im Widget-Menü.

Alle Ordner-Löschzugriffe verwenden seit 03F dieselbe LauncherFolderUi.RemoveAsync-Entscheidung: Mini-Hintergrund/Kopf, Ordnersymbol in Root/Parent-Mini und beide Eintragsverwaltungswege. Leere Ordner erfordern Bestätigung mit Abbruch als Standard. Gefüllte Ordner nennen Namen und direkte Eintragszahl; drei lokalisierte Optionen: Einträge verschieben (bevorzugt/Enter), Ordner samt Inhalt löschen, Abbrechen (Escape/Fenster-X). Verschieben entfernt die Hülle und fügt direkte Kinder am alten Slot in unveränderter Reihenfolge/Identität samt Unterbäumen ein. Die bestehende zentrale RemoveFolderAsync-Operation führt beide Modi als jeweils eine revisionsgebundene Gesamtdokument-Transaktion aus. Fehler/Abbruch veröffentlichen nichts und erhalten die Kaskade; Fenster schließen erst bei bestätigtem Bestand. Keine tatsächlichen Zieldateien oder Ressourcen werden bereinigt.

## Phase 03F: Dialoghierarchie

Ursache: Root und Minis sind unabhängige native Fenster; Minis besitzen TopMost. Ein normaler Dialog ist auch mit Owner nicht automatisch vor allen TopMost-Geschwistern. Hinzu kamen ownerlose Einzelstarter-/Verwaltungs-/Hinweispfade. Nur einen Owner zu setzen oder nur einen Dialog vorzuziehen reicht daher nicht.

LauncherDialogs bildet die zentrale WinForms-Modalhierarchie. Der aufrufende Launcher oder das Binding ordnet die Familie zu; geschachtelte Editoren erben die Zuordnung flüchtig. Ein verschachtelbarer Scope sichert alle TopMost-Werte und nimmt ausschließlich die aufrufende Familie temporär aus dem TopMost-Band. Dialoge erhalten explizite Owner und werden normal aktiviert; keine pauschal topmost gesetzten Dialoge. Native Datei-/Ordner-/Symbolauswahl und MessageBoxen erhalten den aufrufenden Editor als Owner und denselben Scope.

Beim Verlassen (auch Fehler/Abbruch) werden ursprüngliche Werte und Familienreihenfolge wiederhergestellt. Der Scope hält die Kaskade während modaler Fokuswechsel offen. Fokus wird nur zurückgegeben, solange die eigene Hierarchie ihn noch besitzt; ein bewusster Wechsel zu einer anderen Anwendung wird nicht rückgängig gemacht. Nach dem äußeren Dialog wird der erlaubte Vordergrund für die Familienprüfung aktualisiert. Allgemeine Fehlerrückmeldungen verwenden eine schwache flüchtige Referenz und das Binding des zuletzt bedienten Launcher-Hosts, damit die bloß ausgewählte andere Familie nicht fälschlich demotiert wird.

LauncherFolderUi.RemoveAsync ist die einzige Ordner-Entscheidungsoberfläche: leer einfache sichere Bestätigung, gefüllt drei Optionen mit direkter Anzahl und Übernahme als Standard. Alle Wege rufen dieselbe bereits vorhandene revisionsgebundene RemoveFolderAsync-Writeroperation auf. Keine neue Löschlogik, Schemaänderung oder Ressourcenbereinigung. Widget-Löschen bleibt eine eigenständige namensbezogene Widget-Bestätigung und wird nicht in Ordner-Löschen umgedeutet. Der Dialogservice ist auch für spätere Multistarter-Editoren verwendbar.

## Phase 04A/B/C – implementierte Multistarter

MultiLauncherItem/LauncherLaunchJob und LaunchTarget bleiben unverändert im Schema 2. Der Renderer/LauncherNavigation unterscheidet Single, Folder und Multi ausdrücklich. Automatische Multi-Vorschau aus bis zu vier Aufträgen mit eigenem erkennbaren Symbol; optional eigenes Icon. Native Ordner-/Mini-Operationen und der tiefe Kopierer erneuern weiterhin auch alle Job-IDs. Widgetübergreifendes Drag & Drop ist anschließend in Phase 06 ergänzt.

LauncherMultiForm editiert eine unabhängige Kopie mit Name, Icon, Fehlerpolitik und geordneter Jobliste. Hoch/Runter und eine editorspezifische Drag-Sitzung ändern nur den Entwurf. LauncherJobForm hält Verzögerung/Skip und Arbeitsverzeichnis; der vorhandene LauncherEntryForm editiert das Ziel. Eigene Programmargumente/Arbeitsverzeichnis nur für direkte Programme; Shell-Verknüpfungen behalten eingebettete Einstellungen. Zieltypen sind Werte, keine rekursiven Launcher-Container. Alle verschachtelten Form-, Picker-, Fehler- und Bestätigungsdialoge verwenden LauncherDialogs.

SaveMultiAsync/DuplicateMultiAsync/RemoveMultiAsync benutzen TreeAsync und denselben Repository-Writer strikt revisionsgebunden. Vorbereitende Shortcut-Materialisierung läuft im vorhandenen Writer-Queue-Kontext; unveränderliche verwaltete Kopien erhalten eingebettete Daten. Neue Icons und Referenzen ursprünglicher Entwürfe werden über LauncherDraftSession geschützt. Keine Schemaänderung, Migration oder Bereinigung.

LauncherMultiRunner gehört zum Aggregat, nicht zum Fenster. Start erfasst eine tiefe bestätigte Kopie, setzt den ID-Guard vor dem ersten Await und hält eine unabhängige Ressourcenlease für den Lauf. Dispatcher, Probe und Delay sind injizierbar. Der Hintergrundlauf startet sequentiell, wartet nach jedem nicht abschließenden Auftrag auch bei Skip/fortsetzbarem Fehler, und wartet nie nach dem letzten Auftrag. Default Continue, optional Abort. Gleiche ID blockiert Doppelstart, andere IDs laufen unabhängig. Konfigurationsänderungen betreffen erst den nächsten Lauf; ein geschlossener Mini beeinflusst den Runner nicht.

Produktionsdispatch verwendet den bestehenden injizierten Shell-Startadapter über dedizierte STA-Threads. UI schläft nicht. Prozessprüfung auf Hintergrundtask: Running nur für nachgewiesenen normalisierten EXE-Pfad, NotRunning bei sicher ausbleibendem Treffer, Unknown bei fehlenden Informationen. Kein Name-only-Skip; Unknown und Probe-Fehler starten normal. Websites, Dateien, Ordner und Shell-Verknüpfungen werden nicht als zuverlässig laufende Programme eingeordnet. Pfade unterscheiden keine Profile oder Argumente; der Jobeditor erklärt diese Grenze.

Widget-Löschung und Context.StopAsync stornieren ausstehende Aufträge, ohne bereits gestartete Prozesse anzufassen. Abbruch erfolgt außerhalb des Runner-Locks, damit synchrone Token-Callbacks die aktive Sammlung nicht während ihrer Enumeration ändern. Ressourcenlease bleibt bis zum Laufabschluss; Status/Fortschritt bleiben flüchtig und erzeugen keine Writer-Transaktion. Ein gelöschter einzelner Multi-Eintrag lässt den bereits bestätigten Snapshot weiterlaufen; D08 bindet den Abbruch an Widget-Löschung/App-Ende.

Am Eintrag laufendes Badge und Fortschrittstooltip; Abschlussfehler/Skips kompakt und nur in der eigenen Widget-Familie, bei Bedarf Ergebnisdialog. Erfolgreiche Läufe ohne modale Abschlussmeldung. Ergebnisse enthalten Anzeigenamen und sichere Fehlercodes, keine Argumente, Zielpfade oder Exception-Texte. Shell-Annahme ist keine Garantie für gestartete Betriebsbereitschaft.


## Abschluss Phase 04 und Auftrag Phase 05.0

Die persönliche produktive Gesamtfreigabe von Phase 04 ist erteilt. Externe Datei- und native Shell-/Startmenü-Drops im Jobeditor, Speichern/Abbrechen und tatsächliche Programmstarts sind durch den Benutzer bestätigt. Ergänzend enthalten: vollständige Sprachressourcen und isoliert geprüfter aktivierter Skip-Standard für neue Aufträge; bestehende Werte bleiben erhalten. Siehe QUICKLAUNCHER_20_PHASE_04_COMPLETION_REPORT.md. Phase 05.0 integriert V2 in den regulären parameterlosen Start einschließlich F5/Strg+F5, ohne private Aktivierungsdateien und unter Erhalt sämtlicher Schutzverträge. Die damalige Sperre der Umwandlungsfunktionen ist durch den anschließenden Auftrag 05A/B/C aufgehoben; Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.


## Phase 05.0 – umgesetzte reguläre Startintegration

Siehe [Phase-05.0-Bericht](QUICKLAUNCHER_20_PHASE_05_0_REPORT.md). Alle normalen Startwege verwenden V2 ohne manuelle Parameter. Vorhandene migrierte Profile: geschützter Originalplan, ursprünglicher Ressourcenpfadkontext und bestehende Format-2-Recovery-Bindung werden validiert; keine private Freigabedatei gelesen. Neuinstallation: native, profilgebundene Ursprungs-/Abschlussbelege ohne künstliche Migration. Echte Legacy-Erstübernahme erst nach genauer Vorschau und Bestätigung in der Anwendung. Fehlende/unklare V2-/Recovery-Belege bleiben gesperrt, kein Fallback/Reset/Remigration. Modell bleibt Schema 2; zentraler Writer, Backup, Ressourcenhaltung und Single-Instance-Gate erhalten. Testprofile und Testdiagnosen strikt isoliert. Phase 05.0 persönlich vollständig abgenommen (7/7), Commit aab8696. Phase 05A/B/C anschließend persönlich vollständig abgenommen (14/14), Commit 39f56e0. Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.

## Phase 05A/B/C – bidirektionale Umwandlungen, persönlich abgenommen

Phase 05.0 ist persönlich mit 7/7 Punkten abgeschlossen und als `aab8696` gesichert.
Beide Umwandlungen sind gemeinsam umgesetzt und persönlich mit 14/14 Punkten abgenommen. Regulärer Entwicklungsstart ohne Aktivierungsparameter, kein separater
Kandidat. Siehe [Bericht](QUICKLAUNCHER_20_PHASE_05_REPORT.md) und
[persönliche Checkliste](QUICKLAUNCHER_20_PHASE_05_MANUAL_ACCEPTANCE.md).

R12/R13 und D11: vollständige Inhalte einschließlich Job-IDs, Reihenfolge, Ziele,
Argumente und Ressourcen werden in genau einer revisionsgebundenen zentralen
Strukturtransaktion verschoben. Neue Hüllen erhalten neue IDs. Folder→Widget
übernimmt bestätigte Herkunftsdarstellung, sonst Quellwidgetdarstellung, aktiviert
das neue Widget und platziert es auf der aktuellen Arbeitsfläche. Widget→Folder
bietet andere geeignete Widgets (auch deaktivierte, gekennzeichnet) und tiefe
Zielordner; Vorschau und editierbarer Name, Abbrechen ohne Änderungen. Die Quelle
wird erst nach bestätigtem Commit entfernt/geschlossen. Gezielte 2→1-Auflösung
betrifft nur tatsächliche Entfernung; neu erzeugte leere/einzelne Ordner bleiben.

D11-Befund: bisherige OriginPresentation/OriginGeometry reichen für Aussehen und
Größe, aber nicht für ursprüngliche Widget-ID, Titel, Aktivierung, Sperre,
Erweiterungseigenschaften und ein beim Hüllenwechsel unsichtbares Ordnericon.
Kompatible optionale `Conversion`-Metadaten mit eigenem `FormatVersion=1` ergänzen
diese Informationen, ohne SchemaVersion 2 anzuheben oder Altbestände zu migrieren.
Fehlende Metadaten bleiben beim Schreiben ausgelassen. Provenienz ist keine aktive
Identität; Wiederherstellung erzeugt eine neue Hülle. Herkunft bleibt begrenzt,
keine rekursiv wachsende Historie. Unbekannte Erweiterungsdaten und Metadatenicons
sind in Ressourcenschutz, Backup und expliziter Ressourcenwiederherstellung enthalten.
Ältere Builds sind nach Nutzung der neuen Metadaten kein freigegebener verlustfreier
Schreib-/Rückkehrweg; keine automatische Rücksicherung.

D08 bleibt unverändert: Umwandlung eines Widgets mit aktiver Snapshot-Folge wird
verständlich gesperrt, auch wenn nur ein Unterordner betroffen ist. Reservierung
und Startschutz verwenden dasselbe Runner-Gate; kein Start während des Commits.
Läufe im unveränderten Zielwidget laufen weiter. Keine Programmbeendigung.
Bestätigte Publikation steuert Fenster-/Mini-Abgleich, unklare Speicherung bleibt
gesperrt nach dem bestehenden Recovery-Vertrag. Beide betroffenen Fensterfamilien
werden über LauncherDialogs behandelt, DE/EN/FR/ES/JA sowie Hell/Dunkel unterstützt.

Phase-05-Implementierung, Dokumentation und synthetische Vorschauen sind als 39f56e0 gesichert. Vor persönlicher F5-Prüfung lesende Bestandskompatibilität
und unabhängig verifizierte ruhende Vollsicherung. Zum damaligen Übergabestand war Phase 06 noch nicht implementiert; inzwischen separater Auftrag und isolierte Umsetzung.
Statistikbefund offen, R20/R21 unverändert verpflichtend für Phase 07.

## Persönlicher Abschluss Phase 05 und Auftrag Phase 06

Phase 05A/B/C persönlich vollständig abgenommen (14/14). Die bisherigen Abnahmehalte und Phase-06-Sperren dokumentieren den vorherigen Stand und sind durch diesen Auftrag überholt. Phase 06A/B/C/D gemeinsam beauftragt, regulärer F5-Betrieb bleibt verbindlich. Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt; Statistikbefund und R20/R21 unverändert.

## Phase 06A/B/C/D – einheitliches Drag & Drop

R14 ist gemeinsam isoliert umgesetzt. Normales Drag verschiebt, Strg kopiert;
Modifikatoren werden während des Ziehens und erneut beim tatsächlichen Drop
berücksichtigt. Esc bricht die gesamte Sitzung ab. Hauptwidgets und eigene/fremde
Minis sind gleichberechtigte Quellen/Ziele im selben Kontext. Nativer Windows-OLE-
Pfad mit pro Geste zufälligem Sitzungsnachweis; fremde/abgelaufene interne Formate
werden verworfen und nicht in externe Importe umgedeutet. Explorer-/Startmenü-
Importe behalten ihren bestehenden getrennten Pfad. Der Klick-/Drag-Schwellwert
bleibt erhalten, kein Drag führt einen Starter aus.

Ein zentraler aggregatweiter Commit umfasst Quelle, Ziel, Ordnerbildung und
gezielte Quellordnerauflösung. Aktuelle Revision, unveränderter Quellfingerprint,
stabile Container-/Anker-IDs und gültige Zielposition werden im Writer erneut
geprüft. Keine getrennten Writes und kein Rebase alter Listenindizes. Unverwandte
Revisionen sind nur nach erneuter Identitätsprüfung zulässig. Keine No-op-Writes.
Doppelte Drop-Ereignisse werden anhand der einmal verbrauchten Sitzung gesperrt.

Move erhält Eintrags-/Job-IDs; Copy erzeugt unabhängige tiefe Inhalte mit global
neuen aktiven IDs. D11-Herkunft bleibt unverändert, sichere unveränderliche Dateien
werden weiter gemeinsam referenziert. Keine automatische Quellauflösung bei Copy.
Selbst-/Nachfahrenziele sind für Ordner bei Move und Copy verboten. Bestehende
JSON-/Objekt-/Tiefenbudgets werden vollständig validiert, niemals abgeschnitten.
Fingerprints verwenden dieselben JSON-Tiefenlimits wie das Dokument.

Die sichere Phase-05-Entscheidung wird fortgeführt: widgetübergreifendes Move ist
während einer aktiven Folge des Quellwidgets gesperrt, mit verständlicher Meldung.
Besitzerprüfung und Reservierung verwenden dasselbe Runner-Gate. Innerhalb eines
Widgets ändert sich der Besitzer nicht. Copy ist auch während eines Laufs erlaubt,
erhält neue IDs und keinerlei Fortschritts-/Resultatstatus. Kein Prozessabbruch,
D08 unverändert. Laufende Zielfolgen bleiben erhalten.

Native Move-/Copy-/Forbidden-Cursor, Plus-/Modusvorschau mit Eintragsnamen,
Einfügelinie, Ordnerziel und Ordnerbildungsrahmen geben Feedback. Relevante Mini-
Familien bleiben während des Drags erreichbar; Hover öffnet geschlossene Ordner,
ohne einen bestehenden benötigten Zweig zu ersetzen. Rand und Zentrum behalten
ihre unterschiedlichen Funktionen. Neue Ordner verwenden den bestehenden
Namensdialog und LauncherDialogs für beide betroffenen Familien; gewöhnliche
Move-/Copy-Operationen benötigen keinen Dialog. Nach Bestätigung erfolgt der
bestehende Fensterabgleich; bei Abbruch werden Capture, Cursor und Markierungen
entfernt. DE/EN/FR/ES/JA, Hell/Dunkel und vorhandene DPI-Mechanismen erhalten.

Siehe [Phase-06-Bericht](QUICKLAUNCHER_20_PHASE_06_REPORT.md) und
[persönliche Checkliste](QUICKLAUNCHER_20_PHASE_06_MANUAL_ACCEPTANCE.md).
Vor F5 aktuelle lesende Kompatibilität und unabhängig verifizierte ruhende
Vollsicherung war Voraussetzung der damaligen Übergabe. Inzwischen Phase 06 persönlich 19/19 abgenommen und als 388b997 gesichert.
Historischer Phase-06-Übergabestand: Phase 07 war noch nicht begonnen; Statistikbefund offen, R20/R21 verpflichtend.

## Folgeauftrag Phase 07A/B

Phase 06 persönlich vollständig abgenommen: 19/19 Punkte erfolgreich. Phasen 01–06 funktional persönlich abgeschlossen. Anschließend R20 (einschließlich ursprünglicher Journal-Budget-Fortführung) und R21 gemeinsam beauftragt; früherer Phase-07-Halt insoweit aufgehoben. Vollständige Gesamtabnahme und Release-Vorbereitung erst nach persönlicher Abnahme von 07A/B. Phase 07C/D bleiben gesperrt, Statistikbefund offen. Regulärer F5-Betrieb verbindlich.

## Phase 07A/B – Implementierungsstand zur persönlichen Abnahme

R20 archiviert vollständig abgeschlossene Journalsegmente vor Erschöpfung des aktiven 4096-Budgets. Geschützte Rücklesesicherung, versiegelte Dateiliste, Vorgängerhash, Profilbindung und terminaler Hash/Revision bleiben erhalten; keine Historienlöschung oder permanente Gesamtgrenze. Originaldateien bleiben unverändert. Unterbrechungen der Versiegelung/Veröffentlichung sind nur bei vollständig nachgewiesenen Zuständen fortsetzbar.

R21 diagnostiziert ohne normalen schreibenden Aggregatkontext. Die fünf Schritte Diagnose, Möglichkeiten, Sicherung, Vorschau und Ergebnis bieten ausschließlich belegte Optionen. Exakte alte/neue Transaktionen werden ausdrücklich abgeschlossen, ohne die Mutation zu wiederholen. Expliziter vollständiger Backup-Restore erzeugt einen neuen überprüften Recovery-Checkpoint mit monotoner Revision. Vor jedem Write werden Rohbestand/Belege geschützt gesichert; Wiederaufnahme verwendet denselben eingefrorenen Zielzustand. Unklare, fremde oder widersprüchliche Zustände bleiben gesperrt. Ursprüngliche native beziehungsweise migrierte Herkunft bleibt verbindlich.

Schema 2 und V2-Datenmodell unverändert; zusätzliche append-only Recovery-Metadaten. Nach einem neuen Recovery-Checkpoint ist ein alter Programmstand ohne diese Prüfung kein allgemein sicherer Rückkehrweg. Kein automatischer Restore, Reset, Legacy-Fallback oder Remigration. Gesunder Start bleibt ohne Assistent/Neuspeicherung; Zugriff über Tray oder bei belegter Startsperre unter primärem Instanzbesitz. Kein öffentlicher Testprofil-Override.

Nachweise und Grenzen: [Bericht](QUICKLAUNCHER_20_PHASE_07AB_REPORT.md), [Entscheidungsmatrix](QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md), [persönliche Prüfung A/B](QUICKLAUNCHER_20_PHASE_07AB_MANUAL_ACCEPTANCE.md). R20/R21 sind technisch umgesetzt und isoliert geprüft, jedoch noch nicht persönlich vollständig abgenommen oder öffentlich freigegeben. Keine nachträgliche Statistikreparatur. 07C/D nicht begonnen.

## Persönlicher Abschluss Phase 07A/B und Auftrag 07C

Phase 07A/B persönlich vollständig abgenommen: Bereich A 4/4, Bereich B 11/11. R20 und R21 sind mit 4.504 technischen Release-Checks, 305 Debug-Checks und persönlicher Abnahme als Recovery-Release-Gates geschlossen. Dies ist keine öffentliche Release-Freigabe; Phase 07C ist zur kritischen technischen Gesamtabnahme beauftragt, 07D und Veröffentlichung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.

## Freigegebener Recovery-Neupfad 07C.2B

Der zentrale Writer bleibt unverändert zuständig für Revision, Kandidat, Vorabbackup, Intent, Quellvergleich, Write, Readback und Abschluss. Der Recovery-Neupfad ersetzt Segmentarchive durch zwei selbstständige Generationen mit separatem Dokumentrohwert und Ressourcen. Zwischen ihnen ist ausschließlich das begrenzte aktuelle Journal relevant. Historische Segmente/Heads sind kein normaler Start-/Write-/Restore-Eingang eines umgestellten Profils.

Publikation und Belegfreigabe sind getrennte Zustandsautomaten; ein ausstehender geschützter Freigaberest darf nicht zum erneuten Anwenden einer Benutzeroperation führen. Rollierende Backups werden profilgebunden attestiert und benötigen nach Übernahme keine alten Intents mehr. Getrennte Speicherklassen statt gemeinsamer pauschaler Löschquote; Ressourcenreferenzen und Live-Leases einschließlich kanonischer Aliase schützen die betroffenen Dateien/Pakete. Unbekannte Snapshotdaten und Quarantänen sind geschützte Ausnahmen.

Altleser für gesunde noch nicht umgestellte Profile, Übergang und Diagnose erhalten; kein pauschales Entfernen alter Kompatibilitätswege. Produktionsübergang in dieser Phase technisch gesperrt. [Zustandsmatrix](QUICKLAUNCHER_20_RECOVERY_CHECKPOINT_STATE_MATRIX.md), [Implementierungsbericht](QUICKLAUNCHER_20_PHASE_07C2B_REPORT.md). Schema 2 und D01–D12 unverändert.

## Phase 07C.2C – vorbereiteter, nicht aktivierter Produktivübergang

07C.2B persönlich 9/9 abgenommen und mit allen 45 Dateien als **a940e5b** gesichert. Vier frühere persönliche 07C-Punkte abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung; VM-Neustart bleibt fehlender, nicht mehr verpflichtender Nachweis. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten.

Der vorbereitete reguläre F5-/Ctrl+F5-/Debug-/Release-Pfad bietet den einmaligen Übergang ausschließlich bei separater profil-, bestands-, sicherungs- und buildgebundener Einmalfreigabe sowie ausdrücklicher Dialogzustimmung an. Private Entwürfe unaktiviert/offline, **keine Datei im aktiven Startpfad**. Keine reale Umstellung oder Altbelegfreigabe durch Vorbereitung oder nächsten normalen F5-Start. Zustimmung wird im eingefrorenen Publishintent und anschließend dauerhaft mit Hash in beiden Heads gebunden; Routinebetrieb danach ohne Zusatzargumente oder separate Kandidaten. Aktuelle Lockerung betrifft ausschließlich autorisierte technische Vorbereitung, kein Start/Stop produktiver Instanzen durch Agenten.

Neue 07C.2C-Implementierungs-/Test-/Dokumentationsänderungen separat uncommittet/unstaged zur Review. Konkrete Bestands-, Backup-, Ablauf-, Unterbrechungs-, Downgrade- und Performancebewertung: [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_07C2C_PREPARATION_REPORT.md), [spätere persönliche Kurzabnahme](QUICKLAUNCHER_20_PHASE_07C2C_MANUAL_ACCEPTANCE.md). C-H01 nicht endgültig geschlossen, C-B01 separat offen; 07C.3/07D gesperrt. Auf ausdrückliche produktive Übergangsfreigabe warten. Keine Installation/Versions-/Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push. Späterer vollständiger freigegebener Git-Abschluss bleibt verpflichtend.
