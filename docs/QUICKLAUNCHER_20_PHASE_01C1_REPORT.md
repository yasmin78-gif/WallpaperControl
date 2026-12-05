# Schnellstarter 2.0 – Abschlussbericht Phase 01C.1

Stand: 05.12.2026. **Isolierter Migrationsmechanismus implementiert; manuelle Freigabe ausstehend. 01C.2 und 01C.3 nicht begonnen.**

## Freigabe und Git-Vorbereitung

Phase 01B einschließlich Fail-closed-Vertrag und Backup-Parametern (20 Pakete, 256 MiB Gesamtbudget, 64 MiB je verwalteter Datei, 4 MiB Manifest, ein Übergangsslot, dauerhaft geschützte Legacy-Sicherung) ist vollständig freigegeben. Ausschließlich die elf zu 01B und der Branch-Konvention gehörenden Dateien wurden zunächst als Commit `59d05116cc1072a13d14ead4c95452c9ebb2559d` (`feat: add approved launcher V2 transactional persistence and backups`) gesichert. Danach war der Arbeitsbaum sauber.

Aktiv bleibt `feature/quicklauncher-20-phase-01`. Abstammung unverändert: `master` (`5ffe617`) → Marketing-Export (`a68f7ac`) → Phase-00-Freigabe (`5b0ab65`) → Phase-01A (`827460c`) → Phase-01B (`59d0511`). Geerbte Marketing-Änderungen bleiben separat vor Integration zu prüfen. Keine neuen Branches, keine Historienbereinigung, kein Rebase/Merge/Push. Alle Änderungen für 01C.1 bleiben uncommittet und unstaged.

## Implementierte Komponenten und Abgrenzung

| Datei unter `WallpaperControl/Widgets/` | Verantwortung |
|---|---|
| `LauncherLegacyMigrationReader.cs` | Eigenständige Roh-JSON-Analyse, bekannte Einstellungen, Einträge, Reparaturen, Quarantäne, Ressourcenplan und validierter V2-Kandidat |
| `LauncherMigrationPlan.cs` | Versioniertes Plan-/Reparatur-/Archivformat, deterministische Identitätsfunktion und unabhängiger Zugriff auf den Kandidaten |
| `LauncherMigrationArchive.cs` | Exakte UTF-16-Codeeinheiten, nur migrationsinterne historische Ressourcenregeln, geschütztes und wiederverwendbares Migrationsarchiv im bestehenden Backup-System |
| `LauncherMigrationCoordinator.cs` | Read-only Legacy-Quelladapter, expliziter isolierter Ablauf, Zustandsprüfung, Sicherung, Quellhash-Prüfung und Repository-Initialisierung nur in übergebenen Teststores |

Erweiterungen an `LauncherBackupStore.cs`: Format 2 für Roh-/Planarchive; Format 1 weiterhin les-/schreibbar. `LauncherSafeFiles.cs` wird lediglich partial, damit die zusätzlichen Regeln im isolierten Migrationsmodul bleiben. `LauncherRepository.cs` lehnt Format-2-Legacy-Archive beim normalen V2-Restore ausdrücklich ab; dadurch kann kein blockierter Rohbestand über einen anderen Einstieg versehentlich als V2 aktiviert werden.

Neue Tests in `WallpaperControl.RegressionTests/LauncherMigrationTests.cs`; bestehender Runner ergänzt um Migrationssuite, abgesicherten Test-Kindprozess und rein synthetische Planausgabe. Keine neue Bibliothek/Projekt-/Versionsänderung.

**Keine produktive Anbindung:** WidgetSettings, WidgetManager, vorhandene Schnellstarter-Oberfläche und produktive Legacy-Schreib-/Cleanup-Wege sind unverändert. Keine realen Benutzerkonfigurationen gelesen oder migriert, kein produktiver V2-Start, keine sichtbaren neuen Widgets, Ordnernavigation oder Multistart-Ausführung. Kein Installationslauf, keine Ressourcenbereinigung aktiviert.

## Unterstützte Legacy-Formate und historische Prüfung

Die Quellhistorie wurde ausdrücklich geprüft:

- `002f5ff`: ursprünglicher Schnellstarter mit LauncherSettings und flacher Liste aus Id/Name/Target/Arguments/ManagedShortcut.
- `1483ac5`: Ergänzung um CustomIcon/Favicon/FaviconFor. Einstellungsobjekt und Grundstruktur bleiben gleich.
- `d65e799`: automatische Website-Namen ändern die Bedeutung des vorhandenen Name-Felds nicht; kein zusätzliches persistentes Schema.

Beide bekannten Modellvarianten verwenden ein **unversioniertes JSON-Objekt** im Legacy-Wert `LauncherWidgetConfiguration`: Enabled, Locked, Style, ShowNames, Columns, MaximumHeight, Location und Entries. Fehlende optionale Felder werden kontrolliert anhand bekannter Defaults behandelt; Entries fehlt/null ist ein explizit dokumentierter leerer Altbestand. Andere Datensatzformen werden archiviert, nicht als angeblich historisch unterstützt erraten.

