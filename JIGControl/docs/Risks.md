# Risks & Findings
Back: [[INDEX]]

Numbers are kept stable because other notes link to them.

1. **Database password in git history** — the removed WinForms app had the `Inventory` account's password hard-coded in `Database/conString.cs`, and the GitHub repo is public, so it is still readable in old commits. **Open: change that MySQL password** (then update `appsettings.Production.json` / user-secrets). The current apps keep the connection string out of git.
2. **Plain-text passwords** in `jig_users`; reset sets the password to `''` (web `ResetPasswordHandler`). Kept for compatibility with existing data; hashing would need a one-time migration of all users.
3. ~~SQL injection in the WinForms app~~ — gone with the app (removed 2026-11-13). All web SQL is parameterized (Dapper).
4. ~~Inconsistent error handling in WinForms `dbQueries`~~ — gone with the app.
5. ~~WinForms update check ran an exe from a network share~~ — gone with the app.
6. ~~**JIG delete not admin-gated**~~ — **fixed 2026-10-30**: Delete / Remove photo (and removing extra photos/PDFs) are admin-only and re-checked in the handlers' callers.
7. ~~**Antiforgery not enforced on minimal-API form posts**~~ — **fixed 2026-10-30**: `/logout` calls `IAntiforgery.IsRequestValidAsync`. Any new hand-read form endpoint must do the same.
8. Image uploads trust the browser's content type + extension (PDFs are checked for the `%PDF` header); files are only served from inside `wwwroot/uploads` (`PhotoStorage.Resolve`), which limits the impact.
9. ~~**Two definitions of "expected this month"**~~ — fixed: every count uses *existed by the 1st* (the WinForms end-of-month report is gone).
10. ~~**API over plain HTTP**~~ — the site now runs on HTTPS (`https://jigmonitoring.ptrci.local`, self-signed; the scanner pins it, browsers need the certificate installed). Bearer tokens can't be revoked early (rotate the Data Protection keys to invalidate all).
11. **Scanner station settings have no sign-in** (by request, 2026-11-13): anyone at a station can switch its section. Scans are still locked to the saved section by the server.
12. **Pinned certificate expires 2027-11-04** — after renewal, update `StationConfig.DefaultCertificateThumbprint` or set `CertificateThumbprint` in each station's `station.json` (or install the new certificate in Windows). See [[Scanner]].

See [[Web-App]].
