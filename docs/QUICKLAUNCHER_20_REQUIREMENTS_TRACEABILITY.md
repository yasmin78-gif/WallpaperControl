# Schnellstarter 2.0 – Anforderungs- und Nachweismatrix

> **Aktueller Stand 07D.3, 08.12.2026:** [WallpaperControl 2.8.0 – Schnellstarter 2.0](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0) stabil auf GitHub veröffentlicht und anonym unabhängig heruntergeladen/verifiziert. Unveränderlicher Release-Commit `30c4f5da73302fef329fdd106aa4310cf72411f0`, annotierter Tag `v2.8.0`; fünf öffentliche Originalassets bytegenau bestätigt. D2-B01/D2-B02 geschlossen. Nachgelagerte Dokumentation darf separat regulär committed/gepusht werden; Tag nicht verschieben. **Website separat beauftragt, keine Website-Dateien oder Deployments.** Produktive Instanz und Benutzerdaten unverändert lassen. Frühere Freigabehalte/NO-GOs unten sind historische Stände.


> Aktueller Auftrag 08.12.2026: 07C.3 akzeptiert; lokale Integration und Release-Vorbereitung **2.8.0** ausdrücklich freigegeben. Vollständiger Featurestand per Fast-forward lokal in `master` integriert (194b9a3), origin/master durch Fetch/Serverabgleich auf 5ffe617 bestätigt. [07D.1](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) · [07D.2](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md). Frühere Halte-/Versions-/Branchangaben unten sind historische Phasenstände. **Keine Veröffentlichungsfreigabe**; nach lokaler Vorbereitung auf 07D.3 warten. Android unverändert 1.1.7, produktive Instanz unverändert weiterlaufen lassen.


> Aktuell 07C.3: **CONDITIONAL GO**, bewerteter Commit `9ec4f4f`. Alle Anforderungen innerhalb der dokumentierten Verträge nachgewiesen; R04/R16/D04 wegen nicht verfügbarer realer Hardwarevarianten teilweise. Keine neue persönliche Wiederholungsabnahme erforderlich. [Endbericht](QUICKLAUNCHER_20_PHASE_07C3_REPORT.md) · [Persönliche Übersicht](QUICKLAUNCHER_20_PERSONAL_ACCEPTANCE_OVERVIEW.md).

> Stand 07.12.2026: **07C.1B produktiv technisch und persönlich 5/5 abgenommen.** Beide normalen Benutzerstarts, reguläres Beenden, zusätzliche ruhende Aufnahme und Neustartvergleich erfolgreich. **C-B01 hinsichtlich des Programmfehlers und C-H01 hinsichtlich der freigegebenen neuen Recovery-Architektur/des regulären Betriebs geschlossen.** Unterbrochene persönliche 07C.2C-Restabnahme abgeschlossen. Keine historische Statistik repariert. OLE-Automationsfehlschlag bleibt akzeptierte Testeinschränkung, VM-Neustart fehlt weiterhin; keine physische Stromausfallsicherheit oder nicht vorhandene Hardware-/DPI-Abnahme behaupten. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_07C1B_PRODUCTION_ACCEPTANCE_REPORT.md).

Aktuelle Ergänzung: R20-N1–N3/R21-N1–N3 im freigegebenen Vertrag technisch/persönlich nachgewiesen; produktiver Restore wurde bewusst nicht getestet. Die folgenden ursprünglichen Phasen-/Prüfzahlen bleiben historische Nachweise und werden nicht als neue Gesamttestzahl ausgegeben.

Endbewertung 07C.3 am 07.12.2026, Commit `9ec4f4f`. Aktive R01–R21 und D01–D12 einschließlich der ergänzten R20-N1–N3/R21-N1–N3, nicht nur Recovery. „Vollständig“ gilt innerhalb der freigegebenen Verträge und ausdrücklich dokumentierten Grenzen; keine formale Fehlerfreiheit oder universelle Hardwaregarantie. „Teilweise“ kennzeichnet konkrete Nachweislücken. Das Gesamtergebnis bleibt getrennt in [Release-Fähigkeit](QUICKLAUNCHER_20_RELEASE_READINESS.md).

