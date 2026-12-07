# Phase 07C.1B – gezielte Korrektur des Statistikverlusts

Stand: 07.12.2026. **Isolierte Programmkorrektur; keine produktive Aktivierung oder Datenreparatur.** Branch `feature/quicklauncher-20-phase-07`. C-B01 bleibt bis zur persönlichen Bewertung offen. C-H01 und die unterbrochene persönliche Kurzabnahme 07C.2C bleiben offen; Gesamt-NO-GO und Sperre für 07C.1C/07C.3/07D unverändert.

## 1. Gesicherter Ausgangsstand

Alle 34 zuvor offenen Dateien privat nach Pfad und SHA-256 inventarisiert und auf private Pfade, Rohwerte, tatsächliche Benutzeridentitäten und Freigabeinhalte geprüft. Zwei getrennte lokale Commits:

- **930c25a**: 28 Dateien des freigegebenen Recovery-Übergangs 07C.2C einschließlich Tests und technischer Übergabedokumentation. Erfolgreicher produktiver Metadatenübergang und unveränderter Launcher-Bestand dokumentiert, persönliche Restabnahme ausdrücklich offen. Aktive Unterlagen kennzeichnen ältere Vorbereitungsstände als historisch.
- **16c5a00**: sechs Dateien der Ursachenanalyse 07C.1A, Reparaturvorschlag, Diagnosewerkzeug und synthetische Charakterisierung. Der historische Runner ist auf den unveränderten Vor-Korrektur-Stand `930c25a` festgelegt; seine ursprünglichen Fehlernachweise bleiben reproduzierbar.

Keine privaten Statistiken, Sicherungen, Registry-Rohwerte, Token, Aktivierungsdateien oder konkreten Startpfade committed. HEAD ist `16c5a00`; sämtliche neuen 07C.1B-Änderungen bleiben uncommittet und unstaged. Kein Merge/Rebase/Push.

## 2. Tatsächlicher Startpfad

`MainForm.Initialization.cs` lädt die Statistik jetzt **unmittelbar nach ihrer Erzeugung** und vor Anmeldung der UI-Abnehmer, Besucherinitialisierung, Navigation, Timer und allen möglichen Zählaufrufen. Der spätere Load nach `LoadSettings()` entfällt.

Der kritische Ablauf ist nun:

```text
WallpaperStatistics erzeugen (NotLoaded, keine gültigen Tracking-Anfänge)
Load -> bestätigter Zustand oder Schreibsperre
Widget-/Besucherdienste verbinden
InitializeMainNavigation -> InitializeVisitorUi -> UpdateVisitorUi
CheckSlideshowStatus -> UpdateCurrentWallpaperDisplay -> RecordView
weitere normale Initialisierung und späterer Shutdown-Save
```

Die Initialisierung wurde **nicht nur anhand von Quelltextpositionen** bewertet: Der neue Integrationstest konstruiert die tatsächliche `MainForm` mit `servicesEnabled=true`, realem `WallpaperStatistics`, realen Dateien, `saveOverride=null` und aktivem Besucher-/Status-/Zählpfad. Bereits beim ersten Hintergrundbild-Callback muss die Statistik bestätigt geladen sein. Mehrere echte Konstruktor-/Schließzyklen, UI-Polling sowie Dateien und historische Felder werden geprüft.

Eine interne, ausdrücklich validierte Fixture ersetzt ausschließlich fremde Seiteneffekte: native Desktopabfragen, Trayanzeige, Hotkeys und externe Warm-up-Dienste. Sie erfordert einen GUID-Testschlüssel und ein neues temporäres Integrationsverzeichnis; kein produktiver CLI-/Umgebungs-Profilmodus. Der bisherige Navigationstest mit deaktivierten Diensten bleibt erhalten, ist aber **nicht** der Nachweis der Startkorrektur. Keine funktionale Änderung der Besucheroberfläche.

## 3. Lade- und Schreibvertrag

| Letztes Ladeergebnis | Bedeutung | Erlaubte Persistenz |
| --- | --- | --- |
| `NotLoaded` | Noch kein bestätigter Load | Gesperrt |
| `Primary` | Hauptdatei vollständig gültig übernommen | Mit beobachtetem Dateihash |
| `Backup` | Gültiges Backup übernommen; Hauptdatei nachweislich fehlend oder ihr vollständiger Inhalt bekannt | Mit entsprechendem Hauptdatei-Token; beschädigte Hauptdatei nie als gutes Backup rotieren |
| `FirstProfile` | Beide Dateien tatsächlich fehlend, erreichbares übergeordnetes Verzeichnis geprüft, keine erhaltenen Schadensbelege | Initiale vollständige Datei zulässig |
| `Unavailable` | Beschädigte, unvollständige, unbekannte oder nicht zuverlässig lesbare Daten | Gesperrt |

