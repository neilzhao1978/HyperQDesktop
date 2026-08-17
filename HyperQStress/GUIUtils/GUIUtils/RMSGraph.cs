using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;
using CommonUtils;
using HyperQAnalysis.Settings;

namespace GUIUtils
{
	public class RMSGraph : BackgroundMarkerGraph
	{
		public static readonly int RMS_DATA_STEP = 10;
		private SeriesAttributes _rmsData;
		private Annotations _annotsLabel;
		protected static readonly string SZ_GreekMu = new string('μ', 1) + "V)";
		protected static double _maxVal = 4.0;
		protected static double _axisYVal = 4.0;
		protected DATA_STATUS _status;
		private double INVALID_RMS_VAL = 100.0;
		private Color _saveLabelColor = BSPGraph.DATA_LABEL_COLOR;
		private bool _isBlackWhite;

		private SeriesAttributes MinMaxSeries => new SeriesAttributes
		{
			Color = Color.Black,
			FillMode = ChartFX.WinForms.FillMode.Solid,
			MarkerShape = MarkerShape.VerticalLine,
			MarkerSize = 4
		};

		public bool IsBlackWhite
		{
			get
			{
				return _isBlackWhite;
			}
			set
			{
				_isBlackWhite = value;
			}
		}

		public DATA_STATUS Status => _status;

		public string RmsLabel
		{
			get
			{
				string label = string.Empty;
				if (_annotsLabel != null)
				{
					label = ((AnnotationText)_annotsLabel.List[0]).Text;
				}
				return label;
			}
		}

		public override void InitChart()
		{
			((ISupportInitialize)this).BeginInit();
			base.InitChart();
			base.PlotAreaMargin.Top = 2;
			base.PlotAreaMargin.Left = 27;
			base.PlotAreaMargin.Right = 2;
			base.PlotAreaMargin.Bottom = 25;
			base.Border = null;
			base.AxisY.Title.Alignment = StringAlignment.Center;
			base.AxisY.Title.Font = new Font(BSPGraph.FONT.Name, 7f);
			base.AxisY.Font = new Font(BSPGraph.FONT.Name, 7.5f);
			base.AxisX.Font = new Font(BSPGraph.FONT.Name, 7.75f);
			base.AxisX.Grids.Major.Style = DashStyle.Solid;
			base.AxisY.Grids.Major.Style = DashStyle.Solid;
			base.AxisX.Line.Color = Color.Transparent;
			base.AxisY.Line.Color = Color.Transparent;
			base.AllSeries.MarkerSize = 0;
			base.AxisX.Grids.Minor.Visible = false;
			base.AxisX.Grids.Major.Visible = false;
			base.AxisX.Grids.Minor.TickMark = TickMark.None;
			base.AxisY.Grids.Minor.TickMark = TickMark.None;
			base.AxisY.Grids.Minor.Visible = true;
			base.AxisX.Visible = false;
			base.AxisY.Max = 6.0;
			base.AxisY.Min = 0.0;
			base.AxisY.Step = 2.0;
			base.AxisY.MinorStep = 1.0;
			base.AxisX.Min = 0.0;
			base.AxisX.MinorStep = 1.0;
			base.AxisX.MinorStep = 20000.0;
			base.AxisX.Step = 25000.0;
			base.Data.InterpolateHidden = true;
			_rmsData = new SeriesAttributes();
			_rmsData.Color = GetColor(DATA_STATUS.Negative);
			_rmsData.Line.Width = 2;
			_rmsData.MarkerShape = MarkerShape.None;
			base.Series.AddRange(new SeriesAttributes[3] { _rmsData, MinMaxSeries, MinMaxSeries });
			base.ToolTips = false;
			InitYAxis();
			isSignificantReduction = false;
			InitDummy(GraphAxisX.EXPAND_AXIS[0]);
			((ISupportInitialize)this).EndInit();
		}

		public override Size GetSize()
		{
			return new Size(base.Parent.Width, base.Parent.Height - 20);
		}