Ebenfalls historisch geprüft: ShortcutStore erzeugt seit `002f5ff` GUID-N-LNK-Dateien unter LocalApplicationData/WallpaperControl/Launcher/Shortcuts. WebsiteIcons erzeugt seit `1483ac5` GUID-N-PNG-Dateien unter dem entsprechenden Icons-Verzeichnis. Das entspricht den strikten 01B-Eigentumsregeln. Für abweichende/manuell veränderte Bestände gibt es eine zusätzliche **nur migrationsinterne** Regel für direkt referenzierte Dateien mit anderen Namen innerhalb explizit übergebener vertrauenswürdiger Roots. Das ist keine Behauptung, dass veröffentlichte Versionen beliebige andere Verzeichnisse als Eigentum verwendet hätten.

Kompatibilitätserweiterungen: gültige String-Stilnamen, explizite Width/Height und optionales WorkingDirectory können aus vorhandenen Rohfeldern übernommen werden. Sie wurden nicht als eigene historische Schema-Version nachgewiesen. Unbekannte weitere Einstellungen (z. B. Opacity/Transparenz) werden als LegacyProperties und im Original erhalten, aber nicht als neue aktive Renderingfunktion erfunden.

## Algorithmus und Werterhalt

1. V2-Zustand prüfen, bevor überhaupt Legacy gelesen wird. Vorhandenes gültiges V2 hat immer Vorrang, auch eine absichtlich leere Widgets-Liste. Beschädigtes/nicht unterstütztes V2 sperrt die Migration.
2. Expliziten read-only Legacy-Adapter verwenden: fehlender Wert ist kein leeres Standarddokument. Keine CreateSubKey-/Write-/ExpandEnvironmentVariables-Aktion beim Lesen.
3. Unveränderten Quellwert samt NativeKind/IsJsonString hashen. Nicht unterstützte Typen oder beschädigte UTF-16-Werte werden nicht als Konfiguration interpretiert; eine verlustfreie Sicherung bleibt möglich.
4. Roh-JSON direkt mit JsonDocument analysieren; **LauncherSettings.Parse wird niemals als Datenquelle verwendet**. Keine 100er-Grenze, Filter-Deduplizierung, PATH-Auflösung, Datei-Existenzprüfung oder HTTP-/Icon-Nachladung.
5. Struktur, bekannte Einstellungen und jede ursprüngliche Listenposition analysieren. Ersten gültigen Original-GUID erhalten; leere/fehlende/ungültige/doppelte Identitäten deterministisch neu zuordnen.
6. Genau einen Einzelstarter pro darstellbarem Datensatz erzeugen, Reihenfolge erhalten. Keine Ordner, Multistarter oder automatische Gruppierung. Fehlende Startziele werden nicht erfunden; nicht existente Programme/Dateien mit syntaktisch zulässigem Ziel bleiben erhalten.
7. Nicht darstellbare Datensätze vollständig und positionsbezogen archivieren. Bei nicht ausreichend interpretierbarer Gesamtstruktur oder ausschließlich nicht darstellbaren Einträgen keine Initialisierung.
8. Gesamtmodell validieren und durch den vorhandenen V2-Writer serialisieren/roundtrip-prüfen. Ergebnis und Blocker im Plan festhalten.
9. Quelle, Plan, Reparaturen/ID-Zuordnungen/Archive und eindeutig bekannte eigene Assets geschützt sichern und vollständig verifizieren. Quelle vor Initialisierung erneut vergleichen.
10. Ausschließlich nach bestätigter Sicherung den Kandidaten über Repository.Initialize in den explizit übergebenen isolierten Store übernehmen. Provenienz trägt dann Status Completed. Legacy bleibt unverändert.

Erhalten werden Name und Target exakt, Arguments bei geeigneten Programmen, CustomIcon/Favicon/FaviconFor, Enabled/Locked, ShowNames, Style, Columns, MaximumHeight und Location. Ein leerer Name kann kontrolliert durch das bereits vorhandene Ziel als lesbare Bezeichnung ersetzt werden; der Originalwert und die Reparatur stehen im Archiv. Fehlende/ungültige Ziele bleiben in Quarantäne. Bei .lnk/Ordner-/Datei-/URL-Zielen werden unwirksame separate Arguments/WorkingDirectory ausdrücklich als Reparatur archiviert, damit die bisherige Shell-Semantik erhalten bleibt. Die .lnk-Datei selbst wird niemals aufgelöst oder verändert.

