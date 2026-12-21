using System.Text;
using System.Text.RegularExpressions;

namespace ExportControlServer.Business;

public static class BusinessDatabaseSetup
{
    // Shared by the local bootstrap and the isolated MySQL verification.
    public static string Grants(string database, OperationCatalog catalog)
    {
        if (!Regex.IsMatch(database, "^[a-z_]+$")) throw new ArgumentException("Invalid database identifier.");
        var result = new StringBuilder();
        const string account = "'export_control_server'@'127.0.0.1'";
        string[] tables = ["author", "author_material", "conclusion_act", "ec_check", "ec_commission", "ec_role",
            "ec_role_in_commission", "ec_role_types", "ec_sections", "material_types", "materials", "natperson_post",
            "natural_person", "post", "vkek_check", "vkek_commission", "vkek_control_lists", "vkek_groups", "vkek_role",
            "vkek_role_in_commission", "vkek_role_types", "app_permissions"];
        foreach (string table in tables) result.AppendLine($"GRANT SELECT ON `{database}`.`{table}` TO {account};");
        foreach (var operation in catalog.All.Where(operation => operation.Kind == "StoredProcedure"))
            result.AppendLine($"GRANT EXECUTE ON PROCEDURE `{database}`.`{operation.Sql}` TO {account};");
        result.AppendLine($"GRANT SELECT,INSERT,UPDATE ON `{database}`.vkek_control_lists TO {account};");
        result.AppendLine($"GRANT SELECT,INSERT,UPDATE ON `{database}`.app_record_versions TO {account};");
        result.AppendLine($"GRANT INSERT ON `{database}`.app_audit_log TO {account};");
        result.AppendLine($"GRANT SELECT,INSERT,UPDATE ON `{database}`.app_users TO {account};");
        result.AppendLine($"GRANT SELECT,INSERT,DELETE ON `{database}`.app_user_permissions TO {account};");
        result.AppendLine($"GRANT SELECT,INSERT,DELETE ON `{database}`.app_sessions TO {account};");
        return result.ToString();
    }
}
