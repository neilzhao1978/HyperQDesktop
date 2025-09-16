using System;
using BspUniform1.AcdAnalysis;

public static class StressDepressionUtils
{
    // Max for 相对下降 (Relative Depression)
    public static float GetMaxRelativeDepression(LeadFloatResult relative)
    {
        return GetMaxValue(relative);
    }

    // Max for 绝对下降 (Absolute Depression)
    public static float GetMaxAbsoluteDepression(LeadFloatResult absolute)
    {
        return GetMaxValue(absolute);
    }

    // Internal shared logic
    private static float GetMaxValue(LeadFloatResult result)
    {
        if (result == null || result.Values == null || result.Values.Count == 0)
            return float.NaN;

        float max = float.NegativeInfinity;
        for (int i = 0; i < result.Values.Count; i++)
        {
            var v = result.Values[i];
            if (!float.IsNaN(v) && v > max)
                max = v;
        }

        return max == float.NegativeInfinity ? float.NaN : max;
    }
}