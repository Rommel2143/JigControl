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
| `/jigs`, `/jigs/new`, `/jigs/{id}` | Jigs; section dropdown (All sections default), `?section=`; new JIG picks its section | signed in; Delete / Remove photo admin-only ([[Risks]] #6) |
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
| `conString` (hard-coded) | `MySqlConnectionFactory` reading `ConnectionStrings:JigDb` (user-secrets) |
| `Lookups` values | copied from WinForms combo boxes (sections, statuses) |

## JIG photo
One photo per JIG. Column **`jig_masterlist.imageUrl`** (nullable, see `Database/001_jig_image_url.sql`) holds the full path of the file on the share `\\ptif1-ds\SystemServer\Backup\BACKUP UPLOADS\JIGINVENTORY\{jig_id}\{guid}.ext` (`PhotoStorage:Path`). Uploading again replaces the photo and deletes the old file. Browsers cannot open UNC paths, so the app streams it via `/jig-photos/{jig_id}` and only serves/deletes files inside the share root. The account running the web app needs write access to the share.

## Setup
```bash
mysql ... trcsystem < JIGControl.Web/Database/001_jig_image_url.sql
dotnet user-secrets --project JIGControl.Web set "ConnectionStrings:JigDb" "server=...;user id=...;password=...;database=trcsystem"
dotnet run --project JIGControl.Web   # or the `jigcontrol-web` preview in .claude/launch.json (port 5183)
```

## Carried-over risks
Plain-text passwords and reset-to-empty are kept for compatibility with WinForms ([[Risks]] #2). All web SQL is parameterized (fixes [[Risks]] #3 in the web app only). Web-only issues: [[Risks]] #6–#8 (#6, #7 fixed).
