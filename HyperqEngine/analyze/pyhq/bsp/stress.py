"""Stress：由 Edan XML 生成运动 `_bsp` 的计算字段（字段登记见 fields.STRESS_FIELDS）。

流程与原软件一致（decompile/ilspy/deployed-202601019/stress/HyperQAnalysis/HyperQAnalysis/）：
  1. 引擎逐块分析；每块 HQHandler.AddData 写 HQ 图、HRHandler.AddData 写心率，GetEngineQRSPosition 取 ROI；
  2. 分析结束 HQHandler.RecalculateData：RecalcDataNoiseRedAlg 逐导联重算逐块 rms/noise，再 RecalcRCQ；
  3. LeadResultHandler 与 ExerciseEcgHandler 生成报告字段；Save 按固定容量写出。
"""

from __future__ import annotations

import math
from dataclasses import dataclass, field
from typing import Dict, List, Optional, Tuple

from pyhq.bsp.fields import LEAD_TAGS, Generated
from pyhq.bsp.numfmt import tokens
from pyhq.exact import run as R
from pyhq.exact.exercise import exercise_ecg
from pyhq.exact.icmi import constants_from_dump
from pyhq.exact.icmi_stress import calculate
from pyhq.exact.leadresult import from_trends
from pyhq.exact.pipeline import Engine, load_fields

NUM_LEADS = 12
HQ_BUF_LEN = 500               # 引擎 HyperQ 结构里 HQ 图的长度
LONG_AVE_LEN = 375
MAX_DATA_LEN = 360             # BaseDataHandler.MAX_DATA_LEN：HQTrend / HRTrend 的容量（块数）
MAP_DATA_SIZE = 22500          # HQHandler.MAP_DATA_SIZE
BLOCKS_PER_OBJECT = 30         # AveECGHandler.NUM_BLOCKS_BY_SINGLE_OBJECT
NAN = math.nan

# StressTestHistory 的属性 → 引擎参数号（BSPAppSettings.SetPropertyToEngine，§M71/§M81）
HISTORY_TO_PARAM = {"OnSet": 51, "OffSet": 52, "MaxQRS": 53, "RelReduction": 62, "AbsReduction": 63,
                    "MinPosLeads": 64, "MinValidLeads": 66, "PowerLineFilter": 3}


def stress_params(history: Dict[str, str], energy_factor: float) -> Dict[int, float]:
    """引擎参数快照 + F4（DAQDevice.EnergyFactor）+ 该例生效的 StressTestHistory；F67（HQ_AdjLowHRAlg）硬编码 1。"""
    F = load_fields(R.STRESS_PARAMS)
    F[4] = energy_factor
    for prop, idx in HISTORY_TO_PARAM.items():
        if history.get(prop) not in (None, ""):
            F[idx] = float(history[prop])
    F[67] = 1.0
    return F


def invalid_hr_to_nan(v: float) -> float:
    """ES_INVALID_HR = 0 → NaN（HRHandler.AddData、leadresult 同此约定）。"""
    return NAN if v == 0 else v


# ---------------------------------------------------------------------------
# 1. 逐块：HQ 图
# ---------------------------------------------------------------------------

class MapDataWriter:
    """HQHandler.AddData 的 MapData 部分。

    - 每块宽度 dur = GetQRSDuration = QRSPos2 − QRSPos1（Stress 版不加 1），ROI 建成后的下一块才确定；
    - 第 k 块（_numVals − 1 = k）的 GetRMSMap 写到行 k − SegmentShift，仅当该行 > 0；
    - 同时把当前行 k 置 NaN；数组初值 NaN（ReinitializeSpace）。"""

    def __init__(self, segment_shift: int):
        self.shift = segment_shift
        self.dur = 1
        self.maps = [[NAN] * MAP_DATA_SIZE for _ in range(NUM_LEADS)]

    def add_block(self, k: int, hq_buf: List[List[float]], qrs_ready: bool, qrs: Tuple[int, int]) -> None:
        if self.dur == 1 and qrs_ready:                          # GetMapSamplesToRead
            self.dur = max(1, qrs[1] - qrs[0])
        if self.dur <= 1:
            return
        row = k - self.shift
        for l in range(NUM_LEADS):
            m = self.maps[l]
            for i in range(self.dur):
                if row > 0:
                    m[row * self.dur + i] = hq_buf[l][i]
                m[k * self.dur + i] = NAN


