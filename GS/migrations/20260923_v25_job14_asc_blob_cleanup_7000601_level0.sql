-- V25 Job14 ascension (Thang Thien / 升天武功) blob cleanup for bachphongdan.
--
-- Evidence (2026-09-23):
--   FLD_升天武功 = 0x19D26A0000000000 -> one 8-byte record [int32 pid][int32 level]
--   decoded little-endian = PID 7000601, level 0.
--   PID 7000601 exists in PublicDB.dbo.TBL_XWWL_KONGFU
--   (name 혈우폭풍(승), FLD_武功类型 = 3, FLD_INDEX = 18, FLD_武功最高级别 = 7),
--   so the record is a valid skill reference, NOT an unknown PID.
--   A full audit of every character blob (457 chars / 2381 records) shows 0 records
--   whose PID is missing from the catalog.
--
-- Why level 0 must be cleared:
--   PlayersBes.cs:9823-9836 loads each record into VoCongMoi[FLD_武功类型, FLD_INDEX],
--   so this record occupies VoCongMoi[3,18] with 武功_等级 = min(0, 7) = 0.
--   LoaiVoCong.检查修炼条件 (LoaiVoCong.cs:472-489) rejects any learn request when
--   VoCongMoi[3,18] is already filled ("cannot cultivate twice"), which is why the
--   ascension book 1000002215 cannot be learned and the client shows the skill dimmed.
--   Removing the level-0 record lets the normal book path create the entry at level 1.
--
-- Precondition: the character must be logged OUT. While online, the periodic character
-- save rewrites FLD_升天武功 from the in-memory grid (every ~3 minutes) and would undo this.
--
-- The UPDATE is guarded on the exact current value, so re-running is a no-op and any
-- unexpected value aborts without touching the row.

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.V25_ASC_BLOB_BACKUP_20260923', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.V25_ASC_BLOB_BACKUP_20260923
    (
        FLD_NAME nvarchar(32) NOT NULL PRIMARY KEY,
        old_blob varbinary(256) NULL,
        old_len int NOT NULL,
        marker nvarchar(64) NOT NULL,
        backed_up_at datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;

IF EXISTS
(
    SELECT 1
    FROM dbo.TBL_XWWL_Char
    WHERE FLD_NAME = N'bachphongdan'
      AND FLD_升天武功 = 0x19D26A0000000000
)
BEGIN
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.V25_ASC_BLOB_BACKUP_20260923
        WHERE FLD_NAME = N'bachphongdan'
          AND marker = N'V25_ASC_BLOB_CLEANUP_20260923'
    )
    BEGIN
        INSERT dbo.V25_ASC_BLOB_BACKUP_20260923 (FLD_NAME, old_blob, old_len, marker)
        SELECT FLD_NAME, FLD_升天武功, DATALENGTH(FLD_升天武功), N'V25_ASC_BLOB_CLEANUP_20260923'
        FROM dbo.TBL_XWWL_Char
        WHERE FLD_NAME = N'bachphongdan';
    END;

    UPDATE dbo.TBL_XWWL_Char
    SET FLD_升天武功 = 0x
    WHERE FLD_NAME = N'bachphongdan'
      AND FLD_升天武功 = 0x19D26A0000000000;
END;
ELSE
BEGIN
    PRINT N'No matching level-0 record; nothing changed (already cleaned, or the value differs).';
END;

COMMIT TRANSACTION;

SELECT FLD_NAME,
       DATALENGTH(ISNULL(FLD_升天武功, 0x00)) AS asc_len_after,
       CONVERT(varchar(200), ISNULL(FLD_升天武功, 0x00), 2) AS asc_hex_after
FROM dbo.TBL_XWWL_Char
WHERE FLD_NAME = N'bachphongdan';

SELECT FLD_NAME, old_len, CONVERT(varchar(200), ISNULL(old_blob, 0x00), 2) AS backed_up_hex, marker
FROM dbo.V25_ASC_BLOB_BACKUP_20260923
WHERE FLD_NAME = N'bachphongdan';
