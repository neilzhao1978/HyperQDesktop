'use strict';
const I18n = (() => {
  const preferred = (navigator.languages?.length ? navigator.languages : [navigator.language])
    .find(language => /^(zh|en)(-|$)/i.test(language || '')) || 'en';
  const chinese = /^zh(-|$)/i.test(preferred);
  const locale = chinese ? 'zh-CN' : 'en';
  const messages = {
    title: ['HyperQ · Analysis agent', 'HyperQ · 自动分析'],
    brand: ['/ Analysis agent', '/ 自动分析'],
    eyebrow: ['AUTOMATIC ANALYSIS', '自动分析'],
    heading: ['Recordings analyzed in the background.', '心电记录后台自动分析与出报告。'],
    description: ['The service follows BspUniform\'s folder settings and invokes the Stress and Rest CLI tools automatically to generate _bsp, Excel, and PDF reports.', '服务直接读取 BspUniform 主程序配置，在后台自动调用运动与静息 CLI 生成 _bsp 分析结果、Excel 表格和 PDF 报告。'],
    configTitle: ['Configuration', '当前配置'],
    readOnlyBadge: ['Read-only · Synced with BspUniform', '只读 · 同步自 BspUniform 设置'],
    readOnlyHint: ['All paths below are read directly from BspUniform1.exe.config. To change them, update Settings in the BspUniform launcher—this service picks up changes automatically.', '以下路径均只读自 BspUniform1.exe.config。如需更改，请在 BspUniform 主程序“设置”中修改并保存，本服务会自动同步。'],
    cfgSource: ['BspUniform configuration file', 'BspUniform 配置文件'],
    cfgStressFolder: ['Stress watch folder', '运动数据监视目录'],
    cfgRestFolder: ['Rest watch folder', '静息数据监视目录'],
    cfgReportDir: ['Report output folder', '报告输出目录'],
    cfgBesideBsp: ['Saved next to each _bsp file (PdfFilesPath not set)', '保存在各记录 _bsp 同一目录下（PdfFilesPath 未设置）'],
    cfgSaveExcel: ['Save Excel report (.xlsx)', '同时保存 Excel 报告（.xlsx）'],
    cfgSaveExcelOn: ['Save both PDF and Excel (.xlsx) reports', '同时保存 PDF 与 Excel（.xlsx）报告'],
    cfgSaveExcelOff: ['Save PDF report only (do not keep .xlsx)', '仅保存 PDF 报告（不保留 .xlsx）'],
    cfgEnabled: ['Enabled', '已开启'],
    cfgDisabled: ['PDF only', '仅 PDF'],
    cfgNotSet: ['Not set', '未设置'],
    cfgStressCli: ['Stress CLI folder (Analysis & Report)', '运动分析与报告 CLI 目录'],
    cfgRestCli: ['Rest CLI folder (Analysis & Report)', '静息分析与报告 CLI 目录'],
    cfgLicenseThreshold: ['Low-license reminder threshold', '授权余量提醒阈值'],
    cfgDbPath: ['Local database file', '本地数据库文件'],
    cfgThresholdValue: ['Below {count} tests (once daily)', '低于 {count} 次时提醒（每天一次）'],
    cfgThresholdDisabled: ['Disabled (0)', '已关闭（0）'],
    licLowBanner: ['Low license warning: {parts} (below threshold {threshold}). Please top up soon.', '授权余量不足：{parts}（低于提醒阈值 {threshold} 次），请及时联系补充授权。'],
    licLowStressPart: ['Stress {count} left', '运动分析剩余 {count} 次'],
    licLowRestPart: ['Rest {count} left', '静息分析剩余 {count} 次'],
    pathOk: ['Ready', '已就绪'],
    pathMissing: ['Not found', '未找到'],
    pathDefault: ['Default', '默认'],
    scanNow: ['Scan now', '立即扫描'],
    reloadConfig: ['Reload configuration', '重新读取配置'],
    scanTriggered: ['Scan triggered.', '已触发立即扫描。'],
    configReloaded: ['Configuration reloaded from BspUniform.', '已重新读取 BspUniform 配置。'],
    status: ['Status', '状态'],
    ready: ['Watching', '正在监视'],
    notReady: ['Check paths', '请检查路径'],
    countSucceeded: ['Completed (_bsp + PDF)', '已完成（_bsp + 报告）'],
    countActive: ['Analyzing or reporting', '分析或生成报告中'],
    countWaiting: ['Waiting for companion', '等待配套文件'],
    countProblem: ['Failed or no license', '失败或授权不足'],
    licenseHeading: ['Shared software license (Stress & Rest)', '共享软件授权（与运动 / 静息分析程序共用）'],
    licStress: ['Stress analyzer', '运动负荷分析'],
    licRest: ['Rest analyzer', '静息心电分析'],
    licUnlimited: ['Unlimited', '无限次'],
    licRemaining: ['{count} left', '剩余 {count} 次'],
    licNone: ['No tests left', '未授权 / 剩余 0 次'],
    licSkipped: ['Skipped (-hqlab)', '已跳过检查 (-hqlab)'],
    machineId: ['ID: {id}', '识别号：{id}'],
    lastScan: ['Last scan {time}', '最近扫描：{time}'],
    noScan: ['Waiting for the first scan.', '等待首次扫描。'],
    rulesHint: ['For each new recording, the service calls HyperQAnalysis(Rest)Cli.exe to write <name>_bsp beside the XML and HyperQReport(Rest)Cli.exe to generate Excel (.xlsx) and PDF (.pdf) reports, sharing the same license counter and charged-recording ledger as the desktop Stress and Rest analyzers.', '对每条新记录，服务在后台依次调用 HyperQAnalysis(Rest)Cli.exe 生成 <文件名>_bsp，再调用 HyperQReport(Rest)Cli.exe 生成 Excel（.xlsx）与 PDF（.pdf）报告，并与桌面端运动、静息分析程序共享同一授权计数器及已计费记录账本。'],
    analyses: ['Latest 20 analyses', '最近 20 条分析记录'],
    refresh: ['Refresh', '刷新'],
    skipped: ['Files waiting or skipped', '等待或跳过的文件'],
    skippedHint: ['New XML/DAT files in the watched folders that are waiting for companion waveform files or could not be queued (pre-existing files and recordings that already have a _bsp file are omitted).', '监视目录中正在等待配套波形文件或无法加入队列的新增 XML/DAT 文件（启动前已存在的文件及已有 _bsp 分析结果的记录不在此列出）。'],
    noAnalyses: ['No recordings processed yet.', '尚无自动分析记录。'],
    noSkipped: ['None.', '无。'],
    statesucceeded: ['Completed', '已完成'],
    statequeued: ['Queued', '排队中'],
    stateanalyzing: ['Analyzing', '正在分析'],
    statereporting: ['Generating report', '正在生成报告'],
    statewaiting: ['Waiting', '等待配套文件'],
    statefailed: ['Failed', '失败'],
    stateno_license: ['No license', '授权不足'],
    typeStress: ['Stress', '运动'],
    typeRest: ['Rest', '静息'],
    found: ['Found {time}', '发现时间：{time}'],
    finishedAt: ['Finished {time}', '完成时间：{time}'],
    attempts: ['Attempts: {count}', '尝试次数：{count}'],
    outputsReady: ['_bsp · .xlsx · .pdf generated', '已生成 _bsp · .xlsx · .pdf'],
    outputsReadyPdfOnly: ['_bsp · .pdf generated', '已生成 _bsp · .pdf'],
    reportPath: ['PDF: {path}', 'PDF 报告：{path}'],
    retry: ['Retry', '重试'],
    retryQueued: ['Queued again.', '已重新加入队列。'],
    footer: ['Analysis agent', '自动分析程序'],
    requestFailed: ['Request failed ({status}).', '请求失败（{status}）。'],
    agentOffline: ['The agent is not responding. Check that the HyperQ Analysis Agent service is running.', '自动分析程序未响应，请检查 HyperQ Analysis Agent 服务是否正在运行。']
  };
  const errors = {
    'Empty file': '文件为空。',
    'File exceeds 512 MB limit': '文件超过 512 MB 限制。',
    'Waiting for companion .dat file': '正在等待配套的 .dat 波形文件写入完成。',
    'Waiting for companion .ful file': '正在等待配套的 .ful 波形文件写入完成。',
    'No license tests remaining for Stress': '运动分析授权次数不足，请在运动分析程序“许可证”窗口补充授权。',
    'No license tests remaining for Rest': '静息分析授权次数不足，请在静息分析程序“许可证”窗口补充授权。',
    'No data folder configured in BspUniform1.exe.config (FilePath).': 'BspUniform1.exe.config 中尚未设置数据文件路径（FilePath）。',
    'Request refused.': '请求被拒绝。',
    'Failed to fetch': '无法连接自动分析程序。',
    'NetworkError when attempting to fetch resource.': '无法连接自动分析程序。',
    'Load failed': '无法连接自动分析程序。'
  };
  function t(key, values = {}) {
    const template = messages[key]?.[chinese ? 1 : 0] || key;
    return template.replace(/\{(\w+)\}/g, (match, name) => String(values[name] ?? match));
  }
  function error(message = '') {
    if (!chinese || !message) return message;
    if (errors[message]) return errors[message];
    const missingCfg = /^Cannot read BspUniform1\.exe\.config: (.+)$/.exec(message);
    if (missingCfg) return `无法读取 BspUniform1.exe.config：${missingCfg[1]}`;
    const missingDir = /^Watch folder unavailable: (.+)$/.exec(message);
    if (missingDir) return `监视目录不存在或无法访问：${missingDir[1]}`;
    const missingStressCli = /^Stress CLI tools not found in: (.+)$/.exec(message);
    if (missingStressCli) return `未在目录中找到运动 CLI 程序：${missingStressCli[1]}`;
    const missingRestCli = /^Rest CLI tools not found in: (.+)$/.exec(message);
    if (missingRestCli) return `未在目录中找到静息 CLI 程序：${missingRestCli[1]}`;
    return message;
  }
  function apply() {
    document.documentElement.lang = locale;
    document.querySelectorAll('[data-i18n]').forEach(node => { node.textContent = t(node.dataset.i18n); });
  }
  return { t, error, apply, locale };
})();
