SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923
    (
        character_row_id int NOT NULL,
        account_id varchar(50) NOT NULL,
        character_name varchar(50) NOT NULL,
        old_blob varbinary(256) NULL,
        repaired_blob varbinary(256) NULL,
        replaced_legacy_count int NOT NULL,
        added_native_count int NOT NULL,
        marker nvarchar(64) NOT NULL,
        backed_up_at datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923
            PRIMARY KEY (character_row_id, marker)
    );
END;

DECLARE @marker nvarchar(64) = N'V25_JOB14_ASC_PROMOTION_20260923';
DECLARE @map TABLE
(
    old_pid int NOT NULL PRIMARY KEY,
    native_pid int NOT NULL UNIQUE,
    required_job_level int NOT NULL
);

INSERT @map (old_pid, native_pid, required_job_level)
VALUES
    (430101, 7004101, 6), (430102, 7004102, 6),
    (430201, 7004201, 7), (430202, 7004202, 7),
    (430301, 7004301, 8), (430302, 7004302, 8),
    (430401, 7004401, 9), (430402, 7004402, 9),
    (430501, 7004501,10), (430502, 7004502,10),
    (436101, 7006101,11), (436102, 7006102,11),
    (436201, 7006201,12), (436202, 7006202,12);

DECLARE
    @character_row_id int,
    @account_id varchar(50),
    @character_name varchar(50),
    @job_level int,
    @is_online int,
    @old_blob varbinary(256),
    @repaired_blob varbinary(256),
    @record varbinary(8),
    @pid_bytes binary(4),
    @pid int,
    @native_pid int,
    @level int,
    @offset int,
    @blob_length int,
    @replaced_count int,
    @added_count int;

DECLARE @seen_native TABLE (pid int NOT NULL PRIMARY KEY);

DECLARE character_cursor CURSOR LOCAL FAST_FORWARD FOR
SELECT ID, FLD_ID, FLD_NAME, FLD_JOB_LEVEL, ISNULL([角色是否在线], 0), FLD_升天武功
FROM dbo.TBL_XWWL_Char WITH (UPDLOCK, HOLDLOCK)
WHERE FLD_JOB = 14;

