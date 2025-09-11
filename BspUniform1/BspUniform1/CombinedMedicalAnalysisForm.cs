using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Configuration; // Make sure this is at the top

using System.Globalization;



namespace AcdAnalysis
{
    public partial class CombinedMedicalAnalysisForm : Form
    {
        // Common Form controls (shared between Rest and Stress)
        private TextBox txtAge;
        private TextBox txtGender;
        private TextBox txtHeight;
        private TextBox txtWeight;
        private TextBox txtBMI;

        // Medication controls (common)
        private RadioButton rbMedYes;
        private RadioButton rbMedNo;
        private TextBox txtMedName;

        // Rest ECG specific controls (Left side)
        private GroupBox grpRestECG;
        private TextBox txtRestRestingHeartRate;
        private TextBox txtRestHighFreqQRSDuration;
        private TextBox txtRestPeakVoltageMax;
        private TextBox txtRestPeakVoltageMin;
        private TextBox txtRestPeakVoltageAvg12;
        private TextBox txtRestPeakVoltageAvgLimb;
        private TextBox txtRestPeakVoltageAvgChest;
        private TextBox txtRestVoltageRatioLimbChest;
        private DataGridView dgvRestIndicators;
        private GroupBox grpRestAnalysis;
        private RadioButton rbRestPositive;
        private RadioButton rbRestNegative;
        private RadioButton rbRestSuspectedPositive;
        private TextBox txtRestAnalysisRemark;
        private GroupBox grpRestRiskLevel;
        private RadioButton rbRestLowRisk;
        private RadioButton rbRestRiskExists;
        private RadioButton rbRestMediumRisk;
        private RadioButton rbRestHighRisk;
        private RadioButton rbRestExtremelyHighRisk;
        private TextBox txtRestFinalConclusion;

        // Stress ECG specific controls (Right side)
        private GroupBox grpStressECG;
        private TextBox txtStressTargetHeartRate;
        private TextBox txtStressMaxHeartRate;
        private TextBox txtStressMaxHeartRateRatio;
        private TextBox txtStressMaxVoltage;
        private TextBox txtStressMinInitVoltage;
        private TextBox txtStressRestingHeartRate;
        private TextBox txtStressHighFreqQRSDuration;
        private TextBox txtStressExerciseDuration;
        private DataGridView dgvStressIndicators;
        private GroupBox grpStressSTAnalysis;
        private RadioButton rbStressPositive;
        private RadioButton rbStressNegative;
        private RadioButton rbStressSuspectedPositive;
        private TextBox txtStressSTAnalysisRemark;
        private TextBox txtStressPositiveCritical;
        private GroupBox grpStressRiskLevel;
        private RadioButton rbStressLowRisk;
        private RadioButton rbStressRiskExists;
        private RadioButton rbStressMediumRisk;
        private RadioButton rbStressHighRisk;
        private RadioButton rbStressExtremelyHighRisk;
        private TextBox txtStressFinalConclusion;

        // New controls for patient name
        private ComboBox cmbName;
        private Button btnLoad;

        // Optional: if you plan to use AutoComplete with CustomSource
        private AutoCompleteStringCollection nameAutoCompleteSource;

        // Common buttons
        private Button btnPrint;
        private Button btnClose;
        private ComboBox cmbPrinters;

        // Tab control for switching between views
        private TabControl tabControl;
        private TabPage tabRest;
        private TabPage tabStress;
        private TabPage tabCombined;

        // State
        private bool _suspendEvents = false;
        private const double TARGET_FACTOR = 0.85;

        // Data models
        private readonly RestPatientData _restData = new RestPatientData();
        private readonly StressPatientData _stressData = new StressPatientData();

        private List<DataItem> restDataSource = new List<DataItem>();
        private List<DataItem> stressDataSource = new List<DataItem>();

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        public CombinedMedicalAnalysisForm()
        {
            InitializeComponent();
            this.Load += new EventHandler(this.CombinedMedicalAnalysisForm_Load);
            UpdatePrintButtonState();
        }

