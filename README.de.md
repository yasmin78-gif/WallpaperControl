# WallpaperControl

**WallpaperControl ist eine kostenlose Open-Source-Anwendung für den Windows-Desktop**: Bild- und Video-Hintergründe, animierte Wechsel, Besuchermodus, individuelle Widgets, Programmorganisation, Informationen, Benachrichtigungen und Produktivität. Eine optionale Android-App steuert den PC im lokalen Netzwerk.

**Offizielle Website:** [https://wallpapercontrol.nightmahr.de/](https://wallpapercontrol.nightmahr.de/)

[English](README.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [日本語](README.ja.md)

<a id="downloads"></a>

## Aktuelle Versionen und Downloads

**Windows: 2.8.2 · Android Remote: 1.1.7**

[GitHub-Release](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.2) · [Windows-x64-Installer](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe) · [Android-APK 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [SHA-256-Prüfsummen](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/SHA256SUMS.txt) · [Release-Manifest](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/RELEASE-MANIFEST.json) · [Release Notes](docs/release-notes-2.8.2.md)

Der Windows-Installer ist **unsigniert**. Windows kann eine Herausgeber- oder SmartScreen-Warnung anzeigen. SHA-256-Prüfsummen bestätigen die Dateiintegrität, ersetzen aber keine Herausgebersignatur. Android 1.1.7 ist unverändert; die APK bleibt beim bisherigen Release, da kein neuer Android-Build benötigt wird.

<a id="new"></a>

## Neu in 2.8.2

- [Notizen](#notes): **Intervall ab Abhaken** für individuelle Tages-, Wochen-, Monats- oder Jahresintervalle. Der nächste Termin berechnet sich aus dem tatsächlichen Erledigungsdatum; feste Termine bleiben der Standard.
- [Schnellstarter](#launcher): schnelleres Hinzufügen, Verschieben, Erstellen von Ordnern und Umwandeln zwischen Ordner und Widget durch gezielt reduzierte doppelte Speicherprüfungen. Vollständige Sicherungen, Integritätsprüfungen und Recovery-Schutz bleiben erhalten.
- Schnellere Schnellstarter-Vorbereitung vor dem Hauptfenster. Tatsächliche Start- und Aktionszeiten hängen von Profil und System ab.
- Alle fünf READMEs und Downloadlinks auf 2.8.2 aktualisiert; Android Remote bleibt 1.1.7.

<a id="contents"></a>

## Inhalt

- [Aktuelle Versionen und Downloads](#downloads)
- [Neu in 2.8.2](#new)
- [Wallpaper-Diashow und Übergänge](#wallpaper)
- [Video-Hintergründe](#video)
- [Besuchermodus](#visitor)
- [Desktop-Widgets](#widgets)
- [Schnellstarter 2.0](#launcher)
- [Android Remote](#android)
- [Statistiken](#statistics)
- [Windows-Integration und Hotkeys](#windows)
- [Benachrichtigungen](#notifications)
- [Systemanforderungen](#requirements)
- [Installation und Upgrade](#install)
- [Datensicherheit und Schnellstarter-Wiederherstellung](#recovery)
- [Datenschutz](#privacy)
- [Sprachen](#languages)
- [Entwicklung und weiterführende Dokumentation](#development)
- [Lizenz](#license)

<a id="wallpaper"></a>

## Wallpaper-Diashow und Übergänge

Wähle einen lokalen Bilderordner, Intervall, Zufallsreihenfolge und Windows-Anzeigemodus. Die Diashow folgt einem an der Uhrzeit ausgerichteten Zeitplan; manuelles Weiterschalten setzt diesen nicht zurück. Pausiere die Wiedergabe oder pinne das aktuelle Wallpaper. Bild und Ordner lassen sich in der Standardanwendung beziehungsweise im Standarddateimanager öffnen. Externe Wallpaper-Wechsel werden erkannt.

Übergänge laufen hinter den Desktopsymbolen: Wischen, Schieben, Überblenden, Zoom, Teilen, Vorhang oder Zufall. Dauer sowie passende Richtungen beziehungsweise Hinein-/Herauszoomen sind wählbar. Zufall wählt pro Wechsel Effekt und passende Varianten. Bilder lassen sich zentrieren, kacheln, strecken, einpassen, ausfüllen oder über Bildschirme spannen. Verlauf und Aussortieren stehen unter [Windows-Integration](#windows).

<a id="fullscreen"></a>

### Vollbildpause

Wallpaper Control kann die Hintergrundaktivität automatisch reduzieren,
solange eine Vollbildanwendung aktiv ist.

-   Erkennt Vollbildanwendungen auf allen angeschlossenen Monitoren
-   Pausiert automatische Wallpaper-Wechsel und Übergangsanimationen
-   Setzt reguläre Aktualisierungen der Desktop-Widgets vorübergehend
    aus
-   Verschiebt automatische Update-Prüfungen
-   Verwendet eine stabilisierte Vollbild-Ende-Erkennung und
    stellt Widgets nach der Wiederaufnahme erneut korrekt in der
    Desktop-Fensterreihenfolge her
-   Kurze Alt-Tab-Wechsel starten pausierte Hintergrundaktivitäten
    dadurch nicht sofort neu
-   Eine manuell pausierte Diashow bleibt auch nach Ende des
    Vollbildmodus pausiert
-   Die Vollbilderkennung ist standardmäßig aktiviert und kann in den
    Einstellungen deaktiviert werden

Zwischenablage-Erfassung und E-Mail-Überwachung laufen bei automatischer Vollbild-Pause weiter. Die Zwischenablage lässt sich separat pausieren; Mailhinweise können bis zum Ende der Vollbildaktivität zurückgehalten werden.

<a id="video"></a>

## Video-Hintergründe

Verwende ein lokales MP4/H.264-Video als Desktop-Hintergrund.

-   **libmpv mit D3D11** ist die Standard-Video-Engine und ermöglicht
    nahezu nahtlose Loops
-   **Media Foundation / MFPlay** bleibt als auswählbare
    Kompatibilitäts-Engine verfügbar
-   Bildschirmfüllende Fill-Darstellung ohne Verzerrung
-   Endlose Wiederholung mit optionalem Ton und einstellbarer Lautstärke
-   Manuelles Pausieren/Fortsetzen sowie automatische Pause bei
    Vollbildanwendungen
-   Videos laufen hinter Desktop-Symbolen und Wallpaper-Control-Widgets
    und unterstützen **Desktop anzeigen** / **Win+D**
-   Begrenzte Wiederherstellung bei verlorener Desktop-Anbindung,
    einschließlich Explorer-Neustarts
-   Die Auswahl von Bild-Diashow oder Video-Hintergrund aktiviert den
    gewählten Modus sofort
-   Eine neu ausgewählte Videodatei startet unmittelbar; das aktuelle
    Video kann gezielt neu gestartet werden
-   Der gespeicherte Videomodus wird beim Start automatisch
    wiederhergestellt
-   Ist kein gültiges Video konfiguriert, bleibt der sichere
    Bildhintergrund aktiv
-   Die Standard-Runtime wird streng geprüft; fehlt sie oder ist sie
    beschädigt, wechselt Wallpaper Control sichtbar zur
    Kompatibilitäts-Engine, ohne die bevorzugte Engine zu überschreiben

Die Standard-Engine verwendet die mitgelieferte minimale libmpv-Runtime.
Ihre nativen Bibliotheken werden getrennt von der Single-File-Anwendung
installiert, da sie zur Laufzeit als eigenständige Dateien verfügbar
sein müssen.

Im Videomodus werden Wallpaper-Info und das Widget zum Weiterschalten vorübergehend ausgeblendet, da sie sich auf Bild-Wallpaper beziehen. Beim Zurückschalten zur Bild-Diashow erscheinen aktivierte Widgets wieder; Einstellungen und Positionen bleiben erhalten.

<a id="visitor"></a>

## Besuchermodus

Wähle ein separates Besucherbild, ein MP4-Video oder einen Medienordner. Der Besuchermodus verhindert, dass die normale Diashow diesen Inhalt ersetzt, und bietet ein eigenes Desktop-Schaltwidget.

-   Separates Besucherbild, MP4-Video oder einen Medienordner auswählen
-   Besucherdiashow mit Pause/Fortsetzen, Intervall, Zufallsreihenfolge, Anheften sowie Weiter/Zurück steuern
-   Das aktivierte Weiter-Widget auch bei einem Besucherordner verwenden
-   Vorhandene Darstellungs- und Übergangseinstellungen nutzen, ohne den normalen Wiederherstellungszustand zu verändern
-   Aussortieren und normaler Wallpaperverlauf bleiben im Besuchermodus gesperrt
-   Aktuelles normales Bild nur bei konfigurierter, vorhandener Ordnerquelle in den Besucherordner kopieren; Originale erhalten und Namenskollisionen nummerieren
-   Normale Wallpaperwechsel und Zeitpläne ersetzen keine Besuchermedien
-   Aktiven Modus über Programmneustarts hinweg beibehalten
-   Beim Ausschalten den vorherigen normalen Wiedergabezustand wiederherstellen, soweit verfügbar
-   Beim Beenden das letzte sichere Bild oder ein Videostandbild als Windows-Wallpaper erhalten
-   Video-Checkpoints alle 15 Sekunden; beim erzwungenen Beenden bleibt der letzte erfolgreiche sichere Stand
-   Konfigurierbarer Hotkey und gestaltbares Desktop-Widget mit Toggle
-   Widget-Titel ausblenden und nur einen kompakten Toggle anzeigen

<a id="widgets"></a>

## Desktop-Widgets

Aktiviere und konfiguriere Widgets unter **Widgets**. Sie sind Teil des Desktops, lassen sich unabhängig positionieren und sperren und behalten ihre Einstellungen. Viele bieten Minimal, Clean und Glow.

Darstellungsänderungen erscheinen als Live-Vorschau. **Speichern** bestätigt sie; **Verwerfen** stellt nicht bestätigte Darstellung, Position und Größe wieder her. **Standard wiederherstellen** setzt die angezeigten Einstellungen zurück. **Datenaktionen haben eigene Speicherregeln:** Schnellstarter-Erstellung, Aktivierung, Löschung, Reihenfolge, Ordnerverschiebungen und Umwandlungen werden nach erfolgreichem Abschluss sofort gespeichert. Das äußere Verwerfen macht sie nicht rückgängig. Auch andere Verwaltungsdialoge speichern ihre ausdrücklichen Datenaktionen selbst. Die Schnellstarter-Darstellung bleibt dagegen eine widgetbezogene Vorschau bis zum Speichern.

| Widget — Verweis auf die Beschreibung |
|---|
| [Power-Widget](#power) |
| [Uhr](#clock) |
| [System](#system) |
| [Wetter](#weather) |
| [Kalender](#calendar) |
| [Webseite](#web) |
| [Wallpaper-Info](#wallpaper-info) |
| [Paketverfolgung](#packages) |
| [Twitch](#twitch) |
| [Notizen & Reminder](#notes) |
| [Pinnzettel](#pinned-notes) |
| [PriceWatch](#pricewatch) |
| [Feeds](#feeds) |
| [Aktuelle Wiedergabe](#now-playing) |
| [Zwischenablage](#clipboard) |
| [Schnellstarter](#launcher) |
| [E-Mail-Wächter](#email) |
| [Weiter](#next-wallpaper) |
| [Besuchermodus](#visitor) |

<a id="power"></a>

### Power-Widget

Konfiguriere unter **Widgets → Power-Widget** unabhängige Instanzen. Jede führt genau eine Aktion aus: **Herunterfahren, Energie sparen, Ruhezustand, Neustart, Computer sperren oder Abmelden**. Schaltflächen lassen sich hinzufügen, duplizieren, aktivieren/deaktivieren und löschen. Titel/Sichtbarkeit, Position/Fixierung, Knopf-/Symbolgröße, Farben, Stil und Hintergrunddeckkraft bis 0 % sind individuell einstellbar. Die Live-Vorschau folgt Speichern/Verwerfen; Konfigurieren oder Ziehen führt keine Aktion aus.

Die Bestätigung ist standardmäßig aktiv, nennt die Aktion und bietet Abbrechen als Vorgabe. Eine gemeinsame Ausführungssperre verhindert Mehrfachklicks über alle Instanzen. Verfügbarkeit, Rechte und Richtlinien werden geprüft; fehlender Ruhezustand wird nicht automatisch aktiviert und keine Ersatzaktion ausgeführt. Herunterfahren/Neustart/Abmelden erzwingen kein Schließen anderer Programme. Bestätigungs-/Fehlerdialoge bleiben im Monitorarbeitsbereich. Bei ausgeblendetem Titel nennt ein lokalisierter Tooltip die tatsächliche Aktion, auch wenn eine andere Anwendung aktiv ist; bei sichtbarem Titel entfällt der zusätzliche Tooltip.

<a id="snapping"></a>

### Widget-Snapping

- Widgets an Kanten und Mittellinien ausrichten oder mit 10 Pixel Abstand anordnen
- Horizontales und vertikales Einrasten funktionieren unabhängig
- DPI-gerechter Radius, Hysterese und sichtbare Hilfslinien
- **Alt** beim Ziehen deaktiviert das Einrasten vorübergehend
- Globale Ein-/Aus-Option in den Einstellungen

<a id="clock"></a>

### Uhr

Die Desktop-Uhr bietet:

-   Anzeige von Stunden und Minuten
-   Optionale Sekundenanzeige
-   Lokalisierte Datumsformatierung
-   Einstellbare Größe
-   5 wählbare visuelle Designs
-   Freie Positionierung
-   Optionale Positionssperre

Die Uhr verwendet automatisch die in Wallpaper Control ausgewählte
Sprache.

<a id="system"></a>

### System

Das System-Widget zeigt wichtige Hardware- und Systeminformationen
kompakt direkt auf dem Desktop an.

Es kann Folgendes anzeigen:

-   CPU-Auslastung
-   CPU-Temperatur
-   RAM-Auslastung
-   GPU-Auslastung
-   GPU-Temperatur
-   VRAM-Auslastung
-   Netzwerk-Downloadaktivität
-   Netzwerk-Uploadaktivität
-   Laufwerksauslastung

Das Widget enthält kompakte grafische Auslastungsbalken und bietet die
Stile **Minimal**, **Clean** und **Glow**.

Die Hardwareüberwachung läuft asynchron, damit Sensoraktualisierungen
weder Wallpaper-Übergänge noch die Reaktionsfähigkeit der Hauptanwendung
beeinträchtigen.

Mehrere ausgewählte lokale Laufwerke lassen sich einzeln anzeigen. Die Warnschwelle für freien Speicher ist einstellbar (standardmäßig 10 %); darunter wird die Anzeige rot.

<a id="weather"></a>

### Wetter

Das Wetter-Widget zeigt aktuelle Wetterinformationen direkt auf dem
Desktop an.

Es kann Folgendes anzeigen:

-   Aktuelle Temperatur
-   Gefühlte Temperatur
-   Aktuelle Wetterbedingungen
-   Luftfeuchtigkeit
-   Niederschlag
-   Windgeschwindigkeit
-   Optionale 3-Tage-Vorhersage

Die Wetterdaten werden von **Open-Meteo** bereitgestellt und benötigen
keinen API-Schlüssel.

Der Standort kann in den Einstellungen konfiguriert werden.
Wetterinformationen lassen sich automatisch in wählbaren Intervallen
aktualisieren.

Das Wetter-Widget bietet die Stile **Minimal**, **Clean** und **Glow**
und kann unabhängig positioniert und gesperrt werden.

<a id="calendar"></a>

### Kalender

Das Kalender-Widget bietet direkt auf dem Desktop eine kompakte
Übersicht über bevorstehende Termine.

Kalenderdaten werden über schreibgeschützte **iCalendar-/ICS**-Feeds
geladen.

Zu den Funktionen gehören:

-   Kalenderquellen einzeln mit eigenem Namen, eigener Farbe, Typ und
    Aktivstatus verwalten
-   Unterstützung mehrerer ICS-Kalenderquellen
-   Bestehende Kalenderquellen werden automatisch in das neue
    Quellenformat übernommen
-   Termine werden in der Farbe ihrer Kalenderquelle dargestellt
-   Termine mit Uhrzeit
-   Ganztägige Ereignisse
-   Wiederkehrende Ereignisse
-   Mehrtägige Ereignisse
-   Mehrtägige ganztägige Ereignisse werden an jedem betroffenen Tag
    angezeigt
-   Mehrere Termine am selben Tag werden gruppiert
-   Zeigt kommende Tage an, die tatsächlich Termine enthalten
-   Leere Tage werden übersprungen
-   Optionale Anzeige des Veranstaltungsorts
-   Automatische Widget-Größe anhand der angezeigten Termine
-   Einstellbare maximale Widget-Höhe
-   Scrollbarer Kalenderinhalt, sobald die eingestellte Maximalhöhe
    erreicht ist
-   Unterstützung für Mausrad, ziehbaren Scrollbalken und seitenweises
    Scrollen
-   Kopf- und Fußbereich bleiben beim Scrollen stehen
-   Einstellbares Aktualisierungsintervall
-   **Minimal**, **Clean** und **Glow**
-   Unabhängige Positionierung und Sperre

Private ICS-Adressen werden für den aktuellen Windows-Benutzer
verschlüsselt mit der **Windows Data Protection API (DPAPI)**
gespeichert.

Private Kalender-URLs werden in den Einstellungen standardmäßig
verborgen und können zum Anzeigen oder Bearbeiten gezielt eingeblendet
werden.

Wallpaper Control liest Kalender-Feeds ausschließlich und verändert
keine Kalenderdaten.

#### 🎌 Feiertagskalender

Separate ICS-Quellen können als Feiertagskalender konfiguriert werden.

Feiertagsereignisse werden visuell hervorgehoben und automatisch vor
normalen Terminen desselben Tages platziert, damit Feiertage und andere
besondere Kalendereinträge leichter erkennbar sind.

Mehrere normale Kalender- und Feiertagsquellen können im selben
Kalender-Widget kombiniert werden.

Kalenderaktualisierungen sind robust gegenüber vorübergehenden
Feed-Ausfällen. Bereits geladene Ereignisse bleiben sichtbar, wenn eine
einzelne Quelle nicht erreichbar ist, während verfügbare Feeds weiterhin
aktualisiert werden. Wallpaper Control weist darauf hin, wenn
zwischengespeicherte Kalenderdaten möglicherweise veraltet sind, und
entfernt die Warnung wieder, sobald alle konfigurierten Feeds
erfolgreich aktualisiert wurden. Zwischengespeicherte Ereignisse bleiben
für die aktuelle Anwendungssitzung erhalten.

<a id="web"></a>

### Webseite

Das Web-Widget bettet eine konfigurierte Website über **Microsoft
WebView2** direkt auf dem Desktop ein.

-   HTTP-/HTTPS-Adresse und Anzeigename werden ausschließlich im
    Widgets-Bereich konfiguriert
-   Einstellbarer Zoom und optional aktivierbare Website-Interaktion
-   Dauerhaftes Browserprofil für Cookies und Website-Sitzungen
-   Freie Größenänderung über alle Kanten und Ecken sowie Verschieben
    über die eigene Titelleiste
-   Einklappen auf eine kompakte Titelleiste und Wiederherstellen der
    vorherigen Größe ohne unnötiges Neuladen
-   Manuelles Neuladen der aktuell geöffneten Seite
-   Position, ausgeklappte Größe und Einklappzustand werden gespeichert
-   **Position/Größe fixieren** und **Website-Interaktion erlauben**
    sind unabhängig voneinander
-   Lokalisierte Lade-/Fehleranzeigen; Popups und Downloads werden
    blockiert

WebView2 verwaltet Cookies und Sitzungen in einem dauerhaften Browserprofil; auch Zugangsdaten können dort verbleiben. WallpaperControl implementiert keinen eigenen Passworttresor. Das Widget unterstützt „Desktop anzeigen“ und die Vollbildbehandlung.

<a id="wallpaper-info"></a>

### Wallpaper-Info

Das kompakte Wallpaper-Info-Widget kann den Namen des aktuellen
Wallpapers, dessen bisherige Anzeigeanzahl und die Gesamtzahl
verfügbarer Wallpaper anzeigen. Eine optionale zweite Zeile ergänzt
durchschnittliche Anzeigen, Gesamtanzeigen und Rekord. Die Schriftgröße
ist von **10--24 px** einstellbar. Dateiendungen können ausgeblendet
werden; außerdem lassen sich mehrere komma-getrennte Suffixe
ausschließlich aus dem angezeigten Namen entfernen. Lange Namen werden
automatisch gekürzt. Das Widget unterstützt **Minimal**, **Clean** und
**Glow**.

<a id="packages"></a>

### Paketverfolgung

-   Sendungsverfolgung über **Ship24**
-   Sendungen hinzufügen, umbenennen, bearbeiten und löschen
-   Detailansicht mit Status, Ereignisverlauf und verfügbarer
    Lieferprognose
-   Manuelle Aktualisierung und automatische Aktualisierung alle **15,
    30, 60 oder 120 Minuten**
-   Automatische Aktualisierungen berücksichtigen Vollbildmodus,
    Energiesuspendierung/-fortsetzung und bereits zugestellte Sendungen
-   Schutz vor parallelen Aktualisierungen und unnötigen
    Wiederholungsanfragen
-   Klare Fehleranzeigen für Zugangsdaten, Kontingent, Ratenbegrenzung
    und Netzwerkprobleme
-   Ship24-Einrichtung mit Verbindungstest; der API-Schlüssel wird für
    den aktuellen Windows-Benutzer verschlüsselt gespeichert
-   „Zuletzt aktualisiert" zeigt die letzte erfolgreiche Aktualisierung,
    auch wenn sich der Sendungsstatus nicht geändert hat
-   Lokale Trackingdaten mit Sicherung und Schutz gegen beschädigte
    Daten
-   Konfigurierbare Position, Positionssperre, maximale Höhe sowie
    **Minimal**, **Clean** und **Glow**

#### Zugestellte Sendungen & Benachrichtigungen

Zugestellte Sendungen werden in einem aufklappbaren Bereich
**Zugestellt** zusammengefasst, damit aktive Sendungen sofort sichtbar
bleiben. Zugestellte Einträge bleiben erhalten und können bei Bedarf
weiterhin aufgeklappt werden.

Optional können Benachrichtigungen bei Statusänderungen aktiviert
werden. Ein Klick auf eine Paketmeldung öffnet die zugehörigen
Sendungsdetails.

#### Amazon Logistics

Unterstützte **DE**- und **TBA**-Sendungsnummern von Amazon Logistics
werden lokal erkannt und verbrauchen keine Ship24-Abfragen. Der
eigentliche Live-Trackingstatus bleibt bei Amazon verfügbar. Diese
Sendungen können manuell als zugestellt markiert werden; die Markierung
lässt sich wieder zurücknehmen.

Eine zugestellte Sendung erscheint erst nach Mitternacht zu Beginn des nächsten Tages in der Gruppe für zugestellte Sendungen; dort bleibt sie verfügbar.

<a id="twitch"></a>

### Twitch

Das Twitch-Widget zeigt, welche Kanäle, denen du folgst, aktuell live
sind.

-   Twitch-Konto direkt mit Wallpaper Control verbinden
-   Anzeige von Profilbild, Kanalname, Kategorie, Zuschauerzahl und
    bisheriger Streamdauer
-   Klick auf einen Kanal öffnet ihn im Standardbrowser
-   Aktualisierungsintervall **1, 5, 10 oder 15 Minuten**
-   Aktualisierungen werden auf volle Minuten ausgerichtet; beim Start
    erfolgt sofort eine Abfrage
-   Getrennte Zustände für Laden, fehlende Verbindung und keinen aktuell
    live sendenden Kanal
-   Optionale Benachrichtigung, wenn ein gefolgter Kanal live geht
-   Bereits beim Start laufende Streams lösen keine Meldung aus;
    doppelte Meldungen werden verhindert
-   Profilbilder werden im Arbeitsspeicher zwischengespeichert; bei
    fehlenden Bildern erscheint eine Ersatzdarstellung
-   Konfigurierbare maximale Höhe mit Scrollfunktion
-   Unterstützt **Minimal**, **Clean** und **Glow**

Die Twitch-Anmeldung verwendet die Gerätecode-Autorisierung und
fordert nur die Berechtigung zum Lesen der gefolgten Kanäle an.

<a id="notes"></a>

### Notizen & Reminder

Unter **Wiederholung → Individuell** wählst du **Feste Termine ab Startdatum** (bisheriger Standard) oder **Intervall ab Abhaken**. Die zweite Variante berechnet den nächsten Termin aus dem tatsächlichen Erledigungstag: sieben Tage, am 10. Dezember abgehakt → 17. Dezember. Frühes wie spätes Abhaken verwenden den tatsächlichen Tag; die eingestellte Uhrzeit bleibt erhalten. Der erste Termin bleibt das eingestellte Datum. Eine unerledigte Notiz bleibt überfällig; nach dem Abhaken verschwindet sie bis zum nächsten Fälligkeitstag. Änderungen und Neustarts erhalten den berechneten Termin.

Notizen mit dem neuen Modus benötigen Notiz-Dokumentversion 5. Ältere Anwendungen lehnen dieses Format ab, statt es stillschweigend als feste Termine zu behandeln. Vor Update oder Rückwechsel eine vollständige Sicherung behalten. Ohne neuen Modus bleibt die bisherige Dokumentversion erhalten.

Erstelle, bearbeite, erledige, öffne erneut oder lösche Aufgaben mit Titel, Beschreibung und optionalem Datum/Uhrzeit. Wiederholungen sind ohne, täglich, monatlich, jährlich oder als positives Intervall in Tagen, Wochen, Monaten oder Jahren möglich. Bei festen Terminen verwendet die Berechnung das ursprüngliche Bezugsdatum, damit Monatsenden und Schaltjahre den Zeitplan nicht dauerhaft verschieben; ungültige Daten und Intervalle werden abgelehnt.

Wiederholte Aufgaben erscheinen ab Fälligkeit, überfällige bleiben bis zum Erledigen sichtbar. Danach wird der nächste zukünftige Termin geplant. Heute erledigte Aufgaben erscheinen mit Erledigungszeit in einer eigenen Gruppe. Erinnerungen können zur Fälligkeit oder 5/10 Minuten vorher erscheinen, ohne den Fokus zu stehlen; bei Vollbild werden sie zurückgehalten. Erledigen, Schließen und Später/Verschieben stehen zur Verfügung; Erinnerungs- und Verschiebestatus überleben Neustarts. Lange Inhalte scrollen unter einem festen Titel, die Maximalhöhe ist einstellbar. Lokale JSON-Daten besitzen Sicherung und Schutz beschädigter Dateien. Diese Aufgabenverwaltung ist vom [Pinnzettel](#pinned-notes) getrennt.

<a id="pinned-notes"></a>

### Pinnzettel

Aktiviere den Nachrichtenersteller unter **Widgets → Pinnzettel** und wähle **Nachricht hinterlassen …**. Mehrere unabhängige Papierzettel besitzen Handschrift, eine umgeschlagene Ecke und zufällig zugewiesene Pin-Farben. Verschiebe jeden Zettel einzeln; ein Doppelklick auf das Papier bearbeitet ihn, ein Klick auf den Pin entfernt ihn. Enter speichert beziehungsweise pinnt, Umschalt+Enter fügt einen Zeilenumbruch ein. Text wird umgebrochen und bis zu einer lesbaren Mindestgröße verkleinert; zu großer Text wird statt Abschneiden abgelehnt. Nachrichten, Positionen und Farben bleiben nach Neustarts erhalten. Die mögliche Anzahl richtet sich nach Monitor-Arbeitsflächen und Windows-DPI; weniger Platz löscht keine vorhandenen Zettel. Dies sind dauerhafte Nachrichten, keine terminierten Aufgaben.

<a id="pricewatch"></a>

### PriceWatch

- Spiele suchen und einer dauerhaft gespeicherten Beobachtungsliste hinzufügen oder daraus entfernen; Cover und Lauftext für lange Titel.
- Skalierbares Detailfenster mit Entwickler, Publisher und Erscheinungsdatum; Größe speichern und Größenänderung sperren.
- Wunschpreis pro Spiel festlegen, bearbeiten oder entfernen.
- Sieben Händler auswählen: **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store und EA Store**.
- Bis zu drei günstigste gültige Angebote im Widget, alle ausgewählten Händler im Detailfenster; Preise, Rabatte und Händlerlinks, Filter für ungültige oder abgelaufene Angebote.
- Manuelle Aktualisierung; bei Abruffehlern bleiben gespeicherte Preisstände erhalten. Automatische Wunschpreisprüfung um **08:00 und 20:00 Uhr**, solange Programm und Widget laufen; verpasste Prüfungen bei Bedarf beim Start nachholen.
- Windows-Benachrichtigungen beim Erreichen des Wunschpreises mit dauerhaft gespeicherter Duplikatunterdrückung; Überwachung und Benachrichtigungen separat konfigurierbar.
- Preisverlauf für **7, 30 und 90 Tage** mit separaten Händlerfiltern im Diagramm, geglätteten Kurven, Händlerfarben, Legende, Wunschpreislinie und Punktinformationen per Tooltip oder Tastaturauswahl.
- Gelieferte historische Preise, lokale Beobachtungen und letzten erfassten Preisstand unterscheiden; lokale Beobachtungen zusätzlich in SQLite speichern.
- Unterstützt **Minimal**, **Clean** und **Glow** sowie unterschiedliche DPI-Einstellungen.

<a id="feeds"></a>

### Feeds

- RSS- und Atom-Feeds mit Bildern und Artikelvorschau
- Mehrere Quellen verwalten; einzelne Feeds oder alle zusammen anzeigen
- Listenansicht, erstes Element hervorheben oder nur Titel anzeigen
- Zeitraumfilter: Tag, Woche, Monat oder alle Einträge
- Einstellbare Aktualisierungsintervalle und optionale Benachrichtigungen je Feed; Glockensymbol in der Verwaltung

<a id="now-playing"></a>

### Aktuelle Wiedergabe

- Cover, Titel, Interpret, Album und Fortschritt kompatibler Windows-Mediensitzungen anzeigen
- Zurück, Wiedergabe/Pause und Weiter; automatische oder manuelle Quellenauswahl
- Optional Windows-Systemlautstärke mit dem Mausrad regeln
- Cover-Erkennung und verständliche App-Namen statt technischer Paketkennungen
- Stabile Anzeige bei Titelwechseln; Ausblenden erst fünf Sekunden nach Verschwinden der Sitzung
- Bei aktiviertem Ausblenden ohne Sitzung verschwinden auch Medienfehler nach fünf Sekunden; eine neue Sitzung zeigt das Widget wieder an

<a id="clipboard"></a>

### Zwischenablage

- 5, 10, 20 oder 50 Texte **ausschließlich im RAM**; der Textverlauf wird beim Deaktivieren oder Beenden gelöscht
- Screenshots und andere unterstützte Zwischenablage-Bilder erfassen, auch mit Druck oder Win + Umschalt + S
- Proportionale Miniaturen gemeinsam mit Texten anzeigen; ein Klick kopiert Originaltext oder -bild zurück, ohne automatisch einzufügen
- Zurückkopieren erhält die Position im Verlauf; vollständigen Text ansehen, Einträge einzeln löschen oder den Verlauf leeren
- Screenshots werden unabhängig von ihrer Quelle verlustfrei als PNG lokal gespeichert
- 10, 20 oder 50 Screenshots und eine Lebensdauer von 1 Stunde, 24 Stunden, 7 Tagen oder bis zum manuellen Löschen wählen
- Screenshot-Erfassung und Behalten über Neustarts sind standardmäßig aktiviert: **20 Bilder und 24 Stunden Lebensdauer**; beides ist abschaltbar
- Abgelaufene und überzählige Screenshots werden automatisch entfernt; einzelnes Löschen entfernt auch die gespeicherte Bilddatei
- Manuelles Pausieren stoppt Texte und Bilder; beim Fortsetzen wird nichts aus der Pause nachträglich aufgenommen
- Die Erfassung läuft bei automatischer Vollbild-Pause weiter; das Widget bleibt auch bei geöffneten anderen Dialogen bedienbar
- Unterstützte Windows-Datenschutzmarkierungen werden berücksichtigt; Passwörter lassen sich nicht zuverlässig erkennen

<a id="email"></a>

### E-Mail-Wächter

Widget aktivieren, ein IMAP-Konto einrichten, Regeln hinzufügen und speichern. Mit dem Verbindungstest kannst du die Einstellungen vorher prüfen.

- Sichere Verbindung per TLS (üblicherweise Port 993) oder STARTTLS (üblicherweise Port 143); Standardports wechseln mit der Auswahl, eigene Ports bleiben erhalten
- Vollständige Absenderadresse, exakte Absenderdomain (mit oder ohne `@`) und/oder Text im Betreff prüfen; Domainregeln schließen Subdomains nicht ein
- Absender und Betreff innerhalb einer Regel müssen beide passen; jede passende aktivierte Regel kann eine Benachrichtigung auslösen
- Absender, Betreff, Empfangszeit und optionale reine Textvorschau in einem scrollbaren Widget anzeigen
- Hinweise bis zum Schließen behalten oder automatisch ausblenden; bei Vollbild optional zurückhalten, während die Überwachung weiterläuft
- Magical, Premium, Fanfare oder keinen Sound wählen und über **Vorschau** probehören
- Erkannte Desktop-Mailprogramme auswählen, mit Kennzeichnung des aktuellen Windows-Standards; andere Programme über die Dateiauswahl ergänzen
- **Postfach öffnen** holt ein vorhandenes Mailfenster nach Möglichkeit nach vorne oder startet das Programm; ohne Programmauswahl kann eine optionale HTTPS-Webmail-Adresse geöffnet werden
- Eine Website-Adresse ist nicht erforderlich. Bleiben beide Öffnen-Ziele leer, entfällt der Link
- Anmeldung mit Passwort/App-Passwort; OAuth-Anmeldung und mehrere überwachte Konten sind nicht enthalten

Der Zugriff ist schreibgeschützt: Nachrichten werden weder als gelesen markiert noch verschoben oder gelöscht. Verwende den offiziellen Servernamen des Anbieters und ein gültiges Zertifikat. Zugangsdaten sind für deinen Windows-Benutzer geschützt; es wird kein lokales Mailarchiv angelegt.

<a id="next-wallpaper"></a>

### Weiter

Das Widget **Weiter** bietet einen kompakten Desktop-Button, mit
dem sofort zum nächsten Wallpaper gewechselt werden kann.

Es bietet die Stile **Minimal**, **Clean** und **Glow**. Änderungen
werden sofort in der Live-Vorschau angezeigt, und der gewählte Stil
bleibt zwischen Anwendungssitzungen gespeichert. Die Standarddarstellung ist **Minimal**.

Es kann unabhängig von den anderen Widgets positioniert und gesperrt
werden und verwendet dieselbe Wallpaper-Wechsel- und Übergangslogik wie
die Hauptanwendung.

<a id="launcher"></a>

## Schnellstarter 2.0

Version 2.8.2 reduziert wiederholte Backup-/Recovery-Prüfungen innerhalb eines Prüfdurchlaufs und beschleunigt Strukturänderungen und Schnellstarter-Startvorbereitung. Sofortige bestätigte Speicherung, vollständige Sicherungen einschließlich Ressourcen, Integritätsprüfung und unabhängige Recovery-Checkpoints bleiben erhalten. Das Schnellstarter-Datenschema bleibt unverändert. Laufzeiten hängen von Profilgröße, Datenträger und Systemlast ab.

### Startziele und Import

Starte Programme, Windows-Verknüpfungen, Dateien, Dateisystemordner und HTTP-/HTTPS-Websites. Direkte Programme unterstützen optionale Argumente und ein Arbeitsverzeichnis; Verknüpfungen behalten ihre eingebetteten Einstellungen. Importiere per Drag & Drop vom Desktop, aus dem Explorer oder Windows-Startmenü. Einträge lassen sich bearbeiten, duplizieren, löschen und umsortieren.

### Unabhängige Widgets und Darstellung

Erstelle, aktiviere/deaktiviere, benenne um, dupliziere oder lösche Schnellstarter in der Widget-Verwaltung. Deaktivieren blendet ein Widget aus, ohne Inhalte zu löschen. Jedes besitzt Titel, Position, Breite/Höhe, Darstellung und Positionssperre. Der Titel ist ausblendbar; wähle nur Symbole oder Symbole mit Namen sowie Symbolgrößen 24/32/48/64. Automatische Anordnung und unabhängige Größen sind möglich. Die Spalteneinstellung bleibt **2–6**; ein schmales Widget kann weniger sichtbare Spalten haben und bei Bedarf scrollen. Die alte 100-Eintragsgrenze gilt im aktiven 2.0-Dokument nicht, dennoch bestehen Prüf- und Ressourcenbudgets – keine unbegrenzte Kapazitätszusage. Eine namensbezogene Sicherheitsabfrage schützt das Löschen des gesamten Widgets samt Einträgen; andere Widgets bleiben erhalten.

### Ordner und Mini-Schnellstarter

Erstelle verschachtelte Ordner ausdrücklich oder halte einen geeigneten Einzelstarter über die Mitte eines anderen, um beide zusammenzufassen. Am Rand wird stattdessen umsortiert. Ordner öffnen zusammenhängende Mini-Fensterkaskaden; navigiere zurück und ziehe Inhalte zwischen Ebenen. Ordner lassen sich bearbeiten, duplizieren und löschen; beim Löschen können die Inhalte im Elternordner erhalten bleiben. **Nur ein durch tatsächliches Entfernen/Verschieben von zwei auf einen Eintrag reduzierter Ordner wird aufgelöst** und der letzte Eintrag nach oben übernommen. Leere oder schon einteilige Ordner werden beim Laden, Hinzufügen oder Kopieren nicht automatisch aufgelöst.

Minis bewegen sich in etwa 180 ms mit weichem Zoom, Ein-/Ausblenden und Trichtereffekt vom eigenen Ordnersymbol zur endgültigen Position und zurück. Das gilt für jede verschachtelte Ebene. Beim Ordnerwechsel endet erst die alte Schließanimation, danach öffnet das zuletzt gewählte Ziel. Esc oder Außenklick brechen vorgemerkte Öffnungen ab. Der Fokus des Hauptfensters bleibt erhalten. Automatisches Aufklappen während Drag & Drop bleibt unmittelbar; die Windows-Einstellung für Menüanimationen wird berücksichtigt.

### Multistarter

Ein Klick startet eine geordnete Liste asynchron, ohne die Oberfläche zu blockieren. Ziehe Ziele in den Editor; bearbeite, dupliziere, entferne oder verschiebe Startaufträge per Drag & Drop. Jeder Auftrag hat eine Wartezeit danach, außer der letzte. Auch behandelte Fehler/übersprungene Aufträge berücksichtigen die Wartezeit, sofern die Sequenz fortgesetzt wird. Standard ist Fortsetzen bei Fehlern; Abbruch bei Fehlern ist wählbar. Fortschritt, Kurzinfos und Ergebnisübersicht zeigen gestartete, übersprungene, fehlgeschlagene und nicht ausgeführte Aufträge. Mehrfachklick startet dieselbe Sequenz nicht parallel; unabhängige Sequenzen können gleichzeitig laufen. Bearbeitungen wirken im nächsten Lauf. Beim Löschen des besitzenden Widgets oder Beenden werden ausstehende Starts/Wartezeiten abgebrochen, **bereits gestartete Programme nicht beendet**.

Für neue Aufträge ist Überspringen laufender Programme aktiv. Zuverlässige Prüfung ist auf direkte EXE-Pfade begrenzt; Argumente/Profile werden nicht verglichen, Verknüpfungs-Prozessidentitäten nicht erraten. Bei fehlendem Zugriff oder unbekanntem Zustand wird gestartet statt vermeintlich übersprungen.

### Drag & Drop und Umwandlungen

Ziehe innerhalb eines Widgets, zwischen Ordnern/Minis oder unabhängigen Widgets. Ohne Zusatztaste wird verschoben, **Strg** kopiert, **Esc** bricht ab. Strg kann während des Ziehens gewechselt werden; die Rückmeldung unterscheidet Kopieren und Verschieben. Verschachtelte Ordner und Multistarter werden vollständig mit unabhängigen Identitäten kopiert; unveränderliche Symbole/Verknüpfungsressourcen dürfen gemeinsam verwendet werden. Das Herausverschieben zwischen Widgets und Umwandlungen eines beschäftigten Quellwidgets sind während seiner Multistart-Sequenz gesperrt; Kopieren ist eine getrennte Aktion und beendet den Lauf nicht.

Lagere einen Ordner als eigenständigen Schnellstarter aus oder übernimm einen Schnellstarter als Ordner in einem anderen. Inhalte und relevante Darstellung bleiben erhalten; die Zielposition kann neu gewählt werden. Auch leere und einteilige Ordner/Widgets sind gültige Umwandlungen und werden dadurch nicht abgeflacht. Die Quelle wird erst nach Erfolg entfernt.

### Symbole und Namen

Programmsymbole werden automatisch erkannt. Website-Symbole werden heruntergeladen und lokal zwischengespeichert, bei fehlendem Symbol erscheint ein Ersatz. Wähle PNG, JPG, ICO oder WEBP; importierte Bilder und Verknüpfungen werden als lokale Kopien verwaltet. Nutze die Symbolvorschau und optionale Website-Namensvorschläge, ohne eigene Namen zu überschreiben. Automatische Symbole/Namen erfordern Netzwerkanfragen; siehe [Datenschutz](#privacy).

<a id="android"></a>

## Android Remote

WallpaperControl Remote **1.1.7** benötigt Android 12+ auf ARM64; die Oberfläche ist derzeit Deutsch. Installiere die APK als Update ohne vorherige Deinstallation, wenn die Kopplung erhalten bleiben soll.

Aktiviere am PC WallpaperControl Remote unter Allgemein und wähle einen privaten physischen Netzwerkadapter; der lokale HTTPS-Server ist standardmäßig deaktiviert. Kopple per QR-Code, vergleiche die Codes und bestätige am PC. Eine begrenzte optionale Windows-Firewallregel ist verfügbar. Geräte lassen sich umbenennen, widerrufen und mit Berechtigungen versehen; das Deaktivieren des Besuchermodus benötigt ein eigenes Recht.

Steuere Besuchermodus, Pause/Fortsetzen, nächstes Bild, Intervall, Zufall, Anzeige und konfiguriertes Video. Der Zustand wird mit dem PC synchronisiert; Kopplung und Wiederverbindung überstehen Netzwerk-/Hostunterbrechungen. Lokale Suche, manuelle Adresshilfe, Diagnose und Lizenzen sind vorhanden. Android-Widgets in 1×1 und 2×1 aktivieren den Besuchermodus; zum Deaktivieren sind aktueller Zustand, Berechtigung und Bestätigung nötig. Offline-/unbekannte/veraltete Zustände werden angezeigt, fehlgeschlagene Befehle nicht blind wiederholt.

TLS-Zertifikatsbindung und individuelle Gerätezugänge schützen die Verbindung. Windows-Geheimnisse verwenden DPAPI, Android-Zugänge SecureStorage/Keystore. Dies ist Steuerung im lokalen Netzwerk, kein Cloud-Fernzugriffsdienst.

<a id="statistics"></a>

## Statistiken

Wallpaper Control führt dauerhafte Statistiken über die durch die
Diashow angezeigten Wallpaper.

Das Statistik-Dashboard kann Folgendes anzeigen:

-   Gesamtzahl der Anzeigen jedes Wallpapers
-   Wann ein Wallpaper zuletzt angezeigt wurde
-   Anteil der Anzeigen und Beliebtheitsrang
-   Statistiken für Heute, Gestern, die letzten 7 Tage und die letzten
    30 Tage
-   Am häufigsten und am seltensten angezeigte Wallpaper
-   Durchschnittliche Anzahl der Anzeigen
-   Gleichmäßigkeit der Verteilung
-   Durchschnittliche Wiederkehrzeit
-   Ein Top-10-Diagramm
-   Wallpaper, die noch nie oder seit längerer Zeit nicht mehr angezeigt
    wurden

Statistiken werden lokal gespeichert und bleiben nach einem Neustart der
Anwendung erhalten.

Statistiken werden vor schreibenden Startverbrauchern geladen. Vorhandene Tracking-Anfänge bleiben erhalten; frühere Zeiträume werden nicht erfunden. Bei beschädigter Hauptdatei kann eine gültige Sicherung geladen werden; ein Hinweis warnt vor möglicherweise fehlenden jüngeren Zählern. Beschädigte Originale werden geschützt. Sind beide Quellen unlesbar/ungültig, bleiben Statistiken nicht verfügbar und Schreibzugriffe gesperrt, statt einen leeren Stand darüberzuschreiben. Speicherfehler werden gemeldet; jüngere Änderungen können noch im Speicher liegen. Einzelentfernung und Zurücksetzen erfordern eine Bestätigung. Verlorene Historie wird nicht automatisch rekonstruiert; eine Sicherung garantiert nicht in jedem Fall Wiederherstellung.

<a id="windows"></a>

## Windows-Integration und Hotkeys

Das Hauptfenster trennt Wallpaper, Widgets, Einstellungen und Über. Wähle System-, helles oder dunkles Design, passe die Transparenz an und stelle die gespeicherte Fensterposition wieder her. Das Fenster hat eine feste, DPI-skalierte Größe und lässt sich minimieren. Der Traybetrieb hält die Anwendung aktiv; bei „In den Tray schließen“ blendet X nur aus. Doppelklick auf das Tray-Symbol stellt das Fenster wieder her, Beenden stoppt vollständig.

Optionaler Windows-Autostart und der Standarddateimanager werden unterstützt. Pro Windows-Benutzer läuft eine primäre Instanz. Beim Beenden wird die native Windows-Wallpaperverwaltung wiederhergestellt.

Globale Hotkeys steuern Weiter, Pause/Fortsetzen, Öffnen des aktuellen Bildorts und Aussortieren. Sie sind anpassbar/deaktivierbar; doppelte Zuweisungen und gescheiterte Windows-Registrierungen werden gemeldet. Standard für Aussortieren ist Strg+Alt+Umschalt+R. Der letzte Wallpaper-Verlauf gilt nur für die Sitzung, bietet Bildöffnung und Vorschau und wird beim vollständigen Beenden geleert.

Windows-Neustart, Herunterfahren und Abmelden laufen nicht mehr durch den gewöhnlichen asynchronen Tray-Schließpfad, der das Sitzungsende unbeabsichtigt verhindern konnte. Bricht Windows den Vorgang ab, läuft WallpaperControl weiter. Erst beim bestätigten Sitzungsende werden Fensterposition/Statistik gesichert und Launcher-/Medienarbeit geordnet beendet, ohne offene Einstellungsentwürfe zu übernehmen oder blockierende Statistikdialoge anzuzeigen. Andere Programme können weiterhin das Herunterfahren verhindern; erzwungenes Prozessende und Hardwarefehler sind nicht verlustfrei abzusichern.

<a id="reject-history"></a>

### Wallpaper aussortieren

Gefällt dir das aktuell angezeigte Wallpaper nicht?

Wallpaper Control wechselt zunächst zum nächsten Wallpaper und wartet,
bis der Wechsel abgeschlossen ist, bevor das unerwünschte Bild in einen
Ordner `Aussortiert` verschoben wird. Während bereits ein
Wallpaper-Übergang läuft, ist das Aussortieren vorübergehend
deaktiviert. So wird verhindert, dass das aktuell angezeigte Bild
verschoben wird, bevor der Übergang beendet ist.

Das Ziel kann entweder innerhalb des aktuellen Wallpaper-Ordners liegen
oder als globaler Aussortierordner konfiguriert werden.

Versehentlich das falsche Bild aussortiert? Die letzte Aussortierung
kann während der aktuellen Sitzung rückgängig gemacht werden.

<a id="external-control"></a>

### Externe Steuerung

Wallpaper Control kann während des Betriebs Befehle von externen
Anwendungen, Skripten, Verknüpfungen oder Desktop-Tools empfangen.

#### Nächstes Wallpaper

Folgender Befehl wird unterstützt:

``` text
WallpaperControl.exe --next
```

Dadurch wird eine Anfrage an die laufende Wallpaper-Control-Instanz
gesendet und sofort zum nächsten Wallpaper gewechselt.

Wallpaper Control läuft für den aktuellen Windows-Benutzer als einzelne
Instanz. Ein erneuter normaler Start bringt das vorhandene Hauptfenster
in den Vordergrund. Die Befehlskommunikation wie `--next` ist auf den
aktuellen Benutzer beschränkt. Fehlerhafte, übergroße oder festhängende
Anfragen werden abgewiesen, ohne nachfolgende Befehle zu blockieren.

Externe Anfragen verwenden dieselbe Diashow-, Zeitplan- und
Übergangslogik wie direkt in Wallpaper Control ausgelöste
Wallpaper-Wechsel.

Dadurch lässt sich Wallpaper Control in eigene Skripte, Launcher,
Automatisierungstools oder andere Desktop-Anwendungen integrieren, ohne
das Hauptfenster zu öffnen.

#### Status des Uhr-Widgets

Externe Anwendungen können durch Auslesen des folgenden Schlüssels
feststellen, ob die native Wallpaper-Control-Uhr aktiviert ist:

``` text
HKEY_CURRENT_USER\Software\WallpaperControl
```

Registry-Wert:

``` text
ClockWidgetEnabled
```

Werte:

``` text
0 = Natives Uhr-Widget deaktiviert
1 = Natives Uhr-Widget aktiviert
```

Dadurch können externe Anwendungen oder Desktop-Tools ihr Verhalten
daran anpassen, ob die native Uhr von Wallpaper Control aktiviert ist.

Der Registry-Wert entspricht der gespeicherten Widget-Einstellung.
Vorschauänderungen bei geöffnetem Einstellungsfenster werden erst beim
Speichern der Einstellungen dauerhaft übernommen.

<a id="updates"></a>

### Update-Prüfung

Wallpaper Control kann GitHub Releases auf neuere Versionen prüfen, ohne
dem Benutzer die Kontrolle über Updates abzunehmen.

-   Manuelle Update-Prüfung in den Einstellungen verfügbar
-   Optionale automatische Prüfung bei jedem Start von Wallpaper Control
-   Solange die Anwendung durchgehend läuft, wird die automatische
    Prüfung alle 24 Stunden wiederholt
-   Eigene Update-Dialoge zeigen die installierte und die neueste
    verfügbare Version
-   Bei einer verfügbaren neueren Version kann die Release-Seite direkt
    geöffnet werden
-   Automatische Update-Prüfungen können in den Einstellungen
    deaktiviert werden
-   Wallpaper Control **lädt oder installiert Updates niemals
    automatisch**

Ist bereits die aktuelle Version installiert, bleiben automatische
Prüfungen unauffällig. Manuelle Prüfungen geben immer eine Rückmeldung.

<a id="notifications"></a>

## Benachrichtigungen

Benachrichtigungstöne sind **für Twitch, Paketverfolgung, Feeds und Notizen & Reminder getrennt** einstellbar. Zur Auswahl stehen zusätzliche Töne, Windows-Standard und Aus. Twitch-Meldungen nennen den Kanal direkt, etwa „Gronkh ist jetzt live“.

Wallpaper Control verwendet ein gemeinsames Benachrichtigungssystem für
Notizen & Reminder, Paketverfolgung, Feeds und Twitch.

Treffen mehrere Twitch- oder Paketmeldungen
gleichzeitig ein, werden sie nacheinander mit der jeweils passenden
Klickaktion angezeigt. Nicht mehr sinnvolle Meldungen in der
Warteschlange verfallen nach zwei Minuten.

<a id="requirements"></a>

## Systemanforderungen

- **Windows x64:** Installer mindestens Windows 10 Version 1809 (Build 17763). Windows 11 wurde geprüft; Windows 10 wird angestrebt, wurde für diesen Release aber nicht persönlich geprüft. Keine universelle Hardware-/Monitor-/DPI-Garantie.
- .NET 10 ist enthalten; keine separate .NET-Runtimeinstallation nötig.
- Das Web-Widget benötigt Microsoft Edge WebView2 Runtime; eine fehlende Laufzeit wird gemeldet. Sie ist nicht mit der enthaltenen .NET-Laufzeit gleichzusetzen.
- Die Standard-Videoengine verwendet die festgelegte mitgelieferte native Laufzeit; Grafiktreiber/Codecs und Hardware beeinflussen Wiedergabe und Sensoren.
- Installation für den aktuellen Windows-Benutzer ohne Administratorrechte. Einzelne Hardwaresensoren oder optionale Firewallkonfiguration können zusätzliche Rechte benötigen.
- Android Remote: Android 12+ (API 31), ARM64, Zugriff auf den PC im lokalen Netzwerk.

<a id="install"></a>

## Installation und Upgrade

1. Lade den **Windows-x64-Installer des aktuellen Releases** über die obigen Links herunter; vergleiche bei Bedarf SHA-256.
2. Beende alle laufenden Kopien über das Tray. X kann nur ausblenden.
3. Starte Setup für deinen Windows-Benutzer; eine Desktop-Verknüpfung ist optional.
4. Starte aus dem Startmenü oder per Verknüpfung. Der Start nach Setup ist optional und standardmäßig nicht ausgewählt.

Installationsort: `%LOCALAPPDATA%\Programs\Wallpaper Control`. Die stabile Installer-Identität ermöglicht Updates derselben Installation. Einstellungen und Statistiken bleiben erhalten; aktivierter Autostart wird auf die installierte EXE umgestellt, ein fehlender/leerer Eintrag bleibt deaktiviert. Neue Benutzer aktivieren Autostart in der Anwendung. Die Deinstallation entfernt Programmdateien/Verknüpfungen und nur den noch zugehörigen Autostart, erhält aber Benutzereinstellungen/Statistiken. Portable Ordner werden nicht gelöscht. Vor dem Upgrade vollständiges Profil sichern; Übernahme und Rückwechsel siehe [Wiederherstellung](#recovery).

<a id="recovery"></a>

## Datensicherheit und Schnellstarter-Wiederherstellung

Gesunde vorhandene 2.0-Daten öffnen ohne erneute Migration. Altbestandsübernahme erfolgt nach Prüfung/Bestätigung und erhält geschützte Originale sowie lokale Sicherungen. Strukturänderungen werden nach erfolgreicher Bestätigung durch die Anwendung sofort gespeichert. Lösche keine Wiederherstellungsbelege oder verwalteten Ressourcen, um Warnungen zu umgehen.

Der Wiederherstellungsassistent diagnostiziert widersprüchliche Daten und bietet, soweit vorhanden, geeignete geprüfte Wiederherstellungspunkte. Prüfe den Zielzustand und bestätige die Wiederherstellung ausdrücklich; unklare/fremde Belege bleiben gesperrt. Bewahre eine vollständige Sicherung von Einstellungen, Ressourcen und Wiederherstellungsdateien auf. Keine absolute Datenverlustfreiheit oder universelle Wiederherstellbarkeit zugesagt.

Alte Releases können neue Ordner, Multistarter, unabhängige Widgets und Checkpoints nicht allgemein abbilden. Eine alte EXE zu starten ist **kein verlustfreier Downgrade**. Ein Rückwechsel braucht eine passende vollständige Sicherung und gesonderten Ablauf; spätere Änderungen können verloren gehen. Alte Programmdateien nicht mit neuen Daten mischen und Daten nicht automatisch zurücksetzen.

<a id="privacy"></a>

## Datenschutz

Für lokale Desktopfunktionen ist kein zentraler WallpaperControl-Zugang nötig. Optionale Dienste besitzen eigene Zugangsvoraussetzungen. Daten liegen beim aktuellen Windows-Benutzer; lokale Speicherung bedeutet **nicht**, dass alles verschlüsselt ist oder offline arbeitet.

- **Einstellungen und Inhalte:** Registry/Anwendungsdaten enthalten Widgetkonfiguration, Schnellstarter-Ziele, verwaltete Symbole/Verknüpfungen, Sicherungen, Pinnzettel, Notizen/Reminder, Statistiken, Paket-/Preisdaten und Benachrichtigungshistorie. Sicherungen können sensibel sein. Pinnzettel und Notizen haben getrennte lokale Speicher.
- **Zwischenablage:** Text nur im RAM, Screenshots als lokale PNGs mit einstellbarer Lebensdauer/Aufbewahrung. Aufnahme und Neustartaufbewahrung sind standardmäßig aktiv (20 Bilder, 24 Stunden). Unterstützte Windows-Datenschutzflags werden beachtet, Passwörter sind nicht zuverlässig erkennbar. Einträge löschen entfernt die zugehörigen gespeicherten Bilder.
- **PriceWatch:** authentifizierte Anfragen gehen an `https://api.nightmahr.de/`; Antworten kennzeichnen IsThereAnyDeal als Preisquelle. Suchbegriffe, Spiel-IDs sowie Händler-/Historienauswahl werden an diesen Dienst gesendet, Cover ggf. von gelieferten Bildhosts geladen. Der Desktop fragt Preise nicht direkt bei allen sieben Händlern ab. Zugangsdaten sind für den Windows-Benutzer geschützt; Beobachtungen/Historien liegen lokal, auch in SQLite.
- **Feeds:** konfigurierte RSS-/Atom-Adressen und Artikelbildhosts erhalten Anfragen. Vorschaubilder liegen im Arbeitsspeicher, Benachrichtigungshistorie lokal. Feed-/Artikelinhalte werden nicht allein durch das lokale Widget privat.
- **Wetter:** Open-Meteo erhält konfigurierte/gesuchte Ortsangaben, ohne API-Schlüssel.
- **Kalender:** lesende Anfragen an konfigurierte ICS-URLs. Private Quelladressen sind durch Windows-DPAPI geschützt; Termine können sitzungsweise zwischengespeichert bleiben. Anbieter erhalten die Anfragen.
- **Twitch:** direkte OAuth-/Geräteautorisierung und Twitch-API-/Bildanfragen lesen gefolgte Live-Kanäle. Tokens sind benutzerbezogen geschützt; bei Bedarf Verbindung/Zugriff widerrufen.
- **Pakete:** Ship24 erhält unterstützte Trackinganfragen und den geschützten konfigurierten API-Zugang. Unterstützte Amazon-Logistics-DE/TBA-IDs werden lokal eingeordnet, ohne Ship24-Anfrage; Live-Details öffnen Amazon im Browser.
- **Web:** WebView2 ruft konfigurierte Website und Drittressourcen ab und behält ein lokales Browserprofil für Cookies/Sitzungen. Keine Anonymität oder Abwesenheit von Zugangsdaten annehmen. Die Anwendung implementiert keinen eigenen Passworttresor. Popups, Downloads und Berechtigungsanfragen sind blockiert.
- **Updates und Schnellstarter:** optionale Updatesuche kontaktiert GitHub, ohne automatische Installation/Downloads. Automatische Website-Symbole/Namensvorschläge kontaktieren eingegebene Seiten und mögliche Bildhosts; importierte Bilder sind lokale Kopien.
- **E-Mail-Wächter:** verbindet mit dem konfigurierten IMAP-Server; Passwort/App-Passwort ist benutzerbezogen geschützt. Passende Nachrichten können angezeigt/gemeldet werden, werden aber auf dem Server nicht verändert und nicht als lokales Mailarchiv gespeichert. Synchronisationsstände/Regeln liegen lokal. Kein OAuth-/Mehrkontenversprechen.
- **Android Remote:** ausdrücklich aktivierter lokaler HTTPS-Server, Suchverkehr und gekoppelte Geräte tauschen Befehle/Zustand aus. Windows-DPAPI und Android SecureStorage/Keystore schützen gespeicherte Geheimnisse; Netzwerk- und Firewallauswahl bleiben zu beachten.
- **Diagnose:** lokale Logs/Exporte können trotz gezielter Redigierung Pfade, technischen Zustand und Fehlerdetails enthalten. Vor dem Teilen prüfen; kein automatischer öffentlicher Upload zugesagt.

- **Power-Widget:** speichert seine Konfiguration lokal und führt die gewählte Windows-Aktion nur über den Ausführungs-/Bestätigungsablauf aus. Konfiguration und Vorschau lösen keine Systemaktion aus.

<a id="languages"></a>

## Sprachen

Desktopoberfläche und Widgettexte unterstützen **Deutsch, Englisch, Französisch, Spanisch und Japanisch**. Die Sprache wird in den Einstellungen gewählt; Datums-/Textformatierung folgt ihr soweit unterstützt. Android 1.1.7 bleibt separat deutschsprachig.

<a id="development"></a>

## Entwicklung und weiterführende Dokumentation

C# / .NET 10 / Windows Forms, native Windows-/COM-Integration und WebView2. Quellcode und Beiträge sind willkommen.

- [Prüf- und Analyzerhinweise](TESTING.md), [Regressionsharness](WallpaperControl.RegressionTests/README.md).
- [Installerbau und isolierte Installationsprüfungen](installer/README.md).
- [Schnellstarter-Anforderungen und Nachweise](docs/QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [Architektur](docs/QUICKLAUNCHER_20_ARCHITECTURE.md), [Release-Prüfung](docs/RELEASE_2_8_1_REPORT.md).
- [Changelog](CHANGELOG.md), [Release Notes](docs/release-notes-2.8.2.md), [README-Bestandsprüfung](docs/README_2_8_0_AUDIT_REPORT.md). Historische Berichte behalten ihren damaligen Umfang; sie sind keine aktuelle Funktionsbeschreibung.

<a id="diagnostics"></a>

### Diagnose

Logs liegen unter `%APPDATA%\WallpaperControl\Logs` (`wallpaper-control.log`, mit Rotation). Wallpaperdiagnosen lassen sich zur Fehlersuche aus der Anwendung exportieren. Technischer Zustand kann persönliche Pfade enthalten; vor dem Weitergeben prüfen. Protokollierung ersetzt keine Datenschutzprüfung.

<a id="license"></a>

## Lizenz

Copyright © 2026 Yasmin Mahr. Kostenlos und quelloffen unter **GNU GPL v3.0-only**, siehe [LICENSE](LICENSE). Drittanbieter und mitgelieferte Video-Laufzeit besitzen eigene enthaltene Lizenz-/Hinweis- und Quellmaterialien.
