# Bàn giao V25 Job14 — bảng skill Thăng Thiên và trạng thái runtime

Ngày: 2026-09-23  
Trạng thái: **SOURCE / DB / REGRESSION / BUILD / GS-LS STARTUP PASS — GAMEPLAY PLUS/CAST NHÓM 2215 PENDING**

## 1. Mục tiêu và phạm vi

Tài liệu này là checkpoint bàn giao cho AI khác về phần Job14 V25, tập trung vào:

- bảng skill Thăng Thiên được mở bởi sách;
- trạng thái level `0` sau khi học sách;
- nút `+`, packet học/nâng skill và ACK;
- target count, MP, effect, world-tail và persistence qua relog;
- các lỗi đã chứng minh, lỗi còn nghi ngờ và cách debug tiếp.

Không được dùng tài liệu này để suy đoán hoặc sửa V24. Mọi nhánh mới phải giữ điều kiện V25 + Job14.

## 2. Kết luận đã được chứng minh

### 2.1 Mapping sách -> nhóm skill

Lỗi cũ là mỗi sách chỉ mở một PID, nhiều sách `2215..2221` bị trỏ lặp về `7000601`. Dữ liệu YBi/client và ảnh cây skill chứng minh mỗi sách sau `2214` mở một nhóm hai PID riêng:

```yaml
1000002211: [7000405]
1000002212: [7000406]
1000002213: [7000407]
1000002214: [7000601, 7000602]
1000002215: [7004101, 7004102]
1000002216: [7004201, 7004202]
1000002217: [7004301, 7004302]
1000002218: [7004401, 7004402]
1000002219: [7004501, 7004502]
1000002220: [7006101, 7006102]
1000002221: [7006201, 7006202]
```

Source chuẩn: `GS/RxjhServer/V25Job14MartialBookPolicy.cs`.

### 2.2 Luồng học sách đã sửa

`Players.TryUseV25MartialBook()` hiện thực hiện:

```text
resolve sách
 -> resolve toàn bộ nhóm PID
 -> preflight catalog/job/level/index/slot cho mọi member
 -> lỗi một member: reject cả nhóm, giữ sách
 -> hợp lệ: tạo từng PID đúng type/index, level=0
 -> tiêu thụ sách đúng một lần
 -> lưu FLD_升天武功 một lần
```

Không gọi helper legacy `(job,type,index)` cho nhóm V25 vì Job14 map về DB job 4 và có thể đụng skill Job4 cũ.

Marker cần tìm:

```text
V25JOB14_MARTIAL_BOOK_UNRESOLVED
V25JOB14_MARTIAL_BOOK_REJECT
V25JOB14_MARTIAL_BOOK|phase=learned_group_member
V25JOB14_MARTIAL_BOOK_GROUP|phase=learned
V25JOB14_MARTIAL_BOOK_PERSIST|column=FLD_升天武功
```

### 2.3 Runtime đã PASS cho sách `1000002215`

Bằng chứng lúc `14:26:42` và relog lúc `14:28:02`:

```text
7004101/type=3/index=1/level=0
7004102/type=3/index=2/level=0
group memberCount=2
persist column=FLD_升天武功
```

Sau relog cả hai record level 0 vẫn được load. Điều này xác nhận:

- sách mở đủ hai skill;
- PID/index không bị lặp;
- level 0 là trạng thái unlock hợp lệ, không phải record lỗi;
- DB save/load nhóm đã đúng.

Chưa được tuyên bố PASS cho nút `+`, cast, effect, target count và relog sau khi nâng level.

## 3. Packet / offset / wire contract đã xác minh

### 3.1 V25 C0/006B — trạng thái level skill

Trong body giải nén `1384` byte của `C0/006B`:

```text
PID 7000601: body offset 944, int32 level kế tiếp = 6
PID 7000602: body offset 952, int32 level kế tiếp = 6
```

`GuiV25WorldTail()` trước đây phát lại ba snapshot remote tĩnh theo chuỗi:

```text
(0069, 0069, 006B) x 3
```

Các snapshot tĩnh thuộc nhân vật remote có thể ghi đè trạng thái local và làm client hiện level 0. Bản sửa giữ thứ tự frame nhưng thay **chỉ** inner `0x006B` bằng `UpdateSkillsAndStatus()` của nhân vật hiện tại.

