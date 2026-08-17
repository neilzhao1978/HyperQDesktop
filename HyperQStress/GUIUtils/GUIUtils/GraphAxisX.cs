using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class GraphAxisX : Panel
	{
		private delegate void PaintAxisCallback(Graphics g, Point p);

		public static readonly int RESOLUTION = 10;

		private static readonly int DISPLAY_X_LABEL = 180;

		private static readonly int DIGIT_SIZE_SHIFT = 4;

		private static readonly int LABEL_SPACE = 60;

		public static readonly int[] EXPAND_AXIS = new int[2] { 600, 300 };

		private static readonly int MAX_AXIS_SIZE = 18000;

		private int _zeroAbsLoc;

		private int _dataLenPixels;

		private int _expandIndex;

		private int _endTime;

		private int _zeroStart;

		private ArrayList _positions = new ArrayList();

		private ArrayList _positionsGrid = new ArrayList();

		private ArrayList _labels = new ArrayList();

		private IContainer components;

		public int LengthPixels => base.Width;

		public int ZeroAbsLoc => _zeroAbsLoc;

		public int LengthDataPixels => _dataLenPixels;

		public int EndTime => _endTime;

		public GraphAxisX()
		{
			InitializeComponent();
			BackColor = Color.Transparent;
			Font = BSPGraph.FONT;
			ForeColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
		}

		public void SetForeColor(Color c)
		{
			ForeColor = c;
		}

		public void SetFont(Font f)
		{
			Font = f;
		}

		public void Copy(GraphAxisX c)
		{
			Init(c._zeroStart, c._endTime);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			int count = _positions.Count;
			for (int i = 0; i < count; i++)
			{
				_ = (PointF)_positions[i];
				PointF pt = (PointF)_positionsGrid[i];
				string s = (string)_labels[i];
				SizeF sizeF = e.Graphics.MeasureString(s, Font);
				e.Graphics.DrawString(s, Font, new SolidBrush(ForeColor), new PointF(pt.X - sizeF.Width / 2f, pt.Y + 5f));
				e.Graphics.DrawLine(new Pen(new SolidBrush(ForeColor)), pt, new PointF(pt.X, pt.Y + 5f));
			}
		}

		public new void Paint(Graphics g, Rectangle r)
		{
			base.Width = r.Width;
			base.Height = r.Height;
			Paint(g, r.Location);
		}

		public new void Paint(Graphics g, Point p)
		{
			if (base.InvokeRequired)
			{
				Invoke(new PaintAxisCallback(PaintAxis), g, p);
			}
			else
			{
				PaintAxis(g, p);
			}
		}

		public void PaintAxis(Graphics g, Point p)
		{
			if (_positions.Count <= 0)
			{
				Init();
			}
			ForeColor = SystemColors.ControlText;
			int count = _positions.Count;
			for (int i = 0; i < count; i++)
			{
				PointF pointF = (PointF)_positions[i];
				PointF point = new PointF((float)p.X + pointF.X, (float)p.Y + pointF.Y);
				string s = (string)_labels[i];
				g.DrawString(s, Font, new SolidBrush(ForeColor), point);
			}
		}

		public void Init()
		{
			_expandIndex = 0;
			_endTime = 0;
			_positions.Clear();
			_positionsGrid.Clear();
			_labels.Clear();
		}

		public int Init(int zeroStart, int total)
		{
			int endTime = 0;
			int expandIndex = 0;
			int num = zeroStart;
			int num2 = 0;
			while (num < total)
			{
				endTime = num;
				expandIndex = num2;
				num2 = Math.Min(num2, EXPAND_AXIS.Length - 1);
				int num3 = EXPAND_AXIS[num2];
				num2++;
				num += num3;
				if (num >= total || num >= MAX_AXIS_SIZE)
				{
					break;
				}
			}
			_endTime = endTime;
			_expandIndex = expandIndex;
			return Init(zeroStart);
		}

		public float[] GetXPositions()
		{
			List<float> list = new List<float>();
			foreach (PointF position in _positions)
			{
				list.Add(position.X);
			}
			return list.ToArray();
		}

		public int Init(int zeroStart)
		{
			_positions.Clear();
			_positionsGrid.Clear();
			_labels.Clear();
			_zeroStart = zeroStart;
			if (_endTime == 0 || zeroStart < 0)
			{
				_endTime = zeroStart;
				_expandIndex = 0;
			}
			_expandIndex = Math.Min(_expandIndex, EXPAND_AXIS.Length - 1);
			int num = EXPAND_AXIS[_expandIndex];
			_expandIndex++;
			_endTime += num;
			if (zeroStart >= 0)
			{
				double num2 = (double)base.Width / (double)_endTime;
				PointF pointF = new PointF(0f, 0f);
				double num3;
				for (num3 = zeroStart; num3 < (double)_endTime; num3 += 1.0)
				{
					pointF.X = (float)(num2 * num3);
					pointF.Y = 0f;
					double num4 = num3 - (double)zeroStart;
					if ((double)((int)(num4 / (double)DISPLAY_X_LABEL) * DISPLAY_X_LABEL) == num4)
					{
						num4 /= 60.0;
						if (num3 == (double)zeroStart)
						{
							_zeroAbsLoc = base.Left;
							_dataLenPixels = base.Width;
						}
						_positionsGrid.Add(pointF);
						if (num4 > 9.0)
						{
							pointF.X -= DIGIT_SIZE_SHIFT * 2 + 2 + DIGIT_SIZE_SHIFT * 2;
						}
						else
						{
							pointF.X -= DIGIT_SIZE_SHIFT + DIGIT_SIZE_SHIFT * 2 + 2;
						}
						_ = LengthPixels - (int)pointF.X;
						_ = LABEL_SPACE;
						_positions.Add(pointF);
						string value = Convert.ToString(num4);
						_labels.Add(value);
					}
					num3 += 1.0;
				}
			}
			Refresh();
			return _endTime;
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
			base.SuspendLayout();
			base.Name = "HRAxisX";
			base.Size = new System.Drawing.Size(615, 14);
			base.ResumeLayout(false);
		}
	}
}
