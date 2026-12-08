# Phase 07D.2 – Abschluss nach gezielter Blockerbehebung 07D.2A

Stand 08.12.2026. **Lokale Release-Vorbereitung 2.8.0 abgeschlossen; D2-B01 und D2-B02 geschlossen. CONDITIONAL GO für den gesondert freizugebenden Veröffentlichungsabschluss 07D.3.** Kein aktuell nachgewiesener offener Produkt-/Paketblocker. Die Einschränkung eines nicht vorhandenen vollständigen normalen Starts in einem separaten Windows-Benutzerdesktop bleibt ausdrücklich benannt; daraus keine erneute umfassende persönliche Abnahme ableiten. Kein Push, Tag, Release-Upload oder Website-Deployment.

## Release-Stand und Endartefakte

master enthält die vollständige Fast-forward-Integration 194b9a3 und den abschließenden Release-Commit mit diesen Unterlagen. Dessen tatsächlicher vollständiger Hash steht in **SourceCommit** des externen Artefaktmanifests. Die endgültigen Artefakte werden aus einem frischen Archiv genau dieses Commits über den offiziellen Buildprozess erstellt; der vorläufige Publish des angehaltenen Standes wird nicht verwendet. SourceRevisionId bindet die InformationalVersion an den Commit; die Versionsanzeige/Updateprüfung normalisiert den vorhandenen Metadatenzusatz auf 2.8.0.

Lokales endgültiges Verzeichnis: **`artifacts/release-2.8.0/`** (ignoriert, nicht in Git). Es enthält:

- `WallpaperControl-2.8.0-Setup-x64.exe` und dessen `.sha256`.
- `WallpaperControl-2.8.0-Setup-x64.exe.manifest.json` sowie `RELEASE-MANIFEST.json`: SourceCommit, win-x64, self-contained, normaler Produktmodus, Installergröße/-SHA-256 und vollständige relative Payload-Dateiliste mit Größen/Hashes.
- `SHA256SUMS.txt` für Installer und Manifestdateien.

**Exakte Endgrößen und SHA-256-Werte stehen in diesen tatsächlich erzeugten externen Dateien**, nicht in den historischen vorläufigen Werten unten. Damit bleibt die Commitzuordnung ohne einen selbstreferenziellen Commit-/Binärhash-Zirkel nachvollziehbar. Finaler Installer unsigniert; keine Herausgebersignatur behauptet. Private Rohlogs und Sicherungen bleiben außerhalb Git. Arbeitsverzeichnis nach Abschluss sauber, Index leer; Entwicklungsbranches erhalten.

## D2-B01 – eindeutige Versionselemente

`installer/Read-ReleaseVersion.ps1` wird vom offiziellen Builder und Installer-Test gemeinsam benutzt. Es verlangt genau ein explizites unbedingtes Version- und FileVersion-Element. Unabhängige zusätzliche PropertyGroups, etwa Marketing-/Single-File-Konstanten, stören nicht. Fehlende, leere, bedingte oder mehrdeutige Deklarationen werden abgelehnt; bestehende strenge Format-/Übereinstimmungsprüfungen bleiben erhalten. Keine Regex gelockert und keine Version per Leerzeichenkorrektur erraten.

**16 erfolgreiche gezielte Prüfungen**, einschließlich tatsächlicher Mehrgruppen-Produktprojektdatei, gültiger Varianten, fehlender/ungültiger Werte, Duplikate und bedingter Mehrdeutigkeit. Der offizielle Installerprozess und die isolierten Installerprüfungen verarbeiten nun dieselbe korrekte Version 2.8.0/2.8.0.0.

## D2-B02 – tatsächlich ausgeführte Buildidentität

`LauncherRecoveryTransitionApproval.BuildHash` delegiert an den kleinen `LauncherBuildIdentity`-Helfer. Normale Builds behalten den bisherigen SHA-256 der Produkt-Assemblydatei unverändert. Nur bei `PublishSingleFile=true` wird der alternative Zweig kompiliert: Produkt muss selbst EntryAssembly mit dem Namen WallpaperControl sein, Environment.ProcessPath muss ein absoluter Pfad zur WallpaperControl.exe sein. Genau diese Datei wird unter lesendem Dateizugriff gehasht. Fremder Testhost, dotnet-Host, fehlende/relative Identität oder nicht lesbare Datei bleiben gesperrt. Kein Ersatzhash, keine Freigabeumgehung und keine IL3000-Unterdrückung.