LegacyLayout=true, ShowTitle=true und die bisherige logische 32er-Icongröße bleiben. Bekannte ungültige Spalten-/Höhenwerte verwenden die früheren Runtime-Grenzen 2–6 bzw. 300–1400; Reparaturen mit Originalwert werden protokolliert. Unbekannte Standort-Zusatzfelder bleiben erhalten. Die ursprüngliche Größe war ohne freie Size meist inhaltsabhängig: Breite = Spalten × (99 mit Namen, sonst 76) + 44; Höhe = min(MaximumHeight, max(120, 79 + Zeilen × (78 bzw. 50))). Explizite gültige Width/Height werden übernommen. Temporäre Arbeitsflächen-/DPI-Begrenzung ist ohne laufenden Bildschirm nicht rekonstruierbar und wird als Unsicherheit dokumentiert.

Dateisystemordner ohne expliziten Typ lassen sich aus einem fehlenden Ziel nicht zuverlässig von sonstigen Shell-Dateien unterscheiden. Ihr Pfad bleibt unverändert als Shell-Ziel (File) erhalten; die gemeinsame Windows-Shell-Öffnung bleibt möglich. Es wird keine Existenzabfrage zur scheinbaren Klassifikation durchgeführt. Unauflösbare relative Ziele oder unzulässige Schemas werden archiviert; bare EXE-Namen und umgebungsvariablenbasierte Pfade bleiben ohne Neuauflösung erhalten.

## Deterministische Identitätszuordnung

Der Quellhash stammt aus dem freigegebenen StoredValue-Vertrag: SHA-256 über die exakten UTF-16-Codeeinheiten aus NativeKind, IsJsonString und Raw einschließlich Whitespace. IDs verwenden SHA-256 mit festem Algorithmuspräfix `WallpaperControl.LegacyMigration.v1`, Quellhash, Rolle (`migration`, `widget`, `entry/<Index>` bzw. Archivrolle) und einem expliziten Kollisionszähler. Die ersten 16 Hashbytes werden als .NET-Guid interpretiert; leere/belegte Werte werden mit nächstem Zähler vermieden. Numerische Rollen und Pfade sind kulturinvariant.

Vor Generierung werden alle gültigen Quell-IDs reserviert, auch aus später archivierten Datensätzen. Originale doppelte IDs werden nicht dedupliziert: erste Verwendung behalten, weitere mit eigenem stabilen Ersatz. Geänderte Quelle erzeugt einen anderen Plan und andere reparierte IDs; unveränderte gültige Quell-IDs bleiben erhalten. Titel-/Kontextänderungen beeinflussen die fachlichen IDs nicht. Derselbe geschützte Sicherungspunkt darf jedoch nicht mit einem abweichenden Plan/Root-/Titelkontext still fortgesetzt werden.

## Vollständiges Planbeispiel und Planvertrag

Das vollständige, vom echten Leser erzeugte [Migrationsplan-Beispiel](QUICKLAUNCHER_20_MIGRATION_PLAN_EXAMPLE.json) enthält alle Einstellungen, den gesamten CandidateJson, jeden ursprünglichen Datensatz als UTF-16-Base64, ID-Zuordnungen, Reparaturen, Ressourcen/Unsicherheiten und Validierung. Ausschließlich feste synthetische Eingaben; kein realer Profilbestand oder Dateizugriff. Erzeugbar über den Regressionstest-Runner mit `--launcher-migration-plan-example`.

Exakte synthetische Quelle (der Rohhash wurde unabhängig gegengeprüft):

```json
{"Enabled":true,"Entries":[{"Id":"11111111-1111-1111-1111-111111111111","Name":"Programm","Target":"C:\\Example\\App.exe"},{"Name":"","Target":"https://example.invalid/"},{"Id":"33333333-3333-3333-3333-333333333333","Name":"Reparieren"}]}
```

Auszug des Plans:

```json
{
  "PlanVersion": 1,
  "MigrationId": "af6b5b7d-c73b-29bf-dd93-cc0fbb147c19",
  "SourceHash": "C37B8BCEDAD262111540530AC0709F54D69B79810DDBB6AC9C9E36D68C29DC61",
  "SourceStructure": "LegacyFlatOriginalOrDefaults",
  "SourceNativeKind": "String",
  "NativePayloadEncoding": "LogicalUtf16Text",
  "EntryCount": 3,
  "ImportedCount": 2,
  "RepairedCount": 1,
  "ArchivedCount": 1,
  "CanInitialize": true,
  "CandidateValidationStatus": "SerializedRoundtripValid"
}
```

ImportedCount zählt darstellbare Datensätze, RepairedCount die darunter mindestens einmal reparierten Datensätze, ArchivedCount nicht darstellbare Datensätze. Bei ausreichend interpretierbarer Entries-Liste gilt EntryCount = ImportedCount + ArchivedCount = Records.Count. Jede Records-Zeile enthält Index, OriginalId als ursprünglichen JSON-Text soweit interpretierbar, AssignedId, Disposition (Imported/Archive), Reasons und RawUtf16Base64. Ein Archiv-ID ist eine stabile Quarantäneidentität, kein erfundener Starter.

