# Phase 04 – externe Drops in der Multistarter-Auftragsliste

Stand: 06.12.2026. Auf Benutzerwunsch isoliert ergänzt; **nicht im laufenden produktiven Kandidaten `4328dc1` enthalten**. Branch `feature/quicklauncher-20-phase-04`, Änderungen uncommittet und unstaged. Keine produktive Aktivierung oder Änderung realer Schnellstarter.

Programme und Verknüpfungen aus Explorer/Desktop können in die Auftragsliste gezogen werden, mehrere Dateien zugleich. Dateien und Dateisystemordner werden ebenfalls als passende Zieltypen übernommen; HTTP-/HTTPS-Adressen als URL-Text. Einfügen an der Drop-Position, Namen aus den Quellen, neue Job-IDs, zunächst keine Wartezeit und kein Skip. Der deutsche/englische Hinweis macht die Drop-Möglichkeit sichtbar.

Externe Drops kopieren lediglich Zielverweise in den Editorentwurf; Quelldateien bleiben unverändert und werden nicht gestartet. Move-only-Angebote und fremde interne Job-Payloads werden abgewiesen. Die gesamte Dateigruppe wird vor Änderung validiert; bei ungültigem Ziel keine Teilübernahme. Keine Interpretation beliebiger Texte als Kommandozeile. Bestehendes internes Umsortieren bleibt erhalten.

Erst „Speichern“ übernimmt den Entwurf über die bestehende zentrale Multistarteroperation. „Abbrechen“ verwirft ihn. Der vorhandene Writer importiert `.lnk`-Rohbytes und erhält eingebettete Einstellungen. Keine neue Persistenz-, Import- oder Ausführungsimplementierung; Schema 2 unverändert. Unterstützt sind Dateipfade und URL-Text; virtuelle Shell-Objekte ohne Dateipfad sind nicht Teil dieser Ergänzung.

**693 Prüfungen erfolgreich:** Phase 04 276 (davon 68 neue Drop-Prüfungen), Phase 03F 275, Usability 112, Shared UI 30. Tatsächliche isolierte WinForms-DragEnter/DragOver/DragDrop-Ereignisse mit synthetischen Zielen in Deutsch/Englisch und hell/dunkel; Mehrfachdrop, Position, Quellen, IDs, alle fünf Zieltypen, Fehleratomarität, wiederholter Drop, Save/Cancel und Shortcut-Persistenz geprüft. Keine echten Benutzerprogramme gestartet. Release-Build der Anwendung und des Testprojekts: **0 Warnungen, 0 Fehler**. Diff-Whitespace-Prüfung erfolgreich. Historische Testvorschauen unverändert wiederhergestellt.

[Synthetische Vorschau nach mehreren Drops](validation/quicklauncher-04-drop/01-imported-jobs-dark.png).

Der bisherige produktive Kandidat wurde vom Agenten weder beendet noch ausgetauscht. Keine reale Statistikänderung zur Fehlerkorrektur, keine Migration, Installation, Versionsanhebung oder Autostartänderung. Der bekannte Statistikbefund bleibt offen; R20/R21 unverändert. Dies ist ein externer Import in den Jobeditor, **keine Implementierung des für Phase 06 geplanten Widget-Drag-/Copy-Vertrags**. Phase 05/06 weiterhin gesperrt. Kein Commit, Merge, Rebase oder Push; Bereitstellung des Zusatzes erst nach gesondertem kontrolliertem Wechsel.
## Ergänzende Lokalisierungskorrektur

Der anschließend gemeldete Debug-Startfehler entstand durch jeweils 85 fehlende Schnellstarter-Schlüssel in Französisch, Spanisch und Japanisch (insgesamt 255); Deutsch/Englisch waren vollständig. Alle fehlenden Texte einschließlich Formatplatzhaltern wurden in den jeweiligen Sprachdateien übersetzt, einschließlich des neuen Drop-Hinweises. Die vorhandene Startprüfung in `Localization.cs` bleibt unverändert aktiv.

Neue fokussierte Prüfgruppe `--localization-checks`, zusätzlich im vollständigen Standardlauf registriert: lädt alle fünf echten kompilierten Sprachressourcen und führt exakt dieselbe private Ressourcen-/Platzhalterprüfung wie der Debug-Start aus, ohne das reale Profil oder die UI zu initialisieren. Formatierte Löschbestätigungen und Multistarter-Ergebniszahlen in allen fünf Sprachen zusätzlich geprüft. **Je 12 Prüfungen in Debug und Release erfolgreich; beide Builds 0 Warnungen / 0 Fehler.** Keine produktive Aktivierung oder eigenständiger Neustart. Die laufende/pausierte Debug-Sitzung muss vom Benutzer beendet und neu gestartet werden, um die neu gebauten Ressourcen zu laden. Änderungen einschließlich Drop-Ergänzung bleiben uncommittet und unstaged.

Aktueller Folgestand: Auf ausdrücklichen Benutzerwunsch separater Kandidat mit diesen Zusätzen kontrolliert gestartet; siehe [Zusatz-Kandidatenwechsel](QUICKLAUNCHER_20_PHASE_04_EDITOR_DROP_ACTIVATION_REPORT.md). Quelländerungen bleiben uncommittet/unstaged. Die vorherigen Angaben zur noch ausstehenden Bereitstellung sind historischer Umsetzungsstand.
## Neuer Standard für „Bereits laufendes Programm überspringen“

Auf weiteren Benutzerwunsch ist die Option bei neu angelegten Startaufträgen standardmäßig angehakt, sowohl beim manuellen Hinzufügen als auch beim Datei-/Startmenü-Drop. Beim Bearbeiten bleibt der ausdrücklich gespeicherte Wert erhalten, insbesondere auch ein deaktivierter Wert. Die Checkbox ist für direkte Programme und Shell-Verknüpfungen bedienbar; das Arbeitsverzeichnis bleibt ausschließlich direkten Programmen vorbehalten. Keine Änderung des Modell-/Deserialisierungsdefaults, keine Migration oder rückwirkende Änderung bestehender Daten.

Die Prozessprüfung bleibt unverändert: nur ein bewiesener Running-Zustand überspringt einen direkten Programmstart. Shell-Verknüpfungen werden weiterhin nicht unzuverlässig auf einen laufenden Prozess abgebildet; Unknown startet normal. Ein gesetztes Häkchen ist kein Nachweis eines laufenden Prozesses.

332 Phase-04-Prüfungen erfolgreich (20 zusätzliche Prüfungen zum manuellen Standard und dem Erhalt vorhandener true/false-Werte in Deutsch/Englisch und hell/dunkel; Drop-Standard entsprechend neuer Anforderung geprüft). Release-Build von Anwendung/Testprojekt: 0 Warnungen / 0 Fehler. Diese jüngste Standardänderung ist noch nicht im zuletzt geöffneten Startmenü-Kandidaten enthalten; keine produktive Aktivierung. Änderungen weiterhin uncommittet/unstaged.
