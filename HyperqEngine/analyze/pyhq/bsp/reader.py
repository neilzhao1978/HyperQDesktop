"""读取原软件的 `_bsp`：既是比对金标，也提供生成所需的输入元数据（年龄、运动时间窗、参数）。"""

from __future__ import annotations

import os
import xml.etree.ElementTree as ET
from dataclasses import dataclass, field
from typing import Dict, Iterable, List, Optional


def parse_bsp(path: str) -> ET.Element:
    """`_bsp` 用 ConformanceLevel.Fragment 写出，可能有多个顶层元素，外面包一层再解析。"""
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    return ET.fromstring("<R>" + text + "</R>")


def child_val(e: Optional[ET.Element], tag: str) -> Optional[str]:
    """`<Tag type=".." val=".." />` 的 val。"""
    x = e.find(tag) if e is not None else None
    return x.get("val") if x is not None else None


@dataclass
class BspInputs:
    """生成 `_bsp` 所需、但不属于引擎计算结果的输入。"""
    test_type: str                       # Rest | Stress
    age: Optional[int]                   # DateUtils.GetAge(BirthDate, StartTime)
    start_stress: float
    start_recovery: float
    params: Dict[str, str] = field(default_factory=dict)   # 生效的那条 Rest/StressTestHistory
    n_history: int = 0


def _age(birth: Optional[str], start: Optional[str]) -> Optional[int]:
    if not birth or not start:
        return None
    yb, mb, db = (int(x) for x in birth[:10].split("-"))
    ys, ms, ds = (int(x) for x in start[:10].split("-"))
    return ys - yb - ((ms, ds) < (mb, db))


def _effective_history(root: ET.Element) -> List[ET.Element]:
    """参数历史里，LeadResult 生成时已存在的那些条目。

    重开 `_bsp` 会追加一条历史，但不一定重算结果（§189、§M87 受检者 04/08），
    所以生效的是 Created ≤ LeadResult.Created（精确到秒）的最后一条。"""
    hist = root.findall(".//RestTestHistorys/RestTestHistory") or root.findall(".//StressTestHistorys/StressTestHistory")
    t_res = child_val(root.find(".//LeadResults/LeadResult"), "Created")
    if t_res is None:
        return hist
    return [h for h in hist if (child_val(h, "Created") or "") <= t_res] or hist


def read_inputs(root: ET.Element) -> BspInputs:
    ati = root.find(".//AnalysisTestInfos/AnalysisTestInfo")
    pi = root.find(".//PatientInfos/PatientInfo")
    hist = _effective_history(root)
    last = max(hist, key=lambda h: int(child_val(h, "Index") or 0)) if hist else None
    n_all = len(root.findall(".//RestTestHistorys/RestTestHistory") + root.findall(".//StressTestHistorys/StressTestHistory"))
    return BspInputs(
        test_type=child_val(ati, "TestType"),
        age=_age(child_val(pi, "BirthDate"), child_val(ati, "StartTime")),
        start_stress=float(child_val(ati, "StartStress") or 0),
        start_recovery=float(child_val(ati, "StartRecovery") or 0),
        params={c.tag: c.get("val") for c in last} if last is not None else {},
        n_history=n_all,
    )


def read_fields(root: ET.Element, names: Iterable[str]) -> Dict[str, List[str]]:
    """按 `数据类.属性` 取原 `_bsp` 的文本 token。LeadResult 有 12 条，逐条拼接。"""
    out = {}
    for name in names:
        cls, prop = name.split(".", 1)
        elems = root.findall(".//%ss/%s/%s" % (cls, cls, prop))
        toks: List[str] = []
        for e in elems:
            v = e.get("val")
            toks += v.split() if v else []
        out[name] = toks
    return out


def match_xml(bsp_name: str, directory: str) -> Optional[str]:
    """`<stem>_bsp` ↔ `<stem>.xml`（大小写不敏感，允许 `new_` 前缀）。"""
    stem = bsp_name[:-4]
    files = {f.lower(): f for f in os.listdir(directory)}
    for s in (stem, stem[4:] if stem.startswith("new_") else None):
        if s and s.lower() + ".xml" in files:
            return os.path.join(directory, files[s.lower() + ".xml"])
    return None
