using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintPlugin
{
    public class StressPatientDataback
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
