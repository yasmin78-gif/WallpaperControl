# Schnellstarter 2.0 – Phase 03E

Stand: 06.12.2026. **Ausschließlich isoliert umgesetzt und geprüft. Halt zur gemeinsamen manuellen Freigabe.** Keine produktive 03E-Aktivierung und keine Phase 04.

## Abnahmebasis und Git

Der Benutzer bestätigt die erfolgreiche persönliche produktive Phase-03D-Abnahme: **elf von elf Prüfpunkten bestanden**. Diese Bestätigung und die zugehörigen aktiven Statusverweise wurden vor der Implementierung separat als **`433dec5`** (`docs: record successful personal phase 03D acceptance`) gesichert. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_03D_ACCEPTANCE_REPORT.md). Keine zusätzliche persönliche Monitor-/DPI-Konfiguration oder produktive Agentenprüfung behauptet. Der separate Statistikbefund bleibt offen; die Fixture-Absicherung ist keine produktive Statistikfehlerbehebung.

Tatsächlicher Ausgangsstatus sauber. Branch durchgehend **`feature/quicklauncher-20-phase-03`**, HEAD nach Dokumentationssicherung `433dec5`. Sämtliche Phase-03E-Implementierungsänderungen, neuen Tests, aktiven Unterlagen und Vorschauen bleiben **uncommittet und unstaged**, Index leer. Keine privaten Daten oder Aktivierungsdateien aufgenommen, kein Merge/Rebase/Push. Historische Implementierungs-/Aktivierungsberichte und Vorschauen bleiben unverändert; durch Regressionen neu erzeugte frühere Vorschauartefakte wurden auf den gespeicherten Stand zurückgesetzt.

## Leerflächenklick

Ein einfacher linker Klick auf freie Fläche des zugehörigen Hauptwidgets schließt dessen ganze Mini-Kaskade erst beim Loslassen. Ein Maus-Down allein schließt nichts. Der Gestenzustand berücksichtigt Mausbewegung und tatsächliche Widget-Position; Widget-Verschieben, Resize, laufende interne Drags, Scrollbar, Einträge, Plus und Kopf-Bedienelemente werden getrennt behandelt. Ein einfacher Leerflächenklick meldet keine unveränderte Widget-Position zur Speicherung. Kein Programmstart und keine Strukturänderung.

## Zusammenhängende Fensterkaskade

Jede Oberfläche hält höchstens ihr direktes Kindfenster; Unterordner öffnen weitere Minis statt den Inhalt des Elternfensters zu ersetzen. Root und Eltern bleiben sichtbar. Die Familie wird ohne künstliche Zwei-Ebenen-Grenze traversiert; geprüft sind unter anderem vier gleichzeitig geöffnete Ordnerebenen. Minis erhalten keine persistenten IDs, Positionen oder eigenen Darstellungswerte. Style, Farben/Transparenz, ShowNames und Icongröße stammen weiterhin vom Hauptwidget.

Weitere Ebenen bevorzugen rechts neben dem Parent freie Fläche, andernfalls links beziehungsweise eine andere geeignete Arbeitsfläche. Die Geometrie zieht Vorfahrenrechtecke von der Arbeitsfläche ab, begrenzt automatische Abmessungen und erhält Scrollen. Wenn kein kollisionsfreier Platz für ein weiteres Mini bleibt, ist als letzte Alternative eine Überdeckung anderer Minis zulässig; das Hauptwidget bleibt frei. Ist auch neben dem Hauptwidget kein nutzbarer Platz vorhanden, erscheint weiterhin der bestehende Hinweis. Während interner Drags bleiben Positionen stabil.

Anderer Ordner derselben Ebene ersetzt nur den bisherigen Unterzweig. Schließen per X beziehungsweise Zurück entsorgt das aktuelle Mini und dessen Kinder, erhält aber die Eltern. Escape schließt pro Tastendruck die tiefste Ebene; Polling und native Tastenwiederholung leeren nicht unabsichtlich mehrere Ebenen. Erfolgreicher Programmstart und Außenklick schließen die gesamte Familie. Fokus und Klicks innerhalb aller beteiligten Fenster gelten nicht als Außenereignis. Bearbeitungsdialoge, Kontextmenüs und laufende Drags verhindern vorschnelles Schließen. Root-Disable/Delete/Dispose schließt sämtliche Nachfahren und entfernt Timer/Abonnements.

