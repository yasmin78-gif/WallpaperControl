# Schnellstarter 2.0 – Phase 02D

Stand: 06.12.2026. Phase 02 ist persönlich abgenommen. Phase 02D ist ausschließlich isoliert umgesetzt; keine produktive Aktivierung. Halt zur manuellen Freigabe, keine Phase 03.

## Persönliche Abnahme Phase 02

Der Benutzer hat alle 14 persönlichen Prüfpunkte im realen Desktopbetrieb erfolgreich bestätigt. Aktualisiert sind die persönliche Checkliste, der Aktivierungsbericht und die aktiven Projektunterlagen. Nicht vorhandene Monitor-/DPI-Konfigurationen wurden nicht persönlich geprüft; konkrete Skalierungswerte wurden nicht mitgeteilt.

Vor Implementierungsbeginn wurde der tatsächliche Git-Status geprüft: ausschließlich zehn offene Aktivierungsdokumente, kein Anwendungscode, Index leer. Zusammen mit der aktualisierten persönlichen Checkliste wurden elf Dokumentationsdateien separat als `67914b5` (`docs: record phase 02 activation and personal acceptance`) gesichert. Keine privaten Daten oder Aktivierungsdateien im Commit.

## Kontextmenü: gesamtes Widget löschen

Das Root-Kontextmenü enthält Duplizieren, Hinzufügen, Einträge verwalten, Trennlinie, Löschen. Auch bei ausgeblendetem Titel verfügbar. Die vorhandenen eintragsbezogenen Menüaktionen bleiben erhalten.

Die Sicherheitsabfrage nennt den bestätigten Widgetnamen und verwendet standardmäßig Nein. Abbrechen schreibt nichts. Nur bei Zustimmung wird die vorhandene zentrale `RemoveWidgetAsync` mit ausgewählter ID, Version und Fingerabdruck aufgerufen. D12: sofortige strukturelle Speicherung ohne zusätzliches Übernehmen. Stale-/Speicherfehler erzeugen keine erfolgreiche Entfernung. Die zentrale Operation bleibt die einzige Löschimplementierung; andere Widgets und gemeinsam verwendete Ressourcen bleiben erhalten, keine Ressourcenbereinigung.

## Aktivierungscheckbox

Die bisherige dynamisch beschriftete Schaltfläche ist durch „Schnellstarter aktiviert“ ersetzt. Die Checkbox liest den bestätigten Zustand des ausgewählten Widgets, auch bei Auswahlwechsel. Änderungen verwenden unverändert `SetWidgetEnabledAsync` und werden sofort gespeichert. Einträge und Darstellung bleiben beim Ausblenden erhalten.

Während einer Operation sind die Verwaltungselemente gesperrt; nach Abschluss oder Speicherfehler wird der bestätigte Zustand neu geladen. Ergebnisverarbeitung und Entsperrung werden auf den UI-Thread gestellt, falls die asynchrone Fortsetzung ohne WinForms-Synchronisationskontext zurückkommt. Diese durch die neuen Prüfungen aufgedeckte Aktualisierungsrace ist behoben. Es gibt keine zusätzliche Aktivierungsschaltfläche.

## Radiobuttons für Namensanzeige

„Symbol + Name“ und „Nur Symbole“ stehen ohne zusätzliche Leerzeile direkt untereinander in einem gemeinsamen FlowLayoutPanel. Native RadioButton-Gruppierung gewährleistet gegenseitigen Ausschluss und Tastaturbedienung. Gelesen und geschrieben wird weiterhin ausschließlich `ShowNames`; kein neues Datenfeld, keine Schemaänderung und keine Migration.

Widgetbezogene Live-Vorschau, Auswahlwechsel mit unabhängigen Entwürfen sowie Übernehmen/Abbrechen verwenden die vorhandene D12-Semantik. Andere Widgets werden nicht verändert. Beide Optionen erhalten die bestehenden Farben über `SettingsControlTheme`; Layout und native DPI-Skalierung bleiben erhalten. Neue Texte sind über die vorhandenen Ressourcen in Deutsch und Englisch ergänzt.

## Gezielte automatisierte Prüfungen

Neue Gruppe `--launcher-usability-checks`: tatsächliche WinForms-Steuerelemente, isolierte zufällige Test-Registry und temporäre Ressourcen, jeweils Deutsch/Englisch × hell/dunkel. Geprüft werden Menüfolge, sichtbarer/ausgeblendeter Titel, namensbezogene Nachfrage, Bestätigen/Abbrechen, Löschfehler und sofortige Persistenz; Checkbox, Auswahlwechsel, erfolgreiche/fehlgeschlagene Aktivierung und Deaktivierung; Radio-Auswahl, gegenseitiger Ausschluss, gemeinsamer Container und Tabstop, widgetbezogene Vorschau, Übernehmen/Abbrechen sowie unveränderte andere Widgets und Ressourcenbytes.

Die vorhandene Appearance-Prüfung wurde an den ausdrücklich geforderten neuen Steuerelementtyp angepasst und um den Vergleich mit dem bestätigten Aktivierungszustand verstärkt. Keine bestehenden Tests entfernt oder abgeschwächt.

