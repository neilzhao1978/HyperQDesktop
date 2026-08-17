using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using log4net;

namespace GUIUtils.BSPChart
{
	public class Signal : BaseSerie
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(Signal));
		private bool _valiData = true;
		protected float[] _data;
		protected PointF[] _scaledData;
		private int _indexDisplace;
		protected bool _centered;
		private int _dataLen;

		public override int Length
		{
			get
			{
				return _dataLen;
			}
			set
			{
				_dataLen = value;
				if (_data == null || _data.Length < _dataLen)
				{
					_data = new float[value];
					_scaledData = new PointF[value];
				}
				if (Centered)
				{
					CalculateCenterIndexDisplace();
				}
			}
		}

		public int IndexDisplacement
		{
			get
			{
				return _indexDisplace;
			}
			set
			{
				_indexDisplace = value;
			}
		}

		public bool ValidData
		{
			get
			{
				return _valiData;
			}
			set
			{
				_valiData = value;
			}
		}

		public bool Centered
		{
			get
			{
				return _centered;
			}
			set
			{
				_centered = value;
				CalculateCenterIndexDisplace();
			}
		}

		public override void Clear()
		{
			if (_data != null)
			{
				Array.Clear(_data, 0, _data.Length);
				Array.Clear(_scaledData, 0, _scaledData.Length);
				_dataLen = 0;
			}
		}

		public bool SetPoint(int index, float value)
		{
			if (float.IsNaN(value))
			{
				_valiData = false;
				return false;
			}
			_data[index] = value;
			_scaledData[index] = new PointF(base.xAxis.Scale(index - _indexDisplace), base.yAxis.Scale(value));
			return true;
		}

		public unsafe virtual void SetPointArray(float[] values)
		{
			fixed (float* valuesPtr = &values[0])
			{
				SetPointArray(valuesPtr, values.Length);
			}
		}

		public unsafe void SetPointArray(float* values, int length)
		{
			try
			{
				Clear();
				Length = length;
				_valiData = true;
				for (int i = 0; i < Length; i++)
				{
					if (!SetPoint(i, values[i]))
					{
						_valiData = false;
						break;
					}
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		public float[] GetPointArray()
		{
			return _data;
		}

		public override void Draw(Graphics g, Rectangle ViewRect)
		{
			if (_data != null && Length != 0)
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;
				if (_visible && ValidData && Length <= _scaledData.Length)
				{
					g.DrawCurve(base.Pen, _scaledData, 0, Length - 2);
				}
			}
		}

		protected override void Rescale()
		{
			if (_data != null && _rescaleEnabled && _valiData)
			{
				for (int i = 0; i < Length; i++)
				{
					_scaledData[i].X = base.xAxis.Scale(i - _indexDisplace);
					_scaledData[i].Y = base.yAxis.Scale(_data[i]);
				}
			}
		}

		private void CalculateCenterIndexDisplace()
		{
			if (_data != null)
			{
				int centerIndex = Length / 2;
				if (centerIndex != _indexDisplace)
				{
					_indexDisplace = centerIndex;
					Rescale();
				}
			}
		}
	}
}
