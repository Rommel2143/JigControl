# JIGControl.Web (Blazor)
Back: [[INDEX]]

**Blazor Server, .NET 10, Vertical Slice Architecture, Dapper + MySqlConnector, Fluent UI Blazor 4.14** (Office look, `OfficeColor.Excel` theme; header picker for System / Light / Dark, saved per browser as `jig-theme` in localStorage). Hosted on IIS at `https://jigmonitoring.ptrci.local` (port 443, self-signed certificate). Database: [[Database]].

## Layout
```
JIGControl.Web/
  Program.cs              DI, cookie + bearer auth, endpoint mapping
  Common/                 Db factory, claims helpers, Lookups, PhotoStorage, slice registration
  Components/             App (render-mode switch), Routes (AuthorizeRouteView), Layout (Office shell, theme picker)
  Database/00x_*.sql      migrations (see Database)
  Features/<Slice>/       one folder per feature: *Handler classes (Dapper SQL) + .razor page
    Auth       LoginPage (static SSR, writes cookie), /logout
    Admin      dashboard at / (KPIs, charts, section table) + SVG chart components
    Jigs       master list (cards / table), add/edit/delete, main photo, extra photos + PDFs, Request sticker
    Robots     Robot Attachments: own master list (not scanned, not in the JIG inventory), move JIG <-> Robot Attachment on the admin `/move` page
    Stickers   sticker requests: handlers, admin page /stickers, Excel export
    Scan       ScanJigHandler (used by the API)
    Inventory  scanned / missing per month + section
    Missing    unscanned JIGs for an inventory month, with last scan date
    NewJigs    admin: section x month grid of JIGs added + running totals
    Reports    section coverage, Excel exports
    Users      admin: list, add, reset password
    Account    name, change password
    Api        JSON API for the scanner
```
- Every class ending in `Handler` under `Features/` is registered scoped (`SliceRegistration`).
- Dapper maps `snake_case` → PascalCase (`DefaultTypeMap.MatchNamesWithUnderscores`).

