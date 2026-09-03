# Báo cáo kỹ thuật: tái thiết kế Tool Add Item GM

- Project: V24 China / RxjhServer GS
- Ngày lập: 2026-09-03
- Phạm vi: `HPHaddITEM` (Tool Add Item GM), `ItemInfo`, `RWSXB` (Công cụ quản lý nhân vật), các mảng item trong `Players`/`PlayersBes`
- Mục tiêu: giúp dev hoặc AI khác hiểu đúng code hiện tại, sửa lỗi đúng gốc và phát triển Tool Add Item hoàn thiện hơn.

> Đây là báo cáo phân tích và thiết kế. Không xem các mục `[x]` trong `GM_TOOL_LEDGER.md` là bằng chứng tính năng đang hoạt động. Các lần test thực tế sau đó đã phát hiện nhiều mapping và event chưa đúng.

---

## 1. Tóm tắt điều hành

`HPHaddITEM` đang làm nhiều việc trong một form:

1. Gửi item có thuộc tính.
2. Hiển thị item đang mặc, item trong túi và item trong kho.
3. Xóa, khóa/mở khóa, clone và sửa thuộc tính item.
4. Quản lý một phần chỉ số nhân vật.
5. Quản lý pill, vàng, @, @X, Coin, Võ Huân.
6. Quản lý một số kho mở rộng và VIP.

`RWSXB` có giao diện cũ hơn nhưng một số luồng quản trị nền tảng đáng tin cậy hơn, đặc biệt:

- Gửi item bằng `AddItemWithAttributes`.
- Sửa dữ liệu nhân vật rồi gọi đầy đủ chuỗi tính lại và lưu.
- Xóa item bằng cách ghi `new byte[World.数据库单个物品大小]` trực tiếp vào đúng mảng.
- Chọn kho bằng biến trạng thái rõ ràng (`序列号`), không suy luận mơ hồ từ tab UI.
- Bind/unbind item theo từng loại kho.
- Dọn toàn bộ túi, trang bị, nhiệm vụ, trạng thái, võ công và khí công.

Nguyên nhân chính của các lỗi đã gặp:

- UI có control nhưng Designer chưa nối event.
- `LoaiKho` bị dùng không nhất quán giữa các handler.
- Tag `i + 100` chỉ là mã hiển thị, không tự động nói item thuộc mảng nào.
- Các kho mở rộng bị map về type túi thường.
- Một số thao tác đã thay đổi object trong RAM nhưng thiếu chuỗi refresh/save đầy đủ.
- Công thức `magic0` đang bị dùng chung cho item thường và item nguyên tố, trong khi hai định dạng khác nhau.
- Form lớn đang trộn UI, mapping, encoding, mutation và persistence trong cùng file.

---

## 2. Các file và symbol quan trọng

| Khu vực | File | Symbol/hàm chính | Vai trò |
|---|---|---|---|
| Tool Add Item | `GS/RxjhServer/TMTool/HPHCreateItem.cs` | `HPHaddITEM`, `SendItems`, `BtAdd_Click` | UI và luồng tạo/gửi item |
| UI Add Item | `GS/RxjhServer/TMTool/HPHCreateItem.Designer.cs` | `InitializeComponent` | Control và event wiring |
| Dialog item | `GS/RxjhServer/ItemInfo.cs` | `ItemInfo`, `LayVatPhamHienTai`, `btnApply_Click`, `btnDelete_Click`, `btnKhoa_Click` | Xem/sửa/xóa/khóa item |
| Quản lý nhân vật | `GS/RxjhServer/RWSXB.cs` | `buttonSendItem_Click`, `buttonPlayerEdit_Click`, `XoaVatPham` | Implementation đối chiếu |
| Mảng kho và stat | `GS/RxjhServer/PlayersBes.cs` | các field/property item, `GetInventoryEmptySlot*` | Nguồn dữ liệu và tính chỉ số |
| Lõi nhân vật | `GS/RxjhServer/Players.cs` | `AddItemWithAttributes`, `RemoveItem`, các hàm refresh/save | Mutation và server behavior |
| Menu mở tool | `GS/RxjhServer/Form1.cs` | `menuItem94_Click` | Mở `HPHaddITEM` |
| Bản đồ code | `GS/CODEBASE_MAP.md` | các mục kho/item/log | Tra cứu nhanh |
| Nhật ký cũ | `GS/GM_TOOL_LEDGER.md`, `GS/GM_TOOL_REPORT.md` | trạng thái/batch cũ | Tham khảo lịch sử, cần đối chiếu lại với code thật |

---

## 3. Sơ đồ dữ liệu item

Một item trong server là `LoaiVatPham`. Những trường được Tool Add Item sử dụng nhiều nhất:

| Trường | Ý nghĩa | Nguồn/đích |
|---|---|---|
| `物品_byte` | toàn bộ payload item | ghi zero để xóa; dùng khi bind/copy |
| `Get物品ID` / `物品ID` | item ID | tra cứu item và hiển thị |
| `Get物品数量` / `物品数量` | số lượng | item stack |
| `FLD_MAGIC0` | cường hóa/định dạng đặc biệt | cần phân biệt item thường, nguyên tố, Heaven, áo choàng |
| `FLD_MAGIC1..4` | bốn option phụ | option type + amount được ghép thành số |
| `FLD_FJ_觉醒` | tỉnh ngộ | tham số `AddItemWithAttributes` |
| `FLD_FJ_中级附魂` | trung cấp | tham số `AddItemWithAttributes` |
| `FLD_FJ_进化` | phẩm chất/tiến hóa | hiển thị hoặc tham số theo nhánh |
| `FLD_FJ_四神之力` | tứ linh | tham số cuối ở các overload |
| `物品绑定`, `锁定` | trạng thái khóa/bind | cần lưu và refresh đúng kho |
| `Get物品全局ID` | serial/global ID | quan trọng khi bind/copy |

