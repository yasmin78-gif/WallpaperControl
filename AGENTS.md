# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-05`.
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

## Aktueller Stand: Phase 05A/B/C zur persönlichen F5-Abnahme

Phase 03 vollständig abgeschlossen (03D 11/11, 03E 12/12, 03F 8/8), Abschluss
23f1ae4. Phase 04 persönlich produktiv abgenommen und als afed9f5 gesichert,
einschließlich Multistarter-Drops aus Explorer/Startmenü und echter Programmstarts.
Phase 05.0 persönlich mit 7/7 Punkten vollständig abgenommen, Commit aab8696.
Regulärer F5-/Strg+F5-/Debug-/Release-Start ohne manuelle Aktivierungsparameter
bleibt verbindlich. Keine separate Kandidatenerstellung mehr für diese Abnahme.
Vorhandene migrierte Profile behalten Herkunft und Format-2-Recovery-Bindung;
native Profile eigene Ursprungs-/Abschlussbelege. Kein Fallback/Reset/Remigration.

Phase 05A/B/C gemeinsam implementiert: atomare Ordner-/Widget-Umwandlungen,
D11-Herkunft, zentrale Writerqueue, Ressourcenhaltung und Dialoghierarchie.
SchemaVersion bleibt 2; optionale Conversion-Metadaten (FormatVersion 1) sichern
auch Widget-/Ordner-Erweiterungen und das Ordnericon beim Wechsel der Hülle.
Aktive Quellwidget-Multistarter sperren Umwandlungen; keine Änderung von D08,
kein Beenden gestarteter Programme. Laufende Zielwidget-Folgen bleiben erhalten.
Nur isolierte Tests. Vor persönlicher F5-Abnahme aktuellen realen Bestand lesend
prüfen und neue vollständige ruhende private Sicherung unabhängig verifizieren.
Kein produktiver Start, keine produktiven CRUD-/Fehlertests durch den Agenten.
Phase-05-Änderungen bleiben uncommittet und unstaged, Index leer; zur persönlichen
Abnahme anhalten. Bericht: docs/QUICKLAUNCHER_20_PHASE_05_REPORT.md.
Checkliste: docs/QUICKLAUNCHER_20_PHASE_05_MANUAL_ACCEPTANCE.md.
Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.

Phase 06 bleibt gesperrt. Verbindlicher Vertrag weiterhin nur dokumentiert:
Drag ohne Modifikator verschiebt, Strg+Drag kopiert, Esc bricht ab; Modifikator
während Drag wechselbar, eindeutiges Feedback; innerhalb eines Widgets, zwischen
Minis und unabhängigen Widgets. Tiefe Ordner-/Multistarterkopien mit neuen IDs;
Ordnerauflösung nur nach tatsächlicher Entfernung. Keine Implementierung vor Freigabe.
Statistikbefund separat offen; R20/R21 weiterhin verpflichtende Phase-07-Release-Gates.
Keine Statistikreparatur, Installation, Versionsanhebung, Autostartänderung,
Ressourcenbereinigung, automatischer Rollback, Merge/Rebase/Push. Alte Kandidaten,
private Freigaben, Backups, Legacy-Original und installierte 2.7.0 erhalten.

## Folgeauftrag Phase 06

Phase 05A/B/C persönlich vollständig abgenommen, 14/14 Punkte erfolgreich. Sämtliche zugehörigen Änderungen sichern; danach Branch feature/quicklauncher-20-phase-06 auf Basis des abgeschlossenen Stands erstellen. Phase 06A/B/C/D (widgetübergreifendes Drag & Drop, Strg-Kopie, Esc-Abbruch, visuelles Feedback und isolierte Tests) ausdrücklich beauftragt. Frühere Phase-06-Sperre damit aufgehoben. Phase 07 bleibt gesperrt. Vor persönlicher F5-Abnahme lesende Kompatibilität und neue ruhende unabhängige Vollsicherung, keine produktive Instanz eigenmächtig starten/beenden. Phase-06-Änderungen uncommittet/unstaged vorlegen. Statistikbefund offen, R20/R21 verpflichtend.