Repairs enthält Pfad, Code, OriginalUtf16Base64 und die konkrete Handlung. Resources bindet ursprünglichen Konfigurationspfad, Ressourcenart, OriginalPath und Eigentumseinschätzung. Presence/fehlende Dateien werden beim tatsächlichen Sichern als Owned/Missing/External im verifizierten Manifest festgehalten; der reine Leser fragt keine Dateiexistenz ab. Uncertainties und RequiredSafeguards benennen fehlende Interpretations-/Eigentumsnachweise sowie notwendige Sicherungen. Validation/CandidateValidationStatus unterscheiden nicht konstruiert, Modell gültig/ungültig und vollständigen serialisierten Roundtrip. CanInitialize ist nur bei vollständig geprüftem und fachlich ausreichend interpretierbarem Kandidaten wahr.

CandidateJson im Beispiel beschreibt den vorbereiteten Zielzustand (LegacyMigrationPrepared); erst der Koordinator setzt nach verifizierter Sicherung beim isolierten Commit den Provenienzstatus Completed. Ein Titel wird explizit übergeben: Phase 01C.2 muss die vorhandene lokalisierte Ressource LauncherTitle aus dem bereits initialisierten UI-Sprachkontext verwenden. Der Mechanismus liest selbst keine Sprache aus Benutzerpräferenzen.

## Beschädigte Daten, Quarantäne und unbekannte Eigenschaften

Fehlende, leere, ungültige und doppelte IDs werden stabil repariert; Inhalte bleiben in Reihenfolge erhalten. Leer benannte Einträge können den vorhandenen Zieltext als Namen erhalten. Nicht existente Dateien sind kein Löschgrund. Fehlende Ziele, nicht interpretierbare Werte/Typen, fremde Kind-Discriminatoren und mehrdeutige Eintragsobjekte gelangen vollständig ins Archiv. Es werden keine Ersatzstartziele oder beliebigen relativen Befehle erfunden.

Unbekannte Eigenschaften darstellbarer Einträge und Einstellungen werden zusätzlich als LegacyProperties im V2-Kandidaten erhalten. Das aktiviert unbekannte Transparenz-/Darstellungsoptionen nicht. Unbekannte Ressourcenbedeutungen sperren weiterhin eine sichere Löschfreigabe. Alte .lnk-Parameter und Arbeitsverzeichnisse in der Datei selbst bleiben bytegleich; unwirksame separate Nicht-EXE-Overrides werden mit Original und Reparatur dokumentiert.

Bei beschädigtem Gesamtdokument, uneindeutiger Root-Struktur, unbekannter Version oder nicht sicher dekodierbarem UTF-16 gibt es keinen leeren V2-Fallback. Der gesamte Rohbestand samt Plan wird geschützt archiviert und die Initialisierung blockiert. Wenn keine Eintragsgrenzen zuverlässig ermittelbar sind, ist EntryCount null und das vollständige Quellarchiv maßgeblich; es wird keine erfundene Vollständigkeit behauptet. Eindeutig begrenzte unbekannte Root-Arrays erhalten pro Datensatz ein Archiv, bleiben aber als Format gesperrt.

## Legacy-Ressourcenplan und Sicherheitsgrenzen

Der Scanner sammelt CustomIcon, Favicon und .lnk-/ManagedShortcut-Ziele auch in archivierten/unbekannten Objekten. Gemeinsame Verweise bleiben im Plan sichtbar; Sicherungen deduplizieren nur dieselbe Datei/Ressourcenart, niemals Starter. Externe Icons/Shortcuts werden nicht gelesen oder kopiert. Beliebige unbekannte Stringfelder werden nicht als Dateipfade erraten; ihr Inhalt bleibt im Roharchiv und führt zu konservativer Ressourcenhaltung.

CurrentManaged erfüllt die 01B-Regeln; HistoricalManaged liegt direkt in denselben explizit vertrauenswürdigen Wurzeln, hat aber ggf. einen anderen Namen oder eine ältere Bildendung. Nur der Format-2-Migrationspfad darf diese konkreten Referenzen lesen: .lnk im Shortcut-Root, .png/.ico/.jpg/.jpeg/.webp im Icon-Root. Keine rekursive Suche, kein allgemeiner Dateisystemimport, keine automatische Freigabe fremder alter Verzeichnisse. Eine solche Abweichung außerhalb der bekannten Roots bleibt ExternalOrUncertain.

Historische/nicht nachgewiesene ManagedShortcut-Flags werden im Kandidaten ausdrücklich auf reine Shell-Referenzen zurückgenommen, während Zielstring, Originalflag, Reparatur und verifizierte eigene Bytekopien erhalten bleiben. Das erhält die Verknüpfung ohne einen nicht belegten Löschanspruch. Nicht vorhandene eigene Dateien werden als Missing dokumentiert; fehlende Bytes können nicht erfunden werden. Originale bleiben unangetastet.

