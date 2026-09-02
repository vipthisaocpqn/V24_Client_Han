# GM TOOL REPORT — Nhật ký thi công (append-only)
Project: V24 China (RxjhServer GS + LoginServer)
Đi cùng: `GM_TOOL_LEDGER.md`

---

## CÁCH DÙNG FILE NÀY (đọc trước khi ghi)

| File | Vai trò |
|---|---|
| `GM_TOOL_LEDGER.md` | **Trạng thái hiện tại** — đã xong gì, làm gì tiếp, CẤM ĐỔI, quy tắc. Được phép sửa/cập nhật. |
| `GM_TOOL_REPORT.md` (file này) | **Lịch sử thi công** — mỗi batch 1 mục, ghi thêm xuống dưới. **APPEND-ONLY: không sửa/xoá mục cũ.** |

Quy tắc ghi report:
1. Xong mỗi batch (đã build verify) → append 1 mục theo template dưới, KHÔNG đợi cuối phiên.
2. Ghi cả **quyết định GIỮ NGUYÊN** và **lý do** — đây là phần giá trị nhất cho người/AI kế thừa.
3. Nếu batch fail/hoàn nguyên → vẫn ghi mục đó, đánh `KẾT QUẢ: FAIL/ROLLBACK` + nguyên nhân.
4. Không viết lại lịch sử: sai thì append mục sửa sai, không xoá mục cũ.

### Template mục report
```
## [YYYY-MM-DD HH:mm] Batch <mã> — <file/khu vực>
- MỤC TIÊU:
- ĐÃ SỬA: (số lượng + loại thay đổi, kèm dòng/hàm tiêu biểu)
- GIỮ NGUYÊN + LÝ DO:
- RỦI RO ĐÃ KIỂM: (grep gì, xác minh gì)
- BUILD: Debug ... / Release ...
- KẾT QUẢ: OK | FAIL | ROLLBACK
- GHI CHÚ CHO NGƯỜI SAU:
```

---

# LỊCH SỬ BATCH

## [2026-08-30] Batch tổng hợp phiên trước (ghi bù — chi tiết đầy đủ xem LEDGER mục HOÀN THÀNH)
Các batch dưới đây hoàn thành TRƯỚC khi có file report này; ghi lại vắn tắt để không mất mạch lịch sử.

| Batch | Khu vực | Kết quả |
|---|---|---|
| Form1 UI | Form1.cs | OK — StatusStrip/ToolStrip/GraphPanel mới, Việt hoá |
| Tool Add Item GM (nhiều batch) | HPHCreateItem.cs, ItemInfo.cs | OK — sửa slot gửi đồ, 14 loại kho, xoá/khoá/clone, sửa thuộc tính, tìm toàn kho, cộng/trừ vàng, gỡ pill, GMToolLog |
| Dịch 17 form nhỏ | UserList, Move, NPCADD, BBGEdit, OpenEdit, SELL, ItemEdit, BinIP, ... | OK |
| UserList UI | UserList.cs | OK — search realtime, StatusStrip đếm online, màu cảnh báo theo số lỗi |
| R1–R5 | RWSXB.cs (171KB) | OK — 115 .Text + 43 msg/log + 59 đồng bộ case + 45 giá trị + rename 7 hàm |
| S1–S3 | SendItem.cs (96KB) | OK — 57 .Text + 67 anchors + rename RocVatPham; fix 2 lỗi cú pháp dòng 402/956 |
| P1 | 石头属性调整.cs | OK — 24 anchors đồng bộ + 9 tooltip + rename |
| P1a | 职业参数调整.cs | **ROLLBACK rồi OK** — script regex fail làm hỏng file (20KB→674KB), user khôi phục bản gốc, chạy lại thành công |

Bài học lớn nhất của giai đoạn này (đã thành quy tắc 7 trong LEDGER):
**backup `.bak` trước mọi replace hàng loạt** + không ghi file khi regex/script có exception giữa chừng.

---

## [2026-08-30 ~04:00] Batch N1 — 游戏公告.cs (Quản lý thông báo game) — VIẾT LẠI TOÀN BỘ
- MỤC TIÊU: UI nâng cấp theo ledger mục 5 + sửa các bug SQL tiềm ẩn của form thông báo.
- ĐÃ SỬA:
  - UI hoàn toàn mới: ToolStrip trên (Làm mới | Thêm | Sửa | Xóa | Áp dụng lên server),
    SplitContainer giữa (ListBox danh sách trái — hiển thị "[ID] (Lloại) nội dung",
    GroupBox "Chi tiết thông báo" phải với ID/Loại/Nội dung + label gợi ý màu xám),
    StatusStrip đáy (Tổng: N thông báo + trạng thái realtime). Font Segoe UI 9,
    nền #F0F3F8, MinimumSize 660x380, ClientSize 784x402.
  - Xóa bỏ: button39-42 (Xem/Thêm/Xóa/Sửa cũ), dateTimePicker1 (không dùng, không lưu DB),
    textBox_1_TextChanged rỗng, method_0 (select toàn bảng mỗi thao tác).
  - Hàm mới: NapDanhSach() (đọc DB 1 lần + cache List<BanGhiThongBao>), KiemTraDuLieu()
    (validate ID/Loại số nguyên + nội dung không rỗng), tsbLamMoi/tsbThem/tsbSua/tsbXoa/tsbApDung_Click.
  - Form1.cs: thêm hàm static `ReloadThongBaoTuDB()` bọc `world.Set公告()` với null-check (comment VN).
