# Báo cáo chi tiết — GM Tool Add Item: các việc đã làm và đã fix xong

- Project: V24 China / RxjhServer GS
- Phạm vi: `HPHCreateItem` (Tool Add Item GM), `ItemInfo`, `ItemStorageResolver`, `GMAddItemMaintenanceForm`, `Players.cs`, `PlayersBes.cs`
- Cập nhật: 2026-09-03 tối — bổ sung round-4 (UI + Stop Set Mem) và round-5 (4 bug runtime test); commit mới nhất `c9e95a79` đã push GitHub, GS đang chạy build này.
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
