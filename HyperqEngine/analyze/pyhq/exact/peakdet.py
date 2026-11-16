"""pyhq.exact.peakdet — `PeakDetection` 逐句移植（审计 §M16）

IL：`PeakDetection.DetectQRSComplexes / InitThreshold / GetThreshold / UpdateThreshold`、
`CMedian<float,0>.SubtractMedian / MedianFilter`（Rest 388b5346）。

数值约定：引擎字段为 float32，中间运算提升为 double，再 `conv.r4` 存回。
这里用 Python float（= double）计算、`_f32` 截断，逐句对应 IL 的 conv 位置。

对拍状态：已逐位（real 53 例、语料、Stress 全链回归，§M47 后由 numba 加速）。
"""

from __future__ import annotations

import math
import struct
from dataclasses import dataclass, field
from typing import Callable, List, Optional, Sequence

import numpy as np

from pyhq.exact import cmedian as CM
from pyhq.exact._jit import njit


def _f32(x: float) -> float:
    return struct.unpack("f", struct.pack("f", x))[0]


@dataclass
class PeakParams:
    """`PeakDetection.InitiateParams` 读取的字段（值须取运行时 GetParam，勿用默认表）。"""
    f1: int            # +12 末段追加间隔
    f91: int           # +16 替换间隔
    f92: int           # +20 次级间隔
    f5: float          # +24 饱和上限
    f106: int          # +28 SubtractMedian 长度
    f107: float        # +32 幅度地板
    f144: int          # +36 预热（UpdateThreshold 仅 nInd > f144/2）
    f104: int          # +44 环形窗长 N
    f105: float        # +52 阈值系数 k


def running_median(x: np.ndarray, length: int) -> np.ndarray:
    """`CMedian.MedianFilter` 的中值序列——逐句移植见 `cmedian.py`（§M47）。

    L 为偶数（F106 = 150）时初始槽与 m = 1 重复读 X[h+1]，窗口不对称——照抄引擎（§M17）。
    """
    return CM.median_filter(x, length)


def subtract_median(x: np.ndarray, length: int) -> np.ndarray:
    """`CMedian.SubtractMedian`：y = f32(double(x) − double(med))。"""
    return CM.subtract_median(x, length)


@dataclass
class ThresholdState:
    """每导联一个，**跨块保留**（`P[68]` 只在 InitiateParams 清零）。"""
    n: int
    k: float
    warmup: int
    ring: List[float] = field(default_factory=list)
    pos: int = 0
    sum: float = 0.0
    sq: float = 0.0
    thr: float = 0.0
    inited: bool = False

    def init(self, buf: Sequence[float]) -> int:
        if self.inited:
            return 1
        self.sum = 0.0
        self.sq = 0.0
        self.ring = [0.0] * self.n
        for i in range(self.n):
            v = float(buf[i])
            self.ring[i] = v
            self.sum = _f32(self.sum + 1.0 * v)
            self.sq = _f32(self.sq + 1.0 * v * v)
        self.inited = True
        return self.n

    def get(self) -> float:
        s, q, n = self.sum, self.sq, self.n
        nf = float(_f32(float(n)))
        var = q - s * s / nf
        if var > 0.0:
            self.thr = _f32(s / nf + self.k * math.sqrt((q - s * s / nf) / float(_f32(float(n - 1)))))
        return self.thr

    def update(self, i: int, x: float) -> None:
        if i > self.warmup // 2:
            old = self.ring[self.pos]
            self.ring[self.pos] = x
            self.pos = (self.pos + 1) % self.n
            self.sum = _f32(self.sum - old + x)
            self.sq = _f32(self.sq - old * old + x * x)


@njit
def _r32(v):
    return np.float64(np.float32(v))


@njit
def _detect_k(b, e, sat, n, i0, floor, f5, f91, f92, f1, warmup, nring, k, ring, st):
    """detect 主循环（ThresholdState.get / update 内联；st = [pos, sum, sq, thr]，原地更新）。"""
    r = np.empty(n, dtype=np.int64)
    nr = 0
    last = 0.0
    cand = 0                    # P[40]：候选计数（isValidSegment 用），每次调用清零
    nf = _r32(float(nring))
    nm1 = _r32(float(nring - 1))
    pos = int(st[0])
    i = i0
    while i < n - 1:
        cur = b[i]
        s, q = st[1], st[2]
        var = q - s * s / nf
        if var > 0.0:
            st[3] = _r32(s / nf + k * math.sqrt((q - s * s / nf) / nm1))
        thr = st[3]
        if (abs(e[i]) > floor and abs(cur) > floor / 2.0 and cur < f5 and cur > thr
                and cur >= b[i - 1] and cur >= b[i + 1]):
            cand += 1               # IL_0121：过幅度/阈值/局部极大后、饱和窗检查前 +1
            lo = max(0, i - 10)
            hi = i + 10 if i + 10 < n else n
            ns = 0
            for t in range(lo, hi):
                ns += sat[t]
            if ns < hi - lo:
                i += 1              # IL_0163: 饱和窗不全 → 直接下一点，**不调用** UpdateThreshold
                continue
            if nr == 0:
                r[0] = i
                nr = 1
                last = cur
            else:
                d = i - r[nr - 1]
                if d < f91:
                    if cur > last:
                        r[nr - 1] = i
                        last = cur
                    cand -= 1           # IL_01a2
                elif d < f92:
                    if last / cur < 0.5:
                        r[nr - 1] = i
                        last = cur
                    elif cur / last > 0.75:
                        r[nr] = i
                        nr += 1
                        last = cur
                elif cur / last > 0.3 or d > f1:
                    r[nr] = i
                    nr += 1
                    last = cur
        if i > warmup // 2:         # ThresholdState.update
            old = ring[pos]
            ring[pos] = cur
            pos = (pos + 1) % nring
            st[1] = _r32(st[1] - old + cur)
            st[2] = _r32(st[2] - old * old + cur * cur)
        i += 1
    st[0] = pos
    return r[:nr], cand


def detect(ecg: np.ndarray, sat: Sequence[int], p: PeakParams, state: ThresholdState,
           filtfilt: Callable[[np.ndarray], np.ndarray]) -> List[int]:
    """`PeakDetection.DetectQRSComplexes(ECG, len, sat, Rwaves)`。

    `filtfilt`：引擎 `Filters.filtfilt` + `_filtEMG` 运行时系数（float32 入/出），由调用方注入。
    """
    ecg = np.asarray(ecg, np.float32)
    n = len(ecg)
    buf = subtract_median(ecg, p.f106)
    buf = running_median(buf, 13)
    buf = np.asarray(filtfilt(buf), np.float32)
    buf = np.abs(buf).astype(np.float32)      # f32(fabs(double(x))) 与 float32 取绝对值相同
    i0 = state.init(buf.tolist())
    st = np.array([float(state.pos), state.sum, state.sq, state.thr])
    ring = np.asarray(state.ring, dtype=np.float64)
    r, cand = _detect_k(buf.astype(np.float64), ecg.astype(np.float64), np.asarray(list(sat), dtype=np.int64), n, i0,
                        float(p.f107), float(p.f5), int(p.f91), int(p.f92), int(p.f1), int(state.warmup),
                        int(state.n), float(state.k), ring, st)
    state.ring = ring.tolist()
    state.pos, state.sum, state.sq, state.thr = int(st[0]), float(st[1]), float(st[2]), float(st[3])
    r = [int(v) for v in r]
    state.cand = cand
    return r
