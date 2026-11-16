"""pyhq.exact.edan_meta — 原软件读 Edan XML 头部：患者信息、记录时间、运动时间窗、测试类型（审计 §M89）

逐句移植部署版 202601019：
  Rest   HyperQAnalysisRest/EdanMetaData.Parse
  Stress stress/HyperQAnalysis.TestMetaDataParsers/EdanMetaDataParser.Parse
两者的读取循环（`read_header`）完全相同，只是后处理（`finish_rest` / `finish_stress`）不同。

读取循环照抄 XmlTextReader 的逐节点写法（见 xmltext.py），包括这些原样行为：
- 内层循环遇到第一个同名 EndElement 就退出；
- `weight` / `height` 没有「只取第一个」的标志，后出现的覆盖前面的，EndElement 上取不到属性时按 0；
- 第一个 `<id>` 缺 `extension` 时原文 `.Length` 空引用、整个 Parse 失败（缺陷③，§197），这里抛 EdanParseError。
"""

from __future__ import annotations

import datetime as dt
import os
import re
from dataclasses import dataclass
from typing import Optional, Tuple

from pyhq.exact.xmltext import END_ELEMENT, XmlTextReader, text_equals as eq

REST_TIME = 150                      # EdanMetaData.REST_TIME：运动前保留的静息秒数
INT_MIN = -2 ** 31                   # (int)double 越界：x86 得 INT_MIN


class EdanParseError(Exception):
    """原软件在这里也会 Parse 失败（返回 false），不会生成 `_bsp`。"""


@dataclass
class EdanHeader:
    """读取循环的原始结果（对应 C# 里的局部变量和 _testInfo/_patientInfo 上已写入的字段）。"""
    patient_id: Optional[str] = None
    first_name: Optional[str] = None
    birth_date: Optional[dt.datetime] = None
    age: int = 0                     # result2
    has_age: bool = False            # flag7
    weight: int = 0
    height: int = 0
    is_male: bool = False
    start_time: Optional[dt.datetime] = None     # activityTime/low
    end_time: Optional[dt.datetime] = None       # activityTime/high
    exercise: Optional[Tuple[int, int]] = None   # exerciseTime "a b"
    has_exercise: bool = False       # flag10


@dataclass
class TestMeta:
    """Parse 之后写进 AnalysisTestInfo / PatientInfo 的值。"""
    test_type: str
    start_time: dt.datetime
    end_time: Optional[dt.datetime]
    start_stress: int
    start_recovery: int
    start_time_in_file: int
    birth_date: Optional[dt.datetime]
    is_male: bool
    weight: int
    height: int
    start_time_from_file: bool       # True：XML 没有 activityTime/low，StartTime 取了文件创建时间（不可复现）
    patient_id: Optional[str] = None     # 只搬运进 PatientInfo，不参与计算
    first_name: Optional[str] = None
    last_name: Optional[str] = None

    @property
    def age(self) -> Optional[int]:
        return get_age(self.birth_date, self.start_time) if self.birth_date else None


# ---------------------------------------------------------------------------
# 小工具（.NET 语义）
# ---------------------------------------------------------------------------

def _hl7_time(v: Optional[str]) -> Optional[dt.datetime]:
    """14 位 yyyyMMddHHmmss；长度不是 14 时原文不赋值。"""
    if v is None or len(v) != 14:
        return None
    return dt.datetime(int(v[0:4]), int(v[4:6]), int(v[6:8]), int(v[8:10]), int(v[10:12]), int(v[12:14]))


def _int_try_parse(v: Optional[str]) -> Tuple[bool, int]:
    """int.TryParse（NumberStyles.Integer）：允许首尾空白和正负号，只接受十进制数字，范围为 Int32。"""
    s = v.strip() if v is not None else ""
    if not re.fullmatch(r"[+-]?[0-9]+", s):
        return False, 0
    n = int(s)
    return (True, n) if -2 ** 31 <= n < 2 ** 31 else (False, 0)


