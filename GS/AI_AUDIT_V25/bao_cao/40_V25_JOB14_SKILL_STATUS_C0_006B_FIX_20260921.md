# V25 Job14 skill/qigong status wire fix — 2026-09-21

## Triệu chứng

Client V25 đã hiển thị danh sách võ công và khí công, nhưng không có nút/cơ chế cộng điểm. Runtime trước patch ghi `qigongPoints=324`, trong khi `PlayersBes.更新武功和状态()` vẫn gửi packet legacy `0x006B` bằng `SendPak`.

## Bằng chứng wire

- Capture remote V25 `CAP_UI_20260917_184808.../c0_inner_records.json`: `inner opcode=0x006B`, `body_bytes=1384`, `expanded_bytes=1392` (8 byte inner header + 1384 byte body), nằm trong outer `0x00C0`.
- Local trước patch: `GS2C CMD=0x006B`, frame 1508 byte, legacy body dài hơn remote 110 byte.
- Đối chiếu serializer cho thấy 1384 byte đầu là toàn bộ snapshot skill/status chung; 110 byte cuối là đuôi phản-khí-công của dialect V24 (`27 * 4 + 2`). Không được tự chèn đuôi này vào V25 `C0/006B` khi chưa có capture chứng minh.

## Thay đổi

File: `GS/RxjhServer/PlayersBes.cs`, method `更新武功和状态()`.

- V24 giữ nguyên `Client.SendPak(发包类, 27392, ID_ToanServerCuaNhanVat)`.
- V25 lấy serializer hiện tại, giữ đúng 1384 byte đầu, đóng gói qua `BuildV25C0Frame(0x006B, body, wordId)` và gửi bằng `SendFullPacket_V22`.
- Thêm marker `V25SKILL_STATUS_WIRE` ghi kích thước source/inner, số điểm khí công, số khí công thăng thiên, số phản khí công và các điểm liên quan.
- Không tự cộng điểm, không sửa DB, không thay đổi resolver học sách và không đổi đường V24.

## Build/runtime

- Rebuild canonical: PASS, 0 lỗi (các warning net461/legacy hiện hữu vẫn còn).
- Binary: `GS/bin/Debug/net461/RxjhServer.exe`, SHA-256 `1D7591FE1A25E34298C2184F2FAFF8F58B251DBA3494BB0F2D7CAE49224D5035`.
- GS đã dừng và khởi động lại PID `63868` lúc `16:31:53`; LS không bị thay đổi.
- Chưa tuyên bố gameplay PASS cho tới khi client đăng nhập lại và log có `V25SKILL_STATUS_WIRE` cùng UI cho phép cộng điểm.

## Test bắt buộc

1. Đăng nhập Job14 sạch, mở tab võ công và khí công.
2. Ghi nhận nút cộng điểm và số điểm hiển thị.
3. Thử cộng một điểm khí công cơ bản; kiểm tra `V25QIGONG_RX`/`V25QIGONG_TX`, điểm giảm đúng một và hiệu ứng cập nhật.
4. Thử một kỹ năng hỗ trợ; kiểm tra packet/handler và relog.
5. Nếu phản-khí-công vẫn không có nút, cần một capture remote có nhân vật sở hữu phản-khí-công; không mở rộng 110 byte vào C0/006B bằng suy đoán.
