using System.Runtime.Serialization;

namespace ExportControl.Contracts
{
    [DataContract]
    public class UserAccount
    {
        [DataMember(Name = "id")] public long Id { get; set; }
        [DataMember(Name = "login")] public string Login { get; set; } = "";
        [DataMember(Name = "displayName")] public string DisplayName { get; set; } = "";
        [DataMember(Name = "isActive")] public bool IsActive { get; set; } = true;
        [DataMember(Name = "permissions")] public string[] Permissions { get; set; } = new string[0];
    }
    [DataContract]
    public class PermissionOption
    {
        [DataMember(Name = "code")] public string Code { get; set; } = "";
        [DataMember(Name = "description")] public string Description { get; set; } = "";
        public override string ToString() { return Description; }
    }
    [DataContract]
    public class UserAdministration
    {
        [DataMember(Name = "users")] public UserAccount[] Users { get; set; } = new UserAccount[0];
        [DataMember(Name = "permissions")] public PermissionOption[] Permissions { get; set; } = new PermissionOption[0];
    }
    [DataContract]
    public class UserSave
    {
        [DataMember(Name = "id")] public long Id { get; set; }
        [DataMember(Name = "login")] public string Login { get; set; } = "";
        [DataMember(Name = "displayName")] public string DisplayName { get; set; } = "";
        [DataMember(Name = "isActive")] public bool IsActive { get; set; } = true;
        [DataMember(Name = "password")] public string Password { get; set; } = "";
        [DataMember(Name = "permissions")] public string[] Permissions { get; set; } = new string[0];
    }
}
