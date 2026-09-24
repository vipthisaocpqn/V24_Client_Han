# V25 Job14 — sửa lỗi không cộng được điểm skill thăng thiên (2026-09-23)

## Triệu chứng

Sau khi dùng sách `1000002215`, client hiện hai skill `7004101` và `7004102` ở level 0 nhưng bấm dấu `+` không tăng được điểm.

## Bằng chứng

- GS đã lưu đúng hai record level 0 và sau relog đọc lại được:
  `V25JOB14_MARTIAL_BOOK|phase=learned_group_member|skillPid=7004101/7004102|level=0`.
- Khi bấm dấu `+`, log GS không có `V25JOB14_SKILL_LEARN_RX` cho hai PID. Vì vậy ở phiên lỗi client chưa phát `0x0045`; không được kết luận vội rằng GS từ chối điểm.
- Tuy nhiên source GS cũng có một lỗi độc lập: `TryGetUpgradeRequirements()` chỉ trả kết quả cho `7000601/7000602`; toàn bộ nhóm skill sách `7004101..7006202` rơi khỏi policy V25.

## Thay đổi

`RxjhServer/V25Job14AscensionSkillPolicy.cs` nay:

- giữ nguyên bảng bảy rank đã xác minh cho `7000601/7000602`;
- thêm gate nâng cấp mười rank cho 14 PID nhóm sách `7004101..7006202`;
- dùng đúng `FLD_LEVEL`, `FLD_NEEDEXP`, `FLD_每级加历练` và `FLD_JOBLEVEL` của migration V25 đã đọc lại từ DB;
- giới hạn `currentLevel < 10`, không đụng V24.

Test regression `Test-V25Job14AscensionSkillPolicy.ps1` đã PASS, gồm:

- `7004101` level 0 → yêu cầu chức 6, level 110, exp 800000;
- `7004102` level 1 → level 110, exp 1300000;
- level 10 không còn bước nâng cấp;
- toàn bộ test cũ của `7000601/7000602`, AOE/single-target và persistence vẫn PASS.

## Giới hạn bằng chứng hiện tại

Sửa GS này chỉ xử lý nhánh server khi client thật sự gửi packet học skill. Phiên lỗi chưa có `V25JOB14_SKILL_LEARN_RX`, nên nếu sau khi restart GS client vẫn không phát packet thì còn thiếu contract client `Client/mugong.cfg` cho `7004101/7004102`; khi đó phải bổ sung từ bản client/remote đã xác minh, không tự đoán byte.

## Kiểm thử tiếp theo

1. Restart GS canonical sau build.
2. Relog Job14 đã học sách `1000002215`.
3. Bấm `+` một lần ở `7004101`, rồi `7004102`.
4. Kiểm tra log có `V25JOB14_SKILL_LEARN_RX`, `V25JOB14_ASCENSION_RANK_TRANSITION` và điểm/exp giảm đúng.
5. Nếu không có `...SKILL_LEARN_RX`, giữ nguyên DB/GS và chuyển sang xác minh `mugong.cfg` client.
