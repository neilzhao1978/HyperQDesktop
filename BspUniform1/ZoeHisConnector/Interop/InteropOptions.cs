namespace ZoeHisConnector.Interop;

/// <summary>
/// 互联互通集成平台的连接参数。对应 appsettings.json 的 "Interop" 节。
/// 凭证、共享目录口令等敏感信息请使用环境变量占位（如 %ZOE_CERT%），不要直接写入仓库。
/// </summary>
public class InteropOptions
{
    /// <summary>集成平台 WebService 地址，由智业实施人员提供。</summary>
    public string ServiceUrl { get; set; } = string.Empty;

    /// <summary>SOAP 方法名，说明书为 CallInterface。</summary>
    public string MethodName { get; set; } = "CallInterface";

    /// <summary>SOAP 方法所在命名空间。智业 UNITY2 经 WSDL 实测为 http://www.zysoft.com.cn/。</summary>
    public string ServiceNamespace { get; set; } = "http://www.zysoft.com.cn/";

    /// <summary>SOAP 版本："1.1"（text/xml + SOAPAction）或 "1.2"（application/soap+xml）。</summary>
    public string SoapVersion { get; set; } = "1.1";

    /// <summary>SOAPAction 头，留空则取 ServiceNamespace + MethodName。</summary>
    public string SoapAction { get; set; } = string.Empty;

    /// <summary>msgHeader/certificate 凭证号，由智业实施人员提供。</summary>
    public string Certificate { get; set; } = string.Empty;

    /// <summary>msgHeader/callOperator 调用操作者，可为空。</summary>
    public string CallOperator { get; set; } = string.Empty;

    /// <summary>HL7 报文 sender/device/id，本系统标识。</summary>
    public string SenderId { get; set; } = "HYPERQ";

    /// <summary>HL7 报文 receiver/device/id，集成平台标识。</summary>
    public string ReceiverId { get; set; } = "HIP";

    /// <summary>HL7 processingCode：D 调试、P 产品、T 训练。</summary>
    public string ProcessingCode { get; set; } = "P";

    /// <summary>本机构代码，用于字典查询等。</summary>
    public string OrgCode { get; set; } = string.Empty;

    /// <summary>默认检查类别代码，心电为 020206。</summary>
    public string SubjectClass { get; set; } = Interop.SubjectClass.Ecg;

    /// <summary>默认执行科室编码。</summary>
    public string ExamDeptCode { get; set; } = string.Empty;

    /// <summary>默认执行科室名称。</summary>
    public string ExamDeptName { get; set; } = string.Empty;

    /// <summary>
    /// 本连接器只处理的检查项目名称：待检列表只保留检查项目包含该名称的申请单，
    /// 报告推送时 itemName 也用它。留空表示不过滤。
    /// </summary>
    public string ExamItemName { get; set; } = "心电图踏车负荷试验(运动负荷下高频QRS波检查收取)";

    /// <summary>对应的检查项目编码（HIS 收费项目代码），有则按编码精确匹配，并写入报告 itemCode。</summary>
    public string ExamItemCode { get; set; } = string.Empty;

    /// <summary>申请单里的检查项目是否命中本连接器负责的项目。</summary>
    public bool MatchesExamItem(string? itemCode, string? itemName)
    {
        var codeSet = !string.IsNullOrWhiteSpace(ExamItemCode);
        var nameSet = !string.IsNullOrWhiteSpace(ExamItemName);
        if (!codeSet && !nameSet)
            return true;

        if (codeSet && string.Equals(itemCode?.Trim(), ExamItemCode.Trim(), StringComparison.OrdinalIgnoreCase))
            return true;

        return nameSet && !string.IsNullOrWhiteSpace(itemName)
               && itemName!.IndexOf(ExamItemName.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    /// <summary>请求超时（秒）。</summary>
    public int TimeoutSeconds { get; set; } = 60;

    /// <summary>是否把完整的请求/响应报文写入日志（排障用，含患者信息，生产环境慎开）。</summary>
    public bool LogMessages { get; set; }

    /// <summary>报告存储中心配置。</summary>
    public ReportStorageOptions ReportStorage { get; set; } = new();

    /// <summary>界面未勾"只看最近"时，待检列表默认回溯的天数。</summary>
    public int DefaultQueryDays { get; set; } = 7;

    /// <summary>平台未返回就诊类别时报告使用的 visitType：1 门诊、2 住院、3 体检。</summary>
    public string DefaultVisitType { get; set; } = Interop.VisitType.PhysicalExam;

    /// <summary>检查状态代码（代码表 2.16.156.10011.2.5.1.12），取值须向智业索取。</summary>
    public ExamStatusCodeOptions StatusCodes { get; set; } = new();

    /// <summary>展开环境变量后的服务地址。</summary>
    public string GetResolvedServiceUrl() => Expand(ServiceUrl);

    /// <summary>展开环境变量后的凭证号。</summary>
    public string GetResolvedCertificate() => Expand(Certificate);

    public string GetResolvedSoapAction()
    {
        if (!string.IsNullOrWhiteSpace(SoapAction))
            return SoapAction;

        var ns = ServiceNamespace.EndsWith("/", StringComparison.Ordinal) ? ServiceNamespace : ServiceNamespace + "/";
        return ns + MethodName;
    }

    internal static string Expand(string value) =>
        string.IsNullOrWhiteSpace(value) ? value : Environment.ExpandEnvironmentVariables(value);
}

/// <summary>
/// 登记 / 取消登记 / 出报告对应的检查状态代码。
/// 说明书只给了代码表 OID，没给取值，这里的默认值是占位，现场必须按智业提供的代码表改。
/// </summary>
public class ExamStatusCodeOptions
{
    public string RegisteredCode { get; set; } = "2";
    public string RegisteredName { get; set; } = "已登记";

    public string CancelledCode { get; set; } = "1";
    public string CancelledName { get; set; } = "已申请";

    public string ReportedCode { get; set; } = "4";
    public string ReportedName { get; set; } = "已出报告";
}

/// <summary>
/// 报告存储中心参数，见说明书 v2.4 第 3.7 节「报告上传存储中心」。
/// 路径规则：\\服务器\报告存储中心\模态\yyyyMMdd\报告号\报告文件
/// </summary>
public class ReportStorageOptions
{
    /// <summary>是否先上传报告文件到存储中心，再推送地址。</summary>
    public bool Enabled { get; set; }

    /// <summary>存储中心根目录，如 \\168.1.1.125\报告存储中心。</summary>
    public string RootUnc { get; set; } = string.Empty;

    /// <summary>模态子目录，心电一般为 ECG。</summary>
    public string Modality { get; set; } = "ECG";

    /// <summary>访问共享的账号，留空表示使用当前登录用户。</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>访问共享的口令，建议写成 %ZOE_STORAGE_PWD% 由环境变量提供。</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>医院要求 jpg 优先，同时存在时推送 jpg 地址。</summary>
    public bool PreferJpg { get; set; } = true;

    public string GetResolvedRootUnc() => InteropOptions.Expand(RootUnc);
    public string GetResolvedUserName() => InteropOptions.Expand(UserName);
    public string GetResolvedPassword() => InteropOptions.Expand(Password);
}
