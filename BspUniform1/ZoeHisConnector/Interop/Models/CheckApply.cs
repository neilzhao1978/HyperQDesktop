namespace ZoeHisConnector.Interop.Models;

/// <summary>
/// 检查申请单（CheckAppInfoAdd / CheckAppInfoUpdate 的 observationRequest）。
/// </summary>
public class CheckApply
{
    /// <summary>检查申请单编号（…1.24），必填。</summary>
    public string ApplyNo { get; set; } = string.Empty;

    /// <summary>总费用（金额）。</summary>
    public string Charges { get; set; } = string.Empty;

    /// <summary>申请单详细内容。</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>申请单有效日期时间上限。</summary>
    public DateTime? EffectiveLow { get; set; }

    /// <summary>申请单有效日期时间下限。</summary>
    public DateTime? EffectiveHigh { get; set; }

    /// <summary>优先（紧急）度：0 普通医嘱、1 紧急医嘱。</summary>
    public string PriorityCode { get; set; } = "0";

    public string PriorityName { get; set; } = "普通";

    /// <summary>开单时间。</summary>
    public DateTime? OrderTime { get; set; }

    /// <summary>开单医生 / 送检医生。</summary>
    public OperatorInfo Author { get; set; } = new();

    /// <summary>申请科室。</summary>
    public string ApplyDeptCode { get; set; } = string.Empty;
    public string ApplyDeptName { get; set; } = string.Empty;

    /// <summary>审核者与审核时间。</summary>
    public OperatorInfo? Verifier { get; set; }
    public DateTime? VerifyTime { get; set; }

    /// <summary>检查项目，可多项（component2 循环）。</summary>
    public List<CheckApplyItem> Items { get; set; } = new();

    /// <summary>申请注意事项（subjectOf6/annotation）。</summary>
    public string Annotation { get; set; } = string.Empty;

    /// <summary>病史摘要（code=16）。</summary>
    public string MedicalHistory { get; set; } = string.Empty;

    /// <summary>主诉信息（code=25）。</summary>
    public string ChiefComplaint { get; set; } = string.Empty;

    /// <summary>体格检查（code=26）。</summary>
    public string PhysicalExam { get; set; } = string.Empty;

    /// <summary>临床印象（code=27）。</summary>
    public string ClinicalImpression { get; set; } = string.Empty;

    /// <summary>注意事项（code=05）。</summary>
    public string Notice { get; set; } = string.Empty;

    /// <summary>患者与就诊信息。</summary>
    public PatientInfo Patient { get; set; } = new();

    /// <summary>诊断（检查申请原因）。</summary>
    public DiagnosisInfo? Diagnosis { get; set; }
}

/// <summary>检查申请单中的一个检查项目。</summary>
public class CheckApplyItem
{
    /// <summary>医嘱ID（…1.28）。</summary>
    public string OrderId { get; set; } = string.Empty;

    /// <summary>检查项目编码，必填。</summary>
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    /// <summary>检查方式编码，代码表 2.16.156.10011.2.3.2.47。</summary>
    public string MethodCode { get; set; } = string.Empty;
    public string MethodName { get; set; } = string.Empty;

    /// <summary>检查类型编码。</summary>
    public string ExamTypeCode { get; set; } = string.Empty;
    public string ExamTypeName { get; set; } = string.Empty;

    /// <summary>检查部位编码。</summary>
    public string BodyPartCode { get; set; } = string.Empty;
    public string BodyPartName { get; set; } = string.Empty;

    /// <summary>执行科室。</summary>
    public string ExecDeptCode { get; set; } = string.Empty;
    public string ExecDeptName { get; set; } = string.Empty;

    /// <summary>执行时间。</summary>
    public DateTime? ExecTime { get; set; }
}

/// <summary>检查申请信息查询条件（CheckAppInfoQuery）。</summary>
public class CheckApplyQuery
{
    /// <summary>申请单编号（…1.24）。</summary>
    public string? ApplyNo { get; set; }

    /// <summary>住院号（…1.12）。</summary>
    public string? InpatientNo { get; set; }

    /// <summary>门急诊号（…1.11）。</summary>
    public string? OutpatientNo { get; set; }

    /// <summary>申请单开立者工号（…1.4）。</summary>
    public string? AuthorId { get; set; }

    /// <summary>申请单有效日期时间上限，按时间段拉取待检列表时使用。</summary>
    public DateTime? EffectiveLow { get; set; }

    /// <summary>申请单有效日期时间下限。</summary>
    public DateTime? EffectiveHigh { get; set; }

    /// <summary>身份证号（…1.3）。</summary>
    public string? IdCardNo { get; set; }

    /// <summary>医保卡号（…1.15）。</summary>
    public string? InsuranceCardNo { get; set; }

    /// <summary>患者ID（…2.5.1.4）。</summary>
    public string? PatientId { get; set; }
}
