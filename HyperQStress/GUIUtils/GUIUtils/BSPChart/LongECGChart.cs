using System.Drawing;
using System.Windows.Forms;
using log4net;

namespace GUIUtils.BSPChart
{
	public class LongECGChart : ECGChart
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(LongECGChart));

		private readonly BorderedBackground _frame = new BorderedBackground();

		public bool ShowFrame
		{
			get
			{
				return _frame.Visible;
			}
			set
			{
				if (_frame.Visible != value)
				{
					_frame.Visible = value;
					Invalidate();
				}
			}
		}

		public Size FrameSize
		{
			get
			{
				return _frame.Size;
			}
			set
			{
				if (_frame.Size != value)
				{
					_frame.Size = value;
					Invalidate();
				}
			}
		}

		public Point FrameLocation
		{
			get
			{
				return _frame.Location;
			}
			set
			{
				if (_frame.Location != value)
				{
					_frame.Location = value;
					Invalidate();
				}
			}
		}

		public override void Refresh()
		{
			Graphics g = CreateGraphics();
			Rectangle rectangle = new Rectangle(0, 0, base.Width, base.Height);
			base.Background.Draw(g, rectangle);
			RedrawChart(g, rectangle);
			_frame.Draw(g, rectangle);
			RefreshCaptions(g, rectangle);
			RefreshNotes(g, rectangle);
		}

		public override void ResizeChart()
		{
			base.ResizeChart();
			FrameSize = new Size(_frame.Size.Width, base.Size.Height);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (e != null && e.Graphics != null)
			{
				_frame.Draw(e.Graphics, e.ClipRectangle);
			}
		}
	}
}
