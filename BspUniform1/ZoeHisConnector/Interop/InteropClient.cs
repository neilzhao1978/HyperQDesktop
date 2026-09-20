using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Interop.Services;

namespace ZoeHisConnector.Interop;

/// <summary>
/// 互联互通接口门面：一个实例覆盖说明书 v2.4 的全部 17 个服务。
/// 业务代码只依赖这个类，不必关心 SOAP 与 HL7 报文细节。
/// </summary>
public class InteropClient : IDisposable
{
    private readonly IInteropTransport _transport;
    private readonly bool _ownsTransport;

    /// <summary>用配置构造，内部自建 SOAP 传输。</summary>
    public InteropClient(InteropOptions options)
        : this(new SoapInteropTransport(options), options, ownsTransport: true)
    {
    }

    /// <summary>用外部传输构造（单元测试可传入桩实现）。</summary>
    public InteropClient(IInteropTransport transport, InteropOptions options)
        : this(transport, options, ownsTransport: false)
    {
    }

    private InteropClient(IInteropTransport transport, InteropOptions options, bool ownsTransport)
    {
        _transport = transport;
        _ownsTransport = ownsTransport;

        Options = options;
        Dictionaries = new DictionaryService(transport, options);
        Directory = new DirectoryService(transport, options);
        CheckApplies = new CheckApplyService(transport, options);
        Appointments = new AppointmentService(transport, options);
        CheckStatuses = new CheckStatusService(transport, options);
        Reports = new ExamReportService(transport, options);
        CriticalValues = new CriticalValueService(transport, options);
        ReportStorage = new ReportStorageService(options.ReportStorage);
    }

    public InteropOptions Options { get; }

    /// <summary>字典服务（GetClinicItemDict）。</summary>
    public DictionaryService Dictionaries { get; }

    /// <summary>科室 / 人员查询（OrganizationInfoQuery、ProviderInfoQuery）。</summary>
    public DirectoryService Directory { get; }

    /// <summary>检查申请（CheckAppInfoAdd / Update / Query）。</summary>
    public CheckApplyService CheckApplies { get; }

    /// <summary>检查预约状态（CheckAppointStatusInfoAdd / Update / Query）。</summary>
    public AppointmentService Appointments { get; }

    /// <summary>检查状态（CheckStatusInfoUpdate / Query）。</summary>
    public CheckStatusService CheckStatuses { get; }

    /// <summary>检查报告推送（Send{Ris|Uis|Ess|Ecg}Report）。</summary>
    public ExamReportService Reports { get; }

    /// <summary>危急值发送与反馈。</summary>
    public CriticalValueService CriticalValues { get; }

    /// <summary>报告存储中心上传。</summary>
    public ReportStorageService ReportStorage { get; }

    // ---------- 心电场景的快捷方法 ----------

    /// <summary>
    /// 心电报告的标准上报流程：先把报告文件传到存储中心，
    /// 把返回路径写进 reportPdfurl，再调 SendEcgReport。
    /// 未启用存储中心时直接推送已有的 ReportPdfUrl。
    /// </summary>
    public async Task<string> PublishEcgReportAsync(
        ExamReport report,
        IEnumerable<string>? localFiles = null,
        CancellationToken cancellationToken = default)
    {
        report.SubjectClass = string.IsNullOrWhiteSpace(report.SubjectClass)
            ? Interop.SubjectClass.Ecg
            : report.SubjectClass;

        if (localFiles is not null && Options.ReportStorage.Enabled)
        {
            var uploaded = ReportStorage.Upload(
                report.ReportNo,
                report.ReportTime ?? DateTime.Now,
                localFiles);

            if (!string.IsNullOrWhiteSpace(uploaded))
                report.ReportPdfUrl = uploaded;
        }

        return await Reports.SendEcgReportAsync(report, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>回写一条心电检查状态。</summary>
    public Task<AckResult> UpdateEcgStatusAsync(
        CheckStatusInfo status,
        PatientInfo patient,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(status.ExecDeptCode))
            status.ExecDeptCode = Options.ExamDeptCode;
        if (string.IsNullOrWhiteSpace(status.ExecDeptName))
            status.ExecDeptName = Options.ExamDeptName;

        return CheckStatuses.UpdateAsync(status, patient, cancellationToken);
    }

    public void Dispose()
    {
        if (_ownsTransport && _transport is IDisposable disposable)
            disposable.Dispose();
    }
}
