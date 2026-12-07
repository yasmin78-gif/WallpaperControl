# Schnellstarter 2.0 – Git-Integrationsplan für Phase 07D

> Stand 07.12.2026: **07C.1B produktiv technisch und persönlich 5/5 abgenommen.** Beide normalen Benutzerstarts, reguläres Beenden, zusätzliche ruhende Aufnahme und Neustartvergleich erfolgreich. **C-B01 hinsichtlich des Programmfehlers und C-H01 hinsichtlich der freigegebenen neuen Recovery-Architektur/des regulären Betriebs geschlossen.** Unterbrochene persönliche 07C.2C-Restabnahme abgeschlossen. Keine historische Statistik repariert. OLE-Automationsfehlschlag bleibt akzeptierte Testeinschränkung, VM-Neustart fehlt weiterhin; keine physische Stromausfallsicherheit oder nicht vorhandene Hardware-/DPI-Abnahme behaupten. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_07C1B_PRODUCTION_ACCEPTANCE_REPORT.md). Aktueller Haltepunkt: keine Folgephase oder Git-Integration ohne neuen Auftrag; ältere offene Vorbereitungs-/Unterbrechungsangaben sind historisch.

> Aktueller technischer Stand 07.12.2026: Produktiver Recovery-Metadatenübergang erfolgreich, Launcher-Bestand unverändert; persönliche Kurzabnahme wegen Statistikbefund unterbrochen. C-H01 und C-B01 offen. Ältere Vorbereitungs-/Freigabeaussagen unten sind historische Stände. [Übergangsbericht](QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md).

> Aktualisierung 07.12.2026: Aktueller HEAD `b687486`; zusätzlich zu 07A/B sind 07C in `44be920` und 07C.2A in `b687486` gesichert. Persönliche 07C-Nachprüfung weiterhin offen. Neue 07C.2B-Umsetzung uncommittet/unstaged, keine Integration. Frühere HEAD-/Diff-/Commitzahlen unten sind ausdrücklich die historische 07C-Momentaufnahme. Aktuelle Prüfung vor tatsächlicher 07D-Freigabe erneut erforderlich; kein frischer Remote-Stand behauptet. Alle neun späteren Git-Abschlussschritte bleiben verpflichtend.


Stand 06.12.2026. **Nur Bestandsaufnahme/Plan, keine Integration ausgeführt.** Aktiver Branch `feature/quicklauncher-20-phase-07`, HEAD `b2d834370f613ad94f9e2330de0af7896117ded1`. Phase 07A/B mit genau 46 Dateien als b2d8343 gesichert. Änderungen aus 07C bleiben uncommittet/unstaged. Ein Worktree; keine anderen lokalen Checkouts berührt.

## Hauptbranch und Abstammung

Lokaler `master`: `5ffe6177773841f5123cdd6328069bb329f6c660`. Lokal gespeichertes `origin/master`: `5ffe6177773841f5123cdd6328069bb329f6c660`. Beide Referenzen zeigen beobachtet auf 2.7.0. **Kein Fetch/ls-remote/Serververgleich in 07C; dies ist keine aktuell verifizierte Remote-Aussage.** `origin/HEAD` verweist lokal auf origin/master.

| Lokaler Branch | Commit | In HEAD enthalten? |
|---|---|---|
| `feature/marketing-widget-export` | `a68f7ac` | Ja |
| `feature/quicklauncher-20-phase-00` | `5b0ab65` | Ja |
| `feature/quicklauncher-20-phase-01` | `953d5b7` | Ja |
| `feature/quicklauncher-20-phase-02` | `b6e0134` | Ja |
| `feature/quicklauncher-20-phase-03` | `23f1ae4` | Ja |
| `feature/quicklauncher-20-phase-04` | `afed9f5` | Ja |
| `feature/quicklauncher-20-phase-05` | `39f56e0` | Ja |
| `feature/quicklauncher-20-phase-06` | `388b997` | Ja |
| `feature/quicklauncher-20-phase-07` | `b2d8343` | Ja |
| `master` | `5ffe617` | Ja |

35 Commits seit lokalem master, lineare beobachtete Abstammung; Ausgangspunkt ist 5ffe617. Die relevanten Phase-00–07AB-Commits und der Marketing-Commit a68f7ac sind bereits Vorfahren. Nicht jeden historischen Entwicklungsbranch zusätzlich mergen. Die 07C-Arbeitsänderungen sind ausdrücklich noch nicht in HEAD enthalten.

