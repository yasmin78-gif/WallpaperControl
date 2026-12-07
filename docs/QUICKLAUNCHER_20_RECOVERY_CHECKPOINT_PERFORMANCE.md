# Recovery-Checkpoint-Performance – Phase 07C.2B

> Folgeentscheidung 07C.2C am 07.12.2026: Persönliche 07C.2B-Abnahme 9/9 abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung. Fehlender VM-Neustart bleibt dokumentierte Nachweisgrenze, ist kein verpflichtendes Release-Kriterium mehr. Kein physischer Stromausfallnachweis behauptet. C-H01 noch nicht endgültig schließen; produktiven Übergang und verbleibende Performancefragen separat vorbereiten/bewerten. Nachfolgende Messungen/Abbruchnachweise bleiben unverändert gültig, frühere Abnahmeurteile dokumentieren ihren damaligen Stand.

Stand 07.12.2026. **Vollpool-Messung vollständig beendet; C-H01 bleibt als Gesamtbefund offen.** Rohwerte unter [measurements.json](validation/quicklauncher-07c2b/measurements.json) abgeglichen. Zwischenstände mit leerem beziehungsweise kleinem Normalpool sind kein abschließender Ersatz.

## Reproduktion und Lastmodell

`dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-checkpoint-performance`.

20/100/500/1000 echte synthetische Einträge, konstante Struktur/IDs/Ressourcen, ausschließlich `example.invalid` und Offline-Adapter. Nach Initialisierung 21 zentrale Warmup-Commits, damit der normale Pool tatsächlich **20 vollständige Pakete** enthält, plus ein Warmup-Checkpoint. Danach je Größe 1000 reale Checkpoint-Veröffentlichungs-/Freigabezyklen; Messpunkte 1/10/100/1000. Routinecheckpoints ändern den Dokumentrohwert und die Dokumentrevision nicht. Journalgrenze wird für die Skalierungsreihe direkt durch expliziten isolierten Checkpointaufruf repräsentiert, nicht durch behauptete 4 Millionen Produktivänderungen.

Zusätzlich `--launcher-checkpoint-budget-checks`: zwei vollständige Wechsel mit je **4096 tatsächlich geschriebenen Intents und OldConfirmed-Abschlüssen**, gleichrevisionige Sicherung und unveränderter Store. Das sind reale persistierte Abschlüsse, keine 8192 erfolgreichen Programmstarts oder Benutzerstrukturmutationen. [Budget-Rohwerte](validation/quicklauncher-07c2b/production-budget.json).

Jeder Messpunkt erfasst alle Dateien/Verzeichnisse inklusive Schutz-, Staging-, Backup-, Übergangs-, Quarantäne- und Abschlussdaten. Speicherklassen separat: Ursprung, Normalpool, beide Basen, aktives Journal, Publikation/Fence, geschützte unbekannte Ausnahmen. Peak bei unabhängig geprüftem Kandidaten vor Freigabe einschließlich gleichzeitig drei Generationen; zusätzliche Peakbytes gegen ruhenden Stand. Checkpoint-bereit, gesamter Checkpoint mit Freigabe und Freigabeanteil separat. Physische Flushkosten und Inventarmessung sind Teil der beobachteten Laufzeit.

Startvalidierung und Diagnose pro Messpunkt je ein Einzelwert, ebenso einzelner Checkpoint; keine erfundenen Perzentile. Kontextinitialisierung und Commit mit Backup je Größe drei Wiederholungen mit Einzelwerten/Median/Maximum. Keine gemessene End-to-End-F5-/Explorer-Startzeit. Keine realen Programme/Provider oder Benutzerdaten. Ausführungen im Entwicklungsarbeitslauf, teilweise neben unabhängigen Prüf-/Buildaufgaben; keine Behauptung eines vollständig exklusiven Laborrechners oder statistisch abgesicherter kleiner Zeitunterschiede. Native UI/Fokus/OLE-Gruppen untereinander stets sequenziell.

## Vorher-/Nachher-Bezug

