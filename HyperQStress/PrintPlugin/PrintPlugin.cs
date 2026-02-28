using HyperQAnalysis.Printouts;


namespace PrintPlugin
{
    public static class Plugin
    {
        // Called by the host program to show the form
        public static void Show(PrintForm hostPrintForm)
        {
            using (var f = new MedicalAnalysisForm(hostPrintForm))
                f.ShowDialog();
        }

        public static void AutoPrint(PrintForm hostPrintForm)
        {
            using (var f = new MedicalAnalysisForm(hostPrintForm))
                f.AutoPrint();
        }

        public static void ShowRest(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm) {
            using (var f = new RestMedicalAnalysisForm(hostPrintForm))
                f.ShowDialog();
        }
    }
}
