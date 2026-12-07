# Internal marketing widget exporter

Standalone Windows/.NET 10 console tool for HERO.01A. It is not part of the solution, installer, release UI or website build. Never run the product executable from an export build. Only run `WallpaperControl.MarketingWidgetExport.dll` as shown below.

The saved native Layout-A profiles and fictional notes/calendar fixtures in the website repository are the inputs. No application startup, registry load/save, host notes load, wallpaper activation, hardware monitor, network provider or message loop is used. Forms are never shown and must not create handles. The only `NotesStore` receives a validated copy inside the new export directory. The tool does not call `Localization.Initialize` or `SetLanguage`; only resource discovery is initialized.

## Build and export

Run from the desktop repository in PowerShell:

```powershell
$website = 'C:\Users\<USER>\OneDrive\Dokumente\ChatGPT\WallpaperControl Website'
dotnet build tools/MarketingWidgetExport/MarketingWidgetExport.csproj -p:MarketingExport=true --artifacts-path artifacts/marketing-widget-export -p:NuGetAudit=false
dotnet artifacts/marketing-widget-export/bin/MarketingWidgetExport/debug/WallpaperControl.MarketingWidgetExport.dll $website "$website\marketing\hero-widget-export\NEW-REVIEW-NAME" tools/MarketingWidgetExport/demo-snapshot.json
python "$website\marketing\hero-widget-export\build-review.py" NEW-REVIEW-NAME
```

The final Python command requires Pillow. It validates dimensions, alpha, compositing, bitmap margins, and exact lossless-WebP decoding, then generates all six background combinations per language and a self-contained HTML review. Output must be a **new directory below website/marketing/hero-widget-export/**; existing exports and paths in `public` are refused. Do not copy unapproved output to `public`.

The main product project compiles the small rendering seams only when explicitly passed `MarketingExport=true`. `--artifacts-path` keeps output separate from regular development binaries. The tool project refuses a missing marketing switch or missing artifacts path. The ordinary release retains its version and excludes export fields, render helpers, assembly marker and friend access.

## Renderer adapters

- Clock: calls the complete original `OnPaint` path on a transparent PArgb bitmap with a frozen time, omitting WinForms background clearing and TransparencyKey replacement. No handwritten clock rendering.
- System: original `RenderBitmap`, injected immutable demo snapshot, hardware-service field initialization omitted in export builds.
- Calendar: original ICS parser and `RenderBitmap`, fixed reference day, original fixture source ID/color. The fixture contains single-day events and a weekly recurrence; selection uses its upcoming occupied days. No HTTP client is constructed.
- Notes: original `RenderBitmap`, copied fictional v4 notes, injected frozen clock.
- Visitor mode: original `RenderBitmap`; inactive service with fail-closed persistence/playback delegates.

All bitmaps use a transparent eight-pixel perimeter in the internal build. Their origins are offset by minus eight pixels, so native widget positions/sizes do not change. This preserves drawing coverage beyond the old window rectangle. Checks verify all perimeter pixels are transparent. Manifest placements distinguish native rectangles from padded bitmap rectangles. Explicit `ZOrder` is back to front; current Layout A has no overlapping native widgets. Unsupported additionally enabled widgets cause an error rather than being silently omitted; add an adapter before extending this layout.

## Frozen content

`demo-snapshot.json` fixes 26 November 2026, 12:43:26, matching the original German clock. System values reproduce the visible German VM sample approximately (5% CPU, 37% RAM, 2.9/8.0 GB, C: 61/79 GB free). No host data is sampled. The English reference intentionally uses the same fixed clock/metrics; the historical English capture showed 12:44. The calendar color is taken from `Set-DemoLayout.ps1`. Update the snapshot and fixtures explicitly for future exports; no implicit current-date or live-data substitution is performed.

GDI+ renders the original paths, fonts, rounded panels and glow into premultiplied alpha. PNG encoding stores straight RGBA. True alpha changes the clock's appearance compared with the historical colour-key window, especially the perceived cyan glow. This is visible in the before/after review and requires visual acceptance. No chroma-key cleanup or screenshot cutouts are used. The existing native font pipeline uses AntiAliasGridFit/path text instead of ClearType subpixel text.

## Checks

Every export renders twice with newly constructed forms and providers; native pixels and placement manifests must match. A separate process should also reproduce the four requested PNGs and manifest byte for byte.

```powershell
dotnet build WallpaperControl/WallpaperControl.csproj -c Release --artifacts-path artifacts/hero01a-regular -p:NuGetAudit=false
./tools/MarketingWidgetExport/Test-Export.ps1 -ExporterDll artifacts/marketing-widget-export/bin/MarketingWidgetExport/debug/WallpaperControl.MarketingWidgetExport.dll -WebsiteRoot $website -ReviewDirectory "$website\marketing\hero-widget-export\2026-12-03" -RegularReleaseDll artifacts/hero01a-regular/bin/WallpaperControl/release/WallpaperControl.dll
```

`Snapshot-Production.ps1 -OutputPath NEW-FILE.json` reads production registry/file digests before and immediately after an export. It exports no registry values or personal data. Store snapshots only in ignored local `artifacts`. Logs/cache/deployment files are excluded; statistics/history files can still change naturally while the user's installed application is running. Do not stop or reconfigure that application to obtain a snapshot. Compare parsed JSON objects because hashtable key order is not meaningful.

The website's `docs/HERO_01A_REPORT.md` records generated files, QA results, limitations and the local gallery. HERO.01 remains paused until explicit media approval. No merge, push, installation or deployment is part of this tool.
