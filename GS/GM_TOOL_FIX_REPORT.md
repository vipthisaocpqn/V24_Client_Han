# Báo cáo chi tiết — GM Tool Add Item: các việc đã làm và đã fix xong

- Project: V24 China / RxjhServer GS
- Phạm vi: `HPHCreateItem` (Tool Add Item GM), `ItemInfo`, `ItemStorageResolver`, `GMAddItemMaintenanceForm`, `Players.cs`, `PlayersBes.cs`
- Cập nhật: 2026-09-04 — bổ sung round-7 (3 bug user test: item tạo ra bị khóa, trang sức 0 thuộc tính, UI không realtime khi di chuyển item); mọi kết luận đều đối chứng số liệu từ DB thật (63.282 item quét, 222 item khóa, 231 trang sức có m0) trước khi sửa.
- Fix hệ thống trước đó (stride 92B họ 0x0071, 0x00A0 compact, move túi phụ) nằm ngoài phạm vi báo cáo này — xem `GM_TOOL_ADD_ITEM_ARCHITECTURE.md` mục lịch sử.

---

## 0. Mục lục theo vòng sửa

| Vòng | Commit | Nội dung chính |
|---|---|---|
| 1–2 | `0712e71d`, `899ca6dd` | Lưu DB sau add; slot finder đúng vùng túi; crash IndexOutOfRange ô túi; encode nguyên tố chuẩn |
| 3 | `7c32a802` | 9 nút Designer chưa nối event; mapping kho chuẩn hóa; refresh đúng kho; dọn log |
| 4 | `efe619b2` | UI: 3 nút xuống dưới túi phụ, grid tìm kiếm cách grid pill 10px; chuẩn hóa chuỗi refresh 11 nút SET |
| 5 | `c9e95a79` | HSD item (sai thứ tự đối số overload); trang sức 0 stat; Bảo trì nhân vật; copy ID item |
| 6 | `79c0960a` | Tiền realtime khi +/– vàng; 2 ô tiền kho hiển thị lại; chế độ OFFLINE sửa nhân vật không online |
| 7 | (round này) | **Sai offset 四神之力 → item Tứ Linh bị khóa vĩnh viễn**; trang sức encode sai 强类型 theo RESIDE2; UI không vẽ lại trang bị đang mặc + 4 grid kho mở rộng; 5 call add thiếu tham số TuLinh; sửa dữ liệu 2 item khóa oan trong DB |

---

## 1. Tóm tắt điều hành

Tool Add Item trước đây hỏng vì các nhóm lỗi đan xen, khiến triệu chứng trông như ngẫu nhiên ("cái cộng được cái không"):

1. **Event chưa nối** (round 3): 9 nút có handler trong `.cs` nhưng Designer không gắn `Click` → bấm không phản ứng.
2. **Mapping kho phân tán và sai loại** (round 3): mỗi nơi một công thức, kết quả mở/xóa/refresh nhầm kho.
3. **Chuỗi cập nhật nhân vật thiếu từng đoạn** (round 4): handler nào gọi đủ `更新人物数据` thì client thấy ngay, handler nào chỉ lưu DB thì phải relog.
4. **Đường nạp pill và grid tìm kiếm dùng chung một DataGridView** (round 3).
5. **Sai thứ tự đối số khi gọi overload nhiều tham số** (round 5): triệu chứng hiện ở field khác hẳn (thời hạn/绑定/四神之力) nên rất khó liên kết.

---

## 2. Chi tiết từng fix

### 2.1 Nối event 9 nút bị treo (nguyên nhân lớn nhất)

Quét `HPHCreateItem.Designer.cs`: 27 `Button`, chỉ 17 có `Click`. Đã nối:

| Nút | Text | Handler | Ghi chú bổ sung khi nối |
|---|---|---|---|
| `TrangBiPhu` | Trang Bị Phụ | `TrangBiPhu_Click` | — |
| `TrangBiDoThan` | Thần | `TrangBiDoThan_Click` | — |
| `button4` | Túi đồ | `Button4_Click` | — |
| `button_NhiemVu` | Nhiệm Vụ | `Button_NhiemVu_Click` | — |
| `button1` | Reload | `Button1_Click_1` | — |
| `button_Tai_Lai_Name_User` | Load | `Button_Tai_Lai_Name_User_Click` | — |
| `button2` | Kick ra | `Button2_Click` | + hộp xác nhận Yes/No + guard null player |
| `button3` | Khóa TK | `Button3_Click` | + hộp xác nhận (cảnh báo FLD_ZT=9999999 khóa đăng nhập) |
| `cbType` | combo loại item | `CbType_SelectedIndexChanged` | nối ở round trước |

Kick/Khóa TK là thao tác phá hủy (đóng socket, UPDATE TBL_ACCOUNT) nên bắt buộc xác nhận trước khi nối. Còn `btnVipSetting` (không có handler) và `btnVipDelete` (stub) chưa xử — cần yêu cầu nghiệp vụ cụ thể.

### 2.2 Panel thuộc tính ẩn khi chọn Vũ khí/Trang bị

Nguyên nhân dây chuyền: `FrmCreateItem_Load` tắt `grbTTCH`; chỉ `CbType_SelectedIndexChanged` bật lại; event này trước đó KHÔNG được nối → panel không bao giờ bật. Sau khi nối lộ 2 lỗi trong chính handler:

- Nhánh `default` (NONE = đường add item thường) khóa `tbIDItem` + `groupAddLevel` → không nhập được ID item ngay khi mở form. Fix: `tbIDItem` luôn mở; `groupAddLevel` do checkbox STOP SET MEM quản lý.
- Thiếu `case 3` ("Trang bị như trong database") → rơi vào `default`. Đã thêm.

### 2.3 Tìm kiếm toàn kho — tách grid + đúungs loại kho

- Trước: kết quả tìm kiếm gán vào chính `grvData` (grid danh sách pill) → hai danh sách giành nhau một grid.
- Trước: `GrvData_CellClick` suy `LoaiKho` từ **tên hiển thị tiếng Việt**; nhánh `"Kho灵兽"` trả 9 (kho pet) thay vì 14 (kho linh thú) → mở và xóa sai kho.
- Fix: grid riêng `dgvSearch` (tạo trong constructor); `DataTable` mang cột ẩn `LoaiKho` điền bằng hằng số `ItemStorageResolver`; quét đủ 12 kho (thêm Đồ thần; sửa "Túi đồ" từ type 1 sang `Inventory`).

### 2.4 Danh sách pill — đường nạp duy nhất

- `ReloadPillList()`: xóa `ListPILL`/`DanhSachPill` → `LoadData()` → **gán lại `grvData.DataSource`** (gán `null` rồi gán list mới — trước đây thiếu đúng bước này nên grid rỗng dù dữ liệu đã nạp).
- Gọi ở 3 điểm: mở/Load nhân vật, LinkLabel "Danh Sách ID Pill", sau khi gỡ pill.
- Điều kiện kỹ thuật để binding hiển thị: `grvData.VirtualMode = false`, `AutoGenerateColumns = true` (Designer); `HamTaoDanhSachPill()` dọn 50 PictureBox cũ trước khi tạo lại (không chồng icon khi refresh nhiều lần).
- Search không thể ghi đè grid pill nữa (2.3).

### 2.5 Thời hạn item (HSD)

- Thêm checkbox `Vĩnh viễn` (mặc định bật, đã nối `CheckedChanged` trong Designer — kiểm tra wiring sau đợt 9 nút treo).
- Tick: `txtHSD` khóa + `hsd = -1` (không thời hạn). Bỏ tick: bắt buộc nhập số ngày > 0 (`ValidateText`).
- Trước đây `txtHSD.Text = "0"` nghĩa là "0 ngày" — mơ hồ; giờ ngữ nghĩa rõ: tick = vĩnh viễn, bỏ tick = N ngày.

### 2.6 Xóa item thật sự (trước đây báo thành công nhưng không xóa)

- `ItemInfo.btnDelete_Click` đi qua `ItemStorageResolver.Clear`: ghi zero `物品_byte` đúng mảng theo loại kho → refresh đúng kho → `LuuDuLieuNhanVat()` lưu DB.
- Túi nhiệm vụ dùng API riêng `ClearQuest` (dữ liệu là `LoaiVatPhamNhiemVu[]`).
- Mọi nhánh cũ (ghi thẳng từng mảng) giữ làm fallback; nhánh xóa túi nhân vật trước đây gọi `制造RemoveItem` (đường packet, có副作用 trừ tiền/trang bị) đã bỏ.

