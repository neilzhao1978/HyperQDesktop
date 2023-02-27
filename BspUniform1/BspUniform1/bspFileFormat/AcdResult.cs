using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.bspFileFormat
{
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

    public class AcdResult
    {
        /// <summary>
        /// 
        /// </summary>
        public List<string> I { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> II { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> III { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> aVR { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> aVL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> aVF { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> V1 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> V2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> V3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> V4 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> V5 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> V6 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int positive_num { get; set; }
        /// <summary>
        /// 有严重心肌缺血

        /// </summary>
        public string diagnosis { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string targetHr { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string execiseTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string maxOutputPower { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string QrsDuration { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<DataItem> items { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string conclution { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pastHeartConclution { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string exerciseHeartConclution { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string coronaryStenosis { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string myocardialIschemiaLeveal { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string myocardialIschemiaPositionLeveal { get; set; }

        public string restDifferOf12Leads { get; set; }

        public string restAverageOfChest { get; set; }

        public string restAverageOfLimb { get; set; }

        public string restAverageOf12Leads { get; set; }
    }
}
