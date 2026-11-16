"""pyhq.exact.align — `BspAlgorithm.AlignComplexes` + `PeakAlignment` 逐句移植（审计 §M21）

C#：`BspAlgorithm.AlignComplexes`、`PeakAlignment.SetData / DetectFirstComplex / FindFirstQRS / checkFirstComplex /
SetFirstComplex / AlignComplex / UpdateTemplate / GetQRSForCorrelation / GetFineAlignment / InitiateFineAlignment`、
`XCorr.comp_correlation / MaxCorrelation / sumXY`、`Math<float>.maxArr / minArr / maxAbsArr / MeanStd`。

状态全部**跨块保留**：5 个 PeakAlignment（模板环 I2[100]、模板和 I3、计数 I13、首搏标志 [72]），
以及 BspAlgorithm 的首搏标志 `P+291248`（W10 / §87：real_05 恒为 0 → 0 拍对齐）。

`FineAlign`（F190 = 1，W16）：512 抽头 Hamming-sinc 插值矩阵按 C# 重建（sin/cos 走 libm；全链回归逐位，未见 1 ulp 差）。
对拍状态：待 W15（对齐前峰位）与对齐导联号、F12/F20/F84/F190、`P[72823]`、对齐滤波系数的运行时值。
"""

from __future__ import annotations

import math
from array import array
from dataclasses import dataclass, field
from typing import List, Optional, Sequence, Tuple

import numpy as np

from pyhq.exact import filters as FX
from pyhq.exact.preprocess import mean_std
from pyhq.exact._jit import njit


def _f(v: float) -> float:
    return array("f", (v,))[0]


@njit
def _sum_xy_k(x, y, n):
    s = np.float32(0.0)
    for i in range(n):
        s = np.float32(np.float64(s) + x[i] * y[i])
    return np.float64(s)


def _a64(x) -> np.ndarray:
    return np.ascontiguousarray(x, dtype=np.float64)


def sum_xy(x, y, n: int) -> float:
    return float(_sum_xy_k(_a64(x), _a64(y), n))


def max_arr(x) -> Tuple[float, int]:
    """`Math<float>.maxArr`（首个非 NaN 起，严格大于才更新）。"""
    i = 0
    while i < len(x) and math.isnan(x[i]):
        i += 1
    v, k = x[i], i
    for j in range(len(x)):
        if not math.isnan(x[j]) and x[j] > v:
            v, k = x[j], j
    return v, k


def min_arr(x) -> Tuple[float, int]:
    i = 0
    while i < len(x) and math.isnan(x[i]):
        i += 1
    v, k = x[i], i
    for j in range(len(x)):
        if not math.isnan(x[j]) and x[j] < v:
            v, k = x[j], j
    return v, k


def max_abs_arr(x) -> Tuple[float, int]:
    mn, mi = min_arr(x)
    mx, xi = max_arr(x)
    return (mn, mi) if abs(mn) > abs(mx) else (mx, xi)


@njit
def _maxcorr_k(X, Y, n, shift):
    m = 2 * n - 1
    best = 0.0
    bi = 0
    i = shift
    while i < n:
        s = np.float32(0.0)
        for j in range(i + 1):
            s = np.float32(np.float64(s) + X[j] * Y[n - 1 - i + j])
        if s > best:
            best, bi = np.float64(s), i
        i += 1
    while i < m - shift * 2:
        s = np.float32(0.0)
        for j in range(m - i):
            s = np.float32(np.float64(s) + X[i - n + j + 1] * Y[j])
        if s > best:
            best, bi = np.float64(s), i
        i += 1
    return best, bi


def max_correlation(X, Y, n: int, shift: int = 0) -> Tuple[float, int]:
    """`XCorr.MaxCorrelation`：返回 (maxCor, maxInd)；归一化 = sqrt(ΣX²·ΣY²)/(2n)·(2n−1)。"""
    X, Y = _a64(X), _a64(Y)
    a = float(_sum_xy_k(X, X, n))
    b = float(_sum_xy_k(Y, Y, n))
    m = 2 * n - 1
    norm = _f(math.sqrt(a * b) / (m + 1) * m)
    if norm < 1e-08:
        return 0.0, 0
    best, bi = _maxcorr_k(X, Y, n, shift)
    return _f(float(best) / norm), int(bi)


