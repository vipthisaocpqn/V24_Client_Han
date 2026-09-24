# V25 Job14 — phục dựng nhóm skill Thăng Thiên theo từng sách

Ngày: 2026-09-23  
Trạng thái: **SOURCE / DB / TEST / BUILD / PROCESS START PASS — CLIENT GAMEPLAY PENDING**

## Kết luận

Ảnh giao diện và dữ liệu YBi xác nhận mỗi sách Thăng Thiên không chỉ mở một PID lặp lại. Từ sách
`1000002214` trở đi, client có một nhóm gồm hai skill ở hai ô/index riêng. Một skill thường là đơn mục
tiêu, skill còn lại là đánh phạm vi.

Bản sửa cũ có hai lỗi thiết kế:

1. `1000002214` chỉ trỏ tới `7000602`, còn `1000002215..1000002221` đều trỏ lặp vào `7000601`.
2. Helper legacy tìm skill theo `(job,type,index)`. Job14 V25 đang map về DB job `4`, trong khi các index
   type `3` mới trùng với skill Job4 cũ. Vì vậy có thể học nhầm PID dù tên sách và PID client đúng.

Bản sửa mới dùng PID client-proven, kiểm tra nguyên nhóm trước, ghi đúng từng slot rồi mới tiêu thụ sách
một lần. Không thêm PID giả và không đổi đường V24.

## Bằng chứng từ client/YBi

Các record YBi 416 byte cho thấy quan hệ sách/parent/child và index sau:

| Sách | Parent | Skill được mở | Index | Loại |
|---:|---:|---|---|---|
| `1000002214` | `7000600` | `7000601`, `7000602` | `18`, `19` | phạm vi 5, phạm vi 5 |
| `1000002215` | `7004100` | `7004101`, `7004102` | `1`, `2` | đơn, phạm vi 3 |
| `1000002216` | `7004200` | `7004201`, `7004202` | `4`, `5` | đơn, phạm vi 4 |
| `1000002217` | `7004300` | `7004301`, `7004302` | `7`, `8` | đơn, phạm vi 5 |
| `1000002218` | `7004400` | `7004401`, `7004402` | `10`, `11` | đơn, phạm vi 5 |
| `1000002219` | `7004500` | `7004501`, `7004502` | `13`, `14` | đơn, phạm vi 5 |
| `1000002220` | `7006100` | `7006101`, `7006102` | `23`, `24` | đơn, phạm vi 5 |
| `1000002221` | `7006200` | `7006201`, `7006202` | `27`, `28` | đơn, phạm vi 5 |

Ba sách trước vẫn mở một skill đã có bằng chứng riêng:

```text
1000002211 -> 7000405
1000002212 -> 7000406
1000002213 -> 7000407
```

Các field nhìn thấy từ YBi được lấy trực tiếp: level yêu cầu, chức nghiệp/thăng thiên, EXP, MP, AT,
effect, index, mô tả, MP/EXP/damage tăng theo cấp, điểm cần cộng và prerequisite PID. Không suy đoán các
field đó từ tên skill.

## Sửa source

### `RxjhServer/V25Job14MartialBookPolicy.cs`

- Định nghĩa duy nhất mapping sách -> mảng PID.
- `2214` mở đúng `7000601/7000602`.
- `2215..2221` mở bảy cặp PID riêng, không trỏ lặp về `7000601`.

### `Players.TryUseV25MartialBook()`

Luồng mới:

```text
resolve book -> full skill group
  -> preflight toàn bộ catalog / job / level / slot
  -> nếu một member lỗi: reject toàn nhóm, giữ nguyên sách
  -> nếu tất cả hợp lệ: new LoaiVoCong(exact PID) vào exact type/index
  -> level khởi tạo 0 cho skill Thăng Thiên
  -> tiêu thụ sách đúng một lần
  -> lưu blob một lần
```

Không gọi `学习武功书()` cho nhóm V25 vì helper đó giải theo job/type/index và có thể chọn nhầm row Job4.

Marker chính:

```text
V25JOB14_MARTIAL_BOOK_REJECT|phase=group_preflight
V25JOB14_MARTIAL_BOOK|phase=learned_group_member
V25JOB14_MARTIAL_BOOK_GROUP|phase=learned
```

### Combat/progression

- `V25Job14AscensionSkillPolicy` nhận đủ 16 PID Thăng Thiên.
- Tách rõ PID đơn mục tiêu và PID AOE; không cho mọi skill type 3 rơi vào AOE.
- Target count theo YBi: `7004102=3`, `7004202=4`, các skill AOE sau là `5`; member thứ nhất của
  mỗi nhóm là `1`.
