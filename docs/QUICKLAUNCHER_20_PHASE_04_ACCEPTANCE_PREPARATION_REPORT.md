# Phase 04 – Vorbereitung der produktiven Abnahme

Historischer Vorbereitungsstand, 06.12.2026. Der später ausdrücklich freigegebene Wechsel ist im [Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_04_ACTIVATION_REPORT.md) dokumentiert. Zum folgenden Prüfzeitpunkt: **vollständig vorbereitet, nicht produktiv aktiviert.** Die isolierte Umsetzung und synthetischen Vorschauen sind freigegeben; persönliche produktive Funktionsabnahme und gesonderte Wechsel-Freigabe stehen aus. Keine Phase 05/06.

## 1. Implementierung und Git

Tatsächlichen Git-Status und Zugehörigkeit sämtlicher Änderungen geprüft: ausschließlich Phase-04-Quellen, Tests, aktive Dokumentation und synthetische Medien. **41 Dateien** gesichert als:

**`4328dc194ca0abc2a56913f38ee85a6860d3b9e4`** — `feat: implement multi launcher editor runner and process checks (phase 04)`.

Branch durchgehend **`feature/quicklauncher-20-phase-04`**, Basis `23f1ae4` mit vollständig abgeschlossener Phase 03. Nach Implementierungscommit sauberer Git-Status, leerer Index. Keine privaten Daten oder Aktivierungsdateien committet. Kein Merge, Rebase oder Push.

Vorbereitung aus einem separaten exakten Git-Archiv dieses Commits. Gegenüber dem gesicherten Anwendungscode keine weiteren Implementierungs- oder Designänderungen. Die nachgelagerten Vorbereitungsunterlagen werden separat als reine Dokumentation gesichert; danach Arbeitsverzeichnis/Index sauber. Die Aussagen zur uncommitteten Übergabe im ursprünglichen [Implementierungsbericht](QUICKLAUNCHER_20_PHASE_04_REPORT.md) beschreiben dessen damaligen Abschlussstand.

## 2. Separater normaler Release-Kandidat

Normales Produktpaket aus dem privaten Commit-Archiv erstellt:

`dotnet publish WallpaperControl/WallpaperControl.csproj -c Release -r win-x64 --self-contained true -p:MarketingExport=false -p:PublishSingleFile=false -o <neues separates privates Kandidatenverzeichnis>`

Erfolgreich, keine Fehler oder Warnungen. Produkt- und Marketing-Build getrennt; Marketing-Render-Typ ausgeschlossen, Multistarter-Runner enthalten. Version unverändert **2.7.0 / 2.7.0.0**. Installierte Version und alte Kandidaten nicht ersetzt.

**475 Dateien / 304.264.175 Bytes**, vollständig nach relativen Pfaden, Länge und SHA256 inventarisiert, schreibgeschützt und mit unabhängigem Hashverfahren nochmals verifiziert.

| Beleg | SHA256 |
| --- | --- |
| Normaler EXE-Apphost | `096F7564CB175AEC7B3B98AA9E9EFB9AE6470236E13A271B252E85481FB8011A` |
| Kandidaten-DLL | `3BB82BC39DFFC64E72F9356431FAEF6DD6A006916A34A7556A49EF09A4D6C1D1` |
| Privates Paketmanifest | `55CC814E7C77C980ED7DCA8A88E57CD227DACE7676CFF9A815B8A2BEAC1399C4` |
| Git-Quellarchiv | `5DC61ACBE7A7A5502888B0F24979F3AAD9F5ADD50D71C707A84B13D7EB2899CD` |

Neuer Anwendungscode liegt in der DLL; der unveränderte Apphost allein identifiziert den Kandidaten nicht ausreichend. Exakte separate Pfade, Manifest, Kontext und **nicht ausgeführter** geplanter Startbefehl sind privat außerhalb Git zugeordnet. **Die normale Kandidaten-EXE wurde nicht gestartet.**

## 3. Erneute Prüfungen und Build

Alle **20 relevanten Prüfgruppen erneut aus dem Commit-Archiv ausgeführt: 3.398 Prüfungen erfolgreich**, davon 208 Phase-04-Prüfungen. Keine vorhandene Prüfung entfernt oder abgeschwächt. Reale Benutzerprogramme wurden durch Multistartertests nicht gestartet; dafür ausschließlich isolierte Startadapter und kontrollierte Zeitgeber verwendet.

