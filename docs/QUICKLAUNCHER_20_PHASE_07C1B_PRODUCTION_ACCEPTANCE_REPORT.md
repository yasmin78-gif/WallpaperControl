# Phase 07C.1B – kontrollierte produktive Abnahme

Stand: 07.12.2026. **Kontrollierte produktive Abnahme erfolgreich: 5/5 persönliche Prüfpunkte, beide regulären Benutzerstarts technisch erfolgreich.** Punkte 1–4 mit „1–4 erfolgreich, beendet“, Punkt 5 auf ausdrückliche Rückfrage mit „funktioniert alles“ bestätigt. C-B01 hinsichtlich des verursachenden Programmfehlers und C-H01 hinsichtlich der neuen Recovery-Architektur/des regulären Betriebs geschlossen. Die unterbrochene persönliche Kurzabnahme 07C.2C ist damit abgeschlossen. Keine historische Statistikreparatur und keine Freigabe für Folgephasen.

Die folgenden Ausgangs-, Zwischen- und Nachherwerte sind datierte Momentaufnahmen dieses Ablaufs, keine festen zukünftigen Sollbestände.

## Freigegebener Entwicklungsstand

Branch `feature/quicklauncher-20-phase-07`, HEAD `16c5a00`; vorhandene lokale Sicherungscommits `930c25a` (Recovery-Übergang) und `16c5a00` (Statistikursachenanalyse). Die 27 offenen Implementierungs-/Dokumentations-/Nachweisdateien am Auftragseingang stimmen anhand SHA-256 vollständig mit dem isoliert abgenommenen 07C.1B-Stand überein. Neue Vorbereitungs-/Abnahmedokumentation kommt separat uncommittet hinzu; Index leer. Kein neuer Commit, Merge/Rebase/Push.

Normale Debug- und Release-DLLs stimmen exakt mit den im [Implementierungsbericht](QUICKLAUNCHER_20_PHASE_07C1B_REPORT.md) nachgewiesenen Binärständen überein. Alle **20 isolierten Prüfgruppen / 4.249 Assertions** erfolgreich; Debug-/Release-Builds jeweils **0 Fehler / 0 Warnungen**. Kein Marketing-Build, keine separate Kandidatenkopie. Projektseitig keine zusätzlichen Startargumente oder fremdes Startprogramm in den geprüften Launch-/Benutzereinstellungen gefunden. Der vorbereitete reguläre persönliche Start über VS F5/Ctrl+F5 ohne Zusatzargumente wurde inzwischen von der Benutzerin ausgeführt und technisch bestätigt.

## Ruhender tatsächlicher Ausgangsbestand

- **0 WallpaperControl-Prozesse**, keine gehaltene primäre Anwendungsinstanz festgestellt.
- Aktuelle Statistik: **8 Datensätze / 8 Aufrufe**. Hauptdatei vollständig gültig; Backupdatei zum Vorbereitungszeitpunkt bytegleich. Alle drei historischen Tracking-Anfänge, sämtliche Pfadidentitäten, Aufruf-/Tageswerte, `LastShown`, `LastCountedWallpaperPath` und Wiederholungswerte vollständig privat gesichert. Einzelidentitäten und genaue Nutzungszeitpunkte bleiben außerhalb Git.
- Statistikzustand ist der tatsächlich vorhandene bestätigte Nachherbestand aus 07C.2C. **Keine fehlende frühere Historie rekonstruiert**, kein Reset, Restore oder Merge historischer Epochen.
- Launcher-Dokument **Schema 2 / Revision 91**, vollständiger typisierter V2-/Legacy-Rohwert und Migrationsherkunft exakt gegenüber den bestätigten Belegen. Zwei unterschiedliche vollständige, profilgebundene Recovery-Generationen mit gültiger dauerhafter Zustimmung. Diagnose gesund, Ressourcen vollständig, keine offene Recovery-Aktion und keine neue Strukturtransaktion.
- Alle **19 Rückkehrpunkte** vollständig lesend validiert. Launcher-Inventar **347 Dateien / 983.780 Bytes**, geschützte Ursprünge und Ressourcen unverändert. Keine erneute Umstellung, Migration, Veröffentlichung oder Belegfreigabe ausgeführt.
- Installierte EXE und Version **2.7.0.0** sowie vollständig erfasster Autostartzustand unverändert gegenüber dem zuvor bestätigten Zustand.

