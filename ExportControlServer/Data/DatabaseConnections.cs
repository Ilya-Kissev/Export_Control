using MySqlConnector;

namespace ExportControlServer.Data;

public sealed class DatabaseUnavailableException : Exception
{
    public DatabaseUnavailableException() : base("Database connection is not configured.") { }
}

public sealed class DatabaseConnections(IConfiguration configuration)
{
    public async Task<MySqlConnection> OpenAsync(CancellationToken cancellationToken)
    {
        string? value = configuration.GetConnectionString("ExportControl");
        if (string.IsNullOrWhiteSpace(value))
            throw new DatabaseUnavailableException();

        MySqlConnectionStringBuilder settings;
        try
        {
            settings = new MySqlConnectionStringBuilder(value)
            {
                DateTimeKind = MySqlDateTimeKind.Utc,
                ConnectionTimeout = 5,
                DefaultCommandTimeout = 5
            };
        }
        catch (ArgumentException)
        {
            throw new DatabaseUnavailableException();
        }

        var connection = new MySqlConnection(settings.ConnectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
