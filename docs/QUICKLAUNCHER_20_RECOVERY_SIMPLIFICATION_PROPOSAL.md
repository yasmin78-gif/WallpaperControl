# Schnellstarter 2.0 – Vorschlag zur Recovery-Vereinfachung (07C.2A)

Stand: 07.12.2026. **Entscheidungsvorlage, nicht freigegeben oder implementiert.** Maßgeblich ist der untersuchte Arbeitsstand auf `feature/quicklauncher-20-phase-07`, HEAD `b2d8343`, einschließlich der unveränderten 50 offenen 07C-Dateien. Die persönliche R20/R21-Abnahme von 07A/B bleibt historisch gültig. C-H01 und C-B01 sind hiermit nicht geschlossen. [Bestandsaufnahme und Prüfbezug](QUICKLAUNCHER_20_PHASE_07C2A_REPORT.md).

## 1. Empfehlung und praktische Schutzziele

**Variante B: begrenztes Journal mit eigenständig prüfbaren Checkpoints.** Den bestehenden zentralen Writer und dessen Intent-/Readback-Vertrag behalten, die unbegrenzte Archiv- und Checkpoint-Vorgängerkette ersetzen. Ein Checkpoint ist künftig eine vollständige neue Vertrauensbasis für genau einen bestätigten Datenstand und die noch angebotenen Wiederherstellungspunkte. Er darf zur Validierung weder gelöschte Journale noch frühere Checkpoints oder ganze alte Profilinventare benötigen. Nur eine Dateiliste oder ein Hash der alten Kette wäre dafür unzureichend.

Die vollständige Historie aller jemals vorgenommenen Änderungen ist kein Schutzbedarf an sich. Benötigt werden: Herkunft, unversehrte aktuelle Daten, letzte bestätigte Basis, begrenzte seitdem erfolgte Abschlüsse, vollständige Ressourcen und überprüfte Rückkehrpunkte. Nicht verzichtbar ist der Nachweis eines unbekannten oder offenen Schreibausgangs. Dafür bleiben die zugehörigen Rohwerte, Ressourcen, Sicherungen und Absichten erhalten; weder Checkpoint noch Quote dürfen Unsicherheit als Erfolg umdeuten.

Checksummen schützen vor zufälliger Beschädigung und widersprüchlichen Zuständen, nicht vor einem Angreifer, der alle Dateien und Hashes austauschen kann. Ein vollständiges konsistentes Zurückspielen des gesamten lokalen Profils ist ohne unabhängigen externen Anker nicht zuverlässig als Rollback erkennbar. Kein neues revisionssicheres oder manipulationssicheres Produktversprechen.

## 2. Variantenvergleich

| Kriterium | A: optimierte vollständige Historie | B: begrenztes Journal + Checkpoints | C: transaktionale Sicherungsstände statt Archivjournal |
|---|---|---|---|
| Datenverlustschutz | Unveränderte Herkunft und vollständige Kette; fehlende historische Datei kann gesunden aktuellen Stand weiterhin sperren | Selbstständige bestätigte Basis + aktives Intent; historische Löschung erst nach Beweis | Jeder veröffentlichte Stand vollständig; winziges Intent für erwarteten alten/neuen Stand weiterhin nötig |
| Prozessabbruch | Aktuelle Versiegelungs-/Rename-Fälle bleiben, deduplizierte Referenzen zusätzlich absichern | Alte Basis bleibt bis neuer Head unabhängig bestätigt ist; Abbruchmatrix unten | Zweiphasiges Commit von Paket und Registry/Head bei jedem Write; Abbruchbeweise bei jeder Speicherung |
| Wiederherstellung | Aus gesamter Historie und verfügbaren Ressourcen | Aus rollierenden, explizit katalogisierten vollständigen Paketen; kein unbegrenztes Undo | Aus rollierenden vollständigen Ständen; ebenfalls kein unbegrenztes Undo |
| V2-Kompatibilität | Höchste Nähe, neues Referenzformat dennoch Versionsgrenze | Einmaliger belegter Übergang; Dokument-Schema 2 bleibt, Recovery-Format neu | Stärkster Eingriff in Store-/Backup-Veröffentlichung und bestehenden Restore-Pfad |
| Komplexität | Weniger physische Kopien, aber Ketten-, Objektlebensdauer- und Integritätslogik bleiben | Begrenzter Zustandsautomat; Übergang und Freigabe zunächst anspruchsvoll | Einfaches Zielmodell, aber umfassender Austausch der Commit-/Backup-Zustandsmaschine |
| Wartbarkeit | Unbegrenzte Altbeziehungen bleiben dauerhaft relevant | Feste Zahl von Generationen; Altleser nur für Übergang/Diagnose | Wenige dauerhafte Konzepte, jedoch neue Integration bei allen Writerpfaden |
| Speicher | Linear mit allen jemals erzeugten Belegen, selbst bei Deduplizierung | Abhängig von aktuellem Bestand, Budget und gehaltenen Sicherungen, nicht Gesamtänderungszahl | Abhängig von gehaltenen vollständigen Ständen; häufigere Vollpakete |
| Langzeitskalierung | Bestehendes überlineares Kopieren entfällt, unendliches Wachstum bleibt | Begrenzter Normalfall; offene/unklare Daten separat geschützt | Begrenzter Normalfall, hoher Durchsatz an vollständigen Paketen |
| Validierungsaufwand | Ohne neuen Vertrauensanker weiterhin historische Kette; Hashcache ersetzt keinen Vertrauensnachweis | Aktuelle Basis, aktives Journal und begrenzter Katalog; kein Historienlauf | Vollständige Paketprüfung bei jedem Commit bzw. Publish |
| Ressourcenreferenzen | Historische Referenzen und Löschsperren bleiben unbegrenzt | Explizite Wurzeln für beide Checkpoints, aktuelle Daten, Backups, Leases und offene Aktionen | Ressourcen je Paket, aktueller Lauf/Entwurf weiter mit Leases schützen |
| Assistent | Kettenprüfung weitgehend unverändert | Wiederherstellungspunkte aus gebundenem Katalog statt alten Intent-Suchen | Ähnliche Oberfläche; neue Stand-/Publish-Ausgänge erklären |
| Implementierung/Test | Mittel; Deduplizierungs-GC und Altformat weiterhin komplex | Mittel bis hoch einmalig; geringer dauerhafter Umfang | Hoch: jeder normale Commit, Restore, Start und Update betroffen |

