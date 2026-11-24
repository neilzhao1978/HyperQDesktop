

using BspUniform1.WaveTools;
using EcgUtilities;
using GemBox.Spreadsheet;
using GUIUtils;
using HyperQAnalysisRest;
using HyperQAnalysisRest.Printouts;
using HyperQAnalysisRest.Settings;
using Persistence.DataObj;
using PrintPlugin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Lead = EcgUtilities.Lead;

namespace PrintPlugin
{
    public partial class RestMedicalAnalysisForm : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(RestMedicalAnalysisForm));



        // Form controls
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtGender;

        private TextBox txtHeight;
        private TextBox txtWeight;
        private TextBox txtBMI;

        private TextBox txtRestingHeartRate;
        private TextBox txtHighFreqQRSDuration;

        // New voltage summary fields (no calculation here; you will set the values)
        private TextBox txtPeakVoltageMax;          // 最高峰值电压
        private TextBox txtPeakVoltageMin;          // 最低峰值电压
        private TextBox txtPeakVoltageAvg12;        // 12导峰值电压平均值
        private TextBox txtPeakVoltageAvgLimb;      // 肢导峰值电压平均值
        private TextBox txtPeakVoltageAvgChest;     // 胸导峰值电压平均值
        private TextBox txtVoltageRatioLimbChest;   // 电压比值（肢导/胸导）

        private DataGridView dgvIndicators;

        private TableLayoutPanel grpPatientInfo;
        private TableLayoutPanel grpMeasurements;
        private TableLayoutPanel grpSTAnalysis;
        private RadioButton rbPositive;
        private RadioButton rbNegative;
        private RadioButton rbSuspectedPositive;
        private TextBox txtSTAnalysisRemark;
        private TextBox finalAnalysisConclusion;

        private TableLayoutPanel grpQRSAnalysis;
        private TextBox txtPositiveCritical;

        private TextBox txtMedName;

        private TableLayoutPanel grpRiskLevel;
        private Label lblRiskLevel;
        private RadioButton rbLowRisk;
        private RadioButton rbRiskExists;
        private RadioButton rbMediumRisk;
        private RadioButton rbHighRisk;
        private RadioButton rbExtremelyHighRisk;
        private Form adviceForm;
        private Button btnShowAdvice;

        private RadioButton rbMedYes;
        private RadioButton rbMedNo;
        private Label lblMedRequired;

        private Button btnPrint;
        private ComboBox cmbPrinters;          // the printer for 打印 (PrinterChoice)
        private CheckBox chkSaveExcel;         // 保存PDF also saves the Excel report beside the PDF (ExcelCopyChoice)
        private Button btnSavePdf;
        private Button btnClose;


        // Layout (InitializeComponent), in the style of the launcher's settings dialog
        // (PrintFormStyle): the title band; cards on the left - 患者信息, 检测指标, the lead
        // table, 心电图结论, 心肌缺血程度 - and the 检查信息 card on the right
        // (ExamInfo.cs); the button bar along the bottom. The cards scroll when the screen is
        // too small for them. The same layout as the Stress form's.
        private const string RISK_LEVEL_TITLE = "心肌缺血程度";           // the risk sentence's prefix, as printed
        private const string RISK_CARD_TITLE = "心肌缺血程度";            // the card around it
        // Shown while the mouse is over the options, and for good once one has been clicked.
        private const string RISK_LEAD_NOTE = "注：2条二级关注导联折算为1条一级关注导联，取大优先（如1-2条二级关注都折算为1条一级关注）";
        private const string ECG_CARD_TITLE = "心电图结论";
        private const int EXAM_INFO_COLUMN_WIDTH = 300;
        private const int LEAD_COLUMN_WIDTH = 40;
        private TableLayoutPanel examInfoColumn;    // right column: 检查信息
        private TableLayoutPanel riskLevelOptions;  // the risk radio group, with the lead count under each
        private Label lblRiskNote;
        private bool riskNotePinned;

        // state
        private bool _suspendEvents = false;

        private TestManager testManager;
        private DataManager dataManager;
        private HRTrend hRTrend;
        private HQHandler GetHQHandler => dataManager?.HQHandler;

        private List<DataItem> dataSource = new List<DataItem>();
        private readonly HyperQAnalysisRest.Printouts.PrintForm _hostPrintForm;

        // in-memory object updated live
        private readonly RestPatientData _data = new RestPatientData();

        class AdviceFormState

        {
            public DataTable Table { get; set; }
            public BindingSource Binding { get; set; }
            public DataGridView Grid { get; set; }
        }

        public RestMedicalAnalysisForm(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm)
            : this(hostPrintForm, RestReportFactories.FromSettings())
        {
        }

        // The report format's factory makes the form (IRestReportFactory.CreateForm) and hands
        // itself over: template, layout, fields and writer all come from it. A format with its
        // own form derives from this one (RestMedicalAnalysisFormWH).
        public RestMedicalAnalysisForm(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm, IRestReportFactory reportFactory)
        {
            InitializeComponent();
            InitReportShell();
            // Held while the window handles are created, until OnLoad (see PrintFormStyle).
            PrintFormStyle.SuspendLayoutTree(this);
            _reportFormatTask = Task.Run(() => LoadReportFormat(reportFactory));
            this.Move += (s, e) => { if (adviceForm?.Visible == true) PositionAdviceFormToRight(); };
            this.Resize += (s, e) => { if (adviceForm?.Visible == true) PositionAdviceFormToRight(); };
            this.Shown += RestMedicalAnalysisForm_Shown;

            _hostPrintForm = hostPrintForm;
            UpdatePrintButtonState();
        }

        // ---- What a report format's own form (RestMedicalAnalysisFormWH) changes ----

        /// <summary>
        /// The cards under the lead table. Called from InitializeComponent, before the derived
        /// form's constructor body has run: an override builds its controls here. The standard
        /// 心电图结论 and 心肌缺血程度 cards exist either way (the form's logic uses them); an
        /// override that leaves them out may take the conclusion box (<see cref="FinalConclusionBox"/>)
        /// into its own cards.
        /// </summary>
        protected virtual Control[] CreateConclusionCards()
        {
            return new Control[] { grpSTAnalysis, grpRiskLevel };
        }

        /// <summary>The 心肌缺血程度 choice and its line in the conclusion.</summary>
        protected virtual bool HasRiskLevel => true;

        /// <summary>The conclusion (高频QRS / 检查结论), bound to RestPatientData.FinalAnalysisConclusion.</summary>
        protected TextBox FinalConclusionBox => finalAnalysisConclusion;

        /// <summary>The values the report prints.</summary>
        protected RestPatientData ReportData => _data;

        /// <summary>True while the form sets a box itself (SetTextSilently): not an edit.</summary>
        protected bool EventsSuspended => _suspendEvents;

        // Creating the window handles changes sizes all through the tree; the layout the
        // constructor held back runs once here, at the real sizes.
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            PrintFormStyle.ResumeLayoutTree(this);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StretchIndicatorColumns();
        }

        // ---- The 导联指标 table follows the window's width (2026-11-15) ----

        // The lead columns used to stay at LEAD_COLUMN_WIDTH, so a wider window only widened
        // 指标 (Fill). Now the width beyond the columns' natural widths (指标: its text, at
        // least its MinimumWidth; leads: LEAD_COLUMN_WIDTH) is shared evenly by all 13
        // columns. 指标 stays in Fill mode, so it takes its share plus the rounding remainder;
        // a narrower window brings the leads back to LEAD_COLUMN_WIDTH. The same as the
        // Stress plugin's MedicalAnalysisForm.
        private bool _stretchingIndicators;

        private void StretchIndicatorColumns()
        {
            DataGridView grid = dgvIndicators;
            if (_stretchingIndicators || grid == null || grid.Columns.Count < 2 || !grid.IsHandleCreated) return;
            _stretchingIndicators = true;
            try
            {
                int available = grid.ClientSize.Width - (grid.RowHeadersVisible ? grid.RowHeadersWidth : 0) - 2;
                foreach (Control child in grid.Controls)
                {
                    if (child is VScrollBar && child.Visible) available -= child.Width;
                }
                DataGridViewColumn indicator = grid.Columns[0];
                int indicatorWidth = Math.Max(indicator.MinimumWidth,
                    indicator.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true));
                int leadCount = grid.Columns.Count - 1;
                int extra = available - indicatorWidth - leadCount * LEAD_COLUMN_WIDTH;
                int leadWidth = LEAD_COLUMN_WIDTH + Math.Max(0, extra) / grid.Columns.Count;
                for (int i = 1; i < grid.Columns.Count; i++)
                {
                    if (grid.Columns[i].Width != leadWidth) grid.Columns[i].Width = leadWidth;
                }
            }
            finally
            {
                _stretchingIndicators = false;
            }
        }

        // Showing the form makes every AutoSize card relayout its whole chain; once is enough.
        protected override void OnVisibleChanged(EventArgs e)
        {
            PrintFormStyle.SuspendLayoutTree(this);
            try
            {
                base.OnVisibleChanged(e);
            }
            finally
            {
                PrintFormStyle.ResumeLayoutTree(this);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "报告打印";
            PrintFormStyle.StyleForm(this);
            this.ClientSize = new Size(1060, 980);
            this.MinimumSize = new Size(960, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimizeBox = false;

            Action<TextBox, string> Wire = delegate (TextBox tb, string tag)
            {
                tb.Tag = tag;
                tb.TextChanged += TextBox_TextChanged;
            };

            // Caption + box into one pair column of a field grid, the box wired to _data.
            Action<TableLayoutPanel, int, int, string, TextBox, string> Field = delegate (TableLayoutPanel grid, int pair, int row, string caption, TextBox tb, string tag)
            {
                Wire(tb, tag);
                PrintFormStyle.AddField(grid, pair, row, caption, tb);
            };

            // ---- 患者信息: who, BMI, and the 48-hour medication ----
            TableLayoutPanel patientFields = PrintFormStyle.CreateFieldGrid("patientFields", 1, 24, 12, 12, 17, 17, 18);
            txtName = new TextBox();
            Field(patientFields, 0, 0, "姓名:", txtName, "Name");
            txtGender = new TextBox();
            Field(patientFields, 1, 0, "性别:", txtGender, "Gender");
            txtAge = new TextBox();
            Field(patientFields, 2, 0, "年龄:", txtAge, "Age");
            txtHeight = new TextBox();
            Field(patientFields, 3, 0, "身高(cm):", txtHeight, "Height");
            txtWeight = new TextBox();
            Field(patientFields, 4, 0, "体重(kg):", txtWeight, "Weight");
            // BMI is calculated from height and weight
            txtBMI = new TextBox { ReadOnly = true };
            Field(patientFields, 5, 0, "BMI:", txtBMI, "BMI");

            // 48小时内用药(必选) - a choice is required before printing; the name box shows for 是.
            rbMedYes = new RadioButton { Text = "是" };
            rbMedNo = new RadioButton { Text = "否", Checked = false };

            rbMedYes.CheckedChanged += (s, e) => { if (rbMedYes.Checked) txtMedName.Visible = true; };
            rbMedNo.CheckedChanged += (s, e) => { if (rbMedNo.Checked) txtMedName.Visible = false; };
            rbMedYes.CheckedChanged += MedRadio_CheckedChanged;
            rbMedNo.CheckedChanged += MedRadio_CheckedChanged;

            txtMedName = new TextBox { Visible = false };
            Wire(txtMedName, "MedName");
            PrintFormStyle.StyleTextBox(txtMedName);
            txtMedName.Margin = new Padding(0, 4, 0, 4);
            // An editable dropdown over the launcher's medicine list, found by name or pinyin initials.
            MedicineSuggest.Attach(txtMedName);

            TableLayoutPanel medication = PrintFormStyle.CreateFieldGrid("medication", 1, 100);
            medication.ColumnCount = 3;
            medication.ColumnStyles.Insert(1, new ColumnStyle(SizeType.AutoSize));
            // Required: a red * on the caption, and a red reminder beside the choice until it is complete.
            lblMedRequired = PrintFormStyle.CreateRequiredHint("medicationRequired");
            FlowLayoutPanel medicationOptions = PrintFormStyle.CreateOptions("medicationOptions", rbMedYes, rbMedNo);
            medicationOptions.Controls.Add(lblMedRequired);
            medication.Controls.Add(PrintFormStyle.CreateRequiredCaption("48小时内用药(必选):"), 0, 0);
            medication.Controls.Add(medicationOptions, 1, 0);
            medication.Controls.Add(txtMedName, 2, 0);

            grpPatientInfo = PrintFormStyle.CreateCard(this.Font, "grpPatientInfo", "患者信息",
                PrintFormStyle.CreateStack("patientInfo", patientFields, medication));

            // ---- 检测指标: three columns, in the order the report's 结果 row prints them ----
            TableLayoutPanel measurementFields = PrintFormStyle.CreateFieldGrid("measurementFields", 3, 1, 1, 1);
            txtRestingHeartRate = new TextBox();
            Field(measurementFields, 0, 0, "静息心率:", txtRestingHeartRate, "RestingHeartRate");
            txtHighFreqQRSDuration = new TextBox();
            Field(measurementFields, 1, 0, "高频QRS时限(ms):", txtHighFreqQRSDuration, "HighFreqQRSDuration");
            txtPeakVoltageMax = new TextBox();
            Field(measurementFields, 2, 0, "最高峰值电压:", txtPeakVoltageMax, "PeakVoltageMax");

            txtPeakVoltageMin = new TextBox();
            Field(measurementFields, 0, 1, "最低峰值电压:", txtPeakVoltageMin, "PeakVoltageMin");
            txtPeakVoltageAvg12 = new TextBox();
            Field(measurementFields, 1, 1, "12导峰值电压平均值:", txtPeakVoltageAvg12, "PeakVoltageAvg12");
            txtPeakVoltageAvgLimb = new TextBox();
            Field(measurementFields, 2, 1, "肢导峰值电压平均值:", txtPeakVoltageAvgLimb, "PeakVoltageAvgLimb");

            txtPeakVoltageAvgChest = new TextBox();
            Field(measurementFields, 0, 2, "胸导峰值电压平均值:", txtPeakVoltageAvgChest, "PeakVoltageAvgChest");
            txtVoltageRatioLimbChest = new TextBox();
            Field(measurementFields, 1, 2, "电压比值(肢导/胸导):", txtVoltageRatioLimbChest, "VoltageRatioLimbChest");

            grpMeasurements = PrintFormStyle.CreateCard(this.Font, "grpMeasurements", "检测指标", measurementFields);

            // ---- 12-lead indicator table ----
            dgvIndicators = new DataGridView
            {
                Height = 200,
                ReadOnly = true,
                EditMode = DataGridViewEditMode.EditProgrammatically,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersWidth = 40
            };
            PrintFormStyle.StyleGrid(dgvIndicators);
            dgvIndicators.CellClick += DgvIndicators_CellClick;
            dgvIndicators.Columns.Add("Indicator", "指标");
            // The indicator column takes what the 12 lead columns and the row headers leave.
            dgvIndicators.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvIndicators.Columns[0].MinimumWidth = 120;
            foreach (string lead in new[] { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" })
            {
                dgvIndicators.Columns.Add(lead, lead);
                dgvIndicators.Columns[lead].Width = LEAD_COLUMN_WIDTH;
            }
            dgvIndicators.AutoGenerateColumns = false;
            dgvIndicators.Columns["Indicator"].DataPropertyName = "Name";
            dgvIndicators.Columns["I"].DataPropertyName = "IValue";
            dgvIndicators.Columns["II"].DataPropertyName = "IiValue";
            dgvIndicators.Columns["III"].DataPropertyName = "IiiValue";
            dgvIndicators.Columns["aVR"].DataPropertyName = "AvrValue";
            dgvIndicators.Columns["aVL"].DataPropertyName = "AvlValue";
            dgvIndicators.Columns["aVF"].DataPropertyName = "AvfValue";
            dgvIndicators.Columns["V1"].DataPropertyName = "V1Value";
            dgvIndicators.Columns["V2"].DataPropertyName = "V2Value";
            dgvIndicators.Columns["V3"].DataPropertyName = "V3Value";
            dgvIndicators.Columns["V4"].DataPropertyName = "V4Value";
            dgvIndicators.Columns["V5"].DataPropertyName = "V5Value";
            dgvIndicators.Columns["V6"].DataPropertyName = "V6Value";

            dgvIndicators.ClientSizeChanged += (s, e) => StretchIndicatorColumns();
            dgvIndicators.DataBindingComplete += (s, e) => StretchIndicatorColumns();

            TableLayoutPanel grpIndicators = PrintFormStyle.CreateCard(this.Font, "grpIndicators", "导联指标", dgvIndicators);

            // ---- 心电图结论 (常规心电图报告) ----
            // Filled with the matched ENS exam's diag_result once the lookup answers (ApplyEnsExam).
            txtSTAnalysisRemark = new TextBox();
            txtSTAnalysisRemark.Text = "";
            txtSTAnalysisRemark.Multiline = true;
            txtSTAnalysisRemark.ScrollBars = ScrollBars.Vertical;
            txtSTAnalysisRemark.Height = 84;
            Wire(txtSTAnalysisRemark, "STAnalysisResult");
            PrintFormStyle.StyleTextBox(txtSTAnalysisRemark);
            txtSTAnalysisRemark.Margin = Padding.Empty;
            grpSTAnalysis = PrintFormStyle.CreateCard(this.Font, "grpSTAnalysis", ECG_CARD_TITLE, txtSTAnalysisRemark);

            // ---- 心肌缺血程度 (risk level) ----
            rbLowRisk = new RadioButton { Text = "阴性" };
            rbRiskExists = new RadioButton { Text = "疑似存在心肌缺血" };
            rbMediumRisk = new RadioButton { Text = "心肌缺血" };
            rbHighRisk = new RadioButton { Text = "较严重心肌缺血" };
            rbExtremelyHighRisk = new RadioButton { Text = "严重心肌缺血" };
            riskLevelOptions = CreateRiskOptions(
                new[] { rbLowRisk, rbRiskExists, rbMediumRisk, rbHighRisk, rbExtremelyHighRisk },
                new[] { "（0条）", "（1-2条）", "（3-4条）", "（5-6条）", "（≥7条）" });

            btnShowAdvice = new Button
            {
                Name = "btnShowAdvice",
                Text = "显示建议>>"
            };
            PrintFormStyle.StyleButton(btnShowAdvice);
            // right-aligned with the conclusion box below it
            btnShowAdvice.Anchor = AnchorStyles.Right;
            btnShowAdvice.Margin = Padding.Empty;
            btnShowAdvice.Click += BtnShowAdvice_Click;

            var riskLevelRow = new TableLayoutPanel
            {
                Name = "riskLevelRow", Dock = DockStyle.Fill, AutoSize = true,
                ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
            };
            riskLevelRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            riskLevelRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            riskLevelRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            riskLevelRow.Controls.Add(riskLevelOptions, 0, 0);
            riskLevelRow.Controls.Add(btnShowAdvice, 1, 0);

            finalAnalysisConclusion = new TextBox();
            finalAnalysisConclusion.Multiline = true;
            finalAnalysisConclusion.ScrollBars = ScrollBars.Vertical;
            // About three lines: with the lead counts and the note row above it, a taller box made
            // the whole form scroll on a 1080p screen. The box has its own scroll bar for more.
            finalAnalysisConclusion.Height = 52;
            Wire(finalAnalysisConclusion, "FinalAnalysisConclusion");
            PrintFormStyle.StyleTextBox(finalAnalysisConclusion);

            // The note's row keeps its height while the note is hidden, so nothing moves when it shows.
            lblRiskNote = PrintFormStyle.CreateRequiredHint("lblRiskNote");
            lblRiskNote.Text = RISK_LEAD_NOTE;
            lblRiskNote.AutoSize = false;
            lblRiskNote.Dock = DockStyle.Fill;
            lblRiskNote.Margin = Padding.Empty;
            lblRiskNote.TextAlign = ContentAlignment.MiddleLeft;
            var riskNoteRow = new Panel
            {
                Name = "riskNoteRow", Height = this.Font.Height + 4, Margin = Padding.Empty,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
            };
            riskNoteRow.Controls.Add(lblRiskNote);

            grpRiskLevel = PrintFormStyle.CreateCard(this.Font, "grpRiskLevel", RISK_CARD_TITLE,
                PrintFormStyle.CreateStack("riskLevel", riskLevelRow, riskNoteRow, finalAnalysisConclusion));
            grpRiskLevel.Margin = Padding.Empty;

            rbLowRisk.CheckedChanged += Radio_CheckedChanged;
            rbRiskExists.CheckedChanged += Radio_CheckedChanged;
            rbMediumRisk.CheckedChanged += Radio_CheckedChanged;
            rbHighRisk.CheckedChanged += Radio_CheckedChanged;
            rbExtremelyHighRisk.CheckedChanged += Radio_CheckedChanged;

            // ---- The two columns of cards, scrolling between the title band and the button bar ----
            // The conclusion cards are the format's (CreateConclusionCards): 心电图结论 + 心肌缺血程度 here.
            TableLayoutPanel leftColumn = PrintFormStyle.CreateStack("leftColumn",
                new Control[] { grpPatientInfo, grpMeasurements, grpIndicators }.Concat(CreateConclusionCards()).ToArray());
            leftColumn.Margin = new Padding(0, 0, PrintFormStyle.CardGap, 0);

            // The loading card is replaced when the report template is ready.
            examInfoColumn = new TableLayoutPanel
            {
                Name = "examInfoColumn", Dock = DockStyle.Fill,
                ColumnCount = 1, RowCount = 1, Margin = Padding.Empty
            };
            examInfoColumn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            examInfoColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var columns = new TableLayoutPanel
            {
                Name = "columns", Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 1,
                Margin = Padding.Empty
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, EXAM_INFO_COLUMN_WIDTH));
            columns.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            columns.SuspendLayout();
            columns.Controls.Add(leftColumn, 0, 0);
            columns.Controls.Add(examInfoColumn, 1, 0);
            columns.ResumeLayout(true);

            var scroll = new Panel
            {
                Name = "contentScroll", Dock = DockStyle.Fill, AutoScroll = true, Enabled = false,
                Padding = new Padding(16, 12, 16, 12), Margin = Padding.Empty
            };
            scroll.Controls.Add(columns);

            // ---- Button bar: printer choice on the left, actions on the right ----
            Label choosePrinter = new Label
            {
                Text = "打印机：",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                ForeColor = PrintFormStyle.Muted,
                Margin = new Padding(0, 0, 6, 0)
            };

            // 打印 uses this printer; the Windows default printer is left as it is.
            cmbPrinters = PrinterChoice.CreateBox();

            btnPrint = new Button { Name = "btnPrint", Text = "打印" };
            PrintFormStyle.StyleButton(btnPrint, true);
            btnPrint.Click += async (sender, e) => await BtnPrint_ClickAsync(sender, e);
            btnSavePdf = new Button { Name = "btnSavePdf", Text = "保存PDF" };
            PrintFormStyle.StyleButton(btnSavePdf);
            btnSavePdf.Click += async (sender, e) => await BtnSavePdf_ClickAsync(sender, e);
            btnClose = new Button { Name = "btnClose", Text = "关闭" };
            PrintFormStyle.StyleButton(btnClose);
            btnClose.Click += BtnClose_Click;

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Margin = Padding.Empty
            };
            foreach (Button action in new[] { btnPrint, btnSavePdf, btnClose })
            {
                action.Margin = new Padding(8, 0, 0, 0);
                actions.Controls.Add(action);
            }
            // 同时保存Excel: left of the buttons (the panel flows right to left).
            chkSaveExcel = ExcelCopyChoice.CreateBox();
            actions.Controls.Add(chkSaveExcel);

            var footer = new TableLayoutPanel
            {
                Name = "buttonBar", Dock = DockStyle.Fill, BackColor = Color.White,
                ColumnCount = 3, RowCount = 1, Padding = new Padding(20, 10, 20, 10), Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            footer.Controls.Add(choosePrinter, 0, 0);
            footer.Controls.Add(cmbPrinters, 1, 0);
            footer.Controls.Add(actions, 2, 0);

            // Add to form
            var layout = new TableLayoutPanel
            {
                Name = "printLayout", Dock = DockStyle.Fill,
                ColumnCount = 1, RowCount = 3, Margin = Padding.Empty
            };
            layout.SuspendLayout();
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            layout.Controls.Add(PrintFormStyle.CreateHeader(this.Font, this.Text,
                "静息高频QRS检测报告：核对检测数据与检查信息，然后打印或保存PDF。"), 0, 0);
            layout.Controls.Add(scroll, 0, 1);
            layout.Controls.Add(footer, 0, 2);
            layout.ResumeLayout(true);
            this.Controls.Add(layout);
            this.CancelButton = btnClose;
            PrintFormStyle.FitToScreen(this);
            this.ResumeLayout(false);
        }

        private void BtnShowAdvice_Click(object sender, EventArgs e)
        {
            if (adviceForm == null || adviceForm.IsDisposed)
            {
                adviceForm = BuildAdviceForm();
                adviceForm.StartPosition = FormStartPosition.Manual;
                adviceForm.FormBorderStyle = FormBorderStyle.SizableToolWindow;
                adviceForm.ShowInTaskbar = false;
                adviceForm.FormClosed += (s, args) =>
                {
                    btnShowAdvice.Text = "显示建议>>";
                    adviceForm = null;
                };
            }

            if (adviceForm.Visible)
            {
                adviceForm.Hide();
                btnShowAdvice.Text = "显示建议>>";
            }
            else
            {
                // Load the suggestions each time the list opens, so edits made in the launcher show.
                LoadAdvice(adviceForm);

                PositionAdviceFormToRight();
                adviceForm.Show(this);
                btnShowAdvice.Text = "<<隐藏建议";
            }
        }
        private void PositionAdviceFormToRight()
        {
            if (adviceForm == null) return;

            var wa = Screen.FromControl(this).WorkingArea;

            // Desired size
            int width = adviceForm.Width > 0 ? adviceForm.Width : 360;
            int height = Math.Min(this.Height, wa.Height);

            // Position to the right of current window
            int x = this.Right-8;
            int y = this.Top;

            // Keep inside working area
            if (x + width > wa.Right) x = Math.Max(wa.Left, wa.Right - width);
            if (y + height > wa.Bottom) y = Math.Max(wa.Top, wa.Bottom - height);

            adviceForm.Bounds = new Rectangle(x, y, width, height);
        }

        private Form BuildAdviceForm()
        {
            var f = new Form
            {
                Name = "adviceForm",
                Text = "建议",
                Size = new Size(420, this.Height),
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.SizableToolWindow,
                ShowInTaskbar = false
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Data model: no rows yet
            var dt = new DataTable();
            dt.Columns.Add("Selected", typeof(bool));
            dt.Columns.Add("类型", typeof(string));
            dt.Columns.Add("描述", typeof(string));

            var bs = new BindingSource { DataSource = dt };

            var colCheck = new DataGridViewCheckBoxColumn
            {
                Name = "colSelected",
                DataPropertyName = "Selected",
                HeaderText = "",
                Width = 36,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            var colType = new DataGridViewTextBoxColumn
            {
                Name = "colType",
                DataPropertyName = "类型",
                HeaderText = "类型",
                SortMode = DataGridViewColumnSortMode.Programmatic,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 17.5f,
                MinimumWidth = 60
            };
            var colDesc = new DataGridViewTextBoxColumn
            {
                Name = "colDesc",
                DataPropertyName = "描述",
                HeaderText = "描述",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 82.5f
            };

            grid.Columns.AddRange(colCheck, colType, colDesc);
            grid.DataSource = bs;

            // Sorting on “类型”
            grid.ColumnHeaderMouseClick += (s, e) =>
            {
                var col = grid.Columns[e.ColumnIndex];
                if (col.DataPropertyName != "类型") return;

                var nextDir = col.HeaderCell.SortGlyphDirection == SortOrder.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;

                bs.Sort = $"类型 {(nextDir == ListSortDirection.Ascending ? "ASC" : "DESC")}";
                col.HeaderCell.SortGlyphDirection = nextDir == ListSortDirection.Ascending
                    ? SortOrder.Ascending
                    : SortOrder.Descending;
            };

            // Ensure checkbox clicks commit immediately so CellValueChanged fires
            grid.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (grid.IsCurrentCellDirty)
                    grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            // Append/remove to parent textbox on checkbox change
            grid.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (e.ColumnIndex != grid.Columns["colSelected"].Index) return;

                var row = grid.Rows[e.RowIndex];
                var desc = Convert.ToString(row.Cells["colDesc"].Value)?.Trim();
                if (string.IsNullOrWhiteSpace(desc)) return;

                bool nowChecked = false;
                var v = row.Cells["colSelected"].Value;
                if (v != null && v != DBNull.Value) nowChecked = Convert.ToBoolean(v);

                if (nowChecked)
                {
                    AppendLineToConclusion(desc);
                }
                else
                {
                    RemoveLineFromConclusion(desc);
                }
            };

            f.Controls.Add(grid);

            // Store references
            f.Tag = new AdviceFormState { Table = dt, Binding = bs, Grid = grid };

            return f;
        }

        // The suggestions come from the launcher's user.db (SuggestionCatalog, edited in its
        // 设置 → 建议管理); the Excel file is read only when there is no such database or table.
        private void LoadAdvice(Form adviceForm)
        {
            if (!(adviceForm?.Tag is AdviceFormState state)) return;

            var suggestions = SuggestionCatalog.Load(SuggestionCatalog.REST);
            if (suggestions == null)
            {
                LoadAdviceFromExcel(adviceForm);
                return;
            }

            state.Binding.Sort = "";
            foreach (DataGridViewColumn c in state.Grid.Columns)
                c.HeaderCell.SortGlyphDirection = SortOrder.None;

            state.Table.Clear();
            foreach (var suggestion in suggestions)
                state.Table.Rows.Add(false, suggestion.Type, suggestion.Description);
            state.Binding.ResetBindings(false);
        }

        private void LoadAdviceFromExcel(Form adviceForm)
        {
            if (!(adviceForm?.Tag is AdviceFormState state)) return;

            var excelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "Rdiagnosis.xlsx");
            if (!File.Exists(excelPath))
            {
                MessageBox.Show("未找到建议列表，请在启动程序的“设置 → 数据管理 → 建议管理”中维护。");
                return;
            }

            try
            {
                var workbook = ExcelFile.Load(excelPath);

                // First visible worksheet
                var ws = workbook.Worksheets
                    .FirstOrDefault(w => w.Visibility == SheetVisibility.Visible)
                    ?? workbook.Worksheets[0];

                // Locate header row and column indexes for "类型" & "描述"
                int headerRowIndex = -1;
                int typeCol = -1, descCol = -1;

                // Scan first few rows to find headers
                foreach (var row in ws.Rows.Take(20))
                {
                    foreach (var cell in row.AllocatedCells)
                    {
                        var text = Convert.ToString(cell.Value)?.Trim();
                        if (string.Equals(text, "类型", StringComparison.Ordinal))
                            typeCol = cell.Column.Index;
                        else if (string.Equals(text, "描述", StringComparison.Ordinal))
                            descCol = cell.Column.Index;
                    }

                    if (typeCol >= 0 && descCol >= 0)
                    {
                        headerRowIndex = row.Index;
                        break;
                    }
                    else
                    {
                        // reset for next candidate row
                        typeCol = -1; descCol = -1;
                    }
                }

                // Fallback: assume first row, first 2 columns
                if (headerRowIndex < 0)
                {
                    headerRowIndex = 0;
                    typeCol = 0;
                    descCol = 1;
                }

                // Clear sort glyphs and data
                state.Binding.Sort = "";
                foreach (DataGridViewColumn c in state.Grid.Columns)
                    c.HeaderCell.SortGlyphDirection = SortOrder.None;

                state.Table.Clear();

                // Read data rows after header
                int lastRowIdx = ws.Rows.Count - 1; // GemBox keeps a compact collection; iterating all is fine
                for (int r = headerRowIndex + 1; r <= lastRowIdx; r++)
                {
                    var row = ws.Rows[r];

                    // Safe read: empty cells return null Value
                    string type = null, desc = null;

                    if (typeCol >= 0)
                        type = Convert.ToString(row.Cells[typeCol].Value)?.Trim();
                    if (descCol >= 0)
                        desc = Convert.ToString(row.Cells[descCol].Value)?.Trim();

                    // Skip completely empty rows
                    if (string.IsNullOrWhiteSpace(type) && string.IsNullOrWhiteSpace(desc))
                        continue;

                    state.Table.Rows.Add(false, type ?? "", desc ?? "");
                }

                state.Binding.ResetBindings(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取 Excel 失败：" + ex.Message);
            }
        }
        private void AppendLineToConclusion(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;
            var target = finalAnalysisConclusion;

            // Avoid duplicate lines
            var existing = target.Lines.Select(l => l.Trim()).ToList();
            if (existing.Contains(line)) return;

            if (target.TextLength > 0)
                target.AppendText(Environment.NewLine);
            target.AppendText(line);
        }

        private void RemoveLineFromConclusion(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;
            var target = finalAnalysisConclusion;

            // Remove all lines that match (trimmed, case-sensitive)
            var filtered = target
                .Lines
                .Where(l => !string.Equals(l.Trim(), line.Trim(), StringComparison.Ordinal))
                .ToArray();

            // Only update if something changed
            if (filtered.Length != target.Lines.Length)
                target.Lines = filtered;
        }

        private void UpdatePrintButtonState()
        {
            UpdateMedicationHint();
            if (!_reportReady || _reportInProgress)
            {
                // The report must have its template and data before either action is available.
                btnPrint.Enabled = false;
            }
            else if (rbMedYes.Checked)
            {
                btnPrint.Enabled = !string.IsNullOrWhiteSpace(txtMedName.Text);
            }
            else if (rbMedNo.Checked)
            {
                btnPrint.Enabled = true;
            }
            else
            {
                btnPrint.Enabled = false;
            }
            if (btnSavePdf != null)
            {
                btnSavePdf.Enabled = btnPrint.Enabled;   // same report, same validation
            }
        }

        // The red reminder beside 48小时内用药 until a choice is made, and for 是 a drug name.
        private void UpdateMedicationHint()
        {
            if (lblMedRequired == null)
            {
                return;
            }
            string hint = string.Empty;
            if (!rbMedYes.Checked && !rbMedNo.Checked)
            {
                hint = "请选择是或否";
            }
            else if (rbMedYes.Checked && string.IsNullOrWhiteSpace(txtMedName.Text))
            {
                hint = "请填写药物名称";
            }
            lblMedRequired.Text = hint;
            lblMedRequired.Visible = hint.Length > 0;
        }

        private void MedRadio_CheckedChanged(object sender, EventArgs e)
        {
            txtMedName.Visible = rbMedYes.Checked;
            // 否 prints no medication (无), even when a name was typed (or prefilled from ENS)
            // before; 是 prints what the box holds.
            _data.MedName = rbMedYes.Checked ? txtMedName.Text.Trim() : string.Empty;
            UpdatePrintButtonState();
        }

        private void PopulateDataSource(ref List<DataItem> dataSource)
        {
            dataSource.Add(GetHFMI());
            dataSource.Add(GetPositiveLeadNames());
            dataSource.Add(GetSignificantLeadNames());
            dataSource.Add(GetMaxes());
            dataSource.Add(GetWaveType());
            dataSource.Add(GetNoisyLeadNames());
        }

        private DataItem GetMaxes()
        {
            var item = new DataItem("峰值电压(μV)");

            // Adjust this reference to your actual cache instance if named differently
            var cache = EcgEnvCache.Instance;
            if (cache == null)
                return item;

            string Format(float v) =>
                    float.IsNaN(v) ? string.Empty : v.ToString("F2", CultureInfo.InvariantCulture);

            string SafeGet(Lead lead)
            {
                try
                {
                    return Format(cache.GetEnvMaxCached(lead));
                }
                catch
                {
                    return string.Empty;
                }
            }

            item.IValue = SafeGet(Lead.I);
            item.IiValue = SafeGet(Lead.II);
            item.IiiValue = SafeGet(Lead.III);
            item.AvrValue = SafeGet(Lead.aVR);
            item.AvlValue = SafeGet(Lead.aVL);
            item.AvfValue = SafeGet(Lead.aVF);
            item.V1Value = SafeGet(Lead.V1);
            item.V2Value = SafeGet(Lead.V2);
            item.V3Value = SafeGet(Lead.V3);
            item.V4Value = SafeGet(Lead.V4);
            item.V5Value = SafeGet(Lead.V5);
            item.V6Value = SafeGet(Lead.V6);

            return item;
        }

        private DataItem GetNoisyLeadNames()
        {
            float[] NoiseDataLevel = this.dataManager.HQHandler.RestHQData.ICMINoiseData;
            var item = new DataItem("噪声导联");

            // Check if noise data is available
            if (NoiseDataLevel == null || NoiseDataLevel.Length < 12) // 12 leads total
            {
                return item;
            }

            // Set each lead value if its noise level > 0.3
            item.IValue = float.IsNaN(NoiseDataLevel[(int)Lead.I]) ? "I" : string.Empty;
            item.IiValue = float.IsNaN(NoiseDataLevel[(int)Lead.II]) ? "II" : string.Empty;
            item.IiiValue = float.IsNaN(NoiseDataLevel[(int)Lead.III]) ? "III" : string.Empty;
            item.AvrValue = float.IsNaN(NoiseDataLevel[(int)Lead.aVR]) ? "aVR" : string.Empty;
            item.AvlValue = float.IsNaN(NoiseDataLevel[(int)Lead.aVL]) ? "aVL" : string.Empty;
            item.AvfValue = float.IsNaN(NoiseDataLevel[(int)Lead.aVF]) ? "aVF" : string.Empty;
            item.V1Value = float.IsNaN(NoiseDataLevel[(int)Lead.V1]) ? "V1" : string.Empty;
            item.V2Value = float.IsNaN(NoiseDataLevel[(int)Lead.V2]) ? "V2" : string.Empty;
            item.V3Value = float.IsNaN(NoiseDataLevel[(int)Lead.V3]) ? "V3" : string.Empty;
            item.V4Value = float.IsNaN(NoiseDataLevel[(int)Lead.V4]) ? "V4" : string.Empty;
            item.V5Value = float.IsNaN(NoiseDataLevel[(int)Lead.V5]) ? "V5" : string.Empty;
            item.V6Value = float.IsNaN(NoiseDataLevel[(int)Lead.V6]) ? "V6" : string.Empty;

            return item;
        }
        private static float[] TrimZeroEdges(float[] data, float epsilon = 0f)
        {
            if (data == null || data.Length == 0) return data;

            int start = 0;
            int end = data.Length - 1;

            if (epsilon <= 0f)
            {
                while (start <= end && data[start] == 0f) start++;
                while (end >= start && data[end] == 0f) end--;
            }
            else
            {
                while (start <= end && Math.Abs(data[start]) <= epsilon) start++;
                while (end >= start && Math.Abs(data[end]) <= epsilon) end--;
            }

            int len = end - start + 1;
            if (len <= 0) return Array.Empty<float>();
            var result = new float[len];
            Array.Copy(data, start, result, 0, len);
            return result;
        }
        private float[] GetEnvData(Lead lead)
        {
            try
            {
                float[] envData = EcgUtilities.EcgEnvCache.Instance.GetEnvDataCached(lead);
                return TrimZeroEdges(envData);
            }
            catch
            {
                return Array.Empty<float>();
            }
        }

        private float getEnvolopeSum(Lead leadName)
        {
            return GetEnvData(leadName).Sum();
        }

        private string CalculateNewHFMIo(Lead leadName)
        {
            float shadow = getEnvolopeSum(leadName);
            if (shadow == 0f)
                return "0.00";
            float raz = float.Parse(calcRaz(leadName), CultureInfo.InvariantCulture);

            return shadow != 0 ? ((raz / (shadow )) * 100.00).ToString("F2") + "" : "0";
        }

        private string calcRaz(Lead leadName)
        {
            float[] curve = GetEnvData(leadName);   

            double[] envelope = curve.Select(f => (double)f).ToArray();

            Dent dent = new Dent();

            var totalArea = dent.CalculateTotalArea(envelope, sigma: 2.0, maxPeakRatio: BSPAppSettings.MaxPeakRatio);

            Console.WriteLine($"Total significant dent area: {totalArea:F4}");
            return string.Format("{0:f2}", totalArea);
        }

        private DataItem getNewHFMI()
        {
            var item = new DataItem("自研指数");
            item.IValue = CalculateNewHFMIo(Lead.I);
            item.IiValue = CalculateNewHFMIo(Lead.II);
            item.IiiValue = CalculateNewHFMIo(Lead.III);
            item.AvrValue = CalculateNewHFMIo(Lead.aVR);
            item.AvlValue = CalculateNewHFMIo(Lead.aVL);
            item.AvfValue = CalculateNewHFMIo(Lead.aVF);
            item.V1Value = CalculateNewHFMIo(Lead.V1);
            item.V2Value = CalculateNewHFMIo(Lead.V2);
            item.V3Value = CalculateNewHFMIo(Lead.V3);
            item.V4Value = CalculateNewHFMIo(Lead.V4);
            item.V5Value = CalculateNewHFMIo(Lead.V5);
            item.V6Value = CalculateNewHFMIo(Lead.V6);

            return item;
        }

        private DataItem GetWaveType()
        {
            var item = new DataItem("高频QRS波形");

            string GetWaveTypeString(Lead lead)
            {
                try
                {
                    float[] envData = GetEnvData(lead);
                    if (envData == null || envData.Length == 0)
                        return string.Empty;

                    int peakCount = WaveUtilities.WaveUtilities.GetWaveform(new List<float>(envData));

                    switch (peakCount)
                    {
                        case 0: return "未知";
                        case 1: return "单峰";
                        case 2: return "双峰";
                        case 3: return "三峰";
                        default: return "多峰";
                    }
                }
                catch (Exception ex)
                {
                    return string.Empty;
                }
            }

            // Process each lead
            item.IValue = GetWaveTypeString(Lead.I);
            item.IiValue = GetWaveTypeString(Lead.II);
            item.IiiValue = GetWaveTypeString(Lead.III);
            item.AvrValue = GetWaveTypeString(Lead.aVR);
            item.AvlValue = GetWaveTypeString(Lead.aVL);
            item.AvfValue = GetWaveTypeString(Lead.aVF);
            item.V1Value = GetWaveTypeString(Lead.V1);
            item.V2Value = GetWaveTypeString(Lead.V2);
            item.V3Value = GetWaveTypeString(Lead.V3);
            item.V4Value = GetWaveTypeString(Lead.V4);
            item.V5Value = GetWaveTypeString(Lead.V5);
            item.V6Value = GetWaveTypeString(Lead.V6);

            return item;
        }

        private DataItem GetSignificantLeadNames()
        {
            int age = testManager.GetPatientAge();

            var leadResults = this.dataManager?.LeadResults?.GetLeadResultObj();
            var item = new DataItem("二级关注");
            if (leadResults == null || leadResults.Count == 0)
                return item;

            // Build a case-insensitive map: lead name -> HFMI (RAZ)
            var dict = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
            foreach (var lr in leadResults)
            {
                if (lr == null || string.IsNullOrWhiteSpace(lr.Name)) continue;
                var key = lr.Name.Trim();
                if (!dict.ContainsKey(key))
                    dict[key] = lr.RAZ;
            }

            bool IsSignificant(float hfmi, int a)
            {
                return LeadConcerns.IsSecondary(hfmi);   // HQ_Borderline <= HFMI < HQ_RAZThreshold, as on the main window
            }

            string SetIfSignificant(string lead)
            {
                if (dict.TryGetValue(lead, out var v) && IsSignificant(v, age))
                {
                    // Return canonical lead naming for augmented leads
                    switch (lead.ToUpperInvariant())
                    {
                        case "AVR": return "aVR";
                        case "AVL": return "aVL";
                        case "AVF": return "aVF";
                        default: return lead;
                    }
                }
                return string.Empty;
            }

            item.IValue = SetIfSignificant("I");
            item.IiValue = SetIfSignificant("II");
            item.IiiValue = SetIfSignificant("III");
            item.AvrValue = SetIfSignificant("aVR");
            item.AvlValue = SetIfSignificant("aVL");
            item.AvfValue = SetIfSignificant("aVF");
            item.V1Value = SetIfSignificant("V1");
            item.V2Value = SetIfSignificant("V2");
            item.V3Value = SetIfSignificant("V3");
            item.V4Value = SetIfSignificant("V4");
            item.V5Value = SetIfSignificant("V5");
            item.V6Value = SetIfSignificant("V6");

            return item;
        }

        private DataItem GetPositiveLeadNames()
        {
            int age = testManager.GetPatientAge();

            var leadResults = this.dataManager?.LeadResults?.GetLeadResultObj();

            var item = new DataItem("一级关注");
            if (leadResults == null || leadResults.Count == 0)
                return item;

            // Build a case-insensitive map: lead name -> HFMI (RAZ)
            var dict = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
            foreach (var lr in leadResults)
            {
                if (lr == null || string.IsNullOrWhiteSpace(lr.Name)) continue;
                var key = lr.Name.Trim();
                if (!dict.ContainsKey(key))
                    dict[key] = lr.RAZ;
            }

            bool IsPositive(float hfmi, int a)
            {
                return LeadConcerns.IsPrimary(hfmi);   // HFMI >= HQ_RAZThreshold, as on the main window
            }

            string SetIfPositive(string lead)
            {
                if (dict.TryGetValue(lead, out var v) && IsPositive(v, age))
                {
                    // Return the lead name as the value, e.g., "I", "aVR", etc.
                    // Ensure canonical casing for augmented leads.
                    switch (lead.ToUpperInvariant())
                    {
                        case "AVR": return "aVR";
                        case "AVL": return "aVL";
                        case "AVF": return "aVF";
                        default: return lead;
                    }
                }
                return string.Empty;
            }

            item.IValue = SetIfPositive("I");
            item.IiValue = SetIfPositive("II");
            item.IiiValue = SetIfPositive("III");
            item.AvrValue = SetIfPositive("aVR");
            item.AvlValue = SetIfPositive("aVL");
            item.AvfValue = SetIfPositive("aVF");
            item.V1Value = SetIfPositive("V1");
            item.V2Value = SetIfPositive("V2");
            item.V3Value = SetIfPositive("V3");
            item.V4Value = SetIfPositive("V4");
            item.V5Value = SetIfPositive("V5");
            item.V6Value = SetIfPositive("V6");

            return item;
        }

        private DataItem GetHFMI()
        {
            var leadResults = this.dataManager?.LeadResults?.GetLeadResultObj();
            if (leadResults == null || leadResults.Count == 0)
                return new DataItem("HFMI");

            // Build a case-insensitive lookup of lead name -> hfmi (RAZ)
            var dict = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
            foreach (var lr in leadResults)
            {
                if (lr == null || string.IsNullOrWhiteSpace(lr.Name)) continue;
                var key = lr.Name.Trim();
                if (!dict.ContainsKey(key))
                    dict[key] = lr.RAZ;
            }

            string GetVal(string lead) =>
                dict.TryGetValue(lead, out var v) ? v.ToString(CultureInfo.InvariantCulture) : string.Empty;

            var item = new DataItem("HFMI")
            {
                IValue = GetVal("I"),
                IiValue = GetVal("II"),
                IiiValue = GetVal("III"),
                AvrValue = GetVal("aVR"),
                AvlValue = GetVal("aVL"),
                AvfValue = GetVal("aVF"),
                V1Value = GetVal("V1"),
                V2Value = GetVal("V2"),
                V3Value = GetVal("V3"),
                V4Value = GetVal("V4"),
                V5Value = GetVal("V5"),
                V6Value = GetVal("V6")
            };

            return item;
        }

        // Optional helper, adjust _adviceForm to your field name.
        private bool TryGetAdviceState(out AdviceFormState state)
        {
            state = null;
            if (adviceForm != null && !adviceForm.IsDisposed && adviceForm.Tag is AdviceFormState s)
            {
                state = s;
                return true;
            }
            return false;
        }

        // Clears all checkboxes and removes their lines from the conclusion textbox.
        public void ClearAllAdviceChecks()
        {
            if (!TryGetAdviceState(out var state)) return;

            state.Grid.SuspendLayout();
            try
            {
                foreach (DataGridViewRow row in state.Grid.Rows)
                {
                    if (row.IsNewRow) continue;

                    // Was it checked?
                    var v = row.Cells["colSelected"].Value;
                    bool wasChecked = v != null && v != DBNull.Value && Convert.ToBoolean(v);

                    if (wasChecked)
                    {
                        // Uncheck
                        row.Cells["colSelected"].Value = false;

                        // Remove its description line from the conclusion
                        var desc = Convert.ToString(row.Cells["colDesc"].Value)?.Trim();
                        if (!string.IsNullOrWhiteSpace(desc))
                            RemoveLineFromConclusion(desc);
                    }
                }

                // Ensure UI reflects changes
                state.Binding.ResetBindings(false);
            }
            finally
            {
                state.Grid.ResumeLayout();
            }
        }

        protected void SetTextSilently(TextBox box, string value)
        {
            _suspendEvents = true;
            box.Text = value;
            _suspendEvents = false;
        }

        private void Radio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;
            // A format without the 心肌缺血程度 choice keeps its radios unseen; checking one must not
            // write its line into the conclusion.
            if (rb.Parent == riskLevelOptions && !HasRiskLevel) return;

            // ST-analysis group
            if (rb == rbPositive)
            {
                _data.ECGFlag = "Positive";
                SetTextSilently(txtSTAnalysisRemark, "阳性");
                _data.ECGAnalysisResult = "阳性";
            }
            else if (rb == rbNegative)
            {
                _data.ECGFlag = "Negative";
                SetTextSilently(txtSTAnalysisRemark, "阴性");
                _data.ECGAnalysisResult = "阴性";
            }
            else if (rb == rbSuspectedPositive)
            {
                _data.ECGFlag = "SuspectedNegative";
                SetTextSilently(txtSTAnalysisRemark, "可疑阳性");
                _data.ECGAnalysisResult = "可疑阳性";
            }
            // risk-level group
            else if (rb == rbLowRisk) _data.RiskLevel = "LowRisk";
            else if (rb == rbRiskExists) _data.RiskLevel = "RiskExists";
            else if (rb == rbMediumRisk) _data.RiskLevel = "MediumRisk";
            else if (rb == rbHighRisk) _data.RiskLevel = "HighRisk";
            else if (rb == rbExtremelyHighRisk) _data.RiskLevel = "ExtremelyHighRisk";

            if (rb.Parent == riskLevelOptions)
            {
                // Only the risk line changes. The whole conclusion used to be replaced and every
                // ticked suggestion unticked, so choosing (or changing) the level after picking
                // suggestions threw them away.
                string remark = ReplaceRiskLine(finalAnalysisConclusion.Text, RISK_LEVEL_TITLE + "：" + rb.Text);
                SetTextSilently(finalAnalysisConclusion, remark);
                _data.FinalAnalysisConclusion = remark;
            }
        }

        // A whole risk sentence: the current prefix (心肌缺血程度), 高频QRS分析结论 (also with spaces) or
        // the one used before 2026-10-29 (高频QRS静息检测报告), a full-width or ASCII colon, and
        // one of the five levels, in today's words or those used before 2026-11-05 - e.g.
        // "高频QRS静息检测报告：中风险". 心肌缺血 comes after the longer levels that end in it.
        private static readonly Regex RiskLinePattern = new Regex(
            @"(?:心肌缺血程度|高频QRS静息检测报告|高频\s*QRS\s*分析结论)\s*[：:]\s*" +
            "(?:阴性|疑似存在心肌缺血|较严重心肌缺血|严重心肌缺血|心肌缺血|低风险|存在风险|中风险|高风险|极高风险)");

        // All five radios and their counts in one panel: radios exclude each other only within
        // one parent. A click on a count picks its radio.
        private TableLayoutPanel CreateRiskOptions(RadioButton[] radios, string[] leadCounts)
        {
            var panel = new TableLayoutPanel
            {
                Name = "riskLevelOptions", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = radios.Length, RowCount = 2, Margin = Padding.Empty, Anchor = AnchorStyles.Left
            };
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.SuspendLayout();
            for (int i = 0; i < radios.Length; i++)
            {
                RadioButton radio = radios[i];
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                radio.AutoSize = true;
                radio.Margin = new Padding(0, 6, 20, 0);
                radio.Cursor = Cursors.Hand;
                radio.Click += (s, e) => PinRiskNote();
                var count = new Label
                {
                    Text = leadCounts[i], AutoSize = true, Anchor = AnchorStyles.None, Cursor = Cursors.Hand,
                    ForeColor = PrintFormStyle.Muted, Margin = new Padding(0, 0, 20, 4)
                };
                count.Click += (s, e) =>
                {
                    radio.Checked = true;
                    PinRiskNote();
                };
                foreach (Control control in new Control[] { radio, count })
                {
                    control.MouseEnter += (s, e) => lblRiskNote.Visible = true;
                    control.MouseLeave += (s, e) => lblRiskNote.Visible = riskNotePinned;
                }
                panel.Controls.Add(radio, i, 0);
                panel.Controls.Add(count, i, 1);
            }
            panel.ResumeLayout(true);
            return panel;
        }

        // Selects the level the lead table comes to, as RISK_LEAD_NOTE says: each 一级关注 lead counts
        // as one and every two 二级关注 leads as one, rounded up. The operator can still choose
        // another. Nothing is selected without lead results, or when noise may hide the leads
        // that would count (no concerns found, but noisy leads): that is not a finding of 阴性.
        private void CheckRiskLevelFromLeads()
        {
            if (!HasRiskLevel || string.IsNullOrEmpty(LeadConcerns.Summary()))
            {
                return;
            }
            int count = LeadConcerns.PrimaryLeads().Count + (LeadConcerns.SecondaryLeads().Count + 1) / 2;
            if (count == 0 && LeadConcerns.NoisyLeads().Count > 0)
            {
                return;
            }
            RadioButton level = count == 0 ? rbLowRisk
                : count <= 2 ? rbRiskExists
                : count <= 4 ? rbMediumRisk
                : count <= 6 ? rbHighRisk
                : rbExtremelyHighRisk;
            level.Checked = true;
        }

        private void PinRiskNote()
        {
            riskNotePinned = true;
            lblRiskNote.Visible = true;
        }

        // The conclusion with its risk sentence set to riskLine. Every whole risk sentence found
        // is replaced in place and everything else is kept; without one, the sentence goes on top.
        private static string ReplaceRiskLine(string text, string riskLine)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return riskLine;
            }
            if (RiskLinePattern.IsMatch(text))
            {
                return RiskLinePattern.Replace(text, riskLine);
            }
            return riskLine + Environment.NewLine + text;
        }

        private void RefreshRestingHeartRate()
        {
            int restingHr = 0;
            bool found = false;

            // Build the cache key if patient info is available
            string key = null;
            if (testManager != null && testManager.PatientInfo != null)
                key = $"{testManager.PatientInfo.ID}{testManager.PatientInfo.FirstName}{testManager.PatientInfo.LastName}";

            // 1) Try to get the averaged HR by probing the handler
            if (dataManager != null && dataManager._hRHandler != null && TryGetAverageHR_ByProbing(out float probedHr))
            {
                restingHr = (int)Math.Round(probedHr);
                found = true;

                // Cache it if we have a key
                if (!string.IsNullOrEmpty(key))
                    UpsertHeartRateInCache(key, probedHr);
            }

            // 2) Fallback to cached value if probing failed
            if (!found && !string.IsNullOrEmpty(key) && TryReadHeartRateFromCache(key, out float cachedHr))
            {
                restingHr = (int)Math.Round(cachedHr);
                found = true;
            }

            // 3) Final fallback: original logic from the first 6 values of hRTrend
            if (!found && hRTrend != null && hRTrend.ValData != null && hRTrend.ValData.Length > 0)
            {
                int n = Math.Min(6, hRTrend.ValData.Length);
                double sum = 0;
                int count = 0;

                for (int i = 0; i < n; i++)
                {
                    float v = hRTrend.ValData[i];
                    if (!float.IsNaN(v) && !float.IsInfinity(v))
                    {
                        sum += v;
                        count++;
                    }
                }

                if (count > 0)
                {
                    restingHr = (int)Math.Round(sum / count);
                    found = true;
                }
            }

            // Update model and UI
            _suspendEvents = true;
            if (found)
            {
                _data.RestingHeartRate = restingHr;
                txtRestingHeartRate.Text = restingHr.ToString();
            }
            else
            {
                // No value available; clear or leave as-is depending on your UX preference
                txtRestingHeartRate.Text = string.Empty;
            }
            _suspendEvents = false;
        }

        private void RecalcBMI()
        {
            // Height cm -> m
            if (_data.Height <= 0 || _data.Weight <= 0)
            {
                SetTextSilently(txtBMI, string.Empty);
                _data.BMI = 0;
                return;
            }

            double hMeters = _data.Height / 100.0;
            if (hMeters <= 0)
            {
                SetTextSilently(txtBMI, string.Empty);
                _data.BMI = 0;
                return;
            }

            double bmi = _data.Weight / (hMeters * hMeters);
            _data.BMI = (float)bmi;

            SetTextSilently(txtBMI, bmi.ToString("0.0"));
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (_suspendEvents) return;

            TextBox tb = sender as TextBox;
            if (tb == null) return;

            string txt = tb.Text.Trim();

            if (tb == txtName)
            {
                _data.Name = txt;
            }
            else if (tb == txtGender)
            {
                _data.Gender = txt;
            }
            else if (tb == txtMedName)
            {
                _data.MedName = txt;
                UpdatePrintButtonState();
            }
            else if (tb == txtSTAnalysisRemark)
            {
                _data.ECGAnalysisResult = txt;
            }
            else if (tb == txtPositiveCritical)
            {
                _data.QRSAnalysisResult = txt;
            }
            else if (tb == finalAnalysisConclusion)
            {
                _data.FinalAnalysisConclusion = txt;
            }
            else if (tb == txtAge)
            {
                if (int.TryParse(txt, out int val)) _data.Age = val;
            }
            else if (tb == txtRestingHeartRate)
            {
                if (int.TryParse(txt, out int val)) _data.RestingHeartRate = val;
            }
            else if (tb == txtHighFreqQRSDuration)
            {
                if (int.TryParse(txt, out int val)) _data.HighFreqQRSDuration = val;
            }
            else if (tb == txtHeight)
            {
                if (float.TryParse(txt, out float val)) { _data.Height = val; RecalcBMI(); }
            }
            else if (tb == txtWeight)
            {
                if (float.TryParse(txt, out float val)) { _data.Weight = val; RecalcBMI(); }
            }
            // New voltage summary fields: store as text for now; you’ll calculate later
            else if (tb == txtPeakVoltageMax)
            {
                _data.PeakVoltageMax = txt;
            }
            else if (tb == txtPeakVoltageMin)
            {
                _data.PeakVoltageMin = txt;
            }
            else if (tb == txtPeakVoltageAvg12)
            {
                _data.PeakVoltageAvg12 = txt;
            }
            else if (tb == txtPeakVoltageAvgLimb)
            {
                _data.PeakVoltageAvgLimb = txt;
            }
            else if (tb == txtPeakVoltageAvgChest)
            {
                _data.PeakVoltageAvgChest = txt;
            }
            else if (tb == txtVoltageRatioLimbChest)
            {
                _data.VoltageRatioLimbChest = txt;
            } else if(tb == finalAnalysisConclusion)
            {
                _data.FinalAnalysisConclusion = txt;
            }
        }

        // The waveform names when the launcher's user.db has no list (设置 → 静息波形管理):
        // the shapes the row used to cycle through.
        private static readonly string[] _waveCycle =
        {
            CurveShape.单峰.ToLocalizedString(),
            CurveShape.双峰.ToLocalizedString(),
            CurveShape.三峰.ToLocalizedString(),
            CurveShape.多峰.ToLocalizedString(),
            CurveShape.平直.ToLocalizedString(),
            CurveShape.拖尾.ToLocalizedString()
        };

        private void DgvIndicators_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;

            var rowItem = dataSource[e.RowIndex];
            if (!string.Equals(rowItem.Name, "高频QRS波形", StringComparison.Ordinal)) return;

            // A dropdown of the waveform names under the cell; the pick is written below.
            int rowIndex = e.RowIndex, columnIndex = e.ColumnIndex;
            WaveformPicker.Show(dgvIndicators, rowIndex, columnIndex,
                WaveformCatalog.Load(WaveformCatalog.REST, _waveCycle),
                next => SetWaveform(rowItem, rowIndex, columnIndex, next));
        }

        private void SetWaveform(DataItem rowItem, int rowIndex, int columnIndex, string next)
        {
            DataGridViewCell cell = dgvIndicators.Rows[rowIndex].Cells[columnIndex];

            cell.Value = next;

            string colName = dgvIndicators.Columns[columnIndex].Name;
            switch (colName)
            {
                case "I": rowItem.IValue = next; break;
                case "II": rowItem.IiValue = next; break;
                case "III": rowItem.IiiValue = next; break;
                case "aVR": rowItem.AvrValue = next; break;
                case "aVL": rowItem.AvlValue = next; break;
                case "aVF": rowItem.AvfValue = next; break;
                case "V1": rowItem.V1Value = next; break;
                case "V2": rowItem.V2Value = next; break;
                case "V3": rowItem.V3Value = next; break;
                case "V4": rowItem.V4Value = next; break;
                case "V5": rowItem.V5Value = next; break;
                case "V6": rowItem.V6Value = next; break;
            }

            dgvIndicators.Refresh();
        }

        private float GetAverageHR_ByProbing(int startIndex = 0, int maxScan = 100)
        {
            double sum = 0;
            int count = 0;

            for (int i = startIndex; i < startIndex + maxScan; i++)
            {
                try
                {
                    float v = dataManager._hRHandler.GetHRData(i);
                    if (float.IsNaN(v) || float.IsInfinity(v)) continue;
                    if (v == 0f || v < 30f || v > 230f) continue;
                    sum += v;
                    count++;
                }
                catch (IndexOutOfRangeException)
                {
                    break;
                }
                catch (ArgumentOutOfRangeException)
                {
                    break;
                }
            }

            return count == 0 ? 0f : (float)(sum / count);
        }

        private async void RestMedicalAnalysisForm_Shown(object sender, EventArgs e)
        {
            try
            {
                ReportFormatState format = await _reportFormatTask;
                if (IsDisposed || Disposing) return;
                CompleteReportInitialization(format);
                BeginApplyMainWindowExam();
            }
            catch (Exception ex)
            {
                _log.Error("Report initialization failed", ex);
                if (!IsDisposed && !Disposing)
                    lblEnsStatus.Text = "报告初始化失败，请关闭后重试。";
            }
        }

        // Everything the form shows except the ENS values. Shared by the dialog and the
        // headless AutoPrint / ExportReport paths.
        private void LoadFormData()
        {
            testManager = TestManager.GetInstance();
            dataManager = DataManager.GetInstance();
            
            // Rebuilt for every report: the cache holds the envelopes of the test loaded when it
            // was built, and PrintPlugin stays loaded for the life of the process, so a cache
            // kept from an earlier report printed that test's peak voltages and wave shapes
            // for every test opened after it.
            EcgEnvCache.Reinitialize(dataManager);

            PopulatePatientInfo(testManager.PatientInfo);
            PopulateDataSource(ref this.dataSource);
            dgvIndicators.DataSource = this.dataSource;
            
            RefreshQrsDuration();
            RefreshRestingHeartRate();
            RefreshPeakVoltageMax();
            RefreshPeakVoltageMin();
            RefeshVoltageMaxAvg12();
            RefreshVoltageAvgLimb();
            RefreshVoltageAvgChest();
            RefreshVoltageRatioLimbChest();
            CheckRiskLevelFromLeads();
            FillExamInfoFromTest();
            // The 指标 texts are in now: their width is that column's natural width.
            StretchIndicatorColumns();
        }

        private void PopulatePatientInfo(PatientInfo p)
        {
            if (p == null) return;

            var first = (p.FirstName ?? string.Empty).Trim();
            var last = (p.LastName ?? string.Empty).Trim();

            string fullName;

            // If both names are non-empty and equal (case-insensitive), use just one
            if (!string.IsNullOrEmpty(first) &&
                !string.IsNullOrEmpty(last) &&
                string.Equals(first, last, StringComparison.OrdinalIgnoreCase))
            {
                fullName = first;
            }
            else
            {
                // Build normally, avoiding double spaces
                fullName = string.Join(" ", new[] { first, last }.Where(s => !string.IsNullOrEmpty(s)));
            }

            // Ensure final trim (usually not necessary due to Join/Where, but harmless)
            fullName = fullName.Trim();

            int age = testManager.GetPatientAge();
            string gender = p.IsMale ? "男" : "女";

            txtHeight.Text = p.Height.ToString();
            txtWeight.Text = p.Weight.ToString();

            txtName.Text = fullName;
            txtAge.Text = age.ToString();
            txtGender.Text = gender;

            _data.Name = fullName;
            _data.Age = age;
            _data.Gender = gender;

            // BMI based on provided height/weight
            if (float.TryParse(txtHeight.Text, out float h)) _data.Height = h;
            if (float.TryParse(txtWeight.Text, out float w)) _data.Weight = w;
            RecalcBMI();
        }
        private static bool IsValidHR(float hr) =>
            !(float.IsNaN(hr) || float.IsInfinity(hr)) && hr >= 30f && hr <= 220f;

        // Wrapper: if you already have a float-returning GetAverageHR_ByProbing(), keep it,
        // and use this Try version to validate success/failure.
        private bool TryGetAverageHR_ByProbing(out float heartRate)
        {
            try
            {
                float hr = GetAverageHR_ByProbing(); // your existing method
                if (IsValidHR(hr))
                {
                    heartRate = hr;
                    return true;
                }
            }
            catch
            {
                // ignore and report failure via return value
            }

            heartRate = 0f;
            return false;
        }

        private string GetReportFilePath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string parentDir = Directory.GetParent(Application.StartupPath).FullName;
            string reportsDir = Path.Combine(parentDir, "reports");
            Directory.CreateDirectory(reportsDir); // ensure folder exists
            return Path.Combine(reportsDir, "heart_rate.txt");
        }

        // Read heart rate from "key : value" lines
        private bool TryReadHeartRateFromCache(string key, out float heartRate)
        {
            string path = GetReportFilePath();
            heartRate = 0f;

            if (!File.Exists(path)) return false;

            foreach (var line in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                int idx = line.IndexOf(':');
                if (idx <= 0) continue;

                string k = line.Substring(0, idx).Trim();
                if (!string.Equals(k, key, StringComparison.Ordinal)) continue;

                string v = line.Substring(idx + 1).Trim();
                if (float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) && IsValidHR(parsed))
                {
                    heartRate = parsed;
                    return true;
                }
            }

            return false;
        }

        // Insert or update "key : value" atomically
        private void UpsertHeartRateInCache(string key, float heartRate)
        {
            string path = GetReportFilePath();
            var map = new Dictionary<string, string>(StringComparer.Ordinal);

            // Load existing lines
            if (File.Exists(path))
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    int idx = line.IndexOf(':');
                    if (idx <= 0) continue;

                    string k = line.Substring(0, idx).Trim();
                    string v = line.Substring(idx + 1).Trim();

                    if (!map.ContainsKey(k))
                        map[k] = v;
                }
            }

            // Upsert current value
            map[key] = heartRate.ToString("0.##", CultureInfo.InvariantCulture);

            // Write all lines back
            var lines = map.Select(kvp => $"{kvp.Key} : {kvp.Value}");
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
        private async Task BtnPrint_ClickAsync(object sender, EventArgs e)
        {
            if (!ConfirmUnsignedReport())
            {
                return;
            }
            await RunReportAsync(sender as Button, null);
        }

        // 保存PDF: the same report and the same single print job as 打印, but sent to
        // Windows' "Microsoft Print to PDF" driver into a file chosen by the user.
        private async Task BtnSavePdf_ClickAsync(object sender, EventArgs e)
        {
            if (!ConfirmUnsignedReport())
            {
                return;
            }
            string pdfPath;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "保存PDF报告";
                dialog.Filter = "PDF 文件 (*.pdf)|*.pdf";
                dialog.DefaultExt = "pdf";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.InitialDirectory = GetInitialPdfDir();
                dialog.FileName = GetDefaultPdfFileName();
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                pdfPath = dialog.FileName;
                PdfSaveLocation.Write(BSPAppSettings.GetPropFile(), Path.GetDirectoryName(pdfPath));
            }
            await RunReportAsync(sender as Button, pdfPath);
        }

        // Always builds the Excel report. PRINT_PAGES controls whether its pages
        // are appended to the host form page, for both the printer and PDF export.
        // Returns true when the job succeeded.
        private async Task<bool> RunReportAsync(Button btn, string pdfOutputPath)
        {
            if (!_reportReady || _reportInProgress) return false;
            _reportInProgress = true;
            UpdatePrintButtonState();
            bool savePdf = !string.IsNullOrEmpty(pdfOutputPath);
            _log.Info(savePdf ? $"Save PDF requested: {pdfOutputPath}" : "Print requested");
            if (btn != null)
            {
                btn.Enabled = false;
            }

            try
            {
                string reportsDir = GetReportsDir();

                // The intermediate report carries the same name as the PDF 保存PDF offers,
                // so the two files of one test sit next to each other in ..\reports.
                string outputPath = Path.Combine(reportsDir, GetReportBaseName() + ".xlsx");

                // The report format's writer (template from bsp.properties).
                IRestReportWriter exporter = _reportFactory.CreateWriter(_data, dataSource);

                // Build Excel and, when requested, prepare its PrintDocument in
                // the background to keep the UI responsive.
                ExcelReportPrintDocument reportDocument = await Task.Run(() =>
                {
                    exporter.ExportToExcel(outputPath);
                    return BSPAppSettings.PRINT_PAGES == 1 ? null : exporter.CreatePrintDocument(outputPath);
                });

                // Pass the report's PrintDocument to the host print form, which
                // chains its pages into the same print job — a PDF printer then
                // produces one file instead of two.
                bool sent;
                using (reportDocument)
                {
                    if (savePdf && File.Exists(pdfOutputPath))
                    {
                        File.Delete(pdfOutputPath);   // the dialog already confirmed the overwrite
                    }
                    PrepareHostPage();
                    sent = this._hostPrintForm.Execute(reportDocument, pdfOutputPath);
                }
                if (!savePdf)
                {
                    if (!sent)
                    {
                        MessageBox.Show("打印失败，请检查系统默认打印机是否可用。", "打印失败",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    _log.Info($"Print finished, report: {outputPath}");
                    return true;
                }
                if (!sent)
                {
                    MessageBox.Show($"无法保存PDF：未找到打印机“{PrintForm.PDF_PRINTER_NAME}”，请在 Windows 中启用该功能。",
                                    "保存PDF失败",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return false;
                }
                // The spooler writes the file after Print() returns; wait for it.
                bool written = await Task.Run(() => WaitForFile(pdfOutputPath, TimeSpan.FromSeconds(30)));
                if (!written)
                {
                    _log.Error($"PDF file was not produced: {pdfOutputPath}");
                    MessageBox.Show($"PDF 文件未生成，请检查打印机“{PrintForm.PDF_PRINTER_NAME}”是否可用。",
                                    "保存PDF失败",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return false;
                }
                _log.Info($"PDF saved: {pdfOutputPath}");
                string savedMessage = $"PDF 已保存：\n{pdfOutputPath}";
                try
                {
                    string excelCopy = ExcelCopyChoice.CopyNextToPdf(chkSaveExcel, outputPath, pdfOutputPath);
                    if (excelCopy != null)
                    {
                        savedMessage += $"\n\nExcel 已保存：\n{excelCopy}";
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("Saving the Excel report with the PDF failed", ex);
                    MessageBox.Show($"PDF 已保存，但Excel报告保存失败：\n{ex.Message}",
                                    "保存Excel失败",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
                MessageBox.Show(savedMessage,
                                "保存PDF",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                _log.Error(savePdf ? "Save PDF failed" : "Print failed", ex);
                MessageBox.Show((savePdf ? "保存PDF报告时出错:\n" : "导出/打印报告时出错:\n") + ex.Message,
                                "错误",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                _reportInProgress = false;
                if (!IsDisposed && !Disposing)
                {
                    ApplyDeferredMainWindowExam();
                    UpdatePrintButtonState();
                }
            }
        }

        // Waits until the PDF driver has finished writing the file: it exists,
        // is non-empty, its size has stopped changing and the spooler has
        // released it (it stays locked for a moment after Print() returns).
        private static bool WaitForFile(string path, TimeSpan timeout)
        {
            DateTime deadline = DateTime.Now + timeout;
            long lastLength = -1;
            while (DateTime.Now < deadline)
            {
                if (File.Exists(path))
                {
                    long length = new FileInfo(path).Length;
                    if (length > 0 && length == lastLength && IsFileReleased(path))
                    {
                        return true;
                    }
                    lastLength = length;
                }
                System.Threading.Thread.Sleep(500);
            }
            return false;
        }

        private static bool IsFileReleased(string path)
        {
            try
            {
                using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    return true;
                }
            }
            catch (IOException)
            {
                return false;
            }
        }

        // Where the 保存PDF dialog opens: the folder the user saved to last time, or
        // ..\reports when nothing is recorded yet or that folder has since gone away.
        private static string GetInitialPdfDir()
        {
            return PdfSaveLocation.Read(BSPAppSettings.GetPropFile()) ?? GetReportsDir();
        }

        // The report folder: REPORT_DIRECTORY, else ..\reports next to the exe folder (created on demand).
        private static string GetReportsDir()
        {
            return ReportDirectory.Get();
        }

        private static string GetDefaultPdfFileName()
        {
            return GetReportBaseName() + ".pdf";
        }

        // Name shared by the generated Excel report and the default 保存PDF file: the analyzed
        // recording's own file name plus a "-R" (rest) marker - "朱元洪-20260726-143830-男-56岁.XML"
        // gives "朱元洪-20260726-143830-男-56岁-R". Falls back to the patient-based report name when
        // no source file is known (the recording name comes off disk, so it needs no sanitizing).
        private static string GetReportBaseName()
        {
            string baseName = TestManager.GetInstance().CurrentTestBaseName;
            if (string.IsNullOrWhiteSpace(baseName))
            {
                baseName = GetPatientFileBaseName();
            }
            return baseName + "-R";
        }

        // "<name>_<id part>" with invalid file-name characters replaced, as used for the report files.
        private static string GetPatientFileBaseName()
        {
            TestManager tm = TestManager.GetInstance();
            string patientIdPart = tm.PatientInfo.Id.Split(new char[] { '.' })[1];
            string baseFileName = $"{tm.PatientInfo.FirstName}_{patientIdPart}";
            return new string(baseFileName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void RefreshQrsDuration()
        {
            if (testManager == null) return;

            int dur = testManager.GetQRSDuration();
            _data.HighFreqQRSDuration = dur;

            _suspendEvents = true;
            txtHighFreqQRSDuration.Text = dur.ToString();
            _suspendEvents = false;
        }

        private void RefreshPeakVoltageMax()
        {
            var cache = EcgEnvCache.Instance;
            _data.PeakVoltageMax = cache.GetMaxOfMaxes().ToString("0.00");
            _suspendEvents = true;
            txtPeakVoltageMax.Text = _data.PeakVoltageMax;
            _suspendEvents = false;
        }

        private void RefreshPeakVoltageMin()
        {
            var cache = EcgEnvCache.Instance;
            _data.PeakVoltageMin = cache.GetMinOfMaxes().ToString("0.00");
            _suspendEvents = true;
            txtPeakVoltageMin.Text = _data.PeakVoltageMin;
            _suspendEvents = false;
        }

        private void RefeshVoltageMaxAvg12()
        {
            var cache = EcgEnvCache.Instance;
            _data.PeakVoltageAvg12 = cache.GetAverageOfMaxes().ToString("0.00");
            _suspendEvents = true;
            txtPeakVoltageAvg12.Text = _data.PeakVoltageAvg12;
            _suspendEvents = false;
        }

        private void RefreshVoltageAvgLimb()
        {
            var cache = EcgEnvCache.Instance;
            _data.PeakVoltageAvgLimb = cache.GetAverageOfMaxesLimb().ToString("0.00");
            _suspendEvents = true;
            txtPeakVoltageAvgLimb.Text = _data.PeakVoltageAvgLimb;
            _suspendEvents = false;
        }

        private void RefreshVoltageRatioLimbChest()
        {
            var cache = EcgEnvCache.Instance;
            float ratio = cache.GetAverageOfMaxesLimb() / cache.GetAverageOfMaxesChest();
            _data.VoltageRatioLimbChest = ratio.ToString("0.00");
            _suspendEvents = true;
            txtVoltageRatioLimbChest.Text = _data.VoltageRatioLimbChest;
            _suspendEvents = false;
        }

        private void RefreshVoltageAvgChest()
        {
            var cache = EcgEnvCache.Instance;
            _data.PeakVoltageAvgChest = cache.GetAverageOfMaxesChest().ToString("0.00");
            _suspendEvents = true;
            txtPeakVoltageAvgChest.Text = _data.PeakVoltageAvgChest;
            _suspendEvents = false;
        }

        private void RefreshPositiveCriticalLeads()
        {
            string positiveLeads = GetPositiveAndSignificantReductionLeads();
            _data.QRSAnalysisResult = positiveLeads;

            _suspendEvents = true;
            txtPositiveCritical.Text = positiveLeads;
            _suspendEvents = false;
        }

        private string GetPositiveAndSignificantReductionLeads()
        {

            return string.Join(" ; ");
        }
        // Headless 保存PDF for HyperQReportRestCli. The form is never shown: like AutoPrint, the
        // load logic runs by hand, so the report carries exactly what the dialog would open
        // with. The Excel report is written to excelOutputPath and, unless pdfOutputPath is
        // null, the same single print job as 保存PDF - summary page followed by the rendered
        // report pages when PRINT_PAGES is 2 - goes into that PDF. Existing output
        // files are replaced. Errors are thrown rather than shown; returns false
        // when the PDF printer is missing or the spooler never produced the file.
        public bool ExportReport(string excelOutputPath, string pdfOutputPath)
        {
            _log.Info($"ExportReport started, Excel: {excelOutputPath}, PDF: {pdfOutputPath ?? "(none)"}");
            EnsureReportInitialized();
            WaitForMainWindowExam();

            IRestReportWriter exporter = _reportFactory.CreateWriter(_data, dataSource);
            if (File.Exists(excelOutputPath))
            {
                File.Delete(excelOutputPath);
            }
            exporter.ExportToExcel(excelOutputPath);
            if (string.IsNullOrEmpty(pdfOutputPath))
            {
                return true;
            }

            bool sent;
            using (ExcelReportPrintDocument reportDocument = BSPAppSettings.PRINT_PAGES == 1 ? null : exporter.CreatePrintDocument(excelOutputPath))
            {
                if (File.Exists(pdfOutputPath))
                {
                    File.Delete(pdfOutputPath);
                }
                PrepareHostPage();
                sent = _hostPrintForm.Execute(reportDocument, pdfOutputPath);
            }
            if (!sent)
            {
                _log.Error($"PDF not sent to '{PrintForm.PDF_PRINTER_NAME}': {pdfOutputPath}");
                return false;
            }
            // The spooler writes the file after Print() returns; wait for it.
            if (!WaitForFile(pdfOutputPath, TimeSpan.FromSeconds(60)))
            {
                _log.Error($"PDF file was not produced: {pdfOutputPath}");
                return false;
            }
            _log.Info($"ExportReport finished, PDF saved: {pdfOutputPath}");
            return true;
        }

        public void AutoPrint()
        {
            // No dialog/message loop: use the same template task, and wait for the main
            // window's ENS lookup, since nothing can fill those values in afterwards.
            EnsureReportInitialized();
            WaitForMainWindowExam();

            try
            {
                // 2. The report folder (REPORT_DIRECTORY, else ..\reports)
                string reportsDir = ReportDirectory.Get();

                // 3. Build the output file name
                string timeStamp = testManager?.AnalysisTestInfo != null
                    ? testManager.AnalysisTestInfo.StartTime.ToString("yyyyMMdd_HHmmss")
                    : DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string safeName = string.IsNullOrWhiteSpace(_data.Name)
                    ? "报告"
                    : new string(_data.Name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());

                string outputPath = Path.Combine(reportsDir, $"{safeName}_{timeStamp}.xlsx");

                // 4. Create the report format's writer and export
                IRestReportWriter exporter = _reportFactory.CreateWriter(_data, dataSource);

                if (File.Exists(outputPath))
                {
                    try
                    {
                        File.Delete(outputPath);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"无法删除已存在的报告文件 (Failed to delete existing report): {ex.Message}");
                        return; // Abort printing
                    }
                }

                // 5. Always export Excel; append its pages to the host print job
                // only when PRINT_PAGES is 2, as with the 打印 button.
                ExcelReportPrintDocument reportDocument = null;
                try
                {
                    exporter.ExportToExcel(outputPath);
                    if (BSPAppSettings.PRINT_PAGES != 1)
                    {
                        reportDocument = exporter.CreatePrintDocument(outputPath);
                    }
                }
                catch (Exception renderEx)
                {
                    // Fall through with a null document so at least the host
                    // form page still prints.
                    Console.WriteLine($"Report render failed (Excel report pages skipped): {renderEx.Message}");
                }

                using (reportDocument)
                {
                    PrepareHostPage();
                    if (this._hostPrintForm != null)
                    {
                        this._hostPrintForm.Execute(reportDocument); // Silent print to the chosen printer
                    }
                    else if (reportDocument != null)
                    {
                        reportDocument.Print(); // no host job to chain into
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error silently instead of blocking the thread with a MessageBox
                Console.WriteLine($"AutoPrint failed: {ex.Message}");
            }
        }
    }

    // Data model class
    public class RestPatientData
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        // Removed: TargetHeartRate, MaxHeartRate, MaxHeartRateRatio, MaxVoltage, ExerciseDuration, MinInitVoltage
        public int RestingHeartRate { get; set; }
        public int HighFreqQRSDuration { get; set; }

        public string ECGAnalysisResult { get; set; }
        public string QRSAnalysisResult { get; set; }
        public string RiskLevel { get; set; }
        public string MedName { get; set; }
        public string ECGFlag { get; set; }
        public string FinalAnalysisConclusion { get; set; }

        public float Height { get; set; }
        public float Weight { get; set; }
        public float BMI { get; set; }

        // The launcher's logged-in user (LoginSession) and that user's signature (JPEG), printed
        // in place of the 检查医生 name; null when nobody is logged in or the user has none.
        public string SignedBy { get; set; }
        public byte[] SignatureImage { get; set; }

        // Rprint_WH: 建议, and the signature of the user picked as 操作人员 (PNG or JPEG from the
        // launcher's user list), printed in place of that name; null when there is none.
        public string Recommendations { get; set; }
        public byte[] OperatorSignatureImage { get; set; }

        // New voltage summary fields: store as string for flexible formatting
        public string PeakVoltageMax { get; set; }
        public string PeakVoltageMin { get; set; }
        public string PeakVoltageAvg12 { get; set; }
        public string PeakVoltageAvgLimb { get; set; }
        public string PeakVoltageAvgChest { get; set; }
        public string VoltageRatioLimbChest { get; set; }
        public string EcgReport { get; set; }

        // 检查信息 - 医院名称, 申请科室, 门诊号, ... - as shown and edited on the form.
        private readonly Dictionary<ExamInfoField, string> _examInfo = new Dictionary<ExamInfoField, string>();

        /// <summary>The value of an exam-information field; empty when it has none.</summary>
        public string GetExamInfo(ExamInfoField field)
        {
            string value;
            return _examInfo.TryGetValue(field, out value) && value != null ? value : string.Empty;
        }

        public void SetExamInfo(ExamInfoField field, string value)
        {
            _examInfo[field] = (value ?? string.Empty).Trim();
        }
    }
}