Der zusätzliche private Prüfer verwendet die konkrete aktuelle normale Debug-Assembly ausschließlich für Lese-/Diagnoseoperationen: keine Initialisierung eines Writers, kein `Prepare`, `Resume`, Restore oder Programmeinstieg. Statistikvalidierung erfolgt auf einer privaten Bytekopie, damit auch Fehlerbeleg-Erstellung keinen produktiven Statistikpfad beschreiben könnte. Anwendungsdiagnostik des Prüfers ist in ein eigenes temporäres Logverzeichnis umgeleitet.

## Frische vollständige Privatsicherung

Neue, vom bisherigen Belegbestand getrennte ruhende Sicherung unmittelbar für diese Abnahme:

| Umfang | Verifizierter Bestand |
| --- | ---: |
| Local-/Roaming-Anwendungsbestand und installierter Programmordner | 15.686 Dateien |
| Gesamte Dateinutzlast | 2.464.922.334 Bytes |
| Verzeichnisse | 1.634 |
| Native Anwendungswerte | 133 Werte in 5 Schlüsseln |

Zusätzlich native Registry-Export-/Rohwertdatei und bisherige konkrete Aktivierungsbelege gesichert. Sämtliche Statistiken einschließlich Backup und historischer Felder, Ressourcen, normalen Rückkehrpunkte, geschützten Migrationsoriginale, Recovery-Belege und bisherigen Programme enthalten. Frühere private Sicherungen und Statistikbelege bleiben unverändert.

Erste Kopier-/Hash-/Rückleseprüfung und **unabhängiger zweiter Vergleich** erfolgreich: vollständige Datei-/Längen-/SHA-256-Listen von Quelle und Sicherung, Verzeichnislisten, native Typen/Rohbytes, V2-/Legacy-Dokumente, Debug-/Release-Manifeste, vorheriger separater Stand und Aktivierungsbelege stimmen überein. Quellen während der Sicherung stabil; ausreichend freier Speicher vorhanden. Rohpfade, vollständige Manifeste und Einzelbelege bleiben privat.

Vorbereitungsbaseline einschließlich Statistikpaar, vollständigem Statistikmodell, Recovery-Diagnose und Installation/Autostart zusätzlich getrennt eingefroren. Diese Baseline darf durch die späteren Nachher-Belege nicht überschrieben werden.

## Tatsächliche Starts und Vergleiche

| Abschnitt | Tatsächlicher Status |
| --- | --- |
| Ruhende Vorprüfung und vollständige Sicherung vor Start 1 | Erfolgreich, unabhängig verifiziert |
| Persönlicher regulärer Start 1 | Von der Benutzerin mit „gestartet“ bestätigt; korrekte primäre Debug-Instanz ohne Argumente technisch bestätigt |
| Technischer Vorher-/Nachhervergleich Start 1 | Erfolgreich, ausschließlich lesend; vollständiger Erhalt und zwei belegte neue Anzeigenwechsel |
| Persönliche Punkte 1–4 | Benutzerin bestätigt ausdrücklich „1–4 erfolgreich, beendet“ |
| Reguläres Beenden vor Neustart und zusätzliche ruhende Statistikaufnahme | Reguläres Beenden bestätigt, Prozessende 0; Statistikpaar und vollständige Felder zusätzlich privat gesichert und unabhängig verifiziert |
| Persönlicher regulärer Start 2 | Nach verifizierter ruhender Zwischenaufnahme von der Benutzerin ausgeführt und mit „gestartet“ bestätigt |
| Technischer Vorher-/Nachhervergleich Start 2 und persönlicher Punkt 5 | Technisch erfolgreich und persönlich ausdrücklich erfolgreich bestätigt |

