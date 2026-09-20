using System.Xml.Linq;
using ZoeHisConnector.Interop.Models;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 主数据查询：医疗卫生机构（科室）PRPM_IN406010UV01、医护人员 PRPM_IN306010UV01。
/// </summary>
public class DirectoryService : InteropServiceBase
{
    private static XNamespace V3 => Hl7Envelope.V3;

    public DirectoryService(IInteropTransport transport, InteropOptions options)
        : base(transport, options)
    {
    }

    /// <summary>医疗卫生机构（科室）信息查询。</summary>
    public async Task<IReadOnlyList<OrganizationInfo>> QueryOrganizationsAsync(
        OrganizationQuery query,
        CancellationToken cancellationToken = default)
    {
        var payload = new XElement(V3 + "queryByParameterPayload",
            new XElement(V3 + "statusCode", new XAttribute("code", "new")),
            Hl7Parts.QueryValueId("organizationID", (Hl7Oids.DeptCode, query.OrganizationId)),
            Hl7Parts.QueryName("organizationName", query.OrganizationName),
            new XElement(V3 + "status",
                new XElement(V3 + "value", new XAttribute("code", query.Status))));

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            payload);

        var message = Hl7Envelope.Build(Options, "PRPM_IN406010UV01", controlAct);
        var response = await SendAsync(InteropActions.OrganizationInfoQuery, message, cancellationToken)
            .ConfigureAwait(false);

        Hl7Envelope.ParseAck(InteropActions.OrganizationInfoQuery, response)
            .EnsureSuccess(InteropActions.OrganizationInfoQuery);

        var root = InteropMessage.ParseResponse(InteropActions.OrganizationInfoQuery, response);

        return root.FindAll("assignedEntity")
            .Where(e => e.Child("assignedPrincipalOrganization") is not null)
            .Select(ReadOrganization)
            .ToList();
    }

    private static OrganizationInfo ReadOrganization(XElement entity)
    {
        var code = entity.Child("code");
        return new OrganizationInfo
        {
            OrganizationId = entity.Child("id").ExtensionByRoot(Hl7Oids.DeptCode),
            CategoryCode = code.Attr("code"),
            CategoryName = code.Child("displayName").Attr("value"),
            RoleName = entity.Child("name").Find("part").Attr("value"),
            OrganizationName = entity.Path("assignedPrincipalOrganization", "name").Find("part").Attr("value"),
            Address = entity.Child("addr").Find("part").Attr("value"),
            Telecom = entity.Child("telecom").Find("item").Attr("value"),
            StatusCode = entity.Child("statusCode").Attr("code")
        };
    }

    /// <summary>医护人员信息查询。</summary>
    public async Task<IReadOnlyList<ProviderInfo>> QueryProvidersAsync(
        ProviderQuery query,
        CancellationToken cancellationToken = default)
    {
        var payload = new XElement(V3 + "queryByParameterPayload",
            new XElement(V3 + "statusCode", new XAttribute("code", "new")));

        if (!string.IsNullOrWhiteSpace(query.GenderCode))
        {
            payload.Add(new XElement(V3 + "administrativeGender",
                Hl7Envelope.Code("value", query.GenderCode, query.GenderName, Hl7Oids.GenderCodeSystem)));
        }

        var dob = Hl7Parts.QueryRange("dOB", query.EffectiveLow, query.EffectiveHigh);
        if (dob is not null)
            payload.Add(dob);

        var providerId = Hl7Parts.QueryValueId("providerID",
            (Hl7Oids.ProviderNo, query.ProviderId),
            (Hl7Oids.IdCardNo, query.IdCardNo));
        if (providerId is not null)
            payload.Add(providerId);

        var providerName = Hl7Parts.QueryName("providerName", query.ProviderName);
        if (providerName is not null)
            payload.Add(providerName);

        var controlAct = new XElement(V3 + "controlActProcess",
            new XAttribute("classCode", "CACT"),
            new XAttribute("moodCode", "EVN"),
            payload);

        var message = Hl7Envelope.Build(Options, "PRPM_IN306010UV01", controlAct);
        var response = await SendAsync(InteropActions.ProviderInfoQuery, message, cancellationToken)
            .ConfigureAwait(false);

        Hl7Envelope.ParseAck(InteropActions.ProviderInfoQuery, response)
            .EnsureSuccess(InteropActions.ProviderInfoQuery);

        var root = InteropMessage.ParseResponse(InteropActions.ProviderInfoQuery, response);

        return root.FindAll("healthCareProvider").Select(ReadProvider).ToList();
    }

    private static ProviderInfo ReadProvider(XElement provider)
    {
        var title = provider.Child("code");
        var effective = provider.Child("effectiveTime");
        var person = provider.Child("healthCarePrincipalPerson");
        var idCategory = person.Child("idCategory");
        var gender = person.Child("administrativeGenderCode");
        var org = person.Path("asAffiliate", "affiliatedPrincipalOrganization");

        return new ProviderInfo
        {
            ProviderId = provider.Child("id").ExtensionByRoot(Hl7Oids.ProviderNo),
            TitleCode = title.Attr("code"),
            TitleName = title.Child("displayName").Attr("value"),
            Address = provider.Child("addr").Find("part").Attr("value"),
            Telecom = provider.Child("telecom").Find("item").Attr("value"),
            StatusCode = provider.Child("statusCode").Attr("code"),
            EffectiveLow = InteropMessage.ParseTs(effective.Child("low").Attr("value")),
            EffectiveHigh = InteropMessage.ParseTs(effective.Child("high").Attr("value")),
            IdCardNo = person.Child("id").ExtensionByRoot(Hl7Oids.IdCardNo),
            IdTypeCode = idCategory.Attr("code"),
            IdTypeName = idCategory.Child("displayName").Attr("value"),
            Name = person.Child("name").Find("part").Attr("value"),
            GenderCode = gender.Attr("code"),
            GenderName = gender.Child("displayName").Attr("value"),
            Birthday = InteropMessage.ParseTs(person.Child("birthTime").Attr("value")),
            DeptCode = org.Child("id").ExtensionByRoot(Hl7Oids.DeptCode),
            DeptName = org.Child("name").Find("part").Attr("value")
        };
    }
}
