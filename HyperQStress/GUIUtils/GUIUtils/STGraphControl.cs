using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class STGraphControl : BaseTrendControl
	{
		private IContainer components;

		protected new STGraph trendChart;

		protected new GraphAxisX graphAxisX;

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

		public override BackgroundMarkerGraph TrendChart => trendChart;

		public override GraphAxisX GraphAxis => graphAxisX;

		public STGraphControl()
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

		public override void UpdateOnsetOffset(int onset, int offset)
		{
			trendChart.SetOnsetOffset(onset, offset);
		}

		public void LoadGraph(float[] data, float[] slopeData, int[] status, int size, int startZeroPos, int totalAxisX)
		{
			trendChart.ShowMarker(show: true);
			int size2 = graphAxisX.Init(startZeroPos, totalAxisX);
			trendChart.InitDummy(size2);
			trendChart.LoadGraph(data, slopeData, status, size);
		}

		public void SlopeVisible(bool visible)
		{
			trendChart.SlopeVisible(visible);
		}

		public void AddSTData(int pos, float val, float slopeVal, BSPGraph.DATA_STATUS status)
		{
			trendChart.AddData(pos, val, slopeVal, status);
		}

		public void AddLeadLabel(string lead)
		{
			trendChart.AddLeadLabel(lead);
		}

		public void UpdateSTLabels(double st, double slope, bool abs, bool positive)
		{
			trendChart.UpdateSTLabels(st, slope, abs, positive);
		}

		public void UpdateTimeMarker(int time)
		{
			trendChart.UpdateTimeMarker(time);
		}

		public int GetTimeMarkerLocation()
		{
			return trendChart.GetTimeMarkerLocation();
		}

		public new void ShowMarker(bool show)
		{
			trendChart.ShowMarker(show);
		}

		public override void Refresh()
		{
			trendChart.Refresh();
		}

		public void InitBlackWhite()
		{
			trendChart.IsBlackWhite = true;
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
			this.graphAxisX = new GUIUtils.GraphAxisX();
			this.trendChart = new GUIUtils.STGraph();
			((System.ComponentModel.ISupportInitialize)this.trendChart).BeginInit();
			base.SuspendLayout();
			this.graphAxisX.BackColor = System.Drawing.Color.Transparent;
			this.graphAxisX.Font = new System.Drawing.Font("Tahoma", 8f);
			this.graphAxisX.ForeColor = System.Drawing.Color.FromArgb(206, 226, 239);
			this.graphAxisX.Location = new System.Drawing.Point(25, 109);
			this.graphAxisX.Name = "graphAxisX";
			this.graphAxisX.Size = new System.Drawing.Size(232, 25);
			this.graphAxisX.TabIndex = 1;
			this.trendChart.AxisX.ForceZero = false;
			this.trendChart.AxisY.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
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
			base.Name = "STGraphControl";
			base.Size = new System.Drawing.Size(262, 134);
			((System.ComponentModel.ISupportInitialize)this.trendChart).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
