"""pyhq.exact.rcq — `BspAlgorithm.RecalcRCQ`（RCQ 应用类型 101）逐句移植，float32 落点照抄（审计 §M39）

C#：`BspAlgorithm.RecalcRCQ`、`RCQ.CalcRCQParams / LoadConfig / InitiateRCQ / GetTimeFrame / CalcTargetHR / ConvertTimeToSeg /
isValidTimeFrame / CalcRelThreshold / CalcRCQPerLead / BuildSNRArray / BuildDiffArray / GetSNR / GetNanRatio / CalcRCQ /
HyperQInterpretation / InterpolateRCQ / DetectSupineStand`、`Interpolation.pcinterp`、`Math<T>.round`（≥ .5 进位）。

越界读的确定性（§M40 更正 §M39）：
  * `BuildDiffArray` 读 `rms[n]`、`DetectSupineStand` 读 `rms[p .. p+F184)`：RCQData 由 `InitiateArrays` 置 NaN（HR 置 0），
    `FillDataStructure` 每块按块号写入在线 HQ rms/noise/noisyHR；RecalcRCQ 只覆盖前 n 项 → n 之后是**在线逐块值**，确定且可由逐块输出重建；
  * `HyperQInterpretation` 的 `maxArr(I8 + num8, num9 − num8 + 1)` 在 offset = n·10 时读 `I8[n]`：`allocLocalMem(n)` 恰好 n 项 →
    **真越界（UB-5）**，仅在判码 2 的分支可达。实现：遇到即告警，按「越界值不参与（视为 NaN）」计算并在结果里标记。
"""

from __future__ import annotations

import math
from array import array
from dataclasses import dataclass, field
from typing import Dict, List, Optional, Sequence, Tuple

import numpy as np

from pyhq.exact.icmi import engine_sort
from pyhq.exact.peakdet import running_median

NAN = math.nan


def _f(v: float) -> float:
    return array("f", (v,))[0]


def rnd(x: float) -> int:
    """`Math<T>.round`：x − floor(x) ≥ 0.5 → ceil，否则 floor。
    NaN / ±inf：(int) 转换在 x86 上得 0x80000000（int.MinValue）——类型 100 的 diff 可为 NaN（§M46）。"""
    if not math.isfinite(x):
        return -2147483648
    return int(math.ceil(x)) if x - math.floor(x) >= 0.5 else int(math.floor(x))


def max_arr(x: Sequence[float]) -> Tuple[bool, float, int]:
    i = 0
    while i < len(x) and math.isnan(x[i]):
        i += 1
    if len(x) <= 0 or i == len(x):
        return False, NAN, 0
    v, k = x[i], i
    for j in range(len(x)):
        if not math.isnan(x[j]) and x[j] > v:
            v, k = x[j], j
    return True, v, k


def min_arr(x: Sequence[float]) -> Tuple[bool, float, int]:
    i = 0
    while i < len(x) and math.isnan(x[i]):
        i += 1
    if len(x) <= 0 or i == len(x):
        return False, NAN, 0
    v, k = x[i], i
    for j in range(len(x)):
        if not math.isnan(x[j]) and x[j] < v:
            v, k = x[j], j
    return True, v, k


