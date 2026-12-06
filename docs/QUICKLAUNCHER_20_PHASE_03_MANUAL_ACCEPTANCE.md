# Schnellstarter 2.0 – persönliche Kurzcheckliste Phase 03

> Wechsel durchgeführt, technische Gesamtfreigabe wegen Statistikabweichung angehalten. Persönliche Prüfungen und Neustarttest vorerst nicht beginnen; [Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_03_ACTIVATION_REPORT.md).

Stand: 06.12.2026. **Vorbereitet, noch nicht durchgeführt.** Erst nach gesonderter Wechsel-Freigabe und erfolgreicher technischer Startprüfung des Kandidaten aus `d0ad147` verwenden. Vollständiger Plan: [gemeinsamer Abnahmeplan](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md). Phase 02 einschließlich 02D ist bereits vollständig abgenommen; Phase 04 bleibt gesperrt.

## Persönliche Prüfpunkte

- [ ] **Bestand:** Bisherige Schnellstarter, Inhalte, Reihenfolge, Positionen, Abmessungen, Icons und übrige Widget-Einstellungen vollständig erhalten.
- [ ] **Hinzufügen:** Einzelstarter/Ordner wählen, Multistarter deaktiviert. Leer-/Unterordner, Name, eigenes Icon, automatische Vorschau, Icon entfernen, Speichern/Abbrechen prüfen.
- [ ] **Navigation:** Im selben Widget öffnen, jeweils eine Ebene zurück, auch ohne Root-Titel. Mehrere Widgets/Scrollstände unabhängig; feste Abmessungen erhalten.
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
