using HyperQAnalysis.Printouts;


namespace PrintPlugin
{
    public static class Plugin
    {
        // Called by the host program to show the form. The form is the report format's own
        // (REPORT_FORMAT in bsp.properties: Sprint, Sprint_WH, ...; see StressReportFactories).
        public static void Show(PrintForm hostPrintForm)
        {
            using (var f = CreateForm(hostPrintForm))
                f.ShowDialog();
        }

        public static void AutoPrint(PrintForm hostPrintForm)
        {
            using (var f = CreateForm(hostPrintForm))
                f.AutoPrint();
        }

        // Headless 保存PDF (HyperQReportCli): Excel report + PDF to the given paths, no window.
        public static bool ExportReport(PrintForm hostPrintForm, string excelOutputPath, string pdfOutputPath)
        {
            using (var f = CreateForm(hostPrintForm))
                return f.ExportReport(excelOutputPath, pdfOutputPath);
        }

        private static MedicalAnalysisForm CreateForm(PrintForm hostPrintForm)
        {
            return StressReportFactories.FromSettings().CreateForm(hostPrintForm);
        }

        public static void ShowRest(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm) {
            using (var f = new RestMedicalAnalysisForm(hostPrintForm))
                f.ShowDialog();
        }
    }

    // Typed entry point discovered by the host's PrintManager via its IPrintPlugin
    // type scan. The static Plugin methods above are kept for the dnSpy-patched
    // deployment exes that still invoke them by reflection.
    public sealed class PluginEntry : IPrintPlugin
    {
        public void Show(PrintForm hostPrintForm)
        {
            Plugin.Show(hostPrintForm);
        }

        public void AutoPrint(PrintForm hostPrintForm)
        {
            Plugin.AutoPrint(hostPrintForm);
        }

        public bool ExportReport(PrintForm hostPrintForm, string excelOutputPath, string pdfOutputPath)
        {
            return Plugin.ExportReport(hostPrintForm, excelOutputPath, pdfOutputPath);
        }
    }
}
