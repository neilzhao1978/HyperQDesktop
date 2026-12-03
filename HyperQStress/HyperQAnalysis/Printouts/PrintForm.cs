using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using GUIUtils;
using GUIUtils.BSPChart;
using HyperQAnalysis.Resources;
using log4net;

namespace HyperQAnalysis.Printouts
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
		private ContinuationPrintDocument _continuation;
		private int _formPageCount;
		private int _formPageIndex;
		private bool _reportPagesDone;
		private const int SEGMENT_DURATION_IN_SEC = 10;

		// True: the chained report (table) pages print before the form (waveform) page. Set by
		// the print plugin from PRINT_PAGE_ORDER in bsp.properties before Execute; default false.
		public bool ReportPagesFirst { get; set; }

		// The printer for a print job (not a PDF): the one chosen in the print plugin's printer
		// box, set before Execute. Empty, or not installed, means the Windows default printer.
		public string PrinterName { get; set; }
		private const int NUMBER_OF_LEADS = 12;
		private const int TEMPLATE_LENGTH = 500;

		public static string SendToPdfFilename { get; set; }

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

		// The page's exam-info labels (hospital, department, visit numbers, 运动方案) were filled
		// when the page was built, before the print plugin had its values; the plugin publishes
		// them to TestManager and calls this right before Execute.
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
				// The short id, the one the page header prints - and unlike Id.Split('.')[1] it also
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
				_formPageCount = 1;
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

		private void PrintDocument_QueryPageSettings(object sender, QueryPageSettingsEventArgs e)
		{
			if (IsReportPage())
			{
				_continuation.RaiseQueryPageSettings(e);
			}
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
				_lastPrintError = message;
				_log.Error(message);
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
					// Report done; the form page follows.
					_reportPagesDone = true;
					e.HasMorePages = true;
				}
				return;
			}
			Rectangle rectangle = new Rectangle(e.PageBounds.Location, e.PageBounds.Size);
			Point[] printOffsets = GeneratePrintingOffsets(rectangle);
			e.Graphics.SetClip(rectangle);
			Point ptOffset = new Point(-printOffsets[0].X, -printOffsets[0].Y);
			ptOffset.Offset(rectangle.X, rectangle.Y);
			bool reportFollows = _continuation != null && !ReportPagesFirst;
			switch (_formPageIndex)
			{
			default:
				e.HasMorePages = reportFollows;
				break;
			case 1:
				DrawForm_page2(e.Graphics, ptOffset);
				e.HasMorePages = reportFollows;
				break;
			case 0:
				DrawForm_page1(e.Graphics, ptOffset);
				e.HasMorePages = reportFollows;
				break;
			}
			_formPageIndex++;
			_iCurrentPageIndex++;
		}

		private Point[] GeneratePrintingOffsets(Rectangle rMargins)
		{
			int columnCount = (int)Math.Ceiling((double)_frm.Width / (double)rMargins.Width);
			int rowCount = (int)Math.Ceiling((double)_frm.Height / (double)rMargins.Height);
			Point[] offsets = new Point[columnCount * rowCount];
			for (int i = 0; i < rowCount; i++)
			{
				for (int j = 0; j < columnCount; j++)
				{
					offsets[i * columnCount + j] = new Point(j * rMargins.Width, i * rMargins.Height);
				}
			}
			return offsets;
		}

		private void DrawForm_page1(Graphics g, Point ptOffset)
		{
			int titleHeight = (int)g.MeasureString(_frm.Text, _frm.Font).Height;
			ptOffset.Offset(0, new Rectangle(ptOffset.X, ptOffset.Y, _frm.Width, titleHeight + 2).Height);
			g.FillRectangle(new SolidBrush(_frm.BackColor), ptOffset.X, ptOffset.Y, _frm.Width, _frm.Height);
			DrawControl(_frm, ptOffset, g);
			if (_frm.SupportVerticalLogo() || _shift == 0)
			{
				new Rectangle(new Point(Math.Max(_paperWidth - 72, _maxWidth - 4), _paperHeight - 90), new Size(22, 51));
				BSPVerticalLabel bSPVerticalLabel = new BSPVerticalLabel();
				bSPVerticalLabel.AutoSize = false;
				bSPVerticalLabel.Size = new Size(14, 200);
				bSPVerticalLabel.BackColor = Color.White;
				bSPVerticalLabel.ForeColor = SystemColors.ControlText;
				bSPVerticalLabel.Text = "version 2.2.1";
				int x = Math.Max(_paperWidth - 64, _maxWidth + 6);
				Point p = new Point(x, _paperHeight - 294);
				bSPVerticalLabel.Paint(p, g);
				BSPVerticalLabel bSPVerticalLabel2 = new BSPVerticalLabel();
				bSPVerticalLabel2.AutoSize = false;
				bSPVerticalLabel2.Size = new Size(14, 200);
				bSPVerticalLabel2.BackColor = Color.White;
				bSPVerticalLabel2.ForeColor = SystemColors.ControlText;
				int x2 = Math.Max(_paperWidth - 64, _maxWidth + 6);
				Point p2 = new Point(x2, _paperHeight - 428);
				bSPVerticalLabel2.Paint(p2, g);
			}
			else
			{
				Bitmap bSP_logo_horiz = Resource.BSP_logo_horiz;
				Point location = new Point(_paperWidth - 205, _paperHeight - 55);
				Rectangle rec = new Rectangle(location, new Size(51, 22));
				DrawImage(bSP_logo_horiz, g, rec);
				Label lbl = new Label
				{
					AutoSize = true,
					BackColor = Color.White,
					ForeColor = SystemColors.ControlText,
					Text = "version 2.2.2"
				};
				Point p3 = new Point(_paperWidth - 155, _paperHeight - 50);
				DrawLabel(lbl, p3, g);
			}
		}

		private void DrawForm_page2(Graphics g, Point ptOffset)
		{
		}

		private void draw_excercise_ecg_graphs(ref Graphics g, int x, int y, int graphwidth, int graphheight)
		{
			float[] preExerciseEcg = DataManager.GetInstance().ExerciseECG.GetExerciseEcgObj().preExerciseEcg;
			float[] intraExerciseEcg = DataManager.GetInstance().ExerciseECG.GetExerciseEcgObj().intraExerciseEcg;
			float[] postExerciseEcg = DataManager.GetInstance().ExerciseECG.GetExerciseEcgObj().postExerciseEcg;
			int graphX = x + 175;
			int graph2Y = y + (graphheight + 35);
			int graph3Y = y + (graphheight + 35) * 2;
			Pen pen = new Pen(new SolidBrush(Color.Black));
			g.DrawRectangle(pen, graphX, y, graphwidth, graphheight);
			g.DrawRectangle(pen, graphX, graph2Y, graphwidth, graphheight);
			g.DrawRectangle(pen, graphX, graph3Y, graphwidth, graphheight);
			int xDivisions = 5;
			_ = (double)TestManager.GetInstance().TestDuration / (double)xDivisions;
			string label = "";
			Font font = new Font(FontFamily.GenericSansSerif, 6f, FontStyle.Regular);
			SizeF sizeF = default(SizeF);
			int xTickValue = 0;
			for (int i = 0; i <= graphwidth; i += graphwidth / xDivisions)
			{
				g.DrawLine(pen, graphX + i, y + graphheight, graphX + i, y + graphheight - 3);
				g.DrawLine(pen, graphX + i, graph2Y + graphheight, graphX + i, graph2Y + graphheight - 3);
				g.DrawLine(pen, graphX + i, graph3Y + graphheight, graphX + i, graph3Y + graphheight - 3);
				label = xTickValue.ToString();
				sizeF = g.MeasureString(label, font);
				g.DrawString(label, font, new SolidBrush(Color.Black), (float)(graphX + i) - sizeF.Width / 2f, y + graphheight + 3);
				g.DrawString(label, font, new SolidBrush(Color.Black), (float)(graphX + i) - sizeF.Width / 2f, graph2Y + graphheight + 3);
				g.DrawString(label, font, new SolidBrush(Color.Black), (float)(graphX + i) - sizeF.Width / 2f, graph3Y + graphheight + 3);
				xTickValue += 500 / xDivisions;
			}
			label = "(ms)";
			sizeF = g.MeasureString(label, font);
			g.DrawString(label, font, new SolidBrush(Color.Black), (float)(graphX + graphwidth / 2) - sizeF.Width / 2f, y + graphheight + 15);
			g.DrawString(label, font, new SolidBrush(Color.Black), (float)(graphX + graphwidth / 2) - sizeF.Width / 2f, graph2Y + graphheight + 15);
			g.DrawString(label, font, new SolidBrush(Color.Black), (float)(graphX + graphwidth / 2) - sizeF.Width / 2f, graph3Y + graphheight + 15);
			double preRange = preExerciseEcg.Max() - preExerciseEcg.Min();
			double intraRange = intraExerciseEcg.Max() - intraExerciseEcg.Min();
			double postRange = postExerciseEcg.Max() - postExerciseEcg.Min();
			int verticalMargin = 10;
			double preScale = preRange / (double)(graphheight - verticalMargin * 2);
			double intraScale = intraRange / (double)(graphheight - verticalMargin * 2);
			double postScale = postRange / (double)(graphheight - verticalMargin * 2);
			int preY = 0;
			int intraY = 0;
			int postY = 0;
			int prevPreY = 0;
			int prevIntraY = 0;
			int prevPostY = 0;
			double preValue = 0.0;
			double intraValue = 0.0;
			double postValue = 0.0;
			double preMin = preExerciseEcg.Min();
			double intraMin = intraExerciseEcg.Min();
			double postMin = postExerciseEcg.Min();
			int currentX = graphX;
			for (int j = 0; j < 499; j += 2)
			{
				preValue = (double)(preExerciseEcg[j] + preExerciseEcg[j + 1]) / 2.0;
				intraValue = (double)(intraExerciseEcg[j] + intraExerciseEcg[j + 1]) / 2.0;
				postValue = (double)(postExerciseEcg[j] + postExerciseEcg[j + 1]) / 2.0;
				preY = y + graphheight - (int)((preValue - preMin) / preScale);
				intraY = graph2Y + graphheight - (int)((intraValue - intraMin) / intraScale);
				postY = graph3Y + graphheight - (int)((postValue - postMin) / postScale);
				if (j > 0)
				{
					g.DrawLine(pen, currentX - 1, prevPreY - verticalMargin, currentX, preY - verticalMargin);
					g.DrawLine(pen, currentX - 1, prevIntraY - verticalMargin, currentX, intraY - verticalMargin);
					g.DrawLine(pen, currentX - 1, prevPostY - verticalMargin, currentX, postY - verticalMargin);
				}
				prevPreY = preY;
				prevIntraY = intraY;
				prevPostY = postY;
				currentX++;
			}
			int yDivisions = 5;
			double preStep = preRange / (double)yDivisions;
			double intraStep = intraRange / (double)yDivisions;
			double postStep = postRange / (double)yDivisions;
			int rowStep = (graphheight - verticalMargin * 2) / yDivisions;
			pen = new Pen(new SolidBrush(Color.DarkGray));
			int yTickIndex = 0;
			for (int k = 0; k <= graphheight - verticalMargin * 2; k += rowStep)
			{
				g.DrawLine(pen, graphX, y + graphheight - verticalMargin - k, graphX + graphwidth, y + graphheight - verticalMargin - k);
				g.DrawLine(pen, graphX, graph2Y + graphheight - verticalMargin - k, graphX + graphwidth, graph2Y + graphheight - verticalMargin - k);
				g.DrawLine(pen, graphX, graph3Y + graphheight - verticalMargin - k, graphX + graphwidth, graph3Y + graphheight - verticalMargin - k);
				label = Math.Round(preMin + (double)yTickIndex * preStep, 1).ToString();
				sizeF = g.MeasureString(label, font);
				g.DrawString(label, font, new SolidBrush(Color.Black), (float)graphX - (sizeF.Width + 2f), (float)(y + graphheight - verticalMargin - k) - sizeF.Height / 2f);
				label = Math.Round(intraMin + (double)yTickIndex * intraStep, 1).ToString();
				sizeF = g.MeasureString(label, font);
				g.DrawString(label, font, new SolidBrush(Color.Black), (float)graphX - (sizeF.Width + 2f), (float)(graph2Y + graphheight - verticalMargin - k) - sizeF.Height / 2f);
				label = Math.Round((postMin + (double)yTickIndex * postStep) / 1000.0, 1).ToString();
				sizeF = g.MeasureString(label, font);
				g.DrawString(label, font, new SolidBrush(Color.Black), (float)graphX - (sizeF.Width + 2f), (float)(graph3Y + graphheight - verticalMargin - k) - sizeF.Height / 2f);
				yTickIndex++;
			}
			label = "(mV)";
			sizeF = g.MeasureString(label, font);
			g.DrawString(label, font, new SolidBrush(Color.Black), graphX - 45, (float)(y + graphheight / 2) - sizeF.Height / 2f);
			g.DrawString(label, font, new SolidBrush(Color.Black), graphX - 45, (float)(graph2Y + graphheight / 2) - sizeF.Height / 2f);
			g.DrawString(label, font, new SolidBrush(Color.Black), graphX - 45, (float)(graph3Y + graphheight / 2) - sizeF.Height / 2f);
		}

		private void calculate_voltages(ref float[] initialvoltage, ref float[] averagevoltage, ref float totalaveragevoltage)
		{
			int startStress = TestManager.GetInstance().StartStress;
			int startRecovery = TestManager.GetInstance().StartRecovery;
			int preStressCount = (int)Math.Max(0.0, Math.Round(1.0 * (double)startStress / 10.0));
			Math.Max(0.0, Math.Round(1.0 * (double)startRecovery / 10.0));
			float[] leadSums = new float[12];
			for (int i = 0; i < 12; i++)
			{
				int validSampleCount = 0;
				for (int j = 0; j < preStressCount; j++)
				{
					if (!double.IsNaN(DataManager.GetInstance().HQHandler.GetRMSData(i)[j]))
					{
						leadSums[i] += DataManager.GetInstance().HQHandler.GetRMSData(i)[j];
						validSampleCount++;
					}
				}
				if (validSampleCount == 0)
				{
					initialvoltage[i] = 0f;
				}
				else
				{
					initialvoltage[i] = (float)(1.0 * (double)leadSums[i] / (double)validSampleCount);
				}
			}
			for (int k = 0; k < 12; k++)
			{
				leadSums[k] = 0f;
			}
			float voltageSum = 0f;
			for (int l = 0; l < 12; l++)
			{
				int totalValidCount = 0;
				for (int m = 0; m < DataManager.GetInstance().HQHandler.GetRMSData(0).Length; m++)
				{
					if (!double.IsNaN(DataManager.GetInstance().HQHandler.GetRMSData(l)[m]))
					{
						leadSums[l] += DataManager.GetInstance().HQHandler.GetRMSData(l)[m];
						totalValidCount++;
					}
				}
				if (totalValidCount == 0)
				{
					averagevoltage[l] = 0f;
				}
				else
				{
					averagevoltage[l] = (float)(1.0 * (double)leadSums[l] / (double)totalValidCount);
				}
			}
			for (int n = 0; n < 12; n++)
			{
				voltageSum += averagevoltage[n];
			}
			totalaveragevoltage = (float)(1.0 * (double)voltageSum / 12.0);
		}

		private float get_post_peak_heart_rate()
		{
			float defaultRate = 0f;
			int startRecovery = TestManager.GetInstance().StartRecovery;
			int recoveryStartIndex = (int)Math.Max(0.0, Math.Round(1.0 * (double)startRecovery / 10.0));
			int hrDataLength = DataManager.GetInstance().HRHandler.GetHRData().Length;
			float[] hRData = DataManager.GetInstance().HRHandler.GetHRData();
			int validCount = 0;
			float hrSum = 0f;
			for (int i = recoveryStartIndex; i < hrDataLength; i++)
			{
				if (!double.IsNaN(hRData[i]) && hRData[i] > 0f)
				{
					hrSum += hRData[i];
					validCount++;
				}
			}
			if (validCount == 0)
			{
				return 0f;
			}
			return (float)(1.0 * (double)hrSum / (double)validCount);
		}

		private void DrawControl(Control ctl, Point ptOffset, Graphics g)
		{
			foreach (Control control in ctl.Controls)
			{
				int controlLeft = control.Left - _shift;
				if (!(control is BSPGraph) && !(control is BaseECGChart) && !(control is PictureBox))
				{
					controlLeft = ((!(control.Parent is GroupBox)) ? Math.Max(controlLeft, 20) : Math.Max(controlLeft, 5));
				}
				else
				{
					controlLeft = Math.Max(controlLeft, 10);
					int controlRight = controlLeft + control.Width;
					if (_maxWidth < controlRight)
					{
						_maxWidth = controlRight;
					}
				}
				Point controlPoint = new Point(controlLeft, control.Top);
				controlPoint.Offset(ptOffset.X, ptOffset.Y);
				if (control is GroupBox)
				{
					DrawGroupBox((GroupBox)control, controlPoint, g);
				}
				else if (control is Button)
				{
					DrawButton((Button)control, controlPoint, g);
				}
				else if (control is TextBox)
				{
					DrawTextBox((TextBox)control, controlPoint, g);
				}
				else if (control is CheckBox)
				{
					DrawCheckBox((CheckBox)control, controlPoint, g);
				}
				else if (control is BSPVerticalLabel)
				{
					DrawVerticalLabel((BSPVerticalLabel)control, controlPoint, g);
				}
				else if (control is Label)
				{
					DrawLabel((Label)control, controlPoint, g);
				}
				else if (control is ComboBox)
				{
					DrawComboBox((ComboBox)control, controlPoint, g);
				}
				else if (control is RadioButton)
				{
					DrawRadioButton((RadioButton)control, controlPoint, g);
				}
				else if (control is BSPDataGridView)
				{
					DrawDataGrid((BSPDataGridView)control, controlPoint, g);
				}
				else
				{
					if (control is STGraphControl)
					{
						DrawSTGraphControl((STGraphControl)control, controlPoint, g);
						continue;
					}
					if (control is HQGraphControl)
					{
						DrawHQGraphControl((HQGraphControl)control, controlPoint, g);
						continue;
					}
					if (control is HRGraph || control is GraphAxisX)
					{
						continue;
					}
					if (control is BSPGraph)
					{
						DrawChartFX((BSPGraph)(object)control, controlPoint, g);
						continue;
					}
					if (control is BaseChart)
					{
						DrawBSPChart((BaseChart)control, controlPoint, g);
						continue;
					}
					if (!(control is PictureBox))
					{
						break;
					}
					DrawImage(((PictureBox)control).Image, controlPoint, g);
				}
				DrawControl(control, controlPoint, g);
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

		private void DrawSTGraphControl(STGraphControl c, Point p, Graphics g)
		{
			STGraphControl sourceGraph = (STGraphControl)_frm.GetGraphControl(c);
			c.ResizeChart(228, 132);
			c.CopyChart(sourceGraph);
			Rectangle rChart = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.Paint(g, rChart);
		}

		private void DrawBaseTrendControl(BaseTrendControl c, Point p, Graphics g)
		{
			BaseTrendControl graphControl = _frm.GetGraphControl(c);
			c.CopyChart(graphControl);
			Rectangle rChart = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.Paint(g, rChart);
		}

		private void DrawHQGraphControl(HQGraphControl c, Point p, Graphics g)
		{
			HQGraphControl sourceGraph = (HQGraphControl)_frm.GetGraphControl(c);
			c.ResizeChart(228, 132);
			c.CopyChart(sourceGraph);
			Rectangle rChart = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.Paint(g, rChart);
		}

		private void DrawChartFX(BSPGraph c, Point p, Graphics g)
		{
			Rectangle rChart = new Rectangle(p.X, p.Y, ((Control)(object)c).Width, ((Control)(object)c).Height);
			c.Paint(g, rChart);
		}

		private void DrawBSPChart(BaseChart c, Point p, Graphics g)
		{
			Rectangle r = new Rectangle(p.X, p.Y, c.Width, c.Height);
			c.RedrawChart(g, r);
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
			new Rectangle(p.X, p.Y, lbl.Width, lbl.Height);
			g.DrawString(lbl.Text, lbl.Font, new SolidBrush(lbl.ForeColor), p.X, p.Y);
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
