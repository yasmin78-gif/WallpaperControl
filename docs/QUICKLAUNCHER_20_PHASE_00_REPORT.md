# Schnellstarter 2.0 – Abschlussbericht Phase 00

> Freigabe vom 05.12.2026: Phase 00 einschließlich Architektur, Migration, Testkonzept, Phasenplan und D01–D12 vollständig freigegeben. Ausschließlich Phase 01A (Modell, Serialisierung, Validierung und isolierte Tests) ist beauftragt. Phase 01B bleibt gesperrt bis zur manuellen Abnahme. Frühere Freigabevorbehalte im folgenden Phase-00-Stand sind historisch. Visuelle Parameter und technische Schutzbudgets bleiben in den jeweiligen Phasen zu prüfen.

Stand: 05.12.2026. Ergebnis: Bestandsaufnahme und Planung abgeschlossen, manuelle Freigabe ausstehend.

## Ausgangslage und Git

- Repository: `C:\Users\<USER>\source\repos\WallpaperControl`.
- Ausgangsbranch: `codex/marketing-widget-export`.
- Ausgangsstand: `a68f7ac72ab006b095b6d84aaaf4c82e092b519a`.
- `git status --short` war vor Arbeitsbeginn leer; keine vorhandenen uncommitteten Änderungen zu übernehmen.
- Entwicklungsbranch erstellt: `codex/quicklauncher-20-phase-00`.
- Ergebnis umfasst ausschließlich acht neue Dokumente in `docs`; keine Änderungen am produktiven Anwendungscode. Kein Commit, Push, Merge, Installationslauf oder Versionswechsel.

## Kompakte Bestandsaufnahme

Der Launcher verwendet eine flache Liste unveränderlicher `LauncherEntry`-Records mit GUIDs und genau eine `LauncherSettings`-/Fensterinstanz. JSON liegt im Registry-Wert `LauncherWidgetConfiguration`; Widget-ID, Schema-Version, organisatorische Ordner, Multistarter und explizites WorkingDirectory fehlen. Programme, Dateien, Dateisystemordner, HTTP/HTTPS und verwaltete unveränderte `.lnk` werden bereits unterstützt.

Vorhandene Stärken sind die Shell-Anbindung, eigentumsbeschränkte Shortcut-/Icon-Verwaltung, asynchrone Icon-Ladepfade, lokale Ressourcen, DE/EN und weitere Sprachressourcen, Layered-Rendering mit DPI-Skalierung und fokussierte Regressionstests. Pinned Notes zeigen ein wiederverwendbares ID-basiertes Mehrinstanzmuster. Externe Drops sind Copy/Link-Imports mit Bestätigung; internes und widgetübergreifendes Verschieben existiert noch nicht.

## Empfohlene Architektur

Ein versioniertes Gesamtdokument für alle Schnellstarter, gemeinsame Containerstruktur für Widget-Root und Ordner, drei explizite Elementtypen, eigene wertbasierte Multistart-Aufträge. Zentraler validierter Commit mit Revisionen und Backup; Runtime/UI erst nach erfolgreicher Speicherung aktualisieren. Fenster nach Widget-ID abgleichen. Globale Ressourcenreferenzen einschließlich Jobs, Entwürfen und Backups schützen `.lnk`/Icons. Bestehende Desktop-/Theme-/Lokalisierungsmechanismen weiterverwenden.

## Risiken, Grenzen und offene Entscheidungen

- Der alte Parser filtert/kürzt und setzt beschädigtes JSON auf Defaults zurück; Migration muss Rohwerte lesen und sichern.
- Flache Ressourcenbereinigung könnte bei mehreren Containern noch benötigte Dateien löschen; Referenzen globalisieren, bevor Moves freigegeben werden.
- Vorschau, sofortige Inhaltsänderungen und verspätete Favicon-Ergebnisse benötigen einen gemeinsamen Revisionsvertrag.
- Ein gemeinsamer Registry-Wert verhindert getrennte Quellen-/Zielupdates, garantiert allein aber keine nachgewiesene Crash-/Stromausfallsicherheit. Backup-/Fault-Injection-Nachweis ist Voraussetzung späterer Freigabe.
- Universelle Already-running-Erkennung und App-Bereitschaft sind bei Shell-/Browser-/App-Aktivierungen nicht verlässlich; Unknown muss sichtbar und konservativ behandelt werden.
- Geometrie ist heute abgeleitet, nicht frei gespeichert. LegacyLayout erhält bestehende Optik; neue Größe/Icon-Größe benötigen Designabnahme.
- D01–D12 in der Anforderungsliste enthalten konkrete Empfehlungen. Besonders vor 01: V2-/Downgrade-Vertrag, Reparatur beschädigter Altbestände und Aufhebung der alten 100er-Kürzung. Später: Größe/Titel, Ordnergeste, Fehler-/Delay-/Cancel-Verhalten, Startparameterregeln, Konvertierungsdarstellung und Vorschau-Semantik.

