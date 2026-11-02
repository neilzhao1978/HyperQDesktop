namespace EcgDongshengWinForms.Models;

/// <summary>
/// ECG结果回传，对应东昇接口 view_pacsresult。
/// </summary>
public class PacsResult
{
    public string PhysicalExamNo { get; set; } = string.Empty; // p0
    public string ApplyNo { get; set; } = string.Empty;        // p1
    public string PatientName { get; set; } = string.Empty;    // p3
    public string GenderCode { get; set; } = string.Empty;     // p4
    public int? Age { get; set; }                              // nl
    public DateTime? Birthday { get; set; }                    // p5
    public string BodyPart { get; set; } = string.Empty;       // p6
    public string ExamItem { get; set; } = string.Empty;       // p7
    public DateTime? ExamTime { get; set; }                    // p8
    public string ReportDoctorName { get; set; } = string.Empty;// p9
    public string ExamDoctorName { get; set; } = string.Empty; // p10
    public string ExamDoctorCode { get; set; } = string.Empty; // jcysbm
    public string AuditDoctorName { get; set; } = string.Empty;// p11
    public string AuditDoctorCode { get; set; } = string.Empty;// shysbm
    public DateTime AuditTime { get; set; }                    // p12，需包含时分秒
    public string Description { get; set; } = string.Empty;    // p14
    public string Conclusion { get; set; } = string.Empty;     // p15
    public string ReportUrl { get; set; } = string.Empty;      // p16
    public string PositiveFlag { get; set; } = string.Empty;   // p17: 0阴性 1阳性 2危急值
    public string ReportId { get; set; } = string.Empty;       // pacsid
}
