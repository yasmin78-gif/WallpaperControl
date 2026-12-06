# Schnellstarter 2.0 – Abschlussbericht Phase 05A/B/C

Stand: 06.12.2026. **Persönlich vollständig abgenommen: alle 14 Prüfpunkte erfolgreich.** Branch `feature/quicklauncher-20-phase-05`. Die persönliche Abnahme von Phase 05.0 ist mit sieben von sieben erfolgreichen Punkten dokumentiert; die 19 zugehörigen Dateien sind separat als **`aab8696`** gesichert. Die eigentlichen Phase-05-Änderungen bleiben uncommittet und unstaged.

## 1. Umwandlungen und Bedienung

Ordner-Kontextmenüs im Hauptwidget und in beliebig verschachtelten Minis bieten „In Schnellstarter-Widget umwandeln“. Der bestätigte Ordnerinhalt wird vollständig in eine neue unabhängige, aktivierte Widget-Hülle verschoben. Name wird Titel, Kind-/Auftrag-IDs und Reihenfolge bleiben unverändert. Darstellung und Größe stammen aus vorhandener D11-Herkunft, sonst aus dem bestätigten Quellwidget; eine offene Darstellungsvorschau fließt nicht ein. Platzierung verwendet die aktuelle Monitorarbeitsfläche und vorhandene Positionssuche; auch negative Koordinaten und kleine Arbeitsflächen sind geprüft. Der Positionsanker bleibt innerhalb der Arbeitsfläche. Ein auf einer sehr kleinen Arbeitsfläche zu großes übernommenes Widget wird nicht stillschweigend verkleinert.

Das Menü des eigenständigen Widgets bietet „In Ordner umwandeln“, auch bei ausgeblendetem Titel. Der Dialog enthält andere geeignete Widgets, gekennzeichnete deaktivierte Ziele, Hauptverzeichnis und vollständige Ordnerhierarchie. Quelltitel ist als Name vorgeschlagen und editierbar; die Vorschau benennt Quelle, Wurzeleintragszahl, Zielpfad und neuen Ordnernamen. Ohne geeignetes Ziel bleibt die Aktion deaktiviert mit Erklärung. Abbrechen verändert keine Daten.

Bestätigen verschiebt sämtliche Wurzeleinträge in eine neue Ordnerhülle im ausgewählten Zielcontainer. Quellwidget und seine Mini-Familie werden erst nach bestätigter Speicherung entfernt. Zielposition, Darstellung, Aktivierung und andere Einstellungen bleiben unverändert. Neu erzeugte leere und einzelne Ordner werden nicht aufgelöst. Die bestehende gezielte 2→1-Auflösung wird ausschließlich auf den bei der Entnahme tatsächlich reduzierten Elternordner angewandt; keine Normalisierung beim Laden oder Hinzufügen.

Alle neuen Texte existieren in Deutsch, Englisch, Französisch, Spanisch und Japanisch. Vorhandenes Menüdesign, WinForms-Theming, DPI-Skalierung und Tastaturbedienung bleiben erhalten. LauncherDialogs behandelt sowohl Quelle als auch ausgewählte Zielfamilie; Fokus-/Topmost-Zustände werden nach dem Dialog wiederhergestellt.

## 2. D11 und kompatible Metadatenergänzung

Die vorhandenen `OriginPresentation`-/`OriginGeometry`-Felder deckten Darstellung und Geometrie ab, jedoch weder ursprüngliche Widget-ID, Titel, Aktivierung und Sperre noch die Erweiterungseigenschaften beider Hüllen und das temporär unsichtbare Ordnericon. Deshalb wurde eine optionale `Conversion`-Struktur mit eigenem `FormatVersion=1` ergänzt. **SchemaVersion bleibt 2**, keine Migration und keine Änderung bestehender unkonvertierter Dokumente. Fehlende Conversion-Felder werden weiterhin ausgelassen.

Gesichert werden bisherige Widget-Provenienz, Widget-/Ordner-Erweiterungen und Ordnericon. Die eigentliche Darstellung bleibt in den vorhandenen Origin-Feldern. Bei erneuter Auslagerung wird bewusst ein neues aktiviertes Widget mit aktuellem Ordnernamen und neuer Hüllen-ID erzeugt; ursprüngliche ID und Aktivierung bleiben Herkunftsangaben. Sperre und Darstellung werden wiederhergestellt. Es werden keine Inhaltskopien oder rekursiv wachsenden Historien gespeichert. Unbekannte Erweiterungsdaten bleiben unter dem bisherigen konservativen Ressourcenschutz.

Ressourceninventar, Backup und expliziter Restore berücksichtigen Metadatenicons einschließlich Neuzuordnung importierter Pfade. Dies ist isoliert durch Löschen ausschließlich eines synthetischen Fixture-Icons und anschließenden expliziten Restore geprüft. Keine produktive Bereinigung oder Rücksicherung.

Ältere Builds sind nach Nutzung der Conversion-Metadaten kein freigegebener verlustfreier Schreib-/Rückkehrweg. Die Sicherung ist keine automatische Rücksicherungsfreigabe.

