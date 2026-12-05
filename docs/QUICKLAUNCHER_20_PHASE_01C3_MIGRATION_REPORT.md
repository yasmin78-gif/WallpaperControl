# Schnellstarter 2.0 – Phase 01C.3: produktive Migration

Stand: 05.12.2026. **Migration ausgeführt; persönliche Sicht-/Funktionsabnahme
ausstehend.** Keine Installation, kein dauerhafter neuer Autostart und kein
Beginn von Phase 02. Private Originaldaten, Freigaben, Pakete, Bilder und
Detailprotokolle liegen außerhalb des Repositorys.

## Freigabe und Git-Vorbereitung

Die ausdrücklich freigegebenen 28 Vorbereitungsdateien wurden unvermischt als
`6bbcb6b` (`feat: prepare approved production launcher V2 host and migration preview`)
gesichert. Branch bleibt `feature/quicklauncher-20-phase-01`. Keine privaten Daten
committet; kein Rebase, Merge oder Push. Der geprüfte Marketing-Export `a68f7ac`
ist gemäß Auftrag als weiterhin benötigtes internes Werkzeug akzeptiert. Seine
Builds bleiben strikt getrennt und wurden nicht produktiv gestartet.

## Separater normaler Produktstand

Normaler Release-Publish, ausdrücklich MarketingExport=false, win-x64,
self-contained und ohne Single-File-Verpackung. .NETCore, WindowsDesktop und
AspNetCore 10.0.15 sowie alle Laufzeit-/Anwendungsdateien sind enthalten. 389
Dateien direkt im Publish-Root plus Ressourcen/Unterverzeichnisse; vollständige
Dateiliste, Größen und SHA-256 stehen im privaten Buildmanifest.

Die Bereitstellung liegt in einem eigenen stabilen, GUID-benannten Verzeichnis
unter `%LOCALAPPDATA%\WallpaperControl-Development`, außerhalb der vorhandenen
Installation und normaler Buildausgaben. Separate Artifacts-Pfade; veröffentlichte
Dateien sind schreibgeschützt. Spätere normale Kompilierungen überschreiben
weder den laufenden Stand noch dessen Abhängigkeiten.

Metadatenprüfung ohne Programmstart bestätigt Produktionskontext, Freigabe-
prüfung, Store, Desktopadapter und Koordinator sowie das Fehlen von
MarketingRenderSurface/MarketingExport-Marker. Version bleibt 2.7.0.0.
Die installierte alte EXE unter `%LOCALAPPDATA%\Programs\Wallpaper Control`
bleibt vollständig erhalten und wurde nicht ersetzt.

## Wartungsfenster, Autostart und Writer-Ausschluss

Ziel-SID, geladenes Profil, laufender EXE-Pfad und ursprünglicher Autostart wurden
vor Änderungen erneut mit der genehmigten Evidenz abgeglichen. Der exakte eine
HKCU-Run-Wert WallpaperControl einschließlich Typ, Befehl und SID wurde privat
und schreibgeschützt gesichert. Nur dieser Wert wurde vorübergehend entfernt;
alle anderen Run-Werte blieben unverändert. Kein neuer Autostart eingerichtet,
kein automatisches Reaktivieren des alten Werts.

Die alte Anwendung wurde durch den Benutzer regulär über Tray → Beenden
beendet, da die Automationsschnittstelle das Tray-Menü nicht erreicht. Kein
Kill, Taskkill oder erzwungener Abbruch. Danach: kein WallpaperControl-Prozess,
globaler per-SID-Instanzmutex verfügbar, Legacy-Autostart weiterhin deaktiviert.
Der neue Host hält anschließend den echten primären Instanzmutex; es läuft
kein paralleler alter Launcher-Writer.

## Erneute konkrete Vorschau unmittelbar vor Migration

Vor und nach dem regulären Schließen ausschließlich lesend geprüft. Das
Schließen hat den Legacy-Bestand nicht verändert.

