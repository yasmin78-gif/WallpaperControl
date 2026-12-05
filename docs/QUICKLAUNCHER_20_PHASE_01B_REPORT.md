# Schnellstarter 2.0 – Abschlussbericht Phase 01B

Stand: 05.12.2026. **Phase 01B implementiert, manuelle Freigabe ausstehend. Phase 01C nicht begonnen.**

## Freigabe Phase 01A und Git

Die freigegebenen acht Phase-01A-Dateien wurden ohne weitere Dateien als Commit `827460c382d85ef611d8038292b1b574af601bd0` (`feat: add approved quicklauncher V2 model and validation`) gesichert. Das Modell, dessen Serialisierung, Validierung, Kopierfunktionen, Ressourcenverweise und technischen Eingabeschutzbudgets sind damit freigegeben. Keine Kapazitäts-/Performancezusage wird daraus abgeleitet.

Die zusätzlich beauftragten lokalen Umbenennungen wurden zuvor auf freie Zielnamen, Remote-Verweise, Tracking-Konfiguration und andere Worktrees geprüft. `git ls-remote --heads origin` lieferte ausschließlich `master`; keine der drei Quell-/Zielbezeichnungen existierte remote. Ein einziger Worktree war vorhanden. Bei der Umbenennung wurden die Commit-IDs aller drei Branches und der vollständige Porcelain-Status vor/nach der Aktion verglichen: identisch. Anschließend erfolgte der autorisierte Phase-01A-Commit.

| Lokaler Branch jetzt | Vorher | Commit |
|---|---|---|
| `feature/quicklauncher-20-phase-00` | `codex/quicklauncher-20-phase-00` | `5b0ab65` |
| `feature/quicklauncher-20-phase-01` (**aktiv**) | `codex/quicklauncher-20-phase-01` | `827460c` |
| `feature/marketing-widget-export` | `codex/marketing-widget-export` | `a68f7ac` |

Abstammung unverändert: `master` (`5ffe617`) → Marketing-Export (`a68f7ac`) → Phase-00-Freigabe (`5b0ab65`) → Phase-01A (`827460c`). Der Marketing-Commit ist weiterhin **gesondert vor Integration zu prüfen**; kein ungeprüfter Gesamtmerge. Kein Rebase, Merge, Push, Remote-Löschen oder Umschreiben vorhandener Commits. Historische Berichte bleiben unverändert. Root-AGENTS.md und der aktive Umsetzungsplan dokumentieren künftig feature/fix/refactor/docs/release als Branch-Präfixe ohne den Bestandteil codex in neuen Branch-Namen.

## Implementierte Komponenten und Abgrenzung

| Neue Datei unter `WallpaperControl/Widgets/` | Verantwortung |
|---|---|
| `LauncherStorage.cs` | ILauncherDocumentStore, expliziter Registry-Adapter, Speicher-Mutex, Read-/Commit-/Operations-Ergebnisse und Versionstoken |
| `LauncherRepository.cs` | Zentraler Writer, Load/Initialize/Commit/Restore/ResolveUncertain, unabhängige Snapshots, Readback und Veröffentlichungsgrenze |
| `LauncherBackupStore.cs` | Backupformat, Hash-/Manifestprüfung, Staging/Veröffentlichung, begrenzte Retention und Backup-Ressourcenbeweis |
| `LauncherSafeFiles.cs` | Gepinnte lokale Verzeichnisse, No-follow-Dateihandles, verwaltete Ressourcenaufnahme und Restore-Import mit Readback |
| `LauncherResourceProtection.cs` | Leases für Dokumente/Entwürfe/Kandidaten, konservative Ressourcenhaltung und ID-basierte Operationsauflösung |

Neue Tests: `WallpaperControl.RegressionTests/LauncherPersistenceTests.cs`; gezielter CLI-Schalter und Aufnahme in den Gesamtlauf im bestehenden Runner. Kein neues externes Paket und keine Projekt-/Versionsänderung.

**Keine produktive Aktivierung:** Der vorhandene Launcher, WidgetSettings, WidgetManager, UI, Legacy-Registrywert und bisherige Speicherung sind unverändert. Die neuen Komponenten werden ausschließlich von isolierten Tests konstruiert. Keine realen Launcher-Konfigurationen migriert, kein produktiver Backup-/Restore-/Bereinigungslauf, keine Installation. Neue Sicherungs-Retention entfernt nur eigene validierte Backup-Pakete bei expliziter Verwendung des noch ungebundenen Dienstes; aktive Shortcut-/Icon-Dateien werden nie gelöscht.

## Repository- und Speichervertrag