## 3. Atomarität, Recovery und Snapshot-Runner

Beide Richtungen laufen strikt revisions- und fingerprintgebunden über die bestehende zentrale Writerqueue und genau einen aggregatweiten Repository-Commit. Quelle und Ziel werden zuerst vollständig validiert. Neue Hüllen dürfen mit keiner aktiven Widget-, Eintrags- oder Job-ID kollidieren. Keine Duplikation, kein Teilzustand „Quelle entfernt, Ziel fehlt“, keine eigenen Programmstarts.

Definite Fehler erhalten bestätigten Bestand und Fenster. Konflikte werden nicht still auf einen neueren Bestand umgebogen. Bei unklarem Speicherausgang bleibt der vorhandene Journal-/Recovery-Vertrag gesperrt; kein Retry, automatischer Rollback, Legacy-Fallback oder Remigration. Isoliert wurde ein tatsächlicher nativer Journalfall mit vollständigem neuen Dokument, fehlender Bestätigung und blockiertem Neustart geprüft.

Eine sichere aktive Runner-Besitzerübertragung wird nicht behauptet. Stattdessen ist die Umwandlung des gesamten Quellwidgets während einer aktiven Folge verständlich gesperrt. Start, bestätigte Besitzerermittlung und Umwandlungsreservierung teilen dasselbe Runner-Gate. Damit kann kein neuer Lauf mit alter Besitzerzuordnung zwischen Prüfung und Commit starten. Unveränderte Multistarter-IDs behalten ihren Mehrfachstartschutz. Laufende Folgen im Zielwidget werden nicht abgebrochen; Programme werden niemals beendet. **D08 bleibt unverändert.**

## 4. Automatisierte Verifikation

Neue Prüfgruppe `--launcher-05-checks`: beide Richtungen mit leeren, einzelnen und gemischten Inhalten, Tiefe bis 30, wiederholte D11-Rundläufe, genaue Bäume/IDs/Aufträge, unbekannte Eigenschaften, Metadatenressourcen und Restore, sichtbare Platzierung, ungültige/stale Ziele, ID-Kollisionen, Fehler/unklare Speicherung, laufende Quell-/Zielfolgen, Reservierung, Fensterlebenszyklus und Neustart. Reale Menüs, tatsächlicher modaler Ziel-Dialog samt Speichern/Abbrechen, fünf Sprachen, beide Themes und vier synthetische Skalierungen sind einbezogen.

Die bestehende exakte Menüprüfung wurde um den neuen Menüeintrag und dessen Position erweitert; sämtliche bisherigen Löschprüfungen einschließlich Bestätigen, Abbrechen, Fehler und Ressourcenerhalt bleiben bestehen. Keine Prüfung entfernt oder abgeschwächt. Ein erster Durchlauf erkannte die erwartete alte Fünf-Einträge-Menüannahme; danach wurde die neue Sechs-Einträge-Reihenfolge exakt geprüft. Ein zwischenzeitlicher Wiederholungsbuild war durch die noch laufende isolierte Navigation-Prüfgruppe dateigebunden blockiert; nach deren regulärem Ende erneut erfolgreich gebaut.

Ergebnisse des abschließenden Standes: **3.957 erfolgreiche Release-Prüfungen in 23 Gruppen**, zusätzlich **767 erfolgreiche Debug-Prüfungen**. Debug- und Release-Build jeweils **null Fehler / null Warnungen**. Sämtliche Tests verwenden isolierte Temp-/Registry-Fixtures und isolierte Diagnoselogs, keine realen Benutzerprogramme.

| Prüfgruppe (Release) | Bestanden |
|---|---:|
| Neue Phase-05-Umwandlungen | 371 |
| Regulärer Start 05.0 / Lokalisierung | 52 / 12 |
| Phase 04 | 332 |
| Phase 03A / B / C | 146 / 24 / 20 |
| Phase 03D / E / F | 93 / 260 / 275 |
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Widget / Website-Icons | 135 / 114 |
| Integration / Produktionshost | 92 / 46 |
| Mehrere Widgets / Darstellung | 70 / 820 |
| Completion / Bedienung | 99 / 112 |
| Shared UI / Widget-Navigation | 30 / 572 |

Unter Debug zusätzlich: Umwandlungen 371, regulärer Start 52, Lokalisierung 12 und Phase 04 332. Ein zusätzlicher erster Debug-Phase-04-Lauf lief beim isolierten synthetischen Iconimport in das bestehende 180-Sekunden-Zeitlimit. Die unveränderte vollständige Gruppe bestand bei Wiederholung alle 332 Prüfungen. Dieser einmalige Zeitlimitbefund ist damit nicht reproduziert, aber auch nicht als behobener Produktfehler bewertet; private Logs beider Läufe bleiben erhalten.

## 5. Synthetische visuelle Nachweise

Alle Aufnahmen zeigen synthetische Fixtures; keine produktiven Benutzerinhalte. Die sechs Aufnahmen wurden visuell geprüft:

| Nachweis | Vorschau |
|---|---|
| Ordner-Kontextmenü | [01-folder-context-dark.png](validation/quicklauncher-05/01-folder-context-dark.png) |
| Ausgelagertes unabhängiges Widget | [02-extracted-widget-dark.png](validation/quicklauncher-05/02-extracted-widget-dark.png) |
| Widget-Kontextmenü | [03-widget-context-dark.png](validation/quicklauncher-05/03-widget-context-dark.png) |
| Tiefer Zielordner, dunkel | [04-target-dialog-dark.png](validation/quicklauncher-05/04-target-dialog-dark.png) |
| Tiefer Zielordner, hell | [05-target-dialog-light.png](validation/quicklauncher-05/05-target-dialog-light.png) |
| Rückumwandlung im tiefen Ziel | [06-reconverted-folder-dark.png](validation/quicklauncher-05/06-reconverted-folder-dark.png) |

## 6. Lesende Bestandsprüfung und private Sicherung

Tatsächlicher Bestand zur Vorbereitung: Schema 2, Revision **67**, **ein Widget, sieben Wurzeleinträge, insgesamt 16 Einzelstarter und drei Ordner**, keine Multistarter; zwölf eindeutige verwaltete Ressourcenreferenzen, keine externen. Diese Zahlen sind ausschließlich eine aktuelle Bestandsaufnahme, kein künftiger Sollbestand. Das vollständige Rohdokument samt übrigen Widget-Werten wurde privat erfasst.

Normale Debug- und Release-Startprüflogik akzeptieren vorhandene Herkunft, Ressourcen und Recovery-Belege ohne Laufzeit-Aktivierungsparameter. Zusätzlich lesend mit dem früher freigegebenen Format-2-Beleg verglichen: identische Recovery-Bindung. Keine erneute Migration, Aktivierung oder Produktionsfactory ausgeführt.

Neue ruhende Vollsicherung: **15.667 Dateien / 2.162.713.839 Bytes**, **1.606 Verzeichnisse** einschließlich leerer Verzeichnisse, vollständige Local-/Roaming-Anwendungsdaten, Registry-Export und alle **133 nativen Werte in fünf Schlüsseln** mit Datentyp und Rohbytes. Ressourcen, Backups, geschütztes Original, Migrations-/Recovery-Belege und bisherige Aktivierungsdateien sind enthalten. Quellen und Kopien vollständig zurückgelesen; zweiter unabhängiger Hashpfad prüft beide Seiten, Verzeichnisse, native Rohdokumente, Entwicklungsbuilds, alten Kandidaten und Aktivierungskopien. Status **FullyVerified / IndependentlyVerified**. Rund **1.089 GiB** freier Speicher nach Sicherung. Private Einzelbelege bleiben außerhalb Git.

Bei Sicherung keine primäre WallpaperControl-Instanz und keine zugehörigen Profil-WebViews; auch beim abschließenden Prozesscheck null primäre Instanzen. Keine Instanz durch den Agenten gestartet oder beendet. Installierte Version **2.7.0.0**, installierter EXE-Hash und vollständiger Autostartbeleg sind vor/nach der Vorbereitung identisch. Abschließender Vergleich bestätigt identische native V2-/Legacy-Rohdokumente, alle Widget-Einstellungen, Ressourcen und Migrations-/Recovery-Herkunft in Debug und Release. Keine Benutzerkonfiguration oder Statistikdaten geändert.

## 7. Übergabe und Grenzen

Persönlicher Start ausschließlich durch den Benutzer: Visual Studio, Startprojekt `WallpaperControl`, **F5 ohne Argumente**. Neustarttest: regulär Tray → Beenden, anschließend wieder F5. Checkliste mit 14 Punkten: [persönliche Abnahme](QUICKLAUNCHER_20_PHASE_05_MANUAL_ACCEPTANCE.md). Keine Behauptung persönlicher Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen.

Phase-05-Implementierung, Tests, Dokumentation und sechs Vorschauen bleiben uncommittet und unstaged auf `feature/quicklauncher-20-phase-05`; **32 geänderte/neue Dateien, Index leer**, HEAD `aab8696`. `git diff --check` erfolgreich. Keine privaten Daten oder Aktivierungsdateien in Git. Historische generierte Vorschauen bleiben auf dem vorherigen Stand.

**Halt zur persönlichen Abnahme.** Phase 06 nicht implementiert; dessen Strg-/Move-/Copy-Vertrag bleibt ausschließlich dokumentiert. Statistikbefund separat offen, R20/R21 verbindliche Phase-07-Release-Gates. Keine Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Remigration, automatische Rücksetzung, Merge/Rebase/Push.

## Persönlicher Abschluss

Der Benutzer hat Phase 05A/B/C ausdrücklich persönlich abgenommen, alle 14 Punkte erfolgreich. Die vorherigen Angaben über uncommittete Dateien und einen Abnahmehalt beschreiben den historischen Übergabestand. Phase 05 wird jetzt vollständig gesichert; anschließend ist Phase 06A/B/C/D ausdrücklich beauftragt. Regulärer F5-Betrieb bleibt verbindlich. Keine nicht vorhandenen Monitor-/DPI-Konfigurationen als persönlich geprüft behaupten.
