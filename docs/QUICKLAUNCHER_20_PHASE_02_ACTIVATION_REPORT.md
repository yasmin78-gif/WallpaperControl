# Schnellstarter 2.0 – kontrollierter produktiver Phase-02-Wechsel

> Historischer Bericht des ursprünglichen Phase-02-Wechsels. Phase 02 ist seit 06.12.2026 mit allen 14 persönlichen Punkten abgenommen. Der damalige offene Abnahmehalt im folgenden Ablauftext ist abgeschlossen. Phase 02D ist inzwischen kontrolliert gestartet: [aktueller Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_02D_ACTIVATION_REPORT.md). Phase 03 bleibt gesperrt.

Stand: 05.12.2026. **Technischer Wechsel erfolgreich; persönliche Funktionsabnahme offen.**
Der freigegebene Kandidat läuft weiter. Keine Phase 03, Installation oder
Versionsanhebung. Private Einzelbelege, Sicherungen und Startargumente außerhalb Git.

## Freigabe und Git-Vorbereitung

Der Benutzer hat den kontrollierten Wechsel ausdrücklich genehmigt: normaler
separater Kandidat aus `63e93192dfd8b4e9b06106b77200bb1f6aa3607d` und genau die
vorgelegte `activation-format2.prepared.json`. Vorbereitungsbericht, Runbook und
persönliche Checkliste sind bestätigt. Damit ist der zuvor dokumentierte
Vorbereitungs-Haltepunkt ausdrücklich aufgehoben; die persönliche Abnahme bleibt offen.

Tatsächlichen Git-Status geprüft und ausschließlich die elf eindeutig zur
Abnahmevorbereitung gehörenden Dokumentationsdateien gesichert:
`6bf6d7359b052692d39d2077b33372d3b12f855f`
(`docs: record approved phase 02 activation preparation`). Branch bleibt
`feature/quicklauncher-20-phase-02`. Keine privaten Daten/Freigaben committet,
kein Merge, Rebase oder Push. Der produktive Kandidat bleibt exakt der
freigegebene Codecommit `63e9319`, kein Neubuild oder Anwendungscodewechsel.

## Erneute Prüfung vor dem Wechsel

Alle relevanten Werte entsprachen den privaten vorbereiteten Belegen:
Legacy-/V2-Rohwerte und NativeKind, bisheriger Release mit 475 Dateien,
44 Ressourcen-/Backupdateien, ursprüngliche Format-1-Datei, installierte EXE,
Kandidatenmanifest sowie SHA-256 der konkret freigegebenen Format-2-Datei.
Laufender Prozess, vollständiger Startbefehl und SID passten zum bestätigten Profil.
Autostart unverändert. Keine neuen Bestands-/Format-2-Blocker festgestellt.

## Reguläres Beenden und ruhende Sicherung

Die Windows-Automation bot das Tray-Menü nicht als bedienbare Oberfläche an.
Deshalb beendete der Benutzer die alte Instanz über Tray → Beenden und bestätigte
„beendet“. Anschließend vollständiges Prozessende technisch festgestellt:
kein WallpaperControl-Prozess und keine zugehörigen WebView-Prozesse mehr.
Kein Kill, keine erzwungene Beendigung und kein Verwerfen persönlicher Einträge.

Danach neue vollständige private Sicherung des ruhenden Bestands:

- Vollständiger HKCU-Anwendungszweig als REG-Export und zusätzlich typgetreues
  strukturiertes Abbild: **133 native Werte**, mit UTF-16-Codeeinheiten, Binärdaten,
  Listen und numerischen Typen; Rückvergleich aller Werte/Typen erfolgreich.
- Beide Launcher-Rohwerte separat bytegenau erhalten.
- Vollständige lokale und roaming Anwendungsdatenbereiche einschließlich
  Launcher-Ressourcen, Backups, Migrationsbelegen, sonstigen Anwendungszuständen
  und Logs: **15.311 Dateien**, **2.160.262.698 Bytes** einschließlich Registry-/
  Freigabekopien, vollständiger Quell-/Kopien-Hashvergleich und Inventar.
