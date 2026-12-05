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

Phase 00 und Phase 01A einschließlich D01–D12 und Modellschutzbudgets sind
freigegeben. Aktuell ist ausschließlich Phase 01B beauftragt: isolierte V2-
Persistenz, Commit-/Backup-/Restore-Infrastruktur, Ressourcenhaltung und Tests.
Kein produktiver V2-Start, keine Umstellung bestehender Schreibwege, keine
Migration realer Konfigurationen. Phase-01B-Änderungen zur manuellen Abnahme
uncommittet lassen. Phase 01C erst nach ausdrücklicher Freigabe beginnen.
Kein Merge, Rebase, Push, produktiver Installationslauf oder Versionswechsel.