### 2.7 Refresh đúng kho sau khóa / ghi đè thuộc tính

Hai switch refresh (`btnKhoa_Click`, `btnApply_Click`) gom về `ItemStorageResolver.Refresh(Player, LoaiKho)`. Switch trong `btnApply` còn mapping cũ (`case 3` = kho chung) nên trước đây sửa thuộc tính item trong **túi nhân vật** lại refresh **kho chung** → client không thấy thay đổi.

### 2.8 MAGIC0 khi ghi đè thuộc tính

`(magic0/100)*100 + CH` giữ nguyên (đúng cho cả format thường 8 số và nguyên tố 10 số vì 2 chữ số cuối luôn là cường hóa). Nhánh fallback khi `MAGIC0 = 0` trước đây luôn dùng prefix vũ khí `10000000`; nay chọn theo `FLD_RESIDE2 == 1` → giáp `20000000`.

### 2.9 Thuộc tính nguyên tố KHÔNG cộng khi add (round 2, recap)

Công thức cũ tạo ra chữ số `强类型@idx2 = '0'` → parser `得到强化` case 10-digit break cả 2 nhánh → 0 stat. Format chuẩn đối chiếu item thật trong DB (slot 16, m0=1010001912, vũ khí Hỏa stage 10 CH 12): `"10" + 强类型(1 vk/2 giáp theo FLD_RESIDE2) + "000" + nguyên tố + (stage-1) + CH(D2)`. Các nhánh add giờ REPLACE magic0 bằng chuỗi này thay vì cộng 2 format lệch.

### 2.10 Bảng nút ↔ ô nhập nhóm "Dừng set chi số" (STOP SET MEM)

| Nút | Ô nhập | Field server | Lưu DB |
|---|---|---|---|
| Level | `textBoxAddLevel` | `Player_Level` | có |
| Vàng | `textBoxAddDonate` | `Player_Money` | có |
| @ | `textBox_addCash` | `FLD_RXPIONT` | `LuuDuLieuCash` |
| @X | `textBox_addCashX` | `FLD_RXPIONTX` | `LuuDuLieuCash` |
| Coin | `textBox_addCoin` | `FLD_Coin` | `LuuDuLieuCash` |
| ATK | `textBox_add_ATK` | `TanCong_Them_ChuyenSinh` | `FLD_ADD_AT` |
| DEF | `textBox_add_DEF` | `PhongNgu_Them_ChuyenSinh` | `FLD_ADD_DF` |
| HP | `textBox_add_HP` | `SinhMenh_Them_ChuyenSinh` | `FLD_ADD_HP` |
| MP | `textBox_add_MP` | `NhanVatThemToiDa_MP` | **không có cột** |
| VH | `textBox_add_VH` | `Player_WuXun` | có |

Lỗi "điền Vàng lại lấy số của @" đã hết: nút Vàng đọc đúng `textBoxAddDonate` (tên biến gây nhầm nhưng theo toạ độ đây là ô cạnh nút Vàng).

### 2.11 MP — không bền vững, đã ghi rõ thay vì sửa mù

`TBL_XWWL_CHAR` chỉ có `FLD_ADD_AT/DF/HP` (lưu qua `@addat/@adddf/@addhp` của SP `XWWL_UPDATE_USER_DATA_NEW`), **không có** `FLD_ADD_MP`. `NhanVatThemToiDa_MP` là buff nội công runtime, reset 0 khi load nhân vật; GMGJ dùng đúng field này. Muốn bền vững phải `ALTER TABLE` + sửa SP (thay đổi schema DB đang chạy — không tự ý làm). Nút MP set runtime + MessageBox nói rõ mất khi relog. 5 bước triển khai ghi ở mục 16.3 `GM_TOOL_ADD_ITEM_ARCHITECTURE.md`.

### 2.12 Getter & crash

- `GetItemLevel`/`GetItemTheLuc`: dùng tham số `type` thay vì hard-code 11; guard null `ItmeClass` (item ID không có trong DB trước đây nổ NullReferenceException khi bấm ô).
- Bỏ 6 nhánh `else if (type == 11)` chết; `GetKhoa` fallback qua resolver cho kho mở rộng.
- Crash IndexOutOfRange khi bấm ô túi từ ô 15 (round 2): Tag ô túi = i+100 → index 0..95 gọi type 1 = `TrangBiOHoTro[15 ô]` → nay gọi đúng `Inventory` (TuiOTrangBi 96 ô).

### 2.13 Trang "Thần" của silhouette đọc sai mảng

`LoadInventor` gọi `LoadItem(i, 2)` — type 2 là alias `TrangBiOHoTro` → trang Thần chỉ lặp 6 ô đầu của trang Trang Bị Phụ. Nay trang 2 đọc `TrangBiONgoc` (type 10); `HienThiInfo` map cùng type → hiển thị và dialog trùng ô.

### 2.14 Kiến trúc mới đưa vào

- `ItemStorageResolver.cs`: mapping kho duy nhất (0=đồ mặc, 1=đồ phụ, 3=túi, 4=kho riêng, 5=kho chung, 8/9=pet, 10=đồ thần, 11-14=kho mở rộng) + `Get/Clear/Refresh`.
- `GMAddItemMaintenanceForm.cs`: dọn túi/trang bị/nhiệm vụ/trạng thái/võ công/khí công/thuốc (mở từ nút "Bảo trì nhân vật").
- `GM_TOOL_ADD_ITEM_ARCHITECTURE.md`: báo cáo đầy đủ nguyên nhân gốc + lộ trình.

### 2.15 Dọn dẹp server

Bỏ 25 dòng log chẩn đoán đã hết việc trong `Players.cs`: `[MOVE-ENTRY]`, `[MOVE-DBG]` (chốt lỗi chặn move vào túi phụ), `[NPC-buy]` (chốt BUG-C mua NPC).

---

## 3. Round 4 — UI + Stop Set Mem (commit `efe619b2`)

### 3.1 Di chuyển 3 nút khỏi vùng icon pill

Ba nút Gỡ pill đã dùng / Trừ vàng / Bảo trì nhân vật nằm ở y=490/520 vùng bên phải, đè lên khu icon pill (x 1160-1391, y 516-726). Đã dồn xuống hàng trống dưới vùng túi phụ — y=690, x=262/398/534 — sau khi quét toàn bộ toạ độ tabOne xác nhận vùng đó trống.

### 3.2 Grid tìm kiếm cách danh sách pill 10px

`dgvSearch` hạ từ y=630 xuống y=673 — grid pill (`grvData`) kết thúc y=663, đúng khoảng trống 10px theo yêu cầu; hai grid vẫn cạnh nhau theo chiều ngang, không chồng lấn gì khác.

### 3.3 Chuẩn hóa chuỗi refresh 11 nút SET (Stop Set Mem)

Nguyên nhân "không load ngay, cái được cái không": **mỗi nút gọi một tổ hợp refresh khác nhau** — nút có `更新人物数据` thì client thấy ngay, nút thiếu thì chỉ lưu DB, phải relog. Sửa cụ thể từng nút:

- **ATK/DEF/HP**: sai thứ tự — `更新HP_MP_SP` chạy trước `UpdateSkillsAndStatus`. Chuẩn: set field → `UpdateSkillsAndStatus` → `更新HP_MP_SP` → `更新人物数据` → `LuuDuLieuNhanVat` → `系统提示` (người chơi nhận thông báo trong game).
- **Võ Huân**: thiếu cả `LuuDuLieuNhanVat` (mất khi relog) lẫn `UpdateSkillsAndStatus` (Võ Huân ảnh hưởng giai đoạn võ công). Bổ sung đủ.
- **@ / @X / Coin**: gửi thông báo số dư *trước* `更新人物数据` (client có thể nhận số cũ) và thiếu `LuuDuLieuNhanVat`. Sửa: `LuuDuLieuCash` → `更新人物数据` → `LuuDuLieuNhanVat` → rồi mới thông báo.
- **MP**: bỏ `初始化装备篮包裹` vô nghĩa; giữ chuỗi còn lại.
- **Level**: `初始化装备篮包裹` bị gọi 2 lần liên tiếp — bỏ 1.
- **Vàng cộng/trừ**: đã đúng sẵn (`UpdateMoneyAndWeight` + `LuuDuLieuNhanVat`).

