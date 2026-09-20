#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
智业集成平台 互联互通 v2.4 桩服务（仅用标准库，Python 3.8+）。

模拟平台唯一的 SOAP 方法  string CallInterface(string msgHeader, string msgBody)，
按 msgHeader/root/serverName 分发到各业务，返回符合说明书结构的应答，
用来在没有真实平台的情况下联调 ZoeHisConnector。

用法：
    python zoe_platform_stub.py
    python zoe_platform_stub.py --port 8883 --certificate ABC123 --save-dir ./msgs
    python zoe_platform_stub.py --fail SendEcgReport,CheckStatusInfoUpdate   # 让这些 action 返回失败
    python zoe_platform_stub.py --delay 2                                    # 每次响应延迟 2 秒

ZoeHisConnector 侧 appsettings.json / 接口配置：
    ServiceUrl        http://127.0.0.1:8883/UNITY2/CommonEntranceWs
    MethodName        CallInterface
    ServiceNamespace  http://tempuri.org/   （桩不校验，照请求里的命名空间回）
    SoapVersion       1.1 或 1.2 都支持
    Certificate       与 --certificate 一致；桩不带 --certificate 时不校验

浏览器打开 http://127.0.0.1:8883/ 可看到桩收到的请求与当前状态。
"""

import argparse
import datetime as dt
import json
import os
import re
import sys
import threading
import time
import uuid
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import urlparse
from xml.etree import ElementTree as ET
from xml.sax.saxutils import escape

# ---------------------------------------------------------------------------
# 常量（与 ZoeHisConnector/Interop/InteropConstants.cs 保持一致）
# ---------------------------------------------------------------------------

V3 = "urn:hl7-org:v3"
XSI = "http://www.w3.org/2001/XMLSchema-instance"

OID = {
    "MessageId": "2.16.156.10011.2.5.1.1",
    "InteractionId": "2.16.156.10011.2.5.1.2",
    "DeviceId": "2.16.156.10011.2.5.1.3",
    "PatientId": "2.16.156.10011.2.5.1.4",
    "DomainId": "2.16.156.10011.2.5.1.5",
    "EncounterTimes": "2.16.156.10011.2.5.1.8",
    "EncounterNo": "2.16.156.10011.2.5.1.9",
    "DiagnosisCategory": "2.16.156.10011.2.5.1.10",
    "AppointSortNo": "2.16.156.10011.2.5.1.11",
    "ExamStatus": "2.16.156.10011.2.5.1.12",
    "IdCardNo": "2.16.156.10011.1.3",
    "ProviderNo": "2.16.156.10011.1.4",
    "OutpatientNo": "2.16.156.10011.1.11",
    "InpatientNo": "2.16.156.10011.1.12",
    "ApplyNo": "2.16.156.10011.1.24",
    "DeptCode": "2.16.156.10011.1.26",
    "OrderId": "2.16.156.10011.1.28",
    "PatientType": "2.16.156.10011.2.3.1.271",
    "Gender": "2.16.156.10011.2.3.3.4",
    "Disease": "2.16.156.10011.2.3.3.11",
    "ProviderTitle": "2.16.156.10011.2.3.1.209",
    "OrgCategory": "2.16.156.10011.2.3.2.62",
    "IdType": "2.16.156.10011.2.3.1.1",
}

HL7_ACTIONS = {
    "OrganizationInfoQuery", "ProviderInfoQuery",
    "CheckAppInfoAdd", "CheckAppInfoUpdate", "CheckAppInfoQuery",
    "CheckAppointStatusInfoAdd", "CheckAppointStatusInfoUpdate", "CheckAppointStatusInfoQuery",
    "CheckStatusInfoUpdate", "CheckStatusInfoQuery",
}

FLAT_ACTIONS = {
    "GetClinicItemDict",
    "SendRisReport", "SendUisReport", "SendEssReport", "SendEcgReport",
    "SendRisCriticalValue", "SendUisCriticalValue", "SendEssCriticalValue", "SendEcgCriticalValue",
    "ResponseRisCriticalValue", "ResponseUisCriticalValue", "ResponseEssCriticalValue", "ResponseEcgCriticalValue",
}


def now_ts() -> str:
    return dt.datetime.now().strftime("%Y%m%d%H%M%S")


def ts(d: dt.datetime) -> str:
    return d.strftime("%Y%m%d%H%M%S")


def x(v) -> str:
    """XML 属性/文本转义。"""
    return escape("" if v is None else str(v), {'"': "&quot;"})


# ---------------------------------------------------------------------------
# 命名空间无关的 XML 读取
# ---------------------------------------------------------------------------

def strip_ns(root: ET.Element) -> ET.Element:
    for el in root.iter():
        if isinstance(el.tag, str) and "}" in el.tag:
            el.tag = el.tag.split("}", 1)[1]
    return root


def parse_xml(text: str):
    text = (text or "").strip()
    if not text:
        return None
    text = re.sub(r"^<\?xml[^>]*\?>", "", text).strip()
    try:
        return strip_ns(ET.fromstring(text))
    except ET.ParseError as ex:
        raise ValueError(f"XML 解析失败：{ex}")


def child(el, name):
    if el is None:
        return None
    for c in el:
        if c.tag == name:
            return c
    return None


def path(el, *names):
    for n in names:
        el = child(el, n)
        if el is None:
            return None
    return el


def find(el, name):
    if el is None:
        return None
    for c in el.iter():
        if c is not el and c.tag == name:
            return c
    return None


def findall(el, name):
    if el is None:
        return []
    return [c for c in el.iter() if c is not el and c.tag == name]


def attr(el, name, default=""):
    return el.get(name, default) if el is not None else default


def text(el, name, default=""):
    c = find(el, name)
    return (c.text or "").strip() if c is not None and c.text else default


def ext_by_root(container, root_oid):
    """<id><item root=.. extension=../></id>  或  <id root=.. extension=..>"""
    if container is None:
        return ""
    if container.get("root") == root_oid:
        return container.get("extension", "")
    for item in findall(container, "item"):
        if item.get("root") == root_oid:
            return item.get("extension", "")
    return ""


# ---------------------------------------------------------------------------
# 内存状态 + 种子数据
# ---------------------------------------------------------------------------

class State:
    def __init__(self):
        self.lock = threading.Lock()
        self.applies = {}        # applyNo -> dict
        self.statuses = {}       # applyNo -> list[dict]
        self.appointments = {}   # appointNo -> dict
        self.reports = []        # dicts
        self.critical_values = []
        self.responses = []
        self.log = []            # 最近 200 条请求摘要
        self.seed()

    def seed(self):
        today = dt.datetime.now().replace(microsecond=0)
        seeds = [
            dict(applyNo="A2026091701", orderId="O2026091701", patientId="P0001", domainId="HIS",
                 outpatientNo="MZ0001", inpatientNo="", encounterNo="E0001", encounterTimes="1",
                 visitTypeCode="1", visitTypeName="门诊", name="张三", gender="1", genderName="男",
                 birth="19800512", age="46岁", idCard="430100198005120011", phone="13800000001",
                 addr="长沙市岳麓区", deptId="1001", deptName="心血管内科门诊", wardId="", wardName="",
                 bedId="", bedNo="", roomId="", roomNo="",
                 authorCode="D2001", authorName="赵医生", applyDeptCode="1001", applyDeptName="心血管内科门诊",
                 orderTime=today - dt.timedelta(hours=2), priority="0", priorityName="普通",
                 itemCode="ECG005", itemName="心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", methodCode="03", methodName="运动负荷",
                 examTypeCode="ECG", examTypeName="心电检查", bodyPartCode="CHEST", bodyPartName="胸部",
                 execDeptCode="3201", execDeptName="心电图室", charges="360",
                 history="高血压病史 5 年", complaint="胸闷 2 天", physical="BP 150/95mmHg",
                 impression="冠心病待排", notice="无", dxCode="I10", dxName="原发性高血压"),
            dict(applyNo="A2026091702", orderId="O2026091702", patientId="P0002", domainId="HIS",
                 outpatientNo="", inpatientNo="ZY0002", encounterNo="E0002", encounterTimes="3",
                 visitTypeCode="2", visitTypeName="住院", name="李四", gender="2", genderName="女",
                 birth="19651130", age="60岁", idCard="430100196511300022", phone="13800000002",
                 addr="长沙市天心区", deptId="2001", deptName="心血管内科", wardId="W201", wardName="心内一病区",
                 bedId="B2015", bedNo="15床", roomId="R201", roomNo="201",
                 authorCode="D2002", authorName="钱医生", applyDeptCode="2001", applyDeptName="心血管内科",
                 orderTime=today - dt.timedelta(days=1, hours=3), priority="1", priorityName="紧急",
                 itemCode="ECG002", itemName="床边心电图", methodCode="02", methodName="床边",
                 examTypeCode="ECG", examTypeName="心电检查", bodyPartCode="CHEST", bodyPartName="胸部",
                 execDeptCode="3201", execDeptName="心电图室", charges="45",
                 history="糖尿病 10 年", complaint="心悸", physical="HR 110 次/分",
                 impression="心律失常", notice="床边执行", dxCode="I49.9", dxName="心律失常"),
            dict(applyNo="A2026091003", orderId="O2026091003", patientId="P0003", domainId="HIS",
                 outpatientNo="", inpatientNo="", encounterNo="TJ0003", encounterTimes="1",
                 visitTypeCode="3", visitTypeName="体检", name="王五", gender="1", genderName="男",
                 birth="19900101", age="36岁", idCard="430100199001010033", phone="13800000003",
                 addr="长沙市雨花区", deptId="5001", deptName="体检中心", wardId="", wardName="",
                 bedId="", bedNo="", roomId="", roomNo="",
                 authorCode="D5001", authorName="孙医生", applyDeptCode="5001", applyDeptName="体检中心",
                 orderTime=today - dt.timedelta(days=7), priority="0", priorityName="普通",
                 itemCode="ECG005", itemName="心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", methodCode="03", methodName="运动负荷",
                 examTypeCode="ECG", examTypeName="心电检查", bodyPartCode="CHEST", bodyPartName="胸部",
                 execDeptCode="3201", execDeptName="心电图室", charges="360",
                 history="", complaint="健康体检", physical="", impression="", notice="",
                 dxCode="", dxName=""),
        ]

        # 再补一批，让"只看最近 1 天"也能看到多条：今天 6 条、昨天 2 条、三天前 1 条。
        extra = [
            # (序号, 距今小时, 姓名, 性别, 出生, 年龄, 就诊类型, 项目代码, 项目名称, 紧急, 诊断代码, 诊断名称)
            (11, 1,  "陈小明", "1", "20120315", "14岁", "1", "ECG005", "心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", "0", "R00.0", "心动过速"),
            (12, 3,  "刘芳",   "2", "19880822", "38岁", "1", "ECG005", "心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", "0", "I10",   "原发性高血压"),
            (13, 4,  "赵国强", "1", "19551002", "70岁", "2", "ECG002", "床边心电图",         "1", "I21.9", "急性心肌梗死"),
            (14, 6,  "孙丽",   "2", "19761130", "49岁", "3", "ECG005", "心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", "0", "",      ""),
            (15, 8,  "周伟",   "1", "19930105", "33岁", "1", "ECG005", "心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", "0", "I49.9", "心律失常"),
            (16, 10, "吴桂英", "2", "19480720", "78岁", "2", "ECG002", "床边心电图",         "0", "I50.9", "心力衰竭"),
            (17, 27, "郑涛",   "1", "20010412", "25岁", "3", "ECG004", "运动负荷心电图",     "0", "",      ""),
            (18, 30, "何秀兰", "2", "19620908", "64岁", "1", "ECG005", "心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", "0", "I25.1", "冠心病"),
            (19, 72, "林建国", "1", "19700226", "56岁", "2", "ECG001", "常规十二导联心电图", "0", "E11.9", "2型糖尿病"),
        ]
        for n, hours, name, sex, birth, age, vt, code, item, urgent, dx, dxname in extra:
            base = dict(seeds[{"1": 0, "2": 1, "3": 2}[vt]])   # 按就诊类型套用门诊 / 住院 / 体检模板
            t = today - dt.timedelta(hours=hours)
            base.update(
                applyNo=f"A20260917{n:02d}", orderId=f"O20260917{n:02d}", patientId=f"P{n:04d}",
                outpatientNo=f"MZ{n:04d}" if vt == "1" else "", inpatientNo=f"ZY{n:04d}" if vt == "2" else "",
                encounterNo=(f"E{n:04d}" if vt != "3" else f"TJ{n:04d}"), name=name, gender=sex,
                genderName="男" if sex == "1" else "女", birth=birth, age=age,
                idCard=f"4301001{birth}{n:04d}"[:18], phone=f"1380000{n:04d}",
                orderTime=t, priority=urgent, priorityName="紧急" if urgent == "1" else "普通",
                itemCode=code, itemName=item, dxCode=dx, dxName=dxname,
                bedNo=f"{n}床" if vt == "2" else "", bedId=f"B{n:03d}" if vt == "2" else "")
            seeds.append(base)

        for s in seeds:
            self.applies[s["applyNo"]] = s
            self.appointments["AP" + s["applyNo"][1:]] = dict(
                appointNo="AP" + s["applyNo"][1:], applyNo=s["applyNo"], orderId=s["orderId"],
                sortNo="1", time=s["orderTime"] + dt.timedelta(hours=1), deviceCode="ECG-01",
                deviceName="心电图机 1 号", appointerCode="D3201", appointerName="周技师", apply=s)

    def add_log(self, entry):
        with self.lock:
            self.log.append(entry)
            del self.log[:-200]


DICT_ITEMS = [
    dict(itemCode="ECG001", classCode="02", itemName="常规十二导联心电图", itemSpec="次", itemSpecUnit="次",
         itemPrice="35.00", unitName="次", spellCode="CGSEDLXDT", wbzxCode="MAEQ"),
    dict(itemCode="ECG002", classCode="02", itemName="床边心电图", itemSpec="次", itemSpecUnit="次",
         itemPrice="45.00", unitName="次", spellCode="CBXDT", wbzxCode="YDXD"),
    dict(itemCode="ECG003", classCode="02", itemName="动态心电图（Holter）", itemSpec="24小时", itemSpecUnit="次",
         itemPrice="180.00", unitName="次", spellCode="DTXDT", wbzxCode="NDXD"),
    dict(itemCode="ECG004", classCode="02", itemName="运动负荷心电图", itemSpec="次", itemSpecUnit="次",
         itemPrice="260.00", unitName="次", spellCode="YDFHXDT", wbzxCode="FTXD"),
    dict(itemCode="ECG005", classCode="02", itemName="心电图踏车负荷试验(运动负荷下高频QRS波检查收取)", itemSpec="次", itemSpecUnit="次",
         itemPrice="360.00", unitName="次", spellCode="XDTTCFHSY", wbzxCode="NJTX"),
]

ORGS = [
    dict(id="1001", name="心血管内科门诊", category="01", categoryName="临床科室", addr="门诊楼 3 楼", tel="0731-80000001"),
    dict(id="2001", name="心血管内科", category="01", categoryName="临床科室", addr="住院楼 6 楼", tel="0731-80000002"),
    dict(id="3201", name="心电图室", category="02", categoryName="医技科室", addr="门诊楼 2 楼", tel="0731-80000003"),
    dict(id="5001", name="体检中心", category="03", categoryName="其他", addr="体检楼 1 楼", tel="0731-80000005"),
]

PROVIDERS = [
    dict(id="D2001", name="赵医生", title="231", titleName="主治医师", gender="1", genderName="男",
         birth="19800101", idCard="430100198001010001", dept="1001", deptName="心血管内科门诊", tel="13900000001"),
    dict(id="D2002", name="钱医生", title="232", titleName="副主任医师", gender="2", genderName="女",
         birth="19750505", idCard="430100197505050002", dept="2001", deptName="心血管内科", tel="13900000002"),
    dict(id="D1001", name="李医生", title="231", titleName="主治医师", gender="1", genderName="男",
         birth="19850707", idCard="430100198507070003", dept="3201", deptName="心电图室", tel="13900000003"),
    dict(id="D1002", name="王主任", title="233", titleName="主任医师", gender="1", genderName="男",
         birth="19700303", idCard="430100197003030004", dept="3201", deptName="心电图室", tel="13900000004"),
    dict(id="D3201", name="周技师", title="241", titleName="技师", gender="2", genderName="女",
         birth="19920909", idCard="430100199209090005", dept="3201", deptName="心电图室", tel="13900000005"),
]


# ---------------------------------------------------------------------------
# HL7 v3 应答构造
# ---------------------------------------------------------------------------

def hl7_header(msg_name: str, req, opts) -> str:
    req_id = attr(child(req, "id"), "extension") if req is not None else ""
    sender = attr(find(path(req, "sender"), "item"), "extension", "HYPERQ") if req is not None else "HYPERQ"
    return f"""  <id root="{OID['MessageId']}" extension="{uuid.uuid4().hex}"/>
  <creationTime value="{now_ts()}"/>
  <interactionId root="{OID['InteractionId']}" extension="{msg_name}"/>
  <processingCode code="P"/>
  <processingModeCode/>
  <acceptAckCode code="AL"/>
  <receiver typeCode="RCV">
    <device classCode="DEV" determinerCode="INSTANCE">
      <id><item root="{OID['DeviceId']}" extension="{x(sender)}"/></id>
    </device>
  </receiver>
  <sender typeCode="SND">
    <device classCode="DEV" determinerCode="INSTANCE">
      <id><item root="{OID['DeviceId']}" extension="{x(opts.receiver_id)}"/></id>
    </device>
  </sender>
  <acknowledgement typeCode="AA">
    <targetMessage><id root="{OID['MessageId']}" extension="{x(req_id)}"/></targetMessage>
  </acknowledgement>
