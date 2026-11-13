# JIGControl.Web (Blazor)
Back: [[INDEX]]

Web version of the WinForms app. **Blazor Server, .NET 10, Vertical Slice Architecture, Dapper + MySqlConnector, Fluent UI Blazor 4.14 (Office look, `OfficeColor.Excel` theme; header picker for System / Light / Dark, saved per browser as `jig-theme` in localStorage)**. Same database as WinForms; see [[Database]].

## Layout
```
JIGControl.Web/
  Program.cs              DI, cookie auth, endpoint mapping
  Common/                 Db factory, claims helpers, Lookups, PhotoStorage, slice registration
  Components/             App (render-mode switch), Routes (AuthorizeRouteView), Layout (Office shell)
  Database/001_jig_image_url.sql   adds jig_masterlist.imageUrl
  Database/002_jig_attachments.sql  adds jig_attachments (extra photos + PDFs)
  Features/<Slice>/       one folder per feature: *Handler classes (Dapper SQL) + .razor page
    Auth       LoginPage (static SSR, writes cookie), /logout
    Dashboard  KPIs + month cards
    Jigs       master list grid, add/edit/delete, **photo upload**, one per JIG (/jig-photos/{jig_id})
    Scan       QR scan → jig_inventory (same rules as JIGQueries.InsertJIG)
    Inventory  scanned / missing per month + section
    Missing    unscanned JIGs for an inventory month, per section or all, with last scan date
    Admin      admin dashboard: plant KPIs, section table (links to /missing), scans per day, scanners, status breakdowns
    NewJigs    admin page: section x month grid of JIGs added + running totals, click a cell for the list
    Reports    section coverage, Excel export (/reports/export?kind=scanned|missing|summary|new|missing-all; `missing-all` takes `&section=` (empty = all); `new` is admin-only and takes `&section=` (empty = all))
    Users      admin: list, add, reset password
    Account    section switch, name, change password
```
- Slices are wired automatically: every class ending in `Handler` under `Features/` is registered scoped (`SliceRegistration`).
- Dapper maps `snake_case` → PascalCase (`DefaultTypeMap.MatchNamesWithUnderscores`).
- User section lives in the auth cookie (claim `section`), so changing it is a form post that re-issues the cookie.

