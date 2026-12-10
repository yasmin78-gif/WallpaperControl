# Schnellstarter – Mini-Animation und persönliche Abnahme

Stand: 10.12.2026.

Ordner-Minis öffnen mit einer 180-ms-Animation aus ihrem jeweiligen Ordnersymbol
und ziehen sich beim Schließen dorthin zurück. Die Darstellung orientiert sich am
vorgelegten Taskleisten-Video: Größenänderung, Ein-/Ausblenden und leichte
Trichterverformung. Jede verschachtelte Ebene verwendet ihr eigenes Elternsymbol.
Positionen, Struktur und gespeicherte Einstellungen werden dadurch nicht geändert.

Beim Ordnerwechsel endet zuerst die bisherige Schließanimation. Anschließend
öffnet das zuletzt gewählte Ziel. Weitere schnelle Klicks ersetzen das vorgemerkte
Ziel; Esc, Außenklick, ungültiges Ziel, Sperre oder Entsorgung verhindern spätes
Nachöffnen. Automatisches Aufklappen während Drag & Drop bleibt unmittelbar.

Die echten Minis und ihre Drop-Ziele werden beim Schließen sofort entsorgt;
nur vorübergehende nicht bedienbare Bildflächen bleiben für die Animation erhalten.
Timer und Bildflächen werden bei Besitzerende und Suspendierung freigegeben.
Windows' Einstellung für Menüanimationen wird berücksichtigt.

Ein reproduzierter Fokusfehler bei aktivem Hauptfenster wurde korrigiert:
Das Erstellen/Aktualisieren einer geschichteten Fensterfläche konnte derselben
UI-Anwendung den Vordergrund übertragen. Der ursprüngliche Vordergrund wird nur
bei einer durch genau diese Fläche verursachten Aktivierung wiederhergestellt.
Bewusste Fokuswechsel bleiben erhalten; die bestehende Schließprüfung bleibt aktiv.

## Nachweise

- Isolierte Debug-Prüfgruppe `--launcher-03e-checks`: **329 Prüfungen erfolgreich**,
  einschließlich neuer Animation-, Wechsel-, Abbruch- und Fokusregressionen.
- Isolierte Debug-Prüfgruppe `--launcher-03f-checks`: **275 Prüfungen erfolgreich**,
  einschließlich Dialoghierarchie und nativer Dialoge.
- Debug-Build der Anwendung: **0 Fehler, 0 Warnungen**.
- Frame-/Geometrieprüfungen bei 96/144/192 DPI und negativen Koordinaten; dies ist
  keine persönliche Abnahme zusätzlicher physischer Monitor-/DPI-Konfigurationen.
- Der Fokusfehler wurde zuerst mit tatsächlich aktivem synthetischem Hauptfenster
  reproduziert. Nach der Korrektur bestehen Öffnen, Wechsel, Verschachtelung und
  bewusster Fokuswechsel. Einzelbelege bleiben privat außerhalb Git.

Der Benutzer bestätigt in der abschließenden Nachricht dieses Chats, dass Öffnen
bei aktivem Hauptfenster funktioniert und die Animation so passt. Commit,
Integration nach master und Push sämtlicher offener Änderungen sind ausdrücklich
freigegeben. Keine Installation, Versionsänderung, reale Windows-Systemaktion,
Änderung produktiver Daten oder Änderung des Release-Tags ist Teil des Abschlusses.
