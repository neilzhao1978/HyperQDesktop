"""pyhq.exact.leadavg — `BuildLeadData` 段平均逐句移植（审计 §M23）

C#：`BuildLeadData.BuildSegmentFromECG / ExtractRwavesInfo / RemoveBaseline / ClearSegment / GetQRSForAvg / GetLongQRS /
GetSegmentData / Reset`。每导联一个对象，60 块环形存储，状态跨块。

输入：平均用缓冲（`UpdateHistory(0)` = [上一块末 F144 | GetDataForAvg 块]；基线项为 0 时与检测缓冲相同）、
sat、RwaveData = {rwaves, ncorr（approved）, 本导联相关值 corr, FineAlign 修正 correction}。
"""

from __future__ import annotations

import math
from array import array
from dataclasses import dataclass, field
from typing import Dict, List, Optional, Sequence, Tuple

import numpy as np

from pyhq.exact.align import fine_align


def _f(v: float) -> float:
    return array("f", (v,))[0]


@dataclass
class AvgParams:
    fs: int        # I397 = F1
    f13: float     # F377：相关门限
    f80: int       # I388：段有效最少拍数
    f81: float     # F389：段有效最少比例
    f7: int        # I396：长 QRS 抽取步长
    beat: int      # I386 = F14：平均拍长度
    pre: int       # I390 = F15：R 前点数
    pre_long: int  # I391 = F17
    base_len: int  # I393 = F82：基线窗长
    base_off: int  # I392 = F83
    win_a: int     # I380 = min(F21, 59)
    win_b: int     # I382 = min(F41, 59)
    min_a: int     # I381 = F33
    min_b: int     # I383 = F44
    f85: int       # I384：最少相关导联数
    hist: int      # I378 = F144
    fine: bool     # B1516 = F190 ≠ 0
    long_len: int = 375   # I387


@dataclass
class SegOut:
    """SegmentLeadDataStruct 中本移植关心的部分。"""
    cur: List[float]          # +0：本块平均（无效块全 0）
    cur_ok: bool              # [13500]
    cur_count: int            # [3377]
    avg_a: List[float]        # +5500 字节：最近 win_a 块 QRS 加权平均（F21 窗）
    ok_a: bool                # [13501]
    long_a: List[float]       # +4000 字节：长 QRS 平均（块数平均）
    avg_b: List[float]        # +9500 字节：最近 win_b 块 QRS 加权平均（F41 窗，HQ 用）
    ok_b: bool                # [13502]