| Merkmal | Ergebnis |
|---|---|
| Zielkonto/Profil/Store/Root | Identisch zur privaten genehmigten Evidenz |
| Legacy-Rohhash | `4757777E4F37B3ADE5DE8662FDC37D9BF0EACB8B3D0AF00303EAB8E91E69502B` |
| Vorschau-Signatur | `840E7BE23FBBB3C16B7D56FBE8E20488B2A195E40BEC562A1D2D0A4D1CC6A85D` |
| V2 unmittelbar davor | Nicht vorhanden |
| Einträge | 11: 3 Programme, 7 .lnk, 1 Website |
| Übernahme / Reparaturen / Archivierungen | 11 / 0 / 0 |
| Eigene Ressourcen | 7 verwaltete .lnk und 1 Favicon-PNG; alle Hashes gleich |
| Fehlende Ziele/Ressourcen | Keine |
| Sicherungsbedarf / Platz | Konservativ 8.524.802 Bytes (8,13 MiB); mehr als 1 TiB frei |
| Backup-Katalog | Vor der Migration nicht vorhanden, keine fremden Reste |

Die unveränderte vollständige Datensatzzuordnung, Reihenfolge und genehmigten
Widget-IDs wurden erneut gegen den freigegebenen privaten Plan geprüft.

## Private Aktivierung, geschützte Sicherung und Writer

Eine private Freigabedatei wurde exakt für dieses Profil, Root, Store, Rohhash,
PreviewSignature und die bestätigten Widget-IDs erzeugt, mit beiden genehmigten
Flags und dem erforderlichen Bestätigungstext. Schreibschutz und separater
SHA-256 schützen vor unbeabsichtigter Veränderung. Keine Umgehung der Prüfungen.
Start erfolgte mit dem expliziten `--launcher-v2-approval=...`-Argument.

Ausschließlich die vorhandene produktive Fabrik, der zentrale Aggregatkontext,
Repository-Writer und Migrationskoordinator führten die Migration aus. Keine
direkte Registry-Manipulation am Launcherwert.

Der Koordinator erstellte **vor Initialize** das vollständige Format-2-Paket und
las es mit `LauncherBackupStore.Read` unabhängig aus dem Dateisystem erneut ein.
Manifest-, Rohdaten-, Plan-, Paket- und Asset-Validierung sowie Protected-Flag und
exakte Source-/Plan-Gleichheit werden im freigegebenen Code vor dem zentralen
Initialize zwingend geprüft. Danach wurde die Quelle nochmals abgeglichen.

Nach dem Start erfolgten zwei zusätzliche lesende Prüfungen:

1. Separater C#-Verifizierer: vollständige Dokumentvalidierung, exakter initialer
   Kandidat, geschütztes Paket über den normalen Reader, unveränderte Originale.
2. Unabhängige Python-Implementierung mit winreg/hashlib/json: ursprünglicher
   Registry-Typ REG_SZ, exakte UTF-16-Codeeinheiten, Manifest-SHA, Source-SHA,
   vollständiger Plan und dessen Hash sowie bytegleiche sieben .lnk plus PNG.

Das Paket ist **Format 2, Protected=true, acht eigene Ressourcen, 51.313 Bytes**
einschließlich Manifest/Hashes. Keine Ressourcenbereinigung oder Retention-
Löschung angestoßen. Eindeutige Paket-ID und private Detailnachweise liegen im
lokalen Operationsprotokoll.

## Migrationsergebnis und erster produktiver Start

V2-Readback ist vollständig validierbar, **Revision 0** (freigegebener Vertrag für
Initialize), mit allen 11 ursprünglichen IDs/Namen/Zielen/Argumenten/Icons und
Reihenfolgen. Der vollständige kanonische Rohwert entspricht exakt dem genehmigten
Kandidaten mit Migration.Status=Completed. V2-Rohhash:
`9A6B8135980B33F151B6954E7E957623034EF582C236B77D08074251270C0216`.

