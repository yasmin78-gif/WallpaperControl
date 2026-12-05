# Schnellstarter 2.0 – Umsetzungsplan

> Freigabe vom 05.12.2026: Phase 00 einschließlich Architektur, Migration, Testkonzept, Phasenplan und D01–D12 vollständig freigegeben. Ausschließlich Phase 01A (Modell, Serialisierung, Validierung und isolierte Tests) ist beauftragt. Phase 01B bleibt gesperrt bis zur manuellen Abnahme. Frühere Freigabevorbehalte im folgenden Phase-00-Stand sind historisch. Visuelle Parameter und technische Schutzbudgets bleiben in den jeweiligen Phasen zu prüfen.

Stand: 05.12.2026. Jede Phase endet mit prüfbarem Bericht; Phase 01 ist noch nicht freigegeben.
Anforderungs-IDs: [Anforderungen](QUICKLAUNCHER_20_REQUIREMENTS.md). Testgruppen: [Testkonzept](QUICKLAUNCHER_20_TEST_CONCEPT.md).

## Phase 00 – Bestandsaufnahme und Architekturplanung

- **Ziel:** Quellcodegestützte Entscheidungsbasis ohne Produktänderung (R19).
- **Komponenten:** Launcher, WidgetManager/-Settings/-Editor, Designs, Lokalisierung, Regressionstests und `docs`.
- **Arbeitspakete:** Git-Zustand prüfen/Branch erstellen; Istmodell und Querverbindungen erfassen; Anforderungen, Architektur, Migration, Tests und Phasen planen; acht Dokumente prüfen.
- **Abhängigkeiten:** Zugriff auf lokalen versionierten Quellcode; keine spätere Phase vorausgesetzt.
- **Risiken:** Annahmen mit implementiertem Verhalten verwechseln; Installationsstand kann vom Repository abweichen.
- **Automatisiert:** Bestehenden fokussierten Launcher-Test ausführen; Dokumentpfade/Links und Diff-Grenze prüfen.
- **Manuelle Abnahme:** Dokumente decken vollständigen Auftrag ab, offene D01–D12 sind sichtbar, keine Produktionsdateien geändert.
- **Abschluss:** Dokumente und Bericht vorgelegt, Git-Status gemeldet; ausdrücklicher Halt zur manuellen Freigabe.

## Phase 01 – Datenmodell, Persistenz und Migration

- **Ziel:** Verlustfreier versionierter Datenbestand als sichere Grundlage (R02, R06, R17, R18).
- **Komponenten:** `LauncherSettings`, `WidgetSettings`, neuer Repository-/Operations-/DTO-Code, Shortcut-/Icon-Referenzen, Test-Fixtures; zunächst Adapter zur bestehenden Einzelansicht.
- **Arbeitspakete 01a:** Discriminator-Modell, Container, Ziel-/Auftragswerte, IDs, tiefe Kopien, Validator und Roundtrip; unbekannte Knoten/Versionen erhalten, Budgetfehler melden.
- **Arbeitspakete 01b:** Ein zentraler Writer/Revision, Gesamtdokument-Commit, Backup/Restore und Fehler-Injektion; alle Launcher-Schreibwege anbinden, keine fremden Konfigurationen in Launcher-Commit schreiben.
- **Arbeitspakete 01c:** Rohdatenmigration, stabiler Migrationsplan, LegacyLayout und Asset-Sicherung; unterbrochene Migration, Readback/unklaren Commit und Downgrade-Vertrag absichern. Bestehende UI über verlustfreien Adapter auf erste Legacy-Instanz; keine flache Projektion zurückspeichern.
- **Abhängigkeiten:** Manuelle Freigabe Phase 00 sowie D01–D03; technischer Commit-/Backup-Prototyp vor UI-Erweiterung.
- **Risiken:** Stille Parserkürzung, Ressourcenlöschung, unbekannte Daten, Crash-Lücke, doppelte Autorität durch alte Writer.
- **Automatisiert:** MIG, SER, TREE, TX, REC, ICON und bestehende Launcher-Regression; alle Felder/Bytes und ID-Idempotenz vergleichen.
- **Manuelle Abnahme:** Synthetischer Altbestand sieht unverändert aus und funktioniert; Neustart/Restore ohne verlorene Daten; keine echten Benutzerdaten im Test.
- **Abschluss:** Roundtrip/Fehlermatrix grün, keine stillen Verluste, ein Writer, dokumentiertes Schema und Restore-Verfahren; 01a/b/c jeweils separat prüfbar.

## Phase 02 – Mehrere Widgets und individuelle Darstellung

