// Generates HyperQStress\doc\HyperQAnalysisCli用户手册.docx (Chinese user manual).
// Run: npm install docx (in any folder), then: node make_cli_manual.js "<path>HyperQAnalysisCli用户手册.docx"
const fs = require('fs');
const path = require('path');
const {
  Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell, WidthType,
  ShadingType, AlignmentType, HeadingLevel, LevelFormat, BorderStyle, PageBreak,
  TableOfContents, Footer, PageNumber, Header,
} = require('docx');

const OUT = process.argv[2];
const SONG = '宋体', HEI = '微软雅黑', MONO = 'Consolas';
const W = 9026; // A4 text width with 1" margins (DXA)

const run = (t, o = {}) => new TextRun({ text: t, font: { ascii: o.mono ? MONO : (o.font || SONG), eastAsia: o.font || SONG, hAnsi: o.mono ? MONO : (o.font || SONG) }, size: o.size || 21, bold: o.bold, color: o.color });
// Inline markup: `code` -> monospace, **bold** -> bold
function rich(text, o = {}) {
  const parts = text.split(/(`[^`]+`|\*\*[^*]+\*\*)/).filter(Boolean);
  return parts.map(p => p.startsWith('`') ? run(p.slice(1, -1), { ...o, mono: true, color: '1F4E79' })
    : p.startsWith('**') ? run(p.slice(2, -2), { ...o, bold: true }) : run(p, o));
}
const P = (text, o = {}) => new Paragraph({ children: rich(text, o), spacing: { after: 120, line: 320 }, alignment: o.align });
const H1 = t => new Paragraph({ heading: HeadingLevel.HEADING_1, children: [run(t, { font: HEI, size: 30, bold: true, color: '1F3864' })] });
const H2 = t => new Paragraph({ heading: HeadingLevel.HEADING_2, children: [run(t, { font: HEI, size: 25, bold: true, color: '2E5597' })] });
const B = (text, level = 0) => new Paragraph({ numbering: { reference: 'bul', level }, children: rich(text), spacing: { after: 80, line: 300 } });
const N = (text, ref) => new Paragraph({ numbering: { reference: ref, level: 0 }, children: rich(text), spacing: { after: 80, line: 300 } });
const CODE = lines => lines.map((l, i) => new Paragraph({
  children: [run(l || ' ', { mono: true, size: 19 })],
  shading: { type: ShadingType.CLEAR, fill: 'F2F2F2', color: 'auto' },
  border: { left: { style: BorderStyle.SINGLE, size: 12, color: '8EA9DB', space: 6 } },
  spacing: { before: i === 0 ? 60 : 0, after: i === lines.length - 1 ? 160 : 0 },
  indent: { left: 200 },
}));
const NOTE = (label, text, fill = 'FFF4E5', bar = 'E69138') => new Paragraph({
  children: [run(label + '：', { bold: true, font: HEI }), ...rich(text)],
  shading: { type: ShadingType.CLEAR, fill, color: 'auto' },
  border: { left: { style: BorderStyle.SINGLE, size: 18, color: bar, space: 6 } },
  spacing: { before: 80, after: 160, line: 300 }, indent: { left: 200, right: 100 },
});

function table(widths, rows) {
  const border = { style: BorderStyle.SINGLE, size: 4, color: 'A6A6A6' };
  const borders = { top: border, bottom: border, left: border, right: border };
  return new Table({
    width: { size: widths.reduce((a, b) => a + b, 0), type: WidthType.DXA },
    columnWidths: widths,
    rows: rows.map((r, ri) => new TableRow({
      tableHeader: ri === 0,
      children: r.map((c, ci) => new TableCell({
        width: { size: widths[ci], type: WidthType.DXA }, borders,
        shading: ri === 0 ? { type: ShadingType.CLEAR, fill: 'D9E2F3', color: 'auto' } : undefined,
        margins: { top: 60, bottom: 60, left: 100, right: 100 },
        children: String(c).split('\n').map(line => new Paragraph({ children: rich(line, { bold: ri === 0, size: 19, font: ri === 0 ? HEI : SONG }), spacing: { after: 0, line: 280 } })),
      })),
    })),
  });
}
const gap = () => new Paragraph({ children: [], spacing: { after: 80 } });

