"""Edan XML / Schiller 文件 → 完整 `_bsp` 文档（默认配置，不依赖原软件的任何输出）。"""

from __future__ import annotations

import datetime as dt
from typing import List, Optional

from analyze import config, summary
from analyze.bspfile import BspDocument, DataObject, Elem, common_elems, datetime_text
from pyhq.bsp.fields import LEAD_TAGS, Generated
from pyhq.bsp.rest import generate_rest
from pyhq.bsp.source import load_input
from pyhq.bsp.stress import generate_stress
from pyhq.exact import edan_meta
from pyhq.exact.edan_meta import TestMeta
from pyhq.bsp.numfmt import g7

DATETIME_MIN = dt.datetime(1, 1, 1)
INT_ARRAYS = {"ICMIMinNoiseIndx", "ICMIClassType"}


def detect_app(path: str) -> str:
    """由哪个原软件分析：Edan 文件看 exerciseTime（第 1 个数 > 0 为运动，同 Stress 版 EdanMetaDataParser）；
    Schiller 文件只支持静息。"""
    if edan_meta.is_edan_file(path):
        h = edan_meta.read_header(path)
        return "Stress" if h.exercise is not None and h.exercise[0] > 0 else "Rest"
    return "Rest"


# ---------------------------------------------------------------------------
# 对象构造
# ---------------------------------------------------------------------------

def _join(gen: Generated, key: str) -> str:
    return " ".join(gen[key])


def _array(gen: Generated, key: str) -> Elem:
    name = key.split(".", 1)[1]
    return Elem(name, "array", _join(gen, key), "Int" if name in INT_ARRAYS else "Float")


def _scalar(gen: Generated, key: str, xml_type: str) -> Elem:
    return Elem(key.split(".", 1)[1], xml_type, _join(gen, key))


def analysis_test_info(meta: TestMeta, gen: Generated, created: dt.datetime, now: dt.datetime,
                       protocol: Optional[str]) -> DataObject:
    elems = common_elems(created, now)
    if protocol is not None:
        elems.append(Elem("Protocol", "String", protocol))
    elems += [Elem("StartTime", "DATETIME", datetime_text(meta.start_time)),
              Elem("EndTime", "DATETIME", datetime_text(meta.end_time or DATETIME_MIN)),
              _scalar(gen, "AnalysisTestInfo.StartStress", "INTEGER"),
              _scalar(gen, "AnalysisTestInfo.StartRecovery", "INTEGER"),
              _scalar(gen, "AnalysisTestInfo.QRSPos1", "INTEGER"),
              _scalar(gen, "AnalysisTestInfo.QRSPos2", "INTEGER"),
              _scalar(gen, "AnalysisTestInfo.TestType", "String")]
    return DataObject("AnalysisTestInfo", elems)


def patient_info(meta: TestMeta, now: dt.datetime) -> DataObject:
    elems = common_elems(now, now)
    for name, value in (("Id", meta.patient_id), ("FirstName", meta.first_name), ("LastName", meta.last_name)):
        if value is not None:                                    # null 不写
            elems.append(Elem(name, "String", value))
    elems += [Elem("BirthDate", "DATETIME", datetime_text(meta.birth_date or DATETIME_MIN)),
              Elem("IsMale", "BOOLEAN", str(meta.is_male)),
              Elem("Weight", "FLOAT", g7(float(meta.weight))),
              Elem("Height", "FLOAT", g7(float(meta.height)))]
    return DataObject("PatientInfo", elems)


def history(cls: str, values: dict, types: dict, now: dt.datetime) -> DataObject:
    elems = common_elems(now, now)
    for name, value in values.items():
        text = g7(value) if types[name] == "FLOAT" else str(value)
        elems.append(Elem(name, types[name], text))
    return DataObject(cls, elems)


def lead_results(gen: Generated, props: List[str], now: dt.datetime) -> List[DataObject]:
    out = []
    for i, name in enumerate(LEAD_TAGS):
        elems = common_elems(now, now) + [Elem("Name", "String", name)]
        elems += [Elem(p, "FLOAT", gen["LeadResult." + p][i]) for p in props]
        out.append(DataObject("LeadResult", elems))
    return out


def long_ave(gen: Generated, now: dt.datetime) -> DataObject:
    return DataObject("LongAveECGData", common_elems(now, now) + [
        _scalar(gen, "LongAveECGData.Segment", "INTEGER"), _array(gen, "LongAveECGData.Data")])


# ---------------------------------------------------------------------------
# 入口
# ---------------------------------------------------------------------------

REST_HISTORY_TYPES = {"Index": "INTEGER", "RazThreshlod": "FLOAT", "minPositiveLeads": "INTEGER",
                      "maxQRS": "INTEGER", "PowerLine": "INTEGER"}
STRESS_HISTORY_TYPES = {"Index": "INTEGER", "AbsReduction": "FLOAT", "RelReduction": "INTEGER", "MaxQRS": "INTEGER",
                        "MinPosLeads": "INTEGER", "MinValidLeads": "INTEGER", "OnSet": "INTEGER", "OffSet": "INTEGER",
                        "PowerLineFilter": "INTEGER", "RelReductionThr": "FLOAT", "AbsReductionThr": "FLOAT"}