A ist als Vergleich technisch möglich: unveränderliche Segmente nur einmal ablegen, Schutzkopien auf notwendige Dokumente/Ressourcen begrenzen. Inhaltsadressierte Objekte benötigen Referenzschutz und sichere Freigabe; Hardlinks allein sind keine unabhängige Sicherung und verhindern gemeinsame Beschädigung nicht. Ohne Kompaktierung erfüllt A die neue Forderung nach von der Gesamtänderungszahl unabhängigem Normalbetrieb nicht.

C ist keine unsichere Variante: Paket vorbereiten, vollständig prüfen, Intent persistieren, aktuellen Store schreiben, zurücklesen, bestätigten Head veröffentlichen, dann Retention. Ein ausschließliches „Backup machen und Journal löschen“ genügt nicht. C verlagert die Checkpoint-Veröffentlichung in jeden Write, obwohl der existierende Writer schon präzise alte/neue Werte unterscheiden kann. Deshalb derzeit weniger günstiges Verhältnis zwischen Umbau und Nutzen als B. Nach Implementierungsnachweisen neu bewertbar; keine Behauptung, B sei allein wegen bestehender Klassen überlegen.

## 3. Vorgeschlagenes dauerhaftes Modell von B

### 3.1 Getrennte Schutzbereiche

1. **Unveränderliche Herkunft:** Native Ursprungsdatei samt Abschluss oder ursprüngliches geschütztes Legacy-Migrationspaket mit Rohwert, Datentyp, Plan, IDs, eigenen Ressourcen und Herkunftsbindung. Nicht in rotierende Quote aufnehmen; keine Neuerstellung aus heutigen Daten. D11-Konversionsmetadaten und Migration im Dokument bleiben unverändert.
2. **Aktueller Store:** Validiertes Schema-2-Dokument, monotone Revision, exakte Rohwert-/Typbindung, globale IDs und bekannte Ressourcen. Weder Routinecheckpoint noch Übergang ändern Inhalt, IDs, Geometrie, Darstellung oder Revision.
3. **Zwei vollständige Checkpoint-Generationen:** aktuelle bestätigte Basis und unmittelbar vorherige validierte Reserve. Jede enthält eigene benötigte Ressourcenbytes, vollständigen Dokumentrohwert und gebundenen Restore-Katalog. Keine rekursiven Profile-/Backup-/RecoverySafety-Kopien. Reserve ist ein Wiederherstellungspunkt, kein automatisch einzusetzender Ersatz.
4. **Aktives begrenztes Journal:** maximal 4096 abgeschlossene Transaktionen als vorgeschlagener Startwert, zusätzlich begrenzte Metadatenbytes. Vor Erreichen des Budgets Checkpoint unter Writerexklusivität; keine pauschale Komplettarchivierung. Maximal eine offene normale Strukturtransaktion pro Store, wie vom Writer serialisiert. Alte/neue Hashes, Revisionen, Backup-ID und Abschluss bleiben bis zur Checkpoint-Übernahme vollständig prüfbar.
5. **Rollierende Backups:** selbstständige vollständige Pakete mit Hash-/Ressourcenprüfung und neuer profilgebundener Attestierung. Katalogeintrag bindet Paket-ID, Manifest-/Rohwerthash, Revision, Herkunft und Ressourcen. Eigene Pakethashes allein beweisen bislang keine Zugehörigkeit zu diesem Profil.
6. **Offene/unklare Belege:** separat geschützt, unabhängig von normaler Retention. Fertige außergewöhnliche Recovery-Sicherungen nach gleicher Übernahmeregel freigebbar; ungeklärte bleiben erhalten. Kein permanentes pauschales `RecoverySafety vorhanden => niemals freigeben` als einzige Referenzregel.

