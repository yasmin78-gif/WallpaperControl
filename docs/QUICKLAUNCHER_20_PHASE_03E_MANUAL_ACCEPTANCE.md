# Phase 03E – persönliche Funktionsabnahme

Für den kontrolliert gestarteten separaten Kandidaten aus `dfc03cd`. Persönliche Phase-03D-Abnahme (11/11) bleibt abgeschlossen; diese zusätzlichen Punkte sind noch offen.

- [ ] **Bestand:** Eigene Schnellstarter, verschachtelte Ordner, Leer-/Ein-Kind-Ordner, Einträge, Icons, Reihenfolge, Positionen und Darstellung erhalten. Keine automatische Auflösung beim Laden.
- [ ] **Leerflächenklick:** Einfacher Klick auf freie Hauptwidget-Fläche schließt die ganze Mini-Kaskade. Maus-Down allein, Widget-Verschieben, Resize, Scrollbar, Einträge und Bedienelemente lösen dies nicht versehentlich aus.
- [ ] **Kaskade:** Mindestens drei Ordnerebenen öffnen. Root und Eltern bleiben sichtbar; Positionierung rechts/links beziehungsweise an Monitorgrenzen, automatische Größe/Scrollen und geerbte Darstellung sinnvoll.
- [ ] **Lebenszyklus:** Geschwisterzweig ersetzt nur bisherigen Unterzweig. X/Zurück schließt aktuelle Ebene samt Kindern und erhält Eltern. Escape schließt zunächst die tiefste Ebene. Fokus/Klick innerhalb der Kaskade hält sie offen; Außenklick und erfolgreicher Start schließen sie vollständig.
- [ ] **Drag:** Zwischen Hauptwidget und beliebigen Minis, zwischen Eltern und Kindern sowie über mehrere Ebenen verschieben; Umsortieren und geschlossene Ordner testen. Alle beteiligten Minis bleiben während des Drags offen. Kein Verschieben in eigenen Unterbaum, keine Übertragung zwischen unabhängigen Widgets.
- [ ] **Ordnerauflösung:** Reduktion 2→1 durch Herausziehen/Löschen bleibt korrekt; verbleibender Unterbaum am alten Platz, betroffener Fensterzweig schließt, gültige Eltern bleiben bestehen.
- [ ] **Leeren Ordner löschen:** Mini-Kontextmenü betrifft dessen Ordner, nicht Hauptwidget. Bestätigung und Abbruch funktionieren.
- [ ] **Gefüllten Ordner entfernen:** Name und direkte Eintragszahl stimmen. „Einträge verschieben“ ist sichere Standardaktion; Kinder erscheinen am alten Ordnerplatz in unveränderter Reihenfolge samt Unterbäumen. Alternativ „Ordner samt Inhalt löschen“ oder unverändert abbrechen. Keine echten Zieldateien oder gemeinsam verwendeten Ressourcen entfernen.
- [ ] **Neustart:** Gewünschte Struktur speichern, regulär über Tray → Beenden schließen. Mit dem exakten Startbefehl aus dem Chat denselben Kandidaten starten. Struktur, Einträge, Icons und Einstellungen erhalten; Minis nicht persistiert, keine Migration.

Tatsächlich geprüfter Monitor und Skalierung: ____________________. Nicht vorhandene Konfigurationen nicht als persönlich geprüft darstellen.

Beobachtungen / persönliche Entscheidung / Datum: ____________________.

Der frühere Statistikbefund bleibt separat offen. Kein automatischer Restore, keine Remigration oder Legacy-Rückkehr. Nach Ordnererstellung ist ein älterer flacher Stand kein allgemein verlustfreier Rückkehrweg. R20/R21 bleiben Release-Gates; Phase 04 bleibt gesperrt.
