using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{

public partial class BaseTrendControl : UserControl
{
	private IContainer components;

	protected STGraph trendChart;

	protected GraphAxisX graphAxisX;

	protected int _zeroPos;

	protected int _numPoints;

	public virtual BackgroundMarkerGraph TrendChart => trendChart;

	public virtual GraphAxisX GraphAxis => graphAxisX;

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
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
	}

	public BaseTrendControl()
	{
		InitializeComponent();
	}

	public virtual void UpdateOnsetOffset(int onset, int offset)
	{
	}

	public void ResizeChart(int width, int height)
	{
		base.Width = width;
		base.Height = height;
		TrendChart.Width = width - 4;
		TrendChart.Height = height - 8;
		GraphAxis.Width = width - 30;
	}

	public void CopyChart(BaseTrendControl c)
	{
		if (c != null)
		{
			TrendChart.Copy(c.TrendChart);
			ShowMarker(show: false);
			GraphAxis.Copy(c.GraphAxis);
		}
	}

	public void ShowMarker(bool show)
	{
		TrendChart.ShowMarker(show);
	}

	public new virtual void Paint(Graphics g, Rectangle rChart)
	{
		TrendChart.AxisX.TextColor = (Color)Color.Transparent;
		TrendChart.Paint(g, rChart);
		GraphAxis.Font = (Font)(object)TrendChart.AxisY.Font;
		GraphAxis.Paint(g, new Point(rChart.Location.X + 25, rChart.Location.Y + rChart.Height - 20));
	}
}
}
