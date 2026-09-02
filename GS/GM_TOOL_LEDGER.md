# GM TOOL LEDGER — Trạng thái dịch/rename/cải tiến công cụ GM
Project: V24 China (RxjhServer GS + LoginServer)
Cập nhật: 2026-08-31
Build verify cuối: Debug + Release GS + LS = 0 Error (31/8)
Git: repo riêng V24_China (5 commit: baseline + 4 batch log) — xem CODEBASE_MAP mục 6.

---

## MỤC ĐÍCH FILE NÀY
File này là "bộ nhớ làm việc" giữa các phiên. Phiên mới chỉ cần đọc file này là biết:
- Đã làm gì (không làm lại)
- Làm gì tiếp theo
- Những chỗ CẤM đụng (đã phát hiện trùng/risks)
- Bài học quy trình

**Bộ đôi tài liệu (BẮT BUỘC dùng cả 2):**
| File | Vai trò | Sửa được? |
|---|---|---|
| `GM_TOOL_LEDGER.md` (file này) | Trạng thái hiện tại + quy tắc + CẤM ĐỔI + việc tiếp theo | Có — cập nhật liên tục |
| `GM_TOOL_REPORT.md` | Nhật ký thi công từng batch: đã sửa gì, GIỮ gì và TẠI SAO, grep gì để xác minh | **Append-only** — không sửa/xoá mục cũ |

Cách tiếp tục: gõ "đọc GM_TOOL_LEDGER.md và tiếp tục việc tiếp theo" hoặc dán Prompt 2.

---

## QUY TẮC BẮT BUỘC (mọi batch — suy ra từ các phiên đã làm)
1. Chỉ dịch: `.Text`, `MessageBox.Show`, chuỗi log thuần (Form1.WriteLine), combobox items hiển thị.
2. CẤM dịch/đổi: SQL (INSERT/UPDATE/SELECT + tên bảng/cột TBL_XWWL_*, FLD_*), protocol client
   (VD: `用户换线通知|`), chuỗi so sánh logic/switch-case, tên hàm trùng property class ngoài.
3. Method đổi tên sang English: grep refs TOÀN project trước, đổi TẤT CẢ chỗ gọi,
   comment tiếng Việt mô tả nghiệp vụ ngay phía trên hàm.
4. Nếu không chắc chuỗi có dùng trong logic → GIỮ nguyên, ghi vào mục CẤM ĐỔI chờ audit tay.
5. Build verify Debug sau MỖI cụm sửa; Release trước khi kết thúc phiên.
6. Script PowerShell làm việc với chuỗi Unicode phải có UTF-8 BOM, ưu tiên anchor cụ thể,
   tránh regex lồng nhau (đã từng hỏng cú pháp).
7. BACKUP `.bak` file gốc TRƯỚC mọi batch replace hàng loạt (sau sự cố 职业参数调整 hỏng 20KB→674KB).
8. **REPORT BẮT BUỘC**: xong mỗi batch phải ghi 1 mục vào `GM_TOOL_REPORT.md` (nhật ký thời gian
   thực, append-only, không sửa mục cũ) theo template có trong file đó. Ledger = trạng thái hiện tại;
   Report = lịch sử chi tiết để AI/người sau truy vết được TẠI SAO đã quyết định như vậy.

---

## CẤM ĐỔI (đã phát hiện qua build lỗi/audit)
| Chuỗi/Tên | Lý do | File liên quan |
|---|---|---|
| `是否使用` | property của class `兑换码Class` — đổi làm vỡ build | FormCreateCdk.cs |
| `换线中` | property của `NetState` | 全体跨线.cs |
| `用户换线通知\|` | chuỗi protocol gửi LoginServer/client | 全体跨线.cs |
| `封IP表` | tên bảng SQL | UserList.cs |
| Mọi chuỗi `TBL_XWWL_*`, `FLD_*` trong SQL | tên cột/bảng DB | các form sửa DB |
| Tên hàm core server (系统提示, 增加物品带属性, 制造物品...) | API chính, gọi xuyên suốt | Players.cs... |
| Chuỗi thuộc tính đầu vào `TinhGiaTriThuocTinh` (攻击增加, 防御增加, 精九药品恢复量... trong comboboxSX1-4 RWSXB) | hàm so sánh theo txt.Length + ký tự TQ — dịch là vỡ logic tính bit | RWSXB.cs |
| Chuỗi `奥里给XX` | debug trace marker — giữ nguyên để trace | RWSXB.cs |
| `动态称号`, `新人路费`, `新人礼包` | cbbCdkeyName.Text ghép trực tiếp vào SQL (`AND 说明='...'`) + Players.cs so sánh `row["说明"] == "动态称号"` | FormCreateCdk.cs, Players.cs 28762-28868 |
| `Timer` (tên trần) | namespace RxjhServer có class Timer riêng → khai báo phải dùng `System.Windows.Forms.Timer` | BinIP.cs (và mọi form thêm Timer UI) |
| Key INI TQ trong Config.IniWriteValue (开启快速连接, 封IP...) | key config cũ của GM — đổi là mất giá trị đã lưu | BinIP.cs |

---

## HOÀN THÀNH (chi tiết đầy đủ)

### A. Form1 (main UI)
- [x] UI mới: StatusStrip 5 nhãn tiếng Việt, ToolStrip (nhãn mô tả + checkbox trong toolbar),
      GraphPanel header gradient + đèn trạng thái, Consolas/Segoe UI, MinimumSize.
- [x] timer1_Tick cập nhật status tiếng Việt; menu "Công cụ GM" đầy đủ.

### B. Tool Add Item GM (HPHaddITEM + ItemInfo) — HOÀN THÀNH TOÀN BỘ
- [x] Sửa slot gửi đồ: 17 chỗ DUOC_KIEN_HANG_RONG_VI_TRI → GetInventoryEmptySlotPosition (đúng túi đồ)
- [x] Check túi đầy trước khi gửi (MessageBox + log)
- [x] Nút Mở/Khóa: điều kiện theo flag Mo_khoa_Reload (bỏ so sánh chuỗi Unicode hỏng)
- [x] Exception log chi tiết trong BtAdd_Click
- [x] 5 dialog xem item sai type (Pill/Tui_Pet/kho_Heaven/kho/NhiemVu) → truyền đúng type
- [x] Xóa item: đủ 14 loại kho (case 0-14) + new byte[World.数据库单个物品大小] + LuuDuLieuNhanVat()
- [x] Trang bị thần: 15 PictureBox (6 gốc + 9 động y=630), click xem/xóa (LoaiKho=10)
- [x] 4 kho mở rộng: Áo choàng 60 (LoaiKho=11), Hợp tổ 24 (12), Ngọc TT 6 (13), Kho灵兽 3 (14)
      — hàm dùng chung TaoGridDong/CapNhatGridDong/HamTaoKhoMoRong/HideKhoMoRong
- [x] Nút Khóa/Mở khóa item (btnKhoa_Click) theo chuẩn RWSXB
- [x] Nút Clone item (btnClone_Click) — clone y hệt M0-M4 + tỉnh ngộ + trung cấp vào túi
- [x] Nút Vàng cộng/trừ vàng game (Player_Money) chuẩn GMGJ; nút Trừ vàng riêng
- [x] Nút "Gỡ pill đã dùng" (BtnXoaPill_Click) — gỡ 5 nguồn hiệu ứng TryRemove + Dispose
- [x] Tìm kiếm toàn kho (BtnTimKiem_Click) — quét 11 kho, hiện grvData, click kết quả mở ItemInfo
- [x] Panel SỬA THUỘC TÍNH trực tiếp (pnlEdit + btnApply_Click): Cường hóa (giữ prefix MAGIC0),
      Tỉnh ngộ, Trung cấp, Option 1-4 — refresh packet đúng kho + LuuDuLieuNhanVat + log
- [x] UI sửa xong chồng lấn: túi chính 36 ô (36-95 = hành trang ở Túi phụ), NTC 2 hàng dưới
      Money/Võ huân, nút pill/vàng dời sang phải kho chung
- [x] GMToolLog: 18 điểm log → logs\GMTool_YYYY_MM_DD.log

