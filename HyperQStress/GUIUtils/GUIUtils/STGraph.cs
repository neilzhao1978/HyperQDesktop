using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using ChartFX.WinForms;
using ChartFX.WinForms.Annotation;
using CommonUtils;

namespace GUIUtils
{
	public class STGraph : BackgroundMarkerGraph
	{
		public static readonly int ST_DATA_STEP = 10;
		public static Color SLOPE_COLOR = Color.FromArgb(120, 120, 120);
		public new static Color POSITIVE_COLOR = Color.Red;
		public static string ST_REL = "ST rel (mm)";
		public static string ST_ABS = "ST abs (mm)";
		protected SeriesAttributes _stData;
		protected SeriesAttributes _stSlopeData;
		private bool _slopeVisible;
		public static string ST_UNIT = "mm";
		public static string SLOPE_UNIT = "mV/sec";
		public static string ST_ABS_LABEL = "STabs:";
		public static string ST_REL_LABEL = "STrel:";
		public static string ST_SLOPE_LABEL = "SLP:";
		protected Annotations _stAnnotsLabel;
		protected Annotations _stArrow;
		protected Annotations _slopeArrow;
		protected AnnotationPicture _stArrowUp;
		protected AnnotationPicture _stArrowDown;
		protected AnnotationPicture _slopeArrowUp;
		protected AnnotationPicture _slopeArrowDown;
		protected AnnotationPicture _stArrowUpRed;
		protected AnnotationPicture _stArrowDownRed;
		protected AnnotationPicture _slopeArrowUpRed;
		protected AnnotationPicture _slopeArrowDownRed;
		private double INVALID_ST_VAL = 100.0;
		private bool _isBlackWhite;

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
			base.AxisY.Max = 4.0;
			base.AxisY.Min = -4.0;
			base.AxisY.MinorStep = 1.0;
			base.AxisY.Step = 2.0;
			base.AxisX.Min = 0.0;
			base.AxisX.MinorStep = 1.0;
			base.AxisX.MinorStep = 20000.0;
			base.AxisX.Step = 25000.0;
			base.Data.InterpolateHidden = true;
			_stData = new SeriesAttributes();
			_stData.Color = GetColor(DATA_STATUS.Negative);
			_stData.Line.Width = 2;
			_stData.MarkerShape = MarkerShape.None;
			_stSlopeData = new SeriesAttributes();
			_stSlopeData.Color = SLOPE_COLOR;
			_stSlopeData.Line.Width = 2;
			_stSlopeData.MarkerShape = MarkerShape.None;
			base.Series.AddRange(new SeriesAttributes[2] { _stData, _stSlopeData });
			_stSlopeData.Visible = _slopeVisible;
			base.ToolTips = false;
			InitDummy(GraphAxisX.EXPAND_AXIS[0]);
			((ISupportInitialize)this).EndInit();
		}

		public override void ClearChart()
		{
			base.ClearChart();
			_stAnnotsLabel = null;
			_stArrow = null;
			_slopeArrow = null;
			_stArrowUp = null;
			_stArrowDown = null;
			_slopeArrowUp = null;
			_slopeArrowDown = null;
			_stArrowUpRed = null;
			_stArrowDownRed = null;
			_slopeArrowUpRed = null;
			_slopeArrowDownRed = null;
			_leadLabel = null;
		}

		public override Size GetSize()
		{
			return new Size(258, 126);
		}

		public override void Copy(BSPGraph parentGraph)
		{
			base.Copy(parentGraph);
			base.Extensions.Clear();
			AddLeadLabel(parentGraph.LeadLabel);
			if (_isBlackWhite)
			{
				InitBlackWhite();
			}
		}

