SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.view_pacsapply_temp', N'U') IS NOT NULL
BEGIN
    RAISERROR('Table dbo.view_pacsapply_temp already exists. Drop or rename it before running this create script.', 16, 1);
    RETURN;
END
GO

CREATE TABLE dbo.view_pacsapply_temp
(
    hzly NVARCHAR(20) NULL,
    djlsh NVARCHAR(20) NULL,
    lsh NVARCHAR(20) NULL,
    hisjzk NVARCHAR(50) NULL,
    hisysbm NVARCHAR(50) NULL,
    hisysmc NVARCHAR(50) NULL,
    hisksbm NVARCHAR(50) NULL,
    hisksmc NVARCHAR(50) NULL,
    tjbh NVARCHAR(20) NULL,
    tjcs INT NULL,
    xm NVARCHAR(20) NULL,
    lb NVARCHAR(20) NULL,
    nl INT NULL,
    csrq DATE NULL,
    xb NVARCHAR(10) NULL,
    lxdz NVARCHAR(255) NULL,
    sfzh NVARCHAR(30) NULL,
    lxdh NVARCHAR(20) NULL,
    xgdate DATETIME NULL,
    hisregisterid NVARCHAR(20) NULL,
    grdjlsh NVARCHAR(20) NULL,
    jg NVARCHAR(20) NULL,
    hyzt NVARCHAR(20) NULL,
    pacsid NVARCHAR(20) NULL,
    dwbm NVARCHAR(32) NULL,
    dwmc NVARCHAR(255) NULL,
    dysbbm NVARCHAR(20) NULL,
    dysb NVARCHAR(50) NULL,
    bwbm NVARCHAR(20) NULL,
    bw NVARCHAR(255) NULL,
    xgczy NVARCHAR(20) NULL,
    wyh NVARCHAR(20) NULL,
    lisbm NVARCHAR(50) NULL,
    lismc NVARCHAR(50) NULL,
    liszxks NVARCHAR(20) NULL,
    liszxksmc NVARCHAR(20) NULL,
    sjjg NVARCHAR(20) NULL,
    zhmc NVARCHAR(255) NULL,
    zhbm NVARCHAR(50) NULL,
    ksbm NVARCHAR(20) NULL,
    ksmc NVARCHAR(50) NULL,
    recdate NVARCHAR(20) NULL,
    zfbz NVARCHAR(20) NULL,
    send NVARCHAR(20) NULL,
    errmsg NVARCHAR(MAX) NULL,
    val NVARCHAR(20) NULL,
    val1 NVARCHAR(20) NULL,
    djzt NVARCHAR(8) NULL,
    dealbz NVARCHAR(8) NULL,
    standardcode NVARCHAR(32) NULL,
    standardcodename NVARCHAR(128) NULL,
    send_time DATETIME NULL
);
GO

CREATE INDEX IX_view_pacsapply_temp_lsh
    ON dbo.view_pacsapply_temp (lsh);
GO

CREATE INDEX IX_view_pacsapply_temp_query
    ON dbo.view_pacsapply_temp (zfbz, djzt, dysb);
GO

BEGIN TRANSACTION;