„Zwei“ und „4096“ sind vorgeschlagene, ausdrücklich freizugebende Parameter, keine schon gültige Anforderungsänderung. Der vorherige Checkpoint und sein Ressourcenumfang sind separat geschützt; zusätzliche ältere Restore-Optionen kommen ausschließlich aus der rollierenden Quote. Unbekannte Felder/Ressourcensemantik verhindern Freigabe, nicht zwangsläufig das Lesen unveränderter Dokumente.

### 3.2 Selbstständiger Checkpoint

Vorgeschlagene Recovery-Formatversion 2 (nicht V2-Dokumentschema und nicht Format-2-Aktivierungsdatei): Generations-ID, Profil-/Store-/SID-/Pfadbindung, native bzw. migrierte Herkunftsreferenz mit Hash, Dokumentrohwert mit nativem Typ, Dokumenthash und Revision, vollständiges Manifest der eigenen benötigten Ressourcen, geprüfter Restore-Katalog sowie explizit übernommene terminale Journalergebnisse. Alte Quellinventarhashes sind Übergangsnachweis, keine dauerhafte Validierungsabhängigkeit. Für noch gehaltene Backups auf derselben Revision müssen auch `OldConfirmed`-/Abbruchnachweise erhalten oder durch gleichwertige Katalogattestierung ersetzt werden; bloße Revisionsgleichheit ist nicht ausreichend.

Unabhängige Validierung bedeutet: neu öffnen, aus gespeicherten Bytes vollständig lesen, Hashes/Struktur/Herkunft/Ressourcen und Startfähigkeit mit neuem Leser prüfen; nicht dasselbe In-Memory-Objekt erneut serialisieren. Erst wenn die Checkpoint-Ladung ohne Zugriff auf als entbehrlich geplante Quellen erfolgreich ist, gilt die Selbstständigkeit als bewiesen. Einen Testleser diese Quellen gezielt verweigern lassen.

Zwei Publish-Slots tragen kleine atomar ersetzbare Head-Referenzen mit Generation und Manifesthash. Ein unter exklusiver Storesperre persistierter Publish-Intent benennt erwarteten alten und vorgesehenen neuen Head. Nie allein nach Dateizeit oder höchster Revision wählen. Bei gültigem Intent und exakt altem/neuem Slotzustand darf ausschließlich der schon geprüfte Publikationsschritt fortgesetzt werden. Fehlende, beschädigte, fremde oder widersprüchliche Slots/Intents führen zur Diagnose; kein stilles Umschalten auf eine ältere Datenrevision. Vollständiger Verlust aller aktuellen Metadaten erfordert explizite Wiederherstellungsentscheidung.

Atomarer Rename, exklusiver Zugriff und Readback sind nicht automatisch ein nachgewiesener Schutz gegen jeden Stromausfall. Persistenz-/Flush-Reihenfolge von Nutzdaten, Manifest, Intent und Head muss für die verwendeten Windows-Datei-/Registry-APIs spezifiziert und mit Prozessabbruch sowie kontrolliertem abruptem VM-Neustart nachgewiesen werden. Kein allgemeines ACID-Versprechen für einen Zweistore-Commit.

### 3.3 Routinecheckpoint unter Writerexklusivität

| Schritt | Persistierter Zustand | Verhalten bei Abbruch |
|---|---|---|
| 1. Store, Herkunft, Journal, Backups und Ressourcen prüfen; keine offene Aktion | Alte bestätigte Basis unverändert | Alter Leserpfad weiterhin gültig; keine Entbehrlichkeit |
| 2. Kandidat mit aktuellem exakten Stand und gebundenem Katalog in eigenem Staging schreiben | Alter Head + unveröffentlichter Kandidat | Keine Daten-/Revisionänderung; Kandidat nur mit eindeutigem Intent weiterverwenden, sonst erhalten/diagnostizieren |
| 3. Frisch und unabhängig validieren; Store/Inventar erneut vergleichen | Vollständiger geprüfter Kandidat | Bei Fremdänderung abbrechen, nichts freigeben |
| 4. Publish-Intent dauerhaft schreiben und nachlesen | Alter + neuer erwarteter Head festgelegt | Nur diese Veröffentlichung fortsetzen; kein Neuberechnen des Ziels |
| 5. Neuen Head veröffentlichen und erneut öffnen | Neue Basis autoritativ; alte noch intakt | Exaktes altes/neues Ergebnis entscheiden; keine Strukturmutation wiederholen |
| 6. Abschluss und Formatmarker bestätigen; Startvalidator auf neuer Basis prüfen | Neue Basis vollständig etabliert | Vor Retention alle benötigten Quellen noch vorhanden |
| 7. Freigabemanifest veröffentlichen, dann bekannte entbehrliche Dateien entfernen | Neuer Schutz + wiederaufnehmbare Freigabe | Fehlende bereits freigegebene Dateien erwartet; verbliebene vor Löschung erneut prüfen |

