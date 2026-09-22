# V25 Job14 - sửa đánh thường lúc được lúc không do giới hạn khoảng cách

Ngày: 2026-09-22

## 1. Triệu chứng

- Skill Job14 hoạt động ổn định hơn, nhưng đánh thường có lúc gây sát thương/hiện hiệu ứng và có lúc không.
- Client vẫn gửi yêu cầu tấn công `0x0009`; đây không phải lỗi nút đánh ngừng phát packet.
- Các lần bị lỗi dừng trước `V25ATTACK_APPLY`, vì vậy không thể chỉ tiếp tục sửa `C0/000A` hoặc `0x0561`.

## 2. Bằng chứng runtime

Log canonical `GS/bin/Debug/net461/logs/封包_2026_09_22.txt` cho thấy Job14 gửi yêu cầu đánh quái ở nhiều khoảng cách:

- Các khoảng cách trong ngưỡng 80 như `39.16`, `65.42`, `69.98` đi tiếp tới `V25ATTACK_APPLY`, `C0/000A` và `0x0561`.
- Các yêu cầu hợp lệ do client phát ở khoảng `88.67`, `108.05`, `111.32`, `116.64`, `127.01`, `173.79`, `177.89`, `188.06` bị dừng trước bước áp sát thương.
- Một yêu cầu ở khoảng `6.83` vẫn bị từ chối vì mục tiêu đã có HP bằng 0. Điều này xác nhận không được quy mọi lần từ chối về lỗi khoảng cách.

`攻击怪物检测()` trước bản vá không có nhánh Job14. Job14 vì thế rơi vào `default` và dùng:

```ini
其他职业打怪距离=80
```

Trong khi runtime đã có contract khoảng cách riêng cho nghề đánh xa:

```ini
弓箭手打怪距离=200
```

## 3. Cách sửa

Tạo policy thuần `V25Job14CombatRangePolicy` và thêm `case 14` vào `攻击怪物检测()`:

- Chỉ `Client.LaV25 && Player_Job == 14` dùng ngưỡng cấu hình `World.弓箭手打怪距离`.
- V24 Job14 vẫn đi qua `default` và giữ `World.其他职业打怪距离`.
- Các nghề khác không đổi.
- Không hard-code PID skill hoặc quái.
- Không thay đổi damage, cooldown, packet `C0/000A`, `0x0561` hoặc death flow.

Marker mới:

```text
V25JOB14_ATTACK_RANGE|skillPid=...|distance=...|limit=...|legacyDefault=...|allowed=...|source=configured_ranged_contract
```

## 4. File thay đổi

- `GS/RxjhServer/V25Job14CombatRangePolicy.cs`
- `GS/RxjhServer/Players.cs`, trong `攻击怪物检测()`
- `GS/AI_AUDIT_V25/tests/Test-V25Job14CombatRangePolicy.ps1`
- `GS/AI_AUDIT_V25/tests/Test-V25Job14CombatWire.ps1` chỉ được làm cứng phần regex ASCII; không đổi hành vi combat.

## 5. Kiểm chứng tĩnh và build

Ba bộ regression đều PASS:

```text
Test-V25Job14CombatRangePolicy.ps1  PASS
Test-V25Job14CombatWire.ps1         PASS
Test-V25Job14SkillPolicy.ps1        PASS
```

VS2022 Community MSBuild `Debug|Any CPU`:

```text
0 errors
134 existing warnings
```

Binary canonical:

```text
SHA256 D404C5E4176055B3F13FA6E8D205E6C81B399911C3252BDEAAE6D653FC936735
```

Runtime sau build:

- GS PID `79004`, đúng `GS/bin/Debug/net461/RxjhServer.exe`, responding.
- GS đang listen `1991`, `9001`, `9911`.
- LS PID `50796`, đang listen `1303`, `1445`, `38864`, `38865`.

## 6. Trạng thái xác minh

Source/test/build/startup: **PASS**.

Gameplay runtime sau bản vá: **PENDING**. Chưa được phép gọi lỗi đã hoàn tất cho tới khi đăng nhập lại và thử đánh thường nhiều quái ở cả ba vùng:

1. Khoảng cách dưới 80: phải đánh được như trước.
2. Khoảng cách 80-200: phải có `allowed=1`, `V25ATTACK_APPLY`, `C0/000A` và `0x0561`.
3. Khoảng cách trên 200: phải có `allowed=0` và bị từ chối.

Skill `7000101/7000102` được dùng làm đối chứng, không sửa logic skill trong đợt này.

## 7. Runtime acceptance của người dùng

Sau bản build này, người dùng đã xác nhận trực tiếp trong game:

- Đánh thường Job14 hoạt động ổn định.
- Hai võ công đầu `7000101` và `7000102` hoạt động.

Vì vậy trạng thái gameplay của đánh thường và hai skill đầu được nâng từ **PENDING** lên **PASS**. Đây là baseline bắt buộc phải giữ khi mở rộng catalog võ công Job14.
