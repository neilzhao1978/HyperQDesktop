# BSP_Engine_Algorithm.dll — decompiled HyperQ decision logic (REFERENCE ONLY)

`RCQ.Module.cs` holds the ilspycmd 8.2 (`-lv CSharp7_3`) output for the parts of the
deployment binary `bin\x86\Debug\net48\BSP_Engine_Algorithm.dll` (x86, VS2019 CRT,
timestamp 2021-09-23) that decide the **per-lead HyperQ status** (red / blue / grey
trend curves) and the **patient-level HyperQ summary**. It does not compile and is
not a project; the solution keeps loading the binary from `runtime\net48\`.

## Why ILSpy, not a native disassembler

The DLL is a **mixed-mode C++/CLI assembly**, not the "pure C++ engine" it was long
assumed to be. Its 375 MSVC-mangled exports (`?CalcRCQPerLead@RCQ@@...`) are only
`jmp [vtfixup]` thunks; the algorithm classes (`RCQ`, `BspAlgorithm`, `CalcHQ`, ...)
were compiled with `/clr`, so their method bodies are **IL**. Ghidra decompiles the
thunks and then produces garbage labelled `.NET CLR Managed Code` (a wasted
afternoon, 2026-09-30). ilspycmd handles the IL; because the C++ classes are native
structs, every method appears as a `<Module>` static named `Class_002EMethod` with
`this` as `P_0` and each field access as a byte offset. The offset key below makes
the code readable. Only the HASP licence check (`hasp_login`) is native.

The Rest analyzer's engine is a different build of the same sources; verify before
assuming the offsets or defaults carry over.

## Entry point and data

`HyperQEngineAdaptor.RecalcRCQ` → `BspAlgorithm.RecalcRCQ(hqRMS[12][n], hqNoise[12][n],
HR[n], QRS_Pos[2], StressOnset, StressOffset, MPHR, nSegments, RCQSummary*)`:

| Argument | Comes from (C#) | Meaning |
|---|---|---|
| `hqRMS` / `hqNoise` | `HQHandler._rmsVals` / `_rmsNoiseVals` | HF-QRS RMS and its noise estimate, one value per **10 s segment**, µV |
| `HR` | `HRHandler.GetNoisyHRData()` | heart rate per segment |
| `QRS_Pos` | `AnalysisTestInfo.QRSPos1/2` | QRS window used for the RMS |
| `StressOnset` / `StressOffset` | `TestManager.StartStress` / `StartRecovery` | seconds from recording start |
| `MPHR` | `HRHandler.GetAlgTargetHR()` = **220 − age** | maximal predicted HR |

Segment index = `floor(seconds / 10)`.

### Struct offset key

`RCQ` (`P_0` in `RCQ_002E*`): `+0` AppType (101 stress; 100 is the rest-style path),
`+8` startSeg, `+12` endSeg, `+16` onsetSeg, `+28` segShift = floor(field41/2) = 7,
`+32` median HR, `+36` diff scratch, `+40` SNR scratch, `+44` nadir-index scratch,
`+48..+60` interpolation scratch, `+68` minAbs, `+72` minRel (adjusted per test),
`+76` minSNR, `+80` maxNoise, `+84` AdjLowHRAlg, `+88` AdjAlgEnable, `+92`
noise-subtract switch, `+96` onset s, `+100` offset s, `+104` HR/MPHR fraction,
`+108/112/116` supine-stand params, `+120/124/128` low-HR (age) adjustment,
`+132` extend-window switch, `+133` lateral-lead switch, `+134` "extended" flag,
`+136` 5-point `CMedian`.

`RCQData` (`hqData`): `+0` nSeg, `+4` onset, `+8` offset, `+12` MPHR, `+16/+20`
QRS_Pos, `+24` rms[12] pointers, `+72` noise[12] pointers, `+120` HR pointer.

`RCQSummary` (`RCQval`, 468 bytes; same layout `AlgorithmInterface.RCQData.LoadData`
reads): `+0` diff[12] µV, `+48` rel[12] (0..1), `+96` nanRatio[12], `+144` SNR[12],
`+192` dClass[12] (**the lead status**), `+240` {baselineSeg, nadirSeg}[12], `+336`
maxDiffInd[12], `+384` minDiffInd[12], `+432` bAboveAbsThr[12], `+444` minRel used,
`+448` minAbs, `+452` interpretationType, `+456` param[3].

### Configuration fields the logic reads

`Get_Field(id)` reads the global `Main_Config`; `SetDefaultValues` fills it at
engine init; `BspAlgorithm.SetConfigProperty(id, value)` (managed
`HyperQEngineAdaptor.SetParam`) overrides one field and re-runs `RCQ.LoadConfig`.
`SettingName2AlgorithmIdConverter` (in `AlgorithmInterface.dll`) is the only
name→id table the C# side has, so fields without a name there can never be changed
from the application.

| id | Name in converter | Engine default | Set by `BSPAppSettings.SetPropertyToEngine` |
|---|---|---|---|
| 63 | HQ_MinAbsReduction | 1.0 µV | `HQ_ABS_REDUCTION` (1) |
| 62 | HQ_MinRelReduction | 50 % | `HQ_REL_REDUCTION` (50) |
| 51 / 52 | HQ_TimeFrameStartShift / EndShift | −100 s / +20 s | `HQ_ONSET` / `HQ_OFFSET` |
| 53 | HQ_MaxQRSROI | 120 | `HQ_MAX_QRS` (110) |
| 64 | HQ_MinOfSHRLeadsForSHRPatient | 3 | `HQ_MIN_POS_LEADS` (3) |
| 65 | HQ_MaxOfSHRLeadsForNSHRPatient | 2 | — |
| 66 | HQ_MinValidLeadForNonSignificant | 9 | `HQ_MIN_VALID_LEADS` (9) — **never read by the engine** (no `Get_Field(66)` caller) |
| 67 | HQ_AdjLowHRAlg | 0 | always sent as **1** |
| 68 | HQ_AdjAlgEnable | 1 | — |
| 54 | HQ_AdjAlgPercent | 0.8 | — |
| 41 | (ES_AVERAGE_HQ) | 15 | — |
| 61 | — (min SNR) | 0 | not settable |
| 69 | — (max noise RMS) | 1.5 µV | not settable |
| 42 | — (max NaN ratio) | 0.2 | not settable |
| 111–115 | — (HR-rise ratio, min pre-onset s, min post-offset s, min exercise s, HR/MPHR fraction) | 0.25, 150, 0, 150, 0.8 | not settable |
| 157–159 | — (age adjustment: HR offset, target rel %, slope) | 40, 60, 2 | not settable |
| 46 / 47 / 70 | — (extend window, lateral-lead leniency, noise subtraction) | 0 / 0 / 0 | not settable → those branches are dead |
| 183–185 | — (supine/stand) | 12, 12, 0.5 | `RCQ.DetectSupineStand` has no caller → status −2 (PostureChange) never occurs |

## The algorithm (`RCQ.CalcRCQParams`, AppType 101)

1. **Analysis window** — `GetTimeFrame`: `onsetSeg = round(onset/10)`;
   `startSeg = max(0, round((onset − 100)/10))`; `endSeg = min(nSeg, round((offset + 20)/10))`
   (`nSeg` if offset < onset). With AdjAlgEnable and MPHR > 0: `restHR` = mean HR before
   onset, `targetHR = restHR + 0.8·(MPHR − restHR)`; walking from onsetSeg to
   `round(offset/10)` over a 5-segment median (a sample more than 5 bpm off its median is
   replaced by the median), the first segment reaching `targetHR` closes the window:
   `endSeg = min(endSeg, thatSeg + 2)`. Valid iff `endSeg − startSeg ≥ 2`; otherwise
   every lead is Negative and the summary is 13.

2. **Relative threshold for this test** — `CalcRelThreshold` (MPHR > 0):
   - AdjLowHRAlg (sent as 1): `r = peakHR / (0.85·MPHR)`; `minRel = min(50, max(40, 50·r²))`.
     A test that never reached 85 % of 220 − age gets a lower bar, floored at 40 %.
   - Age term (157–159 defaults): `minRel −= (60 − 50)·(σ(2·(age − 40)) − 1)`, σ the
     logistic function, `age = 220 − MPHR`. Adds ~10 points below age ~37, 5 at 40, ~0
     above ~43: young patients need up to 60 %.
   The adjusted value is returned in `RCQSummary+444`, which is what the UI shows as the
   threshold (`HQHandler.GetMinRelReduction`) and what the orange rule in
   `RMSGraph.UpdateDiffRelLabel` uses.

3. **Per lead** — `CalcRCQPerLead` (shift = 7, cancels out in the arithmetic):
   - `BuildSNRArray`: `snr = rms/noise`; a segment whose noise RMS > 1.5 µV has its
     `rms` set to NaN and is excluded from everything below.
   - `BuildDiffArray`: for every baseline candidate `i ∈ [startSeg, endSeg)`:
     `diff[i] = rms[i] − min(rms[max(i, onsetSeg) .. endSeg])` (NaN skipped). The
     candidate with the largest drop wins: `diff = rms[i*] − nadir`,
     `rel = 1 − nadir/rms[i*]`, baseline segment → `maxDiffInd`, nadir → `minDiffInd`
     (the arrow on the trend graph). No valid pair → diff = rel = 0.
   - `nanRatio` = NaN fraction of `[startSeg, endSeg)`; `SNR` = max `snr` over
     `[0, endSeg)`.

4. **Lead status** — `CalcRCQ`, written to `dClass[lead]` (this is the curve colour):
   ```
   aboveAbs = round(diff, 1 decimal) >= minAbs                      // 1.0 µV
   SNR is NaN                                              -> -1 Noisy   (grey)
   SNR >= minSNR(0) && round(rel*100) >= minRel && aboveAbs -> 1 Positive (red, POSITIVE_COLOR)
   SNR < minSNR(never) || nanRatio > 0.2                   -> -1 Noisy   (grey)
   otherwise                                               -> 0 Negative (blue)
   ```
   So a red lead = absolute drop ≥ 1.0 µV **and** relative drop ≥ the per-test
   threshold from step 2, measured from the best baseline segment (anywhere from 100 s
   before exercise start to the window end) to the lowest later segment, inside a window
   that closes 20 s after HR first reaches 80 % of the way from rest HR to 220 − age
   (or 20 s after recovery start, whichever is earlier). Grey = more than 20 % of the
   window's segments had noise RMS > 1.5 µV. The orange (显著下降) curve is a C#-side
   rule with the same thresholds but no percent rounding and no noise test
   (`RMSGraph.UpdateDiffRelLabel`), so it marks exactly the leads that meet the numbers
   yet the engine did not call Positive: rounding cases (e.g. 43.4 % vs a 43.2 %
   threshold) and noisy leads.

5. **Patient summary** — `HyperQInterpretation` → `interpretationType`
   (`HQGUIHandler.UpdateHQSummary` maps it to text). `nPos` = leads with status 1,
   `nNoisy` = status −1/−2. In order:
   | type | condition | shown as |
   |---|---|---|
   | 13 | window invalid | SummaryInvalidTime |
   | 6 | offset − onset < 150 s | SummaryInvalidTime |
   | 1 | QRS_Pos[1] − QRS_Pos[0] + 1 > MaxQRS (110) | SummaryQRS |
   | **11** | `nPos ≥ 3` | **阳性** (red result label); param[1] = 3rd-largest rel % |
   | 2 | peak HR in [onset, offset] ≤ 1.25 × min pre-onset HR, or < 0.8 × MPHR (5-pt median HR) | SummaryHR |
   | 3 | onset < 150 s | SummaryRestECG |
   | 4 | recording ends before offset | SummaryRecoveryECG (dead: threshold 0) |
   | 12 | `nPos > 2` | 不确定 (dead while MinPos = 3) |
   | 7 | `nPos > 0 && nPos + nNoisy > 2`, or `nPos == 0 && nNoisy > 3` | SummaryECGInsufficient |
   | **10** | otherwise | **阴性** |

   A type 7 triggers one retry: `InterpolateRCQ` fills the NaN gaps of leads with
   nanRatio < 0.5 (piecewise-cubic, only when the gap pattern is smooth and the result
   stays > 0), then steps 3–5 run again and the second verdict stands. The type-2
   retry through `ExtendTimeFrame` is dead (switch 46 = 0).

## Practical reading

- Every open of a test recomputes all of this with the **current** `bsp.properties`
  (`DataManager.Load` → `RepeatAnalysis` → `RecalcRCQ`); nothing about the status is
  stored in `_bsp`.
- Lowering `HQ_REL_REDUCTION` only lowers the starting point of step 2; the 40 % floor
  and the age term still apply. `HQ_MIN_VALID_LEADS` does nothing.
- Lead indices follow `BSPAppSettings.LEAD_NAMES`: 0 I, 1 II, 2 III, 3 aVR, 4 aVL,
  5 aVF, 6 V1 … 11 V6.

## Regenerating

```
DOTNET_ROLL_FORWARD=Major ilspycmd -p -lv CSharp7_3 --nested-directories -o <dir> bin\x86\Debug\net48\BSP_Engine_Algorithm.dll
```
then take the `RCQ_002E*`, `RCQData_002E*`, `BspAlgorithm_002E{RecalcRCQ,GetRCQ,SetConfigProperty,GetConfigProperty,Update_config_params,InitConfig}`, `Get_Field`, `Set_Field` and `SetDefaultValues` methods out of `-Module-.cs` (a 24 000-line file; the rest is CRT, RTTI and the other algorithm classes).