		public override void Copy(BSPGraph parentGraph)
		{
			base.Copy(parentGraph);
			RMSGraph rMSGraph = (RMSGraph)parentGraph;
			ClearBackImage();
			DisplayRMS(show: true);
			base.Extensions.Clear();
			_annotsLabel = null;
			AddLeadLabel(parentGraph.LeadLabel);
			AddRmsLabel(rMSGraph.RmsLabel);
			SetStatus(rMSGraph.Status);
			if (_isBlackWhite)
			{
				InitBlackWhite();
			}
		}

		public void DisplayRMS(bool show)
		{
			if (show)
			{
				base.Series[0].Visible = true;
				base.Series[1].Visible = true;
				base.Series[2].Visible = true;
				base.AxisX.Grids.Major.Visible = true;
				base.AxisY.Grids.Major.Visible = true;
				base.AxisY.Grids.Minor.Visible = true;
				base.AxisY.TextColor = Color.Black;
				UpdateLastOnsetOffset();
				ShowMarker(show: true);
				if (_annotsLabel != null)
				{
					((AnnotationText)_annotsLabel.List[0]).TextColor = _saveLabelColor;
				}
				return;
			}
			base.Series[0].Visible = false;
			base.Series[1].Visible = false;
			base.Series[2].Visible = false;
			base.AxisX.Grids.Major.Visible = false;
			base.AxisY.Grids.Major.Visible = false;
			base.AxisY.Grids.Minor.Visible = false;
			base.AxisY.TextColor = Color.Transparent;
			RemoveSections();
			ShowMarker(show: false);
			if (_annotsLabel != null)
			{
				AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
				_saveLabelColor = annotationText.TextColor;
				annotationText.TextColor = Color.White;
			}
		}

		public void UpdateBackImage(Bitmap bckImage)
		{
			ImageBackground imageBackground = new ImageBackground();
			imageBackground.BackColor = Color.Transparent;
			imageBackground.Mode = ImageMode.Center;
			imageBackground.Image = bckImage;
			base.PlotAreaBackground = imageBackground;
		}

		public void ClearBackImage()
		{
			base.PlotAreaBackground = null;
		}

		public void UpdateDiffRelLabel(float diff, float rel, float minRelReduction, float minAbsReduction)
		{
			if (float.IsNaN(diff) && float.IsNaN(rel))
			{
				return;
			}
			StringBuilder labelBuilder = new StringBuilder();
			string diffText = NumberConverter.Display(Math.Abs(diff), 1, round: true);
			isSignificantReduction = decimal.TryParse(diffText, out var parsedDiff) && (float)parsedDiff >= BSPConfig.SignificantReductionThr * minAbsReduction && rel >= BSPConfig.SignificantReductionThr * minRelReduction;
			if (float.IsNaN(diff))
			{
				labelBuilder.Append(Resource.NoReduction);
			}
			else
			{
				string relText = ((diffText == "0.0") ? "0" : Convert.ToString((int)Math.Round(rel)));
				if (relText == "0")
				{
					diffText = "0.0";
				}
				labelBuilder.Append(relText);
				labelBuilder.Append("% (");
				labelBuilder.Append(diffText);
				labelBuilder.Append(" ");
				labelBuilder.Append(SZ_GreekMu);
			}
			InitArrow();
			AddRmsLabel(labelBuilder.ToString());
		}

		private void AddRmsLabel(string label)
		{
			AnnotationText annotationText;
			if (_annotsLabel == null)
			{
				_annotsLabel = new Annotations();
				base.Extensions.Add(_annotsLabel);
				annotationText = new AnnotationText();
				annotationText.Top = 7;
				annotationText.Left = base.Width - 115;
				annotationText.Font = new Font(Font.Name, 11f, FontStyle.Bold);
				annotationText.TextColor = BSPGraph.DATA_LABEL_COLOR;
				annotationText.Border.Color = Color.Transparent;
				_annotsLabel.List.Add(annotationText);
			}
			else
			{
				annotationText = (AnnotationText)_annotsLabel.List[0];
			}
			annotationText.Text = label;
		}

