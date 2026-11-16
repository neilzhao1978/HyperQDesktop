"""pyhq.exact.icmi_stress — Stress 引擎 S7：4 参 `CalcICMI` → `NoiseControledHQ` → `AvgEcg_noise.Calculate`（审计 §M37）

C#（42e42c8f）：`BspAlgorithm.NoiseControledHQ`、`AvgEcg_noise.InitiateParams / Calculate`、`ICMIDiag.GetLead / CalcReliableIndex /
GetDiag`、`Math<float>.Median`。与 Rest 的差异：
  * 每块 i 以自身为中心，按 m = 1, 2, … 对称累加相邻块（两侧都在范围内才加），直到「有效块数 ≥ F191 且有效比例 > 0.7」
    并且「尾部 RMS / 块数 < F193」才采用；F194 ≠ 0 时有宽松回退（rms∈(1,10)、noise∈(0.1,1.5)、比 ≥ F195、比例 > 0.25，标记 [4] = 1）；
  * 输出逐段 rms/noise/abs 都除以累加块数（rel 为比值不除）；
  * `GetLead` 多段：`CalcReliableIndex` 把有效值写到**原下标** i、却按前 I22 项求 MeanStd/Median（引擎缺陷），
    缓冲 calloc 置零后**跨导联保留**——必须按导联 0→11 的顺序、共享同一状态调用；`num4 = I22 / I21` 是整数除法；
  * `GetDiag` 无年龄：阈值 F212 固定，判码顺序 1 → 7 → 11 → 12 → 10。
"""

from __future__ import annotations

import math
from array import array
from typing import Dict, List, Optional, Sequence, Tuple

import numpy as np

from pyhq import ub
from pyhq.exact.align import fir_nophase
from pyhq.exact.icmi import Constants, _cross, _fdiv, _find_maxima, engine_sort, hf_filter, hilbert_abs
from pyhq.exact.preprocess import mean_std


def _f(v: float) -> float:
    return array("f", (v,))[0]


NAN = math.nan


def hq_icmi(x: Sequence[float], roi: Tuple[int, int], F: Dict[int, float], K: Constants) -> Tuple[float, float, float, float]:
    """`CalcHQValues(…, &iCMIData)` 的 (roi_rms [500], tail [501], rel, abs)，不做有效性门。"""
    r0, r1 = roi
    if r0 == 0 or r1 == 0:
        return NAN, NAN, NAN, NAN
    hf = hf_filter(x, K)
    acc = 0.0
    for i in range(r0, r1):
        acc = _f(acc + hf[i] * hf[i])
    n86, n88 = int(F[86]), int(F[88])
    acc2 = 0.0
    for v in ub.hq_tail(hf, r1, n86, n88):            # UB-7：roi1 + F88 + F86 > F14 时越界
        acc2 = _f(acc2 + v * v)
    rms = _f(math.sqrt(1.0 * acc / (r1 - r0)))
    tail = _f(math.sqrt(1.0 * acc2 / n86))
    off = int(F[208])
    if off != 0:
        off *= int(F[1] / 1000.0)
    env = hilbert_abs(hf, K)
    s = env[r0 + off: r0 + off + (r1 - r0 + 1 - off * 2)]   # Stress：窗起点 roi0 + num（Rest 是 roi0 + num − 1）
    rel, ab, _ = estimate_raz_stress(s, F[202] != 0)
    return rms, tail, rel, ab


