using System.Drawing;
using System.Drawing.Drawing2D;

namespace GUIUtils.BSPChart
{
	internal class BorderedBackground : Background
	{
		public static Color BORDER_COLOR = Color.FromArgb(88, 132, 172);

		private Color _borderColor = BORDER_COLOR;

		private int _borderWidth = 2;

		private bool _borderRounded = true;

		private Size _size = new Size(200, 200);

		private bool _visible = true;

		private Point _location = new Point(0, 0);

		private bool _redrawImage = true;

		private Image _backImage;

		public Size Size
		{
			get
			{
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
				if (_borderWidth != value && _borderWidth > 0)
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

		public bool Visible
		{
			get
			{
				return _visible;
			}
			set
			{
				_visible = value;
			}
		}

		public Point Location
		{
			get
			{
				return _location;
			}
			set
			{
				if (_location != value)
				{
					_location = value;
					_redrawImage = true;
				}
			}
		}

		public override void Draw(Graphics g, Rectangle viewRect)
		{
			if (Visible && viewRect.Width != 0 && viewRect.Height != 0)
			{
				if (_redrawImage)
				{
					DrawBackgroundImage();
				}
				g.DrawImage(_backImage, new Rectangle(_location, viewRect.Size), viewRect, GraphicsUnit.Pixel);
			}
		}

		private void DrawBackgroundImage()
		{
			if (_backImage != null)
			{
				_backImage.Dispose();
			}
			_backImage = new Bitmap(_size.Width, _size.Height);
			Graphics graphics = Graphics.FromImage(_backImage);
			ExtendedGraphics extendedGraphics = new ExtendedGraphics(graphics);
			Rectangle rect = new Rectangle(0, 0, _size.Width, _size.Height);
			graphics.FillRectangle(new SolidBrush(Color.Transparent), rect);
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			if (_borderRounded)
			{
				float num = ((float)_borderWidth - 1f) / 2f;
				RectangleF rectangleF = new RectangleF((float)rect.Left + num, (float)rect.Top + num, rect.Width - _borderWidth, rect.Height - _borderWidth);
				extendedGraphics.DrawRoundRectangle(new Pen(_borderColor, _borderWidth), rectangleF.Left, rectangleF.Top, rectangleF.Width, rectangleF.Height, 8f);
			}
			else
			{
				graphics.DrawRectangle(new Pen(_borderColor, _borderWidth), 0, 0, rect.Width - 1, rect.Height - 1);
			}
			_redrawImage = false;
		}
	}
}
