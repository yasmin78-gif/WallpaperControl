# Schnellstarter 2.0 – Umsetzungsplan

> **Aktueller Stand 07D.3, 08.12.2026:** [WallpaperControl 2.8.0 – Schnellstarter 2.0](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0) stabil auf GitHub veröffentlicht und anonym unabhängig heruntergeladen/verifiziert. Unveränderlicher Release-Commit `30c4f5da73302fef329fdd106aa4310cf72411f0`, annotierter Tag `v2.8.0`; fünf öffentliche Originalassets bytegenau bestätigt. D2-B01/D2-B02 geschlossen. Nachgelagerte Dokumentation darf separat regulär committed/gepusht werden; Tag nicht verschieben. **Website separat beauftragt, keine Website-Dateien oder Deployments.** Produktive Instanz und Benutzerdaten unverändert lassen. Frühere Freigabehalte/NO-GOs unten sind historische Stände.


> Aktueller Auftrag 08.12.2026: 07C.3 akzeptiert; lokale Integration und Release-Vorbereitung **2.8.0** ausdrücklich freigegeben. Vollständiger Featurestand per Fast-forward lokal in `master` integriert (194b9a3), origin/master durch Fetch/Serverabgleich auf 5ffe617 bestätigt. [07D.1](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) · [07D.2](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md). Frühere Halte-/Versions-/Branchangaben unten sind historische Phasenstände. **Keine Veröffentlichungsfreigabe**; nach lokaler Vorbereitung auf 07D.3 warten. Android unverändert 1.1.7, produktive Instanz unverändert weiterlaufen lassen.


> Aktueller Endstand 07C.3 (07.12.2026), Commit `9ec4f4f`: **CONDITIONAL GO** für den später gesondert freizugebenden regulären Release-Abschluss 07D. C-B01 als verursachender Programmfehler und C-H01 im freigegebenen Recovery-/Betriebsumfang geschlossen; kombinierte persönliche Abnahme 5/5. Historische Statistikrettung 07C.1C zurückgestellt und keine Release-Voraussetzung. Keine neue Produkt-/Architekturänderung. Frühere offene Statusangaben unten sind historische Phasenstände. [Endbericht](QUICKLAUNCHER_20_PHASE_07C3_REPORT.md) · [Gitplan](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md) · [persönliche Übersicht](QUICKLAUNCHER_20_PERSONAL_ACCEPTANCE_OVERVIEW.md). 07D noch nicht begonnen; vorgeschlagen 2.8.0, Version unverändert.


> Stand 07.12.2026: **07C.1B produktiv technisch und persönlich 5/5 abgenommen.** Beide normalen Benutzerstarts, reguläres Beenden, zusätzliche ruhende Aufnahme und Neustartvergleich erfolgreich. **C-B01 hinsichtlich des Programmfehlers und C-H01 hinsichtlich der freigegebenen neuen Recovery-Architektur/des regulären Betriebs geschlossen.** Unterbrochene persönliche 07C.2C-Restabnahme abgeschlossen. Keine historische Statistik repariert. OLE-Automationsfehlschlag bleibt akzeptierte Testeinschränkung, VM-Neustart fehlt weiterhin; keine physische Stromausfallsicherheit oder nicht vorhandene Hardware-/DPI-Abnahme behaupten. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_07C1B_PRODUCTION_ACCEPTANCE_REPORT.md). Aktueller Haltepunkt: keine Folgephase oder Git-Integration ohne neuen Auftrag; ältere offene Vorbereitungs-/Unterbrechungsangaben sind historisch.

> Aktueller technischer Stand 07.12.2026: Produktiver Recovery-Metadatenübergang erfolgreich, Launcher-Bestand unverändert; persönliche Kurzabnahme wegen Statistikbefund unterbrochen. C-H01 und C-B01 offen. Ältere Vorbereitungs-/Freigabeaussagen unten sind historische Stände. [Übergangsbericht](QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md).

> Verbindlicher Folgeauftrag 07C.2C, 07.12.2026: 07C.2B persönlich 9/9 einschließlich nativer Drag&Drop-Praxis und vier alter 07C-Punkte abgenommen. Automatisierter OLE-Timeout bleibt fehlgeschlagen, als Testeinschränkung akzeptiert; keine weitere OLE-Suche. Abrupter VM-Neustart bleibt fehlender Nachweis, ist kein verpflichtendes Release-Kriterium mehr. Bestehende Tests/Assertions und Prozessabbruch-/Integritäts-/Persistenz-/Recovery-Nachweise erhalten. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten. Autorisiert sind Sicherung des abgenommenen Stands und Vorbereitung des regulären einmaligen Produktivübergangs, **keine reale Umstellung oder Altbeleglöschung**. C-H01 noch nicht endgültig schließen; C-B01 separat offen; 07C.3/07D gesperrt. Frühere offene persönliche Kriterien unten sind historische Vorabstände.

