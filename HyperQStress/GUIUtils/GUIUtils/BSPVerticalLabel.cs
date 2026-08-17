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
			int num = base.Width;
			base.Width = base.Height;
			base.Height = num;
			InitializeComponent();
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
		}

		private PointF PositionOfText(int Width, int Height, SizeF size)
		{
			PointF result = new PointF(0f, 0f);
			StringAlignment stringAlignment = BSPControlFunctions.ConvertToHorAlign(TextAlign);
			StringAlignment stringAlignment2 = BSPControlFunctions.ConvertToVertAlign(TextAlign);
			float num;
			switch (stringAlignment)
			{
			default:
				num = 0f;
				break;
			case StringAlignment.Far:
				num = (float)Width - size.Width;
				break;
			case StringAlignment.Center:
				num = (float)(Width / 2) - size.Width / 2f;
				break;
			}
			result.X = num;
			float num2;
			switch (stringAlignment2)
			{
			default:
				num2 = 0f;
				break;
			case StringAlignment.Far:
				num2 = (float)Height - size.Height;
				break;
			case StringAlignment.Center:
				num2 = (float)(Height / 2) - size.Height / 2f;
				break;
			}
			result.Y = num2;
			return result;
		}

		private PointF PositionOfText(int Width, int Height, SizeF size, int numLines, int numLine)
		{
			SizeF size2 = size;
			size2.Height = size.Height * (float)numLines;
			PointF result = PositionOfText(Width, Height, size2);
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
			string[] array = Text.Split(' ');
			for (int i = 0; i < array.Length; i++)
			{
				SizeF size2 = graphics.MeasureString(array[i], Font);
				PointF pointF2 = PositionOfText(base.Height, base.Width, size2, array.Length, i);
				graphics.DrawString(array[i], Font, new SolidBrush(ForeColor), pointF2.X, pointF2.Y);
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
				string[] array = Text.Split(' ');
				for (int i = 0; i < array.Length; i++)
				{
					SizeF size2 = g.MeasureString(array[i], Font);
					PointF pointF2 = PositionOfText(base.Height, base.Width, size2, array.Length, i);
					graphics.DrawString(array[i], Font, new SolidBrush(ForeColor), pointF2.X, pointF2.Y);
				}
			}
			g.DrawImage(bitmap, rect);
		}
	}
}
