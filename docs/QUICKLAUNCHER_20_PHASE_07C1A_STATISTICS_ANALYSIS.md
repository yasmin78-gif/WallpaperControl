# Phase 07C.1A – Ursachenanalyse des Statistikverlusts

Stand: 07.12.2026. **Analyse und isolierte Reproduktion abgeschlossen; keine Fehlerkorrektur oder Datenreparatur umgesetzt.** Branch `feature/quicklauncher-20-phase-07`, HEAD `a940e5b`. C-B01 bleibt offen. C-H01 und die unterbrochene persönliche Kurzabnahme 07C.2C bleiben offen; kein Release-GO, keine 07C.3/07D.

## 1. Ergebnis

Ein **Speichern vor dem erstmaligen Laden** überschreibt gültige Statistikdaten. Die Ursache ist eine synchrone Initialisierungsreihenfolge in `MainForm`, keine notwendige Nebenläufigkeit:

1. `MainForm` erzeugt `WallpaperStatistics`: leere Wörterbücher, drei unmittelbar initialisierte `DateTime.Now`-Tracking-Zeitpunkte, kein zuletzt gezählter Pfad.
2. Noch **vor** `statistics.Load()` ruft der Konstruktor `InitializeMainNavigation()` auf.
3. Diese ruft `InitializeVisitorUi()` auf. Deren Präsentation und abschließendes `UpdateVisitorUi()` erreichen bei inaktivem, nicht beschäftigtem Besuchermodus `CheckSlideshowStatus()`.
4. `CheckSlideshowStatus()` erreicht bei aktivierten Diensten und Bildmodus `UpdateCurrentWallpaperDisplay()`.
5. Ist ein tatsächlich vorhandenes Hintergrundbild bekannt, ruft diese Methode `statistics.RecordView(path)` auf. Der neue Speicherzustand kennt den alten `LastCountedWallpaperPath` noch nicht. `RecordView()` zählt das Bild und ruft unmittelbar `Save()` auf.
6. `StatisticsStorage.Save()` ersetzt die Hauptdatei mit dem neuen, bislang ungeladenen Zustand. Die bisherige Hauptdatei wird zunächst `.bak`.
7. Das später ausgeführte `statistics.Load()` liest erfolgreich diese **bereits ersetzte Hauptdatei**. Es kommt weder zu einem JSON-Fehler noch zu einem Backup-Fallback.
8. Die nächste Speicherung rotiert den neuen Zustand nach `.bak`. Auch das reguläre Beenden speichert. Danach kann die unmittelbar vorherige Historie aus beiden laufenden Dateien verschwunden sein.

Die UI-Variable `loading` schützt diesen Zählpfad nicht; `WallpaperStatistics` besitzt keinen Ladezustand, der frühe Speicherung verhindert. Es genügt ein einziger Thread. Das ist eine deterministische Initialisierungsverletzung, keine nachgewiesene Thread-Race.

Dieser Ablauf erklärt die beobachteten neuen Tracking-Zeitpunkte, den Verlust der alten Identität, die neuen tatsächlich angezeigten Bilder und die Verdrängung des alten Backups gemeinsam. Die Datenänderung allein war nicht Grundlage der Diagnose: Quellpfad, Binär-Aufrufreihenfolge und isolierte Ausführung der tatsächlichen Statistikklassen bestätigen den Mechanismus. Ein produktiver Methoden-Trace wurde nicht nachträglich erfunden.

## 2. Belege und Schutz

Originale ausschließlich gelesen; Statistik-, Konfigurations- und Logbelege separat privat kopiert und anhand der Bytes beziehungsweise SHA-256 verifiziert. Private Manifeste enthalten Herkunft, Hashes und vorhandene Dateizeitangaben. Keine echten Pfade, Bildidentitäten, Registry-Rohwerte, Token oder Freigabedateien in diesen Bericht übernommen.

Ausgewertet wurden insbesondere die vollständige ruhende Sicherung unmittelbar vor 07C.2C, die während des Betriebs gesicherten Haupt-/Backupdateien, der Zustand nach regulärem Tray-Beenden, Logs, native Registry-Rohwerte, technische Übergangsbelege und frühere private Sicherungen. Die historische Dateisuche fand 70 gleichnamige Dateien: **48 echte Wallpaper-Statistikbelege mit 20 unterschiedlichen Dateiinhalten**, daneben 22 themenfremde Marketing-Medienstatistiken, die aus der Bewertung ausgeschlossen wurden.

