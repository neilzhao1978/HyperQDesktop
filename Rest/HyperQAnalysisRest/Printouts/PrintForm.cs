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
		private ContinuationPrintDocument _continuation;
		private int _formPageCount;
		private int _formPageIndex;
		private bool _reportPagesDone;

		// True: the chained report (table) pages print before the form (waveform) page(s). Set by
		// the print plugin from PRINT_PAGE_ORDER in bsp.properties before Execute; default false.
		public bool ReportPagesFirst { get; set; }

		// The printer for a print job (not a PDF): the one chosen in the print plugin's printer
		// box, set before Execute. Empty, or not installed, means the Windows default printer.
		public string PrinterName { get; set; }

		// Windows' built-in PDF printer: 保存PDF takes its page size (A4); nothing is sent to it.
		public static readonly string PDF_PRINTER_NAME = "Microsoft Print to PDF";

		private Exception _lastPrintError;

		public PrintForm(BasePrintForm frm, bool landscape, int pageNo, int totalPages, PrintController controller)
		{
			_frm = frm;
			_landscape = landscape;
			_pageNo = pageNo;
			_totalPages = totalPages;
			_controller = controller;
		}

		// The page's exam-info labels (hospital, department, visit numbers) were filled when the
		// page was built, before the print plugin had its values; the plugin publishes them to
		// TestManager and calls this right before Execute.
		public void RefreshExamInfo()
		{
			HeaderForm headerForm = _frm as HeaderForm;
			if (headerForm != null)
			{
				headerForm.RefreshExamInfo();
			}
		}

		public void Execute()
		{
			Execute(null);
		}

		public void Execute(ContinuationPrintDocument continuation)
		{
			Execute(continuation, null);
		}

		// Same single print job as Execute(continuation) - the form page(s) followed by the
		// chained report pages - but when pdfOutputPath is given nothing is printed: the pages
		// are recorded in memory (PreviewPrintController) and written straight into that PDF
		// (PdfPageWriter), so the file exists when this returns. The page size comes from
		// "Microsoft Print to PDF" when it is installed, else from the default printer.
		// Returns false when the job failed (details in the log).
		public bool Execute(ContinuationPrintDocument continuation, string pdfOutputPath)
		{
			_continuation = continuation;
			_lastPrintError = null;
			if (_frm != null && _frm.Initialized)
			{
                TestManager instance = TestManager.GetInstance();
                // The short id, as the patient panel shows it - and unlike Id.Split('.')[1] it also
                // survives an id that is not Edan's four-part string.
                string documentName = instance.PatientInfo.FirstName + "_" + instance.ShortPatientId;
                PrintDocument printDocument = new PrintDocument();
				bool savePdf = !string.IsNullOrEmpty(pdfOutputPath);
				if (savePdf && !UsePdfPageSettings(printDocument))
				{
					return false;
				}
				if (!savePdf && !string.IsNullOrEmpty(PrinterName))
				{
					printDocument.PrinterSettings.PrinterName = PrinterName;
					if (!printDocument.PrinterSettings.IsValid)
					{
						_log.Warn($"Printer '{PrinterName}' is not available; printing to the Windows default printer");
						printDocument.PrinterSettings = new PrinterSettings();
					}
				}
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
				_formPageCount = (int)Math.Ceiling((double)_frm.Width / (double)_paperWidth) * (int)Math.Ceiling((double)_frm.Height / (double)_paperHeight);
				_log.Info($"Printing document '{documentName}' to '{printDocument.PrinterSettings.PrinterName}'" + ((_continuation != null) ? (ReportPagesFirst ? " with chained report pages first" : " with chained report pages") : "") + (string.IsNullOrEmpty(pdfOutputPath) ? "" : $", PDF file '{pdfOutputPath}'"));
                printDocument.DocumentName = documentName;
                printDocument.BeginPrint += PrintDocument_BeginPrint;
				printDocument.QueryPageSettings += PrintDocument_QueryPageSettings;
				printDocument.PrintPage += PrintDocument_PrintPage;
				if (savePdf)
				{
					return SavePdf(printDocument, pdfOutputPath);
				}
				ThreadPoolPrintCallback(printDocument);
				return _lastPrintError == null;
			}
			return false;
		}

		// Page settings for 保存PDF: those of "Microsoft Print to PDF" (A4, as before), else of
		// the Windows default printer. The job is never sent to either.
		private static bool UsePdfPageSettings(PrintDocument printDocument)
		{
			printDocument.PrinterSettings.PrinterName = PDF_PRINTER_NAME;
			if (printDocument.PrinterSettings.IsValid)
			{
				return true;
			}
			printDocument.PrinterSettings = new PrinterSettings();
			if (printDocument.PrinterSettings.IsValid)
			{
				_log.Info($"Printer '{PDF_PRINTER_NAME}' is not installed; 保存PDF takes the page size of '{printDocument.PrinterSettings.PrinterName}'");
				return true;
			}
			_log.Error("Cannot save PDF: no printer is installed to take the page size from");
			return false;
		}

		// True when 保存PDF can run: a printer to take the page size from exists.
		public static bool CanSavePdf()
		{
			return UsePdfPageSettings(new PrintDocument());
		}

		// Runs the job into memory and writes the recorded pages as the PDF.
		private bool SavePdf(PrintDocument printDocument, string pdfOutputPath)
		{
			try
			{
				DateTime started = DateTime.Now;
				PreviewPrintController preview = new PreviewPrintController
				{
					UseAntiAlias = true
				};
				printDocument.PrintController = preview;
				printDocument.Print();
				PreviewPageInfo[] pages = preview.GetPreviewPageInfo();
				try
				{
					PdfPageWriter.Write(pages, pdfOutputPath);
				}
				finally
				{
					foreach (PreviewPageInfo page in pages)
					{
						page.Image.Dispose();
					}
				}
				_log.Info($"PDF written directly: '{pdfOutputPath}', {pages.Length} page(s), {(DateTime.Now - started).TotalSeconds:0.00} s");
				return true;
			}
			catch (Exception ex)
			{
				_lastPrintError = ex;
				_log.Error($"Saving PDF '{pdfOutputPath}' failed", ex);
				return false;
			}
		}

		private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
		{
			_iCurrentPageIndex = 0;
			_formPageIndex = 0;
			_reportPagesDone = false;
			if (_continuation != null)
			{
				_continuation.RaiseBeginPrint(e);
			}
		}

		// Whether the next page is one of the chained report pages.
		private bool IsReportPage()
		{
			if (_continuation == null)
			{
				return false;
			}
			return ReportPagesFirst ? !_reportPagesDone : _formPageIndex >= _formPageCount;
		}

		public void ThreadPoolPrintCallback(object printDocObj)
		{
			PrintDocument printDocument = (PrintDocument)printDocObj;
			try
			{
				printDocument.PrintController = _controller;
				printDocument.Print();
			}
			catch (Exception ex)
			{
				_lastPrintError = ex;
				_log.Error(ex);
			}
		}

		private void PrintDocument_QueryPageSettings(object sender, QueryPageSettingsEventArgs e)
		{
			if (IsReportPage())
			{
				_continuation.RaiseQueryPageSettings(e);
			}
		}

		private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
		{
			if (IsReportPage())
			{
				_continuation.RaisePrintPage(e);
				_iCurrentPageIndex++;
				if (ReportPagesFirst && !e.HasMorePages)
				{
					// Report done; the form page(s) follow.
					_reportPagesDone = true;
					e.HasMorePages = true;
				}
				return;
			}
			Rectangle pageRect = new Rectangle(e.PageBounds.Location, e.PageBounds.Size);
			Point[] pageOffsets = GeneratePrintingOffsets(pageRect);
			_formPageCount = pageOffsets.Length;
			e.Graphics.SetClip(pageRect);
			Point ptOffset = new Point(-pageOffsets[_formPageIndex].X, -pageOffsets[_formPageIndex].Y);
			ptOffset.Offset(pageRect.X, pageRect.Y);
			DrawForm(e.Graphics, ptOffset);
			e.HasMorePages = _formPageIndex < pageOffsets.Length - 1 || (_continuation != null && !ReportPagesFirst);
			_formPageIndex++;
			_iCurrentPageIndex++;
		}

		private Point[] GeneratePrintingOffsets(Rectangle rMargins)
		{
			int columns = (int)Math.Ceiling((double)_frm.Width / (double)rMargins.Width);
			int rows = (int)Math.Ceiling((double)_frm.Height / (double)rMargins.Height);
			Point[] offsets = new Point[columns * rows];
			for (int row = 0; row < rows; row++)
			{
				for (int col = 0; col < columns; col++)
				{
					offsets[row * columns + col] = new Point(col * rMargins.Width, row * rMargins.Height);
				}
			}
			return offsets;
		}

		private void DrawForm(Graphics g, Point ptOffset)
		{
			int textHeight = (int)g.MeasureString(_frm.Text, _frm.Font).Height;
			ptOffset.Offset(0, new Rectangle(ptOffset.X, ptOffset.Y, _frm.Width, textHeight + 2).Height);
			g.FillRectangle(new SolidBrush(_frm.BackColor), ptOffset.X, ptOffset.Y, _frm.Width, _frm.Height);
			DrawControl(_frm, ptOffset, g);
			if (_frm.SupportVerticalLogo() || _shift == 0)
			{
				_ = Resource.BSP_logo_full_vertical;
				int logoAreaX = Math.Max(_paperWidth - 72, _maxWidth - 4);
				Point logoLocation = new Point(logoAreaX, _paperHeight - 90);
				new Rectangle(logoLocation, new Size(22, 51));
				BSPVerticalLabel blankLabel = new BSPVerticalLabel();
				blankLabel.AutoSize = false;
				blankLabel.Size = new Size(14, 200);
				blankLabel.BackColor = Color.White;
				blankLabel.ForeColor = SystemColors.ControlText;
				blankLabel.Text = "";
				blankLabel.Visible = false;
				int blankLabelX = Math.Max(_paperWidth - 64, _maxWidth + 6);
				Point blankLabelPos = new Point(blankLabelX, _paperHeight - 294);
				blankLabel.Paint(blankLabelPos, g);
				BSPVerticalLabel versionLabel = new BSPVerticalLabel();
				versionLabel.AutoSize = false;
				versionLabel.Size = new Size(14, 200);
				versionLabel.BackColor = Color.White;
				versionLabel.ForeColor = SystemColors.ControlText;
				versionLabel.Text = "version: " + Texts.ProductVersion;
				int versionLabelX = Math.Max(_paperWidth - 64, _maxWidth + 6);
				Point versionLabelPos = new Point(versionLabelX, _paperHeight - 428);
				versionLabel.Paint(versionLabelPos, g);
			}
			else
			{
				Bitmap bSP_logo_horiz = Resource.BSP_logo_horiz;
				Point logoLocation = new Point(_paperWidth - 205, _paperHeight - 55);
				Rectangle logoRect = new Rectangle(logoLocation, new Size(51, 22));
				DrawImage(bSP_logo_horiz, g, logoRect);
				Label urlLabel = new Label
				{
					AutoSize = true,
					BackColor = Color.White,
					ForeColor = SystemColors.ControlText,
					Text = "www.bspmedical.com"
				};
				Point urlLabelPos = new Point(_paperWidth - 155, _paperHeight - 50);
				DrawLabel(urlLabel, urlLabelPos, g);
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
				int left = control.Left - _shift;
				if (!(control is BSPGraph) && !(control is BaseECGChart) && !(control is PictureBox))
				{
					left = ((!(control.Parent is GroupBox)) ? Math.Max(left, 20) : Math.Max(left, 5));
				}
				else
				{
					left = Math.Max(left, 10);
					int rightEdge = left + control.Width;
					if (_maxWidth < rightEdge)
					{
						_maxWidth = rightEdge;
					}
				}
				Point ptOffset2 = new Point(left, control.Top);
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
			Rectangle bounds = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.RedrawChart(g, bounds);
		}

		private static void DrawHRAxis(GraphAxisX axis, Point p, Graphics g)
		{
			new Rectangle(p.X, p.Y, axis.Width, axis.Height);
			axis.Paint(g, p);
		}

		private static void DrawGroupBox(GroupBox rdo, Point p, Graphics g)
		{
			Rectangle bounds = new Rectangle(p.X, p.Y, rdo.Width, rdo.Height);
			if (rdo.ForeColor != Color.Transparent)
			{
				ControlPaint.DrawFocusRectangle(g, bounds, rdo.ForeColor, rdo.BackColor);
			}
		}

		private static void DrawButton(Button rdo, Point p, Graphics g)
		{
			Rectangle bounds = new Rectangle(p.X, p.Y, rdo.Width, rdo.Height);
			ControlPaint.DrawButton(g, p.X, p.Y + rdo.Height / 2 - bounds.Height / 2, bounds.Width, bounds.Height, ButtonState.Normal);
			g.DrawString(rdo.Text, rdo.Font, new SolidBrush(rdo.ForeColor), (float)(p.X + rdo.Width / 2) - g.MeasureString(rdo.Text, rdo.Font).Width / 2f, (float)(p.Y + rdo.Height / 2) - g.MeasureString(rdo.Text, rdo.Font).Height / 2f);
		}

		private static void DrawTextBox(TextBox tb, Point p, Graphics g)
		{
			Rectangle bounds = new Rectangle(p.X, p.Y, tb.Width, tb.Height);
			ControlPaint.DrawFocusRectangle(g, bounds, tb.ForeColor, tb.BackColor);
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
			Rectangle destRect = new Rectangle(p, new Size(image.Width, image.Height));
			g.DrawImage(image, destRect);
		}

		private static void DrawVerticalLabel(BSPVerticalLabel lbl, Point p, Graphics g)
		{
			lbl.Paint(p, g);
		}

		private static void DrawLabel(Label lbl, Point p, Graphics g)
		{
			SizeF textSize = g.MeasureString(lbl.Text, lbl.Font);
			RectangleF layoutRectangle = new RectangleF(new PointF(p.X, p.Y), new SizeF(textSize.Width + 20f, textSize.Height + 20f));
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
			Rectangle bounds = new Rectangle(p.X, p.Y, 12, 12);
			ControlPaint.DrawRadioButton(g, p.X, p.Y + rdo.Height / 2 - bounds.Height / 2, bounds.Width, bounds.Height, rdo.Checked ? ButtonState.Checked : ButtonState.Normal);
			g.DrawString(rdo.Text, rdo.Font, new SolidBrush(rdo.ForeColor), bounds.Right + 1, (float)(p.Y + rdo.Height / 2) - g.MeasureString(rdo.Text, rdo.Font).Height / 2f);
		}

		static PrintForm()
		{
			PAGE_FONT = new Font("Microsoft Sans Serif", 7.25f);
			_log = LogManager.GetLogger(typeof(PrintForm));
			LETTER_SHIFT = 20;
		}
	}

	// A PrintDocument whose page events can be raised by another document's print
	// loop. PrintForm.Execute(ContinuationPrintDocument) forwards its own
	// BeginPrint/QueryPageSettings/PrintPage calls here once the form pages are
	// done, so the continuation's pages are spooled inside the SAME print job and
	// a PDF printer produces a single file. The continuation controls
	// e.HasMorePages for its own pages.
	public class ContinuationPrintDocument : PrintDocument
	{
		public void RaiseBeginPrint(PrintEventArgs e)
		{
			OnBeginPrint(e);
		}

		public void RaiseQueryPageSettings(QueryPageSettingsEventArgs e)
		{
			OnQueryPageSettings(e);
		}

		public void RaisePrintPage(PrintPageEventArgs e)
		{
			OnPrintPage(e);
		}
	}
}
