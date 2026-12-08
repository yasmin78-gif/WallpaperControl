# Schnellstarter 2.0 – Anforderungen und Entscheidungen

> **Aktueller Stand 07D.3, 08.12.2026:** [WallpaperControl 2.8.0 – Schnellstarter 2.0](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0) stabil auf GitHub veröffentlicht und anonym unabhängig heruntergeladen/verifiziert. Unveränderlicher Release-Commit `30c4f5da73302fef329fdd106aa4310cf72411f0`, annotierter Tag `v2.8.0`; fünf öffentliche Originalassets bytegenau bestätigt. D2-B01/D2-B02 geschlossen. Nachgelagerte Dokumentation darf separat regulär committed/gepusht werden; Tag nicht verschieben. **Website separat beauftragt, keine Website-Dateien oder Deployments.** Produktive Instanz und Benutzerdaten unverändert lassen. Frühere Freigabehalte/NO-GOs unten sind historische Stände.


> Aktueller Auftrag 08.12.2026: 07C.3 akzeptiert; lokale Integration und Release-Vorbereitung **2.8.0** ausdrücklich freigegeben. Vollständiger Featurestand per Fast-forward lokal in `master` integriert (194b9a3), origin/master durch Fetch/Serverabgleich auf 5ffe617 bestätigt. [07D.1](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) · [07D.2](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md). Frühere Halte-/Versions-/Branchangaben unten sind historische Phasenstände. **Keine Veröffentlichungsfreigabe**; nach lokaler Vorbereitung auf 07D.3 warten. Android unverändert 1.1.7, produktive Instanz unverändert weiterlaufen lassen.


> Aktueller Endstand 07C.3 (07.12.2026), Commit `9ec4f4f`: **CONDITIONAL GO** für den später gesondert freizugebenden regulären Release-Abschluss 07D. C-B01 als verursachender Programmfehler und C-H01 im freigegebenen Recovery-/Betriebsumfang geschlossen; kombinierte persönliche Abnahme 5/5. Historische Statistikrettung 07C.1C zurückgestellt und keine Release-Voraussetzung. Keine neue Produkt-/Architekturänderung. Frühere offene Statusangaben unten sind historische Phasenstände. [Endbericht](QUICKLAUNCHER_20_PHASE_07C3_REPORT.md) · [Gitplan](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md) · [persönliche Übersicht](QUICKLAUNCHER_20_PERSONAL_ACCEPTANCE_OVERVIEW.md). 07D noch nicht begonnen; vorgeschlagen 2.8.0, Version unverändert.


> Stand 07.12.2026: **07C.1B produktiv technisch und persönlich 5/5 abgenommen.** Beide normalen Benutzerstarts, reguläres Beenden, zusätzliche ruhende Aufnahme und Neustartvergleich erfolgreich. **C-B01 hinsichtlich des Programmfehlers und C-H01 hinsichtlich der freigegebenen neuen Recovery-Architektur/des regulären Betriebs geschlossen.** Unterbrochene persönliche 07C.2C-Restabnahme abgeschlossen. Keine historische Statistik repariert. OLE-Automationsfehlschlag bleibt akzeptierte Testeinschränkung, VM-Neustart fehlt weiterhin; keine physische Stromausfallsicherheit oder nicht vorhandene Hardware-/DPI-Abnahme behaupten. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_07C1B_PRODUCTION_ACCEPTANCE_REPORT.md). Aktueller Haltepunkt: keine Folgephase oder Git-Integration ohne neuen Auftrag; ältere offene Vorbereitungs-/Unterbrechungsangaben sind historisch.

> Aktueller technischer Stand 07.12.2026: Produktiver Recovery-Metadatenübergang erfolgreich, Launcher-Bestand unverändert; persönliche Kurzabnahme wegen Statistikbefund unterbrochen. C-H01 und C-B01 offen. Ältere Vorbereitungs-/Freigabeaussagen unten sind historische Stände. [Übergangsbericht](QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md).

> Verbindlicher Folgeauftrag 07C.2C, 07.12.2026: 07C.2B persönlich 9/9 einschließlich nativer Drag&Drop-Praxis und vier alter 07C-Punkte abgenommen. Automatisierter OLE-Timeout bleibt fehlgeschlagen, als Testeinschränkung akzeptiert; keine weitere OLE-Suche. Abrupter VM-Neustart bleibt fehlender Nachweis, ist kein verpflichtendes Release-Kriterium mehr. Bestehende Tests/Assertions und Prozessabbruch-/Integritäts-/Persistenz-/Recovery-Nachweise erhalten. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten. Autorisiert sind Sicherung des abgenommenen Stands und Vorbereitung des regulären einmaligen Produktivübergangs, **keine reale Umstellung oder Altbeleglöschung**. C-H01 noch nicht endgültig schließen; C-B01 separat offen; 07C.3/07D gesperrt. Frühere offene persönliche Kriterien unten sind historische Vorabstände.

