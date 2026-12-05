# Schnellstarter 2.0 – Vorbereitung Phase 01C.3

Stand: 05.12.2026. **Vorbereitung abgeschlossen; verbindlicher Freigabehalt vor
produktiver Migration und Aktivierung.** Der laufende Legacy-Betrieb bleibt aktiv.
Dieser Bericht enthält ausschließlich bereinigte Zusammenfassungen. Private
Namen, Startargumente, Rohdatensätze, Pläne und Ressourcen bleiben außerhalb Git.

## Git-Vorbereitung und Umfang

Die freigegebenen **genau 39 Dateien aus 01C.2** wurden vor Beginn dieser Phase
als `bba9246` (`feat: integrate isolated launcher V2 aggregate and UI operations`)
gesichert. HEAD und Branch bleiben `bba9246` / `feature/quicklauncher-20-phase-01`.
Index leer; neue 01C.3-Änderungen sind uncommittet/unstaged.
Kein Rebase, Merge, Push, Versionswechsel, Installationslauf oder Austausch.

## Produktive Fabrik und Aktivierungsmechanismus

`LauncherProductionApproval`, `LauncherProductionStore` und
`LauncherAggregateContext.CreateProduction` ergänzen die zuvor absichtlich
fehlende produktive Grenze. Der normale Start einschließlich `--tray` bleibt
Legacy; es gibt keinen automatischen Such-/Schreibweg für Freigabedateien.
Nur ein einzelnes explizites Argument
`--launcher-v2-approval=ABSOLUTER_PRIVATER_DATEIPFAD` kann den vorbereiteten
produktiven Pfad auswählen. Relative, doppelte oder unbekannte V2-Argumentformen
werden abgewiesen. Fehler nach explizitem V2-Wunsch starten keinen Legacy-Ersatz.

Die private JSON-Freigabe benötigt Format 1, ActivationApproved, einen bewussten
Bestätigungstext, Windows-SID, Profilpfad, exakten Ressourcenroot, festen
Launcher-Registry-Pfad, unveränderten Legacy-Rohhash und genehmigte Widget-IDs.
Für fehlendes V2 sind zusätzlich MigrationApproved und die konkrete
PreviewSignature erforderlich. Diese bindet Quellhash, vollständigen Leserplan,
Ressourcenidentität und Inhalts-Hashes der zu sichernden eigenen Ressourcen.
Geänderte Quellen, Ressourcen oder Plan-/Sprachkontexte verlangen neue Vorschau.

**Keine aktive Freigabedatei wurde angelegt.** Ein ausschließlich privater Entwurf
hat beide Freigabeflags false und einen leeren Bestätigungstext. Dieser Entwurf
kann keine Aktivierung bewirken. Die neue Fabrik wurde nicht gegen den realen
Store ausgeführt.

Die Fabrik friert die Freigabe als unabhängige Kopie ein. Sie prüft vor jeder
Verzeichniserstellung die echte primäre Instanz, SID, Windows-Profil und den
kanonischen `%LOCALAPPDATA%\WallpaperControl\Launcher`-Root. Der Zielstore ist
fest `HKCU\Software\WallpaperControl`; ein fremdes Profil lässt sich nicht durch
Pfadübergabe auswählen. Die exakten GUID-/Temp-Grenzen von CreateIsolated bleiben
unverändert. Marketing-Export-Builds verweigern die produktive Fabrik zusätzlich
bereits auf dem Compile-Pfad.

## Writer-Ausschluss und Initialisierung

- Die bestehende globale per-SID-SingleInstanceGuard muss vom echten primären
  Programmprozess auf dem Eigentümerthread gehalten werden. Ein frei benannter
  Testguard ist niemals eine produktive Berechtigung. Program hält den Guard bis
  nach Ende des Hosts. Ein V2-Aktivierungswunsch wird nicht an eine laufende alte
  Instanz weitergereicht.
- Der vorhandene globale Store-Mutex schützt weiterhin jede synchrone
  Repository-Transaktion. Genau ein Aggregatkontext und UI-Host je Store bleiben
  verbindlich. Keine Await-Unterbrechung innerhalb einer Mutex-Lease.
