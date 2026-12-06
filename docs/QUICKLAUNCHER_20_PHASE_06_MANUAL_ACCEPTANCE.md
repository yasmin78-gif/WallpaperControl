# Schnellstarter 2.0 – persönliche Abnahme Phase 06

Status: **persönlich vollständig abgenommen: 19/19 Punkte erfolgreich**. Phase 05A/B/C ist persönlich mit **14/14 Punkten** abgeschlossen und als `39f56e0` gesichert. Phase 06 wird regulär über Visual Studio mit **F5 ohne Aktivierungsparameter** geprüft, kein separater Kandidat. Eine laufende Instanz zuvor selbst regulär über Tray → Beenden schließen.

Vorbereitung: aktueller Benutzerbestand ausschließlich lesend auf Debug-/Release-Kompatibilität geprüft; neue ruhende Vollsicherung unabhängig verifiziert. Keine produktiven Moves, Kopien, Fehlertests oder Programmstarts durch den Agenten.

Bitte bewusst gewählte eigene Testeinträge verwenden. Eine Kopie erhält neue aktive IDs und teilt sichere unveränderliche Ressourcen; ein Move behält die bisherigen IDs. Bei widgetübergreifendem Verschieben während einer laufenden Folge des Quellwidgets wird die Aktion gesperrt. Kein Programm wird beendet.

| Nr. | Persönlicher Prüfpunkt | Ergebnis |
|---|---|---|
| 1 | F5: vorhandene Widgets, Minis, Ordner, Icons, Positionen, Darstellungen und übrige Widgets unverändert vorhanden. | persönlich bestätigt |
| 2 | Hauptwidget → anderes Hauptwidget: normalen Move auf freie Fläche und zwischen Einträge prüfen. | persönlich bestätigt |
| 3 | Strg + Drag zwischen Hauptwidgets kopiert; Original bleibt erhalten. Kopie unabhängig bearbeiten. | persönlich bestätigt |
| 4 | Hauptwidget ↔ eigene Minis: beide Richtungen mit Move und Copy prüfen. | persönlich bestätigt |
| 5 | Hauptwidget ↔ fremde Minis: beide Richtungen mit Move und Copy prüfen. | persönlich bestätigt |
| 6 | Minis derselben Familie sowie Minis verschiedener Familien: Inhalte gezielt verschieben und kopieren; benötigte Kaskaden bleiben erreichbar. | persönlich bestätigt |
| 7 | Während des Ziehens Strg drücken und wieder loslassen: Vorschau/Cursor ändern sich sofort; der Zustand beim Ablegen entscheidet. | persönlich bestätigt |
| 8 | Esc während Move und Copy: keine Datenänderung, keine verbleibenden Markierungen; nächster Drag funktioniert. | persönlich bestätigt |
| 9 | Rand zum Sortieren, Zentrum zur Ordnerbildung und vorhandenen Ordner als Ziel unterscheiden; bei neuer Ordnerbildung bestehenden Namensdialog bestätigen/abbrechen. Auch widgetübergreifend prüfen. | persönlich bestätigt |
| 10 | Über einen geschlossenen Zielordner halten: Mini öffnet; bereits benötigte andere Mini-Zweige werden nicht vorzeitig geschlossen. | persönlich bestätigt |
| 11 | Vollständigen Ordner mit Unterordnern und gemischten Inhalten verschieben und kopieren; Reihenfolge, Icons, Ziele und Startoptionen erhalten. | persönlich bestätigt |
| 12 | Multistarter kopieren: alle Aufträge, Reihenfolge, Wartezeiten, Skip- und Fehleroptionen erhalten; keine alte Fortschritts-/Ergebnisanzeige an der Kopie. Drag führt nichts aus. | persönlich bestätigt |
| 13 | Aus einem Zwei-Einträge-Ordner heraus verschieben: nur direkt reduzierter Quellordner löst sich auf. Kopieren löst nichts auf. | persönlich bestätigt |
| 14 | Ordner in sich selbst beziehungsweise eigenen Nachfahren ziehen, auch mit Strg: verbotenes Ziel, keine Änderung. Move an unveränderte Position bleibt wirkungslos. | persönlich bestätigt |
| 15 | Falls mit eigener laufender Folge geprüft: widgetübergreifendes Move des Quellwidgets verständlich gesperrt; Copy möglich, Originalfolge und Mehrfachstartschutz erhalten. Innerhalb desselben Widgets bleibt der Besitzer unverändert. | persönlich bestätigt |
| 16 | Phase-05-Umwandlungen samt D11-Herkunft nach Move/Copy weiterhin prüfen; Ziel- und Quellwidget behalten ihre eigenen Darstellungen. | persönlich bestätigt |
| 17 | Bestehende externe Explorer-/Startmenü-Drops und Multistarter-Auftragseditor weiterhin verwendbar. Echte Programmstarts nur durch den Benutzer. | persönlich bestätigt |
| 18 | Hell-/Dunkelmodus, klare Plus-/Move-/Forbidden-Rückmeldung und Einfügemarkierungen auf tatsächlich vorhandenen Monitor-/DPI-Konfigurationen beurteilen. | persönlich bestätigt |
| 19 | Regulär Tray → Beenden, danach wieder F5: gesamte gespeicherte Struktur und Optionen einschließlich Kopien und D11-Herkunft erhalten. | persönlich bestätigt |

Keine produktiven Crash-/Fehlerinjektionen oder automatischen Rücksicherungen. Nicht vorhandene Monitor-/DPI-Konfigurationen nicht als persönlich geprüft bestätigen. Statistikbefund bleibt separat offen; R20/R21 verpflichtende Phase-07-Release-Gates. **Nach persönlicher Rückmeldung gesondert über das weitere Vorgehen entscheiden; Phase 07 ist nicht freigegeben.**
