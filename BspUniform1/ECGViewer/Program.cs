using System;
using System.IO;
using System.Windows.Forms;

using ECGConversion;

namespace ECGViewer
{
	/// <summary>
	/// ECGViewer.exe, shipped next to BspUniform1.exe. The launcher also shows the
	/// ECGViewer form in-process (HyperqRestWave), so the form must not depend on this class.
	/// </summary>
	internal static class Program
	{
		/// <summary>
		/// ECGViewer.exe [&lt;file&gt;] or ECGViewer.exe --xmlfile &lt;file&gt; (the third-party ecgview1.exe's form).
		/// </summary>
		[STAThread]
		private static void Main(string[] args)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			LoadPlugins();

			string file = null;

			for (int i = 0; i < args.Length; i++)
			{
				if (string.Equals(args[i], "--xmlfile", StringComparison.OrdinalIgnoreCase))
				{
					if (i + 1 < args.Length)
						file = args[++i];
				}
				else if (file == null)
				{
					file = args[i];
				}
			}

			Application.Run(new ECGViewer((file != null) ? new string[] { file.Trim() } : new string[0]));
		}

		/// <summary>
		/// Loads only the toolkit's format plugins (ECGCplugin*.dll). By default the toolkit tries
		/// every DLL in its folder, which in the launcher's folder means a few hundred assemblies.
		/// </summary>
		private static void LoadPlugins()
		{
			string[] plugins = new string[0];

			try
			{
				plugins = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "ECGCplugin*.dll");
			}
			catch
			{
			}

			if (plugins.Length > 0)
			{
				ECGConverter.LoadAvailablePlugins = false;

				foreach (string plugin in plugins)
					ECGConverter.AddPlugin(plugin);
			}

			ECGConverter.Instance.waitForLoadingAllPlugins();
		}
	}
}
