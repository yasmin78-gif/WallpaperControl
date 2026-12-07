# Schnellstarter 2.0 – Phase 07C.2B: Implementierung und Nachweise

> Abschlussaktualisierung 07.12.2026 / ausdrücklicher Folgeauftrag 07C.2C: Persönliche Abnahme **9/9 erfolgreich**, einschließlich aller vier früher offenen 07C-Punkte und nativer Drag&Drop-Praxis. Automatisierter OLE-Timeout weiterhin nicht bestanden, nun akzeptierte Testeinschränkung; VM-Neustart nicht mehr verpflichtendes Release-Kriterium, fehlender Nachweis bleibt dokumentiert. Keine Garantie physischer Stromausfallsicherheit. Nachfolgender Bericht bewahrt den historischen technischen Übergabestand vor dieser Entscheidung. Produktive Umstellung weiterhin nicht freigegeben; C-H01 noch nicht endgültig geschlossen, C-B01 separat offen.

Stand 07.12.2026. **Isolierte Entwicklung, keine produktive Umstellung.** I1–I6 isoliert implementiert; I7 mit umfangreichen Nachweisen, aber noch nicht vollständig bestanden. C-H01 nicht vollständig geschlossen; C-B01 unverändert offen. Keine persönliche Abnahme behauptet, 07C.3/07D gesperrt.

## Ausgangsstand gesichert

52 vorhandene offene Dateien inventarisiert und außerhalb Git per SHA-256 erfasst. Nach Git-/Datenschutzprüfung in zwei lokalen Commits gesichert:

- `44be920`: 50 Phase-07C-Korrekturen, Testisolation, Nachweise und Dokumentation.

- `b687486`: zwei Architekturunterlagen aus 07C.2A.

Branch unverändert `feature/quicklauncher-20-phase-07`. Historische Abnahmen nicht umgedeutet; die vier persönlichen 07C-Nachprüfungen bleiben offen und sind im neuen Plan integriert. Neue 07C.2B-Änderungen bleiben uncommittet/unstaged. Keine privaten Profile, Freigaben, Rohbelege oder Sicherungen hinzugefügt.

## Architektur und tatsächlich entfallene Abhängigkeiten

`LauncherRecoveryBasis` implementiert Recovery-Dateiformat 2: separate Dokumentrohdatei, Manifest mit Profil-/Ursprungs-/Ressourcenbindung, zwei vollständige Generationen, zwei Head-Slots und bestätigter Head. Publikationsintent friert Hash, Generation, Katalog und Freigabe-Whitelist ein. Dokument-Schema 2 sowie Format-2-Aktivierung sind davon unabhängige Verträge und bleiben unverändert.

Aktives Journal gehört genau zur aktuellen Generation. Writer, normaler Start, native beziehungsweise migrierte Herkunftsprüfung und Recovery-Service wählen bei etablierter neuer Basis den neuen Pfad. `LauncherRecoveryJournal` benutzt dort keine `Archive`-/`ArchivedSegments`-/`ReadSeal`-Kette. Der Assistent ermittelt zulässige Backups aus Basisattestierungen beziehungsweise aktivem Journal, nicht aus allen historischen Generationen. Seine Quellsignatur und neue Recovery-Vorsicherung erfassen relevante aktuelle Daten statt entbehrliche Altarchive. Zugriffssperren auf sämtliche Altquellen werden gezielt geprüft.

Altleser und bisherige Archiv-/Checkpointlogik bleiben ausschließlich für noch nicht umgestellte Profile, Übergang und Diagnose erhalten. Der normale reale F5-/Ctrl+F5-/Debug-/Release-Pfad konvertiert kein Altprofil. Der Übergang ist in dieser Entwicklungsphase auf explizit isolierte Registry-/Dateiprofile und Fixture-Identität beschränkt; produktive Übergangs- und Belegfreigabe sind technisch gesperrt. Kein Produktiv-Testmodus oder Profiloverride im Anwendungseinstieg hinzugefügt.

Checkpointrotation verändert weder Dokumentrevision noch Inhalte/IDs. Ein zentraler Writer bleibt zuständig; Backup vor Write, persistiertes Intent, erneuter Quellvergleich, exakter Readback und Abschluss bleiben erhalten. `OldConfirmed` darf wiederholt dieselbe Revision bestätigen; konkurrierende neue Zweige und unbekannte Ausgänge bleiben gesperrt. Kein Replay, Reset, Legacy-Fallback oder Remigration.