---

## 4. Round 5 — 4 bug do runtime test phát hiện (commit `c9e95a79`)

### 4.1 Item có thuộc tính luôn dính hạn sử dụng dù chọn Vĩnh viễn

**Cách tìm ra**: dump từ DB item user vừa add 19:47 (slot 23): `m0=1010001810` (vũ khí nguyên tố CH10), `kssj=19:47:48`, `jssj=19:47:48 + 2 ngày`. User chọn Tứ Linh thứ 2 → hạn đúng 2 ngày → hệ số 1:1, không phải trùng hợp.

**Nguyên nhân gốc**: hàm add có hai overload. Bản 14 tham số chèn `四神之力` vào giữa `进化` và `绑定`:

```
(..., 初级附魂, 中级附魂, 进化, 四神之力, 绑定, 使用天数)
```

Tool truyền `(..., vintLock, hsd, TuLinh)` — cả ba chui vào ô sai:

| Tham số server | Nhận được | Hệ quả |
|---|---|---|
| 四神之力 | vintLock (cờ khóa) | giá trị Tứ Linh thật bị bỏ |
| 绑定 (khóa) | hsd (-1 Vĩnh viễn) | tick Vĩnh viễn làm item bị đánh dấu khóa |
| 使用天数 (HSD) | **TuLinh** | chọn Tứ Linh N → item hạn N ngày |

Vì C# không bắt lỗi (cùng kiểu int), triệu chứng hiện ở field khác hẳn vị trí code. Đây cũng là lý do "chỉ cường hóa thì không dính hạn" — nhánh đó TuLinh=0.

**Fix**: đổi 13 call thành `(..., TuLinh, vintLock, hsd)`; 2 call nhánh pet Heaven (case 9) sai kiểu khác (dùng 13 tham số, mất vintLock/hsd) cũng sửa về đúng overload 13 tham số `(..., vintLock, hsd)`.

**Cách phòng tránh sau này**: khi gọi hàm server có nhiều tham số int liên tiếp, đối chiếu từng vị trí với signature; item thật trong DB (slot + m0 + kssj/jssj) là bằng chứng chốt nhanh nhất.

### 4.2 Cường hóa trang sức không cộng thuộc tính

**Cách tìm ra**: combo "Khuyên" dùng mã `300000` → mã hóa thành 强类型=3. Đọc parser `得到强化` 8-chữ-số: chỉ có case 1 (trang sức tấn công theo cấp độ item; loại khác đi `计算武器属性`) và case 2 (phòng ngự, `switch RESIDE2` đủ case 1-11). 强类型=3 không tồn tại → 0 stat. Đối chiếu DB thật: nhẫn RESIDE2=10, tai RESIDE2=8, dây chuyền RESIDE2=7 — cả ba đều được cộng bằng 强1 hoặc 强2.

**Fix**: Nhẫn = 100000 (cường hóa tấn công), Dây chuyền / Khuyên = 200000 (cường hóa phòng ngự); bỏ mã 300000 chết; tên option ghi rõ ý nghĩa để GM khỏi đoán.

### 4.3 Nút Bảo trì nhân vật "không tác dụng"

Ba lỗi thật bên trong:

1. **Dọn trạng thái bổ sung**: foreach trực tiếp trên `Dictionary.Values` rồi gọi `时间结束事件()` — hàm này tự xóa trạng thái khỏi dictionary → `InvalidOperationException (Collection was modified)` → toàn bộ thao tác báo thất bại dù dữ liệu đã lưu. Fix: snapshot ra mảng trước, try/catch từng trạng thái.
2. **Broadcast khi offline**: refresh gọi `更新广播人物数据` cần client đang kết nối; nhân vật thoát game là throw. Fix: guard `Client != null`.
3. **"Dọn túi không sạch"**: `清理背包` theo thiết kế server gốc **cố tình giữ** item đã khóa, item VIP, vũ khí hệ thống Anh Hùng. Fix: MessageBox báo rõ "còn N ô có item được bảo vệ" — phân biệt với lỗi.

### 4.4 ItemInfo không copy được ID item

Dialog cũ chỉ có Label tên item (không chọn text được), form border = None nên cũng không copy từ title bar. Fix: thêm một hàng dưới đáy — `ID: [textbox readonly, bôi đen được] [Copy]`; nút Copy ghi clipboard + SelectAll. Form cao thêm 25px (405→430).

### 4.5 Kiểm tra log hoạt động tool (bài 1 round 5)

`GMTool_2026_09_03.log` ghi đủ 30 dòng hoạt động: add item (slot 0-23), xóa item từng kho, clone, cộng/trừ vàng, gỡ pill — tool chạy đúng luồng; các triệu chứng đều nằm ở dữ liệu item sinh ra (mục 4.1/4.2), không phải tool không chạy.

---

## 5. Còn mở

1. Runtime test các fix round 4-5: Tứ Linh tác dụng đúng chỉ số; tick Vĩnh viễn không còn khóa item; trang sức Nhẫn/Dây chuyền/Khuyên cường hóa +10 tăng stat; Bảo trì nhân vật từng chức năng; copy ID hoạt động.
2. `btnVipSetting` chưa có handler; `btnVipDelete` vẫn là stub — chờ yêu cầu nghiệp vụ.
3. `ItemInfo.btnApply_Click` chưa có encoder riêng cho nguyên tố (đổi nguyên tố/stage vẫn phải xóa + tạo lại).
4. Getter hiển thị vẫn if/else (chưa chuyển hết sang resolver).
5. MP bền vững chờ quyết định schema (mục 2.11).
6. Slot 23 hiện còn trong DB là item dính hạn 2 ngày do bug cũ — có thể xóa tay hoặc đợi hết hạn (server tự xóa khi load, thông báo "装备到期提示").

---

## 6. Round 6 — tiền realtime trên UI + chế độ OFFLINE (commit `79c0960a`)

### 6.1 Tiền cập nhật realtime khi +/– vàng

Trả lời câu hỏi "tiền có realtime không": **có, theo 2 cơ chế**.

- Cơ chế sẵn có: sau khi bấm Mở, timer `Reload_Tick_item` chạy mỗi **3 giây** và gọi `LoadUserInfo()` — nạp lại `txtMoney`, `txtVoHuan`, ô @/@X/Coin, ATK/DEF/HP/MP/VH, các ô kho tiền. Timer ngừng khi: tick checkbox STOP SET MEM (đó là đúng ý nghĩa checkbox), hoặc nhân vật thoát game (`KhoaHet`). Nút Reload cũng ép cập nhật ngay.
- Vấn đề thật tìm thấy: 2 ô tiền kho riêng/kho chung trong `LoadUserInfo` bị **comment từ xưa** và tên field trong comment (`KhoLuuRiengMoney`/`ComprehensiveWarehouseMoney`) không còn tồn tại — property đúng là `SoTienTrongKhoCaNhan`/`SoTienTrongKhoLuuChung`. Hai ô này giờ hiển thị thật (đối chiếu RWSXB case "个人仓库金钱"/"综合仓库金钱").
- Bổ sung: nút **Vàng** và **Trừ vàng** cập nhật `txtMoney` ngay tại chỗ sau `UpdateMoneyAndWeight`, không chờ chu kỳ 3s.

### 6.2 Chế độ OFFLINE — sửa nhân vật không cần online

Trước đây mọi thao tác đều qua `World.检查玩家name` — chỉ thấy nhân vật online. Nay bấm **Mở** với tên không online:

1. Tra `TBL_XWWL_Char` theo tên (escape quote chống SQL injection tình huống tên lạ).
2. Tìm thấy → tạo `Players(null)` (không socket) → set Userid/UserName → gọi `读出人物数据()` — đúng đường nạp dữ liệu như lúc login, nên có đủ thông số/tiền.
3. Đánh dấu `CheDoOffline`; hộp thông báo nói rõ được/không được.

**Được phép offline** (11 nút SET đi qua helper `LayNhanVatDangMo()` — offline thì trả `HKplayer` trực tiếp, online thì `World.检查玩家name` như cũ): Vàng ±, @, @X, Coin, ATK, DEF, HP, MP, VH, Level. `LuuDuLieuCash`/`LuuDuLieuNhanVat` vẫn lưu DB bình thường cho offline player.

