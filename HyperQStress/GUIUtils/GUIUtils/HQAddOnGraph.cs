using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ChartFX.WinForms.Adornments;
using CommonUtils;

namespace GUIUtils
{
	public class HQAddOnGraph : BaseTrendControl
	{
		private static readonly string SZ_GreekMu = new string('μ', 1) + "V)";
		private IContainer components;
		private new RMSAddOnGraph trendChart;
		private new GraphAxisX graphAxisX;
		protected BSPLabel bspLabelHQRed;
		protected BSPLabel bspLabelLead;

		public Bitmap BackgroundImg
		{
			get
			{
				return trendChart.BackgroundImg;
			}
			set
			{
				trendChart.BackgroundImg = value;
			}
		}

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

		public HQAddOnGraph()
		{
			InitializeComponent();
		}

		public void InitChart()
		{
			trendChart.InitChart();
			_zeroPos = -1;
			_numPoints = 0;
		}

		public void InitBlackWhite()
		{
			trendChart.IsBlackWhite = true;
		}

		public new void CopyChart(BaseTrendControl c)
		{
			if (c != null)
			{
				base.CopyChart(c);
				bspLabelHQRed = ((HQAddOnGraph)c).bspLabelHQRed;
				bspLabelLead = ((HQAddOnGraph)c).bspLabelLead;
			}
		}

		public override void UpdateOnsetOffset(int onset, int offset)
		{
			trendChart.SetOnsetOffset(onset, offset);
		}

		public void DisplayRMS(bool show)
		{
			trendChart.DisplayRMS(show);
		}

		public void ClearBackImage()
		{
			trendChart.ClearBackImage();
		}

		public void LoadGraph(float[] data, BSPGraph.DATA_STATUS status, int size, int startZeroPos, int totalAxisX)
		{
			trendChart.ShowMarker(show: true);
			int axisPointCount = graphAxisX.Init(startZeroPos, totalAxisX);
			trendChart.InitDummy(axisPointCount);
			trendChart.LoadGraph(data, status, size);
			trendChart.UpdateSizeNow();
		}

		public int AddRMSData(int pos, float val, BSPGraph.DATA_STATUS status)
		{
			return trendChart.AddData(pos, val, status);
		}

		public void ScaleAxisY()
		{
			trendChart.ScaleAxisY();
		}

		public void AddLeadLabel(string lead)
		{
			bspLabelLead.Text = lead;
		}

		public void SetStatus(BSPGraph.DATA_STATUS status)
		{
			if (status == BSPGraph.DATA_STATUS.Positive)
			{
				bspLabelHQRed.ForeColor = BSPGraph.DATA_LABEL_COLOR_RED;
			}
			else
			{
				bspLabelHQRed.ForeColor = Color.White;
			}
		}

		public override void Paint(Graphics g, Rectangle rChart)
		{
			if (BSPGraph.COLOR_CURVES && bspLabelHQRed.ForeColor != Color.White)
			{
				Color colorByStatus = BSPGraph.GetColorByStatus(BSPGraph.DATA_STATUS.Positive);
				trendChart.Series[0].Color = colorByStatus;
			}
			base.Paint(g, rChart);
			g.DrawString(bspLabelLead.Text, bspLabelLead.Font, new SolidBrush(Color.Black), rChart.Location.X + 28, rChart.Location.Y + 3);
			Color labelColor = bspLabelHQRed.ForeColor;
			if (labelColor == Color.White)
			{
				labelColor = BSPGraph.DATA_LABEL_COLOR;
			}
			Font font = new Font(bspLabelHQRed.Font.FontFamily, 8.25f);
			int labelWidth = (int)Math.Ceiling(g.MeasureString(bspLabelHQRed.Text ?? string.Empty, font).Width);
			g.DrawString(bspLabelHQRed.Text, font, new SolidBrush(labelColor), rChart.Location.X + rChart.Width - 6 - labelWidth, rChart.Location.Y + 4);
		}

