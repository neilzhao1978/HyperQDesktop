"""pyhq.exact.st — S8：逐块 HeartRate.CalcHeartRate、CalcST.CalcValues、CalcHQParameters 逐句移植（审计 §M34）

C#：`HeartRate.CalcHeartRate`、`CalcST.InitiateParams / CalcValues / CalcChange / CalcSTD / CalcTwaveDir / PolyFit`、
`BspAlgorithm.CalcSTParameters / CalcHQParameters`。

AnalyzeData 中的位置：BuildLeadStructure → DetectQRSMarkers →（对齐首搏未建时 BeatClass 全置 10）→ CalcHeartRate
→ CalcSTParameters(noisyHR) → CalcHQParameters → FillDataStructure。
ST / 逐块 HQ 仅在 `B316488`（HQ 路径 ROI 已建；ST 回退不置位）为 1 且对应窗平均有效时计算，否则为 NaN / 65535。
"""

from __future__ import annotations

import math
from array import array
from dataclasses import dataclass, field
from typing import Dict, List, Optional, Sequence, Tuple

import numpy as np

from pyhq import ub
from pyhq.exact.align import fir_nophase
from pyhq.exact.preprocess import mean_std


def _f(v: float) -> float:
    return array("f", (v,))[0]


NAN = math.nan


class HeartRate:
    """`HeartRate.CalcHeartRate`（I9 跨块：上一块末拍位置 − 块长）。"""

    def __init__(self, F: Dict[int, float]):
        self.fs = int(F[1])
        self.cv = float(np.float32(F[134]))      # *(float*)P_0
        self.f1 = float(np.float32(F[135]))
        self.f2 = float(np.float32(F[136]))
        self.blk = self.fs * 10                 # I6
        self.prev = 0                           # I9

    def calc(self, rws: Sequence[int], cls: Sequence[int]) -> Tuple[float, float]:
        n = len(rws)
        rrmax = _f(60.0 / self.f2)
        pts = [self.prev] + [r for r, c in zip(rws, cls) if c != -1]
        if 1.0 * len(pts) / n < 0.25:
            pts = list(rws)
        self.prev = pts[-1] - self.blk
        rr = [_f(1.0 * (pts[i] - pts[i - 1]) / self.fs) for i in range(1, len(pts))]
        k = 0
        s = 0.0
        q = 0.0
        for v in rr:
            if v <= rrmax:
                s = _f(s + v)
                q = _f(q + v * v)
                k += 1
        if k > 1:
            mean = _f(1.0 * s / k)
            hr = _f(60.0 / mean)
            sd = _f(1.0 / (k - 1) * (q - 1.0 * s * s / k))
            sd = _f(math.sqrt(sd)) if sd > 0.0 else 0.0
        else:
            hr = mean = sd = 0.0
        if hr <= self.f2:
            return 0.0, 0.0
        noisy = hr
        if (sd / mean if mean != 0.0 else NAN) > self.cv or sd > 2.0 / self.f1:
            return 0.0, noisy
        return hr, noisy


@dataclass
class STOut:
    level: float = NAN          # [0]  STDataAbs
    change_abs: int = 65535     # [1]
    rel: float = NAN            # [3]  STDataRel
    change_rel: int = 65535     # [4]
    slope: float = NAN          # [6]
    cur_level: float = NAN      # [7]
    std: float = NAN            # [8]
    twave: int = 0              # short[18]