**Bị khóa offline** (thao tác item cần Players online thật): add/xóa item, tìm kiếm toàn kho, gọi pet, gỡ pill, chuyển túi — `tbIDItem` và `groupBox_Chuyen_Class` disable, ô trạng thái hiện "OFFLINE", timer reload không chạy. Các handler không liên quan SET (TextChanged, tìm kiếm, xóa pill, LoadData, goi pet, linkLabel) được giữ nguyên `World.检查玩家name` để không mở lối thao tác offline ngoài ý muốn.

**Lưu ý khi dùng offline**: nếu nhân vật đang online mà mở bằng chế độ này thì sửa thông số sẽ không ăn ngay vào phiên đang chơi (đối tượng tách rời); nên dùng offline chỉ cho nhân vật thật sự thoát game.

---

## 7. Round 7 — 3 bug runtime test: item bị khóa, trang sức 0 thuộc tính, UI không realtime (2026-09-04)

Mỗi bug đều được chốt bằng **số liệu đối chứng từ DB thật** trước khi sửa, không suy đoán.

### 7.1 Item tạo ra (cường hóa + thuộc tính + Tứ Linh) bị khóa — không di chuyển, không trang bị

**Cách tìm ra — quét toàn DB**: bóc `FLD_ITEM`/`FLD_WEARITEM` của 2.237 nhân vật (63.282 item, stride 77B), đếm item có `byte72-75 (FLD_道具锁时间) != 0`:

- Tổng: **222 item** có byte72≠0.
- **220 item hợp lệ**: giá trị nằm trong dải `Random.Next(159200, 459200)` — khớp chính xác code gán `FLD_ThoiGianKhoaDaoCu` lúc load char (`PlayersBes.cs:9094`), mỗi nhân vật một mã. Đây là đồ **user tự khóa** bằng tính năng 装备加解锁; server cho thao tác vì `byte72 == FLD_ThoiGianKhoaDaoCu` của chính nhân vật đó (điều kiện trong `更换装备` là chỉ chặn khi `!= 0 && != FLD_ThoiGianKhoaDaoCu`).
- **2 item bất thường**: `byte72 = 3` và `byte72 = 1` — đúng bằng giá trị **Tứ Linh** GM vừa chọn, đều của AnhHao (slot 4 = 赤血刀 add 08:50 sáng 4/9, slot 12 = 火龙刀 add 17:31 ngày 3/9 chọn Tứ Linh 1). Với `道具时间` của AnhHao = 421566, hai item này rơi vào nhánh `byte72 != 0 && != 421566` → **chặn vĩnh viễn mọi move/trang bị**, đúng mô tả "item đầy đủ thuộc tính bị khóa".

**Nguyên nhân gốc**: overload 14 tham số của `增加物品带属性` (`Players.cs:81770`) ghi 四神之力 vào **offset 72** — nhưng offset 72 là `FLD_道具锁时间` (`LoaiVatPham.cs:1229`). Chuẩn toàn hệ thống là **offset 71** (`FLD_FJ_四神之力` getter ở `LoaiVatPham.cs:1295` và `HcItimesClass.cs:243` cùng đọc byte 71). Đó là lý do item chọn Tứ Linh ≥ 1 bị khóa, còn Tứ Linh = 0 thì bình thường — khớp 100% mô tả user.

**Fix**: `Players.cs:81770` đổi offset `72` → `71` (1 dòng). Kèm theo: **5 call** trong `HPHCreateItem.cs` (nhánh số lượng >1 của các cbType 4/9/10/default) thiếu tham số `TuLinh` — giá trị TuLinh rơi vào ô `绑定` (loại bug giống round-5); đã bổ sung đủ, giờ 17/17 call đều đúng vị trí `(..., TuLinh, vintLock, hsd)`.

**Sửa dữ liệu**: 2 item sai trong DB không tự hết sau fix code — đã UPDATE `FLD_ITEM` của AnhHao: chuyển giá trị về đúng vị trí `byte71(四神之力)` và zero `byte72-75(道具锁时间)`. Verify sau sửa: 0 item còn khóa oan.

### 7.2 Trang sức cường hóa + vẫn 0 thuộc tính; không thêm được thuộc tính custom

**Cách tìm ra — thống kê 231 trang sức thật toàn server** (giá trị m0≠0, thuộc 2.237 nhân vật, **không phải item tool add**):

| FLD_RESIDE2 | 强类型 gặp trong DB | Số lượng | Ý nghĩa |
|---|---|---|---|
| 10 (nhẫn) | 1 | 95 | m0 = `100000xx` |
| 7 (dây chuyền) | 2 | 51 | m0 = `200000xx` |
| 8 (khuyên tai) | 3 | 81 | m0 = `300000xx` |
| 8 | 2 | 2 | **2/3 là item tool add sai** (của AnhHao) |
| 10 | 2 | 2 | item 刷刷唰 cũ |

→ **227/231 (98%) theo đúng map**: `RESIDE2=10 → 强类型=1`, `RESIDE2=7 → 强类型=2`, `RESIDE2=8 → 强类型=3`. Đây là quy ước của server gốc, được cả client (hiển thị `得到强化字符`: 强类型=3 in "生命力+") lẫn parser công thức tuân theo.

**Vì sao 0 thuộc tính**: parser `得到强化` (`LoaiVatPham.cs:3819`) với 强类型=2 có `switch (FLD_RESIDE2)` mà **case 8, 9, 10, 11, 12, 13 đều `break` trống** (`LoaiVatPham.cs:5290-5295`) — không cộng gì. Nên Khuyên tai (RESIDE2=8) encode `200000xx` như fix round-5 thì đúng trường hợp 0 stat. Đường 强类型=3 **có thật** và chỉ áp cho RESIDE2=8 (`case 3`: `if (FLD_RESIDE2 != 8) break`), cộng `物品属性_生命力增加 += 物品属性强 × hệ số level` (hệ số 160/130/100/80/70/50/40/15/5 theo Lv≥160→60).

**Số liệu cụ thể khi cường hóa +10**:
- Nhẫn Lv≥160 (`计算武器属性` nhánh强1+RESIDE2=10): súc tấn công +`39+(10-3)×28 = 235` (+追加伤害/障力恢复 theo RESIDE1, 命中 +10).
- Dây chuyền Lv≥150 (case 7): né tránh võ công +`10+10 = 20` (CH≥10).
- Khuyên tai Lv≥160 (case 3): sinh lực +`10×160 = 1600`.

**Fix**: nhánh `cbType.SelectedIndex == 8` (Cường hóa trang sức) giờ **tự đọc `ItmeClass.GetItmeID(IdItem).FLD_RESIDE2`** và chọn prefix: `10 → 100000`, `7 → 200000`, `8 → 300000`; RESIDE2 khác → MessageBox báo loại không có đường cường hóa (RESIDE2 9/11/12/13 parser không xử lý — không tạo item "vô dụng"). Combo `cbxCHTrangSuc` giữ làm chú thích, giá trị không còn dùng để encode. Thuộc tính custom vẫn thêm được qua combobox Option 1–4 (magic1–4) như các item thường.

### 7.3 Tool không hiển thị ngay khi di chuyển item (mọi túi + trang bị)

**Cách tìm ra — đếm từng call**: `LoadInventor` (17 ô trang bị đang mặc) và `LoadInventor_NTC` (15 ô ngưng thần châu) **chỉ được gọi đúng 1 lần** trong `HamTaoClick` — tức chỉ lúc bấm Mở; `GetKhoMoRongItem` (4 grid kho mở rộng: Áo choàng/Hợp tổ/Ngọc tinh thần/Linh thú) cũng chỉ gọi 1 lần trong `HamTaoKhoMoRong`. Timer 3 giây `Reload_Tick_item` và `Reload_Tick` (nút Reload + 5 nút tab) chỉ vẽ: túi chính (36), túi phụ (60), kho riêng/kho chung (60+60), kho heaven (20), túi nhiệm vụ (36 khi tab=6). Kết luận: **mọi thay đổi trên trang bị đang mặc, ngưng thần châu, 4 grid mở rộng — tool không bao giờ vẽ lại**, đúng triệu chứng "di chuyển item không hiển thị ngay".

**Fix**: thêm `LoadInventor(); LoadInventor_NTC(); GetKhoMoRongItem();` vào cả `Reload_Tick_item` (chu kỳ 3s, trước nhánh tab) lẫn `Reload_Tick` (nút Reload/tab) — phủ 100% vùng UI.

