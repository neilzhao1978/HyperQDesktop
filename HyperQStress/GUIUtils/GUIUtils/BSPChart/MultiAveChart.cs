using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using log4net;

namespace GUIUtils.BSPChart
{
	public class MultiAveChart : AveECGChart
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(MultiAveChart));
		public static short MARKERS = 2;
		public static short MULTICYCLE = 3;
		public static short ST_Val = 0;
		public static short ST_Slope = 1;
		public static Point NOTE_POSITION = new Point(40, 6);
		public static Point NOTE2_POSITION = new Point(150, 6);
		public static Font NOTE_FONT = new Font("Tahoma", 9f);
		public static Color MARKER_COLOR = Color.Blue;
		private bool _dragMarkerEnabled = true;
		private bool _draging;
		private bool _markerDragged;
		private int _dragMarker;
		private float _markerLimit0;
		private float _markerLimit1;
		private float _markerLimit2;
		private bool _showMultiCycle = true;

		public bool DragMarkerEnabled
		{
			get
			{
				return _dragMarkerEnabled;
			}
			set
			{
				_dragMarkerEnabled = value;
			}
		}

		public int DragMarker
		{
			get
			{
				return _dragMarker;
			}
			set
			{
				_dragMarker = value;
			}
		}

		public bool MarkerDraged
		{
			get
			{
				return _markerDragged;
			}
			set
			{
				_markerDragged = value;
			}
		}

		public bool ShowQRSMarkers
		{
			get
			{
				return Series[MARKERS].Visible;
			}
			set
			{
				Series[MARKERS].Visible = value;
			}
		}

		public bool ShowMultiCycle
		{
			get
			{
				return _showMultiCycle;
			}
			set
			{
				if (value != _showMultiCycle)
				{
					_showMultiCycle = value;
				}
			}
		}

		public bool DraggingMarkers => _draging;
		public Markers Markers => (Markers)Series[MARKERS];
		public Signal MultiCycle => (Signal)Series[MULTICYCLE];

		public float MarkersLowLimit
		{
			set
			{
				_markerLimit0 = Series[AveECGChart.CURRENT].xAxis.Scale(value);
			}
		}

		public float MarkersMiddleLimit
		{
			set
			{
				_markerLimit1 = Series[AveECGChart.CURRENT].xAxis.Scale(value);
			}
		}

		public float MarkersHighLimit
		{
			set
			{
				_markerLimit2 = Series[AveECGChart.CURRENT].xAxis.Scale(value);
			}
		}

		[Description("Occurs when one QRS marker start to drag.")]
		[Category("QRS Changed")]
		public event EventHandler OnBeginDragMarker;

		[Description("Occurs when one QRS marker is dragging.")]
		[Category("QRS Changed")]
		public event EventHandler OnDragMarker;

		[Description("Occurs when one QRS marker stop to drag.")]
		[Category("QRS Changed")]
		public event EventHandler OnEndDragMarker;

		public MultiAveChart()
		{
			Markers markers = new Markers
			{
				xAxis = base.PrimaryXAxis,
				yAxis = base.PrimaryYAxis,
				Color = MARKER_COLOR,
				Length = 2,
				Visible = false
			};
			Series.Add(markers);
			XAxis xAxisItem = new XAxis(base.Width);
			xAxis.Add(xAxisItem);
			Signal signal = new Signal
			{
				xAxis = xAxisItem,
				yAxis = base.PrimaryYAxis
			};
			Series.Add(signal);
			base.NotesCount = 2;
			Note(ST_Val).xAxis = base.PrimaryXAxis;
			Note(ST_Val).yAxis = base.PrimaryYAxis;
			Note(ST_Val).Location = NOTE_POSITION;
			Note(ST_Val).Font = NOTE_FONT;
			Note(ST_Slope).xAxis = base.PrimaryXAxis;
			Note(ST_Slope).yAxis = base.PrimaryYAxis;
			Note(ST_Slope).Location = NOTE2_POSITION;
			Note(ST_Slope).Font = NOTE_FONT;
			DragMarkerEnabled = false;
			base.MouseMove += OnMouseMove;
			base.MouseDown += OnMouseDown;
			base.MouseUp += OnMouseUp;
		}

		public override void RedrawChart(Graphics g, Rectangle r)
		{
			try
			{
				if (_showMultiCycle)
				{
					Series[MULTICYCLE].Draw(g, r);
				}
				else if (base.Signal.ValidData)
				{
					Series[AveECGChart.REST].Draw(g, r);
					Series[AveECGChart.CURRENT].Draw(g, r);
					Series[MARKERS].Draw(g, r);
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		protected override void CalculateAxisXLimits()
		{
			base.CalculateAxisXLimits();
			float max = (float)xAxis[1].Size * base.XScaleFactor;
			xAxis[1].Min = 0f;
			xAxis[1].Max = max;
		}

		protected void OnMouseMove(object sender, MouseEventArgs e)
		{
			if (!_dragMarkerEnabled)
			{
				return;
			}
			if (_draging)
			{
				float markerX = e.X;
				if (_dragMarker == 0)
				{
					if ((float)e.X < _markerLimit0)
					{
						markerX = _markerLimit0;
					}
					if ((float)e.X > _markerLimit1 - 2f)
					{
						markerX = _markerLimit1 - 2f;
					}
				}
				if (_dragMarker == 1)
				{
					if ((float)e.X < _markerLimit1 + 2f)
					{
						markerX = _markerLimit1 + 2f;
					}
					if ((float)e.X > _markerLimit2)
					{
						markerX = _markerLimit2;
					}
				}
				markerX = Series[MARKERS].xAxis.InvertScale(markerX);
				PointF position = Markers.GetPosition(_dragMarker);
				if (markerX != position.X)
				{
					Markers.SetPosition(_dragMarker, markerX, position.Y);
					_markerDragged = true;
					Invalidate();
					if (this.OnDragMarker != null)
					{
						this.OnDragMarker(this, e);
					}
				}
			}
			else if (Series[MARKERS].IsOver(e.X, e.Y) != -1)
			{
				Cursor = Series[MARKERS].SelectCursor;
			}
			else
			{
				Cursor = Cursors.Default;
			}
		}

		private void OnMouseDown(object sender, MouseEventArgs e)
		{
			if (!_dragMarkerEnabled)
			{
				return;
			}
			_dragMarker = Series[MARKERS].IsOver(e.X, e.Y);
			if (_dragMarker != -1)
			{
				_draging = true;
				if (this.OnBeginDragMarker != null)
				{
					this.OnBeginDragMarker(this, e);
				}
			}
		}

		private void OnMouseUp(object sender, MouseEventArgs e)
		{
			if (_draging)
			{
				_draging = false;
				Cursor = Cursors.Default;
				if (this.OnEndDragMarker != null)
				{
					this.OnEndDragMarker(this, e);
				}
			}
		}
	}
}
