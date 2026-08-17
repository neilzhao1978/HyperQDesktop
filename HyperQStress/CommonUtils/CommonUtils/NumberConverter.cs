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
			string text = "--";
			if (!double.IsNaN(val))
			{
				if (round)
				{
					double num = 5.0 / Math.Pow(10.0, digits + 1);
					if (val > 0.0)
					{
						val += num;
					}
					else if (val < 0.0)
					{
						val -= num;
					}
				}
				text = Convert.ToString(val);
				NumberFormatInfo currentInfo = NumberFormatInfo.CurrentInfo;
				int num2 = currentInfo.NumberDecimalSeparator.Length;
				if (digits == 0)
				{
					num2 = 0;
				}
				int num3 = text.IndexOf(currentInfo.NumberDecimalSeparator);
				if (num3 > 0)
				{
					text = text.Substring(0, num3 + digits + num2);
				}
			}
			return text;
		}
	}
}
