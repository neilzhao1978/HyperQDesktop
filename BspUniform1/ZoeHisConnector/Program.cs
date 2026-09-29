using ZoeHisConnector.Forms;
using ZoeHisConnector.Interop;
using ZoeHisConnector.Models;
using ZoeHisConnector.Repositories;
using ZoeHisConnector.Services;

namespace ZoeHisConnector;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var config = InterfaceConfig.Load("appsettings.json");

        // 互联互通联调窗口，只在带 --interop-test 时启动，主界面保持与东昇版一致。
        if (args.Any(a => a.Equals("--interop-test", StringComparison.OrdinalIgnoreCase)))
        {
            Application.Run(new FrmInteropTest(config.Interop));
            return;
        }

        // 单实例：两个实例共用本地库和同一批申请单会导致重复登记 / 重复发报告。
        using var singleInstance = new Mutex(initiallyOwned: true, @"Local\ZoeHisConnector.SingleInstance", out var isFirstInstance);
        if (!isFirstInstance)
        {
            MessageBox.Show("ZoeHisConnector 已在运行，请勿重复启动。", "提示");
            return;
        }

        // 业务数据来自智业集成平台 WebService；本地内嵌 SQLite 只做患者 / 申请单 / 状态的留存与离线兜底。
        var localDb = new Data.LocalDb(config.GetResolvedLocalDbPath());
        localDb.MigrateLegacyState(Path.Combine(AppContext.BaseDirectory, "interop-state.json"));
        localDb.PurgeOlderThan(config.LocalDbRetentionDays);

        var interopClient = new InteropClient(config.Interop);
        IPacsRepository repository = new InteropPacsRepository(interopClient, config, localDb);

        var registerService = new RegisterStatusService(repository);
        var reportFileService = new ReportFileService(config, interopClient.ReportStorage);
        var resultUploadService = new ResultUploadService(repository);
        var syncService = new InterfaceSyncService(
            config,
            repository,
            registerService,
            reportFileService,
            resultUploadService);

        Application.Run(new FrmPacsWorklist(syncService, config));
    }
}
