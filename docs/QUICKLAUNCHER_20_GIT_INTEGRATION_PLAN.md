# Schnellstarter 2.0 – Git-Integrationsplan für Phase 07D

> **Aktueller Stand 07D.3, 08.12.2026:** [WallpaperControl 2.8.0 – Schnellstarter 2.0](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0) stabil auf GitHub veröffentlicht und anonym unabhängig heruntergeladen/verifiziert. Unveränderlicher Release-Commit `30c4f5da73302fef329fdd106aa4310cf72411f0`, annotierter Tag `v2.8.0`; fünf öffentliche Originalassets bytegenau bestätigt. D2-B01/D2-B02 geschlossen. Nachgelagerte Dokumentation darf separat regulär committed/gepusht werden; Tag nicht verschieben. **Website separat beauftragt, keine Website-Dateien oder Deployments.** Produktive Instanz und Benutzerdaten unverändert lassen. Frühere Freigabehalte/NO-GOs unten sind historische Stände.


> Aktuell 08.12.2026: 07D.1/07D.2 freigegeben. 13 Abschlussdateien als 194b9a3 gesichert. Fetch/ls-remote bestätigen master auf 5ffe617; 42 neue Commits geprüft, vollständiger Featurestand per Fast-forward in lokalen master integriert. Entwicklungsbranches erhalten. [Integrationsbericht](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) · [Release-Vorbereitung](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md) · [konkreter 07D.3-Plan](QUICKLAUNCHER_20_PHASE_07D3_PUBLICATION_PLAN.md). Die folgende 07C.3-Planung beschreibt den historischen Ausgangsstand. Veröffentlichung bleibt gesperrt.


Stand 07.12.2026, Phase 07C.3. **Nur Planung, keine Integration ausgeführt.** Technische Entscheidung: [CONDITIONAL GO](QUICKLAUNCHER_20_PHASE_07C3_REPORT.md). Phase 07D benötigt weiterhin ausdrückliche Freigabe.

## Verifizierter lokaler Ausgangsstand

Branch `feature/quicklauncher-20-phase-07`, HEAD `9ec4f4f89d0946b908f242e64b4b463ac94f9206` (35 geprüfte Statistik-/Abnahmedateien gesichert). Direkt danach sauberer Worktree und leerer Index; neue 07C.3-Unterlagen anschließend uncommittet/unstaged. Ein Worktree, keine zusätzlichen Checkouts. Gitstatus vor Integration nochmals prüfen.

Lokaler `master` und lokal bekannter `origin/master`: beide `5ffe6177773841f5123cdd6328069bb329f6c660` (2.7.0). **Kein Fetch/ls-remote/Serververgleich in 07C.3. Diese Angaben bestätigen keinen aktuellen Serverstand.**

| Branch / Umfang | Lokal geprüfter Commit | Vorfahr von HEAD |
|---|---|---|
| master / origin/master (lokal) | 5ffe617 | Ja |
| feature/marketing-widget-export | a68f7ac | Ja |
| feature/quicklauncher-20-phase-00 | 5b0ab65 | Ja |
| feature/quicklauncher-20-phase-01 | 953d5b7 | Ja |
| feature/quicklauncher-20-phase-02 | b6e0134 | Ja |
| feature/quicklauncher-20-phase-03 | 23f1ae4 | Ja |
| feature/quicklauncher-20-phase-04 | afed9f5 | Ja |
| feature/quicklauncher-20-phase-05 | 39f56e0 | Ja |
| feature/quicklauncher-20-phase-06 | 388b997 | Ja |
| feature/quicklauncher-20-phase-07 | 9ec4f4f | HEAD |

41 Commits gegenüber lokalem master; aktueller vollständiger Commitdiff: **379 Dateien, +26.365/−561 Zeilen**. Phasen einschließlich 07AB, 07C-Korrekturen, neuer Recovery-Architektur/Übergang und Statistikfix sind gemeinsam enthalten. Keine Cherry-picks einzelner Phasen, keine Historienbereinigung.