### 3.1 API tạo item chuẩn

Implementation tham chiếu trong `RWSXB.buttonSendItem_Click`:

```text
players.AddItemWithAttributes(
    itemId,
    slot,
    quantity,
    magic0,
    magic1,
    magic2,
    magic3,
    magic4,
    tinhNgo,
    trungCap,
    tienHoa,
    bind,
    thoiHan)
```

Tool Add Item phải ưu tiên một đường gọi chuẩn duy nhất. Không nên dùng `制造物品()` cho một số nhánh và `增加物品带属性()` cho nhánh khác nếu không có lý do protocol rõ ràng. Hai đường này có thể khác nhau về global ID, payload, refresh client và lưu DB.

---

## 4. Sơ đồ các mảng kho và type chuẩn đề xuất

Không dùng `type` không có tên. Trong tài liệu và code mới nên tạo enum hoặc class mapping.

| Tên nghiệp vụ | Mảng đúng | Type đề xuất | Index |
|---|---|---:|---|
| Trang bị đang mặc | `TrangBiDaMacTrongO` | `0` | slot trang bị |
| Trang bị phụ | `TrangBiOHoTro` | `1` | slot trang bị phụ |
| Kho riêng | `KhoLuuRieng` | `4` | slot kho |
| Kho chung | `KhoLuuChung` | `5` | slot kho |
| Túi nhiệm vụ | `VatPhamNhiemVu` | `6` | slot nhiệm vụ |
| Túi pet đang dùng | `Player.人物灵兽.宠物装备栏` | `8` | slot pet |
| Kho pet | `灵宠仓库` | `9` | slot kho pet |
| Trang bị thần | `TrangBiONgoc` | `10` | slot Ngưng Thần Châu |
| Túi áo choàng | `BaLoAoChoang` | `11` | slot áo choàng |
| Túi hợp tổ | `TuiBaLoHangTapHoa` | `12` | slot hợp tổ |
| Túi ngọc tinh thần | `TuiNgocTinhThan` | `13` | slot ngọc tinh thần |
| Kho linh thú | `灵兽仓库` | `14` | slot kho linh thú |
| Túi nhân vật | `TuiOTrangBi` | `3` | `0..95` |

### 4.1 Quy tắc Tag

- `Tag = i` và `Tag = i + 100` chỉ là quy ước UI.
- Không được lấy `Tag >= 100` rồi mặc định type `11`.
- Túi chính hiển thị slot `0..35`, tag thường là `100..135`.
- Túi phụ/hành trang hiển thị slot `36..95`, tag thường là `136..195`.
- Sau khi trừ 100, index phải giữ nguyên `36..95`; không được biến thành `0..59` nếu đang đọc `TuiOTrangBi`.
- Kho chung đang dùng `Tag = i + 100`, nhưng phải map theo danh sách control `KhoChung`, không map theo tag đơn độc.
- Mỗi PictureBox nên có metadata rõ ràng, ví dụ `SlotBinding { StorageKind, Index }`, thay vì chỉ dùng số nguyên Tag.

---

## 5. Đối chiếu chức năng HPHaddITEM và RWSXB

### 5.1 HPHaddITEM đang có hoặc đã bắt đầu có

| Module | HPHaddITEM | RWSXB | Đánh giá |
|---|---:|---:|---|
| Gửi item có thuộc tính | Có | Có | HPH nhiều lựa chọn hơn nhưng nhiều nhánh hơn |
| Option 1..4 | Có | Có | Cần chuẩn hóa encoder |
| Nguyên tố | Có | Có một phần | HPH cần parser/encoder riêng |
| Cường hóa | Có | Có | Cần phân biệt format magic0 |
| Tỉnh ngộ | Có | Có | Cần validation |
| Phẩm chất/tiến hóa | Có | Có | Cần thống nhất tên và field |
| Tứ linh | Có | Có một phần | Cần test từng kho |
| Cường hóa trang sức | Có | Không tương đương | Module riêng |
| Cường hóa pet Heaven | Có | Không tương đương | Module riêng |
| Cường hóa áo choàng | Có | Không tương đương | Module riêng |
| Gửi cho nhiều member | Có | Không tương đương | Cần giao diện hàng đợi/kết quả |
| Xem item | Có | Có list view | HPH UI trực quan hơn |
| Xóa item đơn | Có | Có | HPH cần mapping thống nhất |
| Khóa/mở khóa item | Có | Có bind/unbind | HPH cần giống serial và storage của RWSXB |
| Clone item | Có | Không tương đương | Cần kiểm soát global ID |
| Sửa thuộc tính item | Có | Không tương đương | Rủi ro cao với magic0 nguyên tố |
| Tìm toàn kho | Có | Có từng list | HPH cần map đủ kho mở rộng |
| Pill | Có một phần | Có clear toàn bộ | Thiếu module clear/refresh đầy đủ |
| Vàng/@/@X/Coin | Có | Có một phần | Cần phân biệt text field rõ ràng |
| VIP/bối cảnh | Có | Không tương đương | Module riêng |

