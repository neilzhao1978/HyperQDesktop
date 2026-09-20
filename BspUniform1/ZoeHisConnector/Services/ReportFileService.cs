using ZoeHisConnector.Interop;
using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Models;

namespace ZoeHisConnector.Services;

/// <summary>
/// 报告文件落地：报告窗口里选出的文件是本地报告目录（ReportPhysicalPath）下的 URL；
/// 启用报告存储中心时，把它们复制到存储中心并用 UNC 路径替换 reportPdfurl。
/// </summary>
public class ReportFileService
{
    private readonly InterfaceConfig _config;
    private readonly ReportStorageService? _storage;

    public ReportFileService(InterfaceConfig config, ReportStorageService? storage = null)
    {
        _config = config;
        _storage = storage;
    }

    /// <summary>未启用存储中心时不做任何事，reportPdfurl 保持报告窗口里的值。</summary>
    public void UploadToStorageCenter(ExamReport report)
    {
        if (_storage is null || !_config.Interop.ReportStorage.Enabled)
            return;

        var files = report.ReportPdfUrl
            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(item => ResolveLocalFile(item.Trim()))
            .Where(file => file is not null && File.Exists(file))
            .Select(file => file!)
            .ToList();

        if (files.Count == 0)
            throw new FileNotFoundException("reportPdfurl 指向的报告文件在本地报告目录中不存在，无法上传到存储中心。");

        // 院方要求 jpg 优先：同名 jpg 一并上传。
        foreach (var jpg in files.Select(f => Path.ChangeExtension(f, ".jpg")).Where(File.Exists).ToList())
            if (!files.Contains(jpg, StringComparer.OrdinalIgnoreCase))
                files.Add(jpg);

        report.ReportPdfUrl = _storage.Upload(report.ReportNo, report.ReportTime ?? DateTime.Now, files);
    }

    /// <summary>把报告 URL（ReportUrlPrefix 下）或本地路径解析成本地文件。</summary>
    private string? ResolveLocalFile(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            return null;

        var reportDirectory = Environment.ExpandEnvironmentVariables(_config.ReportPhysicalPath.Trim());

        if (Uri.TryCreate(item, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            var prefix = _config.ReportUrlPrefix.TrimEnd('/') + "/";
            if (!uri.AbsoluteUri.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return null;

            var relative = Uri.UnescapeDataString(uri.AbsoluteUri.Substring(prefix.Length))
                .Replace('/', Path.DirectorySeparatorChar);
            return Path.GetFullPath(Path.Combine(reportDirectory, relative));
        }

        return Path.GetFullPath(Environment.ExpandEnvironmentVariables(item));
    }
}
