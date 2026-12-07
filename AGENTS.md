# Projektanweisungen

> Neuester 07C.2C-Stand: Benutzerin hat den regulären VS-Start und die Dialogzustimmung bestätigt. Produktiver Recovery-Metadatenübergang technisch gültig: zwei Generationen, Rohwert/Revision 91 und Herkunft exakt, 19 Rückkehrpunkte/Ressourcen erhalten, 178 abgeschlossene alte Journaldateien freigegeben. **Technische Gesamtübergabe angehalten wegen unerwarteter Statistikänderung beim Start: Tracking-Startzeiten verändert, vorheriger Datensatz fehlt im aktuellen Bestand.** Frische Vollsicherung und Vorher-/Nachher-Einzelbelege privat erhalten. Keine Statistikreparatur, Rücksetzung, Remigration, produktiven Tests oder weiteren Neustarts; C-B01 separat offen, keine Kausalität behaupten, keine 07C.1/07C.3/07D-Arbeit. Benutzerin hat reguläres Tray-Beenden bestätigt; Prozessende (0) und unveränderte Launcher-Rohwerte/Dateien geprüft, ruhende Statistikbelege privat gesichert. Kein Neustart oder zwangsweises Beenden. Weitere persönliche Kurzabnahme nicht fingieren, C-H01 noch nicht endgültig schließen. Bericht: docs/QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md.

> Neueste ausdrückliche produktive Übergangsfreigabe 07C.2C, 07.12.2026: Metadatenübergang und kontrollierte Freigabe nachgewiesen entbehrlicher Altbelege sind genehmigt. Frische ruhende Vollsicherung unabhängig verifiziert; profil-/bestands-/buildgebundener Einmalbeleg ist jetzt aktiv und gültig. **Haltepunkt: Benutzerin startet selbst über VS F5/Ctrl+F5 und entscheidet im nicht vorangekreuzten Dialog. Agent startet/beendet keine produktive Instanz und bestätigt nichts automatisch.** Noch keine neue Schutzbasis/Altbeleglöschung; technische Prüfung und persönliche Abnahme erst nach tatsächlichem Start/Zustimmung. Vorherige Vorbereitungsverbote unten sind historische Stände, durch diese Freigabe ausschließlich im benannten Umfang aufgehoben. Neue 07C.2C-Änderungen uncommittet/unstaged; C-B01 separat offen, C-H01 noch nicht endgültig geschlossen; keine 07C.1/07C.3/07D-Arbeit. Aktueller Bericht: docs/QUICKLAUNCHER_20_PHASE_07C2C_REPORT.md.

> Verbindlicher Folgeauftrag 07C.2C, 07.12.2026: 07C.2B persönlich 9/9 einschließlich nativer Drag&Drop-Praxis und vier alter 07C-Punkte abgenommen. Automatisierter OLE-Timeout bleibt fehlgeschlagen, als Testeinschränkung akzeptiert; keine weitere OLE-Suche. Abrupter VM-Neustart bleibt fehlender Nachweis, ist kein verpflichtendes Release-Kriterium mehr. Bestehende Tests/Assertions und Prozessabbruch-/Integritäts-/Persistenz-/Recovery-Nachweise erhalten. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten. Autorisiert sind Sicherung des abgenommenen Stands und Vorbereitung des regulären einmaligen Produktivübergangs, **keine reale Umstellung oder Altbeleglöschung**. C-H01 noch nicht endgültig schließen; C-B01 separat offen; 07C.3/07D gesperrt. Frühere offene persönliche Kriterien unten sind historische Vorabstände.

## Branch-Namen

Neue Branch-Namen enthalten keinen Bestandteil `codex`. Verwende nach Zweck:

- `feature/` für neue Funktionen.
- `fix/` für Fehlerbehebungen.
- `refactor/` für technische Überarbeitungen.
- `docs/` für Dokumentationsänderungen.
- `release/` für Release-Vorbereitungen.

Aktueller Entwicklungsbranch: `feature/quicklauncher-20-phase-07`.
Abgeschlossene Schnellstarter-Branches: `feature/quicklauncher-20-phase-00` und
`feature/quicklauncher-20-phase-01`. Der geerbte Ausgangsbranch heißt
`feature/marketing-widget-export`. Der Marketing-Export wurde geprüft und als benötigtes internes Werkzeug akzeptiert;
Produkt- und Marketing-Builds strikt trennen. Keine Historienbereinigung ohne Auftrag.
Historische Abschlussberichte behalten ihre damaligen Branch-Bezeichnungen.

## Schnellstarter 2.0 – aktueller verbindlicher Stand

