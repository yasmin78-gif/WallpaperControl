# Schnellstarter 2.0 – Phase 03E: produktiver Wechsel

Stand: 06.12.2026. **Kontrollierter Wechsel und technische Launcher-Startprüfung ausgeführt.** Der separate Kandidat läuft zur persönlichen Funktionsabnahme. Der frühere Statistikbefund bleibt offen und wurde erneut beobachtet; keine uneingeschränkte technische Gesamtfreigabe. Keine Phase 04.

## Freigabe und Git

Der Benutzer akzeptiert den Implementierungsbericht und die synthetischen Vorschauen und genehmigt Vorbereitung sowie anschließenden kontrollierten Wechsel ohne zusätzlichen Zwischenhalt, sofern sämtliche Sicherheits- und Bestandsprüfungen erfolgreich sind.

Ausgangsstatus geprüft: ausschließlich Phase-03E-Dateien, Index leer. **27 Dateien** mit Implementierung, Tests, aktiven Unterlagen, sechs PNGs, GIF und Fixture-Metadaten gesichert als **`dfc03cd5ca30afdd282657b42cd9146372c26b60`** (`feat: add cascading mini launchers and safe folder removal (phase 03E)`). Die freigegebene isolierte Grundlage umfasst 2.914 erfolgreiche Prüfungen. Persönliche Phase-03D-Abnahme (11/11) bleibt in `433dec5` dokumentiert.

Branch durchgehend **`feature/quicklauncher-20-phase-03`**. Dieser Aktivierungsbericht, die kompakte Checkliste und aktuelle Statusverweise werden in einem nachfolgenden reinen Dokumentationscommit gesichert; der Anwendungskandidat bleibt aus `dfc03cd`. Nach Dokumentationssicherung Git-Status sauber, Index leer. Keine privaten Daten oder Aktivierungsdateien committet. Kein Merge, Rebase oder Push.

## Separater normaler Release-Kandidat

Exaktes Git-Archiv des Implementierungscommits in neuem privatem Quellverzeichnis, anschließend:

`dotnet publish WallpaperControl/WallpaperControl.csproj -c Release -r win-x64 --self-contained true -p:MarketingExport=false -p:PublishSingleFile=false -o <separates privates Kandidatenverzeichnis>`

Erfolgreicher normaler Produktbuild, keine Warnungen/Fehler; Marketing-Render-Typ ausgeschlossen. Version **2.7.0 / 2.7.0.0** unverändert. **475 Dateien / 304.184.819 Bytes**, vollständig nach Pfad, Länge und SHA256 inventarisiert, schreibgeschützt und mehrfach verifiziert, unmittelbar vor und nach Start eingeschlossen.

- EXE-SHA256: `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A`
- DLL-SHA256: `591119031381970C7FB69918AEE9DD21341E4C9DC315513FCE720EADF704837D`

Die EXE ist der normale Apphost; der neue Anwendungscode liegt in der DLL. Alte separate Stände und Installation erhalten. Konkrete Pfade, Manifest und Startbefehl liegen außerhalb Git; exakter Startbefehl im Chat.

## Tatsächlicher Benutzerbestand und Aktivierung

Ausschließlich lesend mit separatem Verifier gegen die **byteidentische Kandidaten-Assembly**, ohne produktive Factory, UI-Start, Migrator oder Writer geprüft. Gültiges Modell und widgetbezogene Darstellbarkeit. Maßgeblicher Bestand unmittelbar vor Wechsel:

- **Schema 2, Revision 42, ein Widget mit elf direkten Wurzelelementen.**
- **14 Baumknoten insgesamt: drei Ordner und elf Einzelstarter**, verschachtelt bis zur zweiten Ordnerebene.
- Darunter **ein leerer und ein einelementiger Ordner**. Diese bewusst vorhandenen Zustände bleiben erhalten; keine Normalisierung beim Laden.

Vollständige DTOs und native Rohwerte enthalten sämtliche aktuellen Namen, IDs, Inhalte, Ziele, Reihenfolgen, Icons, Positionen, Abmessungen und Darstellungen. Keine Übernahme früherer Zahlen als Sollbestand; sämtliche inzwischen entstandenen Ordner und Unterordner im Rohvergleich berücksichtigt. Keine produktive Bedienungs-/CRUD-Prüfung.

Bestehende konkrete Format-2-Datei unverändert, SHA256 **`339FE579E7E4A98499FBE7A271A5FD440B812F2305F1B1658AC1D1A6DD1CBF5C`**. Profil/SID, Registry, Ressourcenverzeichnis, Legacy-Hash, Migrationsherkunft, Mindestrevision und Recovery-Bindung mit Kandidaten-Assembly gültig. Bestehende Backup-/Recovery-Verträge akzeptiert, `MigrationApproved=false`. Keine neue Aktivierungsdatei, Schemaänderung oder Migration erforderlich. Die technische Gültigkeit ergänzt die ausdrückliche Wechsel-Freigabe.

## Prozessfreiheit und vollständige private Sicherung

Zu Beginn sowie unmittelbar vor Sicherung und Start **keine primäre WallpaperControl-Instanz und keine zugehörigen Profil-WebView-Prozesse**. Kein Tray-Beenden erforderlich und kein Prozess erzwungen beendet. Rund **1,195 TB frei**, deutlich mehr als Sicherungsumfang plus Sicherheitsreserve.

Frisch für diesen Wechsel erstellt, keine frühere Sicherung wiederverwendet:

- Vollständige Local-/Roaming-Anwendungsdatenbäume: **15.572 Dateien / 2.161.573.439 Bytes**.
- Native Registry-Exporte und **133 Werte in fünf Schlüsseln**, Datentypen und Rohbytes eingeschlossen.
- Alle Launcher-Ressourcen, Backups, geschütztes Legacy-Original, Migrations-/Recovery-Belege und beide bestehenden Aktivierungsdateien.

Erster Prüflauf liest Kopien zurück, vergleicht Länge/SHA256 und prüft Originale und native Werte danach erneut. Unabhängiger zweiter Lauf liest sämtliche Originale/Kopien mit separatem Hashpfad erneut und prüft zusätzlich Paket, Aktivierungsdateien und Übereinstimmung der gesicherten Rohdokumente mit der Bestandsprüfung. Extended-Length-Zugriff für lange Pfade. Ergebnisse **FullyVerified** und **IndependentlyVerified**. Private Belege und vollständige Sicherung außerhalb Git.

Unmittelbar vor Start nochmals vollständige Paketprüfung, gültige Format-2-/Recovery-Bindung, unveränderte Rohdokumente und native Werte, unveränderter Installations-/Autostartzustand, bestätigte Sicherung und Prozessfreiheit.

## Start und technische Launcher-Prüfung

Am **06.12.2026 um 13:48:00 Uhr Europe/Berlin** ausschließlich neuer separater Phase-03E-Kandidat mit bestehender konkreter Format-2-Datei gestartet. **Genau eine primäre Instanz, PID 31132**, korrekter tatsächlicher EXE-Pfad, Freigabeargument und Benutzer-SID, Hauptfenster vorhanden und Prozess reagiert. Bei Übergabe weiterhin dieselbe einzige Instanz. Startzeit im privaten Prozessbeleg erfasst.

| Prüfung | Ergebnis |
|---|---|
| V2-Aktivierung / Recovery | Gültig; Launcher initialisiert, keine Aktivierungsverweigerung oder Recovery-Sperre |
| Vollständiges Launcher-Rohdokument | Bytegleich vor/nach Start, Revision 42 unverändert; verschachtelte Struktur, Leer-/Ein-Kind-Ordner, IDs und sämtliche Eigenschaften erhalten |
| Laden | Keine neue Launcher-Transaktion, automatische Ordnerauflösung oder Migration |
| Ressourcen / Backups / Herkunft | Alle **311 Launcher-Dateien** bytegleich; Legacy-Rohwert, Migrationsherkunft und Recovery-Bindung unverändert |
| Übrige Widget-Einstellungen | Alle **133 nativen Werte** einschließlich Typ und Rohbytes unverändert |
| Installation / Autostart | Installierte **2.7.0.0**, EXE-Hash, HKCU/HKLM Run/RunOnce beider Registry-Ansichten, Startup-Dateien/-Ziele und relevante Tasks unverändert; Legacy-Autostart weiter deaktiviert |
| Startlog | Erstes Delta 42 Zeilen, keine WARN/ERROR/FATAL oder Aktivierungsverweigerung |
| Eigene produktive Funktions-/Fehlertests | Keine CRUD-, Drag-, Lösch-, Duplizierungs-, Crash- oder Fehlerinjektionstests |

Die Launcher-Startprüfung ist keine persönliche Funktionsabnahme und keine Behauptung bytegleicher sämtlicher laufender Betriebsdateien.

## Separat offener Statistikbefund

Beim zusätzlichen lesenden Statistikvergleich erneut das bekannte Muster: aktive `statistics.json` enthält **vier Wallpaper-Datensätze vor Start und einen danach**; `StartedAt`, `DailyTrackingStartedAt` und `RecurrenceTrackingStartedAt` ändern sich. Das ist mehr als ein gewöhnlicher zusätzlicher Aufrufzähler. Fehlende Logfehler erklären die Diskontinuität nicht. Frischer ruhender Ursprungsstand und beobachteter Nachherstand privat gesichert.

Keine Ursache als bewiesen darstellen, keine produktive Statistikfehlerbehebung behaupten. Die isolierte Fixture-Absicherung ist weiterhin keine Lösung dieses Befunds. Keine Korrektur, Rücksetzung oder zusätzliche produktive Operation. Kandidat bleibt zur Übergabe laufen; keine uneingeschränkte technische Gesamtfreigabe wegen des separat offenen Befunds. Eine gesonderte Untersuchung bleibt erforderlich.

## Persönliche Abnahme und Halt

[Kompakte 03E-Checkliste](QUICKLAUNCHER_20_PHASE_03E_MANUAL_ACCEPTANCE.md): Bestand einschließlich Leer-/Ein-Kind-Ordnern, Leerflächenklick/Gestenabgrenzung, mindestens drei Kaskadenebenen, Zweig-/Fokus-/Schließverhalten, Drag über alle Ebenen, gezielte Auflösung und sichere Ordnerentfernung sowie gespeicherte Struktur nach regulärem Neustart. Keine nicht vorhandenen Monitor-/DPI-Konfigurationen als persönlich geprüft darstellen.

Exakter Startbefehl für den persönlichen Neustarttest im Chat, erst nach regulärem **Tray → Beenden** verwenden. Den offenen Statistikbefund berücksichtigen; erneuter Start ist keine Fehlerbehebung. Nach Ordnererstellung ist ein älterer flacher Stand kein allgemein verlustfreier Rückkehrweg; die Sicherung ist keine automatische Restore-Erlaubnis.

**Kandidat laufen lassen und zur persönlichen Funktionsabnahme halten.** Keine weiteren Designänderungen, Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, automatische Rücksetzung, Merge/Rebase/Push oder Phase 04. **R20/R21 bleiben verpflichtende Phase-07-Release-Gates.**