"""


def hl7_ack(req, opts, ok=True, detail="") -> str:
    req_id = attr(child(req, "id"), "extension") if req is not None else ""
    type_code = "AA" if ok else "AE"
    detail_xml = f"""
    <acknowledgementDetail typeCode="E">
      <text value="{x(detail)}"/>
    </acknowledgementDetail>""" if detail else ""
    return f"""<?xml version="1.0" encoding="utf-8"?>
<MCCI_IN000002UV01 ITSVersion="XML_1.0" xmlns="{V3}" xmlns:xsi="{XSI}">
  <id root="{OID['MessageId']}" extension="{uuid.uuid4().hex}"/>
  <creationTime value="{now_ts()}"/>
  <interactionId root="{OID['InteractionId']}" extension="MCCI_IN000002UV01"/>
  <processingCode code="P"/>
  <processingModeCode/>
  <acceptAckCode code="NE"/>
  <receiver typeCode="RCV">
    <device classCode="DEV" determinerCode="INSTANCE">
      <id><item root="{OID['DeviceId']}" extension="HYPERQ"/></id>
    </device>
  </receiver>
  <sender typeCode="SND">
    <device classCode="DEV" determinerCode="INSTANCE">
      <id><item root="{OID['DeviceId']}" extension="{x(opts.receiver_id)}"/></id>
    </device>
  </sender>
  <acknowledgement typeCode="{type_code}">
    <targetMessage><id root="{OID['MessageId']}" extension="{x(req_id)}"/></targetMessage>{detail_xml}
  </acknowledgement>
