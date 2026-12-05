# Schnellstarter 2.0 – Phase 02A

Stand: 05.12.2026. **Implementiert, isoliert geprüft, manuelle Freigabe ausstehend.**
Keine produktive Installation oder Aktivierung. Halt vor Phase 02B.

## Abschluss Phase 01 und Git-Vorbereitung

Der Benutzer hat alle neun persönlichen Sicht-/Funktionsprüfungen erfolgreich
abgeschlossen und damit die gesamte Phase 01 freigegeben. Die eindeutig
zugehörigen offenen Implementierungs- und Abnahmedateien wurden gemeinsam als
`953d5b75f270552150a36fe0c478d8f38691fd10`
(`feat: complete approved launcher phase 01 migration and acceptance`) auf
`feature/quicklauncher-20-phase-01` gesichert. Enthalten sind 17 Dateien,
keine privaten Einträge, Ressourcen oder Aktivierungsdateien.

Der neue lokale Branch `feature/quicklauncher-20-phase-02` wurde direkt daraus
angelegt; HEAD bleibt dieser Abschlusscommit. Zielname/Worktree-Zuordnung vorher
geprüft, ein Worktree, kein Konflikt. Kein Merge, Rebase oder Push. Sämtliche
nachfolgend beschriebenen 02A-Änderungen bleiben uncommittet und unstaged.
Branch-Konvention und aktive Planungsreferenzen sind aktualisiert.

## Mehrinstanzarchitektur und Lebenszyklus

Ein `LauncherAggregateContext` bleibt Eigentümer genau eines Repositorys,
seriellen Writers, Ressourcenverzeichnisses und globalen Schutzbestands.
`Widgets` und `ProjectWidget(id)` liefern frische, widgetbezogene Projektionen;
die bisherige Einzelprojektion bleibt absichtlich strikt und führt mehrere
Widgets niemals zu einer gemeinsamen Liste zusammen.

`WidgetManager` verwaltet Fenster über `Dictionary<Guid, LauncherWidgetForm>`.
Ein semantischer Fingerabdruck pro Widget berücksichtigt sichtbare Einträge,
Darstellung, Sperre, Position, Namen und Sprache, ohne die globale Revision als
Neurendergrund zu verwenden. Eine Änderung an A ersetzt weder Fenster noch
Scrollzustand von B. Entfernte/deaktivierte Fenster werden einzeln geschlossen
und disposed; Aktivierung erzeugt nur das betreffende Fenster neu.

Jedes Fenster bindet seinen Positionscallback und Verwaltungsdialog an seine
stabile Widget-ID. Desktop-Anbindung, Explorer-Reparatur, Interaktionsmodus,
Aktivitäts-/Ruhezustände und reguläres Dispose erfassen alle Fenster. Der
bestehende Besuchermodus-Vertrag bleibt erhalten. Der normale produktive Host
führt weiterhin die anderen Widgettypen aus; isolierte Hosts verwenden nur
synthetische Pfade und ihren eigenen Store.

## Verwaltung und unabhängige Zustände

Die bestehende Schnellstarterseite erhält eine Sammlungsauswahl sowie Neu,
Aktivieren/Deaktivieren und Entfernen. Die Löschabfrage nennt das Widget und
seine enthaltenen Einträge; Nein ist vorausgewählt. Ein Fingerabdruck des ganzen
Widgets verhindert eine Löschung nach zwischenzeitlich geänderten Inhalten.
Neue Widgets sind leer, aktiviert und erhalten eine neue GUID, einen lokalisierten
Standardnamen mit eindeutigem Zahlensuffix und eine Position im sichtbaren
Arbeitsbereich. Ein Raster sucht nach freiem Platz; bei vollem Bildschirm wird
sichtbar versetzt. Es gibt keine zusätzliche feste Widgetanzahlgrenze.

Einträge, Position, Sperre, Aktivierung und bisher unterstützte Darstellung sind
widgetbezogen. Die Auswahl ist nur ein Bearbeitungscursor und kein zweiter
Datenbestand. Widgetnamen werden als Titel angezeigt, aber hier noch nicht frei
editiert. Sammlungsvorgänge werden sofort transaktional gespeichert; der Hinweis
in der Oberfläche unterscheidet dies von der Darstellungsvorschau.

## Persistenz, Konflikte und D12

