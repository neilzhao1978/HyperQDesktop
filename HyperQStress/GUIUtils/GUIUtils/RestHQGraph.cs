using System.ComponentModel;
using System.Drawing;
using System.IO;
using ChartFX.WinForms;
using ChartFX.WinForms.Adornments;
using ChartFX.WinForms.Annotation;
using CommonUtils;
using log4net;

namespace GUIUtils
{
	public class RestHQGraph : BSPGraph
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(RestHQGraph));
		private float INVALID_VAL = 100f;
		private SeriesAttributes _hfData;
		private SeriesAttributes _envData;
		protected Annotations _annotsLabel;
		public SeriesAttributes HfData => _hfData;
		public SeriesAttributes EnvData => _envData;

		public override void InitChart()
		{
			((ISupportInitialize)this).BeginInit();
			ClearChart();
			base.ContextMenus = false;
			base.AxisY.Grids.Minor.TickMark = TickMark.None;
			base.AxisX.Grids.Minor.TickMark = TickMark.None;
			base.AxisY.Grids.Major.TickMark = TickMark.None;
			base.AxisX.Grids.Major.TickMark = TickMark.None;
			base.LegendBox.Visible = false;
			SolidBackground background = new SolidBackground(Color.White);
			base.Background = background;
			Font = BSPGraph.FONT;
			base.AllSeries.Color = BSPGraph.DATA_COLOR;
			_event = BSPGraph_MouseMove;
			base.MouseMove += _event;
			SetBackground(_graphLoc);
			base.PlotAreaMargin.Top = 1;
			base.PlotAreaMargin.Left = 27;
			base.PlotAreaMargin.Right = 2;
			base.PlotAreaMargin.Bottom = 1;
			base.AxisY.Title.Alignment = StringAlignment.Near;
			base.AxisY.Title.Font = new Font(BSPGraph.FONT.Name, 1f);
			base.AxisY.Font = new Font(BSPGraph.FONT.Name, 8f);
			base.AxisY.TextColor = Color.White;
			base.AxisY.LabelTrimming = StringTrimming.Character;
			base.AxisY.Max = 10.0;
			base.AxisY.Min = -10.0;
			base.AxisY.Step = 4.0;
			base.AxisY.MinorStep = 1.0;
			base.AxisX.Max = 6.0;
			base.AxisX.Min = 0.0;
			_hfData = new SeriesAttributes();
			_hfData.Color = GetColor(DATA_STATUS.Negative);
			_hfData.Line.Width = 1;
			_hfData.MarkerShape = MarkerShape.None;
			_envData = new SeriesAttributes();
			_envData.Color = Color.Black;
			_envData.Line.Width = 2;
			_envData.MarkerShape = MarkerShape.None;
			base.Series.AddRange(new SeriesAttributes[2] { _envData, _hfData });
			base.Data.Series = 2;
			base.ToolTips = false;
			_annotsLabel = null;
			base.Extensions.Clear();
			((ISupportInitialize)this).EndInit();
		}

		public override void SetBackground(GRAPH_LOCATION loc)
		{
			BackColor = Color.FromArgb(95, 145, 182);
			base.PlotAreaColor = Color.White;
			base.Border.Color = Color.Transparent;
		}

		public override Size GetSize()
		{
			return new Size(230, 200);
		}

		public override void Copy(BSPGraph parentGraph)
		{
			string fileName = "chartCopy";
			ExportGraph(parentGraph, fileName);
			ImportGraph(this, fileName);
			FileInfo fileInfo = new FileInfo(fileName);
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
				((AnnotationText)((Annotations)base.Extensions[0]).List[0]).Font = new Font(Font.Name, 8f, FontStyle.Regular);
			}
			fileInfo.Delete();
		}

		public void LoadHFData(float[] data, int size, bool bHfBigRange)
		{
			bool hadData = false;
			if (bHfBigRange)
			{
				base.AxisY.Max = 18.0;
				base.AxisY.Min = -18.0;
			}
			for (int i = 0; i < size; i++)
			{
				float value = data[i];
				if (!float.IsNaN(value))
				{
					base.Data.Y[_hfData.OriginalPosition, i] = value;
					hadData = true;
					continue;
				}
				try
				{
					AddPoint(_hfData.OriginalPosition, i, INVALID_VAL);
					base.Points[_hfData.OriginalPosition, i].Color = Color.Transparent;
					base.Points[_hfData.OriginalPosition, i].MarkerShape = MarkerShape.Rect;
					if (hadData && i > 0)
					{
						hadData = false;
						base.Points[_hfData.OriginalPosition, i - 1].Color = Color.Transparent;
						base.Points[_hfData.OriginalPosition, i - 1].MarkerShape = MarkerShape.Rect;
					}
				}
				catch
				{
				}
			}
		}

		public void LoadEnvData(float[] data, int size)
		{
			bool hadData = false;
			for (int i = 0; i < size; i++)
			{
				float value = data[i];
				if (!float.IsNaN(value))
				{
					base.Data.Y[_envData.OriginalPosition, i] = value;
					hadData = true;
					continue;
				}
				AddPoint(_envData.OriginalPosition, i, INVALID_VAL);
				base.Points[_envData.OriginalPosition, i].Color = Color.Transparent;
				base.Points[_envData.OriginalPosition, i].MarkerShape = MarkerShape.Rect;
				if (hadData && i > 0)
				{
					hadData = false;
					base.Points[_envData.OriginalPosition, i - 1].Color = Color.Transparent;
					base.Points[_envData.OriginalPosition, i - 1].MarkerShape = MarkerShape.Rect;
				}
			}
		}

		public void LoadRAZData(float[] data, int size)
		{
			for (int i = 0; i < size; i++)
			{
				float value = data[i];
				if (!float.IsNaN(value))
				{
					base.Data.Y[_envData.OriginalPosition, i] = value;
				}
			}
			Refresh();
		}

		public void SetStatus(int status)
		{
			if (status == 1)
			{
				_envData.Color = Color.Red;
			}
			else
			{
				_envData.Color = Color.Black;
			}
		}

		public void UpdatHQLabel(float hqVal)
		{
			string label = string.Empty;
			if (!float.IsNaN(hqVal))
			{
				label = NumberConverter.Display(hqVal, 1, round: true) + "%";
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
				annotationText.Font = new Font(Font.Name, 10f, FontStyle.Regular);
				annotationText.TextColor = BSPGraph.DATA_LABEL_COLOR;
				annotationText.Border.Color = Color.Transparent;
				_annotsLabel.List.Add(annotationText);
				_leadLabel.List[0].Left += 5;
			}
			else
			{
				annotationText = (AnnotationText)_annotsLabel.List[0];
			}
			annotationText.Text = label;
		}
	}
}
