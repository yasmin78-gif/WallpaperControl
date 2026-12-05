# Schnellstarter 2.0 – Phase 02B

Stand: 05.12.2026. **Isoliert implementiert; manuelle Freigabe ausstehend.**
Keine produktive Aktivierung. Halt vor Phase 02C.

## Git-Vorbereitung und Freigabe 02A

Der Benutzer hat Phase 02A auf Grundlage des Berichts und der drei Vorschauen
freigegeben, einschließlich des Format-2-Vertrags und seiner dokumentierten
Sicherheitsgrenzen. Diese Zustimmung umfasst keine produktive Aktivierung.
Vor Beginn wurde der tatsächliche Git-Status geprüft; ausschließlich die
34 eindeutig zu 02A gehörenden Dateien einschließlich synthetischer Vorschauen
und dokumentierter Abnahme wurden als
`bfab584a7de51b03df3b2c5b0ea5f67d94154171`
(`feat: add approved independent launcher widget collection`) gesichert.
Danach war der Arbeitsbaum sauber. Branch bleibt
`feature/quicklauncher-20-phase-02`; HEAD bleibt `bfab584`.
Keine privaten Daten/Freigaben, kein Rebase, Merge oder Push.

## Individuelle Titel und Titelanzeige

Das neue Textfeld bearbeitet ausschließlich `Name` der ausgewählten Widget-ID.
Unicode einschließlich kombinierter Zeichen, nichtlateinischer Schriften und
Emoji bleibt erhalten; die ID wird nicht aus dem Namen abgeleitet. Bereits
vorhandene lokalisierte Standardnamen werden weder umbenannt noch übersetzt.
Erlaubt sind 1–160 UTF-16-Codeeinheiten, kein reiner Leerraum, keine Steuerzeichen,
keine defekten Surrogatpaare und keine richtungsüberschreibenden Bidi-Zeichen.
Ungültige Eingaben erhalten eine DE/EN-Fehlermeldung. Sie ersetzen nicht den
letzten gültigen Entwurf und verhindern dessen irrtümliche Übernahme als neuer
Titel. Das Textfeld begrenzt normale Eingaben auf 160 Codeeinheiten.

Der Header kürzt visuell nach Graphemgrenzen mit Ellipse, ohne den gespeicherten
Titel zu kürzen oder Menüflächen zu überdecken. Tooltip an Header, Textfeld und
Auswahl zeigt den vollständigen Titel. Bei nicht-BMP-Zeichen verwendet der
Launcher-Header die Windows-Emoji-Schrift; Glyphen hängen von installierten
Systemschriften ab. Gleichlautende Titel sind erlaubt. Die Auswahl stellt eine
Sammlungsnummer **vor** gleiche Titel, sodass auch bei langen abgeschnittenen
Namen ein Unterschied sichtbar bleibt. Nummerierung ist eine Anzeigehilfe;
Referenzen und Operationen bleiben an die unveränderliche GUID gebunden.

„Widget-Titel anzeigen“ steuert nur den Root-Titel. Ohne Titel entfallen Text und
Trennlinie, der Inhaltsbeginn sinkt von 54 auf 28 logische Pixel. Eine sichtbare
Menütaste und freie Drag-Fläche bleiben oben erreichbar, Rechtsklick bleibt
möglich; Sperre und bestehende Interaktion gelten weiter. Diese Root-Option
unterdrückt künftig gemäß D05 weder Zurück-Navigation noch den Namen eines
geöffneten Ordners. Ordnernavigation ist hier nicht implementiert.

## Icongrößen und Cache-Verhalten

24, 32, 48 und 64 logische Pixel sind auswählbar. Alle vier Größen sind für den
bestehenden Renderer geeignet. Icon, Ersatzsymbol/Globus, Neu-Schaltfläche,
Namensabstand, Zellhöhe und Hitbox verwenden dieselbe Größenberechnung.
32 bleibt der unveränderte Standard für migrierte Widgets. Das Website-Badge
wird separat gezeichnet und verändert keine Cachepixel.

