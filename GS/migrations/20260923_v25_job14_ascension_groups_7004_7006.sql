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

DECLARE @marker nvarchar(64) = N'V25_JOB14_ASC_GROUPS_20260923';
DECLARE @inserted TABLE (pid int PRIMARY KEY);
DECLARE @expected TABLE
(
    pid int PRIMARY KEY,
    source_pid int NOT NULL,
    skill_name nvarchar(128) NOT NULL,
    at_value int NOT NULL,
    mp_value int NOT NULL,
    player_level int NOT NULL,
    need_exp int NOT NULL,
    job_level int NOT NULL,
    effect_id int NOT NULL,
    skill_index int NOT NULL,
    target_count int NOT NULL,
    add_damage int NOT NULL,
    add_mp int NOT NULL,
    add_exp int NOT NULL,
    point_cost int NOT NULL,
    skill_description nvarchar(256) NOT NULL
);

-- Exact V25 child fields are decoded from the 416-byte YBi records.  Only
-- FLD_TYPE and timing fields are inherited from the matching Job13 row with
-- the same type-3/index lineage because those fields are not exposed by YBi.
INSERT @expected
    (pid, source_pid, skill_name, at_value, mp_value, player_level, need_exp,
     job_level, effect_id, skill_index, target_count, add_damage, add_mp,
     add_exp, point_cost, skill_description)
VALUES
    (7004101,6004101,N'Huyết Vũ Kiếp Thiên Hạ - Thăng Quyết 1', 800,230,110, 800000, 6,315, 1,1, 90,20, 200000, 3,N'Võ công tầm xa đơn mục tiêu'),
    (7004102,6004102,N'Huyết Vũ Mãn Càn Khôn - Thăng Quyết 1',  700,240,110,1000000, 6,316, 2,3, 60,25, 300000, 3,N'Võ công phạm vi 3 mục tiêu'),
    (7004201,6004201,N'Huyết Vũ Kiếp Thiên Hạ - Thăng Quyết 2', 850,250,120,1000000, 7,315, 4,1,105,25, 300000, 4,N'Võ công tầm xa đơn mục tiêu'),
    (7004202,6004202,N'Huyết Vũ Mãn Càn Khôn - Thăng Quyết 2',  750,260,120,1200000, 7,316, 5,4, 75,30, 400000, 4,N'Võ công phạm vi 4 mục tiêu'),
    (7004301,6004301,N'Huyết Vũ Kiếp Thiên Hạ - Thăng Quyết 3', 900,270,130,1200000, 8,315, 7,1,120,30, 400000, 5,N'Võ công tầm xa đơn mục tiêu'),
    (7004302,6004302,N'Huyết Vũ Mãn Càn Khôn - Thăng Quyết 3',  800,280,130,1400000, 8,316, 8,5, 90,35, 500000, 5,N'Võ công phạm vi 5 mục tiêu'),
    (7004401,6004401,N'Huyết Vũ Toái Hồn',                       950,290,140,1400000, 9,326,10,1,130,35, 500000, 6,N'Võ công tầm xa đơn mục tiêu'),
    (7004402,6004402,N'Huyết Vũ Toái Hồn Trảm',                  850,300,140,1600000, 9,327,11,5,110,40, 600000, 6,N'Võ công phạm vi 5 mục tiêu'),
    (7004501,6004501,N'Huyết Vũ Quỷ Trảm',                      1000,310,150,1600000,10,330,13,1,140,40, 600000, 7,N'Võ công tầm xa đơn mục tiêu'),
    (7004502,6004502,N'Huyết Vũ Trảm Huyết Trận',                900,320,150,1800000,10,331,14,5,130,45, 700000, 7,N'Võ công phạm vi 5 mục tiêu'),
    (7006101,6006101,N'Huyết Vũ Vũ Kích',                       1100,350,160,2000000,11,338,23,1,170,50, 800000, 9,N'Võ công tầm xa đơn mục tiêu'),
    (7006102,6006102,N'Huyết Vũ Hồn Linh Vũ',                   1000,360,160,2200000,11,339,24,5,160,55, 900000, 9,N'Võ công phạm vi 5 mục tiêu'),
    (7006201,6006201,N'Huyết Vũ Lạc Hồn',                       1200,390,170,2400000,12,341,27,1,210,60,1000000,11,N'Võ công tầm xa đơn mục tiêu'),
    (7006202,6006202,N'Huyết Vũ Bạo Toái Chưởng',               1100,400,170,2600000,12,342,28,5,180,65,1100000,11,N'Võ công phạm vi 5 mục tiêu');

