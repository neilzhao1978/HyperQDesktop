using NPOI.Util;
using System;
using System.Collections.Generic;
using System.Text;

namespace BspUniform1
{
    // Create an Interface for the exportExcelItem class
    public interface IExportExcelItem
    {
        ECG_TYPE getEcgType();
    }

    public class ExportExcelItem : IExportExcelItem
    {
        private string name;
        private string startTime;
        private string gender;
        private string age;
        private string height;
        private string weight;
        private string maxHeartRate;
        private string maxHeartRatePercentage;
        private string qrsDuration;
        private string maxPower;
        private string postpeakRecoveryHeartRate;

        private string averageRestHeartRate;
        private string numberOfPositives;
        private string positiveLeads;
        private string borderLeads;
        private string noiseLeads;
        private string hyperQConclusions;

        private string iRelativeDeclineValue;
        private string iAbsoluteDeclineValue;
        private string iInitialVoltage;
        private string iMaxVoltage;
        private string iMaxVoltageTime;
        private string iMinimumVoltage;
        private string iMinimumVoltageTime;
        private string iAverageVoltage;

        private string iiRelativeDeclineValue;
        private string iiAbsoluteDeclineValue;
        private string iiInitialVoltage;
        private string iiMaxVoltage;
        private string iiMaxVoltageTime;
        private string iiMinimumVoltage;
        private string iiMinimumVoltageTime;
        private string iiAverageVoltage;

        private string iiiRelativeDeclineValue;
        private string iiiAbsoluteDeclineValue;
        private string iiiInitialVoltage;
        private string iiiMaxVoltage;
        private string iiiMaxVoltageTime;
        private string iiiMinimumVoltage;
        private string iiiMinimumVoltageTime;
        private string iiiAverageVoltage;

        private string avlRelativeDeclineValue;
        private string avlAbsoluteDeclineValue;
        private string avlInitialVoltage;
        private string avlMaxVoltage;
        private string avlMaxVoltageTime;
        private string avlMinimumVoltage;
        private string avlMinimumVoltageTime;
        private string avlAverageVoltage;

        private string avrRelativeDeclineValue;
        private string avrAbsoluteDeclineValue;
        private string avrInitialVoltage;
        private string avrMaxVoltage;
        private string avrMaxVoltageTime;
        private string avrMinimumVoltage;
        private string avrMinimumVoltageTime;
        private string avrAverageVoltage;

        private string avfRelativeDeclineValue;
        private string avfAbsoluteDeclineValue;
        private string avfInitialVoltage;
        private string avfMaxVoltage;
        private string avfMaxVoltageTime;
        private string avfMinimumVoltage;
        private string avfMinimumVoltageTime;
        private string avfAverageVoltage;

        private string v1RelativeDeclineValue;
        private string v1AbsoluteDeclineValue;
        private string v1InitialVoltage;
        private string v1MaxVoltage;
        private string v1MaxVoltageTime;
        private string v1MinimumVoltage;
        private string v1MinimumVoltageTime;
        private string v1AverageVoltage;

        private string v2RelativeDeclineValue;
        private string v2AbsoluteDeclineValue;
        private string v2InitialVoltage;
        private string v2MaxVoltage;
        private string v2MaxVoltageTime;
        private string v2MinimumVoltage;
        private string v2MinimumVoltageTime;
        private string v2AverageVoltage;

        private string v3RelativeDeclineValue;
        private string v3AbsoluteDeclineValue;
        private string v3InitialVoltage;
        private string v3MaxVoltage;
        private string v3MaxVoltageTime;
        private string v3MinimumVoltage;
        private string v3MinimumVoltageTime;
        private string v3AverageVoltage;

        private string v4RelativeDeclineValue;
        private string v4AbsoluteDeclineValue;
        private string v4InitialVoltage;
        private string v4MaxVoltage;
        private string v4MaxVoltageTime;
        private string v4MinimumVoltage;
        private string v4MinimumVoltageTime;
        private string v4AverageVoltage;

        private string v5RelativeDeclineValue;
        private string v5AbsoluteDeclineValue;
        private string v5InitialVoltage;
        private string v5MaxVoltage;
        private string v5MaxVoltageTime;
        private string v5MinimumVoltage;
        private string v5MinimumVoltageTime;
        private string v5AverageVoltage;

        private string v6RelativeDeclineValue;
        private string v6AbsoluteDeclineValue;
        private string v6InitialVoltage;
        private string v6MaxVoltage;
        private string v6MaxVoltageTime;
        private string v6MinimumVoltage;
        private string v6MinimumVoltageTime;
        private string v6AverageVoltage;

