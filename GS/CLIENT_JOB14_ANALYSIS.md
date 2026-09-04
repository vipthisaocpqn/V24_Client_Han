# Phân tích khả năng nâng cấp 13 → 14 nhân vật (hệ phái) — V24 China

Ngày: 2026-09-04 (round-14). Nhu cầu GM: game đang 13 nhân vật, muốn thêm nhân vật 14 — cần nắm rõ client (model 3D, skill 3D, event, phó bản) trước khi làm.

---

## 1. "13 nhân vật" thực chất là gì (đối chứng server + DB)

`Player_Job` 1–13, gồm 2 nhóm:

| Job | Tên | Nhóm |
|---|---|---|
| 1–7 | Đao Khách, Kiếm Khách, Thương Khách, Cung Thủ, Đ.Phu (Y Sĩ), Sát Thủ (Ninja), Cầm Sư | 7 phái gốc |
| 8 | Hàn Phi Quan (nam only) | nhân vật phim |
| 9 | Đàm Hoa Linh | nhân vật phim |
| 10 | Quyền Sư | phái |
| 11 | Mai Liễu Chân | nhân vật phim |
| 12 | Lô Phong Lang (nam only) | nhân vật phim |
| 13 | Đông Lăng Thần Nữ (nữ only) | nhân vật phim |

Server switch tên + điều kiện giới tính: `Players.cs:29949+` (case 12 yêu cầu nam, case 13 yêu cầu nữ); tạo nhân vật: `创建人物` Players.cs:34611 — job từ byte 26 packet, giới hạn chỉ qua config `Cấm Tạo Nhân Vật` (config.ini hiện = 0 → **không chặn job nào**).

## 2. Manh mối quan trọng nhất: client có thể ĐÃ hỗ trợ sẵn >13

Đối chứng DB + YBi client cho thấy dữ liệu "job mở rộng" tồn tại sẵn cả 2 phía:

- `TBL_XWWL_KONGFU` có võ công **FLD_JOB = 15, 20, 21, 22** (4 skill mỗi loại): `Mảnh Lang Công Pháp`, `Cổ Long Thần Tích`, `Thần Hùng Tạo Luyện`...
- **YBi.cfg client có đầy đủ các võ công này** (`750100 Mảnh Lang Công Pháp`... trùng khớp PID tuyệt đối) + 251 võ công hệ thần thú tổ linh 700100-780103.
- Điều đó nghĩa là bản client này vốn dĩ là bản **13+ nhân vật bị khóa phần hiển thị/flow**, dữ liệu võ công thần công đã nằm sẵn.

## 3. Bản đồ nơi client xử lý job (đã bóc được)

| Thành phần | Vị trí | Cách client dùng |
|---|---|---|
| Võ công tên/mô tả | YBi.cfg (giải mã được) | theo FLD_PID — **đã có sẵn cho job 15/20/21/22** |
| Khí công | YBi.cfg (243 tên) | theo FLD_PID |
| Model/animation nhân vật | `datas/Mesh/CM?<số>.skin` + `datas/Animation/AMC?<số>.ani` | template trong exe: `%cM%c%c%04d.ani`, `MC%c%04d.ani` — prefix 2 chữ cái; hiện có CMA/CMB/CMD/CME/CMK/CMM/CMS/CMU (8 chính, ~495 skin mỗi loại) + CMH/CMZ (nhân vật phim?) + CMV/CMO/CML (ít) |
| Chọn trang phục | `datas/Mesh/%d.cloth` (template exe — folder hiện không có file .cloth, tạo theo số) | |
| Icon/vũ khí hiển thị | `datas/interface/DATA/jobinfo_icon1-8.bmp`, resource*.cfg (NHÓM C chưa giải) | |
| UI tạo nhân vật | `job_select_window.bmp` 257x225 | số slot hiển thị nằm trong code UI của exe |
| Job label/packet | exe dùng switch số học (cmp eax,5/6/7...) — RE tiếp để vẽ chính xác | |

## 4. Lộ trình đề xuất thêm nhân vật 14 (2 phương án)

### Phương án A — "Mở khóa nhân vật ẩn đã có sẵn" (KHẢ THI NHANH, rủi ro thấp)
Nếu mục tiêu là **thêm 1 nhân vật nữa để chơi ngay** (không cần hình model mới): dùng chính job đã có dữ liệu võ công KONGFU+YBi (**15/20/21/22**):
1. **GS**: thêm case trong switch tạo nhân vật + chuyển nghề cho job 14 (map sang FLD_JOB=15 chẳng hạn) — sửa vài chục chỗ case (đã có map mẫu case 12/13 kèm giới tính).
2. **DB**: KONGFU/SKILL đã có sẵn 4+4 skill; cần thêm item trang bị RESIDE1=14 (clone từ job gần nhất), FZQG phản khí công.
3. **Client**: YBi đã có tên võ công; model mượn 1 trong 8 prefix có sẵn (client render theo skin theo job — nếu job 14 không có skin riêng → mặc định/blank; cần đối chiếu bảng job→prefix trong exe).
4. **Vấn đề mở**: bảng job→model-skin trong exe (switch số học) cần RE để biết job 14 trỏ prefix nào — hoặc test thực tế: tạo job 14, vào game xem model rơi về default nào.

