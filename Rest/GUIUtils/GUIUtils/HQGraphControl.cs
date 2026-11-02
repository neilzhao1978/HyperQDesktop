using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ChartFX.WinForms.Adornments;

namespace GUIUtils
{

public partial class HQGraphControl : BaseTrendControl
{
	private IContainer components;

	private new RMSGraph trendChart;

	private new GraphAxisX graphAxisX;

	public BSPGraph.GRAPH_LOCATION GraphLocation
	{
		get
		{
			return trendChart.GraphLocation;
		}
		set
		{
			trendChart.GraphLocation = value;
		}
	}

	public int GraphWidth => trendChart.Width;

	public int GraphHeight => trendChart.Height;

	public override BackgroundMarkerGraph TrendChart => trendChart;

	public override GraphAxisX GraphAxis => graphAxisX;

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
		this.graphAxisX = new GUIUtils.GraphAxisX();
		this.trendChart = new GUIUtils.RMSGraph();
		((System.ComponentModel.ISupportInitialize)this.trendChart).BeginInit();
		base.SuspendLayout();
		this.graphAxisX.BackColor = System.Drawing.Color.Transparent;
		this.graphAxisX.Font = new System.Drawing.Font("Tahoma", 8f);
		this.graphAxisX.ForeColor = System.Drawing.Color.FromArgb(206, 226, 239);
		this.graphAxisX.Location = new System.Drawing.Point(25, 109);
		this.graphAxisX.Name = "graphAxisX";
		this.graphAxisX.Size = new System.Drawing.Size(232, 25);
		this.graphAxisX.TabIndex = 2;
		this.trendChart.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
		this.trendChart.LegendBox.Visible = false;
		this.trendChart.Location = new System.Drawing.Point(0, 0);
		this.trendChart.Name = "trendChart";
		this.trendChart.Size = new System.Drawing.Size(258, 126);
		this.trendChart.TabIndex = 0;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Transparent;
		base.Controls.Add(this.graphAxisX);
		base.Controls.Add(this.trendChart);
		base.Name = "HQGraphControl";
		base.Size = new System.Drawing.Size(262, 134);
		((System.ComponentModel.ISupportInitialize)this.trendChart).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public HQGraphControl()
	{
		InitializeComponent();
	}

	public void InitChart()
	{
		trendChart.InitChart();
		graphAxisX.Init();
		graphAxisX.SetForeColor(Color.Black);
		graphAxisX.SetFont(new Font(BSPGraph.FONT.Name, 7.5f));
		_zeroPos = -1;
		_numPoints = 0;
	}

	public void InitBlackWhite()
	{
		trendChart.IsBlackWhite = true;
	}

	public override void UpdateOnsetOffset(int onset, int offset)
	{
		trendChart.SetOnsetOffset(onset, offset);
	}

	public void SetBackground(Image bkInage)
	{
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)Color.Transparent;
		imageBackground.Mode = ImageMode.Stretch;
		imageBackground.Image = (Image)(object)bkInage;
		trendChart.Background = imageBackground;
	}

	public void DisplayRMS(bool show)
	{
		trendChart.DisplayRMS(show);
		if (show)
		{
			graphAxisX.SetForeColor(Color.Black);
		}
		else
		{
			graphAxisX.SetForeColor(Color.Transparent);
		}
	}

	public void ClearBackImage()
	{
		trendChart.ClearBackImage();
	}

	public void LoadGraph(float[] data, BSPGraph.DATA_STATUS status, int size, int startZeroPos, int totalAxisX)
	{
		trendChart.ShowMarker(show: true);
		int size2 = graphAxisX.Init(startZeroPos, totalAxisX);
		trendChart.InitDummy(size2);
		trendChart.LoadGraph(data, status, size);
		trendChart.UpdateSizeNow();
	}

	public void UpdateBackImage(Bitmap bckImage)
	{
		trendChart.UpdateBackImage(bckImage);
	}

	public void AddRMSData(int pos, float val, BSPGraph.DATA_STATUS status)
	{
		trendChart.AddData(pos, val, status);
	}

	public void SetStatus(BSPGraph.DATA_STATUS status)
	{
		trendChart.SetStatus(status);
	}

	public void ScaleAxisY()
	{
		trendChart.ScaleAxisY();
	}

	public void UpdateDiffRelLabel(float diff, float rel)
	{
		trendChart.UpdateDiffRelLabel(diff, rel);
	}

	public void AddLeadLabel(string lead)
	{
		trendChart.AddLeadLabel(lead);
	}

	public new void ShowMarker(bool show)
	{
		trendChart.ShowMarker(show);
	}

	public void RemoveMarker()
	{
		trendChart.RemoveMarker();
	}

	public void UpdateTimeMarker(int time)
	{
		trendChart.UpdateTimeMarker(time);
	}
}
}