Erzeugung und Prüfung synthetischer Freigaben verwenden dieselbe BuildHash-Eigenschaft. Nur passende explizite Hashes werden akzeptiert; abweichende Hashes abgelehnt, alte DLL-Freigaben nicht still als EXE-Freigaben interpretiert. Format und Recovery-Architektur unverändert. Eine gesunde etablierte Recovery-Basis benötigt weiterhin keine neue Freigabe/Migration.

Ein **externer testexklusiver Startup-Hook** führt die tatsächliche normale gebündelte Produkt-EXE vor Program.Main aus, lädt die normalen Regressionassertions und verwendet nur GUID-Testprofile, prozesslokales Test-HKCU und isolierte Logs. Danach Prozessende vor realem UI-/Mutex-/Profilstart. **12 erfolgreiche Assertions am tatsächlichen Single-File-Produkt**, plus unabhängiger SHA-256-Vergleich des aufrufenden Prüfskripts mit der ausgeführten EXE. Das ist kein bloß nicht gebündelter Testharness und auch kein neues Testprofil-/Diagnoseargument im Produkt. Tool und Testassembly werden nicht ausgeliefert.

## Builds und gezielte Regressionen

Normale Debug-/Release-Builds von Produkt, Desktop-Abhängigkeiten und Harness: jeweils **0 Fehler/0 Warnungen**. Offizieller self-contained win-x64 Single-File-Publish und Installer-Build ebenfalls ohne IL3000 oder andere gemeldete Warnungen.

Zusätzliche Nachweise: **454 Assertions** über je sechs fokussierte Debug-/Release-Gruppen: Buildidentität 12, Übergangsvorbereitung 31, regulärer Startup 52, Checkpoints 109, Fortführung 8 und Recovery-UI 15. Dazu Versionstests 16, tatsächlicher Single-File-Prozess 12 und Installerprüfungen 92. [Datensparsame Prüfzusammenfassung](validation/quicklauncher-07d2a/check-summary.json).

Die vorherigen **6.933 Assertions aus 07D.2** bleiben mit ihrem ursprünglichen Geltungsbereich gültig; sie werden nicht als neue Gesamtsuite ausgegeben oder unnötig vollständig wiederholt. Native OLE-Automation bleibt fehlgeschlagen und akzeptierte Grenze. UI-Prüfungen sequenziell, kurze private Verzeichnisse wegen des dokumentierten GDI+-Pfadlängenbefunds. Ein initialer Hook-Setupaufruf wurde durch die bestehende strenge TEMP-Logroot-Prüfung abgewiesen; nur der externe Hook erhielt den korrekt benannten GUID-TEMP-Pfad. Keine Produktionsschutzprüfung gelockert.

Nach Erstellung des Release-Commits werden das Endpaket frisch daraus gebaut sowie der tatsächliche gebündelte Buildhash und die isolierte Installation/Upgradeprüfung erneut gegen dessen exakten Payload geprüft. Diese letzten Metadaten-/Hashprüfungen sind wegen der endgültigen Commitbindung erforderlich; keine erneute Vollabnahme unveränderter Funktionen.

## Tatsächlich ausgeführte Installer- und Paketprüfungen

Offizieller Inno-Setup-Prozess, vorhandener Compiler 6.7.3; stabile AppId, per-user, Windows x64, Windows 10 ab 1809, .NET self-contained. Keine neue Installer-Technologie/Abhängigkeit. **92 erfolgreiche Installerassertions**: frische Installation mit einzigartiger Testidentität, Payloadhashes/-version, Shortcuts, aktivierter/deaktivierter bzw. fremd umgeleiteter Autostart, Deinstallation und echtes 2.7.0→2.8.0-Payload-Upgrade. Die ursprüngliche 2.7.0-Datei ist bytegleich mit der installierten 2.7.0-EXE; keine alte Produkt-EXE gestartet. Datei- und Registry-Sentinels über Upgrade/Deinstallation erhalten. Alle existierenden Assertions bleiben bestehen.