## Drag & Drop über alle Ebenen

Die gemeinsame 03D-Sitzung ermittelt Zieloberflächen jetzt aus der vollständigen Familie, von der tiefsten Ebene bis Root. Die Quelle behält Capture; Einfügelinie, Ordner-Verweildauer, Auto-Scroll und Klick/Drag-Trennung bleiben erhalten. Root↔beliebiger Mini, beide Richtungen zwischen Eltern und Kindern, übersprungene Ebenen, Umsortieren und geschlossene Ordner werden durch den bestehenden zentralen Writer bedient.

Zyklische Moves bleiben abgewiesen, unabhängige Widgets sind weiterhin keine internen Ziele (Phase 06). Die strikte Versionsprüfung wird nicht gelockert. Die gezielte atomare 2→1-Ordnerauflösung aus 03D gilt weiterhin; wenn ein geöffneter Anker verschwindet oder nicht mehr direkt zum Parent gehört, schließt genau sein Unterzweig. Gültige Vorfahren werden aus dem bestätigten Bestand aktualisiert. Dialog-/Operationsabschluss läuft über den langlebigen Familienroot.

## Ordner über sein Mini löschen

Das Hintergrund-/Kopf-Kontextmenü jedes Minis bietet **Löschen**, ausschließlich für dessen angezeigten Ankerordner. Widget-Löschen bleibt im Hauptwidget-Menü; Eintragsmenüs behalten ihre eigene Bedeutung.

- **Leer:** namensbezogene Bestätigung; Abbrechen als Standard-/Escape-Aktion.
- **Mit Inhalt:** lokalisierter Dialog mit Ordnername und Anzahl der **direkten** Einträge. Drei Aktionen: **Einträge verschieben**, **Ordner samt Inhalt löschen**, **Abbrechen**. Einträge verschieben ist vorausgewählt und die Enter-Aktion; die destruktive Option ist keine Standardaktion. Escape/Fenster-X verwirft.
- **Einträge verschieben:** Erweiterung der bestehenden `RemoveFolderAsync`-Operation, keine parallele Löschimplementierung. Ordnerhülle entfernen und direkte Kinder am alten Parent-Slot einfügen, in exakter Reihenfolge mit unveränderten IDs, Zielen, Icons, Eigenschaften und vollständigen Unterbäumen. Eine Gesamtdokument-Transaktion, eine bestätigte Revision und ein Backup.
- **Samt Inhalt löschen:** nur betreffende Launcher-Knoten entfernen, keine echten Programme, Dateien oder Dateisystemordner löschen. Ressourcenschutz unverändert, keine sofortige Bereinigung.
- **Abbruch/Fehler:** keine Teilzustände, kein vorzeitiges Schließen. Die Kaskade wird erst anhand des bestätigten Bestands geschlossen/aktualisiert. Unabhängige Widget-Daten bleiben unverändert.

Neue Texte verwenden die bestehende Ressourcenlokalisierung in Deutsch und Englisch. Dialog, Tastaturbedienung und DPI-Skalierung folgen dem vorhandenen WinForms-/NotesDialogStyle-Muster. **Schema 2, Migration und D12 unverändert.**

## Prüfungen und Build

**2.914 Prüfungen bestanden:** 260 neue Phase-03E-Prüfungen plus sämtliche 2.654 bisher relevanten Prüfungen. Keine bestehenden Tests entfernt oder abgeschwächt. Die alten Navigationserwartungen in 03A/B/D beziehen sich jetzt auf das zusätzliche Kindfenster und prüfen weiterhin gültige Container, Icons, Parent-Scrollstand, Zurück-/Drop-Ziel und Transaktionsfreiheit.

| Prüfgruppe | Bestanden |
|---|---:|
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Launcher-Widget / Website-Icons / Integration | 135 / 114 / 92 |
| Produktiver Host (isoliert) / Mehrinstanz | 46 / 69 |
| Darstellung / Completion / Bedienung 02D | 820 / 99 / 112 |
| Phase 03A / 03B / 03C / 03D | 146 / 24 / 20 / 93 |
| Shared UI / Widget-Navigation | 30 / 572 |
| Phase 03E | 260 |

Neue Gruppe `--launcher-03e-checks`: eigene synthetische Registry-Schlüssel, temporäre Ressourcen und gezählter Startadapter statt echter Programmstarts. WinForms auf eigenem STA mit Nachrichtenschleife; tatsächliche Mausereignisse und modale Löschdialoge werden automatisiert bedient. Prüfungen umfassen:

- Vier offene Ordnerebenen, Zweigwechsel, X/Zurück/Escape einschließlich gehaltener Taste und nativer Wiederholung, Fokus/Klick in jeder Ebene, tiefer Start und vollständiger Lebenszyklus.
- 30 wiederholte dreistufige Öffnen-/Schließen-Zyklen pro hellem/dunklem Durchlauf, keine verwaisten Minis oder zusätzlichen Aggregate-Handler; Root-Disable/Delete/Dispose.
- Leerflächenklick, tatsächliche Widget-Verschiebung mit kontrollierter synthetischer Cursorquelle, gesperrtes Widget und Resize; unabhängige Familie bleibt vom gezielten Handler unberührt.
- Alle **16 gerichteten Quell-/Zielkombinationen** der vier Oberflächen, einschließlich Umsortieren; keine Starts durch Drag, Kaskade während Drag offen. Geschlossene Ordner, Zyklen, unabhängige Familien und verschachtelte Auflösung.
- Positive und negative Monitorursprünge, begrenzte Arbeitsflächen und 96/120/144/192-DPI-Geometrie. Skalierte Mindestgrößen verhindern unbedienbare Minis in zu kleinen physischen Streifen; alternative freie Bereiche werden gewählt. Synthetische Prüfkonfigurationen sind keine Behauptung tatsächlich vorhandener Monitor-/DPI-Konfigurationen.
- Leere/einelementige/gefüllte Ordner, Übernahme/Löschen, exakte Fingerprints/Reihenfolge/IDs/Unterbäume, eine Revision/ein Backup, keine Ressourcenbereinigung, strikte veraltete Versionen und simulierte Persistenzfehler.
- Deutsche/englische Dialoge in hell/dunkel, direkte statt rekursive Anzahl, sichere Enter-/Escape-Zuordnung, echte modale Übernahme-, Lösch- und Abbruchentscheidungen, Fehler ohne vorzeitig geschlossene Fenster.

Release-Build von Anwendung und Regressionstestprojekt erfolgreich, jeweils **0 Warnungen / 0 Fehler**. Keine normale Release-EXE gegen das reale Profil gestartet. Diese automatisiert bedienten isolierten UI-Prüfungen ersetzen nicht die noch offene gemeinsame manuelle 03E-Freigabe.

## Tatsächlich gerenderte synthetische Vorschauen

1. [Hauptwidget mit zwei Minis](validation/quicklauncher-03e/01-two-minis.png)
2. [Kaskade mit drei Ordnerebenen](validation/quicklauncher-03e/02-three-level-cascade.png)
3. [Drag aus Unterordner zum übergeordneten Mini](validation/quicklauncher-03e/03-child-to-parent-drag.png)
4. [Drag aus Unterordner direkt zum Hauptwidget](validation/quicklauncher-03e/04-child-to-root-drag.png)
5. [Löschdialog eines gefüllten Ordners](validation/quicklauncher-03e/05-filled-folder-delete-dialog.png)
6. [Ergebnis nach Übernahme der Einträge](validation/quicklauncher-03e/06-delete-move-result.png)

[Kurze GIF-Demonstration](validation/quicklauncher-03e/07-cascade-demo.gif) als beschriftete Folge derselben synthetischen Renderzustände; keine produktive Desktop-Aufzeichnung. Der Dialog ist eine tatsächliche WinForms-Aufnahme, in der Zustandsfolge vor dem Hintergrund der Kaskade dargestellt. [Fixture-Metadaten](validation/quicklauncher-03e/preview.json).

## Abschluss und Halt

Aktive Architektur, Anforderungen, Umsetzungs-/Abhängigkeitsplan und Abnahmeunterlagen fortgeschrieben. Persönliche 03D-Abnahme abgeschlossen, 03E manuell offen. Produktive Instanz nicht durch den Agenten beendet oder neu gestartet; reale Schnellstarter-Konfiguration, Statistik, Schema, Autostart und Version nicht geändert. Keine produktive Ressourcenbereinigung, Installation, Remigration oder automatische Rücksetzung.

**03E vollständig uncommittet/unstaged vorgelegt. Halt zur gemeinsamen manuellen Freigabe; keine produktive Aktivierung und keine Phase 04.** R20/R21 bleiben verpflichtende Phase-07-Release-Gates.
