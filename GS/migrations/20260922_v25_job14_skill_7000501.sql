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

IF EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000501)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.TBL_XWWL_KONGFU
        WHERE FLD_PID = 7000501
          AND FLD_JOB = 4
          AND FLD_LEVEL = 80
          AND FLD_NEEDEXP = 350000
          AND FLD_JOBLEVEL = 4
          AND FLD_MP = 75
          AND FLD_EFFERT = 210
          AND FLD_INDEX = 15
          AND FLD_攻击数量 = 1
          AND FLD_武功类型 = 0
          AND FLD_TYPE = 0
          AND FLD_武功最高级别 = 3
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'PID 7000501 already exists with a different contract; no row was changed.', 16, 1);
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
        7000501, N'Thiên Ma Quân Hoàng Bộ - Đoạn', 450, 450, 75, 80,
        350000, 4, 0, 4, 0, 210,
        15, 1, 0, '450;620;690',
        0, 0, 0, 0,
        0, 3, 1000, 1000,
        1000, N'V25 Job14 direct single-target martial skill; client mugong.cfg L1-L3=(80/350000/75/450,90/400000/100/620,100/500000/160/690); YBi record395 entry3568 gives index15 and effect210 at rel98; no client book PID is assigned in the current item catalog.',
        1000
    );

    INSERT dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918 (FLD_PID, marker)
    VALUES (7000501, N'V25_JOB14_SKILL_7000501_20260922');
END;

COMMIT TRANSACTION;

SELECT FLD_PID, FLD_NAME, FLD_TYPE, FLD_EFFERT, FLD_INDEX, FLD_攻击数量,
       FLD_LEVEL, FLD_NEEDEXP, FLD_MP, FLD_JOBLEVEL, FLD_武功最高级别, FLD_TIME
FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000501;
