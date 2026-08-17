using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GUIUtils
{
	public class Equalizer : UserControl
	{
		private readonly Image _backgroundImage = Resource._701_EQ_graph_bg;

		private readonly Image _positiveStepImage = Resource._703_EQ_size_RED;

		private readonly Image _negativeStepImage = Resource._704_EQ_size_BLUE;

		private SolidBrush _textBrushNeg = new SolidBrush(Color.White);

		private SolidBrush _textBrushPos = new SolidBrush(Color.FromArgb(252, 138, 138));

		private const int STEP = 9;

		private readonly int _maxValue = 100;

		private int _value;

		private int _negativeLimit;

		private bool _isPositive;

		public int Maximum => _maxValue;

		public bool IsPositive
		{
			get
			{
				return _isPositive;
			}
			set
			{
				_isPositive = value;
			}
		}

		public int Value
		{
			get
			{
				return _value;
			}
			set
			{
				if (_value != value)
				{
					_value = value;
					Text = _value.ToString();
					Invalidate();
				}
			}
		}

		public int NegativeLimit
		{
			get
			{
				return _negativeLimit;
			}
			set
			{
				if (_negativeLimit != value)
				{
					_negativeLimit = value;
					Invalidate();
				}
			}
		}

		public Equalizer()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
			SetStyle(ControlStyles.DoubleBuffer, value: true);
			SetStyle(ControlStyles.UserPaint, value: true);
			Font = new Font("Verdana", 8f);
			Value = 0;
			base.Paint += OnPaint;
			base.Size = _backgroundImage.Size;
		}

		private void OnPaint(object sender, PaintEventArgs e)
		{
			if (e != null && e.Graphics != null)
			{
				Rectangle rect = new Rectangle(0, 0, base.Width, base.Height);
				e.Graphics.DrawImage(_backgroundImage, rect);
				DrawSteps(e.Graphics);
				WriteValue(e.Graphics);
			}
		}

		private void WriteValue(Graphics g)
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.TextRenderingHint = TextRenderingHint.AntiAlias;
			SolidBrush brush = _textBrushNeg;
			if (IsPositive)
			{
				brush = _textBrushPos;
			}
			g.DrawString(Text, Font, brush, GextPostition(g));
		}

		private PointF GextPostition(Graphics g)
		{
			SizeF sizeF = g.MeasureString(Text, Font);
			return new PointF((float)((double)((float)base.Width - sizeF.Width) / 2.0), 2f);
		}

		private void DrawSteps(Graphics g)
		{
			int num = (int)Math.Floor((100f - (float)_value) / 5f);
			if (IsPositive)
			{
				for (int num2 = _value; num2 > _negativeLimit; num2 -= 5)
				{
					g.DrawImage(rect: new Rectangle(4, 16 + num * 9, _positiveStepImage.Width, _positiveStepImage.Height), image: _positiveStepImage);
					num++;
				}
			}
			else
			{
				for (int num3 = _value; num3 > _negativeLimit; num3 -= 5)
				{
					g.DrawImage(rect: new Rectangle(4, 16 + num * 9, _negativeStepImage.Width, _negativeStepImage.Height), image: _negativeStepImage);
					num++;
				}
			}
			for (int num4 = Math.Min(_negativeLimit, _value); num4 > 0; num4 -= 5)
			{
				g.DrawImage(rect: new Rectangle(4, 16 + num * 9, _negativeStepImage.Width, _negativeStepImage.Height), image: _negativeStepImage);
				num++;
			}
		}

		private void InitializeComponent()
		{
			base.SuspendLayout();
			this.BackColor = System.Drawing.Color.Transparent;
			base.Name = "Equalizer";
			base.ResumeLayout(false);
		}
	}
}