### C. Dịch tiếng Việt 17 form (đã build verify từng cụm)
- [x] UserList (36 chuỗi: 24 cột + 12 menu), SkillContrl (13 tên nghề + 7 Text), Move (36),
      FormUser组队 (19), NPCADD (18), Form4 (15), Form5 (5), 全体跨线 (7+log),
      游戏公告 (8+log), BBGEdit (20), OpenEdit (32), SELL (4), ItemEdit (19), BinIP (17),
      强化参数调整 (13), FormCreateCdk (16), 石头属性调整 (10)

### D. Đổi tên hàm TQ → English + comment tiếng Việt
- [x] UserList: 封号 → KhoaTaiKhoan (7 refs)
- [x] FormUser组队: FormUser组队_Load → FormUserNhom_Load; 踢出组队 → DaKhoiDoi;
      刷新队伍ToolStripMenuItem_Click → LamMoiDoiToolStripMenuItem_Click
- [x] BinIP: 删除ToolStripMenuItem_Click → XoaToolStripMenuItem_Click
- [x] 全体跨线: 换线 → ChuyenKenh (giữ protocol 用户换线通知|)
- [x] SkillContrl: 初始化 → KhoiTao
- [x] FormCreateCdk: 称号名字 → LayTenDanhHieu; 分区名字 → LayTenPhanKhu
      (是否使用 GIỮ TQ — trùng property 兑换码Class)

---

## ⚠️ SỰ CỐ PHIÊN NÀY (30/8): 职业参数调整.cs BỊ HỎNG
- Nguyên nhân: script rename dùng [regex]'...$1' — pattern regex KHÔNG đóng ngoặc đầy đủ
  → [regex] cast FAIL giữa chừng, nhưng lệnh WriteAllText VẪN chạy với $c rác
  → Replace '$1' literal + comment được chèn vào TỪNG ký tự match → file phình 20KB → 674KB, 19.834 ký tự $
- File hỏng: RxjhServer\职业参数调整.cs (code gốc KHÔNG thể khôi phục từ file hỏng)
- Batch P1a (24 replacements chuyển nghề) đã chạy THÀNH CÔNG trước khi hỏng — nhưng bị chôn theo file hỏng
- CÁCH KHÔI PHỤC: VS Code → mở file → Timeline (chuột phải tab → Open Timeline) → chọn bản save
  trước khi chạy script (trước 30/8 ~8:00) → Restore. HOẶC: bak từ CopyPaste cũ nếu có.
- BÀI HỌC (THÊM VÀO QUY TẮC): Script regex rename PHẢI validate pattern bằng
  [regex]::new($pattern) trong try/catch trước khi dùng; KHÔNG BAO GIỜ ghi file khi có exception
  giữa chừng; luôn backup file gốc thành .bak TRƯỚC khi replace hàng loạt.
- VIỆC CẦN LÀM SAU KHÔI PHỤC: chạy lại Batch P1a (24 replacements 转数 đã có sẵn map trong
  ledger mục này) + rename 5 hàm + log anchors.

### Batch P1a map (để chạy lại sau khôi phục):
- 错误职业 → Nghề sai; 没转职 → Chưa chuyển nghề
- 一转 → Nhất chuyển ... 十一转 → Thập nhất chuyển (đồng bộ 2 vế result/case)

1. **RWSXB.cs (Quản lý nhân vật, 171KB)** — ĐANG LÀM:
   - [x] Batch R1: 115 chuỗi .Text → dịch xong 100% (102 + 13), build OK (30/8)
   - [x] Batch R2: 43 anchors MessageBox/log thuần → dịch xong, build OK (30/8)
   - [x] Batch R3: 59 occurrences đồng bộ combobox+case (loại đồ 19 items an toàn 100% vì chỉ
         xuất hiện 1 chỗ; cường hóa 8 + thuộc tính 6 đổi đồng bộ 2 vế combobox+case), build OK (30/8)
   - [x] Batch R4: 45 chỗ "无"/"绑定中" → "Không"/"Đang khóa" (28 tham số hàm + 7 combobox
         + 10 cặp listview) — đã xác minh hàm 附加属性选择 không có case "无" nên hành vi giữ nguyên, build OK (30/8)
   - [ ] Batch R5: các chuỗi còn lại ~300 (đa số là 奥里给XX debug log — GIỮ NGUYÊN làm trace marker,
         + các chuỗi hiển thị ListView array[XX] + các chuỗi thuộc tính đá trong hàm 属性选择
         như 精九药品恢复量 — cần kiểm tra combobox nguồn trước khi dịch đồng bộ)
   - [x] Batch R5: Rename 7/7 hàm TQ → English + comment VN (30/8):
         查看玩家信息 → XemThongTinNguoiChoi (4 refs)
         附加属性选择 → TinhGiaTriCuongHoaPhuGia (5 refs)
         属性选择 → TinhGiaTriThuocTinh (12 refs) — LƯU Ý: đầu vào chuỗi GIỮ TIẾNG TRUNG
           (logic dựa độ dài chuỗi + ký tự TQ: txt.Length, txt[2]...) — CẤM dịch chuỗi đầu vào
         石头属性选择 → TinhGiaTriThuocTinhDa (3 refs) — cascade bug: 石头属性Selection bị
           rename đè bởi 属性Selection trước → thành 石头TinhGiaTriThuocTinh, đã fix
         删除物品 → XoaVatPham (2 refs)
         绑定人物物品 → RangBuocVatPham (2 refs)
         解绑人物物品 → GoRangBuocVatPham (2 refs)
   - [x] CẤM ĐỔI mới ghi nhận: các chuỗi thuộc tính đầu vào của TinhGiaTriThuocTinh
         (攻击增加, 防御增加, 精九药品恢复量... trong comboboxSX1-4) GIỮ TIẾNG TRUNG —
         hàm so sánh theo txt.Length + ký tự TQ, dịch là vỡ logic tính bit
2. **SendItem.cs (96KB)** — HOÀN THÀNH (30/8):
   - [x] Batch S1: 57/57 chuỗi .Text UI dịch xong (sửa thêm "刷装备"→"Spawn Trang bị" bị lẫn chữ Trung)
   - [x] Batch S2: 33 anchors MessageBox/log + đồng bộ case↔combobox loại đồ (14 items,
         case 313-355 + combobox 2297-2310) + rename 掉出物品 → RocVatPham (7 refs)
   - [x] Batch S3: 34 anchors log/message + comment RocVatPham
   - [x] Fix 2 lỗi cú pháp do replace mảnh ghép chuỗi log (dòng 402, 956 — quote "" thừa)
   - [x] GIỮ NGUYÊN: protocol `离线挂机|`, `刷怪掉宝|` (gửi client/LS)
   - Còn lại ~16 chuỗi TQ nhỏ (log debug "GetDrop出错", "RocVatPham1-5 出错" — uu tien thap)
3. **职业参数调整 / 石头属性调整 / 等级封印** — HOÀN THÀNH (30/8):
   - [x] 石头属性调整: 24 anchors (2 vế case↔result đồng bộ) + 9 tooltip + log + SQL GIỮ nguyên
   - [x] 职业参数调整: khôi phục file sau sự cố → Batch P1a lại (24 replacements chuyển nghề
         đồng bộ 2 vế) → rename: SuaThamSoNghe_Load (2 refs), LayTenNghe (giữ các refs nội bộ),
         LaySoChuyenSinh (2), TaiLaiDuLieu (3), GhiDuLieu (2) + 6 log anchors
   - [x] GIỮ NGUYÊN: SQL TBL_XWWL_职业参数/石头属性 + tên cột FLD_几转/FLD_职业/FLD_增减/FLD_TYPE +
         class name 职业参数调整 (Form1 tham chiếu) + 加载职业系数 (hàm World.cs)
   - [x] 等级封印: .Text đã sạch từ phiên trước, 25 chuỗi còn lại là label/tooltip hiển thị — giữ
   - BÀI HỌC BỔ SUNG: rename class/constructor PHẢI giữ tên class khi Form ngoài tham chiếu;
     tên hàm chứa chuỗi con của hàm khác (属性选择 ⊂ 石头属性选择) phải rename dài→ngắn hoặc dùng word boundary
