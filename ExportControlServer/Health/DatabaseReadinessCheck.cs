using Microsoft.Extensions.Diagnostics.HealthChecks;
using MySqlConnector;

namespace ExportControlServer.Health;

public sealed class DatabaseReadinessCheck(IConfiguration configuration) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        string? connectionString = configuration.GetConnectionString("ExportControl");
        if (string.IsNullOrWhiteSpace(connectionString))
            return HealthCheckResult.Unhealthy("Database connection is not configured.");

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            // Проверяем доступ к ожидаемой таблице и колонке, не извлекая записи.
            command.CommandText = """
                SELECT material_id, heading, date_receipt, date_official FROM materials LIMIT 0;
                SELECT user_id FROM app_users LIMIT 0;
                SELECT token_hash FROM app_sessions LIMIT 0;
                SELECT user_id FROM app_user_permissions LIMIT 0;
                SELECT permission_code FROM app_permissions LIMIT 0;
                SELECT entity, record_id, revision FROM app_record_versions LIMIT 0;
                """;
            command.CommandTimeout = 3;
            await command.ExecuteNonQueryAsync(cancellationToken);

            return HealthCheckResult.Healthy();
        }
        catch (ArgumentException)
        {
            // Ошибочная строка подключения не должна попадать в журнал.
            return HealthCheckResult.Unhealthy("Database connection configuration is invalid.");
        }
        catch (MySqlException exception)
        {
            return HealthCheckResult.Unhealthy(
                "Database connection or schema check failed.", exception);
        }
    }
}
