# Phase 07C – gezielte persönliche Nachprüfung

Noch offen; keine Wiederholung aller bereits abgenommenen Phasen. Änderungen betreffen ausschließlich die Laufresultat-Ablage gelöschter Multistarter und datensparsame Favicon-Diagnostik; Schema, Migration, Aktivierung und Bedienfunktionen unverändert.

1. Selbst regulär F5 ohne Argumente starten. Vorhandene Schnellstarter/Minis/Darstellung müssen erhalten sein; gesunder Start ohne Recovery-Dialog. Agent startet/beendet keine produktive Instanz.
2. Falls ein geeigneter harmloser vorhandener Multistarter verwendet wird: persönlich starten und prüfen, dass sein letztes Ergebnis/Tooltip weiterhin normal verfügbar ist. Keine produktive Lösch-/Fehlerinjektion zum Nachstellen eines Speicherlecks erforderlich.
3. Isolierter ergänzender Nachweis aus dem Repository: `dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-07c-checks`. Testadapter starten keine realen Programme; create/run/delete und das Abschlussrennen werden nur in Wegwerfdaten geprüft. Die 19 Prüfungen plus Messungen müssen erfolgreich enden.
4. Isolierter Datenschutzcheck: `dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-07c-privacy-checks`. Nur Fake-HTTP, keine realen Websites/privaten URLs verwenden.

Ergebnis der persönlichen Punkte 1/2 noch nicht behauptet. Kein produktiver Crash, kein Löschen realer Daten, keine erneute Migration oder Wiederherstellung. Unveränderte R20/R21-Abnahme A 4/4 und B 11/11 bleibt abgeschlossen. Das [NO-GO](QUICKLAUNCHER_20_RELEASE_READINESS.md) zu Statistik und Langzeitarchivierung wird durch diese kurze Nachprüfung allein nicht aufgehoben; 07D bleibt gesperrt.
