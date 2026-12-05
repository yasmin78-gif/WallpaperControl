# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktive Schnellstarter-Branches: `feature/quicklauncher-20-phase-00` und
`feature/quicklauncher-20-phase-01`. Der geerbte Ausgangsbranch heißt
`feature/marketing-widget-export`. Dessen Änderungen dürfen nicht ungeprüft in
`master` übernommen werden. Keine Historienbereinigung ohne Auftrag.
Historische Abschlussberichte behalten ihre damaligen Branch-Bezeichnungen.

## Schnellstarter 2.0

Phase 00, 01A und 01B sind vollständig freigegeben, einschließlich D01–D12,
Modellbudgets und Backup-/Retention-Parametern. Aktuell ist ausschließlich 01C.1
beauftragt: isolierter Migrationsleser/-plan/-koordinator, Rohdatenerhalt,
geschützte Legacy-Sicherungen und Tests. Keine realen Benutzerkonfigurationen
lesen oder migrieren, keine produktive V2-Initialisierung oder UI-/Writer-Umstellung.
Änderungen für 01C.1 uncommittet zur manuellen Abnahme lassen.
01C.2 (Repository-Integration) und 01C.3 (kontrollierte produktive Migration)
erst nach gesonderter ausdrücklicher Freigabe. Backup-Diagnose für Phase 07 planen,
noch keine Oberfläche implementieren. Kein Merge, Rebase, Push, produktiver
Installationslauf oder Versionswechsel.
