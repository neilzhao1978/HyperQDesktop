"""pyhq.exact.iir — `IIR.BuildIIRFilter` 逐句移植（审计 §M29）

C#：`IIR.BuildIIRFilter / CompSpoles / normalize / SplaneToZplane / comp_bilinear / expandpoly / expand / multin /
CalcImpulseResponse / CalcZTransform`、`CComplex.*`。复数运算逐个照抄（运算顺序决定逐位结果）。

IIR_Filter 结构：{int order, float f1, float f2, int kind}；kind 1 低通、2 带通、3 高通、4 带阻。
输出：(num[0..n−1], den[0..n−1])，den[0] = 0（引擎存 0，filtfilt 不用），n = 极点数 + 1。
`sin/cos/tan/exp` 走 libm：用三组运行时系数（EMG、QRSMarkers、对齐）逐位校验（check_iir）。
"""

from __future__ import annotations

import math
from typing import List, Tuple

import numpy as np

C = Tuple[float, float]


def c_add(x: C, y: C) -> C:
    return (x[0] + y[0], x[1] + y[1])


def c_add_d(x: C, y: float) -> C:
    return (x[0] + y, x[1])


def c_sub(x: C, y: C) -> C:
    return (x[0] - y[0], x[1] - y[1])


def c_sub_d(x: float, y: C) -> C:
    return (x - y[0], 0.0 - y[1])


def c_mul(x: C, y: C) -> C:
    return (x[0] * y[0] - x[1] * y[1], x[1] * y[0] + x[0] * y[1])


def c_mul_d(x: C, y: float) -> C:
    return (x[0] * y, x[1] * y)


def c_div(x: C, y: C) -> C:
    n = y[0] * y[0] + y[1] * y[1]
    return ((x[0] * y[0] + x[1] * y[1]) / n, (x[1] * y[0] - x[0] * y[1]) / n)


def c_neg(x: C) -> C:
    return (0.0 - x[0], 0.0 - x[1])


def c_sqr(x: C) -> C:
    return (x[0] * x[0] - x[1] * x[1], 2.0 * x[1] * x[0])


def c_sqrt(x: C) -> C:
    h = math.hypot(x[1], x[0])
    a = 0.5 * (h + x[0])
    re = math.sqrt(a) if a > 0.0 else 0.0
    b = 0.5 * (h - x[0])
    im = math.sqrt(b) if b > 0.0 else 0.0
    if x[1] < 0.0:
        im = 0.0 - im
    return (re, im)


def c_exp(x: C) -> C:
    e = math.exp(x[0])
    return (e * math.cos(x[1]), e * math.sin(x[1]))


def c_abs(x: C) -> float:
    return math.sqrt(x[0] * x[0] + x[1] * x[1])


def _poles(order: int) -> List[C]:
    out = []
    for i in range(order * 2):
        a = ((i + 0.5) * math.pi / order) if order % 2 != 1 else (i * math.pi / order)
        if math.cos(a) < 0.0:
            out.append((math.cos(a), math.sin(a)))
    return out


def _expand(pz: List[C], npz: int) -> List[C]:
    co: List[C] = [(1.0, 0.0)] + [(0.0, 0.0)] * npz
    for w in pz[:npz]:
        x = c_neg(w)
        for k in range(npz, 0, -1):
            co[k] = c_add(c_mul(x, co[k]), co[k - 1])
        co[0] = c_mul(x, co[0])
    return co


def _ztrans(co: List[C], np_: int, z: C) -> C:
    acc = (0.0, 0.0)
    y = (1.0, 0.0)
    for i in range(np_ + 1):
        acc = c_add(acc, c_mul(co[i], y))
        y = c_mul(z, y)
    return acc


def build_iir(order: int, f1: float, f2: float, kind: int) -> Tuple[List[float], List[float]]:
    a1 = float(np.float32(f1))
    a2 = float(np.float32(f2))
    sp = _poles(order)
    zeros: List[C] = []
    w1 = (2.0 * math.tan(math.pi * a1), 0.0)
    w2 = (2.0 * math.tan(math.pi * a2), 0.0)
    one = (1.0, 0.0)
    zero = (0.0, 0.0)
    n0 = len(sp)
    if kind == 1:
        sp = [c_mul(p, w1) for p in sp]
        nz = 0
    elif kind == 3:
        sp = [c_div(w1, p) for p in sp]
        zeros = [zero] * n0
        nz = n0
    elif kind == 2:
        x2 = c_sqrt(c_mul(w1, w2))
        x3 = c_sub(w2, w1)
        new = [None] * (2 * n0)
        for j in range(n0):
            c9 = c_mul_d(c_mul(sp[j], x3), 0.5)
            c10 = c_div(x2, c9)
            y5 = c_mul(c10, c10)
            c10 = c_sqrt(c_sub(one, y5))
            new[j] = c_mul(c9, c_add(one, c10))
            new[n0 + j] = c_mul(c9, c_sub(one, c10))
        sp = new
        zeros = [zero] * n0
        nz = n0
    elif kind == 4:
        x2 = c_sqrt(c_mul(w1, w2))
        x3 = c_sub(w2, w1)
        new = [None] * (2 * n0)
        zeros = [None] * (2 * n0)
        for i in range(n0):
            c4 = c_mul_d(c_div(x3, sp[i]), 0.5)
            y = c_sqr(c_div(x2, c4))
            y2 = c_sqrt(c_sub(one, y))
            new[i] = c_mul(c4, c_add(one, y2))
            new[n0 + i] = c_mul(c4, c_sub(one, y2))
            zeros[i] = (0.0, x2[0])
            zeros[n0 + i] = (0.0, 0.0 - x2[0])
        sp = new
        nz = 2 * n0
    else:
        raise ValueError(kind)
    npl = len(sp)
    # SplaneToZplane：零点默认 −1，再用 comp_bilinear 映射极点与（已设的）零点
    zz: List[C] = [(-1.0, 0.0)] * npl
    pp = [c_div(c_add_d(s, 2.0), c_sub_d(2.0, s)) for s in sp]
    for i in range(nz):
        zz[i] = c_div(c_add_d(zeros[i], 2.0), c_sub_d(2.0, zeros[i]))
    top = _expand(zz, npl)
    bot = _expand(pp, npl)
    dc = c_div(_ztrans(top, npl, (1.0, 0.0)), _ztrans(bot, npl, (1.0, 0.0)))
    mid = c_div(_ztrans(top, npl, c_exp((0.0, math.pi * (a1 + a2)))), _ztrans(bot, npl, c_exp((0.0, math.pi * (a1 + a2)))))
    hf = c_div(_ztrans(top, npl, (-1.0, 0.0)), _ztrans(bot, npl, (-1.0, 0.0)))
    topc = [top[i][0] / bot[npl][0] for i in range(npl + 1)]
    botc = [0.0 - bot[i][0] / bot[npl][0] for i in range(npl + 1)]
    g = 1.0                      # 增益归一化点按 kind 选（IL：ldloc.2 = Filter+12）
    if kind == 1:
        g = c_abs(dc)
    if kind == 3:
        g = c_abs(hf)
    if kind == 2:
        g = c_abs(mid)
    if kind == 4:
        g = c_abs(dc)
    num = [topc[npl - i] / g for i in range(npl + 1)]
    den = [0.0 - botc[npl - i] for i in range(npl + 1)]
    den[0] = 0.0
    return num, den
