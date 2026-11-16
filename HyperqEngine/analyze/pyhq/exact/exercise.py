"""pyhq.exact.exercise — Stress 产品的运动三段 ECG（`ExerciseEcg.pre/intra/postExerciseEcg`，审计 §M77）

部署版 `ExerciseEcgHandler.calculate_excercise_ecg_parameters`（AnalysisRunner 在 RepeatAnalysis 之后调用）逐句照抄：

- 只取导联下标 5 的单块平均（`AveECGHandler` 的 SingleAveECGData，末组不足 30 块补全 0 / 0 拍）；
- pre：前 round(StartStress / 10) 块中拍数 > 0 的块求和，除以 **500 × 块数**（计数器在逐点循环里自增，产品原样）；
- intra：HRTrend.ValData（长度 MAX_DATA_LEN = 360，无效 NaN）首个最大值下标 ±2 共 5 块，同上；
- post：StartRecovery 之后满足条件的最低心率块的单块平均（不除）；记录太短（360 − 起点 < 3）不算。

产品在 try 里算，越界（下标为负或超出块数，§184 / W53 缺陷单）抛异常被吞：已写的段保留，后面的段保持全 0。
这里按同样的下标规则抛 `IndexError` 并在同一位置停下。
"""

from __future__ import annotations

import math
from typing import Dict, List, Sequence

import numpy as np

LEAD = 5                    # num3
TEMPLATE_LENGTH = 500
MAX_DATA_LEN = 360          # BaseDataHandler.MAX_DATA_LEN
BLOCKS_PER_OBJECT = 30


def _at(a, i):
    """C# 数组下标：负数或越界都抛异常（Python 负下标不能静默回绕）。"""
    if i < 0 or i >= len(a):
        raise IndexError(i)
    return a[i]


def exercise_ecg(cur5: Sequence[Sequence[float]], cnt5: Sequence[int], hr: Sequence[float],
                 start_stress: float, start_recovery: float) -> Dict[str, List[float]]:
    """cur5[b] / cnt5[b]：导联 5 第 b 块单块平均与拍数；hr[b]：引擎 GetHRVal（0 = 无效）。"""
    N = len(cnt5)
    num = -(-N // BLOCKS_PER_OBJECT) * BLOCKS_PER_OBJECT
    arr = [np.asarray(c, np.float32)[:TEMPLATE_LENGTH] for c in cur5] + [np.zeros(TEMPLATE_LENGTH, np.float32)] * (num - N)
    cnt = list(cnt5) + [0] * (num - N)
    val = np.full(max(MAX_DATA_LEN, N), np.nan, np.float32)
    val[:N] = [math.nan if h == 0 else h for h in hr]
    out = dict(pre=[0.0] * TEMPLATE_LENGTH, intra=[0.0] * TEMPLATE_LENGTH, post=[0.0] * TEMPLATE_LENGTH, error=None)

    def avg(idx):
        s = np.zeros(TEMPLATE_LENGTH, np.float32)
        k = 0
        for i in idx:
            if _at(cnt, i) > 0:
                s = s + _at(arr, i)
                k += TEMPLATE_LENGTH
        return None if k == 0 else (s / np.float32(k)).tolist()

    try:
        r = avg(range(max(0, round(start_stress / 10.0))))
        if r is not None:
            out["pre"] = r
        n9 = len(val)
        mx, i11 = val[0], 0
        for i in range(n9):
            if not math.isnan(val[i]) and val[i] > mx:
                mx, i11 = val[i], i
        r = avg(range(i11 - 2, i11 + 3))
        if r is not None:
            out["intra"] = r
        i18 = max(0, round(start_recovery / 10.0))
        if n9 - i18 < 3:
            return out
        v19, i20 = _at(val, i18), 0
        for i in range(i18 + 1, n9):
            h = val[i]
            if not math.isnan(h) and 40.0 <= h <= 220.0 and i18 != 0 and (not math.isnan(v19) or h < v19):
                v19, i20 = h, i
        out["post"] = _at(arr, i20).tolist()
    except IndexError as e:
        out["error"] = "IndexError: %s" % e
    return out
