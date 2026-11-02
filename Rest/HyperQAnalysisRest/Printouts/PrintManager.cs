using System;
using System.Drawing.Printing;
using System.IO;
using System.Printing;
using System.Reflection;
using System.Windows.Forms;
using log4net;

namespace HyperQAnalysisRest.Printouts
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
		private static PrintControllerHolder _printControllerHolder;
		protected BasePrintForm _printForm;

		public static bool DefaultPrinterOffline
		{
			get
			{
				try
				{
					return new LocalPrintServer().DefaultPrintQueue?.IsOffline ?? false;
				}
				catch (Exception exception)
				{
					_log.Error("Error getting printer", exception);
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
			try
			{
				_printForm = printForm;
				printForm.UpdateComponents(appWin);
				PostPopulateData(printForm);
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			try
			{
				Type pluginType = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PrintPlugin.dll")).GetType("PrintPlugin.Plugin");
				string methodName = ((Array.IndexOf(Environment.GetCommandLineArgs(), "-p") >= 0) ? "AutoPrint" : "ShowRest");
				MethodInfo methodInfo = ((pluginType != null) ? pluginType.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(PrintForm) }, null) : null);
				if (methodInfo != null)
				{
					methodInfo.Invoke(null, new object[1]
					{
						new PrintForm(printForm, landscape, pageCount, totalNumReport, controller)
					});
				}
				else if (pluginType != null)
				{
					MessageBox.Show("Plugin load failed: Method '" + methodName + "' not found.");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Plugin load failed: " + ex.Message);
			}
			return 1;
		}

		// Headless counterpart of Execute for HyperQReportRestCli: PrintPlugin.Plugin.ExportReport
		// writes the Excel report and, unless pdfOutputPath is null, the same single print job
		// as 保存PDF into that PDF - no window. Bound by reflection like Execute, so the exe still
		// has no compile-time reference to the plugin. Returns false when the PDF was not produced.
		public static bool ExportReport(PrintForm hostPrintForm, string excelOutputPath, string pdfOutputPath)
		{
			Type pluginType = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PrintPlugin.dll")).GetType("PrintPlugin.Plugin");
			MethodInfo methodInfo = ((pluginType != null) ? pluginType.GetMethod("ExportReport", BindingFlags.Static | BindingFlags.Public, null, new Type[3]
			{
				typeof(PrintForm),
				typeof(string),
				typeof(string)
			}, null) : null);
			if (methodInfo == null)
			{
				throw new InvalidOperationException("PrintPlugin.dll has no PrintPlugin.Plugin.ExportReport method (outdated plugin?)");
			}
			try
			{
				return (bool)methodInfo.Invoke(null, new object[3] { hostPrintForm, excelOutputPath, pdfOutputPath });
			}
			catch (TargetInvocationException ex) when (ex.InnerException != null)
			{
				throw ex.InnerException;
			}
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
