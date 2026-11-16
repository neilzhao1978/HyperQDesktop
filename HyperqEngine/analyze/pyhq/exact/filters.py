"""pyhq.exact.filters — `Filters.filtfilt` 逐句移植（审计 §M19）

C#：`Filters.filtfilt / Apply_Filter_forward / Apply_Filter_backward / beginFiltering / extensionFiltering`
（`decompile/ilspy/current/rest-388b5346-module.cs`）。

对象状态（`Filters*`）：
    X = P+0    ：输入环形窗（filtLen 个 double）
    E = P+80   ：端点延拓 / 正向收尾输出（n3 = 3·(filtLen−1) 个 double）
    Y = P+320  ：延拓段输出（n3 个 double）
所有输出先 `(float)` 舍入再存（double 槽里存的也是 float 值），照抄。
调用约定：引擎 `filtfilt(this, Den, Num, ...)` 的第 1 个系数指针是 den、第 2 个是 num，
内部再按 (Num, Den) 传给正/反向；den[0] 不参与（循环从 1 开始）。
"""

from __future__ import annotations

from array import array
from typing import List, Sequence

import numpy as np

from pyhq.exact._jit import njit


def _f(v: float) -> float:
    """double → float32 → double（`(float)` 转换）。"""
    return array("f", (v,))[0]


@njit
def _r(v):
    """`(float)` 落点（JIT 内用）：double → float32 → double。"""
    return np.float64(np.float32(v))


@njit
def _begin(X, Y, num, den, L):
    for i in range(L):
        a = 0.0
        b = num[0] * X[i]
        j = 1
        while j < min(L, i + 1):
            a += den[j] * Y[i - j]
            b += num[j] * X[i - j]
            j += 1
        Y[i] = _r(b - a)


@njit
def _extension(n3, X, E, Y, num, den, L):
    k = 0
    for i in range(L, n3):
        if k == L:
            k = 0
        X[k] = E[i]
        a = 0.0
        b = 0.0
        for j in range(1, L):
            a += den[j] * Y[i - j]
        m = 0
        for j in range(k, -1, -1):
            b += num[m] * X[j]
            m += 1
        for j in range(L - 1, k, -1):
            b += num[m] * X[j]
            m += 1
        Y[i] = _r(b - a)
        k += 1
    return k


@njit
def _conv(X, num, k, L):
    b = 0.0
    m = 0
    for j in range(k, -1, -1):
        b += num[m] * X[j]
        m += 1
    for j in range(L - 1, k, -1):
        b += num[m] * X[j]
        m += 1
    return b


@njit
def _forward(n3, X, E, Y, num, den, L, x, out, n):
    for i in range(n3):
        E[i] = 2.0 * x[0] - x[n3 - i]
    for i in range(L):
        X[i] = E[i]
    _begin(X, Y, num, den, L)
    k = _extension(n3, X, E, Y, num, den, L)
    for i in range(L):
        if k == L:
            k = 0
        X[k] = x[i]
        a = 0.0
        m = 1
        for t in range(i, 0, -1):
            a += den[m] * out[t - 1]
            m += 1
        for t in range(1, L - i):
            a += den[m] * Y[n3 - t]
            m += 1
        out[i] = _r(_conv(X, num, k, L) - a)
        k += 1
    for i in range(n3):
        Y[i] = 2.0 * x[n - 1] - x[n - 2 - i]
    for i in range(L, n):
        if k == L:
            k = 0
        X[k] = x[i]
        a = 0.0
        for t in range(1, L):
            a += den[t] * out[i - t]
        out[i] = _r(_conv(X, num, k, L) - a)
        k += 1
    for i in range(L):
        if k == L:
            k = 0
        X[k] = Y[i]
        a = 0.0
        m = 1
        for t in range(i, 0, -1):
            a += den[m] * E[t - 1]
            m += 1
        for t in range(1, L - i):
            a += den[m] * out[n - t]
            m += 1
        E[i] = _r(_conv(X, num, k, L) - a)
        k += 1
    for i in range(L, n3):
        if k == L:
            k = 0
        X[k] = Y[i]
        a = 0.0
        for t in range(1, L):
            a += den[t] * E[i - t]
        E[i] = _r(_conv(X, num, k, L) - a)
        k += 1


@njit
def _backward(n3, X, E, Y, num, den, L, buf, n):
    last = n - 1
    for i in range(n3):
        Y[i] = E[i]
    for i in range(n3):
        E[i] = Y[n3 - 1 - i]
    for i in range(L):
        X[i] = E[i]
    _begin(X, Y, num, den, L)
    k = _extension(n3, X, E, Y, num, den, L)
    for i in range(L):
        if k == L:
            k = 0
        X[k] = buf[last - i]
        a = 0.0
        m = 1
        for t in range(i, 0, -1):
            a += den[m] * buf[last - (t - 1)]
            m += 1
        for t in range(1, L - i):
            a += den[m] * Y[n3 - 1 - t]
            m += 1
        buf[last - i] = _r(_conv(X, num, k, L) - a)
        k += 1
    for i in range(L, n):
        if k == L:
            k = 0
        X[k] = buf[last - i]
        a = 0.0
        for t in range(1, L):
            a += den[t] * buf[last - (i - t)]
        buf[last - i] = _r(_conv(X, num, k, L) - a)
        k += 1


def filtfilt(num: Sequence[float], den: Sequence[float], x: Sequence[float]) -> np.ndarray:
    """`Filters.filtfilt`：num/den 为运行时 double 系数（den[0] 不用），x 为 float32 序列。"""
    L = len(num)
    n = len(x)
    xs = [float(v) for v in np.asarray(x, np.float32)]
    if n < 3 * (L - 1) * 2 or L < 2:
        return np.asarray(xs, np.float32)
    n3 = 3 * (L - 1)
    X = np.zeros(L)
    E = np.zeros(max(n3, L))
    Y = np.zeros(max(n3, L))
    nu = np.asarray(num, dtype=np.float64)
    de = np.asarray(den, dtype=np.float64)
    out = np.zeros(n)
    _forward(n3, X, E, Y, nu, de, L, np.asarray(xs, dtype=np.float64), out, n)
    _backward(n3, X, E, Y, nu, de, L, out, n)
    return out.astype(np.float32)


# QRS 前端（`PeakDetection` +96 / +216）运行时系数，W13：fixtures/stages/coef_rest_case01.csv
EMG_NUM = (0.00069934960568687754, 0.0020980488170606326, 0.0020980488170606326, 0.00069934960568687754)
EMG_DEN = (0.0, -2.6235518149958486, 2.3146825949286609, -0.68553598308731734)
