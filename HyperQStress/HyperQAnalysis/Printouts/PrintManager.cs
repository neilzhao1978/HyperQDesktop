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
				Type pluginType = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PrintPlugin.dll")).GetType("PrintPlugin.Plugin");
				string methodName = ((Array.IndexOf(Environment.GetCommandLineArgs(), "-p") >= 0) ? "AutoPrint" : "Show");
				MethodInfo printMethod = ((pluginType != null) ? pluginType.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(PrintForm) }, null) : null);
				if (printMethod != null)
				{
					printMethod.Invoke(null, new object[1]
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
