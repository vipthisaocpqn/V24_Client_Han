# V25 Job14 - triển khai võ công 7000104 Huyết Vũ Bạo - Quang

Ngày: 2026-09-22

> Bổ sung 2026-09-22: `7000104` là võ công quần công, không phải đánh đơn. Contract DB đã được sửa thành `FLD_TYPE=4`, `FLD_攻击数量=3`; runtime dùng giới hạn theo cấp `3/3/4`. Xem báo cáo 50 để biết nguyên nhân, wire V25 và trạng thái kiểm thử.

## 1. Baseline

Đánh thường và các skill `7000101`, `7000102`, `7000103` đã được người dùng xác nhận runtime PASS. Bản vá này chỉ mở rộng catalog thêm `7000104`, không thay đổi wire, range, damage pipeline, persistence hoặc V24.

## 2. Bằng chứng client/local

YBi V25:

```text
PID=7000104
name=Huyết Vũ Bạo - Quang
clientClass=23
level=60
stage=3
```

`mugong.cfg` có ba record:

| Cấp skill | Level nhân vật | Lịch luyện | MP | Damage |
|---:|---:|---:|---:|---:|
| 1 | 60 | 125000 | 35 | 160 |
| 2 | 68 | 145000 | 51 | 230 |
| 3 | 76 | 220000 | 66 | 370 |

Asset client tồn tại:

```text
7000104.amd
7000104_H.amd
```

Local trace trước triển khai đã có client thật gửi `0x0045` cho `7000104`; GS từ chối đúng lý do `missing_TBL_XWWL_KONGFU_row`. Đây là gate được quan sát trực tiếp.

Các trường target/type của YBi/mugong phù hợp đường đánh trực tiếp một mục tiêu đang được runtime xác nhận. `7000105` có trường hành vi khác (`9`) nên không được gộp vào đợt này.

## 3. Triển khai

### PublicDB

- `migrations/20260922_v25_job14_skill_7000104.sql`
- `migrations/20260922_v25_job14_skill_7000104_rollback.sql`

DB readback:

```text
PID=7000104
job/jobLevel=4/3
level/needExp=60/125000
MP/AT=35/160
effect/index=204/4
attackCount/type/martialType=1/0/0
damage=160;230;370
maxLevel=3
marker=V25_JOB14_SKILL_7000104_20260922
```

Các timing field GS-only tiếp tục dùng bounded compatibility value 1000 ms; gate 1500 ms đã runtime PASS của baseline vẫn là giới hạn thực tế. Không tuyên bố timing này là remote byte-exact.

### GS

`Players.cs` đã mở rộng riêng V25 Job14:

- Native catalog: thêm `7000104`.
- Progression: `68/145000`, `76/220000`.
- MP: `35/51/66`.
- Dùng đúng wire đã xác minh `0x0009 -> C0/000A -> 0x0561`.
- V24 và pet family `750100..750103` không đổi.

## 4. Kiểm chứng

PASS:

```text
Test-V25Job14SkillPolicy.ps1
Test-V25Job14CombatWire.ps1
Test-V25Job14CombatRangePolicy.ps1
Test-V25Job14NativeMartialCatalog.ps1
PublicDB row + marker readback
VS2022 Community Debug|Any CPU build: 0 errors
startup skill catalog: dbRows 1378 -> 1379
```

Runtime:

```text
GS PID=29592
GS ports=1991,9001,9911
GS SHA256=883ADB01B72C36573E928755E8B50D4E84EFCA32FCD5DEB383C15A9391EB464D
LS PID=50796
```

## 5. Test gameplay cần làm

1. Relog và kiểm tra `7000101..7000103` không regression.
2. Học `7000104`; cần level 60, chức 3 và 125000 lịch luyện cho L1.
3. Nâng L2/L3 nếu đủ điều kiện.
4. Đánh quái chịu nhiều hit; kiểm tra animation, damage và MP.
5. Relog và bật helper; skill phải còn nguyên, không bị pet family ghi đè.

Trạng thái hiện tại: **source/test/DB/build/startup PASS; gameplay PENDING**.
