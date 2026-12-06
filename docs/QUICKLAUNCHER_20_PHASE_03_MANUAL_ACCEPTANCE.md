# Schnellstarter 2.0 – persönliche Kurzcheckliste Phase 03

> Aktuell, 06.12.2026: Phase 03F freigegeben und als `fd5d099` gesichert. Nach vollständig verifizierter frischer ruhender privater Sicherung kontrolliert gestartet: genau eine primäre Instanz, Launcher-Rohdokument (Revision 46), alle 319 Launcher-Dateien und 133 native Werte sowie Installation/Autostart unverändert. Persönliche 03F-Abnahme zu Dialoghierarchie und einheitlicher Ordnerentfernung offen, 03E-Abnahme (12/12) abgeschlossen. Statistikdiskontinuität erneut beobachtet (drei Datensätze vor Start, zwei danach); Befund separat offen, keine Korrektur/Rücksetzung und keine uneingeschränkte technische Gesamtfreigabe. Keine Phase 04. R20/R21 unverändert verpflichtend.
>
> [03F-Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_03F_ACTIVATION_REPORT.md) · [kompakte persönliche Checkliste](QUICKLAUNCHER_20_PHASE_03F_MANUAL_ACCEPTANCE.md).

## Persönliche Prüfpunkte

- [ ] **Bestand:** Bisherige Schnellstarter, Inhalte, Reihenfolge, Positionen, Abmessungen, Icons und übrige Widget-Einstellungen vollständig erhalten.
- [ ] **Hinzufügen:** Einzelstarter/Ordner wählen, Multistarter deaktiviert. Leer-/Unterordner, Name, eigenes Icon, automatische Vorschau, Icon entfernen, Speichern/Abbrechen prüfen.
- [ ] **Navigation:** Unterordner in einer Mini-Kaskade öffnen; Root und Eltern bleiben sichtbar, auch ohne Root-Titel. Mehrere Widgets/Scrollstände unabhängig; feste Abmessungen erhalten.
- [ ] **Verwaltung/Löschen:** Richtiger Startcontainer, bearbeiten, hoch/runter. Nachfrage nennt Name und Unterbaumanzahl; Abbrechen unverändert, andere Widgets/Ressourcen erhalten. Entfernte offene Ordner sicher verlassen.
- [ ] **Darstellung/Kopie:** Leerordner, Vorschau und eigenes Icon unterscheidbar. ShowNames, Größen/Stile und verschachtelte Widget-Duplizierung unabhängig prüfen.
- [ ] **Klick/Drag:** Klick startet/öffnet einmal; Drag startet nichts. Umsortieren in mehreren Rasterzeilen mit eindeutiger Einfügemarkierung, Namen an/aus.
- [ ] **Verschieben/Abbruch:** In Ordner und über Zurück-Pfeil zum Parent. Ungültige Selbst-/Nachfahren-Ziele, Escape und Loslassen außerhalb prüfen. Externe Drops im geöffneten Container.
- [ ] **Zusammenziehen:** Rand sortiert, Mitte aktiviert nach 550 ms die Ordnererstellung. Dialog abbrechen erhält Originale; bestätigen ordnet Ziel zuerst und Quelle danach ein.
- [ ] **Scrollen/D12:** Auto-Scroll begrenzt und sofort stoppbar; Zielmarkierung folgt. Struktur sofort gespeichert; Darstellungsentwürfe weiterhin übernehmen/verwerfen.
- [ ] **Visuelle Hinweise:** Größe/Erkennbarkeit des Zurück-Pfeils, dessen Drop-Ziel und helle Scrollbar im dunklen Widget beurteilen. Deutsch/Englisch, hell/dunkel, Tastatur prüfen. **Nur Beobachtungen, noch keine Designänderungen.**
- [ ] **Neustarttest:** Verschachtelte Ordnerstruktur speichern; regulär über Tray → Beenden vollständig schließen. Exakt denselben freigegebenen Kandidaten mit derselben Format-2-Datei neu starten. Ordner, Inhalte, Reihenfolge, Namen, Icons, Positionen und übrige Widget-Einstellungen erhalten; keine Duplikate oder Migration. Navigation beginnt erwartungsgemäß auf Root, temporäre Navigations-/Scrollpfade müssen nicht persistiert sein.

## Beobachtungen und Abschluss

Tatsächlich geprüfter Monitor / Skalierung: ____________________. Nicht vorhandene Mehrmonitor-/Mixed-DPI-Konfigurationen als **nicht persönlich geprüft** vermerken.

Zurück-Pfeil / Drop-Ziel / dunkle Scrollbar: ____________________.

Weitere Abweichungen: ____________________.

Persönliche Schlussentscheidung / Datum: ____________________.

Bei Sperre/Fehler keine automatische Rücksetzung, keine Remigration, keinen Legacy-Fallback und keine Manipulation von Registry, Backups oder Recovery-Dateien. Nach dem Anlegen neuer Ordner ist ein älterer flacher Stand **kein allgemein verlustfreier Rückkehrweg**. Phase 04 bleibt bis zu eigenem Auftrag gesperrt.