Legacy-Rohhash und alle acht ursprünglichen Ressourcen bleiben unverändert.
Keine eigenen Startaktionen, kein Hinzufügen/Bearbeiten/Entfernen/Umsortieren
produktiver Launcher-Einträge. Kein unklarer Schreibausgang und kein Retry.

Der neue Host wurde auf dem realen Desktop beobachtet. Ein sichtbares Launcher-
Fenster mit **X=3, Y=99, 341×391 bei 96 DPI** wurde lesend verifiziert. Modell:
Glow, 3 Spalten, Namen sichtbar, gesperrt, maximale logische Höhe 500. Hauptfenster
und aktive Bild-Diashow wurden beobachtet; seit dem Start zunächst keine
Warnungen/Fehler bzw. Launcher-Fehlermeldungen im korrekt zeitlich gefilterten
Protokoll.

## Visueller Nachweis und Grenze der Beobachtung

Ein ausschließlich privat gespeichertes Vergleichsbild wurde aus dem exakten
Legacy-Rohbestand und dem bestätigten V2-Snapshot mit dem vorhandenen Renderer
und realen lesend geladenen Shell-/Favicon-Bitmaps erzeugt. Keine Fenster dafür
gezeigt, keine Programme gestartet und kein Writer benutzt. Elf Icons/Namen,
Glow/Rahmen, Abstände und Größe wurden im Bild geprüft; diese zwei konkreten
341×391-Renderbilder sind pixelgleich.

Das Bild ist **ein lokaler Rendervergleich, keine Aufnahme des kompletten echten
Desktops**. Damit werden keine unnötigen privaten Desktopinhalte in Dateien
übernommen. Es ersetzt nicht die persönliche Sichtprüfung der realen
Transparenz-/Desktopkomposition. Die sichtbare reale Fenstergeometrie wurde
zusätzlich unabhängig gelesen. Kein allgemeiner Pixelidentitätsanspruch.

## Erkannte Abweichung und gezielte Korrektur

Beim Vergleich der übrigen Fenster wurde ein leeres Notizenfenster erkannt.
Ursache: Die bisher nur isoliert benutzte WidgetManager-Konstruktion leitete den
NotesStore bei jedem Launcher-Kontext in dessen Root um, auch in ProductionV2.
Die ursprüngliche Notizdatei war vorhanden und wurde dadurch nicht überschrieben;
am irrtümlichen neuen Pfad existierte keine Datei. Es lag eine falsche Auswahl
des Stores vor, kein Verlust oder Restore-Fall.

Korrektur: ausschließlich IsolatedV2 benutzt den synthetischen NotesStore;
ProductionV2 und Legacy benutzen wieder denselben bestehenden normalen Store.
Explizit injizierte Stores bleiben erhalten. Zusätzlich wurde beim Prüfen
unabhängiger Widget-Schreibwege ein Feed-Save während Preview auf den
kontextgebundenen Settings-Lader umgestellt, damit dieser keinen Legacy-
Launcherwert mitschreibt. Die anderen verbleibenden Legacy-Load-Stellen sind
entweder reine Clipboard-Lesewege oder durch den V2-Launcher-Guard ausgeschlossen.

Drei zusätzliche isolierte Regressionen prüfen vorhandene synthetische Notizen
in Legacy/ProductionV2, unveränderte Isolationsgrenze und Feed-Save ohne Legacy-
Write. **46 Hostprüfungen bestanden**, Release-Build 0 Fehler/0 Warnungen.
Die Korrekturen bleiben uncommittet/unstaged zur Abnahme. Ein neuer separater
normaler Release-Stand mit eigener SHA-Liste wurde bereitgestellt; der erste
laufende Stand wird nicht überschrieben. Keine automatische Rückkehr zu Legacy,
kein Restore und keine Änderung der elf migrierten Einträge.

