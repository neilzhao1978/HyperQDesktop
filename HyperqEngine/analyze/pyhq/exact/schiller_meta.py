"""pyhq.exact.schiller_meta — 原软件读 Schiller EDI 元数据 XML（Rest：HyperQAnalysisRest/TestMetaData.Parse，§M91）

逐句照抄 XmlTextReader 写法（读取器见 xmltext.py），结果用 edan_meta.TestMeta 表示，下游与 Edan 共用。
原样保留的行为：
- 元素名一律 ToUpper 后比较；
- Rest 版从不设置 StartStress / StartRecovery（默认 0），所以 StartTimeInFile 恒为 0；
- EndTime = StartTime + 最后一个 EVENT 的 OFFSET（毫秒，int 除以 1000）；
- BIRTHDATE 只有 yyyyMMdd；年龄由 DateUtils.GetAge(BirthDate, StartTime) 得到；
- 体重单位不是 KG 时 ÷ 2.2046225；身高不是 CM 时 ×100 ÷ 3.28084。
"""

from __future__ import annotations

import datetime as dt
from dataclasses import dataclass, field
from typing import List, Optional

import numpy as np

from pyhq.exact.edan_meta import REST_TIME, TestMeta, _int_try_parse
from pyhq.exact.xmltext import ELEMENT, END_ELEMENT, XmlTextReader

DATETIME_MIN = dt.datetime(1, 1, 1)


def _up(r: XmlTextReader) -> str:
    return r.name.upper()


def parse_datetime(date: str, time: str) -> dt.datetime:
    """TestMetaData.ParseDateTime：date 为 yyyyMMdd；time 取前 6 位 HHmmss 逐段加上。"""
    result = DATETIME_MIN
    if date != "":
        try:
            result = dt.datetime.strptime(date, "%Y%m%d") if len(date) == 8 and date.isdigit() else DATETIME_MIN
        except ValueError:
            pass
    if time != "":
        ok = [_int_try_parse(time[i:i + 2]) for i in (0, 2, 4)]
        if all(o for o, _ in ok):
            h, m, s = (v for _, v in ok)
            result = result + dt.timedelta(hours=h, minutes=m, seconds=s)
    return result


def _float_try_parse(text: str):
    try:
        return True, float(np.float32(float(text)))
    except (TypeError, ValueError):
        return False, 0.0


def get_weight(text: str, unit: str) -> float:
    ok, v = _float_try_parse(text)
    if not ok:
        return 0.0
    return v if unit.upper() == "KG" else float(np.float32(v) / np.float32(2.2046225))


def get_height(text: str, unit: str) -> float:
    ok, v = _float_try_parse(text)
    if not ok:
        return 0.0
    return v if unit.upper() == "CM" else float(np.float32(float(np.float32(v) * np.float32(100.0)) / 3.28084))


@dataclass
class _State:
    """C# 里 _testInfo / _patientInfo 被写到的字段。"""
    start_time: dt.datetime = DATETIME_MIN
    end_time: dt.datetime = DATETIME_MIN
    test_type: str = "Rest"
    birth_date: Optional[dt.datetime] = None
    is_male: bool = False
    weight: float = 0.0
    height: float = 0.0
    ecg_data_file: Optional[str] = None
    patient_id: Optional[str] = None
    first_name: Optional[str] = None
    last_name: Optional[str] = None
    offsets: List[int] = field(default_factory=list)


# ---------------------------------------------------------------------------
# ParsePatientInfo
# ---------------------------------------------------------------------------

def _read_value_until(r: XmlTextReader, stop: str, target: str) -> Optional[str]:
    """`while (!Name==stop && !Name==target) Read();` 之后若停在 target，再 Read 一次取 Value。"""
    while _up(r) != stop and _up(r) != target:
        if not r.read():
            return None
    if _up(r) == target:
        r.read()
        return r.value
    return None


def parse_patient_info(r: XmlTextReader, s: _State) -> None:
    node_type = r.node_type
    while (node_type != END_ELEMENT or _up(r) != "PATDATA") and not r.eof:
        if not r.read():
            break
        node_type = r.node_type
        if node_type != ELEMENT:
            continue
        name = _up(r)
        if name in ("ID", "LASTNAME", "FIRSTNAME"):
            r.read()                                         # 只搬运进 PatientInfo，不参与计算
            if name == "ID":
                s.patient_id = r.value
            elif name == "LASTNAME":
                s.last_name = r.value
            else:
                s.first_name = r.value
        if name == "BIRTHDATE":
            r.read()
            t = parse_datetime(r.value, "")
            if t != DATETIME_MIN:
                s.birth_date = t
        if name == "GENDER":
            r.read()
            s.is_male = r.value != "FEMALE"
        if name == "WEIGHT":
            r.read()
            value = _read_value_until(r, "WEIGHT", "VALUE")
            if value is not None:
                unit = _read_value_until(r, "WEIGHT", "UNIT") or ""
                s.weight = get_weight(value, unit)
        if _up(r) != "HEIGHT":
            continue
        r.read()
        value = _read_value_until(r, "HEIGHT", "VALUE")
        if value is not None:
            unit = _read_value_until(r, "HEIGHT", "UNIT") or ""
            s.height = get_height(value, unit)


