"""pyhq.exact.pipeline — `BspAlgorithm.AnalyzeData` 逐块串联（S1 → S6，审计 §M24）

    GetDataForProc → UpdateHistory(1) → DetectQRSComplexes → [numQRS < 2 → 跳过]
    → AlignComplexes → BuildCorrelationMatrix → GetDataForAvg/UpdateHistory(0) → BuildLeadStructure
    → DetectQRSMarkers（DetectROIHQ）→ … → I72813 += numQRS

参数全部取运行时值（fixtures/stages/params_full_rest_case01.csv、coef_rest_case01.csv、align_params_rest_case01.csv、
s5/case01/coef.csv）。检测缓冲减 F103 = 301 点居中中值基线；段平均缓冲不减（§M26：原「S1」导出实为 GetDataForAvg 覆盖后的平均缓冲）。
"""

from __future__ import annotations

import csv
import os
from dataclasses import dataclass, field
from typing import Dict, List, Optional, Tuple

import numpy as np

from pyhq.exact import filters as FX
from pyhq.exact.align import AlignParams, AlignState, PeakAlignment, align_complexes
from pyhq.exact.classify import CorrState, ExamineComplexes, ExParams, build_correlation_matrix
from pyhq.exact.leadavg import AvgParams, BuildLeadData
from pyhq.exact.peakdet import PeakParams, ThresholdState, detect
from pyhq.exact.preprocess import PreParams, history_buffers, proc_blocks
from pyhq.exact.roi import RoiParams, get_global_roi, get_lead_roi
from pyhq.exact.st import CalcST, HeartRate, hq_values
from pyhq.exact.heartrate import chk_coincident, delete_short_rr

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))))
ST = os.path.join(ROOT, "fixtures", "stages")


def load_fields(path: str = os.path.join(ST, "params_full_rest_case01.csv")) -> Dict[int, float]:
    out = {}
    for r in list(csv.reader(open(path)))[1:]:
        try:
            out[int(r[0])] = float(r[1])
        except ValueError:
            pass
    return out


def _coef_s5(path=os.path.join(ST, "s5", "case01", "coef.csv")):
    num: Dict[str, List[float]] = {}
    den: Dict[str, List[float]] = {}
    for r in list(csv.reader(open(path)))[1:]:
        if r[1] == "num":
            num.setdefault(r[0], []).append(float(r[3]))
        elif r[1] == "den":
            den.setdefault(r[0], []).append(float(r[3]))
    return num, den


def _align_cfg(path=os.path.join(ST, "align_params_rest_case01.csv")):
    kv = {(r[0], r[1]): float(r[2]) for r in list(csv.reader(open(path)))[1:]}
    n = int(kv[("mem", "PeakAlignment[0].+80")])
    return kv, [kv[("num", str(i))] for i in range(n)], [kv[("den", str(i))] for i in range(n)]