Nach jedem tatsächlichen Start werden Erhalt aller alten Identitäten und drei Tracking-Anfänge, historische Aufruf-/Tages-/Wiederholungswerte, `LastShown` und letzter gezählter Pfad bewertet. Echte neue Bildwechsel dürfen der bestehenden Semantik entsprechend neue Aufrufe beziehungsweise Wiederholungen erzeugen; keine pauschale Bytegleichheit nach realen Bildwechseln verlangen. Doppelzählung desselben zuletzt gezählten Bildes oder Verlust/Neuinitialisierung alter Werte wäre ein Haltegrund. Backuprotation muss zu tatsächlich gespeicherten neuen Zuständen passen; bloßes Beenden ohne Änderung darf nicht den sinnvollen älteren Stand verdrängen.

Neue Logs, Prozess-/Programmstand, Recovery-Diagnose und Rückkehrpunkte werden ebenfalls geprüft. Bei unerklärter Abweichung zuerst zusätzliche private Belege sichern, sicher anhalten und gegebenenfalls reguläres Tray-Beenden durch die Benutzerin anfordern. Keine automatische Rücksicherung, erneute Migration oder Umgehung von Sperren.

## Technische Startprüfung 1

Der Benutzerstart erfolgte regulär aus dem vorbereiteten Debug-Verzeichnis ohne Zusatzargumente. Genau eine richtige primäre WallpaperControl-Instanz und gehaltene Instanz-Mutex bestätigt; der geprüfte Binärstand entspricht der Vorbereitung. Kein Start oder Eingriff durch den Agenten.

Beim konsistent erfassten Nachherzustand: **10 Datensätze / 10 Aufrufe**. Sämtliche **8 vorherigen Datensätze sind vollständig feldgleich erhalten**, einschließlich ihrer Aufruf-, Tages-, LastShown- und Wiederholungswerte. Alle **drei Tracking-Anfänge exakt unverändert**. Das vorher zuletzt gezählte Bild wurde nicht erneut gezählt.

Die zwei zusätzlichen Datensätze haben jeweils genau einen Aufruf und passenden Tageswert, keine erfundenen Wiederholungen. Beide entsprechen zwei unterschiedlichen protokollierten `display-path-changed`-Ereignissen mit existierender Anzeigedatei; `LastShown` und Logzeit stimmen innerhalb der Protokollauflösung überein. Das erste Ziel unterscheidet sich vom vorher zuletzt gezählten Bild, das zweite vom ersten. Der neue letzte gezählte Pfad entspricht dem letzten Ereignis. Somit keine Neuinitialisierung oder bloße ungeklärte Zählervermehrung.

Backup: **9 Datensätze / 9 Aufrufe**, exakt die vorherige Generation aus allen acht alten und dem ersten neuen Datensatz. Alle historischen Werte und Tracking-Anfänge auch dort erhalten. Die Rotation passt zu den tatsächlichen zwei neuen Speicherzuständen; kein unerwartetes Verdrängen durch einen leeren/ungeladenen Bestand. Noch kein Shutdown-/Neustartnachweis. Zahlen sind Momentaufnahmen, keine neuen festen Sollbestände.

Recovery-Diagnose gesund, zwei vollständige Generationen, unveränderte Revision 91 und alle 19 Rückkehrpunkte gültig. Gesamtes Launcher-Dateiinventar mit 347 Dateien byte-/hashgleich. Sämtliche 133 nativen Anwendungswerte unverändert, ebenso Installation und vollständiger Autostartzustand. Gesicherter alter Loginhalt ist exakter Präfix; neuer geprüfter Abschnitt **35 INFO / 0 WARN / 0 ERROR**. Keine Statistik- oder Recovery-Sperre technisch festgestellt.

Private Rohbelege, Statistikpaar, Logdifferenz, Prozessdaten und Vergleichsergebnisse in einem separaten Nachherverzeichnis erhalten; die ruhende Vorherbaseline und Vollsicherung bleiben unverändert. Persönliche Sicht-/Bedienprüfungen nicht aus technischen Befunden ableiten.

## Persönliche Punkte 1–4 und ruhender Neustartzwischenbeleg

Die Benutzerin bestätigt ausdrücklich **„1–4 erfolgreich, beendet“**: regulärer Start ohne erneuten Übergangs-/Migrationsdialog, Erhalt der vorhandenen Statistik, unveränderte Schnellstarter/übrige Widgets und plausibler Wiederherstellungsassistent ausschließlich zur Diagnose. Keine weitergehenden persönlichen Prüfungen daraus abgeleitet.

