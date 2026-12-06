# Schnellstarter 2.0 – Ablaufplan produktive Mehrinstanzabnahme

> Aktuell, 06.12.2026: Phase 02 mit allen 14 persönlichen Prüfpunkten abgeschlossen. Phase 02D ist als zusätzliche Bedienungsverbesserung freigegeben und aus `a38034f` kontrolliert produktiv gestartet. Technische Startprüfung und Erhalt des unmittelbar zuvor bestätigten Benutzerbestands erfolgreich; persönliche Kurzabnahme aller vier Punkte durch den Benutzer bestätigt. Keine vollständige Wiederholung der 14 Punkte erforderlich. Nicht vorhandene Monitor-/DPI-Konfigurationen nicht persönlich geprüft. Phase 03 bleibt gesperrt; R20/R21 bleiben verpflichtende Phase-07-Release-Gates.
>
> [Phase-02D-Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_02D_ACTIVATION_REPORT.md).

## Historischer Ablaufplan des ursprünglichen Phase-02-Wechsels

Der folgende Stand vom 05.12.2026 beschreibt die damalige Vorbereitung (damals Format 1). Der ursprüngliche Wechsel und alle 14 persönlichen Prüfpunkte sind inzwischen abgeschlossen. Der Phase-02D-Wechsel verwendet die unveränderte konkret genehmigte Format-2-Datei; Ablauf, Ergebnis und neue Kurzabnahme siehe aktuellen Aktivierungsbericht oben. Die Sicherheitsverträge bleiben verbindlich; alte Sollzahlen und damalige Freigabehalte gelten nicht als heutiger Bestand.

Stand: 05.12.2026. **Nur vorbereitet, nicht ausgeführt.**
Voraussetzung ist eine separate ausdrückliche Freigabe von Bericht/Stand 02C und
anschließend des konkreten produktiven Wechsels. Weder dieser Ablaufplan noch
die isolierte Phasenfreigabe erlauben eine Aktivierung, Installation, Änderung
realer Daten, einen Autostartwechsel oder den Beginn von Phase 03.

## 1. Ausgangsstand lesend feststellen

- Laufenden Prozess, vollständigen Startbefehl, SID/Profil, primären Instanzbesitz,
  separates Release-Verzeichnis und dessen Hashinventar privat dokumentieren.
- Der bisherige abgenommene separate V2-Stand und die installierte Version 2.7.0
  bleiben auf ihren bisherigen Pfaden erhalten. Keine laufenden Dateien ersetzen.
- Registry-NativeKind und vollständige Legacy-/V2-Rohwerte, Schema, Revision,
  globale IDs, Migrationsanker, PlanReference, SourceHash und Ressourcen prüfen.
  Keine Filterung/Kürzung und keine erneute Migration.
- Die heutige private Freigabe ist Format 1. Ihr Inhalt bleibt im Ausgangszustand
  erhalten; eine Format-2-Datei wird separat neu vorbereitet, nicht darübergeschrieben.
- HKCU-Run-Wert WallpaperControl und sonstige tatsächlich vorhandene Startwege
  lesend erfassen. Der derzeit deaktivierte Legacy-Autostart bleibt deaktiviert.

## 2. Vollständigen Rückfall- und Belegbestand sichern

Nach kontrolliertem Beenden über Tray → Beenden und nachgewiesenem Prozessende
keine weiteren Writer zulassen. Rohwerte mit NativeKind, Ressourcen, komplette
Backups einschließlich geschütztem Original/Plan, gegebenenfalls Recovery-
Verzeichnis, private Freigabe und Hashinventare in einem privaten separaten
Verzeichnis sichern. Kein Material davon ins Repository übernehmen.

Alle kopierten Bytes/Hashes unabhängig zurücklesen. Geschütztes Legacy-Original,
UTF-16-Archiv, Migrationsplan, ContextHash und geschützte Assets gegen die bisher
geprüften Belege vergleichen. Beschädigte/fehlende/unklare Pakete nicht löschen,
keine Freigabe durch Katalogbereinigung erzwingen. Bei Blockern anhalten.
Die Sicherung des gesamten V2-Bestands ist ein Rückfallbeleg, keine automatische
Erlaubnis zum späteren Überschreiben zwischenzeitlich entstandener Daten.

## 3. Separaten normalen Phase-02-Stand vorbereiten

- Genau den nach 02C manuell freigegebenen Commit/Arbeitsstand in einem neuen,
  eindeutig benannten separaten Release-Verzeichnis veröffentlichen.
- Normaler Produktbuild, keine Marketing-Export-Assembly; PE-Metadaten,
  Laufzeitdateien und Paket-Hashes prüfen. Keine Versionsanhebung.