def update_hq_buffers(hq_buf: List[List[float]], hq_out) -> None:
    """引擎 HyperQ 缓冲（BspAlgorithm.CalcHQParameters）：本块算了就覆盖开头的 ROI 段，
    ROI 未建成或该导联段无效时 500 点全部置 NaN。没有 S8 输出的块（R 峰不足）缓冲保持不变。"""
    for l, h in enumerate(hq_out or []):
        if h and h[0]:
            hq_buf[l] = list(h[0]) + hq_buf[l][len(h[0]):]
        else:
            hq_buf[l] = [NAN] * HQ_BUF_LEN


# ---------------------------------------------------------------------------
# 1. 逐块：汇总
# ---------------------------------------------------------------------------

@dataclass
class StressBlocks:
    curs: List[List[List[float]]] = field(default_factory=lambda: [[] for _ in range(NUM_LEADS)])
    cnts: List[List[int]] = field(default_factory=lambda: [[] for _ in range(NUM_LEADS)])
    hr: List[float] = field(default_factory=list)            # 引擎 GetHRVal（0 = 无效）
    noisy_hr: List[float] = field(default_factory=list)      # 引擎 GetNoisyHRVal
    long_ave: List[List[float]] = field(default_factory=lambda: [[0.0] * LONG_AVE_LEN for _ in range(NUM_LEADS)])
    maps: Optional[List[List[float]]] = None
    qrs: Tuple[int, int] = (0, 0)                            # GetRelROI
    n_blocks: int = 0


def run_blocks(eng: Engine, data, F: Dict[int, float]) -> StressBlocks:
    beat = int(F[14])
    f15 = int(F[15])
    blk = StressBlocks()
    maps = MapDataWriter(segment_shift=int(math.floor(F[41] / 2.0)))   # _segmentShift = floor(ES_AVERAGE_HQ / 2)
    hq_buf = [[0.0] * HQ_BUF_LEN for _ in range(NUM_LEADS)]
    qrs_ready = False
    for k, out in enumerate(eng.run(data)):
        for l in range(NUM_LEADS):
            if "segs" in out:
                seg = out["segs"][l]
                blk.curs[l].append(seg.cur)
                blk.cnts[l].append(seg.cur_count)
                blk.long_ave[l] = list(seg.long_a)
            else:
                blk.curs[l].append([0.0] * beat)
                blk.cnts[l].append(0)
        blk.hr.append(out.get("hr", 0.0))
        blk.noisy_hr.append(out.get("noisy_hr", 0.0))
        update_hq_buffers(hq_buf, out.get("hq"))
        maps.add_block(k, hq_buf, qrs_ready, blk.qrs)
        if not qrs_ready and eng.roi_ok:                     # GetEngineQRSPosition（块末），返回 1 后不再更新
            qrs_ready = True
            blk.qrs = (eng.roi[0] - f15, eng.roi[1] - f15)
        blk.n_blocks = k + 1
    blk.maps = maps.maps
    return blk


# ---------------------------------------------------------------------------
# 2. 分析结束：降噪重算
# ---------------------------------------------------------------------------

