# Báo cáo 57 — Contract login 7000105 CONFIRMED; sửa tool capture bỏ stream GS

Ngày: 2026-09-22

RUN_ID: `RUN_20260922_151500_RELOG_CAPTURE_RECOVERY`

Nguồn chứng cứ: `D:\HKV25\HKF_V25_2\CAP_UI_20260922_151500_V25_thao_t_c\`
(pcap gốc không đổi; bản giải mã đầu bị lỗi phân loại, đã re-finalize sau khi sửa tool).

## 1. KẾT QUẢ CHÍNH — Contract login sau relog: CONFIRMED

Pass criteria đã chốt trước đó, đối chiếu trực tiếp trên 9× `006B` init:

- `006B#0..#8` (body 1384 byte, không đổi kích thước so baseline):
  - offset +108: `29 d0 6a 00 00 00 00 00` (PID 7000105, record 8 byte) — **có mặt ngay ở login đầu tiên**
  - +402 = `01` (level hiện tại 1), +554 = `03` (level tối đa 3)
- Client vào map bình thường (marker "Đã vào map" 15:15:35), không treo.
- Phát hiện bổ sung: `006B#8` (frame cuối phiên) có `+402 = 02` — server remote
  cập nhật skill lên **level 2 giữa phiên** trên wire. Hành vi này là mẫu tham
  chiếu cho gói update level của GS local.
- Bố cục slot quan sát thêm: `7000101@92`, `7000102@96`, `7000105@108`;
  offset 100/104 bằng 0 (char remote chưa học 7000103/7000104). Khớp mô hình
  "type=0/index=5" — 5 slot 4 byte, 7000105 chiếm slot 5.

→ **Đủ điều kiện triển khai** migration + policy `7000105` theo gates đã chốt
(báo cáo 56). Không cần bắt lại.

## 2. Sự cố capture và nguyên nhân gốc

Triệu chứng lúc giải mã đầu: 310 segment, 37 KB payload nhưng chỉ **2 frame**,
`00C0=0`, cảnh báo `no_006B_init_frame`.

Điều tra (segments.jsonl + flows.json):

- Auto-detect lúc bắt chỉ thấy LS 29904 (chưa có kết nối GS) → gán nhầm
  `gs_port=29904=ls_port`, capture rơi vào fallback host-wide (đúng, dữ liệu đủ).
- `finalize_session` phân loại stream **theo cổng đã cấu hình**: stream GS thật
  (tcp_stream=1, cổng 29901) bị coi `OTHER` và bị loại vì `endpoint_mode != "auto"`
  (v25_capture_session.py, dòng cũ 1297). Dữ liệu nằm nguyên trong pcap.

Cứu dữ liệu ngay bằng reassemble + parse thủ công (script tạm, đã dọn):
GS→C 143 chunks → 35.653 byte, **0 gap, 0 overlap, 211/211 frame complete**,
163 C0, 9× `006B` (mục 1); C→GS 22 chunks → 28 frame request login.

## 3. Sửa tool (đã áp dụng + kiểm chứng)

1. **Phân loại theo nội dung khi cổng không tin cậy**: khi capture dùng fallback
   host-wide (`capture_filter_warning`) hoặc `endpoint_mode == "auto"`, stream
   `OTHER` không còn bị loại mà được `choose_auto_protocol` phân loại GS/LS theo
   nội dung khung.
2. **Ghi cổng thực tế lúc stop**: `manifest["observed_established_ports"]`
   (những phiên mới) — lúc stop client đã trong world nên thấy đúng cổng GS,
   hỗ trợ đối chiếu khi auto-detect lúc start chỉ thấy LS.

Kiểm chứng: self-test pass; re-finalize phiên 151500 → **241 frame** (từ 2),
`00C0=163`, `006B=9`, 27 vị trí PID Job14 trong quick check, không còn cảnh báo
`no_006B_init_frame`, grade `needs_review` chỉ còn 2 issue có sẵn
(dumpcap_stats_missing, duplicate_service_ports_fallback).

Các tính năng B1–B4 đã chứng minh giá trị trong phiên này: 5 log client được lưu
tự động, phân tích skill tự tạo, quick check bắt đúng sự cố, cảnh báo hiển thị.

## 4. Việc tiếp theo

Triển khai `7000105` theo kế hoạch đã chốt (báo cáo 56, mục 6 + gates):

1. Migration DB có marker riêng + rollback (8 byte record; không đụng 10 skill baseline).
2. Policy riêng `7000105` (đánh đơn, L1: level 15 + 1.200 luyện tập, MP 2, damage 202);
   handler `0x0045` → `0x0046` (result=0, level=1, không echo PID) → update
   `006B` live đúng 5 byte.
3. Serialize `006B` lúc login có record tại slot 5; so vùng skill-table + delta
   5 byte với capture này (không yêu cầu cả body giống).
4. Test theo cấp: học L1 bằng client → so 006B → relog → pass mới lên L2 → L3;
   hồi quy đánh thường + 7000101–7000104 sau mỗi cấp.
