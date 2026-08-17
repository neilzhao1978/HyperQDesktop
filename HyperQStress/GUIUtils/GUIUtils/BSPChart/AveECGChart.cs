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
			XAxis chartXAxis = new XAxis(base.Width);
			xAxis.Add(chartXAxis);
			YAxis chartYAxis = new YAxis(base.Height);
			yAxis.Add(chartYAxis);
			CaptionsCount(1);
			base.Captions[0].xAxis = chartXAxis;
			base.Captions[0].yAxis = chartYAxis;
			Signal restSignal = new Signal
			{
				xAxis = chartXAxis,
				yAxis = chartYAxis,
				Color = REST_COLOR
			};
			Series.Add(restSignal);
			Signal currentSignal = new Signal
			{
				xAxis = chartXAxis,
				yAxis = chartYAxis
			};
			Series.Add(currentSignal);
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
			catch (Exception ex)
			{
				_log.Error(ex);
			}
		}

		protected override void CalculateAxisXLimits()
		{
			float xRange = (float)xAxis[0].Size * base.XScaleFactor;
			xAxis[0].Min = (0f - xRange) / 3f;
			xAxis[0].Max = 2f * xRange / 3f;
		}

		protected override void CalculateAxisYLimits()
		{
			yAxis[0].Max = (float)(yAxis[0].Size * 1000) * base.YScaleFactor / 2f;
			yAxis[0].Min = 0f - yAxis[0].Max;
		}
	}
}
