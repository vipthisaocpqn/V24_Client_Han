# -*- coding: utf-8 -*-
"""Sinh SQL dịch tên item web shop → bảng PublicDb.dbo.GAME_TEXT_VI."""
import json

TOKENS = [
    ("暗影刺客", "Ám Ảnh Sát Thủ"), ("特种军官", "Đặc Chủng Quân Quan"),
    ("斗战", "Đấu Chiến"), ("男", "Nam"), ("女", "Nữ"),
    ("称号宝石", "Đá Danh Hiệu"), ("安全模式守护符", "Bùa Hộ Thân An Toàn"),
    ("一键满药", "Đầy Thuốc 1 Phím"), ("花珠", "Ngọc Hoa"),
    ("粉红", "Hồng"), ("蓝色", "Xanh Dương"), ("灰色", "Xám"),
    ("橘黄", "Cam"), ("红色", "Đỏ"),
    ("清心丹", "Đơn Thanh Tâm"), ("披风礼盒", "Hộp Quà Choàng"),
    ("武勋丹", "Đạn Võ Huân"), ("随即", "Ngẫu Nhiên"),
    ("封印宝箱", "Rương Phong Ấn"), ("安全模式解除符", "Bùa Giải An Toàn"),
    ("地下密路宝珠", "Ngọc Lộ Mật Đạo"),
    ("强化", "Cường Hóa"), ("一套", "Cả Bộ"),
    ("玫瑰花", "Hoa Hồng"), ("朵", "Bông"),
    ("灵宠", "Thú Cưng"), ("立刻孵化符", "Bùa Ấp Ngay"),
    ("中级", "Trung Cấp"), ("初级", "Sơ Cấp"), ("高级", "Cao Cấp"),
    ("奇玉石", "Ngọc Kỳ Thạch"), ("属性转移符", "Bùa Chuyển Thuộc Tính"),
    ("宠物", "Thú Cưng"), ("集魂石", "Hồn Tập Thạch"),
    ("天然", "Thiên Nhiên"),
    ("金刚水玉", "Kim Cương Thủy Ngọc"), ("蜘蛛金丝", "Như Ý Kim Tơ"),
    ("霸玉金石", "Bá Ngọc Kim Thạch"), ("霸玉金帛", "Bá Ngọc Kim Bạch"),
    ("四神之", "Tứ Thần"), ("玄武", "Huyền Vũ"), ("朱雀", "Chu Tước"),
    ("白虎", "Bạch Hổ"), ("青龙", "Thanh Long"),
    ("驭兽", "Ngự Thú"), ("宝盒", "Hộp Báu"),
    ("武防", "Võ Phòng"), ("攻击", "Tấn Công"), ("生命", "Sinh Mệnh"),
    ("武功", "Võ Công"), ("防御", "Phòng Thủ"), ("灵兽经验", "EXP Linh Thú"),
    ("侠客行囊", "Túi Hiệp Khách"), ("超级", "Siêu Cấp"),
    ("炫彩丹", "Đạn Đa Sắc"), ("太极神丹", "Thái Cực Thần Đơn"),
    ("至尊", "Chí Tôn"), ("血兽丹", "Huyết Thú Đơn"),
    ("取玉布", "Vải Lấy Ngọc"),
    ("长白丹", "Đơn Trường Bạch"), ("长白粉", "Bột Trường Bạch"),
    ("长白紫丹", "Đơn Tím Trường Bạch"), ("长白山参", "Sâm Trường Bạch"),
    ("亿银票", "Tỷ Vé Bạc"), ("无天奇书", "Vô Thiên Kỳ Thư"),
    ("水晶符", "Bùa Thủy Tinh"), ("首饰", "Trang Sức"),
    ("取玉符", "Bùa Lấy Ngọc"), ("防具", "Phòng Cụ"), ("武器", "Vũ Khí"),
    ("换名符", "Bùa Đổi Tên"), ("变身符", "Bùa Biến Hình"),
    ("成品", "Thành Phẩm"), ("属性提升符", "Bùa Tăng Thuộc Tính"),
    ("行囊", "Bao Đồ"), ("续时牌", "Thẻ Gia Hạn"),
    ("宝藏钥匙", "Chìa Khoá Báu"), ("凝神珠", "Ngưng Thần Châu"),
    ("魔灭首饰", "Mạt Ma Trang Sức"), ("件", "Món"),
    ("真龙宝器", "Chân Long Bảo Khí"), ("真龙宝具", "Chân Long Bảo Cụ"),
    ("大幸运解药套餐", "Combo Giải Dược May Mắn"),
    ("vip会员", "VIP Hội Viên"), ("幸运符", "Bùa May Mắn"),
    ("灵宠进化符", "Bùa Tiến Hoá Thú Cưng"), ("灵宠青玉符", "Bùa Thanh Ngọc Thú"),
    ("灵宠取玉石", "Ngọc Lấy Ngọc Thú"),
    ("东陵忘却草", "Cỏ Vong Đông Lăng"), ("东陵孟婆茶", "Trà Mạnh Bà Đông Lăng"),
    ("情侣对戒", "Nhẫn Đôi Tình Nhân"),
    ("生日快乐全服狮子吼", "Sư Tử Hống Chúc Mừng Sinh Nhật"),
    ("无双九转丹", "Vô Song Cửu Chuyển Đơn"),
    ("无双千年雪参", "Tuyết Sầm Thiên Niên Vô Song"),
    ("生死符", "Bùa Sinh Tử"), ("方天灵盾", "Linh Thuận Phương Thiên"),
    ("大战神丹", "Đại Chiến Thần Đơn"),
    ("逆天战狂丹", "Nghịch Thiên Chiến Cuồng Đơn"),
    ("龙鳞护体丹", "Long Lân Hộ Thể Đơn"),
    ("福寿金猪丸", "Hoàng Kim Trư Hoàn"),
    ("护心丹", "Hộ Tâm Đơn"), ("活息散", "Tán Hoạt Tức"),
    ("妖花青草", "Yêu Hoa Thanh Thảo"), ("糖果", "Kẹo"), ("甜", "Ngọt"), ("蜜", "Mật"),
    ("五行披风属性符", "Bùa Ngũ Hành Choàng"),
    ("混元升天符", "Hỗn Nguyên Thăng Thiên Phù"),
    ("修炼入场券", "Vé Tu Luyện"), ("遗忘入场券", "Vé Quên Lãng"),
    ("美容美发造型礼盒", "Hộp Làm Đẹp Tóc"),
    ("天威斗神丹", "Thiên Uy Đấu Thần Đơn"),
    ("清除负武勋", "Xoá Võ Huân Âm"),
    ("皮皮岛入场券", "Vé Đảo Píp-pi"),
    ("子夏神丹", "Tử Hạ Thần Đơn"),
    ("封印口袋", "Túi Phong Ấn"),
    ("萌犬表情包", "Bộ Icon Chó Dễ Thương"),
    ("猰貐", "Ya Vũ"), ("肖铁钧", "Tiêu Thiết Quân"),
    ("通行手环", "Vòng Thông Hành"),
    ("背包银两扩充", "Mở Rộng Balo Bạc"),
    ("升天", "Thăng Thiên"),
    ("炼金术师之魂", "Luyện Kim Thuật Sư Hồn"),
    # Bổ sung cho 85 dòng còn sót:
    ("鞍", "Yên"), ("灵兽", "Linh Thú"), ("披风", "Choàng"),
    ("天", "Ngày"), ("亿", "Tỷ"), ("转移符", "Chuyển Phù"),
    ("()", ""), ("（）", ""), ("[]", ""), ("【】", ""), ("[斗战]", " [Đấu Chiến]"),
    ("套装", "Bộ"), ("权", "Quyền"), ("（", "("), ("）", ")"),
    ("[武防]", " [Võ Phòng]"), ("[攻击]", " [Tấn Công]"),
    ("[生命]", " [Sinh Mệnh]"), ("[武功]", " [Võ Công]"),
    ("[防御]", " [Phòng Thủ]"), ("[灵兽经验]", " [EXP Linh Thú]"),
    ("[青龙]", " [Thanh Long]"), ("[白虎]", " [Bạch Hổ]"),
    ("[朱雀]", " [Chu Tước]"), ("[玄武]", " [Huyền Vũ]"),
    ("[黑风]", " [Hắc Phong]"),
    # Đợt 3: các từ rải rác
    ("魔灭", "Mạt Ma"), ("进化符", "Bùa Tiến Hoá"), ("青玉符", "Bùa Thanh Ngọc"),
    ("取玉石", "Ngọc Lấy Ngọc"), ("小时", " Giờ"), ("变身", "Biến Thân"),
    ("寒冰长袍", "Trường Bào Băng Hàn"), ("颂武掌门袍", "Trường Bào Chưởng Môn Tụng Vũ"),
    ("金锁夜行装", "Bộ Hành Đêm Kim Toả"), ("火龙袍", "Trường Bào Hỏa Long"),
    ("鹤山圣衣", "Thánh Y Hạc Sơn"), ("九天惟尊战袍", "Chiến Bào Cửu Thiên Duy Tôn"),
    ("七彩紫云袍", "Trường Bào Tử Vân Thất Thái"), ("七色青云袍", "Trường Bào Thanh Vân Thất Sắc"),
    ("炼狱天龙铠", "Giáp Long Thiên Luyện Ngục"), ("迷雾黑风战袍", "Chiến Bào Hắc Phong Vụ"),
    ("炙炎朱雀黑风袍", "Chiến Bào Chu Tước Chży Viêm"),
    ("天魔白虎黑风袍", "Chiến Bào Bạch Hổ Thiên Ma"),
    ("冷月青龙黑风袍", "Chiến Bào Thanh Long Lãnh Nguyệt"),
    ("崩雷玄武黑风袍", "Chiến Bào Huyền Vũ Băng Lôi"),
    ("热血圣诞服", "Bộ Giáng Sinh Nhiệt Huyết"), ("福星高照袍", "Trường Bào Phúc Tinh Cao Chiếu"),
    ("云天青龙铠", "Giáp Thanh Long Vân Thiên"), ("武圣上将袍", "Trường Bào Vũ Thánh Thượng Tướng"),
    ("玉风麒麟袍", "Trường Bào Kỳ Lân Ngọc Phong"),
    ("龙驹风雷铠", "Giáp Phong Lôi Long Câu"), ("海蓝星雨装", "Bộ Tinh Vũ Hải Lam"),
    ("虎啸战衣", "Chiến Y Hổ Tiếu"),
    ("紫金玉女袍", "Trường Bào Ngọc Nữ Tử Kim"), ("伏魔花灵衣", "Y Hoa Linh Phục Ma"),
    ("南林兽皮装", "Bộ Da Thú Nam Lâm"), ("玉蝶荷花裙", "V CompLoa Hoa Hồ Ngọc Điệp"),
    ("冰晶雪舞裙", "Vây Tuyết Vũ Băng Tinh"), ("火舞天使", "Thiên Sứ Hỏa Vũ"),
    ("幻彩时节", "Thì Tiết Hoàn Sắc"), ("夏日宝贝", "Bảo Bối Hạ Nhật"),
    ("青涩回忆", "Hồi Ức Thanh Sắc"), ("凤天蝶舞裙", "Váy Điệp Vũ Phượng Thiên"),
    ("凤罗长今袍", "Trường Bào Trương Kim Phượng La"),
    ("宝贝圣诞装", "Bộ Giáng Sinh Bảo Bối"), ("吉祥如意裙", "Váy Cát Tường Như Ý"),
    ("霓裳花羽裙", "Váy Hoa Vũ Nghê Thường"),
    ("紫语灵妖裙", "Váy Linh Yêu Tử Ngữ"),
    ("幻彩流铃裙", "Váy Lưu Linh Hoàn Sắc"),
    ("橙彩馨语装", "Bộ Hinh Ngữ Thành Sắc"),
    ("圣诞欢乐舞", "Vũ Giáng Sinh Vui Vẻ"),
    ("凝彩水月袍", "Trường Bào Thuỷ Nguyệt Nhung Sắc"),
    ("凤羽乾坤裙", "Váy Càn Khôn Phượng Vũ"),
    ("小荷春雪裙", "Váy Xuân Tuyết Tiểu Hà"),
    # Đợt 4: 12 dòng còn sót
    ("全服狮子吼", "Sư Tử Hống Toàn Phục"), ("九天惟尊战袍", "Trường Bào Cửu Thiên Duy Tôn"),
    ("炼狱天龙铠", "Giáp Long Thiên Luyện Ngục"), ("炙炎朱雀", "Chu Tước Chự Viêm"),
    ("天魔白虎", "Bạch Hổ Thiên Ma"), ("冷月青龙", "Thanh Long Lãnh Nguyệt"),
    ("崩雷玄武", "Huyền Vũ Băng Lôi"), ("云天青龙", "Thanh Long Vân Thiên"),
    ("紫金玉女", "Ngọc Nữ Tử Kim"), ("星雨装", "Bộ Tinh Vũ"),
    ("炼狱", "Luyện Ngục"), ("惟尊", "Duy Tôn"), ("云天", "Vân Thiên"),
    ("炙炎", "Chự Viêm"), ("冷月", "Lãnh Nguyệt"), ("崩雷", "Băng Lôi"),
    ("天魔", "Thiên Ma"), ("九天", "Cửu Thiên"), ("兽皮", "Da Thú"),
    ("黑风", "Hắc Phong"), ("铠", "Giáp"), ("袍", "Trường Bào"),
    ("衣", "Y"), ("装", "Bộ"), ("裙", "Váy"), ("服", "Bộ"),
    ("炼", "Luyện"), ("狱", "Ngục"), ("紫金", "Tử Kim"),
]


