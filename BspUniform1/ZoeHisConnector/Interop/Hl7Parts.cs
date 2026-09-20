using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop;

/// <summary>
/// HL7 v3 报文中反复出现的公共片段：就诊（encounter）、开单者（author）、审核者（verifier）、
/// 执行科室（location）、查询参数项等。各服务共用，避免结构漂移。
/// </summary>
public static class Hl7Parts
{
    private static XNamespace V3 => Hl7Envelope.V3;
    private static XNamespace Xsi => Hl7Envelope.Xsi;

    /// <summary>componentOf1/encounter：就诊 + 患者 + 住院位置 + 诊断。</summary>
    public static XElement Encounter(PatientInfo patient, DiagnosisInfo? diagnosis = null)
    {
        var encounter = new XElement(V3 + "encounter",
            new XAttribute("classCode", "ENC"),
            new XAttribute("moodCode", "EVN"),
            new XElement(V3 + "id",
                Hl7Envelope.Item(Hl7Oids.EncounterTimes, patient.EncounterTimes),
                Hl7Envelope.Item(Hl7Oids.EncounterNo, patient.EncounterNo)),
            Hl7Envelope.Code("code", patient.VisitTypeCode, patient.VisitTypeName, Hl7Oids.PatientTypeCodeSystem),
            new XElement(V3 + "statusCode"),
            new XElement(V3 + "subject",
                new XAttribute("typeCode", "SBJ"),
                Patient(patient)),
            InpatientLocation(patient));

        if (diagnosis is not null)
            encounter.Add(Diagnosis(diagnosis));

        return new XElement(V3 + "componentOf1",
            new XAttribute("contextConductionInd", "false"),
            new XAttribute(Xsi + "nil", "false"),
            new XAttribute("typeCode", "COMP"),
            encounter);
    }

    private static XElement Patient(PatientInfo patient) =>
        new(V3 + "patient",
            new XAttribute("classCode", "PAT"),
            new XElement(V3 + "id",
                Hl7Envelope.Item(Hl7Oids.DomainId, patient.DomainId),
                Hl7Envelope.Item(Hl7Oids.PatientId, patient.PatientId),
                Hl7Envelope.Item(Hl7Oids.OutpatientNo, patient.OutpatientNo),
                Hl7Envelope.Item(Hl7Oids.InpatientNo, patient.InpatientNo)),
            new XElement(V3 + "patientPerson",
                new XAttribute("classCode", "PSN"),
                new XElement(V3 + "id",
                    Hl7Envelope.Item(Hl7Oids.IdCardNo, patient.IdCardNo),
                    Hl7Envelope.Item(Hl7Oids.InsuranceCardNo, patient.InsuranceCardNo)),
                Hl7Envelope.Name(patient.Name, "DSET_EN"),
                new XElement(V3 + "telecom",
                    new XAttribute(Xsi + "type", "BAG_TEL"),
                    new XElement(V3 + "item", new XAttribute("value", patient.Phone))),
                new XElement(V3 + "administrativeGenderCode",
                    new XAttribute("code", patient.GenderCode),
                    new XAttribute("codeSystem", Hl7Oids.GenderCodeSystem)),
                new XElement(V3 + "birthTime",
                    new XAttribute("value", InteropMessage.Date(patient.Birthday) ?? string.Empty),
                    new XElement(V3 + "originalText", new XAttribute("value", patient.Age))),
                new XElement(V3 + "addr",
                    new XAttribute(Xsi + "type", "BAG_AD"),
                    new XElement(V3 + "item",
                        new XAttribute("use", "H"),
                        new XElement(V3 + "part",
                            new XAttribute("type", "AL"),
                            new XAttribute("value", patient.Address))))));

