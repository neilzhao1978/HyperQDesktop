namespace ZoeHisConnector.Interop.Models;

/// <summary>
/// HL7 报文里的患者与就诊信息（componentOf1/encounter）。
/// </summary>
public class PatientInfo
{
    /// <summary>域ID（2.16.156.10011.2.5.1.5）。</summary>
    public string DomainId { get; set; } = string.Empty;

    /// <summary>患者ID（2.16.156.10011.2.5.1.4）。</summary>
    public string PatientId { get; set; } = string.Empty;

    /// <summary>门（急）诊号标识（…1.11）。</summary>
    public string OutpatientNo { get; set; } = string.Empty;

    /// <summary>住院号标识（…1.12）。</summary>
    public string InpatientNo { get; set; } = string.Empty;

    /// <summary>身份证号（…1.3）。</summary>
    public string IdCardNo { get; set; } = string.Empty;

    /// <summary>医保卡号（…1.15）。</summary>
    public string InsuranceCardNo { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    /// <summary>性别代码，代码表 2.16.156.10011.2.3.3.4。</summary>
    public string GenderCode { get; set; } = string.Empty;

    public DateTime? Birthday { get; set; }

    public string Age { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    /// <summary>就诊次数（…2.5.1.8）。</summary>
    public string EncounterTimes { get; set; } = string.Empty;

    /// <summary>就诊流水号（…2.5.1.9）。</summary>
    public string EncounterNo { get; set; } = string.Empty;

    /// <summary>就诊类别编码，代码表 2.16.156.10011.2.3.1.271。</summary>
    public string VisitTypeCode { get; set; } = string.Empty;

    public string VisitTypeName { get; set; } = string.Empty;

    /// <summary>住院位置：病床编号 / 病床号 / 病房编号 / 病房号 / 科室 / 病区。</summary>
    public string BedId { get; set; } = string.Empty;
    public string BedNo { get; set; } = string.Empty;
    public string RoomId { get; set; } = string.Empty;
    public string RoomNo { get; set; } = string.Empty;
    public string DeptId { get; set; } = string.Empty;
    public string DeptName { get; set; } = string.Empty;
    public string WardId { get; set; } = string.Empty;
    public string WardName { get; set; } = string.Empty;
}

/// <summary>诊断（检查申请原因）。</summary>
public class DiagnosisInfo
{
    /// <summary>诊断类别编码，代码表 2.16.156.10011.2.5.1.10。</summary>
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public DateTime? DiagnoseTime { get; set; }

    /// <summary>疾病编码，代码表 2.16.156.10011.2.3.3.11（ICD）。</summary>
    public string DiseaseCode { get; set; } = string.Empty;
    public string DiseaseName { get; set; } = string.Empty;

    /// <summary>就诊原因描述。</summary>
    public string Reason { get; set; } = string.Empty;
}

/// <summary>人员（开单医生 / 审核者 / 操作人 / 预约员）。</summary>
public class OperatorInfo
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public OperatorInfo() { }

    public OperatorInfo(string code, string name)
    {
        Code = code;
        Name = name;
    }

    /// <summary>报告类扁平接口用「姓名/工牌」拼法。</summary>
    public override string ToString() =>
        string.IsNullOrWhiteSpace(Code) ? Name : $"{Name}/{Code}";
}
