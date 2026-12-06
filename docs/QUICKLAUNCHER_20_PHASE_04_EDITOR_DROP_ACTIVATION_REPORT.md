# Phase 04 – Testkandidat mit Editor-Drops und Lokalisierungskorrektur

Stand: 06.12.2026. Auf ausdrücklichen Benutzerwunsch „öffne mir bitte einen Kandidaten mit dem ich testen kann“ separat gebaut und kontrolliert gestartet. Keine eigenen produktiven Funktionsprüfungen. Persönliche Abnahme offen; Kandidaten laufen lassen.

## Herkunft und Paket

Branch `feature/quicklauncher-20-phase-04`, HEAD `fdef743`. Bereits getestete Zusatzänderungen bleiben vollständig **uncommittet und unstaged**. Kein neuer Implementierungscommit behauptet: privates exaktes Git-Archiv von HEAD plus expliziter Overlay der 15 damaligen zugehörigen Quell-/Test-/Dokumentations-/Vorschaudateien. Jeder Overlaypfad nach Länge/SHA256 erfasst und kopiert; Original-Arbeitsverzeichnis nicht zum Publish verwendet. Private Quellkopie und Provenienzmanifest erhalten.

Separater normaler Release-Publish, selbstständig `win-x64`, `MarketingExport=false`, kein SingleFile; keine Warnungen/Fehler. Version **2.7.0 / 2.7.0.0** unverändert. **475 Dateien / 304.296.951 Bytes**, vollständig inventarisiert, schreibgeschützt und mehrfach unabhängig verifiziert. DLL-SHA256 **`D8A11293101917D73BF22F60EB49049856B2DFEF4AA6B1660083520EF9BC2DD9`**. Externer Joblistenimport enthalten, Marketing-Render-Typ ausgeschlossen. Das bisherige Phase-04-Paket bleibt unverändert erhalten.

Aus genau dieser Quellkopie erneut **276 Phase-04-Prüfungen und 12 Lokalisierungsprüfungen erfolgreich**, Testprojekt-Build ohne Warnungen/Fehler. Vorherige Debug-/Release-Lokalisierungsprüfung und ergänzende 03F-/Usability-/Shared-UI-Prüfungen bleiben im [Editor-Drop-Bericht](QUICKLAUNCHER_20_PHASE_04_EDITOR_DROP_REPORT.md) dokumentiert. Testausführung vor der akzeptierten ruhenden Sicherung abgeschlossen.

## Tatsächlicher Bestand und frische Sicherung

Keine primäre Instanz und keine zugehörigen Profil-WebViews vor Sicherung/Start; kein Tray-Beenden oder erzwungener Stopp erforderlich. Kandidaten-Assembly prüft ausschließlich lesend das aktuelle Profil: **Schema 2, Revision 50, ein Widget mit neun Wurzelelementen**, insgesamt **elf Einzelstarter und ein Launcher-Ordner**. Drei Einzelstarter liegen innerhalb dieses Ordners. Acht eigene Ressourcenreferenzen vorhanden, keine fehlende; keine externen Ressourcenreferenzen. Frühere Revision 47 und elf Wurzelelemente sind keine Sollvorgabe.

Bestehende konkrete Format-2-Datei unverändert, SHA256 `339FE579E7E4A98499FBE7A271A5FD440B812F2305F1B1658AC1D1A6DD1CBF5C`; Profil/SID, Registry-/Ressourcenidentität, Legacy-/Migrationsherkunft, Mindestrevision und sämtliche Backup-/Recovery-Belege gültig. `MigrationApproved=false`, keine neue Aktivierungsdatei oder Migration.

Unmittelbar für diesen Start neue vollständige ruhende private Sicherung: **15.590 Dateien / 2.162.368.536 Bytes**, **1.606 Verzeichnisse**, Registry-Export und **133 native Werte in fünf Schlüsseln** einschließlich Datentyp und Rohbytes. Ressourcen, Backups, geschütztes Legacy-Original, Migrations-/Recovery-Belege und beide Aktivierungsdateien enthalten. Erster vollständiger Quellen-/Kopienvergleich und unabhängiger zweiter Hashpfad erfolgreich: **FullyVerified / IndependentlyVerified**. Rund 1,177 TB frei. Einzelbelege, Sicherung und Startpfade außerhalb Git.

## Start und technische Prüfung

**06.12.2026, 15:49:47 Uhr Europe/Berlin**, ausschließlich neuen Kandidaten mit bestehender konkreter Format-2-Datei gestartet. **Eine primäre Instanz, PID 45752**; tatsächlicher EXE-Pfad, geladenes DLL-Modul, Benutzer-SID und Freigabeargument korrekt. Hauptfenster vorhanden, Prozess reagiert.

- Erfolgreiche V2-Aktivierung, ein initialisierter Launcher-Host; keine Recovery-/Aktivierungssperre.
- Vollständiges V2-/Legacy-Rohdokument, Revision 50, sämtliche Inhalte/IDs/Reihenfolgen/Positionen/Darstellungsparameter und Herkunft bytegleich vor/nach Start.
- Alle **327 Launcher-Dateien** einschließlich Ressourcen, Backups und Recovery-Belegen bytegleich; keine Migration, automatische Ordnerauflösung oder neue Launcher-Transaktion.
- Alle **133 nativen Werte** und sämtliche übrigen gespeicherten Widget-Einstellungen exakt erhalten.
- Installation 2.7.0.0, EXE-Hash und vollständiger Autostartbeleg vorher/nachher unverändert.
- Erfasstes Startlogdelta **66 Zeilen**, keine WARN/ERROR/FATAL oder Aktivierungsverweigerung.
- Keine Programme über Multistarter gestartet, keine eigenen produktiven CRUD-/Drag-/Fehlertests. Testbedienung ausschließlich durch den Benutzer.

## Statistik und Übergabe

Bekannter Statistikbefund bleibt separat offen. Aktive Roaming-`statistics.json` und `.bak` ändern sich beim Start; aktuelle Beobachtung **ein → zwei Wallpaper-Datensätze** in der aktiven Datei, **ein → ein** im Backup, zusätzlich geänderte Tracking-Zeitpunkte/letzter Wallpaperpfad. Daraus weder einen weiteren Verlust noch eine Behebung des früheren Befunds ableiten. Vorher-/Nachherstände privat erhalten; keine Korrektur oder Rücksetzung. Die erfolgreiche Launcher-Prüfung ist keine uneingeschränkte technische Gesamtfreigabe.

Kandidat zum persönlichen Testen geöffnet. Ergänzend zur [14-Punkte-Checkliste](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md) nun insbesondere Programme/Verknüpfungen aus Explorer/Desktop in die Auftragsliste ziehen, Mehrfachdrop, Einfügeposition sowie Speichern/Abbrechen prüfen. Exakter Neustartbefehl privat gespeichert und im Chat verlinkt; erst nach vollständigem **Tray → Beenden** verwenden. Die Zusatzfunktionen sind in diesem separaten Kandidaten enthalten; F5 wurde nicht umkonfiguriert.

Keine Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, automatische Rücksicherung oder Legacy-Fallbacks. Kein Commit/Merge/Rebase/Push. R20/R21 unverändert verpflichtend; Phase 05/06 weiterhin gesperrt. **Halt zur persönlichen Funktionsabnahme, Kandidaten laufen lassen.**