### 5.2 Module RWSXB có nhưng HPHaddITEM thiếu

Đây là các module cần đưa vào backlog phát triển, không nên cố nhồi thêm vào một handler hiện tại:

1. Dọn toàn bộ túi đồ (`清理背包`).
2. Dọn toàn bộ trang bị đang mặc.
3. Dọn vật phẩm nhiệm vụ.
4. Dọn toàn bộ dữ liệu nhiệm vụ.
5. Dọn trạng thái bổ sung và trạng thái mới.
6. Dọn toàn bộ võ công.
7. Dọn toàn bộ khí công và khí công thăng thiên.
8. Dọn thuốc/trạng thái công cộng.
9. Chỉnh sửa nhân vật tổng quát.
10. Cộng/trừ thuộc tính bằng combo chọn loại.
11. Cập nhật đầy đủ level, job, exp, võ huân, lịch luyện, thiện ác, tiền, chuyển sinh, danh hiệu, tỷ lệ và mã an toàn.
12. Gửi packet hex tùy ý.
13. Thêm trạng thái bất thường.
14. Lọc người chơi theo tên.
15. Lọc người chơi theo ID/server ID.
16. Xóa nhân vật khỏi danh sách server.
17. Xem và xóa/bind/unbind riêng cho 10 nhóm kho.
18. Gửi túi/payload packet trực tiếp.

### 5.3 Module HPHaddITEM có nhưng RWSXB không có

- UI tạo item thân thiện hơn.
- Chọn option theo tên Việt hóa.
- Chọn nguyên tố và stage.
- Clone item.
- Panel sửa thuộc tính.
- Tìm kiếm xuyên nhiều kho.
- Quản lý kho mở rộng áo choàng/hợp tổ/ngọc tinh thần/linh thú.
- Gỡ pill theo item.
- VIP/bối cảnh.

---

## 6. Lỗi kỹ thuật cần coi là blocker

### Blocker A: Event UI chưa nối

Các control có thể tồn tại nhưng không chạy nếu Designer thiếu:

```csharp
button.Click += Handler;
comboBox.SelectedIndexChanged += Handler;
checkBox.CheckedChanged += Handler;
```

Đặc biệt phải kiểm tra tất cả nút ATK, DEF, HP, MP và nút gửi item. Không kết luận tính năng hoạt động chỉ vì handler tồn tại trong `.cs`.

### Blocker B: mapping kho phân tán

Hiện có mapping ở nhiều nơi:

- `HienThiInfo`
- `GrvData_CellClick`
- `LayVatPhamTheoKho`
- `LayVatPhamHienTai` trong `ItemInfo`
- `btnDelete_Click`
- `btnKhoa_Click`
- các getter `GetItemID`, `GetItemOptionType`, `GetTinhNgo`...

Chỉ cần một nơi sai type là UI vẫn có thể hiển thị item nhưng xóa hoặc khóa item khác.

### Blocker C: xóa item phải theo đúng mảng và lưu

Mẫu tham chiếu của `RWSXB.XoaVatPham`:

```csharp
players.TuiOTrangBi[index].物品_byte =
    new byte[World.数据库单个物品大小];
players.初始化装备篮包裹();
players.LuuDuLieuNhanVat();
```

Với từng kho phải thay đúng mảng và đúng hàm init. Không gọi `制造RemoveItem()` cho thao tác GM nếu mục tiêu là xóa trực tiếp và lưu server-side.

### Blocker D: chuỗi cập nhật nhân vật chưa đầy đủ

Sau khi đổi stat, chuỗi tham chiếu từ `RWSXB` là:

```text
LuuDuLieuNhanVat
UpdateMoneyAndWeight
UpdateExperienceAndTraining
UpdateSkillsAndStatus
更新人物数据
更新HP_MP_SP
```

Không phải field nào cũng cần mọi hàm, nhưng dev phải chọn theo loại dữ liệu và ghi lại lý do. Với stat chiến đấu, tối thiểu phải tính lại status, gửi dữ liệu nhân vật, cập nhật HP/MP nếu liên quan và lưu DB.

### Blocker E: magic0 không có một format duy nhất

Các nhóm cần encoder riêng:

1. Magic0 cường hóa vũ khí.
2. Magic0 cường hóa áo giáp.
3. Magic0 nguyên tố 10 chữ số.
4. Magic0 Heaven.
5. Magic0 trang sức.
6. Magic0 áo choàng.
7. Magic0 lấy nguyên trạng từ database.

Không dùng phép chia/nhân 100 để sửa cường hóa cho mọi loại magic0. Với magic0 nguyên tố, phải parse từng vị trí chữ số, thay field cần đổi, rồi encode lại và validate round-trip.

---

## 7. Kiến trúc đề xuất cho Tool Add Item mới

### 7.1 Tách thành các lớp/module

```text
GMAddItemForm
  -> PlayerSessionSelector
  -> ItemCreationPanel
  -> ItemAttributeEncoder
  -> ItemMutationService
  -> StorageResolver
  -> PlayerRefreshService
  -> GMToolAuditLog
```

#### `StorageKind`

Enum hoặc class đại diện cho 14 loại kho. Không truyền số rời rạc trong toàn bộ form.

#### `StorageResolver`

API đề xuất:

