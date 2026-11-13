using System.Security.Claims;
using JIGControl.Web.Common;
using JIGControl.Web.Features.Auth;
using JIGControl.Web.Features.Inventory;
using JIGControl.Web.Features.Jigs;
using JIGControl.Web.Features.Missing;
using JIGControl.Web.Features.Scan;
using JIGControl.Web.Features.Stickers;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using MySqlConnector;

namespace JIGControl.Web.Features.Api;

public sealed record ApiLoginRequest(string Username, string Password, string? Section);
public sealed record ApiScanRequest(string QrCode, string Status);
public sealed record ApiMe(int UserId, string Username, string DisplayName, string? Section, bool IsAdmin);
public sealed record ApiProgress(string Section, int Year, int Month, int Expected, int Scanned, int Missing, double Percentage);
public sealed record ApiError(string Message);
public sealed record ApiJig(int JigId, string ControlNo, string Partcode, string Partname, string Section, string? Status, DateTime? Updatestamp, string QrCode)
{
    public static ApiJig From(JigItem j) =>
        new(j.JigId, j.ControlNo, j.Partcode, j.Partname, j.Section, j.Status, j.Updatestamp, $"TRCJIG|{j.JigId}");
}
public sealed record ApiJigSave(string ControlNo, string Partcode, string Partname, string? Section, string? Status);
public sealed record ApiStickerRequest(string Reason, string? Remarks);