Vollständiges Prozessende anschließend bestätigt: **0 produktive Instanzen**. Der zusätzliche neue ruhende Statistikbeleg enthält **11 Datensätze / 11 Aufrufe**, Backup **10/10**. Sämtliche zehn beim ersten technischen Vergleich vorhandenen Datensätze sind vollständig feldgleich geblieben; alle drei Tracking-Anfänge bleiben exakt erhalten. Ein weiterer protokollierter Anzeigenwechsel mit passender Zeit, einem Aufruf und einem Tageswert erklärt den zusätzlichen Datensatz.

Die Backupdatei ist **bytegenau die zuvor gesicherte Hauptdatei mit zehn Datensätzen**. Damit hat das reguläre Beenden nicht durch eine identische Speicherung den sinnvollen älteren Backupstand verdrängt. Hauptdatei, Backup und vollständiges Modell durch zweiten unabhängigen Quell-/Kopievergleich gesichert. Die ursprüngliche Vollsicherung und bisherigen Einzelbelege bleiben unverändert.

Die bestehende App-Logrotation wurde während des Laufs an der implementierten **2-MiB-Grenze** ausgelöst. Die rotierte `previous.log` enthält den vollständigen alten Baseline-Präfix; ihr neuer Rest und das aktuelle Log bilden die geprüfte zusammenhängende Laufkette. Beide Dateien zusätzlich privat gesichert. In dieser Kette **61 INFO / 0 WARN / 0 ERROR**. Die Rotation ist reguläres Loggerverhalten, kein Statistikverlust und keine neue Fehlerkorrektur.

Recovery weiter gesund, beide Generationen und alle 19 Rückkehrpunkte gültig. Launcher-Dateiinventar, native Konfiguration, Installation und Autostart auch nach dem Beenden exakt unverändert. **Der erneute Benutzerstart wurde anschließend angefordert und erfolgreich ausgeführt.** Danach gegen den eingefrorenen ruhenden 11/11-Bestand prüfen; legitime neue Bildwechsel sind weiterhin zulässig.

## Technische Neustartprüfung 2

Nach der unabhängig verifizierten ruhenden 11/11-Zwischenaufnahme bestätigt die Benutzerin den erneuten Start mit **„gestartet“**. Genau eine primäre normale Debug-Instanz ohne Zusatzargumente am vorbereiteten Programmort und gehaltene Instanz-Mutex erneut bestätigt. Der Agent hat weder gestartet noch beendet.

Zum Erfassungszeitpunkt **12 Datensätze / 12 Aufrufe**. Alle **11 vorher gesicherten Datensätze vollständig feldgleich**, alle **drei Tracking-Anfänge exakt erhalten**. Das zuvor zuletzt gezählte Bild wurde nicht nochmals gezählt. Der eine neue Datensatz entspricht einem unterschiedlichen protokollierten Anzeigenwechsel mit existierender Datei, passender Zeit, einem Aufruf und einem Tageswert; Wiederholungswerte konsistent. Die Backupdatei ist **bytegenau die ruhende Hauptdatei mit 11/11**. Keine stille Neuinitialisierung oder unerwartete Backup-Verdrängung.

Recovery weiter gesund, beide vollständigen Generationen und alle 19 Rückkehrpunkte gültig. Vollständiges Launcher-Inventar, native Konfiguration, Installation und Autostart exakt gegenüber dem ruhenden Zwischenbeleg erhalten. Log-Präfix seit Beenden erhalten; neuer Abschnitt **25 INFO / 0 WARN / 0 ERROR**. Keine Statistik-/Recovery-Sperre technisch festgestellt.

Diese technischen Ergebnisse belegen den Datenerhalt beim Neustart. Die erste kurze Benutzerantwort bestätigte zunächst nur die ausgeführte Startaktion. Auf die anschließende ausdrückliche Frage nach Dialogfreiheit, Statistikerhalt und normaler Bedienung bestätigte die Benutzerin **„funktioniert alles“**. Damit ist auch persönlicher Punkt 5 erfolgreich; kein weiterer Neustart durchgeführt oder erforderlich.

