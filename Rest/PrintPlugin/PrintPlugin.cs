
using HyperQAnalysisRest.Printouts;

namespace PrintPlugin
{
    public static class Plugin
    {
        public static void ShowRest(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm) {
            using (var f = new RestMedicalAnalysisForm(hostPrintForm))
                f.ShowDialog();
        }

        // Headless 保存PDF (HyperQReportRestCli): Excel report + PDF to the given paths, no window.
        public static bool ExportReport(PrintForm hostPrintForm, string excelOutputPath, string pdfOutputPath)
        {
            using (var f = new RestMedicalAnalysisForm(hostPrintForm))
                return f.ExportReport(excelOutputPath, pdfOutputPath);
        }

        public static void AutoPrint(PrintForm hostPrintForm)
        {
            using (var f = new RestMedicalAnalysisForm(hostPrintForm))
                f.AutoPrint();
        }
    }
}