[07C-Performancebericht](QUICKLAUNCHER_20_PERFORMANCE_REPORT.md): verkleinertes Segmentbudget 2 erzeugte bei 1/9/17/25 Transaktionen 7/173/515/1000 Dateien und 3171/104723/328091/660566 Bytes; Diagnosemedian 5,787/115,898/334,549/681,220 ms. Ursache: wiederholte Vollkopie und Vollprüfung wachsender Historie. Kein Rückschluss auf Produktionskosten nach 25 Änderungen bei Budget4096.

Neupfad hält statt vollständiger Historie zwei selbstständige Basen, begrenztes Journal und festen Normalpool. Die neuen 1000 Checkpoint-Zyklen sind ein anderes historisches Lastmodell als alte 25 Transaktionen. Vergleichbar sind strukturelles Wachstum und gleichartige Größen-/Start-/Commit-/Diagnoseoperationen; kein erfundener direkter Speedup-Faktor zwischen ungleichen Reihen. DLL-Hash im Rohdatensatz pinnt den gemessenen Binärstand. Die spätere Allokationsoptimierung des nativen Pfadpuffers, das Vermeiden unnötiger Aliasauflösung bei leerer Referenzmenge sowie die beschränkte Übergangs-Whitelist und zusätzliche Diagnoseerklärung ändern weder Datenlayout noch Historien-/Poolgrenzen; daraus keinen zusätzlichen gemessenen Geschwindigkeitsgewinn ableiten.

## Vollständige Messreihe: Speicher

Alle 16 Messpunkte bestätigen gesunden Start und gesunde Diagnose. 20 Normalpakete sind vor Beginn tatsächlich vorhanden. Jeder Stand hat 71 Dateien und 25 Verzeichnisse; die gesamte Bytezahl umfasst alle Schutzklassen. Die geringe Zunahme von insgesamt 15 Bytes je Größe folgt längeren begrenzten Sequenzdarstellungen, keiner wachsenden Belegsammlung.

| Einträge | Zyklus | Dateien | Gesamtbytes | Peakbytes | Temporär zusätzlich |
|---:|---:|---:|---:|---:|---:|
| 20 | 1 | 71 | 171515 | 192841 | 21326 |
| 20 | 10 | 71 | 171520 | 198331 | 26811 |
| 20 | 100 | 71 | 171525 | 198340 | 26815 |
| 20 | 1000 | 71 | 171530 | 198349 | 26819 |
| 100 | 1 | 71 | 724476 | 791882 | 67406 |
| 100 | 10 | 71 | 724481 | 797372 | 72891 |
| 100 | 100 | 71 | 724486 | 797381 | 72895 |
| 100 | 1000 | 71 | 724491 | 797390 | 72899 |
| 500 | 1 | 71 | 3508478 | 3807885 | 299407 |
| 500 | 10 | 71 | 3508483 | 3813375 | 304892 |
| 500 | 100 | 71 | 3508488 | 3813384 | 304896 |
| 500 | 1000 | 71 | 3508493 | 3813393 | 304900 |
| 1000 | 1 | 71 | 6988475 | 7577882 | 589407 |
| 1000 | 10 | 71 | 6988480 | 7583372 | 594892 |
| 1000 | 100 | 71 | 6988485 | 7583381 | 594896 |
| 1000 | 1000 | 71 | 6988490 | 7583390 | 594900 |

## Vollständige Messreihe: Laufzeiten

Millisekunden, jeweils ein Einzelwert pro Messpunkt. „Bereit“ endet bei unabhängig geprüfter Kandidatengeneration; „Gesamt“ umfasst weitere Slotbestätigung, Validierungen und Freigabe. Der Freigabeanteil ab erstem Löschschritt ist separat; die Differenz Gesamt minus Bereit ist daher größer als reine Löschdauer.

