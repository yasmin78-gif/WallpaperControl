# Schnellstarter 2.0 – Vorbereitung der produktiven Mehrinstanzabnahme

Stand: 05.12.2026. **Vollständig vorbereitet; separate manuelle Wechsel-Freigabe ausstehend.**
Der bisherige Prozess wurde nicht beendet, der Kandidat nicht produktiv gestartet.
Keine Phase 03. Private Einzelbelege, Rohdaten, Bilder und Freigaben außerhalb Git.

## Freigabe und Commit Phase 02C

Phase 02C ist auf Grundlage des Berichts, vier Vorschauen, Messdaten und Runbook
isoliert freigegeben. Ausschließlich ihre 33 eindeutig zugehörigen Dateien
inklusive dokumentierter Freigabe und ergänzter aktiver Projektplanung gesichert:

`63e93192dfd8b4e9b06106b77200bb1f6aa3607d`

`feat: complete approved launcher phase 02 and release safety planning`

Branch unverändert `feature/quicklauncher-20-phase-02`. Danach Arbeitsbaum sauber.
Kein Merge, Rebase oder Push. Die nachfolgenden Vorbereitungsergebnisse sind
separate uncommittete Dokumentation; kein weiterer Anwendungscode geändert.

## Verbindliche Anforderungen für Phase 07

R20 sichere Journal-Kompaktierung/Archivierung/Checkpoint-Fortführung und R21
benutzerfreundlicher Diagnose-/Wiederherstellungsassistent sind als verpflichtende
Release-Gates in Anforderungen, Implementierungsplan und aktiven Planungen
verankert. Vor öffentlichem Release darf 4096 nicht zu dauerhaft unauflösbarer
Schreibsperre führen; gewöhnliche Recovery-Fälle müssen ohne Codex, manuelle
Registry-Bearbeitung oder Journalmanipulation behandelbar sein. Alle bestehenden
Schutzverträge bleiben erhalten. **Jetzt nur dokumentiert, nichts davon vorgezogen
implementiert.** Gesonderte Phase-07-Freigabe bleibt erforderlich.

## Tatsächlich festgestellter Ausgangsstand

| Gegenstand | Lesendes Ergebnis |
| --- | --- |
| Laufender Prozess | Eine bisherige separate Phase-01-V2-Instanz; SID/geladenes Profil, Startbefehl und Verzeichnis privat eindeutig festgestellt |
| Separater Ausgangsrelease | Bisheriger eingefrorener normaler 2.7.0.0-Stand, 475 Dateien; vollständig erhalten |
| Installierte Version | 2.7.0.0 / Produkt 2.7.0, unverändert |
| Aktiver V2-Bestand | Schema 2, Revision 2, ein Widget mit allen 11 Einträgen |
| Ziele | Sieben Shell-Verknüpfungen, drei Programme, eine Website; keine Ziele/Argumente im Git-Bericht |
| Legacy | Original-Rohwert mit NativeKind erhalten; Quellhash entspricht Migrationsherkunft und bisheriger Freigabe |
| Herkunft | Abgeschlossene Migration, passender Anker und geschützter Originalplan/ContextHash |
| Ressourcen | Acht eigene Referenzen, vollständig vorhanden, keine fehlende eigene Ressource |
| Backups | Drei validierte Pakete: ein geschütztes Legacy-Original und zwei normale V2-Pakete, Revisionen 0 und 1 |
| Gleichrevisionsbackups | Keine bei aktuellem Stand Revision 2 |
| Recovery | Kein produktives Recovery-Verzeichnis, keine offene produktive Journaltransaktion festgestellt |
| Bestehende Freigabe | Format 1, unverändert und separat erhalten |
| Autostart | Keine passenden WallpaperControl-Einträge in geprüften HKCU/HKLM Run/RunOnce (beide Ansichten), Startup-Verknüpfungszielen oder geplanten Aufgaben; bisheriger Legacy-Autostart bleibt aus |

Vollständige Dokument-/Rohwerthashes, IDs, Quellen-/Paketpfade, Prozess-/Profilbelege,
Startbefehl und Dateihashinventare ausschließlich privat gespeichert.

## Neuer separater normaler Kandidat

