using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;
using log4net;

namespace GUIUtils;

public abstract class BSPGraph : Chart
{
	public enum DATA_STATUS
	{
		PostureChange = -2,
		Noisy,
		Negative,
		Positive,
		NA
	}

	public enum GRAPH_LOCATION
	{
		None,
		Level_1,
		Level_2,
		Level_3
	}

	public delegate void ExportGraphCallback(BSPGraph graph, string file);

	public delegate void ImportGraphCallback(BSPGraph graph, string file);

	private static readonly ILog _log = LogManager.GetLogger(typeof(BSPGraph));

	public GRAPH_LOCATION _graphLoc = GRAPH_LOCATION.Level_1;

	public static Font FONT = new Font("Tahoma", 8f);

	public static Color DATA_COLOR = Color.FromArgb(0, 0, 0);

	public static Color DATA_LABEL_COLOR = Color.FromArgb(40, 100, 160);

	public static Color DATA_LABEL_COLOR_RED = Color.FromArgb(235, 35, 35);

	public static Color NOISY_COLOR = Color.FromArgb(180, 180, 180);

	public static Color NEGATIVE_COLOR = Color.FromArgb(77, 141, 171);

	public static Color CENTRAL_AXIS_LABELS_COLOR = Color.FromArgb(206, 226, 239);

	protected Image _upArrowImage;

	protected Image _downArrowImage;

	protected Image _upArrowImageRed;

	protected Image _downArrowImageRed;

	protected Annotations _arrow1;

	protected Annotations _arrow2;

	protected AnnotationPicture _anArrowUp;

	protected AnnotationPicture _anArrowDown;

	protected AnnotationPicture _anArrowUpRed;

	protected AnnotationPicture _anArrowDownRed;

	protected SeriesAttributes _dummy;

	protected Annotations _leadLabel;

	protected HitTestEventHandler _event;

	public GRAPH_LOCATION GraphLocation
	{
		get
		{
			return _graphLoc;
		}
		set
		{
			_graphLoc = value;
		}
	}

	public string LeadLabel
	{
		get
		{
			string empty = string.Empty;
			if (_leadLabel != null)
			{
				AnnotationText annotationText = (AnnotationText)_leadLabel.List[0];
				empty = annotationText.Text;
			}
			return empty;
		}
	}

	public virtual void InitChart()
	{
		ClearChart();
		base.ContextMenus = false;
		base.AxisY.Grids.Minor.TickMark = TickMark.None;
		base.AxisX.Grids.Minor.TickMark = TickMark.None;
		base.AxisY.Grids.Major.TickMark = TickMark.None;
		base.AxisX.Grids.Major.TickMark = TickMark.None;
		base.LegendBox.Visible = false;
		SolidBackground background = new SolidBackground((Color)Color.White);
		base.Background = background;
		Font = FONT;
		base.AllSeries.Color = (Color)DATA_COLOR;
		base.Size = GetSize();
		_event = BSPGraph_MouseMove;
		base.MouseMove += _event;
		SetBackground(_graphLoc);
	}

	public virtual void ClearChart()
	{
		base.Data.Clear();
		base.Points.Clear();
		base.Extensions.Clear();
		base.Series.Clear();
		_arrow1 = null;
		_arrow2 = null;
		_dummy = null;
		_leadLabel = null;
		base.MouseMove -= _event;
	}

	public virtual void InitDummy(int size)
	{
		if (_dummy == null)
		{
			_dummy = new SeriesAttributes();
			_dummy.Visible = false;
			base.Series.AddRange(new SeriesAttributes[1] { _dummy });
			base.AxisX.Max = 0.0;
		}
		if (base.AxisX.Max < (double)size)
		{
			float[] data = new float[size];
			LoadGraph(data, size, _dummy.OriginalPosition);
			base.AxisX.Max = size;
		}
	}

	public abstract Size GetSize();

	public virtual void LoadGraph(float[] data, int size, int series)
	{
		for (int i = 0; i < size; i++)
		{
			float num = data[i];
			if (!float.IsNaN(num))
			{
				base.Data.Y[series, i] = num;
			}
		}
	}

	public static Color GetColor(DATA_STATUS status)
	{
		Color result = Color.White;
		switch (status)
		{
		case DATA_STATUS.Noisy:
			result = Color.Gray;
			break;
		case DATA_STATUS.PostureChange:
			result = Color.Gray;
			break;
		case DATA_STATUS.Negative:
			result = NEGATIVE_COLOR;
			break;
		case DATA_STATUS.Positive:
			result = Color.Red;
			break;
		}
		return result;
	}

