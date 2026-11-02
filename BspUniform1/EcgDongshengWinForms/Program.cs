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

        IPacsRepository repository = CreateRepository(config);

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

    private static IPacsRepository CreateRepository(InterfaceConfig config)
    {
        return config.DatabaseProvider.Trim().ToUpperInvariant() switch
        {
            "SQLSERVER2008" => new SqlServerPacsRepository(config.GetResolvedSqlServerConnectionString()),
            "SQLSERVER2012" => new SqlServerPacsRepository(config.GetResolvedSqlServerConnectionString()),
            _ => new SqlServerPacsRepository(config.GetResolvedSqlServerConnectionString())
        };
    }
}
