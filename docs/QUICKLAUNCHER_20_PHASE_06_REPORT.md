# Schnellstarter 2.0 – Phase 06A/B/C/D

Stand: 06.12.2026. **Persönlich vollständig abgenommen: 19/19 Punkte erfolgreich.** Branch `feature/quicklauncher-20-phase-06`. Phase 05A/B/C ist ausdrücklich persönlich mit **14/14 Punkten** abgeschlossen; sämtliche 32 zugehörigen Dateien einschließlich Abnahmedokumentation sind separat als **`39f56e0`** gesichert. Der neue Branch wurde anschließend aus diesem sauberen Stand erstellt. Phase-06-Änderungen bleiben uncommittet und unstaged.

## 1. Einheitliche Interaktion

Normales Ziehen verschiebt, Strg kopiert. Der Zustand wird während des Ziehens aktualisiert und beim tatsächlichen Drop aus dessen KeyState erneut übernommen. Esc beendet die Sitzung ohne Strukturänderung. Der bisherige Klick-/Drag-Schwellwert bleibt bestehen; weder Einzelstarter noch Multistarter werden durch Drag ausgeführt.

Hauptwidgets und eigene/fremde Minis sind Quellen und Ziele im selben bestätigten Kontext. Freie Flächen, Einfügen vor/nach stabilen Eintragsankern, vorhandene Ordner, Elternziele, Umordnung und neue Ordnerbildung bleiben unterscheidbar. Randbereiche sortieren; das Zentrum eines geeigneten Einzelstarters aktiviert nach bestehender Verweildauer die Ordnerbildung. Nur diese neue Ordnerbildung verwendet den vorhandenen Namensdialog; gewöhnliche Moves/Kopien öffnen keinen Dialog. LauncherDialogs berücksichtigt dabei beide betroffenen Familien.

Geschlossene Ordner öffnen beim Hover ein Mini. Ein bereits vorhandener benötigter Zweig wird dabei nicht ersetzt. Relevante Mini-Familien bleiben während des Drags trotz Fokus-/Außenbereichswechsel erreichbar. Source-Capture, temporäre Cursor, Markierungen und die globale Sitzung werden bei Abbruch, Abschluss und Dispose entfernt. Erst der bestätigte Bestand steuert den anschließenden Fenster-/Navigationsabgleich; entfernte oder aufgelöste Anker schließen ihren jeweiligen Zweig.

## 2. OLE-Sitzung und externe Formate

Der reale Mauspfad startet nach Überschreiten des Schwellwerts Windows-`DoDragDrop`. Eine zufällige Sitzungskennung ist an die einzige aktive interne Geste, deren Quelle und Kontext gebunden. Empfangene interne Daten werden vor jeder Zielauswertung mit dieser aktiven Sitzung verglichen. Fremde, abgebrochene und bereits abgeschlossene Sitzungen liefern keine Drop-Wirkung und werden nicht als externe Importe interpretiert.

Explorer-, Datei-, Shell- und Startmenü-Drops behalten ihre bisherigen getrennten Importpfade; der interne Pfad erzeugt keine physischen Shortcut-/Icon-Kopien. Native OLE-Cursor zeigen Move, Copy mit Plus und Forbidden. Eine zusätzliche lokalisierte Vorschau benennt Modus und Eintrag; Einfügelinie, Ordnerrahmen und Ordnerbildungsmarkierung ergänzen das Feedback. DE/EN/FR/ES/JA, Hell/Dunkel und die bisherigen logischen/physikalischen DPI-Koordinaten werden verwendet.

## 3. Zentrale atomare Strukturtransaktion

`LauncherTreeDrop` beschreibt Quelle, Quellcontainer, unveränderten Fingerprint, Zielwidget, Zielcontainer und optionalen stabilen Vorher-/Nachher-Anker. Der zentrale Writer liest den aktuellen bestätigten Stand und validiert diese Identitäten erneut. Unverwandte zwischenzeitliche Revisionen können dadurch akzeptiert werden; veränderte Quellen und entfernte Ziele/Anker werden verworfen. Ein alter nackter Listenindex wird nicht neu verwendet.

