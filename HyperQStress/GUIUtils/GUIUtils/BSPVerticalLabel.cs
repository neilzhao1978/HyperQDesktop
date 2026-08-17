using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPVerticalLabel : Label
	{
		private bool _leftDirection = true;
		private bool _antiAlias = true;
		private Container components;

		[Browsable(true)]
		[Category("Appearance")]
		[Description("Direction of the text")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool LeftDirection
		{
			get
			{
				return _leftDirection;
			}
			set
			{
				_leftDirection = value;
				Refresh();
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
				if (_antiAlias != value)
				{
					_antiAlias = value;
					Invalidate();
				}
			}
		}

		public BSPVerticalLabel()
		{
			AutoSize = false;
			int originalWidth = base.Width;
			base.Width = base.Height;
			base.Height = originalWidth;
			InitializeComponent();
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
		}

		private PointF PositionOfText(int Width, int Height, SizeF size)
		{
			PointF result = new PointF(0f, 0f);
			StringAlignment hAlign = BSPControlFunctions.ConvertToHorAlign(TextAlign);
			StringAlignment vAlign = BSPControlFunctions.ConvertToVertAlign(TextAlign);
			float x;
			switch (hAlign)
			{
			default:
				x = 0f;
				break;
			case StringAlignment.Far:
				x = (float)Width - size.Width;
				break;
			case StringAlignment.Center:
				x = (float)(Width / 2) - size.Width / 2f;
				break;
			}
			result.X = x;
			float y;
			switch (vAlign)
			{
			default:
				y = 0f;
				break;
			case StringAlignment.Far:
				y = (float)Height - size.Height;
				break;
			case StringAlignment.Center:
				y = (float)(Height / 2) - size.Height / 2f;
				break;
			}
			result.Y = y;
			return result;
		}

		private PointF PositionOfText(int Width, int Height, SizeF size, int numLines, int numLine)
		{
			SizeF totalSize = size;
			totalSize.Height = size.Height * (float)numLines;
			PointF result = PositionOfText(Width, Height, totalSize);
			result.Y += size.Height * (float)numLine;
			return result;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (e == null || e.Graphics == null)
			{
				return;
			}
			Graphics graphics = e.Graphics;
			if (_antiAlias)
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			base.OnPaintBackground(e);
			if (_leftDirection)
			{
				graphics.TranslateTransform(base.Width, 0f);
			}
			else
			{
				graphics.TranslateTransform(0f, base.Height);
			}
			graphics.RotateTransform(_leftDirection ? 90 : 270);
			SizeF size = graphics.MeasureString(Text, Font);
			if (size.Width <= (float)base.Height)
			{
				PointF pointF = PositionOfText(base.Height, base.Width, size);
				graphics.DrawString(Text, Font, new SolidBrush(ForeColor), pointF.X, pointF.Y);
				return;
			}
			string[] words = Text.Split(' ');
			for (int i = 0; i < words.Length; i++)
			{
				SizeF wordSize = graphics.MeasureString(words[i], Font);
				PointF pointF2 = PositionOfText(base.Height, base.Width, wordSize, words.Length, i);
				graphics.DrawString(words[i], Font, new SolidBrush(ForeColor), pointF2.X, pointF2.Y);
			}
		}

		public new void Paint(Point p, Graphics g)
		{
			new Rectangle(p.X, p.Y, base.Width, base.Height);
			Bitmap bitmap = new Bitmap(base.Width, base.Height, PixelFormat.Format24bppRgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.White);
			Rectangle rect = new Rectangle(p, new Size(bitmap.Width, bitmap.Height));
			graphics.TranslateTransform(0f, base.Height);
			graphics.RotateTransform(270f);
			SizeF size = graphics.MeasureString(Text, Font);
			if (size.Width <= (float)base.Height)
			{
				PointF pointF = PositionOfText(base.Height, base.Width, size);
				graphics.DrawString(Text, Font, new SolidBrush(ForeColor), pointF.X, pointF.Y);
			}
			else
			{
				string[] words = Text.Split(' ');
				for (int i = 0; i < words.Length; i++)
				{
					SizeF wordSize = g.MeasureString(words[i], Font);
					PointF pointF2 = PositionOfText(base.Height, base.Width, wordSize, words.Length, i);
					graphics.DrawString(words[i], Font, new SolidBrush(ForeColor), pointF2.X, pointF2.Y);
				}
			}
			g.DrawImage(bitmap, rect);
		}
	}
}
