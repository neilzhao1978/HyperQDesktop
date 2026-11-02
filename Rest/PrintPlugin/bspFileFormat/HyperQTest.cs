using BspUniform1.bspFileFormat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using NPOI;
using NPOI.SS.UserModel;
using NPOI.SS.Formula.Functions;
using EnumsNET;
using NPOI.HPSF;
using NPOI.Util;
using System.Net;

namespace BspUniform1
{
    // 注意: 生成的代码可能至少需要 .NET Framework 4.5 或 .NET Core/Standard 2.0。
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class HyperQTest
    {

        private HyperQTestAnalysisTestInfos analysisTestInfosField;

        private HyperQTestPatientInfos patientInfosField;

        private HyperQTestClinicInfos clinicInfosField;

        private HyperQTestHQTrends hQTrendsField;

        private HyperQTestHRTrends hRTrendsField;

        private HyperQTestLongAveECGDatas longAveECGDatasField;

        private HyperQTestStressTestHistorys stressTestHistorysField;

        private HyperQTestLeadResult[] leadResultsField;

        private HyperQTestExerciseEcgs exerciseEcgsField;

        public void FillLeadResultForOldVersion ()
        {
            leadResultsField = new HyperQTestLeadResult[12];
            // travel lead names
            foreach (var leadName in Enums.GetMembers<LeadName>())
            {
                HyperQTestLeadResult leadResult = new HyperQTestLeadResult();
                leadResult.Name = new HyperQTestLeadResultName();
                leadResult.Name.type = "String";
                leadResult.Name.val = leadName.Name;

                leadResult.SignalQuality = new HyperQTestLeadResultSignalQuality();
                leadResult.SignalQuality.type = "FLOAT";
                leadResult.SignalQuality.val = ((decimal)0.9f);//getNoiseLevel(leadName.Value)

                leadResult.AbsDecrease = new HyperQTestLeadResultAbsDecrease();
                leadResult.AbsDecrease.type = "FLOAT";
                leadResult.AbsDecrease.val = this.calcAbsDecrease(leadName.Value);

                leadResult.RelDecrease = new HyperQTestLeadResultRelDecrease();
                leadResult.RelDecrease.type = "FLOAT";
                leadResult.RelDecrease.val = this.calcRelDecrease(leadName.Value);

                leadResultsField[leadName.ToInt32()] = leadResult;
            }
            return;
        }

        private float getNoiseLevel(LeadName leadName)
        {
            var noises = this.getHQNoiseData(leadName).Where(x => x > 0.01).ToList();
            return noises.Average();
        }

        private float getMinValue(LeadName leadName)
        {
            return getWholeRange(leadName).Min(t=>(t>0.01f)?t:float.MaxValue);
        }

        private List<float> getWholeRange(LeadName leadName)
        {
            List<float> wholeRange = getCurve(leadName);
            return wholeRange;
        }

        public int getMinTimeInWholeRange(LeadName leadName)
        {
            List<float> wholeRange = getWholeRange(leadName);
            float minValue = wholeRange.Min(t => (t > 0.01f) ? t : float.MaxValue);
            return searchPlace(wholeRange, minValue) * 10; 
        }

        public int getMaxTimeInWholeRange(LeadName leadName)
        {
            List<float> wholeRange = getWholeRange(leadName);
            float maxValue = wholeRange.Max();
            return searchPlace(wholeRange, maxValue) * 10;
        }

        private int searchPlace(List<float> findList, float findValue)
        {
            int place = findList.FindLastIndex(x => x == findValue);
            return place;
        }

        private int getWholeTestDuration()
        {
            DateTime begin = DateTime.Parse(this.AnalysisTestInfos.AnalysisTestInfo.StartTime.val);
            DateTime end = DateTime.Parse(this.AnalysisTestInfos.AnalysisTestInfo.EndTime.val);
            TimeSpan timeSpan = end - begin;
            return ((int)timeSpan.TotalSeconds);
        }

        private float getMaxValue(LeadName leadName)
        {
            List<float> maxRoiRange = getWholeRange(leadName);
            return maxRoiRange.Max();
        }

        public string getMaxValueInWholeRange(LeadName leadName)
        {
            return string.Format("{0:f2}", getMaxValue(leadName));
            
        }
        public string getMinValueInWholeRange(LeadName leadName)
        {
            float min = getWholeRange(leadName).Min(t => (t > 0.01f) ? t : float.MaxValue);
            return string.Format("{0:f2}", min);
        }

        public string getMinValueFirstInRoi(LeadName leadName)
        {
            List<float> roiRange = getWholeRange(leadName);
            var minValue = roiRange.Min();
            return string.Format("{0:f2}", minValue);
        }

        public string getMaxValueBeforMinInRoi(LeadName leadName)
        {
            List<float> roiRange = getWholeRange(leadName);
            var minValue = roiRange.Min();
            int place = searchPlace(roiRange, minValue);
            var temp = roiRange.GetRange(0, place + 1);
            if (temp.Count == 0)
            {
                return string.Format("{0:f2}", 0.00f);
            }
            float max = temp.Max();
            return string.Format("{0:f2}", max);
        }

        private int getPositionOfMaxValue(List<float> f)
        {
            float max = f.Max();
            return f.FindIndex(x => x == max);
        }
        
        private float calcAbsDecrease(LeadName leadName)
        {
            return getMaxValue(leadName) - getMinValue(leadName);
        }

        private float calcRelDecrease(LeadName leadName)
        {
            //calc the relative decrease percentage
            return calcAbsDecrease(leadName) / getMaxValue(leadName) * 100f;
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfos AnalysisTestInfos
        {
            get
            {
                return this.analysisTestInfosField;
            }
            set
            {
                this.analysisTestInfosField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfos PatientInfos
        {
            get
            {
                return this.patientInfosField;
            }
            set
            {
                this.patientInfosField = value;
            }
        }

        /// <remarks/>
        public HyperQTestClinicInfos ClinicInfos
        {
            get
            {
                return this.clinicInfosField;
            }
            set
            {
                this.clinicInfosField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrends HQTrends
        {
            get
            {
                return this.hQTrendsField;
            }
            set
            {
                this.hQTrendsField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHRTrends HRTrends
        {
            get
            {
                return this.hRTrendsField;
            }
            set
            {
                this.hRTrendsField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLongAveECGDatas LongAveECGDatas
        {
            get
            {
                return this.longAveECGDatasField;
            }
            set
            {
                this.longAveECGDatasField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorys StressTestHistorys
        {
            get
            {
                return this.stressTestHistorysField;
            }
            set
            {
                this.stressTestHistorysField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("LeadResult", IsNullable = false)]
        public HyperQTestLeadResult[] LeadResults
        {
            get
            {
                return this.leadResultsField;
            }
            set
            {
                this.leadResultsField = value;
            }
        }

        /// <remarks/>
        public HyperQTestExerciseEcgs ExerciseEcgs
        {
            get
            {
                return this.exerciseEcgsField;
            }
            set
            {
                this.exerciseEcgsField = value;
            }
        }

        private string intString(float f, int deci = 0 )
        {
            if(deci == 0)
            {
                f = (float)Math.Round(f);
                return string.Format("{0:f0}", f);

            }
            return string.Format("{0:f2}", f);
        }
        public string getMaxHeartRate()
        {
            List<float> floats = longString2Floats(this.hRTrendsField.HRTrend.ValData.val);
            floats.Sort();
            float maxValue = floats[floats.Count - 1];
            double temp = Math.Floor((double)maxValue);
            return intString((float)temp); 
        }

        public List<float> getHeartRateCurve()
        {
            return longString2Floats(this.hRTrendsField.HRTrend.ValData.val);
        } 

        public string getMaxHeartRatePercentage(int age)
        {
            int percentage = getHrPercentage(age);
            return intString(percentage, 2) + "%";
        }

        private int getHrPercentage(int age)
        {
            List<float> hrFloats = longString2Floats(this.hRTrendsField.HRTrend.ValData.val);
            hrFloats.Sort();
            float maxValue = hrFloats[hrFloats.Count - 1];
            double temp = Math.Floor((double)maxValue);
            int percentage = (int)(temp / getTargetHr(age) * 100.0);
            return percentage;
        }

        public string getQrsDuration()
        {
            
            int qrsDuration = this.analysisTestInfosField.AnalysisTestInfo.QRSPos2.val- this.analysisTestInfosField.AnalysisTestInfo.QRSPos1.val;
            return qrsDuration.ToString();
        }
        private int DEFAULT_START_RECOVERY_TIME = 60 * 9;

        public string getPostpeakRecoveryHeartRate()
        {
            int startRecoveryPoint = this.analysisTestInfosField.AnalysisTestInfo.StartRecovery.val;
            if(startRecoveryPoint <=0)
            {
                startRecoveryPoint = DEFAULT_START_RECOVERY_TIME;
            }
            ushort arrayPoint = (ushort)(startRecoveryPoint / 10);
            List<float> hrFloats = longString2Floats(this.hRTrendsField.HRTrend.ValData.val);
            hrFloats.RemoveRange(0, arrayPoint - 1);
            hrFloats.Sort();
            float maxValue = hrFloats[hrFloats.Count - 1];
            return intString(maxValue);
        }

        public string getAverageRestHeartRate()
        {
            int startStressPoint = this.analysisTestInfosField.AnalysisTestInfo.StartStress.val;
            if (startStressPoint <= 0)
            {
                startStressPoint = DEFAULT_START_STRESS_TIME;
            }
            ushort arrayPoint = (ushort)(startStressPoint / 10);
            List<float> hrFloats = longString2Floats(this.hRTrendsField.HRTrend.ValData.val);
            var hrFloatsSub = hrFloats.GetRange(0, arrayPoint);

            List<float> cleanedFloats = new List<float>(hrFloatsSub.Count());
            // travel list hrFloats

            foreach (float f in hrFloatsSub)
            {
                if(f > float.Epsilon)
                {
                    cleanedFloats.Add(f);
                }
            }
            if(cleanedFloats.Count == 0)
            {
                var firstNonZero = hrFloats.Find(p => p > float.Epsilon);
                return intString(firstNonZero);
            }

            float averageValue = cleanedFloats.Average();
            return intString(averageValue);
        }

        public string getNumberOfPositives()
        {
            int length = this.leadResultsField.Length;
            int number = 0;
            for(int i=0;i <length; i++)
            {
                if (isPositiveLead(this.leadResultsField[i]))
                {
                    number ++;
                }
            }
            return number.ToString();
        }

        public bool IsPositiveLead(LeadName leadName)
        {
            return isPositiveLead(this.leadResultsField[(int)leadName]);
        }

        public bool IsNoiseLead(LeadName leadName)
        {
            return isNoiseLead(this.leadResultsField[(int)leadName]);
        }

        public string getNumberOfNoise()
        {
            int length = this.leadResultsField.Length;
            int number = 0;
            for (int i = 0; i < length; i++)
            {
                if (isNoiseLead(this.leadResultsField[i]))
                {
                    number++;
                }
            }
            return number.ToString();
        }

        public string getNumberOfBorders()
        {
            int length = this.leadResultsField.Length;
            int number = 0;
            for (int i = 0; i < length; i++)
            {
                if (isBorderLead(this.leadResultsField[i]))
                {
                    number++;
                }
            }
            return number.ToString();
        }

        public bool IsBorderLead(LeadName leadName)
        {
            return isBorderLead(this.leadResultsField[(int)leadName]);
        }

        private int getAbsReductionThr()
        {
            if(this.stressTestHistorysField.StressTestHistory.AbsReductionThr == null)
            {
                return this.stressTestHistorysField.StressTestHistory.AbsReduction.val;
            }
            return this.stressTestHistorysField.StressTestHistory.AbsReductionThr.val;
        }

        private int getRelReductionThr()
        {

            if (this.stressTestHistorysField.StressTestHistory.RelReductionThr == null)
            {
                return this.stressTestHistorysField.StressTestHistory.RelReduction.val;
            }
            return this.stressTestHistorysField.StressTestHistory.RelReductionThr.val;
        }


        private int hrPercentageThreshold = 84;
        private int ageThreshold = 45;

        private int relativeReductionThresholdForOldHit = 50;
        private int relativeReductionThresholdForOldNotHit = 40;
        private int relativeReductionThresholdForYoungHit = 55;
        private int relativeReductionThresholdForYoungNotHit = 50;

        private int getRelativeReductionThreshold(int age, int hrPercentage)
        {
            bool thresholdForOldHit = (age >= ageThreshold) && (hrPercentage >= hrPercentageThreshold);
            if(thresholdForOldHit)
            {
                return relativeReductionThresholdForOldHit;
            }
            bool thresholdForOldNotHit = (age >= ageThreshold) && (hrPercentage < hrPercentageThreshold);
            if (thresholdForOldNotHit)
            {
                return relativeReductionThresholdForOldNotHit;
            }

            bool thresholdForYoungHit = (age < ageThreshold) && (hrPercentage >= hrPercentageThreshold);
            if (thresholdForYoungHit)
            {
                return relativeReductionThresholdForYoungHit;
            }
            bool thresholdForYoungNotHit = (age < ageThreshold) && (hrPercentage < hrPercentageThreshold);
            if (thresholdForYoungNotHit)
            {
                return relativeReductionThresholdForYoungNotHit;
            }
            return relativeReductionThresholdForOldHit;
        }

        private Tuple<int, int> getRelativeReductionThresholdForBorderline(int age, int hrPercentage)
        {
            Tuple<int, int> tuple = new Tuple<int, int>(0, 0);
            bool thresholdForOldHit = (age >= ageThreshold) && (hrPercentage >= hrPercentageThreshold);
            if (thresholdForOldHit)
            {
                return new Tuple<int, int>(40, 50); // 40%>振幅相对值下降>50%，振幅绝对值下降21uV，结果显示为黄线(临界值) 
            }
            bool thresholdForOldNotHit = (age >= ageThreshold) && (hrPercentage < hrPercentageThreshold);
            if (thresholdForOldNotHit)
            {
                return new Tuple<int, int>((int)(relativeReductionThresholdForOldNotHit * 0.9), relativeReductionThresholdForOldNotHit);
            }

            bool thresholdForYoungHit = (age < ageThreshold) && (hrPercentage >= hrPercentageThreshold);
            if (thresholdForYoungHit)
            {
                return new Tuple<int, int>(40, 55);
            }
            bool thresholdForYoungNotHit = (age < ageThreshold) && (hrPercentage < hrPercentageThreshold);
            if (thresholdForYoungNotHit)
            {
                return new Tuple<int, int>((int)(relativeReductionThresholdForYoungNotHit * 0.9), relativeReductionThresholdForYoungNotHit); 
            }
            return tuple;
        }
                
        private bool isPositiveLead(HyperQTestLeadResult hyperQTestLeadResult)
        {
            bool goodSignal = decimal.ToDouble(hyperQTestLeadResult.SignalQuality.val) > 0.5;
            if (!goodSignal)
            {
                return false;
            }

            int absReductionThr = getAbsReductionThr();

            DateTime dt = DateTime.Parse(this.PatientInfos.PatientInfo.BirthDate.val);
            int age = PublicClass.CalculationDate.calculationAge(dt, DateTime.Now);

            int percentage = this.getHrPercentage(age);
            int relReductionThr =  getRelativeReductionThreshold(age, percentage);


            bool ispositive = hyperQTestLeadResult.AbsDecrease.val > absReductionThr && hyperQTestLeadResult.RelDecrease.val > relReductionThr;
            return ispositive;
        }

        public string getPositiveLeads()
        {
            int length = this.leadResultsField.Length;
            string leadsName = "";
            for (int i = 0; i < length; i++)
            {
                leadsName += isPositiveLead(this.leadResultsField[i]) ? this.leadResultsField[i].Name.val+ " " : "";
            }
            return leadsName;
        }

        private bool isBorderLead(HyperQTestLeadResult hyperQTestLeadResult)
        {
            bool goodSignal = decimal.ToDouble(hyperQTestLeadResult.SignalQuality.val)> 0.5;
            if (!goodSignal)
            {
                return false;
            }
            DateTime dt = DateTime.Parse(this.PatientInfos.PatientInfo.BirthDate.val);
            
            int age = PublicClass.CalculationDate.calculationAge(dt, DateTime.Now);
            int percentage = this.getHrPercentage(age);
            int absReductionThr = getAbsReductionThr();
            
            int relReductionThr = (int)(getRelativeReductionThreshold(age, percentage) * 0.9); // 相对减少阈值的90%
            bool ispositive = hyperQTestLeadResult.AbsDecrease.val > absReductionThr 
                && hyperQTestLeadResult.RelDecrease.val > relReductionThr 
                && hyperQTestLeadResult.RelDecrease.val < getRelativeReductionThreshold(age, percentage);
            return ispositive;
        }

        public string getBorderLeads()
        {
            int length = this.leadResultsField.Length;
            string leadsName = "";
            for (int i = 0; i < length; i++)
            {
                leadsName += isBorderLead(this.leadResultsField[i]) ? this.leadResultsField[i].Name.val + " " : "";
            }
            return leadsName;
        }

        private bool isNoiseLead(HyperQTestLeadResult hyperQTestLeadResult)
        {
            return decimal.ToDouble(hyperQTestLeadResult.SignalQuality.val) < 0.5;
        }

        public string getNoiseLeads()
        {
            int length = this.leadResultsField.Length;
            string leadsName = "";
            for (int i = 0; i < length; i++)
            {
                leadsName += isNoiseLead(this.leadResultsField[i]) ? this.leadResultsField[i].Name.val + " " : "";
            }
            return leadsName;
        }

        public string getHyperQConclusions()
        {
            try
            {
                return this.stressTestHistorysField.StressTestHistory.HQSummary == null ? "": this.stressTestHistorysField.StressTestHistory.HQSummary.title;
            }
            catch(Exception ex)
            {
                return "";
            }
        }
        public string getRelativeDeclineValue(LeadName leadName)
        {

            try
            {
                int number = (int)leadName;
                return intString((float)this.leadResultsField[number].RelDecrease.val, 2);
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        public string getAbsoluteDeclineValue(LeadName leadName) 
        {
            int number = (int)leadName;
            try
            {
                return intString((float)this.leadResultsField[number].AbsDecrease.val, 2);
            }catch (Exception ex)
            {
                return "";
            }
        }

        private const double NEAR_ZERO = 0.001;

        private int DEFAULT_START_STRESS_TIME = 180;
        private const int SAMPLE_RATE = 75;
        private const int NUMBER_LEAD = 12;
        private float[][] _rmsVals = new float[NUMBER_LEAD][];
        private float[][] _rmsNoiseVals = new float[NUMBER_LEAD][];
        private float[][] _total = new float[NUMBER_LEAD][];

        public List<float> getCurve(LeadName leadName)
        {
            List<float> rawCurveData = getHQTrendData(leadName);
            return rawCurveData;
        }

        public List<float> getCurveMax(LeadName leadName)
        {
            List<float> rawCurveData = getHQTrendData(leadName);
            List<float> max = new List<float>();
            for (int i = 0; i < rawCurveData.Count / SAMPLE_RATE; i++)
            {
                List<float> sub = rawCurveData.GetRange(i * SAMPLE_RATE, SAMPLE_RATE);
                max.Add(sub.Max());
            }
            return max;

        }

        private List<float> getHQData(LeadName leadName, int type)
        {
            string raw = this.hQTrendsField.HQTrend.ValData.val;
            if(type==0)
            {
                raw = this.hQTrendsField.HQTrend.NoiseLevelData.val;
            }
            string[] splitted = raw.Split(' ');

            List<float> trendData = new List<float>(splitted.Length / 12 + 10);
            for (int i = 0; i < splitted.Length; i++)
            {
                int leadPosition = (int)leadName;
                bool matched = i % 12 == leadPosition;
                if (matched)
                {
                    string temp = splitted[i];
                    float f = float.Parse(temp);
                    trendData.Add(f);
                }

            }

            return trendData;
        }

        private static int NOISE = 0;
        private static int HYPERQ = 0;
        private List<float> getHQNoiseData(LeadName leadName)
        {
            return getHQData(leadName,0);
        }
        
        private List<float> getHQTrendData(LeadName leadName)
        {
            return getHQData(leadName,1);
        }

        public string getMaxVoltage(LeadName leadName) 
        {
            List<float> curve = getCurve(leadName);

            return intString(curve.Max(),2);
        }

        private const int TIME_OF_ONE_POINT_S = 10;

        public string getMaxVoltageTime(LeadName leadName) 
        {
            List<float> curveAverage = getCurve(leadName);
            float max = curveAverage.Max();
            int index = curveAverage.FindIndex(delegate (float p) { return Math.Abs(p - max) < NEAR_ZERO; });
             
            return (index * TIME_OF_ONE_POINT_S).ToString()+"s";
        }
        public string getMinimumVoltage(LeadName leadName) 
        {
            List<float> curveAverage = getCurve(leadName);
            List<float> newCurve = new List<float>(curveAverage.Count);
            for(int i = 0; i < curveAverage.Count; i ++)
            {
                if(curveAverage[i] > NEAR_ZERO)
                {
                    newCurve.Add(curveAverage[i]);
                }
            }
            if (newCurve.Count == 0)
            {
                return "0.0";
            }
            return intString(newCurve.Min(), 2);
        }

        public string getMinimumVoltageTime(LeadName leadName) 
        {
            List<float> curveAverage = getCurve(leadName);
            List<float> newCurve = new List<float>(curveAverage.Count);
            for (int i = 0; i < curveAverage.Count; i++)
            {
                if (curveAverage[i] > NEAR_ZERO)
                {
                    newCurve.Add(curveAverage[i]);
                }
            }
            if(newCurve.Count == 0)
            {
                return "0s";
            }
            float min = newCurve.Min();
            int index = curveAverage.FindIndex(delegate (float p) { return Math.Abs(p - min) < NEAR_ZERO; });

            return (index * TIME_OF_ONE_POINT_S).ToString() + "s";
        }
        public string getAverageVoltage(LeadName leadName) 
        {
            List<float> curveAverage = getHQTrendData(leadName);
            List<float> newCurve = new List<float>(curveAverage.Count);
            for (int i = 0; i< curveAverage.Count; i++)
            {
                if (curveAverage[i] > NEAR_ZERO)
                {
                    newCurve.Add(curveAverage[i]);
                }
            }
            if (newCurve.Count == 0)
            {
                return "0s";
            }
            return intString(newCurve.Average(),2);
        }

        public string getInitialVoltage(LeadName leadName) 
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if(startStressTime <=0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startPoint = startStressTime / 10;
            List<float> curve = getCurve(leadName);
            List<float> restCurve =  curve.GetRange(0, startPoint);

            restCurve.RemoveAll(r => r < NEAR_ZERO);
            if(restCurve .Count <= 0)
            {
                return "nan";
            }

            float initialVoltage = restCurve[0];
            return intString(initialVoltage,2);
        }
        
        public string getRestAverageVoltage(LeadName leadName)
        {
            return getInitialVoltage(leadName);
        }

        public float getRestMaxVoltage(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startPoint = startStressTime / 10;
            List<float> curve = getCurve(leadName);
            List<float> restCurve = curve.GetRange(0, startPoint);

            restCurve.RemoveAll(r => r < NEAR_ZERO);
            if (restCurve.Count <= 0)
            {
                return 0;
            }

            float maxVoltage = restCurve.Max();
            return maxVoltage;
        }

        public int getRestMaxVoltageTime(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startPoint = startStressTime / 10;
            List<float> curve = getCurve(leadName);
            List<float> restCurve = curve.GetRange(0, startPoint);

            var restMaxVoltage = getRestMaxVoltage(leadName);
            return searchPlace(restCurve, restMaxVoltage) * 10;
        }

        public float getRestMinVoltage(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startPoint = startStressTime / 10;
            List<float> curve = getCurve(leadName);
            List<float> restCurve = curve.GetRange(0, startPoint);

            restCurve.RemoveAll(r => r < NEAR_ZERO);
            if (restCurve.Count <= 0)
            {
                return 0;
            }

            float minVoltage = restCurve.Min();
            return minVoltage;
        }

        public int getRestMinVoltageTime(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startPoint = startStressTime / 10;
            List<float> curve = getCurve(leadName);
            List<float> restCurve = curve.GetRange(0, startPoint);

            var restMinVoltage = getRestMinVoltage(leadName);
            return searchPlace(restCurve, restMinVoltage) * 10;
        }

        public string getExerciseAverageVoltage(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }

            int startPoint = startStressTime / 10;
            int endPoint = startRecoveryTime / 10;

            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            List<float> curve = getCurve(leadName);
            List<float> exeCurve = curve.GetRange(startPoint, endPoint - startPoint + 1);

            exeCurve.RemoveAll(r => r < NEAR_ZERO);
            if (exeCurve.Count <= 0)
            {
                return "nan";
            }

            float initialVoltage = exeCurve.Average();
            return intString(initialVoltage, 2);
        }

        public float getExerciseMaxVoltage(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }

            int startPoint = startStressTime / 10;
            int endPoint = startRecoveryTime / 10;

            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            List<float> curve = getCurve(leadName);
            List<float> exeCurve = curve.GetRange(startPoint, endPoint - startPoint + 1);
            return exeCurve.Max();
        }

        public int getExerciseMaxVoltageTime(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }

            int startPoint = startStressTime / 10;
            int endPoint = startRecoveryTime / 10;

            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            List<float> curve = getCurve(leadName);
            List<float> exeCurve = curve.GetRange(startPoint, endPoint - startPoint + 1);
            
            float max = exeCurve.Max();
            return (searchPlace(exeCurve, max) + startPoint) * 10;
        }

        public float getExerciseMinVoltage(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }

            int startPoint = startStressTime / 10;
            int endPoint = startRecoveryTime / 10;

            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            List<float> curve = getCurve(leadName);
            List<float> exeCurve = curve.GetRange(startPoint, endPoint - startPoint + 1);

            float min = exeCurve.Min();
            return min;
        }

        public int getExerciseMinVoltageTime(LeadName leadName)
        {
            int startStressTime = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
            if (startStressTime <= 0)
            {
                startStressTime = DEFAULT_START_STRESS_TIME;
            }
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }

            int startPoint = startStressTime / 10;
            int endPoint = startRecoveryTime / 10;

            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            List<float> curve = getCurve(leadName);
            List<float> exeCurve = curve.GetRange(startPoint, endPoint - startPoint + 1);

            float min = exeCurve.Min();
            return (searchPlace(exeCurve, min) + startPoint) * 10;
        }

        public string getRecoveryAverageVoltage(LeadName leadName)
        {
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }

            int startPoint = startRecoveryTime / 10;
            List<float> curve = getCurve(leadName);

            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            if (allPointNumber - startPoint <= 0)
            {
                return "nan";
            }
            List<float> recoveryCurve = curve.GetRange(startPoint, allPointNumber - startPoint);

            recoveryCurve.RemoveAll(r => r < NEAR_ZERO);
            if (recoveryCurve.Count <= 0)
            {
                return "nan";
            }

            float initialVoltage = recoveryCurve.Average();
            return intString(initialVoltage, 2);
        }

        public float getRecoveryMaxVoltage(LeadName leadName)
        {
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }

            int startPoint = startRecoveryTime / 10;
            List<float> curve = getCurve(leadName);
            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            if (allPointNumber - startPoint <= 0)
            {
                return 0.0f;
            }
            List<float> recoveryCurve = curve.GetRange( startPoint, allPointNumber - startPoint);
            float max = recoveryCurve.Max();
            return max;
        }

        public float getRecoveryMaxVoltageTime(LeadName leadName)
        {
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }
            int startPoint = startRecoveryTime / 10;
            List<float> curve = getCurve(leadName);
            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            if (allPointNumber - startPoint <= 0)
            {
                return 0.0f;
            }
            List<float> recoveryCurve = curve.GetRange(startPoint, allPointNumber - startPoint);
            float max = recoveryCurve.Max();
            return (searchPlace(recoveryCurve, max) + startPoint) * 10;
        }

        public float getRecoveryMinVoltage(LeadName leadName)
        {
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }
            int startPoint = startRecoveryTime / 10;
            
            List<float> curve = getCurve(leadName);
            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            if (allPointNumber - startPoint <= 0)
            {
                return 0.0f;
            }
            List<float> recoveryCurve = curve.GetRange(startPoint, allPointNumber - startPoint);
            float min = recoveryCurve.Min(t => (t > 0.01f) ? t : float.MaxValue); 
            return min;
        }

        public float getRecoveryMinVoltageTime(LeadName leadName)
        {
            int startRecoveryTime = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
            if (startRecoveryTime <= 0)
            {
                startRecoveryTime = DEFAULT_START_RECOVERY_TIME;
            }
            int startPoint = startRecoveryTime / 10;
            List<float> curve = getCurve(leadName);
            int allPointNumber = (this.getWholeTestDuration() / 10) + 1;
            if (allPointNumber - startPoint <= 0)
            {
                return 0.0f;
            }
            List<float> recoveryCurve = curve.GetRange(startPoint, allPointNumber - startPoint);
            float min = recoveryCurve.Min(t => (t > 0.01f) ? t : float.MaxValue);
            return (searchPlace(recoveryCurve, min) + startPoint) * 10;
        }

        private List<float> longString2Floats(string s, char spliter = ' ')
        {
            List<float> floats = new List<float>();
            string[] allDatas = s.Trim().Split(spliter);
            for(int i = 0; i < allDatas.Length; i++)
            {
                if(allDatas[i].Equals("0"))
                {
                    floats.Add(0.0f);
                    continue;
                }
                try
                {
                    float val = float.Parse(allDatas[i].Trim());
                    floats.Add(val);
                }
                catch (Exception e)
                {
                    continue;
                }
            }
            return floats;
        }

        private const int HR_LIMIT = 220;
        private float getTargetHr(int age)
        {
            return HR_LIMIT - age;
        }

        internal string getMaxPower(out float maxOfAllLeadMax)
        {
            List<float> allMaxVoltag = new List<float>(NUMBER_LEAD);
            for(int i = 0; i < NUMBER_LEAD; i++)
            {
                LeadName leadName = (LeadName) (Enum.ToObject(typeof(LeadName), i));
                List<float> curve = getCurve(leadName);
                float leadMax = curve.Max();
                allMaxVoltag.Add(leadMax);
            }
            maxOfAllLeadMax = allMaxVoltag.Max();
            
            return intString(maxOfAllLeadMax, 2);

        }

        internal string getExerciseTime(out int startStress, out int startRecovery)
        {
            try
            {
                startStress = this.AnalysisTestInfos.AnalysisTestInfo.StartStress.val;
                startRecovery = this.AnalysisTestInfos.AnalysisTestInfo.StartRecovery.val;
                int exerciseTime = startRecovery - startStress;
                int min = exerciseTime / 60;
                int second = exerciseTime % 60;
                return min + "分" + second + "秒";
            }
            catch (Exception err)
            {
                startStress = 0;
                startRecovery = 0;
                return "未知";
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfos
    {

        private HyperQTestAnalysisTestInfosAnalysisTestInfo analysisTestInfoField;

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfo AnalysisTestInfo
        {
            get
            {
                return this.analysisTestInfoField;
            }
            set
            {
                this.analysisTestInfoField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfo
    {

        private HyperQTestAnalysisTestInfosAnalysisTestInfoUniqueId uniqueIdField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoCreated createdField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoModified modifiedField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoProtocol protocolField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoStartTime startTimeField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoEndTime endTimeField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoStartStress startStressField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoStartRecovery startRecoveryField;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoQRSPos1 qRSPos1Field;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoQRSPos2 qRSPos2Field;

        private HyperQTestAnalysisTestInfosAnalysisTestInfoTestType testTypeField;

        private string typeField;

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoProtocol Protocol
        {
            get
            {
                return this.protocolField;
            }
            set
            {
                this.protocolField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoStartTime StartTime
        {
            get
            {
                return this.startTimeField;
            }
            set
            {
                this.startTimeField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoEndTime EndTime
        {
            get
            {
                return this.endTimeField;
            }
            set
            {
                this.endTimeField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoStartStress StartStress
        {
            get
            {
                return this.startStressField;
            }
            set
            {
                this.startStressField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoStartRecovery StartRecovery
        {
            get
            {
                return this.startRecoveryField;
            }
            set
            {
                this.startRecoveryField = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoQRSPos1 QRSPos1
        {
            get
            {
                return this.qRSPos1Field;
            }
            set
            {
                this.qRSPos1Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoQRSPos2 QRSPos2
        {
            get
            {
                return this.qRSPos2Field;
            }
            set
            {
                this.qRSPos2Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestAnalysisTestInfosAnalysisTestInfoTestType TestType
        {
            get
            {
                return this.testTypeField;
            }
            set
            {
                this.testTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoProtocol
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoStartTime
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoEndTime
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoStartStress
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoStartRecovery
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoQRSPos1
    {

        private string typeField;

        private sbyte valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public sbyte val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoQRSPos2
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestAnalysisTestInfosAnalysisTestInfoTestType
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfos
    {

        private HyperQTestPatientInfosPatientInfo patientInfoField;

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfo PatientInfo
        {
            get
            {
                return this.patientInfoField;
            }
            set
            {
                this.patientInfoField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfo
    {

        private HyperQTestPatientInfosPatientInfoUniqueId uniqueIdField;

        private HyperQTestPatientInfosPatientInfoCreated createdField;

        private HyperQTestPatientInfosPatientInfoModified modifiedField;

        private HyperQTestPatientInfosPatientInfoID idField;

        private HyperQTestPatientInfosPatientInfoFirstName firstNameField;

        private HyperQTestPatientInfosPatientInfoBirthDate birthDateField;

        private HyperQTestPatientInfosPatientInfoIsMale isMaleField;

        private HyperQTestPatientInfosPatientInfoWeight weightField;

        private HyperQTestPatientInfosPatientInfoHeight heightField;

        private string typeField;

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoID Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoFirstName FirstName
        {
            get
            {
                return this.firstNameField;
            }
            set
            {
                this.firstNameField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoBirthDate BirthDate
        {
            get
            {
                return this.birthDateField;
            }
            set
            {
                this.birthDateField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoIsMale IsMale
        {
            get
            {
                return this.isMaleField;
            }
            set
            {
                this.isMaleField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoWeight Weight
        {
            get
            {
                return this.weightField;
            }
            set
            {
                this.weightField = value;
            }
        }

        /// <remarks/>
        public HyperQTestPatientInfosPatientInfoHeight Height
        {
            get
            {
                return this.heightField;
            }
            set
            {
                this.heightField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoID
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoFirstName
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoBirthDate
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoIsMale
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoWeight
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestPatientInfosPatientInfoHeight
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestClinicInfos
    {

        private HyperQTestClinicInfosClinicInfo clinicInfoField;

        /// <remarks/>
        public HyperQTestClinicInfosClinicInfo ClinicInfo
        {
            get
            {
                return this.clinicInfoField;
            }
            set
            {
                this.clinicInfoField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestClinicInfosClinicInfo
    {

        private HyperQTestClinicInfosClinicInfoUniqueId uniqueIdField;

        private HyperQTestClinicInfosClinicInfoCreated createdField;

        private HyperQTestClinicInfosClinicInfoModified modifiedField;

        private string typeField;

        /// <remarks/>
        public HyperQTestClinicInfosClinicInfoUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestClinicInfosClinicInfoCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestClinicInfosClinicInfoModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestClinicInfosClinicInfoUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestClinicInfosClinicInfoCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestClinicInfosClinicInfoModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrends
    {

        private HyperQTestHQTrendsHQTrend hQTrendField;

        /// <remarks/>
        public HyperQTestHQTrendsHQTrend HQTrend
        {
            get
            {
                return this.hQTrendField;
            }
            set
            {
                this.hQTrendField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrend
    {

        private HyperQTestHQTrendsHQTrendUniqueId uniqueIdField;

        private HyperQTestHQTrendsHQTrendCreated createdField;

        private HyperQTestHQTrendsHQTrendModified modifiedField;

        private HyperQTestHQTrendsHQTrendValData valDataField;

        private HyperQTestHQTrendsHQTrendNoiseLevelData noiseLevelDataField;

        private HyperQTestHQTrendsHQTrendNumOfSamples numOfSamplesField;

        private HyperQTestHQTrendsHQTrendMapDataI mapDataIField;

        private HyperQTestHQTrendsHQTrendMapDataII mapDataIIField;

        private HyperQTestHQTrendsHQTrendMapDataIII mapDataIIIField;

        private HyperQTestHQTrendsHQTrendMapDataaVR mapDataaVRField;

        private HyperQTestHQTrendsHQTrendMapDataaVL mapDataaVLField;

        private HyperQTestHQTrendsHQTrendMapDataaVF mapDataaVFField;

        private HyperQTestHQTrendsHQTrendMapDataV1 mapDataV1Field;

        private HyperQTestHQTrendsHQTrendMapDataV2 mapDataV2Field;

        private HyperQTestHQTrendsHQTrendMapDataV3 mapDataV3Field;

        private HyperQTestHQTrendsHQTrendMapDataV4 mapDataV4Field;

        private HyperQTestHQTrendsHQTrendMapDataV5 mapDataV5Field;

        private HyperQTestHQTrendsHQTrendMapDataV6 mapDataV6Field;

        private HyperQTestHQTrendsHQTrendMapDataNumSamples mapDataNumSamplesField;

        private string typeField;

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendValData ValData
        {
            get
            {
                return this.valDataField;
            }
            set
            {
                this.valDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendNoiseLevelData NoiseLevelData
        {
            get
            {
                return this.noiseLevelDataField;
            }
            set
            {
                this.noiseLevelDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendNumOfSamples NumOfSamples
        {
            get
            {
                return this.numOfSamplesField;
            }
            set
            {
                this.numOfSamplesField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataI MapDataI
        {
            get
            {
                return this.mapDataIField;
            }
            set
            {
                this.mapDataIField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataII MapDataII
        {
            get
            {
                return this.mapDataIIField;
            }
            set
            {
                this.mapDataIIField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataIII MapDataIII
        {
            get
            {
                return this.mapDataIIIField;
            }
            set
            {
                this.mapDataIIIField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataaVR MapDataaVR
        {
            get
            {
                return this.mapDataaVRField;
            }
            set
            {
                this.mapDataaVRField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataaVL MapDataaVL
        {
            get
            {
                return this.mapDataaVLField;
            }
            set
            {
                this.mapDataaVLField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataaVF MapDataaVF
        {
            get
            {
                return this.mapDataaVFField;
            }
            set
            {
                this.mapDataaVFField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataV1 MapDataV1
        {
            get
            {
                return this.mapDataV1Field;
            }
            set
            {
                this.mapDataV1Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataV2 MapDataV2
        {
            get
            {
                return this.mapDataV2Field;
            }
            set
            {
                this.mapDataV2Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataV3 MapDataV3
        {
            get
            {
                return this.mapDataV3Field;
            }
            set
            {
                this.mapDataV3Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataV4 MapDataV4
        {
            get
            {
                return this.mapDataV4Field;
            }
            set
            {
                this.mapDataV4Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataV5 MapDataV5
        {
            get
            {
                return this.mapDataV5Field;
            }
            set
            {
                this.mapDataV5Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataV6 MapDataV6
        {
            get
            {
                return this.mapDataV6Field;
            }
            set
            {
                this.mapDataV6Field = value;
            }
        }

        /// <remarks/>
        public HyperQTestHQTrendsHQTrendMapDataNumSamples MapDataNumSamples
        {
            get
            {
                return this.mapDataNumSamplesField;
            }
            set
            {
                this.mapDataNumSamplesField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendValData
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendNoiseLevelData
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendNumOfSamples
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataI
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataII
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataIII
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataaVR
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataaVL
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataaVF
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataV1
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataV2
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataV3
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataV4
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataV5
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataV6
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHQTrendsHQTrendMapDataNumSamples
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrends
    {

        private HyperQTestHRTrendsHRTrend hRTrendField;

        /// <remarks/>
        public HyperQTestHRTrendsHRTrend HRTrend
        {
            get
            {
                return this.hRTrendField;
            }
            set
            {
                this.hRTrendField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrendsHRTrend
    {

        private HyperQTestHRTrendsHRTrendUniqueId uniqueIdField;

        private HyperQTestHRTrendsHRTrendCreated createdField;

        private HyperQTestHRTrendsHRTrendModified modifiedField;

        private HyperQTestHRTrendsHRTrendNumOfSamples numOfSamplesField;

        private HyperQTestHRTrendsHRTrendValData valDataField;

        private HyperQTestHRTrendsHRTrendNoisyData noisyDataField;

        private string typeField;

        /// <remarks/>
        public HyperQTestHRTrendsHRTrendUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHRTrendsHRTrendCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHRTrendsHRTrendModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHRTrendsHRTrendNumOfSamples NumOfSamples
        {
            get
            {
                return this.numOfSamplesField;
            }
            set
            {
                this.numOfSamplesField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHRTrendsHRTrendValData ValData
        {
            get
            {
                return this.valDataField;
            }
            set
            {
                this.valDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestHRTrendsHRTrendNoisyData NoisyData
        {
            get
            {
                return this.noisyDataField;
            }
            set
            {
                this.noisyDataField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrendsHRTrendUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrendsHRTrendCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrendsHRTrendModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrendsHRTrendNumOfSamples
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrendsHRTrendValData
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestHRTrendsHRTrendNoisyData
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLongAveECGDatas
    {

        private HyperQTestLongAveECGDatasLongAveECGData longAveECGDataField;

        /// <remarks/>
        public HyperQTestLongAveECGDatasLongAveECGData LongAveECGData
        {
            get
            {
                return this.longAveECGDataField;
            }
            set
            {
                this.longAveECGDataField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLongAveECGDatasLongAveECGData
    {

        private HyperQTestLongAveECGDatasLongAveECGDataUniqueId uniqueIdField;

        private HyperQTestLongAveECGDatasLongAveECGDataCreated createdField;

        private HyperQTestLongAveECGDatasLongAveECGDataModified modifiedField;

        private HyperQTestLongAveECGDatasLongAveECGDataSegment segmentField;

        private HyperQTestLongAveECGDatasLongAveECGDataData dataField;

        private string typeField;

        /// <remarks/>
        public HyperQTestLongAveECGDatasLongAveECGDataUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLongAveECGDatasLongAveECGDataCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLongAveECGDatasLongAveECGDataModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLongAveECGDatasLongAveECGDataSegment Segment
        {
            get
            {
                return this.segmentField;
            }
            set
            {
                this.segmentField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLongAveECGDatasLongAveECGDataData Data
        {
            get
            {
                return this.dataField;
            }
            set
            {
                this.dataField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLongAveECGDatasLongAveECGDataUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLongAveECGDatasLongAveECGDataCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLongAveECGDatasLongAveECGDataModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLongAveECGDatasLongAveECGDataSegment
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLongAveECGDatasLongAveECGDataData
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorys
    {

        private HyperQTestStressTestHistorysStressTestHistory stressTestHistoryField;

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistory StressTestHistory
        {
            get
            {
                return this.stressTestHistoryField;
            }
            set
            {
                this.stressTestHistoryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistory
    {

        private HyperQTestStressTestHistorysStressTestHistoryUniqueId uniqueIdField;

        private HyperQTestStressTestHistorysStressTestHistoryCreated createdField;

        private HyperQTestStressTestHistorysStressTestHistoryModified modifiedField;

        private HyperQTestStressTestHistorysStressTestHistoryIndex indexField;

        private HyperQTestStressTestHistorysStressTestHistoryAbsReduction absReductionField;

        private HyperQTestStressTestHistorysStressTestHistoryRelReduction relReductionField;

        private HyperQTestStressTestHistorysStressTestHistoryMaxQRS maxQRSField;

        private HyperQTestStressTestHistorysStressTestHistoryMinPosLeads minPosLeadsField;

        private HyperQTestStressTestHistorysStressTestHistoryMinValidLeads minValidLeadsField;

        private HyperQTestStressTestHistorysStressTestHistoryOnSet onSetField;

        private HyperQTestStressTestHistorysStressTestHistoryOffSet offSetField;

        private HyperQTestStressTestHistorysStressTestHistoryPowerLineFilter powerLineFilterField;

        private HyperQTestStressTestHistorysStressTestHistoryRelReductionThr relReductionThrField;

        private HyperQTestStressTestHistorysStressTestHistoryAbsReductionThr absReductionThrField;

        private HyperQTestStressTestHistorysStressTestHistoryHQSummary hQSummaryField;

        private string typeField;

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryIndex Index
        {
            get
            {
                return this.indexField;
            }
            set
            {
                this.indexField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryAbsReduction AbsReduction
        {
            get
            {
                return this.absReductionField;
            }
            set
            {
                this.absReductionField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryRelReduction RelReduction
        {
            get
            {
                return this.relReductionField;
            }
            set
            {
                this.relReductionField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryMaxQRS MaxQRS
        {
            get
            {
                return this.maxQRSField;
            }
            set
            {
                this.maxQRSField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryMinPosLeads MinPosLeads
        {
            get
            {
                return this.minPosLeadsField;
            }
            set
            {
                this.minPosLeadsField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryMinValidLeads MinValidLeads
        {
            get
            {
                return this.minValidLeadsField;
            }
            set
            {
                this.minValidLeadsField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryOnSet OnSet
        {
            get
            {
                return this.onSetField;
            }
            set
            {
                this.onSetField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryOffSet OffSet
        {
            get
            {
                return this.offSetField;
            }
            set
            {
                this.offSetField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryPowerLineFilter PowerLineFilter
        {
            get
            {
                return this.powerLineFilterField;
            }
            set
            {
                this.powerLineFilterField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryRelReductionThr RelReductionThr
        {
            get
            {
                return this.relReductionThrField;
            }
            set
            {
                this.relReductionThrField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryAbsReductionThr AbsReductionThr
        {
            get
            {
                return this.absReductionThrField;
            }
            set
            {
                this.absReductionThrField = value;
            }
        }

        /// <remarks/>
        public HyperQTestStressTestHistorysStressTestHistoryHQSummary HQSummary
        {
            get
            {
                return this.hQSummaryField;
            }
            set
            {
                this.hQSummaryField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryIndex
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryAbsReduction
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryRelReduction
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryMaxQRS
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryMinPosLeads
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryMinValidLeads
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryOnSet
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryOffSet
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryPowerLineFilter
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryRelReductionThr
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryAbsReductionThr
    {

        private string typeField;

        private int valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestStressTestHistorysStressTestHistoryHQSummary
    {

        private string titleField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string title
        {
            get
            {
                return this.titleField;
            }
            set
            {
                this.titleField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResult
    {

        private HyperQTestLeadResultUniqueId uniqueIdField;

        private HyperQTestLeadResultCreated createdField;

        private HyperQTestLeadResultModified modifiedField;

        private HyperQTestLeadResultName nameField;

        private HyperQTestLeadResultSignalQuality signalQualityField;

        private HyperQTestLeadResultAbsDecrease absDecreaseField;

        private HyperQTestLeadResultRelDecrease relDecreaseField;

        private string typeField;

        /// <remarks/>
        public HyperQTestLeadResultUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLeadResultCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLeadResultModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLeadResultName Name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLeadResultSignalQuality SignalQuality
        {
            get
            {
                return this.signalQualityField;
            }
            set
            {
                this.signalQualityField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLeadResultAbsDecrease AbsDecrease
        {
            get
            {
                return this.absDecreaseField;
            }
            set
            {
                this.absDecreaseField = value;
            }
        }

        /// <remarks/>
        public HyperQTestLeadResultRelDecrease RelDecrease
        {
            get
            {
                return this.relDecreaseField;
            }
            set
            {
                this.relDecreaseField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResultUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResultCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResultModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResultName
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResultSignalQuality
    {

        private string typeField;

        private decimal valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public decimal val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResultAbsDecrease
    {

        private string typeField;

        private double valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public double val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestLeadResultRelDecrease
    {

        private string typeField;

        private double valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public double val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgs
    {

        private HyperQTestExerciseEcgsExerciseEcg exerciseEcgField;

        /// <remarks/>
        public HyperQTestExerciseEcgsExerciseEcg ExerciseEcg
        {
            get
            {
                return this.exerciseEcgField;
            }
            set
            {
                this.exerciseEcgField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgsExerciseEcg
    {

        private HyperQTestExerciseEcgsExerciseEcgUniqueId uniqueIdField;

        private HyperQTestExerciseEcgsExerciseEcgCreated createdField;

        private HyperQTestExerciseEcgsExerciseEcgModified modifiedField;

        private HyperQTestExerciseEcgsExerciseEcgPreExerciseEcg preExerciseEcgField;

        private HyperQTestExerciseEcgsExerciseEcgIntraExerciseEcg intraExerciseEcgField;

        private HyperQTestExerciseEcgsExerciseEcgPostExerciseEcg postExerciseEcgField;

        private string typeField;

        /// <remarks/>
        public HyperQTestExerciseEcgsExerciseEcgUniqueId UniqueId
        {
            get
            {
                return this.uniqueIdField;
            }
            set
            {
                this.uniqueIdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestExerciseEcgsExerciseEcgCreated Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public HyperQTestExerciseEcgsExerciseEcgModified Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }

        /// <remarks/>
        public HyperQTestExerciseEcgsExerciseEcgPreExerciseEcg preExerciseEcg
        {
            get
            {
                return this.preExerciseEcgField;
            }
            set
            {
                this.preExerciseEcgField = value;
            }
        }

        /// <remarks/>
        public HyperQTestExerciseEcgsExerciseEcgIntraExerciseEcg intraExerciseEcg
        {
            get
            {
                return this.intraExerciseEcgField;
            }
            set
            {
                this.intraExerciseEcgField = value;
            }
        }

        /// <remarks/>
        public HyperQTestExerciseEcgsExerciseEcgPostExerciseEcg postExerciseEcg
        {
            get
            {
                return this.postExerciseEcgField;
            }
            set
            {
                this.postExerciseEcgField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgsExerciseEcgUniqueId
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgsExerciseEcgCreated
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgsExerciseEcgModified
    {

        private string typeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgsExerciseEcgPreExerciseEcg
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgsExerciseEcgIntraExerciseEcg
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestExerciseEcgsExerciseEcgPostExerciseEcg
    {

        private string typeField;

        private string arrTypeField;

        private string valField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string arrType
        {
            get
            {
                return this.arrTypeField;
            }
            set
            {
                this.arrTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string val
        {
            get
            {
                return this.valField;
            }
            set
            {
                this.valField = value;
            }
        }
    }

}