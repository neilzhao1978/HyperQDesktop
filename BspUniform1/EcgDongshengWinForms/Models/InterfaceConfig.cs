using System.Text.Json;

namespace EcgDongshengWinForms.Models;

public class InterfaceConfig
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DeviceType { get; set; } = "ECG";
    public int PollingIntervalSeconds { get; set; } = 30;
    public string RegisterStatusApiUrl { get; set; } = string.Empty;
    public string ReportPhysicalPath { get; set; } = @"D:\IIS\ecgreport";
    public string ReportUrlPrefix { get; set; } = "http://127.0.0.1/ecgreport";
    public bool UseHttpRegisterStatus { get; set; } = true;
    public bool UseMockRepository { get; set; } = true;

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
}
