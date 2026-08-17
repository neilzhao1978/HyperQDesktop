using System;
using System.Drawing;
using ChartFX.WinForms.Annotation;

namespace GUIUtils
{
	public abstract class MarkersGraph : BSPGraph
	{
		private delegate void RefreshCallback();
		public static Color BACKGROUND_COLOR = Color.FromArgb(255, 255, 236);
		public static Color BACKGROUND_COLOR_WARMUP = Color.FromArgb(236, 236, 255);
		public static Color BACKGROUND_COLOR_RECOVERY = Color.FromArgb(197, 255, 204);
		protected Annotations _onoffset;
		protected AnnotationPicture _onsetLine;
		protected AnnotationPicture _offsetLine;
		protected Annotations _marker;
		protected AnnotationPicture _markerPict;
		protected int _markerPictWidth;
		protected bool _showMarkerOnPrint;

		public override void InitChart()
		{
			base.InitChart();
			base.Highlight.Enabled = false;
			InitMarker();
			ShowMarker(show: false);
			base.AxisX.Grids.Major.Color = Color.Transparent;
			base.AxisX.Grids.Minor.Color = Color.Transparent;
		}

		public override void ClearChart()
		{
			base.ClearChart();
			base.AxisX.CustomGridLines.Clear();
			base.Extensions.Clear();
			_onoffset = null;
			_onsetLine = null;
			_offsetLine = null;
		}

		protected virtual void InitMarker()
		{
			_marker = new Annotations();
			base.Extensions.Add(_marker);
			_markerPict = new AnnotationPicture();
			_markerPict.Border.Color = Color.Transparent;
			_markerPict.Top = 3;
			_markerPict.Left = base.Width / 2;
			_markerPict.Picture = Resource._124_current_time;
			_markerPict.Height = _markerPict.Picture.Height;
			_markerPict.Width = _markerPict.Picture.Width;
			_marker.List.Add(_markerPict);
			_markerPictWidth = _markerPict.Picture.Width / 2;
		}

		public void UpdateTimeMarker(int time)
		{
			int pixel = base.AxisX.ValueToPixel(time);
			_markerPict.Left = pixel - _markerPictWidth;
			if (base.InvokeRequired)
			{
				Invoke(new RefreshCallback(Refresh));
			}
			else
			{
				Refresh();
			}
		}

		public int GetTimeMarkerLocation()
		{
			return _markerPict.Left;
		}

		public void UpdateTimeMarkerToPixel(int pixel)
		{
			pixel -= _markerPictWidth;
			_markerPict.Left = pixel;
			Refresh();
		}

		public int GetPixel(int time)
		{
			int pixel = base.AxisX.ValueToPixel(time);
			return Math.Max(0, pixel);
		}

		public int GetTime(int pixel)
		{
			int time = (int)base.AxisX.PixelToValue(pixel);
			return Math.Max(0, time);
		}

		public void SetMarkerHeight(int height)
		{
			_markerPict.Height = height;
		}

		public virtual void SetOnsetOffset(int onset, int offset)
		{
			if (_onoffset == null)
			{
				_onoffset = new Annotations();
				base.Extensions.Add(_onoffset);
				_onsetLine = new AnnotationPicture();
				_onsetLine.Border.Color = Color.Transparent;
				_onsetLine.Top = 4;
				_onsetLine.Left = 0;
				_onsetLine.Height = _markerPict.Picture.Height;
				_onsetLine.Width = _markerPict.Picture.Width;
				_onoffset.List.Add(_onsetLine);
				_offsetLine = new AnnotationPicture();
				_offsetLine.Border.Color = Color.Transparent;
				_offsetLine.Top = 4;
				_offsetLine.Left = 0;
				_offsetLine.Height = _markerPict.Picture.Height;
				_offsetLine.Width = _markerPict.Picture.Width;
				_onoffset.List.Add(_offsetLine);
			}
			onset = Math.Max(onset, 3);
			int onsetPixel = GetPixel(onset);
			_onsetLine.Left = onsetPixel;
			offset = Math.Max(offset, 3);
			int offsetPixel = GetPixel(offset);
			_offsetLine.Left = offsetPixel;
			Refresh();
		}

		public override void Copy(BSPGraph parentGraph)
		{
			base.Copy(parentGraph);
			_markerPict = ((MarkersGraph)parentGraph)._markerPict;
			InitMarker();
			if (((MarkersGraph)parentGraph)._markerPict != null)
			{
				int left = ((MarkersGraph)parentGraph)._markerPict.Left;
				int time = ((MarkersGraph)parentGraph).GetTime(left);
				UpdateSizeNow();
				_markerPict.Left = GetPixel(time);
			}
		}

		public void ShowMarker(bool show)
		{
			if (_markerPict != null)
			{
				_markerPict.Visible = show;
			}
		}
	}
}
