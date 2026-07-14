using System.ComponentModel;
using System.Drawing;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;

namespace GUIUtils
{

public partial class STGraphMiddle : STGraph
{
	private IContainer components;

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

	public STGraphMiddle()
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

	public override void UpdateSTLabels(double st, double slope, bool abs, bool positive)
	{
		base.UpdateSTLabels(st, slope, abs, positive);
		AnnotationText annotationText = (AnnotationText)_stAnnotsLabel.List[0];
		annotationText.Font = (Font)(object)new Font(((Font)(object)annotationText.Font).Name, 8f);
	}

	public override void SetBackground(GRAPH_LOCATION loc)
	{
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)Color.Transparent;
		imageBackground.Mode = ImageMode.Stretch;
		switch (loc)
		{
		case GRAPH_LOCATION.Level_1:
			imageBackground.Image = (Image)(object)Resource._603_bg_graph_L1;
			break;
		case GRAPH_LOCATION.Level_2:
			imageBackground.Image = (Image)(object)Resource._604_bg_graph_S1;
			break;
		case GRAPH_LOCATION.Level_3:
			imageBackground.Image = (Image)(object)Resource._605_bg_graph_R1;
			break;
		}
		base.Background = imageBackground;
	}
}
}
