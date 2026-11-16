namespace HyperqEngine
{
    /// <summary>
    /// The engine's result code (stress <c>Rcq.Code</c>, rest <c>RestHQData.ICMIDiagCode</c>). The original software
    /// has no names for them; these follow the summary text each one shows (Summary.Build).
    /// </summary>
    internal static class ResultCode
    {
        public const int QrsTooWide = 1;          // "Wide QRS duration"
        public const int HrRiseTooLow = 2;        // "Insufficient heart rate increase"
        public const int RestTooShort = 3;        // "Rest period is too short"
        public const int RecoveryTooShort = 4;    // "Recovery period is too short"
        public const int InvalidTimes = 5;        // "Invalid test onset/offset points" (not produced by this engine)
        public const int ExerciseTooShort = 6;    // "Invalid test onset/offset points"
        public const int PoorSignal = 7;          // "Insufficient signal quality" (rest: too few valid leads)
        public const int NotAvailable8 = 8;       // "HyperQ Summary Not Available" (not produced by this engine)
        public const int NotAvailable9 = 9;       // the same
        public const int Negative = 10;           // "HyperQ Changes within Normal Range"
        public const int Positive = 11;           // "Significant HyperQ Changes"
        public const int Equivocal = 12;          // "HyperQ Inconclusive" / "HyperQ Index equivocal"
        public const int NoTimeFrame = 13;        // "Invalid test onset/offset points": the analysis window is too short
        public const int NotAvailable14 = 14;     // "HyperQ Summary Not Available" (not produced by this engine)
        public const int NegativeViewData = 15;   // "HyperQ Negative (view data)" (not produced by this engine)
    }

    /// <summary>A stress lead's status (<c>Rcq.Status</c>, the trend curve colour in the analyzer).</summary>
    internal static class LeadStatus
    {
        public const int PostureChange = -2;      // never produced: RCQ.DetectSupineStand has no caller
        public const int Noisy = -1;              // grey
        public const int Negative = 0;            // blue
        public const int Positive = 1;            // red
    }

    /// <summary>A beat's class (CorrState.Build) and the per-lead correlation that marks an arrhythmic beat.</summary>
    internal static class BeatClass
    {
        public const int Unclassified = -1;
        public const int Arrhythmia = 0;
        public const int LifeThreatening = 5;     // an arrhythmic beat in a run (more than 3 within 5 s)
        public const int Normal = 10;
        public const double ArrhythmicCorr = -100.0;  // ExamineComplexes: the lead judged this beat arrhythmic
    }
}
