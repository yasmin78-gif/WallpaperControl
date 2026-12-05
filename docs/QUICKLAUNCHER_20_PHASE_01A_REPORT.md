# Schnellstarter 2.0 – Abschlussbericht Phase 01A

Stand: 05.12.2026. **Phase 01A implementiert, manuelle Abnahme ausstehend. Phase 01B nicht begonnen.**

## Freigabe und Git-Abstammung

Die acht Phase-00-Dokumente enthalten die vollständige Freigabe einschließlich D01–D12. Ausschließlich diese acht Dateien wurden zuerst als Commit `5b0ab652ab7f6cf6d36a777b4e5618acc27244d0` (`docs: approve quicklauncher 2.0 phase 00 and decisions D01-D12`) auf `codex/quicklauncher-20-phase-00` committet. Anschließend wurde `codex/quicklauncher-20-phase-01` direkt daraus erstellt. Vor Beginn lagen nur die acht zuvor erstellten unversionierten Dokumente vor; keine fremden Arbeitsänderungen wurden verworfen.

Abstammung, lokal verifiziert mit `git log master..HEAD`, `git merge-base HEAD master` und `git merge-base --is-ancestor 5b0ab65 HEAD`:

```text
master: 5ffe6177773841f5123cdd6328069bb329f6c660
  -> a68f7ac72ab006b095b6d84aaaf4c82e092b519a  Marketing-Export
  -> 5b0ab652ab7f6cf6d36a777b4e5618acc27244d0  Phase-00-Freigabe
  -> codex/quicklauncher-20-phase-01 (HEAD; Implementierung uncommittet)
```

**Der Branch ist kein reiner Feature-Abzweig von `master`.** Der geerbte Marketing-Commit verändert 14 Dateien, unter anderem Projekt/AssemblyInfo, Widget-Rendering und `tools/MarketingWidgetExport`. Er wurde untersucht, damit aber nicht für einen späteren Merge freigegeben. Bei Integration müssen diese Änderungen getrennt geprüft bzw. nur die gewünschten Dokumentations-/Feature-Commits auf einen sauberen Basisbranch übernommen werden. Kein ungeprüfter Gesamtmerge von `codex/marketing-widget-export`. Keine Historie umgeschrieben, kein Merge/Push.

## Implementierte Komponenten und Abgrenzung

| Datei unter `WallpaperControl/Widgets/` | Inhalt |
|---|---|
| `LauncherDocument.cs` | V2-DTOs, gemeinsamer Container, drei Elementtypen, Ziele/Jobs, Instanzen, Geometrie, Darstellung und optionale Migrationsmetadaten |
| `LauncherDocumentValidation.cs` | Iterativer zentraler Validator, Fehlercodes/Pfade, Identitäts-/Struktur-/Werteprüfung und Schutzbudgets |
| `LauncherDocumentJson.cs` | Discriminator-Converter, versioniertes Read/Write, Original im ReadResult, tiefe Kopie und Widget-Duplikat |
| `LauncherDocumentResources.cs` | Beschreibende Ressourcenreferenzen aller bekannten Knoten/Aufträge; keinerlei Dateizugriff |

`LauncherDocument` besitzt SchemaVersion 2 und Int64-Revision. Jede `LauncherWidgetSettings` besitzt ID, Namen, Enabled/Locked, Presentation, Geometry und Root. Derselbe `LauncherContainer.Items` bildet Widget-Wurzel und Folder.Content. Singles und unabhängige Multistart-Jobs verwenden gemeinsame Zielwerte. Jobs haben eigene ID, Name, Delay und SkipIfRunning; Multistarter eine ErrorPolicy. Ordner halten optional OriginPresentation/OriginGeometry für spätere Konvertierungen.

`DeepCopy(document)` erhält Identitäten und Werte und trennt sämtliche DTOs/Listen/Ziele/Extension-Dictionaries. `Duplicate(widget)` erneuert Widget-, Element- und Job-IDs, reserviert alle alten IDs und erhält Werte/Reihenfolge/Assetpfade. Der spätere Writer muss neue IDs zusätzlich gegen den aktuellen Gesamtdatenbestand validieren.