@dataclass
class Engine:
    F: Dict[int, float]
    pre: PreParams = None
    pk: PeakParams = None
    states: List[ThresholdState] = None
    hr: Dict[str, int] = field(default_factory=lambda: {"last": 0, "rr": 0})
    ast: AlignState = None
    cst: CorrState = None
    bld: List[BuildLeadData] = None
    roi_p: RoiParams = None
    roi: Tuple[int, int] = (0, 0)          # P+79118（全局 ROI）
    roi_ok: bool = False                   # B316488
    lead_roi_ok: List[bool] = None         # P+291868
    lead_roi: List[Tuple[int, int]] = None
    roi_st_ok: bool = False                # B316489
    st_roi_ok: List[bool] = None           # P+291880
    st_roi: List[Tuple[int, int]] = None
    hr_obj: HeartRate = None
    st_obj: List[CalcST] = None
    K: object = None                       # S7 常数（逐块 HQ 用）

    @staticmethod
    def build(F: Dict[int, float], stress: bool = False) -> "Engine":
        """`stress=True`：Stress 引擎（42e42c8f）的差异——GetLeadROI 的 MeanStd 长度（§M41）。前端其余逐位等价（§91、§115）。"""
        e = Engine(F)
        fs = int(F[1])
        e.pre = PreParams(fs=fs, gain=F[4], sat_max=F[5], pl_freq=int(F[3]), pl_harm=int(F[87]), pl_win=int(F[101]),
                          base_len=0, flag145=F[145] != 0, block=fs * 10, hist=int(F[144]))
        e.pk = PeakParams(f1=int(F[1]), f91=int(F[91]), f92=int(F[92]), f5=F[5], f106=int(F[106]), f107=F[107],
                          f144=int(F[144]), f104=int(F[104]), f105=F[105])
        e.states = [ThresholdState(n=e.pk.f104, k=e.pk.f105, warmup=e.pk.f144) for _ in range(12)]
        kv, anum, aden = _align_cfg()
        leads = tuple(int(kv[("mem", f"alignLead{i}")]) for i in range(5))
        ap = AlignParams(fs=fs, pl_freq=int(F[3]), hist=int(F[144]), qrs_len=int(F[84]) + 1, thr_first=F[12],
                         thr_update=F[20], fine=F[190] != 0, aligned_thr=F[12], leads=leads, num=anum, den=aden)
        e.ast = AlignState([PeakAlignment(ap) for _ in range(5)])
        num, den = _coef_s5()
        e.roi_p = RoiParams.from_fields(F, num["QRSMarkers"], den["QRSMarkers"])
        e.roi_p.stress = stress
        xp = ExParams(fs=fs, f13=F[13], f18=F[18], f20=F[20], f80=int(F[80]), f81=F[81], f53=int(F[53]),
                      arr_len=int(F[14]), qrs_len=int(F[84]) + 1, num=num["EMG"], den=den["EMG"], roi=e.roi_p)
        e.cst = CorrState([ExamineComplexes(xp) for _ in range(12)], fs=fs, f12=F[12], f85=int(F[85]))
        avp = AvgParams(fs=fs, f13=F[13], f80=int(F[80]), f81=F[81], f7=int(F[7]), beat=int(F[14]), pre=int(F[15]),
                        pre_long=int(F[17]), base_len=int(F[82]), base_off=int(F[83]), win_a=min(int(F[21]), 59),
                        win_b=min(int(F[41]), 59), min_a=int(F[33]), min_b=int(F[44]), f85=int(F[85]),
                        hist=int(F[144]), fine=F[190] != 0)
        e.bld = [BuildLeadData(avp) for _ in range(12)]
        e.lead_roi_ok = [False] * 12
        e.lead_roi = [(0, 0)] * 12
        e.st_roi_ok = [False] * 12
        e.st_roi = [(0, 0)] * 12
        e.hr_obj = HeartRate(F)
        e.st_obj = [CalcST(F) for _ in range(12)]
        from pyhq.exact.icmi import constants_from_dump
        # Stress 的 CalcHQ 带通权（A558）随参数不同，须用 Stress 运行时导出（§M45）
        e.K = constants_from_dump(F, os.path.join(ROOT, "fixtures", "stages", "s7", "s7_const_stress_case01.csv")) if stress else constants_from_dump(F)
        return e

    def _emg(self, x):
        return FX.filtfilt(FX.EMG_NUM, FX.EMG_DEN, x)

    def run(self, data: np.ndarray, max_blocks: Optional[int] = None):
        """逐块产出 dict(block, rwaves, aligned, corr, ncorr, cls, seg_counts, segs)。"""
        B = self.pre.block
        # 两条缓冲（§M26）：检测/对齐/分类用 S1 真值 = PL(raw) − 301 点居中中值基线（F103）；
        # 段平均用 GetDataForAvg = PL(raw)（不减基线）。二者各自维护 F144 历史（UpdateHistory(1)/(0)）。
        from dataclasses import replace
        det_p = replace(self.pre, base_len=int(self.F[103]))
        avg_iter = history_buffers(proc_blocks(data, self.pre), self.pre.hist)
        for blk, ((buf, sat), (abuf, _)) in enumerate(zip(history_buffers(proc_blocks(data, det_p), self.pre.hist), avg_iter)):
            if max_blocks is not None and blk >= max_blocks:
                break
            per, cands = [], []
            for l in range(12):
                per.append(detect(buf[l], sat[l].tolist(), self.pk, self.states[l], self._emg))
                cands.append(self.states[l].cand)
            allp = sorted(p for lead in per for p in lead)
            n = len(allp)
            if n >= 2:
                merged = chk_coincident(allp, int(self.F[131]), int(self.F[132]), self.hr)
                merged = delete_short_rr(merged, int(self.F[91]))
            else:
                merged = allp
            lo, hi = self.pre.hist // 2, B + self.pre.hist // 2
            rws = [r for r in merged if lo <= r < hi]
            out = dict(block=blk, rwaves_det=list(rws))
            if len(rws) < 2:
                yield out
                continue
            aligned = align_complexes(self.ast, buf, sat, rws, blk, B)
            corr, ncorr, cls = build_correlation_matrix(self.cst, buf, sat, rws, aligned, blk, B, self.ast.first,
                                                        self.roi, cands)
            segs, counts = [], []
            for l in range(12):
                cnt = self.bld[l].build(abuf[l], sat[l], rws, ncorr, corr[l],
                                        [self.ast.corr_ring.get((self.ast.head + j) % 1000, 0.0) for j in range(len(rws))],
                                        blk)
                self.cst.seg_count[l] = cnt
                segs.append(self.bld[l].segment(blk))
                counts.append(cnt)
            self._detect_markers(segs, blk)
            # S8（§M34）：对齐首搏未建 → BeatClass 全 10；CalcHeartRate → CalcSTParameters(noisyHR) → CalcHQParameters
            if not self.ast.first:
                cls = [10] * len(rws)
            hr, noisy = self.hr_obj.calc(rws, cls)
            sts, hqs = [], []
            for l in range(12):
                sg = segs[l]
                if self.roi_ok and sg.ok_a:
                    sts.append(self.st_obj[l].calc(sg.cur, sg.avg_a, self.roi, noisy, blk, sg.cur_ok))
                else:
                    sts.append(None)
                if self.roi_ok and sg.ok_b:
                    hqs.append(hq_values(sg.avg_b, self.roi, self.F, self.K))
                else:
                    hqs.append(None)
            out.update(hr=hr, noisy_hr=noisy, st=sts, hq=hqs)
            self.ast.head = (self.ast.head + len(rws)) % 1000
            sums = [list(self.bld[l].seg[blk % 60]) for l in range(12)]    # +1620[blk%60]：未除以 cnt 的累加和（dumps5 口径）
            out.update(rwaves=rws, aligned=aligned, corr=corr, ncorr=ncorr, cls=cls, seg_counts=counts, segs=segs, seg_sums=sums,
                       roi=self.roi)
            yield out

    def _detect_markers(self, segs, blk: int) -> None:
        """`DetectQRSMarkers` 的 HQ 分支（`DetectROIHQ`，F41 窗平均）。"""
        if self.roi_ok:
            return
        cnt = 0
        for l in range(12):
            if not self.lead_roi_ok[l]:
                ok, q0, q1 = get_lead_roi(self.roi_p, segs[l].avg_b)
                self.lead_roi_ok[l] = ok
                self.lead_roi[l] = (q0, q1)
                cnt += ok
            else:
                cnt += 1
        if cnt >= 10 or (cnt > 6 and blk > 15):
            ok, q0, q1 = get_global_roi([r[0] for r in self.lead_roi], [r[1] for r in self.lead_roi], self.lead_roi_ok)
            self.roi = (q0, q1)
            self.roi_ok = ok
        if not self.roi_ok and not self.roi_st_ok:
            self._detect_roi_st(segs)

    def _detect_roi_st(self, segs) -> None:
        """`DetectROIST`（HQ 未成时的回退）：用 F21 窗平均（SegOut.avg_a，`+5500`）逐导联 GetLeadROI。
        引擎缺陷照抄：计数用的是 **HQ** 的有效标志 `P+291868`，GetGlobalROI 用的是 ST 自己的 `P+291880`。"""
        cnt = 0
        for l in range(12):
            if not self.st_roi_ok[l]:
                ok, q0, q1 = get_lead_roi(self.roi_p, segs[l].avg_a)
                self.st_roi_ok[l] = ok
                self.st_roi[l] = (q0, q1)
                cnt += self.lead_roi_ok[l]          # ← 291868（HQ 标志），非 ok
            else:
                cnt += 1
        if cnt >= 10:
            ok, q0, q1 = get_global_roi([r[0] for r in self.st_roi], [r[1] for r in self.st_roi], self.st_roi_ok)
            self.roi = (q0, q1)
            self.roi_st_ok = ok
