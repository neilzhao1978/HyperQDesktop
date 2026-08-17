using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;

namespace GUIUtils
{
	public class HRGraph : MarkersGraph
	{
		public static readonly int HR_DATA_STEP = 10;
		protected SeriesAttributes _hrData;
		protected SeriesAttributes _mets;
		protected SeriesAttributes _severeEvents;
		protected SeriesAttributes _events;
		protected SeriesAttributes _arrhyEvents;
		protected SeriesAttributes _bp;
		protected SeriesAttributes _targetHR;
		protected SeriesAttributes _axisY80;
		protected SeriesAttributes _axisY120;
		protected SeriesAttributes _axisY160;
		protected SeriesAttributes _axisY200;
		public static Color METS_COLOR = Color.FromArgb(247, 160, 8);
		public static Color HR_COLOR = Color.FromArgb(38, 135, 255);
		private Color _currentStageColor = MarkersGraph.BACKGROUND_COLOR;
		private int _graphStepMarker = 3;

		public int GraphStepMarker
		{
			get
			{
				return _graphStepMarker;
			}
			set
			{
				_graphStepMarker = value;
			}
		}

		public int EventSeries => _events.OriginalPosition;
		public int SevereEventSeries => _severeEvents.OriginalPosition;
		public int ArrhyDetectionEventSeries => _arrhyEvents.OriginalPosition;
		public int BPSeries => _bp.OriginalPosition;

		public override void InitChart()
		{
			((ISupportInitialize)this).BeginInit();
			base.InitChart();
			_hrData = new SeriesAttributes();
			_mets = new SeriesAttributes();
			_severeEvents = new SeriesAttributes();
			_events = new SeriesAttributes();
			_arrhyEvents = new SeriesAttributes();
			_bp = new SeriesAttributes();
			_axisY80 = new SeriesAttributes();
			_axisY120 = new SeriesAttributes();
			_axisY160 = new SeriesAttributes();
			_axisY200 = new SeriesAttributes();
			base.ResizeRedraw = false;
			base.AxisX.Line.Color = Color.Transparent;
			base.AxisY.Line.Color = Color.Transparent;
			base.PlotAreaMargin.Bottom = 3;
			base.PlotAreaMargin.Left = 1;
			base.PlotAreaMargin.Right = 1;
			base.PlotAreaMargin.Top = 3;
			base.AxisX.Grids.Major.Visible = false;
			base.AxisY.Grids.Major.Visible = false;
			base.AxisX.Grids.Minor.Visible = false;
			base.AxisY.Grids.Minor.Visible = false;
			base.AxisX.Visible = false;
			base.AxisY.Visible = false;
			base.AllSeries.MarkerSize = 1;
			base.AxisX.Grids.Minor.TickMark = TickMark.None;
			base.AxisX.Grids.Major.TickMark = TickMark.None;
			base.AxisX.Visible = false;
			base.AxisX.Min = 0.0;
			base.AxisX.Step = 1.0;
			base.AxisX.MinorStep = 1.0;
			base.AxisY.Max = 240.0;
			base.AxisY.Min = 50.0;
			base.AxisY.Step = 40.0;
			base.AxisY2.Grids.Major.Visible = false;
			base.AxisY2.Max = 20.0;
			base.AxisY2.Min = 0.0;
			base.AxisY2.Step = 4.0;
			base.AxisY2.Grids.Major.TickMark = TickMark.None;
			base.AxisY2.Visible = false;
			base.AxisY.TextColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
			base.AxisY2.TextColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
			base.AxisX.TextColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
			base.Data.InterpolateHidden = true;
			base.Highlight.Enabled = false;
			_hrData.Gallery = Gallery.Lines;
			_hrData.MarkerSize = 0;
			_hrData.MarkerShape = MarkerShape.None;
			_hrData.Color = HR_COLOR;
			_mets.AlternateColor = Color.Cyan;
			_mets.AxisY = base.AxisY2;
			_mets.AxisY.TextColor = Color.Transparent;
			_mets.Color = METS_COLOR;
			_mets.Gallery = Gallery.Lines;
			_mets.MarkerShape = MarkerShape.None;
			_severeEvents.Gallery = Gallery.Scatter;
			_severeEvents.MarkerSize = 6;
			_severeEvents.MarkerShape = MarkerShape.Picture;
			Image _120_events_light_red = Resource._120_events_light_red2;
			_severeEvents.Picture = _120_events_light_red;
			_events.Gallery = Gallery.Scatter;
			_events.MarkerSize = 6;
			_events.MarkerShape = MarkerShape.Picture;
			Image _120_events_light_blue = Resource._120_events_light_blue2;
			_events.Picture = _120_events_light_blue;
			_arrhyEvents.Gallery = Gallery.Scatter;
			_arrhyEvents.MarkerSize = 6;
			_arrhyEvents.MarkerShape = MarkerShape.Picture;
			Image _120_events_light_yellow = Resource._120_events_light_yellow2;
			_arrhyEvents.Picture = _120_events_light_yellow;
			_bp.Gallery = Gallery.Scatter;
			_bp.MarkerSize = 7;
			_bp.MarkerShape = MarkerShape.VerticalLine;
			_bp.Visible = true;
			Color color = Color.FromArgb(18, 200, 45);
			Color alternateColor = Color.FromArgb(47, 250, 56);
			_bp.Color = color;
			_bp.AlternateColor = alternateColor;
			_targetHR = new SeriesAttributes();
			Color targetHrColor = Color.FromArgb(16, 123, 255);
			_targetHR.Color = targetHrColor;
			_targetHR.Gallery = Gallery.Lines;
			_targetHR.Line.Width = 1;
			_targetHR.MarkerSize = 0;
			_targetHR.MarkerShape = MarkerShape.None;
			Color axisLineColor = Color.FromArgb(196, 196, 196);
			_axisY80.Color = axisLineColor;
			_axisY80.Gallery = Gallery.Lines;
			_axisY80.MarkerSize = 0;
			_axisY80.MarkerShape = MarkerShape.None;
			_axisY80.Line.Width = 1;
			_axisY120.Color = axisLineColor;
			_axisY120.Gallery = Gallery.Lines;
			_axisY120.MarkerSize = 0;
			_axisY120.MarkerShape = MarkerShape.None;
			_axisY120.Line.Width = 1;
			_axisY160.Color = axisLineColor;
			_axisY160.Gallery = Gallery.Lines;
			_axisY160.MarkerSize = 0;
			_axisY160.MarkerShape = MarkerShape.None;
			_axisY160.Line.Width = 1;
			_axisY200.Color = axisLineColor;
			_axisY200.Gallery = Gallery.Lines;
			_axisY200.MarkerSize = 0;
			_axisY200.MarkerShape = MarkerShape.None;
			_axisY200.Line.Width = 1;
			base.Series.AddRange(new SeriesAttributes[11]
			{
				_hrData, _mets, _severeEvents, _events, _arrhyEvents, _bp, _targetHR, _axisY80, _axisY120, _axisY160,
				_axisY200
			});
			base.Data.Series = 11;
			base.Border = null;
			BackColor = Color.White;
			base.ToolTipFormat = "%L";
			((ISupportInitialize)this).EndInit();
			InitDummy(GraphAxisX.EXPAND_AXIS[0]);
		}