## Diff- und Datenschutzreview

Geprüfte Bereiche: Produkt/Integration (111 Dateien), Regressionen (48), Dokumentation/synthetische Belege (203), interne Werkzeuge (11), Remote-Testlog-Isolation (1), AGENTS (1), frühere PriceWatch-Dokumentredaktion (2) und historische NuGet-Auditbelege (2). Pfad-/Hashinventar und vollständige Diffstat privat erfasst. Keine privaten Aktivierungsdateien, realen Statistik-/Registry-/Backupdateien oder verdächtigen Token-/Private-Key-Literale im aktuellen Diff gefunden. Vor der Veröffentlichung bleibt eine gezielte Prüfung der gesamten auszuliefernden Artefakte und tatsächlich veröffentlichten Historie notwendig.

Marketing-Export a68f7ac ist ausdrücklich akzeptiertes internes Werkzeug. `MARKETING_EXPORT` nur mit `MarketingExport=true`; normale Produktbuilds und Exportausgaben strikt trennen. Keine Marketing-EXE, privaten Snapshotdateien, Testharnesses oder Kandidatenpakete in den Installer übernehmen. Drittanbieter-Provenienz nicht still verfälschen; eingebettete PDB/Buildpfade und Manifeste bewusst prüfen. Git-Historie enthält frühere Pfadangaben; keine unautorisierte Historienumschreibung.

## Geplante Integrationsstrategie

Vor tatsächlicher Integration verbliebene Änderungen prüfen/committen und echten Remote-Stand feststellen. Falls master weiterhin Vorfahr des vollständigen abgenommenen Featurestands ist, ist Fast-forward möglich und erhält alle Commitabstammungen. Bei tatsächlicher Divergenz reguläre Integration mit überprüfter Konfliktauflösung und anschließenden Tests; kein Rebase/Force-Push/History-Rewrite. Bei unerwarteten Änderungen oder Konflikten vor nicht freigegebenen Schritten berichten. Alte Phasenbranches sind bereits enthalten und werden nicht jeweils zusätzlich gemergt.

Der folgende Ablauf ist verbindlich, vollständig **noch nicht ausgeführt** und durch die entsprechende spätere Freigabe begrenzt:

1. Sämtliche verbleibenden Änderungen prüfen und committen.
2. Tatsächlichen Remote-Stand prüfen.
3. Vollständigen abgenommenen Entwicklungsstand in master integrieren.
4. Abschließende normale Debug-/Release-Builds und Regressionen auf integriertem master durchführen; bekannte OLE-/Hardwaregrenzen offen ausweisen.
5. Version (Vorschlag **2.8.0**), Installer, READMEs und Changelog aktualisieren.
6. Release-Artefakte einschließlich Datenschutz prüfen: normale Produktkonfiguration, keine Aktivierungs-/Privatdaten, internen Ausgaben, personenbezogenen Buildpfade oder unbeabsichtigten Paketinhalte; Drittanbieternachweise erhalten.
7. Release-Änderungen committen und Paketstand diesem Commit zuordnen.
8. Nach **ausdrücklicher Freigabe** master und Release-Tag pushen.
9. Tatsächlichen Remote-Stand/Tag erfolgreich verifizieren.
10. GitHub-Release veröffentlichen.
11. Website aktualisieren.

07C.3 führt keine dieser Aktionen vorweg aus. Installation, Versionsänderung, Autostartänderung und historische Statistikreparatur bleiben ebenfalls untersagt. Nach technischem Bericht auf 07D-Freigabe warten.

## Historische Planungsstände

Die früheren Bestandszahlen (b2d8343: 35 Commits; b687486: spätere 07C.2A-Planung) und damals offenen Abnahmen sind historische Momentaufnahmen in der Git-Historie und den jeweiligen Phasenberichten. Sie sind durch den hier erneut geprüften lokalen Stand ersetzt. Historische NO-GO-Berichte bleiben erhalten; keine nachträgliche Umdeutung ihrer Testergebnisse.
