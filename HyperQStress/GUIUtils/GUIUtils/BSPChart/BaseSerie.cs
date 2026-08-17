using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils.BSPChart
{
	public abstract class BaseSerie
	{
		public static Color DATA_COLOR = Color.Black;

		private Pen _pen = new Pen(DATA_COLOR, 1.5f);

		protected XAxis _xAxis;

		protected YAxis _yAxis;

		private Cursor _selectCursor = Cursors.Hand;

		protected bool _rescaleEnabled = true;

		protected bool _visible = true;

		public Color Color
		{
			get
			{
				return _pen.Color;
			}
			set
			{
				_pen.Color = value;
			}
		}

		public abstract int Length { get; set; }

		public XAxis xAxis
		{
			get
			{
				return _xAxis;
			}
			set
			{
				if (_xAxis != null)
				{
					_xAxis.OnPropertyChange -= Rescale;
				}
				_xAxis = value;
				_xAxis.OnPropertyChange += Rescale;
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
				if (_yAxis != null)
				{
					_yAxis.OnPropertyChange -= Rescale;
				}
				_yAxis = value;
				_yAxis.OnPropertyChange += Rescale;
			}
		}

		public bool RescaleEnabled
		{
			get
			{
				return _rescaleEnabled;
			}
			set
			{
				_rescaleEnabled = value;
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

		public Cursor SelectCursor
		{
			get
			{
				return _selectCursor;
			}
			set
			{
				_selectCursor = value;
			}
		}

		protected Pen Pen => _pen;

		public BaseSerie()
		{
			Color = DATA_COLOR;
		}

		public abstract void Clear();

		public abstract void Draw(Graphics g, Rectangle ViewRect);

		protected abstract void Rescale();

		public virtual int IsOver(int x, int y)
		{
			return 0;
		}
	}
}
