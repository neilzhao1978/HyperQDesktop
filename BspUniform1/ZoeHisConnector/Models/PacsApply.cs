namespace ZoeHisConnector.Models;

/// <summary>
/// 体检申请，结构沿用东昇接口 view_pacsapply_temp，待按互联互通接口说明书 v2.4 调整。
/// </summary>
public class PacsApply
{
    public string PhysicalExamNo { get; set; } = string.Empty; // djlsh -> p0
    public string ApplyNo { get; set; } = string.Empty;        // lsh -> p1
    public string PatientName { get; set; } = string.Empty;    // xm
    public string GenderCode { get; set; } = string.Empty;     // xb: 1男2女
    public int? Age { get; set; }                              // nl
    public DateTime? Birthday { get; set; }                    // csrq
    public string IdCardNo { get; set; } = string.Empty;       // sfzh
    public string Phone { get; set; } = string.Empty;          // lxdh
    public string DeviceType { get; set; } = string.Empty;     // dysb
    public string BodyPart { get; set; } = string.Empty;       // bw
    public string ProjectCode { get; set; } = string.Empty;    // lisbm
    public string ProjectName { get; set; } = string.Empty;    // lismc
    public string RegisterStatus { get; set; } = string.Empty; // djzt
    public DateTime? ApplyTime { get; set; }                   // xgdate
    public string ReportFile { get; set; } = string.Empty;     // view_pacsresult.p16
}
