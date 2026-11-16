"""pyhq.exact.edan — 产品（HyperQ Analyzer 202601019）读 Edan HL7 XML 的输入路径（审计 §M62）

产品不是把 µV 送进引擎，而是（`DAQInterface.Edan`）：

1. `XmlFile.ReadFile`：只取 MDC_ECG_LEAD_I / II / V1–V6 八个 `<digits>`，`float.Parse` 原始数字值（不乘 scale）；
2. `EdanDataTransform.Convert`：12 导 = I、II、III、aVR、aVL、aVF、V1–V6，其中 III/aVR/aVL/aVF 由 I/II 按 float 现算，
   |I| 或 |II| ≥ 0.99·32767 时置 32767；
3. `EdanECGInterface` 构造 `DAQDevice(1000, 0.1, energyFactor = 0.1575f, 5000)`，`DataManager` 把它作为
   `ES_ENERGY_FACTOR`（引擎 F4 = 预处理增益）传给引擎；每次读 10000 点（不足一整块的尾部丢弃）。

Stress 产品（`Analyzer Stress`，§M65/§M67）读 XML、换算与 F4 = 0.1575 都相同（CLI `AnalysisRunner` 与 GUI
`TestManager.Run → RunECGAnalysis` 都取 `EcgDevice.EnergyFactor`），只有一点不同：
- `EdanECGInterface.ReadData` 的条件是 `readPos + 10000 >= 总长` 即停，记录恰为整块时最后一块也被丢弃。
另外 Stress 托管层启动时 `BSPAppSettings.SetPropertyToEngine` 按 `Config/bsp.properties` 改写引擎参数（§M71）：
HQ_ONSET/HQ_OFFSET → F51/F52（RCQ 时间窗）、HQ_MAX_QRS → F53、HQ_REL/ABS_REDUCTION → F62/F63、
HQ_MIN_POS_LEADS → F64、HQ_MIN_VALID_LEADS → F66，`HQ_AdjLowHRAlg`（F67）硬编码 1。
`STRESS_SETTINGS` 是 202601019 部署版 Analyzer Stress 的取值（其中 F52 = 120、F53 = 110 与 harness 的 20/200 不同）；
别的安装用 `stress_settings(bsp.properties 路径)` 按产品同样的规则读取（§M74）。

engine-oracle harness 与 `read_f32` 的约定是 µV 输入、F4 = 1；两者在 ROI/结论码上基本一致，但 RAZ 会有差异，
派生肢导的饱和判断（|I| 或 |II| ≥ 0.99·32767 个数字值 ≈ 5.11 mV）也只有产品路径才有；
引擎自身的饱和检测在乘 F4 之后进行，门限仍是 0.99·F5 µV，两种口径相同。按本模块喂入后，与产品 CLI 172/172 例 RAZ 逐导联一致。
"""

from __future__ import annotations

import re

import numpy as np

ENERGY_FACTOR = 0.1575      # EdanECGInterface → DAQDevice.EnergyFactor（Rest、Stress 产品都送入 F4）
STRESS_SETTINGS = {51: -100.0, 52: 120.0, 53: 110.0, 62: 50.0, 63: 1.0, 64: 3.0, 66: 9.0, 3: 50.0, 67: 1.0}
# BSPAppSettings.InitSettings 的键 → SettingName2AlgorithmIdConverter 的引擎参数号；缺键时用 BSPAppSettings.Defaults
_PROP_KEYS = {"HQ_ONSET": (51, int), "HQ_OFFSET": (52, int), "HQ_MAX_QRS": (53, int), "HQ_REL_REDUCTION": (62, int),
              "HQ_ABS_REDUCTION": (63, float), "HQ_MIN_POS_LEADS": (64, int), "HQ_MIN_VALID_LEADS": (66, int),
              "FILTER_POWERLINE": (3, int)}
_PROP_DEFAULTS = {51: -100.0, 52: 20.0, 53: 119.0, 62: 50.0, 63: 1.0, 64: 3.0, 66: 9.0, 3: 50.0, 67: 1.0}
READ_CHUNK = 10000          # DAQDevice.RefreshBufferSize = ceil(1000 / 0.1)
_SAT = np.float32(32767.0)
_LIM = np.float32(0.99) * _SAT
_CODES = ("MDC_ECG_LEAD_I", "MDC_ECG_LEAD_II", "MDC_ECG_LEAD_V1", "MDC_ECG_LEAD_V2",
          "MDC_ECG_LEAD_V3", "MDC_ECG_LEAD_V4", "MDC_ECG_LEAD_V5", "MDC_ECG_LEAD_V6")


