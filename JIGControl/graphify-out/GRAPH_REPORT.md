# Graph Report - JIGControl  (2026-11-13)

## Corpus Check
- 132 files · ~45,723 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 32 file(s) not represented in the graph (top: .resx 18, (none) 3, .rdlc 3)

## Summary
- 1326 nodes · 2508 edges · 94 communities (74 shown, 20 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 238 edges (avg confidence: 0.89)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `d9116560`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- WinForms Namespaces & Deps
- InventoryQueries.cs
- JIG_SummaryRow
- Task
- Add User & Account Forms
- JIG Data Typed Row
- Web JIG Edit & Photo UI
- EventArgs
- Reports.cs
- Row Change Events
- Web Inventory Page
- AdminDashboardPage.razor
- Web Users Admin Page
- JIG Missing Table
- DashboardCards
- JIG Inventory Screen
- IDbConnectionFactory.OpenAsync
- ServerTrust.CreateClient
- JIG Data Table
- Web Account Page
- Add JIG Form
- DB Connection (Both Apps)
- Launch Settings
- Resources & Settings
- ManageJIG
- ScannerApi.cs
- JIG Summary Table
- Web Reports Page
- Web Main Layout
- Shared Month Logic
- Components/_Imports.razor
- NewJigsPage.razor
- ScanForm
- MissingPage.razor
- Manage Other Users
- Web Login Page
- Vault Architecture Docs
- setSection
- Features/_Imports.razor
- Stack & Excel Export
- JIGControl.Web (Blazor)
- Web Project & Packages
- DateTime
- JIGControl.Web/Program.cs
- Users & Passwords
- JigListPage.razor
- Label
- Reconnect Modal JS
- JigItem
- ReportDataset
- Web Routing
- StationConfig
- Login Flows (Both Apps)
- Web App Root
- MissingJigRow
- NewJigs.cs
- IDbConnectionFactory
- Vault Index
- Minor Cluster 61
- JIG module
- Minor Cluster 63
- Minor Cluster 64
- ScannedRow
- JIGControl.Web.Common
- dbQueries
- Form
- NewJigRow
- subFrame (nav shell)
- MissingRow
- IDbConnectionFactory
- JIGControl.Scanner.Forms
- ApiEndpoints.MapApiEndpoints
- JigsForm
- JigAttachment
- Jig
- ScanRow
- BurnUpChart.razor
- DonutChart.razor
- jig_inventory table
- JIGControl.Scanner (scanning station)
- MonthColumnsChart.razor
- LoginUser
- jig_masterlist.imageUrl (001_jig_image_url.sql)
- JigCard.razor
- ProgressRing.razor
- Sparkline.razor
- Theme.FlatButton

## God Nodes (most connected - your core abstractions)
1. `ReportDataset` - 48 edges
2. `JIG_DataDataTable` - 29 edges
3. `subFrame` - 28 edges
4. `JIG_DataRow` - 28 edges
5. `JIG_MissingDataTable` - 26 edges
6. `JIG_SummaryDataTable` - 25 edges
7. `AddJIG` - 24 edges
8. `ScannerApi` - 23 edges
9. `ManageJIG` - 22 edges
10. `ScanForm` - 22 edges

## Surprising Connections (you probably didn't know these)
- `Code` --references--> `SessionExpiredException`  [INFERRED]
  docs/Scanner.md → JIGControl.Scanner/ScannerApi.cs
- `Reporting module` --references--> `JIG_MissingDataTable`  [INFERRED]
  docs/modules/Reporting.md → SystemFramework/JIG/Reporting/ReportDataset.Designer.cs
- `Architecture` --references--> `subFrame`  [INFERRED]
  docs/Architecture.md → SystemFramework/subFrame.Designer.cs
- `Auto-update` --references--> `subFrame`  [INFERRED]
  docs/Flows.md → SystemFramework/subFrame.Designer.cs
- `Login` --references--> `subFrame`  [INFERRED]
  docs/Flows.md → SystemFramework/subFrame.Designer.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Shared per-month inventory logic** — docs_database_month_logic, docs_modules_jig_jiginventory, docs_modules_reporting_reportdataset, docs_modules_dashboard_dashboard, docs_web_app_listmissinghandler, docs_database_missing_jig_definition [EXTRACTED 1.00]
- **Web JIG photo storage** — docs_web_app_uploadjigphotohandler, docs_web_app_photostorage, docs_web_app_jigphotoendpoints, docs_database_imageurl_column, docs_risks_photo_upload_content_trust [INFERRED 0.85]
- **Monthly QR scan pipeline (both apps)** — docs_modules_jig_jiginventory, docs_modules_jig_jigqueries_insertjig, docs_web_app_scanjighandler, docs_database_qr_code_format, docs_database_unique_monthly_scan_constraint, docs_database_jig_inventory [INFERRED 0.95]

## Communities (94 total, 20 thin omitted)

### Community 0 - "WinForms Namespaces & Deps"
Cohesion: 0.14
Nodes (12): QCInventoryF2.Database, QCInventoryF2.Model, QCInventoryF2.usercontrol, QCInventoryF2.JIG.Reporting, QCInventoryF2.JIG, QCInventoryF2.Reports, QCInventoryF2, QCInventoryF2.Account (+4 more)

### Community 1 - "InventoryQueries.cs"
Cohesion: 0.22
Nodes (8): JIGControl.Web.Features.Inventory, ListMissingHandler, MissingRow, ControlNo, JigId, Partcode, Partname, Section

### Community 2 - "JIG_SummaryRow"
Cohesion: 0.10
Nodes (11): JIG_MissingRow, control_no, jig_id, partcode, partname, section, JIG_SummaryRow, percentage (+3 more)

### Community 3 - "Task"
Cohesion: 0.14
Nodes (6): ApiError, ScannerApi, Section, TokenResponse, ListScannedHandler, ReportEndpoints

### Community 4 - "Add User & Account Forms"
Cohesion: 0.09
Nodes (7): Account module, accountSettings, AddUser, changeCredentials, changePassword, manageOtherUser, User

### Community 6 - "JIG Data Typed Row"
Cohesion: 0.11
Nodes (9): JIG_DataRow, control_no, inventory_status, jig_id, partcode, partname, section, timestamp (+1 more)

### Community 7 - "Web JIG Edit & Photo UI"
Cohesion: 0.06
Nodes (25): ChildContent, FluentInputFile, FluentInputFileEventArgs, FluentProgress, JigAttachment, DeleteAsync, OnAttachmentsUploadedAsync, OnParametersSetAsync (+17 more)

### Community 8 - "EventArgs"
Cohesion: 0.08
Nodes (6): Reporting, JIGInventory, MissingJigReport, printData, printGraph, ReportDataset

### Community 9 - "Reports.cs"
Cohesion: 0.12
Nodes (15): JIGControl.Web.Features.Missing, MonthCard, Percentage, ScanMonth, ScanYear, TotalMaster, TotalScanned, MonthCardsHandler (+7 more)

### Community 10 - "Row Change Events"
Cohesion: 0.13
Nodes (9): JIG_DataRowChangeEvent, Action, Row, JIG_MissingRowChangeEvent, Action, Row, JIG_SummaryRowChangeEvent, Action (+1 more)

### Community 11 - "Web Inventory Page"
Cohesion: 0.10
Nodes (17): FluentTab, FluentTabs, ExportUrl, LoadAsync, OnInitializedAsync, FluentAnchor, FluentDataGrid, FluentDivider (+9 more)

### Community 12 - "AdminDashboardPage.razor"
Cohesion: 0.08
Nodes (23): BurnUpChart, DonutChart, Bar, LoadAsync, MissingUrl, OnInitializedAsync, PaceInfo, Pct (+15 more)

### Community 13 - "Web Users Admin Page"
Cohesion: 0.11
Nodes (14): AddAsync, OnInitializedAsync, FluentButton, FluentCard, FluentDataGrid, FluentProgressRing, FluentStack, FluentTextField (+6 more)

### Community 14 - "JIG Missing Table"
Cohesion: 0.13
Nodes (7): JIG_MissingDataTable, control_noColumn, Count, jig_idColumn, partcodeColumn, partnameColumn, sectionColumn

### Community 15 - "DashboardCards"
Cohesion: 0.07
Nodes (6): Dashboard, DashboardCards (LoadSummary), MonthCardsHandler, Dashboard, subFrame, DashboardCards

### Community 17 - "IDbConnectionFactory.OpenAsync"
Cohesion: 0.12
Nodes (11): PhotoStorage, UploadsRoot, AddJigAttachmentHandler, JigAttachments, ListJigAttachmentsHandler, RemoveJigAttachmentHandler, DeleteJigHandler, UpdateJigHandler (+3 more)

### Community 18 - "ServerTrust.CreateClient"
Cohesion: 0.13
Nodes (4): JIGControl.Scanner, Program, ServerTrust, Lookups

### Community 19 - "JIG Data Table"
Cohesion: 0.14
Nodes (10): JIG_DataDataTable, control_noColumn, Count, inventory_statusColumn, jig_idColumn, partcodeColumn, partnameColumn, sectionColumn (+2 more)

### Community 20 - "Web Account Page"
Cohesion: 0.14
Nodes (10): ChangePasswordAsync, OnInitializedAsync, AuthenticationState, FluentButton, FluentCard, FluentStack, FluentTextField, PageTitle (+2 more)

### Community 22 - "DB Connection (Both Apps)"
Cohesion: 0.14
Nodes (14): IDbConnectionFactory, MainLayout, Database/conString.cs (hard-coded connection string), MySQL server PTI-027s, DB trcsystem, Common/Db.cs (IDbConnectionFactory + Dapper), conString.ConnectionString / GetConnection(), dbQueries (LoadGrid, LoadComboBox, GetDataTable, ExecuteScalar), Risk #1: Hard-coded DB credentials (+6 more)

### Community 23 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 24 - "Resources & Settings"
Cohesion: 0.13
Nodes (9): QCInventoryF2.Properties, Resources, Culture, deleteKey, ResourceManager, trash_bin, Settings, Default (+1 more)

### Community 26 - "ScannerApi.cs"
Cohesion: 0.18
Nodes (7): Operator, DisplayName, IsAdmin, UserId, Username, Progress, ScanResult

### Community 27 - "JIG Summary Table"
Cohesion: 0.16
Nodes (7): Reporting module, JIG_SummaryDataTable, Count, percentageColumn, sectionColumn, total_jigColumn, total_missingColumn

### Community 28 - "Web Reports Page"
Cohesion: 0.13
Nodes (13): LoadAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField, FluentProgressRing (+5 more)

### Community 29 - "Web Main Layout"
Cohesion: 0.11
Nodes (17): AntiforgeryToken, AuthorizeView, FluentDesignTheme, FluentDialogProvider, FluentMenu, FluentMenuItem, FluentMenuProvider, FluentMessageBarProvider (+9 more)

### Community 30 - "Shared Month Logic"
Cohesion: 0.13
Nodes (17): jig_masterlist table, Missing JIG = existed by the 1st, no scan row that month, Microsoft.Reporting.WinForms (RDLC), AddJIG, JIGInventory, JIGQueries.InsertJIG / InserttoDB, ManageJIG, Model.JIG (getDetails) (+9 more)

### Community 31 - "Components/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

### Community 32 - "NewJigsPage.razor"
Cohesion: 0.10
Nodes (17): LoadYearAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField, FluentPaginator (+9 more)

### Community 34 - "MissingPage.razor"
Cohesion: 0.08
Nodes (21): Bar, LoadAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField (+13 more)

### Community 36 - "Web Login Page"
Cohesion: 0.14
Nodes (10): DataAnnotationsValidator, EditForm, InputText, OnInitialized, OnInitialized, PageTitle, SignInAsync, route:/login (+2 more)

### Community 37 - "Vault Architecture Docs"
Cohesion: 0.26
Nodes (5): Architecture, Database, Flows, Web JIG photo upload flow, Graphify knowledge graph

### Community 39 - "Features/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

### Community 40 - "Stack & Excel Export"
Cohesion: 0.15
Nodes (13): Reporting flow (RDLC ReportViewer), Reports.ExportData.ToExcel, Web Excel export (/reports/export), Blazor Server web app (JIGControl.Web, .NET 10), ClosedXML (Excel export), Dapper 2.1.89, Fluent UI Blazor 4.14.5, Guna.UI2 2.0.4.7 (+5 more)

### Community 41 - "JIGControl.Web (Blazor)"
Cohesion: 0.22
Nodes (6): Carried-over risks, JIG photos, JIGControl.Web (Blazor), Layout, Setup, SliceRegistration

### Community 42 - "Web Project & Packages"
Cohesion: 0.15
Nodes (10): net10.0, net10.0-windows, JIGControl.Scanner, ClosedXML (0.105.1), Dapper (2.1.89), Microsoft.FluentUI.AspNetCore.Components (4.14.5), Microsoft.FluentUI.AspNetCore.Components.Icons (4.14.5), MySqlConnector (2.6.2) (+2 more)

### Community 43 - "DateTime"
Cohesion: 0.38
Nodes (9): JIGControl.Web.Features.Admin, AdminActivity, AdminDashboardHandler, DayActivity, LabelCount, MonthTrend, Percentage, ScannerActivity (+1 more)

### Community 44 - "JIGControl.Web/Program.cs"
Cohesion: 0.17
Nodes (3): ClaimsPrincipalExtensions, AuthEndpoints, JigPhotoEndpoints

### Community 45 - "Users & Passwords"
Cohesion: 0.25
Nodes (9): User static session class (UserID, UserName, isAdmin, userSection), trc_user.jig_users table, accountSettings / changePassword / changeCredentials / setSection, AddUser, manageOtherUser, User (getUser, ChangePassword, ResetPassword, UpdateCredential), Risk #2: Plain-text passwords; ResetPassword sets empty, ChangePasswordHandler / UpdateProfileHandler (+1 more)

### Community 46 - "JigListPage.razor"
Cohesion: 0.09
Nodes (20): JigCard, LoadAsync, NewJig, OnInitializedAsync, OpenRow, FluentButton, FluentDataGrid, FluentDivider (+12 more)

### Community 47 - "Label"
Cohesion: 0.21
Nodes (5): LoginForm, NewConfig, Operator, SettingsForm, Config

### Community 48 - "Reconnect Modal JS"
Cohesion: 0.32
Nodes (6): handleReconnectStateChanged(), reconnectModal, resumeButton, retry(), retryButton, retryWhenDocumentBecomesVisible()

### Community 49 - "JigItem"
Cohesion: 0.17
Nodes (11): ApiJig, JigItem, ControlNo, ImageUrl, JigId, Partcode, Partname, PhotoSrc (+3 more)

### Community 50 - "ReportDataset"
Cohesion: 0.09
Nodes (7): ReportDataset, JIG_Data, JIG_Missing, JIG_Summary, Relations, SchemaSerializationMode, Tables

### Community 51 - "Web Routing"
Cohesion: 0.29
Nodes (6): AuthorizeRouteView, FocusOnNavigate, Found, NotAuthorized, RedirectToLogin, Router

### Community 52 - "StationConfig"
Cohesion: 0.21
Nodes (7): StationConfig, ApiUrl, CertificateThumbprint, LocalPath, PinnedThumbprint, SavePath, Section

### Community 53 - "Login Flows (Both Apps)"
Cohesion: 0.33
Nodes (5): Login flow (WinForms), User.getUser (plain-text compare), Web login flow (/login -> cookie jigcontrol.auth), AuthEndpoints.BuildPrincipal, LoginHandler

### Community 54 - "Web App Root"
Cohesion: 0.33
Nodes (5): HeadOutlet, ImportMap, ReconnectModal, ResourcePreloader, Routes

### Community 55 - "MissingJigRow"
Cohesion: 0.20
Nodes (10): MissingJigRow, ControlNo, DateAdded, JigId, LastScanned, LastScanStatus, Partcode, Partname (+2 more)

### Community 56 - "NewJigs.cs"
Cohesion: 0.46
Nodes (5): JIGControl.Web.Features.NewJigs, NewJigDashboard, NewJigDashboardHandler, NewJigYear, SectionNewJigs

### Community 58 - "IDbConnectionFactory"
Cohesion: 0.09
Nodes (16): JIGControl.Web.Features.Account, JIGControl.Web.Features.Users, ChangePasswordHandler, UpdateProfileHandler, CreateJigHandler, GetJigHandler, ListJigsHandler, AddUserHandler (+8 more)

### Community 59 - "Vault Index"
Cohesion: 0.50
Nodes (4): JIGControl — Vault Index, Modules, Stack, Start here

### Community 61 - "Minor Cluster 61"
Cohesion: 0.67
Nodes (3): Graph god nodes (ReportDataset, JIGInventory, subFrame, AddJIG, ManageJIG, manageOtherUser), graphify query/path/explain/update commands, graphify-out outputs (graph.html, graph.json, GRAPH_REPORT.md)

### Community 62 - "JIG module"
Cohesion: 0.19
Nodes (9): JIG module, JIGQueries, JIG, ControlNo, JigID, Partcode, Partname, Section (+1 more)

### Community 68 - "ScannedRow"
Cohesion: 0.25
Nodes (8): ScannedRow, ControlNo, InventoryStatus, Partname, RecordId, Section, Timestamp, User

### Community 69 - "JIGControl.Web.Common"
Cohesion: 0.11
Nodes (10): JIGControl.Web.Features.Auth, JIGControl.Web.Features.Reports, JIGControl.Web.Features.Scan, JIGControl.Web.Features.Jigs, JIGControl.Web.Features.Api, JIGControl.Web.Common, AppClaims, Lookups (+2 more)

### Community 70 - "dbQueries"
Cohesion: 0.27
Nodes (4): Data access, Risks & Findings, conString, dbQueries

### Community 71 - "Form"
Cohesion: 0.10
Nodes (5): Login, AddUser, Login, MainFrame, Program

### Community 72 - "NewJigRow"
Cohesion: 0.25
Nodes (8): NewJigRow, ControlNo, DateAdded, JigId, Partcode, Partname, Section, Status

### Community 73 - "subFrame (nav shell)"
Cohesion: 0.33
Nodes (6): Login (dialog), MainFrame, Program.Main, subFrame (nav shell), Auto-update, Risk #5: Update exe run from network share without signature check

### Community 74 - "MissingRow"
Cohesion: 0.33
Nodes (6): MissingRow, ControlNo, LastScanned, Partcode, Partname, Status

### Community 75 - "IDbConnectionFactory"
Cohesion: 0.20
Nodes (9): JIGControl.Web.Features.Missing, IDbConnectionFactory, MySqlConnectionFactory, MissingBySectionHandler, MissingJigsHandler, SectionMissing, Percentage, Scanned (+1 more)

### Community 77 - "ApiEndpoints.MapApiEndpoints"
Cohesion: 0.18
Nodes (7): ApiEndpoints, ApiError, ApiJigSave, ApiLoginRequest, ApiMe, ApiProgress, ApiScanRequest

### Community 78 - "JigsForm"
Cohesion: 0.36
Nodes (3): JigsForm, Expired, SessionExpiredException

### Community 79 - "JigAttachment"
Cohesion: 0.20
Nodes (10): JigAttachment, AttachmentId, FileUrl, IsImage, JigId, Kind, OriginalName, SizeBytes (+2 more)

### Community 80 - "Jig"
Cohesion: 0.15
Nodes (12): JigEditForm, Expired, Saved, Jig, ControlNo, JigId, Partcode, Partname (+4 more)

### Community 81 - "ScanRow"
Cohesion: 0.33
Nodes (6): ScanRow, ControlNo, InventoryStatus, Partname, Timestamp, User

### Community 82 - "BurnUpChart.razor"
Cohesion: 0.25
Nodes (7): DayActivity, AreaPath, F, LinePath, OnParametersSet, X, Y

### Community 84 - "DonutChart.razor"
Cohesion: 0.25
Nodes (7): F, OnParametersSet, Order, Segment, Slot, LabelCount, Segment

### Community 85 - "jig_inventory table"
Cohesion: 0.36
Nodes (7): jig_inventory table, QR code format TRCJIG|<jig_id>, InserttoDB, JIGQueries.InsertJIG, Monthly JIG scan, Web scan flow (/scan), ScanJigHandler

### Community 86 - "JIGControl.Scanner (scanning station)"
Cohesion: 0.33
Nodes (6): Code, JIGControl.Scanner (scanning station), Scan rules (server side, `ScanJigHandler` via `POST /api/scans`), Screens, Setup (per PC), ScanJigHandler

### Community 87 - "MonthColumnsChart.razor"
Cohesion: 0.33
Nodes (5): Column, F, X, Y, MonthTrend

### Community 88 - "LoginUser"
Cohesion: 0.25
Nodes (7): LoginHandler, LoginUser, Admin, Firstname, Lastname, UserId, Username

### Community 89 - "jig_masterlist.imageUrl (001_jig_image_url.sql)"
Cohesion: 0.29
Nodes (6): jig_masterlist.imageUrl (001_jig_image_url.sql), Risk #7: Antiforgery not enforced on minimal-API form posts, Risk #8: Photo upload trusts browser contentType/extension, JigPhotoEndpoints (/jig-photos/{jig_id}), PhotoStorage (share root, IsInside), UploadJigPhotoHandler

## Knowledge Gaps
- **385 isolated node(s):** `Config`, `UserId`, `Username`, `DisplayName`, `IsAdmin` (+380 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 621 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **20 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `JIGControl.Web.Common` connect `JIGControl.Web.Common` to `Features/_Imports.razor`, `JIGControl.Web (Blazor)`, `Reports.cs`, `IDbConnectionFactory`, `ApiEndpoints.MapApiEndpoints`, `IDbConnectionFactory.OpenAsync`, `NewJigs.cs`, `Components/_Imports.razor`?**
  _High betweenness centrality (0.166) - this node is a cross-community bridge._
- **Are the 6 inferred relationships involving `ReportDataset` (e.g. with `Architecture` and `Reporting`) actually correct?**
  _`ReportDataset` has 6 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Config`, `UserId`, `Username` to the rest of the system?**
  _385 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `WinForms Namespaces & Deps` be split into smaller, more focused modules?**
  _Cohesion score 0.13615819209039548 - nodes in this community are weakly interconnected._
- **Why does `ReportDataset` connect `ReportDataset` to `WinForms Namespaces & Deps`, `JIG_SummaryRow`, `Vault Architecture Docs`, `JIG Data Typed Row`, `EventArgs`, `Row Change Events`, `JIG Missing Table`, `JIG Data Table`, `.GetSchemaSerializable`, `JIG Summary Table`?**
  _High betweenness centrality (0.164) - this node is a cross-community bridge._
- **Should `JIG_SummaryRow` be split into smaller, more focused modules?**
  _Cohesion score 0.09747899159663866 - nodes in this community are weakly interconnected._
- **Why does `JigsForm` connect `JigsForm` to `ScanForm`, `Task`, `Form`, `JIGControl.Scanner.Forms`, `Label`, `Jig`, `Theme.FlatButton`?**
  _High betweenness centrality (0.104) - this node is a cross-community bridge._