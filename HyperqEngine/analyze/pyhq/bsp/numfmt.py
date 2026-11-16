"""数值文本：与原软件 `_bsp` 的写法一致，才能逐字比较。"""

from __future__ import annotations

import math
from decimal import ROUND_HALF_UP, Decimal

import numpy as np


def g7(v) -> str:
    """.NET Framework `float.ToString()`：精确值按 7 位有效数字四舍五入（.5 远离 0），
    指数 < −4 或 ≥ 7 时用科学计数（`E-05`，至少两位）。Python 的 `%.7g` 在恰好 .5 时向偶数取，不能直接用。"""
    if v is None or (isinstance(v, float) and math.isnan(v)):
        return "NaN"
    v = float(np.float32(float(v)))
    if math.isinf(v):
        return "Infinity" if v > 0 else "-Infinity"
    d = Decimal(v)
    if d == 0:
        return "0"
    e = d.adjusted()
    q = d.quantize(Decimal(1).scaleb(e - 6), rounding=ROUND_HALF_UP)
    if q.adjusted() != e:                       # 进位到下一个数量级（9.9999995 → 10）
        e = q.adjusted()
        q = d.quantize(Decimal(1).scaleb(e - 6), rounding=ROUND_HALF_UP)
    if -5 < e < 7:
        t = format(q, "f")
        return t.rstrip("0").rstrip(".") if "." in t else t
    m = format(q.scaleb(-e), "f")
    m = m.rstrip("0").rstrip(".") if "." in m else m
    return "%sE%s%02d" % (m, "-" if e < 0 else "+", abs(e))


def round2(v: float) -> float:
    """`(float)Math.Round((double)v, 2)`：MidpointRounding.ToEven（Decimal 缺省即 ROUND_HALF_EVEN）。"""
    if v is None or math.isnan(v):
        return math.nan
    q = Decimal(float(np.float32(v))).quantize(Decimal("0.01"))
    return float(np.float32(float(q)))


def tokens(values) -> list:
    """一组数值 → G7 文本列表（数组字段在 `_bsp` 里以空格分隔）。"""
    return [g7(v) for v in values]