## Geplanter Ablauf

01 legt Modell, validierte Persistenz, Backups und Migration. 02 ergänzt Instanzen, Titel, Darstellung und Duplizierung. 03 ergänzt Ordner, Navigation und interne Moves. 04 ergänzt Multistarter samt Dialog/Runner. 05 führt die beiden Konvertierungen ein. 06 ergänzt widgetübergreifende Moves und Last-/Designfeinschliff. 07 schließt sämtliche Regressionen, native Abnahme und Release-Vorbereitung ab. Jede Phase ist im Umsetzungsplan in prüfbare Pakete mit Abhängigkeiten, Risiken, Tests und Abschlussbedingungen gegliedert.

## Prüfung der bestehenden Launcher-Regression

Ausgeführt am 05.12.2026:

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-widget-checks
```

Ergebnis: Exitcode 0, **135 Prüfungen bestanden**. Der Test verwendet isolierte Registry-Schlüssel/temporäre Fixtures und kontrollierte Test-Kindprozesse; keine Migration realer Daten. Abgedeckt sind unter anderem Startziele, `.lnk`-Eigenschaften und Rollback, Icon-/GDI-Lebensdauer, externe Drops, JSON/Registry, Vorschau/Discard und Raster bei 96/192 DPI.

Die Website-Icon-Suite wurde im Quellcode untersucht, in Phase 00 nicht ausgeführt. Kein vollständiger Regressionstestlauf, keine native Desktop-/Mixed-DPI-Handabnahme, kein Benchmark und kein Nachweis der noch nicht implementierten V2-Funktionen. Diese Grenzen sind keine behaupteten Testerfolge.

## Prüfung der Dokumentation und Änderungsgrenze

Acht Dokumente vorhanden, interne Dokumentlinks und genannte Repository-Dateipfade geprüft. `git diff --check` ohne Befund; abschließender Git-Status enthält ausschließlich die unten aufgeführten acht neuen unversionierten Dokumente. Produktivdateien wurden nicht geändert. Test-Buildausgaben sind ignorierte lokale Artefakte.

| Datei | Zweck |
|---|---|
| [QUICKLAUNCHER_20_PROJECT_OVERVIEW.md](QUICKLAUNCHER_20_PROJECT_OVERVIEW.md) | Einstieg und Projektgrenzen |
| [QUICKLAUNCHER_20_CURRENT_STATE.md](QUICKLAUNCHER_20_CURRENT_STATE.md) | Quellcodegestützte Bestandsaufnahme |
| [QUICKLAUNCHER_20_REQUIREMENTS.md](QUICKLAUNCHER_20_REQUIREMENTS.md) | Anforderungen R01–R19, Entscheidungen D01–D12 |
| [QUICKLAUNCHER_20_ARCHITECTURE.md](QUICKLAUNCHER_20_ARCHITECTURE.md) | Technischer Zielentwurf |
| [QUICKLAUNCHER_20_MIGRATION_CONCEPT.md](QUICKLAUNCHER_20_MIGRATION_CONCEPT.md) | Übernahme, Sicherung und Wiederherstellung |
| [QUICKLAUNCHER_20_TEST_CONCEPT.md](QUICKLAUNCHER_20_TEST_CONCEPT.md) | Automatisierte und manuelle Abnahme |
| [QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md](QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md) | Detaillierte Phasen und Abschlussbedingungen |
| [QUICKLAUNCHER_20_PHASE_00_REPORT.md](QUICKLAUNCHER_20_PHASE_00_REPORT.md) | Ergebnis und Prüfgrenzen |

## Freigabehalt

**Die Arbeit hält hier ausdrücklich zur manuellen Freigabe an. Phase 01 wurde nicht begonnen und darf nicht eigenständig begonnen werden.** Die Freigabe sollte die Architektur und D01–D03 einschließen; weitere Entscheidungen sind spätestens vor der jeweils genannten Phase zu treffen.
