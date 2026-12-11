# WallpaperControl 2.8.2 – Releaseprüfung und Veröffentlichung

Stand: 11.12.2026. Veröffentlichung einschließlich fünf READMEs und Produkt-Website ausdrücklich freigegeben. Optimierung persönlich mit F5 akzeptiert. Implementierungscommit `c3ee454` per Fast-forward in master integriert und regulär gepusht; Entwicklungsbranch erhalten. Notizwiederholung ab Erledigung bereits mit `4592b5f`/`ead2487` integriert und persönlich akzeptiert.

## Umfang

Notizwiederholung ab tatsächlichem Erledigungstag und gezielte Speicher-/Recovery-Optimierung einschließlich Startvorbereitung. Windows 2.8.2 / 2.8.2.0 bereits im Ausgangsstand; Android unverändert 1.1.7. Alle fünf READMEs, Changelog und EN/DE-Release-Notes aktualisiert. Notiz-Dokumentversion 5 nur beim neuen Modus; Schnellstarter-Schema unverändert. Download-/Sprachlinks und UTF-8 werden geprüft. Vorherige Tags und Assets unverändert lassen.

## Technische und persönliche Nachweise

Siehe [Notizbericht](NOTES_REPEAT_AFTER_COMPLETION_REPORT.md) und [Mess-/Schutzbericht](LAUNCHER_PERSISTENCE_PERFORMANCE_REPORT.md). Vorangegangene Optimierungsprüfung: 1.143 gezielte Release-Assertions sowie Debug-Schutz-/Startprüfungen erfolgreich, normale Builds ohne Warnung/Fehler. Erneute gezielte Releaseprüfungen und Paketprüfung werden unten ergänzt.

Bekannter automatisierter Multistarter-UI-Timeout beim asynchronen Custom-Icon-Import auch mit Originalcode reproduziert; separat offen. Keine vollständige grüne Default-Suite, nicht vorhandene Hardware-/DPI-Abnahme oder physische Stromausfallsicherheit behaupten. Persönlicher F5-Test bestätigt deutlich höhere Geschwindigkeit und funktionierende Abläufe.

## Paket- und Veröffentlichungsverfahren

Aus sauberem Git-Archiv des später unveränderlichen Releasecommits: normaler self-contained Windows-x64-Single-File-Publish, keine Debugsymbole, explizite SourceRevision, PathMap. Runtime-/Lizenzbeigaben und Nutzlasthashes prüfen. Isolierter Installer-Test mit eigener AppId/Registry und privatem Verzeichnis, Anwendung nicht starten. Fünf öffentliche Assets: Installer, Einzelprüfsumme, Installer-Manifest, RELEASE-MANIFEST.json und SHA256SUMS.txt. Neuer annotierter Tag v2.8.2 auf genau dem geprüften Quellstand; regulärer master-/Tag-Push, Draft mit vollständigen Assets und anschließend stabile Veröffentlichung. Unabhängiger anonymer Download-/Hashvergleich, öffentliche README-/Downloadlinks und alte Assets verifizieren.

## Produktivschutz und Git

Keine produktive Installation oder Agenten-Start/Stop, Datenänderung, Remigration, automatische Rücksetzung, Autostartänderung, Statistikreparatur oder Ressourcenbereinigung. Private Bau-/Prüf-/Deploymentdaten bleiben außerhalb Git. Website separat im vorhandenen Astro-/SFTP-Verfahren nach öffentlicher Artefaktverifikation aktualisieren. Kein History-Rewrite; Entwicklungs- und Releasebranches erhalten.

## Historischer Vorbereitungsvermerk

Dieser Quellcommit dokumentiert die Vorbereitung. Tatsächlicher Buildcommit, Paket-/Prüfergebnisse, Veröffentlichung und abschließender Git-Status werden nach Durchführung in einem reinen Dokumentationscommit ergänzt; Tag nicht verschieben.

## Veröffentlicht und unabhängig verifiziert

**Stabiler neuester Release:** [WallpaperControl 2.8.2](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.2). Veröffentlichung `2026-12-11T10:03:03Z` (11:03:03 MEZ).

