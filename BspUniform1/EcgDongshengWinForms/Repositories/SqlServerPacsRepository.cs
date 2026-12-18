using EcgDongshengWinForms.Models;
using Microsoft.Data.SqlClient;

namespace EcgDongshengWinForms.Repositories;

public class SqlServerPacsRepository : IPacsRepository
{
    private readonly string _connectionString;

    public SqlServerPacsRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<int> CountPendingAppliesAsync(IReadOnlyList<string> deviceTypes, bool filterSentApplies, int? recentDays)
    {
        if (deviceTypes.Count == 0)
        {
            return 0;
        }

        var sql = $@"
select count(1)
from view_pacsapply_temp a
where a.zfbz = '0'
  and a.dysb in ({BuildDeviceTypeParameterNames(deviceTypes)})";
        if (recentDays.HasValue)
        {
            sql += @"
  and a.xgdate >= @RecentStartTime
  and a.xgdate <= @RecentEndTime";
        }

        if (filterSentApplies)
        {
            sql += @"
  and not exists (
      select 1
      from view_pacsresult r
      where r.p0 = a.djlsh
        and r.p1 = a.lsh
  )";
        }

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        AddDeviceTypeParameters(cmd, deviceTypes);
        if (recentDays.HasValue)
        {
            AddRecentTimeParameters(cmd, recentDays.Value);
        }

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<List<PacsApply>> QueryPendingAppliesAsync(IReadOnlyList<string> deviceTypes, int pageNumber, int pageSize, bool filterSentApplies, int? recentDays)
    {
        if (deviceTypes.Count == 0)
        {
            return new List<PacsApply>();
        }

        var sql = $@"
select djlsh,lsh,xm,xb,nl,csrq,sfzh,lxdh,dysb,bw,lisbm,lismc,djzt,xgdate,reportfile
from (
    select a.djlsh,a.lsh,a.xm,a.xb,a.nl,a.csrq,a.sfzh,a.lxdh,a.dysb,a.bw,a.lisbm,a.lismc,a.djzt,a.xgdate,
           (
               select top 1 r.p16
               from view_pacsresult r
               where r.p0 = a.djlsh
                 and r.p1 = a.lsh
               order by r.p12 desc, r.pacsid desc
           ) as reportfile,
           row_number() over (order by a.xgdate desc, a.lsh desc) as RowNo
    from view_pacsapply_temp a
    where a.zfbz = '0'
      and a.dysb in ({BuildDeviceTypeParameterNames(deviceTypes)})";
        if (recentDays.HasValue)
        {
            sql += @"
      and a.xgdate >= @RecentStartTime
      and a.xgdate <= @RecentEndTime";
        }

        if (filterSentApplies)
        {
            sql += @"
      and not exists (
          select 1
          from view_pacsresult r
          where r.p0 = a.djlsh
            and r.p1 = a.lsh
      )";
        }

        sql += @"
) Pending
where RowNo between @StartRow and @EndRow
order by RowNo";

        var safePageNumber = Math.Max(pageNumber, 1);
        var safePageSize = Math.Max(pageSize, 1);
        var startRow = ((safePageNumber - 1) * safePageSize) + 1;
        var endRow = startRow + safePageSize - 1;
        var list = new List<PacsApply>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        AddDeviceTypeParameters(cmd, deviceTypes);
        cmd.Parameters.AddWithValue("@StartRow", startRow);
        cmd.Parameters.AddWithValue("@EndRow", endRow);
        if (recentDays.HasValue)
        {
            AddRecentTimeParameters(cmd, recentDays.Value);
        }

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new PacsApply
            {
                PhysicalExamNo = GetString(reader, "djlsh"),
                ApplyNo = GetString(reader, "lsh"),
                PatientName = GetString(reader, "xm"),
                GenderCode = GetString(reader, "xb"),
                Age = GetNullableInt(reader, "nl"),
                Birthday = GetNullableDateTime(reader, "csrq"),
                IdCardNo = GetString(reader, "sfzh"),
                Phone = GetString(reader, "lxdh"),
                DeviceType = GetString(reader, "dysb"),
                BodyPart = GetString(reader, "bw"),
                ProjectCode = GetString(reader, "lisbm"),
                ProjectName = GetString(reader, "lismc"),
                RegisterStatus = GetString(reader, "djzt"),
                ApplyTime = GetNullableDateTime(reader, "xgdate"),
                ReportFile = GetString(reader, "reportfile")
            });
        }
        return list;
    }

    public async Task<bool> UpdateRegisterStatusAsync(string physicalExamNo, string applyNo, string status)
    {
        const string sql = @"
update view_pacsapply_temp
set djzt = @Status,
    dealbz = '0'
where djlsh = @PhysicalExamNo
  and lsh = @ApplyNo";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Status", status);
        cmd.Parameters.AddWithValue("@PhysicalExamNo", physicalExamNo);
        cmd.Parameters.AddWithValue("@ApplyNo", applyNo);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> MarkApplyRegisteredByApplyNoAsync(string applyNo)
    {
        const string sql = @"
update view_pacsapply_temp
set djzt = '1',
    dealbz = '0'
where lsh = @ApplyNo";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ApplyNo", applyNo);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<PacsResult?> GetLatestPacsResultAsync(string physicalExamNo, string applyNo)
    {
        const string sql = @"
select top 1 p0,p1,p3,p4,nl,p5,p6,p7,p8,p9,p10,jcysbm,p11,shysbm,p12,p14,p15,p16,p17,pacsid
from view_pacsresult
where p0 = @PhysicalExamNo
  and p1 = @ApplyNo
order by p12 desc, pacsid desc";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PhysicalExamNo", physicalExamNo);
        cmd.Parameters.AddWithValue("@ApplyNo", applyNo);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new PacsResult
        {
            PhysicalExamNo = GetString(reader, "p0"),
            ApplyNo = GetString(reader, "p1"),
            PatientName = GetString(reader, "p3"),
            GenderCode = GetString(reader, "p4"),
            Age = GetNullableInt(reader, "nl"),
            Birthday = GetNullableDateTime(reader, "p5"),
            BodyPart = GetString(reader, "p6"),
            ExamItem = GetString(reader, "p7"),
            ExamTime = GetNullableDateTime(reader, "p8"),
            ReportDoctorName = GetString(reader, "p9"),
            ExamDoctorName = GetString(reader, "p10"),
            ExamDoctorCode = GetString(reader, "jcysbm"),
            AuditDoctorName = GetString(reader, "p11"),
            AuditDoctorCode = GetString(reader, "shysbm"),
            AuditTime = GetNullableDateTime(reader, "p12") ?? default,
            Description = GetString(reader, "p14"),
            Conclusion = GetString(reader, "p15"),
            ReportUrl = GetString(reader, "p16"),
            PositiveFlag = GetString(reader, "p17"),
            ReportId = GetString(reader, "pacsid")
        };
    }

    public async Task<bool> ExistsResultAsync(string physicalExamNo, string applyNo, string reportId)
    {
        const string sql = @"
select count(1)
from view_pacsresult
where p0 = @PhysicalExamNo and p1 = @ApplyNo and pacsid = @ReportId";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PhysicalExamNo", physicalExamNo);
        cmd.Parameters.AddWithValue("@ApplyNo", applyNo);
        cmd.Parameters.AddWithValue("@ReportId", reportId);
        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        return count > 0;
    }

    public async Task<bool> InsertPacsResultAsync(PacsResult result)
    {
        const string sql = @"
insert into view_pacsresult
(p0,p1,p3,p4,nl,p5,p6,p7,p8,p9,p10,jcysbm,p11,shysbm,p12,p14,p15,p16,p17,pacsid)
values
(@p0,@p1,@p3,@p4,@nl,@p5,@p6,@p7,@p8,@p9,@p10,@jcysbm,@p11,@shysbm,@p12,@p14,@p15,@p16,@p17,@pacsid)";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        AddPacsResultParameters(cmd, result);

        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> SaveResultAndMarkApplyRegisteredAsync(PacsResult result)
    {
        const string existsSql = @"
select count(1)
from view_pacsresult
where p0 = @PhysicalExamNo and p1 = @ApplyNo";

        const string insertSql = @"
insert into view_pacsresult
(p0,p1,p3,p4,nl,p5,p6,p7,p8,p9,p10,jcysbm,p11,shysbm,p12,p14,p15,p16,p17,pacsid)
values
(@p0,@p1,@p3,@p4,@nl,@p5,@p6,@p7,@p8,@p9,@p10,@jcysbm,@p11,@shysbm,@p12,@p14,@p15,@p16,@p17,@pacsid)";

        const string updateSql = @"
update view_pacsresult
set p3 = @p3,
    p4 = @p4,
    nl = @nl,
    p5 = @p5,
    p6 = @p6,
    p7 = @p7,
    p8 = @p8,
    p9 = @p9,
    p10 = @p10,
    jcysbm = @jcysbm,
    p11 = @p11,
    shysbm = @shysbm,
    p12 = @p12,
    p14 = @p14,
    p15 = @p15,
    p16 = @p16,
    p17 = @p17,
    pacsid = @pacsid
where p0 = @p0 and p1 = @p1";

        const string updateApplySql = @"
update view_pacsapply_temp
set djzt = '1',
    dealbz = '0'
where lsh = @ApplyNo";

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        using var transaction = conn.BeginTransaction();

        try
        {
            using var existsCmd = new SqlCommand(existsSql, conn, transaction);
            existsCmd.Parameters.AddWithValue("@PhysicalExamNo", result.PhysicalExamNo);
            existsCmd.Parameters.AddWithValue("@ApplyNo", result.ApplyNo);
            var exists = Convert.ToInt32(await existsCmd.ExecuteScalarAsync()) > 0;

            using var saveCmd = new SqlCommand(exists ? updateSql : insertSql, conn, transaction);
            AddPacsResultParameters(saveCmd, result);
            if (await saveCmd.ExecuteNonQueryAsync() <= 0)
            {
                transaction.Rollback();
                return false;
            }

            using var updateApplyCmd = new SqlCommand(updateApplySql, conn, transaction);
            updateApplyCmd.Parameters.AddWithValue("@ApplyNo", result.ApplyNo);
            if (await updateApplyCmd.ExecuteNonQueryAsync() <= 0)
            {
                transaction.Rollback();
                return false;
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void AddPacsResultParameters(SqlCommand cmd, PacsResult result)
    {
        cmd.Parameters.AddWithValue("@p0", result.PhysicalExamNo);
        cmd.Parameters.AddWithValue("@p1", result.ApplyNo);
        cmd.Parameters.AddWithValue("@p3", result.PatientName);
        cmd.Parameters.AddWithValue("@p4", result.GenderCode);
        cmd.Parameters.AddWithValue("@nl", result.Age ?? 0);
        cmd.Parameters.AddWithValue("@p5", result.Birthday ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@p6", result.BodyPart);
        cmd.Parameters.AddWithValue("@p7", result.ExamItem);
        cmd.Parameters.AddWithValue("@p8", result.ExamTime ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@p9", string.IsNullOrWhiteSpace(result.ReportDoctorName) ? (object)DBNull.Value : result.ReportDoctorName);
        cmd.Parameters.AddWithValue("@p10", result.ExamDoctorName);
        cmd.Parameters.AddWithValue("@jcysbm", result.ExamDoctorCode);
        cmd.Parameters.AddWithValue("@p11", result.AuditDoctorName);
        cmd.Parameters.AddWithValue("@shysbm", result.AuditDoctorCode);
        cmd.Parameters.AddWithValue("@p12", result.AuditTime);
        cmd.Parameters.AddWithValue("@p14", result.Description);
        cmd.Parameters.AddWithValue("@p15", result.Conclusion);
        cmd.Parameters.AddWithValue("@p16", result.ReportUrl);
        cmd.Parameters.AddWithValue("@p17", result.PositiveFlag);
        cmd.Parameters.AddWithValue("@pacsid", result.ReportId);
    }

    private static string BuildDeviceTypeParameterNames(IReadOnlyList<string> deviceTypes)
    {
        return string.Join(", ", Enumerable.Range(0, deviceTypes.Count).Select(i => "@DeviceType" + i));
    }

    private static void AddDeviceTypeParameters(SqlCommand cmd, IReadOnlyList<string> deviceTypes)
    {
        for (var i = 0; i < deviceTypes.Count; i++)
        {
            cmd.Parameters.AddWithValue("@DeviceType" + i, deviceTypes[i]);
        }
    }

    private static void AddRecentTimeParameters(SqlCommand cmd, int recentDays)
    {
        var safeDays = Math.Max(recentDays, 1);
        var now = DateTime.Now;
        var startTime = now.Date.AddDays(-(safeDays - 1));
        cmd.Parameters.AddWithValue("@RecentStartTime", startTime);
        cmd.Parameters.AddWithValue("@RecentEndTime", now);
    }

    private static string GetString(SqlDataReader reader, string name)
        => reader[name] == DBNull.Value ? string.Empty : reader[name].ToString() ?? string.Empty;

    private static int? GetNullableInt(SqlDataReader reader, string name)
        => reader[name] == DBNull.Value ? null : Convert.ToInt32(reader[name]);

    private static DateTime? GetNullableDateTime(SqlDataReader reader, string name)
        => reader[name] == DBNull.Value ? null : Convert.ToDateTime(reader[name]);
}
