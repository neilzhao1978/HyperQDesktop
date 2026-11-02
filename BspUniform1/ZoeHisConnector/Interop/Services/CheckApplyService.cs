using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 检查申请信息服务：新增 POOR_IN200901UV、更新 POOR_IN200902UV、查询 QUMT_IN020030UV01。
/// </summary>
public class CheckApplyService : InteropServiceBase
{
    private static XNamespace V3 => Hl7Envelope.V3;
    private static XNamespace Xsi => Hl7Envelope.Xsi;

    public CheckApplyService(IInteropTransport transport, InteropOptions options)
        : base(transport, options)
    {
    }

    /// <summary>检查申请信息新增。</summary>
    public Task<AckResult> AddAsync(CheckApply apply, CancellationToken cancellationToken = default) =>
        SendApplyAsync(InteropActions.CheckAppInfoAdd, "POOR_IN200901UV", apply, cancellationToken);

    /// <summary>检查申请信息更新。</summary>
    public Task<AckResult> UpdateAsync(CheckApply apply, CancellationToken cancellationToken = default) =>
        SendApplyAsync(InteropActions.CheckAppInfoUpdate, "POOR_IN200902UV", apply, cancellationToken);

    private Task<AckResult> SendApplyAsync(
        string action,
        string messageName,
        CheckApply apply,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(apply.ApplyNo))
            throw new InteropException(action, "检查申请单编号（applyNo）为必填项。");

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            new XElement(V3 + "subject",
                new XAttribute("typeCode", "SUBJ"),
                BuildObservationRequest(apply)));

        return SendHl7Async(action, Hl7Envelope.Build(Options, messageName, controlAct), cancellationToken);
    }

    private static XElement BuildObservationRequest(CheckApply apply)
    {
        var request = new XElement(V3 + "observationRequest",
            new XAttribute("classCode", "OBS"),
            new XAttribute("moodCode", "RQO"),
            Hl7Envelope.Id(Hl7Oids.ApplyNo, apply.ApplyNo),
            new XElement(V3 + "charges",
                new XElement(V3 + "item", new XAttribute("value", apply.Charges))),
            new XElement(V3 + "code"),
            new XElement(V3 + "text", new XAttribute("value", apply.Text)),
            new XElement(V3 + "statusCode"),
            new XElement(V3 + "effectiveTime",
                new XAttribute(Xsi + "type", "IVL_TS"),
                new XElement(V3 + "low",
                    new XAttribute("value", InteropMessage.Ts(apply.EffectiveLow) ?? string.Empty)),
                new XElement(V3 + "high",
                    new XAttribute("value", InteropMessage.Ts(apply.EffectiveHigh) ?? string.Empty))),
            Hl7Envelope.Code("priorityCode", apply.PriorityCode, apply.PriorityName),
            Hl7Parts.Author(apply.Author, apply.OrderTime, apply.ApplyDeptCode, apply.ApplyDeptName));

        if (apply.Verifier is not null)
            request.Add(Hl7Parts.Verifier(apply.Verifier, apply.VerifyTime));

        foreach (var item in apply.Items)
            request.Add(BuildItem(item));

        request.Add(Hl7Parts.Annotation(apply.Annotation));

        var notes = new[]
        {
            Hl7Parts.ClinicalNote("16", "病史摘要", apply.MedicalHistory),
            Hl7Parts.ClinicalNote("25", "主诉信息", apply.ChiefComplaint),
            Hl7Parts.ClinicalNote("26", "体格检查", apply.PhysicalExam),
            Hl7Parts.ClinicalNote("27", "临床印象", apply.ClinicalImpression),
            Hl7Parts.ClinicalNote("05", "注意事项", apply.Notice)
        }.Where(x => x is not null).ToList();

        if (notes.Count > 0)
        {
            request.Add(new XElement(V3 + "pertinentInformation",
                new XAttribute("typeCode", "SUBJ"),
                new XAttribute("contextConductionInd", "true"),
                new XElement(V3 + "organizer",
                    new XAttribute("classCode", "CONTAINER"),
                    new XAttribute("moodCode", "EVN"),
                    notes)));
        }

        request.Add(Hl7Parts.Encounter(apply.Patient, apply.Diagnosis));
        return request;
    }

    private static XElement BuildItem(CheckApplyItem item) =>
        new(V3 + "component2",
            new XElement(V3 + "observationRequest",
                new XAttribute("classCode", "OBS"),
                new XAttribute("moodCode", "RQO"),
                Hl7Envelope.Id(Hl7Oids.OrderId, item.OrderId),
                Hl7Envelope.Code("code", item.ItemCode, item.ItemName),
                new XElement(V3 + "statusCode"),
                new XElement(V3 + "methodCode",
                    Hl7Envelope.Code("item", item.MethodCode, item.MethodName, Hl7Oids.ExamMethodCodeSystem),
                    Hl7Envelope.Code("item", item.ExamTypeCode, item.ExamTypeName)),
                new XElement(V3 + "targetSiteCode",
                    Hl7Envelope.Code("item", item.BodyPartCode, item.BodyPartName)),
                Hl7Parts.ExecLocation(item.ExecDeptCode, item.ExecDeptName, item.ExecTime)));

    /// <summary>检查申请信息查询，返回符合条件的申请单列表。</summary>
    public async Task<IReadOnlyList<CheckApply>> QueryAsync(
        CheckApplyQuery query,
        CancellationToken cancellationToken = default)
    {
        var payload = new XElement(V3 + "queryByParameterPayload",
            new XElement(V3 + "statusCode", new XAttribute("code", "new")),
            Hl7Parts.QueryIdSet("actId",
                (Hl7Oids.ApplyNo, query.ApplyNo),
                (Hl7Oids.InpatientNo, query.InpatientNo),
                (Hl7Oids.OutpatientNo, query.OutpatientNo)),
            Hl7Parts.QueryIdSet("authorId", (Hl7Oids.ProviderNo, query.AuthorId)),
            Hl7Parts.QueryRange("effectiveTime", query.EffectiveLow, query.EffectiveHigh),
            Hl7Parts.QueryIdSet("patientId",
                (Hl7Oids.IdCardNo, query.IdCardNo),
                (Hl7Oids.InsuranceCardNo, query.InsuranceCardNo),
                (Hl7Oids.PatientId, query.PatientId)));

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            new XElement(V3 + "queryByParameter",
                new XElement(V3 + "statusCode", new XAttribute("code", "new")),
                payload));

        var message = Hl7Envelope.Build(Options, "QUMT_IN020030UV01", controlAct);
        var response = await SendAsync(InteropActions.CheckAppInfoQuery, message, cancellationToken)
            .ConfigureAwait(false);

        Hl7Envelope.ParseAck(InteropActions.CheckAppInfoQuery, response)
            .EnsureSuccess(InteropActions.CheckAppInfoQuery);

        var root = InteropMessage.ParseResponse(InteropActions.CheckAppInfoQuery, response);

        return root.Child("controlActProcess")
            .Children("subject")
            .Select(s => s.Child("observationRequest"))
            .Where(r => r is not null)
            .Select(r => ReadApply(r!))
            .ToList();
    }

    private static CheckApply ReadApply(XElement request)
    {
        var author = request.Child("author");
        var authorEntity = author.Child("assignedEntity");
        var authorOrg = authorEntity.Child("representedOrganization");
        var verifier = request.Child("verifier");
        var effective = request.Child("effectiveTime");
        var priority = request.Child("priorityCode");

        var apply = new CheckApply
        {
            ApplyNo = request.Child("id").ExtensionByRoot(Hl7Oids.ApplyNo),
            Charges = request.Child("charges").Find("item").Attr("value"),
            Text = request.Child("text").Attr("value"),
            EffectiveLow = InteropMessage.ParseTs(effective.Child("low").Attr("value")),
            EffectiveHigh = InteropMessage.ParseTs(effective.Child("high").Attr("value")),
            PriorityCode = priority.Attr("code"),
            PriorityName = priority.Child("displayName").Attr("value"),
            OrderTime = InteropMessage.ParseTs(author.Child("time").Attr("value")),
            Author = new OperatorInfo(
                authorEntity.Child("id").ExtensionByRoot(Hl7Oids.ProviderNo),
                authorEntity.Path("assignedPerson", "name").Find("part").Attr("value")),
            ApplyDeptCode = authorOrg.Child("id").ExtensionByRoot(Hl7Oids.DeptCode),
            ApplyDeptName = authorOrg.Child("name").Find("part").Attr("value"),
            Annotation = request.Path("subjectOf6", "annotation", "text").Attr("value")
        };

        if (verifier is not null)
        {
            var verifierEntity = verifier.Child("assignedEntity");
            apply.Verifier = new OperatorInfo(
                verifierEntity.Child("id").ExtensionByRoot(Hl7Oids.ProviderNo),
                verifierEntity.Path("assignedPerson", "name").Find("part").Attr("value"));
            apply.VerifyTime = InteropMessage.ParseTs(verifier.Child("time").Attr("value"));
        }

        foreach (var component in request.Children("component2"))
        {
            var item = component.Child("observationRequest");
            if (item is null)
                continue;

            var code = item.Child("code");
            var methods = item.Child("methodCode").Children("item").ToList();
            var method = methods.ElementAtOrDefault(0);
            var examType = methods.ElementAtOrDefault(1);
            var site = item.Path("targetSiteCode", "item");
            var location = item.Child("location");
            var org = location.Path("serviceDeliveryLocation", "serviceProviderOrganization");

            apply.Items.Add(new CheckApplyItem
            {
                OrderId = item.Child("id").ExtensionByRoot(Hl7Oids.OrderId),
                ItemCode = code.Attr("code"),
                ItemName = code.Child("displayName").Attr("value"),
                MethodCode = method.Attr("code"),
                MethodName = method.Child("displayName").Attr("value"),
                ExamTypeCode = examType.Attr("code"),
                ExamTypeName = examType.Child("displayName").Attr("value"),
                BodyPartCode = site.Attr("code"),
                BodyPartName = site.Child("displayName").Attr("value"),
                ExecDeptCode = org.Child("id").ExtensionByRoot(Hl7Oids.DeptCode),
                ExecDeptName = org.Child("name").Find("part").Attr("value"),
                ExecTime = InteropMessage.ParseTs(location.Path("time", "any").Attr("value"))
            });
        }

        foreach (var observation in request.Path("pertinentInformation", "organizer")
                     .Children("component")
                     .Select(c => c.Child("observation"))
                     .Where(o => o is not null))
        {
            var code = observation!.Child("code").Attr("code");
            var value = observation.Child("value").Attr("value");
            switch (code)
            {
                case "16": apply.MedicalHistory = value; break;
                case "25": apply.ChiefComplaint = value; break;
                case "26": apply.PhysicalExam = value; break;
                case "27": apply.ClinicalImpression = value; break;
                case "05": apply.Notice = value; break;
            }
        }

        var encounter = request.Path("componentOf1", "encounter");
        if (encounter is not null)
        {
            apply.Patient = ReadPatient(encounter);
            apply.Diagnosis = ReadDiagnosis(encounter);
        }

        return apply;
    }

    internal static PatientInfo ReadPatient(XElement encounter)
    {
        var visitType = encounter.Child("code");
        var patient = encounter.Path("subject", "patient");
        var ids = patient.Child("id");
        var person = patient.Child("patientPerson");
        var personIds = person.Child("id");
        var encounterIds = encounter.Child("id");
        var birth = person.Child("birthTime");

        var bed = encounter.Path("location", "serviceDeliveryLocation", "location");
        var room = bed.Path("asLocatedEntityPartOf", "location");
        var dept = encounter.Path("location", "serviceDeliveryLocation", "serviceProviderOrganization");
        var ward = dept.Path("asOrganizationPartOf", "wholeOrganization");

        return new PatientInfo
        {
            EncounterTimes = encounterIds.ExtensionByRoot(Hl7Oids.EncounterTimes),
            EncounterNo = encounterIds.ExtensionByRoot(Hl7Oids.EncounterNo),
            VisitTypeCode = visitType.Attr("code"),
            VisitTypeName = visitType.Child("displayName").Attr("value"),
            DomainId = ids.ExtensionByRoot(Hl7Oids.DomainId),
            PatientId = ids.ExtensionByRoot(Hl7Oids.PatientId),
            OutpatientNo = ids.ExtensionByRoot(Hl7Oids.OutpatientNo),
            InpatientNo = ids.ExtensionByRoot(Hl7Oids.InpatientNo),
            IdCardNo = personIds.ExtensionByRoot(Hl7Oids.IdCardNo),
            InsuranceCardNo = personIds.ExtensionByRoot(Hl7Oids.InsuranceCardNo),
            Name = person.Child("name").Find("part").Attr("value"),
            Phone = person.Child("telecom").Find("item").Attr("value"),
            GenderCode = person.Child("administrativeGenderCode").Attr("code"),
            Birthday = InteropMessage.ParseTs(birth.Attr("value")),
            Age = birth.Child("originalText").Attr("value"),
            Address = person.Child("addr").Find("part").Attr("value"),
            BedId = bed.Path("id", "item").Attr("extension"),
            BedNo = bed.Child("name").Find("part").Attr("value"),
            RoomId = room.Path("id", "item").Attr("extension"),
            RoomNo = room.Child("name").Find("part").Attr("value"),
            DeptId = dept.Path("id", "item").Attr("extension"),
            DeptName = dept.Child("name").Find("part").Attr("value"),
            WardId = ward.Path("id", "item").Attr("extension"),
            WardName = ward.Child("name").Find("part").Attr("value")
        };
    }

    private static DiagnosisInfo? ReadDiagnosis(XElement encounter)
    {
        var dx = encounter.Path("pertinentInformation1", "observationDx");
        if (dx is null)
            return null;

        var category = dx.Child("code");
        var value = dx.Child("value");

        return new DiagnosisInfo
        {
            CategoryCode = category.Attr("code"),
            CategoryName = category.Child("displayName").Attr("value"),
            DiagnoseTime = InteropMessage.ParseTs(dx.Path("effectiveTime", "any").Attr("value")),
            DiseaseCode = value.Attr("code"),
            DiseaseName = value.Child("displayName").Attr("value"),
            Reason = value.Child("originalText").Attr("value")
        };
    }
}