</MCCI_IN000002UV01>"""


def name_xml(tag, value) -> str:
    return f'<{tag} xsi:type="BAG_EN"><item><part value="{x(value)}"/></item></{tag}>'


def code_xml(tag, code, name, system=None) -> str:
    cs = f' codeSystem="{system}"' if system else ""
    return f'<{tag} code="{x(code)}"{cs}><displayName value="{x(name)}"/></{tag}>'


def encounter_xml(a: dict) -> str:
    bed_ids = f'<id><item extension="{x(a["bedId"])}"/></id>' if a["bedId"] else "<id/>"
    dx = ""
    if a.get("dxCode"):
        dx = f"""
            <pertinentInformation1 typeCode="PERT">
              <observationDx classCode="OBS" moodCode="EVN">
                {code_xml("code", "1", "门诊诊断", OID["DiagnosisCategory"])}
                <effectiveTime><any value="{ts(a["orderTime"])}"/></effectiveTime>
                <value xsi:type="CD" code="{x(a["dxCode"])}" codeSystem="{OID["Disease"]}">
                  <displayName value="{x(a["dxName"])}"/>
                  <originalText value="{x(a["complaint"])}"/>
                </value>
              </observationDx>
            </pertinentInformation1>"""
    return f"""
          <componentOf1 contextConductionInd="false" typeCode="COMP">
            <encounter classCode="ENC" moodCode="EVN">
              <id>
                <item root="{OID['EncounterTimes']}" extension="{x(a['encounterTimes'])}"/>
                <item root="{OID['EncounterNo']}" extension="{x(a['encounterNo'])}"/>
              </id>
              {code_xml("code", a["visitTypeCode"], a["visitTypeName"], OID["PatientType"])}
              <statusCode code="active"/>
              <subject typeCode="SBJ">
                <patient classCode="PAT">
                  <id>
                    <item root="{OID['DomainId']}" extension="{x(a['domainId'])}"/>
                    <item root="{OID['PatientId']}" extension="{x(a['patientId'])}"/>
                    <item root="{OID['OutpatientNo']}" extension="{x(a['outpatientNo'])}"/>
                    <item root="{OID['InpatientNo']}" extension="{x(a['inpatientNo'])}"/>
                  </id>
                  <patientPerson classCode="PSN" determinerCode="INSTANCE">
                    <id><item root="{OID['IdCardNo']}" extension="{x(a['idCard'])}"/></id>
                    {name_xml("name", a["name"])}
                    <telecom xsi:type="BAG_TEL"><item value="{x(a['phone'])}"/></telecom>
                    {code_xml("administrativeGenderCode", a["gender"], a["genderName"], OID["Gender"])}
                    <birthTime value="{x(a['birth'])}"><originalText value="{x(a['age'])}"/></birthTime>
                    <addr xsi:type="BAG_AD"><item><part value="{x(a['addr'])}"/></item></addr>
                  </patientPerson>
                </patient>
              </subject>
              <location typeCode="LOC">
                <serviceDeliveryLocation classCode="SDLOC">
                  <location classCode="PLC" determinerCode="INSTANCE">
                    {bed_ids}
                    {name_xml("name", a["bedNo"])}
                    <asLocatedEntityPartOf classCode="LOCE">
                      <location classCode="PLC" determinerCode="INSTANCE">
                        <id><item extension="{x(a['roomId'])}"/></id>
                        {name_xml("name", a["roomNo"])}
                      </location>
                    </asLocatedEntityPartOf>
                  </location>
                  <serviceProviderOrganization classCode="ORG" determinerCode="INSTANCE">
                    <id><item root="{OID['DeptCode']}" extension="{x(a['deptId'])}"/></id>
                    {name_xml("name", a["deptName"])}
                    <asOrganizationPartOf classCode="PART">
                      <wholeOrganization classCode="ORG" determinerCode="INSTANCE">
                        <id><item root="{OID['DeptCode']}" extension="{x(a['wardId'])}"/></id>
                        {name_xml("name", a["wardName"])}
                      </wholeOrganization>
                    </asOrganizationPartOf>
                  </serviceProviderOrganization>
                </serviceDeliveryLocation>
              </location>{dx}
            </encounter>
          </componentOf1>"""


def apply_xml(a: dict) -> str:
    t = a["orderTime"]
    return f"""
    <subject typeCode="SUBJ">
      <observationRequest classCode="OBS" moodCode="RQO">
        <id><item root="{OID['ApplyNo']}" extension="{x(a['applyNo'])}"/></id>
        <charges><item value="{x(a['charges'])}"/></charges>
        <text value="{x(a['itemName'])}"/>
        <effectiveTime xsi:type="IVL_TS">
          <low value="{ts(t)}"/>
          <high value="{ts(t + dt.timedelta(days=7))}"/>
        </effectiveTime>
        {code_xml("priorityCode", a["priority"], a["priorityName"])}
        <author typeCode="AUT">
          <time value="{ts(t)}"/>
          <assignedEntity classCode="ASSIGNED">
            <id><item root="{OID['ProviderNo']}" extension="{x(a['authorCode'])}"/></id>
            <assignedPerson classCode="PSN" determinerCode="INSTANCE">{name_xml("name", a["authorName"])}</assignedPerson>
            <representedOrganization classCode="ORG" determinerCode="INSTANCE">
              <id><item root="{OID['DeptCode']}" extension="{x(a['applyDeptCode'])}"/></id>
              {name_xml("name", a["applyDeptName"])}
            </representedOrganization>
          </assignedEntity>
        </author>
        <component2 typeCode="COMP">
          <observationRequest classCode="OBS" moodCode="RQO">
            <id><item root="{OID['OrderId']}" extension="{x(a['orderId'])}"/></id>
            {code_xml("code", a["itemCode"], a["itemName"])}
            <methodCode>
              <item code="{x(a['methodCode'])}"><displayName value="{x(a['methodName'])}"/></item>
              <item code="{x(a['examTypeCode'])}"><displayName value="{x(a['examTypeName'])}"/></item>
            </methodCode>
            <targetSiteCode><item code="{x(a['bodyPartCode'])}"><displayName value="{x(a['bodyPartName'])}"/></item></targetSiteCode>
            <location typeCode="LOC">
              <time><any value="{ts(t + dt.timedelta(hours=1))}"/></time>
              <serviceDeliveryLocation classCode="SDLOC">
                <serviceProviderOrganization classCode="ORG" determinerCode="INSTANCE">
                  <id><item root="{OID['DeptCode']}" extension="{x(a['execDeptCode'])}"/></id>
                  {name_xml("name", a["execDeptName"])}
                </serviceProviderOrganization>
              </serviceDeliveryLocation>
            </location>
          </observationRequest>
        </component2>
        <subjectOf6 typeCode="SUBJ">
          <annotation classCode="OBS" moodCode="EVN"><text value="{x(a['notice'])}"/></annotation>
        </subjectOf6>
        <pertinentInformation typeCode="PERT">
          <organizer classCode="CATEGORY" moodCode="EVN">
            <component><observation classCode="OBS" moodCode="EVN"><code code="16"/><value value="{x(a['history'])}"/></observation></component>
            <component><observation classCode="OBS" moodCode="EVN"><code code="25"/><value value="{x(a['complaint'])}"/></observation></component>
            <component><observation classCode="OBS" moodCode="EVN"><code code="26"/><value value="{x(a['physical'])}"/></observation></component>
            <component><observation classCode="OBS" moodCode="EVN"><code code="27"/><value value="{x(a['impression'])}"/></observation></component>
            <component><observation classCode="OBS" moodCode="EVN"><code code="05"/><value value="{x(a['notice'])}"/></observation></component>
          </organizer>
        </pertinentInformation>{encounter_xml(a)}
      </observationRequest>
    </subject>"""


def query_response(msg_name: str, req, opts, body: str) -> str:
    return f"""<?xml version="1.0" encoding="utf-8"?>
