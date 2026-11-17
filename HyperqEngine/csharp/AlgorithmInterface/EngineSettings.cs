using System.Collections;

namespace AlgorithmInterface
{
    /// <summary>Engine parameter ids and sizes, as in the original AlgorithmInterface.dll.</summary>
    public class EngineSettings
    {
        public static int ES_DO_CALC_ICMI { get { return 199; } }

        public static int ES_INVALID_HR { get { return 0; } }

        public static int ES_INVALID_ROI { get { return 0; } }

        public static int ES_PR_DISTANCE { get { return 23; } }

        public static int ES_ST_DISTANCE { get { return 22; } }

        public static int ES_ENERGY_FACTOR { get { return 4; } }

        public static int ES_POWERLINE_FREQ { get { return 3; } }

        public static int ES_AVERAGE_HQ { get { return 41; } }

        public static int ES_AVERAGE_ST { get { return 21; } }

        public static int ES_SATURATION { get { return 5; } }

        public static int ES_SAMPLING_RATE { get { return 1; } }

        public static int ES_ONLINE_DELAY { get { return 143; } }

        public static int ES_SIZE_LONG_AVE_ECG { get { return 375; } }

        public static int ES_SIZE_AVE_ECG { get { return 1000; } }

        public static int ES_NO_EMG { get { return 4; } }

        public static int ES_NO_POWERLINE { get { return 2; } }

        public static int ES_NO_BASELINE { get { return 1; } }

        public static int ES_NO_PRE_PROCESSING { get { return 0; } }

        public static int ES_ANALYSIS_SEGMENT_DURATION { get { return 10; } }
    }
}

/// <summary>Setting name → engine parameter id, as BSPAppSettings.SetPropertyToEngine uses it (global namespace, as
/// in the original). The table was read from both analyzers' original AlgorithmInterface.dll (identical).</summary>
public class SettingName2AlgorithmIdConverter
{
    private readonly Hashtable _pName2Int = new Hashtable();
    private readonly Hashtable _pInt2Name = new Hashtable();

    private void Add2Converter(string name, int key)
    {
        _pName2Int.Add(name, key);
        _pInt2Name.Add(key, name);
    }

    public SettingName2AlgorithmIdConverter()
    {
        Add2Converter("ST_minChange", 71);
        Add2Converter("ST_minChangeUpslp", 26);
        Add2Converter("ST_minNumLeads", 30);
        Add2Converter("ST_NDRestDep", 28);
        Add2Converter("ST_NDRestDepLeads", 29);
        Add2Converter("ST_JMeasure", 22);
        Add2Converter("ST_nonValidLeads", 141);
        Add2Converter("HQ_MaxQRSROI", 53);
        Add2Converter("HQ_MinRelReduction", 62);
        Add2Converter("HQ_MinAbsReduction", 63);
        Add2Converter("HQ_MinOfSHRLeadsForSHRPatient", 64);
        Add2Converter("HQ_MaxOfSHRLeadsForNSHRPatient", 65);
        Add2Converter("HQ_MinValidLeadForNonSignificant", 66);
        Add2Converter("HQ_TimeFrameStartShift", 51);
        Add2Converter("HQ_TimeFrameEndShift", 52);
        Add2Converter("HQ_AdjAlgEnable", 68);
        Add2Converter("HQ_AdjAlgPercent", 54);
        Add2Converter("HQ_AdjLowHRAlg", 67);
        Add2Converter("HQ_PowerlineSTDTest", 145);
        Add2Converter("HQ_RAZThreshold", 212);
        Add2Converter("HQ_NoiseAvg", 217);
        Add2Converter("ECG_Powerline5060", 3);
        Add2Converter("ICMI_DoCalc", 199);
    }

    public int GetIdForName(string name)
    {
        object id = _pName2Int[name];
        return id == null ? -1 : (int)id;
    }

    public string GetNameForId(int key)
    {
        return (string)_pInt2Name[key];
    }
}

/// <summary>The second, internal name table of the original (global namespace). Neither analyzer uses it.</summary>
public class AlgorithmSettingName2IdConverter
{
    private readonly Hashtable _pName2Int = new Hashtable();

    public AlgorithmSettingName2IdConverter()
    {
        _pName2Int.Add("MinCorrelationValue", 12);
        _pName2Int.Add("MinLeadCorrelationValue", 13);
        _pName2Int.Add("PeakShift", 15);
        _pName2Int.Add("PeakShiftLong", 17);
        _pName2Int.Add("ST_NumSegForAvg", 21);
        _pName2Int.Add("HQ_NumSegForAvg", 41);
        _pName2Int.Add("HQ_FilterType", 43);
        _pName2Int.Add("PRDistance", 23);
        _pName2Int.Add("ST_minNumConsecutiveSeg", 24);
        _pName2Int.Add("ST_maxStd", 25);
        _pName2Int.Add("ST_horizSlope", 73);
        _pName2Int.Add("ST_MinRestElevationForND", 31);
        _pName2Int.Add("ST_MaxResSlopeForND", 32);
        _pName2Int.Add("ST_maxNanRatio", 27);
    }

    public int GetIdForName(string name)
    {
        object id = _pName2Int[name];
        return id == null ? -1 : (int)id;
    }

    public Hashtable GetNameCollection()
    {
        return _pName2Int;
    }
}
