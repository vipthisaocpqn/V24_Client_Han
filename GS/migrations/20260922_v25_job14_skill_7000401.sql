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

IF EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000401)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.TBL_XWWL_KONGFU
        WHERE FLD_PID = 7000401
          AND FLD_JOB = 4
          AND FLD_LEVEL = 90
          AND FLD_NEEDEXP = 400000
          AND FLD_JOBLEVEL = 1
          AND FLD_EFFERT = 205
          AND FLD_INDEX = 7
          AND FLD_攻击数量 = 3
          AND FLD_武功类型 = 0
          AND FLD_TYPE = 4
          AND FLD_武功最高级别 = 3
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(N'PID 7000401 already exists with a different contract; no row was changed.', 16, 1);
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
        7000401, N'Huyết Vũ Mãn Càn Khôn - Bạo', 550, 550, 100, 90,
        400000, 4, 0, 1, 4, 205,
        7, 3, 0, '550;600;670',
        0, 0, 0,
        0, 0, 3,
        1000, 1000, 1000,
        N'V25 Job14 book2 AOE 3 targets (+1 at max level per client desc); values from client mugong.cfg rows 7000401 L1-L3 (90/400000/100/550, 95/450000/120/600, 100/500000/160/670); martial index 7 (006B pid@116, level@406, max@558); EFFERT=205 CONFIRMED from decoded YBi entry field rel98 (7000402=206, 7000403=207, 7000404=208, 7000405=212, 7000406/407=213; hypothesis 210 falsified at runtime 20260922 and corrected same day); FLD_TIME=1000 matches 7000104 precedent.',
        1000
    );

    INSERT dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918 (FLD_PID, marker)
    VALUES (7000401, N'V25_JOB14_SKILL_7000401_20260922');
END;

COMMIT TRANSACTION;

SELECT FLD_PID, FLD_NAME, FLD_TYPE, FLD_EFFERT, FLD_INDEX, FLD_攻击数量,
       FLD_LEVEL, FLD_NEEDEXP, FLD_MP, FLD_JOBLEVEL, FLD_武功最高级别, FLD_TIME
FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID = 7000401;