<{msg_name} ITSVersion="XML_1.0" xmlns="{V3}" xmlns:xsi="{XSI}">
{hl7_header(msg_name, req, opts)}  <controlActProcess classCode="CACT" moodCode="EVN">{body}
  </controlActProcess>
</{msg_name}>"""


def status_xml(s: dict) -> str:
    return f"""
    <subject typeCode="SUBJ">
      <placerGroup>
        <component2>
          <observationRequest classCode="OBS">
            <id><item root="{OID['ApplyNo']}" extension="{x(s['applyNo'])}"/></id>
            <code/>
            <statusCode code="{x(s['statusCode'])}"/>
            <effectiveTime xsi:type="IVL_TS"/>
            <performer typeCode="PRF">
              <time><low value="{x(s['time'])}"/></time>
              <assignedEntity classCode="ASSIGNED">
                <id><item root="{OID['ProviderNo']}" extension="{x(s['operatorCode'])}"/></id>
                <assignedPerson determinerCode="INSTANCE" classCode="PSN">{name_xml("name", s["operatorName"])}</assignedPerson>
              </assignedEntity>
            </performer>
            <location typeCode="LOC">
              <time/>
              <serviceDeliveryLocation classCode="SDLOC">
                <serviceProviderOrganization determinerCode="INSTANCE" classCode="ORG">
                  <id><item root="{OID['DeptCode']}" extension="{x(s['deptCode'])}"/></id>
                  {name_xml("name", s["deptName"])}
                </serviceProviderOrganization>
              </serviceDeliveryLocation>
            </location>
            <component1 contextConductionInd="true">
              <processStep classCode="PROC">{code_xml("code", s["examStatusCode"], s["examStatusName"], OID["ExamStatus"])}</processStep>
            </component1>
          </observationRequest>
        </component2>
      </placerGroup>
    </subject>"""


def appointment_xml(ap: dict) -> str:
    a = ap["apply"]
    return f"""
    <subject typeCode="SUBJ">
      <actAppointment classCode="ACT" moodCode="APT">
        <id extension="{x(ap['appointNo'])}"/>
        {code_xml("code", a["visitTypeCode"], a["visitTypeName"], OID["PatientType"])}
        <effectiveTime xsi:type="IVL_TS"><any value="{ts(ap['time'])}"/></effectiveTime>
        <subject typeCode="SBJ">
          <patient classCode="PAT">
            <id>
              <item root="{OID['DomainId']}" extension="{x(a['domainId'])}"/>
              <item root="{OID['PatientId']}" extension="{x(a['patientId'])}"/>
              <item root="{OID['OutpatientNo']}" extension="{x(a['outpatientNo'])}"/>
              <item root="{OID['InpatientNo']}" extension="{x(a['inpatientNo'])}"/>
              <item root="{OID['EncounterTimes']}" extension="{x(a['encounterTimes'])}"/>
              <item root="{OID['EncounterNo']}" extension="{x(a['encounterNo'])}"/>
              <item root="{OID['AppointSortNo']}" extension="{x(ap['sortNo'])}"/>
            </id>
            <patientPerson>{name_xml("name", a["name"])}</patientPerson>
            <providerOrganization classCode="ORG" determinerCode="INSTANCE">
              <id><item root="{OID['DeptCode']}" extension="{x(a['deptId'])}"/></id>
              {name_xml("name", a["deptName"])}
            </providerOrganization>
          </patient>
        </subject>
        <reusableDevice typeCode="RDV">
          <manufacturedDevice classCode="MANU">
            <manufacturedDevice classCode="DEV" determinerCode="INSTANCE">
              <id extension="{x(ap['deviceCode'])}"/>
              {name_xml("name", ap["deviceName"])}
            </manufacturedDevice>
          </manufacturedDevice>
        </reusableDevice>
        <performer typeCode="PRF">
          <assignedPerson classCode="ASSIGNED">
            <id><item root="{OID['ProviderNo']}" extension="{x(ap['appointerCode'])}"/></id>
            <assignedPerson determinerCode="INSTANCE" classCode="PSN">{name_xml("name", ap["appointerName"])}</assignedPerson>
          </assignedPerson>
        </performer>
        <location typeCode="LOC">
          <serviceDeliveryLocation classCode="SDLOC">
            <id><item root="{OID['DeptCode']}" extension="{x(a['execDeptCode'])}"/></id>
            <addr xsi:type="BAG_AD"><item><part value="{x(a['execDeptName'])}"/></item></addr>
          </serviceDeliveryLocation>
        </location>
        <referencedOrder typeCode="OREF">
          <actOrder classCode="ACT" moodCode="RQO"><id root="{OID['ApplyNo']}" extension="{x(ap['applyNo'])}"/></actOrder>
        </referencedOrder>
        <referencedOrder typeCode="OREF">
          <actOrder classCode="ACT" moodCode="RQO"><id root="{OID['OrderId']}" extension="{x(ap['orderId'])}"/></actOrder>
        </referencedOrder>
      </actAppointment>
    </subject>"""


def org_xml(o: dict) -> str:
    return f"""
    <subject typeCode="SUBJ">
      <registrationEvent classCode="REG" moodCode="EVN">
        <subject1 typeCode="SBJ">
          <assignedEntity classCode="ASSIGNED">
            <id><item root="{OID['DeptCode']}" extension="{x(o['id'])}"/></id>
            {code_xml("code", o["category"], o["categoryName"], OID["OrgCategory"])}
            <addr xsi:type="BAG_AD"><item><part value="{x(o['addr'])}"/></item></addr>
            <telecom xsi:type="BAG_TEL"><item value="{x(o['tel'])}"/></telecom>
            <statusCode code="active"/>
            <assignedPrincipalOrganization classCode="ORG" determinerCode="INSTANCE">
              {name_xml("name", o["name"])}
            </assignedPrincipalOrganization>
          </assignedEntity>
        </subject1>
      </registrationEvent>
    </subject>"""


def provider_xml(p: dict) -> str:
    return f"""
    <subject typeCode="SUBJ">
      <registrationEvent classCode="REG" moodCode="EVN">
        <subject1 typeCode="SBJ">
          <healthCareProvider classCode="PROV">
            <id><item root="{OID['ProviderNo']}" extension="{x(p['id'])}"/></id>
            {code_xml("code", p["title"], p["titleName"], OID["ProviderTitle"])}
            <addr xsi:type="BAG_AD"><item><part value=""/></item></addr>
            <telecom xsi:type="BAG_TEL"><item value="{x(p['tel'])}"/></telecom>
            <statusCode code="active"/>
            <effectiveTime xsi:type="IVL_TS"><low value="20200101"/><high value="20991231"/></effectiveTime>
            <healthCarePrincipalPerson classCode="PSN" determinerCode="INSTANCE">
              <id><item root="{OID['IdCardNo']}" extension="{x(p['idCard'])}"/></id>
              {code_xml("idCategory", "01", "居民身份证", OID["IdType"])}
              {name_xml("name", p["name"])}
              {code_xml("administrativeGenderCode", p["gender"], p["genderName"], OID["Gender"])}
              <birthTime value="{x(p['birth'])}"/>
              <asAffiliate classCode="AFFL">
                <affiliatedPrincipalOrganization classCode="ORG" determinerCode="INSTANCE">
                  <id><item root="{OID['DeptCode']}" extension="{x(p['dept'])}"/></id>
                  {name_xml("name", p["deptName"])}
                </affiliatedPrincipalOrganization>
              </asAffiliate>
            </healthCarePrincipalPerson>
          </healthCareProvider>
        </subject1>
      </registrationEvent>
    </subject>"""


def flat_result(ok=True, msg="成功", extra="") -> str:
    return f"""<?xml version="1.0" encoding="utf-8"?>