```text
Resolve(Player player, StorageKind kind, int index)
GetItem(Player player, StorageKind kind, int index)
ClearItem(Player player, StorageKind kind, int index)
Refresh(Player player, StorageKind kind)
```

Một resolver duy nhất phải được dùng bởi xem, tìm kiếm, khóa, sửa, clone và xóa.

#### `ItemAttributeEncoder`

API đề xuất:

```text
EncodeOption(int optionType, int amount)
EncodeMagic0(ItemDefinition definition, ItemAttributes attributes)
DecodeMagic0(int magic0, ItemDefinition definition)
Validate(ItemDefinition definition, ItemAttributes attributes)
```

Bắt buộc có test encode -> decode -> encode cho từng loại magic0.

#### `ItemMutationService`

API đề xuất:

```text
AddToInventory(...)
Delete(...)
Bind(...)
Unbind(...)
ApplyAttributes(...)
Clone(...)
```

Service chịu trách nhiệm kiểm tra item tồn tại, slot hợp lệ, lock state, cập nhật object và gọi persistence.

#### `PlayerRefreshService`

Không gọi rải rác trong event UI. Tạo policy theo mutation:

```text
RefreshAfterInventoryMutation
RefreshAfterEquipmentMutation
RefreshAfterCharacterStatMutation
RefreshAfterWarehouseMutation
```

Mỗi policy ghi rõ gọi hàm nào.

### 7.2 Luồng add item chuẩn

```text
Chọn player
  -> kiểm tra online/session
  -> chọn item từ DB hoặc nhập ID
  -> chọn storage đích, mặc định túi nhân vật
  -> chọn loại item
  -> nhập thuộc tính
  -> Validate
  -> Encode
  -> kiểm tra slot và stack rule
  -> AddItemWithAttributes
  -> refresh client/server
  -> save
  -> ghi audit log
  -> hiển thị kết quả từng item
```

Không lấy slot rỗng trước khi biết nhánh item. Với item stack và item không stack phải có policy rõ ràng.

---

## 8. Thiết kế UI đề xuất

### Tab 1: Tạo item

- Player online: ComboBox có tìm kiếm.
- Item source: chọn từ DB hoặc nhập ID.
- Item preview: ID, tên, loại, stack/non-stack, giới hạn.
- Destination: luôn hiển thị `Túi nhân vật`, có thể mở rộng thành menu kho nếu server cho phép.
- Quantity: numeric input.
- Binding: checkbox.
- Duration: numeric input, `0 = không thời hạn` theo convention hiện tại.
- Nút `Validate`, `Preview payload`, `Add item`.

### Tab 2: Thuộc tính item

Chia thành group rõ ràng:

- Cường hóa.
- Thuộc tính nguyên tố.
- Option 1, 2, 3, 4.
- Tỉnh ngộ.
- Trung cấp.
- Phẩm chất/tiến hóa.
- Tứ linh.
- Chế độ `Theo database`.

Mỗi option nên có hai control:

```text
[Loại option] [Số lượng]
```

Không để dev phải biết mã magic. UI chỉ làm việc với model typed.

### Tab 3: Quản lý item theo kho

- Player.
- Storage selector: Đồ mặc, Đồ phụ, Túi chính, Túi phụ, Kho riêng, Kho chung, Pet, Heaven, áo choàng, hợp tổ, ngọc tinh thần, linh thú.
- Grid có cột: slot, item ID, tên, quantity, magic0, option 1..4, bind, serial.
- Hành động: xem, sửa, clone, xóa, bind, unbind.
- Confirmation luôn hiển thị `storage + index + item ID + serial`.

### Tab 4: Quản lý nhân vật

Đưa các module còn thiếu từ `RWSXB` vào nhóm có confirmation riêng:

- Sửa thông tin tổng quát.
- Cộng/trừ chỉ số.
- Dọn túi.
- Dọn trang bị.
- Dọn nhiệm vụ.
- Dọn trạng thái.
- Dọn võ công.
- Dọn khí công.
- Dọn thuốc.
- Thêm trạng thái bất thường.

Các thao tác phá hủy hàng loạt phải có preview số lượng affected và hộp xác nhận thứ hai.

### Tab 5: Batch job và audit

- Danh sách nhiều người chơi.
- Gửi cùng một item cho nhiều player.
- Kết quả từng player: success/fail/reason.
- Log thời gian, GM, player, storage, slot, item ID, serial, action, before/after.
- Nút export log nếu cần.

### Tab 6: Công cụ packet và VIP

Tách packet hex và VIP khỏi màn hình add item để tránh nhầm thao tác:

- Packet preview/length/checksum nếu protocol hỗ trợ.
- Gửi một player hoặc broadcast.
- VIP/bối cảnh với validation riêng.

---

## 9. Quy tắc validation bắt buộc

### Player

- Player phải tồn tại trong `World.allConnectedChars` nếu thao tác yêu cầu online.
- Không giữ object player cũ sau khi player logout/relogin; resolve lại theo UserName/World ID.

### Item

- `ItmeClass.GetItmeID(itemId)` phải khác null trước khi tạo.
- ID và quantity phải là số hợp lệ.
- Quantity phải tôn trọng `FLD_SIDE`/stack rule.
- Option amount phải có giới hạn và không overflow khi ghép mã.
- Cường hóa phải có giới hạn theo server, hiện các UI cũ thường dùng `0..99`.
- Tỉnh ngộ, trung cấp, phẩm chất, tứ linh phải có range rõ ràng.

