using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;
using BSPResources;
using ChartFX.WinForms.Annotation;
using GUIUtils;
using GUIUtils.BSPChart;
using HyperQAnalysisRest.Resources;
using HyperQAnalysisRest.UI;
using log4net;

namespace HyperQAnalysisRest.Printouts
{
	public class PrintForm
	{
		public static Font PAGE_FONT;

		private static readonly ILog _log;

		private BasePrintForm _frm;

		private bool _landscape;

		private int _pageNo;

		private int _totalPages;

		private int _shift;

		private int _paperWidth = 1000;

		private int _paperHeight = 800;

		private static int LETTER_SHIFT;

		private int _iCurrentPageIndex;

		private int _maxWidth;

		private PrintController _controller;

		private List<Color> colors = new List<Color>();

		public PrintForm(BasePrintForm frm, bool landscape, int pageNo, int totalPages, PrintController controller)
		{
			_frm = frm;
			_landscape = landscape;
			_pageNo = pageNo;
			_totalPages = totalPages;
			_controller = controller;
		}

		public void Execute()
		{
			if (_frm != null && _frm.Initialized)
			{
				PrintDocument printDocument = new PrintDocument();
				if (!printDocument.PrinterSettings.DefaultPageSettings.PaperSize.PaperName.Contains("A4"))
				{
					_shift = LETTER_SHIFT;
				}
				if (_landscape)
				{
					printDocument.DefaultPageSettings.Landscape = true;
				}
				_paperWidth = printDocument.DefaultPageSettings.Bounds.Width;
				_paperHeight = printDocument.DefaultPageSettings.Bounds.Height;
				printDocument.BeginPrint += PrintDocument_BeginPrint;
				printDocument.PrintPage += PrintDocument_PrintPage;
				ThreadPoolPrintCallback(printDocument);
			}
		}

		private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
		{
			_iCurrentPageIndex = 0;
		}

