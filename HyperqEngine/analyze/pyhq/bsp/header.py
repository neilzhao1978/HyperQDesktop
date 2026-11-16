"""两类测试共有的头部字段：由 Edan XML 自己解析（pyhq.exact.edan_meta），不再依赖原 `_bsp`。"""

from __future__ import annotations

from pyhq.bsp.fields import Generated
from pyhq.bsp.numfmt import g7
from pyhq.exact.edan_meta import TestMeta


def _datetime(t) -> list:
    """Persistence 的 DATETIME 文本：yyyy-MM-dd HH:mm:ss（_bsp 里按空格拆成两个 token）。"""
    return str(t).split() if t is not None else []


def header_fields(meta: TestMeta) -> Generated:
    return {
        "AnalysisTestInfo.StartTime": _datetime(meta.start_time),
        "AnalysisTestInfo.EndTime": _datetime(meta.end_time),
        "AnalysisTestInfo.StartStress": [str(meta.start_stress)],
        "AnalysisTestInfo.StartRecovery": [str(meta.start_recovery)],
        "AnalysisTestInfo.TestType": [meta.test_type],
        "PatientInfo.BirthDate": _datetime(meta.birth_date),
        "PatientInfo.IsMale": [str(meta.is_male)],
        "PatientInfo.Weight": [g7(float(meta.weight))],
        "PatientInfo.Height": [g7(float(meta.height))],
    }
