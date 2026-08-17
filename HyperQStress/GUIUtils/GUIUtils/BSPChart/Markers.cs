using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GUIUtils.BSPChart
{
	public class Markers : BaseSerie
	{
		public static Color MARKER_COLOR = Color.Blue;
		private PointF[] _positions;
		private PointF[] _scaledPositionsIni;
		private PointF[] _scaledPositionsEnd;
		private int _heigth = 60;

		public override int Length
		{
			get
			{
				return _positions.Length;
			}
			set
			{
				_positions = new PointF[value];
				_scaledPositionsIni = new PointF[value];
				_scaledPositionsEnd = new PointF[value];
				Clear();
			}
		}

		public int Heigth
		{
			get
			{
				return _heigth;
			}
			set
			{
				_heigth = value;
				Rescale();
			}
		}

		public float Width
		{
			get
			{
				return base.Pen.Width;
			}
			set
			{
				base.Pen.Width = value;
			}
		}

		public Markers()
		{
			base.SelectCursor = Cursors.VSplit;
			base.Color = MARKER_COLOR;
		}

		public override void Clear()
		{
			if (_positions != null)
			{
				for (int i = 0; i < Length; i++)
				{
					_positions[i].X = 0f;
					_positions[i].Y = 0f;
				}
			}
		}

		public override void Draw(Graphics g, Rectangle ViewRect)
		{
			if (_positions == null || !_visible)
			{
				return;
			}
			g.SmoothingMode = SmoothingMode.None;
			for (int i = 0; i < Length; i++)
			{
				if (_positions[i].X != 0f)
				{
					g.DrawLine(base.Pen, _scaledPositionsIni[i], _scaledPositionsEnd[i]);
				}
			}
		}

		public void SetPosition(int index, float xPos, float yPos)
		{
			if (index < _positions.Length)
			{
				_positions[index].X = xPos;
				_positions[index].Y = yPos;
				Rescale();
			}
		}

		public PointF GetPosition(int index)
		{
			return _positions[index];
		}

		protected override void Rescale()
		{
			if (_positions != null && _rescaleEnabled)
			{
				for (int i = 0; i < _positions.Length; i++)
				{
					_scaledPositionsIni[i].X = base.xAxis.Scale(_positions[i].X);
					_scaledPositionsIni[i].Y = base.yAxis.Scale(_positions[i].Y) - (float)(_heigth / 2);
					_scaledPositionsEnd[i].X = base.xAxis.Scale(_positions[i].X);
					_scaledPositionsEnd[i].Y = base.yAxis.Scale(_positions[i].Y) + (float)(_heigth / 2);
				}
			}
		}

		public override int IsOver(int x, int y)
		{
			int markerIndex = -1;
			if (_positions != null)
			{
				for (int i = 0; i < _positions.Length; i++)
				{
					if (_scaledPositionsIni[i].X - 2f < (float)x && _scaledPositionsIni[i].X + 2f > (float)x && _scaledPositionsIni[i].Y < (float)y && _scaledPositionsEnd[i].Y > (float)y)
					{
						markerIndex = i;
						break;
					}
				}
			}
			return markerIndex;
		}
	}
}
