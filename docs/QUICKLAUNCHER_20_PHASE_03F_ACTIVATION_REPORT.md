# Schnellstarter 2.0 – Phase 03F: produktiver Wechsel

Stand: 06.12.2026. **Kontrollierter Wechsel und technische Launcher-Startprüfung ausgeführt.** Der separate Kandidat läuft zur persönlichen Abnahme der Dialoghierarchie und einheitlichen Ordnerentfernung. Der frühere Statistikbefund bleibt separat offen und wurde erneut beobachtet; keine uneingeschränkte technische Gesamtfreigabe. Keine Phase 04.

## Freigabe und Git

Der Benutzer akzeptiert den Phase-03F-Abschlussbericht vollständig und genehmigt Vorbereitung und anschließenden kontrollierten Wechsel ohne zusätzlichen Haltepunkt, sofern alle Sicherheits-/Bestandsprüfungen erfolgreich sind.

Tatsächlicher Ausgangsstatus geprüft: ausschließlich Phase-03F-Dateien, Index leer. **30 Dateien** mit Implementierung, Tests, aktiven Unterlagen, fünf PNGs und Fixture-Metadaten gesichert als **`fd5d0992dbdfc9295110e8d510653754c64e28f6`** (`fix: centralize launcher dialog hierarchy and folder removal (phase 03F)`). Freigegebene isolierte Grundlage: 3.189 erfolgreiche Prüfungen. Persönliche Phase-03E-Abnahme (12/12) bleibt in `0f80e35` dokumentiert.

Branch durchgehend **`feature/quicklauncher-20-phase-03`**. Dieser Aktivierungsbericht, die kompakte Checkliste und aktuellen Statusverweise werden in einem nachfolgenden reinen Dokumentationscommit gesichert; der Anwendungskandidat bleibt unverändert aus `fd5d099`. Nach Dokumentationssicherung Git-Status sauber, Index leer. Keine privaten Daten oder Aktivierungsdateien committet. Kein Merge, Rebase oder Push.

## Separater normaler Kandidat

Exaktes Git-Archiv des Implementierungscommits in neuem privatem Quellverzeichnis, anschließend:

`dotnet publish WallpaperControl/WallpaperControl.csproj -c Release -r win-x64 --self-contained true -p:MarketingExport=false -p:PublishSingleFile=false -o <separates privates Kandidatenverzeichnis>`

Erfolgreicher normaler Produktbuild, keine Warnungen/Fehler; Marketing-Render-Typ ausgeschlossen. Version **2.7.0 / 2.7.0.0** unverändert. **475 Dateien / 304.192.499 Bytes**, vollständig nach Pfad, Länge und SHA256 inventarisiert, schreibgeschützt und mehrfach verifiziert, unmittelbar vor und nach Start eingeschlossen.

- EXE-SHA256: `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A`
- DLL-SHA256: `7475EF69273DA9B191D1731B22D772B2BF32B22A644CAA6EC94B333EB3390284`

EXE ist der normale Apphost; neuer Anwendungscode in der DLL. Alte separate Stände und Installation erhalten. Konkrete Pfade, vollständiges Manifest und Startbefehl außerhalb Git; exakter Startbefehl im Chat.

## Tatsächlicher Bestand und Aktivierung

Ausschließlich lesend mit separatem Verifier gegen die **byteidentische Kandidaten-Assembly**, ohne produktive Factory, UI-Start, Migrator oder Writer geprüft. Gültiges Modell und widgetbezogene Darstellbarkeit. Maßgeblicher Bestand unmittelbar vor Wechsel: **Schema 2, Revision 46, ein Widget mit zwölf direkten Wurzelelementen: elf Einzelstarter und ein leerer Ordner.** Keine befüllten Unterordner im aktuellen bestätigten Bestand. Der leere Ordner bleibt unverändert erhalten.

Diese Zahlen wurden erneut aus dem aktuellen Rohdokument ermittelt. Frühere Bestände mit mehreren verschachtelten Ordnern sind keine Sollvorgabe; sämtliche inzwischen vorgenommenen Benutzeränderungen werden anhand des neuen Ausgangsstands berücksichtigt. Vollständige DTOs/native Rohwerte enthalten alle aktuellen IDs, Namen, Ziele, Inhalte, Reihenfolgen, Icons, Positionen, Abmessungen und Darstellungen. Keine eigenen produktiven CRUD-/Bedienprüfungen.

Bestehende konkrete Format-2-Datei unverändert, SHA256 **`339FE579E7E4A98499FBE7A271A5FD440B812F2305F1B1658AC1D1A6DD1CBF5C`**. Profil/SID, Registry, Ressourcenverzeichnis, Legacy-Hash, Migrationsherkunft, Mindestrevision und Recovery-Bindung mit Kandidaten-Assembly gültig. Bestehende Backup-/Recovery-Verträge akzeptiert, `MigrationApproved=false`. Keine neue Aktivierungsdatei, Schemaänderung oder Migration erforderlich. Die technische Gültigkeit ergänzt die ausdrückliche Wechsel-Freigabe.

## Ruhender Zustand und frische vollständige private Sicherung

Zu Beginn und unmittelbar vor Sicherung/Start **keine primäre WallpaperControl-Instanz und keine zugehörigen Profil-WebView-Prozesse**. Kein Tray-Beenden erforderlich; kein Prozess erzwungen beendet. Rund **1,191 TB frei**, deutlich oberhalb vollständiger Sicherung plus Sicherheitsreserve.

Unmittelbar für diesen Wechsel neu erstellt, keine frühere Sicherung wiederverwendet:

- Vollständige Local-/Roaming-Anwendungsdatenbäume: **15.582 Dateien / 2.161.984.832 Bytes**.
- Native Registry-Exporte und **133 Werte in fünf Schlüsseln**, Datentypen und Rohbytes eingeschlossen.
- Alle Launcher-Ressourcen, Backups, geschütztes Legacy-Original, Migrations-/Recovery-Belege und beide bestehenden Aktivierungsdateien.

Erster Prüflauf liest Kopien zurück, vergleicht Länge/SHA256 und prüft Originale sowie native Werte danach erneut. Unabhängiger zweiter Lauf liest sämtliche Originale/Kopien mit separatem Hashpfad erneut und prüft zusätzlich Paket, Freigabedateien und Übereinstimmung der gesicherten Rohdokumente mit der Bestandsprüfung. Extended-Length-Zugriff für lange Pfade. Ergebnisse **FullyVerified** und **IndependentlyVerified**. Private Belege und vollständige Sicherung außerhalb Git.

Unmittelbar vor Start nochmals vollständige Paketprüfung, gültige Format-2-/Recovery-Bindung, unveränderte Rohdokumente/native Werte, unveränderter Installations-/Autostartzustand, bestätigte Sicherung und Prozessfreiheit.

## Start und technische Launcher-Prüfung

Am **06.12.2026 um 14:24:49 Uhr Europe/Berlin** ausschließlich neuer separater Phase-03F-Kandidat mit bestehender konkreter Format-2-Datei gestartet. **Genau eine primäre Instanz, PID 20548**, korrekter tatsächlicher EXE-Pfad, Freigabeargument und Benutzer-SID. Hauptfenster vorhanden, Prozess reagiert; bei Übergabe weiterhin dieselbe einzige Instanz. Startzeit im privaten Prozessbeleg erfasst.

| Prüfung | Ergebnis |
|---|---|
| V2-Aktivierung / Recovery | Gültig; Launcher initialisiert, keine Aktivierungsverweigerung oder Recovery-Sperre |
| Vollständiges Launcher-Rohdokument | Bytegleich vor/nach Start, Revision 46 unverändert; alle aktuellen Inhalte, IDs, Reihenfolgen, Positionen und Darstellungen erhalten |
| Laden | Keine neue Launcher-Transaktion, automatische Ordnerauflösung oder Migration; leerer Ordner erhalten |
| Ressourcen / Backups / Herkunft | Alle **319 Launcher-Dateien** bytegleich; Legacy-Rohwert, Migrationsherkunft und Recovery-Bindung unverändert |
| Übrige Widget-Einstellungen | Alle **133 nativen Werte** einschließlich Typ und Rohbytes unverändert |
| Installation / Autostart | Installierte **2.7.0.0**, EXE-Hash, HKCU/HKLM Run/RunOnce beider Registry-Ansichten, Startup-Dateien/-Ziele und relevante Tasks unverändert; Legacy-Autostart weiter deaktiviert |
| Startlog | Erstes Delta 66 Zeilen, keine WARN/ERROR/FATAL oder Aktivierungsverweigerung |
| Eigene produktive Tests | Keine CRUD-, Dialog-, Drag-, Lösch-, Duplizierungs-, Crash- oder Fehlerinjektionstests |

Die Launcher-Startprüfung ist keine persönliche Funktionsabnahme und keine Behauptung bytegleicher sämtlicher laufender Betriebsdateien.

## Separat offener Statistikbefund

Zusätzlich lesend erneut die bekannte Diskontinuität festgestellt: aktive `statistics.json` enthält **drei Wallpaper-Datensätze vor Start und zwei danach**; `StartedAt`, `DailyTrackingStartedAt` und `RecurrenceTrackingStartedAt` ändern sich. Fehlende Logfehler erklären die Diskontinuität nicht. Frischer ruhender Ursprungsstand und beobachteter Nachherstand privat gesichert.

Keine Ursache als bewiesen darstellen und keine produktive Statistikfehlerbehebung behaupten. Keine Korrektur, Rücksetzung oder zusätzliche produktive Operation durchgeführt. Kandidat bleibt zur Übergabe laufen; keine uneingeschränkte technische Gesamtfreigabe wegen des separat offenen Befunds. Gesonderte Untersuchung bleibt erforderlich.

## Persönliche Abnahme und Halt

[Kompakte 03F-Checkliste](QUICKLAUNCHER_20_PHASE_03F_MANUAL_ACCEPTANCE.md), konzentriert auf **Dialoghierarchie/Fensterreihenfolge** und **einheitliche Ordnerentfernung**, einschließlich geschachtelter Auswahl, Verwaltung, sicherer Übernahme/Löschen/Abbrechen und optionalem Neustart. Keine nicht vorhandenen Monitor-/DPI-Konfigurationen als persönlich geprüft darstellen.

Exakter Startbefehl im Chat für einen eventuellen persönlichen Neustart, erst nach regulärem **Tray → Beenden** verwenden. Den offenen Statistikbefund berücksichtigen; erneuter Start ist keine Fehlerbehebung. Nach Ordnererstellung ist ein älterer flacher Stand kein allgemein verlustfreier Rückkehrweg. Die Sicherung ist keine automatische Restore-Erlaubnis.

**Kandidat laufen lassen und zur persönlichen Funktionsabnahme halten.** Keine weiteren Designänderungen, Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, automatische Rücksetzung, Merge/Rebase/Push oder Phase 04. **R20/R21 bleiben verpflichtende Phase-07-Release-Gates.**
