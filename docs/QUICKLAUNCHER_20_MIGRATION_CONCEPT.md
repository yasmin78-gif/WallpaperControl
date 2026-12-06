# Schnellstarter 2.0 – Migrationskonzept

> Aktuell, 06.12.2026: Phase-03-Implementierung und synthetische Medien zur Abnahmevorbereitung freigegeben und als `d0ad147` gesichert. Separater normaler Kandidat gebaut; tatsächlicher Benutzerbestand, bestehende Format-2-/Recovery-Belege und vollständige private Sicherung erfolgreich ausschließlich lesend verifiziert. Keine produktive Aktivierung oder persönliche Phase-03-Funktionsabnahme; gesonderte Wechsel-Freigabe ausstehend. Phase 04 gesperrt, R20/R21 verpflichtende Phase-07-Gates.
>
> [Vorbereitungsbericht](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_PREPARATION_REPORT.md) · [Kompakte Checkliste](QUICKLAUNCHER_20_PHASE_03_MANUAL_ACCEPTANCE.md) · [Vollständiger Abnahmeplan](QUICKLAUNCHER_20_PHASE_03_ACCEPTANCE_RUNBOOK.md).

## Historische Phase-00-Basis und fortgeschriebene Planung

Ausgangsbefunde und damalige Freigabegrenzen im folgenden Text sind historisch. Spätere, noch nicht beauftragte Phasen bleiben Planung; aktuelle Freigaben stehen oben.

Stand: 05.12.2026. Nur Planung; keine echten Benutzerdaten wurden gelesen oder migriert.

## Quelle und Ziel

Quelle ist der unveränderte JSON-Rohwert `HKCU\Software\WallpaperControl\LauncherWidgetConfiguration`, einschließlich unbekannter Felder. Ziel ist das versionierte Gesamtdokument in `LauncherWidgetConfigurationV2` (D01). Der Altwert bleibt erhalten. Der aktuelle `LauncherSettings.Parse` ist wegen Filterung, Deduplizierung, 100er-Kürzung und Fehlerfallback keine zulässige alleinige Migrationsquelle.

| Altinformation | Übernahme |
|---|---|
| Einzelne `LauncherSettings` | Genau eine persistente Widget-Instanz, auch wenn deaktiviert oder leer |
| Keine Widget-ID/kein Name | Widget-ID aus gespeichertem Migrationsplan; lokalisierter bisheriger Standardtitel als initialer Name |
| `Enabled`, `Locked`, `Style`, `ShowNames` | Unverändert bei gültigen Werten |
| `Columns`, `MaximumHeight`, `Location` | Unverändert im LegacyLayout; abgeleitete bisherige Breite/Höhe nicht als neue feste Größe erzwingen |
| `Entries` | Reihenfolge vollständig, alle vorhandenen Datensätze berücksichtigen, nicht auf 100 begrenzen |
| `Id`, `Name`, `Target`, `Arguments` | Identisch übernehmen; Ziele beim Migrieren nicht neu auflösen/normalisieren und fehlende Dateien nicht löschen |
| `ManagedShortcut`, `CustomIcon`, `Favicon`, `FaviconFor` | Eigentums-/Cachebezüge erhalten; gleiche Pfadstrings und tatsächliche Assets sichern |
| `.lnk`-Inhalte | Bytegleich bewahren, einschließlich eingebetteter Argumente/Arbeitsverzeichnis/App-Identität |
| Fehlende neue Optionen | `ShowTitle=true`, bisherige 32er-Icon-Darstellung, kein explizites WorkingDirectory; keine automatische Ausführung |
| Unbekannte Alt-Felder/ungültige Werte | Rohdaten und Diagnose erhalten; kein stiller Verlust durch typisierte DTO-Konvertierung |

## Ablauf und Wiederholbarkeit