Persönliche Nachweise stammen aus den jeweiligen Abschluss-/Abnahmeberichten und den ausdrücklichen Benutzerfreigaben: 01 9/9, 02 14/14, 02D abgeschlossen, 03D 11/11, 03E 12/12, 03F 8/8, 04 produktiv vollständig, 05.0 7/7, 05 14/14, 06 19/19, 07AB A 4/4 und B 11/11. Keine neuen persönlichen Prüfungen durch den Agenten behauptet.

| ID | Vertrag | Technischer Nachweis | Persönlicher Nachweis / Grenze | Stand |
|---|---|---|---|---|
| R01 | `+ Neu` bietet Einzelstarter, Ordner und Multistarter; bestehende Bedienwege bleiben zugänglich | LauncherPhase03Tests; LauncherPhase04Tests | 03/03D 11/11; 04 produktiv abgeschlossen | Vollständig im freigegebenen Vertrag |
| R02 | Einzelstarter starten Programme, Dateisystemordner, HTTP/HTTPS; bestehende Dateien und `.lnk` bleiben nutzbar; Name/Icon, optionale Parameter und Arbeitsverzeichnis | LauncherWidgetTests (135); LauncherWebsiteIconTests (114); LauncherPhase04Tests (332) | 01 9/9; 04 reale Ziele/Startmenü-Drops bestätigt | Vollständig im freigegebenen Vertrag |
| R03 | Benannte Ordner enthalten alle drei Typen einschließlich Unterordner; automatische Vorschau oder eigenes Icon | LauncherPhase03Tests; LauncherPhase03DTests (93); LauncherPhase03ETests (260) | 03D 11/11; 03E 12/12 | Vollständig im freigegebenen Vertrag |
| R04 | Temporäre zusammenhängende Mini-Fensterkaskade für Unterordner; Root und Eltern bleiben sichtbar, automatische Größe/Scrollen, freie Monitorfläche, kein persistierter Mini-Zustand | LauncherPhase03D/03E/03F; synthetische WorkingAreas/DPI; 07C Mini-Soak | 03D/03E/03F abgenommen; reale nicht vorhandene DPI-/Monitorvarianten nicht belegt | Teilweise |
| R05 | Internes Drag & Drop: hinein, heraus und umsortieren; gezieltes Ablegen eines Einzelstarters auf einen anderen erzeugt Ordner; klare Unterscheidung zum Umsortieren | LauncherPhase03Tests; LauncherDragUiTests; LauncherConversionTests.RunDrag (306) | 03D/03E; 06 19/19 | Vollständig im freigegebenen Vertrag |
| R06 | Zyklen, Selbstziele und ungültige Strukturen werden vor jeder Änderung abgewehrt; Kontextmenüs verwalten alle Typen | LauncherDocumentTests (100); LauncherPersistenceTests (92); LauncherPhase03FTests (275) | 03F 8/8; 06 19/19 | Vollständig im freigegebenen Vertrag |
| R07 | Multistarter: Name/Icon, beliebig viele eigenständig gespeicherte Startaufträge, Programme/Ordner/URLs, individuelle Argumente/Arbeitsverzeichnisse | LauncherPhase04Tests (332); 07C 1.000 Aufträge mit Testadaptern | 04 vollständig produktiv abgenommen | Vollständig im freigegebenen Vertrag |
| R08 | Ein Klick startet geordnet; optionale Wartezeit, zuverlässige Already-running-Prüfung, Fehlerstrategie, verständliche Fehlschläge und Tooltip-Übersicht | LauncherPhase04Tests.Runner/Processes; LauncherProcessProbe; 07C Cache-/Race-Test | 04 Reihenfolge/Delay/Skip/Fehler persönlich bestätigt | Vollständig im freigegebenen Vertrag |
| R09 | Asynchron ohne UI-Blockade, Schutz vor parallelem unbeabsichtigtem Wiederholungsstart; eigener Konfigurationsdialog im vorhandenen Design | LauncherPhase04Tests.Cancellation/DispatchBoundary; 07C Abschlussrennen | 04 Mehrfachklick/Unabhängigkeit/Dialoge bestätigt | Vollständig im freigegebenen Vertrag |
| R10 | Keine künstliche Instanzgrenze; stabile Widget-ID, eigener Name, Inhalte/Reihenfolge, Position/Größe, Darstellung, Icon-Größe, optional unsichtbarer Titel | LauncherMultiWidgetTests (70); LauncherDocumentTests 150 Instanzen; 07C 20 native Fenster | 02 14/14; 06 19/19 | Vollständig im freigegebenen Vertrag |
| R11 | Erstellung über Widget-Verwaltung und vollständige Duplizierung mit neuen IDs | LauncherMultiWidgetTests; LauncherAppearanceTests (820); globale ID-Validierung | 02 14/14; 02D abgeschlossen | Vollständig im freigegebenen Vertrag |
| R12 | „Als eigenständiges Widget auslagern“ verschiebt Ordnerinhalte vollständig, entfernt Quellordner und übernimmt Namen; sichtbare Position, ausfallsicher | LauncherConversionTests (371), FolderToWidgetAsync | 05 14/14 | Vollständig im freigegebenen Vertrag |
| R13 | „Als Ordner in anderes Widget verschieben …“ übernimmt Quelltitel/Inhalte und entfernt Quelle erst nach Erfolg; Selbstziel ausgeschlossen, ohne Ziel deaktiviert | LauncherConversionTests (371), WidgetToFolderAsync | 05 14/14 | Vollständig im freigegebenen Vertrag |
| R14 | Drag ohne Modifikator verschiebt; Strg+Drag kopiert; Esc bricht ab. Modifikator während Drag wechselbar, eindeutiges Copy-/Move-Feedback. Innerhalb eines Widgets, zwischen dessen Minis und unabhängigen Widgets; tiefe Ordner-/Multi-Kopien mit neuen IDs; Ordnerauflösung nur nach tatsächlicher Entfernung | LauncherConversionTests.RunDrag (306), LauncherDragSafetyTests/UiTests | 06 19/19 | Vollständig im freigegebenen Vertrag |
| R15 | Farben, Rahmen, Transparenz, Glow und Programmicons bleiben; Ordner/Multistarter unterscheidbar; Menüs/Dialoge passen zum Bestand | LauncherAppearanceTests (820); LauncherUsabilityTests (112); SharedUiTests (30); 07AB UI (92) | 02/02D, 03D–03F, 04, 05, 06, 07AB B 11/11 | Vollständig im freigegebenen Vertrag |
| R16 | DE/EN vollständig; bestehende Skalierung, Positionierung, Darstellung und DPI erhalten; Name „Schnellstarter“ bleibt allgemeine Widget-Bezeichnung | LocalizationResourceTests (12); 5 Sprachen; synthetische DPI 96/120/144/192 | Sprach-/Designabnahmen vorhanden; keine universelle reale Mixed-DPI-/Windows-Matrix | Teilweise |
| R17 | Automatische idempotente Migration bewahrt sämtliche Einträge, Namen, Icons, Ziele, Reihenfolge, Position, Geometrie und Einstellungen; Backup/Restore | LauncherMigrationTests (90); LauncherRegularStartupTests (52); >100 Roh-Einträge; UTF16/Assets/Plan | 01 produktive Migration 9/9; 05.0 7/7; 07AB A 4/4 | Vollständig im freigegebenen Vertrag |
| R18 | Kein Datenverlust bei ungültigen Konfigurationen, Save-/Ressourcenfehlern oder gescheiterten Moves; Neustart stellt bestätigten Zustand her | LauncherPersistence/Completion (92/99), Migration/Recovery-Kills; atomare Moves; Readback | Alle Launcher-Phasen akzeptiert; Statistikursache mit 07C.1B und persönlicher 5/5 geschlossen; historische Datenrettung zurückgestellt | Vollständig im freigegebenen Vertrag |
| R19 | Phase 00 ausschließlich Dokumentation, eigener Branch, keine Benutzer-/Produktivänderung, kein Push/Merge/Versionswechsel; Halt vor Phase 01 | Phase-00-Bericht und Freigabecommit 5b0ab65; reine Dokumentationsphase | Phase 00 ausdrücklich freigegeben | Vollständig im freigegebenen Vertrag |
| R20 | Historischer Recovery-Gatevertrag, fortgeführt durch R20-N1–N3: sichere Journal-Kompaktierung/Archivierung/Checkpoint-Fortführung vor öffentlichem Release; keine dauerhaft unauflösbare Sperre an 4096; alle Schutzverträge erhalten | LauncherRecoveryTests 89; RecoveryCrashTests 60 inklusive echter 4096/4097-Grenze; erneuter Gesamtlauf | 07AB A 4/4 und B 11/11; Gate geschlossen | Vollständig im freigegebenen Vertrag |
| R21 | Fortgeführt durch R21-N1–N3: verständlicher Diagnose-/Wiederherstellungsassistent vor öffentlichem Release; gewöhnliche Fälle ohne Codex/Registry-/Journalmanipulation, fail-closed und ohne stillen Datenverlust | LauncherRecoveryUiTests 92; 5 Sprachen/Designs; erneuter Gesamtlauf; explizite Vorschau/Resume | 07AB A 4/4 und B 11/11; Gate geschlossen | Vollständig im freigegebenen Vertrag |
| D01 | Formatwechsel und Downgrade | LauncherStorage/RegularStartup/RecoveryCheckpoint; Schema-/Herkunfts-/Rohwertprüfungen | 01/05.0/07AB; kein verlustfreies Downgrade zugesagt | Vollständig im freigegebenen Vertrag |
| D02 | Beschädigte Altbestände, doppelte/leere IDs | LauncherLegacyMigrationReader/MigrationPlan; 90 Migrationstests; gespeicherte Reparatur-IDs | 01 Migration 9/9 | Vollständig im freigegebenen Vertrag |
| D03 | Bestehende 100er-Eintragsgrenze | LauncherDocumentTests >100; Migration 150; 07C 1.000 Einträge/20 Widgets | 01/02; technische Budgets statt stiller Kürzung akzeptiert | Vollständig im freigegebenen Vertrag |
| D04 | Größe und Icon-Skalierung | LauncherAppearance/CalendarViewport; 820 Darstellungsprüfungen; synthetische DPI | 02 14/14; echte nicht verfügbare Hardware nicht nachgewiesen | Teilweise |
| D05 | Titel ausgeblendet und Ordnernavigation | LauncherWidgetForm.Mini/Tree; 03D/03E/03F; unsichtbarer Titel | 03D 11/11; 03E 12/12 | Vollständig im freigegebenen Vertrag |
| D06 | Ordnererstellungsgeste | LauncherInternalDrag/GlobalDrag; Dwell/Edge/Center/No-op-Tests | 03/03D/03E; 06 19/19 | Vollständig im freigegebenen Vertrag |
| D07 | Multistart-Fehler und Wartezeit | LauncherMultiRunner; Fake Delay/Probe/Dispatch; Fehler-/Skip-/Abbruchtests | 04 bestätigt | Vollständig im freigegebenen Vertrag |
| D08 | Laufende Aufträge bei Widget-Löschung/App-Ende | LauncherMultiRunner.StopAsync/CancelMissingWidgets; Conversion-Reservierung; Abschlussrennen | 04/05/06 bestätigt; nur ausstehende Starts abbrechen | Vollständig im freigegebenen Vertrag |
| D09 | Startparameter für Shell-Ziele | LauncherMultiTargets.StartInfo; ShellShortcut-/Program-/WorkingDirectory-Prüfungen | 04 bestätigte Zieltypen und Shell-Drops | Vollständig im freigegebenen Vertrag |
| D10 | Fehlerbericht und Already-running-Unklarheit | LauncherProcessProbe; Unknown startet; redigierte Fehlercodes; 07C Offline-Logtest | 04 bestätigt; keine universelle Shell-Prozessidentität behauptet | Vollständig im freigegebenen Vertrag |
| D11 | Darstellung bei Konvertierung | LauncherConversions; Conversion-Metadaten/Assets/ExtensionData; 371 Tests | 05 14/14; 06 Copy/Move bestätigt | Vollständig im freigegebenen Vertrag |
| D12 | Änderungen während geöffneter Einstellungen | LauncherAggregateOperations.PresentationDraft; WidgetEditSession; 820/112/99 Prüfungen | 02/02D/03–06 und 07AB bestätigt | Vollständig im freigegebenen Vertrag |