> 07.12.2026 – Phase 07C.2B: Variante B und R20-N1–N3/R21-N1–N3 sind ausdrücklich zur isolierten Umsetzung freigegeben: begrenztes Journal, zwei selbstständige Checkpoints, profilgebundene Sicherungen und kontrollierte wiederaufnehmbare Belegfreigabe ersetzen die Pflicht zur ewigen Vollhistorie. D01–D12 und Dokument-Schema 2 bleiben unverändert. Historische R20/R21-Abnahme bleibt gültig, neue Architektur technisch/persönlich separat nachweisen. Keine produktive Umstellung; 07C.3/07D gesperrt, C-B01 offen. [Verträge und Vorschlag](QUICKLAUNCHER_20_RECOVERY_SIMPLIFICATION_PROPOSAL.md#6-konkrete-anforderungsänderungen-zur-ausdrücklichen-freigabe).


> Verbindlicher Stand 06.12.2026 – Phase 07C: Phasen 01–06 und 07A/B persönlich abgenommen (A 4/4, B 11/11). R20/R21 mit technischen und persönlichen Nachweisen geschlossen; Abschlusscommit `b2d8343`. Die technische Gesamtabnahme bewertet den Gesamtstand als **NO-GO für 07D**: ungeklärter produktiver Statistikbefund und langfristig überlinearer Archiv-/Validierungsaufwand. Begrenzte Launcher-Korrekturen und Testharness-Absicherung sind uncommittet/unstaged. Keine produktive Instanz durch den Agenten starten/beenden, keine produktive Recovery oder Bereinigung. [07C-Bericht](QUICKLAUNCHER_20_PHASE_07C_REPORT.md), [Nachweismatrix](QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [Release-Entscheidung](QUICKLAUNCHER_20_RELEASE_READINESS.md), [verpflichtender späterer Git-Abschluss](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md). Frühere zeitbezogene Statusangaben unten sind historische Phasenstände; aktuelle Freigaben werden ausschließlich hier und in den verlinkten Berichten geführt.


> Aktuell: Phase 07A/B persönlich vollständig abgenommen: Bereich A 4/4, Bereich B 11/11. R20 und R21 sind mit 4.504 technischen Release-Checks, 305 Debug-Checks und persönlicher Abnahme als Recovery-Release-Gates geschlossen. Dies ist keine öffentliche Release-Freigabe; Phase 07C ist zur kritischen technischen Gesamtabnahme beauftragt, 07D und Veröffentlichung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.
>
> [Phase-04-Bericht](QUICKLAUNCHER_20_PHASE_04_REPORT.md) · [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_04_ACCEPTANCE_PREPARATION_REPORT.md) · [Wechselbericht](QUICKLAUNCHER_20_PHASE_04_ACTIVATION_REPORT.md) · [kompakter Abnahmeplan](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md).

## Historische Phase-00-Basis und fortgeschriebene Planung

Ausgangsbefunde und damalige Freigabegrenzen im folgenden Text sind historisch. Spätere, noch nicht beauftragte Phasen bleiben Planung; aktuelle Freigaben stehen oben.

**D01–D12: jeweils freigegeben.** Die bisherigen Empfehlungen gelten als verbindliche Produktentscheidungen; die aufgeführten Zeitpunkte bezeichnen die Implementierungsabhängigkeiten.

Stand: 05.12.2026. Verbindlicher Funktionsumfang aus dem Phase-00-Auftrag; konkrete Architektur bleibt Freigabevorschlag.

| ID | Anforderung / überprüfbares Ergebnis | Phase | Testgruppe |
|---|---|---|---|
| R01 | `+ Neu` bietet Einzelstarter, Ordner und Multistarter; bestehende Bedienwege bleiben zugänglich | 03/04 | UI |
| R02 | Einzelstarter starten Programme, Dateisystemordner, HTTP/HTTPS; bestehende Dateien und `.lnk` bleiben nutzbar; Name/Icon, optionale Parameter und Arbeitsverzeichnis | 01/04 | START, REG |
| R03 | Benannte Ordner enthalten alle drei Typen einschließlich Unterordner; automatische Vorschau oder eigenes Icon | 03 | TREE, ICON |
| R04 | Temporäre zusammenhängende Mini-Fensterkaskade für Unterordner; Root und Eltern bleiben sichtbar, automatische Größe/Scrollen, freie Monitorfläche, kein persistierter Mini-Zustand | 03/03D/03E | UI, DPI |
| R05 | Internes Drag & Drop: hinein, heraus und umsortieren; gezieltes Ablegen eines Einzelstarters auf einen anderen erzeugt Ordner; klare Unterscheidung zum Umsortieren | 03 | DND |
| R06 | Zyklen, Selbstziele und ungültige Strukturen werden vor jeder Änderung abgewehrt; Kontextmenüs verwalten alle Typen | 01/03 | TREE, TX |
| R07 | Multistarter: Name/Icon, beliebig viele eigenständig gespeicherte Startaufträge, Programme/Ordner/URLs, individuelle Argumente/Arbeitsverzeichnisse | 04 | MULTI |
| R08 | Ein Klick startet geordnet; optionale Wartezeit, zuverlässige Already-running-Prüfung, Fehlerstrategie, verständliche Fehlschläge und Tooltip-Übersicht | 04 | MULTI, START |
| R09 | Asynchron ohne UI-Blockade, Schutz vor parallelem unbeabsichtigtem Wiederholungsstart; eigener Konfigurationsdialog im vorhandenen Design | 04 | MULTI, UI |
| R10 | Keine künstliche Instanzgrenze; stabile Widget-ID, eigener Name, Inhalte/Reihenfolge, Position/Größe, Darstellung, Icon-Größe, optional unsichtbarer Titel | 02 | INST, DPI |
| R11 | Erstellung über Widget-Verwaltung und vollständige Duplizierung mit neuen IDs | 02 | INST, ID |
| R12 | „Als eigenständiges Widget auslagern“ verschiebt Ordnerinhalte vollständig, entfernt Quellordner und übernimmt Namen; sichtbare Position, ausfallsicher | 05 | CONVERT, TX |
| R13 | „Als Ordner in anderes Widget verschieben …“ übernimmt Quelltitel/Inhalte und entfernt Quelle erst nach Erfolg; Selbstziel ausgeschlossen, ohne Ziel deaktiviert | 05 | CONVERT, TX |
| R14 | Drag ohne Modifikator verschiebt; Strg+Drag kopiert; Esc bricht ab. Modifikator während Drag wechselbar, eindeutiges Copy-/Move-Feedback. Innerhalb eines Widgets, zwischen dessen Minis und unabhängigen Widgets; tiefe Ordner-/Multi-Kopien mit neuen IDs; Ordnerauflösung nur nach tatsächlicher Entfernung | 06 | DND, TX, TREE, ID |
| R15 | Farben, Rahmen, Transparenz, Glow und Programmicons bleiben; Ordner/Multistarter unterscheidbar; Menüs/Dialoge passen zum Bestand | 02–07 | UI, REG |
| R16 | DE/EN vollständig; bestehende Skalierung, Positionierung, Darstellung und DPI erhalten; Name „Schnellstarter“ bleibt allgemeine Widget-Bezeichnung | alle | L10N, DPI |
| R17 | Automatische idempotente Migration bewahrt sämtliche Einträge, Namen, Icons, Ziele, Reihenfolge, Position, Geometrie und Einstellungen; Backup/Restore | 01 | MIG |
| R18 | Kein Datenverlust bei ungültigen Konfigurationen, Save-/Ressourcenfehlern oder gescheiterten Moves; Neustart stellt bestätigten Zustand her | 01–07 | SER, TX, REC |
| R19 | Phase 00 ausschließlich Dokumentation, eigener Branch, keine Benutzer-/Produktivänderung, kein Push/Merge/Versionswechsel; Halt vor Phase 01 | 00 | DOC |
| R20 | Sichere Journal-Kompaktierung/Archivierung/Checkpoint-Fortführung vor öffentlichem Release; keine dauerhaft unauflösbare Sperre an 4096; alle Schutzverträge erhalten | 07 | TX, REC, REG |
| R21 | Verständlicher Diagnose-/Wiederherstellungsassistent vor öffentlichem Release; gewöhnliche Fälle ohne Codex/Registry-/Journalmanipulation, fail-closed und ohne stillen Datenverlust | 07 | REC, UI, L10N, REG |

## Begriffe und Kompatibilitätsvertrag

Ein **Dateisystemordner als Startziel** öffnet Explorer. Ein **Launcher-Ordner** organisiert Elemente im Widget. Ein **Startauftrag** enthält seine Konfiguration selbst und referenziert keinen Einzelstarter. Gleiche Zielpfade in zwei absichtlich angelegten Elementen sind zulässig; doppelte Identitäten sind es nicht. „Beliebig viele“ bedeutet keine Produkt-Kapazitätsgrenze, bei endlichen Rechnerressourcen und kontrolliert gemeldeten Ressourcen-/Dateigrößenproblemen.

Erhalten werden alle bisher unterstützten Funktionen und alle im Altformat vorhandenen Informationen. Ein Update kann keine früher vom alten Parser bereits verworfenen und überschriebenen Daten rekonstruieren. Ein alter Programmstand kann neue Elementtypen nicht vollständig lesen; verlustfreies Downgrade erfordert Sicherungswiederherstellung statt Projektion neuer Daten in eine flache Liste.

## Offene Benutzerentscheidungen mit Empfehlung

| ID | Entscheidung | Empfehlung / spätester Zeitpunkt |
|---|---|---|
| D01 | Formatwechsel und Downgrade | Neuer Registry-Wert für das V2-Gesamtdokument, Altwert unangetastet, expliziter Restore für Downgrade. Vor 01 freigeben |
| D02 | Beschädigte Altbestände, doppelte/leere IDs | Rohdaten sichern; IDs anhand persistiertem Migrationsplan reparieren, nicht darstellbare Datensätze erhalten/quarantänisieren und melden; keine stille Kürzung. Vor 01 |
| D03 | Bestehende 100er-Eintragsgrenze | Für V2 entfernen; nur dokumentierte Schutzbudgets gegen beschädigte/übermäßig große Eingaben, keine Abschneidung. Vor 01 |
| D04 | Größe und Icon-Skalierung | Layout in logischen Pixeln; unabhängige Breite/Höhe mit Scrollen, Altmodus für geometrisch identische Migration; zulässige Icon-Werte anhand Designprobe festlegen. Vor 02 |
| D05 | Titel ausgeblendet und Ordnernavigation | Root-Titel darf fehlen; innerhalb eines Ordners bleiben Zurück und Ordnername sichtbar. Vor 03 |
| D06 | Ordnererstellungsgeste | Mittelzone mit Verweildauer/markiertem Ordner-Preview, Randzonen für Einfügen; konkrete Zeiten/Flächen im Prototyp abnehmen. Vor 03 |
| D07 | Multistart-Fehler und Wartezeit | Standard bei Fehler fortsetzen und am Ende berichten; Alternative abbrechen; Delay nach jedem abgearbeiteten Nicht-Endauftrag, auch bei Skip/Fehler mit Fortsetzen. Vor 04 |
| D08 | Laufende Aufträge bei Widget-Löschung/App-Ende | Neue Aufträge abbrechen, gestartete Prozesse nicht beenden; Änderung während Lauf betrifft erst nächsten Lauf. Vor 04 |
| D09 | Startparameter für Shell-Ziele | Separate Parameter/WorkingDirectory für direkt identifizierbare Programme; `.lnk` standardmäßig eingebettet belassen, URLs/Ordner ohne wirkungslose Felder. Andere URI-Schemata nicht ungefragt ergänzen. Vor 04 |
| D10 | Fehlerbericht und Already-running-Unklarheit | Unbekannt bedeutet starten; zusammengefasster Bericht mit Auftrag/Fehlergrund, keine vertraulichen Argumente im Log. Vor 04 |
| D11 | Darstellung bei Konvertierung | Ausgelagerter Ordner erbt Quellstil/Icon-Größe, Name wird Titel; beim Einlagern Inhalte bewahren, Quell-Widgetdarstellung als Metadaten für spätere Auslagerung erhalten. Vor 05 |
| D12 | Änderungen während geöffneter Einstellungen | Inhalte/Struktur sofort speichern; Präsentation per Instanz verwerfbar. Neu/Entfernen/Duplizieren als explizite sofortige Strukturaktion kennzeichnen. Vor 02 |

Die Empfehlungen sind zur Planung ausreichend, ersetzen aber keine Freigabe. Technische Empfehlungen mit Auswirkungen auf die geforderte vollständige Abwärtskompatibilität sind vor Implementierung zu bestätigen.

## Verbindliche Release-Gates für Phase 07 (Freigabe 02C)

- **R20 – Sichere Journal-Fortführung:** Vor öffentlichem Release eine sichere
  Kompaktierungs-, Archivierungs- oder Checkpoint-Fortführung implementieren und
  prüfen. Die Grenze von 4096 Transaktionen darf im regulären Betrieb keine
  dauerhaft unauflösbare Schreibsperre verursachen. Sicherheits-, Backup-,
  Revisions- und Herkunftsverträge bleiben vollständig erhalten.
- **R21 – Benutzerfreundliche Wiederherstellung:** Vor öffentlichem Release ein
  verständlicher Diagnose-/Wiederherstellungsassistent für unaufgelöste
  Transaktionen und vergleichbare Startsperren. Gewöhnliche Fälle müssen ohne
  Codex, manuelle Registry-Bearbeitung oder Manipulation von Journaldateien
  behandelbar sein; Fail-closed und kein stiller Datenverlust bleiben verbindlich.

Gesonderte Freigabe für Phase 07A/B liegt vor; R20/R21 sind isoliert umgesetzt, persönliche Abnahme und vollständiger Release-Nachweis noch offen. Release-Abnahme benötigt automatisierte Budget-/Crash-/Retention-/
Herkunfts-/Recovery-Nachweise und persönliche Bedienungsprüfung beider Gates.

## Phase 03D: aktuelles Ordnerkonzept

Ordner öffnen einen temporären Mini-Schnellstarter; das Hauptwidget bleibt voll sichtbar auf Root. Ein Mini je Hauptwidget, ohne persistierte Widget-ID, Position oder eigene Darstellung. Freie Arbeitsfläche oberhalb, alternativ unterhalb/seitlich, begrenzt automatische Größe und Scrollen. Fehlt Platz, erscheint ein Hinweis statt einer Überdeckung. Stil, Farben, Transparenz, Icongröße und ShowNames stammen vom Hauptwidget. Unterordner und Zurück navigieren nur im Mini.

Programmstart, Außenklick, Escape, Fokuswechsel, erneuter Ordnerklick und Owner-Disable/Delete/Dispose schließen das Mini. Drag und Dialog blockieren vorzeitiges Schließen. Root und Mini teilen dieselbe Drag-Sitzung, die Quelle behält Capture und das Ziel zeichnet Feedback; unabhängige Widgets bleiben Phase 06.

Nur Reduktion von zwei auf ein direktes Kind durch Herausziehen oder Löschen ersetzt den betroffenen Ordner am Parent-Slot durch das verbleibende Element samt Unterbaum. Move und Auflösung sind eine atomare zentrale Transaktion. Keine globale Normalisierung: neue leere und erstbefüllte Ordner bleiben erhalten. Abbruch/Speicherfehler hinterlassen keine Teilzustände. Schema 2 und D12 bleiben unverändert.

Ordner-Duplizieren kopiert nur den Unterbaum direkt neben das Original, mit neuen IDs und lokalisiertem Kopienamen. Gemeinsame Ressourcen bleiben erhalten. Widget-Duplizieren steht ausschließlich im Widget-Kontextmenü.

Jede neue Drag-Geste bezieht eine frische bestätigte Binding-Version; die laufende Geste bleibt strikt revisionsgebunden. Vor modalen Dialogen werden Capture, Timer und Hover gelöscht. Der Abschluss läuft über den langlebigen Root, auch wenn die Auflösung das Quellpopup bereits geschlossen hat.

## Verbindliche Ergänzung Phase 03E

- Einfacher Leerflächenklick im zugehörigen Hauptwidget schließt dessen ganze Mini-Familie; Widget-Move, Resize, Drag, Scrollbar, Einträge und Bedieneinrichtungen lösen dies nicht aus.
- Unterordner öffnen weitere Minis, Eltern bleiben sichtbar; Zweigwechsel und Schließen nur im betroffenen Unterzweig, Escape tiefste Ebene, Start/Außenklick ganze Familie. Keine künstliche Zwei-Ebenen-Grenze, keine verwaisten Fenster/Timer/Abonnements.
- Interne Moves zwischen sämtlichen offenen Ebenen und auf geschlossene Ordner; Zyklen und unabhängige Familien ausgeschlossen. Zentraler Writer, gezielte atomare 2→1-Auflösung und strikte Versionsprüfung unverändert.
- Mini-Löschen betrifft ausschließlich den angezeigten Ordner: Leerbestätigung oder bei Inhalt drei Optionen mit Name und direkter Anzahl. Einträge verschieben als sichere bevorzugte Aktion erhält Reihenfolge, IDs, Ziele, Icons und Unterbäume am alten Parent-Slot. Löschen samt Inhalt entfernt nur Launcher-Knoten. Abbruch/Persistenzfehler erhalten Daten und Fenster, keine Ressourcenbereinigung.

## Verbindliche Ergänzung Phase 03F

- Alle Launcher-Dialoge einschließlich Add/Edit, Ordner/Combine, Symbol-/Datei-/Ordnerwahl, Verwaltung, Bestätigungen und Hinweise liegen vor ihrer gesamten Familie; explizite Owner auch bei Schachtelung.
- Nur temporäre Änderungen am TopMost-Band der betreffenden Familie; ursprüngliche Hierarchie und Fokus nach Save/Cancel/Fehler wiederherstellen, keine unbeabsichtigte Mini-Schließung oder Beeinträchtigung unabhängiger Fenster.
- Einheitliche Ordnerentfernung über alle fünf Zugriffswege. Leer abbrechbare Bestätigung; gefüllt Übernahme/Löschen/Abbrechen mit Übernahme als sicherem Standard. Atomare Übernahme am bisherigen Slot mit unveränderten IDs/Reihenfolgen/Unterbäumen/Ressourcen. Keine echten Zieldateien löschen.
- Schema 2, D12 und R20/R21 unverändert. Isolierte native Owner-/Z-Order-/Fokusprüfungen und tatsächliche synthetische Renderings; keine produktive Aktivierung.

## Phase 04A/B/C – aktueller Nachweisstand

R01/R07–R09 und D07–D10 sind gemeinsam isoliert umgesetzt: aktiver Multi-Eintragstyp, Editor und Auftragsliste, alle fünf Zieltypen, immutable bestätigte Laufkopie, D07-Delay, Continue/Abort, ID-basierter Running-Guard und unabhängige Läufe, dreistufige pfadbezogene Prozessprüfung, D08-Abbruch ohne Prozessbeendigung. UI/Dialogs und Ressourcenhaltung verwenden die bestehenden Sicherheitsverträge. Keine privaten Argumente/Pfade in Ergebnisprotokollen. Multi- und Job-IDs bei Kopien neu; Schema 2 unverändert. Isolierte Umsetzung freigegeben; ausdrücklich freigegebener Wechsel, technische Launcher-Startprüfung und persönliche produktive Gesamtfreigabe abgeschlossen. Externe Datei- und Shell-/Startmenü-Drops in der Multistarter-Auftragsliste einschließlich Speichern/Abbrechen und tatsächlicher Programmstarts sind zusätzlich bestätigt. R20/R21 bleiben Release-Gates. Historisch zunächst nur 05.0 beauftragt; inzwischen 05A/B/C separat beauftragt und isoliert umgesetzt, Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.


## Abschluss Phase 04 und Auftrag Phase 05.0

Die persönliche produktive Gesamtfreigabe von Phase 04 ist erteilt. Externe Datei- und native Shell-/Startmenü-Drops im Jobeditor, Speichern/Abbrechen und tatsächliche Programmstarts sind durch den Benutzer bestätigt. Ergänzend enthalten: vollständige Sprachressourcen und isoliert geprüfter aktivierter Skip-Standard für neue Aufträge; bestehende Werte bleiben erhalten. Siehe QUICKLAUNCHER_20_PHASE_04_COMPLETION_REPORT.md. Phase 05.0 integriert V2 in den regulären parameterlosen Start einschließlich F5/Strg+F5, ohne private Aktivierungsdateien und unter Erhalt sämtlicher Schutzverträge. Die damalige Sperre der Umwandlungsfunktionen ist durch den anschließenden Auftrag 05A/B/C aufgehoben; Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.


## Phase 05.0 – umgesetzte reguläre Startintegration

Siehe [Phase-05.0-Bericht](QUICKLAUNCHER_20_PHASE_05_0_REPORT.md). Alle normalen Startwege verwenden V2 ohne manuelle Parameter. Vorhandene migrierte Profile: geschützter Originalplan, ursprünglicher Ressourcenpfadkontext und bestehende Format-2-Recovery-Bindung werden validiert; keine private Freigabedatei gelesen. Neuinstallation: native, profilgebundene Ursprungs-/Abschlussbelege ohne künstliche Migration. Echte Legacy-Erstübernahme erst nach genauer Vorschau und Bestätigung in der Anwendung. Fehlende/unklare V2-/Recovery-Belege bleiben gesperrt, kein Fallback/Reset/Remigration. Modell bleibt Schema 2; zentraler Writer, Backup, Ressourcenhaltung und Single-Instance-Gate erhalten. Testprofile und Testdiagnosen strikt isoliert. Phase 05.0 persönlich vollständig abgenommen (7/7), Commit aab8696. Phase 05A/B/C anschließend persönlich vollständig abgenommen (14/14), Commit 39f56e0. Die damalige Phase-06-Sperre ist durch den Folgeauftrag aufgehoben; Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt.

## Phase 05A/B/C – bidirektionale Umwandlungen, persönlich abgenommen

Phase 05.0 ist persönlich mit 7/7 Punkten abgeschlossen und als `aab8696` gesichert.
Beide Umwandlungen sind gemeinsam umgesetzt und persönlich mit 14/14 Punkten abgenommen. Regulärer Entwicklungsstart ohne Aktivierungsparameter, kein separater
Kandidat. Siehe [Bericht](QUICKLAUNCHER_20_PHASE_05_REPORT.md) und
[persönliche Checkliste](QUICKLAUNCHER_20_PHASE_05_MANUAL_ACCEPTANCE.md).

R12/R13 und D11: vollständige Inhalte einschließlich Job-IDs, Reihenfolge, Ziele,
Argumente und Ressourcen werden in genau einer revisionsgebundenen zentralen
Strukturtransaktion verschoben. Neue Hüllen erhalten neue IDs. Folder→Widget
übernimmt bestätigte Herkunftsdarstellung, sonst Quellwidgetdarstellung, aktiviert
das neue Widget und platziert es auf der aktuellen Arbeitsfläche. Widget→Folder
bietet andere geeignete Widgets (auch deaktivierte, gekennzeichnet) und tiefe
Zielordner; Vorschau und editierbarer Name, Abbrechen ohne Änderungen. Die Quelle
wird erst nach bestätigtem Commit entfernt/geschlossen. Gezielte 2→1-Auflösung
betrifft nur tatsächliche Entfernung; neu erzeugte leere/einzelne Ordner bleiben.

D11-Befund: bisherige OriginPresentation/OriginGeometry reichen für Aussehen und
Größe, aber nicht für ursprüngliche Widget-ID, Titel, Aktivierung, Sperre,
Erweiterungseigenschaften und ein beim Hüllenwechsel unsichtbares Ordnericon.
Kompatible optionale `Conversion`-Metadaten mit eigenem `FormatVersion=1` ergänzen
diese Informationen, ohne SchemaVersion 2 anzuheben oder Altbestände zu migrieren.
Fehlende Metadaten bleiben beim Schreiben ausgelassen. Provenienz ist keine aktive
Identität; Wiederherstellung erzeugt eine neue Hülle. Herkunft bleibt begrenzt,
keine rekursiv wachsende Historie. Unbekannte Erweiterungsdaten und Metadatenicons
sind in Ressourcenschutz, Backup und expliziter Ressourcenwiederherstellung enthalten.
Ältere Builds sind nach Nutzung der neuen Metadaten kein freigegebener verlustfreier
Schreib-/Rückkehrweg; keine automatische Rücksicherung.

D08 bleibt unverändert: Umwandlung eines Widgets mit aktiver Snapshot-Folge wird
verständlich gesperrt, auch wenn nur ein Unterordner betroffen ist. Reservierung
und Startschutz verwenden dasselbe Runner-Gate; kein Start während des Commits.
Läufe im unveränderten Zielwidget laufen weiter. Keine Programmbeendigung.
Bestätigte Publikation steuert Fenster-/Mini-Abgleich, unklare Speicherung bleibt
gesperrt nach dem bestehenden Recovery-Vertrag. Beide betroffenen Fensterfamilien
werden über LauncherDialogs behandelt, DE/EN/FR/ES/JA sowie Hell/Dunkel unterstützt.

Phase-05-Implementierung, Dokumentation und synthetische Vorschauen sind als 39f56e0 gesichert. Vor persönlicher F5-Prüfung lesende Bestandskompatibilität
und unabhängig verifizierte ruhende Vollsicherung. Zum damaligen Übergabestand war Phase 06 noch nicht implementiert; inzwischen separater Auftrag und isolierte Umsetzung.
Statistikbefund offen, R20/R21 unverändert verpflichtend für Phase 07.

## Persönlicher Abschluss Phase 05 und Auftrag Phase 06

Phase 05A/B/C persönlich vollständig abgenommen (14/14). Die bisherigen Abnahmehalte und Phase-06-Sperren dokumentieren den vorherigen Stand und sind durch diesen Auftrag überholt. Phase 06A/B/C/D gemeinsam beauftragt, regulärer F5-Betrieb bleibt verbindlich. Die damalige Phase-07-Sperre ist für 07A/B aufgehoben; 07C/D bleiben gesperrt; Statistikbefund und R20/R21 unverändert.

## Phase 06A/B/C/D – einheitliches Drag & Drop

R14 ist gemeinsam isoliert umgesetzt. Normales Drag verschiebt, Strg kopiert;
Modifikatoren werden während des Ziehens und erneut beim tatsächlichen Drop
berücksichtigt. Esc bricht die gesamte Sitzung ab. Hauptwidgets und eigene/fremde
Minis sind gleichberechtigte Quellen/Ziele im selben Kontext. Nativer Windows-OLE-
Pfad mit pro Geste zufälligem Sitzungsnachweis; fremde/abgelaufene interne Formate
werden verworfen und nicht in externe Importe umgedeutet. Explorer-/Startmenü-
Importe behalten ihren bestehenden getrennten Pfad. Der Klick-/Drag-Schwellwert
bleibt erhalten, kein Drag führt einen Starter aus.

Ein zentraler aggregatweiter Commit umfasst Quelle, Ziel, Ordnerbildung und
gezielte Quellordnerauflösung. Aktuelle Revision, unveränderter Quellfingerprint,
stabile Container-/Anker-IDs und gültige Zielposition werden im Writer erneut
geprüft. Keine getrennten Writes und kein Rebase alter Listenindizes. Unverwandte
Revisionen sind nur nach erneuter Identitätsprüfung zulässig. Keine No-op-Writes.
Doppelte Drop-Ereignisse werden anhand der einmal verbrauchten Sitzung gesperrt.

Move erhält Eintrags-/Job-IDs; Copy erzeugt unabhängige tiefe Inhalte mit global
neuen aktiven IDs. D11-Herkunft bleibt unverändert, sichere unveränderliche Dateien
werden weiter gemeinsam referenziert. Keine automatische Quellauflösung bei Copy.
Selbst-/Nachfahrenziele sind für Ordner bei Move und Copy verboten. Bestehende
JSON-/Objekt-/Tiefenbudgets werden vollständig validiert, niemals abgeschnitten.
Fingerprints verwenden dieselben JSON-Tiefenlimits wie das Dokument.

Die sichere Phase-05-Entscheidung wird fortgeführt: widgetübergreifendes Move ist
während einer aktiven Folge des Quellwidgets gesperrt, mit verständlicher Meldung.
Besitzerprüfung und Reservierung verwenden dasselbe Runner-Gate. Innerhalb eines
Widgets ändert sich der Besitzer nicht. Copy ist auch während eines Laufs erlaubt,
erhält neue IDs und keinerlei Fortschritts-/Resultatstatus. Kein Prozessabbruch,
D08 unverändert. Laufende Zielfolgen bleiben erhalten.

Native Move-/Copy-/Forbidden-Cursor, Plus-/Modusvorschau mit Eintragsnamen,
Einfügelinie, Ordnerziel und Ordnerbildungsrahmen geben Feedback. Relevante Mini-
Familien bleiben während des Drags erreichbar; Hover öffnet geschlossene Ordner,
ohne einen bestehenden benötigten Zweig zu ersetzen. Rand und Zentrum behalten
ihre unterschiedlichen Funktionen. Neue Ordner verwenden den bestehenden
Namensdialog und LauncherDialogs für beide betroffenen Familien; gewöhnliche
Move-/Copy-Operationen benötigen keinen Dialog. Nach Bestätigung erfolgt der
bestehende Fensterabgleich; bei Abbruch werden Capture, Cursor und Markierungen
entfernt. DE/EN/FR/ES/JA, Hell/Dunkel und vorhandene DPI-Mechanismen erhalten.

Siehe [Phase-06-Bericht](QUICKLAUNCHER_20_PHASE_06_REPORT.md) und
[persönliche Checkliste](QUICKLAUNCHER_20_PHASE_06_MANUAL_ACCEPTANCE.md).
Vor F5 aktuelle lesende Kompatibilität und unabhängig verifizierte ruhende
Vollsicherung war Voraussetzung der damaligen Übergabe. Inzwischen Phase 06 persönlich 19/19 abgenommen und als 388b997 gesichert.
Historischer Phase-06-Übergabestand: Phase 07 war noch nicht begonnen; Statistikbefund offen, R20/R21 verpflichtend.

## Folgeauftrag Phase 07A/B

Phase 06 persönlich vollständig abgenommen: 19/19 Punkte erfolgreich. Phasen 01–06 funktional persönlich abgeschlossen. Anschließend R20 (einschließlich ursprünglicher Journal-Budget-Fortführung) und R21 gemeinsam beauftragt; früherer Phase-07-Halt insoweit aufgehoben. Vollständige Gesamtabnahme und Release-Vorbereitung erst nach persönlicher Abnahme von 07A/B. Phase 07C/D bleiben gesperrt, Statistikbefund offen. Regulärer F5-Betrieb verbindlich.

## Phase 07A/B – Implementierungsstand zur persönlichen Abnahme

R20 archiviert vollständig abgeschlossene Journalsegmente vor Erschöpfung des aktiven 4096-Budgets. Geschützte Rücklesesicherung, versiegelte Dateiliste, Vorgängerhash, Profilbindung und terminaler Hash/Revision bleiben erhalten; keine Historienlöschung oder permanente Gesamtgrenze. Originaldateien bleiben unverändert. Unterbrechungen der Versiegelung/Veröffentlichung sind nur bei vollständig nachgewiesenen Zuständen fortsetzbar.

R21 diagnostiziert ohne normalen schreibenden Aggregatkontext. Die fünf Schritte Diagnose, Möglichkeiten, Sicherung, Vorschau und Ergebnis bieten ausschließlich belegte Optionen. Exakte alte/neue Transaktionen werden ausdrücklich abgeschlossen, ohne die Mutation zu wiederholen. Expliziter vollständiger Backup-Restore erzeugt einen neuen überprüften Recovery-Checkpoint mit monotoner Revision. Vor jedem Write werden Rohbestand/Belege geschützt gesichert; Wiederaufnahme verwendet denselben eingefrorenen Zielzustand. Unklare, fremde oder widersprüchliche Zustände bleiben gesperrt. Ursprüngliche native beziehungsweise migrierte Herkunft bleibt verbindlich.

Schema 2 und V2-Datenmodell unverändert; zusätzliche append-only Recovery-Metadaten. Nach einem neuen Recovery-Checkpoint ist ein alter Programmstand ohne diese Prüfung kein allgemein sicherer Rückkehrweg. Kein automatischer Restore, Reset, Legacy-Fallback oder Remigration. Gesunder Start bleibt ohne Assistent/Neuspeicherung; Zugriff über Tray oder bei belegter Startsperre unter primärem Instanzbesitz. Kein öffentlicher Testprofil-Override.

Nachweise und Grenzen: [Bericht](QUICKLAUNCHER_20_PHASE_07AB_REPORT.md), [Entscheidungsmatrix](QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md), [persönliche Prüfung A/B](QUICKLAUNCHER_20_PHASE_07AB_MANUAL_ACCEPTANCE.md). R20/R21 sind technisch umgesetzt und isoliert geprüft, jedoch noch nicht persönlich vollständig abgenommen oder öffentlich freigegeben. Keine nachträgliche Statistikreparatur. 07C/D nicht begonnen.

## Persönlicher Abschluss Phase 07A/B und Auftrag 07C

Phase 07A/B persönlich vollständig abgenommen: Bereich A 4/4, Bereich B 11/11. R20 und R21 sind mit 4.504 technischen Release-Checks, 305 Debug-Checks und persönlicher Abnahme als Recovery-Release-Gates geschlossen. Dies ist keine öffentliche Release-Freigabe; Phase 07C ist zur kritischen technischen Gesamtabnahme beauftragt, 07D und Veröffentlichung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.

## Verbindlicher Ersatzvertrag R20/R21 ab Freigabe 07C.2B

Die Freigabe vom 07.12.2026 ersetzt die Pflicht zur dauerhaften vollständigen Historie ausschließlich durch folgende Schutzverträge. Frühere Abschnitte mit Vollarchivpflicht sind historischer Altpfad. Umsetzung und persönliche Abnahme sind getrennt zu bewerten.

- **R20-N1:** Sichere Fortführung durch eigenständig validierten Checkpoint und begrenztes aktives Journal. Nur vollständig abgeschlossene, unabhängig übernommene Belege kontrolliert freigeben. Offene/unklare/widersprüchliche Belege schützen; keine permanente 4096-Gesamtsperre.
- **R20-N2:** Zwei vollständige selbstständige Generationen, unveränderlicher Ursprung, begrenzter gebundener Backupkatalog statt ewiger Vorgängerkette. Publish und Freigabe unterbrechbar und wiederaufnehmbar, keine Strukturtransaktion erneut ausführen.
- **R20-N3:** 20/256 MiB ausschließlich normaler rollierender Pool. Ursprung, Checkpointreserve und offene/unklare Daten separat erfassen/schützen. Letzten geprüften Rückkehrpunkt und benötigte Ressourcen/Leases erhalten; sichere vollständige Vorabsicherung, Quotenfehler ohne Datenlöschung behandeln.
- **R21-N1:** Restore-Zulässigkeit über aktuelle profilgebundene Basis/Katalog und vollständige Ressourcen belegen, unabhängig entbehrlicher Altquellen. Offene Writes ausschließlich exakt alt/neu abschließen.
- **R21-N2:** Verständlicher Assistent für Basis, aktive Transaktion, angebotene Backups, Übergang/Publish/Freigabe und Speicher-/Fremdzustand; Routinefälle ohne Codex oder manuelle Registry-/Journalbearbeitung. Keine unnötigen Dialoge im gesunden Betrieb.
- **R21-N3:** Abgeschlossene Recovery-Belege erst nach unabhängiger Übernahme entbehrlich; unbekannte Inhalte schützen. Restore bleibt ausdrücklich bestätigt, Ziel eingefroren, Revision monoton, Rohwerte/Quellen vor Write sichern und vor Bestätigung erneut prüfen.

D01–D12, V2-Dokumentschema und Format-2-Aktivierung unverändert. Konkrete technische Budgets und Zustände: [Checkpoint-Matrix](QUICKLAUNCHER_20_RECOVERY_CHECKPOINT_STATE_MATRIX.md). Persönliche Abnahme der neuen Verträge offen; historische AB-Abnahme nicht nachträglich umdeuten. Keine produktive Übergangsfreigabe.

## Phase 07C.2C – vorbereiteter, nicht aktivierter Produktivübergang

07C.2B persönlich 9/9 abgenommen und mit allen 45 Dateien als **a940e5b** gesichert. Vier frühere persönliche 07C-Punkte abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung; VM-Neustart bleibt fehlender, nicht mehr verpflichtender Nachweis. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten.

Der vorbereitete reguläre F5-/Ctrl+F5-/Debug-/Release-Pfad bietet den einmaligen Übergang ausschließlich bei separater profil-, bestands-, sicherungs- und buildgebundener Einmalfreigabe sowie ausdrücklicher Dialogzustimmung an. Private Entwürfe unaktiviert/offline, **keine Datei im aktiven Startpfad**. Keine reale Umstellung oder Altbelegfreigabe durch Vorbereitung oder nächsten normalen F5-Start. Zustimmung wird im eingefrorenen Publishintent und anschließend dauerhaft mit Hash in beiden Heads gebunden; Routinebetrieb danach ohne Zusatzargumente oder separate Kandidaten. Aktuelle Lockerung betrifft ausschließlich autorisierte technische Vorbereitung, kein Start/Stop produktiver Instanzen durch Agenten.

Neue 07C.2C-Implementierungs-/Test-/Dokumentationsänderungen separat uncommittet/unstaged zur Review. Konkrete Bestands-, Backup-, Ablauf-, Unterbrechungs-, Downgrade- und Performancebewertung: [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_07C2C_PREPARATION_REPORT.md), [spätere persönliche Kurzabnahme](QUICKLAUNCHER_20_PHASE_07C2C_MANUAL_ACCEPTANCE.md). C-H01 nicht endgültig geschlossen, C-B01 separat offen; 07C.3/07D gesperrt. Auf ausdrückliche produktive Übergangsfreigabe warten. Keine Installation/Versions-/Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push. Späterer vollständiger freigegebener Git-Abschluss bleibt verpflichtend.
