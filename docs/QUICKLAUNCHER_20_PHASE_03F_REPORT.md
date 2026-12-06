# Schnellstarter 2.0 – Phase 03F

Stand: 06.12.2026. **Isoliert umgesetzt und geprüft; Halt zur manuellen Freigabe.** Keine produktive Aktivierung, Schemaänderung oder Phase 04.

## Abnahmebasis und Git

Die erfolgreiche persönliche produktive Phase-03E-Abnahme ist durch den Benutzer vollständig bestätigt: **zwölf von zwölf Prüfpunkten**. Diese Bestätigung und die aktiven Statusverweise wurden vor der Implementierung separat als **`0f80e35`** (`docs: record successful personal phase 03E acceptance`) gesichert. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_03E_ACCEPTANCE_REPORT.md). Keine zusätzliche Agentenprüfung oder nicht vorhandene Monitor-/DPI-Konfiguration als persönlich geprüft behauptet. Der frühere Statistikbefund bleibt separat offen.

Tatsächlicher Ausgangsstatus sauber. Branch durchgehend **`feature/quicklauncher-20-phase-03`**, HEAD `0f80e35`. Alle Phase-03F-Änderungen an Implementierung, Tests, aktiven Dokumenten und Vorschauen sind **uncommittet und unstaged**, Index leer. Keine privaten Daten oder Aktivierungsdateien aufgenommen. Historische Berichte und Vorschauen unverändert; durch Regressionen neu erzeugte frühere Vorschauartefakte auf den gespeicherten Stand zurückgesetzt. Kein Merge, Rebase oder Push.

## Tatsächliche Fehlerursache

`LauncherWidgetForm.OpenMini` erzeugt unabhängige Mini-Fenster mit **`TopMost=true`**. Normale WinForms-Dialoge sind nicht topmost. Selbst ein korrekter Owner zu einem einzelnen Mini garantiert daher nicht, dass der Dialog vor allen unabhängigen TopMost-Geschwistern der Kaskade liegt. `DesktopWidgetNative` hält das Hauptwidget ausdrücklich als unabhängiges Top-Level-Toolfenster im Desktopband; Progman ist weder Parent noch Owner. Eine vermeintliche allgemeine Parent-Hierarchie schützt die Kaskade deshalb nicht.

Zusätzlich fehlte bei mehreren Pfaden ein expliziter Owner: Einzelstarterdialoge, eigenständige Einträgeverwaltung und einige Hinweise. Andere Pfade besaßen einen Owner, behandelten aber nur das einzelne aufrufende Fenster. Der Fokus-/Außenklickwächter berücksichtigte modale Zustände bisher über verteilte Pending-Flags, ohne allgemeine geschachtelte Dialoghierarchie.

Die Löschoberflächen waren ebenfalls getrennt: Mini-Hintergrund verwendete den dreifachen `LauncherFolderRemovalForm`, Ordnersymbole und Eintragslisten dagegen `LauncherFolderUi.RemoveAsync` mit einer einfachen Ja/Nein-Abfrage und ausschließlichem Löschen des Unterbaums. Der Writer konnte die sichere Übernahme bereits; die Entscheidung wurde nicht überall angeboten.

## Zentrale technische Lösung

**`LauncherDialogs`** ist der gemeinsame UI-Service für Form-, CommonDialog- und MessageBox-Aufrufe. Er löst die aufrufende Widget-Familie anhand des Callers beziehungsweise Bindings auf. Geschachtelte Editoren erben diese flüchtige Zuordnung. Allgemeine Rückmeldungen berücksichtigen eine schwache Referenz und das Binding des zuletzt bedienten Launcher-Hosts, statt pauschal die unabhängig davon ausgewählte Instanz zu verwenden. Keine persistierten neuen IDs oder Datenfelder.

Ein verschachtelbarer Modal-Scope:

1. sichert die TopMost-Werte sämtlicher Fenster der betreffenden Familie;
2. nimmt ausschließlich deren topmost Minis vorübergehend aus dem TopMost-Band;
3. öffnet den Dialog mit explizitem Owner und normaler Aktivierung;
4. hält die Familie während modaler Fokuswechsel offen;
5. stellt im `finally` die ursprünglichen Werte und Familienreihenfolge wieder her, auch bei Abbruch oder fehlgeschlagenem Anzeigen.

Dialoge werden **nicht pauschal auf TopMost gesetzt**. Andere Widget-Familien und Anwendungen werden nicht demotiert. Geschachtelte Scopes stellen den Zustand nicht zu früh wieder her. Datei-/Ordner-/Symbolauswahl und native Hinweise gehören dem aufrufenden Editor. Fokus wird nur zurückgegeben, solange die eigene Hierarchie ihn noch besitzt; ein bewusster Wechsel zu einer fremden Anwendung wird nicht rückgängig gemacht. Nach dem äußeren Dialog werden Vordergrund- und Tastenzustand des Mini-Wächters aktualisiert, damit die legitime Fokuswiederherstellung kein Schließen auslöst.