		public override Size GetSize()
		{
			return new Size(645, 143);
		}

		public override void ClearChart()
		{
			base.ClearChart();
			base.Series.Clear();
			base.Points.Clear();
			base.AxisX.Sections.Clear();
			base.AxisX.CustomGridLines.Clear();
			base.AxisY.CustomGridLines.Clear();
			_currentStageColor = MarkersGraph.BACKGROUND_COLOR;
		}

		public override void InitDummy(int size)
		{
			base.InitDummy(size);
			double targetHrValue = base.Data.Y[_targetHR.OriginalPosition, 0];
			UpdateMaxHR((int)targetHrValue);
			for (int i = 0; i < (int)base.AxisX.Max; i++)
			{
				UpdateAxisY(i);
			}
		}

		public override void SetBackground(GRAPH_LOCATION loc)
		{
			ImageBackground imageBackground = new ImageBackground();
			imageBackground.BackColor = Color.Transparent;
			imageBackground.Mode = ImageMode.Stretch;
			imageBackground.Image = Resource._113_HR_graph1;
			base.Background = imageBackground;
		}

		public void LoadMets(float[] points, int size)
		{
			LoadGraph(points, size, _mets.OriginalPosition);
		}

		public double GetMETSValue(int time)
		{
			return base.Data.Y[_mets.OriginalPosition, time];
		}

		public void DisplayMets(bool show)
		{
			if (_mets != null)
			{
				if (show)
				{
					_mets.AxisY.TextColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
					_mets.AxisY.Title.TextColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
					_mets.Visible = true;
				}
				else
				{
					_mets.AxisY.TextColor = Color.Transparent;
					_mets.AxisY.Title.TextColor = Color.Transparent;
					_mets.Visible = false;
				}
			}
		}

