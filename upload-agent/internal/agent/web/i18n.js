'use strict';
const I18n = (() => {
  const storageKey = 'hyperq-upload-agent-lang';
  function detectLocale() {
    try {
      const saved = localStorage.getItem(storageKey);
      if (saved === 'en' || saved === 'zh-CN') return saved;
    } catch (_) {}
    const preferred = (navigator.languages?.length ? navigator.languages : [navigator.language])
      .find(language => /^(zh|en)(-|$)/i.test(language || '')) || 'en';
    return /^zh(-|$)/i.test(preferred) ? 'zh-CN' : 'en';
  }

  let currentLocale = detectLocale();

  const messages = {
    title: ['HyperQ · Upload agent', 'HyperQ · 自动上传'],
    brandShort: ['Upload agent', '自动上传'],
    navLabel: ['WORKSPACE', '功能导航'],
    navOverview: ['Overview', '运行概览'],
    navUploads: ['Uploads', '上传记录'],
    navSkipped: ['Files not uploaded', '未上传文件'],
    navSettings: ['Settings', '参数设置'],
    navRules: ['Upload rules', '上传规则'],

    eyebrow: ['AUTOMATIC UPLOADS', '自动上传'],
    heading: ['Recordings go up on their own.', '心电记录自动上传。'],
    description: ['The agent watches the configured folders and uploads each correctly named XML (as a ZIP), source PDF, CCT .xls, and SZY .pdf file saved today, once its size stops changing.', '程序监视已配置的文件夹，自动上传当天保存且大小不再变化的 XML（打包为 ZIP）、原始 PDF、CCT 检测 .xls 以及 SZY 检测 .pdf 文件。'],
    refresh: ['Refresh', '刷新'],

    setupNeededTitle: ['Configuration required', '需要完成初始配置'],
    setupNeededBody: ['Enter the service address, organization ID, API token, and at least one watch folder to start automatic uploads.', '请填写服务地址、机构 ID、API 令牌及至少一个监视文件夹，保存后即可开始自动上传。'],
    openSettings: ['Open settings', '前往设置'],
    recentActivity: ['Recent activity', '最近动态'],
    overviewRecentCount: ['Showing the latest {shown} of {total} recent records', '显示最新 {shown} 条（共 {total} 条最近记录）'],
    viewAllUploads: ['View all', '查看全部'],
    watchSummary: ['Active configuration', '当前配置'],
    editSettings: ['Edit', '修改'],
    inspectSkipped: ['Inspect', '查看详情'],
    overviewSkippedCount: ['{count} file(s) in the watch folders are not uploaded.', '监视文件夹中有 {count} 个文件未被上传。'],
    sidebarNoOrg: ['No organization configured', '尚未配置机构'],
    notSet: ['Not set', '未设置'],
    tokenSummarySaved: ['Saved ({hint})', '已保存（{hint}）'],
    tokenSummarySavedNoHint: ['Saved', '已保存'],
    tokenSummaryMissing: ['Not set', '未设置'],
    subfoldersSummary: ['Subfolders', '包含子文件夹'],
    autoUploadSummary: ['Auto-upload', '自动上传'],
    autoUploadOn: ['Enabled', '已启用'],
    autoUploadOff: ['Disabled (Edan DAT watch only)', '已关闭（仅监视 Edan DAT）'],
    folder5SubfoldersSummary: ['Raw Edan DAT subfolders', 'Edan 原始 DAT 子文件夹'],
    subfoldersOn: ['Included', '包含'],
    subfoldersOff: ['Top folder only', '仅当前目录'],
    dbPath: ['Local database', '本地数据库'],

    uploadsEyebrow: ['TRANSFER HISTORY', '传输记录'],
    uploads: ['Latest 20 uploads', '最近 20 条上传记录'],
    uploadsLead: ['Newest registered files first across all states. Older uploads stay in the local database for deduplication and status totals.', '按最新登记时间倒序展示所有状态的记录；更早的记录保留在本地数据库中，用于去重与状态统计。'],
    searchUploads: ['Filter by filename, path, or exam ID…', '按文件名、路径或检查 ID 筛选…'],
    filterAll: ['All ({count})', '全部（{count}）'],
    filterUploaded: ['Uploaded ({count})', '已上传（{count}）'],
    filterActive: ['Active ({count})', '进行中（{count}）'],
    filterRetry: ['Retrying ({count})', '等待重试（{count}）'],
    filterProblem: ['Problem ({count})', '异常（{count}）'],
    noUploads: ['No files uploaded yet.', '尚无上传记录。'],
    noMatchingUploads: ['No uploads match the current filter.', '没有符合当前筛选条件的上传记录。'],

    skippedEyebrow: ['SCAN EXCEPTIONS', '扫描异常'],
    skipped: ['Files not uploaded', '未上传的文件'],
    skippedHint: ['XML, PDF, CCT .xls, and SZY .pdf files in the watch folders that the agent will not upload as they are.', '监视文件夹中不会按原样上传的 XML、PDF、CCT .xls 和 SZY .pdf 文件。'],
    viewRules: ['Upload rules', '查看规则'],
    searchSkipped: ['Filter by filename, path, or reason…', '按文件名、路径或原因筛选…'],
    skippedCountTotal: ['{count} file(s) skipped', '共 {count} 个未上传文件'],
    skippedShown: ['Showing the first {shown} of {total} files.', '仅显示前 {shown} 个，共 {total} 个文件。'],
    noSkipped: ['No skipped files. All detected XML and PDF files meet the upload criteria.', '无未上传文件，已检测到的 XML 和 PDF 均符合上传条件。'],
    noMatchingSkipped: ['No skipped files match the search text.', '没有符合搜索条件的未上传文件。'],

    settingsEyebrow: ['CONFIGURATION', '服务配置'],
    settings: ['Settings', '参数设置'],
    settingsLead: ['Configure the analysis service connection, organization credentials, and folders watched by the Windows service.', '配置分析服务连接地址、机构凭据以及 Windows 服务监视的本地或网络文件夹。'],
    serviceSection: ['Service connection', '服务连接'],
    serviceSectionHint: ['Target analysis server address and organization API credentials.', '目标分析服务地址与机构 API 凭据。'],
    autoUpload: ['Enable auto-upload', '启用自动上传'],
    autoUploadDisabledHint: ['Auto-upload is disabled. Raw Edan DAT (.dat) files will still be watched, renamed, and copied to Raw ECG File.', '已关闭自动上传。程序仍会监视 Edan 原始 DAT (.dat) 目录，将文件重命名并复制到原始心电文件目录。'],
    foldersSection: ['Watch folders', '监视文件夹'],
    foldersSectionHint: ['Local or network paths scanned every 5 seconds for new recordings.', '每 5 秒扫描一次以下目录中的新心电记录。'],
    serverUrl: ['Service address', '服务地址'],
    orgId: ['Organization ID', '机构 ID'],
    orgName: ['Organization name', '机构名称'],
    token: ['API token', 'API 令牌'],
    tokenSaved: ['A token is saved ({hint}). Leave blank to keep it.', '已保存令牌（{hint}）。留空则保持不变。'],
    tokenSavedNoHint: ['A token is saved. Leave blank to keep it.', '已保存令牌。留空则保持不变。'],
    tokenMissing: ['Paste the API token issued by the service administrator.', '请粘贴服务管理员签发的 API 令牌。'],
    folder1: ['Raw ECG File (.dat, .xml)', '原始心电文件 (.dat, .xml)'],
    folder2: ['ECG Result (.pdf)', '心电结果 (.pdf)'],
    folder3: ['CCT 检测 (.xls)', 'CCT 检测 (.xls)'],
    folder4: ['SZY 检测 (.pdf)', 'SZY 检测 (.pdf)'],
    folder5: ['Raw Edan DAT (.dat)', 'Edan 原始 DAT (.dat)'],
    folder5Hint: ['When set, raw Edan .dat files are renamed and copied to Raw ECG File for upload, and .xml files are ignored. When left empty, only .xml files are uploaded and .dat files are ignored.', '配置该目录后，仅上传 .dat 原始心电文件并忽略 .xml 文件（Edan 原始数据将重命名并复制至原始心电文件目录）；若留空，则仅上传 .xml 文件并忽略 .dat 文件。'],
    folder5Subfolders: ['Include subfolders (watches today and previous 6 days for YYYY\\MM\\DD folders; auto-uploads today only)', '包含子文件夹（按 YYYY\\MM\\DD 目录结构时监视当天及前 6 天，仅自动上传当天文件）'],
    subfolders: ['Include subfolders', '包含子文件夹'],
    folderHint: ['XML, DAT, and PDF files are accepted in Raw ECG File and ECG Result; legacy .xls files are watched in CCT 检测; PDF reports are watched in SZY 检测; raw Edan .dat files in Raw Edan DAT are copied and renamed into Raw ECG File. The Windows service account must be able to read them; mapped drive letters are not available to services, so use local or UNC paths.', '原始心电文件和心电结果目录可存放 XML、DAT 和 PDF；CCT 检测目录监视 .xls 文件并按“经脉图”工作表自动重命名上传；SZY 检测目录监视 .pdf 文件并按首页文本自动重命名上传；Edan 原始 DAT 目录中的 .dat 文件稳定后会自动解析内容、重命名并复制到原始心电文件目录。Windows 服务账户必须有读取权限；服务无法使用映射的网络驱动器盘符，请使用本地路径或 UNC 路径。'],
    save: ['Save', '保存'],
    check: ['Test connection', '测试连接'],
    saving: ['Saving…', '正在保存…'],
    saved: ['Settings saved. Uploads start within a few seconds.', '设置已保存，几秒内开始上传。'],
    savedNoUpload: ['Settings saved. Auto-upload is disabled; Raw Edan DAT watching remains active.', '设置已保存。已关闭自动上传，Edan 原始 DAT 监视与重命名仍保持运行。'],
    checking: ['Testing…', '正在测试…'],

    rulesEyebrow: ['REFERENCE', '规则说明'],
    rulesLead: ['Filename conventions, eligibility criteria, packaging rules, and what each upload state means.', '文件命名规范、筛选与打包机制，以及各项上传状态的含义说明。'],
    namingTitle: ['Filename format', '文件命名格式'],
    namingIntro: ['Recordings and source PDFs must follow one of the two supported naming patterns with a .xml or .pdf extension (case-insensitive):', '心电记录 XML 与原始 PDF 须符合以下两种命名格式之一（扩展名 .xml 或 .pdf 不区分大小写）：'],
    namingExampleLabel: ['Example of a matching XML + PDF pair:', '配对的 XML 与 PDF 文件名示例：'],
    namingDetails: ['Matching XML and PDF files must use the same complete filename stem (including the age/gender order). Gender must be 男 or 女, and age must be 0–130.', '配对的 XML 和 PDF 文件主干必须完全一致（包含年龄与性别的前后顺序）。性别须为“男”或“女”，年龄范围为 0–130。'],
    behaviorTitle: ['Selection & packaging', '筛选与打包规则'],
    ruleToday: ['Only files saved (created or modified) today in the local time zone are uploaded. Older files are listed under Files not uploaded.', '只上传本地时区当天保存（创建或修改）的文件；更早的文件不会上传，并显示在“未上传文件”页面。'],
    ruleStable: ['Folders are scanned every 5 seconds. A file is queued once its size and modification time stay unchanged for 10 seconds.', '每 5 秒扫描一次监视文件夹；当文件大小和修改时间连续 10 秒不再变化时加入上传队列。'],
    rulePack: ['Each XML is packed into a ZIP together with any referenced .ful waveform files. Source PDFs are uploaded unchanged.', '每个 XML 会与其引用的 .ful 波形文件一起打包为 ZIP 上传；原始 PDF 则按原文件直接上传。'],
    ruleCct: ['Legacy .xls files in the CCT 检测 folder are parsed from the 经脉图 sheet, renamed to patientName-yyyyMMdd-HHmmss-age岁-gender-CCT.xls, and uploaded to /api/cct.', 'CCT 检测目录中的 .xls 文件稳定 10 秒后，将读取“经脉图”工作表中的患者信息，自动重命名为“姓名-yyyyMMdd-HHmmss-年龄岁-性别-CCT.xls”并上传至 /api/cct。'],
    ruleSzy: ['PDF reports in the SZY 检测 folder are parsed from the first page, renamed to patientName-yyyyMMdd-HHmmss-age岁-gender-SZY.pdf, and uploaded to /api/szy.', 'SZY 检测目录中的 .pdf 文件稳定 10 秒后，将读取首页文本中的患者信息，自动重命名为“姓名-yyyyMMdd-HHmmss-年龄岁-性别-SZY.pdf”并上传至 /api/szy。'],
    ruleEdanDat: ['Raw Edan .dat files in the Raw Edan DAT folder are watched across today and the previous 6 days (YYYY\\MM\\DD). When Raw Edan DAT is configured, only .dat raw ECG files are uploaded and .xml files are ignored; when left empty, only .xml raw ECG files are uploaded and .dat files are ignored. Today\'s .dat files are automatically copied into Raw ECG File and uploaded; earlier files appear under Files not uploaded where they can be force-uploaded.', 'Edan 原始 DAT 目录按 YYYY\\MM\\DD 结构监视当天及前 6 天。配置该目录时，仅上传 .dat 原始心电文件并忽略 .xml 文件；留空时，仅上传 .xml 文件并忽略 .dat 文件。当天 .dat 文件稳定 10 秒后自动解析、复制到“原始心电文件”目录并打包上传至 /api/jobs；更早日期的未上传文件会列在“未上传文件”页面，可点击“强制上传”手动上传。'],
    ruleDedup: ['Each file version (name + SHA-256) is uploaded once. If the content changes, it is uploaded again as a new version.', '每个文件版本（文件名 + SHA-256）只上传一次；若文件内容发生变化，将作为新版本再次上传。'],
    statesTitle: ['Upload states', '上传状态说明'],
    legendPending: ['Detected and waiting in the local queue to be sent.', '已发现并进入本地上传队列，等待发送。'],
    legendUploading: ['Currently transferring to the analysis service.', '正在向分析服务传输文件。'],
    legendUploaded: ['Accepted by the service (HTTP 202) with an exam and server status.', '已被服务端接收（HTTP 202），记录中可查看检查 ID 与服务端状态。'],
    legendWaiting: ['The XML references a .ful waveform file that is not ready yet; rechecked every 30 seconds.', 'XML 引用的 .ful 波形文件尚未就绪，每 30 秒自动重新检查。'],
    legendRetry: ['Temporary network, server, or token error. Retried automatically with backoff, or right away after saving settings.', '网络、服务端或令牌异常，按退避间隔自动重试；重新保存设置后会立即触发重试。'],
    legendRejected: ['Refused by the service or local validation. Fix the file or click Retry.', '未通过本地校验或被服务端拒绝，修复文件或点击“重试”可重新上传。'],
    legendMissing: ['Moved, deleted, or modified before the transfer started.', '开始上传前文件已被移动、删除或修改。'],

    ready: ['Watching', '正在监视'],
    readyNoUpload: ['Watching (upload off)', '仅监视（不上传）'],
    notReady: ['Not configured', '未配置'],
    offline: ['Offline', '未连接'],
    lastScan: ['Last scan {time}', '最近扫描：{time}'],
    noScan: ['Waiting for the first scan.', '等待首次扫描。'],
    countUPLOADED: ['Uploaded', '已上传'],
    countActive: ['Queued or uploading', '排队或上传中'],
    countRETRY: ['Retrying', '等待重试'],
    countProblem: ['Rejected or missing', '被拒绝或文件丢失'],
    statePENDING: ['Queued', '排队中'],
    stateUPLOADING: ['Uploading', '上传中'],
    stateUPLOADED: ['Uploaded', '已上传'],
    stateRETRY: ['Retrying', '等待重试'],
    stateWAITING: ['Waiting', '等待中'],
    stateREJECTED: ['Rejected', '已拒绝'],
    stateMISSING: ['Missing', '文件丢失'],
    kindXML: ['XML → ZIP', 'XML → ZIP'],
    kindDAT: ['DAT → ZIP', 'DAT → ZIP'],
    kindPDF: ['PDF', 'PDF'],
    kindCCT: ['CCT (.xls)', 'CCT (.xls)'],
    kindSZY: ['SZY (.pdf)', 'SZY (.pdf)'],
    found: ['Found {time}', '发现时间：{time}'],
    uploadedAt: ['Uploaded {time}', '上传时间：{time}'],
    attempts: ['Attempts: {count}', '尝试次数：{count}'],
    nextAttempt: ['Next attempt {time}', '下次尝试：{time}'],
    exam: ['Exam {id}', '检查 {id}'],
    serverStatus: ['Service status: {status}', '服务端状态：{status}'],
    waveforms: ['Waveforms: {files}', '波形文件：{files}'],
    organization: ['Organization: {name}', '机构：{name}'],
    retry: ['Retry', '重试'],
    retryQueued: ['Upload queued again.', '已重新加入上传队列。'],
    reupload: ['Re-upload', '重新上传'],
    reuploadQueued: ['File queued for re-upload.', '已重新加入上传队列。'],
    forceUpload: ['Force upload', '强制上传'],
    forceUploadQueued: ['File queued for upload.', '文件已加入上传队列。'],
    requestFailed: ['Request failed ({status}).', '请求失败（{status}）。'],
    agentOffline: ['The agent is not responding. Check that the HyperQ Upload Agent service is running.', '上传程序未响应，请检查 HyperQ Upload Agent 服务是否正在运行。']
  };

  const errors = {
    'Enter the service address as an http or https URL, such as http://analysis-server:8080.': '请输入以 http 或 https 开头的服务地址，例如 http://analysis-server:8080。',
    'Enter the organization ID shown by the service, such as 5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21.': '请输入服务中显示的机构 ID，例如 5d0f6c1e-8f4b-4a57-b1c3-0e2b9f4d7a21。',
    'Enter an organization name of at most 150 characters.': '机构名称不能超过 150 个字符。',
    'Enter the API token issued for this organization.': '请输入为该机构签发的 API 令牌。',
    'Enter each watch folder as a full path, such as D:\\Exports\\XML.': '请输入完整的监视文件夹路径，例如 D:\\Exports\\XML。',
    'Enter at least one watch folder.': '请至少输入一个监视文件夹。',
    'Check the settings and try again.': '请检查设置后重试。',
    'Connected. The token is valid for this organization.': '连接成功，令牌对该机构有效。',
    'The service rejected the token.': '服务拒绝了该令牌。',
    'The service rejected the token or organization.': '服务拒绝了该令牌或机构。',
    'The service could not be reached.': '无法连接服务。',
    'The selected organization is not available to this token.': '该令牌无权访问此机构，请检查机构 ID。',
    'Ask the admin for a token assigned to an organization.': '请向管理员申请已分配机构的令牌。',
    'A valid bearer token is required.': '请使用有效的访问令牌。',
    'Upload not found.': '未找到上传记录。',
    'Only uploads that have not succeeded can be retried.': '只能重试未成功的上传。',
    'Only uploaded files can be re-uploaded.': '只能重新上传已上传的文件。',
    'Specify a file path to upload.': '请指定要上传的文件路径。',
    'The file has already been uploaded.': '该文件已上传。',
    'Auto-upload is disabled. Enable auto-upload in Settings to upload files.': '已关闭自动上传。请在设置中启用自动上传后再上传文件。',
    'The file is not in a configured watch folder.': '该文件不在已配置的监视文件夹中。',
    'The file does not exist or cannot be read.': '文件不存在或无法读取。',
    'The file type is not supported for upload.': '不支持上传该文件类型。',
    'The agent could not complete the request.': '上传程序未能完成请求。',
    'The name must be patientName-yyyyMMdd-HHmmss-age岁-gender or patientName-yyyyMMdd-HHmmss-gender-age岁, ending in .xml, .dat, or .pdf and using 男 or 女.': '文件名必须为：姓名-yyyyMMdd-HHmmss-年龄岁-性别 或 姓名-yyyyMMdd-HHmmss-性别-年龄岁，扩展名为 .xml、.dat 或 .pdf，性别使用男或女。',
    'The file is not a valid Edan .dat recording.': '该文件不是有效的 Edan .dat 心电记录。',
    'Edan .dat file exceeds the size limit.': 'Edan .dat 文件超过大小限制。',
    'Could not parse patient name, gender, age, and exam time from the Edan .dat file.': '无法从 Edan .dat 文件中解析患者姓名、性别、年龄和检查时间。',
    'A different file with the target Edan .dat filename already exists in Raw ECG File.': '原始心电文件目录中已存在同名但内容不同的 .dat 文件，未覆盖。',
    'Set the Raw ECG File folder to copy renamed Edan .dat files into.': '请先设置“原始心电文件”目录，以便复制重命名后的 Edan .dat 文件。',
    'The file is empty.': '文件为空。',
    'PDF exceeds 200 MB.': 'PDF 文件超过 200 MB。',
    'ZIP exceeds 200 MB.': 'ZIP 文件超过 200 MB。',
    'Expanded ZIP exceeds the size limit.': 'ZIP 解压后的大小超过限制。',
    'The file is not a PDF.': '该文件不是有效的 PDF。',
    'The file is not a valid XLS file.': '该文件不是有效的 .xls Excel 文件。',
    'The uploaded file is not a valid XLS file.': '上传的文件不是有效的 .xls Excel 文件。',
    'CCT file exceeds 200 MB.': 'CCT 文件超过 200 MB。',
    'The XLS file does not contain the 经脉图 sheet.': '该 .xls 文件缺少“经脉图”工作表。',
    'Could not parse patient name, gender, age, and exam time from the 经脉图 sheet.': '无法从“经脉图”工作表中解析患者姓名、性别、年龄和检测时间。',
    'A different file with the target CCT filename already exists.': '目标 CCT 文件名已存在且文件内容不同，未覆盖。',
    'Name the CCT XLS patientName-yyyyMMdd-HHmmss-age岁-gender-CCT.xls, using 男 or 女.': 'CCT 文件名必须为：姓名-yyyyMMdd-HHmmss-年龄岁-性别-CCT.xls，性别使用男或女。',
    'SZY file exceeds 200 MB.': 'SZY 文件超过 200 MB。',
    'Could not parse patient name, gender, age, and exam time from the first page of the PDF.': '无法从 PDF 首页文本中解析患者姓名、性别、年龄和检测时间。',
    'A different file with the target SZY filename already exists.': '目标 SZY 文件名已存在且文件内容不同，未覆盖。',
    'Name the SZY PDF patientName-yyyyMMdd-HHmmss-age岁-gender-SZY.pdf, using 男 or 女.': 'SZY 文件名必须为：姓名-yyyyMMdd-HHmmss-年龄岁-性别-SZY.pdf，性别使用男或女。',
    'The uploaded file is not a valid PDF file.': '上传的文件不是有效的 PDF 文件。',
    'The file was saved before today; only files saved today are uploaded.': '文件保存日期早于今天；只上传当天保存的文件。',
    'The file was saved more than 6 days ago; only files from today and the previous 6 days are watched.': '文件保存时间超过 6 天；仅监视当天及前 6 天内的文件。',
    'The uploaded file is not a PDF.': '上传的文件不是有效的 PDF。',
    'The folder does not exist or cannot be read by the agent\'s account.': '文件夹不存在，或上传程序的账户无权读取。',
    'The file was moved or deleted before it was uploaded.': '文件在上传前已被移动或删除。',
    'The file changed before it was uploaded; the new version is uploaded separately.': '文件在上传前发生了变化，新版本将单独上传。',
    'The file could not be read; it may still be in use.': '无法读取文件，可能仍被占用。',
    'Waveform references must be relative paths inside the ZIP.': '波形文件引用必须使用 ZIP 内的相对路径。',
    'A referenced waveform is missing or outside the ZIP.': '引用的波形文件缺失或位于 ZIP 外部。',
    'Packages may contain only recording XML and FUL files.': '记录包中只能包含 XML 和 FUL 文件。',
    'The processing queue is full. Try again later.': '处理队列已满，请稍后重试。',
    'The recording XML is malformed or contains external entities.': 'XML 格式不正确或包含外部实体。',
    'XML entities and document types are not allowed.': 'XML 不允许包含实体或文档类型声明。',
    'Each ZIP must contain exactly one recording XML and its associated FUL file, if required.': '每个 ZIP 必须包含一个 XML 记录；如需波形文件，还应包含对应的 FUL 文件。',
    'Selected analysis type does not match the recording XML. Use automatic detection or the correct type.': '所选分析类型与 XML 不匹配。',
    'Use a PDF filename under 256 characters.': 'PDF 文件名必须少于 256 个字符。',
    'Upload exceeds the 200 MB limit.': '上传文件超过 200 MB 限制。',
    'Check the request fields and file.': '请检查上传内容。',
    'The request could not be completed.': '服务未能完成请求，将自动重试。',
    'Request refused.': '请求被拒绝。',
    'Failed to fetch': '无法连接上传程序。',
    'NetworkError when attempting to fetch resource.': '无法连接上传程序。',
    'Load failed': '无法连接上传程序。'
  };

  function isChinese() {
    return currentLocale === 'zh-CN';
  }

  function t(key, values = {}) {
    const template = messages[key]?.[isChinese() ? 1 : 0] || key;
    return template.replace(/\{(\w+)\}/g, (match, name) => String(values[name] ?? match));
  }

  function error(message = '') {
    if (!isChinese() || !message) return message;
    if (errors[message]) return errors[message];
    const waveform = /^Waiting for the referenced waveform file (.+)\.$/.exec(message);
    if (waveform) return `等待引用的波形文件 ${waveform[1]}。`;
    const unconfirmed = /^The service replied with HTTP (\d+) without upload confirmation\.$/.exec(message);
    if (unconfirmed) return `服务返回 HTTP ${unconfirmed[1]}，但缺少上传确认信息（可能被代理或防火墙拦截），将自动重试。`;
    const http = /^The service replied with HTTP (\d+)\.$/.exec(message);
    if (http) return `服务返回 HTTP ${http[1]}。`;
    const name = /^Name the (XML|PDF) patientName-yyyyMMdd-HHmmss-age岁-gender\.(xml|pdf) or patientName-yyyyMMdd-HHmmss-gender-age岁\.\2, using 男 or 女\.$/.exec(message);
    if (name) return `${name[1]} 文件名必须为：姓名-yyyyMMdd-HHmmss-年龄岁-性别.${name[2]} 或 姓名-yyyyMMdd-HHmmss-性别-年龄岁.${name[2]}，性别使用男或女。`;
    return message;
  }

  function apply() {
    document.documentElement.lang = currentLocale;
    document.querySelectorAll('[data-i18n]').forEach(node => {
      node.textContent = t(node.dataset.i18n);
    });
    document.querySelectorAll('[data-i18n-placeholder]').forEach(node => {
      node.placeholder = t(node.dataset.i18nPlaceholder);
    });
    document.querySelectorAll('.lang-btn').forEach(btn => {
      btn.classList.toggle('active', btn.dataset.lang === currentLocale);
      btn.setAttribute('aria-pressed', String(btn.dataset.lang === currentLocale));
    });
  }

  function setLocale(next) {
    if (next !== 'en' && next !== 'zh-CN') return;
    currentLocale = next;
    try { localStorage.setItem(storageKey, next); } catch (_) {}
    apply();
  }

  return {
    t,
    error,
    apply,
    setLocale,
    get locale() { return currentLocale; }
  };
})();
