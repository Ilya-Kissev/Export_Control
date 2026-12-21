using ExportControl.Contracts;
using ExportControlServer.Business;
using ExportControlServer.Data;
using MySqlConnector;
using System.Text.RegularExpressions;

namespace ExportControlServer.Auth;

public sealed class UserAdministrationStore(DatabaseConnections connections, PasswordService passwords)
{
    public async Task<UserAdministration> GetAsync(CancellationToken cancellationToken)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead, cancellationToken);
        await using var command = new MySqlCommand("SELECT user_id,login,display_name,is_active FROM app_users ORDER BY display_name,user_id", connection, transaction);
        var users = new List<UserAccount>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken)) users.Add(new UserAccount { Id = reader.GetInt64(0), Login = reader.GetString(1), DisplayName = reader.GetString(2), IsActive = reader.GetBoolean(3) });
        command.CommandText = "SELECT user_id,permission_code FROM app_user_permissions ORDER BY permission_code";
        var assignments = new Dictionary<long, List<string>>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken))
            {
                long id = reader.GetInt64(0);
                if (!assignments.TryGetValue(id, out var list)) assignments[id] = list = [];
                list.Add(reader.GetString(1));
            }
        foreach (var user in users) user.Permissions = assignments.GetValueOrDefault(user.Id)?.ToArray() ?? [];
        command.CommandText = "SELECT permission_code,description FROM app_permissions ORDER BY permission_code";
        var permissions = new List<PermissionOption>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken)) permissions.Add(new PermissionOption { Code = reader.GetString(0), Description = reader.GetString(1) });
        await transaction.CommitAsync(cancellationToken);
        return new UserAdministration { Users = users.ToArray(), Permissions = permissions.ToArray() };
    }
    public async Task<SaveResult> SaveAsync(UserSave value, long actor, CancellationToken cancellationToken)
    {
        if (value.Login is null || !Regex.IsMatch(value.Login, "^[A-Za-z0-9._-]{3,64}$") || string.IsNullOrWhiteSpace(value.DisplayName)
            || value.DisplayName.Length > 200 || value.Id < 0 || value.Password is null || value.Password.Length > 256
            || (value.Id == 0 && value.Password.Length == 0)
            || value.Permissions is null || value.Permissions.Length > 100 || value.Permissions.Any(string.IsNullOrWhiteSpace)
            || value.Permissions.Distinct().Count() != value.Permissions.Length)
            throw new BusinessException(400, "Проверьте логин, ФИО, пароль и права пользователя.");
        var permissions = value.Permissions.ToHashSet(StringComparer.Ordinal);
        foreach (var permission in permissions)
        {
            string? prerequisite = permission.EndsWith(".edit", StringComparison.Ordinal) || permission.EndsWith(".delete", StringComparison.Ordinal)
                ? permission[..permission.LastIndexOf('.')] + ".view" : null;
            if (prerequisite is not null && !permissions.Contains(prerequisite))
                throw new BusinessException(400, "Для изменения или удаления также включите просмотр соответствующего раздела.");
        }
        string? hash = value.Password.Length == 0 ? null : passwords.Hash(value.Password);
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var command = new MySqlCommand("INSERT IGNORE INTO app_record_versions(entity,record_id,revision) VALUES('user-administration',0,0)", connection, transaction);
        await command.ExecuteNonQueryAsync(cancellationToken);
        command.CommandText = "SELECT revision FROM app_record_versions WHERE entity='user-administration' AND record_id=0 FOR UPDATE";
        await command.ExecuteScalarAsync(cancellationToken);
        command.CommandText = "SELECT COUNT(*) FROM app_users u JOIN app_user_permissions p ON p.user_id=u.user_id WHERE u.user_id=@actor AND u.is_active=TRUE AND p.permission_code='users.manage'";
        command.Parameters.AddWithValue("actor", actor);
        if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) != 1)
            throw new BusinessException(403, "Право управления пользователями больше не предоставлено.");
        command.Parameters.Clear();
        command.CommandText = "SELECT permission_code FROM app_permissions";
        var allowed = new HashSet<string>(StringComparer.Ordinal);
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken)) allowed.Add(reader.GetString(0));
        if (!permissions.IsSubsetOf(allowed)) throw new BusinessException(400, "Неизвестное разрешение.");
        if (!value.IsActive || !permissions.Contains("users.manage"))
        {
            command.CommandText = "SELECT COUNT(*) FROM app_users u JOIN app_user_permissions p ON p.user_id=u.user_id WHERE u.is_active=TRUE AND p.permission_code='users.manage' AND u.user_id<>@id";
            command.Parameters.AddWithValue("id", value.Id);
            if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 0)
                throw new BusinessException(409, "В системе должен остаться хотя бы один активный администратор пользователей.");
            command.Parameters.Clear();
        }
        command.Parameters.AddWithValue("login", value.Login); command.Parameters.AddWithValue("normalized", value.Login.ToUpperInvariant());
        command.Parameters.AddWithValue("name", value.DisplayName.Trim()); command.Parameters.AddWithValue("active", value.IsActive);
        command.Parameters.AddWithValue("hash", (object?)hash ?? DBNull.Value);
        long id = value.Id;
        if (id == 0)
            command.CommandText = "INSERT INTO app_users(login,normalized_login,display_name,is_active,password_hash) VALUES(@login,@normalized,@name,@active,@hash)";
        else
        {
            command.Parameters.AddWithValue("id", id);
            command.CommandText = "UPDATE app_users SET login=@login,normalized_login=@normalized,display_name=@name,is_active=@active,password_hash=COALESCE(@hash,password_hash) WHERE user_id=@id";
        }
        int affected = await command.ExecuteNonQueryAsync(cancellationToken);
        if (id == 0) id = command.LastInsertedId;
        else if (affected == 0) throw new BusinessException(409, "Пользователь больше не существует.");
        command.Parameters.Clear(); command.Parameters.AddWithValue("id", id);
        command.CommandText = "DELETE FROM app_user_permissions WHERE user_id=@id";
        await command.ExecuteNonQueryAsync(cancellationToken);
        foreach (string permission in permissions)
        {
            command.CommandText = "INSERT INTO app_user_permissions(user_id,permission_code) VALUES(@id,@permission)";
            command.Parameters.AddWithValue("permission", permission);
            await command.ExecuteNonQueryAsync(cancellationToken);
            command.Parameters.RemoveAt("permission");
        }
        if (hash is not null || !value.IsActive)
        {
            command.CommandText = "DELETE FROM app_sessions WHERE user_id=@id";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        command.CommandText = "INSERT INTO app_audit_log(user_id,operation) VALUES(@actor,@operation)";
        command.Parameters.AddWithValue("actor", actor); command.Parameters.AddWithValue("operation", "save-user:" + id);
        await command.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new SaveResult { Id = checked((int)id) };
    }
}
