"""Rest：由 Edan XML 生成静息 `_bsp` 的计算字段（字段登记见 fields.REST_FIELDS）。

流程与原软件一致：
  1. 引擎逐块分析（pyhq.exact.pipeline），收集每块的单块平均、长平均，并按 HQHandler.AddData 计数；
  2. 分析结束后 HQHandler.CalcICMIAlg：逐导联 CalcICMI（单平均）→ HF、包络、rel/abs/noise；
  3. GetICMIDiagnosis 判码；HQHandler.Save 换算 ClassType；LeadResultHandler 取 RAZ。
"""

from __future__ import annotations

import math
from dataclasses import dataclass, field
from typing import Dict, List, Optional, Tuple

import numpy as np

from pyhq.bsp.fields import LEAD_TAGS, Generated
from pyhq.bsp.numfmt import g7, round2, tokens
from pyhq.exact.icmi import LeadResult, build_avg_signal, calc_lead, constants_from_dump, get_diag
from pyhq.exact.pipeline import Engine, load_fields
from pyhq.bsp.stress import MAX_DATA_LEN, invalid_hr_to_nan, pad_nan

NUM_LEADS = 12
HF_DATA_LEN = 500              # HQHandler.HF_DATA_LEN
LONG_AVE_LEN = 375             # BSPAppSettings.LONG_AVE_LEN
REST_ANALYSIS_COUNT = 6        # HQHandler._REST_ANALYSIS_COUNT
HQ_RAZ_THRESHOLD = 8.0         # 部署版 bsp.properties：HQ_RAZ_THRESHOLD 8
HQ_BORDERLINE = 5.0            # BSPAppSettings.HQ_Borderline 缺省
HQ_AGE_THRESHOLD = False       # bsp.properties：HQ_AGE_THRESHOLD 0（缺省，2026-12-03 起；2026-11-26 起曾为 1）：一级关注阈值随年龄调整
FIXED_AGE_CENTRE = 1.0         # HQ_AGE_THRESHOLD 0：2026-08-16 至 2026-11-25 的写法（反编译原文 `num3 = 1`）


# ---------------------------------------------------------------------------
# 1. 逐块分析
# ---------------------------------------------------------------------------

class SampleCounter:
    """HQHandler.AddData：每个分析块调用一次；GetRelROI 返回 1 后，每 6 块 `_numVals` +1。"""

    def __init__(self):
        self.last_qrs = 0
        self.count = 0
        self.num_vals = 0

    def add_block(self, roi_ready: bool) -> None:
        if self.last_qrs != 1:
            self.last_qrs = 1 if roi_ready else 0
        if self.last_qrs == 1 and self.count >= REST_ANALYSIS_COUNT:
            self.count = 0
            self.num_vals += 1
        self.count += 1


@dataclass
class RestBlocks:
    """逐块收集的结果。"""
    curs: List[List[List[float]]]                 # [导联][块] 单块平均
    cnts: List[List[int]]                         # [导联][块] 拍数
    long_ave: List[List[float]]                   # [导联] 最后一次 FillDataStructure 的长平均
    num_of_samples: int
    n_blocks: int = 0
    hr: List[float] = field(default_factory=list)          # 每块 SegmentData.GetHRVal（无段输出为 0）
    noisy_hr: List[float] = field(default_factory=list)    # 每块 GetNoisyHRVal


def hr_capacity(n_blocks: int) -> int:
    """HRHandler 的 HRTrend 容量：MAX_DATA_LEN（360 块），块数超出时像 AddData 那样翻倍。"""
    cap = MAX_DATA_LEN
    while cap < n_blocks:
        cap *= 2
    return cap