def translate(name):
    out = name
    # Sắp xếp token dài trước để tránh "九天" bị match thành "九" + còn "天"
    for zh, vi in sorted(TOKENS, key=lambda t: -len(t[0])):
        out = out.replace(zh, vi)
    left = [c for c in out if "\u4e00" <= c <= "\u9fff" or c in "（）《》『』「」"]
    return out, "".join(left)


def main():
    data = json.load(open("GS/webshop_names_raw.json", encoding="utf-8-sig"))
    values = []
    untranslated = []
    for x in data:
        sid = x["id"]
        name = x["name"].strip()
        vi, left = translate(name)
        if left:
            untranslated.append((sid, name, vi, left))
        safe_vi = vi.replace("'", "''")
        safe_orig = name.replace("'", "''")
        values.append(
            "  ('BBG', 'RXJH_WEB_SHOP_ITEM', '%d', 'FLD_ITEM_NAME', N'%s', N'%s')"
            % (sid, safe_orig, safe_vi)
        )

    with open("GS/webshop_translate.sql", "w", encoding="utf-8") as f:
        f.write("-- Dịch tên item web shop (C01/C06) — bảng PublicDb.dbo.GAME_TEXT_VI\n")
        f.write("-- Chạy 1 lần; GS tự reload qua GameTextLocalization.Load()\n\n")
        f.write("IF OBJECT_ID(N'PublicDb.dbo.GAME_TEXT_VI', N'U') IS NULL\nBEGIN\n")
        f.write("    CREATE TABLE PublicDb.dbo.GAME_TEXT_VI (\n")
        f.write("        LocalizationId int IDENTITY(1,1) PRIMARY KEY,\n")
        f.write("        SourceDatabase varchar(32) NOT NULL,\n")
        f.write("        SourceTable varchar(128) NOT NULL,\n")
        f.write("        SourceKey varchar(128) NOT NULL,\n")
        f.write("        SourceField varchar(128) NOT NULL,\n")
        f.write("        OriginalText nvarchar(max) NOT NULL,\n")
        f.write("        VietnameseText nvarchar(max) NOT NULL,\n")
        f.write("        IsApproved bit NOT NULL DEFAULT (0),\n")
        f.write("        UpdatedAt datetime NOT NULL DEFAULT (GETDATE())\n")
        f.write("    );\nEND\nGO\n\n")
        f.write("MERGE PublicDb.dbo.GAME_TEXT_VI AS t\nUSING (VALUES\n")
        f.write(",\n".join(values))
        f.write("\n) AS s (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText)\n")
        f.write("ON t.SourceDatabase = s.SourceDatabase AND t.SourceTable = s.SourceTable\n")
        f.write("   AND t.SourceKey = s.SourceKey AND t.SourceField = s.SourceField\n")
        f.write("WHEN MATCHED THEN UPDATE SET OriginalText = s.OriginalText, VietnameseText = s.VietnameseText, UpdatedAt = GETDATE()\n")
        f.write("WHEN NOT MATCHED THEN INSERT (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText, IsApproved)\n")
        f.write("VALUES (s.SourceDatabase, s.SourceTable, s.SourceKey, s.SourceField, s.OriginalText, s.VietnameseText, 1);\n")

    print("SQL generated:", len(values), "rows -> GS/webshop_translate.sql")
    print("Untranslated (con chu Trung):", len(untranslated))
    for sid, orig, vi, left in untranslated[:15]:
        print("  %d: %s -> %s [%s]" % (sid, orig, vi, left))


if __name__ == "__main__":
    main()