ILauncherDocumentStore benötigt eine eindeutige Identity, Acquire(), Read() und Write(json). Alle kooperierenden Writer müssen denselben Gate-Vertrag verwenden. Ein fehlender Wert ist null; ein vorhandener Wert trägt exakten Rohstring, NativeKind und IsJsonString. Der Registry-Adapter erhält **immer einen expliziten Unterpfad**, liest ohne CreateSubKey und schreibt ausschließlich `LauncherWidgetConfigurationV2` unter HKCU. Kein Defaultpfad aktiviert ihn implizit. ExpandString/Binary/DWord und andere fremde Registry-Typen bleiben mit ihrem ursprünglichen Typ und verlustfreier JSON-Repräsentation erhalten und sind nicht normal editierbar.

Load unterscheidet Missing, Valid, Corrupt, Unsupported und StorageError. Ein ungelöster Schreibausgang ist Indeterminate. Unbekannte Schema-/Elementtypen bleiben vollständig im Rohbestand erhalten. Es gibt keinen Defaults-Fallback oder automatischen Schreib-/Restore-Zugriff beim Lesen. Write/Readback darf nur das vollständige Aggregat betreffen; andere Widget-Konfigurationen gehören niemals zur Transaktion.

Initialize ist der ausdrückliche Aufruf für einen fehlenden V2-Wert, mit Revision 0; kein Legacy-Import. Commit benötigt `LauncherVersion(Revision, Hash)`. Der Hash umfasst NativeKind, IsJsonString und die exakten UTF-16-Codeeinheiten des Rohstrings (SHA-256); auch beschädigte Surrogate werden nicht durch UTF-8-Replacement miteinander verwechselt. Die JSON-/Asset-Hashes in Backups beziehen sich dagegen auf deren gespeicherte UTF-8-/Binärbytes.

Snapshot und Ergebniszustände enthalten keine intern veränderbaren DTOs. GetDocument() erstellt bei jedem Zugriff einen unabhängigen Baum. Candidate-Callbacks erhalten eine isolierte Kopie; der Writer friert sie nach Rückkehr in einen erneut validierten JSON-String ein. Das Behalten/Ändern eines übergebenen oder zurückgegebenen DTO nach dem Aufruf verändert bestätigte Daten nicht. Callbacks sind synchron, dürfen ihren Kandidaten nicht gleichzeitig von anderen Threads verändern und sollen keine externen Nebenwirkungen durchführen.

## Concurrency und Revisionsvertrag

Untersucht: `Services/SingleInstanceGuard.cs` und `Program.cs`. Der normale App-Start hält `Global\WallpaperControl.Instance.<SID>`; ein zweiter App-Prozess leitet Befehle weiter und beendet sich vor MainForm. Das schützt nicht beliebige direkte Repository-Nutzer oder Test-/Hilfsprozesse.

Deshalb gilt zusätzlich ein **prozessübergreifender** benannter Mutex pro normalisierter Speicher-Identity und Benutzer-SID, unabhängig von der App-Einzelinstanz. Der Registrypfad ist case-normalisiert; Backuppfade normalisieren auch abschließende Separatoren. Jeder Commit hält den Speicher-Gate von der ersten Zustandsprüfung bis nach Readback/Veröffentlichung. Verwaiste Mutexe werden übernommen, danach wird der tatsächliche Store erneut gelesen. Wartebudget: 15 Sekunden, Timeout ergibt strukturierten Fehler. Ein zusätzlicher Monitor schützt den Zustand eines Repository-Objekts.

Die API ist synchron: kein Await während einer threadgebundenen Mutex-Lease. Phase 01C muss den Dienst bei Bedarf außerhalb blockierender UI-Arbeit aufrufen und UI-Rückmeldungen marshallen. Tokenrevision und Rohhash müssen übereinstimmen; Revision ist writer-eigen, normale Änderungen erhöhen genau einmal. Int64-Überlauf wird vor dem Schreiben abgewiesen. Unveränderte Kandidaten erzeugen weder Revision noch Backup/Write.

Auch Reentranz wurde geprüft: Ein Mutex ist auf demselben Thread rekursiv. Reentranz im selben Repository wird gesperrt; nach sämtlichen Kandidaten-/Backup-Callbacks erfolgt unmittelbar vor dem Write eine weitere Prüfung des tatsächlichen Quellwerts. Ein über ein anderes Repository eingeschobener Commit wird so nicht überschrieben.

**Grenze:** Der Schutz gilt für kooperierende Adapter/Prozesse. Regedit, fremde Software und direkte SetValue-Aufrufe außerhalb des Vertrags sind kein atomarer Compare-and-swap. Abweichende Readbacks werden erkannt und blockiert; beliebige nicht kooperierende Zugriffe können nicht verhindert werden. Pro Repository muss derselbe Backup-/Asset-Katalog pro Aggregat verwendet werden.

## Commit-Protokoll und strukturierte Ergebnisse

