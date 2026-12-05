# Schnellstarter 2.0 – Phase 02C

Stand: 05.12.2026. **Isoliert implementiert; manuelle Freigabe ausstehend.**
Keine produktive Aktivierung/Mehrinstanzabnahme und kein Beginn von Phase 03.

## Git und Freigabe 02B

Der Benutzer hat 02B anhand des Berichts, vier Vorschauen und synthetischer
Messdaten freigegeben. Der Diagnoseweg ist als Grundlage akzeptiert, die damalige
Wiederanlaufproblematik ausdrücklich noch nicht gelöst. Diese Zustimmung umfasst
nur den isolierten Entwicklungsstand.

Vor Beginn tatsächlichen Git-Status geprüft; ausschließlich die 32 eindeutig zu
02B gehörenden Dateien einschließlich dokumentierter Abnahme gesichert:
`0c9463f581db392e07afc7e94098c8f2d74ef0d2` (`feat: add approved individual launcher appearance and geometry`).
Danach Arbeitsbaum sauber. Aktiver Branch bleibt
`feature/quicklauncher-20-phase-02`; HEAD bleibt dieser Abschlusscommit.
Keine privaten Daten/Ressourcen/Freigaben, kein Rebase, Merge oder Push.
Alle nachfolgenden 02C-Änderungen bleiben unstaged und uncommittet.

## Duplizierung und Speichersemantik

Die bestehende Verwaltung erhält „Duplizieren“, ebenso das Kontextmenü jedes
V2-Widgets. Rechtsklick und sichtbare Menütaste bleiben auch ohne Root-Titel
benutzbar. Legacy-Betrieb bekommt keinen neuen V2-Schreibweg; Format 1 erlaubt
keine strukturelle Duplizierung ohne die gesonderte Format-2-Freigabe.

Ein einzelner zentraler Writer-Commit liest den neuesten bestätigten Quellbaum
und verwendet die bestehende `LauncherDocumentJson.Duplicate`-Architektur.
Übernommen werden Reihenfolge, alle Ziele/Argumente/Arbeitsverzeichnisse,
individuelle Icons, Favicons, verwaltete Shortcuts, Stil, Titel-/Namensanzeige,
Icongröße, Spaltenpräferenz, Layoutmodus, Breite/Höhe und maximale automatische
Höhe einschließlich erhaltener DTO-Erweiterungsdaten. Neue GUIDs für Widget,
Elemente und gegebenenfalls untergeordnete Objekte/Jobs; zentrale Validierung
verhindert eine bestätigte globale ID-Kollision. Keine gemeinsam veränderbaren
DTO-Instanzen. Noch nicht unterstützte Quellstrukturen bleiben gesperrt; Ordner/
Multistarter werden hier nicht als neue Funktion freigeschaltet.

Kopien sind standardmäßig aktiviert und unfixiert. Ein lokalisierter Suffix
„(Kopie)“, „(Kopie 2)“ bzw. „(Copy)“ vermeidet verschachtelte Kopiensuffixe und
Namenskollisionen. Lange Namen werden an Graphemgrenzen für den Suffix gekürzt,
ohne Surrogate zu teilen; passt kein vollständiger oder gültiger Stamm, gilt der lokalisierte
Standardname. Ungültige Alttitel verändern dabei niemals das Original. Vorhandene Namen und Original-ID bleiben unverändert.
Platzierung berücksichtigt tatsächliche logische Größe, Icon-/Spaltenlayout,
Arbeitsbereich und angegebene DPI. Ein Raster sucht freien Platz; bei vollem
Arbeitsbereich wird sichtbar versetzt und begrenzt. Bestehende Create-Platzierung
nutzt denselben Größenvertrag.

Duplizieren ist sofortig gemäß D12. Unbestätigte Präsentationsentwürfe fließen
nicht in die Kopie; der Originalentwurf bleibt offen. Der Hinweis in DE/EN
benennt dies ausdrücklich. Kein teilweises Anlegen, keine Phantomkopie bei
Fehlern. Erst die bestätigte Projektion erzeugt ein Fenster. Das Ergebnis trägt
die eigene CreatedWidgetId, sodass konkurrierende Duplizierungen keine gemeinsame
„letzte ID“ als Zuordnung verwenden. In geöffneten Einstellungen wird die
bestätigte Kopie ausgewählt, auch bei Auslösung über das Desktop-Kontextmenü.