	public virtual void SetBackground(GRAPH_LOCATION loc)
	{
		ImageBackground imageBackground = new ImageBackground();
		imageBackground.BackColor = (Color)Color.Transparent;
		imageBackground.Mode = ImageMode.Stretch;
		switch (loc)
		{
		case GRAPH_LOCATION.Level_1:
			imageBackground.Image = (Image)(object)Resource._402_small_graph_row_1;
			break;
		case GRAPH_LOCATION.Level_2:
			imageBackground.Image = (Image)(object)Resource._402_small_graph_row_2;
			break;
		case GRAPH_LOCATION.Level_3:
			imageBackground.Image = (Image)(object)Resource._402_small_graph_row_3;
			break;
		}
		base.Background = imageBackground;
	}

	protected virtual void BSPGraph_MouseMove(object sender, HitTestEventArgs e)
	{
		Cursor = Cursors.Default;
	}

	public virtual void AddPoint(int series, int x, float data)
	{
		if (x >= 0)
		{
			base.Data.Y[series, x] = data;
		}
	}

	public virtual void Copy(BSPGraph parentGraph)
	{
		string text = "chartCopy";
		if (parentGraph.Parent != null)
		{
			parentGraph.Parent.Invoke(new ExportGraphCallback(ExportGraph), parentGraph, text);
		}
		else
		{
			Invoke(new ExportGraphCallback(ExportGraph), parentGraph, text);
		}
		ImportGraph(this, text);
		FileInfo fileInfo = new FileInfo(text);
		string leadLabel = parentGraph.LeadLabel;
		if (leadLabel != null && leadLabel.Length > 0)
		{
			AddLeadLabel(leadLabel);
		}
		fileInfo.Delete();
	}

	public void ExportGraph(BSPGraph graph, string file)
	{
		try
		{
			graph.Export(FileFormat.Binary, file);
		}
		catch (Exception message)
		{
			_log.Error(message);
		}
	}

	public void ImportGraph(BSPGraph graph, string file)
	{
		graph.Import(FileFormat.Binary, file);
	}

	public void AddLeadLabel(string lead)
	{
		_leadLabel = new Annotations();
		base.Extensions.Add(_leadLabel);
		AnnotationText annotationText = new AnnotationText();
		annotationText.Text = lead;
		annotationText.Top = 2;
		int num = -8;
		if (base.AxisY.Visible)
		{
			num = 15;
		}
		annotationText.Left = 15 + num;
		annotationText.Font = (Font)(object)new Font(((Font)(object)Font).Name, 9.75f, FontStyle.Bold);
		annotationText.TextColor = (Color)Color.Black;
		annotationText.Border.Color = (Color)Color.Transparent;
		_leadLabel.List.Add(annotationText);
	}

	public new virtual void Paint(Graphics g, Rectangle rChart)
	{
		IBackgroundAdornment background = base.Background;
		base.Background = null;
		Color backColor = (Color)BackColor;
		BackColor = Color.White;
		Color textColor = (Color)base.AxisY.TextColor;
		Color textColor2 = (Color)base.AxisY2.TextColor;
		Color textColor3 = (Color)base.AxisX.TextColor;
		if (textColor != Color.Transparent)
		{
			base.AxisY.TextColor = (Color)SystemColors.ControlText;
		}
		if (textColor3 != Color.Transparent)
		{
			base.AxisX.TextColor = (Color)SystemColors.ControlText;
		}
		if (textColor2 != Color.Transparent)
		{
			base.AxisY2.TextColor = (Color)SystemColors.ControlText;
		}
		Color color = (Color)base.AxisY.Line.Color;
		Color color2 = (Color)base.AxisX.Line.Color;
		base.AxisX.Line.Color = (Color)Color.Gray;
		base.AxisY.Line.Color = (Color)Color.Gray;
		float emSize = 9.75f;
		FontStyle style = FontStyle.Bold;
		if (_leadLabel != null)
		{
			AnnotationText annotationText = (AnnotationText)_leadLabel.List[0];
			emSize = ((Font)(object)annotationText.Font).Size;
			style = ((Font)(object)annotationText.Font).Style;
			annotationText.Font = (Font)(object)new Font(((Font)(object)annotationText.Font).Name, 8.25f);
			annotationText.Width += 10;
			annotationText.Top -= 10;
		}
		_ = base.Width;
		_ = base.Height;
		try
		{
			Paint((Graphics)(object)g, (Rectangle)rChart, PaintStyles.Background);
		}
		catch (Exception message)
		{
			_log.Error(message);
		}
		base.Background = background;
		BackColor = backColor;
		base.AxisY.TextColor = (Color)textColor;
		base.AxisY2.TextColor = (Color)textColor2;
		base.AxisX.TextColor = (Color)textColor3;
		base.AxisX.Line.Color = (Color)color2;
		base.AxisY.Line.Color = (Color)color;
		if (_leadLabel != null)
		{
			AnnotationText annotationText2 = (AnnotationText)_leadLabel.List[0];
			annotationText2.Font = (Font)(object)new Font(((Font)(object)annotationText2.Font).Name, emSize, style);
		}
	}
}