		public void SetStatus(DATA_STATUS status)
		{
			_status = status;
			Color statusColor = GetColor(status);
			base.Series[0].Color = statusColor;
			if (statusColor == BSPGraph.SIGNIFICANT_REDUCTION_COLOR)
			{
				BSPGraph.SignificantReductionLeads.Add(base.LeadLabel);
			}
			InitArrow();
			_arrow1.List.Clear();
			if (status == DATA_STATUS.Noisy || status == DATA_STATUS.PostureChange)
			{
				base.Series[0].MarkerShape = MarkerShape.Circle;
				if (_annotsLabel != null)
				{
					AnnotationText labelAnnotation = (AnnotationText)_annotsLabel.List[0];
					if (!labelAnnotation.Text.Equals(Resource.NoReduction))
					{
						_arrow1.List.Add(_anArrowDown);
					}
					labelAnnotation.TextColor = BSPGraph.DATA_LABEL_COLOR;
				}
				_saveLabelColor = BSPGraph.DATA_LABEL_COLOR;
			}
			else if (Status == DATA_STATUS.Positive)
			{
				if (_annotsLabel != null)
				{
					((AnnotationText)_annotsLabel.List[0]).TextColor = BSPGraph.DATA_LABEL_COLOR_RED;
					_saveLabelColor = BSPGraph.DATA_LABEL_COLOR_RED;
				}
				_arrow1.List.Add(_anArrowDownRed);
			}
			else
			{
				_arrow1.List.Add(_anArrowDown);
				if (_annotsLabel != null)
				{
					((AnnotationText)_annotsLabel.List[0]).TextColor = BSPGraph.DATA_LABEL_COLOR;
				}
				_saveLabelColor = BSPGraph.DATA_LABEL_COLOR;
			}
		}

		private static void InitYAxis()
		{
			_maxVal = 4.0;
			_axisYVal = 4.0;
		}

		public static bool NeedToScaleAxisY()
		{
			bool needsScale = false;
			if (_axisYVal < (double)((int)Math.Ceiling(_maxVal) + 1))
			{
				needsScale = true;
			}
			return needsScale;
		}

		public void ScaleAxisY()
		{
			base.AxisY.Max = (int)Math.Ceiling(_maxVal) + 1;
			_axisYVal = base.AxisY.Max;
			UpdateSizeNow();
		}

		public override void ClearChart()
		{
			_annotsLabel = null;
			base.ClearChart();
		}

		public void LoadGraph(float[] data, DATA_STATUS status, int size)
		{
			LoadGraph(data, status, size, -1, -1);
		}

		public void LoadGraph(float[] data, DATA_STATUS status, int size, int minRCQIndex, int maxRCQIndex)
		{
			for (int i = 0; i < size; i++)
			{
				if (float.IsNaN(data[i]) || (minRCQIndex >= 0 && minRCQIndex == i) || maxRCQIndex >= 0)
				{
				}
				AddData(i, data[i], status);
			}
			if (BSPConfig.ShowPlotIndicators && minRCQIndex >= 0 && minRCQIndex < data.Length && !float.IsNaN(data[minRCQIndex]) && maxRCQIndex >= 0 && maxRCQIndex < data.Length && !float.IsNaN(data[maxRCQIndex]))
			{
				AddMinData(minRCQIndex, data[minRCQIndex]);
				AddMaxData(maxRCQIndex, data[maxRCQIndex]);
			}
			_rmsData.Visible = true;
			_dummy.Color = Color.DarkTurquoise;
			Refresh();
		}

		public int AddMinData(int pos, float val)
		{
			int graphIndex = pos * RMS_DATA_STEP;
			AddMinPoint(1, graphIndex, val);
			return graphIndex;
		}

		public int AddMaxData(int pos, float val)
		{
			int graphIndex = pos * RMS_DATA_STEP;
			AddMinPoint(2, graphIndex, val);
			return graphIndex;
		}