/// JSON API for desktop clients (JIGControl.Scanner). Same handlers and rules as the web pages.
/// Auth: POST /api/auth/login returns a bearer token (12 h); send it as "Authorization: Bearer <token>".
/// A token issued with a section is a scanning-station token: scans are limited to that section.
public static class ApiEndpoints
{
    public static void MapApiEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api").DisableAntiforgery();
        var secured = api.MapGroup("").RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme });

        api.MapGet("/lookups", () => Results.Ok(new { Lookups.Sections, Lookups.JigStatuses, StickerReasons = StickerRequests.Reasons }));

        api.MapPost("/auth/login", async (ApiLoginRequest req, LoginHandler login) =>
        {
            if (req.Section is { Length: > 0 } s && !Lookups.Sections.Contains(s))
                return Results.BadRequest(new ApiError($"Unknown section '{s}'."));
            var user = await login.Handle(req.Username?.Trim() ?? "", req.Password ?? "");
            if (user is null) return Results.Json(new ApiError("Wrong username or password."), statusCode: StatusCodes.Status401Unauthorized);

            var principal = AuthEndpoints.BuildPrincipal(user, req.Section ?? "", BearerTokenDefaults.AuthenticationScheme);
            // Writes { tokenType, accessToken, expiresIn, refreshToken }.
            return Results.SignIn(principal, authenticationScheme: BearerTokenDefaults.AuthenticationScheme);
        });

        secured.MapGet("/me", (ClaimsPrincipal u) =>
            new ApiMe(u.UserId(), u.Identity?.Name ?? "", u.DisplayName(), StationSection(u), u.IsAdmin()));

        secured.MapPost("/scans", async (ApiScanRequest req, ClaimsPrincipal u, ScanJigHandler scan) =>
        {
            if (!Lookups.JigStatuses.Contains(req.Status))
                return Results.BadRequest(new ApiError($"Unknown status '{req.Status}'."));
            return Results.Ok(await scan.Handle(req.QrCode ?? "", req.Status, u.UserId(), StationSection(u)));
        });

        secured.MapGet("/sections/{section}/progress", async (string section, int? year, int? month, MissingBySectionHandler bySection) =>
        {
            var (y, m) = Period(year, month);
            var s = (await bySection.Handle(y, m)).FirstOrDefault(x => x.Section == section);
            return s is null
                ? Results.NotFound(new ApiError($"Unknown section '{section}'."))
                : Results.Ok(new ApiProgress(section, y, m, s.Total, s.Scanned, s.Missing, s.Percentage));
        });

        secured.MapGet("/sections/{section}/scans", async (string section, int? year, int? month, int? limit, ListScannedHandler scanned) =>
        {
            var (y, m) = Period(year, month);
            var rows = await scanned.Handle(section, y, m);
            return Results.Ok(rows.Take(Math.Clamp(limit ?? 50, 1, 1000)));
        });

        secured.MapGet("/sections/{section}/missing", async (string section, int? year, int? month, MissingJigsHandler missing) =>
        {
            var (y, m) = Period(year, month);
            return Results.Ok(await missing.Handle(section, y, m));
        });

        // JIG master list. Same rules as the web JIG pages (any signed-in user may add and edit; delete stays
        // on the web, admin only). A station token only sees and changes JIGs of its own section.
        secured.MapGet("/jigs", async (string? section, ClaimsPrincipal u, ListJigsHandler list) =>
        {
            var filter = StationSection(u) ?? Lookups.SectionOrNull(section);
            return Results.Ok((await list.Handle(filter)).Select(ApiJig.From));
        });

        secured.MapGet("/jigs/{jigId:int}", async (int jigId, ClaimsPrincipal u, GetJigHandler get) =>
        {
            var jig = await get.Handle(jigId);
            return jig is null || !InStation(u, jig) ? NotFound(jigId) : Results.Ok(ApiJig.From(jig));
        });

        secured.MapPost("/jigs", async (ApiJigSave req, ClaimsPrincipal u, CreateJigHandler create, GetJigHandler get) =>
        {
            var section = StationSection(u) ?? req.Section ?? "";
            if (Invalid(req, section, requireStatus: false) is { } bad) return bad;
            try
            {
                var id = await create.Handle(req.ControlNo.Trim(), req.Partcode.Trim(), req.Partname.Trim(), section, u.UserId());
                return Results.Ok(ApiJig.From((await get.Handle(id))!));
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return Results.Conflict(new ApiError($"Control No {req.ControlNo.Trim()} already exists."));
            }
        });

        secured.MapPut("/jigs/{jigId:int}", async (int jigId, ApiJigSave req, ClaimsPrincipal u, GetJigHandler get, UpdateJigHandler update) =>
        {
            var jig = await get.Handle(jigId);
            if (jig is null || !InStation(u, jig)) return NotFound(jigId);
            if (Invalid(req, jig.Section, requireStatus: true) is { } bad) return bad;
            jig.ControlNo = req.ControlNo.Trim();
            jig.Partcode = req.Partcode.Trim();
            jig.Partname = req.Partname.Trim();
            jig.Status = req.Status;
            try
            {
                await update.Handle(jig);
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return Results.Conflict(new ApiError($"Control No {jig.ControlNo} already exists."));
            }
            return Results.Ok(ApiJig.From((await get.Handle(jigId))!));
        });

        MapJigFiles(secured);
        MapStickers(secured);
    }

    /// JIG files. Uploads are multipart/form-data with one file in the "file" field, saved under wwwroot/uploads/jigs/{jigId}/.
    private static void MapJigFiles(RouteGroupBuilder secured)
    {
        // Main photo: replaces the JIG's previous one. Returns { imageUrl }.
        secured.MapPost("/jigs/{jigId:int}/photo", async (int jigId, IFormFile? file, ClaimsPrincipal u, GetJigHandler get, UploadJigPhotoHandler upload) =>
        {
            var jig = await get.Handle(jigId);
            if (jig is null || !InStation(u, jig)) return NotFound(jigId);
            if (file is null || file.Length == 0) return Results.BadRequest(new ApiError("Send the image as multipart/form-data in a field named \"file\"."));

            await using var stream = file.OpenReadStream();
            var (imageUrl, error) = await upload.Handle(jigId, stream, file.FileName, file.ContentType ?? "", file.Length);
            return error is null ? Results.Ok(new { imageUrl }) : Results.BadRequest(new ApiError(error));
        });

        // Extra photos (up to 4) and PDF documents (up to 5). Same "file" field; the kind follows the file type.
        secured.MapGet("/jigs/{jigId:int}/attachments", async (int jigId, ClaimsPrincipal u, GetJigHandler get, ListJigAttachmentsHandler list) =>
        {
            var jig = await get.Handle(jigId);
            if (jig is null || !InStation(u, jig)) return NotFound(jigId);
            return Results.Ok(await list.Handle(jigId) ?? []);
        });

        secured.MapPost("/jigs/{jigId:int}/attachments", async (int jigId, IFormFile? file, ClaimsPrincipal u, GetJigHandler get, AddJigAttachmentHandler add) =>
        {
            var jig = await get.Handle(jigId);
            if (jig is null || !InStation(u, jig)) return NotFound(jigId);
            if (file is null || file.Length == 0) return Results.BadRequest(new ApiError("Send the file as multipart/form-data in a field named \"file\"."));

            await using var stream = file.OpenReadStream();
            var (attachment, error) = await add.Handle(jigId, stream, file.FileName, file.ContentType ?? "", file.Length, u.UserId());
            return error is null ? Results.Ok(attachment) : Results.BadRequest(new ApiError(error));
        });
    }

    /// QR sticker requests. A station token only requests and sees stickers for its own section.
    private static void MapStickers(RouteGroupBuilder secured)
    {
        // Returns { request, alreadyPending }: asking again for a JIG with an open request returns that request.
        secured.MapPost("/jigs/{jigId:int}/sticker-requests", async (int jigId, ApiStickerRequest req, ClaimsPrincipal u, GetJigHandler get, RequestStickerHandler request) =>
        {
            var jig = await get.Handle(jigId);
            if (jig is null || !InStation(u, jig)) return NotFound(jigId);
            var result = await request.Handle(jigId, req.Reason ?? "", req.Remarks, u.UserId());
            return result.Error is null
                ? Results.Ok(new { result.Request, result.AlreadyPending })
                : Results.BadRequest(new ApiError(result.Error));
        });

        // ?status=Pending|Printed|Cancelled (empty = all), ?section= for non-station tokens. Newest first, max 500.
        secured.MapGet("/sticker-requests", async (string? status, string? section, ClaimsPrincipal u, ListStickerRequestsHandler list) =>
        {
            var rows = await list.Handle(
                StickerRequests.Statuses.Contains(status) ? status : null,
                StationSection(u) ?? Lookups.SectionOrNull(section), limit: 500);
            return rows is null ? Results.BadRequest(new ApiError(StickerRequests.NotInstalled)) : Results.Ok(rows);
        });
    }

    private static bool InStation(ClaimsPrincipal u, JigItem jig) => StationSection(u) is not { } s || jig.Section == s;

    private static IResult NotFound(int jigId) => Results.NotFound(new ApiError($"JIG {jigId} was not found in this section."));

    private static IResult? Invalid(ApiJigSave req, string section, bool requireStatus)
    {
        if (string.IsNullOrWhiteSpace(req.ControlNo) || string.IsNullOrWhiteSpace(req.Partcode) || string.IsNullOrWhiteSpace(req.Partname))
            return Results.BadRequest(new ApiError("Control No, Part Code and Part Name are required."));
        if (!Lookups.Sections.Contains(section))
            return Results.BadRequest(new ApiError($"Unknown section '{section}'."));
        if (requireStatus && !Lookups.JigStatuses.Contains(req.Status))
            return Results.BadRequest(new ApiError($"Unknown status '{req.Status}'."));
        return null;
    }

    /// The section a station token is locked to, or null for a normal user token.
    private static string? StationSection(ClaimsPrincipal u) => u.Section() is { Length: > 0 } s ? s : null;

    private static (int Year, int Month) Period(int? year, int? month)
    {
        var now = DateTime.Now;
        var m = month is >= 1 and <= 12 ? month.Value : now.Month;
        return (year is >= 2020 and <= 2100 ? year.Value : now.Year, m);
    }
}
