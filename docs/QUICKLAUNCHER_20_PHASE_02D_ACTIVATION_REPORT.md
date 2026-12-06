# Schnellstarter 2.0 – Aktivierung Phase 02D

Stand: 06.12.2026. **Kontrollierter Wechsel und technische Startprüfung erfolgreich.** Kandidat läuft zur persönlichen Kurzabnahme. Phase 03 bleibt gesperrt.

## Freigabe und Commit

Der Benutzer hat Phase 02D einschließlich der enger angeordneten Radiobuttons auf Grundlage von Bericht, drei Vorschauen und erfolgreichen Prüfungen freigegeben. Die bestehende Phase 02 mit allen 14 persönlichen Prüfpunkten ist abgeschlossen; nicht vorhandene Monitor-/DPI-Konfigurationen wurden nicht persönlich geprüft.

Der tatsächliche Git-Status enthielt vor Sicherung exakt die 17 zu Phase 02D gehörenden Dateien (12 geändert, 5 neu), Index leer. Ausschließlich diese wurden auf `feature/quicklauncher-20-phase-02` als **`a38034fb6a7dabb60f5e7c2d8f7834ba765dbd6a`** (`feat: improve quick launcher management usability (phase 02D)`) committet. Private Daten und Aktivierungsdateien ausgeschlossen. Kein Merge/Rebase/Push.

## Separater normaler Release-Kandidat

Aus einem exakten Git-Archiv des Commits in einem neuen privaten Quellverzeichnis gebaut:

`dotnet publish WallpaperControl/WallpaperControl.csproj -c Release -r win-x64 --self-contained true -p:MarketingExport=false -p:PublishSingleFile=false -o <separates privates Kandidatenverzeichnis>`

Erfolgreich, keine Buildwarnungen/-fehler. Normaler Produktbuild, Produktionstypen vorhanden, Marketing-Typ und Marketing-Marker ausgeschlossen. Version unverändert 2.7.0 / 2.7.0.0. Alle **475 Paketdateien** gehasht, vor Start erneut verglichen und schreibgeschützt. Laufende und installierte Dateien nicht überschrieben; alter separater Stand erhalten.

- EXE-SHA256: `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A`
- DLL-SHA256: `03764E6D7F2CCA96C30FD2900C80CD533F1BB7408F00B19ED9F63BFCF0F3A377`

Konkrete private Startpfade, Paketmanifest und Einzelbelege bleiben außerhalb Git. Der exakte Startbefehl wird dem Benutzer im Chat mitgeteilt.

## Tatsächlicher Ausgangsbestand

Unmittelbar vor dem Wechsel mit der neuen Kandidaten-Assembly ausschließlich lesend erfasst: **1 Widget, 11 Einträge, Revision 20**. Das ist der beobachtete Benutzerbestand, keine Annahme aus der ursprünglichen Migration. Maßgeblich sind die vollständigen erfassten NativeKind-/UTF-16-Rohwerte und Hashes, sämtliche Widget-/Eintrags-IDs, Reihenfolge, Ressourcenreferenzen, Darstellung und Migrationsmetadaten.

Keine produktive Factory im Verifier, keine Migration, keine Schreiboperationen oder eigenen CRUD-/Fehlertests. Gültiges V2-Dokument, unterstützte Darstellung, vorhandene eigene Ressourcen sowie unveränderte Legacy-Herkunft unabhängig mit dem tatsächlichen Kandidaten geprüft.

## Aktivierungsprüfung

Die bisher konkret freigegebene Format-2-Datei ist bytegleich geblieben. Der reale Vertrag bindet an SID, Profil, Registry, Ressourcenverzeichnis, Legacy-Hash, abgeschlossene Migrationsherkunft, ContextHash und Mindestrevision; er bindet nicht an einen einzelnen EXE-Hash oder eine unveränderliche Widgetliste.

Die Kandidaten-Assembly akzeptiert unverändert dieselbe Datei: Format 2, Aktivierung genehmigt, Migration ausdrücklich nicht genehmigt; Profil-/Store-/Herkunftsprüfung und Recovery-/Backup-Prüfung erfolgreich. Keine neue konkrete Aktivierungsdatei erforderlich oder erstellt; kein Schutzmechanismus umgangen. Neue konkrete Benutzerfreigabe war daher nicht erforderlich. Erneute Verifikation vor und nach Start erfolgreich.

## Reguläres Beenden und verifizierte ruhende Sicherung

Die Windows-Automation erreichte nur das Hauptfenster, nicht die vorgesehene Tray-Beenden-Funktion. Der Benutzer hat regulär über Tray beendet und dies ausdrücklich bestätigt. Danach null primäre WallpaperControl-Prozesse und null zugehörige Profil-WebView-Prozesse nachgewiesen. Launcher-/Legacy-Rohwerte und Recovery-Bindung gegenüber dem zuvor bestätigten Bestand unverändert.

Frische vollständige private Sicherung beider vorhandenen Anwendungsdatenbäume (Local und Roaming), nativer Registry-Export und vollständige native Werte einschließlich Datentyp und Rohbytes, beide Aktivierungsdateien. Ressourcen, reguläre Backups, geschütztes Legacy-Original, Migrationsplan und Recovery-Belege vollständig eingeschlossen. Lange Pfade mit Extended-Length-Zugriff unterstützt.