class BuildLeadData:
    def __init__(self, p: AvgParams):
        self.p = p
        self.seg = [[0.0] * p.beat for _ in range(60)]          # +1620
        self.lseg = [[0.0] * p.long_len for _ in range(60)]     # +1860
        self.sum_a = [0.0] * p.beat                             # I525
        self.sum_b = [0.0] * p.beat                             # I526
        self.sum_l = [0.0] * p.long_len                         # I527
        self.ok = [0] * 60                                      # I404
        self.cnt = [0] * 60                                     # I403
        self.last_base = 0.0                                    # F394
        self.last_rw = 0                                        # I395

    def _remove_baseline(self, ecg: List[float], n: int, rws: Sequence[int]) -> None:
        p = self.p
        num = p.pre - p.base_off
        prev = self.last_base
        pos = [self.last_rw] + [0] * len(rws)
        slope = [0.0] * len(rws)
        icpt = [0.0] * len(rws)
        for i, rw in enumerate(rws):
            s = 0.0
            for j in range(p.base_len):
                s = _f(s + ecg[rw - p.pre + p.base_off + j])
            s = _f(s / float(_f(float(p.base_len))))
            slope[i] = _f((s - prev) / float(_f(float(rw - pos[i]))))
            icpt[i] = _f(prev - slope[i] * float(_f(float(pos[i] - num))))
            prev = s
            pos[i + 1] = rw
        for i in range(len(rws)):
            j = max(0, pos[i] - num)
            end = min(n, pos[i + 1] - num)
            while j < end:
                ecg[j] = _f(ecg[j] - (slope[i] * float(_f(float(j))) + icpt[i]))
                j += 1
        self.last_base = prev
        self.last_rw = rws[-1] - n + p.hist // 2

    def _qrs_for_avg(self, ecg, n: int, sat, rw: int) -> Optional[List[float]]:
        p = self.p
        if rw + (p.beat - p.pre) >= n or rw - p.pre < 0:
            return None
        if int(np.sum(np.asarray(sat[rw - p.pre: rw - p.pre + p.beat]), dtype=np.int64)) < p.beat:
            return None
        s = 0.0
        for v in ecg[rw - p.pre + p.base_off: rw - p.pre + p.base_off + p.base_len]:
            if not math.isnan(v):
                s += v
        m = _f(float(_f(s)) / float(_f(float(p.base_len))))
        return [_f(ecg[rw - p.pre + i] - m) for i in range(p.beat)]

    def _long_qrs(self, ecg, n: int, sat, rw: int) -> Optional[List[float]]:
        p = self.p
        L = p.long_len
        if rw + (L - p.pre_long) >= n or rw - p.pre_long < 0:
            return None
        if int(np.sum(np.asarray(sat[rw - p.pre_long: rw - p.pre_long + L]), dtype=np.int64)) < L:
            return None
        out = [ecg[rw - p.pre_long + i * p.f7] for i in range(L)]
        s = 0.0
        for i in range(p.base_len):
            s = _f(s + ecg[rw + (p.base_off - p.pre + i)])
        s = _f(s / float(_f(float(p.base_len))))
        return [_f(v - s) for v in out]

    def build(self, ecg_in: np.ndarray, sat, rws_raw: Sequence[int], approved: Sequence[int],
              corr: Sequence[float], correction: Sequence[float], block: int) -> int:
        """`BuildSegmentFromECG`：返回本块计入平均的拍数（写回 BspAlgorithm `P+322896[lead]`）。"""
        p = self.p
        b = block % 60
        n = len(ecg_in)
        rws = [r % n for r in rws_raw]
        ecg = [float(v) for v in np.asarray(ecg_in, np.float32)]
        if rws:
            self._remove_baseline(ecg, n, rws)
        self.seg[b] = [0.0] * p.beat
        self.lseg[b] = [0.0] * p.long_len
        n3 = 0
        n4 = 0
        for i in range(len(rws) - 1):
            if approved[i] < p.f85 or not (corr[i] >= 1.0 * p.f13):
                continue
            q = self._qrs_for_avg(ecg, n, sat, rws[i])
            if q is not None:
                if p.fine:
                    q = fine_align(q, correction[i])
                self.seg[b] = [_f(self.seg[b][k] + q[k]) for k in range(p.beat)]
                n3 += 1
            q = self._long_qrs(ecg, n, sat, rws[i])
            if q is not None:
                if p.fine:
                    q = fine_align(q, correction[i])
                self.lseg[b] = [_f(self.lseg[b][k] + q[k]) for k in range(p.long_len)]
                n4 += 1
        d = len(rws) - 1
        ratio = (1.0 * n3 / d) if d != 0 else math.nan       # C# double 0/0 = NaN（比较为假）
        if n3 >= p.f80 or ratio >= p.f81:
            self.ok[b] = 1
            self.cnt[b] = n3
        else:
            self.ok[b] = 0
            self.cnt[b] = 0
            self.seg[b] = [0.0] * p.beat
        if n4 > 0 and self.ok[b] == 1:
            self.lseg[b] = [_f(v / float(_f(float(n4)))) for v in self.lseg[b]]
        else:
            self.lseg[b] = [0.0] * p.long_len
        b6 = (b - p.win_a + 60) % 60
        b7 = (b - p.win_b + 60) % 60
        for k in range(p.beat):
            self.sum_a[k] = _f(self.sum_a[k] + self.seg[b][k] - self.seg[b6][k])
            self.sum_b[k] = _f(self.sum_b[k] + self.seg[b][k] - self.seg[b7][k])
        for k in range(p.long_len):
            self.sum_l[k] = _f(self.sum_l[k] + self.lseg[b][k] - self.lseg[b6][k])
        return n3

    def segment(self, block: int) -> SegOut:
        """`GetSegmentData(nSegment = block)`。"""
        p = self.p
        nan = float("nan")
        na = qa = 0
        for i in range(p.win_a):
            k = (block - i + 60) % 60
            if self.ok[k] > 0:
                qa += self.cnt[k]
                na += 1
        if na < p.min_a:
            ok_a, avg_a, long_a = False, [nan] * p.beat, [nan] * p.long_len
        else:
            ok_a = True
            avg_a = [_f(v / float(_f(float(qa)))) for v in self.sum_a]
            long_a = [_f(v / float(_f(float(na)))) for v in self.sum_l]
        nb = qb = 0
        for i in range(p.win_b):
            k = (block - i + 60) % 60
            if self.ok[k] > 0:
                qb += self.cnt[k]
                nb += 1
        if nb < p.min_b:
            ok_b, avg_b = False, [nan] * p.beat
        else:
            ok_b = True
            avg_b = [_f(v / float(_f(float(qb)))) for v in self.sum_b]
        b = block % 60
        if self.ok[b] == 0:
            cur, cur_ok = [0.0] * p.beat, False
        else:
            cur = [_f(v / float(_f(float(self.cnt[b])))) for v in self.seg[b]]
            cur_ok = True
        return SegOut(cur, cur_ok, self.cnt[b], avg_a, ok_a, long_a, avg_b, ok_b)