const body = [];
const add = (...x) => body.push(...x.flat());

// ---------- Cover ----------
add(
  new Paragraph({ children: [], spacing: { before: 2600 } }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 240 }, children: [run('HyperQ 运动负荷心电分析', { font: HEI, size: 36, color: '2E5597' })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 240 }, children: [run('HyperQAnalysisCli 命令行分析工具', { font: HEI, size: 48, bold: true, color: '1F3864' })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 1600 }, children: [run('用 户 手 册', { font: HEI, size: 40, color: '1F3864' })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 120 }, children: [run('适用程序：HyperQAnalysisCli.exe（HyperQ Analyzer-Stress 3.1.1，x64）', { size: 22 })] }),
  new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 120 }, children: [run('文档日期：2026-11-25', { size: 22 })] }),
  new Paragraph({ children: [new PageBreak()] }),
  new Paragraph({ children: [run('目  录', { font: HEI, size: 30, bold: true, color: '1F3864' })], alignment: AlignmentType.CENTER, spacing: { after: 200 } }),
  new TableOfContents('目录', { hyperlink: true, headingStyleRange: '1-2' }),
  new Paragraph({ children: [new PageBreak()] }),
);

// ---------- 1 概述 ----------
add(
  H1('1  概述'),
  P('HyperQAnalysisCli.exe 是 HyperQ 运动负荷心电分析软件（HyperQAnalysis.exe）的**命令行版本**。它不打开任何窗口，对运动负荷心电记录执行与图形界面完全相同的高频 QRS（HF-QRS）分析，并在记录文件旁写出同样的结果文件 `<文件名>_bsp`。'),
  P('适用场景：'),
  B('一次性分析大量历史记录（可指定整个文件夹，自动包含所有子文件夹）；'),
  B('由服务器、计划任务或其他程序（如 HyperQ 批量分析 HyperQBatch.exe）自动调用；'),
  B('在多核电脑上并行分析多个记录，缩短总耗时。'),
  P('分析得到的 `_bsp` 文件可以直接在 HyperQAnalysis.exe 的“打开测试”中打开查看，也可以交给报告命令行工具 HyperQReportCli.exe 生成 Excel 与 PDF 报告。'),
  NOTE('说明', '本工具只做分析，不生成报告、不打印。静息心电记录请使用静息分析的命令行工具 HyperQAnalysisRestCli.exe。', 'E8F1FB', '5B9BD5'),
);

// ---------- 2 运行环境 ----------
add(
  H1('2  运行环境与程序位置'),
  H2('2.1  运行环境'),
  B('64 位 Windows 10 / Windows 11；'),
  B('.NET Framework 4.8；'),
  B('本机已安装有效的 HyperQ 运动负荷分析许可证（见第 6 章）。'),
  P('本工具不需要登录 HyperQ 工作站（启动器），也不需要连接 ENS 数据库。'),
  H2('2.2  程序位置'),
  P('HyperQAnalysisCli.exe 随软件安装包一起提供，与运动分析程序位于同一文件夹：'),
  table([3400, 5626], [
    ['位置', '说明'],
    ['`HyperBio HyperQ Analyzer\\Analyzer Stress\\bin\\`', '运动分析程序文件夹（推荐使用）'],
    ['`HyperBio HyperQ Analyzer\\System\\stresslib\\`', '工作站内部使用的副本；HyperQ 批量分析调用此处的程序'],
  ]),
  gap(),
  NOTE('注意', '请勿把 HyperQAnalysisCli.exe 单独复制到其他文件夹运行。它需要同一文件夹中的动态库、`Resources\\` 语言文件，以及上一级的 `Config\\bsp.properties` 分析参数文件。'),
);

