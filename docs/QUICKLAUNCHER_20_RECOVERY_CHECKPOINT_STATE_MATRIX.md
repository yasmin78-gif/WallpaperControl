# Recovery-Checkpoint-Zustandsmatrix – Phase 07C.2B

> Stand 07.12.2026: **07C.1B produktiv technisch und persönlich 5/5 abgenommen.** Beide normalen Benutzerstarts, reguläres Beenden, zusätzliche ruhende Aufnahme und Neustartvergleich erfolgreich. **C-B01 hinsichtlich des Programmfehlers und C-H01 hinsichtlich der freigegebenen neuen Recovery-Architektur/des regulären Betriebs geschlossen.** Unterbrochene persönliche 07C.2C-Restabnahme abgeschlossen. Keine historische Statistik repariert. OLE-Automationsfehlschlag bleibt akzeptierte Testeinschränkung, VM-Neustart fehlt weiterhin; keine physische Stromausfallsicherheit oder nicht vorhandene Hardware-/DPI-Abnahme behaupten. [Abnahmebericht](QUICKLAUNCHER_20_PHASE_07C1B_PRODUCTION_ACCEPTANCE_REPORT.md). Aktueller Haltepunkt: keine Folgephase oder Git-Integration ohne neuen Auftrag; ältere offene Vorbereitungs-/Unterbrechungsangaben sind historisch.

> Aktueller technischer Stand 07.12.2026: Produktiver Recovery-Metadatenübergang erfolgreich, Launcher-Bestand unverändert; persönliche Kurzabnahme wegen Statistikbefund unterbrochen. C-H01 und C-B01 offen. Ältere Vorbereitungs-/Freigabeaussagen unten sind historische Stände. [Übergangsbericht](QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md).

> Folgeentscheidung 07C.2C am 07.12.2026: Persönliche 07C.2B-Abnahme 9/9 abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung. Fehlender VM-Neustart bleibt dokumentierte Nachweisgrenze, ist kein verpflichtendes Release-Kriterium mehr. Kein physischer Stromausfallnachweis behauptet. C-H01 noch nicht endgültig schließen; produktiven Übergang und verbleibende Performancefragen separat vorbereiten/bewerten. Nachfolgende Messungen/Abbruchnachweise bleiben unverändert gültig, frühere Abnahmeurteile dokumentieren ihren damaligen Stand.

Stand 07.12.2026. Implementierter Detailvertrag für ausschließlich isolierte Profile. Recovery-Dateiformat 2, Dokument-Schema 2 und Format-2-Aktivierung sind drei unabhängige Verträge. Das reale Profil bleibt im bisherigen Backend.

## Budgets und Schutzklassen

| Bereich | Grenze und Begründung |
|---|---|
| Aktives Journal | 4096 abgeschlossene Transaktionen; zusätzlich 16 MiB einschließlich Intent/Completion. Vor neuem Intent 32 KiB Reserve für zwei maximal 16-KiB-Dateien gemäß bestehendem Codecvertrag. Variable Metadaten können frühere Rotation auslösen. |
| Normalbackup-Pool | 20 vollständige Pakete / 256 MiB; geschütztes Migrationsoriginal getrennt, letzte gültige Normalsicherung erhalten. |
| Dokument | Bestehende 16-MiB-UTF-8-Schemabegrenzung unverändert; exakte Rohdatei bis 32 MiB UTF-16. Keine neue Eintrags-/Widgetanzahlgrenze. |
| Basismanifest | 32 MiB: Reserve gegenüber bestehendem 4-MiB-Backupmanifestbudget für Katalog, Ressourcen und Codec-Maskierung; Dokument separat. |
| Vollständige Generation | 304 MiB = bestehende 256 MiB + bis 16 MiB zusätzliche UTF-16-Rohkosten + 32 MiB Metadaten. Einzelressource weiter maximal 64 MiB. |
| Publish-/Freigabeintent | 64 MiB; zwei Basismetadaten bei Erstübernahme plus endliche explizite Dateiliste. Überschreitung sperrt, kürzt keine Daten. |

Dauerhaft zwei vollständige Generationen, während Routineveröffentlichung drei. Erste Initialisierung erzeugt zwei vollständige Kopien desselben bestätigten Stands als identische Reserve. Vor Kopie freier Platz für neue Generationen plus Journalreserve prüfen. Bestehende Altarchive, Übergangsvorsicherung, Normalpool und laufende Backups kommen hinzu. Platzprüfung verhindert keine späteren OS-I/O-Fehler.

Ursprung, offene/ungeklärte Aktionen, unbekannte Dateien, Quarantäne und nicht sicher freigebbare historische Rohwerte gehören zu getrennten Schutzklassen. Keine Löschung dieser Ausnahmen zur Quoteneinhaltung, keine behauptete absolute konstante Profilgröße bei wachsendem Benutzerbestand. `MeasureStorage` zählt ausdrücklich das gesamte Inventar; seine Buchführung autorisiert keine Löschung.

## Persistenz- und Publikationsreihenfolge

