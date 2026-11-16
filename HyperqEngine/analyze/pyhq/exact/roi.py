"""pyhq.exact.roi — `QRSMarkers.GetLeadROI / GetGlobalROI`、`Filters.MeanFilter` 逐句移植（审计 §M23）

QRSMarkers 参数（InitiateParams）：
    I64 = F14（数组长）、I68 = F1、I69 = F150、I70 = F151、I71..I75 = F152..F156（ms → 样本）、I76 = F15
滤波：GetIIRFilter(6) = `_filtCurve`（3 阶 45 Hz 低通），系数取运行时值（W17）。
"""

from __future__ import annotations

import math
import os
from array import array
from dataclasses import dataclass
from typing import List, Optional, Sequence, Tuple

import numpy as np

from pyhq import ub
from pyhq.exact import filters as FX
from pyhq.exact.align import max_arr, min_arr
from pyhq.exact.preprocess import mean_std


def _f(v: float) -> float:
    return array("f", (v,))[0]


def mean_filter(x: Sequence[float], win: int) -> List[float]:
    """`Filters.MeanFilter`：滑动和（float 累加、跳 NaN），输出先写到 j，再整体右移 win/2，头部用首个有效值填。"""
    n = len(x)
    if win >= n or win < 2:
        return list(x)
    out = [0.0] * n
    cnt = 0
    s = 0.0
    h = win // 2
    h2 = win - h - 1
    for i in range(win):
        if not math.isnan(x[i]):
            s = _f(s + x[i])
            cnt += 1
    for j in range(n - h):
        old = x[j]
        out[j] = float("nan") if cnt == 0 else _f(s / float(cnt))
        if j + win < n and not math.isnan(x[j + win]):
            s = _f(s + x[j + win])
            cnt += 1
        if not math.isnan(old):
            s = _f(s - old)
            cnt -= 1
    for k in range(n - 1, h2, -1):
        out[k] = out[k - h]
    for k in range(h2, -1, -1):
        out[k] = out[h2 + 1]
    return out


@dataclass
class RoiParams:
    n: int            # I64 = F14
    fs: int           # F1
    p150: int
    p151: int
    i71: int          # F152 ms → 样本
    i72: int
    i73: int
    i74: int
    i75: int
    i76: int          # F15
    num: Sequence[float] = ()
    den: Sequence[float] = ()
    stress: bool = False      # Stress 引擎（42e42c8f）的 GetLeadROI：MeanStd 长度写成 I64 − (kr − kl)（§M41）

    @staticmethod
    def from_fields(F: dict, num, den) -> "RoiParams":
        fs = int(F[1])
        ms = lambda k: int(float(int(F[k]) * fs) * 1.0 / 1000.0)
        return RoiParams(int(F[14]), fs, int(F[150]), int(F[151]), ms(152), ms(153), ms(154), ms(155), ms(156),
                         int(F[15]), num, den)


