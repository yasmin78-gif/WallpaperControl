# Schnellstarter 2.0 – persönliche Abnahme Phase 05A/B/C

Status: Phase 05A/B/C durch den Benutzer persönlich vollständig abgenommen, **14/14 Punkte erfolgreich**. Phase 05.0 ist mit **7/7** Punkten persönlich abgeschlossen (`aab8696`). Phase 05 wird regulär über Visual Studio mit **F5 ohne Aktivierungsparameter** geprüft. Keine separaten Kandidaten.

Vorbereitung durch den Agenten: aktueller Bestand ausschließlich lesend auf Debug-/Release-Kompatibilität geprüft; neue vollständige ruhende private Sicherung unabhängig verifiziert. Keine produktiven Umwandlungen oder Programmstarts durch den Agenten. Eine bereits laufende Instanz vor F5 regulär über Tray → Beenden schließen; der Single-Instance-Schutz ersetzt keine laufende App.

Bitte für die Umwandlungen bewusst ausgewählte eigene Testinhalte verwenden. Die Funktionen verschieben Inhalte; neue Widget-/Ordnerhüllen erhalten neue IDs. Bestehende Ordner, Multistarter und deren Aufträge behalten ihre Identität. Keine automatische Rücksicherung auf einen älteren Build ausführen.

| Nr. | Persönlicher Prüfpunkt | Ergebnis |
|---|---|---|
| 1 | F5 startet regulär mit allen bisherigen Schnellstartern, Ordnern, Einträgen, Icons, Positionen und Einstellungen. Keine Aktivierungsparameter nötig. | persönlich bestätigt |
| 2 | Kontextmenü eines Ordners im Hauptwidget: „In Schnellstarter-Widget umwandeln“. Name wird Titel, neues Widget ist aktiviert und sichtbar, ursprünglicher Ordner entfällt. | persönlich bestätigt |
| 3 | Dieselbe Funktion für einen tiefen Unterordner in einer Mini-Kaskade. Betroffene Minis schließen/aktualisieren sich passend; andere Widgets bleiben bedienbar. | persönlich bestätigt |
| 4 | Alle Inhalte und deren Reihenfolge, Icons und Startoptionen bleiben erhalten, einschließlich Unterordnern und Multistarter-Aufträgen. Die Umwandlung selbst startet nichts. | persönlich bestätigt |
| 5 | Neues Widget übernimmt Stil, Symbolgröße und weitere bestätigte Darstellung gemäß D11. Eigene Anpassung ist unabhängig vom bisherigen Quellwidget möglich. Sichtbare Position auf vorhandenen Monitoren prüfen. | persönlich bestätigt |
| 6 | Widget-Menü: „In Ordner umwandeln“ ist auch ohne sichtbaren Titel erreichbar. Andere geeignete Widgets erscheinen, die Quelle fehlt; deaktivierte Ziele sind gekennzeichnet. | persönlich bestätigt |
| 7 | Zielwidget und einen verschachtelten Zielordner wählen, vorgeschlagenen Ordnernamen bearbeiten, Vorschau prüfen. Abbrechen verändert weder Bestand noch Fenster. | persönlich bestätigt |
| 8 | Erneut öffnen und bestätigen: Inhalt vollständig im gewählten Ordner, Quellwidget und seine Minis erst danach geschlossen. Darstellung und übrige Einstellungen des Ziels bleiben erhalten. | persönlich bestätigt |
| 9 | Den entstandenen Ordner erneut auslagern: ursprüngliche Darstellung und Größe werden aus der Herkunft übernommen. Wiederholte Hin-/Rückumwandlung erhält Inhalt und Reihenfolge. | persönlich bestätigt |
| 10 | Bewusst leeres Widget beziehungsweise Widget mit nur einem Eintrag einlagern: neuer Ordner bleibt bestehen. Spätere tatsächliche Entfernung aus einem Zwei-Einträge-Ordner löst nur diesen gemäß bestehender Regel auf. | persönlich bestätigt |
| 11 | Bei nur einem geeigneten Widget ist „In Ordner umwandeln“ deaktiviert und erklärt das fehlende Ziel. Mit zusätzlichem geeigneten Widget wird ein Ziel angeboten. | persönlich bestätigt |
| 12 | Falls persönlich mit Multistarter geprüft: während einer laufenden Folge ist die Umwandlung des Quellwidgets gesperrt. Folge/Mehrfachstartschutz bleiben erhalten; nach Abschluss ist Umwandeln wieder möglich. Keine Fehlerinjektion. | persönlich bestätigt |
| 13 | Zielauswahldialog liegt vor betroffenen Widgets und Mini-Kaskaden; Auswahl, Tab, Enter und Esc funktionieren. Hell-/Dunkelmodus auf den tatsächlich vorhandenen Konfigurationen beurteilen. | persönlich bestätigt |
| 14 | Regulär über Tray → Beenden, danach erneut **F5**: umgewandelte Ordnerstruktur, unabhängige Widgets, Reihenfolge, Darstellung und übrige Widgets unverändert vorhanden. | persönlich bestätigt |

Nicht vorhandene Monitor-/DPI-Konfigurationen nicht als persönlich geprüft bestätigen; gegebenenfalls „nicht vorhanden“ vermerken. Keine produktiven Crash-/Speicherfehler- oder Recovery-Tests erforderlich. Statistikbefund bleibt separat offen. Phase 06 ist nicht freigegeben; R20/R21 bleiben verpflichtende Phase-07-Release-Gates.
