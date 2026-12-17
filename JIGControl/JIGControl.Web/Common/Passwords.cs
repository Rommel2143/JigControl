namespace JIGControl.Web.Common;

/// Rule for new and changed passwords. Existing (shorter) passwords still sign in; they are only checked
/// when a user is added or a password is changed.
public static class Passwords
{
    public const int MinLength = 8;

    public static readonly string Hint = $"At least {MinLength} characters.";

    /// Error message, or null when the password is acceptable.
    public static string? Check(string? password) =>
        (password ?? "").Length < MinLength ? $"The password must be at least {MinLength} characters." : null;
}
