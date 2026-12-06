# Schnellstarter 2.0 – Vorbereitung der persönlichen Abnahme Phase 03

Stand: 06.12.2026. **Vollständig vorbereitet; nicht produktiv aktiviert.** Isolierte Implementierung zur Vorbereitung freigegeben, persönliche produktive Phase-03-Funktionsabnahme weiterhin offen. Gesonderte Wechsel-Freigabe erforderlich, keine Phase 04.

## 1. Git-Sicherung und freigegebene Basis

Tatsächlicher Ausgangsstatus: exakt 46 Phase-03-Dateien (21 geändert, 25 neu), Index leer. Sämtliche zugehörigen Quellen, Tests, aktiven Dokumentationen, gemeinsamer Abnahmeplan, 14 synthetische PNGs und eine GIF-Demonstration gesichert als:

**`d0ad147f4344a0ba53f201807f783d101bf9efdb`** — `feat: implement quick launcher folders navigation and internal drag (phase 03)`.

Branch unverändert **`feature/quicklauncher-20-phase-03`**, Basis `b6e0134` mit abgeschlossener Phase-02-/02D-Abnahme; zugrunde liegender produktiver Code `a38034f`. Keine privaten Daten, Sicherungen oder Aktivierungsdateien committet. Kein Merge/Rebase/Push.

Der gemeinsame Umsetzungsbericht dokumentiert die freigegebenen **2561 erfolgreichen Prüfungen** (2371 bestehende + 190 neue). Der Code wurde für die Vorbereitung nicht verändert; keine Designänderung an Zurück-Pfeil, Drop-Ziel oder Scrollbar.

## 2. Separater normaler Release-Kandidat

Exaktes Git-Archiv des gesicherten Commits in einem neuen privaten Quellverzeichnis, anschließend:

`dotnet publish WallpaperControl/WallpaperControl.csproj -c Release -r win-x64 --self-contained true -p:MarketingExport=false -p:PublishSingleFile=false -o <neues separates privates Kandidatenverzeichnis>`

Erfolgreich, keine Buildwarnungen/-fehler. Normaler Produktbuild, erforderliche Produktionskomponenten vorhanden, Marketing-Typ und Marketing-Marker ausgeschlossen. Version **2.7.0 / 2.7.0.0** unverändert. **475 Dateien / 304,157,167 Bytes** vollständig nach relativen Pfaden, Länge und SHA256 inventarisiert, schreibgeschützt und abschließend erneut verifiziert.

- EXE-SHA256: `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A`
- DLL-SHA256: `FF7E81CA9A1BD6F9A3747D2E259407A457B97279A62CFA1CD0AABF1FF5467E45`

Separates Kandidatenverzeichnis, privates Paketmanifest und nicht ausgeführter geplanter Startbefehl sind außerhalb Git zugeordnet. Installierte Version und bisherige separate Stände nicht ersetzt. **Die normale Kandidaten-EXE wurde nicht gestartet.**

## 3. Tatsächlicher Benutzerbestand – ausschließlich lesend

Die private Verifier-Anwendung lädt die **byteidentische Kandidaten-Assembly**, ohne produktive Factory, UI-Start, Repository-Schreiboperation oder Migrator-Aufruf. Sie liest native Legacy-/V2-Werte und prüft Modell, widgetbezogene Darstellbarkeit, Profil-/Freigabevertrag, Ressourcen und Recovery-/Backup-Verträge.

| Prüfung | Beobachtung / Ergebnis |
| --- | --- |
| V2-Schema | **2**, unverändert |
| Aktuell bestätigter Bestand | **1 Widget, 11 Einträge, Revision 20** |
| Vollständiger V2-Rohstand | Vor/nach Vorbereitung bytegleich; entspricht zusätzlich dem vollständigen letzten Phase-02D-Beleg |
| IDs / Reihenfolge / Namen / Ziele | Vollständig im unveränderten Rohdokument enthalten, Modellvalidierung erfolgreich |
| Einstellungen / Positionen / Geometrie / Darstellung | Vollständige Widget-DTOs erfasst, bytegleich erhalten; keine Darstellungsänderung |
| Icons / Ressourcen | **8 eigene Referenzen**, keine fehlende; **0 externe Ressourcenreferenzen**. Vollständige Ressourcen-/Dateiinventare und Hashes privat erhalten |
| Migrationsherkunft | Legacy-Rohwert, SourceHash, Migrationsanker, Status, PlanReference und ContextHash unverändert/gültig |
| Geschütztes Original / Backup / Recovery | Sämtliche vorhandenen Pakete und Format-2-Recovery-Belege nach Kandidatenvertrag erfolgreich geprüft; keine offene Recovery-/Aktivierungssperre |
| Übrige Widget-Einstellungen | Alle **133 nativen Werte in fünf Schlüsseln** einschließlich Typ und Rohbytes erfasst und unverändert; beide vollständigen Anwendungsdatenbäume vor/nach Vorbereitung identisch |