## Schutzbudgets und Persistenz

- Aktives Journal: höchstens 4096 abgeschlossene Transaktionen und 16 MiB Metadaten; vor nächstem Intent 32 KiB Reserve für zwei maximal 16-KiB-Dateien.

- Normale vollständige Sicherungen: getrennt höchstens 20 Pakete/256 MiB. Geschütztes Migrationsoriginal wird dabei nicht als normales Paket gezählt und nie gelöscht. Letzte gültige Normalsicherung bleibt erhalten.

- Dokument weiterhin maximal 16 MiB UTF-8 entsprechend bestehendem Schema-Eingabeschutz, maximal 32 MiB exakter UTF-16-Rohspeicherung. Keine neue Widget-/Eintragszahlgrenze.

- Checkpointmetadaten: 32 MiB, aus bestehendem 4-MiB-Backupmanifestbudget mit Reserve für Codec-Maskierung und Katalog abgeleitet. Dokumentinhalt wird gerade nicht in dieses Metadatenbudget eingebettet.

- Checkpointgesamtbudget: 304 MiB (256 MiB vorhandenes Paketbudget + 16 MiB mögliche Mehrkosten exakter UTF-16-Daten + 32 MiB Metadatenreserve). Publikations-/Freigabeintent maximal 64 MiB. Einzelressourcen weiterhin maximal 64 MiB; ursprüngliche Recovery-Vorsicherungsgrenzen bleiben erhalten.

Zwei vollständige Generationen dauerhaft, bei Erstellung vorübergehend drei; bei erster Initialisierung zwei vollständige Kopien desselben bestätigten Stands als klar identische Reserve. Freier Platz wird vor Kopie geprüft; Schutzbudgets, OS-I/O-Fehler und Zugriffsfehler führen zu sicherem Halt, nicht zu Datenkürzung oder Löschung geschützter Ausnahmen. Ursprünge, offene/unklare Aktionen, unbekannte Dateien und aktive Referenzen bleiben geschützt. Keine absolute konstante Gesamtgröße bei wachsendem Benutzerbestand oder unbekannten Daten versprechen.

Neue Dateien: CreateNew, WriteThrough und Flush(true); Nutzdaten vor Manifest, unabhängiges erneutes Öffnen/Lesen, danach atomarer Ersatz der zwei Slots, Readback und Abschluss. Persistiertes Freigabemanifest ist vom Publikationsintent getrennt: bereits unabhängige Daten bleiben ohne Altquellen lesbar, auch wenn Belegfreigabe noch aussteht. Vor jeder Freigabe aktuellen Store erneut gegen die bestätigte Basis und das aktive Journal prüfen; ein gültig aussehender unbekannter Schreibausgang sperrt sämtliche Altbelegfreigabe. Auch spätere aktive Intents tragen Backup-Attestierungen bei; aktuelle Store-Ressourcen zusätzlich schützen. Freigabe nur einzelner nach Größe/Hash geprüfter Dateien und anschließend nachweislich leerer Verzeichnisse. Keine rekursive Löschung. Fehlende bereits freigegebene Dateien werden bei Wiederaufnahme akzeptiert; fremd geänderte Dateien bleiben stehen.

Strikt passende Präfixe eines intent-eigenen **unveröffentlichten** Stagingobjekts dürfen aus der eingefrorenen Quelle fertig geschrieben werden; publizierte beschädigte Dateien werden nicht automatisch repariert. Keine Aussage über physische Stromausfallsicherheit. Ein geeignetes VM-Neustartlabor steht nicht als verifizierte Testumgebung zur Verfügung; abrupter VM-/Stromausfallnachweis bleibt offen.

## Ressourcen, Backups und Recovery

Checkpointgenerationen enthalten benötigte verwaltete Ressourcen selbstständig. Normalbackups bleiben vollständige Pakete; ihre Zugehörigkeit bindet Manifest-/Rohwerthash, ID, Revision und Profil. Gleichrevisionige OldConfirmed-Beziehungen überleben die Übernahme. Aktuelle Daten, beide Basen, angebotene Backups und aktive Leases verhindern Freigabe benötigter Belege. Unbekannte Ressourcensemantik wird nicht als entbehrlich interpretiert.