Ein lesbares Backup bei **nicht zuverlässig lesbarer Hauptdatei** verleiht keinen angenommenen Missing-File-Token: zunächst `Unavailable`, expliziter erfolgreicher neuer Load erforderlich. Der Ladezustand beschreibt die Herkunft des letzten Loads; eine erfolgreiche Speicherung ändert zusätzlich das erwartete Dateihash-Token und `LastSaveSucceeded`.

`RecordView`, `Remove` und `Reset` ändern im gesperrten Zustand weder Zähler noch Dateien. Frühe Zählaufrufe werden nicht gesammelt oder später nachgetragen. `Save()` liefert beobachtbar `false`; regulärer Shutdown benutzt denselben Schutz. Gültige bestehende Daten werden nur vollständig übernommen, ohne stille Filterung gültiger Teilwerte aus einem ansonsten unzuverlässigen Dokument.

Schreibfehler sind über Rückgabewert, `LastSaveSucceeded`, Log und Fehlerereignis beobachtbar. Eine fehlgeschlagene Speicherung behält den aus bestätigten Daten abgeleiteten ausstehenden Speicherzustand für einen erneuten Save-Versuch. Nach veraltetem Token ist ein erfolgreicher neuer Load erforderlich; es gibt kein automatisches Zusammenführen. Unbestätigte frühe Zählungen werden auch dabei nicht nachgespielt.

Ein Dirty-Merkmal verhindert unveränderte Saves und insbesondere identische Backuprotation beim Beenden. Ein echtes Erstprofil persistiert seine vollständigen anfänglichen Tracking-Zeitpunkte einmal, auch wenn noch kein Bild gezählt wurde. Ein korrektes vollständiges Dokument mit leerer Bildliste ist ein vorhandenes gültiges Dokument; `{}` oder fehlende Pflichtfelder sind **kein Erstprofil**.

## 4. Loader, Sicherungen und Fehleranzeige

- Direkte Leseversuche unterscheiden `FileNotFound`/`DirectoryNotFound` von Zugriffs-/IO-Fehlern. Erstprofilprüfung verifiziert den erreichbaren Verzeichnisvorfahren; `File.Exists`/`Directory.Exists` allein gelten nicht als Fehlensnachweis.
- JSON-Pflichtfelder, doppelte/unbekannte Eigenschaften, unvollständige Datensätze, doppelte Pfadidentitäten, ungültige Datums-/Tageswerte, nicht positive Aufrufwerte und widersprüchliche Wiederholungsdaten werden abgewiesen. Keine automatische Normalisierung oder Statistikmigration.
- UTF-8 und die bisher lesbaren UTF-8-/UTF-16-/UTF-32-BOM-Varianten bleiben unterstützt. Ungültige Kodierung wird abgewiesen statt Zeichen innerhalb einer Pfadidentität still zu ersetzen.
- Beschädigte Originale bleiben am Ort erhalten. Eine zusätzliche verifizierbare `.corrupt-<UTC-Zeit>-<Hash>`-Kopie bewahrt die Rohbytes; Wiederholungen erzeugen nicht endlos identische Belege. Auch vor Überschreiben einer beschädigten bisherigen Backupdatei wird deren Beleg erhalten. Keine Bereinigung dieser Belege.
- Der Writer verwendet weiter GUID-Tempdatei, vollständige Serialisierung, `Flush(true)`, separat gestagtes Backup und Ersetzen der Hauptdatei. Nur ein vollständig validierter vorheriger Hauptbestand darf das bisherige gute Backup ersetzen. Bei Backup-Fallback bleibt dessen gültiger Inhalt bei der ersten neuen Speicherung erhalten.
- `Save()` prüft unter einer prozesslokalen Schreibsperre den beim Laden beziehungsweise letzten Save bestätigten SHA-256-Hash der Hauptdatei. Unabhängige veraltete Speicherzustände werden vor Rotation oder Ersetzen abgewiesen. Ein ungeladener Anfangszustand erreicht diesen Writer nicht.
- Bei unzuverlässigem Load erscheint über den bestehenden MessageBox-/Lokalisierungspfad eine verständliche Warnung; das Statistikdashboard wird nicht als nutzbarer leerer Bestand angeboten. Andere Funktionen bleiben verfügbar. Bei Backup-Nutzung informiert eine eigene kurze Meldung über die Herkunft und möglicherweise fehlende jüngere Zählungen. Keine neuen Assistenten.
- Laufende Schreibfehler werden ebenfalls einmal je Fenster gemeldet. Auch der Schließpfad wertet den Save-Erfolg aus. Alle neuen Meldungen liegen in Deutsch, Englisch, Französisch, Spanisch und Japanisch vor.

