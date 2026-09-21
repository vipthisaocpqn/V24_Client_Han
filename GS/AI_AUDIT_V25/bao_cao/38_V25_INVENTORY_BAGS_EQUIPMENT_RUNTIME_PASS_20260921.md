# V25 inventory, bags và equipment - mốc runtime PASS 2026-09-21

## Kết quả được người kiểm thử xác nhận

- Item trong túi chính render đúng.
- Ba biểu tượng túi event, túi phụ và túi áo choàng/thời trang xuất hiện.
- Item trong các túi render đúng.
- Trang bị tháo/mặc lại được và hiển thị đúng vị trí.
- Sau relog, trang bị vẫn ở vị trí đã mặc và không còn bản sao trong túi.

## Ba nguyên nhân gốc đã sửa

### 1. Main inventory bị hỏng khi nén LZF

Compressor tìm back-reference trong cửa sổ 32768 byte trong khi wire LZF chỉ
mang offset 13 bit, tối đa 8192 byte. Snapshot inventory lớn có thể sinh stream
không giải nén được và client bỏ toàn bộ túi chính.

Bản sửa giới hạn cửa sổ ở 8192, kiểm tra round-trip trước khi gửi và chỉ dùng
literal-only fallback nếu round-trip thất bại.

### 2. Sáu record túi phụ trợ bị lệch hai byte

Frame plain `0x0071` body 553 có subtype `C0` tại frame offset 12 và record đầu
ngay tại offset 13. Bản cũ ghi từ offset 15 nên PID/quantity của mọi activator
bị dịch byte; client không thể nhận diện icon túi.

Bản sửa ghi sáu record ở `13,105,197,289,381,473`.

### 3. Trộn lẫn action slot, canonical slot và wire record

V25 dùng ba không gian vị trí khác nhau. Việc áp dụng một bảng hoán vị chung làm
item sau relog xuất hiện sai ô hoặc mất khỏi UI.

Bản sửa giữ:

- canonical slot cho runtime và DB;
- action slot gốc cho ACK `0x001B`;
- layout riêng cho `C0/00A0` và `C0/0076`;
- mapping theo phiên chỉ được ghi sau khi thao tác mặc/swap thật sự thành công.

Riêng `0x00A0` phải ghi đủ bốn leading records tại
`body+144/+236/+328/+420`; vùng record còn lại bắt đầu ở `body+512`.

## Phạm vi tương thích

- Các nhánh thay đổi là V25-only.
- Không thay schema DB và không ghi action slot trực tiếp vào blob item.
- Không thay contract V24.
- Không dùng PID hard-code để quyết định vị trí trang bị.

## Mốc rollback

Commit mã nguồn đã xác nhận:

```text
2f6ea571bae610adb0be9e32ce0b202b5f9ac0f1
fix(v25): checkpoint verified inventory and equipment flow
```

Đây là mốc quay lại nếu các thay đổi V25 sau này làm hỏng inventory, icon túi
hoặc vị trí trang bị. Binary runtime được người kiểm thử xác nhận có SHA-256
`81B97D6B51313E16A9DDEE9D9206EF4E7CAC0E605A5A1941F4C83C1F39A81BAB`.
