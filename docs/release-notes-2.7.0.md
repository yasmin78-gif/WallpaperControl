# WallpaperControl v2.7.0 — Desktop Pinned Notes

Leave a message on the shared desktop with a butter-yellow paper note, readable handwriting and a colored pushpin. This release adds **Pinned notes** to WallpaperControl for Windows. The Android Remote app remains **1.1.7**; its previously accepted APK is included unchanged.

## What's new

- **Multiple independent notes:** pin several local messages at once. Each note has its own saved position and can be moved, edited and removed independently.
- **Write directly from the desktop:** enable the message widget under **Widgets → Pinned note → Show message widget on the desktop** and click **Leave a message …**. The writing dialog follows the selected Minimal, Clean or Glow widget style and the app's light/dark theme.
- **Readable messages:** handwriting wraps automatically and adjusts from 44 down to a readable 22 logical pixels. Enter pins the message; Shift+Enter inserts a line break. Oversized messages are reported before saving.
- **Paper and pushpins:** butter-yellow textured paper, a curled corner, soft shadow and separate dimensional pushpins. New notes receive a random red, blue, green, purple, orange or teal pin. Colors are not user-selectable and remain assigned when editing, moving or restarting.
- **Simple interaction:** double-click the paper to edit its message. Hover over the pin for “Take down note”, then click to pull it out and let the sheet glide down.
- **Display-aware capacity:** the limit follows all connected monitors' working areas and Windows scaling, and the message widget shows the current count. For example, a 1920 × 1040 working area allows 12 notes at 100% scaling or 4 at 150%. Existing notes are retained if available screen space decreases.
- **Persistent local messages:** notes, positions and colors survive restarts. Removed notes remain removed; saving or discarding unrelated widget settings does not overwrite messages.

## Downloads and updates

- **Windows x64:** `WallpaperControl-2.7.0-Setup-x64.exe` — self-contained installer for Windows 10 version 1809 or newer. No separate .NET installation is required. Application/file version: **2.7.0 / 2.7.0.0**.
- **Android ARM64:** `WallpaperControl.Remote-1.1.7.apk` — the same accepted Android 12+ APK from v2.6.1, with its original signing identity and update path. An Android update is not required for desktop pinned notes. When reinstalling/updating, do not uninstall first if you want to retain the pairing.
- **Integrity:** individual `.sha256` files and a combined `SHA256SUMS.txt` cover both binaries.

Exit WallpaperControl from the tray before updating the Windows installation. The existing installer identity, settings and local data remain in place. The first release's single-note data is migrated when present; notes without saved pin colors keep their red pin.

## Validation

Release validation passed: **6,317 desktop regression checks, 109 dedicated pinned-note checks, 102 Remote checks and 84 isolated installer checks**. The installer checks verify payload hashes, the executable version, shortcuts, autostart migration and uninstall behavior. Real mixed-DPI monitor changes and manual positioning on individual wallpapers remain useful manual follow-up checks; rendering at higher DPI is covered by the existing widget checks.

## Deutsch

Neu sind mehrere unabhängige **Pinnzettel** auf dem Desktop. Ein dauerhaftes Nachrichten-Widget öffnet den Schreibdialog ohne Hauptfenster. Nachrichten werden automatisch umgebrochen und passend verkleinert; Zettel und zufällige Pin-Farben bleiben nach Neustarts erhalten. Die mögliche Anzahl richtet sich nach Bildschirmfläche und Windows-Skalierung. Doppelklick auf das Papier bearbeitet einen Zettel, ein Klick auf den Pin nimmt ihn ab. Android Remote bleibt unverändert bei **1.1.7**.

## Français

Cette version ajoute plusieurs **petits mots** indépendants sur le bureau, un widget pour écrire sans ouvrir la fenêtre principale et un dialogue adapté au style choisi. Le texte s'ajuste automatiquement ; messages, positions et couleurs aléatoires des punaises restent enregistrés après redémarrage. La capacité dépend des écrans et de la mise à l'échelle Windows. Android Remote reste en version **1.1.7**.

## Español

Esta versión añade varias **notas fijadas** independientes en el escritorio, un widget para escribir sin abrir la ventana principal y un diálogo acorde al estilo elegido. El texto se adapta automáticamente; los mensajes, las posiciones y los colores aleatorios se conservan tras reiniciar. La capacidad depende de las pantallas y de la escala de Windows. Android Remote sigue en **1.1.7**.

## 日本語

複数の独立した**伝言メモ**と、メイン画面を開かずに入力できるデスクトップウィジェットを追加しました。選択したスタイルに合わせた入力画面で、文字は自動的に調整されます。メッセージ、位置、ランダムに選ばれるピンの色は再起動後も保持され、枚数の上限は画面領域と Windows の拡大率から計算されます。Android Remote は **1.1.7** のままです。

[Desktop note screenshots and technical acceptance](https://github.com/yasmin78-gif/WallpaperControl/blob/v2.7.0/docs/pinned-note-acceptance.md) · [Android setup guide (German)](https://github.com/yasmin78-gif/WallpaperControl/blob/v2.7.0/docs/REMOTE_PRODUCTION_GUIDE.md) · [Source code](https://github.com/yasmin78-gif/WallpaperControl/tree/v2.7.0)
