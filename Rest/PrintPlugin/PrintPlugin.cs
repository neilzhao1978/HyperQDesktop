using HyperQAnalysisRest.Printouts;

namespace PrintPlugin
{
    public static class Plugin
    {
        // The form is the report format's own (REPORT_FORMAT in bsp.properties: Rprint,
        // Rprint_WH, ...; see RestReportFactories).
        public static void ShowRest(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm) {
            using (var f = CreateForm(hostPrintForm))
                f.ShowDialog();
        }

        // Headless 保存PDF (HyperQReportRestCli): Excel report + PDF to the given paths, no window.
        public static bool ExportReport(PrintForm hostPrintForm, string excelOutputPath, string pdfOutputPath)
        {
            using (var f = CreateForm(hostPrintForm))
                return f.ExportReport(excelOutputPath, pdfOutputPath);
        }

        public static void AutoPrint(PrintForm hostPrintForm)
        {
            using (var f = CreateForm(hostPrintForm))
                f.AutoPrint();
        }

        private static RestMedicalAnalysisForm CreateForm(PrintForm hostPrintForm)
        {
            return RestReportFactories.FromSettings().CreateForm(hostPrintForm);
        }
    }
}
