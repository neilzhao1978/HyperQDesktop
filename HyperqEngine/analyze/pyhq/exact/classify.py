"""pyhq.exact.classify — 逐拍分类（审计 §M23）

C#：`ExamineComplexes.AnalyzeData / FindFirstQRS / BuildTemplate / CheckComplexes / checkArrhythmia / SetArrhythmia /
GetQRS / GetAutoCorrWidth / isTemplateReady / Reset`、`BspAlgorithm.BuildCorrelationMatrix / isValidLead / isArrhythmia /
AddArrhythmia / isLifeThreteningArrhythmia / isPaceArrhythmia`、`HeartRate.GetMedRR`、`PeakDetection.isValidSegment`、
`XCorr.comp_zero_correlation`、`Math<int>.MeanStd`、`Math<float>.range`。

输出（每块）：逐导联逐拍相关值 corr[12][n]（-100 = 心律失常），逐拍相关导联数 ncorr[n]（`P+316896`），BeatClass[n]。
未移植（不影响段平均）：`chkDataQuality` 分支（只改本块心律失常列表，列表在下一块开头清零）。

依赖的跨块状态：每导联 ExamineComplexes、`P+322896`（上一块 BuildSegmentFromECG 计数）、`P+322964`、I80736/F80737/I80738、
`P+336012`/`P+342012` 环（AlignComplexes / 本函数写）、全局 ROI（上一块 DetectQRSMarkers）。
"""

from __future__ import annotations

import math
from array import array
from dataclasses import dataclass, field
from typing import Dict, List, Optional, Sequence, Tuple

import numpy as np

from pyhq.exact import filters as FX
from pyhq.exact.align import comp_correlation, max_arr, max_correlation, min_arr
from pyhq.exact.icmi import _fdiv
from pyhq.exact.preprocess import mean_std
from pyhq.exact.roi import RoiParams, get_lead_roi


def _f(v: float) -> float:
    return array("f", (v,))[0]


def zero_corr(X, Y, n: int) -> float:
    """`XCorr.comp_zero_correlation`（Pearson，float 累加）。"""
    a = b = c = d = e = 0.0
    for i in range(n):
        x = X[i]
        y = Y[i]
        a = _f(a + x)
        b = _f(b + x * x)
        c = _f(c + y)
        d = _f(d + y * y)
        e = _f(e + x * y)
    nf = float(_f(float(n)))
    prod = (nf * b - a * a) * (nf * d - c * c)
    den = _f(math.sqrt(prod)) if prod >= 0.0 else float("nan")   # 负数 → NaN，下面 NaN < 1e-8 为假，返回 NaN（照抄）
    if den < 1e-08:
        return 0.0
    return _f((nf * e - a * c) / den)


def frange(x) -> float:
    mn, _ = min_arr(x)
    mx, _ = max_arr(x)
    return _f(mx - mn)


def math_diff(x: Sequence[int]) -> int:
    """`Math<int>.diff`：C# 只是 x[1] - x[0]，不是 RCQ 的逐导联 diff。"""
    return int(x[1]) - int(x[0])


def linear_fit(sig: Sequence[float]) -> Optional[Tuple[float, float]]:
    """`Math<float>.LinearFit`：返回 (slope, intercept)；全 NaN/空返回 None。

    照抄 C# 的 float32 累加：num/num2/num3/num4 每次写回 float，最后两项也按 float 落点。
    """
    num = 0.0
    num2 = 0.0
    num3 = 0.0
    num4 = 0.0
    count = 0
    for i, value in enumerate(sig):
        v = _f(float(value))
        if math.isnan(v):
            continue
        num = _f(num + float(_f(float(i))))
        num2 = _f(num2 + float(_f(float(i * i))))
        num3 = _f(num3 + v)
        num4 = _f(num4 + float(_f(v * float(i))))
        count += 1
    if count == 0:
        return None
    nc = float(_f(float(count)))
    den = _f(nc * num2 - num * num)
    numerator = nc * num4 - num * num3
    if den == 0.0:
        slope = math.nan if numerator == 0.0 else math.copysign(math.inf, numerator)
    else:
        slope = _f(numerator / den)
    intercept = _f((num3 - slope * num) / nc)
    return slope, intercept


def int_mean_std(x: Sequence[int]) -> Tuple[float, float]:
    n = len(x)
    if n == 0:
        return float("nan"), float("nan")
    s = 0.0
    q = 0.0
    for v in x:
        s += v
        q += float(v * v)
    mean = _f(1.0 * s / n)
    k = 1.0 / (n - 1) if n > 1 else math.inf             # double 除零 → inf
    t = q - s * s / n
    v = k * t if not (math.isinf(k) and t == 0.0) else math.nan
    var = _f(v)
    return mean, (_f(math.sqrt(var)) if var > 0.0 else 0.0)


