using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
        private ExportExcelItem exportExcelItem;
        private string jsonFileName;
        private AcdResult result;
        private Timer timer;
        private bool hyperQWindowsShown = false;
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
            this.textBox1.Text = this.exportExcelItem.Name;
            this.textBox2.Text = this.result.diagnosis;
            List<string> percentages = searchPercentagesInDiagnosisWithRegex(textBox2.Text);
            int maxPercentage = getMaxPercentageInStringList(percentages);
            setProgressBarForecolorBasedOnPercentage(maxPercentage);
            this.progressBar1.Value = maxPercentage;
            createTimer();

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
                if (!processExists()) {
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
    }
}
