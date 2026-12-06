# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-02`.
Abgeschlossene Schnellstarter-Branches: `feature/quicklauncher-20-phase-00` und
`feature/quicklauncher-20-phase-01`. Der geerbte Ausgangsbranch heißt
`feature/marketing-widget-export`. Der Marketing-Export wurde geprüft und als benötigtes internes Werkzeug akzeptiert;
Produkt- und Marketing-Builds strikt trennen. Keine Historienbereinigung ohne Auftrag.
Historische Abschlussberichte behalten ihre damaligen Branch-Bezeichnungen.

## Schnellstarter 2.0

Die gesamte Phase 01 einschließlich produktiver Migration und aller neun
persönlichen Sicht-/Funktionsprüfungen ist am 05.12.2026 vollständig abgenommen.
Abschlussbericht: docs/QUICKLAUNCHER_20_PHASE_01C3_MIGRATION_REPORT.md.
Der laufende separate V2-Stand, dessen Dateien, produktive Daten, Legacy-Original,
geschütztes Backup, private Freigabe und installierte Version bleiben unverändert.
Legacy-Autostart bleibt deaktiviert; keine eigenständige dauerhafte Umstellung.
Phase-02-Code 63e9319 und Vorbereitungsdokumentation 6bf6d73 sind freigegeben.
Der ausdrückliche produktive Wechsel ist ausgeführt: nach regulärem Tray-Beenden
und vollständig verifizierter ruhender privater Sicherung läuft der separate
normale Phase-02-Kandidat mit der konkret genehmigten Format-2-Datei.
Bericht: docs/QUICKLAUNCHER_20_PHASE_02_ACTIVATION_REPORT.md.
Persönliche Abnahme anhand docs/QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md
am 06.12.2026 durch den Benutzer für alle 14 Prüfpunkte bestätigt. Nicht vorhandene
Monitor-/DPI-Konfigurationen nicht als persönlich geprüft darstellen. Phase 02D
ist am 06.12.2026 zur Sicherung der 17 Umsetzungsdateien und zum kontrollierten
separaten Release-Wechsel freigegeben. Bestehende Format-2-Freigabe vorab prüfen;
bei notwendiger neuer konkreter Freigabe oder Blockern vor Wechsel anhalten.
Aktuellen bestätigten Benutzerbestand erfassen, keine Ein-Widget-/Elf-Einträge-
Annahme. Regulär beenden, Prozessende bestätigen, vollständig privat sichern und
verifizieren; erst dann neuen normalen Kandidaten starten. Keine eigenen
produktiven CRUD-/Duplizierungs-/Resize-/Crash-/Fehlertests. Kein zusätzlicher eigenständiger
Restart/Rollback, keine Remigration, Installation, Versionsanhebung,
Autostartänderung oder Ressourcenbereinigung. Kein Merge/Rebase/Push, keine
Phase 03. Alten separaten Stand und installierte 2.7.0 erhalten.
R20 Journal-Fortführung und R21 Wiederherstellungsassistent bleiben verbindliche
Phase-07-Release-Gates, bis gesonderter Freigabe nur geplant.
Private Belege/Sicherungen/Freigaben/Startpfade außerhalb Git.

Phase 02D: Kontextmenü-Löschen, Aktivierungscheckbox und Namens-Radiobuttons
sind isoliert implementiert. Bericht: docs/QUICKLAUNCHER_20_PHASE_02D_REPORT.md.
Nach technischem Start dem Benutzer zur persönlichen Kurzabnahme überlassen.
Phase 03 bleibt gesperrt; R20/R21 bleiben verpflichtende Phase-07-Release-Gates.
