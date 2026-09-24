-- =============================================================
-- Migration: 20260917_wearitem_v25_expand
-- Database : rxjhgame
-- Mục đích : Mở rộng FLD_WEARITEM từ varbinary(3650) → varbinary(3850)
--            để hỗ trợ V25 lưu 49 record × 77 byte = 3773 byte.
--            V24 vẫn lưu 3650 byte — backward compatible.
-- Rollback  : Xem phần ROLLBACK ở cuối file.
-- Evidence  :
--   - Runtime V25: TrangBiDaMacTrongO[19] (PlayersBes.cs:6536)
--   - Parser V25 đọc 49 record (PlayersBes.cs:9876)
--   - GetWEARITEMCodesbyte() V25 cần 3773 byte (49 * 77)
--   - SQL hiện tại: varbinary(3650) → sẽ truncate blob 3773 byte
--   - SP XWWL_UPDATE_USER_DATA_NEW: @strWearitem varbinary(3650)
-- =============================================================

USE [rxjhgame];
GO

BEGIN TRANSACTION MigrateWearItem;

-- ----------------------------------------------------------
-- Bước 1: Mở rộng cột FLD_WEARITEM
-- ----------------------------------------------------------
-- Trước: varbinary(3650)
-- Sau  : varbinary(3850)  -- buffer nhỏ phòng tương lai
-- Dữ liệu hiện có không bị ảnh hưởng (chỉ nới rộng, không thu hẹp)
ALTER TABLE [dbo].[TBL_XWWL_Char]
    ALTER COLUMN [FLD_WEARITEM] varbinary(3850);
GO

-- ----------------------------------------------------------
-- Bước 2: Cập nhật stored procedure XWWL_UPDATE_USER_DATA_NEW
-- Chỉ SP này được GS gọi (xác nhận từ PlayersBes.cs:20329)
-- ----------------------------------------------------------
-- Lấy body hiện tại của SP để DROP/CREATE lại với param đã sửa
DECLARE @spBody NVARCHAR(MAX);
SELECT @spBody = OBJECT_DEFINITION(OBJECT_ID('dbo.XWWL_UPDATE_USER_DATA_NEW'));

-- Kiểm tra SP có tồn tại không
IF @spBody IS NULL
BEGIN
    ROLLBACK TRANSACTION MigrateWearItem;
    RAISERROR('XWWL_UPDATE_USER_DATA_NEW not found — migration aborted.', 16, 1);
    RETURN;
END

-- Thay thế khai báo param từ varbinary(3650) → varbinary(3850)
-- trong body của SP (chỉ thay dòng khai báo @strWearitem)
SET @spBody = REPLACE(
    @spBody,
    '@strWearitem varbinary(3650)',
    '@strWearitem varbinary(3850)'
);

-- Kiểm tra xem REPLACE có tác dụng không
IF @spBody NOT LIKE '%@strWearitem varbinary(3850)%'
BEGIN
    ROLLBACK TRANSACTION MigrateWearItem;
    RAISERROR('Pattern "@strWearitem varbinary(3650)" not found in SP body — check SP definition manually.', 16, 1);
    RETURN;
END

-- Xóa SP cũ và tạo lại với body đã sửa
-- (REPLACE "CREATE PROCEDURE" → "ALTER PROCEDURE" để tránh conflict)
SET @spBody = REPLACE(@spBody, 'CREATE PROCEDURE', 'ALTER PROCEDURE');
SET @spBody = REPLACE(@spBody, 'CREATE  PROCEDURE', 'ALTER PROCEDURE');

EXEC sp_executesql @spBody;
GO

COMMIT TRANSACTION MigrateWearItem;
GO

-- ----------------------------------------------------------
-- Xác nhận kết quả sau migration
-- ----------------------------------------------------------
SELECT
    'TABLE' AS [Type],
    COLUMN_NAME AS [Name],
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH AS [MaxLength],
    CASE WHEN CHARACTER_MAXIMUM_LENGTH >= 3773 THEN 'OK' ELSE 'TOO_SMALL' END AS [Status]
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'TBL_XWWL_Char' AND COLUMN_NAME = 'FLD_WEARITEM'

UNION ALL

SELECT
    'SP_PARAM' AS [Type],
    SPECIFIC_NAME AS [Name],
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    CASE WHEN CHARACTER_MAXIMUM_LENGTH >= 3773 THEN 'OK' ELSE 'TOO_SMALL' END AS [Status]
FROM INFORMATION_SCHEMA.PARAMETERS
WHERE SPECIFIC_NAME = 'XWWL_UPDATE_USER_DATA_NEW'
  AND PARAMETER_NAME = '@strWearitem';
GO

-- =============================================================
-- ROLLBACK (chạy thủ công nếu cần hoàn tác):
-- =============================================================
-- ALTER TABLE [dbo].[TBL_XWWL_Char] ALTER COLUMN [FLD_WEARITEM] varbinary(3650);
-- -- Sau đó ALTER PROCEDURE XWWL_UPDATE_USER_DATA_NEW thay varbinary(3850) → varbinary(3650)
-- =============================================================