# ---------------------------------------------------------------------------
# ParseTestInfo（只保留写到 _testInfo 的部分；ClinicInfo 仅界面使用，不移植）
# ---------------------------------------------------------------------------

def parse_test_info(r: XmlTextReader, s: _State) -> None:
    date = time = ""
    s.test_type = "Rest"
    r.read()
    node_type = r.node_type
    while (_up(r) != "DATE" or node_type == END_ELEMENT) and (_up(r) != "STARTDATETIME" or node_type != END_ELEMENT or r.eof):
        if not r.read():
            return
    if _up(r) == "DATE" and node_type != END_ELEMENT:       # node_type 未在上面的循环里更新（原文如此）
        r.read()
        date = r.value
        r.read()
        node_type = r.node_type
        while ((_up(r) != "TIME" or node_type == END_ELEMENT) and (_up(r) != "STARTDATETIME" or node_type != END_ELEMENT)
               and (_up(r) != "EXAMDESCRIPT" or node_type != END_ELEMENT) and not r.eof):
            r.read()
            node_type = r.node_type
        if _up(r) == "TIME" and node_type != END_ELEMENT:
            r.read()
            node_type = r.node_type
            time = r.value
        t = parse_datetime(date, time)
        if t != DATETIME_MIN:
            s.start_time = t
    while ((_up(r) != "LOCATION" or node_type == END_ELEMENT) and not r.eof
           and (_up(r) != "IDU" or node_type == END_ELEMENT) and (_up(r) != "EXAMDESCRIPT" or node_type != END_ELEMENT)):
        r.read()
        if r.value == "EXERCISE_ECG":
            s.test_type = "Stress"
        node_type = r.node_type


# ---------------------------------------------------------------------------
# ParseTestData：EVENT 的 OFFSET 与波形文件名
# ---------------------------------------------------------------------------

def parse_test_data(r: XmlTextReader, s: _State) -> None:
    node_type = r.node_type
    while not r.eof and (_up(r) != "EVENTDATA" or node_type != END_ELEMENT):
        offset = 0
        found = True
        while _up(r) != "EVENT" or node_type == END_ELEMENT:
            if not r.read():
                return
            node_type = r.node_type
            if _up(r) == "EVENTDATA" and node_type == END_ELEMENT:
                found = False
                break
        if not found:
            continue
        while _up(r) != "EVENT" or node_type != END_ELEMENT:
            if node_type != END_ELEMENT and _up(r) == "OFFSET":
                r.read()
                ok, v = _int_try_parse(r.value)
                offset = int(v / 1000) if ok else 0               # C# int 除法向零截断
            if node_type != END_ELEMENT and _up(r) == "WAVEDATA":
                while node_type != END_ELEMENT or _up(r) != "WAVEDATA":
                    r.read()
                    node_type = r.node_type
                    if node_type != END_ELEMENT and _up(r) == "EXTERNALREFERENCES":
                        r.read()
                        node_type = r.node_type
                        if r.value:
                            s.ecg_data_file = r.value
            if _up(r) == "EVENTDATA" and node_type == END_ELEMENT:
                break
            if not r.read():
                break
            node_type = r.node_type
        s.offsets.append(offset)


# ---------------------------------------------------------------------------
# Parse
# ---------------------------------------------------------------------------

def parse(path: str) -> TestMeta:
    r = XmlTextReader(path)
    s = _State()
    r.read()
    while r.read() and not r.eof:
        if _up(r) == "PATDATA":
            parse_patient_info(r, s)
        if _up(r) == "EXAMDESCRIPT" and r.node_type != END_ELEMENT:
            parse_test_info(r, s)
        if _up(r) == "EVENTDATA" and r.node_type != END_ELEMENT:
            parse_test_data(r, s)
            # 尾部：StartStress 恒 0 → StartTimeInFile = max(0, 0 − 150) = 0
            sif = max(0, 0 - REST_TIME)
            s.end_time = s.start_time + dt.timedelta(seconds=s.offsets[-1] - sif)
    return TestMeta(s.test_type, s.start_time, s.end_time, 0, 0, 0, s.birth_date, s.is_male,
                    s.weight, s.height, False, s.patient_id, s.first_name, s.last_name)
