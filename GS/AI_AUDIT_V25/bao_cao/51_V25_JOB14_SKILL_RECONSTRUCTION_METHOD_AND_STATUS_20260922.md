# 51 — Quy trình phục chế skill Job14 V25 và trạng thái hiện tại

Ngày: 2026-09-22

## 1. Mục tiêu của tài liệu

Tài liệu này ghi lại cách tìm lỗi và phục chế võ công Job14 theo bằng chứng để
AI/dev tiếp theo có thể mở rộng từ bốn skill đầu sang catalog còn lại mà không
đoán field DB, clone nhầm skill thú hoặc phá đường V24.

Phạm vi đã làm đến hiện tại:

```text
Job14 V25 = Chân Phong Bạch / Jinpungbaek
client class = 23
skill native đã đưa vào pipeline = 7000101..7000104
skill thú 750100..750103 = class 15, tuyệt đối không dùng làm Job14 player
```

## 2. Bốn lớp dữ liệu phải đối chiếu

### 2.1 Client resource — client biết skill nào và hiển thị ra sao

Nguồn chính:

- `D:/HKV25/HKF_V25_2/Client/YBi.cfg`: PID, tên, class/job mask, item sách.
- `D:/HKV25/HKF_V25_2/Client/mugong.cfg`: ba cấp skill, level nhân vật, luyện,
  MP, damage, behavior/target field.
- `D:/HKV25/HKF_V25_2/V25_RESOURCE_CFG_ROWS.csv`: bản giải mã để tìm kiếm và
  đối chiếu lại byte resource.
- Asset `7000xxx.amd`, `_H.amd`, `_sh.amd`: chứng minh client có model/effect,
  nhưng asset tồn tại một mình không đủ chứng minh contract GS/DB.

Ví dụ `7000102` và `7000104`: trường cuối của ba record là `3,3,4`. Vì vậy
client định nghĩa giới hạn mục tiêu theo cấp, không phải hằng số 3.

### 2.2 DB catalog — GS có hiểu PID và đưa nó vào nhánh logic nào

Bảng chính: `PublicDB.dbo.TBL_XWWL_KONGFU`.

Các trường phải đối chiếu ít nhất:

```text
FLD_PID
FLD_JOB / FLD_JOBLEVEL / FLD_LEVEL / FLD_ZX
FLD_武功类型 / FLD_INDEX / FLD_武功最高级别
FLD_EFFERT
FLD_TYPE
FLD_攻击数量
FLD_每级危害
FLD_NEEDEXP
FLD_MP
FLD_TIME và các trường timing legacy
```

Không được chỉ kiểm tra “có row hay chưa”. `7000102/7000104` từng có/được tạo
row nhưng `FLD_TYPE=0`, `FLD_攻击数量=1`, nên GS vẫn đi nhánh đánh đơn. Để vào
pipeline quần công phải có cả `FLD_TYPE=4` và target base phù hợp.

Mọi thay đổi live DB trong đợt này đều có:

1. precondition chặn row khác contract;
2. migration có marker;
3. bảng/row backup giá trị cũ;
4. rollback marker-scoped;
5. readback sau khi chạy.

### 2.3 Wire remote/client — client thực sự yêu cầu và chấp nhận packet nào

Các checkpoint đã xác định:

```text
C -> GS 0x0045       học/cộng skill
C -> GS 0x0009       yêu cầu đánh, chứa PID skill và target
GS -> C C0/006B      trạng thái võ công
GS -> C C0/000A      attack result của V25 Job14
GS -> C 0x0561       xác nhận/hiệu ứng sau attack
```

Nguồn remote quan trọng:

- `CAP_03_JOB14_MAP_ENTRY_20260916`: `C0/006B` xác nhận slot/cấp skill.
- `CAP_04_JOB14_ONE_SKILL_20260917`: `0x0009 -> C0/000A -> 0x0561` cho skill
  Job14 thật.
- `frames.csv`, raw TCP stream và `c0_inner_records.json`: phải dùng cùng nhau;
  outer `0x00C0` là lớp nén, opcode nghiệp vụ nằm bên trong sau giải nén.