Die sechs unmittelbaren Vorher-/Während-/Nachher-Dateien wurden zusätzlich mit dem tatsächlichen aktuellen `StatisticsStorage.Load(path)` auf privaten Arbeitskopien geladen: alle erfolgreich, **keine Warnungen**. Keine stillen JSON-Reparaturen waren für diese Dateien erforderlich.

Schlusskontrolle: alle **28 zuvor offenen Dateien** per Hash unverändert; **133 native Werte** einschließlich Typ und Rohbytes unverändert gegenüber dem gesicherten Zustand nach Beenden; **347 Launcher-Dateien** einschließlich vollständiger Dateiliste und Hashes unverändert. Produktive Statistik-Hauptdatei und Backup bytegleich mit den Nachher-Belegen. Kein produktiver WallpaperControl-Prozess. Index leer; kein Commit.

## 3. Tatsächlicher Datenvergleich und Chronologie

Die folgenden Bezeichnungen A bis I sind ausschließlich lokale Berichtskürzel; keine veröffentlichten Benutzeridentitäten.

| Gesicherter Zeitpunkt/Zustand | Hauptdatei | Backup | Historische Zeitpunkte |
| --- | --- | --- | --- |
| Ruhend vor letztem Start | A: 1 Aufruf, ein Tageswert, Wiederholung 0/0 | derselbe vollständige Zustand | Beginn 06.12.2026, 20:22:19; drei verschiedene Teilsekundenwerte |
| Während des neuen Laufs | B und C: je 1 Aufruf | B: 1 Aufruf | Beginn 07.12.2026, 16:42:33; neue Teilsekundenwerte |
| Nach regulärem Beenden | B bis I: 8 Bilder, je 1 Aufruf | bytegleich mit Hauptdatei | weiterhin dieselben neuen Startzeitpunkte |

Vorheriger letzter Bildzeitpunkt: 06.12., 20:22:27. Erstes neues Bild: 07.12., 16:42:33.548; zweites: 16:45:02.710. Die folgenden sechs gespeicherten Bildereignisse liegen ungefähr im Fünf-Minuten-Abstand zwischen 16:50 und 17:15. Das sind gespeicherte `LastShown`-Werte, keine unabhängig gemessenen Dateischreibzeiten.

Die vorliegenden Startlogs enthalten dazu `display-path-changed` um 16:42:33.546 und 16:45:02.709. Im gesicherten Startabschnitt finden sich keine tatsächlichen WARN-/ERROR-Einträge. Der Recovery-Metadatenübergang war nach den vorhandenen Belegen bereits um 16:42:29 abgeschlossen. Die Statistikinitialisierung liegt danach. Exakte Zeiten des ersten `Save()` und späteren `Load()` wurden nicht instrumentiert; die Reihenfolge ergibt sich aus dem synchronen Code und der Reproduktion.

Feldweise festgestellt:

- Alle drei bisherigen Tracking-Anfänge wurden ersetzt. Die neuen Werte entsprechen getrennten Feldinitialisierungen, nicht dem expliziten `Reset()`, das allen drei Feldern denselben Zeitwert zuweist.
- A ist weder in der Während- noch in der Nachher-Datei vorhanden, auch nach Windows-Pfadnormalisierung und Groß-/Kleinschreibungsabgleich nicht. Es handelt sich nicht um eine bloße Schreibweisenänderung.
- A enthielt `Views=1`, einen Tageszähler mit Wert 1, einen `LastShown`-Wert und Wiederholungswerte 0/0. Dieser komplette Satz fehlt im aktuellen Profil; er ist in der privaten Vorher-Sicherung vollständig erhalten.
- Vorher verwies `LastCountedWallpaperPath` auf A. Nachher gehört die laufende Sequenz zu anderen Pfaden. Die während des Betriebs gesicherten Datensätze bleiben nach Beenden feldgleich erhalten; weitere Bilddatensätze wurden hinzugefügt.
- Neue Datensätze besitzen jeweils Tageswert 1 am 07.12., Wiederholungswerte 0/0 und die genannten neuen Ereigniszeiten. Es wurden keine neuen künstlichen Statistik-IDs vergeben: Identität ist ausschließlich der Bildpfad.
- Das Während-Backup enthält einen tatsächlich früheren Zwischenzustand **desselben bereits neu initialisierten Laufs**. Das Nachher-Backup ist sogar bytegleich mit der Nachher-Hauptdatei. Keines davon enthält A oder die alten Tracking-Anfänge.