## Routes
| Route | Slice | Access |
|---|---|---|
| `/login` | Auth (static SSR, `ExcludeFromInteractiveRouting`) | anonymous |
| `/` (also `/admin`) | Dashboard, all sections (`AdminDashboardHandler` + `MissingBySectionHandler`): coverage ring with pace forecast, cumulative progress chart, coverage-by-month columns (click = open month), top scanners, section table, status donuts. Charts are SVG components in `Features/Admin` (`ProgressRing`, `BurnUpChart`, `MonthColumnsChart`, `DonutChart`, `Sparkline`) colored by `.viz` tokens in `app.css` | signed in |
| `/missing` | Missing (`MissingJigsHandler`, `MissingBySectionHandler`); accepts `?year=&month=&section=` | signed in |
| `/jigs`, `/jigs/new`, `/jigs/{id}` | Jigs; card grid by default (`JigCard`: photo, status pill, section, control no, part, updated; 24 at a time + Show more), table via the view toggle or `?view=table`; section dropdown (All sections default), `?section=`; new JIG picks its section | signed in; Delete / Remove photo admin-only ([[Risks]] #6) |
| `/new-jigs` | NewJigs (`NewJigDashboardHandler`, `ListNewJigsHandler`) | **Admin role** |
| `/inventory` | Inventory (`ListScannedHandler`, `ListMissingHandler`); section dropdown, `?section=`, exports pass `| `/inventory` | Inventory (`ListScannedHandler`, `ListMissingHandler`) | signed in |section=` | signed in |
| `/reports`, `/reports/export` | Reports (`SectionSummaryHandler`, ClosedXML) | signed in |
| `/users` | Users | **Admin role** |
| `/account` | Account (name, password) | signed in |
| GET `/jig-photos/{jigId}` | Jigs (`JigPhotoEndpoints`) | signed in |
| POST `/logout` | Auth | signed in |

## JSON API (`/api`, `Features/Api/ApiEndpoints.cs`)
For desktop clients ([[Scanner]]); reuses the same handlers as the pages. Auth = ASP.NET Core bearer tokens (`AddBearerToken`, 12 h, no extra package); the site keeps cookie auth. HTML status-code pages are skipped for `/api`, so clients get plain 401/404.

| Method & route | Auth | Purpose |
|---|---|---|
| `GET /api/lookups` | none | sections + JIG statuses |
| `POST /api/auth/login` `{username, password, section?}` | none | returns `{accessToken, expiresIn, refreshToken}`; a token with a section is a **station token** |
| `GET /api/me` | bearer | user id, name, station section, admin |
| `POST /api/scans` `{qrCode, status}` | bearer | `ScanJigHandler`; station tokens can only scan their section |
| `GET /api/sections/{s}/progress?year&month` | bearer | expected / scanned / missing (`MissingBySectionHandler`) |
| `GET /api/sections/{s}/scans?year&month&limit` | bearer | latest scans (`ListScannedHandler`) |
| `GET /api/sections/{s}/missing?year&month` | bearer | unscanned JIGs + last scan (`MissingJigsHandler`) |
| `GET /api/jigs?section=` | bearer | JIG master list (`ListJigsHandler`); a station token always gets its own section |
| `GET /api/jigs/{id}` | bearer | one JIG with its QR code `TRCJIG|<id>`; 404 if outside the station's section |
| `POST /api/jigs {controlNo, partcode, partname, section?}` | bearer | add a JIG (`CreateJigHandler`); station tokens add to their own section; duplicate control no → 409 |
| `PUT /api/jigs/{id} {controlNo, partcode, partname, status}` | bearer | edit a JIG (`UpdateJigHandler`); only JIGs in the station's section. Delete and photos stay on the web (admin) |
| `POST /api/jigs/{id}/photo` (multipart, `file`) | bearer | upload/replace the JIG photo into `wwwroot/uploads/jigs/{id}/`; JPG/PNG/WEBP/GIF up to 10 MB; station tokens only for their section; returns `{imageUrl}` |
| `GET /api/jigs/{id}/attachments`, `POST /api/jigs/{id}/attachments` (multipart, `file`) | bearer | list / add extra photos (max 4) and PDFs (max 5, 20 MB); station tokens only for their section |

Call with `Authorization: Bearer <accessToken>`. Serve the site over HTTPS outside the LAN — tokens and passwords travel in the request ([[Risks]] #10).

## WinForms ↔ Web map
| WinForms | Web slice / handler |
|---|---|
| `Login` + `User.getUser` | `LoginHandler` → `AuthEndpoints.BuildPrincipal` (claims: id, name, given name, Admin role; `section` only on scanner station tokens) |
| `User.userSection` / `Settings.Default.Section` | none on the web — pages pick a section with a dropdown; scanner stations lock it in station settings ([[Scanner]]) |
| `JIGQueries.InsertJIG` | `ScanJigHandler` (duplicate → `MySqlErrorCode.DuplicateKeyEntry`) |
| `AddJIG` / `ManageJIG` | `ListJigsHandler`, `GetJigHandler`, `Create/Update/DeleteJigHandler` |
| `JIGInventory` grids | `ListScannedHandler`, `ListMissingHandler` |
| `printGraph` / `Dashboard` cards | `SectionSummaryHandler` / `MonthCardsHandler` |
| `AddUser`, `manageOtherUser` | `AddUserHandler`, `ListUsersHandler`, `ResetPasswordHandler` |
| `changePassword`, `changeCredentials` | `ChangePasswordHandler`, `UpdateProfileHandler` |
| `conString` (hard-coded) | `MySqlConnectionFactory` reading `ConnectionStrings:JigDb` (user-secrets in Development, git-ignored `appsettings.Production.json` on the server) |
| `Lookups` values | copied from WinForms combo boxes (sections, statuses) |

## JIG photo
One photo per JIG. Column **`jig_masterlist.imageUrl`** (nullable, see `Database/001_jig_image_url.sql`) holds the web path `/uploads/jigs/{jig_id}/{guid}.ext`; the file is saved in **`wwwroot/uploads/jigs/{jig_id}/`** (`Common/PhotoStorage.cs`). Uploading again replaces the photo and deletes the old file. Photos are served only to signed-in users by `GET /uploads/{**path}` (not as public static files), and `PhotoStorage.Resolve` only serves/deletes files inside `wwwroot/uploads`. Upload from the web JIG page, or `POST /api/jigs/{id}/photo` (multipart, field `file`). `wwwroot/uploads` is git-ignored and excluded from publish (csproj `Content Remove`), so a publish never ships or overwrites photos — but a publish with *Delete existing files* would delete them. On IIS the app pool identity (`IIS AppPool<pool>`) needs **Modify** on that folder. Older rows may still hold a full share path; those are read through `/jig-photos/{jig_id}` from `PhotoStorage:LegacySharePath`.

**Extra photos and PDFs** (`Features/Jigs/JigAttachments.cs`, table `jig_attachments` from `Database/002_jig_attachments.sql`): besides the main photo, up to **4 extra photos** (10 MB each) and **5 PDF documents** (20 MB each, checked for the `%PDF` header) per JIG, stored in the same `wwwroot/uploads/jigs/{jig_id}/` folder and served by the same signed-in `/uploads/...` route (PDFs open in the browser). The JIG page shows a *More photos* gallery and a *Documents* list; removing is admin-only like the main photo, and deleting a JIG deletes its attachments. Until migration 002 is run the page shows a note and uploads return a clear error. API: `GET`/`POST /api/jigs/{id}/attachments` (field `file`; kind follows the file type).

## Setup
```bash
mysql ... jigmonitoring < JIGControl.Web/Database/001_jig_image_url.sql
mysql ... jigmonitoring < JIGControl.Web/Database/002_jig_attachments.sql
dotnet user-secrets --project JIGControl.Web set "ConnectionStrings:JigDb" "server=...;user id=...;password=...;database=jigmonitoring"
dotnet run --project JIGControl.Web   # or the `jigcontrol-web` preview in .claude/launch.json (port 5183)
```

**Connection string.** Development reads `ConnectionStrings:JigDb` from user-secrets. The server (IIS runs as *Production*) reads it from **`JIGControl.Web/appsettings.Production.json`**, which is **git-ignored** (the GitHub repo is public) but included in `dotnet publish`, so publishing ships it to the server. `appsettings.json` keeps `"JigDb": ""` and must never hold the password. On a fresh clone, create `appsettings.Production.json` again before publishing:
```json
{ "ConnectionStrings": { "JigDb": "server=...;user id=...;password=...;database=jigmonitoring" } }
```

## Carried-over risks
Plain-text passwords and reset-to-empty are kept for compatibility with WinForms ([[Risks]] #2). All web SQL is parameterized (fixes [[Risks]] #3 in the web app only). Web-only issues: [[Risks]] #6–#8 (#6, #7 fixed).