Der vorhandene produktive Launcher, Registry-Werte und Schreibwege sind unverändert. Kein neuer Repository/Writer, keine Backup-/Restore-Integration, Migration, UI, Ordnernavigation oder Multistart-Ausführung. Die alte 100er-Grenze bleibt bis zur späteren produktiven Umstellung bestehen; V2 besitzt sie nicht. Neue DTOs lösen keine Dateien/Programme/URLs auf, lesen keine Benutzerkonfiguration und starten nichts.

## Konkretes JSON-Schema

Property-Namen sind case-sensitive, Discriminatoren exakt `single`, `folder`, `multi`. Enums werden als Namen geschrieben; numerische Enumwerte werden abgelehnt. Keine CLR-Typnamen oder `$type`-Aktivierung. Das tabellarische Schema beschreibt den implementierten Vertrag. Zusätzliche Eigenschaften bleiben auf allen bekannten DTOs als JsonElement erhalten.

| Objekt | Pflichtfelder beim Lesen | Weitere Eigenschaften / Defaults |
|---|---|---|
| Dokument | SchemaVersion=2, Revision:Int64, Widgets:Widget[] | Migration=null |
| Widget | Id:GUID, Name:string, Root:Container | Enabled=false, Locked=false, Presentation/Geometry mit Defaults |
| Container | Items:Item[] | Leere Liste zulässig, Listenposition ist die Reihenfolge |
| Item | Kind, Id:GUID, Name:string | CustomIcon=null; typspezifische Pflichtfelder unten |
| Single | LaunchTarget:Target | Kind=single |
| Folder | Content:Container | Kind=folder, OriginPresentation/OriginGeometry=null |
| Multi | Jobs:Job[] | Kind=multi, ErrorPolicy=Continue (oder Abort); leer zulässig |
| Job | Id:GUID, LaunchTarget:Target | Name=null, DelayAfterMs=0, SkipIfRunning=false |
| Target | Kind, Target:string | Kind=Program/Folder/File/Website/ShellShortcut; Arguments="", WorkingDirectory=null, ManagedShortcut=false, CustomIcon/Favicon/FaviconFor=null |
| Presentation | keine weiteren | Style=Glow (Minimal/Clean/Glow), ShowNames=true, ShowTitle=true, IconSize=32, LegacyLayout=true, Columns=4, MaximumHeight=500 |
| Geometry | keine weiteren | X=700, Y=500, Width=440, Height=500; logische Pixel, X/Y dürfen negativ sein |
| MigrationMetadata | MigrationId, SourceHash, PlanReference, Status | Reine vorgehaltene Daten, keine Migration/Statusauswertung aktiviert |

Nicht-nullbare Struktur-/Wertfelder dürfen nicht durch null ersetzt werden. Pflichtstrings sind nicht nur Whitespace. Fehlende optionale Werte benutzen definierte Defaults; beschädigte oder unbekannte Dokumente werden niemals durch ein leeres Defaultdokument ersetzt. LegacyLayout und Columns/MaximumHeight bewahren die alten Darstellungsinformationen; deren neue UI-Interpretation ist noch nicht implementiert.

### Beispiel: leeres gültiges Dokument

```json
{"SchemaVersion":2,"Revision":0,"Widgets":[]}
```

### Beispiel: alle drei Elementtypen

```json
{
  "SchemaVersion": 2,
  "Revision": 0,
  "Widgets": [
    {
      "Id": "11111111-1111-1111-1111-111111111111",
      "Name": "Arbeit",
      "Enabled": true,
      "Presentation": {
        "LegacyLayout": true,
        "ShowTitle": false,
        "IconSize": 32
      },
      "Geometry": {
        "X": -800,
        "Y": 100,
        "Width": 440,
        "Height": 500
      },
      "Root": {
        "Items": [
          {
            "Kind": "single",
            "Id": "22222222-2222-2222-2222-222222222222",
            "Name": "Programm",
            "CustomIcon": "program.png",
            "LaunchTarget": {
              "Kind": "Program",
              "Target": "C:\\Example\\app.exe",
              "Arguments": "--profile work",
              "WorkingDirectory": "C:\\Example"
            }
          },
          {
            "Kind": "folder",
            "Id": "33333333-3333-3333-3333-333333333333",
            "Name": "Projekte",
            "CustomIcon": "folder.png",
            "Content": {
              "Items": []
            }
          },
          {
            "Kind": "multi",
            "Id": "44444444-4444-4444-4444-444444444444",
            "Name": "Arbeitsbeginn",
            "CustomIcon": "multi.png",
            "ErrorPolicy": "Continue",
            "Jobs": [
              {
                "Id": "55555555-5555-5555-5555-555555555555",
                "Name": "Webseite",
                "DelayAfterMs": 250,
                "SkipIfRunning": false,
                "LaunchTarget": {
                  "Kind": "Website",
                  "Target": "https://example.invalid/",
                  "Favicon": "cached.png",
                  "FaviconFor": "https://example.invalid/"
                }
              }
            ]
          }
        ]
      }
    }
  ]
}
```

