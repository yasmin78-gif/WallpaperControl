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
