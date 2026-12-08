# Power-Widget – Implementierung und manuelle Abnahme

Stand: 08.12.2026. **Manuelle Abnahme erfolgreich abgeschlossen; Funktionalität und Darstellung ausdrücklich freigegeben.**

Entwicklung auf `feature/power-widget`, Ausgangscommit `83cae2c`. Der am
08.12.2026 ausdrücklich beauftragte lokale Git-Abschluss umfasst Commit aller
projektbezogenen Änderungen und Merge nach `master`; der Entwicklungsbranch
bleibt erhalten. Push ist weiterhin nicht freigegeben. Release `v2.8.0` und
Versionierung bleiben unverändert. Die produktive Anwendung wurde weder gestartet noch beendet,
ihre Binärdateien und Benutzerdaten wurden nicht verändert.

## Umsetzung

- Alle sechs Aktionen; genau eine Aktion je Instanz. Energie sparen verwendet die
  zuletzt freigegebene blaue Mondsichel. Die übrigen freigegebenen Symbole bleiben erhalten.
- Unabhängige Instanz-IDs, Titel, Aktivierung, Position, Knopf-/Symbolgröße,
  Farben, Hintergrundtransparenz einschließlich 0 %, Fixierung und Bestätigung.
  Hinzufügen, Duplizieren, Aktivieren/Deaktivieren und bestätigtes Löschen.
- Layered-Window-Darstellung, Desktop-Anbindung, Drag-Handler, Einrasten und
  Zeichen-/Theme-Komponenten aus der vorhandenen Widget-Architektur.
  Kontextmenüs führen in die normale Widget-Verwaltung.
- Konfiguration mit rein gezeichneter Live-Vorschau und bestehender
  Speichern-/Verwerfen-Transaktion. Eigener Registry-Wert
  `PowerWidgetConfigurations`; keine Änderung des Schnellstarter-Datenmodells.
  Ungültige gespeicherte IDs/Aktionen werden nicht durch Herunterfahren ersetzt.
- Deutsche und englische Texte; zusätzliche Übersetzungen für die drei anderen
  vorhandenen Sprachen erhalten den verbindlichen vollständigen Ressourcen-Audit.

## Ausführung und Sicherheit

`IPowerActionService` trennt Windows-Ausführung und simulierte Tests.
Die gemeinsame Ausführungssperre umfasst Bestätigung und Ausführung aller Instanzen,
verwirft Mehrfachklicks und blockiert nach Abschluss weitere Klicks für 1,5 Sekunden.
Bestätigung ist standardmäßig aktiv, nennt die konkrete Aktion und verwendet einen
eigenständigen Topmost-Dialog mit Abbrechen als Standard-/Escape-Schaltfläche.

Konfiguration, Vorschau, Ziehen und Größenänderungen in der Konfiguration führen
keine Aktion aus. Fähigkeiten, vorhandenes Benutzerrecht und einschlägige Richtlinien
werden vor der Bestätigung und vor der Ausführung geprüft. Ruhezustand setzt S4 und
eine vollständige vorhandene Ruhezustandsdatei voraus. Keine Ersatzaktion, kein
Aktivieren des Ruhezustands, keine Energieplanänderung, keine UAC-Anforderung.
Shutdown/Restart/Logoff enthalten keine Force-Flags. Das vorhandene Shutdown-Recht
wird nur vorübergehend aktiviert und anschließend wiederhergestellt.

