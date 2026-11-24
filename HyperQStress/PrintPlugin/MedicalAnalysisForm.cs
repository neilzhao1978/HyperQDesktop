using GemBox.Spreadsheet;
using GUIUtils;
using HyperQAnalysis;
using HyperQAnalysis.Printouts;
using HyperQAnalysis.Settings;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Persistence.DataObj;
using PrintPlugin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static PrintPlugin.StressExcelReportImporter;
using static PrintPlugin.Util;

namespace PrintPlugin
{
    public partial class MedicalAnalysisForm : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(MedicalAnalysisForm));

        // Form controls (as before)
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtGender;
        private TextBox txtTargetHeartRate;
        private TextBox txtMaxHeartRate;
        private TextBox txtMaxHeartRateRatio;
        private TextBox txtMaxVoltage;
        private TextBox txtRestingHeartRate;
        private TextBox txtHighFreqQRSDuration;
        private TextBox txtExerciseDuration;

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
        private TextBox txtMinInitVotage;

        private TableLayoutPanel grpRiskLevel;
        private Label lblRiskLevel;
        private RadioButton rbLowRisk;
        private RadioButton rbRiskExists;
        private RadioButton rbMediumRisk;
        private RadioButton rbHighRisk;
        private RadioButton rbExtremelyHighRisk;

        private RadioButton rbMedYes;
        private RadioButton rbMedNo;
        private Label lblMedRequired;

        private Button btnPrint;
        private Button btnSavePdf;
        private Button btnClose;

        // Layout (InitializeComponent), in the style of the launcher's settings dialog
        // (PrintFormStyle): the title band; cards on the left - 患者信息, 检测指标, the lead
        // table, ST, risk - and on the right 检查信息 (ExamInfo.cs) above the QRS card; the
        // button bar along the bottom. The cards scroll when the screen is too small for them.
        private const string RISK_LEVEL_TITLE = "心肌缺血程度";           // the remark's prefix, as printed
        private const string RISK_CARD_TITLE = "心肌缺血程度";            // the card around it
        // Shown while the mouse is over the options, and for good once one has been clicked.
        private const string RISK_LEAD_NOTE = "注：2条临界导联折算为1条阳性导联，取大优先（如1-2条临界都折算为1条阳性）";
        private const string ST_CARD_TITLE = "运动负荷试验结论";
        private const string QRS_CARD_TITLE = "高频QRS分析结论";
        private const int EXAM_INFO_COLUMN_WIDTH = 300;
        private const int LEAD_COLUMN_WIDTH = 40;
        private TableLayoutPanel examInfoColumn;    // right column: 检查信息 (row 0), QRS card (row 1), 签名 (row 2)
        private TableLayoutPanel riskLevelOptions;  // the risk radio group, with the lead count under each
        private Label lblRiskNote;
        private bool riskNotePinned;

        // put with the other fields
        private bool _suspendEvents = false;          // prevents re-entrant TextChanged loops
        private const double TARGET_FACTOR = 0.85;    // 85 %

        private TestManager testManager;
        private DataManager dataManager;
        private HRTrend hRTrend;
        private HQHandler GetHQHandler => dataManager?.HQHandler; // helper for HQHandler access

        private List<DataItem> dataSource = new List<DataItem>();

        // Layout of the report template installed under Templates\ - the cell addresses the
        // exporter writes to and the names of the indicator rows (阳性/临界导联 or
        // 第一/第二等级关注导联). Resolved on load.
        private StressReportTemplate _reportTemplate = StressReportTemplate.Current;

        private readonly PrintForm _hostPrintForm;
        private ComboBox cmbPrinters;          // the printer for 打印 (PrinterChoice)
        private CheckBox chkSaveExcel;         // 保存PDF also saves the Excel report beside the PDF (ExcelCopyChoice)
        private TextBox txtHeight;
        private TextBox txtWeight;

        // Fields
        private Form adviceForm;
        private Button btnShowAdvice; // if you declared it as 'var', make it a field so handlers can access it

        // --- in-memory object updated live ---
        private PatientData _data = new PatientData();

        class AdviceFormState
        {
            public DataTable Table { get; set; }
            public BindingSource Binding { get; set; }
            public DataGridView Grid { get; set; }
        }

        public MedicalAnalysisForm(PrintForm hostPrintForm)
            : this(hostPrintForm, StressReportFactories.FromSettings())
        {
        }

        // The report format's factory makes the form (IStressReportFactory.CreateForm) and
        // hands itself over: template, layout, fields, writer and reader all come from it.
        // A format with its own form derives from this one (MedicalAnalysisFormWH).
        public MedicalAnalysisForm(PrintForm hostPrintForm, IStressReportFactory reportFactory)
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY"); // or your key
            InitializeComponent();
            InitReportFormat(reportFactory);   // the format's layout + its 检查信息 panel
            // Held while the window handles are created, until OnLoad (see PrintFormStyle).
            PrintFormStyle.SuspendLayoutTree(this);
            this.Move += (s, e) => { if (adviceForm?.Visible == true) PositionAdviceFormToRight(); };
            this.Resize += (s, e) => { if (adviceForm?.Visible == true) PositionAdviceFormToRight(); };
            this.Load += new EventHandler(this.MedicalAnalysisForm_Load);

            _hostPrintForm = hostPrintForm;   // keep it for later use

            UpdatePrintButtonState();
        }

        // ---- What a report format's own form (MedicalAnalysisFormWH) changes ----

        /// <summary>
        /// The cards under the lead table. Called from InitializeComponent, before the derived
        /// form's constructor body has run: an override builds its controls here. The standard
        /// form's ST and 心肌缺血程度 cards exist either way (the form's logic uses them); an
        /// override that leaves them out may take their boxes (<see cref="StConclusionBox"/>,
        /// <see cref="FinalConclusionBox"/>) into its own cards.
        /// </summary>
        protected virtual Control[] CreateConclusionCards()
        {
            return new Control[] { grpSTAnalysis, grpRiskLevel };
        }

        /// <summary>阳性 / 阴性 / 可疑阳性 as the first line of the ST conclusion.</summary>
        protected virtual bool HasStResultChoice => true;

        /// <summary>The 心肌缺血程度 choice and its line in the final conclusion.</summary>
        protected virtual bool HasRiskLevel => true;

        /// <summary>The ST conclusion (1、ECG运动负荷试验检测结论), bound to PatientData.STAnalysisResult.</summary>
        protected TextBox StConclusionBox => txtSTAnalysisRemark;

        /// <summary>The final conclusion (2、高频QRS运动负荷试验检测结论), bound to PatientData.FinalAnalysisConclusion.</summary>
        protected TextBox FinalConclusionBox => finalAnalysisConclusion;

        /// <summary>The values the report prints; replaced when a saved report is loaded.</summary>
        protected PatientData ReportData => _data;

        /// <summary>True while the form sets a box itself (SetTextSilently): not an edit.</summary>
        protected bool EventsSuspended => _suspendEvents;

        /// <summary>After the form was filled: from a saved report (true) or from the loaded test.</summary>
        protected virtual void OnFormDataLoaded(bool fromReport)
        {
        }

        // Creating the window handles changes sizes all through the tree; the layout the
        // constructor held back runs once here, at the real sizes, after the Load handler has
        // filled the form.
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
        // a narrower window brings the leads back to LEAD_COLUMN_WIDTH.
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

            // Helper function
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

            // ---- 患者信息: who, and the 48-hour medication ----
            TableLayoutPanel patientFields = PrintFormStyle.CreateFieldGrid("patientFields", 1, 30, 14, 14, 21, 21);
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

            // 48小时内用药 - a choice is required before printing; the name box shows for 是.
            rbMedYes = new RadioButton { Text = "是" };
            rbMedNo = new RadioButton { Text = "否", Checked = false };

            // Wire up CheckedChanged event
            rbMedYes.CheckedChanged += (s, e) =>
            {
                if (rbMedYes.Checked)
                    txtMedName.Visible = true;
            };
            rbMedNo.CheckedChanged += (s, e) =>
            {
                if (rbMedNo.Checked)
                    txtMedName.Visible = false;
            };

            rbMedYes.CheckedChanged += MedRadio_CheckedChanged;
            rbMedNo.CheckedChanged += MedRadio_CheckedChanged;

            txtMedName = new TextBox();
            txtMedName.Visible = false;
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

            // ---- 检测指标: three columns, in the order the report prints them ----
            TableLayoutPanel measurementFields = PrintFormStyle.CreateFieldGrid("measurementFields", 3, 1, 1, 1);
            txtRestingHeartRate = new TextBox();
            Field(measurementFields, 0, 0, "静息心率:", txtRestingHeartRate, "RestingHeartRate");
            txtTargetHeartRate = new TextBox();
            Field(measurementFields, 1, 0, "目标心率:", txtTargetHeartRate, "TargetHeartRate");
            txtMaxHeartRate = new TextBox();
            Field(measurementFields, 2, 0, "最大心率:", txtMaxHeartRate, "MaxHeartRate");

            txtMaxHeartRateRatio = new TextBox();
            Field(measurementFields, 0, 1, "最大心率比值:", txtMaxHeartRateRatio, "MaxHeartRateRatio");
            txtExerciseDuration = new TextBox();
            Field(measurementFields, 1, 1, "运动时长(min):", txtExerciseDuration, "ExerciseDuration");
            txtHighFreqQRSDuration = new TextBox();
            Field(measurementFields, 2, 1, "高频QRS时限(ms):", txtHighFreqQRSDuration, "HighFreqQRSDuration");

            txtMinInitVotage = new TextBox();
            Field(measurementFields, 0, 2, "最小初始电压(μV):", txtMinInitVotage, "MinInitVotage");
            txtMaxVoltage = new TextBox();
            Field(measurementFields, 1, 2, "最大电压(μV):", txtMaxVoltage, "MaxVoltage");

            grpMeasurements = PrintFormStyle.CreateCard(this.Font, "grpMeasurements", "检测指标", measurementFields);

            // ---- 12-lead indicator table (no live binding here) ----
            dgvIndicators = new DataGridView
            {
                Height = 200,
                /* --- new: lock the grid --- */
                ReadOnly = true,                                   // user cannot start editing
                EditMode = DataGridViewEditMode.EditProgrammatically, // F2 / double-click disabled
                /* --------------------------------------------- */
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

            // ---- ST Analysis ----
            rbPositive = new RadioButton { Text = "阳性" };
            rbNegative = new RadioButton { Text = "阴性" };
            rbSuspectedPositive = new RadioButton { Text = "可疑阳性" };
            txtSTAnalysisRemark = new TextBox();
            txtSTAnalysisRemark.Text = "详情参见运动负荷检测报告相关页";
            txtSTAnalysisRemark.Multiline = true;
            txtSTAnalysisRemark.ScrollBars = ScrollBars.Vertical;
            txtSTAnalysisRemark.Height = 52;
            Wire(txtSTAnalysisRemark, "STAnalysisResult");
            PrintFormStyle.StyleTextBox(txtSTAnalysisRemark);
            grpSTAnalysis = PrintFormStyle.CreateCard(this.Font, "grpSTAnalysis", ST_CARD_TITLE,
                PrintFormStyle.CreateStack("stAnalysis",
                    PrintFormStyle.CreateOptions("stAnalysisOptions", rbPositive, rbNegative, rbSuspectedPositive),
                    txtSTAnalysisRemark));

            // hook to your existing handler
            rbPositive.CheckedChanged += Radio_CheckedChanged;
            rbNegative.CheckedChanged += Radio_CheckedChanged;
            rbSuspectedPositive.CheckedChanged += Radio_CheckedChanged;

            // ---- QRS Analysis (right column, under 检查信息) ----
            TableLayoutPanel qrsFields = PrintFormStyle.CreateFieldGrid("qrsFields", 1, 100);
            // Up to all 12 leads do not fit on one line of this narrow column, so the box wraps
            // and its row takes the box's height (three lines).
            txtPositiveCritical = new TextBox { Multiline = true, Height = this.Font.Height * 3 + 8 };
            Field(qrsFields, 0, 0, "阳性/临界导联:", txtPositiveCritical, "QRSAnalysisResult");
            qrsFields.RowStyles[0] = new RowStyle(SizeType.AutoSize);
            grpQRSAnalysis = PrintFormStyle.CreateCard(this.Font, "grpQRSAnalysis", QRS_CARD_TITLE, qrsFields);

            // ---- Risk Level group ----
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

            // hook to existing handler
            rbLowRisk.CheckedChanged += Radio_CheckedChanged;
            rbRiskExists.CheckedChanged += Radio_CheckedChanged;
            rbMediumRisk.CheckedChanged += Radio_CheckedChanged;
            rbHighRisk.CheckedChanged += Radio_CheckedChanged;
            rbExtremelyHighRisk.CheckedChanged += Radio_CheckedChanged;

            // ---- The two columns of cards, scrolling between the title band and the button bar ----
            // The conclusion cards are the format's (CreateConclusionCards): ST + 心肌缺血程度 here.
            TableLayoutPanel leftColumn = PrintFormStyle.CreateStack("leftColumn",
                new Control[] { grpPatientInfo, grpMeasurements, grpIndicators }.Concat(CreateConclusionCards()).ToArray());
            leftColumn.Margin = new Padding(0, 0, PrintFormStyle.CardGap, 0);

            // Top down: 检查信息 (row 0, put in by InitReportFormat), the 高频QRS分析结论 card and
            // the 签名 card (row 2, InitReportFormat), so that the signature shows without
            // scrolling; the room left over (row 3) stays empty.
            examInfoColumn = new TableLayoutPanel
            {
                Name = "examInfoColumn", Dock = DockStyle.Fill,
                ColumnCount = 1, RowCount = 4, Margin = Padding.Empty
            };
            examInfoColumn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            examInfoColumn.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            examInfoColumn.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            examInfoColumn.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            examInfoColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            examInfoColumn.Controls.Add(grpQRSAnalysis, 0, 1);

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
                Name = "contentScroll", Dock = DockStyle.Fill, AutoScroll = true,
                Padding = new Padding(16, 12, 16, 12), Margin = Padding.Empty
            };
            scroll.Controls.Add(columns);

            // ---- Button bar: printer choice on the left, actions on the right ----
            Label chooseDefaultPrinter = new Label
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
            footer.Controls.Add(chooseDefaultPrinter, 0, 0);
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
                "运动负荷高频QRS检测报告：核对检测数据与检查信息，然后打印或保存PDF。"), 0, 0);
            layout.Controls.Add(scroll, 0, 1);
            layout.Controls.Add(footer, 0, 2);
            layout.ResumeLayout(true);
            this.Controls.Add(layout);
            this.CancelButton = btnClose;
            PrintFormStyle.FitToScreen(this);
            this.ResumeLayout(false);
        }

        // Enables/disables the Print button depending on whether either
        // “是” or “否” has been chosen
        private void UpdatePrintButtonState()
        {
            UpdateMedicationHint();
            if (_ensLoading)
            {
                // Wait for the ENS values, or the report would go out without them.
                btnPrint.Enabled = false;
            }
            else if (rbMedYes.Checked)
            {
                // “是” → must supply a drug name
                btnPrint.Enabled = !string.IsNullOrWhiteSpace(txtMedName.Text);
            }
            else if (rbMedNo.Checked)
            {
                // “否” → always ok
                btnPrint.Enabled = true;
            }
            else
            {
                // Neither option chosen yet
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

        // Handles both radio buttons
        private void MedRadio_CheckedChanged(object sender, EventArgs e)
        {
            // Show / hide the medication-name textbox
            txtMedName.Visible = rbMedYes.Checked;

            // 否 prints no medication, even when a name was typed (or prefilled from ENS)
            // before; 是 prints what the box holds.
            _data.MedName = rbMedYes.Checked ? txtMedName.Text.Trim() : string.Empty;

            // Re-evaluate the Print button state
            UpdatePrintButtonState();
        }

        private void PopulateDataSource(ref List<DataItem> dataSource)
        {
            // Both templates get the same first two rows: 阳性导联 (RMS status Positive) and
            // 临界导联 (BSPGraph.SignificantReductionLeads). The graded template merely prints
            // them under its own labels (第一/第二等级关注导联), so the rows are named after the
            // installed template and the grid keeps matching the printout.
            DataItem positiveLeads = GetPositiveLeadNames();
            DataItem significantLeads = GetSignificantLeadNames();
            positiveLeads.Name = _reportTemplate.IndicatorNames[0];
            significantLeads.Name = _reportTemplate.IndicatorNames[1];
            dataSource.Add(positiveLeads);
            dataSource.Add(significantLeads);

            dataSource.Add(GetWaveType());
            dataSource.Add(GetRelativeDecrease());
            dataSource.Add(GetAbsoluteDescrease());
            dataSource.Add(GetInitVoltage());
            //dataSource.Add(GetMaxVoltage());
            dataSource.Add(GetNoisyLeadNames());

        }

        /// <summary>
        /// Builds a DataItem whose per-lead fields contain the lead name
        /// when that lead’s RMS status is Positive; otherwise the fields
        /// are set to an empty string.
        /// </summary>
        private DataItem GetPositiveLeadNames()
        {
            var dataItem = new DataItem
            {
                Name = "阳性导联"
            };

            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;

            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                bool isPositive = hQHandler.GetRMSStatus(i) == BaseDataHandler.LEAD_STATUS.Positive;
                string value = isPositive ? ((LeadName)i).ToString() : string.Empty;

                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = value; break;
                    case LeadName.II: dataItem.IiValue = value; break;
                    case LeadName.III: dataItem.IiiValue = value; break;
                    case LeadName.aVR: dataItem.AvrValue = value; break;
                    case LeadName.aVL: dataItem.AvlValue = value; break;
                    case LeadName.aVF: dataItem.AvfValue = value; break;
                    case LeadName.V1: dataItem.V1Value = value; break;
                    case LeadName.V2: dataItem.V2Value = value; break;
                    case LeadName.V3: dataItem.V3Value = value; break;
                    case LeadName.V4: dataItem.V4Value = value; break;
                    case LeadName.V5: dataItem.V5Value = value; break;
                    case LeadName.V6: dataItem.V6Value = value; break;
                }
            }

            return dataItem;
        }

        private DataItem GetWaveType()
        {
            var dataItem = new DataItem
            {
                Name = "高频QRS时间-强度曲线(波形)"
            };
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;
            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                CurveShape shape = Util.ClassifyShape(hQHandler.GetRMSData(i));
                string value = shape.ToLocalizedString(); // Convert enum to string
                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = value; break;
                    case LeadName.II: dataItem.IiValue = value; break;
                    case LeadName.III: dataItem.IiiValue = value; break;
                    case LeadName.aVR: dataItem.AvrValue = value; break;
                    case LeadName.aVL: dataItem.AvlValue = value; break;
                    case LeadName.aVF: dataItem.AvfValue = value; break;
                    case LeadName.V1: dataItem.V1Value = value; break;
                    case LeadName.V2: dataItem.V2Value = value; break;
                    case LeadName.V3: dataItem.V3Value = value; break;
                    case LeadName.V4: dataItem.V4Value = value; break;
                    case LeadName.V5: dataItem.V5Value = value; break;
                    case LeadName.V6: dataItem.V6Value = value; break;
                }
            }
            return dataItem;
        }

        private DataItem GetAbsoluteDescrease()
        {
            var dataItem = new DataItem
            {
                Name = "绝对下降值(μV)"
            };
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;
            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                string leadName = Util.GetLeadName(i);
                float absoluteDecrease = hQHandler.GetRCQDiff(i);
                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.II: dataItem.IiValue = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.III: dataItem.IiiValue = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.aVR: dataItem.AvrValue = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.aVL: dataItem.AvlValue = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.aVF: dataItem.AvfValue = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.V1: dataItem.V1Value = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.V2: dataItem.V2Value = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.V3: dataItem.V3Value = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.V4: dataItem.V4Value = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.V5: dataItem.V5Value = absoluteDecrease.ToString("0.0"); break;
                    case LeadName.V6: dataItem.V6Value = absoluteDecrease.ToString("0.0"); break;
                }
            }
            return dataItem;
        }

        private DataItem GetRelativeDecrease()
        {
            var dataItem = new DataItem
            {
                Name = "相对下降值(%)"
            };
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;
            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                string leadName = Util.GetLeadName(i);
                float relativeDecrease = hQHandler.GetRCQRel(i);
                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = relativeDecrease.ToString("0.0"); break;
                    case LeadName.II: dataItem.IiValue = relativeDecrease.ToString("0.0"); break;
                    case LeadName.III: dataItem.IiiValue = relativeDecrease.ToString("0.0"); break;
                    case LeadName.aVR: dataItem.AvrValue = relativeDecrease.ToString("0.0"); break;
                    case LeadName.aVL: dataItem.AvlValue = relativeDecrease.ToString("0.0"); break;
                    case LeadName.aVF: dataItem.AvfValue = relativeDecrease.ToString("0.0"); break;
                    case LeadName.V1: dataItem.V1Value = relativeDecrease.ToString("0.0"); break;
                    case LeadName.V2: dataItem.V2Value = relativeDecrease.ToString("0.0"); break;
                    case LeadName.V3: dataItem.V3Value = relativeDecrease.ToString("0.0"); break;
                    case LeadName.V4: dataItem.V4Value = relativeDecrease.ToString("0.0"); break;
                    case LeadName.V5: dataItem.V5Value = relativeDecrease.ToString("0.0"); break;
                    case LeadName.V6: dataItem.V6Value = relativeDecrease.ToString("0.0"); break;
                }
            }
            return dataItem;
        }

        private DataItem GetInitVoltage()
        {
            var dataItem = new DataItem { Name = "初始电压(μV)" };
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;

            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                // ----- extract the first non-NaN value -----
                float initVoltage = float.NaN;
                float[] rms = hQHandler.GetRMSData(i);
                if (rms != null)
                {
                    foreach (float v in rms)
                    {
                        if (!float.IsNaN(v))
                        {
                            initVoltage = v;
                            break;                 // first usable sample found
                        }
                    }
                }

                // ----- convert to display text -----
                string value = float.IsNaN(initVoltage) ? string.Empty
                                                        : initVoltage.ToString("0.0");

                // ----- assign to the right DataItem property -----
                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = value; break;
                    case LeadName.II: dataItem.IiValue = value; break;
                    case LeadName.III: dataItem.IiiValue = value; break;
                    case LeadName.aVR: dataItem.AvrValue = value; break;
                    case LeadName.aVL: dataItem.AvlValue = value; break;
                    case LeadName.aVF: dataItem.AvfValue = value; break;
                    case LeadName.V1: dataItem.V1Value = value; break;
                    case LeadName.V2: dataItem.V2Value = value; break;
                    case LeadName.V3: dataItem.V3Value = value; break;
                    case LeadName.V4: dataItem.V4Value = value; break;
                    case LeadName.V5: dataItem.V5Value = value; break;
                    case LeadName.V6: dataItem.V6Value = value; break;
                }
            }

            return dataItem;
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
            int x = this.Right - 8;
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

            var suggestions = SuggestionCatalog.Load(SuggestionCatalog.STRESS);
            if (suggestions == null)
            {
                LoadAdviceFromExcel(adviceForm);
                return;
            }

            state.Binding.Sort = "";
            foreach (DataGridViewColumn c in state.Grid.Columns)
                c.HeaderCell.SortGlyphDirection = SortOrder.None;

            state.Table.Clear();
            // ECG结论 rows belong to the Sprint_WH form's ECG conclusion list, not to the suggestions.
            foreach (var suggestion in suggestions)
            {
                if (suggestion.Type == SuggestionCatalog.ECG_CONCLUSION_TYPE) continue;
                state.Table.Rows.Add(false, suggestion.Type, suggestion.Description);
            }
            state.Binding.ResetBindings(false);
        }

        private void LoadAdviceFromExcel(Form adviceForm)
        {
            if (!(adviceForm?.Tag is AdviceFormState state)) return;

            var excelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "Sdiagnosis.xlsx");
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

        public void AutoPrint()
        {
            _log.Info("AutoPrint started");

            // Manually run the load logic to populate _data and dataSource because
            // ShowDialog() isn't being called; the ENS values are waited for here, since
            // nothing can fill them in afterwards.
            LoadFormData();
            ApplyEnsExam(WaitForEnsExam());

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

                // 4. Create the report format's writer and set the path
                IStressReportWriter exporter = _reportFactory.CreateWriter(_data, dataSource);
                exporter.OutputPath = outputPath;

                if (File.Exists(outputPath))
                {
                    try
                    {
                        File.Delete(outputPath);
                    }
                    catch (Exception ex)
                    {
                        _log.Error($"无法删除已存在的报告文件 (Failed to delete existing report): {outputPath}", ex);
                        return; // Abort printing
                    }
                }

                // 5. Export the report and render its pages to images, then chain
                // them into the host print job (same single-job flow as the 打印
                // button). Rendering to images also avoids GemBox's direct print
                // path, which fails on machines whose system fonts it cannot
                // parse (e.g. calibrib.ttf).
                ExcelReportPrintDocument reportDocument = null;
                try
                {
                    exporter.ExportToExcel();
                    reportDocument = exporter.CreatePrintDocument(outputPath);
                }
                catch (Exception renderEx)
                {
                    // Fall through with a null document so at least the host
                    // form page still prints.
                    _log.Error("Report render failed (Excel report pages skipped)", renderEx);
                }

                using (reportDocument)
                {
                    PrepareHostPage();
                    if (this._hostPrintForm != null)
                    {
                        this._hostPrintForm.Execute(reportDocument);
                    }
                    else if (reportDocument != null)
                    {
                        reportDocument.Print(); // no host job to chain into
                    }
                }
                _log.Info($"AutoPrint finished, report: {outputPath}");
            }
            catch (Exception ex)
            {
                // Log the error silently instead of blocking the thread with a MessageBox
                _log.Error("AutoPrint failed", ex);
            }
        }

        // Headless 保存PDF for HyperQReportCli. The form is never shown: like AutoPrint, the
        // load logic runs by hand, so the report carries exactly what the dialog would open
        // with (patient data, indicator rows, the PostgreSQL ST remark, or the values of an
        // existing report under ..\reports). The Excel report is written to excelOutputPath
        // and, unless pdfOutputPath is null, the same single print job as 保存PDF - summary
        // page followed by the rendered report pages - goes into that PDF. Existing output
        // files are replaced. Errors are thrown rather than shown; returns false when the
        // PDF printer is missing or the spooler never produced the file.
        public bool ExportReport(string excelOutputPath, string pdfOutputPath)
        {
            _log.Info($"ExportReport started, Excel: {excelOutputPath}, PDF: {pdfOutputPath ?? "(none)"}");
            LoadFormData();
            ApplyEnsExam(WaitForEnsExam());

            IStressReportWriter exporter = _reportFactory.CreateWriter(_data, dataSource);
            exporter.OutputPath = excelOutputPath;
            if (File.Exists(excelOutputPath))
            {
                File.Delete(excelOutputPath);
            }
            exporter.ExportToExcel();
            if (string.IsNullOrEmpty(pdfOutputPath))
            {
                return true;
            }

            bool sent;
            using (ExcelReportPrintDocument reportDocument = exporter.CreatePrintDocument(excelOutputPath))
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

        /// <summary>
        /// Returns a DataItem whose fields hold the maximum non-NaN RMS value
        /// for every lead.  Leads that contain no valid samples are left empty.
        /// </summary>
        private DataItem GetMaxVoltage()
        {
            var dataItem = new DataItem { Name = "最大电压" };
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;

            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                float max = float.NegativeInfinity;
                float[] rms = hQHandler.GetRMSData(i);

                if (rms != null)
                {
                    foreach (float v in rms)
                    {
                        if (!float.IsNaN(v) && v > max)
                            max = v;
                    }
                }

                // prepare display text
                string value = (max == float.NegativeInfinity) ? string.Empty
                                                               : max.ToString("0.0");

                // write into the correct column
                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = value; break;
                    case LeadName.II: dataItem.IiValue = value; break;
                    case LeadName.III: dataItem.IiiValue = value; break;
                    case LeadName.aVR: dataItem.AvrValue = value; break;
                    case LeadName.aVL: dataItem.AvlValue = value; break;
                    case LeadName.aVF: dataItem.AvfValue = value; break;
                    case LeadName.V1: dataItem.V1Value = value; break;
                    case LeadName.V2: dataItem.V2Value = value; break;
                    case LeadName.V3: dataItem.V3Value = value; break;
                    case LeadName.V4: dataItem.V4Value = value; break;
                    case LeadName.V5: dataItem.V5Value = value; break;
                    case LeadName.V6: dataItem.V6Value = value; break;
                }
            }

            return dataItem;
        }

        private DataItem GetNoisyLeadNames()
        {
            var dataItem = new DataItem
            {
                Name = "噪音导联"
            };
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;
            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                bool isNoisy = hQHandler.GetRMSStatus(i) == BaseDataHandler.LEAD_STATUS.Noisy;
                string value = isNoisy ? ((LeadName)i).ToString() : string.Empty;
                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = value; break;
                    case LeadName.II: dataItem.IiValue = value; break;
                    case LeadName.III: dataItem.IiiValue = value; break;
                    case LeadName.aVR: dataItem.AvrValue = value; break;
                    case LeadName.aVL: dataItem.AvlValue = value; break;
                    case LeadName.aVF: dataItem.AvfValue = value; break;
                    case LeadName.V1: dataItem.V1Value = value; break;
                    case LeadName.V2: dataItem.V2Value = value; break;
                    case LeadName.V3: dataItem.V3Value = value; break;
                    case LeadName.V4: dataItem.V4Value = value; break;
                    case LeadName.V5: dataItem.V5Value = value; break;
                    case LeadName.V6: dataItem.V6Value = value; break;
                }
            }
            return dataItem;
        }

        private DataItem GetSignificantLeadNames()
        {
            var dataItem = new DataItem
            {
                Name = "临界导联"
            };
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;
            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                string leadName = Util.GetLeadName(i);
                bool isSignificant = BSPGraph.SignificantReductionLeads.Contains(leadName, StringComparer.OrdinalIgnoreCase);
                string value = isSignificant ? ((LeadName)i).ToString() : string.Empty;
                switch ((LeadName)i)
                {
                    case LeadName.I: dataItem.IValue = value; break;
                    case LeadName.II: dataItem.IiValue = value; break;
                    case LeadName.III: dataItem.IiiValue = value; break;
                    case LeadName.aVR: dataItem.AvrValue = value; break;
                    case LeadName.aVL: dataItem.AvlValue = value; break;
                    case LeadName.aVF: dataItem.AvfValue = value; break;
                    case LeadName.V1: dataItem.V1Value = value; break;
                    case LeadName.V2: dataItem.V2Value = value; break;
                    case LeadName.V3: dataItem.V3Value = value; break;
                    case LeadName.V4: dataItem.V4Value = value; break;
                    case LeadName.V5: dataItem.V5Value = value; break;
                    case LeadName.V6: dataItem.V6Value = value; break;
                }
            }
            return dataItem;
        }

        // Re-use the global _suspendEvents flag to avoid TextChanged recursion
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
            // A format without these choices keeps the radios unseen; checking one (a saved
            // report's words) must not write its line into the conclusions.
            bool stChoice = rb == rbPositive || rb == rbNegative || rb == rbSuspectedPositive;
            if (stChoice ? !HasStResultChoice : !HasRiskLevel) return;

            // ---------- ST-analysis group ----------
            if (rb == rbPositive)
            {
                _data.STFlag = "Positive";
                SetStResult("阳性");
            }
            else if (rb == rbNegative)
            {
                _data.STFlag = "Negative";
                SetStResult("阴性");
            }
            else if (rb == rbSuspectedPositive)
            {
                _data.STFlag = "SuspectedNegative";
                SetStResult("可疑阳性");
            }

            // ---------- risk-level group ----------
            else if (rb == rbLowRisk)
            {
                _data.RiskLevel = "LowRisk";
            }
            else if (rb == rbRiskExists)
            {
                _data.RiskLevel = "RiskExists";
            }
            else if (rb == rbMediumRisk)
            {
                _data.RiskLevel = "MediumRisk";
            }
            else if (rb == rbHighRisk)
            {
                _data.RiskLevel = "HighRisk";
            }
            else if (rb == rbExtremelyHighRisk)
            {
                _data.RiskLevel = "ExtremelyHighRisk";
            }

            // Whichever risk radio just became checked ⇒ set the risk line of the conclusion.
            // Only that line changes: suggestions ticked in first and typed text stay. A conclusion
            // that had no risk line yet (suggestions picked before the level) used to get none.
            if (rb.Parent == riskLevelOptions)      // i.e. came from that group
            {
                string remark = ReplaceLine(finalAnalysisConclusion.Text, RiskLinePattern, RISK_LEVEL_TITLE + "：" + rb.Text);
                SetTextSilently(finalAnalysisConclusion, remark);
                _data.FinalAnalysisConclusion = remark;
            }
        }

        // The risk line, in today's words or those of a report saved before 2026-11-05. 心肌缺血 comes
        // after the longer levels that end in it. Group 1 is the level.
        private static readonly Regex RiskLinePattern = new Regex(
            "(?:" + Regex.Escape(RISK_LEVEL_TITLE) + "|心肌细胞缺血风险等级)：" +
            "(阴性|疑似存在心肌缺血|较严重心肌缺血|严重心肌缺血|心肌缺血|低风险|存在风险|中风险|高风险|极高风险)");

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

        // Selects the level the lead table comes to, as RISK_LEAD_NOTE says: each 阳性 lead counts as
        // one and every two 临界 leads as one, rounded up. The operator can still choose another.
        // Only for a fresh report: a saved one keeps what was chosen. Nothing is selected when noise
        // may hide the leads that would count (no findings, but noisy leads): that is not 阴性.
        private void CheckRiskLevelFromLeads()
        {
            HQHandler handler = GetHQHandler;
            if (handler == null || !HasRiskLevel)
            {
                return;
            }
            int positive = 0;
            int borderline = 0;
            int noisy = 0;
            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                BaseDataHandler.LEAD_STATUS status = handler.GetRMSStatus(i);
                if (status == BaseDataHandler.LEAD_STATUS.Positive)
                {
                    positive++;
                }
                else if (BSPGraph.SignificantReductionLeads.Contains(Util.GetLeadName(i), StringComparer.OrdinalIgnoreCase))
                {
                    borderline++;
                }
                if (status == BaseDataHandler.LEAD_STATUS.Noisy)
                {
                    noisy++;
                }
            }
            int count = positive + (borderline + 1) / 2;
            if (count == 0 && noisy > 0)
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

        // Which level a saved conclusion states: its risk line, else one of the old words in free
        // text (极高风险 before 高风险, which it contains). A line from an older report comes out in
        // today's words, because checking the radio rewrites it.
        private void CheckRiskLevelFromConclusion(string conclusion)
        {
            Match line = RiskLinePattern.Match(conclusion);
            string[] oldWords = { "低风险", "存在风险", "中风险", "极高风险", "高风险" };
            string level = line.Success ? line.Groups[1].Value : oldWords.FirstOrDefault(conclusion.Contains);
            switch (level)
            {
                case "阴性":
                case "低风险":
                    rbLowRisk.Checked = true;
                    break;
                case "疑似存在心肌缺血":
                case "存在风险":
                    rbRiskExists.Checked = true;
                    break;
                case "心肌缺血":
                case "中风险":
                    rbMediumRisk.Checked = true;
                    break;
                case "较严重心肌缺血":
                case "高风险":
                    rbHighRisk.Checked = true;
                    break;
                case "严重心肌缺血":
                case "极高风险":
                    rbExtremelyHighRisk.Checked = true;
                    break;
            }
        }

        // A line that is only an ST result, as SetStResult writes it. The lookahead leaves the line
        // break ("\r\n") alone; "\s*$" would eat its "\r".
        private static readonly Regex StResultLinePattern = new Regex(@"^(阳性|阴性|可疑阳性)[ \t]*(?=\r?$)", RegexOptions.Multiline);

        // The text with the part matching pattern replaced by line; without a match the line goes
        // first. Everything else in the text is kept.
        private static string ReplaceLine(string text, Regex pattern, string line)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return line;
            }
            if (pattern.IsMatch(text))
            {
                return pattern.Replace(text, line, 1);
            }
            return line + Environment.NewLine + text;
        }

        // 阳性 / 阴性 / 可疑阳性 as the first line of the ST conclusion. The remark under it (Edan's
        // ST results, or what the operator typed) is kept; it used to be replaced by the word.
        private void SetStResult(string result)
        {
            string remark = ReplaceLine(txtSTAnalysisRemark.Text, StResultLinePattern, result);
            SetTextSilently(txtSTAnalysisRemark, remark);
            _data.STAnalysisResult = remark;
        }

        // The ST result chosen so far, or null.
        private string CheckedStResult()
        {
            if (!HasStResultChoice) return null;
            if (rbPositive.Checked) return rbPositive.Text;
            if (rbNegative.Checked) return rbNegative.Text;
            if (rbSuspectedPositive.Checked) return rbSuspectedPositive.Text;
            return null;
        }

        /// <summary>
        /// Calculates the resting heart-rate as the mean of the first
        /// six samples in HRTrend.ValData and shows it in txtRestingHeartRate.
        /// </summary>
        private void RefreshRestingHeartRate()
        {
            if (hRTrend?.ValData == null || hRTrend.ValData.Length < 6)
                return; // no data ⇒ bail out

            float sum = 0f;
            int validCount = 0;

            for (int i = 0; i < 6; i++)
            {
                float v = hRTrend.ValData[i];

                // Skip NaN, Infinity, or values > 300 (invalid)
                if (float.IsNaN(v) || float.IsInfinity(v) || v > 300f)
                    continue;

                sum += v;
                validCount++;
            }

            // If none of the first 6 values are valid, do nothing
            if (validCount == 0)
                return;

            int restingHr = (int)Math.Round(sum / validCount); // convert to integer

            _data.RestingHeartRate = restingHr; // keep model in sync

            // update UI without raising TextChanged again
            _suspendEvents = true;
            txtRestingHeartRate.Text = restingHr.ToString();
            _suspendEvents = false;
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (_suspendEvents) return;   // NEW – ignore programmatic changes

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
                _data.STAnalysisResult = txt;
            }
            else if (tb == txtPositiveCritical)
            {
                _data.QRSAnalysisResult = txt;
            }
            else if (tb == finalAnalysisConclusion)
            {
                _data.FinalAnalysisConclusion = txt;  // or use a different property if needed
            }
            else if (tb == txtAge)
            {
                int val;
                if (int.TryParse(txt, out val))
                {
                    _data.Age = val;
                    RecalcTargetHeartRate();       // NEW
                }
            }
            else if (tb == txtTargetHeartRate)
            {
                int val;
                if (int.TryParse(txt, out val)) _data.TargetHeartRate = val;
            }
            else if (tb == txtMaxHeartRate)
            {
                int val;
                if (int.TryParse(txt, out val)) _data.MaxHeartRate = val;
            }
            else if (tb == txtMaxHeartRateRatio)
            {
                double val;
                if (double.TryParse(txt, out val)) _data.MaxHeartRateRatio = val;
            }
            else if (tb == txtMinInitVotage)
            {
                double val;
                if (double.TryParse(txt, out val)) _data.MinInitVoltage = (float)val; // store as float
            }
            else if (tb == txtMaxVoltage)
            {
                int val;
                if (int.TryParse(txt, out val)) _data.MaxVoltage = val;
            }
            else if (tb == txtRestingHeartRate)
            {
                int val;
                if (int.TryParse(txt, out val)) _data.RestingHeartRate = val;
            }
            else if (tb == txtHighFreqQRSDuration)
            {
                int val;
                if (int.TryParse(txt, out val)) _data.HighFreqQRSDuration = val;
            }
            else if (tb == txtExerciseDuration)
            {
                int val;
                if (int.TryParse(txt, out val)) _data.ExerciseDuration = val;
            }
            else if (tb == txtHeight)
            {
                float val;
                if (float.TryParse(txt, out val)) _data.Height = val;
            }
            else if (tb == txtWeight)
            {
                float val;
                if (float.TryParse(txt, out val)) _data.Weight = val;
            }
        }

        // place anywhere in the form class
        private void RecalcTargetHeartRate()
        {
            if (_data.Age <= 0) return;                       // age unknown

            int maxHr = 220 - _data.Age;
            int targetHr = (int)Math.Round(maxHr * TARGET_FACTOR);

            _data.TargetHeartRate = targetHr;

            // update UI without re-entering TextChanged
            _suspendEvents = true;
            txtTargetHeartRate.Text = targetHr.ToString();
            _suspendEvents = false;

            if (_data.MaxHeartRate > 0)
            {
                double f = _data.MaxHeartRate;
                double ratio = (f / (220 - _data.Age));
                _data.MaxHeartRateRatio = ratio;

                _suspendEvents = true;
                txtMaxHeartRateRatio.Text = ratio.ToString("00.00%");
                _suspendEvents = false;

            }
        }


        /// <summary>
        /// Reads the peak heart-rate from the DataManager and updates
        /// txtMaxHeartRate  +  txtMaxHeartRateRatio.
        /// </summary>
        private void RefreshMaxHeartRate()
        {
            if (dataManager == null || dataManager.HRHandler == null) return;

            int maxHr = dataManager.HRHandler.GetMaxHR();
            _data.MaxHeartRate = maxHr;

            double ratio = 0;
            if (_data.TargetHeartRate > 0)
                ratio = ((double)maxHr / (220 - _data.Age));

            _data.MaxHeartRateRatio = ratio;

            // push to UI without firing TextChanged
            _suspendEvents = true;
            txtMaxHeartRate.Text = maxHr.ToString();
            txtMaxHeartRateRatio.Text = ratio.ToString("00.00%");
            _suspendEvents = false;
        }

        /// <summary>
        /// Calculates exercise duration from TestManager.StartStress / StartRecovery
        /// (both expressed in seconds), keeps second–level precision, shows it as
        /// "MM:SS 分钟", and stores the raw seconds in _data.ExerciseDuration.
        /// </summary>
        private void RefreshExerciseDuration()
        {
            if (testManager == null) return;

            int startSec = testManager.StartStress;     // integer seconds
            int endSec = testManager.StartRecovery;   // integer seconds

            // basic validation
            if (startSec <= 0 || endSec <= 0 || endSec <= startSec) return;

            int diffSec = endSec - startSec;            // total seconds
            int mm = diffSec / 60;
            int ss = diffSec % 60;

            string formatted = mm.ToString("00") + ":" + ss.ToString("00");

            _data.ExerciseDuration = diffSec;           // keep the raw seconds

            // update UI without triggering TextChanged recursion
            _suspendEvents = true;
            txtExerciseDuration.Text = formatted;
            _suspendEvents = false;
        }

        private void RefreshQrsDuration()
        {
            if (testManager == null) return;

            int dur = testManager.GetQRSDuration();  // ← calls the SDK method

            _data.HighFreqQRSDuration = dur;

            // update UI without triggering TextChanged recursion
            _suspendEvents = true;
            txtHighFreqQRSDuration.Text = dur.ToString();
            _suspendEvents = false;
        }

        private void RefreshPositiveCriticalLeads()
        {
            string positiveLeads = GetPositiveAndSignificantReductionLeads();
            _data.QRSAnalysisResult = positiveLeads;
            // update UI without triggering TextChanged recursion
            _suspendEvents = true;
            txtPositiveCritical.Text = positiveLeads;
            _suspendEvents = false;
        }

        private void RefreshMaxVoltage()
        {
            if (GetHQHandler == null) return;
            float maxRMS = getMaxRMAData();
            _data.MaxVoltage = maxRMS; // convert to μV
            // update UI without triggering TextChanged recursion
            _suspendEvents = true;
            txtMaxVoltage.Text = _data.MaxVoltage.ToString("0.00");
            _suspendEvents = false;
        }

        private void RefreshMinInitVoltage()
        {
            if (GetHQHandler == null) return;
            float minInitVoltage = GetMinInitVoltage();
            _data.MinInitVoltage = minInitVoltage; // store as float
            // update UI without triggering TextChanged recursion
            _suspendEvents = true;
            txtMinInitVotage.Text = _data.MinInitVoltage.ToString("0.00");
            _suspendEvents = false;
        }

        /// <summary>
        /// Returns a comma-separated list of leads that are either
        ///  • Positive   –  lead status reported by HQHandler, or
        ///  • Significant Reduction – contained in BSPGraph.SignificantReductionLeads
        ///
        /// Each lead in the returned string is suffixed with a clarifying tag:
        ///     (Positive), (Significant Reduction)  or  (Positive, Significant Reduction)
        /// </summary>

        private string GetPositiveAndSignificantReductionLeads()
        {
            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return string.Empty;

            var positiveLeads = new List<string>();
            var significantReductionLeads = new List<string>();

            for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
            {
                string leadName = BSPAppSettings.LEAD_NAMES[i];

                bool isPositive = hQHandler.GetRMSStatus(i) == BaseDataHandler.LEAD_STATUS.Positive;
                if (isPositive)
                    positiveLeads.Add(leadName);

                if (BSPGraph.SignificantReductionLeads.Contains(leadName))
                    significantReductionLeads.Add(leadName);
            }

            // Build the formatted output
            var parts = new List<string>();

            if (positiveLeads.Count > 0)
                parts.Add($"阳性: {string.Join(", ", positiveLeads)}");

            if (significantReductionLeads.Count > 0)
                parts.Add($"临界: {string.Join(", ", significantReductionLeads)}");

            return string.Join(" ; ", parts);
        }

        private float getMaxRMAData()
        {
            float maxRMS = float.NegativeInfinity;
            for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
            {
                float[] rmsData = GetHQHandler.GetRMSData(i);
                if (rmsData == null || rmsData.Length == 0) continue; // no data for this lead
                foreach (float val in rmsData)
                {
                    if (val > maxRMS) maxRMS = val;
                }
            }
            return maxRMS;
        }

        // The waveform names when the launcher's user.db has no list (设置 → 运动波形管理):
        // the shapes the row used to cycle through.
        private static readonly string[] _waveCycle =
            { CurveShape.L.ToString(), CurveShape.U.ToString(),
                CurveShape.V.ToString(),CurveShape.bV.ToString(), CurveShape.Other.ToLocalizedString() };

        private void DgvIndicators_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // ignore header / out-of-range clicks
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;

            // is this the “波形” row?
            var rowItem = dataSource[e.RowIndex];

            if (!rowItem.Name.Contains("波形")) return;

            // A dropdown of the waveform names under the cell; the pick is written below.
            int rowIndex = e.RowIndex, columnIndex = e.ColumnIndex;
            WaveformPicker.Show(dgvIndicators, rowIndex, columnIndex,
                WaveformCatalog.Load(WaveformCatalog.STRESS, _waveCycle),
                next => SetWaveform(rowItem, rowIndex, columnIndex, next));
        }

        private void SetWaveform(DataItem rowItem, int rowIndex, int columnIndex, string next)
        {
            DataGridViewCell cell = dgvIndicators.Rows[rowIndex].Cells[columnIndex];

            // --- 1. update UI ---
            cell.Value = next;

            // --- 2. keep the bound DataItem in sync ----------------------------
            string colName = dgvIndicators.Columns[columnIndex].Name;   // e.g. "V3"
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

            dgvIndicators.Refresh();   // make sure the grid repaints immediately
        }

        /// <summary>
        /// Finds the smallest non-NaN value appearing in the RMS initial-voltage
        /// data for all leads.  Leading NaNs in each trace are ignored, and any
        /// other NaNs encountered are skipped as well.
        ///
        /// Returns:
        ///     • The minimum valid value, or
        ///     • float.NaN if every sample in every lead is NaN or no data exists.
        /// </summary>
        private float GetMinInitVoltage()
        {
            DataItem item = GetInitVoltage();
            return DataItemExtensions.TryGetMinNumericValue(item).GetValueOrDefault(float.NaN);
        }

        // The dialog opens at once with the analysis values; the ENS values follow when the
        // background lookup TestManager started on opening the test has finished.
        private void MedicalAnalysisForm_Load(object sender, EventArgs e)
        {
            LoadFormData();
            BeginApplyEnsExam();
        }

        // Everything the form shows except the ENS values: an existing report under ..\reports
        // when there is one, the loaded test's analysis otherwise. Shared by the dialog and the
        // headless AutoPrint / ExportReport paths.
        private void LoadFormData()
        {
            testManager = TestManager.GetInstance();
            dataManager = DataManager.GetInstance();

            _log.Info($"Report template layout: {_reportTemplate.Name} ({_reportTemplate.IndicatorNames[0]}/{_reportTemplate.IndicatorNames[1]})");

            string excelFile = GetReportOutputPath(testManager);
            if (File.Exists(excelFile)) // try to load existing report data
            {
                _log.Info($"Loading form data from existing report {excelFile}");
                StressImportResult stressImportResult = _reportFactory.CreateReader().ImportFromExcel(excelFile);
                if (stressImportResult != null && stressImportResult.PatientData != null)
                {
                    _loadedFromReport = true;
                    _data = stressImportResult.PatientData;
                    ApplyLoginSession();   // signed by who is logged in now, not who printed it before

                    PopulatePatientInfo(stressImportResult.PatientData);

                    //PopulateDataSource(ref stressImportResult.DataItems);
                    this.dataSource = stressImportResult.DataItems;
                    dgvIndicators.DataSource = this.dataSource;
                    // populate UI from _data
                    SetTextSilently(txtMedName, _data.MedName);
                    if (string.IsNullOrEmpty(_data.MedName))
                    {
                        this.rbMedNo.Checked = false;
                    }
                    else
                    {
                        this.rbMedYes.Checked = true;
                    }

                    SetTextSilently(txtSTAnalysisRemark, _data.STAnalysisResult);

                    if (!string.IsNullOrEmpty(_data.STAnalysisResult))
                    {
                        var stResult = _data.STAnalysisResult;

                        //rbPositive, rbNegative, rbSuspectedPositive
                        if (stResult.Contains("阴性"))
                        {
                            this.rbNegative.Checked = true;
                        }
                        else if (stResult.Contains("阳性"))
                        {
                            this.rbPositive.Checked = true;
                        }
                        else if (stResult.Contains("可疑阳性"))
                        {
                            this.rbSuspectedPositive.Checked = true;
                        }
                    }

                    SetTextSilently(txtPositiveCritical, _data.QRSAnalysisResult);
                    SetTextSilently(finalAnalysisConclusion, _data.FinalAnalysisConclusion);

                    if(!string.IsNullOrEmpty(_data.FinalAnalysisConclusion))
                    {
                        CheckRiskLevelFromConclusion(_data.FinalAnalysisConclusion);
                    }


                    SetTextSilently(txtTargetHeartRate, _data.TargetHeartRate.ToString());
                    SetTextSilently(txtMaxHeartRate, _data.MaxHeartRate.ToString());
                    SetTextSilently(txtMaxHeartRateRatio, _data.MaxHeartRateRatio.ToString("00.00%"));
                    SetTextSilently(txtMinInitVotage, _data.MinInitVoltage.ToString("0.00"));
                    SetTextSilently(txtMaxVoltage, _data.MaxVoltage.ToString("0.00"));
                    SetTextSilently(txtRestingHeartRate, _data.RestingHeartRate.ToString());
                    SetTextSilently(txtHighFreqQRSDuration, _data.HighFreqQRSDuration.ToString());
                    SetTextSilently(txtExerciseDuration, FormatExerciseDuration(_data.ExerciseDuration));
                    // set radio buttons
                    switch (_data.STFlag)
                    {
                        case "Positive":
                            rbPositive.Checked = true;
                            break;
                        case "Negative":
                            rbNegative.Checked = true;
                            break;
                        case "SuspectedNegative":
                            rbSuspectedPositive.Checked = true;
                            break;
                    }
                    switch (_data.RiskLevel)
                    {
                        case "LowRisk":
                            rbLowRisk.Checked = true;
                            break;
                        case "RiskExists":
                            rbRiskExists.Checked = true;
                            break;
                        case "MediumRisk":
                            rbMediumRisk.Checked = true;
                            break;
                        case "HighRisk":
                            rbHighRisk.Checked = true;
                            break;
                        case "ExtremelyHighRisk":
                            rbExtremelyHighRisk.Checked = true;
                            break;
                    }
                    RefreshPositiveCriticalLeads();
                    ShowExamInfo();
                }

            }
            else
            {
                this.hRTrend = dataManager.HRHandler.HRTrend;

                if (testManager != null && testManager.PatientInfo != null)
                {
                    PopulatePatientInfo(testManager.PatientInfo);
                    PopulateDataSource(ref this.dataSource);
                    dgvIndicators.DataSource = this.dataSource;
                }

                // The remark starts as the template's pointer to the ECG report; the ENS ST
                // results replace it when the exam has any (ApplyEnsExam).
                _data.STAnalysisResult = txtSTAnalysisRemark.Text;

                RefreshQrsDuration();
                RefreshExerciseDuration();
                RefreshMaxHeartRate();
                RefreshRestingHeartRate();
                RefreshPositiveCriticalLeads();
                CheckRiskLevelFromLeads();
                RefreshMaxVoltage();
                RefreshMinInitVoltage();
                FillExamInfoFromTest();
            }
            // What the operator saved for this test (保存) wins over the recording and the report.
            ApplySavedExamInfo();
            UpdateBmi();
            // The 指标 texts are in now: their width is that column's natural width.
            StretchIndicatorColumns();
            OnFormDataLoaded(_loadedFromReport);
        }

        private string FormatExerciseDuration(int exerciseDuration)
        {
            int minutes = exerciseDuration / 60;
            int seconds = exerciseDuration % 60;

            // format as mm:ss with leading zeros
            return $"{minutes:D2}:{seconds:D2}";
        }

        private void PopulatePatientInfo(PatientData p)
        {
            if (p == null) return;
            // ---- push values into the UI ----
            SetTextSilently(txtName, p.Name);
            SetTextSilently(txtAge, p.Age.ToString());
            SetTextSilently(txtGender, p.Gender);
            SetTextSilently(txtHeight, p.Height.ToString());
            SetTextSilently(txtWeight, p.Weight.ToString());
            RecalcTargetHeartRate();

        }


        // Put this inside MedicalAnalysisForm (anywhere after the ctor)
        private void PopulatePatientInfo(PatientInfo p)
        {
            if (p == null) return;

            // Name  = FirstName + “ ” + LastName
            string fullName = (p.FirstName ?? string.Empty).Trim() +
                              " " +
                              (p.LastName ?? string.Empty).Trim();
            fullName = fullName.Trim();

            // Age   = full-year difference from BirthDate
            int age = testManager.GetPatientAge();

            // Gender = “男/女” (change to “Male/Female” if you prefer)
            string gender = p.IsMale ? "男" : "女";

            txtHeight.Text = p.Height.ToString();
            txtWeight.Text = p.Weight.ToString();

            // ---- push values into the UI ----
            txtName.Text = fullName;
            txtAge.Text = age.ToString();
            txtGender.Text = gender;

            // ---- keep the in-memory object in sync ----
            _data.Name = fullName;
            _data.Age = age;
            _data.Gender = gender;

            // you can copy more properties (Weight, Height, …) when you add matching controls
            RecalcTargetHeartRate();
        }

        public string GetReportOutputPath(TestManager testManager)
        {
            // (2) ===== target folder: REPORT_DIRECTORY, else ..\reports =========
            string reportsDir = ReportDirectory.Get();

            // (3) build an output file name:  <Name>_yyyyMMdd_HHmmss.xlsx
            string timeStamp = testManager.AnalysisTestInfo.StartTime.ToString("yyyyMMdd_HHmmss");
            string fullName = (testManager.PatientInfo.FirstName ?? string.Empty).Trim() +
                  (testManager.PatientInfo.LastName ?? string.Empty).Trim();
            // sanitize name
            string safeName = string.IsNullOrWhiteSpace(fullName)
                ? "报告"
                : new string(
                    fullName
                        .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)
                        .ToArray()
                  );

            string outputPath = Path.Combine(reportsDir, $"{safeName}_{timeStamp}.xlsx");
            return outputPath;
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

        // Builds the Excel report, renders its pages and sends them with the host
        // form page as one print job: to the default printer when pdfOutputPath is
        // null, otherwise into that PDF file. Returns true when the job succeeded.
        private async Task<bool> RunReportAsync(Button btn, string pdfOutputPath)
        {
            bool savePdf = !string.IsNullOrEmpty(pdfOutputPath);
            _log.Info(savePdf ? $"Save PDF requested: {pdfOutputPath}" : "Print requested");
            if (btn != null)
            {
                btn.Enabled = false;
            }

            try
            {
                // (2) ===== target folder: REPORT_DIRECTORY, else ..\reports =========
                string reportsDir = ReportDirectory.Get();

                // The intermediate report carries the same name as the PDF 保存PDF offers,
                // so the two files of one test sit next to each other in the report folder.

                DataManager dm = DataManager.GetInstance(); // Ensure DataManager is initialized

                string outputPath = Path.Combine(reportsDir, GetReportBaseName() + ".xlsx");

                // (4) the report format's writer (template from bsp.properties) writes the file
                IStressReportWriter exporter = _reportFactory.CreateWriter(_data, dataSource);
                exporter.OutputPath = outputPath;  // <-- set the output path explicitly

                // test if there is an excel file already
                if (File.Exists(outputPath))
                {
                    try
                    {
                        File.Delete(outputPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"无法删除已存在的报告文件:\n{ex.Message}",
                                        "文件删除失败",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                        return false; // abort printing
                    }
                }

                // Build the Excel report and prepare its PrintDocument in the
                // background to keep the UI responsive.
                ExcelReportPrintDocument reportDocument = await Task.Run(() =>
                {
                    exporter.ExportToExcel();
                    return exporter.CreatePrintDocument(outputPath);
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
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                if (btn != null)
                {
                    btn.Enabled = true;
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
        // recording's own file name plus a "-S" (stress) marker - "朱元洪-20260726-143830-男-56岁.XML"
        // gives "朱元洪-20260726-143830-男-56岁-S". Falls back to the patient-based report name when
        // no source file is known (the recording name comes off disk, so it needs no sanitizing).
        private static string GetReportBaseName()
        {
            string baseName = TestManager.GetInstance().CurrentTestBaseName;
            if (string.IsNullOrWhiteSpace(baseName))
            {
                baseName = GetPatientFileBaseName();
            }
            return baseName + "-S";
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

    }

    // Data model class
    public class PatientData
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public int TargetHeartRate { get; set; }
        public int MaxHeartRate { get; set; }
        public double MaxHeartRateRatio { get; set; }
        public float MaxVoltage { get; set; }
        public int RestingHeartRate { get; set; }
        public int HighFreqQRSDuration { get; set; }
        public int ExerciseDuration { get; set; }
        public string STAnalysisResult { get; set; }
        public string QRSAnalysisResult { get; set; }
        public string RiskLevel { get; set; }
        public string MedName { get; set; }
        // NEW field for ST radio group
        public string STFlag { get; set; }
        public string FinalAnalysisConclusion { get; set; }
        public float MinInitVoltage { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public float BMI { get; set; }

        // The launcher's logged-in user (LoginSession) and that user's signature (JPEG), printed
        // in place of the 检查医生 name; null when nobody is logged in or the user has none.
        public string SignedBy { get; set; }
        public byte[] SignatureImage { get; set; }

        // Sprint_WH: 3、建议, and the signature of the user picked as 操作人员 (PNG or JPEG from the
        // launcher's user list), printed in place of that name; null when there is none.
        public string Recommendations { get; set; }
        public byte[] OperatorSignatureImage { get; set; }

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
