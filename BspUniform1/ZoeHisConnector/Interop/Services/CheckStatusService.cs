using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 检查状态服务：更新 POOR_IN200902UV（placerGroup 结构）、查询 QUMT_IN020030UV01。
/// 这是心电工作站最常调的接口 —— 登记、检查中、已出报告都通过它回写平台。
/// </summary>
public class CheckStatusService : InteropServiceBase
{
    private static XNamespace V3 => Hl7Envelope.V3;
    private static XNamespace Xsi => Hl7Envelope.Xsi;

    public CheckStatusService(IInteropTransport transport, InteropOptions options)
        : base(transport, options)
    {
    }

    /// <summary>检查状态更新，一次可提交多条状态。</summary>
    public Task<AckResult> UpdateAsync(
        CheckStatusUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
            throw new InteropException(InteropActions.CheckStatusInfoUpdate, "至少需要一条检查状态信息。");

        var placerGroup = new XElement(V3 + "placerGroup");
        foreach (var item in request.Items)
            placerGroup.Add(BuildStatus(item));

        placerGroup.Add(Hl7Parts.Encounter(request.Patient));

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            new XElement(V3 + "subject",
                new XAttribute("typeCode", "SUBJ"),
                new XAttribute(Xsi + "nil", "false"),
                placerGroup));

        var message = Hl7Envelope.Build(Options, "POOR_IN200902UV", controlAct);
        return SendHl7Async(InteropActions.CheckStatusInfoUpdate, message, cancellationToken);
    }

    /// <summary>更新一条检查状态的便捷重载。</summary>
    public Task<AckResult> UpdateAsync(
        CheckStatusInfo status,
        PatientInfo patient,
        CancellationToken cancellationToken = default) =>
        UpdateAsync(
            new CheckStatusUpdateRequest { Items = { status }, Patient = patient },
            cancellationToken);

    private static XElement BuildStatus(CheckStatusInfo status) =>
        new(V3 + "component2",
            new XElement(V3 + "observationRequest",
                new XAttribute("classCode", "OBS"),
                Hl7Envelope.Id(Hl7Oids.ApplyNo, status.ApplyNo),
                new XElement(V3 + "code"),
                new XElement(V3 + "statusCode", new XAttribute("code", status.StatusCode)),
                new XElement(V3 + "effectiveTime", new XAttribute(Xsi + "type", "IVL_TS")),
                new XElement(V3 + "performer",
                    new XAttribute("typeCode", "PRF"),
                    new XElement(V3 + "time",
                        new XElement(V3 + "low",
                            new XAttribute("value", InteropMessage.Ts(status.OperateTime) ?? string.Empty))),
                    new XElement(V3 + "assignedEntity",
                        new XAttribute("classCode", "ASSIGNED"),
                        Hl7Envelope.Id(Hl7Oids.ProviderNo, status.Operator.Code),
                        new XElement(V3 + "assignedPerson",
                            new XAttribute("determinerCode", "INSTANCE"),
                            new XAttribute("classCode", "PSN"),
                            Hl7Envelope.Name(status.Operator.Name)))),
                new XElement(V3 + "location",
                    new XAttribute("typeCode", "LOC"),
                    new XAttribute(Xsi + "nil", "false"),
                    new XElement(V3 + "time"),
                    new XElement(V3 + "serviceDeliveryLocation",
                        new XAttribute("classCode", "SDLOC"),
                        new XElement(V3 + "serviceProviderOrganization",
                            new XAttribute("determinerCode", "INSTANCE"),
                            new XAttribute("classCode", "ORG"),
                            Hl7Envelope.Id(Hl7Oids.DeptCode, status.ExecDeptCode),
                            Hl7Envelope.Name(status.ExecDeptName)))),
                new XElement(V3 + "component1",
                    new XAttribute("contextConductionInd", "true"),
                    new XElement(V3 + "processStep",
                        new XAttribute("classCode", "PROC"),
                        Hl7Envelope.Code("code", status.ExamStatusCode, status.ExamStatusName,
                            Hl7Oids.ExamStatusCodeSystem)))));

    /// <summary>检查状态信息查询。</summary>
    public async Task<IReadOnlyList<CheckStatusInfo>> QueryAsync(
        CheckStatusQuery query,
        CancellationToken cancellationToken = default)
    {
        var payload = new XElement(V3 + "queryByParameterPayload",
            new XElement(V3 + "statusCode", new XAttribute("code", "new")),
            Hl7Parts.QueryIdSet("actId", (Hl7Oids.ApplyNo, query.ApplyNo)),
            Hl7Parts.QueryIdSet("authorId", (Hl7Oids.ProviderNo, query.AuthorId)),
            Hl7Parts.QueryRange("effectiveTime", query.EffectiveLow, query.EffectiveHigh),
            Hl7Parts.QueryIdSet("patientId", (Hl7Oids.PatientId, query.PatientId)));

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            new XElement(V3 + "queryByParameter",
                new XElement(V3 + "statusCode", new XAttribute("code", "new")),
                payload));

        var message = Hl7Envelope.Build(Options, "QUMT_IN020030UV01", controlAct);
        var response = await SendAsync(InteropActions.CheckStatusInfoQuery, message, cancellationToken)
            .ConfigureAwait(false);

        Hl7Envelope.ParseAck(InteropActions.CheckStatusInfoQuery, response)
            .EnsureSuccess(InteropActions.CheckStatusInfoQuery);

        var root = InteropMessage.ParseResponse(InteropActions.CheckStatusInfoQuery, response);

        return root.FindAll("component2")
            .Select(c => c.Child("observationRequest"))
            .Where(r => r is not null)
            .Select(r => ReadStatus(r!))
            .ToList();
    }

    private static CheckStatusInfo ReadStatus(XElement request)
    {
        var performer = request.Child("performer");
        var entity = performer.Child("assignedEntity");
        var org = request.Path("location", "serviceDeliveryLocation", "serviceProviderOrganization");
        var step = request.Path("component1", "processStep", "code");

        return new CheckStatusInfo
        {
            ApplyNo = request.Child("id").ExtensionByRoot(Hl7Oids.ApplyNo),
            StatusCode = request.Child("statusCode").Attr("code"),
            ExamStatusCode = step.Attr("code"),
            ExamStatusName = step.Child("displayName").Attr("value"),
            OperateTime = InteropMessage.ParseTs(performer.Path("time", "low").Attr("value")),
            Operator = new OperatorInfo(
                entity.Child("id").ExtensionByRoot(Hl7Oids.ProviderNo),
                entity.Path("assignedPerson", "name").Find("part").Attr("value")),
            ExecDeptCode = org.Child("id").ExtensionByRoot(Hl7Oids.DeptCode),
            ExecDeptName = org.Child("name").Find("part").Attr("value")
        };
    }
}
