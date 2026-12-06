# Schnellstarter 2.0 – gemeinsame persönliche Abnahme Phase 03A/B/C

> Aktuell, 06.12.2026: Phase 03F freigegeben und als `fd5d099` gesichert. Nach vollständig verifizierter frischer ruhender privater Sicherung kontrolliert gestartet: genau eine primäre Instanz, Launcher-Rohdokument (Revision 46), alle 319 Launcher-Dateien und 133 native Werte sowie Installation/Autostart unverändert. Persönliche 03F-Abnahme zu Dialoghierarchie und einheitlicher Ordnerentfernung offen, 03E-Abnahme (12/12) abgeschlossen. Statistikdiskontinuität erneut beobachtet (drei Datensätze vor Start, zwei danach); Befund separat offen, keine Korrektur/Rücksetzung und keine uneingeschränkte technische Gesamtfreigabe. Keine Phase 04. R20/R21 unverändert verpflichtend.
>
> [03F-Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_03F_ACTIVATION_REPORT.md) · [kompakte persönliche Checkliste](QUICKLAUNCHER_20_PHASE_03F_MANUAL_ACCEPTANCE.md).

## Rahmen

Zunächst gemeinsamen Bericht, 14 synthetische Vorschauen und animierte Zustandsfolge prüfen. Die interaktiven Schritte sind für einen ausdrücklich isolierten synthetischen Prüfstand beziehungsweise erst nach gesondert autorisiertem kontrolliertem Wechsel vorgesehen. Dieser Entwicklungsauftrag ist **keine produktive Startfreigabe**. Keine normale Release-EXE ungefragt gegen das reale Profil starten, keine neue Aktivierungsdatei erzeugen, kein realer Testbestand und keine produktiven Crash-/Fehlerinjektionen.

Vor interaktiver Abnahme das konkrete Testprofil und den Kandidaten eindeutig festhalten. Keine neue vollständige Phase-02-Abnahme nötig; deren bestehende Funktionen werden gezielt als Regression mitbeobachtet. Es gibt keinen automatischen Rollback oder Legacy-Fallback. Beobachtete Fehler mit Handlungsschritten dokumentieren, keine Registry-/Journalmanipulation.

## 03A – Ordner und Navigation

- [ ] „+ Neu“ und Hinzufügen: Einzelstarter, Ordner und sichtbar deaktivierter Multistarter; Dateisystemordner bleiben Einzelstarterziele.
- [ ] Leerordner und gefüllten Ordner anlegen; speichern/abbrechen; Namen mit Unicode; eigenes Icon wählen und entfernen, automatische Vorschau wiederherstellen.
- [ ] Bis zu vier direkte Einträge in der Ordnervorschau; Unterordner nur als einfache Ordnersymbole; leere und individuell bebilderte Ordner erkennbar.
- [ ] Einfacher Klick öffnet im temporären Mini; Unterordner, Zurück jeweils genau eine Ebene; Root-Titel ausblenden und inneren Kopf/Pfeil weiterhin bedienen.
- [ ] Zwei Widgets unabhängig navigieren; Scrollstände je Container; feste Widgetgröße beim Navigieren unverändert, automatisches Layout sinnvoll.
- [ ] Einträge im aktuellen Ordner hinzufügen/bearbeiten/löschen; externe Datei-/Website-/Shell-Drops landen im geöffneten Ordner.
- [ ] Ordner bearbeiten; Löschen nennt Namen und vollständige Unterbaumanzahl; Nein/Abbrechen erhält alles. Andere Widgets und gemeinsame Icons/Shortcuts bleiben erhalten.
- [ ] Geöffneten Ordner über Verwaltung entfernen: nächste gültige übergeordnete Ebene, kein leerer/ungültiger Navigationsrest.
- [ ] Hierarchische Verwaltung: aktuelle Ebene erkennbar, öffnen/zurück, Einzelstarter/Ordner, Hoch/Runter; Widget-Menü beginnt im offenen Container, Hauptverwaltung auf Root.
- [ ] Widget mit Unterordnern duplizieren: vollständige unabhängige Struktur, Original unverändert; neue Laufzeit beginnt auf Root.

