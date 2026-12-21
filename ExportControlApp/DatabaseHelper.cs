using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Windows.Forms;

namespace ExportControlApp_v1._0
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; set; } = "";
        public static string CurrentUserLogin { get; set; }

        public static bool AuthenticateUser(string login, string password)
        {
            try
            {
                uint port;
                if (!uint.TryParse(GetRequiredSetting("DatabasePort"), out port) || port == 0 || port > 65535)
                    throw new ConfigurationErrorsException("Параметр DatabasePort должен быть числом от 1 до 65535.");

                var settings = new MySqlConnectionStringBuilder
                {
                    Server = GetRequiredSetting("DatabaseServer"),
                    Port = port,
                    Database = GetRequiredSetting("DatabaseName"),
                    UserID = login,
                    Password = password,
                    CharacterSet = "utf8mb4",
                    SslMode = MySqlSslMode.Preferred,
                    AllowPublicKeyRetrieval = true
                };

                using (var conn = new MySqlConnection(settings.ConnectionString))
                {
                    conn.Open();
                    ConnectionString = settings.ConnectionString;
                    CurrentUserLogin = login;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static string GetRequiredSetting(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value))
                throw new ConfigurationErrorsException($"В конфигурации приложения не указан параметр {key}.");

            return value.Trim();
        }

        public static DataTable GetDataTable(string procName, Action<MySqlCommand> addParams = null)
        {
            if (AppConnection.UseApi)
            {
                using (var command = new MySqlCommand(procName) { CommandType = CommandType.StoredProcedure })
                {
                    addParams?.Invoke(command);
                    return ApiData.Query(command);
                }
            }
            DataTable dt = new DataTable();
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(procName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        addParams?.Invoke(cmd);

                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения {procName}: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static bool ExecuteUpdate(string procName, Action<MySqlCommand> addParams = null, string expectedVersion = "")
        {
            if (AppConnection.UseApi)
            {
                using (var command = new MySqlCommand(procName) { CommandType = CommandType.StoredProcedure })
                {
                    addParams?.Invoke(command);
                    return ApiData.Execute(command, expectedVersion);
                }
            }
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(procName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        addParams?.Invoke(cmd);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения операции: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }

    public static class UiHelper
    {
        public static void ApplyDisplayNames(DataGridView dgv, Dictionary<string, string> namesMap)
        {
            foreach (var entry in namesMap)
            {
                if (dgv.Columns.Contains(entry.Key))
                {
                    dgv.Columns[entry.Key].HeaderText = entry.Value;
                }
            }
        }
    }
}