### 7.4 Build + dữ liệu

- Build `dotnet build -c Debug -p:Platform=x86`: **0 error** (133 warning đều code cũ), exe mới đã copy sang `bin/Debug/net461/`.
- DB: UPDATE `FLD_ITEM` AnhHao — 2 item khóa oan (slot 4, 12) đã chuyển Tứ Linh về byte71, byte72=0; verify lại = 0 item khóa oan còn lại.
- Cần runtime test: (1) add item chọn Tứ Linh 1-4 → move/trang bị được ngay, không cần relog; (2) add nhẫn/dây chuyền/khuyên tai cường hóa +10 → thấy stat đúng bảng 7.2; (3) mở tool → mặc/cởi đồ, kéo item giữa túi ↔ người, di chuyển trong 4 grid mở rộng → icon cập nhật trong vòng 3s hoặc bấm Reload.

---

## 8. Round 8 — trang sức thêm option + soul trung; mở khóa/HSD item có sẵn (2026-09-04 chiều)

Yêu cầu user: (1) trang sức cần thêm được thuộc tính option như vũ khí/trang bị + thuộc tính đá soul trung; (2) tick khóa / điền ngày phải THẬT SỰ áp dụng — và dùng lại (bỏ khóa, bỏ HSD) phải được; (3) fix xong commit GitHub.

### 8.1 Option + soul trung cho trang sức (cbType=8)

**Đối chứng số liệu**: bóc m1-m4 của 23 trang sức thật đang mặc (ILoveyou丶, K, 白玉, 呆呆, 东离 — không phải item tool add):

- Mỗi item mang 2-3 option cùng lúc: `20000045` (Lực phòng ngự +45), `70000012` (Công lực võ công +12), `60000045` (Né tránh +45), `30000150` (Sinh mệnh +150), `80000004` (Khí công +4).
- Format 8 chữ số = **chuẩn combo `cbOption1-4` đã có sẵn** (IdOp 5 chữ số + value D3): `int.Parse(IdOp + value.ToString("D3"))` → `20000+"045" = 20000045`. Parser `得到基本属性` case 8 đọc type = 1 chữ đầu, num = 3 chữ cuối → khớp từng bit.
- Trước đây case 8 lấy cứng `Items.FLD_MAGIC1-4` (option mặc định trong DB item) → GM không chọn được option riêng.

**Fix**: case 8 giờ truyền `magic1-magic4` (giá trị từ combo Option 1-4 + ô số) — cùng đường như vũ khí/trang bị. Soul trung: encode chuẩn = `物品_byte[38-39]=flag 1 + [40-43]=mã soul` (Players.cs 81740, setter FLD_FJ_中级附魂 LoaiVatPham.cs:1121); combo `cbTTSoulTrung` đã đúng mã soul — giờ được truyền vào ô 中级附魂 (tham số 11) thay vì 0; bỏ trống (index 0) = không gắn soul.

### 8.2 Mở khóa / sửa HSD item ĐÃ CÓ — "bỏ khóa... thì không được"

**Cách tìm ra — đọc setter + quét DB**: nút Khóa/Mở khóa của dialog ItemInfo gọi `vp.物品绑定 = bindMoi` — nhưng **setter của `物品绑定` chỉ gán field cache `_物品绑定`, KHÔNG ghi byte 76** (LoaiVatPham.cs:168 cũ). Getter lại đọc byte 76 → sau khi "Mở khóa thành công!", byte76 vẫn =1 → item vẫn khóa, client vẫn khóa, DB không đổi. Đó là chiều "muốn bỏ khóa thì không được".

Với HSD: tool không hề có chức năng sửa HSD item đã có — overload add chỉ ghi KSSJ/JSSI khi `使用天数 > 0`, item đã tồn tại (không stack, SIDE=0) không bao giờ bị ảnh hưởng bởi lần add sau.

**Fix**:
1. Setter `物品绑定` giờ ghi thẳng byte 76 (`1/0`), giữ cache. Audit an toàn 15 call site còn lại (RWSXB, 全服叠加数, Players.装备加解锁): tất cả đều "set → 增加物品带绑定 ghi lại byte76 cùng giá trị" → ghi 2 lần vô hại; không call site nào lệch giá trị.
2. Dialog ItemInfo thêm hàng **HSD: [số ngày] [Sửa HSD]** — nhập N>0: KSSJ=now, JSSJ=now+N ngày; nhập 0: xóa cả hai = vĩnh viễn. Ô tự hiển thị số ngày còn lại của item. Kèm log GMTool + thông báo người chơi. Form cao 430→457 để tránh đè hàng copy ID (đã đẩy hàng ID xuống y=428).

### 8.3 Build + kiến trúc

- `dotnet build x86 Debug`: 0 error, đã deploy `bin/Debug/net461/`.
- Sửa file: `LoaiVatPham.cs` (setter), `ItemInfo.cs` + `ItemInfo.Designer.cs` (hàng HSD + handler), `HPHCreateItem.cs` (case 8 option + soul).
- Runtime test: (1) add nhẫn + option 1-2 + soul trung → mặc lên người kiểm tra stat + hiệu ứng soul; (2) bấm ô item → Khóa → Mở khóa → kéo item được ngay; (3) Sửa HSD 30 ngày rồi Sửa HSD 0 → item hết hạn/không hết hạn đúng.

---

## 9. Round 9 — HSD khi add không ăn; tên tiếng Việt trên tool (2026-09-04 chiều)

### 9.1 HSD khi add không tác dụng

**Cách tìm ra — đối chứng DB**: item add lúc 12:23-12:24 (slot 1 khuyên tai CH+10, slot 8) **không có KSSJ/JSSJ** trong `FLD_ITEM`. Log tool chỉ ghi "Slot: N" nên không tra được tham số đã truyền.

**Nguyên nhân gốc (UX, không phải server)**: checkbox **"Vĩnh viễn" (`chkNoExpiry`) mặc định ticked**; công thức `hsd = chkNoExpiry.Checked ? -1 : int.Parse(txtHSD.Text)` — còn tick là hsd luôn = -1 **bất chấp ô ngày có số**. Ô ngày khi đó bị disable (màu xám) nên khó nhận ra là đang bị chặn. User tick "Vật phẩm khóa" + nhập ngày nhưng Vĩnh viễn vẫn tick → item khóa nhưng không bao giờ dính HSD. Đó chính xác là dữ liệu thấy trong DB.

**Fix (3 điểm)**:
1. `TxtHSD_TextChanged` (đã có sẵn handler rỗng trong Designer từ trước — chỉ cần điền code): **nhập số > 0 vào ô ngày → tự BỎ tick Vĩnh viễn** → hsd theo số ngày ngay.
2. Nhãn checkbox đổi thành **"Vĩnh viễn (bỏ tick = dùng HSD)"** cho rõ nghĩa.
3. **Log đầy đủ tham số mỗi lần add**: item, cbType, soluong, m0-m4, soul, TuLinh, khoa, hsd + trạng thái (Vĩnh viễn/có HSD) — lần sau user báo item sai là tra log ngay được.

### 9.2 Tên tiếng Việt trên tool (yêu cầu dùng ybi.cfg)

**Phân tích ybi.cfg**: file nằm ở `D:\V24 cu\YulgangOnline\Client\YBi.cfg` (45MB). Bóc hex: header `h1=4688, h2=151001 (φ 2015-10-01), key 04 08 10 14`; thân file **15.5% byte khác 0 nhưng không có bất kỳ chuỗi UTF-16LE/GBK/ASCII đọc được nào** (quét toàn file bằng regex 3 kiểu encoding) → file được **mã hóa/nén riêng của client**, không bóc trực tiếp được trong khuôn khổ vòng này. Muốn lấy đúng bảng tên client phải dump từ memory client đang chạy hoặc reverse routine giải mã của YGOnline.exe — để dành hướng riêng.

**Phát hiện thay thế tốt hơn**: server **đã có sẵn toàn bộ hạ tầng hiển thị tên tiếng Việt** từ commit `799016c1` (lớp dịch GameTextLocalization):
- `ItmeClass.ItmeDisplayName` — tên đã dịch, fallback về tên Trung nếu chưa có bản dịch (`World.cs:7626` nạp lúc load item từ bảng `GAME_TEXT_VI` trong PublicDB, cột `IsApproved=1`).
- `ItmeClass.得到物品显示名称(id)` và `LoaiVatPham.得到物品显示名称()` đã tồn tại — **nhưng GM Tool chưa dùng**.

