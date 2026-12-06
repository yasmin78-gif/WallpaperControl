# Schnellstarter 2.0 – Phase 03D

Stand: 06.12.2026. Ausschließlich isoliert umgesetzt und geprüft; Halt zur gemeinsamen manuellen Freigabe. Keine produktive Aktivierung. Phase 04 wurde nicht begonnen.

## Git und Abnahmestand

Branch: `feature/quicklauncher-20-phase-03`. Die zehn bereits vorliegenden Aktivierungs-/Abnahmedokumente wurden vor der Implementierung separat als `2321616` (`docs: preserve phase 03 activation findings and acceptance records`) gesichert. Die Phase-03D-Änderungen bleiben vollständig uncommittet und unstaged; kein Merge, Rebase oder Push. Historische Berichte und deren Vorschauen bleiben unverändert.

Der Benutzer bestätigt acht von elf persönlichen Phase-03-Prüfpunkten. Die Einzelzuordnung wurde nicht mitgeteilt; deshalb wurden keine einzelnen Prüfpunkte nachträglich abgehakt. Gesamtfreigabe bleibt offen. Der frühere Statistikbefund wird durch diesen Auftrag weder geklärt noch produktiv korrigiert.

## Umsetzung

- Ordner öffnen einen temporären Mini-Schnellstarter. Das Hauptwidget bleibt sichtbar auf seiner Wurzelebene. Das Mini übernimmt Darstellung, Icongröße und Namensanzeige; seine Größe folgt dem Inhalt und der verfügbaren freien Arbeitsfläche, lange Inhalte scrollen. Bevorzugt oberhalb, alternativ unterhalb oder seitlich; bei fehlender freier Fläche erscheint ein lokalisierter Hinweis. Keine persistierte Popup-ID, Position oder Darstellung. Unterordner und Zurück befinden sich ausschließlich im Mini.
- Erfolgreicher Programmstart, Außenklick, Escape, Fokuswechsel, erneuter Ordnerklick und Owner-Lebenszyklus schließen das Mini. Drag und modale Bearbeitung verhindern vorzeitiges Schließen. Wiederholtes Öffnen/Schließen entfernt Fenster, Timer und Aggregate-Abonnements.
- Hauptwidget und Mini teilen eine interne Drag-Sitzung. Quell-Capture bleibt erhalten, Hit-Testing und Feedback folgen der Zieloberfläche. Root↔Mini, innere Container, Einfügepositionen, Verweildauer, Zurück-Ziel und Auto-Scroll verwenden die bestehenden Mechanismen. Die Popup-Position bleibt während eines Drags stabil. Unabhängige Widgets sind weiterhin keine internen Ziele; diese Erweiterung bleibt Phase 06.
- Reduziert Herausziehen oder Löschen einen Ordner von zwei auf ein direktes Kind, ersetzt genau das verbleibende Element samt Unterbaum den Ordner am bisherigen Parent-Slot. Zielinsertion und Auflösung gehören zu derselben zentralen Transaktion. Keine Normalisierung beim Laden, Hinzufügen oder bloßen Umsortieren. Bewusst leere und erstbefüllte Ordner bleiben erhalten; ein aufgelöstes Ankerpopup schließt.
- Ordner-Duplizieren kopiert ausschließlich den geklickten Unterbaum direkt neben das Original. Der vorhandene tiefe Kopierer erneuert sämtliche Identitäten; Ressourcenreferenzen bleiben erhalten. Namen erhalten lokalisiert `(Kopie)` beziehungsweise `(Copy)`. Widget-Duplizieren bleibt im Widget-Kontextmenü. Einzelstarter im Mini können ebenfalls über die zentrale Baumoperation dupliziert werden.

Schema 2, Migration, D12 und produktive Ressourcenhaltung bleiben unverändert. Strukturänderungen verwenden den zentralen Writer und dessen strikte Versionsprüfung; Abbruch und Speicherfehler erzeugen keine Teilzustände.

## Ursache des Drag-Fehlers

Das Fenster konnte eine ältere Binding-Version behalten, wenn sich die globale bestätigte Revision geändert hatte, seine gerenderte Projektion aber unverändert geblieben war. Eine neue Geste übernahm diese alte Version und wurde beim nächsten Move sofort als veraltet verworfen. Die neue Geste ermittelt deshalb die aktuelle bestätigte Binding-Version; die laufende Geste bleibt weiterhin strikt revisionsgebunden.