1. Repository-Monitor und Store-Mutex erwerben; echten Store erneut lesen und Status sowie erwartete Revision/Hash prüfen. Fehlend darf nur Initialize erzeugen; beschädigte/unbekannte Werte sind für normale Commits gesperrt.
2. Kandidaten tief kopieren. Änderungen nur am exklusiven Kandidaten über einen synchronen Callback anwenden; LauncherOperations löst Widgets/Items nach IDs auf. Fehlende IDs können als OperationDecision.Reject gemeldet werden.
3. Gesamtmodell vollständig validieren, writer-eigene Revision schützen und behauptetes ManagedShortcut-Eigentum gegen den konfigurierten GUID-/Verzeichniskatalog prüfen. Keine Datei-Existenzprüfung als Löschgrund.
4. Kandidat serialisieren; unveränderten Inhalt erkennen, andernfalls Revision kontrolliert erhöhen und nochmals vollständig serialisieren/validieren. Den Kandidaten in einen unabhängigen String einfrieren, In-flight-Ressourcen halten.
5. Vorherigen vorhandenen Rohstand samt Ressourcen sichern. Bei Initialisierung eines tatsächlich fehlenden Werts gibt es noch keinen vorherigen Bestand zu sichern. Fehlende oder kaputte erforderliche Sicherung verhindert den Write.
6. Nach allen Vorbereitungscallbacks den Quellwert unmittelbar vor dem Write nochmals vergleichen. Bei Änderung Konflikt statt Überschreiben.
7. Gesamtdokument in genau einem Store-Wert schreiben. Eine Write-Exception bedeutet ausdrücklich nicht, dass nichts geschrieben wurde.
8. Bis zu zwei Readback-Versuche: exakter neuer Rohwert/Hash und erwartete Revision bestätigen den Commit; eindeutig alter Wert bestätigt WriteFailed ohne Runtime-Veränderung. Anderer Wert oder ungelöster Lesefehler setzt Indeterminate.
9. Erst nach Bestätigung den neuen Runtime-Snapshot samt Ressourcen-Lease veröffentlichen. Nachgelagerte Benachrichtigungsfehler werden als NotificationFailed am erfolgreichen Ergebnis markiert. Kein Gegenschreiben oder Rollback des bereits bestätigten Dokuments.
10. Referenzfreiheit nur bei eindeutigem Zustand weiter prüfen; keine aktive Ressourcenlöschung implementiert.

| Ergebnis | Bedeutung für späteren Aufrufer |
|---|---|
| Committed | Persistenter Stand per Readback bestätigt; unabhängigen Snapshot verwenden |
| Unchanged | Keine Änderung, keine neue Revision/Backup/Write |
| Conflict | Revision/Hash oder Quelle während Vorbereitung geändert; aktuellen Stand explizit neu lesen und fachliche ID-Operation neu bewerten |
| Missing / Blocked | Kein bearbeitbarer Bestand bzw. unbekannter/gesperrter Zustand; niemals Defaults zurückschreiben |
| Invalid / SerializationFailed / OperationFailed | Kandidaten-/Modell-/Serializer-/Operationsfehler vor Write; alter bestätigter Zustand bleibt |
| BackupFailed / RestoreFailed / ReadFailed | Vorbereitung/Lesen gescheitert; keine aktive Teilübernahme |
| WriteFailed | Alter Wert durch Readback erkannt; kein neuer Runtime-Snapshot |
| Indeterminate | Ergebnis nicht eindeutig; weitere Writes und Freigabe zur Bereinigung gesperrt |
| RevisionOverflow | Neue zulässige Revision nicht darstellbar; kein Write |

Fehler enthalten Status, maschinenlesbaren ErrorCode, ggf. Backup-ID und lesbare Validierungscodes/Pfade. Keine vertraulichen Rohdaten/Startargumente werden geloggt. Eine spätere Oberfläche muss diese Statusgruppen lokalisieren und konkret erklären; die Infrastruktur selbst öffnet keine Dialoge.

ResolveUncertain ist ein **expliziter reiner Leseaufruf**: Nur wenn der reale Store exakt dem vorgemerkten alten oder neuen Zustand entspricht, wird die Sperre aufgehoben und dieser bestätigte Stand veröffentlicht. Ein dritter Wert bleibt gesperrt. Load darf einen ungelösten Zustand nicht still zurücksetzen. Die Sperre ist pro Repository-Lebensdauer im Speicher; nach Prozessneustart wird ausschließlich der real gelesene und validierte Store bewertet, nichts automatisch wiederhergestellt.

## Backupformat und Sicherheitsvertrag

Ein separat übergebener Backup-Root enthält GUID-benannte veröffentlichte Pakete. Vorbereitung erfolgt unter `.pending-<GUID-N>`, Veröffentlichung erst nach vollständiger Prüfung als `<GUID-N>`. Keine ungeprüfte Verzeichnisstruktur wird als Restore-Punkt behandelt.

```text
<BackupRoot>/<BackupId-N>/
  document.json          exakter Rohstring als striktes UTF-8
  manifest.json          FormatVersion 1
  manifest.sha256        SHA-256 der exakten Manifestbytes
  <resource-GUID-N>.lnk  eigene Shortcut-Bytes
  <resource-GUID-N>.png  eigene Icon-/Favicon-Bytes
```

