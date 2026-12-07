# Statistik – gezielter Korrektur- und Reparaturvorschlag

Stand: 07.12.2026. **Vorschlag, keine Implementierung und keine Datenreparatur.** Grundlage: [Ursachenanalyse 07C.1A](QUICKLAUNCHER_20_PHASE_07C1A_STATISTICS_ANALYSIS.md). C-B01 offen; C-H01 und persönliche Kurzabnahme 07C.2C unverändert offen. Keine Freigabe für 07C.3/07D oder produktiven Neustart.

## 1. Kleinste notwendige Programmkorrektur

Die bestehende Statistikklasse und das JSON-Format weiterverwenden. Keine neuen Statistikidentitäten, keine Launcher-Schemaänderung und keine neue Recovery-Architektur.

1. Den einmaligen Statistik-Load im `MainForm`-Konstruktor **vor alle UI-/Besucherinitialisierungen, Timer und andere Zähl-/Speicheraufrufe** verlegen; bevorzugt unmittelbar nach Erzeugen von `WallpaperStatistics`. Den späteren redundanten Load entfernen. Historische Daten müssen bereits übernommen sein, bevor irgendein Bild gezählt wird.
2. In `WallpaperStatistics` einen kleinen expliziten Lade-/Bereitschaftszustand ergänzen. Uninitialisierte oder nach unerwartetem Lesefehler nicht freigegebene Zustände dürfen keine Datei schreiben. Auch `Save()` beim Beenden muss diese Sperre beachten. Frühe Zählaufrufe sollen nicht still gespeichert oder später über die geladene Historie gelegt werden.
3. Den Loader um ein eindeutiges Ergebnis ergänzen: erfolgreich geladen, validiertes Backup, nachweislich echtes Erstprofil, beschädigt/unlesbar. Fehlende Datei und Zugriffsfehler dürfen nicht ununterscheidbar in einen schreibbereiten leeren Bestand übergehen. Keine automatische Rücksetzung bei Fehlern. Vorhandene Originale und gute Backups erhalten; Warnung/Fehlerzustand verständlich melden.
4. Speicheroperationen dürfen keinen ungeladenen oder fehlerhaft initialisierten Zustand als nächste gültige Generation rotieren. Die bestehende temporäre Datei/Flush-/Backup-Mechanik beibehalten, soweit sie diesen Vertrag erfüllt. Keine pauschale neue Aufbewahrungsarchitektur. Fehler sollten einen beobachtbaren Persistenzerfolg/-fehlschlag liefern, statt nur das Log zu verändern.

Eine bloße Verschiebung von `Load()` behebt den bestätigten normalen Startpfad, schützt allein aber nicht vor dem separat reproduzierten Lesefehler→Leerzustand→späteren Überschreiben. Der begrenzte Lade-/Schreibschutz gehört daher zur Absicherung. Bewusster bestätigter Reset und Entfernen bleiben ausdrückliche Operationen; sie dürfen nicht mit Fehler-Neuinitialisierung verwechselt werden.

Pfadvergleich `OrdinalIgnoreCase`, historische Startzeitpunkte, Tageswerte und Wiederholungsdaten unverändert weiterführen. Keine automatische Umbenennungsvermutung anhand eines Dateinamens oder Hashes. Kein Entfernen historischer Daten allein wegen fehlender Dateien. Keine Schreiboperationen aus Darstellungs-/Lokalisierungsinitialisierung, solange der Bestand nicht bestätigt geladen ist.

## 2. Notwendige Regressionstests

Die vorhandene isolierte Charakterisierung beweist den Fehler; für die Korrektur müssen die schädlichen Erwartungen in eigene **Erhaltungsanforderungen** übersetzt werden. Bestehende Tests nicht abschwächen.

| Prüfung | Erwartung nach Korrektur |
| --- | --- |
| Tatsächliche MainForm-Initialisierungsreihenfolge | Laden abgeschlossen vor Navigation/Besucher-UI/Status/RecordView; UI-Lebenszyklus mit isolierten Daten-/Native-Adaptern prüfen. Ein `startServices:false`-Fixture mit deaktiviertem Save allein reicht nicht. |
| Gültiges Altprofil | Alle Pfade, Zähler, letzten Anzeigen, Tages-/Wiederholungsdaten und drei historischen Startzeitpunkte erhalten. |
| Bereits sichtbares letztes Bild | Kein zusätzlicher Aufruf beim Start oder Wiederherstellen der UI. |
| Anderes sichtbares Bild | Genau ein zulässiger neuer Aufruf; Altbestand unverändert zusätzlich erhalten. |
| Wiederholte Starts/Tray-Beenden | Kein neuer Trackingbeginn, keine schleichende Verdrängung des Altbestands, erneutes Laden konsistent. |
| Früher Zähl-/Save-Aufruf | Kein Überschreiben vor bestätigtem Load; Fehler-/Bereitschaftsvertrag explizit geprüft. |
| Erstprofil | Nur bei nachweislich fehlendem Bestand regulär neu beginnen. |
| Beschädigte/unlesbare Datei, Backupvarianten | Gutes Backup korrekt übernehmen, Originalbelege erhalten, keine stille leere schreibbereite Ersatzgeneration. |
| Ungültige/fehlende Modellfelder | Dokumentierte Validierung, kein unbemerkter Verlust historischer Teilwerte. |
| Lesesperre, Schreibsperre, späterer Retry | Gute Haupt-/Backupdateien erhalten; Fehlerzustand sichtbar; kein ungeprüfter Leerstand. |
| Zweiter Save/Beenden nach Fehler | Letzte gute Sicherung bleibt vor fehlerhaften Initialzuständen geschützt. |
| UI-Polling und asynchrone Desktop-Rückmeldungen | Ohne Bildwechsel keine Doppelzählung; keine Speicherung aus ungeladenem Zustand. |
| Gleichzeitige Initialisierung/Speicherung | Deterministisches Interleaving und tatsächlicher Thread-/UI-Vertrag; Single-Instance-Schutz nicht als Statistikdatei-Transaktion ausgeben. |
| Expliziter Reset/Entfernen | Erst nach Bestätigung, genau gewünschter Umfang; Abbrechen unverändert. |
| Versionswechsel 2.7.0 → Entwicklungsstand | Synthetische Altdateien einschließlich eigener Pfade, fehlender Bilder und historischer Zeiten ohne Migration übernehmen. |

