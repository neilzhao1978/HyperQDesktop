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
    }
}