| Gruppe | Erfolgreich |
| --- | ---: |
| Phase 04 | 208 |
| Phase 03A / 03B / 03C | 146 / 24 / 20 |
| Phase 03D / 03E / 03F | 93 / 260 / 275 |
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Widget / Website-Icon / Integration | 135 / 114 / 92 |
| Production-Host / Mehrinstanz | 46 / 70 |
| Darstellung / Completion / Usability | 820 / 99 / 112 |
| Shared UI / Widget-Navigation | 30 / 572 |

Regressionstestprojekt samt Anwendung in Release erfolgreich gebaut: **0 Warnungen, 0 Fehler**. Zusätzlich normaler selbstständiger Release-Publish erfolgreich und ohne Warnungen/Fehler. Prüfprotokolle, Prüfsummen und Zusammenfassung privat gesichert. Erzeugte Testvorschauen blieben im privaten Quellarchiv; freigegebene versionierte Medien unverändert.

## 4. Aktueller tatsächlicher Bestand – ausschließlich lesend

Separater Verifier lädt die **byteidentische Kandidaten-Assembly**, ohne produktive Factory, UI-Start, Migrator oder Writer. Native Registry-Rohwerte, vollständige DTOs, Ressourcen und bestehende Recovery-Verträge werden gelesen und geprüft. Maßgeblich ist der jetzt tatsächlich bestätigte Bestand, keine frühere Sollanzahl.

| Prüfung | Beobachtung / Ergebnis |
| --- | --- |
| V2-Dokument | **Schema 2, Revision 47**; gültiges Modell und vollständige Darstellbarkeit |
| Bestand | **1 Widget, 11 Einzelstarter, aktuell 0 Launcher-Ordner und 0 Multistarter** |
| IDs, Ziele, Reihenfolge, Namen | Vollständig im Rohdokument enthalten; vor/nach Vorbereitung bytegleich |
| Positionen, Abmessungen, Darstellung | Vollständige aktuelle Widget-DTOs erfasst und unverändert |
| Icons / Ressourcen | **8 eigene Referenzen**, keine fehlende; **0 externe Ressourcenreferenzen**; alle **321 Dateien** des aktuellen Launcher-Baums eingeschlossen |
| Herkunft / Legacy | Abgeschlossene Migrationsherkunft, SourceHash, Migrationsanker, PlanReference und ContextHash gültig; aktueller Legacy-Rohwert unverändert |
| Übrige Widget-Einstellungen | **133 native Werte in 5 Registry-Schlüsseln** einschließlich Datentyp und Rohbytes erfasst und unverändert |
| Schema / Persistenz | Modell-, JSON-, Validierungs-, Repository-/Backup-/Recovery- und Aktivierungsverträge gegenüber 03F unverändert; keine Migration |

Vorher-/Nachher-Verifier bestätigen identische V2-/Legacy-Hashes, vollständige Widget-Snapshots, Ressourcenreferenzen und Recovery-Bindung. Keine produktiven CRUD-, Programmstart- oder Fehlertests. Bei späteren Benutzeränderungen muss vor Wechsel der dann aktuelle Gesamtbestand erneut geprüft und gesichert werden.

## 5. Format-2-Aktivierung und Recovery

Bestehende konkrete Datei unverändert: SHA256 **`339FE579E7E4A98499FBE7A271A5FD440B812F2305F1B1658AC1D1A6DD1CBF5C`**. Mit der neuen Kandidaten-Assembly geprüft: SID/Profil, Registry- und Ressourcenidentität, Legacy-Hash, abgeschlossene Herkunft, Mindestrevision und Recovery-Bindung gültig. **Format 2, `MigrationApproved=false`**.

Sämtliche vorhandenen Backup-/Recovery-Belege werden nach dem Kandidatenvertrag akzeptiert, einschließlich geschütztem Migrationsoriginal, Plan, Backupzeugen und Journal-Abschlusszuständen. Keine Aktivierungs- oder Recovery-Sperre festgestellt. Keine Belege oder Freigabedateien umgeschrieben oder neu erzeugt.

