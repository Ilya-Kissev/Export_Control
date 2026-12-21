using ExportControlServer.Auth;
using System.Globalization;

namespace ExportControlServer.Data;

public sealed class MySqlAuthStore(DatabaseConnections connections) : IAuthStore
{
    public async Task<AppUser?> FindUserAsync(string normalizedLogin, CancellationToken cancellationToken)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT user_id, login, display_name, password_hash, is_active FROM app_users WHERE normalized_login = @login";
        command.Parameters.AddWithValue("login", normalizedLogin);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new AppUser(reader.GetInt64(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetBoolean(4))
            : null;
    }

    public async Task<DateTime?> CreateSessionAsync(long userId, byte[] tokenHash, CancellationToken cancellationToken)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM app_sessions WHERE expires_at <= UTC_TIMESTAMP(6)";
        await command.ExecuteNonQueryAsync(cancellationToken);
        command.CommandText = """
            INSERT INTO app_sessions (token_hash, user_id, expires_at)
            SELECT @hash, user_id, DATE_ADD(UTC_TIMESTAMP(6), INTERVAL 8 HOUR)
            FROM app_users WHERE user_id = @id AND is_active = TRUE
            """;
        command.Parameters.AddWithValue("hash", tokenHash);
        command.Parameters.AddWithValue("id", userId);
        if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
            return null;
        command.CommandText = "SELECT expires_at FROM app_sessions WHERE token_hash = @hash";
        return (DateTime?)await command.ExecuteScalarAsync(cancellationToken);
    }

    public async Task<UserProfile?> FindSessionAsync(byte[] tokenHash, CancellationToken cancellationToken)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT u.user_id, u.login, u.display_name
            FROM app_sessions s JOIN app_users u ON u.user_id = s.user_id
            WHERE s.token_hash = @hash AND s.expires_at > UTC_TIMESTAMP(6) AND u.is_active = TRUE
            """;
        command.Parameters.AddWithValue("hash", tokenHash);
        long userId;
        string login;
        string displayName;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (!await reader.ReadAsync(cancellationToken))
                return null;
            userId = reader.GetInt64(0);
            login = reader.GetString(1);
            displayName = reader.GetString(2);
        }
        command.Parameters.Clear();
        command.CommandText = "SELECT permission_code FROM app_user_permissions WHERE user_id = @id ORDER BY permission_code";
        command.Parameters.AddWithValue("id", userId);
        var permissions = new List<string>();
        await using var permissionReader = await command.ExecuteReaderAsync(cancellationToken);
        while (await permissionReader.ReadAsync(cancellationToken))
            permissions.Add(permissionReader.GetString(0));
        return new UserProfile(userId, login, displayName, permissions);
    }

    public async Task RevokeSessionAsync(byte[] tokenHash, CancellationToken cancellationToken)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM app_sessions WHERE token_hash = @hash";
        command.Parameters.AddWithValue("hash", tokenHash);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MaterialItem>> GetMaterialsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT material_id, heading, date_receipt, date_official FROM materials ORDER BY material_id DESC LIMIT 500";
        var materials = new List<MaterialItem>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            materials.Add(new MaterialItem(reader.GetInt32(0), reader.IsDBNull(1) ? "" : reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetDateTime(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                reader.IsDBNull(3) ? null : reader.GetDateTime(3).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }
        return materials;
    }
}
