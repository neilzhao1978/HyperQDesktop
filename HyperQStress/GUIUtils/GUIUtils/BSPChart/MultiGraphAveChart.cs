using System;
using System.Drawing;
using log4net;

namespace GUIUtils.BSPChart
{
	public class MultiGraphAveChart : BaseECGChart
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(MultiGraphAveChart));
		public static Color SIGNAL_COLOR = Color.White;
		public static Color REST_COLOR = Color.FromArgb(1, 96, 255);
		public static Color MARKER_COLOR = Color.FromArgb(128, 255, 255);
		public static Color BORDER_COLOR = Color.FromArgb(166, 190, 209);
		public static Color MAJOR_AXIS_COLOR = Color.FromArgb(174, 195, 214);
		public static Color MINOR_AXIS_COLOR = Color.FromArgb(143, 174, 199);
		public static Color CAPTION_BACK_COLOR = Color.FromArgb(178, 205, 222);
		public static Color CAPTION_TEXT_COLOR = Color.FromArgb(16, 48, 93);
		public static Size CAPTION_SIZE = new Size(66, 16);
		public static Size SMALL_CAPTION_SIZE = new Size(28, 14);
		public static Point CAPTION_POSITION = new Point(20, 10);
		public static Font CAPTION_FONT = new Font("Tahoma", 8.5f, FontStyle.Bold);
		public static Point NOTE_POSITION = new Point(20, 26);
		public static Point NOTE2_POSITION = new Point(20, 42);
		public static Font NOTE_FONT = new Font("Tahoma", 8f);
		private Point _graphsDistribution;

		public Point GraphsDistribution
		{
			get
			{
				return _graphsDistribution;
			}
			set
			{
				if (_graphsDistribution != value)
				{
					_graphsDistribution = value;
					SetAxis();
					SetCaptions();
					SetNotes();
					SetSeries();
				}
			}
		}

		public int NumberOfGraphs => _graphsDistribution.X * _graphsDistribution.Y;

		public bool ShowRest
		{
			get
			{
				return Rest(0).Visible;
			}
			set
			{
				for (int i = 0; i < NumberOfGraphs; i++)
				{
					Rest(i).Visible = value;
				}
				Invalidate();
			}
		}

		public bool ShowQRSMarkers
		{
			get
			{
				return QRSMarker(0).Visible;
			}
			set
			{
				for (int i = 0; i < NumberOfGraphs; i++)
				{
					QRSMarker(i).Visible = value;
				}
				Invalidate();
			}
		}

		public MultiGraphAveChart()
		{
			base.Background.Color = Color.Transparent;
			base.Background.BorderColor = BORDER_COLOR;
			base.Background.MajorAxisColor = MAJOR_AXIS_COLOR;
			base.Background.MinorAxisColor = MINOR_AXIS_COLOR;
			base.Background.BorderRounded = false;
			GraphsDistribution = new Point(4, 3);
		}

		public override void RedrawChart(Graphics g, Rectangle r)
		{
			try
			{
				for (int i = 0; i < NumberOfGraphs; i++)
				{
					if (Current(i).ValidData)
					{
						Rest(i).Draw(g, r);
						Current(i).Draw(g, r);
						QRSMarker(i).Draw(g, r);
					}
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		public override void SetAxisSize()
		{
			foreach (XAxis xAxisItem in xAxis)
			{
				xAxisItem.ParentSize = base.Width;
				xAxisItem.Size = (base.Width - base.Padding.Horizontal) / _graphsDistribution.X;
			}
			foreach (YAxis yAxisItem in yAxis)
			{
				yAxisItem.ParentSize = base.Height;
				yAxisItem.Size = (base.Height - base.Padding.Vertical) / _graphsDistribution.Y;
			}
		}

		public Signal Rest(int index)
		{
			return (Signal)Series[index * 3];
		}

		public Signal Current(int index)
		{
			return (Signal)Series[index * 3 + 1];
		}

		public Markers QRSMarker(int index)
		{
			return (Markers)Series[index * 3 + 2];
		}

		public Annotation NoteSTValue(int index)
		{
			return Note(index);
		}

		public Annotation NoteSTSlope(int index)
		{
			return Note(NumberOfGraphs + index);
		}

		protected override void CalculateAxisXLimits()
		{
			for (int i = 0; i < xAxis.Count; i++)
			{
				xAxis[i].Location = base.Padding.Left + (base.Width - base.Padding.Horizontal) / _graphsDistribution.X * (i / _graphsDistribution.Y);
				float range = (float)xAxis[i].Size * base.XScaleFactor;
				xAxis[i].Min = (0f - range) / 2f;
				xAxis[i].Max = range / 2f;
			}
		}

		protected override void CalculateAxisYLimits()
		{
			for (int i = 0; i < yAxis.Count; i++)
			{
				yAxis[i].Location = base.Padding.Top + (base.Height - base.Padding.Vertical) / _graphsDistribution.Y * (i % _graphsDistribution.Y);
				yAxis[i].Max = (float)(yAxis[i].Size * 1000) * base.YScaleFactor / 2f;
				yAxis[i].Min = 0f - yAxis[i].Max;
			}
		}

		private void SetCaptions()
		{
			int numberOfGraphs = NumberOfGraphs;
			CaptionsCount(numberOfGraphs);
			for (int i = 0; i < numberOfGraphs; i++)
			{
				base.Captions[i].xAxis = xAxis[i];
				base.Captions[i].yAxis = yAxis[i];
				base.Captions[i].Color = CAPTION_TEXT_COLOR;
				base.Captions[i].BackColor = CAPTION_BACK_COLOR;
				base.Captions[i].Location = CAPTION_POSITION;
				base.Captions[i].Font = CAPTION_FONT;
				base.Captions[i].Size = SMALL_CAPTION_SIZE;
				base.Captions[i].TextCenter = true;
			}
		}

		private void SetNotes()
		{
			int numberOfGraphs = NumberOfGraphs;
			base.NotesCount = 2 * numberOfGraphs;
			for (int i = 0; i < numberOfGraphs; i++)
			{
				NoteSTValue(i).xAxis = xAxis[i];
				NoteSTValue(i).yAxis = yAxis[i];
				NoteSTValue(i).Color = CAPTION_TEXT_COLOR;
				NoteSTValue(i).BackColor = CAPTION_BACK_COLOR;
				NoteSTValue(i).Location = NOTE_POSITION;
				NoteSTValue(i).Size = CAPTION_SIZE;
				NoteSTValue(i).Font = NOTE_FONT;
				NoteSTValue(i).AntiAlias = false;
				NoteSTSlope(i).xAxis = xAxis[i];
				NoteSTSlope(i).yAxis = yAxis[i];
				NoteSTSlope(i).Color = CAPTION_TEXT_COLOR;
				NoteSTSlope(i).BackColor = CAPTION_BACK_COLOR;
				NoteSTSlope(i).Location = NOTE2_POSITION;
				NoteSTSlope(i).Font = NOTE_FONT;
				NoteSTSlope(i).Size = CAPTION_SIZE;
				NoteSTSlope(i).AntiAlias = false;
			}
		}

		private void SetSeries()
		{
			int seriesCount = _graphsDistribution.X * _graphsDistribution.Y * 3;
			if (seriesCount < Series.Count)
			{
				Series.RemoveRange(seriesCount, Series.Count - seriesCount);
			}
			if (seriesCount <= Series.Count)
			{
				return;
			}
			for (int i = Series.Count; i < seriesCount; i++)
			{
				switch (i % 3)
				{
				case 0:
				{
					Signal restSignal = new Signal();
					restSignal.xAxis = xAxis[i / 3];
					restSignal.yAxis = yAxis[i / 3];
					restSignal.Color = REST_COLOR;
					Series.Add(restSignal);
					break;
				}
				case 1:
				{
					Signal currentSignal = new Signal();
					currentSignal.xAxis = xAxis[i / 3];
					currentSignal.yAxis = yAxis[i / 3];
					currentSignal.Color = SIGNAL_COLOR;
					Series.Add(currentSignal);
					break;
				}
				case 2:
				{
					Markers markers = new Markers();
					markers.xAxis = xAxis[i / 3];
					markers.yAxis = yAxis[i / 3];
					markers.Color = MARKER_COLOR;
					markers.Length = 2;
					markers.Visible = true;
					Series.Add(markers);
					break;
				}
				}
			}
		}

		private void SetAxis()
		{
			int axisCount = _graphsDistribution.X * _graphsDistribution.Y;
			if (axisCount < xAxis.Count)
			{
				xAxis.RemoveRange(axisCount, xAxis.Count - axisCount);
				yAxis.RemoveRange(axisCount, yAxis.Count - axisCount);
			}
			if (axisCount > xAxis.Count)
			{
				for (int i = xAxis.Count; i < axisCount; i++)
				{
					XAxis xAxisItem = new XAxis(base.Width);
					xAxis.Add(xAxisItem);
					YAxis yAxisItem = new YAxis(base.Height);
					yAxis.Add(yAxisItem);
				}
			}
			SetAxisSize();
			CalculateAxisXLimits();
			CalculateAxisYLimits();
		}
	}
}
