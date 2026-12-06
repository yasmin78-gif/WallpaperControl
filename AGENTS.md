# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-03`.
Abgeschlossene Schnellstarter-Branches: `feature/quicklauncher-20-phase-00` und
`feature/quicklauncher-20-phase-01`. Der geerbte Ausgangsbranch heißt
`feature/marketing-widget-export`. Der Marketing-Export wurde geprüft und als benötigtes internes Werkzeug akzeptiert;
Produkt- und Marketing-Builds strikt trennen. Keine Historienbereinigung ohne Auftrag.
Historische Abschlussberichte behalten ihre damaligen Branch-Bezeichnungen.

## Schnellstarter 2.0

Die gesamte Phase 01 einschließlich produktiver Migration und aller neun
persönlichen Sicht-/Funktionsprüfungen ist am 05.12.2026 vollständig abgenommen.
Abschlussbericht: docs/QUICKLAUNCHER_20_PHASE_01C3_MIGRATION_REPORT.md.
Der bestehende separate V2-Stand, dessen Dateien, produktive Daten, Legacy-Original,
geschütztes Backup, private Freigabe und installierte Version bleiben unverändert.
Legacy-Autostart bleibt deaktiviert; keine eigenständige dauerhafte Umstellung.
Phase 02 (63e9319, Vorbereitung 6bf6d73, Abnahme 67914b5) ist vollständig
abgeschlossen; der Benutzer hat am 06.12.2026 alle 14 persönlichen Punkte bestätigt.
Nicht vorhandene Monitor-/DPI-Konfigurationen nicht als persönlich geprüft darstellen.
Phase 02D einschließlich kompakter Radiobutton-Abstände ist als a38034f freigegeben
und kontrolliert produktiv gestartet: reguläres Tray-Beenden, bestätigtes Prozessende,
vollständig verifizierte ruhende private Sicherung, unveränderte konkret genehmigte
Format-2-Datei, separater normaler Release-Kandidat. Aktueller bestätigter Bestand
und alle Ressourcen/Backups/Recovery-Belege sind beim Start unverändert erhalten.
Bericht: docs/QUICKLAUNCHER_20_PHASE_02D_ACTIVATION_REPORT.md.
Persönliche Kurzabnahme aller vier Punkte am 06.12.2026 durch den Benutzer bestätigt.
Produktiven Zustand dem Benutzer überlassen; keine eigenen produktiven
CRUD-/Duplizierungs-/Resize-/Crash-/Fehlertests. Kein eigenständiger weiterer
Restart/Rollback, keine Remigration, Installation, Versionsanhebung,
Autostartänderung oder Ressourcenbereinigung. Kein Merge/Rebase/Push, keine
weitere produktive Aktivierung ohne Auftrag. Alte separate Stände und installierte 2.7.0 erhalten.
R20 Journal-Fortführung und R21 Wiederherstellungsassistent bleiben verbindliche
Phase-07-Release-Gates, bis gesonderter Freigabe nur geplant.
Private Belege/Sicherungen/Freigaben/Startpfade außerhalb Git.

## Aktueller Phase-03-Stand (ersetzt alte Vorbereitungsgrenzen)

03A/B/C wurden als d0ad147 gesichert, nach gesonderter Freigabe kontrolliert
produktiv gestartet und dem Benutzer überlassen. Historische Berichte bleiben
unverändert. Phase 03D ist persönlich vollständig abgenommen: alle elf von elf Punkten vom
Benutzer am 06.12.2026 bestätigt. Statistikbefund aus
docs/QUICKLAUNCHER_20_PHASE_03_ACTIVATION_REPORT.md nicht als gelöst behandeln
oder ungefragt produktiv korrigieren. Keine aktuelle Prozess-ID unterstellen.

03D ist nach ausdrücklicher Freigabe als be3b8a0 gesichert und am 06.12.2026
kontrolliert produktiv gestartet. Separater normaler Kandidat, bestehende gültige
Format-2-Datei, vollständig verifizierte frische ruhende private Sicherung.
Keine primäre Instanz vor Wechsel; danach genau eine korrekte Instanz. Launcher-
Rohdokument (Revision 29), alle 286 Launcher-Dateien und 133 native Werte sowie
Installation/Autostart unverändert. Keine automatische Auflösung beim Laden.
Bericht: docs/QUICKLAUNCHER_20_PHASE_03D_ACTIVATION_REPORT.md.
Persönliche Checkliste: docs/QUICKLAUNCHER_20_PHASE_03D_MANUAL_ACCEPTANCE.md.

Statistikdiskontinuität erneut beobachtet: neun Datensätze vor Start, einer danach,
neue Tracking-Startzeitpunkte. Befund separat offen, keine uneingeschränkte
technische Gesamtfreigabe; keine eigenmächtige Korrektur oder Rücksetzung. Die
Fixture-Absicherung ist keine produktive Statistikfehlerbehebung. Kandidat laufen
lassen; persönliche 03D-Funktionsabnahme vollständig bestätigt. Keine eigenen produktiven
CRUD-/Fehlertests, weiteren Designänderungen, Neustarts/Rollbacks, Migration,
Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung,
Merge/Rebase/Push oder Phase 04 ohne neuen Auftrag. Private Belege außerhalb Git.

Persönliche Phase-03D-Abnahme vollständig (11/11), dokumentiert unter
 docs/QUICKLAUNCHER_20_PHASE_03D_ACCEPTANCE_REPORT.md. Statistikbefund bleibt offen.
Phase 03E ist ausschließlich isoliert beauftragt: Leerflächenklick, temporäre
Fensterkaskaden und sichere Ordnerentfernung. Keine produktive Aktivierung,
Daten-/Statistikänderung, eigenmächtige Beendigung/Neustarts oder Phase 04.
03E vollständig uncommittet/unstaged vorlegen und zur manuellen Freigabe halten.

Phase 03E isoliert umgesetzt und mit 260 neuen Prüfungen vorgelegt; Bericht:
docs/QUICKLAUNCHER_20_PHASE_03E_REPORT.md. Temporäre zusammenhängende Kaskaden,
Leerflächenklick und sichere Mini-Ordnerentfernung über zentralen Writer.
Implementierung vollständig uncommittet/unstaged, manuelle Freigabe offen.
Keinen produktiven 03E-Kandidaten starten oder realen Testbestand verändern.

Neueste Freigabe: Phase 03E vollständig freigegeben. Commit, separaten normalen
Kandidaten, lesende Bestands-/Format-2-/Recovery-Prüfung und anschließend
kontrollierten produktiven Wechsel ohne weiteren Zwischenhalt durchführen,
sofern alle Sicherheitsprüfungen bestehen. Frische vollständige private ruhende
Sicherung verifizieren; danach persönliche Funktionsabnahme abwarten.
Statistikbefund bleibt separat offen, keine Korrektur/Rücksetzung. Keine Phase 04.
