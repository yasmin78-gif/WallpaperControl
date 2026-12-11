# WallpaperControl

**WallpaperControl is a free, open-source Windows desktop application** for image and video wallpapers, animated transitions, Visitor Mode, configurable widgets, application organization, information, notifications and productivity. An optional Android app controls the PC over your local network.

**Official website:** [https://wallpapercontrol.nightmahr.de/](https://wallpapercontrol.nightmahr.de/)

[English](README.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [日本語](README.ja.md)

<a id="downloads"></a>

## Current versions and downloads

**Windows: 2.8.2 · Android Remote: 1.1.7**

[GitHub release](https://github.com/yasmin78-gif/WallpaperControl/releases/tag/v2.8.2) · [Windows x64 installer](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/WallpaperControl-2.8.2-Setup-x64.exe) · [Android APK 1.1.7](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.7.0/WallpaperControl.Remote-1.1.7.apk) · [SHA-256 checksums](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/SHA256SUMS.txt) · [Release manifest](https://github.com/yasmin78-gif/WallpaperControl/releases/download/v2.8.2/RELEASE-MANIFEST.json) · [Release notes](docs/release-notes-2.8.2.md)

The Windows installer is **unsigned**. Windows may show a publisher or SmartScreen warning. SHA-256 checksums verify file integrity; they are not a publisher signature. Android 1.1.7 is unchanged; its APK is hosted in the earlier release because no new Android build is needed.

<a id="new"></a>

## New in 2.8.2

- [Notes](#notes): choose **Interval from completion** for custom daily, weekly, monthly or yearly repeats. The next due date is calculated from the actual day you check the note off. Existing fixed schedules remain the default.
- [Quick Launcher](#launcher): faster adding, moving, folder creation and folder/widget conversions through targeted reductions in repeated storage checks. Full backups, integrity checks and recovery safeguards remain.
- Faster launcher preparation before the main window appears. Actual startup and action times depend on your profile and system.
- All five READMEs and download links updated for 2.8.2; Android Remote remains 1.1.7.

<a id="contents"></a>

## Contents

- [Current versions and downloads](#downloads)
- [New in 2.8.2](#new)
- [Wallpaper slideshow and transitions](#wallpaper)
- [Video wallpapers](#video)
- [Visitor Mode](#visitor)
- [Desktop widgets](#widgets)
- [Quick Launcher 2.0](#launcher)
- [Android Remote](#android)
- [Statistics](#statistics)
- [Windows integration and hotkeys](#windows)
- [Notifications](#notifications)
- [Requirements](#requirements)
- [Installation and upgrade](#install)
- [Data safety and launcher recovery](#recovery)
- [Privacy](#privacy)
- [Languages](#languages)
- [Development and further documentation](#development)
- [License](#license)

<a id="wallpaper"></a>

## Wallpaper slideshow and transitions

Choose a local image folder, interval, shuffle and Windows display mode. The slideshow follows a clock-aligned schedule; manually advancing does not restart that schedule. Pause/resume or pin the current wallpaper. Open the image or its folder in the default application/file manager. External wallpaper changes are detected.

Transitions run behind desktop icons: Wipe, Slide, Fade, Zoom, Split, Curtain or Random. Choose duration and, where applicable, direction or zoom in/out. Random selects effects and relevant variants per change. Image display modes include center, tile, stretch, fit, fill and span. Recent history and rejecting images are described under [Windows integration](#windows).

<a id="fullscreen"></a>

### Fullscreen pause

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

<a id="video"></a>

## Video wallpapers

Use a local MP4/H.264 video as your desktop background.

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

In video mode, Wallpaper Info and Next Wallpaper are temporarily hidden because they refer to image wallpapers. Enabled widgets return when switching back to the image slideshow; their settings and positions remain saved.

<a id="visitor"></a>

## Visitor Mode

Select a separate visitor image, MP4 video or media folder. Visitor Mode keeps normal slideshow activity from replacing that content and offers its own desktop toggle widget.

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

<a id="widgets"></a>

## Desktop widgets

Enable and configure widgets in **Widgets**. They sit on the desktop, support individual placement/locking and retain their settings. Many offer Minimal, Clean and Glow styles.

Appearance changes have a live preview. **Save** confirms the preview; **Discard** restores unconfirmed appearance, position and size. **Restore defaults** resets the displayed settings. **Data operations have their own save behavior:** launcher creation, activation, deletion, ordering, folder moves and conversions are saved immediately after success; the outer Discard button does not undo them. Other managers likewise save their explicit data actions. Launcher appearance remains a widget-specific preview until saved.

| Widget — select for details |
|---|
| [Power-Widget](#power) |
| [Clock](#clock) |
| [System](#system) |
| [Weather](#weather) |
| [Calendar](#calendar) |
| [Web](#web) |
| [Wallpaper info](#wallpaper-info) |
| [Package tracking](#packages) |
| [Twitch](#twitch) |
| [Notes & reminders](#notes) |
| [Pinned note](#pinned-notes) |
| [PriceWatch](#pricewatch) |
| [Feeds](#feeds) |
| [Now Playing](#now-playing) |
| [Clipboard](#clipboard) |
| [Quick launcher](#launcher) |
| [Email watcher](#email) |
| [Next Wallpaper](#next-wallpaper) |
| [Visitor mode](#visitor) |

<a id="power"></a>

### Power-Widget

Configure independent instances under **Widgets → Power-Widget**. Each instance performs one action: **Shut down, Sleep, Hibernate, Restart, Lock computer or Sign out**. Add, duplicate, activate/deactivate or delete buttons; customize title visibility, position/lock, button/icon sizes, colors, style and background opacity down to 0%. Live preview follows Save/Discard; configuring or dragging never executes an action.

Confirmation is enabled by default, names the action and defaults to Cancel. A shared execution guard rejects repeated clicks across instances. Availability, rights and policies are checked; unavailable hibernation is not enabled automatically and no alternative action is substituted. Shutdown/restart/sign-out do not force other programs to close. Confirmation/error dialogs stay within the monitor working area. With the title hidden, a localized tooltip identifies the actual action even while another application is active; a visible title suppresses the extra tooltip.

<a id="snapping"></a>

### Widget snapping

- Align widget edges and centerlines, or keep a consistent 10-pixel gap
- Horizontal and vertical snapping work independently
- DPI-aware tolerance, hysteresis and visible alignment guides
- Hold **Alt** while dragging to temporarily bypass snapping
- A global Settings option enables or disables snapping

<a id="clock"></a>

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

<a id="system"></a>

### System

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

<a id="weather"></a>

### Weather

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

<a id="calendar"></a>

### Calendar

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

<a id="web"></a>

### Web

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

WebView2 keeps cookies and sessions in a persistent browser profile; credential data may also remain there. WallpaperControl does not implement its own password vault. The widget supports Show Desktop and fullscreen handling.

<a id="wallpaper-info"></a>

### Wallpaper info

The compact Wallpaper Info widget can show the current wallpaper name,
its display count and the total number of available wallpapers. An
optional second row adds average views, total views and the display
record. Font size is adjustable from **10--24 px**. File extensions can
be hidden, and multiple comma-separated filename suffixes can be removed
from the displayed name only. Long names are automatically shortened.
The widget supports **Minimal**, **Clean** and **Glow** styles.

<a id="packages"></a>

### Package tracking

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

A delivered shipment moves into the Delivered group after midnight at the beginning of the next day; it remains available there.

<a id="twitch"></a>

### Twitch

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

<a id="notes"></a>

### Notes & reminders

In **Repeat → Custom**, choose **Fixed dates from start date** (the existing default) or **Interval from completion**. The second option schedules the next occurrence from the actual completion day: seven days, checked off on December 10 → December 17. Early and late completion both use the real day; the selected time is retained. The first due date remains the date you set. An unfinished note stays overdue; completing it hides it until the next due day. Changes and restarts retain the calculated date.

Notes using the new mode require note-document version 5. Older applications reject this format instead of silently treating it as a fixed schedule. Keep a complete backup before updating or downgrading. Notes without the new mode retain their existing document version.

Create, edit, complete, reopen and delete tasks with title, description and optional due date/time. Recurrence can be none, daily, monthly, yearly or a positive custom interval in days, weeks, months or years. For fixed schedules, dates use the original reference so month ends and leap years do not permanently shift the schedule; invalid dates/intervals are rejected.

Recurring tasks appear when due; overdue tasks remain until completed. Completing one schedules the next future occurrence; items completed today are grouped with their completion time. Reminders can appear at the due time or 5/10 minutes earlier, without stealing focus. Fullscreen activity defers reminders. Done, Close and Later/snooze actions are available; reminder/snooze state survives restarts. Long content scrolls below a fixed header, with configurable maximum height. Data is local JSON with backup and damaged-file protection. This task manager is distinct from [Pinned note](#pinned-notes).

<a id="pinned-notes"></a>

### Pinned note

Enable the desktop composer in **Widgets → Pinned note** and choose **Leave a message …**. Create multiple independent paper notes with handwriting, a curled corner and a randomly assigned pin color. Move each note independently; double-click the paper to edit and click its pin to remove it. Enter saves/pins, Shift+Enter inserts a line break. Text wraps and shrinks to a readable minimum; oversized text is rejected instead of clipped. Notes, positions and colors survive restarts. Capacity depends on monitor working areas and Windows DPI scaling; existing notes remain when screen space decreases. These are persistent messages, not scheduled tasks.

<a id="pricewatch"></a>

### PriceWatch

- Search for games and add or remove them from a persistent watchlist; cover art and scrolling long titles.
- Resizable game details with developer, publisher and release date; size is remembered and can be locked.
- Set, edit or remove a target price per game.
- Select seven retailers: **GOG, Steam, Epic Games Store, GamesPlanet DE, Ubisoft Store, Microsoft Store and EA Store**.
- Show up to three cheapest valid offers in the widget and all selected retailers in details, with prices, discounts and retailer links; invalid or expired offers are filtered out.
- Refresh manually; failed requests retain saved prices. Automatic target-price checks at **08:00 and 20:00** while the application and widget are running, with missed checks caught up at startup when needed.
- Windows notifications when the target price is reached, with persistent duplicate suppression; monitoring and notifications are independently configurable.
- Price history for **7, 30 and 90 days**, with independent chart-only retailer filters, smooth curves, retailer colors, legend, target-price line and point details via tooltip or keyboard selection.
- Distinguish supplied historical prices, local observations and the last recorded price; local observations are additionally stored in SQLite.
- Supports **Minimal**, **Clean** and **Glow** and different DPI settings.

<a id="feeds"></a>

### Feeds

- RSS and Atom subscriptions with images and article previews
- Manage multiple feeds; show one selected feed or combine all feeds
- List view, highlight the first article, or show titles only
- Filter by day, week, month or all entries
- Configurable refresh intervals and optional notifications per feed; a bell identifies enabled notifications in feed management

<a id="now-playing"></a>

### Now Playing

- Display artwork, title, artist, album and playback progress from compatible Windows media sessions
- Previous, play/pause and next controls; automatic or manual session selection
- Optional mouse-wheel control of Windows system volume
- Artwork recognition and readable app names
- Handles track changes without flickering; waits five seconds before hiding after a session disappears
- When hide-empty is enabled, media-session errors also disappear after five seconds; a returning session restores the widget

<a id="clipboard"></a>

### Clipboard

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

<a id="email"></a>

### Email watcher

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

<a id="next-wallpaper"></a>

### Next Wallpaper

The Next Wallpaper widget provides a compact desktop button for
immediately advancing to the next wallpaper.

It offers **Minimal**, **Clean** and **Glow** styles. Style changes are
shown immediately in the live preview, and the selected style is
remembered between application sessions. The default appearance is **Minimal**.

It can be positioned and locked independently from the other widgets and
uses the same wallpaper switching and transition handling as the main
application.

<a id="launcher"></a>

## Quick Launcher 2.0

Version 2.8.2 reduces repeated backup/recovery validation inside a single inspection, improving structural changes and launcher startup preparation. Immediate confirmed saving, full resource-inclusive backups, integrity validation and independent recovery checkpoints are retained. The launcher document schema is unchanged. Timings depend on profile size, storage and system load.

### Targets and import

Launch programs, Windows shortcuts, files, filesystem folders and HTTP/HTTPS sites. Direct programs support optional arguments and a working directory; shortcuts retain their embedded settings. Import by dragging from the desktop, Explorer or Windows Start menu. Edit, duplicate, delete and reorder entries.

### Independent widgets and appearance

Create, activate/deactivate, rename, duplicate and delete launchers from widget management. Deactivation hides a launcher without deleting entries. Each has its own title, position, width/height, appearance and position lock. Hide the title; choose icons only or icons with names, and icon sizes 24/32/48/64. Automatic layout and independent sizing are supported. The column setting remains **2–6**; a narrow widget may display fewer columns, with scrolling as needed. The old 100-entry cap does not apply to the active 2.0 document, but validation and resource limits still apply—capacity is not unlimited. Deleting a widget requires a confirmation naming it and removes its entire contents, not other widgets.

### Folders and mini launchers

Create nested folders explicitly or hold a suitable single launcher over another launcher's center to combine them; edge placement reorders instead. Open folders in connected mini-window cascades; navigate back and drag entries between levels. Edit, duplicate or delete a folder; deletion can keep its contents in the parent. **Only a folder reduced from two entries to one by an actual removal/move is dissolved**, promoting the remaining entry. Empty or existing one-entry folders are not automatically dissolved on loading, adding or copying.

Minis animate from their own folder icon to their final position and back in about 180 ms, with a soft zoom/fade and funnel effect. This applies to every nested level. Switching folders completes the old closing animation before opening the last selected target; Esc or an outside click cancels a queued opening. Animations retain main-window focus. Hover-open during drag & drop remains immediate, and Windows menu-animation preferences are respected.

### Multistarters

Run an ordered list of launch jobs with one click, without blocking the interface. Add targets by drag & drop; edit, duplicate, remove or drag jobs to reorder them. Each job has a delay after it (except the last); handled failures/skips also use that delay if the sequence continues. Continue after errors is the default; abort on error is optional. Progress, tooltips and a result summary show started, skipped, failed or not-run jobs. Repeated clicks do not start the same sequence in parallel; independent sequences may run concurrently. Edits affect the next run. Deleting the owning widget or exiting cancels pending starts/waits, **not programs already launched**.

Skip-running is enabled for new jobs. Reliable checking is limited to direct executable paths; arguments/profiles are not compared, shortcut process identity is not inferred, and inaccessible/unknown states cause a launch rather than an assumed skip.

### Drag & drop and conversions

Move within a widget, between folders/minis or between independent widgets. Drag without a modifier moves; **Ctrl** copies; **Esc** cancels. Ctrl can change while dragging, with distinct move/copy feedback. Nested folders and multistarters are copied completely with independent identities; immutable icon/shortcut resources may be shared. Moving out across widgets and converting a busy owner are blocked while its multistarter is running; copying is a separate operation and must not stop that run.

Turn a folder into an independent launcher, or move a launcher into another as a folder. Contents and relevant appearance are retained; the destination may have its own placement. Empty and one-entry folders/widgets are valid conversions and are not flattened just because of the conversion. The source is removed only after success.

### Icons and names

Program icons are detected automatically. Website icons are downloaded and cached locally, with a fallback icon when unavailable. Choose a PNG, JPG, ICO or WEBP image; imported images and shortcuts are managed as local copies. Preview icons in the editor and optionally accept website-name suggestions without overwriting your own name. Automatic website icons/names require network requests; see [Privacy](#privacy).

<a id="android"></a>

## Android Remote

WallpaperControl Remote **1.1.7** requires Android 12+ on ARM64; its interface is currently German. Install the APK as an update without uninstalling if you want to retain pairing.

On the PC enable WallpaperControl Remote in General settings and select a private physical network adapter; the local HTTPS server is disabled by default. Pair by QR code, compare codes and confirm on the PC. An optional restricted Windows firewall rule is available. Rename/revoke devices and assign permissions, including separate permission to disable Visitor Mode.

Control Visitor Mode, pause/resume, next image, interval, shuffle, display layout and configured video. State synchronizes with the PC; pairing persists and reconnection follows network/host interruptions. Local discovery, manual address assistance, diagnostics and licenses are included. Compact 1×1 and Switch 2×1 Android widgets can activate Visitor Mode; deactivation requires fresh state, permission and confirmation. Offline/unknown/stale states are visible; failed commands are not blindly replayed.

TLS certificate pinning and individual device credentials protect the connection. Windows secrets use DPAPI; Android credentials use SecureStorage/Keystore. This is local-network control, not a cloud remote-desktop service.

<a id="statistics"></a>

## Statistics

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

Statistics load before startup consumers can save. Existing tracking start dates are preserved; tracking is not retroactively invented. A valid backup can be loaded if the primary file is damaged, with a warning about potentially missing newer counts. Damaged originals are protected. If neither source can be read/validated, statistics remain unavailable and writes are blocked instead of replacing them with an empty document. Failed saves are reported; dirty data may still be in memory. Individual removal/reset requires confirmation. Previously lost history is not automatically reconstructed; backups do not guarantee recovery in every situation.

<a id="windows"></a>

## Windows integration and hotkeys

The main window separates Wallpaper, Widgets, Settings and About. Choose System, Light or Dark appearance, adjust opacity and restore the saved window position. It is a fixed-size DPI-scaled window with minimize support. The tray can keep the application running; Close to Tray makes X hide the window. Double-click the tray icon to restore it and use Exit to stop completely.

Optional Windows autostart and default file-manager integration are supported. Only one primary instance runs per Windows user. On exit, native Windows wallpaper handling is restored.

Global hotkeys control Next Wallpaper, Pause/Resume, opening the current image location and rejecting it. Customize/disable them; duplicate assignments and failed Windows registration are reported. The default rejection shortcut is Ctrl+Alt+Shift+R. The recent wallpaper history is session-only, supports opening images and hover previews, and clears on full exit.

Windows restart, shutdown and sign-out no longer enter the ordinary asynchronous close-to-tray path and unintentionally veto session termination. If Windows cancels the session end, WallpaperControl keeps running. On confirmed session termination it saves window position/statistics and drains launcher/media work without committing open settings drafts or showing blocking statistics dialogs. Other applications can still block shutdown; forced termination and hardware failures cannot be made lossless.

<a id="reject-history"></a>

### Rejecting wallpapers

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

<a id="external-control"></a>

### External control

Wallpaper Control can receive commands from external applications,
scripts, shortcuts or desktop tools while it is already running.

#### Next Wallpaper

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

#### Clock Widget State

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

<a id="updates"></a>

### Update checks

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

<a id="notifications"></a>

## Notifications

Notification sounds can be configured **separately for Twitch, Package Tracking, Feeds and Notes & Reminders**, including additional sounds, Windows Default and Off. Twitch live notifications name the channel directly (for example, “Gronkh is now live”).

Wallpaper Control uses a shared notification system for Notes &
Reminders, package tracking, Feeds and Twitch.

When multiple Twitch
or package notifications arrive together, they are shown one after
another with the appropriate click action. Queued notifications that are
no longer useful expire after two minutes.

<a id="requirements"></a>

## Requirements

- **Windows x64:** installer minimum Windows 10 version 1809 (build 17763). Windows 11 was tested; Windows 10 compatibility is targeted but not personally tested in this release. No universal hardware/monitor/DPI guarantee.
- The installer includes .NET 10; no separate .NET runtime installation is needed.
- The Web widget needs Microsoft Edge WebView2 Runtime; a missing runtime is reported. It is distinct from the included .NET runtime.
- The Standard video engine uses the included pinned native runtime; available graphics drivers/codecs and hardware affect playback and sensors.
- Installation is for the current Windows user without administrator rights. Individual hardware sensors or optional firewall configuration may require additional permissions.
- Android Remote: Android 12+ (API 31), ARM64, access to the PC on the local network.

<a id="install"></a>

## Installation and upgrade

1. Download the **Windows x64 installer from the current release** using the links above. Optionally compare its SHA-256.
2. Exit all running copies through the tray before installation/upgrade; X may only hide the window.
3. Run setup for your current Windows user; an optional desktop shortcut is offered.
4. Start from the Start menu or shortcut. Launching automatically at setup completion is optional and unchecked by default.

The install location is `%LOCALAPPDATA%\Programs\Wallpaper Control`. The stable installer identity preserves upgrade continuity. Existing settings and statistics are retained; enabled autostart is redirected to the installed EXE, while an absent/empty entry stays disabled. New users enable autostart in the app. Uninstall removes program files and shortcuts, removes autostart only if it still points here, and retains user settings/statistics. Portable folders are not deleted. Back up the full profile before upgrading; see [Recovery](#recovery) for launcher takeover and downgrade restrictions.

<a id="recovery"></a>

## Data safety and launcher recovery

Existing healthy 2.0 data opens without remigration. Legacy takeover uses a review/confirmation flow and keeps protected originals and local backups. Structure changes are saved immediately only after confirmation by the application; do not delete recovery evidence or managed resources to bypass a warning.

The recovery assistant diagnoses inconsistent data and offers suitable verified recovery points when available. Review the selected state and explicitly confirm a restore; unclear or foreign evidence stays blocked. Keep a complete backup of settings, resources and recovery files. No absolute data-loss or universal recovery guarantee is made.

An older release cannot generally represent new folders, multistarters, independent widgets or recovery checkpoints. Starting an old EXE is **not a lossless downgrade**. Any return needs a matching full backup and a separately planned procedure; later changes may be lost. Do not mix old program files with new data or automatically reset it.

<a id="privacy"></a>

## Privacy

No central WallpaperControl account is required for local desktop functions. Optional services have their own access requirements. Data is stored under the current Windows user; local storage does **not** mean all data is encrypted or all features are offline.

- **Settings and content:** Registry/application-data folders contain widget settings, launcher targets, managed icons/shortcuts, recovery backups, pinned messages, notes/reminders, statistics, shipment/price state and notification history. Treat backups as potentially sensitive. Pinned messages and notes are separate local stores.
- **Clipboard:** text history is RAM-only; screenshots are local PNGs with configurable lifetime/retention. Recording and restart retention are enabled by default (20 images, 24 hours). Windows privacy flags are respected where supported; passwords cannot reliably be detected. Clearing entries deletes their stored screenshots.
- **PriceWatch:** authenticated requests go to `https://api.nightmahr.de/`, whose response identifies IsThereAnyDeal as the price source. Search titles, game IDs and retailer/history selections are sent to that service; game artwork may be fetched from returned image hosts. The desktop does not query all seven retailers directly for prices. Credentials use Windows-user protection; local observations/history are saved, including SQLite.
- **Feeds:** configured RSS/Atom URLs and article-image hosts receive requests. Thumbnails are cached in memory; notification history is local. Feed/article content is not necessarily private simply because the widget is local.
- **Weather:** Open-Meteo receives configured/search location information; no API key is required.
- **Calendar:** read-only requests to configured ICS URLs. Private source addresses are protected with Windows DPAPI; sessions can retain cached appointments. Feed providers receive requests.
- **Twitch:** direct OAuth/device authorization and Twitch API/image requests read followed live channels. Tokens use Windows-user protection; disconnect/revoke access when no longer needed.
- **Packages:** Ship24 receives supported tracking requests and the configured protected API credential. Supported Amazon Logistics DE/TBA IDs are classified locally without Ship24 requests; opening live details contacts Amazon in your browser.
- **Web:** WebView2 contacts the configured site and its third-party resources and keeps a persistent local browser profile for cookies/sessions. Do not assume it is anonymous or has no credential data. The application does not implement its own password vault. Popups, downloads and permission requests are blocked.
- **Updates and launchers:** optional update checks contact GitHub; updates are not downloaded/installed automatically. Automatic website icons/name suggestions contact the entered sites and candidate image hosts; imported images are local copies.
- **E-Mail Watcher:** connects to the configured IMAP server with password/app-password credentials protected for the Windows user. Matching mail can be shown/notified, but the watcher does not modify server messages or create a local message archive. Monitoring checkpoints/rules are stored locally. No OAuth or multiple-account claim.
- **Android Remote:** a deliberately enabled local HTTPS server, discovery traffic and paired devices exchange commands/state. Windows DPAPI and Android SecureStorage/Keystore protect stored secrets; the selected network/firewall remains your responsibility.
- **Diagnostics:** local logs/exports can include paths, technical state and error details despite targeted redaction. Review an export before sharing it; no automatic public upload is implied.

- **Power-Widget:** stores its configuration locally and invokes the chosen Windows action only through its execution/confirmation flow; configuring and previewing buttons do not run system actions.

<a id="languages"></a>

## Languages

Desktop interface and widget text support **German, English, French, Spanish and Japanese**. Select the language in settings; date/text formatting follows it where supported. The separate Android 1.1.7 interface remains German.

<a id="development"></a>

## Development and further documentation

C# / .NET 10 / Windows Forms, native Windows/COM integration and WebView2. Source and contributions are welcome.

- [Testing and analyzer guidance](TESTING.md) and [regression harness](WallpaperControl.RegressionTests/README.md).
- [Installer build and isolated installation checks](installer/README.md).
- [Launcher requirements and evidence](docs/QUICKLAUNCHER_20_REQUIREMENTS_TRACEABILITY.md), [architecture](docs/QUICKLAUNCHER_20_ARCHITECTURE.md) and [release validation](docs/RELEASE_2_8_1_REPORT.md).
- [Changelog](CHANGELOG.md), [release notes](docs/release-notes-2.8.2.md) and [this README audit](docs/README_2_8_0_AUDIT_REPORT.md). Historical reports retain their original scope; they are not current feature specifications.

<a id="diagnostics"></a>

### Diagnostics

Logs are written under `%APPDATA%\WallpaperControl\Logs` (`wallpaper-control.log`, with rotation). Wallpaper diagnostics can be exported from the application for troubleshooting. Exported technical state may contain personal paths; inspect it before sharing. User-independent logging claims do not replace a privacy review.

<a id="license"></a>

## License

Copyright © 2026 Yasmin Mahr. Free and open source under **GNU GPL v3.0 only**; see [LICENSE](LICENSE). Third-party libraries and the bundled video runtime have their own included license/notices and corresponding-source materials.
