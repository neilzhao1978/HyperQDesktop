using System;
using System.Globalization;

namespace CommonUtils
{
	public class NumberConverter
	{
		public static short GetShort(byte[] data, int index)
		{
			return BitConverter.ToInt16(data, index);
		}

		public static float GetFloat(byte[] data, int index)
		{
			return BitConverter.ToSingle(data, index);
		}

		public static byte[] GetBytes(float data)
		{
			return BitConverter.GetBytes(data);
		}

		public static byte[] ConvertToByte(double val)
		{
			return BitConverter.GetBytes(val);
		}

		public static string Display(double val, int digits)
		{
			return Display(val, digits, round: false);
		}

		public static string Display(double val, int digits, bool round)
		{
			string displayText = "--";
			if (!double.IsNaN(val))
			{
				if (round)
				{
					double roundingOffset = 5.0 / Math.Pow(10.0, digits + 1);
					if (val > 0.0)
					{
						val += roundingOffset;
					}
					else if (val < 0.0)
					{
						val -= roundingOffset;
					}
				}
				displayText = Convert.ToString(val);
				NumberFormatInfo numberFormat = NumberFormatInfo.CurrentInfo;
				int separatorLength = numberFormat.NumberDecimalSeparator.Length;
				if (digits == 0)
				{
					separatorLength = 0;
				}
				int separatorIndex = displayText.IndexOf(numberFormat.NumberDecimalSeparator);
				if (separatorIndex > 0)
				{
					displayText = displayText.Substring(0, separatorIndex + digits + separatorLength);
				}
			}
			return displayText;
		}
	}
}