// ---------- 3 命令格式 ----------
add(
  H1('3  命令格式'),
  CODE(['HyperQAnalysisCli.exe [-force] [-parallel N] [-lang cn|en] <记录文件.xml | 文件夹> ...']),
  P('参数可按任意顺序书写；可以同时给出多个文件和文件夹。路径中含有空格或中文时，请用双引号（PowerShell 中也可用单引号）括起来。'),
  table([2000, 7026], [
    ['参数', '作用'],
    ['`<记录文件.xml>`', '要分析的运动负荷心电记录。设备格式自动识别（见第 4 章）。结果 `<文件名>_bsp` 写在记录文件旁。'],
    ['`<记录文件.dat>`', '理邦 SE-1515 原始记录。程序自动改用同名的 `.xml` 文件（两者须在同一文件夹）。'],
    ['`<文件夹>`', '分析该文件夹**及其所有子文件夹**中的全部 `.xml` 文件。'],
    ['`-force`', '强制重新分析：即使已存在 `_bsp` 结果文件，也重新分析并覆盖。不加此参数时，已有结果的记录会被跳过。'],
    ['`-parallel N`', '同时分析 N 个记录（仅在有多个记录时生效），默认 1。每个记录在独立的进程中分析。'],
    ['`-lang cn|en`', '结果语言：`cn` 中文（默认），`en` 英文。影响写入 `_bsp` 的结论文字和控制台显示。'],
    ['`-help`（或 `-h`、`/?`）', '显示命令帮助后退出。'],
  ]),
  gap(),
  H2('3.1  在哪里运行'),
  P('可在“命令提示符”或 Windows PowerShell 中运行。在 PowerShell 中，请先进入程序文件夹，再用 `& .\\HyperQAnalysisCli.exe ...` 的形式调用，例如：'),
  CODE([
    'cd "C:\\HyperBio HyperQ Analyzer\\Analyzer Stress\\bin"',
    '& .\\HyperQAnalysisCli.exe "D:\\testData\\张三_运动.xml"',
  ]),
  P('（安装路径以实际安装为准。）'),
);

// ---------- 4 输入 ----------
add(
  H1('4  输入文件'),
  H2('4.1  支持的记录格式'),
  P('程序根据文件内容自动识别设备类型，无需指定：'),
  table([3200, 5826], [
    ['设备 / 格式', '需要的文件'],
    ['理邦（Edan）HL7 aECG / FDA-XML 导出', '一个 `.xml` 文件（含运动时间 exerciseTime）'],
    ['理邦 SE-1515 原始记录', '`<名称>.dat` 与同名 `<名称>.xml`，放在同一文件夹'],
    ['席勒（Schiller）', '`.xml` 与对应的 `.ful` 数据文件'],
    ['GE、Norav、Beecardia、博英（Biomedical）、LandCom', '各设备导出的 `.xml` 记录（及其数据文件）'],
  ]),
  gap(),
  B('记录时长不得超过 **60 分钟**，超过时报错“数据时长不能超过60分钟”。'),
  B('请只提供**运动负荷**记录。静息记录请用 HyperQAnalysisRestCli.exe 分析。'),
  B('无法识别为心电记录的 `.xml`（例如其他程序的配置文件）会报错“cannot parse metadata”，不影响其他文件的分析。'),
  H2('4.2  文件夹输入'),
  P('给出文件夹时，程序会逐层查找其下所有子文件夹中的 `.xml` 文件，并按完整路径排序后依次分析；结果仍分别写在每个记录旁边。'),
  P('某个子文件夹没有读取权限时，程序显示 `WARNING: cannot read <文件夹>: <原因>`，只跳过该文件夹，其余文件照常分析。'),
  P('同一个文件被多次给出（例如既单独列出又包含在文件夹中）时，只分析一次。'),
);

