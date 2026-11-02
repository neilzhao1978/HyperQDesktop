using System;
using System.Drawing;
using ChartFX.WinForms;
using ChartFX.WinForms.Annotation;

namespace GUIUtils;

public abstract class BackgroundMarkerGraph : MarkersGraph
{
	private int _onset;

	private int _offset;

	public override void SetOnsetOffset(int onset, int offset)
	{
		base.AxisX.Sections.Clear();
		if (onset < offset)
		{
			_onset = Math.Max(onset, 4);
			_offset = offset;
			AxisSection axisSection = new AxisSection(_onset, _offset, (Color)MarkersGraph.BACKGROUND_COLOR);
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
		_markerPict.Border.Color = (Color)Color.Transparent;
		_markerPict.Top = 2;
		_markerPict.Left = base.Width / 2;
		_markerPict.Picture = (Image)(object)Resource._304_Current;
		_markerPict.Height = ((Image)(object)_markerPict.Picture).Height;
		_markerPict.Width = ((Image)(object)_markerPict.Picture).Width;
		_marker.List.Add(_markerPict);
		_markerPictWidth = ((Image)(object)_markerPict.Picture).Width / 2;
	}

	protected void UpdateLastOnsetOffset()
	{
		SetOnsetOffset(_onset, _offset);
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
	}
}