## IDs, Ressourcen und asynchrone Aktualisierungen

Unveränderliche eigene Icon-/Shortcut-Dateien werden referenziert, nicht unnötig
vervielfacht. Ein neuer Iconimport oder anderer Shortcut importiert eine neue
verwaltete Datei und ändert ausschließlich die Referenz des bearbeiteten
Elements. Originaldatei/-darstellung bleiben erhalten. Alle Widgets einschließlich
deaktivierter Besitzer, offene Entwürfe/Dialoge, Jobs, Transaktionen und Backups
bleiben im bestehenden globalen Schutzbestand. Keine produktive Bereinigung.

Asynchrone Tickets enthalten zusätzlich Ursprung-Widget, Aktivierungsgeneration,
Aktivierungszustand und Hash der vollständigen Zieldefinition. Element-ID,
Benutzereingriffe-/Zielgeneration und vorhandene Icon-/Favicon-Guards bleiben
verbindlich. Entfernte und neu erzeugte Kopien haben andere IDs; alte Ergebnisse
wandern nicht zur Kopie. Deaktivieren/Reaktivieren invalidiert alte Tickets,
auch wenn der abschließende Aktivierungswert wieder gleich aussieht. Änderungen
an Argumenten, Arbeitsverzeichnis oder weiteren Zielmetadaten werden erkannt.

Der bestehende Vertrag legitimer ID-erhaltender Moves bleibt bestehen: Ein
Ergebnis darf das gleiche unveränderte Element am aktuellen Owner finden. Es
wird nicht aufgrund einer alten Listenposition einem anderen Element zugeordnet.
Bereits deaktiviert erfasste explizite Metadaten-Tickets bleiben bei unverändertem
Zustand kompatibel; die Hintergrundsuche startet keine neuen Downloads für
deaktivierte Widgets.

Gleiche Website-Downloads werden kontextweit zusammengeführt, mit getrennten
Identitätsprüfungen beim jeweiligen Commit. Fertige unveränderliche Bilder
werden wiederverwendet; fehlende/kaputte Dateien erneut angefordert, niemals
überschrieben. Fehlversuche teilen die bestehende fünfminütige Retry-Pause.
Der flüchtige URL-Cache hält höchstens 256 abgeschlossene/aktive Einträge im
normalen begrenzten Arbeitspool und entfernt nur fertige alte Cacheeinträge,
keine Ressourcen. Shell-/Custom-Icon- und DPI-Worker bleiben fensterbezogen:
Auflösung und aktueller Iconkey werden vor Übernahme geprüft, disposed Fenster
verwerfen Ergebnisse und fremde Fenster werden nicht neu aufgebaut.

## Begrenzter Format-2-Wiederanlaufmechanismus

Das V2-Dokument bleibt die einzige Datenautorität. Repository, Mutex, zentraler
Writer, Revisions-/Hash-/Backup-/Readback-Vertrag bleiben bestehen. Die optionale
Ergänzung ist ein **append-only Metadatenjournal**, keine zweite Widget-Datenbank
und kein Wiederholungs-/Restore-Mechanismus. Produktive Verwendung ist nur an
Format 2 gekoppelt; isolierte Tests injizieren es ausdrücklich in dasselbe
Repository. Keine reale Aktivierungsdatei wurde verändert.

Unter der vorhandenen Ressourcenwurzel liegen pro Transaktion zwei neue Dateien
in `Recovery/`, jeweils neu angelegt, mit WriteThrough/Flush(true), Readback,
Größenbudget, striktem JSON und SHA-256-Envelope:

1. Nach vollständig bestätigtem Sicherungspaket und vor Registry-Write ein
   Intent: Formatversion, eindeutige TransactionId, Bindungshash, alte Revision/
   Hash, vorgesehene neue Revision/Hash, BackupId und Operation Commit/Restore.
2. Nach positivem Registry-Readback ein Abschluss, gebunden an den Hash der
   Intentdatei: OldConfirmed oder NewConfirmed und beobachteter Hash.

Bindung: SID, kanonisches Profil/Ressourcenverzeichnis, Storeidentität,
Legacy-Quellhash, Migrationsanker und ContextHash. Die Dokument-Migrationsherkunft
muss identisch bleiben. Belege enthalten keine Eintragsziele, Argumente,
Benutzertitel oder Rohdokumente. Unbekannte Dateien, doppelte JSON-Eigenschaften,
beschädigte Envelopes, fremde Bindung oder widersprüchliche Übergänge sperren.

