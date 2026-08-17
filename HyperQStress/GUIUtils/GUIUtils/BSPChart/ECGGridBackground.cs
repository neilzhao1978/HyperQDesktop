using System.Drawing;

namespace GUIUtils.BSPChart
{
	public class ECGGridBackground : Background
	{
		public static Color BORDER_COLOR = Color.FromArgb(160, 160, 160);

		public static Color MINOR_AXIS_COLOR = Color.FromArgb(254, 231, 221);

		public static Color MAJOR_AXIS_COLOR = Color.FromArgb(253, 206, 187);

		private Color _borderColor = BORDER_COLOR;

		private Color _minorAxisColor = MINOR_AXIS_COLOR;

		private Color _majorAxisColor = MAJOR_AXIS_COLOR;

		private int _borderWidth = 2;

		private bool _borderRounded = true;

		private Size _size = new Size(0, 0);

		private Size _monitorSize;

		private Size _monitorResolution;

		private bool _redrawImage = true;

		private Image _backImage;

		public Size Size
		{
			get
			{
				if (_backImage != null)
				{
					return _backImage.Size;
				}
				return _size;
			}
			set
			{
				if (_size != value)
				{
					_size = value;
					_redrawImage = true;
				}
			}
		}

		public Color MajorAxisColor
		{
			get
			{
				return _majorAxisColor;
			}
			set
			{
				if (_majorAxisColor != value)
				{
					_majorAxisColor = value;
					_redrawImage = true;
				}
			}
		}

		public Color MinorAxisColor
		{
			get
			{
				return _minorAxisColor;
			}
			set
			{
				if (_minorAxisColor != value)
				{
					_minorAxisColor = value;
					_redrawImage = true;
				}
			}
		}

		public Color BorderColor
		{
			get
			{
				return _borderColor;
			}
			set
			{
				if (_borderColor != value)
				{
					_borderColor = value;
					_redrawImage = true;
				}
			}
		}

		public Image BackImage
		{
			get
			{
				return _backImage;
			}
			set
			{
				_backImage = value;
				_redrawImage = true;
			}
		}

		public int BorderWidth
		{
			get
			{
				return _borderWidth;
			}
			set
			{
				if (_borderWidth != value)
				{
					_borderWidth = value;
					_redrawImage = true;
				}
			}
		}

		public bool BorderRounded
		{
			get
			{
				return _borderRounded;
			}
			set
			{
				if (_borderRounded != value)
				{
					_borderRounded = value;
					_redrawImage = true;
				}
			}
		}

		public ECGGridBackground()
		{
			_monitorResolution = MonitorUtils.GetResolution();
			_monitorSize = MonitorUtils.GetMonitorSize();
		}

		public override void Draw(Graphics g, Rectangle viewRect)
		{
			if (!((viewRect.Width == 0) | (viewRect.Height == 0)))
			{
				if (_redrawImage)
				{
					DrawBackgroundImage();
				}
				g.DrawImage(_backImage, viewRect, viewRect, GraphicsUnit.Pixel);
			}
		}

		private void DrawBackgroundImage()
		{
			if (_backImage != null)
			{
				_backImage.Dispose();
			}
			PointF resolution = new PointF((float)_monitorResolution.Width * 1f / (float)_monitorSize.Width, (float)_monitorResolution.Height * 1f / (float)_monitorSize.Height);
			_backImage = new Bitmap(_size.Width, _size.Height);
			ExtendedGraphics extendedGraphics = new ExtendedGraphics(Graphics.FromImage(_backImage));
			if (_borderRounded)
			{
				extendedGraphics.DrawRoundedECGGrid(_color, _borderColor, BorderWidth, _majorAxisColor, _minorAxisColor, new Rectangle(0, 0, _size.Width, _size.Height), resolution);
			}
			else
			{
				extendedGraphics.DrawECGGrid(_color, _borderColor, BorderWidth, _majorAxisColor, _minorAxisColor, new Rectangle(0, 0, _size.Width, _size.Height), resolution);
			}
			_redrawImage = false;
		}
	}
}
