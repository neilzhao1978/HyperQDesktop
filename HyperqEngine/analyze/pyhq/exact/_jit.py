"""可选的 numba 加速。

装了 numba 就把热点内核 JIT 编译，没装就退回纯 Python（同一份代码）。
两种路径都必须与引擎 float32 逐位相等：内核里每个 C# `(float)` 落点都写成显式 `np.float32(...)`，
中间量显式 `np.float64`，且不开 fastmath（LLVM 不会把乘加合成 FMA）。
设置环境变量 `PYHQ_NOJIT=1` 可强制走纯 Python（对照用）。
"""

from __future__ import annotations

import os

ENABLED = False
if not os.environ.get("PYHQ_NOJIT"):
    try:
        import numba as _nb
        ENABLED = True
    except ImportError:
        import warnings
        warnings.warn("pyhq.exact：未安装 numba，走纯 Python 路径（结果逐位相同，但单例从约 3 秒变为数十分钟）；pip install numba")


def njit(fn):
    if ENABLED:
        return _nb.njit(cache=True, fastmath=False)(fn)
    return fn
