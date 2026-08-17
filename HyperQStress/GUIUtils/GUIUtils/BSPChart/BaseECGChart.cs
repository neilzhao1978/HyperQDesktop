using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils.BSPChart
{
	public abstract class BaseECGChart : BaseChart
	{
		private bool _showZoomCursor;
		protected int _pointsBySec = 250;
		protected Size _monitorSize;
		protected Size _monitorResolution;
		protected bool _initNumPoints;
		private float xScale = 2f;
		private float yScale = 2f;

		public virtual int NumberOfPointsByTime
		{
			set
			{
				_pointsBySec = value;
				_initNumPoints = true;
				CalculateAxisXLimits();
			}
		}

		protected new ECGGridBackground Background
		{
			get
			{
				return (ECGGridBackground)base.Background;
			}
			set
			{
				base.Background = value;
			}
		}

		public int MaxNumberOfPointsAtMinimunScale => (int)((float)base.Width * XScaleFactor * xScale);
		public bool InitNumPoints => _initNumPoints;

		public virtual float XScale
		{
			get
			{
				return xScale;
			}
			set
			{
				if (xScale != value)
				{
					xScale = value;
					CalculateAxisXLimits();
					Invalidate();
				}
			}
		}

		public virtual float YScale
		{
			get
			{
				return yScale;
			}
			set
			{
				if (yScale != value)
				{
					yScale = value;
					CalculateAxisYLimits();
					Invalidate();
				}
			}
		}

		protected float XScaleFactor
		{
			get
			{
				float pixelsPerSecond = 12.5f * xScale * (float)_monitorResolution.Width / (float)_monitorSize.Width;
				return (float)_pointsBySec / pixelsPerSecond;
			}
		}

		protected float YScaleFactor
		{
			get
			{
				float pixelsPerMillivolt = 5f * yScale * (float)_monitorResolution.Height / (float)_monitorSize.Height;
				return 1f / pixelsPerMillivolt;
			}
		}

		public bool ShowZoomCursor
		{
			get
			{
				return _showZoomCursor;
			}
			set
			{
				if (_showZoomCursor != value)
				{
					_showZoomCursor = value;
					if (value)
					{
						Bitmap zoomCursorBitmap = Resource.Cursor_moz_zoom_in;
						Cursor = new Cursor(zoomCursorBitmap.GetHicon());
					}
					else
					{
						Cursor = Cursors.Default;
					}
				}
			}
		}

		public BaseECGChart()
		{
			Background = new ECGGridBackground();
			_monitorResolution = MonitorUtils.GetResolution();
			_monitorSize = MonitorUtils.GetMonitorSize();
		}

		public int GetNumberOfPointsByTime()
		{
			return _pointsBySec;
		}

		public override void ResizeChart()
		{
			Background.Size = base.Size;
			base.ResizeChart();
		}
	}
}
