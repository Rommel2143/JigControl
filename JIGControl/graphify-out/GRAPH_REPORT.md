# Graph Report - JIGControl  (2026-11-26)

## Corpus Check
- 104 files · ~45,088 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 6 file(s) not represented in the graph (top: (none) 3, .css 3)

## Summary
- 1297 nodes · 2005 edges · 155 communities (79 shown, 76 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 164 edges (avg confidence: 0.86)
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
- NewJigRow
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
- ScanForm
- JigAttachment
- MissingJigRow
- MissingPage.razor
- ApiEndpoints.MapApiEndpoints
- Vault Architecture Docs
- LoginForm
- Reports.cs
- Stack & Excel Export
- JIGControl.Web (Blazor)
- Web Project & Packages
- AdminDashboard.cs
- JigEditForm
- User static session class (UserID, UserName, isAdmin, userSection)
- JigListPage.razor
- StickerRequestDialog
- Reconnect Modal JS
- JIGControl.Web.Common
- Web Routing
- DonutChart.razor
- Login Flows (Both Apps)
- Web App Root
- ScannerApi
- JigItem
- Users.cs
- Vault Index
- Stickers.cs
- Minor Cluster 61
- MySqlConnector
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
- JIGControl.Scanner.Forms
- MonthColumnsChart.razor
- MissingRow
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
- Theme.Rounded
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
- MonthCard
- Card
- JigCommands.cs
- MiniRing.razor
- ScannerApi.RequestStickerAsync

## God Nodes (most connected - your core abstractions)
1. `Task` - 82 edges
2. `JigsForm` - 37 edges
3. `ScanForm` - 34 edges
4. `JIGControl.Web.Common` - 29 edges
5. `StickerRequestDialog` - 22 edges
6. `PhotoStorage` - 22 edges
7. `ScannerApi` - 21 edges
8. `LoginForm` - 19 edges
9. `StickerRequestRow` - 19 edges
10. `JigEditForm` - 17 edges

## Surprising Connections (you probably didn't know these)
- `Look (2026-11-26)` --references--> `StickerRequestDialog`  [INFERRED]
  docs/Scanner.md → JIGControl.Scanner/Forms/StickerRequestDialog.cs
- `Look (2026-11-26)` --references--> `InputBox`  [INFERRED]
  docs/Scanner.md → JIGControl.Scanner/Forms/Theme.cs
- `Look (2026-11-26)` --references--> `Card`  [INFERRED]
  docs/Scanner.md → JIGControl.Scanner/Forms/Theme.cs
- `Scan rules (server side, `ScanJigHandler` via `POST /api/scans`)` --references--> `ScanJigHandler`  [INFERRED]
  docs/Scanner.md → JIGControl.Web/Features/Scan/ScanJig.cs
- `Look (2026-11-26)` --references--> `CreateJigHandler`  [INFERRED]
  docs/Scanner.md → JIGControl.Web/Features/Jigs/JigCommands.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Web JIG photo storage** — docs_web_app_uploadjigphotohandler, docs_web_app_photostorage, docs_web_app_jigphotoendpoints, docs_database_imageurl_column, docs_risks_photo_upload_content_trust [INFERRED 0.85]

## Communities (155 total, 76 thin omitted)

### Community 0 - "Error.razor"
Cohesion: 0.50
Nodes (3): OnInitialized, PageTitle, System.Diagnostics

### Community 1 - "Components/_Imports.razor"
Cohesion: 0.07
Nodes (26): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+18 more)

### Community 3 - "Task"
Cohesion: 0.08
Nodes (11): JigAttachments, Item, RelocateResult, RelocateRobotFilesHandler, MoveJigsToRobotsHandler, MoveResult, QrSvg, StickerLabel (+3 more)

### Community 7 - "Web JIG Edit & Photo UI"
Cohesion: 0.05
Nodes (27): JigAttachment, DeleteAsync, OnAttachmentsUploadedAsync, OnParametersSetAsync, OnPhotoUploadedAsync, AuthenticationState, ChildContent, FluentAnchor (+19 more)

