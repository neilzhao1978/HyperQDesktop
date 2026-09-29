using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Models;
using ZoeHisConnector.Repositories;

namespace ZoeHisConnector.Services;

public class InterfaceSyncService
{
    private readonly InterfaceConfig _config;
    private readonly IPacsRepository _repository;
    private readonly RegisterStatusService _registerStatusService;
    private readonly ReportFileService _reportFileService;
    private readonly ResultUploadService _resultUploadService;

    public InterfaceSyncService(
        InterfaceConfig config,
        IPacsRepository repository,
        RegisterStatusService registerStatusService,
        ReportFileService reportFileService,
        ResultUploadService resultUploadService)
    {
        _config = config;
        _repository = repository;
        _registerStatusService = registerStatusService;
        _reportFileService = reportFileService;
        _resultUploadService = resultUploadService;
    }

    /// <summary>最近一次读取列表时的提示（如平台不可用改用本地数据）。</summary>
    public string? LastWarning => _repository.LastWarning;

    public Task<int> CountPendingAppliesAsync(bool filterSentApplies, int? recentDays)
    {
        return _repository.CountPendingAppliesAsync(_config.GetDeviceTypes(), filterSentApplies, recentDays);
    }

    public Task<List<PacsApply>> GetPendingAppliesAsync(int pageNumber, int pageSize, bool filterSentApplies, int? recentDays)
    {
        return _repository.QueryPendingAppliesAsync(_config.GetDeviceTypes(), pageNumber, pageSize, filterSentApplies, recentDays);
    }

    public Task<bool> RegisterPatientAsync(PacsApply apply)
    {
        return _registerStatusService.RegisterAsync(apply);
    }

    public Task<bool> CancelRegisterAsync(PacsApply apply)
    {
        return _registerStatusService.CancelRegisterAsync(apply);
    }

    /// <summary>按申请单生成报告草稿，供「发送报告」窗口预填。</summary>
    public ExamReport CreateReportDraft(PacsApply apply)
    {
        return _repository.CreateReportDraft(apply);
    }

    /// <summary>
    /// 发送报告：先把本地报告文件上传到存储中心（启用时，reportPdfurl 改为存储中心路径），
    /// 再调 SendEcgReport 并回写「已出报告」状态。报告发送失败抛异常；状态回写结果见返回值。
    /// </summary>
    public async Task<SendReportResult> UploadReportAsync(ExamReport report)
    {
        _reportFileService.UploadToStorageCenter(report);
        return await _resultUploadService.UploadReportAsync(report);
    }

    /// <summary>只重发「已出报告」状态，不会重复发送报告。</summary>
    public Task<bool> ResendReportStatusAsync(PacsApply apply)
    {
        return _repository.ResendReportStatusAsync(apply.ApplyNo);
    }

    /// <summary>该申请单最近一次已发送的报告（用于发送前提醒），没有则为 null。</summary>
    public SentReportInfo? FindSentReport(PacsApply apply)
    {
        return _repository.FindSentReport(apply.ApplyNo);
    }
}
