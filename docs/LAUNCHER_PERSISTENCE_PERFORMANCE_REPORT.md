# Schnellstarter: isolierte Speicher- und Startoptimierung

Stand: 11.12.2026. Ausgangspunkt `ead248772a305ada34dbf1e059a71332a2beabed`, Arbeitsbranch `fix/launcher-persistence-performance`. Umsetzung zur persönlichen F5-Prüfung; uncommittet und unstaged. Keine Veröffentlichung oder Versionsänderung.

## 1. Strukturänderungen: Messverfahren

Alle Messungen verwenden neue synthetische Profile unter dem vorhandenen abgesicherten Test-Präfix: eigener Registry-Schlüssel, eigenes temporäres Ressourcenverzeichnis und isoliertes Anwendungslog. Kein produktiver Start, keine produktiven CRUD-Aktionen und kein Zugriff auf reale Schnellstarter-Daten. Ziele sind ausschließlich `example.invalid` und werden nicht gestartet.

Je Profil: anfangs 40 Einträge mit je 4 KiB synthetischem, nicht als UI-Bild dekodiertem Icon-Payload, insgesamt 160 KiB; 20 bestätigte Warmup-Transaktionen und gefüllter normaler Backup-Pool. Native und migrierte Herkunft werden jeweils in den bestehenden Format-2-Recovery-Betrieb überführt. Gemessen werden die echten sechs Aggregate-Operationen mit bestätigter Speicherung und anschließender Kontextaktualisierung, dreimal je Operation. Es findet kein WinForms-Rendering statt. Der Bestand wächst innerhalb der Messreihe durch die gemessenen Hinzufügeoperationen.

Vorher-Code wurde separat aus den drei unveränderten Backenddateien von HEAD gebaut; die Implementierungsänderungen wurden beim Vergleich erhalten. Anschließend wurden der optimierte Release-Stand sowie Debug gebaut. Alle Profile werden unabhängig auf regulären Neustart und gesunde Recovery-Diagnose geprüft.

### Ergebnisse

Sekunden, Median aus drei Durchläufen je Operation. Vorher ist die erste vollständige Ausgangsmessung; die zusätzliche Kontrollmessung ist unten ausdrücklich aufgeführt.

| Operation | Nativ vorher | Nativ optimiert | Migriert vorher | Migriert optimiert |
| --- | ---: | ---: | ---: | ---: |
| Eintrag hinzufügen | 1,147 | 0,723 | 5,867 | 0,794 |
| Eintrag verschieben | 1,157 | 0,743 | 5,934 | 0,801 |
| Leeren Ordner erstellen | 1,121 | 0,733 | 5,965 | 0,809 |
| Einträge zu Ordner kombinieren | 1,117 | 0,742 | 5,922 | 0,815 |
| Ordner → Schnellstarter | 1,155 | 0,751 | 5,990 | 0,802 |
| Schnellstarter → Ordner | 1,141 | 0,740 | 5,985 | 0,810 |

Median über alle 18 Strukturaktionen je Profil:

| Profil | Vorher, Lauf 1 | Vorher, Kontrolllauf | Optimierter Endstand |
| --- | ---: | ---: | ---: |
| Nativ | 1,144 s | 2,444 s | 0,737 s |
| Migriert | 5,931 s | 12,973 s | 0,803 s |

Die Ausgangsläufe schwanken deutlich: Beim migrierten Kontrolllauf liegen Einzelwerte zwischen 5,69 und 13,15 Sekunden. Hintergrundlast und Dateisystem-/Cache-Effekte wurden nicht kontrolliert; es wird keine bestimmte Ursache dieser Schwankung behauptet. Die vollständigen Rohwerte beider Ausgangsläufe und des Endstands sind beigefügt. Die Zahlen sind keine Zusage für die individuelle produktive Profilgröße oder eine kalte F5-Sitzung.

## 2. Gezielte Änderungen und Schutzverträge

