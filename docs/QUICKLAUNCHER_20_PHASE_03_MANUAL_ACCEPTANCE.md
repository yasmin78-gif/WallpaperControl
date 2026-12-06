# Schnellstarter 2.0 – persönliche Kurzcheckliste Phase 03

> Aktuell, 06.12.2026: Phase 03D freigegeben und als `be3b8a0` gesichert. Nach vollständig verifizierter frischer ruhender privater Sicherung kontrolliert gestartet: genau eine primäre Instanz, Launcher-Rohdokument und 286 Launcher-Dateien sowie alle 133 nativen Werte, Installation und Autostart unverändert. Persönliche 03D-Funktionsabnahme offen. Statistikdiskontinuität erneut beobachtet (neun Datensätze vor Start, einer danach); Befund bleibt separat offen, keine Korrektur oder automatische Rücksetzung. Keine uneingeschränkte technische Gesamtfreigabe, keine Phase 04. R20/R21 bleiben Phase-07-Release-Gates.
>
> [03D-Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_03D_ACTIVATION_REPORT.md) · [kompakte persönliche Checkliste](QUICKLAUNCHER_20_PHASE_03D_MANUAL_ACCEPTANCE.md). Acht von elf früheren Punkten vom Benutzer bestätigt, Einzelzuordnung fehlt; Gesamtfreigabe offen.

## Persönliche Prüfpunkte

- [ ] **Bestand:** Bisherige Schnellstarter, Inhalte, Reihenfolge, Positionen, Abmessungen, Icons und übrige Widget-Einstellungen vollständig erhalten.
- [ ] **Hinzufügen:** Einzelstarter/Ordner wählen, Multistarter deaktiviert. Leer-/Unterordner, Name, eigenes Icon, automatische Vorschau, Icon entfernen, Speichern/Abbrechen prüfen.
- [ ] **Navigation:** Im temporären Mini öffnen, jeweils eine Ebene zurück, auch ohne Root-Titel. Mehrere Widgets/Scrollstände unabhängig; feste Abmessungen erhalten.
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

## Zusaetzliche Phase-03D-Abnahme (offen)

- [ ] Mini ohne Root-Überdeckung, automatische Größe/Scrollen und geerbte Darstellung. Start, Außenklick, Escape, Fokuswechsel und erneuter Ordnerklick schließen korrekt.
- [ ] Hauptwidget bleibt Root; Unterordner/Zurück nur im Mini. Root-Mini-Drags und innere Moves funktionieren; kein Schließen waehrend Drag, andere Widgets unverändert.
- [ ] Herausziehen/Löschen reduziert zwei direkte Kinder auf eines: verbleibender Unterbaum am alten Parent-Slot. Bewusste Leer-/Ein-Kind-Ordner bleiben erhalten.
- [ ] Ordner-Duplizieren erzeugt nur eine unabhängige Unterbaumkopie neben dem Original, kein zusätzliches Widget.
- [ ] Mehrere Ordnererstellungen und Moves unmittelbar nacheinander, Dialog bestätigen/abbrechen, ohne Neustart.
- [ ] Neustart erst nach gesonderter Freigabe: gespeicherte Ordnerstruktur erhalten, Mini nicht persistiert.
