# 🖼️ Wallpaper Control

> **2.8.0 veröffentlicht / published:** [GitHub release](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0).


🌐 **Sprache:** [English](README.md) · [Deutsch](README.de.md) ·
[Français](README.fr.md) · [Español](README.es.md) ·
[日本語](README.ja.md)

**Wallpaper Control** ist ein schlankes Windows-Programm zur Verwaltung
und Anzeige von Desktop-Wallpaper-Diashows mit präziser Zeitsteuerung,
animierten Übergängen, Statistiken, nativen Desktop-Widgets und
zusätzlichen Komfortfunktionen.

Es erweitert die standardmäßige Windows-Wallpaper-Funktion um eine
eigene, an der Uhrzeit ausgerichtete Diashow-Engine, direkt auf dem
Desktop gerenderte Übergangseffekte und optionale Desktop-Widgets. Dabei
integriert es sich sauber in den Windows-Desktop und stellt beim Beenden
der Anwendung die native Wallpaper-Verwaltung von Windows wieder her.

**Aktuelle Version: v2.8.0 · Android-Remote-App: v1.1.7**

[Windows x64 2.8.0](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/WallpaperControl-2.8.0-Setup-x64.exe) · [SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/SHA256SUMS.txt) · [Manifest](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/RELEASE-MANIFEST.json) · [Release Notes EN/DE](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0)



## ✨ Neu in 2.8.0 — Schnellstarter 2.0

- Mehrere unabhängige Schnellstarter mit eigenen Titeln, Positionen, Größen und Darstellungen. Titel bei Bedarf ausblenden; nur Symbole oder Symbole mit Namen anzeigen.
- Programme, Windows-Verknüpfungen, Dateien, Ordner und HTTP-/HTTPS-Websites in Ordnern und Unterordnern organisieren. Mini-Schnellstarter öffnen sich als zusammenhängende Navigationskaskade.
- Multistarter führen mehrere Startaufträge geordnet mit individuellen Wartezeiten aus. Direkte Programme unterstützen Argumente und Arbeitsverzeichnis. Bei neuen Aufträgen ist „Bereits laufendes Programm überspringen“ standardmäßig aktiv; bei unbekanntem Zustand wird gestartet.
- Einträge innerhalb eines Schnellstarters, zwischen seinen Minis und zwischen unabhängigen Widgets ziehen: ohne Taste verschieben, mit **Strg** kopieren, mit **Esc** abbrechen. Strg kann während des Ziehens geändert werden. Ordner und Multistarter werden vollständig kopiert.
- Ordner als eigenständige Widgets auslagern oder Widgets als Ordner in einen anderen Schnellstarter verschieben.
- Bestehende Schnellstarter werden über den integrierten Übernahmeablauf erhalten. Geschützte Originale, Sicherungen und ein Wiederherstellungsassistent verbessern die Datensicherheit; eine angeforderte Übernahme bitte prüfen und bestätigen. Unklare Bestände werden nicht still verworfen.
- **Wichtige Fehlerkorrektur:** Statistiken werden vor den schreibenden Startverbrauchern geladen. Vorhandene Statistiken und Tracking-Anfänge bleiben erhalten; bereits verlorene Historie wird **nicht** rekonstruiert.

**Vor dem Upgrade:** über das Tray beenden und eine vollständige Profilsicherung behalten. Alte Programmstände können neue Ordner, Multistarter, Widgets und Recovery-Checkpoints nicht verlustfrei abbilden. Ein Start von 2.7.0 ist kein sicherer Downgrade; ein Rückwechsel benötigt eine passende vollständige Sicherung und einen gesonderten Ablauf. Android Remote bleibt **1.1.7**; kein Android-Update erforderlich.

Version 2.8.0 ist veröffentlicht und unabhängig per Download verifiziert. [Vorbereitete deutsche/englische Release Notes](docs/release-notes-2.8.0.md). Die folgenden 2.7.0-Links bleiben als historische Release-Downloads erhalten.

## Bisherige Veröffentlichung: 2.7.0

- **Pinnzettel:** Mehrere unabhängige Nachrichten auf buttergelbem Papier mit eingerollter Ecke, Handschrift und zufällig zugewiesenen Pin-Farben hinterlassen.
- **Direkt vom Desktop schreiben:** Unter **Widgets → Pinnzettel** das Nachrichten-Widget einschalten und **Nachricht hinterlassen …** wählen. Der Dialog übernimmt Minimal, Clean oder Glow sowie das App-Design.
- **Lesbar und dauerhaft:** Automatischer Zeilenumbruch und Schriftanpassung bis zu einer lesbaren Mindestgröße. Enter pinnt an, Umschalt+Enter fügt einen Zeilenumbruch ein. Nachrichten, Positionen und Farben bleiben nach Neustarts erhalten.
- **Unabhängig bedienen:** Jeden Zettel verschieben, per Doppelklick auf das Papier bearbeiten oder mit einem Klick auf den Pin abnehmen. Die Obergrenze richtet sich nach der Arbeitsfläche aller Monitore und der Windows-Skalierung; bei weniger Bildschirmfläche bleiben vorhandene Zettel erhalten.
- Android Remote bleibt bei **1.1.7**; die unveränderte, bereits abgenommene APK ist enthalten.

**Prüfung von 2.7.0:** 6.317 Desktop-Regressionsprüfungen, 109 Pinnzettel-Prüfungen, 102 Remote-Prüfungen und 84 isolierte Installerprüfungen erfolgreich.

