using System;
using System.Collections.Generic;
using System.Text;

namespace BspUniform1
{
    public class ExportExcelItemRest : IExportExcelItem
    {
        private string name;
        private string startTime;
        private string gender;
        private string age;
        private string height;
        private string weight;

        private string averageHeartRate; //new featrue
        private string savedLimbLeadNum;
        private string savedChestLeadNum;
        private string lowestPeakVoltage;
        private string averageLimbLeadPeakVoltage;
        private string averageChestPeakVoltage;
        private string ratioOfLimbPeakVsChestPeak;

        private string testDuration;
        private string qrsDuration;
        private string maxPower;
        private string postpeakRecoveryHeartRate;
        private string numberOfPositives;
        private string positiveLeads;
        private string numberOfBorderLine;
        private string borderLineLeads;
        private string noiseLeads;
        private string hyperQConclusions;
        private string averageOfAllLeadsMaxVoltage;
        private string sumOfAllLeadMax;
        private string maximumVoltageDifference;

        private string iHfmi;
        private string iWaveform;
        private string iMaxVoltage;//TODO 
        private string iFirstPeakVoltage;
        private string iFirstPeakVoltageTime;
        private string iFirstValleyVoltage;
        private string iFirstValleyVoltageTime;
        private string iSecondPeakVoltage;
        private string iSecondPeakVoltageTime;
        private string iSecondValleyVoltage;
        private string iSecondValleyVoltageTime;
        private string iThirdPeakVoltage;
        private string iThirdPeakVoltageTime;
        private string iThirdValleyVoltage;
        private string iThirdValleyVoltageTime;

        private string iiHfmi;
        private string iiWaveform;
        private string iiMaxVoltage;//TODO 
        private string iiFirstPeakVoltage;
        private string iiFirstPeakVoltageTime;
        private string iiFirstValleyVoltage;
        private string iiFirstValleyVoltageTime;
        private string iiSecondPeakVoltage;
        private string iiSecondPeakVoltageTime;
        private string iiSecondValleyVoltage;
        private string iiSecondValleyVoltageTime;
        private string iiThirdPeakVoltage;
        private string iiThirdPeakVoltageTime;
        private string iiThirdValleyVoltage;
        private string iiThirdValleyVoltageTime;

        private string iiiHfmi;
        private string iiiWaveform;
        private string iiiMaxVoltage;//TODO 
        private string iiiFirstPeakVoltage;
        private string iiiFirstPeakVoltageTime;
        private string iiiFirstValleyVoltage;
        private string iiiFirstValleyVoltageTime;
        private string iiiSecondPeakVoltage;
        private string iiiSecondPeakVoltageTime;
        private string iiiSecondValleyVoltage;
        private string iiiSecondValleyVoltageTime;
        private string iiiThirdPeakVoltage;
        private string iiiThirdPeakVoltageTime;
        private string iiiThirdValleyVoltage;
        private string iiiThirdValleyVoltageTime;

        private string avrHfmi;
        private string avrWaveform;
        private string avrMaxVoltage;//TODO 
        private string avrFirstPeakVoltage;
        private string avrFirstPeakVoltageTime;
        private string avrFirstValleyVoltage;
        private string avrFirstValleyVoltageTime;
        private string avrSecondPeakVoltage;
        private string avrSecondPeakVoltageTime;
        private string avrSecondValleyVoltage;
        private string avrSecondValleyVoltageTime;
        private string avrThirdPeakVoltage;
        private string avrThirdPeakVoltageTime;
        private string avrThirdValleyVoltage;
        private string avrThirdValleyVoltageTime;

        private string avlHfmi;
        private string avlWaveform;
        private string avlMaxVoltage;//TODO 
        private string avlFirstPeakVoltage;
        private string avlFirstPeakVoltageTime;
        private string avlFirstValleyVoltage;
        private string avlFirstValleyVoltageTime;
        private string avlSecondPeakVoltage;
        private string avlSecondPeakVoltageTime;
        private string avlSecondValleyVoltage;
        private string avlSecondValleyVoltageTime;
        private string avlThirdPeakVoltage;
        private string avlThirdPeakVoltageTime;
        private string avlThirdValleyVoltage;
        private string avlThirdValleyVoltageTime;

        private string avfHfmi;
        private string avfWaveform;
        private string avfMaxVoltage;//TODO 
        private string avfFirstPeakVoltage;
        private string avfFirstPeakVoltageTime;
        private string avfFirstValleyVoltage;
        private string avfFirstValleyVoltageTime;
        private string avfSecondPeakVoltage;
        private string avfSecondPeakVoltageTime;
        private string avfSecondValleyVoltage;
        private string avfSecondValleyVoltageTime;
        private string avfThirdPeakVoltage;
        private string avfThirdPeakVoltageTime;
        private string avfThirdValleyVoltage;
        private string avfThirdValleyVoltageTime;

