# Schnellstarter 2.0 – Recovery-Zustands- und Entscheidungsmatrix

> Verbindlicher Folgeauftrag 07C.2C, 07.12.2026: 07C.2B persönlich 9/9 einschließlich nativer Drag&Drop-Praxis und vier alter 07C-Punkte abgenommen. Automatisierter OLE-Timeout bleibt fehlgeschlagen, als Testeinschränkung akzeptiert; keine weitere OLE-Suche. Abrupter VM-Neustart bleibt fehlender Nachweis, ist kein verpflichtendes Release-Kriterium mehr. Bestehende Tests/Assertions und Prozessabbruch-/Integritäts-/Persistenz-/Recovery-Nachweise erhalten. Keine vollständige automatisierte Gesamtabnahme oder physische Stromausfallsicherheit behaupten. Autorisiert sind Sicherung des abgenommenen Stands und Vorbereitung des regulären einmaligen Produktivübergangs, **keine reale Umstellung oder Altbeleglöschung**. C-H01 noch nicht endgültig schließen; C-B01 separat offen; 07C.3/07D gesperrt. Frühere offene persönliche Kriterien unten sind historische Vorabstände.

> 07.12.2026: Für den freigegebenen neuen Pfad gilt die [Checkpoint-Zustandsmatrix](QUICKLAUNCHER_20_RECOVERY_CHECKPOINT_STATE_MATRIX.md). Die nachstehenden Archiv-/Vorgängerkettenregeln beschreiben weiterhin verbindlich den **Altleser und Übergang**, keine dauerhafte Vollhistorienpflicht eines erfolgreich umgestellten Profils. Historische R20/R21-Abnahme unverändert; neue Verträge separat nachweisen. Keine produktive Umstellung freigegeben.


## Vertragsbasis und Bestandsaufnahme

R20 verlangt seit Phase 02C ausdrücklich sichere Kompaktierung/Archivierung/Checkpoint-Fortführung jenseits von 4096 Transaktionen. R21 verlangt gewöhnliche Recovery-Fälle ohne Codex, Registry- oder Journalmanipulation. Grundlage: REQUIREMENTS R20/R21 und D01/D02/D08/D11/D12, ARCHITECTURE Abschnitte 3/4/9, PHASE_02C_REPORT (Format-2, Retention, Crashgrenzen), PHASE_05_0_REPORT (regulärer/native Start), Repository, Journal, BackupStore/MigrationArchive, ProductionApproval, NativeProfile und RegularStartup.

Bisher: ein zentraler Writer/Store-Mutex; ein Gesamtdokument mit eigenständigem Readback. Format-2 bindet SID, Profil, Root, Store, Legacy-Hash, Migrationsanker und ContextHash. Native Herkunft bindet exakt das persistierte Anfangsdokument an dasselbe Profil. Backups prüfen Rohbytes, Manifest und Ressourcen, erhalten geschützte/unklare Pakete und beschränken normale Retention. Intent und Abschluss sind append-only, enthalten keine privaten Startziele; offene/fehlende/widersprüchliche Belege sperren. Historische Backupzeugen dürfen durch reguläre Retention entfallen, für den aktuellen terminalen Zustand muss ein erhaltener Zeuge vorhanden sein. Ressourcen-Leases halten bestätigte/unklare Zustände; produktive Bereinigung bleibt aus.

Die bisherige 4096-Grenze ist eine aktive Journalgrenze, keine Widgetgrenze. Journalrevisionen oder syntaktisch gültiges JSON allein autorisieren keinen Bestand. Hashes sind keine Signaturen gegen zusammenhängende Manipulation mit denselben Benutzerrechten. Keine Garantie physischer Stromausfall-Dauerhaftigkeit.

## Entscheidungen vor Implementierung