Nach regulärem Beenden der ersten V2-Instanz durch den Benutzer wurde der
korrigierte separate Stand mit derselben unveränderten Freigabe gestartet.
**Keine erneute Migration:** vorhandenes gültiges V2, Revision 0 und Rohhash
blieben exakt unverändert; geschütztes Originalpaket und alle acht Assets ebenfalls.
Das ursprüngliche Notizenfenster ist wieder mit seiner bisherigen Geometrie
vorhanden; die echte ursprüngliche Notizdatei ist weiterhin bytegleich. Am falschen
Pfad wurde keine Notizdatei erzeugt. Genau eine neue V2-Instanz läuft; Legacy-
Autostart ist weiterhin deaktiviert.

Aktuell laufendes Verzeichnis: `%LOCALAPPDATA%\WallpaperControl-Development\quicklauncher-v2-6bbcb6b-notesfix-0abf8d5f218446cbb5437bc04029c37f`.
Ausführbare Datei: `WallpaperControl.exe`, SHA-256 `6164E73990A251F0168D535A7EAC34E00C21F46A6E5A0B7733568FB42FF936C7`.
Anwendungs-DLL: `WallpaperControl.dll`, SHA-256 `D24CA252543778B1FB0F8E2188A5450A64E3C9207372D74B3B958309A1BFB98D`.
Der Apphost-EXE-Hash ist auch im ersten Build gleich; die geänderte Anwendung
wird durch DLL-Hash, vollständiges Manifest und privat gesicherten Quellpatch
zusätzlich eindeutig identifiziert. Basis `6bbcb6b` plus die zwei beschriebenen
gezielten Korrekturen; keine Versionsanhebung. Der erste separate Build bleibt
zu Diagnosezwecken erhalten, wird aber nicht automatisch erneut gestartet.
Im beobachteten Startfenster des korrigierten Hosts: aktive Bild-Diashow, keine
Warnungen/Fehler und keine Launcher-Fehlermeldung im privaten Zeitfensterprotokoll.


### Weitere beobachtete dynamische Fenster

Die übrigen Desktopfenster sind sichtbar. Das Notizenfenster besitzt nach der
Korrektur wieder die bisherige Geometrie. Ein Kalender-/Terminfenster an (3, 500)
ist vorhanden, hat derzeit jedoch eine geringere Inhaltshöhe als in der früheren
Vergleichsaufnahme; Datum/Auswahl/Ladezustand und tatsächliche Termine müssen bei
der persönlichen Abnahme geprüft werden. Auch die Wallpaper-Info-Breite kann
sich mit dem aktuellen Bildnamen ändern. Daraus wird keine vollständig gleiche
Live-Darstellung aller Nebenwidgets behauptet. Keine Nebendaten eigenständig
geändert oder zurückgesichert.

## Persönliche Abnahme und Rückkehrbereitschaft

Die [kompakte Prüfliste](QUICKLAUNCHER_20_PHASE_01C3_MANUAL_ACCEPTANCE.md) ist für
Sicht, bewusste Starts, temporären Testeintrag, Bearbeiten/Sortieren/Entfernen,
Icons, Sperre/Position, Preview/Übernehmen/Abbrechen, Tray, regulären genehmigten
V2-Neustart, Persistenz und andere Widgets vorbereitet. Diese Bedienhandlungen
wurden nicht automatisiert an produktiven Einträgen durchgeführt.

Ein privater bewachter Neustarthelfer startet nur den festgehaltenen V2-Stand
mit genehmigter Datei, nach SID-/Dateihashprüfung und ohne bestehende Instanz.
Er beendet keine Prozesse und ändert keinen Autostart. Nicht die EXE ohne
Freigabeargument benutzen. Der neue V2-Stand soll bis zur persönlichen Abnahme
weiterlaufen; keine weitere automatische Neustart-/Bedienrunde.

