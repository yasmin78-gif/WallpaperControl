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
Phase 03E ist nach ausdrücklicher Freigabe als dfc03cd gesichert und am 06.12.2026
um 13:48 Uhr kontrolliert produktiv gestartet. Separater normaler Kandidat mit
bestehender gültiger Format-2-Datei, vollständig verifizierte frische ruhende
private Sicherung. Vor Wechsel keine primäre Instanz, danach genau eine korrekte
Instanz. Rohdokument Revision 42, alle 311 Launcher-Dateien und 133 native Werte
sowie Installation/Autostart unverändert; verschachtelte Struktur einschließlich
Leer-/Ein-Kind-Ordnern erhalten, keine automatische Auflösung beim Laden.
Bericht: docs/QUICKLAUNCHER_20_PHASE_03E_ACTIVATION_REPORT.md.
Checkliste: docs/QUICKLAUNCHER_20_PHASE_03E_MANUAL_ACCEPTANCE.md.

Persönliche 03E-Funktionsabnahme vollständig bestätigt (12/12). Kandidat laufen lassen und dem Benutzer
überlassen; keine eigenen produktiven CRUD-/Fehlertests. Statistikdiskontinuität
erneut beobachtet (vier Datensätze vor Start, einer danach; neue Tracking-Zeiten).
Befund separat offen, keine uneingeschränkte technische Gesamtfreigabe oder
Statistikfehlerbehebung behaupten, keine Korrektur/Rücksetzung. Keine weiteren
Designänderungen, Neustarts/Rollbacks, Migration, Installation, Versionsanhebung,
Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push oder Phase 04 ohne
neuen Auftrag. Private Belege außerhalb Git; R20/R21 bleiben Phase-07-Gates.

Persönliche Phase-03E-Abnahme am 06.12.2026 vollständig bestätigt (12/12).
Bericht: docs/QUICKLAUNCHER_20_PHASE_03E_ACCEPTANCE_REPORT.md.
Phase 03F ist nach ausdrücklicher Freigabe als fd5d099 gesichert und am 06.12.2026
um 14:24 Uhr kontrolliert produktiv gestartet. Separater normaler Kandidat mit
bestehender gültiger Format-2-Datei, vollständig verifizierte frische ruhende
private Sicherung. Vor Wechsel keine primäre Instanz, danach genau eine korrekte
Instanz. Rohdokument Revision 46, alle 319 Launcher-Dateien und 133 native Werte
sowie Installation/Autostart unverändert; tatsächlicher aktueller Bestand erhalten,
keine automatische Auflösung beim Laden oder erneute Migration.
Bericht: docs/QUICKLAUNCHER_20_PHASE_03F_ACTIVATION_REPORT.md.
Checkliste: docs/QUICKLAUNCHER_20_PHASE_03F_MANUAL_ACCEPTANCE.md.

Persönliche 03F-Abnahme zu Dialoghierarchie und einheitlicher Ordnerentfernung
offen. Kandidat laufen lassen und dem Benutzer überlassen; keine eigenen
produktiven CRUD-/Fehlertests. Statistikdiskontinuität erneut beobachtet (drei
Datensätze vor Start, zwei danach; neue Tracking-Zeiten). Befund separat offen,
keine uneingeschränkte technische Gesamtfreigabe oder Statistikfehlerbehebung
behaupten, keine Korrektur/Rücksetzung. Keine weiteren Designänderungen,
Neustarts/Rollbacks, Migration, Installation, Versionsanhebung, Autostartänderung,
Ressourcenbereinigung, Merge/Rebase/Push oder Phase 04 ohne neuen Auftrag.
Private Belege außerhalb Git; R20/R21 bleiben verpflichtende Phase-07-Gates.

Neuester Auftrag: Phase 03 vollständig abgeschlossen; persönliche Phase-03F-Abnahme
8/8 bestätigt. Bericht: docs/QUICKLAUNCHER_20_PHASE_03_COMPLETION_REPORT.md.
Phase 04A/B/C gemeinsam isoliert autorisiert auf neuem Branch
feature/quicklauncher-20-phase-04, erstellt aus abgeschlossenem Phase-03-Stand.
Vorhandenes Schema 2/Writer/Ressourcenschutz/Dialogservice wiederverwenden.
Keine produktive Aktivierung, reale Konfigurations-/Statistikänderung, Migration,
Bereinigung, Installation, Version/Autostartänderung oder Phase 05/06. Kein
Merge/Rebase/Push. Phase 04 uncommittet/unstaged zur manuellen Freigabe vorlegen.
Statistikbefund separat offen und R20/R21 unverändert erhalten.
