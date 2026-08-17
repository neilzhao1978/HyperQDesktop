using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;

namespace GUIUtils
{
	public class BSPBarGraph : BSPGraph
	{
		public static Color BAR_NEGATIVE_ALT_COLOR1 = Color.FromArgb(207, 207, 207);

		public static Color BAR_NEGATIVE_COLOR1 = Color.FromArgb(157, 157, 157);

		public static Color BAR_NEGATIVE_ALT_COLOR2 = Color.FromArgb(134, 196, 235);

		public static Color BAR_NEGATIVE_COLOR2 = Color.FromArgb(56, 120, 167);

		public static Color BAR_POSITIVE_ALT_COLOR2 = Color.FromArgb(255, 119, 0);

		public static Color BAR_POSITIVE_COLOR2 = Color.FromArgb(250, 5, 3);

		public static Color BAR_NOISY_ALT_COLOR = Color.FromArgb(168, 168, 168);

		public static Color BAR_NOISY_COLOR = Color.FromArgb(122, 122, 122);

		protected SeriesAttributes _valData1;

		protected SeriesAttributes _valData2;

		protected SeriesAttributes _valData3Seperator;

		protected CustomGridLine _seperator1;

		protected CustomGridLine _seperator2;

		protected CustomGridLine _seperator3;

		public override void InitChart()
		{
			((ISupportInitialize)this).BeginInit();
			base.InitChart();
			_valData1 = new SeriesAttributes();
			_valData2 = new SeriesAttributes();
			_seperator1 = new CustomGridLine();
			_seperator2 = new CustomGridLine();
			_seperator3 = new CustomGridLine();
			Color color = Color.FromArgb(196, 196, 196);
			_seperator1.Color = color;
			_seperator1.Style = DashStyle.Solid;
			_seperator1.Value = 3.0;
			_seperator1.Width = 1;
			_seperator2.Color = color;
			_seperator2.Style = DashStyle.Solid;
			_seperator2.Value = 7.0;
			_seperator2.Width = 1;
			_seperator3.Color = color;
			_seperator3.Style = DashStyle.Solid;
			_seperator3.Value = 11.0;
			_seperator3.Width = 1;
			base.AxisX.CustomGridLines.AddRange(new CustomGridLine[3] { _seperator1, _seperator2, _seperator3 });
			base.PlotAreaMargin.Top = 3;
			base.PlotAreaMargin.Left = 39;
			base.PlotAreaMargin.Right = 3;
			base.PlotAreaMargin.Bottom = 3;
			base.ResizeRedraw = false;
			base.AxisX.Line.Color = Color.Transparent;
			base.AxisY.Line.Color = Color.Transparent;
			base.AllSeries.MarkerSize = 1;
			base.AxisX.Title.Alignment = StringAlignment.Far;
			base.AxisX.Grids.Minor.TickMark = TickMark.None;
			base.AxisX.Grids.Major.TickMark = TickMark.None;
			base.AxisX.Grids.Major.Visible = true;
			base.AxisX.Grids.Minor.Visible = false;
			base.AxisX.Grids.Major.Color = Color.Transparent;
			base.AxisX.Grids.Minor.Color = Color.Transparent;
			base.AxisX.Visible = true;
			base.AxisY.Grids.Minor.Visible = true;
			base.AxisY.Grids.Minor.Style = DashStyle.Solid;
			base.AxisY.Grids.Major.Style = DashStyle.Solid;
			base.AxisY.TextColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
			base.AxisX.TextColor = BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
			base.AxisX.Labels[0] = "I";
			base.AxisX.Labels[1] = "II";
			base.AxisX.Labels[2] = "III";
			base.AxisX.Labels[3] = "";
			base.AxisX.Labels[4] = "aVR";
			base.AxisX.Labels[5] = "aVL";
			base.AxisX.Labels[6] = "aVF";
			base.AxisX.Labels[7] = "";
			base.AxisX.Labels[8] = "V1";
			base.AxisX.Labels[9] = "V2";
			base.AxisX.Labels[10] = "V3";
			base.AxisX.Labels[11] = "";
			base.AxisX.Labels[12] = "V4";
			base.AxisX.Labels[13] = "V5";
			base.AxisX.Labels[14] = "V6";
			base.AllSeries.FillMode = ChartFX.WinForms.FillMode.Gradient;
			base.AllSeries.AlternateColor = Color.MintCream;
			base.AllSeries.PointLabels.Visible = true;
			base.AllSeries.PointLabels.TextColor = BSPGraph.DATA_LABEL_COLOR;
			base.AxisX.Min = 0.0;
			base.Data.InterpolateHidden = true;
			base.Highlight.Enabled = false;
			_valData1.Gallery = Gallery.Bar;
			_valData1.Volume = 45;
			_valData1.MarkerShape = MarkerShape.None;
			_valData2.Gallery = Gallery.Bar;
			_valData2.MarkerShape = MarkerShape.None;
			_valData2.Volume = 35;
			BackColor = Color.White;
			base.Series.AddRange(new SeriesAttributes[2] { _valData1, _valData2 });
			base.Data.Series = 2;
			base.Border = null;
			((ISupportInitialize)this).EndInit();
			SeriesAttributes seriesAttributes = new SeriesAttributes();
			seriesAttributes.Visible = false;
			base.Series.AddRange(new SeriesAttributes[1] { seriesAttributes });
			float[] data = new float[15];
			LoadGraph(data, 15, seriesAttributes.OriginalPosition);
		}

		public override Size GetSize()
		{
			return new Size(700, 162);
		}

		public override void SetBackground(GRAPH_LOCATION loc)
		{
			ImageBackground imageBackground = new ImageBackground();
			imageBackground.BackColor = Color.Transparent;
			imageBackground.Mode = ImageMode.Stretch;
			imageBackground.Image = Resource._113_HR_graph_V7;
			base.Background = imageBackground;
		}

		public void SetMinMaxY(float min, float max, float step)
		{
			base.AxisY.Max = max;
			base.AxisY.Min = min;
			base.AxisY.Step = step;
		}

		public virtual void SetLeadStatus(int lead, DATA_STATUS status)
		{
			int leadColumn = GetLeadColumn(lead);
			switch (status)
			{
			case DATA_STATUS.Negative:
				base.Points[_valData1.OriginalPosition, leadColumn].AlternateColor = BAR_NEGATIVE_ALT_COLOR2;
				base.Points[_valData1.OriginalPosition, leadColumn].Color = BAR_NEGATIVE_COLOR2;
				break;
			case DATA_STATUS.Noisy:
				base.Points[_valData1.OriginalPosition, leadColumn].AlternateColor = BAR_NOISY_ALT_COLOR;
				base.Points[_valData1.OriginalPosition, leadColumn].Color = BAR_NOISY_COLOR;
				break;
			case DATA_STATUS.Positive:
				base.Points[_valData1.OriginalPosition, leadColumn].AlternateColor = BAR_POSITIVE_ALT_COLOR2;
				base.Points[_valData1.OriginalPosition, leadColumn].Color = BAR_POSITIVE_COLOR2;
				break;
			}
		}

		protected static int GetLeadColumn(int lead)
		{
			if (lead < 3)
			{
				return lead;
			}
			if (lead < 6)
			{
				return lead + 1;
			}
			if (lead < 9)
			{
				return lead + 2;
			}
			return lead + 3;
		}
	}
}
