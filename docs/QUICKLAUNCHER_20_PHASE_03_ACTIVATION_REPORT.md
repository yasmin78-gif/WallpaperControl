# Schnellstarter 2.0 – produktiver Wechsel Phase 03

Stand: 06.12.2026. **Freigegebener Kandidat gestartet; technische Gesamtabnahme wegen zusätzlicher Statistikabweichung angehalten.** Keine persönliche Phase-03-Funktionsabnahme bestätigt. Keine Rücksetzung, keine Remigration, kein Legacy-Fallback und keine Phase 04.

## Freigabe und Kandidat

Der Benutzer hat den Vorbereitungsbericht vollständig akzeptiert und den kontrollierten Wechsel ausdrücklich für **`d0ad147f4344a0ba53f201807f783d101bf9efdb`** genehmigt. Vorbereitungsdokumentation `ee482a2`, Branch unverändert `feature/quicklauncher-20-phase-03`; Ausgangs-Git-Status sauber.

Ausschließlich der vorbereitete separate normale, selbstenthaltene win-x64-Release-Kandidat gestartet. Alle **475 Paketdateien** vor dem Start erneut gegen das vorbereitete Manifest nach Größe und SHA256 geprüft. Konkrete bestehende Format-2-Datei unverändert gehasht, Profil-/Herkunfts-/Recovery-Vertrag mit der byteidentischen Kandidaten-Assembly erneut erfolgreich geprüft. Kein neuer Build, keine Design-/Code-/Versionsänderung, keine neue oder veränderte Aktivierungsdatei.

Paketdetails und öffentliche Binärhashes siehe [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_PREPARATION_REPORT.md). Konkrete private Startpfade, vollständige Manifeste, Rohwerte und Aktivierungsbelege bleiben außerhalb Git. Der exakte bereits verwendete Startbefehl wird im Chat mitgeteilt, **vorerst nicht erneut ausführen**.

## Ausgangsbestand und Prozesszustand

Unmittelbar erneut ausschließlich lesend festgestellt: **ein Widget, elf Einträge, Revision 20, Schema 2**. Maßgeblich waren vollständige native Werte und Hashes, nicht eine angenommene Sollzahl. Vollständiges Launcher-Dokument, Legacy-Rohwert, Ressourcenreferenzen und Recovery-Bindung stimmen mit den vorbereiteten privaten Belegen überein. Alle 133 nativen Werte und beide vollständigen Dateiinventare ebenfalls bytegleich zur Vorbereitung.

Vor Start null WallpaperControl- und null zugehörige Profil-WebView-Prozesse. Daher kein Tray-Beenden erforderlich; vollständiger ruhender Zustand unmittelbar vor Sicherung und erneut vor Start bestätigt. Kein Prozess erzwungen beendet.

## Frische vollständige private Sicherung

Unmittelbar für diesen Wechsel neu erstellt, nicht die Vorbereitungssicherung wiederverwendet:

- **15,539 Anwendungsdateien / 2,161,367,622 Bytes** aus den vollständigen Local- und Roaming-Anwendungsdatenbäumen.
- Native Registry-Exporte und sämtliche **133 Werte in 5 Schlüsseln**, Datentypen und Rohbytes eingeschlossen.
- Alle Launcher-Ressourcen, regulären Backups, geschütztes Legacy-Original, Migrationsplan, Recovery-Belege und beide Aktivierungsdateien enthalten.
- Kopierte Dateigrößen und SHA256 unabhängig zurückgelesen; Quellen danach erneut vollständig gehasht. Native Werte erneut gelesen und bytegleich verglichen. Beide kopierten Freigabedateien gehasht. Extended-Length-Zugriff für lange Pfade.

Ergebnis **FullyVerified**. Kandidat, konkreter Freigabehash, Rohbestand, Prozessfreiheit und Backupstatus unmittelbar vor Start nochmals geprüft. Erst danach gestartet. Die Sicherung enthält insbesondere den ursprünglichen Statistikstand sowie alle später regulär abgelaufenen Zwischenablagebilder samt Vorschaubildern.

## Start und technische Prüfungen

Startzeit laut privatem Prozessbeleg: `2026-12-06T10:57:21.6696624+01:00`. Genau eine korrekte primäre Instanz, **PID 26540**, mit tatsächlichem Pfad des vorbereiteten Phase-03-Kandidaten, erwarteter Format-2-Datei in der tatsächlichen Kommandozeile und korrekter Benutzer-SID. Hauptfenster vorhanden; Log bestätigt die Initialisierung genau eines Launcher-Fensters.

| Prüfung | Ergebnis |
| --- | --- |
| V2-Aktivierung | Erfolgreich, Kandidaten-Verifier akzeptiert Zustand und Recovery; keine protokollierte Aktivierungsverweigerung |
| Launcher-Dokument | Vollständiger Rohwert einschließlich IDs, Reihenfolge, Einträgen, Namen, Positionen, Abmessungen und Darstellung bytegleich vor/nach Start; Revision 20 |
| Icons / Ressourcen / Backups / Recovery | Alle **270 Dateien des Launcher-Baums** bytegleich; keine neue Migration oder neue Launcher-Transaktion |
| Herkunft | Legacy-Rohwert, SourceHash, Migrationsmetadaten und Recovery-Bindung unverändert |
| Übrige Widget-Einstellungen | Alle **133 nativen Werte** einschließlich vollständiger Konfigurationen unverändert |
| Installation | Installierte 2.7.0.0 einschließlich EXE-Hash unverändert |
| Autostart | Vorher/nachher identisch: HKCU/HKLM Run/RunOnce in beiden Registry-Ansichten, Startup-Dateien/-Ziele, WallpaperControl-bezogene Tasks; Legacy-Autostart weiterhin deaktiviert |
| Anwendungslog | 88 Zeilen Start-/Laufdelta privat gesichert; keine WARN/ERROR/FATAL und kein Aktivierungsverweigerungseintrag |
| Zusätzliche persistente Betriebsdaten | Siehe Abweichungen; **keine uneingeschränkte technische Gesamtfreigabe** |

