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

    /// <summary>推送报告（SendEcgReport）并回写「已出报告」状态。</summary>
    Task<bool> SendReportAsync(ExamReport report);

    Task<bool> ExistsReportAsync(string applyNo, string reportNo);
}