Manifestfelder: FormatVersion, Id, CreatedUtc, Protected, NativeKind, IsJsonString, RawHash, SchemaVersion, Revision, ResourcesComplete und Assets. Eine Asset-Zeile enthält OriginalPath, Kind, State, StoredName, Hash und Length. Pflichtfelder, Typen, erwartete Ressourcenzahl, eindeutige Namen, Source-Header und Hashes werden geprüft. Keine zusätzlichen Unterverzeichnisse oder unerwarteten Paketdateien. Doppelte JSON-Property-Namen sind verboten. Schema/Revision bleiben auch bei nicht unterstützter Quelle erhalten, soweit der JSON-Header lesbar ist.

State=Owned bedeutet unabhängige Bytekopie mit Hash; Missing dokumentiert eine bereits fehlende eigene Ressource ohne Datensatzlöschung; External bleibt eine reine Referenz ohne Datei-Lesezugriff/Kopie. Programme und Benutzerdokumente werden nicht kopiert. Ein ManagedShortcut außerhalb des expliziten Shortcut-Roots ist kein Eigentumsbeweis und wird abgewiesen. Eigene Icons sind direkte GUID-N-PNG-Dateien im expliziten Icon-Root; eigene Shortcuts direkte GUID-N-LNK-Dateien im Shortcut-Root. Gleiche Ressourcenpfade bleiben in den jeweiligen Verwendungen erhalten; bei Restore wird pro Originalpfad ein neuer Import gemeinsam verwendet. Unterschiedliche Bytes für denselben geteilten Originalpfad machen das Paket ungültig.

Datei-I/O verwendet lokale absolute Laufwerkspfade, gepinnte Verzeichnis-/Vorfahrenhandles ohne Delete-Sharing und No-follow-Dateihandles. Reparse Points/Junctions, unerwartete Objekttypen, Hardlinks, Traversal, Alternate Data Streams und unzulässige Paketnamen werden abgewiesen. Neue Dateien werden ausschließlich mit CreateNew geschrieben, WriteThrough und Flush(true) ausgeführt; Restore prüft zusätzlich den Datei-Readback. UNC-/Gerätepfade sind nicht Teil dieses Vertrags. Der Schutz ist kein ACL-Sandboxversprechen gegen einen böswilligen Prozess mit denselben Benutzerrechten. Hashes erkennen Integritätsfehler, sind keine digitale Signatur.

Grenzen: 16 MiB Roh-JSON gemäß Modellbudget, 4 MiB Manifest, 64 MiB pro verwalteter Ressourcendatei und zusätzlich das Gesamtbudget unten. Summen werden geprüft; übergroße Pakete werden abgewiesen. Diese Schutzwerte sind keine Rendering-Kapazitäten. Nicht UTF-8-kodierbare beschädigte Rohstrings verhindern ein Backup/Restore kontrolliert, statt den vorhandenen Store zu überschreiben.

## Retention – konkrete Parameter zur Freigabe

**Empfehlung und implementierter Default: 20 gültige Pakete, insgesamt 256 MiB unter dem Backup-Root, höchstens ein zusätzliches Vorbereitungs-/unklares Paketverzeichnis (insgesamt maximal 21 vom Dienst angelegte Verzeichnisse).** Geschützte Baselines und bekannte unvollständige Pakete zählen beim Platzbudget mit. Ein geschütztes erstes Legacy-Backup darf niemals automatisch gelöscht werden; eine zweite geschützte Baseline im selben Katalog wird abgewiesen.

Bei Platzbedarf können nur alte, vollständig validierte, nicht geschützte V2-Pakete entfernt werden. Der letzte gültige Punkt bleibt bei der Platzvorbereitung erhalten. Nach erfolgreicher Paketveröffentlichung wird die Anzahl begrenzt; das neu veröffentlichte Paket bleibt geschützt vor dieser Retention. Beschädigte, unvollständige und in ihren Ressourcen unklare Archive werden nicht blind gelöscht. Sie zählen mit und können weitere Sicherungen/Writes blockieren. Quota-/Zugriffsfehler führen zu BackupFailed und keinem aktiven Write. Ein zusätzliches Übergangspaket kann bei Fehlern verbleiben; weitere unbegrenzte leere Staging-Verzeichnisse werden verhindert. Bereits fremd/manuell vergrößerte Roots werden nicht automatisch bereinigt, sondern blockiert.

Diese Strategie begrenzt auch bei häufigem Umsortieren/Positionsänderungen den Plattenverbrauch. Unveränderte Kandidaten erzeugen gar keine Sicherung. Echte Änderungen sichern jeweils den vorherigen Gesamtzustand; es gibt bewusst keine Zeitgarantie für 20 historische Punkte und keine deduplizierte Blob-Parallelarchitektur. Spätere UI-Geometrie sollte wie bisher am Ende eines Drags statt pro MouseMove committen. Eine Zusammenfassung von Hintergrund-Icon-Patches muss fachlich ID-/revisionssicher erfolgen. Bei großen Assetbeständen kann das Platzbudget einen Commit verweigern, wenn der letzte gültige Punkt plus neues Paket nicht gemeinsam passen; niemals den letzten Punkt dafür opfern.