Không suy ra “server không gửi opcode X” chỉ vì không thấy X ở outer frame.
Sai lầm này từng xảy ra với `0x000A`: remote không có outer `0x000A` nhưng có
inner `C0/000A`.

### 2.4 Runtime local — chứng minh code/DB/wire đã gặp nhau đúng

Runtime mới là acceptance cuối. Các lớp bằng chứng được tách riêng:

```text
source/static PASS
unit/regression PASS
DB migration/readback PASS
build PASS
canonical process/startup PASS
packet/log runtime PASS
user-visible gameplay PASS
```

Không dùng build PASS để thay thế gameplay PASS.

## 3. Cách lần ra lỗi đã áp dụng

### Bước 1 — bắt đầu từ hành vi client thật

Cho client bấm cộng hoặc dùng skill, rồi kiểm tra GS có nhận `0x0045`/`0x0009`
không. Nếu client đã gửi thì không tiếp tục đoán lỗi nút UI.

### Bước 2 — log mọi gate trước khi `return`

Các marker đã thêm cho Job14:

```text
V25JOB14_SKILL_LEARN_REJECT / APPLY / PERSIST
V25JOB14_SKILL_COMBAT_TRACE / REJECT / COMBAT
V25JOB14_SKILL_AUTO_SKIP
V25JOB14_ATTACK_RANGE
V25JOB14_COMBAT_WIRE
V25JOB14_AOE_SELECT / AOE_WIRE
```

Nhờ vậy đã phân biệt được các lỗi hoàn toàn khác nhau:

- thiếu row DB;
- skill chưa thuộc nhân vật;
- trợ thủ ghi đè skill native bằng skill thú;
- range Job14 rơi vào default 80;
- quái đã chết;
- cooldown;
- packet result/effect sai dialect;
- DB type/count làm skill quần công rơi vào nhánh đánh đơn.

### Bước 3 — đối chiếu vertical path

Với mỗi PID phải theo xuyên suốt:

```text
client resource
 -> client request
 -> Players.ManagePacket/handler
 -> TBL_XWWL_KONGFU lookup
 -> VoCongMoi[type,index]
 -> MP/progression/ownership/range
 -> target selection và damage
 -> C0/000A
 -> 0x0561
 -> FLD_KONGFU save
 -> relog/load C0/006B
```

Nếu thiếu một đoạn thì chưa gọi là phục chế end-to-end.

### Bước 4 — tách policy V25 khỏi V24

Các class nhỏ hiện dùng:

- `V25Job14SkillPolicy`: chặn họ pet khỏi auto-learn player.
- `V25Job14CombatWire`: build frame V25 có test byte-exact.
- `V25Job14CombatRangePolicy`: range Job14 V25, không đổi switch nghề cũ.
- `V25Job14AreaSkillPolicy`: nhận diện đúng hai PID AOE và target `3/3/4`.

Mọi nhánh đều yêu cầu `Client.LaV25 && Player_Job == 14`; V24 vẫn đi logic cũ.

## 4. Các lỗi đã tìm và cách sửa

### 4.1 Skill hiển thị nhưng không cộng được

Log: `missing_TBL_XWWL_KONGFU_row`.

Fix: dựng row từ YBi + mugong + slot/effect đã đối chiếu; không clone 750xxx.

### 4.2 Skill bị mất sau trợ thủ/relog

Nguyên nhân: auto helper học `750100..750103` và ghi đè cùng slot
`VoCongMoi[type,index]` của `7000xxx`.

Fix: V25 Job14 log+skip họ pet tại cả hai đường auto-learn; lưu nhân vật ngay
sau học/nâng native skill.

### 4.3 Có damage nhưng không có hiệu ứng

Nguyên nhân: GS gửi legacy outer `0x000A` hoặc chỉ gửi một nửa sequence.

Fix: V25 Job14 dùng immediate `C0/000A`, sau đó `0x0561` ở callback xác nhận.
Đánh thường cần cùng dialect, không chỉ skill.