4. **FormCreateCdk** — HOÀN THÀNH (30/8):
   - [x] Backup .bak trước batch (theo quy tắc mới sau sự cố 职业参数调整)
   - [x] 8 danh hiệu CDK dịch Hán-Việt (chi tiết trong GM_TOOL_REPORT.md batch C1)
   - [x] 8 phân khu: 一区..八区 → Khu 1..Khu 8 (key "d1".."d8" GIỮ nguyên)
   - [x] Trạng thái Đã dùng/Chưa dùng + cbbUsed items + 5 MessageBox
   - [x] cbbCdkeyName: chỉ dịch "全部"; GIỮ 动态称号/新人路费/新人礼包 (ghép vào SQL — xem CẤM ĐỔI)
5. **游戏公告 (Quản lý thông báo game)** — VIẾT LẠI TOÀN BỘ (30/8):
   - [x] UI mới: ToolStrip (Làm mới/Thêm/Sửa/Xóa/Áp dụng lên server) + SplitContainer
         (danh sách trái / GroupBox chi tiết phải: ID, Loại, Nội dung) + StatusStrip (tổng số + trạng thái)
         — thay layout cũ button39-42 + dateTimePicker1 không dùng
   - [x] Sửa SQL injection/crash: INSERT/UPDATE/DELETE cũ ghép chuỗi thẳng (vỡ khi nội dung chứa dấu ')
         → tham số hóa SqlParameter; SELECT đi kèm từng thao tác → đổi thành cache `danhSach`
         (List<BanGhiThongBao> — đọc 1 lần khi mở form/Làm mới, khỏi truy vấn lại khi click)
   - [x] FIX bug Xóa cũ: `DELETE ... WHERE TXT='<nội dung ô nhập>'` — xóa sai dòng nếu user sửa ô nhập
         → giờ xóa đúng theo ID của dòng đang chọn, có MessageBox xác nhận
   - [x] FIX bug Sửa cũ: UPDATE theo txt+type → giờ UPDATE theo ID
   - [x] FIX thiếu feedback: các nút cũ không báo thành công/thất bại (ExeSqlCommand trả số dòng,
         code cũ bỏ qua) → giờ kiểm tra >0, hiện status + MessageBox + Form1.WriteLine
   - [x] Nút "Áp dụng lên server" mới: gọi Form1.ReloadThongBaoTuDB() (hàm static mới bọc world.Set公告()
         — kiểm tra world null) → thông báo mới có hiệu lực ngay không cần vào menu Reload TBL_XWWL_Gg
   - [x] Constructor gọi NapDanhSach() — mở form là thấy dữ liệu (cũ phải bấm Xem)
   - [x] GIỮ NGUYÊN: bảng TBL_XWWL_Gg + cột ID/txt/type (SQL), tên class 游戏公告 (Form1 tham chiếu),
         public các control listBox_0/textBox_0/textBox_1/textBox1 (không có ref ngoài — đã grep)
   - [x] Backup: 游戏公告.cs.bak trước khi viết lại
6. **BinIP (Cài đặt chống CC)** — NÂNG CẤP UI (30/8):
   - [x] Thêm cột "Số" (số kết nối cùng IP) cho listView2 (kết nối hiện tại)
   - [x] Tô màu cảnh báo theo số kết nối/IP: >=3 cam (LemonChiffon/156,101,0), >=5 đỏ (MistyRose/Firebrick),
         bình thường trắng/đen — dùng ToMauCanhBao() + DemKetNoiTheoIp()
   - [x] Timer tự động làm mới 5s (timerLamMoi) + checkbox "Tự động làm mới (5 giây)" (chkAutoRefresh)
         ở đáy groupBox1 — mở form tự bật (BinIP_Load set true), tắt/bật được
   - [x] StatusStrip đáy: tssKetNoi (Đang online: N kết nối) + tssLocIp (trạng thái thao tác)
   - [x] Log thao tác GM: Xóa IP lọc (daXoa), Ngắt kết nối (daNgat), Khóa IP (daKhoa) — Form1.WriteLine [BinIP]
   - [x] An toàn hóa: IPAddress.TryParse thay Parse, int.TryParse thay Parse (tránh crash)
   - [x] LƯU Ý XUNG ĐỘT: namespace RxjhServer có class Timer riêng → phải khai báo
         System.Windows.Forms.Timer (build bắt lỗi CS1061/CS0029, đã sửa) — ghi vào CẤM ĐỔI/bài học
   - [x] Backup: BinIP.cs.bak
   - GIỮ NGUYÊN: toàn bộ key config TQ (Config.IniWriteValue "GameServer","开启快速连接"...) + World.* logic
7. **GMGJ.cs (Công cụ GM phiên bản mới)** — VIỆT HÓA UI (30/8):
   - [x] Backup GMGJ.cs.bak trước batch
   - [x] G1: 41 `.Text` tiêu đề/nhãn/nút (Công cụ GM trực tuyến, Sửa thuộc tính, Sửa/Thêm vật phẩm,
         Tra cứu người chơi, Tên nhân vật, Tài khoản, Quyền GM, Số ngày VIP, Thuộc tính 1-4...)
   - [x] G2: 77 chuỗi thông báo/hướng dẫn gán vào label tishi (yêu cầu online, lưu ý cường hóa tối đa,
         thứ tự nghề, Chính/Tà, khóa/mở tài khoản, tra cứu xong, cấp quyền GM thành công...)
   - [x] G3: 48 — 24 nút tăng/giảm chỉ số (Tăng/Giảm công, thủ, võ phòng, HP, nội công, chính xác, né,
         lịch luyện, võ huân, xu, vàng, điểm) + 24 log kết quả tương ứng
   - [x] G4: 40 thông báo gửi client qua 系统提示 (Bạn được cộng..., Bạn bị hệ thống giảm...,
         16 thông báo đổi nghề "Đã đổi nghề thành [Đao Khách/Kiếm Khách/.../Hàn Phi Quan]")
   - [x] G5-G7: log lỗi gửi trang bị, 18 tiêu đề "GM提示"→"Thông báo GM", 5 "系统提示"→"Hệ thống",
         "天的VIP！"→" ngày VIP!", format ngày "yyyy年MM月dd日 hh时mm分"→"dd/MM/yyyy HH:mm"
   - [x] KẾT QUẢ: 0 chuỗi `.Text` TQ còn lại trong phần hiển thị chính (từ 173 → 0), 0 MessageBox TQ
   - [x] GIỮ NGUYÊN (đã grep xác minh dùng trong case/==):
         19 loại vật phẩm (武器/衣服/护手/鞋子/内甲/项链/戒指/耳环/男女披风/门派战甲/石头类/技能书/气功书/
         幸运符/灵兽召唤符/盒子箱子/礼包传书卷/召唤书碎片/其他), 30+ tên thuộc tính đá
         (攻击增加, 防御增加, 命中率增加...), 无, 不绑, 绑定, 内/外/毒/风/火/水, 宋体/新宋体 (tên font)
8. ~50 chuỗi debug log TQ ở các form khác (ưu tiên thấp, giữ làm trace) — CHƯA.

## VIỆC TIẾP THEO (sau phiên 31/8)
- [x] Điền log vào catch rỗng: 136/138 chỗ (GS+LS) — chi tiết CODEBASE_MAP mục 3.2;
      còn 2 chỗ có chủ đích trong 灵兽类.cs (catch trong loop per-item).
- [x] Khởi tạo git riêng V24_China + .gitignore + baseline commit f417324.
- [x] Viết CODEBASE_MAP.md đầy đủ (anchors, log channels, 3 mẫu lỗi, quy trình debug, git).
- [x] Build Release → Release GS + LS = 0 Error.
- [x] File .bak: 57 file (5.3MB) đã chuyển vào `_bak_archive/` (ngoài git — .gitignore mục riêng);
      xóa hẳn thư mục này sau khi server chạy ổn 1-2 tuần.
- [x] Smoke test cơ chế log (31/8): chạy project console tạm ngoài repo chứa bản sao NGUYÊN VĂN
      `logo.FileBugTxtLog` + router `Form1.WriteLine` + catch-mẫu → file `logs\BugLog_*.txt`
      được ghi đúng format `[File.Method] + exLog.Message` từ cả 2 đường (router + catch).
      Log nằm cạnh exe chạy (BaseDirectory) — với GS/LS thật là thư mục chứa exe server.
      Lưu ý: LS kênh 6 ghi `logs\同进在线_*.log` (FileTxtLog2), KHÔNG phải BugLog như GS.
      Flags mặc định: `World.AlWorldlog = true` sẵn (World.cs:3204); `jllog` bật qua menu Form1 (2348/2353).
- [x] int.Parse → int.TryParse — **Batch W-all HOÀN THÀNH (31/8, commit 756a2be)**: 483/483 chỗ
      `int.Parse(Config.IniReadValue(...))` trong World.cs → `World.ParseIniSafe(value, key, fallback)`
      (helper static mới trong class World: TryParse → fail = giữ fallback + log BugLog kèm tên key INI sai).
      Phân nhóm transform: W1=149 (ternary Length==0 ? var : Parse), W2=263 (gán trực tiếp),
      W3=50 (ternary !=0 ? Parse : lit), W6=7 (!(==\"\")), W7=13 (==\"\" ? var : Parse), W4=1 (Language_Charset/1252).
      Quy trình: script editor + dry-run preview + đếm diff 483↔483 + fix 149 ngoặc (CS1026) → build
      Debug/Release GS + Debug LS = 0 Error.
- [ ] int.Parse còn lại: Players.cs 790, RWSXB 103, HPHCreateItem 75, GMGJ 66, PlayersBes 46...
      (tổng ~2.087 − 483 = ~1.604) — làm theo từng mẫu/pattern, mỗi pattern 1 commit.
- [ ] (Tuần sau) Chạy server thật để test log BugLog + ParseIniSafe với config.ini cố tình sửa sai 1 key số.
- [ ] **Hướng đi client Hàn (QUYẾT ĐỊNH 31/8)**: user dùng client Hàn bản MOD (không chính thống —
      không GameGuard/version check, có config IP/port sửa được). Kế hoạch:
      1) Dùng client mod vào 1 server Hàn/private đang online để CHƠI + bắt packet (Wireshark, filter tcp,
         chơi đủ: đăng nhập → vào game → đi/đánh/chat) — đây là "bắt từ server khác" như user đề xuất.
      2) Phân tích bằng `tools/analyze_pcap.py <file>.pcapng --top 15 --dump streams/` (ĐÃ TEST OK —
         framing AA55/55AA, top_lens, dump stream .bin).
      3) Đối chiếu framing/protocol với src China (ep.dll, AA55…55AA, LS handshake) → quyết định:
         khớp gần = map opcode; khác hoàn toàn = cân nhắc tìm server src dòng Hàn có sẵn.
