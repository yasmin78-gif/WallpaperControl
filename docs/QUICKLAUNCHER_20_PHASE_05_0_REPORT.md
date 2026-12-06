# Phase 05.0 – regulärer V2-Start und Entwicklungsbetrieb

**Persönlich vollständig abgenommen: alle sieben Prüfpunkte erfolgreich; regulärer F5-Start durch den Benutzer bestätigt.** Phase 04 ist durch den Benutzer produktiv abgenommen und auf `feature/quicklauncher-20-phase-04` als **`afed9f5`** abgeschlossen. Von diesem sauberen Stand wurde **`feature/quicklauncher-20-phase-05`** erstellt. Phase 05.0 bleibt zur Prüfung uncommittet und unstaged; keine eigentlichen Ordner-/Widget-Umwandlungen aus Phase 05 und keine Phase 06.

## 1. Bisherige Ursache

`Program.Main` wertete bisher ausschließlich den expliziten Parameter `--launcher-v2-approval=…` aus. Ohne ihn blieb der V2-Kontext null und `new MainForm()` startete den Legacy-Pfad. F5 baute zwar den aktuellen Code, aktivierte dessen V2-Funktionen aber nicht. Die separaten Kandidaten verwendeten dagegen eine konkrete private Format-2-Datei.

Debug und Release unterscheiden sich dabei nicht grundsätzlich; Debug führt zusätzlich den vollständigen Lokalisierungsaudit aus. Die überprüften Projekt-/Benutzereinstellungen enthalten keinen erforderlichen Aktivierungsparameter und keinen umgebogenen Debug-Start auf ein Kandidatenverzeichnis. Eine bereits laufende primäre Instanz wird weiterhin über den bestehenden Single-Instance-/Remote-Mechanismus angesprochen und nicht ersetzt oder beendet.

## 2. Neue Startarchitektur

`LauncherRegularStartup.Select` ist die gemeinsame Startauswahl von `Program.Main`: ohne expliziten Kompatibilitätsparameter wird immer `LauncherAggregateContext.CreateRegular` verwendet. Der anschließende MainForm-Aufruf erhält stets einen gültigen V2-Kontext; kein parameterloser Legacy-Ersatzpfad. Normalstart, F5, Strg+F5, direkte Debug-/Release-EXE und `--tray` verwenden dieselbe Architektur. Damit benötigen auch spätere reguläre Installation und Autostart keine privaten Kandidatenpfade oder Freigabedateien; Installation/Autostart wurden hier nicht verändert.

Die produktive Factory verlangt vor dem ersten Profilzugriff weiterhin den echten primären Single-Instance-Besitz. SID, Benutzerprofil, Ressourcenwurzel und Registry-Identität werden aus dem aktuellen Windows-Kontext bestimmt. Keine fest codierten Benutzerpfade, SIDs oder privaten Aktivierungswerte. Der produktive Store prüft den Besitz und die unveränderte Legacy-Quelle weiterhin bei Zugriffen. Genau ein Aggregatkontext und derselbe zentrale Writer bleiben verbindlich.

## 3. Bereits migrierter Bestand

Ein gültiges V2-Modell allein genügt nicht zur Schreibfreigabe. Der reguläre Start liest das durch die gespeicherte Migrations-ID bezeichnete **geschützte Originalpaket** mit den bestehenden Prüfsummen-/Ressourcenprüfungen. Original-Rohwert, Migration-ID, SourceHash, ursprünglicher Kandidat, Planversion, ContextHash und ursprünglicher Ressourcenpfadkontext müssen zusammenpassen.

Der ursprüngliche Titel wird aus dem geschützten Plan gelesen, nicht aus heutigen Widget-Namen oder der aktuellen UI-Sprache neu berechnet. Daraus wird ein ausschließlich im Speicher liegender Format-2-Prüfkontext erzeugt und die bestehende `VerifyState`-Prüfung wiederverwendet: Herkunft, geschütztes Original, sämtliche Backups, Journal-Belege, Revision, Profil-/Root-/Store-Bindung und ungeklärte Schreibausgänge bleiben geschützt.

**Die Recovery-Bindung ist identisch zur bisherigen konkreten Format-2-Aktivierung.** Vorhandene Journale werden weder umgeschrieben noch ersetzt. Keine private Datei wird im regulären Start gesucht, gelesen oder kopiert. Gültige bestehende Dokumente werden beim Start nicht neu serialisiert, zurückgesetzt oder migriert; alle IDs, Ordner, Multistarter, Ressourcen, Positionen und Einstellungen bleiben im bestätigten Rohdokument erhalten.

