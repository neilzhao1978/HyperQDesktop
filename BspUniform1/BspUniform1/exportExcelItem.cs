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
        private string id;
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
        private string numberOfBorderLeads;
        private string borderLeads;
        private string noiseLeads;
        private string numberOfNoise;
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

        private string iRestVoltage;
        private string iiRestVoltage;
        private string iiiRestVoltage;
        private string avlRestVoltage;
        private string avrRestVoltage;
        private string avfRestVoltage;
        private string v1RestVoltage;
        private string v2RestVoltage;
        private string v3RestVoltage;
        private string v4RestVoltage;
        private string v5RestVoltage;
        private string v6RestVoltage;

        private string iExerciseVoltage;
        private string iiExerciseVoltage;
        private string iiiExerciseVoltage;
        private string avlExerciseVoltage;
        private string avrExerciseVoltage;
        private string avfExerciseVoltage;
        private string v1ExerciseVoltage;
        private string v2ExerciseVoltage;
        private string v3ExerciseVoltage;
        private string v4ExerciseVoltage;
        private string v5ExerciseVoltage;
        private string v6ExerciseVoltage;

        private string iRecoverVoltage;
        private string iiRecoverVoltage;
        private string iiiRecoverVoltage;
        private string avlRecoverVoltage;
        private string avrRecoverVoltage;
        private string avfRecoverVoltage;
        private string v1RecoverVoltage;
        private string v2RecoverVoltage;
        private string v3RecoverVoltage;
        private string v4RecoverVoltage;
        private string v5RecoverVoltage;
        private string v6RecoverVoltage;

        private string iMaxVoltageInWholeRange;
        private string iiMaxVoltageInWholeRange;
        private string iiiMaxVoltageInWholeRange;
        private string avlMaxVoltageInWholeRange;
        private string avrMaxVoltageInWholeRange;
        private string avfMaxVoltageInWholeRange;
        private string v1MaxVoltageInWholeRange;
        private string v2MaxVoltageInWholeRange;
        private string v3MaxVoltageInWholeRange;
        private string v4MaxVoltageInWholeRange;
        private string v5MaxVoltageInWholeRange;
        private string v6MaxVoltageInWholeRange;

        private string iMaxTimeInWholeRange;
        private string iiMaxTimeInWholeRange;
        private string iiiMaxTimeInWholeRange;
        private string avlMaxTimeInWholeRange;
        private string avrMaxTimeInWholeRange;
        private string avfMaxTimeInWholeRange;
        private string v1MaxTimeInWholeRange;
        private string v2MaxTimeInWholeRange;
        private string v3MaxTimeInWholeRange;
        private string v4MaxTimeInWholeRange;
        private string v5MaxTimeInWholeRange;
        private string v6MaxTimeInWholeRange;

        private string iMinVoltageInWholeRange;
        private string iiMinVoltageInWholeRange;
        private string iiiMinVoltageInWholeRange;
        private string avlMinVoltageInWholeRange;
        private string avrMinVoltageInWholeRange;
        private string avfMinVoltageInWholeRange;
        private string v1MinVoltageInWholeRange;
        private string v2MinVoltageInWholeRange;
        private string v3MinVoltageInWholeRange;
        private string v4MinVoltageInWholeRange;
        private string v5MinVoltageInWholeRange;
        private string v6MinVoltageInWholeRange;
        
        private string iMinTimeInWholeRange;
        private string iiMinTimeInWholeRange;
        private string iiiMinTimeInWholeRange;
        private string avlMinTimeInWholeRange;
        private string avrMinTimeInWholeRange;
        private string avfMinTimeInWholeRange;
        private string v1MinTimeInWholeRange;
        private string v2MinTimeInWholeRange;
        private string v3MinTimeInWholeRange;
        private string v4MinTimeInWholeRange;
        private string v5MinTimeInWholeRange;
        private string v6MinTimeInWholeRange;

        private string iMaxVoltageInRest;
        private string iiMaxVoltageInRest;
        private string iiiMaxVoltageInRest;
        private string avlMaxVoltageInRest;
        private string avrMaxVoltageInRest;
        private string avfMaxVoltageInRest;
        private string v1MaxVoltageInRest;
        private string v2MaxVoltageInRest;
        private string v3MaxVoltageInRest;
        private string v4MaxVoltageInRest;
        private string v5MaxVoltageInRest;
        private string v6MaxVoltageInRest;

        private string iMaxTimeInRest;
        private string iiMaxTimeInRest;
        private string iiiMaxTimeInRest;
        private string avlMaxTimeInRest;
        private string avrMaxTimeInRest;
        private string avfMaxTimeInRest;
        private string v1MaxTimeInRest;
        private string v2MaxTimeInRest;
        private string v3MaxTimeInRest;
        private string v4MaxTimeInRest;
        private string v5MaxTimeInRest;
        private string v6MaxTimeInRest;

        private string iMinVoltageInRest;
        private string iiMinVoltageInRest;
        private string iiiMinVoltageInRest;
        private string avlMinVoltageInRest;
        private string avrMinVoltageInRest;
        private string avfMinVoltageInRest;
        private string v1MinVoltageInRest;
        private string v2MinVoltageInRest;
        private string v3MinVoltageInRest;
        private string v4MinVoltageInRest;
        private string v5MinVoltageInRest;
        private string v6MinVoltageInRest;

        private string iMinTimeInRest;
        private string iiMinTimeInRest;
        private string iiiMinTimeInRest;
        private string avlMinTimeInRest;
        private string avrMinTimeInRest;
        private string avfMinTimeInRest;
        private string v1MinTimeInRest;
        private string v2MinTimeInRest;
        private string v3MinTimeInRest;
        private string v4MinTimeInRest;
        private string v5MinTimeInRest;
        private string v6MinTimeInRest;

        private string iMaxVoltageInExercise;
        private string iiMaxVoltageInExercise;
        private string iiiMaxVoltageInExercise;
        private string avlMaxVoltageInExercise;
        private string avrMaxVoltageInExercise;
        private string avfMaxVoltageInExercise;
        private string v1MaxVoltageInExercise;
        private string v2MaxVoltageInExercise;
        private string v3MaxVoltageInExercise;
        private string v4MaxVoltageInExercise;
        private string v5MaxVoltageInExercise;
        private string v6MaxVoltageInExercise;

        private string iMaxTimeInExercise;
        private string iiMaxTimeInExercise;
        private string iiiMaxTimeInExercise;
        private string avlMaxTimeInExercise;
        private string avrMaxTimeInExercise;
        private string avfMaxTimeInExercise;
        private string v1MaxTimeInExercise;
        private string v2MaxTimeInExercise;
        private string v3MaxTimeInExercise;
        private string v4MaxTimeInExercise;
        private string v5MaxTimeInExercise;
        private string v6MaxTimeInExercise;

        private string iMinVoltageInExercise;
        private string iiMinVoltageInExercise;
        private string iiiMinVoltageInExercise;
        private string avlMinVoltageInExercise;
        private string avrMinVoltageInExercise;
        private string avfMinVoltageInExercise;
        private string v1MinVoltageInExercise;
        private string v2MinVoltageInExercise;
        private string v3MinVoltageInExercise;
        private string v4MinVoltageInExercise;
        private string v5MinVoltageInExercise;
        private string v6MinVoltageInExercise;

        private string iMinTimeInExercise;
        private string iiMinTimeInExercise;
        private string iiiMinTimeInExercise;
        private string avlMinTimeInExercise;
        private string avrMinTimeInExercise;
        private string avfMinTimeInExercise;
        private string v1MinTimeInExercise;
        private string v2MinTimeInExercise;
        private string v3MinTimeInExercise;
        private string v4MinTimeInExercise;
        private string v5MinTimeInExercise;
        private string v6MinTimeInExercise;

        private string iMaxVoltageInRecover;
        private string iiMaxVoltageInRecover;
        private string iiiMaxVoltageInRecover;
        private string avlMaxVoltageInRecover;
        private string avrMaxVoltageInRecover;
        private string avfMaxVoltageInRecover;
        private string v1MaxVoltageInRecover;
        private string v2MaxVoltageInRecover;
        private string v3MaxVoltageInRecover;
        private string v4MaxVoltageInRecover;
        private string v5MaxVoltageInRecover;
        private string v6MaxVoltageInRecover;

        private string iMaxTimeInRecover;
        private string iiMaxTimeInRecover;
        private string iiiMaxTimeInRecover;
        private string avlMaxTimeInRecover;
        private string avrMaxTimeInRecover;
        private string avfMaxTimeInRecover;
        private string v1MaxTimeInRecover;
        private string v2MaxTimeInRecover;
        private string v3MaxTimeInRecover;
        private string v4MaxTimeInRecover;
        private string v5MaxTimeInRecover;
        private string v6MaxTimeInRecover;

        private string iMinVoltageInRecover;
        private string iiMinVoltageInRecover;
        private string iiiMinVoltageInRecover;
        private string avlMinVoltageInRecover;
        private string avrMinVoltageInRecover;
        private string avfMinVoltageInRecover;
        private string v1MinVoltageInRecover;
        private string v2MinVoltageInRecover;
        private string v3MinVoltageInRecover;
        private string v4MinVoltageInRecover;
        private string v5MinVoltageInRecover;
        private string v6MinVoltageInRecover;

        private string iMinTimeInRecover;
        private string iiMinTimeInRecover;
        private string iiiMinTimeInRecover;
        private string avlMinTimeInRecover;
        private string avrMinTimeInRecover;
        private string avfMinTimeInRecover;
        private string v1MinTimeInRecover;
        private string v2MinTimeInRecover;
        private string v3MinTimeInRecover;
        private string v4MinTimeInRecover;
        private string v5MinTimeInRecover;
        private string v6MinTimeInRecover;

        private string iMaxInRoiVoltageReversed;
        private string iiMaxInRoiVoltageReversed;
        private string iiiMaxInRoiVoltageReversed;
        private string avlMaxInRoiVoltageReversed;
        private string avrMaxInRoiVoltageReversed;
        private string avfMaxInRoiVoltageReversed;
        private string v1MaxInRoiVoltageReversed;
        private string v2MaxInRoiVoltageReversed;
        private string v3MaxInRoiVoltageReversed;
        private string v4MaxInRoiVoltageReversed;
        private string v5MaxInRoiVoltageReversed;
        private string v6MaxInRoiVoltageReversed;

        private string iMinInRoiVoltageReversed;
        private string iiMinInRoiVoltageReversed;
        private string iiiMinInRoiVoltageReversed;
        private string avlMinInRoiVoltageReversed;
        private string avrMinInRoiVoltageReversed;
        private string avfMinInRoiVoltageReversed;
        private string v1MinInRoiVoltageReversed;
        private string v2MinInRoiVoltageReversed;
        private string v3MinInRoiVoltageReversed;
        private string v4MinInRoiVoltageReversed;
        private string v5MinInRoiVoltageReversed;
        private string v6MinInRoiVoltageReversed;

        private string iWaveType;
        private string iiWaveType;
        private string iiiWaveType;
        private string avlWaveType;
        private string avrWaveType;
        private string avfWaveType;
        private string v1WaveType;
        private string v2WaveType;
        private string v3WaveType;
        private string v4WaveType;
        private string v5WaveType;
        private string v6WaveType;

        private string miResultOfAnn;

        private string sharpDecline;
        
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

        public string Id { get =>id ; set =>id = value; }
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
        public string NumberOfBorders { get => numberOfBorderLeads; set => numberOfBorderLeads = value; }
        public string BorderLeads { get => borderLeads; set => borderLeads = value; }
        public string NoiseLeads { get => noiseLeads; set => noiseLeads = value; }

        public string NumberOfNoise { get => numberOfNoise; set => numberOfNoise = value; }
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
        public string IRestVoltage { get => iRestVoltage; set => iRestVoltage = value; }
        public string IiRestVoltage { get => iiRestVoltage; set => iiRestVoltage = value; }
        public string IiiRestVoltage { get => iiiRestVoltage; set => iiiRestVoltage = value; }
        public string AvlRestVoltage { get => avlRestVoltage; set => avlRestVoltage = value; }
        public string AvrRestVoltage { get => avrRestVoltage; set => avrRestVoltage = value; }
        public string AvfRestVoltage { get => avfRestVoltage; set => avfRestVoltage = value; }
        public string V1RestVoltage { get => v1RestVoltage; set => v1RestVoltage = value; }
        public string V2RestVoltage { get => v2RestVoltage; set => v2RestVoltage = value; }
        public string V3RestVoltage { get => v3RestVoltage; set => v3RestVoltage = value; }
        public string V4RestVoltage { get => v4RestVoltage; set => v4RestVoltage = value; }
        public string V5RestVoltage { get => v5RestVoltage; set => v5RestVoltage = value; }
        public string V6RestVoltage { get => v6RestVoltage; set => v6RestVoltage = value; }
        public string IExerciseVoltage { get => iExerciseVoltage; set => iExerciseVoltage = value; }
        public string IiExerciseVoltage { get => iiExerciseVoltage; set => iiExerciseVoltage = value; }
        public string IiiExerciseVoltage { get => iiiExerciseVoltage; set => iiiExerciseVoltage = value; }
        public string AvlExerciseVoltage { get => avlExerciseVoltage; set => avlExerciseVoltage = value; }
        public string AvrExerciseVoltage { get => avrExerciseVoltage; set => avrExerciseVoltage = value; }
        public string AvfExerciseVoltage { get => avfExerciseVoltage; set => avfExerciseVoltage = value; }
        public string V1ExerciseVoltage { get => v1ExerciseVoltage; set => v1ExerciseVoltage = value; }
        public string V2ExerciseVoltage { get => v2ExerciseVoltage; set => v2ExerciseVoltage = value; }
        public string V3ExerciseVoltage { get => v3ExerciseVoltage; set => v3ExerciseVoltage = value; }
        public string V4ExerciseVoltage { get => v4ExerciseVoltage; set => v4ExerciseVoltage = value; }
        public string V5ExerciseVoltage { get => v5ExerciseVoltage; set => v5ExerciseVoltage = value; }
        public string V6ExerciseVoltage { get => v6ExerciseVoltage; set => v6ExerciseVoltage = value; }
        public string IRecoveryVoltage { get => iRecoverVoltage; set => iRecoverVoltage = value; }
        public string IiRecoveryVoltage { get => iiRecoverVoltage; set => iiRecoverVoltage = value; }
        public string IiiRecoveryVoltage { get => iiiRecoverVoltage; set => iiiRecoverVoltage = value; }
        public string AvlRecoveryVoltage { get => avlRecoverVoltage; set => avlRecoverVoltage = value; }
        public string AvrRecoveryVoltage { get => avrRecoverVoltage; set => avrRecoverVoltage = value; }
        public string AvfRecoveryVoltage { get => avfRecoverVoltage; set => avfRecoverVoltage = value; }
        public string V1RecoveryVoltage { get => v1RecoverVoltage; set => v1RecoverVoltage = value; }
        public string V2RecoveryVoltage { get => v2RecoverVoltage; set => v2RecoverVoltage = value; }
        public string V3RecoveryVoltage { get => v3RecoverVoltage; set => v3RecoverVoltage = value; }
        public string V4RecoveryVoltage { get => v4RecoverVoltage; set => v4RecoverVoltage = value; }
        public string V5RecoveryVoltage { get => v5RecoverVoltage; set => v5RecoverVoltage = value; }
        public string V6RecoveryVoltage { get => v6RecoverVoltage; set => v6RecoverVoltage = value; }
        public string IMaxVoltageInWholeRange { get => iMaxVoltageInWholeRange; set => iMaxVoltageInWholeRange = value; }
        public string IiMaxVoltageInWholeRange { get => iiMaxVoltageInWholeRange; set => iiMaxVoltageInWholeRange = value; }
        public string IiiMaxVoltageInWholeRange { get => iiiMaxVoltageInWholeRange; set => iiiMaxVoltageInWholeRange = value; }
        public string AvlMaxVoltageInWholeRange { get => avlMaxVoltageInWholeRange; set => avlMaxVoltageInWholeRange = value; }
        public string AvrMaxVoltageInWholeRange { get => avrMaxVoltageInWholeRange; set => avrMaxVoltageInWholeRange = value; }
        public string AvfMaxVoltageInWholeRange { get => avfMaxVoltageInWholeRange; set => avfMaxVoltageInWholeRange = value; }
        public string V1MaxVoltageInWholeRange { get => v1MaxVoltageInWholeRange; set => v1MaxVoltageInWholeRange = value; }
        public string V2MaxVoltageInWholeRange { get => v2MaxVoltageInWholeRange; set => v2MaxVoltageInWholeRange = value; }
        public string V3MaxVoltageInWholeRange { get => v3MaxVoltageInWholeRange; set => v3MaxVoltageInWholeRange = value; }
        public string V4MaxVoltageInWholeRange { get => v4MaxVoltageInWholeRange; set => v4MaxVoltageInWholeRange = value; }
        public string V5MaxVoltageInWholeRange { get => v5MaxVoltageInWholeRange; set => v5MaxVoltageInWholeRange = value; }
        public string V6MaxVoltageInWholeRange { get => v6MaxVoltageInWholeRange; set => v6MaxVoltageInWholeRange = value; }
        public string IMinValueInWholeRange { get => iMinVoltageInWholeRange; set => iMinVoltageInWholeRange = value; }
        public string IiMinValueInWholeRange { get => iiMinVoltageInWholeRange; set => iiMinVoltageInWholeRange = value; }
        public string IiiMinValueInWholeRange { get => iiiMinVoltageInWholeRange; set => iiiMinVoltageInWholeRange = value; }
        public string AvlMinValueInWholeRange { get => avlMinVoltageInWholeRange; set => avlMinVoltageInWholeRange = value; }
        public string AvrMinValueInWholeRange { get => avrMinVoltageInWholeRange; set => avrMinVoltageInWholeRange = value; }
        public string AvfMinValueInWholeRange { get => avfMinVoltageInWholeRange; set => avfMinVoltageInWholeRange = value; }
        public string V1MinValueInWholeRange { get => v1MinVoltageInWholeRange; set => v1MinVoltageInWholeRange = value; }
        public string V2MinValueInWholeRange { get => v2MinVoltageInWholeRange; set => v2MinVoltageInWholeRange = value; }
        public string V3MinValueInWholeRange { get => v3MinVoltageInWholeRange; set => v3MinVoltageInWholeRange = value; }
        public string V4MinValueInWholeRange { get => v4MinVoltageInWholeRange; set => v4MinVoltageInWholeRange = value; }
        public string V5MinValueInWholeRange { get => v5MinVoltageInWholeRange; set => v5MinVoltageInWholeRange = value; }
        public string V6MinValueInWholeRange { get => v6MinVoltageInWholeRange; set => v6MinVoltageInWholeRange = value; }
        public string IMaxInRoiVoltageReversed { get => iMaxInRoiVoltageReversed; set => iMaxInRoiVoltageReversed = value; }
        public string IiMaxInRoiVoltageReversed { get => iiMaxInRoiVoltageReversed; set => iiMaxInRoiVoltageReversed = value; }
        public string IiiMaxInRoiVoltageReversed { get => iiiMaxInRoiVoltageReversed; set => iiiMaxInRoiVoltageReversed = value; }
        public string AvlMaxInRoiVoltageReversed { get => avlMaxInRoiVoltageReversed; set => avlMaxInRoiVoltageReversed = value; }
        public string AvrMaxInRoiVoltageReversed { get => avrMaxInRoiVoltageReversed; set => avrMaxInRoiVoltageReversed = value; }
        public string AvfMaxInRoiVoltageReversed { get => avfMaxInRoiVoltageReversed; set => avfMaxInRoiVoltageReversed = value; }
        public string V1MaxInRoiVoltageReversed { get => v1MaxInRoiVoltageReversed; set => v1MaxInRoiVoltageReversed = value; }
        public string V2MaxInRoiVoltageReversed { get => v2MaxInRoiVoltageReversed; set => v2MaxInRoiVoltageReversed = value; }
        public string V3MaxInRoiVoltageReversed { get => v3MaxInRoiVoltageReversed; set => v3MaxInRoiVoltageReversed = value; }
        public string V4MaxInRoiVoltageReversed { get => v4MaxInRoiVoltageReversed; set => v4MaxInRoiVoltageReversed = value; }
        public string V5MaxInRoiVoltageReversed { get => v5MaxInRoiVoltageReversed; set => v5MaxInRoiVoltageReversed = value; }
        public string V6MaxInRoiVoltageReversed { get => v6MaxInRoiVoltageReversed; set => v6MaxInRoiVoltageReversed = value; }
        public string IMinInRoiVoltageReversed { get => iMinInRoiVoltageReversed; set => iMinInRoiVoltageReversed = value; }
        public string IiMinInRoiVoltageReversed { get => iiMinInRoiVoltageReversed; set => iiMinInRoiVoltageReversed = value; }
        public string IiiMinInRoiVoltageReversed { get => iiiMinInRoiVoltageReversed; set => iiiMinInRoiVoltageReversed = value; }
        public string AvlMinInRoiVoltageReversed { get => avlMinInRoiVoltageReversed; set => avlMinInRoiVoltageReversed = value; }
        public string AvrMinInRoiVoltageReversed { get => avrMinInRoiVoltageReversed; set => avrMinInRoiVoltageReversed = value; }
        public string AvfMinInRoiVoltageReversed { get => avfMinInRoiVoltageReversed; set => avfMinInRoiVoltageReversed = value; }
        public string V1MinInRoiVoltageReversed { get => v1MinInRoiVoltageReversed; set => v1MinInRoiVoltageReversed = value; }
        public string V2MinInRoiVoltageReversed { get => v2MinInRoiVoltageReversed; set => v2MinInRoiVoltageReversed = value; }
        public string V3MinInRoiVoltageReversed { get => v3MinInRoiVoltageReversed; set => v3MinInRoiVoltageReversed = value; }
        public string V4MinInRoiVoltageReversed { get => v4MinInRoiVoltageReversed; set => v4MinInRoiVoltageReversed = value; }
        public string V5MinInRoiVoltageReversed { get => v5MinInRoiVoltageReversed; set => v5MinInRoiVoltageReversed = value; }
        public string V6MinInRoiVoltageReversed { get => v6MinInRoiVoltageReversed; set => v6MinInRoiVoltageReversed = value; }
        public string IWaveType { get => iWaveType; set => iWaveType = value; }
        public string IiWaveType { get => iiWaveType; set => iiWaveType = value; }
        public string IiiWaveType { get => iiiWaveType; set => iiiWaveType = value; }
        public string AvlWaveType { get => avlWaveType; set => avlWaveType = value; }
        public string AvrWaveType { get => avrWaveType; set => avrWaveType = value; }
        public string AvfWaveType { get => avfWaveType; set => avfWaveType = value; }
        public string V1WaveType { get => v1WaveType; set => v1WaveType = value; }
        public string V2WaveType { get => v2WaveType; set => v2WaveType = value; }
        public string V3WaveType { get => v3WaveType; set => v3WaveType = value; }
        public string V4WaveType { get => v4WaveType; set => v4WaveType = value; }
        public string V5WaveType { get => v5WaveType; set => v5WaveType = value; }
        public string V6WaveType { get => v6WaveType; set => v6WaveType = value; }
        public string MiResultOfAnn { get => miResultOfAnn; set => miResultOfAnn = value; }
        public string SharpDecline { get => sharpDecline; set => sharpDecline = value; }
        public string IMaxTimeInWholeRange { get => iMaxTimeInWholeRange; set => iMaxTimeInWholeRange = value; }
        public string IiMaxTimeInWholeRange { get => iiMaxTimeInWholeRange; set => iiMaxTimeInWholeRange = value; }
        public string IiiMaxTimeInWholeRange { get => iiiMaxTimeInWholeRange; set => iiiMaxTimeInWholeRange = value; }
        public string AvlMaxTimeInWholeRange { get => avlMaxTimeInWholeRange; set => avlMaxTimeInWholeRange = value; }
        public string AvrMaxTimeInWholeRange { get => avrMaxTimeInWholeRange; set => avrMaxTimeInWholeRange = value; }
        public string AvfMaxTimeInWholeRange { get => avfMaxTimeInWholeRange; set => avfMaxTimeInWholeRange = value; }
        public string V1MaxTimeInWholeRange { get => v1MaxTimeInWholeRange; set => v1MaxTimeInWholeRange = value; }
        public string V2MaxTimeInWholeRange { get => v2MaxTimeInWholeRange; set => v2MaxTimeInWholeRange = value; }
        public string V3MaxTimeInWholeRange { get => v3MaxTimeInWholeRange; set => v3MaxTimeInWholeRange = value; }
        public string V4MaxTimeInWholeRange { get => v4MaxTimeInWholeRange; set => v4MaxTimeInWholeRange = value; }
        public string V5MaxTimeInWholeRange { get => v5MaxTimeInWholeRange; set => v5MaxTimeInWholeRange = value; }
        public string V6MaxTimeInWholeRange { get => v6MaxTimeInWholeRange; set => v6MaxTimeInWholeRange = value; }
        public string IMinTimeInWholeRange { get => iMinTimeInWholeRange; set => iMinTimeInWholeRange = value; }
        public string IiMinTimeInWholeRange { get => iiMinTimeInWholeRange; set => iiMinTimeInWholeRange = value; }
        public string IiiMinTimeInWholeRange { get => iiiMinTimeInWholeRange; set => iiiMinTimeInWholeRange = value; }
        public string AvlMinTimeInWholeRange { get => avlMinTimeInWholeRange; set => avlMinTimeInWholeRange = value; }
        public string AvrMinTimeInWholeRange { get => avrMinTimeInWholeRange; set => avrMinTimeInWholeRange = value; }
        public string AvfMinTimeInWholeRange { get => avfMinTimeInWholeRange; set => avfMinTimeInWholeRange = value; }
        public string V1MinTimeInWholeRange { get => v1MinTimeInWholeRange; set => v1MinTimeInWholeRange = value; }
        public string V2MinTimeInWholeRange { get => v2MinTimeInWholeRange; set => v2MinTimeInWholeRange = value; }
        public string V3MinTimeInWholeRange { get => v3MinTimeInWholeRange; set => v3MinTimeInWholeRange = value; }
        public string V4MinTimeInWholeRange { get => v4MinTimeInWholeRange; set => v4MinTimeInWholeRange = value; }
        public string V5MinTimeInWholeRange { get => v5MinTimeInWholeRange; set => v5MinTimeInWholeRange = value; }
        public string V6MinTimeInWholeRange { get => v6MinTimeInWholeRange; set => v6MinTimeInWholeRange = value; }
        public string IMaxVoltageInRest { get => iMaxVoltageInRest; set => iMaxVoltageInRest = value; }
        public string IiMaxVoltageInRest { get => iiMaxVoltageInRest; set => iiMaxVoltageInRest = value; }
        public string IiiMaxVoltageInRest { get => iiiMaxVoltageInRest; set => iiiMaxVoltageInRest = value; }
        public string AvlMaxVoltageInRest { get => avlMaxVoltageInRest; set => avlMaxVoltageInRest = value; }
        public string AvrMaxVoltageInRest { get => avrMaxVoltageInRest; set => avrMaxVoltageInRest = value; }
        public string AvfMaxVoltageInRest { get => avfMaxVoltageInRest; set => avfMaxVoltageInRest = value; }
        public string V1MaxVoltageInRest { get => v1MaxVoltageInRest; set => v1MaxVoltageInRest = value; }
        public string V2MaxVoltageInRest { get => v2MaxVoltageInRest; set => v2MaxVoltageInRest = value; }
        public string V3MaxVoltageInRest { get => v3MaxVoltageInRest; set => v3MaxVoltageInRest = value; }
        public string V4MaxVoltageInRest { get => v4MaxVoltageInRest; set => v4MaxVoltageInRest = value; }
        public string V5MaxVoltageInRest { get => v5MaxVoltageInRest; set => v5MaxVoltageInRest = value; }
        public string V6MaxVoltageInRest { get => v6MaxVoltageInRest; set => v6MaxVoltageInRest = value; }
        public string IMaxTimeInRest { get => iMaxTimeInRest; set => iMaxTimeInRest = value; }
        public string IiMaxTimeInRest { get => iiMaxTimeInRest; set => iiMaxTimeInRest = value; }
        public string IiiMaxTimeInRest { get => iiiMaxTimeInRest; set => iiiMaxTimeInRest = value; }
        public string AvlMaxTimeInRest { get => avlMaxTimeInRest; set => avlMaxTimeInRest = value; }
        public string AvrMaxTimeInRest { get => avrMaxTimeInRest; set => avrMaxTimeInRest = value; }
        public string AvfMaxTimeInRest { get => avfMaxTimeInRest; set => avfMaxTimeInRest = value; }
        public string V1MaxTimeInRest { get => v1MaxTimeInRest; set => v1MaxTimeInRest = value; }
        public string V2MaxTimeInRest { get => v2MaxTimeInRest; set => v2MaxTimeInRest = value; }
        public string V3MaxTimeInRest { get => v3MaxTimeInRest; set => v3MaxTimeInRest = value; }
        public string V4MaxTimeInRest { get => v4MaxTimeInRest; set => v4MaxTimeInRest = value; }
        public string V5MaxTimeInRest { get => v5MaxTimeInRest; set => v5MaxTimeInRest = value; }
        public string V6MaxTimeInRest { get => v6MaxTimeInRest; set => v6MaxTimeInRest = value; }
        public string IMinVoltageInRest { get => iMinVoltageInRest; set => iMinVoltageInRest = value; }
        public string IiMinVoltageInRest { get => iiMinVoltageInRest; set => iiMinVoltageInRest = value; }
        public string IiiMinVoltageInRest { get => iiiMinVoltageInRest; set => iiiMinVoltageInRest = value; }
        public string AvlMinVoltageInRest { get => avlMinVoltageInRest; set => avlMinVoltageInRest = value; }
        public string AvrMinVoltageInRest { get => avrMinVoltageInRest; set => avrMinVoltageInRest = value; }
        public string AvfMinVoltageInRest { get => avfMinVoltageInRest; set => avfMinVoltageInRest = value; }
        public string V1MinVoltageInRest { get => v1MinVoltageInRest; set => v1MinVoltageInRest = value; }
        public string V2MinVoltageInRest { get => v2MinVoltageInRest; set => v2MinVoltageInRest = value; }
        public string V3MinVoltageInRest { get => v3MinVoltageInRest; set => v3MinVoltageInRest = value; }
        public string V4MinVoltageInRest { get => v4MinVoltageInRest; set => v4MinVoltageInRest = value; }
        public string V5MinVoltageInRest { get => v5MinVoltageInRest; set => v5MinVoltageInRest = value; }
        public string V6MinVoltageInRest { get => v6MinVoltageInRest; set => v6MinVoltageInRest = value; }
        public string IMinTimeInRest { get => iMinTimeInRest; set => iMinTimeInRest = value; }
        public string IiMinTimeInRest { get => iiMinTimeInRest; set => iiMinTimeInRest = value; }
        public string IiiMinTimeInRest { get => iiiMinTimeInRest; set => iiiMinTimeInRest = value; }
        public string AvlMinTimeInRest { get => avlMinTimeInRest; set => avlMinTimeInRest = value; }
        public string AvrMinTimeInRest { get => avrMinTimeInRest; set => avrMinTimeInRest = value; }
        public string AvfMinTimeInRest { get => avfMinTimeInRest; set => avfMinTimeInRest = value; }
        public string V1MinTimeInRest { get => v1MinTimeInRest; set => v1MinTimeInRest = value; }
        public string V2MinTimeInRest { get => v2MinTimeInRest; set => v2MinTimeInRest = value; }
        public string V3MinTimeInRest { get => v3MinTimeInRest; set => v3MinTimeInRest = value; }
        public string V4MinTimeInRest { get => v4MinTimeInRest; set => v4MinTimeInRest = value; }
        public string V5MinTimeInRest { get => v5MinTimeInRest; set => v5MinTimeInRest = value; }
        public string V6MinTimeInRest { get => v6MinTimeInRest; set => v6MinTimeInRest = value; }
        public string IMaxVoltageInExercise { get => iMaxVoltageInExercise; set => iMaxVoltageInExercise = value; }
        public string IiMaxVoltageInExercise { get => iiMaxVoltageInExercise; set => iiMaxVoltageInExercise = value; }
        public string IiiMaxVoltageInExercise { get => iiiMaxVoltageInExercise; set => iiiMaxVoltageInExercise = value; }
        public string AvlMaxVoltageInExercise { get => avlMaxVoltageInExercise; set => avlMaxVoltageInExercise = value; }
        public string AvrMaxVoltageInExercise { get => avrMaxVoltageInExercise; set => avrMaxVoltageInExercise = value; }
        public string AvfMaxVoltageInExercise { get => avfMaxVoltageInExercise; set => avfMaxVoltageInExercise = value; }
        public string V1MaxVoltageInExercise { get => v1MaxVoltageInExercise; set => v1MaxVoltageInExercise = value; }
        public string V2MaxVoltageInExercise { get => v2MaxVoltageInExercise; set => v2MaxVoltageInExercise = value; }
        public string V3MaxVoltageInExercise { get => v3MaxVoltageInExercise; set => v3MaxVoltageInExercise = value; }
        public string V4MaxVoltageInExercise { get => v4MaxVoltageInExercise; set => v4MaxVoltageInExercise = value; }
        public string V5MaxVoltageInExercise { get => v5MaxVoltageInExercise; set => v5MaxVoltageInExercise = value; }
        public string V6MaxVoltageInExercise { get => v6MaxVoltageInExercise; set => v6MaxVoltageInExercise = value; }
        public string IMaxTimeInExercise { get => iMaxTimeInExercise; set => iMaxTimeInExercise = value; }
        public string IiMaxTimeInExercise { get => iiMaxTimeInExercise; set => iiMaxTimeInExercise = value; }
        public string IiiMaxTimeInExercise { get => iiiMaxTimeInExercise; set => iiiMaxTimeInExercise = value; }
        public string AvlMaxTimeInExercise { get => avlMaxTimeInExercise; set => avlMaxTimeInExercise = value; }
        public string AvrMaxTimeInExercise { get => avrMaxTimeInExercise; set => avrMaxTimeInExercise = value; }
        public string AvfMaxTimeInExercise { get => avfMaxTimeInExercise; set => avfMaxTimeInExercise = value; }
        public string V1MaxTimeInExercise { get => v1MaxTimeInExercise; set => v1MaxTimeInExercise = value; }
        public string V2MaxTimeInExercise { get => v2MaxTimeInExercise; set => v2MaxTimeInExercise = value; }
        public string V3MaxTimeInExercise { get => v3MaxTimeInExercise; set => v3MaxTimeInExercise = value; }
        public string V4MaxTimeInExercise { get => v4MaxTimeInExercise; set => v4MaxTimeInExercise = value; }
        public string V5MaxTimeInExercise { get => v5MaxTimeInExercise; set => v5MaxTimeInExercise = value; }
        public string V6MaxTimeInExercise { get => v6MaxTimeInExercise; set => v6MaxTimeInExercise = value; }
        public string IMinVoltageInExercise { get => iMinVoltageInExercise; set => iMinVoltageInExercise = value; }
        public string IiMinVoltageInExercise { get => iiMinVoltageInExercise; set => iiMinVoltageInExercise = value; }
        public string IiiMinVoltageInExercise { get => iiiMinVoltageInExercise; set => iiiMinVoltageInExercise = value; }
        public string AvlMinVoltageInExercise { get => avlMinVoltageInExercise; set => avlMinVoltageInExercise = value; }
        public string AvrMinVoltageInExercise { get => avrMinVoltageInExercise; set => avrMinVoltageInExercise = value; }
        public string AvfMinVoltageInExercise { get => avfMinVoltageInExercise; set => avfMinVoltageInExercise = value; }
        public string V1MinVoltageInExercise { get => v1MinVoltageInExercise; set => v1MinVoltageInExercise = value; }
        public string V2MinVoltageInExercise { get => v2MinVoltageInExercise; set => v2MinVoltageInExercise = value; }
        public string V3MinVoltageInExercise { get => v3MinVoltageInExercise; set => v3MinVoltageInExercise = value; }
        public string V4MinVoltageInExercise { get => v4MinVoltageInExercise; set => v4MinVoltageInExercise = value; }
        public string V5MinVoltageInExercise { get => v5MinVoltageInExercise; set => v5MinVoltageInExercise = value; }
        public string V6MinVoltageInExercise { get => v6MinVoltageInExercise; set => v6MinVoltageInExercise = value; }
        public string IMinTimeInExercise { get => iMinTimeInExercise; set => iMinTimeInExercise = value; }
        public string IiMinTimeInExercise { get => iiMinTimeInExercise; set => iiMinTimeInExercise = value; }
        public string IiiMinTimeInExercise { get => iiiMinTimeInExercise; set => iiiMinTimeInExercise = value; }
        public string AvlMinTimeInExercise { get => avlMinTimeInExercise; set => avlMinTimeInExercise = value; }
        public string AvrMinTimeInExercise { get => avrMinTimeInExercise; set => avrMinTimeInExercise = value; }
        public string AvfMinTimeInExercise { get => avfMinTimeInExercise; set => avfMinTimeInExercise = value; }
        public string V1MinTimeInExercise { get => v1MinTimeInExercise; set => v1MinTimeInExercise = value; }
        public string V2MinTimeInExercise { get => v2MinTimeInExercise; set => v2MinTimeInExercise = value; }
        public string V3MinTimeInExercise { get => v3MinTimeInExercise; set => v3MinTimeInExercise = value; }
        public string V4MinTimeInExercise { get => v4MinTimeInExercise; set => v4MinTimeInExercise = value; }
        public string V5MinTimeInExercise { get => v5MinTimeInExercise; set => v5MinTimeInExercise = value; }
        public string V6MinTimeInExercise { get => v6MinTimeInExercise; set => v6MinTimeInExercise = value; }
        public string IMaxVoltageInRecover { get => iMaxVoltageInRecover; set => iMaxVoltageInRecover = value; }
        public string IiMaxVoltageInRecover { get => iiMaxVoltageInRecover; set => iiMaxVoltageInRecover = value; }
        public string IiiMaxVoltageInRecover { get => iiiMaxVoltageInRecover; set => iiiMaxVoltageInRecover = value; }
        public string AvlMaxVoltageInRecover { get => avlMaxVoltageInRecover; set => avlMaxVoltageInRecover = value; }
        public string AvrMaxVoltageInRecover { get => avrMaxVoltageInRecover; set => avrMaxVoltageInRecover = value; }
        public string AvfMaxVoltageInRecover { get => avfMaxVoltageInRecover; set => avfMaxVoltageInRecover = value; }
        public string V1MaxVoltageInRecover { get => v1MaxVoltageInRecover; set => v1MaxVoltageInRecover = value; }
        public string V2MaxVoltageInRecover { get => v2MaxVoltageInRecover; set => v2MaxVoltageInRecover = value; }
        public string V3MaxVoltageInRecover { get => v3MaxVoltageInRecover; set => v3MaxVoltageInRecover = value; }
        public string V4MaxVoltageInRecover { get => v4MaxVoltageInRecover; set => v4MaxVoltageInRecover = value; }
        public string V5MaxVoltageInRecover { get => v5MaxVoltageInRecover; set => v5MaxVoltageInRecover = value; }
        public string V6MaxVoltageInRecover { get => v6MaxVoltageInRecover; set => v6MaxVoltageInRecover = value; }
        public string IMaxTimeInRecover { get => iMaxTimeInRecover; set => iMaxTimeInRecover = value; }
        public string IiMaxTimeInRecover { get => iiMaxTimeInRecover; set => iiMaxTimeInRecover = value; }
        public string IiiMaxTimeInRecover { get => iiiMaxTimeInRecover; set => iiiMaxTimeInRecover = value; }
        public string AvlMaxTimeInRecover { get => avlMaxTimeInRecover; set => avlMaxTimeInRecover = value; }
        public string AvrMaxTimeInRecover { get => avrMaxTimeInRecover; set => avrMaxTimeInRecover = value; }
        public string AvfMaxTimeInRecover { get => avfMaxTimeInRecover; set => avfMaxTimeInRecover = value; }
        public string V1MaxTimeInRecover { get => v1MaxTimeInRecover; set => v1MaxTimeInRecover = value; }
        public string V2MaxTimeInRecover { get => v2MaxTimeInRecover; set => v2MaxTimeInRecover = value; }
        public string V3MaxTimeInRecover { get => v3MaxTimeInRecover; set => v3MaxTimeInRecover = value; }
        public string V4MaxTimeInRecover { get => v4MaxTimeInRecover; set => v4MaxTimeInRecover = value; }
        public string V5MaxTimeInRecover { get => v5MaxTimeInRecover; set => v5MaxTimeInRecover = value; }
        public string V6MaxTimeInRecover { get => v6MaxTimeInRecover; set => v6MaxTimeInRecover = value; }
        public string IMinVoltageInRecover { get => iMinVoltageInRecover; set => iMinVoltageInRecover = value; }
        public string IiMinVoltageInRecover { get => iiMinVoltageInRecover; set => iiMinVoltageInRecover = value; }
        public string IiiMinVoltageInRecover { get => iiiMinVoltageInRecover; set => iiiMinVoltageInRecover = value; }
        public string AvlMinVoltageInRecover { get => avlMinVoltageInRecover; set => avlMinVoltageInRecover = value; }
        public string AvrMinVoltageInRecover { get => avrMinVoltageInRecover; set => avrMinVoltageInRecover = value; }
        public string AvfMinVoltageInRecover { get => avfMinVoltageInRecover; set => avfMinVoltageInRecover = value; }
        public string V1MinVoltageInRecover { get => v1MinVoltageInRecover; set => v1MinVoltageInRecover = value; }
        public string V2MinVoltageInRecover { get => v2MinVoltageInRecover; set => v2MinVoltageInRecover = value; }
        public string V3MinVoltageInRecover { get => v3MinVoltageInRecover; set => v3MinVoltageInRecover = value; }
        public string V4MinVoltageInRecover { get => v4MinVoltageInRecover; set => v4MinVoltageInRecover = value; }
        public string V5MinVoltageInRecover { get => v5MinVoltageInRecover; set => v5MinVoltageInRecover = value; }
        public string V6MinVoltageInRecover { get => v6MinVoltageInRecover; set => v6MinVoltageInRecover = value; }
        public string IMinTimeInRecover { get => iMinTimeInRecover; set => iMinTimeInRecover = value; }
        public string IiMinTimeInRecover { get => iiMinTimeInRecover; set => iiMinTimeInRecover = value; }
        public string IiiMinTimeInRecover { get => iiiMinTimeInRecover; set => iiiMinTimeInRecover = value; }
        public string AvlMinTimeInRecover { get => avlMinTimeInRecover; set => avlMinTimeInRecover = value; }
        public string AvrMinTimeInRecover { get => avrMinTimeInRecover; set => avrMinTimeInRecover = value; }
        public string AvfMinTimeInRecover { get => avfMinTimeInRecover; set => avfMinTimeInRecover = value; }
        public string V1MinTimeInRecover { get => v1MinTimeInRecover; set => v1MinTimeInRecover = value; }
        public string V2MinTimeInRecover { get => v2MinTimeInRecover; set => v2MinTimeInRecover = value; }
        public string V3MinTimeInRecover { get => v3MinTimeInRecover; set => v3MinTimeInRecover = value; }
        public string V4MinTimeInRecover { get => v4MinTimeInRecover; set => v4MinTimeInRecover = value; }
        public string V5MinTimeInRecover { get => v5MinTimeInRecover; set => v5MinTimeInRecover = value; }
        public string V6MinTimeInRecover { get => v6MinTimeInRecover; set => v6MinTimeInRecover = value; }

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