Der bestehende fünfstufige Assistent verwendet den neuen Backendpfad. Expliziter Restore friert Ziel und Rohsicherung vor Write ein, importiert fehlende Ressourcen aus attestierten Paketen und erzeugt monotone neue Revision mit selbstständiger Basis. Unterbrochene Aktionen nehmen dasselbe Ziel wieder auf. Abgeschlossene neue Recovery-Sicherungen erhalten eine Abschlussquittung und werden erst nach Übernahme in eine weitere unabhängig bestätigte Basis freigabefähig; offene oder unklare bleiben bestehen. Keine unendliche neue Quittungshistorie als Ersatz für Archive.

Der bestehende Assistent erklärt zusätzlich die neue Schutzbasis, die aktive Journalanzahl sowie ausstehende Veröffentlichung oder Belegfreigabe. Ungeprüfte oder gesperrte Daten werden dabei nicht als bestätigt bezeichnet; fehlgeschlagene Zusatzdiagnostik darf den ursprünglichen Speicher-/Sicherheitsbefund nicht überdecken.

Ein einmaliger lokalisierter Hinweis mit ungekreuzter Zustimmung verhindert die erste Altbelegfreigabe ohne explizite Entscheidung. Dialog nach bestehender WinForms-/Theme-/DPI-/Owner-Sprache; Deutsch/Englisch sowie bestehende übrige Sprachen ergänzt. Gesunde bereits umgestellte Fixtures rotieren ohne Dialog. Separater synthetischer Vorschauhost für die persönliche Prüfung, kein produktiver Übergangsbutton aktiviert.

## Kompatibilität und Downgrade

Eine Katalogsperre wird durch tatsächliche ältere ausführbare Assemblies geprüft, nicht nur durch neuen Marker behauptet. Separater Reflektions-Prüfprozess ruft deren alten Validator ausschließlich mit synthetischen Profilen auf, ohne deren Anwendungseinstieg zu starten. Phase-04-Kandidat und aus exaktem Commit `b2d8343` separat gebauter 07A/B-Stand akzeptieren jeweils den gesunden Ausgangszustand und verweigern ihn nach Übergang vor sowie nach Freigabe. Alte Format-1-Aktivierung wird zusätzlich durch weiterhin vorhandene Recovery-/Formatbelege begrenzt; keine umfassende Kompatibilität zu jedem jemals veröffentlichten EXE-Stand behaupten.

Installierte 2.7.0 wird nicht gestartet oder verändert. Sie versteht V2 ohnehin nicht; keine Behauptung, neue Metadaten könnten jede unabhängige Legacy-Schreibfunktion einer alten Anwendung verhindern. Alte separate Kandidaten bleiben erhalten. Rückkehr nur nach gesondert bestätigtem vollständigem konsistentem Profilrestore; spätere Änderungen sind dann nicht allgemein verlustfrei rückführbar. Kein automatischer Downgrade.

## Prüfungen und Messungen

Die Ergebnisse sind mit Logs und Rohwerten abgeglichen. Zwischenstände sind ausdrücklich von abschließenden Prüfungen getrennt. [Zustandsmatrix](QUICKLAUNCHER_20_RECOVERY_CHECKPOINT_STATE_MATRIX.md), [Performance](QUICKLAUNCHER_20_RECOVERY_CHECKPOINT_PERFORMANCE.md), [gezielte persönliche Nachprüfung](QUICKLAUNCHER_20_PHASE_07C2B_MANUAL_ACCEPTANCE.md).

Bisherige Fehlerursachen offen dokumentieren: erster Gesamtaufruf über dotnet statt Apphost konnte einen älteren Visitor-Kindprozess nicht richtig starten; Aufruf über Harness-EXE korrigiert, keine Produkt-/Testschutzassertion abgeschwächt. Gleichzeitig laufender Harness sperrte eigene Buildausgaben; getrennte Ausgabeverzeichnisse verwendet. Neuer Kapazitätstest fand unnötige JSON-Einbettung großer Dokumente; Rohwert jetzt separat. Sichere native Dateioperationen unterstützen erweiterte absolute Pfade, nachdem tiefe synthetische Recovery-Kopien einen Win32-Pfadlängenfehler zeigten. Keine produktiven Testnebenwirkungen als vermeintlich unverändert verschweigen.

