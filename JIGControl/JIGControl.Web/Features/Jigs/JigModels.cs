using JIGControl.Web.Common;

namespace JIGControl.Web.Features.Jigs;

public sealed class JigItem
{
    public int JigId { get; set; }
    public string ControlNo { get; set; } = "";
    public string Partcode { get; set; } = "";
    public string Partname { get; set; } = "";
    public string Section { get; set; } = "";
    public string? Status { get; set; }
    public DateTime? Updatestamp { get; set; }

    /// jig_masterlist.imageUrl: web path "/uploads/jigs/{id}/{guid}.jpg", an older full path on the share, or null.
    public string? ImageUrl { get; set; }

    /// Browser URL for the photo. New photos use their own path (a new file name on every upload, so browsers
    /// reload it); older share photos go through /jig-photos/{id} with the file name as a cache key.
    public string? PhotoSrc => string.IsNullOrEmpty(ImageUrl) ? null
        : ImageUrl.StartsWith(PhotoStorage.WebPrefix, StringComparison.OrdinalIgnoreCase) ? ImageUrl
        : $"/jig-photos/{JigId}?v={Path.GetFileNameWithoutExtension(ImageUrl)}";
}