## Routes
| Route | Slice | Access |
|---|---|---|
| `/login` | Auth (static SSR) | anonymous |
| `/` (also `/admin`) | Dashboard, all sections: plain-language hero (ring, pace badge, headline, sentence naming missing sections), 4 icon KPI cards with change vs last month, daily progress vs even pace, section tiles with mini rings (missing first), month by month: one card with the completion rate chart and a collapsible monthly table under it (starts collapsed; scanned, missing, completion %, new JIGs; click = open month), JIGs-by-section donut (7 largest colored, rest grouped as Other), master list by JIG status donut, top scanners with person icons (scan-status donut removed: the master list status is the current one) (`ProgressRing`, `BurnUpChart`, `MonthColumnsChart`, `DonutChart`, `MiniRing`, `Sparkline`) | signed in |
| `/jigs`, `/jigs/new`, `/jigs/{id}` | Jigs: cards by default (`JigCard`, 24 at a time + Show more), table via toggle or `?view=table`; section dropdown / `?section=`; JIG page has photos, documents and *Request sticker* | signed in; deletes admin-only ([[Risks]] #6) |
| `/inventory` | Inventory: section tabs (All sections + each section with scanned/expected and a red missing count or ✓; loads all sections once and filters in memory), scanned / not-scanned cards, scanned / missing tabs; `?section=` opens a section tab | signed in |
| `/missing` | Missing: icon cards (still missing, scanned, time left), section tiles with mini rings (click = filter), missing list; `?year=&month=&section=` | signed in |
| `/reports`, `/reports/export` | Reports: one simple table per section (missing first) + Export to Excel (ClosedXML) | signed in (`kind=new` admin) |
| `/stickers`, `/stickers/print`, `/stickers/export` | Sticker requests: Pending / Printed / Cancelled / All tabs with counts, section filter, search, **Print stickers** (label print page), bulk *Mark printed* / *Cancel* / *Reopen*, Excel export | **Admin role** |
| `/new-jigs` | NewJigs: icon cards, `CountColumnsChart` of new JIGs per month (click = list that month), section filter chips, section × month grid behind a toggle, list of the selected month | **Admin role** |
| `/users` | Users: role cards (All / Admins / Users, click = filter), search, list with initials avatar, name (shown in title case), username, role badge, a "⋯" actions menu per row with *Make admin* / *Remove admin* (`SetAdminHandler`: never your own role, never the last admin; the role claim is read at sign-in, so it applies at their next sign-in), *Reset password*; *Add user* opens the form at the top (new users are never admins) | **Admin role** |
| `/move` | Move items: move JIGs to Robot Attachments and back (pick direction, tick, confirm) | **Admin role** |
| `/account` | Account (name, password) | signed in |
| GET `/uploads/{**path}`, `/jig-photos/{jigId}` | photos and PDFs | signed in |
| POST `/logout` | Auth | signed in |

## JSON API (`/api`, `Features/Api/ApiEndpoints.cs`)
For the [[Scanner]]; same handlers as the pages. Bearer tokens (`AddBearerToken`, 12 h); a token issued with a section is a **station token** and is limited to that section everywhere below. Plain 401/404 for `/api` (no HTML error pages).

| Method & route | Auth | Purpose |
|---|---|---|
| `GET /api/lookups` | none | sections, JIG statuses, sticker reasons |
| `POST /api/auth/login` `{username, password, section?}` | none | `{accessToken, expiresIn, refreshToken}` |
| `GET /api/me` | bearer | user id, name, station section, admin |
| `POST /api/scans` `{qrCode, status}` | bearer | `ScanJigHandler` |
| `GET /api/sections/{s}/progress\|scans\|missing?year&month` | bearer | month progress, latest scans, unscanned JIGs |
| `GET /api/jigs`, `GET /api/jigs/{id}` | bearer | master list / one JIG with QR `TRCJIG|<id>` |
| `POST /api/jigs`, `PUT /api/jigs/{id}` | bearer | add (also creates a *New JIG* sticker request) / edit; duplicate control no → 409 |
| `POST /api/jigs/{id}/photo` (multipart `file`) | bearer | main photo → `{imageUrl}` |
| `GET`/`POST /api/jigs/{id}/attachments` (multipart `file`) | bearer | extra photos (max 4) and PDFs (max 5, 20 MB) |
| `POST /api/jigs/{id}/sticker-requests` `{reason, remarks?}` | bearer | `{request, alreadyPending}`; reasons: Damaged, Missing, Faded, Wrong info, Other |
| `GET /api/sticker-requests?status=&section=` | bearer | requests, newest first (max 500) |

## Sticker requests
`Features/Stickers/Stickers.cs`, table `jig_sticker_requests` (migration 003). Every new JIG gets a **New JIG** request automatically (`CreateJigHandler` → `StickerRequests.AddForNewJigAsync`, skipped quietly if migration 003 isn't run). People request more from the scanner or the JIG page; only one Pending request per JIG (asking again returns it). Admins work the list on `/stickers`: export for printing, then *Mark printed* (records who/when), *Cancel*, or *Reopen*. Deleting a JIG deletes its requests.

## Printing stickers (in the web app)
Admins print JIG QR stickers from the browser on the **RING 4012PLM+** label printer (300 dpi, 106 mm print width) through its Windows driver:
- `/stickers`: tick requests → **🖨 Print stickers (n)** opens `/stickers/print?jigs=<jig ids>` in a new tab, and a bar offers **Mark n printed** for exactly those Pending requests (*Did they print OK?*). The JIG page has a **Print sticker** link (admins) for reprinting any JIG.
- `/stickers/print` (`Features/Stickers/StickerPrintPage.razor`, admin, static SSR with `EmptyLayout`; `StickerLabelsHandler` in `StickerLabels.cs`): one label per printed page with the page size = label size (`@page { size: W H; margin: 0 }`), same content as before: QR `TRCJIG|<jig_id>` (QRCoder, ECC Q, 2-module quiet zone) as an **SVG path with `crispEdges`**, so modules stay sharp; control no (bold) and part code shrink to fit one line, part name wraps (3 lines max).
- Toolbar (screen only): label width × height, **columns** (1–4 labels across the liner, e.g. 2 for the two-column stock) with the **gap** between them, and top/right/bottom/left margins inside each label, all in mm (default 50 × 25, 1 column, gap 2, margins 2), saved per browser in `localStorage` (`jig-label-settings`). `wwwroot/labels.js` groups the labels into rows (one row = one printed page, page = columns × width + gaps by height, shown in the toolbar with a warning above the 106 mm print width), sets the sizes and fits text; `wwwroot/labels.css` the layout. A part-filled last row leaves its other labels blank.
- **Printing profiles**: the toolbar's *Profile* list holds named sets of all those sizes (e.g. "2-column 50 x 25 mm"). *Save* stores the current sizes under a name (suggested from the sizes; same name = update), picking a profile applies it, the list shows *(changed)* when the sizes were edited since, *Delete* removes it. Kept per browser in `localStorage` (`jig-label-profiles`), so set them up on the PC that prints. Print dialog: choose the RING, paper size = the page size shown, margins *None*, scale *100%*.
- Checked with headless Edge print-to-PDF: 1 column → one page per label at the configured size (50.1 × 25.1 mm); 2 columns, gap 3 → 3 labels on 2 pages of 103 × 25 mm.

## Printing stickers (PrintLabel, alternative)
Stickers can also be printed by the separate **PrintLabel** app (repo `D:\GIT Repos\SmallSticker`, VB.NET .NET Framework 4.7.2, QRCoder) on a **RING 4012PLM+** (thermal transfer, 300 dpi, 106 mm print width, RING "ALL" command language). Its *JIG Sticker* screen (`JIG/AddJig.vb`) **only prints sticker requests**; adding and editing JIGs happens in JIG Control.
- Reads the JIG tables as `jigmonitoring.*` (its connection still defaults to `trcsystem` for the other label types).
- **Connection**: straight to MySQL (MySql.Data), not through the JIG Control API. The connection string is `TrcSystem` in **`PrintLabel.exe.config`** (`App.config`), editable next to the installed exe without a rebuild; `Module1.connection()` falls back to the same string in code. It uses the server's **IPv4 address and port** (`server=192.168.14.20;port=3306;…;Connect Timeout=10`) because the name `PTI-027s` resolves to an IPv6 link-local address first, which fails from PCs in other VLANs ("Unable to connect to any of the specified MySQL hosts"). The PC needs TCP 3306 open to the server through the VLAN firewall (the web app and scanner only need HTTPS 443).
- Lists Pending requests (*All sections* or one section) with reason, remarks and requested time, all ticked.
- **Output** goes straight to the label printer's Windows driver (Seagull "RING 4012PLM+" driver) as a `PrintDocument`: one page per label at the configured label size. No Crystal Reports any more (`JigRPT.rpt`, `printJIG`, `jigDataset` were removed). Layout: QR `TRCJIG|<jig_id>` (ECC Q, 2-module quiet zone) on the left, drawn module by module in whole printer dots so it stays crisp; control no (bold, shrunk to fit), part code (one line, shrunk to fit down to 4 pt) and part name (wraps) on the right, vertically centred; text without anti-aliasing for the thermal head. *Print* sends to the printer; *Preview* uses the Windows print preview (which can also print).
- After printing it asks *"Did the stickers print OK?"* and marks those requests **Printed** (`handled_at` = now; `handled_by` empty because PrintLabel has no JIG Control login).
- **Sticker settings** per PC (`%LOCALAPPDATA%\PrintLabel\JigSticker.ini`): label printer (defaults to the first installed printer named "RING"), label width × height (default 50 × 25 mm), **columns across** (1–4, e.g. 2 for the two-column stock) with the **gap between** them (default 2 mm), and top/bottom/left/right margins inside each label (default 2 mm). Like the web page, one printed page = one row of labels (page = columns × width + gaps by height, shown under the boxes, red when wider than the 106 mm print width); a part-filled last row leaves its other labels blank.
- **Printing profiles** (`%LOCALAPPDATA%\PrintLabel\JigStickerProfiles.ini`, `[name]` sections): named sticker sizes (all of the above except the printer). *Save as…* stores the boxes under a name (suggested from the sizes; replacing another asks first), picking one in the list applies it and makes it the saved settings, the list shows *(changed)* after edits, *Delete* removes it. Separate from the web app's profiles (those live in the browser).
- Checked by calling the print code with a preview controller: 3 stickers at 2 columns, gap 3 → 2 pages of 103 × 25 mm with the labels side by side.
- Native "ALL" commands were not used because RING's ALL programming manual isn't public; with the manual, a raw-command path could be added.
- **Look**: the whole app uses JIG Control's green Office style. `Theme.vb` holds the colors and a `ThemedForm` base class that every form inherits. After a form's Load it adds a green header bar (screen title and subtitle, a close button on borderless forms) in place of the old big title labels and moves the content up. It also styles the controls: grey background, white card panels, green *Print/Generate* buttons, outlined other buttons, green grid headers, link-style *Select All*. Controls tagged `Theme.Keep` are left alone. The main menu (`printselect`) shows tiles with Segoe icons.
PrintLabel's changes (in the SmallSticker repo) are optional now that the web app prints.

## Robot Attachments
`Features/Robots/`, tables `robot_masterlist` + `robot_files` (migration 004, [[Database]]). Items recorded as JIGs that are really robot attachments: a separate master list with photos and PDFs, **never scanned and never counted** in the JIG inventory, missing lists, reports or dashboard.
- `/robots`, `/robots/new`, `/robots/{id}` (signed in; delete and remove files are admin-only): cards/table like the JIG list. All their photos and files live in **`wwwroot/uploads/robotattachments/{robot_id}/`**; old share photos via `/robot-photos/{id}` (not moved).
- **Files follow the item** (`Features/Robots/RobotFileRelocation.cs`): after a move is committed, `RelocateRobotFilesHandler` moves the files from `uploads/jigs/{jig_id}/` to `uploads/robotattachments/{robot_id}/` (and `RelocateJigFilesHandler` moves them back on *Move back*), file first, then the saved path (moved back if saving fails). A file not found on the machine doing the move keeps its old, still-working path; `RobotFileRelocationStartup` retries all of them **at startup in Production only** (a dev PC shares the database but not the server's files, so it must never rewrite paths).
- **Moving (admin) has one page: `/move`** (*Administration → Move items*, `Features/Robots/MoveItemsPage.razor`). Pick a direction (JIG → Robot Attachment, or Robot Attachment → JIG), filter by section / search, tick rows (or *Select all shown*), *Move n*, confirm. Since 2026-11-26 the JIG list, JIG page and Robot Attachment page have no move buttons.
- **JIG → Robot Attachment**: `MoveJigsToRobotsHandler` (one transaction) copies the rows (date added, status, photo kept; old id in `former_jig_id`), carries `jig_attachments` over to `robot_files` (files then moved to `uploads/robotattachments`, see above), cancels Pending sticker requests and deletes the `jig_masterlist` rows. Scan rows stay in `jig_inventory` but are no longer counted (every count joins `jig_masterlist`).
- **Robot Attachment → JIG** on `/move` (`MoveRobotsToJigsHandler`): an item that came from the JIG list gets its **old jig_id back** (old QR sticker and scan history work again); one added as a Robot Attachment gets a new id and a *New JIG* sticker request.
- Scanning an old sticker of a moved item answers "*X is a Robot Attachment, not a JIG … Not scanned.*" (`ScanJigHandler`).
- The scanner app and `/api` only see JIGs; Robot Attachments are web-only.

## JIG photos and documents
Main photo: `jig_masterlist.imageUrl` holds `/uploads/jigs/{jig_id}/{guid}.ext`, saved in **`wwwroot/uploads/jigs/{jig_id}/`** (`Common/PhotoStorage.cs`); uploading again replaces it. Extra photos and PDFs: `jig_attachments` (migration 002), same folder; PDFs are checked for the `%PDF` header. Everything is served only to signed-in users by `GET /uploads/{**path}`; `PhotoStorage.Resolve` only serves/deletes inside `wwwroot/uploads`. Old share photos are read via `/jig-photos/{jig_id}` from `PhotoStorage:LegacySharePath`.
`wwwroot/uploads` is git-ignored and excluded from publish (csproj `Content Remove`), so publishing never ships or overwrites photos — but *Delete existing files* in the publish profile would delete them. On IIS the app pool identity needs **Modify** on that folder:
```powershell
icacls "C:\websites\JigMonitoring\wwwroot\uploads" /grant "IIS AppPool\jigmonitoring:(OI)(CI)M"
```

## Setup
```bash
mysql ... jigmonitoring < JIGControl.Web/Database/001_jig_image_url.sql
mysql ... jigmonitoring < JIGControl.Web/Database/002_jig_attachments.sql
mysql ... jigmonitoring < JIGControl.Web/Database/003_jig_sticker_requests.sql
dotnet user-secrets --project JIGControl.Web set "ConnectionStrings:JigDb" "server=...;user id=...;password=...;database=jigmonitoring"
dotnet run --project JIGControl.Web   # http profile, port 5183
```

**Connection string.** Development reads `ConnectionStrings:JigDb` from user-secrets. The server (IIS runs as *Production*) reads it from **`JIGControl.Web/appsettings.Production.json`**, which is **git-ignored** (the GitHub repo is public) but included in `dotnet publish`. `appsettings.json` keeps `"JigDb": ""` and must never hold the password. On a fresh clone, create it again before publishing:
```json
{ "ConnectionStrings": { "JigDb": "server=...;user id=...;password=...;database=jigmonitoring" } }
```

## Risks
Plain-text passwords and reset-to-empty ([[Risks]] #2); upload checks ([[Risks]] #8). All SQL is parameterized.

Every page starts with a title and a one-line plain explanation (`.page-intro`). Shared look in `app.css`: icon KPI cards (`.kpi-card`, `.kpi-icon`), section tiles with `MiniRing`, `.filter-chip`, `.empty-state`, status pills, soft 12px cards; load animations respect reduced motion.
