# Projektanweisungen

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-03`.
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
produktive Aktivierung von Phase 03. Alte separate Stände und installierte 2.7.0 erhalten.
R20 Journal-Fortführung und R21 Wiederherstellungsassistent bleiben verbindliche
Phase-07-Release-Gates, bis gesonderter Freigabe nur geplant.
Private Belege/Sicherungen/Freigaben/Startpfade außerhalb Git.

Phase 03A/B/C gemeinsam zur isolierten vollständigen Umsetzung freigegeben. Keine
manuellen Zwischenhalte zwischen den Teilphasen. Vorhandenes V2-Schema und alle
Sicherheitsverträge erhalten; bei notwendiger Schema-/Sicherheitsarchitekturänderung
vor Umsetzung anhalten. Nur synthetische isolierte Prüfungen. Isolierte Umsetzung am 06.12.2026 zur Sicherung und Abnahmevorbereitung freigegeben;
separaten normalen Kandidaten erstellen und reales Profil nur lesend prüfen.
Keine produktive Aktivierung; gesonderter Wechsel-Haltepunkt bleibt verbindlich.
Produktiven Phase-02D-Stand unverändert lassen. Keine Phase 04.

Phase 03A/B/C gemeinsam isoliert umgesetzt. Bericht:
docs/QUICKLAUNCHER_20_PHASE_03_REPORT.md; gemeinsamer Abnahmeplan:
docs/QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md.
Laufzeit-Containeridentität: Widget-ID für Wurzel, Ordner-ID für dessen Inhalt;
Navigation/Scroll/Drag unpersistiert. D12 und Schema 2 unverändert. Neue Baum-
Operationen verwenden denselben zentralen Writer strikt revisionsgebunden.
Manuelle Gesamtfreigabe offen; kein produktiver Phase-03-Start und keine Phase 04.

Abschließende lesende Phase-03-Prüfung: keine produktive Instanz aktiv; EXE/DLL
des separaten Phase-02D-Stands unverändert. Kein eigenständiger Start.

Phase-03-Vorbereitungsauftrag: freigegebene Implementierung/Medien committen,
keinen produktiven Prozess starten, unveränderte Format-2-/Recovery-Verträge prüfen
und private Sicherungen/Wechselbelege vorbereiten. Pfeilgröße, Parent-Drop-Ziel und
helle Scrollbar im dunklen Widget erst persönlich beurteilen, noch nicht ändern.

Phase-03-Vorbereitung vollständig: Code/Medien d0ad147 gesichert, separater normaler
Kandidat gebaut, aktueller bestätigter Bestand ausschließlich lesend kompatibel
geprüft, bestehende konkrete Format-2-/Recovery-Verträge gültig, private vollständige
Vorbereitungssicherung verifiziert. Bericht:
docs/QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_PREPARATION_REPORT.md.
Kompakte Checkliste: docs/QUICKLAUNCHER_20_PHASE_03_MANUAL_ACCEPTANCE.md.
Keine produktive Instanz gestartet, keine produktive Aktivierung/Funktionsabnahme.
Halt zur gesonderten Wechsel-Freigabe; vor Wechsel erneut prüfen und frisch ruhend
vollständig sichern. Nach neuen Ordnern kein allgemein verlustfreier alter flacher
Rückkehrweg. Pfeil/Drop-Ziel/Scrollbar unverändert, nur spätere Beurteilung.

Aktuell maßgeblich: Produktiver Phase-03-Wechsel ausdrücklich genehmigt und mit
vorbereitetem Kandidaten d0ad147 nach neu verifizierter vollständiger ruhender
Sicherung ausgeführt. Genau eine korrekte primäre Instanz (zuletzt PID 26540),
Launcher-Dokument/270 Dateien, 133 native Werte und Herkunft unverändert.
Technische Gesamtabnahme angehalten: nicht sicher erklärte Diskontinuität der
persistenten Wallpaper-Statistik. Bericht:
docs/QUICKLAUNCHER_20_PHASE_03_ACTIVATION_REPORT.md.
Keine weiteren produktiven Funktionsprüfungen, keine automatische Beendigung,
Rücksetzung, Remigration, Legacy-Rückkehr oder Codeänderung aus diesem Befund
ableiten. Private Ursprungs-/Nachherbelege vollständig erhalten. Persönliche
Abnahme und Neustarttest bis Klärung offen; keine Phase 04. Die historische
Nichtstart-/Prozess-null-Aussage der Vorbereitung beschreibt nicht mehr den
aktuellen Zustand. Vier regulär nach unveränderter Ein-Stunden-Einstellung
abgelaufene Clipboard-Screenshots sind vollständig in der frischen Sicherung.