		public int AddData(int pos, float val, DATA_STATUS status)
		{
			int graphIndex = pos * RMS_DATA_STEP;
			if (!float.IsNaN(val))
			{
				AddPoint(_rmsData.OriginalPosition, graphIndex, val);
				Color statusColor = GetColor(status);
				base.Series[_rmsData.OriginalPosition].Color = statusColor;
				if (status == DATA_STATUS.Noisy || status == DATA_STATUS.PostureChange)
				{
					base.Data.InterpolateHidden = false;
					base.Series[_rmsData.OriginalPosition].Line.Width = 1;
					base.Series[_rmsData.OriginalPosition].MarkerShape = MarkerShape.Circle;
				}
				else
				{
					base.Data.InterpolateHidden = true;
					base.Series[_rmsData.OriginalPosition].Line.Width = 2;
					base.Series[_rmsData.OriginalPosition].MarkerShape = MarkerShape.None;
				}
				int fillIndex = graphIndex - RMS_DATA_STEP;
				if (fillIndex > 0 && (base.Data.Y[_rmsData.OriginalPosition, fillIndex] == INVALID_RMS_VAL || base.Data.Y[_rmsData.OriginalPosition, fillIndex] == double.NaN))
				{
					for (int i = 0; i < RMS_DATA_STEP; i++)
					{
						AddPoint(_rmsData.OriginalPosition, fillIndex, val);
						fillIndex++;
					}
				}
				if ((double)val > _maxVal)
				{
					_maxVal = val;
				}
			}
			else
			{
				int gapIndex = graphIndex;
				if (gapIndex - RMS_DATA_STEP > 0)
				{
					AddPoint(_rmsData.OriginalPosition, gapIndex, (float)INVALID_RMS_VAL);
					for (int j = 0; j < RMS_DATA_STEP; j++)
					{
						base.Points[_rmsData.OriginalPosition, gapIndex].Color = Color.Transparent;
						base.Points[_rmsData.OriginalPosition, gapIndex].MarkerShape = MarkerShape.Rect;
						gapIndex--;
					}
				}
			}
			return graphIndex;
		}

		private void InitArrow()
		{
			if (_arrow1 == null)
			{
				if (_downArrowImage == null)
				{
					_downArrowImage = Resource._305_Down_Arrow;
					_downArrowImageRed = Resource._305_Down_Arrow_Red;
				}
				_arrow1 = new Annotations();
				base.Extensions.Add(_arrow1);
				_anArrowDown = new AnnotationPicture();
				_anArrowDown.Height = 11;
				_anArrowDown.Width = 9;
				_anArrowDown.Border.Color = Color.Transparent;
				_anArrowDown.Top = 11;
				_anArrowDown.Left = base.Width - 123;
				_anArrowDown.Picture = _downArrowImage;
				_anArrowDown.Mode = AnnImageMode.Stretch;
				_anArrowDownRed = new AnnotationPicture();
				_anArrowDownRed.Height = 11;
				_anArrowDownRed.Width = 9;
				_anArrowDownRed.Border.Color = Color.Transparent;
				_anArrowDownRed.Top = 11;
				_anArrowDownRed.Left = base.Width - 123;
				_anArrowDownRed.Picture = _downArrowImageRed;
				_anArrowDownRed.Mode = AnnImageMode.Stretch;
			}
		}

		public override void Paint(Graphics g, Rectangle rChart)
		{
			AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
			Font font = annotationText.Font;
			annotationText.Font = new Font(font.Name, 8.25f, FontStyle.Regular);
			annotationText.Width += 10;
			_anArrowDown.Height = 9;
			_anArrowDown.Width = 6;
			_anArrowDown.Top -= 8;
			_anArrowDown.Left += 38;
			_anArrowDownRed.Height = 9;
			_anArrowDownRed.Width = 6;
			_anArrowDownRed.Top -= 8;
			_anArrowDownRed.Left += 38;
			annotationText.Left += 35;
			annotationText.Top -= 8;
			if (Status == DATA_STATUS.Positive)
			{
				for (int i = 0; i < base.Series.Count; i++)
				{
					if (base.Series[i].MarkerShape != MinMaxSeries.MarkerShape)
					{
						base.Series[i].Line.Width = 3;
					}
				}
			}
			base.Paint(g, rChart);
			annotationText.Font = font;
			annotationText.Width -= 10;
			_anArrowDown.Left -= 25;
			_anArrowDownRed.Left -= 25;
			annotationText.Left -= 25;
			annotationText.Top -= 5;
		}

		private void InitBlackWhite()
		{
			base.AxisY.Grids.Minor.Visible = false;
			base.AxisY.Grids.Major.Visible = false;
			int maxPoints = (int)base.AxisX.Max;
			int series = 0;
			for (int i = 0; i < maxPoints; i++)
			{
				if (base.Points[series, i].Color != Color.Transparent)
				{
					base.Points[series, i].Color = Color.Black;
				}
			}
			base.AxisX.Sections.Clear();
		}
	}
}