**Bug thật tìm ra trên đường đi**: dialog ItemInfo **hiện "100204001 (Khá tốt)" — con số ID thay vì tên!** Vì 12 chỗ `new ItemInfo(...)` truyền tham số tên = `itemId.ToString()`.

**Fix**: toàn bộ GM Tool chuyển sang tên hiển thị đã dịch:
- 12 chỗ `new ItemInfo(...)` — truyền `ItmeClass.得到物品显示名称(...)`.
- 20 chỗ trong `ItemInfo.cs` (MessageBox xác nhận, log GMTool, thông báo người chơi) — `得到物品名称` → `得到物品显示名称`.
- 15 chỗ trong `HPHCreateItem.cs` (grid tìm kiếm toàn kho, danh sách pill, log) — tương tự.

**Bộ dịch starter**: seed **39 tên item** đang dùng thật trong game (đối chứng từ túi 2.237 nhân vật — Hỏa Long Đao, khuyên tai/nhẫn/dây chuyền các bộ, pill) vào `GAME_TEXT_VI` với **IsApproved=0** — chờ GM duyệt:
```sql
UPDATE dbo.GAME_TEXT_VI SET IsApproved=1 WHERE SourceTable='TBL_XWWL_ITEM' AND IsApproved=0;
```
Sau khi duyệt + restart GS: toàn bộ tool hiển thị tiếng Việt. Muốn mở rộng: thêm dòng vào bảng này theo mẫu (SourceDatabase='PublicDB', SourceTable='TBL_XWWL_ITEM', SourceKey=FLD_PID, SourceField='FLD_NAME').

### 9.3 Build + khởi động

- Build 0 error; GS đã restart theo quy trình mới: PID 104140, 3 port 1991/9911/9001 LISTENING, log sạch.
- Runtime test: (1) nhập số ngày ô HSD → tick Vĩnh viễn tự tắt; add item → trong game thấy dòng giờ hết hạn; (2) GMTool log giờ ghi đầy đủ tham số; (3) bấm ô item → dialog hiện "Hỏa Long Đao (Khá tốt)" thay vì số ID (sau khi duyệt bản dịch).

---

## 10. Round 9 bổ sung — reverse YBi.cfg thành công: 10.357 tên item tiếng Việt chuẩn client (2026-09-04)

User quyết định không duyệt 39 bản dịch tay vì sợ lệch chuẩn client — và đúng: sau khi reverse, chính client cũng dùng tên khác tên Trung server ở nhiều item (vd `恶灵-神谕弓` client hiển thị 'Mặc Kiếm của Ác Linh').

### 10.1 Thuật toán giải mã YBi.cfg (tìm trong chính source dự án)

Tool đọc YBi.cfg phiên bản cũ nằm sẵn trong `GS/RxjhTool/YbiForm.cs` + `YbiClass.cs` (chính là tool user nhắc). Port sang Python:

- **Hàm `YbiDecrypt(u32, inlen)`** (YbiForm.cs:1101): giải mã bit-scatter — mỗi bit set của giá trị được dịch sang vị trí mới theo bảng `key[64]` (YbiForm.cs:18, 64 giá trị hard-code). Decrypt từng 4 byte; 8 byte header giữ nguyên.
- **Cấu trúc file sau giải mã** (YbiForm.cs `读物品全`): 20.000 item × **852 byte** (offset tên = 8, 64 byte CP1258; level = offset 76 int16; RESIDE1 = offset 74) + KEY + võ công (6736×1024) + khí công (1388×1024) + danh hiệu + NPC + tên map.
- **Lưu ý remap**: RESIDE1/RESIDE2 của YBi khác hệ server — phải remap theo đúng tool cũ (RESIDE1: 11→6, 12→7...19→13; RESIDE2: 3→4, 8→10, 9→12...) trước khi so sánh.

Kết quả: giải mã toàn bộ 45MB → **13.442 tên item tiếng Việt** (`Khuyên bạc`, `Hỏa long đao (phong ấn)`...).

### 10.2 Chiến lược nạp an toàn (2 vòng lọc)

So 13.442 tên YBi với 12.094 item server theo PID — phát hiện 2 nhóm lệch:

- **PID trùng + LEVEL trùng: 97,8%** → chắc chắn cùng item.
- 229 PID khác level, 47 PID khác hẳn (vd `赤血刀` Lv10 server vs 'Thiêm Điện đao' Lv10 YBi — server từng tái sử dụng PID) → **bỏ qua**, không nạp tên sai.

Nạp qua 2 đợt với 3 điều kiện: **PID tồn tại trong YBi + LEVEL khớp + RESIDE1 khớp sau remap**:

| Đợt | Điều kiện | Kết quả |
|---|---|---|
| 1 | So RESIDE1 trực tiếp (chưa biết remap) | 8.392 dòng |
| 2 | Remap RESIDE1 đúng tool cũ | +1.926 dòng |
| - | Bỏ qua (khác level/RESIDE sau remap) | 276+229 item server từng sửa |

**Tổng: 10.357/12.094 item (85,6%) có tên tiếng Việt CHUẨN CLIENT** trong `GAME_TEXT_VI`, toàn bộ `IsApproved=0` chờ duyệt. 1.737 còn lại là item server tự thêm mà client không có (honor/shop item...) — không thể có tên client, giữ tên Trung.

**Đối chứng cuối**: 26/26 item thật trong túi AnhHao đều có tên Việt sau nạp (100% trải nghiệm thực tế).

### 10.3 Kích hoạt (khi GM duyệt)

```sql
-- Xem trước 20 mẫu ngẫu nhiên:
SELECT TOP 20 OriginalText, VietnameseText FROM dbo.GAME_TEXT_VI WHERE SourceTable='TBL_XWWL_ITEM' AND IsApproved=0 ORDER BY NEWID();
-- Duyệt toàn bộ:
UPDATE dbo.GAME_TEXT_VI SET IsApproved=1 WHERE SourceTable='TBL_XWWL_ITEM' AND IsApproved=0;
```
Sau duyệt chỉ cần restart GS (bảng được nạp lúc启动 qua `GameTextLocalization.Load()`). GM Tool sẽ hiển thị đúng tên client đang thấy trong game — kể cả các tên client "lệch" tên Trung server, vì đó chính là chân trị client hiển thị cho người chơi.

### 10.4 Làm rõ số liệu 13.442 / 12.094 / 10.357 (user hỏi đúng)

3 con số là 3 tập khác nhau:

- **13.442 = tên tiếng Việt có trong YBi.cfg client** (13.366 PID duy nhất — 76 PID client dùng 2 lần cho bản thường/bản đặc biệt).
- **12.094 = item trong DB server** (TBL_XWWL_ITEM) — tập độc lập, client không biết hết.
- **Giao 2 tập: 10.629 PID.**

Không nạp được phần còn lại vì 2 nhóm:

1. **2.737 chỉ client có, server không có**: phân tích mẫu cho thấy toàn item bản gốc client server này không dùng — bản khóa (`Khuyên Bá Vương (khóa)`), trang phục 2014/Inuit/trượt băng, hộp hỗ trợ tân thủ, vật phẩm sự kiện. Quét toàn bộ dữ liệu người chơi (túi + trang bị + 3 bảng kho): **0 item nào thuộc nhóm này đang tồn tại** → không có chỗ gắn tên, cũng không ai gặp. Nhận định của GM: đây là các item client bổ sung sẵn — muốn dùng thì server phải tạo record đủ thuộc tính (đã xuất `GS/client_only_items.csv` 2.737 dòng kèm Level/RESIDE1/AT1/DF lấy từ YBi để tham khảo khi cần thêm vào server).
2. **272 PID trùng nhưng level/không khớp**: kiểm chứng giả thuyết "item giống + điều kiện khóa" **không đúng** — chỉ 1/229 tên có "(khóa)"; phân bố lệch level rải -149→+159 (chủ yếu +1: 85, +5: 79 — server chỉnh cân bằng; nhóm -99: 7 item chuyển chức Ác Linh server hạ level hiển thị về 1). Nhưng điểm mấu chốt: **client render tên theo PID từ YBi bất kể server chỉnh gì** → tên client vẫn là chân trị hiển thị cho người chơi. Đã nạp nốt 272 (đợt 3).

