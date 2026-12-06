# Schnellstarter 2.0 – Projektübersicht

> Aktuell, 06.12.2026: Phase-03-Implementierung und synthetische Medien zur Abnahmevorbereitung freigegeben und als `d0ad147` gesichert. Separater normaler Kandidat gebaut; tatsächlicher Benutzerbestand, bestehende Format-2-/Recovery-Belege und vollständige private Sicherung erfolgreich ausschließlich lesend verifiziert. Keine produktive Aktivierung oder persönliche Phase-03-Funktionsabnahme; gesonderte Wechsel-Freigabe ausstehend. Phase 04 gesperrt, R20/R21 verpflichtende Phase-07-Gates.
>
> [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_PREPARATION_REPORT.md) · [Kompakte Checkliste](QUICKLAUNCHER_20_PHASE_03_MANUAL_ACCEPTANCE.md) · [Vollständiger Abnahmeplan](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md).

## Historische Planungs-/Bestandsbasis aus Phase 00

Die folgenden Ausgangsbefunde beschreiben den damaligen Stand, keine heute offene Phase-02-Abnahme. Maßgeblich für den produktiven Wechsel ist der unmittelbar davor bestätigte Benutzerbestand; ein Widget oder elf Einträge sind kein aktueller Sollbestand.

Stand: 05.12.2026. Phase 00, Planungsstand zur manuellen Freigabe.
Untersuchte Basis: `a68f7ac72ab006b095b6d84aaaf4c82e092b519a`.

## Ziel und Grenzen

Der bestehende Schnellstarter wird zu einem modularen Desktop-Launcher mit Einzelstartern, hierarchischen Ordnern, Multistartern und beliebig vielen unabhängigen Widgets weiterentwickelt. Name, Designsprache, Bedienbarkeit, deutsche und englische Lokalisierung, DPI-Verhalten und vorhandene Verknüpfungen bleiben erhalten. Dateien und Shell-Verknüpfungen bleiben zusätzlich zu Programmen, Dateisystemordnern und HTTP/HTTPS-Adressen unterstützt.

Phase 00 untersucht ausschließlich den vorhandenen Quellcode und erstellt Architektur-, Migrations-, Test- und Umsetzungsplanung. Sie implementiert keine Funktionen, migriert keine echten Daten und verändert weder Anwendungscode noch Benutzerkonfiguration, Installation oder Version. Kein Merge oder Push. Phase 01 benötigt eine ausdrückliche manuelle Freigabe.

## Dokumentationskarte

| Dokument | Inhalt |
|---|---|
| [Bestandsaufnahme](QUICKLAUNCHER_20_CURRENT_STATE.md) | Dateien, Symbole, Verhalten, Wiederverwendung und Lücken |
| [Anforderungen](QUICKLAUNCHER_20_REQUIREMENTS.md) | Nachverfolgbare Anforderungen und offene Entscheidungen |
| [Architektur](QUICKLAUNCHER_20_ARCHITECTURE.md) | Datenmodell, Zuständigkeiten, Persistenz, Operationen und Laufzeit |
| [Migration](QUICKLAUNCHER_20_MIGRATION_CONCEPT.md) | Verlustfreie Übernahme, Sicherung, Wiederanlauf und Downgrade |
| [Testkonzept](QUICKLAUNCHER_20_TEST_CONCEPT.md) | Prüffälle, Fehlerpunkte, Regression und manuelle Abnahme |
| [Umsetzungsplan](QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md) | Phasen, Arbeitspakete, Risiken und Abschlussbedingungen |
| [01C.3-Migration](QUICKLAUNCHER_20_PHASE_01C3_MIGRATION_REPORT.md) | Historischer Bericht: Migration, produktiver Start, Korrekturen; Phase 01 vollständig abgenommen |
| [01C.3-Abnahme](QUICKLAUNCHER_20_PHASE_01C3_MANUAL_ACCEPTANCE.md) | Kompakte persönliche Prüfliste |
| [01C.3-Vorbereitung](QUICKLAUNCHER_20_PHASE_01C3_PREPARATION_REPORT.md) | Historischer Vorbereitungsstand und damalige Migrationsvorschau |
| [01C.2-Integration](QUICKLAUNCHER_20_PHASE_01C2_REPORT.md) | Historischer Implementierungs-/Prüfstand im isolierten Betrieb |
| [01C.3-Ablauf](QUICKLAUNCHER_20_PHASE_01C3_RUNBOOK.md) | Vorbereiteter produktiver Ablauf mit Abbruch und Rückkehr |
| [Phase-02-Abnahme](QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md) | Alle 14 persönlichen Prüfpunkte abgeschlossen |
| [Phase-02D](QUICKLAUNCHER_20_PHASE_02D_REPORT.md) | Drei freigegebene Bedienungsverbesserungen, 2371 Prüfungen |
| [Phase-03-Bericht](QUICKLAUNCHER_20_PHASE_03_REPORT.md) | Gemeinsame isolierte Umsetzung 03A/B/C und Prüfungen |
| [Phase-03-Abnahme](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md) | Gemeinsamer persönlicher Abnahmeplan, keine produktive Startfreigabe |
| [Phase-02D-Aktivierung](QUICKLAUNCHER_20_PHASE_02D_ACTIVATION_REPORT.md) | Kontrollierter Wechsel und alle vier persönlichen Kurzabnahmepunkte abgeschlossen |
| [Phase-00-Bericht](QUICKLAUNCHER_20_PHASE_00_REPORT.md) | Befund, Prüfstatus und Freigabegrenze |

