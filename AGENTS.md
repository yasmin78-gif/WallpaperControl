# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-04`.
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

## Abgeschlossene Phase 03 und aktueller Phase-04-Auftrag

Phase 03 vollständig persönlich freigegeben: 03D 11/11, 03E 12/12, 03F 8/8.
Vollständigkeit der Implementierungscommits d0ad147, be3b8a0, dfc03cd, fd5d099
und ihrer Dokumentation geprüft; Abschlusscommit 23f1ae4 auf
feature/quicklauncher-20-phase-03. Abschlussbericht:
docs/QUICKLAUNCHER_20_PHASE_03_COMPLETION_REPORT.md.

Phase 04A/B/C ist gemeinsam ausschließlich isoliert umgesetzt auf
feature/quicklauncher-20-phase-04. Bestehendes Schema 2, zentraler Writer,
Ressourcen-/Backup-/Recovery-Verträge, Dialogservice und Containeroperationen
wiederverwendet. Bericht: docs/QUICKLAUNCHER_20_PHASE_04_REPORT.md.
Abnahmeplan: docs/QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md.
Die isolierte Phase-04-Implementierung ist freigegeben und als 4328dc1 gesichert.
Separater normaler Kandidat und vollständige private Sicherung sind verifiziert;
alle 20 relevanten Prüfgruppen erneut erfolgreich (3398 Prüfungen).
Vorbereitungsbericht: docs/QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md.
Ausdrückliche Wechsel-Freigabe für 4328dc1/9e0f642 ausgeführt: frische vollständige
ruhende private Sicherung unabhängig verifiziert, separater normaler Kandidat
mit bestehender konkreter Format-2-Datei gestartet. Technische Launcher-Prüfung
erfolgreich, Revision 47 und gesamter aktueller Bestand erhalten.
Bericht: docs/QUICKLAUNCHER_20_PHASE_04_ACTIVATION_REPORT.md.
Kandidaten laufen lassen; persönliche Abnahme aller 14 Punkte steht aus.
Keine weiteren eigenständigen produktiven Starts/Stopps, CRUD- oder Fehlertests.
03F ist nach neuen Multistartern kein allgemein verlustfreier Rückweg.
Keine weitere produktive Aktivierung oder Änderungen realer Konfiguration/Statistik,
keine eigenmächtigen Stopps/Neustarts des produktiven Standes, Migration,
Bereinigung, Installation, Versionsanhebung oder Autostartänderung. Keine
Phase 05/06, kein Merge/Rebase/Push. R20/R21 bleiben verpflichtende Phase-07-Gates.
Der frühere produktive Statistikbefund bleibt separat offen; nicht als behoben
behandeln und keine eigenmächtige Korrektur/Rücksetzung. Produktiven 03F-Stand,
alte Kandidaten, Backups, private Freigaben und installierte 2.7.0 erhalten.

Phase-06-Ergänzung ausschließlich verbindlich dokumentiert, nicht implementiert:
Drag ohne Modifikator verschiebt; Strg+Drag kopiert; Esc bricht ab; Modifikator
während Drag wechselbar, eindeutiges Copy-/Move-Feedback. Geltung innerhalb
eines Widgets, zwischen dessen Minis und unabhängigen Widgets. Vollständige
tiefe Ordner-/Multistarterkopien mit neuen IDs; Ordnerauflösung nur nach
tatsächlicher Entfernung. Phase 05/06 bleiben bis ausdrücklicher Freigabe gesperrt.
