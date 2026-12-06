# Phase 04 – Startmenü-Drops und neuer Testkandidat

Stand: 06.12.2026. Auf Benutzerwunsch ergänzt und separat zum Testen gestartet. Branch `feature/quicklauncher-20-phase-04`, Basis `fdef743` plus privat exakt gesicherter uncommitteter Overlay. Sämtliche Zusatzänderungen bleiben uncommittet und unstaged; kein Merge/Rebase/Push.

## Korrektur

Der bisherige Jobeditor verarbeitete Dateipfade und URL-Text, keine Shell-IDListen. Startmenü-Angebote werden nun über die vorhandene `LauncherShellDrop`-Verarbeitung übernommen: reale Dateisystemziele direkt, virtuelle Shell-Identitäten als echte Windows-Verknüpfungen. Ein unbrauchbares zusätzliches FileDrop-Angebot verhindert den Shell-Fallback nicht. OLE-Inhalte werden ausschließlich während des Drop-Callbacks materialisiert, nicht beim Hover oder späteren Speichern.

Temporäre Verknüpfungen gehören zum Editorentwurf. Der zentrale Dialogpfad hält Editor und Ressourcenschutz nun bis zum Abschluss der zentralen Speicheroperation am Leben. Der bestehende Writer importiert die vollständige Verknüpfung in verwaltete Ressourcen; anschließend werden ausschließlich eigene temporäre Dropverzeichnisse entfernt. Bei Abbrechen bleibt der bestätigte Bestand unverändert. Keine Programme gestartet, keine Quellprogramme verschoben, keine parallele Import-/Persistenzimplementierung, keine produktive Ressourcenbereinigung.

## Prüfungen und Paket

**734 Prüfungen erfolgreich:** Phase 04 312 (36 zusätzliche Shell-/Startmenü-Prüfungen), Launcher-Widget 135, Phase 03F 275, Lokalisierung 12. Native synthetische Shell-IDListen über echte WinForms-Drop-Ereignisse geprüft: Dateisystemprogramm, virtuelle AppsFolder-Identität, unbrauchbarer FileDrop, Hover ohne Payloadzugriff, synchroner einmaliger Payloadzugriff, Cancel, tatsächlicher modaler Save über `LauncherMultiUi`, Überleben der verwalteten Verknüpfung nach Editor-/OLE-Freigabe und ungültige PIDLs. Keine realen Benutzerprogramme gestartet. Die persönliche Bedienung des tatsächlichen Windows-Startmenüs bleibt dem Benutzer überlassen.

Regressionstest-Build und normaler selbstständiger Release-Publish ohne Warnungen/Fehler. Separates normales `win-x64`-Paket, `MarketingExport=false`, Version 2.7.0 / 2.7.0.0 unverändert: **475 Dateien / 304.298.499 Bytes**. DLL-SHA256 **`BA4FB9D090718089FF4779BE019362833504EEC1DE79402634931D4D1A34705F`**. Vollständiges schreibgeschütztes Paketmanifest, Quelloverlay und alte Kandidaten privat erhalten; historische Testvorschauen unverändert wiederhergestellt.

## Kontrollierter Start

Vor Sicherung/Start keine primäre Instanz und keine zugehörigen Profil-WebViews. Aktueller Bestand lesend mit byteidentischer Kandidaten-Assembly geprüft: **Schema 2, Revision 50, ein Widget mit neun Wurzelelementen**, insgesamt **elf Einzelstarter und ein Ordner**, davon drei Einzelstarter im Ordner. Alle acht eigenen Ressourcenreferenzen vorhanden. Bestehende konkrete Format-2-Datei unverändert, Profil/SID, Herkunft und sämtliche Backup-/Recovery-Belege gültig; keine Migration.

Unmittelbar für diesen Start neue vollständige ruhende private Sicherung: **15.590 Dateien / 2.162.412.235 Bytes**, **1.606 Verzeichnisse**, Registry-Export und **133 native Werte in fünf Schlüsseln** einschließlich Datentyp und Rohbytes. Ressourcen, Backups, geschütztes Legacy-Original, Migrations-/Recovery-Belege und Aktivierungsdateien enthalten. Vollständiger Vergleich und unabhängiger zweiter Hashpfad erfolgreich: **FullyVerified / IndependentlyVerified**. Rund 1,174 TB frei. Private Einzelbelege außerhalb Git.

Korrigierten Kandidaten am 06.12.2026 mit bestehender konkreter Format-2-Datei gestartet: **eine primäre Instanz, PID 54716**. EXE-Pfad, geladenes DLL-Modul, Benutzer-SID und Freigabeargument korrekt; Hauptfenster vorhanden, Prozess reagiert. V2-Aktivierung erfolgreich, ein Launcher-Host bereit. Vollständiges V2-/Legacy-Rohdokument und Revision 50 bytegleich, alle **327 Launcher-Dateien** sowie **133 native Registry-Werte** exakt unverändert. Keine automatische Ordnerauflösung oder neue Launcher-Transaktion. Installation 2.7.0.0 und Autostart vorher/nachher identisch. Startlogdelta **44 Zeilen**, keine WARN/ERROR/FATAL oder Aktivierungsverweigerung.

Der bekannte Statistikbefund bleibt separat offen; aktive Statistikdatei beim Start erneut von zwei auf einen Wallpaper-Datensatz verändert, Vorher-/Nachherstände privat gesichert. Keine Korrektur, Rücksetzung oder Behebung behauptet. Keine uneingeschränkte technische Gesamtfreigabe. Keine eigenen produktiven CRUD-/Start-/Fehlertests; die persönliche Startmenü-Funktionsprüfung steht aus.

## Übergabe

Kandidat laufen lassen. Benutzer prüft insbesondere direkte Drops aus dem Startmenü, anschließendes Speichern sowie Erhalt nach erneutem Öffnen/Neustart. Exakter Startbefehl privat gespeichert und im Chat verlinkt; erst nach vollständigem **Tray → Beenden** verwenden. F5 nicht umkonfiguriert.

Keine Installation, Versionsanhebung, Autostartänderung, Remigration, automatische Rücksicherung oder Legacy-Fallbacks. R20/R21 unverändert verpflichtend, Statistikbefund offen, Phase 05/06 weiterhin gesperrt. **Halt zur persönlichen Abnahme.**
