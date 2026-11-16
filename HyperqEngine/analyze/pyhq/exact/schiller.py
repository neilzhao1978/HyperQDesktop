"""pyhq.exact.schiller — 原软件读 Schiller 格式（EDI 元数据 XML + `.ful` 波形）的输入路径（审计 §M91）

部署版 202601019（decompile/ilspy/deployed-202601019/DAQInterface/DAQInterface.Schiller/）：
- `.ful` 与元数据 XML 同名（HyperQAnalysisRestCli.AnalysisRunner.ResolveFulFile：Path.ChangeExtension）；
- `DatFile`：整文件读入；`SchillerECGInterface.ReadData`：每个采样点 12 个 int16（小端，BitConverter.ToInt16），
  只取前 8 个作 I、II、V1–V6；起点跳过 StartTimeInFile 秒；`readPos + 一块 > 总长` 即停（只读整块）；
- `SchillerDataTransform`：III/aVR/aVL/aVF 由 I、II 现算，饱和规则与 Edan 相同（pyhq.exact.edan.transform）；
- `SchillerECGInterface` 构造 `DAQDevice(1000, 0.1, energyFactor = 1, 5000)`：F4 = 1（数据已是 µV）。
"""

from __future__ import annotations

import os

import numpy as np

from pyhq.exact import edan

CHANNELS_IN_FILE = 12        # SchillerECGInterface.LEAD_LEN
DEVICE_LEADS = 8             # _deviceLeads：I、II、V1–V6
ENERGY_FACTOR = 1.0
SAMPLING_RATE = 1000


def ful_path(meta_xml: str) -> str:
    return os.path.splitext(meta_xml)[0] + ".ful"


def read_ful(path: str, start_time_in_file: int = 0) -> np.ndarray:
    """(8, n) 原始数值；n 为整块（10000 点）的倍数。"""
    raw = np.fromfile(path, dtype="<i2")
    start = max(0, start_time_in_file * SAMPLING_RATE) * CHANNELS_IN_FILE
    samples = (raw.size - start) // CHANNELS_IN_FILE
    blocks = samples // edan.READ_CHUNK                  # `readPos + 一块 > 总长` 即停
    frame = raw[start:start + blocks * edan.READ_CHUNK * CHANNELS_IN_FILE].reshape(-1, CHANNELS_IN_FILE)
    return frame[:, :DEVICE_LEADS].T.astype(np.float32)


def load(meta_xml: str, start_time_in_file: int = 0) -> np.ndarray:
    """引擎 12 导输入（F4 另设为 ENERGY_FACTOR）。"""
    return edan.transform(read_ful(ful_path(meta_xml), start_time_in_file), stress=False)
