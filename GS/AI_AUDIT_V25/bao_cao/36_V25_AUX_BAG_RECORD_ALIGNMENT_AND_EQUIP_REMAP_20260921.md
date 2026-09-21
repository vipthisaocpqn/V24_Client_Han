# V25: sửa lệch record túi 0071 và remap slot mặc trang bị

Ngày: 2026-09-21  
Phạm vi: GS canonical, chỉ nhánh client V25

## Kết quả phân tích runtime

Phiên mới xác nhận inventory chính đã render sau bản sửa LZF. Hai lỗi còn lại
độc lập với inventory chính:

1. Item ở ô hiển thị 29 là PID `900803069`, `FLD_RESIDE2=5` (giày). Client
   gửi yêu cầu mặc từ inventory slot 27 đến wear slot hiển thị 0. Layout nội bộ
   của GS chỉ chấp nhận loại 5 tại `TrangBiDaMacTrongO[4]`; slot 0 đang chứa
   trang phục `910304001`. Vì vậy handler cũ bỏ qua thao tác.
2. Frame túi phụ plain `0x0071` dài 567 byte của remote có body 553 byte:
   `subtype C0 + 6 record × 92 byte`. Record đầu bắt đầu tại frame offset 13.
   Code local trước đó diễn giải nhầm hai byte đầu của global ID (`1E 00` trong
   template remote) thành header, rồi ghi record ở offset 15/107/199. Kết quả
   là PID và quantity của cả ba activator bị lệch hai byte trên wire, nên client
   không render biểu tượng event/phụ/áo choàng dù `FLD_HNITEM` đúng.

## Bằng chứng byte

Remote (đọc record từ offset 13):

```text
slot 0 PID 1008002684 qty 1
slot 1 PID 1600001    qty 1
slot 2 PID 1008001507 (activator cloak)
slot 3..5 empty
```

Local cũ khi đọc đúng offset 13 cho ra PID rác:

```text
slot 0 PID 3866886144 qty 65536
slot 1 PID 1778450432 qty 65536
slot 2 PID 3789750272 qty 65536
```

Đây là bằng chứng trực tiếp rằng lỗi nằm ở alignment của serializer, không
phải thiếu DB item, thiếu activator hay thiếu độ dài frame.

## Bản sửa

- `PlayersBes.BuildV25AuxBagPlain0071()`:
  - giữ subtype `C0` tại offset 12;
  - ghi đủ sáu record tại `13,105,197,289,381,473`;
  - ba record đầu lấy từ `TuiBaLo/FLD_HNITEM`, ba record sau để rỗng;
  - bỏ giả định sai `C0 1E 00` là prefix cố định;
  - marker `V25BAG_AUX_LAYOUT` ghi rõ subtype, sáu offsets và PID.
- `Players.操作背包栏物品()`:
  - nếu V25 gửi wear slot không hợp lệ với `FLD_RESIDE2`, tìm slot nội bộ hợp
    lệ duy nhất bằng `装备位置是否正确()`;
  - chỉ remap khi có đúng một slot hợp lệ; loại có hai slot như nhẫn/bông tai
    không bị tự chọn;
  - không hard-code PID và không đổi nhánh V24;
  - marker `V25ITEM_SLOT_REMAP|phase=equip` ghi slot yêu cầu và slot đã giải.

## Build/runtime

- VS2022 MSBuild `Debug|Any CPU`: PASS, 0 lỗi (warning legacy giữ nguyên).
- Binary canonical SHA-256:
  `584CFDF40C402775C873BF9F7F10DD725D451CBD599C506AB72AD599DB9379E3`.
- GS giao diện: PID `69336`, `Responding=True`, listeners `1991/9001/9911`.
- LS: PID `50796`, giữ nguyên.

## Xác minh runtime cuối ngày 2026-09-21

Người kiểm thử đã xác nhận trực tiếp:

1. Túi chính và item bên trong render đúng.
2. Ba biểu tượng túi event, túi phụ và túi áo choàng/thời trang đều xuất hiện.
3. Item thử nghiệm có thể tháo xuống và mặc lại; luồng remap ghi nhận dạng:

```text
V25ITEM_SLOT_REMAP|phase=equip|requestedDestinationSlot=0|resolvedDestinationSlot=4|pid=900803069|reside2=5
```

4. Sau relog, item vẫn thuộc đúng một container, không có bản sao trong inventory.
5. Frame túi dùng layout đã sửa:

```text
V25BAG_AUX_LAYOUT|subtype=0xC0|records=6|recordOffsets=13,105,197,289,381,473
```

Trạng thái: **RUNTIME/UI PASS** cho ba icon túi và alignment sáu record. Việc
client dùng action slot khác canonical slot vẫn phải đi qua lớp remap V25; không
được ghi action slot trực tiếp vào blob DB.