def stress_settings(path: str) -> dict:
    """按 Stress `BSPAppSettings.InitSettings` 读 bsp.properties：每行按空格/Tab 切分，首段为键（不分大小写），
    值取第二段起的余下部分；解析失败的行忽略（该项保持默认）。F67（HQ_AdjLowHRAlg）由 SetPropertyToEngine 硬编码 1。"""
    out = dict(_PROP_DEFAULTS)
    with open(path, encoding="utf-8", errors="replace") as fh:
        for line in fh:
            parts = line.split()
            if len(parts) < 2 or parts[0].upper() not in _PROP_KEYS:
                continue
            key, conv = _PROP_KEYS[parts[0].upper()]
            try:
                out[key] = float(conv(line[line.index(parts[1]):].strip()))
            except ValueError:
                pass
    return out


def read_xml(path: str) -> np.ndarray:
    """`XmlFile.ReadFile`：(8, n) 原始数字值（I, II, V1–V6）。读到 `derivation` 元素即停。"""
    text = open(path, encoding="utf-8", errors="replace").read()
    stop = text.find("<derivation")
    if stop >= 0:
        text = text[:stop]
    leads = [None] * 8
    for seq in re.findall(r"<sequence\b[^>]*>(.*?)</sequence>", text, re.S):
        m = re.search(r'<code[^>]*\bcode="([^"]+)"', seq)
        d = re.search(r"<digits\b[^>]*>(.*?)</digits>", seq, re.S)
        if m and d and m.group(1) in _CODES:
            leads[_CODES.index(m.group(1))] = np.array(d.group(1).split(), dtype=np.float32)
    if any(v is None for v in leads):
        raise ValueError("XML 缺导联：" + ", ".join(c for c, v in zip(_CODES, leads) if v is None))
    return np.stack(leads)


def digits_from_uv(uv: np.ndarray) -> np.ndarray:
    """由 `tools/hq/parse_hl7.py export` 的 µV 反推数字值；不可逆时报错。
    兼容两版导出：f32(digit × 0.1575 double)（W36 及以前）与 f32(digit) × f32(0.1575)（§164 起）。"""
    d = np.rint(uv.astype(np.float64) / ENERGY_FACTOR)
    old = (d * ENERGY_FACTOR).astype(np.float32)
    new = d.astype(np.float32) * np.float32(ENERGY_FACTOR)
    if np.any((old != uv) & (new != uv)):
        raise ValueError("不是 parse_hl7 导出的 µV（无法精确还原数字值）")
    return d.astype(np.float32)


def transform(d8: np.ndarray, stress: bool = False) -> np.ndarray:
    """`EdanDataTransform.Convert`：8 导数字值 → 引擎 12 导输入；按 10000 点整读、丢弃尾部。
    Rest 读到 `readPos + 10000 > 总长` 停；Stress 是 `>=`，恰为整块时少读最后一块。"""
    total = d8.shape[1]
    n = ((total - 1) // READ_CHUNK if stress else total // READ_CHUNK) * READ_CHUNK
    I, II = d8[0, :n], d8[1, :n]
    sat = (np.abs(I) >= _LIM) | (np.abs(II) >= _LIM)
    out = np.empty((12, n), np.float32)
    out[0], out[1] = I, II
    for k, (a, b) in ((2, (-1.0, 1.0)), (3, (-0.5, -0.5)), (4, (1.0, -0.5)), (5, (-0.5, 1.0))):
        out[k] = np.where(sat, _SAT, np.float32(a) * I + np.float32(b) * II)
    out[6:] = d8[2:, :n]
    return out


def from_f32(x12: np.ndarray, stress: bool = False) -> np.ndarray:
    """parse_hl7 导出的 12 导 .f32 → 产品输入（只用 I、II、V1–V6）。
    `export --raw` 的数字值（全为整数）直接用；µV 导出先精确还原数字值。"""
    x8 = x12[[0, 1, 6, 7, 8, 9, 10, 11]]
    return transform(x8 if np.array_equal(x8, np.rint(x8)) else digits_from_uv(x8), stress)