class CalcST:
    def __init__(self, F: Dict[int, float]):
        fs = int(F[1])
        self.fs = fs
        self.off_end = int(1.0 * F[22] / 1000.0 * fs)      # *(int*)P_0：ROI 末后偏移（也是 PolyFit 长度）
        self.off_on = int(1.0 * F[23] / 1000.0 * fs)       # I1
        self.win = int(F[21])                              # I131
        self.f135 = _f(0.0 - abs(F[72]))
        self.f133 = float(np.float32(F[26]))
        self.f134 = _f(abs(F[71]))
        self.f136 = float(np.float32(F[25]))
        self.f14 = float(np.float32(F[14]))
        self.f34 = float(np.float32(F[34]))
        n = self.off_end
        self.n137 = n
        self.s138 = sum(range(n))
        self.s139 = sum(i * i for i in range(n))
        self.f142 = _f(float(n * self.s139 - self.s138 * self.s138))
        self.ring = [0.0] * 100
        self.ok = [0] * 100
        self.first = NAN                                   # F129
        self.first_dir = 0                                 # short[260]

    def _twave(self, avg, roi, hr: float) -> int:
        n3 = self.f14
        base = avg[roi[1]]
        if hr != 0.0 and hr > 0.0:
            rr = _f(float(_f(float(self.fs * 60))) / hr)
            lim = n3 if not (float(_f(float(roi[0]))) + rr / 2.0 < n3) else _f(float(_f(float(roi[0]))) + rr / 2.0)
        else:
            lim = n3
        pos = 0.0
        neg = 0.0
        i = roi[1]
        while float(_f(float(i))) < lim:
            d = _f(avg[i] - base)
            if d > 0.0:
                pos = _f(pos + d)
            else:
                neg = _f(neg + abs(d))
            i += 1
        if pos > self.f34 * neg:
            return 1
        if neg > self.f34 * pos:
            return -1
        return 0

    def _polyfit(self, avg, end: int) -> float:
        a = 0.0
        b = 0.0
        for i in range(self.n137):
            a = _f(a + avg[end + i])
            b = _f(b + _f(1.0 * avg[end + i] * i))
        return _f((float(_f(float(self.n137))) * b - float(_f(float(self.s138))) * a) / self.f142)

    def _std(self, seg: int) -> float:
        vals = [self.ring[(seg - i + 100) % 100] for i in range(self.win) if self.ok[(seg - i + 100) % 100] == 1]
        if len(vals) == self.win:
            return mean_std(np.asarray(vals, np.float32))[1]
        return NAN

    def _change(self, level: float, slope: float, std: float, tdir: int) -> int:
        s = slope
        if math.isnan(level) or math.isnan(std):
            return 65535
        if self.first_dir == -1:
            s = 0.0 - slope
        if level <= (0.0 - self.f134) or level >= self.f134:
            if std <= self.f136:
                return 1 if (s <= self.f133 or math.isnan(s)) else -1
            return -1
        return 0

    def calc(self, cur, avg_st, roi, hr: float, seg: int, valid_seg: bool) -> STOut:
        lvl = _f((avg_st[roi[1] + self.off_end] - avg_st[roi[0] + self.off_on]) / 100.0)
        tdir = self._twave(avg_st, roi, hr)
        if math.isnan(self.first):
            self.first = lvl
        if self.first_dir == 0:
            self.first_dir = tdir
        rel = _f(lvl - self.first)
        slope = _f(self._polyfit(avg_st, roi[1]) * float(_f(float(self.fs))) / 1000.0) if self.off_end > 0 else NAN
        self.ring[seg % 100] = _f((cur[roi[1] + self.off_end] - cur[roi[0] + self.off_on]) / 100.0)
        self.ok[seg % 100] = 1 if valid_seg else 0
        o = STOut()
        o.level = lvl
        o.rel = rel
        o.std = self._std(seg)
        o.slope = slope
        o.cur_level = self.ring[seg % 100]
        o.change_abs = self._change(lvl, slope, o.std, tdir)
        o.change_rel = self._change(rel, slope, o.std, tdir)
        o.twave = tdir
        return o


def hq_values(avg: Sequence[float], roi: Tuple[int, int], F: Dict[int, float], K) -> Tuple[List[float], float, float]:
    """`CalcHQ.CalcHQValues(…, retICMI = null)`：返回 (HQ 包络 [roi0, roi1)，ROI RMS [500]，尾部 RMS [501])。"""
    from pyhq.exact.icmi import hf_filter
    r0, r1 = roi
    if r0 == 0 or r1 == 0:
        return [], NAN, NAN
    hf = hf_filter(avg, K)
    sq = [_f(v * v) for v in hf]
    env = fir_nophase(K.env_fir, sq)
    hq = [_f(math.sqrt(env[i])) if env[i] >= 0 else NAN for i in range(r0, r1)]
    acc = 0.0
    for i in range(r0, r1):
        acc = _f(acc + hf[i] * hf[i])
    n86, n88 = int(F[86]), int(F[88])
    acc2 = 0.0
    for v in ub.hq_tail(hf, r1, n86, n88):            # UB-7：roi1 + F88 + F86 > F14 时越界
        acc2 = _f(acc2 + v * v)
    return hq, _f(math.sqrt(1.0 * acc / (r1 - r0))), _f(math.sqrt(1.0 * acc2 / n86))
