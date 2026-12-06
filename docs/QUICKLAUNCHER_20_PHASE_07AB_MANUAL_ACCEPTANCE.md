# Phase 07A/B – persönliche Abnahme

Stand 06.12.2026. **Persönlich vollständig abgenommen: A 4/4, B 11/11.** Die nachstehenden früheren Prüfanweisungen dokumentieren die Abnahmegrundlage. Phase 06: 19/19, Commit 388b997. Branch `feature/quicklauncher-20-phase-07`, 07A/B uncommittet/unstaged. R20/R21 bleiben Release-Gates; 07C/D und Veröffentlichung gesperrt.

## A – unveränderter realer Bestand

Anwendung vom Benutzer regulär beendet; Agent hat sie nicht gestartet. Aktueller Bestand lesend geprüft, neue ruhende Vollsicherung unabhängig verifiziert. Keine produktiven Fehlertests oder Wiederherstellung.

1. Visual Studio: Startprojekt **WallpaperControl**, Debug, keine Argumente; **F5**. Kein separater Kandidat oder Aktivierungsbeleg nötig.
2. Gesunder Start ohne Recovery-Assistent, zusätzliche Freigabe, Migration oder Fehlermeldung. Genau eine primäre Instanz.
3. Eigene Schnellstarter, verschachtelte Minis, Einträge, Symbole, Positionen, Darstellung und andere Widgets unverändert vorhanden. Momentaufnahme: zwei Widgets, 13 Wurzeleinträge, Revision 91; keine künftige Sollzahl.
4. Selbst regulär Tray → **Beenden**, erneut F5. Struktur unverändert; weiterhin kein Assistent oder unnötiger Dokument-Write. Keine Crash-/Recovery-Tests am realen Profil.

Gleichwertiger parameterloser Start aus dem Repository:

```powershell
& '.\WallpaperControl\bin\Debug\net10.0-windows10.0.17763.0\WallpaperControl.exe'
```

Strg+F5 und normale Release-EXE verwenden denselben geschützten Startpfad. Installierte 2.7.0 und Autostart bleiben unverändert.

## B – isolierter synthetischer Assistent

Aus dem Repository separat starten:

```powershell
dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-recovery-preview
```

Nur im Testprojekt. Pro Öffnung zufälliges Wegwerfprofil unter Temp und separater Test-Registry-Schlüssel; kein Profilpfad kann übergeben werden. Keine realen Programmstarts oder persönlichen Launcher-Daten. Reale Anwendung nicht beschädigen oder umkonfigurieren.

| Punkt | Persönliche Prüfung |
|---|---|
| B1 | „Offener alter Stand“: Diagnose und sichere Fortführung nachvollziehbar; nicht ausgeführte Änderung wird nicht wiederholt. |
| B2 | „Offener neuer Stand“: vorhandenen neuen Stand bestätigen, keine Duplikate oder zusätzliche Revision. |
| B3 | „Beschädigtes Dokument mit Sicherungen“: nur geprüfte Pakete; Datum, Revision/Identität, Inhaltszahlen und Ressourcenstatus verständlich. |
| B4 | Vorschau erläutert vollständigen Ersatz und mögliche Verluste; unlesbarer Istbestand hat keine erfundene Differenz. Ohne ausdrückliche Checkbox keine Durchführung. |
| B5 | Vor Durchführung abbrechen beziehungsweise ohne Änderungen beenden. Erneutes Öffnen erzeugt ein neues synthetisches Profil. |
| B6 | Bestätigte Durchführung: geschützte Sicherung, kein Abbrechen im kritischen Abschnitt, Erfolg erst nach Readback und Startvalidierung. |
| B7 | „Nicht auflösbare Belege“: keine Schreiboption, verständliche geschützte Sperre; erneute Prüfung, Export und Beenden möglich. |
| B8 | Bewusster Diagnoseexport in selbst gewählte Datei: keine privaten Ziele, Argumente, Profilpfade oder Registry-Rohdaten. Kein Upload. |
| B9 | „Gesunder Stand“: keine Recovery nötig; normaler Weiterweg getrennt von den fünf Schritten. Harness startet dabei keine echte Anwendung. |
| B10 | „Unterbrochene Wiederherstellung“: ursprüngliche geprüfte Sicherung und eingefrorenes Ziel bleiben erkennbar; erneute Verlustwarnung und frische ausdrückliche Bestätigung vor Fortsetzung. |
| B11 | Alle Szenarien Hell/Dunkel, Tab/Shift+Tab, Enter/Esc, Fenster-X. Tatsächlich verfügbare DPI-/Monitor-Konfigurationen protokollieren; nicht vorhandene nicht als persönlich geprüft behaupten. |

Die reale Tray-Funktion dient echten Diagnosefällen; Funktions-/Fehlerprüfung über Bereich B. Der angekündigte Übergang beendet laufende Multistarter-Aufträge, lässt gestartete Programme laufen. Keine produktive Wiederherstellung im Rahmen dieser Abnahme.

## Ergebnis und Halt

A: offen. B: offen. Auffälligkeiten mit Szenario, Design und Schritt melden. Automatisierte R20-/Prozessabbruchnachweise im Bericht; physischer Stromausfall nicht garantiert. Nach A/B-Abnahme gesondert über 07C/D entscheiden. Keine Installation, Versionsanhebung, Autostartänderung, Ressourcenbereinigung, Statistikreparatur oder Veröffentlichung.

## Persönlich bestätigtes Ergebnis

Phase 07A/B persönlich vollständig abgenommen: Bereich A 4/4, Bereich B 11/11. R20 und R21 sind mit 4.504 technischen Release-Checks, 305 Debug-Checks und persönlicher Abnahme als Recovery-Release-Gates geschlossen. Dies ist keine öffentliche Release-Freigabe; Phase 07C ist zur kritischen technischen Gesamtabnahme beauftragt, 07D und Veröffentlichung bleiben gesperrt. Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.