### Verhalten nach Neustart

- **OldConfirmed:** Nur exakt bestätigtes unverändertes Dokument und passende
  erhaltene Backupzeugen können Gleichrevisionsbackups erklären. Alle tatsächlich
  vorhandenen gleichrevidierten Pakete benötigen ihren eigenen passenden
  Abschlussbeleg und identische gespeicherte Bytes/NativeKind. Kein pauschales
  Akzeptieren gleicher Revisionen.
- **NewConfirmed:** Nur bestätigter neuer Hash/Revision passt zum Abschluss.
  Ein älterer Stand oder gleichrevidierter anderer Inhalt bleibt gesperrt.
- **Offen/unterbrochen:** Intent ohne Abschluss, unlesbarer Readback, halbe oder
  kaputte Dateien bleiben unaufgelöst, auch wenn der aktuelle Hash zufällig dem
  vorgesehenen alten/neuen Wert entspricht. Keine automatische Nachbestätigung.
- **Bestandsaustausch:** Aktueller Bestand muss durch passende aktuelle terminale
  Belege beziehungsweise ausschließlich während eines laufenden vorbereiteten
  Writes durch dessen Intent erklärbar sein. Fremde höhere Revisionen werden
  nicht allein wegen ihrer Zahl akzeptiert.

Laufzeitprüfung erlaubt ausschließlich die vorbereitete alte/neue Identität;
der initiale Start prüft strikt abgeschlossene Evidenz. Der primäre Writer und
Store-Gate bleiben maßgeblich. Eine explizite gültige V2-Wiederherstellung erhält
monoton neue Revision plus eigenen Beleg; beschädigte/fremde Bestände werden
nicht durch automatische Wiederherstellung repariert. `ResolveUncertain` darf
journalisierte offene Transaktionen nicht allein per erneutem Lesen freigeben.

### Retention, Budgets und Kompatibilität

Normale Backups behalten ihre bestehende Retention. Ältere abgeschlossene
Journalbelege dürfen auf inzwischen regulär entfernte historische Pakete zeigen;
für den aktuellen Stand muss mindestens ein passender erhaltener Backupzeuge
vorhanden sein. Noch vorhandene Gleichrevisionspakete brauchen jeweils eine
positive Zuordnung. Wiederholte fehlgeschlagene Versuche und Retention sind mit
25 tatsächlichen Fehlversuchen geprüft.

Das Journal ist auf **4096 Transaktionen**, zwei Dateien je Transaktion und
16 KiB je Datei begrenzt. Kein automatisches Löschen/Kompaktieren. Bei vollem
Budget wird vor weiterer Sicherung/Schreibung angehalten. Eine sichere
Archivierungs-/Fortführungslösung benötigt eine spätere separate Freigabe.
Dies begrenzt Belegaufbewahrung, nicht die Anzahl erzeugbarer Widgets.
Die vollständige Prüfung vieler Dateien kostet zusätzlichen Start-/I/O-Aufwand;
keine Behauptung einer Langlauf-/Lastabnahme am oberen Budget.

Format-1-Profile ohne Recovery-Verzeichnis bleiben kompatibel. Ein Format-1-Start
im neuen Code darf vorhandene Format-2-Recovery-Historie nicht umgehen und wird
daher gesperrt. Der alte eingefrorene Build kennt diese zusätzliche Sicherung
nicht: Rückkehr nur nach dem vorbereiteten Kompatibilitäts- und Abnahmeplan.
Alte Gleichrevisionsbackups ohne Belege aus 02A/02B werden nicht nachträglich
umgedeutet; diese Fälle brauchen weiterhin manuelle Klärung.

### Sicherheitsgrenzen

Prüfsummen sind keine Signaturen oder MACs. Gegen absichtliche zusammenhängende
Manipulation von Dokument, Freigabe, Journal und Backupkatalog durch Prozesse
mit denselben Benutzerrechten besteht weiterhin kein beweisbarer Schutz.
Gleiches gilt für eine gemeinsame Rücksetzung aller Belege. Dateisystem- und
Registry-Writes sind nicht atomar gekoppelt; Unklarheiten führen deshalb zur
Startsperre. Prozessabbrüche sind praktisch geprüft, kein physischer Stromausfall
oder jede mögliche Hardware-/Dateisystemstörung. Keine Remigration, kein
Auto-Replay/Auto-Restore und kein Löschen von Paketen zur Umgehung einer Sperre.