- **Ziel:** Unabhängige Instanzen mit stabiler ID, Namen und vollständiger Duplizierung (R10, R11, R15, R16).
- **Komponenten:** `WidgetManager.Launcher` und allgemeine Lifecycle-/Suspension-Stellen, `LauncherWidgetForm`, Launcher-Einstellungsseite, `WidgetEditSession`, MainForm-Navigation, Lokalisierung.
- **Arbeitspakete 02a:** Dictionary nach ID, Create/Delete/Enable/Disable, Verwaltungsauswahl, ID-basierte Callbacks, Desktop-Registrierung/Dispose aller Instanzen.
- **Arbeitspakete 02b:** Instanztitel, ShowTitle, Icon-Größe, eigene logische Geometrie und LegacyLayout; Preferred-Position vs. temporäre Sichtbarkeit; Darstellungs-Overlay pro Instanz und D12-Semantik.
- **Arbeitspakete 02c:** Vollständige tiefe Duplizierung inklusive neuer IDs und sicher geteilter Assets; globale Favicon-Patches statt alter Listen-Snapshots.
- **Abhängigkeiten:** Phase 01, D04/D12; keine künstliche PinnedNote-Kapazitätsgrenze übernehmen.
- **Risiken:** Einzelinstanz-Felder in Theme/Power/Preview übersehen; Discard belebt gelöschte Instanzen; DPI-/Geometry-Regression.
- **Automatisiert:** INST, ID, UI, ICON, DPI, L10N, REG; Strukturänderungen bei offener Vorschau und verspätete Icon-Antworten.
- **Manuelle Abnahme:** Mehrere Widgets mit unterschiedlichen Titeln/Layouts nach Neustart unabhängig; Duplikat separat editierbar; Titel aus, alle Stile und Mixed-DPI; Desktop-/Power-Verhalten aller Instanzen.
- **Abschluss:** Sämtliche Launcher-Lifecycle-Pfade iterieren über IDs, keine Eininstanz-Annahmen, Legacy-Darstellung erhalten, Darstellung/Struktur-Speichervertrag dokumentiert.

## Phase 03 – Ordner, Navigation und internes Drag & Drop

- **Ziel:** Verschachtelte Container im bestehenden Fenster sicher organisieren (R01, R03–R06).
- **Komponenten:** Container-Operationen, `LauncherWidgetForm`, Kontextmenüs, Header/Hit-Tests, Icon-Vorschau, Verwaltungsliste und Ressourcenindex.
- **Arbeitspakete 03a:** `+ Neu`-Auswahl, Ordnerdialog/Edit/Delete, eigener oder zusammengesetzter Icon, Navigation/Zurück/Ordnerkopf und Scrollzustände.
- **Arbeitspakete 03b:** Klick-vs.-Drag-Schwelle, internes Payload, Reorder, Hinein/Heraus, Zielprüfung und Escape; Modelloperationen unabhängig von UI testen.
- **Arbeitspakete 03c:** Gezielte Single-auf-Single-Ordnererstellung, eindeutige Rand-/Mitte-Vorschau, Auto-Scroll, Navigation nach Move/Delete reparieren.
- **Abhängigkeiten:** Phase 01/02 und D05/D06. Multistarter-Typ im Modell vorhanden; dessen Ausführung folgt in 04.
- **Risiken:** MouseDown startet beim Drag; falsche Indexkorrektur; rekursive Vorschau; unklare Geste; ausgeblendeter Titel verhindert Navigation.
- **Automatisiert:** TREE, DND, UI, ICON, DPI, L10N; Invarianten/randomisierte Moves sowie Abbruch ohne Persistenzänderung.
- **Manuelle Abnahme:** Tiefe Ordner, Herausziehen und Sortieren klar verständlich; keine neuen Navigationsfenster; keinerlei Start während Drag; Dateiordner-Startziel eindeutig von Container unterscheidbar.
- **Abschluss:** Alle Container-Operationen validiert, Kreisstrukturen unmöglich, Ordnererstellung und Umsortieren visuell abgenommen, Kontexte vollständig lokalisiert.

## Phase 04 – Multistarter und Startkonfiguration