### Community 8 - "StationConfig"
Cohesion: 0.08
Nodes (11): JIGControl.Scanner, Program, ServerTrust, Lookups, StationConfig, ApiUrl, CertificateThumbprint, LocalPath (+3 more)

### Community 9 - "NewJigRow"
Cohesion: 0.17
Nodes (13): ListNewJigsHandler, NewJigDashboard, NewJigDashboardHandler, NewJigRow, ControlNo, DateAdded, JigId, Partcode (+5 more)

### Community 11 - "InventoryPage.razor"
Cohesion: 0.09
Nodes (19): FluentAnchor, FluentDataGrid, FluentDivider, FluentNumberField, FluentPaginator, FluentSelect, FluentTab, FluentTabs (+11 more)

### Community 12 - "AdminDashboardPage.razor"
Cohesion: 0.09
Nodes (21): BurnUpChart, DonutChart, FluentCard, Bar, Delta, LoadAsync, MissingUrl, OnInitializedAsync (+13 more)

### Community 13 - "Web Users Admin Page"
Cohesion: 0.10
Nodes (15): AuthenticationState, FluentButton, FluentIcon, FluentProgressRing, FluentTextField, AddAsync, DisplayName, Initials (+7 more)

### Community 17 - "NewJigsPage.razor"
Cohesion: 0.08
Nodes (21): CountColumnsChart, LoadYearAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentIcon (+13 more)

### Community 18 - "JigsForm"
Cohesion: 0.14
Nodes (4): JigsForm, Expired, Selected, Ticked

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
Cohesion: 0.09
Nodes (17): FluentCheckbox, FluentSearch, Item, JIGControl.Web.Features.Jigs, ClearSelection, Item, LoadAsync, MoveAsync (+9 more)

### Community 28 - "Web Reports Page"
Cohesion: 0.17
Nodes (10): LoadAsync, OnInitializedAsync, FluentAnchor, FluentDivider, FluentNumberField, FluentProgressRing, FluentSelect, PageTitle (+2 more)

### Community 29 - "Web Main Layout"
Cohesion: 0.11
Nodes (18): AntiforgeryToken, AuthorizeView, FluentDesignTheme, FluentDialogProvider, FluentMenu, FluentMenuItem, FluentMenuProvider, FluentMessageBarProvider (+10 more)

### Community 30 - "jig_inventory table"
Cohesion: 0.29
Nodes (7): jig_inventory table, jig_masterlist table, Missing JIG = existed by the 1st, no scan row that month, trc_user.jig_users table, InserttoDB, Risk #2: Plain-text passwords; ResetPassword sets empty, ListMissingHandler

### Community 31 - "ScanForm"
Cohesion: 0.19
Nodes (4): Avatar, ScanForm, SelectedStatus, SignedOut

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

### Community 38 - "LoginForm"
Cohesion: 0.14
Nodes (3): LoginForm, NewConfig, Operator

### Community 39 - "Reports.cs"
Cohesion: 0.12
Nodes (11): JIGControl.Web.Features.Reports, JIGControl.Web.Features.Missing, JIGControl.Web.Features.NewJigs, MissingBySectionHandler, MissingJigsHandler, SectionMissing, Percentage, Scanned (+3 more)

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

### Community 44 - "JigEditForm"
Cohesion: 0.18
Nodes (9): JigEditForm, Expired, Saved, MissingForm, SettingsForm, _apiUrl, Config, InputBox (+1 more)

### Community 46 - "JigListPage.razor"
Cohesion: 0.05
Nodes (31): DataAnnotationsValidator, EditForm, InputText, JigCard, OnInitialized, OnInitialized, PageTitle, SignInAsync (+23 more)

### Community 47 - "StickerRequestDialog"
Cohesion: 0.20
Nodes (5): StickerRequestDialog, Expired, Failed, Results, Theme

