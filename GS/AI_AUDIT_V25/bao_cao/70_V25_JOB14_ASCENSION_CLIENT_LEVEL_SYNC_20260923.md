# V25 Job14 — đồng bộ cấp skill Thăng Thiên trên client

Ngày: 2026-09-23  
Trạng thái: **SOURCE / TEST / BUILD / PROTOCOL RUNTIME PASS — CLIENT VISUAL + FRESH DB READBACK PENDING**

> **Đính chính ngày 2026-09-23:** thay ba payload `006B` tĩnh bằng snapshot động là bản sửa hợp lệ cho
> nguy cơ world-tail ghi đè trạng thái nhân vật local, nhưng kiểm tra trực tiếp sau đó vẫn cho thấy
> `7000601/7000602` hiển thị level `0`. Vì vậy tài liệu này không còn coi world-tail là nguyên nhân đầy đủ
> của lỗi visual level. Phần client visual vẫn **CHƯA GIẢI QUYẾT**.
>
> Phân tích YBi đầy đủ cũng bác bỏ nhận định cũ rằng sách `2215..2221` chỉ là các bậc của cùng một PID.
> Mỗi sách mở một nhóm hai PID riêng. Đặc tả đúng và bản sửa nhóm skill được ghi trong báo cáo 71; báo cáo
> 71 thay thế mọi mapping sách cũ tại phần cuối tài liệu này.

## Triệu chứng đã xác nhận

- `7000601` và `7000602` đánh được, effect hiển thị và quái nhận damage.
- GS đã nâng và lưu cấp skill; dữ liệu hiện tại đã lên level `6`.
- Client vẫn render level `0`, rồi tiếp tục gửi yêu cầu `0x0045` như thể skill chưa được cộng.
- Sau học sách, các trạng thái skill Thăng Thiên cũng có thể biến mất khỏi giao diện sau login.

Đây không phải lỗi damage, effect, catalog hoặc DB save. Lỗi nằm trên đường đồng bộ GS -> client.

## Bằng chứng root cause

### 1. Snapshot động `C0/006B` của local đúng

Frame login local lúc 08:22:31 giải nén thành body `1384` byte:

```text
7000601 tại body offset 944, level int32 kế tiếp = 6
7000602 tại body offset 952, level int32 kế tiếp = 6
```

Nghĩa là `UpdateSkillsAndStatus()` đã serialize đúng trạng thái nhân vật hiện tại.

### 2. World-tail phát lại ba snapshot `006B` của nhân vật remote

`GuiV25WorldTail()` giữ chín frame capture tĩnh theo chuỗi:

```text
(0069, 0069, 006B) x 3
```

Ba frame `006B` này thuộc nhân vật của phiên remote dùng làm bằng chứng. Chúng được gửi **sau** snapshot
động local, nên client nhận trạng thái đúng trước rồi bị ghi đè bằng trạng thái skill của nhân vật remote.

Luồng lỗi cũ:

```text
DB/GS: 7000601=6, 7000602=6
  -> dynamic C0/006B: đúng
  -> static remote C0/006B x3: ghi đè
  -> client UI: level 0 / thiếu trạng thái
```

### 3. ACK học/cộng skill V25 bị dùng sai header

`学习技能提示()` trước đây dùng template V24 dài `336` byte, opcode nằm ở offset `+6`. Transport V25
không chấp nhận layout này. Remote chứng minh ACK `0x0046` của V25 là frame chuẩn dài `338` byte:

```text
worldId uint32 tại +4
opcode 0x0046 tại +8
body length 316 tại +10
```

Vì vậy client có thể không nhận được ACK hoàn tất dù GS memory và DB đã đổi.

## Sửa V25

### `Players.GuiV25WorldTail()`

- Vẫn giữ đúng thứ tự remote `(0069,0069,006B) x3`.
- Mỗi khi template tĩnh có inner opcode `0x006B`, không gửi payload remote nữa.
- Gọi `UpdateSkillsAndStatus()` để tạo snapshot từ `VoCongMoi` của chính nhân vật local.
- `0069` và các frame world-tail khác vẫn đi đường cũ.
- V24 không đi qua nhánh này.

Marker runtime:

```text
V25WORLDTAIL_DYNAMIC_REPLACE|templateInner=0x006B|...|replacement=UpdateSkillsAndStatus
```

