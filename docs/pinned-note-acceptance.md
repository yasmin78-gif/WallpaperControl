# Pinnzettel – visuelle Abnahme

Stand: 2. Dezember 2026. Umsetzung einschließlich mehrerer Zettel und zufälliger Pin-Farben visuell freigegeben; Commit und Push vom Benutzer beauftragt.

## Umsetzung

Unter Widgets → Pinnzettel lässt sich mit „Nachrichten-Widget auf dem Desktop anzeigen“ ein eigenständiges, dauerhaft verfügbares Schreib-Widget einschalten. Es unterstützt die vorhandenen Stile Minimal/Clean/Glow, Positionssperre, freie Positionierung und Einstellungen mit Vorschau/Speichern/Verwerfen. Ein Klick auf „Nachricht hinterlassen …“ öffnet den Schreibdialog direkt am Desktop; der Hauptbildschirm muss dafür nicht geöffnet werden. Das Widget bleibt auch ohne aktive Nachricht und nach dem Abnehmen eines Zettels verfügbar. Jeder Klick öffnet einen leeren Dialog für einen weiteren Zettel. Bestehende Zettel lassen sich per Doppelklick auf das Papier bearbeiten. Jeder Zettel hat eine eigene Identität und Position und lässt sich unabhängig abnehmen. Enter speichert, Umschalt+Enter bleibt eine normale mehrzeilige Eingabe. Überlange oder leere Nachrichten können nicht angepinnt werden. Abbrechen verändert die Nachricht nicht.

Papier und Nadel sind getrennte transparente PNG-Ressourcen, anhand des bereitgestellten Entwurfs mit Imagegen erstellt. Der Text bleibt dynamisch (Segoe Print). Die Schrift wird automatisch von 44 bis mindestens 22 logische Pixel verkleinert, sodass längere Nachrichten auf denselben Zettel passen. Kurze Nachrichten behalten die große Handschrift. Erst wenn die vollständige Nachricht bei der Mindestgröße nicht mehr passt, verhindert der Dialog das Anpinnen. Die Oberfläche misst 420 × 320 logische Pixel, nutzt das aktive Wallpaper als Hintergrund und die vorhandene Desktop-Anbindung, Verschiebung und Einrastfunktion. Die Nadel hat eine 90 × 96 logische Pixel große Klickfläche, hebt sich beim Überfahren und zeigt „Zettel abnehmen“. Beim Abnehmen wird zuerst die Löschung persistiert; anschließend gleitet das Papier für 280 ms nach unten und blendet aus.

Alle Nachrichten und ihre Positionen liegen als Sammlung in den vorhandenen Widget-Registry-Einstellungen. Ein bisheriger Einzelzettel wird einschließlich seiner Position übernommen; eine ausdrücklich leere Sammlung verhindert das Wiederauftauchen alter Zettel. Direkte Nachrichtenänderungen bleiben unabhängig vom Speichern oder Verwerfen anderer Widget-Einstellungen erhalten. Deutsche, englische, französische, spanische und japanische Oberflächentexte sind ergänzt.

## Schreibdialog im Widget-Stil

Der Schreibdialog übernimmt den aktuell gewählten Pinnzettel-Stil Minimal, Clean oder Glow über die gemeinsame `NotesDialogStyle`-Gestaltung. Das gilt beim Öffnen über das Desktop-Widget, über die Hauptansicht und beim Bearbeiten per Doppelklick auf einen Zettel. Hintergrund, Textfeld und Schaltflächen berücksichtigen außerdem das helle/dunkle App-Design; Fehlermeldungen behalten eine kontrastreiche Warnfarbe. Enter, Umschalt+Enter, Anpinnen und Abbrechen bleiben wie beschrieben bedienbar.

![Schreibdialog im Stil Clean, dunkles App-Design](pinned-note/editor-Clean-dark.png)

![Schreibdialog im Stil Glow, dunkles App-Design](pinned-note/editor-Glow-dark.png)

![Schreibdialog im Stil Clean, helles App-Design](pinned-note/editor-Clean-light.png)

## Zufällige Pin-Farben

Neue Zettel erhalten automatisch und unabhängig eine zufällige Pin-Farbe aus Rot, Blau, Grün, Lila, Orange und Türkis. Gleiche Farben auf mehreren Zetteln sind möglich. Der Benutzer kann die Farbe weder auswählen noch nachträglich ändern. Die zugewiesene Farbe bleibt beim Bearbeiten, Verschieben, Speichern von Einstellungen und nach einem Neustart erhalten. Bestehende Zettel ohne gespeicherte Farbinformation behalten ihren roten Pin.

Die Farbvarianten werden im Produktionsrenderer aus derselben Pin-Grafik erzeugt; Geometrie, Transparenz, Metall und neutrale Glanzlichter bleiben erhalten. Der folgende Screenshot zeigt sechs tatsächlich angezeigte Widgetfenster mit allen Varianten (gezielte Testanordnung, keine Auswahloberfläche):

![Alle sechs Pin-Farben, tatsächlich gerendert](pinned-note/widget-pin-colors-100.png)