Während Checkpoint-Erstellung keine weiteren Writes oder Ressourcencleanup; UI darf lesen und Speicherung erhält bestehenden Pending-/Fehlerzustand, keine vorgetäuschte Bestätigung. Routinefortführung eines gesunden Profils benötigt keine Restore-Bestätigung, da sie keine Benutzerdaten ersetzt. Expliziter alter/neuer Transaktionsabschluss oder Restore bleibt Assistentenaktion mit Vorschau/Bestätigung. Ein Neustart darf einen eindeutig belegten rein technischen Publish-/Freigabeschritt fortsetzen, jedoch niemals eine Benutzeroperation neu ausführen.

### 3.4 Normale Writes nach dem Checkpoint

Writer bleibt einzige Schreibinstanz: erwartete Revision/Hash prüfen, unveränderlichen Kandidaten validieren, vorherigen Stand mit Ressourcen sichern, Intent dauerhaft vorbereiten, Quelle erneut vergleichen, Store schreiben, exakt zurücklesen, Abschluss nachweisbar persistieren und erst dann bestätigen. Aktives Journal schließt an Checkpoint-Hash/Revision an. Identische Revision mit anderem Hash, Lücken, doppelte Transaktions-ID oder mehrdeutiger Abschluss sperren. `OldConfirmed` kann dieselbe Revision mehrfach betreffen; die korrekte erlaubte Beziehung muss explizit modelliert und getestet werden, nicht pauschal jede Wiederholung als Fork ablehnen.

Checkpoint-Budget vor Beginn des nächsten Writes prüfen. Wird die neue Basis nicht vollständig erstellt, bleibt der letzte bestätigte Datenstand erhalten; bei Budget-/Speicherfehler sicherer Speicherstopp mit verständlicher Diagnose, keine permanente künstliche 4096-Gesamtsperre und keine Löschung offener Belege. Recovery-Restore erzeugt weiter einen eingefrorenen Zielstand mit monotoner neuer Revision; alte Strukturaktionen werden niemals erneut angewendet.

## 4. Retention, Ressourcen und Speichergrenzen

**20 normale Pakete / 256 MiB als Ausgangswert weiterverwenden**, aber nicht als Gesamtgarantie für das Profil. Aktuelle Implementierung zählt geschützte und unbekannte Daten bei der Platzprüfung mit; sie darf diese nicht löschen und kann deshalb vor dem Write blockieren. Für B getrennte Buchführung vorschlagen: rollierender normaler Pool, dauerhafter Ursprung, aktuelle/Reserve-Checkpoints, offene/unklare Belege und vorübergehendes Staging. Das ist eine explizite Semantikänderung, keine bereits implementierte Eigenschaft. Der normale Pool muss beide Grenzen einhalten; mindestens letzter überprüfter Rückkehrpunkt erhalten. Passt dieser oder ein vollständiger Kandidat nicht ins Budget, nicht löschen, sondern Speicherbedarf erläutern und Write sicher verweigern. Keine neue Fähigkeit zum Sichern beliebig großer Dokumente behaupten.

Während Veröffentlichung Platz für alten und neuen Stand plus eine vollständige laufende Sicherung vorab prüfen; Laufzeit-I/O kann trotzdem fehlschlagen. Aktueller Bestand und Ressourcen dürfen wachsen, offene/unklare Daten ebenso. Ein absolutes konstantes Profilbudget bei gleichzeitig unbegrenzten Ressourcen und niemals gelöschten unbekannten Belegen ist unmöglich. Erreichbar ist ein von der **Anzahl aller abgeschlossenen Änderungen unabhängiger Normalfall**:

`Speicher = Ursprung + aktuelle Ressourcen + 2 Checkpoints + Normalpool(≤20/256 MiB) + aktives Journal(≤4096/Bytebudget) + Staging + geschützte Ausnahmen`.

Checkpoint-Nutzlast hängt von aktuellen Dokument-/Ressourcengrößen ab, nicht von Anzahl aller alten Transaktionen. Keine alte Schutzkopie als Payload eines neuen Checkpoints aufnehmen. Bei unbekannten Dateien Wachstum als konkrete geschützte Ausnahme anzeigen; keine Quote als automatische Löschgenehmigung.

