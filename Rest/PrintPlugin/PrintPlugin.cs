
using HyperQAnalysisRest.Printouts;

namespace PrintPlugin
{
    public static class Plugin
    {
        public static void ShowRest(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm) {
            using (var f = new RestMedicalAnalysisForm(hostPrintForm))
                f.ShowDialog();
        }

        public static void AutoPrint(PrintForm hostPrintForm)
        {
            using (var f = new RestMedicalAnalysisForm(hostPrintForm))
                f.AutoPrint();
        }
    }
}