## 4. Neue Profile und echte Legacy-Erstübernahme

| Ausgangsstand | Reguläres Verhalten |
| --- | --- |
| Kein V2, keine Legacy-Konfiguration, keine alten Launcher-Belege | Ein natives V2-Profil mit einem zunächst deaktivierten leeren Schnellstarter erstellen. Keine künstliche Legacy-Konfiguration und keine erfundene Migration |
| Legacy-Konfiguration, V2 fehlt, keine früheren V2-/Recovery-Belege | Read-only-Vorschau mit Eintrags-/Reparatur-/Archivzahlen; einmalige Bestätigung in der Anwendung, standardmäßig Nein. Danach bestehender geschützter Migrationskoordinator |
| Gültiges migriertes V2 | Bestehende Herkunft/Backups/Recovery verifizieren, ohne neue Migration oder Nachfrage weiterverwenden |
| Gültiges natives V2 | Profilgebundenen Ursprung und Abschluss, Backups und Recovery prüfen, unverändert weiterverwenden |
| Beschädigtes/unsupported V2 oder fehlende/inkonsistente Belege | Start sperren, verständliche bestehende Diagnose; kein Legacy-Fallback, Reset oder automatische Rücksicherung |
| V2 fehlt, aber frühere Herkunfts-/Backup-/Recovery-Belege existieren | Recovery-Fall; ausdrücklich **keine Remigration** oder neue leere Initialisierung |

Vor einer Legacy-Übernahme wird die genaue Vorschau nach der Zustimmung erneut verglichen, einschließlich Ressourcenfingerprint. Eine zwischenzeitliche Änderung führt zum Abbruch vor dem Archiv-/V2-Schreiben. Ohne Zustimmung bleibt die Anwendung beendet und der Bestand unverändert. Bestätigung und Diagnose verwenden die vorhandene Dialogarchitektur; neue Texte sind in DE/EN/FR/ES/JA vorhanden.

Native Neuinstallationen verwenden die appverwalteten Dateien `native-profile.json` und `native-profile.complete.json` in der regulären Launcher-Datenwurzel. Sie enthalten einen versionierten, checksummierten, profil-/root-/storegebundenen Ursprung samt unverändertem Anfangsdokument und eine getrennte Abschlussbestätigung. Keine manuelle Aktivierungsdatei. Eine unterbrochene Initialisierung wird nicht automatisch wiederholt; der unklare Zustand bleibt gesperrt.

Für native Profile kann das bestehende Journal über eine **explizite** native Herkunftsfreigabe auch Dokumente ohne Migrationsmetadaten schützen. Der bisherige Default bleibt unverändert streng. Die native Policy verlangt den geprüften Ursprung, unveränderte Migrationslosigkeit und vollständige Backup-/Journal-Zeugen; Herkunftsdateien werden auch im laufenden Kontext erneut geprüft. Alle strukturellen Mutationen erfolgen weiterhin zentral mit sofortiger Speicherung.

## 5. Bisherige Aktivierungsdateien

Die alten Dateien bleiben unverändert privat erhalten. Explizite Format-1-/Format-2-Parameter bleiben für bestehende Werkzeuge/Kandidaten als strenger **Kompatibilitätsweg** unterstützt, mit bisherigen Profil-, Vorschau- und Recovery-Prüfungen. Dieser Weg ist nicht mehr Voraussetzung oder Standard des normalen Programms.

Die produktive Anwendung benötigt weder `.codex` noch private Audit-Verzeichnisse, temporäre Pakete oder eine benutzerspezifische JSON-Datei. Ein späteres öffentliches Release verwendet dieselbe reguläre Startentscheidung; R20/R21 bleiben dennoch Voraussetzung für dessen Freigabe.

## 6. Automatisierte Prüfung und Builds

**22 relevante Release-Prüfgruppen: 3.586 Prüfungen erfolgreich.** Zusätzlich **64 Debug-Prüfungen** (52 regulärer Start + 12 Lokalisierung) erfolgreich. Anwendung und Testprojekt in Debug und Release: **0 Warnungen, 0 Fehler**. Keine vorhandene Schutzprüfung entfernt oder abgeschwächt. Die bisherige Produktionshostprüfung behält ihren Parameterparser-Test; lediglich die veraltete Aussage über einen normalen Legacy-Start wurde an die beauftragte neue Auswahl angepasst.