### Community 48 - "Reconnect Modal JS"
Cohesion: 0.32
Nodes (6): handleReconnectStateChanged(), reconnectModal, resumeButton, retry(), retryButton, retryWhenDocumentBecomesVisible()

### Community 49 - "JIGControl.Web.Common"
Cohesion: 0.12
Nodes (11): JIGControl.Web.Features.Jigs, JIGControl.Web.Features.Account, JIGControl.Web.Common, Passwords, ChangePasswordHandler, UpdateProfileHandler, AddJigAttachmentHandler, ListJigAttachmentsHandler (+3 more)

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

### Community 55 - "ScannerApi"
Cohesion: 0.22
Nodes (4): ApiError, ScannerApi, Section, TokenResponse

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
Cohesion: 0.17
Nodes (7): JIGControl.Web.Features.Stickers, StickerLabelsHandler, ListStickerRequestsHandler, RequestStickerHandler, SetStickerStatusHandler, StickerRequestCountsHandler, StickerRequestResult

### Community 61 - "Minor Cluster 61"
Cohesion: 0.67
Nodes (3): Graph god nodes (ReportDataset, JIGInventory, subFrame, AddJIG, ManageJIG, manageOtherUser), graphify query/path/explain/update commands, graphify-out outputs (graph.html, graph.json, GRAPH_REPORT.md)

### Community 62 - "MySqlConnector"
Cohesion: 0.22
Nodes (7): JIGControl.Web.Features.Scan, Scan rules (server side, `ScanJigHandler` via `POST /api/scans`), IDbConnectionFactory, MySqlConnectionFactory, ScanJigHandler, ScanResult, MySqlConnector

### Community 69 - "dapper"
Cohesion: 0.20
Nodes (6): JIGControl.Web.Features.Auth, JIGControl.Web.Features.Inventory, LoginHandler, ListMissingHandler, ListScannedHandler, ListJigsHandler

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
Cohesion: 0.22
Nodes (4): Code, Progress, ScanResult, SessionExpiredException

### Community 76 - "Jig"
Cohesion: 0.22
Nodes (9): Jig, ControlNo, JigId, Partcode, Partname, QrCode, Section, Status (+1 more)

### Community 77 - "RobotListPage.razor"
Cohesion: 0.08
Nodes (24): FluentMessageBar, FilterSectionAsync, LoadAsync, NewRobot, OnInitializedAsync, OpenRow, FluentAnchor, FluentButton (+16 more)

### Community 78 - "Operator"
Cohesion: 0.40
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

### Community 87 - "MonthColumnsChart.razor"
Cohesion: 0.25
Nodes (7): ColClass, Column, F, Short, X, Y, MonthTrend

### Community 88 - "MissingRow"
Cohesion: 0.33
Nodes (6): MissingRow, ControlNo, JigId, Partcode, Partname, Section

### Community 89 - "jig_masterlist.imageUrl (001_jig_image_url.sql)"
Cohesion: 0.29
Nodes (6): jig_masterlist.imageUrl (001_jig_image_url.sql), Risk #7: Antiforgery not enforced on minimal-API form posts, Risk #8: Photo upload trusts browser contentType/extension, JigPhotoEndpoints (/jig-photos/{jig_id}), PhotoStorage (share root, IsInside), UploadJigPhotoHandler

### Community 94 - "ScannedRow"
Cohesion: 0.25
Nodes (8): ScannedRow, ControlNo, InventoryStatus, Partname, RecordId, Section, Timestamp, User

### Community 120 - "RobotEditPage.razor"
Cohesion: 0.06
Nodes (26): DeleteAsync, OnFilesUploadedAsync, OnParametersSetAsync, OnPhotoUploadedAsync, AuthenticationState, ChildContent, FluentAnchor, FluentButton (+18 more)

### Community 126 - "Theme.Rounded"
Cohesion: 0.24
Nodes (3): StationPanel, ProgressStrip, Value

### Community 137 - "LoginUser"
Cohesion: 0.33
Nodes (6): LoginUser, Admin, Firstname, Lastname, UserId, Username

