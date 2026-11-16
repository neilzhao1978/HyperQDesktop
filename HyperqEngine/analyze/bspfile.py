"""`_bsp` 文档：数据对象的结构，以及原软件的两种写法。

结构来自 Persistence 的 `Xml<类>` 适配器（元素名与类型）和 StoreTests.Save（对象顺序）：
- 每个对象先写 XmlDataObject 的 UniqueId / Created / Modified，再写本类元素；值为 null 的元素不写；
- 分组元素名 = 类名 + "s"；数组带 `arrType`（Float / Int）。

两种写法（换行都是 CRLF，文件末尾不换行）：
- Rest：StoreTests.Save 的 XmlWriter（Indent、NewLineOnAttributes、UTF-8 带 BOM、Fragment）；
- Stress：StoreTests.AddHQData 用 XmlDocument 读回、追加 HQSummary 后整份重存（属性同行、不带 BOM）。
"""

from __future__ import annotations

import datetime as dt
import uuid
from dataclasses import dataclass, field
from typing import List, Optional, Tuple

INDENT = "  "
NEWLINE = "\r\n"


@dataclass
class Elem:
    name: str
    xml_type: str                    # String | DATETIME | INTEGER | FLOAT | BOOLEAN | array
    value: str
    arr_type: Optional[str] = None   # Float | Int（仅 array）

    def attrs(self) -> List[Tuple[str, str]]:
        out = [("type", self.xml_type)]
        if self.arr_type:
            out.append(("arrType", self.arr_type))
        return out + [("val", self.value)]


@dataclass
class DataObject:
    cls: str
    elems: List[Elem]
    children: List[Tuple[str, List[Tuple[str, str]]]] = field(default_factory=list)   # 追加的子元素（HQSummary）


@dataclass
class BspDocument:
    test_type: str
    groups: List[Tuple[str, List[DataObject]]]


def datetime_text(t: dt.datetime) -> str:
    return t.strftime("%Y-%m-%d %H:%M:%S")


def common_elems(created: dt.datetime, modified: dt.datetime) -> List[Elem]:
    """XmlDataObject 写的公共元素。"""
    return [Elem("UniqueId", "String", str(uuid.uuid4())),
            Elem("Created", "DATETIME", datetime_text(created)),
            Elem("Modified", "DATETIME", datetime_text(modified))]


def _escape(v: str) -> str:
    return v.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;").replace('"', "&quot;")


def _attr_text(attrs: List[Tuple[str, str]]) -> List[str]:
    return ['%s="%s"' % (k, _escape(v)) for k, v in attrs]


def _render(doc: BspDocument, attrs_on_new_lines: bool) -> str:
    lines: List[str] = ["<HyperQTest>"]

    def open_tag(depth: int, tag: str, attrs: List[Tuple[str, str]], empty: bool) -> None:
        pad = INDENT * depth
        tail = " />" if empty else ">"
        parts = _attr_text(attrs)
        if not parts:
            lines.append(pad + "<" + tag + tail)
        elif attrs_on_new_lines:
            lines.append(pad + "<" + tag)
            lines.extend(pad + INDENT + p for p in parts[:-1])
            lines.append(pad + INDENT + parts[-1] + tail)
        else:
            lines.append(pad + "<" + tag + " " + " ".join(parts) + tail)

    for group, objects in doc.groups:
        lines.append(INDENT + "<%ss>" % group)
        for obj in objects:
            open_tag(2, obj.cls, [("type", "Persistence.DataObj." + obj.cls)], empty=False)
            for e in obj.elems:
                open_tag(3, e.name, e.attrs(), empty=True)
            for tag, attrs in obj.children:
                open_tag(3, tag, attrs, empty=True)
            lines.append(INDENT * 2 + "</%s>" % obj.cls)
        lines.append(INDENT + "</%ss>" % group)
    lines.append("</HyperQTest>")
    return NEWLINE.join(lines)


def write(doc: BspDocument, path: str) -> None:
    if doc.test_type == "Rest":
        data = b"\xef\xbb\xbf" + _render(doc, attrs_on_new_lines=True).encode("utf-8")
    else:
        data = _render(doc, attrs_on_new_lines=False).encode("utf-8")
    with open(path, "wb") as fh:
        fh.write(data)