Genau ein aggregatweiter Repository-Commit umfasst Entnahme, Einfügung, gegebenenfalls Ordnerbildung und gezielte Quellordnerauflösung. No-op-Moves ergeben `Unchanged`, ohne Revision, Backup oder eigentliche Speichertransaktion. Eine Sitzung kann nur einmal verbraucht werden. Keine getrennten Writes für Quelle und Ziel.

Move erhält sämtliche Eintrags-/Job-IDs, Eigenschaften und Ressourcen. Copy erzeugt unabhängige tiefe Inhalte, erneuert alle aktiven Eintrags-/Ordner-/Job-IDs gegen den gesamten bestätigten Identitätsbestand und behält D11-Provenienz unverändert. Die Provenienz-ID ist keine aktive Identität. Sichere unveränderliche Dateien bleiben gemeinsam referenziert; keine neue Bereinigung. Kopieren löst keinen Quellordner auf. Tatsächliche Entnahme verwendet ausschließlich die vorhandene gezielte 2→1-Regel.

Selbst-/Nachfahrenziele sind für Ordner bei Move und Copy gesperrt. Die vollständige Kandidatenvalidierung schützt ID-, Baum-, JSON-, Objekt- und Tiefenbudgets, ohne Abschneiden. Fingerprints verwenden jetzt das bestehende JSON-Tiefenbudget des Dokumentmodells statt des standardmäßigen Serializer-Limits von 64 JSON-Ebenen; dadurch bleiben zulässige tiefe Unterbäume bedienbar. **SchemaVersion bleibt 2**, keine Migration oder Änderung der D11-Metadatenstruktur.

Definite Fehler erhalten beide bestätigten Seiten. Bei unklarem Ausgang gelten unverändert die vorhandenen Writer-/Journal-/Recovery-Sperren. Kein automatischer Retry, Rollback, Reset, Legacy-Fallback oder Remigration. Ein tatsächlicher nativer Journalfall wurde isoliert geprüft: vollständiges neues Dokument mit genau einem verschobenen Eintrag, fehlende Bestätigung, weitere Writes und regulärer Neustart gesperrt.

## 4. Laufende Multistarter und D08

Eine sichere aktive Besitzerübertragung wird nicht behauptet. Analog Phase 05 wird **widgetübergreifendes Move während irgendeiner aktiven Folge des Quellwidgets konservativ gesperrt**, auch wenn der konkret gezogene Eintrag keine Folge enthält. Vorschau/Cursor kennzeichnen das ungültige Ziel; die Sperre wird verständlich erläutert und im Writer nochmals durch die vorhandene Runner-Reservierung abgesichert. Start/Besitzerermittlung und Reservierung verwenden dasselbe Gate.

Moves innerhalb eines Widgets behalten denselben Besitzer und die unveränderte Multistarter-ID. Copy ist auch während eines Laufs erlaubt; die Kopie erhält neue IDs und übernimmt weder aktiven Zustand noch Fortschritt oder alte Resultate. Die Originalfolge behält ihren Mehrfachstartschutz und läuft weiter. Aktive Zielfolgen werden nicht abgebrochen. Bereits gestartete Programme werden niemals beendet. **D08 bleibt unverändert.**

## 5. Prüfungen und visuelle Nachweise

Neue isolierte Gruppe: `--launcher-06-checks`. Sie prüft Move/Copy für alle Typen und fünf Zielarten, Quell-/Zielkombinationen mit Hauptwidgets/eigenen/fremden Minis, genaue Inhalte/Optionen, aktive IDs, Kopieunabhängigkeit, D11-Metadaten und Ressourcen, stabile Zielanker, veränderte Quellen, verwandte/unverwandte Revisionen, No-op, doppelte Drops, ungültige Ordnerziele, kombinierte Tiefenbudgets, automatische Auflösung, definite/unklare Speicherung, Recovery, laufende Folgen und Neustart.

Abschließendes Ergebnis: **4.263 erfolgreiche Release-Prüfungen in 24 Gruppen**, zusätzlich **741 erfolgreiche Debug-Prüfungen**. Beide Builds **null Fehler / null Warnungen**. Die neue Gruppe besteht in beiden Konfigurationen **306 Prüfungen**; Debug zusätzlich Phase 05 (371), regulärer Start (52) und Lokalisierung (12).