def autocorr_width(c: Sequence[float], first: int, length: int) -> int:
    k = first
    while k > 0 and c[k] > 0.5:
        k -= 1
    lo = k
    k = first
    while k < length - 1 and c[k] > 0.5:
        k += 1
    return k - lo


@dataclass
class ExParams:
    fs: int          # I754 = F1
    f13: float       # F755
    f18: float       # F759
    f20: float       # F760
    f80: int         # I761
    f81: float       # F762
    f53: int         # I764
    arr_len: int     # I652 = F14
    qrs_len: int     # I756 = F84 + 1
    num: Sequence[float] = ()   # EMG（GetIIRFilter(3)）
    den: Sequence[float] = ()
    roi: Optional[RoiParams] = None


class ExamineComplexes:
    def __init__(self, p: ExParams):
        self.p = p
        self.L = p.qrs_len
        self.h = (self.L - 1) // 2
        self.ntpl = 10
        self.need = self.ntpl - 2
        self.roi = (0, 0)                      # I991 / I992
        self.arr_tpl: List[List[float]] = []   # I982（最多 5 个）
        self.arr_aligned: List[bool] = []      # I985
        self.arr_list: List[int] = []          # I978（环 200）
        self.arr_cnt = 0                       # I980
        self.last_rw = 0                       # I990
        self.last_corr = 0.0                   # F989
        self.ac = [0.0] * (2 * self.L - 1)     # I986（Init 时 calloc，跨块保留；comp_correlation 不写时沿用旧内容）
        self.reset()

    def reset(self) -> None:
        self.tpl = [[0.0] * self.L for _ in range(self.ntpl)]   # I643
        self.tsum = [0.0] * self.L                              # I644
        self.cnt = 0                                            # I766
        self.found = False                                      # B3068
        self.ready = False                                      # B3069
        self.calls = 0                                          # I768
        self.found_at = -1                                      # I769

    def get_qrs(self, ecg, n: int, rw: int, ns: int, shift: int = -1) -> Optional[List[float]]:
        off = self.h if shift < 0 else shift
        if rw + ns - off >= n or rw - self.h < 0:
            return None
        if int(np.sum(np.asarray(self.sat[rw - off: rw - off + ns]), dtype=np.int64)) < ns:
            return None
        return list(ecg[rw - off: rw - off + ns])

    def is_ready(self) -> bool:
        if self.cnt >= self.ntpl:
            self.ready = True
        return self.ready

    def find_first(self, rws, aligned) -> bool:
        for i, rw in enumerate(rws):
            if aligned[i] != 1:
                continue
            q = self.get_qrs(self.data, self.n, rw, self.L)
            if q is None:
                continue
            self.tpl[self.cnt % self.ntpl] = q
            self.cnt += 1
            if self.cnt < self.ntpl:
                continue
            ok = sum(1 for j in range(self.ntpl) if zero_corr(self.tpl[j], q, self.L) > self.p.f18)
            if ok >= self.need:
                self.tpl[0] = list(q)
                self.tsum = list(q)
                self.cnt = 1
                self.found_at = self.calls
                return True
        return False

    def build_template(self, rw: int) -> None:
        q = self.get_qrs(self.data, self.n, rw, self.L)
        if q is None:
            return
        if zero_corr(self.tsum, q, self.L) > self.p.f18:
            self.tpl[self.cnt] = q
            self.tsum = [_f(self.tsum[i] + q[i]) for i in range(self.L)]
            self.cnt += 1

    def autocorr(self, x) -> List[float]:
        """自相关写入 I986；norm < 1e-8（平直 QRS）时引擎不写，沿用上次内容（省人医 xml_133 全长触发）。"""
        c = comp_correlation(x, self.L, x, self.L, 2 * self.L - 1, -self.L)
        if c is not None:
            self.ac = c + self.ac[len(c):]
        return self.ac

    def check_arrhythmia(self, rw: int, offset: int, is_aligned: bool) -> bool:
        p = self.p
        shift = int(0.4 * p.arr_len)
        w = self.get_qrs(self.data, self.n, rw, p.arr_len, shift)
        if w is None:
            return False
        for i in range(len(self.arr_tpl)):
            if not is_aligned or not self.arr_aligned[i]:
                c, _ = max_correlation(w, self.arr_tpl[i], p.arr_len, 0)
            else:
                c = zero_corr(w, self.arr_tpl[i], p.arr_len)
            if c > p.f18:
                return True
        r3 = _f(frange(self.tsum) / float(_f(float(self.ntpl))))
        r4 = frange(self.qrs)
        ok, q0, q1 = get_lead_roi(p.roi, w) if p.roi is not None else (False, 0, 0)
        if q0 == 0 or q1 == 0:
            q1 = 0
            q0 = q1
        if offset >= 0 and rw + offset - self.last_rw < p.fs * 2:
            rr = _fdiv(r4, r3)   # C# 全是 double 除法，除零得 inf/NaN（省人医 xml_133 全长触发）
            if is_aligned:
                c = zero_corr(self.tsum, self.qrs, self.L)
            else:
                c, _ = max_correlation(self.tsum, self.qrs, self.L, 0)
            if not is_aligned and c > p.f18 and rr < 1.2 and rr > 0.83:
                return False
            _, s6 = mean_std(np.asarray(self.tsum, np.float32))
            s6 = _f(s6 / float(_f(float(self.ntpl))))
            _, s7 = mean_std(np.asarray(self.qrs, np.float32))
            n8 = _f(_fdiv(1.0 * r4, s7))
            ac = self.autocorr(self.qrs)
            w9 = autocorr_width(ac, self.L, 2 * self.L - 1)
            ac = self.autocorr(self.tsum)
            w10 = autocorr_width(ac, self.L, 2 * self.L - 1)
            d11 = self.roi[1] - self.roi[0]
            d12 = q1 - q0
            ratio = _fdiv(1.0 * s7, s6)
            if not is_aligned and 0.9 < ratio < 1.1:
                return False
            if is_aligned and c > 0.5 and ((0.8 < ratio < 1.2) or (d12 > 0 and d11 > 0 and 0.8 * d11 > d12)
                                          or (rr < 1.2 and rr > 0.8)):
                return False
            if ((ratio > 0.2 or n8 > 2.0) and (rr > 1.25 or rr < 0.8 or c < p.f18)
                    and (ratio > 1.2 or ratio < 0.8 or c < 0.2)
                    and ((w9 > 0.75 * w10 and w9 > 30) or w9 >= 40) and c < 0.8):
                self.arr_list.append(rw + offset)
                self.arr_cnt += 1
                self.last_rw = rw + offset
                return True
        return False

    def check_complexes(self, rws, aligned, offset: int) -> None:
        self.cnt %= self.ntpl
        for i, rw in enumerate(rws):
            q = self.get_qrs(self.data, self.n, rw, self.L)
            if q is None:
                continue
            self.qrs = q
            if aligned[i] == 1:
                c = zero_corr(self.tsum, q, self.L)
                self.corr[i] = c
                if c > self.p.f20:
                    old = self.tpl[self.cnt]
                    self.tsum = [_f(self.tsum[k] + (q[k] - old[k])) for k in range(self.L)]
                    self.tpl[self.cnt] = q
                    self.cnt = (self.cnt + 1) % self.ntpl
                    self.last_rw = rw + offset
                    self.last_corr = c
                elif self.check_arrhythmia(rw, offset, True):
                    self.corr[i] = -100.0
            elif self.check_arrhythmia(rw, offset, False):
                self.corr[i] = -100.0
            else:
                self.corr[i] = zero_corr(self.tsum, q, self.L)

    def analyze(self, ecg: np.ndarray, sat, rws: List[int], aligned: List[int], offset: int) -> List[float]:
        self.calls += 1
        self.sat = sat
        self.corr = [0.0] * len(rws)
        self.data = FX.filtfilt(self.p.num, self.p.den, ecg).tolist()
        self.n = len(ecg)
        self.qrs = [0.0] * self.L
        if not self.found:
            self.found = self.find_first(rws, aligned)
        if not self.found:
            return self.corr
        for i, rw in enumerate(rws):
            if self.is_ready():
                break
            if aligned[i] == 1:
                self.build_template(rw)
        if not self.is_ready():
            if self.calls - self.found_at > 2:
                self.reset()
        else:
            self.check_complexes(rws, aligned, offset)
        return self.corr

    def set_arrhythmia(self, rw: int, is_aligned: bool) -> None:
        p = self.p
        if len(self.arr_tpl) >= 5:
            return
        w = self.get_qrs(self.data, self.n, rw, p.arr_len, int(0.4 * p.arr_len))
        if w is None:
            return
        for i in range(len(self.arr_tpl)):
            if not is_aligned or not self.arr_aligned[i]:
                c, _ = max_correlation(w, self.arr_tpl[i], p.arr_len, p.arr_len - 30)
            else:
                c = zero_corr(w, self.arr_tpl[i], p.arr_len)
            if c > 0.8:
                return
        self.arr_tpl.append(w)
        self.arr_aligned.append(is_aligned)


