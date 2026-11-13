# JIGControl.Scanner (scanning station)
Back: [[INDEX]] · Rules: [[Database]] · Web API: [[Web-App]] `/api` (the web `/scan` page was removed)

Small **.NET 10 WinForms** app for the PCs with barcode scanners. One station = one section. It talks only to the **web API** ([[Web-App]] `/api`) — no database connection or DB password on the station. Same `jig_users` accounts as the other apps.

## Setup (per PC)
1. Publish: `dotnet publish JIGControl.Scanner -c Release -r win-x64 --self-contained` (or install the .NET 10 Desktop Runtime and copy the normal build).
2. Start the app. Nothing else to install or configure: the address defaults to **`https://jigmonitoring.ptrci.local`** and the server's self-signed certificate is trusted by the app itself (`ServerTrust.cs`, pinned thumbprint `50782DBF…076F` from `\\ptif1-ds\SystemServer\SystemAccess\Profiles\JigMonitoring.json`), so the `.cer` does **not** have to be installed on station PCs. On a new install it opens **SettingsForm** with the address filled in (also the *⚙ Settings* button on the login screen):
   - Web app address — prefilled; change only for testing (e.g. `http://localhost:5183`).
   - Section — this station's section: the only thing to choose.
   - Certificate trust: certificates Windows trusts work as usual; otherwise only the pinned certificate is accepted, for the right host name and only while in date. **The certificate expires 2027-11-04**: after the server gets a new one, either install it on the stations or put its thumbprint in `station.json` as `"CertificateThumbprint"` (or update `StationConfig.DefaultCertificateThumbprint` and redeploy).
   - Saving needs **no sign-in**: anyone at the station can change the address and section. It checks that the address answers (`GET /api/lookups`); if not, it asks before saving anyway (for setting up while the server is down). Scans are still locked to the saved section by the token the station gets at login.
3. Settings are saved to `%ProgramData%\JIGControl\Scanner\station.json` (writable even when installed in Program Files). A `station.json` next to the exe is still read when that file is absent (development; git-ignored, `station.example.json` shows the format).

## Screens
- **LoginForm** — `POST /api/auth/login` with username, password and the station section → 12 h bearer token locked to that section (passwords are still plain text in the DB, [[Risks]] #2). When the token expires the station shows a message and returns to login. *⚙ Settings* opens SettingsForm; after a save the login screen reopens for the new section.
- **ScanForm** — month progress for the section (scanned / expected, %, missing), status picker (`Lookups.JigStatuses`), QR box (scanner sends Enter), green/red result banner with sound, latest 30 scans of the section this month, *Sign out* returns to login. A *How to scan* panel shows the steps and, in red, that **each JIG can be scanned only once per month**. *JIG Master List* in the header opens JigsForm.
- **MissingForm** — the section's unscanned JIGs this month with last scan date (*Never* in red) and a filter box.
- **JigsForm** — the section's JIG master list (`GET /api/jigs`) with a filter; *+ New JIG* and *Edit* (or double-click) open **JigEditForm** (control no, part code, part name; status when editing; QR code shown). Adds go to the station's section. Deleting JIGs and photos stays in the web app (admin).

## Scan rules (server side, `ScanJigHandler` via `POST /api/scans`)
Same as web `ScanJigHandler` / WinForms `JIGQueries.InsertJIG` — QR `TRCJIG|<jig_id>`, JIG must exist, one scan per month (duplicate key → "already scanned") — **plus**: the JIG's `section` must equal the token's station section, otherwise it is rejected and nothing is written.

Progress and missing use the shared month rule (expected = existed by the 1st), so the numbers match the web Missing page and Dashboard.

## Code
`StationConfig.cs` (config + section/status lists copied from web `Lookups`), `ScannerApi.cs` (HttpClient wrapper for `/api`, `SessionExpiredException` on 401), `Forms/` (UI built in code, no designer files), `Program.cs` (login → scan loop).
