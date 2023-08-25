using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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

    public class AcdResult : INotifyPropertyChanged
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
        public string MaxHrPercentage { get; set; }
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
        public string ExerciseHeartConclution { 
            get
            {
                if (StNagetive) return "阴性"; 
                if (StPositive) return "阳性" ;
                if (StSemiPositive) return "可疑阳性";
                return "待定";
            }
        }

        /// <summary>
        /// 
        /// </summary>

        public string restDifferOf12Leads { get; set; }

        public string restAverageOfChest { get; set; }

        public string restAverageOfLimb { get; set; }

        public string restAverageOf12Leads { get; set; }

        public string Age { get; set; }

        public string Gender { get; set; }

        public string RestHr { get; set; }

        public string SpecialWvLeadName { get; set; }

        public string CorrectedPositiveLeadNames { get; set; }
        public string CorrectedBorderLineLeadNames { get; set; }

        private bool cvNarrow = false;

        public event PropertyChangedEventHandler PropertyChanged;
        protected bool SetProperty<T>(ref T field, T newValue, [CallerMemberName] string propertyName = null)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                return true;
            }
            return false;
        }

        public int stStatue = 0;

        public bool StNagetive { get => stStatue == 0; set => SetProperty(ref stStatue, value ? 0 : -1); }
        public bool StPositive { get => stStatue == 1; set => SetProperty(ref stStatue, value ? 1 : -1); }
        public bool StSemiPositive { get => stStatue == 2; set => SetProperty(ref stStatue, value ? 2 : -1); }

        public bool IsCvNarrow { get => cvNarrow; set => SetProperty(ref cvNarrow, value); }
        public bool IsCvNotNarrow { get => !cvNarrow; set => SetProperty(ref cvNarrow, !value); }
        public string MaxDecrease { get; set; }

        public string MaxRelLeadName { get; set; }
        
        private bool relatedVessleLAD = false;
        public bool RelatedVessleLAD { get => relatedVessleLAD; set => SetProperty(ref relatedVessleLAD, value); }

        private bool relatedVessleLCx = false;
        public bool RelatedVessleLCx { get => relatedVessleLCx; set => SetProperty(ref relatedVessleLCx, value); }

        private bool relatedVessleRCA = false;
        public bool RelatedVessleRCA { get => relatedVessleRCA; set => SetProperty(ref relatedVessleRCA, value); }

        private bool relatedVessleDJZ = false;
        public bool RelatedVessleDJZ { get => relatedVessleDJZ; set => SetProperty(ref relatedVessleDJZ, value); }


        // private bool relatedVessleZzg = false;
        // public bool RelatedVessleZZG { get => relatedVessleZzg; set => SetProperty(ref relatedVessleZzg, value); }

        public int narrowPercent = -1;

        public bool NarrowLess50 { get => narrowPercent == 1; set => SetProperty(ref narrowPercent, value ? 1 : -1); }
        public bool Narrow25to75 { get => narrowPercent == 2; set => SetProperty(ref narrowPercent, value ? 2 : -1); }
        public bool NarrowBig75 { get => narrowPercent == 3; set => SetProperty(ref narrowPercent, value ? 3 : -1); }
        public bool NarrowOther { get => narrowPercent == 0; set => SetProperty(ref narrowPercent, value ? 0 : -1); }

        public string PositiveLeadName
        {
            get => positiveLeadName; set => SetProperty(ref positiveLeadName, value);
        }
        private string positiveLeadName = "";


        private Int32 miDegree = -1;

        public int MiDegree
        {
            get => miDegree;
            set => SetProperty(ref miDegree, value);
        }
        
        public bool MiDegreeOther { get => MiDegree == 0 ; set => SetProperty(ref miDegree, value ? 0 : -1); }
        public bool MiDegreeLow { get => MiDegree == 1; set => SetProperty(ref miDegree, value ? 1 : -1); }
        public bool MiDegreeMiddle { get => MiDegree == 2; set => SetProperty(ref miDegree, value ? 2 : -1); }
        public bool MiDegreeHeavy { get => MiDegree == 3; set => SetProperty(ref miDegree, value ? 3 : -1); }
        public bool MiDegreeVital { get => MiDegree == 4; set => SetProperty(ref miDegree, value ? 4 : -1); }

        private bool miReasonNarrow = false;
        public bool MiReasonNarrow { get => miReasonNarrow; set => SetProperty(ref miReasonNarrow, value); }

        private bool miReasonMicor = false;
        public bool MiReasonMicor { get => miReasonMicor; set => SetProperty(ref miReasonMicor, value); }

        private bool miReasonOther = false;
        public bool MiReasonOther { get => miReasonOther; set => SetProperty(ref miReasonOther, value); }


        private bool heartButtom = false;
        public bool HeartButtom { get => heartButtom; set => SetProperty(ref heartButtom, value); }

        private bool heartFlank = false;
        public bool HeartFlank { get => heartFlank; set => SetProperty(ref heartFlank, value); }

        private bool heartFrontSeparator = false;
        public bool HeartFrontSeparator { get => heartFrontSeparator; set => SetProperty(ref heartFrontSeparator, value); }

        private bool heartFront = false;
        public bool HeartFront { get => heartFront; set => SetProperty(ref heartFront, value); }

        private bool heartBack = false;
        public bool HeartBack { get => heartBack; set => SetProperty(ref heartBack, value); }


        public int heartFunction = -1;

        public bool HeartFunctionNearFailur { get => heartFunction == 0; set => SetProperty(ref heartFunction, value ? 0 : -1); }
        public bool HeartFunctionWeak { get => heartFunction == 1; set => SetProperty(ref heartFunction, value ? 1 : -1); }
        public bool HeartFunctionCommon { get => heartFunction == 2; set => SetProperty(ref heartFunction, value ? 2 : -1); }
        public bool HeartFunctionStrong { get => heartFunction == 3; set => SetProperty(ref heartFunction, value ? 3 : -1); }

        public string NarrowDegreeInChinese
        {
            get
            {
                if (NarrowLess50)
                {
                    return "≤50%";
                }
                else if (Narrow25to75)
                {
                    return "25-69%";
                }
                else if (NarrowBig75)
                {
                    return "≥70%";
                }
                else
                {
                    return "未知";
                }
            }
        }

        public string RelatedVessleInChinese
        {
            get
            {
                string vessleName = "";
                if (RelatedVessleLAD)
                {
                    vessleName += "左前降支，";
                }
                if (RelatedVessleLCx)
                {
                    vessleName += "左回旋支，";
                }
                if (RelatedVessleRCA)
                {
                    vessleName += "右冠状动脉，";
                }
                if (RelatedVessleDJZ)
                {
                    vessleName += "左前降支的对角支，";
                }
                /*
                if (RelatedVessleZZG)
                {
                    vessleName += "左前降支的对角支，";
                }
                */
                return vessleName.TrimEnd('，');
            }
        }

        public string NarrowDescription
        {
            get
            {
                string narrowDesc = "";

                if (IsCvNarrow)
                {
                    // a+c+d+b&e
                    narrowDesc += String.Format("存在疑似冠脉狭窄波形。" +
                        "最大振幅下降比例为{0}。" +
                        "考虑{1}存在冠脉狭窄{2}可能。",  MaxDecrease, RelatedVessleInChinese, NarrowDegreeInChinese);
                }
                else
                {
                    if(PositiveLeadName == null || PositiveLeadName.Length == 0)
                    {
                        narrowDesc = "未出现疑似冠脉狭窄波形，考虑存在冠脉狭窄可能较小。";
                    }
                    else
                    {
                        narrowDesc = "未出现疑似冠脉狭窄波形，考虑冠脉狭窄可能较小，存在冠脉微循环障碍或其他因素引起心肌缺血。。";
                    }
                    return narrowDesc;
                }
                return narrowDesc;
            }
        }

        public string MIDescription
        {
            get
            {
                ///if (PositiveLeadName == null)
                //    return "";
                /*
                int nubmerOfPositiveAndBorderlineLead = 0;
                if (PositiveLeadName.Trim().Length > 0)
                {
                    nubmerOfPositiveAndBorderlineLead = PositiveLeadName.Split(',').Length;
                }

                if (nubmerOfPositiveAndBorderlineLead == 0)
                {
                    return "未出现阳性、临界导联，考虑排除较严重心肌缺血可能。";
                }
                
                string reason = "";
                if (MiReasonMicor || MiReasonNarrow || MiReasonOther)
                {
                    reason = String.Format("{0}", MiReason);
                }

                string position = "";
                if (HeartButtom || HeartFlank || HeartFrontSeparator || HeartFront || HeartBack)
                {
                    position = String.Format("{0}", MiPositionInChinese);
                }

                string miDesc = "";
                if(this.PositiveLeadName.Length>0)
                {
                    var number = this.PositiveLeadName.Split(',').Length;
                    // miDesc += string.Format("存在{0}条导联阳性/临界," , number);
                } 
                else
                {
                    if(PositiveLeadName!=null && PositiveLeadName.Length>0)
                    {
                        var number = this.CorrectedPositiveLeadNames.Split(',').Length;
                        // miDesc += string.Format("存在{0}条导联阳性/临界,", number);
                    }
                }
                */
                //if (this.CorrectedBorderLineLeadNames.Length > 0)
                //{
                //    miDesc += "存在临界导联：" + this.CorrectedBorderLineLeadNames + "，";
                //}

                string miDesc = MiDegreeInChinese;
                /*
                if (reason.Length > 0)
                {
                    miDesc += String.Format("考虑缺血原因为{0}。", reason);
                }
                */

                /*(
                var maxHrperc = float.Parse(MaxHrPercentage.Trim('%'));
                if(maxHrperc<85)
                {
                    miDesc += "\r\n";
                    miDesc += "（备注：在运动负荷状态下，未达到目标心率，考虑若达到目标心率风险程度随之增加）";
                }
                */
                return miDesc;
            }
        }
        private string MiReason
        {
            get
            {
                string reason = "";
                if (MiReasonMicor)
                {
                    reason += "微循环障碍，";
                }
                if (MiReasonNarrow)
                {
                    reason += "冠脉狭窄，";
                }
                if (MiReasonOther)
                {
                    reason += "其他，";
                }
                return reason.TrimEnd('，');
            }
        }
        private string MiDegreeInChinese
        {
            get
            {
                if(MiDegreeOther)
                {
                    return "考虑存在心肌缺血风险偏低。";
                }
                if (MiDegreeLow)
                {
                    return "考虑存在心肌缺血风险。";
                }
                if (MiDegreeMiddle)
                {
                    return "考虑存在轻度心肌缺血风险。";
                }
                if (MiDegreeHeavy)
                {
                    return "考虑存在心肌缺血风险偏高。";
                }
                if (MiDegreeVital)
                {
                    return "考虑存在严重心肌缺血风险。";
                }
                return "心肌缺血风险未知。";
            }
        }
        private string MiPositionInChinese
        {
            get
            {
                string place = "";
                if (HeartButtom)
                {
                    place += "下壁，";
                } 
                if (HeartFlank)
                {
                    place += "侧壁，";
                }
                if (HeartFrontSeparator)
                {
                    place += "前间壁，";
                }
                if (HeartFront)
                {
                    place += "前壁，";
                }
                if (HeartBack)
                {
                    place += "后壁，";
                }
                 place = place.TrimEnd('，');
                if(place.Length==0)
                {
                    place = "待定";
                }
                return place;
            }
        }

        public string InitAverageVoltage
        {
            get; set;
        }
        public string InitAverageVoltageOnlimb
        {
            get; set;
        }
        public string InitAverageVoltageOnChest
        {
            get; set;
        }
        public string InitVoltage
        {
            get; set;
        }
        public string MaxVoltage
        {
            get; set;
        }
        public string MedicineIn48H
        {
            get; set;
        }
        public string HeartFunctionDescription
        {
            get
            {
                return String.Format("最高电压为{0}（参考均值为6-8（女）/8-10（男）），QRS时限为{1}ms，结合临床，考虑心脏整体功能{2}。",
                     MaxVoltage, QrsDuration, HeartFunctionInChinese);
            }
        }

        private string HeartFunctionInChinese
        {
            get
            {
                if (HeartFunctionStrong)
                {
                    return "较强";
                }
                if (HeartFunctionCommon)
                {
                    return "一般";
                }
                if (HeartFunctionWeak)
                {
                    return "一般偏弱";
                }
                if (HeartFunctionNearFailur)
                {
                    return "较弱";
                }
                return "较弱";
            }
        }

        public string MinBP { get; set; }
        public string MaxBP { get; set; }

        public string MaxMets { get; set; }

        public string MaxO2Consume { get; set; }

        public string DukeRate { get; set; }

        public string FAT { get; set; }

        public bool ManualSaved { get; set; }

        public string AnnConclusion { get; set; }

        public string MaxHr { get; set; }
    }
}