Die vorhandenen No-follow-/Junction-/Reparse-/Hardlink-/Dateinamen-/Hash-Prüfungen werden weiterverwendet, auch bei historischen Namen. Der neue Test weist ausdrücklich nach, dass die Namensausnahme den Hardlinkschutz nicht umgeht. Ressourcen in unbekannten Feldern können nicht vollständig bewiesen werden; ResourcesComplete bleibt deshalb für Legacy-Archive false. Eine spätere produktive Bereinigung bleibt gesperrt, bis deren vollständiger Vertrag gesondert nachgewiesen ist. Keine neue Löschroutine aktiviert.

## Geschützte Sicherung und exakte UTF-16-Archivierung

Erweiterung des **bestehenden** Backup-Systems, keine zweite Speicherarchitektur:

```text
<BackupRoot>/<MigrationId-N>/
  document.json          ursprüngliche UTF-16LE-Codeeinheiten, ohne BOM
  plan.json              vollständiger Plan als UTF-8-JSON
  manifest.json          FormatVersion=2, Protected=true, RawEncoding=utf16le
  manifest.sha256        Hash der Manifestbytes
  <GUID-N>.lnk/.png      unabhängige verwaltete Ressourcenbytes
```

Der Dateiname document.json bleibt für den gemeinsamen Paketvertrag erhalten; bei Format 2 darf er **nicht als UTF-8** dekodiert werden. LauncherMigrationEncoding.Encode/Decode kopiert jedes 16-Bit-Codeunit explizit, einschließlich einzelner Surrogate. Kein Encoding-Fallback und keine U+FFFD-Ersetzung. RawHash bindet die originalen UTF-16LE-Bytes, MigrationSourceHash den ursprünglichen StoredValue, MigrationPlanHash die exakten UTF-8-Planbytes. Manifestprüfung bindet SourceHash und MigrationId an Quelle/Paket. Sämtliche Asset-Hashes werden vor Veröffentlichung und Wiederverwendung geprüft.

NativeKind/IsJsonString bleiben erhalten. String und ExpandString werden als logischer UTF-16-Text gelesen (ExpandString ohne Expansion). MultiString wird als JSON-Array je String UTF-16LE-Base64 archiviert, damit beschädigte Surrogate nicht vom JSON-Encoder ersetzt werden. Binary/None sowie numerische native Werte erhalten ihre reversible JSON-Nativwertrepräsentation plus Registry-Typ. Nur reguläres REG_SZ wird als Legacy-Konfiguration interpretiert; andere Typen werden archiviert und blockiert.

Format-1-V2-Sicherungen aus 01B bleiben kompatibel; deren UTF-8-Vertrag wird nicht geändert. Format-2-Archive sind **keine V2-Restore-Punkte** und können nicht über Repository.Restore an Migrationsblockern vorbei aktiviert werden. Rückgabe/Prüfung des Originalrohwerts erfolgt über BackupStore.Read; tatsächliche Legacy-Restore-Schreiboperationen bleiben manuell und ausdrücklich freizugeben.

Die freigegebene Retention bleibt unverändert: 20 gültige Pakete, 256 MiB Gesamtbudget, 64 MiB je Datei, 4 MiB Manifest, ein Übergangsslot, kein automatisches Entfernen der ursprünglichen geschützten Sicherung. Zusätzliche explizite Schutzbudgets für diesen Archivweg: 16 MiB Quell-UTF-16-Bytes und 16 MiB plan.json; die Quellenobergrenze wird vor Allokation des Bytearrays geprüft. JSON-Knoten-/Tiefenbudgets aus 01A gelten weiter. Überschreitung führt zu Sperre/Fehler, nicht zu Kürzung. Ist die sichere Sicherung nicht herstellbar, wird V2 nicht initialisiert.

## Idempotenz, Wiederanlauf und Fehler-/Crashmatrix