Test-Installer verwendet die unveränderte Setupdefinition mit isolierter AppId, Testautostartschlüssel und privatem Installationsverzeichnis. Normaler finaler Installer kompiliert dieselbe Definition und enthält exakt den im Manifest nachgewiesenen Payload. **Keine produktive Installation/Deinstallation und kein Produktivautostart geändert.** Ein Setup mit produktiver AppId wurde nicht auf diesem Benutzerprofil installiert.

Paketprüfung: 72 reguläre Payloaddateien; Dateimanifest mit Längen und SHA-256. Vier festgelegte externe Video-DLLs bytegenau gegen den Originalmanifesthash geprüft. SBOM, Lizenzen, Quellmaterial und Herkunftsbelege erhalten; keine stille Veränderung ihrer historischen technischen Buildumgebungspfade. Neue aktuelle private Buildpfade, private Profil-/Statistik-/Aktivierungsdateien sowie externe Test-/Marketingwerkzeuge ausgeschlossen. Die drei eigenen verwalteten Assemblies sind bytegenau im tatsächlichen Bundle nachgewiesen; PE-Debugverzeichnisse enthalten nur den Reproduzierbarkeitsmarker, keine CodeView-/eingebetteten PDB-Einträge. Keine eigenen PDB-Dateien im Payload.

Keine verfügbare kontrollierbare separate Windows-Benutzerdesktop-/VM-Umgebung identifiziert; WindowsSandbox.exe und vorhandene VM-CLIs nicht verfügbar. **Kein vollständiger normaler finaler Produktstart mit realer UI/Migration/Statistik und Neustart unter einem anderen Windows-Benutzer behauptet.** Installererhalt, echte Anwendungsmigration/-persistenz im isolierten Harness, frühere persönliche Abnahmen und tatsächliche Bundle-Identitätsausführung sind getrennte Nachweise, kein Ersatzetikett für diesen fehlenden Komplettlauf. Diese konkrete Infrastrukturgrenze ist dokumentiert; kein neuer Produktfehler daraus belegt und keine künstliche Profilumleitung eingeführt.

## Dokumentation, Git-Datenschutz und Produktivschutz

READMEs, Changelog und vollständige Release Notes EN/DE geprüft; Schnellstarter 2.0 und Statistikfix verständlich beschrieben, andere Widgetfunktionen erhalten. Noch unveröffentlichte Downloads nicht als verfügbar dargestellt. Android bleibt unverändert 1.1.7. Keine historische Statistikrettung oder Verlustrekonstruktion versprochen.

Die 42-Commit-/879-Blob-Historienprüfung aus 07D.1 bleibt gültig. Ergänzende neue Änderungen auf persönliche Pfade, Rohbelege, Aktivierungs-/Statistik-/Registrydateien, Schlüssel/Token und unbeabsichtigte Binärdateien geprüft; neue technische Nachweise datensparsam. Keine History-Umschreibung, kein Merge/Rebase/Push in dieser Korrekturphase. Alle 26 anfangs offenen Dateien inventarisiert und erhalten; Änderungen im ausdrücklich freigegebenen Umfang nachvollziehbar im Release-Commit gesichert.

Dieselbe laufende produktive Instanz bleibt erhalten; keine Starts/Stops, überschriebenen produktiven Binärdateien, Installation, Autostartänderung, Ressourcenbereinigung, Remigration, Recovery-Umstellung oder Statistikrekonstruktion durch den Agenten.

## Entscheidung und verbindlicher Haltepunkt

**CONDITIONAL GO. Lokale Phase 07D.2 abgeschlossen**, D2-B01/D2-B02 geschlossen, kein weiterer nachgewiesener offener Release-Blocker. Bekannte Nachweisgrenzen einschließlich des konkret nicht vorhandenen separaten Windows-Benutzer-Komplettstarts offen benannt; keine pauschale Analyzer-Bereinigung oder neue Entwicklungsaufgabe daraus abgeleitet.

