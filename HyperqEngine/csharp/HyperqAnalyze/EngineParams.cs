namespace HyperqEngine
{
    /// <summary>
    /// Indices into the engine parameter table <c>F</c> (the original engine's <c>Get_Field(id)</c> ids; values in
    /// HyperqEngine\fixtures\, embedded in the exe). Names describe how the engine uses each one; a name in
    /// brackets is the analyzers' setting or the decompiled engine's name. Values: rest snapshot (/ stress if it differs).
    /// </summary>
    internal static class Param
    {
        // Signal
        public const int SampleRate = 1;                   // samples per second (1000)
        public const int PowerLineFreq = 3;                // power-line frequency, Hz (FILTER_POWERLINE / PowerLine) (50)
        public const int Gain = 4;                         // input gain: raw value x Gain = µV (DAQDevice.EnergyFactor: Edan 0.1575, Schiller 1) (set per device)
        public const int SatMax = 5;                       // saturation level; a sample at or above 99 % of it is saturated (32767)
        public const int PowerLineHarmonics = 87;          // power-line harmonics removed (8)
        public const int PowerLineWindow = 101;            // samples per power-line cancellation window (1000)
        public const int BaselineMedianLength = 103;       // streaming median removed from the detection buffer (301)
        public const int History = 144;                    // samples of the previous block kept in front of each block (2000)
        public const int ClearLeadOnPowerLineLoss = 145;   // non-zero: a lead whose SD falls below half by power-line removal is marked saturated (1)

        // R-wave detection
        public const int MinRr = 91;                       // samples: closer peaks are one beat (also DeleteShortRR) (199)
        public const int ShortRr = 92;                     // samples: below this a new peak must be at least 0.75 of the last (350)
        public const int ThresholdRingLength = 104;        // values in the adaptive threshold's ring (4000)
        public const int ThresholdSdFactor = 105;          // threshold = mean + factor x SD of the ring (1)
        public const int DetectionMedianLength = 106;      // median baseline removed before detection (150)
        public const int PeakAmplitudeFloor = 107;         // µV: minimum amplitude of a peak (100)
        public const int CoincidenceDistance = 131;        // samples: peaks of different leads this close are one beat (50)
        public const int MinCoincidentLeads = 132;         // leads that must see a beat (5)

        // Heart rate
        public const int MaxRrVariation = 134;             // largest RR SD / mean RR still giving a clean HR (0.15)
        public const int RrSdDivisor = 135;                // the RR SD limit is 2 / this, seconds (10)
        public const int MinHr = 136;                      // bpm: lowest HR; longer RR intervals are ignored (29)

        // Beat alignment and classification
        public const int MinBeatCorr = 12;                 // correlation for a beat to count as aligned / matching in a lead (0.9)
        public const int TemplateCorr = 18;                // correlation to count as the same beat shape (classification) (0.95)
        public const int TemplateUpdateCorr = 20;          // correlation for a beat to update the classification template (0.95)
        public const int QrsCompareLength = 84;            // samples - 1 of the QRS compared with the templates (200)
        public const int FineAlign = 190;                  // non-zero: fractional-sample alignment (FineAlign) (1)

        // Beat averaging
        public const int LongBeatStep = 7;                 // sample step of the long (decimated) beat (4)
        public const int MinAverageCorr = 13;              // a beat is averaged only when its lead correlation is at least this (0.9)
        public const int BeatLength = 14;                  // samples in an average beat (500)
        public const int PreR = 15;                        // samples before the R wave in an average beat (200)
        public const int PreRLong = 17;                    // samples before the R wave in the long beat (500)
        public const int AverageABlocks = 21;              // blocks in running average A (ST, fallback QRS window), at most 59 (6)
        public const int MinAverageABlocks = 33;           // blocks with beats needed for average A (3)
        public const int AverageBBlocks = 41;              // blocks in running average B (HQ, QRS window), at most 59 (90)
        public const int MinAverageBBlocks = 44;           // blocks with beats needed for average B (10)
        public const int MinBeatsPerBlock = 80;            // a block counts with this many averaged beats ... (5)
        public const int MinBeatShare = 81;                // ... or this share of its beats averaged (0.48)
        public const int BaselineLength = 82;              // samples of the baseline window before the QRS (20)
        public const int BaselineOffset = 83;              // start of the baseline window, from the beat start (140)
        public const int MinCorrelatedLeads = 85;          // a beat is averaged only when this many leads match its shape (3)

        // QRS window (QRSMarkers)
        public const int OnsetLevelPct = 150;              // %: the onset is where the slope falls to this level between its minimum and the peak (1)
        public const int OffsetLevelPct = 151;             // %: the same for the offset (5)
        public const int OnsetMarginMs = 152;              // ms moved back from the onset found (5)
        public const int OffsetMarginMs = 153;             // ms moved on from the offset found (10)
        public const int SlopeSmoothMs = 154;              // ms: moving-average width of the slope (50)
        public const int HeadSkipMs = 155;                 // ms at the beat start not searched (100)
        public const int TailSkipMs = 156;                 // ms at the beat end not searched (140)
        public const int MaxQrsWidth = 53;                 // samples: a wider QRS window gives result code 1 (HQ_MAX_QRS) (200; replaced by the maxQRS / MaxQRS setting)

        // HF-QRS (CalcHQ, ICMI, RAZ)
        public const int TailLength = 86;                  // samples of the noise window after the QRS (100)
        public const int TailGap = 88;                     // samples between the QRS window end and the noise window (50)
        public const int NoiseMinBlocks = 191;             // stress: blocks needed in a noise-controlled average (6)
        public const int NoiseMaxBlocks = 192;             // stress: widest noise-controlled average, blocks (60)
        public const int MaxTailNoise = 193;               // µV: max noise RMS (rest: lead valid; stress: average accepted) (0.375)
        public const int NoiseFallback = 194;              // stress, non-zero: lenient fallback when no average passes (0)
        public const int NoiseFallbackMinSnr = 195;        // stress: SNR needed by that fallback (0)
        public const int HilbertLowPassOrder = 200;        // order of the envelope's low-pass (when not in the constants dump) (3)
        public const int HilbertLowPassHz = 201;           // cut-off of that low-pass, Hz (60)
        public const int RazUseEdges = 202;                // non-zero: the envelope's first and last samples can be peaks (0)
        public const int MaxReliableTailNoise = 203;       // µV: rest, max noise RMS for a reported RAZ (1.5)
        public const int MinRoiSnr = 204;                  // rest: min HF RMS / noise RMS (0)
        public const int MinRoiRms = 205;                  // rest: min HF RMS, µV (0)
        public const int EnvelopeTrimMs = 208;             // ms trimmed from each end of the QRS window for the envelope (0)
        public const int MinRazPeakRatio = 219;            // rest: a dent counts only when its peak is at least this x the neighbouring peak (0.35)

        // Rest diagnosis (ICMIDiag.GetDiag)
        public const int RazThreshold = 212;               // RAZ (%) for a positive lead in older patients (HQ_RAZ_THRESHOLD) (8)
        public const int MinPositiveLeads = 214;           // positive leads for result code 11 (4)
        public const int MaxPositiveForNegative = 215;     // more positive leads than this give code 12 (equivocal) (3)
        public const int MinValidLeads = 216;              // fewer valid leads give code 7 (3)
        public const int RazAgeCenter = 220;               // age at the middle of the age correction (50)
        public const int RazYoungThreshold = 221;          // RAZ (%) for a positive lead in young patients (15)
        public const int RazAgeSlope = 222;                // steepness of the age correction (10)

        // Stress decision (RCQ; names as in BSP_Engine_Algorithm.Decompiled\README.md)
        public const int MaxNanRatio = 42;                 // share of NaN segments above which a lead is noisy (0.2)
        public const int ExtendTimeFrame = 46;             // non-zero: ExtendTimeFrame (not ported) (0)
        public const int LateralLeniency = 47;             // non-zero: leads III-aVF are not marked noisy (0)
        public const int TimeFrameStartShift = 51;         // s added to the stress onset for the window start (HQ_ONSET) (-100)
        public const int TimeFrameEndShift = 52;           // s added to the recovery onset for the window end (HQ_OFFSET) (20)
        public const int AdjAlgPercent = 54;               // target HR = rest HR + this x (MPHR - rest HR) (0.8)
        public const int MinSnr = 61;                      // min SNR for a positive lead (0)
        public const int MinRelReduction = 62;             // % relative drop for a positive lead (HQ_REL_REDUCTION) (50)
        public const int MinAbsReduction = 63;             // µV absolute drop for a positive lead (HQ_ABS_REDUCTION) (1)
        public const int MinPositiveLeadsStress = 64;      // positive leads for result code 11 (HQ_MIN_POS_LEADS) (3)
        public const int MaxPositiveForNegativeStress = 65; // positive leads allowed in a negative result (2)
        public const int MinValidLeadsStress = 66;         // HQ_MIN_VALID_LEADS; never read by the engine (9)
        public const int AdjLowHrAlg = 67;                 // non-zero: lower minRel for a low peak HR (the analyzers always send 1) (0)
        public const int AdjAlgEnable = 68;                // non-zero: close the window when HR reaches the target HR (1)
        public const int MaxNoise = 69;                    // µV: a segment with more noise RMS is dropped (1.5)
        public const int SubtractNoise = 70;               // non-zero: subtract the noise from the RMS (0)
        public const int MinHrRise = 111;                  // exercise HR must rise by this share over rest HR (code 2) (0.25)
        public const int MinPreOnsetSec = 112;             // s of rest needed before the onset (code 3) (0 / 150)
        public const int MinPostOffsetSec = 113;           // s of recovery needed (code 4) (0)
        public const int MinExerciseSec = 114;             // s of exercise needed (code 6) (150)
        public const int HrFractionOfMphr = 115;           // exercise HR must reach this share of MPHR (code 2) (0.8)
        public const int AgeCenter = 157;                  // age at the middle of the young-patient adjustment (40)
        public const int AgeTargetRel = 158;               // % min relative drop for young patients (60)
        public const int AgeSlope = 159;                   // steepness of that adjustment (2)
    }

    /// <summary>Units and fixed conversions used throughout the engine.</summary>
    internal static class Units
    {
        public const int BlockSeconds = 10;          // the engine analyses 10 s blocks; a stress trend has one value per block
        public const double SecondsPerMinute = 60.0;
        public const double MsPerSecond = 1000.0;
        public const double Percent = 100.0;
        public const int MphrBase = 220;             // maximum predicted heart rate = 220 - age
    }
}
