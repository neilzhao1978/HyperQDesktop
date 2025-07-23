using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PrintPlugin
{

    public static class DataItemExtensions
    {
        /// <summary>
        /// Attempts to convert every string property of <see cref="DataItem"/>—except Name—
        /// to a float and returns the minimum of all valid conversions.
        /// </summary>
        /// <param name="item">The DataItem instance to inspect.</param>
        /// <returns>
        /// The smallest parsed float, or <c>null</c> if no property could be parsed.
        /// </returns>
        public static float? TryGetMinNumericValue(this DataItem item)
        {
            if (item is null) throw new ArgumentNullException(nameof(item));

            // Grab all public string properties except "Name"
            PropertyInfo[] stringProps = typeof(DataItem)
                .GetProperties()
                .Where(p => p.PropertyType == typeof(string) &&
                            !string.Equals(p.Name, nameof(DataItem.Name), StringComparison.Ordinal))
                .ToArray();

            float min = float.MaxValue;
            bool anyParsed = false;

            foreach (PropertyInfo prop in stringProps)
            {
                string raw = prop.GetValue(item) as string;

                if (float.TryParse(
                        raw,
                        NumberStyles.Float | NumberStyles.AllowThousands,
                        CultureInfo.InvariantCulture,
                        out float value))
                {
                    anyParsed = true;
                    if (value < min) min = value;
                }
            }

            return anyParsed ? min : (float?)null;
        }
    }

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

}