def _float_try_parse(v: Optional[str]) -> Tuple[bool, float]:
    try:
        return True, float(v)
    except (TypeError, ValueError):
        return False, 0.0


def add_years(t: dt.datetime, years: int) -> dt.datetime:
    """DateTime.AddYears：2 月 29 日落到非闰年时取 28 日。"""
    try:
        return t.replace(year=t.year + years)
    except ValueError:
        return t.replace(year=t.year + years, day=28)


def get_age(birth: dt.datetime, test: dt.datetime) -> int:
    """CommonUtils.DateUtils.GetAge。"""
    later = birth.month > test.month or (birth.month == test.month and birth.day > test.day)
    return test.year - birth.year - (1 if later else 0)


def _total_seconds_int(end: Optional[dt.datetime], start: dt.datetime) -> int:
    """(int)(EndTime − StartTime).TotalSeconds；缺 EndTime 时原值为 DateTime.MinValue，差值越界。"""
    if end is None:
        return INT_MIN
    s = (end - start).total_seconds()
    return int(s) if -2 ** 31 <= s < 2 ** 31 else INT_MIN


# ---------------------------------------------------------------------------
# 读取循环（Rest / Stress 相同）
# ---------------------------------------------------------------------------

def read_header(path: str) -> EdanHeader:
    h = EdanHeader()
    r = XmlTextReader(path)
    r.read()                                                     # 原文循环前先 Read() 一次
    got_id = got_name = got_birth = got_gender = got_low = got_high = False
    while r.read() and not r.eof:
        if eq(r.name, "id") and not got_id:
            ext = r.get_attribute("extension")
            if ext is None:
                raise EdanParseError("第一个 <id> 没有 extension（原文 .Length 空引用，缺陷③）")
            h.patient_id = ext if len(ext) else r.get_attribute("root")
            got_id = True
        if eq(r.name, "componentOf"):
            node_type = r.node_type
            while node_type != END_ELEMENT or not eq(r.name, "componentOf"):
                if not r.read():
                    break
                node_type = r.node_type
                if eq(r.name, "subjectDemographicPerson") and (not (got_name and got_birth) or not got_gender):
                    while node_type != END_ELEMENT or not eq(r.name, "subjectDemographicPerson"):
                        if not r.read():
                            break
                        node_type = r.node_type
                        if eq(r.name, "name") and not got_name:
                            r.read()
                            h.first_name = r.value
                            got_name = True
                        if eq(r.name, "birthTime") and not got_birth:
                            t = _hl7_time(r.get_attribute("value"))
                            if t is not None:
                                h.birth_date = t
                            got_birth = True
                        if eq(r.name, "age") and not h.has_age:
                            ok, h.age = _int_try_parse(r.get_attribute("value"))
                            if ok:
                                h.has_age = True
                            else:
                                okf, f = _float_try_parse(r.get_attribute("value"))
                                if okf:
                                    h.age = int(f)
                                    h.has_age = True
                        if eq(r.name, "weight"):                     # 原文 flag9 从不置位
                            h.weight = _int_try_parse(r.get_attribute("value"))[1]
                        if eq(r.name, "height"):                     # 原文 flag8 从不置位
                            h.height = _int_try_parse(r.get_attribute("value"))[1]
                        if eq(r.name, "administrativeGenderCode") and not got_gender:
                            h.is_male = r.get_attribute("code") == "M"
                            got_gender = True
                if not eq(r.name, "activityTime") or (got_low and got_high):
                    continue
                while node_type != END_ELEMENT or not eq(r.name, "activityTime"):
                    if not r.read():
                        break
                    node_type = r.node_type
                    if eq(r.name, "low") and not got_low:
                        t = _hl7_time(r.get_attribute("value"))
                        if t is not None:
                            h.start_time = t
                        got_low = True
                    if eq(r.name, "high") and not got_high:
                        t = _hl7_time(r.get_attribute("value"))
                        if t is not None:
                            h.end_time = t
                        got_high = True
        if not eq(r.name, "component"):
            continue
        node_type = r.node_type
        while node_type != END_ELEMENT or not eq(r.name, "component"):
            if not r.read():
                break
            node_type = r.node_type
            if not eq(r.name, "series") or h.has_exercise:
                continue
            while node_type != END_ELEMENT or not eq(r.name, "series"):
                if not r.read():
                    break
                node_type = r.node_type
                if not eq(r.name, "effectiveTime") or h.has_exercise:
                    continue
                while node_type != END_ELEMENT or not eq(r.name, "effectiveTime"):
                    if not r.read():
                        break
                    node_type = r.node_type
                    if not eq(r.name, "exerciseTime") or h.has_exercise:
                        continue
                    v = r.get_attribute("value")
                    if v is not None and v.strip().find(" ") > 0:
                        parts = v.strip().split(" ")
                        ok0, a0 = _int_try_parse(parts[0])
                        ok1, a1 = _int_try_parse(parts[1]) if len(parts) > 1 else (False, 0)
                        if len(parts) > 1 and ok0 and ok1:
                            h.exercise = (a0, a1)
                    h.has_exercise = True
    return h