### Storage/index

- Kiểm tra index theo đúng mảng được resolve.
- Không dùng giới hạn cứng `65`, `36` hoặc `60` ngoài đúng ngữ cảnh.
- Túi nhân vật chuẩn hiện có `0..95`; túi chính và túi phụ chỉ là hai vùng hiển thị.
- Kho mở rộng phải kiểm tra length thật của mảng.

### Mutation

- Ghi audit trước và sau mutation.
- Nếu refresh hoặc save lỗi, không báo thành công.
- Sau thao tác phải đọc lại item từ mảng để xác nhận kết quả.

---

## 10. Test plan và tiêu chí nghiệm thu

### 10.1 Add item

1. Item thường không stack: gửi quantity nhiều, xác nhận tạo đúng số slot.
2. Item stack: gửi quantity nhiều, xác nhận quantity đúng.
3. Item vũ khí với option 1..4.
4. Item áo giáp với option 1..4.
5. Item nguyên tố từng loại Hoả/Thủy/Phong/Nội/Ngoại/Độc.
6. Item nguyên tố stage thấp/cao và cường hóa `0`, `1`, `10`, `99`.
7. Tỉnh ngộ, trung cấp, phẩm chất, tứ linh.
8. Item khóa và không khóa.
9. Item có thời hạn.
10. ID không tồn tại, slot đầy, quantity âm, option overflow.

### Batch triển khai 2026-09-03 — Kết quả hiện tại

- [x] Thêm form `GMAddItemMaintenanceForm` và nút mở từ Tool Add Item.
- [x] Build triển khai thành công: `GS/bin/Debug/net461/RxjhServer.exe`.
- [x] Diagnostics trên các file mới/sửa: không có lỗi biên dịch trong editor.
- [x] Build isolated validation: `GS/bin/Debug/phase2-validation/RxjhServer.exe`.
- [ ] Runtime test chưa thực hiện trong phiên này; cần test trên nhân vật thử nghiệm trước khi thay bản đang chạy.
- [ ] `git diff --check` còn cảnh báo trailing whitespace do các file C# legacy dùng encoding/line ending không đồng nhất; không ảnh hưởng biên dịch, cần chuẩn hóa riêng trong batch formatting.

### 10.2 Storage operations

Với mỗi loại kho:

- Click item -> hiển thị đúng item.
- Xác nhận storage/index trên dialog.
- Xóa -> item ID phải về 0 trong đúng mảng.
- Reload -> item không xuất hiện lại.
- Relog/reload server -> item vẫn đã xóa.
- Khóa/mở khóa -> đúng item và đúng trạng thái.
- Sửa option -> chỉ đúng item thay đổi.

Các slot biên bắt buộc:

- Túi chính: `0`, `35`.
- Túi phụ: `36`, `95`.
- Đồ mặc: slot đầu, slot cuối thực tế.
- Kho riêng/chung: slot đầu, slot cuối.
- Kho mở rộng: slot cuối mỗi mảng.

### 10.3 Character stats

- Nhập ATK, bấm Add, relog và kiểm tra stat.
- Lặp lại cho DEF, HP, MP.
- Kiểm tra ô nhập không bị timer ghi đè.
- Kiểm tra `UpdateSkillsAndStatus`, `更新人物数据`, `更新HP_MP_SP` đã chạy.
- Kiểm tra không đọc nhầm ô @, @X, Coin hoặc Vàng.

### 10.4 Batch và audit

- Gửi cho một người lỗi không làm batch dừng toàn bộ.
- Log phải cho biết lý do fail.
- Không có thao tác thành công giả khi save thất bại.

---

## 11. Checklist code review cho mọi thay đổi sau này

- [ ] Đã tìm tất cả caller của handler/API chưa?
- [ ] Event Designer đã nối chưa?
- [ ] Type kho có tên rõ ràng chưa?
- [ ] Mapping chỉ nằm ở một resolver chưa?
- [ ] Index đã được kiểm tra theo length thật chưa?
- [ ] Có nhầm `Tag` UI với storage index không?
- [ ] Có dùng `制造RemoveItem` trong thao tác GM không?
- [ ] Có gọi đúng refresh/save không?
- [ ] Có log trước/sau mutation không?
- [ ] Có phân biệt magic0 thường và magic0 nguyên tố không?
- [ ] Có validate item ID bằng DB không?
- [ ] Có test slot `35`, `36`, `95` không?
- [ ] Có test relog/reload không?
- [ ] Build Debug thành công không?
- [ ] Build Release thành công trước khi triển khai không?
- [ ] Có cập nhật `GM_TOOL_REPORT.md` sau batch không?

---

## 12. Lộ trình triển khai đề xuất

### Phase 1: ổn định nền tảng

1. Tạo `StorageKind` và `StorageResolver`.
2. Chuyển xem/tìm/xóa/khóa/sửa sang resolver.
3. Xóa toàn bộ mapping type rải rác.
4. Thêm test slot biên.
5. Đồng bộ chuỗi refresh/save.

### Phase 2: ổn định encoder

1. Tạo model `ItemAttributes`.
2. Tách encoder magic0 theo loại item.
3. Tạo decoder để preview.
4. Validate round-trip.
5. Bỏ các phép ghép chuỗi trực tiếp trong UI.

### Phase 3: tách UI