## Historische Phase-03D-Prüfreferenz (Abnahme vollständig bestätigt)

- [ ] Mini ohne Root-Überdeckung, automatische Größe/Scrollen und geerbte Darstellung. Start, Außenklick, Escape, Fokuswechsel und erneuter Ordnerklick schließen korrekt.
- [ ] Hauptwidget bleibt Root; Unterordner als weitere Minis, Zurück schließt die aktuelle Ebene. Root-Mini-Drags und innere Moves funktionieren; kein Schließen waehrend Drag, andere Widgets unverändert.
- [ ] Herausziehen/Löschen reduziert zwei direkte Kinder auf eines: verbleibender Unterbaum am alten Parent-Slot. Bewusste Leer-/Ein-Kind-Ordner bleiben erhalten.
- [ ] Ordner-Duplizieren erzeugt nur eine unabhängige Unterbaumkopie neben dem Original, kein zusätzliches Widget.
- [ ] Mehrere Ordnererstellungen und Moves unmittelbar nacheinander, Dialog bestätigen/abbrechen, ohne Neustart.
- [ ] Neustart erst nach gesonderter Freigabe: gespeicherte Ordnerstruktur erhalten, Mini nicht persistiert.

## Historische Phase-03E-Prüfreferenz (Abnahme 12/12 bestätigt)

- [ ] Leerflächenklick im Hauptwidget schließt seine ganze Kaskade; Move, Resize, Drag, Scrollbar und Eintrags-/Menüklick tun dies nicht.
- [ ] Mindestens drei Ordnerebenen gleichzeitig geöffnet; Eltern und Root sichtbar, rechts/links/Monitorgrenzen, automatische Größe/Scrollen und Darstellung sinnvoll. Tatsächlich verfügbare Monitor-/DPI-Konfiguration festhalten.
- [ ] Geschwisterzweig ersetzen, einzelnes Mini samt Kindern schließen, Eltern erhalten; Escape schrittweise, Fokus/Klick innerhalb der Familie ohne unbeabsichtigtes Schließen; Start/Außenklick komplette Kaskade.
- [ ] Drag zwischen allen Ebenen einschließlich übersprungener Ebenen, Umsortieren und geschlossenen Ordnern; keine Zyklen, kein Familienwechsel. Auflösung schließt nur betroffenen Zweig.
- [ ] Mini-Menü Löschen betrifft dessen Ordner, nicht Widget. Leerbestätigung abbrechbar; gefüllt nennt direkte Anzahl, sichere Standardaktion Einträge verschieben, alternativ Inhalt löschen oder abbrechen.
- [ ] Übernahme am alten Slot mit exakter Reihenfolge/IDs/Unterbäumen; Abbruch/isolierter Speicherfehler ohne Teilzustände oder vorschnell geschlossene Fenster; andere Familien/Ressourcen erhalten.

Nur synthetisch isoliert prüfen. Kein produktiver 03E-Start oder realer Testbestand ohne gesonderten Auftrag. Persönliche 03D-Abnahme (11/11) bleibt abgeschlossen; Statistikbefund bleibt separat offen.

## Phase 03F – isolierte manuelle Freigabe (offen)

- [ ] Dialoge aus Root, Mini und tiefster Ebene bei mehreren geöffneten Minis: Inhalt/Schaltflächen liegen vollständig vor der ganzen Familie.
- [ ] Einzelstarter Add/Edit, Ordner Create/Edit/Combine, Symbol-/Datei-/Ordnerauswahl, Hinweise/Fehler und Verwaltung prüfen; verschachtelte Dialoge gehören zum Editor.
- [ ] Speichern/Abbrechen/Fehler erhält bzw. stellt Owner-/TopMost-Hierarchie und Fokus wieder her; Minis schließen während des Dialogs nicht versehentlich. Unabhängige Fenster bleiben unbeeinflusst.
- [ ] Alle fünf Ordner-Löschzugriffe: Mini-Menü, Root-Ordnersymbol, Parent-Mini-Ordnersymbol, Einträge verwalten und Eintragsverwaltung der Einstellungen. Leer Bestätigung, gefüllt dieselben drei Optionen mit sicherem Standard.
- [ ] Übernahme erhält exakte Reihenfolge, IDs, Ziele, Icons und Unterbäume am alten Slot; Löschen entfernt nur Launcher-Knoten, Abbruch/isolierter Speicherfehler unverändert; offene Zweige korrekt aktualisiert.
- [ ] Hell/dunkel, Tastatur und tatsächlich vorhandene DPI-/Monitor-Konfigurationen prüfen und benennen; keine nicht vorhandenen Konfigurationen als persönlich geprüft darstellen.

Ausschließlich synthetisch isoliert prüfen. Persönliche 03E-Abnahme (12/12) bleibt abgeschlossen. Statistikbefund offen, keine produktive Aktivierung oder Phase 04.
