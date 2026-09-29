using System.Xml.Linq;

namespace ZoeHisConnector.Interop;

/// <summary>
/// HL7 v3 报文的公共信封：id / creationTime / interactionId / processingCode /
/// processingModeCode / acceptAckCode / receiver / sender / controlActProcess。
/// 见说明书 v2.4 第 3 章各服务的 message 示例。
/// </summary>
public static class Hl7Envelope
{
    public static readonly XNamespace V3 = "urn:hl7-org:v3";
    public static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";

    /// <summary>
    /// 构造一条 HL7 v3 消息。
    /// </summary>
    /// <param name="messageName">根元素名，同时作为 interactionId/@extension，如 POOR_IN200901UV。</param>
    /// <param name="controlAct">controlActProcess 的内容。</param>
    public static XDocument Build(
        InteropOptions options,
        string messageName,
        XElement controlAct,
        string? messageId = null,
        DateTime? creationTime = null)
    {
        var root = new XElement(V3 + messageName,
            new XAttribute("ITSVersion", "XML_1.0"),
            new XAttribute(XNamespace.Xmlns + "xsi", Xsi.NamespaceName),
            new XElement(V3 + "id",
                new XAttribute("root", Hl7Oids.MessageId),
                new XAttribute("extension", messageId ?? InteropMessage.NewMessageId())),
            new XElement(V3 + "creationTime",
                new XAttribute("value", InteropMessage.Ts(creationTime ?? DateTime.Now))),
            new XElement(V3 + "interactionId",
                new XAttribute("root", Hl7Oids.InteractionId),
                new XAttribute("extension", messageName)),
            new XElement(V3 + "processingCode", new XAttribute("code", options.ProcessingCode)),
            new XElement(V3 + "processingModeCode"),
            new XElement(V3 + "acceptAckCode", new XAttribute("code", "AL")),
            Device("receiver", "RCV", options.ReceiverId),
            Device("sender", "SND", options.SenderId),
            controlAct);

        return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
    }

    private static XElement Device(string elementName, string typeCode, string deviceId) =>
        new(V3 + elementName,
            new XAttribute("typeCode", typeCode),
            new XElement(V3 + "device",
                new XAttribute("classCode", "DEV"),
                new XAttribute("determinerCode", "INSTANCE"),
                new XElement(V3 + "id",
                    new XElement(V3 + "item",
                        new XAttribute("root", Hl7Oids.DeviceId),
                        new XAttribute("extension", deviceId)))));

    /// <summary>&lt;id&gt;&lt;item root=".." extension=".."/&gt;&lt;/id&gt;</summary>
    public static XElement Id(string root, string? extension) =>
        new(V3 + "id", Item(root, extension));

    /// <summary>&lt;item root=".." extension=".."/&gt;，extension 为空时仍输出（HL7 位置有语义）。</summary>
    public static XElement Item(string root, string? extension) =>
        new(V3 + "item",
            new XAttribute("root", root),
            new XAttribute("extension", extension ?? string.Empty));

    /// <summary>姓名节点：&lt;name xsi:type="BAG_EN"&gt;&lt;item&gt;&lt;part value=".."/&gt;…</summary>
    public static XElement Name(string? value, string xsiType = "BAG_EN") =>
        new(V3 + "name",
            new XAttribute(Xsi + "type", xsiType),
            new XElement(V3 + "item",
                new XElement(V3 + "part", new XAttribute("value", value ?? string.Empty))));

    /// <summary>code 节点，带 displayName。</summary>
    public static XElement Code(string elementName, string? code, string? displayName, string? codeSystem = null)
    {
        var element = new XElement(V3 + elementName, new XAttribute("code", code ?? string.Empty));
        if (!string.IsNullOrWhiteSpace(codeSystem))
            element.Add(new XAttribute("codeSystem", codeSystem));
        if (displayName is not null)
            element.Add(new XElement(V3 + "displayName", new XAttribute("value", displayName)));
        return element;
    }

    /// <summary>机构/科室节点。</summary>
    public static XElement Organization(string elementName, string? code, string? name) =>
        new(V3 + elementName,
            new XAttribute("determinerCode", "INSTANCE"),
            new XAttribute("classCode", "ORG"),
            Id(Hl7Oids.DeptCode, code),
            Name(name));

    /// <summary>
    /// 解析 MCCI_IN000002UV01 应答：acknowledgement/@typeCode 为 AA 表示成功，AE 表示失败。
    /// </summary>
    public static AckResult ParseAck(string action, string responseXml)
    {
        var root = InteropMessage.ParseResponse(action, responseXml);
        var ack = root.Find("acknowledgement");

        if (ack is null)
        {
            // 个别实现对 HL7 请求也返回扁平结果：出现明确失败标记（resultCode!=0、success=false、error 节点）
            // 才算失败，其余仍按成功处理，避免把平台的失败应答当成功写进本地状态。
            var resultCode = root.Text("resultCode");
            var successFlag = root.Text("success");
            var failed = (!string.IsNullOrEmpty(resultCode) && resultCode != "0")
                         || string.Equals(successFlag, "false", StringComparison.OrdinalIgnoreCase)
                         || root.Find("error") is not null;

            var message = new[] { root.Text("resultMsg"), root.Text("errorMsg"), root.Text("message"), root.Value.Trim() }
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m)) ?? string.Empty;

            return new AckResult(!failed, message, responseXml);
        }

        var typeCode = ack.Attr("typeCode");
        var detail = ack.Find("acknowledgementDetail").Find("text").Attr("value");
        if (string.IsNullOrWhiteSpace(detail))
            detail = ack.Find("acknowledgementDetail")?.Value.Trim() ?? string.Empty;

        return new AckResult(
            string.Equals(typeCode, "AA", StringComparison.OrdinalIgnoreCase),
            detail,
            responseXml);
    }
}

/// <summary>HL7 应答结果。</summary>
public record AckResult(bool Success, string Message, string ResponseXml)
{
    /// <summary>失败时抛异常，供「必须成功」的调用点使用。</summary>
    public AckResult EnsureSuccess(string action) =>
        Success ? this : throw new InteropException(action, "平台返回失败应答（AE）：" + Message, ResponseXml);
}
