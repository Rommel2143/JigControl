# Database
Back: [[INDEX]]

MariaDB 10.4 on `PTI-027s`, database **`jigmonitoring`**. All JIG tables and `jig_users` were moved there on 2026-11-11 (from `trcsystem` and `trc_user`, with `RENAME TABLE`; nothing was left behind), so every query uses unqualified table names. Only the web app connects (`ConnectionStrings:JigDb`, [[Web-App]]); the scanner goes through `/api`.

| Table | Purpose | Code |
|---|---|---|
| `jig_masterlist` (jig_id, control_no, partcode, partname, section, status, timestamp, updatestamp, imageUrl) | master list of JIGs; `timestamp` = date added | `Features/Jigs` |
| `jig_inventory` (record_id, QRcode, jig_id, user_id, inventory_status, inventory_remarks, timestamp, scan_month, scan_year) | monthly scan records; UNIQUE (QRcode + scan_month/scan_year) → MySQL error 1062 = "already scanned this month" | `ScanJigHandler`, Inventory, Missing, Reports, Admin |
| `jig_users` (user_id, username, password, firstname, lastname, admin) | accounts (plain-text passwords, [[Risks]] #2) | Auth, Users, Account |
| `jig_attachments` (attachment_id, jig_id, kind image/pdf, file_url, original_name, size_bytes, user_id, uploaded_at) | up to 4 extra photos + 5 PDFs per JIG | `JigAttachments.cs` |
| `jig_sticker_requests` (request_id, jig_id, reason, remarks, status Pending/Printed/Cancelled, requested_by, requested_at, handled_by, handled_at) | QR sticker requests; one Pending per JIG (kept by the app) | `Features/Stickers` |
| `robot_masterlist` (robot_id, control_no, partcode, partname, section, status, imageUrl, former_jig_id, moved_by, moved_at, timestamp, updatestamp) | Robot Attachments: not JIGs, never scanned or counted; `former_jig_id` = old jig_id when moved from `jig_masterlist`; UNIQUE (section, control_no) and (former_jig_id) | `Features/Robots` |
| `robot_files` (file_id, robot_id, kind image/pdf, file_url, original_name, size_bytes, user_id, uploaded_at) | extra photos + PDFs of Robot Attachments | `Features/Robots` |

Moving a JIG to Robot Attachments deletes its `jig_masterlist` row but keeps its `jig_inventory` rows; those are ignored because **every inventory count joins `jig_masterlist`** (keep it that way in new queries), and they count again if the item is moved back with its old id.

QR code format: `TRCJIG|<jig_id>` (validated in `ScanJigHandler`).

## Month logic
- Every per-month query filters `jig_inventory.scan_month` / `scan_year` (never `MONTH(timestamp)`).
- A JIG is **expected** in a month if `DATE(jig_masterlist.timestamp)` is on/before the 1st of that month; **missing** = expected and no scan row that month. Used by every page and the API.
- "Date added" of a JIG = `jig_masterlist.timestamp`; `/new-jigs` groups JIGs by it (assumes the column is set on insert and never auto-updated).

## Migrations (`JIGControl.Web/Database/`, run once against `jigmonitoring`)
1. `001_jig_image_url.sql` — `jig_masterlist.imageUrl` (main photo web path).
2. `002_jig_attachments.sql` — `jig_attachments`.
3. `003_jig_sticker_requests.sql` — `jig_sticker_requests`. Until it is run, sticker features show "not set up yet" and creating JIGs still works (the automatic request is skipped).
4. `004_robot_attachments.sql` — `robot_masterlist` + `robot_files` (Robot Attachments). Until it is run, `/robots` shows "not set up yet" and moving fails with that message.
5. `005_clean_scan_statuses.sql` — data cleanup: rewrites old `jig_inventory.inventory_status` spellings ("INUSE", "IN USE", "AVAILABLE") to the standard statuses; unrecognised values (a QR code scanned into the field) become `Other` with the original kept in `inventory_remarks`. Preview query first, ends uncommitted. New scans are normalised by `ScanJigHandler` (`Lookups.CanonicalStatus`), and the dashboard folds variants the same way.