def run_blocks(eng: Engine, data, beat: int) -> RestBlocks:
    blk = RestBlocks(curs=[[] for _ in range(NUM_LEADS)], cnts=[[] for _ in range(NUM_LEADS)],
                     long_ave=[[0.0] * LONG_AVE_LEN for _ in range(NUM_LEADS)], num_of_samples=0)
    counter = SampleCounter()
    for out in eng.run(data):
        blk.n_blocks += 1
        blk.hr.append(out.get("hr", 0.0))
        blk.noisy_hr.append(out.get("noisy_hr", 0.0))
        for l in range(NUM_LEADS):
            if "segs" in out:
                seg = out["segs"][l]
                blk.curs[l].append(seg.cur)
                blk.cnts[l].append(seg.cur_count)
                blk.long_ave[l] = list(seg.long_a)       # FillDataStructure(doGetAvg) 每个有段输出的块覆盖
            else:
                blk.curs[l].append([0.0] * beat)
                blk.cnts[l].append(0)
        counter.add_block(eng.roi_ok)
    blk.num_of_samples = counter.num_vals
    return blk


# ---------------------------------------------------------------------------
# 2. CalcICMI 的输出缓冲
# ---------------------------------------------------------------------------

def icmi_buffers(r: LeadResult, env_start: int, env_len: int):
    """一个导联的 (HF 500 点, 包络 500 点, MinNoiseIndx)。

    - AvgEcg_noise.CalculateSingleAvg 先把缓冲置 NaN，有效性（尾噪声 < F193、roi/tail > F204、roi > F205）不过就返回；
    - 包络缓冲（iCMIData+12）先清 0，CalcICMIValues 只把 EstimateRAZ 的输入段写到开头；
    - ICMIDiag.GetLead：num2 = 选中段号（单平均为 0），无段通过时保持初值 −1。"""
    if not r.valid:
        hf, env = [math.nan] * HF_DATA_LEN, [math.nan] * HF_DATA_LEN
    else:
        hf = (list(r.hf) + [0.0] * HF_DATA_LEN)[:HF_DATA_LEN]
        env = [0.0] * HF_DATA_LEN
        seg = r.env[env_start:env_start + env_len]
        env[:len(seg)] = seg
    min_noise = -1 if math.isnan(r.rel_pct) else 0
    return hf, env, min_noise


# ---------------------------------------------------------------------------
# 3. 应用层换算
# ---------------------------------------------------------------------------

def new_threshold(raz_thr: float, age: int, F: Dict[int, float], age_threshold: bool = HQ_AGE_THRESHOLD) -> float:
    """HQHandler.GetNewThreshold（现为 LeadThreshold.LeadStatus）：全 float 运算。

    age_threshold（HQ_AGE_THRESHOLD）：共识标准的阶梯：F220（50 岁）以下取 F221（15），50 岁起为 HQ_RAZ_THRESHOLD，
    且不低于 HQ_RAZ_THRESHOLD（2026-12-03 前为原软件的曲线，恰好 50 岁时为 11.5）；关闭时为中心年龄 1 的曲线
    （2026-08-16 至 2026-11-25 的写法），2 岁起即为 HQ_RAZ_THRESHOLD。"""
    f = np.float32
    rt = f(raz_thr)
    if age_threshold:
        return float(max(f(F[221]), rt)) if f(age) < f(F[220]) else float(rt)
    num, num2, num3 = f(F[222]), f(F[221]), f(FIXED_AGE_CENTRE)
    e = f(math.exp(float(num * (num3 - f(age)))))
    return float(max(f(num2 - (num2 - rt) / (f(1.0) + e)), rt))


def class_type(rel: float, thr: float, borderline: float) -> int:
    """HQHandler.Save：≥ 阈值 → 1，≥ borderline → 2，否则 0（NaN 比较为假 → 0）。"""
    v = float(np.float32(rel)) if not math.isnan(rel) else math.nan
    return 1 if v >= thr else 2 if v >= borderline else 0


# ---------------------------------------------------------------------------
# 入口
# ---------------------------------------------------------------------------

def set_roi(qrs: Tuple[int, int], F: Dict[int, float]) -> Tuple[int, int]:
    """BspAlgorithm.SetROI(qrs, isRelative = false)：起点 < 0 时视为相对值，加 F15；同时改写判码用的全局 ROI。"""
    f15 = int(F[15])
    return (qrs[0] + f15, qrs[1] + f15) if qrs[0] < 0 else (qrs[0], qrs[1])


