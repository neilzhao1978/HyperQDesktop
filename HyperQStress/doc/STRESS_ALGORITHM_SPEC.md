# HyperQ Stress ECG processing — algorithm specification

Version: 2026-11-01. Scope: the Stress analyzer (`HyperQAnalysis.exe`) with the engine
`BSP_Engine_Algorithm.dll` (x86, 2021-09-23) and its wrapper `AlgorithmInterface.dll`
(v1.0.7936.34612), as shipped in `libs\` / `runtime\net48\`. Default settings from
`runtime\Config\bsp.properties`.

Status: written from the complete ILSpy decompilation of both DLLs (both keep their
algorithm code as IL, so it decompiles fully) and from the C# sources of this repo.
Stages 7–9 (HF-QRS measurement, noise-controlled trend, lead verdicts) were
re-implemented independently from this text and match the engine on the example
recording: largest RMS difference 0.000015 µV, identical drop, relative drop and
status for all 12 leads (section 11). Stages 1–6 are described from the code and their
outputs are shown for the example; they were not re-implemented.

Companion files: `stress_spec_example_hq_trend.csv` (final per-segment trend of the
example), `..\BSP_Engine_Algorithm.Decompiled\README.md` (field offsets of the RCQ
structures), `..\AlgorithmInterface.Decompiled\` (wrapper API).

## Contents

1. Overview and data flow
2. Input: reading an Edan recording
3. Engine configuration
4. Stage 1 — block feed and buffering
5. Stage 2 — preprocessing
6. Stage 3 — R-wave detection
7. Stage 4 — alignment and beat classification
8. Stage 5 — heart rate
9. Stage 6 — beat averaging
10. Stage 7 — QRS window
11. Stage 8 — HF-QRS measurement
12. Stage 9 — noise-controlled HF-QRS trend
13. Stage 10 — lead verdicts and patient summary (RCQ)
14. ST measurements (not part of the HyperQ verdict)
15. Outputs and persistence
16. Worked example: an Edan SE-1515 stress recording (45 岁, 男)
17. Notes for a reimplementation

Units: amplitudes in µV, time in samples at 1000 Hz (1 sample = 1 ms) unless stated.
A *segment* is one 10 s block; segment `s` covers seconds `[10·s, 10·s + 10)`.
Lead order everywhere: 0 I, 1 II, 2 III, 3 aVR, 4 aVL, 5 aVF, 6 V1 … 11 V6.

## 1. Overview and data flow

```
 Edan XML ──► DAQInterface.Edan (C#)        8 stored leads → 12 leads, 10 s blocks
                │ ECGData (counts)
                ▼
 AlgorithmInterface.HyperQEngineAdaptor ──► BSP_Engine_Algorithm (per 10 s segment)
   SetData / GetAnalyzedData                 Stage 1  buffer: 2 s history + 10 s new
                                             Stage 2  ×0.1575 µV, 50 Hz removal, baseline
                                             Stage 3  R-waves per lead → coincident beats
                                             Stage 4  template alignment, beat classes
                                             Stage 5  heart rate
                                             Stage 6  averaged beat per segment
                                             Stage 7  QRS onset/offset (once)
                │ SegmentData: averaged beat, beat count, HR (per segment)
                ▼
 C# handlers: AveECGHandler (stores beats), HRHandler (HR trend), HQHandler
                │ at the end of the recording, and every time the test is opened:
                ▼
 RecalcRCQWithNoiseRed (per lead) ──────────► Stage 8/9  HF-QRS RMS + noise per segment
 RecalcRCQ ─────────────────────────────────► Stage 10   lead status, summary type
                ▼
 HQGUIHandler: colours, 阳性/阴性 text, report
```

The engine also computes an "online" HF-QRS value per segment from a 150 s running
average (Stage 6) and an online RCQ. Those feed the live display only; the stored and
printed result always comes from Stages 8–10 run over the whole recording.

## 2. Input: reading an Edan recording

`EdanMetaDataParser` (metadata) and `DAQInterface.Edan.XmlFile` / `EdanECGInterface` /
`EdanDataTransform` (waveform).

- Reads `<sequence>` elements until the first `<derivation>` element (median beats
  follow it and are ignored). Lead codes `MDC_ECG_LEAD_I`, `_II`, `_V1` … `_V6`; the
  `<digits>` text is the waveform in ADC counts, read as floats.
- Sampling rate is fixed at **1000 Hz**. The XML's `<increment>` is not read.
- The count-to-µV factor is **0.1575 µV/count**, a constant of the Edan device class
  passed to the engine as `ES_ENERGY_FACTOR` (field 4). The XML's `<scale>` is not read;
  SE-1515 files carry the same value.
- Derived leads, per sample, in counts: III = II − I, aVR = −(I + II)/2,
  aVL = I − II/2, aVF = II − I/2. If |I| or |II| ≥ 0.99 × 32767 the derived value is
  32767 (saturated).
- Blocks of 10 000 samples are passed on. Reading stops when fewer than 10 000 samples
  remain **or exactly 10 000 remain** (`_readPos + 10000 >= length`); the tail is not
  analysed.
- Pacemaker flags are all false for Edan.
- Metadata: `<exerciseTime value="onset recovery">` gives `StartStress` and
  `StartRecovery` in seconds from the recording start; `<age>` gives the age.
  `MPHR = 220 − age` (`HRHandler.GetAlgTargetHR`; age < 0 → 0, age > 150 → 0).

## 3. Engine configuration

The engine keeps one global table `Main_Config` filled by `SetDefaultValues(1000)`.
`BSPAppSettings.SetPropertyToEngine` overrides some fields from `bsp.properties` before
`StartTest`. Fields used by the stages below:

| id | name (wrapper) | value used | meaning | set from |
|---|---|---|---|---|
| 1 | — | 1000 | sampling rate | — |
| 3 | ECG_Powerline5060 | 50 | mains frequency, Hz | `FILTER_POWERLINE` |
| 4 | — | 0.1575 | µV per count | device class |
| 5 | — | 5000 | saturation level, µV | — |
| 7 | — | 4 | decimation of the long average | — |
| 12 | MinCorrelationValue | 0.9 | beat counts as aligned | — |
| 13 | MinLeadCorrelationValue | 0.9 | beat enters a lead's average | — |
| 14 | — | 500 | averaged beat length, samples | — |
| 15 | PeakShift | 200 | R position in the averaged beat | — |
| 17 | PeakShiftLong | 500 | R position in the long average | — |
| 18, 20 | — | 0.95 | template start / update correlation | — |
| 21 | ST_NumSegForAvg | 6 | ST running average, segments | — |
| 41 | HQ_NumSegForAvg | 15 | online HQ running average, segments | — |
| 43 | HQ_FilterType | 3 | HF filter in the frequency domain | — |
| 44 | — | 10 | valid segments needed of the 15 | — |
| 51 | HQ_TimeFrameStartShift | −100 s | RCQ window start before onset | `HQ_ONSET` |
| 52 | HQ_TimeFrameEndShift | +20 s | RCQ window end after recovery start | `HQ_OFFSET` |
| 53 | HQ_MaxQRSROI | 110 (engine default 120) | widest QRS accepted, ms | `HQ_MAX_QRS` |
| 54 | HQ_AdjAlgPercent | 0.8 | target HR fraction | — |
| 62 | HQ_MinRelReduction | 50 % | relative drop threshold (start value) | `HQ_REL_REDUCTION` |
| 63 | HQ_MinAbsReduction | 1.0 µV | absolute drop threshold | `HQ_ABS_REDUCTION` |
| 64 | HQ_MinOfSHRLeadsForSHRPatient | 3 | positive leads for 阳性 | `HQ_MIN_POS_LEADS` |
| 66 | HQ_MinValidLeadForNonSignificant | 9 | **never read by the engine** | `HQ_MIN_VALID_LEADS` |
| 67 | HQ_AdjLowHRAlg | 1 (engine default 0) | lower threshold for low peak HR | always 1 |
| 68 | HQ_AdjAlgEnable | 1 | close window at target HR | — |
| 69 | — | 1.5 µV | segment noise limit in RCQ | — |
| 80, 81 | — | 5, 0.48 | segment valid with ≥ 5 beats or ≥ 48 % of beats | — |
| 82, 83 | — | 20, 140 | PR baseline window: 20 samples at R − 60 | — |
| 84 | — | 200 | QRS correlation window − 1 | — |
| 85 | — | 3 | leads that must agree before a beat is averaged | — |
| 86, 88 | — | 100, 50 | HF noise window: 100 samples from QRS end + 50 | — |
| 87 | — | 8 | mains harmonics removed | — |
| 91, 92 | — | 199, 350 | R-wave refractory distances | — |
| 101 | — | 1000 | mains removal block length | — |
| 103 | — | 301 | baseline median length, samples | — |
| 104, 105 | — | 4000, 1.0 | detection threshold window, k (mean + k·sd) | — |
| 106, 107 | — | 150, 100 | detection median length; minimum amplitude, µV | — |
| 111, 115 | — | 0.25, 0.8 | HR-rise and HR/MPHR limits of summary type 2 | — |
| 112–114 | — | 150, 0, 150 | minimum pre-exercise / post / exercise time, s | — |
| 131, 132 | — | 50, 5 | cross-lead coincidence window, leads | — |
| 134–136 | — | 0.15, 10, 29 | HR: max RR CV, RR sd limit 2/10 s, minimum HR | — |
| 144 | — | 2000 | history samples kept between blocks | — |
| 145 | HQ_PowerlineSTDTest | 1 | lead-quality test after mains removal | — |
| 150–156 | — | 1, 5, 5, 10, 50, 100, 140 | QRS marker parameters (Stage 7) | — |
| 157–159 | — | 40, 60, 2 | age adjustment of the relative threshold | — |
| 190 | — | 1 | sub-sample fine alignment on | — |
| 191–193 | — | 6, 60, 0.7 | noise-controlled trend: min/max segments, noise limit µV | — |
| 194, 195 | — | 0, 2.7 | fallback for noisy segments (off) | — |

Only fields with a name in the wrapper's converters can be changed from the
application; all others are fixed at the defaults above.

## 4. Stage 1 — block feed and buffering

`DataManager.AnalysisWork`: for each 10 000-sample block, `SetData` then
`GetAnalyzedData`. The engine (`BspAlgorithm.AnalyzeData`) analyses one segment per call
once 10 000 samples are available.

Each lead's working buffer is 12 000 samples: the last 2 000 samples of the previous
block (history) followed by the 10 000 new ones. A segment's beats are those detected
at buffer positions `[1000, 11000)`, so each segment's beats lag its samples by 1 s,
and beats near a block edge are found exactly once.

## 5. Stage 2 — preprocessing

`PreProcess.SetNewData` / `GetDataForProc` / `GetDataForAvg`.

1. **Scaling:** `x = counts × 0.1575` (µV).
2. **Baseline estimate:** running median of **301 samples** (0.3 s), centred, computed
   sample by sample as data arrive.
3. **Mains removal** (`PowerLine.ClearPowerlineInterference`), per lead, in consecutive
   1000-sample blocks: for each harmonic `h = 50, 100, …, 400 Hz` (8 harmonics),
   `a = Σ x[k]·cos(2πhk/1000)`, `b = Σ x[k]·sin(2πhk/1000)`, then
   `x[k] −= 2·(a·cos(2πhk/1000) + b·sin(2πhk/1000)) / 1000`. This is a least-squares
   removal of a constant-amplitude sinusoid per second.
4. **Saturation:** a sample is invalid when |x| > 0.99 × 5000 = 4950 µV.
5. **Lead quality per segment:** the whole segment of a lead is marked invalid when
   fewer than 80 % of its samples are valid, or (field 145 on) when mains removal
   reduced the standard deviation to below half (`sd_after / sd_before < 0.5`). III, aVR,
   aVL and aVF are also invalid wherever I or II is.
6. **Two output signals:**
   - *processing signal* = mains-cleaned − 301-sample median. Used by Stages 3–4.
   - *averaging signal* = mains-cleaned only (no median subtraction). Used by Stage 6,
     which removes the baseline itself.

The engine also has a notch 49–51 Hz, a 30 Hz and a 125 Hz low-pass for its display
output (`GetDataForDisplay`); they do not affect the analysis.

**IIR filters** (used in Stages 3, 4 and 7) are Butterworth designs built at run time
(`IIR.BuildIIRFilter`: analogue poles on the unit circle, bilinear transform with
pre-warping `2·tan(π·fc/fs)`), applied forward and backward (`Filters.filtfilt`, zero
phase). Types: 1 low-pass, 2 band-pass, 3 high-pass, 4 band-stop.

## 6. Stage 3 — R-wave detection

`BspAlgorithm.DetectQRSComplexes`, `PeakDetection.DetectQRSComplexes`,
`HeartRate.ChkCoincident`, `HeartRate.DeleteShortRR`.

Per lead, on the 12 000-sample processing signal:

1. `y = x − median₁₅₀(x)` (150-sample running median removed), then a 13-point median
   smoothing, then a zero-phase 3rd-order 30 Hz Butterworth low-pass, then `y = |y|`.
2. Adaptive threshold `T = mean(y) + 1.0·sd(y)` over a sliding window of the last 4000
   samples (initialised from the first 4000 samples of the first block).
3. A sample `j` is a candidate when `y[j]` is a local maximum, `y[j] > T`,
   `y[j] < 5000`, `|x[j]| > 100 µV`, `|y[j]| > 50 µV`, and no sample in `j ± 10` is
   saturated.
4. Merging with the previous accepted peak `p` (amplitude `A_p`):
   - `j − p < 199`: keep the larger one.
   - `199 ≤ j − p < 350`: replace `p` if `A_p / A_j < 0.5`; add `j` if `A_j / A_p > 0.75`.
   - `j − p ≥ 350`: add `j` if `A_j / A_p > 0.3` or `j − p > 1000`.

Across leads:

5. All leads' peaks are pooled and sorted. Peaks within 50 samples of a cluster's first
   peak form one beat at the cluster's mean position. A beat needs peaks from **at least
   5 leads**; a cluster of 3–4 leads is accepted only if it is not earlier than
   `previous beat + previous RR − 25` samples.
6. Beats closer than 199 samples are merged into their midpoint.
7. Beats at buffer positions `[1000, 11000)` belong to this segment. With fewer than
   2 beats the segment ends here: no average and HR 0.

## 7. Stage 4 — alignment and beat classification

`BspAlgorithm.AlignComplexes`, `PeakAlignment`, `BspAlgorithm.BuildCorrelationMatrix`,
`ExamineComplexes`.

**Alignment on the 5 main leads V3, V4, V5, V6, II** (fixed table `MainLeadInd`):

- Signal: zero-phase 3rd-order Butterworth band-pass 20–70 Hz.
- QRS window: 201 samples centred on R (R − 100 … R + 100).
- **Start-up:** the first beats are collected until 10 windows exist of which at least
  8 correlate > 0.9 with the newest one, and the window does not look periodic
  (mains). The first beat is set when at least 3 of the 5 leads have such a start.
  Until then no beat is aligned; in the example this left segment 0 with no averaged
  beats.
- **Template:** running sum of the last 100 accepted windows.
- **Per beat:** cross-correlation of the template with the beat's window over lags
  ±200; the best lag `d` moves R by `−d` if `|d| < 100`. A sub-sample correction comes
  from a 5-point parabola fitted to the correlation peak (field 190). The lead with the
  highest correlation decides R; the beat is **aligned** if that correlation > 0.9
  (field 12). The template is updated when the beat correlates > 0.95 (field 20).

**Per-lead correlation, all 12 leads** (`ExamineComplexes`):

- Signal: zero-phase 3rd-order 30 Hz low-pass. Window: 201 samples around R.
- A per-lead template (sum of the last 10 accepted beats) is started once 10 aligned
  beats have been collected and enough of them agree > 0.95 (field 18). It is updated
  when an aligned beat correlates > 0.95 (field 20).
- Each beat gets the lead's Pearson correlation with that template, or −100 when it is
  judged arrhythmic for that lead.
- **Approved count** of a beat = number of leads with correlation > 0.9 (0 if the beat is
  not aligned).
- **Beat class:** 10 (normal, used) if aligned or approved count > 1; else −1. Arrhythmia
  detection may set other classes (event codes 0–7, e.g. 6/7 for noise start/end).
  Arrhythmia events go to the segment output and play no part in HyperQ.

## 8. Stage 5 — heart rate

`HeartRate.CalcHeartRate`, per segment.

- RR intervals between consecutive beats of class ≠ −1, including the last beat of the
  previous segment. If fewer than 25 % of the beats qualify, all beats are used.
- Intervals longer than 60/29 s are ignored. `HR = 60 / mean(RR)`; needs at least 2
  intervals.
- `noisyHR = HR`. `HR` is set to 0 if the RR coefficient of variation > 0.15 or
  sd(RR) > 0.2 s; both are 0 if HR ≤ 29.
- The C# side stores 0 as NaN. **The HyperQ stages use `noisyHR`**
  (`HRHandler.GetNoisyHRData`).

## 9. Stage 6 — beat averaging

`BuildLeadData.BuildSegmentFromECG` / `GetSegmentData`, per lead, on the averaging signal.

1. **Baseline:** for every beat, the PR level = mean of 20 samples at R − 60 … R − 41.
   A straight line is drawn between consecutive PR levels (continuing from the previous
   segment) and subtracted from the signal.
2. **Beat acceptance:** only beats 1 … n−1 of the segment are considered; the last
   beat of a segment is never averaged. A beat enters this lead's average when its
   approved count ≥ 3,
   this lead's correlation ≥ 0.9, and its 500-sample window R − 200 … R + 299 contains
   no invalid sample. Each window has its own PR level subtracted again and is shifted
   by the sub-sample correction (field 190).
3. **Segment average** = sum of accepted windows / count (500 samples, R at index 200).
   The segment is **valid** if count ≥ 5 or count ≥ 0.48 × (beats − 1); otherwise its sum and
   count are set to 0. `SegmentData.GetNumComplex` reports the count (0 for an invalid
   segment).
4. **Running averages** over the last segments (sum of beats / sum of counts):
   - ST average: last 6 segments, needs ≥ 3 valid.
   - Online HQ average: last 15 segments, needs ≥ 10 valid.
   - A long average (375 samples decimated by 4, R − 500 … R + 999) over 6 segments, for
     display.

The C# `AveECGHandler` stores every segment average with its count. **This stored
per-segment average is the input of Stages 8–9.**

## 10. Stage 7 — QRS window

`BspAlgorithm.DetectROIHQ`, `QRSMarkers.GetLeadROI` / `GetGlobalROI`. This runs once:
the first time the online HQ average exists for ≥ 10 leads (or > 6 leads after segment
15). The result is then frozen for the whole test.

Per lead, on the 500-sample HQ-averaged beat `a`:

1. `f` = zero-phase 3rd-order 45 Hz low-pass of `a`. Add ±0.025·sd(f), alternating
   sign, to the first 100 and the last 140 samples (keeps the slope there from being
   exactly flat).
2. Slope `s[k] = |f[k+1] − f[k]|`, smoothed with a 50-sample moving average.
3. `max` = largest smoothed slope between the edges, at `kmax`. `min1` = smallest slope
   before `kmax` (at `k1`), `min2` = smallest after it (at `k2`). `m` = mean of the
   smoothed slope over `500 − (k2 − k1)` samples starting at `k1`.
4. **Onset:** the last `k` before the slope first exceeds 1.25·m where 3 consecutive
   slopes ≤ `min1 + 1 % · (max − min1)`, then `k − 5 + 25`.
   **Offset:** scanning back from the end, the first `k` after the slope falls below
   1.25·m where 3 consecutive slopes ≤ `min2 + 5 % · (max − min2)`, then `k + 10 − 25`.
   The lead fails if onset ≥ `kmax` or offset ≤ `kmax`.

Across leads: the **onset** is the earliest lead onset that has another lead within 15
samples (isolated early outliers are skipped); the **offset** is the latest offset with a
neighbour within 15 samples.

The window is reported relative to R (`QRSPos1/2` = onset − 200, offset − 200) and
stored in the `_bsp`. **QRS width = offset − onset + 1.** The user can change it in
QRS Edit.

## 11. Stage 8 — HF-QRS measurement

`CalcHQ.CalcHQValues` (with HQ_FilterType 3 → `CompFFTFilter`). Input: one 500-sample
averaged beat `a` and the QRS window `[on, off)` in beat samples (R at 200).

1. **Band-pass 150–250 Hz in the frequency domain.** Zero-pad `a` to N = 512, FFT,
   multiply real and imaginary parts by `H(i)`, unscaled inverse FFT, keep the real
   part of the first 500 samples:
   ```
   H(0) = 0
   H(i) = H(N−i) = 1/sqrt(1 + (N·0.15/i)^40) · (1 − 1/sqrt(1 + (N·0.25/i)^100)) / N,   i = 1..256
   ```
   Bin `i` is `i·1000/512` Hz. The first factor is an order-20 Butterworth-shaped
   high-pass at 150 Hz; the second, a steep low-pass at 250 Hz. The filter is zero-phase
   and circular (FFT wrap-around).
2. **RMS** = `sqrt( Σ_{k=on}^{off−1} hf[k]² / (off − on) )`. Note the end is exclusive.
3. **Noise** = RMS of `hf` over `[off + 50, off + 150)`, the 100 ms after the QRS where
   no HF-QRS energy is expected.
4. **HQ map** (trend picture only): `sqrt` of `hf²` smoothed by an 8-tap
   Hamming-windowed FIR (`Filters.FIR_NoPhase`, edges scaled by the share of taps
   present), over `[on, off)`.

## 12. Stage 9 — noise-controlled HF-QRS trend

`BspAlgorithm.NoiseControledHQ` → `AvgEcg_noise.Calculate`, called per lead by
`HQHandler.RecalcDataNoiseRedAlg` with all stored segment averages. This produces the
**final RMS and noise value of every segment**: the RMS trend curve, and the input of
Stage 10.

For lead L and segment i (`avg[s]` = stored average, `cnt[s]` = beats in it):

```
sum  = avg[i];  good = (cnt[i] > 0 ? 1 : 0);  missing = 0
for m = 1 .. 29:
    if i − m ≥ 0 and i + m < nBlocks:
        for s in (i + m, i − m):
            if cnt[s] > 0: sum += avg[s]; good += 1   else: missing += 1
    if good < 6 or good / (good + missing) ≤ 0.7: continue
    (rms, noise) = Stage 8 on sum
    if noise / good < 0.7 µV:
        RMS[i] = rms / good;  Noise[i] = noise / good;  stop
RMS[i] stays NaN if no m qualifies
```

So each segment's value is the HF-QRS of the plain mean of a **symmetric** window of
segment averages around it. The window is at least 7 segments (70 s): `good ≥ 6` is
first reachable at m = 3. It widens 20 s at a time until the averaged beat's noise is
below 0.7 µV, up to ±29 segments. Consequences:

- The first segments are NaN: the window must be symmetric, so segments 0–2 never reach
  6 good segments.
- `nBlocks` is a multiple of 30: `AveECGHandler` keeps averages in objects of 30
  segments and passes unfilled slots as empty (`cnt = 0`). At the end of a recording
  these slots count as *missing* but still let the window extend. In the example
  segment 69 gets a value because of them and segments 70–71 do not.
- The fallback for noisy segments (field 194) is off, so a segment whose noise never
  falls below 0.7 µV stays NaN.

## 13. Stage 10 — lead verdicts and patient summary (RCQ)

`BspAlgorithm.RecalcRCQ` → `RCQ.CalcRCQParams` (AppType 101 = stress). Inputs:
`RMS[12][n]`, `Noise[12][n]` from Stage 9, `HR[n]` = noisyHR, QRS window, onset `t_on`,
recovery start `t_off`, MPHR, n = number of segments. Field offsets are in
`..\BSP_Engine_Algorithm.Decompiled\README.md`.

### 13.1 Analysis window (`GetTimeFrame`)

```
onsetSeg = round(t_on / 10)
startSeg = max(0, round((t_on − 100) / 10))           # HQ_ONSET
endSeg   = min(n, round((t_off + 20) / 10))           # HQ_OFFSET; endSeg = n if t_off < t_on
lastSeg  = min(n, round(t_off / 10))
```

HR rule (fields 68 and 54):

- `restHR` = mean of HR > 0 over segments `[0, floor(t_on/10))`.
- `targetHR = restHR + 0.8·(MPHR − restHR)`.
- Walk `i` from `max(2, max(startSeg, onsetSeg))` to `min(lastSeg, n − 2) − 1`. Take
  `v = HR[i]`, replaced by the 5-point median when they differ by more than 5 bpm. While
  `v < targetHR` (or NaN), `below = i`; stop at the first `v ≥ targetHR`.
- If `below = lastSeg − 1`, increase it by one. Then `endSeg = min(endSeg, below + 2)`.

The window is valid when `endSeg − startSeg ≥ 2`.

### 13.2 Relative threshold (`CalcRelThreshold`)

```
r      = max(HR over all n segments) / (0.85 · MPHR)
minRel = min(HQ_REL_REDUCTION, max(40, HQ_REL_REDUCTION · r²))       # HQ_AdjLowHRAlg = 1
minRel = minRel − (60 − HQ_REL_REDUCTION) · (1/(1 + e^(−2·(age − 40))) − 1)   # age = 220 − MPHR
```

A patient who did not reach 85 % of MPHR gets a lower bar, never below 40 %. Patients
younger than about 40 get a higher one, up to +10 points.

### 13.3 Per lead (`CalcRCQPerLead`, `BuildDiffArray`)

1. `RMS[s]` = NaN where `Noise[s] > 1.5 µV`. `SNR = max(RMS/Noise)` over `[0, endSeg)`.
2. For every baseline candidate `i ∈ [startSeg, endSeg)`:
   `nadir(i) = min RMS[j]` over `j = max(i, floor(t_on/10)) … endSeg` **inclusive**,
   NaN skipped; `drop(i) = RMS[i] − nadir(i)`.
3. The candidate with the largest drop gives `drop` (µV) and `rel = 1 − nadir / RMS[i*]`.
   It also gives `maxDiffInd = i*` (baseline) and `minDiffInd` (nadir), which are the
   arrow on the trend graph. No valid pair → drop = rel = 0.
4. `nanRatio` = number of NaN RMS values in `[startSeg, endSeg)` divided by
   `endSeg − startSeg + 1`.

### 13.4 Lead status (`CalcRCQ`) — the curve colour

```
aboveAbs = round(10·drop) ≥ 10·HQ_ABS_REDUCTION
if SNR is NaN:                                         −1 Noisy    (grey)
elif round(100·rel) ≥ minRel and aboveAbs:              1 Positive (red)
elif nanRatio > 0.2:                                   −1 Noisy    (grey)
else:                                                   0 Negative (blue)
```

The orange "显著下降" curve is drawn by the C# side (`RMSGraph.UpdateDiffRelLabel`). It
uses the same thresholds without rounding and without the noise test.

### 13.5 Patient summary (`HyperQInterpretation`), first match wins

`nPos` = leads with status 1; `nNoisy` = leads with status −1/−2.

| type | condition | shown as (`HQGUIHandler`) |
|---|---|---|
| 13 | window invalid | 无效测试起始点/偏移点 |
| 6 | `t_off − t_on < 150 s` | 无效测试起始点/偏移点 |
| 1 | QRS width `QRSPos2 − QRSPos1 + 1 > HQ_MAX_QRS` | 宽 QRS 持续时间 |
| **11** | `nPos ≥ HQ_MIN_POS_LEADS` | **阳性** (red) |
| 2 | HR filtered by a 5-point median (samples > 10 bpm off replaced, 0 → NaN), then peak HR over segments `floor(t_on/10) … floor(t_off/10)`: peak ≤ 1.25 × min HR before `floor(t_on/10)`, or peak < 0.8 × MPHR | 心率增加不足 |
| 3 | `t_on < 150 s` | 休息期过短 |
| 4 | recording ends before `t_off` (threshold 0, never true) | 恢复期过短 |
| 12 | `nPos > 2` (unreachable with HQ_MIN_POS_LEADS 3) | HyperQ指数不明确 |
| 7 | `nPos > 0 and nPos + nNoisy > 2`, or `nPos = 0 and nNoisy > 3` | 信号质量欠佳 |
| **10** | otherwise | **阴性** |

For every type except 10 and 11, the result line reads 以下因素可能影响结果，请结合临床综合判断
followed by the reason.

Retry for type 7: `InterpolateRCQ` fills NaN gaps (piecewise cubic) in leads with
`nanRatio < 0.5`, provided the gaps form a smooth pattern and the result stays > 0.
Steps 13.3–13.5 then run once more and their result stands. Rows 1, 2 and 11 were
checked against the engine on the example (types 1 and 2); the other rows are taken
from the decompiled code.

## 14. ST measurements (not part of the HyperQ verdict)

`CalcST.CalcValues`, per lead, on the 6-segment ST average, after the QRS window exists:

- ST level (mm, 100 µV = 1 mm) = `[a(off + 60) − a(on − 10)] / 100`, i.e. J + 60 ms
  against the PR point 10 ms before QRS onset.
- Relative level = level − the first level of the test.
- Slope = least-squares slope over the 60 samples after QRS offset.
- T-wave direction; and a change code from fields 22–32 and 71–73.

These values are stored per segment and shown on the ST display. The printed ST
conclusion (运动负荷试验结论) comes from Edan's own measurements in ENS, not from here.

## 15. Outputs and persistence

`StoreTests.Save` writes the `_bsp`:

- QRS window `QRSPos1/2`, `StartStress`, `StartRecovery`.
- The HQ trend (Stage 9 RMS and noise per segment), the HR trend (HR and noisyHR), the
  HQ map, and the per-segment averaged beats with counts.

No lead status or summary is stored. Each time a test is opened, `DataManager.Load` →
`RepeatAnalysis` → `HQHandler.RecalculateData` runs Stages 9 and 10 again with the
current `bsp.properties`. A threshold change therefore changes old tests too.

## 16. Worked example: an Edan SE-1515 stress recording (45 岁, 男)

Produced on 2026-11-01 with the shipped engine, driven exactly as Section 2 and
`DataManager` describe, by `tools\StressTrace` (see `tools\README.md`, section 3):
`StressTrace.exe <recording.xml> <outDir> 110`. The values were cross-checked against
`HyperQAnalysisCli`, whose `_bsp` trend and HR values are identical. Full Stage 9
output: `stress_spec_example_hq_trend.csv`.

**Recording.** Edan SE-1515, 725 244 samples per lead at 1000 Hz (725.2 s), scale
0.1575 µV/count. The first samples of lead I are 562, 488, 486 counts = 88.5, 76.9,
76.5 µV. `exerciseTime="181 541"`: exercise from 181 s, recovery from 541 s. Age 45 →
MPHR 175. 72 segments are analysed (0–720 s); the last 5.2 s are not.

**Stages 1–6.** Per segment, beats in the averaged beat (I, II, V1–V6 / HR):

| seg | time | noisyHR | beats used |
|---|---|---|---|
| 0 | 0–10 s | 79.9 | 0 in every lead: alignment start-up (Stage 4) |
| 1 | 10–20 s | 82.2 | 13, V1 0 |
| 2–17 | rest | 77–81 | 12–13 |
| 30 | 300 s | 104.9 | 17 |
| 42 | 420 s | 116.3 | 18, V1 8 (V1 noisy during exercise) |
| 51 | 510 s | 125.7 (peak) | 20 |
| 71 | 710 s | 88.9 | 13 |

**Stage 7.** The online 150 s HQ average first exists for segment 10 (10 valid of 15).
The QRS window is detected there: **−48 … +65 ms** around R (beat samples 152–265),
width **114 ms**. RMS uses samples 152–264 and noise uses 315–414.

**Stages 8–9.** Final RMS [µV] / noise [µV]; the window is 7 segments (70 s) almost
everywhere: 6 at the edges, 9 for lead III at segments 38–40.

| seg | t [s] | HR | II | aVF | V2 | V5 | noise II | noise V5 |
|---|---|---|---|---|---|---|---|---|
| 0–2 | 0–20 | ~80 | NaN | NaN | NaN | NaN | | |
| 3 | 30 | 77.0 | 7.39 | 7.10 | 2.58 | 6.43 | 0.33 | 0.21 |
| 8 | 80 | 81.1 | **7.46** | 7.13 | 2.54 | 6.64 | 0.29 | 0.20 |
| 14 | 140 | 79.2 | 7.43 | 7.11 | 2.48 | **6.69** | 0.27 | 0.27 |
| 18 | 180 | 82.2 | 6.37 | 6.18 | 2.23 | 5.70 | 0.51 | 0.32 |
| 22 | 220 | 93.0 | **5.47** | 5.51 | 2.58 | 4.96 | 0.44 | 0.30 |
| 30 | 300 | 104.9 | 6.63 | 6.65 | 3.01 | 5.53 | 0.54 | 0.43 |
| 40 | 400 | 117.1 | 6.84 | 6.79 | 3.14 | 5.74 | 0.66 | 0.44 |
| 51 | 510 | 125.7 | 7.47 | 7.03 | **4.15** | 6.12 | 0.42 | 0.39 |
| 54 | 540 | 123.5 | 7.11 | 6.82 | 3.38 | 5.74 | 0.45 | 0.33 |
| 56 | 560 | 109.5 | 6.25 | 6.20 | **2.76** | 5.13 | 0.40 | 0.24 |
| 69 | 690 | 90.1 | 6.70 | 6.49 | 2.84 | 5.85 | 0.37 | 0.26 |
| 70–71 | 700–710 | ~89 | NaN | NaN | NaN | NaN | | |

The independent re-implementation of Sections 11–12 gives the same values: largest
difference 0.000015 µV over all leads and segments.

**Stage 10.**

- Window: `onsetSeg = round(18.1) = 18`, `startSeg = round(8.1) = 8`,
  `endSeg = min(72, round(56.1)) = 56`.
- `restHR` (segments 0–17) = 79.3; `targetHR` = 79.3 + 0.8·(175 − 79.3) = 155.9. It is
  never reached, so the HR rule does not shorten the window.
- Relative threshold: peak HR 125.7 → r = 125.7/(0.85·175) = 0.845. 50·r² = 35.7 →
  max(40, 35.7) = 40 → min(50, 40) = 40. The age term adds 10·(1 − σ(10)) = 0.0005, so
  **minRel = 40.0005 %**. The absolute threshold is 1.0 µV.

| lead | baseline seg → nadir seg | drop µV | rel % | status |
|---|---|---|---|---|
| I | 22 (220 s) → 32 (320 s) | 0.73 | 32.4 | Negative |
| II | 8 (80 s) → 22 (220 s) | 1.99 | 26.7 | Negative |
| III | 8 → 21 | 1.18 | 17.2 | Negative |
| aVR | 8 → 23 | 1.18 | 28.5 | Negative |
| aVL | 41 → 56 | 0.35 | 9.3 | Negative |
| aVF | 8 → 22 | 1.62 | 22.7 | Negative |
| V1 | 42 → 55 | 0.31 | 11.7 | Negative |
| V2 | 51 (510 s) → 56 (560 s) | 1.39 | 33.5 | Negative |
| V3 | 51 → 56 | 1.45 | 28.0 | Negative |
| V4 | 51 → 56 | 1.55 | 23.0 | Negative |
| V5 | 14 → 21 | 1.76 | 26.3 | Negative |
| V6 | 14 → 56 | 1.65 | 30.5 | Negative |

Lead II worked through: baseline 7.46 µV at 80 s, nadir 5.47 µV at 220 s.
drop = 1.99 µV, so round(19.9) = 20 ≥ 10 and the absolute test passes.
rel = 1 − 5.47/7.46 = 26.7 %, so round(26.7) = 27 < 40.0005 and the relative test
fails. No segment of II has noise > 1.5 µV, so the status is **Negative** (blue).

Leads V2–V4 show that the baseline can lie inside the exercise phase (510 s) and that
the nadir can be segment 56, the inclusive `endSeg`. The same values came out of the
independent re-computation for every lead.

**Summary:** 0 positive leads. The width rule comes first: 114 > 110 = `HQ_MAX_QRS` →
**type 1**. The result line reads 以下因素可能影响结果，请结合临床综合判断 · 宽 QRS 持续时间.
This matches the CLI's `<HQSummary title="HyperQ Summary Not Available"
description="Wide QRS duration"/>`.

With `HQ_MAX_QRS 120` (the engine default) the same data give **type 2**,
心率增加不足, because the peak HR 125.7 is below 0.8 × 175 = 140. It would be 阴性
(type 10) only for a patient who reached 140 bpm and kept the same trend.

## 17. Notes for a reimplementation

- The engine computes in `float` with `double` intermediates (`/clr` IL), and its FFT
  works in `double`. A port should match drops and relative drops to about 1e-4. The
  rounding steps in 13.4 then decide borderline leads, so test cases near
  `round(100·rel) = minRel` matter.
- Inclusive or exclusive ends that are easy to get wrong:
  - RMS window `[on, off)`.
  - Nadir search up to `endSeg` inclusive; baseline candidates `< endSeg`.
  - `floor(t_on/10)` in the nadir search, but `round(t_on/10)` for `onsetSeg`.
- Keep the 30-segment padding of Stage 9, or the last segments' values change.
- The QRS window is frozen after Stage 7, or after QRS Edit. Stage 9 receives it in
  relative form; the engine converts any negative onset by adding 200.
- `HQ_MIN_VALID_LEADS` and the HASP check are dead. The engine sets its "HASP present"
  flag to 1 in its constructor; `hasp_windows_84934.dll` is needed only because the DLL
  imports it.
- The C# `HQHandler.AddData` places the online RMS 7 segments back
  (`HQ_NumSegForAvg / 2`). The final trend from Stage 9 replaces it without a shift.
- Not covered in detail here: the arrhythmia classifier (Stage 4); the online RCQ;
  ST change codes; `InterpolateRCQ`; the Rest analyzer's engine build, which differs in
  27 methods.
