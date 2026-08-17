using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GUIUtils.BSPChart
{
	public class Annotation
	{
		public static Color DEFAULT_TEXT_COLOR = Color.Black;
		public static Color NEGATIVE_COLOR = Color.FromArgb(40, 100, 160);
		public static Color POSITIVE_COLOR = Color.FromArgb(193, 43, 8);
		public static Color DEFAULT_BACK_COLOR = Color.Transparent;
		public static Font DEFAULT_FONT = new Font("Verdana", 9f, FontStyle.Bold);
		public static Point DEFAULT_POSITION = new Point(6, 6);
		public static Image ARROW_UP_BLUE = Resource._305_Up_Arrow;
		public static Image ARROW_DOWN_BLUE = Resource._305_Down_Arrow;
		public static Image ARROW_UP_RED = Resource._305_Up_Arrow_Red;
		public static Image ARROW_DOWN_RED = Resource._305_Down_Arrow_Red;
		private Image _image;
		private Rectangle _imageRect = new Rectangle(0, 0, 0, 0);
		private bool _antiAlias;
		private string _text = "";
		private Font _font = DEFAULT_FONT;
		private SolidBrush _brush = new SolidBrush(DEFAULT_TEXT_COLOR);
		private SolidBrush _backBrush = new SolidBrush(DEFAULT_BACK_COLOR);
		private Point _pos = DEFAULT_POSITION;
		private Point _scaledPos;
		private XAxis _xAxis;
		private YAxis _yAxis;
		private Control _parent;
		private Rectangle _controlRectangle;
		private bool _textCenter;
		private bool _visible = true;

		public string Text
		{
			get
			{
				return _text;
			}
			set
			{
				_text = value;
				SetLocalization();
			}
		}

		public Font Font
		{
			get
			{
				return _font;
			}
			set
			{
				_font = value;
				SetLocalization();
			}
		}

		public Color Color
		{
			get
			{
				return _brush.Color;
			}
			set
			{
				_brush.Color = value;
			}
		}

		public XAxis xAxis
		{
			get
			{
				return _xAxis;
			}
			set
			{
				_xAxis = value;
				_xAxis.OnPropertyChange += SetLocalization;
			}
		}

		public YAxis yAxis
		{
			get
			{
				return _yAxis;
			}
			set
			{
				_yAxis = value;
				_yAxis.OnPropertyChange += SetLocalization;
			}
		}

		public Point Location
		{
			get
			{
				return _pos;
			}
			set
			{
				_pos = value;
				SetLocalization();
			}
		}

		public Size Size
		{
			get
			{
				return _controlRectangle.Size;
			}
			set
			{
				_controlRectangle.Size = value;
			}
		}

		public bool TextCenter
		{
			get
			{
				return _textCenter;
			}
			set
			{
				_textCenter = value;
				SetLocalization();
			}
		}

		public bool AntiAlias
		{
			get
			{
				return _antiAlias;
			}
			set
			{
				_antiAlias = value;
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

		public Color BackColor
		{
			get
			{
				return _backBrush.Color;
			}
			set
			{
				_backBrush.Color = value;
			}
		}

		public Image Image
		{
			get
			{
				return _image;
			}
			set
			{
				_image = value;
				if (_image != null)
				{
					_imageRect.Size = _image.Size;
				}
			}
		}

		public Point ImagePosition
		{
			get
			{
				return _imageRect.Location;
			}
			set
			{
				_imageRect.Location = value;
			}
		}

		public Annotation(Control parent)
		{
			_parent = parent;
		}

		public void Draw(Graphics g, Rectangle rect)
		{
			if (_visible)
			{
				if (_antiAlias)
				{
					g.SmoothingMode = SmoothingMode.AntiAlias;
					g.TextRenderingHint = TextRenderingHint.AntiAlias;
				}
				if (_backBrush.Color != Color.Transparent)
				{
					g.FillRectangle(_backBrush, _controlRectangle);
				}
				if (_image != null)
				{
					g.DrawImage(_image, _imageRect);
				}
				if (_text != "")
				{
					g.DrawString(_text, _font, _brush, _scaledPos);
				}
			}
		}

		protected void SetLocalization()
		{
			if (_xAxis != null && _yAxis != null)
			{
				_scaledPos = new Point(_pos.X + _xAxis.Location, _pos.Y + _yAxis.Location);
			}
			_controlRectangle.Location = _scaledPos;
			if (_textCenter)
			{
				SizeF textSize = _parent.CreateGraphics().MeasureString(Text, Font);
				_scaledPos.X += (int)((double)_controlRectangle.Width / 2.0 - (double)textSize.Width / 2.0) + 1;
			}
		}

		public void SetCombinedText(string text1, Image image, string text2)
		{
			string combinedText = text1;
			Graphics parentGraphics = _parent.CreateGraphics();
			SizeF spaceSize = parentGraphics.MeasureString(" ", Font);
			SizeF text1Size = parentGraphics.MeasureString(combinedText, Font);
			_image = image;
			if (image != null)
			{
				_imageRect.Location = new Point((int)((float)_scaledPos.X + text1Size.Width), _scaledPos.Y + 2);
				_imageRect.Width = _image.Width;
				_imageRect.Height = _image.Height;
				for (int i = 0; (double)i < Math.Ceiling((float)image.Width / spaceSize.Width); i++)
				{
					combinedText += " ";
				}
			}
			Text = combinedText + text2;
		}
	}
}