### Community 138 - "IDbConnectionFactory"
Cohesion: 0.18
Nodes (16): JIGControl.Web.Features.Users, AddRobotFileHandler, CreateRobotHandler, DeleteRobotHandler, GetRobotHandler, ListRobotFilesHandler, ListRobotsHandler, RemoveRobotFileHandler (+8 more)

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
Cohesion: 0.11
Nodes (7): JIGControl.Web.Features.Robots, RobotExportEndpoints, RelocateJigFilesHandler, RobotFileRelocationStartup, UploadRelocation, MoveRobotsToJigsHandler, JIGControl.Web.Features.Stickers

### Community 145 - "Row"
Cohesion: 0.20
Nodes (10): Row, ControlNo, FormerJigId, ImageUrl, Partcode, Partname, RobotId, Section (+2 more)

### Community 146 - "RobotFile"
Cohesion: 0.20
Nodes (10): RobotFile, FileId, FileUrl, IsImage, Kind, OriginalName, RobotId, SizeBytes (+2 more)

### Community 147 - "PhotoStorage"
Cohesion: 0.30
Nodes (4): PhotoStorage, UploadsRoot, RemoveJigPhotoHandler, UploadJigPhotoHandler

### Community 148 - "ScanRow"
Cohesion: 0.33
Nodes (6): ScanRow, ControlNo, InventoryStatus, Partname, Timestamp, User

### Community 149 - "MonthCard"
Cohesion: 0.15
Nodes (12): MonthCard, Percentage, ScanMonth, ScanYear, TotalMaster, TotalScanned, SectionSummary, Percentage (+4 more)

### Community 150 - "Card"
Cohesion: 0.18
Nodes (9): JIGControl.Scanner (scanning station), Look (2026-11-26), Screens, Setup (per PC), Card, Fill, Radius, Stroke (+1 more)

### Community 151 - "JigCommands.cs"
Cohesion: 0.40
Nodes (3): DeleteJigHandler, GetJigHandler, UpdateJigHandler

## Knowledge Gaps
- **453 isolated node(s):** `Saved`, `Expired`, `Expired`, `Selected`, `Ticked` (+448 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 773 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **76 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Task` connect `Task` to `ApiEndpoints.MapApiEndpoints`, `LoginForm`, `StationConfig`, `NewJigRow`, `AdminDashboard.cs`, `Web Users Admin Page`, `JigsForm`, `PhotoStorage`, `ScannerApi`, `ScannerApi.RequestStickerAsync`, `ScanForm`?**
  _High betweenness centrality (0.216) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `JigsForm` (e.g. with `Card` and `ScanForm.ShowJigsAsync()`) actually correct?**
  _`JigsForm` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Saved`, `Expired`, `Expired` to the rest of the system?**
  _453 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Components/_Imports.razor` be split into smaller, more focused modules?**
  _Cohesion score 0.06878306878306878 - nodes in this community are weakly interconnected._
- **Why does `JIGControl.Web.Common` connect `JIGControl.Web.Common` to `Components/_Imports.razor`, `ApiEndpoints.MapApiEndpoints`, `dapper`, `Reports.cs`, `JIGControl.Web (Blazor)`, `NewJigRow`, `IDbConnectionFactory`, `JigListPage.razor`, `JIGControl.Web/Program.cs`, `PhotoStorage`, `JigCommands.cs`, `Stickers.cs`, `MySqlConnector`?**
  _High betweenness centrality (0.071) - this node is a cross-community bridge._
- **Should `Task` be split into smaller, more focused modules?**
  _Cohesion score 0.07552159858947988 - nodes in this community are weakly interconnected._
- **Why does `MySqlConnector` connect `MySqlConnector` to `ApiEndpoints.MapApiEndpoints`, `IDbConnectionFactory`, `JIGControl.Web/Program.cs`, `JIGControl.Web.Common`, `JigCommands.cs`, `RobotEditPage.razor`, `Stickers.cs`?**
  _High betweenness centrality (0.057) - this node is a cross-community bridge._