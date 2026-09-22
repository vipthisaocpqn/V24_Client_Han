SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918
    (
        FLD_PID int NOT NULL PRIMARY KEY,
        marker nvarchar(64) NOT NULL,
        restored_at datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;

IF EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000404)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.TBL_XWWL_KONGFU
        WHERE FLD_PID = 7000404
          AND FLD_JOB = 4
          AND FLD_LEVEL = 100
          AND FLD_NEEDEXP = 510000
          AND FLD_JOBLEVEL = 5
          AND FLD_EFFERT = 208
          AND FLD_INDEX = 10
          AND FLD_攻击数量 = 3
          AND FLD_武功类型 = 0
          AND FLD_TYPE = 4
          AND FLD_武功最高级别 = 3
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'PID 7000404 already exists with a different contract; no row was changed.', 16, 1);
        RETURN;
    END;
END;
ELSE
BEGIN
    INSERT dbo.TBL_XWWL_KONGFU
    (
        FLD_PID, FLD_NAME, FLD_SOURCE_AT, FLD_AT, FLD_MP, FLD_LEVEL,
        FLD_NEEDEXP, FLD_JOB, FLD_ZX, FLD_JOBLEVEL, FLD_TYPE, FLD_EFFERT,
        FLD_INDEX, FLD_攻击数量, FLD_武功类型, FLD_每级危害,
        FLD_每级加危害, FLD_每级加MP, FLD_每级加历练,
        FLD_每级加修炼等级, FLD_每级武功点数, FLD_武功最高级别,
        FLD_TIME, FLD_DEATHTIME, FLD_CDTIME, FLD_DES, FLD_CDTIME2
    )
    VALUES
    (
        7000404, N'Huyết Vũ Kiếp Thiên Hạ - Quang', 700, 700, 165, 100,
        510000, 4, 0, 5, 4, 208,
        10, 3, 0, '700;750;800',
        0, 0, 0,
        0, 0, 3,
        1000, 1000, 1000,
        N'V25 Job14 book2 AOE; client mugong.cfg L1-L3=(100/510000/165/700/3,105/560000/185/750/3,110/600000/200/800/4); decoded YBi record394 entry4560 gives index10 and effect208 at rel98; client 0x0045 requests were observed and rejected only for missing DB row.',
        1000
    );

    INSERT dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918 (FLD_PID, marker)
    VALUES (7000404, N'V25_JOB14_SKILL_7000404_20260922');
END;

COMMIT TRANSACTION;

SELECT FLD_PID, FLD_NAME, FLD_TYPE, FLD_EFFERT, FLD_INDEX, FLD_攻击数量,
       FLD_LEVEL, FLD_NEEDEXP, FLD_MP, FLD_JOBLEVEL, FLD_武功最高级别, FLD_TIME
FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000404;