- Installierte 2.7.0 und bisherigen separaten Teststand nicht überschreiben.
- Vor Umschaltung sämtliche isolierten zwölf Prüfgruppen/Release-Build und den
  konkreten Aktivierungs-/Recovery-Vertrag dieses Kandidaten prüfen.
- Möglichst zuerst eine bytegenaue private Kopie des Bestands in einer ausdrücklich
  isolierten Testumgebung laden und Mehrinstanz-/Ressourcenreferenzen prüfen.
  Keine produktive Factory mit einem vermeintlichen Testprofil umgehen.

## 4. Einmalige explizite Format-2-Freigabe vorbereiten

Die spätere Freigabe bindet an die tatsächlich bestätigten Werte:
FormatVersion 2, ActivationApproved, exakten Acknowledgement-Text,
TargetSid, ProfileDirectory, RegistryPath, ResourceRoot, LegacyHash,
MigrationAnchor, MigrationContextHash und MinimumRevision. MigrationApproved
bleibt false; keine Erst- oder Remigration. WidgetIds sind im Format-2-Vertrag
keine unveränderliche Sammlungsliste. Alle Werte aus aktuellen privaten
Belegen gewinnen, keine Platzhalter oder ungeprüften alten Fingerprints verwenden.

Die vollständige Datei außerhalb Git konkret vorlegen und gesondert freigeben
lassen. Bisherige Format-1-Datei erhalten. Keine solche produktive Datei wurde
in Phase 02C erstellt oder verändert.

Der Recovery-Bindungshash umfasst SID, kanonisches Profil/Ressourcenverzeichnis,
Storeidentität, Legacy-Hash, Migrationsanker und ContextHash. Vorhandene Belege
müssen passen. Bereits aus älteren Ständen vorhandene Gleichrevisionsbackups
haben möglicherweise keinen Abschlussbeleg: nicht nachträglich als bestätigt
markieren und nicht entfernen. Bei solcher Startsperre Abschnitt 7 anwenden.

## 5. Kontrollierter Start – erst nach konkreter Freigabe

Primären bisherigen Prozess regulär über Tray beenden und Prozessende bestätigen.
Nur den freigegebenen separaten normalen Kandidaten mit explizitem
`--launcher-v2-approval=ABSOLUTER_PRIVATER_PFAD` starten. Ein primärer Writer,
keine Legacy-Instanz parallel, keine automatische Weiterleitung der Aktivierung.
Kein Autostarteintrag anlegen. Ein verweigerter Start darf nicht durch Legacy-
Fallback, erneute Migration oder unkontrolliertes Restore ersetzt werden.

Nach Start Rohbestand, Revision, IDs, Quellen-/Backups und Ressourcen prüfen.
Ein reiner Start konvertiert keine Widgets und legt keinen Ersatz für eine
absichtlich leere Sammlung an. Erst bewusste Benutzeroperationen dürfen Daten
ändern. Recovery-Dateien entstehen bei journalisierten V2-Transaktionen.

## 6. Persönliche Funktionsabnahme

1. Ursprüngliches Widget: Einträge, Icons, Argumente, Arbeitsverzeichnisse,
   Verknüpfungen, Reihenfolge, LegacyLayout und Position unverändert prüfen.
2. Leeres neues Widget erstellen; individuelle Namen, Unicode, gleichlautende
   Titel, Titelanzeige, alle Icongrößen, Stile, Namensanzeige und Spalten prüfen.
3. Individuelle Breite/Höhe unabhängig ändern; schmales/hohes, breites und
   scrollendes Widget sowie Rückkehr zum automatischen Layout prüfen.
4. Desktop-Resize und Positionierung gesperrt/entsperrt prüfen. Bei geöffneten
   Einstellungen Resize/Titel/Darstellung als Entwurf übernehmen/verwerfen;
   Auswahlwechsel und parallele Inhalts-/Positionsänderungen erhalten.
5. Aus Einstellungen und Kontextmenü duplizieren, auch ohne Root-Titel. Kopie
   übernimmt bestätigte Werte, nicht den offenen Entwurf. Neue IDs, sichtbare
   Position, aktiv/unfixiert, eigener Name und unverändertes Original prüfen.
6. Kopie unabhängig bearbeiten, Icon/Shortcut/Favicon ändern, Original/Kopie
   einzeln deaktivieren bzw. entfernen; gemeinsam genutzte Ressourcen erhalten.
   Keine produktiven Fehler-/Crash-Injektionen oder Cleanup-Experimente.