## Diagnose und Klärung

Neue datensparsame Fehlerkategorien mit DE/EN-Meldungen: beschädigte Daten/Belege,
fremde Herkunft, fehlende geschützte/erforderliche Sicherung, unaufgelöste
Transaktion, nicht unterstützte Konfiguration/Freigabe und technischer
Speicherfehler/Budget. Produktiver Aktivierungsfehler zeigt die lokalisierte
Kategorie; Log nennt weiterhin nur den Exception-Typ. Schreibblocker nutzen
dieselben Schlüssel, wo die Ursache sicher vorliegt. Keine neue Backup-UI.

Bei Sperre: aktuellen Gesamtbestand unverändert privat sichern, Scope und
Migrationsanker, rohe Dokumenthashes/Revisionen, Paketzeugen, Intent/Abschluss und
Bindungen prüfen. Keine Dateien löschen oder einen Beleg nachträglich fälschen.
Unauflösbare Zustände benötigen eine explizite manuelle Bestandsentscheidung und
eine separat geprüfte Recovery-/Checkpoint-Fortführung. Der konkrete Ablauf
steht im [Abnahmeplan](QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md).

## Prüfungen

### Neue eigenständige Gruppe

`dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-completion-checks`

Prüft leere und umfangreiche Kopien (150 Einträge), vollständige bestätigte
Eigenschaften, neue globale und untergeordnete IDs, unabhängige DTOs, Namen/
Unicode/Kollisionen, tatsächliche Größe/Position, Entwürfe, beide UI-Wege,
Fehltransaktionen, parallele Duplizierungen und eigene Ergebnis-IDs, Neustart,
Ressourcen/Copy-on-Write, alte Tickets, Aktivierungswechsel, Zielmetadaten,
Download-Koaleszierung einschließlich beschädigtem Cache und Fehler-Retry,
Recovery/Retention/Restore, fehlende/kaputte/widersprüchliche Belege, Format 1/2,
Diagnose und Erhaltung anderer Widgetdaten. **99 Prüfungen bestanden.**

### Echte Prozessabbrüche

| Kontrollierter Abbruch | Erwarteter Wiederanlauf |
| --- | --- |
| BackupComplete | gesperrt, kein Abschlussbeleg |
| RecoveryPrepared | gesperrt, offener Intent |
| BeforeWrite | gesperrt, offener Intent |
| AfterWrite | gesperrt, Ausgang noch nicht bestätigt |
| BeforeReadback | gesperrt, Ausgang noch nicht bestätigt |
| RecoveryNewConfirmed | bestätigter neuer Stand akzeptiert |
| RecoveryOldConfirmed | bestätigter unveränderter Stand akzeptiert |
| CommitConfirmed | bestätigter neuer Stand akzeptiert |

Alle Übergänge mit separatem tatsächlichem Child-Prozess erreicht und beendet,
anschließend Bestand neu gelesen und Aktivierungsentscheidung geprüft.
Beschädigte/unterbrochene Dateien zusätzlich durch isolierte Fehler-Injektion
geprüft, ohne produktive Crashversuche.

### Elf bisherige Gruppen

| Schalter | Bestandene Prüfungen |
| --- | ---: |
| `--launcher-document-checks` | 100 |
| `--launcher-persistence-checks` | 92 |
| `--launcher-migration-checks` | 90 |
| `--launcher-widget-checks` | 135 |
| `--launcher-website-icon-checks` | 114 |
| `--launcher-integration-checks` | 92 |
| `--launcher-production-host-checks` | 46 |
| `--launcher-multi-widget-checks` | 69 |
| `--launcher-appearance-checks` | 820 |
| `--shared-ui-checks` | 30 |
| `--widget-navigation-checks` | 572 |

Bestehende Testdateien weder abgeschwächt noch entfernt. Neue Gruppe ergänzt
fokussierten und vollständigen Runner. Historische von Suiten neu gerenderte
Artefakte werden exakt auf ihren committed Stand erhalten.

### Release-Build

`dotnet build WallpaperControl.sln -c Release --no-restore -v minimal`.
**Erfolgreich, 0 Warnungen, 0 Fehler.** Kein Deployment/Versionswechsel.