Das JSON-Datenmodell, Pfadvergleich `OrdinalIgnoreCase`, historische Tracking-Anfänge, Aufrufe, Tageswerte, `LastShown`, `LastCountedWallpaperPath`, Wiederholungsanzahl/-zeiten und bewusste Benutzeroperationen bleiben erhalten. Fehlende Bilddateien führen beim Laden nicht zum Entfernen ihrer Historie. Keine neuen IDs, Umbenennungszuordnung oder automatische Rekonstruktion.

## 5. Prüfungen und Builds

Die endgültige maschinenlesbare Auswertung liegt unter [Prüfergebnisse](validation/quicklauncher-07c1b/check-summary.json). Private Vollausgaben und Hashbelege bleiben außerhalb Git. Die untenstehenden Zahlen zählen erfolgreiche Assertions, keine unabhängigen Produktanforderungen oder persönlichen Abnahmen.

| Prüfgruppe | Debug | Release |
| --- | ---: | ---: |
| Neue Statistik-/aktive MainForm-Start-/Shutdown-/Dialogprüfungen einschließlich bestehender Statistik- und Storageprüfungen | 153 | 153 |
| Tatsächliche 2.7.0-Speicherimplementierung, synthetischer Versions-Roundtrip | 5 | 5 |
| Bestehende WallpaperInfo-/Statistikverbraucher | 140 | 140 |
| Bestehende Video-/Audio-/Präsentations-/Ressourcenprüfungen | 402 | – |
| Bestehende Besucher-/Playback-/MainForm-/Status-/Layout-/Widgetprüfungen | 2797 | – |
| Lokalisierung einschließlich tatsächlichem Debug-Startaudit | 12 | 12 |
| Regulärer Launcher-Start einschließlich separatem Prozess | 52 | 52 |
| Neue Recovery-Basis/Checkpoints | 109 | 109 |
| Recovery-Fortführung | 8 | 8 |
| Checkpoint-UI | 15 | 15 |
| Kontrollierter Recovery-Übergang einschließlich isolierter Unterbrechungen | 31 | 31 |

**Alle 20 aufgeführten Gruppen erfolgreich: insgesamt 4.249 Assertions (Debug 3.724, Release 525).** Debug- und Release-Builds des normalen Produkts und Testprojekts: jeweils **0 Fehler / 0 Warnungen**. Keine Versionserhöhung, kein Marketing-Build und kein produktiver Kandidatenstart.

Die neue Prüfgruppe umfasst insbesondere alle Felder eines historischen Mehrbildbestands, bereits gezähltes/anderes/neues Bild, Tages-/Wiederholungsfortführung, Neustartzyklen, frühe blockierte Aufrufe, Erstprofil, beschädigte/unlesbare Haupt- und Backupdateien, fehlende/ungültige/doppelte Modellfelder, defekte Kodierung, Lese-/Schreibsperren, Wiederholung, gute Backups, fehlende externe Bilder, tatsächliches UI-Polling, deterministisches Interleaving unabhängiger Writer auf verschiedenen Threads sowie echte Entfernen-/Reset-Dialogpfade mit Bestätigen und Abbrechen.

Der 2.7.0-Nachweis benutzt die unveränderte privat extrahierte installierte verwaltete Assembly. Ausschließlich ihre tatsächlichen **expliziten Datei-Methoden** schreiben/lesen synthetische Fixtures; kein alter Programmeinstieg, Profil oder Anwendungsstart. Neue und alte Leser verstehen dasselbe JSON; unveränderte Altdateien bleiben beim sauberen Beenden bytegleich.

Historische Charakterisierung aus 07C.1A bleibt unverändert als Fehlernachweis erhalten. Neue Regressionen erwarten Datenerhalt. Bestehende Assertions wurden nicht entfernt oder gelockert: unvollständige alte Test-Seedmodelle erhalten explizite historische Metadaten; die frühere stille Filter-/Leerfallback-Erwartung ist durch strengere vollständige Ablehnung mit nachgewiesenem Rohdatenerhalt ersetzt. Die bestehenden Storageprüfungen wurden in eine eigene weiterhin im Standardlauf aufgerufene Gruppe ausgelagert, damit sie auch fokussiert ausführbar sind.

Zwei erste Teilaufrufe über `dotnet …dll` scheiterten an älteren Selbststarttests, die `Environment.ProcessPath` verwenden. Korrektur des **Testaufrufs zum Test-Apphost**, keine Abschwächung: vollständiger Besucher- und separater regulärer Starttest anschließend erfolgreich. Testprozesse/ihre Kinder teilen ausschließlich einen eigenen prozesslokal umgebundenen HKCU-Testzweig; Logs und sämtliche Dateifixtures sind isoliert. Keine produktiven Registry-/Statistik-/Datei-/Log-/Netzwerkzugriffe aus den Fixtures.