## Persönliche Abnahme und abschließende Bewertung

Die Benutzerin bestätigt alle fünf Punkte der [Kurzcheckliste](QUICKLAUNCHER_20_PHASE_07C1B_MANUAL_ACCEPTANCE.md). Punkte 1–4: „1–4 erfolgreich, beendet“. Nach zusätzlicher ruhender Aufnahme, tatsächlichem Neustart und erfolgreichem technischen Vergleich bestätigt sie auf die konkrete Frage zu Punkt 5: **„funktioniert alles“**. Keine zusätzlichen Monitor-/DPI-Konfigurationen, produktiven CRUD-/Restore-/Fehlerfälle oder weitere Produktfunktionen daraus abgeleitet.

**C-B01 – hinsichtlich des verursachenden Programmfehlers geschlossen.** Ursache reproduzierbar nachgewiesen (Speichern vor Laden), gezielt korrigiert, Lade-/Schreibschutz und Backupverhalten isoliert geprüft. 4.249 erfolgreiche Assertions, Debug/Release ohne Fehler/Warnungen, danach produktiver Datenerhalt bei Start, regulärem Beenden und Neustart technisch und persönlich bestätigt. Tracking-Anfänge bleiben erhalten; protokollierte echte Anzeigenwechsel erklären ausschließlich zulässige neue Zählungen. Verlorene historische Daten sind **nicht wiederhergestellt**. Eine optionale spätere Rekonstruktion bleibt getrennt, ohne automatische Freigabe für 07C.1C.

**C-H01 – für die freigegebene neue Recovery-Architektur und ihren regulären Betrieb geschlossen.** Architektur-/Plateau-/4096er-Fortführungs-/Integritäts-/Abbruchnachweise aus 07C.2B und dessen persönliche 9/9-Abnahme bleiben gültig. Produktiver Metadatenübergang in 07C.2C technisch bestätigt; nun ergänzend aktuelle Diagnose-/Bestands-/Betriebs-/Neustartprüfung und persönliche kombinierte 5/5 erfolgreich. Zwei vollständige Generationen, alle 19 vorhandenen Rückkehrpunkte und Ressourcen über beide normalen Starts erhalten, Launcher-Inventar unverändert. Damit ist die zuvor unterbrochene **persönliche Restabnahme 07C.2C abgeschlossen**.

Nachweisgrenzen bleiben ausdrücklich bestehen: native OLE-Automation weiterhin nicht bestanden und als Testeinschränkung akzeptiert; kein abrupter VM-Neustart und keine Garantie physischer Stromausfallsicherheit. Exakte produktive Gesamtdauer/Peak des damaligen Übergangs wurden nicht nachträglich gemessen und werden nicht behauptet. Keine allgemeine Mehrprozess-Statistikdatenbank, unbegrenzte Kapazität oder universelle Hardware-/DPI-Abdeckung zugesichert. Diese dokumentierten Grenzen werden durch die Schließung nicht zu bestandenen Tests umgedeutet.

Die [aktive Release-Bewertung](QUICKLAUNCHER_20_RELEASE_READINESS.md) schließt C-B01/C-H01 in diesem Umfang. Die Abnahme ist **keine pauschale Release-/Veröffentlichungsfreigabe** und kein Auftrag für 07C.1C, 07C.3 oder 07D.

## Git, laufender Stand und Haltepunkt

`feature/quicklauncher-20-phase-07`, HEAD `16c5a00`; vorhandene lokale Sicherungscommits 930c25a/16c5a00 unverändert. Korrektur- und Abnahmeänderungen uncommittet/unstaged, Index leer. Keine privaten Rohbelege in Git. Späterer vollständiger Git-Abschluss einschließlich Commit/Merge/Prüfung/Push bleibt nur nach ausdrücklicher Freigabe vorgesehen.

Die persönlich gestartete korrigierte Anwendung **läuft weiter**; der Agent hat weder gestartet noch beendet. Keine historische Statistikreparatur/-zusammenführung, Remigration, automatische Rücksicherung, Installation, Versions-/Autostartänderung oder Ressourcenbereinigung. Keine Folgephase begonnen. **Auf neuen ausdrücklichen Auftrag warten.**