        private string v1Hfmi;
        private string v1Waveform;
        private string v1MaxVoltage;//TODO 
        private string v1FirstPeakVoltage;
        private string v1FirstPeakVoltageTime;
        private string v1FirstValleyVoltage;
        private string v1FirstValleyVoltageTime;
        private string v1SecondPeakVoltage;
        private string v1SecondPeakVoltageTime;
        private string v1SecondValleyVoltage;
        private string v1SecondValleyVoltageTime;
        private string v1ThirdPeakVoltage;
        private string v1ThirdPeakVoltageTime;
        private string v1ThirdValleyVoltage;
        private string v1ThirdValleyVoltageTime;

        private string v2Hfmi;
        private string v2Waveform;
        private string v2MaxVoltage;//TODO 
        private string v2FirstPeakVoltage;
        private string v2FirstPeakVoltageTime;
        private string v2FirstValleyVoltage;
        private string v2FirstValleyVoltageTime;
        private string v2SecondPeakVoltage;
        private string v2SecondPeakVoltageTime;
        private string v2SecondValleyVoltage;
        private string v2SecondValleyVoltageTime;
        private string v2ThirdPeakVoltage;
        private string v2ThirdPeakVoltageTime;
        private string v2ThirdValleyVoltage;
        private string v2ThirdValleyVoltageTime;

        private string v3Hfmi;
        private string v3Waveform;
        private string v3MaxVoltage;//TODO 
        private string v3FirstPeakVoltage;
        private string v3FirstPeakVoltageTime;
        private string v3FirstValleyVoltage;
        private string v3FirstValleyVoltageTime;
        private string v3SecondPeakVoltage;
        private string v3SecondPeakVoltageTime;
        private string v3SecondValleyVoltage;
        private string v3SecondValleyVoltageTime;
        private string v3ThirdPeakVoltage;
        private string v3ThirdPeakVoltageTime;
        private string v3ThirdValleyVoltage;
        private string v3ThirdValleyVoltageTime;

        private string v4Hfmi;
        private string v4Waveform;
        private string v4MaxVoltage;//TODO 
        private string v4FirstPeakVoltage;
        private string v4FirstPeakVoltageTime;
        private string v4FirstValleyVoltage;
        private string v4FirstValleyVoltageTime;
        private string v4SecondPeakVoltage;
        private string v4SecondPeakVoltageTime;
        private string v4SecondValleyVoltage;
        private string v4SecondValleyVoltageTime;
        private string v4ThirdPeakVoltage;
        private string v4ThirdPeakVoltageTime;
        private string v4ThirdValleyVoltage;
        private string v4ThirdValleyVoltageTime;

        private string v5Hfmi;
        private string v5Waveform;
        private string v5MaxVoltage;//TODO 
        private string v5FirstPeakVoltage;
        private string v5FirstPeakVoltageTime;
        private string v5FirstValleyVoltage;
        private string v5FirstValleyVoltageTime;
        private string v5SecondPeakVoltage;
        private string v5SecondPeakVoltageTime;
        private string v5SecondValleyVoltage;
        private string v5SecondValleyVoltageTime;
        private string v5ThirdPeakVoltage;
        private string v5ThirdPeakVoltageTime;
        private string v5ThirdValleyVoltage;
        private string v5ThirdValleyVoltageTime;

        private string v6Hfmi;
        private string v6Waveform;
        private string v6MaxVoltage;//TODO 
        private string v6FirstPeakVoltage;
        private string v6FirstPeakVoltageTime;
        private string v6FirstValleyVoltage;
        private string v6FirstValleyVoltageTime;
        private string v6SecondPeakVoltage;
        private string v6SecondPeakVoltageTime;
        private string v6SecondValleyVoltage;
        private string v6SecondValleyVoltageTime;
        private string v6ThirdPeakVoltage;
        private string v6ThirdPeakVoltageTime;
        private string v6ThirdValleyVoltage;
        private string v6ThirdValleyVoltageTime;

        private string iAverageVoltage;
        private string iiAverageVoltage;
        private string iiiAverageVoltage;
        private string avrAverageVoltage;
        private string avlAverageVoltage;
        private string avfAverageVoltage;
        private string v1AverageVoltage;
        private string v2AverageVoltage;
        private string v3AverageVoltage;
        private string v4AverageVoltage;
        private string v5AverageVoltage;
        private string v6AverageVoltage;

        private string iShadowArea;
        private string iiShadowArea;
        private string iiiShadowArea;
        private string avrShadowArea;
        private string avlShadowArea;
        private string avfShadowArea;
        private string v1ShadowArea;
        private string v2ShadowArea;
        private string v3ShadowArea;
        private string v4ShadowArea;
        private string v5ShadowArea;
        private string v6ShadowArea;

        private string iRazArea;
        private string iiRazArea;
        private string iiiRazArea;
        private string avrRazArea;
        private string avlRazArea;
        private string avfRazArea;
        private string v1RazArea;
        private string v2RazArea;
        private string v3RazArea;
        private string v4RazArea;
        private string v5RazArea;
        private string v6RazArea;

        public ExportExcelItemRest()
        {
        }