## Technische Querschnittsnachweise

- Historischer Gesamtlauf `Test.ps1 -Configuration Release`: 9.970 erfolgreiche Checks auf dem damaligen Stand, einschließlich Modell, Persistenz, Migration, Mehrinstanz, Darstellung, Mini-Kaskaden, Multistarter, Umwandlung, Drag & Drop, R20/R21 und gemeinsamer Infrastruktur. Kein vollständiger aktueller Defaultlauf: späterer OLE-Timeout akzeptiert, 8.452 nachfolgende Checks ausdrücklich separater Lauf. Zusatzgruppen und Grenzen im [historischen 07C-Bericht](QUICKLAUNCHER_20_PHASE_07C_REPORT.md); ergänzende aktuelle Builds/Prüfungen im [07C.3-Bericht](QUICKLAUNCHER_20_PHASE_07C3_REPORT.md).
- Modell/ID: globale aktive Widget-/Element-/Job-IDs, kein Sharing/Zyklus, Schema 2, 16 MiB JSON, 100.000 Objekt-/Knotenbudget, 64 Container-/512 JSON-Tiefenbudget; keine Produktkapazitätszusage und kein Abschneiden. D11-Provenienz ist keine aktive Identität.
- Writer: synchroner Store-Mutex, aktuelle Revision/Hash, exklusiver validierter Kandidat, verifizierter Vorzustandsbackup, ein Dokument-Write, unabhängiger alter/neuer Readback, Publikation erst nach Bestätigung. Unklar bleibt gesperrt.
- Ressourcen: GUID-/Root-/No-follow-/Hardlinkprüfungen, globale Referenzen über Widgets/Ordner/Jobs/D11, Draft-/Lauf-/Backup-Leases, unveränderlich geteilte Kopierressourcen. Keine produktive Bereinigung. Fehlende externe Programme oder Dateien werden nicht erfunden.
- R20/R21: alte/neue offene Zustände, native/migrierte Herkunft, beschädigte/fremde/widersprüchliche Belege, fehlende Assets, Archive, wiederholte Prozessabbrüche und eingefrorener Recovery-Zielzustand erneut geprüft. [Zustandsmatrix](QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md) bleibt maßgeblich; keine Stromausfallgarantie.