1. Exklusiver Storezugriff, unveränderte Herkunft und bestätigter Zustand; Altprofil zusätzlich vollständig gesund und ausdrückliche Zustimmung. Vollständige Übergangsvorsicherung vor neuem Marker.
2. Eingefrorenes `publish.json` mit Profilbindung, altem/neuem Head, erwartetem Storehash, Manifest, Ressourcenhashes und exakter Freigabeliste persistieren.
3. Nutzdateien und `document.raw`, Manifest zuletzt: CreateNew, WriteThrough, Flush(true). Unabhängig erneut öffnen, Hash, Profil, Ursprung, Schema und alle Ressourcen prüfen.
4. `head0.json`, danach `head1.json` jeweils über eigene `.tmp`-Datei atomar ersetzen und erneut lesen. Nur exakt alte oder vorgesehene neue Slotwerte zulässig.
5. `published.json` bestätigen; danach separates `release.json` persistieren und Publishintent entfernen. Aktuelles Journal gehört ausschließlich zur bestätigten Basis-ID.
6. Vor Freigabe beide Generationen, den aktuellen Storeausgang gegen Basis/aktives Journal und den attestierten Katalog unabhängig validieren. Auch später hinzugekommene aktive Intents attestieren ihre Sicherungen. Referenzen aus aktuellem Store, beiden Basen, angebotenen Backups und Leases kanonisch auflösen. Jede erlaubte Datei einzeln nach Länge/Hash und ohne Reparse-/Hardlink löschen, danach ausschließlich daraus abgeleitete nachweislich leere Verzeichnisse. Freigabemanifest am Ende entfernen.

Atomarer Rename, Flush und Registry-Readback sind getrennte Grenzen. Sie beweisen keine physische Stromausfallsicherheit und keinen Dateisystem-übergreifenden atomaren Commit.

## Zustände und Nachweise

| Zustand | Verhalten / Schutz | Isolierter Nachweis |
|---|---|---|
| Gesundes Altprofil, Zustimmung verweigert | Keine Umstellung oder Altbelegfreigabe | Native und migrierte Fixtures; exakte Rohwerte, Checkbox standardmäßig aus |
| Altquelle offen, korrupt, fremd oder unbekannte Ressourcen | Sperren, bestehende Diagnose erhalten | Herkunfts-/Journal-/Ressourcenprüfungen, keine Checkpoint-Legitimierung |
| Vor Publishintent abgebrochen | Altprofil bleibt lesbar; unbekannte Übergangsdaten geschützt | Keine Benutzerdatenmutation; leeres eigenes Basisverzeichnis kein neuer Formatmarker |
| Intent vollständig, Kandidat fehlt | Exakt eingefrorenen Build fortsetzen, Quellen erneut vergleichen | Prozessabbruch nach Intent |
| Unveröffentlichte Datei ist striktes erwartetes Präfix | Nur diese intent-eigene Datei aus eingefrorener Quelle fertigstellen | Halbierte `document.raw` vor Veröffentlichung |
| Veröffentlichte Datei beschädigt | Sperren; kein automatischer Neuaufbau | Derselbe Präfixschaden nach Veröffentlichung |
| Kandidat unabhängig geprüft, Slots alt | Genau vorgesehenes Ziel veröffentlichen | Abbruch nach Payload, Manifest und unabhängiger Prüfung |
| Ein Slot neu / einer alt, gültiger Intent | Zweiten Slot auf eingefrorenes Ziel stellen | Echter Prozessabbruch, danach erneut Abbruch; Generation bleibt identisch |
| Beide Slots neu, Abschluss fehlt | Erneut prüfen und Abschluss persistieren | Abbruch nach beiden Slots, published und Confirmed |
| Slot fehlt/widersprüchlich/fremd, kein passender Intent | Diagnose/Sperre; keine Auswahl nach Zeit oder höchster Revision | Fehlender Head, fremde Bindung, widersprüchliche Heads |
| Veröffentlichung bestätigt, Altquellen unzugänglich | Neuer Start, Diagnose und angebotener Restore unabhängig davon | Exklusiv gesperrte Handles auf sämtlichen freigabefähigen Altdateien |
| Freigabe teilweise erledigt | Fehlende explizit erlaubte Datei akzeptieren; übrige Hashes/Referenzen prüfen | Echter Prozessabbruch vor/nach Löschschritt und nach Abschluss |
| Referenz oder aktive Lease auf altem Beleg | Keine Freigabe; nach Leaseende erneut prüfen | Normalpool-Lease, Punkt-Punkt-Alias, unbekannte Ressourcensemantik |
| Aktiver Write ohne Completion, Store exakt alt/neu | Nur expliziter Assistentenabschluss ohne Patch-Replay | Unterbrochene Old-/New-Ausgänge und bestehende Recovery-Gruppen |
| Prepared Backup ohne Journal, identisch zum bestätigten Iststand | Normalstart gesperrt; nur explizit geprüfter Restore darf attestieren | Unterbrochene Backupveröffentlichung, keine Strukturmutation |
| Beschädigte Sicherung / fehlende Ressource | Nicht als gesund legitimieren; nur gültige attestierte Pakete anbieten | Defektes Manifest; fehlendes gemeinsames Icon aus Backup explizit wiederherstellen |
| Restore vorbereitet / vor Write / nach Write / Readback / bestätigt | Gleiches eingefrorenes Ziel, monotone Revision, keine Wiederholung | Fehlerpunkte mit anschließender Wiederaufnahme bzw. bereits bestätigtem Ausgang |
| Zugriff auf entbehrliche Altdatei bei bestätigtem Restore verweigert | Restore bestätigt; Freigabe geschützt zurückgestellt, Hinweiscode | Keine Rücksetzung des bestätigten Dokuments |
| Unbekannter gültig aussehender Storeausgang bei ausstehender Freigabe | Alle alten Belege erhalten, keine Freigabe oder Legitimierung | Direkter synthetischer Fremdwrite; jede Whitelistdatei bleibt vorhanden |
| Platz-/Zugriffsfehler | Letzten bestätigten Stand schützen, kein Löschen geschützter Daten | Simulierter Disk-full-I/O-Fehler; echte exklusiv gesperrte Handles |
| Unbekannte/quarantänisierte historische Sicherung | Außerhalb Normalquote geschützt behalten | Gesamtinventar einschließlich ProtectedSafety exakt gezählt |