1. Tách panel tạo item khỏi panel quản lý kho.
2. Tách quản lý nhân vật khỏi add item.
3. Tạo batch result và audit panel.
4. Thêm preview trước các thao tác destructive.

### Phase 4: bổ sung module RWSXB

1. Sửa nhân vật tổng quát.
2. Cộng/trừ stat tổng quát.
3. Clear inventory/equipment/quest/status/skill/qigong/pill.
4. Bind/unbind theo kho.
5. Packet tool và abnormal status.
6. Tìm/lọc player theo tên và ID.

### Phase 5: kiểm thử triển khai

1. Build Debug.
2. Build Release.
3. Chạy test trên player thử nghiệm.
4. Kiểm tra log/audit.
5. Backup executable hiện tại.
6. Triển khai và test relog.

---

## 13. Lệnh build và kiểm tra

Từ thư mục workspace:

```powershell
dotnet build GS\RxjhServer.csproj -c Debug --no-restore
dotnet build GS\RxjhServer.csproj -c Release --no-restore
```

Nếu executable đang chạy và bị khóa, build vào output tạm để kiểm tra mã:

```powershell
dotnet build GS\RxjhServer.csproj --no-restore -p:OutputPath="bin\Debug\validation\"
```

Bản triển khai chuẩn:

```text
GS\bin\Debug\net461\RxjhServer.exe
```

Không coi build thành công là bằng chứng runtime đúng. Bắt buộc chạy test storage/index, relog và đọc log GM.

---

## 14. Kết luận

`RWSXB` nên được dùng làm nguồn tham chiếu cho persistence, refresh, xóa và quản lý kho. `HPHaddITEM` nên giữ ưu thế về UI tạo item, encoder thuộc tính và preview, nhưng cần được tái cấu trúc quanh resolver kho và service mutation.

Việc quan trọng nhất không phải thêm nhiều nút vào form hiện tại. Việc quan trọng nhất là làm cho mỗi thao tác có đủ bốn thông tin rõ ràng:

```text
Player + StorageKind + Index + Mutation policy
```

Khi bốn thông tin này được quản lý tập trung, các lỗi “báo thành công nhưng không thay đổi”, “xóa nhầm kho”, “slot 15 trở lên crash”, “đọc nhầm ô @ khi cộng vàng” và “option có UI nhưng không chạy” sẽ có điểm kiểm soát rõ ràng.

---

## 15. Tiến độ triển khai thực tế

### Phase 1 — Storage resolver (đang triển khai)

- [x] Tạo `GS/RxjhServer/ItemStorageResolver.cs`.
- [x] Chuẩn hóa hằng số type: đồ mặc `0`, đồ phụ `1`, túi nhân vật `3`, kho riêng `4`, kho chung `5`, pet `8/9`, đồ thần `10`, kho mở rộng `11..14`.
- [x] Tách túi nhiệm vụ thành API riêng vì dữ liệu là `LoaiVatPhamNhiemVu[]`, không phải `LoaiVatPham[]`.
- [x] Tích hợp resolver vào `HPHCreateItem.LayVatPhamTheoKho`.
- [x] Tích hợp resolver vào `ItemInfo.LayVatPhamHienTai`.
- [x] Build validation thành công: `GS/bin/Debug/storage-resolver-validation/RxjhServer.exe`.

### Phase 2 — đang làm

- [x] Sửa mapping search result của túi nhân vật và kho mở rộng.
- [x] Chuyển lookup dialog và search sang `ItemStorageResolver`.
- [x] Chuyển ATK/DEF/HP sang các field bền vững `FLD_ADD_AT/DF/HP` theo `RWSXB`.
- [x] Đưa xóa item chuẩn qua `ItemStorageResolver.Clear` (tự refresh và lưu DB); túi nhiệm vụ giữ API riêng.
- [x] Thêm validation chung trước khi tạo item: player online, item tồn tại trong DB, quantity hợp lệ, cường hóa `0..99`.
- [ ] Chuyển khóa/sửa/clone sang service mutation chung.
- [ ] Kiểm tra lại payload `magic0` nguyên tố bằng decode/encode round-trip.

### Ghi chú dữ liệu chỉ số

- `TanCong_Them_ChuyenSinh`, `PhongNgu_Them_ChuyenSinh`, `SinhMenh_Them_ChuyenSinh` được load từ `FLD_ADD_AT/DF/HP` và được `RWSXB` lưu lại; đây là field chuẩn cho ATK/DEF/HP chỉnh từ GM.
- `NapTichLuyThemTanCong`, `NapTichLuyThemPhongThu`, `TichLuyNapTienThemHP` là field runtime liên quan trạng thái nạp tiền, không dùng làm dữ liệu chỉnh nhân vật lâu dài.
- `NhanVat_KhiCong_Them_MP` hiện không có cột `FLD_ADD_MP` tương ứng trong pipeline load/save đã kiểm tra; không được coi là stat MP bền vững cho đến khi có schema/API lưu rõ ràng.

### Quy tắc cập nhật tiến độ

Mỗi batch chỉ đánh dấu `[x]` sau khi build thành công. Nếu build hoặc test runtime thất bại, ghi thêm mục `FAIL` bên dưới, không xóa lịch sử cũ.

### Batch triển khai 2026-09-03 — Resolver, stats, maintenance