Programmsymbole und Verknüpfungen fragen oberhalb 32 physischer Pixel die
Shell-Image-Factory mit der benötigten DPI-Auflösung ab; vorhandene Shell-
Eigenschaften der Verknüpfung bleiben maßgeblich. Bei fehlender höherer Auflösung
bleibt der bisherige sichere Shell-/Anwendungsersatz. Individuelle Bildicons
werden auch bei Nicht-Web-Zielen berücksichtigt. Neue Bildimporte/Downloads
normalisieren aus der größten verfügbaren ICO-Frame-/Bildquelle auf 256 Pixel;
die bisherige direkte Decoder-API behält ihren 128-Pixel-Standard. Bereits
vorhandene private Cachedateien werden nicht umgewandelt oder neu geladen.

Der Fenstercache merkt angeforderte physische Auflösung. Beim DPI-Wechsel bleibt
das bestehende Bild sichtbar, bis ein passendes neueres Ergebnis eintrifft;
veraltete Auflösungsergebnisse werden verworfen und bei Bedarf neu angefordert.
Sind nur niedrig aufgelöste Quelldaten vorhanden, kann keine zusätzliche
Bildinformation rekonstruiert werden. Extrem hohe DPI können deshalb weiterhin
interpolierte Bilder zeigen. Keine produktive Ressourcenbereinigung aktiviert.

## Layout- und Geometrievertrag

Eine Berechnung steuert weiterhin den bestehenden Renderer, Viewport,
Scrollbalken, Hitboxen und Größeninteraktion. Keine zweite Renderingarchitektur.

| Modus | Breite | Höhe |
| --- | --- | --- |
| Automatisch / LegacyLayout | bevorzugte Spalten × Zellbreite + 44 | Inhalt, begrenzt durch maximale Höhe und Bildschirm |
| Individuell | gespeicherte logische Breite | gespeicherte logische Höhe, auch bei wenig Inhalt |

Individuelle Einstellungen liegen zwischen **180–2400 × 120–1400** logischen
Pixeln. Beide Achsen sind unabhängig. Die bevorzugte Spaltenzahl bleibt 2–6.
Effektiv werden höchstens so viele Spalten angezeigt, wie vollständige Zellen
in die Breite abzüglich 44 Pixel für Ränder/Scrollbereich passen; mindestens eine
Spalte. Die Präferenz selbst wird nicht reduziert. Weitere Einträge wandern in
weitere Zeilen und sind vertikal erreichbar; keine horizontal überlappenden oder
abgeschnittenen Icons. Runtime-Grenzen für Bildschirm und bestehendes Bitmap-
Höhenbudget ändern keine gespeicherte Präferenz. Breite wird zusätzlich auf den
Arbeitsbereich bzw. 4096 physische Pixel begrenzt. Individuelle Fenster werden
beim Rendern/Anbinden innerhalb des gewählten Arbeitsbereichs gehalten, auch bei
negativen Monitorursprüngen; gespeicherte Positionspräferenzen bleiben erhalten. Bereits unterstützte Stile,
Namensanzeige, Spalten, maximale automatische Höhe, Position, Aktivierung und
Sperre bleiben unabhängig pro Widget erhalten.

Eine bewusste Abwahl des automatischen Layouts oder ein bestätigter Eckgriff-
Resize aktiviert individuellen Modus. Titel-/Iconänderungen allein schalten ihn
nicht um. Automatisches Layout lässt sich wieder einschalten. Im automatischen
Modus werden inaktive Größenfelder nicht als neue Geometrie gespeichert.
Nicht unterstützte individuelle Geometrien werden erhalten und gesperrt.

### Erhaltung des migrierten Layouts

Unveränderte Defaults (Titel sichtbar, Icon 32, automatische Größe) behalten die
bisherigen Zellmaße 99/76 × 78/50, Header 54, Ränder, Namensposition, Badge und
Spaltenberechnung. Standardbreite vier Spalten mit Namen bleibt 440, maximale
Höhe 500. Der Eckgriff erscheint im automatischen Modus erst beim Überfahren;
er verschiebt keine Elemente. Der bestehende Bitmap-/Iconpixeltest bleibt
unverändert und wird weiter ausgeführt. Eine Größenänderung erfolgt erst nach
bewusster Interaktion; es gibt keine Bestandskonvertierung oder Migration.

