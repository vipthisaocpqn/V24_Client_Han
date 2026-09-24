SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

DECLARE @marker nvarchar(64) = N'V25_JOB14_ASC_PROMOTION_20260923';

IF OBJECT_ID(N'dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923', N'U') IS NULL
    THROW 51100, 'Job14 promotion blob backup table does not exist.', 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923 b
    JOIN dbo.TBL_XWWL_Char c ON c.ID = b.character_row_id
    WHERE b.marker = @marker
      AND ISNULL(c.[角色是否在线], 0) <> 0
)
    THROW 51101, 'A backed-up Job14 character is online; stop the character session before rollback.', 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923 b
    JOIN dbo.TBL_XWWL_Char c ON c.ID = b.character_row_id
    WHERE b.marker = @marker
      AND ISNULL(c.FLD_升天武功, 0x) <> ISNULL(b.repaired_blob, 0x)
      AND ISNULL(c.FLD_升天武功, 0x) <> ISNULL(b.old_blob, 0x)
)
    THROW 51102, 'A repaired Job14 blob has changed since migration; rollback refused to preserve newer progress.', 1;

UPDATE c
SET c.FLD_升天武功 = b.old_blob
FROM dbo.TBL_XWWL_Char c
JOIN dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923 b
  ON b.character_row_id = c.ID
WHERE b.marker = @marker
  AND ISNULL(c.[角色是否在线], 0) = 0
  AND ISNULL(c.FLD_升天武功, 0x) = ISNULL(b.repaired_blob, 0x);

SELECT @@ROWCOUNT AS restored_character_count;

COMMIT TRANSACTION;
