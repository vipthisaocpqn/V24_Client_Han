# Báo cáo 81 — Hoàn tất hiển thị cấp 7000601/7000602 cho V25 Job14

Ngày: `2026-09-25`
Phạm vi: V25 client class `23` / GS Job14; chỉ cặp `7000601`, `7000602`.

## Kết luận

**Đã xác nhận và sửa hoàn tất.** Lỗi không nằm ở DB, blob `FLD_升天武功`,
PID, `FLD_INDEX`, sách, skill-plus, catalog `0x0212`, YBi, hay client EXE.

Client nhận đúng rank gameplay qua bảng type-3 của `C0/006B`, nhưng family
`7000600` có một nhánh class-23 riêng để render level. Nhánh này cần thêm ba
bảng phụ trong chính body `0x006B`: PID, rank, và maximum-rank. Serializer GS
để hai entry phụ đó bằng zero vì hai skill native chỉ tồn tại ở type-3. Widget
do đó giữ giá trị constructor `0/1` dù rank gameplay đã là `7`.

## Chứng cứ trước sửa

Runtime read-only lúc `2026-09-25 14:36:49`, client class `23`:

```text
table1[20] = 7000601, level 7
table1[21] = 7000602, level 7

aux[18] = pid 0, rankWord 0, maxWord 0
aux[19] = pid 0, rankWord 0, maxWord 0

widget 7000601 = level 0, maxLevel 1
widget 7000602 = level 0, maxLevel 1
```

Disassembly của `YGOnline.exe` xác định cùng character-status handler copy:

| Body offset | Client memory | Nội dung |
| --- | --- | --- |
| `+0x58` | `0x24339F0` | 76 PID |
| `+0x188` | `0x2433B20` | 76 rank word |
| `+0x220` | `0x2433BB8` | 76 max-rank word |
| `+0x320` | `0x24371E8` | 36 cặp PID/rank type-3 |

Với parent family `7000600`, builder client chọn base index `18`; nó chỉ ghi
`widget+0x544` (rank) và `widget+0x548` (max) khi `maxWord > 1`. Vì vậy dữ liệu
type-3 đúng nhưng không đủ để hiển thị cấp.

## Bản sửa

`GS/RxjhServer/PlayersBes.cs` bổ sung
`GetV25Job14AuxiliaryStatusSkill(martialType, martialIndex)`.

- Chỉ kích hoạt cho `Client.LaV25 && Player_Job == 14`.
- Chỉ overlay hai entry type-0 rỗng: index `18` nhận native type-3 slot `3`
  khi PID đúng `7000601`; index `19` nhận native type-3 slot `6` khi PID đúng
  `7000602`.
- Dùng cùng helper khi serializer ghi PID (`body+0x58`), rank (`body+0x188`) và
  maximum rank (`body+0x220`).
- Không sửa `VoCongMoi`, `FLD_INDEX`, DB/blob, skill-plus, combat, packet size,
  YBi hay `YGOnline.exe`.

Giữ nguyên presentation table type-3 hiện có tại slots `20/21`: bản sửa này
bổ sung contract mà client thiếu, không đổi state gameplay native.

## Chứng cứ sau sửa

Sau build, restart LS/GS và relog, elevated memory probe lúc
`2026-09-25 14:49:57` trả về:

```text
aux[18] = pid 7000601, rankWord 7, maxWord 7
aux[19] = pid 7000602, rankWord 7, maxWord 7

widget 7000601 = level 7, maxLevel 7
widget 7000602 = level 7, maxLevel 7
```

Người dùng xác nhận UI hiển thị `7/7` cho cả hai skill.

## Kiểm thử và runtime

- Tất cả 10 script `GS/AI_AUDIT_V25/tests/Test-V25*.ps1`: PASS.
- VS2022 Community MSBuild `Debug|Any CPU`: `0 Error(s)`, `134 Warning(s)` có
  sẵn trong dự án.
- LS khởi động visible, PID `26332`, listen `1303/1445`.
- GS được dừng trước build và khởi động visible sau build, PID `28188`, listen
  `1991/9001/9911`, kết nối `127.0.0.1:1445` established.
- Binary runtime SHA-256:
  `FDB60C57F99CB240DDFD56236DA183653A1781FB600CDB9600BAB25BA9BDFF6E`.

## Phòng ngừa hồi quy

`GS/AI_AUDIT_V25/tests/Test-V25Job14RankWireSlots.ps1` nay kiểm tra:

1. presentation mapping không làm đổi index gameplay;
2. helper auxiliary tồn tại, bị khóa đúng entries `18/19` và đúng hai PID;
3. helper đọc đúng native slots `3/6`;
4. cả PID, rank, max rank đều dùng cùng overlay.

Mọi kết luận remap slot/patch EXE cũ chỉ là bước phân tích bị runtime phủ định.
Nguồn chân lý cuối cùng là snapshot RAM trước/sau ở trên và xác nhận UI `7/7`.
