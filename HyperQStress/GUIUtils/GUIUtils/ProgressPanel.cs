using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GUIUtils
{
	public class ProgressPanel : Panel
	{
		public static Color BACKGROUND_COLOR = Color.FromArgb(255, 239, 208);
		private int _stage;
		private Color _gradientStartColor = BACKGROUND_COLOR;
		private Color _gradientEndColor = BACKGROUND_COLOR;
		private LinearGradientMode _gradientFillMode;
		private IContainer components;

		public Color GradientStartColor
		{
			get
			{
				return _gradientStartColor;
			}
			set
			{
				_gradientStartColor = value;
			}
		}

		public Color GradientEndColor
		{
			get
			{
				return _gradientEndColor;
			}
			set
			{
				_gradientEndColor = value;
			}
		}

		public LinearGradientMode GradientFillMode
		{
			get
			{
				return _gradientFillMode;
			}
			set
			{
				_gradientFillMode = value;
			}
		}

		public int Stage
		{
			get
			{
				return _stage;
			}
			set
			{
				_stage = value;
				UpdateEndColor(_stage);
				Invalidate();
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			int fillWidth = (int)Math.Ceiling((double)base.Width / 100.0 * (double)Stage);
			if (fillWidth == 0)
			{
				fillWidth = 1;
			}
			if (fillWidth > base.Width - 4)
			{
				fillWidth = base.Width - 4;
			}
			Rectangle rect = new Rectangle(2, 2, fillWidth, base.Height - 4);
			LinearGradientBrush brush = new LinearGradientBrush(rect, GradientStartColor, GradientEndColor, GradientFillMode);
			graphics.FillRectangle(brush, rect);
			base.OnPaint(e);
		}

		private void UpdateEndColor(int progress)
		{
			Color gradientStartColor = GradientStartColor;
			byte r = gradientStartColor.R;
			byte g = GradientEndColor.G;
			byte b = GradientEndColor.B;
			int shadeStep = progress / 5;
			if (gradientStartColor.B > 10 * shadeStep)
			{
				r = (byte)(gradientStartColor.R - 3 * shadeStep);
				g = (byte)(gradientStartColor.G - 3 * shadeStep);
				b = (byte)(gradientStartColor.B - shadeStep);
			}
			else
			{
				r = (byte)(gradientStartColor.R - 20);
				g = (byte)(gradientStartColor.G - 20);
				b = (byte)(gradientStartColor.B - 10);
			}
			GradientEndColor = Color.FromArgb(r, g, b);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.ProgressPanel));
			base.SuspendLayout();
			this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			base.ResumeLayout(false);
		}
	}
}