## Technischer Nachweis und verbleibende Grenzen

| Paket / Vertrag | Ergebnis |
|---|---|
| I1 / R20-N2 | Recovery-Dateiformat, Bindung, eigenständige Manifest-/Rohwertdateien, eingefrorene Publish-/Freigabeintents implementiert. |
| I2 / R20-N1 | Zwei vollständige Generationen, unveränderte Revision/Nutzdaten, zentraler Writer; kleine Budgets und zwei vollständige 4096er-Wechsel erfolgreich. |
| I3 / R20-N3 | Profilgebundener Backupkatalog, getrennte Normalquote, ursprünglicher Schutzbestand, gleichrevisionige OldConfirmed-Pakete, Leases/Aliase geprüft. |
| I4 / R21-N2 | Native/migrierte Fixtures, Zustimmung, eingefrorener unterbrechbarer Übergang. Reale Umstellung technisch gesperrt. |
| I5 / R20-N2/N3 | Unabhängige Validierung vor einzelner Whitelist-Freigabe; unbekannte/quarantänisierte Daten erhalten. Späte Quellcodeprüfung begrenzt Altjournalverzeichnisse zusätzlich auf tatsächlich bestätigte Generationen; neuer Regressionstest besteht. |
| I6 / R21-N1–N3 | Regulärer Start, Herkunft, Writer und bestehender Assistent integriert; exakter alter/neuer Abschluss, expliziter attestierter Restore, eingefrorene Wiederaufnahme. |
| I7 | Teilweise. Zielprüfungen, Builds, Speicher-/Skalierungsreihe und Kompatibilität erfolgreich; nativer OLE-Gesamtlaufblocker und VM-Unterbrechungsnachweis offen. |

Die Anforderungs-/Nachweismatrix enthält sämtliche sechs Ersatzverträge. Keine technische oder persönliche Vollabnahme fingieren. C-H01: überlineare Normalhistorie strukturell beseitigt und Plateau im isolierten Lastmodell nachgewiesen; vollständige Schließung angesichts verbleibender Nachweis-/Latenzgrenzen ausdrücklich offen. Technisches Gesamturteil **NO-GO für Release / 07C.3 / 07D und produktiven Recovery-Übergang**. Persönlicher Kurzplan vollständig offen.

### Tatsächliche Prüfungen

Datensparsame Hash-/Gruppenübersicht: [check-summary.json](validation/quicklauncher-07c2b/check-summary.json). Ausführliche Einzelbelege privat.

| Prüfgruppe | Ergebnis / Reichweite |
|---|---|
| Neue Checkpoint-Kernprüfungen | 109 in Release und 109 in Debug erfolgreich, einschließlich unbekanntem journalähnlichem Restverzeichnis, unvollständiger Stagingdatei und exakter nativer/migrierter Alt-/Neu-Fortsetzung bei ausstehender Freigabe. |
| Neue UI / Lokalisierung | 15 UI-Prüfungen und 12 Lokalisierungsprüfungen, Deutsch/Englisch hell/dunkel; übrige vorhandene Sprachen im Ressourcenaudit. |
| Neue Produktionsbudgetprüfung | 4 Checks, zweimal je 4096 tatsächlich persistierte OldConfirmed-Transaktionen, unveränderter Store; detaillierte Zeiten/Inventare im Performancebericht. |
| Alte ausführbare Reader | Phase 04 und exakter 07A/B-Stand b2d8343: jeweils 5 Checks, echte positive Kontrollen und Sperre vor/nach Freigabe, Format 1 und 2. |
| Vollpool-Skalierung | 20 Checks, vier Größen × 1000 reale Checkpoints, alle 16 Messpunkte gesund; sämtliche Speicherklassen gezählt. |
| Aktueller normaler Release-Binärstand | Zusätzlich 12 Kurzabgleich-Checks, dieselben vier Größen mit jeweils zehn Zyklen und vollem Normalpool. Hash abgeglichen. |
| Bestehende technische 07C-Gruppe | 19 erfolgreich; Größen, alte Archivhistorie, 150 Mini-/Dialogzyklen, 100 Multistarter-Erstellen/Ausführen/Entfernen und Lifecycle/Handles. Nur Offline-Adapter. |
| Ergebnisablage / Datenschutz | 3 Retentionsprüfungen und 1 Fake-HTTP-Datenschutzprüfung erfolgreich. |
| Default-Regression | Zwischenstand: alle 9970 bestanden. Abschließender vollständiger Lauf: nativer Phase-06-OLE-Timeout, daher **nicht bestanden**. Bestehende Recovery-/Crash-/Budgetgruppen davor liefen; keine Vollpassbehauptung aus Teilzahlen. |
| Nachfolgende Defaultgruppen | Expliziter Debug-Teillauf `--regression-after-phase06`: 8452 erfolgreich. Launcher 01–05, regulärer Start, Persistenz/Migration, restliche WallpaperControl-/UI-/Statistik-/Scheduler-/Notiz-/Kalender-/IPC-Gruppen; kein Ersatz des fehlgeschlagenen Native-Abschnitts. |
| Remote-Integration | 102 erfolgreiche Loopback-TLS-/Rechte-/Adapterprüfungen, eigene Testdaten und Logwurzel, keine produktiv gepaarten Geräte. |
| Normale Solution Debug/Release und Harness | Je 0 Fehler / 0 Warnungen. Normale Produktassemblies, keine Versionsanhebung oder Marketing-Marker. Keine erneute verschärfte Analyzer-Vollfreigabe behauptet. |