Angebunden sind Einzelstarter Add/Edit, Ordner Create/Edit, Combine-/Ordnererstellungsdialog, alle Lösch-/Auflösungsdialoge, Symbol-/Datei-/Ordnerauswahl, beide Eintragsverwaltungswege, Widget-Löschbestätigungen sowie Launcher-Fehler/Hinweise. Direkte `ShowDialog`-/`MessageBox.Show`-Aufrufe der Launcher-Oberflächen sind im Service zusammengeführt. Der Service kann später auch vom Multistarter-Editor verwendet werden; Phase 04 wurde nicht begonnen.

## Einheitliche Ordnerentfernung

**`LauncherFolderUi.RemoveAsync`** ist jetzt die einzige Entscheidungsoberfläche. Folgende Wege verwenden denselben Dialog und denselben bestehenden Writer:

- Kontextmenü des geöffneten Minis für seinen Ankerordner;
- Ordnersymbol im Hauptwidget;
- Ordnersymbol im übergeordneten Mini;
- eigenständige Einträgeverwaltung;
- Eintragsverwaltung der Launcher-Seite in den Haupteinstellungen.

Leer: bestehende einfache namensbezogene Bestätigung mit Abbruch als Standard. Gefüllt: Ordnername und **direkte** Anzahl; **Einträge verschieben**, **Ordner samt Inhalt löschen**, **Abbrechen**. Übernahme bleibt die sichere Enter-Aktion, Escape/Fenster-X verwirft. Vorhandene Texte, Lokalisierung, helles/dunkles Design und Layout unverändert weiterverwendet; keine weitere Designänderung.

Beide bestätigten Varianten rufen dieselbe bereits vorhandene `LauncherAggregateContext.RemoveFolderAsync`-Operation auf. Übernahme ersetzt die Hülle am alten Parent-Slot durch ihre direkten Kinder, in exakter Reihenfolge mit unveränderten IDs, Zielen, Icons, Eigenschaften und vollständigen Unterbäumen. Eine atomare Gesamtdokument-Transaktion, eine bestätigte Revision und ein Backup. Löschen entfernt ausschließlich Launcher-Knoten, niemals tatsächliche Programme, Dateien oder Dateisystemordner. Keine Ressourcenbereinigung. Abbruch/Persistenzfehler veröffentlichen nichts; geöffnete Zweige werden erst aufgrund bestätigter Strukturänderungen aktualisiert beziehungsweise geschlossen. Die Mini-spezifische doppelte Dialogentscheidung wurde entfernt; keine parallele Writer-Implementierung eingeführt.

Schema 2, D12, strikte Versionsprüfung, Migrations-/Recovery-Verträge und Ressourcenschutz bleiben unverändert.

## Prüfungen und Build

**3.189 Prüfungen bestanden:** **275 neue Phase-03F-Prüfungen** plus sämtliche **2.914 bisherigen relevanten Prüfungen**. Keine bestehenden Tests entfernt oder abgeschwächt. Die 03E-Fixture stellt drei Helfer intern für die zusätzlichen isolierten Tests bereit; ihre bestehenden Prüfungen bleiben erhalten.

| Prüfgruppe | Bestanden |
|---|---:|
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Launcher-Widget / Website-Icons / Integration | 135 / 114 / 92 |
| Produktiver Host (isoliert) / Mehrinstanz | 46 / 69 |
| Darstellung / Completion / Bedienung 02D | 820 / 99 / 112 |
| Phase 03A / 03B / 03C / 03D / 03E | 146 / 24 / 20 / 93 / 260 |
| Shared UI / Widget-Navigation | 30 / 572 |
| Phase 03F | 275 |

Neue Gruppe **`--launcher-03f-checks`** auf eigenem STA mit echten WinForms-Modalfenstern und Nachrichtenschleife, temporärer Registry/Ressourcen und isoliertem Startadapter:

- Dialoge aus Root, erstem und tiefstem Mini bei drei gleichzeitig offenen Ordnerebenen, hell/dunkel, Speichern/Abbrechen.
- Tatsächliche native Owner über `GetWindow(GW_OWNER)` und tatsächliche Z-Order über die Windows-Fensterliste; nicht nur DTO-/Property-Prüfungen. Vergleich der relativen Familien-Z-Order vor/nach Dialogen.
- Geschachtelte Modalfenster mit Editorfokus nach Rückkehr; keine vorzeitige TopMost-Wiederherstellung oder Mini-Schließung. Unabhängiges topmost Fenster bleibt unverändert. Fehler beim Anzeigen eines bereits sichtbaren modalen Formulars stellt den Familienzustand ebenfalls wieder her.
- Echte Einzelstarter-Add/Edit-Formulare bei synthetischen Skalierungsfaktoren 1, 1,25, 1,5 und 2: Owner, sichtbare Arbeitsfläche, Z-Order und Rückkehr. Diese Skalierungssimulationen sind keine behaupteten realen Mixed-DPI-Monitorprüfungen.
- Alle fünf Löschzugriffe jeweils leer/gefüllt sowie Übernahme/Löschen/Abbruch; gleiche sichere Standardaktion, genau ein gemeinsamer Dialog, exakte Fingerprints/Reihenfolge/Unterbäume, eine Revision/ein Backup oder keine Änderung, andere Widget-Daten/Ressourcen unverändert.
- Zusätzlich tatsächliche `WidgetManager.ShowLauncherManagerFor`-Verwaltung und tatsächlicher `WidgetSettingsEditor` mit seiner Launcher-Eintragsliste; Widget-Löschbestätigung separat unverändert abbrechbar.
- Simulierter Speicherfehler ohne Teilzustände oder vorschnell geschlossene Kaskade.
- Native Symbolauswahl, moderner Datei- und Ordnerauswahldialog sowie native Hinweismeldung mit Editor-Owner und Z-Order vor der Familie; automatisiert ohne Dateiauswahl abgebrochen. Rückkehr und ursprüngliche TopMost-Werte geprüft.
- Rückmeldungs-Owner/Binding der zuletzt bedienten Familie sowie sichere Behandlung eines inzwischen entsorgten Owners.