def estimate_raz_stress(s: List[float], use_edge: bool) -> Tuple[float, float, float]:
    """Stress `CalcICMI.EstimateRAZ`：无 F219 比值门、无 s[−1] 读；其余与 Rest 同（§M41）。"""
    n = len(s)
    ptr, num2 = _find_maxima(s, use_edge, n // 2)
    vals = [s[ptr[i]] for i in range(num2)]
    order = list(range(num2))
    engine_sort(vals, order)
    tot = 0.0
    mx = 0.0
    for ii in range(num2 - 1, -1, -1):
        p5 = ptr[order[ii]]
        if p5 == -1:
            continue
        p6 = _cross(s, p5, True)
        p7 = _cross(s, p5, False)
        if p6 != -1:
            j = order[ii] + 1
            while j < num2 and ptr[j] < p6:
                ptr[j] = -1
                j += 1
            top = s[p5] if s[p5] > s[p6] else s[p6]
            a = _f(float(_f(float(p6 - p5 + 1))) * top)
            for l in range(p5, p6 + 1):
                a = _f(a - s[l])
            tot = _f(tot + a)
            mx = a if not (mx > a) else mx
        if p7 != -1:
            j = order[ii] - 1
            while j >= 0 and ptr[j] > p7:
                ptr[j] = -1
                j -= 1
            top = s[p5] if s[p5] > s[p7] else s[p7]
            a = _f(float(_f(float(p5 - p7 + 1))) * top)
            for l in range(p7, p5 + 1):
                a = _f(a - s[l])
            tot = _f(tot + a)
            mx = a if not (mx > a) else mx
    ssum = 0.0
    for v in s:
        ssum = _f(ssum + v)
    return _f(_fdiv(tot, ssum)), tot, mx


def calculate(curs: Sequence[Sequence[float]], cnts: Sequence[int], roi, F, K) -> List[dict]:
    """`AvgEcg_noise.Calculate`：逐段结果 dict(rms, noise, rel, abs, n2, n3, loose)。"""
    n = len(curs)
    L = int(F[14])
    half = int(0.5 * int(F[192]))
    need = int(F[191])
    thr = float(np.float32(F[193]))
    f194 = float(np.float32(F[194]))
    f195 = float(np.float32(F[195]))
    out = []
    for i in range(n):
        res = dict(rms=NAN, noise=NAN, rel=NAN, abs=NAN, n2=0, n3=0, loose=0)
        acc = [float(v) for v in curs[i][:L]]
        n2 = 1 if cnts[i] > 0 else 0
        n3 = 0
        hq = None
        for m in range(1, half):
            if i + m < n and i - m >= 0:
                if cnts[i + m] > 0:
                    acc = [_f(acc[k] + curs[i + m][k]) for k in range(L)]
                    n2 += 1
                else:
                    n3 += 1
                if cnts[i - m] > 0:
                    acc = [_f(acc[k] + curs[i - m][k]) for k in range(L)]
                    n2 += 1
                else:
                    n3 += 1
            frac = (1.0 * n2 / (n2 + n3)) if (n2 + n3) else NAN       # C# 0/0 = NaN → 比较为假
            if n2 < need or not (frac > 0.7):
                continue
            hq = hq_icmi(acc, roi, F, K)
            if not (1.0 * hq[1] / n2 < thr):
                continue
            res.update(rms=_f(1.0 * hq[0] / n2), noise=_f(1.0 * hq[1] / n2), rel=hq[2], abs=_f(1.0 * hq[3] / n2), n2=n2, n3=n3)
            break
        if f194 != 0.0 and math.isnan(res["rms"]):
            hq2 = hq_icmi(acc, roi, F, K)
            r7 = _f(1.0 * hq2[0] / n2) if n2 else NAN
            r8 = _f(1.0 * hq2[1] / n2) if n2 else NAN
            r9 = _f(r7 / r8) if r8 else NAN
            frac = (1.0 * n2 / (n2 + n3)) if (n2 + n3) else NAN
            if r9 >= f195 and frac > 0.25 and 1.0 < r7 < 10.0 and 0.1 < r8 < 1.5:
                res.update(rms=r7, noise=r8, loose=1)
        out.append(res)
    return out


class LeadSelector:
    """`ICMIDiag.GetLead` + `CalcReliableIndex`（状态跨导联：I19 标志、I20 缓冲、I21 段数）。"""

    def __init__(self, F: Dict[int, float]):
        self.F = F
        self.nseg = -1
        self.buf: List[float] = []

    def _reliable(self, flags, vals, cv_th: float, valid_th: float) -> float:
        k = sum(flags)
        if k == 0:
            return NAN
        for i, ok in enumerate(flags):
            if ok:
                self.buf[i] = vals[i]                      # 写原下标（引擎缺陷，照抄）
        head = np.asarray(self.buf[:k], np.float32)      # 却读前 I22 项
        mean, sd = mean_std(head)
        cv = 0.0 if mean == 0.0 else _f(sd / mean)
        frac = float(k // len(flags))                    # I22 / I21：整数除法
        if cv <= cv_th and frac >= valid_th:
            arr = [float(v) for v in head]
            engine_sort(arr)
            return arr[k // 2]
        return NAN

    def get(self, segs: List[dict]) -> Tuple[float, float, float, int]:
        F = self.F
        n = len(segs)
        if n != self.nseg:
            self.nseg = n
            self.buf = [0.0] * n                          # calloc
        f4, f5, f6 = (float(np.float32(F[k])) for k in (203, 204, 205))
        flags = []
        best, bi = 100.0, -1
        for i, s in enumerate(segs):
            ratio = (_f(s["rms"] / s["noise"]) if s["noise"] != 0.0 else math.inf) if not math.isnan(s["noise"]) else NAN
            ok = s["noise"] < f4 and ratio > f5 and s["rms"] >= f6 and not math.isnan(s["rel"])
            flags.append(ok)
            if ok and s["noise"] < best:
                best, bi = s["noise"], i
        if F[209] != 0 and bi != -1:
            return _f(100.0 * segs[bi]["rel"]), segs[bi]["abs"], segs[bi]["noise"], bi
        f7, f8 = float(np.float32(F[206])), float(np.float32(F[207]))
        rel = self._reliable(flags, [s["rel"] for s in segs], f7, f8)
        ab = self._reliable(flags, [s["abs"] for s in segs], f7, f8)
        nz = self._reliable(flags, [s["noise"] for s in segs], 1e16, 0.0)
        return (_f(100.0 * rel) if not math.isnan(rel) else NAN), ab, nz, bi


def get_diag_stress(rels: Sequence[float], roi, F) -> int:
    thr = float(np.float32(F[212]))
    pos = valid = 0
    for r in rels:
        if math.isnan(r):
            continue
        valid += 1
        pos += r >= thr
    if roi[1] - roi[0] + 1 > int(F[53]):
        return 1
    if valid < int(F[216]):
        return 7
    if pos >= int(F[214]):
        return 11
    if pos > int(F[215]):
        return 12
    return 10
