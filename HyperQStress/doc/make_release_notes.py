# -*- coding: utf-8 -*-
"""Generate 近期功能说明书 (2026-09-03 .. 2026-09-06) as a .docx."""
import os
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

HEI = "微软雅黑"
SONG = "宋体"
MONO = "Consolas"

doc = Document()

# ---- page setup -------------------------------------------------------------
sec = doc.sections[0]
sec.top_margin = Cm(2.2)
sec.bottom_margin = Cm(2.2)
sec.left_margin = Cm(2.6)
sec.right_margin = Cm(2.6)


def set_font(run, name=SONG, size=10.5, bold=False, color=None):
    run.font.name = name
    run.font.size = Pt(size)
    run.bold = bold
    if color:
        run.font.color.rgb = RGBColor(*color)
    rpr = run._element.get_or_add_rPr()
    rfonts = rpr.find(qn('w:rFonts'))
    if rfonts is None:
        rfonts = OxmlElement('w:rFonts')
        rpr.append(rfonts)
    rfonts.set(qn('w:ascii'), name)
    rfonts.set(qn('w:hAnsi'), name)
    rfonts.set(qn('w:eastAsia'), name)


# normal style baseline
st = doc.styles['Normal']
st.font.name = SONG
st.font.size = Pt(10.5)
st.element.rPr.rFonts.set(qn('w:eastAsia'), SONG)
st.paragraph_format.space_after = Pt(6)
st.paragraph_format.line_spacing = 1.25


def title(text):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_after = Pt(4)
    set_font(p.add_run(text), HEI, 20, True)
    return p


def subtitle(text):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_after = Pt(18)
    set_font(p.add_run(text), SONG, 10.5, False, (0x60, 0x60, 0x60))
    return p