<root>
  <resultCode>{"0" if ok else "1"}</resultCode>
  <resultMsg>{x(msg)}</resultMsg>{extra}
</root>"""


# ---------------------------------------------------------------------------
# 请求解析辅助
# ---------------------------------------------------------------------------

def parse_query(req):
    """QUMT_IN020030UV01 / PRPM_* 查询条件。"""
    payload = find(req, "queryByParameterPayload")
    if payload is None:
        payload = find(req, "queryByParameter")
    q = dict(applyNos=[], patientIds=[], low=None, high=None, name="")
    if payload is None:
        return q
    act = child(payload, "actId")
    if act is not None:
        q["applyNos"] = [it.get("extension", "") for it in findall(act, "item") if it.get("extension")]
    pid = child(payload, "patientId")
    if pid is not None:
        q["patientIds"] = [it.get("extension", "") for it in findall(pid, "item") if it.get("extension")]
    eff = child(payload, "effectiveTime")
    if eff is not None:
        q["low"] = attr(find(eff, "low"), "value") or None
        q["high"] = attr(find(eff, "high"), "value") or None
    for tag in ("organizationName", "providerName"):
        n = child(payload, tag)
        if n is not None:
            q["name"] = attr(find(n, "value"), "value") or attr(find(n, "part"), "value")
    return q


def parse_apply_add(req) -> dict:
    """从 CheckAppInfoAdd/Update 报文里取够列表显示与回传需要的字段。"""
    reqs = [r for r in findall(req, "observationRequest")]
    top = None
    for r in reqs:
        if ext_by_root(child(r, "id"), OID["ApplyNo"]):
            top = r
            break
    if top is None:
        raise ValueError("报文里找不到申请单号（id/item root=…1.24）")

    enc = find(top, "encounter")
    patient = path(enc, "subject", "patient")
    person = child(patient, "patientPerson")
    item = path(child(top, "component2"), "observationRequest")
    author = path(top, "author", "assignedEntity")
    author_org = child(author, "representedOrganization")
    exec_org = path(item, "location", "serviceDeliveryLocation", "serviceProviderOrganization")
    dept = path(enc, "location", "serviceDeliveryLocation", "serviceProviderOrganization")
    birth = child(person, "birthTime")
    gender = child(person, "administrativeGenderCode")
    vt = child(enc, "code")
    methods = findall(child(item, "methodCode"), "item")
    obs = {attr(child(o, "code"), "code"): attr(child(o, "value"), "value")
           for o in findall(top, "observation")}
    dx = find(enc, "observationDx")

    def name_of(el):
        return attr(find(child(el, "name"), "part"), "value") if el is not None else ""

    return dict(
        applyNo=ext_by_root(child(top, "id"), OID["ApplyNo"]),
        orderId=ext_by_root(child(item, "id"), OID["OrderId"]),
        patientId=ext_by_root(child(patient, "id"), OID["PatientId"]),
        domainId=ext_by_root(child(patient, "id"), OID["DomainId"]),
        outpatientNo=ext_by_root(child(patient, "id"), OID["OutpatientNo"]),
        inpatientNo=ext_by_root(child(patient, "id"), OID["InpatientNo"]),
        encounterNo=ext_by_root(child(enc, "id"), OID["EncounterNo"]),
        encounterTimes=ext_by_root(child(enc, "id"), OID["EncounterTimes"]),
        visitTypeCode=attr(vt, "code"), visitTypeName=attr(child(vt, "displayName"), "value"),
        name=name_of(person), gender=attr(gender, "code"), genderName=attr(child(gender, "displayName"), "value"),
        birth=attr(birth, "value"), age=attr(child(birth, "originalText"), "value"),
        idCard=ext_by_root(child(person, "id"), OID["IdCardNo"]),
        phone=attr(find(child(person, "telecom"), "item"), "value"),
        addr=attr(find(child(person, "addr"), "part"), "value"),
        deptId=ext_by_root(child(dept, "id"), OID["DeptCode"]), deptName=name_of(dept),
        wardId="", wardName="", bedId="", bedNo="", roomId="", roomNo="",
        authorCode=ext_by_root(child(author, "id"), OID["ProviderNo"]),
        authorName=name_of(child(author, "assignedPerson")),
        applyDeptCode=ext_by_root(child(author_org, "id"), OID["DeptCode"]), applyDeptName=name_of(author_org),
        orderTime=parse_ts(attr(path(top, "author", "time"), "value")) or dt.datetime.now(),
        priority=attr(child(top, "priorityCode"), "code") or "0",
        priorityName=attr(child(child(top, "priorityCode"), "displayName"), "value") or "普通",
        itemCode=attr(child(item, "code"), "code"), itemName=attr(child(child(item, "code"), "displayName"), "value"),
        methodCode=attr(methods[0], "code") if methods else "", methodName=attr(child(methods[0], "displayName"), "value") if methods else "",
        examTypeCode=attr(methods[1], "code") if len(methods) > 1 else "",
        examTypeName=attr(child(methods[1], "displayName"), "value") if len(methods) > 1 else "",
        bodyPartCode=attr(find(child(item, "targetSiteCode"), "item"), "code"),
        bodyPartName=attr(find(child(item, "targetSiteCode"), "displayName"), "value"),
        execDeptCode=ext_by_root(child(exec_org, "id"), OID["DeptCode"]), execDeptName=name_of(exec_org),
        charges=attr(find(child(top, "charges"), "item"), "value"),
        history=obs.get("16", ""), complaint=obs.get("25", ""), physical=obs.get("26", ""),
        impression=obs.get("27", ""), notice=obs.get("05", ""),
        dxCode=attr(child(dx, "value"), "code"), dxName=attr(find(child(dx, "value"), "displayName"), "value"),
    )


def parse_ts(v: str):
    v = (v or "").strip()
    for fmt in ("%Y%m%d%H%M%S", "%Y%m%d%H%M", "%Y%m%d"):
        try:
            return dt.datetime.strptime(v[:len(dt.datetime.now().strftime(fmt))], fmt)
        except ValueError:
            continue
    return None


# ---------------------------------------------------------------------------
# 业务分发
# ---------------------------------------------------------------------------

class Dispatcher:
    def __init__(self, state: State, opts):
        self.state = state
        self.opts = opts

    def handle(self, action: str, header, body_text: str) -> str:
        if action in self.opts.fail:
            if action in HL7_ACTIONS:
                return hl7_ack(parse_xml(body_text), self.opts, ok=False, detail=f"桩强制失败：{action}")
            return flat_result(False, f"桩强制失败：{action}")

        if self.opts.certificate:
            cert = text(header, "certificate")
            if cert != self.opts.certificate:
                if action in HL7_ACTIONS:
                    return hl7_ack(parse_xml(body_text), self.opts, ok=False, detail="凭证无效")
                return flat_result(False, "凭证无效")

        method = getattr(self, "do_" + action, None)
        if method is None:
            if action in HL7_ACTIONS:
                return hl7_ack(parse_xml(body_text), self.opts, ok=False, detail=f"未实现的服务：{action}")
            return flat_result(False, f"未知的 serverName：{action}")

        return method(parse_xml(body_text), body_text)

    # ---- 字典 ----

    def do_GetClinicItemDict(self, req, raw):
        # 智业实施给的样例入参是 orgCode / itemCode / itemName，三个都可为空（空 = 查全部）。
        name = text(req, "itemName")
        code = text(req, "itemCode")
        hits = [i for i in DICT_ITEMS
                if (not name or name in i["itemName"]) and (not code or i["itemCode"] == code)]
        items = "".join(
            "\n  <returnContent>" + "".join(f"<{k}>{x(v)}</{k}>" for k, v in i.items()) + "</returnContent>"
            for i in hits)
        return flat_result(True, f"共 {len(hits)} 条", items)

    # ---- 科室 / 人员 ----

    def do_OrganizationInfoQuery(self, req, raw):
        q = parse_query(req)
        oid = attr(find(child(find(req, "queryByParameterPayload"), "organizationID"), "value"), "extension")
        hits = [o for o in ORGS if (not oid or o["id"] == oid) and (not q["name"] or q["name"] in o["name"])]
        return query_response("PRPM_IN406010UV01", req, self.opts, "".join(org_xml(o) for o in hits))

    def do_ProviderInfoQuery(self, req, raw):
        q = parse_query(req)
        pid = attr(find(child(find(req, "queryByParameterPayload"), "providerID"), "value"), "extension")
        hits = [p for p in PROVIDERS
                if (not pid or pid in (p["id"], p["idCard"])) and (not q["name"] or q["name"] in p["name"])]
        return query_response("PRPM_IN306010UV01", req, self.opts, "".join(provider_xml(p) for p in hits))

    # ---- 检查申请 ----

    def do_CheckAppInfoAdd(self, req, raw):
        a = parse_apply_add(req)
        with self.state.lock:
            self.state.applies[a["applyNo"]] = a
        return hl7_ack(req, self.opts, True)

    def do_CheckAppInfoUpdate(self, req, raw):
        a = parse_apply_add(req)
        with self.state.lock:
            if a["applyNo"] not in self.state.applies:
                return hl7_ack(req, self.opts, False, f"申请单不存在：{a['applyNo']}")
            self.state.applies[a["applyNo"]].update(a)
        return hl7_ack(req, self.opts, True)

    def do_CheckAppInfoQuery(self, req, raw):
        q = parse_query(req)
        low, high = parse_ts(q["low"]), parse_ts(q["high"])
        with self.state.lock:
            hits = []
            for a in self.state.applies.values():
                if q["applyNos"] and a["applyNo"] not in q["applyNos"]:
                    continue
                if q["patientIds"] and a["patientId"] not in q["patientIds"]:
                    continue
                if low and a["orderTime"] < low:
                    continue
                if high and a["orderTime"] > high:
                    continue
                hits.append(a)
        hits.sort(key=lambda a: a["orderTime"], reverse=True)
        return query_response("QUMT_IN020040UV01", req, self.opts, "".join(apply_xml(a) for a in hits))

    # ---- 预约 ----

    def _appointment_from(self, req) -> dict:
        act = find(req, "actAppointment")
        ids = path(act, "subject", "patient", "id")
        device = path(act, "reusableDevice", "manufacturedDevice", "manufacturedDevice")
        performer = path(act, "performer", "assignedPerson")
        apply_no = order_id = ""
        for ro in findall(act, "referencedOrder"):
            i = path(ro, "actOrder", "id")
            if attr(i, "root") == OID["ApplyNo"]:
                apply_no = attr(i, "extension")
            elif attr(i, "root") == OID["OrderId"]:
                order_id = attr(i, "extension")
        base = self.state.applies.get(apply_no) or dict(
            domainId="", patientId=ext_by_root(ids, OID["PatientId"]), outpatientNo="", inpatientNo="",
            encounterTimes="", encounterNo="", visitTypeCode="", visitTypeName="",
            name=attr(find(path(act, "subject", "patient", "patientPerson"), "part"), "value"),
            deptId="", deptName="", execDeptCode="", execDeptName="")
        return dict(
            appointNo=attr(child(act, "id"), "extension"), applyNo=apply_no, orderId=order_id,
            sortNo=ext_by_root(ids, OID["AppointSortNo"]),
            time=parse_ts(attr(path(act, "effectiveTime", "any"), "value")) or dt.datetime.now(),
            deviceCode=attr(child(device, "id"), "extension"), deviceName=attr(find(device, "part"), "value"),
            appointerCode=ext_by_root(child(performer, "id"), OID["ProviderNo"]),
            appointerName=attr(find(child(performer, "assignedPerson"), "part"), "value"),
            apply=base)

    def do_CheckAppointStatusInfoAdd(self, req, raw):
        ap = self._appointment_from(req)
        if not ap["appointNo"]:
            return hl7_ack(req, self.opts, False, "缺少预约单流水号")
        with self.state.lock:
            self.state.appointments[ap["appointNo"]] = ap
        return hl7_ack(req, self.opts, True)

    def do_CheckAppointStatusInfoUpdate(self, req, raw):
        ap = self._appointment_from(req)
        with self.state.lock:
            if ap["appointNo"] not in self.state.appointments:
                return hl7_ack(req, self.opts, False, f"预约单不存在：{ap['appointNo']}")
            self.state.appointments[ap["appointNo"]] = ap
        return hl7_ack(req, self.opts, True)

    def do_CheckAppointStatusInfoQuery(self, req, raw):
        q = parse_query(req)
        low, high = parse_ts(q["low"]), parse_ts(q["high"])
        with self.state.lock:
            hits = [ap for ap in self.state.appointments.values()
                    if (not q["applyNos"] or ap["appointNo"] in q["applyNos"] or ap["applyNo"] in q["applyNos"])
                    and (not q["patientIds"] or ap["apply"]["patientId"] in q["patientIds"])
                    and (not low or ap["time"] >= low) and (not high or ap["time"] <= high)]
        return query_response("QUMT_IN020040UV01", req, self.opts, "".join(appointment_xml(ap) for ap in hits))

    # ---- 检查状态 ----

    def do_CheckStatusInfoUpdate(self, req, raw):
        items = []
        for c2 in findall(req, "component2"):
            r = child(c2, "observationRequest")
            if r is None:
                continue
            performer = child(r, "performer")
            entity = child(performer, "assignedEntity")
            org = path(r, "location", "serviceDeliveryLocation", "serviceProviderOrganization")
            step = path(r, "component1", "processStep", "code")
            items.append(dict(
                applyNo=ext_by_root(child(r, "id"), OID["ApplyNo"]),
                statusCode=attr(child(r, "statusCode"), "code"),
                examStatusCode=attr(step, "code"), examStatusName=attr(child(step, "displayName"), "value"),
                time=attr(path(performer, "time", "low"), "value") or now_ts(),
                operatorCode=ext_by_root(child(entity, "id"), OID["ProviderNo"]),
                operatorName=attr(find(child(entity, "assignedPerson"), "part"), "value"),
                deptCode=ext_by_root(child(org, "id"), OID["DeptCode"]),
                deptName=attr(find(child(org, "name"), "part"), "value")))
        if not items:
            return hl7_ack(req, self.opts, False, "报文里没有 component2/observationRequest")
        missing = [i["applyNo"] for i in items if not i["applyNo"]]
        if missing:
            return hl7_ack(req, self.opts, False, "缺少申请单号")
        with self.state.lock:
            for i in items:
                self.state.statuses.setdefault(i["applyNo"], []).append(i)
        return hl7_ack(req, self.opts, True)

    def do_CheckStatusInfoQuery(self, req, raw):
        q = parse_query(req)
        with self.state.lock:
            hits = []
            for apply_no, lst in self.state.statuses.items():
                if q["applyNos"] and apply_no not in q["applyNos"]:
                    continue
                if q["patientIds"]:
                    a = self.state.applies.get(apply_no)
                    if not a or a["patientId"] not in q["patientIds"]:
                        continue
                hits.extend(lst)
        return query_response("QUMT_IN020040UV01", req, self.opts, "".join(status_xml(s) for s in hits))

    # ---- 报告 ----

    def _do_report(self, req, raw):
        report_no = text(req, "reportNo")
        if not report_no:
            return flat_result(False, "reportNo 不能为空")
        info = dict(reportNo=report_no, patientId=text(req, "patientId"), patientName=text(req, "patientName"),
                    applyNos=[(e.text or "").strip() for e in findall(req, "applyNo")],
                    subjectClass=text(req, "subjectClass"), reportPdfurl=text(req, "reportPdfurl"),
                    examResult=text(req, "examResult"), abnormalFlag=text(req, "abnormalFlag"),
                    time=now_ts())
        with self.state.lock:
            self.state.reports.append(info)
        return flat_result(True, f"报告 {report_no} 已接收")

    do_SendRisReport = do_SendUisReport = do_SendEssReport = do_SendEcgReport = _do_report

    # ---- 危急值 ----

    def _do_critical(self, req, raw):
        bill = text(req, "reportBillNo")
        if not bill:
            return flat_result(False, "reportBillNo 不能为空")
        with self.state.lock:
            self.state.critical_values.append(dict(
                reportBillNo=bill, patientId=text(req, "patientId"), patientName=text(req, "patientName"),
                prescrobeNo=text(req, "prescrobeNo"), recieveOperator=text(req, "recieveOperator"),
                items=[dict(i.attrib) for i in findall(req, "item")], time=now_ts()))
        return flat_result(True, f"危急值 {bill} 已接收")

    do_SendRisCriticalValue = do_SendUisCriticalValue = do_SendEssCriticalValue = do_SendEcgCriticalValue = _do_critical

    def _do_critical_response(self, req, raw):
        bill = text(req, "reportBillNo")
        if not bill:
            return flat_result(False, "reportBillNo 不能为空")
        with self.state.lock:
            self.state.responses.append(dict(
                reportBillNo=bill, accepterName=text(req, "accepterName"), accepterNo=text(req, "accepterNo"),
                responeTime=text(req, "responeTime"), feedBack=text(req, "feedBack"), time=now_ts()))
        return flat_result(True, f"危急值反馈 {bill} 已接收")

    do_ResponseRisCriticalValue = do_ResponseUisCriticalValue = _do_critical_response
    do_ResponseEssCriticalValue = do_ResponseEcgCriticalValue = _do_critical_response


# ---------------------------------------------------------------------------
# SOAP 层
# ---------------------------------------------------------------------------

SOAP11 = "http://schemas.xmlsoap.org/soap/envelope/"
SOAP12 = "http://www.w3.org/2003/05/soap-envelope"


def wsdl(opts, base_url: str) -> str:
    ns = opts.namespace
    return f"""<?xml version="1.0" encoding="utf-8"?>
