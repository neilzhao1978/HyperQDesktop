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

		private const int SEGMENT_DURATION_IN_SEC = 10;

		private const int NUMBER_OF_LEADS = 12;

		private const int TEMPLATE_LENGTH = 500;

		public static string SendToPdfFilename { get; set; }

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
				TestManager instance = TestManager.GetInstance();
				string documentName = instance.PatientInfo.FirstName + "_" + instance.PatientInfo.Id.Split('.')[1];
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
				printDocument.DocumentName = documentName;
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
			Point ptOffset = new Point(-array[0].X, -array[0].Y);
			ptOffset.Offset(rectangle.X, rectangle.Y);
			switch (_iCurrentPageIndex)
			{
			default:
				e.HasMorePages = false;
				break;
			case 1:
				DrawForm_page2(e.Graphics, ptOffset);
				e.HasMorePages = false;
				break;
			case 0:
				DrawForm_page1(e.Graphics, ptOffset);
				e.HasMorePages = false;
				break;
			}
			_iCurrentPageIndex++;
		}

		private Point[] GeneratePrintingOffsets(Rectangle rMargins)
		{
			int num = (int)Math.Ceiling((double)_frm.Width / (double)rMargins.Width);
			int num2 = (int)Math.Ceiling((double)_frm.Height / (double)rMargins.Height);
			Point[] array = new Point[num * num2];
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					array[i * num + j] = new Point(j * rMargins.Width, i * rMargins.Height);
				}
			}
			return array;
		}

		private void DrawForm_page1(Graphics g, Point ptOffset)
		{
			int num = (int)g.MeasureString(_frm.Text, _frm.Font).Height;
			ptOffset.Offset(0, new Rectangle(ptOffset.X, ptOffset.Y, _frm.Width, num + 2).Height);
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
			int num = x + 175;
			int num2 = y + (graphheight + 35);
			int num3 = y + (graphheight + 35) * 2;
			Pen pen = new Pen(new SolidBrush(Color.Black));
			g.DrawRectangle(pen, num, y, graphwidth, graphheight);
			g.DrawRectangle(pen, num, num2, graphwidth, graphheight);
			g.DrawRectangle(pen, num, num3, graphwidth, graphheight);
			int num4 = 5;
			_ = (double)TestManager.GetInstance().TestDuration / (double)num4;
			string text = "";
			Font font = new Font(FontFamily.GenericSansSerif, 6f, FontStyle.Regular);
			SizeF sizeF = default(SizeF);
			int num5 = 0;
			for (int i = 0; i <= graphwidth; i += graphwidth / num4)
			{
				g.DrawLine(pen, num + i, y + graphheight, num + i, y + graphheight - 3);
				g.DrawLine(pen, num + i, num2 + graphheight, num + i, num2 + graphheight - 3);
				g.DrawLine(pen, num + i, num3 + graphheight, num + i, num3 + graphheight - 3);
				text = num5.ToString();
				sizeF = g.MeasureString(text, font);
				g.DrawString(text, font, new SolidBrush(Color.Black), (float)(num + i) - sizeF.Width / 2f, y + graphheight + 3);
				g.DrawString(text, font, new SolidBrush(Color.Black), (float)(num + i) - sizeF.Width / 2f, num2 + graphheight + 3);
				g.DrawString(text, font, new SolidBrush(Color.Black), (float)(num + i) - sizeF.Width / 2f, num3 + graphheight + 3);
				num5 += 500 / num4;
			}
			text = "(ms)";
			sizeF = g.MeasureString(text, font);
			g.DrawString(text, font, new SolidBrush(Color.Black), (float)(num + graphwidth / 2) - sizeF.Width / 2f, y + graphheight + 15);
			g.DrawString(text, font, new SolidBrush(Color.Black), (float)(num + graphwidth / 2) - sizeF.Width / 2f, num2 + graphheight + 15);
			g.DrawString(text, font, new SolidBrush(Color.Black), (float)(num + graphwidth / 2) - sizeF.Width / 2f, num3 + graphheight + 15);
			double num6 = preExerciseEcg.Max() - preExerciseEcg.Min();
			double num7 = intraExerciseEcg.Max() - intraExerciseEcg.Min();
			double num8 = postExerciseEcg.Max() - postExerciseEcg.Min();
			int num9 = 10;
			double num10 = num6 / (double)(graphheight - num9 * 2);
			double num11 = num7 / (double)(graphheight - num9 * 2);
			double num12 = num8 / (double)(graphheight - num9 * 2);
			int num13 = 0;
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			double num19 = 0.0;
			double num20 = 0.0;
			double num21 = 0.0;
			double num22 = preExerciseEcg.Min();
			double num23 = intraExerciseEcg.Min();
			double num24 = postExerciseEcg.Min();
			int num25 = num;
			for (int j = 0; j < 499; j += 2)
			{
				num19 = (double)(preExerciseEcg[j] + preExerciseEcg[j + 1]) / 2.0;
				num20 = (double)(intraExerciseEcg[j] + intraExerciseEcg[j + 1]) / 2.0;
				num21 = (double)(postExerciseEcg[j] + postExerciseEcg[j + 1]) / 2.0;
				num13 = y + graphheight - (int)((num19 - num22) / num10);
				num14 = num2 + graphheight - (int)((num20 - num23) / num11);
				num15 = num3 + graphheight - (int)((num21 - num24) / num12);
				if (j > 0)
				{
					g.DrawLine(pen, num25 - 1, num16 - num9, num25, num13 - num9);
					g.DrawLine(pen, num25 - 1, num17 - num9, num25, num14 - num9);
					g.DrawLine(pen, num25 - 1, num18 - num9, num25, num15 - num9);
				}
				num16 = num13;
				num17 = num14;
				num18 = num15;
				num25++;
			}
			int num26 = 5;
			double num27 = num6 / (double)num26;
			double num28 = num7 / (double)num26;
			double num29 = num8 / (double)num26;
			int num30 = (graphheight - num9 * 2) / num26;
			pen = new Pen(new SolidBrush(Color.DarkGray));
			int num31 = 0;
			for (int k = 0; k <= graphheight - num9 * 2; k += num30)
			{
				g.DrawLine(pen, num, y + graphheight - num9 - k, num + graphwidth, y + graphheight - num9 - k);
				g.DrawLine(pen, num, num2 + graphheight - num9 - k, num + graphwidth, num2 + graphheight - num9 - k);
				g.DrawLine(pen, num, num3 + graphheight - num9 - k, num + graphwidth, num3 + graphheight - num9 - k);
				text = Math.Round(num22 + (double)num31 * num27, 1).ToString();
				sizeF = g.MeasureString(text, font);
				g.DrawString(text, font, new SolidBrush(Color.Black), (float)num - (sizeF.Width + 2f), (float)(y + graphheight - num9 - k) - sizeF.Height / 2f);
				text = Math.Round(num23 + (double)num31 * num28, 1).ToString();
				sizeF = g.MeasureString(text, font);
				g.DrawString(text, font, new SolidBrush(Color.Black), (float)num - (sizeF.Width + 2f), (float)(num2 + graphheight - num9 - k) - sizeF.Height / 2f);
				text = Math.Round((num24 + (double)num31 * num29) / 1000.0, 1).ToString();
				sizeF = g.MeasureString(text, font);
				g.DrawString(text, font, new SolidBrush(Color.Black), (float)num - (sizeF.Width + 2f), (float)(num3 + graphheight - num9 - k) - sizeF.Height / 2f);
				num31++;
			}
			text = "(mV)";
			sizeF = g.MeasureString(text, font);
			g.DrawString(text, font, new SolidBrush(Color.Black), num - 45, (float)(y + graphheight / 2) - sizeF.Height / 2f);
			g.DrawString(text, font, new SolidBrush(Color.Black), num - 45, (float)(num2 + graphheight / 2) - sizeF.Height / 2f);
			g.DrawString(text, font, new SolidBrush(Color.Black), num - 45, (float)(num3 + graphheight / 2) - sizeF.Height / 2f);
		}

		private void calculate_voltages(ref float[] initialvoltage, ref float[] averagevoltage, ref float totalaveragevoltage)
		{
			int startStress = TestManager.GetInstance().StartStress;
			int startRecovery = TestManager.GetInstance().StartRecovery;
			int num = (int)Math.Max(0.0, Math.Round(1.0 * (double)startStress / 10.0));
			Math.Max(0.0, Math.Round(1.0 * (double)startRecovery / 10.0));
			float[] array = new float[12];
			for (int i = 0; i < 12; i++)
			{
				int num2 = 0;
				for (int j = 0; j < num; j++)
				{
					if (!double.IsNaN(DataManager.GetInstance().HQHandler.GetRMSData(i)[j]))
					{
						array[i] += DataManager.GetInstance().HQHandler.GetRMSData(i)[j];
						num2++;
					}
				}
				if (num2 == 0)
				{
					initialvoltage[i] = 0f;
				}
				else
				{
					initialvoltage[i] = (float)(1.0 * (double)array[i] / (double)num2);
				}
			}
			for (int k = 0; k < 12; k++)
			{
				array[k] = 0f;
			}
			float num3 = 0f;
			for (int l = 0; l < 12; l++)
			{
				int num4 = 0;
				for (int m = 0; m < DataManager.GetInstance().HQHandler.GetRMSData(0).Length; m++)
				{
					if (!double.IsNaN(DataManager.GetInstance().HQHandler.GetRMSData(l)[m]))
					{
						array[l] += DataManager.GetInstance().HQHandler.GetRMSData(l)[m];
						num4++;
					}
				}
				if (num4 == 0)
				{
					averagevoltage[l] = 0f;
				}
				else
				{
					averagevoltage[l] = (float)(1.0 * (double)array[l] / (double)num4);
				}
			}
			for (int n = 0; n < 12; n++)
			{
				num3 += averagevoltage[n];
			}
			totalaveragevoltage = (float)(1.0 * (double)num3 / 12.0);
		}

		private float get_post_peak_heart_rate()
		{
			float num = 0f;
			int startRecovery = TestManager.GetInstance().StartRecovery;
			int num2 = (int)Math.Max(0.0, Math.Round(1.0 * (double)startRecovery / 10.0));
			int num3 = DataManager.GetInstance().HRHandler.GetHRData().Length;
			float[] hRData = DataManager.GetInstance().HRHandler.GetHRData();
			int num4 = 0;
			float num5 = 0f;
			for (int i = num2; i < num3; i++)
			{
				if (!double.IsNaN(hRData[i]) && hRData[i] > 0f)
				{
					num5 += hRData[i];
					num4++;
				}
			}
			if (num4 == 0)
			{
				return 0f;
			}
			return (float)(1.0 * (double)num5 / (double)num4);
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
				Point point = new Point(val, control.Top);
				point.Offset(ptOffset.X, ptOffset.Y);
				if (control is GroupBox)
				{
					DrawGroupBox((GroupBox)control, point, g);
				}
				else if (control is Button)
				{
					DrawButton((Button)control, point, g);
				}
				else if (control is TextBox)
				{
					DrawTextBox((TextBox)control, point, g);
				}
				else if (control is CheckBox)
				{
					DrawCheckBox((CheckBox)control, point, g);
				}
				else if (control is BSPVerticalLabel)
				{
					DrawVerticalLabel((BSPVerticalLabel)control, point, g);
				}
				else if (control is Label)
				{
					DrawLabel((Label)control, point, g);
				}
				else if (control is ComboBox)
				{
					DrawComboBox((ComboBox)control, point, g);
				}
				else if (control is RadioButton)
				{
					DrawRadioButton((RadioButton)control, point, g);
				}
				else if (control is BSPDataGridView)
				{
					DrawDataGrid((BSPDataGridView)control, point, g);
				}
				else
				{
					if (control is STGraphControl)
					{
						DrawSTGraphControl((STGraphControl)control, point, g);
						continue;
					}
					if (control is HQGraphControl)
					{
						DrawHQGraphControl((HQGraphControl)control, point, g);
						continue;
					}
					if (control is HRGraph || control is GraphAxisX)
					{
						continue;
					}
					if (control is BSPGraph)
					{
						DrawChartFX((BSPGraph)(object)control, point, g);
						continue;
					}
					if (control is BaseChart)
					{
						DrawBSPChart((BaseChart)control, point, g);
						continue;
					}
					if (!(control is PictureBox))
					{
						break;
					}
					DrawImage(((PictureBox)control).Image, point, g);
				}
				DrawControl(control, point, g);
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
			STGraphControl c2 = (STGraphControl)_frm.GetGraphControl(c);
			c.ResizeChart(228, 132);
			c.CopyChart(c2);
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
			HQGraphControl c2 = (HQGraphControl)_frm.GetGraphControl(c);
			c.ResizeChart(228, 132);
			c.CopyChart(c2);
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
}
