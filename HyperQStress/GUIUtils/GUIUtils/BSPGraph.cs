using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;
using log4net;

namespace GUIUtils
{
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
		private static readonly ILog _log;
		public GRAPH_LOCATION _graphLoc = GRAPH_LOCATION.Level_1;
		public static Font FONT;
		public static Color DATA_COLOR;
		public static Color DATA_LABEL_COLOR;
		public static Color DATA_LABEL_COLOR_RED;
		public static Color NOISY_COLOR;
		public static Color NEGATIVE_COLOR;
		public static Color POSITIVE_COLOR;
		public static Color SIGNIFICANT_REDUCTION_COLOR;
		public static Color CENTRAL_AXIS_LABELS_COLOR;
		public static bool COLOR_CURVES;
		public static List<string> SignificantReductionLeads;
		protected Image _upArrowImage;
		protected Image _downArrowImage;
		protected Image _upArrowImageRed;
		protected Image _downArrowImageRed;
		protected bool isSignificantReduction;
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
					empty = ((AnnotationText)_leadLabel.List[0]).Text;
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
			SolidBackground background = new SolidBackground(Color.White);
			base.Background = background;
			Font = FONT;
			base.AllSeries.Color = DATA_COLOR;
			base.Size = GetSize();
			_event = BSPGraph_MouseMove;
			base.MouseMove += _event;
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
				float sample = data[i];
				if (!float.IsNaN(sample))
				{
					base.Data.Y[series, i] = sample;
				}
			}
		}

		public static Color GetColorByStatus(DATA_STATUS status)
		{
			switch (status)
			{
			case DATA_STATUS.PostureChange:
				return Color.Gray;
			case DATA_STATUS.Noisy:
				return NOISY_COLOR;
			case DATA_STATUS.Negative:
				return NEGATIVE_COLOR;
			case DATA_STATUS.Positive:
				return POSITIVE_COLOR;
			default:
				return Color.White;
			}
		}

		public Color GetColor(DATA_STATUS status)
		{
			if (status != DATA_STATUS.Positive && isSignificantReduction)
			{
				return SIGNIFICANT_REDUCTION_COLOR;
			}
			return GetColorByStatus(status);
		}

		public virtual void SetBackground(GRAPH_LOCATION loc)
		{
			ImageBackground imageBackground = new ImageBackground();
			imageBackground.BackColor = Color.Transparent;
			imageBackground.Mode = ImageMode.Stretch;
			switch (loc)
			{
			case GRAPH_LOCATION.Level_1:
				imageBackground.Image = Resource._402_small_graph_row_1;
				break;
			case GRAPH_LOCATION.Level_2:
				imageBackground.Image = Resource._402_small_graph_row_2;
				break;
			case GRAPH_LOCATION.Level_3:
				imageBackground.Image = Resource._402_small_graph_row_3;
				break;
			}
			base.Background = imageBackground;
		}

		protected virtual void BSPGraph_MouseMove(object sender, HitTestEventArgs e)
		{
			Cursor = Cursors.Default;
		}

		public virtual void AddMinPoint(int series, int x, float data)
		{
			if (x >= 0)
			{
				base.Data.Y[series, x] = data;
			}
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
			string tempFile = "chartCopy";
			if (!parentGraph.IsHandleCreated)
			{
				parentGraph.CreateHandle();
			}
			if (parentGraph.Parent != null && parentGraph.LeadLabel != "")
			{
				parentGraph.Parent.Invoke(new ExportGraphCallback(ExportGraph), parentGraph, tempFile);
			}
			else
			{
				Invoke(new ExportGraphCallback(ExportGraph), parentGraph, tempFile);
			}
			ImportGraph(this, tempFile);
			FileInfo fileInfo = new FileInfo(tempFile);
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
			int leftOffset = -8;
			if (base.AxisY.Visible)
			{
				leftOffset = 15;
			}
			annotationText.Left = 15 + leftOffset;
			annotationText.Font = new Font(Font.Name, 9.75f, FontStyle.Bold);
			annotationText.TextColor = Color.Black;
			annotationText.Border.Color = Color.Transparent;
			_leadLabel.List.Add(annotationText);
		}

		public new virtual void Paint(Graphics g, Rectangle rChart)
		{
			IBackgroundAdornment background = base.Background;
			base.Background = null;
			Color backColor = BackColor;
			BackColor = Color.White;
			Color axisYTextColor = base.AxisY.TextColor;
			Color axisY2TextColor = base.AxisY2.TextColor;
			Color axisXTextColor = base.AxisX.TextColor;
			if (axisYTextColor != Color.Transparent)
			{
				base.AxisY.TextColor = SystemColors.ControlText;
			}
			if (axisXTextColor != Color.Transparent)
			{
				base.AxisX.TextColor = SystemColors.ControlText;
			}
			if (axisY2TextColor != Color.Transparent)
			{
				base.AxisY2.TextColor = SystemColors.ControlText;
			}
			Color axisYLineColor = base.AxisY.Line.Color;
			Color axisXLineColor = base.AxisX.Line.Color;
			base.AxisX.Line.Color = Color.Gray;
			base.AxisY.Line.Color = Color.Gray;
			float emSize = 9.75f;
			FontStyle style = FontStyle.Bold;
			if (_leadLabel != null)
			{
				AnnotationText leadAnnotation = (AnnotationText)_leadLabel.List[0];
				emSize = leadAnnotation.Font.Size;
				style = leadAnnotation.Font.Style;
				leadAnnotation.Font = new Font(leadAnnotation.Font.Name, 8.25f);
				leadAnnotation.Width += 10;
			}
			_ = base.Width;
			_ = base.Height;
			if (COLOR_CURVES && SignificantReductionLeads.Contains(LeadLabel))
			{
				base.Series[0].Color = SIGNIFICANT_REDUCTION_COLOR;
			}
			try
			{
				Paint(g, rChart, PaintStyles.Background);
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
			base.Background = background;
			BackColor = backColor;
			base.AxisY.TextColor = axisYTextColor;
			base.AxisY2.TextColor = axisY2TextColor;
			base.AxisX.TextColor = axisXTextColor;
			base.AxisX.Line.Color = axisXLineColor;
			base.AxisY.Line.Color = axisYLineColor;
			if (_leadLabel != null)
			{
				AnnotationText leadAnnotation2 = (AnnotationText)_leadLabel.List[0];
				leadAnnotation2.Font = new Font(leadAnnotation2.Font.Name, emSize, style);
			}
		}

		static BSPGraph()
		{
			_log = LogManager.GetLogger(typeof(BSPGraph));
			FONT = new Font("Tahoma", 8f);
			DATA_COLOR = Color.FromArgb(0, 0, 0);
			DATA_LABEL_COLOR = Color.FromArgb(0, 128, 255);
			DATA_LABEL_COLOR_RED = Color.FromArgb(128, 0, 0);
			NOISY_COLOR = Color.FromArgb(180, 180, 180);
			NEGATIVE_COLOR = Color.FromArgb(0, 128, 255);
			POSITIVE_COLOR = Color.FromArgb(128, 0, 0);
			SIGNIFICANT_REDUCTION_COLOR = Color.Orange;
			CENTRAL_AXIS_LABELS_COLOR = Color.FromArgb(206, 226, 239);
			COLOR_CURVES = true;
			SignificantReductionLeads = new List<string>();
		}
	}
}