- Der produktive Store prüft vor Acquire/Read/Write primäre Instanz und Legacy-Hash.
  Ein nachträglich gelaufener alter Writer wird dadurch erkannt; weitere Arbeit
  ist gesperrt. Der normale Ausschluss alter Instanzen erfolgt über den bestehenden
  globalen Instanzmutex. Ein böswilliger Prozess mit derselben SID außerhalb aller
  Verträge ist dadurch kein ACL-sandboxierter Gegner; alte Writer müssen vor
  echter Ausführung auch betrieblich ausgeschlossen werden.
- Vorhandenes gültiges V2 hat Vorrang, auch absichtlich leer. Reguläre spätere
  Revisionen sind unter den genehmigten stabilen Widget-IDs zulässig; der alte
  initiale V2-Rohhash wird nicht bei jedem Neustart erzwungen. Beschädigtes/fremdes
  V2 bleibt blockiert. Fehlendes V2 ohne konkrete Migrationsfreigabe bleibt blockiert.
- Fabrik-Preflight ist lesend vor dem sichtbaren Host; die Initialisierung prüft
  auf dem Worker erneut. Erst dann dürfte der vorhandene Koordinator mit erwartetem
  Quellhash die geschützte Sicherung und V2-Initialisierung ausführen. In dieser
  Phase wurde das ausschließlich synthetisch geprüft. Ein exakt verifiziertes
  geschütztes Format-2-Paket kann für einen sicheren Wiederanlauf erkannt werden;
  fremde/unklare/vorbereitete Katalogreste blockieren bis zur gesonderten Prüfung.

## MainForm, WidgetManager und Desktop-Lebenszyklus

Program übergibt einen genehmigten produktiven Kontext an einen eigenen MainForm-
Einstieg. Sprache/DPI werden wie bisher vorher initialisiert. Der gemeinsame Host
verwendet unverändert den zentralen Kontext, bestehende Form, Einstellungen,
ID-Kommandos und Preview-/Commit-/Cancel-Verträge.

Im produktiven Hostpfad startet WidgetManager nach Kontextinitialisierung auch
die vorhandenen anderen Widgets über ApplyVisualState und Visitor-Lebenszyklus.
Launcher-Fenster werden für Desktop-Snapping, FormClosed und Show-Desktop-/Explorer-
Reparatur registriert. `ILauncherDesktopHost` kapselt Show/Attach/Keep/Interaction;
Windows benutzt die vorhandenen DesktopWidgetNative-Funktionen. Ein fehlgeschlagenes
Attach verändert keine gespeicherten Daten und wird lokalisiert gemeldet.
Wallpaper-Modi, vorhandene Aktivitäts-/Ruhezustände und reguläres Tray-Verhalten
verwenden weiterhin den bestehenden Manager. Echter produktiver Shell-Start
verwendet Process.Start mit dem bisherigen StartInfo-Vertrag; Website-Icons
behalten auch User-Agent und den kontrollierten bisherigen 403-Fallback.

Der isolierte Hosttest nimmt exakt denselben Manager-/MainForm-Lebenszyklus mit
einem Desktopadapter entgegen, der keine produktive Desktopanbindung ausführt.
Er erhält dadurch weder produktive Store- noch Shell-Berechtigungen.

MainForm-AppSettings wurden aus dem bisherigen Feldinitialisierer in die
Konstruktion verlegt und werden bei injiziertem Manager **vor dem ersten Lesen**
an dessen expliziten isolierten Schlüssel gebunden. Auch der nichtproduktive
Manager-Twitch-Tokenstore benutzt diesen Schlüssel. Ohne injizierten Manager
bleibt der bisherige produktive AppSettings-Pfad erhalten. Die unveränderte
MainForm-Navigationssuite konnte dadurch vollständig isoliert ausgeführt werden.