		public void UpdateDiffRelLabel(float diff, float rel)
		{
			if (!float.IsNaN(diff) || !float.IsNaN(rel))
			{
				StringBuilder labelBuilder = new StringBuilder();
				string diffText = NumberConverter.Display(Math.Abs(diff), 1, round: true);
				if (float.IsNaN(diff))
				{
					labelBuilder.Append(Resource.NoReduction);
				}
				else
				{
					string relText = (float.IsNaN(rel) ? 0f : rel).ToString("0.0");
					if (diffText == "0")
					{
						diffText = "0.0";
					}
					labelBuilder.Append(relText);
					labelBuilder.Append("% (");
					labelBuilder.Append(diffText);
					labelBuilder.Append(" ");
					labelBuilder.Append(SZ_GreekMu);
				}
				bspLabelHQRed.Text = labelBuilder.ToString();
			}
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
			ChartFX.WinForms.Adornments.SolidBackground solidBackground = new ChartFX.WinForms.Adornments.SolidBackground();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.HQAddOnGraph));
			this.graphAxisX = new GUIUtils.GraphAxisX();
			this.trendChart = new GUIUtils.RMSAddOnGraph();
			this.bspLabelHQRed = new GUIUtils.BSPLabel();
			this.bspLabelLead = new GUIUtils.BSPLabel();
			((System.ComponentModel.ISupportInitialize)this.trendChart).BeginInit();
			base.SuspendLayout();
			this.graphAxisX.BackColor = System.Drawing.Color.Transparent;
			this.graphAxisX.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.graphAxisX.ForeColor = System.Drawing.Color.FromArgb(19, 65, 97);
			this.graphAxisX.Location = new System.Drawing.Point(24, 104);
			this.graphAxisX.Name = "graphAxisX";
			this.graphAxisX.Size = new System.Drawing.Size(151, 25);
			this.graphAxisX.TabIndex = 2;
			solidBackground.AssemblyName = "ChartFX.WinForms.Adornments";
			this.trendChart.Background = solidBackground;
			this.trendChart.BackgroundImg = null;
			this.trendChart.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			this.trendChart.ForeColor = System.Drawing.Color.White;
			this.trendChart.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.trendChart.LegendBox.Visible = false;
			this.trendChart.Location = new System.Drawing.Point(0, 15);
			this.trendChart.Name = "trendChart";
			this.trendChart.Size = new System.Drawing.Size(178, 89);
			this.trendChart.TabIndex = 0;
			this.bspLabelHQRed.AntiAlias = true;
			this.bspLabelHQRed.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.bspLabelHQRed.ForeColor = System.Drawing.Color.White;
			this.bspLabelHQRed.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabelHQRed.ImagePosition");
			this.bspLabelHQRed.Location = new System.Drawing.Point(48, -4);
			this.bspLabelHQRed.Name = "bspLabelHQRed";
			this.bspLabelHQRed.Size = new System.Drawing.Size(125, 16);
			this.bspLabelHQRed.TabIndex = 3;
			this.bspLabelHQRed.Text = "--";
			this.bspLabelHQRed.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.bspLabelLead.AntiAlias = true;
			this.bspLabelLead.AutoSize = true;
			this.bspLabelLead.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.bspLabelLead.ForeColor = System.Drawing.Color.White;
			this.bspLabelLead.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabelLead.ImagePosition");
			this.bspLabelLead.Location = new System.Drawing.Point(19, -4);
			this.bspLabelLead.Name = "bspLabelLead";
			this.bspLabelLead.Size = new System.Drawing.Size(39, 16);
			this.bspLabelLead.TabIndex = 4;
			this.bspLabelLead.Text = "Lead";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			base.Controls.Add(this.graphAxisX);
			base.Controls.Add(this.bspLabelLead);
			base.Controls.Add(this.bspLabelHQRed);
			base.Controls.Add(this.trendChart);
			base.Name = "HQAddOnGraph";
			base.Size = new System.Drawing.Size(179, 136);
			((System.ComponentModel.ISupportInitialize)this.trendChart).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