Die bestehende konkrete Datei ist profil-/herkunfts-/recoverygebunden und technisch weiter verwendbar; keine neue konkrete Aktivierungsdatei erforderlich. Dies ersetzt **nicht** die gesondert ausstehende ausdrückliche Freigabe zum Start genau dieses Phase-04-Kandidaten.

## 6. Prozess, Installation und Autostart

Zu Beginn, unmittelbar vor der akzeptierten Sicherung und am Abschluss **0 primäre WallpaperControl-Instanzen und 0 zugehörige Profil-WebView-Prozesse**. Keine produktive Instanz gestartet oder beendet. Eine nicht laufende Instanz wurde nicht eigenmächtig gestartet.

Installations-/Autostartbelege vorher/nachher identisch: installierte **2.7.0.0** samt EXE-Hash; HKCU/HKLM Run/RunOnce beider Registry-Ansichten, Startup-Dateien/-Shortcutziele und relevante geplante Tasks. Keine WallpaperControl-Autostarteinträge/-Startupziele/-Tasks aktiv vorhanden; Legacy-Autostart weiter deaktiviert. Keine dauerhafte Umstellung vorgenommen.

## 7. Vollständige private Vorbereitungssicherung

Nach vollständigem Testende bei ruhendem Profil frisch erstellt:

- Vollständige Local-/Roaming-Anwendungsdatenbäume: **15.584 Dateien / 2.162.339.191 Bytes**, zusätzlich sämtliche **1.606 Verzeichnisse**, einschließlich leerer Verzeichnisse.
- Native Registry-Exporte sowie alle **133 Werte / 5 Schlüssel** einschließlich Datentyp und unveränderter Rohbytes.
- Alle Launcher-Ressourcen, regulären Backups, geschütztes Legacy-Original, Migrations-/Recovery-Belege und beide bestehenden Aktivierungsdateien.
- Erster Prüflauf liest sämtliche Kopien zurück und prüft danach die Originale/native Werte erneut. Unabhängiger zweiter Lauf verwendet einen anderen Hashpfad (`hashlib.file_digest`), liest alle Quellen/Kopien erneut und verifiziert Verzeichnisse, Registry, Rohdokumente, Aktivierungskopien und beide Kandidatenpakete.
- Ergebnisse **FullyVerified** und **IndependentlyVerified**. Lange Pfade durch Extended-Length-Zugriff unterstützt. Alle Einzelbelege außerhalb Git.

Nach Abschluss rund **1.101,52 GiB frei**; eine weitere vollständige Sicherung des beobachteten Bestands einschließlich 1 GiB Reserve benötigt rund **3,02 GiB**. Vor Wechsel erneut messen.

**Dokumentierte Abweichung:** Der erste Sicherungsversuch während noch laufender bestehender UI-Regressionen wurde wegen einer Logänderung verworfen. Der vorhandene globale AppLogger schreibt auch aus diesen Tests INFO-Diagnosen ins Anwendungslog. Vergleich bestätigte reine Log-Anhänge; alle übrigen Anwendungsdateien einschließlich Statistikdateien waren unverändert. Keine Logbereinigung oder Rücksetzung. Der unvollständige Versuch bleibt privat als nicht akzeptiert gekennzeichnet. Die oben beschriebene neue vollständige Sicherung entstand erst nach Testende; ihre Quellen und Kopien sind exakt und stabil. Kein ungeklärter Datenbestandsblocker daraus abgeleitet.

Diese Vorbereitungssicherung ist ein verifizierter Beleg, **kein Ersatz für eine neue vollständige ruhende Sicherung unmittelbar vor dem späteren produktiven Wechsel** und keine automatische Restore-Erlaubnis.

## 8. Konkreter vorbereiteter Wechselablauf

Privater Status: **`PREPARED_NOT_AUTHORIZED_TO_SWITCH`**. Paket-/Commitkontext, konkrete unveränderte Format-2-Datei, Bestands-/Rohwert-/Ressourceninventare, Prozess-/Autostartbelege, akzeptierte Sicherung, Rückwechselunterlagen und geplanter Startbefehl eindeutig zugeordnet.

Erst nach gesonderter ausdrücklicher Wechsel-Freigabe:

1. Commit, vollständiges Kandidatenpaket und dessen Manifest, konkrete Format-2-Datei samt Hash sowie aktuellen Gesamtbestand erneut lesend prüfen. Recovery und Speicherplatz neu bestätigen. Bei unerklärter Abweichung oder Blocker anhalten.
2. Prozesszustand neu feststellen. Falls inzwischen aktiv: ausschließlich reguläres Tray-Beenden; vollständiges Ende einschließlich zugehöriger Profil-WebViews bestätigen. Keine erzwungene Beendigung.
3. Unmittelbar vor Start eine frische vollständige ruhende private Sicherung aller aktuellen Dateien, Verzeichnisse, nativen Registry-Werte und Aktivierungs-/Migrations-/Recovery-Belege erstellen und unabhängig verifizieren.
4. Ausschließlich genau den vorbereiteten separaten normalen Phase-04-Kandidaten mit bestehender gültiger konkreter Format-2-Datei starten. Keine Migration, automatische Rücksetzung oder Legacy-Fallbacks.
5. Genau eine richtige primäre Instanz, tatsächlichen EXE-/DLL-Stand, erfolgreiche V2-Aktivierung, unveränderte vollständige Dokumente/IDs/Einträge/Ordner/Ressourcen/Positionen/Darstellungen, übrige Widgets, Herkunft/Recovery, Startlog, Installation und Autostart prüfen. Keine eigenen produktiven CRUD-/Start-/Fehlertests. Den bekannten Statistikbefund separat beurteilen, keine eigenmächtige Korrektur.
6. Laufenden Kandidaten dem Benutzer überlassen; [konkretisierte persönliche Checkliste](QUICKLAUNCHER_20_PHASE_04_MANUAL_ACCEPTANCE.md) und exakten Startbefehl für reguläres Beenden/Neustarten übergeben. Persönliche Ergebnisse nicht vorwegnehmen.

## 9. Rückwechselmöglichkeit und Grenzen

Der bisherige normale **03F-Kandidat `fd5d099`** bleibt vollständig erhalten; alle **475 Paketdateien** wurden gegen dessen ursprüngliches Manifest erneut geprüft. Zusätzlich hat ein separater lesender Verifier mit der ursprünglichen 03F-Assembly den aktuellen Revision-47-Bestand samt Format-2-/Recovery-Belegen erfolgreich akzeptiert. Der heute gesicherte Vorwechselstand ist damit mit 03F kompatibel.

**Nach Erzeugung neuer Multistarter ist 03F kein allgemein verlustfreier Rückweg.** Das unveränderte Schema 2 bedeutet keine rückwärts gleiche Darstellungs-/Bearbeitungsfähigkeit. Ein älterer Stand darf neue Multistarter nicht still verwerfen, flach umdeuten oder durch Remigration ersetzen. Auch ältere flache Kandidaten sind für verschachtelte Ordner keine allgemeine Rückkehrlösung.

Ein kontrollierter Rückwechsel wäre ein **gesonderter Auftrag**: zuerst den dann aktuellen Nachwechselbestand samt Ressourcen vollständig sichern; Unterschiede und mögliche Verluste gegenüber der Vorwechselsicherung erklären. Nur nach konkreter Entscheidung regulär beenden, konsistenten bestätigten Daten-/Recovery-/Ressourcenstand herstellen und alten Kandidaten mit erneut gültiger Freigabe prüfen. Eine Rücksicherung auf den Vorwechselstand würde danach entstandene Änderungen verwerfen; sie wird weder automatisch ausgeführt noch als verlustfrei zugesagt. Keine fertige automatische Restore-Aktion eingerichtet.

## 10. Offene Punkte und Haltepunkt

Keine bekannten technischen **Vorbereitungsblocker** beim beobachteten Bestand. Es fehlt bewusst die gesonderte Wechsel-Freigabe; tatsächlicher produktiver Phase-04-Start und persönliche Funktionsabnahme stehen aus. Der ältere produktive Statistikbefund bleibt separat offen; diese Vorbereitung ist keine produktive Statistikfehlerbehebung. **R20/R21 bleiben verpflichtende Phase-07-Release-Gates.**

Keine produktive Aktivierung, Änderung realer Benutzerkonfigurationen oder Statistikdaten, Prozessbeendigung, Remigration, Designänderung, Ressourcenbereinigung, Versionsanhebung, Installation oder Autostartänderung. Keine Phase 05/06, kein Merge/Rebase/Push.

**Halt zur gesonderten Wechsel-Freigabe. Kandidat nicht starten.**