**15,539 Anwendungsdateien / 2,161,266,469 Bytes sowie 133 native Werte in 5 Schlüsseln verifiziert.** Alle kopierten Anwendungsdateien nach Größe und SHA256 unabhängig zurückgelesen; Quelle erneut gehasht und unverändert. Registry nochmals nativ gelesen und bytegleich verglichen. Beide kopierten Freigabedateien bytegleich. Erst nach vollständigem Erfolg gestartet. Sicherung und Inventare ausschließlich privat; kein automatischer Restore vorgesehen.

## Technische Startprüfung

| Prüfung | Ergebnis |
| --- | --- |
| Primäre Instanz | Genau eine, PID 56444; tatsächlicher EXE-Pfad der neue Phase-02D-Kandidat, genehmigte Format-2-Datei in der tatsächlichen Kommandozeile |
| V2-Aktivierung | Erfolgreich: expliziter Produktionsstart; kein Aktivierungs-/Recovery-Dialog, tatsächliches Hauptfenster vorhanden; Kandidaten-Verifier akzeptiert Zustand und Recovery |
| Benutzerbestand | Vollständiger V2-Rohwert vor/nach Start bytegleich, Revision 20; alle IDs, Reihenfolge, Einträge und Darstellungsparameter erhalten |
| Ressourcen und Belege | Alle 270 Dateien im Launcher-Baum einschließlich Backups und Recovery bytegleich; keine neuen Recovery-Dateien |
| Migrationsherkunft | Legacy-Rohwert, Migrationsanker/-metadaten und Recovery-Bindung unverändert; keine erneute Migration |
| Anwendungslog | Startdelta privat erhalten; keine neuen WARN/ERROR/FATAL und kein Aktivierungsverweigerungseintrag |
| Installation | Installierte 2.7.0.0 einschließlich EXE-Hash unverändert |
| Autostart | Vorher/nachher identisch: HKCU/HKLM Run/RunOnce in beiden Registry-Ansichten, Startup-Dateien/-Ziele und WallpaperControl-bezogene geplante Tasks; Legacy-Autostart weiterhin deaktiviert |

Die Bedienungsprüfung der neuen Funktionen bleibt dem Benutzer vorbehalten. Die Windows-UI-Automation kann das neue Hauptfenster lesend erkennen, meldet für Eingaben aber fehlende Geometrie. Ein Versuch, das bereits laufende Hauptfenster über den App-Launcher zu öffnen, meldete einen Launcher-Fehler unter der installierten App-Zuordnung; erneute Prozessprüfung bestätigte weiterhin ausschließlich den neuen Kandidaten als primäre Instanz, ohne Neustart. Keine zusätzlichen produktiven Änderungs- oder Testaktionen durchgeführt. Diese Automationsgrenze ist kein Anwendungs-/Aktivierungsfehler; kein Fallback oder Rollback.

## Persönliche Kurzabnahme – offen

Der Kandidat läuft weiter. Der Benutzer prüft:

- [ ] Kontextmenü-Löschen einschließlich namensbezogener Sicherheitsabfrage.
- [ ] Aktivieren/Deaktivieren mit der Checkbox.
- [ ] „Symbol + Name“ / „Nur Symbole“, kompakte Anordnung und Live-Vorschau einschließlich Übernehmen/Abbrechen.
- [ ] Erhalt der eigenen vorhandenen Schnellstarter.

Keine vollständige Wiederholung der 14 abgeschlossenen Phase-02-Prüfpunkte erforderlich. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behauptet.

## Projektdokumentation und Git-Status

Aktive Übersicht, Bestandsaufnahme, Umsetzungsplan, Architektur, Anforderungen, Test- und Migrationskonzept sowie AGENTS.md konsistent fortgeschrieben. Historische Phase-00-Befunde und ursprünglicher Phase-02-Ablauf eindeutig vom aktuellen Status abgegrenzt. Abhängigkeitskette: Phase 02 → abgeschlossene persönliche 14-Punkte-Abnahme → Phase 02D → kontrollierter Wechsel → persönliche Kurzabnahme → eigener Phase-03-Auftrag. R20 und R21 bleiben verpflichtende Phase-07-Release-Gates und werden hier nicht umgesetzt.

HEAD `a38034f`, Branch `feature/quicklauncher-20-phase-02`. Die 17 Umsetzungsdateien sind gesichert. Nachgelagerte Aktivierungsdokumentation bleibt uncommittet/unstaged, Index leer; keine privaten Dateien in Git. Abschließender Status: zehn geänderte aktive Dokumentationsdateien und dieser neue Aktivierungsbericht, ausschließlich Dokumentation; alles unstaged. `git diff --check` erfolgreich.

**Halt: erfolgreich gestarteten Kandidaten laufen lassen und persönliche Kurzabnahme abwarten. Keine Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, automatische Rücksetzung, Legacy-Fallback, Merge/Rebase/Push oder Phase 03.**

## Persönliche Abnahme abgeschlossen

Der Benutzer hat am 06.12.2026 alle vier persönlichen Kurzabnahmepunkte erfolgreich bestätigt. Phase 02 einschließlich 02D ist vollständig abgeschlossen. Der obige offene Status dokumentiert den damaligen technischen Übergabezeitpunkt. Der separate produktive Stand bleibt während der isolierten Phase-03-Entwicklung unverändert.
