# Schnellstarter 2.0 – Bestandsaufnahme

> Verbindlicher Stand 06.12.2026 – Phase 07C: Phasen 01–06 und 07A/B persönlich abgenommen (A 4/4, B 11/11). R20/R21 mit technischen und persönlichen Nachweisen geschlossen; Abschlusscommit `b2d8343`. Die technische Gesamtabnahme bewertet den Gesamtstand als **NO-GO für 07D**: ungeklärter produktiver Statistikbefund und langfristig überlinearer Archiv-/Validierungsaufwand. Begrenzte Launcher-Korrekturen und Testharness-Absicherung sind uncommittet/unstaged. Keine produktive Instanz durch den Agenten starten/beenden, keine produktive Recovery oder Bereinigung. [07C-Bericht](QUICKLAUNCHER_20_PHASE_07C_REPORT.md), [Nachweismatrix](QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [Release-Entscheidung](QUICKLAUNCHER_20_RELEASE_READINESS.md), [verpflichtender späterer Git-Abschluss](QUICKLAUNCHER_20_GIT_INTEGRATION_PLAN.md). Frühere zeitbezogene Statusangaben unten sind historische Phasenstände; aktuelle Freigaben werden ausschließlich hier und in den verlinkten Berichten geführt.


## Historische Planungs-/Bestandsbasis aus Phase 00

Die folgenden Ausgangsbefunde beschreiben den damaligen Stand, keine heute offene Phase-02-Abnahme. Maßgeblich für den produktiven Wechsel ist der unmittelbar davor bestätigte Benutzerbestand; ein Widget oder elf Einträge sind kein aktueller Sollbestand.


## Direkte Komponenten

| Datei | Klassen/Symbole und Befund |
|---|---|
| `WallpaperControl/Widgets/LauncherSettings.cs` | `LauncherEntry`, `LauncherSettings`, `LauncherTargets`, `LauncherTargetKind`: flaches Modell, JSON-Parser, Zielauflösung und Shell-Start |
| `WallpaperControl/Widgets/WidgetManager.Launcher.cs` | Partial `WidgetManager`: einzelnes `launcherWidget`, Speichern, `.lnk`-Übernahme, Verwaltung, Favicon-Retry und Lebenszyklus |
| `WallpaperControl/Widgets/LauncherWidgetForm.cs` | Layered WinForms-Oberfläche, Raster, Tooltip, Kontextmenü, Add/Edit, Scrollen, externe Drops, asynchroner Icon-Cache |
| `WallpaperControl/Widgets/LauncherIcons.cs` | Shell-Icon über `SHGetFileInfoW`, COM-Initialisierung, `DestroyIcon` und Bitmap-Kopie |
| `WallpaperControl/Widgets/LauncherShortcutStore.cs` | Eigentumsprüfung, GUID-benannte `.lnk`-Kopien, Commit-Callback, Rollback und anschließende Bereinigung |
| `WallpaperControl/Widgets/LauncherWebsiteIcons.cs` | Download/Import/Decode, Cache und eigentumsbeschränkte Bereinigung von Website-Icons |
| `WallpaperControl/Widgets/LauncherWebsiteNames.cs` | HTML-Metadaten und Host-Fallback für Website-Namen |
| `WallpaperControl/Widgets/LauncherCurlIcons.cs` | Begrenzter curl-Fallback für bestimmte HTTP-403-Antworten |
| `WallpaperControl/Widgets/LauncherShellDrop.cs` | Shell-IDList-Auswertung; materialisiert virtuelle AppsFolder-Ziele als `.lnk` |
| `WallpaperControl/Widgets/LauncherDropDispatch.cs` | Verzögerter UI-Aufruf nach OLE-Drop mit Lebenszyklus und Staging-Bereinigung |
| `WallpaperControl/Forms/LauncherEntryForm.cs` | Einzelstarter-Dialog, Zielauswahl, EXE-Argumente, Website-Icon-/Namensvorschau und Entwurfsbereinigung |
| `WallpaperControl/Forms/LauncherEntryList.cs` | Gemeinsame Verwaltungsliste mit Hinzufügen, Bearbeiten, Löschen, Auf/Ab |
| `WallpaperControl/Forms/WidgetSettingsEditor/WidgetSettingsEditor.LauncherPage.cs` | Eine Schnellstarter-Seite mit Enabled, Locked, Style, ShowNames, Columns, MaximumHeight |

## Einbindung und wiederverwendbare Infrastruktur

| Dateien unter `WallpaperControl/` | Rolle / geplante Wiederverwendung |
|---|---|
| `Widgets/WidgetSettings.cs` | `Load`, `SaveLauncherEntries`, `Save`, `Clone`; bestehende Registry-Anbindung bleibt Integrationspunkt |
| `Widgets/WidgetManager.cs` | `Start`, `Preview`, `CommitPreview`, `CancelPreview`, `ApplyVisualState`, `RefreshWebTheme`, `SetActivitySuspended`, `Dispose`; alle Einzelinstanz-Zugriffe müssen später instanzbezogen werden |
| `Widgets/WidgetManager.Twitch.cs` | `SetTwitchPowerSuspended` suspendiert auch den Launcher; ungewöhnliche, aber relevante Querverbindung |
| `Widgets/WidgetManager.WallpaperMode.cs`, `Widgets/WidgetManager.VisitorMode.cs` | Desktop-/Betriebsmodus-Infrastruktur im selben Manager; Integration aller neuen Fenster in vorhandene Registrierung prüfen |
| `Widgets/WidgetManager.PinnedNote.cs` | `Dictionary<Guid,PinnedNoteWidgetForm>`, ID-basierter Abgleich, Erzeugen/Entfernen und Positionscallbacks als Mehrinstanz-Vorbild; dessen Kapazitätsgrenze nicht übernehmen |
| `Widgets/WidgetEditSession.cs` | Snapshot, Dirty-Vergleich, Save/Discard/Cancel; Launcher-Inhalte werden im Vergleich bewusst ausgenommen |
| `Forms/WidgetSettingsEditor/WidgetSettingsEditor.WidgetPreview.cs`, `WidgetSettingsEditor.cs`, `WidgetSettingsEditor.Initialization.cs` | Lesen/Anwenden, Sprache/Design und Navigation der Einstellungen |
| `Forms/MainForm/MainForm.Navigation.cs` | `ConfigureLauncher` und `LauncherEntriesChanged` verbinden Manager und Editor |
| `Widgets/WidgetDragHandler.cs`, `WidgetSnapping.cs`, `WidgetSnapEngine.cs` | Fensterbewegung, Capture und Snapping; kein Drag & Drop von Launcher-Elementen |
| `Widgets/DesktopWidgetNative.cs`, `DesktopShowMonitor.cs` | Desktop-Anbindung, Mausaktivierung, Reparatur nach Desktop-/Explorer-Ereignissen |
| `Widgets/WidgetDrawing.cs`, `WidgetHeader.cs`, `LayeredWidgetBitmap.cs`, `SystemWidgetStyle.cs`, `WidgetScrollbar.cs` | Palette, Rahmen/Glow, Header, Layered-Ausgabe, Stil und Scrollbar wiederverwenden |
| `Widgets/CalendarViewport.cs` | Wird trotz Calendar-Namen vom Launcher verwendet: logische Geometrie, DPI-Faktor, Höhenlimit, Scrollzustand |
| `Widgets/WidgetDisplayPosition.cs` | Wiederverwendbares Modell bevorzugter Position gegenüber temporärer sichtbarer Ausweichposition; Launcher verwendet es bisher nicht direkt |
| `Forms/NotesDialogStyle.cs`, `Themes/ContextMenuTheme.cs`, `Themes/AppTheme.cs` | Designhelfer, direkt im Launcher verwendet |
| `Localization/Localization.cs`, `Strings.resx`, `Strings.en.resx`, `Strings.fr.resx`, `Strings.es.resx`, `Strings.ja.resx` | ResourceManager und Sprachressourcen; Deutsch ist Basis, weitere Sprachen vorhanden |
| `Services/SettingsPersistence.cs`, `Services/AppLogger.cs` | Fehlermeldung/FailureRevision und Diagnostik; keine Zielargumente in neue Fehlermeldungslogs übernehmen |
| `WallpaperControl.csproj`, `app.manifest` | WinForms auf .NET 10 Windows; `ApplicationHighDpiMode=PerMonitorV2` im Projekt |

## Datenmodell und Speicherung

`LauncherEntry` ist ein Record mit `Id: Guid`, `Name`, `Target`, `Arguments`, `ManagedShortcut`, `CustomIcon`, `Favicon`, `FaviconFor`. `WebsiteIcon` ist eine abgeleitete interne Eigenschaft. Es gibt keine Elementtyp-Polymorphie, Container, Widget-ID oder explizites Arbeitsverzeichnis. Ein Dateisystemordner ist ein Startziel, kein organisatorischer Launcher-Ordner.

`LauncherSettings` enthält `Enabled`, `Locked`, `Style` (Standard Glow), `ShowNames` (true), `Columns` (4), `MaximumHeight` (500), `Location` (700,500), `Entries`. `MaximumEntries=100`. `Clone` kopiert die Liste; das reicht derzeit für die unveränderlichen flachen Records, künftig nicht für verschachtelte mutable Container.

`WidgetSettings.Load` liest JSON aus `HKCU\Software\WallpaperControl`, Wert `LauncherWidgetConfiguration`; es gibt keine Launcher-Schemaversion. `LauncherSettings.Parse` begrenzt Spalten auf 2–6 und Höhe auf 300–1400, normalisiert unbekannten Stil, verwirft ungültige/leer benannte/leere Ziel-Einträge und leere IDs, entfernt doppelte IDs und begrenzt auf 100. Bei `JsonException` liefert es Standardwerte. Das ist keine verlustfreie Reparaturstrategie. Der allgemeine `loadFailed`-Schutz erkennt diesen intern abgefangenen JSON-Fehler nicht automatisch.

Inhalte werden durch `SaveLauncherEntries` sofort gespeichert. Die Methode schreibt neben Launcher-JSON derzeit auch `EmailWatcherConfiguration`; keine Transaktion über beide Werte. `WidgetSettings.Save` schreibt zahlreiche weitere Registry-Werte nacheinander. Darstellungsänderungen laufen über Save/Discard-Vorschau. Manager-Vorschau, Commit und Cancel übernehmen jeweils die inzwischen separat gespeicherten Einträge; eine alte Vorschau darf diese nicht zurückrollen. Ein atomarer Commit sämtlicher zukünftiger Launcher-Widgets existiert noch nicht.

## Lebenszyklus und Mehrinstanzfähigkeit

`ApplyLauncherWidget` erstellt höchstens eine `LauncherWidgetForm`, registriert sie als Desktop-Widget, zeigt sie an und bindet sie mit `DesktopWidgetNative.AttachToDesktop` an. Bei Deaktivierung wird das Fenster geschlossen/disposed, die Daten bleiben. Updates verwenden `Apply`; Wiederherstellung nutzt `EnsureVisible`. Theme-, Aktivitäts- und Power-Suspension sowie Dispose greifen auf das einzelne Feld zu. Der Manager besitzt bereits eine allgemeine Menge registrierter Desktop-Fenster und bei angehefteten Notizen ein ID-basiertes Mehrinstanzmuster. Eine universelle persistente Widget-ID für alle Widgetarten existiert daraus nicht; der Launcher besitzt keine Instanz-ID.

## Start und Ressourcen

`LauncherTargets` unterstützt existierende Programme, Dateien, Ordner und HTTP/HTTPS. Bare EXE-Namen werden über PATH aufgelöst, Umgebungsvariablen lokaler Ziele expandiert. `ProcessStartInfo` verwendet `UseShellExecute=true`; separate Argumente gelten nur für EXE. `.lnk` bleibt unverändert und bewahrt eingebettete Parameter/Arbeitsverzeichnis. Der Widget-Klick startet unmittelbar auf MouseDown. Es gibt keine Multistart-Reihenfolge, Wartezeiten, Prozessprüfung oder laufenden Ausführungsschutz.

`LauncherShortcutStore.Update` bereitet Kopien vor, speichert per Callback und entfernt erst danach nicht mehr referenzierte verwaltete Kopien. Speicherfehler entfernen neue Kopien. Eigentum wird auf GUID-benannte `.lnk` im dedizierten Verzeichnis beschränkt; Junctions werden verweigert. Ziel: `%LOCALAPPDATA%\WallpaperControl\Launcher\Shortcuts`.

Lokale Icons werden auf einem Worker extrahiert, per Timer in die UI übernommen und pro Fenster gecacht. HICONs und Bitmaps werden freigegeben. Website-Icons liegen unter `%LOCALAPPDATA%\WallpaperControl\Launcher\Icons`; individuelle Auswahl derzeit nur für Websites. Automatische Namens-/Icon-Vorschau besitzt Debounce, Cancellation und Schutz vor veralteten Antworten. Der Manager hat eigene Favicon-Aufträge und Retry-Zustand. Bereinigung erhält heute flache `LauncherEntry`-Listen; globale Referenzen über mehrere Container fehlen.

## Bedienung, Drag & Drop, DPI und Sprache

Raster mit fester Iconfläche 32×32, 2–6 Spalten, optionalen Namen, dynamischer Inhaltshöhe und MaximumHeight. Keine explizit gespeicherte freie Widget-Größe, individuelle Icon-Größe, individueller Titel oder Titel-Ausblendung. Layered-Fenster verwenden `AutoScaleMode.None`; Zeichnung und Hit-Tests skalieren explizit über `CalendarViewport`, `DeviceDpi` und logische Koordinaten. `OnDpiChanged` rendert neu.

Externe Datei-/Ordner-/Shortcut-Drops und HTTP/HTTPS-Text öffnen Bestätigungsdialoge, starten nichts. Shell-IDLists erlauben AppsFolder-Verknüpfungen. OLE-Daten werden im Callback kopiert/materialisiert; Dialoge laufen anschließend über `LauncherDropDispatch`. Copy/Link werden akzeptiert, Move ausdrücklich nicht. Position-Lock verhindert keinen Import; Suspension verhindert Drops. Kein internes Umsortieren per Drag, keine internen Drag-Payloads oder widgetübergreifenden Moves. Auf/Ab erfolgt über die Verwaltungsliste.

Eintrags-Kontextmenü: Öffnen, Dateiort oder Adresse kopieren, Bearbeiten, Löschen; zusätzlich Hinzufügen und Verwalten. Dialoge nutzen `NotesDialogStyle`, Menüs `ContextMenuTheme`. `Localization.Get` und `ClockLanguageCode` liefern Texte; sämtliche neuen Texte müssen mindestens in Deutsch/Englisch ergänzt werden, Ressourcen-Fallback der anderen unterstützten Sprachen ist bewusst zu prüfen.

## Vorhandene Tests und Dokumentation

`WallpaperControl.RegressionTests/LauncherWidgetTests.cs`: STA-UI, StartInfo, isolierter Kindprozess und echte `.lnk`, Shell-Icons/GDI, Shortcut-Rollback, Drops/Dispatch, Registry-Roundtrip, Clone, Normalisierung/100er-Grenze, Vorschau/Discard, Darstellung. `LauncherWebsiteIconTests.cs`: Download mit Testantworten, Formate, Limits, Redirects, Fehler, Icon-Besitz/Bereinigung, Namensfindung, Vorschau und veraltete Editor-Snapshots. Einstiegspunkte im `Program.cs`: `--launcher-widget-checks`, `--launcher-website-icon-checks`.

Ergänzende Regression: `SharedUiTests.cs`, `WidgetNavigationTests.cs`, `WidgetSnappingTests.cs`, `WidgetDisplayPositionTests.cs`, `SettingsTests.cs`, `WallpaperWidgetModeTests.cs`. Letztere sind Infrastrukturtests und kein Beleg für neue Launcher-Funktionen. Vorhandene Launcher-Anleitung: [launcher-widget.md](launcher-widget.md); Testhinweise: `WallpaperControl.RegressionTests/README.md`, `TESTING.md`. Neue Anforderungen besitzen noch keine Implementierungstests.

Die Untersuchung betrifft den lokalen versionierten Quellcode, keine installierte Binärdatei oder produktiven Benutzerdaten. Ausgeführte Prüfungen und Grenzen stehen im [Phase-00-Bericht](QUICKLAUNCHER_20_PHASE_00_REPORT.md).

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

Jetzt ausschließlich geplant. Implementierung erst nach gesonderter Freigabe
in Phase 07. Release-Abnahme benötigt automatisierte Budget-/Crash-/Retention-/
Herkunfts-/Recovery-Nachweise und persönliche Bedienungsprüfung beider Gates.
