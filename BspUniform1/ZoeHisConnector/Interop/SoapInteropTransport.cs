using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using ZoeHisConnector.Utils;

namespace ZoeHisConnector.Interop;

/// <summary>
/// 手工拼 SOAP 信封调用集成平台的 CallInterface。
/// 不依赖 svcutil / 服务引用，换现场只要改 appsettings.json 的 Interop 节即可。
/// </summary>
public class SoapInteropTransport : IInteropTransport, IDisposable
{
    private static readonly XNamespace Soap11 = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace Soap12 = "http://www.w3.org/2003/05/soap-envelope";

    private readonly InteropOptions _options;
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;

    public SoapInteropTransport(InteropOptions options, HttpClient httpClient)
    {
        _options = options;
        _httpClient = httpClient;
        _ownsHttpClient = false;
    }

    /// <summary>自建 HttpClient 的便捷构造，超时取 Interop.TimeoutSeconds。</summary>
    public SoapInteropTransport(InteropOptions options)
    {
        _options = options;
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 60)
        };
        _ownsHttpClient = true;
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
            _httpClient.Dispose();
    }

    public async Task<string> CallAsync(string action, string msgHeader, string msgBody, CancellationToken cancellationToken = default)
    {
        var url = _options.GetResolvedServiceUrl();
        if (string.IsNullOrWhiteSpace(url))
            throw new InteropException(action, "未配置集成平台服务地址（Interop.ServiceUrl），请向智业实施人员索取。");

        var isSoap12 = _options.SoapVersion.Trim() == "1.2";
        var soapNs = isSoap12 ? Soap12 : Soap11;
        XNamespace serviceNs = _options.ServiceNamespace;

        var envelope = new XDocument(
            new XElement(soapNs + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soap", soapNs.NamespaceName),
                new XElement(soapNs + "Body",
                    new XElement(serviceNs + _options.MethodName,
                        new XElement(serviceNs + "msgHeader", msgHeader),
                        new XElement(serviceNs + "msgBody", msgBody)))));

        var payload = envelope.Declaration is null
            ? envelope.ToString(SaveOptions.DisableFormatting)
            : envelope.Declaration + envelope.ToString(SaveOptions.DisableFormatting);

        if (_options.LogMessages)
            LogHelper.Info($"互联互通请求 {action}:{Environment.NewLine}{msgBody}");

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        var mediaType = isSoap12 ? "application/soap+xml" : "text/xml";
        request.Content = new StringContent(payload, new UTF8Encoding(false), mediaType);

        if (isSoap12)
        {
            // SOAP 1.2 把 action 放在 Content-Type 参数里。
            request.Content.Headers.ContentType!.Parameters.Add(
                new System.Net.Http.Headers.NameValueHeaderValue("action", "\"" + _options.GetResolvedSoapAction() + "\""));
        }
        else
        {
            request.Headers.TryAddWithoutValidation("SOAPAction", "\"" + _options.GetResolvedSoapAction() + "\"");
        }

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new InteropException(action,
                $"调用集成平台超时（{_options.TimeoutSeconds} 秒）：{url}", null, ex);
        }
        catch (Exception ex) when (ex is not InteropException)
        {
            // HttpRequestException 的外层文案只有 "An error occurred while sending the request."，
            // 真正原因（拒绝连接 / 无法解析主机 / 超时）在 InnerException 里。
            throw new InteropException(action,
                $"无法连接集成平台 {url}：{Describe(ex)}{Environment.NewLine}" +
                "请检查「接口配置」里的服务器地址、端口和服务路径，可先用「测试连接」确认。",
                null, ex);
        }

        var responseText = await response.Content.ReadAsStringAsync();

        if (_options.LogMessages)
            LogHelper.Info($"互联互通响应 {action} ({(int)response.StatusCode}):{Environment.NewLine}{responseText}");

        if (!response.IsSuccessStatusCode)
        {
            var fault = TryReadFault(responseText);
            throw new InteropException(action,
                fault ?? $"集成平台返回 HTTP {(int)response.StatusCode} {response.ReasonPhrase}", responseText);
        }

        return ExtractResult(action, responseText);
    }

    /// <summary>从 SOAP 信封里取出 CallInterfaceResult 的文本内容。</summary>
    private string ExtractResult(string action, string responseText)
    {
        if (string.IsNullOrWhiteSpace(responseText))
            throw new InteropException(action, "集成平台返回空报文。");

        XDocument doc;
        try
        {
            doc = XDocument.Parse(responseText);
        }
        catch (Exception ex)
        {
            throw new InteropException(action, "集成平台响应不是合法 XML：" + ex.Message, responseText, ex);
        }

        var fault = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Fault");
        if (fault is not null)
            throw new InteropException(action, "集成平台返回 SOAP Fault：" + ReadFaultReason(fault), responseText);

        // 智业 UNITY2（WSDL 实测）响应包装为 CallInterfaceResponse/payload；
        // .NET 实现常见 {Method}Result；Axis 系还有用 return 的。按 local-name 依次找。
        XElement? result = null;
        foreach (var name in new[] { _options.MethodName + "Result", "payload", "return" })
        {
            result = doc.Descendants().FirstOrDefault(e =>
                e.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (result is not null)
                break;
        }

        // 再退化：取 Body 的第一个子元素；若它只是个包装（唯一子元素且其内无子元素），剥掉一层。
        if (result is null)
        {
            var bodyChild = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Body")?.Elements().FirstOrDefault();
            result = bodyChild is not null && bodyChild.Elements().Count() == 1 && !bodyChild.Elements().First().HasElements
                ? bodyChild.Elements().First()
                : bodyChild;
        }

        if (result is null)
            throw new InteropException(action, "集成平台响应中找不到返回值节点。", responseText);

        // 返回值既可能是转义后的字符串，也可能是内嵌的 XML 元素。
        return result.HasElements
            ? string.Concat(result.Elements().Select(e => e.ToString(SaveOptions.DisableFormatting)))
            : result.Value;
    }

    /// <summary>把异常链上不重复的消息串起来，最里层的才是根因。</summary>
    private static string Describe(Exception ex)
    {
        var parts = new List<string>();
        for (Exception? e = ex; e is not null; e = e.InnerException)
        {
            var msg = e.Message.Trim();
            if (msg.Length > 0 && !parts.Contains(msg))
                parts.Add(msg);
        }

        // 外层那句通用文案没有信息量，有内层原因时去掉它。
        if (parts.Count > 1)
            parts.RemoveAll(p => p.StartsWith("An error occurred while sending the request", StringComparison.OrdinalIgnoreCase));

        return string.Join(" → ", parts);
    }

    /// <summary>faultstring / Reason.Text 加上 UNITY2 的 CallInterfaceFault/payload 详情。</summary>
    private static string ReadFaultReason(XElement fault)
    {
        var parts = new[] { "faultstring", "Text", "payload" }
            .Select(n => fault.Descendants().FirstOrDefault(e => e.Name.LocalName == n)?.Value.Trim())
            .Where(v => !string.IsNullOrEmpty(v))
            .Distinct()
            .ToList();

        return parts.Count > 0 ? string.Join("；", parts) : fault.Value.Trim();
    }

    private static string? TryReadFault(string responseText)
    {
        if (string.IsNullOrWhiteSpace(responseText))
            return null;

        try
        {
            var doc = XDocument.Parse(responseText);
            var fault = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Fault");
            return fault is null ? null : "集成平台返回 SOAP Fault：" + ReadFaultReason(fault);
        }
        catch
        {
            return null;
        }
    }
}
