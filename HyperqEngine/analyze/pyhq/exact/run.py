"""pyhq.exact.run — 端到端运行器：原始 .f32 → 全局 ROI、逐导联 rel/abs/noise、结论码（JSON 输出）。

用法（仓库根目录，PYTHONPATH=tools）：
    python -m pyhq <file.f32> [...] [--engine rest|stress] [--ages 40,60] [--input f32|edan-xml|edan-f32] [--out result.json]
输出字段与金标同名（roi / relPct / abs / noise / runs[].code）。
Rest 结论码随年龄变化（ICMIDiag 年龄修正），每个年龄一条；Stress 无年龄修正，只有一条。
"""

from __future__ import annotations

import argparse
import json
import math
import os
import sys
import traceback

from pyhq.exact.icmi import build_avg_signal, calc_lead, constants_from_dump, get_diag
from pyhq.exact.exercise import exercise_ecg
from pyhq.exact.icmi_stress import LeadSelector, calculate, get_diag_stress
from pyhq.exact.io import read_f32
from pyhq.exact.leadresult import lead_results
from pyhq.exact.pipeline import ROOT, Engine, load_fields

STRESS_PARAMS = os.path.join(ROOT, "fixtures", "stress", "params_full_stress.csv")
STRESS_CONST = os.path.join(ROOT, "fixtures", "stages", "s7", "s7_const_stress_case01.csv")


def _nan2none(v):
    return None if (v is None or math.isnan(v)) else float(v)


def _segments(eng: Engine, data, beat: int, extra: dict = None, detail: dict = None):
    """逐块收集每导联的段平均（cur）与拍数；无段输出的块按全 0 / 0 拍补位。
    extra 非 None 时另收集产品托管层用的逐块 HR、noisyHR 与 QRSPos（首次 ROI 已建时的 GetRelROI，§M67）。
    detail 非 None 时收集 UI 渲染用的逐块 HQ 包络 / RMS / ST / 平均搏动；只读，不改变任何计算。"""
    curs = [[] for _ in range(12)]
    cnts = [[] for _ in range(12)]
    blocks = 0
    for out in eng.run(data):
        blocks += 1
        if extra is not None:
            extra.setdefault("noisy_hr", []).append(out.get("noisy_hr", 0.0))
            extra.setdefault("hr", []).append(out.get("hr", 0.0))
            if "qrs" not in extra and eng.roi_ok:
                extra["qrs"] = (eng.roi[0] - int(eng.F[15]), eng.roi[1] - int(eng.F[15]))
        for l in range(12):
            if "segs" in out:
                curs[l].append(out["segs"][l].cur)
                cnts[l].append(out["segs"][l].cur_count)
            else:
                curs[l].append([0.0] * beat)
                cnts[l].append(0)
        if detail is not None:
            hq_list = out.get("hq") or [None] * 12
            st_list = out.get("st") or [None] * 12
            hq_rms, hq_map, hq_ok, st_row = [], [], [], []
            for l in range(12):
                hq = hq_list[l] if l < len(hq_list) else None
                if hq and hq[0]:
                    hq_map.append(list(hq[0]))
                    hq_rms.append(float(hq[1]))
                    hq_ok.append(True)
                else:
                    hq_map.append(None)
                    hq_rms.append(None)
                    hq_ok.append(False)
                st = st_list[l] if l < len(st_list) else None
                if st is None:
                    st_row.append(None)
                else:
                    st_row.append(dict(level=float(st.level), rel=float(st.rel), slope=float(st.slope),
                                       std=float(st.std), twave=int(st.twave)))
            detail.setdefault("hr", []).append(None if "hr" not in out else float(out["hr"]))
            detail.setdefault("noisy_hr", []).append(None if "noisy_hr" not in out else float(out["noisy_hr"]))
            detail.setdefault("hq_rms", []).append(hq_rms)
            detail.setdefault("hq_map", []).append(hq_map)
            detail.setdefault("hq_ok", []).append(hq_ok)
            detail.setdefault("st", []).append(st_row)
            if "segs" in out:
                detail.setdefault("avg_a", []).append([list(s.avg_a) for s in out["segs"]])
                detail.setdefault("avg_b", []).append([list(s.avg_b) for s in out["segs"]])
                detail.setdefault("cur", []).append([list(s.cur) for s in out["segs"]])
                detail.setdefault("cur_ok", []).append([bool(s.cur_ok) for s in out["segs"]])
            else:
                detail.setdefault("avg_a", []).append(None)
                detail.setdefault("avg_b", []).append(None)
                detail.setdefault("cur", []).append(None)
                detail.setdefault("cur_ok", []).append(None)
    if detail is not None:
        detail["blocks"] = blocks
        detail["roi"] = list(eng.roi)
        detail["roi_ok"] = bool(eng.roi_ok)
        detail["beat"] = beat
    return blocks, curs, cnts