        public string Name { get => name; set => name = value; }
        public string Gender { get => gender; set => gender = value; }
        public string Age { get => age; set => age = value; }
        public string Height { get => height; set => height = value; }
        public string Weight { get => weight; set => weight = value; }
        public string TestDuration { get => testDuration; set => testDuration = value; }
        public string QrsDuration { get => qrsDuration; set => qrsDuration = value; }
        public string MaxPower { get => maxPower; set => maxPower = value; }
        public string PostpeakRecoveryHeartRate { get => postpeakRecoveryHeartRate; set => postpeakRecoveryHeartRate = value; }
        public string NumberOfPositives { get => numberOfPositives; set => numberOfPositives = value; }
        public string PositiveLeads { get => positiveLeads; set => positiveLeads = value; }
        public string NumberOfBorderLine { get => numberOfBorderLine; set => numberOfBorderLine = value; }
        public string BorderLineLeads { get => borderLineLeads; set => borderLineLeads = value; }
        public string NoiseLeads { get => noiseLeads; set => noiseLeads = value; }
        public string HyperQConclusions { get => hyperQConclusions; set => hyperQConclusions = value; }
        public string IHfmi { get => iHfmi; set => iHfmi = value; }
        public string IWaveform { get => iWaveform; set => iWaveform = value; }
        public string IVoltage { get => iMaxVoltage; set => iMaxVoltage = value; }
        public string IFirstPeakVoltage { get => iFirstPeakVoltage; set => iFirstPeakVoltage = value; }
        public string IFirstPeakVoltageTime { get => iFirstPeakVoltageTime; set => iFirstPeakVoltageTime = value; }
        public string IFirstValleyVoltage { get => iFirstValleyVoltage; set => iFirstValleyVoltage = value; }
        public string IFirstValleyVoltageTime { get => iFirstValleyVoltageTime; set => iFirstValleyVoltageTime = value; }
        public string ISecondPeakVoltage { get => iSecondPeakVoltage; set => iSecondPeakVoltage = value; }
        public string ISecondPeakVoltageTime { get => iSecondPeakVoltageTime; set => iSecondPeakVoltageTime = value; }
        public string ISecondValleyVoltage { get => iSecondValleyVoltage; set => iSecondValleyVoltage = value; }
        public string ISecondValleyVoltageTime { get => iSecondValleyVoltageTime; set => iSecondValleyVoltageTime = value; }
        public string IThirdPeakVoltage { get => iThirdPeakVoltage; set => iThirdPeakVoltage = value; }
        public string IThirdPeakVoltageTime { get => iThirdPeakVoltageTime; set => iThirdPeakVoltageTime = value; }
        public string IThirdValleyVoltage { get => iThirdValleyVoltage; set => iThirdValleyVoltage = value; }
        public string IThirdValleyVoltageTime { get => iThirdValleyVoltageTime; set => iThirdValleyVoltageTime = value; }
        public string IiHfmi { get => iiHfmi; set => iiHfmi = value; }
        public string IiWaveform { get => iiWaveform; set => iiWaveform = value; }
        public string IiVoltage { get => iiMaxVoltage; set => iiMaxVoltage = value; }
        public string IiFirstPeakVoltage { get => iiFirstPeakVoltage; set => iiFirstPeakVoltage = value; }
        public string IiFirstPeakVoltageTime { get => iiFirstPeakVoltageTime; set => iiFirstPeakVoltageTime = value; }
        public string IiFirstValleyVoltage { get => iiFirstValleyVoltage; set => iiFirstValleyVoltage = value; }
        public string IiFirstValleyVoltageTime { get => iiFirstValleyVoltageTime; set => iiFirstValleyVoltageTime = value; }
        public string IiSecondPeakVoltage { get => iiSecondPeakVoltage; set => iiSecondPeakVoltage = value; }
        public string IiSecondPeakVoltageTime { get => iiSecondPeakVoltageTime; set => iiSecondPeakVoltageTime = value; }
        public string IiSecondValleyVoltage { get => iiSecondValleyVoltage; set => iiSecondValleyVoltage = value; }
        public string IiSecondValleyVoltageTime { get => iiSecondValleyVoltageTime; set => iiSecondValleyVoltageTime = value; }
        public string IiThirdPeakVoltage { get => iiThirdPeakVoltage; set => iiThirdPeakVoltage = value; }
        public string IiThirdPeakVoltageTime { get => iiThirdPeakVoltageTime; set => iiThirdPeakVoltageTime = value; }
        public string IiThirdValleyVoltage { get => iiThirdValleyVoltage; set => iiThirdValleyVoltage = value; }
        public string IiThirdValleyVoltageTime { get => iiThirdValleyVoltageTime; set => iiThirdValleyVoltageTime = value; }
        public string IiiHfmi { get => iiiHfmi; set => iiiHfmi = value; }
        public string IiiWaveform { get => iiiWaveform; set => iiiWaveform = value; }
        public string IiiVoltage { get => iiiMaxVoltage; set => iiiMaxVoltage = value; }
        public string IiiFirstPeakVoltage { get => iiiFirstPeakVoltage; set => iiiFirstPeakVoltage = value; }
        public string IiiFirstPeakVoltageTime { get => iiiFirstPeakVoltageTime; set => iiiFirstPeakVoltageTime = value; }
        public string IiiFirstValleyVoltage { get => iiiFirstValleyVoltage; set => iiiFirstValleyVoltage = value; }
        public string IiiFirstValleyVoltageTime { get => iiiFirstValleyVoltageTime; set => iiiFirstValleyVoltageTime = value; }
        public string IiiSecondPeakVoltage { get => iiiSecondPeakVoltage; set => iiiSecondPeakVoltage = value; }
        public string IiiSecondPeakVoltageTime { get => iiiSecondPeakVoltageTime; set => iiiSecondPeakVoltageTime = value; }
        public string IiiSecondValleyVoltage { get => iiiSecondValleyVoltage; set => iiiSecondValleyVoltage = value; }
        public string IiiSecondValleyVoltageTime { get => iiiSecondValleyVoltageTime; set => iiiSecondValleyVoltageTime = value; }
        public string IiiThirdPeakVoltage { get => iiiThirdPeakVoltage; set => iiiThirdPeakVoltage = value; }
        public string IiiThirdPeakVoltageTime { get => iiiThirdPeakVoltageTime; set => iiiThirdPeakVoltageTime = value; }
        public string IiiThirdValleyVoltage { get => iiiThirdValleyVoltage; set => iiiThirdValleyVoltage = value; }
        public string IiiThirdValleyVoltageTime { get => iiiThirdValleyVoltageTime; set => iiiThirdValleyVoltageTime = value; }
        public string AvrHfmi { get => avrHfmi; set => avrHfmi = value; }
        public string AvrWaveform { get => avrWaveform; set => avrWaveform = value; }
        public string AvrVoltage { get => avrMaxVoltage; set => avrMaxVoltage = value; }
        public string AvrFirstPeakVoltage { get => avrFirstPeakVoltage; set => avrFirstPeakVoltage = value; }
        public string AvrFirstPeakVoltageTime { get => avrFirstPeakVoltageTime; set => avrFirstPeakVoltageTime = value; }
        public string AvrFirstValleyVoltage { get => avrFirstValleyVoltage; set => avrFirstValleyVoltage = value; }
        public string AvrFirstValleyVoltageTime { get => avrFirstValleyVoltageTime; set => avrFirstValleyVoltageTime = value; }
        public string AvrSecondPeakVoltage { get => avrSecondPeakVoltage; set => avrSecondPeakVoltage = value; }
        public string AvrSecondPeakVoltageTime { get => avrSecondPeakVoltageTime; set => avrSecondPeakVoltageTime = value; }
        public string AvrSecondValleyVoltage { get => avrSecondValleyVoltage; set => avrSecondValleyVoltage = value; }
        public string AvrSecondValleyVoltageTime { get => avrSecondValleyVoltageTime; set => avrSecondValleyVoltageTime = value; }
        public string AvrThirdPeakVoltage { get => avrThirdPeakVoltage; set => avrThirdPeakVoltage = value; }
        public string AvrThirdPeakVoltageTime { get => avrThirdPeakVoltageTime; set => avrThirdPeakVoltageTime = value; }
        public string AvrThirdValleyVoltage { get => avrThirdValleyVoltage; set => avrThirdValleyVoltage = value; }
        public string AvrThirdValleyVoltageTime { get => avrThirdValleyVoltageTime; set => avrThirdValleyVoltageTime = value; }
        public string AvlHfmi { get => avlHfmi; set => avlHfmi = value; }
        public string AvlWaveform { get => avlWaveform; set => avlWaveform = value; }
        public string AvlVoltage { get => avlMaxVoltage; set => avlMaxVoltage = value; }
        public string AvlFirstPeakVoltage { get => avlFirstPeakVoltage; set => avlFirstPeakVoltage = value; }
        public string AvlFirstPeakVoltageTime { get => avlFirstPeakVoltageTime; set => avlFirstPeakVoltageTime = value; }
        public string AvlFirstValleyVoltage { get => avlFirstValleyVoltage; set => avlFirstValleyVoltage = value; }
        public string AvlFirstValleyVoltageTime { get => avlFirstValleyVoltageTime; set => avlFirstValleyVoltageTime = value; }
        public string AvlSecondPeakVoltage { get => avlSecondPeakVoltage; set => avlSecondPeakVoltage = value; }
        public string AvlSecondPeakVoltageTime { get => avlSecondPeakVoltageTime; set => avlSecondPeakVoltageTime = value; }
        public string AvlSecondValleyVoltage { get => avlSecondValleyVoltage; set => avlSecondValleyVoltage = value; }
        public string AvlSecondValleyVoltageTime { get => avlSecondValleyVoltageTime; set => avlSecondValleyVoltageTime = value; }
        public string AvlThirdPeakVoltage { get => avlThirdPeakVoltage; set => avlThirdPeakVoltage = value; }
        public string AvlThirdPeakVoltageTime { get => avlThirdPeakVoltageTime; set => avlThirdPeakVoltageTime = value; }
        public string AvlThirdValleyVoltage { get => avlThirdValleyVoltage; set => avlThirdValleyVoltage = value; }
        public string AvlThirdValleyVoltageTime { get => avlThirdValleyVoltageTime; set => avlThirdValleyVoltageTime = value; }
        public string AvfHfmi { get => avfHfmi; set => avfHfmi = value; }
        public string AvfWaveform { get => avfWaveform; set => avfWaveform = value; }
        public string AvfVoltage { get => avfMaxVoltage; set => avfMaxVoltage = value; }
        public string AvfFirstPeakVoltage { get => avfFirstPeakVoltage; set => avfFirstPeakVoltage = value; }
        public string AvfFirstPeakVoltageTime { get => avfFirstPeakVoltageTime; set => avfFirstPeakVoltageTime = value; }
        public string AvfFirstValleyVoltage { get => avfFirstValleyVoltage; set => avfFirstValleyVoltage = value; }
        public string AvfFirstValleyVoltageTime { get => avfFirstValleyVoltageTime; set => avfFirstValleyVoltageTime = value; }
        public string AvfSecondPeakVoltage { get => avfSecondPeakVoltage; set => avfSecondPeakVoltage = value; }
        public string AvfSecondPeakVoltageTime { get => avfSecondPeakVoltageTime; set => avfSecondPeakVoltageTime = value; }
        public string AvfSecondValleyVoltage { get => avfSecondValleyVoltage; set => avfSecondValleyVoltage = value; }
        public string AvfSecondValleyVoltageTime { get => avfSecondValleyVoltageTime; set => avfSecondValleyVoltageTime = value; }
        public string AvfThirdPeakVoltage { get => avfThirdPeakVoltage; set => avfThirdPeakVoltage = value; }
        public string AvfThirdPeakVoltageTime { get => avfThirdPeakVoltageTime; set => avfThirdPeakVoltageTime = value; }
        public string AvfThirdValleyVoltage { get => avfThirdValleyVoltage; set => avfThirdValleyVoltage = value; }
        public string AvfThirdValleyVoltageTime { get => avfThirdValleyVoltageTime; set => avfThirdValleyVoltageTime = value; }
        public string V1Hfmi { get => v1Hfmi; set => v1Hfmi = value; }
        public string V1Waveform { get => v1Waveform; set => v1Waveform = value; }
        public string V1Voltage { get => v1MaxVoltage; set => v1MaxVoltage = value; }
        public string V1FirstPeakVoltage { get => v1FirstPeakVoltage; set => v1FirstPeakVoltage = value; }
        public string V1FirstPeakVoltageTime { get => v1FirstPeakVoltageTime; set => v1FirstPeakVoltageTime = value; }
        public string V1FirstValleyVoltage { get => v1FirstValleyVoltage; set => v1FirstValleyVoltage = value; }
        public string V1FirstValleyVoltageTime { get => v1FirstValleyVoltageTime; set => v1FirstValleyVoltageTime = value; }
        public string V1SecondPeakVoltage { get => v1SecondPeakVoltage; set => v1SecondPeakVoltage = value; }
        public string V1SecondPeakVoltageTime { get => v1SecondPeakVoltageTime; set => v1SecondPeakVoltageTime = value; }
        public string V1SecondValleyVoltage { get => v1SecondValleyVoltage; set => v1SecondValleyVoltage = value; }
        public string V1SecondValleyVoltageTime { get => v1SecondValleyVoltageTime; set => v1SecondValleyVoltageTime = value; }
        public string V1ThirdPeakVoltage { get => v1ThirdPeakVoltage; set => v1ThirdPeakVoltage = value; }
        public string V1ThirdPeakVoltageTime { get => v1ThirdPeakVoltageTime; set => v1ThirdPeakVoltageTime = value; }
        public string V1ThirdValleyVoltage { get => v1ThirdValleyVoltage; set => v1ThirdValleyVoltage = value; }
        public string V1ThirdValleyVoltageTime { get => v1ThirdValleyVoltageTime; set => v1ThirdValleyVoltageTime = value; }
        public string V2Hfmi { get => v2Hfmi; set => v2Hfmi = value; }
        public string V2Waveform { get => v2Waveform; set => v2Waveform = value; }
        public string V2Voltage { get => v2MaxVoltage; set => v2MaxVoltage = value; }
        public string V2FirstPeakVoltage { get => v2FirstPeakVoltage; set => v2FirstPeakVoltage = value; }
        public string V2FirstPeakVoltageTime { get => v2FirstPeakVoltageTime; set => v2FirstPeakVoltageTime = value; }
        public string V2FirstValleyVoltage { get => v2FirstValleyVoltage; set => v2FirstValleyVoltage = value; }
        public string V2FirstValleyVoltageTime { get => v2FirstValleyVoltageTime; set => v2FirstValleyVoltageTime = value; }
        public string V2SecondPeakVoltage { get => v2SecondPeakVoltage; set => v2SecondPeakVoltage = value; }
        public string V2SecondPeakVoltageTime { get => v2SecondPeakVoltageTime; set => v2SecondPeakVoltageTime = value; }
        public string V2SecondValleyVoltage { get => v2SecondValleyVoltage; set => v2SecondValleyVoltage = value; }
        public string V2SecondValleyVoltageTime { get => v2SecondValleyVoltageTime; set => v2SecondValleyVoltageTime = value; }
        public string V2ThirdPeakVoltage { get => v2ThirdPeakVoltage; set => v2ThirdPeakVoltage = value; }
        public string V2ThirdPeakVoltageTime { get => v2ThirdPeakVoltageTime; set => v2ThirdPeakVoltageTime = value; }
        public string V2ThirdValleyVoltage { get => v2ThirdValleyVoltage; set => v2ThirdValleyVoltage = value; }
        public string V2ThirdValleyVoltageTime { get => v2ThirdValleyVoltageTime; set => v2ThirdValleyVoltageTime = value; }
        public string V3Hfmi { get => v3Hfmi; set => v3Hfmi = value; }
        public string V3Waveform { get => v3Waveform; set => v3Waveform = value; }
        public string V3Voltage { get => v3MaxVoltage; set => v3MaxVoltage = value; }
        public string V3FirstPeakVoltage { get => v3FirstPeakVoltage; set => v3FirstPeakVoltage = value; }
        public string V3FirstPeakVoltageTime { get => v3FirstPeakVoltageTime; set => v3FirstPeakVoltageTime = value; }
        public string V3FirstValleyVoltage { get => v3FirstValleyVoltage; set => v3FirstValleyVoltage = value; }
        public string V3FirstValleyVoltageTime { get => v3FirstValleyVoltageTime; set => v3FirstValleyVoltageTime = value; }
        public string V3SecondPeakVoltage { get => v3SecondPeakVoltage; set => v3SecondPeakVoltage = value; }
        public string V3SecondPeakVoltageTime { get => v3SecondPeakVoltageTime; set => v3SecondPeakVoltageTime = value; }
        public string V3SecondValleyVoltage { get => v3SecondValleyVoltage; set => v3SecondValleyVoltage = value; }
        public string V3SecondValleyVoltageTime { get => v3SecondValleyVoltageTime; set => v3SecondValleyVoltageTime = value; }
        public string V3ThirdPeakVoltage { get => v3ThirdPeakVoltage; set => v3ThirdPeakVoltage = value; }
        public string V3ThirdPeakVoltageTime { get => v3ThirdPeakVoltageTime; set => v3ThirdPeakVoltageTime = value; }
        public string V3ThirdValleyVoltage { get => v3ThirdValleyVoltage; set => v3ThirdValleyVoltage = value; }
        public string V3ThirdValleyVoltageTime { get => v3ThirdValleyVoltageTime; set => v3ThirdValleyVoltageTime = value; }
        public string V4Hfmi { get => v4Hfmi; set => v4Hfmi = value; }
        public string V4Waveform { get => v4Waveform; set => v4Waveform = value; }
        public string V4Voltage { get => v4MaxVoltage; set => v4MaxVoltage = value; }
        public string V4FirstPeakVoltage { get => v4FirstPeakVoltage; set => v4FirstPeakVoltage = value; }
        public string V4FirstPeakVoltageTime { get => v4FirstPeakVoltageTime; set => v4FirstPeakVoltageTime = value; }
        public string V4FirstValleyVoltage { get => v4FirstValleyVoltage; set => v4FirstValleyVoltage = value; }
        public string V4FirstValleyVoltageTime { get => v4FirstValleyVoltageTime; set => v4FirstValleyVoltageTime = value; }
        public string V4SecondPeakVoltage { get => v4SecondPeakVoltage; set => v4SecondPeakVoltage = value; }
        public string V4SecondPeakVoltageTime { get => v4SecondPeakVoltageTime; set => v4SecondPeakVoltageTime = value; }
        public string V4SecondValleyVoltage { get => v4SecondValleyVoltage; set => v4SecondValleyVoltage = value; }
        public string V4SecondValleyVoltageTime { get => v4SecondValleyVoltageTime; set => v4SecondValleyVoltageTime = value; }
        public string V4ThirdPeakVoltage { get => v4ThirdPeakVoltage; set => v4ThirdPeakVoltage = value; }
        public string V4ThirdPeakVoltageTime { get => v4ThirdPeakVoltageTime; set => v4ThirdPeakVoltageTime = value; }
        public string V4ThirdValleyVoltage { get => v4ThirdValleyVoltage; set => v4ThirdValleyVoltage = value; }
        public string V4ThirdValleyVoltageTime { get => v4ThirdValleyVoltageTime; set => v4ThirdValleyVoltageTime = value; }
        public string V5Hfmi { get => v5Hfmi; set => v5Hfmi = value; }
        public string V5Waveform { get => v5Waveform; set => v5Waveform = value; }
        public string V5Voltage { get => v5MaxVoltage; set => v5MaxVoltage = value; }
        public string V5FirstPeakVoltage { get => v5FirstPeakVoltage; set => v5FirstPeakVoltage = value; }
        public string V5FirstPeakVoltageTime { get => v5FirstPeakVoltageTime; set => v5FirstPeakVoltageTime = value; }
        public string V5FirstValleyVoltage { get => v5FirstValleyVoltage; set => v5FirstValleyVoltage = value; }
        public string V5FirstValleyVoltageTime { get => v5FirstValleyVoltageTime; set => v5FirstValleyVoltageTime = value; }
        public string V5SecondPeakVoltage { get => v5SecondPeakVoltage; set => v5SecondPeakVoltage = value; }
        public string V5SecondPeakVoltageTime { get => v5SecondPeakVoltageTime; set => v5SecondPeakVoltageTime = value; }
        public string V5SecondValleyVoltage { get => v5SecondValleyVoltage; set => v5SecondValleyVoltage = value; }
        public string V5SecondValleyVoltageTime { get => v5SecondValleyVoltageTime; set => v5SecondValleyVoltageTime = value; }
        public string V5ThirdPeakVoltage { get => v5ThirdPeakVoltage; set => v5ThirdPeakVoltage = value; }
        public string V5ThirdPeakVoltageTime { get => v5ThirdPeakVoltageTime; set => v5ThirdPeakVoltageTime = value; }
        public string V5ThirdValleyVoltage { get => v5ThirdValleyVoltage; set => v5ThirdValleyVoltage = value; }
        public string V5ThirdValleyVoltageTime { get => v5ThirdValleyVoltageTime; set => v5ThirdValleyVoltageTime = value; }
        public string V6Hfmi { get => v6Hfmi; set => v6Hfmi = value; }
        public string V6Waveform { get => v6Waveform; set => v6Waveform = value; }
        public string V6Voltage { get => v6MaxVoltage; set => v6MaxVoltage = value; }
        public string V6FirstPeakVoltage { get => v6FirstPeakVoltage; set => v6FirstPeakVoltage = value; }
        public string V6FirstPeakVoltageTime { get => v6FirstPeakVoltageTime; set => v6FirstPeakVoltageTime = value; }
        public string V6FirstValleyVoltage { get => v6FirstValleyVoltage; set => v6FirstValleyVoltage = value; }
        public string V6FirstValleyVoltageTime { get => v6FirstValleyVoltageTime; set => v6FirstValleyVoltageTime = value; }
        public string V6SecondPeakVoltage { get => v6SecondPeakVoltage; set => v6SecondPeakVoltage = value; }
        public string V6SecondPeakVoltageTime { get => v6SecondPeakVoltageTime; set => v6SecondPeakVoltageTime = value; }
        public string V6SecondValleyVoltage { get => v6SecondValleyVoltage; set => v6SecondValleyVoltage = value; }
        public string V6SecondValleyVoltageTime { get => v6SecondValleyVoltageTime; set => v6SecondValleyVoltageTime = value; }
        public string V6ThirdPeakVoltage { get => v6ThirdPeakVoltage; set => v6ThirdPeakVoltage = value; }
        public string V6ThirdPeakVoltageTime { get => v6ThirdPeakVoltageTime; set => v6ThirdPeakVoltageTime = value; }
        public string V6ThirdValleyVoltage { get => v6ThirdValleyVoltage; set => v6ThirdValleyVoltage = value; }
        public string V6ThirdValleyVoltageTime { get => v6ThirdValleyVoltageTime; set => v6ThirdValleyVoltageTime = value; }
        public string AverageOfAllLeadsMaxVoltage { get => averageOfAllLeadsMaxVoltage; set => averageOfAllLeadsMaxVoltage = value; }
        public string SumOfAllLeadMax { get => sumOfAllLeadMax; set => sumOfAllLeadMax = value; }
        public string MaximumVoltageDifference { get => maximumVoltageDifference; set => maximumVoltageDifference = value; }
        public string StartTime { get => startTime; set => startTime = value; }
        public string IAverageVoltage { get => iAverageVoltage; set => iAverageVoltage = value; }
        public string IiAverageVoltage { get => iiAverageVoltage; set => iiAverageVoltage = value; }
        public string IiiAverageVoltage { get => iiiAverageVoltage; set => iiiAverageVoltage = value; }
        public string AvrAverageVoltage { get => avrAverageVoltage; set => avrAverageVoltage = value; }
        public string AvlAverageVoltage { get => avlAverageVoltage; set => avlAverageVoltage = value; }
        public string AvfAverageVoltage { get => avfAverageVoltage; set => avfAverageVoltage = value; }
        public string V1AverageVoltage { get => v1AverageVoltage; set => v1AverageVoltage = value; }
        public string V2AverageVoltage { get => v2AverageVoltage; set => v2AverageVoltage = value; }
        public string V3AverageVoltage { get => v3AverageVoltage; set => v3AverageVoltage = value; }
        public string V4AverageVoltage { get => v4AverageVoltage; set => v4AverageVoltage = value; }
        public string V5AverageVoltage { get => v5AverageVoltage; set => v5AverageVoltage = value; }
        public string V6AverageVoltage { get => v6AverageVoltage; set => v6AverageVoltage = value; }
        public string IShadowArea { get => iShadowArea; set => iShadowArea = value; }
        public string IiShadowArea { get => iiShadowArea; set => iiShadowArea = value; }
        public string IiiShadowArea { get => iiiShadowArea; set => iiiShadowArea = value; }
        public string AvrShadowArea { get => avrShadowArea; set => avrShadowArea = value; }
        public string AvlShadowArea { get => avlShadowArea; set => avlShadowArea = value; }
        public string AvfShadowArea { get => avfShadowArea; set => avfShadowArea = value; }
        public string V1ShadowArea { get => v1ShadowArea; set => v1ShadowArea = value; }
        public string V2ShadowArea { get => v2ShadowArea; set => v2ShadowArea = value; }
        public string V3ShadowArea { get => v3ShadowArea; set => v3ShadowArea = value; }
        public string V4ShadowArea { get => v4ShadowArea; set => v4ShadowArea = value; }
        public string V5ShadowArea { get => v5ShadowArea; set => v5ShadowArea = value; }
        public string V6ShadowArea { get => v6ShadowArea; set => v6ShadowArea = value; }
        public string IRazArea { get => iRazArea; set => iRazArea = value; }
        public string IiRazArea { get => iiRazArea; set => iiRazArea = value; }
        public string IiiRazArea { get => iiiRazArea; set => iiiRazArea = value; }
        public string AvrRazArea { get => avrRazArea; set => avrRazArea = value; }
        public string AvlRazArea { get => avlRazArea; set => avlRazArea = value; }
        public string AvfRazArea { get => avfRazArea; set => avfRazArea = value; }
        public string V1RazArea { get => v1RazArea; set => v1RazArea = value; }
        public string V2RazArea { get => v2RazArea; set => v2RazArea = value; }
        public string V3RazArea { get => v3RazArea; set => v3RazArea = value; }
        public string V4RazArea { get => v4RazArea; set => v4RazArea = value; }
        public string V5RazArea { get => v5RazArea; set => v5RazArea = value; }
        public string V6RazArea { get => v6RazArea; set => v6RazArea = value; }
        public string AverageHeartRate { get => averageHeartRate; set => averageHeartRate = value; }
        public string SavedLimbLeadNum { get => savedLimbLeadNum; set => savedLimbLeadNum = value; }
        public string SavedChestLeadNum { get => savedChestLeadNum; set => savedChestLeadNum = value; }
        public string LowestPeakVoltage { get => lowestPeakVoltage; set => lowestPeakVoltage = value; }
        public string AverageLimbLeadPeakVoltage { get => averageLimbLeadPeakVoltage; set => averageLimbLeadPeakVoltage = value; }
        public string AverageChestPeakVoltage { get => averageChestPeakVoltage; set => averageChestPeakVoltage = value; }
        public string RatioOfLimbPeakVsChestPeak { get => ratioOfLimbPeakVsChestPeak; set => ratioOfLimbPeakVsChestPeak = value; }

