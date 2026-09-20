namespace ZoeHisConnector.Interop.Models;

/// <summary>
/// 检查状态信息（CheckStatusInfoUpdate 的 component2/observationRequest，可循环）。
/// </summary>
public class CheckStatusInfo
{
    /// <summary>申请单号（…1.24），必填。</summary>
    public string ApplyNo { get; set; } = string.Empty;

    /// <summary>observationRequest/statusCode/@code 状态代码。</summary>
    public string StatusCode { get; set; } = string.Empty;

    /// <summary>检查状态编码，代码表 2.16.156.10011.2.5.1.12（取值须向智业索取）。</summary>
    public string ExamStatusCode { get; set; } = string.Empty;

    /// <summary>检查状态名称。</summary>
    public string ExamStatusName { get; set; } = string.Empty;

    /// <summary>操作日期。</summary>
    public DateTime? OperateTime { get; set; }

    /// <summary>操作人。</summary>
    public OperatorInfo Operator { get; set; } = new();

    /// <summary>执行科室。</summary>
    public string ExecDeptCode { get; set; } = string.Empty;
    public string ExecDeptName { get; set; } = string.Empty;
}

/// <summary>检查状态更新请求，一次可提交多条状态。</summary>
public class CheckStatusUpdateRequest
{
    public List<CheckStatusInfo> Items { get; set; } = new();

    /// <summary>患者与就诊信息（componentOf1/encounter）。</summary>
    public PatientInfo Patient { get; set; } = new();
}

/// <summary>检查状态 / 预约状态查询条件（QUMT_IN020030UV01）。</summary>
public class CheckStatusQuery
{
    /// <summary>申请单ID（…1.24）。</summary>
    public string? ApplyNo { get; set; }

    /// <summary>医嘱操作人工号（…1.4）。</summary>
    public string? AuthorId { get; set; }

    /// <summary>操作日期时间范围（低值）。</summary>
    public DateTime? EffectiveLow { get; set; }

    /// <summary>操作日期时间范围（高值）。</summary>
    public DateTime? EffectiveHigh { get; set; }

    /// <summary>患者ID（…2.5.1.4）。</summary>
    public string? PatientId { get; set; }
}

/// <summary>
/// 检查预约状态信息（CheckAppointStatusInfoAdd / Update，PRSC_IN0101/0102）。
/// </summary>
public class AppointStatusInfo
{
    /// <summary>预约单流水号，全局唯一。</summary>
    public string AppointNo { get; set; } = string.Empty;

    /// <summary>就诊类别编码，代码表 2.16.156.10011.2.3.1.271。</summary>
    public string VisitTypeCode { get; set; } = string.Empty;
    public string VisitTypeName { get; set; } = string.Empty;

    /// <summary>预约检查时间。</summary>
    public DateTime? AppointTime { get; set; }

    /// <summary>预约排序号（…2.5.1.11）。</summary>
    public string SortNo { get; set; } = string.Empty;

    /// <summary>患者与就诊信息。</summary>
    public PatientInfo Patient { get; set; } = new();

    /// <summary>病人科室。</summary>
    public string PatientDeptCode { get; set; } = string.Empty;
    public string PatientDeptName { get; set; } = string.Empty;

    /// <summary>预约设备。</summary>
    public string DeviceCode { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;

    /// <summary>预约员。</summary>
    public OperatorInfo Appointer { get; set; } = new();

    /// <summary>执行科室。</summary>
    public string ExecDeptCode { get; set; } = string.Empty;
    public string ExecDeptName { get; set; } = string.Empty;

    /// <summary>需要预约的检查申请单号（referencedOrder）。</summary>
    public string ApplyNo { get; set; } = string.Empty;

    /// <summary>需要预约的检查医嘱号（referencedOrder）。</summary>
    public string OrderId { get; set; } = string.Empty;
}
