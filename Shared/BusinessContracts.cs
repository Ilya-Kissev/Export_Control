using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ExportControl.Contracts
{
    [DataContract]
    public class WireParameter
    {
        [DataMember(Name = "type")] public string Type { get; set; } = "null";
        [DataMember(Name = "value")] public string Value { get; set; } = "";
    }
    [DataContract]
    public class OperationRequest
    {
        [DataMember(Name = "parameters")] public Dictionary<string, WireParameter> Parameters { get; set; } = new Dictionary<string, WireParameter>();
        [DataMember(Name = "expectedVersion")] public string ExpectedVersion { get; set; } = "";
    }
    [DataContract]
    public class ColumnSpec
    {
        [DataMember(Name = "name")] public string Name { get; set; } = "";
        [DataMember(Name = "type")] public string Type { get; set; } = "String";
    }
    [DataContract]
    public class TableResult
    {
        [DataMember(Name = "columns")] public ColumnSpec[] Columns { get; set; } = new ColumnSpec[0];
        [DataMember(Name = "rows")] public string[][] Rows { get; set; } = new string[0][];
        [DataMember(Name = "version")] public string Version { get; set; } = "";
    }
    [DataContract]
    public class SaveResult
    {
        [DataMember(Name = "id")] public int Id { get; set; }
    }
    [DataContract]
    public class MaterialSave
    {
        [DataMember(Name = "id")] public int Id { get; set; } = -1;
        [DataMember(Name = "expectedVersion")] public string ExpectedVersion { get; set; } = "";
        [DataMember(Name = "typeId")] public int TypeId { get; set; }
        [DataMember(Name = "heading")] public string Heading { get; set; } = "";
        [DataMember(Name = "link")] public string Link { get; set; } = "";
        [DataMember(Name = "dateReceipt")] public string DateReceipt { get; set; } = "";
        [DataMember(Name = "dateOfficial")] public string DateOfficial { get; set; } = "";
        [DataMember(Name = "additionalAuthors")] public string AdditionalAuthors { get; set; } = "";
        [DataMember(Name = "field")] public string Field { get; set; } = "";
        [DataMember(Name = "jname")] public string Jname { get; set; } = "";
        [DataMember(Name = "pages")] public int Pages { get; set; }
        [DataMember(Name = "fig")] public int Fig { get; set; }
        [DataMember(Name = "authorIds")] public int[] AuthorIds { get; set; } = new int[0];
    }
    [DataContract]
    public class CommissionSave
    {
        [DataMember(Name = "id")] public int Id { get; set; } = -1;
        [DataMember(Name = "expectedVersion")] public string ExpectedVersion { get; set; } = "";
        [DataMember(Name = "family")] public string Family { get; set; } = "ec";
        [DataMember(Name = "materialId")] public int MaterialId { get; set; }
        [DataMember(Name = "checkId")] public int CheckId { get; set; }
        [DataMember(Name = "sectionId")] public int SectionId { get; set; }
        [DataMember(Name = "protocolNumber")] public int ProtocolNumber { get; set; }
        [DataMember(Name = "actNumber")] public int ActNumber { get; set; }
        [DataMember(Name = "date")] public string Date { get; set; } = "";
        [DataMember(Name = "roleIds")] public int[] RoleIds { get; set; } = new int[0];
    }
    [DataContract]
    public class ControlListSave
    {
        [DataMember(Name = "dateStart")] public string DateStart { get; set; } = "";
        [DataMember(Name = "dateEnd")] public string DateEnd { get; set; } = "";
    }
}
