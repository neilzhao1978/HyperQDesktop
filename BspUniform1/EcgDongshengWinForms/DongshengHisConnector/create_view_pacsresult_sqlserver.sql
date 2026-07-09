SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'dbo.view_pacsresult', N'U') IS NOT NULL
BEGIN
    RAISERROR('Table dbo.view_pacsresult already exists. Drop or rename it before running this create script.', 16, 1);
    RETURN;
END
GO

CREATE TABLE dbo.view_pacsresult
(
    p0 NVARCHAR(20) NOT NULL,
    p1 NVARCHAR(20) NOT NULL,
    p3 NVARCHAR(128) NOT NULL,
    p4 NVARCHAR(6) NOT NULL,
    nl INT NOT NULL,
    p5 DATE NULL,
    p6 NVARCHAR(200) NOT NULL,
    p7 NVARCHAR(20) NULL,
    p8 DATETIME NULL,
    p9 NVARCHAR(128) NULL,
    p10 NVARCHAR(128) NOT NULL,
    jcysbm NVARCHAR(128) NULL,
    p11 NVARCHAR(128) NOT NULL,
    shysbm NVARCHAR(128) NULL,
    p12 DATETIME NOT NULL,
    p14 NVARCHAR(200) NOT NULL,
    p15 NVARCHAR(200) NOT NULL,
    p16 NVARCHAR(200) NOT NULL,
    p17 NVARCHAR(2) NOT NULL,
    pacsid NVARCHAR(64) NOT NULL
);
GO

CREATE INDEX IX_view_pacsresult_apply
    ON dbo.view_pacsresult (p0, p1);
GO

CREATE INDEX IX_view_pacsresult_pacsid
    ON dbo.view_pacsresult (pacsid);
GO