Auf ausdrückliche **07D.3-Veröffentlichungsfreigabe** warten. Kein endgültiger Tag, Push, GitHub-Release/öffentlicher Upload, Websiteänderung/Deployment, produktive Installation oder Löschen von Entwicklungsbranches. Der [Veröffentlichungsplan](QUICKLAUNCHER_20_PHASE_07D3_PUBLICATION_PLAN.md) bleibt verpflichtend; 07D insgesamt erst nach unabhängig verifiziertem Remote-/Release-/Websiteabschluss beendet.

## Historischer angehaltener 07D.2-Stand vor der ausdrücklich freigegebenen Korrektur

Der folgende Bericht bewahrt die ursprünglichen Fehler, damaligen Artefaktwerte und NO-GO-Entscheidung unverändert. Seine offenen Status-/Commit-/Dateiangaben werden durch den aktuellen Abschluss oben ersetzt und sind keine aktuellen Endprüfsummen.

# Phase 07D.2 – lokale Release-Vorbereitung 2.8.0, sicher angehalten

Stand 08.12.2026. **Nicht abgeschlossen. NO-GO für ein endgültiges Release-Paket und Veröffentlichung, bis die beiden unten benannten konkreten Paket-/Single-File-Befunde geklärt und behoben sind.** Gemäß Abschnitt 12 des Auftrags nach relevantem neuem Paketfehler angehalten. Keine automatische Produktkorrektur, keine pauschale Analyzer-Bereinigung. Die abgeschlossene lokale Fast-forward-Integration aus [07D.1](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md) bleibt erhalten.

## 1. Git und bisherige Änderungen

Aktueller Branch **master**, HEAD **194b9a36857e1a693d2ea8ed86ca20089d2570cc**. Statistikimplementierung/-abnahme zuvor 9ec4f4f, akzeptierte 13 Endunterlagen als 194b9a3 gesichert. origin/master tatsächlich auf 5ffe617 abgeglichen; kein Push. Entwicklungsbranches einschließlich feature/quicklauncher-20-phase-07 erhalten.

Versions-, Dokumentations-, Testeinstiegs- und Installer-Vorbereitungsänderungen bleiben **uncommittet/unstaged**, Index leer. Kein Release-Commit: dessen Voraussetzung erfolgreiche Paketprüfungen ist nicht erfüllt. Historische Berichte und Nachweise bleiben erhalten. Keine ungeprüften Artefakte als endgültige Veröffentlichung ausgegeben.

## 2. Version und Dokumentation

Relevante Stellen inventarisiert: Produktprojekt Version **2.8.0**, AssemblyVersion/FileVersion **2.8.0.0**, explizite InformationalVersion **2.8.0**. About-/Updateanzeige lesen vorhandene Assemblymetadaten, Installer-Version wird aus Projektmetadaten abgeleitet. Internes Marketingmanifest auf 2.8.0 angepasst, ursprüngliche Fixture-Profilversion bleibt historisch unverändert. Android eigenständig **1.1.7**, weder neu gebaut noch versioniert; keine Abhängigkeiten aktualisiert.

Englisches und deutsches README um den vollständigen benutzerrelevanten Schnellstarter-2.0-Umfang, Statistikfix und verständliche Upgrade-/Downgradehinweise ergänzt; andere Widgetfunktionen und bisherige Downloads erhalten. Weitere drei README-Sprachen mit ehrlichem Vorbereitungsstatus und EN/DE-Verweisen. [Changelog](../CHANGELOG.md) und vollständige [Release Notes EN/DE](release-notes-2.8.0.md) vorbereitet. Keine Wiederherstellung verlorener Statistiken versprochen. Veröffentlichungslinks zu 2.8.0 nicht als bereits verfügbar ausgegeben.

## 3. Tatsächliche Builds und Regressionen