- **Ziel:** Eigenständige Aufträge zuverlässig geordnet ausführen (R02, R07–R09).
- **Komponenten:** Startziel-Adapter, neuer ExecutionService/ProcessIdentity-Adapter, Multistarter-Dialog, Einzelstarter-Dialog, Tooltip und Ergebnisanzeige.
- **Arbeitspakete 04a:** Gemeinsamer Ziel-Editor, individuelle Icons aller Typen und optionales WorkingDirectory; `.lnk`-Kompatibilität; Jobliste mit beliebiger Anzahl, Reihenfolge und Delay.
- **Arbeitspakete 04b:** Sequenzieller asynchroner Runner, Cancellation, Guard, Continue/Abort und zusammengefasste verständliche Ergebnisse; bei laufendem Auftrag Änderungen erst für nächsten Start.
- **Arbeitspakete 04c:** Tri-State-Prozessidentifikation mit Pfadvergleich und Unknown-Fallback, Tooltip-Übersicht, DE/EN und vorhandenes Dialogdesign.
- **Abhängigkeiten:** Phase 01–03 und D07–D10; Windows-/COM-Dispatch anhand isolierter Starttests festlegen.
- **Risiken:** Startreihenfolge mit App-Bereitschaft verwechseln; Prozessnamen falsch matchen; UI blockieren; bereits gestartete Prozesse unbeabsichtigt beenden; Assetreferenzen nach Single-Löschung verlieren.
- **Automatisiert:** MULTI, START, ICON, UI, L10N, REG; Fake-Zeit/-Prozesse, kontrollierte Kindprozesse, Guards auch nach Fehler/Cancel frei.
- **Manuelle Abnahme:** Ein Klick mit gemischten Aufträgen, Fehlerfortsetzung/-abbruch, Mehrfachklick, Tooltip, lange Liste und Editor im bisherigen Design; Unknown führt nachvollziehbar zum Start.
- **Abschluss:** Keine UI-Blockierung durch eigene Warte-/Startlogik, unabhängige persistente Jobs, nachvollziehbare Resultate und technische Prozessgrenzen dokumentiert.

## Phase 05 – Ordner und Widgets umwandeln

- **Ziel:** Beidseitige verlustfreie Verschiebung in einem Commit (R12, R13).
- **Komponenten:** Operationsschicht, Kontext-/Widget-Menüs, Zielauswahl, Instanzabgleich und Positionsberechnung.
- **Arbeitspakete 05a:** Auslagern eines Ordners, neue sichtbare Instanz, Name/Kindreihenfolge/IDs/Icons erhalten; Quellordner in demselben Kandidaten entfernen.
- **Arbeitspakete 05b:** Widget in anderes Widget einlagern; Quelltitel als Ordnername, Quellinstanz nach bestätigtem Commit entfernen; Menü deaktivieren ohne Ziel und Selbstziel ausschließen.
- **Arbeitspakete 05c:** Darstellungs-/Herkunftsmetadaten nach D11 und Fehler-/Restart-Abnahme; UI-Neuaufbau bei Fehler nach bereits bestätigtem Commit.
- **Abhängigkeiten:** Phase 01–04 und D11; Backup und globale Ressourcenreferenzen zwingend vorher vorhanden.
- **Risiken:** Quelle zu früh schließen/löschen; Ziel verschwindet zwischen Auswahl und Commit; Backup ohne Assets; inkonsistente UI nach Commit.
- **Automatisiert:** CONVERT, TX, REC, ICON, ID; Fehler vor/jenseits jeder Grenze und Roundtrip Ordner→Widget→Ordner mit erlaubten neuen Hüllen-IDs.
- **Manuelle Abnahme:** Leere/volle/tiefe Inhalte aller Typen und sämtliche Sortierungen nach Neustart erhalten; sichtbare Position; kein Ziel/Fehler lässt Original intakt.
- **Abschluss:** Beide Richtungen atomar auf Dokumentebene, genau eine autoritative Kopie, wiederherstellbarer Zustand und klare Menüs.

## Phase 06 – Widgetübergreifendes Drag & Drop und Feinschliff

- **Ziel:** Dieselben Move-Regeln widgetübergreifend ohne Duplikate anwenden (R14–R16).
- **Komponenten:** Drag-Controller/Payload, alle Launcher-Fenster, Operationsschicht, gemeinsamer Icon-Cache und Interaktionsfeedback.
- **Arbeitspakete 06a:** Sitzungsgesicherte Cross-Widget-Payload, Quelle/Ziel nach ID, Drop in Unterordner und aus Ordnern; Revisionskonflikte und doppelte Zustellung behandeln.
- **Arbeitspakete 06b:** Zielnavigation/Auto-Scroll, konsistente Preview, Lock/Suspension und Fensterverlust; externe Copy/Link-Imports getrennt erhalten.
- **Arbeitspakete 06c:** Sichtbarkeitsorientiertes Rendering, Cache-Leases/LRU, begrenzte Worker, Ordner-Vorschau-Budget, Lastmessung, Lokalisierungs-/DPI-Feinschliff.
- **Abhängigkeiten:** Phase 03-Move-Controller, 05-Transaktionen und alle Elementtypen aus 04.
- **Risiken:** Interne Moves als externe Datei-Moves behandeln; stale Payload; doppelte Verarbeitung; GDI-/Downloadwachstum; UI wird bei tiefen Bäumen langsam.
- **Automatisiert:** DND, TX, TREE, ICON, PERF, DPI, L10N, REG; Lastprofile und randomisierte widgetübergreifende Operationsfolgen.
- **Manuelle Abnahme:** Drag zwischen mehreren Monitoren/Widgets und Unterordnern; Escape/fehlendes Ziel ohne Änderung; visuelles Feedback eindeutig, Explorer-Verhalten erhalten.
- **Abschluss:** Alle Move-Szenarien unter demselben Commit-Vertrag, keine versehentlichen Duplikate, Lastbudgets und Messwerte dokumentiert, kein Ressourcenwachstum im Wiederholungstest.