Die gesicherten Rohkonfigurationen bestätigen `VisitorModeActive=0`. Der technische Launcher-Vergleich bestätigt unveränderte Launcher-Nutzdaten und übrige Konfiguration außerhalb der bereits separat dokumentierten regulären Token-/Feed-Aktivität. Es gibt keinen Statistikzugriff in der Recovery-Umstellung, der für den beobachteten Verlust benötigt würde.

## 4. Vollständige Architekturaufnahme

| Bereich | Tatsächlicher Vertrag / relevante Risiken |
| --- | --- |
| Modell | `PersistentStatisticsData`: drei Tracking-Anfänge, letzter gezählter Pfad, Liste mit Pfad/Aufrufen/letzter Anzeige/Tageszählern/Wiederholungsanzahl/-sekunden. |
| Format | JSON mit .NET-Eigenschaftsnamen, ohne Schema-/Versionsfeld, Revision oder Prüfsumme. Unbekannte Eigenschaften werden normalerweise ignoriert. Keine Statistikmigration im Launcher. |
| Profil/Pfad | Fest `%APPDATA%/WallpaperControl/statistics.json`, daneben `.bak`; gemeinsames Benutzerprofil unabhängig vom Kandidatenverzeichnis, Debug/Release oder Launcher-Aktivierungsparameter. Launcher-Lokaldaten sind ein anderer Speicherbereich. |
| Laden | Hauptdatei zuerst, danach Backup. Fehler protokolliert; JSON-beschädigte Dateien werden nach `.corrupt-*` verschoben. Sind beide nicht ladbar/verfügbar, entsteht leerer Zustand. |
| Validierung | Fehlende Tracking-Zeitpunkte werden auf jetzt ergänzt; fehlende Listen/Tageslisten werden leer. `null`-Dokument und `null`-Listenelemente sind Fehler. Keine umfassende fachliche Konsistenz-/Versionsprüfung; `{}` ist akzeptierter leerer Bestand. |
| Übernahme | `WallpaperStatistics.Load()` leert Wörterbücher und lädt gültige Einträge. Leere Pfade/Views <= 0 werden ausgelassen; Tageswerte müssen positiv sein; Wiederholungsdaten werden nur bei positiver Anzahl und Zeit übernommen. Mehrfach vorhandene gleiche Pfade können sich überschreiben. |
| Identität | Pfadschlüssel mit `OrdinalIgnoreCase`, keine Datei-ID oder Inhalts-ID, keine automatische Umbenennungsverfolgung. Pfadwechsel erzeugt eigenen Datensatz; fehlende externe Dateien entfernen beim Laden keine gültigen historischen Zähler. |
| Zählen | Nur gegenüber dem zuletzt gezählten Pfad dedupliziert. Echtes erneutes Anzeigen nach einem anderen Bild zählt erneut. Tagesdatum lokal/invariant `yyyy-MM-dd`; Wiederholungsintervalle aus Uhrzeitdifferenzen. |
| Start | Leeres Objekt mit neuen Zeitpunkten, UI-Initialisierung vor `Load()`; oben bestätigter früher Zähl-/Schreibpfad. Kein Ready-/Load-failed-Schreibschutz. |
| Laufende Speicherung | `RecordView()` speichert sofort. Der UI-Pollpfad kann neue Bilder erkennen; es gibt **keinen separaten periodischen Statistik-Speichertimer**. Poll ohne Bildwechsel löst darüber keinen neuen Statistik-Save aus. |
| Asynchronität | Statistikklasse selbst hat keine Tasks/async-Writer; UI-Thread als Eigentümer vorgesehen. Andere asynchrone Desktopabläufe können UI-Aktualisierung auslösen, der bestätigte Verlust benötigt dies nicht. |
| Schreiben | Temporäre GUID-Datei, Serialisierung, `Flush(true)`, vorherige gültig deserialisierbare Hauptdatei über temporäres Backup nach `.bak`, dann Ersetzen der Hauptdatei. Einzelne Dateischritte; keine atomare gemeinsame Transaktion über Hauptdatei und Backup, keine Statistikrevision/Writer-Sperre. |
| Fehler | `Save()` fängt Fehler ab und warnt; Aufrufer erhält keinen bestätigten Persistenzerfolg. Speicherzustand kann bereits geändert sein. Ein nach Lesefehler erzeugter leerer Zustand kann später einen wieder lesbaren guten Bestand ersetzen. |
| Aufbewahrung | Nur eine rotierende vorherige Datei plus erhaltene `.corrupt-*`; keine belegte weitere Statistik-Aufbewahrungsregel. Ein gültiges JSON ist nicht automatisch ein historisch vollständiger Zustand. |
| Beenden | `MainForm.OnFormClosing()` speichert nach den regulären Beendigungs-/Desktopübergaben erneut. Damit kann `.bak` auch ohne neue Bildzählung zur aktuellen Hauptdatei identisch werden. |
| Explizites Entfernen | `StatisticsForm` mit Bestätigung → Callback `WallpaperStatistics.Remove(path)` → alle Werte dieses Pfads entfernen und speichern. Kein allgemeiner fehlende-Dateien-Bereinigungspfad im Statistikloader. |
| Expliziter Reset | Bestätigter Statistikdialog → `ResetPersistentStatistics()` → `Reset(currentPath)` → Wörterbücher leer, drei identische neue Zeitpunkte, aktuelles Bild als bereits gezählt, Speicherung. Kein entsprechender produktiver Aufruf durch diese Untersuchung. |
| Startschutz | Regulärer Programmeinstieg besitzt `SingleInstanceGuard`. Statistikklassen selbst verhindern einen zweiten unabhängigen, veralteten Writer nicht. Das ist ein zusätzlicher Robustheitsbefund, kein Nachweis mehrerer produktiver Instanzen. |
| Ressourcen/Recovery | Statistik kennt keine Launcher-IDs, Leases oder Recovery-Checkpoints. Allgemeine private Profilsicherungen enthalten die Dateien; der Launcher-Checkpoint ist kein Statistikereignisjournal. |

