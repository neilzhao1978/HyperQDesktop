using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BspUniform1.bspFileFormat;
using ECGConversion;
using EnumsNET;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.Streaming.Values;
using Spire.Xls;
using static alglib;

using ECGConversion.ECGDemographics;
using ECGConversion.ECGSignals;
using ECGConversion.ECGManagementSystem;
using Timer = System.Windows.Forms.Timer;
using ECGConversion.ECGGlobalMeasurements;
using System.Drawing.Printing;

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
            Control.CheckForIllegalCrossThreadCalls = false;
        }

        internal void setExportExcelItem(IExportExcelItem exportExcelItem)
        {
            this.exportExcelItem = exportExcelItem;
        }

        internal void setJsonFileName(string jsonFileName)
        {
            this.jsonFileName = jsonFileName;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.myParentForm.acdResultForm = null;
            this.myParentForm.toggleShowToolBox(false);
            this.timer.Stop();
            this.timer.Dispose();
            this.Close();
        }

        public void parseJsonFile(string jsonFileName)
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
            if(this.exportExcelItem.getEcgType() == ECG_TYPE.STRESS)
            {
                exportExcersiceExcelItemToResult();
            }
            else if (this.exportExcelItem.getEcgType() == ECG_TYPE.REST)
            {
                exportRestExcelItemToResult();
            }
        }

        private void exportExcersiceExcelItemToResult()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            this.result.name = exportExcelItem.Name;
            this.result.Age = exportExcelItem.Age;
            this.result.Gender = exportExcelItem.Gender;
            this.result.targetHr = exportExcelItem.TargetHr;
            this.result.MaxHr = exportExcelItem.MaxHeartRate;
            this.result.RestHr = exportExcelItem.AverageRestHeartRate;
            this.result.MaxHrPercentage = exportExcelItem.MaxHeartRatePercentage;
            this.result.execiseTime = exportExcelItem.ExerciseTime;
            this.result.maxOutputPower = exportExcelItem.MaxPower;
            this.result.QrsDuration = exportExcelItem.QrsDuration;

            this.result.items.Add(getPositiveLeadsFromExcelItem());
            this.result.items.Add(getBorderLineLeadsFromExcelItem());
            this.result.items.Add(getRelativeDecreaseFromExcelItem());
            this.result.items.Add(getAbsoluteDecreaseFromExcelItem());
            this.result.items.Add(getMaxVoltageOfAllLeads());
            this.result.items.Add(getWaveType());
            this.result.items.Add(getInitialVotage());
            this.result.items.Add(getNoiseLeadsFromExcelItem());
        }

        private void exportRestExcelItemToResult()
        {
            ExportExcelItemRest exportExcelItemRest = (ExportExcelItemRest)this.exportExcelItem;
            
            this.result.name = exportExcelItemRest.Name;
            this.result.Age = exportExcelItemRest.Age;
            this.result.Gender = exportExcelItemRest.Gender;
            //this.result.execiseTime = exportExcelItemRest.AverageOfAllLeadsMaxVoltage;
            this.result.maxOutputPower = exportExcelItemRest.MaxPower;
            this.result.QrsDuration = exportExcelItemRest.QrsDuration;
            this.result.restAverageOfLimb = exportExcelItemRest.getAverageOfMaxVoltageOfLimbLeads();
            this.result.restDifferOf12Leads = exportExcelItemRest.MaximumVoltageDifference;
            this.result.restAverageOfChest = exportExcelItemRest.getAverageOfMaxVoltageOfChestLeads();
            this.result.restAverageOf12Leads = exportExcelItemRest.AverageOfAllLeadsMaxVoltage;

            // this.result.items.Add(getPositiveLeadsFromExcelItemRest());
            // this.result.items.Add(getBorderLineLeadsFromExcelItemRest()); // need to be corrected
            this.result.items.Add(getHMILeadsFromExcelItem());
            this.result.items.Add(getPeakVoltageItem());
            // this.result.items.Add(getWaveTypeRest());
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
            item.IValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.I);
            item.IiValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.II);
            item.IiiValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.III);
            item.AvrValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.aVR);
            item.AvlValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.aVL);
            item.AvfValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.aVF);
            item.V1Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V1);
            item.V2Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V2);
            item.V3Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V3);
            item.V4Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V4);
            item.V5Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V5);
            item.V6Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V6);
            return item;
        }

        private string getLeadNameOfState(string allPositiveValueOfLeads, LeadName leadName)
        {
            string leadNameStr = leadName.ToString();
            List<string> leadNames = new List<string>(allPositiveValueOfLeads.ToUpper().Split(' '));
            return leadNames.Contains(leadNameStr.ToUpper()) ? leadNameStr.ToUpper() : "";
        }

        private DataItem getPositiveLeadsFromExcelItemRest()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "阳性导联";
            item.IValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.I);
            item.IiValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.II);
            item.IiiValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.III);
            item.AvrValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.aVR);
            item.AvlValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.aVL);
            item.AvfValue = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.aVF);
            item.V1Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V1);
            item.V2Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V2);
            item.V3Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V3);
            item.V4Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V4);
            item.V5Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V5);
            item.V6Value = getLeadNameOfState(exportExcelItem.PositiveLeads, LeadName.V6);
            return item;
        }

        private DataItem getBorderLineLeadsFromExcelItemRest()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "临界导联";
            item.IValue = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.I);
            item.IiValue = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.II);
            item.IiiValue = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.III);
            item.AvrValue = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.aVR);
            item.AvlValue = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.aVL);
            item.AvfValue = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.aVF);
            item.V1Value = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.V1);
            item.V2Value = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.V2);
            item.V3Value = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.V3);
            item.V4Value = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.V4);
            item.V5Value = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.V5);
            item.V6Value = getLeadNameOfState(exportExcelItem.BorderLineLeads, LeadName.V6);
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
            item.IValue = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.I);
            item.IiValue = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.II);
            item.IiiValue = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.III);
            item.AvrValue = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.aVR);
            item.AvlValue = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.aVL);
            item.AvfValue = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.aVF);
            item.V1Value = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.V1);
            item.V2Value = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.V2);
            item.V3Value = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.V3);
            item.V4Value = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.V4);
            item.V5Value = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.V5);
            item.V6Value = getLeadNameOfState(exportExcelItem.BorderLeads, LeadName.V6);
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



        private DataItem getNoiseLeadsFromExcelItem()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "噪声导联";
            item.IValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.I);
            item.IiValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.II);
            item.IiiValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.III);
            item.AvrValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.aVR);
            item.AvlValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.aVL);
            item.AvfValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.aVF);
            item.V1Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V1);
            item.V2Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V2);
            item.V3Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V3);
            item.V4Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V4);
            item.V5Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V5);
            item.V6Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V6);
            return item;
        }

        private DataItem getNoiseLeadsFromExcelItemRest()
        {
            ExportExcelItemRest exportExcelItem = (ExportExcelItemRest)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "噪声导联";
            item.IValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.I);
            item.IiValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.II);
            item.IiiValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.III);
            item.AvrValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.aVR);
            item.AvlValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.aVL);
            item.AvfValue = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.aVF);
            item.V1Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V1);
            item.V2Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V2);
            item.V3Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V3);
            item.V4Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V4);
            item.V5Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V5);
            item.V6Value = getLeadNameOfState(exportExcelItem.NoiseLeads, LeadName.V6);
            return item;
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

        private DataItem getMaxVoltageOfAllLeads()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            DataItem item = new DataItem();
            item.Name = "最高电压值";
            item.IValue = exportExcelItem.IMaxVoltage;
            item.IiValue = exportExcelItem.IiMaxVoltage;
            item.IiiValue = exportExcelItem.IiiMaxVoltage;
            item.AvrValue = exportExcelItem.AvrMaxVoltage;
            item.AvlValue = exportExcelItem.AvlMaxVoltage;
            item.AvfValue = exportExcelItem.AvfMaxVoltage;
            item.V1Value  = exportExcelItem.V1MaxVoltage;
            item.V2Value  = exportExcelItem.V2MaxVoltage;
            item.V3Value  = exportExcelItem.V3MaxVoltage;
            item.V4Value  = exportExcelItem.V4MaxVoltage;
            item.V5Value  = exportExcelItem.V5MaxVoltage;
            item.V6Value  = exportExcelItem.V6MaxVoltage;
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
            this.panelFirstPageMain.Controls.Add(this.panelRestForFirstPage);
            this.panelFirstPageMain.Controls.Add(this.panelForPageOneInput);
            //  this.panel1.Controls.Add(this.textBoxDiagnosis);
            //  this.panel1.Controls.Add(this.textBoxTargetHr);
            // this.panel1.Controls.Add(this.textBoxMaxOutputPower);
            // this.panel1.Controls.Add(this.textBoxExerciseDuration);
            // this.panel1.Controls.Add(this.textBoxQRSDuration);

            //  this.panel1.Controls.Add(this.labelPercentageOfBlock);
            // this.panel1.Controls.Add(this.labelAiResult);
            //   this.panel1.Controls.Add(this.labelMaxHr);
            //  this.panel1.Controls.Add(this.labelMaxVoltage);
            //  this.panel1.Controls.Add(this.labelQrsTime);
            //  this.panel1.Controls.Add(this.labelExerciseTime);
            // this.panel1.Controls.Add(this.labelLeadSituation);
            this.panelFirstPageMain.Controls.Add(this.dataGridView1);

            this.panelFirstPageMain.Visible = true;

            this.textBoxName.DataBindings.Add("Text", this.result, "name", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxAge.DataBindings.Add("Text", this.result, "age", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxGender.DataBindings.Add("Text", this.result, "gender", false, DataSourceUpdateMode.OnPropertyChanged);

            this.textBoxHrPercent.DataBindings.Add("Text", this.result, "MaxHrPercentage", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMaxHr.DataBindings.Add("Text", this.result, "MaxHr", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxTargetHr.DataBindings.Add("Text", this.result, "targetHr", false, DataSourceUpdateMode.OnPropertyChanged);
            // this.textBoxRestHr.DataBindings.Add("Text", this.result, "RestHr", false, DataSourceUpdateMode.OnPropertyChanged);

            this.textBoxExerciseDuration.DataBindings.Add("Text", this.result, "execiseTime", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMaxOutputPower.DataBindings.Add("Text", this.result, "maxOutputPower", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxQRSDuration.DataBindings.Add("Text", this.result, "QrsDuration", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxDiagnosis.DataBindings.Add("Text", this.result, "diagnosis", false, DataSourceUpdateMode.OnPropertyChanged);

            this.result.pastHeartConclution = "参见运动负荷检测报告相关页";
            // this.result.exerciseHeartConclution = "详情参见运动负荷检测报告相关页";

            this.textBoxPastHeartConclution.DataBindings.Add("Text", this.result, "pastHeartConclution", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxExerciseHeartConclution.DataBindings.Add("Text", this.result, "exerciseHeartConclution", false, DataSourceUpdateMode.OnPropertyChanged);
            // this.textBoxCoronaryStenosis.DataBindings.Add("Text", this.result, "coronaryStenosis", false, DataSourceUpdateMode.OnPropertyChanged);
            // this.textBoxMyocardialIschemiaLeveal.DataBindings.Add("Text", this.result, "myocardialIschemiaLeveal", false, DataSourceUpdateMode.OnPropertyChanged);


            this.textBoxSpecialWvLeadName.DataBindings.Add("Text", this.result, "SpecialWvLeadName", false, DataSourceUpdateMode.OnPropertyChanged);
            
            this.radioButtonIsNarrow.DataBindings.Add("Checked", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonIsNotNarrow.DataBindings.Add("Checked", this.result, "IsCvNotNarrow", false, DataSourceUpdateMode.OnPropertyChanged);

            // this.panelNarrowRelated.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);

            this.checkBoxLAD.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxLCx.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxRCA.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxDJZ.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);

            this.radioButtonNarrowLess25.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonNarrow25to75.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonNarrowBig75.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonNarrowOther.DataBindings.Add("Enabled", this.result, "IsCvNarrow", false, DataSourceUpdateMode.OnPropertyChanged);

            this.textBoxMaxDecrease.DataBindings.Add("Text", this.result, "MaxDecrease", false, DataSourceUpdateMode.OnPropertyChanged);

            this.checkBoxLAD.DataBindings.Add("Checked", this.result, "RelatedVessleLAD", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxLCx.DataBindings.Add("Checked", this.result, "RelatedVessleLCx", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxRCA.DataBindings.Add("Checked", this.result, "RelatedVessleRCA", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxDJZ.DataBindings.Add("Checked", this.result, "RelatedVessleDJZ", false, DataSourceUpdateMode.OnPropertyChanged);

            this.radioButtonNarrowLess25.DataBindings.Add("Checked", this.result, "NarrowLess50", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonNarrow25to75.DataBindings.Add("Checked", this.result, "Narrow25to75", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonNarrowBig75.DataBindings.Add("Checked", this.result,  "NarrowBig75", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonNarrowOther.DataBindings.Add("Checked", this.result,  "NarrowOther", false, DataSourceUpdateMode.OnPropertyChanged);

            this.textBoxPositiveLeadName.DataBindings.Add("Text", this.result, "PositiveLeadName", false, DataSourceUpdateMode.OnPropertyChanged);

            this.radioButtonMIOther.DataBindings.Add("Checked", this.result, "MIdegreeOther", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonMILow.DataBindings.Add("Checked", this.result, "MIdegreeLow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonMIMiddle.DataBindings.Add("Checked", this.result, "MIdegreeMiddle", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonMIHeavy.DataBindings.Add("Checked", this.result, "MIdegreeHeavy", false, DataSourceUpdateMode.OnPropertyChanged);
            this.radioButtonMIVital.DataBindings.Add("Checked", this.result, "MiDegreeVital", false, DataSourceUpdateMode.OnPropertyChanged);
            
            this.checkBoxMicroButtom.DataBindings.Add("Checked", this.result, "HeartButtom", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxMicroFlank.DataBindings.Add("Checked", this.result, "HeartFlank", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxMicroFrontSeparator.DataBindings.Add("Checked", this.result, "HeartFrontSeparator", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxMicroFront.DataBindings.Add("Checked", this.result, "HeartFront", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxMicroBack.DataBindings.Add("Checked", this.result, "HeartBack", false, DataSourceUpdateMode.OnPropertyChanged);

            // MI Reason
            this.checkBoxReasonMINarrow.DataBindings.Add("Checked", this.result, "MIReasonNarrow", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxReasonMIMicro.DataBindings.Add("Checked", this.result, "MIReasonMicor", false, DataSourceUpdateMode.OnPropertyChanged);
            this.checkBoxReasonMIOther.DataBindings.Add("Checked", this.result, "MIReasonOther", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxCoronaryStenosis.DataBindings.Add("Text", this.result, "NarrowDescription", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMyocardialIschemiaLeveal.DataBindings.Add("Text", this.result, "MIDescription", false, DataSourceUpdateMode.OnPropertyChanged);

            // heart functional
            textBoxMedicineIn48H.DataBindings.Add("Text", this.result, "MedicineIn48H", false, DataSourceUpdateMode.OnPropertyChanged);
            textBoxInitAverageVoltage.DataBindings.Add("Text", this.result, "InitAverageVoltage", false, DataSourceUpdateMode.OnPropertyChanged);
            textBoxInitAverageVoltageOnlimb.DataBindings.Add("Text", this.result, "InitAverageVoltageOnlimb", false, DataSourceUpdateMode.OnPropertyChanged);
            textBoxInitAverageVoltageOnChest.DataBindings.Add("Text", this.result, "InitAverageVoltageOnChest", false, DataSourceUpdateMode.OnPropertyChanged);
            textBoxQRSDuration2.DataBindings.Add("Text", this.result, "QRSDuration", false, DataSourceUpdateMode.OnPropertyChanged);
            textBoxMaxVoltage.DataBindings.Add("Text", this.result, "MaxVoltage", false, DataSourceUpdateMode.OnPropertyChanged);


            radioButtonHeartStrong.DataBindings.Add("Checked", this.result, "HeartFunctionStrong", false, DataSourceUpdateMode.OnPropertyChanged);
            radioButtonHeartCommon.DataBindings.Add("Checked", this.result, "HeartFunctionCommon", false, DataSourceUpdateMode.OnPropertyChanged);
            radioButtonHeartWeak.DataBindings.Add("Checked", this.result, "HeartFunctionWeak", false, DataSourceUpdateMode.OnPropertyChanged);
            radioButtonNearFailure.DataBindings.Add("Checked", this.result, "HeartFunctionNearFailur", false, DataSourceUpdateMode.OnPropertyChanged);


            this.textBoxHeartFunctional.DataBindings.Add("Text", this.result, "HeartFunctionDescription", false, DataSourceUpdateMode.OnPropertyChanged);
            this.dataGridView1.DataSource = this.result.items;

            this.textBoxRestHr.DataBindings.Add("Text", this.result, "RestHr", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMET.DataBindings.Add("Text", this.result, "MaxMets", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMinBP.DataBindings.Add("Text", this.result, "MinBP", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMaxBP.DataBindings.Add("Text", this.result, "MaxBP", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxMaxO2.DataBindings.Add("Text", this.result, "MaxO2Consume", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxFAI.DataBindings.Add("Text", this.result, "FAT", false, DataSourceUpdateMode.OnPropertyChanged);
            this.textBoxDuke.DataBindings.Add("Text", this.result, "DukeRate", false, DataSourceUpdateMode.OnPropertyChanged);

            // this.textBoxAnnConclusion.DataBindings.Add("Text", this.result, "AnnConclusion", false, DataSourceUpdateMode.OnPropertyChanged);

            radioButtonStN.DataBindings.Add("Checked", this.result, "StNagetive", false, DataSourceUpdateMode.OnPropertyChanged);
            radioButtonStP.DataBindings.Add("Checked", this.result, "StPositive", false, DataSourceUpdateMode.OnPropertyChanged);
            radioButtonStSemiP.DataBindings.Add("Checked", this.result, "StSemiPositive", false, DataSourceUpdateMode.OnPropertyChanged);

            ECG_TYPE type = Util.Instance.GetFileType(Program.mainForm.CurrentXmlFileName);
            if (type == ECG_TYPE.REST)
            {
                ExportExcelItemRest exportExcelItemRest = (ExportExcelItemRest)this.exportExcelItem;
                if (exportExcelItemRest != null)
                {
                    this.result.name = exportExcelItemRest.Name;
                }

                var ECGReader = new UnknownECGReader();
                IECGFormat format = ECGReader.Read(Program.mainForm.CurrentXmlFileName);
                GlobalMeasurements gms;
                int ventRate = 0;
                if ((format.GlobalMeasurements != null)
                    && (format.GlobalMeasurements.getGlobalMeasurements(out gms) == 0)
                    && (gms.measurment != null)
                    && (gms.measurment.Length > 0)
                    && (gms.measurment[0] != null))
                {
                    ventRate = (gms.VentRate == GlobalMeasurement.NoValue) ? 0 : (int)gms.VentRate;
                }


                this.label16.Visible = false;
                this.textBoxTargetHr.Visible = false;
                this.panelRestForFirstPage.Visible = true;
                this.panelForPageOneInput.Visible = false;
                this.panelRestForFirstPage.Location = this.panelForPageOneInput.Location;
                this.buttonNextStep.Visible = false;

                this.result.RestHr = ventRate.ToString();

                this.textBoxRestHrForRest.DataBindings.Add("Text", this.result, "RestHr", false, DataSourceUpdateMode.OnPropertyChanged);
                this.textBoxRestQrsTime.DataBindings.Add("Text", this.result, "QrsDuration", false, DataSourceUpdateMode.OnPropertyChanged);
                this.textBoxRestMaxPower.DataBindings.Add("Text", this.result, "maxOutputPower", false, DataSourceUpdateMode.OnPropertyChanged);
                this.textBoxRestPeakAve.DataBindings.Add("Text", this.result, "restAverageOf12Leads", false, DataSourceUpdateMode.OnPropertyChanged);
                this.textBoxRestLimberAve.DataBindings.Add("Text", this.result, "restAverageOfLimb", false, DataSourceUpdateMode.OnPropertyChanged);
                this.textBoxRestPeakDiff.DataBindings.Add("Text", this.result, "restDifferOf12Leads", false, DataSourceUpdateMode.OnPropertyChanged);
                this.textBoxRestChestAve.DataBindings.Add("Text", this.result, "restAverageOfChest", false, DataSourceUpdateMode.OnPropertyChanged);
            }
            else if (type == ECG_TYPE.STRESS)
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

                this.buttonPreStep.Visible = false;
                this.buttonNextStep.Visible = true;

                this.labelPercentageOfBlock.Visible = true;
                this.progressBar1.Visible = true;
                //this.AnnCorrectBtn.Visible = true;
                this.labelAiResult.Visible = true;
                this.textBoxDiagnosis.Visible = true;
                this.printResult.Visible = false;

                this.panelRestForFirstPage.Visible = false;
                this.panelForPageOneInput.Visible = true;

                this.label16.Visible = true;
                this.textBoxTargetHr.Visible = true;
                this.buttonNextStep.Visible = true;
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

        private void printHyperQTrends_Click(object sender, EventArgs e)
        {
            Util.Instance.createStressAnalysisThread().Start();
        }

        private HashSet<LeadName> correctedPositiveLeadNames ;
        private HashSet<LeadName> correctedBorderLineLeadNames ;
        private HashSet<LeadName> correctedWaveLeadNames;

        private void nextBtn_Click(object sender, EventArgs e)
        {
            correctedPositiveLeadNames = getCorrectedLeadNames("阳性导联");
            correctedBorderLineLeadNames = getCorrectedLeadNames("临界导联");
            correctedWaveLeadNames = getCorrectedLeadNames("波形");

            this.result.CorrectedPositiveLeadNames = Util.Instance.SetToString(correctedPositiveLeadNames);
            this.result.CorrectedBorderLineLeadNames = Util.Instance.SetToString(correctedBorderLineLeadNames);
            this.result.SpecialWvLeadName = Util.Instance.SetToString(correctedWaveLeadNames);

            HashSet<LeadName> borderAndPositiveLeadNames = new HashSet<LeadName>();
            borderAndPositiveLeadNames.UnionWith(correctedPositiveLeadNames);
            borderAndPositiveLeadNames.UnionWith(correctedBorderLineLeadNames);
            this.result.PositiveLeadName = Util.Instance.SetToString(borderAndPositiveLeadNames);


            this.result.RelatedVessleRCA = false;
            this.result.RelatedVessleLCx = false;
            this.result.RelatedVessleDJZ = false;
            this.result.RelatedVessleLAD = false;
            // this.result.RelatedVessleZZG = false;
            this.result.NarrowOther = true;

            generateNarrowContent();
            generateMiContent();
            generateFunctionalContent();
            


            this.panelFirstPageMain.Visible = false;
            this.panelSecondPage.Visible = true;
            this.buttonNextStep.Visible = false;
            this.buttonPreStep.Visible = true;

            this.printResult.Visible = true;
            this.buttonReset.Visible = true;
        }

        private string formatFloatWith2Decimal(float f) { return String.Format("{0:0.00}", f); }

        private void generateFunctionalContent()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            this.result.InitAverageVoltage = formatFloatWith2Decimal(getInitVoltage());
            this.result.InitAverageVoltageOnlimb = formatFloatWith2Decimal(getLimbInitVoltage());
            this.result.InitAverageVoltageOnChest = formatFloatWith2Decimal(getChestInitVoltage());
            this.result.QrsDuration = exportExcelItem.QrsDuration;
            this.result.MaxVoltage = exportExcelItem.MaxPower;
            float maxVoltage = float.Parse(exportExcelItem.MaxPower);
            int qrsDuration = int.Parse(exportExcelItem.QrsDuration);
            
            int voltageRangeMin = 6;
            int voltageRangeMax = 8;
            if (exportExcelItem.Gender == "女")
            {
                voltageRangeMin = 6;
                voltageRangeMax = 8;
            }
            else
            {
                voltageRangeMin = 8;
                voltageRangeMax = 10;
            }
            this.result.heartFunction = 0;
            if (qrsDuration < 120)
            {
                if (maxVoltage > voltageRangeMax)
                {
                    this.result.heartFunction = 3;
                }
                if (maxVoltage > voltageRangeMin && maxVoltage <= voltageRangeMax)
                {
                    this.result.heartFunction = 2;
                }
                if (maxVoltage < voltageRangeMin)
                {
                    this.result.heartFunction = 0;
                }
            }
            else
            {
                if (maxVoltage > voltageRangeMax)
                {
                    this.result.heartFunction = 2;
                }
                if (maxVoltage > voltageRangeMin && maxVoltage <= voltageRangeMax)
                {
                    this.result.heartFunction = 1;
                }
                if (maxVoltage < voltageRangeMin)
                {
                    this.result.heartFunction = 0;
                }
            }
        }

        private float getInitVoltage() {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            List<float> initialVoltages = new List<float>
            {
                string2Float(exportExcelItem.IInitialVoltage),
                string2Float(exportExcelItem.IiInitialVoltage),
                string2Float(exportExcelItem.IiiInitialVoltage),
                string2Float(exportExcelItem.AvfInitialVoltage),
                string2Float(exportExcelItem.AvrInitialVoltage),
                string2Float(exportExcelItem.AvlInitialVoltage),
                string2Float(exportExcelItem.V1InitialVoltage),
                string2Float(exportExcelItem.V2InitialVoltage),
                string2Float(exportExcelItem.V3InitialVoltage),
                string2Float(exportExcelItem.V4InitialVoltage),
                string2Float(exportExcelItem.V5InitialVoltage),
                string2Float(exportExcelItem.V6InitialVoltage)
            };
            return initialVoltages.Sum() / (initialVoltages.Count - getZeroCountInList(initialVoltages));
        }

        private float getLimbInitVoltage()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            List<float> initialVoltages = new List<float>
            {
                string2Float(exportExcelItem.IInitialVoltage),
                string2Float(exportExcelItem.IiInitialVoltage),
                string2Float(exportExcelItem.IiiInitialVoltage),
                string2Float(exportExcelItem.AvfInitialVoltage),
                string2Float(exportExcelItem.AvrInitialVoltage),
                string2Float(exportExcelItem.AvlInitialVoltage)
            };
            return initialVoltages.Sum() / (initialVoltages.Count - getZeroCountInList(initialVoltages));
        }

        private float getChestInitVoltage()
        {
            ExportExcelItem exportExcelItem = (ExportExcelItem)this.exportExcelItem;
            List<float> initialVoltages = new List<float>
            {
                string2Float(exportExcelItem.V1InitialVoltage),
                string2Float(exportExcelItem.V2InitialVoltage),
                string2Float(exportExcelItem.V3InitialVoltage),
                string2Float(exportExcelItem.V4InitialVoltage),
                string2Float(exportExcelItem.V5InitialVoltage),
                string2Float(exportExcelItem.V6InitialVoltage)
            };
            return initialVoltages.Sum() / (initialVoltages.Count - getZeroCountInList(initialVoltages));
        }

        private int getZeroCountInList(List<float> f)
        {
            int count = 0;
            foreach (float item in f)
            {
                if (item == 0)
                {
                    count++;
                }
            }
            return count;
        }
        private float string2Float(string str)
        {
            try
            {
                return float.Parse(str);
            }
            catch (Exception e)
            {
                return 0;
            }
        }


        private void generateMiContent()
        {
            HashSet<LeadName> borderAndPositiveLeadNames = new HashSet<LeadName>();
            borderAndPositiveLeadNames.UnionWith(correctedPositiveLeadNames);
            borderAndPositiveLeadNames.UnionWith(correctedBorderLineLeadNames); 
            this.result.PositiveLeadName = Util.Instance.SetToString(borderAndPositiveLeadNames);
            int positiveCount = borderAndPositiveLeadNames.Count;
            DescriptionCode.MiRiskDescDic.TryGetValue(positiveCount, out int riskDesc);

            Int32 x = riskDesc;
            this.result.MiDegree = x;

            //this.result.MiReasonMicor = false;
            //this.result.MiReasonNarrow = false;
            //this.result.MiReasonOther = false;

            this.result.HeartButtom = false;
            this.result.HeartFlank = false;
            this.result.HeartFrontSeparator = false;
            this.result.HeartFront = false;
            this.result.HeartBack = false;

            //if (!this.result.IsCvNarrow && positiveCount > 0)
            //{
               //  this.result.MiReasonMicor = true;
            //}



            if (positiveCount>= DescriptionCode.MiRiskLimit)
            {
                this.result.HeartButtom = true;
                this.result.HeartFlank = true;
                this.result.HeartFrontSeparator = true;
                this.result.HeartFront = true;
                this.result.HeartBack = true;
            }

            if (correctedPositiveLeadNames.Contains(LeadName.aVR))
            {
                this.result.HeartButtom = true;
            }

            HashSet<string> positions = new HashSet<string>(10);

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
                    positions.Add(entry.Value);
                }
            }

            if(!isFrontIncluded)
            {
                foreach (KeyValuePair<HashSet<LeadName>, string> entry in DescriptionCode.MiPositionDescDicFront)
                {
                    HashSet<LeadName> leadNameKeys = entry.Key;
                    if (getIntersectCount(leadNameKeys, correctedPositiveLeadNames) >= DescriptionCode.MiRiskDescCountLimit)
                    {
                        positions.Add(entry.Value);
                    }
                }
            }

            foreach(string entry in positions)
            {
                if (entry.Equals("HeartButtom"))
                {
                    this.result.HeartButtom = true;
                }
                if (entry.Equals("HeartFlank"))
                {
                    this.result.HeartFlank = true;
                }
                if (entry.Equals("HeartFrontSeparator"))
                {
                    this.result.HeartFrontSeparator = true;
                }
                if (entry.Equals("HeartFront"))
                {
                    this.result.HeartFront = true;
                }
                if (entry.Equals("HeartBack"))
                {
                    this.result.HeartBack = true;
                }
            }

        }

        private string convertLeadNamesToString(HashSet<LeadName> leadNames)
        {
            string result = "";
            foreach (LeadName leadName in leadNames)
            {
                result += leadName.ToString() + ",";
            }
            
            return result.TrimEnd(',');
        }

        private void generateNarrowContent()
        {

            this.result.SpecialWvLeadName = convertLeadNamesToString(correctedWaveLeadNames);
            this.result.IsCvNarrow = correctedWaveLeadNames.Count > 0;
            this.result.MiReasonNarrow = this.result.IsCvNarrow;
            this.result.MiReasonMicor = !this.result.IsCvNarrow;
            if (!this.result.IsCvNarrow)
            {
                return;
            }

            List <Double> relativeDecreases = getRelativeDecreaseOfPositiveLead(out LeadName maxRelLeadName);

            this.result.MaxDecrease = relativeDecreases.Max().ToString() + "%";
            this.result.MaxRelLeadName = maxRelLeadName.ToString();


            HashSet<string> vessles = new HashSet<string>();
            foreach (KeyValuePair<HashSet<LeadName>, string> entry in DescriptionCode.NarrowVessleDic)
            {
                HashSet<LeadName> leadNameKeys = entry.Key;
                if (getIntersectCount(leadNameKeys, correctedWaveLeadNames) >= DescriptionCode.NarrowDescCountLimit)
                {
                    String[] vessleName = entry.Value.Split(',');
                    // set check box checked by vessle name
                    foreach (string vessle in vessleName)
                    {
                        vessles.Add(vessle);
                        if (vessle.Contains("RCA"))
                        {
                            this.result.RelatedVessleRCA = true;
                        }
                        if (vessle.Contains("LCx"))
                        {
                            this.result.RelatedVessleLCx = true;
                        }
                        if (vessle.Contains("DJZ"))
                        {
                            this.result.RelatedVessleDJZ = true;
                        }
                        if (vessle.Contains("LAD"))
                        {
                            this.result.RelatedVessleLAD = true;
                        }
                    }

                    // this.textBoxCoronaryStenosis.Text += "根据振幅下降值为"+ relativeDecreases.Max() + entry.Value + narrowDesc;
                }
            }
            setNarrowPercentByRelativeDecrease(relativeDecreases);

            /*
            if (!hasNarrowDesc && getIntersectCount(DescriptionCode.NarrowDescDicSingle.Keys.First(), correctedWaveLeadNames) >= DescriptionCode.NarrowDescCountSingleLimit)
            {
                this.textBoxCoronaryStenosis.Text += "存在U型波、L型波、小V波."+DescriptionCode.NarrowDescDicSingle.Values.First() + ",";
                hasNarrowDesc = true;
                relativeDecreases = getRelativeDecreaseOfPositiveLead(correctedWaveLeadNames);
                int keyIndex = roundDoubleToInt(relativeDecreases.Max() / 10.0d);
                DescriptionCode.NarrowPercentageDic.TryGetValue(keyIndex, out string narrowDesc);
                if(narrowDesc == null || narrowDesc.Length == 0)
                {
                    this.textBoxCoronaryStenosis.Text += "根据振幅下降值为" + relativeDecreases.Max() + "。暂不考虑冠脉狭窄可能。";
                } else
                {
                    this.textBoxCoronaryStenosis.Text += "根据振幅下降值为" + relativeDecreases.Max() + "。考虑冠脉狭窄存在" + narrowDesc;
                }
            }*/
        }

        private int setNarrowPercentByRelativeDecrease(List<double> relativeDecreases)
        {
            try
            {
                double maxRelativeDecrease = relativeDecreases.Max()/100d;
                if (maxRelativeDecrease < 0.5d)
                {
                    this.result.narrowPercent = 1;
                }
                else if (maxRelativeDecrease >= 0.5d && maxRelativeDecrease < 0.65d)
                {
                    this.result.narrowPercent = 2;
                }
                else if (maxRelativeDecrease >= 0.66d)
                {
                    this.result.narrowPercent = 3;
                }
                else
                {
                    this.result.narrowPercent = 0;
                }
                return 0;
            }
            catch (Exception e)
            {
                return 0;
            }
        }

        private int roundDoubleToInt(Double d)
        {
            if (d > 6.6d)
            {
                return 7;
            }
            return (int)(d);
        }

        private List<Double> getRelativeDecreaseOfPositiveLead(out LeadName maxDecreadLeadName)
        {
            List<Double> values = new List<Double>();
            maxDecreadLeadName = LeadName.I;

            Double maxValue = Double.MinValue;

            foreach (var leadName in Enums.GetMembers<LeadName>())
            {
                string value = getResultItemValueByNameAndLeadName("相对下降(%)", leadName.Value);
                // parse vaule to double
                Double temp = Double.Parse(value);

                values.Add(temp);
                if (temp >= maxValue)
                {
                    maxValue = temp;
                    maxDecreadLeadName = leadName.Value;
                }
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

        private void preStepButton_Click(object sender, EventArgs e)
        {
            string latestFile = Program.mainForm.CurrentXmlFileName; 
            ECG_TYPE type = Util.Instance.GetFileType(latestFile);
            if (type == ECG_TYPE.REST)
            {
                this.labelMaxHr.Text = "心率：";
                this.labelExerciseTime.Text = "平均电压：";
                this.buttonPreStep.Visible = false;
                this.buttonNextStep.Visible = false;

                this.labelPercentageOfBlock.Visible = false;
                this.progressBar1.Visible = false;
                //this.AnnCorrectBtn.Visible = false;
                this.labelAiResult.Visible = false;
                this.textBoxDiagnosis.Visible = false;
            }
            else
            {
                this.buttonPreStep.Visible = true;
                this.buttonNextStep.Visible = true;

                this.labelPercentageOfBlock.Visible = true;
                this.progressBar1.Visible = true;
                //this.AnnCorrectBtn.Visible = true;
                this.labelAiResult.Visible = true;
                this.textBoxDiagnosis.Visible = true;

                this.panelFirstPageMain.Visible = true;
                this.panelSecondPage.Visible = false;
                this.buttonNextStep.Visible = true;
                this.buttonPreStep.Visible = false;
                this.printResult.Visible = false;
                this.buttonReset.Visible = false;
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            saveToJasonFile();
        }

        private void saveToJasonFile()
        {
            this.result.ManualSaved = true;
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
        static private List<string> AllWaveType = new List<string>() { "U", "L", "V", "其他", "" };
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
            if (e.ColumnIndex <= 0)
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
                ECG_TYPE type = Util.Instance.GetFileType(Program.mainForm.CurrentXmlFileName);

                List<string> waveType = type == ECG_TYPE.STRESS ? AllWaveType : AllWaveTypeRest;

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

        private static int Table_Data_Begin_Line_Num = 11;
        private void WriteResult2ExcelAndPrint(string targetExcelFileName)
        {

            String path = this.cfg.AppSettings.Settings["FilePath"].Value;

            // try to delte the file if it exists
            try
            {
                if (File.Exists(targetExcelFileName))
                {
                    File.Delete(targetExcelFileName);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("程序异常，请检查excel文件是否打开。异常原因：" + e.Message);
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
                    sheet0["A1"].Text = sheet0["A1"].Text + result.name;
                    sheet0["D1"].Text = sheet0["D1"].Text + result.Gender;
                    sheet0["J1"].Text = sheet0["J1"].Text + result.Age;

                    this.result.MedicineIn48H = this.result.MedicineIn48H == null ? "" : this.result.MedicineIn48H;
                    sheet0["A2"].Text = string.Format(sheet0["A2"].Text, this.result.MedicineIn48H.Trim().Length == 0 ? "无" : this.result.MedicineIn48H.Trim());  // Text contains {0}

                    sheet0["D5"].Text = (220-int.Parse(result.Age))+""; 
                    sheet0["J5"].Text = string.Format("{0}",(int)((220 - int.Parse(result.Age)) * 0.85));
                    
                    sheet0["D6"].Text = this.result.MaxHr; 
                    sheet0["J6"].Text = this.result.MaxHrPercentage;
                    sheet0["D7"].Text = this.result.RestHr;
                    sheet0["D8"].Text = this.result.execiseTime;
                    sheet0["D9"].Text = this.result.QrsDuration;

                    for (int i = 0; i <= (((short)LeadName.V6)); i++)
                    {
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 0)].Text = getResultItemValueByNameAndLeadName("阳性导联", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 1)].Text = getResultItemValueByNameAndLeadName("临界导联", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 2)].Text = getResultItemValueByNameAndLeadName("波形", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 3)].Text = getResultItemValueByNameAndLeadName("相对下降(%)", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 4)].Text = getResultItemValueByNameAndLeadName("绝对下降(uV)", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 5)].Text = getResultItemValueByNameAndLeadName("最高电压值", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 6)].Text = getResultItemValueByNameAndLeadName("初始电压", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (Table_Data_Begin_Line_Num + 7)].Text = getResultItemValueByNameAndLeadName("噪声导联", LeadName.I + i);
                    }
                    string conclution = this.result.conclution == null ? "" : this.result.conclution;
                    sheet0["A19"].Text = string.Format(sheet0["A19"].Text, conclution.Trim().Length == 0 ? "" : conclution.Trim());  // Text contains {0}

                    sheet0["A23"].Text = string.Format(sheet0["A23"].Text, this.textBoxExerciseHeartConclution.Text);
                    // sheet0["A23"].Text = string.Format(sheet0["A23"].Text, this.result.ExerciseHeartConclution == null ? "" : this.result.ExerciseHeartConclution);
                    sheet0["A26"].Text = string.Format(sheet0["A26"].Text, this.textBoxMyocardialIschemiaLeveal.Text);
                    float PercentageToFload(string percentag)
                    {
                        percentag = percentag.TrimEnd('%');
                        return float.Parse(percentag);
                    }
                    float hrPercentag = PercentageToFload(this.result.MaxHrPercentage);
                    if (hrPercentag>=85)
                    {
                        sheet0["A27"].RowHeight = 0;
                    }
                    sheet0["A29"].Text = string.Format(sheet0["A29"].Text, this.textBoxCoronaryStenosis.Text);
                    sheet0["A32"].Text = string.Format(sheet0["A32"].Text, this.textBoxHeartFunctional.Text);
                    sheet0.PageSetup.Orientation = PageOrientationType.Portrait;
                    sheet0.PageSetup.IsFitToPage = true;
                    workbook.SaveToFile(targetExcelFileName);
                    workbook.PrintDocument.PrintController = new StandardPrintController();
                    workbook.PrintDocument.Print();
                }
                catch (Exception e)
                {
                    MessageBox.Show("程序异常。原因：" + e.Message);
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
                MessageBox.Show("程序异常，原因：" + e.Message);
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
                    sheet0["D3"].Text = this.result.RestHr;
                    sheet0["D4"].Text = this.result.QrsDuration;
                    sheet0["D5"].Text = this.result.maxOutputPower;
                    sheet0["D6"].Text = this.result.restAverageOf12Leads;
                    sheet0["D7"].Text = this.result.restAverageOfLimb;
                    sheet0["D8"].Text = this.result.restAverageOfChest;
                    sheet0["D9"].Text = this.result.restDifferOf12Leads;

                    for (int i = 0; i <= (((short)LeadName.V6)); i++)
                    {
                        // sheet0[increaseChar('D', i) + (10)].Text = getResultItemValueByNameAndLeadName("阳性导联", LeadName.I + i);
                        // sheet0[increaseChar('D', i) + (11)].Text = getResultItemValueByNameAndLeadName("临界导联", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (10)].Text = getResultItemValueByNameAndLeadName("高频形态指数(HFMI)", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (11)].Text = getResultItemValueByNameAndLeadName("各导联峰值电压", LeadName.I + i);
                        // sheet0[increaseChar('D', i) + (12)].Text = getResultItemValueByNameAndLeadName("波形", LeadName.I + i);
                        sheet0[increaseChar('D', i) + (12)].Text = getResultItemValueByNameAndLeadName("噪声导联", LeadName.I + i);
                    }

                    sheet0["A16"].Text = this.result.conclution == null ? "" : this.result.conclution;

                    sheet0.PageSetup.Orientation = PageOrientationType.Landscape;
                    sheet0.PageSetup.IsFitToPage = true;

                    workbook.SaveToFile(fullFilePath);
                    workbook.PrintDocument.Print();
                }
                catch (Exception e)
                {
                    MessageBox.Show("程序异常，原因：" + e.Message);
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

        private void buttonPrint_Click( object sender, EventArgs e )
        {
            string currentFile = Program.mainForm.CurrentXmlFileName;
            if (currentFile == null)
            {
                return;
            }
            ECG_TYPE type = Util.Instance.GetFileType(currentFile);

            if (this.needHyperTrends.Checked)
            {
                bool needPrint = true;
                if (type == ECG_TYPE.STRESS)
                {
                    saveToJasonFile();
                    Thread t = Util.Instance.createStressAnalysisThread(currentFile, needPrint);
                    t.Start();
                    t.Join(); // i know it is stupid.
                    string targetExcelFileName = this.jsonFileName.Replace(".json", ".xlsx");
                    WriteResult2ExcelAndPrint(targetExcelFileName);
                }
                else
                {
                    Thread t = Util.Instance.createRestAnalysisThread(currentFile,needPrint);
                    t.Start();
                    t.Join(); // i know it is stupid.
                    string targetExcelFileName = this.jsonFileName.Replace(".json", ".xlsx");
                    WriteResult2ExcelAndPrintRest(targetExcelFileName);
                }
            }
        }

        private void AcdResultForm_FormClosing(object sender, FormClosingEventArgs e)
        {
        
        }
        
        private void annCorect_Click(object sender, EventArgs e)
        {
            string latestFile = Util.Instance.getLatestEcgFile(ECG_TYPE.ALL);
            string bspFilname = Util.Instance.ChangeInputFilenameSuffix(latestFile, "_bsp");
            string jsonFileName = Util.Instance.ChangeInputFilenameSuffix(latestFile, "_mi.json");
            startMiThread(Util.Instance.MiAnnExeFile, bspFilname, jsonFileName);
        }

        private void startMiThread(string exePath, string bspFilname, string jsonFileName)
        {
            new Thread(() =>
            {
                try
                {
                    startMiAnalysis(exePath, bspFilname, jsonFileName);
                    this.result.AnnConclusion = File.ReadAllText(jsonFileName);
                    //this.textBoxAnnConclusion.Text = this.result.AnnConclusion;
                }catch(Exception e )
                {
                    //this.textBoxAnnConclusion.Text = "服务暂不可用：" + e.Message;
                }

            }).Start();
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
            return string.Format(" -i \"{0}\" -o \"{1}\"", input, output);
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

        }

        private void AcdResultForm_VisibleChanged(object sender, EventArgs e)
        {
        }

        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            this.textBoxExerciseHeartConclution.Text = "阴性。压低1uV。";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            this.textBoxCoronaryStenosis.Text = "考虑右冠状动脉狭窄可能。";
        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            this.textBoxMyocardialIschemiaLeveal.Text = "考虑缺血范围累及心肌广泛前壁,左前降支供血区域";
        }

        private void checkBox18_CheckedChanged(object sender, EventArgs e)
        {
            this.textBoxHeartFunctional.Text = "考虑心肌下壁存在微循环障碍可能,程度轻微";
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        private void AnnCorrectBtn_Click(object sender, EventArgs e)
        {
            annCorect_Click( sender, e);
        }

        private void AllRadioButtonNarrow_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked)
            {
                return;
            }
            this.result.NarrowLess50 = false;
            this.result.Narrow25to75 = false;
            this.result.NarrowBig75 = false;
            this.result.NarrowOther = false;
            switch (((RadioButton)sender).Name)
            {
                case "radioButtonNarrowLess25":
                    this.result.NarrowLess50 = true;
                    break;
                case "radioButtonNarrow25to75":
                    this.result.Narrow25to75 = true;
                    break;
                case "radioButtonNarrowBig75":
                    this.result.NarrowBig75 = true;
                    break;
                case "radioButtonNarrowOther":
                    this.result.NarrowOther = true ;
                    break;
            }
        }

        private void AllRadioButtonMI_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void radioButtonHeartFunction_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void radioButtonIsNarrow_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            correctedPositiveLeadNames = getCorrectedLeadNames("阳性导联");
            correctedBorderLineLeadNames = getCorrectedLeadNames("临界导联");
            correctedWaveLeadNames = getCorrectedLeadNames("波形");

            this.result.CorrectedPositiveLeadNames = Util.Instance.SetToString(correctedPositiveLeadNames);
            this.result.CorrectedBorderLineLeadNames = Util.Instance.SetToString(correctedBorderLineLeadNames);


            
            generateNarrowContent();
            generateMiContent();
            generateFunctionalContent();
            // refreshAllControls();
        }

        private void refreshAllControls()
        {
            //刷新所有控件
            foreach (Control control in this.Controls)
            {
                this.Invoke(new Action(() =>
                {
                    control.Refresh();
                }));
            }
        }

        private void textBoxExerciseHeartConclution_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonStSemiP_CheckedChanged(object sender, EventArgs e)
        {
            this.result.stStatue = 2;
        }

        private void radioButtonStN_CheckedChanged(object sender, EventArgs e)
        {
            this.result.stStatue = 0; 
        }

        private void radioButtonStP_CheckedChanged(object sender, EventArgs e)
        {
            this.result.stStatue = 1;
        }
    }
}