@njit
def _compcorr_k(X, lx, Y, ly, lcorr, min_dist, norm, out):
    c = 0
    i = ly + min_dist
    while i < ly:
        s = np.float32(0.0)
        for j in range(i + 1):
            s = np.float32(np.float64(s) + X[j] * Y[ly - 1 - i + j])
        out[c] = np.float32(1.0 * np.float64(s) / norm)
        c += 1
        i += 1
    while i < lx and c < lcorr:
        s = np.float32(0.0)
        k = 0
        for j in range(i - ly, i):
            s = np.float32(np.float64(s) + X[j] * Y[k])
            k += 1
        out[c] = np.float32(1.0 * np.float64(s) / norm)
        c += 1
        i += 1
    while c < lcorr:
        s = np.float32(0.0)
        for j in range(ly + lx - i - 1):
            s = np.float32(np.float64(s) + X[i - ly + j + 1] * Y[j])
        out[c] = np.float32(1.0 * np.float64(s) / norm)
        c += 1
        i += 1
    return c


def comp_correlation(X, lx: int, Y, ly: int, lcorr: int, min_dist: int) -> List[float]:
    """`XCorr.comp_correlation`（norm < 1e-8 时引擎不写 CorrArr——沿用上次内容；这里返回 None 由调用方处理）。"""
    X, Y = _a64(X), _a64(Y)
    a = float(_sum_xy_k(X, X, lx))
    b = float(_sum_xy_k(Y, Y, ly))
    norm = _f(math.sqrt(a * b) / (lcorr + 1) * lcorr)
    if norm < 1e-08:
        return None
    out = np.empty(lcorr + max(0, -min_dist) + 1, dtype=np.float64)
    c = _compcorr_k(X, lx, Y, ly, lcorr, min_dist, norm, out)
    return out[:c].tolist()


# ---- FineAlign（F190 ≠ 0）：512 抽头 Hamming 窗 sinc 低通（f2 = 1/160）→ 64 相 × 8 抽头插值矩阵 ----
_INTERP: Optional[List[List[float]]] = None