Marker:

```text
V25WORLDTAIL_DYNAMIC_REPLACE|templateInner=0x006B|replacement=UpdateSkillsAndStatus
```

Kỳ vọng khi vào map V25: đúng 3 marker. Không sửa layout `0x0212` theo phỏng đoán; `0x0212` record 56 byte là 7 trường Int64, không phải nơi ghi level.

### 3.2 V25 ACK `0x0046`

ACK học/nâng skill V25 không dùng template V24 336 byte. Remote chứng minh frame chuẩn 338 byte:

```text
offset +4 : worldId uint32
offset +8 : opcode 0x0046
offset +10: body length = 316
frameLen  : 338
```

GS gửi nhánh V25 qua `SendFullPacket_V22()`, V24 giữ serializer cũ.

Marker:

```text
V25SKILL_LEARN_ACK|phase=send|op=0x0046|frameLen=338|layout=remote_338_standard_header
```

### 3.3 Client request `0x0045`

Remote capture `CAP_UI_20260922_110005_V25_thao_t_c` chứng minh nút `+` dùng request `0x0045`. Trong phiên lỗi trước đây, sau khi bấm `+` không có `V25JOB14_SKILL_LEARN_RX`, nên chưa thể kết luận GS từ chối điểm. Nếu phiên mới vẫn không có marker này, ưu tiên kiểm tra client `Client/mugong.cfg` và hit-test/UI state, không sửa DB mù.

### 3.4 Combat / target contract

`V25Job14AscensionSkillPolicy` đã tách rõ:

```text
7004101: đơn mục tiêu
7004102: 3 mục tiêu
7004202: 4 mục tiêu
7004302, 7004402, 7004502, 7006102, 7006202: 5 mục tiêu
member thứ nhất mỗi nhóm: 1 mục tiêu
```

Các packet combat/effect cần đối chiếu khi gameplay:

```text
C0/000A  : payload damage/effect theo combat wire hiện hữu
0x0561   : ACK/đòn võ công trong trace remote
effect   : 213/308 cho 7000601/7000602; nhóm mới phải lấy đúng field YBi/DB
```

Không được gán mọi `type=3` thành AOE.

## 4. Lỗi đã tìm ra và cách sửa

| Lỗi | Bằng chứng | Sửa |
|---|---|---|
| Mỗi sách chỉ mở một PID, `2215..2221` lặp `7000601` | YBi 416B, ảnh cây skill, runtime group thiếu | `V25Job14MartialBookPolicy`, preflight cả nhóm |
| Helper legacy chọn nhầm row Job4 | Job14 map DB job 4, type/index mới đụng Job4 | dùng exact PID/type/index của V25 |
| Level 0 bị coi là invalid | DB `FLD_升天武功` có `[pid][0]`, client hiển thị skill nhưng chưa cast | preserve level 0 khi load/save, chỉ cho cast level > 0 |
| V25 child PID không có upgrade gate | policy cũ chỉ nhận `7000601/7000602` | thêm 14 PID `7004101..7006202`, rank 0..10 |
| `C0/006B` remote tĩnh ghi đè level local | body local đúng level 6 nhưng UI hiện 0 | dynamic replacement trong world-tail |
| ACK `0x0046` sai header V24 | remote 338B, local cũ 336B/opcode lệch | V25 standard header +4/+8/+10 |

## 5. Lỗi còn nghi ngờ / chưa được phép kết luận

1. `7000601/7000602` vẫn từng hiện level 0 dù dynamic `006B` chứa level 6. Đây là lỗi visual/client contract riêng, chưa được gộp vào lỗi mapping sách.
2. Nhóm `2215` đã hiện level 0 nhưng chưa chứng minh client phát `0x0045` khi bấm `+`.
3. Nếu không có `V25JOB14_SKILL_LEARN_RX`, khả năng còn thiếu record/contract trong `Client/mugong.cfg`, hoặc nút UI không tạo request; không được tiếp tục sửa DB/GS chỉ dựa vào việc “không cộng được”.
4. Cần đọc lại `FLD_升天武功` sau khi cộng để chứng minh rank mới, điểm/luyện tập/EXP giảm và ACK `0x0046` đã tới client.

## 6. Test bắt buộc tiếp theo — chỉ test một sách

