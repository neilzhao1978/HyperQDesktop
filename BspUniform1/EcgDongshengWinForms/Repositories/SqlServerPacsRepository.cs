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

    public async Task<List<PacsApply>> QueryPendingAppliesAsync(string deviceType)
    {
        const string sql = @"
select djlsh,lsh,xm,xb,nl,csrq,sfzh,lxdh,dysb,bw,lisbm,lismc,djzt,xgdate
from view_pacsapply_temp
where zfbz = '0'
  and djzt in ('0','2')
  and dysb = @DeviceType
order by xgdate desc";

        var list = new List<PacsApply>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@DeviceType", deviceType);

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
                ApplyTime = GetNullableDateTime(reader, "xgdate")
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
(p0,p1,p3,p4,nl,p5,p6,p7,p8,p10,jcysbm,p11,shysbm,p12,p14,p15,p16,p17,pacsid)
values
(@p0,@p1,@p3,@p4,@nl,@p5,@p6,@p7,@p8,@p10,@jcysbm,@p11,@shysbm,@p12,@p14,@p15,@p16,@p17,@pacsid)";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@p0", result.PhysicalExamNo);
        cmd.Parameters.AddWithValue("@p1", result.ApplyNo);
        cmd.Parameters.AddWithValue("@p3", result.PatientName);
        cmd.Parameters.AddWithValue("@p4", result.GenderCode);
        cmd.Parameters.AddWithValue("@nl", result.Age ?? 0);
        cmd.Parameters.AddWithValue("@p5", result.Birthday ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@p6", result.BodyPart);
        cmd.Parameters.AddWithValue("@p7", result.ExamItem);
        cmd.Parameters.AddWithValue("@p8", result.ExamTime ?? (object)DBNull.Value);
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

        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static string GetString(SqlDataReader reader, string name)
        => reader[name] == DBNull.Value ? string.Empty : reader[name].ToString() ?? string.Empty;

    private static int? GetNullableInt(SqlDataReader reader, string name)
        => reader[name] == DBNull.Value ? null : Convert.ToInt32(reader[name]);

    private static DateTime? GetNullableDateTime(SqlDataReader reader, string name)
        => reader[name] == DBNull.Value ? null : Convert.ToDateTime(reader[name]);
}