- [ ] **CLIENT MOD ĐÃ ĐƯỢC PHÂN TÍCH — TƯƠNG THÍCH SRC V24 CHINA (31/8, pcap 12MB @ 42.96.13.210)**:
      - **ĐÃ XÁC ĐỊNH: client CHINA (cdcgames) gốc, mod Việt hóa** — quét toàn bộ file client:
        0 ký tự Hangul, hàng nghìn CJK (Msg.txt 507, log3.txt 28.332, ServerInfo 235...).
        Trước đây nhầm là "client Hàn" — SAI. Cùng dòng với src V24 China → khả năng tương thích cao.
      - Server lậu: web 80 (update), HTTP login API 8080 (POST /LoginServi...), **LS TCP 8688**, **GS TCP 5801**
      - IP server hardcode `42.96.13.210` trong YulgangLogin.exe + Launcher.exe
      - **Framing game packet = AA55 + len(2) + seq(4) + opcode(2) + data + 55AA — TRÙNG src V24**
      - LS 8688: TLV plaintext kiểu `00 80 [len] [opcode] [data]` — giống họ AtServerConnect (g_cur_key XOR)
        Client gửi user/pass plain (username thấy rõ trong stream), server trả session key + server list + IP game
      - File reference: `kr_capture.pcapng` (root, 12MB) + `streams_kr/*.bin` (stream 2 chiều đã tách)
      - Việc còn lại để nối client mod vào server mình:
        1) Đổi IP trong launcher/exe client → server mình (cần công cụ patch hex hoặc launcher config)
        2) Server mình: LS nghe 8688 (hoặc patch client port), GS nghe 5801
        3) Login flow: launcher họ dùng HTTP POST 8080 — cần viết HTTP login API cho LS (hoặc xem launcher
           có đọc từ Session.cfg không để đổi về TCP login thuần của LS src)
        4) So sánh opcode cụ thể trong streams_kr vs code Handlers của src để map chính xác
      - **ĐÃ XÁC MINH CƠ CHẾ LAUNCHER + FONT (31/8)**:
        * Launcher (YulgangLogin.exe) đăng nhập 1 lần (HTTP 8080 + LS 8688, lưu accounts.xml DPAPI),
          truyền session xuống YGOnline.exe (cfg theo username: ybopt2_<user>.cfg) → vào game thẳng,
          KHÔNG đăng nhập lần 2 trong game. netmon.log = launcher tự log connection theo PID.
        * Font Việt: hook CreateFontW qua ddraw.dll proxy (FontMod.yaml — project FontMod):
          SimSun→Microsoft YaHei, Gulim→..., FontInfo.txt chứng minh client tạo font CharSet 163
          (VIETNAMESE_CHARSET) + Segoe UI sau hook. Kèm font.dll + freetype6.dll.
        * Khi viết launcher mới: giữ nguyên FontMod (ddraw.dll + FontMod.yaml + font.dll) nếu client
          gốc của mình chưa hiển thị được tiếng Việt.
      - **LAUNCHER MỚI — DECODE LOGIN FLOW HOÀN TẤT + TEST E2E PASS (31/8, commit ygame_launcher)**:
        * `tools/ygame_launcher.py` — UI đăng nhập; `LsClient` nói đúng protocol LS src:
          opcode trên wire = 2 byte LE (Player.cs BlockCopy 2 byte zero-padded -> ToInt32):
          - 0x8000 得到ID login: frame `[00 80][len2][userlen1][user][passlen1][pass][04 00 00 00][01 00]`
            (len2 = 2+2+data; 04 00 00 00 = ver?; 01 00 = ?) — data đến LS khớp 100% với pcap thật
          - 0x800E 版本验证: gửi bare `0e 80`; LS trả `0B 81 [len] LOGIN_SERVER_00 00 01 YBOnline--<code> 55 46`
          - 0x8016 得到服务器列表: gửi bare `16 80`; LS trả `17 80 [len2] [count2] ...`
          - 0x8010 选定服务器列表: gửi `10 80 [idx2]` — CHƯA decode reply (IP:port GS) — việc tiếp theo
          - Reply login-OK marker 0x33 @byte6; error marker 0x17 @byte4 + msg gb18030
        * `tools/test_ls_sim.py` — LS giả theo Player.cs; `tools/test_e2e.py` — test e2e PASS
          (login + version + serverlist; opcodes đúng thứ tự)
        * VIỆC TIẾP: (a) decode reply 0x8010 (IP:port GS); (b) tìm cách YGOnline nhận session
          (cmd args/file); (c) test với LS thật (cần SQL + DB); (d) build exe launcher.
      - **✅ TEST LS THẬT PASS TOÀN BỘ FLOW (31/8 chiều)** — LS+GS thật chạy (LS 1303/1445,
        GS 1991, GS↔LS ESTABLISHED), SQL PC-CUA-THINH-VL/sa/123 (sa/123 KHÔNG phải wang567),
        DB rxjhaccount có sẵn account `001100/963963` (và 000000/000000...):
        - 0x8000 login → `01 80 15 00 00 00 33 00 06 00 001100 00 06 00 001100 00` (26B,
          LS ghi username 2 lần, len field 0x15 tính thiếu — parser phải hút pending)
        - 0x800A version → 40B LOGIN_SERVER_00 chuẩn (opcode SAI trước đây 0x800E → LS
          disconnect vì default → Dispose; đúng theo case 32778)
        - 0x8016 serverlist → 359B: 1 server "热血江湖(新服)" + 2 kênh "电信专线-1"/"移动专线-2"
          (GB18030) — cần GS đã kết nối LS trước (else exception vì 查询服务器 null)
        - LS UI log: đã thay Graphics vẽ log bằng RichTextBox (Ctrl+C/Ctrl+A + menu Copy/Select
          all, màu theo type, lock(txt) + BeginInvoke thread-safe, giới hạn 500 dòng) — build 0 error
        - **✅ 0x800C HOÀN TẤT + DECODE TOÀN BỘ CHUỖI LAUNCHER CŨ (31/8 tối)**:
          * Reply 0x8064 (select server): `[64 80][len2][ip_len2 LE][ip ASCII][port u16 LE][chan_len2][tên kênh GB18030]×2`
            — e2e 4/4 PASS; LS thật trả `127.0.0.1:1991` đúng port GS
          * **`.Launcher.dat` = injector .NET (YGOnline.Program) — decompile IL bằng dotnet-ildasm**:
            Main nhận 4 args: IP (default 116.118.44.168), Port (default 8688), Username, Password
            → Start Client\YGOnline.exe `"<ip> <port> 0 1000 <user> <pass>"`
            → Env LRCodePage=1258 (VN), LRLCID=1066 (VN)
            → Sleep 3s → OpenProcess → Inject Client\font.dll (hook font) + Client\imm32.dll (hook IME)
            → FindWindow("YGOnline") → SetParent (embed game vào launcher) → WaitForExit
          * **HTTP login API server lậu (8080)**: `POST /LoginService.asmx/Login` body
            `user=X&password=Y&token=<MAC>` → XML `<LoginResult><Success>true</Success>
            <TokenPassword>AGf0zu0vsKsZ</TokenPassword><User>..</User><Name>..</Name><Status>0</Status></LoginResult>`
            — TokenPassword 12 ký tự Base62 = pass client gửi LS (khác password web!)
          * **Chuỗi đầy đủ server lậu**: 80 (web/update) → 8080 (LoginService.asmx) →
            8688 (LS login, 0x8000 với pass = TokenPassword) → 0x8064 trả IP:port GS → 5801 (game)
          * Client KHÔNG đọc Session.cfg, KHÔNG hardcode IP trong exe — nhận IP/port/user/pass
            **qua command line** từ injector; client tự làm full flow LS
          * LỖI đã sửa trong launcher: opcode version 0x800A (không phải 0x800E — default→Dispose);
            frame login layout client thật (ulen2/user/plen2/pass/pad18); parse_gs_endpoint
            (ip_len2 + port u16); recv_packet **idle-based 350ms** (LS tính len field không nhất
            quán: SetMsg=len+1, login-ok ghi 1 byte tính thiếu, serverlist=thân); hx 2 chế độ
            (str hex→bytes, bytes→hex str); proxy port 13040 (1305 thuộc excluded range Windows)
          * **Debug proxy tích hợp launcher** (checkbox): nghe 13040 → forward LS thật; client
            args trỏ qua proxy → bắt mọi packet client↔LS trong UI (khung xanh)
        - **TRẠNG THÁI CUỐI (đang dừng)**: client launch OK, sống ~5s, tự login LS THÀNH CÔNG
          (log LS: 用户登陆[001100]-[963963]登陆成功 127.0.0.1), rồi thoát exit=0 sạch.
          NGHI VẤN: thiếu inject imm32.dll (file không tồn tại trong máy — có thể nằm trong
          Client.zip trên server update của họ) hoặc client cần hook thêm. Kaspersky chặn
          inject font.dll qua CreateRemoteThread (inject THẤT BẠI nhưng FontMod/ddraw tự load OK).
        - **VIỆC TIẾP THEO khi quay lại**: (1) bật Debug proxy + chạy + copy khung xanh gửi AI
          — decode packet cuối client gửi trước khi thoát; (2) extract Client.zip từ server
          update (http://42.96.13.210/update/client/Client.zip) tìm imm32.dll bản mod;
          (3) tạm tắt Kaspersky (avp) khi test inject — NÓ ĐANG CHẠY và chặn CreateRemoteThread
          (inject font.dll THẤT BẠI do avp); (4) nếu client cần imm32: viết DLL hook IME
          tối giản hoặc copy từ bản cài đặt đầy đủ; (5) build exe launcher khi chạy được.
        - **KẾT LUẬN RE YGOnline.exe (agent RE 31/8 — CHỐT, thay giả thuyết cũ)**:
          (a) WinMain VA 0x6E6160 (RVA 0x2E6160, RAW 0x2E5560); sscanf VA 0x6E68B1,
          format 9%s @0xED467C. Token5 = USERNAME (log loginID:%s khớp loginID:vipthisaocp
          trong log2.txt cũ) → HỢP ĐỒNG ARGS ĐÚNG: `IP PORT 0 1000 USER PASS`.
          (b) IL .Launcher.dat: chỉ ghép args + cwd + env, chạy client, inject SAU 3s —
          inject KHÔNG phải điều kiện để client đăng nhập (client nối mạng trước khi inject).
          Injector báo thành công giả (chỉ check tạo remote thread, không check LoadLibraryA).
          (c) **THỦ PHẠM THOÁT 5 GIÂY: font.dll CRC check** — nhánh CRC sai → tạo thread
          báo "CRC Error" → chờ 0x1388=5000ms → ExitProcess(0). KHỚP TUYỆT ĐỐI "thoát giây 5,
          exit=0". KHÔNG phải antivirus, KHÔNG phải imm32.dll thiếu (giả thuyết cũ — SAI).
          (d) Kết quả RE đầy đủ: tools/client_static_map.py + client_static_map.json
          (sha256 YGOnline.exe 45fccb81..., EP, xref IAT). auto_e2e.py = e2e tool của agent RE.
        - **KẾT QUẢ CRC font.dll (ĐÃ CHỐT + ĐÃ PATCH)**:
          font.dll CRC-check đúng 2 file (strings @VA 0x1000C670/0x1000C690):
            (1) `\Client\GameGuard\Welcome.bmp` — expected 0xF79A83B8, thực tế 0x7FF20793 (SAI — file bị mod VN đổi);
            (2) `\datas\fx\s.cfg` — expected 0x645D8DE0, file KHÔNG TỒN TẠI.
          Disasm: call 0x100013e0 = hàm CRC; cmp esi,0xF79A83B8 @0x1000194F;
          cmp eax,0x645D8DE0 @0x1000195B; jne 0x10001d2e (CRC Error → 5000ms → ExitProcess 0)
          @0x10001960.
        - **CHI TIẾT CRC font.dll (bổ sung 31/8 tối)**:
          - Hàm CRC @VA 0x100013E0: fopen/fread 0x400/chuẩn byte-serial XOR bảng @0x1000F600,
            return ~crc. Bảng **sinh runtime** (trên disk .data chưa init — không tìm thấy
            bảng chuẩn/poly EDB88320 trong file) → thuật toán rất có thể CRC-32 chuẩn
            (không chốt được 100% poly từ disk — nhưng KHÔNG ảnh hưởng patch).
          - CRC thực tế: Welcome.bmp=0x7FF20793 (expected 0xF79A83B8 — SAI), s.cfg không
            tồn tại (expected 0x645D8DE0 — FAIL). Cả 2 fail → luôn chết 5s.
          - Patch: NOP jne @VA 0x10001960 (raw 0xD60) — done, backup font.dll.bak.
            Tools: tools/patch_fontdll_crc.py (verify bytes, chống patch 2 lần),
            fontdll_strings.py, fontdll_crc_refs.py, fontdll_crc_fn.py, fontdll_crc_table.py.
          - log2.txt (17:27:32) khớp: hiển thị chữ HANGUL (client dùng codepage sai khi
            chạy không có font hook đúng) + không có dòng loginID (chưa đến bước login).
        - **PROTOCOL MỚI (client đời mới) vs LS src — BẢNG SO SÁNH (31/8 đêm)**:
          Từ capture thật (streams_kr, 103B C→LS + 226B LS→C) + RE dispatch:
          C→LS: 0x8000 (ulen2 user plen2 pass + machine-id u32 + u16(1) + '0' + 12×00)
                → 0x8051 (frame 0x22, payload 32B digest — thay cho 0x8016!)
                → 0x800C (len2=9, body: u32 sidx + u32 chidx + byte 0xE8)
          LS→C: reply login MỚI 61B: [01 80][20 00][00 00 00 00][e8 03][ulen2][user][plen2][pass]
                [14 00][session 14 ký tự "KRN60B"+yymmddhhmmss]
                → 2× serverlist 0x8017 tự push (MỖI SERVER 1 PACKET 62B, không gộp!)
                → 0x8064 mới 41B: [len2=0x0C][ip ASCII 12B][port u16 0x16A9=5801]
                [chan_len2=6][Kênh 1 (CP1258)] + tail 00 00
          LS src V24 (phương ngữ cũ): 0x8000 reply 26B có 33 00; serverlist chỉ trả khi
          hỏi 0x8016; 0x8051 rơi vào default → Dispose() → **client đời mới sẽ chết ở đây**.
          CẦN LÀM LS: (1) thêm case 0x8051 → trả serverlist push; (2) đổi reply 0x8000
          sang layout 61B; (3) 0x800C reply layout mới; (4) decode digest 32B (RE tiếp).
        - **S.CFG PATH SỬA (RE font.dll: GetModuleFileNameA → cắt 2 cấp → ROOT)**:
          font.dll check `ROOT\datas\fx\s.cfg` (KHÔNG phải Client\datas\fx) +
          `ROOT\Client\GameGuard\Welcome.bmp`. CRC expected: s.cfg=0x645D8DE0,
          Welcome.bmp=0xF79A83B8.
        - **S.CFG = RESOURCE #500 TRONG YulgangLogin.exe — ĐÃ EXTRACT + ĐÃ ĐẶT ĐÚNG CHỖ (31/8 đêm)**:
          Launcher gốc extract RT_RCDATA id=500 (59,392 bytes, MZ/PE32) → ghi `ROOT\datas\fx\s.cfg`
          → font.dll check CRC (PASS) → ... → DeleteFileW(xóa đi). Launcher ta không extract →
          CRC fail → chết 5s. **ĐÃ extract bằng tools/extract_scfg_resource.py →
          D:\V24 cu\YulgangOnline\datas\fx\s.cfg (crc32=645D8DE0 = expected ✓).**
          Welcome.bmp: bản gốc trong Client.zip cũng fail CRC (7FF20793 ≠ F79A83B8) → vẫn cần
          patch NOP font.dll (đang áp dụng, .bak còn). Cả 2 lớp CRC giờ đã qua:
          s.cfg PASS thật, Welcome.bmp PASS qua NOP.
        - **CHỐT 0x8052 (31/8 đêm, bằng chứng capture)**: trong stream LS→C gốc 226B
          chỉ có đúng 4 reply: 0x8001(len 32) @0x000, 0x8017(len 56) ×2 @0x03D/0x07B,
          0x8064(len 37) @0x0B9. KHÔNG có 0x8052 → 0x8051 digest là one-way handshake
          (LS không reply). Handler case 0x8051 (commit ff40256: push serverlist rồi return,
          không reply) = đúng hành vi LS gốc. KHÔNG cần reverse thêm cho 0x8052.
        - **VIỆC CÒN LẠI của LS (phương ngữ mới — chưa làm xong)**:
          (1) reply login 0x8001 MỚI 36B: [01 80][20 00][00 00 00 00][e8 03][ulen2][user]
              [plen2][pass][14 00][session "KRN60B"+yymmddhhmmss 14 ký tự]
              (LS src hiện trả 26B kiểu cũ có 33 00 — client đời mới cần layout mới);
          (2) 0x8064 MỚI 41B: [64 80][25 00][0c 00][ip 12B][port u16 0x16A9=5801]
              [06 00][tên kênh CP1258][00 00] (LS src trả kiểu cũ ip_len 1 byte);
          (3) phân tích hàm recv LS (SockClient/HandleReceive) xem có check AA55 framing
              giống GS không — nếu không thì frames 0x8000/0x8051/0x800C client gửi liên tiếp
              phải được buffer-split đúng (hiện có thể đang đọc 1 recv = 1 packet);
          (4) build + test e2e với client thật.
        - **ARCHITECTURE CHỐT (từ GS.zip/LS.zip)**: GS framing AA 55...55 AA; GS KHÔNG tin
          client — command 1 (connection login) → GS gửi nội bộ sang LS "用户登陆|USER|IP|
          SERVER_ID|WORLD_ID|BOUND|0|NULL" → LS xác nhận → GS 连接登陆2 → character list
          (cmd 16) / char login (cmd 5) / create (20) / delete (30) / switch channel (211/218).
          Blocker duy nhất hiện tại = LS compat với client mới; GS chưa cần sửa.
        - **🏆 VÀO GAME THÀNH CÔNG (1/9, 10:44 — CHUỖI ĐẦY ĐỦ ĐÃ CHẠY THẬT)**:
          Log GS: 连接登陆成功[300]-[001100] ×2 (client bấm chọn server → GS → LS xác nhận
          → character screen). Chuỗi cuối:
            CRC pass (s.cfg resource#500 + NOP font.dll) → 0x8000 → 0x8001 mode10
            → 0x8051 → push 0x8017 per-zone **≤14 kênh** → LIST RENDER ✓ → 0x800C
            → 0x8064 (127.0.0.1:1991) → GS AA55 cmd1 → 连接登陆成功.
          6 lớp fix chốt: (1) args `IP PORT 0 1000 USER PASS`; (2) s.cfg từ resource#500
          YulgangLogin.exe + NOP jne font.dll VA 0x10001960 (Welcome.bmp sai CRC bẩm sinh
          cả trong zip gốc); (3) case 0x8051 literal + alias 0x8050→GetID — đối chiếu IL
          LoginServer chính chủ `D:\V24 cu\Truyen_ky\LoginServer\LoginServer` (decompile:
          tools/ls_ref_decompiled/loginServer.il — dispatch 32848→GetID, 32849→GetServerList,
          reply login template `01800C0000000000E803`, session GenerateRandomString(20));
          (4) 0x8017 per-zone layout u16 + count@+4=01 00; (5) đuôi `00 00 03 00` mọi kênh;
          (6) **chan_cnt ≤ 14** — mảng client 0x134 = 0x1c + 14×0x14 (disasm 0xB465D6/
          0xB4644E/0xB465A7); vượt → 0xC0000374 heap corruption (exit 3221226356, chết ~15s).
          BÀI HỌC: parser client đọc theo count trong packet nhưng GHI vào mảng cố định —
          số phần tử từ packet PHẢI ≤ sức chứa mảng; luôn disasm handler client trước khi
          dựng packet; IL server chính chủ là nguồn sự thật protocol (so từng opcode).
          Việc phụ (không chặn): đổi tên server/kênh sang tiếng Việt trong config LS
          (GB18030 [server0]); sửa format lỗi 公告 GS (Input string was not in correct format).

- [x] **CLIENT DEEP MAP + SỬA LUỒNG NATIVE (1/9/2026 — trạng thái có thẩm quyền, thay các giả thuyết cũ)**:
      - Tài liệu chính: `tools/CLIENT_DEEP_MAP.md` (510 dòng) + `tools/CLIENT_OFFSETS.csv`
        (157 điểm, VA/RVA/RAW/hex, tự sinh và khóa SHA-256 bằng `build_client_offsets.py`).
      - **Bác bỏ dứt điểm giả thuyết DLL network**: `font.dll` chỉ CRC + 4 hook định dạng số;
        `ddraw.dll` chỉ DirectDraw/FontMod/GDI; `s.cfg` chỉ integrity ticket/MessageBox;
        custom `imm32.dll` không tồn tại và injector không xác nhận LoadLibrary. Network là native
        trong `YGOnline.exe` (`CUT_WSClient`, WS2_32 IAT, sender/receiver/dispatcher đã map).
      - **Flow native capture chuẩn**: `8000 → 8001(mode=10) → 8051 → LS push 2×8017 →
        800C → 8064`. Không có `800A`, `8016`, `8052` trong stream gốc. Handler `8052`
        chỉ là nhánh compatibility có sẵn trong client.
      - **Vì sao server gốc chạy**: reply `8001` gốc có session 20 byte
        (`KRN60B` + `yyyyMMddHHmmss`) và field cuối `0A 00`; LS local cũ trả 26 byte marker
        `33 00`, thiếu mode và disconnect ở `8051`.
      - LS `Player.cs` đã sửa session 20 byte + mode 10; `case 0x8051` push serverlist;
        `0x8064` mới trả `ip_len u16 + IP + port u16`. Debug/Release MSBuild: 0 error.
      - **Lỗi opcode runtime đã chốt 1/9**: source trước đó ghi `case 33105` nhưng
        `33105 = 0x8151`, không phải `0x8051 = 32849`. `ls_wire_runtime.log` chứng minh
        RX `0x8051` state 1, không vào handler, rồi `CLOSE operation=Close error=0`.
        Đã đổi sang literal `case 0x8051`; packet push `0x8017` dùng length thực và count=1.
      - **Runtime server đã xác nhận 1/9**: LS ban đầu chết trong `Form1.InitializeComponent`
        với `FileLoadException 0x80131040` vì resource tham chiếu
        `System.Resources.Extensions 4.0.0.0` nhưng DLL output là `8.0.0.0`.
        Đã thêm `LS/App.config` binding redirect đến `8.0.0.0` và crash-chain logger ở
        `Program.cs`. Sau sửa: LS listen `1303/1445`, GS listen `1991`, kết nối GS→LS
        `1445` Established. Đây là lỗi loader server độc lập với protocol client.
      - `ygame_launcher.py` tách 2 mode: `native` (mặc định, proxy trace forward nguyên byte,
        không sửa/sinh packet) và `legacy` (fallback LS cũ, dùng `8052→8016`). Credential
        luôn được che khỏi log. Unit/integration: 4/4 PASS.
      - Đã lần `0x8064` sâu hơn: IP lưu tại `CUT_WSClient+0x450`, port tại `+0x4A0`,
        enqueue event `0x439`; main event consumer @VA `0x0079FE68`, virtual dispatch
        @VA `0x0079FEB8`. Runtime breakpoint sẽ chốt handler chuyển LS→GS.
      - **Live wire probe PASS** với LS/GS/SQL thật: `8001` 50B mode 10; một `8017`
        359B (cấu hình local một phân khu/20 kênh); `8064` 31B endpoint
        `127.0.0.1:1991`. Script tái tạo: `tools/live_ls_probe.py`, không log credential.
      - **CÒN LẠI, không được ghi PASS sớm**: chạy client với LS/GS local; chứng minh lần lượt
        nhận `8017`, gửi `800C`, nhận `8064`, socket mới nối `127.0.0.1:1991`, GS nhận
        frame AA55 opcode 1 và character list xuất hiện.
- [x] Tool khởi động server (31/8, commit 1850a48): `tools/server_launcher.py` (Python tkinter, stdlib).
      Chạy: `python tools/server_launcher.py`. Chức năng:
      - Tab LS: SQL [LoginServer] (Server/User/Pass/DataName) + 4 cổng (帐号验证1445/游戏登陆1303/转发器38864/AtPort38865) + tên server
      - Tab GS: SQL 6 DB ([WebDb][BBG][rxjhaccount][PublicDb][GameLog][GameServer]) + IP/Port LS + cổng game 1991
      - Sửa config TRỰC TIẾP trên UI → Lưu config → Start LS → tự poll port login → mở nút Start GS
        (nút GS bị khóa đến khi LS nghe port — đúng quy trình LS xong mới GS)
      - IniEditor tự dò encoding: GS config = UTF-8, LS config = GB18030 (key TQ) — round-trip đã test pass
      - Log trạng thái + PID; Stop tất cả; thoát tool server vẫn chạy (có hỏi)
      - CHƯA test start exe thật (cần SQL Server chạy + DB restore sẵn) — test khi chạy server thật lần tới.
      - **Bản .exe (31/8)**: `dist\ServerLauncher.exe` (11MB, PyInstaller onefile, icon game).
        Build lại khi sửa tool: `python -m PyInstaller --noconfirm build\pyi\ServerLauncher.spec --distpath dist --workpath build\pyi`
        ROOT detection tự dò: chạy python (từ tools/) hoặc exe (đặt trong project/1 cấp con đều được).
        dist/ + build/ đã gitignore (chỉ track source tools/server_launcher.py + spec trong build/pyi —
        LƯU Ý: build/ đang bị ignore → spec KHÔNG còn trong git; nếu build lại từ đầu, lệnh PyInstaller
        sẽ tự sinh spec: `python -m PyInstaller --onefile --windowed --name ServerLauncher --icon GS\app.ico tools\server_launcher.py`).
        Đã test: exe chạy sống (UI lên), ROOT detection tìm đúng project từ dist/.

## LỖI ĐÃ GẶP / BÀI HỌC QUY TRÌNH
- Replace hàng loạt regex lồng nhau → hỏng cú pháp (`logo.GMToolLog(' + ...`); luôn build-verify
  sau mỗi cụm, dọn sạch rồi chèn lại bằng anchor chính xác.
- .ps1 không BOM → chuỗi Unicode so sánh sai (IndexOf trả -1); luôn thêm BOM trước khi chạy.
- **(31/8) MỚI — escape qua lớp chat/agent: chuỗi `\"`, `\\r\\n`, `\\t` trong lệnh PowerShell inline
  bị giữ LITERAL (4 ký tự), tạo code sai cú pháp + phá chuỗi C# `\"\\r\\n\"` gốc khi replace toàn cục.**
  Bài học: (1) script nhiều dòng PHẢI tạo bằng tool editor (không qua run_commands heredoc);
  (2) mọi ký tự đặc biệt dựng bằng [char]34/[char]92/[char]9; (3) NHỚ BOM cho .ps1 có tên file TQ
  (PS 5.1 đọc không BOM theo GBK → Test-Path sai → file bỏ sót);
  (4) TRƯỚC KHI replace toàn cục: đếm số literal == số block đã chèn (đã cứu 8 file nhờ check này,
  hoàn nguyên bằng git checkout); (5) git baseline TRƯỚC batch = mạng an toàn thực sự.
- Global replace tên hàm dễ đụng property class ngoài → build bắt được 2 lần (是否使用, 换线中);
  hoàn nguyên bằng anchor `.TenMoi` → `.TenCu`.
- Exe bị khóa bởi tiến trình GameServer đang chạy → build sang OutputPath tạm để verify code,
  dọn thư mục tạm sau.

---

## QUY TRÌNH KHI LỖI API / NGẮT KẾT NỐI
(ai tiếp tay cũng làm theo đúng thứ tự này)

### A. Khi connection/API key rớt GIỮA batch đang làm dở:
1. KHÔNG panic — file code đã sửa nằm an toàn trên đĩa (Cline tự lưu từng edit).
2. Cline extension tự retry vài lần; nếu tự hồi phục → bấm Retry trong chat là tiếp tục.
3. Nếu rớt hẳn: đổi/điền API key trong Settings → bấm Retry task → tiếp tục đúng chỗ.

### B. Khi phải mở PHIÊN MỚI (mất context, đóng VS Code, máy restart):
1. Gõ: "Đọc GM_TOOL_LEDGER.md và tiếp tục việc tiếp theo" — KHÔNG kể lại bối cảnh.
2. Agent TỰ LÀM theo thứ tự:
   a. Đọc ledger → tìm mục "VIỆC TIẾP THEO" lấy việc đầu tiên chưa có [x].
   b. Đọc mục "QUY TẮC" + "CẤM ĐỔI" → tuân thủ nghiêm trong suốt batch.
      Đọc thêm `GM_TOOL_REPORT.md` (các mục gần nhất) nếu cần hiểu lý do quyết định cũ.
   c. Làm batch → build verify Debug → **append 1 mục vào `GM_TOOL_REPORT.md`** →
      cập nhật ledger (đánh [x], cập nhật ngày + build verify) → MỚI chuyển batch kế tiếp.
3. Nếu batch đang dở bị đứt giữa chừng (ledger chưa đánh dấu hoàn thành):
   - Trước khi làm lại, AUDIT phần đã sửa: build trước → nếu build OK nghĩa là cụm đó an toàn,
     đánh dấu rồi làm tiếp; nếu FAIL → xác định đoạn dở dang, hoàn nguyên đoạn hỏng rồi làm lại.

### C. Quy tắc "an toàn ngắt" (thực hiện xuyên suốt khi làm việc):
- Xong MỖI batch hoàn chỉnh → cập nhật ledger NGAY (không đợi cuối phiên).
- Không bao giờ để ledger lệch so với thực tế code — ledger là nguồn sự thật duy nhất.
- Batch = đơn vị nhỏ nhất có thể dừng an toàn; giữa batch KHÔNG dừng để hỏi nếu quy tắc đã rõ.
- Khi gặp lỗi build lặp lại 2 lần không sửa được → DỪNG, hoàn nguyên batch, ghi lỗi vào ledger
  mục "LỖI ĐÃ GẶP", báo người dùng — không tự sửa bừa để chạy tiếp.

### D. Checklist nhanh trước khi kết thúc phiên (agent tự chạy):
- [ ] Build Debug + Release đều succeeded?
- [x] BẮT BUỘC: kiểm tra 2 lệnh dưới trước khi tin "lỗi build":
      `dotnet build ... | Select-String ': error'`  và  `dotnet build ... | Select-Object -Last 4`
      (pipeline `Select-String 'Build succeeded'` bị warnings lấn át → exit code 1 sai)
- [ ] `GM_TOOL_REPORT.md` đã append mục cho MỌI batch làm trong phiên?
- [ ] Ledger đã cập nhật: batch nào xong [x], việc tiếp theo là gì?
- [ ] Các script .ps1 tạm đã xóa?
- [ ] Các file .bak còn cần giữ hay xoá được?
- [ ] Không còn chuỗi/đoạn code dở dang (build failed) để lại trên đĩa?

---

## CẬP NHẬT COMPATIBILITY CLIENT — 2026-09-02

Hồ sơ chi tiết: `CLIENT_COMPATIBILITY_PROGRESS.md`.

- Đã chứng minh runtime: launcher → LS → server list → GS → frame legacy
  `0x0011` dài 3491 byte → client tải map `1000002` và có `Char_Count = 1`.
- Đã làm theo batch: encoder CP936 có phạm vi; 15 alias map theo `FLD_MID`; 5
  alias lệnh nhanh ASCII; công tắc IP loopback chỉ cho local test.
- Chưa đánh dấu hoàn tất: tên nhân vật vẫn lỗi trong log/UI; runtime chat
  command; packet/UI ổ khóa; phục hồi các dấu `?` đã mất trong DB.
- Đã hoàn tất cổng build Release: GS và LS đều Debug/Release `0 Error`; output GS
  Release có `RxjhServer.exe` và `MapAliases.ini`.
- Đã sửa tool capture native để không bỏ trace `0x8001/0x8017` và xử lý TCP split
  quanh `0x8064`; `py_compile` PASS, run4 đã chứng minh hai reply LS này.
- C07 đã đạt PASS: run4 có `0x800C`, rewrite `0x8064` sang 13140, GS proxy,
  `0x1606` và `0x0011` 3491 byte; file bằng chứng nằm ở tools/runtime_capture...
- Việc tiếp theo bắt buộc: lấy capture/render evidence cho tên nhân vật và packet
  shop; capture chat để nghiệm thu alias; đối chiếu packet/UI ổ khóa; chỉ sửa DB
  C06 khi có dump sạch cùng version.

## CẬP NHẬT RUNTIME — 2026-09-02 — ĐÃ VÀO GAME VÀ THAO TÁC

- Bằng chứng mới đã nâng trạng thái đường chính: client PID `100452` nhận frame
  nhân vật `0x0011` 3491 byte, đăng nhập nhân vật `阿豪`, tải map `26100` thành
  công và tiếp tục trao đổi gameplay hai chiều với GS.
- C07 vẫn PASS: native capture ghi đủ LS → GS proxy → client, không còn thiếu
  đoạn chuyển tiếp sau `0x8064`.
- C01 chỉ PARTIAL: client vẫn ghi tên `����` và các lỗi `Index not found` /
  `safe_sprintf` sau khi vào map. Đây là việc phân tích client string/resource,
  chưa có cơ sở sửa thêm frame `0x0011`.
- C02/C03: đường chat đã có bằng chứng runtime (`0x0008` từ client và `0x0066`
  trả về từ GS, có text test); chưa thấy prefix lệnh hỗ trợ trong payload hex,
  nên chưa thể xác nhận `!info`/`!status`/`!move` đã được xử lý.
- C05 đã phân tích: thông báo yêu cầu “khóa đỏ trong Bách Bảo Các” xuất phát từ
  nhánh `DatabaseBiKhoaDoHack` khi lệch IP, nhưng client hiện tại không có UI đó;
  không được nhầm với `FLD_LOCK` hoặc opcode khóa trang bị 222. C06 vẫn chưa kết
  luận vì chưa có clean dump item.
- C08 mới phát hiện: GS lặp lỗi thiếu `TBL_ADDCASH` khoảng 940 lần; nguồn gọi ở
  `RxjhServer/World.cs`, ảnh hưởng vùng Cash/VIP/shop có thể xảy ra. Chưa tự tạo
  bảng vì schema chuẩn chưa được xác minh.
- Files evidence: `tools/runtime_capture_20260902_run4.log`,
  `D:\V24 cu\YulgangOnline\Client\log_100452.txt`,
  `GS/bin/Debug/net461/logs/登陆日志_2026_09_02.log`,
  `GS/bin/Debug/net461/logs/错误日志_2026_09_02.log`.
- NEXT SAFE BATCH: (1) đối chiếu resource/string client để giải thích index 2076
  và tên CP936; (2) nếu cần kiểm thử command, gửi từng lệnh an toàn và bắt raw
  capture riêng; (3) tìm schema/dump `TBL_ADDCASH`; (4) sau đó mới kiểm thử shop,
  lock UI và item data. Không sửa DB trong bước C08 khi chưa có schema chuẩn.

## CẬP NHẬT CODE — 2026-09-02 — C05 fallback mã an toàn

- Đã sửa `GS/RxjhServer/Players.cs:37824`: thay hướng dẫn “bấm ổ khóa đỏ Bách
  Bảo Các” bằng dialog mã an toàn mà client hiện tại thực sự hỗ trợ, gọi bằng
  `发送安全码消息(13)` ở cả hai nhánh IP bất thường.
- Không bypass bảo mật: nhánh lệch IP vẫn giữ trạng thái bảo vệ; operation 13
  chỉ gỡ `DatabaseBiKhoaDoHack` sau khi mã đúng được xác nhận. Nhánh local test
  vẫn bypass theo cấu hình hiện có để không khóa nhầm `127.0.0.1`.
- Đã build lại Debug và Release với `0 Error`; đã khởi động binary Debug mới,
  PID `171900`, port GS `1991` đang listen.
- C05 hiện `PARTIAL / VERIFY-PENDING`: cần một phiên có IP đăng nhập khác IP
  đăng ký và capture dialog/mã đúng-sai để chốt runtime. Không tạo packet ổ khóa
  giả, không sửa `FLD_LOCK`, không đổi DB.

## CẬP NHẬT RUNTIME — 2026-09-02 — TEST TÊN ANHHao VÀ ALIAS LỆNH VIỆT

- `rxjhgame.dbo.TBL_XWWL_Char.FLD_NAME` của `001100/index 0` đã đổi có điều kiện
  từ `阿豪` sang `AnhHao`; dữ liệu `?` không bị đụng tới.
- Capture `tools/runtime_capture_20260902_093501.log` và
  `D:\V24 cu\YulgangOnline\Client\log_319156.txt` xác nhận packet `0x0011`
  giữ 3491 byte, chứa tên ASCII `AnhHao`, client ghi `Char_Count = 1` và tải
  map `26100`. C01 đạt PASS riêng cho trường tên test, vẫn PARTIAL cho item/
  resource/text khác.
- Đã thêm alias lệnh Việt không dấu và tham số Việt; lệnh Trung cũ giữ nguyên.
  Chưa đánh dấu runtime PASS từng lệnh cho tới khi có capture từng lệnh an toàn.
- Kiểm kê item: tên `?` thật là 5 dòng, mô tả `?` thật là 974 dòng trong
  `PublicDB.dbo.TBL_XWWL_ITEM`; không dịch/ghi đè các dòng này. Các tên còn dữ
  liệu thật cần capture packet shop/item trước khi lập bảng dịch ngắn gọn.


## CẬP NHẬT COMPATIBILITY CLIENT — 2026-09-02 (phiên sáng)

- **C02/C03 chuyển từ PARTIAL → PASS runtime**: 4+ lệnh Việt đã chạy thành công
  trong phiên sáng 2/9 với build `fe877bc`. Bằng chứng trong
  `GS/bin/Debug/net461/logs/Logchat_2026_09_02.txt` — `!thongtin`/`!trangthai`
  trả thuộc tính tiếng Việt không dấu, `!chuyenmap` trả lỗi alias đúng,
  `!batbaopk` toggle thành công. Người dùng xác nhận chốt.
- Yêu cầu mới: kiểm tra webshop — item tiếng Trung client hiển thị lỗi. Cần
  audit schema cột `TBL_XWWL_ITEM.FLD_NAME/FLD_DES` và `bbg.ITEMSELL`
  (varchar vs nvarchar) với encoder CP936 trước khi dịch tên.
