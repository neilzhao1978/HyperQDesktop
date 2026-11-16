"""pyhq.exact.leadresult — Stress 产品报告的 12 条 `LeadResult`（SQ / AbsDecrease / RelDecrease，审计 §M67）

部署版 Stress 托管层（decompile/ilspy/deployed-202601019/stress/HyperQAnalysisCli）：

1. 每块 `AnalyzedDataEvent`：
   - `AveECGHandler` 存该块 12 导单块平均（`GetAveECGData`）与拍数，每 30 块一个 `SingleAveECGData`（新建时全 0）；
   - `HRHandler` 把 `GetNoisyHRVal` 写到下标 = 块序（`ES_INVALID_HR = 0` → NaN），`_numVals` 从 1 起每块 +1；
   - `HQHandler.GetEngineQRSPosition` 取 `GetRelROI`（全局 ROI − F15），返回 1（ROI 已建）后不再更新。
2. 分析结束 `RepeatAnalysis → HQHandler.RecalculateData`：
   - `RecalcDataNoiseRedAlg`：逐导联把**全部** `SingleAveECGData` 的 30 块（末组不足 30 块的部分是全 0 / 0 拍）送
     `RecalcRCQWithNoiseRed → NoiseControledHQ`（`SetROI(qrs, false)`：qrs[0] < 0 时加 F15），得到逐块 rms/noise；
   - `RecalcRCQ(rms, noise, NoisyHR, qrs, StartStress, StartRecovery, 220 − 年龄, _numVals)`，`_numVals` = 块数 + 1，
     第 N 项 rms 为 NaN（MAX_DATA_LEN = 360 内预置 NaN）、HR 为 NaN。
3. `LeadResultHandler.update_lead_results`：Abs = `GetDiff`；Rel = `GetRel`·100（NaN → 0）；
   SQ = round(1 − rms 前 `_numVals` 项中 NaN 数 / `_numVals`, 2)。

StartStress / StartRecovery 来自 `EdanMetaDataParser`（XML `exerciseTime` 两个整数秒；缺省 0 与记录时长），调用方给出。
"""

from __future__ import annotations

import math
from typing import Dict, List, Sequence

import numpy as np

from pyhq.exact.icmi_stress import calculate
from pyhq.exact.rcq import Rcq

NAN = math.nan
BLOCKS_PER_OBJECT = 30      # AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT


def lead_results(curs: Sequence[Sequence[Sequence[float]]], cnts: Sequence[Sequence[int]], noisy_hr: Sequence[float],
                 qrs, age: int, start_stress: float, start_recovery: float, F: Dict[int, float], K) -> dict:
    """curs[l][b] / cnts[l][b]：第 b 块 l 导单块平均与拍数；noisy_hr[b]：引擎 noisyHR（0 = 无效）；qrs：GetRelROI。"""
    N = len(noisy_hr)
    L = int(F[14])
    f15 = int(F[15])
    pad = -(-N // BLOCKS_PER_OBJECT) * BLOCKS_PER_OBJECT
    roi = (qrs[0] + f15, qrs[1] + f15) if qrs[0] < 0 else (qrs[0], qrs[1])
    n = N + 1
    rms: List[List[float]] = []
    noise: List[List[float]] = []
    for l in range(12):
        segs = calculate(list(curs[l]) + [[0.0] * L] * (pad - N), list(cnts[l]) + [0] * (pad - N), roi, F, K)
        rms.append(([s["rms"] for s in segs] + [NAN] * n)[:n])
        noise.append(([s["noise"] for s in segs] + [NAN] * n)[:n])
    return from_trends(rms, noise, [NAN if h == 0 else h for h in noisy_hr] + [NAN], qrs, age, start_stress, start_recovery, F)


def from_trends(rms, noise, hr, qrs, age: int, start_stress: float, start_recovery: float, F: Dict[int, float]) -> dict:
    """第 3 步单独成函数：rms/noise[l][b]、hr[b] 已是 `RecalcRCQ` 的输入（长度 `_numVals`，无效值 NaN），
    即产品 `_bsp` 的 HQTrend.ValData/NoiseLevelData 与 HRTrend.NoisyData。"""
    n = len(hr)
    age = max(0, int(age))
    if age > 150:
        age = 0
    r = Rcq(F, stress=True).recalc(rms, noise, hr, qrs, start_stress, start_recovery, 220 - age)
    sq = [round(float(np.float32(1.0) - np.float32(sum(1 for v in rms[l] if math.isnan(v))) / np.float32(n)), 2)
          for l in range(12)]
    rel = [0.0 if math.isnan(v) else float(np.float32(v) * np.float32(100.0)) for v in r.rel]
    nan2none = lambda v: None if math.isnan(v) else float(v)
    # peaks[l] = (max RMS 块, min RMS 块)：Stress 报告趋势图上的两个 RCQ 标记点（UI 报告）
    # status[l]：RCQData.GetLeadStatus（HQHandler.GetRMSStatus → LEAD_STATUS：−2 体位、−1 噪声、0 阴性、1 阳性）
    return dict(qrs=list(qrs), code=r.code, sq=sq, abs=[nan2none(v) for v in r.diff], rel=rel,
                peaks=[list(r.peak[l]) for l in range(12)], status=list(r.status))
