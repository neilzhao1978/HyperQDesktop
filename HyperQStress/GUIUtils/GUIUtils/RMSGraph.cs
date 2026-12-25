using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;
using CommonUtils;
using HyperQAnalysis.Settings;
using log4net;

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
		private static readonly ILog _log = LogManager.GetLogger(typeof(RMSGraph));
		private static readonly Font HOVER_FONT = new Font(BSPGraph.FONT.Name, 7.5f);
		private static readonly string SZ_MicroVolt = new string('μ', 1) + "V";
		private int _hoverPos = -1;
		private int _dataCount;

		// Left-button drag over the trend: the selected time range, in pixels, and the slope
		// readout computed from it. Slope = (max HF-QRS - min HF-QRS) / (time of max - time of min).
		private const int MIN_DRAG_PIXELS = 3;
		private static readonly Color SLOPE_MAX_COLOR = Color.Firebrick;
		private static readonly Color SLOPE_MAX_TIME_COLOR = Color.DarkOrange;
		private static readonly Color SLOPE_MIN_COLOR = Color.RoyalBlue;
		private static readonly Color SLOPE_MIN_TIME_COLOR = Color.Teal;
		private static readonly Color SLOPE_VALUE_COLOR = Color.DarkMagenta;
		private static readonly Color SLOPE_ABS_DROP_COLOR = Color.SaddleBrown;
		private static readonly Color SLOPE_REL_DROP_COLOR = Color.DarkGreen;
		private bool _dragging;
		private bool _hasSelection;
		private int _dragStartX;
		private int _dragEndX;
		private int _selMaxPos = -1;
		private int _selMinPos = -1;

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

		public RMSGraph()
		{
			base.MouseLeave += RMSGraph_MouseLeave;
			base.PostPaint += RMSGraph_PostPaint;
			base.MouseDown += RMSGraph_MouseDown;
			base.MouseUp += RMSGraph_MouseUp;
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
			SetHoverPos(-1);
			ClearSelection();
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

		// The 临界 (orange) rule: the drop, rounded to 0.1 µV, and the relative drop both reach
		// HQ_SIGNIFICANT_REDUCTION times the positive thresholds. A lead counts as 临界 when this
		// holds and it is not Positive (BSPGraph.GetColor). Shared with the main window's 检查结果
		// line (HQGUIHandler.GetLeadFindingsText), which must not depend on the graphs being drawn.
		public static bool IsSignificantReduction(float diff, float rel, float minRelReduction, float minAbsReduction)
		{
			string diffText = NumberConverter.Display(Math.Abs(diff), 1, round: true);
			return decimal.TryParse(diffText, out var parsedDiff) && (float)parsedDiff >= BSPConfig.SignificantReductionThr * minAbsReduction && rel >= BSPConfig.SignificantReductionThr * minRelReduction;
		}

		public void UpdateDiffRelLabel(float diff, float rel, float minRelReduction, float minAbsReduction)
		{
			if (float.IsNaN(diff) && float.IsNaN(rel))
			{
				return;
			}
			StringBuilder labelBuilder = new StringBuilder();
			string diffText = NumberConverter.Display(Math.Abs(diff), 1, round: true);
			isSignificantReduction = IsSignificantReduction(diff, rel, minRelReduction, minAbsReduction);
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
			InitArrow();
			AddRmsLabel(labelBuilder.ToString());
		}

		private static int MeasureLabelWidth(string text, Font font)
		{
			if (string.IsNullOrEmpty(text) || font == null)
			{
				return 0;
			}
			using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
			{
				return (int)Math.Ceiling(g.MeasureString(text, font).Width);
			}
		}

		private void PositionRmsLabel()
		{
			if (_annotsLabel == null || _annotsLabel.List.Count == 0)
			{
				return;
			}
			AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
			int labelWidth = MeasureLabelWidth(annotationText.Text, annotationText.Font);
			int labelLeft = base.Width - 8 - labelWidth;
			annotationText.Left = labelLeft;
			if (_anArrowDown != null)
			{
				_anArrowDown.Left = labelLeft - 8;
			}
			if (_anArrowDownRed != null)
			{
				_anArrowDownRed.Left = labelLeft - 8;
			}
		}

		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);
			PositionRmsLabel();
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
			PositionRmsLabel();
		}

		public void SetStatus(DATA_STATUS status)
		{
			_status = status;
			Color statusColor = GetColor(status);
			// COLOR_CURVES off: the trend curve keeps the plain negative colour whatever the
			// status is. Only the drawn line changes - the reduction label, its colour, the
			// arrow and the SignificantReductionLeads bookkeeping below still use the real
			// status, so the printed report text is unaffected.
			base.Series[0].Color = (BSPGraph.COLOR_CURVES ? statusColor : GetColorByStatus(DATA_STATUS.Negative));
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
			_hoverPos = -1;
			_dataCount = 0;
			_dragging = false;
			_hasSelection = false;
			_selMaxPos = -1;
			_selMinPos = -1;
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
			if (pos >= _dataCount)
			{
				_dataCount = pos + 1;
			}
			if (!float.IsNaN(val))
			{
				AddPoint(_rmsData.OriginalPosition, graphIndex, val);
				Color statusColor = (BSPGraph.COLOR_CURVES ? GetColor(status) : GetColorByStatus(DATA_STATUS.Negative));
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
			PositionRmsLabel();
		}

		public override void Paint(Graphics g, Rectangle rChart)
		{
			int hoverPos = _hoverPos;
			_hoverPos = -1;
			bool hasSelection = _hasSelection;
			bool dragging = _dragging;
			_hasSelection = false;
			_dragging = false;
			AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
			Font font = annotationText.Font;
			int textLeft = annotationText.Left;
			int textTop = annotationText.Top;
			int textWidth = annotationText.Width;
			int arrowHeight = _anArrowDown.Height;
			int arrowWidth = _anArrowDown.Width;
			int arrowTop = _anArrowDown.Top;
			int arrowLeft = _anArrowDown.Left;
			using (Font printFont = new Font(font.Name, 8.25f, FontStyle.Regular))
			{
				annotationText.Font = printFont;
				int printTextWidth = (int)Math.Ceiling(g.MeasureString(annotationText.Text ?? string.Empty, printFont).Width);
				int printLeft = base.Width - 8 - printTextWidth;
				annotationText.Width = printTextWidth + 10;
				annotationText.Left = printLeft;
				annotationText.Top = textTop - 8;
				_anArrowDown.Height = 9;
				_anArrowDown.Width = 6;
				_anArrowDown.Top = arrowTop - 8;
				_anArrowDown.Left = printLeft - 5;
				_anArrowDownRed.Height = 9;
				_anArrowDownRed.Width = 6;
				_anArrowDownRed.Top = arrowTop - 8;
				_anArrowDownRed.Left = printLeft - 5;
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
			}
			annotationText.Width = textWidth;
			annotationText.Left = textLeft;
			annotationText.Top = textTop;
			_anArrowDown.Height = arrowHeight;
			_anArrowDown.Width = arrowWidth;
			_anArrowDown.Top = arrowTop;
			_anArrowDown.Left = arrowLeft;
			_anArrowDownRed.Height = arrowHeight;
			_anArrowDownRed.Width = arrowWidth;
			_anArrowDownRed.Top = arrowTop;
			_anArrowDownRed.Left = arrowLeft;
			_hoverPos = hoverPos;
			_hasSelection = hasSelection;
			_dragging = dragging;
		}

		protected override void BSPGraph_MouseMove(object sender, HitTestEventArgs e)
		{
			base.BSPGraph_MouseMove(sender, e);
			if (_dragging)
			{
				_dragEndX = ClampToPlotX(e.X);
				UpdateSelection();
				Refresh();
				return;
			}
			// While a slope readout is shown the hover readout stays off, so the two boxes
			// never overlap. A plain click clears the selection.
			SetHoverPos(_hasSelection ? (-1) : FindHoverPos(e.X, e.Y));
		}

		private void RMSGraph_MouseDown(object sender, HitTestEventArgs e)
		{
			if (e.Button != System.Windows.Forms.MouseButtons.Left)
			{
				return;
			}
			if (!IsInPlotArea(e.X, e.Y))
			{
				ClearSelection();
				return;
			}
			_dragging = true;
			_hasSelection = false;
			_dragStartX = ClampToPlotX(e.X);
			_dragEndX = _dragStartX;
			_selMaxPos = -1;
			_selMinPos = -1;
			_hoverPos = -1;
			Refresh();
		}

		private void RMSGraph_MouseUp(object sender, HitTestEventArgs e)
		{
			if (!_dragging || e.Button != System.Windows.Forms.MouseButtons.Left)
			{
				return;
			}
			_dragging = false;
			_dragEndX = ClampToPlotX(e.X);
			if (Math.Abs(_dragEndX - _dragStartX) < MIN_DRAG_PIXELS)
			{
				ClearSelection();
				SetHoverPos(FindHoverPos(e.X, e.Y));
				return;
			}
			UpdateSelection();
			Refresh();
		}

		private void ClearSelection()
		{
			if (_dragging || _hasSelection)
			{
				_dragging = false;
				_hasSelection = false;
				_selMaxPos = -1;
				_selMinPos = -1;
				Refresh();
			}
		}

		private bool GetPlotBounds(out int left, out int right, out int top, out int bottom)
		{
			left = (right = (top = (bottom = 0)));
			if (_rmsData == null || !_rmsData.Visible || _dataCount <= 0)
			{
				return false;
			}
			try
			{
				int x1 = base.AxisX.ValueToPixel(base.AxisX.Min);
				int x2 = base.AxisX.ValueToPixel(base.AxisX.Max);
				int y1 = base.AxisY.ValueToPixel(base.AxisY.Max);
				int y2 = base.AxisY.ValueToPixel(base.AxisY.Min);
				left = Math.Min(x1, x2);
				right = Math.Max(x1, x2);
				top = Math.Min(y1, y2);
				bottom = Math.Max(y1, y2);
				return right > left && bottom > top;
			}
			catch (Exception)
			{
				return false;
			}
		}

		private bool IsInPlotArea(int x, int y)
		{
			int left;
			int right;
			int top;
			int bottom;
			return GetPlotBounds(out left, out right, out top, out bottom) && x >= left && x <= right && y >= top && y <= bottom;
		}

		private int ClampToPlotX(int x)
		{
			int left;
			int right;
			int top;
			int bottom;
			if (!GetPlotBounds(out left, out right, out top, out bottom))
			{
				return x;
			}
			return Math.Max(left, Math.Min(right, x));
		}

		// Finds the highest and the lowest valid HF-QRS value between the two drag positions
		// (first occurrence of each). _hasSelection is true once the range holds a value.
		private void UpdateSelection()
		{
			_selMaxPos = -1;
			_selMinPos = -1;
			_hasSelection = false;
			try
			{
				double v1 = base.AxisX.PixelToValue(Math.Min(_dragStartX, _dragEndX));
				double v2 = base.AxisX.PixelToValue(Math.Max(_dragStartX, _dragEndX));
				int first = Math.Max(0, (int)Math.Ceiling(Math.Min(v1, v2) / (double)RMS_DATA_STEP));
				int last = Math.Min(_dataCount - 1, (int)Math.Floor(Math.Max(v1, v2) / (double)RMS_DATA_STEP));
				double maxVal = double.MinValue;
				double minVal = double.MaxValue;
				for (int pos = first; pos <= last; pos++)
				{
					double val = GetRmsValue(pos);
					if (!IsValidRmsValue(val))
					{
						continue;
					}
					if (val > maxVal)
					{
						maxVal = val;
						_selMaxPos = pos;
					}
					if (val < minVal)
					{
						minVal = val;
						_selMinPos = pos;
					}
				}
				if (!_dragging)
				{
					_hasSelection = _selMaxPos >= 0;
				}
			}
			catch (Exception ex)
			{
				_log.Error("Slope selection failed", ex);
			}
		}

		private void RMSGraph_MouseLeave(object sender, EventArgs e)
		{
			SetHoverPos(-1);
		}

		private void RMSGraph_PostPaint(object sender, CustomPaintEventArgs e)
		{
			if ((_dragging || _hasSelection) && _rmsData != null && _rmsData.Visible)
			{
				try
				{
					DrawSlopeSelection(e.Graphics);
				}
				catch (Exception ex)
				{
					_log.Error("Slope readout paint failed", ex);
				}
				return;
			}
			if (_hoverPos < 0 || _rmsData == null || !_rmsData.Visible)
			{
				return;
			}
			try
			{
				DrawHoverReadout(e.Graphics);
			}
			catch (Exception ex)
			{
				_log.Error("Hover readout paint failed", ex);
			}
		}

		private int FindHoverPos(int x, int y)
		{
			if (_rmsData == null || !_rmsData.Visible || _dataCount <= 0)
			{
				return -1;
			}
			try
			{
				int left = base.AxisX.ValueToPixel(base.AxisX.Min);
				int right = base.AxisX.ValueToPixel(base.AxisX.Max);
				int top = base.AxisY.ValueToPixel(base.AxisY.Max);
				int bottom = base.AxisY.ValueToPixel(base.AxisY.Min);
				if (x < Math.Min(left, right) || x > Math.Max(left, right) || y < Math.Min(top, bottom) || y > Math.Max(top, bottom))
				{
					return -1;
				}
				int pos = (int)Math.Round(base.AxisX.PixelToValue(x) / (double)RMS_DATA_STEP);
				if (pos < 0 || pos >= _dataCount || !IsValidRmsValue(GetRmsValue(pos)))
				{
					return -1;
				}
				return pos;
			}
			catch (Exception)
			{
				return -1;
			}
		}

		private void SetHoverPos(int pos)
		{
			if (pos != _hoverPos)
			{
				_hoverPos = pos;
				Refresh();
			}
		}

		private double GetRmsValue(int pos)
		{
			try
			{
				return base.Data.Y[_rmsData.OriginalPosition, pos * RMS_DATA_STEP];
			}
			catch (Exception)
			{
				return double.NaN;
			}
		}

		private bool IsValidRmsValue(double val)
		{
			return !double.IsNaN(val) && val != INVALID_RMS_VAL && Math.Abs(val) < 1E+100;
		}

		private static string FormatHoverTime(int seconds)
		{
			return (seconds / 60).ToString(CultureInfo.InvariantCulture) + ":" + (seconds % 60).ToString("00", CultureInfo.InvariantCulture) + " min";
		}

		private void DrawHoverReadout(Graphics g)
		{
			double val = GetRmsValue(_hoverPos);
			if (!IsValidRmsValue(val))
			{
				return;
			}
			int timeSec = _hoverPos * RMS_DATA_STEP;
			int top = base.AxisY.ValueToPixel(base.AxisY.Max);
			int bottom = base.AxisY.ValueToPixel(base.AxisY.Min);
			int plotTop = Math.Min(top, bottom);
			int plotBottom = Math.Max(top, bottom);
			int px = base.AxisX.ValueToPixel(timeSec);
			int py = Math.Max(plotTop, Math.Min(plotBottom, base.AxisY.ValueToPixel(val)));
			string timeText = FormatHoverTime(timeSec);
			string valueText = val.ToString("0.00", CultureInfo.InvariantCulture) + " " + SZ_MicroVolt;
			Color seriesColor = base.Series[_rmsData.OriginalPosition].Color;
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen guidePen = new Pen(Color.FromArgb(140, 90, 90, 90)))
			{
				guidePen.DashStyle = DashStyle.Dash;
				g.DrawLine(guidePen, px, plotTop, px, plotBottom);
			}
			using (SolidBrush pointBrush = new SolidBrush(seriesColor))
			{
				g.FillEllipse(pointBrush, px - 3, py - 3, 7, 7);
			}
			g.DrawEllipse(Pens.White, px - 3, py - 3, 7, 7);
			SizeF timeSize = g.MeasureString(timeText, HOVER_FONT);
			SizeF valueSize = g.MeasureString(valueText, HOVER_FONT);
			int boxWidth = (int)Math.Ceiling(Math.Max(timeSize.Width, valueSize.Width)) + 8;
			int boxHeight = (int)Math.Ceiling(timeSize.Height + valueSize.Height) + 6;
			int boxLeft = px + 10;
			int boxTop = py - boxHeight - 8;
			if (boxLeft + boxWidth > base.Width - 2)
			{
				boxLeft = px - 10 - boxWidth;
			}
			if (boxLeft < 2)
			{
				boxLeft = 2;
			}
			if (boxTop < 2)
			{
				boxTop = py + 10;
			}
			if (boxTop + boxHeight > base.Height - 2)
			{
				boxTop = base.Height - 2 - boxHeight;
			}
			Rectangle box = new Rectangle(boxLeft, boxTop, boxWidth, boxHeight);
			using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
			{
				g.FillRectangle(backBrush, box);
			}
			using (Pen borderPen = new Pen(seriesColor))
			{
				g.DrawRectangle(borderPen, box);
			}
			g.DrawString(timeText, HOVER_FONT, Brushes.Black, boxLeft + 4, boxTop + 3);
			g.DrawString(valueText, HOVER_FONT, Brushes.Black, boxLeft + 4, boxTop + 3 + timeSize.Height);
			g.SmoothingMode = smoothingMode;
		}

		// Slope readout of a left-button drag: the selected band, the highest (red) and lowest
		// (blue) point with a line between them, and a box with seven values, each in its colour:
		// max voltage, its time, min voltage, its time,
		// slope = (max - min) / (time of max - time of min), in μV/min
		// (negative when the maximum comes before the minimum, i.e. the HF-QRS falls), and
		// 绝对下降 = earlier point - later point (μV), 相对下降 = that / earlier point (%),
		// positive for a fall, negative for a rise.
		private void DrawSlopeSelection(Graphics g)
		{
			if (!GetPlotBounds(out var plotLeft, out var plotRight, out var plotTop, out var plotBottom))
			{
				return;
			}
			int x1 = Math.Min(_dragStartX, _dragEndX);
			int x2 = Math.Max(_dragStartX, _dragEndX);
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle band = new Rectangle(x1, plotTop, Math.Max(1, x2 - x1), plotBottom - plotTop);
			using (SolidBrush bandBrush = new SolidBrush(Color.FromArgb(45, 30, 144, 255)))
			{
				g.FillRectangle(bandBrush, band);
			}
			using (Pen bandPen = new Pen(Color.FromArgb(160, 30, 144, 255)))
			{
				g.DrawLine(bandPen, x1, plotTop, x1, plotBottom);
				g.DrawLine(bandPen, x2, plotTop, x2, plotBottom);
			}
			if (_selMaxPos < 0 || _selMinPos < 0)
			{
				g.SmoothingMode = smoothingMode;
				return;
			}
			double maxVal = GetRmsValue(_selMaxPos);
			double minVal = GetRmsValue(_selMinPos);
			int maxTime = _selMaxPos * RMS_DATA_STEP;
			int minTime = _selMinPos * RMS_DATA_STEP;
			Point maxPt = new Point(base.AxisX.ValueToPixel(maxTime), Math.Max(plotTop, Math.Min(plotBottom, base.AxisY.ValueToPixel(maxVal))));
			Point minPt = new Point(base.AxisX.ValueToPixel(minTime), Math.Max(plotTop, Math.Min(plotBottom, base.AxisY.ValueToPixel(minVal))));
			using (Pen slopePen = new Pen(SLOPE_VALUE_COLOR, 1.5f))
			{
				slopePen.DashStyle = DashStyle.Dash;
				g.DrawLine(slopePen, maxPt, minPt);
			}
			using (SolidBrush maxBrush = new SolidBrush(SLOPE_MAX_COLOR))
			{
				g.FillEllipse(maxBrush, maxPt.X - 3, maxPt.Y - 3, 7, 7);
			}
			using (SolidBrush minBrush = new SolidBrush(SLOPE_MIN_COLOR))
			{
				g.FillEllipse(minBrush, minPt.X - 3, minPt.Y - 3, 7, 7);
			}
			g.DrawEllipse(Pens.White, maxPt.X - 3, maxPt.Y - 3, 7, 7);
			g.DrawEllipse(Pens.White, minPt.X - 3, minPt.Y - 3, 7, 7);
			string slopeText;
			string absDropText;
			string relDropText;
			if (maxTime == minTime)
			{
				slopeText = absDropText = relDropText = "--";
			}
			else
			{
				double slope = (maxVal - minVal) / ((double)(maxTime - minTime) / 60.0);
				slopeText = slope.ToString("0.00", CultureInfo.InvariantCulture) + " " + SZ_MicroVolt + "/min";
				// 绝对下降 / 相对下降 (2026-11-15): the fall from the earlier of the two points to the
				// later one, and that fall as a share of the earlier value. A falling trend
				// (negative slope) gives positive values, a rising one negative.
				double earlier = (maxTime < minTime) ? maxVal : minVal;
				double later = (maxTime < minTime) ? minVal : maxVal;
				double drop = earlier - later;
				absDropText = drop.ToString("0.00", CultureInfo.InvariantCulture) + " " + SZ_MicroVolt;
				relDropText = (earlier > 0.0) ? ((drop / earlier * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " %") : "--";
			}
			string[] lines = new string[7]
			{
				"最大电压: " + maxVal.ToString("0.00", CultureInfo.InvariantCulture) + " " + SZ_MicroVolt,
				"最大电压时间: " + FormatHoverTime(maxTime),
				"最小电压: " + minVal.ToString("0.00", CultureInfo.InvariantCulture) + " " + SZ_MicroVolt,
				"最小电压时间: " + FormatHoverTime(minTime),
				"斜率: " + slopeText,
				"绝对下降: " + absDropText,
				"相对下降: " + relDropText
			};
			Color[] colors = new Color[7] { SLOPE_MAX_COLOR, SLOPE_MAX_TIME_COLOR, SLOPE_MIN_COLOR, SLOPE_MIN_TIME_COLOR, SLOPE_VALUE_COLOR, SLOPE_ABS_DROP_COLOR, SLOPE_REL_DROP_COLOR };
			float lineHeight = 0f;
			float textWidth = 0f;
			for (int i = 0; i < lines.Length; i++)
			{
				SizeF size = g.MeasureString(lines[i], HOVER_FONT);
				textWidth = Math.Max(textWidth, size.Width);
				lineHeight = Math.Max(lineHeight, size.Height);
			}
			int boxWidth = (int)Math.Ceiling(textWidth) + 8;
			int boxHeight = (int)Math.Ceiling(lineHeight * (float)lines.Length) + 6;
			// Beside the band, on whichever side has room; inside the chart in any case.
			int boxLeft = x2 + 6;
			if (boxLeft + boxWidth > base.Width - 2)
			{
				boxLeft = x1 - 6 - boxWidth;
			}
			if (boxLeft < 2)
			{
				boxLeft = Math.Max(2, Math.Min(base.Width - 2 - boxWidth, x1 + 4));
			}
			int boxTop = plotTop + 2;
			if (boxTop + boxHeight > base.Height - 2)
			{
				boxTop = Math.Max(2, base.Height - 2 - boxHeight);
			}
			Rectangle box = new Rectangle(boxLeft, boxTop, boxWidth, boxHeight);
			using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
			{
				g.FillRectangle(backBrush, box);
			}
			using (Pen borderPen = new Pen(SLOPE_VALUE_COLOR))
			{
				g.DrawRectangle(borderPen, box);
			}
			for (int j = 0; j < lines.Length; j++)
			{
				using (SolidBrush textBrush = new SolidBrush(colors[j]))
				{
					g.DrawString(lines[j], HOVER_FONT, textBrush, boxLeft + 4, (float)(boxTop + 3) + lineHeight * (float)j);
				}
			}
			g.SmoothingMode = smoothingMode;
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
