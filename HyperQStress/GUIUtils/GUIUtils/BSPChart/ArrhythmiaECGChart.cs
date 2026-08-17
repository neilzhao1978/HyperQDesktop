using System.Drawing;

namespace GUIUtils.BSPChart
{
	public class ArrhythmiaECGChart : BaseECGChart
	{
		public static Color SIGNAL_COLOR = Color.White;

		public static Color BORDER_COLOR = Color.FromArgb(166, 190, 209);

		public static Color MAJOR_AXIS_COLOR = Color.FromArgb(174, 195, 214);

		public static Color MINOR_AXIS_COLOR = Color.FromArgb(143, 174, 199);

		public static Color CAPTION_TEXT_COLOR = Color.White;

		private int _lead;

		public int Lead
		{
			get
			{
				return _lead;
			}
			set
			{
				_lead = value;
			}
		}

		public ArrhythmiaECGChart()
		{
			base.Background.Color = Color.Transparent;
			base.Background.BorderColor = BORDER_COLOR;
			base.Background.MajorAxisColor = MAJOR_AXIS_COLOR;
			base.Background.MinorAxisColor = MINOR_AXIS_COLOR;
			base.Background.BorderRounded = true;
			XAxis item = new XAxis(base.Width);
			xAxis.Add(item);
			YAxis item2 = new YAxis(base.Height);
			yAxis.Add(item2);
			CaptionsCount(1);
			base.Captions[0].xAxis = item;
			base.Captions[0].yAxis = item2;
			base.Captions[0].Color = CAPTION_TEXT_COLOR;
			Signal item3 = new Signal
			{
				xAxis = item,
				yAxis = item2,
				Color = SIGNAL_COLOR
			};
			Series.Add(item3);
		}

		public override void Clear()
		{
			base.Clear();
			Refresh();
		}

		public override void RedrawChart(Graphics g, Rectangle r)
		{
			Series[0].Draw(g, base.ClientRectangle);
		}

		protected override void CalculateAxisXLimits()
		{
			xAxis[0].Min = 0f;
			xAxis[0].Max = (float)xAxis[0].Size * base.XScaleFactor;
			Series[0].Length = (int)xAxis[0].Max;
		}

		protected override void CalculateAxisYLimits()
		{
			yAxis[0].Max = (float)(yAxis[0].Size * 1000) * base.YScaleFactor / 2f;
			yAxis[0].Min = 0f - yAxis[0].Max;
		}

		public override void ResizeChart()
		{
			base.Captions[0].Location = new Point(base.Width - 250, 6);
			base.ResizeChart();
		}
	}
}