## Architekturentscheidung als Empfehlung

Ein versioniertes Gesamtdokument enthält alle Schnellstarter-Instanzen. Widget-Wurzeln und Ordner verwenden denselben geordneten Container. Einzelstarter besitzen Startziele; Multistarter speichern eigene Startaufträge als Werte. Eine zentrale, ausschließlich für den Schnellstarter zuständige Operationsschicht validiert und speichert Änderungen am gesamten Dokument. Erst ein erfolgreicher Commit verändert den sichtbaren Zustand. Bestehende WinForms-Widgets, Desktop-Anbindung, Designs und Ressourcenhelfer werden weiterverwendet.

## Besonders relevante Risiken

1. Ressourcenbereinigung kennt heute nur eine flache Liste; eine unveränderte Übernahme könnte noch benötigte Icons oder `.lnk`-Kopien löschen.
2. Der aktuelle Parser verwirft ungültige Einträge, doppelte IDs und Einträge ab Nummer 101; eine Migration darf ihn nicht als Rohdatenquelle benutzen.
3. Sofort gespeicherte Inhalte und verwerfbare Darstellungs-Vorschauen sind heute bewusst getrennt. Mehrere Widgets und asynchrone Icon-Ergebnisse dürfen keine älteren Stände zurückschreiben.
4. Rückwärtskompatibilität bedeutet zunächst verlustfreie Übernahme alter Daten und Funktionen. Alte Programmversionen können neue Ordner und Multistarter nicht darstellen. Ein Downgrade benötigt eine ausdrücklich beschriebene Wiederherstellung.
5. Prozessidentifikation ist für Shell-Verknüpfungen, Browser, App-Aktivierungen und nicht zugängliche Prozesse nicht zuverlässig. Unklarheit darf kein stilles Überspringen bewirken.

## Freigabepunkte

Vor Phase 01 sind insbesondere Persistenz- und Downgrade-Vertrag, Umgang mit beschädigten Altbeständen und die in der Anforderungsliste aufgeführten Produktentscheidungen zu bestätigen. Alle im Architekturpapier genannten neuen Typen und Dienste sind Vorschläge, keine bereits implementierten Komponenten.

## Verbindliche Release-Gates für Phase 07 (Freigabe 02C)

- **R20 – Sichere Journal-Fortführung:** Vor öffentlichem Release eine sichere
  Kompaktierungs-, Archivierungs- oder Checkpoint-Fortführung implementieren und
  prüfen. Die Grenze von 4096 Transaktionen darf im regulären Betrieb keine
  dauerhaft unauflösbare Schreibsperre verursachen. Sicherheits-, Backup-,
  Revisions- und Herkunftsverträge bleiben vollständig erhalten.
- **R21 – Benutzerfreundliche Wiederherstellung:** Vor öffentlichem Release ein
  verständlicher Diagnose-/Wiederherstellungsassistent für unaufgelöste
  Transaktionen und vergleichbare Startsperren. Gewöhnliche Fälle müssen ohne
  Codex, manuelle Registry-Bearbeitung oder Manipulation von Journaldateien
  behandelbar sein; Fail-closed und kein stiller Datenverlust bleiben verbindlich.

Jetzt ausschließlich geplant. Implementierung erst nach gesonderter Freigabe
in Phase 07. Release-Abnahme benötigt automatisierte Budget-/Crash-/Retention-/
Herkunfts-/Recovery-Nachweise und persönliche Bedienungsprüfung beider Gates.