Mỗi lần vào map V25 phải thấy marker này đúng ba lần.

### `Players.学习技能提示()`

- Với V25, chuyển template legacy thành frame chuẩn `338` byte.
- Ghi `worldId` 4 byte, opcode/body length đúng offset.
- Gửi qua `SendFullPacket_V22()`.
- V24 vẫn dùng frame cũ.

Marker runtime:

```text
V25SKILL_LEARN_ACK|phase=send|op=0x0046|frameLen=338|...|layout=remote_338_standard_header
```

## Kiểm chứng tự động

Tất cả được chạy trong các tiến trình PowerShell riêng để tránh va chạm `Add-Type`:

- `Test-V25WorldTailDynamicSkillStatus.ps1`: PASS.
- `Test-V25SkillLearnAck.ps1`: PASS.
- `Test-V25Job14AscensionSkillPolicy.ps1`: PASS.
- `Test-V25Job14NativeMartialCatalog.ps1`: PASS.
- `Test-V25Job14SkillPolicy.ps1`: PASS.
- `Test-V25Job14CombatWire.ps1`: PASS.
- `Test-V25Job14AreaSkillPolicy.ps1`: PASS.
- `Test-V25Job14CombatRangePolicy.ps1`: PASS.
- `git diff --check` trên các file sửa trực tiếp: PASS.

## Build và runtime mới

- VS2022 Community MSBuild, `Debug|Any CPU`: PASS, `0 error`, 134 warning legacy.
- Binary: `GS/bin/Debug/net461/RxjhServer.exe`.
- Build timestamp: `2026-09-23 08:37:19`.
- SHA256: `0C21F17C758284172D511EE9C382C78F1060F0131617B69F84A2026423E02DF8`.
- GS canonical: PID `53420`, UI Responding, listener `1991/9001/9911`.
- LS: PID `50796`, Responding.
- GS -> LS `127.0.0.1:1445`: Established.

## Test client cần làm

1. Relog hoặc chọn lại `bachphongdan` rồi vào map.
2. Mở tab võ công Thăng Thiên.
3. Xác nhận `7000601` và `7000602` hiện cấp đang lưu (hiện tại server là level 6), không còn level 0.
4. Xác nhận cả hai vẫn cast/effect/damage đúng.
5. Log phải có đúng ba `V25WORLDTAIL_DYNAMIC_REPLACE` trong lần vào map.
6. Nếu thử cộng trên nhân vật/chặng chưa max, log phải có `V25SKILL_LEARN_ACK` dài 338 byte và không có
   `V25DROP|op=0x0046`.

Không hạ level hoặc sửa blob DB chỉ để tạo bài test. Dữ liệu hiện tại phải được giữ nguyên cho tới khi người
dùng xác nhận client runtime.

## Runtime follow-up sau patch 08:37

Các trace phát sinh sau binary `08:37:19` xác nhận patch không chỉ PASS ở test tĩnh:

- Lần vào map lúc `08:42:57` phát đúng **3** marker
  `V25WORLDTAIL_DYNAMIC_REPLACE`, tức cả ba checkpoint `006B` tĩnh đã được thay bằng
  `UpdateSkillsAndStatus()` của nhân vật local.
- `7000601` cast lúc `08:43:28` ở `skillLevel=6`, dùng `mpCost=450`, đi
  `C0/000A` và trả effect `213` qua `0x0561`.
- `7000602` cast lúc `08:43:35` ở `skillLevel=6`, dùng `mpCost=450`, chọn đủ 5 mục tiêu khi có đủ
  target hợp lệ và trả effect `308` qua `0x0561`.
- Một cửa sổ runtime muộn hơn lúc `09:49..09:50` tiếp tục chứng minh cả hai PID ở level 6,
  AOE 5 mục tiêu và đúng effect tương ứng.
- GS hiện tại được khởi động lại lúc `10:06:40`; lần vào map `10:07:21` tiếp tục có đúng 3 replacement
  marker. Client sau đó vẫn gửi các request `0x0045` cho hai PID lúc `10:32`, nhưng không có
  `V25JOB14_SKILL_LEARN_APPLY` mới. Với nhân vật level 170, policy hiện tại chỉ cho rank 7 ở level 175,
  nên không được hạ/cưỡng ép dữ liệu để tạo test rank 7.

Regression được chạy lại trong phiên tiếp tục này và **8/8 suite PASS**:

- `Test-V25Job14AscensionSkillPolicy.ps1`
- `Test-V25Job14AreaSkillPolicy.ps1`
- `Test-V25Job14CombatRangePolicy.ps1`
- `Test-V25Job14CombatWire.ps1`
- `Test-V25Job14NativeMartialCatalog.ps1`
- `Test-V25Job14SkillPolicy.ps1`
- `Test-V25SkillLearnAck.ps1`
- `Test-V25WorldTailDynamicSkillStatus.ps1`

Binary canonical đang chạy:

```text
GS PID: 70976 (Responding)
started: 2026-09-23 10:06:40
SHA256: 0C21F17C758284172D511EE9C382C78F1060F0131617B69F84A2026423E02DF8
LS PID: 50796
```

Phần chưa được nâng thành PASS trong phiên này:

- Computer Use đã xác định đúng cửa sổ `D:\HKV25\HKF_V25_2\Client\YGOnline.exe`, nhưng lớp safety
  chặn bước trả screenshot/window-state. Vì vậy không ghi nhận visual level 6 nếu chưa thật sự nhìn thấy UI.
- Truy vấn `sqlcmd` read-only mới để đọc lại `FLD_升天武功` cũng bị safety chặn trước native execution.
  Runtime đã có marker save tức thời cho level 1..6 và các cast level 6 sau đó, nhưng report vẫn giữ
  `fresh DB readback` là pending thay vì suy diễn.

## Phạm vi chưa giải quyết trong patch này

Phần client visual level của `7000601/7000602` vẫn chưa được giải quyết. `C0/006B` local chứa level `6`
và world-tail không còn phát lại payload remote, nhưng client vẫn hiển thị `0`; không được tiếp tục sửa DB,
`0212` hay cộng offset khi chưa xác định đúng consumer/field phía client.

Mapping sách/rank cũ tại đây đã bị dữ liệu YBi đầy đủ bác bỏ. Client thực sự có các nhóm PID riêng:
`7004101/2`, `7004201/2`, `7004301/2`, `7004401/2`, `7004501/2`, `7006101/2`, `7006201/2`.
Xem báo cáo 71 để lấy đặc tả thay thế và trạng thái triển khai.

## Đính chính 0x0212 sau visual level 0

Thử nghiệm patch level vào packet `0x0212` đã bị **REJECTED** sau khi đối chiếu serializer thật.

- Record catalog `0x0212` dài 56 byte là **7 trường Int64**; serializer V24/V25-compatible ghi PID bằng
  `Write8(value2.FLD_PID)`.
- Vì vậy dword tại `PID + 4` là nửa cao của PID 64-bit, **không phải level**.
- Template xác nhận `7000601` tại offset `1306` và `7000602` tại `1362` đều là Int64 PID hợp lệ,
  với high dword bằng 0.
- Patch thử nghiệm `V25_0212_LEVEL_PATCH` đã được gỡ khỏi `Players.更新武功冷却()`; không còn ghi rank
  vào `PID + 4`.
- Regression `Test-V25SkillCatalog0212Levels.ps1` đã đổi mục tiêu sang bảo vệ layout Int64 và PASS toàn bộ.
- `git diff --check` cho `Players.cs` và regression trên: PASS.
- Build staging riêng `GS/bin/Debug/net461_ascfix/RxjhServer.exe`: PASS, 0 error (1 warning TFM).

Packet chứa level Thăng Thiên thật vẫn là `C0/006B`: `UpdateSkillsAndStatus()` ghi từng record type 3
dạng `[PID int32][level int32]`. Runtime trước đó đã chứng minh local body chứa
`7000601=6` và `7000602=6`.

Chưa áp dụng giả thuyết `rank + 5` (rank server 1..7 -> stage client 6..12), vì `mugong.cfg` mới chỉ
chứng minh dữ liệu stage 6..12, chưa chứng minh handler `006B` yêu cầu chuyển đổi này.

Canonical runtime hiện chưa nhận bản gỡ patch `0x0212`: GS PID `53280` vẫn đang giữ
`GS/bin/Debug/net461/RxjhServer.exe`, và các lệnh dừng tiến trình bị lớp safety của tool chặn trước native
execution. Vì vậy client visual phải giữ trạng thái **PENDING** cho tới khi chạy được canonical binary mới
và relog kiểm tra trực tiếp.