## Bildschirmabhängige Kapazität

Die nutzbare Arbeitsfläche jedes angeschlossenen Monitors wird mit dessen effektiver Windows-DPI-Skalierung ausgewertet. Daraus entsteht ein Raster vollständiger Zettel mit 16 physischen Pixeln Abstand und Außenrand. Die Plätze aller Monitore ergeben die Obergrenze; das Nachrichten-Widget zeigt die aktuelle Belegung als „Anzahl / Maximum“ an. Neue Zettel werden auf einem möglichst freien Platz nahe dem Nachrichten-Widget angelegt. Frei platzierte Zettel dürfen weiterhin überlappen; die Grenze ist eine Flächenkapazität, keine Erkennung anderer Widgets oder Desktop-Icons.

Beispiele der geprüften Arbeitsflächen: 1920 × 1040 bei 100 % erlaubt 12 Zettel, bei 150 % sind es 4; 3840 × 2120 bei 100 % erlaubt 48. Die tatsächliche Zahl hängt auch von der Taskleiste und weiteren angeschlossenen Monitoren ab. Die effektiven DPI-Werte berücksichtigen die vom Benutzer eingestellte [Windows-Skalierung pro Monitor](https://learn.microsoft.com/en-us/windows/win32/api/shellscalingapi/ne-shellscalingapi-monitor_dpi_type).

Bei voller Kapazität zeigt der Schreibdialog vor dem Verfassen neuer Zettel einen Hinweis. Sinkt die Kapazität während der Eingabe, bleibt der Entwurf offen. Nach Monitorwechsel oder geringerer Auflösung werden bestehende Nachrichten nicht gelöscht; Bearbeiten und Abnehmen bleiben möglich. Erst neue Zettel werden wieder zugelassen, sobald genügend Plätze verfügbar sind.

![Zwei tatsächlich gerenderte Pinnzettel](pinned-note/widget-multiple-100.png)

## Geprüft

- Build ohne Fehler oder Warnungen.
- `dotnet run --project WallpaperControl.RegressionTests --artifacts-path artifacts/pinned-font-build -- --pinned-note-checks artifacts/pinned-note`
- Für die Schriftanpassung wurde ein separates Build-Verzeichnis verwendet, da die laufende Debug-Instanz die regulären Build-Dateien sperrt.
- Bestehende Navigationsprüfung (`--widget-navigation`) erneut erfolgreich: 1172 Prüfungen, einschließlich Pinnzettel in allen fünf Sprachen bei 100/150/200 % Testskalierung.
- 109 Prüfungen (einschließlich Dialogdarstellung in allen drei Stilen bei hellem/dunklem App-Design und kontrastreicher Überlängenwarnung, zufälliger Pin-Farben mit Farberhalt beim Bearbeiten/Verschieben und über Prozessneustarts, mehrerer Zettel, Migration, individueller Bearbeitung/Löschung, Kapazitätsgrenzen, gemischter DPI-Werte und Desktop-Schreibdialog, dauerhaftem Nachrichten-Widget, Einstellungen, Stilen, Vorschau/Verwerfen, automatischer Schriftgröße und der gemeldeten Nachricht): Textpassung und Zeilenumbrüche, Dialogvalidierung, Enter/Umschalt+Enter, Bearbeiten/Abbrechen, Persistenz in neuen Instanzen und separaten Prozessen, Klick auf die Nadel mit Animation, Löschung nach Prozessneustart, Anbindung an den Windows-Desktop und Renderer-Abmessungen bei 96/144/192 DPI.
- Die nachstehenden Screenshots wurden mit `CopyFromScreen` von tatsächlich angezeigten WinForms-Widgetfenstern aufgenommen. Die einfarbigen Testhintergründe dienen der Kontrastprüfung; es sind keine Bildmontagen.

![Nachrichten-Widget als tatsächliches Desktopfenster, Stil Clean](pinned-note/widget-composer-100.png)

![Gerendertes Widget vor dunklem Hintergrund, 100 %](pinned-note/widget-dark-100.png)

![Gerendertes Widget vor hellem Hintergrund, 100 %](pinned-note/widget-light-100.png)

![Tatsächlich gerenderte längere Nachricht mit automatisch verkleinerter Handschrift](pinned-note/widget-auto-font-100.png)

Der folgende Export stammt aus demselben Produktionsrenderer bei 150 %; er ist kein Screenshot einer auf 150 % umgestellten Windows-Sitzung:

![Produktionsrenderer bei 150 %](pinned-note/renderer-144.png)

## Verbleibende manuelle Prüfungen

- Manueller Test auf Monitoren mit realer Windows-Skalierung von 150 %/200 %, insbesondere beim Verschieben zwischen Monitoren.
- Manuelle Kontrolle auf dem persönlichen hellen/dunklen Wallpaper mit frei platzierter Notiz. Die automatische Desktop-Anbindung war erfolgreich; auf dem vorhandenen Desktop überlagerten Desktop-Icons und andere Widgets den gewählten Screenshotbereich. Für die saubere visuelle Abnahme dienen deshalb die tatsächlichen Widgetfenster auf den Testhintergründen.
