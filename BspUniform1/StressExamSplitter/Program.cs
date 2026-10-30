using System;
using System.Windows.Forms;

namespace StressExamSplitter
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SplitterForm form = new SplitterForm(args.Length == 1 ? args[0] : null);
            // The window shows the exe's own icon (ApplicationIcon) instead of the default one.
            form.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Application.Run(form);
        }
    }
}
