using System;
using System.Windows.Forms;

namespace LicenseGenerator
{
	// Internal B.S.P. tool: generates the product key the analyzer's license
	// dialog (许可证) accepts for a given machine id. See README.md for the
	// key format and KeyGenerator.cs for the encoding.
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());
		}
	}
}
