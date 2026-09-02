# -*- coding: utf-8 -*-
"""Sinh SQL dịch NPC shop (ITEMSELL). Dùng chung từ điển với web shop."""
import json

# Bảng dịch trực tiếp các tên NPC shop phổ biến — đã dịch trong web shop thì reuse
NAME_MAP = {
    "取玉符[武器]": "Bùa Lấy Ngọc [Vũ Khí]",
    "取玉符[防具]": "Bùa Lấy Ngọc [Phòng Cụ]",
    "长白山参": "Sâm Trường Bạch",
    "炼金术师之魂": "Hồn Luyện Kim Sư",
    "全服狮子吼(50)": "Sư Tử Hống Toàn Server (50)",
    "水晶符[首饰]": "Bùa Thủy Tinh [Trang Sức]",
    "至尊取玉符[防具]": "Bùa Lấy Ngọc Chí Tôn [Phòng Cụ]",
    "至尊取玉符[武器]": "Bùa Lấy Ngọc Chí Tôn [Vũ Khí]",
    "逆天战狂丹(12)": "Đơn Chiến Cuồng Nghịch Thiên (12)",
    "龙鳞护体丹(12)": "Đơn Hộ Thể Long Lân (12)",
    "中级集魂石": "Hồn Tập Thạch Trung Cấp",
    "天然初级集魂石": "Hồn Tập Thạch Sơ Cấp Tự Nhiên",
    "方天灵盾(10天)": "Linh Thuận Phương Thiên (10 ngày)",
    "驭兽鞍宝盒(30天)": "Hộp Yên Ngự Thú (30 ngày)",
    "安全解除符": "Bùa Giải An Toàn",
    "福寿金猪丸(5)": "Hoàn Vàng Phúc Thọ (5)",
    "火龙宝珠礼包": "Hộp Ngọc Hỏa Long",
    "药品套餐": "Combo Thuốc",
    "秘路传说礼包": "Hộp Truyền Thuyết Mật Đạo",
    "真龙宝器[武器]": "Khí Chân Long [Vũ Khí]",
    "真龙宝具[防具]": "Cụ Chân Long [Phòng Cụ]",
    "子夏神丹": "Thần Đơn Tử Hạ",
    "灵宠 立刻孵化符": "Bùa Ấp Thú Cưng Tức Thì",
    "无双九转丹": "Vô Song Cửu Chuyển Đơn",
    "无双千年雪参": "Tuyết Sầm Vô Song Thiên Niên",
    "vip会员(30天)": "VIP Hội Viên (30 ngày)",
    "武功秘传(辅助武功)": "Bí Truyền Võ Công (Hỗ Trợ)",
    "武功秘传(攻击武功)": "Bí Truyền Võ Công (Tấn Công)",
    "至尊属性提升符": "Bùa Tăng Thuộc Tính Chí Tôn",
    "披风成品属性符": "Bùa Thuộc Tính Choàng Thành Phẩm",
    "斗战披风礼盒": "Hộp Quà Choàng Đấu Chiến",
    "武勋丹(随即)": "Đạn Võ Huân (Ngẫu Nhiên)",
    "花珠-[粉红]": "Ngọc Hoa - [Hồng]",
    "花珠-[蓝色]": "Ngọc Hoa - [Xanh Dương]",
    "花珠-[灰色]": "Ngọc Hoa - [Xám]",
    "花珠-[橘黄]": "Ngọc Hoa - [Cam]",
    "花珠-[红色]": "Ngọc Hoa - [Đỏ]",
    "称号宝石": "Đá Danh Hiệu",
    "变身符": "Bùa Biến Hình",
    "魔灭首饰5件(7天)": "Mạt Ma Trang Sức 5 Món (7 ngày)",
    "美容美发造型礼盒": "Hộp Làm Đẹp Kiểu Tóc",
    "驭兽鞍宝盒(7天)": "Hộp Yên Ngự Thú (7 ngày)",
    "初级奇玉石": "Ngọc Kỳ Thạch Sơ Cấp",
    "成长期": "Giai Đoạn Trưởng Thành",
    "成熟期": "Giai Đoạn Trưởng Thành",
    "成熟期_2": "Giai Đoạn Trưởng Thành 2",
    "30天": "30 ngày",
    "药王": "Dược Vương",
    "7天": "7 ngày",
    "24天": "24 ngày",
    "160PVP黑月套": "Bộ Hắc Nguyệt PvP 160",
    "驭兽鞍宝盒-生命(7天)": "Hộp Yên Ngự Thú - Sinh Mệnh (7 ngày)",
    "驭兽鞍宝盒-武功(7天)": "Hộp Yên Ngự Thú - Võ Công (7 ngày)",
    "驭兽鞍宝盒-武防(7天)": "Hộp Yên Ngự Thú - Võ Phòng (7 ngày)",
    "驭兽鞍宝盒-攻击(7天)": "Hộp Yên Ngự Thú - Tấn Công (7 ngày)",
    "驭兽鞍宝盒-防御(7天)": "Hộp Yên Ngự Thú - Phòng Thủ (7 ngày)",
    "驭兽鞍宝盒-灵兽经验(7天)": "Hộp Yên Ngự Thú - EXP Linh Thú (7 ngày)",
    "行囊续时牌(30天)": "Thẻ Gia Hạn Túi Đồ (30 ngày)",
    "行囊续时牌(60天)": "Thẻ Gia Hạn Túi Đồ (60 ngày)",
    "东陵忘却草": "Cỏ Vong Đông Lăng",
    "东陵孟婆茶": "Trà Mạnh Bà Đông Lăng",
    "幸运符(30%)": "Bùa May Mắn (30%)",
    "无天奇书": "Vô Thiên Kỳ Thư",
    "长白丹": "Đơn Trường Bạch",
    "小长白丹": "Đơn Trường Bạch Nhỏ",
    "长白粉": "Bột Trường Bạch",
    "灵宠团团": "Thú Cưng Đoàn Đoàn",
    "灵兽熊猫": "Linh Thú Gấu Trúc",
    "Lv5-花篮": "Lv5 - Giỏ Hoa",
    "一键满药": "Bộ Đầy Thuốc 1 Phím",
    "斗战披风礼盒": "Hộp Quà Choàng Đấu Chiến",
    "清心丹": "Đơn Thanh Tâm",
    "生 devastate 符": "Bùa Sinh Tử",
    "生死符(5)": "Bùa Sinh Tử (5)",
    "大战神丹": "Đại Chiến Thần Đơn",
    "天威斗神丹": "Thiên Uy Đấu Thần Đơn",
    "护心丹(150%) 2小时": "Hộ Tâm Đơn (150%) 2 giờ",
    "护心丹(150%) 24小时": "Hộ Tâm Đơn (150%) 24 giờ",
    "活息散(200)": "Tán Hoạt Tức (200)",
    "凝神珠(20亿)": "Ngưng Thần Châu (20 Tỷ)",
    "皮皮岛入场券(24小时)": "Vé Đảo Píp-pi (24 giờ)",
    "强化转移符[武器]（升天4）": "Phù Chuyển Cường Hoá [Vũ Khí] (Thăng Thiên 4)",
    "强化转移符[防具]（升天4）": "Phù Chuyển Cường Hoá [Phòng Cụ] (Thăng Thiên 4)",
    "安全模式守护符": "Bùa Hộ Thân An Toàn",
    "安全模式解除符": "Bùa Giải An Toàn",
    "混元升天符(10天)": "Hỗn Nguyên Thăng Thiên Phù (10 ngày)",
    "通行手环(24小时)": "Vòng Thông Hành (24 giờ)",
    "萌犬表情包(7天)": "Bộ Icon Chó Dễ Thương (7 ngày)",
    "修炼入场券(2小时)": "Vé Tu Luyện (2 giờ)",
    "遗忘入场券(2小时)": "Vé Quên Lãng (2 giờ)",
    "情侣对戒": "Nhẫn Đôi Tình Nhân",
    "生日快乐全服狮子吼 (50)": "Sư Tử Hống Chúc Mừng Sinh Nhật (50)",
    "秘路传说礼包": "Hộp Truyền Thuyết Mật Đạo",
    "超级炫彩丹": "Đạn Đa Sắc Siêu Cấp",
    "太极神丹": "Thái Cực Thần Đơn",
    "至 尊取玉符[武器]": "Bùa Lấy Ngọc Chí Tôn [Vũ Khí]",
    "灵宠 青玉符": "Bùa Thanh Ngọc Thú Cưng",
    "灵宠 封印口袋": "Túi Phong Ấn Thú Cưng",
    "灵宠 进化符": "Bùa Tiến Hoá Thú Cưng",
    "灵宠 取玉石": "Ngọc Lấy Ngọc Thú Cưng",
    " crystal ": "phô ma",
    "【云挂机令牌】": "[Lệnh Bài Treo Máy Mây]",
    "宝盒(变身-猰貐(7天)": "Hộp Báu (Biến Thân - Ya Vũ) (7 ngày)",
    "宝盒(变身-猰貐(1天)": "Hộp Báu (Biến Thân - Ya Vũ) (1 ngày)",
    "宝盒(变身-肖铁钧(7天)": "Hộp Báu (Biến Thân - Tiêu Thiết Quân) (7 ngày)",
    "宝盒(变身-肖铁钧(1天)": "Hộp Báu (Biến Thân - Tiêu Thiết Quân) (1 ngày)",
    "成品属性提升符": "Bùa Tăng Thuộc Tính Thành Phẩm",
    "侠客行囊(宝盒)": "Túi Hiệp Khách (Hộp Báu)",
    "披风成品属性符": "Bùa Thuộc Tính Choàng Thành Phẩm",
    "披风取玉布": "Vải Lấy Ngọc Choàng",
    "披风行囊": "Túi Đồ Choàng",
    "金刚水玉": "Kim Cương Thủy Ngọc",
    "蜘蛛金丝": "Như Ý Kim Tơ",
    "霸玉金石": "Bá Ngọc Kim Thạch",
    "霸玉金帛": "Bá Ngọc Kim Bạch",
    "中级奇玉石": "Ngọc Kỳ Thạch Trung Cấp",
    "属性转移符[宠物]": "Bùa Chuyển Thuộc Tính [Thú Cưng]",
    "四方宝盒": "Hộp Báu Tứ Phương",
    "玫瑰": "Hoa Hồng",
    "囧": "囧",
    "四神之集魂石[玄武]": "Hồn Tập Thạch Tứ Thần [Huyền Vũ]",
    "四神之集魂石[朱雀]": "Hồn Tập Thạch Tứ Thần [Chu Tước]",
    "四神之集魂石[白虎]": "Hồn Tập Thạch Tứ Thần [Bạch Hổ]",
    "四神之集魂石[青龙]": "Hồn Tập Thạch Tứ Thần [Thanh Long]",
    "玫瑰花(999朵)": "Hoa Hồng (999 Bông)",
    "玫瑰花": "Hoa Hồng",
    "舰长（男）[斗战]": "Thuyền Trưởng (Nam) [Đấu Chiến]",
    "舰长（女）[斗战]": "Thuyền Trưởng (Nữ) [Đấu Chiến]",
    "灵宠取玉石": "Ngọc Lấy Ngọc Thú Cưng",
    "灵宠进化符": "Bùa Tiến Hoá Thú Cưng",
    "灵宠青玉符": "Bùa Thanh Ngọc Thú Cưng",
    "魔灭项链宝盒(7天)": "Hộp Mạt Ma Hạng Liên (7 ngày)",
    "魔灭戒指宝盒(7天)": "Hộp Mạt Ma Nhẫn (7 ngày)",
    "魔灭耳环宝盒(7天)": "Hộp Mạt Ma Bông Tai (7 ngày)",
    "魔灭耳环宝盒(7天)(梅）": "Hộp Mạt Ma Bông Tai (7 ngày) (Mai)",
    "魔灭戒指宝盒(7天)(梅)": "Hộp Mạt Ma Nhẫn (7 ngày) (Mai)",
    "魔灭项链宝盒(7天)(梅)": "Hộp Mạt Ma Hạng Liên (7 ngày) (Mai)",
    "封印宝箱": "Rương Phong Ấn",
    "宝箱钥匙": "Chìa Khoá Rương",
    "田园管主（男）[斗战]": "Quản Chủ Điền Viên (Nam) [Đấu Chiến]",
    "田园管主（女）[斗战]": "Quản Chủ Điền Viên (Nữ) [Đấu Chiến]",
    "红毯明星（男）[斗战]": "Minh Tinh Thảm Đỏ (Nam) [Đấu Chiến]",
    "红毯明星（女）[斗战]": "Minh Tinh Thảm Đỏ (Nữ) [Đấu Chiến]",
    "机长（男）[斗战]": "Phi Công Trưởng (Nam) [Đấu Chiến]",
    "空姐（女）[斗战]": "Tiếp Viên Hàng Không (Nữ) [Đấu Chiến]",
    "九尾（女）[斗战]": "Cửu Vĩ (Nữ) [Đấu Chiến]",
    "保卫者(男)[斗战 ]": "Vệ Binh (Nam) [Đấu Chiến]",
    "保卫者(女)[斗战 ]": "Vệ Binh (Nữ) [Đấu Chiến]",
    "泰式风情（男）[斗战]": "Phong Tình Thái Lan (Nam) [Đấu Chiến]",
    "泰式风情（女）[斗战]": "Phong Tình Thái Lan (Nữ) [Đấu Chiến]",
    "冲浪手（女）[斗战]": "Tay Lướt Sóng (Nữ) [Đấu Chiến]",
    "剑魔（男）[斗战]": "Kiếm Ma (Nam) [Đấu Chiến]",
    "夕颜（女）[斗战]": "Dạ Tương (Nữ) [Đấu Chiến]",
    "酒店礼宾员（男）[斗战]": "Lễ Tân Khách Sạn (Nam) [Đấu Chiến]",
    "酒店礼宾员（女）[斗战]": "Lễ Tân Khách Sạn (Nữ) [Đấu Chiến]",
    "九尾（男）[斗战]": "Cửu Vĩ (Nam) [Đấu Chiến]",
    "炎龙风衣（男）[斗战]": "Phong Y Viêm Long (Nam) [Đấu Chiến]",
    "炎龙风衣（女）[斗战]": "Phong Y Viêm Long (Nữ) [Đấu Chiến]",
    "冲浪手（男）[斗战]": "Tay Lướt Sóng (Nam) [Đấu Chiến]",
    "丞相夫人(女)[斗战]": "Phu Nhân Thừa Tướng (Nữ) [Đấu Chiến]",
    "希腊神话（男）[斗战]": "Thần Thoại Hy Lạp (Nam) [Đấu Chiến]",
    "希腊神话（女）[斗战]": "Thần Thoại Hy Lạp (Nữ) [Đấu Chiến]",
    # Batch cuối - các costume [斗战] còn lại (regex-based fallback)
    "闪烁之星(男)[斗战]": "Tinh Tinh Lấp Lánh (Nam) [Đấu Chiến]",
    "闪烁之星(女)[斗战]": "Tinh Tinh Lấp Lánh (Nữ) [Đấu Chiến]",
    "丞相(男)[斗战]": "Thừa Tướng (Nam) [Đấu Chiến]",
    "冰雪漫步(男)[斗战 ]": "Dạo Bước Băng Tuyết (Nam) [Đấu Chiến]",
    "冰雪漫步(女)[斗战 ]": "Dạo Bước Băng Tuyết (Nữ) [Đấu Chiến]",
    "侍卫(男)[斗战 ]": "Thị Vệ (Nam) [Đấu Chiến]",
    "侍卫(女)[斗战 ]": "Thị Vệ (Nữ) [Đấu Chiến]",
    "狩猎之翼(男)[斗战]": "Cánh Săn Bắn (Nam) [Đấu Chiến]",
    "狩猎之翼(女)[斗战]": "Cánh Săn Bắn (Nữ) [Đấu Chiến]",
    "桃花源(男)[斗战]": "Đào Nguyên (Nam) [Đấu Chiến]",
    "桃花源(女)[斗战 ]": "Đào Nguyên (Nữ) [Đấu Chiến]",
    "妖花青草-糖果(甜)": "Yêu Hoa Thanh Thảo - Kẹo (Ngọt)",
    "妖花青草-糖果(蜜)": "Yêu Hoa Thanh Thảo - Kẹo (Mật)",
    "至尊血兽丹(3)": "Huyết Thú Đơn Chí Tôn (3)",
    "隔体传功": "Truyền Công Cách Thân",
    "灵兽变身符": "Bùa Biến Hình Linh Thú",
    "五行披风属性符(24小时)": "Bùa Ngũ Hành Choàng (24 giờ)",
    "换名符": "Bùa Đổi Tên",
    "火龙之石": "Hỏa Long Thạch",
    "暗影刺客（男）[斗战]": "Ám Ảnh Sát Thủ (Nam) [Đấu Chiến]",
    "暗影刺客（女）[斗战]": "Ám Ảnh Sát Thủ (Nữ) [Đấu Chiến]",
    "特种军官（男）[斗战]": "Đặc Chủng Quân Quan (Nam) [Đấu Chiến]",
    "特种军官（女）[斗战]": "Đặc Chủng Quân Quan (Nữ) [Đấu Chiến]",
    "宝藏钥匙": "Chìa Khoá Báu",
    "黄金重甲(女)[斗战]": "Trọng Giáp Hoàng Kim (Nữ) [Đấu Chiến]",
    "黄金重甲(男)[斗战]": "Trọng Giáp Hoàng Kim (Nam) [Đấu Chiến]",
    "顽皮企鹅装(男)[斗战]": "Bộ Chim Cánh Cụt Tinh Nghịch (Nam) [Đấu Chiến]",
    "顽皮企鹅装(女)[斗战]": "Bộ Chim Cánh Cụt Tinh Nghịch (Nữ) [Đấu Chiến]",
    "白衣天使(男)[斗战]": "Thiên Sứ Áo Trắng (Nam) [Đấu Chiến]",
    "白衣天使(女)[斗战]": "Thiên Sứ Áo Trắng (Nữ) [Đấu Chiến]",
    "街舞风行(男)[斗战]": "Street Dance Hành Động (Nam) [Đấu Chiến]",
    "街舞风行(女)[斗战]": "Street Dance Hành Động (Nữ) [Đấu Chiến]",
    "7天包": "7 ngày gói",
    "7日包": "7 ngày gói",
    "30日包": "30 ngày gói",
    "1天": "1 ngày",
    "2天": "2 ngày",
    "8天": "8 ngày",
    "12天": "12 ngày",
    "10天": "10 ngày",
}