**Tổng cuối: 10.629/12.094 (87,9%) tên chuẩn client trong GAME_TEXT_VI** — bằng đúng toàn bộ giao 2 tập, không mất item nào. 1.465 còn lại là item server tự thêm (client không có YBi record).

### 10.5 Hai câu hỏi chiều đảo dữ liệu (client ↔ server) — đã kiểm chứng + POC thành công

**Câu 1: Lấy 2.737 item client-only thêm vào DB server để dùng được?**

**Được — nhưng phải "sanh record" chứ không copy nguyên**. Đối chứng record YBi 852B với 48 cột `TBL_XWWL_ITEM`:

- YBi có sẵn: PID, tên Việt, level, RESIDE1/2, AT1/AT2, DF, weight, ZX, sex, mô tả (~20 trường vị trí).
- DB cần thêm mà YBi KHÔNG có: **FLD_MAGIC1-5** (thuộc tính mặc định), **FLD_SIDE** (stack), FLD_RECYCLE_MONEY/SALE_MONEY, FLD_TYPE, FLD_DES... — các trường này là logic server (công thức stat, bán NPC).
- Cách làm đúng: sinh record mới = trường hiển thị lấy từ YBi + các trường logic **mượn từ item tương đương** trong DB (cùng RESIDE2/level) — tự động được bằng script.
- Lưu ý: khi record tồn tại trong DB, server gọi được ngay; client hiển thị tên/mô tả từ YBi (đã có sẵn client-side) — không cần đụng client.

**Câu 2: Đưa 1.465 item server-only vào client để hiển thị đẹp?**

**Được — POC đã chạy thành công.** Chuỗi bằng chứng:

1. 49 item server-only (七彩紫云袍, 魔灭套装 7 ngày...) **đang được người chơi mặc thật** → client chấp nhận item không có trong YBi (hiển thị tên trắng/ID — vẫn dùng được).
2. Muốn hiển thị đúng tên → phải **append record vào YBi.cfg**. Thuật toán mã hóa là **hoàn toàn 2 chiều**: `encrypt(decrypt(x)) == x` — xác nhận roundtrip trên dữ liệu thật.
3. **POC đã thực hiện**: inject 5 item server-only đang được mặc thật (魔灭 khuyên/nhẫn/dây chuyền 7 ngày + 2 áo choàng 七彩紫云/七色青云) vào YBi.cfg → giải mã lại → **PID + tên tiếng Việt đầy đủ dấu + cấu trúc file (slot kết thúc PID=0, các phần võ công/NPC sau đó) nguyên vẹn**.
4. Bắt chước chữ ký encoding của client: cp1258 với tổ hợp riêng — vowel precomposed (`ê`=0xEA, `ơ`=0xF5, `ư`=0xFD, `đ`=0xF0) + dấu tổ hợp rời (huyền=0xCC, hook=0xD2, ngã=0xDE, sắc=0xEC, nặng=0xF2) — đối chiếu byte thật từ tên client (`Khuyên Tử Diệm` = 4b 68 75 79 **ea** 6e...). Chữ horn không gộp được (Liễu) client gốc cũng dùng `?` — làm y hệt.

**Lộ trình triển khai khi GM duyệt làm thật:**
- **Bước 1 (an toàn nhất)**: duyệt 10.629 tên đã có → GM Tool hiển thị tiếng Việt ngay, không đụng client.
- **Bước 2 (tùy chọn)**: append 1.465 item server-only vào YBi.cfg bằng pipeline đã POC — cần **test client thật** (backup YBi.cfg, thay file, mở game xem item 16900007 có hiển thị đúng tên không). File YBiNew.cfg POC đã nằm sẵn trong thư mục GS để test.
- **Bước 3 (tùy chọn)**: sinh DB record cho các item trong `client_only_items.csv` muốn đưa vào game (dùng thông số YBi kèm trong CSV + mượn MAGIC/SIDE từ item tương đương).

---

## 11. Round 10 — Đổi tên item trong DB sang tiếng Việt + chuyển chức MLC theo mapping PID (2026-09-04 tối)

Quyết định của GM: đổi luôn `TBL_XWWL_ITEM.FLD_NAME` sang tiếng Việt (hệ này phục vụ người chơi Việt; mọi hệ thống đều tham chiếu theo PID). Trước khi UPDATE đã quét lại 100% bề mặt phụ thuộc tên.

### 11.1 Quét diện rộng lần cuối — chỉ 1 cụm phụ thuộc tên

| Bề mặt | Kết quả quét |
|---|---|
| Toàn code: thao tác chuỗi trên ItmeNAME (Replace/Contains/+/==/SQL WHERE tên) | **chỉ 6 chỗ + 4 ghép — toàn bộ là cụm chuyển chức 梅柳真 Players.cs:26223-26343** |
| `GetItme(tên)` | chỉ được gọi bởi chính cụm đó (8 call) |
| Lua script (3.634 lệnh trao item) | toàn theo PID, 0 file dùng tên |
| 17 bảng cấu hình DB (chế tạo/đổi/recycle/quest/ITEMSELL...) | toàn tham chiếu PID; cột 物品名 chỉ hiển thị |
| SQL WHERE FLD_NAME='tên Trung' | 0 chỗ |

### 11.2 Fix chuyển chức Mai Liêu Chân theo mapping PID

- **Xây mapping trước khi mất tên Trung**: quét 363 item tên chứa 梅柳真, ghép cặp theo quy tắc tên cũ → **279 cặp PID MLC↔gốc** (`mlc_pid_mapping.txt`). 84 cặp bản gốc không tồn tại trong DB (server chỉ giữ bản MLC) — code cũ với 84 này cũng trả null → từ chối; mapping giữ đúng hành vi (không có cặp = return/提示).
- **Code mới** (`ItmeClass.GetPidChuyenChucMaiLieuChan(pid)`): nạp mapping từ `mlc_pid_mapping.txt` cạnh exe; trả PID đối tác (MLC↔gốc), 0 nếu không có cặp. Cả 2 block ghép chuỗi trong Players.cs (26223, 26322) thay bằng 1 call — hành vi khi "không tìm thấy" giữ nguyên (return / 合成提示).

### 11.3 Đổi tên DB — 2 lần thử, bài học quan trọng về encoding

- **Lần 1 (hỏng, rollback sạch)**: encode tên theo cp1258 rồi ghi vào `varchar(500) COLLATE Chinese_PRC` — cột varchar diễn giải byte theo **codepage 936 (GBK)** → byte Việt (0xEA=ê, 0xF2=nặng...) thành `?`/mồi GBK. Peek dữ liệu uncommitted phát hiện `'Ho?a Long ?ao'` → **kill process giữa chừng, transaction tự rollback, DB nguyên vẹn** (verify: tên Trung không đổi).
- **Lần 2 (thành công)**: cột `FLD_NAME` **ALTER sang NVARCHAR(500)** (Unicode UTF-16). Kiểm tra an toàn trước: cột không nằm trong index (PK chỉ trên FLD_PID), không trigger/constraint, toàn code đọc qua ADO.NET string (không byte-raw), **client không đọc cột này** (client render tên từ YBi.cfg) → cp1258 chỉ cần khi ghi YBi.cfg, DB dùng Unicode thuần.
- UPDATE batch 1 lệnh JOIN GAME_TEXT_VI: **10.629 item đổi tên Unicode đầy đủ dấu** (`Hỏa Long Đao`, `Khuyên Ngân Nhĩ (Mai Liêu Chân)`); 1.465 giữ tên Trung (không có bản dịch client).
- **Backup tên gốc**: `GS/item_name_backup_cn.txt` (12.094 dòng PID→tên Trung) — khôi phục được bất cứ lúc nào.

### 11.4 Kết quả

- Build 0 error; GS restart (PID 234412), 3 port LISTENING, nạp đủ bảng, không lỗi.
- **Mọi tool GM giờ tự hết tiếng Trung** (RWSXB, Form2 NPC shop, SendItem, GMGJ, shop web...) vì chúng đọc `FLD_NAME` — không cần sửa 137 chỗ hiển thị từng cái nữa.
- `GAME_TEXT_VI` giờ trùng lặp nội dung với FLD_NAME (ItmeDisplayName fallback về ItmeNAME = tiếng Việt) — giữ bảng dịch làm lịch sử/tra cứu Origin.
- Người chơi gõ lệnh theo tên item giờ dùng **tên tiếng Việt**; quy ước chuyển chức mới cho người chơi = mapping PID (đã test logic cặp 1↔101).