Zusätzlich wird der temporäre Pointerzustand vor dem modalen Ordnerdialog und nach dessen Abschluss vollständig zurückgesetzt: Capture, Timer, Hover, Scroll-/Drag-Feedback und Familiensitzung. Die Abschlussaktualisierung läuft über das Hauptwidget. Das ist insbesondere nötig, wenn die atomare Ordnerauflösung das Quellpopup während der Operation bereits entsorgt hat; andernfalls konnte dessen ausstehender UI-Callback den Pending-Zustand nicht mehr freigeben.

## Prüfungen

**2.654 Prüfungen bestanden:** 93 neue Phase-03D-Prüfungen plus 2.561 bestehende relevante Prüfungen. Keine bestehenden Tests entfernt oder abgeschwächt. Die alten 03A/B/C-UI-Prüfungen wurden auf die neue Popup-Oberfläche umgestellt und prüfen zusätzlich, dass die Wurzelebene erhalten bleibt.

| Prüfgruppe | Bestanden |
|---|---:|
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Launcher-Widget / Website-Icons / Integration | 135 / 114 / 92 |
| Produktiver Host (isoliert) / Mehrinstanz | 46 / 69 |
| Darstellung / Completion / Bedienung 02D | 820 / 99 / 112 |
| Phase 03A / 03B / 03C | 146 / 24 / 20 |
| Shared UI / Widget-Navigation | 30 / 572 |
| Phase 03D | 93 |

Neue Prüfungen: Popup-Lebenszyklus und Positionierung, synthetische Monitorgrenzen und 96/120/144/192-DPI-Geometrie, Start über isolierten Adapter, Fokus/Escape/Außenklick, echte WinForms-Mausereignisse zwischen Root und Mini, kein vorzeitiges Schließen, atomare und verschachtelte Auflösung, Leerordner, Speicherfehler und strikte veraltete Revisionen, lokalisierte Unterbaumkopien mit neuen IDs, 30 Öffnen-/Schließen-Zyklen sowie echte modale Ordnerdialoge mit Bestätigung und Abbruch und unmittelbar folgendem Drag. Dies sind automatisiert bediente isolierte UI-Prüfungen, keine persönliche produktive Abnahme oder Behauptung real vorhandener Monitor-/DPI-Konfigurationen.

Die Navigationsfixtures ohne laufende Dienste verwenden nun einen wirkungslosen Statistik-Save-Callback. Dadurch kann deren MainForm-Anzeige keine reale Statistikdatei schreiben. Der normale Produktionskonstruktor bleibt unverändert wirksam; dies ist keine Behebung des früheren produktiven Statistikbefunds.

Release-Build von Anwendung und Regressionstestprojekt erfolgreich, jeweils **0 Warnungen, 0 Fehler**. Der native Shell-Kindprozesstest muss über die Regressionstest-EXE laufen; ein erster Aufruf über `dotnet …dll` war wegen des abweichenden Prozesshosts ungeeignet. Der vollständige anschließende Lauf über die EXE besteht.

## Synthetische Vorschauen

Tatsächlich gerenderte WinForms-Oberflächen mit isolierten Daten, ohne produktive Factory und ohne reale Programmstarts:

1. [Hauptwidget und Mini](validation/quicklauncher-03d/01-main-and-mini.png)
2. [Unterordner](validation/quicklauncher-03d/02-subfolder.png)
3. [Drag aus dem Mini](validation/quicklauncher-03d/03-drag-from-mini.png)
4. [Ordnerauflösung](validation/quicklauncher-03d/04-dissolved-folder.png)
5. [Ordnerduplizierung](validation/quicklauncher-03d/05-folder-duplicate.png)

[Kurze GIF-Demonstration](validation/quicklauncher-03d/06-mini-launcher-demo.gif): animierte Folge dieser synthetischen Zustände, keine produktive Desktop-Aufzeichnung. [Fixture-Metadaten](validation/quicklauncher-03d/preview.json).

## Haltepunkt

Aktive Architektur, Anforderungen, Umsetzungsplan, Abnahmeplan, persönliche Checkliste und AGENTS.md sind fortgeschrieben. Keine realen Schnellstarterdaten geändert, keine produktive Instanz beendet oder gestartet, keine Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung oder erneute Migration. Keine privaten Daten oder Aktivierungsdateien aufgenommen. Phase 03D bleibt uncommittet/unstaged zur manuellen Freigabe; keine produktive Aktivierung und keine Phase 04.
