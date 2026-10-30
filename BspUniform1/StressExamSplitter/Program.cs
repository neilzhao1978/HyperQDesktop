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
            Application.Run(new SplitterForm(args.Length == 1 ? args[0] : null));
        }
    }
}
