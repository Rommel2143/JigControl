# Graph Report - JIGControl  (2026-11-26)

## Corpus Check
- 104 files · ~42,169 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 6 file(s) not represented in the graph (top: (none) 3, .css 3)

## Summary
- 1256 nodes · 1899 edges · 152 communities (76 shown, 76 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 154 edges (avg confidence: 0.86)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b9a675bf`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Error.razor
- Components/_Imports.razor
- Task
- Web JIG Edit & Photo UI
- StationConfig
- NewJigs.cs
- InventoryPage.razor
- AdminDashboardPage.razor
- Web Users Admin Page
- MonthCardsHandler
- NewJigsPage.razor
- JigsForm
- Web Account Page
- DB Connection (Both Apps)
- Launch Settings
- StickerRequestsPage.razor
- MoveItemsPage.razor
- Web Reports Page
- Web Main Layout
- jig_inventory table
- Features/_Imports.razor
- JigAttachment
- MissingJigRow
- MissingPage.razor
- ApiEndpoints.MapApiEndpoints
- Vault Architecture Docs
- ScannerApi
- Reports.cs
- Stack & Excel Export
- JIGControl.Web (Blazor)
- Web Project & Packages
- AdminDashboard.cs
- Missing.cs
- User static session class (UserID, UserName, isAdmin, userSection)
- JigListPage.razor
- ServerTrust.CreateClient
- Reconnect Modal JS
- JIGControl.Web.Common
- Web Routing
- DonutChart.razor
- Login Flows (Both Apps)
- Web App Root
- ScannerApi.EnsureOkAsync
- JigItem
- Users.cs
- Vault Index
- Stickers.cs
- Minor Cluster 61
- ScanJig.cs
- Minor Cluster 63
- Minor Cluster 64
- Reporting flow (RDLC ReportViewer)
- dapper
- StickerPrintPage.razor
- StickerRequest
- subFrame (nav shell)
- Risk #3: SQL injection via string-interpolated queries
- ScannerApi.cs
- Jig
- RobotListPage.razor
- Operator
- BurnUpChart.razor
- RobotSummary.razor
- jig_inventory table
- NewJigRow
- MonthColumnsChart.razor
- JIGControl.Scanner
- jig_masterlist.imageUrl (001_jig_image_url.sql)
- JigCard.razor
- ProgressRing.razor
- Sparkline.razor
- ScannedRow
- Risk #4: Inconsistent error handling in dbQueries
- ChangePasswordHandler / UpdateProfileHandler
- ListJigsHandler / GetJigHandler / Create/Update/DeleteJigHandler
- ListScannedHandler
- SectionSummaryHandler
- AddUserHandler / ListUsersHandler / ResetPasswordHandler
- RobotEditPage.razor
- LoginUser
- IDbConnectionFactory
- labels.js
- MissingRow
- CountColumnsChart.razor
- StickerRequestRow
- RobotItem
- JIGControl.Web/Program.cs
- Row
- RobotFile
- PhotoStorage
- ScanRow
- SectionSummary
- JIGControl.Scanner (scanning station)
- MiniRing.razor

## God Nodes (most connected - your core abstractions)
1. `Task` - 82 edges
2. `JigsForm` - 30 edges
3. `JIGControl.Web.Common` - 29 edges
4. `ScannerApi` - 23 edges
5. `PhotoStorage` - 22 edges
6. `ScanForm` - 22 edges
7. `StickerRequestRow` - 19 edges
8. `RobotItem` - 16 edges
9. `StickerRequestDialog` - 16 edges
10. `JigEditForm` - 15 edges

## Surprising Connections (you probably didn't know these)
- `Code` --references--> `SessionExpiredException`  [INFERRED]
  docs/Scanner.md → JIGControl.Scanner/ScannerApi.cs
- `Layout` --references--> `SliceRegistration`  [INFERRED]
  docs/Web-App.md → JIGControl.Web/Common/SliceRegistration.cs
- `Scan rules (server side, `ScanJigHandler` via `POST /api/scans`)` --references--> `ScanJigHandler`  [INFERRED]
  docs/Scanner.md → JIGControl.Web/Features/Scan/ScanJig.cs
- `MySqlConnectionFactory (ConnectionStrings:JigDb user-secrets)` --semantically_similar_to--> `Database/conString.cs (hard-coded connection string)`  [INFERRED] [semantically similar]
  docs/Web-App.md → docs/Database.md
- `InserttoDB` --shares_data_with--> `jig_inventory table`  [INFERRED]
  docs/Flows.md → docs/Database.md

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Web JIG photo storage** — docs_web_app_uploadjigphotohandler, docs_web_app_photostorage, docs_web_app_jigphotoendpoints, docs_database_imageurl_column, docs_risks_photo_upload_content_trust [INFERRED 0.85]

## Communities (152 total, 76 thin omitted)

### Community 0 - "Error.razor"
Cohesion: 0.50
Nodes (3): OnInitialized, PageTitle, System.Diagnostics

### Community 1 - "Components/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

### Community 3 - "Task"
Cohesion: 0.08
Nodes (11): JigAttachments, Item, RelocateResult, RelocateRobotFilesHandler, MoveJigsToRobotsHandler, MoveResult, QrSvg, StickerLabel (+3 more)

### Community 7 - "Web JIG Edit & Photo UI"
Cohesion: 0.05
Nodes (27): JigAttachment, DeleteAsync, OnAttachmentsUploadedAsync, OnParametersSetAsync, OnPhotoUploadedAsync, AuthenticationState, ChildContent, FluentAnchor (+19 more)

### Community 8 - "StationConfig"
Cohesion: 0.21
Nodes (7): StationConfig, ApiUrl, CertificateThumbprint, LocalPath, PinnedThumbprint, SavePath, Section

### Community 9 - "NewJigs.cs"
Cohesion: 0.46
Nodes (5): ListNewJigsHandler, NewJigDashboard, NewJigDashboardHandler, NewJigYear, SectionNewJigs

### Community 11 - "InventoryPage.razor"
Cohesion: 0.09
Nodes (19): FluentAnchor, FluentDataGrid, FluentDivider, FluentIcon, FluentNumberField, FluentPaginator, FluentTab, FluentTabs (+11 more)

### Community 12 - "AdminDashboardPage.razor"
Cohesion: 0.08
Nodes (21): BurnUpChart, DonutChart, FluentCard, Bar, Delta, LoadAsync, MissingUrl, OnInitializedAsync (+13 more)

### Community 13 - "Web Users Admin Page"
Cohesion: 0.10
Nodes (15): AuthenticationState, FluentButton, FluentProgressRing, FluentSearch, FluentTextField, AddAsync, DisplayName, Initials (+7 more)

### Community 17 - "NewJigsPage.razor"
Cohesion: 0.08
Nodes (21): CountColumnsChart, LoadYearAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentIcon (+13 more)

### Community 18 - "JigsForm"
Cohesion: 0.05
Nodes (19): JIGControl.Scanner.Forms, JigEditForm, Expired, Saved, JigsForm, Expired, Selected, LoginForm (+11 more)

### Community 20 - "Web Account Page"
Cohesion: 0.14
Nodes (10): ChangePasswordAsync, OnInitializedAsync, AuthenticationState, FluentButton, FluentCard, FluentStack, FluentTextField, PageTitle (+2 more)

### Community 22 - "DB Connection (Both Apps)"
Cohesion: 0.18
Nodes (10): IDbConnectionFactory, MainLayout, Database/conString.cs (hard-coded connection string), MySQL server PTI-027s, DB trcsystem, Risk #1: Hard-coded DB credentials, Feature *Handler classes (Dapper SQL), Lookups (sections, statuses), MySqlConnectionFactory (ConnectionStrings:JigDb user-secrets) (+2 more)

### Community 23 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 25 - "StickerRequestsPage.razor"
Cohesion: 0.06
Nodes (27): CountFor, LoadAsync, MarkJustPrintedAsync, OnInitializedAsync, AuthenticationState, FluentAnchor, FluentButton, FluentCheckbox (+19 more)

### Community 26 - "MoveItemsPage.razor"
Cohesion: 0.10
Nodes (17): FluentCheckbox, FluentSelect, Item, JIGControl.Web.Features.Jigs, ClearSelection, Item, LoadAsync, MoveAsync (+9 more)

### Community 28 - "Web Reports Page"
Cohesion: 0.17
Nodes (10): LoadAsync, OnInitializedAsync, FluentAnchor, FluentDivider, FluentNumberField, FluentProgressRing, FluentSelect, PageTitle (+2 more)

### Community 29 - "Web Main Layout"
Cohesion: 0.11
Nodes (18): AntiforgeryToken, AuthorizeView, FluentDesignTheme, FluentDialogProvider, FluentMenu, FluentMenuItem, FluentMenuProvider, FluentMessageBarProvider (+10 more)

### Community 30 - "jig_inventory table"
Cohesion: 0.29
Nodes (7): jig_inventory table, jig_masterlist table, Missing JIG = existed by the 1st, no scan row that month, trc_user.jig_users table, InserttoDB, Risk #2: Plain-text passwords; ResetPassword sets empty, ListMissingHandler

### Community 31 - "Features/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

### Community 32 - "JigAttachment"
Cohesion: 0.20
Nodes (10): JigAttachment, AttachmentId, FileUrl, IsImage, JigId, Kind, OriginalName, SizeBytes (+2 more)

### Community 33 - "MissingJigRow"
Cohesion: 0.20
Nodes (10): MissingJigRow, ControlNo, DateAdded, JigId, LastScanned, LastScanStatus, Partcode, Partname (+2 more)

### Community 34 - "MissingPage.razor"
Cohesion: 0.07
Nodes (25): Bar, LoadAsync, OnInitializedAsync, FluentAnchor, FluentDataGrid, FluentDivider, FluentIcon, FluentNumberField (+17 more)

### Community 36 - "ApiEndpoints.MapApiEndpoints"
Cohesion: 0.06
Nodes (19): JIGControl.Web.Features.Api, AppClaims, ClaimsPrincipalExtensions, ExcelExport, Lookups, ApiEndpoints, ApiError, ApiJig (+11 more)

### Community 37 - "Vault Architecture Docs"
Cohesion: 0.22
Nodes (7): Architecture, Database, Web Excel export (/reports/export), Web JIG photo upload flow, Graphify knowledge graph, Risk #6: Web JIG delete not admin-gated, Risks & Findings

### Community 38 - "ScannerApi"
Cohesion: 0.23
Nodes (4): ApiError, ScannerApi, Section, TokenResponse

### Community 39 - "Reports.cs"
Cohesion: 0.13
Nodes (11): JIGControl.Web.Features.Reports, JIGControl.Web.Features.NewJigs, MonthCard, Percentage, ScanMonth, ScanYear, TotalMaster, TotalScanned (+3 more)

### Community 40 - "Stack & Excel Export"
Cohesion: 0.20
Nodes (10): Blazor Server web app (JIGControl.Web, .NET 10), ClosedXML (Excel export), Dapper 2.1.89, Fluent UI Blazor 4.14.5, Guna.UI2 2.0.4.7, JIGControl system (QC JIG tracking), Microsoft.Reporting.WinForms (RDLC), MySql.Data 9.7 (+2 more)

### Community 41 - "JIGControl.Web (Blazor)"
Cohesion: 0.22
Nodes (6): Carried-over risks, JIG photos, JIGControl.Web (Blazor), Layout, Setup, SliceRegistration

### Community 42 - "Web Project & Packages"
Cohesion: 0.15
Nodes (11): net10.0, net10.0-windows, JIGControl.Scanner, ClosedXML (0.105.1), Dapper (2.1.89), Microsoft.FluentUI.AspNetCore.Components (4.14.5), Microsoft.FluentUI.AspNetCore.Components.Icons (4.14.5), MySqlConnector (2.6.2) (+3 more)

### Community 43 - "AdminDashboard.cs"
Cohesion: 0.36
Nodes (9): AdminActivity, AdminDashboardHandler, DayActivity, LabelCount, MonthTrend, Missing, Percentage, ScannerActivity (+1 more)

### Community 44 - "Missing.cs"
Cohesion: 0.29
Nodes (6): JIGControl.Web.Features.Missing, MissingBySectionHandler, MissingJigsHandler, SectionMissing, Percentage, Scanned

### Community 46 - "JigListPage.razor"
Cohesion: 0.10
Nodes (19): JigCard, LoadAsync, NewJig, OnInitializedAsync, OpenRow, FluentAnchor, FluentButton, FluentDataGrid (+11 more)

### Community 48 - "Reconnect Modal JS"
Cohesion: 0.32
Nodes (6): handleReconnectStateChanged(), reconnectModal, resumeButton, retry(), retryButton, retryWhenDocumentBecomesVisible()

### Community 49 - "JIGControl.Web.Common"
Cohesion: 0.20
Nodes (6): JIGControl.Web.Features.Jigs, AddJigAttachmentHandler, ListJigAttachmentsHandler, RemoveJigAttachmentHandler, JigExportEndpoints, FluentIcon

### Community 51 - "Web Routing"
Cohesion: 0.29
Nodes (6): AuthorizeRouteView, FocusOnNavigate, Found, NotAuthorized, RedirectToLogin, Router

### Community 52 - "DonutChart.razor"
Cohesion: 0.25
Nodes (7): F, OnParametersSet, Order, LabelCount, Segment, Slot, Segment

### Community 53 - "Login Flows (Both Apps)"
Cohesion: 0.33
Nodes (5): Login flow (WinForms), User.getUser (plain-text compare), Web login flow (/login -> cookie jigcontrol.auth), AuthEndpoints.BuildPrincipal, LoginHandler

### Community 54 - "Web App Root"
Cohesion: 0.33
Nodes (5): HeadOutlet, ImportMap, ReconnectModal, ResourcePreloader, Routes

### Community 56 - "JigItem"
Cohesion: 0.20
Nodes (10): JigItem, ControlNo, ImageUrl, JigId, Partcode, Partname, PhotoSrc, Section (+2 more)

### Community 58 - "Users.cs"
Cohesion: 0.33
Nodes (6): UserRow, Admin, Firstname, Lastname, UserId, Username

### Community 59 - "Vault Index"
Cohesion: 0.50
Nodes (4): JIGControl — Vault Index, Modules, Stack, Start here

### Community 60 - "Stickers.cs"
Cohesion: 0.15
Nodes (8): JIGControl.Web.Features.Stickers, StickerEndpoints, StickerLabelsHandler, ListStickerRequestsHandler, RequestStickerHandler, SetStickerStatusHandler, StickerRequestCountsHandler, StickerRequestResult

### Community 61 - "Minor Cluster 61"
Cohesion: 0.67
Nodes (3): Graph god nodes (ReportDataset, JIGInventory, subFrame, AddJIG, ManageJIG, manageOtherUser), graphify query/path/explain/update commands, graphify-out outputs (graph.html, graph.json, GRAPH_REPORT.md)

### Community 62 - "ScanJig.cs"
Cohesion: 0.40
Nodes (4): JIGControl.Web.Features.Scan, Scan rules (server side, `ScanJigHandler` via `POST /api/scans`), ScanJigHandler, ScanResult

### Community 69 - "dapper"
Cohesion: 0.20
Nodes (6): JIGControl.Web.Features.Auth, JIGControl.Web.Features.Account, ChangePasswordHandler, UpdateProfileHandler, LoginHandler, ListJigsHandler

### Community 71 - "StickerPrintPage.razor"
Cohesion: 0.29
Nodes (5): HeadContent, OnInitializedAsync, PageTitle, route:/stickers/print, StickerLabel

### Community 72 - "StickerRequest"
Cohesion: 0.17
Nodes (12): StickerRequest, ControlNo, HandledAt, JigId, Partcode, Partname, Reason, Remarks (+4 more)

### Community 73 - "subFrame (nav shell)"
Cohesion: 0.22
Nodes (9): Login (dialog), MainFrame, Program.Main, subFrame (nav shell), Auto-update, Flows, Login, Reporting (+1 more)

### Community 75 - "ScannerApi.cs"
Cohesion: 0.20
Nodes (3): Progress, ScanResult, StickerRequestResult

### Community 76 - "Jig"
Cohesion: 0.22
Nodes (9): Jig, ControlNo, JigId, Partcode, Partname, QrCode, Section, Status (+1 more)

### Community 77 - "RobotListPage.razor"
Cohesion: 0.05
Nodes (36): DataAnnotationsValidator, EditForm, FluentMessageBar, InputText, OnInitialized, OnInitialized, PageTitle, SignInAsync (+28 more)

### Community 78 - "Operator"
Cohesion: 0.25
Nodes (5): Operator, DisplayName, IsAdmin, UserId, Username

### Community 82 - "BurnUpChart.razor"
Cohesion: 0.22
Nodes (8): DayActivity, AreaPath, F, LinePath, OnParametersSet, Pace, X, Y

### Community 84 - "RobotSummary.razor"
Cohesion: 0.22
Nodes (8): JIGControl.Web.Features.Admin, F, OnParametersSet, Pct, DonutChart, FluentCard, RobotItem, LabelCount

### Community 85 - "jig_inventory table"
Cohesion: 0.47
Nodes (5): QR code format TRCJIG|<jig_id>, JIGQueries.InsertJIG, Monthly JIG scan, Web scan flow (/scan), ScanJigHandler

### Community 86 - "NewJigRow"
Cohesion: 0.25
Nodes (8): NewJigRow, ControlNo, DateAdded, JigId, Partcode, Partname, Section, Status

### Community 87 - "MonthColumnsChart.razor"
Cohesion: 0.25
Nodes (7): ColClass, Column, F, Short, X, Y, MonthTrend

### Community 88 - "JIGControl.Scanner"
Cohesion: 0.33
Nodes (3): JIGControl.Scanner, Program, Lookups

### Community 89 - "jig_masterlist.imageUrl (001_jig_image_url.sql)"
Cohesion: 0.29
Nodes (6): jig_masterlist.imageUrl (001_jig_image_url.sql), Risk #7: Antiforgery not enforced on minimal-API form posts, Risk #8: Photo upload trusts browser contentType/extension, JigPhotoEndpoints (/jig-photos/{jig_id}), PhotoStorage (share root, IsInside), UploadJigPhotoHandler

### Community 94 - "ScannedRow"
Cohesion: 0.11
Nodes (17): JIGControl.Web.Features.Inventory, ListMissingHandler, ListScannedHandler, MissingRow, ControlNo, JigId, Partcode, Partname (+9 more)

### Community 120 - "RobotEditPage.razor"
Cohesion: 0.06
Nodes (26): DeleteAsync, OnFilesUploadedAsync, OnParametersSetAsync, OnPhotoUploadedAsync, AuthenticationState, ChildContent, FluentAnchor, FluentButton (+18 more)

### Community 137 - "LoginUser"
Cohesion: 0.33
Nodes (6): LoginUser, Admin, Firstname, Lastname, UserId, Username

### Community 138 - "IDbConnectionFactory"
Cohesion: 0.13
Nodes (20): JIGControl.Web.Features.Users, CreateJigHandler, DeleteJigHandler, GetJigHandler, UpdateJigHandler, AddRobotFileHandler, CreateRobotHandler, DeleteRobotHandler (+12 more)

### Community 139 - "labels.js"
Cohesion: 0.24
Nodes (3): apply(), arrange(), fit()

### Community 140 - "MissingRow"
Cohesion: 0.33
Nodes (6): MissingRow, ControlNo, LastScanned, Partcode, Partname, Status

### Community 141 - "CountColumnsChart.razor"
Cohesion: 0.33
Nodes (5): Column, F, OnParametersSet, X, Y

### Community 142 - "StickerRequestRow"
Cohesion: 0.13
Nodes (15): StickerRequestRow, ControlNo, HandledAt, HandledBy, JigId, Partcode, Partname, QrCode (+7 more)

### Community 143 - "RobotItem"
Cohesion: 0.17
Nodes (12): RobotItem, ControlNo, FormerJigId, ImageUrl, MovedAt, Partcode, Partname, PhotoSrc (+4 more)

### Community 144 - "JIGControl.Web/Program.cs"
Cohesion: 0.13
Nodes (8): JIGControl.Web.Features.Robots, JIGControl.Web.Common, IDbConnectionFactory, MySqlConnectionFactory, Passwords, UploadRelocation, JIGControl.Web.Features.Stickers, MySqlConnector

### Community 145 - "Row"
Cohesion: 0.12
Nodes (12): RobotFileRelocationStartup, MoveRobotsToJigsHandler, Row, ControlNo, FormerJigId, ImageUrl, Partcode, Partname (+4 more)

### Community 146 - "RobotFile"
Cohesion: 0.20
Nodes (10): RobotFile, FileId, FileUrl, IsImage, Kind, OriginalName, RobotId, SizeBytes (+2 more)

### Community 147 - "PhotoStorage"
Cohesion: 0.24
Nodes (5): PhotoStorage, UploadsRoot, RemoveJigPhotoHandler, UploadJigPhotoHandler, RelocateJigFilesHandler

### Community 148 - "ScanRow"
Cohesion: 0.33
Nodes (6): ScanRow, ControlNo, InventoryStatus, Partname, Timestamp, User

### Community 149 - "SectionSummary"
Cohesion: 0.33
Nodes (6): SectionSummary, Percentage, Scanned, Section, TotalJig, TotalMissing

### Community 150 - "JIGControl.Scanner (scanning station)"
Cohesion: 0.67
Nodes (3): JIGControl.Scanner (scanning station), Screens, Setup (per PC)

## Knowledge Gaps
- **444 isolated node(s):** `route:/users`, `FluentButton`, `FluentTextField`, `UserRow`, `PageTitle` (+439 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 761 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **76 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Task` connect `Task` to `ApiEndpoints.MapApiEndpoints`, `ScannerApi`, `StationConfig`, `NewJigs.cs`, `ScannerApi.cs`, `AdminDashboard.cs`, `Web Users Admin Page`, `Operator`, `ServerTrust.CreateClient`, `JigsForm`, `PhotoStorage`, `ScannerApi.EnsureOkAsync`?**
  _High betweenness centrality (0.242) - this node is a cross-community bridge._
- **What connects `route:/users`, `FluentButton`, `FluentTextField` to the rest of the system?**
  _444 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Components/_Imports.razor` be split into smaller, more focused modules?**
  _Cohesion score 0.14285714285714285 - nodes in this community are weakly interconnected._
- **Why does `JIGControl.Web.Common` connect `JIGControl.Web/Program.cs` to `Components/_Imports.razor`, `ApiEndpoints.MapApiEndpoints`, `dapper`, `Reports.cs`, `JIGControl.Web (Blazor)`, `IDbConnectionFactory`, `NewJigs.cs`, `Missing.cs`, `RobotListPage.razor`, `JIGControl.Web.Common`, `PhotoStorage`, `Stickers.cs`, `ScanJig.cs`, `Features/_Imports.razor`?**
  _High betweenness centrality (0.104) - this node is a cross-community bridge._
- **Should `Task` be split into smaller, more focused modules?**
  _Cohesion score 0.08270676691729323 - nodes in this community are weakly interconnected._
- **Why does `MySqlConnector` connect `JIGControl.Web/Program.cs` to `ApiEndpoints.MapApiEndpoints`, `IDbConnectionFactory`, `JIGControl.Web.Common`, `RobotEditPage.razor`, `Stickers.cs`, `ScanJig.cs`?**
  _High betweenness centrality (0.048) - this node is a cross-community bridge._
- **Should `Web JIG Edit & Photo UI` be split into smaller, more focused modules?**
  _Cohesion score 0.05263157894736842 - nodes in this community are weakly interconnected._