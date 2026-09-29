using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Repositories;

namespace ZoeHisConnector.Services;

/// <summary>报告发送前的校验与推送。</summary>
public class ResultUploadService
{
    private readonly IPacsRepository _repository;

    public ResultUploadService(IPacsRepository repository)
    {
        _repository = repository;
    }

    public async Task<SendReportResult> UploadReportAsync(ExamReport report)
    {
        Validate(report);
        return await _repository.SendReportAsync(report);
    }

    private static void Validate(ExamReport r)
    {
        if (string.IsNullOrWhiteSpace(r.VisitNo)) throw new ArgumentException("就诊号（visitNo）不能为空");
        if (r.ApplyNos.Count == 0 || r.ApplyNos.All(string.IsNullOrWhiteSpace)) throw new ArgumentException("申请单号（applyNos）不能为空");
        if (string.IsNullOrWhiteSpace(r.PatientName)) throw new ArgumentException("姓名（patientName）不能为空");
        if (string.IsNullOrWhiteSpace(r.ReportNo)) throw new ArgumentException("报告单号（reportNo）不能为空");
        if (string.IsNullOrWhiteSpace(r.SubjectClass)) throw new ArgumentException("检查类别（subjectClass）不能为空");
        if (string.IsNullOrWhiteSpace(r.ExamResult)) throw new ArgumentException("检查结果（examResult）不能为空");
        if (string.IsNullOrWhiteSpace(r.ReportPdfUrl)) throw new ArgumentException("报告文件（reportPdfurl）不能为空");
    }
}