- [x] Thêm `ItemStorageResolver.cs` để gom mapping storage, clear item và refresh theo kho.
- [x] Sửa `HPHCreateItem` và `ItemInfo` dùng resolver cho lookup.
- [x] Sửa search result: túi nhân vật type `3`; áo choàng/hợp tổ/ngọc tinh thần type `11/12/13`.
- [x] Sửa ATK/DEF/HP dùng property lưu DB `TanCong_Them_ChuyenSinh`, `PhongNgu_Them_ChuyenSinh`, `SinhMenh_Them_ChuyenSinh`, theo `RWSXB`.
- [x] Bổ sung `GMAddItemMaintenanceForm.cs`, mở từ nút `Bảo trì nhân vật`, gồm dọn túi, trang bị, item/nhiệm vụ, trạng thái, võ công, khí công và thuốc công cộng.
- [x] Bổ sung validation đầu vào cho player, item ID, quantity và cường hóa.
- [x] Sửa tải pill: nạp dữ liệu khi mở nhân vật, bind `grvData` riêng cho pill và tách `dgvSearch` cho tìm kiếm.
- [x] Thêm chế độ thời hạn rõ ràng: checkbox `Vĩnh viễn` truyền `-1`; khi tắt phải nhập số ngày `> 0`.
- [x] Đối chiếu GMGJ: MP dùng `NhanVatThemToiDa_MP`, cùng field với nút tăng/giảm nội công của GMGJ.
- [x] Xóa item chuẩn đi qua `ItemStorageResolver.Clear`, tránh đường packet `制造RemoveItem` trong thao tác GM.
- [x] Build validation: `GS/bin/Debug/phase2-validation/RxjhServer.exe`.
- [ ] Chưa thêm MP persistence: codebase hiện chưa có cột load/save `FLD_ADD_MP`; cần quyết định schema/API trước khi triển khai.

### Rủi ro còn lại sau batch

- Các getter cũ trong `HPHCreateItem` vẫn là chuỗi `if/else` theo type; resolver mới đã áp dụng cho lookup/mutation nhưng chưa thay toàn bộ getter hiển thị.
- `ItemInfo.btnApply_Click` vẫn cần encoder/decoder riêng cho `magic0` nguyên tố; không được dùng công thức prefix chung cho mọi item.
- Các module `RWSXB` như packet tùy ý, abnormal status, lọc player theo ID và bind/unbind list view chưa được đưa vào UI mới.
- Cần test runtime với player thử nghiệm, đặc biệt slot túi `35/36/95`, relog sau add/delete và từng storage mở rộng.

---

## 16. Batch 2026-09-03 (round 3) — event treo, mapping kho và cờ thời hạn

### 16.1 Nguyên nhân gốc mới tìm được

**Blocker A xác nhận bằng số liệu.** Quét toàn bộ `HPHCreateItem.Designer.cs`: 27 `Button`, chỉ 17 nút có `Click`.
9 nút có handler trong `.cs` nhưng chưa nối event nên bấm không có phản ứng — đây là lý do người dùng
báo "cái cộng được cái không":

| Nút | Text | Handler | Trạng thái |
|---|---|---|---|
| `TrangBiPhu` | Trang Bị Phụ | `TrangBiPhu_Click` | đã nối |
| `TrangBiDoThan` | Thần | `TrangBiDoThan_Click` | đã nối |
| `button4` | Túi đồ | `Button4_Click` | đã nối |
| `button_NhiemVu` | Nhiệm Vụ | `Button_NhiemVu_Click` | đã nối |
| `button1` | Reload | `Button1_Click_1` | đã nối |
| `button_Tai_Lai_Name_User` | Load | `Button_Tai_Lai_Name_User_Click` | đã nối |
| `button2` | Kick ra | `Button2_Click` | đã nối + xác nhận |
| `button3` | Khóa TK | `Button3_Click` | đã nối + xác nhận |
| `cbType` | (combo loại item) | `CbType_SelectedIndexChanged` | đã nối (batch trước) |

Còn treo: `btnVipSetting` (không có handler) và `btnVipDelete` (handler chỉ là stub gửi thông báo).

**Panel thuộc tính bị ẩn khi chọn Vũ khí/Trang bị.** `FrmCreateItem_Load` đặt `grbTTCH.Enabled = false`
và chỉ `CbType_SelectedIndexChanged` mới mở lại; vì event chưa nối nên panel không bao giờ bật.
Nối event lại làm lộ hai lỗi mới trong chính handler đó, đã sửa:

- Nhánh `default` (index 0 = NONE — chính là đường add item thường) khóa `tbIDItem` và `groupAddLevel`
  → không nhập được ID item. Nay `tbIDItem` luôn mở, `groupAddLevel` do checkbox `STOP SET MEM` quản lý.
- Thiếu `case 3` ("Trang bị như trong database") nên chế độ này rơi vào `default`.

**Kết quả tìm kiếm map theo tên hiển thị.** `GrvData_CellClick` suy ra `LoaiKho` từ chuỗi tiếng Việt trong
cột `Kho`; nhánh `"Kho灵兽"` trả về `9` (kho pet) thay vì `14` (kho linh thú) → mở/xóa sai kho.
Nay `DataTable` mang thêm cột ẩn `LoaiKho` điền trực tiếp bằng hằng số `ItemStorageResolver`,
và danh sách quét đủ 12 kho (thêm đồ thần, sửa "Túi đồ" từ type 1 sang `Inventory`).

