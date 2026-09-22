# Báo cáo 56 — Giải mã capture remote 7000105: xác minh wire học/dùng skill, thiếu contract login

Ngày: 2026-09-22

RUN_ID: `RUN_20260922_1450_7000105_CAPTURE_VERIFY`

Nguồn chứng cứ:

- `D:\HKV25\HKF_V25_2\CAP_UI_20260922_110005_V25_thao_t_c\` (41 frame, học skill)
- `D:\HKV25\HKF_V25_2\CAP_UI_20260922_110138_V25_thao_t_c\` (521 frame, dùng skill)
- Baseline đối chiếu: `CAP_UI_20260917_184808_...` (login sạch, 10× `006B`)
- Log client: `Client\log2.txt` (phiên local 14:18–14:41)
- Tool xác minh: `tools/v25_7000105_capture_verify.py`

## 1. CONFIRMED — Delta 006B khi học, đúng từng byte

`006B`#0 (frame 14, trước khi học) → `006B`#1 (frame 21, sau khi học), cùng 1384 byte:

- Chỉ 5 byte thay đổi: `[108, 109, 110, 402, 554]`
- `+108..110`: `00 00 00` → `29 D0 6A` (PID 7000105 = 0x6AD029 LE; byte 111 vẫn `00`)
- Record 8 byte tại offset 108: `29 d0 6a 00 00 00 00 00`
- `+402`: `00` → `01` (level hiện tại = 1)
- `+554`: `00` → `03` (level tối đa = 3)

Slot client xác nhận: martial `type=0/index=5`. Khớp chính xác tuyên bố của luna.

## 2. CONFIRMED — Wire dùng skill (12× 7000105 + 1× đánh thường)

Từ `skill_capture_analysis.json` + `skill_capture_events.csv` (capture 110138):

- C→GS `0x0009` 24 byte: `target@+0, skill_id@+4 (29 d0 6a 00), xyz@+8..+19`
- GS→C `C0/000A` sau **25–116 ms**: `damage u32@+8`, `skill_id u32@+48`
- GS→C outer `0x0561` sau **1019–1113 ms**: `target@+0`, `u32@+4` (HP-candidate
  của mục tiêu: 100/120), `damage u32@+8`
- Tương quan 1:1:1 cho cả 13 đòn, **không có lần bị từ chối nào**.
- Delay effect khớp baseline remote đã biết (1.010–1.092 s).
- Damage quan sát 427–578 (một đòn 578 nghi là crit) so với bảng gốc 202 —
  đã qua công thức (STR/def/var), chỉ ghi nhận là candidate.
- Entity id người chơi trên remote = 38; mục tiêu 10041–10109, 10730, 10737.

## 3. CONFIRMED — Vùng skill-table của 006B ổn định giữa các phiên

So chữ ký byte giữa baseline 17/9 và 22/9 (khác phiên, khác ngày):

- `baseline#0 vs baseline#5` (cùng phiên): chỉ 2 byte volatile `[12, 16]`
- `baseline#0 vs pre-learn` (khác phiên 5 ngày): 29 byte volatile
  `[12..68]` (mảng u32 timer/buff bước 4), `[704]`, `[1092..1102]`, `[1152, 1156]`
- **Vùng bảng skill (trong đó có offset 108/402/554): 0 khác biệt**
- `pre-learn vs post-learn`: đúng 5 byte của mục 1

→ Tiêu chí so sánh cho build local: **so vùng skill-table + delta 5 byte**,
không yêu cầu toàn bộ body 006B giống nhau.

## 4. MISSING — Contract login sau khi đã học (chưa capture được)

- Capture 110138: **0× `006B`**, bắt đầu giữa world (chỉ 0074×340 + combat),
  không có chuỗi init.
- Capture 110005: học skill trong cùng phiên (pre-learn → post-learn), không
  có relog.

Đây chính là dữ liệu "006B lúc đăng nhập khi 7000105 đã tồn tại" — nguyên nhân
regression lần trước (client treo ở lần đăng nhập kế tiếp). **Chưa đủ điều kiện
bắt đầu sửa DB/GS.**

## 5. MugongH source over — nhiễu có sẵn, không liên quan 7000105

`log2.txt` (phiên local 14:18–14:41, mọi thứ hoạt động bình thường):

- 167 dòng `MugongH source over : NNNN`, N ∈ [8934, 9163] — ngoài dải 700010x
- Bắn xen kẽ ngay giữa các cast `7000101–7000104` thành công và di chuyển
- Log phiên remote 11:00 đã bị ghi đè bởi các phiên sau → phân loại
  STRONG_EVIDENCE (chưa CONFIRMED trên remote), nhưng đủ để tách khỏi
  phạm vi 7000105.

## 6. Bổ sung — xác minh handshake học skill 0x0045/0x0046 (raw frames.csv)

Phiên 110005, `frames.csv` (đúng 1× mỗi chiều):

- `0x0045` C→GS (frame 12, packet 330 byte, body 316): header 12 byte
  (`aa 55 44 01 | c8 01 00 00 | 45 00 | 3c 01`), **body +0 =
  `29 d0 6a 00` (PID 7000105)** — CONFIRMED.
- `0x0046` GS→C (frame 22, packet 338 byte, body 324): **body +0 = 0
  (thành công — candidate), body +4 = 1 (level hiện tại)** — CONFIRMED.
  Lưu ý: response **không echo PID** trong 16 byte đầu — builder local phải
  khớp điều này.
- "Luyện tập giảm 1.200": khớp yêu cầu L1 trong bảng đã xác nhận; chưa trích
  được packet stat tương ứng → phân loại LIKELY, không chặn.

Hệ quả phạm vi triển khai local: ngoài serialize 006B lúc login, GS local còn
phải có handler `0x0045` (validate level 15 + 1.200 luyện tập) → trả `0x0046`
(result=0, level=1) → cập nhật 006B live đúng 5 byte → ghi 8 byte vào
FLD_KONGFU.

## Việc tiếp theo (bắt buộc trước khi sửa DB/GS)

Một phiên remote ngắn (~30 giây, không cần combat):

1. Bắt đầu capture **trước khi login**.
2. Login → danh sách nhân vật → vào map bằng nhân vật đã học 7000105.
3. Mở bảng võ công (tùy chọn), dừng capture.

Pass criteria: `006B` init chứa record 8 byte tại offset 108 (`29 d0 6a 00 ...`),
`+402=01`, `+554=03`; client vào world bình thường. Sau đó mới triển khai
migration + policy theo đúng gates đã chốt.