Phasen 01–06 funktional persönlich vollständig abgenommen. Phase 06: 19/19,
Abschlusscommit 388b997; aktuelle Entwicklung feature/quicklauncher-20-phase-07.
Frühere Abnahmehalte und Sperren dokumentieren historische Stände; der explizite
Folgeauftrag autorisiert 07A R20 und 07B R21. Beide persönlich vollständig abgenommen: A 4/4, B 11/11. R20/R21 mit technischen
und persönlichen Nachweisen geschlossen. Phase 07A/B mit b2d8343 gesichert.
07C zur kritischen technischen Gesamtabnahme beauftragt; 07D und Veröffentlichung gesperrt. Kein Merge/Rebase/Push.

Historischer AB-Vertrag, ausschließlich Altbackend: R20: 4096 ist das aktive Segmentbudget, keine permanente Gesamtsperre. Vollständige
append-only Archivkette mit Vorgängerhash, Herkunft, Revision, Rücklesesicherung.
R21: Diagnose ohne normalen Writer; nur belegte explizite Recovery-Aktionen nach
Vorschau/Bestätigung. Rohwerte und Belege vor Writes geschützt sichern; nur exakt
alte/neue Transaktionen abschließen, niemals Patch wiederholen. Backup-Restore als
neuer überprüfter Checkpoint; Wiederaufnahme mit demselben eingefrorenen Ziel.
Unklare/fremde/widersprüchliche Zustände bleiben gesperrt. Schema 2 unverändert.
Gesunder F5/Strg+F5/Debug/Release-Start ohne Aktivierungsdatei oder Zusatzdialog.
Kein produktiver Testmodus/Profil-Override; synthetischer Harness nur im Testprojekt.

Agent startet/beendet keine produktive Instanz. Nur isolierte CRUD-/Recovery-/
Crash-Tests. Vor persönlicher F5-Abnahme realen aktuellen Bestand lesend prüfen,
neue ruhende Vollsicherung unabhängig verifizieren. Private Daten, Einzelbelege,
Aktivierungen und Sicherungen bleiben außerhalb Git. Keine produktive Recovery,
Remigration, Rücksetzung, Ressourcenbereinigung, Installation, Versionsanhebung
oder Autostartänderung. Alte separate Stände und installierte 2.7.0 erhalten.
Statistikbefund separat offen. R20/R21 sind nach vollständigem technischen und persönlichem Nachweis geschlossen;
die technische Gesamtbewertung und öffentliche Freigabe bleiben davon getrennt.
Keine persönliche Prüfung nicht vorhandener Monitor-/DPI-Konfigurationen behaupten.

Bericht: docs/QUICKLAUNCHER_20_PHASE_07AB_REPORT.md.
Persönliche Prüfung: docs/QUICKLAUNCHER_20_PHASE_07AB_MANUAL_ACCEPTANCE.md.
Entscheidungen: docs/QUICKLAUNCHER_20_RECOVERY_STATE_MATRIX.md.

## Phase 07C – Grenzen

Gesamten Stand seit Phase 00 kritisch prüfen, Anforderungen D01–D12/R01–R21
mit technischen/persönlichen Nachweisen verknüpfen. Migration/Recovery nur isoliert.
Native UI/Fokus/OLE-Prüfungen sequenziell. Keine externen API-/Preis-/Nachrichten-/
Geräteaktionen. Performance und Langlauf reproduzierbar messen. Eng begrenzte
Launcher-Fehler dürfen mit Regressionstest behoben werden; keine pauschalen Umbauten.
Grundlegende Architektur-/Produktänderungen oder Fehler außerhalb des freigegebenen
Umfangs erfordern gesonderte Freigabe. Statistikbefund offen und auf Release-Relevanz
bewerten; keine realen Daten reparieren. Git-Abstammung und 07D-Merge-/Push-Plan
dokumentieren, keine tatsächliche Integration. 07C uncommittet/unstaged lassen.
Vor Übergabe aktueller Bestand nur lesend, frische ruhende Vollsicherung unabhängig
verifizieren. Keine produktiven Starts/Stops, Installation, Versionsänderung oder
Autostartänderung. 07D-Git-Abschluss einschließlich master/Remote-Prüfung, relevanter
Marketing-Abstammung, späterem Merge, Release-Commit und ausdrücklich freigegebenem
Push/Tag/Remote-Verifikation ist verpflichtend; Veröffentlichung/Website separat.

## Phase 07C – Ergebnis und Haltepunkt