- MP tăng cấp dùng base và increment đọc từ YBi.
- `World` kiểm đủ 21 PID Job14 cần thiết khi load catalog.

## Sửa DB có kiểm soát

Migration:

```text
GS/migrations/20260923_v25_job14_ascension_groups_7004_7006.sql
GS/migrations/20260923_v25_job14_ascension_groups_7004_7006_rollback.sql
```

- Thêm đúng 14 child row còn thiếu.
- Field client-visible/progression/effect/target lấy từ YBi.
- Chỉ `FLD_TYPE` và timing không có trong YBi được kế thừa từ row Job13 cùng lineage type-3/index.
- Marker sở hữu: `V25_JOB14_ASC_GROUPS_20260923`.
- `OUTPUT inserted.FLD_PID` bảo đảm rollback chỉ sở hữu row thực sự do migration thêm.
- Nếu source lineage thiếu hoặc PID đích tồn tại khác contract thì transaction rollback toàn bộ.

Readback sau migration:

```text
inserted/owned rows: 14
contract_ok: 14
PublicDB martial rows: 1400
startup missingFamilies: 0
```

## Kiểm chứng

PASS:

- `Test-V25Job14MartialBookGroups.ps1`
- `Test-V25Job14AscensionSkillPolicy.ps1`
- `Test-V25Job14AreaSkillPolicy.ps1`
- `Test-V25Job14CombatWire.ps1`
- `Test-V25SkillLearnAck.ps1`
- `Test-V25WorldTailDynamicSkillStatus.ps1`
- `git diff --check` cho các file liên quan
- VS2022 Community canonical build: `0 error`

Runtime hiện tại:

```text
binary: GS/bin/Debug/net461/RxjhServer.exe
timestamp: 2026-09-23 14:09:41
SHA256: 1FF1396936FC2969C7D9DCCF5EDA71229D3940022981923B284B973796370653
GS PID: 59836, Responding, listeners 1991/9001/9911
LS PID: 50796, Responding, port 1445
startup: dbRows=1400, missingFamilies=0
```

## Test gameplay tiếp theo

Dùng một nhân vật Job14 đủ điều kiện và thực hiện riêng sách `1000002215`:

1. Trước khi dùng sách, xác nhận hai ô index `1` và `2` chưa có skill.
2. Dùng sách `1000002215`.
3. Client phải hiện đồng thời `7004101` và `7004102`, đều ở level `0`.
4. Trước khi bấm `+`, cả hai chưa được phép cast.
5. Cộng từng skill riêng; `7004101` phải đánh đơn, `7004102` phải đánh phạm vi 3 mục tiêu.
6. Relog; hai skill và level đã cộng phải còn nguyên.
7. Log phải có hai marker `learned_group_member`, một marker `MARTIAL_BOOK_GROUP`, và không có
   `group_preflight` reject.
8. Đọc lại `FLD_升天武功` để xác nhận có hai record PID riêng, không phải hai bản sao của cùng PID.

Chỉ sau PASS nhóm `2215` mới đi tiếp tuần tự `2216..2221`. Không test nhiều sách trong một phiên đầu để
tránh mất khả năng xác định chính xác nhóm/offset gây lỗi.

## Runtime checkpoint — mở sách `1000002215`

Xác nhận trực tiếp lúc `14:26:42`:

```text
V25JOB14_MARTIAL_BOOK|phase=learned_group_member|skillPid=7004101|skillType=3|skillIndex=1|level=0
V25JOB14_MARTIAL_BOOK|phase=learned_group_member|skillPid=7004102|skillType=3|skillIndex=2|level=0
V25JOB14_MARTIAL_BOOK_GROUP|phase=learned|itemPid=1000002215|memberCount=2
V25JOB14_MARTIAL_BOOK_PERSIST|column=FLD_升天武功
```

Relog lúc `14:28:02` phát hai marker `V25JOB14_ASCENSION_LEVEL0_STATE|phase=load` cho đúng hai PID.
Vì vậy các phần **mở nhóm, index, level 0 và persistence qua relog** đã PASS. Cộng điểm/cast chưa được
nâng thành PASS cho đến khi kiểm trực tiếp hai skill.

## Việc vẫn chưa giải quyết

- `7000601/7000602` hiện vẫn render level `0` trên client dù DB/GS và dynamic `C0/006B` chứa level `6`.
  Bản sửa nhóm sách không tuyên bố giải quyết lỗi visual này.
- Chưa có gameplay proof cho 14 row mới: học sách, cộng điểm, cast, effect, target count và relog đều còn
  **PENDING**.
- Không commit các thay đổi này cho tới khi người dùng xác nhận ít nhất nhóm `1000002215` chạy đúng.