## Einstellungsoberfläche

Die bisherige Mehrinstanzverwaltung bleibt oben. Danach folgen Allgemein,
Darstellung, Abmessungen und Einträge. Neue Texte sind Deutsch/Englisch; andere
Sprachen verwenden den bestehenden Fallback. Textfelder, Checkboxen,
Auswahllisten und NumericUpDowns folgen dem vorhandenen WinForms-Stil und sind
per Tastatur erreichbar. Die Seite bleibt scrollbar, auch bei kleinen Fenstern;
keine grundlegende Neugestaltung der Anwendung.

Im V2-Editor entfällt die zusätzliche Checkbox „Schnellstarter-Widget anzeigen“.
Nur der vorhandene Aktivieren/Deaktivieren-Button steuert die Aktivierung, sofort
und transaktional. Dadurch konkurrieren keine sofortige Sammlungsoperation und
verzögerte Aktivierungsvorschau. Der Legacy-Editor behält seine bestehende
Checkbox. Die maximale automatische Höhe und die individuellen Größenfelder
werden passend zum Layoutmodus aktiviert/deaktiviert.

## D12: Vorschau, Übernehmen, Abbrechen und Desktop-Resize

Titel, Titelanzeige, Icongröße, Layoutmodus, Breite und Höhe erweitern die bereits
widgetbezogenen Entwürfe. Der Auswahlwechsel erhält offene Entwürfe. Overlays
und Commit verwenden ausschließlich tatsächlich geänderte Felder gegenüber der
Entwurfsbasis, mit Konfliktprüfung gegen den aktuellen bestätigten Zustand.
Ein Breitenentwurf überschreibt keine zwischenzeitlich bestätigte andere Höhe;
Inhalt, Reihenfolge, Sammlungsoperationen und Position werden nicht aus alten
Snapshots zurückgeschrieben. Entfernen/Deaktivieren beendet den zugehörigen
Entwurf. Bestätigtes leeres Dokument bleibt auch beim globalen Speichern gültig.

Direkte Größenänderung am entsperrten Desktop erfolgt über den unteren rechten
Eckgriff; Cursor und Griff zeigen die Interaktion. Während des Ziehens ist die
Größe lokal. Nach Loslassen außerhalb einer Einstellungssitzung bestätigt der
zentrale Writer Größe/Layoutmodus mit Guard auf ursprünglicher Geometrie und
Sperre. Bei fehlgeschlagenem Schreiben zeigt das Fenster wieder die aktuelle
bestätigte Projektion. Capture-Verlust/Unterbrechung verwirft den lokalen Resize.
Bei geöffneten Einstellungen gehört derselbe Eckgriff zum Darstellungsentwurf
und wird erst durch Übernehmen gespeichert; Abbrechen verwirft ihn. Positionen
bleiben weiterhin eigenständige unmittelbar bestätigte Operationen.

Die semantischen Fensterfingerabdrücke enthalten nun die neuen Darstellungsfelder.
Andere Fenster werden nicht neu aufgebaut; ihre Scrollzustände bleiben getrennt.
Layoutänderungen passen den bestehenden eigenen Viewport an und begrenzen dessen
Offset, statt fremde Fenster zu ersetzen.

## Aktivierungsvertrag und Diagnosefrage

Produktionsfreigabe Format 1 und Format 2 bleiben unverändert kompatibel.
Keine reale Freigabe geändert. Der konservative Format-2-Vertrag bleibt bestehen.

Der Writer unterscheidet im laufenden Prozess einen fehlgeschlagenen Schreibversuch
mit positivem Readback des alten Werts (`WriteFailed/OldValueConfirmed`) von
`Indeterminate` ohne auflösbaren Readback. Der normale Backupkatalog speichert
jedoch keinen dauerhaften, transaktional an den Schreibausgang gebundenen
Abschlussbeleg. Ein Backup mit derselben Revision und denselben Bytes beweist
beim späteren Start nur eine Sicherung dieses Bestands, nicht die Ursache des
heutigen Registry-Werts. Auch ein zurückkopierter Bestand könnte gleich aussehen.
Eine sichere Unterscheidung ist mit diesen Belegen allein nicht möglich.
Deshalb bleibt der Start bei gleicher Revision gesperrt; Laufzeitvorbereitung
bleibt erlaubt. Kein pauschales Ignorieren, kein Auto-Restore, keine Remigration.
Die neue Suite prüft diesen Unterschied mit tatsächlich fehlgeschlagenem Write.

