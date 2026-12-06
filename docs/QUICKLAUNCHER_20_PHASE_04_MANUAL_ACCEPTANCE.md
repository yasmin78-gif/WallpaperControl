# Phase 04A/B/C – kompakter persönlicher Abnahmeplan

Phase 03 ist abgeschlossen. Phase 04 ist ausschließlich isoliert umgesetzt und wartet auf manuelle Freigabe. **Der produktive 03F-Stand bleibt unverändert.** Zunächst synthetischen Teststand und Vorschauen prüfen; reale Bedienung erst nach gesondert beauftragtem kontrolliertem Wechsel. Kein Start einer normalen Entwicklungs-EXE gegen das reale Profil.

- [ ] **Integration:** „Neu → Multistarter“ in Root und tiefem Mini. Erkennbarer eigener Typ, automatische Vorschau und eigenes Icon; Name, Bearbeiten, Kopieren und Löschen. Andere Einträge/Widgets unverändert.
- [ ] **Editor:** Programm, Datei, Dateisystemordner, Website und Shell-Verknüpfung als eigenständige Aufträge. Name, Reihenfolge per Hoch/Runter und Drag, Duplizieren und Entfernen. Keine Launcher-Ordner oder rekursiven Multistarter als Auftrag.
- [ ] **Optionen:** Verzögerung je Auftrag, Skip optional nur für direkte Programme, Continue als Standard und optional Abort. Argumente/Arbeitsverzeichnis nur bei geeigneten Programmen; `.lnk` behält eingebettete Werte.
- [ ] **Speichern/Abbrechen:** Ganze Jobliste samt Reihenfolge/Optionen bleibt nach Übernehmen erhalten, Abbrechen verwirft den Entwurf. Eigenes Symbol/automatische Vorschau korrekt; strukturelle Speicherung über den zentralen Writer.
- [ ] **Ausführung:** Reihenfolge korrekt, UI durchgehend bedienbar, kein zusätzlicher Start durch mehrfaches Klicken. Andere Multistarter unabhängig. Wartezeit nach jedem Nicht-Endauftrag auch bei Skip/fortsetzbarem Fehler, keine Endverzögerung.
- [ ] **Prozessprüfung:** Gleicher Programmname mit anderem EXE-Pfad wird nicht als Treffer übersprungen; nur nachgewiesener Pfadtreffer. Unknown startet normal. Keine Behauptung über Browser-/Shell-Ziele, Profile oder Argumente.
- [ ] **Snapshot/Abbruch:** Änderungen während eines Laufs gelten erst beim nächsten Start. Widget-Löschen beziehungsweise reguläres App-Beenden stoppt ausstehende Aufträge; bereits gestartete Programme bleiben unangetastet.
- [ ] **Minis/Ordner:** Start im Mini schließt die ganze Familie, Lauf setzt sich unabhängig fort. Multi über alle geöffneten Ebenen verschieben; Kopieren von Ordnern und gezielte Auflösung erhalten Multi-Inhalt. Kein unabhängiger Cross-Widget-Drag.
- [ ] **Rückmeldung:** Laufendes Badge/Fortschritt, verständliche Skip-/Fehlerzusammenfassung und abrufbares Ergebnis. Erfolgreicher Lauf ohne störende Abschlussmeldung; keine unnötigen privaten Pfade/Argumente im Log.
- [ ] **Dialoge/Neustart:** Multi → Auftrag → Ziel/Dateiauswahl vor der gesamten Kaskade, Fokus und TopMost danach korrekt. Hell/dunkel, Deutsch/Englisch, tatsächlich vorhandene DPI-Konfigurationen. Neustarttest nach gesonderter Wechsel-Freigabe erhält gespeicherte Jobs/IDs/Optionen; keine Migration.

Tatsächlich geprüfter isolierter Stand / Monitor / Skalierung: ____________________.

Beobachtungen / persönliche Entscheidung / Datum: ____________________.

Automatisierte Ausführungstests verwenden ausschließlich kontrollierte Zeitgeber und Startadapter. Keine eigenen produktiven Fehler-/CRUD-Tests des Agenten. Der Statistikbefund bleibt separat offen; keine automatische Rücksetzung oder Remigration. R20/R21 bleiben Release-Gates; Phase 05/06 bleiben gesperrt.