## Phase 07 – Gesamtabnahme und Release-Vorbereitung

- **Ziel:** Den vollständigen Auftrag einschließlich Bestandskompatibilität nachweisen.
- **Komponenten:** Gesamter Launcher und unmittelbar berührte Widget-Infrastruktur, Regressionstest-Runner, Benutzer-/Release-/Restore-Dokumentation.
- **Arbeitspakete 07a:** Requirement→Test-Nachweis schließen, vollständige Regression und Release-Build, Migration aus allen synthetischen Altvarianten und Crash-/Restore-Matrix wiederholen.
- **Arbeitspakete 07b:** Manuelle Desktop-/Mixed-DPI-/Design-/DE/EN-/Explorer-/Power-Abnahme, Langlauf/GDI/Performance; Downgrade in isoliertem Profil prüfen.
- **Arbeitspakete 07c:** Dokumentation und bekannte technische Grenzen aktualisieren; reproduzierbare Release-Checkliste und offene Befunde bewerten. Veröffentlichung/Installation/Versionsanhebung nur durch separate spätere Freigabe.
- **Abhängigkeiten:** Phasen 01–06 abgeschlossen, D01–D12 entschieden, Referenzhardware/Budgets festgelegt.
- **Risiken:** Native Umgebungsunterschiede, nicht getestete Altbestände, unvollständiges Backup oder scheinbar erfolgreiche Shell-Starts.
- **Automatisiert:** Alle Matrixgruppen, bestehender vollständiger Runner und Release-Build; keine entschärften oder still ausgelassenen Bestandsprüfungen.
- **Manuelle Abnahme:** Sämtliche acht Schritte des Testkonzepts mit protokolliertem Ergebnis; keine Datenintegritäts-/Migrationsblocker; Bedienung und Designsprache bestätigt.
- **Abschluss:** Alle R01–R19 nachgewiesen oder ausdrücklich freigegebene Einschränkung dokumentiert; Restore praktisch verifiziert; Review und manuelle Release-Freigabe ausstehend bzw. erteilt. Kein automatischer Merge/Push.

## Abhängigkeitskette und Arbeitsreihenfolge

`00-Freigabe → 01a → 01b → 01c → 02a/b/c → 03a/b/c → 04a/b/c → 05a/b/c → 06a/b/c → 07`.
Innerhalb jeder Teilphase Datenoperationen vor UI anbinden und Fehlerfälle vor nächster Funktion abschließen. Phase 05 und 06 verwenden die in 01 eingeführte Transaktionslogik; keine jeweils neue Speicher-/Move-Architektur entwickeln. Aufwandszahlen erst nach Phase-01-Prototyp und Produktentscheidungen schätzen; hier wird keine unbelegte Kalenderzusage gemacht.

## Aktueller Ausführungsstand und Branch-Konvention (05.12.2026)

Phase 00 und 01A vollständig freigegeben, einschließlich D01–D12 und technischer
Modellschutzbudgets. Phase 01A als `827460c` gesichert. Phase 01B ist implementiert und wartet
auf manuelle Freigabe; siehe QUICKLAUNCHER_20_PHASE_01B_REPORT.md.
Phase 01C bleibt bis zur manuellen Abnahme gesperrt.

Aktiver Entwicklungsbranch: `feature/quicklauncher-20-phase-01`.
Dokumentationsbranch: `feature/quicklauncher-20-phase-00`.
Geerbter Ausgangsbranch: `feature/marketing-widget-export`; dessen Marketing-
Änderungen sind vor späterer Integration gesondert zu prüfen. Die lokalen
Umbenennungen haben keine Commit-IDs oder Abstammungen geändert. Remote-Branches
wurden nicht geändert. Neue Branches verwenden `feature/`, `fix/`, `refactor/`,
`docs/` oder `release/` gemäß AGENTS.md. Historische Berichte bleiben unverändert.