### 11.5 Cần runtime test

1. Mở các tool GM cũ (Quản lý nhân vật/cửa hàng NPC/shop web) → tên item tiếng Việt.
2. Chuyển chức Mai Liêu Chân: mặc khuyên thường → chuyển → ra bản `(... (Mai Liêu Chân))` và ngược lại (279 cặp).
3. In-game: NPC shop, chế tạo, đổi vật phẩm vẫn chạy (tham chiếu PID — lý thuyết không đổi; test cho chắc).
4. Lưu ý: 1.465 item server-only vẫn tên Trung — đây là nhóm append YBi.cfg (POC round trước) nếu muốn hiển thị tiếng Việt trong game.

---

## 12. Round 11 — Việt hóa tên NPC + item cửa hàng NPC (2026-09-04 tối)

Yêu cầu GM: áp dụng tương tự item cho tên NPC + item trong cửa hàng NPC.

### 12.1 Điều tra nguồn tên NPC (đối chứng trước khi làm)

- **Packet spawn NPC (`更新NPC数据`, NpcClass.cs:1806) chỉ gửi FLD_PID + tọa độ + HP — KHÔNG gửi tên** → client tự render tên theo PID từ dữ liệu client. DB server không ảnh hưởng hiển thị in-game.
- **YBi.cfg phần NPC** (vùng cuối file 7860×2048B): bóc được 770 cặp `[4B ID][tên CP1258]` — nhưng là **tên map/cổng/locale** (`Huyền Bột Phái`, `Tam Tà Quan`...), hệ ID client (1, 101...) **lệch hoàn toàn PID server** (server PID 1=韦大宝 vs client ID 1='Greet') → không dùng làm nguồn dịch được.
- **resource_mob.cfg** (nghi là bảng tên quái thật của client): mã hóa khác YBiDecrypt — thử decode ra rác, để dành reverse sau nếu cần tên quái chuẩn client.
- **Phụ thuộc tên NPC trong code**: chỉ log lỗi (NpcClass.Name 18 chỗ) — quest dùng `怪物ID`, Lua dùng ID → **đổi tên an toàn**.

### 12.2 Bản dịch 1.965 NPC — 2 tầng

- **Tầng nghĩa** (dịch đúng Hán-Việt): quái thường + chức vụ — `野猫→Dã Mèo`, `泫勃派卫兵→Huyền Bột Phái Vệ Binh`, `大门→Cổng Lớn`... (~120 từ vựng).
- **Tầng tên riêng**: nhân vật chính Yulgang dịch chuẩn Hán-Việt (`银娇龙→Ngân Kiều Long`, `韦大宝→Vi Đại Bảo`, `三邪关关主翅娟→Tam Tà Quan Quan Chủ Trì Quyên`...); tên lạ hơn → **pinyin Title Case** bằng thư viện `pypinyin` (người Việt đọc được ngay, GM duyệt sửa sau từng cái nếu muốn).
- Kết quả: **1.965/1.965 monster** có tên (TBL_XWWL_MONSTER) + **54.156 dòng spawn** (TBL_XWWL_NPC) join cập nhật theo. Cả 2 cột ALTER varchar→**NVARCHAR(500)** (bài học cp936 round-10). Backup: `monster_name_backup_cn.txt`, `npc_table_backup_cn.txt`.

### 12.3 ITEMSELL (item cửa hàng NPC, DB bbg)

- Lần 1 UPDATE 0 dòng → điều tra: **bản dịch 165 dòng trong GAME_TEXT_VII dùng SourceKey = cột ID (1002...) không phải FLD_PID** — UPDATE lại theo ID: **165 tên + 165 mô tả** (nguồn dịch chuẩn client từ trước: `Bùa Lấy Ngọc [Vũ Khí]`, `Sâm Trường Bạch`...).
- 47 dòng trùng item có trong TBL_XWWL_ITEM lấy luôn tên Việt đã đổi round-10.
- Kết quả: **0 dòng còn tên Trung** trong ITEMSELL. Cột FLD_NAME/FLD_DESC ALTER NVARCHAR. Backup: `itemsell_backup_cn.txt`.

### 12.4 Kết quả + hướng

- GS restart (PID 53636), 3 port LISTENING, log sạch.
- In-game người chơi KHÔNG thấy khác biệt (client render tên từ dữ liệu client — tên quái hiển thị theo resource_mob.cfg). Việc Việt hóa DB phục vụ: tool GM (Quản lý nhân vật/log), admin, và các hệ đọc DB sau này.
- Muốn tên NPC/quái hiển thị tiếng Việt **trong game**: cần reverse `resource_mob.cfg` (mã hóa riêng, chưa bóc được) → append/sửa theo pipeline YBi.cfg POC round trước. Để dành phiên sau nếu GM muốn.
- Pinyin 1.923 tên riêng cần GM duyệt rà: sửa trực tiếp trong TBL_XWWL_MONSTER.FLD_NAME (đã NVARCHAR) — danh sách xem bằng `SELECT FLD_PID, FLD_NAME FROM TBL_XWWL_MONSTER WHERE FLD_PID NOT IN (...)` hoặc file npc_vi_full.json.

---

## 13. Round 12 — Việt hóa 8 bảng hệ thống theo yêu cầu GM (2026-09-04 đêm)

Quy trình chuẩn từng bảng: quét phụ thuộc tên trong code → backup → ALTER varchar Chinese_PRC → NVARCHAR → UPDATE theo nguồn ưu tiên (YBi chuẩn client > tên đã Việt hóa từ round trước > từ vựng Hán-Việt > pinyin) → verify 0 còn tiếng Trung.

**Quét phụ thuộc trước khi làm**: 0 chỗ SQL WHERE theo tên của cả 8 bảng; LoaiVoCong/SKILL khởi tạo theo PID → đổi tên an toàn.

**Phát hiện vàng**: vùng võ công YBi.cfg (sau 13.444 item slot) và khí công đều lưu theo **đúng hệ PID server** (khác vùng NPC lệch hệ) — server `100102 疾风断木` = YBi `100102 Tất Phong Đoạn Mộc` → bóc được **800 tên võ công + 243 tên khí công chuẩn client** làm nguồn ưu tiên.

| Bảng | Cột đã Việt hóa | Dòng | Nguồn chính | Còn T. Trung |
|---|---|---|---|---|
| TBL_XWWL_KONGFU (võ công) | FLD_NAME + FLD_DES | 1.370 | 775 tên YBi chuẩn + từ vựng | **0** |
| TBL_XWWL_OPEN (mở hộp) | FLD_NAME + FLD_NAMEX | 1.632 | tên item theo FLD_PID/FLD_PIDX (đã Việt hóa r10) + 111 tên hộp dịch | **0** |
| TBL_XWWL_SELL (NPC bán) | FLD_NPCNAME | 1.036 | 967 theo tên NPC đã Việt hóa r11 | **0** |
| TBL_XWWL_SKILL (khí công) | FLD_NAME + FLD_DES + 备注 | 156 | 243 tên YBi khí công theo FLD_PID + mô tả dịch từ vựng | **0** |
| TBL_XWWL_BOSSDROP | FLD_NAME | 44 | tên item theo FLD_PID | **0** |
| TBL_XWWL_DROP | FLD_NAME | 705 | tên item theo FLD_PID | **0** |
| TBL_XWWL_DROP_GS | FLD_NAME | 71 | tên item theo FLD_PID | **0** |
| TBL_XWWL_FZQG (phản khí công) | FLD_NAME + FLD_DES | 27 | từ vựng chuyên ngành (`反剑攻-无坚不摧→Phản Kiếm Công - Vô Kiên Bất Thôi`) | **0** |

Kèm: sửa nốt item `衣服宝盒→Rương Báu Trang Phục` (1000001058 — nhóm server-only) cho nhất quán 3 bảng DROP.

Backup đủ 8 bảng: `tbl_xwwl_*_backup_cn.txt` + `ybi_kongfu_names.json` + `ybi_skill_names.json` trong GS/.

GS restart PID 66036, 3 port LISTENING, log sạch. Tổng sau round-12: **item, NPC, shop NPC, võ công, khí công, rơi đồ, mở hộp, phản khí công — toàn DB PublicDB đã tiếng Việt** (trừ 1.464 item server-only đã xử lý pinyin/duyệt).
