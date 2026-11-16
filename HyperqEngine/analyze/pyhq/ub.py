"""pyhq.ub — 引擎未定义行为（UB）三处的检测与传播性分类

背景
----
引擎有三处读「未初始化 / 越界」内存。它们读到的值由**宿主与调用序列**决定（栈/堆残留），
静态信息无法还原成一个确定值，因此策略是 **已识别 + 加检测 + 审计单列**，而不是去追一个
并不存在的「标准答案」。但它们的**传播路径是真实的**：读到的值会参与后续计算并可能改变
决策输出。所以这里把「是否触发」和「是否可达决策」分开登记。

站点
----
UB-1  `QRSMarkers.GetGlobalROI`        左端扫描在 j = num−1 时读 obj[num]（栈上未初始化）
      → 见 `pyhq.exact.roi.get_global_roi`
UB-2  `RCQ.BuildDiffArray`             最小值区间含 end；end == len(rms) 时读 rms[end]
      → 见 `pyhq.rcq.build_diff_array`
UB-3  `PowerLine.ClearPowerlineInterference`
      段长非窗长整数倍时，末窗读写越过缓冲末尾
      → 见 `pyhq.exact.preprocess.clear_powerline`
UB-7  `CalcHQ.CalcHQValues`            尾部噪声窗读 hf[i + F88 + roi1]（i < F86），hf 只分配 F14 点（AllocMem）；
      roi1 + F88 + F86 > F14 时越界（§M50/§M51）→ 见 `hq_tail`

用法
----
    from pyhq import ub
    hit = ub.detect_build_diff_array(len(rms), start, end)
    if hit: ub.warn(hit)

或直接跑自检：`cd tools && python -m pyhq.exact.check_ub`
"""

from __future__ import annotations

import os
import sys
from dataclasses import dataclass
from typing import Optional, Sequence


# ------------------------------------------------------------------ 站点登记

@dataclass(frozen=True)
class Site:
    sid: str
    engine: str
    trigger: str
    propagates: bool          # UB 读到的值是否可达决策输出
    targets: str              # 可达的输出
    verdict: str


SITES = {
    "UB-1": Site(
        sid="UB-1",
        engine="QRSMarkers.GetGlobalROI",
        trigger="左端排序数组内不存在间隔 ≤ 15 的相邻对（扫描走到 j = num−1）",
        propagates=True,
        targets="全局 ROI (q0, q1) → 后续 RAZ / ICMI / 结论码",
        verdict="已识别、加检测、标准答案未定义",
    ),
    "UB-2": Site(
        sid="UB-2",
        engine="RCQ.BuildDiffArray",
        trigger="end == len(rms)（最小值区间 [lo, end] 含 end 端）",
        propagates=True,
        targets="diff → abs_drop / rel_drop → 逐导联状态 → 结论码",
        verdict="已识别、加检测、标准答案未定义",
    ),
    "UB-3": Site(
        sid="UB-3",
        engine="PowerLine.ClearPowerlineInterference",
        trigger="段长 n 非窗长 win 的整数倍（末窗越界读写）",
        propagates=True,
        targets="预处理输出缓冲（含缓冲外内存）→ 全部下游",
        verdict="已识别、加检测、标准答案未定义",
    ),
    "UB-6": Site(
        sid="UB-6",
        engine="QRSMarkers.GetLeadROI（Stress）",
        trigger="MeanStd 长度写成 I64-(num10-num8)；2·num8 > num10 时读越过 I67",
        propagates=True,
        targets="每导联 q0/q1 → 全局 QRSPos → RCQ rel/abs → 报告表格",
        verdict="已识别；默认 safe 截到缓冲末尾，结果确定；产品原版依赖相邻堆内容（case07 253/262）",
    ),
    "UB-7": Site(
        sid="UB-7",
        engine="CalcHQ.CalcHQValues",
        trigger="roi1 + F88 + F86 > F14（尾部噪声窗越过 hf 缓冲末尾）",
        propagates=True,
        targets="HQ 尾部噪声 [501] → GetLead 有效性 / RCQ noise → 结论码",
        verdict="已识别、加检测；§151 实测越界前 12 个 float 稳定为 0（roi1 ≤ 362 时确定），其后不稳定",
    ),
}


