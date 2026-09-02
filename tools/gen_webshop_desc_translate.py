# -*- coding: utf-8 -*-
"""Sinh SQL dịch mô tả (FLD_ITEM_DESC) — 106 câu unique, dịch tay từng câu."""
import json
import re

# Bảng dịch trực tiếp: key = câu gốc (sau khi strip), value = cân dịch sang Việt
SENTENCE_MAP = {
    "披风": "Choàng",
    "称号宝石": "Đá Danh Hiệu",
    "进入安全模式,有效时间八个小时。": "Vào Chế Độ An Toàn, hiệu lực 8 giờ.",
    "一键满药": "Bộ Đầy Thuốc 1 Phím",
    "地下密路宝珠套": "Bộ Ngọc Lộ Mật Đạo",
    "130PVP强化13一套": "Bộ Cường Hoá 13 PvP 130",
    "!送给自己鲜花": "Tặng hoa cho chính mình",
    "可以清除善恶值。": "Xoá điểm Thiện Ác.",
    "50亿银票": "Vé Bạc 5 Tỷ",
    "背包银两扩充1000亿": "Mở Rộng Balo Bạc 1000 Tỷ",
    "200点精力": "200 Điểm Tinh Lực",
    "转移带属性的灵兽到没属性的灵兽上面": "Chuyển thuộc tính từ Linh Thú có attr sang Linh Thú chưa có attr",
    "浓缩许多灵魂的神秘石头": "Hòn đá bí ẩn cô đọng nhiều linh hồn",
    "可以立刻孵化灵宠的道具，鼠标右击使用。 | [不可丢弃、摆摊或交易，无法出售给商店]":
        "Đạo cụ giúp ấp Thú Cưng tức thì, click chuột phải để dùng. [Không thể vứt/bày bán/giao dịch, không bán cho shop]",
    "清理反气功点数": "Xoá điểm Khí Công Ngược",
    "清除负武勋": "Xoá Võ Huân Âm",
    "传说中的PK神药，征战沙场的必备品！": "Thần dược PK truyền thuyết — vật bất ly thân khi chinh chiến!",
    "可以使人物变身可以攻击怪物": "Biến nhân vật thành hình thú có thể tấn công quái",
    "打开获得行囊（30）天": "Mở ra nhận Bao Đồ (30 ngày)",
    "进入修炼之地的门票(2小时)": "Vé vào Địa Tu Luyện (2 giờ)",
    "进入遗忘村庄的门票(2小时)": "Vé vào Làng Quên Lãng (2 giờ)",
    "进入皮皮岛门票(24小时)": "Vé vào Đảo Píp-pi (24 giờ)",
    "进入世外武林的门票(24小时)": "Vé vào Thế Giới Võ Lâm (24 giờ)",
    "可改变武器外形，并赋予武器攻击 | +100，防御+50，生命 +800，回避 | +10，武功攻击+10%，武功防御+10 | 0。效果持续6个小时 ????????????????":
        "Đổi hình dạng vũ khí, trao sát thương +100, phòng thủ +50, sinh lực +800, né tránh +10, sát thương võ công +10%, phòng thủ võ công +10%. Hiệu lực 6 giờ.",
    "可改变武器外形，并赋予武器攻击 | +50，防御+100，生命+500，内功+ | 500，武功攻击力+10%，经验值+40 | %，效果持续6个小时 ???????????????":
        "Đổi hình dạng vũ khí, trao sát thương +50, phòng thủ +100, sinh lực +500, nội công +500, sát thương võ công +10%, exp +40%. Hiệu lực 6 giờ.",
    "加工首饰时，把这个符文放进窗口的材料书的位置，用法类似幸运符。可保首饰不消失":
        "Khi gia công trang sức, đặt bùa này vào ô Nguyên Liệu trong cửa sổ, cách dùng giống Bùa May Mắn. Giữ trang sức không biến mất.",
    "右键点击使用(门派/组队/师徒/情 | 侣/夫妻等关系不能使用)":
        "Click chuột phải để dùng (không dùng với môn phái/nhóm/sư đồ/tình nhân/vợ chồng)",
    "可以改变灵兽外貌的特殊咒符，不能贩卖给NPC，再吃可以变 | 回来":
        "Bùa đặc biệt đổi ngoại hình Linh Thú, không bán NPC, dùng lại để trở về ban đầu.",
    "防具强化失败时，防具降低 1个强化等级，已合成的属性及属性石属性不受影响。强10以下防具无法使用此道具。[该物品无法丢弃/贩卖给NPC，可交易给其他玩家］":
        "Khi cường hoá trang bị thất bại, giảm 1 cấp, thuộc tính đã hợp thành và đá thuộc tính không đổi. Trang bị dưới +10 không dùng. [Không vứt/bán NPC, có thể giao dịch]",
    "防具强化失败时，防具降低１个强 | 化等级，已合成的属性及属性石属 | 性不受影响。点击鼠标右键点击使 | 用。强10以上防具无法使用":
        "Khi cường hoá trang bị thất bại, giảm 1 cấp, thuộc tính đã hợp thành và đá thuộc tính không đổi. Click chuột phải để dùng. Trang bị trên +10 không dùng.",
    "武器强化失败时，武器降低１个强化等级，已合成的属性及属性石属性不受影响。点击鼠标右键点击使用。":
        "Khi cường hoá vũ khí thất bại, giảm 1 cấp, thuộc tính đã hợp thành và đá thuộc tính không đổi. Click chuột phải để dùng.",
    "武器强化失败时，武器降低１个强 | 化等级，已合成的属性及属性石属 | 性不受影响。点击鼠标右键点击使 | 用。强10以上武器无法使用":
        "Khi cường hoá vũ khí thất bại, giảm 1 cấp, thuộc tính đã hợp thành và đá thuộc tính không đổi. Click chuột phải để dùng. Vũ khí trên +10 không dùng.",
    "武器升级所需要的基础材料。有一定几率失败并非100%。":
        "Nguyên liệu cơ bản để nâng cấp vũ khí. Có tỉ lệ thất bại, không phải 100%.",
    "防具升级所需要的基础材料。有一定几率失败并非100%，":
        "Nguyên liệu cơ bản để nâng cấp trang bị. Có tỉ lệ thất bại, không phải 100%.",
    "可将130级以上武器的强化合成等级转移到140级以上 | 武器上。 ?":
        "Chuyển cấp cường hoá hợp thành vũ khí 130+ sang vũ khí 140+ trở lên.",
    "可将130级以上防具的强化合成等级转移到140级以上 | 防具上。":
        "Chuyển cấp cường hoá hợp thành trang bị 130+ sang trang bị 140+ trở lên.",
    "附加进化2，右键使用，几率失败": "Thêm Tiến Hoá +2, click phải dùng, có tỉ lệ thất bại",
    "开出稀有珍贵披风 | 如果名称不对重启登陆器": "Mở ra áo choàng quý hiếm | Nếu tên sai hãy restart launcher",
    "可开灵宠龙，霸天虎，神龙，花篮，披风门甲":
        "Có thể mở Thú Cưng Long, Bá Thiên Hổ, Thần Long, giỏ hoa, giáp môn phái",
    "可以解除对方安全模式,并且被冰冻30秒后解除":
        "Có thể giải Chế Độ An Toàn của đối phương, và bị đóng băng 30 giây mới mở",
    "所有气功+3, 经验值获得+100%, 武器攻击力+7% | 武功威力+12%, 防具防御总和+12%体力+600, 内 | 功+400对怪攻击力+200, 对怪防御力+200效果 | [30日 销毁]":
        "Toàn bộ khí công+3, exp+100%, sát thương vũ khí+7%, võ công+12%, trang bị phòng thủ tổng+12%, sinh lực+600, nội công+400, sát thương quái+200, phòng thủ quái+200. [30 ngày hủy]",
    "所有气功+3, 经验值获得+40%, 武器攻击力+7% | 武功威力+12%, 防具防御总和+12%体力+600, 内 | 功+400效果. |  [30日 销毁]":
        "Toàn bộ khí công+3, exp+40%, sát thương vũ khí+7%, võ công+12%, trang bị phòng thủ tổng+12%, sinh lực+600, nội công+400. [30 ngày hủy]",
    "所有气功+3, 经验值获得+20%, 武器攻击力+5%武功威力+10%, 防具防御总和+10%体力+500, 内功+300效果. |  [30日 销毁]":
        "Toàn bộ khí công+3, exp+20%, sát thương vũ khí+5%, võ công+10%, trang bị phòng thủ tổng+10%, sinh lực+500, nội công+300. [30 ngày hủy]",
    "所有气功+3, 经验值获得+20%效果. |  [30日 销毁]":
        "Toàn bộ khí công+3, exp+20%. [30 ngày hủy]",
    "武器攻击力+5%, 武功威力+10%防具防御总和+10%, |  体力+500, 内功+300效果. |  [每月1日销毁].":
        "Sát thương vũ khí+5%, võ công+10%, trang bị phòng thủ tổng+10%, sinh lực+500, nội công+300. [Ngày 1 hằng tháng hủy]",
    "使用时可获得1W-20W点武勋(150W开启武圣)  | (500W开启大武圣输入命令!清理称号，在开启)":
        "Khi dùng nhận 1W-20W điểm Võ Huân (150W mở Vũ Thánh) (500W mở Đại Vũ Thánh — nhập lệnh !xoadanhhieudauthan trước khi mở)",
    "拥有独特效果的神奇石头。 | 通过中级集魂石可与武器、 | 衣服合成并获得相应效果。":
        "Hòn đá thần kỳ hiệu ứng độc đáo. Hợp thành với vũ khí/áo qua Hồn Tập Thạch Trung Cấp để nhận hiệu ứng.",
    "拥有独特效果的神奇石头。 | 通过中级集魂石可与武器、 | 衣服合成并获得相应效果。 | 是合成中级奇玉石的材料。":
        "Hòn đá thần kỳ hiệu ứng độc đáo. Hợp thành với vũ khí/áo qua Hồn Tập Thạch Trung Cấp để nhận hiệu ứng. Là nguyên liệu hợp thành Ngọc Kỳ Thạch Trung Cấp.",
    "萦绕着黑光的高级集魂石，能赋予武器和防具玄武之力。 | 鼠标右击即可使用":
        "Hồn Tập Thạch cao cấp ánh sáng đen, trao Sức Mạnh Huyền Vũ cho vũ khí/trang bị. Click chuột phải để dùng",
    "萦绕着黄光的高级集魂石，能赋予武器和防具朱雀之力。 | 鼠标右击即可使用。":
        "Hồn Tập Thạch cao cấp ánh sáng vàng, trao Sức Mạnh Chu Tước cho vũ khí/trang bị. Click chuột phải để dùng",
    "萦绕着绿光的高级集魂石，能赋予武器和防具青龙之力。 | 鼠标右击即可使用。":
        "Hồn Tập Thạch cao cấp ánh sáng xanh, trao Sức Mạnh Thanh Long cho vũ khí/trang bị. Click chuột phải để dùng",
    "萦绕着银光的高级集魂石，能赋予武器和防具白虎之力。 | 鼠标右击即可使用。":
        "Hồn Tập Thạch cao cấp ánh sáng bạc, trao Sức Mạnh Bạch Hổ cho vũ khí/trang bị. Click chuột phải để dùng",
    "蕴含着无比神奇能量的金石 | (武器进化属性转移的触媒)NPC周叔达":
        "Kim Thạch chứa năng lượng thần kỳ (xúc tác chuyển thuộc tính tiến hoá vũ khí) NPC Chu Thúc Đạt",
    "蕴含着无比神奇能量的金帛 | (防具进化属性转移的触媒)NPC银蛟龙":
        "Kim Bạch chứa năng lượng thần kỳ (xúc tác chuyển thuộc tính tiến hoá trang bị) NPC Ngân Giao Long",
    "上古传说中可以为武器或者防 | 具上注入灵魂之力的神奇石头 | 右键点击使用，一件武器或者 | 防具最多被注入五次灵魂之力 ?":
        "Truyền thuyết thượng cổ — hòn đá thần kỳ có thể 注入 linh hồn vào vũ khí/trang bị. Click chuột phải để dùng, 1 món tối đa 注入 5 lần linh hồn.",
    "使用后所有已学气 | 功心法下出现减号，点选需要降低等级的气功， | 可任意洗回并重新分配总共为５点的气功心法点 | 数（使用后必须一次洗去总共５点的任意气功）":
        "Sau khi dùng các tâm pháp khí công đã học xuất hiện dấu trừ, chọn khí công cần giảm cấp, tuỳ ý xoá lại và phân bổ lại 5 điểm tâm pháp (sau khi dùng phải xoá đủ 5 điểm khí công bất kỳ)",
    "绝世稀有的珍品，右键点击之后可 | 弹出洗点界面，可任意对一种气功 | 进行洗点，并且清除此种气功的所 | 有加点数":
        "Báu vật hiếm có, click chuột phải sẽ mở giao diện xoá điểm, tuỳ ý chọn 1 loại khí công để xoá điểm, xoá hết điểm đã cộng của loại khí công đó",
    "可使所有升天武功初始化的绝世奇书，右键点击 | 使用后所有升天武功将被初始化，初始化的升天 | 武功中原先消耗的历练和武功分数将被恢复；使 | 用条件: 升天1式以上，等级115以上":
        "Sách kỳ diệu hiếm có có thể khởi tạo lại toàn bộ võ công thăng thiên, click chuột phải để dùng. Tất cả võ công thăng thiên bị khởi tạo lại, luyện luyện và điểm võ công đã tốn sẽ được hoàn trả. Điều kiện: Thăng Thiên 1 thức trở lên, cấp 115+",
    "此道具可延长侠客行囊使用时间30天，行囊在使用期 | 间结束或正在使用中都能使用":
        "Đạo cụ này kéo dài thời gian sử dụng Túi Hiệp Khách 30 ngày, dùng được cả khi túi đang dùng hoặc đã hết hạn",
    "此道具可延长侠客行囊使用时间60天，行囊在使用期 | 间结束或正在使用中都能使用":
        "Đạo cụ này kéo dài thời gian sử dụng Túi Hiệp Khách 60 ngày, dùng được cả khi túi đang dùng hoặc đã hết hạn",
    "打开封印宝箱的必备之物": "Vật cần thiết để mở Rương Phong Ấn",
    "使用状态的凝神珠无法交易，激活道具后打怪可获 | 得原经验的80%,剩余的经验值储存至凝神珠内":
        "Ngưng Thần Châu đang kích hoạt không giao dịch được, kích hoạt đạo cụ rồi đánh quái nhận 80% exp gốc, phần exp còn lại lưu vào Ngưng Thần Châu",
    "右键点击可 | 魔灭首饰5件(7天)":
        "Click chuột phải để dùng | Mạt Ma Trang Sức 5 món (7 ngày)",
    "该物品使用后可以实现在骑乘 | 雪狼或霸天虎的过程中，使用 | 普通攻击和武功攻击的效果， | 此效果时间为30个自然日。":
        "Sau khi dùng có thể cưỡi Sơ Lang/Bá Thiên Hổ, dùng tấn công thường và võ công, hiệu lực 30 ngày tự nhiên.",
    "130级及以下成品装备（ | 合成4次）及其对应的合成石属性替 | 换，强化与否均可使用，绑定物品无法使用":
        "Trang bị thành phẩm cấp 130 trở xuống (hợp thành 4 lần) và đá thuộc tính tương ứng có thể thay thế, cường hoá hay không đều dùng được, vật khóa không dùng được",
    "130级及以上成品装备（ | 合成4次）及其对应的合成石属性替 | 换，强化与否均可使用，绑定物品无法使用":
        "Trang bị thành phẩm cấp 130 trở lên (hợp thành 4 lần) và đá thuộc tính tương ứng có thể thay thế, cường hoá hay không đều dùng được, vật khóa không dùng được",
    "骑乘灵兽时进行普通和武功攻 | 击，并可提升主人武功防御力 | 60。从打开后开始计算，效果 | 为7个自然日。 ??????????????":
        "Khi cưỡi Linh Thú đánh thường và võ công, tăng phòng thủ võ công cho chủ nhân 60. Tính từ lúc mở, hiệu lực 7 ngày tự nhiên.",
    "骑乘灵兽时进行普通和武功攻 | 击，并可提升主人攻击力40。 | 从打开后开始计算，效果为 7 | 个自然日。 ???????????????":
        "Khi cưỡi Linh Thú đánh thường và võ công, tăng sát thương cho chủ nhân 40. Tính từ lúc mở, hiệu lực 7 ngày tự nhiên.",
    "骑乘灵兽时进行普通和武 | 功攻击，并可增加灵兽经验值 | 20%。从打开后开始计算，效  | 果为7个自然日。 ??????????":
        "Khi cưỡi Linh Thú đánh thường và võ công, tăng exp Linh Thú 20%. Tính từ lúc mở, hiệu lực 7 ngày tự nhiên.",
    "骑乘灵兽时进行普通和武功攻 | 击，并可提升主人 300生命上 | 限。从打开后开始计算，效果 | 为7个自然日。 ????????????":
        "Khi cưỡi Linh Thú đánh thường và võ công, tăng sinh lực tối đa cho chủ nhân 300. Tính từ lúc mở, hiệu lực 7 ngày tự nhiên.",
    "骑乘灵兽时进行普通和武功攻 | 击，并可提升主人武功攻击力 | 8%。从打开后开始计算，效果 | 为7个自然日。 ????????????":
        "Khi cưỡi Linh Thú đánh thường và võ công, tăng sát thương võ công cho chủ nhân 8%. Tính từ lúc mở, hiệu lực 7 ngày tự nhiên.",
    "套餐内包含花兰清心丸3个，还赠 | 送您一个幸运符(25%)(赠品)，强 | 化之必备珍品":
        "Combo gồm 3 Hỏa Lam Thanh Tâm Hoàn, tặng kèm 1 Bùa May Mắn (25%) (quà), báu vật cần thiết cho cường hoá",
    "30天会员.经验增加20%，金钱增加20%，历练增加20%，合成几率增加10%，爆率增加10%。":
        "Hội viên 30 ngày. Exp+20%, tiền+20%, luyện luyện+20%, tỉ lệ hợp thành+10%, tỉ lệ rơi đồ+10%.",
    "超大的幸运符道具，升级物品成 | 功概率可增加30%。":
        "Bùa May Mắn siêu lớn, tăng tỉ lệ thành công khi nâng cấp vật phẩm thêm 30%.",
    "灵宠进化使用，使灵宠进化成功率增加2倍":
        "Dùng cho Thú Cưng Tiến Hoá, tăng gấp 2 tỉ lệ thành công",
    "进化时，可保存已强化过灵宠的强化阶段":
        "Khi tiến hoá, giữ lại cấp cường hoá của Thú Cưng đã cường hoá",
    "用于强化灵宠的神奇道具。强3以上失败后，灵宠 | 不降低强化等级":
        "Đạo cụ thần kỳ cường hoá Thú Cưng. Sau khi cường hoá +3 trở lên thất bại, Thú Cưng không giảm cấp cường hoá",
    "用于强化披风的神奇道具。强3以上失败后，披风不降低强化 | 等级，已合成的属性不受影响":
        "Đạo cụ thần kỳ cường hoá áo choàng. Sau khi cường hoá +3 trở lên thất bại, áo choàng không giảm cấp cường hoá, thuộc tính đã hợp thành không đổi",
    "学习过的一项异常状态武功遗忘掉，遗忘 | 后此武功的学习阶段归零并返还所耗费的 | 神力值。仅限东陵神女职业使用。":
        "Xoá 1 võ công trạng thái bất thường đã học, sau khi xoá cấp học võ công đó về 0 và hoàn lại thần lực đã tốn. Chỉ nghề Đông Lăng Thần Nữ dùng được.",
    "已学习的所有异常状态武功遗忘掉，学 | 习所有异常状态武功所耗费的神力值将 | 返回给角色。仅限东陵神女职业使用。":
        "Xoá toàn bộ võ công trạng thái bất thường đã học, thần lực đã tốn cho việc học sẽ được hoàn trả cho nhân vật. Chỉ nghề Đông Lăng Thần Nữ dùng được.",
    "可以证明双方恋人关系的戒指。 | 使用时可以移动到情侣的身边。":
        "Nhẫn chứng minh quan hệ tình nhân hai bên. Khi dùng có thể dịch chuyển đến bên cạnh người yêu.",
    "服务器内所有人都能看到你的发言，聊天栏输入 | /全服狮子吼 (空格)内容，聊天窗上方的彩色字 | 体显示,可使用50次":
        "Toàn bộ server đều thấy lời bạn nói, nhập vào khung chat /sưtửhống (dấu cách) nội dung, trên khung chat hiển thị chữ màu. Có thể dùng 50 lần.",
    "服务器内所有人都能看到你的发言;聊天栏输入/全服狮子吼(空格)内容;聊天窗上方的金黄色字体显示":
        "Toàn bộ server đều thấy lời bạn nói; nhập vào khung chat /sưtửhống(dấu cách)nội dung; trên khung chat hiển thị chữ màu vàng kim",
    "使用后死亡不会掉落经验值的符咒。生死符 | 效果在不死亡的情况下从使用的时间点开始 | 维持一年。死亡则状态消失":
        "Bùa không mất kinh nghiệm khi chết. Sinh Tử Phù — hiệu lực 1 năm từ lúc dùng nếu không chết. Nếu chết thì trạng thái biến mất.",
    "生命上限增加300，防御增加5%，气功效果+1":
        "Sinh lực tối đa +300, phòng thủ +5%, khí công +1 cấp",
    "1小时内/防御+10%/攻击+10%/武功攻击力+5%/武防+10%/30伤 | 害减免/生命上限+700/防具强化+1 武器强化+2":
        "Trong 1 giờ: phòng thủ+10%, sát thương+10%, sát thương võ công+5%, phòng thủ võ công+10%, giảm 30 sát thương, sinh lực tối đa+700, cường hoá trang bị+1, cường hoá vũ khí+2",
    "攻击力+20%，武功攻击力+15%，命中+20，回避 | +20，全部气功+2，每次2小时，可用12次":
        "Sát thương+20%, sát thương võ công+15%, chính xác+20, né tránh+20, toàn bộ khí công+2, mỗi lần 2 giờ, dùng 12 lần",
    "防御力+20%，武功防御力+10%，命中+20，回避 | +20，生命力上限增加500，经验+20%，每次2小 | 时，可用12次":
        "Phòng thủ+20%, phòng thủ võ công+10%, chính xác+20, né tránh+20, sinh lực tối đa+500, exp+20%, mỗi lần 2 giờ, dùng 12 lần",
    "使用后10个小时内攻击力+20%，防御力+20%，经 | 验+15%，生命+200，武功攻击+5%。组队每增加1 | 人，全部效果+1%，全部效果最高可累加7%":
        "Trong 10 giờ sau khi dùng: sát thương+20%, phòng thủ+20%, exp+15%, sinh lực+200, sát thương võ công+5%. Thêm 1 thành viên nhóm, tất cả hiệu ứng+1%, tối đa cộng dồn 7%",
    "使用后可获得物品掉率、历练、经验值、游戏币获 | 得量提升1倍的特效，效果持续4小时(在线时间)。 | 可使用5次[该物品无法丢弃/贩卖给NPC，可交易给 | 其他玩家`无组队效果。]":
        "Sau khi dùng nhận hiệu ứng tăng gấp đôi tỉ lệ rơi đồ/luyện luyện/exp/tiền trong 4 giờ (online). Dùng 5 lần [Không thể vứt/bán NPC, có thể giao dịch, không hiệu ứng nhóm]",
    "使用后获得经验值增加150%，效果持续2小时(在线时间)。可 | 与其他的经验道具及经验奖励效果叠加。":
        "Sau khi dùng exp+150%, hiệu lực 2 giờ (online). Có thể cộng dồn với đạo cụ kinh nghiệm/phần thưởng khác.",
    "使用后获得经验值增加150%，效果持续24小时(在线时间)。可 | 与其他的经验道具及经验奖励效果叠加。":
        "Sau khi dùng exp+150%, hiệu lực 24 giờ (online). Có thể cộng dồn với đạo cụ kinh nghiệm/phần thưởng khác.",
    "1小时内，经验+40%攻+10%防御+10%防具强化+1，武器强化+2， | 生命上限+700，获得双倍历炼":
        "Trong 1 giờ: exp+40%, sát thương+10%, phòng thủ+10%, cường hoá trang bị+1, cường hoá vũ khí+2, sinh lực tối đa+700, nhận đôi luyện luyện",
    "4小时内攻击+15%，防御+15%，生命值上限+300， | 内功+300，经验值+10%":
        "Trong 4 giờ: sát thương+15%, phòng thủ+15%, sinh lực tối đa+300, nội công+300, exp+10%",
    "攻击力增加15%、防御力增加15%、生命力增加1 | 000、经验值获得量增加40%、武功攻击力增加1 | 0%、武功防御增加10%、持续时间2小时。":
        "Sát thương+15%, phòng thủ+15%, sinh lực+1000, tăng lượng exp+40%, sát thương võ công+10%, phòng thủ võ công+10%, hiệu lực 2 giờ.",
    "获得天云岳整容和美发各一个": "Nhận 1 lượt Tu Sĩ và 1 lượt Làm Đẹp (Thiên Vân Nhạc)",
    "使用后可获得“斗神”称号，使用 | 该称号可获得对怪物攻击力+150、 | 防御力+200，且所有气功等级+2的 | 效果。该效果可持续30个自然日。 | ":
        "Sau khi dùng nhận danh hiệu \"Đấu Thần\", dùng danh hiệu sẽ nhận sát thương quái+150, phòng thủ+200, tất cả khí công+2 cấp. Hiệu lực 30 ngày tự nhiên.",
    "收藏披风的大侠们所必不可少的物 | 品，可同时携带多款喜爱的披风， | 随时随地彰显个人魅力，让人爱不 | 释手。[该物品无法丢弃/贩卖给NP | C，不可交易给其他玩家]":
        "Vật bất ly thân cho đại hiệp sưu tầm áo choàng, mang cùng lúc nhiều áo choàng yêu thích, khắp nơi thể hiện cá tính, yêu thích không rời. [Không thể vứt/bán NPC, không giao dịch]",
    "集聚各药丸之精髓，制作而成的丹 | 药。攻击力28%,攻击力80,防御力 | 30%,防御力80,生命力3000,武功攻 | 击力35%,武功伤害减少23%,经验值 | 210%,吸收魂率10%,(持续2小 | 时）":
        "Đơn dược cô đọng tinh hoa của các loại hoàn. Sát thương+28%, sát thương+80, phòng thủ+30%, phòng thủ+80, sinh lực+3000, sát thương võ công+35%, giảm 23% sát thương võ công nhận, exp+210%, tỉ lệ hút hồn+10%. (Hiệu lực 2 giờ)",
    "把灵宠变为封印状态，封印后的灵宠可交易。 | [不可丢弃、摆摊或交易，无法出售给商店]":
        "Đưa Thú Cưng vào trạng thái phong ấn, Thú Cưng phong ấn có thể giao dịch. [Không thể vứt/bày bán/giao dịch, không bán cho shop]",
    "开启后,可获得千奇百怪、 | 卖萌搞怪的狗狗表情(7天) | 狗年一路旺到底。":
        "Sau khi mở nhận biểu tượng cảm xúc chó vạn dạng dễ thương/lầy lội (7 ngày), Năm Chó đại cát đến cuối.",
    "传说食用此参可以在保留原有内力的情 | 况下洗掉武功并随意修习其他武功。使用后全 | 部气功点数清零，变为未分配状态。":
        "Tương truyền ăn củ sâm này có thể giữ nội công hiện có mà xoá võ công rồi tuỳ ý học võ công khác. Sau khi dùng toàn bộ điểm khí công về 0, chuyển sang chưa phân bổ.",
    "炼金术师之魂。梅柳真专用！": "Hồn Luyện Kim Sư. Mai Liễu Chân chuyên dụng!",
    # 4 dòng fuzzy-match fail vì khác dấu ngắt dòng; thêm trực tiếp
    "骑乘灵兽时进行普通和武功攻 | 击，并可提升主人防御力40。 | 从打开后开始计算，效果为 7 | 个自然日。 ?????????????":
        "Khi cưỡi Linh Thú đánh thường và võ công, tăng phòng thủ cho chủ nhân 40. Tính từ lúc mở, hiệu lực 7 ngày tự nhiên.",
    "属性:全部气 | 功+3，经验获取+40%，武器攻击力+7%，武功 | 攻击力+12%，防具防御总和+12%，生命600， | 内功+400。":
        "Thuộc tính: Toàn bộ khí công+3, exp+40%, sát thương vũ khí+7%, sát thương võ công+12%, trang bị phòng thủ tổng+12%, sinh lực 600, nội công+400.",
    "经验值获得量增加200%， | 效果持续10天。可与其他 | 的经验道具及经验奖励效 | 果叠加":
        "Tăng lượng exp nhận được 200%, hiệu lực 10 ngày. Có thể cộng dồn với đạo cụ kinh nghiệm/phần thưởng khác.",
    "进入皮皮岛的门票(24小时)": "Vé vào Đảo Píp-pi (24 giờ)",
}


