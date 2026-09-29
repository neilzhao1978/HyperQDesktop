using System.Text.Json;

namespace ZoeHisConnector.Models;

public class InterfaceConfig
{
    public string DeviceType { get; set; } = "ECG";
    public string ReportPhysicalPath { get; set; } = @"C:\inetpub\wwwroot\hyperQReport";
    public string ReportUrlPrefix { get; set; } = "http://127.0.0.1/hyperQReport";
    public int PageSize { get; set; } = 20;
    public string ExamDoctorName { get; set; } = "李医生";
    public string ExamDoctorCode { get; set; } = "D1001";
    public string AuditDoctorName { get; set; } = "王主任";
    public string AuditDoctorCode { get; set; } = "D1002";
    public string ReportDoctorName { get; set; } = string.Empty;
    public string ReportDoctorCode { get; set; } = string.Empty;

    /// <summary>内嵌 SQLite 库文件（患者、申请单、状态、已发报告），相对路径相对 exe 目录。</summary>
    public string LocalDbPath { get; set; } = "zoehis.db";

    /// <summary>本地库数据保留天数（患者信息定期清理），0 表示永久保留。</summary>
    public int LocalDbRetentionDays { get; set; } = 90;

    public string GetResolvedLocalDbPath()
    {
        var path = Environment.ExpandEnvironmentVariables(
            string.IsNullOrWhiteSpace(LocalDbPath) ? "zoehis.db" : LocalDbPath.Trim());
        return Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);
    }

    /// <summary>智业互联互通集成平台参数（说明书 v2.4）。所有数据都来自平台，不连数据库。</summary>
    public ZoeHisConnector.Interop.InteropOptions Interop { get; set; } = new();

    public static InterfaceConfig Load(string fileName)
    {
        if (!File.Exists(fileName))
        {
            var defaultConfig = new InterfaceConfig();
            defaultConfig.Save(fileName);
            return defaultConfig;
        }

        var json = File.ReadAllText(fileName);
        return JsonSerializer.Deserialize<InterfaceConfig>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new InterfaceConfig();
    }

    public void Save(string fileName)
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        File.WriteAllText(fileName, json);
    }

    public List<string> GetDeviceTypes()
    {
        return ParseDeviceTypes(DeviceType);
    }

    public static List<string> ParseDeviceTypes(string deviceTypeText)
    {
        return deviceTypeText
            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(type => type.Trim())
            .Where(type => type.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
