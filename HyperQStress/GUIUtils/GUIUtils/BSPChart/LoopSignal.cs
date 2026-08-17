using System;
using System.Drawing;
using CommonUtils;
using log4net;

namespace GUIUtils.BSPChart
{
	public class LoopSignal : BaseSerie
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(LoopSignal));
		protected CircularList<float> _data;
		protected CircularList<PointF> _scaledData;
		private object _lock = new object();

		public override int Length
		{
			get
			{
				return _data.Length;
			}
			set
			{
				if (_data == null || _data.Length != value)
				{
					_data = new CircularList<float>(value);
					_scaledData = new CircularList<PointF>(value);
				}
			}
		}

		public int GraphCurrentPos => (int)base.xAxis.Scale(_data.CurrentPosition);

		public int DataCurrentPos
		{
			get
			{
				return _data.CurrentPosition;
			}
			set
			{
				_data.CurrentPosition = value;
			}
		}

		public override void Clear()
		{
			if (_data != null)
			{
				_data.Clear();
			}
			if (_scaledData != null)
			{
				_scaledData.Clear();
			}
		}

		public void AddItem(float value)
		{
			if (float.IsNaN(value))
			{
				value = 0f;
			}
			lock (_lock)
			{
				_data.AddData(value);
				_scaledData.AddData(new PointF(base.xAxis.Scale(_scaledData.CurrentPosition), base.yAxis.Scale(value)));
			}
		}

		public virtual void AddPoints(float[] values)
		{
			lock (_lock)
			{
				for (int i = 0; i < values.Length; i++)
				{
					AddItem(values[i]);
				}
			}
		}

		public virtual float[] GetPoints()
		{
			if (_data != null)
			{
				return _data.GetBuffer;
			}
			return null;
		}

		public override void Draw(Graphics g, Rectangle ViewRect)
		{
			if (_scaledData.Count == 0 || !_visible)
			{
				return;
			}
			try
			{
				int startIndex = (int)base.xAxis.InvertScale(ViewRect.Left);
				startIndex = ((startIndex > 6) ? (startIndex - 6) : 0);
				int endIndex = (int)base.xAxis.InvertScale(ViewRect.Right - 1);
				lock (_lock)
				{
					if (startIndex < endIndex && startIndex < _scaledData.Count)
					{
						if (_scaledData.Count > endIndex)
						{
							g.DrawLines(base.Pen, _scaledData.GetRange(startIndex, endIndex));
						}
						else
						{
							g.DrawLines(base.Pen, _scaledData.GetRange(startIndex, _scaledData.Count - 1));
						}
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
		}

		protected override void Rescale()
		{
			if (_data != null && _rescaleEnabled)
			{
				for (int i = 0; i < _data.Count; i++)
				{
					_scaledData[i] = new PointF(base.xAxis.Scale(i), base.yAxis.Scale(_data[i]));
				}
			}
		}
	}
}