- `LauncherRecoveryBasis`: Eine synchrone Prüfung verwendet dieselbe vollständig geprüfte Herkunft und denselben geprüften aktuellen Checkpoint für die nachfolgenden Teilprüfungen. Beide unabhängigen Checkpoint-Generationen werden weiterhin vollständig geprüft. Bei migrierten Profilen werden bereits vollständig gelesene Sicherungspakete aus der Herkunftsprüfung innerhalb derselben Inspektion für die Katalogprüfung weiterverwendet. Öffentliche Einzelprüfungen bleiben frisch; es gibt keinen Cache über Aktionen oder Schreibgrenzen hinweg. Außerhalb einer unmittelbar folgenden Katalogprüfung werden die Pakete nicht zusätzlich gesammelt.
- `LauncherRecoveryJournal`: Journalpfad und Journalbelege werden innerhalb einer Inspektion aus derselben geprüften Generation abgeleitet. `RequireWritable` verwendet die bereits geprüfte Belegliste für die Budgetentscheidung. Die Grenzen für Anzahl und Bytes sowie die Rotation bleiben unverändert.
- Identische aktive Ressourcenreferenzen werden innerhalb einer Ressourcenprüfung einmal gelesen. Referenz- und Ressourcen-Leases bleiben unverändert.
- `LauncherBackupStore`: Länge und Dateiinhalt einer Backup-Ressource werden über denselben abgesicherten Lesehandle geprüft. Das verbleibende Paketbudget wird vor der Allokation an `Read` übergeben. Vollständige Inhalts-/Hashprüfung und bisherige Größenlimits bleiben erhalten. Unveränderliche Dokument-Header werden pro Routine einmal ausgewertet.

D12-Speicherung, zentrale Writer-Operation, Versions-/Hash-Konfliktprüfung, atomare Strukturtransaktionen, vollständige Backuperstellung, Prüfung vor und nach Veröffentlichung, WriteThrough/Flush, Write-Readback, beide Recovery-Checkpoint-Kopien, profilgebundene Belege, Migrationsoriginale, Ressourcen-Leases und Aufbewahrungsregeln bleiben bestehen. Insbesondere bleiben beide `RequireWritable`-Prüfungen im Writer erhalten. Eine Änderung während des Domain-Callbacks wird vor dem Schreiben erneut erkannt. Kein vorgezogener UI-Erfolg vor bestätigter Speicherung.

## 3. Programmstart: gesonderte Prüfung

`Program.Main` wartet vor der Konstruktion des Hauptfensters auf `CreateRegular` und `InitializeAsync`. Der reguläre Start prüft Herkunft, Recovery und Dokument sowohl über den geschützten Store als auch über das Repository. Die oben umgesetzte Begrenzung verschachtelter Doppelprüfungen beschleunigt deshalb auch diesen vorgeschalteten Startpfad.

Die separate Startmessung verwendet denselben synthetischen Bestand und den regulären Fixture-Start einschließlich Store-Guards, Format-2-Prüfungen und Initialisierung. Je Profil werden drei vollständige Kontexte erstellt und beendet. Dokument und vollständiges Recovery-Inventar müssen nach den wiederholten gesunden Starts byteidentisch sein. Vorbereitung und Initialisierung sind in den JSON-Belegen getrennt ausgewiesen.

| Profil | Release vorher | Release optimiert | Debug optimiert |
| --- | ---: | ---: | ---: |
| Nativ | 0,602 | 0,407 | 0,416 |
| Migriert | 3,482 | 0,491 | 0,507 |

Dies sind wiederholte komponentenbezogene Startmessungen, keine Messung vom F5-Tastendruck bis zum vollständig aufgebauten Windows-Desktop. Debugger-/Symbolinitialisierung, kaltes CLR/JIT-Laden, reale Desktop-Anbindung und externe Widget-Dienste sind nicht enthalten.

### Verzögerung bis zu den Widgets

