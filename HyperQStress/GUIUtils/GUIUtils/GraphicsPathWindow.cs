using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GUIUtils
{
	public abstract class GraphicsPathWindow : Form
	{
		private static readonly Color DEFAULT_TOP_COLOR = Color.FromArgb(235, 238, 239);
		private static readonly Color DEFAULT_BOTTON_COLOR = Color.FromArgb(215, 219, 222);
		private Color _borderColor;
		private Pen _borderStyle;
		private Pen _borderStyleIntern;
		private Color _backTopColor = DEFAULT_TOP_COLOR;
		private Color _backBottonColor = DEFAULT_BOTTON_COLOR;
		private Brush _backStyle;
		private GraphicsPath _path;

		[Browsable(false)]
		public new FormBorderStyle FormBorderStyle
		{
			get
			{
				return base.FormBorderStyle;
			}
			set
			{
				base.FormBorderStyle = value;
			}
		}

		[Description("Specifies which System.Drawing.Color will be used to render the border.")]
		[Category("Appearance")]
		public virtual Color BorderColor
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
					OnBorderColorChanged(new EventArgs());
				}
			}
		}

		[Description("Specifies which System.Drawing.Color will be used to render the border.")]
		[Category("Appearance")]
		public virtual Color BackColorBotton
		{
			get
			{
				return _backBottonColor;
			}
			set
			{
				if (_backBottonColor != value)
				{
					_backBottonColor = value;
					if (_backBottonColor == _backTopColor)
					{
						BackStyle = null;
					}
					else
					{
						RefreshGradientBackground();
					}
					OnBackColorChanged(new EventArgs());
				}
			}
		}

		public new Color BackColor
		{
			get
			{
				return _backTopColor;
			}
			set
			{
				if (_backTopColor != value)
				{
					_backTopColor = value;
					if (_backBottonColor == _backTopColor)
					{
						BackStyle = null;
					}
					else
					{
						RefreshGradientBackground();
					}
					Invalidate();
					OnBackColorChanged(new EventArgs());
				}
			}
		}

		[Browsable(false)]
		public virtual Pen BorderStyle
		{
			get
			{
				return _borderStyle;
			}
			set
			{
				if (_borderStyle != value)
				{
					_borderStyle = value;
					_borderStyleIntern = ((value == null) ? null : ((Pen)_borderStyle.Clone()));
					if (_borderStyleIntern != null)
					{
						_borderStyleIntern.Alignment = PenAlignment.Center;
						_borderStyleIntern.Width += _borderStyleIntern.Width - 1f;
					}
					OnBorderStyleChanged(new EventArgs());
				}
			}
		}

		[Browsable(false)]
		public Brush BackStyle
		{
			get
			{
				return _backStyle;
			}
			set
			{
				if (_backStyle != value)
				{
					_backStyle = value;
					OnBackStyleChanged(new EventArgs());
				}
			}
		}

		public GraphicsPath Path
		{
			get
			{
				return GetPath(forceCalc: false);
			}
			set
			{
				SetPath(value);
			}
		}

		[Description("Occurs when the BorderColor property has changed.")]
		[Category("Property Changed")]
		public event EventHandler BorderColorChanged;

		[Description("Occurs when the BorderStyle property has changed.")]
		[Category("Property Changed")]
		public event EventHandler BorderStyleChanged;

		[Description("Occurs when the BackStyle property has changed.")]
		[Category("Property Changed")]
		public event EventHandler BackStyleChanged;

		[Description("Occurs when the border shape has changed or is recalculated.")]
		[Category("Layout")]
		public event EventHandler PathLayoutChanged;

		public GraphicsPathWindow()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
			_path = null;
			_borderColor = SystemColors.WindowFrame;
			_borderStyle = null;
			_backStyle = null;
			FormBorderStyle = FormBorderStyle.None;
		}

		public void RefreshGradientBackground()
		{
			Rectangle rect = new Rectangle(new Point(0, 0), base.Size);
			BackStyle = new LinearGradientBrush(rect, _backTopColor, _backBottonColor, 90f);
			BackgroundImage = null;
		}

		protected virtual void OnBorderColorChanged(EventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			Invalidate();
			if (this.BorderColorChanged != null)
			{
				this.BorderColorChanged(this, e);
			}
		}

		protected virtual void OnBorderStyleChanged(EventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			Invalidate();
			if (this.BorderStyleChanged != null)
			{
				this.BorderStyleChanged(this, e);
			}
		}

		protected virtual void OnBackStyleChanged(EventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			Invalidate();
			if (this.BackStyleChanged != null)
			{
				this.BackStyleChanged(this, e);
			}
		}

		protected virtual void OnPathLayoutChanged(EventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			Invalidate();
			if (this.PathLayoutChanged != null)
			{
				this.PathLayoutChanged(this, e);
			}
		}

		protected GraphicsPath PreparePath()
		{
			_path = CalculatePath(new Rectangle(Point.Empty, base.Size));
			return Path;
		}

		public abstract GraphicsPath CalculatePath(Rectangle rect);

		private void SetPath(GraphicsPath path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (_path != path)
			{
				_path = path;
				OnPathLayoutChanged(new EventArgs());
			}
		}

		public GraphicsPath GetPath(bool forceCalc)
		{
			if (forceCalc)
			{
				ResetPath();
			}
			if (_path == null)
			{
				_path = PreparePath();
				if (_path == null)
				{
					throw new InvalidOperationException();
				}
			}
			return _path;
		}

		public void ResetPath()
		{
			if (_path != null)
			{
				_path = null;
				Invalidate();
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (e != null)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				GraphicsPath path = Path;
				Graphics graphics = e.Graphics;
				base.Region = RegionFromPath(path);
				Pen pen = ((BorderStyle == null) ? new Pen(BorderColor) : _borderStyleIntern);
				Brush brush = BackStyle ?? new SolidBrush(_backTopColor);
				graphics.FillPath(brush, path);
				Image backgroundImage;
				if ((backgroundImage = BackgroundImage) != null)
				{
					Rectangle destRect = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
					Rectangle srcRect = new Rectangle(0, 0, backgroundImage.Width - 1, backgroundImage.Height - 1);
					graphics.DrawImage(backgroundImage, destRect, srcRect, GraphicsUnit.Pixel);
				}
				graphics.DrawPath(pen, path);
				base.OnPaint(e);
			}
		}

		private static Region RegionFromPath(GraphicsPath gp)
		{
			GraphicsPath clonedPath = (GraphicsPath)gp.Clone();
			clonedPath.Widen(Pens.Black);
			Region region = new Region(clonedPath);
			region.Union(gp);
			return region;
		}

		protected override void OnResize(EventArgs e)
		{
			if (BackStyle != null)
			{
				RefreshGradientBackground();
			}
			ResetPath();
			base.OnResize(e);
		}
	}
}