Shutdown verwendet weiterhin den verfolgten Close-Task: ungespeicherte Darstellung
auflösen, bei echtem Ende Downloads abbrechen und angenommene Commits drainieren,
erst danach Fenster/Repository freigeben. Close-to-tray stoppt den Writer nicht.
Andere Widget-Konfigurationen bleiben außerhalb der Launcher-Transaktion;
allgemeines Settings-Save schreibt im V2-Host niemals den Legacy-Launcher.

## Prüfung: Neue produktive Host-Anbindung

`dotnet run --project WallpaperControl.RegressionTests -c Release -- --launcher-production-host-checks`

**Exitcode 0; 43 Prüfungen bestanden.** Abgedeckt sind Moduswahl, explizite
Argumentform, inaktive/fehlende Freigabe, Profil-/Rootbindung, falscher Guard,
separater Prozess unter gehaltenem Instanzmutex, Rohhash-/Plan-/Ressourcenänderung,
Migration ohne Vorschaugenehmigung, gültiges V2 nach Revisionserhöhung, kein
Remigrationsplan, gesperrtes V2 sowie normale Assembly ohne Marketing-Hooks.

Synthetischer produktiver Hostpfad: koordinierte Initialisierung, Desktop-
Registrierung/Attach/Repair, Wallpaperwechsel, Ruhe/Aktivität, Interaktion im
Preview, MainForm-AppSettings-Isolation, Navigation/Save/Shutdown, Erhaltung
anderer Widgetwerte/Legacy-Quelle, beschädigtes/nicht unterstütztes V2,
fehlende Quelle, blockierte Migration und Backup-/Initialisierungsfehler.
Read-only-Preview erstellt keine Ressourcenverzeichnisse oder V2-Werte und kann
exakt passende verifizierte geschützte Archive erkennen.

## Prüfung: Sieben bisherige Gruppen

Jeweils Release-Test-Runner, Exitcode 0; bestehende Tests unverändert:

| Gruppe / Schalter | Bestandene Prüfungen |
|---|---:|
| `--launcher-document-checks` | 100 |
| `--launcher-persistence-checks` | 92 |
| `--launcher-migration-checks` | 90 |
| `--launcher-widget-checks` | 135 |
| `--launcher-website-icon-checks` | 114 |
| `--launcher-integration-checks` | 92 |
| `--shared-ui-checks` | 30 |

Die Integrationssuite erzeugte erneut ihre synthetischen Bilder/Messwerte;
anschließend wurden die bereits abgenommenen 01C.2-Artefakte exakt auf den
Commitstand zurückgesetzt. Keine historischen Abschlussberichte geändert.

## Prüfung: MainForm-Navigationssuite

`--widget-navigation-checks`: **Exitcode 0; 572 Prüfungen bestanden.** Die
bestehende Testdatei bleibt unverändert. Isolierter Manager/AppSettings-Store,
5 Sprachen, Skalierungen 1/1,5/2, Designs, alle Widgetseiten, Save/Discard/Cancel,
Fenster-/Tray-Wiederherstellung und Auswahl-/Navigationszustände wurden geprüft.
Es bleibt kein AppSettings-Isolationsblocker. Die zusätzlich neuen V2-Hosttests
prüfen den aktuellen Launcher-Kontext mit echter MainForm-Navigation/Session.

## Prüfung: Release-Build und Marketing-Build

`dotnet build WallpaperControl.sln -c Release --no-restore -v quiet` sowie
Release-Kompilierung des Regressionstestprojekts: **0 Fehler, 0 Warnungen**.
Keine Version-/Projektdatei geändert.

Zusätzlich ausschließlich gebaut, nicht ausgeführt:
`dotnet build tools/MarketingWidgetExport/MarketingWidgetExport.csproj -c Release -p:MarketingExport=true --artifacts-path artifacts/quicklauncher-01c3-marketing -v quiet`.
**0 Fehler, 0 Warnungen**; eigenes ignoriertes Artefaktverzeichnis. Kein Export,
keine produktiven Snapshot-Skripte, kein Start des Marketing-Produktbinaries.

## Gesonderte Prüfung des Marketing-Commits a68f7ac

