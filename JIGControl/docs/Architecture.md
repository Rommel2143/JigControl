# Architecture
Back: [[INDEX]]

```
Scanner PCs (JIGControl.Scanner, one section each)
   │  HTTPS, bearer token locked to the station's section
   ▼
JIGControl.Web on IIS ── /api (JSON) ─┐
   │  browsers: cookie auth            ├─ *Handler classes (Dapper SQL) ──> MariaDB `jigmonitoring`
   └─ Blazor pages ────────────────────┘                                   (PTI-027s)
        files: wwwroot/uploads (photos, PDFs)
```

- **One source of rules**: every rule (QR format, one scan per month, section lock, "expected = existed by the 1st", sticker de-duplication) lives in web handlers. The scanner has no database connection or DB password; it only calls `/api` ([[Scanner]]).

## Web (JIGControl.Web)
```
Program.cs ──> cookie + bearer auth ──> Routes (AuthorizeRouteView) ──> MainLayout ──> Features/<Slice>/*Page.razor
                                                                                      └─ @inject <X>Handler ──> IDbConnectionFactory ──> MySQL
```
- **Vertical slices**: one folder per feature (`Features/Jigs`, `Stickers`, `Missing`, ...); every class ending in `Handler` is auto-registered by `SliceRegistration.AddFeatureSlices`.
- **Minimal-API endpoints** for things pages can't do: `MapAuthEndpoints` (logout), `MapJigPhotoEndpoints` (`/uploads`, `/jig-photos`), `MapReportEndpoints` and `MapStickerEndpoints` (Excel), `MapApiEndpoints` (`/api`).
- **Config**: `ConnectionStrings:JigDb` from user-secrets (dev) or git-ignored `appsettings.Production.json` (server). See [[Web-App]].

## Scanner (JIGControl.Scanner)
`Program` → SettingsForm (first run: pick section) → LoginForm → ScanForm (+ JigsForm, JigEditForm, MissingForm, StickerRequestDialog). UI built in code, no designer files. `ScannerApi` wraps `/api`; `ServerTrust` pins the server's self-signed certificate.
