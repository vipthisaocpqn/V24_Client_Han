# Báo cáo 55 — Điều tra giả thuyết "C0/006B phát lại quá dày gây khựng" — REJECTED

Ngày: 2026-09-22

RUN_ID: `RUN_20260922_1426_006B_DENSITY_INVESTIGATION`

Kết luận: **Hypothesis REJECTED — không áp dụng patch nào.** Mật độ `C0/006B`
của GS local khớp baseline server V25 gốc; trong combat cả hai đều không gửi
`006B`. Giả thuyết không còn là ứng viên gây cảm giác khựng.

## Phương pháp

1. Định lượng `inner=0x006B` trong `GS/bin/Debug/net461/logs/封包_2026_09_22.txt`
   (marker `V25_INIT_TIMELINE|stage=send_c0`).
2. Truy call-site: toàn bộ gửi `006B` V25 đi qua `PlayersBes.更新武功和状态()`
   → `BuildV25C0Frame(0x006B, ...)` (`PlayersBes.cs:18591`).
3. Đối chiếu baseline remote thật: capture
   `D:\HKV25\HKF_V25_2\CAP_UI_20260917_184808_V25_login_..._vao_map\c0_inner_records.json`
   bằng `tools/v25_006b_density_audit.py`.

## Bằng chứng

### Phiên combat (14:20:12–14:24:09, sau khi vào world)

- `0x006B`: **0 lần gửi** trong suốt 82 request đánh (báo cáo 54). GS không
  phát lại skill status khi spam skill.

### Khởi tạo world (14:19:18–14:19:27, chuỗi login_stage)

- Local: 151 frame C0 init; `006B` ×9 (682 ms trong chuỗi `login_stage`, 6588 ms
  trong khối bootstrap equipment `0x0076/0x0064`, còn lại rải trong flood
  entity).
- Remote (server gốc, 107 record C0 cho cả phiên login→map): `006B` ×10
  (outer_frame_index 24, 29, 42, 47, 50, 53, 77, 82, 85, 94 — cũng dày đặc ở
  giai đoạn init).

→ Chênh lệch 9 vs 10: **khớp baseline**. "3 lần/giây" mà bàn giao ghi nhận là
burst init bình thường mà server gốc cũng làm.

### So sánh toàn bộ inner op khi init (local vs remote)

| inner op | local (14:19) | remote (login capture) | đánh giá |
|---|---|---|---|
| 0x0074 (entity) | 90 | 48 (48 entity, 0 dup) | remote cũng flood; chênh lệch có thể do số entity/vị trí khác nhau — UNKNOWN, cần đối chiếu theo entity-id |
| 0x006B (skill status) | 9 | 10 | khớp |
| 0x0087 | 8 | 9 | khớp |
| 0x0076 (equip effect) | 6 | 3 | local gấp 2, gồm cả body 3864 và 3072 — cần xem lại nếu có dấu hiệu khác |
| 0x0064 | 5 | 5 | khớp |
| 0x0069 | 6 | 13 | local ít hơn |
| 0x0071, 0x009E, 0x053D, 0x0081, 0x00A0, 0x007C | ~khớp | 1–2 | khớp |

`0x0074` đã được nhận diện là entity packet trong báo cáo 14 (mục việc đối chiếu
`0x0067`/`0x0074` theo entity-id); không phải skill status.

## Hồi quy

Không có thay đổi mã/DB trong điều tra này. Tool mới chỉ đọc:
`tools/v25_006b_density_audit.py`.

## Việc còn mở (không thuộc giả thuyết này)

1. `MugongH source over` — nhánh resource/index client riêng, chưa xử lý.
2. Đối chiếu entity-id `0x0074`/`0x0067` local vs remote — đã là mục việc của
   báo cáo 14; chỉ theo đuổi khi có dấu hiệu client xử lý sai theo entity.
3. Nếu cảm giác khựng vẫn còn sau báo cáo 53/54, ứng viên tiếp theo phải được
   tách bằng trace mới (client-side frame timing), không suy diễn từ mật độ
   packet init.