Exakter integrierter master-Commit zunächst per privatem git archive exportiert. Normale Produkt-/Desktop-Abhängigkeits-/Harness-Builds **Debug und Release jeweils 0 Fehler/0 Warnungen**. Nach Versionsanhebung und additivem Domänen-Testeinstieg erneut beide normalen Builds mit **0 Fehler/0 Warnungen**. Keine laufenden produktiven Binärdateien überschrieben.

**30 abschließende Fokusgruppen, 6.933 erfolgreiche Assertions** auf dem integrierten und versionierten Arbeitsstand; Debug 466, Release 6.467. [Vollständige datensparsame Liste](validation/quicklauncher-07d/check-summary.json).

Abgedeckt: Modell 100, Persistenz 92, Migration 90, Integration 92, Mehrinstanz 70, Darstellung 820, Minis/03D 93, 03E 260, Dialoge/03F 275, Multistarter/04 332, Umwandlung 371, Drag-Domäne/Safety 144, normaler Start 52 in beiden Konfigurationen, Checkpoints 109 in beiden Konfigurationen, Fortführung 8, Recovery-UI 15 und Übergangsvorbereitung 31; Statistik-Sicherheit 153 und Consumer 140 jeweils Debug/Release, tatsächliche 2.7.0-Dateikompatibilität 5, Lokalisierung 12 in beiden Konfigurationen, Video 402, Besucher/MainForm/Wallpaper/Widgetintegration 2.797, Favicon-Datenschutz 1 und Ergebnis-Retention 3. Keine unterschiedlichen historischen Läufe als neue Gesamtsuite addiert.

Der neue Testeinstieg `--launcher-06-domain-checks` ruft ausschließlich bestehende Domänen-/Safety-Assertions im vorhandenen STA-Kontext auf. Originale vollständige OLE-Gruppe, Assertions und 240-Sekunden-Limit unverändert erhalten. Keine bestandene aktuelle Default-Suite und keine neue native OLE-Abnahme behauptet. Alle UI-Prüfungen sequenziell, kein gleichzeitiger Analyzer-Build.

Ein erster Besucher-Integrationslauf scheiterte nach 187 Assertions im Bild-Handoff: GDI+ konnte im langen privaten Fixturepfad die temporäre Datei nicht speichern. Die Quellbilder lagen bereits unter 235 Zeichen langen Namen, temporäre still-GUID-Dateien überschreiten dort die klassische Pfadlänge. Dieselben unveränderten Binärdateien in einem kurzen privaten Verzeichnis: isolierte betroffene Gruppe 11/11 und vollständiger Besucher-Nachlauf **2.797/2.797** erfolgreich. Kein Test abgeschwächt, kein Produktfix. Erstfehlschlag bleibt ausdrücklich dokumentiert und wird nicht als bestanden umgedeutet; kurze private Pfade für weitere UI-Prüfungen verwenden.

## 4. Konkrete neue Blocker

### D2-B01 – offizieller Installer-Build bricht beim Versionslesen ab

`installer/Build-Installer.ps1` verwendet `[string]$projectXml.Project.PropertyGroup.Version`. Das Produktprojekt besitzt mehrere PropertyGroups, darunter die bedingte Marketinggruppe. Die XML-Mitgliedssammlung wird als Zeichenfolge mit führendem Leerzeichen vor 2.8.0 verarbeitet. Die vorhandene strenge Versionsvalidierung bricht mit **Unsupported release version** ab. Derselbe Zugriff auf PropertyGroup-Metadaten wird auch im Installer-Testskript verwendet und muss mitgeprüft werden.

Kein Inno-Compileraufruf des normalen Installers erreicht; kein finaler 2.8.0-Installer erzeugt und keine isolierte Installation ausgeführt. Verfügbarer bisheriger Compiler: Inno Setup **6.7.3**, gültige Authenticode-Signatur des Compilers; daraus keine Signierung des Produkts ableiten.

**Gezielter Korrekturvorschlag:** explizite eindeutige Version-/FileVersion-Elemente statt Stringifizierung der PropertyGroup-Sammlung lesen; Mehrdeutigkeit weiterhin ablehnen, Format- und Konsistenzvalidierung erhalten. Build- und Testskript mit derselben Mehrgruppen-Projektdatei prüfen. Keine bloße Lockerung der Regex und keine neue Installer-Technologie.

