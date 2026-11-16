"""pyhq.exact.cmedian — `CMedian<float,0>` 逐句移植（审计 §M47）

C#：`CMedian.Sort`（Hoare 快排，带 order 数组）、`CalcNextMed`（有序窗口逐点插入）、
`MedianFilter / SubtractMedian`（首窗零填充 + Sort，之后逐点替换最老槽，尾部补 0）、`initiate / CalcNext`。

之前用 `np.sort` / `np.partition` 取窗内第 h 小，非 NaN 数据下取值相同；但引擎的插入只用 `x > s` / `x < s`，
NaN 两个比较都为假，会停在被替换槽的位置而**不会排到最后**；相等值（含 ±0）的相对位置也由插入过程决定。
这里照抄引擎算法，NaN 与 ±0 的落点都和引擎一致。
"""

from __future__ import annotations

import numpy as np

from pyhq.exact._jit import njit


@njit
def _sort(arr, order, l0, r0):
    """`CMedian.Sort`：递归改为显式栈（左右子区间不相交，处理次序不影响结果）。"""
    stack = np.empty((64 + 2 * len(arr), 2), dtype=np.int64)
    sp = 0
    stack[0, 0], stack[0, 1] = l0, r0
    sp = 1
    while sp > 0:
        sp -= 1
        l, r = stack[sp, 0], stack[sp, 1]
        i, j = l, r
        piv = np.float64(arr[(l + r) // 2])
        while True:
            if np.float64(arr[i]) < piv and i < r:
                i += 1
                continue
            while piv < np.float64(arr[j]) and j > l:
                j -= 1
            if i <= j:
                t = arr[i]
                arr[i] = arr[j]
                arr[j] = t
                o = order[i]
                order[i] = order[j]
                order[j] = o
                i += 1
                j -= 1
            if i > j:
                break
        if l < j:
            stack[sp, 0], stack[sp, 1] = l, j
            sp += 1
        if i < r:
            stack[sp, 0], stack[sp, 1] = i, r
            sp += 1


@njit
def _next(M, x, L, s, so, io):
    """`CMedian.CalcNextMed(M, x, L, sArray, sOrder, IndOrder)`。"""
    num = M % L
    i = so[num]
    xd = np.float64(x)
    while i < L - 1 and xd > np.float64(s[i + 1]):
        s[i] = s[i + 1]
        so[io[i + 1]] = so[io[i + 1]] - 1
        t = io[i]
        io[i] = io[i + 1]
        io[i + 1] = t
        i += 1
    while i > 0 and xd < np.float64(s[i - 1]):
        s[i] = s[i - 1]
        so[io[i - 1]] = so[io[i - 1]] + 1
        t = io[i]
        io[i] = io[i - 1]
        io[i - 1] = t
        i -= 1
    s[i] = x
    so[io[i]] = i
    io[i] = num


@njit
def _filter(X, L, subtract):
    """`MedianFilter`（subtract=False，输出中值）/ `SubtractMedian`（True，输出 f32(X − 中值)）。调用方已保证 L ≤ len(X)。"""
    n = len(X)
    h = (L - 1) // 2
    s = np.zeros(L, dtype=np.float32)
    io = np.empty(L, dtype=np.int64)        # P[3]：IndOrder
    so = np.empty(L, dtype=np.int64)        # P[4]：sOrder
    for j in range(h):
        s[j] = np.float32(0.0)
        io[j] = j
    for k in range(h, L):
        s[k] = X[k - h]
        io[k] = k
    _sort(s, io, 0, L - 1)
    for l in range(L):
        so[io[l]] = l
    Y = np.empty(n, dtype=np.float32)
    Y[0] = np.float32(np.float64(X[0]) - np.float64(s[h])) if subtract else s[h]
    for m in range(1, n - h):
        _next(m - 1, X[m + h], L, s, so, io)
        Y[m] = np.float32(np.float64(X[m]) - np.float64(s[h])) if subtract else s[h]
    for m in range(n - h, n):
        _next(m - 1, np.float32(0.0), L, s, so, io)
        Y[m] = np.float32(np.float64(X[m]) - np.float64(s[h])) if subtract else s[h]
    return Y


@njit
def _stream(X, L, mid):
    """`initiate` 后逐点 `CalcNext`：返回 sArray[mid]。"""
    s = np.zeros(L, dtype=np.float32)
    io = np.arange(L)
    so = np.arange(L)
    Y = np.empty(len(X), dtype=np.float32)
    for m in range(len(X)):
        _next(m, X[m], L, s, so, io)
        Y[m] = s[mid]
    return Y


def median_filter(x, length: int, capacity: int | None = None) -> np.ndarray:
    """`CMedian.MedianFilter(X, LenX, Y, length)`；length > capacity 或 > LenX 时原样拷贝。"""
    x = np.ascontiguousarray(x, dtype=np.float32)
    if length > (capacity if capacity is not None else length) or length > len(x):
        return x.copy()
    return _filter(x, int(length), False)


def subtract_median(x, length: int, capacity: int | None = None) -> np.ndarray:
    """`CMedian.SubtractMedian`。"""
    x = np.ascontiguousarray(x, dtype=np.float32)
    if length > (capacity if capacity is not None else length) or length > len(x):
        return x.copy()
    return _filter(x, int(length), True)


def stream(x, length: int) -> np.ndarray:
    """`SetMedianLength(length)` + 逐点 `CalcNext`（中位下标 (length−1)//2）。"""
    x = np.ascontiguousarray(x, dtype=np.float32)
    return _stream(x, int(length), (int(length) - 1) // 2)
