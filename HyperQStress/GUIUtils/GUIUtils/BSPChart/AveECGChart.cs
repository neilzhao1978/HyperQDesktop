using System;
using System.Drawing;
using log4net;

namespace GUIUtils.BSPChart
{
	public class AveECGChart : BaseECGChart
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(AveECGChart));

		public static short REST = 0;

		public static short CURRENT = 1;

		public static Color REST_COLOR = Color.FromArgb(38, 135, 255);

		public bool ShowRest
		{
			get
			{
				return Series[REST].Visible;
			}
			set
			{
				Series[REST].Visible = value;
			}
		}

		public Signal Rest => (Signal)Series[REST];

		public Signal Signal => (Signal)Series[CURRENT];

		public AveECGChart()
		{
			XAxis item = new XAxis(base.Width);
			xAxis.Add(item);
			YAxis item2 = new YAxis(base.Height);
			yAxis.Add(item2);
			CaptionsCount(1);
			base.Captions[0].xAxis = item;
			base.Captions[0].yAxis = item2;
			Signal item3 = new Signal
			{
				xAxis = item,
				yAxis = item2,
				Color = REST_COLOR
			};
			Series.Add(item3);
			Signal item4 = new Signal
			{
				xAxis = item,
				yAxis = item2
			};
			Series.Add(item4);
		}

		public override void RedrawChart(Graphics g, Rectangle r)
		{
			try
			{
				if (((Signal)Series[CURRENT]).ValidData)
				{
					Series[REST].Draw(g, r);
					Series[CURRENT].Draw(g, r);
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		protected override void CalculateAxisXLimits()
		{
			float num = (float)xAxis[0].Size * base.XScaleFactor;
			xAxis[0].Min = (0f - num) / 3f;
			xAxis[0].Max = 2f * num / 3f;
		}

		protected override void CalculateAxisYLimits()
		{
			yAxis[0].Max = (float)(yAxis[0].Size * 1000) * base.YScaleFactor / 2f;
			yAxis[0].Min = 0f - yAxis[0].Max;
		}
	}
}
