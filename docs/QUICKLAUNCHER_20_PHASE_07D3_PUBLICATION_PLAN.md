# Phase 07D.3 – konkreter Veröffentlichungsplan 2.8.0

> **Ausgeführt am 08.12.2026:** GitHub-Veröffentlichung und unabhängige öffentliche Downloadverifikation erfolgreich; Release-Commit 30c4f5d, Tag v2.8.0 unverändert. Website ausdrücklich separat beauftragt und nicht bearbeitet. Die folgende Planung dokumentiert den historischen Ablauf; der frühere Website-Schritt ist durch die aktuelle Freigabe ausdrücklich aus diesem Auftrag ausgegrenzt.


Stand 08.12.2026. **D2-B01/D2-B02 mit 07D.2A geschlossen; lokale Vorbereitung abgeschlossen. Veröffentlichung weiterhin ausdrücklich gesperrt.** **Nur vorbereitet, nicht ausgeführt. Ausdrückliche Veröffentlichungsfreigabe erforderlich.** Lokale Grundlage: [07D.1](QUICKLAUNCHER_20_PHASE_07D1_REPORT.md), [07D.2](QUICKLAUNCHER_20_PHASE_07D2_REPORT.md).

1. Freigabe und den Release-Commit dieses Berichts anhand von `artifacts/release-2.8.0/RELEASE-MANIFEST.json` sowie `SHA256SUMS.txt` bestimmen. Finalen lokalen Release-Commit mit dem privaten externen Artefaktmanifest, Dateigrößen und SHA-256-Werten abgleichen. `master` sauber, Index leer; keine offenen Blocker. Installer nicht produktiv ausführen.
2. Tatsächlichen Remote-Stand erneut per Fetch und `git ls-remote --heads --tags origin` prüfen. Origin muss weiterhin zum akzeptierten GitHub-Repository gehören. Bei neuen/fremden Commits, Divergenz oder vorhandenem abweichendem v2.8.0 anhalten; kein Überschreiben/Force-Push/Rebase.
3. Nach ausdrücklicher Freigabe lokalen master normal pushen und genau dem geprüften Release-Commit den endgültigen Tag **v2.8.0** zuordnen und pushen. Vorher kein endgültiger Tag. Commit-/Tag-Signierung nur bei tatsächlich konfiguriertem Schlüssel behaupten.
4. Commit-OID und Tagziel unabhängig mit direktem Serverabgleich verifizieren; GitHub-Repository/Branch/Release-Tag erneut lesen. Lokale Tracking-Refs allein reichen nicht.
5. GitHub-Release für v2.8.0 mit den vollständigen [Release Notes EN/DE](release-notes-2.8.0.md) erstellen. Ausschließlich die finalen geprüften normalen Windows-Artefakte, Einzelprüfsumme, SHA256SUMS und datensparsames Manifest hochladen. Keine privaten Profile, Test-/Marketingpakete, Rohlogs oder Aktivierungen. Android 1.1.7 weder neu bauen noch als neue Version ausgeben; vorhandenen öffentlichen Download weiter verlinken.
6. Nach Upload Größen und Hashes der tatsächlich von GitHub abrufbaren Dateien unabhängig prüfen. Kein nur lokal erfolgreiches Uploadkommando als Abschluss werten.
7. Nach gesonderter entsprechender Autorisierung Website aktualisieren: neue Version, Schnellstarter-2.0-Funktionen, Statistikfix, Upgrade-/Downgradehinweise und verifizierte Downloads. Vorhandene andere Produktfunktionen erhalten. Websiteänderungen/Deployment gehören nicht zur jetzigen Freigabe.
8. README-Vorbereitungsstatus und Downloadverweise auf die dann tatsächlich bestätigte Veröffentlichung umstellen; erforderliche Quellen-/Websiteänderungen nachvollziehbar sichern und nur im freigegebenen Umfang veröffentlichen. Keine vorgespiegelten jetzt schon verfügbaren v2.8.0-URLs.
9. GitHub-Release, Remote-master/Tag, Downloads, Checksummen und Website abschließend unabhängig überprüfen und 07D erst danach als vollständig abgeschlossen dokumentieren. Entwicklungsbranches erhalten.

Der Windows-Installer ist derzeit unsigniert. Checksummen identifizieren Bytes, ersetzen aber keine Herausgebersignatur. Bekannte Nachweisgrenzen bleiben im lokalen Bericht sichtbar. Die produktive Anwendung, Autostart und Benutzerdaten werden durch Veröffentlichung nicht eigenständig verändert. Kein historischer Statistikrestore.
