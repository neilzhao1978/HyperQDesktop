using EcgDongshengWinForms.Models;

namespace EcgDongshengWinForms.Repositories;

/// <summary>
/// 演示用Mock仓储。正式联调时请在 appsettings.json 中设置 UseMockRepository=false。
/// </summary>
public class MockPacsRepository : IPacsRepository
{
    private readonly List<PacsApply> _applies = new()
    {
        new PacsApply
        {
            PhysicalExamNo = "TJ202607020001",
            ApplyNo = "APPLY000001",
            PatientName = "张三",
            GenderCode = "1",
            Age = 45,
            Birthday = new DateTime(1981, 1, 1),
            IdCardNo = "320000198101010000",
            Phone = "13800000000",
            DeviceType = "ECG",
            BodyPart = "心电图",
            ProjectCode = "ECG001",
            ProjectName = "常规十二导联心电图",
            RegisterStatus = "0",
            ApplyTime = DateTime.Now.AddMinutes(-30)
        },
        new PacsApply
        {
            PhysicalExamNo = "TJ202607020002",
            ApplyNo = "APPLY000002",
            PatientName = "李四",
            GenderCode = "2",
            Age = 36,
            Birthday = new DateTime(1990, 5, 8),
            DeviceType = "ECG",
            BodyPart = "心电图",
            ProjectCode = "ECG001",
            ProjectName = "常规十二导联心电图",
            RegisterStatus = "0",
            ApplyTime = DateTime.Now.AddMinutes(-10)
        }
    };

    private readonly List<PacsResult> _results = new();

    public Task<List<PacsApply>> QueryPendingAppliesAsync(string deviceType)
    {
        return Task.FromResult(_applies
            .Where(x => x.DeviceType == deviceType && (x.RegisterStatus == "0" || x.RegisterStatus == "2"))
            .OrderByDescending(x => x.ApplyTime)
            .ToList());
    }

    public Task<bool> UpdateRegisterStatusAsync(string physicalExamNo, string applyNo, string status)
    {
        var item = _applies.FirstOrDefault(x => x.PhysicalExamNo == physicalExamNo && x.ApplyNo == applyNo);
        if (item == null) return Task.FromResult(false);
        item.RegisterStatus = status;
        return Task.FromResult(true);
    }

    public Task<bool> ExistsResultAsync(string physicalExamNo, string applyNo, string reportId)
    {
        return Task.FromResult(_results.Any(x => x.PhysicalExamNo == physicalExamNo && x.ApplyNo == applyNo && x.ReportId == reportId));
    }

    public Task<bool> InsertPacsResultAsync(PacsResult result)
    {
        _results.Add(result);
        return Task.FromResult(true);
    }
}
