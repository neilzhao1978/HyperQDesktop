using System.Drawing;
using System.Windows.Forms;
using log4net;

namespace GUIUtils
{
	public class MonitorUtils
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(MonitorUtils));

		private static Size _resolution;

		private static Size _size;

		public static Size GetResolution()
		{
			_ = _resolution;
			if (_resolution.Width == 0)
			{
				_resolution = new Size(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
				_log.Debug("Resolution: width - " + _resolution.Width + " height - " + _resolution.Height);
			}
			return _resolution;
		}

		public static Size GetMonitorSize()
		{
			_ = _size;
			if (_size.Width == 0)
			{
				_log.Warn("Monitor size hasn't been initiated - taking the default");
				_size = new Size(376, 300);
			}
			return _size;
		}

		public static void SetMonitorSize(Size val)
		{
			ILog log = _log;
			Size size = val;
			log.Debug("Set Monitor Size to: " + size.ToString());
			_size = val;
		}
	}
}
