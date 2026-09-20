namespace ZoeHisConnector.Interop;

/// <summary>集成平台调用失败（传输错误、SOAP Fault、或平台返回 AE 应答）。</summary>
public class InteropException : Exception
{
    public InteropException(string action, string message, string? responseXml = null, Exception? inner = null)
        : base($"[{action}] {message}", inner)
    {
        Action = action;
        ResponseXml = responseXml;
    }

    /// <summary>出错的服务名。</summary>
    public string Action { get; }

    /// <summary>平台返回的原始报文（可能为空）。</summary>
    public string? ResponseXml { get; }
}