### Konkreter Diagnose- und Klärungsweg für Phase 02C

1. Bei Startsperre keine Aktivierung und keine Registry-/Backupänderung vornehmen.
   Den aktuellen Rohwert und vollständigen Katalog privat schreibgeschützt sichern.
2. Dokument-/Pakethashes, NativeKind, Schema, Revision und Ressourcen überprüfen;
   SID/Profil/Store/primären Writer, Legacy-Hash, Migrationsanker, geschütztes
   Original, Plan-/ContextHash und genehmigten Mindestcheckpoint abgleichen.
3. Gleichrevisionspaket und aktuellen Rohwert bytegenau vergleichen. Abweichung
   oder widersprüchliche Herkunft als Inkonsistenz behandeln; keine Freigabe
   allein aufgrund identischer Revisionen. Höhere dokumentierte Revisionen
   sprechen gegen ein unverändertes aktuelles Dokument.
4. Private Prozessdiagnosen/Readback-Ergebnis hinzuziehen. Ein fehlender oder
   unaufgelöster Ausgang bleibt unaufgelöst; gleiche Bytes allein heben die Sperre
   nicht auf. Originalpakete niemals zur Umgehung der Startsperre löschen.
5. Nach konkreter manueller Bestandsentscheidung einen neuen expliziten,
   überprüfbaren Freigabecheckpoint bzw. eine isoliert entwickelte dauerhafte
   Commit-Abschlussbeleg-/Recovery-Erweiterung vorsehen. Diese muss abgestürzte
   Writes und manipulierte Belege weiterhin sperren und den Writer-/Backupvertrag
   erhalten. Implementierung und produktive Anwendung benötigen eigene Freigabe.

Das ist ein vorbereiteter Diagnoseweg, keine in 02B implementierte Backup-UI oder
zusätzliche Journal-Datenhaltung. Die bereits freigegebenen Grenzen gegen
absichtliche Manipulation durch denselben Benutzer gelten weiterhin.

## Automatisierte Prüfungen

### Neue Gruppe

`dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-appearance-checks`

Die Gruppe prüft Titel/Unicode/ungültige und gleichlautende Namen, unabhängige
Entwürfe und Felder, konkurrierende Inhalte/Positionen/Höhen, Fehler, Entfernen,
Neustart, leere Sammlung, direkten Resize und Sperre, Caches, echten Editor und
Format-1/2-Schutz. Die Render-Matrix kombiniert vier Icongrößen, Titel und Namen
jeweils ein/aus, drei Spaltenpräferenzen, beide Layoutmodi und vier DPI-Werte:
384 Konfigurationen, jeweils vollständige Zellen/Hitboxen/Scroll und erreichbares
letztes Neu-Element. **820 Prüfungen bestanden.**

### Zehn bisherige Gruppen

| Schalter | Bestandene Prüfungen |
| --- | ---: |
| `--launcher-document-checks` | 100 |
| `--launcher-persistence-checks` | 92 |
| `--launcher-migration-checks` | 90 |
| `--launcher-widget-checks` | 135 |
| `--launcher-website-icon-checks` | 114 |
| `--launcher-integration-checks` | 92 |
| `--launcher-production-host-checks` | 46 |
| `--launcher-multi-widget-checks` | 69 |
| `--shared-ui-checks` | 30 |
| `--widget-navigation-checks` | 572 |

Bestehende Testdateien wurden weder entfernt noch abgeschwächt. Die neue Gruppe
wurde dem fokussierten und vollständigen Runner hinzugefügt. Von vorhandenen
Suiten erneut erzeugte historische Vorschauen werden bytegenau auf HEAD erhalten.