Windows-Referenzen: [ExitWindowsEx](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-exitwindowsex),
[SetSuspendState](https://learn.microsoft.com/en-us/windows/win32/api/powrprof/nf-powrprof-setsuspendstate),
[Power capabilities](https://learn.microsoft.com/en-us/windows/win32/api/powerbase/nf-powerbase-getpwrcapabilities).

## Automatisierte Prüfung

Release-Build erfolgreich, **0 Warnungen / 0 Fehler**. Systemaktionen ausschließlich
simuliert; kein Test hat eine reale Windows-Systemaktion ausgeführt.

| Prüfgruppe | Ergebnis |
|---|---:|
| Power-Widget: Ausführung, Dialoge, Abbruch, Mehrfachklicks, Verfügbarkeit, Persistenz, Instanzen, Geometrie, Darstellung und Freigabe | 163/163 |
| Ressourcen/Lokalisierung | 12/12 |
| Schnellstarter-Mehrinstanzregression | 70/70 |
| Besuchermodus-Widget-Regression | 82/82 |
| Widget-Einrasten | 43/43 |
| Bildschirmpositionen | 21/21 |
| Widget-Navigation, separat sequenziell ausgeführt | 587/587 |

Die vollständige Default-Suite wurde nicht ausgeführt. Simulierte DPI-Werte sind
keine persönliche Hardware-/DPI-Abnahme. Native Systemaktionen und das reale
Windows-Verhalten bei ungespeicherten Dokumenten bleiben persönlich zu prüfen.

Reproduzierbar mit `powershell -NoProfile -File build/Test-PowerWidget.ps1`;
optional `-IncludeNavigation`. Das Skript baut privat im Temp-Verzeichnis, leitet
relative Testausgaben dorthin um und führt UI-Gruppen sequenziell aus. Testdaten,
Registry-Schlüssel und Logs sind isoliert. Historische Screenshot-Nachweise sind
unverändert; versehentlich durch den bestehenden Mehrinstanztest neu erzeugte
Dateien wurden auf ihren ursprünglichen Stand zurückgesetzt.

Letzter vollständiger kurzer Prüflauf und freigegebener lokaler Prüfbau:
`C:\Users\yasmi\AppData\Local\Temp\WallpaperControl-PowerWidget-7a28e5afab294f7aa5b7dd044fc3bb8d`.
Anwendung: `bin\WallpaperControl\release\WallpaperControl.exe`.
Darstellung/Dialogsichten: `power-checks`. Gruppenlogs und `build.log` liegen im
gleichen privaten Stammverzeichnis. Der Prüfbau wurde vom Agenten nicht gestartet.

## Persönliche Abnahme – erfolgreich abgeschlossen

Start/Stop und reale Systemaktionen ausschließlich durch die Benutzerin;
keine zweite produktive Instanz automatisch starten.

1. In **Widgets → Power-Widget** mehrere Instanzen hinzufügen und duplizieren.
   Aktionen, Titel, Größen, Farben, 0-%-Hintergrund und Fixierung getrennt prüfen.
2. Ziehen und sämtliche Konfigurations-/Vorschauinteraktionen ohne Systemaktion
   prüfen. Speichern/Verwerfen und Wiederherstellung nach persönlichem Neustart
   der Anwendung kontrollieren; Deaktivieren/Reaktivieren und Löschen prüfen.
3. Bestätigung je Aktion auf eindeutigen Namen, Vordergrund, Abbrechen, Escape
   und Fensterschließen prüfen. Schnelle Mehrfachklicks dürfen keine zweite
   Ausführung auslösen. DE/EN sowie persönliche Monitor-/DPI-Konfiguration prüfen.
4. Die sechs realen Aktionen nur persönlich zum passenden Zeitpunkt prüfen.
   Nicht verfügbare Aktionen müssen verständlich abgelehnt werden. Bei
   Herunterfahren/Neustart/Abmelden zusätzlich den regulären Windows-Schutz
   ungespeicherter Dokumente prüfen; ohne Bestätigung nur bewusst persönlich testen.

**Freigabe vom 08.12.2026:** Die Benutzerin hat die manuelle Abnahme erfolgreich
abgeschlossen und Funktionalität sowie Darstellung freigegeben. Der lokale
Git-Abschluss ist ausdrücklich autorisiert; weitere funktionale/optische
Änderungen sowie zusätzliche Builds oder Tests sind nicht beauftragt.
Der endgültige Commit, der erhaltene Feature-Branch und der saubere Git-Status
werden nach der Integration im Abschluss dieser Unterhaltung dokumentiert.
Kein Push ohne erneute ausdrückliche Freigabe.

## Korrektur nach persönlicher Sichtprüfung

Ohne Instanz wurden deaktivierte Einstellungen mit kaum lesbarer Windows-
Darstellung und eine leere 220-Pixel-Vorschau angezeigt. Dieser Zustand zeigt
nun ausschließlich Hinzufügen und einen lesbaren Hinweis. Erst nach dem
Anlegen erscheinen Instanzauswahl, aktive Einstellungen und die Vorschau.
Die Vorschauhöhe folgt der tatsächlichen Widgetgröße; Optionsabstände wurden
verkleinert. Zwölf zusätzliche Prüfungen decken den leeren Zustand, Hinzufügen,
Textfarben und Vorschauhöhe in hellem und dunklem Theme ab. Release-Build und
alle sechs kurzen Prüfgruppen erfolgreich; reale Systemaktionen bleiben ungetestet.

## Knopfhintergrund nach persönlicher Designkorrektur

Power-Widget und Weiter-Widget verwenden dieselben Stilfarben für Hintergrund,
Rahmen und Hover. Auch Rundung und Alpha-Zeichenverfahren sind angeglichen; die
Darstellung des Weiter-Widgets bleibt unverändert. Ohne eigene Hintergrundfarbe
regelt die Deckkraft die Transparenz des Stilhintergrunds (100 % = normale
Stildarstellung, 0 % = vollständig transparent). Eigene Farben bleiben möglich.
Sechs direkte Bildvergleiche prüfen Hintergrund einschließlich Alpha in allen
drei Stilen mit und ohne Hover. Release-Build und kurze Prüfgruppen erfolgreich.

## Sicherheitsabfrage am Bildschirmrand

Die bisher verwendete Widget-Positionsprüfung erlaubte teilweise außerhalb des
Bildschirms liegende Fenster. Der Bestätigungs- und Fehlerdialog verwendet nun
eine eigene vollständige Begrenzung auf den Arbeitsbereich des Widget-Monitors,
vor dem Anzeigen sowie nach Layout/DPI-Skalierung. 45 synthetische Positionsfälle
prüfen Bildschirmkanten, negative Monitorursprünge, versetzte Arbeitsbereiche und
drei Dialoggrößen. Acht Dialogprüfungen kontrollieren zusätzlich die vollständige
Sichtbarkeit beim Öffnen am oberen bzw. unteren Bildschirmrand. Abbrechen bleibt
Standard; kein Test führte eine reale Systemaktion aus. Release-Build und die
sechs kurzen Prüfgruppen erfolgreich. Die erfolgreiche persönliche Abnahme wurde anschließend bestätigt; daraus
wird keine darüber hinausgehende Hardware-/Mehrmonitor-/DPI-Abdeckung abgeleitet.