Aus `git archive` des freigegebenen Commits gebaut, nicht aus einem vermischten
Arbeitsbaum. Der Source-Archivhash ist im privaten Paketnachweis festgehalten.

- Separates Verzeichnis: `%LOCALAPPDATA%\WallpaperControl-Development\quicklauncher-v2-phase02-63e9319-e2a33215635249c6baaa140f7212fa35`.
- Normaler `Release`, `win-x64`, self-contained, `MarketingExport=false`, kein
  Single-file-Experiment, Version unverändert **2.7.0 / 2.7.0.0**.
- **475 Dateien**, Runtime und produktive Host-/Store-/Approval-/Desktop-/
  Migrationskomponenten vorhanden. PE-Metadatenprüfung: keine Marketing-Surface
  und kein Marketing-Assemblymarker.
- EXE-SHA256: `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A`.
- DLL-SHA256: `6CF975FE55C8EB279AF194F10D50E386FA4B3BA8CA782F8490BE99CE5AF62E8A`.
- Vollständiges Inventar mit Längen/Hashes privat; alle Kandidatendateien
  anschließend read-only gesetzt und erneut gegen das Manifest geprüft.

Veröffentlichung erfolgte ausschließlich in dieses neue Verzeichnis. Weder
installierte 2.7.0 noch bisheriger separater Release überschrieben. **Die neue
EXE wurde nicht gestartet.** Die Kandidaten-DLL wurde ausschließlich in einem
privaten Prüfhost gegen Kopien/In-Memory-Stores geladen.

## Zwölf Gruppen und vollständiger Release-Build

Alle Prüfungen im separaten Source-Export desselben Commits, nicht gegen private
Produktivdaten. Bestehende Tests unverändert.

| Gruppe | Bestandene Prüfungen |
| --- | ---: |
| Launcher-Dokument | 100 |
| Persistenz | 92 |
| Migration | 90 |
| Bestehendes Launcher-Widget | 135 |
| Website-Icons | 114 |
| Integration | 92 |
| Produktionshost-Absicherung | 46 |
| Mehrinstanzverwaltung | 69 |
| Individuelle Darstellung/Geometrie | 820 |
| Duplizierung/Async/Recovery | 99 |
| Shared UI | 30 |
| Widget-Navigation | 572 |
| **Gesamt** | **2.259** |

`dotnet build WallpaperControl.sln -c Release -v minimal`: erfolgreich,
**0 Warnungen, 0 Fehler**. Im frischen Export mussten die zusätzlichen Remote-
Projekte zunächst normal wiederhergestellt werden; danach vollständige Solution
erfolgreich gebaut. Publish und Produkt-Metadatenprüfung ebenfalls erfolgreich.
Alle zwölf Protokolle und Paketbelege privat erhalten. Von Tests erzeugte
synthetische Vorschauen liegen im Source-Export, keine historischen Repository-
Artefakte überschrieben. Keine produktiven Fehler-/Crash-Injektionen.

## Private bytegenaue Bestandsprüfung mit dem Kandidaten

Legacy-/V2-Werte mit NativeKind als UTF-16-Codeeinheiten exakt kopiert, alle
44 Ressourcen-/Backupdateien mit Hashprüfung in ein privates Verzeichnis
übernommen. Quelle vor/nach Kopie konsistent. Die Kopie ist read-only erhalten;
der laufende Bestand ist damit noch nicht als ruhender, gestoppter Snapshot
abgenommen. Eine frische vollständige Sicherung bei beendetem Writer ist erst
nach späterer Wechsel-Freigabe vorgesehen.

Der private externe Prüfhost referenziert die byteidentische Kandidaten-DLL
(Assemblyhash/MVID geprüft). Er nutzt keine produktive Kontextfabrik und startet
keine App-EXE. Produktive Registry wird darin nicht geschrieben. Dokumentparse,
Schema, Revision, alle IDs/Einträge, Ressourcenreferenzen, geschütztes Original,
Plan-/ContextHash und alle vorhandenen Pakete erfolgreich geprüft.
Unveränderte Originalpfade dienen nur der Ownership-Prüfung; Paketdaten und
verwaltete Ressourcen stammen aus der privaten Kopie. Shell-Icons direkter
Programmziele werden ausschließlich lesend extrahiert, keine Programme gestartet.

