using System;
using System.Drawing;
using ChartFX.WinForms;
using ChartFX.WinForms.Annotation;

namespace GUIUtils
{
	public abstract class BackgroundMarkerGraph : MarkersGraph
	{
		private int _onset;
		private int _offset;
		private int _stress;
		private int _recovery;
		private int _duration;
		// A printed copy has no window background behind its plot (BSPGraph.Paint draws on white),
		// so the pre-exercise phase, which on screen is the control's lavender background, gets a
		// section of that colour as well.
		private bool _printCopy;

		public override void SetOnsetOffset(int onset, int offset)
		{
			SetOnsetOffset(onset, offset, MarkersGraph.BACKGROUND_COLOR);
		}

		public void SetOnsetOffset(int stress, int recovery, int duration)
		{
			base.AxisX.Sections.Clear();
			if (stress < recovery)
			{
				_stress = Math.Max(stress, 4);
				_recovery = recovery;
				_duration = duration;
				_onset = _stress;
				_offset = _recovery;
				AxisSection axisSection;
				if (_printCopy)
				{
					axisSection = new AxisSection(0, _stress, MarkersGraph.BACKGROUND_COLOR_WARMUP);
					base.AxisX.Sections.Add(axisSection);
				}
				axisSection = new AxisSection(_stress, _recovery, MarkersGraph.BACKGROUND_COLOR);
				base.AxisX.Sections.Add(axisSection);
				// On paper the recovery band runs to the end of the axis, as the window shows it.
				int recoveryEnd = (_printCopy && base.AxisX.Max > (double)_duration) ? (int)Math.Ceiling(base.AxisX.Max) : _duration;
				axisSection = new AxisSection(_recovery, recoveryEnd, MarkersGraph.BACKGROUND_COLOR_RECOVERY);
				base.AxisX.Sections.Add(axisSection);
				base.AxisX.Grids.Minor.TickMark = TickMark.Inside;
				base.AxisX.Grids.Major.Visible = false;
			}
		}

		public void SetOnsetOffset(int onset, int offset, Color bg_color)
		{
			base.AxisX.Sections.Clear();
			if (onset < offset)
			{
				_onset = Math.Max(onset, 4);
				_offset = offset;
				AxisSection axisSection = new AxisSection(_onset, _offset, bg_color);
				base.AxisX.Sections.Add(axisSection);
				base.AxisX.Grids.Minor.TickMark = TickMark.Inside;
				base.AxisX.Grids.Major.Visible = false;
			}
		}

		public override void ClearChart()
		{
			base.AxisX.Sections.Clear();
			base.ClearChart();
		}

		public void RemoveMarker()
		{
			_marker.List.Remove(_markerPict);
			_markerPict = null;
		}

		protected override void InitMarker()
		{
			_marker = new Annotations();
			base.Extensions.Add(_marker);
			_markerPict = new AnnotationPicture();
			_markerPict.Border.Color = Color.Transparent;
			_markerPict.Top = 2;
			_markerPict.Left = base.Width / 2;
			_markerPict.Picture = Resource._304_Current;
			_markerPict.Height = _markerPict.Picture.Height;
			_markerPict.Width = _markerPict.Picture.Width;
			_marker.List.Add(_markerPict);
			_markerPictWidth = _markerPict.Picture.Width / 2;
		}

		protected void UpdateLastOnsetOffset()
		{
			SetOnsetOffset(_stress, _recovery, _duration);
		}

		protected void RemoveSections()
		{
			if (base.AxisX.Sections != null)
			{
				base.AxisX.Sections.Clear();
			}
		}

		public override void Copy(BSPGraph parentGraph)
		{
			base.Copy(parentGraph);
			_onset = ((BackgroundMarkerGraph)parentGraph)._onset;
			_offset = ((BackgroundMarkerGraph)parentGraph)._offset;
			// The phases too: RMSGraph.Copy redraws the sections from these (UpdateLastOnsetOffset),
			// and without them the printed trend lost its exercise and recovery backgrounds.
			_stress = ((BackgroundMarkerGraph)parentGraph)._stress;
			_recovery = ((BackgroundMarkerGraph)parentGraph)._recovery;
			_duration = ((BackgroundMarkerGraph)parentGraph)._duration;
			_printCopy = true;
		}
	}
}