;WITH Seq(n) AS
(
    SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5
    UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10
    UNION ALL SELECT 11 UNION ALL SELECT 12 UNION ALL SELECT 13 UNION ALL SELECT 14 UNION ALL SELECT 15
    UNION ALL SELECT 16 UNION ALL SELECT 17 UNION ALL SELECT 18 UNION ALL SELECT 19 UNION ALL SELECT 20
    UNION ALL SELECT 21 UNION ALL SELECT 22 UNION ALL SELECT 23 UNION ALL SELECT 24 UNION ALL SELECT 25
    UNION ALL SELECT 26 UNION ALL SELECT 27 UNION ALL SELECT 28 UNION ALL SELECT 29 UNION ALL SELECT 30
    UNION ALL SELECT 31 UNION ALL SELECT 32 UNION ALL SELECT 33 UNION ALL SELECT 34 UNION ALL SELECT 35
    UNION ALL SELECT 36 UNION ALL SELECT 37 UNION ALL SELECT 38 UNION ALL SELECT 39 UNION ALL SELECT 40
    UNION ALL SELECT 41 UNION ALL SELECT 42 UNION ALL SELECT 43 UNION ALL SELECT 44 UNION ALL SELECT 45
    UNION ALL SELECT 46 UNION ALL SELECT 47 UNION ALL SELECT 48 UNION ALL SELECT 49 UNION ALL SELECT 50
),
BaseTime AS
(
    SELECT CAST('2026-07-08T13:55:58' AS DATETIME) AS now_value
)
INSERT INTO dbo.view_pacsapply_temp
(
    hzly, djlsh, lsh, hisjzk, hisysbm, hisysmc, hisksbm, hisksmc, tjbh, tjcs,
    xm, lb, nl, csrq, xb, lxdz, sfzh, lxdh, xgdate, hisregisterid,
    grdjlsh, jg, hyzt, pacsid, dwbm, dwmc, dysbbm, dysb, bwbm, bw,
    xgczy, wyh, lisbm, lismc, liszxks, liszxksmc, sjjg, zhmc, zhbm, ksbm,
    ksmc, recdate, zfbz, send, errmsg, val, val1, djzt, dealbz, standardcode,
    standardcodename, send_time
)
SELECT
    N'体检' AS hzly,
    N'TJ20260708' + RIGHT(N'0000' + CAST(n AS NVARCHAR(4)), 4) AS djlsh,
    N'PACS20260708' + RIGHT(N'0000' + CAST(n AS NVARCHAR(4)), 4) AS lsh,
    N'CARD' + RIGHT(N'000000' + CAST(n AS NVARCHAR(6)), 6) AS hisjzk,
    N'DR' + RIGHT(N'000' + CAST((n % 8) + 1 AS NVARCHAR(3)), 3) AS hisysbm,
    CASE n % 4 WHEN 0 THEN N'王医生' WHEN 1 THEN N'李医生' WHEN 2 THEN N'张医生' ELSE N'赵医生' END AS hisysmc,
    N'ECG' AS hisksbm,
    N'心电图室' AS hisksmc,
    N'TJBH' + RIGHT(N'000000' + CAST(n AS NVARCHAR(6)), 6) AS tjbh,
    (n % 3) + 1 AS tjcs,
    N'测试患者' + CAST(n AS NVARCHAR(10)) AS xm,
    CASE WHEN n % 2 = 0 THEN N'02' ELSE N'01' END AS lb,
    20 + (n % 60) AS nl,
    DATEADD(YEAR, -(20 + (n % 60)), CAST('2026-07-08' AS DATE)) AS csrq,
    CASE WHEN n % 2 = 0 THEN N'2' ELSE N'1' END AS xb,
    N'测试地址' + CAST(n AS NVARCHAR(10)) + N'号' AS lxdz,
    N'11010119' + RIGHT(N'0000000000' + CAST(n AS NVARCHAR(10)), 10) AS sfzh,
    N'138' + RIGHT(N'00000000' + CAST(n AS NVARCHAR(8)), 8) AS lxdh,
    DATEADD(HOUR, -n, BaseTime.now_value) AS xgdate,
    N'REG' + RIGHT(N'000000' + CAST(n AS NVARCHAR(6)), 6) AS hisregisterid,
    RIGHT(N'00000000' + CAST(n AS NVARCHAR(8)), 8) AS grdjlsh,
    CASE n % 5 WHEN 0 THEN N'满族' WHEN 1 THEN N'汉族' WHEN 2 THEN N'回族' WHEN 3 THEN N'蒙古族' ELSE N'壮族' END AS jg,
    CASE WHEN n % 3 = 0 THEN N'未婚' ELSE N'已婚' END AS hyzt,
    N'PACSID' + RIGHT(N'000000' + CAST(n AS NVARCHAR(6)), 6) AS pacsid,
    N'DW' + RIGHT(N'000' + CAST((n % 6) + 1 AS NVARCHAR(3)), 3) AS dwbm,
    N'东昇模拟单位' + CAST((n % 6) + 1 AS NVARCHAR(10)) AS dwmc,
    N'ECG001' AS dysbbm,
    N'ECG' AS dysb,
    N'BWECG' AS bwbm,
    N'常规心电图' AS bw,
    N'system' AS xgczy,
    N'WYH' + RIGHT(N'000000' + CAST(n AS NVARCHAR(6)), 6) AS wyh,
    N'ECG001' AS lisbm,
    N'静息心电图' AS lismc,
    N'ECG' AS liszxks,
    N'心电图室' AS liszxksmc,
    CAST(30 + (n % 5) * 5 AS NVARCHAR(20)) AS sjjg,
    N'常规十二导联心电图' AS zhmc,
    N'ZH-ECG-001' AS zhbm,
    N'TJKS' AS ksbm,
    N'体检中心' AS ksmc,
    CONVERT(NVARCHAR(19), DATEADD(DAY, -n, BaseTime.now_value), 120) AS recdate,
    N'0' AS zfbz,
    N'0' AS send,
    NULL AS errmsg,
    CASE WHEN n % 10 = 0 THEN N'复查' ELSE NULL END AS val,
    NULL AS val1,
    CASE WHEN n % 5 = 0 THEN N'2' ELSE N'0' END AS djzt,
    N'0' AS dealbz,
    N'STD-ECG-001' AS standardcode,
    N'标准十二导联心电图' AS standardcodename,
    CASE WHEN n % 4 = 0 THEN DATEADD(HOUR, -n, BaseTime.now_value) ELSE NULL END AS send_time
FROM Seq
CROSS JOIN BaseTime;

COMMIT TRANSACTION;
GO

SELECT COUNT(1) AS inserted_rows
FROM dbo.view_pacsapply_temp;
GO
