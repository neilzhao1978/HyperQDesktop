"""pyhq.exact.heartrate — `HeartRate.ChkCoincident / DeleteShortRR`（多导联 R 峰合并，审计 §M15）

引擎 `BspAlgorithm.DetectQRSComplexes` 对 12 导联各跑一次 PeakDetection，合并排序后经这两步得到 R 波。
"""

from __future__ import annotations

from typing import List, Sequence


def chk_coincident(peaks: Sequence[int], valid_distance: int = 50, min_num: int = 5,
                   state: dict = None) -> List[int]:
    """`HeartRate.ChkCoincident`：以簇首为基准、宽 `valid_distance`（F131）聚簇，取均值。

    簇内导联数 ≥ `min_num`（F132）保留；不足时，若与上一峰间隔 > 上一 RR − valid/2
    且导联数 ≥ max(2, min_num − 2) 也保留。`state`（last、rr）跨调用保持，对应引擎 P_0[7]/[8]。
    """
    st = state if state is not None else {"last": 0, "rr": 0}
    out: List[int] = []
    i, n = 0, len(peaks)
    while i < n:
        first = peaks[i]
        total, cnt = first, 1
        i += 1
        while i < n and peaks[i] - first <= valid_distance:
            total += peaks[i]
            cnt += 1
            i += 1
        mean = int(total / cnt)
        if cnt < min_num:
            if mean - st["last"] <= st["rr"] - valid_distance // 2:
                continue
            if cnt < max(2, min_num - 2):
                continue
        out.append(mean)
        st["rr"] = mean - st["last"]
        st["last"] = mean
    return out


def delete_short_rr(peaks: Sequence[int], min_rr: int = 199) -> List[int]:
    """`HeartRate.DeleteShortRR`：与上一保留峰间隔 ≤ `min_rr`（F91）时合并为两者中点。"""
    if not peaks:
        return []
    out = [peaks[0]]
    for p in peaks[1:]:
        if p - out[-1] > min_rr:
            out.append(p)
        else:
            out[-1] = int(0.5 * (p + out[-1]))
    return out