Geprüfte zentrale Quellen: `StatisticsStorage.cs`, `WallpaperStatistics.cs`, `MainForm.Initialization.cs`, `.Navigation.cs`, `.VisitorUi.cs`, `.VisitorMode.cs`, `.Status.cs`, `.Wallpaper.cs`, `.History.cs`, `.Localization.cs`, `.Settings.cs`, `.SlideshowOptions.cs`, `MainForm.cs`, `StatisticsForm.cs` und `Program.cs`. Repositoryweite Suche nach Statistik-Load/Save/RecordView identifiziert genau diesen zentralen Speicherweg, keinen weiteren unabhängigen produktiven Statistikwriter.

## 5. Historische Einordnung und Binärvergleich

| Stand | Nachweis |
| --- | --- |
| Vor Einführung der Besucheroberfläche | Im Elternstand von `393e716` fehlt deren Initialisierungsaufruf in der Navigation. Kein allgemeiner Beweis, dass jede frühere Version statistisch fehlerfrei war. |
| `393e716`, 08.11.2026 | Einführung der Besucheroberfläche samt frühem `UpdateVisitorUi → CheckSlideshowStatus`, während `statistics.Load()` weiterhin später im Konstruktor liegt. Konkrete Einführung des identifizierten Aufrufpfads. |
| 2.7.0 / Ausgangsstand `5ffe617` | Fehlerpfad im Quellcode, 20 isolierte Charakterisierungsprüfungen. Auch die **installierte 2.7.0-Binärdatei** enthält die betreffende Aufrufkette. |
| Erster dokumentierter C-B01 / `d0ad147` | Gleiche Statistikklassen und Aufrufkette, gleiche isolierte Reproduktion. Private Phase-03-Sicherung: vorher ein anderer Pfad, nach Start zwei neue; neue Tracking-Anfänge am 06.12., 10:57:23.875. Vorherige Haupt-/Backupdatei hatten bereits voneinander abweichende Tracking-Anfänge um 10:07:29 beziehungsweise 10:07:23. Frühere Neuinitialisierung ist sichtbar, ihr damaliger Einzelablauf nicht vollständig protokolliert. |
| Vor vereinfachter Recovery / `b2d8343` | Identischer Statistik-Mechanismus; isoliert reproduziert. |
| `a940e5b` und offener aktueller Worktree | Identische Statistik-Quelldateien gegenüber 2.7.0; je 20 Charakterisierungsprüfungen. Neue Recovery-Basis ist nicht Ursache dieses früher vorhandenen Initialisierungspfads. |