```text
a68f7ac Add isolated marketing widget export tool for HERO.01A
5b0ab65 docs: approve quicklauncher 2.0 phase 00 and decisions D01-D12
827460c feat: add approved quicklauncher V2 model and validation
59d0511 feat: add approved launcher V2 transactional persistence and backups
9b83519 feat: add approved isolated legacy launcher migration and archives
bba9246 feat: integrate isolated launcher V2 aggregate and UI operations
6bbcb6b feat: prepare approved production launcher V2 host and migration preview
953d5b7 feat: complete approved launcher phase 01 migration and acceptance
bfab584 feat: add approved independent launcher widget collection
0c9463f feat: add approved individual launcher appearance and geometry
63e9319 feat: complete approved launcher phase 02 and release safety planning
6bf6d73 docs: record approved phase 02 activation preparation
67914b5 docs: record phase 02 activation and personal acceptance
a38034f feat: improve quick launcher management usability (phase 02D)
b6e0134 docs: close phase 02D activation and personal acceptance
d0ad147 feat: implement quick launcher folders navigation and internal drag (phase 03)
ee482a2 docs: prepare phase 03 personal acceptance and controlled switch
2321616 docs: preserve phase 03 activation findings and acceptance records
be3b8a0 feat: add mini quick launchers and fix folder drag operations (phase 03D)
11ae0ca docs: record phase 03D activation and personal acceptance handoff
433dec5 docs: record successful personal phase 03D acceptance
dfc03cd feat: add cascading mini launchers and safe folder removal (phase 03E)
c20fb60 docs: record phase 03E activation and personal acceptance handoff
0f80e35 docs: record successful personal phase 03E acceptance
fd5d099 fix: centralize launcher dialog hierarchy and folder removal (phase 03F)
a2b2aec docs: record phase 03F activation and personal acceptance handoff
23f1ae4 docs: close phase 03 after successful personal acceptance
4328dc1 feat: implement multi launcher editor runner and process checks (phase 04)
9e0f642 docs: prepare controlled phase 04 production acceptance
fdef743 docs: record phase 04 activation and deferred phase 06 drag contract
afed9f5 feat: complete phase 04 with accepted multistarter drops and localization
aab8696 feat: integrate accepted regular V2 startup (phase 05.0)
39f56e0 feat: complete accepted folder-widget conversions (phase 05)
388b997 feat: complete accepted cross-widget drag and drop (phase 06)
b2d8343 feat: complete accepted journal continuation and recovery (phase 07AB)
```

## Marketing und Umfang

Marketing a68f7ac enthält 14 Dateien, 534 Ergänzungen/6 Entfernungen: Rendering-Seams, bedingte Assembly-/Projektteile und `tools/MarketingWidgetExport`. Vom Benutzer als benötigtes internes Werkzeug akzeptiert. Gesamter beobachteter Diff master...b2d8343: 293 Dateien, 18.953 Ergänzungen/186 Entfernungen einschließlich Tests/Dokumentation/synthetischer Bilder; das ist kein reiner Launcher-Dateidiff. Gemeinsame MainForm-/Settings-/WidgetManager-/Lokalisierungs-/Projektintegration ist begründet und durch breite Regression geprüft. Kompatibilitäts- und konkrete alte Aktivierungspfade nicht ohne Vertrag entfernen.

Normale Assembly ohne Marketing-Marker geprüft. Export separat in privaten Artifacts gebaut und mit ausschließlich kopierten fiktionalen Profilen/Notizen/Kalendern/Bildern gerendert; vier PNGs und Manifest in zwei Prozessen bytegleich. Keine Website-Veröffentlichung oder produktive Export-EXE gestartet. Beide Buildarten strikt getrennt halten.

## Konflikt- und Datenschutzbefund

Lokaler master ist aktuell Vorfahr von HEAD. Damit wäre auf diesen **lokalen** Belegen eine Fast-forward-Integration ohne Inhaltskonflikt möglich; noch nicht ausgeführt. Diese Aussage gilt nicht automatisch nach einem späteren Remote-Update oder nach zusätzlichen Commits. Gemeinsame Konfliktflächen sind Program/MainForm, WidgetManager, Settings-Editor, Launcher DTO/Writer/Recovery, Ressourcen, Projekt-/Assembly-Einstellungen und Test-Runner. Bei Divergenz jeden Konflikt fachlich prüfen und betroffene volle Suiten erneut ausführen, keine pauschale Wahl „ours/theirs“.

