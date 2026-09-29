namespace ZoeHisConnector.Interop.Models;

/// <summary>
/// 检查报告（SendRisReport / SendUisReport / SendEssReport / SendEcgReport 共用报文）。
/// 字段与说明书 v2.4 第 3.7 节一一对应，属性名即 XML 标签名。
/// </summary>
public class ExamReport
{
    // ---- 患者 ----
    /// <summary>病人ID（HIS的病人ID）。</summary>
    public string PatientId { get; set; } = string.Empty;

    /// <summary>就诊号（门诊挂号号/住院号）。</summary>
    public string VisitNo { get; set; } = string.Empty;

    /// <summary>就诊类型：1 门诊、2 住院、3 体检。</summary>
    public string VisitType { get; set; } = Interop.VisitType.PhysicalExam;

    /// <summary>急诊标志：0 普通、1 急诊。</summary>
    public string EmergencyFlag { get; set; } = "0";

    public string PatientName { get; set; } = string.Empty;

    /// <summary>性别：0 男、1 女、8 未定、9 未知。注意不是东昇的 1男/2女。</summary>
    public string PatientSex { get; set; } = ReportGender.Unknown;

    public DateTime? PatientBirthDay { get; set; }
    public string PatientAge { get; set; } = string.Empty;
    public string BedNo { get; set; } = string.Empty;
    public string DiagnoseCode { get; set; } = string.Empty;
    public string DiagnoseName { get; set; } = string.Empty;

    /// <summary>病史。</summary>
    public string MedicalHistory { get; set; } = string.Empty;

    // ---- 申请 ----
    /// <summary>申请单号，可多个（applyNos/applyNo）。</summary>
    public List<string> ApplyNos { get; set; } = new();

    /// <summary>申请人（姓名/工牌）。</summary>
    public string ApplyOperator { get; set; } = string.Empty;

    public string ApplyDeptCode { get; set; } = string.Empty;
    public string ApplyDeptName { get; set; } = string.Empty;
    public DateTime? ApplyTime { get; set; }

    // ---- 报告 ----
    /// <summary>报告单号。</summary>
    public string ReportNo { get; set; } = string.Empty;

    /// <summary>报告标题。</summary>
    public string ReportTitle { get; set; } = string.Empty;

    /// <summary>检查类别代码，心电为 020206。</summary>
    public string SubjectClass { get; set; } = Interop.SubjectClass.Ecg;

    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    /// <summary>检查方法。</summary>
    public string ExamMethod { get; set; } = string.Empty;

    /// <summary>检查部位。</summary>
    public string ExamPart { get; set; } = string.Empty;

    /// <summary>检查部位描述。</summary>
    public string ExamPartDesc { get; set; } = string.Empty;

    /// <summary>病情描述。</summary>
    public string VisitStateDesc { get; set; } = string.Empty;

    /// <summary>影像描述。</summary>
    public string ExamImgDesc { get; set; } = string.Empty;

    /// <summary>检查目的。</summary>
    public string ExamPurpose { get; set; } = string.Empty;

    /// <summary>检查设备。</summary>
    public string ExamDevice { get; set; } = string.Empty;
    public string ExamDeviceName { get; set; } = string.Empty;

    // ---- 全流程留痕，操作者一律「姓名/工牌」 ----
    public DateTime? RegisterTime { get; set; }
    public string RegisterOperator { get; set; } = string.Empty;
    public DateTime? ExamTime { get; set; }
    public string ExamDept { get; set; } = string.Empty;
    public string ExamOperator { get; set; } = string.Empty;
    public DateTime? ReportTime { get; set; }
    public string ReportOperator { get; set; } = string.Empty;
    public DateTime? AuditTime { get; set; }
    public string AuditOperator { get; set; } = string.Empty;
    public DateTime? PrintTime { get; set; }
    public string PrintOperator { get; set; } = string.Empty;

    public string Remark { get; set; } = string.Empty;

    /// <summary>参数明细，说明书注明「心脏彩超独有」，心电可留空。</summary>
    public List<ExamReportParam> ParmDetails { get; set; } = new();

    /// <summary>PDF报告Url地址，没有PDF报告可不提供。</summary>
    public string ReportPdfUrl { get; set; } = string.Empty;

    /// <summary>图像，没有单独图像可不提供。</summary>
    public List<ExamReportImage> Images { get; set; } = new();

    /// <summary>检查结果。</summary>
    public string ExamResult { get; set; } = string.Empty;

    /// <summary>异常标志：0 正常、1 异常。</summary>
    public string AbnormalFlag { get; set; } = string.Empty;
}

/// <summary>报告参数明细（parmDetail）。</summary>
public class ExamReportParam
{
    public string ParmItemNo { get; set; } = string.Empty;
    public string ParmEngName { get; set; } = string.Empty;
    public string ParmChiName { get; set; } = string.Empty;
    public string ParmValue { get; set; } = string.Empty;
    public string ParmSortNo { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
}

/// <summary>报告图像（image）。</summary>
public class ExamReportImage
{
    public string Code { get; set; } = string.Empty;

    /// <summary>图像序号。</summary>
    public string Sub { get; set; } = string.Empty;

    /// <summary>图像类型：1 普通图像、2 dicom。</summary>
    public string TypeCode { get; set; } = "1";

    public string Remark { get; set; } = string.Empty;

    /// <summary>图片路径（元素文本）。</summary>
    public string Path { get; set; } = string.Empty;
}