| Einträge | Zyklus | Startvalidierung | Diagnose | Checkpoint bereit | Gesamt | Freigabe |
|---:|---:|---:|---:|---:|---:|---:|
| 20 | 1 | 69.067 | 222.352 | 138.432 | 239.787 | 3.217 |
| 20 | 10 | 69.106 | 217.825 | 146.144 | 250.785 | 3.427 |
| 20 | 100 | 66.144 | 213.050 | 141.568 | 242.488 | 2.909 |
| 20 | 1000 | 59.588 | 190.645 | 123.012 | 214.619 | 2.645 |
| 100 | 1 | 95.221 | 302.774 | 189.954 | 311.219 | 2.704 |
| 100 | 10 | 96.262 | 308.899 | 202.641 | 340.117 | 2.682 |
| 100 | 100 | 97.668 | 311.351 | 199.307 | 324.978 | 2.984 |
| 100 | 1000 | 96.926 | 316.026 | 195.191 | 317.382 | 2.631 |
| 500 | 1 | 313.506 | 958.056 | 568.669 | 882.449 | 2.922 |
| 500 | 10 | 310.445 | 960.229 | 580.530 | 870.389 | 2.918 |
| 500 | 100 | 305.894 | 938.998 | 568.014 | 877.218 | 2.989 |
| 500 | 1000 | 290.448 | 945.052 | 583.688 | 896.847 | 3.056 |
| 1000 | 1 | 543.396 | 1721.151 | 1025.420 | 1558.735 | 3.266 |
| 1000 | 10 | 543.249 | 1740.865 | 995.771 | 1550.046 | 3.112 |
| 1000 | 100 | 545.723 | 1699.741 | 983.770 | 1506.821 | 3.165 |
| 1000 | 1000 | 543.801 | 1689.655 | 1026.795 | 1570.513 | 3.135 |

Kontext und Commit, je drei Wiederholungen nach 1000 Checkpoints:

| Einträge | Operation | Median ms | Maximum ms |
|---:|---|---:|---:|
| 20 | RegularContextInitialization | 355.070 | 377.360 |
| 20 | CommitWithBackup | 298.394 | 303.933 |
| 100 | RegularContextInitialization | 583.836 | 590.842 |
| 100 | CommitWithBackup | 475.814 | 476.784 |
| 500 | RegularContextInitialization | 1890.853 | 1895.275 |
| 500 | CommitWithBackup | 1465.636 | 1482.956 |
| 1000 | RegularContextInitialization | 3312.793 | 3389.998 |
| 1000 | CommitWithBackup | 2606.860 | 2640.646 |

## Zwei vollständige Produktionsbudgets

Die Reihe verwendet einen kleinen festen Nutzbestand und einen attestierten gleichrevisionigen Rückkehrpunkt; sie ersetzt nicht die Vollpool-Skalierung oben. Je 4096 tatsächlich persistierte OldConfirmed-Intents/Completions. Beide Wechsel erhalten exakt Rohwert und Revision.

| Wechsel | Dateien vorher/nachher | Bytes vorher/nachher | Aktives Journal vorher | Start ms | Diagnose ms | Rotation/Freigabe ms |
|---:|---|---|---:|---:|---:|---:|
| 1 | 8209 / 17 | 4338096 / 8624 | 4329472 | 381.987 | 997.220 | 20330.175 |
| 2 | 8209 / 17 | 4338096 / 8624 | 4329472 | 325.143 | 877.330 | 19754.298 |

Die tatsächlichen finalen Rotationseinzelwerte stehen oben. Ein vorheriger stärker parallel belasteter Zwischenlauf lag bei etwa 50 beziehungsweise 53 Sekunden; wechselnde Last und abschließende Schutzänderungen erlauben daraus keinen kontrollierten Speedup-Faktor. Auch die finalen Werte sind kein Beweis angenehm kurzer Bedienlatenz. Flush-/Handle-/Prüf- und Einzelfreigabekosten bleiben relevant; kein erfundener akzeptabler Grenzwert. Beide vollständigen Budgets nochmals mit dem abschließenden normalen Release-DLL-Hash geprüft.

## Abgleich mit abschließendem Binärstand