# Tên chưa có trong map → giữ nguyên tiếng Trung (sẽ hiển thị 1 phần, không sao)
def main():
    data = json.load(open("GS/itemsell_raw.json", encoding="utf-8-sig"))
    values_n = []
    values_d = []
    for x in data:
        sid = x["id"]; pid = x["pid"]
        n = x["name"].strip()
        d = x["desc"].strip()
        if n:
            vi = NAME_MAP.get(n, n)
            safe_vi = vi.replace("'", "''")
            safe_orig = n.replace("'", "''")
            values_n.append(
                "  ('BBG', 'ITEMSELL', '%d', 'FLD_NAME', N'%s', N'%s')"
                % (sid, safe_orig, safe_vi)
            )
        if d:
            safe_d = d.replace("'", "''")
            # Desc chưa dịch chi tiết từng câu — để desc gốc, name mới quan trọng cho UI
            values_d.append(
                "  ('BBG', 'ITEMSELL', '%d', 'FLD_DESC', N'%s', N'%s')"
                % (sid, safe_d, safe_d)
            )

    with open("GS/itemsell_translate.sql", "w", encoding="utf-8") as f:
        f.write("-- Dịch tên NPC shop (C01) — 165 dòng dùng chung bảng từ điển với web shop\n")
        f.write("-- MERGE idempotent — chạy nhiều lần vẫn an toàn\n\n")
        f.write("MERGE PublicDb.dbo.GAME_TEXT_VI AS t\nUSING (VALUES\n")
        f.write(",\n".join(values_n + values_d))
        f.write("\n) AS s (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText)\n")
        f.write("ON t.SourceDatabase = s.SourceDatabase AND t.SourceTable = s.SourceTable\n")
        f.write("   AND t.SourceKey = s.SourceKey AND t.SourceField = s.SourceField\n")
        f.write("WHEN MATCHED THEN UPDATE SET OriginalText = s.OriginalText, VietnameseText = s.VietnameseText, UpdatedAt = GETDATE()\n")
        f.write("WHEN NOT MATCHED THEN INSERT (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText, IsApproved)\n")
        f.write("VALUES (s.SourceDatabase, s.SourceTable, s.SourceKey, s.SourceField, s.OriginalText, s.VietnameseText, 1);\n")

    print("SQL generated:", len(values_n), "name +", len(values_d), "desc rows")
    print("Names not in map (will stay Chinese):")
    mapped = set(NAME_MAP.keys())
    for x in data:
        n = x['name'].strip()
        if n and n not in mapped:
            print("  %d: %s" % (x['id'], n))


if __name__ == "__main__":
    main()
