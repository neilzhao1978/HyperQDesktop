using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PrintPlugin.Util;

namespace PrintPlugin
{
    public enum CurveShape { 单峰, 双峰, 三峰, 多峰, 平直, 拖尾 }
    public static class CurveShapeExtensions
    {
        public static string ToLocalizedString(this CurveShape shape) => shape.ToString();
    }

    internal class Util
    {
        /// <summary>
        /// Converts a numeric lead index (0‒11) to its lead name in upper-case:
        ///     0 → I, 1 → II, …, 3 → AVR, 4 → AVL, 5 → AVF, 6 → V1, …, 11 → V6.
        /// Returns an empty string for an invalid index.
        /// </summary>
        public static string GetLeadName(int index)
        {
            if (!Enum.IsDefined(typeof(LeadName), index))
                return string.Empty;

            return ((LeadName)index).ToString().ToUpperInvariant();
        }
    }
}