Der Commit verändert 14 Dateien, 534 Einfügungen/6 Löschungen. Er enthält keine
Launcher-Registry-/Repository- oder normalen Programmstartänderung.

| Bereich | Änderungen / Abhängigkeiten / Wirkung |
|---|---|
| `WallpaperControl.csproj`, `Properties/AssemblyInfo.cs` | Explizites MarketingExport=true setzt MARKETING_EXPORT, gesonderter Friend-Zugriff und Assembly-Marker; normale Builds enthalten diese nicht |
| `MarketingRenderSurface.cs` | Nur im Export-Build: transparenter PArgb-Rand von 8 Pixeln und Zeichenoffset |
| Clock/System/Calendar/Notes/VisitorMode-Forms | Gefrorene Zeit/Testdaten, nativer Renderpfad mit Export-Rand, im Systemexport kein Hardwaremonitor; normale Zweige bleiben vorhanden |
| `tools/MarketingWidgetExport/{csproj,Program.cs}` | Eigenständiges Windows/.NET-10-Tool, nicht Teil der normalen Solution/Installation; benötigt explizite Artifacts-Trennung, Layout-/Fixture-Quelldateien und Ressourcen |
| README, Snapshot-/Test-Skripte, demo-snapshot | Separates Export-/Vergleichsverfahren; Snapshot-Skript liest breitere Produktionsmetadaten und wurde hier nicht ausgeführt; Demo-Daten statt Benutzerinhalte |

Im normalen Systemrenderer wurden Ausdrücke mit bitmap.Width/Height auf lokale
Zeichenmaße umgestellt; ohne Marketing-Flag sind diese identisch definiert.
Kalender-Tagesvergleich benutzt ohne Flag weiterhin DateTime.Today. Clock-
Zusatzrendern und private IVT-/Marker-Hooks existieren nur im Export-Build.
Die normale Assembly-Prüfung bestätigt das Fehlen von MarketingRenderSurface
und MarketingExport-Metadaten. Der separate Export-Build kompiliert erfolgreich.

**Empfehlung:** Nicht ungeprüft den ganzen historisch geerbten Branch in master
übernehmen. Den Export als separat beurteilten optionalen Tool-/Renderer-Commit
führen; nur übernehmen, wenn das interne Marketingverfahren weiterhin gebraucht
wird. Export- und Produktartefakte strikt trennen, niemals die App aus einem
Marketing-Build installieren/starten. Sonst später gezielt ohne Historienumschreiben
abtrennen. Launcher-Code hat keine fachliche Exportabhängigkeit. Hier keine
Historienbereinigung, kein Entfernen/Cherry-pick/Merge vorgenommen.

## Tatsächliches Zielprofil – lesend verifiziert

Ziel ist die eine laufende WallpaperControl-Installation des interaktiven
Windows-Benutzers, nicht ein aus dem Entwicklerarbeitsverzeichnis abgeleitetes
Profil. Prozess-Eigentümer-SID, geladenes nicht-systemisches Profil, laufender
EXE-Pfad und Autostartpfad stimmen überein. Vollständiges Konto/SID/Profil/PID
stehen nur im privaten Evidenzprotokoll. Die anderen gefundenen nichtsystemischen
Profile sind nicht geladen und besitzen nicht diesen WallpaperControl-Prozess;
es besteht keine Mehrdeutigkeit für den ermittelten Zielbestand.

| Befund | Bereinigtes Ergebnis |
|---|---|
| Laufende/Installierte Version | 2.7.0.0, genau ein WallpaperControl.exe-Prozess des Zielkontos |
| Laufende EXE | `%LOCALAPPDATA%\Programs\Wallpaper Control\WallpaperControl.exe` |
| Profil-/Registry-Zuordnung | Geladenes Profil der Prozess-SID; `HKCU\Software\WallpaperControl` |
| Autostart | Ein passender HKCU-Run-Eintrag, dieselbe EXE mit `--tray` |
| Weitere Autostarts | Keine direkte passende Aufgabe/Action, zusätzlicher Run-/RunOnce-/32-Bit-Eintrag oder Startup-Link gefunden |
| Ressourcenroot | `%LOCALAPPDATA%\WallpaperControl\Launcher` |
| Shortcuts / Icons | Unterverzeichnisse `Shortcuts` und `Icons` dieses Roots |
| Vorgesehene Sicherung | Unterverzeichnis `Backups`, aktuell nicht vorhanden; nicht angelegt |