### Release-Build

`dotnet build WallpaperControl.sln -c Release --no-restore -v minimal`.
Kein Marketing-Build, keine Versionsanhebung und kein Deployment.
**Erfolgreich, 0 Warnungen, 0 Fehler.**

## Isolierte visuelle Vergleichsaufnahmen

Drei unterschiedlich konfigurierte synthetische Widgets sind tatsächlich
gleichzeitig sichtbar; ein separater synthetischer Editor wird kurz geöffnet.
Keine produktive Desktop-Anbindung oder private Einträge. Alle Fixture-Fenster
werden danach geschlossen. Bilder sind Renderings echter Controls bzw.
zusammengesetzte Widget-Renderings, keine Desktop-Screenshots.

- [LegacyLayout, drei Namen, 24/48/64 Pixel, breit/schmal/kompakt, Scroll](validation/quicklauncher-02b/01-layout-comparison.png)
- [Einstellungen: Allgemein, Darstellung, Abmessungen](validation/quicklauncher-02b/02-settings.png)
- [150 % DPI](validation/quicklauncher-02b/03-dpi-150.png)
- [Einstellungen: gescrollter Bereich mit Einträgen](validation/quicklauncher-02b/04-settings-entries.png)
- [Synthetische Messdaten](validation/quicklauncher-02b/preview.json)

## Produktiven Testbetrieb erhalten

Separate Vorher-/Nachher-Prüfung lesend; private Einzelbelege bleiben außerhalb
Git. Keine realen Registry-Werte oder Freigaben geschrieben, keine produktiven
Ressourcen/Backups bereinigt, keine Remigration, kein Autostartwechsel und kein
Überschreiben laufender Dateien. Der bisher abgenommene separate V2-Prozess läuft
weiter; keine 02A/02B-Aktivierung. Installierte Version bleibt 2.7.0.
Vorher-/Nachher-Hashvergleich erfolgreich: alle 475 Dateien des laufenden
separaten Standes, beide Registry-Rohwerte, alle 44 Ressourcen-/Backupdateien,
private Freigabe und installierte EXE unverändert. V2 weiterhin Revision 2.
Derselbe Prozess läuft weiter. HKCU-Run-Wert WallpaperControl weiterhin nicht
vorhanden; kein neuer Autostart angelegt.

## Technische Einschränkungen und Voraussetzungen für 02C

Nativer Explorer-/Mixed-Monitor-DPI-/Tray-/Power-Langlauf und optische Beurteilung
aller Windows-Shell-Iconanbieter bleiben manuell zu prüfen. Die automatisierte
DPI-Matrix ist keine vollständige native Monitorwechselabnahme. Schrift- und
Iconauflösungen hängen von Windows/Quellen ab. Große Sammlungen bleiben durch
bestehende technische Budgets begrenzt, ohne neue feste Widgetanzahlgrenze.
Keine Unterstützung für Ordner, Multistarter, Duplizieren, Konvertierungen,
widgetübergreifendes Drag & Drop oder Backup-Verwaltungsoberfläche implementiert.
Unbekannte Strukturen werden weiterhin erhalten und für betroffene Widgets
blockiert. Die derzeitige produktive Format-1-Freigabe bleibt unverändert und
aktiviert den neuen Stand nicht.

Vor 02C: Bericht, Layoutvertrag, Speichersemantik, Vorschauen und Diagnoseweg
manuell freigeben. Kein eigenständiger Beginn von 02C.

## Geänderte Dateien und Git-Status

Code: bestehende Launcher-Projektion/-Entwürfe/-Form, neue gemeinsame
`LauncherAppearance.cs`, Manager-Fingerprint/Resize, Shell-/Bildiconauflösung,
optional erweiterter bestehender CalendarViewport und WidgetHeader, bestehende
Launcher-Einstellungsseite/-Readback/-Dispose und DE/EN-Ressourcen.
Tests: neue `LauncherAppearanceTests.cs`, Runner und README.
Dokumentation: AGENTS, sieben aktive Planungen, dieser Bericht und fünf
synthetische Vorschauartefakte. Historische Abschlussberichte bleiben unverändert.

