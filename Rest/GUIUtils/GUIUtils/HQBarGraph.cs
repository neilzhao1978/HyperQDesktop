using System.Drawing;
using ChartFX.WinForms;

namespace GUIUtils;

public class HQBarGraph : BSPBarGraph
{
	public override void InitChart()
	{
		base.InitChart();
		SetMinMaxY(-100f, 0f, 20f);
		base.AxisY.LabelValue = -1.0;
		base.AxisY.TextColor = (Color)BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
		base.AxisX.TextColor = (Color)BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
		_valData1.PointLabels.Format = "%L";
		_valData1.Gallery = Gallery.Bar;
		_valData1.Volume = 50;
		_valData1.Color = (Color)Color.FromArgb(195, 221, 226);
		_valData1.AlternateColor = (Color)BSPGraph.DATA_LABEL_COLOR;
	}

	public override void SetLeadStatus(int lead, DATA_STATUS status)
	{
		AxisSection axisSection = new AxisSection();
		base.AxisX.Sections.Add(axisSection);
		axisSection.BackColor = (Color)Color.Transparent;
		axisSection.From = lead;
		axisSection.To = lead;
		axisSection.Grids.Major.Visible = false;
		switch (status)
		{
		case DATA_STATUS.Negative:
			axisSection.FontStyle = FontStyle.Regular;
			axisSection.TextColor = (Color)BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
			base.Points[_valData1.OriginalPosition, lead].AlternateColor = (Color)BSPGraph.NEGATIVE_COLOR;
			base.Points[_valData1.OriginalPosition, lead].PointLabels.TextColor = (Color)BSPGraph.NEGATIVE_COLOR;
			break;
		case DATA_STATUS.Noisy:
			axisSection.FontStyle = FontStyle.Regular;
			axisSection.TextColor = (Color)BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
			base.Points[_valData1.OriginalPosition, lead].AlternateColor = (Color)BSPGraph.NOISY_COLOR;
			base.Points[_valData1.OriginalPosition, lead].PointLabels.TextColor = (Color)BSPGraph.NOISY_COLOR;
			break;
		case DATA_STATUS.Positive:
			axisSection.FontStyle = FontStyle.Bold;
			axisSection.TextColor = (Color)Color.Red;
			base.Points[_valData1.OriginalPosition, lead].AlternateColor = (Color)Color.Red;
			base.Points[_valData1.OriginalPosition, lead].PointLabels.TextColor = (Color)Color.Red;
			break;
		}
	}

	public void UpdateVal(int lead, int val, DATA_STATUS stat)
	{
		base.Data.Y[_valData1.OriginalPosition, lead] = -val;
		base.Points[_valData1.OriginalPosition, lead].Text = val.ToString();
		SetLeadStatus(lead, stat);
		Refresh();
	}
}