## Migration, regulärer Start und Downgrade

Frisch/native ohne künstliche Migration; leere Legacy-Konfiguration; gültige Einzelstarter mit eigenen Icons/Shortcuts; fehlende Ziele; 150 Einträge; ID-Reparaturen nach persistiertem Plan; beschädigte/unbekannte Quellen; abgelehnte/unterbrochene Migration; vorhandene V2-Profile und gesperrte Herkunfts-/Recovery-Zustände sind in Migration (90), regulärem Start (52), Completion (99) und Recovery abgedeckt. Die aktuelle Freigabe aus 05.0 konkretisiert R17: vorhandenes gesundes V2 ohne Dialog/Neuspeicherung, echte Legacy-Erstübernahme erst nach konkreter Vorschau/Bestätigung. Keine eigene produktive Migration oder alte EXE gegen das reale Profil.

2.7.0 versteht weder Ordner/Multistarter noch mehrere Widgets oder neue Checkpoints. Der erhaltene Legacy-Wert repräsentiert nur den ursprünglichen Stand. Ein alter Binary-Start ist kein verlustfreier Rückweg und kein autorisierter Restore. Vollständige Sicherung und manuell gesondert bestätigter Rückwechsel müssen Programmstand, Rohwerte, Ressourcen und Herkunft gemeinsam berücksichtigen. Neue Checkpoint-/Archivbelege dürfen nie gelöscht werden, um alte Validierungen zu umgehen. Auch ältere V2-Builds ohne D11/Recovery-Checkpoint-Unterstützung sind kein allgemein sicherer Schreibweg.