Aktiv: `feature/quicklauncher-20-phase-02`, HEAD `bfab584`.
Alle 02B-Änderungen uncommittet/unstaged, Index leer. Kein Push/Merge/Rebase.
**Halt zur manuellen Freigabe.**

## Endergebnis der Verifikation

820 neue + 1.340 bestehende Prüfungen = **2.160 erfolgreiche Prüfungen**.
Alle zehn bisherigen Gruppen vollständig ausgeführt. Nach gezielten Rendering-/
UI-Korrekturen die betroffenen Gruppen erneut erfolgreich ausgeführt; zuletzt
820 Darstellungs-, 135 bestehende Launcher- und 69 Mehrinstanzprüfungen.
Bestehende Integrationsprüfung: 20 Schreibvorgänge etwa 2.504 ms,
80 Ressourcen/156 Einträge Commit-Median 356 ms, Maximum 406 ms;
synthetisch verzögerter Store 250 ms bei weiter reagierender UI. Lokale
synthetische Messwerte, kein Desktop-/Lastversprechen.
Alle vier PNGs visuell geprüft; Code-/Dokumentdiff ohne Whitespacefehler.
Die Startsperre bei mehrdeutigem Gleichrevisionsbackup bleibt ausdrücklich erhalten.

### Dateiliste im finalen Arbeitsbaum

- `AGENTS.md`
- `WallpaperControl.RegressionTests/LauncherAppearanceTests.cs`
- `WallpaperControl.RegressionTests/Program.cs`
- `WallpaperControl.RegressionTests/README.md`
- `WallpaperControl/Forms/WidgetSettingsEditor/WidgetSettingsEditor.LauncherPage.cs`
- `WallpaperControl/Forms/WidgetSettingsEditor/WidgetSettingsEditor.WidgetPreview.cs`
- `WallpaperControl/Forms/WidgetSettingsEditor/WidgetSettingsEditor.cs`
- `WallpaperControl/Strings.en.resx`
- `WallpaperControl/Strings.resx`
- `WallpaperControl/Widgets/CalendarViewport.cs`
- `WallpaperControl/Widgets/LauncherAggregateContext.cs`
- `WallpaperControl/Widgets/LauncherAggregateOperations.cs`
- `WallpaperControl/Widgets/LauncherAppearance.cs`
- `WallpaperControl/Widgets/LauncherIcons.cs`
- `WallpaperControl/Widgets/LauncherSettings.cs`
- `WallpaperControl/Widgets/LauncherWebsiteIcons.cs`
- `WallpaperControl/Widgets/LauncherWidgetForm.cs`
- `WallpaperControl/Widgets/WidgetHeader.cs`
- `WallpaperControl/Widgets/WidgetManager.LauncherV2.cs`
- `docs/QUICKLAUNCHER_20_ARCHITECTURE.md`
- `docs/QUICKLAUNCHER_20_CURRENT_STATE.md`
- `docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md`
- `docs/QUICKLAUNCHER_20_MIGRATION_CONCEPT.md`
- `docs/QUICKLAUNCHER_20_PHASE_02B_REPORT.md`
- `docs/QUICKLAUNCHER_20_PROJECT_OVERVIEW.md`
- `docs/QUICKLAUNCHER_20_REQUIREMENTS.md`
- `docs/QUICKLAUNCHER_20_TEST_CONCEPT.md`
- `docs/validation/quicklauncher-02b/01-layout-comparison.png`
- `docs/validation/quicklauncher-02b/02-settings.png`
- `docs/validation/quicklauncher-02b/03-dpi-150.png`
- `docs/validation/quicklauncher-02b/04-settings-entries.png`
- `docs/validation/quicklauncher-02b/preview.json`

## Manuelle Freigabe

Der Benutzer hat Phase 02B einschließlich vier Vorschauen und synthetischer
Messdaten freigegeben. Der Format-2-Diagnoseweg ist als Grundlage akzeptiert;
die Wiederanlaufproblematik bleibt für 02C offen. Die Freigabe gilt ausschließlich
für den isolierten Stand, ohne produktive Aktivierung.