### Erhaltung des bisherigen Layouts

Die tatsächlich laufende eingefrorene Phase-01-DLL separat geladen und deren
bestehenden Renderer mit demselben aktuellen Inhalt verglichen. Kontrollierte
Palette, 96 logische DPI, dieselben gecachten Icons: **341 × 391 Pixel bei beiden,
11 Einträge, 0 abweichende Pixel**. Kein Fensterhandle erzeugt, kein Desktop-
Screenshot und keine persönliche native DPI-Abnahme. Privates Vergleichsbild
und Messwerte bleiben außerhalb Git.

### Format 2 und Recovery

Die vorbereitete Datei besteht die tatsächliche SID-/Profil-/Store-/Rootprüfung.
Die privaten bytegleichen Quellen/Paketzeugen werden durch die Format-2-Policy
der Kandidaten-DLL akzeptiert: Legacy-Hash, Anker, ContextHash, Mindestcheckpoint
Revision 2, keine unbelegten Gleichrevisionspakete. Recovery-Bindung kanonisch
berechnet; Fremdherkunft wird verworfen.

Zusätzlicher ausdrücklich privater In-Memory-Schreibversuch mit Kopie und
anders gebundener Journal-/Backupsphäre: gewöhnlicher Fehlwrite bleibt exakt
unverändert und erhält gültigen OldConfirmed-Wiederanlauf. Eine bestätigte
Duplizierung erhält alle 11 Einträge mit neuen IDs, lässt das Original unverändert
und wird mit NewConfirmed akzeptiert. Eine anschließend bewusst offen gelassene
**isolierte** Transaktion wird fail-closed verworfen. Ressourcen für diese
Backuppakete ausschließlich aus der privaten Kopie, keine produktiven Imports,
keine Migration und kein produktiver Registry-Schreibzugriff.

Dies ersetzt nicht den späteren Start unter dem echten primären Instanzbesitz:
Die bisherige Instanz hält diesen weiterhin absichtlich. Persönliche
Desktop-/Lifecycle-Abnahme bleibt offen.

## Konkrete vorbereitete Freigabe und Haltepunkt

`activation-format2.prepared.json` ist vollständig und privat vorbereitet:
keine Platzhalter, tatsächliche SID, Profil, Registry-/Ressourcenwurzel,
Legacy-Quellhash, Migrationsanker, ContextHash, Mindestrevision 2 und vollständige
Zustimmungsfelder. **MigrationApproved=false**, keine Remigration. Bisherige
Format-1-Datei unverändert erhalten. Neue Datei read-only, noch nicht verwendet.

Die konkrete private Datei wird im Chat als lokaler Dateilink zur gesonderten
manuellen Bestätigung vorgelegt. Ihr Hash, Kandidatenhashes, erwarteter
Ausgangsbestand und genaue vorgeschlagene Startargumente stehen im privaten
`switch-readiness-private.json` mit Status
**AWAITING_EXPLICIT_MANUAL_AUTHORIZATION**. Die vorbereitete Datei ist kein
bereits ausgeführter produktiver Zustimmungsakt.

**Keine technischen Format-2-Aktivierungsblocker im aktuellen Bestand festgestellt.**
Offen bleiben die ausdrückliche Wechsel-Freigabe, erneute Hashprüfung direkt
vor dem Wechsel und die frische ruhende Sicherung nach autorisiertem regulärem
Beenden. Bei Änderungen des Bestands/Kandidaten zuerst erneut prüfen, nicht
ungeprüft die vorbereitete Freigabe verwenden. Jetzt Prozess nicht beenden.

## Konkret geprüfter Rückkehrweg

