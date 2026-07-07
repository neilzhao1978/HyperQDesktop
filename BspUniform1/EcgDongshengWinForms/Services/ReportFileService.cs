using EcgDongshengWinForms.Models;

namespace EcgDongshengWinForms.Services;

public class ReportFileService
{
    private readonly InterfaceConfig _config;

    public ReportFileService(InterfaceConfig config)
    {
        _config = config;
    }

    public string PublishPdfReport(string sourcePdfFile, PacsApply apply, string reportId)
    {
        if (!File.Exists(sourcePdfFile))
            throw new FileNotFoundException("ECG报告文件不存在", sourcePdfFile);

        var dateFolder = DateTime.Now.ToString("yyyyMMdd");
        var targetFolder = Path.Combine(_config.ReportPhysicalPath, dateFolder);
        Directory.CreateDirectory(targetFolder);

        var fileName = reportId + ".pdf";
        var targetFile = Path.Combine(targetFolder, fileName);
        File.Copy(sourcePdfFile, targetFile, overwrite: true);

        return $"{_config.ReportUrlPrefix.TrimEnd('/')}/{dateFolder}/{fileName}";
    }
}