Ergebnis der neuen Gruppe: **112/112 erfolgreich**, Regressionstestprojekt mit 0 Warnungen / 0 Fehlern gebaut.

## Bestehende Launcher-Prüfgruppen

| Gruppe | Erfolgreiche Prüfungen |
| --- | ---: |
| Dokument | 100 |
| Persistenz | 92 |
| Migration | 90 |
| Widget | 135 |
| Website-Icons | 114 |
| Integration | 92 |
| Produktiver Host (isolierte Fixtures) | 46 |
| Mehrinstanz | 69 |
| Darstellung | 820 |
| Completion | 99 |

## Bestehende UI-Prüfgruppen

| Gruppe | Erfolgreiche Prüfungen |
| --- | ---: |
| Shared UI | 30 |
| Widget-Navigation | 572 |

Die Navigation und Darstellungsgruppen enthalten synthetische Skalierungs-/Layoutprüfungen. Sie sind keine persönliche native Mehrmonitor-/Mixed-DPI-Abnahme. Durch bestehende Gruppen neu erzeugte historische Vorschauartefakte werden auf ihren vorherigen Stand zurückgesetzt; die neuen Aufnahmen liegen ausschließlich unter `quicklauncher-02d`.

## Release-Build

`dotnet build WallpaperControl/WallpaperControl.csproj -c Release -p:MarketingExport=false --nologo -v quiet`

Erfolgreich, **0 Warnungen / 0 Fehler**. Auch das Regressionstestprojekt wird in Release gebaut. Keine Installation oder Veröffentlichung, kein Austausch des laufenden Kandidaten. Versionsangaben bleiben 2.7.0 / 2.7.0.0.

## Synthetische Vorschauaufnahmen

Aus den tatsächlich gerenderten WinForms-Steuerelementen der isolierten Prüfgruppe; ausschließlich synthetische Widgets und Einträge. Alle drei Aufnahmen visuell gesichtet:

1. [Kontextmenü mit Löschen, dunkles Design](validation/quicklauncher-02d/01-context-menu-delete.png).
2. [Verwaltung mit Aktivierungscheckbox, helles Design](validation/quicklauncher-02d/02-activation-checkbox.png).
3. [Radiobutton-Gruppe, dunkles Design](validation/quicklauncher-02d/03-name-radio-buttons.png).

## Produktiver Stand und Abgrenzung

Keine eigenen produktiven Bedienungs-/CRUD-/Resize-/Crash-/Fehlertests. Kein Schreiben realer Benutzerdaten, keine erneute Migration, kein Restart/Rollback oder Wechsel auf Phase 02D. Keine Änderung von Autostart, Schema, Version oder Installation; keine Ressourcenbereinigung. Keine weiteren funktionalen Erweiterungen.

Eine abschließende rein lesende Prozess-/Dateiprüfung bestätigt genau eine primäre WallpaperControl-Instanz aus dem freigegebenen separaten Phase-02-Kandidaten `63e9319`. Dessen EXE-Hash entspricht weiterhin dem genehmigten Ausgangsstand. Installierte Version weiterhin 2.7.0.0; Legacy-Run-Eintrag weiterhin nicht vorhanden. Private Startpfade und Einzelbelege bleiben außerhalb Git. R20/R21 bleiben ausschließlich geplante Phase-07-Release-Gates.

## Git-Status und Haltepunkt

Branch `feature/quicklauncher-20-phase-02`, HEAD `67914b5`. Phase-02D-Quellen, Tests, Dokumentation und drei PNGs bleiben **uncommittet und unstaged**, Index leer. Kein Merge, Rebase oder Push. Der produktive Phase-02-Stand bleibt beim Benutzer; **Halt zur manuellen Freigabe von Phase 02D**, Phase 03 nicht begonnen.

Abschließender Status: **17 offene Dateien (12 geändert, 5 neu), alle unstaged; Index leer.** `git diff --check` erfolgreich. Insgesamt **2371 erfolgreiche Prüfungen** (2259 bestehende + 112 neue). Keine Änderungen an historischen Vorschauartefakten.

## Freigabe am 06.12.2026

Der Benutzer hat Phase 02D einschließlich der nachträglich kompakter gesetzten Radiobuttons auf Grundlage von Bericht, drei Vorschauen und Prüfungen freigegeben. Nach der Abstandsanpassung wurden der Release-Build (0 Warnungen / 0 Fehler) und alle 112 gezielten Prüfungen erneut erfolgreich ausgeführt. Die bisherigen oben beschriebenen offenen Git-/Freigabezustände dokumentieren den Umsetzungsabschluss. Jetzt werden ausschließlich die 17 zugehörigen Dateien separat committet. Kontrollierter produktiver Wechsel ist grundsätzlich genehmigt, jedoch nur mit gültigem konkretem Format-2-Vertrag, Bestandsprüfung und vollständiger verifizierter ruhender Sicherung. Persönliche Kurzabnahme anschließend offen; keine Phase 03.