### Beispiel: unbekannte Version

```json
{"SchemaVersion":99,"Future":{"preserve":[1,2,3]}}
```

Liefert UnsupportedSchemaVersion, Document=null, CanEdit=false und den vollständigen Originalstring. Ein unbekanntes Item innerhalb von V2 wird zusätzlich als UnknownLauncherItem.Raw im typisierten Baum erhalten, erzeugt UnknownElementType und sperrt normales Schreiben. Sicherung/Export kann OriginalJson unverändert verwenden. Unbekannte Ziel-/Enumtypen bleiben ebenfalls im vollständigen Original erhalten; typisierte Deserialisierung meldet InvalidJson mit JSON-Pfad statt einen Default zu erraten.

## Validierungsregeln und Fehlerbehandlung

- Schema exakt 2; Revision 0 bis Int64.MaxValue−1, damit späteres Inkrement nicht überläuft.
- Widget-, Element-, Job- und vorhandene Migration-IDs nichtleer und global eindeutig. Gleiche Zielpfade erlaubt, keine Deduplizierung.
- Erforderliche Knoten, Container und Listen ohne null-Kinder; jedes Objekt genau einmal im Baum. Auch Ziel-/Darstellungsobjekte müssen unabhängige Werte sein.
- Iterative DFS mit Referenzidentität und aktivem Pfad unterscheidet Cycle und SharedObject. Ein-Eltern-Invariante und Zyklenschutz greifen vor JSON-Serialisierung; keine rekursive Modellvalidierung.
- Gültige Element-/Ziel-/Stil-/Fehlerpolicy-Typen. Fehlender Discriminator wird als nicht unterstütztes Element erhalten und blockiert Änderungen.
- Name/Ziel nicht leer. HTTP/HTTPS-Ziele benötigen Host. Keine Existenzprüfung: fehlende Dateien bleiben erhalten. Keine Umgebungsvariablen-/PATH-Neuauflösung.
- Separate Arguments/WorkingDirectory nur für Program. ShellShortcut behält eingebettete Optionen; andere Ziele dürfen keine wirkungslosen Overrides enthalten. ManagedShortcut nur bei ShellShortcut. Optionales WorkingDirectory darf bei Vorhandensein nicht Whitespace/leer sein; Pfad-/Existenzprüfung folgt später.
- Geometrie/Icon-Größe/MaximumHeight endlich und positiv, Koordinaten endlich, Columns positiv; großzügige technische Obergrenzen unten. Keine Clamp-/Take-Normalisierung.
- Negative Delay-Werte (einschließlich Infinite-Sentinel −1) unzulässig; Int32-Überläufe beim Lesen abgefangen. Keine künstliche Ein-Tages-Grenze.
- Doppelte JSON-Property-Namen auf jeder Ebene abgewiesen. Unbekannte Felder bekannter Typen strukturell erhalten; Whitespace/Schreibweise bei normalem Schreiben nicht byteidentisch garantiert. ReadResult behält stets zusätzlich den exakten gesamten Eingabestring.
- Read liefert OriginalJson, optionalen Baum, Fehlercodes/Pfade und CanEdit. Write/DeepCopy/Duplicate/Referenzsammlung verlangen ein gültiges unterstütztes Modell. Write prüft das erzeugte JSON gegen dieselben Lesebudgets. Fehler werfen LauncherDocumentException mit Issues; keine Logs mit Argumenten/Rohdaten.

## Technische Schutzbudgets