## Isolierte visuelle Vorschau

- [Original und unmittelbar bestätigte Kopie](validation/quicklauncher-02c/01-original-and-copy.png)
- [Individuell bearbeitete Kopie und unverändertes Original](validation/quicklauncher-02c/02-edited-copy.png)
- [Duplizieren in den Einstellungen](validation/quicklauncher-02c/03-settings-duplicate.png)
- [Kontextmenü ohne Root-Titel](validation/quicklauncher-02c/04-untitled-context-menu.png)
- [Synthetische Messdaten](validation/quicklauncher-02c/preview.json)

Tatsächliche synthetische Fenster, Editor und Kontextmenü werden kurz geöffnet
und wieder geschlossen. PNGs sind Renderings echter Controls bzw. zusammengesetzte
Widget-Renderings, keine Desktop-Screenshots. Alle vier Bilder visuell geprüft.
Keine privaten produktiven Ziele, Ressourcen oder Inhalte verwendet.

## Produktive Mehrinstanzabnahme nur vorbereitet

[Runbook](QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md) umfasst aktuellen
Bestand, vollständige private Sicherung, geschütztes Legacy-Original, einmalige
separate Format-2-Freigabe, separaten normalen Release-Stand, fehlende Remigration,
Installerhalt, Recovery/Startsperren und persönliche Funktions-/Lifecycle-/DPI-/
Shell-/Andere-Widgets-/Neustart-/Autostartprüfungen.

Der Rückkehrweg berücksichtigt ausdrücklich den inkompatiblen Format-1-Stand
nach neuen IDs oder Layouts. Keine automatische Rücksetzung auf einen Vorab-
Snapshot und kein stilles Verwerfen neuer Benutzerdaten. Wenn der alte Stand
nicht passt, nur konkret freigegebener kompatibler Stand oder Stopp zur Klärung.
Weder der Ablaufplan noch eine produktive Format-2-Datei wurden aktiviert.

## Produktiven Testbetrieb erhalten

Vorher-/Nachher-Prüfung ausschließlich lesend; private Einzelbelege außerhalb
Git. Derselbe bisher abgenommene separate V2-Prozess läuft weiter. Keine echte
Registry-/Freigabeänderung, Ressourcen-/Backupänderung, Remigration, Autostart-
Umstellung, Überschreibung laufender Dateien oder Änderung installierter 2.7.0.
Finaler Hashvergleich und Git-Status siehe Ergebnis unten.

## Einschränkungen und Freigabegrenze

Kein allgemeiner Reparatur-/Recovery-Assistent, keine Journal-Kompaktierung,
keine neuen Ordner/Multistarter/Konvertierungen, kein widgetübergreifendes Drag &
Drop und keine vollständige Backup-UI. Native Mixed-Monitor-/DPI-/Explorer-/Tray-/
Power-Langlaufabnahme erfolgt erst separat nach Freigabe. Platzsuche verwendet
die angegebene Monitor-DPI; unterschiedliche DPI bereits bestehender Fenster
auf mehreren Monitoren müssen persönlich verifiziert werden. Bildschirmfüllende
Sammlungen können trotz Raster überlappen; die neue Kopie bleibt sichtbar.

**Halt zur manuellen Freigabe. Keine produktive Mehrinstanzabnahme und keine Phase 03.**

## Endergebnis und Git-Status

**99 neue + 2.160 bisherige = 2.259 erfolgreiche Prüfungen.** Alle elf bisherigen
Gruppen vollständig ausgeführt. Nach gezielten Kompatibilitäts-/Async-Korrekturen
betroffene Gruppen erneut geprüft, zuletzt 99 Completion-, 820 Darstellungs- und
69 Mehrinstanzprüfungen erfolgreich; Download-/Integrationspfad zusätzlich 92.
Bestehende Tests unverändert. Desktop-Duplizieren und direkter Resize hängen nun
am vorhandenen beobachteten UI-Task-/Shutdown-Vertrag; fehlgeschlagene
Kontextmenü-Duplizierung meldet genau einmal und erzeugt kein Phantomfenster.

