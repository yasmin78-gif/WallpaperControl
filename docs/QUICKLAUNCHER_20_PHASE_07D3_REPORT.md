# Phase 07D.3 – GitHub-Veröffentlichung WallpaperControl 2.8.0

Stand 08.12.2026. **GitHub-Release und Git-Abschluss erfolgreich; unabhängige öffentliche Downloadverifikation bestanden.** [WallpaperControl 2.8.0 – Schnellstarter 2.0](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0) ist ein regulärer stabiler Release, kein Pre-Release, kein Draft und als neuester stabiler Release bestätigt. Veröffentlichung laut GitHub: `2026-12-08T04:23:15Z` (UTC). **Website ausdrücklich separat beauftragt und unverändert.**

## Release-Identität und tatsächlicher Remote-Stand

- Unveränderlicher Release-/Buildcommit: **`30c4f5da73302fef329fdd106aa4310cf72411f0`**.
- Annotierter Release-Tag **v2.8.0**, Tagobjekt **`5d3fd2cf75b7d74f0c2a44122691770164b4b604`**; aufgelöst exakt auf den Release-Commit.
- Vor Veröffentlichung Fetch und direkter Serverabgleich: master/origin/master **5ffe6177773841f5123cdd6328069bb329f6c660**, kein v2.8.0-Tag und kein entsprechender öffentlicher oder privater Draft-Release vorhanden. GitHub-Repository `yasmin78-gif/WallpaperControl` öffentlich, Defaultbranch master.
- Vollständigen lokalen master normal gepusht; danach annotierten Tag entsprechend der bisherigen v2.7.0-Konvention exakt auf den geprüften Release-Commit gesetzt und gepusht. Kein Force-Push, Rebase oder Löschen von Entwicklungsbranches.
- Nach Push direkter `git ls-remote`-Abgleich **und unabhängige GitHub-Git-API**: master und aufgelöstes Tagziel jeweils `30c4f5da73302fef329fdd106aa4310cf72411f0`.
- Nachgelagerte reine Dokumentation (READMEs, Changelog, vollständige EN/DE-Release-Notes und aktuelle Planungs-/Freigabestände): **`5d2cedf615e7e3f006c416012d0ce05266d23041`**, normal committed und gepusht. Danach Remote-master direkt und über GitHub-API auf diesen Commit bestätigt; Tagobjekt/-ziel unverändert.

