# V25 Job14 - triển khai võ công thứ ba 7000103 và kế hoạch phục chế phần còn lại

Ngày: 2026-09-22

## 1. Baseline đã được chấp nhận

Người dùng đã xác nhận runtime trong game:

- Đánh thường Job14: PASS.
- `7000101`: PASS.
- `7000102`: PASS.

Không được thay đổi lại packet combat, giới hạn tầm đánh hoặc hai skill này khi phục chế các skill tiếp theo nếu chưa có bằng chứng regression.

## 2. Có cần bắt remote cho từng skill không?

Không. Một skill đánh đơn thông thường có thể được triển khai khi bốn nguồn độc lập đã đồng thuận:

1. YBi V25 xác nhận PID, class 23, cấp và bậc chuyển chức.
2. `mugong.cfg` xác nhận ba cấp, yêu cầu level/exp, MP và damage.
3. Client có asset hiệu ứng đúng PID.
4. Skill thuộc cùng dialect combat đã được runtime xác nhận: `0x0009 -> C0/000A -> 0x0561`.

Phải bắt remote bổ sung trước khi triển khai nếu skill thuộc một trong các nhóm sau:

- AOE, nhiều mục tiêu hoặc có target-selection khác skill đánh đơn.
- Buff/debuff, hỗ trợ, di chuyển, trạng thái hoặc skill không gây damage trực tiếp.
- Skill theo phe/chuyển chức/thăng thiên khi stage hoặc điều kiện học còn mơ hồ.
- Client asset/YBi/mugong không đồng thuận, hoặc local test khác hành vi dự kiến.

## 3. Bằng chứng cho 7000103

Client V25:

- PID `7000103`, tên `Huyết Vũ Bạo - Đấu`.
- Class `23`, level học đầu `40`, stage `2`.
- Ba cấp chính xác:
  - L1: level 40, exp 32000, MP 22, damage 125.
  - L2: level 48, exp 50000, MP 26, damage 150.
  - L3: level 56, exp 115000, MP 31, damage 160.
- Asset tồn tại: `7000103.amd`, `7000103_H.amd`, `7000103_sh.amd`.

Capture remote cũ đã có request học/nâng skill `0x0045` mang PID `7000103`. Capture này chưa có combat `7000103`, nên kết quả gameplay vẫn phải được test local và chưa được gọi PASS từ build.

## 4. Thay đổi đã triển khai

### DB PublicDB

Thêm migration có kiểm tra contract và rollback theo marker:

- `migrations/20260922_v25_job14_skill_7000103.sql`
- `migrations/20260922_v25_job14_skill_7000103_rollback.sql`

Record đã đọc lại thành công:

```text
PID=7000103
job=4 (namespace tương thích Job14 hiện hành)
jobLevel=2
type/index=0/3
effect=203
targetCount=1
damage=125;150;160
maxLevel=3
```

Các field timing legacy được đặt ở mức tương thích 1000 ms và được ghi rõ là chưa phải timing remote byte-exact. Combat vẫn chịu gate 1500 ms hiện hành đã runtime ổn định với hai skill đầu; không hạ cooldown trong đợt này.

### GS

`Players.cs` đã mở rộng riêng cho V25 Job14:

- Catalog native nhận `7000103`.
- Progression chính xác `48/50000` và `56/115000`.
- MP chính xác `22/26/31`.
- Dùng cùng wire combat/effect đã xác minh của `7000101/7000102`.
- Không đưa `750100..750103` của thú nuôi vào catalog player skill.
- Không thay hành vi V24.

### Regression

Tạo `Test-V25Job14NativeMartialCatalog.ps1` để khóa:

- Catalog ba skill native hiện tại.
- Progression và MP của `7000103`.
- Contract DB và marker rollback.
- Cấm lẫn family pet `75010x`.

Các suite đều PASS:

```text
Test-V25Job14SkillPolicy.ps1
Test-V25Job14CombatWire.ps1
Test-V25Job14CombatRangePolicy.ps1
Test-V25Job14NativeMartialCatalog.ps1
```

VS2022 Community MSBuild `Debug|Any CPU`: PASS, 0 lỗi; còn các warning legacy hiện hữu.

Canonical runtime:

```text
GS PID=51364
GS ports=1991,9001,9911
GS SHA256=7CA181E446388FC88A88B6A81AA6CC09788B1E6D47DDC9689010009DA266DB46
LS PID=50796
```

Startup marker lúc `09:07:32` xác nhận GS mới đã nạp `dbRows=1378`; số lượng tăng đúng một record so với baseline `1377`. Trước migration, trace `08:51:23-08:51:24` đã ghi hai lần client thật gửi yêu cầu học `7000103` nhưng GS từ chối đúng lý do `missing_TBL_XWWL_KONGFU_row`. Đây là bằng chứng trực tiếp rằng record vừa bổ sung giải quyết đúng gate thiếu dữ liệu, không phải thêm một skill client không yêu cầu.

## 5. Test gameplay bắt buộc cho 7000103

1. Relog Job14 và xác nhận đánh thường, `7000101`, `7000102` không regression.
2. Học `7000103` ở level/stage phù hợp; xác nhận L1 xuất hiện.
3. Nâng L2/L3 nếu đủ exp; kiểm tra đúng mốc level/exp.
4. Đánh một quái sống được nhiều hit; xác nhận animation, damage và MP lần lượt `22/26/31`.
5. Relog; skill và level phải còn nguyên.
6. Bật helper rồi đánh tiếp; skill không được family pet ghi đè.

Marker cần thấy:

```text
V25JOB14_SKILL_LEARN_APPLY
V25JOB14_SKILL_PERSIST
V25JOB14_SKILL_COMBAT
V25JOB14_COMBAT_WIRE|phase=000A
V25JOB14_COMBAT_WIRE|phase=0561
```

## 6. Kế hoạch phần còn lại

Triển khai theo từng checkpoint, không bulk-import toàn bộ 47 record:

1. Nhóm cơ bản cùng family: `7000103`, sau PASS mới đến `7000104`, rồi `7000105`.
2. Nhóm `70002xx/70003xx`: phân loại target/effect trước; skill có hành vi đặc biệt phải có remote.
3. Nhóm `70004xx/70005xx/70006xx`: đối chiếu phe, stage và sách học; không dùng các mapping LOW chưa được chứng minh.
4. Nhóm thăng thiên `70041xx..70062xx`: chỉ làm sau khi chức nghiệp/thăng chức Job14 ổn định và có bằng chứng remote theo từng stage.
5. Mỗi skill phải đi qua: client evidence -> migration + rollback -> policy/test -> build/startup -> gameplay/relog -> mới đánh dấu PASS.

## 7. Runtime acceptance

Người dùng đã xác nhận `7000103` hoạt động ổn định. Ba trace launcher được cung cấp còn cho thấy PID little-endian `27 D0 6A 00` xuất hiện xuyên suốt luồng học và combat:

```text
trace 1: 0045 learn=6, 0009 attack=5, 0561 effect=4
trace 2: 0045 learn=6, 0009 attack=10, 0561 effect=11
trace 3: 0045 learn=6, 0009 attack=11, 0561 effect=13
```

Sai lệch số lượng request/effect không tự động là mất packet vì trace có cả request cooldown/death và các frame PID khác; điều quyết định là người dùng đã xác nhận gameplay ổn định và mỗi phiên đều có cả request đánh lẫn effect `0x0561` cho đúng PID.

`7000103` hiện ở trạng thái: **runtime PASS** và trở thành baseline cùng `7000101/7000102`.