Die zehn Prozessabbruchgrenzen werden in echten isolierten Kindprozessen ohne `finally` ausgeführt. Restore-Fehlerpunkte und Disk-full sind injizierte Fehler; keine Behauptung, eine physisch volle Platte oder VM-Stromunterbrechung geprüft zu haben. Nicht einzeln instrumentierte Schreib-/Flush-Instruktionen sind keine zusätzlich behaupteten Crashpunkte. Abrupter VM-Neustart mangels verifizierter Laborumgebung offen.

## Downgrade und produktive Grenze

Zwei tatsächliche ältere Assemblies (vorheriger Phase-04-Kandidat und exakter 07A/B-Stand b2d8343) werden ohne Anwendungseinstieg mit synthetischen Profilen geprüft. Positive Altformat-Kontrollen und Sperre nach Übergang vor/nach Freigabe; sowohl Format-1- als auch Format-2-Aktivierungsvalidator. Katalog-Fence und dauerhaftes Recovery-Fence bleiben außerhalb der Freigabeliste. Marker allein gilt nicht als Nachweis.

Keine allgemeine Garantie für jede historische EXE oder unabhängige Legacy-Schreibfunktion. Ohne kompatiblen Reader keine destruktive Freigabe. Rückwechsel erfordert ausdrücklich freigegebene vollständige konsistente Profilsicherung; nach späteren Benutzeränderungen nicht allgemein verlustfrei. Keine automatische Rücksicherung, Remigration oder Reserveauswahl.

Der reale F5-/Ctrl+F5-/Debug-/Release-Pfad konvertiert keine Altprofile; Übergang und Freigabe sind technisch auf synthetische Profile begrenzt. Persönliche Nachprüfung und produktive Übergangsfreigabe offen. [Ergebnisse und Grenzen](QUICKLAUNCHER_20_PHASE_07C2B_REPORT.md).

## Ergänzung 07C.2C: regulärer einmaliger Übergang

Private Einmalfreigabe (eigene Belegversion 1, Zweck `RecoveryCheckpointTransition.v1`) ist von Dokument-Schema 2, Recovery-Dateiformat 2/Unterformat `approved-transition-v1` und bisheriger Format-2-Aktivierung getrennt. Sie wird jetzt nicht im aktiven Startpfad platziert. Fehlend/unaktiviert: kein Übergang oder Dialog. Beschädigt/veraltet/fremd: verständlicher Abbruch vor Änderungen. Exakte Typ-/Rohwerthashes, vollständiges Quellinventar und Builds vor/nach Zustimmung prüfen.

Persistierter Publishintent enthält eingefrorene Zustimmung; dauerhafter `transition-consent.json` wird vor Heads geschrieben/verifiziert. Beide Heads binden denselben Zustimmungshash. Fehlende/ausgetauschte Zustimmung sperrt; kein Rückfall auf unautorisierte Altbasis. Nach bestätigtem Übergang keine externe Freigabedatei für regulären Betrieb erforderlich. Gültiger eingefrorener Intent darf nach Prozessabbruch ohne erneute Zustimmung fortgesetzt werden; unbekannter oder korrupter Zustand bleibt geschützt. Drei echte Prozessabbrüche des freigabegebundenen Pfads zusätzlich zu bestehenden Prüfungen.

Unbekannte Dateien in Snapshot-Wrappern sowie ungeprüfte alte Aktions-Wrapper sind geschützt, nicht allein über bekannte Payload legitimieren. Vollständige einmalige Quellhashprüfung streamt Dateien ohne neue aggregierte Begrenzung historischer Schutzkopien. Bestehende Schreib-/Snapshot-/Metadatenbudgets unverändert. Ältere tatsächliche Reader vor/nach Freigabe auf synthetischen Profilen sperren; positive Altformatkontrollen verpflichtend. Keine reale Umstellung dieser Phase.