| Bestehende Release-Gruppen | Bestanden |
|---|---:|
| Phase 05 / regulärer Start / Lokalisierung | 371 / 52 / 12 |
| Phase 04 | 332 |
| Phase 03A / B / C / D / E / F | 146 / 24 / 20 / 93 / 260 / 275 |
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Widget / Website-Icons | 135 / 114 |
| Integration / Produktionshost / mehrere Widgets | 92 / 46 / 70 |
| Darstellung / Completion / Bedienung | 820 / 99 / 112 |
| Shared UI / Widget-Navigation | 30 / 572 |

Zusätzlich sind alle 16 synthetischen Quell-/Ziel-DPI-Kombinationen aus 96/120/144/192 DPI mit korrektem logischem Zielanker und bestätigtem Drop geprüft. Der erste Aufbau hatte durch den vorhandenen `Cells`-Testhelfer unbeabsichtigt erneut ein 96-DPI-Layout gerendert; der korrigierte Aufbau verwendet das tatsächlich skalierte Layout und prüft dessen Scale ausdrücklich. Native OLE-Durchläufe erfolgen auf dem vorhandenen Desktop; die Misch-DPI-Matrix ist synthetisch und keine persönliche Prüfung nicht vorhandener Monitore. Ein gezielter Fall bestätigt außerdem die Publikation des bestehenden gesperrten Zustands bei zwischenzeitlich beschädigtem Rohdokument, ohne dessen Überschreiben.

Die UI-Prüfung löst tatsächliche WinForms-OLE-Enter-/Over-/Drop-Ereignisse aus, wechselt Strg vor dem Ablegen und prüft fremde Sitzungen. Zusätzlich steuern native Windows-Eingaben ausschließlich die sichtbaren synthetischen Testfenster durch echte `DoDragDrop`-Schleifen für **Move, Copy und Esc-Abbruch**; Cursor-/Tastenzustände werden im Finally freigegeben/zurückgesetzt. Keine realen Benutzerprogramme. Alle Diagnoselogs und Konfigurationen bleiben isoliert.

Die ehemalige Phase-03E-Prüfung, die unabhängige Familien noch als gesperrt voraussetzte, prüft nun den exakten Move eines Eintrags und den unveränderten Erhalt beider Kaskaden. Keine Schutzprüfung entfernt oder abgeschwächt. Ein erster nativer Esc-Test hatte den Tastendruck vor der Windows-Abfrage bereits wieder losgelassen; der Test hält Esc bis zur tatsächlichen Abfrage und gibt es anschließend im Finally frei. Dies ist eine Korrektur des synthetischen Eingabeablaufs, keine Änderung von D08.

Synthetische Vorschauen, jeweils Hell/Dunkel, unter [validation/quicklauncher-06](validation/quicklauncher-06):

| Szenario | Hell | Dunkel |
|---|---|---|
| Move eines vollständigen Ordners zwischen Widgets | [Vorschau](validation/quicklauncher-06/move-folder-light.png) | [Vorschau](validation/quicklauncher-06/move-folder-dark.png) |
| Copy eines Multistarters mit Plus und Namen | [Vorschau](validation/quicklauncher-06/copy-multi-light.png) | [Vorschau](validation/quicklauncher-06/copy-multi-dark.png) |
| Widgetübergreifende Ordnerbildung | [Vorschau](validation/quicklauncher-06/combine-light.png) | [Vorschau](validation/quicklauncher-06/combine-dark.png) |
| Ungültiges eigenes Ordnerziel | [Vorschau](validation/quicklauncher-06/invalid-light.png) | [Vorschau](validation/quicklauncher-06/invalid-dark.png) |
| Minis unterschiedlicher Widgets | [Vorschau](validation/quicklauncher-06/mini-cross-light.png) | [Vorschau](validation/quicklauncher-06/mini-cross-dark.png) |

Zusätzlich zwei isolierte Zielvorschauen für Strg-Copy. Historische generierte Vorschauen bleiben auf ihrem abgeschlossenen Stand. Keine persönlichen Monitor-/DPI-Konfigurationen als geprüft behaupten.

## 6. Bestandsprüfung, Sicherung und Übergabe

