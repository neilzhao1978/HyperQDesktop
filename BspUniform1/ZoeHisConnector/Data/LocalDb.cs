using System.Data.SQLite;
using System.Text.Json;
using ZoeHisConnector.Interop.Models;
using ZoeHisConnector.Utils;

namespace ZoeHisConnector.Data;

/// <summary>
/// 内嵌 SQLite 库（默认 exe 同目录 zoehis.db）：
/// 保存从平台拉到的患者与申请单、登记 / 出报告状态、已发送的报告。
/// 平台不可用时待检列表可退回本地数据；也替代了原来的 interop-state.json。
/// </summary>
public sealed class LocalDb : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly SQLiteConnection _conn;
    private readonly object _lock = new();

    public string Path { get; }

    public LocalDb(string path)
    {
        Path = System.IO.Path.GetFullPath(path);
        var dir = System.IO.Path.GetDirectoryName(Path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        _conn = new SQLiteConnection($"Data Source={Path};Version=3;Journal Mode=WAL;");
        _conn.Open();
        EnsureSchema();
    }

    // ---------- 建表 ----------

    private void EnsureSchema()
    {
        // v1 的 patients 主键只有 patient_id；平台的患者ID是按域（门诊/住院系统）发的，
        // 不同域可能重号，v2 起主键改为 (domain_id, patient_id)。
        var version = Convert.ToInt32(Scalar("PRAGMA user_version"));
        var migrateV1Patients = version < 2 &&
            Scalar("SELECT name FROM sqlite_master WHERE type='table' AND name='patients'") is not null;
        if (migrateV1Patients)
            Exec("ALTER TABLE patients RENAME TO patients_v1;");

        Exec(@"
CREATE TABLE IF NOT EXISTS patients (
    patient_id     TEXT NOT NULL,
    domain_id      TEXT NOT NULL DEFAULT '',
    name           TEXT,
    gender_code    TEXT,
    birthday       TEXT,
    age            TEXT,
    id_card_no     TEXT,
    phone          TEXT,
    address        TEXT,
    outpatient_no  TEXT,
    inpatient_no   TEXT,
    updated_at     TEXT NOT NULL,
    PRIMARY KEY (domain_id, patient_id)
);
CREATE TABLE IF NOT EXISTS applies (
    apply_no        TEXT PRIMARY KEY,
    patient_id      TEXT,
    patient_name    TEXT,
    visit_no        TEXT,
    visit_type      TEXT,
    encounter_no    TEXT,
    order_time      TEXT,
    item_code       TEXT,
    item_name       TEXT,
    exec_dept_code  TEXT,
    apply_dept_name TEXT,
    author          TEXT,
    priority_code   TEXT,
    apply_json      TEXT NOT NULL,
    fetched_at      TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_applies_order_time ON applies(order_time);
CREATE INDEX IF NOT EXISTS ix_applies_patient ON applies(patient_id);
CREATE TABLE IF NOT EXISTS apply_status (
    apply_no        TEXT PRIMARY KEY,
    register_status TEXT NOT NULL,
    report_no       TEXT,
    updated_at      TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS status_log (
    id               INTEGER PRIMARY KEY AUTOINCREMENT,
    apply_no         TEXT NOT NULL,
    exam_status_code TEXT,
    exam_status_name TEXT,
    operator_code    TEXT,
    success          INTEGER NOT NULL,
    message          TEXT,
    logged_at        TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS reports (
    report_no    TEXT PRIMARY KEY,
    apply_no     TEXT,
    patient_id   TEXT,
    patient_name TEXT,
    report_json  TEXT NOT NULL,
    response     TEXT,
    sent_at      TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_reports_apply ON reports(apply_no);");

        if (migrateV1Patients)
        {
            Exec(@"INSERT OR REPLACE INTO patients (patient_id, domain_id, name, gender_code, birthday, age, id_card_no, phone, address, outpatient_no, inpatient_no, updated_at)
SELECT patient_id, COALESCE(domain_id, ''), name, gender_code, birthday, age, id_card_no, phone, address, outpatient_no, inpatient_no, updated_at FROM patients_v1;
DROP TABLE patients_v1;");
            LogHelper.Info("本地库 patients 表已迁移到 (domain_id, patient_id) 主键。");
        }

        Exec("PRAGMA user_version = 2;");
    }

    // ---------- 患者与申请单 ----------

    /// <summary>保存一批从平台拉到的申请单（含患者），已存在的按申请单号覆盖。</summary>
    public void UpsertApplies(IEnumerable<CheckApply> applies)
    {
        lock (_lock)
        {
            using var tx = _conn.BeginTransaction();
            var now = Now();
            foreach (var a in applies)
            {
                if (string.IsNullOrWhiteSpace(a.ApplyNo))
                    continue;

                var p = a.Patient;
                if (!string.IsNullOrWhiteSpace(p.PatientId))
                {
                    Exec(@"INSERT INTO patients (patient_id, domain_id, name, gender_code, birthday, age, id_card_no, phone, address, outpatient_no, inpatient_no, updated_at)
VALUES (@id, @domain, @name, @gender, @birth, @age, @idcard, @phone, @addr, @mz, @zy, @now)
ON CONFLICT(domain_id, patient_id) DO UPDATE SET name=excluded.name, gender_code=excluded.gender_code,
    birthday=excluded.birthday, age=excluded.age, id_card_no=excluded.id_card_no, phone=excluded.phone, address=excluded.address,
    outpatient_no=CASE WHEN excluded.outpatient_no<>'' THEN excluded.outpatient_no ELSE patients.outpatient_no END,
    inpatient_no=CASE WHEN excluded.inpatient_no<>'' THEN excluded.inpatient_no ELSE patients.inpatient_no END,
    updated_at=excluded.updated_at;",
                        ("@id", p.PatientId), ("@domain", p.DomainId), ("@name", p.Name), ("@gender", p.GenderCode),
                        ("@birth", Ts(p.Birthday)), ("@age", p.Age), ("@idcard", p.IdCardNo), ("@phone", p.Phone),
                        ("@addr", p.Address), ("@mz", p.OutpatientNo), ("@zy", p.InpatientNo), ("@now", now));
                }

                var item = a.Items.FirstOrDefault();
                Exec(@"INSERT INTO applies (apply_no, patient_id, patient_name, visit_no, visit_type, encounter_no, order_time, item_code, item_name,
    exec_dept_code, apply_dept_name, author, priority_code, apply_json, fetched_at)
VALUES (@no, @pid, @pname, @visit, @vtype, @enc, @otime, @icode, @iname, @exec, @adept, @author, @prio, @json, @now)
ON CONFLICT(apply_no) DO UPDATE SET patient_id=excluded.patient_id, patient_name=excluded.patient_name, visit_no=excluded.visit_no,
    visit_type=excluded.visit_type, encounter_no=excluded.encounter_no, order_time=excluded.order_time, item_code=excluded.item_code,
    item_name=excluded.item_name, exec_dept_code=excluded.exec_dept_code, apply_dept_name=excluded.apply_dept_name, author=excluded.author,
    priority_code=excluded.priority_code, apply_json=excluded.apply_json, fetched_at=excluded.fetched_at;",
                    ("@no", a.ApplyNo), ("@pid", p.PatientId), ("@pname", p.Name),
                    ("@visit", FirstNonEmpty(p.OutpatientNo, p.InpatientNo, p.EncounterNo, p.PatientId)),
                    ("@vtype", p.VisitTypeCode), ("@enc", p.EncounterNo), ("@otime", Ts(a.OrderTime ?? a.EffectiveLow)),
                    ("@icode", item?.ItemCode ?? string.Empty), ("@iname", item?.ItemName ?? string.Empty),
                    ("@exec", item?.ExecDeptCode ?? string.Empty), ("@adept", a.ApplyDeptName), ("@author", a.Author.ToString()),
                    ("@prio", a.PriorityCode), ("@json", JsonSerializer.Serialize(a, JsonOptions)), ("@now", now));
            }

            tx.Commit();
        }
    }

    /// <summary>按申请单号取回完整申请单（平台返回时的 JSON 快照）。</summary>
    public CheckApply? GetApply(string applyNo)
    {
        lock (_lock)
        {
            var json = Scalar("SELECT apply_json FROM applies WHERE apply_no=@no", ("@no", applyNo)) as string;
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<CheckApply>(json!, JsonOptions);
        }
    }

    /// <summary>取最近 N 天（按开单时间）的申请单，平台不可用时用来顶替。</summary>
    public List<CheckApply> ListApplies(DateTime since)
    {
        lock (_lock)
        {
            var list = new List<CheckApply>();
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT apply_json FROM applies WHERE order_time >= @since OR order_time = '' ORDER BY order_time DESC";
            cmd.Parameters.AddWithValue("@since", Ts(since));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var apply = JsonSerializer.Deserialize<CheckApply>(reader.GetString(0), JsonOptions);
                if (apply is not null)
                    list.Add(apply);
            }

            return list;
        }
    }

    public int CountApplies()
    {
        lock (_lock)
            return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM applies"));
    }

    /// <summary>
    /// 删除查询窗口内平台已不再返回的申请单（HIS 作废 / 撤销的单据），保持缓存与平台一致。
    /// 只清 applies 表；状态与报告记录保留作历史。返回删除条数。
    /// </summary>
    public int PruneApplies(DateTime since, IEnumerable<string> keepApplyNos)
    {
        var keep = new HashSet<string>(keepApplyNos, StringComparer.OrdinalIgnoreCase);
        lock (_lock)
        {
            var stale = new List<string>();
            using (var cmd = _conn.CreateCommand())
            {
                cmd.CommandText = "SELECT apply_no FROM applies WHERE order_time >= @since AND order_time <> ''";
                cmd.Parameters.AddWithValue("@since", Ts(since));
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var no = reader.GetString(0);
                    if (!keep.Contains(no))
                        stale.Add(no);
                }
            }

            if (stale.Count == 0)
                return 0;

            using var tx = _conn.BeginTransaction();
            foreach (var no in stale)
                Exec("DELETE FROM applies WHERE apply_no=@no", ("@no", no));
            tx.Commit();
            return stale.Count;
        }
    }

    /// <summary>
    /// 按保留天数清理旧数据（申请单、患者、状态日志、已发报告），days &lt;= 0 表示永久保留。
    /// 患者只在不再被任何申请单引用时删除。
    /// </summary>
    public void PurgeOlderThan(int days)
    {
        if (days <= 0)
            return;

        var cutoff = DateTime.Now.AddDays(-days).ToString("yyyy-MM-dd HH:mm:ss");
        lock (_lock)
        {
            using var tx = _conn.BeginTransaction();
            Exec("DELETE FROM applies WHERE fetched_at < @c", ("@c", cutoff));
            Exec("DELETE FROM status_log WHERE logged_at < @c", ("@c", cutoff));
            Exec("DELETE FROM reports WHERE sent_at < @c", ("@c", cutoff));
            Exec("DELETE FROM apply_status WHERE updated_at < @c", ("@c", cutoff));
            Exec("DELETE FROM patients WHERE updated_at < @c AND patient_id NOT IN (SELECT patient_id FROM applies)", ("@c", cutoff));
            tx.Commit();
        }
    }

    // ---------- 登记 / 报告状态 ----------

    public string? GetRegisterStatus(string applyNo)
    {
        lock (_lock)
            return Scalar("SELECT register_status FROM apply_status WHERE apply_no=@no", ("@no", applyNo)) as string;
    }

    public bool IsSent(string applyNo) => GetRegisterStatus(applyNo) is not null;

    /// <summary>该申请单最近一次已发送的报告（报告单号、发送时间），没有则为 null。</summary>
    public (string ReportNo, string SentAt)? GetLastReport(string applyNo)
    {
        lock (_lock)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT report_no, sent_at FROM reports WHERE apply_no=@no ORDER BY sent_at DESC LIMIT 1";
            cmd.Parameters.AddWithValue("@no", applyNo);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? (reader.GetString(0), reader.GetString(1)) : null;
        }
    }

    public bool HasReport(string applyNo, string reportNo)
    {
        lock (_lock)
            return Scalar("SELECT COUNT(*) FROM reports WHERE apply_no=@no AND report_no=@r", ("@no", applyNo), ("@r", reportNo)) is long n && n > 0;
    }

    public void SetRegisterStatus(string applyNo, string status)
    {
        lock (_lock)
            Exec(@"INSERT INTO apply_status (apply_no, register_status, updated_at) VALUES (@no, @st, @now)
ON CONFLICT(apply_no) DO UPDATE SET register_status=excluded.register_status, updated_at=excluded.updated_at;",
                ("@no", applyNo), ("@st", status), ("@now", Now()));
    }

    public void LogStatus(string applyNo, string examStatusCode, string examStatusName, string operatorCode, bool success, string message)
    {
        lock (_lock)
            Exec(@"INSERT INTO status_log (apply_no, exam_status_code, exam_status_name, operator_code, success, message, logged_at)
VALUES (@no, @code, @name, @op, @ok, @msg, @now)",
                ("@no", applyNo), ("@code", examStatusCode), ("@name", examStatusName), ("@op", operatorCode),
                ("@ok", success ? 1 : 0), ("@msg", message), ("@now", Now()));
    }

    /// <summary>记录一份已推送的报告，并把申请单标记为已登记 / 已出报告。</summary>
    public void SaveReport(ExamReport report, string response)
    {
        var applyNo = report.ApplyNos.FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)) ?? string.Empty;
        lock (_lock)
        {
            using var tx = _conn.BeginTransaction();
            var now = Now();
            Exec(@"INSERT INTO reports (report_no, apply_no, patient_id, patient_name, report_json, response, sent_at)
VALUES (@r, @no, @pid, @pname, @json, @resp, @now)
ON CONFLICT(report_no) DO UPDATE SET apply_no=excluded.apply_no, patient_id=excluded.patient_id, patient_name=excluded.patient_name,
    report_json=excluded.report_json, response=excluded.response, sent_at=excluded.sent_at;",
                ("@r", report.ReportNo), ("@no", applyNo), ("@pid", report.PatientId), ("@pname", report.PatientName),
                ("@json", JsonSerializer.Serialize(report, JsonOptions)), ("@resp", response), ("@now", now));
            Exec(@"INSERT INTO apply_status (apply_no, register_status, report_no, updated_at) VALUES (@no, '1', @r, @now)
ON CONFLICT(apply_no) DO UPDATE SET register_status='1', report_no=excluded.report_no, updated_at=excluded.updated_at;",
                ("@no", applyNo), ("@r", report.ReportNo), ("@now", now));
            tx.Commit();
        }
    }

    /// <summary>把旧版 interop-state.json 的已登记 / 已发报告记录导进来，然后改名备份。</summary>
    public void MigrateLegacyState(string jsonPath)
    {
        if (!File.Exists(jsonPath))
            return;

        try
        {
            var entries = JsonSerializer.Deserialize<Dictionary<string, LegacyEntry>>(File.ReadAllText(jsonPath));
            if (entries is not null)
            {
                lock (_lock)
                {
                    using var tx = _conn.BeginTransaction();
                    foreach (var pair in entries)
                        Exec(@"INSERT OR IGNORE INTO apply_status (apply_no, register_status, report_no, updated_at) VALUES (@no, @st, @r, @now)",
                            ("@no", pair.Key), ("@st", pair.Value.Status ?? "0"), ("@r", pair.Value.ReportId ?? string.Empty), ("@now", Now()));
                    tx.Commit();
                }
            }

            File.Move(jsonPath, jsonPath + ".migrated");
            LogHelper.Info($"已把 {jsonPath} 导入本地数据库（{entries?.Count ?? 0} 条）。");
        }
        catch (Exception ex)
        {
            LogHelper.Error("导入 interop-state.json 失败：" + ex.Message);
        }
    }

    private sealed class LegacyEntry
    {
        public string? Status { get; set; }
        public string? ReportId { get; set; }
    }

    // ---------- 底层 ----------

    private void Exec(string sql, params (string Name, object? Value)[] args)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in args)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    private object? Scalar(string sql, params (string Name, object? Value)[] args)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in args)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        var result = cmd.ExecuteScalar();
        return result is DBNull ? null : result;
    }

    private static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    private static string Ts(DateTime? value) => value?.ToString("yyyyMMddHHmmss") ?? string.Empty;

    private static string FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? string.Empty;

    public void Dispose() => _conn.Dispose();
}
