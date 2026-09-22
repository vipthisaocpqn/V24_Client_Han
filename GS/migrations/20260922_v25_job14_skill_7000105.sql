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

IF EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000105)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.TBL_XWWL_KONGFU
        WHERE FLD_PID = 7000105
          AND FLD_JOB = 4
          AND FLD_LEVEL = 15
          AND FLD_NEEDEXP = 1200
          AND FLD_JOBLEVEL = 1
          AND FLD_EFFERT = 205
          AND FLD_INDEX = 5
          AND FLD_攻击数量 = 1
          AND FLD_武功类型 = 0
          AND FLD_TYPE = 0
          AND FLD_武功最高级别 = 3
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'PID 7000105 already exists with a different contract; no row was changed.', 16, 1);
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
        7000105, N'Huyết Vũ Nguyệt Quang', 202, 202, 2, 15,
        1200, 4, 0, 1, 0, 205,
        5, 1, 0, '202;285;360',
        0, 0, 0,
        0, 0, 3,
        1000, 1000, 1000,
        N'V25 Job14 class23 single-target melee; remote contract 0x0045 learn + 0x0009/C0-000A/0561 full-HP single target; login 006B record 8B at slot 5 verified 20260922; legacy timing fields are bounded compatibility defaults.',
        1000
    );

    INSERT dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918 (FLD_PID, marker)
    VALUES (7000105, N'V25_JOB14_SKILL_7000105_20260922');
END;

COMMIT TRANSACTION;

SELECT FLD_PID, FLD_NAME, FLD_TYPE, FLD_EFFERT, FLD_INDEX, FLD_攻击数量,
       FLD_LEVEL, FLD_NEEDEXP, FLD_MP, FLD_JOBLEVEL, FLD_武功最高级别, FLD_TIME
FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000105;
