namespace ZoeHisConnector.Interop;

/// <summary>
/// 对集成平台 <c>string CallInterface(string msgHeader, string msgBody)</c> 的抽象。
/// 抽出接口是为了让单元测试和「离线演练」可以替换真实 SOAP 调用。
/// </summary>
public interface IInteropTransport
{
    /// <summary>调用集成平台，返回平台原样吐出的 XML 字符串。</summary>
    Task<string> CallAsync(string action, string msgHeader, string msgBody, CancellationToken cancellationToken = default);
}
