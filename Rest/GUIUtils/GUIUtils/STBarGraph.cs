using System.Drawing;
using ChartFX.WinForms.Adornments;
using CommonUtils;

namespace GUIUtils;

public class STBarGraph : BSPBarGraph
{
	public override void InitChart()
	{
		base.InitChart();
		base.ToolTipFormat = "%L";
		SetMinMaxY(-4f, 4f, 2f);
		base.AxisY.MinorStep = 1.0;
		_valData1.Volume = 65;
		_valData2.Volume = 35;
		base.PlotAreaMargin.Right = 3;
		base.PlotAreaMargin.Top = 2;
		base.AxisY.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 7.5f);
		base.AxisX.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 7.75f);
		base.AllSeries.PointLabels.Visible = false;
		base.AxisY.TextColor = (Color)BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
		base.AxisX.TextColor = (Color)BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
		_valData2.AlternateColor = (Color)BSPBarGraph.BAR_NEGATIVE_ALT_COLOR1;
		_valData2.Color = (Color)BSPBarGraph.BAR_NEGATIVE_COLOR1;
		_valData1.AlternateColor = (Color)BSPBarGraph.BAR_NEGATIVE_ALT_COLOR2;
		_valData1.Color = (Color)BSPBarGraph.BAR_NEGATIVE_COLOR2;
	}

	public override Size GetSize()
	{
		return new Size(784, 123);
	}

	public void UpdateVal(int lead, float stval, float stslp, DATA_STATUS stat)
	{
		int leadColumn = BSPBarGraph.GetLeadColumn(lead);
		if (!float.IsNaN(stval) && !float.IsNaN(stslp))
		{
			base.Data.Y[_valData1.OriginalPosition, leadColumn] = stval;
			base.Data.Y[_valData2.OriginalPosition, leadColumn] = stslp;
			string text = NumberConverter.Display(stslp, 1, round: true);
			string text2 = NumberConverter.Display(stval, 1, round: true);
			base.Points[_valData1.OriginalPosition, leadColumn].Text = text2;
			base.Points[_valData2.OriginalPosition, leadColumn].Text = text;
			SetLeadStatus(lead, stat);
		}
		else
		{
			base.Data.Y[_valData1.OriginalPosition, leadColumn] = 0.0;
			base.Data.Y[_valData2.OriginalPosition, leadColumn] = 0.0;
			base.Points[_valData1.OriginalPosition, leadColumn].Text = string.Empty;
			base.Points[_valData2.OriginalPosition, leadColumn].Text = string.Empty;
			SetLeadStatus(lead, stat);
		}
	}

	public override void SetLeadStatus(int lead, DATA_STATUS status)
	{
		int leadColumn = BSPBarGraph.GetLeadColumn(lead);
		switch (status)
		{
		case DATA_STATUS.Negative:
			base.Points[_valData1.OriginalPosition, leadColumn].AlternateColor = (Color)BSPBarGraph.BAR_NEGATIVE_ALT_COLOR2;
			base.Points[_valData1.OriginalPosition, leadColumn].Color = (Color)BSPBarGraph.BAR_NEGATIVE_COLOR2;
			break;
		case DATA_STATUS.Noisy:
			base.Points[_valData1.OriginalPosition, leadColumn].AlternateColor = (Color)BSPBarGraph.BAR_NEGATIVE_ALT_COLOR2;
			base.Points[_valData1.OriginalPosition, leadColumn].Color = (Color)BSPBarGraph.BAR_NEGATIVE_COLOR2;
			break;
		case DATA_STATUS.Positive:
			base.Points[_valData1.OriginalPosition, leadColumn].AlternateColor = (Color)BSPBarGraph.BAR_POSITIVE_ALT_COLOR2;
			base.Points[_valData1.OriginalPosition, leadColumn].Color = (Color)BSPBarGraph.BAR_POSITIVE_COLOR2;
			break;
		}
	}

	public override void SetBackground(GRAPH_LOCATION loc)
	{
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)Color.Transparent;
		imageBackground.Mode = ImageMode.Stretch;
		imageBackground.Image = (Image)(object)Resource._606_bg_graph_L;
		base.Background = imageBackground;
	}
}