Erstellen, Entfernen, Aktivieren, Positionieren und Eintrags-/Darstellungsänderungen
laufen durch denselben Writer und unveränderte Repository-Semantik:
Revision, Hash, Backup vor Commit und Readback nach Commit. Fachliche Guards
prüfen den neuesten Baum erneut, statt alte Gesamtdokumente zurückzuschreiben.
Widgetbezogene UI-Bindungen erlauben keine Eintragsänderung in einem anderen
Owner. Änderungen der Migrationsherkunft sind im Operationspfad ausgeschlossen.
Ein absichtlich leeres Dokument ist gültig; auch nach letztem Entfernen und
Neustart entsteht kein automatisches Ersatzwidget.

Präsentationsentwürfe und Ressourcen-Leases sind nach Widget-ID getrennt.
Begin/Preview/Commit/Cancel einer ID betreffen nur deren Darstellung. Der globale
Speichern-Button übernimmt die offenen Entwürfe atomar als Feldänderungen;
globales Verwerfen verwirft alle offenen Darstellungsentwürfe, niemals bereits
bestätigte Inhalts-/Positions-/Sammlungsoperationen. Ein Wechsel der Auswahl
bewahrt die anderen Entwürfe. Entfernen/Deaktivieren beendet den zugehörigen
Entwurf; alte Einstellungen erzeugen kein entferntes Widget neu. Die globale
Dirty-Ermittlung berücksichtigt alle Entwürfe, aber nicht die bloße Auswahl.

## Aktivierungsvertrag Format 2

Format 1 bleibt kompatibel und bindet weiterhin die exakt genehmigten Widget-IDs.
Damit verhindert es strukturelles Erstellen/Entfernen, bis eine separate spätere
Freigabe auf Format 2 erfolgt. Die laufende private Format-1-Datei wurde weder
ersetzt noch ergänzt. Es gibt keinen automatischen Upgrade- oder Migrationsweg.

Format 2 genehmigt einen bereits erfolgreich migrierten Aggregatbestand statt
einer unveränderlichen ID-Liste. Verbindlich bleiben explizite Zustimmung,
SID/Profil, Registry-Store, Ressourcenwurzel, primärer Prozess/Writer,
unveränderter Legacy-Quellhash, abgeschlossene Migration mit stabiler Anchor-ID,
Planreferenz und geschütztem Originalpaket. Dessen validierter Migrationsplan
muss den genehmigten ContextHash tragen. Ein genehmigter Revisionscheckpoint
und der validierte Sicherungskatalog begrenzen erkennbare Rücksetzungen.

Legitime Änderungen der Sammlung einschließlich Entfernen aller Widgets dürfen
anschließend ohne neue Zustimmung bei jedem Neustart geladen werden. Fehlende,
beschädigte, unbekannte, fremde oder nicht passend verankerte Daten werden
abgewiesen; keine Legacy-Rückkehr und keine Remigration. Der Produktionsadapter
prüft die Bindung zusätzlich bei Reads/Writes; die initiale Startprüfung ist
strenger als die Prüfung während eines vorbereiteten Commits. Alles wurde mit
synthetisch migrierten isolierten Beständen geprüft.

### Sicherheitsgrenzen

Dies ist keine kryptographisch authentifizierte Historie und kein Schutz gegen
einen absichtlich manipulierenden Prozess mit denselben Benutzerrechten. Eine
zusammenhängende Fälschung von Dokument, Freigabe und Backupkatalog oder eine
Rücksetzung aller Belege ist damit nicht sicher nachweisbar. Ein Dokument mit
kopierter passender Herkunft und ausreichend hoher Revision ist nicht allein
anhand dieser Metadaten als Fälschung beweisbar. Die vorhandene Profil-/Store-/
Writer-/Migrationsbindung bleibt erhalten; gewöhnliche fremde Herkunft und
beschädigte/inkonsistente Belege sperren die Aktivierung.

Nach einem fehlgeschlagenen Commit kann ein normales Backup dieselbe Revision
wie das aktuelle Dokument haben. Im laufenden Writer ist das zur Vorbereitung
erlaubt; beim nächsten Format-2-Start blockiert diese Mehrdeutigkeit vorsorglich
als möglicher Austausch/unaufgelöster Commit. Diagnose und explizite Klärung
bleiben erforderlich; es gibt keine automatische Reparatur. Die Prüfung aller
Sicherungspakete kostet mit wachsendem Katalog zusätzliche Start-/I/O-Zeit.
Format 2 setzt eine abgeschlossene geschützte Migration voraus; fremde oder
anders initialisierte V2-Bestände erhalten dadurch keine pauschale Freigabe.

