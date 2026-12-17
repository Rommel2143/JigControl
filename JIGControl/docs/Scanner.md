# JIGControl.Scanner (scanning station)
Back: [[INDEX]] · Rules: [[Database]] · Web API: [[Web-App]] `/api` (the web `/scan` page was removed)

Small **.NET 10 WinForms** app (the only desktop app; the old .NET Framework WinForms app was removed) for the PCs with barcode scanners. One station = one section. It talks only to the **web API** ([[Web-App]] `/api`) — no database connection or DB password on the station. Same `jig_users` accounts as the other apps.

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
- **ScanForm** — month progress for the section (scanned / expected, %, missing), status picker (`Lookups.JigStatuses`), QR box (scanner sends Enter), green/red result banner with sound, latest 30 scans of the section this month, *Sign out* returns to login. A side panel shows *How to scan* (with, in red, **each JIG can be scanned only once per month**) and *Damaged or missing QR label?* (JIG Master List → Request sticker → reason → Send, then call IT at Local 702). The panel sizes to its text and scrolls on small windows. *JIG Master List* in the header opens JigsForm.
- **MissingForm** — the section's unscanned JIGs this month with last scan date (*Never* in red) and a filter box.
- **JigsForm** (*JIG Master List* in the header) — the section's JIG master list (`GET /api/jigs`) plus pending sticker requests (`GET /api/sticker-requests?status=Pending`). Search box filters, and a scanned QR (`TRCJIG|id`) + Enter jumps to that JIG. **Sticker** column shows "Requested <date> · <reason>"; *Waiting for sticker only* filters to those. *+ New JIG* / *Edit* (or double-click) open **JigEditForm** (new JIGs get a request automatically). *Request sticker* (button or right-click) opens **StickerRequestDialog**: big reason buttons (Damaged, Missing, Faded, Wrong info, Other), optional remark, *Send request* (`POST /api/jigs/{id}/sticker-requests`; a JIG with an open request isn't asked again). If the server lacks the sticker API the list still works and says so. Deleting JIGs and photos stays in the web app (admin).

## Scan rules (server side, `ScanJigHandler` via `POST /api/scans`)
Same as the web `ScanJigHandler` — QR `TRCJIG|<jig_id>`, JIG must exist, one scan per month (duplicate key → "already scanned") — **plus**: the JIG's `section` must equal the token's station section, otherwise it is rejected and nothing is written. An old sticker of an item moved to Robot Attachments is refused with "*X is a Robot Attachment, not a JIG*" ([[Web-App]] → Robot Attachments).

Progress and missing use the shared month rule (expected = existed by the 1st), so the numbers match the web Missing page and Dashboard.

## Look (2026-11-26)
- **LoginForm**: two panels: green station panel (app badge, *THIS STATION SCANS* section chip) and the sign-in form (rounded inputs, *Show/Hide* password, Caps Lock warning, server address and *Station settings* in the footer).
- **ScanForm**: header with section chip, operator initials and *JIG Master List* / *Sign out*; three stat cards (scanned with progress bar, still missing → list, progress %); condition as 5 big buttons instead of a dropdown; big QR box + result banner; latest scans and how-to as cards.
- **JigsForm**: **checkboxes** on every row; *Tick all shown*; the main button becomes *Request N stickers* and sends one request per ticked JIG with one reason/remark (`StickerRequestDialog` takes a list; JIGs already waiting can't be ticked and are skipped). New JIGs still get their *New JIG* request automatically on the server (`CreateJigHandler`), and the New JIG form says so.
- Shared kit in `Forms/Theme.cs`: `Card`, `InputBox`, `DialogHeader`, `RoomyRows`, primary/secondary buttons.

## Code
`StationConfig.cs` (config + section/status lists copied from web `Lookups`), `ScannerApi.cs` (HttpClient wrapper for `/api`, `SessionExpiredException` on 401), `Forms/` (UI built in code, no designer files), `Program.cs` (login → scan loop).
