using EcgDongshengWinForms.Models;

namespace EcgDongshengWinForms.Repositories;

public interface IPacsRepository
{
    Task<List<PacsApply>> QueryPendingAppliesAsync(string deviceType);
    Task<bool> UpdateRegisterStatusAsync(string physicalExamNo, string applyNo, string status);
    Task<bool> ExistsResultAsync(string physicalExamNo, string applyNo, string reportId);
    Task<bool> InsertPacsResultAsync(PacsResult result);
}
