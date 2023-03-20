using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BspUniform1.bspFileFormat;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using Spire.Xls;
using Timer = System.Windows.Forms.Timer;

namespace BspUniform1
{
    public partial class AcdResultForm : Form
    {
        private const int ITEM_COUNT = 8;
        private const string MI_JSON_POSITIVE = "冠状动脉存在狭窄的可能性较大";
        private IExportExcelItem exportExcelItem;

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

        internal void setExportExcelItem(IExportExcelItem exportExcelItem)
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
            this.Hide();
            this.myParentForm.toggleShowToolBox(false);
            //this.timer.Stop();
            //this.timer.Dispose();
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
            if(this.exportExcelItem.getEcgType() == ECG_TYPE.EXERCISE)
            {
                exportExcersiceExcelItemToResult();
            } else if (this.exportExcelItem.getEcgType() == ECG_TYPE.REST)
            {
                exportRestExcelItemToResult();
            }
        }

        private void exportExcersiceExcelItemToResult()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            this.result.targetHr = exportExcelItem.MaxHeartRatePercentage;
            this.result.name = exportExcelItem.Name;
            this.result.execiseTime = exportExcelItem.ExerciseTime;
            this.result.maxOutputPower = exportExcelItem.MaxPower;
            this.result.QrsDuration = exportExcelItem.QrsDuration;

