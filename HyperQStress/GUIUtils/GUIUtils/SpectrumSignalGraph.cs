using System.ComponentModel;
using System.Drawing;
using ChartFX.WinForms;
using log4net;

namespace GUIUtils
{
	public class SpectrumSignalGraph : BSPGraph
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(RestHQGraph));
		private SeriesAttributes _spectrumData;

		public override void InitChart()
		{
			((ISupportInitialize)this).BeginInit();
			base.InitChart();
			base.PlotAreaMargin.Top = 1;
			base.PlotAreaMargin.Left = 27;
			base.PlotAreaMargin.Right = 2;
			base.PlotAreaMargin.Bottom = 1;
			base.AxisY.Title.Alignment = StringAlignment.Near;
			base.AxisY.Title.Font = new Font(BSPGraph.FONT.Name, 1f);
			base.AxisY.Font = new Font(BSPGraph.FONT.Name, 8f);
			base.AxisY.LabelTrimming = StringTrimming.Character;
			base.AxisX.Font = new Font(BSPGraph.FONT.Name, 8f);
			base.AxisY.Step = 4.0;
			base.AxisY.MinorStep = 2.0;
			base.AxisX.MinorStep = 10.0;
			base.AxisX.Step = 180.0;
			double labelValue = 1.0 / 60.0;
			base.AxisX.LabelValue = labelValue;
			base.Extensions.Clear();
			_spectrumData = new SeriesAttributes();
			_spectrumData.Color = GetColor(DATA_STATUS.Negative);
			_spectrumData.Line.Width = 1;
			_spectrumData.MarkerShape = MarkerShape.None;
			_spectrumData = new SeriesAttributes();
			base.Series.AddRange(new SeriesAttributes[1] { _spectrumData });
			((ISupportInitialize)this).EndInit();
		}

		public override void SetBackground(GRAPH_LOCATION loc)
		{
		}

		public override Size GetSize()
		{
			return new Size(172, 78);
		}

		public void LoadSpectrumData(float[] data, int size)
		{
			for (int i = 0; i < size; i++)
			{
				float value = data[i];
				if (!float.IsNaN(value))
				{
					base.Data.Y[_spectrumData.OriginalPosition, i] = value;
				}
			}
			Refresh();
		}
	}
}