| Ausgang / Unterbrechung | Ergebnis und Verhalten |
|---|---|
| Weder Legacy noch V2 | NoConfiguration; keine Schlüssel, Sicherungen oder erfundenen Widgets erzeugen |
| Gültiges Legacy, V2 fehlt | Geschützte Quelle/Plan/Assets prüfen, genau ein V2-Datenwidget mit stabilen IDs initialisieren |
| Beschädigte/unklare Legacy-Quelle | SourceArchivedAndBlocked; Roharchiv erhalten, kein V2-Default |
| Gültiges V2, auch Widgets=[] | ExistingV2; Legacy nicht einmal lesen, keine neue Sicherung und kein Reimport |
| Beschädigtes/nicht unterstütztes V2 | ExistingV2Blocked; nicht als fehlend behandeln |
| Passende geschützte Format-2-Sicherung | Identischen Plan/Original weiterverwenden; keine Duplikate oder neuen Assetkopien |
| Geschütztes älteres Archiv ohne Plan | ProtectedArchiveMissingMigrationPlan; Bestand erhalten, keine erfundene Plan-Nachrüstung |
| Unvollständige .pending-Sicherung | BackupFailed; bewusst sperren, keine Dateien/Manifeste verschiedener Versuche zusammenmischen |
| Vollständig verifizierte .pending-Sicherung | Nach vollständiger Katalog-/Identitätsprüfung veröffentlichen und denselben Plan weiterverwenden |
| Abbruch nach erfolgreicher Sicherung vor Initialisierung | Nächster Versuch benutzt dieselbe MigrationId/Sicherung und initialisiert einmal |
| Abbruch nach bestätigter Initialisierung | Nächster Versuch findet gültiges V2 und beendet ohne Reimport |
| Erwarteter Quellhash falsch / Quelle vor Initialisierung verändert | SourceConflict; kein V2-Write |
| Geschützte ursprüngliche Quelle passt nicht mehr | SourceConflict mit ProtectedSourceChanged; ursprüngliche Sicherung nicht ersetzen |
| Anderer Titel-/Root-/Plan-Kontext | ProtectedMigrationContextChanged; keine stille Interpretation eines alten Plans mit neuen Parametern |
| Manifest/Plan/Raw/Asset beschädigt, unsicherer Ressourcenpfad, Budget-/Speicherfehler | Kontrollierter Sicherungsfehler; keine V2-Initialisierung, Original unberührt |
| Zentraler Store-Write schlägt fehl | InitializationFailed bzw. Indeterminate nach 01B-Vertrag; Wiederanlauf keine doppelten Widgets |
| Fehler nach bestätigter Initialisierung | Kein Gegenschreiben; nächster Aufruf erkennt bestehendes V2. Zwischenzeitliche Quelle wird als Konflikt berichtet, bereits bestätigtes V2 nicht heimlich zurückgerollt |

Der Koordinator hält die prozessübergreifende Store-Sperre und eine kooperierende Quell-Sperre; das Repository verwendet denselben Commit-/Readback-Vertrag. Gegen nicht kooperierende direkte Legacy-Schreibzugriffe ist kein atomarer Zwei-Wert-CAS vorhanden: Quelle wird nach Sicherung, unmittelbar vor Initialisierung und nach bestätigter Initialisierung nochmals verglichen. Phase 01C.2/.3 muss die bestehende primäre App-/Einzelinstanz-Infrastruktur und das Ausschließen alter Writer sicherstellen. Keine unbelegte Stromausfallgarantie.

Die Migrationssuite beendet echte getrennte Testprozesse an **fünf Grenzen**: BackupFilesPrepared, BackupValidated, MigrationAfterBackup, MigrationBeforeInitialize und MigrationAfterInitialize. Nach Wiederanlauf: unvollständiges Paket blockiert ohne V2, vollständiges Pending/Paket wird ohne Duplikate wiederverwendet, bestätigtes V2 bleibt maßgeblich. Alle ursprünglichen Legacy-Werte blieben unverändert. Die geerbte 01B-Suite prüft zusätzlich sechs Commit-Grenzen, konkurrierende Prozesse und verwaiste Mutex-Sperren.

Das manuelle Blockieren einer unvollständigen Sicherung ist beabsichtigt: Ohne abgeschlossenes Manifest lässt sich die Zusammengehörigkeit von möglicherweise inzwischen geänderten Ressourcen nicht belegen. Originale bleiben unberührt; kein automatisches Löschen oder Ersetzen des unklaren Pakets. Der freigegebene zusätzliche Phase-07-Planungspunkt sieht verständliche Backup-Diagnose einschließlich solcher Blocker vor, nicht bereits eine neue Oberfläche in dieser Phase.

## Downgrade-Vertrag und manuelle technische Anwendung

Der Legacy-Wert wird vom neuen Adapter ausschließlich gelesen; es gibt keine Legacy-Write-Methode. Keine parallele Speicherung und keine Rückprojektion neuer V2-Daten in das Altformat. Ursprüngliches Registry-Format und benötigte bekannte eigene Ressourcen sind im geschützten ersten Format-2-Paket erhalten. Normale Retention darf es nicht entfernen.

Manueller Wiederherstellungsweg für einen ausdrücklich freigegebenen späteren Downgrade:

1. WallpaperControl beenden; den aktuellen V2-Stand separat sichern und den ursprünglichen geschützten Sicherungspunkt eindeutig auswählen.
2. Mit derselben Backup-Prüfung Manifest-, Plan-, Quell- und Asset-Hashes vollständig verifizieren. Nicht aus einem ungeprüften .pending-Verzeichnis wiederherstellen.
3. Originalraw über BackupStore.Read und die manifeste RawEncoding dekodieren. Für Format 2 explizite UTF-16-Codeeinheiten verwenden, keinen UTF-8-Decoder und keinen Decoder mit Ersatzzeichen-Fallback.
4. Nach gesonderter Freigabe den logischen Originalwert mit exakt NativeKind wieder in den Legacy-Wert schreiben. Bei ExpandString nichts expandieren; bei MultiString die je String gespeicherten Base64-Codeeinheiten dekodieren; bei Binary/Numerik den dokumentierten nativen Payload rekonstruieren. Keine solchen Schreiboperationen wurden hier implementiert oder ausgeführt.
5. Fehlende eigene Originaldateien nach expliziter Prüfung der erlaubten Zielpfade aus den Bytekopien wiederherstellen; OriginalPath ist eine Zuordnung, keine pauschale Schreibberechtigung. Externe Programme/Dokumente wurden nie gesichert und können aus diesem Paket nicht rekonstruiert werden.
6. Erst danach die freigegebene ältere Anwendung starten und deren unveränderte Legacy-Ansicht prüfen. V2 und geschützte Sicherung nicht automatisch löschen.

