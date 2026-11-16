"""pyhq.exact.preprocess — `PreProcess` 数据通路逐句移植（审计 §M17）

C#：`decompile/ilspy/current/rest-388b5346-module.cs`
`PreProcess.SetNewData / GetDataForProc / FillData / CheckSaturation / LoadConfig / InitiateParams`、
`CMedian<float,0>.CalcNext / CalcNextMed / initiate`、`PowerLine.InitiateArrays / ClearPowerlineInterference`、
`Math<float>.MeanStd`、`BspAlgorithm.UpdateHistory`。

通路（每导联）：
    raw[t]   = f32(x[t] · F4)                                   # SetNewData
    base[t−h]= 流式中值(raw, F103)（初值 0，h = (F103−1)//2）       # CMedian.CalcNext 写到延迟位
    块 k     = 环形缓冲 [kB − F1/2, (k+1)B − F1/2)，首块前段为 0      # GetDataForProc
    sat      = |raw| ≤ 0.99·F5；工频抵消（F3、F87 次谐波、窗 F101）；
               F145≠0 且 std 比 < 0.5，或 sat 占比 < 0.8 → 整导联 sat 清零；导联 2–5 sat &= sat0 & sat1
    out      = f32(raw_clean − base)
    检测缓冲 = [上块末 F144 点 | 本块]（UpdateHistory(1)）

对拍状态：已逐位（real 53 例、语料、Stress 全链回归）。
"""

from __future__ import annotations

import math
from dataclasses import dataclass
from typing import List, Tuple

import numpy as np

from pyhq import ub
from pyhq.exact._jit import njit


@dataclass
class PreParams:
    fs: int            # F1
    gain: float        # F4
    sat_max: float     # F5（门限 = f32(0.99·F5)）
    pl_freq: int       # F3
    pl_harm: int       # F87
    pl_win: int        # F101
    base_len: int      # F103
    flag145: bool      # F145 ≠ 0
    block: int         # BspAlgorithm[72884]（块长）
    hist: int          # F144（检测历史）


def streaming_median(x: np.ndarray, length: int) -> np.ndarray:
    """`CMedian.CalcNext` 逐点输出：out[t] = median(x[t−L+1 .. t])，开头不足部分按 0（`initiate` 置 0）。

    返回 sArray[(L−1)//2]（`CalcNext` 读 P_0[6]，由 SetMedianLength 设为中位下标）。
    """
    from pyhq.exact import cmedian as CM
    return CM.stream(x, length)


def powerline_tables(fs: int, freq: int, harm: int, win: int) -> List[Tuple[np.ndarray, np.ndarray]]:
    """`PowerLine.InitiateArrays`：k_i = freq·(i+1)·win // fs；w = f32(2π·k_i / win)；
    cos/sin 表 = f32(cos(double(w)·double(f32(j))))。CRT 与 libm 的 1 ulp 差转 float32 后未见影响（全链回归逐位）。"""
    out = []
    for i in range(harm):
        k = freq * (i + 1) * win // fs
        w = float(np.float32(math.pi * 2.0 * k / win))
        j = np.arange(win, dtype=np.float32).astype(np.float64)
        out.append((np.cos(w * j).astype(np.float32), np.sin(w * j).astype(np.float32)))
    return out


@njit
def _pl_kernel(a, cs, ss, win, winf):
    n = len(a)
    for i in range(0, n, win):
        m = min(win, n - i)
        for h in range(cs.shape[0]):
            num = np.float32(0.0)
            num2 = np.float32(0.0)
            for k in range(m):
                num = np.float32(np.float64(num) + np.float64(a[i + k]) * np.float64(cs[h, k]))
                num2 = np.float32(np.float64(num2) + np.float64(a[i + k]) * np.float64(ss[h, k]))
            for k in range(m):
                t = 2.0 * (np.float64(num) * np.float64(cs[h, k]) + np.float64(num2) * np.float64(ss[h, k])) / winf
                a[i + k] = np.float32(np.float64(a[i + k]) - t)


