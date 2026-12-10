# WallpaperControl 2.8.1 – Release-Prüfung und Veröffentlichung

Stand: 10.12.2026. Ausdrücklicher Auftrag zur Vorbereitung und anschließenden
GitHub-Veröffentlichung; keine Websiteänderung oder produktive Installation.

## Umfang und Quellstand

Ausgangspunkt ist master `a6c304b054f2d438cf71130e68105fca6cca03fd` nach
Git-Abschluss der persönlich akzeptierten Mini-Animationen. Version und
Dateiversion waren bereits 2.8.1 / 2.8.1.0; keine weitere Versionsanhebung.
Vorbereitungsbranch `release/2.8.1`, reguläre Integration nach master.

Enthalten: Power-Widget samt Tooltip-/Darstellungskorrekturen, Windows-
Sitzungsende-Korrektur, animierte/serialisierte Ordner-Minis mit Fokuskorrektur
und vollständige Aktualisierung der fünf READMEs. Changelog und neue EN/DE-
Release-Notes benennen den aktuellen Umfang und die verbleibenden Grenzen.
Android bleibt 1.1.7; die vorhandene öffentliche APK wird nur verlinkt.

Anwendungscode und Persistenzschema werden für die Release-Vorbereitung nicht
weiter geändert. Der Installer-Builder setzt den normalen Produktmodus explizit
und kann mit `-KeepPublish` seine exakte Nutzlast für isolierte Prüfungen behalten.
Ohne den Schalter bleibt die bisherige Bereinigung aktiv. Der Versionsprüfer
prüft jetzt das aktuelle 2.8.1-Projekt; alle synthetischen Ablehnungsfälle bleiben.

## Ausgeführte gezielte Prüfungen

Privater Release-Build des Regressionsexecutables und der Anwendung:
**0 Fehler, 0 Warnungen**. UI-Gruppen sequenziell, eigene Profile/Dateien/Logs;
Systemaktionen simuliert. Aufruf über den erzeugten Test-Apphost.

| Prüfgruppe | Erfolgreiche Prüfungen |
|---|---:|
| Ordner/Minis, Animationen, Wechsel und Fokus | 329 |
| Dialoghierarchie und native Dialoge | 275 |
| Windows-Sitzungsende, mit isoliertem Profil | 66 |
| Power-Widget mit simuliertem Systemdienst | 181 |
| Lokalisierung aller fünf Sprachen | 12 |
| Statistik-/Start-Sicherheit | 153 |
| Launcher-Produktionshost mit isoliertem Profil | 46 |
| Besucher-Handoff, synthetisch | 29 |
| Besuchermodus-Widget | 82 |
| Summe Produktprüfungen | 1173 |
| Zusätzliche Release-Versionsprüfungen | 16 |

Die Animation-/Fokusprüfungen umfassen ein tatsächlich aktives synthetisches
Hauptfenster, verschachtelte Ebenen, sequenzielle Ordnerwechsel, schnelle Auswahl,
Esc/Außenklick und bewusste Fokuswechsel. Power-Widget und Animationen wurden
persönlich akzeptiert. Daraus wird keine zusätzliche reale Windows-Neustartabnahme
abgeleitet. Keine vollständige Default-Suite, universelle Hardware-/DPI-Abdeckung
oder physische Stromausfallsicherheit behauptet.

## Dokumentations- und Datenschutzprüfung

Alle fünf READMEs enthalten dieselben 42 expliziten Anker und gleichwertige
neue Power-, Animations-, Sitzungsende- und Datenschutzhinweise. Sprachwechsel,
relative Dateiziele, Abschnittsanker und Codeblöcke sind geprüft. Aktuelle Windows-
Downloadziele weisen auf 2.8.1; Android weiterhin auf die bestehende APK 1.1.7.
Vor Veröffentlichung werden Paketziele gegen die tatsächlichen Artefaktnamen,
danach gegen öffentliche HTTP-Antworten geprüft. Der Installer ist unsigniert;
SHA-256 wird nicht als Herausgebersignatur dargestellt.

Keine privaten Rohbelege, Benutzerkonfigurationen, Sicherungen, Aktivierungsdateien
oder Zugangsdaten gehören in Git oder Release-Assets. Private Bau-/Prüfpfade
bleiben außerhalb des Repositorys. Historische Berichte bleiben historische Belege.

## Paket- und Veröffentlichungsverfahren

Nach Commit wird aus einem sauberen Git-Archiv genau dieses Quellcommits gebaut:
normaler self-contained Windows-x64-Single-File-Publish, deaktivierte Debugsymbole,
abgebildeter Quellpfad, explizite SourceRevision. Der bestehende Inno-Installer
behält seine stabile Identität und unveränderte per-user Installationsverträge.
Die vier externen Video-DLLs werden gegen das vorhandene Runtime-Manifest geprüft.

Die exakte behaltene Nutzlast dient der isolierten Installerprüfung mit eigener
AppId, eigenem Testschlüssel und privatem Installationsverzeichnis. Kein Produktstart.
Installerhash, Nutzlasthashes, Versionsdaten, Lizenz-/Runtime-Unterlagen und private
Pfadangaben werden vor Upload geprüft. Öffentliche Dateien: Installer,
Einzelprüfsumme, Installer-Manifest, RELEASE-MANIFEST.json und SHA256SUMS.txt.

Ein neuer annotierter Tag v2.8.1 wird erst nach erfolgreichen Paketprüfungen auf
den unveränderten Buildcommit gesetzt. Regulärer master-/Tag-Push, vollständiger
GitHub-Release-Entwurf mit Assets, anschließend Veröffentlichung als stabiler Release.
Danach unabhängiger anonymer Download und Byte-/Größenvergleich aller fünf Assets
sowie Kontrolle von API, Remote-master, Tagziel und README-Verweisen.

**Stand dieses Quellsnapshots:** Produkt-/Versions-/Dokumentationsprüfungen oben
ausgeführt; endgültige Paket-/Installer- und Veröffentlichungsprüfung folgt aus
diesem Commit. Deren tatsächliche Ergebnisse werden anschließend hier in einem
reinen Dokumentationscommit ergänzt; das ursprüngliche Tag-/Buildziel wird nicht
nachträglich verschoben. Exakte externe Hashes stehen im öffentlichen Manifest.

## Produktivschutz und Grenzen

Keine reale Windows-Energie-/Sitzungsaktion, produktive Installation/Deinstallation,
kein Agenten-Start/Stop der Anwendung, keine Autostartänderung, Ressourcenbereinigung,
Remigration oder Statistikreparatur. Website und Deployment sind ausgeschlossen.
v2.8.0 und seine veröffentlichten Originalassets bleiben unverändert.

Ein vollständiger finaler Produktstart unter einem anderen Windows-Benutzerdesktop,
ein realer Neustart-/Stromausfalltest und eine neue vollständige Hardware-/DPI-Abnahme
sind nicht Teil dieses Nachweises. Historisch verlorene Statistiken werden nicht
rekonstruiert. Downgrades können neuere Einstellungen verlieren. Frühere akzeptierte
OLE-Automationsgrenzen bleiben vom persönlich erfolgreichen Drag & Drop getrennt.
