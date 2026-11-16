"""引擎输入：按文件格式选择原软件的读法（TestManager.Run：IsEdanFile → Edan，否则 Schiller）。

返回引擎 12 导输入、能量因子 F4 和头部元数据，生成器只依赖这三样，不关心输入格式。
"""

from __future__ import annotations

from dataclasses import dataclass

import numpy as np

from pyhq.exact import edan, edan_meta, schiller, schiller_meta
from pyhq.exact.edan_meta import TestMeta


@dataclass
class EngineInput:
    device: str               # Edan | Schiller
    data: np.ndarray          # (12, n) 引擎输入
    energy_factor: float      # 引擎 F4（DAQDevice.EnergyFactor）
    meta: TestMeta


def load_input(xml_path: str, app: str) -> EngineInput:
    """app：读这份文件的原软件（Rest | Stress）。"""
    if edan_meta.is_edan_file(xml_path):
        meta = edan_meta.parse(xml_path, app)
        data = edan.transform(edan.read_xml(xml_path), stress=(app == "Stress"))
        return EngineInput("Edan", data, edan.ENERGY_FACTOR, meta)
    if app != "Rest":
        raise NotImplementedError("Stress 的 Schiller 读取（SchillerMetaDataParser）尚未移植")
    meta = schiller_meta.parse(xml_path)
    return EngineInput("Schiller", schiller.load(xml_path, meta.start_time_in_file), schiller.ENERGY_FACTOR, meta)