- R20: abgeschlossene aktive Segmente vollständig und unverändert archivieren, mit versiegelter Dateiliste, Bindung, terminalem Zustand und Vorgängerhash. Vor jeder schreibenden Fortführung geschützte Rücklesesicherung. Unterbrochene Versiegelung/Veröffentlichung nur bei exakt verifizierbarem Zustand fortsetzen; beschädigte Teile bleiben gesperrt. Kein Löschen der Journalhistorie.
- R21: Diagnose arbeitet ohne normalen Aggregat-/Schreibkontext. Jede schreibende Aktion braucht primären Instanzbesitz, exklusiven Store, erneute Belegprüfung, geschützte Rohdaten-/Belegsicherung und ausdrückliche Bestätigung.
- Offene normale Transaktionen mit exaktem altem/neuem Bestand: ausschließlich vorhandenen Intent abschließen, niemals Strukturpatch wiederholen.
- Expliziter Backup-Restore: neuer belegter Recovery-Checkpoint mit eingefrorenem Ziel, monotoner Revision oberhalb der nachgewiesenen Historie und vollständiger Ressourcenprüfung; ursprüngliche offene Belege bleiben unverändert erhalten. Ein Recovery-Checkpoint ist eine neue ausdrückliche Entscheidung und kein nachträglich erfundener historischer Abschluss.
- Recovery selbst: persistierter Aktionsintent, eingefrorenes Ziel, bestätigter Readback, Aktionsabschluss und gegebenenfalls Checkpoint. Nach erneutem Abbruch entweder dasselbe eingefrorene Ziel einmalig fertigstellen oder bei bereits geschriebenem Ziel nur Abschluss/Checkpoint ergänzen. Unbekannter anderer Ausgang bleibt gesperrt.
- Native/Legacy-Erstinitialisierung nur aus vorhandenem profilgebundenem Ursprung beziehungsweise geschütztem exaktem Migrationsplan, niemals neu analysieren/IDs erfinden oder automatisch remigrieren. Ohne ausreichenden Beleg keine Schreiboption.

## Matrix