## Offene Nachweise und Grenzen

Reale Windows-10-/Mixed-DPI-/Monitorwechsel-/Explorer-/UAC-/Hardware-Medienvarianten sind nicht durch synthetische Geometrie, Fake-Adapter oder frühere allgemeine Abnahmen automatisch nachgewiesen. Native Zwischenablage-End-to-End und echte Audio-/Video-/Android-Gerätebedienung wurden durch diese kurze Abnahme nicht zusätzlich geprüft. Vorhandene Schutzprüfungen bleiben erhalten. OLE-Automationsfehlschlag ist eine akzeptierte Testeinschränkung; fehlender VM-Neustart bleibt dokumentierte Grenze, keine Stromausfallgarantie.

C-B01 (Programmfehler) und C-H01 (freigegebene Recovery-Architektur/regulärer Betrieb) sind mit den technischen und persönlichen 07C.1B-Nachweisen geschlossen. Die frühere 07AB-Abnahme bleibt gültig. Historisch verlorene Statistiken sind nicht rekonstruiert; eine mögliche Datenreparatur ist ein separater, nicht begonnener Auftrag. Aktuelle technische Entscheidung: [CONDITIONAL GO für den regulären 07D-Abschluss](QUICKLAUNCHER_20_PHASE_07C3_REPORT.md); dessen Ausführung/Veröffentlichung benötigt gesonderte Freigabe.