Die installierte EXE wurde nur auf Version/Länge/SHA-256 gelesen. Keine Datei
kopiert, ersetzt oder installiert. Kein Prozess beendet und kein Autostart
verändert. Prozess- und Startup-Prüfung erfolgten read-only; Fenstergeometrie
wurde ausschließlich mit lesenden Win32-Abfragen erfasst, ohne UI-Bedienung.

## Konkrete lesende Migrationsvorschau

| Frage | Ergebnis des tatsächlichen Bestands |
|---|---|
| Legacy-Wert | Vorhanden, Registry-Typ String; 6.372 exakte UTF-16-Bytes |
| V2-Wert | Nicht vorhanden; kein bereits gültiger V2-Bestand zu remigrieren |
| Einträge aktuell / Übernahme | **11 / 11 vollständig übernommen** |
| Reparaturen | **0**; keine reparaturbedürftigen Einträge |
| Archivierungsbedürftige / nicht direkt darstellbare Einträge | **0** |
| Starttypen | 3 Programme, 7 Windows-Verknüpfungen, 1 Website |
| Verwaltete Verknüpfungen | 7, vorhanden und sicher lesbar |
| Individuelle Icons / Favicons | 0 / 1; vorhandenes Favicon-PNG sicher lesbar |
| Fehlende Startziele / verwaltete Ressourcen | **0 / 0** |
| Zu sichernde Ressourcen | 7 .lnk + 1 PNG, zusammen **22.049 Bytes** |
| IDs / Namen / Ziele / Argumente / Reihenfolge | In privatem Datensatzvergleich vollständig erhalten |
| Icon-/FaviconFor-/Eigentumsverträge | Im Vergleich vollständig erhalten |
| Kandidatenvalidierung | **SerializedRoundtripValid**, kein fachlicher Importblocker |

Legacy-Rohhash nach dem freigegebenen LauncherStoredValue-Vertrag (NativeKind,
IsJsonString und exakte UTF-16-Codeeinheiten):
`4757777E4F37B3ADE5DE8662FDC37D9BF0EACB8B3D0AF00303EAB8E91E69502B`.

Vorschau-Signatur (Quelle/Plan/Ressourcen):
`840E7BE23FBBB3C16B7D56FBE8E20488B2A195E40BEC562A1D2D0A4D1CC6A85D`.

Die vollständige geordnete Namensliste und der konkrete Leserplan liegen im
privaten lokalen Abnahmedokument `MIGRATIONSVORSCHAU_PRIVAT.md` samt Begleitdateien.
Es wurden keine Namen, Ziele, vertraulichen Argumente oder Raw-/Plan-Dateien
in versionierte Projektdateien kopiert. Der private Plan enthält die echten
Rohdatensatzarchive und den Kandidaten und darf nicht committet werden.

### Darstellung und Geometrie

Aktiviert und gesperrt; Stil Glow (2); Namen sichtbar; 3 Spalten; LegacyLayout
mit 32-Pixel-Icons; maximale logische Höhe 500. Gespeicherte Position **(3, 99)**
bleibt erhalten. Bei 11 Einträgen plus Add-Zelle ergeben sich 4 Rasterzeilen ×
78 = 312 Inhaltspixel; mit Header/Footer 54 + 25 ergibt sich **341 × 391** logisch.
Die lesend ermittelte laufende Fenstergeometrie bestätigt **(3, 99, 341, 391) bei
96 DPI**. Der Kandidat erhält alle bisherigen wirksamen Darstellungsparameter;
die vorhandene LegacyLayout-Größenberechnung bleibt maßgeblich. Der Leserplan enthält dazu genau einen Hinweis auf die inhalts-/bildschirmabhängige
Laufzeithöhe, keinen Daten- oder Validierungsfehler. Eine tatsächliche
V2-Sichtprüfung mit diesem privaten Bestand wurde nicht vorweggenommen.