### D2-B02 – Single-File-Publish meldet IL3000 im Recovery-Freigabepfad

Der normale self-contained win-x64 Single-File-Publish erreicht die Ausgabe, meldet jedoch **IL3000** in `LauncherRecoveryTransitionApproval.BuildHash`: der Hash wird über `File.ReadAllBytes(typeof(...).Assembly.Location)` gebildet. Bei eingebetteten Single-File-Assemblies ist Location leer. Die Funktion ist Teil der Prüfung der konkreten Build-Hash-Freigabe für einen Recovery-Übergang. Dieser konkrete Aufruf ist daher für den gebündelten Installerstand nicht nachgewiesen funktionsfähig; Warnung nicht unterdrücken oder als allgemeine Analyzer-Altlast abtun. Der Fehler liegt vor Schreibfreigabe und ist keine Erlaubnis, Schutzprüfungen zu umgehen. Kein produktiver Übergang zum Testen.

**Gezielter Korrekturvorschlag:** Identität der tatsächlich auszuführenden Datei für gebündelte Produktbuilds eindeutig und überprüfbar bestimmen; bei normalen nicht gebündelten Builds bisherigen Assemblyhash-Vertrag erhalten. Passende Hashfreigabe und Fail-closed-Verhalten beibehalten, keine pauschale Aktivierungs-/Recovery-Umgehung. Durch isolierte gebündelte und nicht gebündelte Prüfungen absichern, anschließend normale Publish-/Installer-/Upgradeprüfungen wiederholen. Kein Architekturumbau erforderlich.

Beide Befunde wurden festgestellt und dokumentiert, **noch nicht korrigiert**. Wegen der ausdrücklichen Anhalteanweisung keine weiteren Release-Builds, Installationen oder Abschlusscommits nach diesem Befund vorgenommen.

## 5. Paket- und Installationsstatus

Offizieller Prozess bleibt self-contained win-x64 / .NET 10 / Windows 10 ab 1809 / Inno Setup mit stabiler AppId und per-user Installation. Normales Release, kein Marketing-/Diagnose-/Testmodus. In der Vorbereitung wurden additive Publish-Einstellungen zum Ausschluss eigener Debugsymbole und zur neutralen Pfadabbildung sowie ein optionaler vollständiger SourceRevision-Hash vorbereitet. Entwicklertools-Debugbuilds unverändert. Diese Änderungen sind noch kein abschließend geprüftes Veröffentlichungspaket.

Ein vorläufiger normaler Single-File-Publish wurde erstellt, **nicht gestartet, nicht installiert, nicht zur Veröffentlichung freigegeben und keinem finalen Release-Commit zugeordnet**:

| Datei im privaten Auditverzeichnis | Größe | SHA-256 |
|---|---:|---|
| `validated-publish/WallpaperControl.exe` (nur vorläufige Ausgabe) | 185590341 Bytes | fe0cac16a767980ea66010ef78b579e27275682f1a99e787c3a070e6e83fc334 |

Datei-/Produktversion **2.8.0.0 / 2.8.0**, Authenticode **NotSigned**. Der Verzeichnisname bedeutet keine abgeschlossene Paketvalidierung. Private absolute Pfade und Rohlogs außerhalb Git. Kein endgültiger Installer, öffentliches Manifest oder finale SHA256SUMS vorhanden; keine veralteten 2.7.0-Artefakte als neue Endpakete ausgegeben.

Die vier festgelegten externen Video-DLLs, Lizenzen und Herkunftsbelege dürfen nicht still ersetzt werden. Vorhandene technische Buildumgebungspfade in der bereits öffentlichen Runtime-Provenienz sind von neuen persönlichen Benutzerbelegen zu unterscheiden. Vollständige Endpaketprüfung auf Laufzeitvollständigkeit, native Architektur, PDB-/Quellpfade, private Dateien, Lizenzen, Provenienz und Dateimanifest **noch ausstehend**. Keine Signierung oder Sicherheitsgarantie behauptet.

