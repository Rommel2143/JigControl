# Flows
Back: [[INDEX]]

- **Web login**: `/login` (static SSR form) → `LoginHandler` (plain-text compare on `jig_users`, [[Risks]] #2) → `AuthEndpoints.BuildPrincipal` → cookie `jigcontrol.auth` (12 h sliding). No section at sign-in; pages have a section dropdown.
- **Scanner login**: `POST /api/auth/login {username, password, section}` → 12 h bearer token carrying the station's section → `GET /api/me`.
- **Monthly scan**: scanner QR box (the barcode scanner sends Enter) → `POST /api/scans {qrCode, status}` → `ScanJigHandler.Handle(qr, status, userId, stationSection)`: QR must be `TRCJIG|<jig_id>`, JIG must exist and belong to the station's section, one scan per JIG per month (unique index; `MySqlErrorCode.DuplicateKeyEntry` → "already scanned").
- **New JIG**: web `/jigs/new` or scanner *JIG Master List → + New JIG* → `CreateJigHandler` inserts the JIG **and** a `New JIG` sticker request.
- **Sticker request**: scanner *JIG Master List → Request sticker* (select or scan the JIG → tap a reason → Send) or web JIG page *Request sticker* → `RequestStickerHandler` (one Pending request per JIG; asking again returns the open one) → admins see it on `/stickers` → **Print stickers** opens the label print page (`/stickers/print`, RING label printer), then *Mark printed*; `/stickers` can also *Mark printed* / *Cancel* / *Reopen* and export to Excel.
- **Photos & PDFs**: web JIG page or `/api/jigs/{id}/photo|attachments` → saved in `wwwroot/uploads/jigs/{jig_id}/` → served to signed-in users via `/uploads/...`.
- **Missing JIGs**: `/missing` → month/year → `MissingBySectionHandler` (expected / scanned / missing per section) → click a section → `MissingJigsHandler` list with last scan (or *Never*). Scanner: *View missing JIGs* → `GET /api/sections/{s}/missing`.
- **Dashboard**: `/` → `AdminDashboardHandler` + `MissingBySectionHandler`: plain-language hero (ring, pace badge, headline like "1 JIG still missing", sentence naming the sections), 4 icon KPI cards (total, scanned, still missing, new; change vs last month), daily progress with even-pace line, section tiles with mini rings (missing first, red when incomplete; empty sections listed in a note), month-by-month card: completion-rate chart with a collapsible monthly table under it (starts collapsed; scanned of expected, missing status, completion %, new JIGs; months with nothing expected hidden), JIGs-by-section donut (7 largest colored, rest grouped as Other), master list by JIG status donut, top scanners with person icons (scan-status donut removed: the master list status is the current one). Monthly new = JIGs added to the master list that month; monthly missing = expected − scanned.
- **New JIGs per month (admin)**: `/new-jigs` → section × month grid of JIGs added + running totals.
- **Exports**: `/reports/export?kind=scanned|missing|summary|new|missing-all` and `/stickers/export` → ClosedXML workbooks.

See [[Web-App]] and [[Scanner]].
