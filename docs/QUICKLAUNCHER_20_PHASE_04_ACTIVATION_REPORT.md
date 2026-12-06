# Phase 04 – kontrollierter produktiver Kandidatenwechsel

Stand: 06.12.2026. **Wechsel und technische Launcher-Startprüfung ausgeführt; persönliche Funktionsabnahme offen.** Der Kandidat läuft und wird dem Benutzer überlassen. Der bekannte Statistikbefund wurde erneut beobachtet und bleibt separat offen; keine uneingeschränkte technische Gesamtfreigabe.

## Freigabe und Git

Ausdrückliche Benutzerfreigabe für Implementierungscommit **`4328dc194ca0abc2a56913f38ee85a6860d3b9e4`**, Vorbereitungscommit **`9e0f642`** und den vorbereiteten normalen Kandidaten auf **`feature/quicklauncher-20-phase-04`**. Ablauf gemäß Abschnitt 8 des [Vorbereitungsberichts](QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md).

Ausgangsstatus sauber, Index leer; Branch unverändert. Kein neuer Anwendungscode und keine Designänderung. Ausschließlich Aktivierungsbericht, persönliche Checkliste, aktive Statusverweise und die ausdrücklich beauftragte Phase-06-Planungsfestlegung werden nach dem Wechsel in einem separaten Dokumentationscommit gesichert; danach Git-Status sauber. Keine privaten Daten, Aktivierungsdateien oder Startpfade in Git. Kein Merge, Rebase oder Push.

## Erneute Kandidaten- und Aktivierungsprüfung

Genau das vorbereitete separate normale Paket aus `4328dc1` verwendet; kein neuer Build und kein Austausch von Dateien. **475 Dateien / 304.264.175 Bytes**, sämtliche relativen Pfade, Längen und SHA256 erneut vollständig gegen das vorbereitete Manifest und unabhängig geprüft. Version **2.7.0 / 2.7.0.0** unverändert, Marketing-Render-Typ ausgeschlossen. Die Vorbereitung umfasst 3.398 erfolgreiche Prüfungen und fehler-/warnungsfreien Release-Build; für diesen Wechsel keine erneuten produktiven Funktionsprüfungen.

- EXE-SHA256: `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A`.
- DLL-SHA256: `3BB82BC39DFFC64E72F9356431FAEF6DD6A006916A34A7556A49EF09A4D6C1D1`.
- Bestehende konkrete Format-2-Datei: SHA256 `339FE579E7E4A98499FBE7A271A5FD440B812F2305F1B1658AC1D1A6DD1CBF5C`.

Mit byteidentischer Kandidaten-Assembly lesend geprüft: SID/Profil, Registry-/Ressourcenidentität, Legacy-Hash, Migrationsherkunft, Mindestrevision, Backup-/Recovery-Bindung gültig. `MigrationApproved=false`; bestehende Datei unverändert, keine neue Freigabedatei. Alle vorhandenen Recovery-/Backup-Belege einschließlich geschütztem Original und Migrationsplan akzeptiert. Kandidatenpaket und konkrete Aktivierungsdatei unmittelbar vor und nach Start erneut exakt.

## Tatsächlicher Ausgangsbestand

Aktueller bestätigter Bestand erneut vollständig lesend erfasst: **Schema 2, Revision 47, ein Widget mit elf Einzelstartern, keine Launcher-Ordner oder Multistarter**. V2-/Legacy-Hashes und Aktivierungsdatei stimmen mit der Vorbereitung überein. Maßgeblich ist dieser tatsächlich erfasste Bestand, keine historische Sollanzahl.

Vollständige DTOs und native Rohwerte enthalten alle IDs, Ziele, Reihenfolgen, Icons, Positionen, Abmessungen und Darstellungsparameter. Acht eigene Ressourcenreferenzen vorhanden, keine fehlende; keine externen Ressourcenreferenzen. Keine Änderungen oder produktiven CRUD-/Starttests vorgenommen.

## Prozessfreiheit und neue vollständige ruhende Sicherung

Zu Beginn und unmittelbar vor Start **null primäre WallpaperControl-Prozesse und null zugehörige Profil-WebViews**. Kein reguläres Tray-Beenden erforderlich; keine Instanz erzwungen beendet. Nicht die frühere Vorbereitungssicherung wiederverwendet, sondern unmittelbar für diesen Wechsel neu erstellt:

- Vollständige Local-/Roaming-Anwendungsdatenbäume: **15.584 Dateien / 2.162.339.191 Bytes** und sämtliche **1.606 Verzeichnisse**, leere eingeschlossen.
- Registry-Export und **133 native Werte in fünf Schlüsseln**, Datentyp und Rohbytes eingeschlossen.
- Alle Ressourcen, Backups, geschütztes Legacy-Original, Migrations-/Recovery-Belege und beide bestehenden Aktivierungsdateien.
- Kopien vollständig zurückgelesen, danach Originale und native Werte erneut verglichen. Separater unabhängiger Prüflauf mit anderem Hashpfad liest sämtliche Quellen und Kopien nochmals und prüft zusätzlich Verzeichnisse, Rohdokumente, Kandidatenpakete und Aktivierungskopien.

Ergebnisse **FullyVerified** und **IndependentlyVerified**. Rund **1,181 TB frei** nach Sicherung, ausreichend Reserve. Unmittelbar vor Start nochmals gültige Recovery-/Aktivierungsprüfung, bytegleiche Rohdokumente/native Werte, vollständige Paketprüfung, unveränderter Installations-/Autostartzustand und Prozessfreiheit bestätigt. Private vollständige Sicherung und Einzelbelege außerhalb Git.

