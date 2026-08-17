using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;

namespace GUIUtils
{
	public class HQGraphControl : BaseTrendControl
	{
		private Color backgroundColor = Color.FromArgb(205, 210, 215);
		private Color borderColor = Color.FromArgb(62, 101, 129);
		private Color innerBackgroundColor = Color.FromArgb(236, 236, 255);
		private int cornerRadius = 20;
		private float[] _xpositions;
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

		public HQGraphControl()
		{
			InitializeComponent();
			trendChart.PostPaint += trendChart_PostPaint;
		}

		public void InitChart()
		{
			trendChart.InitChart();
			graphAxisX.Init();
			graphAxisX.SetForeColor(Color.Black);
			graphAxisX.SetFont(new Font(BSPGraph.FONT.Name, 8.5f));
			graphAxisX.Location = new Point(graphAxisX.Left, base.Height - graphAxisX.Height - 15);
			graphAxisX.Width = base.Width - graphAxisX.Left;
			graphAxisX.Visible = true;
			_xpositions = graphAxisX.GetXPositions();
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

		public override void UpdateOnsetOffsetWarmUp(int onset, int offset)
		{
			trendChart.SetOnsetOffset(onset, offset, MarkersGraph.BACKGROUND_COLOR_WARMUP);
		}

		public override void UpdateOnsetOffsetRecovery(int onset, int offset)
		{
		}

		public override void UpdateMarkerSections(int stress, int recovery, int duration)
		{
			trendChart.SetOnsetOffset(stress, recovery, duration);
		}

		public void DrawCorners(Graphics source, Rectangle bounds)
		{
			Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(backgroundColor);
			GraphicsHelper.DrawRoundedRectangle(graphics, bounds, cornerRadius, borderColor, innerBackgroundColor);
			for (int i = 0; i < bitmap.Width; i++)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					if (bitmap.GetPixel(i, j) == backgroundColor)
					{
						GraphicsHelper.PutPixel(source, i, j, backgroundColor);
					}
				}
			}
		}

		private Image CreateBackgroundImage()
		{
			Bitmap bitmap = new Bitmap(base.Width, base.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			int axisLeft = graphAxisX.Location.X;
			int frameWidth = base.Size.Width - axisLeft;
			graphics.Clear(backgroundColor);
			GraphicsHelper.DrawRoundedRectangle(graphics, new Rectangle(axisLeft, 1, frameWidth, base.Height - graphAxisX.Height), cornerRadius, borderColor, innerBackgroundColor);
			return bitmap;
		}

		private Image CreateBackgroundImage(Image frame)
		{
			Bitmap bitmap = new Bitmap(base.Width, base.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			int leftMargin = (int)Math.Ceiling((double)base.Width / 20.0);
			int frameWidth = base.Size.Width - (leftMargin + 5);
			graphics.DrawImage(frame, new Rectangle(leftMargin, 0, frameWidth, base.Height - graphAxisX.Height - 20));
			return bitmap;
		}

		public void SetBackground()
		{
			ImageBackground imageBackground = new ImageBackground();
			imageBackground.BackColor = backgroundColor;
			imageBackground.Mode = ImageMode.Stretch;
			imageBackground.Image = CreateBackgroundImage();
			trendChart.Background = imageBackground;
		}

		public void SetBackground(Image bkInage)
		{
			ImageBackground imageBackground = new ImageBackground();
			imageBackground.BackColor = backgroundColor;
			imageBackground.Mode = ImageMode.Stretch;
			imageBackground.Image = CreateBackgroundImage(bkInage);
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
			LoadGraph(data, status, size, startZeroPos, totalAxisX, -1, -1);
		}

		public void LoadGraph(float[] data, BSPGraph.DATA_STATUS status, int size, int startZeroPos, int totalAxisX, int minRCQIndex, int maxRCQIndex)
		{
			trendChart.ShowMarker(show: true);
			int axisPointCount = graphAxisX.Init(0, totalAxisX);
			_xpositions = graphAxisX.GetXPositions();
			trendChart.InitDummy(axisPointCount);
			trendChart.LoadGraph(data, status, size, minRCQIndex, maxRCQIndex);
			trendChart.UpdateSizeNow();
		}

		private void trendChart_PostPaint(object sender, CustomPaintEventArgs e)
		{
			if (_xpositions != null && _xpositions.Length != 0)
			{
				int axisTop = base.Height - graphAxisX.Height;
				float[] xpositions = _xpositions;
				foreach (float xPos in xpositions)
				{
					e.Graphics.DrawLine(new Pen(new SolidBrush(Color.Red)), new PointF(xPos, axisTop), new PointF(xPos, axisTop + 50));
				}
			}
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

		public void UpdateDiffRelLabel(float diff, float rel, float minRelReduction, float minAbsReduction)
		{
			trendChart.UpdateDiffRelLabel(diff, rel, minRelReduction, minAbsReduction);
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

		public override void Paint(Graphics g, Rectangle rChart)
		{
			base.Paint(g, rChart);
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
			this.trendChart.IsBlackWhite = false;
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
	}
}