> 07.12.2026 – Phase 07C.2B: Variante B und R20-N1–N3/R21-N1–N3 sind ausdrücklich zur isolierten Umsetzung freigegeben: begrenztes Journal, zwei selbstständige Checkpoints, profilgebundene Sicherungen und kontrollierte wiederaufnehmbare Belegfreigabe ersetzen die Pflicht zur ewigen Vollhistorie. D01–D12 und Dokument-Schema 2 bleiben unverändert. Historische R20/R21-Abnahme bleibt gültig, neue Architektur technisch/persönlich separat nachweisen. Keine produktive Umstellung; 07C.3/07D gesperrt, C-B01 offen. [Verträge und Vorschlag](QUICKLAUNCHER_20_RECOVERY_SIMPLIFICATION_PROPOSAL.md#6-konkrete-anforderungsänderungen-zur-ausdrücklichen-freigabe).


> Verbindlicher Stand 06.12.2026 – Phase 07C: Phasen 01–06 und 07A/B persönlich abgenommen (A 4/4, B 11/11). R20/R21 mit technischen und persönlichen Nachweisen geschlossen; Abschlusscommit `b2d8343`. Die technische Gesamtabnahme bewertet den Gesamtstand als **NO-GO für 07D**: ungeklärter produktiver Statistikbefund und langfristig überlinearer Archiv-/Validierungsaufwand. Begrenzte Launcher-Korrekturen und Testharness-Absicherung sind uncommittet/unstaged. Keine produktive Instanz durch den Agenten starten/beenden, keine produktive Recovery oder Bereinigung. [07C-Bericht](QUICKLAUNCHER_20_PHASE_07C_REPORT.md), [Nachweismatrix](QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [Release-Entscheidung](QUICKLAUNCHER_20_RELEASE_READINESS.md), [verpflichtender späterer Git-Abschluss](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md). Frühere zeitbezogene Statusangaben unten sind historische Phasenstände; aktuelle Freigaben werden ausschließlich hier und in den verlinkten Berichten geführt.


> Aktuell: Phase 07A/B persönlich vollständig abgenommen: Bereich A 4/4, Bereich B 11/11. R20 und R21 sind mit 4.504 technischen Release-Checks, 305 Debug-Checks und persönlicher Abnahme als Recovery-Release-Gates geschlossen. Dies ist keine öffentliche Release-Freigabe; Phase 07C ist zur kritischen technischen Gesamtabnahme beauftragt, 07D und Veröffentlichung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.
>
> [Phase-04-Bericht](QUICKLAUNCHER_20_PHASE_04_REPORT.md) · [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md) · [Wechselbericht](QUICKLAUNCHER_20_PHASE_04_ACTIVATION_REPORT.md) · [kompakter Abnahmeplan](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md).

## Historische Planungs-/Bestandsbasis aus Phase 00

Die folgenden Ausgangsbefunde beschreiben den damaligen Stand, keine heute offene Phase-02-Abnahme. Maßgeblich für den produktiven Wechsel ist der unmittelbar davor bestätigte Benutzerbestand; ein Widget oder elf Einträge sind kein aktueller Sollbestand.

Stand: 05.12.2026. Jede Teilphase endet mit prüfbarem Bericht und einem Freigabehalt.

## Phase 00 – Bestandsaufnahme und Architekturplanung

- **Ziel:** Quellcodegestützte Entscheidungsbasis ohne Produktänderung (R19).
- **Komponenten:** Launcher, WidgetManager/-Settings/-Editor, Designs, Lokalisierung, Regressionstests und `docs`.
- **Arbeitspakete:** Git-Zustand prüfen/Branch erstellen; Istmodell und Querverbindungen erfassen; Anforderungen, Architektur, Migration, Tests und Phasen planen; acht Dokumente prüfen.
- **Abhängigkeiten:** Zugriff auf lokalen versionierten Quellcode; keine spätere Phase vorausgesetzt.
- **Risiken:** Annahmen mit implementiertem Verhalten verwechseln; Installationsstand kann vom Repository abweichen.
- **Automatisiert:** Bestehenden fokussierten Launcher-Test ausführen; Dokumentpfade/Links und Diff-Grenze prüfen.
- **Manuelle Abnahme:** Dokumente decken vollständigen Auftrag ab, offene D01–D12 sind sichtbar, keine Produktionsdateien geändert.
- **Abschluss:** Dokumente und Bericht vorgelegt, Git-Status gemeldet; ausdrücklicher Halt zur manuellen Freigabe.

## Phase 01 – Datenmodell, Persistenz und Migration

- **Ziel:** Verlustfreier versionierter Datenbestand als sichere Grundlage (R02, R06, R17, R18).
- **Komponenten:** `LauncherSettings`, `WidgetSettings`, neuer Repository-/Operations-/DTO-Code, Shortcut-/Icon-Referenzen, Test-Fixtures; zunächst Adapter zur bestehenden Einzelansicht.
- **Arbeitspakete 01a:** Discriminator-Modell, Container, Ziel-/Auftragswerte, IDs, tiefe Kopien, Validator und Roundtrip; unbekannte Knoten/Versionen erhalten, Budgetfehler melden.
- **Arbeitspakete 01b (freigegeben):** Isolierter zentraler Writer/Revision, Gesamtdokument-Commit, Backup/Restore, Ressourcenhaltung und Fehler-Injektion; bestehende produktive Schreibwege noch nicht anbinden, keine fremden Konfigurationen in Launcher-Commit schreiben.
- **Arbeitspakete 01c:** Drei separat abzunehmende Schritte 01C.1, 01C.2 und 01C.3 gemäß folgender Unterteilung; keine automatische Fortsetzung zwischen den Schritten.
- **Abhängigkeiten:** Manuelle Freigabe Phase 00 sowie D01–D03; technischer Commit-/Backup-Prototyp vor UI-Erweiterung.
- **Risiken:** Stille Parserkürzung, Ressourcenlöschung, unbekannte Daten, Crash-Lücke, doppelte Autorität durch alte Writer.
- **Automatisiert:** MIG, SER, TREE, TX, REC, ICON und bestehende Launcher-Regression; alle Felder/Bytes und ID-Idempotenz vergleichen.
- **Manuelle Abnahme:** Synthetischer Altbestand sieht unverändert aus und funktioniert; Neustart/Restore ohne verlorene Daten; keine echten Benutzerdaten im Test.
- **Abschluss:** Roundtrip/Fehlermatrix grün, keine stillen Verluste, ein Writer, dokumentiertes Schema und Restore-Verfahren; 01A, 01B, 01C.1, 01C.2 und 01C.3 jeweils separat geprüft und abgenommen.


### Phase 01C.1 – Migrationsmechanismus, Rohdatenerhalt und Legacy-Sicherungen

- **Ziel:** Unveränderte Legacy-Quelle verlustfrei analysieren und einen sicheren, deterministischen V2-Kandidaten erzeugen; ausschließlich isolierte Ausführung.
- **Komponenten:** Neuer Raw-Leser, Plan-/Archivformat, read-only Quelladapter, Koordinator und Format-2-Erweiterung des vorhandenen Backup-Systems.
- **Arbeitspakete:** Historie prüfen; bekannte flache Formate samt fehlenden/ungültigen Feldern analysieren; IDs stabil zuordnen/reparieren; jeden Datensatz importieren oder archivieren; unbekannte Eigenschaften, Layout und Ressourcenverweise erhalten; UTF-16-Codeeinheiten exakt sichern; geschützte Quelle/Plan/Asset-Kopien prüfen; Wiederanlauf und Downgrade-Vertrag testen.
- **Abhängigkeiten:** Freigegebene 01A/01B einschließlich Fail-closed- und Retention-Vertrag.
- **Risiken:** Legacy-Parser filtert/kürzt; unklare Eigentumsangaben; beschädigtes UTF-16; Wiederanlauf mit geänderter Quelle; unvollständiges Archiv. Keine realen Konfigurationen lesen/migrieren.
- **Automatisiert:** Neue Migrationssuite mit synthetischen Rohdaten, Test-Registry, temporären Assets und Prozessabbrüchen; vier vorhandene Schnellstarter-Suiten und Release-Build.
- **Manuelle Abnahme:** Bericht, vollständigen Beispielplan, Quarantäne, UTF-16-Archiv, historische Ressourcenregeln und Blocker prüfen. Keine produktive UI-/Writer-Änderung oder Initialisierung.
- **Abschluss:** Plan/Original unabhängig erhalten, Quelle unverändert, deterministische IDs, nachgewiesene sichere Wiederanläufe bzw. nachvollziehbare Sperren; Änderungen uncommittet vorgelegt. Halt vor 01C.2.

### Phase 01C.2 – Integration des V2-Repositorys in den bestehenden Schnellstarter

- **Ziel:** Bestehende Einzelansicht und alle Launcher-Schreibwege an den freigegebenen Repository-Vertrag anbinden, ohne echte Profile ungefragt umzustellen.
- **Komponenten:** WidgetSettings Load/Save/Clone/SaveLauncherEntries, WidgetManager inkl. Preview/CommitPreview/CancelPreview, Editor-/Form-Delegates, Shortcut-/Icon-Import und Ressourcen-Leases.
- **Arbeitspakete:** Integrationsübersicht aus dem 01B-Bericht umsetzen; fachliche ID-/Revisionspatches statt alter Gesamtsnapshots; getrennte Darstellungsvorschau; asynchrone Icon-Ergebnisse zielgebunden committen; Legacy-Writer nach Umschaltung ausschließen; Oberfläche weiterhin ein vorhandenes Widget mit LegacyLayout. Realer Migrator-Aufruf bleibt bis 01C.3 deaktiviert.
- **Abhängigkeiten:** Eigene manuelle Freigabe nach Abnahme 01C.1; verifizierte Quell-/Backup-/Plan-Verträge.
- **Risiken:** Parallelwriter, Discard-Rollback, alte Favicon-Listen, Cleanup ohne globale Referenzen, UI-Blockaden. Andere Widget-Konfigurationen nicht in V2-Transaktionen aufnehmen.
- **Automatisiert:** Isolierte Integrations-/Preview-/Neustarttests, alle Schnellstarter-Suiten und Release-Build; Fehler-/Konfliktergebnisse sichtbar und ohne Datenverlust.
- **Manuelle Abnahme:** Bestehende UI/Design/DPI/Startfunktionen unverändert; Testprofil vollständig nutzbar; kein realer Benutzerbestand automatisch gelesen/umgestellt.
- **Abschluss:** Sämtliche Launcher-Schreibwege erfasst, kein Legacy-/V2-Dual-Write, keine alten Datenstände zurückgeschrieben; Bericht und ausdrücklicher Halt vor 01C.3.

### Phase 01C.3 – Kontrollierte produktive Migration und manuelle Abnahme

- **Ziel:** Nach gesonderter Benutzerfreigabe genau den freigegebenen realen Bestand kontrolliert übernehmen.
- **Komponenten:** Start-/Migrationsfreigabe, Koordinator, geschützte Sicherung, bestehendes Widget und Diagnose-/Fehlerrückmeldung.
- **Arbeitspakete:** Zielprofil und Freigabe konkretisieren; Quellhash/Plan, freien Sicherungsplatz und Blocker prüfen; ursprüngliche Legacy-Sicherung verifizieren; V2 einmalig initialisieren; Neustart/Startziele/Icons/Layout/Position kontrollieren; Wiederherstellungsweg protokollieren. Archivierte/unklare Daten ausdrücklich berichten.
- **Abhängigkeiten:** Eigene manuelle Freigabe nach abgeschlossener 01C.2; keine automatische Fortsetzung aus früheren Aufträgen.
- **Risiken:** Geänderte Quelle, fehlende externe Dateien, Quota, unvollständige Pakete, unbekannte Einstellungen. Bei nicht ausreichend interpretierbarer Quelle keine Initialisierung.
- **Automatisiert:** Freigegebene Migration-/Integrationsregressionen vor dem echten Lauf; nachher nur klar freigegebene Prüfungen ohne unbeabsichtigte Programmstarts.
- **Manuelle Abnahme:** Namen/Ziele/Reihenfolge/Icons/Darstellung/Geometrie vor/nach vergleichen; originaler Legacy-Wert unverändert; geprüfte Sicherung und Downgrade-Dokumentation verfügbar.
- **Abschluss:** Ergebnis manuell bestätigt, keine Duplikate oder stillen Verluste, Wiederanlauf nachvollziehbar; kein Merge/Push/Installationslauf/Versionswechsel ohne weiteren Auftrag.

## Phase 02 – Mehrere Widgets und individuelle Darstellung

- **Ziel:** Unabhängige Instanzen mit stabiler ID, Namen und vollständiger Duplizierung (R10, R11, R15, R16).
- **Komponenten:** `WidgetManager.Launcher` und allgemeine Lifecycle-/Suspension-Stellen, `LauncherWidgetForm`, Launcher-Einstellungsseite, `WidgetEditSession`, MainForm-Navigation, Lokalisierung.
- **Arbeitspakete 02a:** Dictionary nach ID, Create/Delete/Enable/Disable, Verwaltungsauswahl, ID-basierte Callbacks, Desktop-Registrierung/Dispose aller Instanzen.
- **Arbeitspakete 02b:** Instanztitel, ShowTitle, Icon-Größe, eigene logische Geometrie und LegacyLayout; Preferred-Position vs. temporäre Sichtbarkeit; Darstellungs-Overlay pro Instanz und D12-Semantik.
- **Arbeitspakete 02c:** Vollständige tiefe Duplizierung inklusive neuer IDs und sicher geteilter Assets; globale Favicon-Patches statt alter Listen-Snapshots.
- **Abhängigkeiten:** Phase 01, D04/D12; keine künstliche PinnedNote-Kapazitätsgrenze übernehmen.
- **Risiken:** Einzelinstanz-Felder in Theme/Power/Preview übersehen; Discard belebt gelöschte Instanzen; DPI-/Geometry-Regression.
- **Automatisiert:** INST, ID, UI, ICON, DPI, L10N, REG; Strukturänderungen bei offener Vorschau und verspätete Icon-Antworten.
- **Manuelle Abnahme:** Mehrere Widgets mit unterschiedlichen Titeln/Layouts nach Neustart unabhängig; Duplikat separat editierbar; Titel aus, alle Stile und Mixed-DPI; Desktop-/Power-Verhalten aller Instanzen.
- **Abschluss:** Sämtliche Launcher-Lifecycle-Pfade iterieren über IDs, keine Eininstanz-Annahmen, Legacy-Darstellung erhalten, Darstellung/Struktur-Speichervertrag dokumentiert.

## Phase 02D – Zusätzliche Bedienungsverbesserungen

- **Abhängigkeit:** Phase 02a/b/c und abgeschlossene persönliche 14-Punkte-Abnahme.
- **Umfang:** Kontextmenü-Löschen mit namensbezogener Bestätigung über zentrale Operation; Aktivierungscheckbox mit bestätigtem Zustand; kompakte ShowNames-Radiogruppe. D12, Schema und Migration unverändert; DE/EN, hell/dunkel, UI-Thread-Race behoben.
- **Freigabe:** Umsetzung und 2371 Prüfungen akzeptiert. Kontrollierter separater Release-Wechsel mit gültiger Format-2-Freigabe, vollständiger verifizierter ruhender Sicherung und Bestandsvergleich erfolgreich ausgeführt. Keine produktiven Agenten-CRUD-Tests.
- **Abschluss:** Alle vier persönlichen Kurzabnahmepunkte bestätigt; Phase 02 einschließlich 02D abgeschlossen. Phase 03 gemeinsam separat beauftragt.

## Phase 03 – Ordner, Navigation und internes Drag & Drop

**Gemeinsam beauftragt und isoliert umgesetzt:** 03A → 03B → 03C, keine manuellen Zwischenhalte. Vorhandenes Schema 2 unverändert. Gesamte Implementierung zur Abnahmevorbereitung freigegeben und als `d0ad147` auf `feature/quicklauncher-20-phase-03` gesichert; Vorbereitungsprüfungen und gesondert freigegebener Wechsel ausgeführt. Historischer Zwischenstand: acht von elf persönlichen Punkten bestätigt. Die anschließenden Ergänzungen 03D/E/F sind inzwischen vollständig persönlich abgenommen; Phase 03 ist abgeschlossen. Phase 04 ist separat beauftragt.

- **Ziel:** Verschachtelte Container im bestehenden Fenster sicher organisieren (R01, R03–R06).
- **Komponenten:** Container-Operationen, `LauncherWidgetForm`, Kontextmenüs, Header/Hit-Tests, Icon-Vorschau, Verwaltungsliste und Ressourcenindex.
- **Arbeitspakete 03a:** `+ Neu`-Auswahl, Ordnerdialog/Edit/Delete, eigener oder zusammengesetzter Icon, Navigation/Zurück/Ordnerkopf und Scrollzustände.
- **Arbeitspakete 03b:** Klick-vs.-Drag-Schwelle, internes Payload, Reorder, Hinein/Heraus, Zielprüfung und Escape; Modelloperationen unabhängig von UI testen.
- **Arbeitspakete 03c:** Gezielte Single-auf-Single-Ordnererstellung, eindeutige Rand-/Mitte-Vorschau, Auto-Scroll, Navigation nach Move/Delete reparieren.
- **Abhängigkeiten:** Phase 01/02 sowie freigegebene und kurzabgenommene Phase 02D, eigener Phase-03-Auftrag und D05/D06. Multistarter-Typ im Modell vorhanden; dessen Ausführung folgt in 04.
- **Risiken:** MouseDown startet beim Drag; falsche Indexkorrektur; rekursive Vorschau; unklare Geste; ausgeblendeter Titel verhindert Navigation.
- **Automatisiert:** TREE, DND, UI, ICON, DPI, L10N; Invarianten/randomisierte Moves sowie Abbruch ohne Persistenzänderung.
- **Manuelle Abnahme:** Tiefe Ordner, Herausziehen und Sortieren klar verständlich; temporäres Mini bei unverändert sichtbarem Hauptwidget; keinerlei Start während Drag; Dateiordner-Startziel eindeutig von Container unterscheidbar.
- **Abschluss:** Alle Container-Operationen validiert, Kreisstrukturen unmöglich, Ordnererstellung und Umsortieren visuell abgenommen, Kontexte vollständig lokalisiert.

## Phase 04 – Multistarter und Startkonfiguration

- **Ziel:** Eigenständige Aufträge zuverlässig geordnet ausführen (R02, R07–R09).
- **Komponenten:** Startziel-Adapter, neuer ExecutionService/ProcessIdentity-Adapter, Multistarter-Dialog, Einzelstarter-Dialog, Tooltip und Ergebnisanzeige.
- **Arbeitspakete 04a:** Gemeinsamer Ziel-Editor, individuelle Icons aller Typen und optionales WorkingDirectory; `.lnk`-Kompatibilität; Jobliste mit beliebiger Anzahl, Reihenfolge und Delay.
- **Arbeitspakete 04b:** Sequenzieller asynchroner Runner, Cancellation, Guard, Continue/Abort und zusammengefasste verständliche Ergebnisse; bei laufendem Auftrag Änderungen erst für nächsten Start.
- **Arbeitspakete 04c:** Tri-State-Prozessidentifikation mit Pfadvergleich und Unknown-Fallback, Tooltip-Übersicht, DE/EN und vorhandenes Dialogdesign.
- **Abhängigkeiten:** Phase 01–03 und D07–D10; Windows-/COM-Dispatch anhand isolierter Starttests festlegen.
- **Risiken:** Startreihenfolge mit App-Bereitschaft verwechseln; Prozessnamen falsch matchen; UI blockieren; bereits gestartete Prozesse unbeabsichtigt beenden; Assetreferenzen nach Single-Löschung verlieren.
- **Automatisiert:** MULTI, START, ICON, UI, L10N, REG; Fake-Zeit/-Prozesse, kontrollierte Kindprozesse, Guards auch nach Fehler/Cancel frei.
- **Manuelle Abnahme:** Ein Klick mit gemischten Aufträgen, Fehlerfortsetzung/-abbruch, Mehrfachklick, Tooltip, lange Liste und Editor im bisherigen Design; Unknown führt nachvollziehbar zum Start.
- **Abschluss:** Keine UI-Blockierung durch eigene Warte-/Startlogik, unabhängige persistente Jobs, nachvollziehbare Resultate und technische Prozessgrenzen dokumentiert.

## Phase 05 – Ordner und Widgets umwandeln

- **Ziel:** Beidseitige verlustfreie Verschiebung in einem Commit (R12, R13).
- **Komponenten:** Operationsschicht, Kontext-/Widget-Menüs, Zielauswahl, Instanzabgleich und Positionsberechnung.
- **Arbeitspakete 05a:** Auslagern eines Ordners, neue sichtbare Instanz, Name/Kindreihenfolge/IDs/Icons erhalten; Quellordner in demselben Kandidaten entfernen.
- **Arbeitspakete 05b:** Widget in anderes Widget einlagern; Quelltitel als Ordnername, Quellinstanz nach bestätigtem Commit entfernen; Menü deaktivieren ohne Ziel und Selbstziel ausschließen.
- **Arbeitspakete 05c:** Darstellungs-/Herkunftsmetadaten nach D11 und Fehler-/Restart-Abnahme; UI-Neuaufbau bei Fehler nach bereits bestätigtem Commit.
- **Abhängigkeiten:** Phase 01–04 und D11; Backup und globale Ressourcenreferenzen zwingend vorher vorhanden.
- **Risiken:** Quelle zu früh schließen/löschen; Ziel verschwindet zwischen Auswahl und Commit; Backup ohne Assets; inkonsistente UI nach Commit.
- **Automatisiert:** CONVERT, TX, REC, ICON, ID; Fehler vor/jenseits jeder Grenze und Roundtrip Ordner→Widget→Ordner mit erlaubten neuen Hüllen-IDs.
- **Manuelle Abnahme:** Leere/volle/tiefe Inhalte aller Typen und sämtliche Sortierungen nach Neustart erhalten; sichtbare Position; kein Ziel/Fehler lässt Original intakt.
- **Abschluss:** Beide Richtungen atomar auf Dokumentebene, genau eine autoritative Kopie, wiederherstellbarer Zustand und klare Menüs.

## Phase 06 – Widgetübergreifendes Drag & Drop und Feinschliff

- **Status:** Phase 06A/B/C/D persönlich vollständig abgenommen (19/19), Commit 388b997. Phase 05A/B/C ist persönlich mit 14/14 abgeschlossen.
- **Ziel:** Einheitliches Verschieben/Kopieren innerhalb eines Schnellstarters, zwischen seinen Minis und zwischen unabhängigen Schnellstartern (R14–R16).
- **Verbindlicher Bedienvertrag:** Drag & Drop ohne Modifikatortaste verschiebt, Strg + Drag & Drop kopiert, Esc bricht unverändert ab. Die Modifikatortaste darf während des Ziehens geändert werden; eindeutiges visuelles Feedback unterscheidet den jeweils aktuellen Kopier-/Verschiebemodus.
- **Kopier-/Auflösungsvertrag:** Ordner und Multistarter vollständig tief kopieren, mit neuen IDs für alle kopierten Elemente und Startaufträge. Automatische Ordnerauflösung ausschließlich nach tatsächlicher Entfernung von Einträgen; Kopieren allein entfernt nichts und löst den Quellordner nicht auf.
- **Komponenten:** Drag-Controller/Payload, alle Launcher-Fenster, Operationsschicht, gemeinsamer Icon-Cache und Interaktionsfeedback.
- **Arbeitspakete 06a:** Sitzungsgesicherte Cross-Widget-Payload, Quelle/Ziel nach ID, Drop in Unterordner und aus Ordnern; Revisionskonflikte und doppelte Zustellung behandeln.
- **Arbeitspakete 06b:** Zielnavigation/Auto-Scroll, konsistente Preview, Lock/Suspension und Fensterverlust; externe Copy/Link-Imports getrennt erhalten.
- **Arbeitspakete 06c:** Sichtbarkeitsorientiertes Rendering, Cache-Leases/LRU, begrenzte Worker, Ordner-Vorschau-Budget, Lastmessung, Lokalisierungs-/DPI-Feinschliff.
- **Abhängigkeiten:** Phase 03-Move-Controller, 05-Transaktionen und alle Elementtypen aus 04.
- **Risiken:** Interne Moves als externe Datei-Moves behandeln; stale Payload; doppelte Verarbeitung; GDI-/Downloadwachstum; UI wird bei tiefen Bäumen langsam.
- **Automatisiert (erst nach Freigabe):** DND, TX, TREE, ID, ICON, PERF, DPI, L10N, REG; Move/Copy/Modifikatorwechsel/Esc in allen drei Geltungsbereichen, tiefe Kopien mit neuen IDs, keine Quellauflösung beim Kopieren; Lastprofile und randomisierte widgetübergreifende Operationsfolgen.
- **Manuelle Abnahme:** Drag zwischen mehreren Monitoren/Widgets und Unterordnern; Escape/fehlendes Ziel ohne Änderung; visuelles Feedback eindeutig, Explorer-Verhalten erhalten.
- **Abschluss:** Alle Move-Szenarien unter demselben Commit-Vertrag, keine versehentlichen Duplikate, Lastbudgets und Messwerte dokumentiert, kein Ressourcenwachstum im Wiederholungstest.

## Phase 07 – Gesamtabnahme und Release-Vorbereitung

- **Ziel:** Den vollständigen Auftrag einschließlich Bestandskompatibilität nachweisen.
- **Komponenten:** Gesamter Launcher und unmittelbar berührte Widget-Infrastruktur, Regressionstest-Runner, Benutzer-/Release-/Restore-Dokumentation.
- **Arbeitspakete 07a:** Requirement→Test-Nachweis schließen, vollständige Regression und Release-Build, Migration aus allen synthetischen Altvarianten und Crash-/Restore-Matrix wiederholen.
- **Arbeitspakete 07b:** Manuelle Desktop-/Mixed-DPI-/Design-/DE/EN-/Explorer-/Power-Abnahme, Langlauf/GDI/Performance; Downgrade in isoliertem Profil prüfen.
- **Arbeitspakete 07c:** Dokumentation und bekannte technische Grenzen aktualisieren; reproduzierbare Release-Checkliste und offene Befunde bewerten. Veröffentlichung/Installation/Versionsanhebung nur durch separate spätere Freigabe.
- **Arbeitspakete 07d (zusätzlich freigegebener Planungspunkt):** Benutzerfreundliche Backup-Verwaltung bzw. Diagnose planen und dann separat implementieren: belegter/freier Sicherungsplatz, Anzahl/Status/Alter, geschützte Legacy-Sicherung, fehlende/beschädigte/unklare Pakete und konkrete Schreibblocker verständlich in DE/EN darstellen. Keine solche Oberfläche in Phase 01C.1/01C.2. Automatisierte Status-/Quota-/Korruptionsprüfungen und manuelle Abnahme mit für normale Benutzer nachvollziehbaren Handlungsoptionen; keine automatische Löschung geschützter/unklarer Daten.
- **Abhängigkeiten:** Phasen 01–06 abgeschlossen, D01–D12 entschieden, Referenzhardware/Budgets festgelegt.
- **Risiken:** Native Umgebungsunterschiede, nicht getestete Altbestände, unvollständiges Backup oder scheinbar erfolgreiche Shell-Starts.
- **Automatisiert:** Alle Matrixgruppen, bestehender vollständiger Runner und Release-Build; keine entschärften oder still ausgelassenen Bestandsprüfungen.
- **Manuelle Abnahme:** Sämtliche acht Schritte des Testkonzepts mit protokolliertem Ergebnis; keine Datenintegritäts-/Migrationsblocker; Bedienung und Designsprache bestätigt.
- **Arbeitspakete 07e/07f (verpflichtende Release-Gates):** R20 sichere Journal-Fortführung und R21 bedienbarer Wiederherstellungsassistent vor öffentlichem Release implementieren und separat abnehmen; durch den Folgeauftrag als Phase 07A/B isoliert umgesetzt; persönliche Abnahme noch offen.
- **Abschluss:** Alle R01–R21 nachgewiesen oder ausdrücklich freigegebene Einschränkung dokumentiert; Restore praktisch verifiziert; Review und manuelle Release-Freigabe ausstehend bzw. erteilt. Kein automatischer Merge/Push.

## Abhängigkeitskette und Arbeitsreihenfolge

`00-Freigabe → 01A → 01B → 01C.1 → eigene Freigabe → 01C.2 → eigene Freigabe → 01C.3 → 02a/b/c → persönliche Abnahme (14 Punkte, abgeschlossen) → 02D → kontrollierter Wechsel → persönliche Kurzabnahme (4 Punkte, abgeschlossen) → eigener Gesamtauftrag Phase 03 → 03A → 03B → 03C → persönliche Teilabnahme (8/11, Gesamtfreigabe offen) → 03D → persönliche Abnahme (11/11, abgeschlossen) → 03E → persönliche Abnahme (12/12, abgeschlossen) → 03F → persönliche Abnahme (8/8, Phase 03 abgeschlossen) → eigener Gesamtauftrag Phase 04 → 04A/B/C samt Editor-Drops → persönliche produktive Abnahme (abgeschlossen) → 05.0 reguläre Startintegration → persönliche F5-Abnahme → gesonderte Freigabe → 05A/B/C → persönliche Abnahme (14/14, abgeschlossen) → 06A/B/C/D → persönliche F5-Abnahme (19/19, abgeschlossen; 388b997) → gesonderte Freigabe 07A/B → persönliche Recovery-Abnahme (offen) → gesonderte Freigabe 07C/D (ausstehend)`.
Innerhalb jeder Teilphase Datenoperationen vor UI anbinden und Fehlerfälle vor nächster Funktion abschließen. Phase 05 und 06 verwenden die in 01 eingeführte Transaktionslogik; keine jeweils neue Speicher-/Move-Architektur entwickeln. Aufwandszahlen erst nach Phase-01-Prototyp und Produktentscheidungen schätzen; hier wird keine unbelegte Kalenderzusage gemacht.

## Historischer Ausführungsstand und Branch-Konvention (05.12.2026)

Code `63e9319` vollständig freigegeben, Vorbereitung als `6bf6d73` gesichert.
Nach ausdrücklicher Wechsel-Freigabe alte Instanz regulär beendet, ruhenden
Bestand vollständig privat gesichert/verifiziert und ausschließlich den
separaten Phase-02-Kandidaten mit genehmigter Format-2-Datei gestartet.
Technischer Start erfolgreich, ein Widget/elf Einträge, Revision 2 bytegleich.
[Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_02_ACTIVATION_REPORT.md).
Kandidat bleibt laufen. **Persönliche Funktionsabnahme offen, keine Phase 03.**
Kein eigenständiger weiterer produktiver Test/Restart/CRUD, keine Installation,
Version-/Autostartänderung, Remigration, Ressourcenbereinigung oder Merge/Push.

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

Gesonderte Freigabe für Phase 07A/B liegt vor; R20/R21 sind isoliert umgesetzt, persönliche Abnahme und vollständiger Release-Nachweis noch offen. Release-Abnahme benötigt automatisierte Budget-/Crash-/Retention-/
Herkunfts-/Recovery-Nachweise und persönliche Bedienungsprüfung beider Gates.

## Phase 03D - Mini-Schnellstarter und Korrekturen

Historische Ausgangsbasis: 03A/B/C und damalige persönliche Teilrückmeldung (8/11). Temporäres Mini, Root-Mini-Drag, atomare gezielte Ordnerauflösung, Unterbaumkopie und wiederholbare modale Drag-Sitzungen. Unverändertes Schema/D12. Isolierte Regression, fünf Vorschauen und GIF. Implementierung als be3b8a0 gesichert und nach ausdrücklicher Freigabe kontrolliert gestartet; persönliche Funktionsabnahme inzwischen vollständig bestätigt (11/11). Die damalige Sperre für Phase 04 ist durch den neuen Gesamtauftrag aufgehoben.

## Phase 03E – erweiterte Mini-Bedienung

- Voraussetzung: vollständige persönliche Phase-03D-Abnahme (11/11), Dokumentation separat als `433dec5` gesichert.
- Zusammenhängende temporäre Fensterkaskaden, Leerflächenklick mit sicherer Gestenabgrenzung, Drag über alle offenen Ebenen und Mini-Ordnerlöschung mit atomarer Übernahme der Kinder.
- Bestehendes Schema 2, D12, Versionsschutz, Ressourcenschutz und Phase-06-Grenze unverändert.
- Ausschließlich isolierte Implementierung, automatisiert bediente WinForms-Prüfungen, sechs tatsächliche synthetische Renderings und GIF; alte relevante Gruppen und Release-Build.
- 03E als dfc03cd gesichert und nach ausdrücklicher Freigabe kontrolliert gestartet; persönliche Funktionsabnahme inzwischen vollständig bestätigt (12/12). Keine weiteren produktiven Eingriffe oder Phase 04 ohne neuen Auftrag.

## Phase 03F – Dialoghierarchie und einheitliches Löschen

- Voraussetzung: vollständige persönliche 03E-Abnahme (12/12), separat als `0f80e35` dokumentiert.
- Zentraler Dialogscope für Owner, temporäres Familien-TopMost und Fokus, einschließlich nativer geschachtelter Auswahl/Bestätigung und Fehlerhinweisen.
- Ein zentraler Ordnerentfernungsdialog für Mini, Root-/Parent-Ordnersymbole und beide Verwaltungen; bestehender atomarer Writer unverändert.
- Echte isolierte Owner-/Z-Order-/Fokus- und Löschpfadprüfungen, fünf synthetische Screenshots, bestehende Gruppen und Release-Build.
- 03F als fd5d099 gesichert und nach ausdrücklicher Freigabe kontrolliert gestartet; persönliche Abnahme vollständig bestätigt (8/8); Phase 03 abgeschlossen. Phase 04 ist inzwischen separat isoliert beauftragt; keine weiteren produktiven Eingriffe.

## Phase 04 – gemeinsame Umsetzung 04A/B/C

- Startbasis: abgeschlossener Phase-03-Branch mit Abschlusscommit `23f1ae4`; sauberer Status vor Erstellung von `feature/quicklauncher-20-phase-04`. Kein Merge/Rebase/Push.
- 04A: Multi-Typ, Vorschau, Editor/Jobeditor, Strukturaktionen und Dialogservice.
- 04B: asynchroner snapshotbasierter Runner, D07/D08, Ressourcenleases, Fortschritt und Fehlerzusammenfassung.
- 04C: Running/NotRunning/Unknown anhand tatsächlicher EXE-Pfade, kein Name-only-Skip und keine Unterdrückung bei Unknown.
- Gemeinsam umgesetzt und produktiv persönlich abgenommen, einschließlich zusätzlicher Datei-/Startmenü-Drops und tatsächlicher Programmstarts. Phase-04-Abschlusscommit afed9f5, danach sauberer Branch feature/quicklauncher-20-phase-05 für ausschließlich Phase 05.0. Historischer Freigabestand: zunächst nur 05.0; inzwischen 05A/B/C separat beauftragt, Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.


## Abschluss Phase 04 und Auftrag Phase 05.0

Die persönliche produktive Gesamtfreigabe von Phase 04 ist erteilt. Externe Datei- und native Shell-/Startmenü-Drops im Jobeditor, Speichern/Abbrechen und tatsächliche Programmstarts sind durch den Benutzer bestätigt. Ergänzend enthalten: vollständige Sprachressourcen und isoliert geprüfter aktivierter Skip-Standard für neue Aufträge; bestehende Werte bleiben erhalten. Siehe QUICKLAUNCHER_20_PHASE_04_COMPLETION_REPORT.md. Phase 05.0 integriert V2 in den regulären parameterlosen Start einschließlich F5/Strg+F5, ohne private Aktivierungsdateien und unter Erhalt sämtlicher Schutzverträge. Die damalige Sperre der Umwandlungsfunktionen ist durch den anschließenden Auftrag 05A/B/C aufgehoben; Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.


## Phase 05.0 – umgesetzte reguläre Startintegration

Siehe [Phase-05.0-Bericht](QUICKLAUNCHER_20_PHASE_05_0_REPORT.md). Alle normalen Startwege verwenden V2 ohne manuelle Parameter. Vorhandene migrierte Profile: geschützter Originalplan, ursprünglicher Ressourcenpfadkontext und bestehende Format-2-Recovery-Bindung werden validiert; keine private Freigabedatei gelesen. Neuinstallation: native, profilgebundene Ursprungs-/Abschlussbelege ohne künstliche Migration. Echte Legacy-Erstübernahme erst nach genauer Vorschau und Bestätigung in der Anwendung. Fehlende/unklare V2-/Recovery-Belege bleiben gesperrt, kein Fallback/Reset/Remigration. Modell bleibt Schema 2; zentraler Writer, Backup, Ressourcenhaltung und Single-Instance-Gate erhalten. Testprofile und Testdiagnosen strikt isoliert. Phase 05.0 persönlich vollständig abgenommen (7/7), Commit aab8696. Phase 05A/B/C anschließend persönlich vollständig abgenommen (14/14), Commit 39f56e0. Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.

## Phase 05A/B/C – bidirektionale Umwandlungen, persönlich abgenommen

Phase 05.0 ist persönlich mit 7/7 Punkten abgeschlossen und als `aab8696` gesichert.
Beide Umwandlungen sind gemeinsam umgesetzt und persönlich mit 14/14 Punkten abgenommen. Regulärer Entwicklungsstart ohne Aktivierungsparameter, kein separater
Kandidat. Siehe [Bericht](QUICKLAUNCHER_20_PHASE_05_REPORT.md) und
[persönliche Checkliste](QUICKLAUNCHER_20_PHASE_05_MANUAL_ACCEPTANCE.md).

R12/R13 und D11: vollständige Inhalte einschließlich Job-IDs, Reihenfolge, Ziele,
Argumente und Ressourcen werden in genau einer revisionsgebundenen zentralen
Strukturtransaktion verschoben. Neue Hüllen erhalten neue IDs. Folder→Widget
übernimmt bestätigte Herkunftsdarstellung, sonst Quellwidgetdarstellung, aktiviert
das neue Widget und platziert es auf der aktuellen Arbeitsfläche. Widget→Folder
bietet andere geeignete Widgets (auch deaktivierte, gekennzeichnet) und tiefe
Zielordner; Vorschau und editierbarer Name, Abbrechen ohne Änderungen. Die Quelle
wird erst nach bestätigtem Commit entfernt/geschlossen. Gezielte 2→1-Auflösung
betrifft nur tatsächliche Entfernung; neu erzeugte leere/einzelne Ordner bleiben.

D11-Befund: bisherige OriginPresentation/OriginGeometry reichen für Aussehen und
Größe, aber nicht für ursprüngliche Widget-ID, Titel, Aktivierung, Sperre,
Erweiterungseigenschaften und ein beim Hüllenwechsel unsichtbares Ordnericon.
Kompatible optionale `Conversion`-Metadaten mit eigenem `FormatVersion=1` ergänzen
diese Informationen, ohne SchemaVersion 2 anzuheben oder Altbestände zu migrieren.
Fehlende Metadaten bleiben beim Schreiben ausgelassen. Provenienz ist keine aktive
Identität; Wiederherstellung erzeugt eine neue Hülle. Herkunft bleibt begrenzt,
keine rekursiv wachsende Historie. Unbekannte Erweiterungsdaten und Metadatenicons
sind in Ressourcenschutz, Backup und expliziter Ressourcenwiederherstellung enthalten.
Ältere Builds sind nach Nutzung der neuen Metadaten kein freigegebener verlustfreier
Schreib-/Rückkehrweg; keine automatische Rücksicherung.

D08 bleibt unverändert: Umwandlung eines Widgets mit aktiver Snapshot-Folge wird
verständlich gesperrt, auch wenn nur ein Unterordner betroffen ist. Reservierung
und Startschutz verwenden dasselbe Runner-Gate; kein Start während des Commits.
Läufe im unveränderten Zielwidget laufen weiter. Keine Programmbeendigung.
Bestätigte Publikation steuert Fenster-/Mini-Abgleich, unklare Speicherung bleibt
gesperrt nach dem bestehenden Recovery-Vertrag. Beide betroffenen Fensterfamilien
werden über LauncherDialogs behandelt, DE/EN/FR/ES/JA sowie Hell/Dunkel unterstützt.

Phase-05-Implementierung, Dokumentation und synthetische Vorschauen sind als 39f56e0 gesichert. Vor persönlicher F5-Prüfung lesende Bestandskompatibilität
und unabhängig verifizierte ruhende Vollsicherung. Zum damaligen Übergabestand war Phase 06 noch nicht implementiert; inzwischen separater Auftrag und isolierte Umsetzung.
Statistikbefund offen, R20/R21 unverändert verpflichtend für Phase 07.

## Persönlicher Abschluss Phase 05 und Auftrag Phase 06

Phase 05A/B/C persönlich vollständig abgenommen (14/14). Die bisherigen Abnahmehalte und Phase-06-Sperren dokumentieren den vorherigen Stand und sind durch diesen Auftrag überholt. Phase 06A/B/C/D gemeinsam beauftragt, regulärer F5-Betrieb bleibt verbindlich. Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt; Statistikbefund und R20/R21 unverändert.

## Phase 06A/B/C/D – einheitliches Drag & Drop

R14 ist gemeinsam isoliert umgesetzt. Normales Drag verschiebt, Strg kopiert;
Modifikatoren werden während des Ziehens und erneut beim tatsächlichen Drop
berücksichtigt. Esc bricht die gesamte Sitzung ab. Hauptwidgets und eigene/fremde
Minis sind gleichberechtigte Quellen/Ziele im selben Kontext. Nativer Windows-OLE-
Pfad mit pro Geste zufälligem Sitzungsnachweis; fremde/abgelaufene interne Formate
werden verworfen und nicht in externe Importe umgedeutet. Explorer-/Startmenü-
Importe behalten ihren bestehenden getrennten Pfad. Der Klick-/Drag-Schwellwert
bleibt erhalten, kein Drag führt einen Starter aus.

Ein zentraler aggregatweiter Commit umfasst Quelle, Ziel, Ordnerbildung und
gezielte Quellordnerauflösung. Aktuelle Revision, unveränderter Quellfingerprint,
stabile Container-/Anker-IDs und gültige Zielposition werden im Writer erneut
geprüft. Keine getrennten Writes und kein Rebase alter Listenindizes. Unverwandte
Revisionen sind nur nach erneuter Identitätsprüfung zulässig. Keine No-op-Writes.
Doppelte Drop-Ereignisse werden anhand der einmal verbrauchten Sitzung gesperrt.

Move erhält Eintrags-/Job-IDs; Copy erzeugt unabhängige tiefe Inhalte mit global
neuen aktiven IDs. D11-Herkunft bleibt unverändert, sichere unveränderliche Dateien
werden weiter gemeinsam referenziert. Keine automatische Quellauflösung bei Copy.
Selbst-/Nachfahrenziele sind für Ordner bei Move und Copy verboten. Bestehende
JSON-/Objekt-/Tiefenbudgets werden vollständig validiert, niemals abgeschnitten.
Fingerprints verwenden dieselben JSON-Tiefenlimits wie das Dokument.

Die sichere Phase-05-Entscheidung wird fortgeführt: widgetübergreifendes Move ist
während einer aktiven Folge des Quellwidgets gesperrt, mit verständlicher Meldung.
Besitzerprüfung und Reservierung verwenden dasselbe Runner-Gate. Innerhalb eines
Widgets ändert sich der Besitzer nicht. Copy ist auch während eines Laufs erlaubt,
erhält neue IDs und keinerlei Fortschritts-/Resultatstatus. Kein Prozessabbruch,
D08 unverändert. Laufende Zielfolgen bleiben erhalten.

Native Move-/Copy-/Forbidden-Cursor, Plus-/Modusvorschau mit Eintragsnamen,
Einfügelinie, Ordnerziel und Ordnerbildungsrahmen geben Feedback. Relevante Mini-
Familien bleiben während des Drags erreichbar; Hover öffnet geschlossene Ordner,
ohne einen bestehenden benötigten Zweig zu ersetzen. Rand und Zentrum behalten
ihre unterschiedlichen Funktionen. Neue Ordner verwenden den bestehenden
Namensdialog und LauncherDialogs für beide betroffenen Familien; gewöhnliche
Move-/Copy-Operationen benötigen keinen Dialog. Nach Bestätigung erfolgt der
bestehende Fensterabgleich; bei Abbruch werden Capture, Cursor und Markierungen
entfernt. DE/EN/FR/ES/JA, Hell/Dunkel und vorhandene DPI-Mechanismen erhalten.

Siehe [Phase-06-Bericht](QUICKLAUNCHER_20_PHASE_06_REPORT.md) und
[persönliche Checkliste](QUICKLAUNCHER_20_PHASE_06_MANUAL_ACCEPTANCE.md).
Vor F5 aktuelle lesende Kompatibilität und unabhängig verifizierte ruhende
Vollsicherung war Voraussetzung der damaligen Übergabe. Inzwischen Phase 06 persönlich 19/19 abgenommen und als 388b997 gesichert.
Historischer Phase-06-Übergabestand: Phase 07 war noch nicht begonnen; Statistikbefund offen, R20/R21 verpflichtend.

## Folgeauftrag Phase 07A/B

Phase 06 persönlich vollständig abgenommen: 19/19 Punkte erfolgreich. Phasen 01–06 funktional persönlich abgeschlossen. Anschließend R20 (einschließlich ursprünglicher Journal-Budget-Fortführung) und R21 gemeinsam beauftragt; früherer Phase-07-Halt insoweit aufgehoben. Vollständige Gesamtabnahme und Release-Vorbereitung erst nach persönlicher Abnahme von 07A/B. Phase 07C/D bleiben gesperrt, Statistikbefund offen. Regulärer F5-Betrieb verbindlich.

## Phase 07A/B – Implementierungsstand zur persönlichen Abnahme

R20 archiviert vollständig abgeschlossene Journalsegmente vor Erschöpfung des aktiven 4096-Budgets. Geschützte Rücklesesicherung, versiegelte Dateiliste, Vorgängerhash, Profilbindung und terminaler Hash/Revision bleiben erhalten; keine Historienlöschung oder permanente Gesamtgrenze. Originaldateien bleiben unverändert. Unterbrechungen der Versiegelung/Veröffentlichung sind nur bei vollständig nachgewiesenen Zuständen fortsetzbar.

R21 diagnostiziert ohne normalen schreibenden Aggregatkontext. Die fünf Schritte Diagnose, Möglichkeiten, Sicherung, Vorschau und Ergebnis bieten ausschließlich belegte Optionen. Exakte alte/neue Transaktionen werden ausdrücklich abgeschlossen, ohne die Mutation zu wiederholen. Expliziter vollständiger Backup-Restore erzeugt einen neuen überprüften Recovery-Checkpoint mit monotoner Revision. Vor jedem Write werden Rohbestand/Belege geschützt gesichert; Wiederaufnahme verwendet denselben eingefrorenen Zielzustand. Unklare, fremde oder widersprüchliche Zustände bleiben gesperrt. Ursprüngliche native beziehungsweise migrierte Herkunft bleibt verbindlich.

Schema 2 und V2-Datenmodell unverändert; zusätzliche append-only Recovery-Metadaten. Nach einem neuen Recovery-Checkpoint ist ein alter Programmstand ohne diese Prüfung kein allgemein sicherer Rückkehrweg. Kein automatischer Restore, Reset, Legacy-Fallback oder Remigration. Gesunder Start bleibt ohne Assistent/Neuspeicherung; Zugriff über Tray oder bei belegter Startsperre unter primärem Instanzbesitz. Kein öffentlicher Testprofil-Override.

Nachweise und Grenzen: [Bericht](QUICKLAUNCHER_20_PHASE_07AB_REPORT.md), [Entscheidungsmatrix](QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md), [persönliche Prüfung A/B](QUICKLAUNCHER_20_PHASE_07AB_MANUAL_ACCEPTANCE.md). R20/R21 sind technisch umgesetzt und isoliert geprüft, jedoch noch nicht persönlich vollständig abgenommen oder öffentlich freigegeben. Keine nachträgliche Statistikreparatur. 07C/D nicht begonnen.

## Persönlicher Abschluss Phase 07A/B und Auftrag 07C

Phase 07A/B persönlich vollständig abgenommen: Bereich A 4/4, Bereich B 11/11. R20 und R21 sind mit 4.504 technischen Release-Checks, 305 Debug-Checks und persönlicher Abnahme als Recovery-Release-Gates geschlossen. Dies ist keine öffentliche Release-Freigabe; Phase 07C ist zur kritischen technischen Gesamtabnahme beauftragt, 07D und Veröffentlichung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.

## Phase 07C.2B – isolierte Implementierung nach Architekturfreigabe

Abhängigkeit: 07A/B historisch abgenommen → 07C NO-GO → 07C.2A Vorschlag → 07C.2B isolierte Umsetzung und Nachweise → gezielte persönliche Prüfung/gesonderte produktive Übergangsentscheidung. 07C.3 und 07D bleiben gesperrt. C-B01 separat offen; C-H01 erst nach finalem technischen Nachweis bewerten.

I1 Codec/Bindung, I2 Checkpoint/Writer, I3 Katalog/Retention, I4 Altübergang, I5 Freigabe, I6 Start/Assistent und I7 Gesamtabnahme anhand [Bericht](QUICKLAUNCHER_20_PHASE_07C2B_REPORT.md) und [Matrix](QUICKLAUNCHER_20_RECOVERY_CHECKPOINT_STATE_MATRIX.md) prüfen. Neue Änderungen uncommittet/unstaged; alte 52 Dateien durch 44be920/b687486 gesichert. Vier persönliche 07C-Punkte bleiben im neuen Kurzplan offen integriert. Keine produktive Umstellung, Beleg-/Ressourcenfreigabe, Statistikreparatur oder Aktivierung. Späterer vollständiger Git-Abschluss einschließlich master/Remote-Prüfung, Marketing-Abstammung, Integration, Releasevorbereitung und ausdrücklich freigegebenem Push/Tag bleibt verpflichtend.

## Phase 07C.2C – vorbereiteter, nicht aktivierter Produktivübergang

07C.2B persönlich 9/9 abgenommen und mit allen 45 Dateien als **a940e5b** gesichert. Vier frühere persönliche 07C-Punkte abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung; VM-Neustart bleibt fehlender, nicht mehr verpflichtender Nachweis. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten.

Der vorbereitete reguläre F5-/Ctrl+F5-/Debug-/Release-Pfad bietet den einmaligen Übergang ausschließlich bei separater profil-, bestands-, sicherungs- und buildgebundener Einmalfreigabe sowie ausdrücklicher Dialogzustimmung an. Private Entwürfe unaktiviert/offline, **keine Datei im aktiven Startpfad**. Keine reale Umstellung oder Altbelegfreigabe durch Vorbereitung oder nächsten normalen F5-Start. Zustimmung wird im eingefrorenen Publishintent und anschließend dauerhaft mit Hash in beiden Heads gebunden; Routinebetrieb danach ohne Zusatzargumente oder separate Kandidaten. Aktuelle Lockerung betrifft ausschließlich autorisierte technische Vorbereitung, kein Start/Stop produktiver Instanzen durch Agenten.

Neue 07C.2C-Implementierungs-/Test-/Dokumentationsänderungen separat uncommittet/unstaged zur Review. Konkrete Bestands-, Backup-, Ablauf-, Unterbrechungs-, Downgrade- und Performancebewertung: [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_07C2C_PREPARATION_REPORT.md), [spätere persönliche Kurzabnahme](QUICKLAUNCHER_20_PHASE_07C2C_MANUAL_ACCEPTANCE.md). C-H01 nicht endgültig geschlossen, C-B01 separat offen; 07C.3/07D gesperrt. Auf ausdrückliche produktive Übergangsfreigabe warten. Keine Installation/Versions-/Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push. Späterer vollständiger freigegebener Git-Abschluss bleibt verpflichtend.
