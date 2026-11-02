using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Models;

namespace ZoeHisConnector.Repositories;

public interface IPacsRepository
{
    /// <summary>最近一次读取列表时的提示（如平台不可用改用本地数据），没有则为 null。</summary>
    string? LastWarning { get; }

    Task<int> CountPendingAppliesAsync(IReadOnlyList<string> deviceTypes, bool filterSentApplies, int? recentDays);
    Task<List<PacsApply>> QueryPendingAppliesAsync(IReadOnlyList<string> deviceTypes, int pageNumber, int pageSize, bool filterSentApplies, int? recentDays);
    Task<bool> UpdateRegisterStatusAsync(string physicalExamNo, string applyNo, string status);
    Task<bool> MarkApplyRegisteredByApplyNoAsync(string applyNo);

    /// <summary>按申请单生成 SendEcgReport 报文草稿，供报告窗口预填。</summary>
    ExamReport CreateReportDraft(PacsApply apply);

    /// <summary>推送报告（SendEcgReport）并回写「已出报告」状态。报告发送失败抛异常；状态回写结果见返回值。</summary>
    Task<SendReportResult> SendReportAsync(ExamReport report);

    /// <summary>只重发「已出报告」状态（报告已发送成功、状态回写失败时的重试），不会重复发送报告。</summary>
    Task<bool> ResendReportStatusAsync(string applyNo);

    /// <summary>该申请单最近一次已发送的报告，用于发送前提醒避免重复发送；没有则为 null。</summary>
    SentReportInfo? FindSentReport(string applyNo);

    Task<bool> ExistsReportAsync(string applyNo, string reportNo);
}

/// <summary>
/// 发送报告的结果：能拿到这个对象说明报告本身已发出（失败会抛异常）；
/// StatusSynced 表示随后的「已出报告」状态是否回写成功，失败原因在 StatusMessage。
/// </summary>
public record SendReportResult(bool StatusSynced, string StatusMessage);

/// <summary>本地记录的一次已发送报告。</summary>
public record SentReportInfo(string ReportNo, string SentAt);