| Situation | Ergebnis / Grenze |
| --- | --- |
| Unveränderter Ausgangsbestand vor erster Änderung | Gegen tatsächliche alte DLL geprüft: Format-1-IDs und ursprüngliches Layout passen. Bedingte Rückkehr nach erneutem Konsistenz-/Freigabecheck grundsätzlich möglich, ohne Datensnapshot zurückzusetzen. |
| Zusätzliche Widgets | Alte Format-1-Policy verwirft veränderte ID-Sammlung; keine unmittelbar verlustfreie allgemeine Rückkehr zum Phase-01-Stand. |
| Neue individuelle Darstellung | IDs können noch passen, während der alte Renderer z. B. 64px/ausgeblendeten Titel/individuelles Layout nicht unterstützt; freie Titel können im alten Renderer ignoriert werden. Konkrete Parameter prüfen, keine allgemeine Kompatibilität behaupten. |
| Neue abgeschlossene Recovery-Belege | Alter eingefrorener Stand ignoriert sie. Selbst bei passender Einzelwidgetform ist Rückkehr kein bedingungsloser Pass: spätere alte Writes können die neue Belegkette verlassen. Der neue Code sperrt Format 1 bei Recovery-Verzeichnis. |
| Unaufgelöste Transaktion | Kein Ausweichstart zur Umgehung, kein Replay/Restore. Aktuellen Gesamtbestand erhalten und manuell klären; alter Stand versteht die Sperrbelege nicht zuverlässig. |

Vor jeder Rückkehr aktuellen kompletten Daten-/Ressourcen-/Belegbestand privat
sichern. **Kein automatisches Zurückspielen des Vorab-Snapshots**, kein Verwerfen
neu entstandener Widgets/Einträge. Falls der alte Stand nicht passt: ausdrücklich
freigegebener kompatibler Phase-02-/Korrekturstand oder Teststopp zur Klärung.
Keine tatsächliche Rückkehr oder Bestandsänderung durchgeführt.

## Persönliche Abnahme vorbereitet

[14-Punkte-Checkliste](QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md) für vorhandene
Einträge, mehrere Widgets, Titel, Icons/Stile, Geometrie/Resize, Vorschau/Cancel,
beide Duplizierungswege, unabhängige Änderungen, Deaktivierung/Entfernen, reale
Starts/Shortcuts, andere Widgets, Beenden/Neustart, Desktop/Explorer/Tray/Power
und unveränderten Autostart. Sämtliche persönlichen Ergebnisse noch **offen**.

Ein Monitor festgestellt. Nicht vorhandene Mehrmonitor-/Mixed-DPI-Konfigurationen
werden ausdrücklich nicht als persönlich geprüft gewertet. Native DPI-/Shell-/
Lifecycle-Abnahme und tatsächlicher produktiver Neustart werden nicht aus den
automatischen Tests abgeleitet. [Runbook](QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md)
mit konkretem Vorbereitungsstand ergänzt.

## Unveränderter produktiver Bestand und Git

Abschließender read-only Vergleich erfolgreich: derselbe alte Prozess aktiv,
475 bisherige Release-Dateien, installierte EXE, beide Registry-Rohwerte inklusive
NativeKind, 44 Ressourcen-/Backupdateien und alte Freigabe unverändert. Autostart
unverändert, kein produktives Recovery-Verzeichnis erzeugt. Kandidat stimmt
weiter vollständig mit seinem eigenen Manifest überein. Kein Installieren,
Remigrieren, Cleanup, Beenden des laufenden Prozesses oder produktiver Start.

HEAD `63e9319` auf `feature/quicklauncher-20-phase-02`. Index leer; nur diese
Vorbereitungsdokumentation/aktive Statusreferenzen sind uncommittet und unstaged.
Anwendungscode bleibt exakt der freigegebene Commit. Private Belege und Freigaben
außerhalb Git, kein Merge/Rebase/Push und keine Phase 03.

**Halt mit vollständig vorbereitetem Wechsel zur separaten manuellen Freigabe.**

### Dateiliste der offenen Vorbereitung

- `AGENTS.md`
- `docs/QUICKLAUNCHER_20_ARCHITECTURE.md`
- `docs/QUICKLAUNCHER_20_CURRENT_STATE.md`
- `docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md`
- `docs/QUICKLAUNCHER_20_MIGRATION_CONCEPT.md`
- `docs/QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_PREPARATION_REPORT.md`
- `docs/QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md`
- `docs/QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md`
- `docs/QUICKLAUNCHER_20_PROJECT_OVERVIEW.md`
- `docs/QUICKLAUNCHER_20_REQUIREMENTS.md`
- `docs/QUICKLAUNCHER_20_TEST_CONCEPT.md`
