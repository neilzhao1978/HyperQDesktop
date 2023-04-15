using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.bspFileFormat
{
    public static class DescriptionCode
    {
        public static IDictionary<HashSet<LeadName>, string> NarrowVessleDic;
        public static IDictionary<HashSet<LeadName>, string> NarrowDescDicSingle;
        public static int NarrowDescCountLimit = 2;
        
        public static int NarrowDescCountSingleLimit = 1;
        public static int MiRiskLimit = 10;
        public static int MiRiskDescCountLimit = 2;
        public const int ALL_FRONT_COUNT = 5;
        public static IDictionary<int, int> NarrowPercentageDic;
        public static IDictionary<int, int> MiRiskDescDic;
        public static IDictionary<HashSet<LeadName>, string> MiPositionDescDic;
        public static IDictionary<HashSet<LeadName>, string> MiPositionDescDicFront;
        static DescriptionCode()
        {
            HashSet<LeadName> leadNames1 = new HashSet<LeadName>() { LeadName.II, LeadName.III, LeadName.aVF };
            HashSet<LeadName> leadNames2 = new HashSet<LeadName> { LeadName.I, LeadName.aVL, LeadName.V5, LeadName.V6 };
            HashSet<LeadName> leadNames3 = new HashSet<LeadName> { LeadName.V1, LeadName.V2, LeadName.V3, LeadName.V4, LeadName.V5 };
            NarrowVessleDic = new Dictionary<HashSet<LeadName>, string>()
            {
                { leadNames1,"RCA,LCx"},
                { leadNames2,"DJZ,LCx"},
                { leadNames3,"LAD"}
            };

            NarrowDescDicSingle = new Dictionary<HashSet<LeadName>, string>()
            {
                { new HashSet<LeadName>{LeadName.I, LeadName.II,LeadName.III, LeadName.aVR, LeadName.aVL, LeadName.aVF, LeadName.V1,LeadName.V2,LeadName.V3,LeadName.V4,LeadName.V5,LeadName.V6},"考虑有存在冠脉狭窄的可能"}
            };

            NarrowPercentageDic = new Dictionary<int, int>()
            {
                {49,1},
                {65,2},
                {99,3}
            };

            MiPositionDescDic = new Dictionary<HashSet<LeadName>, string>()
            {
                { new HashSet<LeadName>{LeadName.II, LeadName.III,LeadName.aVF },"HeartButtom"},
                { new HashSet<LeadName>{LeadName.I, LeadName.aVL,LeadName.V5, LeadName.V6 },"HeartFlank"},
                { new HashSet<LeadName>{ LeadName.V1, LeadName.V2, LeadName.V3, LeadName.V4, LeadName.V5},"HeartFront"},
                { new HashSet<LeadName>{ LeadName.aVR},"HeartBack"},
            };

            MiPositionDescDicFront = new Dictionary<HashSet<LeadName>, string>()
            {
                { new HashSet<LeadName>{LeadName.V1, LeadName.V2,LeadName.V3 },"HeartFrontSeparator"},
                { new HashSet<LeadName>{LeadName.V3, LeadName.V4, LeadName.V5},"HeartFront"}
            };

            MiRiskDescDic = new Dictionary<int, int>()
            {
                { 0,0},
                { 1,0},
                { 2,0},
                { 3,1},
                { 4,1},
                { 5,2},
                { 6,2},
                { 7,3},
                { 8,3},
                { 9,3},
                { 10,3},
                { 11,3},
                { 12,3}
            };
        }
    }
}