def load_input(path: str, kind: str, F, stress: bool = False, props: str = None):
    """输入约定（§M62）：
    f32       引擎直调口径（µV、F4 = 1），仅用于对拍 engine-oracle harness 出的引擎金标；
    edan-xml  产品口径：按 HyperQ Analyzer 读 Edan XML（8 导数字值、派生肢导现算；F4 = 0.1575，§M62/§M67；
              Stress 另按产品 bsp.properties 改写 F51–F67，§M71；缺省为 202601019 部署版取值，props 给路径时按该文件，§M74）；
    edan-f32  产品口径：parse_hl7 导出的 .f32 还原为数字值后同 edan-xml。
    真实病例要与产品（CLI / GUI 报告）比对时，必须用 edan-*。"""
    if kind == "f32":
        return read_f32(path), F
    from pyhq.exact import edan
    F = dict(F)
    F[4] = edan.ENERGY_FACTOR
    if stress:
        F.update(edan.stress_settings(props) if props else edan.STRESS_SETTINGS)
    data = edan.transform(edan.read_xml(path), stress) if kind == "edan-xml" else edan.from_f32(read_f32(path), stress)
    return data, F


def run_file(path: str, ages, F, K, data=None, detail: dict = None) -> dict:
    """Rest 引擎（388b5346）。detail 非 None 时附带逐块渲染数据（UI 报告）。"""
    eng = Engine.build(F)
    beat = int(F[14])
    blocks, curs, cnts = _segments(eng, read_f32(path) if data is None else data, beat, detail=detail)
    res = [calc_lead(build_avg_signal(curs[l], cnts[l], beat, min(int(F[21]), 59), min(int(F[41]), 59)), eng.roi, F, K)
           for l in range(12)] if blocks else []
    out = dict(
        blocks=blocks, roi=list(eng.roi),
        relPct=[_nan2none(r.rel_pct) for r in res], abs=[_nan2none(r.abs_) for r in res],
        noise=[_nan2none(r.noise) for r in res],
        runs=[dict(age=a, code=get_diag([r.rel_pct for r in res], eng.roi, a, F)) for a in ages])
    if detail is not None:
        out["detail"] = detail
    return out


