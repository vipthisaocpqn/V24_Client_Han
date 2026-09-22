# Báo cáo 54 — Xác minh runtime cổng cooldown 1.000 ms Job14 V25 sau relog

Ngày: 2026-09-22

RUN_ID: `RUN_20260922_1420_JOB14_COOLDOWN_SPAM`

Kết luận: **PASS — CONFIRMED** cho phạm vi bàn giao (`7000103`/`7000104` liên tục).
Cổng 1.000 ms đang sống trên GS mới; không còn request hợp lệ >1.000 ms nào bị loại.

## Điều kiện run

- GS: `RxjhServer.exe` PID `45728`, build sau fix báo cáo 53, start `14:14:06`,
  SHA256 `9AA6573CA1D028BE09ED1AAECF7E21B7A5ED84EF839685BF454F438B3D39C903`,
  lắng nghe `1991/9001/9911`.
- LS: PID `50796`.
- Client: `YGOnline.exe` PID `15084`, đăng nhập sạch lúc `14:18:48`.
- Nhân vật: `bachphongdan` (job 14, entity `300`, map 101), vào world ~14:19.
- Log chứng cứ: `GS/bin/Debug/net461/logs/封包_2026_09_22.txt`.

## Kết quả định lượng (từ 14:14 tới 14:24:09)

- Tổng request `0x0009`: 82 (66× `7000104`, 4× `7000103`, 6× `7000101`, 6× đánh thường).
- Reject: **3**, tất cả `reason=base_cooldown|requiredMs=1000`, `elapsedMs` =
  754 / 983 / 477 — đều dưới 1 giây, tức bấm dồn trong 1 s bị chặn đúng thiết kế.
- **0 reject** ở dải `elapsedMs ∈ [1000, 1500)` — trước fix dải này bị loại với
  `requiredMs=1500` (mẫu 1068/1136/1421 ms lúc 13:42).
- Mọi cast được nhận đều có `C0/000A` ngay trong cùng giây và `0x0561` sau ~1 s
  (`delaySource=attack_confirmation`), khớp baseline remote 1.010–1.092 s.
- AOE `7000104` hoạt động: 105 packet `000A` / 49 cast đầu ≈ 2.1 mục tiêu/đòn,
  damage riêng cho từng mục tiêu.
- Đánh thường (skill=0) và NPC phản đòn (`V25NPC_ATTACK_APPLY`) hoạt động bình
  thường trong toàn bộ phiên.

## Chuỗi test theo yêu cầu bàn giao

1. `14:20:12–14:23:46` — spam `7000104` liên tục (17 cast trong đoạn 14:23,
   tổng 66 cast): nhận hết ở khoảng cách ≥1 s; 3 reject chỉ ở bấm dồn <1 s.
2. `14:23:50–14:24:01` — `7000101` × 5: nhận hết.
3. `14:24:03–14:24:09` — `7000103` × 3 (cộng 1 cast 14:19:44): nhận hết.

## Phân loại từng skill

- `7000104`: CONFIRMED — bằng chứng spam dày đặc + reject floor 1000 ms.
- `7000103`: CONFIRMED trong phạm vi test (4/4 cast được nhận, cùng gate
  `Players.cs:41743` và cùng tập `IsV25Job14NativeMartialSkill`).
- `7000101`: nhận 6/6 cast ở khoảng cách ≥2.5 s; chưa có mẫu ở dải
  1000–1250 ms (FLD_TIME của skill này). Nếu cần chứng minh riêng dải đó thì
  bấm thêm; không thuộc yêu cầu hiện tại.
- `7000102`: chưa được bấm trong phiên này (0 request); policy cùng đường,
  cooldown hiệu dụng dự kiến 1320 ms theo DB.

## Trạng thái còn mở

- `MugongH source over`: vẫn là nhánh resource/index client riêng, chưa xử lý.
- Mật độ phát lại `C0/006B` (GS phát lặp trạng thái skill, có lúc 3 lần/giây)
  là ứng viên riêng cho cảm giác khựng — điều tra sau, không trộn vào thay đổi này.

## Hồi quy

Không thấy hồi quy: damage, AOE, đánh thường, hiệu ứng, NPC phản đòn đều đúng
so với baseline. Không có thay đổi mã/DB trong run này (chỉ chạy test).
