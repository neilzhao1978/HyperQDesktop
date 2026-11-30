"""字段登记：新引擎为每类测试生成哪些 `_bsp` 字段、各属于哪一层、出自哪段反编译代码。

字段名用 `数据类.属性`（与 Persistence.DataObj 的类名、FIELD_* 常量一致）。
这份登记同时供覆盖总账（tools/rea_ledger）读取：登记在这里的字段，就是 `pyhq.bsp` 会生成并逐字比对的字段。

层次：
  engine  引擎层：BSP_Engine_Algorithm.dll 的输出，由 pyhq.exact 逐句移植
  app     应用层：HyperQAnalysis*.exe 托管代码对引擎输出的整理
"""

from __future__ import annotations

from dataclasses import dataclass
from typing import Dict, List, Tuple

LEAD_TAGS = ("I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6")


@dataclass(frozen=True)
class FieldSpec:
    name: str        # 数据类.属性
    layer: str       # engine | app
    source: str      # 反编译出处（部署版 202601019）


# 两类测试共有：原软件读 Edan XML 头部（pyhq.exact.edan_meta，§M89）
_HEADER = "EdanMetaData.Parse（Stress：EdanMetaDataParser.Parse）"
HEADER_FIELDS: Tuple[FieldSpec, ...] = (
    FieldSpec("AnalysisTestInfo.StartTime", "app", _HEADER + "：activityTime/low；Rest 运动记录加 StartTimeInFile"),
    FieldSpec("AnalysisTestInfo.EndTime", "app", _HEADER + "：activityTime/high"),
    FieldSpec("AnalysisTestInfo.StartStress", "app", _HEADER + "：exerciseTime 第 1 个整数"),
    FieldSpec("AnalysisTestInfo.StartRecovery", "app", _HEADER + "：exerciseTime 第 2 个整数；无则 EndTime − StartTime"),
    FieldSpec("AnalysisTestInfo.TestType", "app", _HEADER + "：Rest 版 exerciseTime > 0 → Stress；Stress 版 StartStress ≤ 0 → Rest"),
    FieldSpec("PatientInfo.BirthDate", "app", _HEADER + "：有 age 时 = StartTime − age 年"),
    FieldSpec("PatientInfo.IsMale", "app", _HEADER + "：administrativeGenderCode = M"),
    FieldSpec("PatientInfo.Weight", "app", _HEADER + "：weight（后出现的覆盖前面的）"),
    FieldSpec("PatientInfo.Height", "app", _HEADER + "：height（同上）"),
)

REST_FIELDS: Tuple[FieldSpec, ...] = HEADER_FIELDS + (
    FieldSpec("AnalysisTestInfo.QRSPos1", "engine", "HQHandler.GetEngineQRSPosition → GetRelROI（全局 ROI − F15）"),
    FieldSpec("AnalysisTestInfo.QRSPos2", "engine", "同上"),
    FieldSpec("RestHQData.ECGHFData", "engine", "HQHandler.CalcICMIAlg → RCQAvgECG.GetHFData；有效性不过时 NaN（AvgEcg_noise.CalculateSingleAvg）"),
    FieldSpec("RestHQData.EnvelopeData", "engine", "RCQAvgECG.GetIcmiEnv：EstimateRAZ 的输入段放在 500 点缓冲开头，其余为 0"),
    FieldSpec("RestHQData.RAZData", "app", "HQHandler.Init 分配后从不写入 → 全 0"),
    FieldSpec("RestHQData.NumOfSamples", "app", "HQHandler.AddData：每块一次，GetRelROI 成功后每 6 块 +1"),
    FieldSpec("RestHQData.ICMIRelData", "engine", "RCQAvgECG.GetRelICMI（ICMIDiag.GetLead）"),
    FieldSpec("RestHQData.ICMIAbsData", "engine", "RCQAvgECG.GetAbsICMI"),
    FieldSpec("RestHQData.ICMINoiseData", "engine", "RCQAvgECG.GetICMINoise"),
    FieldSpec("RestHQData.ICMIMinNoiseIndx", "engine", "ICMIDiag.GetLead：选中段号（单平均为 0），无段通过为初值 −1"),
    FieldSpec("RestHQData.ICMIClassType", "app", "HQHandler.Save：rel ≥ GetNewThreshold(HQ_RAZ_THRESHOLD) → 1；≥ HQ_Borderline → 2"),
    FieldSpec("RestHQData.ICMIDiagCode", "engine", "HyperQEngineAdaptor.GetICMIDiagnosis → ICMIDiag.GetDiag"),
    # 2026-11-29 起静息 _bsp 也写 HRTrend；此前的原软件 _bsp 没有这三项
    FieldSpec("HRTrend.NumOfSamples", "app", "HRHandler._numVals：从 1 起每块 +1"),
    FieldSpec("HRTrend.ValData", "engine", "HRHandler.AddData：SegmentData.GetHRVal（ES_INVALID_HR = 0 → NaN）"),
    FieldSpec("HRTrend.NoisyData", "engine", "HRHandler.AddData：SegmentData.GetNoisyHRVal"),
    FieldSpec("LongAveECGData.Segment", "app", "HQHandler 从不赋值 → 默认 0"),
    FieldSpec("LongAveECGData.Data", "engine", "BspAlgorithm.FillDataStructure：SegmentLeadData+4000（375 点 × 12），最后一次填充"),
    FieldSpec("LeadResult.Name", "app", "LeadResultHandler.LEAD_NAMES"),
    FieldSpec("LeadResult.RAZ", "app", "LeadResultHandler.update_lead_results：(float)Math.Round(rel, 2)"),
)