- GIỮ NGUYÊN + LÝ DO:
  - Tên bảng TBL_XWWL_Gg + cột ID/txt/type: schema DB thật.
  - Tên class 游戏公告: Form1.cs 3304 tham chiếu `new 游戏公告()` (giữ theo quy tắc class name).
  - Các control cũ (listBox_0, textBox_0/1, textBox1, label116/117/118): giữ tên biến,
    tái dùng trong layout mới — không có ref ngoài form (đã grep toàn project).
- BUG ĐÃ SỬA (quan trọng —遗留 từ code gốc):
  1. SQL injection/vỡ lệnh: INSERT/UPDATE/DELETE ghép `textBox_1.Text` thẳng vào chuỗi SQL —
     nội dung chứa dấu `'` là vỡ lệnh (hoặc tệ hơn). → toàn bộ chuyển sang SqlParameter.
  2. Xóa sai dòng: `DELETE WHERE TXT='<textBox_1.Text>'` — điều kiện lấy từ Ô NHẬP chứ không phải
     dòng đang chọn; nếu GM đang sửa nội dung rồi bấm Xóa → xóa nhầm thông báo khác trùng nội dung.
     → giờ xóa theo ID của dòng chọn + MessageBox xác nhận.
  3. Sửa thiếu chuẩn: UPDATE WHERE txt=... AND TYPE=... (2 cột text) → giờ WHERE ID=@IDCu.
  4. Không feedback: ExeSqlCommand trả số dòng affected, code cũ bỏ qua kết quả → giờ check >0,
     báo thất bại rõ ràng.
  5. Mở form trống: phải bấm "Xem" mới có dữ liệu → giờ constructor gọi NapDanhSach() luôn.
- RỦI RO ĐÃ KIỂM:
  - grep `button39|button40|button41|button42|dateTimePicker1|method_0|textBox_1_TextChanged`
    sau khi viết xong → 0 kết quả (không còn code chết).
  - Đếm refs mới: toolStripChinh 14, splitChinh 23, grpChiTiet 23, statusChinh 13, NapDanhSach 6 — hợp lệ.
  - DBA.ExeSqlCommand(string, SqlParameter[], string) overload tồn tại (DBA.cs dòng 117) — đã đọc.
  - Set公告() gọi DBA.GetDBToDataTable("SELECT * FROM TBL_XWWL_Gg") — form chỉ ảnh hưởng DB,
    nạp lại qua world.Set公告() là chuẩn pipeline server (World.cs 6987).
- BUILD: Debug = Build succeeded, 0 Error(s), 1 Warning(s) (nuget net461 — có sẵn từ trước).
  LƯU Ý QUY TRÌNH: pipeline `Select-String 'Build succeeded'` cho exit code 1 do warnings lấn,
  phải dùng `Select-String ': error'` (ra rỗng = không lỗi) hoặc `Select-Object -Last 4` — đã ghi vào ledger.
- KẾT QUẢ: OK
- GHI CHÚ CHO NGƯỜI SAU:
  - `tssTrangThai.Spring = true` để label trạng thái dãn đều — khi thêm label nữa nhớ kiểm tra layout.
  - Backup 游戏公告.cs.bak (bản gốc trước khi viết lại) nằm cạnh file — xóa khi chắc chắn ổn (1 tuần+).
  - Nếu sau này muốn đổi cách hiển thị loại thông báo (type) thành tên gợi nhớ, chỉ nên làm Ở LỚP HIỂN THỊ
    (map 0/1/2 → tên) — tuyệt đối không đổi dữ liệu cột type trong DB.

## [2026-08-30 ~06:00] Batch G1-G7 — GMGJ.cs (Công cụ GM phiên bản mới) — VIỆT HÓA UI
- MỤC TIÊU: form GM lớn nhất còn sót tiếng Trung (173 `.Text` TQ) — Việt hóa toàn bộ phần hiển thị
  mà không đụng chuỗi logic (case/==) vì form này dùng combobox.Text để phân loại vật phẩm/thuộc tính đá.
- QUY TRÌNH: scan phân loại risky TRƯỚC (98 chuỗi nằm trong `case "..."` / `== "..."`) → chỉ dịch
  các chuỗi KHÔNG nằm trong nhóm đó, thay theo anchor `.Text = "..."` / `系统提示("..."` chính xác.