7. Mehrere Widgets gleichzeitig bedienen: eigene Einträge/Scrollstände,
   Fensterwechsel, Startziele und keine Aktualisierung unbeteiligter Fenster.
8. Explorer-Neustart/Desktoperneuerung, Tray-Ausblenden/-Wiederherstellen,
   Hauptfenster schließen, Ruhe/Aktivität, Power-Wechsel und Besuchermodus prüfen.
9. Reale Shell-/Verknüpfungsicons, individuelle Bilder und Favicons bei
   100/125/150/200 % und realem Monitorwechsel prüfen. Schrift-/Iconqualität,
   Arbeitsbereich, negative Monitorpositionen und erreichbare Hitboxen prüfen.
10. Alle übrigen verwendeten WallpaperControl-Widgets einschließlich Pinnzettel,
    Notizen/Reminder, Feeds und bestehender Fenster-/Speicherwege prüfen.
11. Regulär vollständig beenden und denselben Kandidaten mit derselben Freigabe
    neu starten. Sammlung, IDs, Daten, Darstellung und Positionen erhalten;
    keine neue Freigabe wegen legitimer Widget-IDs erforderlich.
12. Start-/Autostartzustand abschließend lesend vergleichen. Kein eigenständiger
    dauerhafter Autostartwechsel. Ergebnis und etwaige Nutzeränderungen privat
    dokumentieren, anschließend gesonderte Abnahme einholen.

## 7. Startsperre oder Recovery-Zustand klären

Die lokalisierte Meldung unterscheidet beschädigte Daten, fremde Herkunft,
fehlende Sicherungsbelege, unaufgelöste Transaktionen, nicht unterstützte Formate
und technische Speicherfehler. Vor jeder Klärung aktuelle Rohwerte, Belege und
Pakete unverändert privat sichern. Keine Ziele/Argumente in öffentliche Logs.

Prüfen: Schema/NativeKind/Revision/Hash, Profil/Store/Migration, geschütztes
Original/Plan, gültige normale Pakete, Recovery-Envelopes und Checksummen,
TransactionId, erwartete alte/neue Revision und Hash, BackupId, Abschlussstatus
und beobachteter Hash. Terminale Belege benötigen einen passenden erhaltenen
Backupzeugen für den aktuellen Bestand. Ein bloß passender Hash bei offener
Transaktion ist keine Abschlussbestätigung.

Gewöhnlich fehlgeschlagener Write mit dauerhaftem OldConfirmed kann unverändert
wieder anlaufen. Dauerhaftes NewConfirmed akzeptiert nur den bestätigten neuen
Bestand. Abbruch vor Abschlussdatei, kaputte/unterbrochene Dateien, fehlende
Zeugen oder widersprüchliche Daten bleiben gesperrt. Keine automatische
Wiederholung, kein automatisches Zurückspielen, keine Remigration, keine Löschung
von Backups/Journaldateien zur Umgehung. Unbelegte Alttransaktionen aus 02A/02B
werden nicht automatisch nachzertifiziert.

Unauflösbare Zustände benötigen eine konkrete manuelle Bestandsentscheidung und
eine separat geprüfte Freigabe-/Recovery-Erweiterung. Diese Phase implementiert
keinen allgemeinen Reparaturbefehl und keine Journal-Kompaktierung. Nach 4096
Transaktionen stoppt das begrenzte Journal vor weiterer Sicherung/Schreibung;
Belegarchivierung/-Fortführung muss separat entwickelt und freigegeben werden.

## 8. Rückkehrweg ohne stillen Datenverlust

Vor jedem Wechsel den inzwischen aktuellen kompletten Daten-/Ressourcen-/
Recovery-Bestand erneut privat sichern und verifizieren. Neu hinzugekommene
Widgets/Einträge und Ressourcen dürfen nicht mit dem Vorab-Snapshot überschrieben
werden. Zuerst konkrete Kompatibilität des Rückkehr-Builds lesend/isoliert prüfen.

**Bisheriger eingefrorener Phase-01-Stand:** Seine Format-1-Freigabe erwartet
exakt die ursprünglichen IDs, sein Renderer nur das damalige flache LegacyLayout
mit Titel/32px. Mehrere neue IDs, entfernte IDs oder neue Darstellungsmodi können
den Start bzw. die Darstellung sperren. Er versteht keine neuen Recovery-Belege. Der neue 02C-Code verweigert umgekehrt
einen Format-1-Start bei vorhandenem Recovery-Verzeichnis; eine alte Freigabe
darf keine Format-2-Startsperre umgehen.
Eine unveränderte installierte EXE ist daher kein allgemeiner Rückkehrweg.