// ---------- 5 输出 ----------
add(
  H1('5  分析结果'),
  H2('5.1  结果文件'),
  P('每个记录分析成功后，在记录所在文件夹生成结果文件 `<记录文件名>_bsp`（无扩展名），例如 `张三_运动.xml` → `张三_运动_bsp`。其内容与图形界面分析得到的结果相同，可在 HyperQAnalysis.exe 中打开，或用 HyperQReportCli.exe 生成报告。'),
  NOTE('注意', '请确保对记录所在文件夹有写权限；只读文件夹（如光盘、受保护的共享目录）无法写出结果。'),
  H2('5.2  控制台输出'),
  P('程序在控制台中逐个文件报告结果：'),
  table([3800, 5226], [
    ['输出', '含义'],
    ['`OK (12.3s): <_bsp路径>  [结论]`', '分析成功，括号内为耗时，方括号内为 HyperQ 结论'],
    ['`SKIP (cached): <_bsp路径>`', '已存在结果文件，未重新分析（需要重新分析请加 `-force`）'],
    ['`ERROR: ...`', '该文件分析失败，原因见第 9 章'],
    ['`WARNING: cannot read ...`', '某个文件夹无法读取，已跳过'],
    ['`Batch done in 85.2s: 18 succeeded, 2 failed (20 file(s), 4 parallel)`', '多文件分析结束时的汇总：总耗时、成功数、失败数、文件数、并行数'],
  ]),
  gap(),
  H2('5.3  结论文字'),
  P('OK 行方括号中的结论（中文）有以下几种：'),
  table([4200, 4826], [
    ['结论', '含义'],
    ['HyperQ重大变化', 'HyperQ 阳性：阳性导联数达到设定的最少阳性导联数（默认 3 个）'],
    ['HyperQ变化处于正常范围内', 'HyperQ 阴性'],
    ['HyperQ阴性（查看数据）', 'HyperQ 阴性，建议查看数据'],
    ['以下因素可能影响结果，请结合临床综合判断', '结果不确定或无法给出（如心率增加不足、宽 QRS、信号质量欠佳、休息期或恢复期过短、起止点无效等），具体原因写在 `_bsp` 中，可在分析软件中查看'],
  ]),
  gap(),
  NOTE('提示', '每个导联的阳性 / 临界 / 噪声状态在 HyperQAnalysis.exe 中打开测试时，会按当时的分析参数重新判定。'),
);

// ---------- 6 许可证 ----------
add(
  H1('6  许可证与计次'),
  P('命令行工具与 HyperQAnalysis.exe 使用**同一个**本机软件许可证和同一个剩余测试次数。'),
  B('**每个记录只在第一次分析时扣除 1 次**测试次数。之后对同一记录再次分析（使用 `-force`、删除 `_bsp` 后重新分析、改名后再分析等）不再扣次。'),
  B('内容不同的记录（包括被修改过的记录）按新记录计次。'),
  B('已存在 `_bsp` 而被跳过（SKIP）的记录不扣次。'),
  B('使用 `-parallel` 并行分析时，计次同样准确，多个进程不会互相冲突。'),
  P('剩余次数用完时，程序报错：'),
  CODE(['ERROR: no license tests remaining (run the HyperQAnalysis GUI to enter a new license key)']),
  P('此时请联系 BSP 销售代表获取新的产品密钥，然后在 HyperQAnalysis.exe 中输入（帮助 → 更新许可证）。命令行工具本身不能输入密钥。'),
  NOTE('说明', '在本软件升级之前已分析过的记录未登记在计次记录中，升级后第一次重新分析时会再扣除 1 次。更换电脑网卡后，之前的计次记录失效（与许可证密钥相同）。'),
);

// ---------- 7 示例 ----------
add(
  H1('7  使用示例'),
  P('以下示例均在程序文件夹中的 PowerShell 内运行。'),
  H2('7.1  分析单个记录'),
  CODE(['& .\\HyperQAnalysisCli.exe "D:\\testData\\20261120\\张三_运动.xml"']),
  P('输出示例：'),
  CODE(['OK (6.8s): D:\\testData\\20261120\\张三_运动_bsp  [HyperQ变化处于正常范围内]']),
  H2('7.2  分析理邦 SE-1515 原始记录'),
  CODE(['& .\\HyperQAnalysisCli.exe "D:\\SE-1515\\DATA\\0001.dat"']),
  P('程序会分析同一文件夹中的 `0001.xml`，结果为 `0001_bsp`。'),
  H2('7.3  分析整个文件夹（含子文件夹），4 个并行'),
  CODE(['& .\\HyperQAnalysisCli.exe -parallel 4 "D:\\testData"']),
  P('已有结果的记录会显示 SKIP 并跳过，只分析新记录。'),
  H2('7.4  强制重新分析'),
  P('修改了分析参数（见第 8 章）后，希望已有结果按新参数重新生成：'),
  CODE(['& .\\HyperQAnalysisCli.exe -force -parallel 4 "D:\\testData\\20261120"']),
  H2('7.5  同时给出多个文件和文件夹，英文结果'),
  CODE(['& .\\HyperQAnalysisCli.exe -lang en "D:\\a\\test1.xml" "D:\\a\\test2.xml" "D:\\b"']),
  H2('7.6  在批处理脚本中判断结果'),
  P('PowerShell 中可通过 `$LASTEXITCODE` 读取退出代码（见第 9 章）：'),
  CODE([
    '& .\\HyperQAnalysisCli.exe -parallel 4 "D:\\testData"',
    'if ($LASTEXITCODE -ne 0) { Write-Host "有记录分析失败，退出代码 $LASTEXITCODE" }',
  ]),
  H2('7.7  选择并行数'),
  B('每个并行任务都是一个独立进程，并占用一定内存（较长的运动记录约数百 MB）。'),
  B('一般取 CPU 核心数的一半到全部即可，例如 8 核电脑取 4～8。内存较小的电脑请适当减小。'),
  B('记录存放在网络共享盘时，并行过多可能受网络速度限制，建议先复制到本地硬盘再分析。'),
);