OPEN character_cursor;
FETCH NEXT FROM character_cursor INTO
    @character_row_id, @account_id, @character_name, @job_level, @is_online, @old_blob;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @blob_length = ISNULL(DATALENGTH(@old_blob), 0);
    IF @blob_length % 8 <> 0
        THROW 51000, 'Job14 ascension blob has an invalid non-8-byte record length; no row was changed.', 1;

    SET @repaired_blob = 0x;
    SET @offset = 1;
    SET @replaced_count = 0;
    SET @added_count = 0;
    DELETE FROM @seen_native;

    WHILE @offset <= @blob_length
    BEGIN
        SET @record = SUBSTRING(@old_blob, @offset, 8);
        SET @pid =
            CONVERT(int, SUBSTRING(@record, 1, 1)) +
            CONVERT(int, SUBSTRING(@record, 2, 1)) * 256 +
            CONVERT(int, SUBSTRING(@record, 3, 1)) * 65536 +
            CONVERT(int, SUBSTRING(@record, 4, 1)) * 16777216;
        SET @level =
            CONVERT(int, SUBSTRING(@record, 5, 1)) +
            CONVERT(int, SUBSTRING(@record, 6, 1)) * 256 +
            CONVERT(int, SUBSTRING(@record, 7, 1)) * 65536 +
            CONVERT(int, SUBSTRING(@record, 8, 1)) * 16777216;
        SET @native_pid = NULL;
        SELECT @native_pid = native_pid FROM @map WHERE old_pid = @pid;

        IF @native_pid IS NOT NULL
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM @seen_native WHERE pid = @native_pid)
            BEGIN
                SET @pid_bytes = CONVERT(binary(4), @native_pid);
                SET @repaired_blob = @repaired_blob +
                    SUBSTRING(@pid_bytes, 4, 1) + SUBSTRING(@pid_bytes, 3, 1) +
                    SUBSTRING(@pid_bytes, 2, 1) + SUBSTRING(@pid_bytes, 1, 1) +
                    0x00000000;
                INSERT @seen_native (pid) VALUES (@native_pid);
            END;
            SET @replaced_count += 1;
        END
        ELSE
        BEGIN
            SET @repaired_blob = @repaired_blob + @record;
            IF EXISTS (SELECT 1 FROM @map WHERE native_pid = @pid)
               AND NOT EXISTS (SELECT 1 FROM @seen_native WHERE pid = @pid)
                INSERT @seen_native (pid) VALUES (@pid);
        END;

        SET @offset += 8;
    END;

    DECLARE native_cursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT native_pid
    FROM @map
    WHERE required_job_level <= @job_level
    ORDER BY required_job_level, native_pid;

    OPEN native_cursor;
    FETCH NEXT FROM native_cursor INTO @native_pid;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM @seen_native WHERE pid = @native_pid)
        BEGIN
            SET @pid_bytes = CONVERT(binary(4), @native_pid);
            SET @repaired_blob = @repaired_blob +
                SUBSTRING(@pid_bytes, 4, 1) + SUBSTRING(@pid_bytes, 3, 1) +
                SUBSTRING(@pid_bytes, 2, 1) + SUBSTRING(@pid_bytes, 1, 1) +
                0x00000000;
            INSERT @seen_native (pid) VALUES (@native_pid);
            SET @added_count += 1;
        END;
        FETCH NEXT FROM native_cursor INTO @native_pid;
    END;
    CLOSE native_cursor;
    DEALLOCATE native_cursor;

    IF DATALENGTH(@repaired_blob) > 256
        THROW 51001, 'Job14 repaired ascension blob exceeds the 256-byte column contract; no row was changed.', 1;

    IF ISNULL(@old_blob, 0x) <> @repaired_blob
    BEGIN
        IF @is_online <> 0
            THROW 51002, 'A target Job14 character is online; stop the character session before applying this repair.', 1;

        IF EXISTS
        (
            SELECT 1
            FROM dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923
            WHERE character_row_id = @character_row_id AND marker = @marker
              AND ISNULL(old_blob, 0x) <> ISNULL(@old_blob, 0x)
        )
            THROW 51003, 'An incompatible backup already exists for this Job14 character; no row was changed.', 1;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923
            WHERE character_row_id = @character_row_id AND marker = @marker
        )
        BEGIN
            INSERT dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923
                (character_row_id, account_id, character_name, old_blob, repaired_blob,
                 replaced_legacy_count, added_native_count, marker)
            VALUES
                (@character_row_id, @account_id, @character_name, @old_blob, @repaired_blob,
                 @replaced_count, @added_count, @marker);
        END;

        UPDATE dbo.TBL_XWWL_Char
        SET FLD_升天武功 = @repaired_blob
        WHERE ID = @character_row_id
          AND ISNULL([角色是否在线], 0) = 0
          AND ISNULL(FLD_升天武功, 0x) = ISNULL(@old_blob, 0x);

        IF @@ROWCOUNT <> 1
            THROW 51004, 'Job14 ascension blob changed concurrently; no row was changed.', 1;
    END;

    FETCH NEXT FROM character_cursor INTO
        @character_row_id, @account_id, @character_name, @job_level, @is_online, @old_blob;
END;

CLOSE character_cursor;
DEALLOCATE character_cursor;

COMMIT TRANSACTION;

SELECT character_name, replaced_legacy_count, added_native_count,
       DATALENGTH(old_blob) AS old_bytes, DATALENGTH(repaired_blob) AS repaired_bytes,
       marker, backed_up_at
FROM dbo.V25_JOB14_ASC_PROMOTION_BLOB_BACKUP_20260923
WHERE marker = @marker
ORDER BY character_name;