## Start und technische Prüfung

Am **06.12.2026 um 15:23:52 Uhr Europe/Berlin** ausschließlich den vorbereiteten separaten normalen Phase-04-Kandidaten mit bestehender konkreter Format-2-Datei gestartet. **Genau eine primäre Instanz, PID 55900**. Tatsächlicher EXE-Pfad, geladenes `WallpaperControl.dll`-Modul, Benutzer-SID und konkretes Freigabeargument stimmen. Hauptfenster „Wallpaper Control“ vorhanden, Prozess reagiert.

| Prüfung | Ergebnis |
| --- | --- |
| V2-Aktivierung | Erfolgreich; richtiger Freigabestart, ein initialisierter Launcher-Host, keine Aktivierungsverweigerung |
| Aktueller Bestand | Vollständiges Launcher-Rohdokument vor/nach Start bytegleich, Revision 47; alle elf Einzelstarter und sämtliche IDs/Ziele/Reihenfolgen/Positionen/Darstellungen erhalten |
| Ressourcen / Backups / Herkunft | Alle **321 Launcher-Dateien** bytegleich; Legacy-Rohwert, Migrationsherkunft und Recovery-Bindung unverändert |
| Übrige Widget-Einstellungen | Alle **133 nativen Werte** einschließlich Typ und Rohbytes exakt unverändert |
| Laden | Keine neue Launcher-Transaktion, erneute Migration oder automatische Ordnerauflösung |
| Recovery | Nach Start mit Kandidaten-Assembly gültig, keine Recovery-/Aktivierungssperre |
| Installation / Autostart | Installierte **2.7.0.0**, EXE-Hash, Run/RunOnce beider Registry-Ansichten, Startup-Dateien/-Ziele und relevante Tasks vorher/nachher identisch; Legacy-Autostart weiter deaktiviert |
| Startlog | Erfasstes Delta **42 Zeilen**, keine WARN/ERROR/FATAL, Aktivierungsverweigerung oder ungefangene Ausnahme; ein Launcher-Host bereit |
| Eigene produktive Funktionsprüfung | Keine Schnellstarteränderungen, CRUD-/Drag-/Fehlertests oder Programmstarts über Multistarter |

Die Startprüfung bestätigt den technischen Launcher-Zustand, nicht die noch ausstehende persönliche Bedienabnahme oder Bytegleichheit sämtlicher laufender Betriebsdateien.

## Separat offener Statistikbefund

Beim Start erneut Diskontinuität der aktiven Roaming-`statistics.json`: **zwei Wallpaper-Datensätze vor Start, einer danach**. `StartedAt`, `DailyTrackingStartedAt`, `RecurrenceTrackingStartedAt` und `LastCountedWallpaperPath` ändern sich ebenfalls. Die weiteren beobachteten Statistikdateien sind im Prüfzeitpunkt bytegleich. Ruhender Vorherstand und beobachteter Nachherstand privat gesichert.

Dies entspricht dem bereits separat offenen Befund; Ursache und produktive Behebung bleiben ungeklärt. Keine Statistikdaten korrigiert, zurückgesetzt oder zur vermeintlichen Reparatur neu erzeugt. Keine automatische Rücksicherung, Remigration oder Legacy-Rückkehr. Keine uneingeschränkte technische Gesamtfreigabe behauptet. Weitere produktive Aktionen enden mit der Übergabe des laufenden Kandidaten.

## Persönliche Abnahme und Neustart

Die [kompakte persönliche Checkliste mit allen 14 Punkten](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md) ist für den laufenden Kandidaten aktualisiert; sämtliche persönlichen Ergebnisse bleiben offen. Reale Programme und produktive Funktionsprüfungen ausschließlich durch den Benutzer. Exakter Startbefehl im Chat und privat für einen regulären Neustarttest hinterlegt; erst nach vollständigem **Tray → Beenden** erneut verwenden.

Nach neuen Multistartern ist 03F kein allgemein verlustfreier Rückweg. Keine automatische Rücksicherung; Rückwechsel nur nach gesondertem Auftrag, aktuellem vollständigem Sicherungsstand und konkreter Verlust-/Kompatibilitätsprüfung.

## Ausschließlich dokumentierte Phase-06-Festlegung

R14 und Phase-06-Planung verbindlich ergänzt: ohne Modifikator verschieben, Strg+Drag kopieren, Esc abbrechen; Modifikator während Drag wechselbar und eindeutiges Copy-/Move-Feedback. Geltung innerhalb eines Widgets, zwischen dessen Minis und unabhängigen Widgets. Vollständige tiefe Ordner-/Multistarterkopien mit neuen IDs; automatische Ordnerauflösung nur nach tatsächlicher Entfernung. **Keine Implementierung dieser Ergänzung; Phase 05/06 weiter bis ausdrücklicher Freigabe gesperrt.**

## Haltepunkt

**Phase-04-Kandidat laufen lassen und zur persönlichen Funktionsabnahme halten.** Keine weiteren eigenständigen produktiven Aktionen, Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, automatische Rücksetzung oder Merge/Rebase/Push. Der Statistikbefund bleibt separat offen. **R20/R21 bleiben verpflichtende Phase-07-Release-Gates.**