Die Datensätze pinnen die jeweils wirklich ausgeführte Assembly. Die vollständige Langreihe entstand vor kleinen abschließenden Pfad-/Whitelistkorrekturen; abschließender kurzer Lauf und Kernregressionen separat. Keine 1000er-Messung nachträglich einem anderen DLL-Hash zuschreiben. Die beiden Produktionsbudget-Wechsel wurden nach der abschließenden Freigabe-/Fortsetzungsabsicherung auf dem finalen normalen Release-Binärstand erneut ausgeführt. Keine Summierung überlappender Prüfgruppen zu einer erfundenen neuen Gesamttestzahl.

Zusätzlicher falscher Schalter `--launcher-07c-cache-checks` startete wegen bestehender Harness-Argumentbehandlung versehentlich den Defaultpfad. Ausschließlich dieser anhand seiner Kommandozeile identifizierte synthetische Harnessprozess vor dem nativen OLE-Abschnitt beendet; als **abgebrochen**, nicht bestanden geführt. Danach korrekten vorhandenen Schalter `--launcher-07c-leak-checks` erfolgreich ausgeführt. Kein produktiver Prozess betroffen.

Die zehn echten Prozessabbruchgrenzen, wiederholte Veröffentlichung, Restore-Fehlerpunkte, Disk-full-Simulation, Zugriffsverweigerung auf alle entbehrlichen Altquellen, Quoten/Leases/Unbekanntdaten und Grenzen stehen einzeln in der Zustandsmatrix. Keine Behauptung, jede Maschineninstruktion oder physisch volle Platte getestet zu haben. VM-Labor nicht verfügbar; abrupter VM-Neustart bleibt offen.

## Verifizierter realer Bestand und ruhende Sicherung

Produktive WallpaperControl-Instanz bei erneuter Erfassung und Sicherung: **0**. Agent hat keine gestartet/beendet. Mit aktuellem normalen Entwicklungsstand ausschließlich lesend geprüft: **2 Widgets / 13 Wurzeleinträge / Revision 91 / Schema 2**; bestehende konkrete Format-2-Datei und alte Recovery-Belege gültig. Maßgeblich ist diese Momentaufnahme, keine neue Sollzahl. Keine produktive Recovery-Umstellung.

