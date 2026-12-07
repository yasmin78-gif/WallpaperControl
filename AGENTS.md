# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-07`.
Abgeschlossene Schnellstarter-Branches: `feature/quicklauncher-20-phase-00` und
`feature/quicklauncher-20-phase-01`. Der geerbte Ausgangsbranch heißt
`feature/marketing-widget-export`. Der Marketing-Export wurde geprüft und als benötigtes internes Werkzeug akzeptiert;
Produkt- und Marketing-Builds strikt trennen. Keine Historienbereinigung ohne Auftrag.
Historische Abschlussberichte behalten ihre damaligen Branch-Bezeichnungen.

## Schnellstarter 2.0 – aktueller verbindlicher Stand

Phasen 01–06 funktional persönlich vollständig abgenommen. Phase 06: 19/19,
Abschlusscommit 388b997; aktuelle Entwicklung feature/quicklauncher-20-phase-07.
Frühere Abnahmehalte und Sperren dokumentieren historische Stände; der explizite
Folgeauftrag autorisiert 07A R20 und 07B R21. Beide persönlich vollständig abgenommen: A 4/4, B 11/11. R20/R21 mit technischen
und persönlichen Nachweisen geschlossen. Phase 07A/B mit b2d8343 gesichert.
07C zur kritischen technischen Gesamtabnahme beauftragt; 07D und Veröffentlichung gesperrt. Kein Merge/Rebase/Push.

R20: 4096 ist das aktive Segmentbudget, keine permanente Gesamtsperre. Vollständige
append-only Archivkette mit Vorgängerhash, Herkunft, Revision, Rücklesesicherung.
R21: Diagnose ohne normalen Writer; nur belegte explizite Recovery-Aktionen nach
Vorschau/Bestätigung. Rohwerte und Belege vor Writes geschützt sichern; nur exakt
alte/neue Transaktionen abschließen, niemals Patch wiederholen. Backup-Restore als
neuer überprüfter Checkpoint; Wiederaufnahme mit demselben eingefrorenen Ziel.
Unklare/fremde/widersprüchliche Zustände bleiben gesperrt. Schema 2 unverändert.
Gesunder F5/Strg+F5/Debug/Release-Start ohne Aktivierungsdatei oder Zusatzdialog.
Kein produktiver Testmodus/Profil-Override; synthetischer Harness nur im Testprojekt.

Agent startet/beendet keine produktive Instanz. Nur isolierte CRUD-/Recovery-/
Crash-Tests. Vor persönlicher F5-Abnahme realen aktuellen Bestand lesend prüfen,
neue ruhende Vollsicherung unabhängig verifizieren. Private Daten, Einzelbelege,
Aktivierungen und Sicherungen bleiben außerhalb Git. Keine produktive Recovery,
Remigration, Rücksetzung, Ressourcenbereinigung, Installation, Versionsanhebung
oder Autostartänderung. Alte separate Stände und installierte 2.7.0 erhalten.
Statistikbefund separat offen. R20/R21 sind nach vollständigem technischen und persönlichem Nachweis geschlossen;
die technische Gesamtbewertung und öffentliche Freigabe bleiben davon getrennt.
Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.

Bericht: docs/QUICKLAUNCHER_20_PHASE_07AB_REPORT.md.
Persönliche Prüfung: docs/QUICKLAUNCHER_20_PHASE_07AB_MANUAL_ACCEPTANCE.md.
Entscheidungen: docs/QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md.

## Phase 07C – Grenzen

Gesamten Stand seit Phase 00 kritisch prüfen, Anforderungen D01–D12/R01–R21
mit technischen/persönlichen Nachweisen verknüpfen. Migration/Recovery nur isoliert.
Native UI/Fokus/OLE-Prüfungen sequenziell. Keine externen API-/Preis-/Nachrichten-/
Geräteaktionen. Performance und Langlauf reproduzierbar messen. Eng begrenzte
Launcher-Fehler dürfen mit Regressionstest behoben werden; keine pauschalen Umbauten.
Grundlegende Architektur-/Produktänderungen oder Fehler außerhalb des freigegebenen
Umfangs erfordern gesonderte Freigabe. Statistikbefund offen und auf Release-Relevanz
bewerten; keine realen Daten reparieren. Git-Abstammung und 07D-Merge-/Push-Plan
dokumentieren, keine tatsächliche Integration. 07C uncommittet/unstaged lassen.
Vor Übergabe aktueller Bestand nur lesend, frische ruhende Vollsicherung unabhängig
verifizieren. Keine produktiven Starts/Stops, Installation, Versionsänderung oder
Autostartänderung. 07D-Git-Abschluss einschließlich master/Remote-Prüfung, relevanter
Marketing-Abstammung, späterem Merge, Release-Commit und ausdrücklich freigegebenem
Push/Tag/Remote-Verifikation ist verpflichtend; Veröffentlichung/Website separat.

## Phase 07C – Ergebnis und Haltepunkt

Technische Gesamtabnahme: NO-GO für 07D. Statistikursache weiterhin ungeklärt;
Archiv-/Checkpoint-Skalierung benötigt gesonderte Architekturentscheidung.
R20/R21 bleiben persönlich und technisch abgenommen; Gesamtfreigabe getrennt.
07C-Korrekturen und Nachweise uncommittet/unstaged lassen. Bericht und Befunde:
docs/QUICKLAUNCHER_20_PHASE_07C_REPORT.md und
docs/QUICKLAUNCHER_20_RELEASE_READINESS.md.
Alle Testharness-Ausgaben/Logs in eigene isolierte Verzeichnisse; native HKCU-
Settings-Tests nur mit prozesslokaler Registry-Isolation. Kein echtes Clipboard
oder produktive Medien-/Geräteszenarien als vermeintlich isolierten Test verwenden.
Frische ruhende Vollsicherung unabhängig verifiziert; keine produktive Instanz
gestartet/beendet. Keine eigenständige Fortsetzung zu 07D.
