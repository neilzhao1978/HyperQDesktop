"""默认配置：现版本原软件实际写进 `_bsp` 参数历史的取值（2026-11-09 现场 20 份 `_bsp`，§M90/§M93）。

注意运动参数取的是原软件代码里的缺省值（MaxQRS 119、OffSet 20），不是部署版 bsp.properties 里写的 110/120：
现版本 `_bsp` 记录的就是缺省值，用它生成的结果与原软件逐字一致（§M90）。
"""

from __future__ import annotations

# RestTestHistory（BSPAppSettings.GetCurrHistorySetting）
REST_HISTORY = {
    "Index": 0,
    "RazThreshlod": 8.0,        # HQ_RAZ_THRESHOLD
    "minPositiveLeads": 4,      # HQ_MIN_POS_LEADS
    "maxQRS": 200,              # HQ_MaxQRSROI
    "PowerLine": 50,            # FILTER_Powerline
}

# HQ_AGE_THRESHOLD（静息 bsp.properties，缺省 0，2026-12-03 起）：一级关注阈值随年龄调整（pyhq.bsp.rest.new_threshold）。
# 不属于 RestTestHistory，不写进 `_bsp`。
REST_AGE_THRESHOLD = False

# StressTestHistory（BSPAppSettings.GetCurrHistorySetting）；属性名即引擎参数映射的键（pyhq.bsp.stress.HISTORY_TO_PARAM）
STRESS_HISTORY = {
    "Index": 0,
    "AbsReduction": 1.0,
    "RelReduction": 50,
    "MaxQRS": 119,
    "MinPosLeads": 3,
    "MinValidLeads": 9,
    "OnSet": -100,
    "OffSet": 20,
    "PowerLineFilter": 50,
    "RelReductionThr": 50.0,
    "AbsReductionThr": 1.0,
}

STRESS_PROTOCOL = ""            # BSPAppSettings.PROTOCOL_NAME（现场为空）
