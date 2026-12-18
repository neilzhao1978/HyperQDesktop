using EcgDongshengWinForms.Models;
using EcgDongshengWinForms.Repositories;

namespace EcgDongshengWinForms.Services;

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

    public Task<PacsResult?> GetLatestPacsResultAsync(string physicalExamNo, string applyNo)
    {
        return _repository.GetLatestPacsResultAsync(physicalExamNo, applyNo);
    }

    public Task<bool> UploadPacsResultAsync(PacsResult result)
    {
        return _resultUploadService.UploadResultAsync(result);
    }

    public async Task<bool> UploadEcgReportAsync(
        PacsApply apply,
        string sourcePdfFile,
        string description,
        string conclusion,
        string positiveFlag,
        string examDoctorName,
        string examDoctorCode,
        string auditDoctorName,
        string auditDoctorCode)
    {
        var reportId = GenerateReportId(apply);
        var reportUrl = _reportFileService.PublishPdfReport(sourcePdfFile, apply, reportId);

        var result = new PacsResult
        {
            PhysicalExamNo = apply.PhysicalExamNo,
            ApplyNo = apply.ApplyNo,
            PatientName = apply.PatientName,
            GenderCode = apply.GenderCode,
            Age = apply.Age,
            Birthday = apply.Birthday,
            BodyPart = string.IsNullOrWhiteSpace(apply.BodyPart) ? "心电图" : apply.BodyPart,
            ExamItem = string.IsNullOrWhiteSpace(apply.ProjectName) ? "常规心电图" : apply.ProjectName,
            ExamTime = DateTime.Now,
            ExamDoctorName = examDoctorName,
            ExamDoctorCode = examDoctorCode,
            AuditDoctorName = auditDoctorName,
            AuditDoctorCode = auditDoctorCode,
            AuditTime = DateTime.Now,
            Description = description,
            Conclusion = conclusion,
            ReportUrl = reportUrl,
            PositiveFlag = positiveFlag,
            ReportId = reportId
        };

        return await _resultUploadService.UploadResultAsync(result);
    }

    private static string GenerateReportId(PacsApply apply)
    {
        var safeApplyNo = string.Concat(apply.ApplyNo.Where(char.IsLetterOrDigit));
        return $"ECG{DateTime.Now:yyyyMMddHHmmssfff}_{safeApplyNo}";
    }
}