Freigabe ist ein eigener, exklusiver und wiederaufnehmbarer Metadatenvorgang. Manifest enthält relative kanonische Pfade, Objektart, Größe, Hash, Grund der Entbehrlichkeit, neue Generation und vollständige Referenzprüfung. Nur explizit bekannte abgeschlossene Objekte; keine rekursive Löschung über unkontrollierte Verzeichnisaufzählung. Reparse Points, Hardlink-/Pfadwechsel und Fremdänderungen abweisen. Nach Headwechsel und vor jedem Löschschritt Referenzen erneut unter derselben Sperre prüfen. Nach Unterbrechung gilt eine im gültigen Freigabemanifest als entfernt erlaubte fehlende Datei nicht als Beschädigung der alten Kette. Veränderte verbleibende Dateien bleiben unangetastet und sperren weitere Freigabe. Alte vollständige Inventare deshalb nicht nach jeder Einzellöschung zwingend als intakt voraussetzen.

Ressourcenwurzeln: aktuelles Dokument, beide Checkpoints, alle angebotenen Backups, Migrationsoriginal, offene Writes/Restore-/Übergangsaktionen, Live-Vorschauen/Editorentwürfe/Multistarter-Leases und unbekannte Erweiterungen. Kopien teilen unveränderliche Ressourcen; Entfernung eines historischen Journals gibt keine Ressource automatisch frei. Freigabe von Belegen und produktive Icon-/Shortcut-Bereinigung bleiben getrennte Entscheidungen. In diesem Auftrag keine davon aktivieren; auch eine spätere Recovery-Umsetzung autorisiert nicht stillschweigend produktive Ressourcenbereinigung.

Alte Freigabemanifeste nach überprüftem Abschluss in eine begrenzte technische Abschlussquittung der aktuellen Generation überführen; keine unbegrenzte neue GC-Historie an Stelle der alten Journalhistorie erzeugen. Unbekannte/orphaned Dateien nicht still als eigene Stagingreste interpretieren.

## 5. Übergang bestehender Profile

1. Neuer Code erkennt altes Recovery-Format und neuen expliziten Head-/Formatmarker; alte Validierung bleibt ausschließlich als Lesepfad für Diagnose und Übergang erhalten. Unbekanntes Format nicht als frisches Profil initialisieren. Keine neue Migration des Launcherdokuments.
2. Prozess-/Store-Exklusivität und alle bestehenden 07A/B-Verträge prüfen. Vor Übergang vollständige unabhängige private bzw. profilgeschützte Sicherung von Rohwerten, Datentypen, Ursprung, Ressourcen und alten Belegen. Dafür freie Kapazität und bestehende Schutzkopielimits prüfen; überschrittene alte Limits nicht durch ignorierte Historie umgehen. Für zu große Altprofile zunächst gesonderten exportierbaren Sicherungsweg freigeben, sonst Blocker.
3. Gesunden aktuellen Stand nach bisherigem Leser vollständig beweisen. Ursprungsanker, sämtliche vorhandenen Segmente, Heads, Rücklesesicherungen und angebotenen Backups prüfen. Nur eindeutig abgeschlossene aktuelle Generation mit stabiler Quelle kann überführt werden.
4. Einmaligen Übergangsintent persistieren: Quellinventarhash, Ursprungsbindung, aktuelle exakte Revision/Hash, Zielgeneration, einzufrierender Backup-Katalog und vorgesehene Freigabemenge. Keine vollständige Historie dauerhaft als Validierungspflicht in neuen Head einbauen. Hash der alten Quelle bleibt optional begrenzter Übergangsbeleg.
5. Neuen selbstständigen Checkpoint mit aktueller Basis und Backup-Attestierungen erzeugen. Seine Prüfbarkeit ohne alte Dateien testen, Quelle erneut vergleichen, Publish nach Tabelle. Vorherigen vollständigen Stand als Reserve überführen; wenn keine gültige vorherige Basis vorhanden, zweite unabhängige Kopie derselben bestätigten Basis ausdrücklich als Reserve kennzeichnen, keine erfundene frühere Revision.
6. Neuen Start-/Writer-/Diagnosepfad unabhängig prüfen. Erst danach Entbehrlichkeit jeder alten Quelle feststellen und Freigabemanifest veröffentlichen. Zur ersten Übernahme ausdrücklich auf Downgradegrenze und den Verlust unbegrenzter technischer Historie hinweisen; vorgeschlagene einmalige Benutzerbestätigung vor erster Freigabe. Normale Backups behalten ihre begrenzte Restore-Reichweite.
7. Freigabe kontrolliert ausführen und nach Unterbrechung fortsetzen. Ursprüngliches Migrationspaket bzw. native Herkunft, offene/unklare Daten, nicht übernommene Ressourcen und nicht verstandene Dateien niemals aufnehmen. Eine ältere Übergangssicherung wird erst nach etablierter neuer Basis und klarer Retention entbehrlich; sonst würde jede Rotation das Wachstum nur verlagern.