Technische Gesamtabnahme: NO-GO für 07D. Statistikursache weiterhin ungeklärt;
Archiv-/Checkpoint-Skalierung benötigt gesonderte Architekturentscheidung.
R20/R21 bleiben persönlich und technisch abgenommen; Gesamtfreigabe getrennt.
Historische 07C-Korrekturen/Nachweise jetzt in 44be920 gesichert; persönliche
Nachprüfung offen. Bericht und Befunde:
docs/QUICKLAUNCHER_20_PHASE_07C_REPORT.md und
docs/QUICKLAUNCHER_20_RELEASE_READINESS.md.
Alle Testharness-Ausgaben/Logs in eigene isolierte Verzeichnisse; native HKCU-
Settings-Tests nur mit prozesslokaler Registry-Isolation. Kein echtes Clipboard
oder produktive Medien-/Geräteszenarien als vermeintlich isolierten Test verwenden.
Frische ruhende Vollsicherung unabhängig verifiziert; keine produktive Instanz
gestartet/beendet. Keine eigenständige Fortsetzung zu 07D.

## Phase 07C.2B – freigegebene isolierte Umsetzung

Variante B und R20-N1 bis N3/R21-N1 bis N3 ausdrücklich freigegeben. Dauerhafte
Vollhistorie wird durch begrenztes Journal, zwei unabhängige Checkpoints und
profilgebundene rollierende Backups ersetzt. D01–D12/Schema 2 unverändert.
07C-Korrekturen in 44be920, Analyse in b687486 gesichert; persönliche vier
07C-Nachprüfungen weiterhin offen. Neue Umsetzung uncommittet/unstaged lassen.
Keine produktive Umstellung, Beleg-/Ressourcenfreigabe oder Änderung realer
Daten. Altprofile im regulären Start bis separater produktiver Übergangsfreigabe
auf bisherigem sicheren Pfad belassen. Nur synthetische Profile umstellen.
C-B01 bleibt offen, C-H01 erst nach vollständigem Nachweis schließen.
07C.3/07D gesperrt; kein Merge/Rebase/Push/Installation/Versions-/Autostartwechsel.

07C.2B-Detailvertrag: docs/QUICKLAUNCHER_20_RECOVERY_CHECKPOINT_STATE_MATRIX.md.
Bericht: docs/QUICKLAUNCHER_20_PHASE_07C2B_REPORT.md. Neue R20-N-/R21-N-Abnahme
separat offen; historische AB-Abnahme nicht als neuen Architekturbeweis ausgeben.
Datei-/Registry-/Log-/Ausgabewege sämtlicher Testgruppen vorher isolieren; native
UI/Fokus/OLE-Gruppen weiter sequenziell. Keine reale App durch Agent starten/stoppen.

## Phase 07C.2C – vorbereiteter, nicht aktivierter Produktivübergang

07C.2B persönlich 9/9 abgenommen und mit allen 45 Dateien als **a940e5b** gesichert. Vier frühere persönliche 07C-Punkte abgeschlossen. OLE-Automation bleibt fehlgeschlagen, nun akzeptierte Testeinschränkung; VM-Neustart bleibt fehlender, nicht mehr verpflichtender Nachweis. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten.

Der vorbereitete reguläre F5-/Ctrl+F5-/Debug-/Release-Pfad bietet den einmaligen Übergang ausschließlich bei separater profil-, bestands-, sicherungs- und buildgebundener Einmalfreigabe sowie ausdrücklicher Dialogzustimmung an. Private Entwürfe unaktiviert/offline, **keine Datei im aktiven Startpfad**. Keine reale Umstellung oder Altbelegfreigabe durch Vorbereitung oder nächsten normalen F5-Start. Zustimmung wird im eingefrorenen Publishintent und anschließend dauerhaft mit Hash in beiden Heads gebunden; Routinebetrieb danach ohne Zusatzargumente oder separate Kandidaten. Aktuelle Lockerung betrifft ausschließlich autorisierte technische Vorbereitung, kein Start/Stop produktiver Instanzen durch Agenten.

Neue 07C.2C-Implementierungs-/Test-/Dokumentationsänderungen separat uncommittet/unstaged zur Review. Konkrete Bestands-, Backup-, Ablauf-, Unterbrechungs-, Downgrade- und Performancebewertung: [Vorbereitungsbericht](docs/QUICKLAUNCHER_20_PHASE_07C2C_PREPARATION_REPORT.md), [spätere persönliche Kurzabnahme](docs/QUICKLAUNCHER_20_PHASE_07C2C_MANUAL_ACCEPTANCE.md). C-H01 nicht endgültig geschlossen, C-B01 separat offen; 07C.3/07D gesperrt. Auf ausdrückliche produktive Übergangsfreigabe warten. Keine Installation/Versions-/Autostartänderung, Ressourcenbereinigung, Merge/Rebase/Push. Späterer vollständiger freigegebener Git-Abschluss bleibt verpflichtend.