## Ressourcen und asynchrone Ergebnisse

Der globale Referenz-/Lease-Bestand erfasst alle Widgets einschließlich
deaktivierter Widgets, aktive Entwürfe/Dialoge, ausstehende Transaktionen,
Downloads und Backups. Gemeinsame Icons/Shortcuts bleiben geschützt, wenn ein
Owner entfällt. Downloadtickets bleiben ID-, Ziel- und Generations-gebunden;
entfernte oder mit alter ID neu erstellte Elemente übernehmen kein altes Ergebnis.
Kein produktiver Cleanup wurde aktiviert. Tests verwenden synthetische Dateien
und prüfen ausdrücklich, dass gemeinsame Ressourcen nicht gelöscht werden.

## Prüfungen

### Neue Mehrinstanzgruppe

`dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-multi-widget-checks`

**69 Prüfungen bestanden.** Unter anderem: leer/eins/mehrere, stabile IDs und
lokalisierte Namen, 24 schnelle Erstellungen, Sammlung mit 133 Widgets ohne neue
Anzahlgrenze, bestätigte/fehlgeschlagene Löschungen und Erstellungen, stale
Operationen und Owner-Isolation, parallele unabhängige Änderungen, Neustart,
Positionen/Sperre/Entwürfe, gemeinsame Ressourcen und veraltete Async-Tickets,
Fenster-/Scroll-Isolation, Desktop-Reparatur, Aktivität/Power/Besuchermodus,
regulärer Shutdown, echte Einstellungsseite sowie Format-1/2-Aktivierungsschutz.

### Neun bestehende Gruppen

| Schalter | Bestandene Prüfungen |
| --- | ---: |
| `--launcher-document-checks` | 100 |
| `--launcher-persistence-checks` | 92 |
| `--launcher-migration-checks` | 90 |
| `--launcher-widget-checks` | 135 |
| `--launcher-website-icon-checks` | 114 |
| `--launcher-integration-checks` | 92 |
| `--launcher-production-host-checks` | 46 |
| `--shared-ui-checks` | 30 |
| `--widget-navigation-checks` | 572 |

Keine bestehenden Tests entfernt oder abgeschwächt. Die neue Gruppe ergänzt den
Runner. Von der Integrationssuite erneut generierte historische 01C.2-Artefakte
werden bytegenau auf den committed Stand zurückgesetzt, ohne andere Änderungen
zu verwerfen. Integration: burst20 etwa 2708 ms; 80 Ressourcen/156 Einträge
Commit-Median 360 ms, Maximum 392 ms; synthetisch verzögerter Store 250 ms bei
weiter reagierender UI. Dies sind lokale synthetische Messwerte, kein Lastversprechen.

### Release-Build

`dotnet build WallpaperControl.sln -c Release --no-restore -v minimal`:
erfolgreich, **0 Warnungen, 0 Fehler**. Keine Versionsanhebung und kein Deployment.

### Isolierte visuelle Vorschau

Die neue Suite öffnet mindestens drei echte synthetische Launcher-Fenster
gleichzeitig, ohne produktive Desktop-Anbindung. Die bestehende Einstellungsseite
wird mit dem isolierten Manager verbunden; Erstellen und Entfernen laufen durch
deren tatsächlichen Handler. Alle Fixture-Fenster werden anschließend geschlossen.
Die PNGs sind übersichtlich zusammengesetzte Renderings der Widgets und echten
Einstellungscontrols, keine Desktop-Screenshots; Positionen sind beschriftet.

- [Drei Widgets](validation/quicklauncher-02a/01-three-widgets.png)
- [Erstellen: drei auf vier](validation/quicklauncher-02a/02-created-widget.png)
- [Entfernen: vier auf drei](validation/quicklauncher-02a/03-removed-widget.png)
- [Synthetische Messdaten](validation/quicklauncher-02a/preview.json)

