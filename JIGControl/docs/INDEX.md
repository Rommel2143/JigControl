# JIGControl — Vault Index

System for tracking QC **JIGs** (fixtures): master list with photos and PDFs, monthly QR-scan inventory, missing-JIG reports, QR sticker requests, user accounts, and a separate Robot Attachments master list (not part of the JIG inventory). Two apps on one MySQL/MariaDB database (`jigmonitoring`):
- **Web** — Blazor Server, .NET 10, `JIGControl.Web/` — the admin/office app and the JSON API, hosted on IIS at `https://jigmonitoring.ptrci.local`
- **Scanner** — WinForms, .NET 10, `JIGControl.Scanner/` — the scanning station, one section per PC, talks only to the web `/api`

The old .NET Framework WinForms desktop app (`SystemFramework/`, namespace `QCInventoryF2`) was **removed on 2026-11-13**; it is still in git history before that date.

## Start here
- [[Architecture]] — how the two apps fit together
- [[Database]] — tables, month logic, migrations
- [[Flows]] — login, monthly scan, stickers, photos, reports
- [[Web-App]] — routes, API, photos/PDFs, sticker requests, setup
- [[Scanner]] — station setup (out of the box), screens, scan rules
- [[Risks]] — security & code-quality findings
- [[Graphify]] — how to query the knowledge graph

## Stack
**Web:** Blazor Server .NET 10 · Fluent UI Blazor 4.14.5 · Dapper 2.1.89 · MySqlConnector 2.6.2 · ClosedXML 0.105.1 · `JIGControl.Web/JIGControl.Web.csproj`.
**Scanner:** WinForms .NET 10, no NuGet packages (HttpClient + System.Text.Json) · `JIGControl.Scanner/JIGControl.Scanner.csproj`.
Solution: `JIGControl.slnx` (both projects).
**Sticker printing:** separate app **PrintLabel** (repo `D:\GIT Repos\SmallSticker`, VB.NET + Crystal Reports) prints the JIG QR stickers from the pending sticker requests; see [[Web-App]] → Printing stickers.
