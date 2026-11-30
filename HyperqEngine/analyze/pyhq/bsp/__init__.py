"""pyhq.bsp — 用新引擎（REA 反编译移植）生成原软件 `_bsp` 的计算字段，并与原软件 `_bsp` 逐字段比对

目的是验证 REA 反编译结果是否正确，`_bsp` 只是金标载体：
- 只生成、只比较由反编译逻辑算出的字段（引擎层 + 应用层，登记见 fields.py）；
- 患者信息、参数历史、GUID、Created/Modified、SavedExamInfo 不比。

模块：
  fields.py   字段登记（名字、层次、反编译出处）
  source.py   引擎输入：按文件格式（Edan / Schiller）选原软件的读法
  header.py   头部字段（时间、运动时间窗、出生日期等）
  rest.py     静息生成          stress.py   运动生成
  reader.py   读原 `_bsp`（金标 + 输入元数据）
  compare.py  逐字段比较        writer.py   写出 `_bsp` 格式
  numfmt.py   .NET 数值文本      batch.py    目录批量
用法见 __main__.py。验证记录：docs/validation/现场资料-_bsp全字段复核-10例.md（§M87）。
"""

from __future__ import annotations

from typing import Optional, Tuple

from pyhq.bsp.fields import Generated, check_generated
from pyhq.bsp.header import header_fields
from pyhq.bsp.reader import BspInputs
from pyhq.bsp.rest import HQ_RAZ_THRESHOLD, generate_rest
from pyhq.bsp.source import load_input
from pyhq.bsp.stress import generate_stress


def generate(xml_path: str, inp: BspInputs, edit_qrs: Optional[Tuple[int, int]] = None) -> Generated:
    """生成计算字段。

    输入格式（Edan / Schiller）、年龄、运动时间窗、测试类型都由新引擎自己读文件得到（与原软件同一套读法）；
    原 `_bsp` 只提供两样：由哪个原软件分析（inp.test_type）和生效的参数历史（inp.params）。
    edit_qrs：模拟医生在界面上改过 QRS 后的重算（见 rest.generate_rest / stress.generate_stress）。"""
    src = load_input(xml_path, inp.test_type)
    meta = src.meta
    if meta.age is None:
        raise ValueError("文件头部没有年龄或出生日期：%s" % xml_path)
    if inp.test_type == "Rest":
        # HQ_AGE_THRESHOLD is not in RestTestHistory; the reference _bsp files were written with it off
        # (2026-08-16 to 2026-11-25), so off unless the caller puts HQ_AGE_THRESHOLD into inp.params.
        body = generate_rest(src.data, src.energy_factor, meta.age, float(inp.params.get("RazThreshlod", HQ_RAZ_THRESHOLD)),
                             edit_qrs=edit_qrs, age_threshold=bool(inp.params.get("HQ_AGE_THRESHOLD", 0)))
    elif inp.test_type == "Stress":
        body = generate_stress(src.data, src.energy_factor, meta.age, meta.start_stress, meta.start_recovery, inp.params,
                               edit_qrs=edit_qrs)
    else:
        raise ValueError("未知测试类型：%r" % inp.test_type)
    gen = {**header_fields(meta), **body}
    check_generated(inp.test_type, gen)
    return gen