Ein älterer Stand sieht ausschließlich den ursprünglichen Legacy-Bestand, **nicht** spätere V2-Ergänzungen, Umbenennungen, Sortierungen, Reparaturen, Geometrieänderungen oder künftig Ordner/Multistarter/weitere Widgets. Ältere Parser-/100er-Grenzen und fehlende Icon-Unterstützung alter Versionen gelten weiterhin. Aus vormals bereits vom alten Programm verworfenen und überschriebenen Daten können keine nicht mehr vorhandenen Einträge rekonstruiert werden. Beim erneuten Upgrade bleibt vorhandenes gültiges V2 maßgeblich; ein geändertes Legacy-Profil wird nicht automatisch darübergeschrieben.

## Prüfung: neue Migrationssuite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-migration-checks
```

**Exitcode 0, 90 Prüfungen bestanden.** Bekannte Modelle/defaults, sämtliche Einstellungsgruppen, 150 Einträge, alle ID-Fehler, kulturinvariante Deterministik, Quarantäne/Zuordnung, unbekannte Felder/Typen, beschädigtes UTF-16, Ressourcen und historische Namensabweichungen, geschützte Sicherung, Speicher-/Sicherungsfehler, unterschiedliche V2-Zustände, Quelle unverändert und fünf Prozessabbrüche/Wiederanläufe. Ausschließlich synthetische Quellen, temporäre Verzeichnisse und isolierte Registry-Schlüssel unter `Software\WallpaperControl.LauncherMigration-<GUID>`. Kindprozesse lehnen fremde Fixture-Präfixe ab.

## Prüfung: bestehende V2-Datenmodellsuite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-document-checks
```

**Exitcode 0, 100 Prüfungen bestanden.** Bestehende Tests/Modellregeln nicht abgeschwächt oder entfernt.

## Prüfung: bestehende Persistenz-/Transaktionssuite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-persistence-checks
```

**Exitcode 0, 92 Prüfungen bestanden.** Format-1-Vertrag, Writer/Readback, Ressourcenhaltung, Restore, Retention und frühere Crash-/Concurrency-Fälle bleiben gültig.

## Prüfung: bestehender Launcher

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-widget-checks
```

**Exitcode 0, 135 Prüfungen bestanden.** Vorhandene Oberfläche/Starts/Legacy-Speicherung und native kontrollierte Shortcut-/Icon-Checks erfolgreich.