| Profil-/Abbruchfall | Übergangsregel |
|---|---|
| Native V2 | Ursprungsdatei/Abschluss und Profilbindung übernehmen; kein Legacy-Anker erfinden |
| Migrierte V2 | Exaktes geschütztes Format-2-Migrationspaket samt Plan/Rohwert/Ressourcen dauerhaft erhalten; heutige Widgetzahl irrelevant |
| Keine Archive, keine Checkpoints | Normale vorhandene Herkunft/Journalbeweise genügen; fehlende erwartete Belege nicht durch neuen Checkpoint heilen |
| Archive und mehrere Recovery-Heads | Einmal alle bisherigen Bezüge validieren, aktuelle terminale Basis und gehaltene Backups attestieren; danach keine dauerhafte Vorgängerkette |
| Offene Transaktion | Kein Übergang/GC; zuerst bestehender Assistent mit explizitem exakt altem/neuem Abschluss, ohne Replay; fremder Ausgang bleibt gesperrt |
| Angefangener Restore | Dessen eingefrorenes Ziel und Ressourcen nach altem Vertrag fortsetzen oder Diagnose; keine zweite Zielberechnung |
| Beschädigte/widersprüchliche Kette | Keine Kompaktierung zum Verschleiern. Vorhandene Rohdaten schützen; nur belegte explizite Recovery, danach separat erneuter Übergangsversuch |
| Prozessabbruch vor Publish | Alte Basis gültig; nur eindeutig zugeordneten Kandidaten fortsetzen, nichts freigeben |
| Abbruch nach Publish/vor GC | Neue Basis anhand Intent/Head prüfen; alte Daten bleiben vorerst, zusätzliche Kapazität nötig |
| Abbruch mitten in GC | Neue Basis bleibt autoritativ; gültiges Freigabemanifest erklärt erlaubte fehlende Altdateien, Rest idempotent prüfen/entfernen |
| Neue Writeraktivität während Entwurf | Quellvergleich schlägt fehl; Kandidat nicht veröffentlichen; keine Verluste/ID-Änderungen |
| Fremde Dateien oder Profile | Geschützt diagnostizieren, kein automatisches Umbenennen/Zuordnen/Löschen |

**Downgrade:** Schema 2 bedeutet keine Recovery-Abwärtskompatibilität. Schon nach neuem Head können ältere Leser die Generation nicht verstehen; spätestens nach Freigabe fehlt ihre verpflichtende Kette. Alte ausführbare Dateien dürfen nicht gegen das umgestellte Profil normal schreiben. Bestehende Altversionen können einen neu erfundenen Marker nicht nachträglich respektieren: deshalb nicht allein auf Marker vertrauen, tatsächliche Altleser gegen isolierte umgestellte Profile prüfen; erforderlichenfalls zusätzlichen für Altleser sicher sperrenden Kompatibilitätszustand vorsehen. Ist fail-closed mit den unterstützten Altständen nicht nachweisbar, vor destruktiver Freigabe anhalten. Rückkehr nur als ausdrücklich bestätigter vollständiger Restore eines konsistenten vorigen Profils mit sämtlichen Ressourcen/Belegen; spätere Änderungen würden dabei verloren gehen. Kein allgemeiner verlustfreier Downgrade und kein automatischer Fallback. Regulärer neuer F5-/Debug-/Release-Start braucht weder Aktivierungsparameter noch Entwicklungsmodus; vorhandene Format-2-Aktivierungsdatei bleibt bei gültiger Herkunft ein kompatibler optionaler Startweg, ihre Semantik nicht unbemerkt ändern.

## 6. Konkrete Anforderungsänderungen zur ausdrücklichen Freigabe

Die folgenden Texte sind **Vorschläge**. Aktive REQUIREMENTS, ARCHITECTURE, AGENTS und 07C-Nachweise bleiben in diesem Auftrag unverändert; eine Zustimmung zur Analyse allein ersetzt diese Freigabe nicht.

