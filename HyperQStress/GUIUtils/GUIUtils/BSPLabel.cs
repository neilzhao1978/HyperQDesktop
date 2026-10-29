using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPLabel : Label
	{
		private bool _antiAlias = true;
		private PointF _textPostition = new PointF(0f, 0f);
		private SolidBrush _textBrush = new SolidBrush(Color.Black);
		private PointF _imagePos = new PointF(0f, 0f);
		private static Control c = new Control();
		private static Graphics _graphics = c.CreateGraphics();
		private Container components;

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

		public override Color ForeColor
		{
			get
			{
				return _textBrush.Color;
			}
			set
			{
				_textBrush.Color = value;
				base.ForeColor = value;
				Invalidate();
			}
		}

		public PointF ImagePosition
		{
			get
			{
				return _imagePos;
			}
			set
			{
				_imagePos = value;
				Invalidate();
			}
		}

		public new ContentAlignment TextAlign
		{
			get
			{
				return base.TextAlign;
			}
			set
			{
				base.TextAlign = value;
				int vAlign = 0;
				int hAlign = 0;
				switch (TextAlign)
				{
				case ContentAlignment.TopLeft:
					vAlign = 0;
					hAlign = 0;
					break;
				case ContentAlignment.TopCenter:
					vAlign = 0;
					hAlign = 1;
					break;
				case ContentAlignment.TopRight:
					vAlign = 0;
					hAlign = 2;
					break;
				case ContentAlignment.MiddleLeft:
					vAlign = 1;
					hAlign = 0;
					break;
				case ContentAlignment.MiddleCenter:
					vAlign = 1;
					hAlign = 1;
					break;
				case ContentAlignment.MiddleRight:
					vAlign = 1;
					hAlign = 2;
					break;
				case ContentAlignment.BottomLeft:
					vAlign = 2;
					hAlign = 0;
					break;
				case ContentAlignment.BottomCenter:
					vAlign = 2;
					hAlign = 1;
					break;
				case ContentAlignment.BottomRight:
					vAlign = 2;
					hAlign = 2;
					break;
				}
				SizeF textSize = _graphics.MeasureString(Text, Font);
				_textPostition.X = 0f;
				switch (hAlign)
				{
				case 1:
					_textPostition.X = (float)((double)base.Width / 2.0 - (double)textSize.Width / 2.0);
					break;
				case 2:
					_textPostition.X = (float)base.Width - textSize.Width;
					break;
				}
				_textPostition.Y = 0f;
				switch (vAlign)
				{
				case 1:
					_textPostition.Y = (float)((double)base.Height / 2.0 - (double)textSize.Height / 2.0);
					break;
				case 2:
					_textPostition.Y = (float)base.Height - textSize.Height;
					break;
				}
				Invalidate();
			}
		}

		// Drawn as a plain Label (DialogLayout): the own painting places the text only when the
		// text or alignment changes, not when a layout resizes the label.
		public bool SystemLook { get; set; }

		public BSPLabel()
		{
			InitializeComponent();
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			base.TextChanged += new System.EventHandler(BSPLabel_TextChanged);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (SystemLook)
			{
				base.OnPaint(e);
				return;
			}
			if (_antiAlias)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				e.Graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			if (base.Image != null)
			{
				e.Graphics.DrawImage(base.Image, _imagePos);
			}
			e.Graphics.DrawString(Text, Font, _textBrush, _textPostition);
		}

		private void BSPLabel_TextChanged(object sender, EventArgs e)
		{
			TextAlign = TextAlign;
		}
	}
}