## 03B – Internes Drag & Drop

- [ ] Normaler Klick startet einmal beziehungsweise öffnet Ordner. Kleine Bewegung unter 6 logischen Pixeln bleibt Klick; beim Drag kein Programmstart.
- [ ] Linke/rechte sowie obere/untere Zellränder: eindeutige Einfügelinie, Reihenfolge erst nach Loslassen; ein- und mehrzeilig, alle Icongrößen, Namen an/aus.
- [ ] Einzelstarter und Ordner auf vorhandene Ordner ziehen; Ziel hervorgehoben, Knoten/IDs/Icons erhalten; Selbst-/Nachfahren-Moves nicht möglich.
- [ ] Inhalt auf Zurück-Pfeil ziehen: unmittelbarer Parent, Eintrag am Ende. Bei bloßem Hover keine Navigation oder Speicherung.
- [ ] Escape und Loslassen außerhalb gültiger Geometrie: Feedback verschwindet, Struktur unverändert; keine ungewollte Kopie.
- [ ] Vorhandene externe Drops unterscheiden sich eindeutig vom internen Drag. Keine widgetübergreifende interne Übertragung.

## 03C – Zusammenziehen und Scrollen

- [ ] Einzelstarter auf Einzelstarter: Mitte zunächst gepunktete Warteanzeige, nach 550 ms klares Ordner-/Plus-Feedback; Rand bleibt Umsortieren.
- [ ] Mitte verlassen und zurückkehren: Verweildauer beginnt erneut; keine versehentliche Ordnererstellung.
- [ ] Loslassen öffnet Ordnerdialog mit lokalisiertem Vorschlag; Abbrechen erhält vollständigen Ausgangsbestand.
- [ ] Bestätigen: Ordner an alter Zielposition, Ziel zuerst und Quelle danach, Originaleinträge unverändert; keine sichtbaren Teilzustände.
- [ ] Ordner auf Einzelstarter erzeugt keinen neuen Ordner; auf Ordner wird verschoben; Zurück-Pfeil bleibt Parent-Ziel.
- [ ] Langen Container am oberen/unteren Rand halten: begrenztes flüssiges Auto-Scrollen, Zielmarkierung folgt neuem Raster. Rand verlassen/abbrechen/drop beendet Scrollen sofort.

## Gemeinsame Regression und Gestaltung

- [ ] Bestätigte strukturelle Änderungen sofort vorhanden; reine Navigation/Hover/Scrollen erzeugt keine Speicheränderung. Darstellungsentwürfe weiterhin unabhängig übernehmen/verwerfen.
- [ ] Bestehende flache Schnellstarter, Dateisystemordner-/Datei-/Website-/Shell-Starts, Icons/Favicons, individuelle Darstellung und Duplizieren plausibel unverändert.
- [ ] Aktivierungscheckbox, Widget-Kontextmenü-Löschen mit namensbezogener Abfrage und kompakte ShowNames-Radiobuttons weiterhin korrekt.
- [ ] Deutsch/Englisch, hell/dunkel, vorhandene Stile, Icongrößen sowie Tastatur (Dialog Enter/Escape, Verwaltung Enter/Backspace, Widget Zurück Backspace/Alt+Links).
- [ ] Nur tatsächlich verfügbare Monitor-/DPI-Konfigurationen persönlich beurteilen; nicht vorhandene Konfigurationen ausdrücklich nicht geprüft lassen. Synthetische Bitmap-Matrix ist kein persönlicher Nachweis.

## Schlussentscheidung

Datum / verwendeter isolierter Kandidat / tatsächliche Monitor-Skalierung: ____________________

Beobachtete Abweichungen: ____________________

Gemeinsame Phase-03-Abnahme: offen. Erst nach ausdrücklicher Gesamtfreigabe und eigenem Folgeauftrag weiterarbeiten. Kein automatischer produktiver Wechsel und keine Phase 04.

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