Die Vollreihe ist auf den Hash in `measurements.json` festgelegt. Danach wurden nur der native Pfadpuffer verkleinert, Aliasauflösung bei leerer Referenzmenge vermieden und die Altübergangs-Freigabeliste auf tatsächlich bestätigte Journalverzeichnisse eingeschränkt. Zusätzlich erneute Prüfung des aktuellen Stores/aktiven Journals vor ausstehender Freigabe, dessen Backup-Attestierungen und aktuelle Ressourcenreferenzen abgesichert. Verständliche Basis-/Journal-/Publish-/Freigabehinweise im Assistenten einschließlich fehlertoleranter Zusatzdiagnostik ergänzt. Keine Datenformat-/Quoten-/Normalhistorienänderung. Die vollständige 1000er-Reihe wurde nicht nachträglich als Messung eines anderen Hashes ausgegeben.

Ein zusätzlicher [aktueller Kurzabgleich](validation/quicklauncher-07c2b/measurements-current-smoke.json) verwendet den abschließenden normalen Release-DLL-Hash, dieselben vier Größen und 20 Normalpakete, jeweils zehn reale Zyklen mit Messpunkten 1/10. Er bestätigt das Plateau auf dem finalen Stand, ersetzt aber ausdrücklich nicht die volle Langreihe. Reproduktion: `--launcher-checkpoint-performance-smoke`.

Vollreihe DLL: `75CF3087262DE8BC03FECC59D0C89D0B490C26B6F82AD3C1AC890AAE64CBED48`. Finaler Kurzabgleich DLL: `6F8BA68A59831F1B8BEBC1A71DBE1B375D9B14E8224553169181CC8A7F3D0A05`.

| Einträge | Zyklus 10: Dateien / Bytes | Start ms | Diagnose ms | Gesamtcheckpoint ms |
|---:|---|---:|---:|---:|
| 20 | 71 / 171522 | 30.052 | 95.968 | 135.262 |
| 100 | 71 / 724480 | 52.496 | 166.802 | 210.815 |
| 500 | 71 / 3508484 | 175.130 | 569.039 | 742.181 |
| 1000 | 71 / 6988483 | 339.235 | 1040.529 | 1170.089 |

## Bewertung und Grenzen

Die überlineare Normalhistorie ist im Neupfad strukturell beseitigt und das Plateau im beschriebenen endlichen Lastmodell belegt. Wachstum wurde nicht in neue Abschluss-/Freigabeverzeichnisse verschoben. Unbekannte/quarantänisierte oder beschädigte historische Rohdaten bleiben explizit geschützte Ausnahmen; dafür kein Plateau erfinden. Der Funktionstest zählt diese Klassen getrennt und gleicht ihre Summe mit dem gesamten physischen Inventar ab.

Die absoluten Start-, Kontext-, Commit- und Diagnosekosten sind weiterhin erheblich und im neuen Vollpoolmodell teilweise höher als die historischen kleinen Pools. Der [erneut gemessene Altbackend-Vergleich](validation/quicklauncher-07c2b/old-backend-comparison.json) bewahrt die tatsächlichen Größen-/History-/Soak-Messungen der bestehenden 19er-Gruppe. Andere Poolfüllstände und Historien sind kein kontrollierter direkter Speedup-Vergleich. Keine Behauptung, alle Latenzprobleme seien behoben.

**C-H01 nicht vollständig geschlossen:** Speicher-/Historienursache isoliert adressiert und begrenzte Skalierung nachgewiesen; vollständige technische Gesamtabnahme bleibt wegen nativer OLE-Prüfsperre, offener VM-Unterbrechungsprüfung und noch ausstehender persönlicher Bewertung offen. Keine produktive Übergangsfreigabe. C-B01 unverändert separat offen. Kein mehrtägiger Lasttest, kein physischer Stromausfallnachweis, keine Garantie für beliebige aktuelle Ressourcenmengen. Aktuelle Daten/Ressourcen dürfen wachsen; Schutzbudgets können vorher sicher sperren.