### 4.4 Đánh thường lúc được lúc không

Nguyên nhân: Job14 không có case range nên rơi vào `其他职业打怪距离=80`.

Fix: policy V25-only dùng contract range đã cấu hình `200`; log khoảng cách và
quyết định để không lẫn với target chết/cooldown.

### 4.5 Skill AOE chỉ đánh một quái

Nguyên nhân kép:

```text
DB FLD_TYPE=0            -> không vào nhánh group
DB FLD_攻击数量=1         -> chỉ một target
```

Fix:

```text
DB base: FLD_TYPE=4, FLD_攻击数量=3
runtime: level 1/2/3 -> target cap 3/3/4
wire V25: C0/000A + 0561 cho từng selected target
```

Chỉ sửa `FLD_攻击数量=3` trong DB sẽ không đủ.

## 5. Runtime evidence hiện tại

| Skill | Loại | Trạng thái |
|---|---|---|
| `7000101` | đơn mục tiêu | học/cộng/lưu/relog/combat PASS |
| `7000102` | AOE `3/3/4` | gameplay PASS; ba vòng level 3 đánh đúng 4 target |
| `7000103` | đơn mục tiêu | người dùng runtime xác nhận PASS |
| `7000104` | AOE `3/3/4` | source/DB/test/build/startup PASS; direct gameplay log PENDING |

Evidence `7000102` lúc `10:09:09`:

```text
SELECT resolvedTargets=4
000A targets=10323,10322,10372,10373; bodyLen=141; layoutOk=1
WIRE targetCount=4
0561 targets=10323,10322,10372,10373; effect=202; frameLen=64
```

Hai vòng `10:09:50` và `10:10:16` lặp lại đúng bốn target. Vòng `10:09:17`
chỉ có một target hợp lệ và gửi đúng một target.

DB live:

```text
7000102|FLD_TYPE=4|FLD_攻击数量=3
7000104|FLD_TYPE=4|FLD_攻击数量=3
```

Năm regression suite PASS, VS2022 build PASS 0 lỗi, canonical GS PID `76712`,
SHA256 `816F472B6F0942A54BC6A2FADF9E4D7AA09C2DC6EB1D18567D2607873E5B0140`.

## 6. Quy tắc phục chế skill tiếp theo

Một skill chỉ được triển khai không cần capture remote mới khi tất cả điều sau
khớp:

1. YBi xác nhận class 23/PID/tên hoặc sách tương ứng.
2. mugong có đủ progression, MP, damage, slot/index và behavior đã hiểu.
3. Client đã từng phát request PID đó hoặc resource/state chứng minh chắc chắn.
4. Behavior thuộc family wire đã runtime PASS.
5. DB row được migration có rollback, không sửa tay mơ hồ.

Phải bắt remote hoặc instrument thêm nếu skill là AOE/buff/support/faction/
ascension, behavior field mới, layout mới hoặc có bất kỳ mâu thuẫn nào.

Không được clone hàng gần nhất chỉ vì tên/PID gần nhau. `7000105` hiện có behavior
field `9`, khác `7000101..7000104`; phải audit riêng trước khi thêm.

## 7. Checklist mỗi skill

```text
[ ] client PID/class/name/asset
[ ] mugong 3 cấp: level/exp/MP/damage/behavior/targets
[ ] DB before/readback
[ ] request học 0x0045
[ ] request đánh 0x0009
[ ] ownership + VoCongMoi slot
[ ] progression/MP/range/cooldown
[ ] attack result C0/000A
[ ] effect 0x0561 hoặc family đã chứng minh
[ ] damage/death/target-count đúng
[ ] save FLD_KONGFU + relog C0/006B
[ ] V24 regression
[ ] migration rollback
[ ] build + canonical startup
[ ] runtime log + người dùng xác nhận hình ảnh
```

Đây là baseline để tiếp tục catalog Job14; hiện mới phục chế end-to-end bốn skill
đầu, không được suy rộng rằng toàn bộ 47 võ công đã hoàn tất.
