using Dapper;
using JIGControl.Web.Common;

namespace JIGControl.Web.Features.Users;

public sealed class UserRow
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string Firstname { get; set; } = "";
    public string Lastname { get; set; } = "";
    public bool Admin { get; set; }
}

public sealed class ListUsersHandler(IDbConnectionFactory db)
{
    public async Task<List<UserRow>> Handle(CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        var rows = await con.QueryAsync<UserRow>(
            "SELECT user_id, username, firstname, lastname, admin FROM jig_users ORDER BY username");
        return rows.AsList();
    }
}

public sealed class AddUserHandler(IDbConnectionFactory db)
{
    /// Returns an error message, or null on success. New users are never admins.
    public async Task<string?> Handle(string username, string password, string firstname, string lastname, CancellationToken ct = default)
    {
        if (Passwords.Check(password) is { } invalid) return invalid;
        using var con = await db.OpenAsync(ct);
        var exists = await con.ExecuteScalarAsync<long>(
            "SELECT COUNT(*) FROM jig_users WHERE username = @username", new { username });
        if (exists > 0) return "That username is already taken.";

        await con.ExecuteAsync("""
            INSERT INTO jig_users (username, password, firstname, lastname, admin)
            VALUES (@username, @password, @firstname, @lastname, 0)
            """, new { username, password, firstname, lastname });
        return null;
    }
}

/// Makes a user an admin or a normal user. The role is read at sign-in, so it takes effect at their next sign-in.
/// Refuses to change your own role and to demote the last admin, so the app can never be left without one.
public sealed class SetAdminHandler(IDbConnectionFactory db)
{
    /// Returns an error message, or null on success.
    public async Task<string?> Handle(int userId, bool admin, int currentUserId, CancellationToken ct = default)
    {
        if (userId == currentUserId) return "You can't change your own role. Ask another admin.";
        using var con = await db.OpenAsync(ct);
        if (!admin)
        {
            // Single statement so two admins demoting each other at once can't remove the last one.
            var changed = await con.ExecuteAsync("""
                UPDATE jig_users SET admin = 0
                WHERE user_id = @userId AND admin = 1
                  AND (SELECT n FROM (SELECT COUNT(*) AS n FROM jig_users WHERE admin = 1) AS a) > 1
                """, new { userId });
            if (changed == 0)
            {
                var isAdmin = await con.ExecuteScalarAsync<long?>("SELECT admin FROM jig_users WHERE user_id = @userId", new { userId });
                return isAdmin is null ? "User not found." : isAdmin == 0 ? null : "This is the last admin. Make someone else an admin first.";
            }
            return null;
        }
        var found = await con.ExecuteAsync("UPDATE jig_users SET admin = 1 WHERE user_id = @userId", new { userId });
        return found == 0 ? "User not found." : null;
    }
}

/// Clears the password: the user then signs in with an empty password and sets a new one.
public sealed class ResetPasswordHandler(IDbConnectionFactory db)
{
    public async Task Handle(int userId, CancellationToken ct = default)
    {
        using var con = await db.OpenAsync(ct);
        await con.ExecuteAsync("UPDATE jig_users SET password = '' WHERE user_id = @userId", new { userId });
    }
}