# ---------------------------------------------------------------------------
# 后处理
# ---------------------------------------------------------------------------

def _file_creation_time(path: str) -> dt.datetime:
    st = os.stat(path)
    return dt.datetime.fromtimestamp(getattr(st, "st_birthtime", st.st_ctime)).replace(microsecond=0)


def _common(h: EdanHeader, path: str):
    start = h.start_time or _file_creation_time(path)
    birth = add_years(start, -h.age) if h.has_age and h.age > 0 else h.birth_date
    return start, birth


def finish_rest(h: EdanHeader, path: str) -> TestMeta:
    """EdanMetaData.Parse 的尾部：exerciseTime 第 1 个数 > 0 时按运动处理，并平移 StartTimeInFile。"""
    start, birth = _common(h, path)
    if h.has_exercise and h.exercise is not None and h.exercise[0] > 0:
        a0, a1 = h.exercise
        sif = max(0, a0 - REST_TIME)
        return TestMeta("Stress", start + dt.timedelta(seconds=sif), h.end_time, a0 - sif, a1 - sif, sif,
                        birth, h.is_male, h.weight, h.height, h.start_time is None, h.patient_id, h.first_name)
    return TestMeta("Rest", start, h.end_time, 0, _total_seconds_int(h.end_time, start), 0,
                    birth, h.is_male, h.weight, h.height, h.start_time is None, h.patient_id, h.first_name)


def finish_stress(h: EdanHeader, path: str) -> TestMeta:
    """EdanMetaDataParser.Parse 的尾部：不平移（StartTimeInFile 恒 0）；StartStress ≤ 0 时改判 Rest。"""
    start, birth = _common(h, path)
    if h.has_exercise and h.exercise is not None:
        a0, a1 = h.exercise
    else:
        a0, a1 = 0, _total_seconds_int(h.end_time, start)
    return TestMeta("Stress" if a0 > 0 else "Rest", start, h.end_time, a0, a1, 0,
                    birth, h.is_male, h.weight, h.height, h.start_time is None, h.patient_id, h.first_name)


def parse(path: str, app: str) -> TestMeta:
    """app：读这份 XML 的原软件，'Rest'（Analyzer Rest）或 'Stress'（Analyzer Stress）。"""
    h = read_header(path)
    return finish_rest(h, path) if app == "Rest" else finish_stress(h, path)


def is_edan_file(path: str) -> bool:
    """EdanMetaData.IsEdanFile：第一个元素名（不分大小写）是 AnnotatedECG。"""
    import xml.parsers.expat

    first = []

    def start(name, _attrs):
        first.append(name)
        raise StopIteration

    p = xml.parsers.expat.ParserCreate()
    p.StartElementHandler = start
    try:
        with open(path, "rb") as fh:
            while not first:
                chunk = fh.read(65536)
                if not chunk:
                    break
                p.Parse(chunk, False)
    except StopIteration:
        pass
    except xml.parsers.expat.ExpatError:
        return False
    return bool(first) and first[0].upper() == "ANNOTATEDECG"