// ---------- 8 参数 ----------
add(
  H1('8  分析参数'),
  P('分析参数与 HyperQAnalysis.exe 共用，保存在程序文件夹上一级的 `Config\\bsp.properties` 中（即 `Analyzer Stress\\Config\\bsp.properties`）。可在 HyperQAnalysis.exe 的“设置”中修改，修改后命令行工具下次运行即按新参数分析。与分析结果有关的主要参数：'),
  table([2900, 1300, 4826], [
    ['参数', '默认值', '说明'],
    ['`HQ_ABS_REDUCTION`', '1', '阳性导联的 HF-QRS 绝对下降阈值（µV）'],
    ['`HQ_REL_REDUCTION`', '50', '阳性导联的 HF-QRS 相对下降阈值（%），程序会按峰值心率与年龄自动微调'],
    ['`HQ_MIN_POS_LEADS`', '3', '判定 HyperQ 阳性所需的最少阳性导联数'],
    ['`HQ_MAX_QRS`', '110', 'QRS 时限上限（ms），超过时提示宽 QRS'],
    ['`HQ_ONSET` / `HQ_OFFSET`', '-100 / 20', '高频 QRS 分析窗口相对 QRS 的起点 / 终点（ms）'],
    ['`FILTER_POWERLINE`', '50', '工频滤波频率（Hz）'],
    ['`PROTOCOL`', '（空）', '记录本身不带运动方案时使用的默认方案'],
  ]),
  gap(),
  NOTE('注意', '已存在的 `_bsp` 不会因参数修改而自动更新。需要按新参数重新生成时，请使用 `-force`（不额外扣次）。'),
);

// ---------- 9 退出代码与错误 ----------
add(
  H1('9  退出代码与错误处理'),
  H2('9.1  退出代码'),
  table([1600, 7426], [
    ['退出代码', '含义'],
    ['0', '全部成功（含因已有结果而跳过的记录），或只显示了帮助'],
    ['1', '没有给出任何输入文件或文件夹（同时显示帮助）'],
    ['2', '文件错误：文件不存在、找不到任何 .xml、无法识别的记录、记录超过 60 分钟'],
    ['3', '许可证剩余次数不足'],
    ['4', '分析失败或结果保存失败'],
  ]),
  gap(),
  P('分析多个记录时，单个记录失败不会中断其他记录；最终退出代码取所有失败中最大的一个。'),
  H2('9.2  常见错误信息'),
  table([3700, 5326], [
    ['错误信息', '原因与处理'],
    ['`ERROR: file not found: ...`', '路径错误或文件不存在。检查路径，含空格时加引号。'],
    ['`ERROR: no .xml input files found`', '给出的文件夹中没有 .xml 文件。'],
    ['`ERROR: cannot parse metadata: ...`', '文件不是可识别的心电记录，或文件损坏；席勒记录缺少 .ful，或 SE-1515 的 .xml 旁缺少 .dat。'],
    ['`ERROR: 数据时长不能超过60分钟: ...`', '记录超过 60 分钟，无法分析。'],
    ['`ERROR: no license tests remaining ...`', '许可证次数用完，见第 6 章。'],
    ['`ERROR: analysis failed for ...`', '记录无法完成分析（例如数据过短或信号严重异常）。可在 HyperQAnalysis.exe 中打开该记录确认。'],
    ['`ERROR: analysis completed but saving results failed ...`', '分析完成但无法写出 `_bsp`：检查文件夹写权限和磁盘空间。'],
    ['`ERROR: analysis process for ... exited with code ...`', '并行分析时该记录的分析进程异常退出。可单独重新分析该记录；若仍失败，请将日志发给技术支持。'],
  ]),
  gap(),
);