Zusätzlich relevante vorhandene Statistik-/MainForm-/Besucher-/Startup-Prüfgruppen und Release-Build ausführen, weiterhin ausschließlich isoliert. Ein späterer produktiver Start oder manueller Abnahmetest benötigt einen eigenen Auftrag.

## 3. Datenreparatur getrennt planen

**Zuerst den Programmfehler korrigieren und nachweisen.** Eine vorher zurückgespielte Historie würde beim nächsten fehlerhaften Start erneut gefährdet. Keine automatische Reparatur beim Update und kein automatisches Zusammenführen.

Für eine spätere ausdrückliche Reparaturfreigabe:

1. Aktuellen ruhenden Bestand und alle Originalbelege unabhängig verifiziert erhalten. Ausschließlich Arbeitskopien analysieren.
2. Ein separates privates Inventar nach Byteinhalt, Pfadidentität, Trackingepoche, Tageszählern und Zeitbereichen erstellen. Identische Sicherungskopien deduplizieren, ohne sie zu löschen.
3. Zunächst einen **lesbaren Reparaturplan und synthetisch geprüften Entwurf** erzeugen: welche Quelle für welches Feld gilt, welcher Zeitraum fehlt und welche Werte konfligieren. Keine realen Daten schreiben.
4. Zwischen Rückkehr zu einem einzelnen Snapshot, begrenzter Vereinigung des unmittelbar disjunkten Vorher-/Nachherpaares und unsicherer historischer Rekonstruktion unterscheiden. Der Benutzer muss die konkrete Variante und verbleibende Verluste sehen können.
5. Kumulative Snapshots nicht addieren. Bei gleichem Bild/Tag bedeuten höhere Werte nicht automatisch zusätzliche unabhängige Ereignisse. Zwischen Trackingepochen können echte zusätzliche Aufrufe, bewusstes Zurücksetzen, Überlappungen und ungesicherte Lücken liegen. Weder Summe noch Maximum ist allgemein korrekt.
6. Tracking-Anfänge nicht pauschal auf den frühesten bekannten Wert setzen und dadurch Vollständigkeit suggerieren. Für `LastShown` nur belegte letzte Anzeige, für `LastCountedWallpaperPath` den bestätigten aktuellen Sequenzzustand verwenden. Wiederholungsanzahl/-sekunden ohne hinreichenden Ereignisnachweis nicht künstlich rekonstruieren.
7. Vor jeder später genehmigten Übernahme vollständige frische ruhende Sicherung, Konfliktkontrolle, expliziter Änderungsnachweis und isolierte Lade-/Save-/Neustartprüfung des Entwurfs. Übernahme und anschließender Programmstart bleiben gesondert freizugeben.

## 4. Erreichbare und nicht bewiesene Wiederherstellung

Der unmittelbar vorherige Einzelbildbestand und die acht nach dem letzten Start gesicherten Bilddatensätze sind vollständig vorhanden. Eine begrenzte disjunkte Vereinigung ihrer vorhandenen Felder ist technisch formulierbar; fehlende Zwischenereignisse werden dadurch nicht ergänzt. Ältere private Sicherungen enthalten weitere historische Aggregate.

Eine vollständige, lückenlose Wiederherstellung aller jemals gezählten Aufrufe ist aktuell **nicht nachgewiesen**. Fehlende Ereignisse zwischen Snapshots können unbekannt bleiben; überlappende alte Zähler können nicht allgemein eindeutig zusammengeführt werden. Es besteht kein vollständiges Statistik-Ereignisjournal. Eine spätere Reparatur muss diese Grenzen ausdrücklich beibehalten.

## 5. Haltepunkt und Git

Nur neue Analyseberichte, isoliertes Diagnosewerkzeug und synthetische maschinenlesbare Charakterisierungsergebnisse hinzugefügt. Bestehende offene 07C.2C-Dateien unverändert und hashgeschützt. Branch `feature/quicklauncher-20-phase-07`, HEAD `a940e5b`, Index leer, kein Commit. Keine produktiven Starts, Reparaturen, Datenzusammenführungen, Recovery-Änderungen, Installation, Versions-/Autostartänderungen oder Folgephasen.

**Auf ausdrückliche Freigabe zur gezielten Fehlerkorrektur warten. Eine Freigabe der Korrektur wäre noch keine Freigabe einer produktiven Datenreparatur.**