    /// <summary>住院位置：病床 → 病房 → 科室 → 病区。</summary>
    private static XElement InpatientLocation(PatientInfo patient) =>
        new(V3 + "location",
            new XAttribute("typeCode", "LOC"),
            new XElement(V3 + "time"),
            new XElement(V3 + "serviceDeliveryLocation",
                new XAttribute("classCode", "SDLOC"),
                new XElement(V3 + "location",
                    new XAttribute("classCode", "PLC"),
                    new XAttribute("determinerCode", "INSTANCE"),
                    new XElement(V3 + "id",
                        new XElement(V3 + "item", new XAttribute("extension", patient.BedId))),
                    IdeName(patient.BedNo),
                    new XElement(V3 + "asLocatedEntityPartOf",
                        new XAttribute("classCode", "LOCE"),
                        new XElement(V3 + "location",
                            new XAttribute("classCode", "PLC"),
                            new XAttribute("determinerCode", "INSTANCE"),
                            new XElement(V3 + "id",
                                new XElement(V3 + "item", new XAttribute("extension", patient.RoomId))),
                            IdeName(patient.RoomNo)))),
                new XElement(V3 + "serviceProviderOrganization",
                    new XAttribute("classCode", "ORG"),
                    new XAttribute("determinerCode", "INSTANCE"),
                    new XElement(V3 + "id",
                        new XElement(V3 + "item", new XAttribute("extension", patient.DeptId))),
                    IdeName(patient.DeptName),
                    new XElement(V3 + "asOrganizationPartOf",
                        new XAttribute("classCode", "PART"),
                        new XElement(V3 + "wholeOrganization",
                            new XAttribute("classCode", "ORG"),
                            new XAttribute("determinerCode", "INSTANCE"),
                            new XElement(V3 + "id",
                                new XElement(V3 + "item", new XAttribute("extension", patient.WardId))),
                            IdeName(patient.WardName))))));

    private static XElement IdeName(string? value) =>
        new(V3 + "name",
            new XAttribute(Xsi + "type", "BAG_EN"),
            new XElement(V3 + "item",
                new XAttribute("use", "IDE"),
                new XElement(V3 + "part", new XAttribute("value", value ?? string.Empty))));

    /// <summary>诊断（检查申请原因）。</summary>
    private static XElement Diagnosis(DiagnosisInfo diagnosis) =>
        new(V3 + "pertinentInformation1",
            new XAttribute("typeCode", "PERT"),
            new XAttribute(Xsi + "nil", "false"),
            new XElement(V3 + "observationDx",
                new XAttribute("classCode", "OBS"),
                new XAttribute("moodCode", "EVN"),
                Hl7Envelope.Code("code", diagnosis.CategoryCode, diagnosis.CategoryName, Hl7Oids.DiagnosisCategory),
                new XElement(V3 + "statusCode", new XAttribute("code", "active")),
                new XElement(V3 + "effectiveTime",
                    new XElement(V3 + "any",
                        new XAttribute("value", InteropMessage.Ts(diagnosis.DiagnoseTime) ?? string.Empty))),
                new XElement(V3 + "value",
                    new XAttribute("code", diagnosis.DiseaseCode),
                    new XAttribute("codeSystem", Hl7Oids.DiseaseCodeSystem),
                    new XElement(V3 + "displayName", new XAttribute("value", diagnosis.DiseaseName)),
                    new XElement(V3 + "originalText", new XAttribute("value", diagnosis.Reason)))));

    /// <summary>开单医生 / 送检医生（author）。</summary>
    public static XElement Author(OperatorInfo author, DateTime? time, string? deptCode, string? deptName)
    {
        var assignedEntity = new XElement(V3 + "assignedEntity",
            new XAttribute("classCode", "ASSIGNED"),
            Hl7Envelope.Id(Hl7Oids.ProviderNo, author.Code),
            new XElement(V3 + "assignedPerson",
                new XAttribute("determinerCode", "INSTANCE"),
                new XAttribute("classCode", "PSN"),
                Hl7Envelope.Name(author.Name)));

        if (!string.IsNullOrWhiteSpace(deptCode) || !string.IsNullOrWhiteSpace(deptName))
        {
            assignedEntity.Add(new XElement(V3 + "representedOrganization",
                new XAttribute("determinerCode", "INSTANCE"),
                new XAttribute("classCode", "ORG"),
                Hl7Envelope.Id(Hl7Oids.DeptCode, deptCode),
                Hl7Envelope.Name(deptName)));
        }

        return new XElement(V3 + "author",
            new XAttribute("typeCode", "AUT"),
            new XElement(V3 + "time", new XAttribute("value", InteropMessage.Ts(time) ?? string.Empty)),
            new XElement(V3 + "signatureText", new XAttribute("value", author.Name)),
            assignedEntity);
    }

    /// <summary>审核者（verifier）。</summary>
    public static XElement Verifier(OperatorInfo verifier, DateTime? time) =>
        new(V3 + "verifier",
            new XAttribute("typeCode", "VRF"),
            new XElement(V3 + "time", new XAttribute("value", InteropMessage.Ts(time) ?? string.Empty)),
            new XElement(V3 + "assignedEntity",
                new XAttribute("classCode", "ASSIGNED"),
                Hl7Envelope.Id(Hl7Oids.ProviderNo, verifier.Code),
                new XElement(V3 + "assignedPerson",
                    new XAttribute("determinerCode", "INSTANCE"),
                    new XAttribute("classCode", "PSN"),
                    Hl7Envelope.Name(verifier.Name, "DSET_EN"))));