| Zustand | Erforderlicher Nachweis | Zulässige Aktion | Grenze / Abbruch |
|---|---|---|---|
| Gesund, unter Budget | Herkunft, Journal, Backupzeugen, Bindung gültig | Normalstart ohne Assistent/Neuspeicherung | Kein zusätzlicher Bestätigungsdialog |
| Gesund, aktives Segment voll | Sämtliche Intents abgeschlossen, terminaler Hash/Revision, vollständiges Segment und Herkunft gültig | Geschützt sichern, versiegeln, unverändert archivieren, neues Segment | Keine Löschung, keine Wiederholung von Strukturänderungen |
| Versiegeltes aktives Segment vor Rename | Exakte versiegelte Dateien, Vorgängerhash, Sicherung und terminaler Stand | Idempotente Veröffentlichung des vorhandenen Segments | Kein Überschreiben einer abweichenden Zieldatei |
| Segment bereits archiviert, aktiver Ordner fehlt | Gültige vollständige Archivkette bestätigt aktuellen Stand | Neues aktives Segment beim nächsten regulären Commit | Keine Dokument-Neuschreibung |
| Ein offener Intent, alter Bestand exakt | Bindung, alter Hash/Revision, passender gesicherter alter Bestand, alle übrigen Belege und Ressourcen | Nach Bestätigung `OldConfirmed` für vorhandenen Intent | Keine erneute Anwendung der Mutation |
| Ein offener Intent, neuer Bestand exakt | Bindung, neuer Hash/Revision, alter Backupzeuge, Herkunft und Ressourcen | Nach Bestätigung `NewConfirmed` für vorhandenen Intent | Keine erneute Anwendung der Mutation |
| Backup angelegt, Intent fehlt | Aktueller Stand anderweitig nachgewiesen, identische überprüfte V2-Sicherung | Expliziter Restore mit neuer Recovery-Entscheidung | Keinen historischen Intent erfinden |
| Aktuelles Dokument fehlt/beschädigt, Journal und Herkunft nachweisbar | Profilgebundener Ursprung, widerspruchsfreie Metadaten, geprüfte passende V2-Sicherung | Expliziter Backup-Restore; Unterschiede gegebenenfalls unbekannt | Möglicher Verlust späterer Änderungen ausdrücklich anzeigen |
| Alter/neuer Hash passt nicht zu offenem Intent | Herkunft und Journal unabhängig prüfen | Nur verifizierter expliziter Restore, sofern gesamte Historie sicher begrenzbar | Niemals als Fortführung bestätigen |
| Mehrere widersprüchliche offene Übergänge | Keine eindeutige Beziehung | Diagnose, erneute Prüfung, datensparsamer Export, Beenden | Keine automatische Auswahl |
| Beschädigte/halbe Journalbelege, unbekannte Dateien | Vollständige Beweiskette nicht nachweisbar | Diagnose/Export/Beenden | Keine nachträgliche Belegerfindung oder Löschung |
| Fremde Bindung oder geänderte Legacy-Quelle | Profil-/Root-/Store-/Herkunftsbeziehung falsch | Diagnose/Export/Beenden | Keine neue Bindung zur Umgehung erzeugen |
| Fehlender/kaputter geschützter Migrationsursprung | Herkunft nicht nachweisbar | Diagnose/Export/Beenden | Normale V2-Backups ersetzen keine fehlende Herkunft |
| Fehlender/kaputter aktueller Backupzeuge | Sonstige Belege bleiben prüfbar | Nur gesondert nachgewiesene Restore-Optionen; sonst Diagnose | Kein Hash allein als Zeuge |
| Fehlende/kaputte Sicherung | Paket-/Manifest-/Ressourcenprüfung fehlgeschlagen | Paket nicht als wiederherstellbar anbieten | Geschütztes Legacy-Original kein normaler V2-Restorepunkt |
| Fehlende verwaltete Ressourcen | Existenz und Hash nicht vollständig | Fortführung nicht zusichern; nur vollständiges überprüftes Paket wiederherstellen | Externe Dateien/Programme werden nicht erfunden |
| Native Initialisierung: Ursprung gültig, Dokument fehlt | Profilgebundener ursprünglicher Intent, exaktes leeres Anfangsdokument, keine widersprüchlichen späteren Belege | Explizit vorhandenes Anfangsdokument fertigstellen | Keine neue ID/Initialisierung erfinden |
| Native Initialisierung: Dokument exakt, Abschluss fehlt | Exakter Ursprung und Anfangshash, unveränderte Legacy-Abwesenheit | Vorhandenen Ursprung nach geschützter Sicherung abschließen | Anderer Anfangsbestand bleibt gesperrt |
| Native Herkunft fehlt/kaputt | Kein gültiger Ursprungsbeleg | Diagnose/Export/Beenden | Keine Rekonstruktion aus aktuellem JSON |
| Unterbrochene Legacy-Erstübernahme | Geschützter vollständiger Plan, exakte unveränderte Quelle/Ressourcen, bereits festgelegte IDs | Nur vorhandenen Plan ausdrücklich fertigstellen, soweit eindeutig | Keine automatische Remigration/Neuanalyse |
| Unterbrochene Recovery, alter Stand exakt | Aktionsintent, geschützte Sicherung und eingefrorenes Ziel unverändert | Nach erneuter Bestätigung dasselbe Ziel fertigstellen | Keine neue Revision/Kopie pro Versuch |
| Unterbrochene Recovery, Ziel schon exakt geschrieben | Aktionsintent/Ziel, Ressourcen, Herkunft unverändert | Nur Abschluss und Checkpoint ergänzen | Kein zweiter Dokument-Write nötig |
| Recovery abgeschlossen, Checkpoint fehlt | Bestätigter Readback/Aktionsabschluss und exaktes Ziel | Vorhandenen Checkpoint idempotent veröffentlichen | Keine normale Freigabe vor vollständigem Nachweis |
| Recovery-Ausgang passt weder zu Quelle noch Ziel | Widerspruch | Geschützt bleiben, Diagnose/Export/Beenden | Kein weiterer unkontrollierter Write |

Alle Optionen werden unmittelbar vor Ausführung erneut geprüft. Auswahl, Vorschau, Export und Abbrechen erzeugen keine Launcher-Datenänderung. Während kritischer Schreibabschnitte ist Abbrechen gesperrt. Erfolg erst nach vollständiger erneuter Start-/Herkunfts-/Recovery-Prüfung. Phase 07C/D und die öffentliche Release-Freigabe bleiben offen; Statistikbefund unverändert.
