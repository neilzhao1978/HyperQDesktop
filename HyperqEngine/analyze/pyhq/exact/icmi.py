"""pyhq.exact.icmi — S7：harness `CalcICMI(d, c, kept, roi, true, l)` 单平均路径逐句移植（审计 §M29/§M30）

AlgorithmInterface `CalcICMI` → `ResetLeadData` → 每块 `BuildAvgSignal`（BuildSegmentFromAvg + GetSegmentData，取 F41 窗）
→ 取第 (n/2−1 + ⌊n/2⌋) mod n 块输出 → `SingleSegmentHQ`（SetROI + AvgEcg_noise.CalculateSingleAvg）
→ `CalcHQ.CalcHQValues`（FFT 带通 → hf；hf² → 包络 FIR；ROI/尾部 RMS）→ `CalcICMI.CalcICMIValues`（Hilbert 包络 → EstimateRAZ）
→ 有效性门 → `ICMIDiag.GetLead` → `GetDiag`。

常数表（FFT 旋转因子、FFT 滤波权、包络 FIR、Hilbert 低通 IIR）经超越函数得到：
`Constants.local()` 用 libm 自算（结构校验用），`Constants.from_dump()` 读 W20 运行时值（逐位验收用）。
"""

from __future__ import annotations

import math
import os
from array import array
from dataclasses import dataclass
from typing import Dict, List, Optional, Sequence, Tuple

import numpy as np

from pyhq import ub
from pyhq.exact import filters as FX
from pyhq.exact.align import build_fir, fir_nophase
from pyhq.exact.iir import build_iir
from pyhq.exact.preprocess import mean_std


def _f(v: float) -> float:
    return array("f", (v,))[0]


def _fdiv(a: float, b: float) -> float:
    """IEEE 除法（C# float/double 除零得 ±inf / NaN，Python 会抛错）。"""
    if b == 0.0:
        if a == 0.0 or math.isnan(a):
            return math.nan
        return math.copysign(math.inf, a) * (math.copysign(1.0, b))
    return a / b


# ---------------------------------------------------------------------------
# FFT_Data（DIF 蝶形 + 位反序 rotate），double 运算
# ---------------------------------------------------------------------------

class FFT:
    def __init__(self, n: int, cos_t: Optional[Sequence[float]] = None, sin_t: Optional[Sequence[float]] = None):
        self.n = n
        self.stages = 1
        k = 2
        while k < n + 1 and k != n:
            self.stages += 1
            k *= 2
        half = n // 2
        self.c = list(cos_t) if cos_t is not None else [math.cos(math.pi * 2.0 * i / n) for i in range(half)]
        self.s = list(sin_t) if sin_t is not None else [math.sin(math.pi * 2.0 * i / n) for i in range(half)]
        rev = [0] * n
        m, step = 1, half
        while m < n:
            for j in range(m, 2 * m):
                rev[j] = rev[j - m] + step
            m *= 2
            step //= 2
        self.rev = rev

    def _run(self, re: List[float], im: List[float], inverse: bool) -> Tuple[List[float], List[float]]:
        n = self.n
        num = n
        tw = 1
        c, s = self.c, self.s
        for _ in range(self.stages):
            num //= 2
            j = 0
            while j < n:
                for k in range(num):
                    t = k * tw
                    dr = re[j] - re[j + num]
                    di = im[j] - im[j + num]
                    if not inverse:
                        a = dr * c[t] - di * s[t]
                        b = dr * s[t] + di * c[t]
                    else:
                        a = dr * c[t] + di * s[t]
                        b = (0.0 - dr) * s[t] + di * c[t]
                    re[j] = re[j] + re[j + num]
                    im[j] = im[j] + im[j + num]
                    re[j + num] = a
                    im[j + num] = b
                    j += 1
                j += num
            tw = tw + tw
        return [re[self.rev[i]] for i in range(n)], [im[self.rev[i]] for i in range(n)]

    def fft(self, x: Sequence[float], xi: Optional[Sequence[float]] = None, inverse: bool = False):
        re = [0.0] * self.n
        im = [0.0] * self.n
        for i, v in enumerate(x):
            re[i] = float(v)
        if xi is not None:
            for i, v in enumerate(xi):
                im[i] = float(v)
        return self._run(re, im, inverse)


