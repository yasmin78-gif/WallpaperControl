# Windows-Neustart: unbeabsichtigtes WallpaperControl-Veto

Stand: 09.12.2026. Branch `fix/windows-session-shutdown`, Ausgangscommit
`41adc2d`. Implementiert und isoliert geprüft; persönliche Abnahme offen.

## Ursache und Korrektur

`MainForm.OnFormClosing` behandelte `CloseReason.WindowsShutDown` wie ein
gewöhnliches Schließen. Der asynchrone Schnellstarter-Abschluss setzte dabei
zunächst `e.Cancel = true`. Das konnte Windows bereits in der Abfragephase
den Neustart verweigern. Auch Besucher-/Videobeendigung, Pausenwiederaufnahme
und der Umgang mit offenen Einstellungen lagen auf diesem gewöhnlichen Pfad.

- `WM_QUERYENDSESSION` passiert nun ohne eigenes Veto, Schließen, Speichern
  oder Rückfrage. Bereits vorhandene Validierungs-/Editor-Vetos werden nicht
  überschrieben. Andere Anwendungen werden nicht beeinflusst.
- Bei `WM_ENDSESSION(false)` bleiben Anwendung, Writer und offene Entwürfe
  erhalten. Ein abgebrochener Windows-Neustart beendet keine Dienste.
- Erst `WM_ENDSESSION(true)` sperrt weitere Eingaben/Remote-Kommandos,
  sichert Fensterposition und Statistik, beendet den Launcher über seinen
  vorhandenen Stop-/Drain-Pfad und gibt Medien sowie Ressourcen frei.
- Die Abschlussnachricht wird erst nach Sicherung und Drain zurückgegeben.
  Ein eigener STA-Synchronisationskontext und ein auf diese endgültige
  Windows-Nachricht beschränkter, gegen erneutes Schließen abgesicherter
  UI-Pump ermöglichen ausstehende UI-Rückrufe. Normales Schließen verwendet
  weiterhin den vorhandenen asynchronen Ablauf; Close-to-Tray bleibt erhalten.
- Die bestätigte Beendigung durchläuft abschließend WinForms' eigentlichen
  Windows-Sitzungsende-Pfad, nicht erneut `Close()` mit Benutzer-Schließgrund.
  Der bestehende Besucher-Abschluss wurde dafür ohne Änderung seiner
  Handoff-Schritte vom anschließenden `Close()` getrennt.
- Nicht übernommene Widget-Einstellungen werden nicht automatisch committed.
  Statistikfehler bleiben geschützt/protokolliert und erzeugen während der
  endgültigen Sitzungsbeendigung keinen blockierenden Reparaturdialog.

Keine Force-Flags, Energie-/Autostartänderungen, Profilumstellung oder Reparatur
realer Benutzerdaten. Der bereits beauftragte, noch uncommittete Neustart-Icon-Wechsel
bleibt als vorherige Änderung erhalten. Keine weitere optische Änderung.

Grundlagen: [WM_QUERYENDSESSION](https://learn.microsoft.com/en-us/windows/win32/shutdown/wm-queryendsession),
[WM_ENDSESSION](https://learn.microsoft.com/en-us/windows/win32/shutdown/wm-endsession).
Windows bestimmt seine Beendigungsfristen; keine Zusage gegen erzwungenes
Prozessende, Hardwareausfälle oder Blockaden anderer Programme.

## Automatisierte Prüfung

Privater Release-Build: **0 Warnungen / 0 Fehler**. Alle UI-Gruppen sequenziell.
Neue Prüfungen verwenden ausschließlich Nachrichtenaufrufe an die eigene
synthetische MainForm, Test-HKCU, private Dateien und einen simulierten
Desktop-Adapter. Keine echte Windows-Abmeldung und kein Neustart wurden ausgelöst.

| Prüfgruppe | Ergebnis |
|---|---:|
| Windows-Sitzungsende | 66/66 |
| Schnellstarter-Produktionshost mit isoliertem Profil | 46/46 |
| Besuchermodus-Widget | 82/82 |
| Besucher-Handoff, synthetisch | 29/29 |
| Power-Widget, simulierte Systemaktionen | 181/181 |
| Statistik-/Start-Sicherheit | 153/153 |

Abgedeckt: Query-/Abbruch-/Bestätigungsfolge, Restart-/Logoff-/Critical-/CloseApp-
Flags, mit und ohne Launcher, beide Tray-Einstellungen, offene Entwürfe,
Statistik-Persistenz und -Fehler, ausstehende UI-Arbeit, reentrante Abschlussmeldung,
fehlender verwalteter Synchronisationskontext und gewöhnliches Beenden.
Unabhängige simulierte Sitzungsenden besitzen je einen eigenen STA-Thread.

Die vollständige Default-Suite und reale Geräte-/Neustarttests wurden nicht
ausgeführt. Die zwei Prüfgruppen mit Kindprozessen müssen über den erzeugten
Test-Apphost (`WallpaperControl.RegressionTests.exe`) laufen; ein Start über
`dotnet ...dll` erzeugte zunächst ungültige Kindprozessaufrufe. Der korrekte
Apphost-Aufruf bestand unverändert. Statistik-Testdaten wurden vervollständigt,
ohne Assertions, Produktvalidierung oder Timeouts abzuschwächen.

Prüfbau, Testausgaben und Einzelprotokolle liegen privat außerhalb des Repositorys.

Reproduktion der neuen Gruppe mit dem dort gebauten Apphost:

```powershell
& '.\bin\WallpaperControl.RegressionTests\release\WallpaperControl.RegressionTests.exe' --statistics-isolated-group --windows-session-checks
```

## Persönliche Abnahme / Haltepunkt

Die installierte Anwendung und ihr Autostartpfad wurden nicht verändert.
Die Benutzerin beendet die laufende Instanz selbst regulär über **Beenden**
und startet anschließend den privaten Prüfbau selbst:
`bin\WallpaperControl\release\WallpaperControl.exe` im privaten Prüfbau.

Persönlich prüfen: Windows-Neustart über Power-Widget bzw. Windows-Menü ohne
unbeabsichtigtes WallpaperControl-Veto; normale Tray-/Beenden-Funktionen und
Bestand nach Neustart unverändert. Eine andere Anwendung darf den Neustart
weiterhin regulär abbrechen; WallpaperControl soll dann weiter bedienbar bleiben.
Der Autostart zeigt weiterhin auf die bestehende Installation, nicht auf den
privaten Prüfbau. Eine dauerhafte produktive Übernahme ist separat vorzunehmen.

Keine reale Windows-Systemaktion durch den Agenten. Änderungen uncommittet und
unstaged zur Abnahme belassen; kein Merge oder Push ohne ausdrückliche Freigabe.

## Git-Freigabe vom 10.12.2026

Der Benutzer hat ausdrücklich den Commit sämtlicher offener Änderungen, die
Integration nach master und den regulären Push freigegeben. Der oben beschriebene
uncommittete Haltepunkt dokumentiert den damaligen Stand. Diese Git-Freigabe
belegt keine zusätzliche persönliche Windows-Neustartprüfung in diesem Chat.