## Prüfung: Website-Icons

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-website-icon-checks
```

**Exitcode 0, 114 Prüfungen bestanden.** Bestehende Download-/Preview-/Cancel-/Namens-/Persistenzprüfungen unverändert erfolgreich.

## Prüfung: Release-Build

```powershell
dotnet build WallpaperControl.sln -c Release --no-restore
```

**Erfolgreich, 0 Warnungen, 0 Fehler.** Fünf Solution-Projekte gebaut; RegressionTests zusätzlich über seinen Release-Lauf kompiliert. Kein vollständiger Gesamttestlauf, kein echter Desktop-/Benutzerprofil-/Stromausfalltest behauptet. Keine produktive Installation oder Versionsänderung.

## Abweichungen, technische Grenzen und Voraussetzungen für 01C.2

Keine funktionale Abweichung vom isolierten Auftrag. Der bestehende Backup-Dienst wurde um ein explizit unterscheidbares Roharchivformat erweitert, um die in 01B dokumentierte UTF-8-Lücke verlustfrei zu schließen. Reguläre V2-Backups/Restores behalten Format 1; Format 2 benötigt einen ausdrücklich freigegebenen Legacy-Wiederherstellungsweg. Zusätzliche historische Dateinamenregeln gelten ausschließlich für die migrationsinterne Aufnahme in geschützte Sicherungen, nicht für reguläres Eigentum oder Cleanup.

Bewusste Einschränkungen:

- Keine Format-/Datei-/Versionsheuristik außerhalb der nachgewiesenen flachen Strukturen; unbekannte Gesamtbestände werden sicher archiviert und blockiert.
- Unvollständige Pakete und vorhandene geschützte Altarchive ohne verifizierten Plan werden nicht automatisch repariert/ersetzt. Vollständig geprüfte Pending-Pakete können fortgesetzt werden. Abweichender Kontext benötigt eine manuelle Entscheidung.
- Reine Analyse prüft keine Existenz und keine Betriebsbereitschaft von Startzielen. Datei-/Ordner-Unterscheidung und temporäre Bildschirmgröße können ohne Runtime nicht vollständig bestimmt werden; Shell-Ziel und LegacyLayout bleiben erhalten.
- Ressourcen außerhalb vertrauenswürdiger Roots werden nicht gelesen/kopiert. Bereits fehlende Bytes oder unbekannte Feldsemantik sind nicht rekonstruierbar; keine Löschfreigabe im Zweifel.
- Registry-Adapter archivieren die logischen, vom Registry-API gelieferten Werte und deren Datentyp, keine vollständigen Hive-Dateien oder physischen internen Registry-Padding-/Terminierungsbytes.
- Technische Quellen-/Planbudgets können sichere Initialisierung verhindern; niemals still kürzen. Große Bestände benötigen später gemessene Kapazitäts-/Performanceabnahme.
- Kooperierende Sperren und Quellhash-Rechecks sind kein Stromausfallnachweis oder universeller Schutz gegen fremde direkte Registry-Schreiber.

Voraussetzungen für eine **separat freizugebende** Phase 01C.2:

1. Bericht, Beispielplan, Quarantäne-/UTF-16-Format, Zusatzbudgets und historische Ressourcenregeln manuell abnehmen.
2. Bestehende UI-/Writer-Integration anhand der 01B-Übersicht umsetzen, weiterhin ausschließlich mit isolierten Daten prüfen; realen Migrator-Aufruf bis 01C.3 deaktiviert lassen.
3. Originale Sprach-/DPI-/Layout-/Shell-Verhaltensweisen im Adapter erhalten; Sonderfälle und archivierte Daten sichtbar rückmelden, ohne neue Fenster/Funktionen vorwegzunehmen.
4. Alte Launcher-Writer ausschließen, Revisions-/Hash-Vertrag und globale Entwurfs-/Backup-Ressourcenhaltung einschließlich konservativer Sperren verwenden; keine anderen Widgets in V2-Transaktionen aufnehmen.
5. Erst nach weiterer eigenständiger Freigabe in 01C.3 ein konkretes reales Zielprofil samt Sicherung/Blockern kontrolliert übernehmen. Kein automatischer Start durch Laden oder Migration.

Der Implementierungsplan enthält nun 01C.1, 01C.2 und 01C.3 jeweils mit Zielen, Komponenten, Arbeitspaketen, Abhängigkeiten, Risiken, Tests, Abnahme und Abschlussbedingungen. Phase 07 enthält zusätzlich die angeforderte benutzerfreundliche Backup-Verwaltung/Diagnose für Speicherverbrauch, Sicherungsstatus und blockierende Pakete. Keine solche Oberfläche wurde implementiert.

## Geänderte Dateien und aktueller Git-Status

Aktiv: `feature/quicklauncher-20-phase-01`; HEAD `59d05116cc1072a13d14ead4c95452c9ebb2559d` (freigegebene 01B). **7 geänderte und 7 neue Dateien, vollständig uncommittet/unstaged:**

```text
 M AGENTS.md
 M WallpaperControl.RegressionTests/Program.cs
 M WallpaperControl.RegressionTests/README.md
 M WallpaperControl/Widgets/LauncherBackupStore.cs
 M WallpaperControl/Widgets/LauncherRepository.cs
 M WallpaperControl/Widgets/LauncherSafeFiles.cs
 M docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md
?? WallpaperControl.RegressionTests/LauncherMigrationTests.cs
?? WallpaperControl/Widgets/LauncherLegacyMigrationReader.cs
?? WallpaperControl/Widgets/LauncherMigrationArchive.cs
?? WallpaperControl/Widgets/LauncherMigrationCoordinator.cs
?? WallpaperControl/Widgets/LauncherMigrationPlan.cs
?? docs/QUICKLAUNCHER_20_MIGRATION_PLAN_EXAMPLE.json
?? docs/QUICKLAUNCHER_20_PHASE_01C1_REPORT.md
```

AGENTS/Plan dokumentieren Freigabe und neue getrennte Grenzen. Test-README beschreibt neue Suite/Beispielausgabe. Historische Berichte bleiben unverändert. Quellcodegrenze, Branch/HEAD, ungestagte Änderungsmenge, Beispielhash/Datensatzzuordnung, Dokumentlinks und Whitespace-/Konfliktmarker geprüft. Bestehende produktive Launcher-UI, WidgetSettings/-Manager/-Schreibwege und Versionsdateien unverändert. Keine fremden Änderungen überschrieben; Testartefakte nur isoliert/temporär, Buildausgaben ignoriert.

## Freigabehalt

**Hier wird ausdrücklich zur manuellen Freigabe angehalten. Phase 01C.2 und Phase 01C.3 wurden nicht begonnen und werden nicht eigenständig begonnen.** Keine produktive Migration/Initialisierung, keine Installation, Versionsanhebung, kein Merge/Rebase/Push.
