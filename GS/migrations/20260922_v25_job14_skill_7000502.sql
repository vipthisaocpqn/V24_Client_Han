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

IF EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000502)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.TBL_XWWL_KONGFU
        WHERE FLD_PID = 7000502
          AND FLD_JOB = 4
          AND FLD_LEVEL = 85
          AND FLD_NEEDEXP = 370000
          AND FLD_JOBLEVEL = 4
          AND FLD_MP = 80
          AND FLD_EFFERT = 211
          AND FLD_INDEX = 16
          AND FLD_攻击数量 = 4
          AND FLD_武功类型 = 0
          AND FLD_TYPE = 4
          AND FLD_武功最高级别 = 3
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'PID 7000502 already exists with a different contract; no row was changed.', 16, 1);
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
        FLD_每级加危害, FLD_每级加MP, FLD_每级加历练, FLD_每级加修炼等级,
        FLD_每级武功点数, FLD_武功最高级别, FLD_TIME, FLD_DEATHTIME,
        FLD_CDTIME, FLD_DES, FLD_CDTIME2
    )
    VALUES
    (
        7000502, N'Thiên Ma Quân Hoàng Bộ - Quang', 450, 450, 80, 85,
        370000, 4, 0, 4, 4, 211,
        16, 4, 0, '450;620;690',
        0, 0, 0, 0,
        0, 3, 1000, 1000,
        1000, N'V25 Job14 AOE martial skill; client mugong.cfg L1-L3=(85/370000/80/450/4,95/450000/130/620/4,105/560000/180/690/5); YBi record395 entry3984 gives index16 and effect211 at rel98; no proven client book PID is assigned.',
        1000
    );

    INSERT dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918 (FLD_PID, marker)
    VALUES (7000502, N'V25_JOB14_SKILL_7000502_20260922');
END;

COMMIT TRANSACTION;

SELECT FLD_PID, FLD_NAME, FLD_TYPE, FLD_EFFERT, FLD_INDEX, FLD_攻击数量,
       FLD_LEVEL, FLD_NEEDEXP, FLD_MP, FLD_JOBLEVEL, FLD_武功最高级别, FLD_TIME
FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000502;
