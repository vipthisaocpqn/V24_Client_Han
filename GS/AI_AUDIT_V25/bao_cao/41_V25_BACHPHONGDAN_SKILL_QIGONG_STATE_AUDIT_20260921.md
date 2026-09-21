# V25 Job14 – audit trạng thái skill, khí công và phản khí công của `bachphongdan`

Ngày: 2026-09-21  
Phạm vi: DB `rxjhgame`/`PublicDB`, GS local V25, client V25.  
Nguyên tắc: chỉ đọc và đối chiếu; chưa ghi sửa DB, chưa seed blob học giả.

## 1. Trạng thái nhân vật trong DB

Đọc trực tiếp `dbo.TBL_XWWL_Char` với `FLD_NAME=N'bachphongdan'` cho kết quả:

| Trường | Giá trị |
|---|---:|
| `FLD_JOB` | 14 |
| `FLD_JOB_LEVEL` | 11 |
| `FLD_LEVEL` | 160 |
| `FLD_POINT` (điểm khí công chưa dùng) | 324 |
| `FLD_反制气功点` | 0 |
| `DATALENGTH(FLD_SKILLS)` | 30 byte |
| `DATALENGTH(FLD_KONGFU)` | 0 byte |
| `DATALENGTH(FLD_升天气功)` | 0 byte |
| `DATALENGTH(FLD_反制气功)` | 0 byte |

Diễn giải: nhân vật đang có điểm khí công cơ bản để cộng, nhưng chưa có bản ghi võ công đã học, chưa có bản ghi khí công thăng thiên đã học và chưa có phản khí công đã học. Đây là trạng thái dữ liệu “chưa học”, không phải bằng chứng danh mục bị thiếu.

`FLD_JOB_LEVEL=11` cũng có ý nghĩa: phản khí công chỉ được nạp sau mốc thăng chức 12 trong loader hiện tại. Không được tự tạo 27 bản ghi phản khí công cho nhân vật bậc 11.

## 2. Đối chiếu danh mục máy chủ

- `PublicDB.dbo.TBL_XWWL_SKILL` có 12 dòng `FLD_JOB=14`. Các PID là `40,41,42,44,45,48,184,46,47,43,49,140`; đây là bộ kỹ năng cơ bản Job14 và có tên/thuộc tính đầy đủ.
- `PublicDB.dbo.TBL_XWWL_KONGFU` đã có các họ võ công V25 được kiểm chứng: `7000405, 7000406, 7000407, 7000601, 7000602`. Không được kết luận “thiếu toàn bộ skill” chỉ vì `FLD_KONGFU` của nhân vật rỗng.
- `PublicDB.dbo.升天气功` có 11 vật phẩm/khí công V25 `1000002200..1000002210`, tương ứng các PID khí công `479,481,482,483,484,485,486,487,583,646,647`. Loader V25 đã có nhánh nhận diện dải item này dù cờ nghề cũ 1..13 bằng 0.
- `PublicDB.dbo.TBL_XWWL_FZQG` có đủ 27 PID phản khí công `2001..2027`. Việc học/nạp vẫn phải đi qua mốc thăng chức và đường lưu hiện hữu.

## 3. Đối chiếu GS và wire V25

`PlayersBes.cs::更新武功和状态()` đang tuần tự hóa điểm khí công, 12 khí công cơ bản, các võ công đã học, khí công thăng thiên và phản khí công. Với V25, 1.384 byte đầu được bọc thành `0x00C0 -> inner 0x006B`, đúng hợp đồng remote đã giải nén. Log login mới nhất đã ghi `qigongPoints=324`, `inner=0x006B`, `innerBodyLen=1384`; vì vậy snapshot trạng thái đã được gửi, không phải đang rơi về frame V24 plain.

`Players.cs::加气功点()` nhận yêu cầu `0x0043`, giải mã mục tiêu theo layout V25 đã đối chiếu và trả `0x00C0 -> 0x0044`. Không được đổi cặp ID trùng trong body `0x0044`: remote đã chứng minh cặp này là đúng.

## 4. Kết luận hiện tại

1. Danh mục DB/server có dữ liệu cần thiết cho audit; không cần import lại hàng nghìn PID.
2. `bachphongdan` chưa có bản ghi học skill/khí công trong DB, nên các ô võ công/khí công có thể không có nút cộng. Điểm 324 chỉ chứng minh còn điểm, không tự tạo bản ghi kỹ năng.
3. Phản khí công chưa được phép kết luận lỗi vì nhân vật mới ở bậc 11 và có 0 điểm phản khí công.
4. Chưa có căn cứ để ghi trực tiếp các blob `FLD_KONGFU`, `FLD_升天气功`, `FLD_反制气功`; ghi tay sẽ tạo trạng thái học giả và có thể làm hỏng UI/đăng nhập như đợt thăng chức trước.

## 5. Kế hoạch phục hồi có kiểm soát

### Bước A – khí công cơ bản

Trong client, chọn đúng một ô khí công cơ bản đã có trong snapshot và bấm cộng một điểm. Đối chiếu `V25QIGONG_RX`, `V25QIGONG_TX`, `V25SKILL_STATUS_WIRE`, sau đó relog và kiểm tra `FLD_SKILLS`/`FLD_POINT`. Nếu không có `0x0043` thì lỗi nằm ở client/UI; nếu có request nhưng bị reject thì dùng log reject để sửa GS.

### Bước B – một khí công thăng thiên V25

Dùng đúng vật phẩm `1000002200` qua luồng item/skill của GS, không chèn blob. Xác nhận log `V25JOB14_QIGONG|phase=learn_gate`, item bị tiêu thụ đúng, một record PID `479` được tạo, lưu DB và còn sau relog. Chỉ sau khi mẫu đầu tiên PASS mới mở rộng các PID `481..647`.

### Bước C – võ công

Không map nhiều sách vào một PID chỉ để “có icon”. Cần xác định từng sách Job14 ↔ PID võ công có dữ liệu trong YBi/mugong và gọi đường học hiện hữu (`LearnSkill`/book handler) để tạo record `FLD_KONGFU` hợp lệ. Các PID không có dữ liệu client phải bị log/reject, không seed mù.

### Bước D – phản khí công

Chỉ test sau khi nhân vật đạt bậc 12 bằng luồng thăng chức hợp lệ. Khi đó `储存反制气功()` mới được phép tạo bộ 27 record zero-level; sau đó dùng một điểm phản khí công và kiểm tra save/relog.

## 6. Không thay đổi trong audit này

- Không sửa DB.
- Không tự cấp skill/khí công/phản khí công.
- Không đổi framing `0x006B`/`0x0044`.
- Không thay đổi đường V24.

Trạng thái: **audit hoàn tất; bước tiếp theo là test một điểm khí công cơ bản trên nhân vật hiện tại, rồi mới phục hồi từng loại dữ liệu bằng đường GS hợp lệ.**
