# Notizwiederholung ab Erledigung

Stand: 11.12.2026. Branch: feature/notes-repeat-after-completion.

## Verhalten

Im Notizeditor unter „Wiederholung → Individuell“ stehen zwei Varianten zur Wahl:

- „Feste Termine ab Startdatum“: bisheriger Rhythmus, weiterhin Standard für bestehende und neue Notizen.
- „Intervall ab Abhaken“: der nächste Termin wird vom tatsächlichen Erledigungsdatum aus berechnet. Beispiel: sieben Tage, am 10. Dezember erledigt → 17. Dezember. Frühes wie spätes Abhaken verwenden das tatsächliche Datum.

Das erste Fälligkeitsdatum bleibt das eingestellte Datum. Eine unerledigte Notiz bleibt überfällig. Nach dem Abhaken verschwindet sie bis zum nächsten Fälligkeitstag aus dem Widget. Die eingestellte Uhrzeit bleibt erhalten; Tage sind lokale Kalendertage, keine gleitenden 24-Stunden-Fristen. Die Auswahl gilt auch für individuelle Wochen-, Monats- und Jahresintervalle.

Detailänderungen und erneutes Laden erhalten die berechnete Fälligkeit. Der neue Modus wird ausdrücklich gespeichert; Dokumentversion 5 verhindert, dass ältere Versionen ihn unbemerkt als feste Termine behandeln. Dateien ohne neuen Modus behalten ihre bisherige Dokumentversion. Keine produktiven Dateien wurden verändert.

## Prüfung

Isolierter Release-Build außerhalb des Repositorys: erfolgreich, 0 Warnungen, 0 Fehler.

- --note-recurrence-checks: 168 erfolgreich, einschließlich neuer Berechnungs-, Persistenz-, Popup- und Editorprüfungen sowie bestehender fester Wiederholungen.
- --daily-notes: 793 erfolgreich.
- --note-reminders: 823 erfolgreich.
- git diff --check: erfolgreich.

Die simulierten Editorlayouts wurden in fünf Sprachen, heller/dunkler Darstellung und skalierten Größen geprüft; keine persönliche Hardware-/DPI-Abnahme behauptet.

Der erste kombinierte Aufruf --extended-recurrence stoppte in NotesTests.Settings an der veralteten Erwartung von 18 Einstellungsseiten. Auf ausdrücklichen Folgeauftrag wurde die Assertion auf exakt 19 Seiten korrigiert und um die explizite Prüfung von PowerTitle ergänzt. Der erneut isoliert ausgeführte kombinierte Aufruf --extended-recurrence ist mit 892 erfolgreichen Prüfungen abgeschlossen (Exitcode 0). Er umfasst ExtendedRecurrenceTests, NotesTests, DailyNotesTests und NoteReminderTests; keine vollständige Default-Suite behauptet.

## Persönliche Abnahme und Git-Abschluss

Am 11.12.2026 persönlich getestet und als funktionsfähig bestätigt. Commit, Merge und Push ausdrücklich freigegeben. Die zusätzlich lokal vorliegende Anpassung der vier Windows-Versionsfelder auf 2.8.2 wird mit aufgenommen; die oben dokumentierten automatisierten Prüfungen erfolgten zuvor mit den damaligen Versionsfeldern.

Regulärer Abschluss über feature/notes-repeat-after-completion und master; Featurebranch bleibt erhalten. Keine produktive Instanz durch den Agenten gestartet/beendet, keine Installation und kein neues GitHub-Release oder Release-Tag. Veröffentlichte Tags und geprüfte Release-Artefakte bleiben unverändert.