## Geprüfter Dokumentationsbestand

Die Quellfassungen und Hashes des Reviewbestands sind privat protokolliert. Historische Berichte sind zeitgebundene Belege; aktuelle Freigaben stehen in den aktiven Dokumenten und im 07C-Bericht.

- [QUICKLAUNCHER_20_ARCHITECTURE.md](QUICKLAUNCHER_20_ARCHITECTURE.md)
- [QUICKLAUNCHER_20_CURRENT_STATE.md](QUICKLAUNCHER_20_CURRENT_STATE.md)
- [QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md](QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md)
- [QUICKLAUNCHER_20_MIGRATION_CONCEPT.md](QUICKLAUNCHER_20_MIGRATION_CONCEPT.md)
- [QUICKLAUNCHER_20_PHASE_00_REPORT.md](QUICKLAUNCHER_20_PHASE_00_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_01A_REPORT.md](QUICKLAUNCHER_20_PHASE_01A_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_01B_REPORT.md](QUICKLAUNCHER_20_PHASE_01B_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_01C1_REPORT.md](QUICKLAUNCHER_20_PHASE_01C1_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_01C2_REPORT.md](QUICKLAUNCHER_20_PHASE_01C2_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_01C3_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_01C3_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_01C3_MIGRATION_REPORT.md](QUICKLAUNCHER_20_PHASE_01C3_MIGRATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_01C3_PREPARATION_REPORT.md](QUICKLAUNCHER_20_PHASE_01C3_PREPARATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_01C3_RUNBOOK.md](QUICKLAUNCHER_20_PHASE_01C3_RUNBOOK.md)
- [QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_PREPARATION_REPORT.md](QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_PREPARATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md](QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md)
- [QUICKLAUNCHER_20_PHASE_02_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_02_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_02A_REPORT.md](QUICKLAUNCHER_20_PHASE_02A_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_02B_REPORT.md](QUICKLAUNCHER_20_PHASE_02B_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_02C_REPORT.md](QUICKLAUNCHER_20_PHASE_02C_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_02D_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_02D_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_02D_REPORT.md](QUICKLAUNCHER_20_PHASE_02D_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_PREPARATION_REPORT.md](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_PREPARATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md)
- [QUICKLAUNCHER_20_PHASE_03_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_03_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03_COMPLETION_REPORT.md](QUICKLAUNCHER_20_PHASE_03_COMPLETION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_03_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_03_REPORT.md](QUICKLAUNCHER_20_PHASE_03_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03D_ACCEPTANCE_REPORT.md](QUICKLAUNCHER_20_PHASE_03D_ACCEPTANCE_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03D_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_03D_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03D_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_03D_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_03D_REPORT.md](QUICKLAUNCHER_20_PHASE_03D_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03E_ACCEPTANCE_REPORT.md](QUICKLAUNCHER_20_PHASE_03E_ACCEPTANCE_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03E_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_03E_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03E_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_03E_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_03E_REPORT.md](QUICKLAUNCHER_20_PHASE_03E_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03F_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_03F_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_03F_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_03F_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_03F_REPORT.md](QUICKLAUNCHER_20_PHASE_03F_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md](QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_04_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_04_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_04_COMPLETION_REPORT.md](QUICKLAUNCHER_20_PHASE_04_COMPLETION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_04_EDITOR_DROP_ACTIVATION_REPORT.md](QUICKLAUNCHER_20_PHASE_04_EDITOR_DROP_ACTIVATION_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_04_EDITOR_DROP_REPORT.md](QUICKLAUNCHER_20_PHASE_04_EDITOR_DROP_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_04_REPORT.md](QUICKLAUNCHER_20_PHASE_04_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_04_START_MENU_DROP_REPORT.md](QUICKLAUNCHER_20_PHASE_04_START_MENU_DROP_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_05_0_REPORT.md](QUICKLAUNCHER_20_PHASE_05_0_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_05_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_05_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_05_REPORT.md](QUICKLAUNCHER_20_PHASE_05_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_06_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_06_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_06_REPORT.md](QUICKLAUNCHER_20_PHASE_06_REPORT.md)
- [QUICKLAUNCHER_20_PHASE_07AB_MANUAL_ACCEPTANCE.md](QUICKLAUNCHER_20_PHASE_07AB_MANUAL_ACCEPTANCE.md)
- [QUICKLAUNCHER_20_PHASE_07AB_REPORT.md](QUICKLAUNCHER_20_PHASE_07AB_REPORT.md)
- [QUICKLAUNCHER_20_PROJECT_OVERVIEW.md](QUICKLAUNCHER_20_PROJECT_OVERVIEW.md)
- [QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md](QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md)
- [QUICKLAUNCHER_20_REQUIREMENTS.md](QUICKLAUNCHER_20_REQUIREMENTS.md)
- [QUICKLAUNCHER_20_TEST_CONCEPT.md](QUICKLAUNCHER_20_TEST_CONCEPT.md)

