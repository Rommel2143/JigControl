# Graph Report - JIGControl  (2026-11-17)

## Corpus Check
- 88 files · ~29,513 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 6 file(s) not represented in the graph (top: (none) 3, .css 3)

## Summary
- 1035 nodes · 1487 edges · 142 communities (64 shown, 78 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 123 edges (avg confidence: 0.86)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b9a675bf`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Error.razor
- IDbConnectionFactory
- Task
- Web JIG Edit & Photo UI
- JigsForm
- MonthCard
- Web Inventory Page
- AdminDashboardPage.razor
- Web Users Admin Page
- MonthCardsHandler
- NewJigsPage.razor
- MissingJigRow
- Web Account Page
- DB Connection (Both Apps)
- Launch Settings
- StickerRequestsPage.razor
- DateTime
- Web Reports Page
- Web Main Layout
- jig_inventory table
- Components/_Imports.razor
- JigAttachment
- ScanForm
- MissingPage.razor
- ApiEndpoints.MapApiEndpoints
- Vault Architecture Docs
- StickerRequestRow
- Features/_Imports.razor
- Stack & Excel Export
- JIGControl.Web (Blazor)
- Web Project & Packages
- AdminDashboard.cs
- ScannedRow
- User static session class (UserID, UserName, isAdmin, userSection)
- JigListPage.razor
- JigEditForm
- Reconnect Modal JS
- JIGControl.Web.Common
- Web Routing
- StationConfig
- Login Flows (Both Apps)
- Web App Root
- StationConfig
- JigItem
- Users.cs
- Vault Index
- StickerLabels.cs
- Minor Cluster 61
- ScannerApi
- Minor Cluster 63
- Minor Cluster 64
- Reporting flow (RDLC ReportViewer)
- InventoryQueries.cs
- StickerPrintPage.razor
- StickerRequest
- subFrame (nav shell)
- Risk #3: SQL injection via string-interpolated queries
- IDbConnectionFactory
- JIGControl.Scanner.Forms
- Db.cs
- Jig
- BurnUpChart.razor
- DonutChart.razor
- jig_inventory table
- ScannerApi.cs
- MonthColumnsChart.razor
- MissingRow
- jig_masterlist.imageUrl (001_jig_image_url.sql)
- JigCard.razor
- ProgressRing.razor
- Sparkline.razor
- StickerRequestDialog
- Risk #4: Inconsistent error handling in dbQueries
- ChangePasswordHandler / UpdateProfileHandler
- ListJigsHandler / GetJigHandler / Create/Update/DeleteJigHandler
- ListScannedHandler
- SectionSummaryHandler
- AddUserHandler / ListUsersHandler / ResetPasswordHandler
- SectionSummary
- LoginUser
- PhotoStorage
- labels.js
- JIGControl.Scanner (scanning station)
- Operator

## God Nodes (most connected - your core abstractions)
1. `JigsForm` - 30 edges
2. `ScannerApi` - 23 edges
3. `ScanForm` - 22 edges
4. `JIGControl.Web.Common` - 21 edges
5. `StickerRequestRow` - 19 edges
6. `StickerRequestDialog` - 16 edges
7. `StickerRequest` - 15 edges
8. `JigEditForm` - 15 edges
9. `LoginForm` - 15 edges
10. `StationConfig` - 15 edges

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

## Communities (142 total, 78 thin omitted)

### Community 0 - "Error.razor"
Cohesion: 0.50
Nodes (3): OnInitialized, PageTitle, System.Diagnostics

### Community 1 - "IDbConnectionFactory"
Cohesion: 0.18
Nodes (12): JigAttachments, ListJigAttachmentsHandler, RemoveJigAttachmentHandler, CreateJigHandler, DeleteJigHandler, GetJigHandler, UpdateJigHandler, ListStickerRequestsHandler (+4 more)

### Community 3 - "Task"
Cohesion: 0.12
Nodes (5): AddJigAttachmentHandler, QrSvg, StickerLabel, QrText, StickerRequests

### Community 7 - "Web JIG Edit & Photo UI"
Cohesion: 0.05
Nodes (26): ChildContent, FluentCard, FluentIcon, FluentInputFile, FluentInputFileEventArgs, FluentProgress, FluentStack, FluentTextField (+18 more)

### Community 8 - "JigsForm"
Cohesion: 0.17
Nodes (3): JigsForm, Expired, Selected

### Community 9 - "MonthCard"
Cohesion: 0.33
Nodes (6): MonthCard, Percentage, ScanMonth, ScanYear, TotalMaster, TotalScanned

### Community 11 - "Web Inventory Page"
Cohesion: 0.10
Nodes (17): FluentTab, FluentTabs, ExportUrl, LoadAsync, OnInitializedAsync, FluentAnchor, FluentDataGrid, FluentDivider (+9 more)

### Community 12 - "AdminDashboardPage.razor"
Cohesion: 0.05
Nodes (36): BurnUpChart, DataAnnotationsValidator, DonutChart, EditForm, InputText, OnInitialized, Bar, LoadAsync (+28 more)

### Community 13 - "Web Users Admin Page"
Cohesion: 0.11
Nodes (14): AddAsync, OnInitializedAsync, FluentButton, FluentCard, FluentDataGrid, FluentProgressRing, FluentStack, FluentTextField (+6 more)

### Community 17 - "NewJigsPage.razor"
Cohesion: 0.10
Nodes (17): LoadYearAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField, FluentPaginator (+9 more)

### Community 18 - "MissingJigRow"
Cohesion: 0.20
Nodes (10): MissingJigRow, ControlNo, DateAdded, JigId, LastScanned, LastScanStatus, Partcode, Partname (+2 more)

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
Cohesion: 0.07
Nodes (26): FluentCheckbox, FluentDataGrid, FluentDivider, FluentMessageBar, FluentPaginator, FluentSearch, CountFor, LoadAsync (+18 more)

### Community 26 - "DateTime"
Cohesion: 0.15
Nodes (12): MissingRow, ControlNo, LastScanned, Partcode, Partname, Status, ScanRow, ControlNo (+4 more)

### Community 28 - "Web Reports Page"
Cohesion: 0.13
Nodes (13): LoadAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField, FluentProgressRing (+5 more)

### Community 29 - "Web Main Layout"
Cohesion: 0.11
Nodes (17): AntiforgeryToken, AuthorizeView, FluentDesignTheme, FluentDialogProvider, FluentMenu, FluentMenuItem, FluentMenuProvider, FluentMessageBarProvider (+9 more)

### Community 30 - "jig_inventory table"
Cohesion: 0.29
Nodes (7): jig_inventory table, jig_masterlist table, Missing JIG = existed by the 1st, no scan row that month, trc_user.jig_users table, InserttoDB, Risk #2: Plain-text passwords; ResetPassword sets empty, ListMissingHandler

### Community 31 - "Components/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

### Community 32 - "JigAttachment"
Cohesion: 0.20
Nodes (10): JigAttachment, AttachmentId, FileUrl, IsImage, JigId, Kind, OriginalName, SizeBytes (+2 more)

### Community 34 - "MissingPage.razor"
Cohesion: 0.08
Nodes (21): Bar, LoadAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField (+13 more)

### Community 36 - "ApiEndpoints.MapApiEndpoints"
Cohesion: 0.08
Nodes (15): AppClaims, ClaimsPrincipalExtensions, Lookups, ApiEndpoints, ApiError, ApiJig, ApiJigSave, ApiLoginRequest (+7 more)

### Community 37 - "Vault Architecture Docs"
Cohesion: 0.22
Nodes (7): Architecture, Database, Web Excel export (/reports/export), Web JIG photo upload flow, Graphify knowledge graph, Risk #6: Web JIG delete not admin-gated, Risks & Findings

### Community 38 - "StickerRequestRow"
Cohesion: 0.08
Nodes (28): ListNewJigsHandler, NewJigDashboard, NewJigDashboardHandler, NewJigRow, ControlNo, DateAdded, JigId, Partcode (+20 more)

### Community 39 - "Features/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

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
Cohesion: 0.38
Nodes (9): JIGControl.Web.Features.Admin, AdminActivity, AdminDashboardHandler, DayActivity, LabelCount, MonthTrend, Percentage, ScannerActivity (+1 more)

### Community 44 - "ScannedRow"
Cohesion: 0.25
Nodes (8): ScannedRow, ControlNo, InventoryStatus, Partname, RecordId, Section, Timestamp, User

### Community 46 - "JigListPage.razor"
Cohesion: 0.09
Nodes (20): JigCard, LoadAsync, NewJig, OnInitializedAsync, OpenRow, FluentButton, FluentDataGrid, FluentDivider (+12 more)

### Community 47 - "JigEditForm"
Cohesion: 0.16
Nodes (8): JigEditForm, Expired, Saved, LoginForm, NewConfig, Operator, SettingsForm, Config

### Community 48 - "Reconnect Modal JS"
Cohesion: 0.32
Nodes (6): handleReconnectStateChanged(), reconnectModal, resumeButton, retry(), retryButton, retryWhenDocumentBecomesVisible()

### Community 49 - "JIGControl.Web.Common"
Cohesion: 0.16
Nodes (9): JIGControl.Web.Features.Auth, JIGControl.Web.Features.Reports, JIGControl.Web.Features.Scan, JIGControl.Web.Features.Jigs, JIGControl.Web.Features.Api, JIGControl.Web.Common, LoginHandler, ListJigsHandler (+1 more)

### Community 51 - "Web Routing"
Cohesion: 0.29
Nodes (6): AuthorizeRouteView, FocusOnNavigate, Found, NotAuthorized, RedirectToLogin, Router

### Community 53 - "Login Flows (Both Apps)"
Cohesion: 0.33
Nodes (5): Login flow (WinForms), User.getUser (plain-text compare), Web login flow (/login -> cookie jigcontrol.auth), AuthEndpoints.BuildPrincipal, LoginHandler

### Community 54 - "Web App Root"
Cohesion: 0.33
Nodes (5): HeadOutlet, ImportMap, ReconnectModal, ResourcePreloader, Routes

### Community 55 - "StationConfig"
Cohesion: 0.11
Nodes (10): JIGControl.Scanner, Program, Lookups, StationConfig, ApiUrl, CertificateThumbprint, LocalPath, PinnedThumbprint (+2 more)

### Community 56 - "JigItem"
Cohesion: 0.20
Nodes (10): JigItem, ControlNo, ImageUrl, JigId, Partcode, Partname, PhotoSrc, Section (+2 more)

### Community 58 - "Users.cs"
Cohesion: 0.18
Nodes (10): JIGControl.Web.Features.Users, AddUserHandler, ListUsersHandler, ResetPasswordHandler, UserRow, Admin, Firstname, Lastname (+2 more)

### Community 59 - "Vault Index"
Cohesion: 0.50
Nodes (4): JIGControl — Vault Index, Modules, Stack, Start here

### Community 61 - "Minor Cluster 61"
Cohesion: 0.67
Nodes (3): Graph god nodes (ReportDataset, JIGInventory, subFrame, AddJIG, ManageJIG, manageOtherUser), graphify query/path/explain/update commands, graphify-out outputs (graph.html, graph.json, GRAPH_REPORT.md)

### Community 62 - "ScannerApi"
Cohesion: 0.16
Nodes (6): ApiError, Progress, ScannerApi, Section, ScanResult, TokenResponse

### Community 69 - "InventoryQueries.cs"
Cohesion: 0.22
Nodes (6): JIGControl.Web.Features.Inventory, JIGControl.Web.Features.Account, ChangePasswordHandler, UpdateProfileHandler, ListMissingHandler, ListScannedHandler

### Community 71 - "StickerPrintPage.razor"
Cohesion: 0.29
Nodes (5): HeadContent, OnInitializedAsync, PageTitle, route:/stickers/print, StickerLabel

### Community 72 - "StickerRequest"
Cohesion: 0.17
Nodes (12): StickerRequest, ControlNo, HandledAt, JigId, Partcode, Partname, Reason, Remarks (+4 more)

### Community 73 - "subFrame (nav shell)"
Cohesion: 0.22
Nodes (9): Login (dialog), MainFrame, Program.Main, subFrame (nav shell), Auto-update, Flows, Login, Reporting (+1 more)

### Community 75 - "IDbConnectionFactory"
Cohesion: 0.15
Nodes (10): JIGControl.Web.Features.Missing, JIGControl.Web.Features.NewJigs, MissingBySectionHandler, MissingJigsHandler, SectionMissing, Percentage, Scanned, MonthCardsHandler (+2 more)

### Community 78 - "Jig"
Cohesion: 0.22
Nodes (9): Jig, ControlNo, JigId, Partcode, Partname, QrCode, Section, Status (+1 more)

### Community 82 - "BurnUpChart.razor"
Cohesion: 0.25
Nodes (7): DayActivity, AreaPath, F, LinePath, OnParametersSet, X, Y

### Community 84 - "DonutChart.razor"
Cohesion: 0.25
Nodes (7): F, OnParametersSet, Order, Segment, Slot, LabelCount, Segment

### Community 85 - "jig_inventory table"
Cohesion: 0.47
Nodes (5): QR code format TRCJIG|<jig_id>, JIGQueries.InsertJIG, Monthly JIG scan, Web scan flow (/scan), ScanJigHandler

### Community 86 - "ScannerApi.cs"
Cohesion: 0.22
Nodes (3): Code, SessionExpiredException, StickerRequestResult

### Community 87 - "MonthColumnsChart.razor"
Cohesion: 0.33
Nodes (5): Column, F, X, Y, MonthTrend

### Community 88 - "MissingRow"
Cohesion: 0.33
Nodes (6): MissingRow, ControlNo, JigId, Partcode, Partname, Section

### Community 89 - "jig_masterlist.imageUrl (001_jig_image_url.sql)"
Cohesion: 0.29
Nodes (6): jig_masterlist.imageUrl (001_jig_image_url.sql), Risk #7: Antiforgery not enforced on minimal-API form posts, Risk #8: Photo upload trusts browser contentType/extension, JigPhotoEndpoints (/jig-photos/{jig_id}), PhotoStorage (share root, IsInside), UploadJigPhotoHandler

### Community 94 - "StickerRequestDialog"
Cohesion: 0.19
Nodes (4): StickerRequestDialog, Expired, Result, Theme

### Community 120 - "SectionSummary"
Cohesion: 0.33
Nodes (6): SectionSummary, Percentage, Scanned, Section, TotalJig, TotalMissing

### Community 137 - "LoginUser"
Cohesion: 0.33
Nodes (6): LoginUser, Admin, Firstname, Lastname, UserId, Username

### Community 138 - "PhotoStorage"
Cohesion: 0.28
Nodes (4): PhotoStorage, UploadsRoot, RemoveJigPhotoHandler, UploadJigPhotoHandler

### Community 139 - "labels.js"
Cohesion: 0.24
Nodes (3): apply(), arrange(), fit()

### Community 140 - "JIGControl.Scanner (scanning station)"
Cohesion: 0.40
Nodes (5): JIGControl.Scanner (scanning station), Scan rules (server side, `ScanJigHandler` via `POST /api/scans`), Screens, Setup (per PC), ScanJigHandler

### Community 141 - "Operator"
Cohesion: 0.40
Nodes (5): Operator, DisplayName, IsAdmin, UserId, Username

## Knowledge Gaps
- **383 isolated node(s):** `route:/stickers/print`, `PageTitle`, `HeadContent`, `StickerLabel`, `PageTitle` (+378 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 633 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **78 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `JIGControl.Web.Features.Stickers` connect `StickerLabels.cs` to `IDbConnectionFactory`, `ApiEndpoints.MapApiEndpoints`, `JIGControl.Web.Common`, `Web JIG Edit & Photo UI`?**
  _High betweenness centrality (0.153) - this node is a cross-community bridge._
- **What connects `route:/stickers/print`, `PageTitle`, `HeadContent` to the rest of the system?**
  _383 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Task` be split into smaller, more focused modules?**
  _Cohesion score 0.12 - nodes in this community are weakly interconnected._
- **Why does `JIGControl.Web.Common` connect `JIGControl.Web.Common` to `IDbConnectionFactory`, `ApiEndpoints.MapApiEndpoints`, `StickerRequestRow`, `Features/_Imports.razor`, `JIGControl.Web (Blazor)`, `PhotoStorage`, `IDbConnectionFactory`, `AdminDashboardPage.razor`, `Db.cs`, `Users.cs`, `StickerLabels.cs`, `Components/_Imports.razor`?**
  _High betweenness centrality (0.110) - this node is a cross-community bridge._
- **Should `Web JIG Edit & Photo UI` be split into smaller, more focused modules?**
  _Cohesion score 0.05405405405405406 - nodes in this community are weakly interconnected._
- **Why does `JIGControl.Web.Features.Jigs` connect `JIGControl.Web.Common` to `IDbConnectionFactory`, `MissingPage.razor`, `ApiEndpoints.MapApiEndpoints`, `PhotoStorage`, `NewJigsPage.razor`?**
  _High betweenness centrality (0.078) - this node is a cross-community bridge._
- **Should `Web Inventory Page` be split into smaller, more focused modules?**
  _Cohesion score 0.1 - nodes in this community are weakly interconnected._