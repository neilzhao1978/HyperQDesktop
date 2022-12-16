using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BspUniform1.bspFileFormat;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;

namespace BspUniform1
{
    public partial class AcdResultForm : Form
    {
        private const int ITEM_COUNT = 8;
        private ExportExcelItem exportExcelItem;
        private string jsonFileName;
        private AcdResult result;
        private Timer timer;
        private MainForm myParentForm;

        private bool hyperQWindowsShown = false;

        private string hyperqExePath = "";


        private string latestFile = "";

        public string HyperqExePath { get => hyperqExePath; set => hyperqExePath = value; }
        public string LatestFile { get => latestFile; set => latestFile = value; }
        public MainForm MyParentForm { get => myParentForm; set => myParentForm = value; }

        public AcdResultForm()
        {
            InitializeComponent();
        }

        internal void setExportExcelItem(ExportExcelItem exportExcelItem)
        {
            this.exportExcelItem = exportExcelItem;
        }

        internal void setJsonFileName(string jsonFileName)
        {
            this.jsonFileName = jsonFileName;
            parseJsonFile(this.jsonFileName);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            this.timer.Stop();
            this.timer.Dispose();
        }


        private void parseJsonFile(string jsonFileName)
        {
            string json = System.IO.File.ReadAllText(jsonFileName);
            this.result = JsonConvert.DeserializeObject<AcdResult>(json);
            if (this.result.items == null || this.result.items.Count < ITEM_COUNT)
            {
                this.result.items = new List<DataItem>(ITEM_COUNT);
                setExportExcelItemToResult();
            }
        }

        private void setExportExcelItemToResult()
        {
            this.result.targetHr = this.exportExcelItem.MaxHeartRatePercentage;
            this.result.name = this.exportExcelItem.Name;
            this.result.execiseTime = this.exportExcelItem.ExerciseTime;
            this.result.maxOutputPower = this.exportExcelItem.MaxPower;
            this.result.QrsDuration = this.exportExcelItem.QrsDuration;



            this.result.items.Add(getPositiveLeadsFromExcelItem());
            this.result.items.Add(getBorderLineLeadsFromExcelItem());
            this.result.items.Add(getRelativeDecreaseFromExcelItem());
            this.result.items.Add(getAbsoluteDecreaseFromExcelItem());
            this.result.items.Add(getAbsoluteDescreaseToMaxRatio());
            this.result.items.Add(getWaveType());
            this.result.items.Add(getInitialVotage());
            this.result.items.Add(getNoiseLeadsFromExcelItem());
        }

        private DataItem getWaveType()
        {
            DataItem item = new DataItem();
            item.Name = "波形";
            item.IValue = this.result.I[0];
            item.IiValue = this.result.II[0];
            item.IiiValue = this.result.III[0];
            item.AvrValue = this.result.aVR[0];
            item.AvlValue = this.result.aVL[0];
            item.AvfValue = this.result.aVF[0];
            item.V1Value = this.result.V1[0];
            item.V2Value = this.result.V2[0];
            item.V3Value = this.result.V3[0];
            item.V4Value = this.result.V4[0];
            item.V5Value = this.result.V5[0];
            item.V6Value = this.result.V6[0];
            return item;
        }

        private DataItem getInitialVotage()
        {
            DataItem item = new DataItem();
            item.Name = "初始电压";
            item.IValue = this.exportExcelItem.IInitialVoltage;
            item.IiValue = this.exportExcelItem.IiInitialVoltage;
            item.IiiValue = this.exportExcelItem.IiiInitialVoltage;
            item.AvrValue = this.exportExcelItem.AvrInitialVoltage;
            item.AvlValue = this.exportExcelItem.AvlInitialVoltage;
            item.AvfValue = this.exportExcelItem.AvfInitialVoltage;
            item.V1Value = this.exportExcelItem.V1InitialVoltage;
            item.V2Value = this.exportExcelItem.V2InitialVoltage;
            item.V3Value = this.exportExcelItem.V3InitialVoltage;
            item.V4Value = this.exportExcelItem.V4InitialVoltage;
            item.V5Value = this.exportExcelItem.V5InitialVoltage;
            item.V6Value = this.exportExcelItem.V6InitialVoltage;
            return item;
        }


