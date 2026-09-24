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

IF EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000102)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.TBL_XWWL_KONGFU
        WHERE FLD_PID = 7000102
          AND FLD_JOB = 4
          AND FLD_LEVEL = 15
          AND FLD_NEEDEXP = 700
          AND FLD_JOBLEVEL = 0
          AND FLD_EFFERT = 202
          AND FLD_INDEX = 2
		  AND FLD_TYPE = 4
		  AND FLD_攻击数量 = 3
          AND FLD_武功类型 = 0
          AND FLD_武功最高级别 = 3
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'PID 7000102 already exists with a different contract; no row was changed.', 16, 1);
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
        7000102, N'Huyết Vũ Đạn - Bạo', 90, 90, 8, 15,
        700, 4, 0, 0, 4, 202,
        2, 3, 0, '90;100;110',
        10, 4, 800,
        10, 0, 3,
        1320, 600, 1000,
        N'V25 Job14 class23; client mugong.cfg/YBi row 7000102; effect 202 counterpart metadata.',
        1000
    );

    INSERT dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918 (FLD_PID, marker)
    VALUES (7000102, N'V25_JOB14_SKILL_7000102_20260921');
END;

COMMIT TRANSACTION;

SELECT * FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000102;
