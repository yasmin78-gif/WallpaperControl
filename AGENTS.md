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

Phase 00, 01A, 01B und 01C.1 sind vollständig freigegeben, einschließlich
D01–D12, Modellbudgets, Backup-/Retention-Parametern und der beiden
16-MiB-Migrationsbudgets. 01C.1 wurde auf ausdrücklichen Auftrag als `9b83519`
gesichert. Aktuell ist ausschließlich 01C.2 beauftragt: vollständige technische
Repository-/UI-Integration im isolierten synthetischen V2-Betrieb. Der normale
Programmstart bleibt Legacy; ProductionV2 ist gesperrt. Keine realen
Benutzerkonfigurationen lesen/migrieren, keine produktive Installation oder
Ressourcenlöschung. Alle 01C.2-Änderungen uncommittet und unstaged zur manuellen
Abnahme lassen. Bericht: docs/QUICKLAUNCHER_20_PHASE_01C2_REPORT.md.
01C.3 erst nach gesonderter ausdrücklicher Freigabe; vorbereiteter Ablauf:
docs/QUICKLAUNCHER_20_PHASE_01C3_RUNBOOK.md. Backup-Diagnose für Phase 07 planen,
noch keine Oberfläche implementieren. Kein Merge, Rebase, Push oder Versionswechsel.
