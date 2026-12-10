# WallpaperControl 2.8.1 – Release-Prüfung und Veröffentlichung

**Abgeschlossen:** [WallpaperControl 2.8.1](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.1) als stabiler neuester GitHub-Release veröffentlicht und unabhängig anonym verifiziert. Veröffentlichung laut GitHub: `2026-12-10T09:31:24Z` (UTC).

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

**Historischer Vorbereitungsvermerk im unveränderlichen Buildcommit:** Produkt-/Versions-/Dokumentationsprüfungen oben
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

## Tatsächlicher Abschluss und öffentliche Nachweise

- Unveränderlicher Release-/Buildcommit: **`d6e847f6513f5eb0c547cf69616552fc52057cce`**.
- Annotierter, unsignierter Tag **v2.8.1**, Tagobjekt **`0471f0a4645b7f3d8d6c6760a85e0d2e7c52b254`**.
- Exakte Nutzlast aus dem sauberen Git-Archiv dieses Commits gebaut; Produktversion
  2.8.1, Dateiversion 2.8.1.0, Informationsversion mit demselben Quellcommit.
  Normaler win-x64-Single-File-Modus, .NET enthalten, keine Marketing-Ausgabe,
  keine PDB-Dateien. Die vier festgelegten Video-DLLs sind unverändert.
- **72 Publish-Dateien** vollständig auf Größe/SHA-256 geprüft. Drittanbieter-
  Hinweise, Lizenzen und Video-Corresponding-Source enthalten; die Produkt-LICENSE
  wird zusätzlich durch die unveränderte Setupdefinition installiert und im
  öffentlichen Gesamtmanifest separat ausgewiesen.
- **82 Installerassertions erfolgreich:** isolierte AppId und Testregistrierung,
  Installation/repetierte Installation derselben aktuellen Nutzlast, Payloadhashes,
  Shortcuts, eigener/fehlender/fremder Autostart und Deinstallation. Kein Produktstart.
  Ein erneuter tatsächlicher 2.8.0-Payload-Upgradeversuch wurde hier nicht ausgeführt;
  stabile Installer-Identität und bisherige Upgrade-Nachweise bleiben getrennt.
- Private Release- und Installer-Builds ohne gemeldete Fehler oder Warnungen.
  Zusätzlich 1.173 Produkt- und 16 Versionsprüfungen wie oben dokumentiert.
- Alle fünf Dateien zunächst in einen GitHub-Entwurf hochgeladen und Größe sowie
  GitHub-Digest gegen die lokalen Originale geprüft. Erst danach als regulären
  stabilen Release veröffentlicht und als neuester Release bestätigt.
- **Alle fünf öffentlichen Assets anschließend anonym vollständig heruntergeladen**:
  HTTP 200, Dateigrößen und SHA-256 jeweils bytegenau bestätigt. Öffentliche
  SHA256SUMS gegen die heruntergeladenen Dateien geprüft; Manifest bindet exakt
  Version und Buildcommit. Keine lediglich erfolgreiche Uploadmeldung als Nachweis.
- Alle fünf READMEs, Changelog und Release Notes öffentlich bytegenau gegen den
  Commit geprüft. Sprachwechsel, 42 Anker je README, relative Dokumentationsziele
  und alle sechs externen README-Linkziele einschließlich Android: erfolgreich,
  externe Ziele HTTP 200. Android weiterhin unverändert 1.1.7.
- master per Fast-forward von a6c304b zum Releasecommit integriert und regulär
  gepusht. Tagziel unabhängig per ls-remote und GitHub-Git-API bestätigt.
  Nachgelagerte Änderung dieses Berichts/AGENTS ausschließlich Dokumentation;
  vollständige Commit-OID in der GitHub-Historie. Kein Verschieben des Buildtags.
- v2.8.0: Tagobjekt und aufgelöster alter Quellcommit unverändert. Alle fünf alten
  Assetdatensätze einschließlich IDs, Größen, Digests und Änderungszeiten
  gegenüber der Aufnahme vor Veröffentlichung unverändert.

### Verifizierte öffentliche Dateien

| Datei | Bytes | SHA-256 |
|---|---:|---|
| [RELEASE-MANIFEST.json](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/RELEASE-MANIFEST.json) | 14786 | `ad49c58f2d8896d2293354a195f60470f335841c63f29f7f425d0be6f760172a` |
| [SHA256SUMS.txt](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/SHA256SUMS.txt) | 422 | `979e28bf6ae13bb19ac7fc726f9b3a28da52c16d1db22122801a932ccb705118` |
| [WallpaperControl-2.8.1-Setup-x64.exe](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/WallpaperControl-2.8.1-Setup-x64.exe) | 146151824 | `2d29cf43f3ae23cc9babd338e74a207134bbe89678d6b77774171b4da0ebc176` |
| [WallpaperControl-2.8.1-Setup-x64.exe.manifest.json](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/WallpaperControl-2.8.1-Setup-x64.exe.manifest.json) | 13666 | `d6a4b736f251e81b3231f3c408bad17e0d9839078a8184df9dae78e8e9c85662` |
| [WallpaperControl-2.8.1-Setup-x64.exe.sha256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.1/WallpaperControl-2.8.1-Setup-x64.exe.sha256) | 104 | `75859a02352c788b052320fb682e5cf34ded774b0b2aa3f9bd7c822201407310` |

Installer weiterhin **unsigniert**; Prüfsummen ersetzen keine Herausgebersignatur.
Die bestehenden Grenzen oben bleiben bestehen. Keine produktive Installation,
keine Autostartänderung, kein Agenten-Start/Stop und keine Websiteänderung.
Arbeitsverzeichnis und Index nach dem reinen Dokumentationsabschluss sauber;
master wird danach erneut direkt gegen den Server abgeglichen. Release- und
Entwicklungsbranches bleiben erhalten.