| Budget | Konkreter Wert | Begründung |
|---|---|---|
| JSON-UTF8-Bytes | 16 MiB einschließlich Whitespace | Begrenzt Parser-/Kopierlast; Bytezählung statt Zeichen, Reader/Writer identisch. Exakte Grenze/Multibyte getestet |
| JSON-Werte/Knoten | 100.000 insgesamt, einschließlich Scalars und unbekannter Felder | Schutz gegen große flache Eingaben; kein Item-/Widget-Produktlimit, keine Kürzung |
| Modellobjekte | 100.000 einschließlich Listen/Geometrie/Zielen | Begrenzt Traversierung und problematische In-Memory-Listen; Fehler statt teilweiser Annahme |
| Container-Tiefe | 64, Root zählt als 1 | Kontrollierbare rekursive Converterarbeit; Modell-DFS selbst iterativ. Grenztiefe roundtrip-getestet |
| JSON-Tiefe | Token-CurrentDepth kleiner als 512 | Reserve für 64 Folder-Ebenen, Arrays und Erweiterungen; Preflight meldet JsonDepthBudget |
| Delay | 0…Int32.MaxValue ms | Sichere endliche Int32-Millisekunden; Summe später Int64, kein negativer Infinite-Sentinel |
| Dimensionen | >0 und ≤1.000.000 logische Pixel | Verhindert unendliche/extreme Geometrie; kein Renderbudget/finaler UI-Wertebereich |
| X/Y | absolut ≤10.000.000 logische Pixel | Negative Multi-Monitor-Koordinaten erlaubt, offensichtliche Extremwerte abgewehrt |

Technische Schutzwerte dieser Modellphase sind keine gemessenen Performancezusagen oder finalen visuellen Parameter. Auch ein numerisch akzeptiertes Rechteck darf später nicht ungeprüft als Bitmap alloziert werden. Render-/Arbeitsflächenbegrenzung und Performanceabnahme folgen später. Der Writer serialisiert zunächst im Speicher und lehnt danach übergroße Ergebnisse ab; er ist kein Streaming-Writer mit harter Allokationsobergrenze. Budgetänderungen benötigen dokumentierte Tests; niemals still kürzen.

## Ressourcenreferenzen

LauncherDocumentResources.Collect liefert (OwnerId, Kind, Path) für CustomIcon aller Items, CustomIcon/Favicon jedes Einzelstarter-Ziels und jedes unabhängigen Multistart-Auftrags sowie Target jedes ManagedShortcut-ShellShortcut. Doppelte Pfade bleiben mit ihren jeweiligen Besitzern erhalten. Auch ein nicht mehr aktuelles Favicon bleibt referenziert, solange das Modell es enthält.

Die Sammlung ist kein Eigentumsbeweis und keine Dateisystemprüfung. Sie liest/löscht keine Dateien und wird nirgendwo produktiv zur Bereinigung verwendet. Nicht unterstützte Modelle werden abgewiesen; zukünftige unbekannte Felder dürfen nicht als Beleg dienen, dass keine weiteren Ressourcen existieren. Entwürfe-/Backup-Referenzen folgen mit den entsprechenden Integrationen.

## Prüfung: neue Phase-01A-Suite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-document-checks
```

**Exitcode 0, 100 Prüfungen bestanden.** Roundtrip sämtlicher Typen/Optionen, mehrere/leere Widgets/Container, verschachtelte Ordner, unabhängige Jobs, 150 Elemente und 150 Instanzen, IDs, Kopien/Duplikate, Zyklen/Sharing, unbekannte/kaputte Daten, Extension-Felder, Ressourcen, numerische Fehler und Budgetgrenzen. Synthetische In-Memory-Daten, keine Registry-/Netzwerk-/Datei-Zielzugriffe. Die Gruppe ist zusätzlich in den vollständigen Runner eingebunden.

## Prüfung: bestehende Launcher-Widget-Suite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-widget-checks
```

**Exitcode 0, 135 Prüfungen bestanden.** Bestehende Suite unverändert, inklusive kontrollierter nativer Kindprozesse, .lnk, GDI, JSON/Registry in isolierten Testschlüsseln, Drops und Layout. Keine bestehenden Prüfungen entfernt oder abgeschwächt.