| Vorschlag | Bisher | Vorgeschlagener verbindlicher Ersatz |
|---|---|---|
| R20-N1 | Vollständige append-only Archivkette mit Vorgängerhash dauerhaft erhalten | Sichere Fortführung durch eigenständig validierten Checkpoint und begrenztes aktives Journal. Vollständig abgeschlossene Belege dürfen ausschließlich nach unabhängiger Übernahme aller benötigten Schutz-/Restore-Beziehungen kontrolliert freigegeben werden. Unbekannte/offene/widersprüchliche Belege bleiben geschützt. Keine permanente Gesamtsperre bei 4096. |
| R20-N2 | Checkpoint-/Segment-Schutzkopie bindet und prüft historische Inventare dauerhaft | Zwei selbstständige bestätigte Generationen, dauerhaft geschützter Ursprung und begrenzter gebundener Backup-Katalog ersetzen vollständige Vorgängerkette. Unterbrechungsfester Publish und wiederaufnehmbare Freigabe sind eigene Pflichten. |
| R20-N3 | Bestehende Backup-Quote als Platzprüfungsgrenze im gemeinsamen Katalog | 20/256 MiB für normale rollierende Pakete; Ursprung, Checkpointreserve und offene/unklare Belege separat ausweisen und schützen. Kein Write ohne sichere vollständige Vorabsicherung. Größen-/Speicherfehler nie durch Löschung geschützter Daten umgehen. |
| R21-N1 | Restore-Zulässigkeit über alte Intents/Checkpoint-Kette belegen | Zulässigkeit über gültigen profilgebundenen Checkpoint-/Backup-Katalog und vollständige Ressourcen belegen; offene Ausgänge weiterhin nur exakt alt/neu abschließen. |
| R21-N2 | Diagnose erklärt bisherige Segmente/Heads | Diagnose erklärt aktuelle Basis, aktive Transaktion, angebotene Backups, Übergangs-/Publish-/Freigabestatus und Speicherblocker. Keine neue manuelle Registry-/Journalbearbeitung als Routineweg. |
| R21-N3 | Geschützte Recovery-Sicherungen bleiben faktisch unbegrenzt liegen | Belegte abgeschlossene Aktionen nach gleicher unabhängiger Übernahme freigebbar; ungeklärte Aktionen unverändert schützen. Restore bleibt explizit bestätigt mit eingefrorenem Ziel, monotoner Revision und Rohsicherung vor Writes. |

Unverändert: D01–D12, insbesondere D11-Herkunft und D12-Speicher-/Vorschausemantik; ID-/Ressourcenschutz, ein Writer, kein Replay, kein stilles Restore/Remigration, sichere Legacy-Migration, dauerhaftes Original, keine automatische Ordnerauflösung beim Laden. Kein Auftrag zu neuer Benutzerfunktion. R20/R21 bei Umsetzung erneut mit den geänderten Verträgen technisch und gezielt persönlich abnehmen; alte 4/4 und 11/11 weder löschen noch als Beweis der neuen Architektur ausgeben. C-B01 bleibt unabhängig offen, 07D gesperrt.

## 7. Implementierungs- und Testplan nach Freigabe

| Paket | Begrenzter Eingriff | Erforderlicher Nachweis |
|---|---|---|
| I1 Verträge/Codec | Neues Recovery-Format, Bindung, selbstständiges Checkpointmanifest, Publish-/Freigabeintents; Altleser belassen | Unbekannte Versionen, doppelte JSON-Schlüssel, Pfadflucht/Reparse/Fremdbindung, widersprüchliche Slots, keine stillen Defaults |
| I2 Checkpoint/Writer | Exklusive Erstellung, eigenständiger Leser, Head-Publish; bestehende Commit-/Readback-/D12-Logik erhalten | Abbruch an jedem Dateischritt, Flush-/Rename-/Registry-Grenzen, Null-/Alt-/Neu-/Fremdausgang, Commit niemals doppelt; keine Quellrevisionänderung durch Checkpoint |
| I3 Katalog/Retention | Profilgebundene Backups attestieren, Referenzwurzeln und Schutzklassen, sichere begrenzte Retention | Gleichrevisionige OldConfirmed, letzte gute Sicherung, >256 MiB/volle Platte/Zugriffsfehler, geschützte/defekte/unbekannte Pakete; keine benötigte Ressource entfernen |
| I4 Übergang | Wiederaufnehmbarer Altleser→Neubasis-Übergang, abschließende Entbehrlichkeitsprüfung | Native/migrierte Profile, 0/1/viele Segmente/Heads, offene Writes/Restore, beschädigte Kette, Gegenprozess/Fremdänderung, Abbruch vor/nach Publish |
| I5 Freigabe | Explizite Datei-Whitelist, Hash-/Referenzvergleich, begrenzte Abschlussquittung | Abbruch vor/nach jeder Löschung, fehlende erlaubte Altdatei, veränderte Restdatei, Junction/Hardlink, Lease während Planung, keine automatische Ressourcenbereinigung |
| I6 Start/Assistent | Neue Basis in Native.Verify/VerifyState/RegularStartup/RecoveryService verwenden, alte Abhängigkeiten nur im Übergang | F5/Debug/Release ohne Parameter, gültige Format-2-Datei, Diagnose ohne Writer, Vorschau/Bestätigung/Resume, kein automatischer Rücksprung |
| I7 Gesamtabnahme | Keine Produktfunktionen erweitern, technische und gezielte persönliche Re-Abnahme | Alle bestehenden Launcher-/Migration-/R20-/R21-/UI-Gruppen unverändert, Debug/Release, relevante Gesamtregression; isolierte Altversionen/Downgrade und VM-Abbruch |