        public List<float> curveI;
        public List<float> curveII;
        public List<float> curveIII;
        public List<float> curveAVL;
        public List<float> curveAVR;
        public List<float> curveAVF;
        public List<float> curveV1;
        public List<float> curveV2;
        public List<float> curveV3;
        public List<float> curveV4;
        public List<float> curveV5;
        public List<float> curveV6;

        public List<float> hrCurve;
        
        public ExportExcelItem()
        {
        }

        public string Name { get => name; set => name = value; }
        public string Gender { get => gender; set => gender = value; }
        public string Age { get => age; set => age = value; }
        public string Height { get => height; set => height = value; }
        public string Weight { get => weight; set => weight = value; }
        public string ExerciseTime { get; set; }
        public string TargetHr {
            get {
                // age to int
                float fAge = float.Parse(age);
                return ((int)((220f - fAge) * 0.85f)).ToString();
            }
        }
        public string MaxHeartRate { get => maxHeartRate; set => maxHeartRate = value; }
        public string MaxHeartRatePercentage { get => maxHeartRatePercentage; set => maxHeartRatePercentage = value; }
        public string PostpeakRecoveryHeartRate { get => postpeakRecoveryHeartRate; set => postpeakRecoveryHeartRate = value; }
        public string AverageRestHeartRate { get => averageRestHeartRate; set => averageRestHeartRate = value; }
        public string QrsDuration { get => qrsDuration; set => qrsDuration = value; }
        public string MaxPower { get => maxPower; set => maxPower = value; }
        public string NumberOfPositives { get => numberOfPositives; set => numberOfPositives = value; }
        public string PositiveLeads { get => positiveLeads; set => positiveLeads = value; }
        public string BorderLeads { get => borderLeads; set => borderLeads = value; }
        public string NoiseLeads { get => noiseLeads; set => noiseLeads = value; }
        public string HyperQConclusions { get => hyperQConclusions; set => hyperQConclusions = value; }
        public string IRelativeDeclineValue { get => iRelativeDeclineValue; set => iRelativeDeclineValue = value; }
        public string IAbsoluteDeclineValue { get => iAbsoluteDeclineValue; set => iAbsoluteDeclineValue = value; }
        public string IInitialVoltage { get => iInitialVoltage; set => iInitialVoltage = value; }
        public string IMaxVoltage { get => iMaxVoltage; set => iMaxVoltage = value; }
        public string IMaxVoltageTime { get => iMaxVoltageTime; set => iMaxVoltageTime = value; }
        public string IMinimumVoltage { get => iMinimumVoltage; set => iMinimumVoltage = value; }
        public string IMinimumVoltageTime { get => iMinimumVoltageTime; set => iMinimumVoltageTime = value; }
        public string IAverageVoltage { get => iAverageVoltage; set => iAverageVoltage = value; }
        public string IiRelativeDeclineValue { get => iiRelativeDeclineValue; set => iiRelativeDeclineValue = value; }
        public string IiAbsoluteDeclineValue { get => iiAbsoluteDeclineValue; set => iiAbsoluteDeclineValue = value; }
        public string IiInitialVoltage { get => iiInitialVoltage; set => iiInitialVoltage = value; }
        public string IiMaxVoltage { get => iiMaxVoltage; set => iiMaxVoltage = value; }
        public string IiMaxVoltageTime { get => iiMaxVoltageTime; set => iiMaxVoltageTime = value; }
        public string IiMinimumVoltage { get => iiMinimumVoltage; set => iiMinimumVoltage = value; }
        public string IiMinimumVoltageTime { get => iiMinimumVoltageTime; set => iiMinimumVoltageTime = value; }
        public string IiAverageVoltage { get => iiAverageVoltage; set => iiAverageVoltage = value; }
        public string IiiRelativeDeclineValue { get => iiiRelativeDeclineValue; set => iiiRelativeDeclineValue = value; }
        public string IiiAbsoluteDeclineValue { get => iiiAbsoluteDeclineValue; set => iiiAbsoluteDeclineValue = value; }
        public string IiiInitialVoltage { get => iiiInitialVoltage; set => iiiInitialVoltage = value; }
        public string IiiMaxVoltage { get => iiiMaxVoltage; set => iiiMaxVoltage = value; }
        public string IiiMaxVoltageTime { get => iiiMaxVoltageTime; set => iiiMaxVoltageTime = value; }
        public string IiiMinimumVoltage { get => iiiMinimumVoltage; set => iiiMinimumVoltage = value; }
        public string IiiMinimumVoltageTime { get => iiiMinimumVoltageTime; set => iiiMinimumVoltageTime = value; }
        public string IiiAverageVoltage { get => iiiAverageVoltage; set => iiiAverageVoltage = value; }
        public string AvlRelativeDeclineValue { get => avlRelativeDeclineValue; set => avlRelativeDeclineValue = value; }
        public string AvlAbsoluteDeclineValue { get => avlAbsoluteDeclineValue; set => avlAbsoluteDeclineValue = value; }
        public string AvlInitialVoltage { get => avlInitialVoltage; set => avlInitialVoltage = value; }
        public string AvlMaxVoltage { get => avlMaxVoltage; set => avlMaxVoltage = value; }
        public string AvlMaxVoltageTime { get => avlMaxVoltageTime; set => avlMaxVoltageTime = value; }
        public string AvlMinimumVoltage { get => avlMinimumVoltage; set => avlMinimumVoltage = value; }
        public string AvlMinimumVoltageTime { get => avlMinimumVoltageTime; set => avlMinimumVoltageTime = value; }
        public string AvlAverageVoltage { get => avlAverageVoltage; set => avlAverageVoltage = value; }
        public string AvrRelativeDeclineValue { get => avrRelativeDeclineValue; set => avrRelativeDeclineValue = value; }
        public string AvrAbsoluteDeclineValue { get => avrAbsoluteDeclineValue; set => avrAbsoluteDeclineValue = value; }
        public string AvrInitialVoltage { get => avrInitialVoltage; set => avrInitialVoltage = value; }
        public string AvrMaxVoltage { get => avrMaxVoltage; set => avrMaxVoltage = value; }
        public string AvrMaxVoltageTime { get => avrMaxVoltageTime; set => avrMaxVoltageTime = value; }
        public string AvrMinimumVoltage { get => avrMinimumVoltage; set => avrMinimumVoltage = value; }
        public string AvrMinimumVoltageTime { get => avrMinimumVoltageTime; set => avrMinimumVoltageTime = value; }
        public string AvrAverageVoltage { get => avrAverageVoltage; set => avrAverageVoltage = value; }
        public string AvfRelativeDeclineValue { get => avfRelativeDeclineValue; set => avfRelativeDeclineValue = value; }
        public string AvfAbsoluteDeclineValue { get => avfAbsoluteDeclineValue; set => avfAbsoluteDeclineValue = value; }
        public string AvfInitialVoltage { get => avfInitialVoltage; set => avfInitialVoltage = value; }
        public string AvfMaxVoltage { get => avfMaxVoltage; set => avfMaxVoltage = value; }
        public string AvfMaxVoltageTime { get => avfMaxVoltageTime; set => avfMaxVoltageTime = value; }
        public string AvfMinimumVoltage { get => avfMinimumVoltage; set => avfMinimumVoltage = value; }
        public string AvfMinimumVoltageTime { get => avfMinimumVoltageTime; set => avfMinimumVoltageTime = value; }
        public string AvfAverageVoltage { get => avfAverageVoltage; set => avfAverageVoltage = value; }
        public string V1RelativeDeclineValue { get => v1RelativeDeclineValue; set => v1RelativeDeclineValue = value; }
        public string V1AbsoluteDeclineValue { get => v1AbsoluteDeclineValue; set => v1AbsoluteDeclineValue = value; }
        public string V1InitialVoltage { get => v1InitialVoltage; set => v1InitialVoltage = value; }
        public string V1MaxVoltage { get => v1MaxVoltage; set => v1MaxVoltage = value; }
        public string V1MaxVoltageTime { get => v1MaxVoltageTime; set => v1MaxVoltageTime = value; }
        public string V1MinimumVoltage { get => v1MinimumVoltage; set => v1MinimumVoltage = value; }
        public string V1MinimumVoltageTime { get => v1MinimumVoltageTime; set => v1MinimumVoltageTime = value; }
        public string V1AverageVoltage { get => v1AverageVoltage; set => v1AverageVoltage = value; }
        public string V2RelativeDeclineValue { get => v2RelativeDeclineValue; set => v2RelativeDeclineValue = value; }
        public string V2AbsoluteDeclineValue { get => v2AbsoluteDeclineValue; set => v2AbsoluteDeclineValue = value; }
        public string V2InitialVoltage { get => v2InitialVoltage; set => v2InitialVoltage = value; }
        public string V2MaxVoltage { get => v2MaxVoltage; set => v2MaxVoltage = value; }
        public string V2MaxVoltageTime { get => v2MaxVoltageTime; set => v2MaxVoltageTime = value; }
        public string V2MinimumVoltage { get => v2MinimumVoltage; set => v2MinimumVoltage = value; }
        public string V2MinimumVoltageTime { get => v2MinimumVoltageTime; set => v2MinimumVoltageTime = value; }
        public string V2AverageVoltage { get => v2AverageVoltage; set => v2AverageVoltage = value; }
        public string V3RelativeDeclineValue { get => v3RelativeDeclineValue; set => v3RelativeDeclineValue = value; }
        public string V3AbsoluteDeclineValue { get => v3AbsoluteDeclineValue; set => v3AbsoluteDeclineValue = value; }
        public string V3InitialVoltage { get => v3InitialVoltage; set => v3InitialVoltage = value; }
        public string V3MaxVoltage { get => v3MaxVoltage; set => v3MaxVoltage = value; }
        public string V3MaxVoltageTime { get => v3MaxVoltageTime; set => v3MaxVoltageTime = value; }
        public string V3MinimumVoltage { get => v3MinimumVoltage; set => v3MinimumVoltage = value; }
        public string V3MinimumVoltageTime { get => v3MinimumVoltageTime; set => v3MinimumVoltageTime = value; }
        public string V3AverageVoltage { get => v3AverageVoltage; set => v3AverageVoltage = value; }
        public string V4RelativeDeclineValue { get => v4RelativeDeclineValue; set => v4RelativeDeclineValue = value; }
        public string V4AbsoluteDeclineValue { get => v4AbsoluteDeclineValue; set => v4AbsoluteDeclineValue = value; }
        public string V4InitialVoltage { get => v4InitialVoltage; set => v4InitialVoltage = value; }
        public string V4MaxVoltage { get => v4MaxVoltage; set => v4MaxVoltage = value; }
        public string V4MaxVoltageTime { get => v4MaxVoltageTime; set => v4MaxVoltageTime = value; }
        public string V4MinimumVoltage { get => v4MinimumVoltage; set => v4MinimumVoltage = value; }
        public string V4MinimumVoltageTime { get => v4MinimumVoltageTime; set => v4MinimumVoltageTime = value; }
        public string V4AverageVoltage { get => v4AverageVoltage; set => v4AverageVoltage = value; }
        public string V5RelativeDeclineValue { get => v5RelativeDeclineValue; set => v5RelativeDeclineValue = value; }
        public string V5AbsoluteDeclineValue { get => v5AbsoluteDeclineValue; set => v5AbsoluteDeclineValue = value; }
        public string V5InitialVoltage { get => v5InitialVoltage; set => v5InitialVoltage = value; }
        public string V5MaxVoltage { get => v5MaxVoltage; set => v5MaxVoltage = value; }
        public string V5MaxVoltageTime { get => v5MaxVoltageTime; set => v5MaxVoltageTime = value; }
        public string V5MinimumVoltage { get => v5MinimumVoltage; set => v5MinimumVoltage = value; }
        public string V5MinimumVoltageTime { get => v5MinimumVoltageTime; set => v5MinimumVoltageTime = value; }
        public string V5AverageVoltage { get => v5AverageVoltage; set => v5AverageVoltage = value; }
        public string V6RelativeDeclineValue { get => v6RelativeDeclineValue; set => v6RelativeDeclineValue = value; }
        public string V6AbsoluteDeclineValue { get => v6AbsoluteDeclineValue; set => v6AbsoluteDeclineValue = value; }
        public string V6InitialVoltage { get => v6InitialVoltage; set => v6InitialVoltage = value; }
        public string V6MaxVoltage { get => v6MaxVoltage; set => v6MaxVoltage = value; }
        public string V6MaxVoltageTime { get => v6MaxVoltageTime; set => v6MaxVoltageTime = value; }
        public string V6MinimumVoltage { get => v6MinimumVoltage; set => v6MinimumVoltage = value; }
        public string V6MinimumVoltageTime { get => v6MinimumVoltageTime; set => v6MinimumVoltageTime = value; }
        public string V6AverageVoltage { get => v6AverageVoltage; set => v6AverageVoltage = value; }
        public string StartTime { get => startTime; set => startTime = value; }

        public ECG_TYPE getEcgType()
        {
            return ECG_TYPE.STRESS;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
