-- Rollback for 20260923_v25_job14_asc_blob_cleanup_7000601_level0.sql
-- Marker-scoped: restores FLD_升天武功 from dbo.V25_ASC_BLOB_BACKUP_20260923.
-- Safety: only writes back when the live column is still empty, so a successfully
-- learned level-1 entry (0xB9D16A0001000000) is never clobbered.

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF EXISTS
(
    SELECT 1
    FROM dbo.V25_ASC_BLOB_BACKUP_20260923
    WHERE FLD_NAME = N'bachphongdan'
      AND marker = N'V25_ASC_BLOB_CLEANUP_20260923'
)
BEGIN
    UPDATE c
    SET c.FLD_升天武功 = b.old_blob
    FROM dbo.TBL_XWWL_Char c
    JOIN dbo.V25_ASC_BLOB_BACKUP_20260923 b ON b.FLD_NAME = c.FLD_NAME
    WHERE b.marker = N'V25_ASC_BLOB_CLEANUP_20260923'
      AND c.FLD_NAME = N'bachphongdan'
      AND DATALENGTH(ISNULL(c.FLD_升天武功, 0x00)) = 0;

    DELETE FROM dbo.V25_ASC_BLOB_BACKUP_20260923
    WHERE FLD_NAME = N'bachphongdan'
      AND marker = N'V25_ASC_BLOB_CLEANUP_20260923';

    PRINT N'Restored the backed-up FLD_升天武功 value.';
END;
ELSE
BEGIN
    PRINT N'No marker-scoped backup row found; nothing to restore.';
END;

COMMIT TRANSACTION;

SELECT FLD_NAME,
       DATALENGTH(ISNULL(FLD_升天武功, 0x00)) AS asc_len_after,
       CONVERT(varchar(200), ISNULL(FLD_升天武功, 0x00), 2) AS asc_hex_after
FROM dbo.TBL_XWWL_Char
WHERE FLD_NAME = N'bachphongdan';
