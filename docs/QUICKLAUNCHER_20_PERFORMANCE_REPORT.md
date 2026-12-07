# Schnellstarter 2.0 – Performance- und Ressourcenbericht 07C

Messung 06.12.2026 auf Windows 10.0.26300, .NET 10.0.15, x64, 28 logische Prozessoren. Gleiche lokale Maschine, synthetische, zufällig isolierte Registry-/Dateiprofile; keine realen Programmstarts, Netzabfragen oder Produktionsänderungen durch Benchmarks. Rohwerte: [measurements.json](validation/quicklauncher-07c/measurements.json). Reproduktion: `dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-07c-checks`.

## Methode

Je nach Zeile drei oder fünf Wiederholungen, Mini-Öffnen 20 Wiederholungen; alle Einzelwerte, Median und Maximum gespeichert. Erster Lauf einschließlich möglicher JIT-/Cache-Aufwärmung, keine erfundenen Perzentile aus kleinen Stichproben. Kein verbindlicher neuer Grenzwert. Größen 20/100/500/1.000 sind Einzelstarter; Mehrwidget-Szenario: 20 Widgets, 401 Einzelstarter und zehn verschachtelte Ordner. Separate Folge mit 1.000 unabhängigen Aufträgen benutzt ausschließlich sofort abgeschlossene Testadapter.

„RegularStartupValidation“ prüft den realen profilgebundenen Startvalidator. „RegularContextInitialization“ erstellt/initialisiert/stoppt einen normalen Fixture-Kontext. Es ist **keine gemessene End-to-End-Zeit der realen F5-/Explorer-Anwendung**. „MoveWithBackup“ ist ein vollständiger zentraler Persistenzcommit; „DeepCopyNewIds“ misst den Modellteil, keinen vollständigen persistenten Copy-Commit. Die funktionalen atomaren Copy-/Move-Pfade werden zusätzlich von Phase-06-/Persistenztests abgedeckt. Kein seriöser Geschwindigkeitsvergleich mit dem alten flachen 2.7.0-System: andere Funktionen, andere Herkunft und Protokolle; historische Berichte enthalten keinen vergleichbaren Warm-/Cold-Datensatz. Für die Ergebnisablage liegt stattdessen ein reproduzierbarer Vorher-fehlgeschlagen/Nachher-erfolgreich-Nachweis vor.

| Messung | Größe | Wiederholungen | Median ms | Maximum ms |
|---|---:|---:|---:|---:|
| DocumentDecode | 20 | 5 | 0.559 | 0.676 |
| RegularStartupValidation | 20 | 5 | 10.125 | 13.663 |
| RegularContextInitialization | 20 | 3 | 78.646 | 78.960 |
| CommitWithBackup | 20 | 3 | 61.990 | 74.571 |
| RecoveryDiagnosis | 20 | 3 | 52.789 | 58.638 |
| DeepCopyNewIds | 20 | 5 | 1.402 | 1.993 |
| MoveWithBackup | 20 | 3 | 98.190 | 139.520 |
| DocumentDecode | 100 | 5 | 1.751 | 1.933 |
| RegularStartupValidation | 100 | 5 | 17.734 | 23.518 |
| RegularContextInitialization | 100 | 3 | 109.800 | 111.856 |
| CommitWithBackup | 100 | 3 | 88.674 | 103.749 |
| RecoveryDiagnosis | 100 | 3 | 72.847 | 92.270 |
| DeepCopyNewIds | 100 | 5 | 2.464 | 2.486 |
| MoveWithBackup | 100 | 3 | 134.980 | 160.715 |
| DocumentDecode | 500 | 5 | 6.271 | 6.544 |
| RegularStartupValidation | 500 | 5 | 49.840 | 56.063 |
| RegularContextInitialization | 500 | 3 | 298.696 | 319.524 |
| CommitWithBackup | 500 | 3 | 314.517 | 345.337 |
| RecoveryDiagnosis | 500 | 3 | 196.491 | 222.226 |
| DeepCopyNewIds | 500 | 5 | 6.490 | 13.855 |
| MoveWithBackup | 500 | 3 | 311.067 | 314.567 |
| DocumentDecode | 1000 | 5 | 2.667 | 4.009 |
| RegularStartupValidation | 1000 | 5 | 51.325 | 59.423 |
| RegularContextInitialization | 1000 | 3 | 266.364 | 268.384 |
| CommitWithBackup | 1000 | 3 | 292.995 | 333.207 |
| RecoveryDiagnosis | 1000 | 3 | 249.403 | 268.007 |
| DeepCopyNewIds | 1000 | 5 | 7.168 | 18.225 |
| MoveWithBackup | 1000 | 3 | 463.049 | 490.968 |
| TwentyWidgetTenLevelStartup | 401 | 3 | 24.605 | 31.961 |
| TwentyWidgetHistoryDiagnosis | 401 | 3 | 41.226 | 41.334 |
| TwentyWidgetNativeWindows | 401 | 3 | 348.627 | 375.361 |
| ThousandJobAdapterRun | 1000 | 3 | 17.170 | 21.491 |
| MiniOpenClose | 1 | 20 | 15.813 | 22.295 |
| HistoryDiagnosis | 1 | 3 | 5.787 | 5.966 |
| HistoryDiagnosis | 9 | 3 | 115.898 | 135.682 |
| HistoryDiagnosis | 17 | 3 | 334.549 | 369.473 |
| HistoryDiagnosis | 25 | 3 | 681.220 | 699.567 |