Keine privaten Aktivierungsdateien, Rohdaten, Vollsicherungen oder privaten Auditlogs im neuen Commitumfang. Vorhandene persönliche Buildpfade in aktuellen Dokumentations-/Evidenzfassungen redigiert, Originale privat erhalten. Git-Historie nicht umgeschrieben. Die unveränderte Drittanbieter-Runtime-Provenienz enthält noch einen historischen Buildpfad; nicht durch ad-hoc-Manipulation eines Paketbelegs kaschieren. In 07D Veröffentlichungspaket, PDBs, Runtime-Manifeste, APK/Installer und Quellartefakte ausdrücklich prüfen; historische Objektinhalte sind nicht automatisch anonymisiert.

## Verbindlicher Ablauf 07D – erst nach Freigabe und neuem GO

1. Offene 07C-Befunde/gezielte persönliche Nachprüfung abschließen beziehungsweise ausdrücklich entscheiden. Arbeitsbaum und Index prüfen; sämtliche verbleibenden **zugehörigen** Implementierungen, Tests, Berichte und synthetischen Nachweise reviewen und committen. Keine privaten Daten aufnehmen. Sauberen Ausgangsstand dokumentieren.
2. Mit gesondert freigegebenem 07D-Auftrag `git fetch origin` und lokalen/entfernten Hauptbranch tatsächlich vergleichen. Commit-IDs/Abstammung festhalten. Keine frischen Remote-Aussagen allein aus alten Tracking-Refs ableiten.
3. Vollständig abgenommenen Entwicklungsstand einschließlich bereits geerbtem Marketing in master integrieren. Wenn weiter eine reine Vorfahrenbeziehung besteht, Fast-forward genügt; bei Divergenz gesondert geprüften normalen Merge vorbereiten, Konflikte reviewen. Kein Rebase/History-Rewrite und keine Branch-Löschung ohne eigenen Auftrag. Keine isolierten Teil-Cherry-Picks, die notwendige gemeinsame Integration oder Herkunftsverträge verlieren.
4. **Gemergten master** vollständig prüfen: normale Debug-/Release-Builds, vollständiger Runner und alle zusätzlichen betroffenen Widget-/Remote-/Paket-/Marketing-Prüfgruppen. Native UI/Fokus/OLE seriell. Ergebnisse dürfen nicht nur vom Feature-Branch übernommen werden.
5. Release-Version ausdrücklich entscheiden; Installer, README-Dateien aller Sprachen, Changelog, Runtime-/APK-/Lizenz-/Datenschutz- und Wiederherstellungshinweise vorbereiten. Keine automatische Ableitung „3.0“ oder Taganlage aus diesem Bericht. Ressourcen-/Schema-/Downgradegrenzen und offene akzeptierte Einschränkungen angeben.
6. Release-Änderungen reviewen und committen; Paket-/Installer-/Signatur-/Versions-/Hashbelege verifizieren. Vollständigen finalen Arbeitsbaum/Index prüfen.
7. **Erst nach ausdrücklicher Push-Freigabe** master und den konkret freigegebenen Release-Tag pushen. Kein force-push. Ein lokaler Tag/Commit allein ist noch kein entfernter Release.
8. Erfolgreichen Push und Remote-HEAD/Tag tatsächlich erneut abfragen und die zugehörigen Commit-IDs verifizieren. Fehler/Teilpush nicht als abgeschlossen erklären.
9. Veröffentlichung, Downloadbereitstellung und Website-Aktualisierung gesondert vorbereiten und freigeben lassen. Kein automatischer Upload/Deploy durch den Git-Abschluss.

**Dieser spätere Git-Abschluss ist verpflichtend. Phase 07C führt keinen dieser Merge-/Push-/Release-/Veröffentlichungsschritte aus.** Siehe [aktuelle NO-GO-Bewertung](QUICKLAUNCHER_20_RELEASE_READINESS.md).

## Aktualisierung 07C.2C

07C.2B einschließlich persönlicher Abnahme und geänderter Nachweisgrenzen mit 45 Dateien als **a940e5b** gesichert; Branch feature/quicklauncher-20-phase-07. Aktuelle 07C.2C-Vorbereitung separat reviewbar uncommittet/unstaged. Keine Integration/Remoteaktion, kein neuer Remote-Stand behauptet. Alle späteren vollständigen Commit-/master-/Prüf-/Merge-/Push-/Tag-/Remote-Verifikationsschritte bleiben nach ausdrücklicher Freigabe verpflichtend. 07C.3/07D noch gesperrt.