[Windows-x64-Installer](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl-2.7.0-Setup-x64.exe) · [Android-APK 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [SHA-256-Prüfsummen](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/SHA256SUMS.txt) · [Release Notes](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.7.0)

**Android einrichten:** Android 12 oder neuer, ARM64. Die APK ohne vorherige Deinstallation als Update installieren. Am PC unter **Einstellungen → Allgemein → WallpaperControl Remote** den privaten Netzwerkadapter freigeben und per QR-Code koppeln. Anschließend im Widget-Auswahldialog des Handys eine Variante hinzufügen. Android kann Hintergrundaktualisierungen verzögern; die Statusanzeige trägt einen Zeitstempel. Bei unbekanntem oder veraltetem Zustand aktiviert ein Tipp ausschließlich, statt blind auszuschalten. [Einrichtungsanleitung](https://github.com/yasmin78-gif/WallpaperControl/blob/v2.7.0/docs/REMOTE_PRODUCTION_GUIDE.md).

## 📱 WallpaperControl Remote für Android

Der integrierte HTTPS-Server ist standardmäßig deaktiviert und erfordert die bewusste Auswahl eines privaten physischen Netzwerkadapters. Bei der Einrichtung ist eine optional eng begrenzte Windows-Firewallfreigabe möglich. QR-Code scannen, Vergleichscodes prüfen und am PC bestätigen. Geräte am PC umbenennen, Rechte ändern oder Zugriff entziehen; zum Ausschalten des Besuchermodus ist ein eigenes Recht erforderlich.

Die dunkle Kartenoberfläche steuert Besuchermodus, Pause/Fortsetzen, nächstes Bild, Intervall, Zufallsreihenfolge, Darstellung und hinterlegtes Video. Einen Zurück-Button gibt es nicht. Der Live-Zustand wird zwischen PC und verbundenen Geräten synchronisiert. Kopplungen bleiben über Neustarts erhalten; nach Host-Neustart oder WLAN-Unterbrechung erfolgt eine automatische Wiederverbindung. Lokale PC-Erkennung, manuelle Adresshilfe, Diagnose und Lizenzanzeige sind enthalten.

### Native Android-Besuchermodus-Widgets

**Kompakt 1×1** und **Schalter 2×1** sind unabhängig auswählbar. Ein Tipp aktiviert explizit den Besuchermodus, auch bei beendetem App-Prozess. Ausschalten erfordert einen frisch bestätigten Aktivzustand, Berechtigung und Sicherheitsbestätigung in einem separaten Dialog; Rechte und Serverzustand werden danach erneut geprüft. Alle Widget-Instanzen aktualisieren sich gemeinsam und zeigen Lade-, Fehler-, Offline- und veraltete Zustände. Mehrfachtipps führen nicht zu parallelen Befehlen; fehlgeschlagene Offlinebefehle werden nicht nachgeholt. Rückmeldung: „Besuchermodus aktiv. Zum Ausschalten erneut tippen.“ Beim Wechsel in den Hintergrund bleibt der Status ohne Verlängerung seiner Gültigkeit erhalten. Der NSD-Listener-Absturz beim Beenden der PC-Suche wurde behoben; kleine Layouts und Zeitangaben wurden an die tatsächlichen Pixel-Widgetgrößen angepasst.

### Sicherheit und Release-Prüfungen

HTTPS und WebSocket verwenden TLS-SPKI-Pinning und individuelle Geräteauthentifizierung. Zugangsdaten werden durch Windows-DPAPI beziehungsweise Android SecureStorage/Keystore geschützt. Anfragen sind begrenzt; Zeitlimits und Befehls-Deduplizierung verhindern unnötige Wiederholungen. Unklar ausgeführte Befehle werden nicht automatisch wiederholt. Die signierte APK verwendet einen dauerhaften Update-Schlüssel. Windows-Installer und APK werden mit einzelnen und gemeinsamen SHA-256-Prüfsummen veröffentlicht.

Prüfung des bisherigen Releases 2.6.1: **6.302 Desktop-Regressionstests, 102 Remote-Prüfungen, 15 Android-Packagingprüfungen und 84 Installerprüfungen** erfolgreich. Echte Pixel-Tests umfassten Kaltstart, Statusrückmeldung beider Widgets und den vollständigen Aktivierungs-/Deaktivierungsablauf. Alle fünf README-Sprachen, Einrichtungsanleitungen und technischen Berichte wurden aktualisiert.

## ✨ Funktionen

-   🛡️ **Besuchermodus**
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

-   🖼️ **Wallpaper-Diashow-Steuerung**
    -   Wallpaper-Ordner auswählen
    -   Diashow-Intervall ändern
    -   Zufällige Reihenfolge aktivieren oder deaktivieren
    -   Sofort zum nächsten Wallpaper wechseln
    -   Hervorgehobene Aktion **Nächstes Wallpaper** für schnelleren
        Zugriff
    -   Eigener Bereich für das aktuelle Wallpaper mit Schnellaktionen
        und Tooltip für den vollständigen Pfad
    -   Diashow pausieren und fortsetzen
    -   Automatische Pause bei aktiven Vollbildanwendungen, auch auf
        zusätzlichen Monitoren
    -   Manuell gesetzte Diashow-Pausen bleiben unabhängig davon
        erhalten
    -   Aktuelles Wallpaper anheften
-   🎬 **Wallpaper-Übergangseffekte**
    -   Weiche Übergänge, die direkt auf dem Windows-Desktop gerendert
        werden
    -   Wipe mit wählbarer Richtung: Links, Rechts, Oben, Unten oder
        Zufällig
    -   Slide mit wählbarer Richtung: Links, Rechts, Oben, Unten oder
        Zufällig
    -   Fade
    -   Zoom mit In- und Out-Varianten
    -   Split
    -   Curtain
    -   Der Zufallsmodus wählt bei jedem Wallpaper-Wechsel einen anderen
        Effekt und variiert, sofern zutreffend, auch Richtung oder
        Zoom-Modus
    -   Einstellbare Übergangsdauer
    -   Desktop-Symbole und Desktop-Tools bleiben über der
        Übergangsebene sichtbar
-   🕐 **Native Desktop-Widgets**
    -   Feeds-Widget für RSS-/Atom-Artikel, Vorschauen und Benachrichtigungen je Feed
    -   Widget „Aktuelle Wiedergabe“ zur Steuerung von Windows-Mediensitzungen
    -   Zwischenablage-Widget mit Textverlauf im RAM und einstellbarem lokalem Screenshot-Verlauf
    -   ✉️ E-Mail-Wächter für regelbasierte IMAP-Hinweise und optionales Öffnen im lokalen Mailprogramm
    -   Schnellstarter für Programme, Dateien, Ordner und URLs
    -   Uhr-Widget mit 5 wählbaren Designs
    -   Systemmonitor-Widget
    -   Wetter-Widget mit optionaler 3-Tage-Vorhersage
    -   Kalender-Widget mit iCalendar-/ICS-Unterstützung
    -   Kompaktes Wallpaper-Info-Widget mit Statistiken zum aktuellen Wallpaper
    -   Notizen-&-Reminder-Widget mit lokaler Aufgabenverwaltung und täglicher, monatlicher, jährlicher oder individueller Wiederholung
    -   PriceWatch-Widget für Spielepreise, Wunschpreisbenachrichtigungen und Preisverlauf
    -   Paketverfolgungs-Widget mit Ship24-Unterstützung, automatischer Aktualisierung, Statusbenachrichtigungen und lokaler Unterstützung für Amazon Logistics
    -   Twitch-Widget mit live sendenden gefolgten Kanälen, Profilbildern, Kategorien, Zuschauerzahlen, Streamdauer und optionalen Live-Benachrichtigungen
    -   Größenveränderbares und einklappbares Web-Widget auf Basis von Microsoft WebView2
    -   Optionaler Nächstes-Wallpaper-Button
    -   Widgets können unabhängig voneinander frei auf dem Desktop positioniert werden
    -   Position jedes Widgets kann separat gesperrt werden
    -   Widget-Positionen und Einstellungen werden gespeichert
    -   Live-Vorschau der Widgets beim Ändern der Einstellungen
    -   Widgets bleiben Teil des Desktops und liegen nicht über normalen Anwendungsfenstern
-   🖥️ **Windows-Integration**
    -   Nutzt native Windows-Wallpaper-APIs und stellt gleichzeitig eine
        eigene Zeitsteuerung und Übergangs-Engine bereit
    -   Eigene, an der Uhrzeit ausgerichtete Diashow-Zeitsteuerung für
        präzise Wallpaper-Wechsel
    -   Manuelle Wallpaper-Wechsel setzen den automatischen
        Diashow-Zeitplan nicht zurück
    -   Unterstützt verschiedene Wallpaper-Anzeigemodi
    -   Erkennt externe Wallpaper-Wechsel
    -   Öffnet Ordner mit dem konfigurierten Standard-Dateimanager
    -   Optionaler automatischer Start mit Windows
    -   Stellt beim Beenden von Wallpaper Control die native
        Windows-Wallpaper-Verwaltung wieder her
    -   Läuft pro Windows-Benutzer nur als eine Instanz
    -   Ein erneuter Start von Wallpaper Control bringt das bereits
        vorhandene Fenster in den Vordergrund
    -   Unterstützt externe Wallpaper-Wechsel über das
        Kommandozeilenargument `--next`
    -   `--next`-Befehle werden sicher an die laufende Instanz des
        aktuellen Windows-Benutzers weitergeleitet
    -   Stellt den Aktivierungsstatus des nativen Uhr-Widgets für
        externe Anwendungen und Skripte bereit
-   📊 **Statistik-Dashboard**
    -   Dauerhafte Wallpaper-Statistiken über Anwendungsneustarts hinweg
    -   Erfasst Anzeigen und wann jedes Wallpaper zuletzt dargestellt
        wurde
    -   Zeitbasierte Statistiken für Heute, Gestern, die letzten 7 Tage
        und die letzten 30 Tage
    -   Top-10-, Top-25- und vollständige Statistikansichten
    -   Dashboard-Kennzahlen für am häufigsten, am seltensten und
        durchschnittlich angezeigte Wallpaper
    -   Kennzahl zur Gleichmäßigkeit der Verteilung
    -   Top-10-Wallpaper-Diagramm
    -   Durchschnittliche Wiederkehrzeit von Wallpapern
    -   Analyse vernachlässigter Wallpaper
    -   Erkennt Wallpaper, die noch nie angezeigt wurden
    -   Suche und sortierbare Spalten
    -   Wallpaper-Miniaturen und Vorschau beim Darüberfahren
    -   Wallpaper direkt aus dem Statistikfenster setzen
    -   Wallpaper oder deren Ordner über das Kontextmenü öffnen
    -   Einzelne Einträge entfernen oder alle Statistiken zurücksetzen
    -   Automatische Sicherung und Wiederherstellung, wenn die
        Haupt-Statistikdatei nicht geladen werden kann
    -   Beschädigte Statistikdateien bleiben für eine mögliche
        Wiederherstellung erhalten
-   🗑️ **Schnelles Aussortieren von Wallpapern**
    -   Unerwünschte Wallpaper mit einem Klick in einen Ordner
        `Aussortiert` verschieben
    -   Das Aussortieren ist während eines laufenden Wallpaper-Übergangs
        vorübergehend deaktiviert
    -   Das nächste Wallpaper wird vollständig angezeigt, bevor das
        aussortierte Wallpaper verschoben wird
    -   Optionaler globaler Aussortierordner
    -   Optionale Unterordner für einzelne Wallpaper-Sammlungen
    -   Letzte Aussortierung rückgängig machen
-   📜 **Wallpaper-Verlauf**
    -   Erfasst die zuletzt während der aktuellen Sitzung angezeigten
        Wallpaper
    -   Wallpaper direkt im Standard-Bildbetrachter öffnen
    -   Vorschau beim Darüberfahren zur schnellen Identifikation
-   ⌨️ **Globale Hotkeys**
    -   Nächstes Wallpaper
    -   Pause / Fortsetzen
    -   Aktuelles Wallpaper im Dateimanager anzeigen
    -   Aktuelles Wallpaper aussortieren
    -   Hotkeys können angepasst oder deaktiviert werden
    -   Erkennt doppelte Hotkey-Belegungen
    -   Warnt, wenn Windows einen ausgewählten Hotkey nicht registrieren
        kann
    -   Hotkeys können zwischen Aktionen getauscht werden, ohne
        Konflikte mit vorherigen Belegungen
    -   Unveränderte Hotkeys bleiben registriert, wenn andere
        Tastenkürzel geändert werden
    -   Standard-Hotkey zum Aussortieren: `Ctrl+Alt+Shift+R`
-   🔔 **Infobereich-Unterstützung**
    -   Wallpaper Control kann im Windows-Infobereich weiterlaufen
    -   Doppelklick auf das Infobereich-Symbol stellt das Fenster wieder
        her
    -   Optionales **In den Infobereich schließen** beim Klick auf den
        X-Button des Fensters
    -   Anwendung direkt über das Infobereich-Menü beenden
-   🎨 **Benutzeroberfläche & Erscheinungsbild**
    -   Dauerhafte linke Hauptnavigation mit den gleichberechtigten
        Bereichen **Wallpaper** und **Widgets**, ergänzt um
        Einstellungen und Info
    -   Eigener Widgets-Bereich; Widget-Konfigurationen sind nicht mehr
        Teil der allgemeinen Einstellungen
    -   Widget-Navigation alphabetisch nach lokalisiertem Anzeigenamen
        sortiert
    -   Gemeinsame Widget-Live-Vorschau mit **Speichern**, **Verwerfen**
        und **Standard wiederherstellen**
    -   Rückfrage bei ungespeicherten Änderungen; Verwerfen stellt auch
        geänderte Widgetpositionen und -größen wieder her
    -   Neu gestalteter Wallpaper-Bereich mit den Gruppen **Diashow**
        und **Darstellung** nebeneinander
    -   Festes Hauptfenster mit 1260 × 800 logischen Pixeln; Minimieren
        bleibt möglich, manuelles Vergrößern und Maximieren sind
        deaktiviert
    -   Neu gestaltete Einstellungsoberfläche
    -   Hauptanwendung passend zur Einstellungsoberfläche neu gestaltet
    -   Einheitliches modernes Erscheinungsbild in der gesamten
        Anwendung
    -   Auswahl zwischen System-, Dunkel- und Hell-Design
    -   System-Design folgt automatisch dem Windows-App-Design
    -   Einstellbare Fenstertransparenz
    -   Speichert die Fensterposition
    -   Drag-&-Drop-Unterstützung
    -   Neu organisierte Einstellungsoberfläche
    -   Widget-Einstellungen werden alphabetisch nach ihren
        lokalisierten Namen sortiert und starten eingeklappt
    -   Einstellungen öffnen immer auf dem Tab **Allgemein**
    -   Überarbeitetes Hauptfenster mit klarerer Gruppierung und
        verbesserter visueller Hierarchie
    -   Dunkle Dropdowns und bessere Lesbarkeit deaktivierter
        Bedienelemente
    -   Verbesserte Tab-Reihenfolge per Tastatur und einheitliche
        Abstände
    -   Separates Zurücksetzen des Erscheinungsbilds
    -   Lokalisierte Benutzeroberfläche

## 🎬 Video-Hintergründe

Wallpaper Control 2.1.0 ergänzt einen eigenen Modus für lokale
MP4-/H.264-Video-Hintergründe.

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

## 🎮 Vollbildpause

Wallpaper Control kann die Hintergrundaktivität automatisch reduzieren,
solange eine Vollbildanwendung aktiv ist.

-   Erkennt Vollbildanwendungen auf allen angeschlossenen Monitoren
-   Pausiert automatische Wallpaper-Wechsel und Übergangsanimationen
-   Setzt reguläre Aktualisierungen der Desktop-Widgets vorübergehend
    aus
-   Verschiebt automatische Update-Prüfungen
-   Verwendet eine schnellere stabilisierte Vollbild-Ende-Erkennung und
    stellt Widgets nach der Wiederaufnahme erneut korrekt in der
    Desktop-Fensterreihenfolge her
-   Kurze Alt-Tab-Wechsel starten pausierte Hintergrundaktivitäten
    dadurch nicht sofort neu
-   Eine manuell pausierte Diashow bleibt auch nach Ende des
    Vollbildmodus pausiert
-   Die Vollbilderkennung ist standardmäßig aktiviert und kann in den
    Einstellungen deaktiviert werden

Zwischenablage-Erfassung und E-Mail-Überwachung laufen bei automatischer Vollbild-Pause weiter. Die Zwischenablage lässt sich separat pausieren; Mailhinweise können bis zum Ende der Vollbildaktivität zurückgehalten werden.

## 🔄 Update-Prüfung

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

## 🕐 Desktop-Widgets

Wallpaper Control enthält native Desktop-Widgets, die sich direkt in den
Windows-Desktop integrieren.

Widgets können unabhängig voneinander positioniert und an ihrer Position
gesperrt werden. Positionen und Einstellungen bleiben zwischen
Anwendungssitzungen erhalten.

Änderungen an Widgets werden während der Konfiguration im eigenen
Widgets-Bereich sofort als Vorschau angezeigt. Dauerhaft übernommen
werden sie beim Speichern. Beim Abbrechen werden der vorherige
Widget-Zustand und die vorherige Position wiederhergestellt.

### 🧲 Widget-Snapping

- Widgets an Kanten und Mittellinien ausrichten oder mit 10 Pixel Abstand anordnen
- Horizontales und vertikales Einrasten funktionieren unabhängig
- DPI-gerechter Radius, Hysterese und sichtbare Hilfslinien
- **Alt** beim Ziehen deaktiviert das Einrasten vorübergehend
- Globale Ein-/Aus-Option in den Einstellungen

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

### 🖥️ Systemmonitor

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


### 🌦️ Wetter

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

### 📅 Kalender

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
-   **Minimal**, **Clean** and **Glow** styles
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

### 🌐 Web

Das Web-Widget bettet eine konfigurierte Website über **Microsoft
WebView2** direkt auf dem Desktop ein.

-   HTTP-/HTTPS-Adresse und Anzeigename werden ausschließlich im
    Widgets-Bereich konfiguriert
-   Einstellbarer Zoom und optional aktivierbare Website-Interaktion
-   Dauerhaftes Browserprofil für Cookies und Website-Sitzungen
-   Freie Größenänderung über alle Kanten und Ecken sowie Verschieben
    über den eigenen Header
-   Einklappen auf eine kompakte Titelleiste und Wiederherstellen der
    vorherigen Größe ohne unnötiges Neuladen
-   Manuelles Neuladen der aktuell geöffneten Seite
-   Position, ausgeklappte Größe und Einklappzustand werden gespeichert
-   **Position/Größe fixieren** und **Website-Interaktion erlauben**
    sind unabhängig voneinander
-   Lokalisierte Lade-/Fehleranzeigen; Popups und Downloads werden
    blockiert

Wallpaper Control liest oder speichert **keine Website-Passwörter**.
Zugangsdaten und Sitzungen werden vom WebView2-Browserprofil verwaltet.
Das Web-Widget bleibt in die bestehende „Desktop anzeigen"- und
Vollbildbehandlung integriert.

### ℹ️ Wallpaper-Info

Das kompakte Wallpaper-Info-Widget kann den Namen des aktuellen
Wallpapers, dessen bisherige Anzeigeanzahl und die Gesamtzahl
verfügbarer Wallpaper anzeigen. Eine optionale zweite Zeile ergänzt
durchschnittliche Anzeigen, Gesamtanzeigen und Rekord. Die Schriftgröße
ist von **10--24 px** einstellbar. Dateiendungen können ausgeblendet
werden; außerdem lassen sich mehrere komma-getrennte Suffixe
ausschließlich aus dem angezeigten Namen entfernen. Lange Namen werden
automatisch gekürzt. Das Widget unterstützt **Minimal**, **Clean** und
**Glow**.

### 📦 Paketverfolgung

Wallpaper Control 2.1.0 enthält ein natives Desktop-Widget zur
Sendungsverfolgung.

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

Im Modus **Video-Hintergrund** werden die Widgets **Wallpaper-Info** und
**Nächstes Wallpaper** vorübergehend ausgeblendet, da sie sich auf
Bild-Wallpaper beziehen. Beim Wechsel zurück zur Bild-Diashow erscheinen
sie automatisch wieder, sofern sie aktiviert sind. Einstellungen und
Positionen bleiben erhalten.

Im Modus **Video-Hintergrund** werden die Widgets **Wallpaper-Info** und **Nächstes Wallpaper** vorübergehend ausgeblendet, da sie sich auf Bild-Wallpaper beziehen. Beim Wechsel zurück zur Bild-Diashow erscheinen sie automatisch wieder, sofern sie aktiviert sind. Einstellungen und Positionen bleiben erhalten.

Zugestellte Sendungen wechseln erst **ab Mitternacht des Folgetags** in die Gruppe „Zugestellt“. Die Refresh-Diagnose enthält zusätzliche Details zu Ship24-Antworten und gespeicherten Ergebnissen.


### 📺 Twitch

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

Die Twitch-Anmeldung verwendet den öffentlichen Device-Code-Flow und
fordert nur die Berechtigung zum Lesen der gefolgten Kanäle an.

### 📝 Notizen & Reminder

Das Notizen-&-Reminder-Widget bietet eine lokale Aufgaben- und
Erinnerungsverwaltung direkt auf dem Desktop. Einträge können Titel,
Beschreibung sowie optional Datum und Uhrzeit enthalten und über das
Widget und den eigenen Manager erstellt, bearbeitet, erledigt, gelöscht
und wieder geöffnet werden.

Zur Auswahl stehen Keine, Täglich, Monatlich, Jährlich und Individuell. Individuelle Intervalle bestehen aus einer positiven Anzahl von Tagen, Wochen, Monaten oder Jahren, etwa alle zwei Wochen oder drei Monate. Termine werden vom ursprünglichen Referenzdatum berechnet, damit Monatsenden und Schaltjahre den Rhythmus nicht dauerhaft verschieben. Lokale Uhrzeiten bleiben bei Sommer-/Winterzeitwechsel erhalten; ungültige Intervalle und Datumsüberläufe werden beim Speichern abgefangen.

Wiederkehrende Einträge werden erst ab ihrem Fälligkeitstag im Desktop-Widget angezeigt und mitgezählt. Überfällige Einträge bleiben bis zur Erledigung sichtbar. Danach wird der nächste zukünftige Serientermin bestimmt und bis zur Fälligkeit ausgeblendet. Heute erledigte Aufgaben werden mit Erledigungszeit unter **Heute erledigt** gesammelt. Wiederholungszusätze und das tägliche Wiederholungssymbol entfallen in den Widget-Zeilen. Verwaltung und Editor unterstützen die neuen Optionen; Checkbox-Kontrast im Dunkeldesign, DPI-Anordnung und Texte in allen fünf Desktop-Sprachen wurden verbessert.

Popup-Erinnerungen können **zur Fälligkeit** oder **5 / 10 Minuten
vorher** ausgelöst werden, auch bei wiederkehrenden Aufgaben. Sie erscheinen
über normalen Fenstern, ohne den Fokus zu übernehmen. Während eine
Vollbildanwendung aktiv ist, werden Erinnerungen zurückgehalten und
anschließend angezeigt. Der vollständige Notiztext wird angezeigt;
längere Inhalte sind scrollbar.

Die Popups bieten **Erledigt**, **Schließen** und die kontextabhängige
Aktion **Später**. Bei mehreren Möglichkeiten öffnet Später ein
Auswahlmenü; gibt es nur eine, wird sie direkt ausgeführt. Erinnerungs-
und Schlummerzustand bleiben über Neustarts hinweg erhalten.

Die kompakte Darstellung reduziert den Platzbedarf kurzer Einträge.
Inhalt und Maximalhöhe bleiben wie bisher konfigurierbar. Verwaltung und
Editor folgen dem aktuellen Hell-/Dunkel-Design. Die Daten werden lokal
als JSON mit atomarem Schreiben, Sicherung und Schutz beschädigter
Dateien gespeichert. Bestehende Notizen bleiben kompatibel. Das Widget
unterstützt **Minimal**, **Clean** und **Glow**.

### 🎮 PriceWatch

- Spiele suchen und einer dauerhaft gespeicherten Beobachtungsliste hinzufügen oder daraus entfernen; Cover und Lauftext für lange Titel.
- Skalierbares Detailfenster mit Entwickler, Publisher und Erscheinungsdatum; Größe speichern und Größenänderung sperren.
- Wunschpreis pro Spiel festlegen, bearbeiten oder entfernen.
- Sieben Händler auswählen: **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store und EA Store**.
- Bis zu drei günstigste gültige Angebote im Widget, alle ausgewählten Händler im Detailfenster; Preise, Rabatte und Händlerlinks, Filter für ungültige oder abgelaufene Angebote.
- Manuelle Aktualisierung; bei Abruffehlern bleiben gespeicherte Preisstände erhalten. Automatische Wunschpreisprüfung um **08:00 und 20:00 Uhr**, solange Programm und Widget laufen; verpasste Prüfungen bei Bedarf beim Start nachholen.
- Windows-Benachrichtigungen beim Erreichen des Wunschpreises mit dauerhaft gespeicherter Duplikatunterdrückung; Überwachung und Benachrichtigungen separat konfigurierbar.
- Preisverlauf für **7, 30 und 90 Tage** mit separaten Händlerfiltern im Diagramm, geglätteten Kurven, Händlerfarben, Legende, Wunschpreislinie und Punktinformationen per Tooltip oder Tastaturauswahl.
- Gelieferte historische Preise, lokale Beobachtungen und letzten erfassten Preisstand unterscheiden; lokale Beobachtungen zusätzlich in SQLite speichern. Separater Offline-Testdatenmodus.
- Unterstützt **Minimal**, **Clean** und **Glow** sowie unterschiedliche DPI-Einstellungen.

### 📰 Feeds

- RSS- und Atom-Feeds mit Bildern und Artikelvorschau
- Mehrere Quellen verwalten; einzelne Feeds oder alle zusammen anzeigen
- Listenansicht, erstes Element hervorheben oder nur Titel anzeigen
- Zeitraumfilter: Tag, Woche, Monat oder alle Einträge
- Einstellbare Aktualisierungsintervalle und optionale Benachrichtigungen je Feed; Glockensymbol in der Verwaltung

### 🎵 Aktuelle Wiedergabe

- Cover, Titel, Interpret, Album und Fortschritt kompatibler Windows-Mediensitzungen anzeigen
- Zurück, Wiedergabe/Pause und Weiter; automatische oder manuelle Quellenauswahl
- Optional Windows-Systemlautstärke mit dem Mausrad regeln
- Verbesserte Cover-Erkennung und verständliche App-Namen statt technischer Paketkennungen
- Stabile Anzeige bei Titelwechseln; Ausblenden erst fünf Sekunden nach Verschwinden der Sitzung
- Bei aktiviertem Ausblenden ohne Sitzung verschwinden auch Medienfehler nach fünf Sekunden; eine neue Sitzung zeigt das Widget wieder an

### 📋 Zwischenablage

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

### 🚀 Schnellstarter

Mehrere unabhängige Widgets, verschachtelte Ordner und Minis, Multistarter, widgetübergreifendes Verschieben/Strg-Kopieren/Esc sowie Ordner-/Widget-Umwandlungen sind oben im Abschnitt zu 2.8.0 beschrieben.

- Programme, Dateien, Ordner und URLs mit automatisch erkannten Symbolen starten
- Optionale EXE-Argumente; Einträge bearbeiten, löschen und umsortieren
- Nur Symbole oder Symbole mit Namen, in 2–6 Spalten
- Drag & Drop vom Desktop und aus dem Startmenü, auch bei fixierter Widget-Position
- Importierte Windows-Verknüpfungen werden als eigene Kopien verwaltet; Originale können entfernt werden

- Website-Symbole automatisch erkennen und für die Offline-Nutzung lokal behalten; ohne verfügbares Symbol erscheint ein Globus
- Eigene PNG-, JPG-, ICO- oder WEBP-Bilder wählen oder zum Website-Symbol zurückwechseln; eigene Bilder werden lokal kopiert und bleiben nach Verschieben des Originals erhalten
- Website-Symbole schon beim Bearbeiten sehen und vorgeschlagene Namen nutzen, ohne eigene Namen überschreiben zu lassen
- Ein kleines Globus-Overlay unterscheidet Websites von Programmen

### ✉️ E-Mail-Wächter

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

### Nächstes Wallpaper

Das Nächstes-Wallpaper-Widget bietet einen kompakten Desktop-Button, mit
dem sofort zum nächsten Wallpaper gewechselt werden kann.

Es bietet die Stile **Minimal**, **Clean** und **Glow**. Änderungen
werden sofort in der Live-Vorschau angezeigt, und der gewählte Stil
bleibt zwischen Anwendungssitzungen gespeichert. Bestehende
Konfigurationen verwenden standardmäßig weiterhin das bisherige
**Minimal**-Erscheinungsbild.

Es kann unabhängig von den anderen Widgets positioniert und gesperrt
werden und verwendet dieselbe Wallpaper-Wechsel- und Übergangslogik wie
die Hauptanwendung.

## 🔔 Benachrichtigungen

Benachrichtigungstöne sind **für Twitch, Paketverfolgung, Feeds und Notizen & Reminder getrennt** einstellbar. Zur Auswahl stehen zusätzliche Töne, Windows-Standard und Aus. Twitch-Meldungen nennen den Kanal direkt, etwa „Gronkh ist jetzt live“.


Wallpaper Control verwendet ein gemeinsames Benachrichtigungssystem für
Notizen & Reminder, Paketverfolgung, Feeds und Twitch.

Treffen mehrere Twitch- oder Paketmeldungen
gleichzeitig ein, werden sie nacheinander mit der jeweils passenden
Klickaktion angezeigt. Nicht mehr sinnvolle Meldungen in der
Warteschlange verfallen nach zwei Minuten.

## 📊 Statistiken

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

Wallpaper Control bewahrt die vorherige Statistikdatei als Sicherung
auf. Kann die Hauptdatei nicht geladen werden, kann automatisch auf die
Sicherung zurückgegriffen werden, während beschädigte Dateien für eine
mögliche Wiederherstellung erhalten bleiben. Statistiken werden über
eindeutige temporäre Dateien geschrieben, um das Risiko von
Speicherkollisionen oder unvollständigen Ersetzungen zu reduzieren.

Zeitbasierte Statistiken und die Erfassung der Wiederkehr beginnen mit
der erstmaligen Initialisierung der entsprechenden Tracking-Daten.
Historische Tages- oder Wiederkehrdaten aus der Zeit davor werden nicht
rekonstruiert.

Der Verlauf der zuletzt angezeigten Wallpaper bleibt sitzungsbasiert und
wird gelöscht, wenn Wallpaper Control vollständig beendet wird.

## 🗑️ Wallpaper aussortieren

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

## 🕹️ Externe Steuerung

Wallpaper Control kann während des Betriebs Befehle von externen
Anwendungen, Skripten, Verknüpfungen oder Desktop-Tools empfangen.

### Nächstes Wallpaper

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

### Status des Uhr-Widgets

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

## 🩺 Diagnose

Wallpaper Control enthält eine schlanke Diagnoseprotokollierung für
unerwartete Fehler und Ausfälle.

Protokolle werden nur bei Bedarf erstellt und hier gespeichert:

``` text
%APPDATA%\WallpaperControl\Logs
```

Die Hauptprotokolldatei lautet:

``` text
wallpaper-control.log
```

Die Protokollierung dient der Fehlersuche und erfordert im normalen
Betrieb keine zusätzliche Konfiguration.

## 🌍 Sprachen

Wallpaper Control enthält derzeit:

-   🇩🇪 Deutsch
-   🇬🇧 Englisch
-   🇫🇷 Französisch
-   🇪🇸 Spanisch
-   🇯🇵 Japanisch

Die Sprache der Benutzeroberfläche kann direkt in den
Anwendungseinstellungen geändert werden.

Texte und Datumsformatierung der Desktop-Widgets folgen der ausgewählten
Anwendungssprache.

## 💻 Voraussetzungen

-   **Windows 11:** unterstützt und getestet
-   **Windows 10:** voraussichtlich kompatibel, derzeit nicht getestet
-   64-Bit-Windows
-   Keine separate .NET-Installation erforderlich

## 🚀 Installation

Der **offizielle Installationsweg** für Wallpaper Control ist der
Windows-x64-Installer, der mit jedem Release bereitgestellt wird.

1.  Lade `WallpaperControl-2.0.2-Setup-x64.exe` aus dem neuesten
    GitHub-Release herunter.
2.  Beende eine bereits laufende Wallpaper-Control-Instanz vor der
    Installation oder Aktualisierung vollständig über das
    Infobereich-Symbol.
3.  Starte den Installer.
4.  Wähle während der Installation optional eine Desktop-Verknüpfung
    aus.
5.  Starte Wallpaper Control über das Startmenü oder die
    Desktop-Verknüpfung.

Wallpaper Control wird für den aktuellen Windows-Benutzer installiert
und **benötigt keine Administratorrechte**.

Der Installer enthält die benötigte **.NET-Runtime**, daher ist keine
separate .NET-Installation erforderlich. Eine Startmenü-Verknüpfung wird
automatisch erstellt, eine Desktop-Verknüpfung ist optional.

Bei der Aktualisierung einer bestehenden Installation bleiben
Einstellungen und Statistiken von Wallpaper Control erhalten. War der
automatische Start bereits aktiviert, wird der Eintrag auf den neuen
Installationspfad aktualisiert.

Bei der Deinstallation von Wallpaper Control werden die Anwendung und
ihre Verknüpfungen entfernt, während Benutzereinstellungen und
Statistiken erhalten bleiben und bei einer späteren Installation
wiederverwendet werden können.

Der Installer ist derzeit **nicht digital signiert**. Windows kann daher
beim Start der Setup-Datei eine Sicherheitswarnung anzeigen.

## 🔒 Datenschutz

**Texte** der Zwischenablage bleiben im RAM und werden beim Deaktivieren oder Beenden gelöscht. **Screenshots werden lokal gespeichert**, auf Wunsch auch über Neustarts hinweg (standardmäßig aktiviert). Erfassung, Lebensdauer und Anzahl sind in den Widget-Einstellungen wählbar. Unterstützte Windows-Datenschutzmarkierungen werden berücksichtigt; eine zuverlässige Passworterkennung ist nicht möglich.

Der Schnellstarter speichert Ziele, importierte Verknüpfungen und Website-Symbole lokal. Automatische Website-Symbole und Namen erfordern Anfragen an die eingegebenen Websites; eigene Bilder werden lokal kopiert. Der E-Mail-Wächter verbindet sich mit deinem IMAP-Server, schützt Passwörter für den aktuellen Windows-Benutzer und verändert keine Nachrichten auf dem Server. Ein lokales Mailarchiv wird nicht angelegt.


Wallpaper Control speichert Anwendungseinstellungen, Wallpaper-Statistiken, Notizen und Reminder lokal auf deinem Computer.

Es ist kein Wallpaper-Control-Konto erforderlich.

Die meisten Funktionen, darunter Wallpaper-Verwaltung, Diashow-Steuerung, Übergänge, Vollbilderkennung und Statistiken, arbeiten vollständig lokal.

Einige optionale Funktionen benötigen eine Internetverbindung:

-   Das **Wetter-Widget** verbindet sich mit Open-Meteo, um Wetterinformationen abzurufen.
-   Das **Kalender-Widget** verbindet sich mit den konfigurierten iCalendar-/ICS-Adressen. Private ICS-Adressen werden per DPAPI für den aktuellen Windows-Benutzer geschützt. Der Kalenderzugriff ist schreibgeschützt.
-   Die optionale **Update-Prüfung** verbindet sich mit GitHub Releases. Automatische Prüfungen können deaktiviert werden; Wallpaper Control lädt oder installiert Updates niemals automatisch.
-   Das **Web-Widget** verbindet sich mit der konfigurierten Website und verwendet ein dauerhaftes Microsoft-WebView2-Browserprofil für Cookies und Website-Sitzungen. Wallpaper Control liest oder speichert keine Website-Passwörter.
-   Das **Paketverfolgungs-Widget** verbindet sich für unterstützte Sendungen mit Ship24. Der Ship24-API-Schlüssel wird per DPAPI für den aktuellen Windows-Benutzer geschützt. Unterstützte Amazon-Logistics-DE/TBA-Sendungen werden lokal behandelt und verwenden keine Ship24-Abfragen.
-   Das **Twitch-Widget** verbindet sich direkt mit Twitch, um den Benutzer anzumelden sowie aktuell live sendende gefolgte Kanäle und Profilbilder abzurufen. OAuth-Tokens werden per DPAPI für den aktuellen Windows-Benutzer geschützt.

Diagnoseprotokolle werden lokal gespeichert und nur bei Bedarf zur Fehlersuche erstellt.

## 🛠️ Entwickelt mit

-   C#
-   .NET 10
-   Windows Forms
-   Microsoft WebView2
-   Native Windows APIs / COM integration
-   Open-Meteo
-   iCalendar / ICS

## 📄 Lizenz

Copyright (c) 2026 Yasmin Mahr

Wallpaper Control ist freie Open-Source-Software und steht unter der
**GNU General Public License v3.0 (GPL-3.0)**.

Du darfst Wallpaper Control gemäß den Bedingungen der GNU General Public
License v3.0 frei verwenden, untersuchen, verändern und
weiterverbreiten.

Den vollständigen Lizenztext findest du in der Datei `LICENSE`.

------------------------------------------------------------------------

**Wallpaper Control**\
Ein bisschen mehr Kontrolle darüber, was Windows auf deinen Desktop
legt. 🖼️
