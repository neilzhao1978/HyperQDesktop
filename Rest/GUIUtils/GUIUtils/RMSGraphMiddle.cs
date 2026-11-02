using System.ComponentModel;
using System.Drawing;
using ChartFX.WinForms.Adornments;

namespace GUIUtils
{

public partial class RMSGraphMiddle : RMSGraph
{
	private IContainer components;

	public RMSGraphMiddle()
	{
		InitializeComponent();
	}

	public override void InitChart()
	{
		((ISupportInitialize)this).BeginInit();
		base.InitChart();
		base.PlotAreaMargin.Right = 2;
		base.PlotAreaMargin.Top = 2;
		base.AxisX.TextColor = (Color)Color.Transparent;
		base.AxisY.TextColor = (Color)BSPGraph.CENTRAL_AXIS_LABELS_COLOR;
		((ISupportInitialize)this).EndInit();
	}

	public override Size GetSize()
	{
		return new Size(259, 123);
	}

	public override void SetBackground(GRAPH_LOCATION loc)
	{
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)Color.Transparent;
		imageBackground.Mode = ImageMode.Stretch;
		imageBackground.Image = (Image)(object)Resource.rms_bk;
		base.Background = imageBackground;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
	}
}
}
