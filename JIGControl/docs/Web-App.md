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
| `/` (also `/admin`) | Dashboard, all sections: coverage ring + pace forecast, cumulative progress, coverage by month (click = open month), top scanners, section table, status donuts (`ProgressRing`, `BurnUpChart`, `MonthColumnsChart`, `DonutChart`, `Sparkline`) | signed in |
| `/jigs`, `/jigs/new`, `/jigs/{id}` | Jigs: cards by default (`JigCard`, 24 at a time + Show more), table via toggle or `?view=table`; section dropdown / `?section=`; JIG page has photos, documents and *Request sticker* | signed in; deletes admin-only ([[Risks]] #6) |
| `/inventory` | Inventory: scanned / missing tabs; section dropdown, `?section=` | signed in |
| `/missing` | Missing; `?year=&month=&section=` | signed in |
| `/reports`, `/reports/export` | Reports (ClosedXML) | signed in (`kind=new` admin) |
| `/stickers`, `/stickers/export` | Sticker requests: Pending / Printed / Cancelled / All tabs with counts, section filter, search, bulk *Mark printed* / *Cancel* / *Reopen*, Excel export for printing | **Admin role** |
| `/new-jigs` | NewJigs | **Admin role** |
| `/users` | Users | **Admin role** |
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

## Printing stickers (PrintLabel)
Stickers are printed by the separate **PrintLabel** app (repo `D:GIT ReposSmallSticker`, VB.NET .NET Framework 4.7.2, Crystal Reports `JIG/JIGrpt.rpt`, QRCoder). Its *JIG Sticker* screen (`JIG/AddJig.vb`) **only prints sticker requests**; adding and editing JIGs happens in JIG Control.
- Reads the JIG tables as `jigmonitoring.*` (its connection still defaults to `trcsystem` for the other label types).
- Lists Pending requests (*All sections* or one section) with reason, remarks and requested time, all ticked. *Print* sends straight to the printer; *Preview* opens the Crystal viewer. The sticker itself is unchanged: QR `TRCJIG|<jig_id>` + control no, part code, part name.
- After printing (or closing the preview) it asks *"Did the stickers print OK?"* and marks those requests **Printed** (`handled_at` = now; `handled_by` empty because PrintLabel has no JIG Control login).
- **Sticker settings** per PC (`%LOCALAPPDATA%PrintLabelJigSticker.ini`): printer, sticker width × height in mm (0 × 0 = the report's own size) and top/bottom/left/right margins in mm, applied with `PrintOptions.CopyFrom` / `ApplyPageMargins`. Until *Save settings* is pressed nothing is applied, so stickers print exactly as designed.
The `/stickers` page shows a hint pointing to PrintLabel.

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
