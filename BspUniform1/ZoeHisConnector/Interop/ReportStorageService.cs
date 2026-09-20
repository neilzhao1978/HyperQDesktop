using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ZoeHisConnector.Interop;

/// <summary>
/// 报告存储中心上传，见说明书 v2.4「报告上传存储中心」：
/// 报告审核后先把 PDF / JPG（jpg 优先）放到
/// \\服务器地址\报告存储中心\模态\yyyyMMdd\报告号\报告文件
/// 再把该路径通过检查报告推送服务的 reportPdfurl 节点送给集成平台。
/// </summary>
public class ReportStorageService
{
    private readonly ReportStorageOptions _options;

    public ReportStorageService(ReportStorageOptions options)
    {
        _options = options;
    }

    /// <summary>上传一份或多份报告文件，返回应写入 reportPdfurl 的路径。</summary>
    public string Upload(string reportNo, DateTime reportDate, params string[] localFiles) =>
        Upload(reportNo, reportDate, (IEnumerable<string>)localFiles);

    /// <summary>上传一份或多份报告文件，返回应写入 reportPdfurl 的路径。</summary>
    public string Upload(string reportNo, DateTime reportDate, IEnumerable<string> localFiles)
    {
        if (!_options.Enabled)
            return string.Empty;

        if (string.IsNullOrWhiteSpace(reportNo))
            throw new InteropException("ReportStorage", "上传报告必须提供报告号。");

        var root = _options.GetResolvedRootUnc();
        if (string.IsNullOrWhiteSpace(root))
            throw new InteropException("ReportStorage", "未配置报告存储中心根目录（Interop.ReportStorage.RootUnc）。");

        var files = localFiles
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Select(Path.GetFullPath)
            .ToList();

        if (files.Count == 0)
            throw new InteropException("ReportStorage", "没有需要上传的报告文件。");

        var missing = files.FirstOrDefault(f => !File.Exists(f));
        if (missing is not null)
            throw new InteropException("ReportStorage", "报告文件不存在：" + missing);

        var targetDir = Path.Combine(
            root,
            _options.Modality,
            reportDate.ToString("yyyyMMdd"),
            reportNo);

        var uploaded = new List<string>();

        using (Connect(root))
        {
            Directory.CreateDirectory(targetDir);

            foreach (var file in files)
            {
                var target = Path.Combine(targetDir, Path.GetFileName(file));
                File.Copy(file, target, overwrite: true);
                uploaded.Add(target);
            }
        }

        return Preferred(uploaded);
    }

    /// <summary>jpg 优先：同时上传 PDF 和 JPG 时，推送 JPG 的地址。</summary>
    private string Preferred(IReadOnlyList<string> uploaded)
    {
        if (uploaded.Count == 0)
            return string.Empty;

        var wanted = _options.PreferJpg
            ? new[] { ".jpg", ".jpeg", ".pdf" }
            : new[] { ".pdf", ".jpg", ".jpeg" };

        foreach (var ext in wanted)
        {
            var hit = uploaded.FirstOrDefault(
                f => string.Equals(Path.GetExtension(f), ext, StringComparison.OrdinalIgnoreCase));
            if (hit is not null)
                return hit;
        }

        return uploaded[0];
    }

    /// <summary>
    /// 需要账号时先建立 UNC 连接；不需要账号（或非 Windows 共享）时返回一个空作用域。
    /// </summary>
    private IDisposable Connect(string root)
    {
        var user = _options.GetResolvedUserName();
        if (string.IsNullOrWhiteSpace(user))
            return NullScope.Instance;

        return new UncConnection(root, user, _options.GetResolvedPassword());
    }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();
        public void Dispose() { }
    }

    /// <summary>
    /// 用 WNetAddConnection2 临时映射共享，Dispose 时断开。
    /// 口令只在内存里停留，不落盘。
    /// </summary>
    private sealed class UncConnection : IDisposable
    {
        private readonly string _root;
        private bool _connected;

        public UncConnection(string root, string user, string password)
        {
            _root = root.TrimEnd('\\');

            var resource = new NetResource
            {
                Scope = 2,           // RESOURCE_GLOBALNET
                ResourceType = 1,    // RESOURCETYPE_DISK
                DisplayType = 3,     // RESOURCEDISPLAYTYPE_SHARE
                Usage = 1,           // RESOURCEUSAGE_CONNECTABLE
                RemoteName = _root
            };

            // 已经连过同一共享时会返回 ERROR_SESSION_CREDENTIAL_CONFLICT(1219)，
            // 说明当前会话已有凭据，直接复用即可。
            var result = WNetAddConnection2(resource, password, user, 0);
            if (result == 0)
                _connected = true;
            else if (result != 1219)
                throw new InteropException("ReportStorage",
                    $"连接报告存储中心 {_root} 失败：{new Win32Exception(result).Message}");
        }

        public void Dispose()
        {
            if (!_connected)
                return;

            _connected = false;
            WNetCancelConnection2(_root, 0, true);
        }

        [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
        private static extern int WNetAddConnection2(
            NetResource netResource, string? password, string? username, int flags);

        [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
        private static extern int WNetCancelConnection2(string name, int flags, bool force);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private sealed class NetResource
        {
            public int Scope;
            public int ResourceType;
            public int DisplayType;
            public int Usage;
            public string? LocalName;
            public string? RemoteName;
            public string? Comment;
            public string? Provider;
        }
    }
}