Alle drei Bilder visuell geprüft. Unterschiedliche Listen, Positionen, Stile und
Spalten sind erkennbar. Keine privaten produktiven Einträge verwendet.

## Produktiver Start- und Autostartzustand

Vorher-/Nachher-Prüfung ausschließlich lesend; private Einzelbelege bleiben
außerhalb Git. Derselbe separate normale V2-Entwicklungsprozess läuft weiterhin
mit der bisherigen expliziten Freigabe (Format 1). Keine 02A-Binärdatei gestartet.

- Alle **475** Dateien des laufenden separaten Release-Verzeichnisses hashgleich.
- Beide Legacy-/V2-Registry-Rohwerte hashgleich; V2 weiterhin **Revision 2**.
- Alle **44** Dateien im Launcher-Ressourcen-/Backupbestand hashgleich.
- Private Aktivierungsdatei hashgleich, geschütztes Legacy-Original unverändert.
- HKCU-Run-Wert `WallpaperControl` weiterhin nicht vorhanden: Legacy-Autostart
  bleibt deaktiviert; kein neuer V2-Autostart angelegt.
- Installierte Version 2.7.0 nicht geändert, keine erneute Migration und kein
  Überschreiben laufender Dateien. Startbefehle und private Pfade bleiben im Audit.

## Einschränkungen und Voraussetzungen für 02B

Die bisher unterstützte flache LegacyLayout-Darstellung bleibt der sichere
Renderer. Noch nicht darstellbare Ordner, Multistarter oder zukünftige
Titel-/Icon-/Geometrieoptionen werden erhalten und für betroffene Widgets
blockiert, statt flach umgeschrieben. Ein solches Widget blockiert andere
unterstützte Instanzen nicht. Keine neue freie Titelbearbeitung, Titel-Ausblendung,
Icongrößenauswahl, Breiten-/Höhensteuerung, Duplizierung, Konvertierung,
widgetübergreifendes Drag & Drop oder Backup-UI implementiert.

Keine künstliche Widgetgrenze; bestehende Dokument-/Ressourcen-/Backupbudgets
bleiben wirksam. Die Projektion und Fensterverwaltung sind noch keine
Lastoptimierung für hunderte gleichzeitig sichtbare Fenster. 133 persistierte
Widgets beweisen keine entsprechende Desktop-/DPI-/GDI-Dauerlast. Native
Explorer-/Mixed-DPI-/Tray-Langlaufabnahme bleibt eine manuelle Prüfung; die
automatischen Lebenszyklustests verwenden einen isolierten Desktopadapter.

Vor 02B: diesen Bericht, Verwaltung und Vorschau manuell freigeben. Eine spätere
produktive Mehrinstanzprobe benötigt zusätzlich eine konkrete einmalige
Format-2-Freigabe für den vorhandenen Bestand; sie ist hier nicht erfolgt.
Kein eigenständiger Beginn von 02B.

## Geänderte Dateien und Git-Status

18 bestehende Quell-/Runnerdateien geändert: AggregateContext/Operations,
ProductionActivation, LauncherSettings/UiBinding/WidgetForm, WidgetManager samt
Launcher/LauncherV2/Twitch, WidgetEditSession, LauncherEntryList,
MainForm.Navigation, LauncherPage/WidgetPreview und DE/EN-Ressourcen sowie Program.
Neu: `LauncherWidgetOperations.cs` und `LauncherMultiWidgetTests.cs`.
Hinzu kommen AGENTS.md, RegressionTests/README, sieben aktive Planungsdokumente,
dieser Bericht und vier ausschließlich synthetische Vorschauartefakte.
Historische Abschlussberichte bleiben nach dem Phase-01-Abschlusscommit unverändert.

Aktiv: `feature/quicklauncher-20-phase-02`, HEAD `953d5b7`.
Index leer; alle 02A-Dateien unstaged/uncommittet. Keine privaten Dateien im Diff.
**Halt zur manuellen Freigabe.**

## Manuelle Freigabe

Phase 02A wurde auf Grundlage dieses Berichts und aller drei visuellen Vorschauen
vom Benutzer freigegeben. Die Freigabe betrifft ausschließlich den isolierten
Entwicklungsstand einschließlich der dokumentierten Grenzen des Format-2-Vertrags,
keine produktive Aktivierung. Der Folgeauftrag beauftragt Phase 02B separat.