Aktueller tatsächlicher Bestand ausschließlich lesend erfasst: **zwei Widgets, 13 Wurzeleinträge, Schema 2, Revision 82**; insgesamt **16 Einzelstarter, zwei Ordner, keine Multistarter**, zwölf eindeutige verwaltete Ressourcenreferenzen und keine externen. Die ausführliche private Momentaufnahme umfasst sämtliche Inhalte, D11-Metadaten, übrigen Widget-Einstellungen, Ressourcen und Herkunft. Dies sind keine künftigen Sollzahlen.

Debug- und Release-Startprüflogik akzeptieren vorhandene V2-/Recovery-Belege ohne manuelle Aktivierungsparameter. Zusätzlich privat mit dem bisherigen konkreten Format-2-Beleg verglichen: gleiche Recovery-Bindung. Keine Produktionsfactory, Migration, Aktivierung oder produktive CRUD-/Fehlerinjektion durch den Agenten.

Neue ruhende vollständige private Sicherung: **15.734 Dateien / 2.162.849.279 Bytes**, vollständige Local-/Roaming-Anwendungsdaten, Registry-Export und alle **133 nativen Werte in fünf Schlüsseln** samt Rohbytes/Datentypen. Alle Verzeichnisse einschließlich leerer, Ressourcen, Backups, geschütztes Original, Migrations-/Recovery- und bestehende Aktivierungsbelege sind enthalten. Vollständiges Zurücklesen und erneuter Quellvergleich; unabhängig zweiter Hashpfad für Quelle/Kopie, Rohdokumente, Verzeichnisse und Belege. Private Einzelbelege bleiben außerhalb Git.

Abschließend **FullyVerified / IndependentlyVerified**, **1.606 Verzeichnisse**, rund **1.086 GiB** freier Speicher. Beide Seiten der vollständigen Sicherung und sämtliche nativen Rohwerte sind unverändert. Debug/Release-Schlussprüfung bestätigt identische V2-/Legacy-Rohdokumente, sämtliche Widget-Einstellungen und Ressourcen sowie Migrationsherkunft und Recovery-Bindung. Installations-/Autostartbelege vor/nach der Vorbereitung sind identisch.

Keine primäre Instanz und keine zugehörigen Profil-WebViews zum Sicherungszeitpunkt; keine produktive Instanz eigenmächtig gestartet oder beendet. Installierte 2.7.0.0, EXE-Hash und Autostartbeleg bleiben unverändert. Keine Änderung realer Statistikdaten. Die Sicherung ist keine automatische Rücksicherungsfreigabe.

Persönlicher Start: Visual Studio, Startprojekt `WallpaperControl`, **F5 ohne Argumente**. Neustarttest: selbst regulär Tray → Beenden, anschließend wieder F5. [Persönliche Checkliste mit 19 Punkten](QUICKLAUNCHER_20_PHASE_06_MANUAL_ACCEPTANCE.md).

**Halt zur persönlichen Abnahme.** Phase-06-Implementierung, Tests, Dokumentation und Vorschauen bleiben uncommittet und unstaged auf `feature/quicklauncher-20-phase-06`, Index leer. Keine privaten Daten oder Aktivierungsdateien in Git. Phase 07 nicht begonnen; Statistikbefund separat offen, R20/R21 verpflichtend. Keine Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, automatische Rücksetzung, Merge/Rebase/Push.

Abschließender Git-Stand: HEAD `39f56e0`, **37 geänderte/neue Phase-06-Dateien** einschließlich zwölf synthetischer PNGs; ausschließlich Arbeitsbaum, keine gestagten Dateien. `git diff --check` erfolgreich. Historische Vorschauen wiederhergestellt. Abschließender Prozesscheck: **null primäre WallpaperControl-Instanzen**.

## Persönlicher Abschluss

Der Benutzer hat Phase 06 ausdrücklich persönlich vollständig abgenommen (19/19). Sämtliche funktionalen Erweiterungen der Phasen 01–06 gelten als persönlich abgenommen. Die vorherigen Angaben über einen uncommitteten Abnahmehalt beschreiben den historischen Übergabestand. Phase 06 wird jetzt gesichert; anschließend ist Phase 07A/B (R20/R21) separat beauftragt. Phase 07C/D und die vollständige Release-Vorbereitung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.
