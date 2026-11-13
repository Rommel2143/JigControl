# Graph Report - JIGControl  (2026-11-09)

## Corpus Check
- 131 files · ~45,155 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 32 file(s) not represented in the graph (top: .resx 18, (none) 3, .rdlc 3)

## Summary
- 1307 nodes · 2491 edges · 94 communities (73 shown, 21 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 240 edges (avg confidence: 0.89)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `d9116560`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- WinForms Namespaces & Deps
- InventoryQueries.cs
- JIG_SummaryRow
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
- PhotoStorage
- subFrame
- JIG Data Table
- Web Account Page
- Add JIG Form
- DB Connection (Both Apps)
- Launch Settings
- Resources & Settings
- ManageJIG
- jig_masterlist & Web Risks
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
- Features/_Imports.razor
- MissingJigRow
- Stack & Excel Export
- JIGControl.Web (Blazor)
- Web Project & Packages
- DateTime
- JIGControl.Web.Common
- Users & Passwords
- JigListPage.razor
- ScannerApi
- Reconnect Modal JS
- ClaimsPrincipal
- ReportDataset
- Web Routing
- StationConfig
- Login Flows (Both Apps)
- Web App Root
- ScannedRow
- JigItem
- UserRow Model
- Vault Index
- Minor Cluster 61
- JIG module
- Minor Cluster 63
- Minor Cluster 64
- IDbConnectionFactory
- dbQueries
- Form
- NewJigRow
- Label
- ScannerApi.cs
- IDbConnectionFactory
- IContainer
- ApiEndpoints.MapApiEndpoints
- JigsForm
- JigAttachment
- Jig
- ApiEndpoints.cs
- BurnUpChart.razor
- AddJigAttachmentHandler.Handle
- DonutChart.razor
- jig_inventory table
- JIGControl.Scanner (scanning station)
- MonthColumnsChart.razor
- LoginUser
- SectionSummary
- JigCard.razor
- ProgressRing.razor
- Sparkline.razor

## God Nodes (most connected - your core abstractions)
1. `ReportDataset` - 52 edges
2. `JIGInventory` - 37 edges
3. `JIG_DataDataTable` - 29 edges
4. `subFrame` - 28 edges
5. `JIG_DataRow` - 28 edges
6. `JIG_MissingDataTable` - 26 edges
7. `JIG_SummaryDataTable` - 25 edges
8. `JIGControl.Web.Common` - 24 edges
9. `AddJIG` - 24 edges
10. `ScanForm` - 22 edges

## Surprising Connections (you probably didn't know these)
- `Code` --references--> `SessionExpiredException`  [INFERRED]
  docs/Scanner.md → JIGControl.Scanner/ScannerApi.cs
- `Reporting module` --references--> `JIG_MissingDataTable`  [INFERRED]
  docs/modules/Reporting.md → SystemFramework/JIG/Reporting/ReportDataset.Designer.cs
- `Architecture` --references--> `JIGInventory`  [INFERRED]
  docs/Architecture.md → SystemFramework/JIG/JIGInventory.Designer.cs
- `Monthly JIG scan` --references--> `JIGInventory`  [INFERRED]
  docs/Flows.md → SystemFramework/JIG/JIGInventory.Designer.cs
- `JIG module` --references--> `JIGInventory`  [INFERRED]
  docs/modules/JIG.md → SystemFramework/JIG/JIGInventory.Designer.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Shared per-month inventory logic** — docs_database_month_logic, docs_modules_jig_jiginventory, docs_modules_reporting_reportdataset, docs_modules_dashboard_dashboard, docs_web_app_listmissinghandler, docs_database_missing_jig_definition [EXTRACTED 1.00]
- **Web JIG photo storage** — docs_web_app_uploadjigphotohandler, docs_web_app_photostorage, docs_web_app_jigphotoendpoints, docs_database_imageurl_column, docs_risks_photo_upload_content_trust [INFERRED 0.85]
- **Monthly QR scan pipeline (both apps)** — docs_modules_jig_jiginventory, docs_modules_jig_jigqueries_insertjig, docs_web_app_scanjighandler, docs_database_qr_code_format, docs_database_unique_monthly_scan_constraint, docs_database_jig_inventory [INFERRED 0.95]

## Communities (94 total, 21 thin omitted)

### Community 0 - "WinForms Namespaces & Deps"
Cohesion: 0.13
Nodes (11): QCInventoryF2.Database, QCInventoryF2.Model, QCInventoryF2.usercontrol, QCInventoryF2.JIG.Reporting, QCInventoryF2.JIG, QCInventoryF2.Reports, QCInventoryF2, QCInventoryF2.Account (+3 more)

### Community 1 - "InventoryQueries.cs"
Cohesion: 0.20
Nodes (9): JIGControl.Web.Features.Inventory, ListMissingHandler, ListScannedHandler, MissingRow, ControlNo, JigId, Partcode, Partname (+1 more)

### Community 2 - "JIG_SummaryRow"
Cohesion: 0.10
Nodes (11): JIG_MissingRow, control_no, jig_id, partcode, partname, section, JIG_SummaryRow, percentage (+3 more)

### Community 4 - "Add User & Account Forms"
Cohesion: 0.10
Nodes (6): Account module, accountSettings, AddUser, changeCredentials, changePassword, User

### Community 6 - "JIG Data Typed Row"
Cohesion: 0.11
Nodes (9): JIG_DataRow, control_no, inventory_status, jig_id, partcode, partname, section, timestamp (+1 more)

### Community 7 - "Web JIG Edit & Photo UI"
Cohesion: 0.06
Nodes (25): ChildContent, FluentInputFile, FluentInputFileEventArgs, FluentProgress, JigAttachment, DeleteAsync, OnAttachmentsUploadedAsync, OnParametersSetAsync (+17 more)

### Community 8 - "EventArgs"
Cohesion: 0.09
Nodes (3): MissingJigReport, printData, printGraph

### Community 9 - "Reports.cs"
Cohesion: 0.15
Nodes (10): JIGControl.Web.Features.Missing, MonthCard, Percentage, ScanMonth, ScanYear, TotalMaster, TotalScanned, MonthCardsHandler (+2 more)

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
Cohesion: 0.12
Nodes (10): Login (dialog), MainFrame, Program.Main, subFrame (nav shell), Auto-update, Dashboard, DashboardCards (LoadSummary), Risk #5: Update exe run from network share without signature check (+2 more)

### Community 16 - "JIG Inventory Screen"
Cohesion: 0.12
Nodes (3): Reporting, JIGInventory, ExportData

### Community 17 - "PhotoStorage"
Cohesion: 0.28
Nodes (4): PhotoStorage, UploadsRoot, RemoveJigPhotoHandler, UploadJigPhotoHandler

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

### Community 26 - "jig_masterlist & Web Risks"
Cohesion: 0.14
Nodes (13): jig_masterlist.imageUrl (001_jig_image_url.sql), jig_masterlist table, AddJIG, ManageJIG, Model.JIG (getDetails), Risk #7: Antiforgery not enforced on minimal-API form posts, Risk #6: Web JIG delete not admin-gated, Risk #8: Photo upload trusts browser contentType/extension (+5 more)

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
Cohesion: 0.22
Nodes (10): Missing JIG = existed by the 1st, no scan row that month, Microsoft.Reporting.WinForms (RDLC), JIGInventory, JIGQueries.InsertJIG / InserttoDB, Features/Reports (SectionSummaryHandler + Excel export endpoint), printData / MissingJigReport / printGraph, ReportDataset (JIG_Data, JIG_Missing, JIG_Summary), ListMissingHandler (+2 more)

### Community 31 - "Components/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

### Community 32 - "NewJigsPage.razor"
Cohesion: 0.10
Nodes (17): LoadYearAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField, FluentPaginator (+9 more)

### Community 33 - "ScanForm"
Cohesion: 0.20
Nodes (3): MissingForm, ScanForm, SignedOut

### Community 34 - "MissingPage.razor"
Cohesion: 0.08
Nodes (21): Bar, LoadAsync, OnInitializedAsync, FluentAnchor, FluentCard, FluentDataGrid, FluentDivider, FluentNumberField (+13 more)

### Community 36 - "Web Login Page"
Cohesion: 0.14
Nodes (10): DataAnnotationsValidator, EditForm, InputText, OnInitialized, OnInitialized, PageTitle, SignInAsync, route:/login (+2 more)

### Community 37 - "Vault Architecture Docs"
Cohesion: 0.24
Nodes (6): Architecture, Database, Flows, Monthly JIG scan, Web JIG photo upload flow, Graphify knowledge graph

### Community 38 - "Features/_Imports.razor"
Cohesion: 0.14
Nodes (13): JIGControl.Web, JIGControl.Web.Components, JIGControl.Web.Components.Layout, Microsoft.AspNetCore.Authorization, Microsoft.AspNetCore.Components.Authorization, Microsoft.AspNetCore.Components.Forms, Microsoft.AspNetCore.Components.Routing, Microsoft.AspNetCore.Components.Web (+5 more)

### Community 39 - "MissingJigRow"
Cohesion: 0.20
Nodes (10): MissingJigRow, ControlNo, DateAdded, JigId, LastScanned, LastScanStatus, Partcode, Partname (+2 more)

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
Cohesion: 0.19
Nodes (15): JIGControl.Web.Features.Admin, MissingRow, ControlNo, LastScanned, Partcode, Partname, Status, AdminActivity (+7 more)

### Community 44 - "JIGControl.Web.Common"
Cohesion: 0.13
Nodes (9): JIGControl.Web.Features.Auth, JIGControl.Web.Features.Reports, JIGControl.Web.Features.Api, JIGControl.Web.Common, AppClaims, Lookups, LoginHandler, Microsoft.AspNetCore.Authentication (+1 more)

### Community 45 - "Users & Passwords"
Cohesion: 0.25
Nodes (9): User static session class (UserID, UserName, isAdmin, userSection), trc_user.jig_users table, accountSettings / changePassword / changeCredentials / setSection, AddUser, manageOtherUser, User (getUser, ChangePassword, ResetPassword, UpdateCredential), Risk #2: Plain-text passwords; ResetPassword sets empty, ChangePasswordHandler / UpdateProfileHandler (+1 more)

### Community 46 - "JigListPage.razor"
Cohesion: 0.09
Nodes (20): JigCard, LoadAsync, NewJig, OnInitializedAsync, OpenRow, FluentButton, FluentDataGrid, FluentDivider (+12 more)

### Community 47 - "ScannerApi"
Cohesion: 0.14
Nodes (6): ApiError, Progress, ScannerApi, Section, ScanResult, TokenResponse

### Community 48 - "Reconnect Modal JS"
Cohesion: 0.32
Nodes (6): handleReconnectStateChanged(), reconnectModal, resumeButton, retry(), retryButton, retryWhenDocumentBecomesVisible()

### Community 49 - "ClaimsPrincipal"
Cohesion: 0.17
Nodes (3): ClaimsPrincipalExtensions, AuthEndpoints, JigPhotoEndpoints

### Community 50 - "ReportDataset"
Cohesion: 0.09
Nodes (7): ReportDataset, JIG_Data, JIG_Missing, JIG_Summary, Relations, SchemaSerializationMode, Tables

### Community 51 - "Web Routing"
Cohesion: 0.29
Nodes (6): AuthorizeRouteView, FocusOnNavigate, Found, NotAuthorized, RedirectToLogin, Router

### Community 52 - "StationConfig"
Cohesion: 0.14
Nodes (8): JIGControl.Scanner, Program, Lookups, StationConfig, ApiUrl, LocalPath, SavePath, Section

### Community 53 - "Login Flows (Both Apps)"
Cohesion: 0.33
Nodes (5): Login flow (WinForms), User.getUser (plain-text compare), Web login flow (/login -> cookie jigcontrol.auth), AuthEndpoints.BuildPrincipal, LoginHandler

### Community 54 - "Web App Root"
Cohesion: 0.33
Nodes (5): HeadOutlet, ImportMap, ReconnectModal, ResourcePreloader, Routes

### Community 55 - "ScannedRow"
Cohesion: 0.25
Nodes (8): ScannedRow, ControlNo, InventoryStatus, Partname, RecordId, Section, Timestamp, User

### Community 56 - "JigItem"
Cohesion: 0.17
Nodes (11): ApiJig, JigItem, ControlNo, ImageUrl, JigId, Partcode, Partname, PhotoSrc (+3 more)

### Community 58 - "UserRow Model"
Cohesion: 0.33
Nodes (6): UserRow, Admin, Firstname, Lastname, UserId, Username

### Community 59 - "Vault Index"
Cohesion: 0.50
Nodes (4): JIGControl — Vault Index, Modules, Stack, Start here

### Community 61 - "Minor Cluster 61"
Cohesion: 0.67
Nodes (3): Graph god nodes (ReportDataset, JIGInventory, subFrame, AddJIG, ManageJIG, manageOtherUser), graphify query/path/explain/update commands, graphify-out outputs (graph.html, graph.json, GRAPH_REPORT.md)

### Community 62 - "JIG module"
Cohesion: 0.19
Nodes (9): JIG module, JIGQueries, JIG, ControlNo, JigID, Partcode, Partname, Section (+1 more)

### Community 69 - "IDbConnectionFactory"
Cohesion: 0.16
Nodes (11): JIGControl.Web.Features.Scan, JIGControl.Web.Features.Jigs, JigAttachments, ListJigAttachmentsHandler, RemoveJigAttachmentHandler, CreateJigHandler, DeleteJigHandler, GetJigHandler (+3 more)

### Community 70 - "dbQueries"
Cohesion: 0.19
Nodes (4): Data access, Risks & Findings, conString, dbQueries

### Community 71 - "Form"
Cohesion: 0.14
Nodes (4): Login, Login, MainFrame, Program

### Community 72 - "NewJigRow"
Cohesion: 0.17
Nodes (13): JIGControl.Web.Features.NewJigs, NewJigDashboard, NewJigDashboardHandler, NewJigRow, ControlNo, DateAdded, JigId, Partcode (+5 more)

### Community 73 - "Label"
Cohesion: 0.12
Nodes (10): JIGControl.Scanner.Forms, JigEditForm, Expired, Saved, LoginForm, NewConfig, Operator, SettingsForm (+2 more)

### Community 74 - "ScannerApi.cs"
Cohesion: 0.13
Nodes (11): Operator, DisplayName, IsAdmin, UserId, Username, ScanRow, ControlNo, InventoryStatus (+3 more)

### Community 75 - "IDbConnectionFactory"
Cohesion: 0.12
Nodes (16): JIGControl.Web.Features.Missing, JIGControl.Web.Features.Account, JIGControl.Web.Features.Users, IDbConnectionFactory, MySqlConnectionFactory, ChangePasswordHandler, UpdateProfileHandler, MissingBySectionHandler (+8 more)

### Community 78 - "JigsForm"
Cohesion: 0.36
Nodes (3): JigsForm, Expired, SessionExpiredException

### Community 79 - "JigAttachment"
Cohesion: 0.20
Nodes (10): JigAttachment, AttachmentId, FileUrl, IsImage, JigId, Kind, OriginalName, SizeBytes (+2 more)

### Community 80 - "Jig"
Cohesion: 0.22
Nodes (9): Jig, ControlNo, JigId, Partcode, Partname, QrCode, Section, Status (+1 more)

### Community 81 - "ApiEndpoints.cs"
Cohesion: 0.22
Nodes (5): ApiJigSave, ApiLoginRequest, ApiMe, ApiProgress, ApiScanRequest

### Community 82 - "BurnUpChart.razor"
Cohesion: 0.25
Nodes (7): DayActivity, AreaPath, F, LinePath, OnParametersSet, X, Y

### Community 84 - "DonutChart.razor"
Cohesion: 0.25
Nodes (7): F, OnParametersSet, Order, Segment, Slot, LabelCount, Segment

### Community 85 - "jig_inventory table"
Cohesion: 0.38
Nodes (6): jig_inventory table, QR code format TRCJIG|<jig_id>, InserttoDB, JIGQueries.InsertJIG, Web scan flow (/scan), ScanJigHandler

### Community 86 - "JIGControl.Scanner (scanning station)"
Cohesion: 0.33
Nodes (6): Code, JIGControl.Scanner (scanning station), Scan rules (server side, `ScanJigHandler` via `POST /api/scans`), Screens, Setup (per PC), ScanJigHandler

### Community 87 - "MonthColumnsChart.razor"
Cohesion: 0.33
Nodes (5): Column, F, X, Y, MonthTrend

### Community 88 - "LoginUser"
Cohesion: 0.33
Nodes (6): LoginUser, Admin, Firstname, Lastname, UserId, Username

### Community 89 - "SectionSummary"
Cohesion: 0.33
Nodes (6): SectionSummary, Percentage, Scanned, Section, TotalJig, TotalMissing

## Knowledge Gaps
- **383 isolated node(s):** `Saved`, `Expired`, `Expired`, `SignedOut`, `UserId` (+378 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 614 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **21 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ReportDataset` connect `ReportDataset` to `WinForms Namespaces & Deps`, `JIG_SummaryRow`, `Vault Architecture Docs`, `JIG Data Typed Row`, `EventArgs`, `Row Change Events`, `JIG Missing Table`, `JIG Inventory Screen`, `JIG Data Table`, `.GetSchemaSerializable`, `JIG Summary Table`?**
  _High betweenness centrality (0.164) - this node is a cross-community bridge._
- **Are the 6 inferred relationships involving `ReportDataset` (e.g. with `Architecture` and `Reporting`) actually correct?**
  _`ReportDataset` has 6 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Saved`, `Expired`, `Expired` to the rest of the system?**
  _383 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `WinForms Namespaces & Deps` be split into smaller, more focused modules?**
  _Cohesion score 0.13333333333333333 - nodes in this community are weakly interconnected._
- **Why does `JIGControl.Web.Common` connect `JIGControl.Web.Common` to `InventoryQueries.cs`, `IDbConnectionFactory`, `Features/_Imports.razor`, `NewJigRow`, `JIGControl.Web (Blazor)`, `Reports.cs`, `IDbConnectionFactory`, `DateTime`, `PhotoStorage`, `ApiEndpoints.cs`, `Components/_Imports.razor`?**
  _High betweenness centrality (0.152) - this node is a cross-community bridge._
- **Should `JIG_SummaryRow` be split into smaller, more focused modules?**
  _Cohesion score 0.09747899159663866 - nodes in this community are weakly interconnected._
- **Why does `JIGControl.Web.Features.Missing` connect `Reports.cs` to `ApiEndpoints.cs`, `AdminDashboardPage.razor`?**
  _High betweenness centrality (0.115) - this node is a cross-community bridge._