		public void ThreadPoolPrintCallback(object printDocObj)
		{
			PrintDocument printDocument = (PrintDocument)printDocObj;
			try
			{
				printDocument.PrintController = _controller;
				printDocument.Print();
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
		{
			Rectangle rectangle = new Rectangle(e.PageBounds.Location, e.PageBounds.Size);
			Point[] array = GeneratePrintingOffsets(rectangle);
			e.Graphics.SetClip(rectangle);
			Point ptOffset = new Point(-array[_iCurrentPageIndex].X, -array[_iCurrentPageIndex].Y);
			ptOffset.Offset(rectangle.X, rectangle.Y);
			DrawForm(e.Graphics, ptOffset);
			e.HasMorePages = _iCurrentPageIndex < array.Length - 1;
			_iCurrentPageIndex++;
		}

		private Point[] GeneratePrintingOffsets(Rectangle rMargins)
		{
			int num = (int)Math.Ceiling((double)_frm.Width / (double)rMargins.Width);
			int num2 = (int)Math.Ceiling((double)_frm.Height / (double)rMargins.Height);
			Point[] array = new Point[num * num2];
			for (int num3 = 0; num3 < num2; num3++)
			{
				for (int num4 = 0; num4 < num; num4++)
				{
					array[num3 * num + num4] = new Point(num4 * rMargins.Width, num3 * rMargins.Height);
				}
			}
			return array;
		}

		private void DrawForm(Graphics g, Point ptOffset)
		{
			int num = (int)g.MeasureString(_frm.Text, _frm.Font).Height;
			ptOffset.Offset(0, new Rectangle(ptOffset.X, ptOffset.Y, _frm.Width, num + 2).Height);
			g.FillRectangle(new SolidBrush(_frm.BackColor), ptOffset.X, ptOffset.Y, _frm.Width, _frm.Height);
			DrawControl(_frm, ptOffset, g);
			if (_frm.SupportVerticalLogo() || _shift == 0)
			{
				_ = Resource.BSP_logo_full_vertical;
				int num2 = Math.Max(_paperWidth - 72, _maxWidth - 4);
				Point location = new Point(num2, _paperHeight - 90);
				new Rectangle(location, new Size(22, 51));
				BSPVerticalLabel bSPVerticalLabel = new BSPVerticalLabel();
				bSPVerticalLabel.AutoSize = false;
				bSPVerticalLabel.Size = new Size(14, 200);
				bSPVerticalLabel.BackColor = Color.White;
				bSPVerticalLabel.ForeColor = SystemColors.ControlText;
				bSPVerticalLabel.Text = "";
				bSPVerticalLabel.Visible = false;
				int num3 = Math.Max(_paperWidth - 64, _maxWidth + 6);
				Point point = new Point(num3, _paperHeight - 294);
				bSPVerticalLabel.Paint(point, g);
				BSPVerticalLabel bSPVerticalLabel2 = new BSPVerticalLabel();
				bSPVerticalLabel2.AutoSize = false;
				bSPVerticalLabel2.Size = new Size(14, 200);
				bSPVerticalLabel2.BackColor = Color.White;
				bSPVerticalLabel2.ForeColor = SystemColors.ControlText;
				bSPVerticalLabel2.Text = "version: " + Texts.ProductVersion;
				int num4 = Math.Max(_paperWidth - 64, _maxWidth + 6);
				Point point2 = new Point(num4, _paperHeight - 428);
				bSPVerticalLabel2.Paint(point2, g);
			}
			else
			{
				Bitmap bSP_logo_horiz = Resource.BSP_logo_horiz;
				Point location2 = new Point(_paperWidth - 205, _paperHeight - 55);
				Rectangle rec = new Rectangle(location2, new Size(51, 22));
				DrawImage(bSP_logo_horiz, g, rec);
				Label lbl = new Label
				{
					AutoSize = true,
					BackColor = Color.White,
					ForeColor = SystemColors.ControlText,
					Text = "www.bspmedical.com"
				};
				Point point3 = new Point(_paperWidth - 155, _paperHeight - 50);
				DrawLabel(lbl, point3, g);
			}
		}

		private void DrawRestHQGraphControl(RestHQGraph c, Point p, Graphics g)
		{
			RestHQGraph parentGraph = (RestHQGraph)_frm.GetGraphControl(c);
			c.Copy(parentGraph);
			if (c.Extensions != null && c.Extensions.Count > 0)
			{
				Annotations annotations = (Annotations)c.Extensions[0];
				if (annotations.List != null && annotations.List.Count > 0)
				{
					AnnotationText annotationText = (AnnotationText)((Annotations)c.Extensions[0]).List[0];
					if (annotationText.Text == ".")
					{
						annotationText.Text = "";
					}
					else
					{
						annotationText.Top -= 10;
					}
				}
			}
			if (c.Series.Count >= 2 && c.Series[0].Color == Color.FromArgb(255, Color.Red))
			{
				c.Series[0].Line.Width = 3;
			}
			c.SetAxisXZoom(HQGUIHandler.ZoomMinimum, HQGUIHandler.ZoomMaximum);
			c.AxisY.Grids.Major.Color = Color.FromArgb(60, 60, 60);
			c.AxisY.Grids.Major.Style = DashStyle.Solid;
			Rectangle rChart = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.Paint(g, rChart);
		}

		private void DrawControl(Control ctl, Point ptOffset, Graphics g)
		{
			foreach (Control control in ctl.Controls)
			{
				int val = control.Left - _shift;
				if (!(control is BSPGraph) && !(control is BaseECGChart) && !(control is PictureBox))
				{
					val = ((!(control.Parent is GroupBox)) ? Math.Max(val, 20) : Math.Max(val, 5));
				}
				else
				{
					val = Math.Max(val, 10);
					int num = val + control.Width;
					if (_maxWidth < num)
					{
						_maxWidth = num;
					}
				}
				Point ptOffset2 = new Point(val, control.Top);
				ptOffset2.Offset(ptOffset.X, ptOffset.Y);
				if (control is GroupBox)
				{
					DrawGroupBox((GroupBox)control, ptOffset2, g);
				}
				else if (control is Button)
				{
					DrawButton((Button)control, ptOffset2, g);
				}
				else if (control is TextBox)
				{
					DrawTextBox((TextBox)control, ptOffset2, g);
				}
				else if (control is CheckBox)
				{
					DrawCheckBox((CheckBox)control, ptOffset2, g);
				}
				else if (control is RestHQGraph)
				{
					DrawRestHQGraphControl((RestHQGraph)control, ptOffset2, g);
				}
				else if (control is BSPVerticalLabel)
				{
					DrawVerticalLabel((BSPVerticalLabel)control, ptOffset2, g);
				}
				else if (control is Label)
				{
					Label label = (Label)control;
					if (label.Name.Equals("bspLabelHQSummary") || label.Name.Equals("labelSummaryDesc"))
					{
						continue;
					}
					DrawLabel((Label)control, ptOffset2, g);
				}
				else if (control is ComboBox)
				{
					DrawComboBox((ComboBox)control, ptOffset2, g);
				}
				else if (control is RadioButton)
				{
					DrawRadioButton((RadioButton)control, ptOffset2, g);
				}
				else if (control is BSPDataGridView)
				{
					DrawDataGrid((BSPDataGridView)control, ptOffset2, g);
				}
				else
				{
					if (control is RestHQGraph)
					{
						DrawRestHQGraphControl((RestHQGraph)control, ptOffset2, g);
						continue;
					}
					if (control is HRGraph || control is GraphAxisX)
					{
						continue;
					}
					if (control is BSPGraph)
					{
						DrawChartFX((BSPGraph)control, ptOffset2, g);
						continue;
					}
					if (control is BaseChart)
					{
						DrawBSPChart((BaseChart)control, ptOffset2, g);
						continue;
					}
					if (!(control is PictureBox))
					{
						break;
					}
					DrawImage(((PictureBox)control).Image, ptOffset2, g);
				}
				DrawControl(control, ptOffset2, g);
			}
		}

		private static void DrawImage(Image image, Graphics g, Rectangle rec)
		{
			g.DrawImage(image, rec);
		}

		private static void DrawDataGrid(BSPDataGridView dg, Point p, Graphics g)
		{
			dg.Paint(g, p);
		}

		private void DrawChartFX(BSPGraph c, Point p, Graphics g)
		{
			Rectangle rChart = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.Paint(g, rChart);
		}

		private void DrawBSPChart(BaseChart c, Point p, Graphics g)
		{
			Rectangle rectangle = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.RedrawChart(g, rectangle);
		}

		private static void DrawHRAxis(GraphAxisX axis, Point p, Graphics g)
		{
			new Rectangle(p.X, p.Y, axis.Width, axis.Height);
			axis.Paint(g, p);
		}

		private static void DrawGroupBox(GroupBox rdo, Point p, Graphics g)
		{
			Rectangle rectangle = new Rectangle(p.X, p.Y, rdo.Width, rdo.Height);
			if (rdo.ForeColor != Color.Transparent)
			{
				ControlPaint.DrawFocusRectangle(g, rectangle, rdo.ForeColor, rdo.BackColor);
			}
		}

		private static void DrawButton(Button rdo, Point p, Graphics g)
		{
			Rectangle rectangle = new Rectangle(p.X, p.Y, rdo.Width, rdo.Height);
			ControlPaint.DrawButton(g, p.X, p.Y + rdo.Height / 2 - rectangle.Height / 2, rectangle.Width, rectangle.Height, ButtonState.Normal);
			g.DrawString(rdo.Text, rdo.Font, new SolidBrush(rdo.ForeColor), (float)(p.X + rdo.Width / 2) - g.MeasureString(rdo.Text, rdo.Font).Width / 2f, (float)(p.Y + rdo.Height / 2) - g.MeasureString(rdo.Text, rdo.Font).Height / 2f);
		}

		private static void DrawTextBox(TextBox tb, Point p, Graphics g)
		{
			Rectangle rectangle = new Rectangle(p.X, p.Y, tb.Width, tb.Height);
			ControlPaint.DrawFocusRectangle(g, rectangle, tb.ForeColor, tb.BackColor);
			g.DrawString(tb.Text, tb.Font, new SolidBrush(tb.ForeColor), p.X + 1, p.Y + 1);
		}

		private static void DrawCheckBox(CheckBox rdo, Point p, Graphics g)
		{
			ButtonState state = ButtonState.Normal;
			if (rdo.Checked)
			{
				state = ButtonState.Checked;
			}
			ControlPaint.DrawCheckBox(g, p.X, p.Y, rdo.Width, rdo.Height, state);
			DrawLabel(new Label
			{
				Text = rdo.Text
			}, new Point(p.X + rdo.Width, p.Y), g);
		}

		private static void DrawImage(Image image, Point p, Graphics g)
		{
			Rectangle rect = new Rectangle(p, new Size(image.Width, image.Height));
			g.DrawImage(image, rect);
		}

		private static void DrawVerticalLabel(BSPVerticalLabel lbl, Point p, Graphics g)
		{
			lbl.Paint(p, g);
		}

		private static void DrawLabel(Label lbl, Point p, Graphics g)
		{
			SizeF sizeF = g.MeasureString(lbl.Text, lbl.Font);
			RectangleF layoutRectangle = new RectangleF(new PointF(p.X, p.Y), new SizeF(sizeF.Width + 20f, sizeF.Height + 20f));
			StringFormat format = new StringFormat
			{
				Trimming = StringTrimming.None
			};
			g.DrawString(lbl.Text, lbl.Font, new SolidBrush(lbl.ForeColor), layoutRectangle, format);
		}

		private void DrawComboBox(ComboBox rdo, Point p, Graphics g)
		{
		}

		private void DrawRadioButton(RadioButton rdo, Point p, Graphics g)
		{
			Rectangle rectangle = new Rectangle(p.X, p.Y, 12, 12);
			ControlPaint.DrawRadioButton(g, p.X, p.Y + rdo.Height / 2 - rectangle.Height / 2, rectangle.Width, rectangle.Height, rdo.Checked ? ButtonState.Checked : ButtonState.Normal);
			g.DrawString(rdo.Text, rdo.Font, new SolidBrush(rdo.ForeColor), rectangle.Right + 1, (float)(p.Y + rdo.Height / 2) - g.MeasureString(rdo.Text, rdo.Font).Height / 2f);
		}

		static PrintForm()
		{
			PAGE_FONT = new Font("Microsoft Sans Serif", 7.25f);
			_log = LogManager.GetLogger(typeof(PrintForm));
			LETTER_SHIFT = 20;
		}
	}
}