		public void DisplayArrhy(bool show)
		{
			if (_events != null)
			{
				_arrhyEvents.Visible = show;
			}
		}

		public void UpdateMaxHR(int maxHR)
		{
			for (int i = 0; (double)i < base.AxisX.Max; i++)
			{
				base.Data.Y[_targetHR.OriginalPosition, i] = maxHR;
			}
		}

		public float LoadGraph(float[] data, bool[] isNoisy, int size)
		{
			float maxHR = 0f;
			for (int i = 0; i < size; i++)
			{
				bool isNoisyPoint = isNoisy[i];
				DATA_STATUS status = DATA_STATUS.Negative;
				if (isNoisyPoint)
				{
					status = DATA_STATUS.Noisy;
				}
				float hrValue = data[i];
				if (hrValue > maxHR)
				{
					maxHR = hrValue;
				}
				AddHRData(i, hrValue, status);
			}
			Refresh();
			return maxHR;
		}

		public int AddHRData(int pos, float val, DATA_STATUS status)
		{
			int graphIndex = pos * HR_DATA_STEP;
			if (!float.IsNaN(val))
			{
				AddPoint(_hrData.OriginalPosition, graphIndex, val);
				if ((double)graphIndex > base.AxisX.Max)
				{
					UpdateAxisY(graphIndex);
					double targetHrValue = base.Data.Y[_targetHR.OriginalPosition, 0];
					base.Data.Y[_targetHR.OriginalPosition, graphIndex] = targetHrValue;
				}
				if (status == DATA_STATUS.Noisy)
				{
					int pointIndex = graphIndex;
					for (int i = 0; i < HR_DATA_STEP; i++)
					{
						base.Points[_hrData.OriginalPosition, pointIndex].Color = BSPGraph.NOISY_COLOR;
						pointIndex--;
					}
				}
			}
			return graphIndex;
		}

		public void AddBPData(int pos, int systolic, int diastolic)
		{
			float data = (systolic + diastolic) / 2;
			int pulsePressure = systolic - diastolic;
			if (!float.IsNaN(data))
			{
				AddPoint(_bp.OriginalPosition, pos, data);
				base.Points[_bp.OriginalPosition, pos].MarkerSize = (short)(pulsePressure / _graphStepMarker);
				base.Points[_bp.OriginalPosition, pos].Text = systolic + " / " + diastolic;
			}
		}

		public void AddMetsData(int graphPoint, float val)
		{
			if (!float.IsNaN(val))
			{
				AddPoint(_mets.OriginalPosition, graphPoint, val);
			}
		}

		public void AddStages(List<Point> points)
		{
			IEnumerator enumerator = points.GetEnumerator();
			_currentStageColor = MarkersGraph.BACKGROUND_COLOR;
			while (enumerator.MoveNext())
			{
				Point point = (Point)enumerator.Current;
				AddStage(point, changeColor: true);
			}
			base.AxisX.Grids.Minor.TickMark = TickMark.Inside;
			base.AxisX.Grids.Major.Visible = false;
		}

		public void AddStage(Point point, bool changeColor)
		{
			int from = point.X;
			int to = point.Y;
			AxisSection axisSection = new AxisSection(from, to, _currentStageColor);
			byte red = _currentStageColor.R;
			byte green = _currentStageColor.G;
			byte blue = _currentStageColor.B;
			if (_currentStageColor.B > 30)
			{
				green = (byte)(_currentStageColor.G - 10);
				blue = (byte)(_currentStageColor.B - 30);
			}
			else
			{
				red = (byte)(_currentStageColor.R - 20);
			}
			_currentStageColor = Color.FromArgb(red, green, blue);
			base.AxisX.Sections.Add(axisSection);
		}

		public void SetToStage(int numSeconds)
		{
			int lastIndex = base.AxisX.Sections.Count - 1;
			if (lastIndex >= 0)
			{
				base.AxisX.Sections[lastIndex].To = numSeconds;
			}
		}

		public virtual void AddUserEvent(int pos, int series)
		{
			double max = base.AxisY.Max;
			base.Data.Y[series, pos] = max;
		}

		private void UpdateAxisY(int ix)
		{
			base.Data.Y[_axisY80.OriginalPosition, ix] = 80.0;
			base.Data.Y[_axisY120.OriginalPosition, ix] = 120.0;
			base.Data.Y[_axisY160.OriginalPosition, ix] = 160.0;
			base.Data.Y[_axisY200.OriginalPosition, ix] = 200.0;
		}
	}
}