def clear_powerline(a: np.ndarray, tables, win: int) -> np.ndarray:
    """`PowerLine.ClearPowerlineInterference`（原地；逐窗、逐谐波，float32 累加）。

    UB-3（见 `pyhq.ub`）：n 不是 win 的整数倍时引擎的末窗会读写越界到缓冲之后，
    越界读值由堆残留决定，静态不可还原。这里只处理完整窗并对末窗按可用长度截断，
    同时触发 `ub.detect_clear_powerline` 告警（审计单列，不追标准答案）。
    """
    a = a.astype(np.float32).copy()
    n = len(a)
    hit = ub.detect_clear_powerline(n, win)
    if hit is not None:
        ub.warn(hit)
    cs = np.array([c for c, _ in tables], dtype=np.float32)
    ss = np.array([s for _, s in tables], dtype=np.float32)
    _pl_kernel(a, cs, ss, win, float(np.float32(win)))
    return a


def mean_std(x: np.ndarray) -> Tuple[float, float]:
    """`Math<float>.MeanStd`（double 累加，跳过 NaN）。"""
    v = x[~np.isnan(x)].astype(np.float64)
    if len(v) == 0:
        return float("nan"), float("nan")
    s = 0.0
    q = 0.0
    for t in v.tolist():
        s += t
        q += t * t
    n = len(v)
    mean = float(np.float32(1.0 * s / n))
    k = 1.0 / (n - 1) if n > 1 else math.inf          # C#：double 1.0/0 = inf
    t = q - s * s / n
    var = float(np.float32(k * t)) if not (math.isinf(k) and t == 0.0) else math.nan   # inf·0 = NaN
    return mean, (float(np.float32(math.sqrt(var))) if var > 0.0 else 0.0)            # NaN > 0 为假 → 0（n = 1 时 std = 0）


def proc_blocks(data: np.ndarray, p: PreParams):
    """把整段记录（leads × n）按引擎节奏切成处理块，逐块产出 (out[12×B], sat[12×B])。"""
    leads, n = data.shape
    raw = (data.astype(np.float32).astype(np.float64) * float(np.float32(p.gain))).astype(np.float32)
    h = (p.base_len - 1) // 2
    base = np.zeros_like(raw)
    for l in range(p.base_len and leads):          # base_len = 0：基线项按 0（第 0 块实测如此，F103 待定，§M18）
        med = streaming_median(raw[l], p.base_len)
        base[l, :n - h] = med[h:]                       # 写到 t − h
    sat_thr = float(np.float32(0.99 * float(np.float32(p.sat_max))))
    tables = powerline_tables(p.fs, p.pl_freq, p.pl_harm, p.pl_win)
    shift = p.fs // 2
    B = p.block
    k = 0
    while (k + 1) * B <= n:
        lo = k * B - shift
        idx = np.arange(lo, lo + B)
        valid = idx >= 0
        rb = np.zeros((leads, B), np.float32)
        bb = np.zeros((leads, B), np.float32)
        rb[:, valid] = raw[:, idx[valid]]
        bb[:, valid] = base[:, idx[valid]]
        sat = np.ones((leads, B), np.int8)
        out = np.zeros((leads, B), np.float32)
        for l in range(leads):
            sat[l] = (np.abs(rb[l].astype(np.float64)) <= sat_thr).astype(np.int8)
            _, sd0 = mean_std(rb[l])
            rb[l] = clear_powerline(rb[l], tables, p.pl_win)
            _, sd1 = mean_std(rb[l])
            ratio = (sd1 / sd0) if sd0 != 0.0 else (math.nan if sd1 == 0.0 or math.isnan(sd1) else math.inf)   # C# double 0/0 = NaN（比较为假）
            if (p.flag145 and ratio < 0.5) or int(sat[l].sum()) < 0.8 * B:
                sat[l] = 0
        both = sat[0] & sat[1]
        for l in (2, 3, 4, 5):
            sat[l] &= both
        out = (rb.astype(np.float64) - bb.astype(np.float64)).astype(np.float32)
        yield out, sat
        k += 1


def history_buffers(blocks, hist: int):
    """`UpdateHistory(1)`：检测缓冲 = [上一块缓冲末 hist 点 | 本块]，首块历史为 0。"""
    prev = None
    prev_sat = None
    for out, sat in blocks:
        leads, B = out.shape
        h = np.zeros((leads, hist), np.float32) if prev is None else prev[:, -hist:]
        hs = np.zeros((leads, hist), np.int8) if prev_sat is None else prev_sat[:, -hist:]
        buf = np.concatenate([h, out], axis=1)
        sbuf = np.concatenate([hs, sat], axis=1)
        yield buf, sbuf
        prev, prev_sat = buf, sbuf