| Gruppe | Erfolgreich |
| --- | ---: |
| Neue reguläre Startprüfung | 52 |
| Lokalisierung / tatsächlicher Debug-Startaudit | 12 |
| Phase 04 einschließlich Drops/Skip-Standard | 332 |
| Phase 03A / 03B / 03C | 146 / 24 / 20 |
| Phase 03D / 03E / 03F | 93 / 260 / 275 |
| Dokument / Persistenz / Migration | 100 / 92 / 90 |
| Widget / Website-Icon / Integration | 135 / 114 / 92 |
| Produktionshost / Mehrinstanz | 46 / 70 |
| Darstellung / Completion / Usability | 820 / 99 / 112 |
| Shared UI / Widget-Navigation | 30 / 572 |

Die neue Gruppe prüft die tatsächliche gemeinsame `Program`-Startauswahl ohne Aktivierungsparameter, normale/tray/Befehlsstarts, native Erstinitialisierung, einmalige bestätigte Legacy-Migration, abgeleitete unveränderte Format-2-Bindung, Neustart bei anderer UI-Sprache, separate Debug-/Release-Testprozesse, tiefe Ordner/Multistarter, Widget-Duplizierung, Backups und Journale. Abgedeckt sind beschädigte/unsupported Dokumente, fehlende Ursprung-/Abschlussbelege, manipulierte Belege, semantisch ungültige aber checksummierte Pläne, fremde Profilbindung, verlorene Journalabschlüsse, fehlendes V2 nach Migration, zwischenzeitlich geänderte Vorschau sowie fehlender produktiver Instanzbesitz.

Separate Testprozesse verwenden ausschließlich streng validierte temporäre Registry-/Dateisystemprofile; der Test-Child-Einstieg existiert nur im Regressionstestprogramm. Kein produktiver Profil-Override über Umgebungsvariable oder Testargument in der App. Auch der echte Anwendungslogger wird vom Testharness pro Prozess dauerhaft in ein geprüftes temporäres Diagnoseverzeichnis umgeleitet, einschließlich später Shutdown-Diagnosen. Der normale produktive Logpfad bleibt unverändert. Keine realen Benutzerprogramme gestartet und keine realen Konfigurations-/Statistikdaten durch Tests verändert.

Die automatischen Startprüfungen reichen über die gemeinsame reguläre Auswahl bis zur initialisierten/erneut gestarteten V2-Sitzung in isolierten Prozessen. Die bestehenden UI-/Hostgruppen ergänzen Fenster, Minis, Kaskaden und Multistarter. **Die echten Debug-/Release-App-EXEs wurden hier nicht gegen das reale Profil gestartet.** Der erste echte F5-Start und dessen persönliche Bedienprüfung bleiben wie gewünscht beim Benutzer.

## 7. Tatsächlicher Benutzerbestand und Sicherung

Mit den **byteidentischen Debug- und Release-Assemblies ausschließlich lesend** geprüft: **Schema 2, Revision 52, ein Widget mit neun Wurzelelementen**, insgesamt **elf Einzelstarter und ein Ordner**, derzeit keine gespeicherten Multistarter. Drei Einzelstarter liegen im Ordner. Keine alten Sollzahlen oder temporären Editorentwürfe als Bestand angenommen. Acht eigene Ressourcenreferenzen vorhanden, keine fehlende; keine externen Ressourcenreferenzen.

Beide regulären Prüflogiken akzeptieren die geschützte Herkunft und sämtliche Recovery-Belege ohne privaten Laufzeit-Freigabepfad. Zusätzlich privat mit dem bisherigen konkreten Format-2-Beleg verglichen: **identische Recovery-Bindung**. Vollständige DTOs, Rohwerte, Ressourceninventare und native Datentypen privat erhalten. Keine produktiven CRUD-/Start-/Fehlerinjektionen oder Remigration.

Vor dem ersten persönlichen realen Start neue vollständige ruhende private Sicherung erstellt und unabhängig verifiziert:

- **15.600 Dateien / 2.162.635.001 Bytes**, vollständige Local-/Roaming-Anwendungsdatenbäume.
- **1.606 Verzeichnisse**, leere eingeschlossen; alle **335 Launcher-Dateien** samt Ressourcen, Backups, geschütztem Original, Migrations- und Recovery-Belegen.
- Registry-Export und **133 native Werte in fünf Schlüsseln**, Datentyp und Rohbytes eingeschlossen; bestehende Aktivierungsdateien ebenfalls erhalten.
- Kopien vollständig zurückgelesen, Quellen/native Werte erneut verglichen; unabhängiger zweiter Hashpfad prüft sämtliche Quellen/Kopien, Verzeichnisse, Rohdokumente, Entwicklungsbuilds, alten Kandidaten und Aktivierungskopien.
- **FullyVerified / IndependentlyVerified**; ausreichend freier Speicher (rund 1.091 GiB). Private Belege außerhalb Git.

Zu Sicherung und Übergabe keine primäre WallpaperControl-Instanz und keine zugehörigen Profil-WebViews. Keine Instanz eigenmächtig gestartet oder beendet. Installierte 2.7.0.0, EXE-Hash und vollständiger Autostartbeleg bleiben unverändert. Die Sicherung ist keine automatische Rücksicherungsfreigabe. Vor wesentlichen späteren Bestandsänderungen ist für einen erneuten kontrollierten Wechsel wieder ein aktueller ruhender Sicherungsstand erforderlich.

## 8. Geänderte Dateien und Git

- Neue Start-/Herkunftspolicy: `Widgets/LauncherRegularStartup.cs`, `LauncherNativeProfile.cs`.
- Integration: `Program.cs`, `LauncherAggregateContext.cs`, ausdrücklich gewählter nativer Journalmodus in `LauncherRecoveryJournal.cs`.
- Testdiagnose-Isolation: `Services/AppLogger.cs`, Testharness `Program.cs`.
- Neue `LauncherRegularStartupTests.cs`; bestehende Produktionshostprüfung semantisch fortgeschrieben. Alle fünf Sprachressourcen ergänzt.
- AGENTS, Anforderungen, Architektur, Umsetzungsplan und dieser Bericht aktualisiert. Historische generierte Vorschauen auf ihren abgeschlossenen Stand zurückgesetzt.

Phase-04-Abschlusscommit `afed9f5`; aktueller Branch `feature/quicklauncher-20-phase-05`. Alle Phase-05.0-Änderungen **uncommittet und unstaged**, Index leer. Keine privaten Daten/Freigaben/Sicherungen versioniert. Keine Versionsanhebung, Installation, Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push oder eigentliche Phase 05/06.

## 9. Persönliche F5-Abnahme und verbleibende Grenzen

1. In Visual Studio `WallpaperControl` als Startprojekt mit Debug starten: **F5 ohne Aktivierungsparameter**. Die aktuelle Instanz muss zuvor regulär beendet sein; der normale Single-Instance-Schutz ersetzt keine laufende App und hängt den Debugger nicht an sie an.
2. Vorhandene Schnellstarter, Ordner, Positionen und Darstellung prüfen; Multistarter-Verwaltung einschließlich Datei-/Startmenü-Drops und neuem Skip-Standard prüfen. Tatsächliche Programmstarts ausschließlich durch den Benutzer.
3. Regulär über **Tray → Beenden**, danach F5/Strg+F5 erneut starten; bestätigte Inhalte/IDs/Optionen erhalten. Direkte normale Debug-/Release-EXE sind ebenfalls ohne manuelle Parameter verwendbar.
4. Persönliche Rückmeldung erteilen; erst danach eigener Auftrag für die eigentlichen Ordner-/Widget-Umwandlungen aus Phase 05.

Der bekannte Statistikbefund bleibt separat offen; ein F5-Neustart ist keine Statistikfehlerbehebung. Keine nicht vorhandenen Monitor-/DPI-Konfigurationen als persönlich geprüft darstellen. Absichtlich unterbrochene Transaktionen oder Bootstrap-Vorgänge bleiben fail-closed; kein automatischer Replay/Rollback. Ein benutzerfreundlicher Wiederherstellungsassistent und Journal-Fortführung bleiben **R21/R20 als verpflichtende Phase-07-Release-Gates**. Diese Phase ist keine öffentliche Release-Freigabe.

**Halt zur persönlichen F5-Abnahme. Kein produktiver Start durch den Agenten, keine Umwandlungsphase 05 oder Phase 06.**

Nachträgliche persönliche Gesamtfreigabe: Phase 05.0 mit sieben von sieben erfolgreichen Punkten abgeschlossen. Die vorherigen Angaben über die ausstehende persönliche F5-Prüfung beschreiben den historischen Übergabestand. Neuer Auftrag Phase 05A/B/C; regulärer Entwicklungsbetrieb bleibt verbindlich.