<wsdl:definitions xmlns:wsdl="http://schemas.xmlsoap.org/wsdl/"
                  xmlns:soap="http://schemas.xmlsoap.org/wsdl/soap/"
                  xmlns:s="http://www.w3.org/2001/XMLSchema"
                  xmlns:tns="{ns}" targetNamespace="{ns}">
  <wsdl:types>
    <s:schema elementFormDefault="qualified" targetNamespace="{ns}">
      <s:element name="{opts.method}">
        <s:complexType><s:sequence>
          <s:element minOccurs="0" maxOccurs="1" name="msgHeader" type="s:string"/>
          <s:element minOccurs="0" maxOccurs="1" name="msgBody" type="s:string"/>
        </s:sequence></s:complexType>
      </s:element>
      <s:element name="{opts.method}Response">
        <s:complexType><s:sequence>
          <s:element minOccurs="0" maxOccurs="1" name="{opts.method}Result" type="s:string"/>
        </s:sequence></s:complexType>
      </s:element>
    </s:schema>
  </wsdl:types>
  <wsdl:message name="{opts.method}SoapIn"><wsdl:part name="parameters" element="tns:{opts.method}"/></wsdl:message>
  <wsdl:message name="{opts.method}SoapOut"><wsdl:part name="parameters" element="tns:{opts.method}Response"/></wsdl:message>
  <wsdl:portType name="CommonEntranceWsSoap">
    <wsdl:operation name="{opts.method}">
      <wsdl:input message="tns:{opts.method}SoapIn"/>
      <wsdl:output message="tns:{opts.method}SoapOut"/>
    </wsdl:operation>
  </wsdl:portType>
  <wsdl:binding name="CommonEntranceWsSoap" type="tns:CommonEntranceWsSoap">
    <soap:binding transport="http://schemas.xmlsoap.org/soap/http"/>
    <wsdl:operation name="{opts.method}">
      <soap:operation soapAction="{ns.rstrip('/')}/{opts.method}" style="document"/>
      <wsdl:input><soap:body use="literal"/></wsdl:input>
      <wsdl:output><soap:body use="literal"/></wsdl:output>
    </wsdl:operation>
  </wsdl:binding>
  <wsdl:service name="CommonEntranceWs">
    <wsdl:port name="CommonEntranceWsSoap" binding="tns:CommonEntranceWsSoap">
      <soap:address location="{base_url}"/>
    </wsdl:port>
  </wsdl:service>
