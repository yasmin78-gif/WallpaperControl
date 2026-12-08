# 🖼️ Wallpaper Control

> **2.8.0 veröffentlicht / published:** [GitHub release](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0).


🌐 **Language:** [English](README.md) · [Deutsch](README.de.md) ·
[Français](README.fr.md) · [Español](README.es.md) ·
[日本語](README.ja.md)

**Wallpaper Control** is a lightweight Windows utility for managing and
displaying desktop wallpaper slideshows with precise scheduling,
animated transitions, statistics, native desktop widgets and additional
quality-of-life controls.

It extends the standard Windows wallpaper experience with its own
clock-aligned slideshow engine, desktop-rendered transition effects and
optional desktop widgets, while integrating cleanly with the Windows
desktop and restoring native wallpaper handling when the application
exits.

**Current release: v2.8.0 · Android Remote app: v1.1.7**

[Windows x64 2.8.0](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/WallpaperControl-2.8.0-Setup-x64.exe) · [SHA-256](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/SHA256SUMS.txt) · [Manifest](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.0/RELEASE-MANIFEST.json) · [Release Notes EN/DE](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.0)



## ✨ New in 2.8.0 — Quick Launcher 2.0

- Create multiple independent launcher widgets with their own titles, positions, sizes and appearance. Hide a title or choose icons only / icons with names.
- Organize programs, Windows shortcuts, files, folders and HTTP/HTTPS websites in folders and subfolders. Mini launchers open as a connected navigation cascade.
- Create multistarters with ordered launch jobs, individual delays, optional executable arguments and working directories. Already-running programs are skipped by default for new jobs; unknown status still starts the target.
- Drag entries within a launcher, through its minis or between independent widgets: drag to move, **Ctrl+drag** to copy, **Esc** to cancel. Change Ctrl during the drag; folders and multistarters are copied in full.
- Turn a folder into an independent widget, or move a widget into another launcher as a folder.
- Existing launcher configurations are taken over through the built-in upgrade flow, with protected originals, backups and a recovery assistant. Review and confirm the migration when requested; uncertain data is protected instead of silently discarded.
- **Important fix:** statistics are loaded before startup consumers can save them. Existing statistics and tracking start dates are preserved; previously lost history is **not** reconstructed.

**Before upgrading:** exit from the tray and keep a complete backup of your profile. An older application cannot safely represent new folders, multistarters, widgets or recovery checkpoints; launching 2.7.0 is not a lossless downgrade. Restore a matching full backup only through a separately planned return procedure. Android Remote remains **1.1.7**; no Android update is required.

Version 2.8.0 is published and independently download-verified. [Prepared English/German release notes](docs/release-notes-2.8.0.md). The 2.7.0 links below are retained as historical release downloads.

## Previous release: 2.7.0

- **Pinned notes:** Leave multiple independent messages on butter-yellow paper with curled corners, handwriting and randomly assigned pin colors.
- **Write from the desktop:** Enable the message widget under **Widgets → Pinned note** and choose **Leave a message …**. The editor follows Minimal, Clean or Glow and the app theme.
- **Readable and persistent:** Text wraps and automatically shrinks to a readable minimum. Enter pins; Shift+Enter adds a line break. Messages, positions and colors survive restarts.
- **Independent control:** Move each note, double-click the paper to edit or click its pin to take it down. The maximum number of notes follows the connected monitors’ working areas and Windows scaling; existing notes remain when screen space decreases.
- Android Remote remains **1.1.7**; the unchanged, previously accepted APK is included.

**2.7.0 validation:** 6,317 desktop regression checks, 109 pinned-note checks, 102 Remote checks and 84 isolated installer checks passed.

