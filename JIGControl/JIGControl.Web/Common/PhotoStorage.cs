namespace JIGControl.Web.Common;

/// JIG photos live under the web root: wwwroot/uploads/jigs/{jig_id}/{guid}.jpg, and jig_masterlist.imageUrl
/// stores the web path "/uploads/jigs/{jig_id}/{guid}.jpg". They are served by GET /uploads/... for signed-in
/// users only (see JigPhotoEndpoints), not as public static files.
/// Older rows may still hold a full path on the network share (PhotoStorage:LegacySharePath); those photos are
/// still shown and deleted, but new uploads always go to wwwroot/uploads.
public sealed class PhotoStorage
{
    public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    public const long MaxBytes = 10 * 1024 * 1024;
    public const string WebPrefix = "/uploads/";

    /// Physical folder behind /uploads/ (wwwroot/uploads).
    public string UploadsRoot { get; }

    private readonly string? _legacyRoot;

    public PhotoStorage(IConfiguration config, IWebHostEnvironment env)
    {
        var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        UploadsRoot = Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(UploadsRoot);
        var legacy = config["PhotoStorage:LegacySharePath"];
        _legacyRoot = string.IsNullOrWhiteSpace(legacy) ? null : legacy;
    }

    /// Saves a new photo for a JIG and returns its web path for imageUrl.
    public async Task<string> SaveAsync(int jigId, Stream content, string ext, CancellationToken ct = default)
    {
        var dir = Path.Combine(UploadsRoot, "jigs", jigId.ToString());
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using (var fs = File.Create(Path.Combine(dir, name)))
            await content.CopyToAsync(fs, ct);
        return $"{WebPrefix}jigs/{jigId}/{name}";
    }

    /// Physical file for an imageUrl (new web path or legacy share path), or null when it points outside
    /// the allowed folders. Never trusts the stored value blindly.
    public string? Resolve(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl)) return null;
        if (imageUrl.StartsWith(WebPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var relative = imageUrl[WebPrefix.Length..].Replace('/', Path.DirectorySeparatorChar);
            var full = Path.GetFullPath(Path.Combine(UploadsRoot, relative));
            return IsUnder(full, UploadsRoot) ? full : null;
        }
        return _legacyRoot is not null && Path.IsPathRooted(imageUrl) && IsUnder(imageUrl, _legacyRoot) ? imageUrl : null;
    }

    public void Delete(string? imageUrl)
    {
        if (Resolve(imageUrl) is { } path && File.Exists(path)) File.Delete(path);
    }

    private static bool IsUnder(string path, string root)
    {
        var r = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        return Path.GetFullPath(path).StartsWith(r, StringComparison.OrdinalIgnoreCase);
    }
}
