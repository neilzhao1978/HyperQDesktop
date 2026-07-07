using EcgDongshengWinForms.Forms;
using EcgDongshengWinForms.Models;
using EcgDongshengWinForms.Repositories;
using EcgDongshengWinForms.Services;
using System.Net.Http;

namespace EcgDongshengWinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var config = InterfaceConfig.Load("appsettings.json");

        IPacsRepository repository = config.UseMockRepository
            ? new MockPacsRepository()
            : new SqlServerPacsRepository(config.ConnectionString);

        var httpClient = new HttpClient();
        var registerService = new RegisterStatusService(config, repository, httpClient);
        var reportFileService = new ReportFileService(config);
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
