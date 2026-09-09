using GemBox.Spreadsheet;
using GUIUtils;
using HyperQAnalysis;
using HyperQAnalysis.Printouts;
using HyperQAnalysis.Settings;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Persistence.DataObj;
using PgReader;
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

        private GroupBox grpSTAnalysis;
        private RadioButton rbPositive;
        private RadioButton rbNegative;
        private RadioButton rbSuspectedPositive;
        private TextBox txtSTAnalysisRemark;
        private TextBox finalAnalysisConclusion;

        private GroupBox grpQRSAnalysis;
        private TextBox txtPositiveCritical;

        private TextBox txtMedName;
        private TextBox txtMinInitVotage;

        private GroupBox grpRiskLevel;
        private Label lblRiskLevel;
        private RadioButton rbLowRisk;
        private RadioButton rbRiskExists;
        private RadioButton rbMediumRisk;
        private RadioButton rbHighRisk;
        private RadioButton rbExtremelyHighRisk;

        private RadioButton rbMedYes;
        private RadioButton rbMedNo;

        private Button btnPrint;
        private Button btnSavePdf;
        private Button btnClose;

        // put with the other fields
        private bool _suspendEvents = false;          // prevents re-entrant TextChanged loops
        private const double TARGET_FACTOR = 0.85;    // 85 %

        private TestManager testManager;
        private DataManager dataManager;
        private HRTrend hRTrend;
        private HQHandler GetHQHandler => dataManager?.HQHandler; // helper for HQHandler access

        private List<DataItem> dataSource = new List<DataItem>();

        // Layout of the report template installed under Templates\ - decides both the cell
        // addresses the exporter writes to and which pair of lead rows the grid is built
        // from (阳性/临界导联 or 第一/第二等级关注导联). Resolved on load.
        private StressReportTemplate _reportTemplate = StressReportTemplate.Graded;

        private readonly PrintForm _hostPrintForm;
        private ComboBox cmbPrinters;          // ← NEW
        private TextBox txtHeight;
        private TextBox txtWeight;

        private PostgreSQLReader postgreSQLReader;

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
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY"); // or your key
            InitializeComponent();
            this.Move += (s, e) => { if (adviceForm?.Visible == true) PositionAdviceFormToRight(); };
            this.Resize += (s, e) => { if (adviceForm?.Visible == true) PositionAdviceFormToRight(); };
            this.Load += new EventHandler(this.MedicalAnalysisForm_Load);

            _hostPrintForm = hostPrintForm;   // keep it for later use

            UpdatePrintButtonState();
        }

        private void InitializeComponent()
        {
            this.Text = "数据显示";
            this.Size = new Size(710, 860);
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
            Wire(txtName, "Name", new Point(65, 18), new Size(80, 20));

            Label lblAge = new Label { Text = "年龄:", Location = new Point(150, 20), Size = new Size(40, 20) };
            txtAge = new TextBox();
            Wire(txtAge, "Age", new Point(195, 18), new Size(35, 20));

            Label lblGender = new Label { Text = "性别:", Location = new Point(235, 20), Size = new Size(40, 20) };
            txtGender = new TextBox();
            Wire(txtGender, "Gender", new Point(280, 18), new Size(25, 20));

            Label lblHeight = new Label { Text = "身高(cm):", Location = new Point(315, 20), Size = new Size(60, 20) };
            txtHeight = new TextBox();
            Wire(txtHeight, "Height", new Point(380, 18), new Size(50, 20));

            // Weight
            Label lblWeight = new Label { Text = "体重(kg):", Location = new Point(450, 20), Size = new Size(60, 20) };
            txtWeight = new TextBox();
            Wire(txtWeight, "Weight", new Point(520, 18), new Size(50, 20));

            Label lblTargetHR = new Label { Text = "目标心率:", Location = new Point(580, 20), Size = new Size(60, 20) };
            txtTargetHeartRate = new TextBox();
            Wire(txtTargetHeartRate, "TargetHeartRate", new Point(640, 18), new Size(40, 20));

            // 48小时内用药名称
            Label lblMedName = new Label
            {
                Text = "48小时内用药(必选):",
                Location = new Point(20, 50),
                Size = new Size(120, 20)
            };

            // --- Add two radio buttons next to the label ---
            rbMedYes = new RadioButton
            {
                Text = "是",
                Location = new Point(140, 50),
                Size = new Size(40, 20)
            };
            rbMedNo = new RadioButton
            {
                Text = "否",
                Location = new Point(180, 50),
                Size = new Size(40, 20),
                Checked = false
            };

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

            Wire(txtMedName, "MedName", new Point(250, 48), new Size(200, 20));

            Label lblMinInitVotage = new Label
            {
                Text = "最小初始电压(μV):",
                Location = new Point(465, 50),
                Size = new Size(110, 20)
            };
            txtMinInitVotage = new TextBox();
            Wire(txtMinInitVotage, "MinInitVotage", new Point(585, 50), new Size(100, 20));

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

            Label lblHighFreqQRS = new Label { Text = "高频QRS时限(mm):", Location = new Point(230, 110), Size = new Size(110, 20) };
            txtHighFreqQRSDuration = new TextBox();
            Wire(txtHighFreqQRSDuration, "HighFreqQRSDuration", new Point(350, 108), new Size(100, 20));

            Label lblExerciseDur = new Label { Text = "运动时长(min):", Location = new Point(465, 110), Size = new Size(85, 20) };
            txtExerciseDuration = new TextBox();
            Wire(txtExerciseDuration, "ExerciseDuration", new Point(555, 108), new Size(120, 20));

            // DataGridView (no live binding here)
            dgvIndicators = new DataGridView
            {
                Location = new Point(20, 140),
                Size = new Size(650, 210),
                /* --- new: lock the grid --- */
                ReadOnly = true,                                   // user cannot start editing
                EditMode = DataGridViewEditMode.EditProgrammatically, // F2 / double-click disabled
                /* --------------------------------------------- */
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersWidth = 40
            };
            dgvIndicators.CellClick += DgvIndicators_CellClick;
            dgvIndicators.Columns.Add("Indicator", "指标");
            dgvIndicators.Columns[0].Width = 125;
            foreach (string lead in new[] { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" })
            {
                dgvIndicators.Columns.Add(lead, lead);
                dgvIndicators.Columns[lead].Width = 40;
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


            // ST Analysis
            grpSTAnalysis = new GroupBox
            {
                Text = "运动负荷ST段心肌缺血数据分析",
                Location = new Point(20, 360),
                Size = new Size(650, 130)
            };
            rbPositive = new RadioButton { Text = "阳性", Location = new Point(20, 25) };
            rbNegative = new RadioButton { Text = "阴性", Location = new Point(150, 25) };
            rbSuspectedPositive = new RadioButton { Text = "可疑阳性", Location = new Point(280, 25) };
            txtSTAnalysisRemark = new TextBox();
            txtSTAnalysisRemark.Text = "详情参见运动负荷检测报告相关页";
            Wire(txtSTAnalysisRemark, "STAnalysisResult", new Point(20, 60), new Size(630, 55));
            txtSTAnalysisRemark.Multiline = true;
            txtSTAnalysisRemark.ScrollBars = ScrollBars.Vertical;
            grpSTAnalysis.Controls.AddRange(new Control[] { rbPositive, rbNegative, rbSuspectedPositive, txtSTAnalysisRemark });

            // Radio events
            rbPositive.CheckedChanged += Radio_CheckedChanged;
            rbNegative.CheckedChanged += Radio_CheckedChanged;
            rbSuspectedPositive.CheckedChanged += Radio_CheckedChanged;

            // QRS Analysis
            grpQRSAnalysis = new GroupBox
            {
                Text = "高频QRS心肌缺血数据分析",
                Location = new Point(20, 505),
                Size = new Size(650, 60)
            };
            Label lblPositiveCritical = new Label { Text = "阳性/临界导联:", Location = new Point(20, 25) };
            txtPositiveCritical = new TextBox();
            Wire(txtPositiveCritical, "QRSAnalysisResult", new Point(125, 23), new Size(400, 20));
            grpQRSAnalysis.Controls.AddRange(new Control[] { lblPositiveCritical, txtPositiveCritical });

            // Risk Level group
            grpRiskLevel = new GroupBox
            {
                Text = "心肌细胞缺血风险等级",
                Location = new Point(20, 575),
                Size = new Size(650, 200)
            };

            rbLowRisk = new RadioButton { Text = "低风险", Location = new Point(20, 28), Size = new Size(80, 20) };
            rbRiskExists = new RadioButton { Text = "存在风险", Location = new Point(100, 28), Size = new Size(80, 20) };
            rbMediumRisk = new RadioButton { Text = "中风险", Location = new Point(180, 28), Size = new Size(80, 20) };
            rbHighRisk = new RadioButton { Text = "高风险", Location = new Point(260, 28), Size = new Size(80, 20) };
            rbExtremelyHighRisk = new RadioButton { Text = "极高风险", Location = new Point(340, 28), Size = new Size(80, 20) };
            btnShowAdvice = new Button
            {
                Name = "btnShowAdvice",
                Text = "显示建议>>",
                AutoSize = true,
                Location = new Point(
                    rbExtremelyHighRisk.Location.X + rbExtremelyHighRisk.Width + 140, // 10px gap to the right
                    rbExtremelyHighRisk.Location.Y - 2 // slight vertical align tweak
                )
            };
            btnShowAdvice.Click += BtnShowAdvice_Click;

            finalAnalysisConclusion = new TextBox();
            finalAnalysisConclusion.Multiline = true;
            finalAnalysisConclusion.ScrollBars = ScrollBars.Vertical;
            Wire(finalAnalysisConclusion, "FinalAnalysisConclusion", new Point(10, 50), new Size(630, 125));

            grpRiskLevel.Controls.AddRange(new Control[] { rbLowRisk, rbRiskExists, rbMediumRisk, rbHighRisk, rbExtremelyHighRisk, btnShowAdvice, finalAnalysisConclusion, });

            // Radio events
            rbLowRisk.CheckedChanged += Radio_CheckedChanged;
            rbRiskExists.CheckedChanged += Radio_CheckedChanged;
            rbMediumRisk.CheckedChanged += Radio_CheckedChanged;
            rbHighRisk.CheckedChanged += Radio_CheckedChanged;
            rbExtremelyHighRisk.CheckedChanged += Radio_CheckedChanged;

            // Buttons
            btnSavePdf = new Button { Text = "保存PDF", Location = new Point(350, 780), Size = new Size(100, 30) };
            btnSavePdf.Click += async (sender, e) => await BtnSavePdf_ClickAsync(sender, e);
            btnPrint = new Button { Text = "打印", Location = new Point(450, 780), Size = new Size(100, 30) };
            btnPrint.Click += async (sender, e) => await BtnPrint_ClickAsync(sender, e);
            btnClose = new Button { Text = "关闭", Location = new Point(550, 780), Size = new Size(100, 30) };
            btnClose.Click += BtnClose_Click;


            Label chooseDefaultPrinter = new Label { Text = "修改系统默认打印机：", Location = new Point(40, 790), Size = new Size(130, 20) };

            // PRINTER  SELECTOR — NEW —
            cmbPrinters = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(190, 785),   // just left of “打印”
                Size = new Size(140, 24)
            };
            // fill with installed devices
            foreach (string p in PrinterSettings.InstalledPrinters)
                cmbPrinters.Items.Add(p);

            // select Windows default
            string def = new PrinterSettings().PrinterName;
            if (cmbPrinters.Items.Contains(def))
                cmbPrinters.SelectedItem = def;
            else if (cmbPrinters.Items.Count > 0)
                cmbPrinters.SelectedIndex = 0;

            cmbPrinters.SelectedIndexChanged += CmbPrinters_SelectedIndexChanged;


            // Add to form
            this.Controls.AddRange(new Control[]
            {
                lblName, txtName, lblAge, txtAge, lblGender, txtGender,
                lblHeight, txtHeight, lblWeight, txtWeight,
                lblTargetHR, txtTargetHeartRate,
                lblMedName, rbMedYes, rbMedNo, txtMedName, lblMinInitVotage, txtMinInitVotage,
                lblMaxHR, txtMaxHeartRate, lblMaxHRRatio, txtMaxHeartRateRatio, lblMaxVolt, txtMaxVoltage,
                lblRestingHR, txtRestingHeartRate, lblHighFreqQRS, txtHighFreqQRSDuration, lblExerciseDur, txtExerciseDuration,
                dgvIndicators,
                grpSTAnalysis,
                grpQRSAnalysis,chooseDefaultPrinter,
                grpRiskLevel, cmbPrinters,
                btnSavePdf, btnPrint, btnClose
            });
        }

        // Enables/disables the Print button depending on whether either
        // “是” or “否” has been chosen
        private void UpdatePrintButtonState()
        {
            if (rbMedYes.Checked)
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

        // Handles both radio buttons
        private void MedRadio_CheckedChanged(object sender, EventArgs e)
        {
            // Show / hide the medication-name textbox
            txtMedName.Visible = rbMedYes.Checked;

            // Re-evaluate the Print button state
            UpdatePrintButtonState();
        }

        private void PopulateDataSource(ref List<DataItem> dataSource)
        {
            // The first two rows depend on the installed template: the older one asks for
            // 阳性导联/临界导联, the newer one for the two 关注导联 grades.
            if (_reportTemplate.GradedLeadLevels)
            {
                dataSource.Add(GetLevel1LeadNames());
                dataSource.Add(GetLevel2LeadNames());
            }
            else
            {
                dataSource.Add(GetPositiveLeadNames());
                dataSource.Add(GetSignificantLeadNames());
            }

            dataSource.Add(GetWaveType());
            dataSource.Add(GetRelativeDecrease());
            dataSource.Add(GetAbsoluteDescrease());
            dataSource.Add(GetInitVoltage());
            //dataSource.Add(GetMaxVoltage());
            dataSource.Add(GetNoisyLeadNames());

        }

        /* ====================================================== */
        /*  第一/第二等级关注导联 (Sprint_template.xlsx)            */
        /*  Selected by the thresholds the template prints in the */
        /*  row labels themselves, on the same two values as the  */
        /*  相对下降值(%) / 绝对下降值(μV) rows below.              */
        /* ====================================================== */

        private const float GRADED_ABSOLUTE_DECREASE = 1f;        // 绝对下降 > 1μV
        private const float GRADED_LEVEL1_RELATIVE_DECREASE = 50f; // 第一等级: 相对下降 > 50%
        private const float GRADED_LEVEL2_RELATIVE_DECREASE = 40f; // 第二等级: 相对下降 40-50%

        /// <summary>
        /// 第一等级关注导联（相对下降>50%，绝对下降>1μV）
        /// </summary>
        private DataItem GetLevel1LeadNames()
        {
            return GetGradedLeadNames(StressReportTemplate.LEVEL1_LEAD_NAME,
                                      rel => rel > GRADED_LEVEL1_RELATIVE_DECREASE);
        }

        /// <summary>
        /// 第二等级关注导联（相对下降40-50%，绝对下降>1μV）
        /// </summary>
        private DataItem GetLevel2LeadNames()
        {
            return GetGradedLeadNames(StressReportTemplate.LEVEL2_LEAD_NAME,
                                      rel => rel >= GRADED_LEVEL2_RELATIVE_DECREASE
                                          && rel <= GRADED_LEVEL1_RELATIVE_DECREASE);
        }

        /// <summary>
        /// Builds a DataItem whose per-lead fields contain the lead name when that lead's
        /// relative reduction falls in the given band and its absolute reduction exceeds
        /// 1μV; otherwise the fields are set to an empty string. A lead with no reduction
        /// value at all (NaN) never matches.
        /// </summary>
        private DataItem GetGradedLeadNames(string name, Func<float, bool> relativeDecreaseMatches)
        {
            var dataItem = new DataItem
            {
                Name = name
            };

            HQHandler hQHandler = GetHQHandler;
            if (hQHandler == null) return dataItem;

            for (int i = 0; i <= (int)LeadName.V6; i++)
            {
                float relativeDecrease = hQHandler.GetRCQRel(i);   // 相对下降值(%)
                float absoluteDecrease = hQHandler.GetRCQDiff(i);  // 绝对下降值(μV)

                bool matches = absoluteDecrease > GRADED_ABSOLUTE_DECREASE
                            && relativeDecreaseMatches(relativeDecrease);
                string value = matches ? ((LeadName)i).ToString() : string.Empty;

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
                // Load Excel data each time we open (or guard with a flag if you prefer one-time load)
                LoadAdviceFromExcel(adviceForm);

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


        private void LoadAdviceFromExcel(Form adviceForm)
        {
            if (!(adviceForm?.Tag is AdviceFormState state)) return;

            var excelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "Sdiagnosis.xlsx");
            if (!File.Exists(excelPath))
            {
                MessageBox.Show("未找到文件：Templates/Sdiagnosis.xlsx");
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

            // Manually trigger the load logic to populate _data and dataSource
            // because ShowDialog() isn't being called.
            MedicalAnalysisForm_Load(this, EventArgs.Empty);

            try
            {
                // 1. Get Excel template path
                string templatePath = GetTemplatePath();

                // 2. Create the target reports folder
                string parentDir = Directory.GetParent(Application.StartupPath).FullName;
                string reportsDir = Path.Combine(parentDir, "reports");
                Directory.CreateDirectory(reportsDir);

                // 3. Build the output file name
                string timeStamp = testManager?.AnalysisTestInfo != null
                    ? testManager.AnalysisTestInfo.StartTime.ToString("yyyyMMdd_HHmmss")
                    : DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string safeName = string.IsNullOrWhiteSpace(_data.Name)
                    ? "报告"
                    : new string(_data.Name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());

                string outputPath = Path.Combine(reportsDir, $"{safeName}_{timeStamp}.xlsx");

                // 4. Create exporter and set the path
                ExcelReportExporter exporter = new ExcelReportExporter(templatePath, _data, dataSource);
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
        private void SetTextSilently(TextBox box, string value)
        {
            _suspendEvents = true;
            box.Text = value;
            _suspendEvents = false;
        }

        private void Radio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Checked) return;

            // ---------- ST-analysis group ----------
            if (rb == rbPositive)
            {
                _data.STFlag = "Positive";
                SetTextSilently(txtSTAnalysisRemark, "阳性");
                _data.STAnalysisResult = "阳性";
            }
            else if (rb == rbNegative)
            {
                _data.STFlag = "Negative";
                SetTextSilently(txtSTAnalysisRemark, "阴性");
                _data.STAnalysisResult = "阴性";
            }
            else if (rb == rbSuspectedPositive)
            {
                _data.STFlag = "SuspectedNegative";
                SetTextSilently(txtSTAnalysisRemark, "可疑阳性");
                _data.STAnalysisResult = "可疑阳性";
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

            // Whichever risk radio just became checked ⇒ build the remark
            if (rb.Parent == grpRiskLevel)          // i.e. came from that group
            {
                bool IsEmptyConclusion = string.IsNullOrEmpty(finalAnalysisConclusion.Text);

                if (IsEmptyConclusion) {
                    // If the conclusion box is empty, just set the remark
                    string remark = grpRiskLevel.Text + "：" + rb.Text;   // Chinese colon
                    SetTextSilently(finalAnalysisConclusion, remark);
                    _data.FinalAnalysisConclusion = remark;
                }
                else
                {
                    string remark = finalAnalysisConclusion.Text;
                    string shortRemark = grpRiskLevel.Text + "：" + rb.Text + "";
                    string pattern = @"心肌细胞缺血风险等级：(低风险|存在风险|中风险|高风险|极高风险)";

                    // Check if the pattern exists and replace it
                    if (Regex.IsMatch(remark, pattern))
                    {
                        // This replaces the found pattern (e.g., "心肌细胞缺血风险等级：中风险") 
                        // with the new shortRemark (e.g., "心肌细胞缺血风险等级：高风险; ")
                        remark = Regex.Replace(remark, pattern, shortRemark);
                        SetTextSilently(finalAnalysisConclusion, remark);
                        _data.FinalAnalysisConclusion = remark;
                    }
                    else
                    {
                        // Optional: If the pattern wasn't found, you might want to prepend/append it?
                        // If not, simply leave this empty.
                        SetTextSilently(finalAnalysisConclusion, remark);
                        _data.FinalAnalysisConclusion = remark;
                    }
                }
            }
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

        // order in which shapes are rotated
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

            // current value
            DataGridViewCell cell = dgvIndicators.Rows[e.RowIndex].Cells[e.ColumnIndex];
            string current = cell.Value as string ?? string.Empty;

            // compute next shape in the cycle
            int idx = Array.IndexOf(_waveCycle, current);
            int nextIdx = (idx + 1) % _waveCycle.Length;
            string next = _waveCycle[nextIdx];

            // --- 1. update UI ---
            cell.Value = next;

            // --- 2. keep the bound DataItem in sync ----------------------------
            string colName = dgvIndicators.Columns[e.ColumnIndex].Name;   // e.g. "V3"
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

        private void MedicalAnalysisForm_Load(object sender, EventArgs e)
        {
            testManager = TestManager.GetInstance();
            dataManager = DataManager.GetInstance();

            _reportTemplate = StressReportTemplate.ForFile(GetTemplatePath());
            _log.Info($"Report template layout: {(_reportTemplate.GradedLeadLevels ? "第一/第二等级关注导联" : "阳性/临界导联")}");

            string excelFile = GetReportOutputPath(testManager);
            if (File.Exists(excelFile)) // try to load existing report data
            {
                _log.Info($"Loading form data from existing report {excelFile}");
                StressExcelReportImporter stressExcelReportImporter = new StressExcelReportImporter();
                StressImportResult stressImportResult = stressExcelReportImporter.ImportFromExcel(excelFile);
                if (stressImportResult != null && stressImportResult.PatientData != null)
                {
                    _data = stressImportResult.PatientData;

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
                        var conclusion = _data.FinalAnalysisConclusion;
                        if (conclusion.Contains("低风险"))
                        {
                            this.rbLowRisk.Checked = true;
                        }
                        else if (conclusion.Contains("存在风险"))
                        {
                            this.rbRiskExists.Checked = true;
                        }
                        else if (conclusion.Contains("中风险"))
                        {
                            this.rbMediumRisk.Checked = true;
                        }
                        else if (conclusion.Contains("高风险"))
                        {
                            this.rbHighRisk.Checked = true;
                        }
                        else if (conclusion.Contains("极高风险"))
                        {
                            this.rbExtremelyHighRisk.Checked = true;
                        }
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


                string fullName = (testManager.PatientInfo.FirstName ?? string.Empty).Trim() +
                  " " +
                  (testManager.PatientInfo.LastName ?? string.Empty).Trim();
                fullName = fullName.Trim();


                if(this.postgreSQLReader == null)
                {
                    this.postgreSQLReader = new PostgreSQLReader();
                }

                var diagResult = this.postgreSQLReader.GetLatestExerciseEcgResultByPatientName(fullName);
                this.txtSTAnalysisRemark.Text = diagResult;

                RefreshQrsDuration();
                RefreshExerciseDuration();
                RefreshMaxHeartRate();
                RefreshRestingHeartRate();
                RefreshPositiveCriticalLeads();
                RefreshMaxVoltage();
                RefreshMinInitVoltage();
                this.txtSTAnalysisRemark.Text = diagResult;
            }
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

        // The report template installed under Templates\ in the EXE folder. Either flavour
        // ships under this one name; StressReportTemplate recognises which one it is.
        private static string GetTemplatePath()
        {
            return Path.Combine(Application.StartupPath, "Templates", "Sprint_template.xlsx");
        }

        public string GetReportOutputPath(TestManager testManager)
        {
            // (2) ===== target folder  ..\reports  =================================
            string parentDir = Directory.GetParent(Application.StartupPath).FullName;
            string reportsDir = Path.Combine(parentDir, "reports");
            Directory.CreateDirectory(reportsDir); // ok if it already exists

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
            await RunReportAsync(sender as Button, null);
        }

        // 保存PDF: the same report and the same single print job as 打印, but sent to
        // Windows' "Microsoft Print to PDF" driver into a file chosen by the user.
        private async Task BtnSavePdf_ClickAsync(object sender, EventArgs e)
        {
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
                // (1) Excel template under “Templates” in the EXE folder
                string templatePath = GetTemplatePath();

                // (2) ===== target folder  ..\repors  =================================
                string parentDir = Directory.GetParent(Application.StartupPath).FullName;
                string reportsDir = Path.Combine(parentDir, "reports");
                Directory.CreateDirectory(reportsDir);              // ok if it already exists

                // The intermediate report carries the same name as the PDF 保存PDF offers,
                // so the two files of one test sit next to each other in ..\reports.

                DataManager dm = DataManager.GetInstance(); // Ensure DataManager is initialized

                string outputPath = Path.Combine(reportsDir, GetReportBaseName() + ".xlsx");

                // (4) create exporter and write the file
                ExcelReportExporter exporter = new ExcelReportExporter(templatePath,
                                                                       _data,
                                                                       dataSource);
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
                MessageBox.Show($"PDF 已保存：\n{pdfOutputPath}",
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

        // ..\reports next to the exe folder (created on demand).
        private static string GetReportsDir()
        {
            string parentDir = Directory.GetParent(Application.StartupPath).FullName;
            string reportsDir = Path.Combine(parentDir, "reports");
            Directory.CreateDirectory(reportsDir);
            return reportsDir;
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

        private void CmbPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cmbPrinters.SelectedItem as string;
            if (string.IsNullOrEmpty(selected)) return;

            // Try to make it the system default for the current user
            if (!SetDefaultPrinter(selected))
            {
                int err = System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                MessageBox.Show($"无法设置默认打印机（错误代码 {err}）",
                                "打印机设置失败",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
            // else success – no UI needed, but you can notify the user if you like
        }

        // Win32 → sets the per-user default printer
        [System.Runtime.InteropServices.DllImport("winspool.drv",
            CharSet = System.Runtime.InteropServices.CharSet.Auto,
            SetLastError = true)]
        private static extern bool SetDefaultPrinter(string pszPrinter);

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

    }
}