def noise_red_trends(blk: StressBlocks, F: Dict[int, float], K) -> Tuple[List[List[float]], List[List[float]]]:
    """HQHandler.RecalcDataNoiseRedAlg：全部 SingleAveECGData（30 块一组，末组补全 0 / 0 拍）逐导联 NoiseControledHQ。
    返回 rms[导联][i]、noise[导联][i]，i < _numVals（= 块数 + 1，末项为补齐块，通常 NaN）。"""
    n_blocks = blk.n_blocks
    n_vals = n_blocks + 1
    beat = int(F[14])
    f15 = int(F[15])
    padded = -(-n_blocks // BLOCKS_PER_OBJECT) * BLOCKS_PER_OBJECT
    roi = (blk.qrs[0] + f15, blk.qrs[1] + f15) if blk.qrs[0] < 0 else blk.qrs    # SetROI(qrs, false)
    rms, noise = [], []
    for l in range(NUM_LEADS):
        curs = list(blk.curs[l]) + [[0.0] * beat] * (padded - n_blocks)
        cnts = list(blk.cnts[l]) + [0] * (padded - n_blocks)
        segs = calculate(curs, cnts, roi, F, K)
        rms.append(([s["rms"] for s in segs] + [NAN] * n_vals)[:n_vals])
        noise.append(([s["noise"] for s in segs] + [NAN] * n_vals)[:n_vals])
    return rms, noise


def interleave(per_lead: List[List[float]], capacity_rows: int) -> List[float]:
    """HQHandler.Save：按 [行 × 12 + 导联] 写前 _numVals 行，容量其余保持 0。"""
    out = [0.0] * (NUM_LEADS * capacity_rows)
    for l, values in enumerate(per_lead):
        for i, v in enumerate(values):
            out[i * NUM_LEADS + l] = v
    return out


def pad_nan(values: List[float], length: int) -> List[float]:
    return (list(values) + [NAN] * length)[:length]


# ---------------------------------------------------------------------------
# 入口
# ---------------------------------------------------------------------------

def generate_stress(data, energy_factor: float, age: int, start_stress: float, start_recovery: float,
                    history: Dict[str, str], edit_qrs: Optional[Tuple[int, int]] = None,
                    rcq_out: Optional[dict] = None) -> Generated:
    """data：引擎 12 导输入（pyhq.bsp.source；Stress 读文件从头开始，StartTimeInFile = 0）。

    edit_qrs：医生在界面上改过的 QRS。原软件改完后从文件重新完整分析，HQHandler.RecalculateData 里
    **先**用 AnalysisTestInfo.QRSPos（此时仍是引擎在线写入的值）做降噪重算，**再**把 _qrsPos 换成改后的值做 RecalcRCQ，
    并写回 QRSPos。所以 HQTrend 与 MapData 不受影响，只有 RCQ / LeadResult 与 QRSPos 变化（原文如此）。"""
    F = stress_params(history, energy_factor)
    K = constants_from_dump(F, R.STRESS_CONST)
    blk = run_blocks(Engine.build(F, stress=True), data, F)

    rms, noise = noise_red_trends(blk, F, K)                      # 降噪用引擎 QRS
    qrs = tuple(edit_qrs) if edit_qrs is not None else blk.qrs    # RCQ 与保存用改后的 QRS
    noisy = [invalid_hr_to_nan(v) for v in blk.noisy_hr]
    lr = from_trends(rms, noise, noisy + [NAN], qrs, age, start_stress, start_recovery, F)
    if rcq_out is not None:                                       # 报告结论（HQSummary）要用 RCQ 结论码与导联状态
        rcq_out.update(code=lr["code"], status=lr["status"])
    ex = exercise_ecg(blk.curs[5], blk.cnts[5], blk.hr, start_stress, start_recovery)
    n_vals = blk.n_blocks + 1

    gen: Generated = {
        "AnalysisTestInfo.QRSPos1": [str(qrs[0])],
        "AnalysisTestInfo.QRSPos2": [str(qrs[1])],
        "HQTrend.ValData": tokens(interleave(rms, MAX_DATA_LEN)),
        "HQTrend.NoiseLevelData": tokens(interleave(noise, MAX_DATA_LEN)),
        "HQTrend.NumOfSamples": [str(n_vals)],
    }
    for l, tag in enumerate(LEAD_TAGS):
        gen["HQTrend.MapData" + tag] = tokens(blk.maps[l])
    gen.update({
        "HQTrend.MapDataNumSamples": [str(blk.n_blocks)],
        "HRTrend.NumOfSamples": [str(n_vals)],
        "HRTrend.ValData": tokens(pad_nan([invalid_hr_to_nan(v) for v in blk.hr], MAX_DATA_LEN)),
        "HRTrend.NoisyData": tokens(pad_nan(noisy, MAX_DATA_LEN)),
        "LongAveECGData.Segment": ["0"],
        "LongAveECGData.Data": tokens(v for lead in blk.long_ave for v in lead),
        "LeadResult.Name": list(LEAD_TAGS),
        "LeadResult.SignalQuality": tokens(lr["sq"]),
        "LeadResult.AbsDecrease": tokens(lr["abs"]),
        "LeadResult.RelDecrease": tokens(lr["rel"]),
        "ExerciseEcg.preExerciseEcg": tokens(ex["pre"]),
        "ExerciseEcg.intraExerciseEcg": tokens(ex["intra"]),
        "ExerciseEcg.postExerciseEcg": tokens(ex["post"]),
    })
    return gen