### Phương án B — Nhân vật hoàn toàn mới (model 3D mới + skill 3D mới)
Việc lớn — cần cả pipeline:
1. Model + animation mới: tạo bộ `CM?NNNNN.skin`/`AMC?NNNN.ani` (cần bộ công cụ 3D của Yulgoc hoặc convert — **chưa có**), hoặc mượn nguyên bộ skin nhân vật cũ đổi prefix.
2. Skill 3D/effect: `datas/EFFECT`, `datas/FX` — các file hiệu ứng theo skill ID (chưa bóc cấu trúc — cùng nhóm RE resource).
3. Event/phó bản: server Lua script (Script/) + bảng 任务数据 — thêm theo PID, không phụ thuộc 13/14.
4. RE exe: bảng job switch + UI slot tạo nhân vật (nới từ 13 → 14 nút) — cần 1-2 phiên RE chuyên sâu.

## 5. Kết luận + bước tiếp theo的具体

- **Việc "thêm nhân vật 14" khả thi ngay với Phương án A** vì: DB đã có võ công job 15/20/21/22 + YBi client đã có tên + server chỉ chặn bằng switch (không có hard-limit 13 ở tầng dữ liệu).
- Gói việc cần làm cụ thể (nếu GM duyệt Phương án A):
  1. RE xác định bảng job→skin prefix trong exe (mẹo: tìm switch `cmp eax, N` quanh offset 3934533 đã định vị — vùng code xử lý job).
  2. GS: thêm case 14 vào 创建人物 + 转职 switch + package spawn.
  3. DB: INSERT KONGFU/SKILL (nếu chọn FLD_JOB mới 14: clone từ 15/20/21/22 và đổi FLD_JOB=14), item trang bị RESIDE1=14, FZQG.
  4. Test client thật: tạo nhân vật 14 → vào game kiểm model/skill render.
- Phương án B để dành — cần build bộ công cụ 3D trước (hoặc thuê artist làm theo format .skin/.ani của Yulgang).

---

## 6. Triển khai Phương án A (round-15, 2026-09-04) — ĐÃ LÀM

**DB:**
- Tạo nhân vật test **`NhanVat14`** (job 14, account 001100 cùng AnhHao) — INSERT trực tiếp để test client trước khi đụng UI.
- Clone KONGFU job 15 → **job 14** (4 võ công Mảnh Lang, PID mới 751100-751103 để không đụng job 15).
- Clone SKILL job 4 (cung thủ) → **job 14** (12 khí công).

**GS (build 0 error, đã chạy PID 103556):**
- `RxjhClass.SetUserName`: case 14 — vũ khí mặc định 400204001 (cung phong ấn) + HP/MP gốc.
- `物品职业是否相符`: case 14 — mặc được item RESIDE1=0/14.
- `PlayersBes.cs`: **7 switch chỉ số chuyển sinh** thêm case 14 (fall-through dùng công thức case 13 Đông Lăng Thần Nữ — chỉnh cân bằng sau khi test).
- Võ công khởi tạo qua `GetWg` tra FLD_JOB=14 → tự nhận 4 võ công Mảnh Lang.

**Chưa làm (theo kết quả test):**
- Switch tên job khi chuyển nghề + lệnh `!chuyennhe manhlang` (alias).
- Chỉ số cân bằng riêng cho job 14 (đang mượn case 13).
- YBi.cfg client: đã có sẵn tên 4 võ công (750100-103 gốc) — bản clone 751100+ có thể hiển thị trống nếu client tra theo PID; **nếu cần thì append 4 record vào YBi.cfg bằng pipeline POC**.

## 7. Hướng dẫn TEST (user làm trên client thật)

1. Đăng nhập account test (cùng account của AnhHao) → **danh sách nhân vật phải hiện thêm `NhanVat14`** → nếu client render được dòng tên là bước 1 pass.
2. Chọn NhanVat14 vào game — quan sát: (a) model hiển thị ra sao (có thể trắng/default — vì client chưa có skin riêng job 14), (b) có skill/võ công Mảnh Lang trong bảng không (Bảng K), (c) treo đồ được không.
3. Báo lại kết quả từng mục để mình tính bước tiếp (RE bảng job→model trong exe để chỉ đúng skin, hoặc append YBi).

**Lệnh rollback nếu cần:** `DELETE FROM TBL_XWWL_Char WHERE FLD_NAME='NhanVat14'` + `DELETE FROM TBL_XWWL_KONGFU WHERE FLD_JOB=14` + `DELETE FROM TBL_XWWL_SKILL WHERE FLD_JOB=14` (kèm 3 file backup trong GS/).
