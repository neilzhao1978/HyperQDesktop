using EcgDongshengWinForms.Models;

namespace EcgDongshengWinForms.Repositories;

public interface IPacsRepository
{
    Task<int> CountPendingAppliesAsync(IReadOnlyList<string> deviceTypes, bool filterSentApplies, int? recentDays);
    Task<List<PacsApply>> QueryPendingAppliesAsync(IReadOnlyList<string> deviceTypes, int pageNumber, int pageSize, bool filterSentApplies, int? recentDays);
    Task<bool> UpdateRegisterStatusAsync(string physicalExamNo, string applyNo, string status);
    Task<bool> MarkApplyRegisteredByApplyNoAsync(string applyNo);
    Task<bool> SaveResultAndMarkApplyRegisteredAsync(PacsResult result);
    Task<PacsResult?> GetLatestPacsResultAsync(string physicalExamNo, string applyNo);
    Task<bool> ExistsResultAsync(string physicalExamNo, string applyNo, string reportId);
    Task<bool> InsertPacsResultAsync(PacsResult result);
}