### Speicherplatz und Blocker

Original (UTF-16), Leserplan (UTF-16) und eigene Ressourcen benötigen zusammen
**68.097 Bytes Nutzlast**. Die Vorschau reserviert zusätzlich das vollständige 4-MiB-Budget für Manifest/
Paketmetadaten und eine vollständige transiente Kopie: konservativ
**8.524.802 Bytes, etwa 8,13 MiB**. Diese Schätzung ist kein bereits erstelltes
Paket; die tatsächliche Writer-Validierung und freigegebenen Budgets bleiben
verbindlich. Das vollständige freigegebene Manifestbudget ist damit auch bei größeren
Metadaten berücksichtigt. Beim Lesen standen rund **1,198 TB (>1 TiB)** frei.

Die freigegebenen Einzel-/Gesamtbudgets werden eingehalten: Quelle/Plan jeweils
16 MiB, Manifest 4 MiB, Asset 64 MiB pro Datei, normale Retention 20/256 MiB mit
freigegebenem Übergang. Geschützte/unklare Pakete werden niemals bereinigt.
Keine technischen oder fachlichen Importblocker festgestellt. **Betriebliche
Ausführungsgrenze:** Der bisherige Prozess läuft weiterhin; eine konkrete
Aktivierungsfreigabe liegt nicht vor. Beides muss vor echter Ausführung gezielt
aufgelöst werden, ohne jetzt einen Prozess zu beenden.

## Nachweis unveränderter produktiver Zustand

Nach Implementierung/Tests erneut lesend geprüft, jeweils positiv:

- Legacy-Rohhash exakt unverändert; V2 weiterhin nicht vorhanden.
- Alle acht ursprünglich gelesenen eigenen Ressourcen mit identischen SHA-256.
- Installierte EXE mit identischem SHA-256 und ursprünglicher Prozess weiterhin aktiv.
- HKCU-Run-Eintrag exakt unverändert.
- Produktives Backup-Verzeichnis weiterhin nicht vorhanden.

Die Detailbelege stehen nur lokal im privaten `post-preparation-guards.json`.
Keine produktiven Registry-Werte, Sicherungen oder Ressourcen geschrieben.

## Vorgesehener späterer Ablauf – noch nicht ausgeführt

1. Genau diese private Namens-/Ziel-/Ressourcen-/Darstellungsvorschau manuell
   prüfen und ausdrücklich freigeben. Bei geändertem Quellhash/Assethash neue
   Vorschau. Die aktuelle Vorbereitung ersetzt diese Zustimmung nicht.
2. Den neuen separat gebauten Produktstand samt SHA-256 und Zielprofil bestätigen;
   vorhandene installierte EXE und ursprünglichen Ressourcensatz erhalten.
   Autostart-/Startpfadkontrolle separat konkret freigeben: der heutige Autostart
   startet weiterhin den alten Legacy-Stand und darf nicht unkontrolliert beim
   nächsten Login wieder als Writer auftreten. Aktuell keine Änderung daran.
3. Erst nach entsprechender Zustimmung die alte Anwendung regulär schließen,
   ausstehende Arbeiten abwarten, Prozessfreiheit und Ausschluss alter/geplanter
   Writer bestätigen. Keinen Zwangsabbruch benutzen.
4. Quelle/V2/Assets/Platz erneut lesen. Private Freigabe mit konkreter SID, Profil,
   Root, Quellhash, PreviewSignature und Widget-IDs explizit genehmigen. Der jetzige
   Entwurf hat false/false und einen leeren Bestätigungstext und bleibt inaktiv.
5. Den freigegebenen neuen Stand kontrolliert mit expliziter Freigabedatei starten.
   Echte primäre Instanz und Store-Gate müssen gehalten werden. Koordinator prüft
   erneut, legt erst dann die geschützte Format-2-Legacy-Sicherung an, validiert
   Original/Plan/Assets unabhängig und initialisiert V2 mit Readback.
