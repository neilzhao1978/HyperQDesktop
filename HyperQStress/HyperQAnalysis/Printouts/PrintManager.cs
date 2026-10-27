using System;
using System.Drawing.Printing;
using System.IO;
using System.Printing;
using System.Reflection;
using System.Windows.Forms;
using log4net;

namespace HyperQAnalysis.Printouts
{
	public class PrintManager
	{
		private class PrintControllerHolder
		{
			private PrintController _currController;
			private PrintController _defaultController;

			public PrintController CurrentController
			{
				get
				{
					return _currController;
				}
				set
				{
					_currController = value;
				}
			}

			public PrintControllerHolder()
			{
				_defaultController = new StandardPrintController();
				_currController = _defaultController;
			}

			public void ResetToDefault()
			{
				_currController = _defaultController;
			}
		}

		private static readonly ILog _log;

		// Longest the print path waits for the ENS lookup; it is bounded by the lookup's own
		// connect and command timeouts anyway.
		public const int ENS_WAIT_SECONDS = 15;

		private static PrintControllerHolder _printControllerHolder;
		private static IPrintPlugin _plugin;
		protected BasePrintForm _printForm;

		public static bool DefaultPrinterOffline
		{
			get
			{
				try
				{
					return new LocalPrintServer().DefaultPrintQueue?.IsOffline ?? false;
				}
				catch (Exception ex)
				{
					_log.Error("Error getting printer", ex);
					return false;
				}
			}
		}

		public static PrintController CurrentPrintController
		{
			get
			{
				return _printControllerHolder.CurrentController;
			}
			set
			{
				_printControllerHolder.CurrentController = value;
			}
		}

		public static void ResetPrintController()
		{
			_printControllerHolder.ResetToDefault();
		}

		public virtual int GetNumOfPagesToPrint()
		{
			return 1;
		}

		public virtual int Execute(BasePrintForm printForm, bool landscape, int pageCount, int totalNumReport, HyperQWin appWin, PrintController controller)
		{
			// The printout's header shows the ENS values (hospital, department, visit numbers),
			// which a background lookup fetches when the test is opened. It is normally long
			// done by now; a print right after opening waits a moment for it.
			TestManager.GetInstance().WaitForEnsExam(TimeSpan.FromSeconds(ENS_WAIT_SECONDS));
			try
			{
				_printForm = printForm;
				printForm.UpdateComponents(appWin);
				PostPopulateData(printForm);
			}
			catch (Exception populateEx)
			{
				_log.Error(populateEx);
			}
			try
			{
				IPrintPlugin plugin = LoadPlugin();
				if (plugin != null)
				{
					PrintForm pluginPrintForm = new PrintForm(printForm, landscape, pageCount, totalNumReport, controller);
					if (Array.IndexOf(Environment.GetCommandLineArgs(), "-p") >= 0)
					{
						plugin.AutoPrint(pluginPrintForm);
					}
					else
					{
						plugin.Show(pluginPrintForm);
					}
				}
				else
				{
					MessageBox.Show("Plugin load failed: no IPrintPlugin implementation found in PrintPlugin.dll.");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Plugin load failed: " + ex.Message);
			}
			return 1;
		}

		// Headless counterpart of Execute for HyperQReportCli: the same plugin, but the report
		// goes into the given Excel/PDF files with no window. See IPrintPlugin.ExportReport.
		public static bool ExportReport(PrintForm hostPrintForm, string excelOutputPath, string pdfOutputPath)
		{
			IPrintPlugin plugin = LoadPlugin();
			if (plugin == null)
			{
				throw new InvalidOperationException("No IPrintPlugin implementation found in PrintPlugin.dll");
			}
			return plugin.ExportReport(hostPrintForm, excelOutputPath, pdfOutputPath);
		}

		private static IPrintPlugin LoadPlugin()
		{
			if (_plugin == null)
			{
				Assembly pluginAssembly = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PrintPlugin.dll"));
				foreach (Type exportedType in pluginAssembly.GetExportedTypes())
				{
					if (typeof(IPrintPlugin).IsAssignableFrom(exportedType) && exportedType.IsClass && !exportedType.IsAbstract)
					{
						_plugin = (IPrintPlugin)Activator.CreateInstance(exportedType);
						break;
					}
				}
			}
			return _plugin;
		}

		public PrintForm GetPrintForm(BasePrintForm printForm, bool landscape, int pageCount, int totalNumReport, HyperQWin appWin, PrintController controller)
		{
			_printForm = printForm;
			printForm.UpdateComponents(appWin);
			PostPopulateData(printForm);
			return new PrintForm(printForm, landscape, pageCount, totalNumReport, controller);
		}

		public virtual void PostPopulateData(BasePrintForm printForm)
		{
		}

		static PrintManager()
		{
			_log = LogManager.GetLogger(typeof(PrintManager));
			_printControllerHolder = new PrintControllerHolder();
		}
	}
}
