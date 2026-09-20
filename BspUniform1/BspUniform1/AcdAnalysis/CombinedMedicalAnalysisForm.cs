using BspUniform1.AcdAnalysis.Reader;
using BspUniform1.bspFileFormat;
using BspUniform1.TrendDetection;
using DocumentFormat.OpenXml.Bibliography;
using GemBox.Spreadsheet;
using iText.Kernel.XMP.Impl.XPath;
using Persistence.DataObj;
using System;
using System.Collections.Generic;
using System.Configuration; // Make sure this is at the top
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BspUniform1.AcdAnalysis.RestExcelReportImporter;
using static BspUniform1.AcdAnalysis.StressExcelReportImporter;
using static BspUniform1.TrendDetection.SharpDeclineDetector;

namespace BspUniform1.AcdAnalysis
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

        private TextBox txtRestRestingHeartRate;
        private TextBox txtRestHighFreqQRSDuration;
        private TextBox txtRestPeakVoltageMax;
        private TextBox txtRestPeakVoltageMin;
        private TextBox txtRestPeakVoltageAvg12;

        private TextBox txtRestVoltageRatioLimbChest;
        private DataGridView dgvRestIndicators;
        private GroupBox grpRestAnalysis;
        private CheckBox ckbStElevation;
        private CheckBox ckbReversedT;
        private CheckBox ckbAbnormalQWave;
        private RadioButton rbRestPositive;
        private RadioButton rbRestNegative;
        private RadioButton rbRestSuspectedPositive;
        private CheckBox ckbStDepression;
        private CheckBox ckbArrhythmiaPostiive;
        private GroupBox grpRestRiskLevel;
        private RadioButton rbRestLowRisk;
        private RadioButton rbRestRiskExists;
        private RadioButton rbRestMediumRisk;
        private RadioButton rbRestHighRisk;
        private RadioButton rbRestExtremelyHighRisk;

        // Stress ECG specific controls (Right side)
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
        private TextBox txtStressPositiveCritical;
        private GroupBox grpStressRiskLevel;
        private RadioButton rbStressLowRisk;
        private RadioButton rbStressRiskExists;
        private RadioButton rbStressMediumRisk;
        private RadioButton rbStressHighRisk;
        private RadioButton rbStressExtremelyHighRisk;
        private TextBox textBoxConclution;
        // New controls for patient name
        private ComboBox cmbName;
        private Button btnLoad;

        // Optional: if you plan to use AutoComplete with CustomSource
        private AutoCompleteStringCollection nameAutoCompleteSource;

        // Common buttons
        private Button btnPrint;
        private Button btnClose;
        private Button btnAnalyzeAcd;
        private ComboBox cmbPrinters;

        // Tab control for switching between views
        private TabControl tabControl;
        private TabPage tabRest;
        private TabPage tabStress;
        private TabPage tabCombined;

        private CheckBox showLog;

        private TextTrackBar trackBarMI;
        private TextTrackBar trackBarCAD;

        private HelpOverlayForm _help;
        private CheckBox microCAD;
        private CheckBox bridge;
        private bool hasSharpDecline = false;

        // State
        private bool _suspendEvents = false;
        private const double TARGET_FACTOR = 0.85;

        // Data models
        private readonly RestPatientData _restData = new RestPatientData();
        private readonly StressPatientData _stressData = new StressPatientData();

        private List<DataItem> restDataSource = new List<DataItem>();
        private List<DataItem> stressDataSource = new List<DataItem>();

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        ClinicalConclusionAnalyzer analyzer = new ClinicalConclusionAnalyzer();
        public CombinedMedicalAnalysisForm()
        {
            InitializeComponent();
            Load += new EventHandler(CombinedMedicalAnalysisForm_Load);
            dgvRestIndicators.CellFormatting += LeadGrid_CellFormatting;
            dgvStressIndicators.CellFormatting += LeadGrid_CellFormatting;
            UpdatePrintButtonState();
        }

        private void InitializeComponent()
        {
            Text = "冠脉狭窄分析";
            Size = new Size(1410, 950);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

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
                Text = "加载",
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


            var btnReAnalyze = new Button
            {
                Name = "btnLoad",
                Text = "重分析",
                Location = new Point(440, 60),
                Size = new Size(60, 24)
            };
            btnReAnalyze.Click += (s, e) => this.AnalyzeAcd(this.hasSharpDecline);

            rbMedYes.CheckedChanged += (s, e) => { if (rbMedYes.Checked) txtMedName.Visible = true; };
            rbMedNo.CheckedChanged += (s, e) => 
            {
                if (rbMedNo.Checked)
                {
                    _restData.MedName = "";
                    _stressData.MedName = "";
                    this.txtMedName.Text = "";
                    txtMedName.Visible = false;
                }
            };
            rbMedYes.CheckedChanged += MedRadio_CheckedChanged;
            rbMedNo.CheckedChanged += MedRadio_CheckedChanged;

            pnlTop.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblName, cmbName, btnLoad,
                lblAge, txtAge, lblGender, txtGender,
                lblHeight, txtHeight, lblWeight, txtWeight, lblBMI, txtBMI,
                lblMedName, rbMedYes, rbMedNo, txtMedName, btnReAnalyze
            });

            // Create TabControl for different views
            tabControl = new TabControl
            {
                Location = new Point(10, 110),
                Size = new Size(1380, 520)
            };

            // Combined view tab
            tabCombined = new TabPage("综合视图");
            Panel pnlCombined = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1370, 500),
                AutoScroll = true
            };

            // Left Panel - Rest ECG
            Panel pnlLeft = new Panel
            {
                Location = new Point(5, 5),
                Size = new Size(670, 480),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblRestTitle = new Label
            {
                Text = "引用Rest报告数据",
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
                Text = "最高峰值电压(μV):",
                Location = new Point(10, restY),
                Size = new Size(115, 20)
            };
            txtRestPeakVoltageMax = new TextBox();
            Wire(txtRestPeakVoltageMax, "RestPeakVoltageMax", new Point(125, restY), new Size(90, 20));

            Label lblRestPeakMin = new Label
            {
                Text = "最低峰值电压(μV):",
                Location = new Point(220, restY),
                Size = new Size(115, 20)
            };
            txtRestPeakVoltageMin = new TextBox();
            Wire(txtRestPeakVoltageMin, "RestPeakVoltageMin", new Point(335, restY), new Size(90, 20));

            restY += 30;
            Label lblRestAvg12 = new Label
            {
                Text = "12导峰值平均(μV):",
                Location = new Point(10, restY),
                Size = new Size(115, 20)
            };
            txtRestPeakVoltageAvg12 = new TextBox();
            Wire(txtRestPeakVoltageAvg12, "RestPeakVoltageAvg12", new Point(115, restY), new Size(100, 20));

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
            restY += 200; // keep a small margin after the DataGridView
            grpRestAnalysis = new GroupBox
            {
                Text = "常规心电图报告",
                Location = new Point(10, restY),
                Size = new Size(660, 60) // reduced height
            };

            rbRestPositive = new RadioButton { Text = "阳性", Location = new Point(20, 25), Size = new Size(60, 20) };
            rbRestNegative = new RadioButton { Text = "阴性", Location = new Point(100, 25), Size = new Size(60, 20) };
            rbRestSuspectedPositive = new RadioButton { Text = "可疑阳性", Location = new Point(180, 25), Size = new Size(80, 20) };
            ckbStElevation = new CheckBox { Text = "ST段抬高", Location = new Point(20, 25), Size = new Size(80, 20), Checked = false };
            ckbReversedT = new CheckBox { Text = "T波倒置", Location = new Point(100, 25), Size = new Size(80, 20), Checked = false };
            ckbAbnormalQWave = new CheckBox { Text = "异常Q波", Location = new Point(180, 25), Size = new Size(80, 20), Checked = false };
            ckbStDepression = new CheckBox { Text = "ST段下移", Location = new Point(260, 25), Size = new Size(80, 20), Checked = false };
            ckbArrhythmiaPostiive = new CheckBox { Text = "心律失常", Location = new Point(350, 25), Size = new Size(80, 20), Checked = false };


            var btnHelp = new Button
            {
                Text = "原始内容",
                Location = new Point(480, 25),
                Size = new Size(100, 25)
            };

            btnHelp.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(this._restData.EcgReport))
                {
                    return;
                }

                if (_help == null || _help.IsDisposed)
                {
                    _help = new HelpOverlayForm(this._restData.EcgReport, width: 360);

                    // 是否允许点击穿透（显示但不拦截鼠标命中）
                    _help.ClickThrough = false;

                    // 以 buttonHelp 为锚点，向下偏移 6 像素
                    _help.ShowNear(btnHelp, new Point(-280, 6), width: 560);
                }
                else
                {
                    // 已存在则切换可见/关闭
                    if (_help.Visible) _help.Close();
                    else _help.ShowNear(btnHelp, new Point(0, 6), width: 360);
                }
            };

            ckbStDepression.CheckedChanged += CkbStPositive_CheckedChanged;
            ckbArrhythmiaPostiive.CheckedChanged += CkbArrhythmiaPostiive_CheckedChanged;

            grpRestAnalysis.Controls.AddRange(new Control[]
            {
                ckbAbnormalQWave, ckbReversedT, ckbStElevation, ckbStDepression, ckbArrhythmiaPostiive, btnHelp
            });

            // Rest Risk Level Group
            restY += 70;
            // Rest Risk Level Group (removed txtRestFinalConclusion)
            grpRestRiskLevel = new GroupBox
            {
                Text = "高频QRS静息检测报告",
                Location = new Point(10, restY),
                Size = new Size(660, 70) // reduced height
            };

            rbRestLowRisk = new RadioButton { Text = "低风险", Location = new Point(20, 25), Size = new Size(70, 20) };
            rbRestRiskExists = new RadioButton { Text = "存在风险", Location = new Point(95, 25), Size = new Size(80, 20) };
            rbRestMediumRisk = new RadioButton { Text = "中风险", Location = new Point(180, 25), Size = new Size(70, 20) };
            rbRestHighRisk = new RadioButton { Text = "高风险", Location = new Point(255, 25), Size = new Size(70, 20) };
            rbRestExtremelyHighRisk = new RadioButton { Text = "极高风险", Location = new Point(330, 25), Size = new Size(80, 20) };

            grpRestRiskLevel.Controls.AddRange(new Control[]
            {
                rbRestLowRisk, rbRestRiskExists, rbRestMediumRisk, rbRestHighRisk, rbRestExtremelyHighRisk
            });

            grpRestRiskLevel.Controls.AddRange(new Control[]
            {
                rbRestLowRisk, rbRestRiskExists, rbRestMediumRisk,
                rbRestHighRisk, rbRestExtremelyHighRisk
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
                Size = new Size(670, 480),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblStressTitle = new Label
            {
                Text = "引用Stress报告数据",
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
                Text = "最小初始电压(μV):",
                Location = new Point(215, stressY),
                Size = new Size(115, 20)
            };
            txtStressMinInitVoltage = new TextBox();
            Wire(txtStressMinInitVoltage, "StressMinInitVoltage", new Point(320, stressY), new Size(100, 20));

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
                Text = "高频QRS时限(ms):",
                Location = new Point(190, stressY),
                Size = new Size(120, 20)
            };
            txtStressHighFreqQRSDuration = new TextBox();
            Wire(txtStressHighFreqQRSDuration, "StressHighFreqQRSDuration", new Point(315, stressY), new Size(100, 20));

            Label lblExerciseDur = new Label
            {
                Text = "运动时长(min):",
                Location = new Point(420, stressY),
                Size = new Size(90, 20)
            };
            txtStressExerciseDuration = new TextBox();
            Wire(txtStressExerciseDuration, "StressExerciseDuration", new Point(515, stressY), new Size(80, 20));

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

            // Stress ST Analysis Group (removed txtStressSTAnalysisRemark)
            stressY += 200; // keep a small margin after the DataGridView
            grpStressSTAnalysis = new GroupBox
            {
                Text = "运动负荷ST段心肌缺血数据分析",
                Location = new Point(10, stressY),
                Size = new Size(660, 60) // reduced height
            };

            rbStressPositive = new RadioButton { Text = "阳性", Location = new Point(20, 25), Size = new Size(60, 20) };
            rbStressNegative = new RadioButton { Text = "阴性", Location = new Point(90, 25), Size = new Size(60, 20) };
            rbStressSuspectedPositive = new RadioButton { Text = "可疑阳性", Location = new Point(160, 25), Size = new Size(80, 20) };

            grpStressSTAnalysis.Controls.AddRange(new Control[]
            {
                rbStressPositive, rbStressNegative, rbStressSuspectedPositive
            });

            // Move the next section up to follow the reduced group
            stressY += 70; // 60 height + 10 margin
                           // Stress Risk Level Group (removed txtStressFinalConclusion)
            grpStressRiskLevel = new GroupBox
            {
                Text = "心肌细胞缺血风险等级",
                Location = new Point(10, stressY),
                Size = new Size(660, 70) // reduced height
            };

            rbStressLowRisk = new RadioButton { Text = "低风险", Location = new Point(20, 25), Size = new Size(70, 20) };
            rbStressRiskExists = new RadioButton { Text = "存在风险", Location = new Point(95, 25), Size = new Size(80, 20) };
            rbStressMediumRisk = new RadioButton { Text = "中风险", Location = new Point(180, 25), Size = new Size(70, 20) };
            rbStressHighRisk = new RadioButton { Text = "高风险", Location = new Point(255, 25), Size = new Size(70, 20) };
            rbStressExtremelyHighRisk = new RadioButton { Text = "极高风险", Location = new Point(330, 25), Size = new Size(80, 20) };

            grpStressRiskLevel.Controls.AddRange(new Control[]
            {
                rbStressLowRisk, rbStressRiskExists, rbStressMediumRisk, rbStressHighRisk, rbStressExtremelyHighRisk
            });

            pnlRight.Controls.AddRange(new Control[]
            {
                lblStressTitle, lblTargetHR, txtStressTargetHeartRate,
                lblMaxHR, txtStressMaxHeartRate, lblMaxHRRatio, txtStressMaxHeartRateRatio,
                lblMaxVolt, txtStressMaxVoltage, lblMinInitVolt, txtStressMinInitVoltage,
                lblStressRestingHR, txtStressRestingHeartRate, lblStressQRS, txtStressHighFreqQRSDuration,
                lblExerciseDur, txtStressExerciseDuration,
                dgvStressIndicators, grpStressSTAnalysis,
                grpStressRiskLevel
            });

            pnlCombined.Controls.Add(pnlLeft);
            pnlCombined.Controls.Add(pnlRight);
            tabCombined.Controls.Add(pnlCombined);

            tabControl.TabPages.Add(tabCombined);

            Panel pnlConclusion = new Panel
            {
                Location = new Point(10, 650),
                Size = new Size(1365, 200),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblConclusionTitle = new Label
            {
                Text = "结论：",
                Location = new Point(630, 5),
                Size = new Size(115, 20),
                Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold)
            };

            textBoxConclution = new TextBox
            {
                Location = new Point(0, 0),
                Size = new Size(1365, 200),
                Multiline = true,
                Font = new Font("Microsoft YaHei", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ScrollBars = ScrollBars.Vertical,
                Text = ""
            };

            pnlConclusion.Controls.AddRange(new Control[]
            {
                textBoxConclution
            });

            // Bottom controls
            Panel pnlBottom = new Panel
            {
                Location = new Point(10, 855),
                Size = new Size(1365, 50),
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

            Label miManuall = new Label
            {
                Text = "心肌缺血程度：",
                Location = new Point(20, 15),
                Size = new Size(100, 20)
            };
            trackBarMI = new TextTrackBar
            {
                UseCustomThumb = true,
                ThumbWidth = 10,     // make the marker larger
                ThumbHeight = 10,
                LabelMargin = 1,
                ExtraPadding = 0,
                Maximum = 4,
                Minimum = 0,
                Location = new Point(120, 10),
                Size = new Size(150, 24),
                TextLabels = new[] { "未知", "轻度", "中度", "偏重", "严重"  }
            };

            trackBarMI.ValueChanged += (s, e) =>
            {
                string labelText = trackBarMI.CurrentLabel;

                switch (labelText)
                {
                    case "轻度":
                        this.analyzer.Result.IschemiaQuantitative = IschemiaQuantitativeLevel.Mild;
                        break;
                    case "中度":
                        this.analyzer.Result.IschemiaQuantitative = IschemiaQuantitativeLevel.Moderate;
                        break;
                    case "偏重":
                        this.analyzer.Result.IschemiaQuantitative = IschemiaQuantitativeLevel.ModeratelySevere;
                        break;
                    case "严重":
                        this.analyzer.Result.IschemiaQuantitative = IschemiaQuantitativeLevel.Severe;
                        break;
                    case "未知":
                        this.analyzer.Result.IschemiaQuantitative = IschemiaQuantitativeLevel.Unknown;
                        break;
                    default:
                        // Optional: handle unknown labels
                        this.analyzer.Result.IschemiaQuantitative = IschemiaQuantitativeLevel.Unknown;
                        break;
                }
                switch (this.analyzer.Result.IschemiaQuantitative)
                {
                    case IschemiaQuantitativeLevel.Unknown:
                        this.analyzer.Result.IschemiaQualitative = IschemiaQualitativeLevel.Unknown;
                        break;
                    case IschemiaQuantitativeLevel.Mild:
                        this.analyzer.Result.IschemiaQualitative = IschemiaQualitativeLevel.Negative;
                        break;
                    case IschemiaQuantitativeLevel.Moderate:
                        this.analyzer.Result.IschemiaQualitative = IschemiaQualitativeLevel.HighlySuspected;
                        break;
                    case IschemiaQuantitativeLevel.ModeratelySevere:
                        this.analyzer.Result.IschemiaQualitative = IschemiaQualitativeLevel.Positive;
                        break;
                    case IschemiaQuantitativeLevel.Severe:
                        this.analyzer.Result.IschemiaQualitative = IschemiaQualitativeLevel.Positive;
                        break;
                    default:
                        this.analyzer.Result.IschemiaQualitative = IschemiaQualitativeLevel.Unknown;
                        break;

                }

                var conclusionText = analyzer.BuildFullTextConclusion(this.analyzer.Result);
                this.textBoxConclution.Text = conclusionText ?? string.Empty;
            };

            Label cadManuall = new Label
            {
                Text = "冠脉狭窄程度：",
                Location = new Point(320, 15),
                Size = new Size(100, 20)
            };
            trackBarCAD = new TextTrackBar
            {
                UseCustomThumb = true,
                ThumbWidth = 10,     // make the marker larger
                ThumbHeight = 10,
                LabelMargin = 1,
                ExtraPadding = 0,
                Maximum = 3,
                Minimum = 0,
                
                Location = new Point(420, 10),
                Size = new Size(150, 24),
                TextLabels = new[] { "未知", ">25%", ">50%", ">75%"}
            };
            trackBarCAD.ValueChanged += (s, e) =>
            {
                string labelText = trackBarCAD.CurrentLabel;
                switch (labelText)
                {
                    case ">25%":
                        this.analyzer.Result.CoronaryStenosisQuantitative = StenosisQuantitativeLevel.Percent25;
                        break;
                    case ">50%":
                        this.analyzer.Result.CoronaryStenosisQuantitative = StenosisQuantitativeLevel.Percent50;
                        break;
                    case ">75%":
                        this.analyzer.Result.CoronaryStenosisQuantitative = StenosisQuantitativeLevel.Percent75;
                        break;
                    case "未知":
                        this.analyzer.Result.CoronaryStenosisQuantitative = StenosisQuantitativeLevel.Unknown;
                        break;
                    default:
                        // Optional: handle unknown labels
                        this.analyzer.Result.CoronaryStenosisQuantitative = StenosisQuantitativeLevel.Unknown;
                        break;
                }
                switch (this.analyzer.Result.CoronaryStenosisQuantitative)
                {
                    case StenosisQuantitativeLevel.Unknown:
                        this.analyzer.Result.CoronaryStenosisQualitative = TwoState.Negative;
                        break;
                    case StenosisQuantitativeLevel.Percent25:
                        this.analyzer.Result.CoronaryStenosisQualitative = TwoState.Negative;
                        break;
                    case StenosisQuantitativeLevel.Percent50:
                        this.analyzer.Result.CoronaryStenosisQualitative = TwoState.Positive;
                        break;
                    case StenosisQuantitativeLevel.Percent75:
                        this.analyzer.Result.CoronaryStenosisQualitative = TwoState.Positive;
                        break;
                    default:
                        this.analyzer.Result.CoronaryStenosisQualitative = TwoState.Unknown;
                        break;
                }

                var conclusionText = analyzer.BuildFullTextConclusion(this.analyzer.Result);
                this.textBoxConclution.Text = conclusionText ?? string.Empty;
            };

            bridge = new CheckBox
            {
                Text = "纵深型心肌桥",
                Location = new Point(650, 10),
                Size = new Size(120, 24)
            };

            bridge.CheckedChanged += (s, e) =>
            {
                this.analyzer.Result.MyocardialBridge = bridge.Checked?TwoState.Positive: TwoState.Negative;
                var conclusionText = analyzer.BuildFullTextConclusion(this.analyzer.Result);
                this.textBoxConclution.Text = conclusionText ?? string.Empty;
            };

            microCAD = new CheckBox
            {
                Text = "微循环障碍",
                Location = new Point(800, 10),
                Size = new Size(120, 24)
            };
            microCAD.CheckedChanged += (s, e) =>
            {
                this.analyzer.Result.CoronaryMicrocirculation = microCAD.Checked ? TwoState.Positive : TwoState.Negative;
                var conclusionText = analyzer.BuildFullTextConclusion(this.analyzer.Result);
                this.textBoxConclution.Text = conclusionText ?? string.Empty;
            };

            showLog = new CheckBox
            {
                Text = "显示机器分析过程",
                Location = new Point(1000, 10),
                Size = new Size(140, 24)
            };

            showLog.CheckedChanged += (s, e) =>
            {
                if(showLog.Checked)
                {
                    this.textBoxConclution.Text = this.textBoxConclution.Text + this.analyzer.Result.LogText;
                }
                else
                {
                    this.textBoxConclution.Text = this.textBoxConclution.Text.Replace(this.analyzer.Result.LogText, string.Empty);
                }
            };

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

            pnlBottom.Controls.AddRange(new Control[] { miManuall, trackBarMI,cadManuall,trackBarCAD, bridge, microCAD, showLog, btnPrint, btnClose });

            // Add all controls to form
            Controls.Add(pnlTop);
            Controls.Add(tabControl);
            Controls.Add(pnlConclusion);
            Controls.Add(pnlBottom);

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

        // Then, modify the RestRadio_CheckedChanged method to include checkbox enable/disable logic:
        private void RestRadio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;

            if (rb == rbRestPositive)
            {
                // Enable checkboxes for positive
                ckbStDepression.Enabled = true;
                ckbArrhythmiaPostiive.Enabled = true;
                ckbStDepression.Checked = false;
                ckbArrhythmiaPostiive.Checked = false;
                UpdateRestAnalysisRemarkFromCheckboxes();
            }
            else if (rb == rbRestNegative)
            {
                // Disable and uncheck checkboxes for negative
                ckbStDepression.Enabled = false;
                ckbArrhythmiaPostiive.Enabled = false;
                ckbStDepression.Checked = false;
                ckbArrhythmiaPostiive.Checked = false;
                UpdateRestAnalysisRemarkFromCheckboxes();
            }
            else if (rb == rbRestSuspectedPositive)
            {
                // Enable checkboxes for suspected positive
                ckbStDepression.Enabled = true;
                ckbArrhythmiaPostiive.Enabled = true;
                ckbStDepression.Checked = false;
                ckbArrhythmiaPostiive.Checked = false;
                UpdateRestAnalysisRemarkFromCheckboxes();
            }
            else if (rb == rbRestLowRisk)
            {
                _restData.RiskLevel = "LowRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;

                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestRiskExists)
            {
                _restData.RiskLevel = "RiskExists";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;

                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestMediumRisk)
            {
                _restData.RiskLevel = "MediumRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;

                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestHighRisk)
            {
                _restData.RiskLevel = "HighRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;

                _restData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbRestExtremelyHighRisk)
            {
                _restData.RiskLevel = "ExtremelyHighRisk";
                string remark = grpRestRiskLevel.Text + "：" + rb.Text;

                _restData.FinalAnalysisConclusion = remark;
            }
        }

        // Add new event handlers for the checkboxes:
        private void CkbStPositive_CheckedChanged(object sender, EventArgs e)
        {
            UpdateRestAnalysisRemarkFromCheckboxes();
        }

        private void CkbArrhythmiaPostiive_CheckedChanged(object sender, EventArgs e)
        {
            UpdateRestAnalysisRemarkFromCheckboxes();
        }

        // Helper method to update the text based on radio buttons and checkboxes:
        private void UpdateRestAnalysisRemarkFromCheckboxes()
        {
            string baseText = "";

            // Get the base text from radio buttons
            //if (rbRestPositive.Checked)
            //{
            //    baseText = "阳性";
            //}
            //else if (rbRestNegative.Checked)
            //{
            //    baseText = "阴性";
            //}
            //else if (rbRestSuspectedPositive.Checked)
            //{
            //    baseText = "可疑阳性";
            //}

            // Build additional text from checkboxes
            List<string> additionalInfo = new List<string>();

            if (ckbStDepression.Checked)
            {
                additionalInfo.Add("ST段下移");
            }

            if (ckbArrhythmiaPostiive.Checked)
            {
                additionalInfo.Add("心律失常");
            }

            if (ckbStElevation.Checked)
            {
                additionalInfo.Add("ST段抬高");
            }

            if (ckbReversedT.Checked)
            {
                additionalInfo.Add("T波倒置");
            }

            if (ckbAbnormalQWave.Checked)
            {
                additionalInfo.Add("异常Q波");
            }

            // Combine base text with additional info
            string finalText = baseText;
            if (additionalInfo.Count > 0)
            {
                finalText += "（" + string.Join("、", additionalInfo) + "）";
            }

            _restData.ECGAnalysisResult = finalText;
            AnalyzeAcd(this.hasSharpDecline);
        }

        // Also, modify the ApplyRestAnalysisRadioFromRemark method to handle checkboxes:
        private void ApplyRestAnalysisRadioFromRemark(string remark)
        {
            // Clear existing selection
            rbRestPositive.Checked = false;
            rbRestNegative.Checked = false;
            rbRestSuspectedPositive.Checked = false;


            ///////////////////////
            ///
            ckbStElevation.Checked = false;
            ckbAbnormalQWave.Checked = false;
            ckbReversedT.Checked = false;
            ckbStDepression.Checked = false;
            ckbArrhythmiaPostiive.Checked = false;

            if (string.IsNullOrWhiteSpace(remark))
                return;

            string s = remark.Trim();

            var parser = new ECGDiagnosisParser();
            var result = parser.Parse(s);

            ckbStElevation.Checked = result.HasSTElevation;
            ckbAbnormalQWave.Checked = result.HasAbnormalQWave;
            ckbReversedT.Checked = result.HasSymmetricTWaveInversion;
            ckbStDepression.Checked = result.HasSTDepression;
            ckbArrhythmiaPostiive.Checked = s.Contains("心律失常");


            // Check for additional info in parentheses
            //bool hasStChange = s.Contains("ST段改变");
            //bool hasArrhythmia = s.Contains("心律失常");



            // If nothing matched, leave all unchecked and disable checkboxes
            //ckbStPositive.Enabled = false;
            //ckbArrhythmiaPostiive.Enabled = false;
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
                double ratio = (double)_stressData.MaxHeartRate / (220 - _stressData.Age);
                _stressData.MaxHeartRateRatio = ratio;

                _suspendEvents = true;
                txtStressMaxHeartRateRatio.Text = ratio.ToString("0.00%");
                _suspendEvents = false;
            }
        }

        private Dictionary<string, DateTime> _displayToExamDate =
            new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        // Precompile the regex for BSP filenames: <name>-yyyyMMdd-HHmmss-..._bsp
        private static readonly Regex BspFileRegex = new Regex(
            @"^(?<name>.+)-(?<date>\d{8})-(?<time>\d{6}).*_bsp$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled
        );

        private void LoadCandidateNames()
        {
            try
            {
                string bspDir = GetBspFilePath();
                string restDir = GetRestExcelPath();
                string stressDir = GetStressExcelPath();

                if (string.IsNullOrWhiteSpace(restDir) || !Directory.Exists(restDir) ||
                    string.IsNullOrWhiteSpace(stressDir) || !Directory.Exists(stressDir))
                {
                    // Folders not set or missing; nothing to load
                    return;
                }

                var restMap = BuildNameDateMap(restDir);
                var stressMap = BuildNameDateMap(stressDir);

                // Key: display text "name_yyyy-MM-dd", Value: exam date for sorting (DateTime)
                var candidateMap = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

                foreach (var name in restMap.Keys.Intersect(stressMap.Keys, StringComparer.OrdinalIgnoreCase))
                {
                    var restDates = restMap[name].OrderBy(d => d).ToList();
                    var stressDates = stressMap[name].OrderBy(d => d).ToList();

                    var usedStressDates = new HashSet<DateTime>();

                    foreach (var rd in restDates)
                    {
                        // Find closest stress date within < 1 day not used yet
                        var possibleMatches = stressDates
                            .Where(sd => !usedStressDates.Contains(sd) && Math.Abs((sd - rd).TotalDays) < 1.0)
                            .OrderBy(sd => Math.Abs((sd - rd).TotalSeconds))
                            .ToList();

                        if (possibleMatches.Count > 0)
                        {
                            var match = possibleMatches[0];
                            usedStressDates.Add(match);

                            // Use the later of the two as the exam date for display and sorting
                            var examDate = rd > match ? rd : match;
                            var display = string.Format("{0}_{1:yyyy-MM-dd}", name, examDate);

                            // Keep the most recent if collision (shouldn’t typically happen)
                            DateTime existing;
                            if (!candidateMap.TryGetValue(display, out existing) || existing < examDate)
                            {
                                candidateMap[display] = examDate;
                            }
                        }
                    }
                }

                // Sort by date desc, then by name
                var candidates = candidateMap
                    .OrderByDescending(kv => kv.Value)
                    .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
                    .Select(kv => kv.Key)
                    .ToArray();

                // Populate ComboBox
                cmbName.BeginUpdate();
                cmbName.Items.Clear();
                cmbName.Items.AddRange(candidates);
                cmbName.EndUpdate();

                // Populate AutoComplete in same order (optional)
                if (nameAutoCompleteSource != null)
                {
                    nameAutoCompleteSource.Clear();
                    nameAutoCompleteSource.AddRange(candidates);
                }
                _displayToExamDate = candidateMap;
            }
            catch
            {
                // Log if desired
            }
        }
        public string GetBspFileForDisplayOrNull(string display)
        {
            string path;
            return TryGetBspFileForDisplay(display, out path) ? path : null;
        }
        private bool TryGetBspFileForDisplay(string display, out string bspPath)
        {
            bspPath = null;

            string displayName;
            DateTime displayDate;
            if (!TryParseDisplay(display, out displayName, out displayDate))
                return false;

            string bspDir = GetBspFilePath();
            if (string.IsNullOrWhiteSpace(bspDir) || !Directory.Exists(bspDir))
                return false;

            // Collect candidate BSP files for the same name and same day
            var candidates = new List<KeyValuePair<DateTime, string>>();

            foreach (var file in Directory.EnumerateFiles(bspDir, "*_bsp", SearchOption.TopDirectoryOnly))
            {
                string fn = Path.GetFileName(file);
                if (string.IsNullOrEmpty(fn))
                    continue;

                var m = BspFileRegex.Match(fn);
                if (!m.Success)
                    continue;

                string fileNamePart = m.Groups["name"].Value;
                if (!string.Equals(fileNamePart, displayName, StringComparison.OrdinalIgnoreCase))
                    continue;

                string dateStr = m.Groups["date"].Value; // yyyyMMdd
                string timeStr = m.Groups["time"].Value; // HHmmss

                DateTime fileDt;
                if (!DateTime.TryParseExact(
                        dateStr + timeStr, "yyyyMMddHHmmss",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out fileDt))
                    continue;

                if (fileDt.Date != displayDate.Date)
                    continue;

                candidates.Add(new KeyValuePair<DateTime, string>(fileDt, file));
            }

            if (candidates.Count == 0)
                return false;

            // Prefer the BSP whose time is closest to the actual exam time for this display, if known.
            DateTime examDtWithTime = DateTime.Now;
            bool haveExamTime = _displayToExamDate != null &&
                                _displayToExamDate.TryGetValue(display, out examDtWithTime);

            if (haveExamTime)
            {
                // Order by absolute time difference, then by latest time as tie-breaker
                var best = candidates
                    .OrderBy(c => Math.Abs((c.Key - examDtWithTime).TotalSeconds))
                    .ThenByDescending(c => c.Key)
                    .First();

                bspPath = best.Value;
            }
            else
            {
                // Fallback: pick the latest time on that day
                var best = candidates
                    .OrderByDescending(c => c.Key)
                    .First();

                bspPath = best.Value;
            }

            return true;
        }

        private static bool TryParseDisplay(string display, out string name, out DateTime date)
        {
            name = string.Empty;
            date = default(DateTime);

            if (string.IsNullOrWhiteSpace(display))
                return false;

            // Use the last underscore to be safe if names can contain underscores
            int i = display.LastIndexOf('_');
            if (i <= 0 || i >= display.Length - 1)
                return false;

            name = display.Substring(0, i);
            string datePart = display.Substring(i + 1);

            return DateTime.TryParseExact(
                datePart,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date
            );
        }
        private string GetBspFilePath()
        {
            const string key = "FilePath";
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

        // Keep caret at end and auto-scroll
        private void AutoScrollToEnd(TextBox tb)
        {
            try
            {
                tb.SelectionStart = tb.TextLength;
                tb.ScrollToCaret();
            }
            catch
            {
                // ignore if not multiline etc.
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
            else if (tb == txtStressPositiveCritical)
            {
                _stressData.QRSAnalysisResult = txt;
            }
        }

        private void StressRadio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;

            if (rb == rbStressPositive)
            {
                _stressData.STFlag = "Positive";
                _stressData.STAnalysisResult = "阳性";
            }
            else if (rb == rbStressNegative)
            {
                _stressData.STFlag = "Negative";
                _stressData.STAnalysisResult = "阴性";
            }
            else if (rb == rbStressSuspectedPositive)
            {
                _stressData.STFlag = "SuspectedPositive";
                _stressData.STAnalysisResult = "可疑阳性";
            }
            else if (rb == rbStressLowRisk)
            {
                _stressData.RiskLevel = "LowRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressRiskExists)
            {
                _stressData.RiskLevel = "RiskExists";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressMediumRisk)
            {
                _stressData.RiskLevel = "MediumRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressHighRisk)
            {
                _stressData.RiskLevel = "HighRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                _stressData.FinalAnalysisConclusion = remark;
            }
            else if (rb == rbStressExtremelyHighRisk)
            {
                _stressData.RiskLevel = "ExtremelyHighRisk";
                string remark = grpStressRiskLevel.Text + "：" + rb.Text;
                _stressData.FinalAnalysisConclusion = remark;
            }
            this.AnalyzeAcd(this.hasSharpDecline);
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
            date = default;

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

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            // Assuming you already have:
            // - RestPatientData rest (with MedName for 用药)
            // - ClinicalConclusionResult result
            // - BuildFullTextConclusion(result) producing the 3 sections with those exact headings

            var generator = new HfQrsExcelReportGenerator();

            // Base directory of the running executable (ends with a trailing slash)
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;

            string templatePath = Path.Combine(baseDir, "Templates", "CAD_template.xlsx");

            string fileName = this.FinalName + "" + ".xlsx";


            // 设置界面已不再提供该路径，配置里可能没有这个键。
            var acdReportSetting = cfg.AppSettings.Settings["AcdReportPath"];
            string outputPath = acdReportSetting == null ? string.Empty : acdReportSetting.Value;
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                outputPath = Path.Combine(baseDir, "Reports");
            }

            outputPath =Path.Combine(outputPath, fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            string fullText = this.textBoxConclution.Text;

            var options = new HfQrsExcelReportGenerator.ReportOptions
            {
                ReportDoctor = "",
                ReviewerDoctor = "",
                ReportDate = DateTime.Today,
                WorksheetName = null, // or provide exact sheet name if needed
                AutoAdjustRows = true
            };

            generator.GenerateReport(_restData, fullText, templatePath, outputPath, options);

            if (MessageBox.Show($"报告已导出到:\n{outputPath}\n\n是否立刻打印?",
                    "打印报告",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Print(outputPath);
            }
        }

        private void Print(string filePath, string printerName = null, bool showDialog = false)
        {
            ExcelFile wb = ExcelFile.Load(filePath);

            string targetPrinter = printerName;

            if (showDialog)
            {
                using (PrintDialog dlg = new PrintDialog())
                {
                    if (!string.IsNullOrEmpty(printerName))
                        dlg.PrinterSettings.PrinterName = printerName;

                    dlg.AllowSomePages = true;
                    dlg.UseEXDialog = true;

                    if (dlg.ShowDialog() != DialogResult.OK)
                        return;                     // user cancelled

                    targetPrinter = dlg.PrinterSettings.PrinterName;
                }
            }

            if (string.IsNullOrEmpty(targetPrinter))
                wb.Print();                          // default printer
            else
                wb.Print(targetPrinter);             // specific printer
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
            txtAge.Text = "";
            txtGender.Text = "";
            txtHeight.Text = "";
            txtWeight.Text = "";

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
            stressDataSource.Add(new DataItem { Name = "陡降" });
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

        private void AnalyzeAcd(bool hasSharpDecline)
        {
            if (_restData == null || _stressData == null)
            {
                return;
            }
            if (string.IsNullOrEmpty(_stressData.Name) || string.IsNullOrEmpty(_restData.Name) ||
               !string.Equals(_stressData.Name, _restData.Name, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ClinicalConclusionAnalyzer clinicalConclusionAnalyzer = new ClinicalConclusionAnalyzer();
            var restImporterResult = new RestExcelReportImporter.RestImportResult
            {
                Patient = _restData,
                DataItems = restDataSource
            };

            var stressImporterResult = new StressExcelReportImporter.StressImportResult
            {
                Patient = _stressData,
                DataItems = stressDataSource
            };


            analyzer.HasSharpCline = hasSharpDecline;
            var log = new AnalysisLog();
            analyzer.Analyze(restImporterResult, stressImporterResult);

            string conclusionText = analyzer.AnalyzeAndBuildFullTextConclusion(restImporterResult, stressImporterResult);

            this.textBoxConclution.Text = conclusionText ?? string.Empty;

            this.trackBarCAD.CurrentLabelIndex = (int)this.analyzer.Result.CoronaryStenosisQuantitative;
            this.trackBarMI.CurrentLabelIndex = (int)this.analyzer.Result.IschemiaQuantitative;
            this.microCAD.Checked = analyzer.Result.CoronaryMicrocirculation == TwoState.Positive;
            this.bridge.Checked = analyzer.Result.MyocardialBridge == TwoState.Positive;

            //AutoScrollToEnd(this.textBoxConclution);
        }

        public static List<string> GetAllLeadDecline(string bspPath)
        {
            if (string.IsNullOrWhiteSpace(bspPath))
                throw new ArgumentException("bspPath is null or empty.", nameof(bspPath));

            var results = new List<string>();

            // Parse the BSP file
            HyperQTest hyperQTest = new HyperQTest();
            Util.Instance.parseBspfile(bspPath, out hyperQTest);

            // Iterate enum values via for-loop (0..V6)
            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                var lead = (LeadName)i;
                // Convert List<float> -> double[]
                double[] curve = hyperQTest.getCurve(lead)
                                           .Where(v => v > 0f)
                                           .Select(f => (double)f)
                                           .ToArray();

                List<DrawdownEvent> drawdownEvents = SharpDeclineDetector.DetectSharpDeclineSegmentsToTrough(curve, 
                    smoothWin: SharpDeclineDetector.SharpSmoothWin,
                    minCumDrop: SharpDeclineDetector.paramMinCumDrop,
                    maxSpanPoints: SharpDeclineDetector.paramMaxSpanPoints,
                    absDropThreshold: SharpDeclineDetector.paramAbsDrop);

                if(drawdownEvents.Count>0)
                {
                    results.Add("是");
                }
                else
                {
                    results.Add("否");
                }

            }

            return results;
        }

        private string FinalName = "";
        string ExtractNameDate(string path)
        {
            // Gets the file name without extension: "余落星_20250826_172004"
            string fileName = Path.GetFileNameWithoutExtension(path);

            // Split by underscore
            var parts = fileName.Split('_');
            if (parts.Length < 2)
                return string.Empty; // Not enough parts

            // Join the first and second parts with '_'
            return parts[0] + "_" + parts[1];
        }

        // "Load" button to fetch data for the currently typed/selected name.
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            string display = (cmbName.Text ?? string.Empty).Trim();
            if (!TryParseDisplayNameAndDate(display, out string name, out DateTime examDate))
            {
                MessageBox.Show("请选择或输入格式为 name_yyyy-MM-dd 的条目。", "无效格式", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string restDir = GetRestExcelPath();
            string stressDir = GetStressExcelPath();

            if (string.IsNullOrWhiteSpace(restDir) || !Directory.Exists(restDir) ||
                string.IsNullOrWhiteSpace(stressDir) || !Directory.Exists(stressDir))
            {
                MessageBox.Show("Rest / Stress 文件夹未配置或不存在。", "路径错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Find the best matching files (closest date within threshold) for given name + date.
            string restPath = FindBestExamFile(restDir, name, examDate);
            string stressPath = FindBestExamFile(stressDir, name, examDate);

            if (string.IsNullOrEmpty(restPath) || !File.Exists(restPath))
            {
                MessageBox.Show("未找到匹配的 Rest Excel 文件。", "缺少文件", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(stressPath) || !File.Exists(stressPath))
            {
                MessageBox.Show("未找到匹配的 Stress Excel 文件。", "缺少文件", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            this.FinalName = ExtractNameDate(restPath);

            try
            {
                // Import Rest
                var restImporter = new RestExcelReportImporter();
                var restResult = restImporter.ImportFromExcel(restPath);
                if (restResult != null)
                {
                    CopyRestPatientData(_restData, restResult.Patient);

                    restDataSource = restResult.DataItems ?? new List<DataItem>();
                    BindRestGrid(restDataSource);
                    PopulateRestUI(_restData);
                }

                // Import Stress
                var stressImporter = new StressExcelReportImporter();
                var stressResult = stressImporter.ImportFromExcel(stressPath);
                this.hasSharpDecline = false;
                if (stressResult != null)
                {
                    CopyStressPatientData(_stressData, stressResult.Patient);

                    stressDataSource = stressResult.DataItems ?? new List<DataItem>();
                    string bspPath = "";
                    TryGetBspFileForDisplay(display, out bspPath);

                    // List<string> sharpDecline = GetAllLeadDecline(bspPath);
                    // this.hasSharpDecline |= sharpDecline.Contains("是");

                    var stressCurveReader = new StressCurveShapeReader();
                    var stressCurves = stressCurveReader.Read(stressResult);

                    this.hasSharpDecline = StressCurveShapeReader.HasAnyNarrowTargetWave(stressCurves);

                    // stressDataSource.Add(dataItem); // need not show the value now.
                    BindStressGrid(stressDataSource);
                    PopulateStressUI(_stressData);
                }

                // Fill common top fields (prefer Rest; fallback to Stress for missing values)
                PopulateTopPatientInfo(_restData, _stressData);

                this.AnalyzeAcd(this.hasSharpDecline);

                this.trackBarCAD.CurrentLabelIndex = (int)this.analyzer.Result.CoronaryStenosisQuantitative;
                this.trackBarMI.CurrentLabelIndex = (int)this.analyzer.Result.IschemiaQuantitative;
                this.microCAD.Checked = analyzer.Result.CoronaryMicrocirculation == TwoState.Positive;
                this.bridge.Checked = analyzer.Result.MyocardialBridge == TwoState.Positive;

                // Optional: notify success
                // MessageBox.Show("导入完成。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("导入失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Threshold for pairing date within 1 day.
        private const double DateMatchThresholdDays = 1.0;

        // Parse "name_yyyy-MM-dd" where name can contain underscores.
        private bool TryParseDisplayNameAndDate(string display, out string name, out DateTime date)
        {
            name = string.Empty;
            date = default(DateTime);

            if (string.IsNullOrWhiteSpace(display))
                return false;

            int idx = display.LastIndexOf('_');
            if (idx <= 0 || idx == display.Length - 1)
                return false;

            string dateStr = display.Substring(idx + 1);
            string namePart = display.Substring(0, idx);

            DateTime dt;
            if (!DateTime.TryParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return false;

            name = namePart;
            date = dt;
            return true;
        }

        // Find the best matching file in directory for given name & near date.
        // Files are expected as "name_date_randomId.xlsx".
        private string FindBestExamFile(string directory, string name, DateTime anchorDate)
        {
            string best = null;
            double bestSeconds = double.MaxValue;

            foreach (var file in Directory.EnumerateFiles(directory, "*.xlsx", SearchOption.TopDirectoryOnly))
            {
                string stem = Path.GetFileNameWithoutExtension(file);
                string parsedName;
                DateTime parsedDate;

                if (!TryParseNameAndDate(stem, out parsedName, out parsedDate))
                    continue;

                if (!string.Equals(parsedName, name, StringComparison.OrdinalIgnoreCase))
                    continue;

                double diffDays = Math.Abs((parsedDate - anchorDate).TotalDays);
                if (diffDays < DateMatchThresholdDays)
                {
                    double diffSeconds = Math.Abs((parsedDate - anchorDate).TotalSeconds);
                    if (diffSeconds < bestSeconds)
                    {
                        bestSeconds = diffSeconds;
                        best = file;
                    }
                }
            }

            return best;
        }

        // Copy into readonly target instance.
        private void CopyRestPatientData(RestPatientData target, RestPatientData source)
        {
            if (target == null || source == null) return;

            target.Name = source.Name;
            target.Gender = source.Gender;
            target.Age = source.Age;
            target.Height = source.Height;
            target.Weight = source.Weight;
            target.BMI = source.BMI;
            target.MedName = source.MedName;

            target.RestingHeartRate = source.RestingHeartRate;
            target.HighFreqQRSDuration = source.HighFreqQRSDuration;
            target.PeakVoltageMax = source.PeakVoltageMax;
            target.PeakVoltageMin = source.PeakVoltageMin;
            target.PeakVoltageAvg12 = source.PeakVoltageAvg12;
            target.PeakVoltageAvgLimb = source.PeakVoltageAvgLimb;
            target.PeakVoltageAvgChest = source.PeakVoltageAvgChest;
            target.VoltageRatioLimbChest = source.VoltageRatioLimbChest;

            target.ECGAnalysisResult = source.ECGAnalysisResult;
            target.FinalAnalysisConclusion = source.FinalAnalysisConclusion;

            target.QRSAnalysisResult = source.QRSAnalysisResult;
            target.RiskLevel = source.RiskLevel;
            target.ECGFlag = source.ECGFlag;
            target.EcgReport = source.EcgReport;
        }

        private void CopyStressPatientData(StressPatientData target, StressPatientData source)
        {
            if (target == null || source == null) return;

            target.Name = source.Name;
            target.Gender = source.Gender;
            target.Age = source.Age;
            target.Height = source.Height;
            target.Weight = source.Weight;
            target.BMI = source.BMI;
            target.MedName = source.MedName;

            target.RestingHeartRate = source.RestingHeartRate;
            target.MaxHeartRate = source.MaxHeartRate;
            target.MaxHeartRateRatio = source.MaxHeartRateRatio;
            target.ExerciseDuration = source.ExerciseDuration;
            target.HighFreqQRSDuration = source.HighFreqQRSDuration;
            target.MaxVoltage = source.MaxVoltage;

            target.STAnalysisResult = source.STAnalysisResult;
            target.FinalAnalysisConclusion = source.FinalAnalysisConclusion;

            target.TargetHeartRate = source.TargetHeartRate;
            target.MinInitVoltage = source.MinInitVoltage;
            target.QRSAnalysisResult = source.QRSAnalysisResult;
            target.RiskLevel = source.RiskLevel;
            target.STFlag = source.STFlag;
        }

        // Bind Rest grid
        private void BindRestGrid(List<DataItem> data)
        {
            dgvRestIndicators.AutoGenerateColumns = false; // or keep false if you pre-defined columns to match DataItem properties
            dgvRestIndicators.DataSource = null;
            dgvRestIndicators.DataSource = new System.ComponentModel.BindingList<DataItem>(data);
            dgvRestIndicators.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        // Map original names -> UI-only display aliases.
        // Includes both ASCII () and full-width （） variants.
        private static readonly (string original, string alias)[] UiNameAliases = new[]
        {
            // Existing long Stress name
            ("高频QRS时间-强度曲线(波形)", "波形"),
            ("高频QRS时间-强度曲线（波形）", "波形"),

            // New shortened names
            ("相对下降值(%)",   "相对下降"),
            ("相对下降值（%）", "相对下降"),

            ("绝对下降值(μV)",   "绝对下降"),
            ("绝对下降值（μV）", "绝对下降"),

            ("初始电压(μV)",    "初始电压"),
            ("初始电压（μV）",  "初始电压"),
        };

        private static bool TryGetDisplayAlias(string original, out string alias)
        {
            alias = null;
            if (string.IsNullOrWhiteSpace(original))
                return false;

            foreach (var pair in UiNameAliases)
            {
                if (string.Equals(original, pair.original, StringComparison.OrdinalIgnoreCase))
                {
                    alias = pair.alias;
                    return true;
                }
            }
            return false;
        }

        // One handler for both Rest & Stress grids.
        // Only affects the "指标" column (bound to DataItem.Name).
        private void LeadGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;

            // Ensure we're formatting the "指标" column
            var col = grid.Columns[e.ColumnIndex];
            if (!string.Equals(col.HeaderText?.Trim(), "指标", StringComparison.Ordinal))
                return;

            if (e.Value is string s && TryGetDisplayAlias(s, out var alias))
            {
                e.Value = alias;
                e.FormattingApplied = true;
            }
        }

        // Bind Stress grid
        private void BindStressGrid(List<DataItem> data)
        {
            dgvStressIndicators.AutoGenerateColumns = false; // or keep false if you pre-defined columns
            dgvStressIndicators.DataSource = null;
            dgvStressIndicators.DataSource = new System.ComponentModel.BindingList<DataItem>(data);
            dgvStressIndicators.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        // Populate top patient info; prefer Rest, fallback to Stress if missing
        private void PopulateTopPatientInfo(RestPatientData rest, StressPatientData stress)
        {
            // Name at top is ComboBox already showing "name_date"; we keep it as-is.
            string gender = !string.IsNullOrWhiteSpace(rest?.Gender) ? rest.Gender : stress?.Gender;
            int age = (rest != null && rest.Age > 0) ? rest.Age : (stress?.Age ?? 0);
            float height = (rest != null && rest.Height > 0) ? rest.Height : (stress?.Height ?? 0);
            float weight = (rest != null && rest.Weight > 0) ? rest.Weight : (stress?.Weight ?? 0);
            float bmi = (rest != null && rest.BMI > 0) ? rest.BMI : (stress?.BMI ?? 0);

            txtGender.Text = gender ?? string.Empty;
            txtAge.Text = age > 0 ? age.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtHeight.Text = height > 0 ? height.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtWeight.Text = weight > 0 ? weight.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtBMI.Text = bmi > 0 ? bmi.ToString(CultureInfo.InvariantCulture) : string.Empty;

            // Medication
            string med = !string.IsNullOrWhiteSpace(rest?.MedName) ? rest.MedName : stress?.MedName;
            if (string.IsNullOrWhiteSpace(med))
            {
                rbMedNo.Checked = true;
                txtMedName.Visible = false;
                txtMedName.Text = string.Empty;
            }
            else
            {
                rbMedYes.Checked = true;
                txtMedName.Visible = true;
                txtMedName.Text = med;
            }
        }

        // Populate Rest UI controls
        private void PopulateRestUI(RestPatientData p)
        {
            if (p == null) return;

            // Numbers / simple fields
            txtRestRestingHeartRate.Text = p.RestingHeartRate > 0 ? p.RestingHeartRate.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtRestHighFreqQRSDuration.Text = p.HighFreqQRSDuration > 0 ? p.HighFreqQRSDuration.ToString(CultureInfo.InvariantCulture) : string.Empty;

            txtRestPeakVoltageMax.Text = p.PeakVoltageMax ?? string.Empty;
            txtRestPeakVoltageMin.Text = p.PeakVoltageMin ?? string.Empty;
            txtRestPeakVoltageAvg12.Text = p.PeakVoltageAvg12 ?? string.Empty;
            txtRestVoltageRatioLimbChest.Text = p.VoltageRatioLimbChest ?? string.Empty;

            // Apply radio-button logic
            ApplyRestAnalysisRadioFromRemark(p.ECGAnalysisResult ?? string.Empty);
            ApplyRestRiskLevelFromConclusion(p.FinalAnalysisConclusion ?? string.Empty);
        }

        // “高频QRS静息检测报告” risk level radios
        // Text format example: "高频QRS静息检测报告：存在风险"
        private void ApplyRestRiskLevelFromConclusion(string conclusion)
        {
            // Clear existing selection
            rbRestLowRisk.Checked = false;
            rbRestRiskExists.Checked = false;
            rbRestMediumRisk.Checked = false;
            rbRestHighRisk.Checked = false;
            rbRestExtremelyHighRisk.Checked = false;

            if (string.IsNullOrWhiteSpace(conclusion))
                return;

            string s = conclusion.Trim();

            // Extract the part after the colon if present
            int idx = s.IndexOf('：'); // full-width colon
            if (idx < 0) idx = s.IndexOf(':'); // ASCII colon fallback
            if (idx >= 0 && idx < s.Length - 1)
                s = s.Substring(idx + 1).Trim();

            // Check in order to avoid substring collisions.
            // e.g., "极高风险" contains "高风险" → check "极高风险" first.
            if (s.Contains("极高风险"))
            {
                rbRestExtremelyHighRisk.Checked = true;
                return;
            }

            if (s.Contains("高风险"))
            {
                rbRestHighRisk.Checked = true;
                return;
            }

            if (s.Contains("中风险"))
            {
                rbRestMediumRisk.Checked = true;
                return;
            }

            if (s.Contains("存在风险"))
            {
                rbRestRiskExists.Checked = true;
                return;
            }

            if (s.Contains("低风险"))
            {
                rbRestLowRisk.Checked = true;
                return;
            }

            // If nothing matched, leave all unchecked.
        }

        private void PopulateStressUI(StressPatientData p)
        {
            if (p == null) return;

            // TargetHeartRate not exported; keep whatever is present
            txtStressRestingHeartRate.Text = p.RestingHeartRate > 0 ? p.RestingHeartRate.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtStressMaxHeartRate.Text = p.MaxHeartRate > 0 ? p.MaxHeartRate.ToString(CultureInfo.InvariantCulture) : string.Empty;

            // Ratio as fraction (e.g., 0.85). Adjust formatting if you prefer percent.
            if (p.MaxHeartRateRatio > 0)
                txtStressMaxHeartRateRatio.Text = p.MaxHeartRateRatio.ToString("0.###", CultureInfo.InvariantCulture);
            else
                txtStressMaxHeartRateRatio.Text = string.Empty;

            string ToMmSs(int totalSeconds)
            {
                if (totalSeconds < 0)
                    throw new ArgumentOutOfRangeException(nameof(totalSeconds), "Seconds cannot be negative.");

                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;
                return $"{minutes:D2}:{seconds:D2}";
            }

            txtStressExerciseDuration.Text = p.ExerciseDuration > 0 ? ToMmSs(p.ExerciseDuration) : string.Empty;
            txtStressHighFreqQRSDuration.Text = p.HighFreqQRSDuration > 0 ? p.HighFreqQRSDuration.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtStressMaxVoltage.Text = p.MaxVoltage > 0 ? p.MaxVoltage.ToString(CultureInfo.InvariantCulture) : string.Empty;
            txtStressMinInitVoltage.Text = p.MinInitVoltage > 0 ? p.MinInitVoltage.ToString(CultureInfo.InvariantCulture) : string.Empty;

            // Optional: QRS analysis result if available
            if (!string.IsNullOrWhiteSpace(p.QRSAnalysisResult))
                txtStressPositiveCritical.Text = p.QRSAnalysisResult;

            // NEW: Apply radio-button logic for Stress
            ApplyStressAnalysisRadioFromRemark(p.STAnalysisResult ?? string.Empty);
            ApplyStressRiskLevelFromConclusion(p.FinalAnalysisConclusion ?? string.Empty);
        }
        // Group 1: “运动/负荷心电图报告” radios: 阳性 / 阴性 / 可疑阳性
        private void ApplyStressAnalysisRadioFromRemark(string remark)
        {
            // Clear existing selection
            rbStressPositive.Checked = false;
            rbStressNegative.Checked = false;
            rbStressSuspectedPositive.Checked = false;

            if (string.IsNullOrWhiteSpace(remark))
                return;

            string s = remark.Trim();

            // Order matters: "可疑阳性" contains "阳性"
            if (s.Contains("可疑阳性"))
            {
                rbStressSuspectedPositive.Checked = true;
                return;
            }

            if (s.Contains("阳性"))
            {
                rbStressPositive.Checked = true;
                return;
            }

            if (s.Contains("阴性"))
            {
                rbStressNegative.Checked = true;
                return;
            }

            // If nothing matched, leave all unchecked.
        }

        // Group 2: 高频QRS负荷检测报告 风险等级
        // Example formats:
        //   "高频QRS负荷检测报告：存在风险"
        //   "高频QRS运动检测报告: 极高风险"
        private void ApplyStressRiskLevelFromConclusion(string conclusion)
        {
            // Clear existing selection
            rbStressLowRisk.Checked = false;
            rbStressRiskExists.Checked = false;
            rbStressMediumRisk.Checked = false;
            rbStressHighRisk.Checked = false;
            rbStressExtremelyHighRisk.Checked = false;

            if (string.IsNullOrWhiteSpace(conclusion))
                return;

            string s = conclusion.Trim();

            // Extract the part after the colon, if present.
            int idx = s.IndexOf('：'); // full-width colon
            if (idx < 0) idx = s.IndexOf(':'); // ASCII colon fallback
            if (idx >= 0 && idx < s.Length - 1)
                s = s.Substring(idx + 1).Trim();

            // Check in order to avoid substring collisions ("极高风险" contains "高风险")
            if (s.Contains("极高风险"))
            {
                rbStressExtremelyHighRisk.Checked = true;
                return;
            }

            if (s.Contains("高风险"))
            {
                rbStressHighRisk.Checked = true;
                return;
            }

            if (s.Contains("中风险"))
            {
                rbStressMediumRisk.Checked = true;
                return;
            }

            // Some documents may use "存在风险" or "有风险"
            if (s.Contains("存在风险") || s.Contains("有风险"))
            {
                rbStressRiskExists.Checked = true;
                return;
            }

            if (s.Contains("低风险"))
            {
                rbStressLowRisk.Checked = true;
                return;
            }

            // If nothing matched, leave all unchecked.
        }
        // Reuse your existing filename parser; this version is .NET 4.8 compatible.

        private bool TryParseDateFlexible(string s, out DateTime dt)
        {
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
    }

}