Release-Build von Anwendung und Regressionstestprojekt erfolgreich, jeweils **0 Warnungen / 0 Fehler**. Keine normale Release-EXE gegen das reale Profil gestartet.

## Synthetische visuelle Nachweise

Tatsächlich gerenderte isolierte Formulare; Kaskaden und Dialoge werden auf neutralem Hintergrund zusammengesetzt. Die richtige tatsächliche native Z-Order wird zusätzlich unabhängig automatisiert geprüft.

1. [Löschdialog vor geöffneter Mini-Kaskade](validation/quicklauncher-03f/01-removal-before-cascade.png)
2. [Ordnereditor vor geöffneter Mini-Kaskade](validation/quicklauncher-03f/02-folder-editor-before-cascade.png)
3. [Geschachtelte native Symbolauswahl](validation/quicklauncher-03f/03-nested-icon-picker.png)
4. [Root-Ordnersymbol: gemeinsamer Übernahmedialog](validation/quicklauncher-03f/04-root-folder-removal.png)
5. [Ordnersymbol im Mini: derselbe Übernahmedialog](validation/quicklauncher-03f/05-mini-folder-removal.png)

[Fixture-Metadaten](validation/quicklauncher-03f/preview.json). Die Symbolauswahl-Vorschau verwendet ausschließlich im Test den klassischen nativen Dateidialog, damit keine persönliche Shell-Navigation erscheint. Im Produkt bleibt die vorhandene native Auswahlvariante unverändert; der moderne Datei-/Ordnerdialog wird zusätzlich tatsächlich auf Owner/Z-Order geprüft, ohne dessen persönliche Navigationsleiste aufzunehmen. Keine privaten Benutzerinhalte in den Vorschauen.

## Geänderte Dateien

- Neuer zentraler Service `Forms/LauncherDialogs.cs` und neue Gruppe `LauncherPhase03FTests.cs`.
- `LauncherEntryForm`, `LauncherFolderForm`, `LauncherFolderUi`, beide `LauncherEntryList`-Dateien und `WidgetSettingsEditor.LauncherPage`: Dialoganbindung und zentrale Entfernung.
- `LauncherWidgetForm` sowie dessen Tree-/Mini-/MiniRemoval-Teile: Modalwächter, Owner-/Fokusabschluss und Wiederverwendung des gemeinsamen Löschdialogs.
- `WidgetManager.Launcher`, `WidgetManager.LauncherV2`, `LauncherUiBinding`: Verwaltung, Bestätigungen und Rückmeldungen.
- Regressionstest-Program und Fixture-Sichtbarkeit in `LauncherPhase03ETests`.
- AGENTS.md, aktive Architektur/Anforderungen/Umsetzungsplan und beide Phase-03-Abnahmeunterlagen; dieser Bericht und fünf neue Vorschauen samt Metadaten.

Keine Persistenz-/Schema-/Migrationsdatei, Versionsdefinition oder produktive Ressource geändert.

## Grenzen und Halt

Native Fensterverhalten und Fokus wurden im aktuellen Windows-Testdesktop tatsächlich geprüft; Fensterdarstellung und Vordergrundrechte unterliegen weiterhin Windows. Vorhandene physische Monitor-/DPI-Kombinationen und der reale Desktopbetrieb sind Teil der späteren persönlichen Abnahme, nicht durch synthetische Skalierung vollständig ersetzt. Kein systemweites Always-on-top anderer Anwendungen wird umgangen. Der offene Statistikbefund wird durch 03F nicht untersucht oder behoben.

Produktive Instanz nicht durch den Agenten beendet oder neu gestartet. Keine realen Launcher-/Statistikdaten, Autostart- oder Installationseinstellungen geändert; keine Ressourcenbereinigung, Remigration, automatische Rücksetzung oder Versionsanhebung. **03F vollständig uncommittet und unstaged zur manuellen Freigabe vorgelegt. Anschließend Halt.** Keine produktive Aktivierung und keine Phase 04. **R20/R21 bleiben verpflichtende Phase-07-Release-Gates.**