</wsdl:definitions>"""


def inner_text(el) -> str:
    """msgHeader / msgBody 既可能是转义字符串，也可能是内嵌元素。"""
    if el is None:
        return ""
    if len(el):
        return "".join(ET.tostring(c, encoding="unicode") for c in el)
    return el.text or ""


class Handler(BaseHTTPRequestHandler):
    server_version = "ZoePlatformStub/1.0"
    dispatcher: Dispatcher = None  # type: ignore
    opts = None
    state: State = None  # type: ignore

    def log_message(self, fmt, *args):  # 关掉默认的访问日志，用自己的
        pass

    # ---- GET：WSDL 与状态页 ----

    def do_GET(self):
        url = urlparse(self.path)
        if url.query.lower() == "wsdl":
            host = self.headers.get("Host", f"127.0.0.1:{self.opts.port}")
            body = wsdl(self.opts, f"http://{host}{url.path}")
            return self._send(200, body, "text/xml; charset=utf-8")
        return self._send(200, self._status_page(), "text/html; charset=utf-8")

    def _status_page(self) -> str:
        st = self.state
        with st.lock:
            rows = "".join(
                f"<tr><td>{x(e['time'])}</td><td>{x(e['action'])}</td><td>{x(e['summary'])}</td><td>{x(e['result'])}</td></tr>"
                for e in reversed(st.log))
            applies = "".join(f"<li>{x(a['applyNo'])} {x(a['name'])} {x(a['itemName'])} "
                              f"（状态记录 {len(st.statuses.get(a['applyNo'], []))} 条）</li>"
                              for a in st.applies.values())
            reports = "".join(f"<li>{x(r['reportNo'])} {x(r['patientName'])} → {x(r['reportPdfurl'])}</li>"
                              for r in st.reports)
            cvs = "".join(f"<li>{x(c['reportBillNo'])} {x(c['patientName'])} items={len(c['items'])}</li>"
                          for c in st.critical_values)
        return f"""<!doctype html><html><head><meta charset="utf-8"><title>智业集成平台桩</title>
