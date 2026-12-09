# Power-Widget: Tooltip bei ausgeblendetem Titel

Stand: 09.12.2026. Branch `fix/power-widget-tooltip`; manuelle Abnahme
erfolgreich abgeschlossen und lokaler Git-Abschluss ausdrücklich freigegeben.

Die ursprüngliche Implementierung besaß bereits ein eigenes WinForms-`ToolTip`
je Instanz und aktualisierte den lokalisierten Aktionstext in `Apply`. Sie setzte
den Tooltip jedoch unabhängig von der Titelsichtbarkeit und verwendete nicht
`ShowAlways` für das nicht aktivierte Desktop-Fenster.

Die Korrektur beschränkt sich auf diese beiden Stellen:

- `ShowAlways = true` ermöglicht den Tooltip auch bei inaktivem Desktop-Widget.
- `Apply` setzt den aktuellen lokalisierten Aktionstext nur bei ausgeblendetem
  Titel; bei sichtbarem Titel wird die Tooltip-Zuordnung entfernt.

Ein eigener Titel ersetzt nicht den Aktionsnamen im Tooltip. Änderungen von
Aktion, Sprache und Titelsichtbarkeit werden über den bestehenden Apply-Pfad
übernommen. Instanzen behalten getrennte Tooltips; Freigabe und Ressourcenverwaltung
bleiben bestehen. Keine Änderung an Darstellung, Systemaktionen oder Persistenz.

## Prüfung

Privater Release-Build: 0 Warnungen / 0 Fehler. Power-Widget-Prüfgruppe:
181/181 erfolgreich, darunter 18 neue Tooltip-Prüfungen für alle sechs Aktionen
in DE/EN, eigene Titel, unmittelbare Zustandswechsel und zwei unabhängige Instanzen.
Die Prüfungen verwenden ausschließlich den simulierten Systemaktionsdienst.
Die tatsächliche automatische Hover-Anzeige am Desktop wurde im Rahmen der
erfolgreichen manuellen Abnahme durch die Benutzerin bestätigt.

Build/Testausgaben: `C:\Users\yasmi\AppData\Local\Temp\WallpaperControl-PowerTooltip-20261209`.
Logs daneben: `WallpaperControl-PowerTooltip-build.log` und
`WallpaperControl-PowerTooltip-checks.log`. Kein Start/Stop der produktiven Instanz.
Die bereits vorliegende Änderung an `WallpaperControl.csproj` wurde bytegleich
belassen und gehört nicht zu dieser Korrektur.

## Manuelle Abnahme – erfolgreich abgeschlossen

1. Titel ausblenden und das Desktop-Widget mit der Maus überfahren, während eine
   andere Anwendung aktiv ist: Tooltip mit der konfigurierten Aktion erwarten.
2. Aktion wechseln: Beim nächsten Überfahren muss der neue Aktionsname erscheinen.
   Mit sichtbarem Titel darf kein zusätzlicher Tooltip erscheinen; anschließend
   wieder ausblenden und erneut prüfen.
3. DE/EN und zwei unterschiedlich konfigurierte Instanzen prüfen. Eigene Titel
   dürfen den lokalisierten Aktionsnamen im Tooltip nicht ersetzen.

Die Benutzerin hat die manuelle Abnahme am 09.12.2026 erfolgreich abgeschlossen
und den lokalen Git-Abschluss ausdrücklich beauftragt. Die bereits vorhandene
Versionsanpassung in `WallpaperControl.csproj` auf `2.8.1` wird zusammen mit der
Tooltip-Korrektur und ihren Prüfungen gesichert; keine erneute Versionsänderung.
Alle verbleibenden projektbezogenen Änderungen werden committed, der erhaltene
Korrekturbranch wird in `master` gemergt. Endgültiger Commit und sauberer Git-Status
werden nach Abschluss in dieser Unterhaltung dokumentiert.

Die vorhandenen 181 erfolgreichen Prüfungen und der fehlerfreie Release-Build
sind ausreichend; keine zusätzlichen Builds oder Tests, keine weiteren
funktionalen/optischen Änderungen und keine realen Windows-Systemaktionen.
Kein Push ohne ausdrückliche Freigabe.
