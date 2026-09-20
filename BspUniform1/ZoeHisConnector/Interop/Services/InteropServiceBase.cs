using System.Xml.Linq;

namespace ZoeHisConnector.Interop.Services;

/// <summary>
/// 所有互联互通服务的公共基类：拼 msgHeader、发请求、返回响应 XML。
/// </summary>
public abstract class InteropServiceBase
{
    protected InteropServiceBase(IInteropTransport transport, InteropOptions options)
    {
        Transport = transport;
        Options = options;
    }

    protected IInteropTransport Transport { get; }

    protected InteropOptions Options { get; }

    /// <summary>发送一条报文，返回平台响应的原始 XML。</summary>
    protected Task<string> SendAsync(string action, XDocument body, CancellationToken cancellationToken) =>
        SendAsync(action, InteropMessage.Render(body), cancellationToken);

    /// <summary>发送一条报文，返回平台响应的原始 XML。</summary>
    protected Task<string> SendAsync(string action, string body, CancellationToken cancellationToken) =>
        Transport.CallAsync(action, InteropMessage.BuildHeader(Options, action), body, cancellationToken);

    /// <summary>发送 HL7 报文并按 MCCI_IN000002UV01 解析应答。</summary>
    protected async Task<AckResult> SendHl7Async(string action, XDocument body, CancellationToken cancellationToken)
    {
        var response = await SendAsync(action, body, cancellationToken).ConfigureAwait(false);
        return Hl7Envelope.ParseAck(action, response);
    }
}
