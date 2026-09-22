# 44 — V25 Job14: trợ thủ ghi đè võ công `7000101`

Ngày: 2026-09-21
Phạm vi sửa: V25 Job14; hai đường tự học võ công của trợ thủ/auto promotion. Không đổi V24, nghề khác, packet hay schema DB.

## Triệu chứng

- Học/cộng `7000101` rồi relog: skill vẫn được lưu và load đúng.
- Đánh được một vài lần, sau đó mọi yêu cầu đánh vẫn đến GS nhưng bị từ chối `skill_not_owned`.
- Số lần đánh được thay đổi giữa các phiên vì phụ thuộc thời điểm người chơi bật trợ thủ, không phụ thuộc cooldown.

## Chuỗi bằng chứng

1. `10:08:25..10:08:26`: `V25JOB14_SKILL_PERSIST` lưu lần lượt level 1, 2 và 3.
2. `10:09:48`: `V25DB_ROW` đọc lại `FLD_KONGFU` có đầu blob `25D06A0003000000`, tức `7000101`, level 3.
3. `10:10:19`: combat PASS, `V25JOB14_SKILL_COMBAT|phase=consume_mp`, level 3, trừ 10 MP.
4. `10:10:48`: client gửi `0x1918`, `ManagePacket case=6424`; handler `江湖小助手()` gọi `AutoChuyenNghe(this)`.
5. Ngay sau đó GS phát ba thông báo học legacy `0x0046`.
6. Từ `10:10:50`, client vẫn gửi `0x0009`, nhưng GS ghi `V25JOB14_SKILL_COMBAT_REJECT|reason=skill_not_owned|skillPid=7000101`.

Kết luận: client không ngừng gửi và cooldown không làm mất skill. Chính nhánh trợ thủ đã thay đổi mảng võ công trong RAM.

## Nguyên nhân gốc

`AutoChuyenNghe()` và `假人LearnSkill()` quét `World.TBL_KONGFU` theo `FLD_JOB == Player_Job` rồi gọi `LearnSkill(type,index)`.

DB legacy gắn bốn PID thú nuôi `750100..750103` với `FLD_JOB=14`. Trong đó `750101` có cùng `type=0/index=1` với skill người chơi native `7000101`. Khi bật trợ thủ:

```text
VoCongMoi[0,1] = 7000101
        ↓ AutoChuyenNghe / 假人LearnSkill
VoCongMoi[0,1] = 750101
        ↓ lần lưu nhân vật kế tiếp
FLD_KONGFU không còn 7000101
```

Đây là lỗi phân loại subsystem: `750100..750103` là skill thú nuôi, không phải võ công người chơi Job14 V25.

## Cách sửa

- Thêm policy thuần `V25Job14SkillPolicy`.
- Chỉ với `isV25 && Player_Job == 14`, chặn bốn PID `750100..750103` khỏi hai đường tự học người chơi.
- Giữ cho `7000101` và các `7000xxx` native đi qua bình thường.
- V24 Job14 legacy và mọi nghề khác giữ hành vi cũ.
- Hai điểm gọi đều ghi marker `V25JOB14_SKILL_AUTO_SKIP` để runtime chứng minh nhánh chặn đã chạy.

File chính:

- `GS/RxjhServer/V25Job14SkillPolicy.cs`
- `GS/RxjhServer/Players.cs` — `假人LearnSkill()` và vòng quét cuối `AutoChuyenNghe()`.

## Unit/regression test

Script: `GS/AI_AUDIT_V25/tests/Test-V25Job14SkillPolicy.ps1`

PASS các hợp đồng:

- nhận diện đúng cả bốn PID thú nuôi;
- V25 Job14 từ chối tự học cả bốn PID;
- V25 Job14 vẫn cho `7000101`;
- V24 và nghề khác không đổi;
- mô phỏng slot `0/1` xác nhận `7000101` không bị ghi đè;
- cả hai đường tự học trong `Players.cs` đều gọi policy và có log.

Kết quả: `PASS V25 Job14 skill auto-learn regression suite`.

## Build và tiến trình

- VS2022 MSBuild, `Debug|Any CPU`: **PASS, 0 lỗi, 134 warning legacy**.
- SHA-256 GS: `48BBE5BC186F73994E33AE0C41A07208C8A483F1417C2A7AC05B35BC37873DC6`.
- GS canonical mới: PID `78332`.
- LS canonical vẫn chạy: PID `50796`.

## Runtime còn phải xác nhận

Do bản cũ đã ghi đè và lần lưu sau đã loại `7000101` khỏi blob nhân vật, bản sửa không tự bịa/khôi phục skill trong DB. Cần học/cộng lại `7000101`, rồi:

1. Relog, xác nhận level còn nguyên.
2. Bật trợ thủ để tạo đúng trigger `0x1918` từng gây lỗi.
3. Đánh liên tiếp nhiều mục tiêu hoặc mục tiêu đủ HP.
4. Relog lần nữa.
5. PASS khi có `V25JOB14_SKILL_AUTO_SKIP` cho `750100..750103`, không còn `skill_not_owned` cho `7000101`, và DB/client vẫn giữ đúng level.

Trạng thái: **unit/build/startup PASS; runtime gameplay chờ người dùng test**.
