using System;
using System.Drawing;
using log4net;

namespace GUIUtils.BSPChart
{
	public class ECGChart : BaseECGChart
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(ECGChart));

		private int _cleanSpace = 20;

		private int _lastRefreshPoint;

		private bool _realTimeMode = true;

		private Rectangle _sigRect;

		private Rectangle _backRect;

		private Rectangle _tmpRect;

		private Graphics _graphic;

		public bool RealTimeMode
		{
			get
			{
				return _realTimeMode;
			}
			set
			{
				_realTimeMode = value;
			}
		}

		public int CleanSpace
		{
			get
			{
				return _cleanSpace;
			}
			set
			{
				_cleanSpace = value;
			}
		}

		public ECGChart()
		{
			XAxis item = new XAxis(base.Width);
			xAxis.Add(item);
			YAxis item2 = new YAxis(base.Height);
			yAxis.Add(item2);
			CaptionsCount(1);
			base.Captions[0].xAxis = item;
			base.Captions[0].yAxis = item2;
			LoopSignal item3 = new LoopSignal
			{
				xAxis = item,
				yAxis = item2
			};
			Series.Add(item3);
		}

		public override void Clear()
		{
			base.Clear();
			_lastRefreshPoint = 0;
			ClearGraphic();
			Refresh();
		}

		public void ClearGraphic()
		{
		}

		public override void RedrawChart(Graphics g, Rectangle r)
		{
			try
			{
				ClearGraphic();
				int graphCurrentPos = ((LoopSignal)Series[0]).GraphCurrentPos;
				if (_realTimeMode && graphCurrentPos > 2)
				{
					Rectangle viewRect = new Rectangle(0, 0, graphCurrentPos, base.Height);
					Series[0].Draw(g, viewRect);
					if (base.Width - graphCurrentPos - CleanSpace > 5)
					{
						viewRect = new Rectangle(graphCurrentPos + CleanSpace, 0, base.Width - graphCurrentPos - CleanSpace, base.Height);
						Series[0].Draw(g, viewRect);
					}
				}
				else
				{
					Rectangle viewRect2 = new Rectangle(0, 0, base.Width, base.Height);
					Series[0].Draw(g, viewRect2);
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		public void UpdateChart()
		{
			if (!base.Visible)
			{
				return;
			}
			try
			{
				_graphic = CreateGraphics();
				int graphCurrentPos = ((LoopSignal)Series[0]).GraphCurrentPos;
				if (_lastRefreshPoint < graphCurrentPos)
				{
					_sigRect.X = _lastRefreshPoint;
					_sigRect.Y = 0;
					_sigRect.Width = graphCurrentPos - _lastRefreshPoint;
					_sigRect.Height = base.Height;
					_backRect.X = _lastRefreshPoint;
					_backRect.Y = 0;
					_backRect.Width = graphCurrentPos - _lastRefreshPoint + CleanSpace;
					_backRect.Height = base.Height;
					Redraw(_graphic, _backRect, _sigRect);
				}
				else
				{
					_sigRect.X = _lastRefreshPoint;
					_sigRect.Y = 0;
					_sigRect.Width = base.Width - _lastRefreshPoint;
					_sigRect.Height = base.Height;
					Redraw(_graphic, _sigRect, _sigRect);
					if (graphCurrentPos > base.Padding.Left + 1)
					{
						_sigRect.X = 0;
						_sigRect.Y = 0;
						_sigRect.Width = graphCurrentPos;
						_sigRect.Height = base.Height;
						_backRect.X = 0;
						_backRect.Y = 0;
						_backRect.Width = graphCurrentPos + CleanSpace;
						_backRect.Height = base.Height;
						Redraw(_graphic, _backRect, _sigRect);
					}
				}
				_lastRefreshPoint = graphCurrentPos;
				_tmpRect.X = 0;
				_tmpRect.Y = 0;
				_tmpRect.Width = base.Width;
				_tmpRect.Height = base.Height;
				RefreshCaptions(_graphic, _tmpRect);
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		private void Redraw(Graphics e, Rectangle backRect, Rectangle sigRect)
		{
			try
			{
				base.Background.Draw(e, backRect);
				for (int i = 0; i < base.CountOfSeries; i++)
				{
					Series[0].Draw(e, sigRect);
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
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
	}
}