Nach `MainForm.Shown` initialisiert der Bildbetrieb den persistenten Desktop-Renderer. `PersistentDesktopTransitionManager` wartet dabei ausdrücklich 1.500 ms auf die Komposition. Erst danach startet `WidgetManager.Start`. Diese Reihenfolge verhindert, dass die Wallpaper-Fläche Widgets überdeckt. Wartezeit und Reihenfolge wurden nicht verkürzt oder verändert; eine Verkürzung benötigt einen belastbaren Nachweis der nativen Desktop-Bereitschaft.

Weitere lesend festgestellte Startanteile: Statistikladen vor UI-Aufbau, synchrones Zählen der Hintergrundbilder im gewählten Ordner, Fullscreen-Prüfung und mögliche Pause sowie Wiederherstellung des Video-/Desktop-Hosts. Ihre Kosten hängen von der realen Konfiguration ab und wurden nicht durch produktive Aufrufe gemessen. Keine Statistikschutzprüfung wurde verschoben oder entfernt.

### F5-Diagnose

Rein Debug-bedingte Zeitmarken in `StartupTiming` geben im Visual-Studio-Ausgabefenster Zeilen mit `Startup |` aus:

- `localization-ready`
- `launcher-ready`
- `main-window-constructed`
- `main-window-shown`
- `desktop-preparation-finished`
- `widgets-started`

Jede Zeile enthält die Zeit seit der vorherigen Marke und seit dem Beginn von `Main`. `widgets-started` markiert die Rückkehr aus dem synchronen Widget-Start, nicht den Abschluss aller späteren Netzwerkdatenabrufe. Die Marken enthalten keine Pfade, Ziele oder Inhalte und schreiben keine eigenen Dateien/Profilwerte. Die Aufrufe entfallen durch `Conditional("DEBUG")` aus dem Release-Pfad. Keine neue Startoption und kein produktiver Testmodus.

## 4. Automatisierte Nachweise

Erfolgreiche Release-Prüfgruppen, zusammen **1.143 Assertions**:

| Gruppe | Erfolgreich |
| --- | ---: |
| `--launcher-persistence-optimization-checks` | 24 |
| `--launcher-checkpoint-checks` | 109 |
| `--launcher-checkpoint-continuation-checks` | 8 |
| `--launcher-07-checks` | 89 |
| `--launcher-persistence-checks` | 92 |
| `--launcher-integration-checks` | 92 |
| `--launcher-05-startup-checks` | 52 |
| `--launcher-05-checks` | 371 |
| `--launcher-06-checks` | 306 |

Die 24 neuen Prüfungen decken native und migrierte Profile mit gemeinsamem Icon ab: beschädigtes aktives Checkpoint-Dokument, beschädigte Reserve-Ressource, Backup-Ressource und Backup-Rohwert, Guard, Herkunftsbeleg, Journal und aktives Icon sowie unerwartete Katalogdatei. Nach einem vorherigen Erfolg muss dieselbe Repository-Instanz diese neuen Fehler frisch erkennen und ohne Dokumentänderung anhalten. Zusätzlich: exaktes und um ein Byte überschrittenes Paketbudget sowie Beschädigung innerhalb des Domain-Callbacks zwischen den beiden Writer-Prüfungen.

Bestehende Checkpoint-Prüfungen enthalten wiederholte Rotation mit kleinem Testbudget, große gültige Dokumente, explizite Wiederherstellung und echte isolierte Kindprozess-Unterbrechungen an Veröffentlichungsgrenzen. Kein produktiver Crash-Test und kein neuer Nachweis physischer Stromausfallsicherheit. Der vollständige 4096er-Budget-Langlauf wurde in diesem Auftrag nicht erneut ausgeführt.

Zusätzlich erfolgreich: 82 Assertions je vollständiger Struktur-Messreihe; 50 Assertions je separater Start-Messreihe. Debug: die 24 neuen Schutzprüfungen und 52 regulären Startprüfungen erneut erfolgreich. Bestehende Assertions und Timeouts wurden nicht verändert.

