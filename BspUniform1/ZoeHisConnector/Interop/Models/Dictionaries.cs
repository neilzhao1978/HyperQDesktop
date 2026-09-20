namespace ZoeHisConnector.Interop.Models;

/// <summary>诊疗项目字典查询条件（GetClinicItemDict 入参）。</summary>
public class ClinicItemQuery
{
    /// <summary>机构代码，为空时默认当前机构（总院）。</summary>
    public string OrgCode { get; set; } = string.Empty;

    /// <summary>项目代码（智业实施给的样例里有这个字段，说明书未列）。</summary>
    public string ItemCode { get; set; } = string.Empty;

    /// <summary>项目名称，支持模糊查询。与 ItemCode 同时为空时按智业样例理解为查全部。</summary>
    public string ItemName { get; set; } = string.Empty;
}

/// <summary>诊疗项目字典条目（returnContent）。</summary>
public class ClinicItem
{
    public string ItemCode { get; set; } = string.Empty;

    /// <summary>类别。</summary>
    public string ClassCode { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;

    /// <summary>药品规格。</summary>
    public string ItemSpec { get; set; } = string.Empty;

    /// <summary>药品规格单位。</summary>
    public string ItemSpecUnit { get; set; } = string.Empty;

    /// <summary>单价。</summary>
    public string ItemPrice { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    /// <summary>拼音码。</summary>
    public string SpellCode { get; set; } = string.Empty;

    /// <summary>五笔音首码。说明书里的结束标签误写为 wbzxCodee，解析时两种都认。</summary>
    public string WbzxCode { get; set; } = string.Empty;
}

/// <summary>医疗卫生机构（科室）查询条件（OrganizationInfoQuery）。</summary>
public class OrganizationQuery
{
    /// <summary>科室标识（…1.26）。</summary>
    public string? OrganizationId { get; set; }

    /// <summary>科室实体名称。</summary>
    public string? OrganizationName { get; set; }

    /// <summary>角色状态，默认 active。</summary>
    public string Status { get; set; } = "active";
}

/// <summary>医疗卫生机构（科室）信息。</summary>
public class OrganizationInfo
{
    /// <summary>科室标识。</summary>
    public string OrganizationId { get; set; } = string.Empty;

    /// <summary>科室分类代码，代码表 2.16.156.10011.2.3.2.62。</summary>
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>科室角色名称。</summary>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>科室实体名称。</summary>
    public string OrganizationName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    public string Telecom { get; set; } = string.Empty;

    /// <summary>角色状态。</summary>
    public string StatusCode { get; set; } = string.Empty;
}

/// <summary>医护人员查询条件（ProviderInfoQuery）。</summary>
public class ProviderQuery
{
    /// <summary>医护人员标识（…1.4）。</summary>
    public string? ProviderId { get; set; }

    /// <summary>医护人员身份证件号码（…1.3）。</summary>
    public string? IdCardNo { get; set; }

    /// <summary>姓名。</summary>
    public string? ProviderName { get; set; }

    /// <summary>性别代码，代码表 2.16.156.10011.2.3.3.4。</summary>
    public string? GenderCode { get; set; }
    public string? GenderName { get; set; }

    /// <summary>角色有效期间（下限 / 上限）。</summary>
    public DateTime? EffectiveLow { get; set; }
    public DateTime? EffectiveHigh { get; set; }
}

/// <summary>医护人员信息。</summary>
public class ProviderInfo
{
    /// <summary>医务人员工号。</summary>
    public string ProviderId { get; set; } = string.Empty;

    /// <summary>专业技术职务类别代码，代码表 2.16.156.10011.2.3.1.209。</summary>
    public string TitleCode { get; set; } = string.Empty;
    public string TitleName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    public string Telecom { get; set; } = string.Empty;

    /// <summary>角色状态。</summary>
    public string StatusCode { get; set; } = string.Empty;

    public DateTime? EffectiveLow { get; set; }
    public DateTime? EffectiveHigh { get; set; }

    public string IdCardNo { get; set; } = string.Empty;

    /// <summary>证件类型代码，代码表 2.16.156.10011.2.3.1.1。</summary>
    public string IdTypeCode { get; set; } = string.Empty;
    public string IdTypeName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string GenderCode { get; set; } = string.Empty;
    public string GenderName { get; set; } = string.Empty;

    public DateTime? Birthday { get; set; }

    /// <summary>隶属科室。</summary>
    public string DeptCode { get; set; } = string.Empty;
    public string DeptName { get; set; } = string.Empty;
}