- ĐÃ SỬA (215 thay thế, 7 batch nhỏ, build verify sau mỗi batch):
  - G1 (41): tiêu đề form/tab/nhãn/nút chính — "在线GM工具"→"Công cụ GM trực tuyến",
    "物品修改/添加"→"Sửa / Thêm vật phẩm", "玩家名字:"→"Tên nhân vật:", "GM权限:"→"Quyền GM:",
    "第一~第四属性:"→"Thuộc tính 1~4:", "确定修改/发送/授权"→"Xác nhận sửa/gửi/cấp quyền"...
  - G2 (77): thông báo + hướng dẫn gán vào label `tishi` — nhóm lớn nhất là
    "刷取物品属性时玩家必须在线..." (25 chỗ) → "Khi nạp thuộc tính vật phẩm, người chơi phải đang online...",
    "变更职业的时候玩家必须在线..." (4), "玩家后台刷取职业修改成功" (13), lưu ý cường hóa tối đa 99,
    thứ tự nghề 1 Đao/2 Kiếm/..., "1是封号|0是解封号"→"1 = khóa tài khoản | 0 = mở khóa".
  - G3 (48): 24 nút tăng/giảm chỉ số (Tăng/Giảm công, thủ, võ phòng, HP, nội công, chính xác, né,
    lịch luyện, võ huân, xu, vàng, điểm) + 24 log kết quả tương ứng ("Đã tăng công thành công"...).
  - G4 (40): thông báo gửi vào game qua `系统提示(...)` — "Bạn được cộng công/thủ/HP...",
    "Bạn bị hệ thống giảm...", "Bạn bị hệ thống trừ...", 16 câu đổi nghề
    "Đã đổi nghề thành [Đao Khách/Kiếm Khách/Thương Khách/Cung Thủ/Y Sư/Thích Khách/Quyền Sư/Cầm Sư/
    Đông Lăng Thần Nữ/Lư Phong Lang/Mai Liễu Chân/Đàm Hoa Linh/Hàn Phi Quan], hãy thoát và vào lại game!",
    + điều kiện giới tính cho 2 nghề đặc biệt.
  - G5-G7 (27): log lỗi "给玩家刷装备出错"→"[GM] Lỗi gửi trang bị cho người chơi", 18 tiêu đề hộp thoại
    "GM提示"→"Thông báo GM", 5 "系统提示" (tham số tiêu đề)→"Hệ thống", "天的VIP！"→" ngày VIP!",
    format ngày "yyyy年MM月dd日 hh时mm分"→"dd/MM/yyyy HH:mm".
- GIỮ NGUYÊN + LÝ DO (grep chứng minh dùng trong so sánh logic):
  - 19 loại vật phẩm: 武器/衣服/护手/鞋子/内甲/项链/戒指/耳环/男女披风/门派战甲/石头类/技能书/气功书/
    幸运符/灵兽召唤符/灵宠召唤符/盒子箱子/礼包传书卷/召唤书碎片/宝珠装备/全部/其他
    → xuất hiện đồng thời ở `comboBox.Items` VÀ `case "..."`/`== "..."` (98 chỗ). Dịch 1 vế = vỡ phân loại.
  - 30+ tên thuộc tính đá (攻击增加, 防御增加, 命中率增加, 获得金钱%增加, 死亡损失经验减少%...):
    tương tự — vừa là item combobox vừa là case. Cùng họ với bug `TinhGiaTriThuocTinh` của RWSXB.
  - 无 (12), 不绑/绑定 (khóa item — `comboBox19.Text == "不绑"` dòng 636), 内/外/毒/风/火/水.
  - 宋体 / 新宋体 (57 chỗ): TÊN FONT hệ thống, không phải text hiển thị.
  - Tên hàm 系统提示, 检查玩家name...: API core server.
- RỦI RO ĐÃ KIỂM:
  - Trước mỗi batch: scan regex `(==|!=|case|Contains|IndexOf|StartsWith|Equals)\s*\(?\s*"...TQ..."`
    → danh sách 98 chuỗi risky, đối chiếu để loại khỏi map dịch.
  - Anchor thay thế luôn kèm ngữ cảnh (`.Text = "X"`, `系统提示("X"`) → không đụng chuỗi cùng nội dung
    ở vị trí logic. Ví dụ "无" chỉ bị bỏ qua hoàn toàn vì vừa là .Text vừa là item combobox.
  - Build Debug sau MỖI batch (G1→G7): đều 0 Error.
- BUILD: Debug = 0 Error; Release = 0 Error.
- KẾT QUẢ: OK — `.Text` TQ: 173 → 0; MessageBox TQ: 0; WriteLine TQ: 1 → 0.
- GHI CHÚ CHO NGƯỜI SAU:
  - Muốn Việt hóa 19 loại vật phẩm + 30 thuộc tính đá: phải sửa ĐỒNG THỜI cả `Items.AddRange` và
    mọi `case`/`==` tương ứng (đếm 98 chỗ) — hoặc tốt hơn: đổi sang so sánh theo `SelectedIndex`.
    Rủi ro cao, nên làm riêng 1 batch có backup + test tay từng nhóm.
  - "宋体"/"新宋体" là font, đừng đưa vào map dịch (dễ nhầm khi grep TQ).
  - Backup GMGJ.cs.bak nằm cạnh file.

## [2026-08-30 ~05:00] Batch N2 — BinIP.cs (Cài đặt chống CC) — NÂNG CẤP UI
- MỤC TIÊU: nâng cấp BinIP theo ledger mục 6 — grid cảnh báo màu + refresh realtime.
- ĐÃ SỬA:
  - listView2 thêm cột "Số" (columnHeader4, width 40) hiển thị số kết nối đồng thời cùng IP;
    chỉnh widths: ID 35, IP 110; size listView2 145→195 để đủ 3 cột.
  - ToMauCanhBao(): >=5 kết nối cùng IP → nền MistyRose/chữ Firebrick; >=3 → LemonChiffon/(156,101,0);
    còn lại trắng/đen. DemKetNoiTheoIp() đếm qua World.list.Values (NetState.ToString() = IP).
  - bind2() viết lại: BeginUpdate/EndUpdate + ToMauCanhBao + cập nhật tssKetNoi.
  - timerLamMoi (Interval 5000) + chkAutoRefresh ("Tự động làm mới (5 giây)") đáy groupBox1;
    BinIP_Load tự bật; CheckedChanged bật/tắt timer + log.
  - StatusStrip statusChinh: tssKetNoi ("Đang online: N kết nối") + tssLocIp (trạng thái).
  - Handler context menu an toàn + log: XoaToolStripMenuItem (IPAddress.TryParse, đếm daXoa),
    toolStripMenuItem1 Ngắt kết nối (int.TryParse, daNgat), toolStripMenuItem2 Khóa IP (daKhoa).
  - ClientSize 487x291 → 487x334 (chứa statusStrip).
