namespace EcgDongshengWinForms.Models;

public class InterfaceLog
{
    public DateTime Time { get; set; } = DateTime.Now;
    public string Operation { get; set; } = string.Empty;
    public string PhysicalExamNo { get; set; } = string.Empty;
    public string ApplyNo { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string ReportUrl { get; set; } = string.Empty;
}