		public void LoadGraph(float[] data, float[] slopeData, int[] status, int size)
		{
			if (status != null)
			{
				for (int i = 0; i < size; i++)
				{
					int statusCode = status[i];
					DATA_STATUS dataStatus = DATA_STATUS.Negative;
					switch (statusCode)
					{
					case 0:
						dataStatus = DATA_STATUS.Negative;
						break;
					case 1:
						dataStatus = DATA_STATUS.Positive;
						break;
					case -1:
						dataStatus = DATA_STATUS.Noisy;
						break;
					default:
						dataStatus = DATA_STATUS.NA;
						break;
					}
					AddData(i, data[i], slopeData[i], dataStatus);
				}
			}
			Refresh();
		}

		public int AddData(int pos, float val, float slopeVal, DATA_STATUS status)
		{
			int graphIndex = pos * ST_DATA_STEP;
			AddPoint(_stSlopeData.OriginalPosition, graphIndex, slopeVal, SLOPE_COLOR);
			switch (status)
			{
			case DATA_STATUS.Positive:
				AddPoint(_stData.OriginalPosition, graphIndex, val, POSITIVE_COLOR);
				break;
			case DATA_STATUS.Negative:
				AddPoint(_stData.OriginalPosition, graphIndex, val, BSPGraph.NEGATIVE_COLOR);
				break;
			default:
				AddPoint(_stData.OriginalPosition, graphIndex, val, BSPGraph.NOISY_COLOR);
				break;
			}
			return graphIndex;
		}

		private void AddPoint(int series, int graphPoint, float val, Color color)
		{
			if (!float.IsNaN(val))
			{
				AddPoint(series, graphPoint, val);
				int index = graphPoint;
				int prevIndex = index - ST_DATA_STEP;
				if (prevIndex <= 0)
				{
					return;
				}
				if (base.Data.Y[series, prevIndex] != INVALID_ST_VAL)
				{
					for (int i = 0; i < ST_DATA_STEP; i++)
					{
						base.Points[series, index].Color = color;
						base.Points[series, index].MarkerShape = MarkerShape.None;
						index--;
					}
					return;
				}
				for (int j = 0; j < ST_DATA_STEP; j++)
				{
					AddPoint(series, index, val);
					base.Points[series, index].Color = color;
					base.Points[series, index].MarkerShape = MarkerShape.None;
					index--;
				}
				return;
			}
			int gapIndex = graphPoint;
			if (gapIndex - ST_DATA_STEP > 0)
			{
				AddPoint(series, gapIndex, (float)INVALID_ST_VAL);
				for (int k = 0; k < ST_DATA_STEP; k++)
				{
					base.Points[series, gapIndex].Color = Color.Transparent;
					base.Points[series, gapIndex].MarkerShape = MarkerShape.Rect;
					gapIndex--;
				}
			}
		}

		public virtual void UpdateSTLabels(double st, double slope, bool abs, bool positive)
		{
			UpdateSTLabels(st, slope, abs, positive, shift: false);
		}

