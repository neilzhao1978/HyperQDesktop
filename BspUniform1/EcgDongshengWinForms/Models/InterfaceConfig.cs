using System.Text.Json;

namespace EcgDongshengWinForms.Models;

public class InterfaceConfig
{
    public string DatabaseProvider { get; set; } = "SqlServer";
    public string SqlServerConnectionString { get; set; } = "Server=gz-mssql-bd831xj5.sql.tencentcdb.com,24391;Database=test;User Id=superuser;Password=i5HVK8mvY0aKwoph;TrustServerCertificate=True;";
    public string DeviceType { get; set; } = "ECG";
    public int PollingIntervalSeconds { get; set; } = 30;
    public string RegisterStatusApiUrl { get; set; } = string.Empty;
    public string ReportPhysicalPath { get; set; } = @"C:\inetpub\wwwroot\hyperQReport";
    public string ReportUrlPrefix { get; set; } = "http://127.0.0.1/hyperQReport";
    public int PageSize { get; set; } = 20;
    public string ExamDoctorName { get; set; } = "李医生";
    public string ExamDoctorCode { get; set; } = "D1001";
    public string AuditDoctorName { get; set; } = "王主任";
    public string AuditDoctorCode { get; set; } = "D1002";
    public string ReportDoctorName { get; set; } = string.Empty;
    public string ReportDoctorCode { get; set; } = string.Empty;
    public bool UseHttpRegisterStatus { get; set; } = true;
    public bool UseMockRepository { get; set; } = false;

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
            WriteIndented = true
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

    public string GetResolvedSqlServerConnectionString()
    {
        return string.IsNullOrWhiteSpace(SqlServerConnectionString)
            ? SqlServerConnectionString
            : Environment.ExpandEnvironmentVariables(SqlServerConnectionString);
    }
}
