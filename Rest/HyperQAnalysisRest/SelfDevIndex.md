# SelfDevIndex — the "自研指数" (self-developed index)

Reference for [`SelfDevIndex.cs`](SelfDevIndex.cs). This is a port of the
"自研指数" row produced in the PrintPlugin Excel report
(`RestMedicalAnalysisForm.CalculateNewHFMIo`), brought into the Rest project so
it can serve as a custom per-lead relative ICMI.

## Purpose & where it's used

For one ECG lead, the index quantifies how much the lead's **high-frequency
QRS envelope** is "dented" — i.e. how much notch/valley area sits between the
envelope's peaks — normalized by the envelope's total magnitude. A larger index
means a more pronounced reduced-amplitude zone (RAZ), the morphology HyperQ
associates with ischemia.

It is invoked from `HQHandler.CalcRelICMIFromEnvelope(lead, …)`, which runs once
per lead inside `CalcICMIAlg` **only when `USE_CUSTOM_ICMI` is enabled** (see
`bsp.properties` / `BSPAppSettings.UseCustomICMI`). Its return value **replaces
the native engine's relative ICMI**, so it becomes the number the
threshold/borderline lead coloring and the positive/negative diagnosis are based
on (compared against `HQ_RAZ_THRESHOLD` and `HQ_BORDERLINE`).

## Input

The lead envelope from `HQHandler.GetEnvData(lead)` — the `HF_DATA_LEN` (500)
sample envelope with out-of-range samples (`|v| > 100`) clamped to 0. This is the
identical source the PrintPlugin report reads, so the value matches the Excel
"自研指数" row exactly.

## Formula

$$
\text{index} \;=\; \frac{\text{DentArea}(E)}{\sum E}\times 100
$$

where `E` is the envelope after trimming leading/trailing zero samples, `∑E` is
the sum of its samples, and `DentArea` is the total horizontal-dent area
(below).

## Algorithm (`SelfDevIndex.Compute`)

1. **Trim zero edges** (`TrimZeroEdges`): drop leading and trailing samples equal
   to `0`, isolating the active envelope. If nothing remains → return `0`.
2. **Sum** the trimmed samples. If the sum is `0` → return `0` (guards the
   division).
3. **Dent area** = `Dent.CalculateTotalArea(E, sigma = 2.0)` (below).
4. Return `(float)(dentArea / sum * 100)`.

## Dent area (`Dent.CalculateTotalArea`)

Operates on the trimmed envelope with these defaults:

| Parameter | Default | Meaning |
|---|---|---|
| `sigma` | `2.0` | Gaussian smoothing width |
| `minAbsoluteAmplitude` | `0.1` | a peak must exceed this height |
| `minRelativeDepth` | `0.1` | valley must drop ≥ 10% of the lid height |
| `minWidthSamples` | `5` | the two peaks must be ≥ 5 samples apart |
| `maxPeakRatio` | `4.0` | the two peaks must be within 4× of each other |

Steps:

1. **Gaussian smoothing** (`ApplyGaussianSmoothing`): convolve with a normalized
   Gaussian kernel of radius `ceil(4·sigma)` (radius 8 at `sigma=2`), clamping at
   the array edges. Smoothing removes sample noise so that only real
   peaks/valleys are found.
2. **Find peaks** (`FindPeaks`): local maxima that also exceed
   `minAbsoluteAmplitude`.
3. **Identify dents** (`IdentifyDents`) for each adjacent peak pair
   `(left, right)`:
   - Skip if the peaks differ by more than `maxPeakRatio` (one peak far taller
     than the other).
   - Skip if they are closer than `minWidthSamples`.
   - Find the valley (minimum) between them. Let `lid = min(leftHeight,
     rightHeight)`.
   - Skip if `lid − valley < lid · minRelativeDepth` (drop too shallow → noise).
   - **Scan region**: extend from the lower peak toward the higher one until the
     envelope first rises back above `lid`, bounding the horizontal "lid" span.
   - **Area** = Σ over the scan region of `max(0, lid − envelope[k])` — the area
     enclosed between the horizontal lid line and the envelope curve beneath it.
4. **Total area** = sum of all dent areas.

Conceptually: draw a horizontal line ("lid") at the height of the shorter of two
neighboring peaks; the dent area is the region trapped between that line and the
dip of the envelope below it. Multiple dents (multiple peak pairs) are summed.

## Edge cases

- Empty input, all-zero envelope, or zero sum → `0`.
- A single hump (no interior valley) → no peak pair → `0`.
- A valley too shallow, too narrow, or between very unequal peaks → filtered out
  (contributes `0`).
- Very short envelopes (much shorter than the smoothing kernel) can be smoothed
  into a single blob, yielding `0`; the real envelope (the trimmed QRS region) is
  long enough for `sigma=2` to preserve genuine dents.

## Sanity values

Exercised on synthetic envelopes (~200 samples):

| Envelope | Index |
|---|---|
| Two peaks (~10) with a deep valley | ≈ 55.5 |
| Single smooth hump (no valley) | 0 |
| Two peaks with a shallow valley (~18% drop) | ≈ 5.3 |

## Provenance / notes

- Ported from PrintPlugin `WaveTools/DentAreaCalculator.cs` (`Dent`) and
  `RestMedicalAnalysisForm.TrimZeroEdges`; the plotting path (`SavePlot`,
  ScottPlot) was omitted — only the area computation is needed.
- The port keeps the original's fix of smoothing the data before dent detection
  (`IdentifyDents` receives the smoothed array).
- Values are not clinically calibrated here; the thresholds (`HQ_RAZ_THRESHOLD`,
  `HQ_BORDERLINE`) determine how the index maps to positive/borderline/negative.