Native OLE-Automationsgrenze nicht erneut untersucht; kein VM-Neustart und keine Aussage zu physischer Stromausfallsicherheit. Keine vollständige Wiederholung aller seit Phase 00 existierenden Tests behauptet.

## 6. Schutz des Produktivbestands

Unabhängiger rein lesender Vergleich gegen den Ausgangsbestand dieses Auftrags und die ruhenden Nachher-Belege aus 07C.2C:

- **15.610 Dateien** aus Local-/Roaming-Anwendungsbestand einschließlich installierter EXE: vollständige Dateiliste, Länge und SHA-256 unverändert.
- **133 native Werte** in den fünf gesicherten Anwendungsschlüsseln: Namen, Datentyp und Rohbytes unverändert.
- Produktive Statistik-Hauptdatei und `.bak` weiterhin exakt die gesicherten Nachher-Dateien. Keine Wiederherstellung älterer Epochen, keine Zusammenführung, kein Reset und keine reale Zählung durch den Agenten.
- Launcher-Rohwerte, neue Recovery-Basis, Ressourcen und Rückkehrpunkte durch vollständige Datei-/Rohwertgleichheit erhalten. Keine Änderung der Recovery-Implementierung in 07C.1B.
- Erfasste **44 Autostartwerte** und **3 Startup-Dateien** unverändert; keine WallpaperControl-Aufgabe vorhanden. Installierte EXE unverändert, Version weiterhin 2.7.0.0.
- **0 produktive WallpaperControl-Prozesse**. Es liefen ausschließlich isolierte Test-Apphosts und deren synthetische Hilfsprozesse.

Öffentlicher Nachweis nur mit aggregierten Ergebnissen: [Bestandsschutz](validation/quicklauncher-07c1b/productive-protection.json). Keine Rohwerte, Bildidentitäten oder privaten Belegpfade veröffentlicht. Historische private Originalbelege ausschließlich gelesen; keine produktive Sicherung verändert.

## 7. Verbleibende Risiken und technische Bewertung

Die bestätigte C-B01-Ursache und die zusätzlichen Ladefehler→Leerzustand→Überschreiben-Pfade sind gezielt technisch abgesichert. Fachlich leere/unvollständige Dokumente werden nicht als Erstprofil übernommen. Unabhängige veraltete In-Prozess-Writer werden abgewiesen.

Der Hashvergleich ist **keine allgemeine Mehrprozess-Datenbanktransaktion**: Die reguläre Anwendung bleibt an ihren vorhandenen `SingleInstanceGuard` und UI-Thread-Vertrag gebunden. Ein unkoordinierter fremder Prozess oder manueller Datei-Editor während des kurzen Vergleich-/Ersetzungsfensters ist kein unterstützter Parallelwriter. Innerhalb des bestehenden Produktvertrags entsteht daraus kein zusätzlicher neu eingeführter Release-Blocker; für allgemeine Mehrprozessnutzung wäre ein gesonderter Vertrag nötig. Keine neue Datenbank-/Journalarchitektur eingeführt.

Haupt-/Backupdatei sind weiterhin einzelne Dateischritte, keine gemeinsame physische Stromausfalltransaktion. Nach IO-Fehler können jüngere Zählungen im Speicher ausstehen; eine Warnung meldet den fehlenden Persistenzerfolg. Keine automatische Zusammenführung nach Konflikten. Strikte Ablehnung unvollständiger/unbekannter Daten kann eine spätere gesonderte Diagnose erfordern; sie soll Daten schützen, nicht automatisch reparieren.

Die Programmkorrektur stellt **keine bereits verlorene Historie wieder her**. Möglichkeiten, Lücken und Mehrdeutigkeiten einer späteren Datenreparatur bleiben wie in 07C.1A dokumentiert. Keine 07C.1C-Arbeit.

**C-B01 technisch positiv bewertet, aber noch nicht geschlossen.** Persönlicher Nachweis am später ausdrücklich freigegebenen Start steht aus. C-H01 und persönliche Recovery-Kurzabnahme bleiben offen. [Kompakte kombinierte spätere Checkliste](QUICKLAUNCHER_20_PHASE_07C1B_MANUAL_ACCEPTANCE.md). Keine produktive Aktivierung, Installation, Autostartänderung, Ressourcenbereinigung oder Folgephase. Neue Änderungen uncommittet/unstaged auf `feature/quicklauncher-20-phase-07`; zur ausdrücklichen Freigabe anhalten.