## Nachweise für den freigegebenen Ersatzvertrag 07C.2B

| Vertrag | Implementierung | Gezielter Nachweis | Persönlich |
|---|---|---|---|
| R20-N1 | LauncherRecoveryBasis; Journal.RequireWritable/Basis-Auswahl | echte 4096-Abschlüsse über zwei vollständige Wechsel; gleiche Revision, kein Replay; wiederholte Checkpoints | 07C.2B persönlich 9/9; Produktivübergang technisch bestätigt, Diagnose-/Betriebs-/Neustartabnahme 07C.1B kombiniert 5/5 abgeschlossen |
| R20-N2 | BasisWire + document.raw; zwei Slots + published; Publish-/Releaseintents | zwei vollständige Generationen; verweigerter Zugriff auf alle Altquellen; reale Prozessabbrüche und wiederholter Abbruch mit eingefrorener Generation | 07C.2B persönlich 9/9; Produktivübergang technisch bestätigt, Diagnose-/Betriebs-/Neustartabnahme 07C.1B kombiniert 5/5 abgeschlossen |
| R20-N3 | BackupStore getrennte Normalquote; ResourceGuard; MeasureStorage | 20 Normalpakete plus geschütztes Migrationsoriginal; letzte gute Sicherung, Leases/Aliase, unbekannte Ausnahmen, vollständig gezähltes Inventar | 07C.2B persönlich 9/9; Produktivübergang technisch bestätigt, Diagnose-/Betriebs-/Neustartabnahme 07C.1B kombiniert 5/5 abgeschlossen |
| R21-N1 | RecoveryService.Basis + Catalogue/Exact-Recovery | attestierter Restore nach Daten-/Ressourcenbeschädigung und bei unzugänglichen Altquellen; vorbereitete gleichrevisionige Sicherung nur explizit attestieren | 07C.2B persönlich 9/9; Produktivübergang technisch bestätigt, Diagnose-/Betriebs-/Neustartabnahme 07C.1B kombiniert 5/5 abgeschlossen |
| R21-N2 | bestehende RecoveryForm; neue Übergangszustimmung | 15 UI-Prüfungen; deutsch/englisch hell/dunkel; nicht vorangekreuzte Zustimmung; bestätigte Basis/Journalanzahl und ungeklärten Status verständlich anzeigen; gesunder regulärer Fixturestart, fremde/fehlende/widersprüchliche Köpfe sperren | 07C.2B persönlich 9/9; Produktivübergang technisch bestätigt, Diagnose-/Betriebs-/Neustartabnahme 07C.1B kombiniert 5/5 abgeschlossen |
| R21-N3 | eingefrorene BasisAction + Safety; Quell-/Ressourcenvergleich; CompletedSafetyFiles | 109 Kernprüfungen; unterbrochener Restore exakt fortsetzen, Alt-/Neu-Abschluss bei ausstehender Freigabe ohne Replay; unbekannte gültig aussehende Schreibausgänge sperren Freigabe; unbekannte/quarantänisierte Daten erhalten; nur bekannte abgeschlossene Belege freigeben | 07C.2B persönlich 9/9; Produktivübergang technisch bestätigt, Diagnose-/Betriebs-/Neustartabnahme 07C.1B kombiniert 5/5 abgeschlossen |