Für Phase 01C steht Create(raw, protect:true, knownResources:plan) bereit: synthetisch getestet werden der unveränderte Legacy-Rohbestand und explizit bekannte eigene Assets unabhängig archiviert. Es wird dabei **keine Vollständigkeit unbekannter Legacy-Ressourcen behauptet** (ResourcesComplete=false). Der verifizierte Migrationsplan muss später alle bekannten Rohverweise liefern; unbekannte Semantik bleibt konservativ gehalten. Die Rohquelle wird nicht durch einen V2-Parser gefiltert oder migriert.

## Restore-Verfahren

Restore(BackupId, expectedStoredHash) ist ein ausdrücklicher Aufruf ohne Oberfläche. Zuerst wird der aktive Store unter dem Writer-Gate gegen den erwarteten Hash geprüft. Manifest, JSON und alle benötigten Asset-Hashes des ausgewählten Pakets werden vollständig geprüft. Ein nicht unterstützter Raw-Archivpunkt ist kein automatisch in V2 übersetzbarer Restore-Kandidat.

Vor jeder Ressourcenübernahme wird der aktuelle Rohbestand gesichert, auch wenn dieser beschädigt oder nicht unterstützt ist. Das ist ausschließlich bei diesem expliziten Wiederherstellungsaufruf erlaubt; normale Commits bleiben gesperrt. Eigene Assetbytes werden in neue GUID-Dateien importiert, per Hash/Readback geprüft und sämtliche betroffenen Item-/Job-/Ordner-Verweise gemeinsam umgeschrieben. Externe und bereits fehlende Referenzen bleiben erhalten. Kandidat und neue Revision laufen anschließend durch denselben Commit-/Readback-/Veröffentlichungspfad.

Ein Vorbereitungsfehler verändert den aktiven Store nicht. Erfolgreich vorbereitete, aber wegen eines späteren Fehlers unreferenzierte Importdateien werden konservativ liegen gelassen; keine aktive Datei wird gelöscht oder überschrieben. Paketvalidierung und Platzbudgets verhindern unkontrolliertes Backupwachstum, eine produktive Bereinigung solcher Importreste ist noch nicht freigegeben. Keine automatische Wiederherstellung beim Start/Lesen.

## Ressourcenhaltung

LauncherResourceProtection registriert unabhängige Leases für bestätigte Dokumente, aktive Entwürfe und eingefrorene In-flight-Kandidaten. Eine neue bestätigte Lease ersetzt die alte erst bei Publish. Geteilte Pfade bleiben erhalten, solange mindestens eine Lease oder ein gültiges Backup sie referenziert. Unbekannte Extension-Felder können künftige Ressourcen bedeuten und blockieren eine Clearance-Aussage ebenso wie unbekannte Rohbestände, unvollständige Pakete oder Indeterminate. Im Zweifel alles behalten.

InspectResources vereinigt lokale Leases und Backup-Referenzen und liest unter dem Store-Gate den realen Wert erneut. Abweichung vom bestätigten Snapshot, laufender Commit, Disposed-Zustand, Lesefehler oder Unklarheit sperren CanConsiderCleanup. **Diese Aussage ist eine notwendige Voraussetzung, keine Löschberechtigung.** Aktive Entwurfsleases sind pro Prozess; Phase 01C muss sie in den primären UI-Prozess integrieren. Eine zukünftige Bereinigung benötigt weiterhin exklusiven Store-Zugriff, Eigentumsprüfung und vollständige Kenntnis aller möglichen Entwurfs-/Hilfsprozessreferenzen. Kein produktiver Löscher wird hier aktiviert.

## Fehler- und Crashmatrix