Nur wenn der aktuelle V2-Bestand vollständig vom alten Stand unterstützt wird,
die ursprüngliche Freigabe weiter exakt passt und keine Recovery-Mehrdeutigkeit
besteht, darf nach konkreter Freigabe regulär zurückgewechselt werden. Den neuen
Prozess vollständig beenden, den unveränderten bisherigen separaten Stand starten,
aktuellen V2-Bestand erhalten und erneut persönlich prüfen. Schreibt dieser alte
Writer danach ohne Journal, kann die spätere Rückkehr zu 02C einen neuen
manuell geprüften Beleg-Übergang benötigen; vorhandene Belege nicht löschen.

**Bei mehreren/anders konfigurierten Widgets oder offener Recovery:** Nicht mit
der Format-1-Datei erzwingen. Den aktuellen Bestand vollständig erhalten und auf
einen ausdrücklich freigegebenen kompatiblen Phase-02-/Korrekturstand wechseln
oder den Testbetrieb bis zur Klärung stoppen. Auch 02B ignoriert neue Belege und
kann gleiche Revisionen weiter sperren; seine Eignung ist konkret zu prüfen.
Eine Rückkehr zum alten Einzelwidget-Build ist in diesem Zustand ohne gesonderte
Daten-/Kompatibilitätsentscheidung nicht verlustfrei möglich. Kein automatischer
Rollback auf den Vorab-Snapshot. Die Entscheidung erfolgt erst mit dem Benutzer.

## Abnahmegrenze

Dieser Ablaufplan ist vorbereitet. Produktiver Wechsel, Format-2-Datei,
Mehrinstanzabnahme, Autostart und Phase 03 wurden nicht ausgeführt.

## Konkret vorbereiteter Wechsel (05.12.2026)

Kandidat aus Commit `63e93192dfd8b4e9b06106b77200bb1f6aa3607d`, normaler separater Self-contained-Build,
Version 2.7.0.0, kein Marketing-Export. Alle zwölf Gruppen mit 2.259 Prüfungen
und Release-Build erfolgreich. Private aktuelle Bytekopie: ein Widget, 11 Einträge,
Revision 2, geschützte Herkunft passend; keine unbelegten Gleichrevisionsbackups.
Die vollständige private Format-2-Datei ist vorbereitet, nicht produktiv benutzt.

[Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_02_ACCEPTANCE_PREPARATION_REPORT.md)
und [kompakte persönliche Checkliste](QUICKLAUNCHER_20_PHASE_02_MANUAL_ACCEPTANCE.md).
Exakte Pfade, Dokument-/Paket-/Freigabehashes und vorgeschlagene Startargumente
liegen ausschließlich im privaten Prüfverzeichnis. Vor späterer Ausführung
gegen den dann aktuellen Bestand prüfen; nach autorisiertem Stop frische
vollständige ruhende Sicherung anlegen. Jetzt weder beenden noch umstellen.

Die private Prüfung gegen die tatsächliche eingefrorene Phase-01-DLL bestätigt:
vor Änderungen kompatibel; nach zusätzlichen Widget-IDs verweigert deren
Format-1-Vertrag den Bestand. Neue Darstellung kann trotz passender IDs vom
alten Renderer nicht unterstützt werden. Der alte Build versteht neue
Recovery-Belege nicht; geschlossene Belege sind kein bedingungsloser Rückkehrpass,
offene Transaktionen verbieten einen Ausweichstart. Kein automatischer Rollback.

Vor öffentlichem Release sind R20 sichere Journal-Fortführung und R21 bedienbarer
Wiederherstellungsassistent zwingend in Phase 07 umzusetzen und abnehmen zu lassen;
hier wurden beide ausschließlich dokumentiert.

## Autorisierter Wechsel ausgeführt

Nach gesonderter ausdrücklicher Benutzerfreigabe wurde der kontrollierte Wechsel
auf den vorbereiteten Kandidaten `63e9319` mit genau der genehmigten Format-2-
Datei ausgeführt. Alte Instanz regulär beendet, frische ruhende Sicherung
vollständig verifiziert, technischer Start erfolgreich. Ausgangsbestand mit
elf Einträgen und Revision 2 unverändert. [Aktivierungsbericht](QUICKLAUNCHER_20_PHASE_02_ACTIVATION_REPORT.md).

Die vorstehenden Vorbereitungs-Haltepunkte beschreiben den damaligen Ablauf.
Aktuell läuft der Kandidat; persönliche Abnahme bleibt offen. Keine selbständigen
weiteren produktiven Tests, Restarts oder Rücksetzungen und keine Phase 03.
