# Schnellstarter 2.0 – Phase 03D: produktiver Wechsel

Stand: 06.12.2026. **Kontrollierter Wechsel und technische Launcher-Startprüfung ausgeführt.** Kandidat läuft zur persönlichen Funktionsabnahme. Der ausdrücklich weiter offene Statistikbefund trat erneut auf; keine uneingeschränkte technische Gesamtfreigabe und keine Phase 04.

## Freigabe und Git

Der Benutzer hat Implementierungsbericht, Vorschauen und GIF akzeptiert und Vorbereitung sowie anschließenden kontrollierten Wechsel ausdrücklich ohne zusätzlichen Zwischenhalt genehmigt, sofern die Sicherheits- und Bestandsprüfungen erfolgreich sind. Die bekannte Statistikabweichung bleibt separat offen; keine Korrektur oder Rücksetzung realer Statistikdaten autorisiert.

Ausgangsstatus geprüft: ausschließlich die zu Phase 03D gehörenden Änderungen, Index leer. **29 Dateien** mit Implementierung, Tests, aktiven Unterlagen, fünf PNGs, GIF und Fixture-Metadaten gesichert als **`be3b8a01e0544f5eafb95363b3a40331fe8cd5e7`** (`feat: add mini quick launchers and fix folder drag operations (phase 03D)`). Branch durchgehend `feature/quicklauncher-20-phase-03`. Keine privaten Daten oder Aktivierungsdateien committet. Frühere Aktivierungs-/Abnahmedokumente bereits in `2321616` erhalten.

Dieser Aktivierungsbericht, die kompakte Checkliste und die aktuellen Statusverweise werden in einem nachfolgenden reinen Dokumentationscommit gesichert; der Anwendungskandidat stammt unverändert aus `be3b8a0`. Abschließender Git-Status nach dieser Dokumentationssicherung sauber, Index leer. Kein Merge, Rebase oder Push.

## Separater normaler Kandidat

Aus einem exakten Git-Archiv des Implementierungscommits in einem neuen privaten Quellverzeichnis gebaut:

`dotnet publish WallpaperControl/WallpaperControl.csproj -c Release -r win-x64 --self-contained true -p:MarketingExport=false -p:PublishSingleFile=false -o <separates privates Kandidatenverzeichnis>`

Erfolgreicher normaler Produktbuild, keine Warnungen oder Fehler; Marketing-Render-Typ ausgeschlossen. Version **2.7.0 / 2.7.0.0** unverändert. **475 Dateien / 304.171.507 Bytes** nach relativem Pfad, Länge und SHA256 inventarisiert, schreibgeschützt und mehrfach vollständig verifiziert, zuletzt unmittelbar vor und nach dem Start. EXE ist der normale unveränderte Apphost; der neue Anwendungscode liegt in der DLL.

- EXE-SHA256: `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A`
- DLL-SHA256: `B6F743FCD72B9DB76B0FBCD38F92AAA5C46EF7B6D1714147905D6B6B80AB87A2`

Alte separate Kandidaten und Installation bleiben erhalten. Konkrete Startpfade, Paketmanifest, vollständige Einzelbelege und Startbefehl liegen außerhalb Git; der exakte Befehl wird im Chat mitgeteilt.

## Tatsächlicher Bestand und Aktivierungsvertrag

Vorbereitung ausschließlich lesend mit einem separaten Verifier gegen die **byteidentische Kandidaten-Assembly**, ohne produktive Factory, UI-Start, Migrator oder Writer. Modell und widgetbezogene Darstellbarkeit gültig. Aktuell maßgeblicher Bestand: **Schema 2, Revision 29, ein Widget, zehn direkte Wurzelelemente; insgesamt zwölf Baumknoten, davon ein Ordner und elf Einzelstarter**. Der Ordner enthält zwei direkte Kinder. Keine Leer-/Ein-Kind-Ordner im aktuellen Bestand; dies ist eine Beobachtung, keine Normalisierung oder Sollvorgabe.

Vollständige DTOs, Rohwerte, Baumreihenfolge und sämtliche Ressourcenreferenzen privat erfasst. Es wurde insbesondere nicht der alte Stand mit elf Wurzeleinträgen als Sollbestand angenommen. Alle inzwischen entstandenen Inhalte werden durch den vollständigen Rohvergleich berücksichtigt, ohne produktive CRUD-Prüfung.

Die bestehende konkrete Format-2-Datei bleibt unverändert. SHA256 weiterhin `339FE579E7E4A98499FBE7A271A5FD440B812F2305F1B1658AC1D1A6DD1CBF5C`. Profil/SID, Ressourcenpfad, Registry, Legacy-Hash, Migrationsherkunft, Mindestrevision und Recovery-Bindung mit Kandidaten-Assembly gültig; `MigrationApproved=false`. Bestehende Recovery-/Backup-Verträge akzeptiert. Keine neue Freigabedatei, Schemaänderung oder Migration erforderlich. Die technische Gültigkeit ergänzt die ausdrücklich erteilte Wechsel-Freigabe.

## Ruhender Zustand und frische Sicherung

Zu Beginn und unmittelbar vor Sicherung/Start **keine primäre WallpaperControl-Instanz und keine zugehörigen Profil-WebView-Prozesse**. Daher war kein Tray-Beenden nötig; kein Prozess erzwungen beendet. Ausreichender Speicherplatz: rund **1,198 TB frei**, deutlich oberhalb von vollständigem Sicherungsumfang plus Sicherheitsreserve.

Unmittelbar für diesen Wechsel neu erstellt, nicht eine frühere Sicherung wiederverwendet:

- Vollständige Local- und Roaming-Anwendungsdatenbäume: **15.547 Dateien / 2.161.274.787 Bytes**.
- Native Registry-Exporte und **133 Werte in fünf Schlüsseln**, Datentypen und Rohbytes eingeschlossen.
- Alle Launcher-Ressourcen, Backups, geschütztes Legacy-Original, Migrations- und Recovery-Belege sowie bestehende Format-1- und Format-2-Aktivierungsdateien.

Erster Prüflauf liest kopierte Dateien vollständig zurück und vergleicht Länge/SHA256; danach Originale und native Werte erneut gelesen. Ein unabhängiger zweiter Lauf liest sämtliche Originale und Sicherungskopien mit separatem Hashpfad erneut und prüft Kandidatenmanifest, Aktivierungsdateien und Übereinstimmung der gesicherten Rohdokumente mit der Bestandsprüfung. Lange Pfade über Extended-Length-Zugriff berücksichtigt. Ergebnisse **FullyVerified** und **IndependentlyVerified**. Keine Sicherung oder private Einzeldatei in Git.

Unmittelbar vor Start nochmals: vollständige Paketprüfung, gültige Aktivierung/Recovery, unveränderte Rohdokumente und sämtliche nativen Werte, unveränderter Installations-/Autostartzustand, bestätigte Sicherung und Prozessfreiheit.

## Start und technische Launcher-Prüfung

Start am **06.12.2026 um 12:32:06 Uhr Europe/Berlin**, ausschließlich neuer separater Kandidat mit bestehender konkreter Format-2-Datei. **Genau eine primäre Instanz, PID 19836**, korrekter tatsächlicher EXE-Pfad, Freigabeargument und Benutzer-SID; Hauptfenster vorhanden und Prozess reagiert. Bei Übergabe weiterhin dieselbe einzige Instanz.

| Prüfung | Ergebnis |
|---|---|
| V2-Aktivierung / Recovery | Gültig; Launcher initialisiert, keine Aktivierungsverweigerung oder Recovery-Sperre |
| Gesamtes Launcher-Rohdokument | Bytegleich vor/nach Start, Revision 29 unverändert; alle IDs, Inhalte, Reihenfolgen, Positionen, Icons und Darstellungen enthalten |
| Laden | Keine neue Launcher-Transaktion, keine automatische Ordnerauflösung oder Migration |
| Ressourcen / Backups / Herkunft | Alle **286 Launcher-Dateien** bytegleich; Legacy-Rohwert, Migrationsherkunft und Recovery-Bindung unverändert |
| Übrige Widget-Einstellungen | Alle **133 nativen Werte** mit Typ und Rohbytes unverändert |
| Installation / Autostart | Installierte **2.7.0.0**, EXE-Hash, HKCU/HKLM Run/RunOnce beider Registry-Ansichten, Startup-Dateien/-Ziele und relevante Tasks unverändert; Legacy-Autostart weiter deaktiviert |
| Anwendungslog | Erstes Startdelta: 42 Zeilen, keine WARN/ERROR/FATAL oder Aktivierungsverweigerung |
| Eigene produktive Bedienungstests | Keine CRUD-, Drag-, Lösch-, Duplizierungs-, Crash- oder Fehlerinjektionstests |

Die erfolgreiche Launcher-Startprüfung ist keine persönliche Funktionsabnahme und keine Behauptung bytegleicher sämtlicher laufender Betriebsdateien.

## Offener Statistikbefund – erneut beobachtet

Der ausdrücklich weiter offene Befund zeigt sich beim zusätzlichen Vergleich erneut: aktive `statistics.json` enthält vor diesem Start **neun Wallpaper-Datensätze**, unmittelbar nach dem Start **einen**. `StartedAt`, `DailyTrackingStartedAt` und `RecurrenceTrackingStartedAt` ändern sich. Dies ist mehr als ein gewöhnlicher zusätzlicher Aufrufzähler; fehlende Logfehler erklären es nicht. Die vorhandene `.bak` war beim Vergleich bytegleich zum ruhenden Ausgangsstand. Frühere und aktuelle Belege einschließlich vollständiger frischer Sicherung erhalten.

Keine Ursache als bewiesen darstellen, keine produktive Statistikfehlerbehebung behaupten. Die isolierte Fixture-Absicherung aus 03D ersetzt diese Klärung nicht. Keine Rücksetzung, Korrektur oder zusätzliche produktive Operation. Kandidat bleibt gemäß Übergabeauftrag laufen; keine uneingeschränkte technische Gesamtfreigabe wegen dieses offenen Befunds. Eine gesonderte Untersuchung bleibt erforderlich.

## Persönliche Abnahme und Halt

[Kompakte 03D-Checkliste](QUICKLAUNCHER_20_PHASE_03D_MANUAL_ACCEPTANCE.md): Mini-Verhalten und Bestand, Root↔Mini-Drag, gezielte Auflösung, Unterbaumkopie statt Widget-Kopie, weitere Drags unmittelbar nach bestätigtem/abgebrochenem Ordnerdialog sowie gespeicherte Ordnerstruktur nach regulärem Neustart. Acht von elf früheren Punkten weiterhin nur als nicht einzeln zugeordnete Benutzerbestätigung dokumentiert.

Der exakte Startbefehl dient dem persönlichen Neustarttest **nach regulärem Tray-Beenden**. Den offenen Statistikbefund dabei berücksichtigen; eine Wiederholung ist keine Fehlerbehebung. Nach Ordnererstellung ist ein älterer flacher Stand kein allgemein verlustfreier Rückkehrweg. Keine automatische Rücksetzung oder Legacy-Rückkehr.

Kandidat laufen lassen, persönliche Funktionsabnahme abwarten. Keine weiteren Designänderungen, Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, Merge/Rebase/Push oder Phase 04. R20 und R21 bleiben verpflichtende Phase-07-Release-Gates.
