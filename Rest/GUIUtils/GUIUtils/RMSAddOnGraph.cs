using System.ComponentModel;
using System.Drawing;
using ChartFX.WinForms.Adornments;

namespace GUIUtils;

public class RMSAddOnGraph : RMSGraph
{
	private Bitmap _backImg;

	public Bitmap BackgroundImg
	{
		get
		{
			return _backImg;
		}
		set
		{
			_backImg = value;
		}
	}

	public override void InitChart()
	{
		((ISupportInitialize)this).BeginInit();
		base.InitChart();
		base.PlotAreaMargin.Top = 1;
		base.PlotAreaMargin.Left = 27;
		base.PlotAreaMargin.Right = 2;
		base.PlotAreaMargin.Bottom = 1;
		base.Border = null;
		base.AxisY.Title.Alignment = StringAlignment.Near;
		base.AxisY.Title.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 1f);
		base.AxisY.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 8f);
		base.AxisY.LabelTrimming = StringTrimming.Character;
		base.AxisX.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 8f);
		base.AxisY.Step = 4.0;
		base.AxisY.MinorStep = 2.0;
		base.AxisX.MinorStep = 10.0;
		base.AxisX.Step = 180.0;
		double labelValue = 1.0 / 60.0;
		base.AxisX.LabelValue = labelValue;
		base.Extensions.Clear();
		((ISupportInitialize)this).EndInit();
	}

	public override Size GetSize()
	{
		return new Size(172, 78);
	}

	public override void SetBackground(GRAPH_LOCATION loc)
	{
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)Color.Transparent;
		imageBackground.Mode = ImageMode.Stretch;
		if (_backImg != null)
		{
			imageBackground.Image = (Image)(object)_backImg;
		}
		base.Background = imageBackground;
		Refresh();
	}
}
