# Schnellstarter 2.0 – Testkonzept

> Aktueller technischer Stand 07.12.2026: Produktiver Recovery-Metadatenübergang erfolgreich, Launcher-Bestand unverändert; persönliche Kurzabnahme wegen Statistikbefund unterbrochen. C-H01 und C-B01 offen. Ältere Vorbereitungs-/Freigabeaussagen unten sind historische Stände. [Übergangsbericht](QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md).

> Verbindlicher Folgeauftrag 07C.2C, 07.12.2026: 07C.2B persönlich 9/9 einschließlich nativer Drag&Drop-Praxis und vier alter 07C-Punkte abgenommen. Automatisierter OLE-Timeout bleibt fehlgeschlagen, als Testeinschränkung akzeptiert; keine weitere OLE-Suche. Abrupter VM-Neustart bleibt fehlender Nachweis, ist kein verpflichtendes Release-Kriterium mehr. Bestehende Tests/Assertions und Prozessabbruch-/Integritäts-/Persistenz-/Recovery-Nachweise erhalten. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten. Autorisiert sind Sicherung des abgenommenen Stands und Vorbereitung des regulären einmaligen Produktivübergangs, **keine reale Umstellung oder Altbeleglöschung**. C-H01 noch nicht endgültig schließen; C-B01 separat offen; 07C.3/07D gesperrt. Frühere offene persönliche Kriterien unten sind historische Vorabstände.

> Phase 07C.2B: Neue separate Gruppen `--launcher-checkpoint-checks`, `--launcher-checkpoint-budget-checks`, `--launcher-checkpoint-ui-checks`, `--launcher-checkpoint-compatibility` und `--launcher-checkpoint-performance`; interaktiver ausschließlich synthetischer Host `--launcher-checkpoint-preview`. Bestehende Schutztests unverändert erhalten. Native UI/Fokus/OLE seriell, Registry/Dateien/Logs ausschließlich isoliert. Abrupter VM-Neustart bleibt ohne geeignetes Labor offen. [Aktueller Bericht](QUICKLAUNCHER_20_PHASE_07C2B_REPORT.md).