def h1(text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(16)
    p.paragraph_format.space_after = Pt(6)
    set_font(p.add_run(text), HEI, 14, True, (0x1F, 0x3B, 0x63))
    pbdr = OxmlElement('w:pBdr')
    bottom = OxmlElement('w:bottom')
    bottom.set(qn('w:val'), 'single')
    bottom.set(qn('w:sz'), '6')
    bottom.set(qn('w:space'), '2')
    bottom.set(qn('w:color'), 'BFCBDD')
    pbdr.append(bottom)
    p._p.get_or_add_pPr().append(pbdr)
    return p


def h2(text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(10)
    p.paragraph_format.space_after = Pt(4)
    set_font(p.add_run(text), HEI, 11.5, True, (0x2E, 0x4E, 0x7E))
    return p


def para(text, indent=True):
    p = doc.add_paragraph()
    if indent:
        p.paragraph_format.first_line_indent = Pt(21)
    set_font(p.add_run(text))
    return p


def rich(parts, indent=True):
    """parts: list of (text, kind) where kind in '', 'b', 'c' (code)."""
    p = doc.add_paragraph()
    if indent:
        p.paragraph_format.first_line_indent = Pt(21)
    for text, kind in parts:
        r = p.add_run(text)
        if kind == 'b':
            set_font(r, SONG, 10.5, True)
        elif kind == 'c':
            set_font(r, MONO, 9.5, False, (0x8B, 0x2E, 0x2E))
        else:
            set_font(r, SONG, 10.5)
    return p


def bullet(text, level=0):
    p = doc.add_paragraph(style='List Bullet')
    p.paragraph_format.left_indent = Pt(21 + 18 * level)
    p.paragraph_format.space_after = Pt(3)
    set_font(p.add_run(text))
    return p


def bullet_rich(parts, level=0):
    p = doc.add_paragraph(style='List Bullet')
    p.paragraph_format.left_indent = Pt(21 + 18 * level)
    p.paragraph_format.space_after = Pt(3)
    for text, kind in parts:
        r = p.add_run(text)
        if kind == 'b':
            set_font(r, SONG, 10.5, True)
        elif kind == 'c':
            set_font(r, MONO, 9.5, False, (0x8B, 0x2E, 0x2E))
        else:
            set_font(r, SONG, 10.5)
    return p


def shade(cell, hexcolor):
    tcpr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement('w:shd')
    shd.set(qn('w:val'), 'clear')
    shd.set(qn('w:color'), 'auto')
    shd.set(qn('w:fill'), hexcolor)
    tcpr.append(shd)


def table(headers, rows, widths):
    t = doc.add_table(rows=1, cols=len(headers))
    t.style = 'Table Grid'
    t.alignment = WD_TABLE_ALIGNMENT.CENTER
    t.autofit = False
    for i, h in enumerate(headers):
        c = t.rows[0].cells[i]
        c.width = Cm(widths[i])
        c.text = ''
        p = c.paragraphs[0]
        p.paragraph_format.space_after = Pt(2)
        set_font(p.add_run(h), HEI, 10, True)
        shade(c, 'DEE6F1')
    for row in rows:
        cells = t.add_row().cells
        for i, val in enumerate(row):
            cells[i].width = Cm(widths[i])
            cells[i].text = ''
            p = cells[i].paragraphs[0]
            p.paragraph_format.space_after = Pt(2)
            mono = val.startswith('`') and val.endswith('`')
            text = val.replace('`', '')   # never let a stray backtick reach the page
            set_font(p.add_run(text), MONO if mono else SONG, 9 if mono else 10)
    doc.add_paragraph().paragraph_format.space_after = Pt(2)
    return t


def note(text):
    """Boxed remark."""
    t = doc.add_table(rows=1, cols=1)
    t.style = 'Table Grid'
    t.autofit = False
    c = t.rows[0].cells[0]
    c.width = Cm(15.8)
    c.text = ''
    shade(c, 'FFF6E0')
    p = c.paragraphs[0]
    p.paragraph_format.space_after = Pt(2)
    set_font(p.add_run(text), SONG, 10, False, (0x7A, 0x50, 0x00))
    doc.add_paragraph().paragraph_format.space_after = Pt(2)
    return t


# =============================================================================
title("HyperQAnalysis（Stress 运动负荷分析仪）")
title("近期功能说明书")
subtitle("覆盖范围：2026-09-03 至 2026-09-06　|　共 6 次提交　|　编制日期：2026-09-06")

# ---------------------------------------------------------------- 1. 概述
h1("一、概述")
para("本文档说明 HyperQAnalysis（Stress，运动负荷 HyperQ 心肌缺血分析软件）在最近四天内完成的功能改动，"
     "包括新增功能、缺陷修复和工程改进，供测试、部署和交付人员参考。")
para("本期改动可归纳为四条主线：一是打通医院 ENS 数据库，把门诊号、住院号、医院名称、申请科室带进界面和报告；"
     "二是报告输出增强，新增“保存PDF”并同时支持新旧两版 Excel 报告模板；"
     "三是交互增强，HF-QRS 趋势曲线支持鼠标悬停读数；"
     "四是工程改进，修正静息记录的类型标记，并把运行时依赖文件全部纳入版本管理。"
     "文末另附软件配置文件 bsp.properties 的逐字段说明，便于现场部署和调参时查阅。")

table(
    ["日期", "提交", "功能说明", "类别"],
    [
        ["09-03", "`67ba616`", "补充 ENS 数据库结构说明书与数据库导出，供定位门诊号/住院号来源", "资料"],
        ["09-03", "`3114a52`", "患者信息面板与打印页显示 ENS 检查信息（门诊号/住院号/医院名称/申请科室）", "新功能"],
        ["09-03", "`366f08f`", "无运动阶段的 Edan 记录标记为静息（Rest）测试", "缺陷修复"],
        ["09-04", "`9443317`", "HF-QRS 趋势曲线鼠标悬停显示时间/电压读数", "新功能"],
        ["09-05", "`3ea089e`", "新增“保存PDF”按钮；同时支持新旧两版 Stress 报告模板", "新功能"],
        ["09-06", "`ca70da7`", "运行时文件纳入版本管理，清空 bin 后重新编译即可正常运行", "工程改进"],
    ],
    [1.8, 2.2, 8.6, 1.9],
)

# ---------------------------------------------------------------- 2. ENS
h1("二、ENS 检查信息集成（门诊号 / 住院号 / 医院名称 / 申请科室）")

h2("2.1 需求背景")
para("医院要求在患者信息面板和打印报告上显示门诊号、住院号、医院名称和申请科室。这四项数据并不存在于 Edan 采集生成的 XML 文件中，"
     "只能从医院的 ENS 系统（PostgreSQL 数据库）中获取。")

h2("2.2 数据来源")
para("经过对 ENS 库结构的分析（见随本次提交入库的《ENS数据库结构说明书》和数据库导出文件），确定取数逻辑如下：")
table(
    ["字段", "ENS 数据表 / 字段", "说明"],
    [
        ["门诊号 / 住院号", "`exam_master.visit_id`", "同一字段，由 patient_source 决定归属"],
        ["就诊类别", "`exam_master.patient_source`", "对照 patient_source_dict：1=住院，2=门诊，3=体检"],
        ["医院名称", "`custom_title`", "无记录时回落到配置项 ensHospitalName"],
        ["申请科室", "`req_dept_dict`", "按申请科室编码翻译为科室名称"],
    ],
    [3.2, 5.0, 6.3],
)

h2("2.3 实现要点")
bullet_rich([("查询组件：", 'b'), ("新增 ", ''), ("DAQInterface.Edan.EnsDbReader", 'c'),
             ("，按患者 ID 查询 ENS 库并返回四项检查信息。", '')])
bullet_rich([("连接串加密：", 'b'), ("数据库连接串（含口令）以 ", ''), ("License.StringCipher", 'c'),
             (" 做 AES 加密后硬编码在程序中，即使程序集被反编译也不会直接暴露口令。PrintPlugin 的 ", ''),
             ("PostgreSQLReader", 'c'), (" 使用同样的加密方式。", '')])
bullet_rich([("启动预热：", 'b'), ("Program", 'c'),
             (" 在后台线程预热数据库连接，主窗口启动过程不会因等待数据库而卡顿；ENS 不可达时界面照常打开。", '')])
bullet_rich([("取数时机：", 'b'), ("Edan 元数据解析器在解析患者信息后触发查询；", ''),
             ("TestManager", 'c'), (" 暂存这四个值。", '')])
bullet_rich([("不落盘：", 'b'), ("这四项", ''), ("不写入", 'b'), (" _bsp 结果文件，", ''),
             ("PatientInfo", 'c'), (" 的序列化结构保持不变，历史记录仍可正常加载；每次解析或载入已保存的测试时重新查询。", '')])
bullet_rich([("界面显示：", 'b'), ("TestPatientInfoControl", 'c'),
             (" 显示标题与数值；查询不到时数值留空，标题仍然显示。", '')])
bullet_rich([("打印显示：", 'b'), ("HeaderForm", 'c'), (" 与 ", ''), ("HyperQSummaryForm", 'c'),
             (" 打印这四项，标题文字取自 BSPResources 的 ", ''), ("Texts", 'c'),
             ("（.lang 语言键，缺省值为中文）。", '')])

h2("2.4 依赖与框架版本调整")
rich([("为引用 ", ''), ("Npgsql 3.2.7", 'c'), ("（要求 net451 及以上），", ''),
      ("DAQInterface", 'c'), (" 项目的目标框架由 net40 提升到 net48，与主程序一致。", ''),
      ("Npgsql.dll", 'c'), (" 与其绑定的 ", ''), ("System.Threading.Tasks.Extensions 4.1.0.0", 'c'),
      (" 一并纳入 libs\\ 目录。后者原本在发布包中缺失，这正是此前 PrintPlugin 的 PostgreSQLReader 在现场始终无法工作的原因。", '')])

h2("2.5 配置项")
table(
    ["配置键（app.config）", "取值", "说明"],
    [
        ["`ensMockVisitInfo`", "`off`", "查询真实 ENS 数据库（正式交付必须使用该值）"],
        ["", "`outpatient / inpatient / both`", "使用内置模拟数据，便于在没有 ENS 服务器时检查界面"],
        ["`ensHospitalName`", "（文本）", "医院名称回落值，ENS 无 custom_title 记录时使用；留空则该栏为空"],
    ],
    [4.4, 4.4, 7.0],
)
note("交付提醒：当前仓库中的 app.config 为便于界面评审，ensMockVisitInfo 预设为 both（显示模拟数据）。"
     "正式发布前必须改为 off，否则报告上会打印出假的门诊号/住院号。")

# ---------------------------------------------------------------- 3. Rest 标记
h1("三、无运动阶段的 Edan 记录标记为静息测试（缺陷修复）")

h2("3.1 问题现象")
rich([("某些 Edan 记录（如 ", ''), ("D:\\testData\\彭书生-20260824-083003-53岁-男.xml", 'c'),
      ("）在静息分析软件（Rest）的“打开测试”列表中始终看不到，无法打开。", '')])

h2("3.2 根本原因")
rich([("运动版和静息版两套软件把同一数据目录的测试索引写在", ''), ("同一个 ", 'b'), ("Patients.csv", 'c'),
      (" 文件", 'b'), ("中，并且直接信任其中已缓存的行、不再重新解析原始文件；一条记录归属哪个产品，只由 ", ''),
      ("testType", 'c'), (" 字段决定。而 ", ''), ("EdanMetaDataParser", 'c'),
      (" 过去把所有 Edan 记录一律标记为 Stress，因此只要本软件先扫描过某个目录，该目录下的静息记录就被永久标记为 Stress，"
       "静息软件再也看不到它们。", '')])

h2("3.3 修复方案")
bullet_rich([("StartStress ≤ 0", 'c'), ("（即 ", ''), ("exerciseTime", 'c'),
             (" 为 “0 0”、不含运动阶段）的记录标记为 ", ''), ("Rest", 'c'),
             ("，与静息软件 EdanMetaData 的判定规则完全一致。", '')])
bullet("StartStress / StartRecovery 的数值处理逻辑未作任何改动。")
bullet("静息软件一侧的 MatchFiles 增加了自愈逻辑，可自动修正由旧版本运动软件写入的错误索引，现场无需手工删除 Patients.csv。")
note("对本软件的可见影响：纯静息记录不再出现在运动软件的“打开测试”列表中。这些记录本来就不是运动负荷测试"
     "（解析结果 StartStress = 0），属于预期行为。")

# ---------------------------------------------------------------- 4. 悬停读数
h1("四、HF-QRS 趋势曲线鼠标悬停读数")

h2("4.1 功能说明")
para("在 HF-QRS（RMS）趋势图上，鼠标移到某个导联的曲线上时，会实时显示该采样点的数据：")
bullet("一条虚线引导线，指示当前采样位置；")
bullet("曲线上的一个高亮标记点；")
bullet("一个小信息框，显示该点的时间（m:ss 分秒）和 RMS 值（μV）。")
para("信息框随鼠标移动，鼠标移出绘图区后自动消失。该功能仅用于屏幕查看，进入打印流程时会先清除悬停状态，因此读数框绝不会出现在打印件或 PDF 上。")

h2("4.2 实现要点")
rich([("ChartFX 控件的绘制经由一个隐藏子控件完成，并对渲染结果做了缓存，", ''),
      ("Chart.OnPaint 从不会被调用", 'b'), ("。因此叠加层绘制放在 ", ''), ("PostPaint", 'c'),
      (" 事件中；悬停状态变化时调用 ", ''), ("Refresh()", 'c'), (" 强制重新渲染，而不是 ", ''),
      ("Invalidate()", 'c'), ("——后者只会把陈旧的缓存位图重新贴一遍，看不到任何变化。改动全部集中在 ", ''),
      ("GUIUtils/RMSGraph.cs", 'c'), ("。", '')])

# ---------------------------------------------------------------- 5. PDF
h1("五、报告输出：新增“保存PDF”")

h2("5.1 功能说明")
rich([("报告窗口中原“打印”按钮左侧的“", ''), ("暂存", 'b'), ("”按钮，替换为“", ''), ("保存PDF", 'b'),
      ("”。点击后弹出保存对话框，选定路径即可把整份报告输出为 PDF 文件。", '')])
para("PDF 的内容与点击“打印”得到的纸质报告完全一致：生成同一份 Excel 报告，发送同一个打印作业（宿主窗体页 + 串接的报告页），"
     "只是把输出目标改为 Windows 自带的 “Microsoft Print to PDF” 驱动，并启用打印到文件。")

h2("5.2 默认文件名规则")
rich([("对话框的默认文件名取自被分析记录本身的文件名，并附加 “", ''), ("-S", 'c'), ("”（Stress）标记：", '')])
table(
    ["原始记录文件", "默认 PDF 文件名"],
    [
        ["`朱元洪-20260726-143830-男-56岁.XML`", "`朱元洪-20260726-143830-男-56岁-S.pdf`"],
        ["`朱元洪-20260726-143830-男-56岁_bsp`", "`朱元洪-20260726-143830-男-56岁-S.pdf`"],
    ],
    [7.9, 7.9],
)
rich([("已保存的 ", ''), ("_bsp", 'c'), (" 记录会映射回同一个基础文件名。为此 ", ''),
      ("TestManager", 'c'), (" 记录了当前测试的来源文件（", ''),
      ("CurrentTestFile / CurrentTestBaseName", 'c'), ("），该信息为临时状态，不写入 _bsp 序列化数据。", '')])

h2("5.3 可靠性处理")
bullet_rich([("PrintForm.Execute", 'c'), (" 增加 ", ''), ("(continuation, pdfOutputPath)", 'c'),
             (" 重载；当 PDF 驱动未安装或打印作业抛出异常时返回 false。", '')])
bullet("驱动缺失时给出明确提示：“无法保存PDF：未找到打印机 Microsoft Print to PDF，请在 Windows 中启用该功能。”")
bullet_rich([("Print() 返回时文件往往尚未写完", 'b'),
             ("，因此窗体会等待打印后台处理程序（spooler）真正写完文件——文件大小稳定且句柄已释放——之后才报告成功。", '')])
bullet("“保存PDF”与“打印”共用同一套报告校验，两个按钮的可用状态保持一致。")

# ---------------------------------------------------------------- 6. 模板
h1("六、Stress 报告模板：同时支持新旧两版")

h2("6.1 背景")
rich([("现场部署更换了 Excel 报告模板 ", ''), ("Templates\\Sprint_template.xlsx", 'c'),
      ("。新版（分级版）相对旧版（传统版）有如下变化：", '')])
bullet("标题中增加医院名称；")
bullet("表头增加 ID / 门诊号 / 住院号 / 申请科室 / 运动方案 / 检查时间（分别取自 ENS 检查信息和 AnalysisTestInfo）；")
bullet("导联列由 D..O 列移动到 C..N 列；指标行起始行由第 14 行移到第 16 行；")
bullet("前两行指标名称由“阳性导联 / 临界导联”改为“第一等级关注导联 / 第二等级关注导联”。")

h2("6.2 兼容方案")
rich([("新增 ", ''), ("StressReportTemplate", 'c'),
      (" 保存两套单元格地址集合，并且", ''), ("依据工作表自身携带的标签文字", 'b'),
      ("来识别当前安装的是哪一版，而不是依据文件名。因此现场可以照旧把任意一版作为 ", ''),
      ("Templates\\Sprint_template.xlsx", 'c'), (" 部署，软件自动适配。某个单元格地址为空即表示“该版模板没有这一栏”，写入逻辑直接跳过。", '')])

h2("6.3 分级判定规则（仅新版模板）")
para("新版模板前两行指标的导联，按模板自身打印出的阈值文字来判定：")
table(
    ["指标行", "判定条件"],
    [
        ["第一等级关注导联", "相对下降 > 50%　且　绝对下降 > 1 μV"],
        ["第二等级关注导联", "相对下降 40%–50%　且　绝对下降 > 1 μV"],
    ],
    [5.0, 10.8],
)
rich([("阈值数据读自 ", ''), ("HQHandler.GetRCQRel / GetRCQDiff", 'c'),
      ("，与报告中下方“相对下降值(%)”“绝对下降值(μV)”两行显示的是同一组数值，前后自洽。", ''),
      ("旧版模板的判定逻辑保持不变", 'b'), ("（RMS 状态为 Positive / ", ''),
      ("BSPGraph.SignificantReductionLeads", 'c'), ("）。", '')])

h2("6.4 报告回读（StressExcelReportImporter）")
bullet("按所读取报告自身的版式解析，而不是按当前安装的模板版式——历史报告因此仍能正确读回。")
bullet("指标名称取自版式定义：分级版工作表把前两个标签分两行写出，直接取用会让界面表格显示错乱。")
bullet("不再在第一行“无匹配导联”处停止读取：某个指标没有匹配导联时，该行仍必须保留在表格中。")

# ---------------------------------------------------------------- 7. runtime
h1("七、工程改进：运行时文件纳入版本管理")

h2("7.1 问题")
rich([("删除 ", ''), ("bin\\", 'c'), (" 目录后重新编译，程序无法启动：", ''),
      ("Program.Main", 'c'), (" 启动时第一件事就是探测 ", ''), ("<exe目录>\\Resources\\*.lang", 'c'),
      ("，而外层 catch 会在任何窗口出现之前把异常吞进 EventLog，于是进程直接静默退出，没有任何提示。"
       "程序运行所需的 61 个文件中，只有 35 个是编译产物，其余全部是过去从发布包手工拷贝、未纳入任何版本管理的文件。", '')])

h2("7.2 解决方案")
rich([("新增 ", ''), ("runtime\\net48\\", 'c'), ("（约 33 MB），收入所有需要与 exe 同目录、但没有任何编译过程会产生的文件：", ''),
      ("Resources\\*.lang", 'c'), ("、", ''), ("Templates\\*.xlsx", 'c'), ("、", ''),
      ("x86\\libSkiaSharp.dll", 'c'), (" 以及各类没有被 ProjectReference 或 HintPath 引入的间接依赖 DLL。", '')])
rich([("原有的 ", ''), ("EnsureRuntimeFolders", 'c'), (" 生成目标已经通过 ", ''),
      ("%(RecursiveDir)", 'c'), (" 把 ", ''), ("runtime\\**\\*", 'c'),
      (" 映射到对应位置，因此路径中带上 “net48\\” 就足以让文件落到 exe 旁边——目标逻辑无需任何改动，"
       "而 !Exists 条件继续保护现场修改过的 bsp.properties 和已生成的报告不被覆盖。", '')])
rich([("验证方式：完整删除 ", ''), ("bin\\", 'c'), (" 后从零编译两次，两次均能正常打开主窗口，无需任何手工拷贝。", '')])

h2("7.3 一个容易踩坑的依赖")
rich([("hasp_windows_84934.dll", 'c'), (" 仍然是", ''), ("必需文件", 'b'), ("。", ''),
      ("BSP_Engine_Algorithm.dll", 'c'), (" 对它存在", ''), ("静态原生导入", 'b'),
      ("，因此 2026-08 移除托管 HASP 加密狗支持并没有让它变成可选项。缺少它时的报错是 ", ''),
      ("FileNotFoundException: 无法加载 AlgorithmInterface.dll 或它的某一个依赖项", 'c'),
      ("——错误信息只点名托管程序集，完全看不出真正缺的是一个原生 DLL。", '')])

h2("7.4 有意不纳入的文件")
para("以下文件仍保留在发布包中，需要时可随时取用，但不纳入 runtime\\：")
bullet_rich([("x64\\ / arm64\\", 'c'), ("：本进程是 x86，这些是无用负担（约 9 MB）；", '')])
bullet_rich([("Spire.XLS.dll", 'c'), ("：22 MB，没有任何项目或源码引用；", '')])
bullet_rich([("hasp_net_windows.dll", 'c'), ("：托管层 HASP 互操作，已无引用；", '')])
bullet_rich([(".dylib", 'c'), ("、第三方 ", ''), (".xml", 'c'), (" 文档、", ''), (".pdb", 'c'),
             ("，以及 licenseInfo / vshost / *.bkp 等工具文件。", '')])
rich([("此外，PrintPlugin 依旧只把自己的 ", ''), ("PrintPlugin.dll/.pdb", 'c'),
      (" 拷贝到共享 bin，这是有意为之：它的 NuGet 输出中有四个 ", ''), ("System.*", 'c'),
      (" 门面程序集版本比经过验证的发布集更新，而 ", ''), ("HyperQAnalysis.exe.config", 'c'),
      (" 中完全没有绑定重定向，混用会出问题。", '')])

# ---------------------------------------------------------------- 8. 交付
h1("八、交付前检查清单")
table(
    ["序号", "检查项", "期望状态"],
    [
        ["1", "app.config 中 ensMockVisitInfo", "改为 off（使用真实 ENS 数据）"],
        ["2", "app.config 中 ensHospitalName", "按现场医院填写或留空"],
        ["3", "ENS 数据库可达性", "启动后患者面板能显示门诊号/住院号"],
        ["4", "Templates\\Sprint_template.xlsx", "按现场需求放入新版或旧版模板，二者均受支持"],
        ["5", "Microsoft Print to PDF 打印机", "已在 Windows 功能中启用（“保存PDF”依赖它）"],
        ["6", "hasp_windows_84934.dll", "存在于 exe 同目录（原生依赖，不可删除）"],
        ["7", "清空 bin 后重新编译", "能正常启动主窗口，无需手工拷贝运行时文件"],
        ["8", "静息记录归属", "无运动阶段的 Edan 记录不出现在本软件“打开测试”中"],
    ],
    [1.4, 7.2, 7.2],
)

# ---------------------------------------------------------------- 附录 bsp.properties
h1("附录 A、bsp.properties 配置文件字段说明")
para("本附录描述软件配置文件 bsp.properties 的现状（并非本期改动内容），供现场部署与调参时查阅。")

h2("A.1 文件位置与加载方式")
rich([("路径由 ", ''), ("BSPAppSettings.GetPropFile()", 'c'), (" 给出，为 ", ''),
      ("<exe目录>\\..\\Config\\bsp.properties", 'c'), ("，即与 exe 目录同级的 Config\\ 子目录"
      "（开发环境下为 bin\\x86\\Debug\\Config\\）。该文件由仓库中的 runtime\\Config\\ 模板在编译时恢复，"
      "且恢复条件为“文件不存在时才拷贝”，因此现场修改过的配置不会被编译覆盖。", '')])
rich([("图形界面（", ''), ("Program.Main", 'c'), ("）和命令行分析程序（", ''),
      ("HyperQAnalysisCli", 'c'), ("）启动时都调用 ", ''), ("BSPAppSettings.InitSettings()", 'c'),
      (" 读取同一个文件，两者的分析参数因此完全一致。", '')])

h2("A.2 文件格式")
bullet("每行一个配置项，形如“键 值”，键与值之间用一个或多个空格或制表符分隔。")
bullet_rich([("键名", 'b'), ("不区分大小写", 'b'), ("（解析时统一转大写比较）。", '')])
bullet_rich([("值", 'b'), ("取该行第一个非空白字段的起始位置直到行尾，并去除首尾空白——因此", ''),
             ("值本身允许包含空格", 'b'), ("，路径和日期格式串可以直接写。", '')])
bullet("单行解析失败只写入日志并跳过，不影响其余配置项；整个文件缺失或不可读也不报错，所有配置退回内置默认值。")
bullet("程序写回配置时按键名整行覆盖；文件中原本没有该键，则追加到文件末尾。")

h2("A.3 分析参数（启动及修改后下发给原生算法引擎）")
table(
    ["键名", "含义", "默认值", "取值范围", "修改途径"],
    [
        ["`HQ_ABS_REDUCTION`", "HyperQ 绝对下降阈值（μV）", "1", "大于 0 且小于 10，允许小数", "设置窗口"],
        ["`HQ_REL_REDUCTION`", "HyperQ 相对下降阈值（%）", "50", "1 ~ 100", "设置窗口"],
        ["`HQ_MAX_QRS`", "QRS 感兴趣区最大宽度（ms）", "119", "整数 1 ~ 500", "设置窗口"],
        ["`HQ_MIN_POS_LEADS`", "判定患者为阳性所需的最少阳性导联数", "3", "1 ~ 12", "设置窗口"],
        ["`HQ_MIN_VALID_LEADS`", "判定结果“非显著”所需的最少有效导联数", "9", "1 ~ 12", "设置窗口"],
        ["`HQ_ONSET`", "HyperQ 分析窗起点相对 QRS 的偏移（ms）", "-100", "整数 -150 ~ 0", "设置窗口"],
        ["`HQ_OFFSET`", "HyperQ 分析窗终点相对 QRS 的偏移（ms）", "20", "整数 0 ~ 150", "设置窗口"],
        ["`FILTER_POWERLINE`", "工频干扰滤波频率（Hz）", "50", "50 或 60（下拉选择）", "设置窗口"],
    ],
    [3.1, 4.9, 1.6, 3.4, 2.8],
)
note("说明：文件中现存的示例值 HQ_MAX_QRS 110 与内置默认值 119 并不相同——文件中出现的键一律以文件为准，"
     "只有文件中没有出现的键才使用内置默认值。")

h2("A.4 系统与界面参数")
table(
    ["键名", "含义", "默认值", "修改途径"],
    [
        ["`SHORT_DATE_FORMAT`", "界面与报告的短日期显示格式", "`dd/MM/yyyy`", "设置窗口下拉；帮助菜单可切换为 yyyy/MM/dd"],
        ["`LONG_DATE_FORMAT`", "长日期格式。当前版本无任何代码读取该键，属遗留项，修改不产生任何效果", "（无）", "仅手工编辑（改了也不生效）"],
        ["`FILES_DIRECTORY`", "数据文件默认目录，“打开测试”从这里检索记录", "`C:\\Temp`", "在“打开测试”对话框中切换目录时自动写回"],
        ["`PROTOCOL`", "运动方案名称；Edan 记录本身不含方案信息时用该值填充", "`Bruce`", "设置窗口"],
        ["`SETTING_PASSWORD`", "打开“设置”对话框的口令，明文保存", "`HyperQ`", "仅手工编辑"],
        ["`PASSWORD`", "登录口令的 SHA-256 摘要（不保存明文）", "HyperQ 的 SHA-256 摘要", "菜单中的“修改密码”"],
        ["`USERNAME`", "登录用户名（启用登录时与 PASSWORD 一同校验）", "`BSP`", "仅手工编辑（界面无入口）"],
        ["`LICENSE`", "产品授权密钥", "`NULL`", "授权对话框验证通过后自动写回"],
    ],
    [3.1, 5.9, 2.5, 4.3],
)
rich([("关于 ", ''), ("LICENSE", 'c'), (" 的判定逻辑：只有当", ''),
      ("注册表授权中已无可用次数", 'b'), ("、", ''), ("且", 'b'), (" 该键的值不是 ", ''),
      ("NULL", 'c'), ("、", ''), ("且", 'b'),
      (" 已保存的密钥对本机校验不通过时，程序才会弹出授权对话框要求重新输入。该键缺失或为 NULL 时这一校验被直接跳过。", '')])

h2("A.5 与原生算法引擎参数的对应关系")
para("设置被修改后，程序调用 SetPropertyToEngine 把下列参数下发给原生算法引擎：")
table(
    ["bsp.properties 键名", "引擎参数名"],
    [
        ["`HQ_ABS_REDUCTION`", "`HQ_MinAbsReduction`"],
        ["`HQ_REL_REDUCTION`", "`HQ_MinRelReduction`"],
        ["`HQ_MAX_QRS`", "`HQ_MaxQRSROI`"],
        ["`HQ_MIN_POS_LEADS`", "`HQ_MinOfSHRLeadsForSHRPatient`"],
        ["`HQ_MIN_VALID_LEADS`", "`HQ_MinValidLeadForNonSignificant`"],
        ["`HQ_ONSET`", "`HQ_TimeFrameStartShift`"],
        ["`HQ_OFFSET`", "`HQ_TimeFrameEndShift`"],
        ["`FILTER_POWERLINE`", "`ECG_Powerline5060`"],
        ["（无对应键，固定下发）", "HQ_AdjLowHRAlg，固定下发 1"],
    ],
    [7.9, 7.9],
)
note("参数下发只影响之后进行的分析；已经保存的 _bsp 结果不会自动改变，需要重新分析才能得到按新参数计算的结果。")

h2("A.6 当前随仓库发布的文件内容")
table(
    ["行", "内容"],
    [
        ["1", "`HQ_ABS_REDUCTION  1`"],
        ["2", "`HQ_REL_REDUCTION  50`"],
        ["3", "`HQ_MAX_QRS 110`"],
        ["4", "`HQ_MIN_POS_LEADS  3`"],
        ["5", "`HQ_MIN_VALID_LEADS  9`"],
        ["6", "`HQ_ONSET  -100`"],
        ["7", "`HQ_OFFSET  20`"],
        ["8", "`FILTER_POWERLINE 50`"],
        ["9", "`SHORT_DATE_FORMAT dd/MM/yyyy`"],
        ["10", "`LONG_DATE_FORMAT   dd/MM/yyyy HH:mm`"],
        ["11", "`FILES_DIRECTORY D:\\testData`"],
        ["12", "`SETTING_PASSWORD HyperQ`"],
        ["13", "`PROTOCOL Bruce119`"],
    ],
    [1.4, 14.4],
)
note("交付提醒：FILES_DIRECTORY 当前指向开发用的 D:\\testData，SETTING_PASSWORD 为默认口令 HyperQ，"
     "均需按现场情况调整。文件中没有 PASSWORD / USERNAME / LICENSE 三个键，它们将使用内置默认值，"
     "并在用户改密码或输入授权码后由程序自动追加。")

import sys

out = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                   "HyperQAnalysis近期功能说明书_20260903-20260906.docx")
if len(sys.argv) > 1:
    out = os.path.abspath(sys.argv[1])
tmp = out + ".tmp"
doc.save(tmp)
try:
    os.replace(tmp, out)
except PermissionError:
    print("目标文件被占用（Word 打开中），已生成到:", tmp)
    raise SystemExit(1)
print(out)
