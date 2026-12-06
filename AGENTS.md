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

## Aktueller Auftrag: Abschluss Phase 04 und Phase 05.0

Phase 03 vollständig abgeschlossen (03D 11/11, 03E 12/12, 03F 8/8), Abschluss
23f1ae4. Phase 04 durch ausdrückliche persönliche produktive Gesamtfreigabe
abgenommen, einschließlich Multistarter-Drops aus Explorer/Startmenü und echter
Programmstarts. Abschluss: docs/QUICKLAUNCHER_20_PHASE_04_COMPLETION_REPORT.md.
Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.
Der neue Skip-Standard wurde isoliert geprüft; sein persönlicher produktiver
Einzeltest wird durch die Gesamtfreigabe nicht rückwirkend behauptet.

Phase 04 als afed9f5 auf feature/quicklauncher-20-phase-04 abgeschlossen;
sauberer Status vor Erstellung von feature/quicklauncher-20-phase-05 bestätigt.
Ausschließlich Phase 05.0:
V2 dauerhaft in regulären Start integrieren, F5/Strg+F5/Debug-/Release-EXE ohne
private Freigabedateien oder Kandidatenverzeichnisse. Bestand, Herkunft,
Backups/Recovery und alleinigen Writer erhalten; beschädigten/unklaren V2-Stand
sperren, kein Legacy-Fallback, keine automatische Rücksetzung oder Remigration.
Neuinstallation und Legacy-Erstübernahme sicher berücksichtigen. Tests isoliert.
Vor erstem realen Start neue vollständige ruhende Sicherung unabhängig prüfen.
Laufende Instanz nicht eigenmächtig oder erzwungen beenden. Danach zur persönlichen
F5-Abnahme halten. Bericht: docs/QUICKLAUNCHER_20_PHASE_05_0_REPORT.md.

Eigentliche Phase 05 mit Umwandlungen und Phase 06 bleiben gesperrt.
Phase-06-Vertrag weiterhin nur dokumentiert: Drag ohne Modifikator verschiebt,
Strg+Drag kopiert, Esc bricht ab; Modifikator während Drag wechselbar, eindeutiges
Feedback; innerhalb eines Widgets, zwischen Minis und unabhängigen Widgets.
Tiefe Ordner-/Multistarterkopien mit neuen IDs; Ordnerauflösung nur nach tatsächlicher
Entfernung. Keine Implementierung dieses Vertrags vor ausdrücklicher Freigabe.
Statistikbefund separat offen; R20/R21 weiterhin Phase-07-Release-Gates.
Keine Statistikreparatur, Installation, Versionsanhebung, Autostartänderung,
Ressourcenbereinigung, automatischer Rollback, Merge/Rebase/Push. Alte Kandidaten,
private Freigaben, Backups, Legacy-Original und installierte 2.7.0 erhalten.

## Phase 05.0 – regulärer Entwicklungsstart

Implementiert: Program.Main wählt ohne Kompatibilitätsparameter immer den
regulären V2-Start, auch bei F5/Strg+F5/Debug/Release/--tray. Migrierte Profile
werden aus geschütztem Originalplan und bestehenden Recovery-Belegen validiert,
mit unveränderter Format-2-Recovery-Bindung; keine privaten Freigabedateien nötig.
Neue Profile verwenden eigene native V2-Ursprungs-/Abschlussbelege. Legacy wird
nur nach exakter Vorschau und Bestätigung in der Anwendung einmalig übernommen.
Unbekannte/beschädigte Bestände und unklare Bootstrap-/Recovery-Ausgänge sperren,
kein Reset/Remigration/Fallback. Tests inklusive Diagnoselog vollständig isoliert.
Persönlicher erster realer F5-Start durch den Benutzer; Agent startet oder beendet
keine produktive Instanz für eigene Funktionsprüfungen. Vorher neue ruhende
vollständige private Sicherung unabhängig verifizieren und Belege erhalten.
Phase-05.0-Code/Dokumentation uncommittet/unstaged zur Abnahme vorlegen.
Eigentliche Phase 05 und Phase 06 bleiben gesperrt, R20/R21 verpflichtend.

## Aktueller Auftrag Phase 05A/B/C

Phase 05.0 persönlich vollständig abgenommen: alle sieben Punkte erfolgreich,
regulärer F5-Start funktioniert. Phase-05.0-Änderungen jetzt vollständig sichern.
Anschließend auf feature/quicklauncher-20-phase-05 weiterarbeiten; beide
Ordner-/Widget-Umwandlungen gemeinsam implementieren, D11 und zentrale atomare
Strukturtransaktion, Ressourcenschutz, IDs, Snapshot-Runner und Dialoghierarchie
erhalten. Nur isolierte Tests. Vor persönlicher F5-Abnahme realen aktuellen
Bestand lesend prüfen und neue vollständige ruhende Sicherung unabhängig prüfen.
Keine Kandidaten oder manuellen Aktivierungsparameter; keine produktiven CRUD-
Tests. Phase-05-Änderungen uncommittet/unstaged vorlegen und anhalten.
Phase 06 gesperrt; Statistikbefund offen, R20/R21 unverändert verpflichtend.
