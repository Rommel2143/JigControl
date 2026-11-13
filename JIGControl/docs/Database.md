# Database
Back: [[INDEX]] · Code: [[modules/Data-Access]]

MySQL/MariaDB server `PTI-027s`. JIG tables (`jig_masterlist`, `jig_inventory`, `jig_attachments`) live in database **`jigmonitoring`** (moved from `trcsystem` on 2026-11-11 with `RENAME TABLE`; no bridge views were left in `trcsystem`). Users (`jig_users`) were moved into `jigmonitoring` too (previously `trc_user.jig_users`), so every table is unqualified. WinForms connection string is hard-coded in `Database/conString.cs`; the web app uses `ConnectionStrings:JigDb`.

| Table | Purpose | Used by |
|---|---|---|
| `jig_masterlist` (jig_id, control_no, partcode, partname, section, status, timestamp, updatestamp, imageUrl*) | master list of JIGs | AddJIG, ManageJIG, Model/JIG, JIGQueries |
| `jig_inventory` (record_id, QRcode, jig_id, user_id, inventory_status, inventory_remarks, timestamp, scan_month, scan_year) | monthly scan records; UNIQUE (QRcode + scan_month/scan_year) → MySQL error 1062 = "already scanned this month" | JIGQueries, JIGInventory, reports |
| `jig_users` (user_id, username, password, firstname, lastname, admin) | accounts (in `jigmonitoring` since 2026-11-11; previously `trc_user`) | User, AddUser, manageOtherUser |

QR code format: `TRCJIG|<jig_id>` (validated in `JIGQueries.InsertJIG` and web `ScanJigHandler`).

## Month logic (shared by both apps)
- Every per-month query filters `jig_inventory.scan_month` / `scan_year` (never `MONTH(timestamp)`): `JIGInventory`, `ReportDataset`, `Dashboard`, web `InventoryQueries`, `Reports`.
- "Date added" of a JIG = `jig_masterlist.timestamp`; the web `/new-jigs` page groups JIGs by it (assumes the column is set on insert and never auto-updated, the same assumption the missing logic makes).
- All web pages use this rule (Reports included since 2026-10-30); WinForms `printGraph` still uses end-of-month ([[Risks]] #9).
- A JIG counts toward a month only if `jig_masterlist.timestamp` (creation) is on/before that month — "missing" = existed by the 1st, no scan row that month (`ListMissingHandler`).

\*`imageUrl` is added by the web app migration (`JIGControl.Web/Database/001_jig_image_url.sql`): web path of the JIG's main photo (`/uploads/jigs/{jig_id}/...`; older rows may hold a share path). Migration `002_jig_attachments.sql` adds table `jig_attachments` (attachment_id, jig_id, kind image/pdf, file_url, original_name, size_bytes, user_id, uploaded_at) for up to 4 extra photos and 5 PDFs per JIG. See [[Web-App]].
