namespace ZoeHisConnector.Interop.Models;

/// <summary>
/// 危急值发送报文（SendRis/Uis/Ess/EcgCriticalValue）。
/// 注意说明书里的标签拼写错误（prescrobeNo、recieveOperator）必须原样发送。
/// </summary>
public class CriticalValueRequest
{
    /// <summary>病人ID。</summary>
    public string PatientId { get; set; } = string.Empty;

    /// <summary>门诊挂号号 / 住院号 / 体检号（messageEventNo）。</summary>
    public string MessageEventNo { get; set; } = string.Empty;

    /// <summary>住院序号。</summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>就诊类型：1 门诊、2 住院、3 体检。</summary>
    public string VisitType { get; set; } = Interop.VisitType.PhysicalExam;

    /// <summary>急诊标志。</summary>
    public string EmergencyFlag { get; set; } = "0";

    /// <summary>检查类别代码，心电为 020206。</summary>
    public string SubjectClass { get; set; } = Interop.SubjectClass.Ecg;

    /// <summary>医嘱号。标签名在说明书里拼作 prescrobeNo。</summary>
    public string PrescribeNo { get; set; } = string.Empty;

    /// <summary>单据号。</summary>
    public string HisBillNo { get; set; } = string.Empty;

    /// <summary>报告单号。</summary>
    public string ReportBillNo { get; set; } = string.Empty;

    /// <summary>报告名称。</summary>
    public string BillTitle { get; set; } = string.Empty;

    public DateTime? ReportTime { get; set; }

    /// <summary>发送人（姓名/工号）。</summary>
    public string SendOperator { get; set; } = string.Empty;

    /// <summary>接收人（姓名/工号）。标签名在说明书里拼作 recieveOperator。</summary>
    public string ReceiveOperator { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    /// <summary>科室代码。</summary>
    public string DeptCode { get; set; } = string.Empty;

    /// <summary>复查前结果。</summary>
    public string RecheckResult { get; set; } = string.Empty;

    /// <summary>危急项目明细。</summary>
    public List<CriticalValueItem> Items { get; set; } = new();
}

/// <summary>危急值明细项（item，全部为属性）。</summary>
public class CriticalValueItem
{
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    /// <summary>当前值或描述。</summary>
    public string ItemResult { get; set; } = string.Empty;

    public string ReferenceLowLimit { get; set; } = string.Empty;
    public string ReferenceHighLimit { get; set; } = string.Empty;

    /// <summary>正常范围。</summary>
    public string NormalResult { get; set; } = string.Empty;
}

/// <summary>
/// 危急值反馈报文（ResponseRis/Uis/Ess/EcgCriticalValue）。
/// 说明书里的 responeTime 拼写错误必须原样发送。
/// </summary>
public class CriticalValueResponse
{
    public string PatientId { get; set; } = string.Empty;

    /// <summary>事件号（门诊挂号号 / 住院号）。</summary>
    public string VisitNo { get; set; } = string.Empty;

    /// <summary>就诊类型：1 门急诊、2 住院、3 体检。</summary>
    public string VisitType { get; set; } = Interop.VisitType.PhysicalExam;

    public string SubjectClass { get; set; } = Interop.SubjectClass.Ecg;

    public string ReportBillNo { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;

    /// <summary>处理人姓名。</summary>
    public string AccepterName { get; set; } = string.Empty;

    /// <summary>处理人工号。</summary>
    public string AccepterNo { get; set; } = string.Empty;

    /// <summary>处理人电脑。</summary>
    public string AccepterComputer { get; set; } = string.Empty;

    /// <summary>处理人手机号码。</summary>
    public string AccepterMobile { get; set; } = string.Empty;

    /// <summary>处理时间。标签名在说明书里拼作 responeTime。</summary>
    public DateTime? ResponseTime { get; set; }

    /// <summary>处理意见。</summary>
    public string FeedBack { get; set; } = string.Empty;
}
