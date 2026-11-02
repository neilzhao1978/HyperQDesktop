using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;
using CommonUtils;
using log4net;

namespace GUIUtils;

public class RestHQGraph : BSPGraph
{
	private Color backgroundColor = Color.FromArgb(205, 210, 215);

	private Color borderColor = Color.FromArgb(62, 101, 129);

	private Color innerBackgroundColor = Color.FromArgb(236, 236, 255);

	private int cornerRadius = 20;

	private static readonly ILog _log = LogManager.GetLogger(typeof(RestHQGraph));

	private float INVALID_VAL = 100f;

	private SeriesAttributes _hfData;

	private SeriesAttributes _envData;

	protected Annotations _annotsLabel;

	private static readonly Font HOVER_FONT = new Font(BSPGraph.FONT.Name, 7.5f);

	private static readonly string SZ_MicroVolt = new string('μ', 1) + "V";

	private int _hoverIndex = -1;

	private int _dataCount;

	private double _zoomMin = -1.0;

	private double _zoomMax = -1.0;

	public SeriesAttributes HfData => _hfData;

	public SeriesAttributes EnvData => _envData;

	public RestHQGraph()
	{
		base.MouseLeave += RestHQGraph_MouseLeave;
		base.PostPaint += RestHQGraph_PostPaint;
	}

