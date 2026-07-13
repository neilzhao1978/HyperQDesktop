using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.bspFileFormat
{
    public class StressWaveTypeResult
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
        /// 有轻度心肌缺血
        /// 左前降支存在狭窄26-50%可能
    /// </summary>
        public string diagnosis { get; set; }
    }
}
