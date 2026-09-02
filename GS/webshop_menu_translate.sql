-- Dịch menu web shop (nvarchar) — cập nhật trực tiếp bảng gốc (không cần GAME_TEXT_VI)
-- Merge idempotent. 特卖=Khuyến Mại, 实用=Tiện Dụng, 时装=Thời Trang,
-- 钻石=Kim Cương, 使用帮助=Hướng Dẫn, 元宝购买=Mua Nguyên Bảo, 钻石购买=Mua Kim Cương

UPDATE PublicDb.dbo.GAME_TEXT_VI SET VietnameseText = N'Khuyến Mại'
WHERE SourceDatabase='BBG' AND SourceTable='RXJH_WEB_SHOP_MAIN_MENU' AND SourceKey='1' AND SourceField='MainMenuName';

MERGE PublicDb.dbo.GAME_TEXT_VI AS t
USING (VALUES
  ('BBG', 'RXJH_WEB_SHOP_MAIN_MENU', '1', 'MainMenuName', N'特卖', N'Khuyến Mại'),
  ('BBG', 'RXJH_WEB_SHOP_MAIN_MENU', '2', 'MainMenuName', N'实用', N'Tiện Dụng'),
  ('BBG', 'RXJH_WEB_SHOP_MAIN_MENU', '3', 'MainMenuName', N'时装', N'Thời Trang'),
  ('BBG', 'RXJH_WEB_SHOP_MAIN_MENU', '4', 'MainMenuName', N'钻石', N'Kim Cương'),
  ('BBG', 'RXJH_WEB_SHOP_MAIN_MENU', '5', 'MainMenuName', N'使用帮助', N'Hướng Dẫn Sử Dụng'),
  ('BBG', 'RXJH_WEB_SHOP_SUB_MENU', '1', 'SubMenuName', N'元宝购买', N'Mua Nguyên Bảo'),
  ('BBG', 'RXJH_WEB_SHOP_SUB_MENU', '2', 'SubMenuName', N'元宝购买', N'Mua Nguyên Bảo'),
  ('BBG', 'RXJH_WEB_SHOP_SUB_MENU', '3', 'SubMenuName', N'元宝购买', N'Mua Nguyên Bảo'),
  ('BBG', 'RXJH_WEB_SHOP_SUB_MENU', '4', 'SubMenuName', N'钻石购买', N'Mua Kim Cương')
) AS s (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText)
ON t.SourceDatabase = s.SourceDatabase AND t.SourceTable = s.SourceTable
   AND t.SourceKey = s.SourceKey AND t.SourceField = s.SourceField
WHEN MATCHED THEN UPDATE SET OriginalText = s.OriginalText, VietnameseText = s.VietnameseText, UpdatedAt = GETDATE()
WHEN NOT MATCHED THEN INSERT (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText, IsApproved)
VALUES (s.SourceDatabase, s.SourceTable, s.SourceKey, s.SourceField, s.OriginalText, s.VietnameseText, 1);