Neue separate private ruhende Vollsicherung erstellt: **15.752 Dateien / 2.162.916.839 Bytes / 1.606 Verzeichnisse**, **133 native Registry-Werte in fünf Schlüsseln** einschließlich Datentyp und Rohbytes. Local-/Roaming-Bestand, Icons/Shortcuts/Ressourcen, Backups, geschützter Migrationsursprung, Journale/Recovery und beide vorhandenen Aktivierungsdateien vollständig erfasst. Quell-/Kopiervergleich und danach unabhängiger zweiter Hash-/Registry-/Verzeichnispfad erfolgreich; Status FullyVerified / IndependentlyVerified. Über 1 TiB frei. Kein Restore, keine Ressourcenfreigabe. Alte Kandidaten und frühere Sicherungen erhalten. Private Einzelbelege bleiben außerhalb Git. Abschließender unabhängiger Wiedervergleich nach Tests erfolgreich: Quell- und Sicherungsdateien, Verzeichnisse, sämtliche nativen Registry-Rohwerte, freigegebene Aktivierungsdateien und alter Kandidat exakt. Installationsdatei/-version und kompletter erfasster Autostartzustand unverändert. Aktuelle Debug- und Release-Assemblies bestätigen den Bestand nochmals ausschließlich lesend. Launcher-Teilbestand: 491 Dateien / 965.180 Bytes, innerhalb bestehender Vorsicherungsbudgets; keine tatsächliche neue Recovery-Umstellung daraus ableiten.

## Offener nativer OLE-Prüfblocker

Der abschließende vollständige Release-Lauf und der gezielte Phase-06-Lauf überschreiten das unveränderte 240-Sekunden-Limit. Domänen-/Sicherheitsstufen und synthetische Mixed-DPI-Assertions davor bestanden; im nativen Windows-`DoDragDrop` kommt kein erster QueryContinue-Callback zurück. Ein unverändert aus Commit `b2d8343` isoliert gebauter Harness reproduziert denselben Timeout an derselben Stelle. Eingabedesktop Default in Session 1 war lesbar; keine unbelegte Bildschirmsperre oder neue Recovery-Ursache behaupten.

Timer-, Eingabethread- und Message-Loop-Experimente lösten den Befund nicht und wurden verworfen. `LauncherCrossWidgetDragTests.cs` ist wieder bytegleich zum gesicherten Ausgangsstand; keine Assertions entfernt/abgeschwächt und kein Suitezeitlimit erhöht. Der neue explizite Harnessschalter `--regression-after-phase06` führt ausschließlich die bisher durch den Timeout nicht erreichten nachfolgenden Defaultgruppen aus. Er meldet ausdrücklich einen Teillauf; Default und native OLE-Gruppe bleiben unverändert verpflichtend. Dieser Teillauf ersetzt keinen erfolgreichen Gesamtlauf. Isoliert injizierte Maus-/Modifierzustände nach dem Probeende freigegeben; keine produktive Anwendung beendet.

Ein früherer vollständiger Zwischenstand bestand alle 9970 Defaultchecks. Das wird als Zwischenstand, nicht als abschließender vollständiger Nachweis des aktuellen Stands, dokumentiert. Die native OLE-Prüfung bleibt offen und ist ein technischer Freigabeblocker.

## Git, Datenschutz und ausdrücklicher Haltepunkt

HEAD `b687486`, Branch `feature/quicklauncher-20-phase-07`. Nur die beiden autorisierten Sicherungscommits 44be920/b687486; neue Phase-07C.2B-Implementierung, Tests und Unterlagen uncommittet und unstaged, Index leer. Historische synthetische Validierungsbilder/-daten durch Wiederholung erzeugt und auf ihren gesicherten Stand zurückgesetzt; neue Messwerte liegen ausschließlich im neuen 07c2b-Verzeichnis. Historische Berichte unverändert, aktive Verträge/Architektur/Plan/Matrix/Releasebewertung/AGENTS konsistent ergänzt.

Neue öffentliche Inhalte gezielt auf Benutzerpfade, private Audit-/Aktivierungsdateien, SID und nicht synthetische Rohdaten geprüft. Private Logs, Rohwerte, Profile, Backups, Freigaben und ausführbare Vergleichspakete außerhalb Git. Kein Merge, Rebase, Push, Installations-/Versions-/Autostartwechsel, Ressourcenbereinigung oder Statistikschreibzugriff. C-B01 separat offen.

Anhalten zur Review und gezielten persönlichen Nachprüfung. Keine produktive Übergangsfreigabe, keine eigenständige Fortsetzung zu 07C.3/07D. Die konkreten persönlichen Schritte im verlinkten manuellen Plan; keine produktive Fehlerinjektion oder Löschung verlangen.