def get_lead_roi(p: RoiParams, avg: Sequence[float]) -> Tuple[bool, int, int]:
    """`QRSMarkers.GetLeadROI(avgECG) → (ok, QRS_Pos[0], QRS_Pos[1])`。"""
    n = p.n
    if math.isnan(avg[0]) or avg[p.i76] == 0.0:
        return False, 0, 0
    a = FX.filtfilt(p.num, p.den, np.asarray(avg[:n], np.float32)).tolist()
    _, sd = mean_std(np.asarray(a, np.float32))
    jit = _f(0.025 * sd)
    for i in range(p.i74):
        a[i] = _f(a[i] + jit * -1.0 * float(i % 2 * 2 - 1))
    for j in range(n - p.i75, n):
        a[j] = _f(a[j] + jit * -1.0 * float(j % 2 * 2 - 1))
    for k in range(n - 1):
        a[k] = abs(_f(a[k + 1] - a[k]))
    a[n - 1] = a[n - 2]
    m = mean_filter(a, p.i73)
    h = p.i73 // 2
    seg = m[p.i74 + h: p.i74 + h + (n - p.i74 - p.i75 - p.i73)]
    if not seg:
        return False, 0, 0
    vmax, kmax = max_arr(seg)
    kmax += p.i74 + h
    seg = m[p.i74 - h: p.i74 - h + (kmax - p.i74 + h)]
    if not seg:
        return False, 0, 0
    vl, kl = min_arr(seg)
    kl += p.i74 - h
    seg = m[kmax: kmax + (n - kmax - p.i75 + h)]
    if not seg:
        return False, 0, 0
    vr, kr = min_arr(seg)
    kr += kmax
    if p.stress:
        ln = n - (kr - kl)                                # Stress 缺陷：长度 = I64 − (num10 − num8)
        tail = []
        if kl + ln > n:
            # UB-6（§M41）：读越过 I67（calloc(I64)）末尾，读到的是相邻堆块内容，静态不可还原。
            # safe（默认）：把长度截到缓冲区末尾，不读堆邻块；结果确定，且与 nan 的均值相同。
            # raise 硬停、zero 按 0、dump 用实测堆内容（W26 §120）。
            mode = os.environ.get("UB6_MODE", "safe").lower()
            if mode == "raise":
                raise ValueError("Stress GetLeadROI 的 MeanStd 读越出 I67（UB-6）")
            import warnings
            warnings.warn(f"UB-6：Stress GetLeadROI MeanStd 越界 {kl + ln - n} 点（相邻堆内容未知，按 {mode}）", stacklevel=2)
            if mode == "safe":
                ln = max(0, n - kl)
                tail = []
            elif mode == "dump":                              # 用实测堆内容（W26 §120：I67 后为 12 个 0 + FFT 正弦表的 double 字节）
                vals = [float(x) for x in open(os.environ["UB6_TAIL"]).read().split(",")]
                tail = vals[:kl + ln - n]
            else:
                tail = [math.nan if mode == "nan" else 0.0] * (kl + ln - n)
        mu, _ = mean_std(np.asarray(m[kl:kl + ln] + tail, np.float32))
    else:
        mu, _ = mean_std(np.asarray(m[kl:kr], np.float32))
    left = kl
    l = kl
    while l < kmax and not (m[l] >= mu * 1.25):
        left = l
        l += 1
    right = kr
    r = kr
    while r > kmax and not (m[r] >= mu * 1.25):
        right = r
        r -= 1
    thl = _f(vl + (vmax - vl) * float(p.p150) / 100.0)     # 差在 double 里算
    thr = _f(vr + (vmax - vr) * float(p.p151) / 100.0)
    q0 = 0
    for i in range(p.i74 - h + 2, left):
        if all(m[i - t] <= thl for t in range(3)):
            q0 = i
    if q0 != 0:
        q0 = q0 - p.i71 + h
    q1 = 0
    for i in range(n - p.i75 + h - 3, right, -1):
        if all(m[i + t] <= thr for t in range(3)):
            q1 = i
    if q1 != 0:
        q1 += p.i72 - h
    if q0 <= 0 or q0 >= kmax:
        q0 = 0
    if q1 <= kmax or q1 >= n:
        q1 = 0
    return (q0 != 0 and q1 != 0), q0, q1


def get_global_roi(left: Sequence[int], right: Sequence[int], valid: Sequence[bool]) -> Tuple[bool, int, int]:
    """`QRSMarkers.GetGlobalROI`：左端取排序后第一个与下一个间隔 ≤ 15 的，右端反向同理。

    引擎缺陷（UB-1，见 `pyhq.ub`）：左端循环在 j = num−1 时读 obj[num]（栈上未初始化）。
    触发时抛出 `ub.UbHit` 硬停——UB 读值的两种走向会把 q0 定到 L[n−1] 或 L[n]，
    无法从静态信息判定，需运行侧对拍确认，不能静默取其一。
    """
    L = sorted(l for l, v in zip(left, valid) if v)
    R = sorted(r for r, v in zip(right, valid) if v)
    n = len(L)
    if n == 0:
        return False, 0, 0
    hit = ub.detect_global_roi(left, right, valid)
    if hit is not None:
        raise hit
    j = 0
    while L[j + 1] - L[j] > 15:
        j += 1
    q0 = L[j]
    j = n - 1
    while j > 0 and R[j] - R[j - 1] > 15:
        j -= 1
    return True, q0, R[j]
