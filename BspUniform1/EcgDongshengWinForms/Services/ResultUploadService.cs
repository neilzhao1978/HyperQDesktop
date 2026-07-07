using EcgDongshengWinForms.Models;
using EcgDongshengWinForms.Repositories;

namespace EcgDongshengWinForms.Services;

public class ResultUploadService
{
    private readonly IPacsRepository _repository;

    public ResultUploadService(IPacsRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> UploadResultAsync(PacsResult result)
    {
        ValidateResult(result);
        var exists = await _repository.ExistsResultAsync(result.PhysicalExamNo, result.ApplyNo, result.ReportId);
        if (exists) return true;
        return await _repository.InsertPacsResultAsync(result);
    }

    private static void ValidateResult(PacsResult result)
    {
        if (string.IsNullOrWhiteSpace(result.PhysicalExamNo)) throw new ArgumentException("体检号不能为空");
        if (string.IsNullOrWhiteSpace(result.ApplyNo)) throw new ArgumentException("项目唯一号不能为空");
        if (string.IsNullOrWhiteSpace(result.PatientName)) throw new ArgumentException("姓名不能为空");
        if (string.IsNullOrWhiteSpace(result.GenderCode)) throw new ArgumentException("性别不能为空");
        if (string.IsNullOrWhiteSpace(result.BodyPart)) throw new ArgumentException("检查部位不能为空");
        if (string.IsNullOrWhiteSpace(result.ExamDoctorName)) throw new ArgumentException("检查医生不能为空");
        if (string.IsNullOrWhiteSpace(result.AuditDoctorName)) throw new ArgumentException("审核医生不能为空");
        if (result.AuditTime == default) throw new ArgumentException("审核时间不能为空");
        if (string.IsNullOrWhiteSpace(result.Description)) throw new ArgumentException("检查描述不能为空");
        if (string.IsNullOrWhiteSpace(result.Conclusion)) throw new ArgumentException("报告结论不能为空");
        if (string.IsNullOrWhiteSpace(result.ReportUrl)) throw new ArgumentException("报告URL不能为空");
        if (string.IsNullOrWhiteSpace(result.ReportId)) throw new ArgumentException("报告ID不能为空");
    }
}
