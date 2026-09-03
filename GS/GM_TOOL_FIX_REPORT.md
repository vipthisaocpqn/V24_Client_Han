# Báo cáo chi tiết — GM Tool Add Item: các việc đã làm và đã fix xong

- Project: V24 China / RxjhServer GS
- Phạm vi: `HPHCreateItem` (Tool Add Item GM), `ItemInfo`, `ItemStorageResolver`, `GMAddItemMaintenanceForm`, `Players.cs`, `PlayersBes.cs`
- Ngày: 2026-09-03
- Trạng thái: toàn bộ fix dưới đây nằm trong build `GS/bin/Debug/net461/RxjhServer.exe` (commit `7c32a802` đã push GitHub), GS đã chạy bản này.

---

## 1. Tóm tắt điều hành

Tool Add Item trước đây hỏng vì 4 nhóm lỗi đan xen, khiến triệu chứng trông như ngẫu nhiên ("cái cộng được cái không"):

1. **Event chưa nối**: 9 nút có handler trong `.cs` nhưng Designer không gắn `Click` → bấm không phản ứng.
2. **Mapping kho phân tán và sai loại**: mỗi nơi một công thức, kết quả mở/xóa/refresh nhầm kho.
3. **Chuỗi cập nhật nhân vật thiếu từng đoạn**: cái handler nào gọi đủ `更新人物数据` thì client thấy ngay, handler nào chỉ lưu DB thì phải relog mới thấy.
4. **Đường nạp pill và grid tìm kiếm dùng chung một DataGridView**.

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

## 3. Còn mở

1. Runtime test 4 nhóm: nút vừa nối; panel option khi chọn Vũ khí/Trang bị; xóa item từng kho + slot biên 35/36/95 + relog; tìm kiếm toàn kho.
2. `btnVipSetting` chưa có handler; `btnVipDelete` vẫn là stub.
3. `ItemInfo.btnApply_Click` chưa có encoder riêng cho nguyên tố (đổi nguyên tố/stage vẫn phải xóa + tạo lại).
4. Getter hiển thị vẫn if/else (chưa chuyển hết sang resolver).
5. MP bền vững chờ quyết định schema (mục 2.11).
