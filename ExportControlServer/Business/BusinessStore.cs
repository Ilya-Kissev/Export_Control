using ExportControl.Contracts;
using ExportControlServer.Data;
using MySqlConnector;
using System.Data;
using System.Globalization;

namespace ExportControlServer.Business;

public sealed class BusinessStore(DatabaseConnections connections, OperationCatalog catalog)
{
    public async Task<TableResult> QueryAsync(OperationDefinition operation, OperationRequest request, CancellationToken cancellationToken)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        await using var command = CreateCommand(connection, transaction, operation, request);
        var rows = new List<string[]>();
        ColumnSpec[] columns;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            columns = Enumerable.Range(0, reader.FieldCount).Select(index => new ColumnSpec
                { Name = reader.GetName(index), Type = reader.GetFieldType(index).Name }).ToArray();
            while (await reader.ReadAsync(cancellationToken))
            {
                if (rows.Count == 50000) throw new BusinessException(400, "Слишком большой результат. Уточните выборку.");
                rows.Add(Enumerable.Range(0, reader.FieldCount).Select(index => reader.IsDBNull(index) ? null! : Format(reader.GetValue(index))).ToArray());
            }
        }
        string version = "";
        if (operation.Entity is { } entity && rows.Count == 1)
            version = await VersionAsync(connection, transaction, entity, Convert.ToInt32(Value(request.Parameters["id"]), CultureInfo.InvariantCulture), false, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new TableResult { Columns = columns, Rows = rows.ToArray(), Version = version };
    }

    public async Task<SaveResult> ExecuteAsync(OperationDefinition operation, OperationRequest request, long actorId, CancellationToken cancellationToken)
    {
        ValidateParameters(operation, request);
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        int id = operation.Entity is null ? 0 : Convert.ToInt32(Value(request.Parameters["p_check_id"]), CultureInfo.InvariantCulture);
        if (operation.Entity is { } entity)
            await EnsureVersionAsync(connection, transaction, entity, id, request.ExpectedVersion, cancellationToken);
        // Procedures adding roles close the previous period and insert a row. Run
        // both statements in this transaction, serialized by section/group.
        if (operation.Key is "add_ec_role1" or "add_vkek_role1")
        {
            bool ec = operation.Key == "add_ec_role1";
            int section = Convert.ToInt32(Value(request.Parameters[ec ? "c_ec_id" : "p_vkek_group_id"]), CultureInfo.InvariantCulture);
            await LockSectionAsync(connection, transaction, ec ? "ec" : "vkek", section, cancellationToken);
        }
        await using var command = CreateCommand(connection, transaction, operation, request);
        int affected = await command.ExecuteNonQueryAsync(cancellationToken);
        if (operation.Kind == "Text" && affected == 0)
            throw new BusinessException(409, "Текст уже изменён другим пользователем или запись удалена. Откройте список заново.");
        if (operation.Entity is { } updated) await BumpAsync(connection, transaction, updated, id, cancellationToken);
        await AuditAsync(connection, transaction, actorId, operation.Key, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new SaveResult { Id = id };
    }

    public async Task<SaveResult> SaveMaterialAsync(MaterialSave value, long actor, CancellationToken cancellationToken)
    {
        if (value.TypeId <= 0 || string.IsNullOrWhiteSpace(value.Heading) || value.Heading.Length > 255
            || value.Link is null || value.Link.Length > 500 || value.AdditionalAuthors is null || value.AdditionalAuthors.Length > 255
            || value.Field is null || value.Field.Length > 500 || value.Jname is null || value.Jname.Length > 500
            || value.Pages < 0 || value.Pages > 10000 || value.Fig < 0 || value.Fig > 10000 || value.AuthorIds is null
            || value.AuthorIds.Length > 500 || value.AuthorIds.Any(id => id <= 0) || value.AuthorIds.Distinct().Count() != value.AuthorIds.Length)
            throw new BusinessException(400, "Проверьте поля материала и список авторов.");
        var receipt = Date(value.DateReceipt);
        var official = Date(value.DateOfficial);
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        int id = value.Id;
        if (id != -1) await EnsureVersionAsync(connection, transaction, "materials", id, value.ExpectedVersion, cancellationToken);
        var parameters = new Dictionary<string, object?> { ["p_type_id"] = value.TypeId, ["p_heading"] = value.Heading.Trim(),
            ["p_link"] = Empty(value.Link), ["p_date_receipt"] = receipt, ["p_date_official"] = official,
            ["p_additional_authors"] = Empty(value.AdditionalAuthors), ["p_field"] = Empty(value.Field), ["p_jname"] = Empty(value.Jname),
            ["p_pages"] = value.Pages, ["p_fig"] = value.Fig };
        if (id != -1) parameters["p_material_id"] = id;
        await CallAsync(connection, transaction, id == -1 ? "add_material1" : "update_material", parameters, cancellationToken);
        if (id == -1) id = await LastIdAsync(connection, transaction, cancellationToken);
        else await CallAsync(connection, transaction, "clear_material_authors", new() { ["p_material_id"] = id }, cancellationToken);
        foreach (int author in value.AuthorIds)
            await CallAsync(connection, transaction, "add_material_author", new() { ["p_material_id"] = id, ["p_author_id"] = author }, cancellationToken);
        await BumpAsync(connection, transaction, "materials", id, cancellationToken);
        await AuditAsync(connection, transaction, actor, "save-material:" + id, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new SaveResult { Id = id };
    }

    public async Task<SaveResult> SaveCommissionAsync(CommissionSave value, long actor, CancellationToken cancellationToken)
    {
        if (value.Family is not ("ec" or "vkek") || value.MaterialId <= 0 || value.CheckId <= 0 || value.SectionId <= 0
            || value.ProtocolNumber <= 0 || (value.Family == "vkek" && value.ActNumber <= 0)
            || value.RoleIds is null || value.RoleIds.Length is < 1 or > 500 || value.RoleIds.Any(id => id <= 0)
            || value.RoleIds.Distinct().Count() != value.RoleIds.Length)
            throw new BusinessException(400, "Проверьте поля комиссии, номера и выбранный состав.");
        DateTime date = Date(value.Date);
        string family = value.Family;
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        // Lock the referenced check while validating the material association.
        await using (var check = new MySqlCommand($"SELECT material_id FROM {family}_check WHERE {family}_check_id=@id FOR SHARE", connection, transaction))
        {
            check.Parameters.AddWithValue("id", value.CheckId);
            if (Convert.ToInt32(await check.ExecuteScalarAsync(cancellationToken), CultureInfo.InvariantCulture) != value.MaterialId)
                throw new BusinessException(400, "Проверка должна относиться к выбранному материалу.");
        }
        await LockSectionAsync(connection, transaction, family, value.SectionId, cancellationToken);
        // Never trust role IDs submitted by a modified client.
        foreach (int role in value.RoleIds)
        {
            await using var command = new MySqlCommand($"SELECT {family}_role_id FROM {family}_role WHERE {family}_role_id=@id AND {family}_id=@section AND @date BETWEEN date_start AND COALESCE(date_end,'9999-12-31') FOR SHARE", connection, transaction);
            command.Parameters.AddWithValue("id", role); command.Parameters.AddWithValue("section", value.SectionId); command.Parameters.AddWithValue("date", date);
            if (await command.ExecuteScalarAsync(cancellationToken) is null)
                throw new BusinessException(400, "Член комиссии не входит в действующий приказ на выбранную дату.");
        }
        int id = value.Id;
        if (id != -1) await EnsureVersionAsync(connection, transaction, family + "_commission", id, value.ExpectedVersion, cancellationToken);
        var parameters = new Dictionary<string, object?> { ["p_material_id"] = value.MaterialId,
            ["p_" + family + "_check_id"] = value.CheckId, [family == "ec" ? "p_ec_section_id" : "p_vkek_group_id"] = value.SectionId,
            ["p_protocol_number"] = value.ProtocolNumber, [id == -1 ? "p_commission_date" : "p_date"] = date };
        if (family == "vkek") parameters["p_act_number"] = value.ActNumber;
        if (id != -1) parameters["p_commission_id"] = id;
        await CallAsync(connection, transaction, (id == -1 ? "create_" : "update_") + family + "_commission", parameters, cancellationToken);
        if (id == -1) id = await LastIdAsync(connection, transaction, cancellationToken);
        else await CallAsync(connection, transaction, "clear_" + family + "_commission_roles", new() { ["p_commission_id"] = id }, cancellationToken);
        foreach (int role in value.RoleIds)
            await CallAsync(connection, transaction, "add_role_to_" + family + "_commission", new() { ["commission_id"] = id, ["role_id"] = role }, cancellationToken);
        await BumpAsync(connection, transaction, family + "_commission", id, cancellationToken);
        await AuditAsync(connection, transaction, actor, "save-" + family + "-commission:" + id, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new SaveResult { Id = id };
    }

    public async Task<SaveResult> CreateControlListAsync(ControlListSave value, long actor, CancellationToken cancellationToken)
    {
        DateTime start = Date(value.DateStart);
        DateTime? end = string.IsNullOrEmpty(value.DateEnd) ? null : Date(value.DateEnd);
        if (end < start) throw new BusinessException(400, "Дата окончания раньше даты начала.");
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await VersionAsync(connection, transaction, "control-lists", 0, true, cancellationToken);
        await using var command = new MySqlCommand("UPDATE vkek_control_lists SET date_end=DATE_SUB(@start,INTERVAL 1 DAY) WHERE date_end IS NULL AND date_start<@start; INSERT INTO vkek_control_lists(list_text,date_start,date_end) VALUES('',@start,@end)", connection, transaction);
        command.Parameters.AddWithValue("start", start); command.Parameters.AddWithValue("end", (object?)end ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(cancellationToken);
        int id = await LastIdAsync(connection, transaction, cancellationToken);
        await AuditAsync(connection, transaction, actor, "create-control-list:" + id, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new SaveResult { Id = id };
    }

    private async Task CallAsync(MySqlConnection connection, MySqlTransaction transaction, string name, Dictionary<string, object?> parameters, CancellationToken cancellationToken)
    {
        var definition = catalog.Internal(name);
        await using var command = new MySqlCommand(definition.Sql, connection, transaction) { CommandType = CommandType.StoredProcedure };
        foreach (var parameter in parameters) command.Parameters.AddWithValue(parameter.Key, parameter.Value ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
    private static async Task<int> LastIdAsync(MySqlConnection connection, MySqlTransaction transaction, CancellationToken cancellationToken)
    {
        await using var command = new MySqlCommand("SELECT LAST_INSERT_ID()", connection, transaction);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken), CultureInfo.InvariantCulture);
    }
    private static object? Empty(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static DateTime Date(string value) => DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
        ? date : throw new BusinessException(400, "Некорректная дата.");
    public static string Format(object value) => value is DateTime date ? date.ToString("O", CultureInfo.InvariantCulture)
        : value is byte[] bytes ? Convert.ToBase64String(bytes) : Convert.ToString(value, CultureInfo.InvariantCulture)!;
    public static object Value(WireParameter parameter)
    {
        if (parameter is null) throw new BusinessException(400, "Некорректный параметр.");
        try
        {
            return parameter.Type switch
            {
                "null" => DBNull.Value, "string" when parameter.Value is { Length: <= 65535 } => parameter.Value,
                "integer" => int.Parse(parameter.Value, CultureInfo.InvariantCulture),
                "number" => decimal.Parse(parameter.Value, CultureInfo.InvariantCulture),
                "date" => Date(parameter.Value), _ => throw new BusinessException(400, "Недопустимый тип параметра.")
            };
        }
        catch (Exception exception) when (exception is FormatException or OverflowException or ArgumentNullException)
        { throw new BusinessException(400, "Некорректное значение параметра."); }
    }
    public static void ValidateParameters(OperationDefinition operation, OperationRequest request)
    {
        if (request.Parameters is null || !request.Parameters.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(operation.Parameters))
            throw new BusinessException(400, "Набор параметров операции не соответствует контракту.");
        foreach (var parameter in request.Parameters.Values) _ = Value(parameter);
        foreach (string prefix in new[] { "p_", "d_" })
        {
            string start = prefix + "date_start";
            string end = prefix == "d_" ? "e_date_end" : "p_date_end";
            if (request.Parameters.TryGetValue(start, out var from) && request.Parameters.TryGetValue(end, out var to)
                && Value(to) is DateTime endDate && Value(from) is DateTime startDate && endDate < startDate)
                throw new BusinessException(400, "Дата окончания раньше даты начала.");
        }
        if (operation.Key.Contains("_check", StringComparison.Ordinal) && request.Parameters.TryGetValue("p_result", out var result)
            && Value(result) is string text && text is not ("0" or "+" or "-"))
            throw new BusinessException(400, "Некорректный результат проверки.");
    }
    private static MySqlCommand CreateCommand(MySqlConnection connection, MySqlTransaction? transaction, OperationDefinition operation, OperationRequest request)
    {
        ValidateParameters(operation, request);
        var command = new MySqlCommand(operation.Sql, connection, transaction) { CommandType = operation.CommandType };
        foreach (var parameter in request.Parameters) command.Parameters.AddWithValue(parameter.Key, Value(parameter.Value));
        return command;
    }
    private static async Task<string> VersionAsync(MySqlConnection connection, MySqlTransaction? transaction, string entity, int id, bool lockRow, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand(); command.Transaction = transaction;
        command.Parameters.AddWithValue("entity", entity); command.Parameters.AddWithValue("id", id);
        if (lockRow)
        {
            command.CommandText = "INSERT IGNORE INTO app_record_versions(entity,record_id,revision) VALUES(@entity,@id,0)";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        command.CommandText = "SELECT revision FROM app_record_versions WHERE entity=@entity AND record_id=@id" + (lockRow ? " FOR UPDATE" : "");
        return Convert.ToString(await command.ExecuteScalarAsync(cancellationToken), CultureInfo.InvariantCulture) is { Length: > 0 } value ? value : "0";
    }
    private static async Task EnsureVersionAsync(MySqlConnection connection, MySqlTransaction transaction, string entity, int id, string expected, CancellationToken cancellationToken)
    {
        if (id <= 0 || string.IsNullOrEmpty(expected)) throw new BusinessException(400, "Загрузите запись перед редактированием.");
        string actual = await VersionAsync(connection, transaction, entity, id, true, cancellationToken);
        await using var command = new MySqlCommand($"SELECT 1 FROM {entity} WHERE {entity switch { "materials" => "material_id", _ => entity + "_id" }}=@id FOR SHARE", connection, transaction);
        command.Parameters.AddWithValue("id", id);
        if (actual != expected || await command.ExecuteScalarAsync(cancellationToken) is null)
            throw new BusinessException(409, "Запись уже изменена другим пользователем или удалена. Закройте окно, обновите список и откройте запись заново.");
    }
    private static async Task BumpAsync(MySqlConnection connection, MySqlTransaction transaction, string entity, int id, CancellationToken cancellationToken)
    {
        await using var command = new MySqlCommand("INSERT INTO app_record_versions(entity,record_id,revision) VALUES(@entity,@id,1) ON DUPLICATE KEY UPDATE revision=revision+1", connection, transaction);
        command.Parameters.AddWithValue("entity", entity); command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
    private static async Task LockSectionAsync(MySqlConnection connection, MySqlTransaction transaction, string family, int id, CancellationToken cancellationToken)
    {
        string table = family == "ec" ? "ec_sections" : "vkek_groups";
        await VersionAsync(connection, transaction, "section-" + family, id, true, cancellationToken);
        await using var command = new MySqlCommand($"SELECT 1 FROM {table} WHERE {family}_id=@id FOR SHARE", connection, transaction);
        command.Parameters.AddWithValue("id", id);
        if (await command.ExecuteScalarAsync(cancellationToken) is null) throw new BusinessException(400, "Секция или группа не найдена.");
    }
    private static async Task AuditAsync(MySqlConnection connection, MySqlTransaction transaction, long actor, string operation, CancellationToken cancellationToken)
    {
        await using var command = new MySqlCommand("INSERT INTO app_audit_log(user_id,operation) VALUES(@user,@operation)", connection, transaction);
        command.Parameters.AddWithValue("user", actor); command.Parameters.AddWithValue("operation", operation);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
