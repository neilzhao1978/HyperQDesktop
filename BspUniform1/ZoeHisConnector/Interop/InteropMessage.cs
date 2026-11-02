using System.Xml.Linq;

namespace ZoeHisConnector.Interop;

/// <summary>
/// msgHeader 构造与通用 XML 辅助。
/// </summary>
public static class InteropMessage
{
    /// <summary>
    /// 构造 msgHeader，见说明书 v2.4 第 2.2 节：
    /// serverName / format / callOperator / certificate。
    /// </summary>
    public static string BuildHeader(InteropOptions options, string action)
    {
        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("root",
                new XElement("serverName", action),
                new XElement("format", "xml"),
                new XElement("callOperator", options.CallOperator ?? string.Empty),
                new XElement("certificate", options.GetResolvedCertificate() ?? string.Empty)));

        return Render(doc);
    }

    /// <summary>带 XML 声明输出，平台侧多数实现按字符串解析，声明不能省。</summary>
    public static string Render(XDocument doc) =>
        doc.Declaration + Environment.NewLine + doc.ToString(SaveOptions.None);

    /// <summary>HL7 时间戳格式 yyyyMMddHHmmss。</summary>
    public static string Ts(DateTime value) => value.ToString("yyyyMMddHHmmss");

    /// <summary>HL7 日期格式 yyyyMMdd。</summary>
    public static string Date(DateTime value) => value.ToString("yyyyMMdd");

    public static string? Ts(DateTime? value) => value.HasValue ? Ts(value.Value) : null;
    public static string? Date(DateTime? value) => value.HasValue ? Date(value.Value) : null;

    /// <summary>生成消息流水号。</summary>
    public static string NewMessageId() => Guid.NewGuid().ToString("N");

    /// <summary>
    /// 解析平台返回的时间：优先按 yyyyMMddHHmmss / yyyyMMddHHmm / yyyyMMdd 定长解析，
    /// 再退回 DateTime.TryParse，全部失败返回 null。
    /// </summary>
    public static DateTime? ParseTs(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        // net48 的 IsNullOrWhiteSpace 没有 NotNullWhen 标注，这里补一个 !。
        var text = value!.Trim();
        string[] formats = { "yyyyMMddHHmmss", "yyyyMMddHHmm", "yyyyMMdd", "yyyyMMddHHmmsszzz" };
        if (DateTime.TryParseExact(text, formats, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var exact))
            return exact;

        return DateTime.TryParse(text, out var parsed) ? parsed : null;
    }

    /// <summary>安全读取子元素文本（忽略命名空间）。</summary>
    public static string Text(this XElement? element, string localName) =>
        element?.Descendants().FirstOrDefault(e => e.Name.LocalName == localName)?.Value.Trim() ?? string.Empty;

    /// <summary>安全读取属性值。</summary>
    public static string Attr(this XElement? element, string name) =>
        element?.Attribute(name)?.Value.Trim() ?? string.Empty;

    /// <summary>按 local-name 找第一个后代元素（忽略命名空间）。</summary>
    public static XElement? Find(this XElement? element, string localName) =>
        element?.Descendants().FirstOrDefault(e => e.Name.LocalName == localName);

    /// <summary>按 local-name 找第一个直接子元素（忽略命名空间）。嵌套同名节点时必须用它。</summary>
    public static XElement? Child(this XElement? element, string localName) =>
        element?.Elements().FirstOrDefault(e => e.Name.LocalName == localName);

    /// <summary>按 local-name 找所有直接子元素（忽略命名空间）。</summary>
    public static IEnumerable<XElement> Children(this XElement? element, string localName) =>
        element?.Elements().Where(e => e.Name.LocalName == localName) ?? Enumerable.Empty<XElement>();

    /// <summary>按路径逐层向下取直接子元素。</summary>
    public static XElement? Path(this XElement? element, params string[] localNames)
    {
        var current = element;
        foreach (var name in localNames)
        {
            current = Child(current, name);
            if (current is null)
                return null;
        }

        return current;
    }

    /// <summary>按 local-name 找所有后代元素（忽略命名空间）。</summary>
    public static IEnumerable<XElement> FindAll(this XElement? element, string localName) =>
        element?.Descendants().Where(e => e.Name.LocalName == localName) ?? Enumerable.Empty<XElement>();

    /// <summary>
    /// 在 id 列表里按 root(OID) 取 extension，HL7 报文里患者标识都是这种写法。
    /// </summary>
    public static string ExtensionByRoot(this XElement? container, string root)
    {
        if (container is null)
            return string.Empty;

        // 单值写法：<id root=".." extension=".."/>
        if (container.Attr("root") == root)
            return container.Attr("extension");

        // 列表写法：<id><item root=".." extension=".."/>…</id>
        return container.FindAll("item")
            .FirstOrDefault(e => e.Attr("root") == root)
            .Attr("extension");
    }

    /// <summary>解析平台返回的 XML，失败时抛 InteropException。</summary>
    public static XElement ParseResponse(string action, string responseXml)
    {
        if (string.IsNullOrWhiteSpace(responseXml))
            throw new InteropException(action, "集成平台返回空报文。");

        try
        {
            return XDocument.Parse(responseXml.Trim()).Root
                   ?? throw new InteropException(action, "集成平台响应没有根节点。", responseXml);
        }
        catch (InteropException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InteropException(action, "解析集成平台响应失败：" + ex.Message, responseXml, ex);
        }
    }

    /// <summary>仅在有值时输出元素，避免发出一堆空标签。</summary>
    public static XElement? Optional(string name, string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : new XElement(name, value);
}
