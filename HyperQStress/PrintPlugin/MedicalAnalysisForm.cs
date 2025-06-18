using HyperQAnalysis;
using Persistence.DataObj;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class MedicalAnalysisForm : Form
    {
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

        private GroupBox grpSTAnalysis;
        private RadioButton rbPositive;
        private RadioButton rbNegative;
        private RadioButton rbSuspectedNegative;
        private TextBox txtSTAnalysisRemark;

        private GroupBox grpQRSAnalysis;
        private TextBox txtPositiveCritical;

        private TextBox txtMedName;

        private GroupBox grpRiskLevel;
        private Label lblRiskLevel;
        private RadioButton rbLowRisk;
        private RadioButton rbRiskExists;
        private RadioButton rbMediumRisk;
        private RadioButton rbHighRisk;
        private RadioButton rbExtremelyHighRisk;

        private Button btnPrint;
        private Button btnClose;

        // put with the other fields
        private bool _suspendEvents = false;          // prevents re-entrant TextChanged loops
        private const double TARGET_FACTOR = 0.85;    // 85 %

        private TestManager testManager;
        private DataManager dataManager;

        

        // --- in-memory object updated live ---
        private readonly PatientData _data = new PatientData();

        public MedicalAnalysisForm()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.MedicalAnalysisForm_Load);
        }


        private void InitializeComponent()
        {
            this.Text = "数据显示";
            this.Size = new Size(710, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Helper function
            Action<TextBox, string, Point, Size> Wire = delegate (TextBox tb, string tag, Point loc, Size size)
            {
                tb.Location = loc;
                tb.Size = size;
                tb.Tag = tag;
                tb.TextChanged += TextBox_TextChanged;
            };

            // Top section – Patient info
            Label lblName = new Label { Text = "姓名:", Location = new Point(20, 20), Size = new Size(40, 20) };
            txtName = new TextBox();
            Wire(txtName, "Name", new Point(65, 18), new Size(150, 20));

            Label lblAge = new Label { Text = "年龄:", Location = new Point(230, 20), Size = new Size(40, 20) };
            txtAge = new TextBox();
            Wire(txtAge, "Age", new Point(275, 18), new Size(100, 20));

            Label lblGender = new Label { Text = "性别:", Location = new Point(390, 20), Size = new Size(40, 20) };
            txtGender = new TextBox();
            Wire(txtGender, "Gender", new Point(435, 18), new Size(50, 20));

            Label lblTargetHR = new Label { Text = "目标心率:", Location = new Point(510, 20), Size = new Size(60, 20) };
            txtTargetHeartRate = new TextBox();
            Wire(txtTargetHeartRate, "TargetHeartRate", new Point(575, 18), new Size(100, 20));

            // 48小时内用药名称
            Label lblMedName = new Label
            {
                Text = "48小时内用药名称:",
                Location = new Point(20, 50),
                Size = new Size(130, 20)
            };
            txtMedName = new TextBox();
            Wire(txtMedName, "MedName", new Point(155, 48), new Size(300, 20));

            // Heart-rate parameters
            Label lblMaxHR = new Label { Text = "最大心率:", Location = new Point(20, 80), Size = new Size(60, 20) };
            txtMaxHeartRate = new TextBox();
            Wire(txtMaxHeartRate, "MaxHeartRate", new Point(85, 78), new Size(130, 20));

            Label lblMaxHRRatio = new Label { Text = "最大心率比值:", Location = new Point(230, 80), Size = new Size(85, 20) };
            txtMaxHeartRateRatio = new TextBox();
            Wire(txtMaxHeartRateRatio, "MaxHeartRateRatio", new Point(320, 78), new Size(130, 20));

            Label lblMaxVolt = new Label { Text = "最大电压(μV):", Location = new Point(465, 80), Size = new Size(85, 20) };
            txtMaxVoltage = new TextBox();
            Wire(txtMaxVoltage, "MaxVoltage", new Point(555, 78), new Size(120, 20));

            Label lblRestingHR = new Label { Text = "静息心率:", Location = new Point(20, 110), Size = new Size(60, 20) };
            txtRestingHeartRate = new TextBox();
            Wire(txtRestingHeartRate, "RestingHeartRate", new Point(85, 108), new Size(130, 20));

            Label lblHighFreqQRS = new Label { Text = "高频QRS时限:", Location = new Point(230, 110), Size = new Size(85, 20) };
            txtHighFreqQRSDuration = new TextBox();
            Wire(txtHighFreqQRSDuration, "HighFreqQRSDuration", new Point(320, 108), new Size(130, 20));

            Label lblExerciseDur = new Label { Text = "运动时长(mm):", Location = new Point(465, 110), Size = new Size(85, 20) };
            txtExerciseDuration = new TextBox();
            Wire(txtExerciseDuration, "ExerciseDuration", new Point(555, 108), new Size(120, 20));

            // DataGridView (no live binding here)
            dgvIndicators = new DataGridView
            {
                Location = new Point(20, 150),
                Size = new Size(650, 200),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = false,
                RowHeadersWidth = 80
            };
            dgvIndicators.Columns.Add("Indicator", "指标");
            dgvIndicators.Columns[0].Width = 80;
            foreach (string lead in new[] { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" })
            {
                dgvIndicators.Columns.Add(lead, lead);
                dgvIndicators.Columns[lead].Width = 40;
            }

            // ST Analysis
            grpSTAnalysis = new GroupBox
            {
                Text = "运动负荷ST段心肌缺血数据分析",
                Location = new Point(20, 360),
                Size = new Size(675, 130)
            };
            rbPositive = new RadioButton { Text = "阳性", Location = new Point(20, 25) };
            rbNegative = new RadioButton { Text = "阴性", Location = new Point(150, 25) };
            rbSuspectedNegative = new RadioButton { Text = "可疑阴性", Location = new Point(280, 25) };
            txtSTAnalysisRemark = new TextBox();
            Wire(txtSTAnalysisRemark, "STAnalysisResult", new Point(20, 60), new Size(630, 55));
            txtSTAnalysisRemark.Multiline = true;
            txtSTAnalysisRemark.ScrollBars = ScrollBars.Vertical;
            grpSTAnalysis.Controls.AddRange(new Control[] { rbPositive, rbNegative, rbSuspectedNegative, txtSTAnalysisRemark });

            // Radio events
            rbPositive.CheckedChanged += Radio_CheckedChanged;
            rbNegative.CheckedChanged += Radio_CheckedChanged;
            rbSuspectedNegative.CheckedChanged += Radio_CheckedChanged;

            // QRS Analysis
            grpQRSAnalysis = new GroupBox
            {
                Text = "高频QRS心肌缺血数据分析",
                Location = new Point(20, 505),
                Size = new Size(675, 60)
            };
            Label lblPositiveCritical = new Label { Text = "阳性/临界号等:", Location = new Point(20, 25) };
            txtPositiveCritical = new TextBox();
            Wire(txtPositiveCritical, "QRSAnalysisResult", new Point(125, 23), new Size(400, 20));
            grpQRSAnalysis.Controls.AddRange(new Control[] { lblPositiveCritical, txtPositiveCritical });

            // Risk Level group
            grpRiskLevel = new GroupBox
            {
                Text = "高频QRS心肌缺血数据分析",
                Location = new Point(20, 575),
                Size = new Size(675, 70)
            };
            lblRiskLevel = new Label { Text = "心肌细胞缺血风险等级：", Location = new Point(10, 30) };
            rbLowRisk = new RadioButton { Text = "低风险", Location = new Point(160, 28), Size = new Size(80, 20) };
            rbRiskExists = new RadioButton { Text = "存在风险", Location = new Point(240, 28), Size = new Size(80, 20) };
            rbMediumRisk = new RadioButton { Text = "中风险", Location = new Point(320, 28), Size = new Size(80, 20) };
            rbHighRisk = new RadioButton { Text = "高风险", Location = new Point(400, 28), Size = new Size(80, 20) };
            rbExtremelyHighRisk = new RadioButton { Text = "极高风险", Location = new Point(480, 28), Size = new Size(80, 20) };
            grpRiskLevel.Controls.AddRange(new Control[] { lblRiskLevel, rbLowRisk, rbRiskExists, rbMediumRisk, rbHighRisk, rbExtremelyHighRisk });

            // Radio events
            rbLowRisk.CheckedChanged += Radio_CheckedChanged;
            rbRiskExists.CheckedChanged += Radio_CheckedChanged;
            rbMediumRisk.CheckedChanged += Radio_CheckedChanged;
            rbHighRisk.CheckedChanged += Radio_CheckedChanged;
            rbExtremelyHighRisk.CheckedChanged += Radio_CheckedChanged;

            // Buttons
            btnPrint = new Button { Text = "打印", Location = new Point(450, 670), Size = new Size(100, 30) };
            btnPrint.Click += BtnPrint_Click;
            btnClose = new Button { Text = "关闭", Location = new Point(550, 670), Size = new Size(100, 30) };
            btnClose.Click += BtnClose_Click;

            // Add to form
            this.Controls.AddRange(new Control[]
            {
                lblName, txtName, lblAge, txtAge, lblGender, txtGender, lblTargetHR, txtTargetHeartRate,
                lblMedName, txtMedName,
                lblMaxHR, txtMaxHeartRate, lblMaxHRRatio, txtMaxHeartRateRatio, lblMaxVolt, txtMaxVoltage,
                lblRestingHR, txtRestingHeartRate, lblHighFreqQRS, txtHighFreqQRSDuration, lblExerciseDur, txtExerciseDuration,
                dgvIndicators,
                grpSTAnalysis,
                grpQRSAnalysis,
                grpRiskLevel,
                btnPrint, btnClose
            });
        }

        // TextChanged handler as before...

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
            }
            else if (tb == txtSTAnalysisRemark)
            {
                _data.STAnalysisResult = txt;
            }
            else if (tb == txtPositiveCritical)
            {
                _data.QRSAnalysisResult = txt;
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
                double ratio = ((double)maxHr / (220 - _data.Age)) ;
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

            string formatted = mm.ToString("00") + ":" + ss.ToString("00") + " 分钟";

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


        private void MedicalAnalysisForm_Load(object sender, EventArgs e)
        {
            testManager = TestManager.GetInstance();
            dataManager = DataManager.GetInstance();

            if (testManager != null && testManager.PatientInfo != null)
            {
                PopulatePatientInfo(testManager.PatientInfo);
            }

            // NEW: pull QRS duration from the device / analysis engine
            RefreshQrsDuration();
            RefreshExerciseDuration();   
            RefreshMaxHeartRate(); 
        }

        // CheckedChanged handler – classic style for .NET 4.8
        private void Radio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;

            // ST group
            if (rb == rbPositive)
            {
                _data.STFlag = "Positive";
            }
            else if (rb == rbNegative)
            {
                _data.STFlag = "Negative";
            }
            else if (rb == rbSuspectedNegative)
            {
                _data.STFlag = "SuspectedNegative";
            }

            // Risk group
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
        }

        // ❶ Put this inside MedicalAnalysisForm (anywhere after the ctor)
        private void PopulatePatientInfo(PatientInfo p)
        {
            if (p == null) return;

            // Name  = FirstName + “ ” + LastName
            string fullName = (p.FirstName ?? string.Empty).Trim() +
                              " " +
                              (p.LastName ?? string.Empty).Trim();
            fullName = fullName.Trim();

            // Age   = full-year difference from BirthDate
            int age = 0;
            if (p.BirthDate != DateTime.MinValue)
            {
                DateTime today = DateTime.Today;
                age = today.Year - p.BirthDate.Year;
                if (p.BirthDate > today.AddYears(-age)) age--;
            }

            // Gender = “男/女” (change to “Male/Female” if you prefer)
            string gender = p.IsMale ? "男" : "女";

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

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "姓名: " + _data.Name + "\n年龄: " + _data.Age + "\n目标心率: " + _data.TargetHeartRate +
                "\nST分析判定: " + _data.STFlag + "\n风险等级: " + _data.RiskLevel + "\n药物: " + _data.MedName,
                "当前输入内容", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void LoadPatientData(PatientData data)
        {
            if (data == null) return;
            _data.Name = data.Name; txtName.Text = data.Name;
            _data.Age = data.Age; txtAge.Text = data.Age.ToString();
            _data.Gender = data.Gender; txtGender.Text = data.Gender;
            _data.TargetHeartRate = data.TargetHeartRate; txtTargetHeartRate.Text = data.TargetHeartRate.ToString();
            _data.MaxHeartRate = data.MaxHeartRate; txtMaxHeartRate.Text = data.MaxHeartRate.ToString();
            _data.MaxHeartRateRatio = data.MaxHeartRateRatio; txtMaxHeartRateRatio.Text = data.MaxHeartRateRatio.ToString();
            _data.MaxVoltage = data.MaxVoltage; txtMaxVoltage.Text = data.MaxVoltage.ToString();
            _data.RestingHeartRate = data.RestingHeartRate; txtRestingHeartRate.Text = data.RestingHeartRate.ToString();
            _data.HighFreqQRSDuration = data.HighFreqQRSDuration; txtHighFreqQRSDuration.Text = data.HighFreqQRSDuration.ToString();
            _data.ExerciseDuration = data.ExerciseDuration; txtExerciseDuration.Text = data.ExerciseDuration.ToString();
            _data.MedName = data.MedName; txtMedName.Text = data.MedName;
            _data.QRSAnalysisResult = data.QRSAnalysisResult; txtPositiveCritical.Text = data.QRSAnalysisResult;
            _data.STAnalysisResult = data.STAnalysisResult; txtSTAnalysisRemark.Text = data.STAnalysisResult;
            _data.STFlag = data.STFlag;
            _data.RiskLevel = data.RiskLevel;

            // Restore radio button state:
            // ST flag
            if (data.STFlag == "Positive") rbPositive.Checked = true;
            else if (data.STFlag == "Negative") rbNegative.Checked = true;
            else if (data.STFlag == "SuspectedNegative") rbSuspectedNegative.Checked = true;

            // Risk level
            if (data.RiskLevel == "LowRisk") rbLowRisk.Checked = true;
            else if (data.RiskLevel == "RiskExists") rbRiskExists.Checked = true;
            else if (data.RiskLevel == "MediumRisk") rbMediumRisk.Checked = true;
            else if (data.RiskLevel == "HighRisk") rbHighRisk.Checked = true;
            else if (data.RiskLevel == "ExtremelyHighRisk") rbExtremelyHighRisk.Checked = true;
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
        public int MaxVoltage { get; set; }
        public int RestingHeartRate { get; set; }
        public int HighFreqQRSDuration { get; set; }
        public int ExerciseDuration { get; set; }
        public string STAnalysisResult { get; set; }
        public string QRSAnalysisResult { get; set; }
        public string RiskLevel { get; set; }
        public string MedName { get; set; }
        // NEW field for ST radio group
        public string STFlag { get; set; }
    }

    class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MedicalAnalysisForm());
        }
    }
}