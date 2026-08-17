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
				PointF gridPoint = (PointF)_positionsGrid[i];
				string label = (string)_labels[i];
				SizeF labelSize = e.Graphics.MeasureString(label, Font);
				e.Graphics.DrawString(label, Font, new SolidBrush(ForeColor), new PointF(gridPoint.X - labelSize.Width / 2f, gridPoint.Y + 5f));
				e.Graphics.DrawLine(new Pen(new SolidBrush(ForeColor)), gridPoint, new PointF(gridPoint.X, gridPoint.Y + 5f));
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
				PointF position = (PointF)_positions[i];
				PointF drawPoint = new PointF((float)p.X + position.X, (float)p.Y + position.Y);
				string label = (string)_labels[i];
				g.DrawString(label, Font, new SolidBrush(ForeColor), drawPoint);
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
			int currentTime = zeroStart;
			int axisIndex = 0;
			while (currentTime < total)
			{
				endTime = currentTime;
				expandIndex = axisIndex;
				axisIndex = Math.Min(axisIndex, EXPAND_AXIS.Length - 1);
				int stepSize = EXPAND_AXIS[axisIndex];
				axisIndex++;
				currentTime += stepSize;
				if (currentTime >= total || currentTime >= MAX_AXIS_SIZE)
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
			List<float> xPositions = new List<float>();
			foreach (PointF position in _positions)
			{
				xPositions.Add(position.X);
			}
			return xPositions.ToArray();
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
			int step = EXPAND_AXIS[_expandIndex];
			_expandIndex++;
			_endTime += step;
			if (zeroStart >= 0)
			{
				double pixelsPerUnit = (double)base.Width / (double)_endTime;
				PointF point = new PointF(0f, 0f);
				double time;
				for (time = zeroStart; time < (double)_endTime; time += 1.0)
				{
					point.X = (float)(pixelsPerUnit * time);
					point.Y = 0f;
					double relativeTime = time - (double)zeroStart;
					if ((double)((int)(relativeTime / (double)DISPLAY_X_LABEL) * DISPLAY_X_LABEL) == relativeTime)
					{
						relativeTime /= 60.0;
						if (time == (double)zeroStart)
						{
							_zeroAbsLoc = base.Left;
							_dataLenPixels = base.Width;
						}
						_positionsGrid.Add(point);
						if (relativeTime > 9.0)
						{
							point.X -= DIGIT_SIZE_SHIFT * 2 + 2 + DIGIT_SIZE_SHIFT * 2;
						}
						else
						{
							point.X -= DIGIT_SIZE_SHIFT + DIGIT_SIZE_SHIFT * 2 + 2;
						}
						_ = LengthPixels - (int)point.X;
						_ = LABEL_SPACE;
						_positions.Add(point);
						string label = Convert.ToString(relativeTime);
						_labels.Add(label);
					}
					time += 1.0;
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