        private DataItem getPositiveLeadsFromExcelItem()
        {
            DataItem item = new DataItem();
            item.Name = "阳性导联";
            item.IValue = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.I);
            item.IiValue = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.II);
            item.IiiValue = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.III);
            item.AvrValue = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.aVR);
            item.AvlValue = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.aVL);
            item.AvfValue = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.aVF);
            item.V1Value = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.V1);
            item.V2Value = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.V2);
            item.V3Value = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.V3);
            item.V4Value = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.V4);
            item.V5Value = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.V5);
            item.V6Value = getPositiveVauleOfLead(this.exportExcelItem.PositiveLeads, LeadName.V6);
            return item;
        }

        private string getPositiveVauleOfLead(string allPositiveValueOfLeads, LeadName leadName)
        {
            string leadNameStr = leadName.ToString();
            return allPositiveValueOfLeads.ToUpper().Contains(leadNameStr) ? "阳" : "阴";
        }

        private DataItem getBorderLineLeadsFromExcelItem()
        {
            DataItem item = new DataItem();
            item.Name = "临界导联";
            item.IValue = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.I);
            item.IiValue = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.II);
            item.IiiValue = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.III);
            item.AvrValue = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.aVR);
            item.AvlValue = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.aVL);
            item.AvfValue = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.aVF);
            item.V1Value = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.V1);
            item.V2Value = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.V2);
            item.V3Value = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.V3);
            item.V4Value = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.V4);
            item.V5Value = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.V5);
            item.V6Value = getBorderVauleOfLead(this.exportExcelItem.BorderLeads, LeadName.V6);
            return item;
        }
        private string getBorderVauleOfLead(string allPositiveValueOfLeads, LeadName leadName)
        {
            string leadNameStr = leadName.ToString();
            return allPositiveValueOfLeads.ToUpper().Contains(leadNameStr) ? "阳" : "阴";
        }

        private DataItem getNoiseLeadsFromExcelItem()
        {
            DataItem item = new DataItem();
            item.Name = "噪声导联";
            item.IValue = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.I);
            item.IiValue = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.II);
            item.IiiValue = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.III);
            item.AvrValue = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.aVR);
            item.AvlValue = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.aVL);
            item.AvfValue = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.aVF);
            item.V1Value = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.V1);
            item.V2Value = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.V2);
            item.V3Value = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.V3);
            item.V4Value = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.V4);
            item.V5Value = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.V5);
            item.V6Value = getNoiseVauleOfLead(this.exportExcelItem.NoiseLeads, LeadName.V6);
            return item;
        }

        private string getNoiseVauleOfLead(string allPositiveValueOfLeads, LeadName leadName)
        {
            string leadNameStr = leadName.ToString();
            return allPositiveValueOfLeads.ToUpper().Contains(leadNameStr) ? "阳" : "阴";
        }

        private DataItem getRelativeDecreaseFromExcelItem()
        {
            DataItem item = new DataItem();
            item.Name = "相对下降(%)";
            item.IValue = this.exportExcelItem.IRelativeDeclineValue;
            item.IiValue = this.exportExcelItem.IiRelativeDeclineValue;
            item.IiiValue = this.exportExcelItem.IiiRelativeDeclineValue;
            item.AvrValue = this.exportExcelItem.AvrRelativeDeclineValue;
            item.AvlValue = this.exportExcelItem.AvlRelativeDeclineValue;
            item.AvfValue = this.exportExcelItem.AvfRelativeDeclineValue;
            item.V1Value = this.exportExcelItem.V1RelativeDeclineValue;
            item.V2Value = this.exportExcelItem.V2RelativeDeclineValue;
            item.V3Value = this.exportExcelItem.V3RelativeDeclineValue;
            item.V4Value = this.exportExcelItem.V4RelativeDeclineValue;
            item.V5Value = this.exportExcelItem.V5RelativeDeclineValue;
            item.V6Value = this.exportExcelItem.V6RelativeDeclineValue;
            return item;
        }

        private DataItem getAbsoluteDecreaseFromExcelItem()
        {
            DataItem item = new DataItem();
            item.Name = "绝对下降(uV)";
            item.IValue = this.exportExcelItem.IAbsoluteDeclineValue;
            item.IiValue = this.exportExcelItem.IiAbsoluteDeclineValue;
            item.IiiValue = this.exportExcelItem.IiiAbsoluteDeclineValue;
            item.AvrValue = this.exportExcelItem.AvrAbsoluteDeclineValue;
            item.AvlValue = this.exportExcelItem.AvlAbsoluteDeclineValue;
            item.AvfValue = this.exportExcelItem.AvfAbsoluteDeclineValue;
            item.V1Value = this.exportExcelItem.V1AbsoluteDeclineValue;
            item.V2Value = this.exportExcelItem.V2AbsoluteDeclineValue;
            item.V3Value = this.exportExcelItem.V3AbsoluteDeclineValue;
            item.V4Value = this.exportExcelItem.V4AbsoluteDeclineValue;
            item.V5Value = this.exportExcelItem.V5AbsoluteDeclineValue;
            item.V6Value = this.exportExcelItem.V6AbsoluteDeclineValue;
            return item;
        }

        private DataItem getAbsoluteDescreaseToMaxRatio()
        {
            DataItem item = new DataItem();
            item.Name = "下降/最大（%）";
            item.IValue = getPercentageOf(this.exportExcelItem.IAbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.IiValue = getPercentageOf(this.exportExcelItem.IiAbsoluteDeclineValue, this.exportExcelItem.MaxPower); ;
            item.IiiValue = getPercentageOf(this.exportExcelItem.IiiAbsoluteDeclineValue, this.exportExcelItem.MaxPower); ;
            item.AvrValue = getPercentageOf(this.exportExcelItem.AvrAbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.AvlValue = getPercentageOf(this.exportExcelItem.AvlAbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.AvfValue = getPercentageOf(this.exportExcelItem.AvfAbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.V1Value = getPercentageOf(this.exportExcelItem.V1AbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.V2Value = getPercentageOf(this.exportExcelItem.V2AbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.V3Value = getPercentageOf(this.exportExcelItem.V3AbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.V4Value = getPercentageOf(this.exportExcelItem.V4AbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.V5Value = getPercentageOf(this.exportExcelItem.V5AbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            item.V6Value = getPercentageOf(this.exportExcelItem.V6AbsoluteDeclineValue, this.exportExcelItem.MaxPower);
            return item;
        }

        private string getPercentageOf(string absoluteDeclineValue, string maxPower)
        {
            try
            {
                double absoluteDecline = Convert.ToDouble(absoluteDeclineValue);
                double max = Convert.ToDouble(maxPower);
                return (absoluteDecline * 100 / max).ToString("0.0");
            }
            catch (Exception e)
            {
                return "Nan";
            }

        }
        private List<string> searchPercentagesInDiagnosisWithRegex(string diagnosis)
        {
            List<string> percentages = new List<string>();
            string pattern = @"(\d{1,2})%";
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(pattern);
            System.Text.RegularExpressions.MatchCollection matches = regex.Matches(diagnosis);
            foreach (System.Text.RegularExpressions.Match match in matches)
            {
                percentages.Add(match.Groups[1].Value);
            }
            return percentages;
        }

        private int getMaxPercentageInStringList(List<string> percentages)
        {
            int maxPercentage = 0;
            foreach (string percentage in percentages)
            {
                int percentageInt = int.Parse(percentage);
                if (percentageInt > maxPercentage)
                {
                    maxPercentage = percentageInt;
                }
            }
            return maxPercentage;
        }


        private void AcdResultForm_Load(object sender, EventArgs e)
        {
            this.textBoxName.Text = this.exportExcelItem.Name;
            this.textBoxDiagnosis.Text = this.result.diagnosis;
            this.result.name = this.exportExcelItem.Name;
            this.result.diagnosis = this.result.diagnosis.Replace("\n", "。");


            List<string> percentages = searchPercentagesInDiagnosisWithRegex(textBoxDiagnosis.Text);
            int maxPercentage = getMaxPercentageInStringList(percentages);
            setProgressBarForecolorBasedOnPercentage(maxPercentage);
            this.progressBar1.Value = maxPercentage;
            createTimer();

            // add all components to the panel

            this.panel1.Controls.Add(this.textBoxDiagnosis);
            this.panel1.Controls.Add(this.textBoxTargetHr);
            this.panel1.Controls.Add(this.textBoxMaxOutputPower);
            this.panel1.Controls.Add(this.textBoxExerciseDuration);
            this.panel1.Controls.Add(this.textBoxQRSDuration);

            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.dataGridView1);

            this.panel1.Visible = true;

            this.textBoxName.DataBindings.Add("Text", this.result, "name", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxTargetHr.DataBindings.Add("Text", this.result, "targetHr", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxExerciseDuration.DataBindings.Add("Text", this.result, "execiseTime", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMaxOutputPower.DataBindings.Add("Text", this.result, "maxOutputPower", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxQRSDuration.DataBindings.Add("Text", this.result, "QrsDuration", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxDiagnosis.DataBindings.Add("Text", this.result, "diagnosis", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxConclution.DataBindings.Add("Text", this.result, "conclution", false, DataSourceUpdateMode.OnPropertyChanged);

            this.textBoxPastHeartConclution.DataBindings.Add("Text", this.result, "pastHeartConclution", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxExerciseHeartConclution.DataBindings.Add("Text", this.result, "exerciseHeartConclution", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxCoronaryStenosis.DataBindings.Add("Text", this.result, "coronaryStenosis", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMyocardialIschemiaLeveal.DataBindings.Add("Text", this.result, "myocardialIschemiaLeveal", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxmyocardialIschemiaPositionLeveal.DataBindings.Add("Text", this.result, "myocardialIschemiaPositionLeveal", false, DataSourceUpdateMode.OnPropertyChanged);

            this.dataGridView1.DataSource = this.result.items;

        }

        private void createTimer()
        {
            this.timer = new Timer();
            timer.Interval = 100;
            timer.Tick += new EventHandler(timerEventHandler);
            timer.Start();
        }

        private void timerEventHandler(object sender, EventArgs e)
        {
            if (processExists())
            {
                hyperQWindowsShown = true;
            }

            if (hyperQWindowsShown)
            {
                if (!processExists())
                {
                    closeCurrentForm();
                }
            }
        }

        private void closeCurrentForm()
        {
            this.Close();
            this.timer.Stop();
            this.timer.Dispose();
        }

        private bool processExists()
        {
            string processName = "HyperQAnalysis";
            Process[] processes = Process.GetProcessesByName(processName);
            return processes.Length > 0;
        }

        private void setProgressBarForecolorBasedOnPercentage(int percentage)
        {
            if (percentage < 50)
            {
                this.progressBar1.ForeColor = Color.Green;
            }
            else if (percentage < 80)
            {
                this.progressBar1.ForeColor = Color.Yellow;
            }
            else
            {
                this.progressBar1.ForeColor = Color.Red;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.MyParentForm.startStressThreadForPrint();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.panel1.Visible = false;
            this.panel2.Visible = true;
            this.button4.Visible = false;
            this.button3.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.panel1.Visible = true;
            this.panel2.Visible = false;
            this.button4.Visible = true;
            this.button3.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string jsonResult = JsonConvert.SerializeObject(this.result);
            string filePath = this.jsonFileName;
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    sw.Write(jsonResult);
                }
            }
        }

        static private List<string> HeadWithPositiveOrNagetive = new List<string>() { "阳性导联", "临界导联", "噪声导联" };
        static private List<string> HeadWithWaveType = new List<string>() { "波形"};
        static private List<string> AllWaveType = new List<string>() { "U", "L", "V", "other" };
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string firstCellContent = getFirstCellOfClickedRow(e);
            DataGridViewCell cell = this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            string currentContent = getClickedCellValueOfDataGrid(e);
            if (doesFirstCellContainStrings(HeadWithPositiveOrNagetive, firstCellContent))
            {
                if (currentContent.Contains("阳"))
                {
                    cell.Value = currentContent.Replace("阳", "阴");
                }
                else if (currentContent.Contains("阴"))
                {
                    cell.Value = currentContent.Replace("阴", "阳");
                }
            }
            if (doesFirstCellContainStrings(HeadWithWaveType, firstCellContent))
            {
                int position = getPositionOf(currentContent, AllWaveType);
                if (position >= 0)
                {
                    cell.Value = getNextPositionOfCircle(AllWaveType, position);
                }
                else
                {
                    cell.Value = AllWaveType[0];
                }
            }
        }

        private string getNextPositionOfCircle(List<string> list, int position)
        {
            return list[(position + 1) % list.Count];
        }

        private int getPositionOf(string str, List<string> list)
        {
            return list.IndexOf(str);
        }

        private DataGridViewCell getClickedCellOfDataGrid(DataGridViewCellEventArgs e)
        {
                return this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }

        private bool doesFirstCellContainStrings(List<string> wantedString, string firstCellContent)
        {
            foreach (string s in wantedString)
            {
                if (firstCellContent.Contains(s))
                {
                    return true;
                }
            }
            return false;
        }

        private string getFirstCellOfClickedRow(DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            DataGridViewRow row = this.dataGridView1.Rows[rowIndex];
            DataGridViewCell cell = row.Cells[0];
            return cell.Value.ToString();
        }

        private string getClickedCellValueOfDataGrid(DataGridViewCellEventArgs e)
        {
            DataGridViewCell cell = this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            return cell.Value.ToString();
        }
    }  
}