6. Bestätigten Snapshot darstellen und den konkreten manuellen Sicht-/Funktions-
   Ablauf des Runbooks ausführen: Titel/Rahmen/Glow, Maße/Transparenz, Icons,
   Reihenfolge, kontrollierte Starts, Argumente/.lnk/Arbeitsverzeichnis, Drag/Drop,
   Preview/Cancel/Position, Sperre/Aktivierung, Tray, Ruhe, Explorer und Neustart.
   Reale Startaktionen einzeln bewusst auslösen; keine unbeabsichtigten Programme.
7. Originalhash, V2-Revision, Backups und Ressourcen erneut vergleichen. Ergebnis
   manuell bestätigen. Keine automatische Löschung, Installation oder Phase 02.

Bei beschädigtem/fremdem V2, Quellen-/Assetänderung, unbekannten Archiven,
fehlendem Platz, anderem Konto/Root, weiteren Writern oder unklarem Write-Ausgang
anhalten. Kein Legacy-Fallback, keine Defaults und keine automatische Reparatur.

## Konkreter Rückkehrplan für dieses Zielprofil

Der bisherige Stand 2.7.0.0 unter dem oben genannten Installationspfad bleibt
unangetastet; dessen Originalhash ist privat dokumentiert. Der jetzige Legacy-
Wert und alle sieben ursprünglichen .lnk plus Favicon bleiben unverändert.
Die spätere geschützte Format-2-Sicherung wäre im genehmigten Launcher-Backups-
Root abzulegen und vor jeder Rückkehr unabhängig auf Original-UTF-16/NativeKind,
Plan, Manifest und Ressourcenhashes zu prüfen.

Vor späterer Rückkehr: V2 regulär schließen und Writerfreiheit prüfen. Aktuellen
V2-Rohstand samt Ressourcen/Backups separat sichern; dessen spätere Änderungen
sind nicht im alten Legacy-Wert enthalten. Dann genau eine ursprüngliche Legacy-
Instanz aus der erhaltenen EXE mit geprüftem ursprünglichem Ressourcensatz starten.
Ein Rückwechsel zu V2 verlangt wieder den richtigen genehmigten Host/Startpfad;
zwischenzeitliche Legacy-Änderungen werden durch den Quellhash blockiert und
benötigen eine neue fachliche Entscheidung, keine stille Überschreibung.

Falls der Legacy-Wert beschädigt/verloren wäre: zuerst Diagnose, geschütztes Paket
unabhängig prüfen und exakten Registry-Typ/UTF-16-Inhalt unter isoliertem Schlüssel
rekonstruieren. Erst nach konkreter Wiederherstellungsfreigabe am tatsächlichen
Ziel ersetzen. Format 2 niemals mit dem V2-Format-1-Restore aufspielen.
Bei Indeterminate zunächst weitere Writer sperren und tatsächlich gespeicherten
Alt-/Neu-/Drittzustand feststellen. Kein blindes Restore und kein automatisches
Löschen von V2, Originalen oder Archiven. **Kein Rückkehr-/Restore-Schritt wurde
jetzt ausgeführt.**

## Verbleibende Risiken und Grenzen

- Reale Migration, geschütztes produktives Paket, Aktivierung und manuelle Sicht-
  abnahme bleiben ausdrücklich ausstehend; der gegenwärtige technische Befund
  ist eine lesende Vorschau, kein produktiver Erfolgsnachweis.
- Ein tatsächlicher Explorer-/Desktop-/Monitor-/Logoff-Lauf mit produktivem V2
  wurde nicht ausgeführt. Tests benutzen denselben Hostpfad mit Fake-Desktop und
  synthetischen Daten; die normale Navigationssuite prüft isolierte UI-Zustände.
- Produktive Erstfreigabe bindet die aktuellen Widget-IDs. Spätere Änderungen an
  dieser Identität bzw. ein fehlendes V2 mit abweichendem Katalog verlangen eine
  neue bewusste Freigabe. Ein unveränderter unvollständiger Erstlauf kann mit
  exakt passender geschützter Sicherung sicher wiederaufgenommen werden.