Exakte finale Gruppenzahlen, Messgrenzen und offene VM-/physische Nachweise im [07C.2B-Bericht](QUICKLAUNCHER_20_PHASE_07C2B_REPORT.md). Frühere R20/R21-Zeilen dokumentieren die gültige historische AB-Abnahme; sie sind kein persönlicher Nachweis dieser neuen Architektur. C-B01 und Release-NO-GO bleiben davon getrennt.

## Historischer Vorbereitungsstand 07C.2C (Abschluss im Bericht 07C.1B)

07C.2B persönlich 9/9 abgenommen und mit allen 45 Dateien als **a940e5b** gesichert. Vier frühere persönliche 07C-Punkte abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung; VM-Neustart bleibt fehlender, nicht mehr verpflichtender Nachweis. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten.

Der vorbereitete reguläre F5-/Ctrl+F5-/Debug-/Release-Pfad bietet den einmaligen Übergang ausschließlich bei separater profil-, bestands-, sicherungs- und buildgebundener Einmalfreigabe sowie ausdrücklicher Dialogzustimmung an. Private Entwürfe unaktiviert/offline, **keine Datei im aktiven Startpfad**. Keine reale Umstellung oder Altbelegfreigabe durch Vorbereitung oder nächsten normalen F5-Start. Zustimmung wird im eingefrorenen Publishintent und anschließend dauerhaft mit Hash in beiden Heads gebunden; Routinebetrieb danach ohne Zusatzargumente oder separate Kandidaten. Aktuelle Lockerung betrifft ausschließlich autorisierte technische Vorbereitung, kein Start/Stop produktiver Instanzen durch Agenten.

Neue 07C.2C-Implementierungs-/Test-/Dokumentationsänderungen separat uncommittet/unstaged zur Review. Konkrete Bestands-, Backup-, Ablauf-, Unterbrechungs-, Downgrade- und Performancebewertung: [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_07C2C_PREPARATION_REPORT.md), [spätere persönliche Kurzabnahme](QUICKLAUNCHER_20_PHASE_07C2C_MANUAL_ACCEPTANCE.md). C-H01 nicht endgültig geschlossen, C-B01 separat offen; 07C.3/07D gesperrt. Auf ausdrückliche produktive Übergangsfreigabe warten. Keine Installation/Versions-/Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push. Späterer vollständiger freigegebener Git-Abschluss bleibt verpflichtend.

## Ergänzender Integrationsnachweis 07C.3

| Vertrag | Endstand und technische Nachweise | Persönliche Nachweise | Status |
|---|---|---|---|
| Statistik-Integration | Load vor MainForm-Verbrauchern, vollständige Daten-/Kodierungsvalidierung, Schreibschutz/Backup/Konflikt/Bestätigungsdialoge; 07C.1B 4.249 Assertions, aktuelle Sicherheit 153 und Consumer 140 jeweils Debug/Release | Kombinierte 07C.1B/2C 5/5, zwei normale Benutzerstarts mit Datenerhalt und Tracking-Anfängen | Verursachender Fehler C-B01 geschlossen; historische Datenrettung optional zurückgestellt |
| R20-N1–N3/R21-N1–N3 | Aktuelle Checkpoint-, Fortführungs-, UI- und Übergangsvorbereitungsgruppen zusätzlich zu Plateau-/4096-/Abbruchnachweisen aus 07C.2B | 07C.2B 9/9 und kombinierte 5/5 | Im freigegebenen begrenzten Vertrag nachgewiesen; kein produktiver Restore und keine Stromausfallgarantie |

Aktuelle Fokusläufe 25 Gruppen/2.191 Assertions: [Prüfdaten](validation/quicklauncher-07c3/check-summary.json). Einmaliger ergänzender Phase-04-Timeout bleibt dokumentiert, anschließend derselbe unveränderte isolierte Aufruf sequenziell 332/332 erfolgreich. Kein aktueller vollständiger Defaultlauf behauptet. Keine neue persönliche Wiederholungsabnahme abgeleitet.
