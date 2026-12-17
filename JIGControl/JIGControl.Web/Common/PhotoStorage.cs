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
    public Task<string> SaveAsync(int jigId, Stream content, string ext, CancellationToken ct = default) =>
        SaveAsync("jigs", jigId, content, ext, ct);

    /// Saves a new file under wwwroot/uploads/{folder}/{id}/ ("jigs" or "robots") and returns its web path.
    public async Task<string> SaveAsync(string folder, int id, Stream content, string ext, CancellationToken ct = default)
    {
        var dir = Path.Combine(UploadsRoot, folder, id.ToString());
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using (var fs = File.Create(Path.Combine(dir, name)))
            await content.CopyToAsync(fs, ct);
        return $"{WebPrefix}{folder}/{id}/{name}";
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

    /// Moves an uploaded file (web path under /uploads/) into uploads/{folder}/{id}/, keeping its file name, and
    /// returns the new web path. Null when there is nothing to do: already there, not an /uploads/ path (old share
    /// photos stay where they are), or the file is not on this server (the stored path is then left unchanged).
    public string? Relocate(string? url, string folder, int id)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith(WebPrefix, StringComparison.OrdinalIgnoreCase)) return null;
        var target = $"{WebPrefix}{folder}/{id}/{Path.GetFileName(url)}";
        if (string.Equals(url, target, StringComparison.OrdinalIgnoreCase)) return null;
        var src = Resolve(url);
        var dst = Resolve(target);
        if (src is null || dst is null || !File.Exists(src) || File.Exists(dst)) return null;
        Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
        File.Move(src, dst);
        DeleteIfEmpty(Path.GetDirectoryName(src));
        return target;
    }

    /// Puts a relocated file back (used when saving its new path fails).
    public void Undo(string newUrl, string oldUrl)
    {
        if (Resolve(newUrl) is { } now && Resolve(oldUrl) is { } before && File.Exists(now) && !File.Exists(before))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(before)!);
            File.Move(now, before);
        }
    }

    private void DeleteIfEmpty(string? dir)
    {
        try
        {
            if (dir is not null && IsUnder(dir, UploadsRoot) && Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                Directory.Delete(dir);
        }
        catch (IOException) { }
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