<style>body{{font-family:sans-serif;margin:20px}}table{{border-collapse:collapse}}td,th{{border:1px solid #ccc;padding:4px 8px;font-size:13px}}</style>
</head><body>
<h2>智业集成平台桩服务</h2>
<p>SOAP 地址：<code>http://{x(self.headers.get('Host'))}{x(self.opts.path)}</code>（<a href="{x(self.opts.path)}?wsdl">WSDL</a>）</p>
<h3>申请单（{len(st.applies)}）</h3><ul>{applies}</ul>
<h3>已收报告（{len(st.reports)}）</h3><ul>{reports}</ul>
<h3>已收危急值（{len(st.critical_values)}）</h3><ul>{cvs}</ul>
<h3>最近请求</h3><table><tr><th>时间</th><th>action</th><th>摘要</th><th>结果</th></tr>{rows}</table>
</body></html>"""

    # ---- POST：SOAP ----

    def do_POST(self):
        length = int(self.headers.get("Content-Length", "0"))
        raw = self.rfile.read(length).decode("utf-8", errors="replace")
        content_type = self.headers.get("Content-Type", "")
        is_soap12 = "application/soap+xml" in content_type

        action = "?"
        summary = ""
        try:
            env = strip_ns(ET.fromstring(raw))
            body = child(env, "Body")
            call = list(body)[0] if body is not None and len(body) else None
            if call is None:
                raise ValueError("SOAP Body 为空")
            ns_match = re.search(r"<(?:\w+:)?%s[^>]*xmlns(?::\w+)?=\"([^\"]+)\"" % re.escape(call.tag), raw)
            method_ns = ns_match.group(1) if ns_match else self.opts.namespace

            header_text = inner_text(child(call, "msgHeader"))
            body_text = inner_text(child(call, "msgBody"))
            header = parse_xml(header_text)
            action = text(header, "serverName") or "?"
            summary = self._summarize(action, body_text)

            if self.opts.delay:
                time.sleep(self.opts.delay)

            result = self.dispatcher.handle(action, header, body_text)
            ok = ('typeCode="AA"' in result) or ("<resultCode>0</resultCode>" in result)
            self._record(action, summary, "成功" if ok else "失败", header_text, body_text, result)
            self._send_soap(is_soap12, call.tag, method_ns, result)
        except Exception as ex:  # noqa: BLE001
            self._record(action, summary, f"异常：{ex}", "", raw, "")
            self._send_fault(is_soap12, str(ex))

    @staticmethod
    def _summarize(action: str, body_text: str) -> str:
        try:
            b = parse_xml(body_text)
        except ValueError:
            return "(body 不是合法 XML)"
        if b is None:
            return ""
        if action in HL7_ACTIONS:
            parts = []
            an = [i.get("extension") for i in findall(b, "item") if i.get("root") == OID["ApplyNo"]]
            if an:
                parts.append("applyNo=" + ",".join(dict.fromkeys(a for a in an if a)))
            pn = find(b, "patientPerson")
            if pn is not None:
                parts.append("patient=" + attr(find(pn, "part"), "value"))
            step = find(b, "processStep")
            if step is not None:
                parts.append("status=" + attr(child(step, "code"), "code"))
            return " ".join(parts)
        keys = ("reportNo", "reportBillNo", "patientName", "itemName", "reportPdfurl")
        return " ".join(f"{k}={text(b, k)}" for k in keys if text(b, k))

    def _record(self, action, summary, result, header_text, body_text, response):
        stamp = dt.datetime.now().strftime("%H:%M:%S")
        print(f"[{stamp}] {action:<30} {result:<8} {summary}", flush=True)
        self.state.add_log(dict(time=stamp, action=action, summary=summary, result=result))
        if self.opts.save_dir:
            base = os.path.join(self.opts.save_dir, f"{now_ts()}_{action}")
            with open(base + "_request.xml", "w", encoding="utf-8") as f:
                f.write(header_text + "\n\n" + body_text)
            if response:
                with open(base + "_response.xml", "w", encoding="utf-8") as f:
                    f.write(response)

    def _send_soap(self, soap12: bool, method: str, ns: str, result: str):
        env_ns = SOAP12 if soap12 else SOAP11
        payload = (f'<?xml version="1.0" encoding="utf-8"?>'
                   f'<soap:Envelope xmlns:soap="{env_ns}"><soap:Body>'
                   f'<{method}Response xmlns="{ns}"><{method}Result>{escape(result)}</{method}Result></{method}Response>'
                   f'</soap:Body></soap:Envelope>')
        ctype = "application/soap+xml; charset=utf-8" if soap12 else "text/xml; charset=utf-8"
        self._send(200, payload, ctype)

    def _send_fault(self, soap12: bool, reason: str):
        if soap12:
            payload = (f'<?xml version="1.0" encoding="utf-8"?><soap:Envelope xmlns:soap="{SOAP12}"><soap:Body><soap:Fault>'
                       f'<soap:Code><soap:Value>soap:Receiver</soap:Value></soap:Code>'
                       f'<soap:Reason><soap:Text xml:lang="zh-CN">{escape(reason)}</soap:Text></soap:Reason>'
                       f'</soap:Fault></soap:Body></soap:Envelope>')
            ctype = "application/soap+xml; charset=utf-8"
        else:
            payload = (f'<?xml version="1.0" encoding="utf-8"?><soap:Envelope xmlns:soap="{SOAP11}"><soap:Body><soap:Fault>'
                       f'<faultcode>soap:Server</faultcode><faultstring>{escape(reason)}</faultstring>'
                       f'</soap:Fault></soap:Body></soap:Envelope>')
            ctype = "text/xml; charset=utf-8"
        self._send(500, payload, ctype)

    def _send(self, status: int, body: str, content_type: str):
        data = body.encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", content_type)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)


# ---------------------------------------------------------------------------
# 入口
# ---------------------------------------------------------------------------

def main(argv=None):
    ap = argparse.ArgumentParser(description="智业集成平台 互联互通 v2.4 桩服务")
    ap.add_argument("--bind", default="0.0.0.0", help="监听地址，默认 0.0.0.0")
    ap.add_argument("--port", type=int, default=8883, help="监听端口，默认 8883（与生产环境一致，只需改主机地址即可切换）")
    ap.add_argument("--path", default="/UNITY2/CommonEntranceWs", help="SOAP 路径（仅用于 WSDL 与状态页显示，任何路径的 POST 都会处理）")
    ap.add_argument("--namespace", default="http://tempuri.org/", help="WSDL 里的命名空间")
    ap.add_argument("--method", default="CallInterface", help="SOAP 方法名")
    ap.add_argument("--certificate", default="", help="校验 msgHeader/certificate；留空不校验")
    ap.add_argument("--receiver-id", default="HIP", help="应答里 sender/device/id")
    ap.add_argument("--fail", default="", help="逗号分隔的 action 列表，这些 action 一律返回失败")
    ap.add_argument("--delay", type=float, default=0.0, help="每次响应延迟秒数，用来测超时")
    ap.add_argument("--save-dir", default="", help="把每次请求/响应报文保存到该目录")
    opts = ap.parse_args(argv)
    opts.fail = {a.strip() for a in opts.fail.split(",") if a.strip()}
    if opts.save_dir:
        os.makedirs(opts.save_dir, exist_ok=True)

    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")

    state = State()
    Handler.state = state
    Handler.opts = opts
    Handler.dispatcher = Dispatcher(state, opts)

    server = ThreadingHTTPServer((opts.bind, opts.port), Handler)
    print(f"智业集成平台桩已启动：http://127.0.0.1:{opts.port}{opts.path}", flush=True)
    print(f"  WSDL：http://127.0.0.1:{opts.port}{opts.path}?wsdl   状态页：http://127.0.0.1:{opts.port}/", flush=True)
    print(f"  种子申请单：{', '.join(state.applies)}", flush=True)
    if opts.certificate:
        print(f"  校验凭证：{opts.certificate}", flush=True)
    if opts.fail:
        print(f"  强制失败：{', '.join(sorted(opts.fail))}", flush=True)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        print("已停止。")


if __name__ == "__main__":
    main()