def median_f(x: Sequence[float]) -> float:
    a = [float(v) for v in x]
    engine_sort(a)
    return a[len(a) // 2]


def pcinterp(x: Sequence[float], y: Sequence[float], xi: Sequence[float]) -> List[float]:
    n, m = len(x), len(xi)
    yi = [NAN] * m
    i = 0
    while i < m and xi[i] <= x[0]:
        i += 1
    for j in range(1, n):
        while i < m and xi[i] <= x[j]:
            k = j - 1
            if k == 0:
                k = 1
            if k > n - 3:
                k = n - 3
            a, b, c, d = x[k - 1], x[k], x[k + 1], x[k + 2]
            q = xi[i]
            n6 = _f((a - b) * (a - c) * (a - d))
            n7 = _f((b - a) * (b - c) * (b - d))
            n8 = _f((c - a) * (c - b) * (c - d))
            n9 = _f((d - a) * (d - b) * (d - c))
            n10 = _f((q - b) * (q - c) * (q - d))
            n11 = _f((q - a) * (q - c) * (q - d))
            n12 = _f((q - a) * (q - b) * (q - d))
            n13 = _f((q - a) * (q - b) * (q - c))
            yi[i] = _f(y[k - 1] * n10 / n6 + y[k] * n11 / n7 + y[k + 1] * n12 / n8 + y[k + 2] * n13 / n9)
            i += 1
    return yi


@dataclass
class RcqResult:
    code: int
    status: List[int]
    diff: List[float]        # RCQval[0..11]   绝对下降
    rel: List[float]         # RCQval[12..23]  相对下降
    nan_ratio: List[float]   # RCQval[24..35]
    snr: List[float]         # RCQval[36..47]
    extra: List[float]       # [88..90]
    peak: List[tuple]        # 每导联 (maxRMS 块, minRMS 块)；报告趋势图标记点
    ub5: bool = False


class Rcq:
    def __init__(self, F: Dict[int, float], stress: bool = False):
        self.stress = stress    # Stress 42e42c8f：CalcRCQParams 末尾不调 DetectSupineStand（§M44）
        g = lambda k: float(np.float32(F[k]))
        self.F = F
        self.f26 = g(115)
        self.f17 = g(63)
        self.f18 = g(62)
        self.f19 = g(61)
        self.f20 = g(69)
        self.i21 = int(F[67])
        self.i22 = int(F[68])
        self.b92 = F[70] != 0
        self.b132 = F[46] != 0
        self.b133 = F[47] != 0
        self.f30, self.f31, self.f32 = g(157), g(158), g(159)
        self.i7 = 0
        self.i2 = 0
        self.i3 = 0
        self.ub5 = False
        self.online_mode = False

    # --- 时间窗 -----------------------------------------------------------
    def _target_hr(self, hr, n: int) -> float:
        k = int(math.floor(_f(1.0 * self.onset / 10.0)))
        s = 0.0
        c = 0
        for i in range(k):
            if not math.isnan(hr[i]) and hr[i] > 0.0:
                s = _f(s + hr[i])
                c += 1
        if c == 0:
            return 0.0
        rest = _f(1.0 * s / c)
        r = float(np.float32(self.F[54]))
        if r > 1.0:
            r = _f(r / 100.0)
        return _f(rest + r * _f(self.mphr - rest))

    def _time_frame(self, hr, n: int, shift: int) -> bool:
        f51, f52 = int(self.F[51]), int(self.F[52])
        w, tol = 5, _f(5.0)
        if self.onset < 0.0:
            return False
        r_on = rnd(1.0 * self.onset / 10.0)
        self.i4 = max(0, r_on + shift)
        self.i2 = max(0, rnd(1.0 * (self.onset + float(_f(float(f51)))) / 10.0) + shift)
        if self.offset < self.onset:
            self.i3 = n
            n7 = n
        else:
            n8 = rnd(float(_f(1.0 * (self.offset + float(_f(float(f52)))) / 10.0)))
            self.i3 = n if n8 + shift >= n else n8 + shift
            r_off = rnd(1.0 * self.offset / 10.0)
            n7 = n if r_off >= n else r_off
        if self.mphr > 0.0 and self.i22 != 0:
            thr = self._target_hr(hr, n)
            if thr > 0.0:
                n11 = (r_on + shift) if self.i2 <= r_on + shift else self.i2
                n12 = n11
                found = False
                lo = n11 if w // 2 <= n11 else w // 2
                hi = (n - w // 2) if n7 >= n - w // 2 else n7
                for i in range(lo, hi):
                    if found:
                        break
                    med = median_f(hr[i - w // 2: i - w // 2 + w])
                    v = hr[i] if not (abs(_f(hr[i] - med)) > tol) else med
                    if v < thr or math.isnan(v):
                        n12 = i
                    else:
                        found = True
                if n12 == n7 - 1:
                    n12 += 1
                self.i3 = self.i3 if n12 + shift + f52 // 10 >= self.i3 else n12 + shift + f52 // 10
        return self.i3 - self.i2 >= 2

    def _valid_tf(self) -> bool:
        return self.i3 - self.i2 >= 2

    # --- 阈值与逐导联 -------------------------------------------------------
    def _rel_threshold(self, hr) -> None:
        if self.mphr > 0.0 and self.i21 > 0:
            ok, mx, _ = max_arr(hr)
            r = mx / (0.85 * self.mphr)
            v = self.f18 * r * r if not (40.0 > self.f18 * r * r) else 40.0
            n5 = _f(v)
            self.f18 = n5 if not (self.f18 < n5) else self.f18
            self.f26 = 0.8 if not (self.f26 < 0.800000011920929) else self.f26
        f62 = float(np.float32(self.F[62]))
        if self.mphr > 0.0 and 0.0 < self.f30 < 120.0 and self.f31 >= f62:
            v6 = _f(220.0 - self.mphr - self.f30)
            self.f18 = _f(self.f18 - (self.f31 - f62) * (1.0 / (1.0 + math.exp((0.0 - self.f32) * v6)) - 1.0))

    def _snr(self, l: int) -> List[float]:
        rms, noi = self.rms[l], self.noise[l]
        out = [0.0] * self.n
        for i in range(self.n):
            out[i] = _f(rms[i] / noi[i]) if noi[i] != 0.0 else (NAN if rms[i] == 0.0 or math.isnan(rms[i]) else math.copysign(math.inf, rms[i]))
            if noi[i] > self.f20:
                rms[i] = NAN
            if self.b92:
                d = rms[i] - noi[i]
                rms[i] = _f(0.01 if 0.01 > d else d)
        return out

    def _diff(self, l: int, shift: int) -> Tuple[List[float], List[int]]:
        rms = self.rms[l] + (self.beyond[l][:1] or [NAN])  # rms[n]：在线逐块值（块 n 的 HQ rms），无则 NaN（§M40）
        base = shift - self.i7 + int(math.floor(self.onset / 10.0))
        diff, idx = [], []
        for i in range(self.i2, self.i3):
            n3 = base if i <= base else i
            seg = rms[n3: self.i3 + 1]
            ok, mn, k = min_arr(seg)
            if ok:
                diff.append(_f(rms[i] - mn))
                idx.append(n3 + k)
            else:
                diff.append(0.0)
                idx.append(-1)
        return diff, idx

    def _per_lead(self, shift: int) -> None:
        for l in range(12):
            snr = self._snr(l)
            diff, idx = self._diff(l, shift)
            ok, _, k = max_arr(diff)
            if ok:
                top = self.rms[l][self.i2 + k]
                bot = _f(top - diff[k])
                self.diff[l] = _f(top - bot)
                self.rel[l] = _f(1.0 - bot / top)
                self.peak[l] = (self.i2 + k, idx[k])
            else:
                self.diff[l] = 0.0
                self.rel[l] = 0.0
                self.peak[l] = (0, 0)
            cnt = sum(1 for i in range(self.i2, self.i3) if math.isnan(self.rms[l][i]))
            self.nan[l] = _f(1.0 * cnt / (self.i3 - self.i2 + 1))
            ok2, v, _ = max_arr(snr[:self.i3])
            if not ok2:
                v = NAN
            if math.isnan(v) or self.i2 < 2:
                v = NAN
                for i in range(self.i3):
                    if not math.isnan(snr[i]):
                        v = snr[i]
                        break
            self.snr[l] = v

    def _calc(self) -> None:
        f42 = float(np.float32(self.F[42]))
        for l in range(12):
            if self._valid_tf() or self.online_mode:
                self.flag[l] = 1 if float(_f(float(rnd(self.diff[l] * 10.0)))) >= 10.0 * self.f17 else 0
                if math.isnan(self.snr[l]):
                    self.status[l] = -1
                elif self.snr[l] >= self.f19 and float(_f(float(rnd(self.rel[l] * 100.0)))) >= self.f18 and self.flag[l] == 1:
                    self.status[l] = 1
                elif self.online_mode:                       # 应用类型 100：只看 SNR
                    self.status[l] = -1 if self.snr[l] < self.f19 else 0
                elif self.snr[l] < self.f19 or self.nan[l] > f42:
                    self.status[l] = 0 if (self.b133 and l in (2, 3, 4, 5)) else -1
                else:
                    self.status[l] = 0
            else:
                self.status[l] = 0

    def _interpret(self, hr) -> None:
        F = self.F
        i112, i113, i114 = int(F[112]), int(F[113]), int(F[114])
        f111 = float(np.float32(F[111]))
        i53, i64, i65 = int(F[53]), int(F[64]), int(F[65])
        n = self.n
        self.code = -1
        self.extra = [NAN, NAN, NAN]
        s8 = int(math.floor(_f(1.0 * self.onset / 10.0)))
        s9 = int(math.floor(_f(1.0 * self.offset / 10.0)))
        flag = self.onset >= float(_f(float(i112)))
        flag2 = float(_f(float(n * 10))) - self.offset >= float(_f(float(i113)))
        pos = [self.rel[l] for l in range(12) if self.status[l] == 1]
        neg = sum(1 for l in range(12) if self.status[l] in (-1, -2))
        n10 = len(pos)
        if not self._valid_tf():
            self.code = 13
            self.extra[:2] = [float(self.i2), float(self.i3)]
            return
        if self.offset - self.onset < float(_f(float(i114))):
            self.code = 6
            self.extra[:2] = [float(self.i2), float(self.i3)]
            return
        if self.qrs[1] - self.qrs[0] + 1 > i53:
            self.code = 1
            self.extra[:2] = [_f(i53 + 1.0), float(self.qrs[1] - self.qrs[0] + 1)]
            return
        if n10 >= i64:
            self.code = 11
            arr = list(pos)
            engine_sort(arr)
            self.extra = [self.f18, float(rnd(100.0 * arr[n10 - i64])), float(n10)]
            return
        filt = list(hr) if 5 > n else running_median(np.asarray(hr, np.float32), 5).tolist()   # CMedian：长度 > n 时直接拷贝
        for j in range(n):
            if abs(_f(filt[j] - hr[j])) < 10.0:
                filt[j] = hr[j]
                if filt[j] == 0.0:
                    filt[j] = NAN
        span = filt[s8: s9 + 1]
        if s9 + 1 > n:                                    # 读 I8[n]：allocLocalMem(n) 之外（UB-5）
            self.ub5 = True
        ok1, v12, _ = max_arr(span)
        ok2, v14, _ = min_arr(filt[:s8])
        if ok1 and ok2 and not self.b134 and (v12 <= v14 * (1.0 + f111) or v12 < self.f26 * self.mphr):
            self.code = 2
            hr0 = lambda k: hr[k] if k < n else (self.beyond_hr[k - n] if k - n < len(self.beyond_hr) else 0.0)   # 在线 noisyHR，再往后 0
            self.extra = [hr0(s9), self.mphr, _f(hr0(s8) * (1.0 + f111))]
            return
        if not flag:
            self.code = 3
            self.extra[:2] = [self.onset, float(i112)]
            return
        if not flag2:
            self.code = 4
            self.extra[:2] = [_f(float(_f(float(n * 10))) - self.offset), float(i113)]
            return
        if n10 > i65:
            self.code = 12
            self.extra[:2] = [float(n10), float(i65)]
            return
        if n10 > 0 and n10 + neg > i65:
            self.code = 7
            self.extra[:2] = [float(n10 + neg), float(i65)]
            return
        if n10 == 0 and n10 + neg > i65 + 1:
            self.code = 7
            self.extra[:2] = [float(neg), _f(float(_f(float(i65))) + 1.0)]
            return
        self.code = 10
        self.extra[:2] = [self.f18, float(n10)]

    def _interpolate(self) -> None:
        n = self.n
        idx = [float(i) for i in range(n)]
        for l in range(12):
            if not (self.nan[l] < 0.5):
                continue
            xs, ys = [], []
            a = b = -1
            for k in range(n):
                if not math.isnan(self.rms[l][k]):
                    if a == -1:
                        a = k
                    b = k
                    xs.append(float(k))
                    ys.append(self.rms[l][k])
            if b - a <= 4:
                continue
            if any(ys[i] - ys[i - 1] > 1.0 or ys[i] - ys[i - 1] < -2.0 for i in range(1, len(ys))):
                continue
            yi = pcinterp(xs, ys, idx[a:b])
            ok, mn, _ = min_arr(yi)
            if mn > 0.0:
                for m in range(a, b):
                    self.rms[l][m] = yi[m - a]

    def _supine_stand(self, hr) -> None:
        i183, i184 = int(self.F[183]), int(self.F[184])
        f185 = float(np.float32(self.F[185]))
        if not (i183 > 0 and i184 > 0 and f185 > 0.0):
            return
        for l in range(12):
            p = self.peak[l][0]
            if p - self.i2 < i183:
                ext = self.beyond[l] + [NAN] * max(0, i184 - len(self.beyond[l]))
                seg = (self.rms[l] + ext)[p: p + i184]           # 越过 n 的部分读在线逐块 rms，再往后 NaN（§M40）
                ok, mn, _ = min_arr(seg)
                if ok and (self.rms[l][p] - mn) / self.rms[l][p] >= f185:
                    self.status[l] = -2
        self._interpret(hr)

    # --- 入口 ----------------------------------------------------------------
    def recalc(self, rms, noise, hr, qrs, onset: float, offset: float, mphr: float,
               beyond: Optional[Sequence[Sequence[float]]] = None,
               beyond_hr: Optional[Sequence[float]] = None) -> RcqResult:
        """`beyond[l]` / `beyond_hr`：RCQData 中下标 ≥ n 的 rms / HR（§M40）。
        RCQData 不是空缓冲：`InitiateArrays` 把 rms/noise 全置 NaN、HR 置 0；`FillDataStructure` 每块把该块 HQ rms/noise 与 noisyHR
        写到「下标 = 块号」处。RecalcRCQ 只覆盖前 n 项，所以 n 之后是**在线逐块值**（再往后 NaN / 0）。
        None 时按「无在线数据」处理（rms → NaN、HR → 0）。"""
        self.online_mode = False
        n = len(hr)
        self.beyond = [list(beyond[l]) if beyond is not None else [] for l in range(12)]
        self.beyond_hr = list(beyond_hr) if beyond_hr is not None else []
        self.n = n
        self.rms = [[float(np.float32(v)) for v in rms[l][:n]] for l in range(12)]
        self.noise = [[float(np.float32(v)) for v in noise[l][:n]] for l in range(12)]
        hr = [float(np.float32(v)) for v in hr[:n]]
        self.qrs = (int(qrs[0]), int(qrs[1]))
        self.onset = float(np.float32(onset))
        self.offset = float(np.float32(offset))
        self.mphr = float(np.float32(mphr))
        self.i7 = int(math.floor(int(self.F[41]) / 2.0))
        self.diff = [0.0] * 12
        self.rel = [0.0] * 12
        self.nan = [0.0] * 12
        self.snr = [0.0] * 12
        self.flag = [0] * 12
        self.status = [0] * 12
        self.peak = [(0, 0)] * 12
        self.code = -1
        self.extra = [NAN, NAN, NAN]
        self.b134 = False
        if not self._time_frame(hr, n, 0):
            return self._result()
        self._rel_threshold(hr)
        self._per_lead(self.i7)
        self._calc()
        self._interpret(hr)
        if self.code == 7:
            self._interpolate()
            self._per_lead(self.i7)
            self._calc()
            self._interpret(hr)
        elif self.code == 2 and self.b132:
            raise NotImplementedError("ExtendTimeFrame（F46 ≠ 0）未移植")
        if not self.stress:
            self._supine_stand(hr)
        self.extra = [float(self.i2), float(self.i3), self.f18]
        return self._result()

    def online(self, rms_buf, noise_buf, hr_buf, n: int, qrs, onset: float, offset: float, mphr: float) -> RcqResult:
        """应用类型 100（在线逐块，AnalyzeData 每块 FillDataStructure 之后；§M46）。

        `rms_buf[l]` / `noise_buf[l]` / `hr_buf`：RCQData 的在线缓冲（长 1000，InitiateArrays 置 NaN / 0），
        第 b 块（`P[251]` 从 −1 起、块首 ++）写在下标 b，调用时 n = b，故 `rms[n]` 就是本块值。
        `BuildSNRArray` 原地改写 rms[0..n)（noise > F69 → NaN；F70 ≠ 0 → 减 noise），改写跨块保留：本函数写回 `rms_buf`。
        onset/offset/mphr 来自 `SetTestInfo`；onset < 0（未设）时 GetTimeFrame 直接返回 false。"""
        self.online_mode = True
        self.n = n
        self.beyond = [list(rms_buf[l][n:n + 1]) for l in range(12)]
        self.rms = [[float(np.float32(v)) for v in rms_buf[l][:n]] for l in range(12)]
        self.noise = [[float(np.float32(v)) for v in noise_buf[l][:n]] for l in range(12)]
        hr = [float(np.float32(v)) for v in hr_buf]
        self.qrs = (int(qrs[0]), int(qrs[1]))
        self.onset = float(np.float32(onset))
        self.offset = float(np.float32(offset))
        self.mphr = float(np.float32(mphr))
        self.i7 = int(math.floor(int(self.F[41]) / 2.0))
        self.diff, self.rel, self.nan, self.snr = [0.0] * 12, [0.0] * 12, [0.0] * 12, [0.0] * 12
        self.flag, self.status, self.peak = [0] * 12, [0] * 12, [(0, 0)] * 12
        self.code = -1
        self.extra = [NAN, NAN, NAN]
        if not self._time_frame(hr, n, self.i7) or self.i2 >= self.i3:
            return self._result()
        self._per_lead(int(self.F[41]) - 1)
        self._calc()
        for l in range(12):
            rms_buf[l][:n] = self.rms[l]
        return self._result()

    def _result(self) -> RcqResult:
        return RcqResult(self.code, list(self.status), list(self.diff), list(self.rel), list(self.nan), list(self.snr),
                         list(self.extra), [tuple(p) for p in self.peak], self.ub5)
