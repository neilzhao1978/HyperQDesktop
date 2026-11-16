"""pyhq.exact.xmltext — .NET `XmlTextReader`（WhitespaceHandling.None）的节点流

原软件用 XmlTextReader 逐节点读 Edan XML 头部（EdanMetaData），内层循环「遇到第一个同名 EndElement 就退出」，
对 EndElement 节点也做名字判断。这些行为会影响取值，所以照抄循环之前，先把节点流做成与 XmlTextReader 一致：

- 非空元素：Element + （子节点）+ EndElement；空元素 `<x/>` 只有 Element，没有 EndElement；
- 连续文本合并为一个 Text 节点，纯空白文本丢弃（WhitespaceHandling.None）；
- XML 声明、注释、处理指令各算一个节点（名字不参与匹配，只占位）；
- 非 Element 节点 GetAttribute 返回 None；Text 节点 Name 为 ""。
"""

from __future__ import annotations

import xml.parsers.expat
from dataclasses import dataclass, field
from typing import Dict, List, Optional

ELEMENT, END_ELEMENT, TEXT, OTHER = "Element", "EndElement", "Text", "Other"


@dataclass
class Node:
    node_type: str
    name: str = ""
    attrs: Dict[str, str] = field(default_factory=dict)
    value: str = ""


def node_stream(data: bytes) -> List[Node]:
    nodes: List[Node] = []
    text: List[str] = []

    def flush_text():
        s = "".join(text)
        text.clear()
        if s.strip():
            nodes.append(Node(TEXT, "", {}, s))

    p = xml.parsers.expat.ParserCreate()
    p.buffer_text = True

    def start(name, attrs):
        flush_text()
        nodes.append(Node(ELEMENT, name, dict(attrs)))

    def end(name):
        flush_text()
        i = p.CurrentByteIndex
        if data[i:i + 2] == b"</":              # 真正的结束标签；空元素的 end 事件指向 "/>" 之后
            nodes.append(Node(END_ELEMENT, name))

    def other(*_):
        flush_text()
        nodes.append(Node(OTHER))

    p.StartElementHandler = start
    p.EndElementHandler = end
    p.CharacterDataHandler = text.append
    p.CommentHandler = other
    p.ProcessingInstructionHandler = other
    if data.lstrip().startswith(b"<?xml"):
        nodes.append(Node(OTHER, "xml"))         # XmlDeclaration
    p.Parse(data, True)
    flush_text()
    return nodes


class XmlTextReader:
    """只实现 EdanMetaData 用到的成员：Read / EOF / Name / NodeType / Value / GetAttribute。"""

    def __init__(self, path: str):
        with open(path, "rb") as fh:
            self._nodes = node_stream(fh.read())
        self._i = -1

    def read(self) -> bool:
        self._i += 1
        return self._i < len(self._nodes)

    @property
    def eof(self) -> bool:
        return self._i >= len(self._nodes)

    @property
    def _node(self) -> Node:
        return self._nodes[self._i] if 0 <= self._i < len(self._nodes) else Node(OTHER)

    @property
    def name(self) -> str:
        return self._node.name

    @property
    def node_type(self) -> str:
        return self._node.node_type

    @property
    def value(self) -> str:
        return self._node.value

    def get_attribute(self, name: str) -> Optional[str]:
        n = self._node
        return n.attrs.get(name) if n.node_type == ELEMENT else None


def text_equals(a: str, b: str) -> bool:
    """CommonUtils.StringUtils.TextEquals：ToUpper 后比较。"""
    return a.upper() == b.upper()