Synthetische Messreihe: gleiche 20/100/500/1000 Einträge wie 07C; gleicher Bestand bei 1/10/100/1000 Checkpoint-Zyklen. Kleine Testbudgets zur Zustandsabdeckung, zusätzlich Produktionsbudget 4096 über mindestens zwei Wechsel. Anzahl/Bytes **aller** Checkpoints, Backups, RecoverySafety-, Staging-, Übergangs-, Quittungs- und Quarantäneverzeichnisse messen, nicht nur aktives Journal. Start/Commit/Diagnose/Checkpoint-Latenz und Ressourcen erfassen. Erwartung: nach Einlauf bei unverändertem Ressourcenumfang und ohne geschützte Ausnahme stabiles Inventar; jede Zunahme erklären. Keine erfundenen Millisekundenziele oder bereits gemessene Verbesserung behaupten. Mit offenen/unklaren Zuständen bewusst keine normale Plateaugarantie.

Crashmatrix zusätzlich reale Prozessbeendigung im isolierten Harness an jedem persistierten Übergang und abrupten Neustart einer ausschließlich synthetischen VM. Checkpointprüfung ohne Zugriff auf Altquellen, Restore aller behaltenen Backups nach deren Entfall, geteilte Icons/Shortcuts in Kopien, aktive Multistarter-/Editorleases und unbekannte Erweiterungsfelder. Sicherheitsprüfungen dürfen bei neuer Architektur angepasst, aber keine Schutzziele durch gestrichene Assertions abgeschwächt werden. Native UI/Fokus/OLE-Gruppen sequenziell. Keine echten Preis-/API-/Nachrichten-/Geräteaktionen; Logs/Dateien/Registry vollständig isolieren.

Persönliche Nachprüfung später: gesunder regulärer Neustart, belegter kontrollierter Übergang in synthetischem Profil, Diagnose/Bestätigung eines absichtlich unterbrochenen synthetischen Writes/Restores, klare Speicher-/Fremdzustandssperre. Keine produktive Crashinjektion und keine vollständige Wiederholung aller akzeptierten Funktionsphasen ohne Anlass. Produktiver Wechsel und etwaige produktive Belegfreigabe benötigen einen eigenen konkreten Auftrag.

## 8. Erwarteter Nutzen, Risiken und Entscheidung

B entfernt bei etabliertem Neubestand die dauerhafte Abhängigkeit von allen früheren Änderungen. Normale Prüfung skaliert mit Checkpoint/Ressourcen, begrenztem Journal und begrenztem Katalog. Das beseitigt die strukturelle Ursache von C-H01 im Zielmodell, ist aber noch kein empirischer Beweis und keine Schließung des Befunds. Checkpoint-Spitzen benötigen Zeit und zusätzlichen Platz; aktuelle Ressourcen können weiterhin groß sein. Keine heimliche asynchrone Optimierung mit konkurrierenden Writes einplanen, bevor die Exklusivitätsbeweise stehen.

Wesentliche Risiken: falsche Entbehrlichkeit; neue unabhängige Basis attestiert beschädigte Herkunft; Backup nach Journalentfall nicht mehr belegbar; partieller GC wird als Altkorruption missverstanden; Writer/Restore kollidiert mit Publish; Altversion schreibt trotz Marker; unbekannte Daten lassen Speicher weiter wachsen; Stromausfall hält Publish-Reihenfolge nicht ein. Alle sind vor Freigabe der Umsetzung in den genannten isolierten Tests konkret nachzuweisen. Unzureichende Altvalidierung führt zum sicheren Halt, nicht zur erleichterten Migration.

**Zur Freigabe vorlegen:** Variante B samt R20-N1 bis N3/R21-N1 bis N3, zwei Generationen, anfänglich 4096 aktive Abschlüsse plus festzulegendem Metadatenbytebudget, 20/256-MiB-Normalpool und getrennten Schutzklassen, selbstständiger Herkunfts-/Backup-Attestierung, zweiphasigem Publish, wiederaufnehmbarer Freigabe und expliziter Downgradegrenze. Das konkrete Bytebudget sowie API-Durabilitätsdetails sind vor Implementierung der Löschfreigabe zu spezifizieren und zu testen. Keine Zustimmung fingieren; bis ausdrücklicher Entscheidung bleibt die aktuelle Architektur gültig und 07D gesperrt.
