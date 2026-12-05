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

Phase 00, 01A, 01B, 01C.1 und 01C.2 sind vollständig freigegeben, einschließlich
D01–D12, Schutzbudgets und dokumentierter Einschränkungen. 01C.1: `9b83519`;
01C.2: `bba9246` (39 Dateien). Aktuell nur Vorbereitung von 01C.3 beauftragt:
produktive Fabrik/Host-Anbindung implementieren und isoliert prüfen, tatsächliches
Zielprofil anhand Prozess/SID/Profil/Autostart identifizieren und ausschließlich
lesende konkrete Migrationsvorschau erstellen. Private Rohdaten/Pläne/Audits nur
außerhalb des Repositorys. Normaler Start bleibt Legacy; keine aktive produktive
Freigabedatei erzeugen. Produktive Migration/Initialisierung/Sicherung/Aktivierung,
Prozessende, Autostartänderung, Installation, Austausch, Restore, Bereinigung,
Versionserhöhung und Phase 02 sind bis zur gesonderten Freigabe der konkreten
Vorschau untersagt. Neue Änderungen uncommittet/unstaged vorlegen.
Bericht: docs/QUICKLAUNCHER_20_PHASE_01C3_PREPARATION_REPORT.md.
Backup-Diagnose bleibt Phase 07. Kein Merge, Rebase oder Push.