STRESS_FIELDS: Tuple[FieldSpec, ...] = HEADER_FIELDS + (
    FieldSpec("AnalysisTestInfo.QRSPos1", "engine", "HQHandler.GetEngineQRSPosition → GetRelROI，返回 1 后不再更新"),
    FieldSpec("AnalysisTestInfo.QRSPos2", "engine", "同上"),
    FieldSpec("HQTrend.ValData", "engine", "HQHandler.RecalcDataNoiseRedAlg → RecalcRCQWithNoiseRed（NoiseControledHQ）逐块 rms；Save 按 [块×12+导]"),
    FieldSpec("HQTrend.NoiseLevelData", "engine", "同上，逐块 noise"),
    FieldSpec("HQTrend.NumOfSamples", "app", "BaseDataHandler._numVals：从 1 起每块 +1"),
) + tuple(
    FieldSpec("HQTrend.MapData" + t, "engine",
              "HQHandler.AddData：SegmentData.GetRMSMap 写到行（块 − ⌊F41/2⌋），宽 QRSPos2 − QRSPos1；"
              "CalcHQParameters 未算块为 NaN")
    for t in LEAD_TAGS
) + (
    FieldSpec("HQTrend.MapDataNumSamples", "app", "HQHandler._mapDataCount：从 0 起每块 +1"),
    FieldSpec("HRTrend.NumOfSamples", "app", "HRHandler._numVals：从 1 起每块 +1"),
    FieldSpec("HRTrend.ValData", "engine", "HRHandler.AddData：SegmentData.GetHRVal（ES_INVALID_HR = 0 → NaN）"),
    FieldSpec("HRTrend.NoisyData", "engine", "HRHandler.AddData：SegmentData.GetNoisyHRVal"),
    FieldSpec("LongAveECGData.Segment", "app", "HQHandler 从不赋值 → 默认 0"),
    FieldSpec("LongAveECGData.Data", "engine", "同 Rest"),
    FieldSpec("LeadResult.Name", "app", "LeadResultHandler.LEAD_NAMES"),
    FieldSpec("LeadResult.SignalQuality", "app", "LeadResultHandler：round(1 − NaN 块数 / _numVals, 2)（pyhq.exact.leadresult）"),
    FieldSpec("LeadResult.AbsDecrease", "app", "RCQData.GetDiff（RecalcRCQ，类型 101）"),
    FieldSpec("LeadResult.RelDecrease", "app", "RCQData.GetRel × 100（NaN → 0）"),
    FieldSpec("ExerciseEcg.preExerciseEcg", "app", "ExerciseEcgHandler.calculate_excercise_ecg_parameters（pyhq.exact.exercise）"),
    FieldSpec("ExerciseEcg.intraExerciseEcg", "app", "同上"),
    FieldSpec("ExerciseEcg.postExerciseEcg", "app", "同上"),
)

FIELDS_BY_TYPE: Dict[str, Tuple[FieldSpec, ...]] = {"Rest": REST_FIELDS, "Stress": STRESS_FIELDS}

# 生成结果：字段名 → 文本 token 列表（数组按元素拆开，标量为单元素列表）
Generated = Dict[str, List[str]]


def check_generated(test_type: str, gen: Generated) -> None:
    """生成器输出必须与登记一一对应，防止登记表与实现脱节。"""
    want = [f.name for f in FIELDS_BY_TYPE[test_type]]
    if list(gen) != want:
        missing = sorted(set(want) - set(gen))
        extra = sorted(set(gen) - set(want))
        raise AssertionError("%s 生成字段与登记不符：缺 %s，多 %s" % (test_type, missing, extra))
