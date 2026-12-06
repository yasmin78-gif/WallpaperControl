# Phase 03D – persönliche Funktionsabnahme

**Persönliche produktive Abnahme am 06.12.2026 vom Benutzer vollständig bestätigt: elf von elf Punkten.** Die nachfolgende ursprüngliche Checkliste bleibt als Referenz erhalten; keine zusätzliche Agentenprüfung. Siehe [Abnahmebestätigung](QUICKLAUNCHER_20_PHASE_03D_ACCEPTANCE_REPORT.md).

Die isolierte Implementierung ist freigegeben. Diese kompakte Checkliste ist für den kontrolliert gestarteten Phase-03D-Kandidaten vorgesehen. Die frühere Bestätigung von acht der elf Phase-03-Punkte bleibt erhalten; ohne Einzelzuordnung werden keine weiteren Punkte als bestanden markiert. Phase 03D persönlich abgenommen; keine Phase 04.

- [ ] **Bestand:** Alle eigenen Schnellstarter, Ordner/Unterordner, Einträge, Icons, Reihenfolgen, Positionen und Darstellungen erhalten. Keine automatische Auflösung beim Laden.
- [ ] **Mini:** Ordner per Einfachklick öffnen; Hauptwidget bleibt vollständig sichtbar und unverändert. Größe, Scrollen, Titel, Farben/Transparenz, Icons und Namen passen. Unterordner/Zurück nur im Mini.
- [ ] **Schließen:** Erneuter Klick auf denselben Ordner, anderer Ordner, Außenklick, Escape, Fokuswechsel und erfolgreicher Programmstart verhalten sich korrekt. Während eines Drags bleibt das Mini geöffnet.
- [ ] **Verschieben:** Hauptwidget ↔ Mini, innere Ordner, Sortieren an gewünschter Stelle und Zurück-Ziel; Abbrechen mit Escape oder außerhalb erhält den Bestand. Unabhängige Widgets sind weiterhin keine internen Drag-Ziele.
- [ ] **Auflösen:** Ein Ordner mit zwei direkten Kindern wird beim Herausziehen oder Löschen eines Kindes am alten Platz durch das verbleibende Element beziehungsweise dessen Unterbaum ersetzt. Der herausgezogene Eintrag steht am gewählten Ziel. Bewusst neu angelegte Leer-/Ein-Kind-Ordner bleiben erhalten.
- [ ] **Fehler 1 – Duplizieren:** Im Ordner-Kontextmenü wird ausschließlich der vollständige Unterbaum neben dem Original kopiert, mit `(Kopie)`/`(Copy)`. Kein zusätzliches Widget; Original und Ressourcen bleiben erhalten. Widget-Kopie weiterhin über das Widget-Menü.
- [ ] **Fehler 2 – wiederholter Drag:** Einzelstarter zusammenziehen, Ordnerdialog bestätigen; unmittelbar danach weiter verschieben und erneut zusammenziehen. Auch nach Dialog-Abbruch ohne Neustart weiterarbeiten können.
- [ ] **Bearbeiten:** Hinzufügen, Bearbeiten, Löschen, Duplizieren und Umsortieren im Mini; D12-Strukturspeicherung sofort, Darstellungsentwürfe weiterhin übernehmen/verwerfen. Andere Widgets unverändert.
- [ ] **Neustart:** Gewünschte Ordnerstruktur speichern, regulär über Tray → Beenden schließen, mit dem exakten Startbefehl aus dem Chat denselben Kandidaten starten. Struktur, IDs-bezogene Inhalte, Icons, Reihenfolge und Einstellungen erhalten; kein persistiertes Mini und keine erneute Migration.

Tatsächlich geprüfter Monitor und Skalierung: ____________________. Nicht vorhandene Konfigurationen nicht als persönlich geprüft darstellen. Zurück-Pfeil/Drop-Ziel und dunkle Scrollbar weiterhin beobachten; keine zusätzlichen Designänderungen beauftragt.

Beobachtungen / persönliche Entscheidung / Datum: ____________________.

Der frühere produktive Statistikbefund bleibt separat offen. Keine automatische Rücksetzung, Remigration oder Legacy-Rückkehr. Nach Ordnererstellung ist ein älterer flacher Stand kein allgemein verlustfreier Rückkehrweg. Die private Sicherung ist keine automatische Restore-Erlaubnis.