Die ursprüngliche Installation 2.7.0.0, deren Dateien, Originalressourcen und der
exakte gesicherte Autostartwert bleiben erhalten. Eine Rückkehr würde erst nach
separater Freigabe erfolgen: V2 regulär schließen, aktuellen V2-Stand zusätzlich
sichern und Writerfreiheit prüfen; anschließend genau einen bewusst freigegebenen
Legacy-Stand starten. Spätere V2-Änderungen sind nicht im ursprünglichen Legacy-
Wert enthalten. Kein automatischer Restore, kein Löschen von V2/Archiven/Assets
und keine automatische Reaktivierung des alten Autostarts.

## Git-Endzustand und Freigabehalt

HEAD bleibt `6bbcb6b`, Branch `feature/quicklauncher-20-phase-01`.
Index leer. Alle neuen Korrekturen, Prüfhelfer und Dokumente bleiben vollständig
uncommittet/unstaged. Historische Berichte, vorbereitete Originalfreigabe,
Version/Projektdatei und Produktinstallation wurden nicht überschrieben.
Der Verifikations-/Renderhelfer ist nur über explizite CLI-Schalter ausführbar,
nicht Teil automatischer produktiver Eintragstests. Private Daten/Bilder und
Freigabedateien sind außerhalb Git.

- `AGENTS.md`
- `WallpaperControl.RegressionTests/LauncherProductionHostTests.cs`
- `WallpaperControl.RegressionTests/Program.cs`
- `WallpaperControl.RegressionTests/README.md`
- `WallpaperControl/Widgets/WidgetManager.Feeds.cs`
- `WallpaperControl/Widgets/WidgetManager.cs`
- `docs/QUICKLAUNCHER_20_ARCHITECTURE.md`
- `docs/QUICKLAUNCHER_20_CURRENT_STATE.md`
- `docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md`
- `docs/QUICKLAUNCHER_20_MIGRATION_CONCEPT.md`
- `docs/QUICKLAUNCHER_20_PHASE_01C3_RUNBOOK.md`
- `docs/QUICKLAUNCHER_20_PROJECT_OVERVIEW.md`
- `docs/QUICKLAUNCHER_20_REQUIREMENTS.md`
- `docs/QUICKLAUNCHER_20_TEST_CONCEPT.md`
- `WallpaperControl.RegressionTests/LauncherMigrationVerificationCommand.cs`
- `docs/QUICKLAUNCHER_20_PHASE_01C3_MANUAL_ACCEPTANCE.md`
- `docs/QUICKLAUNCHER_20_PHASE_01C3_MIGRATION_REPORT.md`

Insgesamt 17 geänderte/neue Dateien; keine gestagten Dateien.

**HALT: Phase 01C.3 gilt erst nach persönlicher Sicht- und Funktionsabnahme als
vollständig abgeschlossen. Kein dauerhafter neuer Autostart, Installationsaustausch,
Cleanup, Versionswechsel, Merge/Rebase/Push oder Beginn von Phase 02.**


## Verbindliche persönliche Abnahme und Abschluss Phase 01

Am 05.12.2026 hat der Benutzer alle neun persönlichen Prüfungen ausdrücklich
als erfolgreich bestätigt: 11 Einträge/Icons, Optik/Größe/Position, Programm-/
Webstarts, Testeintrag hinzufügen/bearbeiten/löschen, Reihenfolge, Darstellung,
Übernehmen/Abbrechen, andere Widgets und Persistenz nach regulärem Neustart.
Die zuvor offenen Sicht-/Funktionspunkte sind damit abgenommen. **01C.3 und die
vollständige Phase 01 sind freigegeben.** Frühere offene Prüfvermerke dieses
Berichts beschreiben den damaligen Stand. Der laufende separate V2-Betrieb bleibt
unverändert; kein neuer Autostart und kein Installationsaustausch. Die nachfolgende
Phase 02A beginnt erst auf einem eigenen Entwicklungsbranch und bleibt isoliert.