- GIỮ NGUYÊN + LÝ DO:
  - Config.IniWriteValue key TQ ("开启快速连接", "封IP", "断开连接"...): key INI đang lưu bằng TQ
    — đổi là mất config cũ của GM (ghi key mới, đọc key cũ ra rỗng). CẤM.
  - World.ChanIP/SoKetNoiToiDa.../BipList + RxjhClass.AddBinIp: logic server, không đổi.
- RỦI RO ĐÃ KIỂM:
  - XUNG ĐỘT TÊN: namespace RxjhServer có class `Timer` riêng → `private Timer timerLamMoi` bind sai,
    build bắt CS1061/CS0029. Đã sửa thành `System.Windows.Forms.Timer`. Ghi vào CẤM ĐỔI.
  - NetState.ToString() trả CInfo.IpAddress (NetState.cs 153-156) — dùng làm key đếm IP.
  - IPAddress.TryParse / int.TryParse thay Parse → hết nguy cơ FormatException crash form.
- BUILD: Debug = 0 Error; Release = 0 Error.
- KẾT QUẢ: OK
- GHI CHÚ CHO NGƯỜI SAU:
  - Timer UI trong namespace RxjhServer PHẢI khai báo đủ System.Windows.Forms.Timer.
  - Đổi ngưỡng màu (3/5): sửa trong ToMauCanhBao() — 1 chỗ duy nhất.
  - Backup BinIP.cs.bak nằm cạnh file.

## [2026-08-30 ~03:00] Batch C1 — FormCreateCdk.cs (Tạo/Quản lý CDK)
- MỤC TIÊU: Việt hoá phần hiển thị còn lại của form CDK, không phá tra cứu SQL và không phá luồng đổi CDK trong game.
- ĐÃ SỬA (21 chuỗi):
  - `LayTenDanhHieu` (dòng ~252-259): 8 danh hiệu → Hán-Việt (Ngạo Thị Quần Hùng, Thế Bất Khả Đương, Cử Thế Vô Song, Hoành Hành Thiên Hạ, Tráng Chí Lăng Vân, Tung Hoành Thiên Hạ, Quân Lâm Thiên Hạ, Kiếm Chỉ Thương Khung).
  - `LayTenPhanKhu` (dòng ~355-362): `一区..八区` → `Khu 1..Khu 8`. **Key `"d1".."d8"` giữ nguyên.**
  - `TrangThaiSuDung` + 2 ternary ListView (dòng 135, 328): `已使用/未使用` → `Đã dùng/Chưa dùng`.
  - `cbbUsed.Items` (dòng 617-619): `全部/未使用/已使用` → `Tất cả/Chưa dùng/Đã dùng`.
  - `cbbCdkeyName.Items` (dòng 630): chỉ `全部` → `Tất cả`.
  - 5 MessageBox: lỗi tải mẫu CDK / tạo CDK / xem CDK chưa sử dụng / tra cứu lịch sử + thông báo kết quả ghi ("Ghi thành công N mã, thất bại N mã").
  - Chuỗi ghép hiển thị dòng 226 → `Danh hiệu: ... | Loại: ... | Mã thẻ: ... | Phân khu: ... | Trạng thái: ...`.
- GIỮ NGUYÊN + LÝ DO:
  - `动态称号`, `新人路费`, `新人礼包` trong `cbbCdkeyName`: dòng 298 ghép `cbbCdkeyName.Text` **trực tiếp vào SQL** (`AND 说明='...'`), và `Players.cs` 28762–28868 so sánh `row["说明"] == "动态称号"` khi người chơi nhập CDK. Dịch = vỡ cả tra cứu GM lẫn chức năng đổi CDK của người chơi.
  - Property `是否使用` (của `兑换码Class`): đã nằm trong CẤM ĐỔI từ trước.
  - Toàn bộ SQL: bảng `兑换记录`, cột `说明/时间/分区/FLD_CDK/玩家名字/称号/物品编号/元宝/IP地址/TrangThaiSuDung`.
- RỦI RO ĐÃ KIỂM:
  - grep `cbbUsed` → chỉ dùng `SelectedIndex` (dòng 292-294), không so sánh `.Text` ⇒ dịch items an toàn.
  - grep `cbbCdkeyName` → dùng `.Text` ghép SQL (dòng 298) ⇒ chỉ dịch được item "全部" (index 0, không bao giờ ghép vì `SelectedIndex != 0` mới ghép).
  - grep `LayTenDanhHieu|LayTenPhanKhu|TrangThaiSuDung(` toàn project → chỉ dùng trong FormCreateCdk, chỉ để hiển thị ⇒ dịch giá trị trả về an toàn.
  - grep `动态称号|新人路费|新人礼包` toàn project → phát hiện phụ thuộc ở Players.cs (quyết định GIỮ).
  - Backup: `FormCreateCdk.cs.bak` đã tạo trước khi sửa.