### Offener, unabhängig reproduzierter UI-Befund

`--launcher-04-checks` scheitert im bestehenden `LauncherPhase04UiTests.Jobs`, Zeile 39: Timeout des bestehenden 45-Sekunden-Message-Pumps beim asynchronen Custom-Icon-Import. Derselbe Timeout wurde mit den unveränderten drei Backenddateien von HEAD reproduziert. Die Gruppe wird deshalb ausdrücklich **nicht** als bestanden gewertet. Ursache des Import-Timeouts bleibt separat offen; keine Behauptung, alle UI-Tests oder die vollständige Default-Suite seien erfolgreich. Keine Assertions/Timeouts abgeschwächt und keine Import-Implementierung verändert.

## 5. Builds, Git und Übergabe

Normale Release- und Debug-Builds des Regressionstestprojekts einschließlich der referenzierten Anwendung: jeweils **0 Fehler, 0 Warnungen**. Nach Ergänzung der ausschließlich Debug-bedingten Zeitmarken beide Konfigurationen erneut gebaut; Backend der finalen Messung unverändert. Kein Marketing-Build und kein Start einer normalen EXE gegen das reale Profil.

Branch `fix/launcher-persistence-performance`, Ausgangscommit siehe oben. Änderungen ausschließlich zur Speicheroptimierung, ihren Tests/Messbelegen und zur Debug-Startdiagnose; uncommittet und unstaged. Vom bestehenden Harness erzeugte historische Vergleichsbilder/Messdateien wurden auf ihren ursprünglichen Stand zurückgesetzt. Keine privaten Daten oder Aktivierungsdateien aufgenommen. Kein Merge, Rebase, Push, Tag, Installation, Autostart- oder Versionswechsel. Produktive Anwendung und Bestände unverändert.

Persönlich mit F5 prüfen: Hinzufügen, Verschieben, Ordnerbildung und beide Umwandlungsrichtungen; danach Neustart und Erhalt der Struktur. Für den Programmstart die `Startup |`-Zeilen im VS-Ausgabefenster prüfen. Die persönliche Abnahme steht aus.

## 6. Reproduktion und Messbelege

Nach einem normalen Build des Regressionstestprojekts:

```powershell
WallpaperControl.RegressionTests.exe --launcher-persistence-performance <synthetische-ausgabe.json>
WallpaperControl.RegressionTests.exe --launcher-startup-performance <synthetische-startausgabe.json>
WallpaperControl.RegressionTests.exe --launcher-persistence-optimization-checks
```

Die Fixture-Erstellung und ihre Warmups sind nicht Teil der gemessenen Aktions-/Startzeiten. Einzelbelege enthalten ausschließlich synthetische Kennzahlen:

- [Erste Ausgangsmessung](validation/launcher-persistence-performance/before.json)
- [Kontrollmessung des Originalcodes](validation/launcher-persistence-performance/before-repeat.json)
- [Optimierte Strukturaktionen](validation/launcher-persistence-performance/after-final.json)
- [Start vorher](validation/launcher-persistence-performance/startup-before.json)
- [Start optimiert, Release](validation/launcher-persistence-performance/startup-after.json)
- [Start optimiert, Debug](validation/launcher-persistence-performance/startup-debug.json)

## 7. Persönliche Abnahme und Git-Freigabe

Am 11.12.2026 bestätigt der Benutzer nach F5-Test: deutlich schneller und alles funktioniert. Commit sämtlicher Änderungen, Integration in master, regulärer Push sowie nächstes Release, Aktualisierung aller fünf READMEs und der Produkt-Website ausdrücklich beauftragt. Die früheren Angaben „uncommittet/unstaged“ und „persönliche Abnahme ausstehend“ oben beschreiben den ursprünglichen Übergabestand. Keine zusätzliche Monitor-/DPI-/Hardware-Abnahme daraus ableiten. Der separat auch im Original reproduzierte automatisierte Multistarter-Icon-Import-Timeout bleibt transparent dokumentiert.