Read-only Vorher-/Nachher-Nachweis: **475** Dateien des laufenden separaten
Release-Verzeichnisses, beide Registry-Rohwerte, alle **44** Ressourcen-/
Backupdateien, private Aktivierungsdatei und installierte EXE hashgleich.
V2 weiterhin **Revision 2**, derselbe bisherige Prozess aktiv. HKCU-Run-Wert
WallpaperControl weiterhin nicht vorhanden. Kein produktives Recovery-Verzeichnis
angelegt. Einzelbelege bleiben privat außerhalb Git.

Aktiv: `feature/quicklauncher-20-phase-02`, HEAD `0c9463f`.
Index leer. Sämtliche 02C-Änderungen **unstaged/uncommittet**.
Keine Version/Installation/Migration/Autostartänderung, kein Merge/Rebase/Push.
Historische Abschlussberichte und Vorschauartefakte nach dem 02B-Commit unverändert.
Neue Quellen: `LauncherRecoveryJournal.cs` und `LauncherCompletionTests.cs`.
Zusätzlich vorhandene Writer-/Aktivierungs-/Operations-/Manager-/UI-/Lokalisierungs-
Dateien, Runner/README, AGENTS und sieben aktive Planungen angepasst.
Abnahme-Runbook, dieser Bericht und fünf synthetische Vorschauartefakte sind neu.

### Dateiliste im finalen Arbeitsbaum

- `AGENTS.md`
- `WallpaperControl.RegressionTests/LauncherCompletionTests.cs`
- `WallpaperControl.RegressionTests/Program.cs`
- `WallpaperControl.RegressionTests/README.md`
- `WallpaperControl/Forms/MainForm/MainForm.Navigation.cs`
- `WallpaperControl/Forms/WidgetSettingsEditor/WidgetSettingsEditor.LauncherPage.cs`
- `WallpaperControl/Program.cs`
- `WallpaperControl/Strings.en.resx`
- `WallpaperControl/Strings.resx`
- `WallpaperControl/Widgets/LauncherAggregateContext.cs`
- `WallpaperControl/Widgets/LauncherAggregateOperations.cs`
- `WallpaperControl/Widgets/LauncherProductionActivation.cs`
- `WallpaperControl/Widgets/LauncherRecoveryJournal.cs`
- `WallpaperControl/Widgets/LauncherRepository.cs`
- `WallpaperControl/Widgets/LauncherStorage.cs`
- `WallpaperControl/Widgets/LauncherUiBinding.cs`
- `WallpaperControl/Widgets/LauncherWidgetForm.cs`
- `WallpaperControl/Widgets/LauncherWidgetOperations.cs`
- `WallpaperControl/Widgets/WidgetManager.LauncherV2.cs`
- `docs/QUICKLAUNCHER_20_ARCHITECTURE.md`
- `docs/QUICKLAUNCHER_20_CURRENT_STATE.md`
- `docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md`
- `docs/QUICKLAUNCHER_20_MIGRATION_CONCEPT.md`
- `docs/QUICKLAUNCHER_20_PHASE_02C_REPORT.md`
- `docs/QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md`
- `docs/QUICKLAUNCHER_20_PROJECT_OVERVIEW.md`
- `docs/QUICKLAUNCHER_20_REQUIREMENTS.md`
- `docs/QUICKLAUNCHER_20_TEST_CONCEPT.md`
- `docs/validation/quicklauncher-02c/01-original-and-copy.png`
- `docs/validation/quicklauncher-02c/02-edited-copy.png`
- `docs/validation/quicklauncher-02c/03-settings-duplicate.png`
- `docs/validation/quicklauncher-02c/04-untitled-context-menu.png`
- `docs/validation/quicklauncher-02c/preview.json`

**Halt zur manuellen Freigabe. Produktive Mehrinstanzabnahme und Phase 03 nicht begonnen.**

## Manuelle Freigabe und Folgeauftrag

Der Benutzer hat Phase 02C anhand des Berichts, vier Vorschauen, Messdaten und
Runbook isoliert freigegeben. Die ergänzten Release-Gates R20/R21 für Phase 07
sind verbindlich geplant, noch nicht implementiert. Der Folgeauftrag erlaubt
nur die konkrete nicht invasive Vorbereitung der produktiven Mehrinstanzabnahme:
separater Kandidat, private Belege/Bestandskopie und neue vorbereitete Freigabe.
Den laufenden Prozess nicht beenden, keine produktive Aktivierung/Änderung und
keine Phase 03. Der vollständig vorbereitete Wechsel benötigt eigene Freigabe.