**Trang "Thần" của silhouette đọc sai mảng.** `LoadInventor` gọi `LoadItem(i, 2)`, mà type 2 là alias của
`TrangBiOHoTro` → trang này chỉ lặp lại 6 ô đầu của trang "Trang Bị Phụ". Nay trang 2 đọc
`TrangBiONgoc` (type 10) và `HienThiInfo` map cùng type để hiển thị và dialog luôn trùng ô kho.

**`ItemInfo.btnApply_Click` refresh sai kho.** Switch refresh còn dùng mapping cũ (`case 3` = kho chung)
nên sửa thuộc tính item trong túi nhân vật lại refresh kho chung, client không thấy thay đổi.
Hai switch refresh (`btnKhoa_Click`, `btnApply_Click`) nay gọi `ItemStorageResolver.Refresh`.

**`magic0` khi item chưa có cường hóa.** Nhánh fallback luôn dùng prefix vũ khí `10000000`;
nay chọn `20000000` cho giáp theo `FLD_RESIDE2 == 1`. Phần `(magic0/100)*100 + CH` giữ nguyên vì
đúng cho cả format thường 8 số và format nguyên tố 10 số (2 chữ số cuối luôn là cường hóa).

### 16.2 Cặp nút ↔ ô nhập trong nhóm `groupAddLevel`

Xác định bằng toạ độ Designer (nhóm "Dừng set chi số", mở/khóa bằng checkbox `STOP SET MEM`):

| Nút | Ô nhập | Field server | Lưu DB |
|---|---|---|---|
| Level | `textBoxAddLevel` | level nhân vật | có |
| Vàng | `textBoxAddDonate` | `Player_Money` | có |
| @ | `textBox_addCash` | `FLD_RXPIONT` | `LuuDuLieuCash` |
| @X | `textBox_addCashX` | `FLD_RXPIONTX` | `LuuDuLieuCash` |
| Coin | `textBox_addCoin` | `FLD_Coin` | `LuuDuLieuCash` |
| ATK | `textBox_add_ATK` | `TanCong_Them_ChuyenSinh` | `FLD_ADD_AT` |
| DEF | `textBox_add_DEF` | `PhongNgu_Them_ChuyenSinh` | `FLD_ADD_DF` |
| HP | `textBox_add_HP` | `SinhMenh_Them_ChuyenSinh` | `FLD_ADD_HP` |
| MP | `textBox_add_MP` | `NhanVatThemToiDa_MP` | **không có cột** |
| VH | `textBox_add_VH` | `Player_WuXun` | có |

Tên biến `textBoxAddDonate` là di sản; theo toạ độ nó nằm cạnh nút "Vàng" nên nút cộng/trừ vàng
đọc ô này là đúng (trước đây đọc `textBox_addCash` — chính là lỗi "điền Vàng lại lấy số của @").

### 16.3 MP: quyết định không thêm cột DB

`ATK/DEF/HP` bền vững vì `XWWL_UPDATE_USER_DATA_NEW` có tham số `@addat/@adddf/@addhp` ứng với
`FLD_ADD_AT/DF/HP`. Kiểm tra `sys.columns` của `TBL_XWWL_CHAR`: chỉ có 3 cột đó, **không có** `FLD_ADD_MP`.
`NhanVatThemToiDa_MP` là field buff nội công runtime (bị gán 0 khi load/hồi sinh) — GMGJ cũng dùng
đúng field này cho Tăng/Giảm nội công.

Muốn MP bền vững phải `ALTER TABLE` + sửa stored procedure dùng ở mọi lần lưu nhân vật; đây là thay đổi
schema trên DB đang chạy nên **không tự ý làm**. Trạng thái hiện tại: nút MP set runtime và MessageBox
nói rõ giá trị sẽ mất khi relog. Nếu muốn bền vững, các bước cần làm theo thứ tự:

1. `ALTER TABLE TBL_XWWL_CHAR ADD FLD_ADD_MP INT NOT NULL DEFAULT 0`.
2. Thêm `@addmp` vào `XWWL_UPDATE_USER_DATA_NEW` (giữ thứ tự tham số cũ).
3. Load trong `PlayersBes` cạnh `FLD_ADD_AT/DF/HP` vào property mới.
4. Cộng property mới vào công thức MP tối đa (`PlayersBes.cs:2283`).
5. Đổi nút MP sang property mới và bỏ ghi chú runtime.

### 16.4 Dọn dẹp

Đã bỏ 25 dòng log chẩn đoán đã hoàn thành nhiệm vụ trong `Players.cs`:
`[MOVE-ENTRY]`, `[MOVE-DBG]` (chốt lỗi chặn move vào túi phụ) và `[NPC-buy]` (chốt BUG-C mua NPC).

### 16.5 Còn lại sau batch này

- [ ] Runtime test: xóa item ở từng kho, slot biên `35/36/95`, relog sau add/delete.
- [ ] Trang "Thần" của silhouette: xác nhận 6 ô hiển thị đúng đồ thần (grid `picture_NTC1-6` + 9 ô động vẫn là nguồn đầy đủ 15 ô).
- [ ] `ItemInfo.btnApply_Click`: chưa có encoder riêng cho nguyên tố (đổi nguyên tố/stage vẫn phải xóa và tạo lại item).
- [ ] Getter hiển thị vẫn là `if/else`; đã bỏ nhánh `type == 11` chết và cho `GetKhoa` fallback qua resolver, nhưng chưa chuyển hết.
- [ ] `btnVipSetting` chưa có handler; `btnVipDelete` vẫn là stub.
