# Schnellstarter 2.0 – vorbereiteter Ablauf Phase 01C.3

Stand: 05.12.2026. Vorbereitung und konkrete Vorschau sind freigegeben; die
Migration und der produktive Start sind ausgeführt. Persönliche Sicht-/
Funktionsabnahme bleibt offen. Der folgende Ablauf dient als Referenz und darf
nicht automatisch erneut ausgeführt werden. Kein Installationslauf,
Versionswechsel, Merge, Rebase oder Push.

## Ausführungsstand

Die konkret genehmigten Schritte wurden am 05.12.2026 ausgeführt; siehe
[Migrationsbericht](QUICKLAUNCHER_20_PHASE_01C3_MIGRATION_REPORT.md).
Dieses Runbook ist keine Aufforderung zur Wiederholung. Der V2-Stand läuft,
Legacy-Autostart bleibt deaktiviert und persönliche Abnahme steht aus.
Keine weitere Migration, automatische Rückkehr oder Wiederherstellung.

## 1. Ziel und Voraussetzungen konkret freigeben

- Tatsächliches Windows-Zielkonto/SID, Profil, Registry-Hive, Anwendungsstand,
  ausführbare Datei und produktive Shortcut-/Icon-/Backup-Verzeichnisse benennen.
  Keine Auswahl allein anhand des aktuellen Entwicklerkontos treffen.
- Genau einen Zielbestand und ein Wartungsfenster bestätigen. Geerbten
  Marketing-Export-Commit vor Integration gesondert beurteilen.
- 01C.2-Diff manuell abnehmen und separat sichern. Sechs Testgruppen und
  Release-Build erneut ausführen. Echte Oberflächenprüfung zunächst im
  synthetischen Testprofil durchführen (Abschnitt 6).
- Produktive Aktivierung erst als separate, reviewbare Erweiterung vorbereiten:
  explizite Profilfreigabe und zentralen Kontext an den Host übergeben; bewusster
  Shell-Startadapter; kein Abschwächen der `CreateIsolated`-Schlüssel-/Temp-Grenze.
  Die vorbereitete produktive Fabrik verlangt eine ausdrücklich genehmigte, profil-/quellgebundene Datei und die echte primäre Instanz. Es existiert keine aktive Freigabedatei.

## 2. Prozesse und ausschließlich lesende Bestandsaufnahme

- Laufende WallpaperControl-Prozesse des Zielkontos anhand PID, Session und
  ausführbarem Pfad identifizieren. Alte/geplante Autostarts und sonstige Writer
  erfassen. Zunächst nichts beenden oder deaktivieren.
- Mit freigegebenem lesendem Zugriff Existenz, Registry-Typ und exakte Rohdaten
  von `LauncherWidgetConfiguration` und `LauncherWidgetConfigurationV2` prüfen.
  Keine normalisierende `LauncherSettings.Parse`-Projektion als Quelle verwenden.
- Rohhash, Datenlänge, Datum, Eintragszahlen, Namen/Ziele/Reihenfolge, Position,
  Spalten, Höhe, Namenanzeige, Stil, Sperre und Aktivierung protokollieren.
  Sensible Zielargumente nur im lokalen geschützten Protokoll halten.
- Eigene/externe/fehlende/umgeleitete Ressourcen, verfügbare Bytes und
  existierende Sicherungen samt Status/Schutz erfassen. Keine Bereinigung.
- Gültiges V2 hat Vorrang, auch wenn absichtlich leer. Bei beschädigtem,
  nicht unterstütztem oder unklarem V2 anhalten; kein Legacy-Fallback/Restore.

## 3. Migrationsvorschau und Platzprüfung

- Den freigegebenen Rohleser gegen exakt diesen Quellhash analysieren lassen;
  noch nicht initialisieren. Plan und Original voneinander unabhängig sichern.
- Vollständige Datensatzzuordnung, deterministische IDs, importierte/reparierte/
  archivierte Einträge, unbekannte Eigenschaften, Quarantäne und Ressourcen
  prüfen. Alle Reparaturen und Verluste an Darstellbarkeit sichtbar benennen.
- Format-2-Original muss exakte UTF-16-Codeeinheiten und NativeKind erhalten.
  Quell- und Planbudget jeweils 16 MiB; Manifest 4 MiB; Asset 64 MiB pro Datei;
  Paket-/Retention-Gesamtbudgets des freigegebenen Backup-Dienstes beachten.
- Platz für vollständige geschützte Rohsicherung, Plan, erforderliche Assets,
  Paketvalidierung und nachfolgenden V2-Commit einschließlich Reserve berechnen.
  Maximal 20 normale Sicherungen/256 MiB mit freigegebenem +1-Übergang;
  geschützte/unklare Pakete niemals zur Platzgewinnung löschen.
- Benutzer bestätigt den konkreten Plan, Quellhash, Zielbestand und benannten
  Archiv-/Reparaturbefund. Bei Quelländerung neue Vorschau erstellen.

## 4. Alte Writer ausschließen und geschützt initialisieren

- Nach Freigabe Anwendung des Zielprofils regulär schließen, ausstehende Arbeiten
  abwarten; keine gewaltsame Beendigung mit offenen Änderungen. Alte Writer und
  Autostarts für das freigegebene Wartungsfenster kontrolliert ausschließen.
- Prozessfreiheit und exklusiven Writer/Gate nochmals verifizieren. Quellhash
  unmittelbar vor Ausführung erneut prüfen. Bei Änderung anhalten.
