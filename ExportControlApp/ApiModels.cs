using System.Runtime.Serialization;

namespace ExportControlApp_v1._0
{
    [DataContract]
    public class ApiProblem
    {
        [DataMember(Name = "title")] public string Title { get; set; }
    }
    [DataContract]
    public class ApiLoginRequest
    {
        [DataMember(Name = "login")] public string Login { get; set; }
        [DataMember(Name = "password")] public string Password { get; set; }
    }

    [DataContract]
    public class ApiLoginResponse
    {
        [DataMember(Name = "accessToken")] public string AccessToken { get; set; }
        [DataMember(Name = "expiresAtUtc")] public string ExpiresAtUtc { get; set; }
        [DataMember(Name = "user")] public ApiUserProfile User { get; set; }
    }

    [DataContract]
    public class ApiUserProfile
    {
        [DataMember(Name = "userId")] public long UserId { get; set; }
        [DataMember(Name = "login")] public string Login { get; set; }
        [DataMember(Name = "displayName")] public string DisplayName { get; set; }
        [DataMember(Name = "permissions")] public string[] Permissions { get; set; }
    }

    [DataContract]
    public class ApiMaterial
    {
        [DataMember(Name = "materialId")] public int MaterialId { get; set; }
        [DataMember(Name = "heading")] public string Heading { get; set; }
        [DataMember(Name = "dateReceipt")] public string DateReceipt { get; set; }
        [DataMember(Name = "dateOfficial")] public string DateOfficial { get; set; }
    }
}