> Verbindlicher Stand 06.12.2026 – Phase 07C: Phasen 01–06 und 07A/B persönlich abgenommen (A 4/4, B 11/11). R20/R21 mit technischen und persönlichen Nachweisen geschlossen; Abschlusscommit `b2d8343`. Die technische Gesamtabnahme bewertet den Gesamtstand als **NO-GO für 07D**: ungeklärter produktiver Statistikbefund und langfristig überlinearer Archiv-/Validierungsaufwand. Begrenzte Launcher-Korrekturen und Testharness-Absicherung sind uncommittet/unstaged. Keine produktive Instanz durch den Agenten starten/beenden, keine produktive Recovery oder Bereinigung. [07C-Bericht](QUICKLAUNCHER_20_PHASE_07C_REPORT.md), [Nachweismatrix](QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [Release-Entscheidung](QUICKLAUNCHER_20_RELEASE_READINESS.md), [verpflichtender späterer Git-Abschluss](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md). Frühere zeitbezogene Statusangaben unten sind historische Phasenstände; aktuelle Freigaben werden ausschließlich hier und in den verlinkten Berichten geführt.


> Aktuell, 06.12.2026: Nach ausdrücklicher Wechsel-Freigabe wurde der vorbereitete Phase-03-Kandidat `d0ad147` nach frischer vollständiger verifizierter privater Sicherung gestartet. Launcher-Bestand, 270 Launcher-Dateien, alle 133 gespeicherten Werte, Herkunft, Installation und Autostart unverändert. Technische Gesamtabnahme **angehalten**: nicht sicher erklärte Diskontinuität der persistenten Wallpaper-Statistik; keine Rücksetzung oder weiteren produktiven Funktionsprüfungen. Persönliche Abnahme offen, keine Phase 04. R20/R21 bleiben Phase-07-Release-Gates.
>
> [Aktivierungsbericht und Haltegrund](QUICKLAUNCHER_20_PHASE_03_ACTIVATION_REPORT.md).

## Historische Phase-00-Basis und fortgeschriebene Planung

Ausgangsbefunde und damalige Freigabegrenzen im folgenden Text sind historisch. Spätere, noch nicht beauftragte Phasen bleiben Planung; aktuelle Freigaben stehen oben.

Stand: 05.12.2026. Geplante Tests sind von bereits ausgeführten Bestandsprüfungen zu unterscheiden; Ergebnisse stehen im Phase-00-Bericht.

## Testaufbau und Invarianten

Den bestehenden ausführbaren Regressionstest-Runner erweitern. Reine Modell-/Operationsprüfungen benötigen keine Desktop-Fenster. Persistenztests erhalten explizit einen eindeutigen Test-Registrypfad; Assets, Backups und Entwürfe liegen in eindeutigen temporären Verzeichnissen. UI-Prüfungen laufen auf STA, native Fenster-/GDI-Tests seriell. Keine echten Launcher-Konfigurationen, installierten Programme, produktiven Cache-Verzeichnisse oder realen URLs als Fixtures verändern. Prozessstarts verwenden ausschließlich einen kontrollierten Test-Kindprozess; Shell-/Download-/Prozessadapter sind für Fehlerfälle injizierbar.

Nach jeder erfolgreichen Operation: alle IDs eindeutig/nichtleer, jeder Knoten genau einem Parent zugeordnet, keine Zyklen, unveränderte nicht betroffene Teilbäume, Reihenfolge korrekt, jeder benötigte eigene Assetpfad vorhanden oder ausdrücklich als fehlend gemeldet. Nach jedem abgelehnten/abgebrochenen Commit: semantisch und bytebezogen (persistenter Rohstand) unveränderter Ausgangszustand; zusätzlich keine verlorenen Assets. Erfolgreicher Neustart entspricht dem zuletzt bestätigten Stand, nicht einer Vorschau.

## Automatisierte Testmatrix

| Gruppe | Szenarien und Orakel | Phase |
|---|---|---|
| MIG | Legacy-Fixtures mit jedem Feld, leer/deaktiviert, 100 und mehr Roh-Einträgen, Unicode, negativen Koordinaten, allen Stilen; exakter Vergleich von Namen/Zielen/Argumenten/Sortierung/Assets und Darstellungswerten | 01 |
| MIG | Fehlende Dateien, `.lnk` mit eingebetteten Parametern/WorkingDirectory, eigene/externe Icons; keine Neuauflösung oder Löschung; Asset-Bytes identisch | 01 |
| MIG | Wiederholter Import und Neustart nach jeder Grenze; genau eine Instanz, stabile IDs; kein Reimport nach absichtlich leerem V2 | 01 |
| MIG/REC | Beschädigtes JSON, unbekannte Felder/Typen/Versionen, Nulls, doppelte/leere IDs, mehr als 100 Einträge; Original sichern, nichts still kürzen, kein Defaults-Overwrite | 01 |
| SER | Roundtrip jedes Element-/Auftragstyps, tiefe Bäume, leere Container, alle Optionen, unbekannte Knoten; kontrollierter Fehler bei Budgetüberschreitung | 01 |
| TREE | Selbstmove, Vorfahr in Nachfahr, mehrfach referenzierte Kindobjekte, echte Objektzyklen, fehlende IDs, ungültige Einfügeindizes; abweisen ohne Mutation | 01/03 |
| TX | Fehler vor/nach Assetimport, Backup, Serialisierung, Registry-Write, Readback, Veröffentlichung und Cleanup; altes oder neues vollständiges Dokument, niemals halber Move | 01/05 |
| TX/REC | Kontrollierter Prozessabbruch an Commit-Grenzen, defektes Backup-Manifest/Hash, Speicherplatz-/Zugriffsfehler; Wiederanlauf ohne stilles Zurücksetzen | 01/07 |
| INST | 0/1/viele Widgets; getrennte Inhalte, Titel, Lock, Stil, Größe/Icon-Größe und Position; disable/re-enable; Lifecycle/Dispose und Neustart nach ID | 02 |
| ID | Widget duplizieren mit Unterordnern und Multistartern: alle Identitäten neu, Werte/Reihenfolge gleich; Original und Kopie unabhängig editierbar, Assets bis letzter Referenz erhalten | 02 |
| UI | Create/Edit/Delete und Preview/Save/Discard während paralleler Strukturänderungen; entfernte Instanz kehrt nicht wieder, gespeicherte Inhalte bleiben | 02/03 |
| TREE/UI | Navigation 0 bis viele Ebenen, Zurück, Titel-Ausblendung, Scrollzustand pro Container; Navigation nach Move/Delete zurücksetzen | 03 |
| DND | Einfügen vor/nach, Move an Anfang/Ende, gleiche Liste mit Indexkorrektur, Hinein/Heraus, Folder-Create nur zwei Singles; genaue IDs/Positionen prüfen | 03 |
| DND | Rand/Mitte/Verweilzeit mit Fake-Uhr und DPI-Hit-Tests; Escape/DragLeave/Window-close/ungültiges Ziel/stale Revision: keine Datenänderung und kein Start | 03/06 |
| MULTI | Fake-Starter und Fake-Delay: Reihenfolge, leere/viele Jobs, Delay auch bei Skip/Fehler gemäß D07, Continue/Abort, Cancellation, verständlicher Ergebnisbericht | 04 |
| MULTI | Doppelklick während Lauf startet genau eine Sequenz; unabhängige Multistarter können laufen; Fehler entfernt Guard im Finally; Bearbeitung betrifft erst nächsten Lauf | 04 |
| START | Programme, Ordner, Dateien, URLs und `.lnk`; Parameter/Arbeitsverzeichnis separat, kein Shell-Kommando aus Text; fehlendes Ziel/UAC-Abbruch/Zugriff verweigert korrekt berichten | 04 |
| START | Running/NotRunning/Unknown: gleicher EXE-Pfad, gleicher Name anderer Pfad, gesperrter Prozess, Exit-Race, Browser/App/Shell; nur sicherer Treffer überspringt | 04 |
| MULTI/ICON | Einzelstarter löschen nach Auftragserstellung; Auftrag und benötigte Icons/Shortcuts bleiben funktionstüchtig und unabhängig | 04 |
| CONVERT | Ordner auslagern einschließlich leerem/tiefem Ordner, allen Typen, Icons/Sortierung; genau neue Widget-ID, Kinder behalten IDs; Quellordner erst nach Commit weg | 05 |
| CONVERT | Widget einlagern, Quelltitel als Name, alle Kinder erhalten; Quelle verschwindet nach Erfolg; Selbstziel/kein Ziel/gleichzeitig entferntes Ziel abweisen | 05 |
| DND | Zwischen Widgets und fremden Unterordnern, volle Reihenfolge, einmaliger Move, doppelte Drop-Zustellung und Konflikte; keine Duplikate/Verluste | 06 |
| ICON | Globale Referenzen über Ordner, Widgets, Jobs, aktive Dialoge und Backups; letzte Referenz freigeben, Junction-/Eigentumsschutz, GDI-Zähler stabil | 01/06 |
| ICON | Verspätete Downloads nach URL-Wechsel, Move/Delete/Duplicate/Shutdown; nur passende ID/Zielrevision aktualisieren; keine alten Snapshots speichern | 02/06 |
| DPI | 96/120/144/192 DPI, Mixed-DPI, Icon-Größen, alle Stile/ShowNames/Titelzustände; logische/physische Bounds, Hit-Tests und Scrollbar stimmen | 02–07 |
| L10N | Neue Schlüssel vollständig DE/EN, keine Rohschlüssel, Platzhalterzahl gleich; lange Texte/Unicode und Fallback anderer unterstützter Sprachen | alle |
| REG | Bestehende Launcher-/Website-/Settings-/Navigation-/Snapping-/SharedUI-/WallpaperMode-Suiten weiterführen; bewusst ersetzte 100er-Parsererwartung durch verlustfreien V2-Test ergänzen | alle |
| PERF | Vorschlag: 1/10/100 Widgets, 100/1.000/10.000 Elemente, Tiefen 1/10/100 bis deklariertes Budget; Zeit, UI-Reaktion, Speicher, GDI, Worker/Downloadzahl erfassen | 06/07 |

Zusätzlich zufällig generierte gültige Bäume und Operationsfolgen gegen ein einfaches Referenzmodell prüfen: Move erhält Multimenge der IDs, Duplicate erzeugt disjunkte IDs, fehlgeschlagene Operationen sind identisch zum Ausgangszustand. Seeds für Fehler reproduzierbar ausgeben. Performancewerte sind Testgrößen, keine zugesagten Kapazitätsgrenzen; konkrete Grenzwerte vor Abnahme auf Referenzhardware festlegen.

## Manuelle Abnahme

1. Altbestand nur in isoliertem Profil aus synthetischem Backup übernehmen; Bildvergleich vorher/nachher, Neustart und Restore. Kein automatischer Start und kein leeres Zurücksetzen bei kaputter Datei.
2. Mehrere Widgets über Verwaltung erstellen, umbenennen, unabhängig einstellen, duplizieren, deaktivieren und nach Neustart wiederfinden; Titel aus/ein und alle Icon-Größen prüfen.
3. Drei Ordner-Ebenen, leere Ordner, Zurück und Kontextmenüs; Fenster bleibt dasselbe. Drag-Feedback für Sortierung und Ordnererstellung klar unterscheidbar, unbeabsichtigter Start ausgeschlossen.
4. Explorer-Datei, Verknüpfung, AppsFolder und URL importieren, jeweils bestätigen/abbrechen; Lock und Suspension sowie unterschiedliche Windows-Integritätsstufen prüfen.
5. Multistarter mit kontrollierten Testprogrammen, Ordner und URL: Reihenfolge, Wartezeit, Already-running, Fehler Continue/Abort, Mehrfachklick, Tooltip und Schließen während Lauf.
6. Ordner auslagern, Widget einlagern und widgetübergreifend in/aus Unterordnern verschieben; Quelle/Ziel und Reihenfolge nach Neustart prüfen. Fehler beim Speichern simulieren, keine Daten verlieren.
7. Alle Stile in Hell/Dunkel, DE/EN, 100/125/150/200 %, Monitorwechsel/Disconnect und negative Koordinaten; Glow, Rahmen, Transparenz und Programmicons mit Bestand vergleichen.
8. Win+D, Explorer-Neustart, Vollbild-/Power-Suspension, Snapping und App-Beenden: alle Instanzen korrekt wiederhergestellt bzw. freigegeben.

## Bestehende Prüfbefehle

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-widget-checks
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-website-icon-checks
```

Neue Gruppen in diesem Dokument sind geplante Suite-Zuordnungen, noch keine vorhandenen CLI-Schalter. In Phase 07 vollständigen bestehenden Regressionstest-Runner sowie Release-Build ausführen; diese Dokumentationsphase benötigt keinen kompletten Produkt-Testlauf. Native Desktop-/UAC-/Explorer- und echte Mixed-DPI-Szenarien werden nicht durch Modelltests ersetzt.

## Verbindliche Release-Gates für Phase 07 (Freigabe 02C)

- **R20 – Sichere Journal-Fortführung:** Vor öffentlichem Release eine sichere
  Kompaktierungs-, Archivierungs- oder Checkpoint-Fortführung implementieren und
  prüfen. Die Grenze von 4096 Transaktionen darf im regulären Betrieb keine
  dauerhaft unauflösbare Schreibsperre verursachen. Sicherheits-, Backup-,
  Revisions- und Herkunftsverträge bleiben vollständig erhalten.
- **R21 – Benutzerfreundliche Wiederherstellung:** Vor öffentlichem Release ein
  verständlicher Diagnose-/Wiederherstellungsassistent für unaufgelöste
  Transaktionen und vergleichbare Startsperren. Gewöhnliche Fälle müssen ohne
  Codex, manuelle Registry-Bearbeitung oder Manipulation von Journaldateien
  behandelbar sein; Fail-closed und kein stiller Datenverlust bleiben verbindlich.

Jetzt ausschließlich geplant. Implementierung erst nach gesonderter Freigabe
in Phase 07. Release-Abnahme benötigt automatisierte Budget-/Crash-/Retention-/
Herkunfts-/Recovery-Nachweise und persönliche Bedienungsprüfung beider Gates.

## Phase 07C.2C – vorbereiteter, nicht aktivierter Produktivübergang

07C.2B persönlich 9/9 abgenommen und mit allen 45 Dateien als **a940e5b** gesichert. Vier frühere persönliche 07C-Punkte abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung; VM-Neustart bleibt fehlender, nicht mehr verpflichtender Nachweis. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten.

Der vorbereitete reguläre F5-/Ctrl+F5-/Debug-/Release-Pfad bietet den einmaligen Übergang ausschließlich bei separater profil-, bestands-, sicherungs- und buildgebundener Einmalfreigabe sowie ausdrücklicher Dialogzustimmung an. Private Entwürfe unaktiviert/offline, **keine Datei im aktiven Startpfad**. Keine reale Umstellung oder Altbelegfreigabe durch Vorbereitung oder nächsten normalen F5-Start. Zustimmung wird im eingefrorenen Publishintent und anschließend dauerhaft mit Hash in beiden Heads gebunden; Routinebetrieb danach ohne Zusatzargumente oder separate Kandidaten. Aktuelle Lockerung betrifft ausschließlich autorisierte technische Vorbereitung, kein Start/Stop produktiver Instanzen durch Agenten.

Neue 07C.2C-Implementierungs-/Test-/Dokumentationsänderungen separat uncommittet/unstaged zur Review. Konkrete Bestands-, Backup-, Ablauf-, Unterbrechungs-, Downgrade- und Performancebewertung: [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_07C2C_PREPARATION_REPORT.md), [spätere persönliche Kurzabnahme](QUICKLAUNCHER_20_PHASE_07C2C_MANUAL_ACCEPTANCE.md). C-H01 nicht endgültig geschlossen, C-B01 separat offen; 07C.3/07D gesperrt. Auf ausdrückliche produktive Übergangsfreigabe warten. Keine Installation/Versions-/Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push. Späterer vollständiger freigegebener Git-Abschluss bleibt verpflichtend.