| Grenze / Fehler | Verhalten und nachgewiesener Zustand |
|---|---|
| Load fehlend / kaputt / Version zu neu / fremder Registry-Typ | Unterscheidbare Ergebnisse, Rohdaten erhalten, kein Write und kein Defaults-Fallback |
| Stale Token / parallele Writer / eingeschobener Repository-Commit | Konflikt; kein verlorenes Update, ein Gewinner bei identischer Ausgangsrevision |
| Mutation / Validierung / Serialisierung / Überlauf | Alter bestätigter Zustand unverändert; Fehler vor persistentem Write |
| Backup / Quota / Dateizugriff / Ressourcenaufnahme gescheitert | Kein aktiver Write; vorheriger letzter gültiger Wiederherstellungspunkt bleibt |
| Backup vor Manifest oder vor Veröffentlichung unterbrochen | `.pending` bleibt unveröffentlicht; nicht als Restore-Punkt verwenden, Ressourcen Clearance gesperrt |
| Manifest-/JSON-/Asset-Hash falsch oder Traversal/Junction/Hardlink | Ablehnung; keine externe Dateiübernahme und kein aktiver Restore |
| Write wirft vor Speicherung, Readback alt | WriteFailed, alter Runtime-/Store-Zustand |
| Write wirft nach Speicherung, Readback neu | Committed mit korrekter neuer Revision |
| Ein Readback schlägt fehl, zweiter erkennt neu | Committed nach Verifikation |
| Beide Readbacks unlesbar oder dritter unbekannter Wert | Indeterminate, alter bestätigter Runtime-Snapshot bleibt, weitere Writes/Clearance gesperrt |
| Benachrichtigung nach bestätigtem Commit wirft | Persistenter neuer Zustand bleibt; Committed + NotificationFailed, kein Gegenschreiben |
| Restore-Vorbereitung/Import oder erwarteter Source-Hash fehlerhaft | Aktiver Zustand unverändert, ggf. vorbereitete eigene Restdateien behalten |

**Echte getrennte Prozesse wurden an sechs Checkpoints vom Elternprozess beendet:** BackupFilesPrepared, BackupValidated, BackupPublished, BeforeWrite, AfterWrite und CommitConfirmed. Vor Write blieb exakt der alte Rohwert mit Revision 0, nach Write der neue vollständige Rohwert mit Revision 1 erhalten. Jeder Wiederanlauf konnte den verwaisten Mutex übernehmen und anschließend erfolgreich einen neuen Commit durchführen. Zwei weitere gleichzeitig gestartete Prozesse auf demselben isolierten Registrywert ergaben genau einen erfolgreichen Commit und einen Konflikt.

Nachgewiesen sind die kontrollierten Prozessabbrüche an diesen Grenzen, simulierte Write-/Readback-/Backup-/Import-/Serialisierungsfehler, Integritätsprüfungen und sicherer Wiederanlauf. **Nicht nachgewiesen:** Stromausfall, beschädigte Hardware, ein Abbruch innerhalb des Kernel-SetValue-Aufrufs oder der NTFS-Metadatenveröffentlichung, Manipulation durch nicht kooperierende gleichberechtigte Prozesse oder absolute Storage-Durabilität. WriteThrough/Flush und ein Registry-Wert ersetzen diesen Nachweis nicht. Kein verteiltes ACID-Versprechen zwischen Registry und Dateisystem. Backups und Fail-closed-Verhalten sind die zusätzliche Wiederherstellungsebene.

## Prüfung: Persistenz- und Transaktionssuite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-persistence-checks
```

**Exitcode 0, 92 Prüfungen bestanden.** Die Suite verwendet ausschließlich eindeutige temporäre Verzeichnisse, Memory-/Fault-Adapter, HKCU-Testschlüssel unter `Software\WallpaperControl.LauncherPersistence-<GUID>`, synthetische Dokumente und Bytes. Die Kindprozesse akzeptieren nur diese Fixturepfade/-schlüssel. Keine echten Launcher-Konfigurationen. Junction-/Hardlink-Fixtures werden lokal erzeugt und entfernt; externe Quelldaten bleiben unverändert. Kein bestehender Test abgeschwächt oder entfernt. Neue Suite zusätzlich im vollständigen Runner registriert.

## Prüfung: freigegebene V2-Modellsuite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-document-checks
```

**Exitcode 0, 100 Prüfungen bestanden.** Bestehender Phase-01A-Code und dessen Tests unverändert.

## Prüfung: Launcher-Widget-Suite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-widget-checks
```

**Exitcode 0, 135 Prüfungen bestanden.** Bestehende Legacy-Speicherung, Starts, native Shortcuts/Icons, Drops und UI-Layout weiterhin funktionsfähig.

## Prüfung: Website-Icon-Suite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-website-icon-checks
```

**Exitcode 0, 114 Prüfungen bestanden.** Bestehende Icon-/Namens-/Preview-/Cancel-/Persistenzprüfungen unverändert erfolgreich.

## Prüfung: Release-Build

```powershell
dotnet build WallpaperControl.sln -c Release --no-restore
```

**Erfolgreich, 0 Warnungen, 0 Fehler.** Anwendung und sämtliche fünf Solution-Projekte gebaut; RegressionTests separat durch seinen Release-Testlauf gebaut. Kein vollständiger Gesamttestlauf oder manueller Desktop-/DPI-/Hardware-Crashtest behauptet.

## Konkrete Integrationsübersicht für Phase 01C

Die folgenden produktiven Stellen wurden erneut untersucht und **noch nicht umgestellt**. Kein bestehender Launcher-Writer darf nach späterer Umschaltung parallel in Legacy schreiben oder ein altes UI-Snapshot in V2 zurückprojizieren.