- Bisherige Format-1-Datei und konkret genehmigte Format-2-Datei separat
  hashgleich gesichert. Originaldateien unverändert.

Ein erster Kopierversuch scheiterte an Windows-Ziellängen in historischen
Deployment-/WebView-Pfaden. Er bleibt privat als **unvollständig/nicht verwendbar**
markiert und wurde nicht als Freigabebeleg genutzt. Mit Langpfadunterstützung
wurde eine neue vollständige Sicherung erstellt und erfolgreich verifiziert.
Keine Bereinigung oder Löschung produktiver Ressourcen zur Umgehung des Fehlers.

Die drei Launcher-Pakete erneut auf Manifest-/Dokument-/Asset-/Planhashes geprüft.
Geschütztes Legacy-Original bytegleich zum Rohwert, Migrations-ID/ContextHash
passend, alle 44 Launcher-Dateien identisch zur zuvor mit dem Kandidaten
validierten privaten Kopie. Wiederholt bestätigt: während der Sicherung keine
laufende Anwendungsinstanz, keine Änderung der Registry-Werte. Die vollständige
Sicherung und Einzelprotokolle verbleiben privat außerhalb Git.

## Start des ausschließlich freigegebenen Kandidaten

Unmittelbar vor Start erneut Prozessfreiheit, Kandidatenhash und freigegebenen
Dateihash geprüft. Dann genau die vorbereitete separate EXE mit dem einzigen
expliziten `--launcher-v2-approval=...`-Argument für die genehmigte Datei gestartet.
Kein Legacy-Fallback und kein anderer Release gestartet.

Technisch bestätigt: genau eine laufende WallpaperControl-Instanz, tatsächlicher
EXE-Pfad der freigegebene Phase-02-Kandidat und tatsächlicher Startbefehl mit
unveränderter genehmigter Format-2-Datei. Produktive Kontextfabrik benötigt den
primären Instanzbesitz; vollständige Hauptoberfläche und editierbare neue
Mehrinstanzverwaltung sind erfolgreich geladen. Keine Aktivierungssperre oder
Recovery-Fehlermeldung. Kandidat selbst weiterhin Version **2.7.0.0**, normaler
Produktbuild; installierte Version nicht ersetzt.

## Technische Startprüfung

| Prüfung | Ergebnis |
| --- | --- |
| Primäre Instanz | Genau eine, freigegebener Kandidatenpfad/Prozess/Startargumente |
| Format 2 | Erfolgreich verwendet; neue Mehrinstanzverwaltung sichtbar und bedienbar |
| Bestand | Ein ursprünglicher Schnellstarter, alle elf Einträge in ursprünglicher Reihenfolge |
| Launcher-Dokument | Bytegenau unverändert einschließlich NativeKind, weiterhin Schema 2 / Revision 2 |
| IDs und Darstellung | Alle Widget-/Element-IDs, Reihenfolge, Ziele, Ressourcenreferenzen und Darstellungs-/Positionsfelder unverändert |
| UI-Darstellung | Bisherige drei Spalten, 32px, automatisches Layout und maximale Höhe 500 sichtbar; bestehende Geometrie 341 × 391 in der Projektion |
| Migrationsherkunft | Unverändert, keine erneute Migration |
| Ressourcen/Backups | Alle 44 Dateien unverändert, geschütztes Legacy-Original erhalten |
| Recovery | Keine Startsperre; kein neues produktives Recovery-Verzeichnis entstanden, da kein Launcher-Commit ausgeführt |
| Anwendungslog | Neuer Abschnitt gegenüber ruhender Sicherung ausgewertet: keine WARN-/ERROR-Zeilen und keine Aktivierungsverweigerung |
| Installation | Installierte 2.7.0.0-EXE hashgleich; kein Installer ausgeführt |
| Autostart | Geprüfte Einträge unverändert; kein neuer Autostart, Legacy-Autostart weiterhin aus |
| Alter Release/Freigaben | Alle 475 alten Release-Dateien und beide Freigabedateien unverändert |

