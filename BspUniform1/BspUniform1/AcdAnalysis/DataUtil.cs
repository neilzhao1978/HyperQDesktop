using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.AcdAnalysis
{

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
        // NEW field for ST radio group
        public string STFlag { get; set; }
        public string FinalAnalysisConclusion { get; set; }
        public float MinInitVoltage { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public float BMI { get; set; }

    }

    public class DataItem
    {
        private string name;
        private string iValue;
        private string iiValue;
        private string iiiValue;
        private string avrValue;
        private string avlValue;
        private string avfValue;
        private string v1Value;
        private string v2Value;
        private string v3Value;
        private string v4Value;
        private string v5Value;
        private string v6Value;

        public DataItem(string name, string iValue, string iiValue, string iiiValue,
            string avrValue, string avlValue, string avfValue,
            string v1Value, string v2Value, string v3Value,
            string v4Value, string v5Value, string v6Value)
        {
            this.name = name;
            this.iValue = iValue;
            this.iiValue = iiValue;
            this.iiiValue = iiiValue;
            this.avrValue = avrValue;
            this.avlValue = avlValue;
            this.avfValue = avfValue;
            this.v1Value = v1Value;
            this.v2Value = v2Value;
            this.v3Value = v3Value;
            this.v4Value = v4Value;
            this.v5Value = v5Value;
            this.v6Value = v6Value;
        }

        public DataItem(string name)
        {
            this.name = name;
            this.iValue = string.Empty;
            this.iiValue = string.Empty;
            this.iiiValue = string.Empty;
            this.avrValue = string.Empty;
            this.avlValue = string.Empty;
            this.avfValue = string.Empty;
            this.v1Value = string.Empty;
            this.v2Value = string.Empty;
            this.v3Value = string.Empty;
            this.v4Value = string.Empty;
            this.v5Value = string.Empty;
            this.v6Value = string.Empty;
        }

        public DataItem() {
            this.name = string.Empty;
            this.iValue = string.Empty;
            this.iiValue = string.Empty;
            this.iiiValue = string.Empty;
            this.avrValue = string.Empty;
            this.avlValue = string.Empty;
            this.avfValue = string.Empty;
            this.v1Value = string.Empty;
            this.v2Value = string.Empty;
            this.v3Value = string.Empty;
            this.v4Value = string.Empty;
            this.v5Value = string.Empty;
            this.v6Value = string.Empty;
        }

        public string Name { get => name; set => name = value; }
        public string IValue { get => iValue; set => iValue = value; }
        public string IiValue { get => iiValue; set => iiValue = value; }
        public string IiiValue { get => iiiValue; set => iiiValue = value; }
        public string AvrValue { get => avrValue; set => avrValue = value; }
        public string AvlValue { get => avlValue; set => avlValue = value; }
        public string AvfValue { get => avfValue; set => avfValue = value; }
        public string V1Value { get => v1Value; set => v1Value = value; }
        public string V2Value { get => v2Value; set => v2Value = value; }
        public string V3Value { get => v3Value; set => v3Value = value; }
        public string V4Value { get => v4Value; set => v4Value = value; }
        public string V5Value { get => v5Value; set => v5Value = value; }
        public string V6Value { get => v6Value; set => v6Value = value; }
    }

}