| Stelle | Heutiges Verhalten | Erforderliche Integration in 01C |
|---|---|---|
| WidgetSettings.Load, WidgetSettings.cs:112 | Legacy-JSON über normalisierenden Parser laden | V2-Load vor Legacy-Import prüfen; Missing von Corrupt/Unsupported trennen; Rohquelle vor alter Filterung lesen; keine automatischen Defaults-Writes |
| WidgetSettings.Save, :266 | Legacy zusammen mit anderen Registry-Werten schreiben | Nach freigegebener Umschaltung Legacy-Wert unverändert lassen; Launcher ausschließlich Repository. Andere Widgets weiterhin separat, niemals Teil der V2-Transaktion |
| SaveLauncherEntries, :213–226 | Gesamte flache Liste sofort speichern; schreibt außerdem EmailWatcherConfiguration | ID-basierte Kandidatenoperationen auf bestätigtem V2-Token; EmailWatcher nicht in neuen Commit übernehmen; strukturierte Fehler an UI melden |
| WidgetSettings.Clone, :371 | Flache LauncherSettings-Kopie | V2 nur als unabhängige Snapshot-/Dokumentkopie über DeepCopy bzw. GetDocument; keine intern geteilten DTOs |
| WidgetManager-Konstruktion und Start | WidgetSettings laden und einzelne Launcher-Form erstellen | Explizit einen langlebigen Repository-/Protection-/Backup-/Asset-Kontext pro Aggregat besitzen; Registry-Adapter erst in 01C bewusst aktivieren; LegacyLayout-Ansicht aus dem bestätigten V2-Snapshot ableiten |
| WidgetManager.Launcher.SaveLauncherEntries, :18–39 | Shortcut-Kopie, Vollisten-Save, Favicon-Merge, anschließend flache Cleanup-Listen | Importe mit Entwurfslease vorbereiten; fachliche Create/Edit/Delete/Reorder-Patches mit erwarteter Revision/IDs. Erst bestätigten Commit anzeigen; bei Konflikt neu bewerten, keine alte Liste pauschal überschreiben |
| ApplyLauncherWidget, :48–75 | Alte .lnk-Übernahme einmalig beim Anwenden, ggf. SaveLauncherEntries | Diese automatische Legacy-Übernahme vor V2-Migration koordinieren/ersetzen; keine doppelte Migration. Erst Rohbackup und stabilen Migrationsplan, dann V2 initialisieren |
| Positionscallback, WidgetManager.Launcher.cs:69 | settings.Save aus Fensterbewegung | ID-basierter Geometriepatch, bevorzugte Position/DPI erhalten; kein allgemeiner Legacy-Save. Darstellungs-Preview separat behandeln |
| Preview, WidgetManager.cs:101 | Darstellung ersetzen, Live-Position und separat gespeicherte Entries bewahren | Präsentations-Overlay pro Widget-ID über aktuellem Repository-Snapshot; Inhalte/Struktur und aktuelle Live-Position nicht aus alter Baseline ersetzen |
| CommitPreview, :198 | Aktuelle Entries/Position in Darstellungsstand übernehmen und speichern | Aktuelles Token laden, ausschließlich bestätigte Präsentationsänderung patchen; andere Widgetwerte außerhalb der Launcher-Transaktion |
| CancelPreview, :233 | Alte Darstellung zurück, aktuelle Entries bewahren | Nur Overlay entfernen; kein Wiederherstellen eines alten V2-Dokuments oder Wiederbeleben gelöschter IDs |
| WidgetEditSession.Equal, :74 | Entry-Inhalte bewusst aus Dirty-Vergleich ausnehmen | D12 erhalten: Inhalts-/Strukturaktionen sofort und explizit, Darstellungsentwurf verwerfbar; kein Revisionsrollback durch Discard |
| Async Favicon LoadLauncherFavicon, :94–112 | Liste anhand Id/Target aktualisieren und SaveLauncherEntries | Global eindeutige Element-ID und Ziel/FaviconFor gegen aktuellen Stand prüfen, dann kleinsten Patch committen. Verschobene Elemente über aktuellen Owner finden; gelöschte oder zielveränderte Einträge nicht überschreiben |
| LauncherEntryForm:81/124/135 | Entwurfsimport, Preview-Result und Dispose bereinigen nur mit Result-Liste | Aktive Dialog-/Download-Leases registrieren; neue Dateien bis bestätigtem Commit oder sicher abgeschlossenem Abbruch halten; andere Widget-/Job-/Backup-Verweise berücksichtigen |
| LauncherShortcutStore.Update | Kopieren, Callback-Save, danach Listenbereinigung, Take(100) | Eigentums-/Reparse-Schutz weiterverwenden; V2 ohne 100er-Kürzung. Kopien vor Commit vorbereiten, globale Referenzen statt zweier flacher Listen prüfen |
| LauncherWebsiteIcons.DeleteUnused und SaveImageAsync-Catch | Lokale Kandidaten gegen flache Eintragsliste bereinigen | Kein produktiver V2-Cleanup ohne exklusiven Gate, vollständige Draft-/Backup-/Job-/Containerreferenzen und Eigentumsnachweis. Unklare Bestände niemals bereinigen |
| MainForm.Navigation:59–60, LauncherEntryList, LauncherWidgetForm | Einzelne Read-/Save-Delegates und Benachrichtigung | Bestehende Oberfläche zunächst verlustfrei an ID-/Revisionsvertrag adaptieren; UI-Callbacks auf UI-Thread marshallen; keine neue Mehrinstanz-UI in 01C vorziehen |

