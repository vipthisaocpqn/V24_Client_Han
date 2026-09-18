# V25 – Đối chiếu lại lỗi treo hội thoại sau khi mua item

## Hiện tượng cần xử lý

Nếu chỉ mở shop rồi đóng, nút kết thúc hội thoại hoạt động. Nếu mua một item,
đóng cửa sổ shop rồi kết thúc hội thoại, client vẫn giữ hội thoại NPC.

## Bằng chứng đã có

- Remote: `D:\HKV25\HKF_V25_2\CAP_UI_20260917_203418_V25_thao_t_c`.
- Local trước bản vá: log canonical `封包_2026_09_18.txt`, phiên khoảng `00:10`.
- Chuỗi remote sau mua: `0x0093` 150 byte → `00C0/0x0071` →
  `00C0/0x007C` → `00C0/0x056F`.
- Remote không có frame legacy `0x000D` trong chuỗi mua này.
- Remote `0x0093`, body+44, quantity/state: `00 00 00 01` (hoặc `...02`).
- Remote `0x0093`, body+58, reserved: `00 00`.
- Local trước vá: body+44 là `01 00 00 01`, body+58 là `01 0E 0B 00`;
  đây là dấu hiệu ghi little-endian chồng lấn và ghi slot túi vào field reserved.
- Local trước vá còn phát `0x000D` sau giao dịch, dù nhánh V25 đã định hướng dùng
  snapshot inventory `00C0/0x0071`.

## Sửa source đã áp dụng

File `D:\V24 cu\Truyen_ky\V24_China\GS\RxjhServer\Players.cs`:

1. `买卖物品(...)` chụp profile `isV25` một lần cho toàn bộ giao dịch.
2. Với V25, ghi quantity đã chuẩn hóa sau khi stack bằng 4 byte **big-endian**
   tại raw template offset 54 (wire body+44), không ghi legacy offset 57.
3. Với V24, giữ nguyên offset/serializer gốc tại raw offset 58.
4. Với V25, giữ field raw offset 68 (wire body+58) bằng `00 00`; V24 vẫn ghi
   slot như trước.
5. `GuiVatPhamMoiVaoTui(...)` có guard V25 và ghi marker
   `V25ITEM_DELTA_SUPPRESS`, không phát frame `0x000D` trong flow snapshot.

Các thay đổi trên không đổi DB schema, stored procedure, tên cột hay giao thức
V24.

## Kiểm chứng build

- Đã dừng đúng EXE canonical trước build: `D:\V24 cu\Truyen_ky\V24_China\GS\bin\Debug\net461\RxjhServer.exe` (PID cũ 23548).
- Build `D:\V24 cu\Truyen_ky\V24_China\GS\RxjhServer.sln`, cấu hình Debug/Any CPU: **exit 0**, không có lỗi biên dịch.
- Binary mới: `D:\V24 cu\Truyen_ky\V24_China\GS\bin\Debug\net461\RxjhServer.exe`.
- Đã khởi chạy lại đúng binary canonical ở chế độ có giao diện, PID hiện tại `30256`.
- Static checker `AI_AUDIT_V25\scripts\kiem_tra_frame_shop_v25.ps1`: các kiểm tra
  frame ACK 38B, catalog C0, không `000D` và reserved field zero đều đạt.

## Trạng thái runtime

Chưa tuyên bố đã hết treo cho tới khi test bằng client V25 trên binary mới và
đối chiếu log:

1. Có `V25SHOP_WIRE_EXT|op=0x0093` với body+44 là `00 00 00 NN` và reserved
   body+58 là `00 00`.
2. Có `V25ITEM_DELTA_SUPPRESS` và không có `V25SEND ... op=0x000D` trong cùng
   giao dịch.
3. Sau đó có `00C0/0x0071`, `00C0/0x007C`, `00C0/0x056F` và close
   `0x0091 action=2` 38 byte.
4. Client thực tế đóng được cửa sổ hội thoại sau khi mua.

## Cập nhật runtime sau kiểm thử

Đã kiểm thử thành công trên binary canonical ngày 2026-09-18. Log
`封包_2026_09_18.txt` lúc `10:46:32` ghi đủ `V25CLOSE_TRACE` từ
`before_manage` đến `after_send91`, sau đó `GS2C CMD=0x0091 LEN=38` và state
`npcAfter=0|operationAfter=0|shopOperationAfter=0`. Client đã đóng được hội
thoại sau khi mua item. Chi tiết nguyên nhân, checkpoint và giới hạn bằng chứng
được ghi tại `13_V25_SHOP_CLOSE_RUNTIME_CONFIRMED_20260918.md`.