Trước tiên phải kết nối lại client mới vì sau restart hiện chưa có `YGOnline.exe` chạy.

```text
1. Đăng nhập Job14 bachphongdan.
2. Dùng đúng sách 1000002215.
3. Xác nhận 7004101 và 7004102 xuất hiện level 0.
4. Thử cast trước khi cộng: phải bị chặn, không damage/effect.
5. Bấm + riêng 7004101.
6. Kiểm tra V25JOB14_SKILL_LEARN_RX, V25SKILL_LEARN_ACK, rank transition, điểm/EXP.
7. Cast 7004101: đơn mục tiêu.
8. Bấm + riêng 7004102.
9. Cast 7004102: 3 mục tiêu và effect đúng.
10. Relog; hai PID và level mới phải còn nguyên.
11. Đọc lại FLD_升天武功; không có PID trùng hoặc bản sao.
```

Nếu bước 6 không có RX:

```text
giữ nguyên DB/GS
 -> dump client mugong.cfg/trace UI
 -> xác minh skill PID/type/index và callback nút '+ '
 -> chỉ sửa khi có byte/record được chứng minh
```

## 7. Regression/build/runtime

Đã PASS:

- `Test-V25Job14MartialBookGroups.ps1`
- `Test-V25Job14AscensionSkillPolicy.ps1`
- `Test-V25Job14AreaSkillPolicy.ps1`
- `Test-V25Job14CombatWire.ps1`
- `Test-V25SkillLearnAck.ps1`
- `Test-V25WorldTailDynamicSkillStatus.ps1`
- các suite catalog/range/skill/persistence liên quan
- `git diff --check`
- VS2022 Community MSBuild `Debug|Any CPU`, 0 lỗi; warning legacy còn nguyên

Migration/readback:

```text
14 child rows được bổ sung
PublicDB martial catalog = 1400 rows
missingFamilies = 0
```

Runtime hiện tại sau lần restart mới nhất:

```text
GS exe: D:\V24 cu\Truyen_ky\V24_China\GS\bin\Debug\net461\RxjhServer.exe
GS PID: 78604
GS listeners: 1991 / 9001 / 9911
LS exe: D:\V24 cu\Truyen_ky\V24_China\LS\bin\Debug\net461\loginServer.exe
LS PID: 63592
LS listeners: 1303 / 1445
GS-LS: ESTABLISHED qua 127.0.0.1:1445
GS SHA256: 903EB8ABA051205EAFB7D44733C916351673A70D2255A6C40A189768B7630B30
```

PID `59836`/`50796` trong checkpoint cũ là lịch sử, không phải PID hiện tại sau restart.

## 8. Git / bàn giao

- Source V25 ascension hiện vẫn là working tree chưa commit trên nền commit `caca9d51`.
- Không commit checkpoint này cho tới khi nhóm `1000002215` pass gameplay tối thiểu: `+`, cast single/AOE, effect, target count và relog.
- Không khôi phục các thay đổi rejected của Muse liên quan `7000105`; chúng từng gây `MugongH source over`, mất effect toàn bộ và lag.
- Các file chính:
  - `GS/RxjhServer/Players.cs`
  - `GS/RxjhServer/LoaiVoCong.cs`
  - `GS/RxjhServer/PlayersBes.cs`
  - `GS/RxjhServer/World.cs`
  - `GS/RxjhServer/V25Job14MartialBookPolicy.cs`
  - `GS/RxjhServer/V25Job14AscensionSkillPolicy.cs`
  - `GS/migrations/20260923_v25_job14_ascension_groups_7004_7006.sql`
  - `GS/AI_AUDIT_V25/bao_cao/69..73_*.md`

## 9. Quy tắc debug cho AI tiếp nhận

1. Luôn phân biệt **client không phát request** với **GS nhận request rồi reject**.
2. `V25JOB14_SKILL_LEARN_RX` vắng mặt = chưa có bằng chứng GS sai.
3. Không đổi `0x0212`, không đổi byte offset, không xóa record level 0 nếu chưa có capture/client parser chứng minh.
4. Mỗi test chỉ một sách/PID hoặc một thao tác; lưu raw log, marker, DB readback và screenshot riêng.
5. Sau code fix: dừng GS -> build vào `bin\Debug\net461` -> khởi động GS mới -> xác nhận LS/GS handshake -> mới test client.