def main():
    data = json.load(open("GS/webshop_desc_raw.json", encoding="utf-8-sig"))
    values = []
    untranslated = []
    for x in data:
        sid = x["id"]
        d = x["desc"].strip()
        if not d:
            continue
        # SENTENCE_MAP dùng '|' thay '^' vì markdown không render '^'
        # Normalize: bỏ mọi dấu '?' cuối câu (số lượng ? không cố định giữa các item)
        lookup = d.replace("^", " | ")
        lookup_nq = re.sub(r"\?+", "", lookup).strip()
        vi = None
        for key in (lookup, lookup_nq):
            if key in SENTENCE_MAP:
                vi = SENTENCE_MAP[key]
                break
        if vi is None:
            # fuzzy: so khớp bỏ dấu ? và khoảng trắng thừa
            lookup_norm = re.sub(r"[\?\s]+", "", lookup)
            for k, v in SENTENCE_MAP.items():
                if re.sub(r"[\?\s]+", "", k) == lookup_norm:
                    vi = v
                    break
        if vi is None:
            vi = d
        if vi == d:
            untranslated.append((sid, d[:60]))
        safe_vi = vi.replace("'", "''")
        safe_orig = d.replace("'", "''")
        values.append(
            "  ('BBG', 'RXJH_WEB_SHOP_ITEM', '%d', 'FLD_ITEM_DESC', N'%s', N'%s')"
            % (sid, safe_orig, safe_vi)
        )

    with open("GS/webshop_desc_translate.sql", "w", encoding="utf-8") as f:
        f.write("-- Dịch mô tả item web shop (C01/C06) — 106 câu unique dịch tay\n")
        f.write("-- MERGE idempotent — chạy nhiều lần vẫn an toàn\n\n")
        f.write("MERGE PublicDb.dbo.GAME_TEXT_VI AS t\nUSING (VALUES\n")
        f.write(",\n".join(values))
        f.write("\n) AS s (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText)\n")
        f.write("ON t.SourceDatabase = s.SourceDatabase AND t.SourceTable = s.SourceTable\n")
        f.write("   AND t.SourceKey = s.SourceKey AND t.SourceField = s.SourceField\n")
        f.write("WHEN MATCHED THEN UPDATE SET OriginalText = s.OriginalText, VietnameseText = s.VietnameseText, UpdatedAt = GETDATE()\n")
        f.write("WHEN NOT MATCHED THEN INSERT (SourceDatabase, SourceTable, SourceKey, SourceField, OriginalText, VietnameseText, IsApproved)\n")
        f.write("VALUES (s.SourceDatabase, s.SourceTable, s.SourceKey, s.SourceField, s.OriginalText, s.VietnameseText, 1);\n")

    print("SQL generated:", len(values), "rows -> GS/webshop_desc_translate.sql")
    print("Untranslated rows (giữ gốc):", len(untranslated))
    for sid, orig in untranslated:
        print("  %d: %s" % (sid, orig))


if __name__ == "__main__":
    main()
