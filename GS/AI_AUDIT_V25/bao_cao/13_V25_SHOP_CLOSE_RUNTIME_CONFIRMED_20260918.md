# V25 – Xác nhận fix đóng hội thoại sau khi mua item

## Trạng thái

**Đã xác nhận runtime thành công ngày 2026-09-18.** Client V25 mua item từ NPC,
đóng cửa sổ mua bán và bấm “Chấm dứt trò chuyện” thành công.

## Triệu chứng ban đầu

- Mở NPC và đóng shop khi chưa mua: hoạt động bình thường.
- Mua item thành công, tiền bị trừ và item vào túi, nhưng nút “Chấm dứt trò
  chuyện” không đóng hội thoại.
- Client vẫn gửi heartbeat `0x00B0`, vì vậy đây không phải mất socket.

## Bằng chứng đã xác định

Capture `.sof` cho thấy sau BUY client **vẫn gửi** `0x0090 action=2`; packet đã
đi tới GS nhưng phiên lỗi không có `0x0091` trả về. Vì vậy không sửa client và
không thay đổi kích thước `0x0093`, `0x0071` hay `0x007C` một cách suy đoán.

## Nguyên nhân/phạm vi lỗi trong GS

1. Handler `Players.打开商店()` định tuyến `0x0090` action=2 tới
   `关闭商店()`.
2. `关闭商店()` gọi `合成系统解锁()` trước khi gửi ACK `0x0091`.
3. Bản cũ truy cập trực tiếp `TuiOTrangBi[i].锁定`. Nếu một wrapper item null,
   exception có thể xảy ra trước ACK; exception bị bắt ở lớp shop nên socket
   không nhất thiết bị ngắt, nhưng client vẫn bị giữ state hội thoại.
4. Đồng thời `0x3073` có hai context: payload world-ready toàn 0 và payload
   sau BUY có PID khác 0. Bản cũ gửi `003C/00E0` cho cả hai, khác trace remote.

## Cách fix V25

- Làm `合成系统解锁()` null-safe, giới hạn tối đa 96 slot và ghi
  `V25SHOP_UNLOCK_NULL` khi phát hiện mảng/slot chưa có wrapper.
- Thêm checkpoint `V25CLOSE_TRACE` tại receive trước `ManagePacket`, dispatch
  case `0x0090`, trước/sau unlock, trước/sau gửi `0x0091`.
- Reset đầy đủ `NPC_DangThaoTac`, `IDThaoTac`, `KieuThaoTac`,
  `TrangDieuKhien`, `KieuHanhDongHienTai` sau khi đóng.
- Phân loại `0x3073` theo payload đã đối chiếu để tách world-entry khỏi
  post-BUY. **Đính chính 19/09/2026:** cả hai context đều không được làm GS tự
  phát `003C/00E0`. Với world-entry, chính client phát `0x003C` rồi `0x00E0`;
  GS trả `0x003D` qua handler `0x003C` hiện hữu. Payload post-BUY tiếp tục chỉ
  được phân loại và không kích hoạt handshake world-entry.
- Không đổi protocol V24, DB schema, stored procedure hoặc serializer item V24.

## Bằng chứng runtime thành công

Log canonical:

`D:\V24 cu\Truyen_ky\V24_China\GS\bin\Debug\net461\logs\封包_2026_09_18.txt`

Phiên lúc `10:46:32` ghi đủ:

```text
V25CLOSE_TRACE|stage=before_manage|op=0x0090|action=2|shopId=3
V25CLOSE_TRACE|stage=dispatch_case144|op=0x0090|action=2|shopId=3
V25CLOSE_TRACE|stage=before_unlock|shopId=3|array=96
V25CLOSE_TRACE|stage=after_unlock|shopId=3
V25CLOSE_TRACE|stage=before_send91|action=2|shopId=3|wireLen=38
V25CLOSE_TRACE|stage=after_send91|action=2|shopId=3|wireLen=38
V25SHOP_CLOSE|phase=state_reset|npcAfter=0|operationAfter=0|shopOperationAfter=0
GS2C|CMD=0x0091|LEN=38|...
```

Không có `V25SHOP_UNLOCK_NULL` trong phiên thành công. Vì vậy null wrapper là
điểm phòng vệ cần thiết và là nghi phạm đã được kiểm tra, nhưng log phiên này
không chứng minh riêng nó đã phát sinh; điều được chứng minh chắc chắn là toàn
bộ receive → dispatch → reset → ACK đã hoàn tất và client đóng hội thoại.

## Kiểm chứng build

- Solution: `D:\V24 cu\Truyen_ky\V24_China\GS\RxjhServer.sln`
- Configuration: `Debug|Any CPU`
- Kết quả: **0 lỗi**, warning cũ của dự án.
- Binary canonical: `D:\V24 cu\Truyen_ky\V24_China\GS\bin\Debug\net461\RxjhServer.exe`

## Ghi chú cho lần sửa sau

Đây là **V25-specific fix**. Khi sửa tiếp, phải giữ nguyên đường V24 và kiểm tra
log marker trước khi thay đổi packet. Nếu lỗi lặp lại, đối chiếu thứ tự sáu
marker `V25CLOSE_TRACE` thay vì bắt thêm packet remote ngay lập tức.