@dataclass
class Constants:
    fft_cos: Sequence[float]
    fft_sin: Sequence[float]
    hq_weight: Sequence[float]       # CalcHQ A558（float）
    env_fir: Sequence[float]         # _filtEnvelope 系数（double）
    hil_num: Sequence[float]         # Hilbert 低通 IIR
    hil_den: Sequence[float]

    @staticmethod
    def local(F: Dict[int, float], n_fft: int = 512) -> "Constants":
        fs = int(F[1])
        f1 = float(np.float32(180.0 / fs))
        f2 = float(np.float32(250.0 / fs))
        w = [0.0] * n_fft
        for i in range(1, n_fft // 2 + 1):
            a = float(np.float32(1.0 * n_fft * f1 / i))
            b = float(np.float32(1.0 * n_fft * f2 / i))
            w[i] = _f(1.0 / math.sqrt(1.0 + math.pow(a, 40.0)) * (1.0 - 1.0 / math.sqrt(1.0 + math.pow(b, 100.0))) / n_fft)
            w[n_fft - i] = w[i]
        env = build_fir(8, 0.0, 5.0 / fs)
        hn, hd = build_iir(int(F[200]), F[201] / fs, 0.0, 1)
        half = n_fft // 2
        return Constants([math.cos(math.pi * 2.0 * i / n_fft) for i in range(half)],
                         [math.sin(math.pi * 2.0 * i / n_fft) for i in range(half)], w, env, hn, hd)


def constants_from_dump(F: Dict[int, float], path: Optional[str] = None) -> "Constants":
    """W20 运行时常数（§104）：A558（FFT 权）、I2/I3（FFT 旋转因子，double）、env（包络 FIR）。
    实测 I2 有 13 项、I3 有 9 项与 Mac libm 差 1 ulp，必须用此表。Hilbert 的 FFT 用同一 `FFT_Data.Initiate(512)`，
    旋转因子相同；Hilbert 低通 IIR 未导出前仍用 `build_iir` 自算（EMG 同构滤波器已证逐位）。"""
    import csv
    if path is None:
        path = os.path.join(os.path.dirname(__file__), "..", "..", "..", "fixtures", "stages", "s7", "s7_const_case01.csv")
    d: Dict[str, Dict[int, str]] = {}
    for r in csv.reader(open(path)):
        try:
            d.setdefault(r[0], {})[int(r[1])] = r[2]
        except (ValueError, IndexError):
            pass
    vec = lambda k: [float(d[k][i]) for i in range(len(d[k]))]
    loc = Constants.local(F)
    hn, hd = loc.hil_num, loc.hil_den
    if "hil_num" in d:
        hn, hd = vec("hil_num"), vec("hil_den")
    return Constants(vec("I2"), vec("I3"), [float(np.float32(v)) for v in vec("A558")], vec("env"), hn, hd)


# ---------------------------------------------------------------------------
# BuildAvgSignal：BuildLeadData 的 FromAvg 路径（ResetLeadData 后、min_b = 0）
# ---------------------------------------------------------------------------

def build_avg_signal(curs: Sequence[Sequence[float]], cnts: Sequence[int], beat: int, win_a: int, win_b: int) -> List[float]:
    n = len(curs)
    seg = [[0.0] * beat for _ in range(60)]
    sum_a = [0.0] * beat
    sum_b = [0.0] * beat
    ok = [0] * 60
    cnt = [0] * 60
    outs: List[List[float]] = []
    for k in range(n):
        b = k % 60
        nr = int(cnts[k])
        ok[b] = 1 if nr > 0 else 0
        cnt[b] = nr
        nf = float(_f(float(nr)))
        seg[b] = [_f(float(curs[k][i]) * nf) for i in range(beat)]
        b2 = (b - win_a + 60) % 60
        b3 = (b - win_b + 60) % 60
        for j in range(beat):
            sum_a[j] = _f(sum_a[j] + seg[b][j] - seg[b2][j])
            sum_b[j] = _f(sum_b[j] + seg[b][j] - seg[b3][j])
        qb = 0
        for i in range(win_b):
            kk = (k - i + 60) % 60
            if ok[kk] > 0:
                qb += cnt[kk]
        q = float(_f(float(qb)))
        outs.append([_f(_fdiv(v, q)) for v in sum_b])     # min_b = 0 → 恒「有效」，qb = 0 时 inf/NaN
    num4 = n // 2 - 1
    num8 = int(math.floor(n / 2.0))
    store: Dict[int, List[float]] = {}
    for k in range(n):
        store[max((k - num8 + n) % n, 0)] = outs[k]
    return store[num4]


# ---------------------------------------------------------------------------
# EstimateRAZ（含 s[-1] = icmi[2] = NaN 的越界读语义）
# ---------------------------------------------------------------------------

def engine_sort(arr: List[float], order: Optional[List[int]] = None) -> None:
    """`Math<float>.Sort(Arr, order, len)`：Hoare 快排（中点为枢轴，不稳定），原地同时置换 order。相等值的次序依赖交换轨迹，照抄。"""
    def rec(l: int, r: int) -> None:
        i, j = l, r
        piv = arr[(l + r) // 2]
        while True:
            if arr[i] < piv and i < r:
                i += 1
                continue
            while piv < arr[j] and j > l:
                j -= 1
            if i <= j:
                arr[i], arr[j] = arr[j], arr[i]
                if order is not None:
                    order[i], order[j] = order[j], order[i]
                i += 1
                j -= 1
            if i > j:
                break
        if l < j:
            rec(l, j)
        if i < r:
            rec(i, r)
    if len(arr) > 0:
        rec(0, len(arr) - 1)


def _find_maxima(s: List[float], use_edge: bool, limit: int) -> Tuple[List[int], int]:
    out: List[int] = []
    num = 0
    if use_edge and s[0] > s[1]:
        out.append(0)
        num += 1
    for i in range(1, len(s) - 1):
        if (s[i] > s[i - 1] and s[i] >= s[i + 1]) or (s[i] >= s[i - 1] and s[i] > s[i + 1]):
            if num < limit:
                out.append(i)
            num += 1
    if use_edge and s[-1] > s[-2]:
        out.append(len(s) - 1)
        num += 1
    if num > len(out):
        raise ValueError("FindMaxima 极大值数超过 sLen/2：引擎随后越界读（候选 UB-4），需审计")
    return out, num


def _cross(s: List[float], p: int, forward: bool) -> int:
    n = len(s)
    if forward:
        if p < n - 1:
            v = s[p]
            seg = s[p + 1:]
            for i in range(len(seg) - 1):
                if (seg[i] > v and seg[i + 1] < v) or (seg[i] < v and seg[i + 1] > v):
                    return i + p + 1
        return -1
    if p > 0:
        v = s[p]
        k = p - 1
        while k > 0:
            if (s[k] > v and s[k - 1] < v) or (s[k] < v and s[k - 1] > v):
                return k
            k -= 1
    return -1


def estimate_raz(s: List[float], f4: float, use_edge: bool) -> Tuple[float, float, float]:
    """返回 (rel, abs, max)。读 s[−1] 时取 NaN（引擎读到 icmi[2]，其在入口被置 NaN）。"""
    n = len(s)
    sv = lambda i: math.nan if i < 0 else s[i]
    ptr, num2 = _find_maxima(s, use_edge, n // 2)
    vals = [s[ptr[i]] for i in range(num2)]
    order = list(range(num2))
    engine_sort(vals, order)                 # Math<float>.Sort(ptr3, ptr2, num2)：不稳定，照抄交换轨迹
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
            k8 = 0
            for k in range(num2):
                if p5 == ptr[k]:
                    k8 = k
                    break
            r = _f(_fdiv(s[p5], sv(ptr[k8 + 1]))) if k8 < num2 - 1 else 0.0
            if r < f4:
                continue                     # C# `if (num10 < F4) continue;`：连后向分支一起跳过（§M33）
            top = s[p5] if s[p5] > s[p6] else s[p6]
            a = _f(float(_f(float(p6 - p5 + 1))) * top)
            for l in range(p5, p6 + 1):
                a = _f(a - s[l])
            tot = _f(tot + a)
            mx = a if not (mx > a) else mx
        if p7 == -1:
            continue
        j = order[ii] - 1
        while j >= 0 and ptr[j] > p7:
            ptr[j] = -1
            j -= 1
        k14 = 0
        for m in range(num2):
            if p5 == ptr[m]:
                k14 = m
                break
        r = _f(_fdiv(s[p5], sv(ptr[k14 - 1]))) if k14 > 0 else 0.0
        if not (r < f4):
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


# ---------------------------------------------------------------------------
# CalcHQValues / CalcICMIValues / Hilbert
# ---------------------------------------------------------------------------

def hf_filter(x: Sequence[float], K: Constants) -> List[float]:
    """`CalcHQ.CompFFTFilter`：FFT → 乘权（float）→ IFFT（输入为 float 数组）→ 取实部前 len 点（float）。"""
    n = len(K.hq_weight)
    fft = FFT(n, K.fft_cos, K.fft_sin)
    re, im = fft.fft([float(v) for v in x])
    a = [_f(re[i] * K.hq_weight[i]) for i in range(n)]
    b = [_f(im[i] * K.hq_weight[i]) for i in range(n)]
    re2, _ = fft.fft(a, b, inverse=True)
    return [_f(re2[i]) for i in range(len(x))]


def hilbert_abs(x: Sequence[float], K: Constants) -> List[float]:
    """`Hilbert.CalcHilbert` + `GetAbs`（含 3 阶低通 filtfilt）。"""
    nx = len(x)
    n = 1
    while n < nx:
        n *= 2
    fft = FFT(n, K.fft_cos if n == len(K.fft_cos) * 2 else None, K.fft_sin if n == len(K.fft_sin) * 2 else None)
    re, im = fft.fft([float(v) for v in x])
    h = [0.0] * n
    h[0] = 1.0
    if (nx // 2) * 2 == nx:
        m = nx // 2
        h[m] = 1.0
    else:
        m = (nx + 1) // 2 - 1
        h[m] = 2.0
    for i in range(1, m):
        h[i] = 2.0
    a = [_f(float(_f(re[i])) * h[i]) for i in range(n)]
    b = [_f(float(_f(im[i])) * h[i]) for i in range(n)]
    re2, im2 = fft.fft(a, b, inverse=True)
    nf = float(_f(float(n)))
    ar = [_f(float(_f(re2[i])) / nf) for i in range(n)]
    ai = [_f(float(_f(im2[i])) / nf) for i in range(n)]
    out = [_f(math.sqrt(ar[i] * ar[i] + ai[i] * ai[i])) for i in range(nx)]
    if len(K.hil_num) > 0:
        out = FX.filtfilt(K.hil_num, K.hil_den, np.asarray(out, np.float32)).tolist()
    return out


@dataclass
class LeadResult:
    rel_pct: float
    abs_: float
    noise: float
    roi_rms: float
    tail: float
    valid: bool
    avg: List[float]
    hf: List[float]
    env: List[float]


def calc_lead(avg: List[float], roi: Tuple[int, int], F: Dict[int, float], K: Constants) -> LeadResult:
    r0, r1 = roi
    nan = math.nan
    if r0 == 0 or r1 == 0:
        return LeadResult(nan, nan, nan, 0.0, 0.0, False, avg, [], [])
    hf = hf_filter(avg, K)
    sq = [_f(v * v) for v in hf]
    henv = fir_nophase(K.env_fir, sq)
    acc = 0.0
    for i in range(r0, r1):
        acc = _f(acc + hf[i] * hf[i])
    n86, n88 = int(F[86]), int(F[88])
    acc2 = 0.0
    for v in ub.hq_tail(hf, r1, n86, n88):            # UB-7：roi1 + F88 + F86 > F14 时越界
        acc2 = _f(acc2 + v * v)
    roi_rms = _f(math.sqrt(1.0 * acc / (r1 - r0)))
    tail = _f(math.sqrt(1.0 * acc2 / n86))
    # CalcICMIValues（F208 = 0 → 不收窄）
    off = int(F[208])
    if off != 0:
        off *= int(F[1] / 1000.0)
    start = r0 + off - 1
    length = r1 - r0 + 1 - off * 2
    env = hilbert_abs(hf, K)
    s = env[start:start + length]
    rel, ab, _ = estimate_raz(s, F[219], F[202] != 0)
    ratio = _f(roi_rms / tail) if tail != 0.0 else math.inf
    valid = tail < F[193] and ratio > F[204] and roi_rms > F[205]
    if not valid:
        return LeadResult(nan, nan, nan, roi_rms, tail, False, avg, hf, env)
    # GetLead（numSeg = 1）：flag ⇔ tail < F203 且 roi/tail > F204 且 roi ≥ F205 且 rel 非 NaN；F209 = 0 → CalcReliableIndex
    flag = tail < F[203] and _f(roi_rms / tail) > F[204] and roi_rms >= F[205] and not math.isnan(rel)
    if not flag:
        return LeadResult(nan, nan, nan, roi_rms, tail, True, avg, hf, env)
    return LeadResult(_f(100.0 * rel), ab, tail, roi_rms, tail, True, avg, hf, env)


def get_diag(rels, roi, age: int, F) -> int:
    """`ICMIDiag.GetDiag`（F15 年龄修正 + 计数判码）。"""
    i20, i21, i22 = int(F[220]), int(F[221]), int(F[222])
    thr = float(np.float32(i21 - (float(np.float32(i21)) - float(np.float32(F[212]))) / (1.0 + math.exp(-i22 * (age - i20)))))
    pos = 0
    valid = 0
    for r in rels:
        if math.isnan(r):
            continue
        valid += 1
        if r >= thr:
            pos += 1
    width = roi[1] - roi[0] + 1
    if width > int(F[53]):
        return 1
    if pos >= int(F[214]):
        return 11
    if valid < int(F[216]):
        return 7
    if pos > int(F[215]):
        return 12
    return 10
