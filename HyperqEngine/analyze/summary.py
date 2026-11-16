"""运动报告结论 `<HQSummary>`：照抄 HyperQAnalysisCli.HQSummaryBuilder.Build（英文资源，与现场 `_bsp` 相同）。"""

from __future__ import annotations

from typing import List, Optional, Tuple

# BSPResources（Resources.Resources.en）
TEXT = {
    "LabelHyperQPositive": "Significant HyperQ Changes",
    "LabelHyperQNegative": "HyperQ Changes within Normal Range",
    "LabelHyperQNegative2": "HyperQ Negative (view data)",
    "HyperQSummaryNotAvailable": "HyperQ Summary Not Available",
    "HyperQInconclusive": "HyperQ Inconclusive",
    "SummaryEquivocal": "HyperQ Index equivocal",
    "SummaryRestECG": "Rest period is too short",
    "SummaryRecoveryECG": "Recovery period is too short",
    "HyperQNotAvailable": "HyperQ Summary Not Available",
    "SummaryInvalidTime": "Invalid test onset/offset points",
    "SummaryQRS": "Wide QRS duration",
    "SummaryHR": "Insufficient heart rate increase",
    "SummaryECGInsufficient": "Insufficient signal quality",
    "SummaryPostureChange": "Suspected posture change during the test",
    "NoisyLeads": " Noisy ",
}
POSTURE_CHANGE, NOISY, POSITIVE = -2, -1, 1          # BaseDataHandler.LEAD_STATUS


def build(summary_type: int, lead_status: List[int]) -> Tuple[str, Optional[str]]:
    """返回 (title, description)；description 为 None 时原软件不写这个属性。"""
    noisy = sum(1 for s in lead_status if s == NOISY)
    posture = sum(1 for s in lead_status if s == POSTURE_CHANGE)
    lines = ""
    t = summary_type
    if t in (8, 9, 10, 11, 14, 15):
        title = {11: TEXT["LabelHyperQPositive"], 10: TEXT["LabelHyperQNegative"],
                 15: TEXT["LabelHyperQNegative2"]}.get(t, TEXT["HyperQSummaryNotAvailable"])
    elif t == 12:
        title = TEXT["HyperQInconclusive"]
        lines += TEXT["SummaryEquivocal"] + "   \n"
    elif t in (3, 4):
        title = TEXT["HyperQSummaryNotAvailable"]
        lines += (TEXT["SummaryRestECG"] if t == 3 else TEXT["SummaryRecoveryECG"]) + "   \n"
    elif t in (1, 2, 5, 6, 7, 13):
        title = TEXT["HyperQNotAvailable"]
        lines += {13: TEXT["SummaryInvalidTime"], 1: TEXT["SummaryQRS"], 2: TEXT["SummaryHR"], 5: TEXT["SummaryInvalidTime"],
                  6: TEXT["SummaryInvalidTime"], 7: TEXT["SummaryECGInsufficient"]}[t] + "   \n"
    else:
        title = ""                                    # 原文 resultText = string.Empty
    if posture >= 4:
        lines += TEXT["SummaryPostureChange"] + "\n"
    has_text = lines.strip() != ""                    # 原文在追加「噪声导联」之前判断
    if noisy > 0 or posture > 0:
        lines += str(noisy + posture) + TEXT["NoisyLeads"]
    description = lines.split("\n")[0].strip() if has_text else None
    return title, description