- Vor sichtbarem Host findet ein synchroner lesender Fabrik-Preflight statt;
  nachfolgende Initialisierung/Backups/Commits laufen auf dem serialisierten
  Worker. Sehr große Erstbestände können den Start verzögern; der konkrete
  Bestand ist klein. Quell-/Ressourcenhashes werden unmittelbar vor Migration
  erneut geprüft, aber fremde Prozesse derselben SID sind keine ACL-Gegner.
- Unbekannte oder nicht veröffentlichte Katalogreste blockieren konservativ.
  Keine Backup-Diagnoseoberfläche vor Phase 07. Bestehende C1/C2-Grenzen,
  konservative Ressourcenhaltung und DE/EN-/Fallback-Verträge bleiben bestehen.
- Dauerhafter regulärer V2-Start benötigt eine gesondert bestätigte Startpfad-/
  Autostartentscheidung. Das aktuelle unveränderte Legacy-Autostartziel darf
  nach einer späteren Migration nicht versehentlich als neuer Altwriter laufen.

## Geänderte Dateien und Git-Endzustand

HEAD `bba9246`, Branch `feature/quicklauncher-20-phase-01`, genau ein Worktree.
Keine gestagten Dateien; sämtliche folgenden Änderungen gehören zur Vorbereitung
01C.3 und bleiben uncommittet/unstaged. Historische Berichte, sieben bestehende
Prüfgruppen und Navigations-Testdatei bleiben unverändert. Private Daten liegen
vollständig außerhalb des Repositorys.

- `AGENTS.md`
- `WallpaperControl.RegressionTests/Program.cs`
- `WallpaperControl.RegressionTests/README.md`
- `WallpaperControl/Forms/MainForm/MainForm.Initialization.cs`
- `WallpaperControl/Forms/MainForm/MainForm.State.cs`
- `WallpaperControl/Program.cs`
- `WallpaperControl/Services/SingleInstanceGuard.cs`
- `WallpaperControl/Strings.en.resx`
- `WallpaperControl/Strings.resx`
- `WallpaperControl/Widgets/LauncherAggregateContext.cs`
- `WallpaperControl/Widgets/WidgetManager.LauncherV2.cs`
- `WallpaperControl/Widgets/WidgetManager.Twitch.cs`
- `WallpaperControl/Widgets/WidgetManager.cs`
- `docs/QUICKLAUNCHER_20_ARCHITECTURE.md`
- `docs/QUICKLAUNCHER_20_CURRENT_STATE.md`
- `docs/QUICKLAUNCHER_20_IMPLEMENTATION_PLAN.md`
- `docs/QUICKLAUNCHER_20_MIGRATION_CONCEPT.md`
- `docs/QUICKLAUNCHER_20_PHASE_01C3_RUNBOOK.md`
- `docs/QUICKLAUNCHER_20_PROJECT_OVERVIEW.md`
- `docs/QUICKLAUNCHER_20_REQUIREMENTS.md`
- `docs/QUICKLAUNCHER_20_TEST_CONCEPT.md`
- `WallpaperControl.RegressionTests/LauncherProductionHostTests.cs`
- `WallpaperControl.RegressionTests/LauncherProductionPreviewCommand.cs`
- `WallpaperControl/Widgets/LauncherActivationArguments.cs`
- `WallpaperControl/Widgets/LauncherDesktopHost.cs`
- `WallpaperControl/Widgets/LauncherMigrationPreview.cs`
- `WallpaperControl/Widgets/LauncherProductionActivation.cs`
- `docs/QUICKLAUNCHER_20_PHASE_01C3_PREPARATION_REPORT.md`

Insgesamt 28 geänderte/neue Dateien.

**HALT: Gesonderte manuelle Freigabe der konkreten Migrationsvorschau erforderlich. Keine produktive Migration/Aktivierung und kein Beginn von Phase 02.**
