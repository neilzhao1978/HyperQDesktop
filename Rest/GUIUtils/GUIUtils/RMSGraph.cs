using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;
using CommonUtils;

namespace GUIUtils;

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
			string empty = string.Empty;
			if (_annotsLabel != null)
			{
				AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
				empty = annotationText.Text;
			}
			return empty;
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
		base.AxisY.Title.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 7f);
		base.AxisY.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 7.5f);
		base.AxisX.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 7.75f);
		base.AxisX.Grids.Major.Style = DashStyle.Solid;
		base.AxisY.Grids.Major.Style = DashStyle.Solid;
		base.AxisX.Line.Color = (Color)Color.Transparent;
		base.AxisY.Line.Color = (Color)Color.Transparent;
		base.AllSeries.MarkerSize = 0;
		base.AxisX.Grids.Minor.Visible = false;
		base.AxisX.Grids.Major.Visible = false;
		base.AxisX.Grids.Minor.TickMark = TickMark.None;
		base.AxisY.Grids.Minor.TickMark = TickMark.None;
		base.AxisY.Grids.Minor.Visible = true;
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
		_rmsData.Color = (Color)BSPGraph.GetColor(DATA_STATUS.Negative);
		_rmsData.Line.Width = 2;
		_rmsData.MarkerShape = MarkerShape.None;
		base.Series.AddRange(new SeriesAttributes[1] { _rmsData });
		base.ToolTips = false;
		InitYAxis();
		InitDummy(GraphAxisX.EXPAND_AXIS[0]);
		((ISupportInitialize)this).EndInit();
	}

	public override Size GetSize()
	{
		return new Size(258, 126);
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
			base.AxisX.Grids.Major.Visible = true;
			base.AxisY.Grids.Major.Visible = true;
			base.AxisY.Grids.Minor.Visible = true;
			base.AxisY.TextColor = (Color)Color.Black;
			UpdateLastOnsetOffset();
			ShowMarker(show: true);
			if (_annotsLabel != null)
			{
				AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
				annotationText.TextColor = (Color)_saveLabelColor;
				annotationText.Font = (Font)(object)new Font(((Font)(object)annotationText.Font).Name, ((Font)(object)annotationText.Font).Size, FontStyle.Regular);
			}
			return;
		}
		base.Series[0].Visible = false;
		base.AxisX.Grids.Major.Visible = false;
		base.AxisY.Grids.Major.Visible = false;
		base.AxisY.Grids.Minor.Visible = false;
		base.AxisY.TextColor = (Color)Color.Transparent;
		RemoveSections();
		ShowMarker(show: false);
		if (_annotsLabel != null)
		{
			AnnotationText annotationText2 = (AnnotationText)_annotsLabel.List[0];
			_saveLabelColor = (Color)annotationText2.TextColor;
			annotationText2.TextColor = (Color)Color.White;
			annotationText2.Font = (Font)(object)new Font(((Font)(object)annotationText2.Font).Name, ((Font)(object)annotationText2.Font).Size, FontStyle.Bold);
		}
	}

	public void UpdateBackImage(Bitmap bckImage)
	{
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)Color.Transparent;
		imageBackground.Mode = ImageMode.Center;
		imageBackground.Image = (Image)(object)bckImage;
		base.PlotAreaBackground = imageBackground;
	}

	public void ClearBackImage()
	{
		base.PlotAreaBackground = null;
	}

	public void UpdateDiffRelLabel(float diff, float rel)
	{
		if (!float.IsNaN(diff) || !float.IsNaN(rel))
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = NumberConverter.Display(Math.Abs(diff), 1, round: true);
			if (float.IsNaN(diff))
			{
				stringBuilder.Append(Resource.NoReduction);
			}
			else
			{
				string value2 = Convert.ToString((int)Math.Round(rel));
				stringBuilder.Append(value2);
				stringBuilder.Append("% (");
				stringBuilder.Append(value);
				stringBuilder.Append(" ");
				stringBuilder.Append(SZ_GreekMu);
			}
			InitArrow();
			AddRmsLabel(stringBuilder.ToString());
		}
	}

	private void AddRmsLabel(string label)
	{
		AnnotationText annotationText;
		if (_annotsLabel == null)
		{
			_annotsLabel = new Annotations();
			base.Extensions.Add(_annotsLabel);
			annotationText = new AnnotationText();
			annotationText.Top = 2;
			annotationText.Left = base.Width - 92;
			annotationText.Font = (Font)(object)new Font(((Font)(object)Font).Name, 10f, FontStyle.Regular);
			annotationText.TextColor = (Color)BSPGraph.DATA_LABEL_COLOR;
			annotationText.Border.Color = (Color)Color.Transparent;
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
		Color color = BSPGraph.GetColor(status);
		base.Series[0].Color = (Color)color;
		InitArrow();
		_arrow1.List.Clear();
		if (status == DATA_STATUS.Noisy || status == DATA_STATUS.PostureChange)
		{
			base.Series[0].MarkerShape = MarkerShape.Circle;
			if (_annotsLabel != null)
			{
				AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
				if (!annotationText.Text.Equals(Resource.NoReduction))
				{
					_arrow1.List.Add(_anArrowDown);
				}
				annotationText.TextColor = (Color)BSPGraph.DATA_LABEL_COLOR;
			}
			_saveLabelColor = BSPGraph.DATA_LABEL_COLOR;
		}
		else if (Status == DATA_STATUS.Positive)
		{
			if (_annotsLabel != null)
			{
				AnnotationText annotationText2 = (AnnotationText)_annotsLabel.List[0];
				annotationText2.TextColor = (Color)BSPGraph.DATA_LABEL_COLOR_RED;
				_saveLabelColor = BSPGraph.DATA_LABEL_COLOR_RED;
			}
			_arrow1.List.Add(_anArrowDownRed);
		}
		else
		{
			_arrow1.List.Add(_anArrowDown);
			if (_annotsLabel != null)
			{
				AnnotationText annotationText3 = (AnnotationText)_annotsLabel.List[0];
				annotationText3.TextColor = (Color)BSPGraph.DATA_LABEL_COLOR;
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
		bool result = false;
		if (_axisYVal < (double)((int)Math.Ceiling(_maxVal) + 1))
		{
			result = true;
		}
		return result;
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
		for (int i = 0; i < size; i++)
		{
			AddData(i, data[i], status);
		}
		_rmsData.Visible = true;
		_dummy.Color = (Color)Color.DarkTurquoise;
		Refresh();
	}

	public int AddData(int pos, float val, DATA_STATUS status)
	{
		int num = pos * RMS_DATA_STEP;
		if (!float.IsNaN(val))
		{
			AddPoint(_rmsData.OriginalPosition, num, val);
			Color color = BSPGraph.GetColor(status);
			base.Series[_rmsData.OriginalPosition].Color = (Color)color;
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
			int num2 = num - RMS_DATA_STEP;
			if (num2 > 0 && (base.Data.Y[_rmsData.OriginalPosition, num2] == INVALID_RMS_VAL || base.Data.Y[_rmsData.OriginalPosition, num2] == double.NaN))
			{
				for (int i = 0; i < RMS_DATA_STEP; i++)
				{
					AddPoint(_rmsData.OriginalPosition, num2, val);
					num2++;
				}
			}
			if ((double)val > _maxVal)
			{
				_maxVal = val;
			}
		}
		else
		{
			int num3 = num;
			int num4 = num3 - RMS_DATA_STEP;
			if (num4 > 0)
			{
				AddPoint(_rmsData.OriginalPosition, num3, (float)INVALID_RMS_VAL);
				for (int j = 0; j < RMS_DATA_STEP; j++)
				{
					base.Points[_rmsData.OriginalPosition, num3].Color = (Color)Color.Transparent;
					base.Points[_rmsData.OriginalPosition, num3].MarkerShape = MarkerShape.Rect;
					num3--;
				}
			}
		}
		return num;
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
			_anArrowDown.Height = 13;
			_anArrowDown.Width = 11;
			_anArrowDown.Border.Color = (Color)Color.Transparent;
			_anArrowDown.Top = 6;
			_anArrowDown.Left = base.Width - 100;
			_anArrowDown.Picture = (Image)(object)_downArrowImage;
			_anArrowDownRed = new AnnotationPicture();
			_anArrowDownRed.Height = 13;
			_anArrowDownRed.Width = 11;
			_anArrowDownRed.Border.Color = (Color)Color.Transparent;
			_anArrowDownRed.Top = 6;
			_anArrowDownRed.Left = base.Width - 100;
			_anArrowDownRed.Picture = (Image)(object)_downArrowImageRed;
		}
	}

	public override void Paint(Graphics g, Rectangle rChart)
	{
		AnnotationText annotationText = (AnnotationText)_annotsLabel.List[0];
		Font font = (Font)(object)annotationText.Font;
		annotationText.Font = (Font)(object)new Font(font.Name, 8.25f);
		annotationText.Width += 10;
		_anArrowDown.Left += 15;
		_anArrowDownRed.Left += 15;
		annotationText.Left += 15;
		if (Status == DATA_STATUS.Positive)
		{
			base.AllSeries.Line.Width = 3;
		}
		base.Paint(g, rChart);
		annotationText.Font = (Font)(object)font;
		annotationText.Width -= 10;
		_anArrowDown.Left -= 15;
		_anArrowDownRed.Left = _anArrowDown.Left - 15;
		annotationText.Left -= 15;
	}

	private void InitBlackWhite()
	{
		base.AxisY.Grids.Minor.Visible = false;
		base.AxisY.Grids.Major.Visible = false;
		int num = (int)base.AxisX.Max;
		int series = 0;
		for (int i = 0; i < num; i++)
		{
			if ((Color)base.Points[series, i].Color != Color.Transparent)
			{
				base.Points[series, i].Color = (Color)Color.Black;
			}
		}
		base.AxisX.Sections.Clear();
	}
}