Der Abschlussbericht selbst wird gemäß Auftrag in einem weiteren reinen Dokumentationscommit gesichert/gepusht. Der abschließende Remote-master entspricht **diesem Berichtscommit** (vollständige OID in der [GitHub-Historie dieses Berichts](https://github.com/yasmin78-gif/WallpaperControl/commits/master/docs/QUICKLAUNCHER_20_PHASE_07D3_REPORT.md) und im abschließenden Ausgabetext). Nach dessen Push nochmals direkter Server-/API-Abgleich mit lokalem HEAD, leerem Index und sauberem Worktree. Die oben ausgeschriebenen Hashes bezeichnen ausdrücklich die zuvor beobachteten Release-/Dokumentationsstände, nicht eine umetikettierte Installerbasis.

Installer und Tag bleiben dauerhaft `30c4f5da73302fef329fdd106aa4310cf72411f0` zugeordnet. Nachgelagerte Änderungen ausschließlich Markdown, keine Anwendung, Versionsnummer, Tests, Installer oder geprüften Artefakte verändert. Keine Commit-/Tag-Signierung behauptet; der Release-Tag ist annotiert und unsigniert.

## Artefakte und unabhängige Verifikation

Vor Push alle lokalen Originaldateien unter `artifacts/release-2.8.0/` erneut auf Größe und SHA-256 geprüft; RELEASE-MANIFEST.SourceCommit entspricht dem Release-Commit, D2-B01/D2-B02 geschlossen. Keine Artefakte neu gebaut. Genau die folgenden fünf geprüften Originaldateien hochgeladen, keine privaten Logs/Profile/Statistiken/Aktivierungen oder Test-/Marketingpakete. GitHub zeigt zusätzlich seine beiden automatisch erzeugten Quellarchive; diese sind keine zusätzlichen manuell hochgeladenen Binärpakete.

| Öffentliches Asset | Bytes | SHA-256 nach unabhängigem Download |
|---|---:|---|
| `RELEASE-MANIFEST.json` | 15148 | `a28a07126ac121f5628ee88d3aff75e79aa15e6e557586830ae83db6366d025c` |
| `SHA256SUMS.txt` | 311 | `8cfe6c5fe20038e87fde3aaef2b48f00b31dd675e816e2dc36dab223a4984207` |
| `WallpaperControl-2.8.0-Setup-x64.exe` | 146137079 | `bb32cb975643ea71698d33eeb34aad74c80c7d247127d3d49c35b9c8b73503c7` |
| `WallpaperControl-2.8.0-Setup-x64.exe.manifest.json` | 13666 | `5fd8e635c77afdeb6ab801c35434884ac26c05800b3fd960c71953c63429d551` |
| `WallpaperControl-2.8.0-Setup-x64.exe.sha256` | 104 | `e98a2786ad20a3715a6349da966c7f48602cbb9d998bf3a98e34135b0057aef6` |

Öffentliche Downloadlinks:

- [RELEASE-MANIFEST.json](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/RELEASE-MANIFEST.json)
- [SHA256SUMS.txt](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/SHA256SUMS.txt)
- [WallpaperControl-2.8.0-Setup-x64.exe](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/WallpaperControl-2.8.0-Setup-x64.exe)
- [WallpaperControl-2.8.0-Setup-x64.exe.manifest.json](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/WallpaperControl-2.8.0-Setup-x64.exe.manifest.json)
- [WallpaperControl-2.8.0-Setup-x64.exe.sha256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/WallpaperControl-2.8.0-Setup-x64.exe.sha256)

Alle fünf Dateien **ohne Authentifizierung über ihre öffentlichen Download-URLs erneut vollständig heruntergeladen**, HTTP 200, Länge und SHA-256 unabhängig berechnet und mit den lokalen Originalbytes verglichen. Zusätzlich die heruntergeladenen SHA256SUMS gegen die heruntergeladenen Dateien und das heruntergeladene Manifest gegen den Release-Commit kontrolliert. Einzelprüfsumme identisch. Manifest- und Originalpayload-Manifest unverändert; darin enthaltene Vorveröffentlichungs-/Freigabefelder dokumentieren den ursprünglichen lokalen Prüfstand und wurden nicht nachträglich umgeschrieben. Die aktuelle Veröffentlichungsfreigabe und tatsächliche Veröffentlichung sind separat hier und in GitHub dokumentiert.

Release-Metadaten zusätzlich anonym über GitHub-API gelesen: richtiger Tag und Commit, regulär stabil/Latest, vollständiger deutscher und englischer Body byteinhaltlich mit dem vorbereiteten Veröffentlichungstext abgeglichen, vollständiges erwartetes Assetset. Öffentliche Release-Seite unabhängig geöffnet. Nicht allein auf erfolgreiche Push-/Uploadkommandos vertraut.

**Authenticode des erneut heruntergeladenen Installers: NotSigned.** Der Windows-Installer ist unsigniert. SHA-256 bestätigt Bytegleichheit und ersetzt keine Herausgebersignatur. Android bleibt **1.1.7**, kein neuer APK-Build, keine neue Android-Version; [bisherige unveränderte APK](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) weiterhin öffentlich erreichbar.

## Dokumentation und Downloadverweise

Englisches/deutsches README und die weiteren drei Sprachfassungen führen nun 2.8.0 als veröffentlicht, mit den bestätigten öffentlichen Installer-/Manifest-/Prüfsummen-/Release-Links. Alte 2.7.0-Downloads bleiben klar als historische Downloads erhalten. Neue und relevante alte Download-/Release-URLs einschließlich Android 1.1.7 anonym auf HTTP 200 geprüft (acht eindeutige Links). Andere Widgetfunktionen nicht entfernt.

Changelog und vollständige Release Notes finalisiert; klare Upgrade-/Downgradehinweise und Statistikfix enthalten. Kein verlustfreier Downgrade auf 2.7.0 und keine Rekonstruktion bereits verlorener Statistiken versprochen. Aktive Projektunterlagen und AGENTS benennen den aktuellen GitHub-Abschluss; ältere Halte-/NO-GO-Stände bleiben historische Belege. Veröffentlichungsplan hinsichtlich der explizit ausgegrenzten Website aktualisiert.

Nach Datenschutzprüfung des neuen Dokumentationsumfangs diesen Bericht ebenfalls committen und normal pushen; private Einzelbelege, API-Rohantworten und Downloadkopien bleiben außerhalb Git. Keine persönlichen Pfade, Token, Registry-Rohwerte oder Statistikdaten im Bericht.

## Produktivschutz und verbleibende Grenzen

Die bisher laufende primäre WallpaperControl-Instanz unverändert vorhanden. Kein eigener Stop/Restart, keine produktive Installation/Deinstallation/Aktualisierung, keine Autostartänderung, Statistikrekonstruktion, Migration, Recovery-Umstellung oder Änderung persönlicher Widget-Konfigurationen. Kein Website-Repository und keine Website-Datei bearbeitet, kein Deployment.

Akzeptierte Grenzen aus 07C.3/07D.2 bleiben unverändert: native OLE-Automation nicht bestanden trotz persönlich erfolgreicher nativer Praxis; kein abrupter VM-Neustart-/physischer Stromausfallnachweis, keine universelle Hardware-/DPI-Abdeckung, keine allgemeine Mehrprozess-Statistikdatenbank und keine historische Statistikrekonstruktion. Kein vollständiger normaler finaler Produktstart in einem separaten Windows-Benutzerdesktop belegt; tatsächlicher Bundle-/Buildidentitätstest, isolierter Installerlebenszyklus und frühere persönliche Abnahmen bleiben getrennte Nachweise. Keine neue Gesamt-Default-Suite oder neue persönliche Abnahme behauptet. Erweiterte Analyzer-Befunde nicht pauschal bereinigt.

## Übergabe für den separat zu beauftragenden Website-Schritt

Bestätigter Release: [https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0). Installer, SHA256SUMS und Manifest: obige öffentliche Links. Die Website darf erst nach gesondertem Auftrag geändert werden.

Vollständige benutzerrelevante Neuerungen für die Website:

1. **Mehrere unabhängige Schnellstarter** mit eigenen Inhalten, Titeln, Positionen, Größen, Aktivierung und Darstellung; optional unsichtbarer Titel, Symbole allein oder mit Namen.
2. **Programme, Windows-Verknüpfungen, Dateien, Ordner und HTTP-/HTTPS-Websites** als Startziele; eigene/automatische Symbole bleiben unterstützt. Import per Drag & Drop einschließlich Startmenü.
3. **Ordner und Unterordner** für verschachtelte Sammlungen; **Mini-Schnellstarter als zusammenhängende Navigationskaskade**.
4. **Multistarter** mit geordneter Ausführung mehrerer Ziele, individuellen Wartezeiten, optionalen Argumenten/Arbeitsverzeichnissen für direkte Programme, Ergebnis-/Fehlerübersicht und Fehlerstrategie. Bei neuen Aufträgen ist Überspringen bereits laufender Programme standardmäßig aktiv; bei nicht zuverlässig erkennbarem Zustand wird gestartet.
5. **Widgetübergreifendes Drag & Drop** innerhalb eines Widgets, zwischen Minis und unabhängigen Widgets: ohne Taste verschieben, **Strg kopieren**, **Esc abbrechen**; Modifikator während des Ziehens wechselbar, eindeutiges Feedback. Ordner/Multistarter werden vollständig kopiert.
6. **Bidirektionale Umwandlung**: Ordner als eigenständiges Widget auslagern; Widget als Ordner in einen anderen Schnellstarter verschieben.
7. **Einheitliche Verwaltung und Löschbestätigungen**, Aktivierungscheckbox sowie Radioauswahl für Symbol-/Namensanzeige mit widgetbezogener Vorschau.
8. **Geschützte Übernahme bestehender Schnellstarter**, Sicherungen, verbesserte Datensicherheit und verständlicher Wiederherstellungsassistent. Upgrade prüfen/bestätigen, falls angefordert; kein stilles Verwerfen unklarer Bestände.
9. **Wichtiger Statistikfix beim Programmstart**: Statistiken vor schreibenden Startverbrauchern laden, vorhandene Zähler und Tracking-Anfänge erhalten. Bereits verlorene Historie wird nicht rekonstruiert.
10. **Desktop 2.8.0, Android unverändert 1.1.7**; bestehende Pinnzettel, andere Widgets, Wallpaper-/Video- und Besuchermodusfunktionen erhalten. Windows-Installer unsigniert; nachvollziehbare öffentliche SHA-256-Prüfsummen und Manifest.

Vor Installation über das Tray beenden und vollständige Profilsicherung behalten. Alte Programmstände können die neuen Strukturen/Recovery-Checkpoints nicht allgemein verlustfrei abbilden; ein Rückwechsel benötigt passende vollständige Sicherung und gesonderten Ablauf.

## Abschluss und Haltepunkt

**GitHub-Veröffentlichung technisch bestätigt und unabhängig verifiziert.** master nach reinem Dokumentationsabschluss sauber und mit tatsächlichem Remote-master identisch, Index leer; v2.8.0 unverändert auf dem originalen Release-Commit. Alle Entwicklungsbranches erhalten. Keine bereits veröffentlichte Referenz oder Release überschrieben/gelöscht. **Vor jeder Website-Aktualisierung anhalten und auf separaten Auftrag warten.**
