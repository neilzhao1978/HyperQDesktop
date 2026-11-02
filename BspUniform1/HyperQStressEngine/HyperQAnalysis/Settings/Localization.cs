namespace HyperQAnalysis.Settings
{
    using CommonUtils;
    using System;

    public class Localization
    {
        public static bool WEIGHT_UNIT_KG = true;
        public static bool HEIGHT_UNIT_CM = true;
        public const float KG_2_LBS = 2.204623f;

        public static string CultureHeightStr(float height)
        {
            if (height <= 0f)
            {
                return "";
            }
            if (HEIGHT_UNIT_CM)
            {
                return (NumberConverter.Display((double) height, 0, true) + " cm");
            }
            float single1 = (height * 3.28084f) / 100f;
            float num = (float) Math.Floor((double) single1);
            float num2 = (single1 - num) * 12f;
            if (Math.Round((double) num2) == 0.0)
            {
                return (NumberConverter.Display((double) num, 0, true) + "' ft");
            }
            return (NumberConverter.Display((double) num, 0, true) + "' " + NumberConverter.Display((double) num2, 0, true) + "\" ft");
        }

        public static string CultureWeightStr(float weight)
        {
            if (weight <= 0f)
            {
                return "";
            }
            if (WEIGHT_UNIT_KG)
            {
                return (NumberConverter.Display((double) weight, 1) + " kg");
            }
            return (NumberConverter.Display((double) (weight * 2.204623f), 1, true) + " lbs");
        }
    }
}