        public ECG_TYPE getEcgType()
        {
            return ECG_TYPE.REST;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public string getAverageOfMaxVoltageOfAllLeads() { return averageOfAllLeadsMaxVoltage; }

        public string getAverageOfMaxVoltageOfLimbLeads()
        {
            double temp = parseStringtoDoubleMuteErrors(this.iMaxVoltage) +
            parseStringtoDoubleMuteErrors(this.iiMaxVoltage) +
            parseStringtoDoubleMuteErrors(this.iiiMaxVoltage) +
            parseStringtoDoubleMuteErrors(this.avfMaxVoltage) +
            parseStringtoDoubleMuteErrors(this.avrMaxVoltage) +
            parseStringtoDoubleMuteErrors(this.avlMaxVoltage);
            
            return Math.Round(temp / 6, 2) + "";
        }

        public string getAverageOfMaxVoltageOfChestLeads()
        {
            double temp = parseStringtoDoubleMuteErrors(this.v1MaxVoltage) +
            parseStringtoDoubleMuteErrors(this.v2MaxVoltage) +
            parseStringtoDoubleMuteErrors(this.v3MaxVoltage) +
            parseStringtoDoubleMuteErrors(this.v4MaxVoltage) +
            parseStringtoDoubleMuteErrors(this.v5MaxVoltage) +
            parseStringtoDoubleMuteErrors(this.v6MaxVoltage);
            return Math.Round(temp / 6, 2) + "";
        }

        private double parseStringtoDoubleMuteErrors(string value)
        {
            try
            {
                return Double.Parse(value);
            }
            catch (Exception e)
            {
                return 0;
            }
        }
    }
}