## Archivhistorie: nachgewiesenes Langzeitrisiko

Synthetischer Stresstest mit bewusst verkleinertem aktivem Segmentbudget **2**, nicht dem Produktionsbudget 4096. Dadurch entstehen mit nur 25 Transaktionen zwölf Archive. Kein Rückschluss „25 produktive Änderungen brauchen diese Zeit“. Die tatsächliche 4096/4097-Grenze wurde separat mit 8192 echten Journaldateien erneut erfolgreich getestet.

| Transaktionen | Dateien einschließlich Schutzkopien | Bytes | Commit inkl. Rotation ms (ein Einzelwert) | Diagnosemedian ms |
|---:|---:|---:|---:|---:|
| 1 | 7 | 3171 | 14.986 | 5.787 |
| 9 | 173 | 104723 | 372.016 | 115.898 |
| 17 | 515 | 328091 | 971.652 | 334.549 |
| 25 | 1000 | 660566 | 1891.100 | 681.220 |


Quellcodebezug: `LauncherRecoverySafety.Capture` kopiert das gesamte Launcher-Dateiinventar mit Ausnahme des obersten RecoverySafety-Ordners. Jede weitere Segment-Schutzkopie enthält daher erneut die bereits archivierten Journale. `ReadSeal` validiert die jeweilige Schutzkopie vollständig; `ArchivedSegments` wiederholt dies über die Historie. Das führt zu überlinearem Speicher- und Validierungsaufwand mit wachsender Segmentzahl. Auch Checkpoints behalten vollständige historische Belegbeziehungen. Die gemessene Entwicklung ist mit dieser Struktur vereinbar; eine exakte asymptotische Laufzeitgarantie oder Hochrechnung auf andere Rechner wird nicht behauptet.

**Befund C-H01 (hoch):** Langfristige Fortführung ist technisch fail-closed, aber nicht als dauerhaft ausreichend skalierbar freigegeben. Die Schutzkopie besitzt weiterhin die dokumentierten Grenzen 1 GiB / 200.000 Dateien / 64 MiB je Datei. Gute freie Plattenkapazität allein beseitigt diese Grenzen nicht. Normale Backups unterliegen 20 Paketen / 256 MiB, geschützte und unklare Belege sind ausgenommen. Keine automatische Löschung zur Umgehung, keine neue Widget-/Eintragsgrenze eingeführt. Eine Lösung benötigt eine separat freigegebene Archiv-/Checkpoint-Entscheidung mit vollständigem Schutz- und Kompatibilitätsnachweis; hier kein Umbau.

## Wiederholungs- und Ressourcenprüfung

150 echte Mini-/Ordnereditor-Öffnen-/Schließen-/Abbrechen-Zyklen und 100 Erstellen/Starten/Entfernen-Zyklen mit Fake-Multistart; danach regulärer Kontextstop. GDI-/USER-/Kernelhandles, Threads, privater/verwalteter Speicher und Working Set wurden zu definierten Kontrollpunkten erfasst. GC an Kontrollpunkten dient nur der Unterscheidung erreichbarer Objekte von ungesammeltem Müll, nicht als Produktfunktion.

| Kontrollpunkt | Privat MiB | Verwaltet MiB | GDI | USER | Handles | Threads |
|---:|---:|---:|---:|---:|---:|---:|
| 0 | 55.04 | 5.28 | 32 | 29 | 433 | 22 |
| 25 | 55.56 | 5.31 | 32 | 28 | 436 | 22 |
| 50 | 55.85 | 5.32 | 32 | 28 | 436 | 22 |
| 75 | 59.36 | 5.32 | 32 | 28 | 436 | 22 |
| 100 | 59.36 | 5.33 | 32 | 28 | 436 | 22 |
| 125 | 59.35 | 5.33 | 32 | 28 | 436 | 22 |
| 250 | 56.29 | 5.31 | 32 | 28 | 438 | 20 |
| 251 | 56.25 | 5.23 | 24 | 16 | 430 | 19 |


Kontext-Abonnements offen/geschlossen: **1/0**. Nach Stop **0 Ressourcen-Leases**, **0 verfolgte Tasks**, keine aktiven Startfolgen oder gespeicherten Ergebnisse gelöschter IDs. Die 62 verbleibenden Fixture-Dateien enthalten erwartete Assets/Backup-Retention; anschließend wird ausschließlich das eigene Fixture-Verzeichnis entfernt. Timer gehören den entsorgten Formularen; keine Behauptung, alle systemweiten Timer oder ThreadPool-Threads seien null.

Die belegte Ergebnisablage-Lücke wurde behoben: bisher blieben vergangene Ergebnisse gelöschter Multistarter mit deren Auftragslisten bis zum Kontextende erreichbar. Jetzt wird nur Historie weiterhin bestätigter IDs gehalten; Fertigmeldung nach Löschung kann die Ablage nicht wiederbeleben. Bestehende Tooltips und laufende Snapshot-Folgen bleiben erhalten. Die Größenordnungen der übrigen Messreihe zeigen Aufwärm-/Cache-Effekte, keinen in dieser endlichen Stichprobe nachgewiesenen unbeschränkten GDI-/USER-Zuwachs. Es ist kein mehrtägiger Dauertest und keine Garantie gegen seltene COM-/Treiber-/OS-Lecks. Tombstone-/Generationsdaten des langlebigen Kontextes und nicht globale Bitmap-Caches bleiben als mögliche Langzeitthemen dokumentiert; nicht pauschal umgebaut.