		public virtual void UpdateSTLabels(double st, double slope, bool abs, bool positive, bool shift)
		{
			StringBuilder labelBuilder = new StringBuilder();
			if (_upArrowImage == null)
			{
				_upArrowImage = Resource._305_Up_Arrow;
				_downArrowImage = Resource._305_Down_Arrow;
				_upArrowImageRed = Resource._305_Up_Arrow_Red;
				_downArrowImageRed = Resource._305_Down_Arrow_Red;
			}
			string stText = NumberConverter.Display(Math.Abs(st), 1, round: true);
			string slopeText = NumberConverter.Display(Math.Abs(slope), 1, round: true);
			if (slopeText.Equals("0") || slopeText.Equals("0.0"))
			{
				slopeText = "0.0";
				slope = 0.0;
			}
			if (stText.Equals("0") || stText.Equals("0.0"))
			{
				stText = "0.0";
				st = 0.0;
			}
			if (abs)
			{
				labelBuilder.Append(ST_ABS_LABEL);
				labelBuilder.Append("  ");
			}
			else
			{
				labelBuilder.Append(ST_REL_LABEL);
				labelBuilder.Append("  ");
			}
			labelBuilder.Append(stText + ST_UNIT);
			labelBuilder.Append("   ");
			labelBuilder.Append(ST_SLOPE_LABEL);
			labelBuilder.Append("  ");
			labelBuilder.Append(slopeText + SLOPE_UNIT);
			int width = base.Width;
			int stExtraOffset = 0;
			int topOffset = 0;
			int slopeExtraOffset = 0;
			if (shift)
			{
				width += 4;
			}
			AnnotationText annotationText;
			if (_stAnnotsLabel == null)
			{
				_stAnnotsLabel = new Annotations();
				base.Extensions.Add(_stAnnotsLabel);
				annotationText = new AnnotationText();
				annotationText.Top = 4;
				annotationText.Left = width - 195;
				annotationText.Font = new Font(Font.Name, 9.25f, FontStyle.Regular);
				annotationText.TextColor = BSPGraph.DATA_LABEL_COLOR;
				annotationText.Border.Color = Color.Transparent;
				_stAnnotsLabel.List.Add(annotationText);
				annotationText.AllowModify = false;
				annotationText.AllowMove = false;
				_stArrow = new Annotations();
				base.Extensions.Add(_stArrow);
				_stArrowUp = new AnnotationPicture();
				_stArrowUp.Height = 8;
				_stArrowUp.Width = 6;
				_stArrowUp.Border.Color = Color.Transparent;
				_stArrowUp.Top = 6 - topOffset;
				_stArrowUp.Picture = _upArrowImage;
				_stArrowDown = new AnnotationPicture();
				_stArrowDown.Height = 8;
				_stArrowDown.Width = 6;
				_stArrowDown.Border.Color = Color.Transparent;
				_stArrowDown.Top = 6 - topOffset;
				_stArrowDown.Picture = _downArrowImage;
				_stArrowUpRed = new AnnotationPicture();
				_stArrowUpRed.Height = 8;
				_stArrowUpRed.Width = 6;
				_stArrowUpRed.Border.Color = Color.Transparent;
				_stArrowUpRed.Top = 6 - topOffset;
				_stArrowUpRed.Picture = _upArrowImageRed;
				_stArrowDownRed = new AnnotationPicture();
				_stArrowDownRed.Height = 8;
				_stArrowDownRed.Width = 6;
				_stArrowDownRed.Border.Color = Color.Transparent;
				_stArrowDownRed.Top = 6 - topOffset;
				_stArrowDownRed.Picture = _downArrowImageRed;
				_slopeArrow = new Annotations();
				base.Extensions.Add(_slopeArrow);
				_slopeArrowUp = new AnnotationPicture();
				_slopeArrowUp.Height = 8;
				_slopeArrowUp.Width = 6;
				_slopeArrowUp.Border.Color = Color.Transparent;
				_slopeArrowUp.Top = 6 - topOffset;
				_slopeArrowUp.Picture = _upArrowImage;
				_slopeArrowDown = new AnnotationPicture();
				_slopeArrowDown.Height = 8;
				_slopeArrowDown.Width = 6;
				_slopeArrowDown.Border.Color = Color.Transparent;
				_slopeArrowDown.Top = 6 - topOffset;
				_slopeArrowDown.Picture = _downArrowImage;
				_slopeArrowUpRed = new AnnotationPicture();
				_slopeArrowUpRed.Height = 8;
				_slopeArrowUpRed.Width = 6;
				_slopeArrowUpRed.Border.Color = Color.Transparent;
				_slopeArrowUpRed.Top = 6 - topOffset;
				_slopeArrowUpRed.Picture = _upArrowImageRed;
				_slopeArrowDownRed = new AnnotationPicture();
				_slopeArrowDownRed.Height = 8;
				_slopeArrowDownRed.Width = 6;
				_slopeArrowDownRed.Border.Color = Color.Transparent;
				_slopeArrowDownRed.Top = 6 - topOffset;
				_slopeArrowDownRed.Picture = _downArrowImageRed;
			}
			else
			{
				annotationText = (AnnotationText)_stAnnotsLabel.List[0];
			}
			if (!abs)
			{
				int stArrowLeft = 161;
				int slopeArrowLeft = 79;
				_stArrowUp.Left = width - (stArrowLeft + stExtraOffset);
				_stArrowDown.Left = width - (stArrowLeft + stExtraOffset);
				_slopeArrowUp.Left = width - (slopeArrowLeft + slopeExtraOffset);
				_slopeArrowDown.Left = width - (slopeArrowLeft + slopeExtraOffset);
				_stArrowUpRed.Left = width - (stArrowLeft + stExtraOffset);
				_stArrowDownRed.Left = width - (stArrowLeft + stExtraOffset);
				_slopeArrowUpRed.Left = width - (slopeArrowLeft + slopeExtraOffset);
				_slopeArrowDownRed.Left = width - (slopeArrowLeft + slopeExtraOffset);
			}
			else
			{
				int stArrowLeft = 156;
				int slopeArrowLeft = 74;
				_stArrowUp.Left = width - (stArrowLeft + stExtraOffset);
				_stArrowDown.Left = width - (stArrowLeft + stExtraOffset);
				_slopeArrowUp.Left = width - (slopeArrowLeft + slopeExtraOffset);
				_slopeArrowDown.Left = width - (slopeArrowLeft + slopeExtraOffset);
				_stArrowUpRed.Left = width - (stArrowLeft + stExtraOffset);
				_stArrowDownRed.Left = width - (stArrowLeft + stExtraOffset);
				_slopeArrowUpRed.Left = width - (slopeArrowLeft + slopeExtraOffset);
				_slopeArrowDownRed.Left = width - (slopeArrowLeft + slopeExtraOffset);
			}
			annotationText.Text = labelBuilder.ToString();
			_slopeArrow.List.Clear();
			_stArrow.List.Clear();
			if (st < 0.0)
			{
				if (positive)
				{
					_stArrow.List.Add(_stArrowDownRed);
				}
				else
				{
					_stArrow.List.Add(_stArrowDown);
				}
			}
			else if (st > 0.0)
			{
				if (positive)
				{
					_stArrow.List.Add(_stArrowUpRed);
				}
				else
				{
					_stArrow.List.Add(_stArrowUp);
				}
			}
			if (slope > 0.0)
			{
				if (positive)
				{
					_slopeArrow.List.Add(_slopeArrowUpRed);
				}
				else
				{
					_slopeArrow.List.Add(_slopeArrowUp);
				}
			}
			else if (slope < 0.0)
			{
				if (positive)
				{
					_slopeArrow.List.Add(_slopeArrowDownRed);
				}
				else
				{
					_slopeArrow.List.Add(_slopeArrowDown);
				}
			}
			if (positive)
			{
				annotationText.TextColor = BSPGraph.DATA_LABEL_COLOR_RED;
			}
			else
			{
				annotationText.TextColor = BSPGraph.DATA_LABEL_COLOR;
			}
			annotationText.Refresh();
		}

		public void SlopeVisible(bool visible)
		{
			_slopeVisible = visible;
			_stSlopeData.Visible = visible;
		}

		public override void Paint(Graphics g, Rectangle rChart)
		{
			int maxPoints = (int)base.AxisX.Max;
			int series = 0;
			for (int i = 0; i < maxPoints; i++)
			{
				_ = base.Points[series, i].Color;
				if (base.Points[series, i].Color.R == byte.MaxValue && base.Points[series, i].Color.G == 0 && base.Points[series, i].Color.B == 0)
				{
					base.Points[series, i].MarkerShape = MarkerShape.Circle;
					base.Points[series, i].MarkerSize = 1;
				}
			}
			base.Paint(g, rChart);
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
