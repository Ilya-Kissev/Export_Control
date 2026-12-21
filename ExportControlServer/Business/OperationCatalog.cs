using System.Data;
using System.Text.Json;

namespace ExportControlServer.Business;

public sealed record OperationDefinition(string Key, string Sql, string Kind, bool Write,
    string[] Permissions, string[] Parameters, bool InternalOnly = false)
{
    public CommandType CommandType => Kind == "Text" ? CommandType.Text : CommandType.StoredProcedure;
    public string? Entity => Sql.StartsWith("SELECT * FROM materials WHERE", StringComparison.Ordinal) ? "materials"
        : Sql.StartsWith("SELECT * FROM ec_check WHERE", StringComparison.Ordinal) || Key == "update_ec_check" ? "ec_check"
        : Sql.StartsWith("SELECT * FROM vkek_check WHERE", StringComparison.Ordinal) || Key == "update_vkek_check" ? "vkek_check"
        : Sql.StartsWith("SELECT * FROM ec_commission WHERE", StringComparison.Ordinal) ? "ec_commission"
        : Sql.StartsWith("SELECT * FROM vkek_commission WHERE", StringComparison.Ordinal) ? "vkek_commission" : null;
}

public sealed class OperationCatalog
{
    private readonly Dictionary<string, OperationDefinition> operations;
    public IReadOnlyCollection<OperationDefinition> All => operations.Values;
    public OperationCatalog()
    {
        using var source = typeof(OperationCatalog).Assembly.GetManifestResourceStream("ExportControlServer.Business.operations.json")
            ?? throw new InvalidOperationException("Missing fixed operation catalog.");
        operations = JsonSerializer.Deserialize<OperationDefinition[]>(source,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!.ToDictionary(operation => operation.Key, StringComparer.Ordinal);
    }
    public OperationDefinition? Public(string key) => operations.TryGetValue(key, out var operation) && !operation.InternalOnly ? operation : null;
    public OperationDefinition Internal(string key) => operations[key];
}

public sealed class BusinessException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}