            this.result.items.Add(getPositiveLeadsFromExcelItem());
            this.result.items.Add(getBorderLineLeadsFromExcelItem());
            this.result.items.Add(getRelativeDecreaseFromExcelItem());
            this.result.items.Add(getAbsoluteDecreaseFromExcelItem());
            this.result.items.Add(getAbsoluteDescreaseToMaxRatio());
            this.result.items.Add(getWaveType());
            this.result.items.Add(getInitialVotage());
            this.result.items.Add(getNoiseLeadsFromExcelItem());
        }

        private void exportRestExcelItemToResult()
        {
            ExportExcelItemRest exportExcelItemRest = (ExportExcelItemRest)this.exportExcelItem;
            this.result.targetHr = "未知";
            this.result.name = exportExcelItemRest.Name;
            this.result.execiseTime = exportExcelItemRest.AverageOfAllLeadsMaxVoltage;
            this.result.maxOutputPower = exportExcelItemRest.MaxPower;
            this.result.QrsDuration = exportExcelItemRest.QrsDuration;
            this.result.restAverageOfLimb = exportExcelItemRest.getAverageOfMaxVoltageOfLimbLeads();
            this.result.restDifferOf12Leads = exportExcelItemRest.MaximumVoltageDifference;
            this.result.restAverageOfChest = exportExcelItemRest.getAverageOfMaxVoltageOfChestLeads();
            this.result.restAverageOf12Leads = exportExcelItemRest.AverageOfAllLeadsMaxVoltage;

            this.result.items.Add(getPositiveLeadsFromExcelItemRest());
            this.result.items.Add(getBorderLineLeadsFromExcelItemRest()); // need to be corrected
            this.result.items.Add(getHMILeadsFromExcelItem());
            this.result.items.Add(getPeakVoltageItem());
            this.result.items.Add(getWaveTypeRest());
            this.result.items.Add(getNoiseLeadsFromExcelItemRest());
        }

        private DataItem getWaveType()
        {
            DataItem item = new DataItem();
            item.Name = "波形";
            item.IValue = this.result.I[0].ToLower().Contains("others") ? "" : this.result.I[0];
            item.IiValue = this.result.II[0].ToLower().Contains("others") ? "" : this.result.II[0];
            item.IiiValue = this.result.III[0].ToLower().Contains("others") ? "" : this.result.III[0];
            item.AvrValue = this.result.aVR[0].ToLower().Contains("others") ? "" : this.result.aVR[0];
            item.AvlValue = this.result.aVL[0].ToLower().Contains("others") ? "" : this.result.aVL[0];
            item.AvfValue = this.result.aVF[0].ToLower().Contains("others") ? "" : this.result.aVF[0];
            item.V1Value = this.result.V1[0].ToLower().Contains("others") ? "" : this.result.V1[0];
            item.V2Value = this.result.V2[0].ToLower().Contains("others") ? "" : this.result.V2[0];
            item.V3Value = this.result.V3[0].ToLower().Contains("others") ? "" : this.result.V3[0];
            item.V4Value = this.result.V4[0].ToLower().Contains("others") ? "" : this.result.V4[0];
            item.V5Value = this.result.V5[0].ToLower().Contains("others") ? "" : this.result.V5[0];
            item.V6Value = this.result.V6[0].ToLower().Contains("others") ? "" : this.result.V6[0];
            return item;
        }

        private DataItem getInitialVotage()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "初始电压";
            item.IValue = exportExcelItem.IInitialVoltage;
            item.IiValue = exportExcelItem.IiInitialVoltage;
            item.IiiValue = exportExcelItem.IiiInitialVoltage;
            item.AvrValue = exportExcelItem.AvrInitialVoltage;
            item.AvlValue = exportExcelItem.AvlInitialVoltage;
            item.AvfValue = exportExcelItem.AvfInitialVoltage;
            item.V1Value = exportExcelItem.V1InitialVoltage;
            item.V2Value = exportExcelItem.V2InitialVoltage;
            item.V3Value = exportExcelItem.V3InitialVoltage;
            item.V4Value = exportExcelItem.V4InitialVoltage;
            item.V5Value = exportExcelItem.V5InitialVoltage;
            item.V6Value = exportExcelItem.V6InitialVoltage;
            return item;
        }

        private DataItem getPositiveLeadsFromExcelItem()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "阳性导联";
            item.IValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.I);
            item.IiValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.II);
            item.IiiValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.III);
            item.AvrValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.aVR);
            item.AvlValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.aVL);
            item.AvfValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.aVF);
            item.V1Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V1);
            item.V2Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V2);
            item.V3Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V3);
            item.V4Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V4);
            item.V5Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V5);
            item.V6Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V6);
            return item;
        }

        private string getPositiveVauleOfLead(string allPositiveValueOfLeads, LeadName leadName)
        {
            string leadNameStr = leadName.ToString();
            return allPositiveValueOfLeads.ToUpper().Contains(leadNameStr) ? leadNameStr.ToUpper() : "";
        }

        private DataItem getPositiveLeadsFromExcelItemRest()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "阳性导联";
            item.IValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.I);
            item.IiValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.II);
            item.IiiValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.III);
            item.AvrValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.aVR);
            item.AvlValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.aVL);
            item.AvfValue = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.aVF);
            item.V1Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V1);
            item.V2Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V2);
            item.V3Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V3);
            item.V4Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V4);
            item.V5Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V5);
            item.V6Value = getPositiveVauleOfLead(exportExcelItem.PositiveLeads, LeadName.V6);
            return item;
        }

        private DataItem getBorderLineLeadsFromExcelItemRest()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "临界导联";
            item.IValue = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.I);
            item.IiValue = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.II);
            item.IiiValue = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.III);
            item.AvrValue = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.aVR);
            item.AvlValue = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.aVL);
            item.AvfValue = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.aVF);
            item.V1Value = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.V1);
            item.V2Value = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.V2);
            item.V3Value = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.V3);
            item.V4Value = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.V4);
            item.V5Value = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.V5);
            item.V6Value = getBorderVauleOfLead(exportExcelItem.BorderLineLeads, LeadName.V6);
            return item;
        }

        private DataItem getHMILeadsFromExcelItem()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "高频形态指数(HFMI)";
            item.IValue =   exportExcelItem.IHfmi;
            item.IiValue  = exportExcelItem.IiHfmi;
            item.IiiValue = exportExcelItem.IiiHfmi;
            item.AvrValue = exportExcelItem.AvrHfmi;
            item.AvlValue = exportExcelItem.AvlHfmi;
            item.AvfValue = exportExcelItem.AvfHfmi;
            item.V1Value  = exportExcelItem.V1Hfmi;
            item.V2Value  = exportExcelItem.V2Hfmi;
            item.V3Value  = exportExcelItem.V3Hfmi;
            item.V4Value  = exportExcelItem.V4Hfmi;
            item.V5Value  = exportExcelItem.V5Hfmi;
            item.V6Value  = exportExcelItem.V6Hfmi;
            return item;
        }

        private DataItem getBorderLineLeadsFromExcelItem()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "临界导联";
            item.IValue = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.I);
            item.IiValue = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.II);
            item.IiiValue = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.III);
            item.AvrValue = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.aVR);
            item.AvlValue = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.aVL);
            item.AvfValue = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.aVF);
            item.V1Value = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.V1);
            item.V2Value = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.V2);
            item.V3Value = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.V3);
            item.V4Value = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.V4);
            item.V5Value = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.V5);
            item.V6Value = getBorderVauleOfLead(exportExcelItem.BorderLeads, LeadName.V6);
            return item;
        }

        private DataItem getPeakVoltageItem()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "各导联峰值电压";
            item.IValue = exportExcelItem.IVoltage;
            item.IiValue = exportExcelItem.IiVoltage;
            item.IiiValue = exportExcelItem.IiiVoltage;
            item.AvrValue = exportExcelItem.AvrVoltage;
            item.AvlValue = exportExcelItem.AvlVoltage;
            item.AvfValue = exportExcelItem.AvfVoltage; ;
            item.V1Value =  exportExcelItem.V1Voltage;
            item.V2Value =  exportExcelItem.V2Voltage;
            item.V3Value =  exportExcelItem.V3Voltage;
            item.V4Value =  exportExcelItem.V4Voltage;
            item.V5Value =  exportExcelItem.V5Voltage;
            item.V6Value =  exportExcelItem.V6Voltage;
            return item;
        }

        private DataItem getWaveTypeRest()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "波形";
            item.IValue = exportExcelItem.IWaveform;
            item.IiValue = exportExcelItem.IiWaveform;
            item.IiiValue = exportExcelItem.IiiWaveform;
            item.AvrValue = exportExcelItem.AvrWaveform;
            item.AvlValue = exportExcelItem.AvlWaveform;
            item.AvfValue = exportExcelItem.AvfWaveform;
            item.V1Value = exportExcelItem.V1Waveform;
            item.V2Value = exportExcelItem.V2Waveform;
            item.V3Value = exportExcelItem.V3Waveform;
            item.V4Value = exportExcelItem.V4Waveform;
            item.V5Value = exportExcelItem.V5Waveform;
            item.V6Value = exportExcelItem.V6Waveform;
            return item;
        }

        private string getBorderVauleOfLead(string allPositiveValueOfLeads, LeadName leadName)
        {
            string leadNameStr = leadName.ToString();
            return allPositiveValueOfLeads.ToUpper().Contains(leadNameStr) ? leadNameStr.ToUpper() : "";
        }

        private DataItem getNoiseLeadsFromExcelItem()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "噪声导联";
            item.IValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.I);
            item.IiValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.II);
            item.IiiValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.III);
            item.AvrValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.aVR);
            item.AvlValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.aVL);
            item.AvfValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.aVF);
            item.V1Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V1);
            item.V2Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V2);
            item.V3Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V3);
            item.V4Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V4);
            item.V5Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V5);
            item.V6Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V6);
            return item;
        }

        private DataItem getNoiseLeadsFromExcelItemRest()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "噪声导联";
            item.IValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.I);
            item.IiValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.II);
            item.IiiValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.III);
            item.AvrValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.aVR);
            item.AvlValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.aVL);
            item.AvfValue = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.aVF);
            item.V1Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V1);
            item.V2Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V2);
            item.V3Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V3);
            item.V4Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V4);
            item.V5Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V5);
            item.V6Value = getNoiseVauleOfLead(exportExcelItem.NoiseLeads, LeadName.V6);
            return item;
        }

        private string getNoiseVauleOfLead(string allPositiveValueOfLeads, LeadName leadName)
        {
            string leadNameStr = leadName.ToString();
            return allPositiveValueOfLeads.ToUpper().Contains(leadNameStr) ? leadNameStr.ToUpper() : "";
        }

        private DataItem getRelativeDecreaseFromExcelItem()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "相对下降(%)";
            item.IValue = exportExcelItem.IRelativeDeclineValue;
            item.IiValue = exportExcelItem.IiRelativeDeclineValue;
            item.IiiValue = exportExcelItem.IiiRelativeDeclineValue;
            item.AvrValue = exportExcelItem.AvrRelativeDeclineValue;
            item.AvlValue = exportExcelItem.AvlRelativeDeclineValue;
            item.AvfValue = exportExcelItem.AvfRelativeDeclineValue;
            item.V1Value = exportExcelItem.V1RelativeDeclineValue;
            item.V2Value = exportExcelItem.V2RelativeDeclineValue;
            item.V3Value = exportExcelItem.V3RelativeDeclineValue;
            item.V4Value = exportExcelItem.V4RelativeDeclineValue;
            item.V5Value = exportExcelItem.V5RelativeDeclineValue;
            item.V6Value = exportExcelItem.V6RelativeDeclineValue;
            return item;
        }

        private DataItem getAbsoluteDecreaseFromExcelItem()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "绝对下降(uV)";
            item.IValue = exportExcelItem.IAbsoluteDeclineValue;
            item.IiValue = exportExcelItem.IiAbsoluteDeclineValue;
            item.IiiValue = exportExcelItem.IiiAbsoluteDeclineValue;
            item.AvrValue = exportExcelItem.AvrAbsoluteDeclineValue;
            item.AvlValue = exportExcelItem.AvlAbsoluteDeclineValue;
            item.AvfValue = exportExcelItem.AvfAbsoluteDeclineValue;
            item.V1Value = exportExcelItem.V1AbsoluteDeclineValue;
            item.V2Value = exportExcelItem.V2AbsoluteDeclineValue;
            item.V3Value = exportExcelItem.V3AbsoluteDeclineValue;
            item.V4Value = exportExcelItem.V4AbsoluteDeclineValue;
            item.V5Value = exportExcelItem.V5AbsoluteDeclineValue;
            item.V6Value = exportExcelItem.V6AbsoluteDeclineValue;
            return item;
        }

        private DataItem getAbsoluteDescreaseToMaxRatio()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "下降/最大（%）";
            item.IValue = getPercentageOf(exportExcelItem.IAbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.IiValue = getPercentageOf(exportExcelItem.IiAbsoluteDeclineValue, exportExcelItem.MaxPower); ;
            item.IiiValue = getPercentageOf(exportExcelItem.IiiAbsoluteDeclineValue, exportExcelItem.MaxPower); ;
            item.AvrValue = getPercentageOf(exportExcelItem.AvrAbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.AvlValue = getPercentageOf(exportExcelItem.AvlAbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.AvfValue = getPercentageOf(exportExcelItem.AvfAbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.V1Value = getPercentageOf(exportExcelItem.V1AbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.V2Value = getPercentageOf(exportExcelItem.V2AbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.V3Value = getPercentageOf(exportExcelItem.V3AbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.V4Value = getPercentageOf(exportExcelItem.V4AbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.V5Value = getPercentageOf(exportExcelItem.V5AbsoluteDeclineValue, exportExcelItem.MaxPower);
            item.V6Value = getPercentageOf(exportExcelItem.V6AbsoluteDeclineValue, exportExcelItem.MaxPower);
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

            createTimer();

            // add all components to the panel

            this.panel1.Controls.Add(this.textBoxDiagnosis);
            this.panel1.Controls.Add(this.textBoxTargetHr);
            this.panel1.Controls.Add(this.textBoxMaxOutputPower);
            this.panel1.Controls.Add(this.textBoxExerciseDuration);
            this.panel1.Controls.Add(this.textBoxQRSDuration);

            this.panel1.Controls.Add(this.labelPercentageOfBlock);
            this.panel1.Controls.Add(this.labelAiResult);
            this.panel1.Controls.Add(this.labelMaxHr);
            this.panel1.Controls.Add(this.labelMaxVoltage);
            this.panel1.Controls.Add(this.labelQrsTime);
            this.panel1.Controls.Add(this.labelExerciseTime);
            this.panel1.Controls.Add(this.labelLeadSituation);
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

            this.restDifferOf12Leads.DataBindings.Add("Text", this.result, "restDifferOf12Leads", false, DataSourceUpdateMode.OnPropertyChanged);
            this.restAverageOfLimb.DataBindings.Add("Text", this.result, "restAverageOfLimb", false, DataSourceUpdateMode.OnPropertyChanged);
            this.restAverageOfChest.DataBindings.Add("Text", this.result, "restAverageOfChest", false, DataSourceUpdateMode.OnPropertyChanged);
            this.restAverageOf12Leads.DataBindings.Add("Text", this.result, "restAverageOf12Leads", false, DataSourceUpdateMode.OnPropertyChanged);

            string latestFile = this.myParentForm.getLatestEcgFile(ECG_TYPE.ALL);
            if (latestFile == null)
            {
                return;
            }
            ECG_TYPE type = this.myParentForm.getFileType(latestFile);
            if (type == ECG_TYPE.REST)
            {
                this.labelMaxHr.Text = "心率：";
                this.labelExerciseTime.Text = "平均电压：";
                this.buttonPreStep.Visible = false;
                this.buttonNextStep.Visible = false;

                this.labelPercentageOfBlock.Visible = false;
                this.progressBar1.Visible = false;
                this.button7.Visible = false;
                this.labelAiResult.Visible = false;
                this.textBoxDiagnosis.Visible = false;

                this.labelRestDifferOf12Leads.Visible = true;
                this.labelRestAverageOfChest.Visible = true;
                this.restAverageOf12Leads.Visible = true;
                this.restAverageOfLimb.Visible = true;
                this.restAverageOfChest.Visible = true;
                this.restDifferOf12Leads.Visible = true;
                this.labelRestAverageOfLimb.Visible = true;
                this.labelRestAverageOf12Leads.Visible = true;
                this.textBoxConclution.Text = "1、心脏既往情况：\r\n2、心肌细胞活力状态：\r\n3、心肌缺血程度：";
            } else {
                this.buttonPreStep.Visible = true;
                this.buttonNextStep.Visible = true;

                this.labelPercentageOfBlock.Visible = true;
                this.progressBar1.Visible = true;
                this.button7.Visible = true;
                this.labelAiResult.Visible = true;
                this.textBoxDiagnosis.Visible = true;

                
            }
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

        private HashSet<LeadName> correctedPositiveLeadNames ;
        private HashSet<LeadName> correctedBorderLineLeadNames ;
        private HashSet<LeadName> correctedWaveLeadNames;

        private void button4_Click(object sender, EventArgs e)
        {
            this.panel1.Visible = false;
            this.panel2.Visible = true;
            this.buttonNextStep.Visible = false;
            this.buttonPreStep.Visible = true;
            
            correctedPositiveLeadNames = getCorrectedLeadNames("阳性导联");
            correctedBorderLineLeadNames = getCorrectedLeadNames("临界导联");
            correctedWaveLeadNames = getCorrectedLeadNames("波形");
            
            generateThirdContent();
            generateFourthContent();
            generateFifthContent();
        }

        private void generateFifthContent()
        {
            bool hasPositiveLead = correctedPositiveLeadNames.Count > 0;
            bool hasBorderLineLead = correctedBorderLineLeadNames.Count > 0;
            bool hasWaveLead = correctedWaveLeadNames.Count > 0;
            if(hasPositiveLead && hasWaveLead)
            {
                this.textBoxmyocardialIschemiaPositionLeveal.Text = "存在（特异性波形：U、L、小v波）, 存在冠脉狭窄可能。";
            }
            if (hasPositiveLead && !hasWaveLead)
            {
                this.textBoxmyocardialIschemiaPositionLeveal.Text = "存在其他波形（V波、M波、W波、N波、下行波）,考虑存在冠脉微血管病变可能。";
            }

            if (!hasPositiveLead && hasWaveLead)
            {
                this.textBoxmyocardialIschemiaPositionLeveal.Text = "考虑冠脉有斑块形成，血管弹性下降或者冠脉储备功能不足的可能考虑暂时未引起心肌缺血,。";
            }
            if (!hasPositiveLead && !hasWaveLead)
            {
                this.textBoxmyocardialIschemiaPositionLeveal.Text = "存在其他波形（V波、M波、W波、N波、下行波）,考虑在运动负荷过程中，冠脉血流储备功能尚可，能及时供血，考虑暂时未存在缺血可能。";
            }
            if(!hasPositiveLead && hasBorderLineLead)
            {
                this.textBoxmyocardialIschemiaPositionLeveal.Text = "具有临界导联，考虑在运动负荷过程中，冠脉血流储备功能下降。";
            }
        }

        private void generateFourthContent()
        {
            int positiveCount = correctedPositiveLeadNames.Count;
            DescriptionCode.MiRiskDescDic.TryGetValue(positiveCount, out string riskDesc);
            this.textBoxMyocardialIschemiaLeveal.Text = riskDesc+"。";
            if(positiveCount>= DescriptionCode.MiRiskLimit)
            {
                this.textBoxMyocardialIschemiaLeveal.Text += "考虑心肌缺血累及全部心肌。";
                return;
            }
            
            if(correctedPositiveLeadNames.Contains(LeadName.aVR))
            {
                this.textBoxMyocardialIschemiaLeveal.Text += "考虑心肌细胞缺血范围累及下壁;";
            }

            bool isFrontIncluded = false;
            foreach (KeyValuePair<HashSet<LeadName>, string> entry in DescriptionCode.MiPositionDescDic)
            {
                HashSet<LeadName> leadNameKeys = entry.Key;
                if (getIntersectCount(leadNameKeys, correctedPositiveLeadNames) >= DescriptionCode.MiRiskDescCountLimit)
                {
                    if(isFrontIncluded == false)
                    {
                        isFrontIncluded = leadNameKeys.Count >= DescriptionCode.ALL_FRONT_COUNT;
                    }
                    this.textBoxMyocardialIschemiaLeveal.Text += entry.Value + ";";
                }
            }

            if(!isFrontIncluded)
            {
                foreach (KeyValuePair<HashSet<LeadName>, string> entry in DescriptionCode.MiPositionDescDicFront)
                {
                    HashSet<LeadName> leadNameKeys = entry.Key;
                    if (getIntersectCount(leadNameKeys, correctedPositiveLeadNames) >= DescriptionCode.MiRiskDescCountLimit)
                    {
                        this.textBoxMyocardialIschemiaLeveal.Text += entry.Value + ";";
                    }
                }
            }
        }
        
        private void generateThirdContent()
        {
            this.textBoxCoronaryStenosis.Text = "";
            if (correctedWaveLeadNames.Count == 0)
            {
                this.textBoxCoronaryStenosis.Text += "不存在（特异性波形：U、L、小v波），暂时不考虑存在冠脉狭窄的可能。";
                return;
            }

            bool hasNarrowDesc = false;
            foreach (KeyValuePair<HashSet<LeadName>, string> entry in DescriptionCode.NarrowDescDic)
            {
                HashSet<LeadName> leadNameKeys = entry.Key;
                if (getIntersectCount(leadNameKeys, correctedWaveLeadNames) >= DescriptionCode.NarrowDescCountLimit)
                {
                    this.textBoxCoronaryStenosis.Text += setToString(leadNameKeys) + "存在U型波、L型波、小V波."+(entry.Value + "");
                    hasNarrowDesc = true;

                    List<Double> relativeDecreases = getRelativeDecreaseOfPositiveLead(leadNameKeys);
                    int keyIndex = roundDoubleToInt(relativeDecreases.Max() * 10.0d);
                    // round max to int
                    DescriptionCode.NarrowPercentageDic.TryGetValue(keyIndex, out string narrowDesc);
                    this.textBoxCoronaryStenosis.Text += "根据振幅下降值为"+ relativeDecreases.Max() + entry.Value + narrowDesc;
                }
            }

            if (!hasNarrowDesc && getIntersectCount(DescriptionCode.NarrowDescDicSingle.Keys.First(), correctedWaveLeadNames) >= DescriptionCode.NarrowDescCountSingleLimit)
            {
                this.textBoxCoronaryStenosis.Text += "存在U型波、L型波、小V波."+DescriptionCode.NarrowDescDicSingle.Values.First() + ",";
                hasNarrowDesc = true;
                List<Double> relativeDecreases = getRelativeDecreaseOfPositiveLead(correctedWaveLeadNames);
                int keyIndex = roundDoubleToInt(relativeDecreases.Max() * 10.0d);
                DescriptionCode.NarrowPercentageDic.TryGetValue(keyIndex, out string narrowDesc);
                this.textBoxCoronaryStenosis.Text += "根据振幅下降值为" + relativeDecreases.Max() + "。考虑冠脉狭窄存在" + narrowDesc;
            }
        }

        private string setToString(HashSet<LeadName> leadNames)
        {
            string result = "";
            foreach (LeadName leadName in leadNames)
            {
                result += leadName.ToString() + ",";
            }
            return result;
        }

        private int roundDoubleToInt(Double d)
        {
            if (d > 6.6d)
            {
                return 7;
            }
            return (int)(d);
        }

        private List<Double> getRelativeDecreaseOfPositiveLead(HashSet<LeadName> leadNames)
        {
            List<Double> values = new List<Double>();
            foreach (LeadName leadName in leadNames)
            {
                string value = getResultItemValueByNameAndLeadName("相对下降(%)", leadName);
                // parse vaule to double
                values.Add(Double.Parse(value));
            }
            return values;

        }

        private int getIntersectCount(HashSet<LeadName> set1, HashSet<LeadName> set2)
        {
            int count = 0;
            foreach (LeadName leadName in set1)
            {
                if (set2.Contains(leadName))
                {
                    count++;
                }
            }
            return count;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            ECG_TYPE type = this.myParentForm.getFileType(latestFile);
            if (type == ECG_TYPE.REST)
            {
                this.labelMaxHr.Text = "心率：";
                this.labelExerciseTime.Text = "平均电压：";
                this.buttonPreStep.Visible = false;
                this.buttonNextStep.Visible = false;

                this.labelPercentageOfBlock.Visible = false;
                this.progressBar1.Visible = false;
                this.button7.Visible = false;
                this.labelAiResult.Visible = false;
                this.textBoxDiagnosis.Visible = false;

                this.labelRestDifferOf12Leads.Visible = true;
                this.labelRestAverageOfChest.Visible = true;
                this.restAverageOf12Leads.Visible = true;
                this.restAverageOfLimb.Visible = true;
                this.restAverageOfChest.Visible = true;
                this.restDifferOf12Leads.Visible = true;
                this.labelRestAverageOfLimb.Visible = true;
                this.labelRestAverageOf12Leads.Visible = true;
                this.textBoxConclution.Text = "1、心脏既往情况：\r\n2、心肌细胞活力状态：\r\n3、心肌缺血程度：";
            }
            else
            {
                this.buttonPreStep.Visible = true;
                this.buttonNextStep.Visible = true;

                this.labelPercentageOfBlock.Visible = true;
                this.progressBar1.Visible = true;
                this.button7.Visible = true;
                this.labelAiResult.Visible = true;
                this.textBoxDiagnosis.Visible = true;

                this.panel1.Visible = true;
                this.panel2.Visible = false;
                this.buttonNextStep.Visible = true;
                this.buttonPreStep.Visible = false;

            }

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
        static private List<string> HeadWithWaveType = new List<string>() { "波形" };
        static private List<string> AllWaveType = new List<string>() { "U", "L", "V", "" };
        static private List<string> AllWaveTypeRest = new List<string>() { "单峰", "双峰", "三峰", "波浪","前低后高", "前高后低","" };

        private string getContentOfHeader(DataGridViewCellEventArgs e)
        {
            return this.dataGridView1.Columns[e.ColumnIndex].HeaderText;
        }

        private void setContentToEmptyOfOtherCellInSameColumn(DataGridViewCellEventArgs e)
        {
            for (int i = 0; i < this.dataGridView1.Rows.Count; i++)
            {
                if (i != e.RowIndex)
                {
                    DataGridViewCell firstCell = this.dataGridView1.Rows[i].Cells[0];
                    string firstCellContent = firstCell.Value.ToString();
                    if (doesFirstCellContainStrings(HeadWithPositiveOrNagetive, firstCellContent))
                    {
                        DataGridViewCell cell = this.dataGridView1.Rows[i].Cells[e.ColumnIndex];
                        cell.Value = "";
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                return;
            }
            string firstCellContent = getFirstCellOfClickedRow(e);
            DataGridViewCell cell = this.dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            string currentContent = getClickedCellValueOfDataGrid(e);
            if (doesFirstCellContainStrings(HeadWithPositiveOrNagetive, firstCellContent))
            {
                if (currentContent.Length > 0)
                {
                    cell.Value = "";
                }
                else if (currentContent.Length == 0)
                {
                    cell.Value = getContentOfHeader(e);
                    setContentToEmptyOfOtherCellInSameColumn(e);
                }
            }
            if (doesFirstCellContainStrings(HeadWithWaveType, firstCellContent))
            {
                string latestFile = this.myParentForm.getLatestEcgFile(ECG_TYPE.ALL);
                if (latestFile == null)
                {
                    return;
                }
                ECG_TYPE type = this.myParentForm.getFileType(latestFile);

                List<string> waveType = type == ECG_TYPE.EXERCISE ? AllWaveType : AllWaveTypeRest;

                int position = getPositionOf(currentContent, waveType);
                if (position >= 0)
                {
                    cell.Value = getNextPositionOfCircle(waveType, position);
                }
                else
                {
                    cell.Value = waveType[0];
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

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private void WriteResult2ExcelAndPrint(string targetExcelFileName)
        {

            String path = this.cfg.AppSettings.Settings["FilePath"].Value;

            string fullFilePath = targetExcelFileName;
            // try to delte the file if it exists
            try
            {
                if (File.Exists(fullFilePath))
                {
                    File.Delete(fullFilePath);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("我异常了，看看excel文件是不是打开了。如果没有，就去找一下开发的，并告诉他原因：" + e.Message);
                return;
            }

            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.printTemplate.xlsx"))
            {

                Workbook workbook = new Workbook();
                // write result into excel file
                try
                {
                    workbook.LoadFromStream(fsRead);

                    Worksheet sheet0 = workbook.Worksheets[0];
                    sheet0["D3"].Text = this.result.targetHr;
                    sheet0["D4"].Text = this.result.maxOutputPower;
                    sheet0["D5"].Text = this.result.execiseTime;
                    sheet0["D6"].Text = this.result.QrsDuration;

                    for (int i = 0; i <= (((short)LeadName.V6)); i++)
                    {
                        sheet0[increaseChar('D', i) + (7)].Text = getResultItemValueByNameAndLeadName("阳性导联", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (8)].Text = getResultItemValueByNameAndLeadName("临界导联", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (9)].Text = getResultItemValueByNameAndLeadName("相对下降(%)", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (10)].Text = getResultItemValueByNameAndLeadName("绝对下降(uV)", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (11)].Text = getResultItemValueByNameAndLeadName("下降/最大（%）", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (12)].Text = getResultItemValueByNameAndLeadName("波形", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (13)].Text = getResultItemValueByNameAndLeadName("初始电压", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (14)].Text = getResultItemValueByNameAndLeadName("噪声导联", LeadName.I + i);
                    }

                    sheet0["A16"].Text = this.result.conclution == null ? "" : this.result.conclution;

                    sheet0.PageSetup.Orientation = PageOrientationType.Landscape;
                    sheet0.PageSetup.IsFitToPage = true;

                    Worksheet sheet1 = workbook.Worksheets[1];

                    sheet1["A4"].Text = this.result.pastHeartConclution == null ? "" : this.result.pastHeartConclution;
                    sheet1["A6"].Text = this.result.exerciseHeartConclution == null ? "" : this.result.exerciseHeartConclution;
                    sheet1["A8"].Text = this.result.coronaryStenosis == null ? "" : this.result.coronaryStenosis;
                    sheet1["A10"].Text = this.result.myocardialIschemiaLeveal == null ? "" : this.result.myocardialIschemiaLeveal;
                    sheet1["A12"].Text = this.result.myocardialIschemiaPositionLeveal == null ? "" : this.result.myocardialIschemiaPositionLeveal;

                    sheet1.PageSetup.Orientation = PageOrientationType.Landscape;
                    sheet1.PageSetup.IsFitToPage = true;
                    workbook.SaveToFile(fullFilePath);
                    workbook.PrintDocument.Print();
                }
                catch (Exception e)
                {
                    MessageBox.Show("我异常了，去找一下开发的。并告诉他原因：" + e.Message);
                }
            }
        }

        private void WriteResult2ExcelAndPrintRest(string targetRestExcelFileName)
        {

            String path = this.cfg.AppSettings.Settings["FilePath"].Value;

            string fullFilePath = targetRestExcelFileName;
            // try to delte the file if it exists
            try
            {
                if (File.Exists(fullFilePath))
                {
                    File.Delete(fullFilePath);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("我异常了，看看excel文件是不是打开了。如果没有，就去找一下开发的，并告诉他原因：" + e.Message);
                return;
            }

            Assembly assm = this.GetType().Assembly;
            using (Stream fsRead = assm.GetManifestResourceStream("BspUniform1.Resources.printTemplate_rest.xlsx"))
            {

                Workbook workbook = new Workbook();
                // write result into excel file
                try
                {
                    workbook.LoadFromStream(fsRead);

                    Worksheet sheet0 = workbook.Worksheets[0];
                    sheet0["D3"].Text = this.result.targetHr;
                    sheet0["D4"].Text = this.result.QrsDuration;
                    sheet0["D5"].Text = this.result.maxOutputPower;
                    sheet0["D6"].Text = this.result.restAverageOf12Leads;
                    sheet0["D7"].Text = this.result.restAverageOfLimb;
                    sheet0["D8"].Text = this.result.restAverageOfChest;
                    sheet0["D9"].Text = this.result.restDifferOf12Leads;

                    for (int i = 0; i <= (((short)LeadName.V6)); i++)
                    {
                        sheet0[increaseChar('D', i) + (10)].Text = getResultItemValueByNameAndLeadName("阳性导联", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (11)].Text = getResultItemValueByNameAndLeadName("临界导联", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (12)].Text = getResultItemValueByNameAndLeadName("高频形态指数(HFMI)", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (13)].Text = getResultItemValueByNameAndLeadName("各导联峰值电压", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (14)].Text = getResultItemValueByNameAndLeadName("波形", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (15)].Text = getResultItemValueByNameAndLeadName("噪声导联", LeadName.I + i);

                    }

                    sheet0["A16"].Text = this.result.conclution == null ? "" : this.result.conclution;

                    sheet0.PageSetup.Orientation = PageOrientationType.Landscape;
                    sheet0.PageSetup.IsFitToPage = true;

                    workbook.SaveToFile(fullFilePath);
                    workbook.PrintDocument.Print();
                }
                catch (Exception e)
                {
                    MessageBox.Show("我异常了，去找一下开发的。并告诉他原因：" + e.Message);
                }
            }
        }

        private string increaseChar(Char d, int i) { return (char)(d + i) + ""; }

        private string getResultItemValueByNameAndLeadName(string name, LeadName leadName)
        {
            string result = "";
            foreach (DataItem item in this.result.items)
            {
                if (item.Name.Contains(name))
                {
                    PropertyInfo[] properties = item.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
                    foreach (PropertyInfo property in properties)
                    {
                        if (property.Name.ToLower().Contains(leadName.ToString().ToLower()))
                        {
                            result = property.GetValue(item).ToString();
                            return result;
                        }
                    }
                }
            }
            return result;
        }

        PrintDialog dialog = new PrintDialog();

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            string latestFile = this.myParentForm.getLatestEcgFile(ECG_TYPE.ALL);
            if (latestFile == null)
            {
                return;
            }
            ECG_TYPE type = this.myParentForm.getFileType(latestFile);

            if (this.checkBox1.Checked)
            {
                if (type == ECG_TYPE.EXERCISE)
                {
                    this.MyParentForm.startStressThreadForPrint();
                    string targetExcelFileName = this.jsonFileName.Replace(".json", ".xlsx");
                    WriteResult2ExcelAndPrint(targetExcelFileName);
                }
                else
                {
                    this.MyParentForm.startRestThreadForPrint();
                    string targetExcelFileName = this.jsonFileName.Replace(".json", ".xlsx");
                    WriteResult2ExcelAndPrintRest(targetExcelFileName);
                }
            }

        }

        private void AcdResultForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
        }
        private string miAnalysisExeFileName = "bsp_mi.exe";
        private void annCorect_Click(object sender, EventArgs e)
        {
            string miPath = this.myParentForm.AcdPathConfiged() ?
                 this.cfg.AppSettings.Settings["AcdAnalysisPath"].Value : this.myParentForm.getCurrentExeFilePath() + miAnalysisExeFileName;

            string latestFile = this.myParentForm.getLatestEcgFile(ECG_TYPE.ALL);
            string bspFilname = this.myParentForm.changeInputFilenameSuffix(latestFile, "_bsp");
            string jsonFileName = this.myParentForm.changeInputFilenameSuffix(latestFile, "_mi.json");
            startMiThread(miPath, bspFilname, jsonFileName);
        }

        private void startMiThread(string exePath, string bspFilname, string jsonFileName)
        {
            Thread thread = new Thread(() => startMiAnalysis(exePath, bspFilname, jsonFileName));
            thread.Start();
            //wait for the thead finishing
            thread.Join();

            //read json file
            string json = File.ReadAllText(jsonFileName);
            if (json.Contains(MI_JSON_POSITIVE))
            {
                this.progressBar1.Value = 75;
            }
            else
            {
                this.progressBar1.Value = 45;
            }
        }

        private void startMiAnalysis(string miAnalysisPath, string inputfile, string output)
        {
            Process pro = new Process();//打开程序B
            string workpath = Path.GetDirectoryName(miAnalysisPath);

            pro.StartInfo.UseShellExecute = false; //关闭Shell的使用  
            pro.StartInfo.CreateNoWindow = true; // 设置不显示窗口 
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;


            pro.StartInfo.WorkingDirectory = workpath;///需要更改新线程的工作目录 不更改目录的话会出现一些意外的错误
            pro.StartInfo.FileName = miAnalysisPath; //启动的程序路径
            // pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = createExeArguments(inputfile, output);
            pro.Start();
            pro.WaitForExit();
        }

        private string createExeArguments(string input, string output)
        {
            return string.Format(" -i {0} -o {1}", input, output);
        }

        private string generateForthConclution()
        {
            return "";
        }

        private HashSet<LeadName> getCorrectedLeadNames(string headerString)
        {

            bool rightInput = doesFirstCellContainStrings(HeadWithPositiveOrNagetive, headerString) || doesFirstCellContainStrings(HeadWithWaveType, headerString);
            if (!rightInput)
            {
                return null;
            }

            int rowCount = this.dataGridView1.RowCount;

            HashSet<LeadName> leadNames = new HashSet<LeadName>();

            for (int i = 0; i < rowCount; i++)
            {
                bool isWantedRow = this.dataGridView1.Rows[i].Cells[0].Value.ToString().Contains(headerString);
                if (isWantedRow)
                {
                    int cells = this.dataGridView1.Rows[i].Cells.Count;
                    for (int j = 1; j < cells; j++)
                    {
                        string cellValue = this.dataGridView1.Rows[i].Cells[j].Value.ToString();
                        if (cellValue.Trim().Length > 0)
                        {
                            LeadName leadName = getLeadNameByNumber(j - 1);
                            leadNames.Add(leadName);
                        }
                    }
                }
            }
            return leadNames;
        }

        private LeadName getLeadNameByNumber(int i)
        {
            return (LeadName)Enum.ToObject(typeof(LeadName), i);
        }

        private bool isHyperQPositive() {
            return this.correctedPositiveLeadNames.Count > 0;
        }

        private bool isHyperQWaved()
        {
            return this.correctedWaveLeadNames.Count > 0;
        }

        private void textBoxExerciseHeartConclution_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            // check if the pressed key is 1, 2 or 3
            if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1)
            {
                this.textBoxExerciseHeartConclution.Text = "阴性";
            }
            else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2)
            {
                this.textBoxExerciseHeartConclution.Text = "阳性";
            }
            else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3)
            {
                this.textBoxExerciseHeartConclution.Text = "疑似阳性";
            } else
            {
                this.textBoxExerciseHeartConclution.Text = "";
            }
        }

        private void AcdResultForm_Shown(object sender, EventArgs e)
        {

        }

        private void AcdResultForm_VisibleChanged(object sender, EventArgs e)
        {
            // test if the current file is Resting ECG
            string latestFile = this.myParentForm.getLatestEcgFile(ECG_TYPE.ALL);
            if (latestFile == null)
            {
                return;
            }
            ECG_TYPE type  = this.myParentForm.getFileType(latestFile);
            if (type == ECG_TYPE.REST)
            {
                ExportExcelItemRest exportExcelItemRest = (ExportExcelItemRest)this.exportExcelItem;
                // this.textBoxName.Text = exportExcelItemRest.Name;
                this.result.name = exportExcelItemRest.Name;
                
                this.labelMaxHr.Text = "心率：";
                this.labelExerciseTime.Text = "平均电压：";
                this.buttonPreStep.Visible = false;
                this.buttonNextStep.Visible = false;

                this.labelPercentageOfBlock.Visible = false;
                this.progressBar1.Visible = false;
                this.button7.Visible = false;
                this.labelAiResult.Visible = false;
                this.textBoxDiagnosis.Visible = false;

                this.labelRestDifferOf12Leads.Visible = true;
                this.labelRestAverageOfChest.Visible = true;
                this.restAverageOf12Leads.Visible = true;
                this.restAverageOfLimb.Visible = true;
                this.restAverageOfChest.Visible = true;
                this.restDifferOf12Leads.Visible = true;
                this.labelRestAverageOfLimb.Visible = true;
                this.labelRestAverageOf12Leads.Visible = true;
                this.textBoxConclution.Text = "1、心脏既往情况：\r\n2、心肌细胞活力状态：\r\n3、心肌缺血程度：";

            }
            else if (type == ECG_TYPE.EXERCISE)
            {
                ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
                this.textBoxName.Text = exportExcelItem.Name;
                this.textBoxDiagnosis.Text = this.result.diagnosis;
                this.result.name = exportExcelItem.Name;
                this.result.diagnosis = this.result.diagnosis.Replace("\n", "。");

                List<string> percentages = searchPercentagesInDiagnosisWithRegex(textBoxDiagnosis.Text);
                int maxPercentage = getMaxPercentageInStringList(percentages);
                setProgressBarForecolorBasedOnPercentage(maxPercentage);
                this.progressBar1.Value = maxPercentage;

                this.buttonPreStep.Visible = true;
                this.buttonNextStep.Visible = true;

                this.labelPercentageOfBlock.Visible = true;
                this.progressBar1.Visible = true;
                this.button7.Visible = true;
                this.labelAiResult.Visible = true;
                this.textBoxDiagnosis.Visible = true;

            }
            this.dataGridView1.DataSource = this.result.items;
        }
    }
}