1. Vor normaler Launcher-Initialisierung und vor alter `.lnk`-Migration prüfen, ob V2 vorhanden ist. Gültiges V2 hat Vorrang, auch bei leerer Widgetliste. Kein Legacy-Reimport nach absichtlichem Löschen aller Widgets.
2. Unbekannte neuere Version oder beschädigtes V2 sperrt schreibende Initialisierung. Nicht mit `{}` ersetzen und nicht automatisch Altwert erneut importieren. Letzten validierten Backup-Stand anbieten.
3. Ohne V2 Altwert roh lesen. „Nicht vorhanden“ und „beschädigt“ unterscheiden. Ein unbenutztes Profil ohne Altwert erzeugt noch keinen künstlichen aktivierten Launcher; Initialzustand bleibt deaktiviert.
4. Vor Änderungen Backup-Paket erstellen: Rohwert mit Registry-Typ, Manifest/Hash, vorhandene referenzierte verwaltete `.lnk`-/Icon-Bytes und ein persistenter Migrationsplan. Neue Widget-/reparierte Element-IDs werden einmal im Plan gespeichert, bevor V2 veröffentlicht wird. Alternativ deterministische IDs nur mit festgelegtem, getestetem Algorithmus; nicht bei jedem Retry neue GUIDs erzeugen.
5. Roh-JSON verlustfrei prüfen und Kandidat im Speicher erstellen. Nichtleere eindeutige Alt-IDs bleiben. Doppelte/leere IDs werden nach D02 mit stabiler Zuordnung pro Quellenposition repariert; identische Zielpfade sind kein Dublettenlöschgrund. Unlesbare Einträge in Quarantäne mit Originalposition/JSON erhalten und melden. Bei nicht parsebarem Gesamtdokument automatischen Commit abbrechen, Original unangetastet lassen.
6. Kandidaten serialisieren/deserialisieren und semantisch vergleichen: Zahl/Reihenfolge, Werte, IDs, Referenzen, alle Einstellungen. Altwerte außerhalb bisheriger UI-Grenzen roh bewahren; eine nötige Runtime-Begrenzung nur als sichtbaren temporären Effekt anwenden oder als Reparatur ausweisen.
7. Gesamtes V2-Dokument inklusive `Migration.SourceHash`, `MigrationId`, Status und Planbezug in einem Commit veröffentlichen. Kein separater „fertig“-Schalter, der vor dem eigentlichen Dokument geschrieben werden könnte.
8. Bestätigten Stand erneut lesen/validieren, erst dann Fenster erzeugen. Das Backup darf auch nach Erfolg nicht durch normale Asset-Bereinigung ungültig werden. Kein Programmstart, keine URL-Aufrufe und keine neuen Favicon-Downloads als Bestandteil der Migration.

Idempotenz: Dasselbe Backup/Quellhash und derselbe Plan erzeugen bei Wiederholung dieselben Identitäten und genau eine Legacy-Instanz. Existierendes gültiges V2 beendet den Import. Ein abweichender Quellhash nach unterbrochenem Plan ist ein Konflikt, kein Anlass, zwei Stände zusammenzumischen. Test: Migration N-mal ausführen, Neustart an jeder Grenze simulieren und logische Gleichheit prüfen.

## Backup, Wiederherstellung und Ressourcen

Empfohlener eigener Backup-Ordner unter `%LOCALAPPDATA%\WallpaperControl\Launcher\Backups\<MigrationId oder Revision>`. Er enthält JSON/Rohwert, Schema-/App-Metadaten, Hashes und eine Zuordnung von Originalpfad zu gesicherter eigener Asset-Datei. Keine Programme oder fremden Dokumente kopieren; externe Ziele bleiben Pfadbezüge. Fehlende externe oder bereits fehlende verwaltete Dateien dokumentieren, Einträge trotzdem erhalten. Ein Backup kann verlorene externe Ziele nicht ersetzen.

Backup zunächst in eindeutigem temporärem Unterordner erstellen, Bytes/Hashes prüfen, Manifest zuletzt veröffentlichen. Nur vollständig validierte Pakete gelten als Restore-Punkte. Ownership-/Junction-Schutz auch hier anwenden. Erforderliches Backup fehlgeschlagen: Migration/Mutation nicht bestätigen. Das erste Legacy-Backup bleibt dauerhaft erhalten, weitere Revisionsbackups mit noch festzulegender Retention und ohne das letzte gültige Backup zu entfernen. Speicherplatzmangel muss kontrolliert gemeldet werden.

