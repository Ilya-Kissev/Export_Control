using ExportControl.Contracts;
using MySqlConnector;
using System;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ExportControlApp_v1._0
{
    public static class ApiData
    {
        public static string Key(MySqlCommand command)
        {
            if (command.CommandType == CommandType.StoredProcedure) return command.CommandText;
            // SQL is not transmitted. The server maps this identifier to its own
            // reviewed fixed command and rejects unknown operations.
            using (var hash = SHA256.Create())
                return "sql." + BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(
                    Regex.Replace(command.CommandText, @"\s+", " ").Trim()))).Replace("-", "").ToLowerInvariant();
        }
        private static OperationRequest Request(MySqlCommand command, string version)
        {
            var request = new OperationRequest { ExpectedVersion = version ?? "" };
            foreach (MySqlParameter parameter in command.Parameters)
            {
                object value = parameter.Value;
                string type = value == null || value == DBNull.Value ? "null" : value is DateTime ? "date"
                    : value is string ? "string" : value is decimal || value is double || value is float ? "number" : "integer";
                request.Parameters.Add(parameter.ParameterName.TrimStart('@'), new WireParameter {
                    Type = type, Value = type == "null" ? "" : value is DateTime ? ((DateTime)value).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                        : Convert.ToString(value, CultureInfo.InvariantCulture) });
            }
            return request;
        }
        public static DataTable Query(MySqlCommand command)
        {
            var result = ApiClient.PostAsync<TableResult>("api/data/" + Key(command), Request(command, "")).GetAwaiter().GetResult();
            return ToDataTable(result);
        }
        public static DataTable ToDataTable(TableResult result)
        {
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            foreach (var column in result.Columns) table.Columns.Add(column.Name, DataType(column.Type));
            foreach (var values in result.Rows)
            {
                var row = table.NewRow();
                for (int index = 0; index < values.Length; index++)
                    row[index] = values[index] == null ? DBNull.Value : Parse(values[index], table.Columns[index].DataType);
                table.Rows.Add(row);
            }
            table.ExtendedProperties["Version"] = result.Version;
            return table;
        }
        private static Type DataType(string name)
        {
            switch (name)
            {
                case "Int32": return typeof(int); case "Int64": return typeof(long); case "UInt32": return typeof(uint);
                case "UInt64": return typeof(ulong); case "Int16": return typeof(short); case "UInt16": return typeof(ushort);
                case "Byte": return typeof(byte); case "SByte": return typeof(sbyte); case "Decimal": return typeof(decimal);
                case "Double": return typeof(double); case "Single": return typeof(float); case "Boolean": return typeof(bool);
                case "DateTime": return typeof(DateTime); case "TimeSpan": return typeof(TimeSpan); case "Byte[]": return typeof(byte[]);
                default: return typeof(string);
            }
        }
        private static object Parse(string value, Type type)
        {
            if (type == typeof(DateTime)) return DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            if (type == typeof(TimeSpan)) return TimeSpan.Parse(value, CultureInfo.InvariantCulture);
            if (type == typeof(byte[])) return Convert.FromBase64String(value);
            return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        }
        public static bool Execute(MySqlCommand command, string expectedVersion)
        {
            ApiClient.PostAsync<SaveResult>("api/data/" + Key(command), Request(command, expectedVersion)).GetAwaiter().GetResult();
            return true;
        }
    }
}