[Windows x64 installer](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl-2.7.0-Setup-x64.exe) · [Android APK 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [SHA-256 checksums](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/SHA256SUMS.txt) · [Release notes](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.7.0)

**Android setup:** Android 12 or newer, ARM64; the app currently uses a German interface. Install the APK as an update without uninstalling. On the PC, open **Settings → General → WallpaperControl Remote**, enable the private network adapter, and pair using the QR code. Add either widget from the phone's widget picker. Background widget status can be delayed by Android and is timestamped; an unknown or stale tap only activates, never blindly toggles off. [Setup guide (German)](https://github.com/yasmin78-gif/WallpaperControl/blob/v2.7.0/docs/REMOTE_PRODUCTION_GUIDE.md).

## 📱 WallpaperControl Remote for Android

The integrated HTTPS server is disabled by default and requires explicit selection of a private physical network adapter. An optional narrowly scoped Windows firewall rule is available during setup. Pair via QR code, compare codes and confirm on the PC. Rename devices, change permissions or revoke access on the PC; disabling Visitor Mode requires a separate permission.

The dark card interface controls Visitor Mode, pause/resume, next image, interval, shuffle, display layout and configured video. There is no Previous Image button. Live state is synchronized with the PC and connected devices. Pairing survives restarts; automatic reconnection follows host restarts or Wi-Fi interruptions. Local PC discovery and manual address assistance, diagnostics and license information are included.

### Android Visitor Mode widgets

Choose Compact **1×1** or Switch **2×1** independently. One tap explicitly activates Visitor Mode even when the app process is stopped. Deactivation requires a fresh confirmed active state, permission and a safety confirmation in a separate dialog; permission and server state are checked again afterward. All widget instances update together and show loading, error, offline and stale states. Repeated taps cannot execute commands in parallel; failed offline commands are not replayed. Activation feedback says Visitor Mode is active and to tap again to deactivate. Moving the app to the background preserves status without extending its validity. The NSD listener crash on stopping discovery was fixed, and small layouts and timestamps were adapted to actual Pixel widget sizes.

### Security and release validation

HTTPS and WebSocket use TLS SPKI pinning and individual device authentication. Credentials are protected by Windows DPAPI and Android SecureStorage/Keystore. Request limits, timeouts and command deduplication are enforced; commands with uncertain execution are not automatically retried. The signed APK uses a persistent update key. The Windows installer and APK are published with individual and combined SHA-256 checksums.

Validation of the previous 2.6.1 release: **6,302 desktop regression tests, 102 remote checks, 15 Android packaging checks and 84 installer checks** passed. Physical Pixel tests covered cold start, both widgets' status feedback and the full activation/deactivation flow. All five desktop README languages, setup guides and technical reports were updated.

## ✨ Features

-   🛡️ **Visitor Mode**
    -   Choose a separate visitor image, MP4 video, or media folder
    -   Control visitor-folder playback with pause/resume, interval, shuffle, pinning, and Next/Previous actions
    -   Keep the enabled Next Wallpaper widget available for visitor folders
    -   Use the existing layout and transition settings without changing the normal playback snapshot
    -   Keep rejecting images and normal wallpaper history unavailable in Visitor Mode
    -   Copy the current normal image to the visitor folder only when an existing folder source is configured; retain originals and use numbered names on collisions
    -   Keep normal wallpaper changes and scheduling from replacing visitor media
    -   Retain the active mode across application restarts
    -   Restore the previous normal playback state when the mode is switched off, where available
    -   Keep the last safe image or a video still as native Windows wallpaper on exit
    -   Save video checkpoints every 15 seconds; a forced exit retains the last successful safe snapshot
    -   Use a configurable hotkey and a styled desktop toggle widget
    -   Hide the widget title for a compact toggle-only layout

-   🖼️ **Wallpaper slideshow control**
    -   Select your wallpaper folder
    -   Change the slideshow interval
    -   Enable or disable shuffle
    -   Switch to the next wallpaper instantly
    -   Highlighted **Next Wallpaper** action for easier access
    -   Dedicated current-wallpaper section with quick actions and
        full-path tooltip
    -   Pause and resume the slideshow
    -   Automatic pause while fullscreen applications are active,
        including on additional monitors
    -   Manual slideshow pauses remain preserved independently
    -   Pin the current wallpaper
-   🎬 **Wallpaper transition effects**
    -   Smooth transitions rendered directly on the Windows desktop
    -   Wipe with selectable direction: Left, Right, Up, Down or Random
    -   Slide with selectable direction: Left, Right, Up, Down or Random
    -   Fade
    -   Zoom with In and Out variants
    -   Split
    -   Curtain
    -   Random mode selects a different effect for each wallpaper change
        and randomizes direction or zoom mode where applicable
    -   Configurable transition duration
    -   Desktop icons and desktop tools remain visible above the
        transition layer
-   🕐 **Native desktop widgets**
    -   Feeds widget for RSS/Atom articles, previews and per-feed notifications
    -   Now Playing widget for Windows media-session controls
    -   Clipboard widget with RAM-only text history and configurable local screenshot history
    -   ✉️ E-Mail Watcher for rule-based IMAP notifications, with optional local mail application opening
    -   Quick Launcher widget for applications, files, folders and URLs
    -   Clock widget with 5 selectable themes
    -   System monitoring widget
    -   Weather widget with optional 3-day forecast
    -   Calendar widget with iCalendar / ICS support
    -   Compact Wallpaper Info widget with current wallpaper statistics
    -   Notes & Reminders widget with local task management and daily, monthly, yearly and custom recurrence
    -   PriceWatch widget for game prices, target-price alerts and price history
    -   Package Tracking widget with Ship24 support, automatic refresh, status notifications, and local Amazon Logistics handling
    -   Twitch widget showing currently live followed channels, profile pictures, categories, viewer counts, stream duration, and optional live notifications
    -   Resizable and collapsible Web widget powered by Microsoft WebView2
    -   Optional Next Wallpaper button
    -   Widgets can be positioned independently anywhere on the desktop
    -   Independent position locking for each widget
    -   Widget positions and settings are remembered
    -   Live widget preview while changing settings
    -   Widgets remain part of the desktop and do not stay above normal application windows
-   🖥️ **Windows integration**
    -   Integrates with native Windows wallpaper APIs while providing
        its own slideshow timing and transition engine
    -   Custom clock-aligned slideshow timing for precise wallpaper
        changes
    -   Manual wallpaper changes do not reset the automatic slideshow
        schedule
    -   Supports different wallpaper display modes
    -   Detects external wallpaper changes
    -   Opens folders using your configured default file manager
    -   Optional automatic startup with Windows
    -   Restores native Windows wallpaper handling when Wallpaper
        Control exits
    -   Runs as a single instance per Windows user
    -   Starting Wallpaper Control again brings the existing window to
        the foreground
    -   Supports external wallpaper switching with the `--next`
        command-line argument
    -   `--next` commands are forwarded securely to the running instance
        for the current Windows user
    -   Exposes the enabled state of the native clock widget for
        external applications and scripts
-   📊 **Statistics dashboard**
    -   Persistent wallpaper statistics across application restarts
    -   Tracks views and when each wallpaper was last displayed
    -   Time-based statistics for Today, Yesterday, Last 7 Days and Last
        30 Days
    -   Top 10, Top 25 and complete statistics views
    -   Dashboard metrics for most viewed, least viewed and average
        views
    -   Distribution fairness metric
    -   Top 10 wallpaper chart
    -   Average wallpaper recurrence time
    -   Neglected wallpaper analysis
    -   Detects wallpapers that have never been displayed
    -   Search and sortable columns
    -   Wallpaper thumbnails and hover previews
    -   Set a wallpaper directly from the statistics window
    -   Open wallpapers or their folders from the context menu
    -   Remove individual entries or reset all statistics
    -   Automatic backup and recovery if the main statistics file cannot
        be loaded
    -   Damaged statistics files are preserved for possible recovery
-   🗑️ **Quick wallpaper rejection**
    -   Move unwanted wallpapers to an `Aussortiert` folder with one
        click
    -   Wallpaper rejection is temporarily disabled while a wallpaper
        transition is running
    -   The next wallpaper is fully displayed before the rejected
        wallpaper is moved
    -   Optional global rejection folder
    -   Optional subfolders for individual wallpaper collections
    -   Undo the last rejection
-   📜 **Wallpaper history**
    -   Keeps track of recently displayed wallpapers during the current
        session
    -   Open wallpapers directly in your default image viewer
    -   Hover previews for quick identification
-   ⌨️ **Global hotkeys**
    -   Next wallpaper
    -   Pause / Resume
    -   Show current wallpaper in your file manager
    -   Reject current wallpaper
    -   Hotkeys can be customized or disabled
    -   Detects duplicate hotkey assignments
    -   Warns when Windows cannot register a selected hotkey
    -   Hotkeys can be swapped between actions without conflicts from
        previous assignments
    -   Unchanged hotkeys remain registered when other shortcuts are
        modified
    -   Default Reject hotkey: `Ctrl+Alt+Shift+R`
-   🔔 **System tray support**
    -   Wallpaper Control can continue running in the notification area
    -   Double-click the tray icon to restore the window
    -   Optional **Close to Tray** behavior when clicking the window's X
        button
    -   Exit the application directly from the tray menu
-   🎨 **Interface & appearance**
    -   Permanent left-side main navigation with equal **Wallpaper** and
        **Widgets** areas, plus Settings and About
    -   Dedicated Widgets workspace; widget configuration is no longer
        mixed into general Settings
    -   Widget navigation sorted alphabetically by localized display
        name
    -   Shared widget live preview with **Save**, **Discard** and
        **Restore Defaults**
    -   Confirmation before leaving with unsaved widget changes; Discard
        also restores previewed positions and sizes
    -   Redesigned Wallpaper workspace with side-by-side **Slideshow**
        and **Display** groups
    -   Fixed 1260 × 800 logical-pixel main window; minimizing remains
        available while manual resizing and maximizing are disabled
    -   Redesigned Settings interface
    -   Main application redesigned to match the Settings interface
    -   Consistent modern appearance across the application
    -   System, Dark and Light theme selection
    -   System theme automatically follows the Windows app theme
    -   Adjustable window opacity
    -   Remembers window position
    -   Drag & drop support
    -   Reorganized settings interface
    -   Widget settings are alphabetically sorted by their localized
        names and start collapsed
    -   Settings always open on the **General** tab
    -   Refreshed main window with clearer grouping and improved visual
        hierarchy
    -   Dark dropdowns and improved readability for disabled controls
    -   Improved keyboard tab order and consistent spacing
    -   Separate appearance reset
    -   Localized interface

## 🎬 Video Wallpapers

Wallpaper Control 2.1.0 adds a dedicated mode for local MP4/H.264 video
wallpapers.

-   **libmpv with D3D11** is the Standard video engine and provides
    nearly seamless loops
-   **Media Foundation / MFPlay** remains available as a selectable
    Compatibility engine
-   Full-screen Fill rendering without distortion
-   Continuous looping with optional audio and adjustable volume
-   Manual pause and resume, plus automatic pause while fullscreen
    applications are active
-   Video is rendered behind desktop icons and Wallpaper Control widgets
    and supports **Show Desktop** / **Win+D**
-   Bounded recovery after loss of the desktop connection, including
    Explorer restarts
-   Selecting Image Slideshow or Video Wallpaper activates that mode
    immediately
-   Selecting a new video starts it immediately; the current video can
    also be restarted explicitly
-   The saved video mode is restored automatically when Wallpaper
    Control starts
-   If no valid video is configured, the safe image wallpaper remains
    active
-   The Standard runtime is strictly validated; if unavailable or
    damaged, Wallpaper Control visibly falls back to Compatibility
    without changing the preferred engine

The Standard engine uses the bundled minimal libmpv runtime. Its native
libraries are installed separately from the application's single-file
executable because they must remain available as native files at
runtime.

## 🎮 Fullscreen Pause

Wallpaper Control can automatically reduce background activity while a
fullscreen application is active.

-   Detects fullscreen applications on all connected monitors
-   Pauses automatic wallpaper changes and transition animations
-   Suspends regular desktop widget refreshes
-   Postpones automatic update checks
-   Uses faster stabilized fullscreen-exit detection and restores
    widgets to the desktop Z-order after resume
-   Brief Alt-Tab switches therefore do not immediately restart paused
    activity
-   A slideshow paused manually remains paused when fullscreen mode ends
-   Fullscreen detection is enabled by default and can be disabled in
    Settings

Clipboard capture and E-Mail Watcher monitoring continue during automatic fullscreen pauses. Clipboard recording can be paused separately, and mail notifications can be held until fullscreen activity ends.

## 🔄 Update Checks

Wallpaper Control can check GitHub Releases for newer versions without
taking control away from the user.

-   Manual update check available from Settings
-   Optional automatic check whenever Wallpaper Control starts
-   While the application remains running, automatic checks repeat every
    24 hours
-   Dedicated update dialogs show the installed and latest available
    versions
-   The release page can be opened directly when a newer version is
    available
-   Automatic update checks can be disabled in Settings
-   Wallpaper Control **never downloads or installs updates
    automatically**

If the installed version is already current, automatic checks remain
silent. Manual checks always provide feedback.

## 🕐 Desktop Widgets

Wallpaper Control includes native desktop widgets that integrate
directly with the Windows desktop.

Widgets can be positioned independently and locked in place. Their
positions and settings are remembered between application sessions.

Widget changes are previewed immediately while configuring them in the
dedicated Widgets area. They are permanently applied when the settings
are saved. Cancelling the settings restores the previous widget state
and position.

### 🧲 Widget snapping

- Align widget edges and centerlines, or keep a consistent 10-pixel gap
- Horizontal and vertical snapping work independently
- DPI-aware tolerance, hysteresis and visible alignment guides
- Hold **Alt** while dragging to temporarily bypass snapping
- A global Settings option enables or disables snapping

### Clock

The desktop clock provides:

-   Hours and minutes display
-   Optional seconds
-   Localized date formatting
-   Adjustable size
-   5 selectable visual themes
-   Free positioning
-   Optional position locking

The clock automatically follows the language selected in Wallpaper
Control.

### 🖥️ System Monitor

The System widget provides an at-a-glance overview of important hardware
and system information directly on the desktop.

It can display:

-   CPU usage
-   CPU temperature
-   RAM usage
-   GPU usage
-   GPU temperature
-   VRAM usage
-   Network download activity
-   Network upload activity
-   Drive usage

The widget includes compact graphical usage bars and offers **Minimal**,
**Clean** and **Glow** styles.

Hardware monitoring runs asynchronously so that sensor updates do not
interfere with wallpaper transitions or the responsiveness of the main
application.

Selected local drives can be displayed individually, with a configurable free-space warning threshold (10% by default). Drives below the threshold are highlighted in red.


### 🌦️ Weather

The Weather widget displays current weather information directly on the
desktop.

It can display:

-   Current temperature
-   Feels-like temperature
-   Current weather conditions
-   Humidity
-   Precipitation
-   Wind speed
-   Optional 3-day forecast

Weather data is provided by **Open-Meteo** and does not require an API
key.

The location can be configured in Settings, and weather information can
be refreshed automatically at selectable intervals.

The Weather widget offers **Minimal**, **Clean** and **Glow** styles and
can be positioned and locked independently.

### 📅 Calendar

The Calendar widget provides a compact overview of upcoming appointments
directly on the desktop.

Calendar data is loaded using read-only **iCalendar / ICS** feeds.

Features include:

-   Manage calendar sources individually with custom names, colors,
    types and enabled states
-   Support for multiple ICS calendar sources
-   Existing calendar sources are migrated automatically to the new
    source format
-   Events are color-coded by calendar source
-   Timed appointments
-   All-day events
-   Recurring events
-   Multi-day events
-   Multi-day all-day events are displayed on every affected day
-   Multiple appointments on the same day are grouped together
-   Displays upcoming days that actually contain appointments
-   Empty days are skipped
-   Optional event location display
-   Automatic widget sizing based on displayed appointments
-   Configurable maximum widget height
-   Scrollable calendar content when the configured maximum height is
    reached
-   Mouse wheel, draggable scrollbar and page scrolling support
-   Fixed header and footer while scrolling
-   Configurable refresh interval
-   **Minimal**, **Clean** and **Glow** styles
-   Independent positioning and locking

Private ICS addresses are stored encrypted using **Windows Data
Protection API (DPAPI)** for the current Windows user.

Private calendar URLs are concealed by default in Settings and can be
explicitly revealed for viewing or editing.

Wallpaper Control only reads calendar feeds and does not modify calendar
data.

#### 🎌 Holiday Calendars

Separate ICS sources can be configured as holiday calendars.

Holiday events are visually highlighted and automatically placed before
normal appointments on the same day, making public holidays and other
special calendar entries easier to recognize.

Multiple normal and holiday calendar sources can be combined in the same
Calendar widget.

Calendar refreshes are resilient to temporary feed failures. Previously
loaded events remain visible when an individual source becomes
unavailable, while available feeds continue to update. Wallpaper Control
indicates when cached calendar data may be outdated and clears the
warning after all configured feeds refresh successfully. Cached events
are retained for the current application session.

### 🌐 Web

The Web widget embeds a configured website directly on the desktop using
**Microsoft WebView2**.

-   HTTP/HTTPS address and display name are configured only from the
    Widgets workspace
-   Adjustable zoom and optional website interaction
-   Persistent browser profile for cookies and website sessions
-   Free resizing from all edges and corners and movement from the
    custom header
-   Collapse to a compact title bar and restore to the previous size
    without unnecessary reloads
-   Manual reload of the currently displayed page
-   Position, expanded size and collapsed state are remembered
-   **Lock position/size** and **Allow website interaction** are
    independent
-   Localized loading/error states; popups and downloads are blocked

Wallpaper Control does **not** read or store website passwords.
Credentials and sessions are handled by the WebView2 browser profile.
The Web widget remains integrated with the existing Show Desktop and
fullscreen handling.

### ℹ️ Wallpaper Info

The compact Wallpaper Info widget can show the current wallpaper name,
its display count and the total number of available wallpapers. An
optional second row adds average views, total views and the display
record. Font size is adjustable from **10--24 px**. File extensions can
be hidden, and multiple comma-separated filename suffixes can be removed
from the displayed name only. Long names are automatically shortened.
The widget supports **Minimal**, **Clean** and **Glow** styles.

### 📦 Package Tracking

Wallpaper Control 2.1.0 adds a native desktop widget for shipment
tracking.

-   Shipment tracking through **Ship24**
-   Add, rename, edit and remove shipments
-   Detailed status, event history and available delivery estimates
-   Manual refresh and automatic refresh every **15, 30, 60 or 120
    minutes**
-   Automatic refresh respects fullscreen mode, system suspend/resume
    and delivered shipments
-   Protection against concurrent refreshes and unnecessary repeated
    requests
-   Clear errors for credentials, quota limits, rate limits and network
    problems
-   Ship24 setup includes a connection test; the API key is encrypted
    for the current Windows user
-   Last-updated time reflects the last successful refresh even when
    shipment status did not change
-   Local tracking data includes backup and corruption recovery
-   Configurable position, position lock, maximum height and
    **Minimal**, **Clean** and **Glow** styles

#### Delivered shipments & notifications

Delivered shipments are grouped in a collapsible **Delivered** section
so active shipments remain easy to see. Delivered items are retained and
can still be expanded when needed.

Optional status-change notifications can be enabled for package
tracking. Clicking a package notification opens the corresponding
shipment details.

#### Amazon Logistics

Supported Amazon Logistics **DE** and **TBA** tracking numbers are
recognized locally and do not consume Ship24 tracking requests. Live
shipment details remain available through Amazon. These shipments can be
marked as delivered manually, and that mark can be reverted.

When **Video Wallpaper** mode is active, the **Wallpaper Info** and
**Next Wallpaper** widgets are temporarily hidden because they apply to
image wallpapers. Switching back to Image Slideshow restores them
automatically if they are enabled. Their settings and positions are
preserved.

When **Video Wallpaper** mode is active, the **Wallpaper Info** and **Next Wallpaper** widgets are temporarily hidden because they apply to image wallpapers. Switching back to Image Slideshow restores them automatically if they are enabled. Their settings and positions are preserved.

Delivered shipments move to the **Delivered** group only after midnight at the start of the following day. Refresh diagnostics include additional details about Ship24 responses and stored results.


### 📺 Twitch

The Twitch widget shows which channels you follow are currently live.

-   Connect your Twitch account directly from Wallpaper Control
-   Shows profile picture, channel name, category, viewer count and
    current stream duration
-   Click a channel to open it in your default browser
-   Refresh interval can be set to **1, 5, 10 or 15 minutes**
-   Refreshes are aligned to full minutes, with an immediate check at
    startup
-   Separate states for loading, disconnected accounts and no live
    channels
-   Optional notifications when a followed channel goes live
-   Streams already live at startup do not trigger notifications, and
    duplicate alerts are prevented
-   Profile images are cached in memory and use a fallback when
    unavailable
-   Configurable maximum height with scrolling
-   Supports **Minimal**, **Clean** and **Glow** styles

Twitch authentication uses the public-device authorization flow and
requests only the permission required to read followed channels.

### 📝 Notes & Reminders

The Notes & Reminders widget provides lightweight local task and
reminder management directly on the desktop. Notes can contain a title,
description and optional date/time. Entries can be created, edited,
completed, deleted and reopened through the widget and its dedicated
manager.

Choose no recurrence, daily, monthly, yearly or a custom interval with a positive number of days, weeks, months or years (for example, every two weeks or three months). Dates are calculated from the original reference date so month ends and leap years do not permanently shift the schedule. Local times are preserved across daylight-saving changes; invalid intervals and date overflows are rejected when saving.

Recurring entries appear and count in the desktop widget only from their due date. Overdue entries remain visible until completed; completion selects the next future occurrence, which stays hidden until due. Tasks completed today are grouped with their completion time in **Completed Today**. Recurrence suffixes and the daily recurrence icon are no longer shown in widget rows. The manager and editor support the new options, with improved disabled-checkbox contrast in dark mode, DPI layout and translations in all five desktop languages.

Popup reminders can be configured for the due time or **5 / 10 minutes
before**, including for recurring tasks. They appear above normal
windows without taking focus. While a fullscreen application is active,
reminders are held back until fullscreen mode ends. The complete note
text is displayed and longer content can be scrolled.

Reminder popups provide **Done**, **Close** and a context-sensitive
**Later** action. With multiple postponement options, Later opens a
selection menu; with only one option, it is applied directly. Reminder
and snooze state is preserved across application restarts.

The compact layout reduces vertical space for short entries. The content
scrolls below a fixed header, maximum height is configurable, and
controls remain usable while the widget position is locked. The manager
and editor follow the current Light/Dark theme. Data is stored locally
as JSON using atomic writes, backup and damaged-file protection.
Existing notes remain compatible. The widget supports **Minimal**,
**Clean** and **Glow** styles.

### 🎮 PriceWatch

- Search for games and add or remove them from a persistent watchlist; cover art and scrolling long titles.
- Resizable game details with developer, publisher and release date; size is remembered and can be locked.
- Set, edit or remove a target price per game.
- Select seven retailers: **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store and EA Store**.
- Show up to three cheapest valid offers in the widget and all selected retailers in details, with prices, discounts and retailer links; invalid or expired offers are filtered out.
- Refresh manually; failed requests retain saved prices. Automatic target-price checks at **08:00 and 20:00** while the application and widget are running, with missed checks caught up at startup when needed.
- Windows notifications when the target price is reached, with persistent duplicate suppression; monitoring and notifications are independently configurable.
- Price history for **7, 30 and 90 days**, with independent chart-only retailer filters, smooth curves, retailer colors, legend, target-price line and point details via tooltip or keyboard selection.
- Distinguish supplied historical prices, local observations and the last recorded price; local observations are additionally stored in SQLite. A separate offline test-data mode is available.
- Supports **Minimal**, **Clean** and **Glow** and different DPI settings.

### 📰 Feeds

- RSS and Atom subscriptions with images and article previews
- Manage multiple feeds; show one selected feed or combine all feeds
- List view, highlight the first article, or show titles only
- Filter by day, week, month or all entries
- Configurable refresh intervals and optional notifications per feed; a bell identifies enabled notifications in feed management

### 🎵 Now Playing

- Display artwork, title, artist, album and playback progress from compatible Windows media sessions
- Previous, play/pause and next controls; automatic or manual session selection
- Optional mouse-wheel control of Windows system volume
- Improved artwork recognition and readable app names instead of technical package IDs
- Handles track changes without flickering; waits five seconds before hiding after a session disappears
- When hide-empty is enabled, media-session errors also disappear after five seconds; a returning session restores the widget

### 📋 Clipboard

- Keep 5, 10, 20 or 50 text entries **only in RAM**; text history is cleared when disabled or on exit
- Capture screenshots and other compatible clipboard images, including screenshots taken with Print Screen or Win + Shift + S
- View proportional thumbnails alongside text; click to copy the original text or image back without automatically pasting
- Restore entries without changing their history position; view full text, delete individual entries, or clear the history
- Screenshots are saved locally as lossless PNG files, independently of their original source
- Choose 10, 20 or 50 screenshots and a lifetime of 1 hour, 24 hours, 7 days, or until manually deleted
- Screenshot capture and retention across restarts default to enabled, with **20 images and a 24-hour lifetime**; both can be disabled
- Expired and excess screenshots are cleaned up automatically; deleting a screenshot also removes its stored image
- Manual pause stops both text and image recording; resuming does not import changes made while paused
- Clipboard recording continues during automatic fullscreen pauses, and the widget stays usable while other dialogs are open
- Respects supported Windows clipboard privacy flags; passwords cannot reliably be identified

### 🚀 Quick Launcher

Multiple independent widgets, nested folders and mini launchers, multistarters, cross-widget Move/Ctrl-copy/Esc, and folder/widget conversion are described in the 2.8.0 section above.

- Launch applications, files, folders and websites, with automatic icons
- Optional executable arguments; edit, delete and reorder entries
- Icons only or icons with names, arranged in 2–6 columns
- Drag and drop from the desktop and Start menu, even when widget position is locked
- Imported Windows shortcuts are stored as separately managed copies, so the originals can be removed

- Website icons are discovered automatically and cached locally for offline use; a globe is used if no icon is available
- Choose a custom PNG, JPG, ICO or WEBP image, or switch back to the website icon; custom images are copied locally so moving the original does not break them
- Preview website icons while editing, and use suggested website names without overwriting your own names
- A small globe overlay distinguishes websites from applications

### ✉️ E-Mail Watcher

Enable the widget, configure one IMAP account, add rules, and save. The connection test checks your settings before you start monitoring.

- Connect securely using TLS (normally port 993) or STARTTLS (normally port 143); standard ports switch with the security choice, while custom ports remain unchanged
- Match a full sender address, an exact sender domain (with or without `@`), and/or text in the subject; domain rules do not include subdomains
- Sender and subject conditions within a rule must both match; any enabled matching rule can trigger a notification
- Show sender, subject, arrival time and an optional plain-text preview in a scrollable widget
- Keep notices until dismissed or hide them automatically; optionally hold them during fullscreen activity while monitoring continues
- Choose Magical, Premium, Fanfare or no sound, and listen using **Preview**
- Choose a detected desktop mail application, with the current Windows default marked, or browse for another program
- **Open inbox** activates an existing mail window where supported or starts the program; an optional HTTPS webmail address is used if no program is selected
- No website address is required. Leave both opening targets empty to hide the link
- Password/app-password sign-in is supported; OAuth sign-in and multiple monitored accounts are not included

Access is read-only: the watcher does not mark mail as read, move it or delete it. Use the provider's official server name and a valid certificate. Credentials are protected for your Windows user; message content is not saved as a local mail archive.

### Next Wallpaper

The Next Wallpaper widget provides a compact desktop button for
immediately advancing to the next wallpaper.

It offers **Minimal**, **Clean** and **Glow** styles. Style changes are
shown immediately in the live preview, and the selected style is
remembered between application sessions. Existing configurations
continue to use the previous **Minimal** appearance by default.

It can be positioned and locked independently from the other widgets and
uses the same wallpaper switching and transition handling as the main
application.

## 🔔 Notifications

Notification sounds can be configured **separately for Twitch, Package Tracking, Feeds and Notes & Reminders**, including additional sounds, Windows Default and Off. Twitch live notifications name the channel directly (for example, “Gronkh is now live”).


Wallpaper Control uses a shared notification system for Notes &
Reminders, package tracking, Feeds and Twitch.

When multiple Twitch
or package notifications arrive together, they are shown one after
another with the appropriate click action. Queued notifications that are
no longer useful expire after two minutes.

## 📊 Statistics

Wallpaper Control keeps persistent statistics about wallpapers displayed
through its slideshow.

The statistics dashboard can show:

-   Total views for each wallpaper
-   When a wallpaper was last displayed
-   View share and popularity ranking
-   Statistics for Today, Yesterday, the Last 7 Days and the Last 30
    Days
-   Most and least viewed wallpapers
-   Average number of views
-   Distribution fairness
-   Average recurrence time
-   A Top 10 chart
-   Wallpapers that have never been displayed or have not been shown for
    a long time

Statistics are stored locally and survive application restarts.

Wallpaper Control keeps the previous statistics file as a backup. If the
main statistics file cannot be loaded, it can automatically fall back to
the backup while preserving damaged files for possible recovery.
Statistics are written through unique temporary files to reduce the risk
of save collisions or incomplete replacements.

Time-based statistics and recurrence tracking begin when the
corresponding tracking data is first initialized. Historical daily or
recurrence data from before tracking began is not reconstructed.

The recent wallpaper history remains session-based and is cleared when
Wallpaper Control is completely closed.

## 🗑️ Rejecting Wallpapers

Don't like the wallpaper currently on screen?

Wallpaper Control switches to the next wallpaper first and waits until
the wallpaper change has completed before moving the unwanted image into
an `Aussortiert` folder. Rejection is temporarily disabled while a
wallpaper transition is already running, preventing the currently
displayed image from being moved before the transition has finished.

The destination can either be located inside the current wallpaper
folder or configured as a global rejection folder.

Accidentally rejected the wrong image? The last rejection can be undone
during the current session.

## 🕹️ External Control

Wallpaper Control can receive commands from external applications,
scripts, shortcuts or desktop tools while it is already running.

### Next Wallpaper

The following command is supported:

``` text
WallpaperControl.exe --next
```

This sends a request to the running Wallpaper Control instance and
immediately switches to the next wallpaper.

Wallpaper Control runs as a single instance for the current Windows
user. Starting it again normally brings the existing main window to the
foreground. Command communication such as `--next` is restricted to the
current user, and malformed, oversized or stalled requests are rejected
without blocking subsequent commands.

External requests use the same slideshow, scheduling and transition
handling as wallpaper changes triggered directly from Wallpaper Control.

This makes it possible to integrate Wallpaper Control with custom
scripts, launchers, automation tools or other desktop applications
without opening the main window.

### Clock Widget State

External applications can determine whether the native Wallpaper Control
clock is enabled by reading:

``` text
HKEY_CURRENT_USER\Software\WallpaperControl
```

Registry value:

``` text
ClockWidgetEnabled
```

Values:

``` text
0 = Native clock widget disabled
1 = Native clock widget enabled
```

This allows external applications or desktop tools to adapt their own
behavior depending on whether Wallpaper Control's native clock is
enabled.

The registry value represents the saved widget setting. Preview changes
made while the settings window is open are not permanently applied until
the settings are saved.

## 🩺 Diagnostics

Wallpaper Control includes lightweight diagnostic logging for unexpected
errors and failures.

Logs are created only when needed and are stored in:

``` text
%APPDATA%\WallpaperControl\Logs
```

The main log file is:

``` text
wallpaper-control.log
```

Logging is designed for troubleshooting and does not require any
additional configuration during normal use. Diagnostic entries include
relevant slideshow scheduling, wallpaper-change, fullscreen-pause and
Web widget lifecycle failures while avoiding sensitive browser content.

## 🌍 Languages

Wallpaper Control currently includes:

-   🇩🇪 German
-   🇬🇧 English
-   🇫🇷 French
-   🇪🇸 Spanish
-   🇯🇵 Japanese

The interface language can be changed directly from the application
settings.

Desktop widget text and date formatting follow the selected application
language.

## 💻 Requirements

-   **Windows 11:** supported and tested
-   **Windows 10:** expected to be compatible, currently untested
-   64-bit Windows
-   No separate .NET installation required

## 🚀 Installation

The **official installation method** for Wallpaper Control is the
Windows x64 installer provided with each release.

1.  Download `WallpaperControl-2.0.2-Setup-x64.exe` from the latest
    GitHub release.
2.  Completely exit an existing Wallpaper Control instance from the
    system tray before installing or upgrading.
3.  Run the installer.
4.  Optionally select a Desktop shortcut during setup.
5.  Start Wallpaper Control from the Start Menu or Desktop shortcut.

Wallpaper Control is installed for the current Windows user and **does
not require administrator privileges**.

The installer includes the required **.NET runtime**, so no separate
.NET installation is necessary. A Start Menu shortcut is created
automatically, while the Desktop shortcut is optional.

When upgrading from an existing installation, Wallpaper Control settings
and statistics are preserved. If automatic startup was already enabled,
its entry is updated to use the installed application path.

Uninstalling Wallpaper Control removes the application and its shortcuts
while preserving user settings and statistics, allowing them to be
reused by a later installation.

The installer is currently **not digitally signed**. Windows may
therefore display a security warning when the setup file is launched.

## 🔒 Privacy

Clipboard **text** stays in RAM and is cleared when the widget is disabled or the application exits. **Screenshots are stored locally**, with optional retention across restarts (enabled by default); configure capture, lifetime and limits in the widget settings. Supported Windows clipboard privacy flags are respected, but passwords cannot reliably be detected.

Quick Launcher stores targets, imported shortcuts and website icons locally. Automatic website icons and names require requests to the entered websites; manually chosen images are copied locally. The E-Mail Watcher connects to your configured IMAP server, protects passwords for the current Windows user, and does not modify server messages or save a local mail archive.


Wallpaper Control stores application settings, wallpaper statistics, notes and reminders locally on your computer.

No Wallpaper Control account is required.

Most functionality, including wallpaper management, slideshow control, transitions, fullscreen detection and statistics, works entirely locally.

Some optional features require an internet connection:

-   The **Weather widget** connects to Open-Meteo to retrieve weather information.
-   The **Calendar widget** connects to configured iCalendar / ICS addresses. Private ICS addresses are protected for the current Windows user using DPAPI. Calendar access is read-only.
-   The optional **Update Check** connects to GitHub Releases. Automatic checks can be disabled, and Wallpaper Control never downloads or installs updates automatically.
-   The **Web widget** connects to the website you configure and uses a persistent Microsoft WebView2 browser profile for cookies and website sessions. Wallpaper Control does not read or store website passwords.
-   The **Package Tracking widget** connects to Ship24 for supported shipments. The Ship24 API key is protected for the current Windows user using DPAPI. Supported Amazon Logistics DE/TBA shipments are handled locally and do not use Ship24 requests.
-   The **Twitch widget** connects directly to Twitch to authenticate the user and retrieve currently live followed channels and profile images. OAuth tokens are protected for the current Windows user using DPAPI.

Diagnostic logs are stored locally and are only created when needed for troubleshooting.

## 🛠️ Built With

Developer verification: run `pwsh -File ./Test.ps1` from the repository
root for the complete regression suite. See [TESTING.md](TESTING.md) for
release/analyzer commands, calendar limits and the manual Windows
checklist.

-   C#
-   .NET 10
-   Windows Forms
-   Microsoft WebView2
-   Native Windows APIs / COM integration
-   Open-Meteo
-   iCalendar / ICS

## 📄 License

Copyright (c) 2026 Yasmin Mahr

Wallpaper Control is free and open-source software licensed under the
**GNU General Public License v3.0 (GPL-3.0)**.

You are free to use, study, modify and redistribute Wallpaper Control
under the terms of the GNU General Public License v3.0.

See the `LICENSE` file for the full license text.

------------------------------------------------------------------------

**Wallpaper Control**\
A little more control over what Windows puts on your desktop. 🖼️
