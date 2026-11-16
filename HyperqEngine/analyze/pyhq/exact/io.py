"""pyhq.exact.io — 输入格式：12 导联、1000 Hz、lead-major、float32 小端（µV）的 .f32 文件。"""

from __future__ import annotations

import numpy as np

LEADS = 12


def read_f32(path: str, leads: int = LEADS) -> np.ndarray:
    """读 .f32 → (leads, n) 的 float32 数组（只读视图）。"""
    data = np.frombuffer(open(path, "rb").read(), dtype=np.float32)
    return data.reshape(leads, len(data) // leads)