Binärprüfung ausschließlich über PE-/IL-Metadaten, **ohne Anwendungsausführung**: installierte 2.7.0-EXE als Single-file-Bundle gelesen und deren verwaltete Assembly in eine neue private Arbeitsdatei extrahiert; außerdem vorheriger separater Phase-04-Kandidat und vorhandene aktuelle Debug-/Release-Assemblies untersucht. Alle vier zeigen `InitializeMainNavigation` vor Statistik-`Load`, Navigation → Besucherinitialisierung → Besucheraktualisierung → Status → Bildaktualisierung → `RecordView`. Private Hashbelege und Metadatenausgaben vorhanden. Es wurde kein Kandidat gebaut oder produktiv gestartet.

Damit ist der Fehler **unabhängig von Schnellstarter 2.0 bereits in 2.7.0 enthalten**. Häufige Kandidatenneustarts bieten wiederholt Gelegenheit zum Auslösen; eine statistisch gemessene Häufigkeitszunahme wird nicht behauptet. Nicht jeder Start muss ihn auslösen: Besuchermodus, Bildmodus, bekanntes vorhandenes Bild und frühe UI-Aktualisierung bestimmen den Pfad.

## 6. Isolierte Reproduktion und Abgrenzung

Werkzeug: [run.py](../tools/StatisticsAnalysis/run.py). Aufruf im Repository: `python tools/StatisticsAnalysis/run.py`.

Es extrahiert die tatsächlichen Statistikquellen der vier Commits und des Worktrees in jeweils neue private Temp-Verzeichnisse. **Einzige Anpassung der abgeleiteten Statistikquelle:** `StatisticsDirectory` wird auf ein zwingend übergebenes synthetisches Verzeichnis umgelenkt. Statistiklogik bleibt unverändert. Logger ist ein speicherinterner Stub. Es werden weder Programmeinstieg/MainForm noch Registry-, Desktop-, Netzwerk- oder Launcher-Dienste eingebunden. Keine realen Statistikdaten als beschreibbare Fixtures.

Die Reproduktion ist auf den verursachenden synchronen Teilablauf reduziert; sie ist **kein Start der vollständigen WinForms-Anwendung in einem virtuellen Windowsprofil**. Die Verbindung zum regulären Start ist zusätzlich durch Quellen, Konfiguration, IL-Aufrufkette und Originaldifferenzen abgesichert.

**100/100 Charakterisierungsprüfungen**: 20 je Stand. „BUG“-Prüfungen bestehen gerade dann, wenn der schädliche Mechanismus nachweisbar auftritt; dies sind keine grünen Regressionstests einer Fehlerbehebung. Maschinenlesbar: [Ergebnisse](validation/quicklauncher-07c1a/statistics-characterization.json).

Abgedeckt: gültiger Altbestand mit historischen Zeitpunkten/Tages-/Wiederholungswerten, Laden-vor-Zählen einschließlich Save/Exit/Neuladen, Groß-/Kleinschreibungsdeduplizierung, geänderter Pfad, Save-vor-Load, Verdrängung des guten Backups durch zweiten Save, wiederholte frühe Initialisierung, fehlende Datei, beschädigte Hauptdatei mit Backup/Corrupt-Erhalt, fachlich leerer JSON-Zustand, exklusive Lesesperren mit/ohne Backup, Schreibsperre und spätere Wiederholung, zwei interleavte unabhängige Writer, explizites Entfernen und Reset. Versionsvergleich über dieselben Fixtures und identische tatsächliche Statistikquellen.

Kleinster Ablauf:

```text
SaveData(synthetischer Altbestand mit 37 Aufrufen und historischen Zeitpunkten)
new WallpaperStatistics()
RecordView("new.png")  // speichert vor Load, Altbestand zunächst nur noch .bak
Load()                 // liest erfolgreich den neuen statt des historischen Bestands
RecordView("second.png") // rotiert auch den letzten guten .bak-Stand weg
```