Migrationsvoraussetzungen bleiben: stabiler Rohdatenplan/ID-Reparatur, Erhalt unbekannter Datensätze, gesicherte Legacy-Assets und idempotente Initialisierung. Der neue Vertrag deckt sämtliche dokumentierten Schreibarten als fachliche Candidate-Patches ab. Er implementiert deren Umstellung bewusst noch nicht. Geschützte Legacy-/unbekannte Archive bleiben in ihrer Ressourcenbewertung unklar, bis ein quellformatspezifischer vollständiger Plan nachgewiesen ist; bis dahin Ressourcen halten.

## Abweichungen, offene Entscheidungen und Voraussetzungen

Keine funktionale Abweichung vom beauftragten Phase-01B-Umfang. Die Runtime wird absichtlich als bestätigter Rohstring statt als langfristig geteilter mutable DTO-Baum gehalten. Diese Konkretisierung verhindert Alias-Mutationen. Synchroner Writer und separate, explizite Gate-Verträge sind implementiert; UI-/Async-Anbindung folgt erst in 01C. Neue Modell-/Validierungsregeln aus Phase 01A wurden nicht geändert.

Zur manuellen Freigabe stehen die **neuen Backup-/Retention-Parameter** (20 Pakete, 256 MiB Gesamtbudget, 64 MiB je Asset, 4 MiB Manifest, ein zusätzlicher Übergangsslot) und ihre Fail-closed-Folgen. Geschützte/unklare Archive können Speicherplatz dauerhaft binden und spätere Writes blockieren. Für den späteren Legacy-Import muss ein verifizierter vollständiger Ressourcenplan erstellt werden; die vorhandene Raw-Archiv-API nimmt bekannte Verweise bereits auf, behauptet aber keine Kenntnis unbekannter Rohfelder. Keine automatisch entschärfte Ressourcenhaltung.

Vor produktiver Integration außerdem sicherstellen: nur ein Aggregatkontext pro Store, vollständige Draft-/Download-Leases im primären Prozess, keine direkten V2-SetValue-Aufrufe, keine verbliebenen alten Launcher-Writer/Cleanup-Pfade nach Umschaltung und kein UI-Threadblock durch den synchronen Dienst. Importreste und unvollständige Pakete benötigen später einen gesondert prüfbaren Umgang; keine automatische Löschung im Zweifel. Native Crash-Tests sind kein Stromausfallnachweis.

## Geänderte Dateien und aktueller Git-Status

Aktiv: `feature/quicklauncher-20-phase-01`, HEAD `827460c382d85ef611d8038292b1b574af601bd0`. Phase-01B-Code, Bericht und Branch-Konvention bleiben **vollständig uncommittet und unstaged** zur manuellen Abnahme:

```text
 M WallpaperControl.RegressionTests/Program.cs
 M WallpaperControl.RegressionTests/README.md
 M docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md
?? AGENTS.md
?? WallpaperControl.RegressionTests/LauncherPersistenceTests.cs
?? WallpaperControl/Widgets/LauncherBackupStore.cs
?? WallpaperControl/Widgets/LauncherRepository.cs
?? WallpaperControl/Widgets/LauncherResourceProtection.cs
?? WallpaperControl/Widgets/LauncherSafeFiles.cs
?? WallpaperControl/Widgets/LauncherStorage.cs
?? docs/QUICKLAUNCHER_20_PHASE_01B_REPORT.md
```

Nur der bestehende Test-Runner erhielt Codeänderungen; neue Anwendungskomponenten bleiben ungebunden. Bestehende produktive Launcher-/Widget-/Speicherdateien sind gegenüber dem freigegebenen Phase-01A-Commit unverändert. Root-AGENTS.md enthält die angeforderte Branch-Konvention; aktive Planung und Test-README sind aktualisiert. Historische Berichte unverändert. Dokumentpfade, Änderungsgrenze und Whitespace-/Konfliktmarker geprüft. Build-/Testausgaben befinden sich in ignorierten Buildverzeichnissen bzw. wurden als isolierte Fixtures entfernt.

## Freigabehalt

**Die Arbeit hält hier ausdrücklich zur manuellen Freigabe an. Phase 01C wurde nicht begonnen und wird nicht eigenständig begonnen.** Keine produktive V2-Umschaltung, Migration, Installation, Versionsanhebung, kein Merge/Rebase/Push und keine Remote-Branch-Löschung.