Die Zahlen wurden aus dem **aktuellen tatsächlichen Bestand** gewonnen, nicht aus einer Sollannahme von einem Widget oder elf Einträgen. Auch bei späteren legitimen Änderungen ist vor Wechsel der dann bestätigte Gesamtbestand maßgeblich; keine automatische Übernahme einer alten Anzahl oder Revision.

Keine ungeprüfte Behauptung, dass Programm-/Website-Ziele persönlich gestartet wurden. Diese Vorbereitung testet keine produktive Bedienung.

## 4. Unverändertes Schema und Sicherheitsarchitektur

Git-Vergleich gegenüber Phase 02D bestätigt unveränderte V2-Modell-/JSON-/Validierungs-, Storage-, Repository-, Backup-, Recovery- und Produktionsaktivierungsdateien. Schema bleibt 2, keine Migration oder parallele Persistenz. Neue Ordnerfähigkeiten verwenden bereits vorhandene Modelltypen und denselben zentralen Writer.

Bestehende konkrete Format-2-Datei unverändert gehasht und mit dieser Kandidaten-Assembly geprüft: SID, Profil, Registry, Ressourcenverzeichnis, Legacy-Hash, abgeschlossene Herkunft, Mindestrevision und Recovery-Bindung gültig. MigrationApproved bleibt false. Die vorhandenen Recovery-Belege einschließlich Checksummen, Abschlusszuständen und Backupzeugen werden akzeptiert.

Der konkrete Vertrag ist profil-/herkunfts-/recoverygebunden und nicht an einen einzelnen EXE-Hash gebunden. **Technisch ist derzeit keine neue konkrete Aktivierungsdatei erforderlich.** Es wurde keine neue Freigabedatei erzeugt oder bestehende umgeschrieben. Dies ersetzt ausdrücklich **nicht** die noch fehlende Benutzerfreigabe zum Wechsel auf Phase 03.

## 5. Tatsächlicher Prozess- und Autostartzustand

Zu Beginn und vor der ruhenden Sicherung **null primäre WallpaperControl-Prozesse und null zugehörige Profil-WebView-Prozesse**. Keine Instanz eigenmächtig gestartet oder beendet. Die Vorbereitung führt keine normale Release-EXE gegen das reale Profil aus.

Autostart-/Installationszustand vor/nach identisch erfasst: HKCU/HKLM Run/RunOnce in beiden Registry-Ansichten, vorhandene Startup-Dateien/-Shortcutziele und WallpaperControl-bezogene geplante Tasks. Legacy-Autostart weiterhin deaktiviert; kein neuer Eintrag. Installierte **2.7.0.0 einschließlich EXE-Hash unverändert**. Private Einzelwerte bleiben außerhalb Git.

## 6. Speicherplatz und vollständige private Sicherung

Da das Profil tatsächlich ruht, wurde bereits eine frische vollständige private Vorbereitungssicherung erstellt:

- Beide vollständigen Anwendungsdatenbäume Local und Roaming: **15,539 Dateien / 2,161,367,622 Bytes**.
- Vollständiger Registry-Export und sämtliche **133 Werte / 5 Schlüssel** als native Datentypen und Rohbytes.
- Alle Ressourcen, regulären Backups, geschütztes Legacy-Original, Migrationsplan, Recovery-Dateien und beide vorhandenen Aktivierungsdateien eingeschlossen.
- Kopierte Dateigrößen und SHA256 unabhängig zurückgelesen; danach Quelle erneut vollständig gehasht. Native Registry erneut vollständig gelesen und bytegleich verglichen. Aktivierungskopien exakt gehasht. Lange Pfade mit Extended-Length-Zugriff unterstützt.
- Abschließender weiterer Vergleich: beide realen Anwendungsdatenbäume und alle nativen Werte gegenüber dieser Sicherung unverändert. Keine neuen Quell-Backups/Recovery-Dateien durch die Vorbereitung.

Nach Erstellung der Sicherung verbleiben **1119.84 GiB** frei. Eine weitere vollständige Sicherung des beobachteten Bestands einschließlich 1 GiB Reserve benötigt rund **3.01 GiB**; ausreichend Platz vorhanden. Vor tatsächlichem Wechsel erneut prüfen.

Die heutige Vorbereitungssicherung ist ein verifizierter Beleg, **kein Ersatz für eine frische vollständige ruhende Sicherung unmittelbar beim späteren Wechsel**. Alle Sicherungen, Rohwerte, Belege und Startpfade bleiben privat außerhalb Git.