def run_file_stress(path: str, F, K, data=None, product: dict = None, detail: dict = None) -> dict:
    """Stress 引擎（42e42c8f）：AvgEcg_noise 分段 → GetLead 选段 → Stress GetDiag。
    product = dict(age, start_stress, start_recovery) 时另出产品报告的 12 条 LeadResult（§M67）与运动三段 ECG（§M77）。
    detail 非 None 时附带逐块渲染数据（UI 报告）。"""
    eng = Engine.build(F, stress=True)
    extra = {} if product is not None else None
    blocks, curs, cnts = _segments(eng, read_f32(path) if data is None else data, int(F[14]), extra, detail)
    sel = LeadSelector(F)
    res = [sel.get(calculate(curs[l], cnts[l], eng.roi, F, K))[:3] for l in range(12)]
    out = dict(
        blocks=blocks, roi=list(eng.roi),
        relPct=[_nan2none(r[0]) for r in res], abs=[_nan2none(r[1]) for r in res],
        noise=[_nan2none(r[2]) for r in res],
        runs=[dict(code=get_diag_stress([r[0] for r in res], eng.roi, F))])
    if product is not None:
        qrs = product.get("qrs") or extra.get("qrs", (0, 0))   # 给定时同 HQHandler.EditRelQRSPos（产品 QRSPos2 非确定，§178）
        out["leadResults"] = lead_results(curs, cnts, extra.get("noisy_hr", []), qrs,
                                          product["age"], product["start_stress"], product["start_recovery"], F, K)
        out["exerciseEcg"] = exercise_ecg(curs[5], cnts[5], extra.get("hr", []),
                                          product["start_stress"], product["start_recovery"])
    if detail is not None:
        out["detail"] = detail
    return out


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(prog="python -m pyhq", description="BSP HyperQ 引擎 float32 逐位还原：.f32 → 结论")
    ap.add_argument("files", nargs="+")
    ap.add_argument("--engine", choices=("rest", "stress"), default="rest")
    ap.add_argument("--ages", default="40,60", help="Rest 结论码的年龄（逗号分隔）；Stress 忽略")
    ap.add_argument("--input", choices=("f32", "edan-xml", "edan-f32"), default="f32",
                    help="f32：µV、harness 口径（默认）；edan-xml：产品读 Edan XML 的口径；edan-f32：parse_hl7 导出的 .f32（µV 或 --raw 数字值）按产品口径还原")
    ap.add_argument("--age", type=int, help="Stress + edan-*：患者年龄，另出产品报告 LeadResult（§M67）")
    ap.add_argument("--stress-times", default="0,0", help="Stress LeadResult 的 StartStress,StartRecovery（秒，XML exerciseTime）")
    ap.add_argument("--qrs", help="Stress LeadResult 指定 QRSPos1,QRSPos2（相对 ROI；缺省用引擎首次建成的 ROI）")
    ap.add_argument("--props", help="Stress + edan-*：产品 Config/bsp.properties 路径（缺省用 202601019 部署版取值，§M74）")
    ap.add_argument("--out", help="把全部结果写成 JSON")
    a = ap.parse_args(argv)
    if a.engine == "stress":
        F = load_fields(STRESS_PARAMS)
        K = constants_from_dump(F, STRESS_CONST)
    else:
        F = load_fields()
        K = constants_from_dump(F)
    ages = [int(x) for x in a.ages.split(",")]
    out = {}
    for f in a.files:
        name = os.path.basename(f)
        try:
            data, Fi = load_input(f, a.input, F, a.engine == "stress", a.props)
            if a.engine == "stress":
                prod = None
                if a.age is not None and a.input != "f32":
                    on, off = (float(x) for x in a.stress_times.split(","))
                    prod = dict(age=a.age, start_stress=on, start_recovery=off,
                                qrs=tuple(int(x) for x in a.qrs.split(",")) if a.qrs else None)
                out[name] = run_file_stress(f, Fi, K, data, prod)
            else:
                out[name] = run_file(f, ages, Fi, K, data)
            print(name, "roi", out[name]["roi"], "codes", [r["code"] for r in out[name]["runs"]], flush=True)
        except Exception as e:  # 记录而不中断批量（UB 硬停等）
            out[name] = dict(error=f"{type(e).__name__}: {e}", trace=traceback.format_exc(limit=3))
            print(name, "ERROR", out[name]["error"], flush=True)
    if a.out:
        json.dump(out, open(a.out, "w"), indent=1, ensure_ascii=False)
    return 0


if __name__ == "__main__":
    sys.exit(main())