Restore kopiert gesicherte eigene Assets bei Bedarf in sichere eindeutige Pfade, passt Referenzen im Restore-Kandidaten an und validiert alles vor dem Dokument-Commit. Vor Restore aktuellen Rohstand separat sichern. Misslingt die Vorbereitung, bleibt aktiver Stand unverändert. Misslingt die Runtime-Neudarstellung nach Commit, aus dem bestätigten Stand erneut aufbauen. Assets aus aktiven Backups bei normaler Cleanup berücksichtigen oder als unabhängige Backup-Kopien halten.

## Fehler- und Crashmatrix

| Fehlerzeitpunkt | Erwarteter Zustand nach Wiederanlauf |
|---|---|
| Vor Backup/Plan | Altwert bleibt autoritativ; späterer Versuch möglich |
| Backup teilweise geschrieben | Unvollständiges Paket ignorieren; Altwert intakt, keine neue aktive Instanz |
| Plan fertig, V2 fehlt | Mit demselben Plan/IDs wiederholen |
| V2-Schreibfehler, Ergebnis eindeutig alt | Runtime bleibt alt, keine Ressourcen löschen, Retry möglich |
| V2-Schreibausgang unklar | V2 erneut lesen, Version/Revision/Hash prüfen; bei Unklarheit schreibgeschützt und Backup anbieten |
| V2 bestätigt, vor UI-Erstellung beendet | Beim Neustart ausschließlich V2 laden, keine zweite Legacy-Instanz |
| Cleanup/Backup-Retention schlägt fehl | Bestätigtes Dokument bleibt gültig, Restdateien tolerieren und diagnostizieren |
| V2 beschädigt / Version zu neu | Kein stiller Fallback mit anschließendem Überschreiben; Restore oder kompatible Programmversion verlangen |

## Abwärtskompatibilität und Downgrade

Update-Kompatibilität bewahrt bisherige Daten und Bedienfunktionen vollständig. Formatkompatibilität alter Binaries mit neuen Typen ist nicht möglich. Kein Dual-Write einer flachen Projektion: Diese würde Ordner/Multistarter/weitere Widgets verlieren und divergierende Autoritäten schaffen.

Ein Downgrade nutzt den unveränderten Altwert bzw. die Legacy-Sicherung plus dazugehörige `.lnk`-/Icon-Assets. Nach V2 entstandene Änderungen sind darin nicht enthalten; das ist vor Downgrade explizit anzuzeigen. Alte Versionen können den Altwert selbst verändern. Beim erneuten Upgrade bleibt bestehendes V2 maßgeblich; Differenzen zum gespeicherten Quellhash melden und einen bewussten Import anbieten, niemals automatisch überschreiben. Bestätigung dieses Vertrags ist D01.

## Freigabekriterium für Implementierung

Phase 01 darf erst nach manueller Freigabe beginnen. Migration gilt später erst als fertig, wenn synthetische Fixtures sämtliche Felder und Asset-Bytes verlustfrei übernehmen, IDs bei Wiederholung stabil bleiben und alle obigen Fehlergrenzen ohne Änderung echter Benutzerkonfiguration getestet sind.

## Verbindliche Release-Gates für Phase 07 (Freigabe 02C)

- **R20 – Sichere Journal-Fortführung:** Vor öffentlichem Release eine sichere
  Kompaktierungs-, Archivierungs- oder Checkpoint-Fortführung implementieren und
  prüfen. Die Grenze von 4096 Transaktionen darf im regulären Betrieb keine
  dauerhaft unauflösbare Schreibsperre verursachen. Sicherheits-, Backup-,
  Revisions- und Herkunftsverträge bleiben vollständig erhalten.
- **R21 – Benutzerfreundliche Wiederherstellung:** Vor öffentlichem Release ein
  verständlicher Diagnose-/Wiederherstellungsassistent für unaufgelöste
  Transaktionen und vergleichbare Startsperren. Gewöhnliche Fälle müssen ohne
  Codex, manuelle Registry-Bearbeitung oder Manipulation von Journaldateien
  behandelbar sein; Fail-closed und kein stiller Datenverlust bleiben verbindlich.

Jetzt ausschließlich geplant. Implementierung erst nach gesonderter Freigabe
in Phase 07. Release-Abnahme benötigt automatisierte Budget-/Crash-/Retention-/
Herkunfts-/Recovery-Nachweise und persönliche Bedienungsprüfung beider Gates.
