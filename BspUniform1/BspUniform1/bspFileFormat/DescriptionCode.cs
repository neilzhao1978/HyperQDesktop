using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.bspFileFormat
{
    public static class DescriptionCode
    {
        public static IDictionary<HashSet<LeadName>, string> NarrowDescDic;
        public static IDictionary<HashSet<LeadName>, string> NarrowDescDicSingle;
        public static int NarrowDescCountLimit = 2;
        
        public static int NarrowDescCountSingleLimit = 1;
        public static int MiRiskLimit = 10;
        public static int MiRiskDescCountLimit = 2;
        public const int ALL_FRONT_COUNT = 5;
        public static IDictionary<int, string> NarrowPercentageDic;
        public static IDictionary<int, string> MiRiskDescDic;
        public static IDictionary<HashSet<LeadName>, string> MiPositionDescDic;
        public static IDictionary<HashSet<LeadName>, string> MiPositionDescDicFront;
        static DescriptionCode()
        {
            HashSet<LeadName> leadNames1 = new HashSet<LeadName>() { LeadName.II, LeadName.III, LeadName.aVF };
            HashSet<LeadName> leadNames2 = new HashSet<LeadName> { LeadName.I, LeadName.aVL, LeadName.V5, LeadName.V6 };
            HashSet<LeadName> leadNames3 = new HashSet<LeadName> { LeadName.V1, LeadName.V2, LeadName.V3, LeadName.V4, LeadName.V5 };
            NarrowDescDic = new Dictionary<HashSet<LeadName>, string>()
            {
                { leadNames1,"考虑右冠状动脉（RCA）或左回旋支（LCx）存在狭窄可能；"},
                { leadNames2,"考虑左前降支的对角支或左回旋支（LCx）存在狭窄可能；"},
                { leadNames3,"考虑左前降支（LAD）存在狭窄可能；"}
            };

            NarrowDescDicSingle = new Dictionary<HashSet<LeadName>, string>()
            {
                { new HashSet<LeadName>{LeadName.I, LeadName.II,LeadName.III, LeadName.aVR, LeadName.aVL, LeadName.aVF, LeadName.V1,LeadName.V2,LeadName.V3,LeadName.V4,LeadName.V5,LeadName.V6},"考虑有存在冠脉狭窄的可能"}
            };

            NarrowPercentageDic = new Dictionary<int, string>()
            {
                {4,"(25%可能)"},
                {5,"(26-50%可能)"},
                {6,"(51-75%可能)"},
                {7,"(≥76%可能)"}
            };

            MiPositionDescDic = new Dictionary<HashSet<LeadName>, string>()
            {
                { new HashSet<LeadName>{LeadName.II, LeadName.III,LeadName.aVF },"考虑心肌细胞缺血范围累及下壁；"},
                { new HashSet<LeadName>{LeadName.I, LeadName.aVL,LeadName.V5, LeadName.V6 },"考虑心肌细胞缺血范围累及侧壁；"},
                { new HashSet<LeadName>{ LeadName.V1, LeadName.V2, LeadName.V3, LeadName.V4, LeadName.V5},"考虑心肌细胞缺血范围累及广泛前壁；"},
                { new HashSet<LeadName>{ LeadName.aVR},"考虑心肌细胞缺血范围累及下壁；"},
            };

            MiPositionDescDicFront = new Dictionary<HashSet<LeadName>, string>()
            {
                { new HashSet<LeadName>{LeadName.V1, LeadName.V2,LeadName.V3 },"考虑心肌细胞缺血范围累及前间壁；"},
                { new HashSet<LeadName>{LeadName.V3, LeadName.V4, LeadName.V5},"考虑心肌细胞缺血范围累及前壁；"}
            };

            MiRiskDescDic = new Dictionary<int, string>()
            {
                { 0,"考虑暂时心肌缺血风险偏低，在运动中后期冠脉血流储备功能不错，能及时供血，即使运动稍久供血仍较好。"},
                { 1,"提示存在一定心肌缺血风险"},
                { 2,"提示存在一定心肌缺血风险"},
                { 3,"提示有心肌缺血风险"},
                { 4,"提示有心肌缺血风险"},
                { 5,"提示有中高度心肌缺血风险"},
                { 6,"提示有中高度心肌缺血风险"},
                { 7,"有严重心肌缺血风险"},
                { 8,"有严重心肌缺血风险"},
                { 9,"有严重心肌缺血风险"},
                { 10,"有严重心肌缺血风险"},
                { 11,"有严重心肌缺血风险"},
                { 12,"有严重心肌缺血风险"}
            };
        }
    }
}