Die UI wurde ausschließlich lesend auf Widgets → Schnellstarter geöffnet. Kein
Erstellen, Duplizieren, Bearbeiten, Entfernen, Umordnen, Positionieren oder
Darstellungs-Commit durchgeführt. Keine produktive Crash-/Fehlerinjektion und
kein Ressourcen-Cleanup. Die technische Prüfung ersetzt keine persönliche
Bedienungs-/DPI-/Explorer-/Power-Abnahme.

## Startbefehl und persönliche Abnahme

Der exakte PowerShell-Startbefehl ist privat als `start-command.txt` erhalten und
wird im Chat vollständig angegeben. Zum erneuten Start vorher regulär über
Tray → Beenden schließen; das Fenster-X kann weiterhin nur in den Tray ausblenden.
Dieselbe genehmigte Format-2-Datei gilt für reguläre bestätigte Mehrinstanzänderungen.
Eine etwaige Startsperre niemals durch Legacy-Fallback, Remigration, automatische
Rücksetzung oder Manipulation von Belegen umgehen.

[Persönliche Checkliste](QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md) und
[Runbook](QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md) verwenden. Alle 14
persönlichen Funktionsprüfungen bleiben offen; keine Ergebnisse für den Benutzer
vorweggenommen. Nicht vorhandene Monitor-/DPI-Konfigurationen nicht als geprüft
bewerten. Der erfolgreich gestartete Kandidat bleibt für diese Abnahme laufen.

## Abweichungen und Git-Status

Zwei operative Besonderheiten transparent behandelt: manuelles reguläres Tray-
Beenden wegen nicht erreichbarer Tray-Automation sowie erneute vollständige
Sicherung mit Langpfadunterstützung. Beide vor Start erfolgreich abgeschlossen;
keine inhaltlichen Bestands-/Hashabweichungen, kein Datenverlust oder Schutzbypass.

HEAD `6bf6d73`, Branch `feature/quicklauncher-20-phase-02`. Der genehmigte
Vorbereitungsstand ist committet. Dieser Aktivierungsbericht und aktualisierte
aktive Dokumentationsreferenzen bleiben uncommittet/unstaged, Index leer.
Keine Anwendungscodeänderung, kein Merge/Rebase/Push, keine Installation,
Versions- oder Autostartänderung. R20/R21 für Phase 07 weiterhin nur geplant.

**Halt: Kandidat läuft; persönliche Funktionsabnahme ausstehend. Phase 03 nicht begonnen.**

### Offene Dokumentationsdateien

- `AGENTS.md`
- `docs/QUICKLAUNCHER_20_ARCHITECTURE.md`
- `docs/QUICKLAUNCHER_20_CURRENT_STATE.md`
- `docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md`
- `docs/QUICKLAUNCHER_20_MIGRATION_CONCEPT.md`
- `docs/QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_RUNBOOK.md`
- `docs/QUICKLAUNCHER_20_PHASE_02_ACTIVATION_REPORT.md`
- `docs/QUICKLAUNCHER_20_PROJECT_OVERVIEW.md`
- `docs/QUICKLAUNCHER_20_REQUIREMENTS.md`
- `docs/QUICKLAUNCHER_20_TEST_CONCEPT.md`

## Persönliche Abnahme – 06.12.2026

Der Benutzer hat alle 14 Prüfpunkte der persönlichen Checkliste erfolgreich bestätigt. Die Funktionen arbeiten laut Benutzer im realen Desktopbetrieb einwandfrei. Die Abnahme gilt für die tatsächlich vorhandene Konfiguration; keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen, keine konkret bestätigten Skalierungswerte. Die obigen offenen Zustände beschreiben den ursprünglichen Aktivierungszeitpunkt.

Die Aktivierungsunterlagen einschließlich dieser Abnahme werden auf dem bestehenden Branch separat gesichert. Phase 02D bleibt anschließend uncommittet/unstaged und wird nicht produktiv aktiviert. Phase 03 bleibt gesperrt. Private Einzelbelege bleiben außerhalb Git.