- Unveränderlicher Build-/Tagcommit `aae6324074e0441ce8635d2198932a8bffd52ee7`, annotiertes Tagobjekt `f529fbc5c168290fee1dc9b3a0d9b55067c72e2f`. GitHub-Git-API und Remote-Ziel bestätigen denselben Quellcommit.
- Normale private Release-Kompilierung: 0 Fehler und Warnungen. Installer aus sauberem Git-Archiv; 72 Nutzlastdateien einschließlich Lizenz-/Runtime-Unterlagen und vier gepinnten externen Video-DLLs vollständig per Hash geprüft. Keine PDBs. Installer weiterhin unsigniert.
- 2.246 Produktprüfungen, 16 Versionsprüfungen und 82 isolierte Installerassertions erfolgreich. Eigenständige Test-AppId/Registry und privates Installationsverzeichnis; kein Start der Anwendung. Keine erneute Installation des echten Vorversionspakets in dieser Abnahme behauptet.
- Zunächst Draft mit allen fünf größen-/digestgeprüften Dateien erstellt; danach als stabiler Latest-Release veröffentlicht. Alle fünf Dateien unabhängig anonym heruntergeladen und SHA-256-/größengenau bestätigt; SHA256SUMS und Manifest gegenseitig geprüft.
- Alle fünf READMEs, Changelog und Release Notes öffentlich bytegenau gegen master bestätigt; jeweils 42 konsistente explizite README-Anker, Sprachwechsel, relative Dateien und externe Linkziele erfolgreich geprüft. Windowsziele 2.8.2, Android weiterhin die bestehende APK 1.1.7.
- Alle fünf Assetdatensätze von 2.8.1 gegenüber der privaten Aufnahme vor Veröffentlichung unverändert. Alte 2.8.0-/2.8.1-Tagobjekte und Quellziele unverändert.
- Source und neue Releaseunterlagen per Fast-forward nach master integriert und regulär gepusht; Entwicklungs- und Releasebranches erhalten. Nachgelagerte Berichtsänderungen sind reine Dokumentation; Buildtag nicht verschoben.

Beim ersten Statistikaufruf wurde die vorhandene interne HKCU-Isolation zusätzlich von außen verschachtelt; dies scheiterte vor den Tests mit „Inherited test hive missing“. Der korrekte Aufruf mit ausschließlich der bereits integrierten Isolation besteht mit 153 Prüfungen. Keine Produktänderung oder Abschwächung von Assertions/Timeouts dafür vorgenommen. Der separate bekannte Multistarter-UI-Import-Timeout bleibt wie oben offengelegt.

### Erneut bestandene Gruppen

| Gruppe | Assertions |
| --- | ---: |
| `launcher-persistence-optimization-checks` | 24 |
| `launcher-checkpoint-checks` | 109 |
| `launcher-checkpoint-continuation-checks` | 8 |
| `launcher-07-checks` | 89 |
| `launcher-persistence-checks` | 92 |
| `launcher-integration-checks` | 92 |
| `launcher-05-startup-checks` | 52 |
| `launcher-05-checks` | 371 |
| `launcher-06-checks` | 306 |
| `extended-recurrence` | 892 |
| `localization-checks` | 12 |
| `statistics-safety-checks` | 153 |
| `launcher-production-host-checks` | 46 |
| `release-version` | 16 |
| `installer` | 82 |

### Verifizierte Dateien

| Datei | Bytes | SHA-256 |
| --- | ---: | --- |
| [RELEASE-MANIFEST.json](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/RELEASE-MANIFEST.json) | 15437 | `c819b2e30d1bcbce34f5fc9133b33d9b96abd91cf4eebf1268bb20e640df253f` |
| [SHA256SUMS.txt](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/SHA256SUMS.txt) | 422 | `3c86a8984280a75f1f978535d75094eec0b74258ab8915be19d4b576ef709694` |
| [WallpaperControl-2.8.2-Setup-x64.exe](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe) | 146164822 | `1bf82d5905b644caad0002486f53d78b974ec426cc05fa7c6a5c85b6dbf22938` |
| [WallpaperControl-2.8.2-Setup-x64.exe.manifest.json](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe.manifest.json) | 13666 | `83be4d22ab52dd21348dccae26715b8d2743ec87cded8fd2d9262a264e5fa2a0` |
| [WallpaperControl-2.8.2-Setup-x64.exe.sha256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe.sha256) | 104 | `a8c894f58ecacf3117f1713590a56135d4e5b0e4fb81a36c799901ccfbc9d84f` |

## Website und Git-Abschluss

Die bestehende [Produkt-Website](https://wallpapercontrol.nightmahr.de/) ist ebenfalls auf 2.8.2 veröffentlicht: DE/EN-Funktions-/Kompatibilitätstexte, Hero, Metadaten und aktuelle größen-/hashgeprüfte Downloadlinks. Dry-Run `20261211-110536-149-0f2d8062`, Production `20261211-110859-533-651c638c`: erfolgreich, 19 HTML-Dateien aktualisiert, keine Löschungen. 188/188 Soll-Dateien per SFTP und anonymem HTTPS hashgenau bestätigt; zusätzlich alle 18 lokalisierten HTML-Seiten und das erhaltene Power-Bild unabhängig gegen das gebundene Staging geprüft. Live-Browser bestätigt beide Sprachen, Version/Links/Verifikationsdatum und neue Notiz-/Schnellstarter-Inhalte. Website-Code im bestehenden lokalen Repository regulär committed und nach main integriert; kein neuer Hostingdienst.

Dieser Abschluss ändert ausschließlich AGENTS.md und den Releasebericht. master wird danach regulär gepusht und unabhängig mit GitHub abgeglichen. Release-Tag/Buildcommit bleiben unverändert; Arbeitsverzeichnis und Index nach Abschluss sauber. Produktive Instanz, Benutzerdaten, Installation und Autostart unverändert.