def generate_rest(data, energy_factor: float, age: int, raz_thr: float = HQ_RAZ_THRESHOLD,
                  borderline: float = HQ_BORDERLINE, edit_qrs: Optional[Tuple[int, int]] = None,
                  age_threshold: bool = HQ_AGE_THRESHOLD) -> Generated:
    """data：引擎 12 导输入（pyhq.bsp.source）；energy_factor：引擎 F4（Edan 0.1575、Schiller 1）。

    edit_qrs：医生在界面上改过的 QRS（相对值）。原软件改完后从文件重新完整分析（HyperQWin.reCalcBspFile），
    逐块流程不受影响；HQHandler.CalcICMIAlg 改用这组 QRS 调 CalcICMI，SetROI 同时改写判码 ROI，Save 写这组 QRS。"""
    F0 = load_fields()
    K = constants_from_dump(F0)
    F = dict(F0)
    F[4] = energy_factor
    eng = Engine.build(F)
    beat = int(F[14])
    blk = run_blocks(eng, data, beat)

    f15 = int(F[15])
    engine_qrs = (eng.roi[0] - f15, eng.roi[1] - f15) if eng.roi != (0, 0) else (0, 0)
    qrs = tuple(edit_qrs) if edit_qrs is not None else engine_qrs
    roi = set_roi(qrs, F) if edit_qrs is not None else eng.roi
    res = [calc_lead(build_avg_signal(blk.curs[l], blk.cnts[l], beat, min(int(F[21]), 59), min(int(F[41]), 59)), roi, F, K)
           for l in range(NUM_LEADS)] if blk.n_blocks else []

    off = int(F[208])                                         # CalcICMIValues 的段起点与长度
    env_start, env_len = roi[0] + off - 1, roi[1] - roi[0] + 1 - off * 2
    hf_all, env_all, min_noise = [], [], []
    for r in res:
        hf, env, mn = icmi_buffers(r, env_start, env_len)
        hf_all += hf
        env_all += env
        min_noise.append(str(mn))

    rels = [r.rel_pct for r in res]
    thr = new_threshold(raz_thr, age, F, age_threshold)
    gen: Generated = {
        "AnalysisTestInfo.QRSPos1": [str(qrs[0])],
        "AnalysisTestInfo.QRSPos2": [str(qrs[1])],
        "RestHQData.ECGHFData": tokens(hf_all),
        "RestHQData.EnvelopeData": tokens(env_all),
        "RestHQData.RAZData": ["0"] * (NUM_LEADS * HF_DATA_LEN),
        "RestHQData.NumOfSamples": [str(blk.num_of_samples)],
        "RestHQData.ICMIRelData": tokens(rels),
        "RestHQData.ICMIAbsData": tokens(r.abs_ for r in res),
        "RestHQData.ICMINoiseData": tokens(r.noise for r in res),
        "RestHQData.ICMIMinNoiseIndx": min_noise,
        "RestHQData.ICMIClassType": [str(class_type(v, thr, borderline)) for v in rels],
        "RestHQData.ICMIDiagCode": [str(get_diag(rels, roi, age, F))],
        # HRTrend：静息分析程序 2026-11-29 起写入，与运动相同（HRHandler）：每块一个心率，样本数从 1 起每块 +1
        "HRTrend.NumOfSamples": [str(blk.n_blocks + 1)],
        "HRTrend.ValData": tokens(pad_nan([invalid_hr_to_nan(v) for v in blk.hr], hr_capacity(blk.n_blocks))),
        "HRTrend.NoisyData": tokens(pad_nan([invalid_hr_to_nan(v) for v in blk.noisy_hr], hr_capacity(blk.n_blocks))),
        "LongAveECGData.Segment": ["0"],
        "LongAveECGData.Data": tokens(v for lead in blk.long_ave for v in lead),
        "LeadResult.Name": list(LEAD_TAGS),
        "LeadResult.RAZ": [g7(round2(v)) for v in rels],
    }
    return gen
