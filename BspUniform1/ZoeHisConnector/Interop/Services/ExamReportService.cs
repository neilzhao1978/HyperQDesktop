using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 检查报告推送服务：SendRisReport / SendUisReport / SendEssReport / SendEcgReport。
/// 四个 action 报文结构完全相同，只是 action 名和 subjectClass 不同。
/// </summary>
public class ExamReportService : InteropServiceBase
{
    public ExamReportService(IInteropTransport transport, InteropOptions options)
        : base(transport, options)
    {
    }

    /// <summary>心电发送报告 —— ZoeHisConnector 的主用接口。</summary>
    public Task<string> SendEcgReportAsync(ExamReport report, CancellationToken cancellationToken = default) =>
        SendReportAsync(InteropActions.SendEcgReport, report, cancellationToken);

    /// <summary>放射发送报告。</summary>
    public Task<string> SendRisReportAsync(ExamReport report, CancellationToken cancellationToken = default) =>
        SendReportAsync(InteropActions.SendRisReport, report, cancellationToken);

    /// <summary>超声发送报告。</summary>
    public Task<string> SendUisReportAsync(ExamReport report, CancellationToken cancellationToken = default) =>
        SendReportAsync(InteropActions.SendUisReport, report, cancellationToken);

    /// <summary>内镜发送报告。</summary>
    public Task<string> SendEssReportAsync(ExamReport report, CancellationToken cancellationToken = default) =>
        SendReportAsync(InteropActions.SendEssReport, report, cancellationToken);

    /// <summary>按 action 推送报告，返回平台响应原文。</summary>
    public Task<string> SendReportAsync(
        string action,
        ExamReport report,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(report.ReportNo))
            throw new InteropException(action, "报告单号（reportNo）为必填项。");

        return SendAsync(action, Build(report), cancellationToken);
    }

    /// <summary>构造报告报文，单独公开便于在诊断窗口里预览。</summary>
    public static XDocument Build(ExamReport report)
    {
        var root = new XElement("root",
            new XElement("patientId", report.PatientId),
            new XElement("visitNo", report.VisitNo),
            new XElement("visitType", report.VisitType),
            new XElement("emergencyFlag", report.EmergencyFlag),
            new XElement("patientName", report.PatientName),
            new XElement("patientSex", report.PatientSex),
            new XElement("patientBirthDay", InteropMessage.Date(report.PatientBirthDay) ?? string.Empty),
            new XElement("patientAge", report.PatientAge),
            new XElement("bedNo", report.BedNo),
            new XElement("diagnoseCode", report.DiagnoseCode),
            new XElement("diagnoseName", report.DiagnoseName),
            new XElement("medicalHistory", report.MedicalHistory),
            new XElement("applyNos", report.ApplyNos.Select(no => new XElement("applyNo", no))),
            new XElement("applyOperator", report.ApplyOperator),
            new XElement("applyDeptCode", report.ApplyDeptCode),
            new XElement("applyDeptName", report.ApplyDeptName),
            new XElement("applyTime", InteropMessage.Ts(report.ApplyTime) ?? string.Empty),
            new XElement("reportNo", report.ReportNo),
            new XElement("reportTitle", report.ReportTitle),
            new XElement("subjectClass", report.SubjectClass),
            new XElement("itemCode", report.ItemCode),
            new XElement("itemName", report.ItemName),
            new XElement("examMethod", report.ExamMethod),
            new XElement("examPart", report.ExamPart),
            new XElement("examPartDesc", report.ExamPartDesc),
            new XElement("visitStateDesc", report.VisitStateDesc),
            new XElement("examImgDesc", report.ExamImgDesc),
            new XElement("examPurpose", report.ExamPurpose),
            new XElement("examDevice", report.ExamDevice),
            new XElement("examDeviceName", report.ExamDeviceName),
            new XElement("registerTime", InteropMessage.Ts(report.RegisterTime) ?? string.Empty),
            new XElement("registerOperator", report.RegisterOperator),
            new XElement("examTime", InteropMessage.Ts(report.ExamTime) ?? string.Empty),
            new XElement("examDept", report.ExamDept),
            new XElement("examOperator", report.ExamOperator),
            new XElement("reportTime", InteropMessage.Ts(report.ReportTime) ?? string.Empty),
            new XElement("reportOperator", report.ReportOperator),
            new XElement("auditTime", InteropMessage.Ts(report.AuditTime) ?? string.Empty),
            new XElement("auditOperator", report.AuditOperator),
            new XElement("printTime", InteropMessage.Ts(report.PrintTime) ?? string.Empty),
            new XElement("printOperator", report.PrintOperator),
            new XElement("remark", report.Remark),
            new XElement("parmDetails", report.ParmDetails.Select(p =>
                new XElement("parmDetail",
                    new XAttribute("parmItemNo", p.ParmItemNo),
                    new XAttribute("parmEngName", p.ParmEngName),
                    new XAttribute("parmChiName", p.ParmChiName),
                    new XAttribute("parmValue", p.ParmValue),
                    new XAttribute("parmSortNo", p.ParmSortNo),
                    new XAttribute("remark", p.Remark)))),
            // 说明书的标签就是小写 url：reportPdfurl，不要改成 reportPdfUrl。
            new XElement("reportPdfurl", report.ReportPdfUrl),
            new XElement("images", report.Images.Select(i =>
                new XElement("image",
                    new XAttribute("code", i.Code),
                    new XAttribute("sub", i.Sub),
                    new XAttribute("typeCode", i.TypeCode),
                    new XAttribute("remark", i.Remark),
                    i.Path))),
            new XElement("examResult", report.ExamResult),
            new XElement("abnormalFlag", report.AbnormalFlag));

        return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
    }
}
