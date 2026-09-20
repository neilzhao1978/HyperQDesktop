using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 检查预约状态服务：新增 PRSC_IN010101UV01、更新 PRSC_IN010201UV01、查询 QUMT_IN020030UV01。
/// </summary>
public class AppointmentService : InteropServiceBase
{
    private static XNamespace V3 => Hl7Envelope.V3;
    private static XNamespace Xsi => Hl7Envelope.Xsi;

    public AppointmentService(IInteropTransport transport, InteropOptions options)
        : base(transport, options)
    {
    }

    /// <summary>检查预约状态信息新增。</summary>
    public Task<AckResult> AddAsync(AppointStatusInfo appointment, CancellationToken cancellationToken = default) =>
        SendAppointmentAsync(InteropActions.CheckAppointStatusInfoAdd, "PRSC_IN010101UV01", appointment, cancellationToken);

    /// <summary>检查预约状态信息更新。</summary>
    public Task<AckResult> UpdateAsync(AppointStatusInfo appointment, CancellationToken cancellationToken = default) =>
        SendAppointmentAsync(InteropActions.CheckAppointStatusInfoUpdate, "PRSC_IN010201UV01", appointment, cancellationToken);

    private Task<AckResult> SendAppointmentAsync(
        string action,
        string messageName,
        AppointStatusInfo appointment,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(appointment.AppointNo))
            throw new InteropException(action, "预约单流水号（appointNo）为必填项。");

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            new XElement(V3 + "subject",
                new XAttribute("typeCode", "SUBJ"),
                BuildAppointment(appointment)));

        return SendHl7Async(action, Hl7Envelope.Build(Options, messageName, controlAct), cancellationToken);
    }

    private static XElement BuildAppointment(AppointStatusInfo appointment)
    {
        var patient = appointment.Patient;

        var element = new XElement(V3 + "actAppointment",
            new XAttribute("classCode", "ACT"),
            new XAttribute("moodCode", "APT"),
            new XAttribute(Xsi + "nil", "false"),
            new XElement(V3 + "id", new XAttribute("extension", appointment.AppointNo)),
            Hl7Envelope.Code("code", appointment.VisitTypeCode, appointment.VisitTypeName,
                Hl7Oids.PatientTypeCodeSystem),
            new XElement(V3 + "effectiveTime",
                new XAttribute(Xsi + "type", "IVL_TS"),
                new XElement(V3 + "any",
                    new XAttribute("value", InteropMessage.Ts(appointment.AppointTime) ?? string.Empty))),
            new XElement(V3 + "subject",
                new XAttribute("typeCode", "SBJ"),
                new XElement(V3 + "patient",
                    new XAttribute("classCode", "PAT"),
                    new XElement(V3 + "id",
                        Hl7Envelope.Item(Hl7Oids.DomainId, patient.DomainId),
                        Hl7Envelope.Item(Hl7Oids.PatientId, patient.PatientId),
                        Hl7Envelope.Item(Hl7Oids.OutpatientNo, patient.OutpatientNo),
                        Hl7Envelope.Item(Hl7Oids.InpatientNo, patient.InpatientNo),
                        Hl7Envelope.Item(Hl7Oids.EncounterTimes, patient.EncounterTimes),
                        Hl7Envelope.Item(Hl7Oids.EncounterNo, patient.EncounterNo),
                        Hl7Envelope.Item(Hl7Oids.AppointSortNo, appointment.SortNo)),
                    new XElement(V3 + "patientPerson", Hl7Envelope.Name(patient.Name, "LIST_EN")),
                    new XElement(V3 + "providerOrganization",
                        new XAttribute("classCode", "ORG"),
                        new XAttribute("determinerCode", "INSTANCE"),
                        Hl7Envelope.Id(Hl7Oids.DeptCode, appointment.PatientDeptCode),
                        Hl7Envelope.Name(appointment.PatientDeptName),
                        new XElement(V3 + "contactParty", new XAttribute("classCode", "CON"))))),
            new XElement(V3 + "reusableDevice",
                new XAttribute("typeCode", "RDV"),
                new XAttribute(Xsi + "nil", "false"),
                new XElement(V3 + "manufacturedDevice",
                    new XAttribute("classCode", "MANU"),
                    new XElement(V3 + "manufacturedDevice",
                        new XAttribute("classCode", "DEV"),
                        new XAttribute("determinerCode", "INSTANCE"),
                        new XElement(V3 + "id", new XAttribute("extension", appointment.DeviceCode)),
                        Hl7Envelope.Name(appointment.DeviceName)))),
            new XElement(V3 + "performer",
                new XAttribute("typeCode", "PRF"),
                new XAttribute(Xsi + "nil", "false"),
                new XElement(V3 + "assignedPerson",
                    new XAttribute("classCode", "ASSIGNED"),
                    Hl7Envelope.Id(Hl7Oids.ProviderNo, appointment.Appointer.Code),
                    new XElement(V3 + "assignedPerson",
                        new XAttribute("determinerCode", "INSTANCE"),
                        new XAttribute("classCode", "PSN"),
                        Hl7Envelope.Name(appointment.Appointer.Name)))),
            new XElement(V3 + "location",
                new XAttribute("typeCode", "LOC"),
                new XAttribute(Xsi + "nil", "false"),
                new XElement(V3 + "serviceDeliveryLocation",
                    new XAttribute("classCode", "SDLOC"),
                    Hl7Envelope.Id(Hl7Oids.DeptCode, appointment.ExecDeptCode),
                    // 说明书把执行科室名称放在 addr 里，照样送。
                    new XElement(V3 + "addr",
                        new XAttribute(Xsi + "type", "BAG_AD"),
                        new XElement(V3 + "item",
                            new XElement(V3 + "part",
                                new XAttribute("value", appointment.ExecDeptName)))))));

        if (!string.IsNullOrWhiteSpace(appointment.ApplyNo))
            element.Add(ReferencedOrder(Hl7Oids.ApplyNo, appointment.ApplyNo));

        if (!string.IsNullOrWhiteSpace(appointment.OrderId))
            element.Add(ReferencedOrder(Hl7Oids.OrderId, appointment.OrderId));

        return element;
    }

    private static XElement ReferencedOrder(string oid, string extension) =>
        new(V3 + "referencedOrder",
            new XAttribute("typeCode", "OREF"),
            new XElement(V3 + "actOrder",
                new XAttribute("classCode", "ACT"),
                new XAttribute("moodCode", "RQO"),
                new XElement(V3 + "id",
                    new XAttribute("root", oid),
                    new XAttribute("extension", extension))));

    /// <summary>检查预约状态信息查询。</summary>
    public async Task<IReadOnlyList<AppointStatusInfo>> QueryAsync(
        CheckStatusQuery query,
        CancellationToken cancellationToken = default)
    {
        var payload = new XElement(V3 + "queryByParameterPayload",
            new XElement(V3 + "statusCode", new XAttribute("code", "new")));

        if (!string.IsNullOrWhiteSpace(query.ApplyNo))
        {
            // 这里的 actId 指预约号，说明书示例未带 root。
            payload.Add(new XElement(V3 + "actId",
                new XElement(V3 + "value",
                    new XElement(V3 + "item", new XAttribute("extension", query.ApplyNo))),
                new XElement(V3 + "semanticsText", new XAttribute("value", "Act.ID"))));
        }

        var range = Hl7Parts.QueryRange("effectiveTime", query.EffectiveLow, query.EffectiveHigh);
        if (range is not null)
            payload.Add(range);

        var patientId = Hl7Parts.QueryIdSet("patientId", (Hl7Oids.PatientId, query.PatientId));
        if (patientId is not null)
            payload.Add(patientId);

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            new XElement(V3 + "queryByParameter",
                new XElement(V3 + "statusCode", new XAttribute("code", "new")),
                payload));

        var message = Hl7Envelope.Build(Options, "QUMT_IN020030UV01", controlAct);
        var response = await SendAsync(InteropActions.CheckAppointStatusInfoQuery, message, cancellationToken)
            .ConfigureAwait(false);

        Hl7Envelope.ParseAck(InteropActions.CheckAppointStatusInfoQuery, response)
            .EnsureSuccess(InteropActions.CheckAppointStatusInfoQuery);

        var root = InteropMessage.ParseResponse(InteropActions.CheckAppointStatusInfoQuery, response);

        return root.FindAll("actAppointment").Select(ReadAppointment).ToList();
    }

    private static AppointStatusInfo ReadAppointment(XElement element)
    {
        var visitType = element.Child("code");
        var patient = element.Path("subject", "patient");
        var ids = patient.Child("id");
        var patientOrg = patient.Child("providerOrganization");
        var device = element.Path("reusableDevice", "manufacturedDevice", "manufacturedDevice");
        var performer = element.Path("performer", "assignedPerson");
        var execLocation = element.Path("location", "serviceDeliveryLocation");

        var orders = element.Children("referencedOrder")
            .Select(o => o.Path("actOrder", "id"))
            .Where(id => id is not null)
            .ToList();

        return new AppointStatusInfo
        {
            AppointNo = element.Child("id").Attr("extension"),
            VisitTypeCode = visitType.Attr("code"),
            VisitTypeName = visitType.Child("displayName").Attr("value"),
            AppointTime = InteropMessage.ParseTs(element.Path("effectiveTime", "any").Attr("value")),
            SortNo = ids.ExtensionByRoot(Hl7Oids.AppointSortNo),
            Patient = new PatientInfo
            {
                DomainId = ids.ExtensionByRoot(Hl7Oids.DomainId),
                PatientId = ids.ExtensionByRoot(Hl7Oids.PatientId),
                OutpatientNo = ids.ExtensionByRoot(Hl7Oids.OutpatientNo),
                InpatientNo = ids.ExtensionByRoot(Hl7Oids.InpatientNo),
                EncounterTimes = ids.ExtensionByRoot(Hl7Oids.EncounterTimes),
                EncounterNo = ids.ExtensionByRoot(Hl7Oids.EncounterNo),
                Name = patient.Path("patientPerson", "name").Find("part").Attr("value")
            },
            PatientDeptCode = patientOrg.Child("id").ExtensionByRoot(Hl7Oids.DeptCode),
            PatientDeptName = patientOrg.Child("name").Find("part").Attr("value"),
            DeviceCode = device.Child("id").Attr("extension"),
            DeviceName = device.Child("name").Find("part").Attr("value"),
            Appointer = new OperatorInfo(
                performer.Child("id").ExtensionByRoot(Hl7Oids.ProviderNo),
                performer.Path("assignedPerson", "name").Find("part").Attr("value")),
            ExecDeptCode = execLocation.Child("id").ExtensionByRoot(Hl7Oids.DeptCode),
            ExecDeptName = execLocation.Child("addr").Find("part").Attr("value"),
            ApplyNo = orders.FirstOrDefault(id => id.Attr("root") == Hl7Oids.ApplyNo).Attr("extension"),
            OrderId = orders.FirstOrDefault(id => id.Attr("root") == Hl7Oids.OrderId).Attr("extension")
        };
    }
}