// ---------- 10 日志 ----------
add(
  H1('10  日志'),
  P('程序运行日志写在程序文件夹的 `log\\` 子文件夹中，每天一个文件：'),
  CODE(['log\\log-hyperQCli.<yyyyMMdd>.txt     例如 log\\log-hyperQCli.20261125.txt']),
  B('日志记录启动参数、许可证计次（不记录密钥）、分析过程和错误信息；同一时间运行的多个进程共用同一个日志文件。'),
  B('日志内容同时显示在控制台中。'),
  B('并行分析时，程序在 `log\\engine\\slot1`、`slot2` … 中为各进程建立工作文件夹，可随时删除。'),
  P('联系技术支持时，请提供出错当天的日志文件以及出错的记录文件名。'),
);

// ---------- 11 FAQ ----------
add(
  H1('11  常见问题'),
  P('**问：为什么记录显示 SKIP，没有重新分析？**'),
  P('答：该记录旁已有 `_bsp` 结果文件。需要重新分析时加 `-force`，或先删除对应的 `_bsp`。重新分析不扣次。'),
  P('**问：命令行分析的结果与图形界面分析的结果一样吗？**'),
  P('答：一样。两者使用相同的分析引擎和相同的 `bsp.properties` 参数，写出的 `_bsp` 内容一致（仅唯一编号和创建时间不同）。'),
  P('**问：分析过程中能否同时打开 HyperQAnalysis.exe？**'),
  P('答：可以。但请不要在分析过程中打开、移动或删除正在被分析的记录文件。'),
  P('**问：如何生成报告？**'),
  P('答：用 HyperQReportCli.exe 处理 `_bsp` 文件生成 Excel 与 PDF，或在 HyperQAnalysis.exe 中打开测试后使用“报告预览”。需要分析与报告一体完成时，可使用工作站中的 HyperQ 批量分析（HyperQBatch.exe）。'),
  P('**问：控制台中的中文显示为乱码怎么办？**'),
  P('答：程序以 UTF-8 输出。在旧版“命令提示符”中可先执行 `chcp 65001`，或改用 PowerShell / Windows 终端。结果文件不受影响。'),
  P('**问：结论为英文，如何改为中文？**'),
  P('答：去掉 `-lang en` 或改为 `-lang cn` 后用 `-force` 重新分析。'),
);

const doc = new Document({
  creator: 'BSP', title: 'HyperQAnalysisCli 用户手册',
  styles: {
    default: { document: { run: { font: SONG, size: 21 } } },
    paragraphStyles: [
      { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true, run: { font: HEI, size: 30, bold: true }, paragraph: { spacing: { before: 360, after: 180 }, keepNext: true, outlineLevel: 0 } },
      { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true, run: { font: HEI, size: 25, bold: true }, paragraph: { spacing: { before: 240, after: 120 }, keepNext: true, outlineLevel: 1 } },
    ],
  },
  numbering: { config: [{ reference: 'bul', levels: [
    { level: 0, format: LevelFormat.BULLET, text: '•', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 520, hanging: 260 } } } },
    { level: 1, format: LevelFormat.BULLET, text: '–', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 1040, hanging: 260 } } } },
  ] }] },
  sections: [{
    properties: { page: { margin: { top: 1440, bottom: 1440, left: 1440, right: 1440 } }, titlePage: true },
    headers: { default: new Header({ children: [new Paragraph({ alignment: AlignmentType.RIGHT, children: [run('HyperQAnalysisCli 命令行分析工具 用户手册', { size: 17, color: '7F7F7F' })] })] }) },
    footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [new TextRun({ children: ['第 ', PageNumber.CURRENT, ' 页'], size: 18, color: '7F7F7F' })] })] }) },
    children: body,
  }],
  features: { updateFields: true },
});

Packer.toBuffer(doc).then(buf => { fs.writeFileSync(OUT, buf); console.log('written', OUT, buf.length); });
