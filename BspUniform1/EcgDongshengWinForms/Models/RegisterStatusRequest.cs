namespace EcgDongshengWinForms.Models;

public class RegisterStatusRequest
{
    public string p0 { get; set; } = string.Empty; // 体检号 djlsh
    public string p1 { get; set; } = string.Empty; // 项目唯一号 lsh
    public string zt { get; set; } = string.Empty; // 1登记，2取消登记
}