Kontrolle mit `Load()` unmittelbar nach Konstruktion erhält den Altbestand beim Zählen, Speichern und erneuten Laden. Dies ist ein isolierter Kontrollablauf, keine implementierte Produktkorrektur. Kein echter paralleler Statistikworker wurde behauptet; kontrolliertes Interleaving zweier Writer zeigt zusätzlich den fehlenden Revisionsschutz. Der bestätigte Startupfehler benötigt keinen solchen zweiten Writer.

## 7. Bestätigt, ausgeschlossen, verbleibende Grenzen

- **Bestätigt:** früher produktiver Zählpfad vor Load; Verlust des vorherigen Speicherzustands; neuer Trackingbeginn aus dem ungeladenen Objekt; Rotation des guten Backups; gleicher Fehler bereits vor Launcher/Recovery-Änderungen.
- **Für die unmittelbar untersuchten gültigen Dateien ausgeschlossen:** notwendiger Deserialisierungsfehler, reine Pfadschreibweisenänderung, automatische Zuordnung des verschwundenen Datensatzes zu einem neuen Namen, notwendige erneute Launcher-Migration oder eine neue Statistik-Schemaänderung.
- **Nicht als aktuelle Ursache belegt:** expliziter Benutzerreset/-löschung, fremder Writer, Dateizugriffsfehler, parallele Instanzen. Sie sind für die reproduzierte Erklärung nicht erforderlich. Ein vollständiger externer Zugriffstrace des vergangenen Starts existiert nicht.
- **Zusätzliche nachgewiesene Risiken:** fehlgeschlagenes Laden kann zu späterem Überschreiben führen; `{}` wird als leerer gültiger Bestand akzeptiert; veraltete unabhängige Writer überschreiben sich. Diese Befunde sind von der bestätigten Startupursache zu unterscheiden.
- **Keine exakte Ereignisrekonstruktion über alle alten Starts:** Snapshots und aggregierte Zähler ersetzen kein vollständiges Ereignisjournal. Keine Behauptung, jeden zwischenzeitlichen Reset oder jede bewusste Benutzerlöschung erkennen zu können.

## 8. Wiederherstellbarkeit und Freigabe

Der unmittelbar vor dem letzten Wechsel gesicherte Zustand A ist vollständig verfügbar. Auch der nach Beenden gesicherte neue Acht-Bilder-Zustand ist vollständig verfügbar. Die laufende `.bak` allein ist kein Rückweg zum Vorherbestand.

Darüber hinaus sind unter anderem ältere gesicherte Stände mit 44 Bildern/48 Aufrufen und 29 Bildern/30 Aufrufen vorhanden. Die 48 echten Belege enthalten zusammen 108 unterschiedliche Pfadidentitäten; diese Zahl ist **kein vollständiger historischer Bestand und keine Anzahl eindeutig zusätzlicher Ereignisse**. Teilweise handelt es sich um identische Kopien, überlappende kumulative Snapshots oder getrennte Trackingepochen.

Eine bytegenaue Rückkehr zu einem einzelnen gesicherten Stand wäre grundsätzlich möglich, verlöre aber die späteren Zählungen. Eine lückenlose Gesamtrekonstruktion seit Beginn ist mit den vorliegenden Aggregaten **nicht bewiesen**: zwischen den Sicherungen und zwischen gelöschten Trackingepochen können Ereignisse fehlen. Eine Addition aller Snapshots würde zahlreiche Aufrufe doppelt zählen. Selbst Maxima pro Bild/Tag beweisen keine korrekte epochenübergreifende Summe. Wiederholungszeiten lassen sich ohne vollständige Ereignisfolge nicht zuverlässig nachberechnen.

Für das unmittelbare disjunkte A-/B–I-Paar wäre eine Vereinigung der vorhandenen Einzelwerte ohne Pfadkollision möglich. Das beweist weder das Fehlen ungesicherter Zwischenereignisse noch die fachliche Zulässigkeit einer Zusammenführung sämtlicher älterer Epochen. Keine Vereinigung, Wiederherstellung oder Reparatur ausgeführt.

Gezielter Korrektur- und getrennt freizugebender Datenreparaturvorschlag: [Reparaturvorschlag](QUICKLAUNCHER_20_STATISTICS_REPAIR_PROPOSAL.md). Bis Umsetzung und Regression bleiben C-B01 und die technische Release-Sperre bestehen. WallpaperControl bleibt produktiv geschlossen; auf ausdrückliche Freigabe warten.