- Koordinator mit erwartetem Quellhash ausführen. Geschütztes Format-2-Paket mit
  Original/Plan/Manifest/Asset-Kopien prüfen und unabhängig lesen können, bevor V2
  initialisiert wird. Legacy-Wert bleibt exakt unverändert.
- Nur der zentrale Kontext besitzt Repository/Writer/Leases/UI des Zielstores.
  Nach Readback ausschließlich bestätigten vollständigen Snapshot veröffentlichen.
  Bei Indeterminate sperren und Rohzustände diagnostizieren; kein blinder Retry.
- Nur explizit freigegebenen V2-Host starten. Keine parallele Legacy-Instanz,
  keine automatische Rückkehr, keine produktive Ressourcenlöschung.

## 5. Abbruchbedingungen

Falsches/unklares Profil; weitere Writer; anderer Quellhash; nicht ausreichend
interpretierbare Quelle; unerwartetes V2; Budget-/Platzproblem; fehlerhaftes oder
nicht unabhängig verifiziertes Backup; umgeleitete Assets; nicht darstellbare
Container; Schreib-/Readbackfehler oder Indeterminate; sichtbarer Datenverlust
oder Bedienungsabweichung: **anhalten, Zustand/Fehler protokollieren und halten**.
Keine Defaults, automatische Wiederherstellung, Paket- oder Ressourcenlöschung.

## 6. Manuelle Funktions- und Sichtprüfung

Zuerst synthetisches Profil, anschließend ausschließlich freigegebener Zielbestand:

1. Vergleichsaufnahme aus `validation/quicklauncher-01c2/legacy-v2-comparison.png`
   als synthetische Referenz ansehen. Echter Desktop: gleiche Monitore,
   Skalierungen 100/150/200 %, Thema, Sprache DE/EN, Position und Inhalte.
2. Titel, Rahmen/Glow/Farben/Transparenz, 32-Pixel-Icons, Beschriftungen, Abstände,
   2/4/6 Spalten, Namen an/aus, Höhenlimit, Scrollrad/Thumb, automatische Größe,
   Bildschirmränder und Wechsel zwischen Monitoren prüfen und aufnehmen.
3. Kontextmenüs und Einstellungen mit identischen synthetischen Daten öffnen:
   Reihenfolge/Beschriftung, Add/Edit/Delete/Up/Down, Ziel-/Iconauswahl, Reset,
   Copy/Link-Drop inklusive Shell-Staging, Sperre und Aktivierung vergleichen.
4. Ziele zunächst ausschließlich mit kontrollierten Testprogrammen/-dateien,
   Testordnern, Test-.lnk und Test-URLs prüfen; reale Starts einzeln freigeben.
   EXE-Argumente, Arbeitsverzeichnis, Umgebungsvariablen und .lnk-Bytes beachten.
5. Während Preview Inhalte ändern, Eintrag löschen, Position ändern und Favicon
   abschließen lassen; Übernehmen/Abbrechen dürfen diese Änderungen nicht verlieren.
   Dialog während Download schließen; Programm mit ausstehendem Commit schließen.
6. Neustart, Deaktivierung/Reaktivierung, Ruhe-/Aktivitätssperre, Tray-Verhalten,
   Explorer-/Desktop-Reparatur und Fensterpositionen prüfen. Reale Desktop-Anbindung
   ist im isolierten Modus absichtlich nicht aktiviert und hier gesondert abzunehmen.
7. Namen/Ziele/IDs/Reihenfolge/Icons/Layout/Position/Revisionen und Originalhash
   mit Protokoll vergleichen. Archive/Quarantäne und Sicherungen erneut unabhängig
   prüfen. Ergebnis samt Abweichungen manuell bestätigen; keine Pixelidentität
   aus den synthetischen Bitmaps auf alle Desktopbedingungen übertragen.

## 7. Manuelle Rückkehr und Wiederherstellung

- Vor jeder Rückkehr V2-Host regulär stoppen, Writerfreiheit prüfen und aktuellen
  V2-Rohwert samt Ressourcen/Backups zusätzlich sichern. Indeterminate zuerst
  fachlich klären, niemals als fehlendes V2 behandeln.
- Legacy-only-Binary ignoriert V2. Unveränderten ursprünglichen Legacy-Wert nur
  mit geprüftem ursprünglichem Ressourcensatz verwenden. Spätere V2-Änderungen
  sind darin nicht enthalten; diese Einschränkung explizit freigeben. Keine
  automatische Rückübersetzung von Ordnern/Multistartern in die alte Liste.
- Falls Original beschädigt/verloren: geschütztes Format-2-Paket unabhängig
  validieren, exakten NativeKind und UTF-16-Rohwert zunächst unter einem neuen
  isolierten Schlüssel rekonstruieren, Quellen-/Asset-Hashes vergleichen und
  erst nach konkreter Wiederherstellungsfreigabe den echten Zielwert ersetzen.
  Format 2 niemals mit dem normalen V2-Format-1-Restore aufspielen.
- V2-Wiederherstellung separat: aktuellen Rohbestand sichern, ausgewähltes
  Format-1-Paket prüfen, eigene Assets vorbereiten und referenzieren, mit
  erwartetem aktuellem Hash committen und Readback bestätigen. Keine alten
  Revisionen blind zurücksetzen und keine Originalressourcen überschreiben.
- V2-Werte und Pakete zur Diagnose behalten. Nach Rückkehr genau einen Writer
  starten und Umfang/Ergebnis/noch nicht übernommene V2-Änderungen dokumentieren.
