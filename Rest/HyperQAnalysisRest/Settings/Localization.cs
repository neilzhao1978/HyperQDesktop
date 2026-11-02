using System;
using CommonUtils;

namespace HyperQAnalysisRest.Settings
{
	public class Localization
	{
		public static bool WEIGHT_UNIT_KG = true;
		public static bool HEIGHT_UNIT_CM = true;
		public const float KG_2_LBS = 2.2046225f;

		public static string CultureHeightStr(float height)
		{
			if (height <= 0f)
			{
				return "";
			}
			if (HEIGHT_UNIT_CM)
			{
				return NumberConverter.Display(height, 0, round: true) + " cm";
			}
			float feetTotal = height * 3.28084f / 100f;
			float feet = (float)Math.Floor(feetTotal);
			float inches = (feetTotal - feet) * 12f;
			if (Math.Round(inches) == 0.0)
			{
				return NumberConverter.Display(feet, 0, round: true) + "' ft";
			}
			return NumberConverter.Display(feet, 0, round: true) + "' " + NumberConverter.Display(inches, 0, round: true) + "\" ft";
		}

		public static string CultureWeightStr(float weight)
		{
			if (weight <= 0f)
			{
				return "";
			}
			if (WEIGHT_UNIT_KG)
			{
				return NumberConverter.Display(weight, 1) + " kg";
			}
			return NumberConverter.Display(weight * 2.2046225f, 1, round: true) + " lbs";
		}
	}
}
