# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-06`.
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

## Aktueller Stand: Phase 06A/B/C/D zur persönlichen F5-Abnahme

Phase 03 abgeschlossen (03D 11/11, 03E 12/12, 03F 8/8), Abschluss 23f1ae4.
Phase 04 persönlich produktiv abgenommen und als afed9f5 gesichert. Phase 05.0
persönlich 7/7, Commit aab8696; Phase 05A/B/C persönlich 14/14, Commit 39f56e0.
Phase 06A/B/C/D gemeinsam beauftragt und isoliert umgesetzt. Regulärer Start über
F5/Strg+F5/Debug/Release ohne manuelle Aktivierung bleibt verbindlich. Keine
separaten Kandidaten. Bestehende Herkunft und Format-2-Recovery-Bindung erhalten.

Einheitliches internes Drag & Drop über Hauptwidgets und sämtliche Minis:
normal verschieben, Strg kopieren, Zustand beim Ablegen maßgeblich; Esc bricht ab.
Eindeutige Sitzung pro Kontext, externe Datei-/Startmenü-Drops getrennt erhalten.
Zentrale aggregatweite Transaktion, stabile Quell-/Ziel-/Anker-IDs, Fingerprint-
Prüfung und aktuelle bestätigte Revision; kein veralteter nackter Listenindex.
Verschieben erhält IDs, tiefe Kopie erneuert sämtliche aktiven Eintrags-/Job-IDs,
behält D11-Provenienz und sichere gemeinsame Ressourcen. Gezielte Ordnerauflösung
nur nach tatsächlicher Entnahme; No-op erzeugt keine Speichertransaktion.
Aktive Quellwidget-Folgen sperren widgetübergreifendes Verschieben; Kopieren ist
möglich ohne Laufzustandsübernahme. Innerhalb derselben Besitzerinstanz bleiben
aktive Folgen erhalten. D08 unverändert, gestartete Programme niemals beenden.
Schema 2 und bestehende Schutzmechanismen bleiben erhalten. Unklarer Ausgang
bleibt gesperrt; keine automatische Rücksicherung, Remigration oder Legacy-Rückkehr.

Nur isolierte Tests. Vor persönlicher F5-Abnahme aktuellen realen Bestand lesend
prüfen und neue ruhende Vollsicherung unabhängig verifizieren. Agent startet und
beendet keine produktive Instanz. Keine produktiven CRUD-/Fehlertests. Phase-06-
Änderungen bleiben uncommittet und unstaged; Index leer. Bericht und Checkliste:
docs/QUICKLAUNCHER_20_PHASE_06_REPORT.md,
docs/QUICKLAUNCHER_20_PHASE_06_MANUAL_ACCEPTANCE.md.
Zur persönlichen Abnahme halten, keine Prüfung nicht vorhandener Monitor-/DPI-
Konfigurationen behaupten. Phase 07 bleibt gesperrt. Statistikbefund separat offen;
R20 Journal-Fortführung und R21 Wiederherstellungsassistent verpflichtende Gates.
Keine Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung,
Statistikreparatur, Merge/Rebase/Push. Alte Stände und private Belege erhalten.

## Folgeauftrag Phase 07A/B

Phase 06 persönlich vollständig abgenommen (19/19), sämtliche Änderungen jetzt sichern. Danach Branch feature/quicklauncher-20-phase-07 auf abgeschlossenem Stand erstellen. R20 sichere Journal-Fortführung (ursprünglich Budget/Archiv/Checkpoint) und R21 Recovery-Assistent gemeinsam beauftragt. Vor Implementierung vollständige Bestandsaufnahme und Entscheidungsmatrix, bei grundlegenden unauflösbaren Widersprüchen betreffenden Teil anhalten. Nur isolierte Recovery-/Crash-Prüfungen; kein produktiver Start/Stop/Restore. Vor F5 lesende Bestandskompatibilität und neue ruhende unabhängige Vollsicherung. Isolierten synthetischen Assistentenharness bereitstellen. 07A/B uncommittet/unstaged zur persönlichen Abnahme, Phase 07C/D und Veröffentlichung gesperrt. Statistikbefund offen.