Keine eigenen produktiven CRUD-, Drag-, Lösch-, Vorschau-, Crash- oder Fehlerinjektionstests. Keine UI-/Designänderung und kein automatischer Neustart.

## Erklärte reguläre Betriebsänderungen

Der zusätzliche Dateivergleich zeigte Änderungen außerhalb des Launchers:

1. **Zwischenablage:** Vier persistente Screenshots waren beim Start bereits 1,37 bis 1,87 Stunden alt. Die unveränderte Einstellung beträgt eine Stunde Lebensdauer. Die bestehende Startautomatik `ClipboardScreenshotStore.InitializeAsync` → `ApplyLimits` / `DeleteUnused` entfernte die abgelaufenen Einträge und deren acht Bild-/Vorschaudateien; Index danach leer. Dieser Code ist gegenüber Phase 02D unverändert. Keine Bereinigung durch den Agenten aktiviert, keine Einstellung geändert und keine Launcher-Ressource bereinigt. Sämtliche Originale und Vorschaubilder sind vollständig in der frischen privaten Sicherung erhalten. Keine Rücksetzung durchgeführt.
2. **Feed-Benachrichtigungsverlauf:** Zwei neue Bekannt-/Gesehen-Identitäten ergänzt, sämtliche zuvor enthaltenen Identitäten weiter vorhanden. Entspricht der bestehenden unveränderten `FeedNotifications.Observe`-/Save-Funktion. Feed-Konfiguration unverändert.

Diese Vorgänge sind von unveränderten Widget-Einstellungen und vom erhaltenen Launcher-Bestand zu unterscheiden.

## Haltegrund: persistente Wallpaper-Statistik

Im erweiterten Abgleich von `statistics.json` und deren `.bak` wurde eine **noch nicht sicher erklärte Diskontinuität** festgestellt:

- Vor Start: ein gespeicherter Wallpaper-Statistikdatensatz.
- Nach Start: zwei Datensätze, der vorherige Datensatz beziehungsweise dessen Windows-Pfad ist darin nicht mehr enthalten.
- `StartedAt`, `DailyTrackingStartedAt` und `RecurrenceTrackingStartedAt` wurden auf neue Zeitpunkte gesetzt; es handelt sich nicht lediglich um einen zusätzlichen Aufrufzähler bei unveränderter Historie.
- Die zugrunde liegenden Statistikmodule sind gegenüber Phase 02D unverändert. Eine Phase-03-spezifische Ursache ist damit nicht belegt; die tatsächliche Ursache bleibt offen. Fehlende Logfehler erklären diese Datenabweichung nicht.

Vorherige und beobachtete Dateien, einschließlich Backups und Vergleichsbelegen, privat separat erhalten. **Kein automatisches Zurückspielen, kein Legacy-Fallback, keine Remigration, keine Codekorrektur und keine Wiederholung des Starts.** Keine Behauptung, alle übrigen Betriebsdateien seien bytegleich geblieben.

Gemäß Benutzerauftrag wird bei dieser nicht sicher erklärten Abweichung die technische Gesamtfreigabe angehalten. Weitere produktive Funktionsprüfungen und persönliche Phase-03-Abnahme sollten vorerst nicht beginnen. Der Kandidat wurde nach Erkennen des Befunds nicht automatisch beendet oder zurückgesetzt und ist beim letzten Prozessbeleg weiterhin die einzige primäre Instanz. Vor weiterer Bedienung ist ein reguläres Beenden über Tray sinnvoll; keine erzwungene Beendigung durch den Agenten.

## Persönliche Abnahme und Neustarttest

[Persönliche Checkliste](QUICKLAUNCHER_20_PHASE_03_MANUAL_ACCEPTANCE.md) einschließlich Neustarttest bleibt vollständig offen; [vollständiger Plan](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md) unverändert. Keine persönliche Monitor-/DPI-Konfiguration als geprüft behauptet.

Zurück-Pfeil, dessen Drop-Ziel und helle Scrollbar im dunklen Widget unverändert. Beurteilung erst nach Klärung des Haltegrunds. Der bereitgestellte Startbefehl ist für den späteren persönlichen Neustarttest vorgesehen, **bis zur Klärung vorerst nicht ausführen**.

Nach neuen Ordnern bleibt ein alter flacher Stand kein allgemein verlustfreier Rückkehrweg. Die vollständige private Sicherung ist ein Beleg und keine automatische Restore-Erlaubnis.

## Git und Abschlussstatus

Branch `feature/quicklauncher-20-phase-03`, HEAD `ee482a2`; freigegebener Anwendungscode `d0ad147` unverändert. Dieser Aktivierungsbericht und aktualisierte aktive Dokumentationsverweise bleiben uncommittet/unstaged, Index leer. Keine privaten Daten oder Aktivierungsdateien in Git. Kein Merge/Rebase/Push, keine Installation, Versionsanhebung oder Autostartänderung.

R20/R21 weiterhin ausschließlich verpflichtende Phase-07-Release-Gates, keine Phase 04. **Start durchgeführt; Abschluss der technischen Gesamtprüfung und persönliche Funktionsabnahme wegen Statistikbefund angehalten.**