IF EXISTS
(
    SELECT 1
    FROM @expected e
    WHERE NOT EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU s WHERE s.FLD_PID = e.source_pid)
)
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'Matching Job13 lineage row is missing; no V25 Job14 ascension row was changed.', 16, 1);
    RETURN;
END;

IF EXISTS
(
    SELECT 1
    FROM @expected e
    JOIN dbo.TBL_XWWL_KONGFU k ON k.FLD_PID = e.pid
	WHERE k.FLD_JOB <> 14 OR k.FLD_ZX <> 0 OR k.FLD_武功类型 <> 3
       OR k.FLD_INDEX <> e.skill_index OR k.FLD_LEVEL <> e.player_level
       OR k.FLD_JOBLEVEL <> e.job_level OR k.FLD_NEEDEXP <> e.need_exp
       OR k.FLD_MP <> e.mp_value OR k.FLD_AT <> e.at_value
       OR k.FLD_EFFERT <> e.effect_id OR k.FLD_攻击数量 <> e.target_count
       OR k.FLD_武功最高级别 <> 10
)
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'At least one V25 Job14 ascension PID already exists with a different contract; no row was changed.', 16, 1);
    RETURN;
END;

INSERT dbo.TBL_XWWL_KONGFU
(
    FLD_PID, FLD_NAME, FLD_SOURCE_AT, FLD_AT, FLD_MP, FLD_LEVEL,
    FLD_NEEDEXP, FLD_JOB, FLD_ZX, FLD_JOBLEVEL, FLD_TYPE, FLD_EFFERT,
    FLD_INDEX, FLD_攻击数量, FLD_武功类型, FLD_每级危害,
    FLD_每级加危害, FLD_每级加MP, FLD_每级加历练, FLD_每级加修炼等级,
    FLD_每级武功点数, FLD_武功最高级别, FLD_TIME, FLD_DEATHTIME,
    FLD_CDTIME, FLD_DES, FLD_CDTIME2
)
OUTPUT inserted.FLD_PID INTO @inserted(pid)
SELECT
    e.pid, e.skill_name, e.at_value, e.at_value, e.mp_value, e.player_level,
	e.need_exp, 14, 0, e.job_level, s.FLD_TYPE, e.effect_id,
    e.skill_index, e.target_count, 3, NULL,
    e.add_damage, e.add_mp, e.add_exp, 0,
    e.point_cost, 10, s.FLD_TIME, s.FLD_DEATHTIME,
    s.FLD_CDTIME, e.skill_description + N'; V25 YBi 416-byte child record; timing/type inherited from PID ' + CONVERT(nvarchar(16), e.source_pid) + N'.', s.FLD_CDTIME2
FROM @expected e
JOIN dbo.TBL_XWWL_KONGFU s ON s.FLD_PID = e.source_pid
WHERE NOT EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU k WHERE k.FLD_PID = e.pid);

INSERT dbo.TBL_XWWL_KONGFU_V25_RESTORE_20260918 (FLD_PID, marker)
SELECT i.pid, @marker
FROM @inserted i;

COMMIT TRANSACTION;

SELECT FLD_PID, FLD_NAME, FLD_JOB, FLD_武功类型, FLD_INDEX, FLD_LEVEL,
       FLD_JOBLEVEL, FLD_NEEDEXP, FLD_MP, FLD_AT, FLD_TYPE, FLD_EFFERT,
       FLD_攻击数量, FLD_每级加危害, FLD_每级加MP, FLD_每级加历练,
       FLD_每级武功点数, FLD_武功最高级别
FROM dbo.TBL_XWWL_KONGFU
WHERE FLD_PID IN (SELECT pid FROM @expected)
ORDER BY FLD_PID;