## 7. Vorbereitete Wechselunterlagen und ausdrücklicher Haltepunkt

Privat zugeordnet: Commit-/Kandidatenkontext, normales Paketmanifest, vollständige Rohwerte und Ressourceninventare, aktuelle Prozess-/Autostartbelege, verifizierte Vorbereitungssicherung, bestehende exakte Format-2-Datei samt Hash, Kandidaten-Verifierergebnisse, Wechselablauf und **nicht ausgeführter** geplanter Startbefehl. Status: `PREPARED_NOT_AUTHORIZED_TO_SWITCH`.

Nach gesonderter ausdrücklicher Wechsel-Freigabe:

1. Kandidat, bestehende konkrete Format-2-Datei und dann aktuellen bestätigten Gesamtbestand erneut vollständig prüfen. Bei unerklärter Abweichung oder Blocker vor Wechsel anhalten.
2. Tatsächlichen Prozesszustand neu feststellen. Falls inzwischen aktiv: ausschließlich reguläres Tray-Beenden und vollständiges Prozess-/Profil-WebView-Ende bestätigen.
3. Frische vollständige ruhende private Sicherung aller aktuellen Werte, Dateien, Ressourcen, Backups, Migrations- und Aktivierungsbelege erstellen und unabhängig verifizieren.
4. Erst dann ausschließlich den vorgesehenen separaten normalen Kandidaten mit derselben gültigen konkreten Format-2-Datei starten. Keine Migration, kein Legacy-Fallback und keine automatische Rücksetzung.
5. Genau eine richtige primäre Instanz, erfolgreiche V2-Aktivierung, unveränderte vollständige Dokument-/Ressourcen-/Herkunfts-/sonstige Widgetbestände, Recovery, Logs, Installation und Autostart prüfen.
6. Dem Benutzer die persönliche Checkliste und den exakten Startbefehl überlassen. Keine eigenen produktiven CRUD-/Fehlerinjektionen.

**Rückkehrgrenze:** Nach neuen Ordnern kann ein älterer flacher Schnellstarter-Stand die neue Struktur nicht allgemein verlustfrei darstellen oder bearbeiten. Die erhaltenen alten Dateien/Sicherungen sind keine Erlaubnis zum automatischen Zurückspielen oder zur Rückkehr mit zwischenzeitlichen Datenverlusten. Kein automatischer Rollback.

## 8. Persönliche Checkliste und visuelle Hinweise

Kompakte [persönliche Checkliste](QUICKLAUNCHER_20_PHASE_03_MANUAL_ACCEPTANCE.md) aus dem [vollständigen gemeinsamen Plan](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md). Enthält insbesondere einen **regulären Neustarttest nach gespeicherter verschachtelter Ordnerstruktur**: Inhalte, Reihenfolge, Icons, Positionen und übrige Widget-Einstellungen erhalten; neue Laufzeit beginnt erwartungsgemäß auf Root.

Zurück-Pfeil-Größe, dessen tatsächlich bedienbares Drop-Ziel und helle Scrollbar im dunklen Widget ausdrücklich als persönliche visuelle Beurteilungspunkte aufgenommen. **Keine entsprechenden Designänderungen vorgenommen.** Nicht vorhandene Monitor-/DPI-Konfigurationen nicht als persönlich geprüft darstellen. Noch kein persönlicher Prüfschritt durchgeführt oder vorweggenommen.

## 9. Ergebnisse, Grenzen und Git-Status

Alle Vorbereitungsprüfungen erfolgreich, **keine bekannten technischen Wechselblocker** beim beobachteten Stand. Es fehlt ausschließlich die bewusst noch nicht erteilte separate Wechsel-Freigabe. Die Vorbereitung behauptet weder einen technischen produktiven Phase-03-Start noch eine persönliche Funktionsabnahme.

Branch `feature/quicklauncher-20-phase-03`. Code-/Mediencommit `d0ad147`; diese nachgelagerten Vorbereitungsunterlagen werden separat als Dokumentation gesichert. Gegenüber dem Kandidatencommit keine weiteren Anwendungscode- oder Designänderungen. Index/Arbeitsverzeichnis nach Sicherung der Vorbereitung sauber; keine privaten Dateien versioniert. Kein Merge/Rebase/Push.

R20/R21 bleiben verpflichtende Phase-07-Release-Gates, hier nur Planung. Keine Installation, Versionsanhebung, reale Datenänderung, Migration, Autostartänderung, Ressourcenbereinigung oder Phase 04.

**Halt nach vollständiger Vorbereitung zur gesonderten Wechsel-Freigabe. Kandidat nicht starten.**
