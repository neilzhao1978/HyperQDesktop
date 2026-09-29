using ZoeHisConnector.Data;
using ZoeHisConnector.Interop;
using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Models;
using ZoeHisConnector.Utils;

namespace ZoeHisConnector.Repositories;

/// <summary>
/// 基于互联互通集成平台的仓储：待检列表来自 CheckAppInfoQuery，
/// 登记 / 取消登记走 CheckStatusInfoUpdate，报告走 SendEcgReport。
/// 拉到的患者、申请单和状态都写进内嵌 SQLite（LocalDb），平台不可用时退回本地数据。
/// </summary>
public class InteropPacsRepository : IPacsRepository
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(15);

    private readonly InteropClient _client;
    private readonly InterfaceConfig _config;
    private readonly InteropOptions _options;
    private readonly LocalDb _db;

    private List<PacsApply>? _lastList;
    private string _lastKey = string.Empty;
    private DateTime _lastAt = DateTime.MinValue;

    public InteropPacsRepository(InteropClient client, InterfaceConfig config, LocalDb db)
    {
        _client = client;
        _config = config;
        _options = config.Interop;
        _db = db;
    }

    /// <summary>最近一次读取列表时的提示（如平台不可用改用本地数据），没有则为 null。</summary>
    public string? LastWarning { get; private set; }

    public async Task<int> CountPendingAppliesAsync(IReadOnlyList<string> deviceTypes, bool filterSentApplies, int? recentDays)
    {
        var list = await LoadAsync(filterSentApplies, recentDays);
        return list.Count;
    }

    public async Task<List<PacsApply>> QueryPendingAppliesAsync(IReadOnlyList<string> deviceTypes, int pageNumber, int pageSize, bool filterSentApplies, int? recentDays)
    {
        var list = await LoadAsync(filterSentApplies, recentDays);
        return list.Skip(Math.Max(pageNumber - 1, 0) * pageSize).Take(pageSize).ToList();
    }

    public async Task<bool> UpdateRegisterStatusAsync(string physicalExamNo, string applyNo, string status)
    {
        var codes = _options.StatusCodes;
        var (code, name) = status.Trim() == "2"
            ? (codes.CancelledCode, codes.CancelledName)
            : (codes.RegisteredCode, codes.RegisteredName);

        var ack = await SendStatusAsync(physicalExamNo, applyNo, code, name);
        if (ack.Success)
            _db.SetRegisterStatus(applyNo, status);

        return ack.Success;
    }

    public Task<bool> MarkApplyRegisteredByApplyNoAsync(string applyNo) =>
        UpdateRegisterStatusAsync(string.Empty, applyNo, "1");

    public async Task<SendReportResult> SendReportAsync(ExamReport report)
    {
        if (string.IsNullOrWhiteSpace(report.SubjectClass))
            report.SubjectClass = _options.SubjectClass;

        // TODO(智业)：拿到 SendEcgReport 出参格式后在这里解析，失败时抛异常而不是入库。
        var response = await _client.Reports.SendEcgReportAsync(report);

        var applyNo = report.ApplyNos.FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? string.Empty;
        _db.SaveReport(report, response);
        _lastList = null; // 让列表下次重新拉取

        // 报告已发出：状态回写失败不算整体失败，交给界面单独提示 / 重试，避免用户重发报告。
        try
        {
            var codes = _options.StatusCodes;
            var ack = await SendStatusAsync(report.VisitNo, applyNo, codes.ReportedCode, codes.ReportedName);
            return new SendReportResult(ack.Success, ack.Success ? string.Empty : ack.Message);
        }
        catch (Exception ex)
        {
            LogHelper.Error($"报告 {report.ReportNo} 已发送，但「已出报告」状态回写异常：{ex}");
            return new SendReportResult(false, ex.Message);
        }
    }

    public async Task<bool> ResendReportStatusAsync(string applyNo)
    {
        var codes = _options.StatusCodes;
        var ack = await SendStatusAsync(string.Empty, applyNo, codes.ReportedCode, codes.ReportedName);
        return ack.Success;
    }

    public SentReportInfo? FindSentReport(string applyNo)
    {
        var last = _db.GetLastReport(applyNo);
        return last is null ? null : new SentReportInfo(last.Value.ReportNo, last.Value.SentAt);
    }

    public Task<bool> ExistsReportAsync(string applyNo, string reportNo) =>
        Task.FromResult(_db.HasReport(applyNo, reportNo));

    // ---------- 查询与映射 ----------

    private async Task<List<PacsApply>> LoadAsync(bool filterSentApplies, int? recentDays)
    {
        var key = $"{filterSentApplies}|{recentDays}";
        if (_lastList is not null && _lastKey == key && DateTime.Now - _lastAt < CacheTtl)
            return _lastList;

        var days = Math.Max(recentDays ?? _options.DefaultQueryDays, 1);
        var since = DateTime.Today.AddDays(-(days - 1));

        IReadOnlyList<CheckApply> applies;
        try
        {
            applies = await _client.CheckApplies.QueryAsync(new CheckApplyQuery
            {
                EffectiveLow = since,
                EffectiveHigh = DateTime.Today.AddDays(1)
            });
            _db.UpsertApplies(applies);

            // 平台是唯一权威：窗口内平台不再返回的申请单（HIS 作废等）同步从本地缓存删掉。
            var pruned = _db.PruneApplies(since, applies.Select(a => a.ApplyNo));
            if (pruned > 0)
                LogHelper.Info($"平台已不再返回 {pruned} 条窗口内申请单，已从本地缓存移除。");

            LastWarning = null;
        }
        catch (InteropException ex) when (_db.CountApplies() > 0)
        {
            // 平台不可用：用本地库里最近拉到的申请单顶上，界面上提示。
            applies = _db.ListApplies(since);
            LastWarning = "平台不可用，显示本地缓存数据：" + ex.Message;
            LogHelper.Error(LastWarning);
        }

        var list = new List<PacsApply>();
        foreach (var apply in applies)
        {
            if (string.IsNullOrWhiteSpace(apply.ApplyNo))
                continue;

            // 只保留本连接器负责的检查项目（接口配置 → 检查项目）。
            if (MatchedItem(apply) is null)
                continue;

            if (filterSentApplies && _db.IsSent(apply.ApplyNo))
                continue;

            list.Add(Map(apply));
        }

        _lastList = list.OrderByDescending(a => a.ApplyTime ?? DateTime.MinValue).ToList();
        _lastKey = key;
        _lastAt = DateTime.Now;
        LogHelper.Info($"互联互通拉取待检申请 {applies.Count} 条，按检查项目「{_options.ExamItemName}」过滤后 {_lastList.Count} 条。");
        return _lastList;
    }

    /// <summary>申请单里命中配置检查项目的那一项；没配置项目时取第一项。</summary>
    private CheckApplyItem? MatchedItem(CheckApply apply) =>
        apply.Items.FirstOrDefault(i => _options.MatchesExamItem(i.ItemCode, i.ItemName))
        ?? (string.IsNullOrWhiteSpace(_options.ExamItemCode) && string.IsNullOrWhiteSpace(_options.ExamItemName)
            ? apply.Items.FirstOrDefault()
            : null);

    private PacsApply Map(CheckApply apply)
    {
        var p = apply.Patient;
        var first = MatchedItem(apply) ?? apply.Items.FirstOrDefault();

        return new PacsApply
        {
            // 列表列「门诊号/住院号」，也是报告接口的 visitNo（门诊挂号号/住院号/体检号）：
            // 门诊号、住院号优先，都没有时退回就诊流水号 / 患者ID。
            PhysicalExamNo = FirstNonEmpty(p.OutpatientNo, p.InpatientNo, p.EncounterNo, p.PatientId),
            ApplyNo = apply.ApplyNo,
            PatientName = p.Name,
            // 平台性别代码表 2.16.156.10011.2.3.3.4（GB/T 2261.1）也是 1 男 2 女，与东昇一致。
            GenderCode = p.GenderCode,
            Age = int.TryParse(new string(p.Age.TakeWhile(char.IsDigit).ToArray()), out var age) ? age : null,
            Birthday = p.Birthday,
            IdCardNo = p.IdCardNo,
            Phone = p.Phone,
            DeviceType = FirstNonEmpty(first?.ExamTypeName, _config.DeviceType),
            BodyPart = first?.BodyPartName ?? string.Empty,
            ProjectCode = FirstNonEmpty(first?.ItemCode, _options.ExamItemCode),
            ProjectName = FirstNonEmpty(first?.ItemName, _options.ExamItemName),
            RegisterStatus = _db.GetRegisterStatus(apply.ApplyNo) ?? "0",
            ApplyTime = apply.OrderTime ?? apply.EffectiveLow
        };
    }

    /// <summary>
    /// 按申请单生成 SendEcgReport 草稿：平台返回的申请单里有的字段全部预填，
    /// 医生 / 科室 / 报告标题等取接口配置，报告单号自动生成，报告文件由窗口选择。
    /// </summary>
    public ExamReport CreateReportDraft(PacsApply a)
    {
        var apply = _db.GetApply(a.ApplyNo);
        var p = apply?.Patient;
        var first = apply is null ? null : MatchedItem(apply) ?? apply.Items.FirstOrDefault();
        var now = DateTime.Now;
        var examDoctor = new OperatorInfo(_config.ExamDoctorCode, _config.ExamDoctorName).ToString();

        var report = new ExamReport
        {
            PatientId = FirstNonEmpty(p?.PatientId, a.PhysicalExamNo),
            VisitNo = a.PhysicalExamNo,
            VisitType = ResolveVisitType(p),
            EmergencyFlag = apply?.PriorityCode == "1" ? "1" : "0",
            PatientName = a.PatientName,
            // 平台 HL7 性别 1 男 2 女 → 报告接口 0 男 1 女 8 未定 9 未知。
            PatientSex = ReportGender.FromDongshengCode(a.GenderCode),
            PatientBirthDay = a.Birthday,
            PatientAge = FirstNonEmpty(a.Age?.ToString(), p?.Age),
            BedNo = p?.BedNo ?? string.Empty,
            DiagnoseCode = apply?.Diagnosis?.DiseaseCode ?? string.Empty,
            DiagnoseName = apply?.Diagnosis?.DiseaseName ?? string.Empty,
            MedicalHistory = apply?.MedicalHistory ?? string.Empty,
            ApplyOperator = apply?.Author.ToString() ?? string.Empty,
            ApplyDeptCode = apply?.ApplyDeptCode ?? string.Empty,
            ApplyDeptName = apply?.ApplyDeptName ?? string.Empty,
            ApplyTime = apply?.OrderTime ?? a.ApplyTime,
            ReportNo = $"ECG{now:yyyyMMddHHmmssfff}_{string.Concat(a.ApplyNo.Where(char.IsLetterOrDigit))}",
            ReportTitle = "心电图检查报告",
            SubjectClass = _options.SubjectClass,
            ItemCode = FirstNonEmpty(first?.ItemCode, a.ProjectCode, _options.ExamItemCode),
            ItemName = FirstNonEmpty(first?.ItemName, a.ProjectName, _options.ExamItemName),
            ExamMethod = first?.MethodCode ?? string.Empty,
            ExamPart = FirstNonEmpty(first?.BodyPartCode, a.BodyPart),
            ExamPartDesc = FirstNonEmpty(first?.BodyPartName, a.BodyPart),
            VisitStateDesc = apply?.ChiefComplaint ?? string.Empty,
            // 平台申请单里没有「检查目的」；影像描述 / 检查结果 / 异常标志属于检查结论，
            // 接口不提供，一律留空由医生填写，不预填任何编造内容。
            RegisterTime = now,
            RegisterOperator = examDoctor,
            ExamTime = now,
            ExamDept = FirstNonEmpty(first?.ExecDeptCode, _options.ExamDeptCode),
            ExamOperator = examDoctor,
            ReportTime = now,
            ReportOperator = string.IsNullOrWhiteSpace(_config.ReportDoctorName)
                ? examDoctor
                : new OperatorInfo(_config.ReportDoctorCode, _config.ReportDoctorName).ToString(),
            AuditTime = now,
            AuditOperator = new OperatorInfo(_config.AuditDoctorCode, _config.AuditDoctorName).ToString(),
            ReportPdfUrl = a.ReportFile
        };
        report.ApplyNos.Add(a.ApplyNo);
        return report;
    }

    private string ResolveVisitType(PatientInfo? p)
    {
        var name = p?.VisitTypeName ?? string.Empty;
        if (name.Contains("住院")) return VisitType.Inpatient;
        if (name.Contains("门") || name.Contains("急")) return VisitType.Outpatient;
        if (name.Contains("体检")) return VisitType.PhysicalExam;
        return _options.DefaultVisitType;
    }

    private async Task<AckResult> SendStatusAsync(string physicalExamNo, string applyNo, string code, string name)
    {
        var patient = _db.GetApply(applyNo)?.Patient ?? new PatientInfo { PatientId = physicalExamNo };

        // 不发空患者的状态报文：平台可能拒收，更糟的是挂到错误的上下文上。
        if (string.IsNullOrWhiteSpace(patient.PatientId))
            throw new InteropException(InteropActions.CheckStatusInfoUpdate,
                $"本地找不到申请单 {applyNo} 的患者信息，无法回写检查状态。请先刷新待检列表。");

        var status = new CheckStatusInfo
        {
            ApplyNo = applyNo,
            StatusCode = "active",
            ExamStatusCode = code,
            ExamStatusName = name,
            OperateTime = DateTime.Now,
            Operator = new OperatorInfo(_config.ExamDoctorCode, _config.ExamDoctorName)
        };

        _lastList = null;
        var ack = await _client.UpdateEcgStatusAsync(status, patient);
        _db.LogStatus(applyNo, code, name, _config.ExamDoctorCode, ack.Success, ack.Message);
        return ack;
    }

    private static string FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;
}