- BUILD: Debug = Build succeeded, 0 Error(s).
- KẾT QUẢ: OK
- GHI CHÚ CHO NGƯỜI SAU:
  - Muốn Việt hoá 3 loại CDK kia thì phải làm **đồng thời 3 nơi**: cbbCdkeyName items + dữ liệu cột `说明` trong bảng `兑换记录` + các so sánh trong `Players.cs`. Rủi ro cao, chỉ nên làm khi có backup DB.
  - Hoặc giải pháp an toàn hơn: giữ dữ liệu TQ, thêm 1 hàm map `LayTenLoaiCdk(说明)` chỉ để **hiển thị** tiếng Việt, còn `.Text` gửi SQL vẫn lấy từ `Tag` của combobox item.

## [2026-08-31] Batch G1 — Git baseline + điền log catch rỗng (136 chỗ, GS + LS)
- MỤC TIÊU: khiến lỗi runtime "tự tố giác" — mọi catch rỗng (ngoài 2 ngoại lệ có chủ đích) ghi
  1 dòng qua kênh 6 (BugLog) kèm nhãn [File.Method]; tạo lưới an toàn git trước khi sửa.
- ĐÃ SỬA:
  - Git: init repo RIÊNG tại V24_China (cách ly repo ngoài D:/V24 cu đang track bản copy khác);
    .gitignore loại DB/*.BAK(138MB)/bin/obj/.vs/logs/*.bak/*.etl/*.pcapng; baseline `f417324` (431 files).
  - Fill mẫu `catch (Exception exLog) { Form1.WriteLine(6, "[File.Method] " + exLog.Message); }`
    (LS dùng `loginServer.Form1.WriteLine`): Players.cs 67 (phiên trước) + batch1 50
    (讨伐战队伍类20/Wedding15/势力战6/PlayersBes9) + batch2 23 (Form1 8/RWSXB 15) +
    batch3+4 89 (GS 21 file 41 + LS 13 file 48) + batch5 15 (9 file sự kiện) = **136 chỗ**.
  - GIỮ NGUYÊN 2 catch rỗng `灵兽类.cs` (@1332 得到兽灵丹属性, @1422 GetFLD_KONGFUCodes):
    catch bảo vệ từng phần tử trong vòng lặp — log sẽ spam.
- SỰ CỐ + KHÔI PHỤC (đã ghi bài học vào LEDGER "LỖI ĐÃ GẶP"):
  - Lần 1: tạo script qua run_commands → escape `\"`/`\\r\\n` literal → code sai cú pháp.
  - Lần 2: replace literal bằng lệnh inline → cũng literal, verify dương tính giả (escape 2 tầng).
  - Lần 3 (script editor): SỬA ĐÚNG 4 file đích nhưng replace toàn cục literal `\r\n`/`\t`
    đụng thêm 8 file ngoài kế hoạch (logo.cs, GMGJ.cs, Form3, ItemInfo.Designer, 4 form điều chỉnh)
    — phá chuỗi C# `"\r\n"` gốc thành xuống dòng thật (CS1010).
  - Khôi phục: `git checkout --` 8 file về baseline; 4 file đích giữ nguyên (diff đúng ý đồ);
    build lại 0 Error. Từ batch 2 chuyển sang khối **inline 1 dòng** (không sinh ký tự điều khiển).
- RỦI RO ĐÃ KIỂM: sau từng batch — đếm empty-catch về 0 (trừ 2), đếm WriteLine(6) bằng số fill,
  đọc mẫu bằng mắt, `git diff` so baseline, build Debug GS + LS = **0 Error** (kênh 6 cần
  `World.AlWorldlog`; LS router kênh 6 → FileTxtLog2 đã đối chiếu).
- BUILD: Debug GS = 0 Error; Debug LS = 0 Error (Release chưa chạy phiên này).
- KẾT QUẢ: OK (commits: de811bf, 92da8a0, 2e40043, cb1388b)
- GHI CHÚ CHO NGƯỜI SAU:
  - Bật log: `World.AlWorldlog = true` (+ `jllog == 1` cho kênh 1–8) — nếu BugLog trống, kiểm 2 flag này trước.
  - Script PS có tên file TQ PHẢI có UTF-8 BOM, nếu không PS 5.1 đọc GBK → Test-Path sai (đã dính, 9 file MISS).
  - Mẫu inline 1 dòng ưu tiên cho lần sau; mỗi batch 1 commit để rollback nhanh.

## [2026-08-31] Batch G2 — Dọn .bak + Smoke test log + Batch W1..W7 (ParseIniSafe 483 chỗ World.cs)
- MỤC TIÊU: (a) chứng minh cơ chế log catch hoạt động thật trước khi tin nó; (b) dọn 57 file .bak;
  (c) loại nhóm crash lớn nhất: GM sửa config.ini sai số → int.Parse ném FormatException khi khởi động.
- ĐÃ SỬA:
  - **Smoke test log** (project console tạm NGOÀI repo, đã xóa): sao chép NGUYÊN VĂN logo.FileBugTxtLog
    + router Form1.WriteLine + catch-mẫu → chạy thật → `logs\BugLog_*.txt` ghi đúng
    `[File.Method] + exLog.Message` từ cả 2 đường (router trực tiếp + catch). KẾT LUẬN: 136 catch
    đã điền hoạt động. Log ghi cạnh exe chạy (BaseDirectory). LS kênh 6 = logs\同进在线_*.log (FileTxtLog2).
  - **.bak archive**: 44 (GS) + 13 (LS) file → `_bak_archive/` (gitignore riêng; xóa hẳn sau 1-2 tuần chạy ổn).
  - **ParseIniSafe** (World.cs, commit 756a2be): helper static mới
    `public static int ParseIniSafe(string value, string keyName, int fallback)` — TryParse,
    fail = trả fallback + `Form1.WriteLine(6, "[World.ParseIniSafe] Key INI ...")` kèm tên key.
    483/483 chỗ `int.Parse(Config.IniReadValue(...))` chuyển sang helper, chia 6 mẫu:
    W1=149 (Length==0 ? var : Parse) · W2=263 (gán trực tiếp) · W3=50 (!=0 ? Parse : lit)
    · W6=7 (!(=="") ? Parse : lit) · W7=13 (=="" ? var : Parse) · W4=1 (Language_Charset, fallback 1252).
    Điều kiện rỗng giữ NGUYÊN (hành vi khi key trống không đổi); fallback = chính biến (giữ giá trị
    mặc định field) hoặc literal gốc của từng dòng.
- GIỮ NGUYÊN + LÝ DO: chỉ phần Parse bị bọc — cấu trúc ternary/điều kiện/branch logic giữ nguyên;
  không đụng int.Parse ở nơi khác (Players.cs... — làm từng pattern riêng).
- RỦI RO ĐÃ KIỂM:
  - Quy trình script: dry-run preview TRƯỚC trên buffer → đếm match từng mẫu → Compare-Object dòng:
    483 dòng cũ ↔ 491 dòng mới (483 transform + 8 helper) — không dòng nào đụng ngoài kế hoạch → mới Apply.
  - Lỗi phát hiện qua build: 149 dòng W1 thiếu 1 ngoặc đóng (CS1026) → script fix riêng (regex dòng),
    preview đúng → apply → build lại.
  - BUILD CUỐI: Debug GS 0 Error · Release GS 0 Error · Debug LS 0 Error.
  - Kết quả verify dương tính giả trong cùng 1 lệnh shell (lệnh sau chạy trước lệnh trước do không
    đảm bảo tuần tự) — mọi verify QUAN TRỌNG phải chạy lệnh độc lập.
- KẾT QUẢ: OK (commit 756a2be)
- GHI CHÚ CHO NGƯỜI SAU:
  - Thêm key INI mới: dùng ngay `ParseIniSafe(Config.IniReadValue("GameServer", "Key"), "Key", <default>)`.
  - Nếu BugLog thấy `[World.ParseIniSafe]` → config.ini có key sai số — GM sửa theo tên key in trong log.
  - int.Parse còn lại ~1.604 chỗ (Players 790, RWSXB 103, HPHCreateItem 75...): làm từng pattern,
    mỗi pattern dry-run + build + commit riêng — KHÔNG gộp nhiều pattern một lượt.

## [2026-09-02] Batch C01 — Encoder CP936 có phạm vi cho text game

- SỬA: thêm `RxjhServer.Network/GameProtocolEncoding.cs`; `WriteName` và frame
  `0x0011` dùng byte CP936, thêm `WriteGameString` cho item web shop. Giữ
  `WriteString` generic để không đổi các packet chưa được xác định.
- VERIFY: Debug GS build 0 error; packet `0x0011` runtime dài 3491 byte, chuỗi
  tên test `B0 A2 BA C0` ở offset 13; client log đã tải map và có 1 nhân vật.
- GIỚI HẠN: client vẫn ghi `Name = ����`, nên batch chỉ PARTIAL; chưa đổi DB.

## [2026-09-02] Batch C02 — Alias map theo FLD_MID

- SỬA: `MapAliasResolver.cs`, `MapAliases.ini`, hook nạp sau `World.Maplist`,
  `!move`/`!移动` resolve alias trước logic cũ; project copy INI vào output.
- VERIFY: query read-only xác nhận đủ 15 FLD_MID; GS log ghi nạp 15 alias; Debug
  GS build 0 error.
- GIỚI HẠN: chưa có capture chat chứng minh `!move` teleport; không đổi
  `TBL_XWWL_MAP.FLD_NAME`.

## [2026-09-02] Batch C03 — Alias lệnh nhanh ASCII

- SỬA: thêm `!info`, `!status`, `!dance`, `!bow`, `!bend`; lệnh Trung Quốc cũ
  giữ nguyên; `!help` hiển thị nhóm lệnh ASCII.
- VERIFY: Debug GS build 0 error; kiểm tra tĩnh đúng các nhánh parser.
- GIỚI HẠN: runtime chat chưa capture được, không tự chạy lệnh xóa item/vàng/
  nhiệm vụ.

## [2026-09-02] Batch C04 — Công tắc IP loopback chỉ cho test local

- SỬA: `World.cs` thêm `Cho Phép IP Local Khi Test`, source default `0`;
  `Players.cs` chỉ bỏ khóa IP khi login IP là loopback và key runtime = 1;
  phép so sánh IP chống null/chuỗi ngắn.
- VERIFY: LS/GS đã chạy; LS mở 1303/1445, GS mở 1991/9911/9001; client đi tới
  map. Runtime Debug config test đang để `=1`; Release/production phải để 0.
- GIỚI HẠN: chưa có dòng `[Security]` của character login hoàn tất, chưa đánh
  dấu full pass; không sửa FLD_LOCK và không giả packet ổ khóa.

## [2026-09-02] C06 — Kiểm kê item data read-only

- VERIFY: `PublicDB.TBL_XWWL_ITEM` 12.094 dòng, 5 tên và 974 mô tả có `?`;
  `bbg.ITEMSELL` 165 dòng, 0 tên và 1 mô tả có `?`.
- KẾT LUẬN: dấu `?` trong SQL là mất dữ liệu, không thể sửa bằng encoding.
  Chi tiết query và điều kiện phục hồi nằm ở `ITEM_DATA_AUDIT.md`.
- TRẠNG THÁI: ANALYZED/WAITING-CLEAN-DUMP; chưa ghi DB.

## [2026-09-02] Verification gate — build và output bàn giao

- VERIFY: `GS/RxjhServer.sln` Debug/Release và `LS/loginServer.sln` Debug/Release
  đều `Build succeeded`, `0 Error`.
- OUTPUT: Debug/Release GS đều có `RxjhServer.exe` và `MapAliases.ini`; Debug/Release
  LS đều có `loginServer.exe`.
- RUNTIME: phiên test đã dừng đúng GS/client/launcher PID do phiên này khởi động;
  LoginServer không bị dừng. Không có DB write trong verification gate.
- GIỚI HẠN: build pass không chứng minh C01/C02/C03/C04 đã nghiệm thu UI; C05 đã
  phân tích nguyên nhân nhưng chưa có fallback UI; C06 cần clean dump. Không đánh
  dấu các hạng mục này FULL PASS.

## [2026-09-02] C07 — Native capture buffer và trace đầy đủ

- SỬA: `tools/ygame_launcher.py` giữ buffer theo session quanh marker `0x8064`,
  xử lý TCP split, trace cả phần byte forward trước marker và rewrite port GS proxy.
- VERIFY: `python -m py_compile tools\\ygame_launcher.py` PASS; run4 ghi đủ
  `[native LS→C] 0x8001` và `0x8017` vào `runtime_capture_20260902_run4.log`.
- GIỚI HẠN: chưa tạo được `0x800C` trong run4 vì click tự động bị giới hạn bởi
  integrity của client; cần người dùng bấm server/kênh. Chưa gọi C07 FULL PASS.

## [2026-09-02] C07 verification follow-up — native capture đạt PASS

- VERIFY: `runtime_capture_20260902_run4.log` có đủ `0x8001`, `0x8017`, `0x800C`,
  rewrite `0x8064` từ `127.0.0.1:1991` sang `127.0.0.1:13140`, kết nối GS proxy,
  client `0x1606` và server frame `0x0011` dài 3491 byte.
- KẾT QUẢ: C07 PASS theo tiêu chí capture. Không còn thiếu đường GS trong phiên
  native; giới hạn click của client integrity được tách riêng khỏi capture.

## [2026-09-02] Runtime gameplay verification — client đã vào map thật

- PHIÊN ĐÃ KIỂM TRA: client PID `100452`; LS PID `443104`; GS PID `386588`;
  launcher PID `361688`. Các tiến trình còn sống/phản hồi khi kết thúc phiên.
- CHUỖI THỰC TẾ: client nhận server list, gửi `0x800C`, nhận `0x8064` đã được
  rewrite từ `127.0.0.1:1991` sang `127.0.0.1:13140`, nối GS proxy, nhận frame
  `0x0011` 3491 byte, chọn nhân vật và tải thành công map `26100`.
- GS log xác nhận `人物登陆[001100]-[阿豪]`; raw capture có lưu lượng gameplay
  hai chiều tiếp tục sau handshake, gồm các nhóm lệnh `0x00B0`, `0x0211`,
  `0x0512`, `0x0069`, `0x0076` và các frame liên quan. Đây là bằng chứng
  network/game session đã hoạt động, không chỉ là kết nối TCP.
- CLIENT SIDE C01: vẫn PARTIAL. `log_100452.txt` ghi `Char_Count = 1` nhưng tên
  là `����`; sau khi tải map có `Index not found` và `safe_sprintf` index `2076`.
  Cần điều tra bảng string/resource và cách client đọc code page; chưa được
  quy lỗi cho packet login hoặc sửa DB mù.
- QUICK COMMAND C02/C03: đường chat đã được xác nhận. Client gửi 3 frame `0x0008`
  có text ASCII quan sát được (`al acb`, `ajfjfj` và một chuỗi test), GS trả
  các frame `0x0066` tương ứng. Không thấy prefix lệnh hỗ trợ trong payload hex,
  nên chat đã hoạt động nhưng từng lệnh nhanh vẫn chưa nghiệm thu.
- LOCK/ITEM C05/C06: C05 đã xác định mismatch UI nhưng chưa bắt được đường mở
  khóa thay thế; item C06 có `?` trong DB vẫn phải coi là mất dữ liệu cho tới khi
  có clean dump cùng version.
- LỖI GS MỚI C08: `错误日志_2026_09_02.log` ghi khoảng 940 lần lỗi
  `Invalid object name 'TBL_ADDCASH'` với câu truy vấn cộng Cash theo account.
  Nguồn gọi là `RxjhServer/World.cs`; đây là lỗi schema Cash/VIP độc lập với
  việc login/map. Chưa tạo bảng vì chưa có schema chuẩn để tránh phá tương thích.
- C05 đã xác định nguyên nhân UI: tại `Players.cs:37824`, nhánh IP đăng nhập
  khác IP đăng ký đặt `DatabaseBiKhoaDoHack=true` và gửi thông báo yêu cầu
  “点击百宝阁红色锁图标解锁” (bấm biểu tượng khóa đỏ trong Bách Bảo Các). Client
  đang dùng không có nút này trên HUD/màn hình hiện tại. Đây là mismatch giữa
  server message và client UI, không phải người dùng bấm sai.
- Cần phân biệt với `FLD_LOCK` của tài khoản và opcode `222 (0x00DE)` của khóa
  trang bị. Runtime Debug hiện có `Cho Phép IP Local Khi Test=1`, nên nhánh local
  đã đặt `DatabaseBiKhoaDoHack=false`; không cần tạo packet giả để hiện ổ khóa.
- KẾT LUẬN PHIÊN: đường login và vào game đã PASS thực tế; các lỗi còn lại là
  hiển thị tên/resource, nghiệm thu command/lock/item, và schema Cash.
- BẰNG CHỨNG: `tools/runtime_capture_20260902_run4.log`,
  `D:\V24 cu\YulgangOnline\Client\log_100452.txt`, log login/error của GS ngày
  `2026_09_02`.

## [2026-09-02] C05 implementation — fallback mã an toàn cho client không có ổ khóa

- ĐÃ SỬA: `GS/RxjhServer/Players.cs`, hàm `其他()` quanh `Players.cs:37824`.
  Hai nhánh phát hiện IP bất thường không còn hướng người chơi tới ổ khóa đỏ
  trong Bách Bảo Các; chúng gọi dialog mã an toàn hiện hữu bằng
  `发送安全码消息(13)`.
- BẢO TOÀN AN TOÀN: không tắt kiểm tra IP và không xóa `DatabaseBiKhoaDoHack`
  trước khi xác thực. Với mã đúng, handler operation 13 hiện có sẽ xóa trạng
  thái khóa; với mã sai hoặc chưa nhập, tài khoản vẫn bị giữ ở trạng thái bảo vệ.
- BUILD: sau khi dừng GS cũ đang khóa file, Debug build PASS `0 Error`; Release
  build trước đó cũng PASS `0 Error`. GS mới đã chạy bằng
  `GS/bin/Debug/net461/RxjhServer.exe`, PID `171900`, port `1991` listen.
- GIỚI HẠN XÁC MINH: chưa cố tình tắt `Cho Phép IP Local Khi Test=1` để giả lập
  lệch IP trong phiên đang chạy. Vì vậy code path fallback đã được build và nạp,
  nhưng chưa đánh dấu FULL PASS cho tới khi có một phiên capture nhánh lệch IP
  và mã an toàn đúng/sai.
- KHÔNG ĐỤNG: DB, `FLD_LOCK`, packet khóa trang bị `0x00DE`, client binary và
  schema `TBL_ADDCASH` chưa bị thay đổi trong batch này.

## [2026-09-02] C01/C03 follow-up — tên nhân vật và lệnh Việt hóa

- DB AUDIT: `rxjhgame.dbo.TBL_XWWL_Char.FLD_NAME` là `varchar(50)`. Account
  `001100` chỉ có bản ghi `index 0`, tên cũ `阿豪`, dài 4 byte và không chứa `?`.
  Đã đổi có điều kiện đúng bản ghi này thành `AnhHao`, dài 6 byte. Không sửa
  bất kỳ trường nào đã chứa `?`.
- RUNTIME PASS cho trường tên test: capture
  `tools/runtime_capture_20260902_093501.log` ghi GS→client `0x0011` dài 3491
  byte với `41 6e 68 48 61 6f`; `Client/log_319156.txt` ghi
  `Char_Count = 1, Name = AnhHao`; client tiếp tục tải map `26100`.
- KẾT LUẬN ENCODING: cột `varchar` không phải nguyên nhân duy nhất; với dữ liệu
  Chinese còn nguyên, encoder CP936 hiện gửi đúng. Các dòng `?` trong
  `PublicDB.dbo.TBL_XWWL_ITEM` vẫn được giữ nguyên; kiểm kê hiện có 5 tên và
  974 mô tả chứa `?`, còn 12089 tên không chứa `?` cần capture packet shop/item
  riêng trước khi dịch hoặc sửa tiếp.
- COMMAND LOCALIZATION: `Players.cs` thêm lớp alias lệnh Việt không dấu, giữ
  lệnh Trung cũ để tương thích. Đã bao phủ help/thông tin/trạng thái, chuyển map,
  chuyển nghề, đổi giới tính/chính-tà, điểm danh, cửa hàng, dọn đồ, biểu cảm,
  đổi kênh, oẳn tù tì và đặt cược; có chuyển đổi tham số về giá trị nội bộ cũ.
  `!thongtin` và `!trangthai` trả nhãn ASCII tiếng Việt.
- BUILD: Debug/Release `0 Error`, 133 warning legacy; `python -m py_compile`
  PASS. Runtime từng alias lệnh chưa FULL PASS vì chưa gửi từng lệnh trong game.


