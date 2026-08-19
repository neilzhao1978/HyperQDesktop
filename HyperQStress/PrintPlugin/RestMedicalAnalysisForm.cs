

using EcgUtilities;
using GUIUtils;
using HyperQAnalysisRest;
using HyperQAnalysisRest.Printouts;
using HyperQAnalysisRest.Settings;
using Persistence.DataObj;
using PrintPlugin;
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

        private GroupBox grpSTAnalysis;
        private RadioButton rbPositive;
        private RadioButton rbNegative;
        private RadioButton rbSuspectedPositive;
        private TextBox txtSTAnalysisRemark;
        private TextBox finalAnalysisConclusion;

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

        private RadioButton rbMedYes;
        private RadioButton rbMedNo;

        private Button btnPrint;
        private Button btnClose;

        private ComboBox cmbPrinters;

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

        public RestMedicalAnalysisForm(HyperQAnalysisRest.Printouts.PrintForm hostPrintForm)
        {
            InitializeComponent();
            this.Load += new EventHandler(this.RestMedicalAnalysisForm_Load);

            _hostPrintForm = hostPrintForm;
            UpdatePrintButtonState();
        }

        private void InitializeComponent()
        {
            this.Text = "数据显示";
            this.Size = new Size(710, 860);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Action<TextBox, string, Point, Size> Wire = delegate (TextBox tb, string tag, Point loc, Size size)
            {
                tb.Location = loc;
                tb.Size = size;
                tb.Tag = tag;
                tb.TextChanged += TextBox_TextChanged;
            };

            // Patient info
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

            Label lblWeight = new Label { Text = "体重(kg):", Location = new Point(450, 20), Size = new Size(60, 20) };
            txtWeight = new TextBox();
            Wire(txtWeight, "Weight", new Point(520, 18), new Size(50, 20));

            // New BMI controls (replace 目标心率 position)
            Label lblBMI = new Label { Text = "BMI:", Location = new Point(580, 20), Size = new Size(40, 20) };
            txtBMI = new TextBox { ReadOnly = true };
            Wire(txtBMI, "BMI", new Point(620, 18), new Size(60, 20));

            // 48小时内用药(必选)
            Label lblMedName = new Label { Text = "48小时内用药(必选):", Location = new Point(20, 50), Size = new Size(120, 20) };

            rbMedYes = new RadioButton { Text = "是", Location = new Point(140, 50), Size = new Size(40, 20) };
            rbMedNo = new RadioButton { Text = "否", Location = new Point(180, 50), Size = new Size(40, 20), Checked = false };

            rbMedYes.CheckedChanged += (s, e) => { if (rbMedYes.Checked) txtMedName.Visible = true; };
            rbMedNo.CheckedChanged += (s, e) => { if (rbMedNo.Checked) txtMedName.Visible = false; };
            rbMedYes.CheckedChanged += MedRadio_CheckedChanged;
            rbMedNo.CheckedChanged += MedRadio_CheckedChanged;

            txtMedName = new TextBox { Visible = false };
            Wire(txtMedName, "MedName", new Point(250, 48), new Size(200, 20));

            // Two-column, left-aligned layout for voltage summary + HR/QRS
            int startY = 80;
            int xLeft = 20;
            int labelW = 160;
            int boxW = 140;
            int rowH = 28; // label height + vertical spacing
            int h = 22; // control height
            int gapX = 6; // label-to-textbox gap
            int colGap = 40; // gap between left and right columns
            int xRight = xLeft + labelW + boxW + gapX + colGap;

            // Row 0
            int y = startY;
            Label lblPeakMax = new Label { Text = "最高峰值电压:", Location = new Point(xLeft, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtPeakVoltageMax = new TextBox();
            Wire(txtPeakVoltageMax, "PeakVoltageMax", new Point(xLeft + labelW + gapX, y), new Size(boxW, h));

            Label lblPeakMin = new Label { Text = "最低峰值电压:", Location = new Point(xRight, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtPeakVoltageMin = new TextBox();
            Wire(txtPeakVoltageMin, "PeakVoltageMin", new Point(xRight + labelW + gapX, y), new Size(boxW, h));

            // Row 1
            y += rowH;
            Label lblAvg12 = new Label { Text = "12导峰值电压平均值:", Location = new Point(xLeft, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtPeakVoltageAvg12 = new TextBox();
            Wire(txtPeakVoltageAvg12, "PeakVoltageAvg12", new Point(xLeft + labelW + gapX, y), new Size(boxW, h));

            Label lblAvgLimb = new Label { Text = "肢导峰值电压平均值:", Location = new Point(xRight, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtPeakVoltageAvgLimb = new TextBox();
            Wire(txtPeakVoltageAvgLimb, "PeakVoltageAvgLimb", new Point(xRight + labelW + gapX, y), new Size(boxW, h));

            // Row 2
            y += rowH;
            Label lblAvgChest = new Label { Text = "胸导峰值电压平均值:", Location = new Point(xLeft, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtPeakVoltageAvgChest = new TextBox();
            Wire(txtPeakVoltageAvgChest, "PeakVoltageAvgChest", new Point(xLeft + labelW + gapX, y), new Size(boxW, h));

            Label lblRatio = new Label { Text = "电压比值（肢导/胸导）:", Location = new Point(xRight, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtVoltageRatioLimbChest = new TextBox();
            Wire(txtVoltageRatioLimbChest, "VoltageRatioLimbChest", new Point(xRight + labelW + gapX, y), new Size(boxW, h));

            // Row 3
            y += rowH;
            Label lblRestingHR = new Label { Text = "静息心率:", Location = new Point(xLeft, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtRestingHeartRate = new TextBox();
            Wire(txtRestingHeartRate, "RestingHeartRate", new Point(xLeft + labelW + gapX, y), new Size(boxW, h));

            Label lblHighFreqQRS = new Label { Text = "高频QRS时限(mm):", Location = new Point(xRight, y), Size = new Size(labelW, h), TextAlign = ContentAlignment.MiddleLeft };
            txtHighFreqQRSDuration = new TextBox();
            Wire(txtHighFreqQRSDuration, "HighFreqQRSDuration", new Point(xRight + labelW + gapX, y), new Size(boxW, h));

            // DataGridView
            dgvIndicators = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(650, 210),
                ReadOnly = true,
                EditMode = DataGridViewEditMode.EditProgrammatically,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersWidth = 40
            };
            dgvIndicators.CellClick += DgvIndicators_CellClick;
            dgvIndicators.Columns.Add("Indicator", "指标");
            dgvIndicators.Columns[0].Width = 80;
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
                Location = new Point(20, 420),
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

            rbPositive.CheckedChanged += Radio_CheckedChanged;
            rbNegative.CheckedChanged += Radio_CheckedChanged;
            rbSuspectedPositive.CheckedChanged += Radio_CheckedChanged;

            // QRS Analysis
            grpQRSAnalysis = new GroupBox
            {
                Text = "高频QRS心肌缺血数据分析",
                Location = new Point(20, 565),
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
                Location = new Point(20, 635),
                Size = new Size(650, 140)
            };
            rbLowRisk = new RadioButton { Text = "低风险", Location = new Point(20, 28), Size = new Size(80, 20) };
            rbRiskExists = new RadioButton { Text = "存在风险", Location = new Point(100, 28), Size = new Size(80, 20) };
            rbMediumRisk = new RadioButton { Text = "中风险", Location = new Point(180, 28), Size = new Size(80, 20) };
            rbHighRisk = new RadioButton { Text = "高风险", Location = new Point(260, 28), Size = new Size(80, 20) };
            rbExtremelyHighRisk = new RadioButton { Text = "极高风险", Location = new Point(340, 28), Size = new Size(80, 20) };

            finalAnalysisConclusion = new TextBox();
            finalAnalysisConclusion.Multiline = true;
            finalAnalysisConclusion.ScrollBars = ScrollBars.Vertical;
            Wire(finalAnalysisConclusion, "FinalAnalysisConclusion", new Point(20, 60), new Size(630, 55));

            grpRiskLevel.Controls.AddRange(new Control[] { rbLowRisk, rbRiskExists, rbMediumRisk, rbHighRisk, rbExtremelyHighRisk, finalAnalysisConclusion });

            rbLowRisk.CheckedChanged += Radio_CheckedChanged;
            rbRiskExists.CheckedChanged += Radio_CheckedChanged;
            rbMediumRisk.CheckedChanged += Radio_CheckedChanged;
            rbHighRisk.CheckedChanged += Radio_CheckedChanged;
            rbExtremelyHighRisk.CheckedChanged += Radio_CheckedChanged;

            // Buttons
            btnPrint = new Button { Text = "打印", Location = new Point(450, 790), Size = new Size(100, 30) };
            btnPrint.Click += BtnPrint_Click;
            btnClose = new Button { Text = "关闭", Location = new Point(550, 790), Size = new Size(100, 30) };
            btnClose.Click += BtnClose_Click;

            Label chooseDefaultPrinter = new Label { Text = "修改系统默认打印机：", Location = new Point(70, 798), Size = new Size(130, 20) };

            cmbPrinters = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(200, 794),
                Size = new Size(140, 24)
            };
            foreach (string p in PrinterSettings.InstalledPrinters)
                cmbPrinters.Items.Add(p);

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
                lblHeight, txtHeight, lblWeight, txtWeight, lblBMI, txtBMI,
                lblMedName, rbMedYes, rbMedNo, txtMedName,
                lblPeakMax, txtPeakVoltageMax, lblPeakMin, txtPeakVoltageMin,
                lblAvg12, txtPeakVoltageAvg12, lblAvgLimb, txtPeakVoltageAvgLimb,
                lblAvgChest, txtPeakVoltageAvgChest, lblRatio, txtVoltageRatioLimbChest,
                lblRestingHR, txtRestingHeartRate, lblHighFreqQRS, txtHighFreqQRSDuration,
                dgvIndicators,
                grpSTAnalysis,
                grpQRSAnalysis, chooseDefaultPrinter,
                grpRiskLevel, cmbPrinters,
                btnPrint, btnClose
            });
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

        private void PopulateDataSource(ref List<DataItem> dataSource)
        {
            dataSource.Add(GetHFMI());
            dataSource.Add(GetPositiveLeadNames());
            dataSource.Add(GetSignificantLeadNames());
            dataSource.Add(GetWaveType());
            dataSource.Add(GetNoisyLeadNames());
        }

        private DataItem GetNoisyLeadNames()
        {
            throw new NotImplementedException();
        }

        private DataItem GetWaveType()
        {
            throw new NotImplementedException();
        }

        private DataItem GetSignificantLeadNames()
        {
            throw new NotImplementedException();
        }

        private DataItem GetPositiveLeadNames()
        {
            throw new NotImplementedException();
        }

        private DataItem GetHFMI()
        {
            throw new NotImplementedException();
        }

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

            // ST-analysis group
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
            // risk-level group
            else if (rb == rbLowRisk) _data.RiskLevel = "LowRisk";
            else if (rb == rbRiskExists) _data.RiskLevel = "RiskExists";
            else if (rb == rbMediumRisk) _data.RiskLevel = "MediumRisk";
            else if (rb == rbHighRisk) _data.RiskLevel = "HighRisk";
            else if (rb == rbExtremelyHighRisk) _data.RiskLevel = "ExtremelyHighRisk";

            if (rb.Parent == grpRiskLevel)
            {
                string remark = grpRiskLevel.Text + "：" + rb.Text;
                SetTextSilently(finalAnalysisConclusion, remark);
                _data.FinalAnalysisConclusion = remark;
            }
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
                _data.STAnalysisResult = txt;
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
            }
        }

        private static readonly string[] _waveCycle =
        {
            CurveShape.L.ToString(),
            CurveShape.U.ToString(),
            CurveShape.V.ToString(),
            CurveShape.Other.ToLocalizedString()
        };

        private void DgvIndicators_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;

            var rowItem = dataSource[e.RowIndex];
            if (!string.Equals(rowItem.Name, "波形", StringComparison.Ordinal)) return;

            DataGridViewCell cell = dgvIndicators.Rows[e.RowIndex].Cells[e.ColumnIndex];
            string current = cell.Value as string ?? string.Empty;

            int idx = Array.IndexOf(_waveCycle, current);
            int nextIdx = (idx + 1) % _waveCycle.Length;
            string next = _waveCycle[nextIdx];

            cell.Value = next;

            string colName = dgvIndicators.Columns[e.ColumnIndex].Name;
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

        private void RestMedicalAnalysisForm_Load(object sender, EventArgs e)
        {
            testManager = TestManager.GetInstance();
            dataManager = DataManager.GetInstance();

            EcgEnvCache.Initialize(dataManager);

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
        }

        private void PopulatePatientInfo(PatientInfo p)
        {
            if (p == null) return;

            string fullName = (p.FirstName ?? string.Empty).Trim() + " " + (p.LastName ?? string.Empty).Trim();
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
            string reportDir = Path.Combine(baseDir, "report");
            Directory.CreateDirectory(reportDir); // ensure folder exists
            return Path.Combine(reportDir, "heart_rate.txt");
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
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                string templatePath = Path.Combine(Application.StartupPath, "Templates", "print_template.xlsx");

                string parentDir = Directory.GetParent(Application.StartupPath).FullName;
                string reportsDir = Path.Combine(parentDir, "reports");
                Directory.CreateDirectory(reportsDir);

                string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string safeName = string.IsNullOrWhiteSpace(_data.Name)
                    ? "报告"
                    : new string(_data.Name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());
                string outputPath = Path.Combine(reportsDir, $"{safeName}_{timeStamp}.xlsx");

                RestExcelReportExporter exporter = new RestExcelReportExporter(templatePath, _data, dataSource);
                exporter.OutputPath = outputPath;

                if (MessageBox.Show($"报告将导出到:\n{outputPath}\n\n是否打印?",
                                    "打印报告",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this._hostPrintForm.Execute();
                    exporter.Print();
                }
                else
                {
                    exporter.ExportToExcel();
                }
            }
            catch (Exception ex)
            {
                _log.Error("Rest report export/print failed", ex);
                MessageBox.Show($"导出/打印报告时出错:\n{ex.Message}", "错误",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        public string STAnalysisResult { get; set; }
        public string QRSAnalysisResult { get; set; }
        public string RiskLevel { get; set; }
        public string MedName { get; set; }
        public string STFlag { get; set; }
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
    }
}