# ---------------------------------------------------------------------------
# BspAlgorithm.BuildCorrelationMatrix 及其判据
# ---------------------------------------------------------------------------

def med_rr(rws: Sequence[int], aligned: Sequence[int], fs: int) -> int:
    """`HeartRate.GetMedRR`（I5 = F1）。"""
    n = len(rws)
    last = -1
    rr: List[int] = []
    for i in range(1, n):
        if aligned[i] > 0 or (last > 0 and rws[i] - last > fs // 2):
            if last > 0:
                rr.append(rws[i] - last)
            last = rws[i]
    fallback = int(1.0 * (rws[n - 1] - rws[0]) / (n - 1))
    m = len(rr)
    if m > 5 and m > 0.6 * n:
        rr.sort()
        med = rr[int(0.5 * m)]
        close = sum(1 for v in rr if abs(v - med) < 50)
        mean, sd = int_mean_std(rr[1:m - 1])
        if m - close > 3 and (sd / mean > 0.2 or (m < 0.7 * (n - 1) and m < 10)):
            return fallback
        return med
    return fallback


@dataclass
class CorrState:
    """BuildCorrelationMatrix 的跨块状态（BspAlgorithm 字段）。"""
    ex: List[ExamineComplexes]
    fs: int = 1000
    f12: float = 0.9            # P[72823]
    f85: int = 0
    n_aligned: int = 0          # I80736
    r_aligned: float = 0.0      # F80737
    n_arr: int = 0              # I80738
    seg_count: List[int] = field(default_factory=lambda: [0] * 12)   # P+322896（上一块 BuildSegmentFromECG 返回）
    arr_count: List[int] = field(default_factory=lambda: [0] * 12)   # P+322964
    total: int = 0              # I72912（AlignComplexes 每拍 +1）
    abs_ring: Dict[int, int] = field(default_factory=dict)           # P+336012
    ncorr_ring: Dict[int, int] = field(default_factory=dict)         # P+342012
    arr_pos: List[int] = field(default_factory=list)                 # I102013
    arr_type: List[int] = field(default_factory=list)                # I102014


def _valid_lead(st: CorrState, lead: int, corr: Sequence[float], n: int, cand: int) -> bool:
    if n > 0:
        bad = sum(1 for v in corr[:n] if v < 0.7 and v != -100.0)
        if bad > 8 or 1.0 * bad / n > 0.5:
            return False
        b = -1 if 1.0 * cand / n > 2.5 else 0     # PeakDetection.isValidSegment（只会返回 −1 / 0）
        if b > 0 and st.n_aligned > 5:
            return True
        if b < 0:
            return False
    return ((st.n_aligned > 5 and st.r_aligned > 0.4 and (st.seg_count[lead] + st.arr_count[lead]) > 0.5 * st.n_aligned)
            or (st.n_aligned == 0 and st.seg_count[lead] > 5)
            or (st.n_arr > 5 and st.arr_count[lead] > 4))


def _is_arrhythmia(arr_lead: Sequence[bool], k: int, rws, aligned, n: int, med: int, nvalid: int, ncorr_k: int) -> bool:
    n2 = sum(arr_lead)
    if sum(arr_lead[:6]) == 0 or sum(arr_lead[6:]) == 0:
        return False
    if n2 < 6 and nvalid < 2:
        return False
    if n2 >= 4 and ncorr_k < n2:
        if k == 0:
            d = rws[k + 1] - rws[k]
            if d < 0.5 * med or (aligned[k] == 1 and ncorr_k > 2 and abs(d - med) < 0.1 * med):
                return False
        if k == n - 1:
            d = rws[k] - rws[k - 1]
            if d < 0.5 * med or (aligned[k] == 1 and ncorr_k > 2 and abs(d - med) < 0.1 * med):
                return False
        if 0 < k < n - 1:
            d = rws[k] - rws[k - 1]
            d2 = rws[k + 1] - rws[k - 1]
            if (abs(d2 - med) < 0.2 * med or (d < 0.4 * med and abs(d2 - med * 2) > 0.2 * med)
                    or ((rws[k + 1] - rws[k]) < 0.4 * med and abs(d2 - med * 2) > 0.2 * med)
                    or (aligned[k] == 1 and ncorr_k > 2 and abs(d - med) < 0.1 * med)):
                return False
        return True
    need = 2 if ncorr_k <= 2 else ncorr_k
    if n2 >= need:
        if k == 0 and (rws[k + 1] - rws[k]) > 1.1 * med:
            return True
        if k == n - 1 and (rws[k] - rws[k - 1]) < 0.9 * med:
            return True
        if 0 < k < n - 1:
            d7 = abs(rws[k + 1] - rws[k - 1])
            d8 = rws[k] - rws[k - 1]
            if 1.8 * med < d7 < 2.2 * med and abs(d8 - med) > 100:
                return True
    return False


def _life_threatening(st: CorrState) -> bool:
    if not st.arr_pos:
        return False
    last = st.arr_pos[-1]
    cnt = 0
    for k in range(len(st.arr_pos) - 1, 0, -1):
        if last - st.arr_pos[k] < st.fs * 5:
            cnt += 1
    return cnt > 3


def build_correlation_matrix(st: CorrState, bufs, sats, rws: List[int], aligned: List[int], block: int,
                             block_len: int, first: bool, roi: Tuple[int, int], cands: Sequence[int]):
    """返回 (corr[12][n], ncorr[n], beat_class[n])。`cands`：本块每导联 PeakDetection 候选计数 P[40]。"""
    n = len(rws)
    first_idx = st.total - n
    off = block * block_len if first else -1
    corr: List[List[float]] = []
    valid: List[bool] = []
    for l in range(12):
        ex = st.ex[l]
        ex.roi = roi
        c = ex.analyze(bufs[l], sats[l], rws, aligned, off)
        corr.append(list(c))
        valid.append(_valid_lead(st, l, c, n, cands[l]))
        st.arr_count[l] = 0
    nvalid = sum(valid)
    st.n_aligned = int(sum(aligned))
    st.r_aligned = _f(1.0 * st.n_aligned / n)
    st.arr_pos, st.arr_type = [], []
    med = med_rr(rws, aligned, st.fs)
    st.n_arr = 0
    ncorr = [0] * n
    cls = [-1] * n
    for j in range(n):
        arr_lead = [False] * 12
        for l in range(12):
            if corr[l][j] > st.f12:
                ncorr[j] += 1
            if corr[l][j] == -100.0 and (valid[l] or nvalid < 2):
                arr_lead[l] = True
        flag = _is_arrhythmia(arr_lead, j, rws, aligned, n, med, nvalid, ncorr[j])
        if flag:
            ncorr[j] = 0
            st.arr_pos.append(rws[j] + off)
            st.arr_type.append(0)
            st.n_arr += 1
            if _life_threatening(st):
                st.arr_type[-1] = 5
        # isPaceArrhythmia：只追加心律失常列表（影响本块后续 _life_threatening 的计数）
        if aligned[j] > 0 and med > 0 and ncorr[j] > st.f85 and not flag and first_idx > 0:
            i3 = (first_idx - 1 + j + 1000) % 1000
            i4 = (first_idx + j + 1000) % 1000
            d = st.abs_ring.get(i4, 0) - st.abs_ring.get(i3, 0)
            b = -1
            if float(_f(float(d))) < float(_f(0.75 * med)) and st.ncorr_ring.get(i3, 0) > st.f85:
                b = 4
            if _f(float(d)) > _f(med * 3.5):
                b = 3
            if _f(med * 2.6) < _f(float(d)) < _f(med * 3.5):
                b = 2
            if _f(med * 1.5) < _f(float(d)) < _f(med * 2.6):
                b = 1
            if b != -1:
                st.arr_pos.append(rws[j] + block * block_len)
                st.arr_type.append(b)
        if aligned[j] > 0 or ncorr[j] > 1:
            cls[j] = 10
        if flag:
            cls[j] = st.arr_type[-1]      # 列表最后一项 = 刚 AddArrhythmia 的这一拍（0 或 5）
        for l in range(12):
            if cls[j] in (0, 5):
                st.ex[l].set_arrhythmia(rws[j], aligned[j] != 0)
                if corr[l][j] == -100.0:
                    st.arr_count[l] += 1
            if cls[j] != -1:
                st.ex[l].last_rw = rws[j] + off
        if aligned[j] == 0:
            ncorr[j] = 0
        st.ncorr_ring[(j + first_idx + 1000) % 1000] = ncorr[j]
    return corr, ncorr, cls