        private void InitializeComponent()
        {
            this.Text = "冠脉狭窄分析";
            this.Size = new Size(1410, 950);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Helper function for wiring textboxes
            Action<TextBox, string, Point, Size> Wire = delegate (TextBox tb, string tag, Point loc, Size size)
            {
                tb.Location = loc;
                tb.Size = size;
                tb.Tag = tag;
                tb.TextChanged += TextBox_TextChanged;
            };

            // Common patient info section (Top)
            Panel pnlTop = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1375, 100),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = "患者基本信息",
                Location = new Point(10, 5),
                Size = new Size(100, 20),
                Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold)
            };

            Label lblName = new Label
            {
                Text = "姓名:",
                Location = new Point(20, 30),
                Size = new Size(40, 20)
            };

            // New: ComboBox for name (replaces txtName)
            cmbName = new ComboBox
            {
                Name = "cmbName",
                Location = new Point(65, 28),
                Size = new Size(140, 20),
                DropDownStyle = ComboBoxStyle.DropDown // allow typing
            };

            // (Optional) Prepare for auto-complete if you’ll use it later
            // You can populate nameAutoCompleteSource in your own logic.
            cmbName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            nameAutoCompleteSource = new AutoCompleteStringCollection();
            cmbName.AutoCompleteCustomSource = nameAutoCompleteSource;

            // Events (empty handlers provided below)
            cmbName.TextUpdate += CmbName_TextUpdate;
            cmbName.SelectedIndexChanged += CmbName_SelectedIndexChanged;

            // New: Load button to the right of the combobox
            btnLoad = new Button
            {
                Name = "btnLoad",
                Text = "Load",
                Location = new Point(210, 26),
                Size = new Size(60, 24)
            };
            btnLoad.Click += BtnLoad_Click;

            // Shift the remaining controls on the first row to avoid overlap
            Label lblAge = new Label { Text = "年龄:", Location = new Point(280, 30), Size = new Size(40, 20) };
            txtAge = new TextBox();
            Wire(txtAge, "Age", new Point(325, 28), new Size(50, 20));

            Label lblGender = new Label { Text = "性别:", Location = new Point(390, 30), Size = new Size(40, 20) };
            txtGender = new TextBox();
            Wire(txtGender, "Gender", new Point(435, 28), new Size(40, 20));

            Label lblHeight = new Label { Text = "身高(cm):", Location = new Point(490, 30), Size = new Size(60, 20) };
            txtHeight = new TextBox();
            Wire(txtHeight, "Height", new Point(555, 28), new Size(60, 20));

            Label lblWeight = new Label { Text = "体重(kg):", Location = new Point(630, 30), Size = new Size(60, 20) };
            txtWeight = new TextBox();
            Wire(txtWeight, "Weight", new Point(695, 28), new Size(60, 20));

            Label lblBMI = new Label { Text = "BMI:", Location = new Point(770, 30), Size = new Size(40, 20) };
            txtBMI = new TextBox { ReadOnly = true };
            Wire(txtBMI, "BMI", new Point(815, 28), new Size(60, 20));

            // Second row - Medication info
            Label lblMedName = new Label
            {
                Text = "48小时内用药(必选):",
                Location = new Point(20, 60),
                Size = new Size(120, 20)
            };

            rbMedYes = new RadioButton
            {
                Text = "是",
                Location = new Point(145, 60),
                Size = new Size(40, 20)
            };

            rbMedNo = new RadioButton
            {
                Text = "否",
                Location = new Point(190, 60),
                Size = new Size(40, 20),
                Checked = false
            };

            txtMedName = new TextBox { Visible = false };
            Wire(txtMedName, "MedName", new Point(240, 58), new Size(200, 20));

            rbMedYes.CheckedChanged += (s, e) => { if (rbMedYes.Checked) txtMedName.Visible = true; };
            rbMedNo.CheckedChanged += (s, e) => { if (rbMedNo.Checked) txtMedName.Visible = false; };
            rbMedYes.CheckedChanged += MedRadio_CheckedChanged;
            rbMedNo.CheckedChanged += MedRadio_CheckedChanged;

            pnlTop.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblName, cmbName, btnLoad,
                lblAge, txtAge, lblGender, txtGender,
                lblHeight, txtHeight, lblWeight, txtWeight, lblBMI, txtBMI,
                lblMedName, rbMedYes, rbMedNo, txtMedName
            });

            // Create TabControl for different views
            tabControl = new TabControl
            {
                Location = new Point(10, 110),
                Size = new Size(1380, 650)
            };

            // Combined view tab
            tabCombined = new TabPage("综合视图");
            Panel pnlCombined = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1370, 620),
                AutoScroll = true
            };

            // Left Panel - Rest ECG
            Panel pnlLeft = new Panel
            {
                Location = new Point(5, 5),
                Size = new Size(670, 600),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblRestTitle = new Label
            {
                Text = "Rest数据",
                Location = new Point(10, 5),
                Size = new Size(200, 20),
                Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold)
            };

            // Rest ECG specific fields
            int restY = 30;
            Label lblRestRestingHR = new Label
            {
                Text = "静息心率:",
                Location = new Point(10, restY),
                Size = new Size(60, 20)
            };
            txtRestRestingHeartRate = new TextBox();
            Wire(txtRestRestingHeartRate, "RestRestingHeartRate", new Point(75, restY), new Size(100, 20));

            Label lblRestQRS = new Label
            {
                Text = "高频QRS时限(ms):",
                Location = new Point(190, restY),
                Size = new Size(110, 20)
            };
            txtRestHighFreqQRSDuration = new TextBox();
            Wire(txtRestHighFreqQRSDuration, "RestHighFreqQRSDuration", new Point(305, restY), new Size(100, 20));

            restY += 30;
            Label lblRestPeakMax = new Label
            {
                Text = "最高峰值电压:",
                Location = new Point(10, restY),
                Size = new Size(90, 20)
            };
            txtRestPeakVoltageMax = new TextBox();
            Wire(txtRestPeakVoltageMax, "RestPeakVoltageMax", new Point(105, restY), new Size(100, 20));

            Label lblRestPeakMin = new Label
            {
                Text = "最低峰值电压:",
                Location = new Point(220, restY),
                Size = new Size(90, 20)
            };
            txtRestPeakVoltageMin = new TextBox();
            Wire(txtRestPeakVoltageMin, "RestPeakVoltageMin", new Point(315, restY), new Size(100, 20));

            restY += 30;
            Label lblRestAvg12 = new Label
            {
                Text = "12导峰值平均:",
                Location = new Point(10, restY),
                Size = new Size(90, 20)
            };
            txtRestPeakVoltageAvg12 = new TextBox();
            Wire(txtRestPeakVoltageAvg12, "RestPeakVoltageAvg12", new Point(105, restY), new Size(100, 20));

            Label lblRestRatio = new Label
            {
                Text = "肢导/胸导比值:",
                Location = new Point(220, restY),
                Size = new Size(90, 20)
            };
            txtRestVoltageRatioLimbChest = new TextBox();
            Wire(txtRestVoltageRatioLimbChest, "RestVoltageRatioLimbChest", new Point(315, restY), new Size(100, 20));

            // Rest DataGridView
            restY += 35;
            dgvRestIndicators = new DataGridView
            {
                Location = new Point(10, restY),
                Size = new Size(660, 180),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersWidth = 40
            };
            SetupDataGridView(dgvRestIndicators, "Rest");

            // Rest Analysis Group
            restY += 200;
            grpRestAnalysis = new GroupBox
            {
                Text = "常规心电图报告",
                Location = new Point(10, restY),
                Size = new Size(660, 100)
            };

            rbRestPositive = new RadioButton { Text = "阳性", Location = new Point(20, 25), Size = new Size(60, 20) };
            rbRestNegative = new RadioButton { Text = "阴性", Location = new Point(100, 25), Size = new Size(60, 20) };
            rbRestSuspectedPositive = new RadioButton { Text = "可疑阳性", Location = new Point(180, 25), Size = new Size(80, 20) };

            txtRestAnalysisRemark = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(620, 40),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Text = "详情参见ECG检测报告相关页"
            };

            grpRestAnalysis.Controls.AddRange(new Control[]
            {
                rbRestPositive, rbRestNegative, rbRestSuspectedPositive, txtRestAnalysisRemark
            });

            // Rest Risk Level Group
            restY += 110;
            grpRestRiskLevel = new GroupBox
            {
                Text = "高频QRS静息检测报告",
                Location = new Point(10, restY),
                Size = new Size(660, 140)
            };

            rbRestLowRisk = new RadioButton { Text = "低风险", Location = new Point(20, 25), Size = new Size(70, 20) };
            rbRestRiskExists = new RadioButton { Text = "存在风险", Location = new Point(95, 25), Size = new Size(80, 20) };
            rbRestMediumRisk = new RadioButton { Text = "中风险", Location = new Point(180, 25), Size = new Size(70, 20) };
            rbRestHighRisk = new RadioButton { Text = "高风险", Location = new Point(255, 25), Size = new Size(70, 20) };
            rbRestExtremelyHighRisk = new RadioButton { Text = "极高风险", Location = new Point(330, 25), Size = new Size(80, 20) };

            txtRestFinalConclusion = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(620, 75),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            grpRestRiskLevel.Controls.AddRange(new Control[]
            {
                rbRestLowRisk, rbRestRiskExists, rbRestMediumRisk,
                rbRestHighRisk, rbRestExtremelyHighRisk, txtRestFinalConclusion
            });

            pnlLeft.Controls.AddRange(new Control[]
            {
                lblRestTitle, lblRestRestingHR, txtRestRestingHeartRate,
                lblRestQRS, txtRestHighFreqQRSDuration,
                lblRestPeakMax, txtRestPeakVoltageMax, lblRestPeakMin, txtRestPeakVoltageMin,
                lblRestAvg12, txtRestPeakVoltageAvg12, lblRestRatio, txtRestVoltageRatioLimbChest,
                dgvRestIndicators, grpRestAnalysis, grpRestRiskLevel
            });

            // Right Panel - Stress ECG
            Panel pnlRight = new Panel
            {
                Location = new Point(690, 5),
                Size = new Size(670, 600),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblStressTitle = new Label
            {
                Text = "Stress 数据",
                Location = new Point(10, 5),
                Size = new Size(200, 20),
                Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold)
            };

            // Stress ECG specific fields
            int stressY = 30;
            Label lblTargetHR = new Label
            {
                Text = "目标心率:",
                Location = new Point(10, stressY),
                Size = new Size(60, 20)
            };
            txtStressTargetHeartRate = new TextBox();
            Wire(txtStressTargetHeartRate, "StressTargetHeartRate", new Point(75, stressY), new Size(60, 20));

            Label lblMaxHR = new Label
            {
                Text = "最大心率:",
                Location = new Point(150, stressY),
                Size = new Size(60, 20)
            };
            txtStressMaxHeartRate = new TextBox();
            Wire(txtStressMaxHeartRate, "StressMaxHeartRate", new Point(215, stressY), new Size(60, 20));

            Label lblMaxHRRatio = new Label
            {
                Text = "最大心率比值:",
                Location = new Point(290, stressY),
                Size = new Size(85, 20)
            };
            txtStressMaxHeartRateRatio = new TextBox();
            Wire(txtStressMaxHeartRateRatio, "StressMaxHeartRateRatio", new Point(380, stressY), new Size(80, 20));

            stressY += 30;
            Label lblMaxVolt = new Label
            {
                Text = "最大电压(μV):",
                Location = new Point(10, stressY),
                Size = new Size(85, 20)
            };
            txtStressMaxVoltage = new TextBox();
            Wire(txtStressMaxVoltage, "StressMaxVoltage", new Point(100, stressY), new Size(100, 20));

            Label lblMinInitVolt = new Label
            {
                Text = "最小初始电压:",
                Location = new Point(215, stressY),
                Size = new Size(85, 20)
            };
            txtStressMinInitVoltage = new TextBox();
            Wire(txtStressMinInitVoltage, "StressMinInitVoltage", new Point(305, stressY), new Size(100, 20));

            stressY += 30;
            Label lblStressRestingHR = new Label
            {
                Text = "静息心率:",
                Location = new Point(10, stressY),
                Size = new Size(60, 20)
            };
            txtStressRestingHeartRate = new TextBox();
            Wire(txtStressRestingHeartRate, "StressRestingHeartRate", new Point(75, stressY), new Size(100, 20));

            Label lblStressQRS = new Label
            {
                Text = "高频QRS时限(m):",
                Location = new Point(190, stressY),
                Size = new Size(110, 20)
            };
            txtStressHighFreqQRSDuration = new TextBox();
            Wire(txtStressHighFreqQRSDuration, "StressHighFreqQRSDuration", new Point(305, stressY), new Size(100, 20));

            Label lblExerciseDur = new Label
            {
                Text = "运动时长:",
                Location = new Point(420, stressY),
                Size = new Size(60, 20)
            };
            txtStressExerciseDuration = new TextBox();
            Wire(txtStressExerciseDuration, "StressExerciseDuration", new Point(485, stressY), new Size(100, 20));

            // Stress DataGridView
            stressY += 35;
            dgvStressIndicators = new DataGridView
            {
                Location = new Point(10, stressY),
                Size = new Size(660, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersWidth = 40
            };
            SetupDataGridView(dgvStressIndicators, "Stress");

            // Stress ST Analysis Group
            stressY += 200;
            grpStressSTAnalysis = new GroupBox
            {
                Text = "运动负荷ST段心肌缺血数据分析",
                Location = new Point(10, stressY),
                Size = new Size(660, 100)
            };

            rbStressPositive = new RadioButton { Text = "阳性", Location = new Point(20, 25), Size = new Size(60, 20) };
            rbStressNegative = new RadioButton { Text = "阴性", Location = new Point(100, 25), Size = new Size(60, 20) };
            rbStressSuspectedPositive = new RadioButton { Text = "可疑阳性", Location = new Point(180, 25), Size = new Size(80, 20) };

            txtStressSTAnalysisRemark = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(620, 40),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Text = "详情参见运动负荷检测报告相关页"
            };

            grpStressSTAnalysis.Controls.AddRange(new Control[]
            {
                rbStressPositive, rbStressNegative, rbStressSuspectedPositive, txtStressSTAnalysisRemark
            });

            // Stress QRS Analysis
            stressY += 110;
            Label lblStressPositiveCritical = new Label
            {
                Text = "阳性/临界导联:",
                Location = new Point(10, stressY),
                Size = new Size(90, 20)
            };
            txtStressPositiveCritical = new TextBox();
            Wire(txtStressPositiveCritical, "StressQRSAnalysisResult", new Point(105, stressY), new Size(400, 20));

            // Stress Risk Level Group
            stressY += 30;
            grpStressRiskLevel = new GroupBox
            {
                Text = "心肌细胞缺血风险等级",
                Location = new Point(10, stressY),
                Size = new Size(660, 140)
            };

            rbStressLowRisk = new RadioButton { Text = "低风险", Location = new Point(20, 25), Size = new Size(70, 20) };
            rbStressRiskExists = new RadioButton { Text = "存在风险", Location = new Point(95, 25), Size = new Size(80, 20) };
            rbStressMediumRisk = new RadioButton { Text = "中风险", Location = new Point(180, 25), Size = new Size(70, 20) };
            rbStressHighRisk = new RadioButton { Text = "高风险", Location = new Point(255, 25), Size = new Size(70, 20) };
            rbStressExtremelyHighRisk = new RadioButton { Text = "极高风险", Location = new Point(330, 25), Size = new Size(80, 20) };

            txtStressFinalConclusion = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(620, 75),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            grpStressRiskLevel.Controls.AddRange(new Control[]
            {
                rbStressLowRisk, rbStressRiskExists, rbStressMediumRisk,
                rbStressHighRisk, rbStressExtremelyHighRisk, txtStressFinalConclusion
            });

            pnlRight.Controls.AddRange(new Control[]
            {
                lblStressTitle, lblTargetHR, txtStressTargetHeartRate,
                lblMaxHR, txtStressMaxHeartRate, lblMaxHRRatio, txtStressMaxHeartRateRatio,
                lblMaxVolt, txtStressMaxVoltage, lblMinInitVolt, txtStressMinInitVoltage,
                lblStressRestingHR, txtStressRestingHeartRate, lblStressQRS, txtStressHighFreqQRSDuration,
                lblExerciseDur, txtStressExerciseDuration,
                dgvStressIndicators, grpStressSTAnalysis,
                lblStressPositiveCritical, txtStressPositiveCritical,
                grpStressRiskLevel
            });

            pnlCombined.Controls.Add(pnlLeft);
            pnlCombined.Controls.Add(pnlRight);
            tabCombined.Controls.Add(pnlCombined);

            tabControl.TabPages.Add(tabCombined);

            Panel pnlConclusion = new Panel
            {
                Location = new Point(0, 763),
                Size = new Size(1375, 73),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblConclusionTitle = new Label
            {
                Text = "冠脉狭窄结论：",
                Location = new Point(10, 5),
                Size = new Size(115, 20),
                Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold)
            };

            TextBox textBoxConclution = new TextBox
            {
                Location = new Point(125, 0),
                Size = new Size(1250, 75),
                Multiline = true,
                Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold, GraphicsUnit.Point),
                ScrollBars = ScrollBars.Vertical,
                Text = "显示分析过程及结论"
            };

            pnlConclusion.Controls.AddRange(new Control[]
            {
                lblConclusionTitle,textBoxConclution
            });

            // Bottom controls
            Panel pnlBottom = new Panel
            {
                Location = new Point(0, 855),
                Size = new Size(1375, 50),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPrinter = new Label
            {
                Text = "修改系统默认打印机：",
                Location = new Point(20, 15),
                Size = new Size(130, 20)
            };

            cmbPrinters = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(155, 12),
                Size = new Size(200, 24)
            };

            foreach (string p in PrinterSettings.InstalledPrinters)
                cmbPrinters.Items.Add(p);

            string def = new PrinterSettings().PrinterName;
            if (cmbPrinters.Items.Contains(def))
                cmbPrinters.SelectedItem = def;
            else if (cmbPrinters.Items.Count > 0)
                cmbPrinters.SelectedIndex = 0;

            cmbPrinters.SelectedIndexChanged += CmbPrinters_SelectedIndexChanged;

            btnPrint = new Button
            {
                Text = "打印",
                Location = new Point(1150, 10),
                Size = new Size(100, 30)
            };
            btnPrint.Click += BtnPrint_Click;

            btnClose = new Button
            {
                Text = "关闭",
                Location = new Point(1260, 10),
                Size = new Size(100, 30)
            };
            btnClose.Click += BtnClose_Click;

            pnlBottom.Controls.AddRange(new Control[] { lblPrinter, cmbPrinters, btnPrint, btnClose });

            // Add all controls to form
            this.Controls.Add(pnlTop);
            this.Controls.Add(tabControl);
            this.Controls.Add(pnlConclusion);
            this.Controls.Add(pnlBottom);

            LoadCandidateNames();

            // Wire up radio button events
            WireUpRadioButtonEvents();
        }

        private void SetupDataGridView(DataGridView dgv, string prefix)
        {
            dgv.Columns.Add("Indicator", "指标");
            dgv.Columns[0].Width = 80;

            foreach (string lead in new[] { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" })
            {
                dgv.Columns.Add(lead, lead);
                dgv.Columns[lead].Width = 42;
            }

            dgv.AutoGenerateColumns = false;
            dgv.Columns["Indicator"].DataPropertyName = "Name";
            dgv.Columns["I"].DataPropertyName = "IValue";
            dgv.Columns["II"].DataPropertyName = "IiValue";
            dgv.Columns["III"].DataPropertyName = "IiiValue";
            dgv.Columns["aVR"].DataPropertyName = "AvrValue";
            dgv.Columns["aVL"].DataPropertyName = "AvlValue";
            dgv.Columns["aVF"].DataPropertyName = "AvfValue";
            dgv.Columns["V1"].DataPropertyName = "V1Value";
            dgv.Columns["V2"].DataPropertyName = "V2Value";
            dgv.Columns["V3"].DataPropertyName = "V3Value";
            dgv.Columns["V4"].DataPropertyName = "V4Value";
            dgv.Columns["V5"].DataPropertyName = "V5Value";
            dgv.Columns["V6"].DataPropertyName = "V6Value";

            if (prefix == "Rest")
                dgv.CellClick += DgvRestIndicators_CellClick;
            else
                dgv.CellClick += DgvStressIndicators_CellClick;
        }

        private void WireUpRadioButtonEvents()
        {
            // Rest radio buttons
            rbRestPositive.CheckedChanged += RestRadio_CheckedChanged;
            rbRestNegative.CheckedChanged += RestRadio_CheckedChanged;
            rbRestSuspectedPositive.CheckedChanged += RestRadio_CheckedChanged;
            rbRestLowRisk.CheckedChanged += RestRadio_CheckedChanged;
            rbRestRiskExists.CheckedChanged += RestRadio_CheckedChanged;
            rbRestMediumRisk.CheckedChanged += RestRadio_CheckedChanged;
            rbRestHighRisk.CheckedChanged += RestRadio_CheckedChanged;
            rbRestExtremelyHighRisk.CheckedChanged += RestRadio_CheckedChanged;

            // Stress radio buttons
            rbStressPositive.CheckedChanged += StressRadio_CheckedChanged;
            rbStressNegative.CheckedChanged += StressRadio_CheckedChanged;
            rbStressSuspectedPositive.CheckedChanged += StressRadio_CheckedChanged;
            rbStressLowRisk.CheckedChanged += StressRadio_CheckedChanged;
            rbStressRiskExists.CheckedChanged += StressRadio_CheckedChanged;
            rbStressMediumRisk.CheckedChanged += StressRadio_CheckedChanged;
            rbStressHighRisk.CheckedChanged += StressRadio_CheckedChanged;
            rbStressExtremelyHighRisk.CheckedChanged += StressRadio_CheckedChanged;
        }

        private void UpdatePrintButtonState()
        {
            if (rbMedYes.Checked)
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
        }

        private void MedRadio_CheckedChanged(object sender, EventArgs e)
        {
            txtMedName.Visible = rbMedYes.Checked;
            UpdatePrintButtonState();
        }

        private void SetTextSilently(TextBox box, string value)
        {
            _suspendEvents = true;
            box.Text = value;
            _suspendEvents = false;
        }

        private void RecalcBMI()
        {
            float height = _restData.Height;  // Both use same height/weight
            float weight = _restData.Weight;

            if (height <= 0 || weight <= 0)
            {
                SetTextSilently(txtBMI, string.Empty);
                _restData.BMI = 0;
                _stressData.BMI = 0;
                return;
            }

            double hMeters = height / 100.0;
            if (hMeters <= 0)
            {
                SetTextSilently(txtBMI, string.Empty);
                _restData.BMI = 0;
                _stressData.BMI = 0;
                return;
            }

            double bmi = weight / (hMeters * hMeters);
            _restData.BMI = (float)bmi;
            _stressData.BMI = (float)bmi;

            SetTextSilently(txtBMI, bmi.ToString("0.1"));
        }

        private void RecalcTargetHeartRate()
        {
            if (_stressData.Age <= 0) return;

            int maxHr = 220 - _stressData.Age;
            int targetHr = (int)Math.Round(maxHr * TARGET_FACTOR);

            _stressData.TargetHeartRate = targetHr;

            _suspendEvents = true;
            txtStressTargetHeartRate.Text = targetHr.ToString();
            _suspendEvents = false;

            if (_stressData.MaxHeartRate > 0)
            {
                double ratio = ((double)_stressData.MaxHeartRate / (220 - _stressData.Age));
                _stressData.MaxHeartRateRatio = ratio;

                _suspendEvents = true;
                txtStressMaxHeartRateRatio.Text = ratio.ToString("0.00%");
                _suspendEvents = false;
            }
        }

        private void LoadCandidateNames()
        {
            try
            {
                string restDir = GetRestExcelPath();
                string stressDir = GetStressExcelPath();

                if (string.IsNullOrWhiteSpace(restDir) || !Directory.Exists(restDir) ||
                    string.IsNullOrWhiteSpace(stressDir) || !Directory.Exists(stressDir))
                {
                    // Folders not set or missing; nothing to load
                    return;
                }

                // Build maps: name -> list of dates from file names
                var restMap = BuildNameDateMap(restDir);
                var stressMap = BuildNameDateMap(stressDir);

                // Find matched pairs (same name, dates within 1 day)
                var candidatesSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var name in restMap.Keys.Intersect(stressMap.Keys, StringComparer.OrdinalIgnoreCase))
                {
                    var restDates = restMap[name].OrderBy(d => d).ToList();
                    var stressDates = stressMap[name].OrderBy(d => d).ToList();

                    var usedStressDates = new HashSet<DateTime>();

                    foreach (var rd in restDates)
                    {
                        // Find the closest stress date to rd that is within < 1 day and not used yet
                        var possibleMatches = stressDates
                            .Where(sd => !usedStressDates.Contains(sd) && Math.Abs((sd - rd).TotalDays) < 1.0)
                            .OrderBy(sd => Math.Abs((sd - rd).TotalSeconds))
                            .ToList();

                        if (possibleMatches.Count > 0)
                        {
                            var match = possibleMatches[0];
                            usedStressDates.Add(match);

                            // Display as "name_date" (using the rest date; adjust if you prefer stress date)
                            candidatesSet.Add($"{name}_{rd:yyyy-MM-dd}");
                        }
                    }
                }

                var candidates = candidatesSet.OrderBy(s => s, StringComparer.OrdinalIgnoreCase).ToList();

                // Populate ComboBox
                cmbName.BeginUpdate();
                cmbName.Items.Clear();
                cmbName.Items.AddRange(candidates.Cast<object>().ToArray());
                cmbName.EndUpdate();

                // Populate AutoComplete if configured
                if (nameAutoCompleteSource != null)
                {
                    nameAutoCompleteSource.Clear();
                    nameAutoCompleteSource.AddRange(candidates.ToArray());
                }
            }
            catch
            {
                // Swallow or log as preferred; avoiding UI popups here keeps this utility quiet
                // Example: Debug.WriteLine(ex);
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (_suspendEvents) return;

            TextBox tb = sender as TextBox;
            if (tb == null) return;

            string txt = tb.Text.Trim();

            // Common fields
            if (tb == txtAge)
            {
                if (int.TryParse(txt, out int val))
                {
                    _restData.Age = val;
                    _stressData.Age = val;
                    RecalcTargetHeartRate();
                }
            }
            else if (tb == txtGender)
            {
                _restData.Gender = txt;
                _stressData.Gender = txt;
            }
            else if (tb == txtHeight)
            {
                if (float.TryParse(txt, out float val))
                {
                    _restData.Height = val;
                    _stressData.Height = val;
                    RecalcBMI();
                }
            }
            else if (tb == txtWeight)
            {
                if (float.TryParse(txt, out float val))
                {
                    _restData.Weight = val;
                    _stressData.Weight = val;
                    RecalcBMI();
                }
            }
            else if (tb == txtMedName)
            {
                _restData.MedName = txt;
                _stressData.MedName = txt;
                UpdatePrintButtonState();
            }
            // Rest-specific fields
            else if (tb == txtRestRestingHeartRate)
            {
                if (int.TryParse(txt, out int val)) _restData.RestingHeartRate = val;
            }
            else if (tb == txtRestHighFreqQRSDuration)
            {
                if (int.TryParse(txt, out int val)) _restData.HighFreqQRSDuration = val;
            }
            else if (tb == txtRestPeakVoltageMax)
            {
                _restData.PeakVoltageMax = txt;
            }
            else if (tb == txtRestPeakVoltageMin)
            {
                _restData.PeakVoltageMin = txt;
            }
            else if (tb == txtRestPeakVoltageAvg12)
            {
                _restData.PeakVoltageAvg12 = txt;
            }
            else if (tb == txtRestVoltageRatioLimbChest)
            {
                _restData.VoltageRatioLimbChest = txt;
            }
            else if (tb == txtRestAnalysisRemark)
            {
                _restData.ECGAnalysisResult = txt;
            }
            else if (tb == txtRestFinalConclusion)
            {
                _restData.FinalAnalysisConclusion = txt;
            }
            // Stress-specific fields
            else if (tb == txtStressTargetHeartRate)
            {
                if (int.TryParse(txt, out int val)) _stressData.TargetHeartRate = val;
            }
            else if (tb == txtStressMaxHeartRate)
            {
                if (int.TryParse(txt, out int val))
                {
                    _stressData.MaxHeartRate = val;
                    RecalcTargetHeartRate();
                }
            }
            else if (tb == txtStressMaxHeartRateRatio)
            {
                if (double.TryParse(txt.Replace("%", ""), out double val))
                    _stressData.MaxHeartRateRatio = val / 100.0;
            }
            else if (tb == txtStressMaxVoltage)
            {
                if (float.TryParse(txt, out float val)) _stressData.MaxVoltage = val;
            }
            else if (tb == txtStressMinInitVoltage)
            {
                if (float.TryParse(txt, out float val)) _stressData.MinInitVoltage = val;
            }
            else if (tb == txtStressRestingHeartRate)
            {
                if (int.TryParse(txt, out int val)) _stressData.RestingHeartRate = val;
            }
            else if (tb == txtStressHighFreqQRSDuration)
            {
                if (int.TryParse(txt, out int val)) _stressData.HighFreqQRSDuration = val;
            }
            else if (tb == txtStressExerciseDuration)
            {
                if (int.TryParse(txt, out int val)) _stressData.ExerciseDuration = val;
            }
            else if (tb == txtStressSTAnalysisRemark)
            {
                _stressData.STAnalysisResult = txt;
            }
            else if (tb == txtStressPositiveCritical)
            {
                _stressData.QRSAnalysisResult = txt;
            }
            else if (tb == txtStressFinalConclusion)
            {
                _stressData.FinalAnalysisConclusion = txt;
            }
        }

        private void RestRadio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;

            if (rb == rbRestPositive)
            {
                _restData.ECGFlag = "Positive";
                SetTextSilently(txtRestAnalysisRemark, "阳性");
                _restData.ECGAnalysisResult = "阳性";
            }
            else if (rb == rbRestNegative)
            {
                _restData.ECGFlag = "Negative";
                SetTextSilently(txtRestAnalysisRemark, "阴性");
                _restData.ECGAnalysisResult = "阴性";
            }
            else if (rb == rbRestSuspectedPositive)
            {
                _restData.ECGFlag = "SuspectedPositive";
                SetTextSilently(txtRestAnalysisRemark, "可疑阳性");
                _restData.ECGAnalysisResult = "可疑阳性";
            }
            else if (rb == rbRestLowRisk)
            {
                _restData.RiskLevel = "LowRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtRestFinalConclusion, remark);
                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestRiskExists)
            {
                _restData.RiskLevel = "RiskExists";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtRestFinalConclusion, remark);
                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestMediumRisk)
            {
                _restData.RiskLevel = "MediumRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtRestFinalConclusion, remark);
                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestHighRisk)
            {
                _restData.RiskLevel = "HighRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtRestFinalConclusion, remark);
                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestExtremelyHighRisk)
            {
                _restData.RiskLevel = "ExtremelyHighRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtRestFinalConclusion, remark);
                _restData.FinalAnalysisConclusion = remark;
            }
        }

        private void StressRadio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;

            if (rb == rbStressPositive)
            {
                _stressData.STFlag = "Positive";
                SetTextSilently(txtStressSTAnalysisRemark, "阳性");
                _stressData.STAnalysisResult = "阳性";
            }
            else if (rb == rbStressNegative)
            {
                _stressData.STFlag = "Negative";
                SetTextSilently(txtStressSTAnalysisRemark, "阴性");
                _stressData.STAnalysisResult = "阴性";
            }
            else if (rb == rbStressSuspectedPositive)
            {
                _stressData.STFlag = "SuspectedPositive";
                SetTextSilently(txtStressSTAnalysisRemark, "可疑阳性");
                _stressData.STAnalysisResult = "可疑阳性";
            }
            else if (rb == rbStressLowRisk)
            {
                _stressData.RiskLevel = "LowRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtStressFinalConclusion, remark);
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressRiskExists)
            {
                _stressData.RiskLevel = "RiskExists";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtStressFinalConclusion, remark);
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressMediumRisk)
            {
                _stressData.RiskLevel = "MediumRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtStressFinalConclusion, remark);
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressHighRisk)
            {
                _stressData.RiskLevel = "HighRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtStressFinalConclusion, remark);
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressExtremelyHighRisk)
            {
                _stressData.RiskLevel = "ExtremelyHighRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(txtStressFinalConclusion, remark);
                _stressData.FinalAnalysisConclusion = remark;
            }
        }

        private void DgvRestIndicators_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Implement wave type cycling if needed
        }

        private void DgvStressIndicators_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Implement wave type cycling if needed
        }

        private void CmbPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cmbPrinters.SelectedItem as string;
            if (string.IsNullOrEmpty(selected)) return;

            if (!SetDefaultPrinter(selected))
            {
                int err = System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                MessageBox.Show($"无法设置默认打印机（错误代码 {err}）",
                                "打印机设置失败",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        [System.Runtime.InteropServices.DllImport("winspool.drv",
            CharSet = System.Runtime.InteropServices.CharSet.Auto,
            SetLastError = true)]
        private static extern bool SetDefaultPrinter(string pszPrinter);

        // Accept several date formats commonly seen in filenames.
        // Add or adjust formats to match your actual files.
        private static readonly string[] FileDateFormats = new[]
        {
            "yyyyMMdd",
            "yyyy_MM_dd",
            "yyyy-MM-dd",
            "yyyy.M.d",
            "yyyy.MM.dd",
            "yyyy/M/d",
            "yyyy/MM/dd",
            "yyyyMMddHHmmss",
            "yyyy-MM-ddTHHmmss",
            "yyyyMMdd_HHmmss"
        };

        private Dictionary<string, List<DateTime>> BuildNameDateMap(string directory)
        {
            var map = new Dictionary<string, List<DateTime>>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in Directory.EnumerateFiles(directory, "*.xlsx", SearchOption.TopDirectoryOnly))
            {
                var stem = Path.GetFileNameWithoutExtension(file);
                if (TryParseNameAndDate(stem, out var name, out var dt))
                {
                    if (!map.TryGetValue(name, out var list))
                    {
                        list = new List<DateTime>();
                        map[name] = list;
                    }
                    list.Add(dt);
                }
            }

            return map;
        }

        private bool TryParseNameAndDate(string fileStem, out string name, out DateTime date)
        {
            name = string.Empty;
            date = default(DateTime);

            if (string.IsNullOrWhiteSpace(fileStem))
                return false;

            // Expected: name_date_randomId
            var parts = fileStem.Split('_');
            if (parts == null || parts.Length < 3)
                return false;

            // Second last token is the date, last is randomId, the rest joined as name
            int dateIndex = parts.Length - 2;
            string datePart = parts[dateIndex];
            string namePart = string.Join("_", parts, 0, dateIndex); // avoids LINQ; works on .NET 4.8

            if (string.IsNullOrWhiteSpace(namePart))
                return false;

            DateTime dt;
            if (TryParseDateFlexible(datePart, out dt))
            {
                name = namePart;
                date = dt;
                return true;
            }

            return false;
        }

        private bool TryParseDateFlexible(string s, out DateTime dt)
        {
            // Try specified formats first; then fallback to general parsing.
            if (DateTime.TryParseExact(s,
                                       FileDateFormats,
                                       CultureInfo.InvariantCulture,
                                       DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                                       out dt))
            {
                return true;
            }

            return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dt);
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            // Determine which tab is active and print accordingly
            if (tabControl.SelectedTab == tabCombined)
            {
                // Print both reports
                MessageBox.Show("打印综合报告功能", "打印", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Implement combined printing logic
            }
            else if (tabControl.SelectedTab == tabRest)
            {
                // Print Rest report only
                MessageBox.Show("打印静息ECG报告", "打印", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Implement rest printing logic
            }
            else if (tabControl.SelectedTab == tabStress)
            {
                // Print Stress report only
                MessageBox.Show("打印运动负荷ECG报告", "打印", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Implement stress printing logic
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CombinedMedicalAnalysisForm_Load(object sender, EventArgs e)
        {
            // Initialize data and populate controls
            // This would be customized based on your data source

            // Example initialization
            txtAge.Text = "45";
            txtGender.Text = "男";
            txtHeight.Text = "175";
            txtWeight.Text = "75";

            // Populate rest data grid
            restDataSource.Add(new DataItem { Name = "HFMI" });
            restDataSource.Add(new DataItem { Name = "一级关注" });
            restDataSource.Add(new DataItem { Name = "二级关注" });
            restDataSource.Add(new DataItem { Name = "峰值电压(μV)" });
            restDataSource.Add(new DataItem { Name = "高频QRS波形" });
            restDataSource.Add(new DataItem { Name = "噪声导联" });
            dgvRestIndicators.DataSource = restDataSource;

            // Populate stress data grid
            stressDataSource.Add(new DataItem { Name = "阳性导联" });
            stressDataSource.Add(new DataItem { Name = "临界导联" });
            stressDataSource.Add(new DataItem { Name = "波形" });
            stressDataSource.Add(new DataItem { Name = "相对下降值(%)" });
            stressDataSource.Add(new DataItem { Name = "绝对下降值(μV)" });
            stressDataSource.Add(new DataItem { Name = "初始电压(μV)" });
            stressDataSource.Add(new DataItem { Name = "噪音导联" });
            dgvStressIndicators.DataSource = stressDataSource;
        }

        // Called when the user types in the ComboBox.
        // You can implement filtering here to update Items or AutoCompleteCustomSource.
        private void CmbName_TextUpdate(object sender, EventArgs e)
        {
            // TODO: filter and list matched names based on cmbName.Text
            // Example approach you might implement later:
            // ApplyNameFilter(cmbName.Text);
        }

        // Called when the user selects a name from the dropdown.
        private void CmbName_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: handle name selection (e.g., set current patient, preload fields, etc.)
        }

        // "Load" button to fetch data for the currently typed/selected name.
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            // TODO: load the patient data based on cmbName.Text or selected item
        }

        // If you want to programmatically filter the ComboBox items list
        private void ApplyNameFilter(string input)
        {
            // TODO: filter your in-memory list and update cmbName.Items
            // Consider preserving caret position if you manipulate text
        }

        // If using AutoCompleteCustomSource
        private void PopulateAutocomplete(IEnumerable<string> names)
        {
            // TODO: nameAutoCompleteSource.Clear(); nameAutoCompleteSource.AddRange(...);
        }

        // If you want to initialize names when form loads
        private void Form_Load(object sender, EventArgs e)
        {
            // TODO: LoadCandidateNames();
        }

        // Reads RestExcelPath from config. Ensures the key exists.
        private string GetRestExcelPath()
        {
            const string key = "RestExcelPath";
            var settings = cfg.AppSettings.Settings;

            if (settings[key] == null)
            {
                // Add missing key with empty value
                settings.Add(key, string.Empty);

                // Optional: persist immediately
                // cfg.Save(ConfigurationSaveMode.Modified);
                // ConfigurationManager.RefreshSection("appSettings");

                return string.Empty;
            }

            return settings[key].Value?.Trim() ?? string.Empty;
        }

        // Reads StressExcelPath from config. Ensures the key exists.
        private string GetStressExcelPath()
        {
            const string key = "StressExcelPath";
            var settings = cfg.AppSettings.Settings;

            if (settings[key] == null)
            {
                // Add missing key with empty value
                settings.Add(key, string.Empty);

                // Optional: persist immediately
                // cfg.Save(ConfigurationSaveMode.Modified);
                // ConfigurationManager.RefreshSection("appSettings");

                return string.Empty;
            }

            return settings[key].Value?.Trim() ?? string.Empty;
        }
    }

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

        // New voltage summary fields: store as string for flexible formatting
        public string PeakVoltageMax { get; set; }
        public string PeakVoltageMin { get; set; }
        public string PeakVoltageAvg12 { get; set; }
        public string PeakVoltageAvgLimb { get; set; }
        public string PeakVoltageAvgChest { get; set; }
        public string VoltageRatioLimbChest { get; set; }
        public string EcgReport { get; set; }
    }
    // Data models
    public class StressPatientData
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
        public string STFlag { get; set; }
        public string FinalAnalysisConclusion { get; set; }
        public float MinInitVoltage { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public float BMI { get; set; }
    }

    // DataItem class for grid binding
    public class DataItem
    {
        public string Name { get; set; }
        public string IValue { get; set; }
        public string IiValue { get; set; }
        public string IiiValue { get; set; }
        public string AvrValue { get; set; }
        public string AvlValue { get; set; }
        public string AvfValue { get; set; }
        public string V1Value { get; set; }
        public string V2Value { get; set; }
        public string V3Value { get; set; }
        public string V4Value { get; set; }
        public string V5Value { get; set; }
        public string V6Value { get; set; }

        public DataItem() { }

        public DataItem(string name)
        {
            Name = name;
        }
    }

    // Enum for curve shapes
    public enum CurveShape
    {
        单峰,
        双峰,
        三峰,
        多峰,
        L,
        U,
        V,
        Other
    }

    public static class CurveShapeExtensions
    {
        public static string ToLocalizedString(this CurveShape shape)
        {
            return shape.ToString();
        }
    }
}