# ------------------------------------------------------------------ 事件与告警

class UbHit(Exception):
    """一次 UB 触发。作为异常抛出时用于硬停（UB-1）。"""

    def __init__(self, sid: str, detail: str):
        self.sid = sid
        self.detail = detail
        super().__init__("[%s] %s: %s" % (sid, SITES[sid].engine, detail))


_WARNED = set()


def warn(hit: UbHit) -> None:
    """软告警：同一站点只报一次（避免逐导联/逐拍刷屏）。`PYHQ_UB_SILENT=1` 静音。"""
    if hit.sid in _WARNED:
        return
    _WARNED.add(hit.sid)
    if os.environ.get("PYHQ_UB_SILENT") == "1":
        return
    sys.stderr.write("!! UB 触发 %s（%s）\n" % (hit.sid, SITES[hit.sid].engine))
    sys.stderr.write("   条件：%s\n" % SITES[hit.sid].trigger)
    sys.stderr.write("   实际：%s\n" % hit.detail)
    sys.stderr.write("   传播：%s  【%s】\n" % (SITES[hit.sid].targets, SITES[hit.sid].verdict))


# ------------------------------------------------------------------ 检测器

def detect_global_roi(left: Sequence[int], right: Sequence[int],
                      valid: Sequence[bool]) -> Optional[UbHit]:
    """UB-1：左端扫描是否会走到 j = num−1（从而读 obj[num]）。"""
    L = sorted(l for l, v in zip(left, valid) if v)
    n = len(L)
    if n == 0:
        return None
    j = 0
    while j < n - 1:
        if L[j + 1] - L[j] > 15:
            j += 1
        else:
            return None
    return UbHit("UB-1", "有效导联 n=%d，任意相邻左端间隔均 > 15；扫描在 j=%d 读 obj[%d]"
                         % (n, n - 1, n))


def detect_build_diff_array(rms_len: int, start: int, end: int) -> Optional[UbHit]:
    """UB-2：最小值区间右端 end 是否落在数组之外。"""
    if end < rms_len:
        return None
    return UbHit("UB-2", "rms 长度=%d，区间 [.., %d] 读 rms[%d]（越界 %d 个）"
                         % (rms_len, end, end, end - rms_len + 1))


def detect_clear_powerline(n: int, win: int) -> Optional[UbHit]:
    """UB-3：段长是否为窗长整数倍。"""
    if win <= 0:
        return None
    if n % win == 0:
        return None
    return UbHit("UB-3", "段长 n=%d 非窗长 win=%d 整数倍（余 %d），末窗读写越过缓冲末尾"
                         % (n, win, n % win))


def hq_tail(hf: Sequence[float], r1: int, n86: int, n88: int) -> list:
    """UB-7：`CalcHQValues` 尾部噪声窗 hf[n88 + r1 .. n88 + r1 + n86)。越界部分按 `UB7_MODE`：
    heap（默认：§151 实测 hf[500..511] 两次运行都是 0，512 起不稳定 → 前 12 个按 0、其后按 NaN）/
    nan / zero / dump（`UB7_TAIL` 文件：hf 缓冲之后的 float 序列，逗号分隔）/ raise。"""
    lo, n = n88 + r1, len(hf)
    if lo + n86 <= n:
        return list(hf[lo:lo + n86])
    k = lo + n86 - n
    warn(UbHit("UB-7", "roi1=%d，尾窗 [%d, %d) 越过 hf[%d] 末尾 %d 点" % (r1, lo, lo + n86, n, k)))
    mode = os.environ.get("UB7_MODE", "heap")
    if mode == "raise":
        raise UbHit("UB-7", "roi1=%d" % r1)
    if mode == "dump":
        ext = [float(x) for x in open(os.environ["UB7_TAIL"]).read().split(",")]
    elif mode == "heap":
        ext = [0.0] * 12 + [float("nan")] * (lo + n86)
    else:
        ext = [float("nan") if mode == "nan" else 0.0] * (lo + n86)
    full = list(hf) + ext
    return full[lo:lo + n86]


def classify(sid: str) -> Site:
    return SITES[sid]