## Prüfung: bestehende Website-Icon-Suite

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release --no-build -- --launcher-website-icon-checks
```

**Exitcode 0, 114 Prüfungen bestanden.** Bestehende Suite unverändert, einschließlich Decode, Download-Fakes, Preview/Cancellation, Namen und Referenzerhalt. Kein Live-Favicon-Probe, keine Migration echter Launcher-Daten.

## Prüfung: Release-Build

```powershell
dotnet build WallpaperControl.sln -c Release
dotnet build WallpaperControl.sln -c Release --no-restore
```

**Erfolgreich, 0 Warnungen, 0 Fehler.** Solution umfasst Anwendung, Remote.Contracts, Remote.Server, Remote.Client und Remote.Tests. RegressionTests wird über seinen separaten dotnet run -c Release gebaut. Keine Installation oder Versionsänderung. Vollständiger Regressionstestlauf und manuelle UI-/DPI-Abnahme waren nicht beauftragt und wurden nicht behauptet.

## Geänderte Dateien und finaler Git-Status

Phase-00-Freigabe ausschließlich im oben genannten Dokumentationscommit. Änderungen für Phase 01A bleiben zur manuellen Abnahme uncommittet:

```text
 M WallpaperControl.RegressionTests/Program.cs
 M WallpaperControl.RegressionTests/README.md
?? WallpaperControl.RegressionTests/LauncherDocumentTests.cs
?? WallpaperControl/Widgets/LauncherDocument.cs
?? WallpaperControl/Widgets/LauncherDocumentJson.cs
?? WallpaperControl/Widgets/LauncherDocumentResources.cs
?? WallpaperControl/Widgets/LauncherDocumentValidation.cs
?? docs/QUICKLAUNCHER_20_PHASE_01A_REPORT.md
```

Runner: zusätzlicher gezielter Einstiegspunkt und Aufruf im Gesamtlauf. README: isolierte Suite dokumentiert. git diff --check und Prüfung neuer Dateien auf Whitespace-/Konfliktmarker ohne Befund. Bestehende produktive Launcher-/Persistenz-/UI-Dateien unverändert. Buildartefakte in ignorierten Verzeichnissen. Keine fremden Änderungen überschrieben.

## Abweichungen und offene technische Fragen

Keine funktionale Abweichung vom beauftragten 01A-Umfang. Typname LauncherLaunchTarget vermeidet Verwechslung mit bestehendem LauncherTargets. LauncherPresentation bündelt Darstellung und LegacyLayout. Migrationsmetadaten sind nur DTOs; der Persistenzvertrag wird noch nicht aktiviert.

Unbekannte Elemente sind bewusst nicht normal editierbar/serialisierbar; unveränderte Sicherung über OriginalJson bzw. Raw. Unbekannte Ziel-/Enumtypen bleiben nur im kompletten Rohdokument erhalten, nicht als typisierter Target-Baum. Eine spätere Quarantäne-/Reparaturansicht muss diese Resultate ausdrücklich verwenden.

Vor produktivem Einsatz: Writer-Concurrency-Vertrag, Ressourcenhaltung von Entwürfen/Backups und unbekannten Daten, detaillierte Pfad-/Eigentumsregeln sowie reale Last-/Renderbudgets nachweisen. Optionssemantik, Prozessidentifikation und Startausführung folgen in 04. Modellgültigkeit garantiert keine Startfähigkeit. Mutable DTOs sind nicht threadsicher; ein späterer Writer muss Snapshots exklusiv behandeln und erneut validieren.

## Voraussetzungen für Phase 01B und Abnahmehalt

1. Manuelle Abnahme dieses Berichts, der Codeänderungen und technischen Schutzbudgets.
2. Branch-Abstammung bei späterer Integration beachten; Marketing-Änderungen separat behandeln.
3. Repository/Writer erst nach Freigabe einführen, Launcher-Schreibwege und Vorschau-Revisionen koordinieren.
4. Commit-/Readback-/Backup-/Restore-Fehlermatrix mit isolierten Stores nachweisen; bei nicht unterstütztem ReadResult niemals Defaults speichern.
5. Rohdatenmigration und stabile ID-Reparatur bleiben nachfolgende Arbeitspakete; keine echten Benutzerdaten für Entwicklungstests verwenden.

**Hier wird ausdrücklich zur manuellen Abnahme angehalten. Phase 01B wurde nicht begonnen und wird nicht eigenständig begonnen.**
