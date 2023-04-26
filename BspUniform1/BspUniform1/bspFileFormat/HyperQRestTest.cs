using BspUniform1.bspFileFormat;
using EnumsNET;
using MathNet.Numerics.Interpolation;
using MathNet.Numerics.LinearAlgebra.Double;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.HyperQRest
{

    // 注意: 生成的代码可能至少需要 .NET Framework 4.5 或 .NET Core/Standard 2.0。
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class HyperQRestTest
    {

        private HyperQTestAnalysisTestInfos analysisTestInfosField;

        private HyperQTestPatientInfos patientInfosField;

        private HyperQTestRestHQDatas restHQDatasField;

        private HyperQTestLongAveECGDatas longAveECGDatasField;

        private HyperQTestRestTestHistorys restTestHistorysField;

        private const int NUMBER_LEAD = 12;
        private const float NOISE_LEVEL = 0.5f;
        private const int AGE_THRESHOLD = 40;
        private const float LARGE_RAZ_THREASHOLD = 0.15f;
        private const float SMALL_RAZ_THREASHOLD = 0.08f;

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
        public HyperQTestRestHQDatas RestHQDatas
        {
            get
            {
                return this.restHQDatasField;
            }
            set
            {
                this.restHQDatasField = value;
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
        public HyperQTestRestTestHistorys RestTestHistorys
        {
            get
            {
                return this.restTestHistorysField;
            }
            set
            {
                this.restTestHistorysField = value;
            }
        }

        internal string getDuration()
        {
            try
            {
                string start = this.AnalysisTestInfos.AnalysisTestInfo.StartTime.val;
                string end = this.AnalysisTestInfos.AnalysisTestInfo.EndTime.val;

                DateTime startTime = Convert.ToDateTime(start);
                DateTime endTime = Convert.ToDateTime(end);

                TimeSpan secondSpan = new TimeSpan(endTime.Ticks - startTime.Ticks);

                int exerciseTime = (int)secondSpan.TotalSeconds;
                int min = exerciseTime / 60;
                int second = exerciseTime % 60;
                return min + "分" + second + "秒";
            }
            catch (Exception err)
            {
                return "未知";
            }

        }

        internal string getMaxPower()
        {
            List<float> allMaxVoltag = new List<float>(NUMBER_LEAD);
            for (int i = 0; i < NUMBER_LEAD; i++)
            {
                LeadName leadName = (LeadName)(Enum.ToObject(typeof(LeadName), i));
                List<float> curve = getCurve(leadName);
                float leadMax = curve.Max();
                allMaxVoltag.Add(leadMax);
            }
            float maxOfAllLeadMax = allMaxVoltag.Max();

            int celling = 0;
            if (maxOfAllLeadMax > 0)
            {
                celling = (int)Math.Ceiling(maxOfAllLeadMax);
                if (celling % 2 == 1)
                {
                    celling++;
                }
                return celling + "";
            }
            else
            {
                return "0";
            }
        }
        private string[] SplitArray(string[] Source, int StartIndex, int EndIndex)
        {
            try
            {
                string[] result = new string[EndIndex - StartIndex + 1];
                for (int i = 0; i <= EndIndex - StartIndex; i++) result[i] = Source[i + StartIndex];
                return result;
            }
            catch (IndexOutOfRangeException ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private List<float> getCurve(LeadName leadName)
        {
            string raw = this.RestHQDatas.RestHQData.EnvelopeData.val;
            string[] rawInArray = raw.Split(' ');
            string[] splitted = SplitArray(rawInArray, ((int)leadName) * 500, (((int)leadName) + 1) * 500);
            List<float> rtn = new List<float>(512);
            for(int i = 0; i< splitted.Length; i++)
            {
                if (splitted[i] != "0")
                {
                    rtn.Add(float.Parse(splitted[i]));
                }
            }
            return rtn;
        }

        private List<double> toDoubles(List<float> input)
        {
            List<double> doubles = input.Select<float, double>(i => i).ToList();
            return doubles;
        }

        private float getRaz(LeadName leadName)
        {
            string raw = this.RestHQDatas.RestHQData.ICMIRelData.val;
            string[] rawInArray = raw.Split(' ');
            string leadValue = rawInArray[(int)leadName];
            return float.Parse(leadValue);
        }

        private float getNoise(LeadName leadName)
        {
            string raw = this.RestHQDatas.RestHQData.ICMINoiseData.val;
            string[] rawInArray = raw.Split(' ');
            string leadValue = rawInArray[(int)leadName];
            return float.Parse(leadValue);
        }

        private int getAge()
        {
            string birthDate = this.PatientInfos.PatientInfo.BirthDate.val;
            DateTime startTime = Convert.ToDateTime(birthDate);
            DateTime endTime = DateTime.Now.Date;

            TimeSpan ts = endTime - startTime;
            int year = (int)ts.TotalDays / 365;

            return year;
        }

        private Conclution getLeadResult(LeadName leadName)
        {
            int age = getAge();
            float raz = getRaz(leadName);
            float noiseLevel = getNoise(leadName);
            if(noiseLevel > NOISE_LEVEL)
            {
                return Conclution.NOISY;
            }
            if(age < AGE_THRESHOLD)
            {
                return raz > LARGE_RAZ_THREASHOLD 
                    ? Conclution.POSITIVE 
                    : (raz > SMALL_RAZ_THREASHOLD && raz <= LARGE_RAZ_THREASHOLD ? Conclution.BORDERLINE : Conclution.NEGATIVE);
            }
            else
            {
                return raz > SMALL_RAZ_THREASHOLD ? Conclution.POSITIVE : Conclution.NEGATIVE;
            }
        }

        internal int getNumberOfPositives()
        {
            int numberOfPositives = 0;
            foreach (var temp in Enums.GetMembers<LeadName>())
            {
                LeadName leadName = temp.Value;
                bool isPositive = getLeadResult(leadName) == Conclution.POSITIVE;
                if(isPositive)
                {
                    numberOfPositives++;
                }
            }
            return numberOfPositives;

        }

        internal int getNumberOfNoise()
        {
            int numberOfNoise = 0;
            foreach (var temp in Enums.GetMembers<LeadName>())
            {
                LeadName leadName = temp.Value;
                bool isPositive = getLeadResult(leadName) == Conclution.NOISY;
                if (isPositive)
                {
                    numberOfNoise++;
                }
            }
            return numberOfNoise;

        }

        internal string getPostiveLeadsName()
        {
            string numberOfPositives = "";
            foreach (var temp in Enums.GetMembers<LeadName>())
            {
                LeadName leadName = temp.Value;
                bool isPositive = getLeadResult(leadName) == Conclution.POSITIVE;
                if (isPositive)
                {
                    numberOfPositives += leadName.ToString() + ",";
                }
            }
            return numberOfPositives.TrimEnd(',');

        }

        internal int getNumberOfBorderLine()
        {
            int numberOfBorderLines = 0;
            foreach (var temp in Enums.GetMembers<LeadName>())
            {
                LeadName leadName = temp.Value;
                bool isPositive = getLeadResult(leadName) == Conclution.BORDERLINE;
                if (isPositive)
                {
                    numberOfBorderLines ++;
                }
            }
            return numberOfBorderLines;
        }

        internal string getBorderLineLeads()
        {
            string numberOfBorderLines = "";
            foreach (var temp in Enums.GetMembers<LeadName>())
            {
                LeadName leadName = temp.Value;
                bool isPositive = getLeadResult(leadName) == Conclution.BORDERLINE;
                if (isPositive)
                {
                    numberOfBorderLines += leadName.ToString() + ",";
                }
            }
            return numberOfBorderLines.TrimEnd(',');
        }

        internal string getHyperQConclusions()
        {
            int nubmerOfPositive = getNumberOfPositives();
            bool positiveResult = nubmerOfPositive >= 5;
            if (positiveResult)
            {
                return "HyperQ 重大变化";
            } else
            {
                return "HyperQ 无重大变化";
            }
        }

        private string intString(float f, int deci = 0)
        {
            if (deci == 0)
            {
                f = (float)Math.Round(f);
                return string.Format("{0:f0}", f);

            }
            return string.Format("{0:f2}", f);
        }

        static double[] Differentiate(double[] input)
        {
            double[] temp = new double[input.Length];
            for (int i = 0; i< input.Length; i++)
            {
                temp[i] = (double)i;
            }
            var xvec = new DenseVector(temp);
            var yvec = new DenseVector(input);

            var cs = CubicSpline.InterpolateNatural(xvec, yvec);

            var x = new DenseVector(input.Length);
            var y = new DenseVector(x.Count);
            DenseVector dydx = new DenseVector(x.Count);
            for (int i = 0; i < x.Count; i++)
            {
                x[i] = (4.0 * i) / (x.Count - 1);
                y[i] = cs.Interpolate(x[i]);
                dydx[i] = cs.Differentiate(x[i]);
            }
            return dydx.Values;
        }


        internal string getHfmi(LeadName i)
        {
            float raz = getRaz(i);
            return intString(raz, 2) + "%";
        }

        internal string getWaveform(LeadName i)
        {
            List<float> curve = getCurve(i);
            List<double> curveInDouble = toDoubles(curve);
            double[] differentiatedCurve = Differentiate(curveInDouble.ToArray());
            return "";
        }

        internal string getVoltage(LeadName i)
        {
            return "";
        }

        internal string getFirstPeakVoltage(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getFirstPeakVoltageTime(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getFirstValleyVoltage(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getFirstValleyVoltageTime(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getSecondPeakVoltag(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getSecondPeakVoltageTime(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getSecondValleyVoltage(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getSecondValleyVoltageTime(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getThirdPeakVoltage(LeadName i)
        {
            throw new NotImplementedException();
        }

        internal string getThirdPeakVoltageTime(LeadName i)
        {
            throw new NotImplementedException();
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

        private byte valField;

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
        public byte val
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

        private byte valField;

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
        public byte val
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

        private byte valField;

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
        public byte val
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

        private HyperQTestPatientInfosPatientInfoLastName lastNameField;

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
        public HyperQTestPatientInfosPatientInfoLastName LastName
        {
            get
            {
                return this.lastNameField;
            }
            set
            {
                this.lastNameField = value;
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
    public partial class HyperQTestPatientInfosPatientInfoLastName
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

        private byte valField;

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
        public byte val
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

        private byte valField;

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
        public byte val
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
    public partial class HyperQTestRestHQDatas
    {

        private HyperQTestRestHQDatasRestHQData restHQDataField;

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQData RestHQData
        {
            get
            {
                return this.restHQDataField;
            }
            set
            {
                this.restHQDataField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestRestHQDatasRestHQData
    {

        private HyperQTestRestHQDatasRestHQDataUniqueId uniqueIdField;

        private HyperQTestRestHQDatasRestHQDataCreated createdField;

        private HyperQTestRestHQDatasRestHQDataModified modifiedField;

        private HyperQTestRestHQDatasRestHQDataECGHFData eCGHFDataField;

        private HyperQTestRestHQDatasRestHQDataEnvelopeData envelopeDataField;

        private HyperQTestRestHQDatasRestHQDataRAZData rAZDataField;

        private HyperQTestRestHQDatasRestHQDataNumOfSamples numOfSamplesField;

        private HyperQTestRestHQDatasRestHQDataICMIRelData iCMIRelDataField;

        private HyperQTestRestHQDatasRestHQDataICMIAbsData iCMIAbsDataField;

        private HyperQTestRestHQDatasRestHQDataICMINoiseData iCMINoiseDataField;

        private HyperQTestRestHQDatasRestHQDataICMIMinNoiseIndx iCMIMinNoiseIndxField;

        private HyperQTestRestHQDatasRestHQDataICMIClassType iCMIClassTypeField;

        private HyperQTestRestHQDatasRestHQDataICMIDiagCode iCMIDiagCodeField;

        private string typeField;

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataUniqueId UniqueId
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
        public HyperQTestRestHQDatasRestHQDataCreated Created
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
        public HyperQTestRestHQDatasRestHQDataModified Modified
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
        public HyperQTestRestHQDatasRestHQDataECGHFData ECGHFData
        {
            get
            {
                return this.eCGHFDataField;
            }
            set
            {
                this.eCGHFDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataEnvelopeData EnvelopeData
        {
            get
            {
                return this.envelopeDataField;
            }
            set
            {
                this.envelopeDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataRAZData RAZData
        {
            get
            {
                return this.rAZDataField;
            }
            set
            {
                this.rAZDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataNumOfSamples NumOfSamples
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
        public HyperQTestRestHQDatasRestHQDataICMIRelData ICMIRelData
        {
            get
            {
                return this.iCMIRelDataField;
            }
            set
            {
                this.iCMIRelDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataICMIAbsData ICMIAbsData
        {
            get
            {
                return this.iCMIAbsDataField;
            }
            set
            {
                this.iCMIAbsDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataICMINoiseData ICMINoiseData
        {
            get
            {
                return this.iCMINoiseDataField;
            }
            set
            {
                this.iCMINoiseDataField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataICMIMinNoiseIndx ICMIMinNoiseIndx
        {
            get
            {
                return this.iCMIMinNoiseIndxField;
            }
            set
            {
                this.iCMIMinNoiseIndxField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataICMIClassType ICMIClassType
        {
            get
            {
                return this.iCMIClassTypeField;
            }
            set
            {
                this.iCMIClassTypeField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestHQDatasRestHQDataICMIDiagCode ICMIDiagCode
        {
            get
            {
                return this.iCMIDiagCodeField;
            }
            set
            {
                this.iCMIDiagCodeField = value;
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
    public partial class HyperQTestRestHQDatasRestHQDataUniqueId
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
    public partial class HyperQTestRestHQDatasRestHQDataCreated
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
    public partial class HyperQTestRestHQDatasRestHQDataModified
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
    public partial class HyperQTestRestHQDatasRestHQDataECGHFData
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
    public partial class HyperQTestRestHQDatasRestHQDataEnvelopeData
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
    public partial class HyperQTestRestHQDatasRestHQDataRAZData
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
    public partial class HyperQTestRestHQDatasRestHQDataNumOfSamples
    {

        private string typeField;

        private byte valField;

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
        public byte val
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
    public partial class HyperQTestRestHQDatasRestHQDataICMIRelData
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
    public partial class HyperQTestRestHQDatasRestHQDataICMIAbsData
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
    public partial class HyperQTestRestHQDatasRestHQDataICMINoiseData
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
    public partial class HyperQTestRestHQDatasRestHQDataICMIMinNoiseIndx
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
    public partial class HyperQTestRestHQDatasRestHQDataICMIClassType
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
    public partial class HyperQTestRestHQDatasRestHQDataICMIDiagCode
    {

        private string typeField;

        private byte valField;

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
        public byte val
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

        private byte valField;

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
        public byte val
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
    public partial class HyperQTestRestTestHistorys
    {

        private HyperQTestRestTestHistorysRestTestHistory restTestHistoryField;

        /// <remarks/>
        public HyperQTestRestTestHistorysRestTestHistory RestTestHistory
        {
            get
            {
                return this.restTestHistoryField;
            }
            set
            {
                this.restTestHistoryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class HyperQTestRestTestHistorysRestTestHistory
    {

        private HyperQTestRestTestHistorysRestTestHistoryUniqueId uniqueIdField;

        private HyperQTestRestTestHistorysRestTestHistoryCreated createdField;

        private HyperQTestRestTestHistorysRestTestHistoryModified modifiedField;

        private HyperQTestRestTestHistorysRestTestHistoryIndex indexField;

        private HyperQTestRestTestHistorysRestTestHistoryRazThreshlod razThreshlodField;

        private HyperQTestRestTestHistorysRestTestHistoryMinPositiveLeads minPositiveLeadsField;

        private HyperQTestRestTestHistorysRestTestHistoryMaxQRS maxQRSField;

        private HyperQTestRestTestHistorysRestTestHistoryPowerLine powerLineField;

        private string typeField;

        /// <remarks/>
        public HyperQTestRestTestHistorysRestTestHistoryUniqueId UniqueId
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
        public HyperQTestRestTestHistorysRestTestHistoryCreated Created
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
        public HyperQTestRestTestHistorysRestTestHistoryModified Modified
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
        public HyperQTestRestTestHistorysRestTestHistoryIndex Index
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
        public HyperQTestRestTestHistorysRestTestHistoryRazThreshlod RazThreshlod
        {
            get
            {
                return this.razThreshlodField;
            }
            set
            {
                this.razThreshlodField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestTestHistorysRestTestHistoryMinPositiveLeads minPositiveLeads
        {
            get
            {
                return this.minPositiveLeadsField;
            }
            set
            {
                this.minPositiveLeadsField = value;
            }
        }

        /// <remarks/>
        public HyperQTestRestTestHistorysRestTestHistoryMaxQRS maxQRS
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
        public HyperQTestRestTestHistorysRestTestHistoryPowerLine PowerLine
        {
            get
            {
                return this.powerLineField;
            }
            set
            {
                this.powerLineField = value;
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryUniqueId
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryCreated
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryModified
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryIndex
    {

        private string typeField;

        private byte valField;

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
        public byte val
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryRazThreshlod
    {

        private string typeField;

        private byte valField;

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
        public byte val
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryMinPositiveLeads
    {

        private string typeField;

        private byte valField;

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
        public byte val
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryMaxQRS
    {

        private string typeField;

        private byte valField;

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
        public byte val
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
    public partial class HyperQTestRestTestHistorysRestTestHistoryPowerLine
    {

        private string typeField;

        private byte valField;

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
        public byte val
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