	public override void InitChart()
	{
		((ISupportInitialize)this).BeginInit();
		ClearChart();
		_hoverIndex = -1;
		_dataCount = 0;
		_zoomMin = -1.0;
		_zoomMax = -1.0;
		base.ContextMenus = false;
		base.AxisY.Grids.Minor.TickMark = TickMark.None;
		base.AxisX.Grids.Minor.TickMark = TickMark.None;
		base.AxisY.Grids.Major.TickMark = TickMark.None;
		base.AxisX.Grids.Major.TickMark = TickMark.None;
		base.LegendBox.Visible = false;
		SolidBackground background = new SolidBackground((Color)Color.White);
		base.Background = background;
		Font = BSPGraph.FONT;
		base.AllSeries.Color = (Color)BSPGraph.DATA_COLOR;
		_event = BSPGraph_MouseMove;
		base.MouseMove += _event;
		SetBackground();
		base.PlotAreaMargin.Top = 1;
		base.PlotAreaMargin.Left = 27;
		base.PlotAreaMargin.Right = 2;
		base.PlotAreaMargin.Bottom = 1;
		base.AxisY.Title.Alignment = StringAlignment.Near;
		base.AxisY.Title.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 1f);
		base.AxisY.Font = (Font)(object)new Font(BSPGraph.FONT.Name, 8f);
		base.AxisY.TextColor = (Color)Color.Black;
		base.AxisY.LabelTrimming = StringTrimming.Character;
		base.AxisY.Max = 10.0;
		base.AxisY.Min = -10.0;
		base.AxisY.Step = 4.0;
		base.AxisY.MinorStep = 1.0;
		base.AxisX.Visible = true;
		base.AxisX.Grids.Major.Visible = false;
		base.ExtraStyle &= ~ChartStyles.ScrollBars;
		base.AxisX.Style |= AxisStyles.HideText;
		base.AxisX.Max = 6.0;
		base.AxisX.Min = 0.0;
		_hfData = new SeriesAttributes();
		_hfData.Color = (Color)BSPGraph.GetColor(DATA_STATUS.Negative);
		_hfData.Line.Width = 1;
		_hfData.MarkerShape = MarkerShape.None;
		_envData = new SeriesAttributes();
		_envData.Color = (Color)Color.Black;
		_envData.Line.Width = 2;
		_envData.MarkerShape = MarkerShape.None;
		base.Series.AddRange(new SeriesAttributes[2] { _envData, _hfData });
		base.Data.Series = 2;
		base.ToolTips = false;
		_annotsLabel = null;
		base.Extensions.Clear();
		((ISupportInitialize)this).EndInit();
	}

	private Image CreateBackgroundImage()
	{
		Image image = new Bitmap(base.Width, base.Height);
		Graphics graphics = Graphics.FromImage(image);
		int num = 30;
		int num2 = base.Size.Width - num;
		graphics.Clear(backgroundColor);
		GraphicsHelper.DrawRoundedRectangle(graphics, new Rectangle(num, 1, num2, base.Height - 2), cornerRadius, borderColor, innerBackgroundColor);
		return image;
	}

	public void SetBackground()
	{
		BackColor = Color.FromArgb(205, 210, 215);
		base.PlotAreaColor = (Color)Color.Transparent;
		base.AxesStyle = AxesStyle.None;
		base.Border.Color = (Color)Color.Transparent;
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)backgroundColor;
		imageBackground.Mode = ImageMode.Stretch;
		imageBackground.Image = (Image)(object)CreateBackgroundImage();
		base.Background = imageBackground;
	}

	public override void SetBackground(GRAPH_LOCATION loc)
	{
		BackColor = Color.FromArgb(205, 210, 215);
		base.PlotAreaColor = (Color)Color.Transparent;
		base.Border.Color = (Color)Color.Transparent;
	}

	public override Size GetSize()
	{
		return new Size(230, 200);
	}

	public override void Copy(BSPGraph parentGraph)
	{
		string text = "chartCopy";
		ExportGraph(parentGraph, text);
		ImportGraph(this, text);
		FileInfo fileInfo = new FileInfo(text);
		string leadLabel = parentGraph.LeadLabel;
		if (leadLabel != null && leadLabel.Length > 0)
		{
			AddLeadLabel(leadLabel);
			_leadLabel.List[0].Left += 5;
		}
		if (base.Extensions.Count > 0)
		{
			((Annotations)base.Extensions[0]).List[0].Left = 115;
			((AnnotationText)((Annotations)base.Extensions[0]).List[0]).Text += ".";
			((AnnotationText)((Annotations)base.Extensions[0]).List[0]).Font = (Font)(object)new Font(((Font)(object)Font).Name, 8f, FontStyle.Regular);
		}
		fileInfo.Delete();
	}

	public void LoadHFData(float[] data, int size)
	{
		LoadHFData(data, size, 10.0);
	}

	public void LoadHFData(float[] data, int size, double range)
	{
		bool flag = false;
		_dataCount = size;
		_hoverIndex = -1;
		if (range == 2.0)
		{
			range = 4.0;
		}
		base.AxisY.Max = range;
		base.AxisY.Min = 0.0 - range;
		if (range <= 6.0)
		{
			base.AxisY.Step = range - 2.0;
		}
		else
		{
			base.AxisY.Step = (range - 2.0) / 2.0;
		}
		for (int i = 0; i < size; i++)
		{
			float num = data[i];
			if (!float.IsNaN(num))
			{
				base.Data.Y[_hfData.OriginalPosition, i] = num;
				flag = true;
				continue;
			}
			try
			{
				AddPoint(_hfData.OriginalPosition, i, INVALID_VAL);
				base.Points[_hfData.OriginalPosition, i].Color = (Color)Color.Transparent;
				base.Points[_hfData.OriginalPosition, i].MarkerShape = MarkerShape.Rect;
				if (flag && i > 0)
				{
					flag = false;
					base.Points[_hfData.OriginalPosition, i - 1].Color = (Color)Color.Transparent;
					base.Points[_hfData.OriginalPosition, i - 1].MarkerShape = MarkerShape.Rect;
				}
			}
			catch
			{
			}
		}
	}

	public void SetAxisXZoom(double min, double max)
	{
		_zoomMin = min;
		_zoomMax = max;
		base.AxisX.Zoom(min, max);
	}

	public void LoadEnvData(float[] data, int size)
	{
		bool flag = false;
		for (int i = 0; i < size; i++)
		{
			float num = data[i];
			if (!float.IsNaN(num))
			{
				base.Data.Y[_envData.OriginalPosition, i] = num;
				flag = true;
				continue;
			}
			AddPoint(_envData.OriginalPosition, i, INVALID_VAL);
			base.Points[_envData.OriginalPosition, i].Color = (Color)Color.Transparent;
			base.Points[_envData.OriginalPosition, i].MarkerShape = MarkerShape.Rect;
			if (flag && i > 0)
			{
				flag = false;
				base.Points[_envData.OriginalPosition, i - 1].Color = (Color)Color.Transparent;
				base.Points[_envData.OriginalPosition, i - 1].MarkerShape = MarkerShape.Rect;
			}
		}
	}

	public void LoadRAZData(float[] data, int size)
	{
		for (int i = 0; i < size; i++)
		{
			float num = data[i];
			if (!float.IsNaN(num))
			{
				base.Data.Y[_envData.OriginalPosition, i] = num;
			}
		}
		Refresh();
	}

	public void SetStatus(int status)
	{
		if (status == 1)
		{
			_envData.Color = (Color)Color.Red;
		}
		else
		{
			_envData.Color = (Color)Color.Black;
		}
	}

	public void UpdatHQLabel(float hqVal)
	{
		string label = string.Empty;
		if (!float.IsNaN(hqVal))
		{
			label = NumberConverter.Display(hqVal, 2, round: true) + "%";
		}
		AddHQLabel(label);
	}

	private void AddHQLabel(string label)
	{
		AnnotationText annotationText;
		if (_annotsLabel == null)
		{
			_annotsLabel = new Annotations();
			base.Extensions.Add(_annotsLabel);
			annotationText = new AnnotationText();
			annotationText.Top = 2;
			annotationText.Left = base.Width - 46;
			annotationText.Font = (Font)(object)new Font(((Font)(object)Font).Name, 10f, FontStyle.Regular);
			annotationText.TextColor = (Color)BSPGraph.DATA_LABEL_COLOR;
			annotationText.Border.Color = (Color)Color.Transparent;
			_annotsLabel.List.Add(annotationText);
			_leadLabel.List[0].Left += 5;
		}
		else
		{
			annotationText = (AnnotationText)_annotsLabel.List[0];
		}
		annotationText.Text = label;
	}

	public override void Paint(Graphics g, Rectangle rChart)
	{
		int hoverIndex = _hoverIndex;
		_hoverIndex = -1;
		base.Paint(g, rChart);
		_hoverIndex = hoverIndex;
	}

	protected override void BSPGraph_MouseMove(object sender, HitTestEventArgs e)
	{
		base.BSPGraph_MouseMove(sender, e);
		SetHoverIndex(FindHoverIndex(e.X, e.Y));
	}

	private void RestHQGraph_MouseLeave(object sender, EventArgs e)
	{
		SetHoverIndex(-1);
	}

	private void RestHQGraph_PostPaint(object sender, CustomPaintEventArgs e)
	{
		if (_hoverIndex < 0 || _hfData == null || !_hfData.Visible)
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

	private void GetPlotBounds(out int left, out int right, out int top, out int bottom)
	{
		double xMin = base.AxisX.Min;
		double xMax = base.AxisX.Max;
		if (_zoomMax > _zoomMin)
		{
			xMin = _zoomMin;
			xMax = _zoomMax;
		}
		int x1 = base.AxisX.ValueToPixel(xMin);
		int x2 = base.AxisX.ValueToPixel(xMax);
		int y1 = base.AxisY.ValueToPixel(base.AxisY.Max);
		int y2 = base.AxisY.ValueToPixel(base.AxisY.Min);
		left = Math.Min(x1, x2);
		right = Math.Max(x1, x2);
		top = Math.Min(y1, y2);
		bottom = Math.Max(y1, y2);
	}

	private int FindHoverIndex(int x, int y)
	{
		if (_hfData == null || !_hfData.Visible || _dataCount <= 0)
		{
			return -1;
		}
		try
		{
			GetPlotBounds(out int left, out int right, out int top, out int bottom);
			if (x < left || x > right || y < top || y > bottom)
			{
				return -1;
			}
			int index = (int)Math.Round(base.AxisX.PixelToValue(x));
			if (index < 0 || index >= _dataCount || !IsValidValue(GetSeriesValue(_hfData, index)))
			{
				return -1;
			}
			if (_zoomMax > _zoomMin && ((double)index < _zoomMin || (double)index > _zoomMax))
			{
				return -1;
			}
			return index;
		}
		catch (Exception)
		{
			return -1;
		}
	}

	private void SetHoverIndex(int index)
	{
		if (index != _hoverIndex)
		{
			_hoverIndex = index;
			Refresh();
		}
	}

	private double GetSeriesValue(SeriesAttributes series, int index)
	{
		try
		{
			return base.Data.Y[series.OriginalPosition, index];
		}
		catch (Exception)
		{
			return double.NaN;
		}
	}

	private bool IsValidValue(double val)
	{
		return !double.IsNaN(val) && val != (double)INVALID_VAL && Math.Abs(val) < 1E+100;
	}

	// First sample of the envelope, i.e. the QRS onset in display coordinates.
	private int FindQrsOnset()
	{
		for (int i = 0; i < _dataCount; i++)
		{
			if (IsValidValue(GetSeriesValue(_envData, i)))
			{
				return i;
			}
		}
		return -1;
	}

	private string FormatHoverTime(int index)
	{
		int onset = FindQrsOnset();
		if (onset < 0)
		{
			return index.ToString(CultureInfo.InvariantCulture) + " ms";
		}
		int ms = index - onset;
		return "QRS " + ((ms >= 0) ? "+" : "") + ms.ToString(CultureInfo.InvariantCulture) + " ms";
	}

	private static string FormatMicroVolt(string prefix, double val)
	{
		return prefix + val.ToString("0.00", CultureInfo.InvariantCulture) + " " + SZ_MicroVolt;
	}

	private void DrawHoverReadout(Graphics g)
	{
		double hfVal = GetSeriesValue(_hfData, _hoverIndex);
		if (!IsValidValue(hfVal))
		{
			return;
		}
		double envVal = GetSeriesValue(_envData, _hoverIndex);
		GetPlotBounds(out int _, out int _, out int plotTop, out int plotBottom);
		int px = base.AxisX.ValueToPixel(_hoverIndex);
		int py = Math.Max(plotTop, Math.Min(plotBottom, base.AxisY.ValueToPixel(hfVal)));
		string[] lines = ((!IsValidValue(envVal)) ? new string[2]
		{
			FormatHoverTime(_hoverIndex),
			FormatMicroVolt("HF ", hfVal)
		} : new string[3]
		{
			FormatHoverTime(_hoverIndex),
			FormatMicroVolt("HF ", hfVal),
			FormatMicroVolt("Env ", envVal)
		});
		Color seriesColor = base.Series[_hfData.OriginalPosition].Color;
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
		float lineHeight = 0f;
		float maxWidth = 0f;
		foreach (string line in lines)
		{
			SizeF size = g.MeasureString(line, HOVER_FONT);
			lineHeight = Math.Max(lineHeight, size.Height);
			maxWidth = Math.Max(maxWidth, size.Width);
		}
		int boxWidth = (int)Math.Ceiling(maxWidth) + 8;
		int boxHeight = (int)Math.Ceiling(lineHeight * (float)lines.Length) + 6;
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
		for (int i = 0; i < lines.Length; i++)
		{
			g.DrawString(lines[i], HOVER_FONT, Brushes.Black, boxLeft + 4, (float)(boxTop + 3) + lineHeight * (float)i);
		}
		g.SmoothingMode = smoothingMode;
	}
}
