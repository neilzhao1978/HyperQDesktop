using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 危急值交互服务：Send{Uis|Ris|Ess|Ecg}CriticalValue 与 Response{…}CriticalValue。
/// 说明书里有几个拼写错误的标签（prescrobeNo / recieveOperator / responeTime），
/// 平台按错误拼写解析，这里必须原样发送，不要"顺手改正"。
/// </summary>
public class CriticalValueService : InteropServiceBase
{
    public CriticalValueService(IInteropTransport transport, InteropOptions options)
        : base(transport, options)
    {
    }

    // ---------- 发送危急值 ----------

    /// <summary>发送心电危急值。</summary>
    public Task<string> SendEcgAsync(CriticalValueRequest request, CancellationToken cancellationToken = default) =>
        SendCriticalValueAsync(InteropActions.SendEcgCriticalValue, request, cancellationToken);

    /// <summary>发送超声危急值。</summary>
    public Task<string> SendUisAsync(CriticalValueRequest request, CancellationToken cancellationToken = default) =>
        SendCriticalValueAsync(InteropActions.SendUisCriticalValue, request, cancellationToken);

    /// <summary>发送放射危急值。</summary>
    public Task<string> SendRisAsync(CriticalValueRequest request, CancellationToken cancellationToken = default) =>
        SendCriticalValueAsync(InteropActions.SendRisCriticalValue, request, cancellationToken);

    /// <summary>发送内镜危急值。</summary>
    public Task<string> SendEssAsync(CriticalValueRequest request, CancellationToken cancellationToken = default) =>
        SendCriticalValueAsync(InteropActions.SendEssCriticalValue, request, cancellationToken);

    /// <summary>按 action 发送危急值，返回平台响应原文。</summary>
    public Task<string> SendCriticalValueAsync(
        string action,
        CriticalValueRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.ReportBillNo))
            throw new InteropException(action, "报告单号（reportBillNo）为必填项。");

        return SendAsync(action, BuildSend(request), cancellationToken);
    }

    // ---------- 危急值反馈 ----------

    /// <summary>心电危急值反馈。</summary>
    public Task<string> RespondEcgAsync(CriticalValueResponse response, CancellationToken cancellationToken = default) =>
        RespondCriticalValueAsync(InteropActions.ResponseEcgCriticalValue, response, cancellationToken);

    /// <summary>超声危急值反馈。</summary>
    public Task<string> RespondUisAsync(CriticalValueResponse response, CancellationToken cancellationToken = default) =>
        RespondCriticalValueAsync(InteropActions.ResponseUisCriticalValue, response, cancellationToken);

    /// <summary>放射危急值反馈。</summary>
    public Task<string> RespondRisAsync(CriticalValueResponse response, CancellationToken cancellationToken = default) =>
        RespondCriticalValueAsync(InteropActions.ResponseRisCriticalValue, response, cancellationToken);

    /// <summary>内镜危急值反馈。</summary>
    public Task<string> RespondEssAsync(CriticalValueResponse response, CancellationToken cancellationToken = default) =>
        RespondCriticalValueAsync(InteropActions.ResponseEssCriticalValue, response, cancellationToken);

    /// <summary>按 action 反馈危急值处理结果，返回平台响应原文。</summary>
    public Task<string> RespondCriticalValueAsync(
        string action,
        CriticalValueResponse response,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(response.ReportBillNo))
            throw new InteropException(action, "报告单号（reportBillNo）为必填项。");

        return SendAsync(action, BuildResponse(response), cancellationToken);
    }

    // ---------- 报文构造 ----------

    /// <summary>构造发送危急值报文。</summary>
    public static XDocument BuildSend(CriticalValueRequest request)
    {
        var root = new XElement("root",
            new XElement("patientId", request.PatientId),
            new XElement("messageEventNo", request.MessageEventNo),
            new XElement("serialNo", request.SerialNo),
            new XElement("visitType", request.VisitType),
            new XElement("emerFlag", request.EmergencyFlag),
            new XElement("subjectClass", request.SubjectClass),
            // 说明书拼写：prescrobeNo（少了 i），原样发送。
            new XElement("prescrobeNo", request.PrescribeNo),
            new XElement("hisBillNo", request.HisBillNo),
            new XElement("reportBillNo", request.ReportBillNo),
            new XElement("billTitle", request.BillTitle),
            new XElement("reportTime", InteropMessage.Ts(request.ReportTime) ?? string.Empty),
            new XElement("sendOperator", request.SendOperator),
            // 说明书拼写：recieveOperator，原样发送。
            new XElement("recieveOperator", request.ReceiveOperator),
            new XElement("patientName", request.PatientName),
            new XElement("deptCode", request.DeptCode),
            new XElement("recheckResult", request.RecheckResult),
            new XElement("items", request.Items.Select(i =>
                new XElement("item",
                    new XAttribute("itemCode", i.ItemCode),
                    new XAttribute("itemName", i.ItemName),
                    new XAttribute("itemResult", i.ItemResult),
                    new XAttribute("referenceLowLimit", i.ReferenceLowLimit),
                    new XAttribute("referenceHighLimit", i.ReferenceHighLimit),
                    new XAttribute("normalResult", i.NormalResult)))));

        return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
    }

    /// <summary>构造危急值反馈报文。</summary>
    public static XDocument BuildResponse(CriticalValueResponse response)
    {
        var root = new XElement("root",
            new XElement("patientId", response.PatientId),
            new XElement("visitNo", response.VisitNo),
            new XElement("visitType", response.VisitType),
            new XElement("subjectClass", response.SubjectClass),
            new XElement("reportBillNo", response.ReportBillNo),
            new XElement("itemName", response.ItemName),
            new XElement("itemCode", response.ItemCode),
            new XElement("accepterName", response.AccepterName),
            new XElement("accepterNo", response.AccepterNo),
            new XElement("accepterComputer", response.AccepterComputer),
            new XElement("accepterMobile", response.AccepterMobile),
            // 说明书拼写：responeTime（少了 s），原样发送。
            new XElement("responeTime", InteropMessage.Ts(response.ResponseTime) ?? string.Empty),
            new XElement("feedBack", response.FeedBack));

        return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
    }
}