    /// <summary>执行科室（location/serviceDeliveryLocation）。</summary>
    public static XElement ExecLocation(string? deptCode, string? deptName, DateTime? time) =>
        new(V3 + "location",
            new XAttribute("typeCode", "LOC"),
            new XElement(V3 + "time",
                new XElement(V3 + "any", new XAttribute("value", InteropMessage.Ts(time) ?? string.Empty))),
            new XElement(V3 + "serviceDeliveryLocation",
                new XAttribute("classCode", "SDLOC"),
                new XElement(V3 + "serviceProviderOrganization",
                    new XAttribute("determinerCode", "INSTANCE"),
                    new XAttribute("classCode", "ORG"),
                    Hl7Envelope.Id(Hl7Oids.DeptCode, deptCode),
                    Hl7Envelope.Name(deptName, "DSET_EN"))));

    /// <summary>pertinentInformation/organizer 中的一条 observation（病史、主诉、体检…）。</summary>
    public static XElement? ClinicalNote(string code, string label, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return new XElement(V3 + "component",
            new XAttribute("typeCode", "COMP"),
            new XElement(V3 + "observation",
                new XAttribute("classCode", "OBS"),
                new XAttribute("moodCode", "EVN"),
                new XElement(V3 + "code",
                    new XAttribute("code", code),
                    new XElement(V3 + "originalText", new XAttribute("value", label))),
                new XElement(V3 + "value",
                    new XAttribute(Xsi + "type", "ST"),
                    new XAttribute("value", value))));
    }

    /// <summary>申请注意事项（subjectOf6/annotation）。</summary>
    public static XElement Annotation(string? text) =>
        new(V3 + "subjectOf6",
            new XAttribute("contextConductionInd", "false"),
            new XElement(V3 + "seperatableInd", new XAttribute("value", "false")),
            new XElement(V3 + "annotation",
                new XElement(V3 + "text", new XAttribute("value", text ?? string.Empty)),
                new XElement(V3 + "statusCode", new XAttribute("code", "completed")),
                new XElement(V3 + "author",
                    new XElement(V3 + "assignedEntity", new XAttribute("classCode", "ASSIGNED")))));

    /// <summary>
    /// 查询报文（QUMT_IN020030UV01）的条件项：&lt;actId&gt;&lt;value&gt;&lt;item root=".." extension=".."/&gt;…
    /// 一个条件项下可挂多个 OID。全部为空时返回 null，避免发出无意义的空条件。
    /// </summary>
    public static XElement? QueryIdSet(string itemName, params (string Oid, string? Value)[] ids)
    {
        var items = ids
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => Hl7Envelope.Item(x.Oid, x.Value))
            .ToList();

        return items.Count == 0
            ? null
            : new XElement(V3 + itemName, new XElement(V3 + "value", items));
    }

    /// <summary>
    /// 机构 / 人员查询报文的条件项：&lt;organizationID&gt;&lt;value root=".." extension=".."/&gt;…
    /// 这里 root/extension 直接挂在 value 上，与检查类查询的写法不同。
    /// </summary>
    public static XElement? QueryValueId(string itemName, params (string Oid, string? Value)[] ids)
    {
        var values = ids
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => new XElement(V3 + "value",
                new XAttribute("root", x.Oid),
                new XAttribute("extension", x.Value!)))
            .ToList();

        return values.Count == 0 ? null : new XElement(V3 + itemName, values);
    }

    /// <summary>名称类查询条件：&lt;organizationName&gt;&lt;value&gt;&lt;part value=".."/&gt;…</summary>
    public static XElement? QueryName(string itemName, string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : new XElement(V3 + itemName,
                new XElement(V3 + "value",
                    new XElement(V3 + "part", new XAttribute("value", value))));

    /// <summary>查询报文中的时间区间条件。</summary>
    public static XElement? QueryRange(string itemName, DateTime? low, DateTime? high)
    {
        if (low is null && high is null)
            return null;

        var value = new XElement(V3 + "value");
        if (low.HasValue)
            value.Add(new XElement(V3 + "low", new XAttribute("value", InteropMessage.Ts(low.Value))));
        if (high.HasValue)
            value.Add(new XElement(V3 + "high", new XAttribute("value", InteropMessage.Ts(high.Value))));

        return new XElement(V3 + itemName, value);
    }
}