Bestehende isolierte Installerprüfung additiv für ein tatsächliches 2.7.0→2.8.0-Payload-Upgrade und Datei-/Registry-Sentinels vorbereitet, ursprüngliche Assertions erhalten. Der vorhandene 2.7.0-final-publish wurde rein lesend mit der installierten 2.7.0-EXE verglichen: SHA-256 **5120803f39446dfc664ca4dc445880e79311fa1a480e286928377efc76ea1956**, bytegleich. **Nicht ausgeführt**, weil der offizielle Build vorher abbrach. Diese vorbereiteten Prüfungen sind keine bestandenen Installationsnachweise.

Für einen vollständigen normalen Produktstart im isolierten Windows-Benutzerprofil ist kein tatsächlicher Nachweis aus dieser Phase vorhanden. Reale Appstart-/Neustart-/Statistik- und Migrationspfade sind durch den isolierten Harness und frühere persönliche Abnahmen belegt, ersetzen aber keinen gestarteten finalen Single-File-Installerstand. Nach den Korrekturen Möglichkeiten der vorhandenen isolierten Infrastruktur erneut konkret bewerten; keinen produktiven Test oder Profil-Override einführen.

## 6. Produktiver Betrieb und bekannte Grenzen

Dieselbe persönlich gestartete primäre Instanz blieb erhalten. Kein eigener Start/Stop, keine produktive Installation/Deinstallation, Autostartänderung, Statistikrekonstruktion, Migration, Recovery-Umstellung oder Ressourcenbereinigung. Installierte Version weiterhin 2.7.0, nicht durch diese Vorbereitungen geändert. Normale laufende Statistikfortschreibung ist erwarteter Benutzerbetrieb.

Akzeptierte Grenzen aus 07C.3 unverändert: native OLE-Automation fehlgeschlagen trotz erfolgreicher persönlicher Praxis; kein abrupter VM-Neustart, keine universelle Hardware-/DPI-Abdeckung, keine physische Stromausfallsicherheitsgarantie, keine allgemeine Mehrprozess-Statistikdatenbank und keine historische Statistikrekonstruktion. Erweiterte Analyzer-Befunde bestehen; keine pauschale Bereinigung begonnen. Diese Grenzen sind nicht die neuen Blocker: D2-B01/D2-B02 betreffen konkret die jetzt erstmals geprüfte normale Installer-/Single-File-Auslieferung.

## 7. Empfehlung und Haltepunkt

**07D.1 lokal abgeschlossen; 07D.2 angehalten und noch nicht freigabefähig.** Als nächster begrenzter Auftrag D2-B01/D2-B02 gezielt korrigieren, isoliert nachweisen, betroffene Builds/Tests/Pakete neu erstellen und erst nach Erfolg den Release-Commit sowie die eindeutige Endartefaktzuordnung herstellen. Keine neuen Komfortfunktionen, keine Architekturarbeit, kein historischer Statistikrestore.

Der [07D.3-Veröffentlichungsplan](QUICKLAUNCHER_20_PHASE_07D3_PUBLICATION_PLAN.md) ist vorbereitet, bleibt aber zusätzlich zur fehlenden Veröffentlichungsfreigabe durch den unvollständigen lokalen Abschluss gesperrt. Kein Push von master, endgültiger Tag, GitHub-Release/Artefaktupload, Websiteänderung/Deployment oder Löschen von Entwicklungsbranches. **Auf gezielte weitere Freigabe nach diesem Blockerbericht warten.**

## 8. Abschließender angehaltener Git-Status

master auf 194b9a3; **26 vorbereitende Dateien offen, sämtlich unstaged; Index leer**. Kein abschließender Release-Commit und kein endgültiges Paket. Private Audit-/Publishausgaben bleiben außerhalb Git. `git diff --check`, lokale Dokumentlinks, JSON und datensparsame neue Unterlagen zum Haltepunkt geprüft. Laufende Instanz unverändert. Die verbleibenden Änderungen nicht ungeprüft committen oder als fertigen 2.8.0-Release ausgeben.