def _hamming(n: int) -> List[float]:
    """`WindFunc.BuildHamming`：注意偶数长度时偏移项 `(1−n%2)/2` 是**整数除法 = 0**（照抄）。"""
    w = [0.0] * n
    odd = n % 2
    half = n // 2
    for i in range(half + odd):
        t = _f(1.0 * i + float((1 - odd) // 2))
        v = _f(0.54 + 0.46 * math.cos(math.pi * 2.0 * t / (n - 1)))
        w[half + i] = v
        w[half - i - (1 - odd)] = v
    return w


def _sinc(x: float) -> float:
    return 1.0 if x == 0.0 else math.sin(math.pi * x) / (math.pi * x)


def _bessel0(beta: float) -> float:
    """`WindFunc.bessel0`：float 累加、25 项级数，照抄 C# 循环。"""
    eps = 1e-9
    half = _f(0.5 * float(_f(float(beta))))
    term = half
    fact = _f(1.0)
    sq = _f(term * term)
    total = _f(1.0 + sq)
    for i in range(2, 100):
        if not (sq > eps):
            break
        term = _f(term * half)
        fact = _f(fact * float(i))
        sq = _f(term * term / (fact * fact))
        total = _f(total + sq)
    return total


def _kaiser(n: int, beta: int) -> List[float]:
    """`WindFunc.BuildKaiserWin`（C# 的 int beta；偶数长度同样有偏移）。"""
    w = [0.0] * n
    den = abs(_bessel0(float(beta)))
    odd = n % 2
    denom = float((n - 1) * (n - 1))
    half = (n + 1) // 2
    for i in range(half):
        t = _f(float(i) + 0.5 * float(1 - odd))
        t = _f(4.0 * t * t)
        val = _f(abs(_bessel0(float(_f(float(beta) * math.sqrt(1.0 - float(t) / denom)))) / den))
        w[half + i - odd] = val
        w[half - i - 1] = val
    return w


def build_fir(n: int, f1: float, f2: float, window: int = 0, beta: int = 0) -> List[float]:
    """`FIR.BuildFIRFilter`（窗型 0 = Hamming，非 0 = Kaiser）；f1/f2 为 float 字段转 double。"""
    f1 = float(np.float32(f1))
    f2 = float(np.float32(f2))
    odd = n % 2
    half = (n - odd) // 2
    fn = f2 + f1
    if f2 < f1:
        fn = 1.0
    w = _hamming(n) if window == 0 else _kaiser(n, beta)
    c = [0.0] * n
    for k in range(half + odd):
        t = _f(float(k) + (1 - odd) / 2.0)
        v = 2.0 * (_sinc(2.0 * f2 * t) * f2 - _sinc(2.0 * f1 * t) * f1) * float(w[half + k])
        c[half + k] = v
        c[half - k - (1 - odd)] = v
    s = 0.0
    re = 0.0
    im = 0.0
    for k in range(n):
        s += c[k]
        re += math.cos(math.pi * k * fn) * c[k]
        im += math.sin(math.pi * k * fn) * c[k]
    if f2 <= 0.5 and f1 > 0.0 and f2 > 0.0:
        s = math.sqrt(re * re + im * im)
    return [v / s for v in c]


def _interp_matrix() -> List[List[float]]:
    global _INTERP
    if _INTERP is None:
        filt = build_fir(512, 0.0, 1.0 / 160.0)
        m = []
        for i in range(64):
            tot = 0.0
            for j in range(8):
                tot += filt[j * 64 + i]
            m.append([filt[j * 64 + i] / tot for j in range(8)])
        _INTERP = m
    return _INTERP


def fir_nophase(num: Sequence[float], x: Sequence[float]) -> List[float]:
    """`Filters.FIR_NoPhase`：边界处按实际参与点数 num3 缩放（`·num3/FilterLen`）。"""
    L = len(num)
    n = len(x)
    if L >= n:
        return list(x)
    y = [0.0] * n
    if L % 2 == 0:
        h = L // 2
        rng = range(-h, h)
    else:
        h = (L - 1) // 2
        rng = range(-h, h + 1)
    for i in range(n):
        acc = 0.0
        cnt = 0
        for j in rng:
            if 0 <= i + j < n:
                acc += num[j + h] * x[j + i]
                cnt += 1
        y[i] = _f(acc * cnt / L)
    return y


def fine_align(qrs: List[float], correction: float) -> List[float]:
    """`FineAlign(QRS, n, correction)`：分数延迟插值（原地）。"""
    n = len(qrs)
    k = int(math.floor(correction))
    d = (correction - float(np.float32(k))) * 64.0
    fix = int(math.floor(d)) if d > 0.0 else int(math.ceil(d))
    ph = 64 - fix - 1
    y = fir_nophase(_interp_matrix()[ph % 64], qrs)
    if k < 0:
        out = list(qrs)
        for i in range(n - 1, 0, -1):
            out[i] = y[i - 1]
        return out
    return y


@dataclass
class AlignParams:
    fs: int = 1000          # F1
    pl_freq: int = 50       # F3（checkFirstComplex 用）
    hist: int = 2000        # F144（I9）
    qrs_len: int = 0        # I10 = F84 + 1
    thr_first: float = 0.0  # F12 → F14
    thr_update: float = 0.0  # F20 → F15
    fine: bool = False      # F190 ≠ 0
    aligned_thr: float = 0.0  # BspAlgorithm P[72823]
    leads: Tuple[int, ...] = (0, 1, 2, 3, 4)  # P+291652
    num: Sequence[float] = ()  # 对齐滤波（类型 1）运行时系数
    den: Sequence[float] = ()


class PeakAlignment:
    def __init__(self, p: AlignParams):
        self.p = p
        self.L = p.qrs_len
        self.h = (self.L - 1) // 2
        self.lcorr = 2 * self.L - 1
        self.templates = [[0.0] * self.L for _ in range(100)]   # I2
        self.tsum = [0.0] * self.L                              # I3
        self.qrs = [0.0] * self.L                               # I4
        self.corr = [0.0] * self.lcorr                          # I6
        self.count = 0                                          # I13
        self.found = False                                      # [72]
        self.data: List[float] = []                             # I1
        self.n = 0                                              # I8
        # InitiateFineAlignment
        n2 = 0.0
        n3 = 0.0
        for i in range(5):
            v = _f(1.0 * (i - 2))
            n2 = _f(n2 + v * v)
            n3 = _f(n3 + v * v * v * v)
        n5 = _f((5.0 * n3 - n2 * n2) / n2)
        self.fa_off = [int(_f(1.0 * (i - 2))) for i in range(5)]
        self.fa_a = [_f(n5 * _f(1.0 * (i - 2))) for i in range(5)]
        self.fa_b = [_f(2.0 * (5.0 * _f(1.0 * (i - 2)) ** 2 - n2)) for i in range(5)]

    def set_data(self, ecg: np.ndarray) -> None:
        self.n = len(ecg)
        self.data = FX.filtfilt(self.p.num, self.p.den, ecg).tolist()

    def get_qrs(self, ecg, sat, rwave: int) -> bool:
        rwave %= self.n
        if rwave - self.h + self.L >= self.n or rwave - self.h < 0:
            return False
        if int(np.sum(np.asarray(sat[rwave - self.h: rwave - self.h + self.L]), dtype=np.int64)) < self.L:   # Math<char>.sum 用 double 累加
            return False
        self.qrs = list(ecg[rwave - self.h: rwave - self.h + self.L])
        return True

    def check_first(self) -> bool:
        mean, sd = mean_std(np.asarray(self.qrs, np.float32))
        q = self.qrs
        idx = [i for i in range(1, self.L - 1) if q[i] > q[i - 1] and q[i] > q[i + 1] and q[i] > mean + sd]
        acc = 0.0
        for j in range(1, len(idx)):
            acc = _f(acc + _f(1.0 * (idx[j] - idx[j - 1]) / (len(idx) - 1)))
        # 局部峰的平均间隔 → 频率；像工频（|f − F3| < 10 且峰数够多）则拒收为首搏
        f = _f(1.0 * self.p.fs / acc) if acc != 0.0 else math.inf
        if len(idx) + 2 > int(1.0 * self.L * self.p.pl_freq / self.p.fs) and abs(f - float(self.p.pl_freq)) < 10.0:
            return False
        return True

    def find_first(self, sat, rw: List[int]) -> bool:
        if not self.get_qrs(self.data, sat, rw[0]):
            return False
        _, k = max_abs_arr(self.qrs)
        if not self.get_qrs(self.data, sat, rw[0] + k - self.h):
            return False
        rw[0] = rw[0] + k - self.h
        self.templates[self.count % 10] = list(self.qrs)
        self.count += 1
        if self.count >= 10:
            ok = 0
            for i in range(10):
                c, _ = max_correlation(self.templates[i], self.qrs, self.L)
                if c > self.p.thr_first:
                    ok += 1
            if ok >= 8 and self.check_first():
                self.templates[0] = list(self.qrs)
                return True
        return False

    def detect_first(self, sat, rw: List[int]) -> bool:
        if not self.found:
            self.found = self.find_first(sat, rw)
        elif self.get_qrs(self.data, sat, rw[0]):
            c, k = max_correlation(self.templates[0], self.qrs, self.L)
            k -= self.L
            if abs(k) < self.L / 2.0:
                rw[0] -= k
            if c > self.p.thr_first:
                self.templates[0] = list(self.qrs)
        return self.found

    def set_first(self, sat, rwave: int) -> None:
        self.get_qrs(self.data, sat, rwave)
        for i in range(100):
            self.templates[i] = list(self.qrs)
        self.tsum = [_f(_f(100.0) * v) for v in self.qrs]
        self.count = 1

    def fine_alignment(self, corr, k: int) -> float:
        if not self.p.fine:
            return 0.0
        a = 0.0
        b = 0.0
        for i in range(5):
            j = k + self.fa_off[i]
            a = _f(a + self.fa_a[i] * corr[j])
            b = _f(b + self.fa_b[i] * corr[j])
        return 0.0 if b == 0.0 else _f(a / b)

    def align(self, sat, rw: List[int]) -> Tuple[float, float]:
        """返回 (Correction, CorrVal)，并原地改 rw[0]。"""
        if not self.get_qrs(self.data, sat, rw[0]):
            return 0.0, 0.0
        c = comp_correlation(self.tsum, self.L, self.qrs, self.L, self.lcorr, -self.L)
        if c is not None:
            self.corr = c
        v, k = max_arr(self.corr)
        corr_fix = self.fine_alignment(self.corr, k)
        k -= self.L
        if abs(k) < self.L / 2.0:
            rw[0] -= k
        else:
            v = 0.0
        return corr_fix, v

    def update_template(self, sat, rwave: int, correction: float) -> None:
        self.count %= 100
        if not self.get_qrs(self.data, sat, rwave):
            return
        if self.p.fine:
            self.qrs = fine_align(self.qrs, correction)
        c, _ = max_correlation(self.tsum, self.qrs, self.L)
        if c > self.p.thr_update:
            old = self.templates[self.count]
            self.templates[self.count] = list(self.qrs)
            self.tsum = [_f(self.tsum[i] + self.qrs[i] - old[i]) for i in range(self.L)]
            self.count = (self.count + 1) % 100


@dataclass
class AlignState:
    pas: List[PeakAlignment]
    first: bool = False      # BspAlgorithm P+291248
    total: int = 0           # I72912：仅首搏建立后每拍 +1
    head: int = 0            # I72813：AnalyzeData 末尾 += numQRS（mod 1000）
    abs_ring: dict = field(default_factory=dict)     # P+336012[I72912 % 1000] = 绝对样本号
    corr_ring: dict = field(default_factory=dict)    # P+328012[(I72813+j) % 1000] = Correction（FineAlign 用）
    val_ring: dict = field(default_factory=dict)     # P+332012


def align_complexes(st: AlignState, bufs: np.ndarray, sats: np.ndarray, rwaves: List[int],
                    block: int = 0, block_len: int = 10000) -> List[int]:
    """`BspAlgorithm.AlignComplexes`：原地改写 rwaves，返回 Aligned 标志；维护 total/abs_ring/corr_ring。
    调用方须在本块全部处理完后执行 `st.head = (st.head + len(rwaves)) % 1000`（AnalyzeData 末尾）。"""
    p = st.pas[0].p
    for pa, l in zip(st.pas, p.leads):
        pa.set_data(bufs[l])
    aligned = [0] * len(rwaves)
    for j in range(len(rwaves)):
        if not st.first:
            tot, cnt = 0, 0
            for pa, l in zip(st.pas, p.leads):
                rw = [rwaves[j]]
                if pa.detect_first(sats[l], rw):
                    tot += rw[0]
                    cnt += 1
            if cnt >= 3:
                tot = int(tot / cnt)            # C# `num2 /= num3`（int 除法，向零取整）
                st.first = True
                for pa, l in zip(st.pas, p.leads):
                    pa.set_first(sats[l], tot)
        if not st.first:
            continue
        pos, cor, val = [], [], []
        for pa, l in zip(st.pas, p.leads):
            rw = [rwaves[j]]
            c, v = pa.align(sats[l], rw)
            pos.append(rw[0])
            cor.append(c)
            val.append(v)
        v, k = max_arr(val)
        rwaves[j] = pos[k]
        slot = (st.head + j) % 1000
        if v > p.aligned_thr:
            aligned[j] = 1
            for pa, l in zip(st.pas, p.leads):
                pa.update_template(sats[l], rwaves[j], cor[k])
            st.corr_ring[slot] = cor[k]
            st.val_ring[slot] = v
        else:
            st.corr_ring[slot] = 0.0
            st.val_ring[slot] = 0.0
        st.abs_ring[st.total % 1000] = rwaves[j] + block * block_len
        st.total += 1
    return aligned