def analyze(path: str, now: Optional[dt.datetime] = None) -> BspDocument:
    now = (now or dt.datetime.now()).replace(microsecond=0)
    app = detect_app(path)
    src = load_input(path, app)
    meta = src.meta
    if meta.age is None:
        raise ValueError("文件头部没有年龄或出生日期")
    if app == "Rest":
        return _rest(src, meta, now)
    return _stress(src, meta, now)


def _rest(src, meta: TestMeta, now: dt.datetime) -> BspDocument:
    from pyhq.bsp.header import header_fields
    gen = {**header_fields(meta),
           **generate_rest(src.data, src.energy_factor, meta.age, config.REST_HISTORY["RazThreshlod"],
                           age_threshold=config.REST_AGE_THRESHOLD)}
    hq = DataObject("RestHQData", common_elems(now, now) + [
        _array(gen, "RestHQData.ECGHFData"), _array(gen, "RestHQData.EnvelopeData"), _array(gen, "RestHQData.RAZData"),
        _scalar(gen, "RestHQData.NumOfSamples", "INTEGER"),
        _array(gen, "RestHQData.ICMIRelData"), _array(gen, "RestHQData.ICMIAbsData"), _array(gen, "RestHQData.ICMINoiseData"),
        _array(gen, "RestHQData.ICMIMinNoiseIndx"), _array(gen, "RestHQData.ICMIClassType"),
        _scalar(gen, "RestHQData.ICMIDiagCode", "INTEGER")])
    hr = DataObject("HRTrend", common_elems(now, now) + [
        _scalar(gen, "HRTrend.NumOfSamples", "INTEGER"), _array(gen, "HRTrend.ValData"), _array(gen, "HRTrend.NoisyData")])
    return BspDocument("Rest", [
        ("AnalysisTestInfo", [analysis_test_info(meta, gen, meta.start_time, now, None)]),   # Rest：Created = StartTime
        ("PatientInfo", [patient_info(meta, now)]),
        ("RestHQData", [hq]),
        ("HRTrend", [hr]),                                      # 2026-11-29 起，紧跟 RestHQData（StoreTests.Save）
        ("LongAveECGData", [long_ave(gen, now)]),
        ("RestTestHistory", [history("RestTestHistory", config.REST_HISTORY, REST_HISTORY_TYPES, now)]),
        ("LeadResult", lead_results(gen, ["RAZ"], now)),
    ])


def _stress(src, meta: TestMeta, now: dt.datetime) -> BspDocument:
    from pyhq.bsp.header import header_fields
    params = {k: str(v) for k, v in config.STRESS_HISTORY.items()}
    rcq: dict = {}
    gen = {**header_fields(meta),
           **generate_stress(src.data, src.energy_factor, meta.age, meta.start_stress, meta.start_recovery, params,
                             rcq_out=rcq)}
    trend = DataObject("HQTrend", common_elems(now, now) + [
        _array(gen, "HQTrend.ValData"), _array(gen, "HQTrend.NoiseLevelData"), _scalar(gen, "HQTrend.NumOfSamples", "INTEGER")]
        + [_array(gen, "HQTrend.MapData" + t) for t in LEAD_TAGS[:6]]
        + [_array(gen, "HQTrend.MapData" + t) for t in LEAD_TAGS[6:]]
        + [_scalar(gen, "HQTrend.MapDataNumSamples", "INTEGER")])
    hr = DataObject("HRTrend", common_elems(now, now) + [
        _scalar(gen, "HRTrend.NumOfSamples", "INTEGER"), _array(gen, "HRTrend.ValData"), _array(gen, "HRTrend.NoisyData")])
    hist = history("StressTestHistory", config.STRESS_HISTORY, STRESS_HISTORY_TYPES, now)
    title, description = summary.build(rcq["code"], rcq["status"])
    attrs = [("title", title)] + ([("description", description)] if description is not None else [])
    hist.children.append(("HQSummary", attrs))
    exercise = DataObject("ExerciseEcg", common_elems(now, now) + [
        _array(gen, "ExerciseEcg.preExerciseEcg"), _array(gen, "ExerciseEcg.intraExerciseEcg"),
        _array(gen, "ExerciseEcg.postExerciseEcg")])
    return BspDocument("Stress", [
        ("AnalysisTestInfo", [analysis_test_info(meta, gen, now, now, config.STRESS_PROTOCOL)]),
        ("PatientInfo", [patient_info(meta, now)]),
        ("ClinicInfo", [DataObject("ClinicInfo", common_elems(now, now))]),
        ("HQTrend", [trend]),
        ("HRTrend", [hr]),
        ("LongAveECGData", [long_ave(gen, now)]),
        ("StressTestHistory", [hist]),
        ("LeadResult", lead_results(gen, ["SignalQuality", "AbsDecrease", "RelDecrease"], now)),
        ("ExerciseEcg", [exercise]),
    ])
