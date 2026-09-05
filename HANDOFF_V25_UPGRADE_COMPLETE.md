# HANDOFF — Nâng cấp Client V24 lên mục tiêu Client V25 Korea

Ngày chốt: 2026-09-05
Workspace: `D:\V24 cu\Truyen_ky\V24_China`
Mục tiêu: dùng full Client V25 làm client chính, điều chỉnh launcher/LS/GS/DB theo bằng chứng của Client V25 và server tương thích.

---

## 0. Kết luận quan trọng nhất

### Nguồn client

**Client V24 và full Client V25 đều là binary MGame/Yulgang Korea**, không phải client Trung Quốc.

Bằng chứng trong executable:

- `MMALL_YULGANG`, `MMALL_YULGANG3`;
- `www.yulgang.com`;
- `sign.mgame.gamemania.co.kr`;
- V25: `yulgang.mgame.com`, `yulgang.gamemania.co.kr`;
- V25: `korea.mp3`, `korea2.mp3`;
- V25 build path: `2_KOREA_EMERGENCY`;
- V24 build path: `VS_2022_KOREA_JUJAK_1`.

Tên `V24_China`, `HKF_V25_2`, `Hiệp Khách Free` chỉ là tên workspace/đóng gói/private server, không phải nguồn phát hành binary.

### Client V25 đã kết nối GS local

Đã chứng minh bằng runtime launcher:

```text
Launcher dự án
→ Client V25
→ LS local
→ GS local
```

Đã pass:

```text
0x8000
0x8001 mode=10
0x8051
0x8017
0x800C
0x8064
0x055F
0x0560
0x0002
0x2015
0x0169
0x1606
0x0004
0x0010
0x0011
```

Client V25 đã hiện được màn hình/danh sách nhân vật.

### Chưa hoàn tất

Client V25 vẫn chưa tạo nhân vật và chưa vào map ổn định với GS local. Blocker cuối hiện nằm ở:

1. response kiểm tra tên `0x0039` phải đúng format V25;
2. command create `0x0014` chưa được Client gửi sau response local;
3. sau character login, GS local chưa hoàn chỉnh chuỗi post-login/map.

Chưa migration DB gameplay Phoenix/item/skill production.

---

## 1. Đường dẫn quan trọng

### Launcher chính

```text
D:\V24 cu\Truyen_ky\V24_China\tools\ygame_launcher.py
```

Không dùng:

```text
tools/dist/V24AutoLauncher.exe
```

Launcher chính hỗ trợ:

```powershell
python tools\ygame_launcher.py --client-profile v25
```

Profile mặc định vẫn là V24.

### Client V24

```text
D:\V24 cu\YulgangOnline\Client\YGOnline.exe
```

### Full Client V25

```text
D:\HKV25\HKF_V25_2\Client\YGOnline.exe
```

### GS source/binary

```text
GS/RxjhServer/Players.cs
GS/RxjhServer.Network/NetState.cs
GS/RxjhServer/SendItem.cs
GS/RxjhServer/ItemInfo.cs
GS/RxjhServer/ItemStorageResolver.cs
GS/bin/Debug/net461/RxjhServer.exe
```

### LS source/binary

```text
LS/loginServer/Player.cs
LS/loginServer/Listener.cs
LS/loginServer/World.cs
LS/bin/Debug/net461/loginServer.exe
```

### Database

SQL Server:

```text
SERVER=PC-CUA-THINH-VL
UID=sa
PWD=123
```

DB:

```text
PublicDB
rxjhgame
rxjhaccount
bbg
```

---

## 2. Commit history của đợt nâng cấp

```text
38457973 docs(audit): establish V25 uplift baseline
409d9264 docs(audit): map GS pet and skill integration
a8a86abb docs(audit): record V25 asset PID evidence
6d844560 feat(migration): prepare guarded Phoenix uplift
ea40e1c3 docs(audit): baseline encrypted V25 resources
7410d0f2 test(migration): verify Phoenix SQL schema rollback
d2406dcf docs(tools): clarify cfg decoder applicability
8ab1a591 test(cfg): validate YBi family decoders
e1679d1c feat(compat): harden V25 server selection parsing
9d3737ec test(compat): verify V25 target builds
b50c7ccf docs(audit): confirm V24 and V25 are MGame Korea clients
6a5ea54c feat(capture): add read-only Hiệp Khách Free monitor
b905907a feat(capture): add pktmon capture for HKFree GS
0d84b895 docs(capture): establish HKFree V25 GS wire contract
8d4c6d31 test(capture): extract HKFree V25 handshake frames
41ac6b45 feat(gs): add captured V25 handshake adapter
6b608515 fix(gs): restore normalized V25 handshake frame
a1c38494 feat(gs): continue V25 handshake ACK sequence
5ccf0379 fix(gs): send full empty V25 character list
49d5289a docs(audit): verify V25 font and launcher hook dependencies
4032d080 fix(gs): trace V25 character name encoding
45fd2095 fix(gs): send V25 name-check response as raw frame
a6d9c245 fix(gs): correct V25 name-check frame length
2cfd62a0 fix(gs): build V25 name-check frame by offsets
c123471c fix(capture): clear stale pktmon session before capture
ed2abb96 feat(capture): add standalone Python HKFree recorder
c9d03f9a fix(capture): include HKFree remote GS ports
```

Các thay đổi người dùng có từ trước vẫn còn untracked/modified; không tự ý reset.

---

## 3. Launcher V25

`tools/ygame_launcher.py` đã thêm profile:

```python
CLIENT_PROFILES = {
    "v24": {
        "root": r"D:\V24 cu\YulgangOnline",
        "sha256": "45fccb817281e6efb6e0231afcacdb895e3b80bc2e1d261a34a64b8ebd7c9e7f",
        "stage_s_cfg": True,
    },
    "v25": {
        "root": r"D:\HKV25\HKF_V25_2",
        "sha256": "036eebc5b54a66b2297a56f486454ba81f64ca030bf8f7036b9f8b42a7bbaefb",
        "stage_s_cfg": False,
    },
}
```

Profile V25:

- dùng `D:\HKV25\HKF_V25_2\Client\YGOnline.exe`;
- cwd đúng thư mục Client V25;
- không stage `s.cfg` từ Client V24;
- vẫn dùng proxy LS/GS/capture của launcher dự án;
- vẫn truyền command-line:

```text
YGOnline.exe 127.0.0.1 13040 0 1000 USER PASSWORD_OR_TOKEN
```

Tests:

```text
tools/test_launcher_compat.py: 5/5 PASS
tools/test_launcher_profiles.py: 5/5 PASS
```

---

## 4. Font/DLL/hook

Audit: `tools/audit_client_hooks.py`, `GS/client_hook_audit.json`.

### Client V24

`YGOnline.exe` import trực tiếp:

- `font.dll` ordinal 1;
- `ddraw.dll`;
- `IMM32.dll`;
- `WS2_32.dll`.

### Client V25

`YGOnline.exe`/`YBOnline.exe` cũng import trực tiếp:

- `font.dll`;
- `ddraw.dll`;
- `IMM32.dll`;
- `WS2_32.dll`.

### Launcher Hiệp Khách Free

`Launcher.exe` có API:

```text
CreateRemoteThread
WriteProcessMemory
VirtualAllocEx
```

Có khả năng inject/patch, nhưng chưa có bằng chứng runtime module nào được inject. Client V25 đã vượt LS/GS handshake bằng launcher dự án mà không inject thêm font.dll.

**Không tự inject font.dll lần nữa** khi chưa có bằng chứng; double-hook có thể gây crash.

---

## 5. CFG/YBi

### YBi chính

| Bản | Size | Item stride |
|---|---:|---:|
| V24 | 47.187.776 B | 852 B |
| V25 | 47.967.812 B | 876 B |

Cùng họ giải mã `YbiDecrypt`, round-trip byte chính xác.

Decoded artifacts local:

```text
GS/YBi_V24_decoded.bin
GS/YBi_V25_decoded.bin
```

V25 có khoảng 460 PID item mới so với V24; phần lớn là:

- 432 fashion/visual;
- 14 mount/motor;
- 14 event/MLC/type marker.

Không copy nguyên `YBi.cfg` V25 sang V24.

### YBi type2

V25 có file:

```text
D:\HKV25\HKF_V25_2\Client\ybi_type2.cfg
```

Kết quả:

- decode/encode round-trip PASS;
- stride 852 B;
- 3.306 PID duy nhất;
- 2.571 PID đã có DB;
- 735 PID thiếu DB;
- chủ yếu nhóm 169/269xxxx.

Client V24 executable đã có tham chiếu `ybi_type2`, nhưng V24 không có file type2 trong cây client.

Không INSERT/copy toàn bộ 735 PID; có thể là variant/event/resource-only.

### ybmsg-new.cfg

Decode/encode round-trip PASS. Đây là message table, không phải item table.

### Resource mã hóa riêng

Các file sau dùng format khác, header `7D 85 84 F2`:

```text
resource.cfg
resource1.cfg ... resource6.cfg
resource_mob.cfg
resource_pet.cfg
resource_soulpet.cfg
resource_weapon.cfg
resource_weapon_match.cfg
```

Chưa giải mã được bằng YBi key. Không hex-guess.

---

## 6. Database hiện tại

### PublicDB

| Bảng | Số dòng |
|---|---:|
| `TBL_XWWL_ITEM` | 12.094 |
| `TBL_XWWL_KONGFU` | 1.370 |
| `TBL_XWWL_SKILL` | 168 |
| `TBL_XWWL_MONSTER` | 1.965 |
| `TBL_XWWL_NPC` | 54.192 |
| `TBL_XWWL_DROP` | 705 |
| `TBL_XWWL_OPEN` | 1.632 |
| `TBL_XWWL_MAP` | 1.048 |
| `TBL_XWWL_EXP` | 255 |
| `TBL_XWWL_EXP2` | 256 |

### rxjhgame

- `TBL_XWWL_Char`: 2.238.
- Các bảng item/skill/kongfu nội dung nằm ở PublicDB, không phải rxjhgame.

### bbg

- `ITEMSELL`: 165.
- `RXJH_WEB_SHOP_ITEM`: 158.

### Pet/mount

Không có bảng PET/MOUNT riêng. Pet dùng:

- dữ liệu nhân vật;
- `FLD_SKILLS`;
- `FLD_KONGFU`;
- `人物灵兽`;
- `宠物装备栏`;
- asset/resource client;
- GS logic.

---

## 7. KONGFU/skill mới

### Phoenix

YBi V25 có:

```text
790100 Thần Phượng Điều Luyện
790101 Lạc Phượng Thần Công
790102 Phong Trảm Thần Công
790103 Phượng Hậu Thần Công
```

DB thiếu cả 4 PID trong `TBL_XWWL_KONGFU`.

Đã tạo nhưng chưa apply:

```text
GS/migrations/20260905_phoenix_kongfu.sql
```

Migration:

- transaction;
- backup table;
- `IF NOT EXISTS`;
- verify query;
- rollback mặc định;
- `FLD_JOB=0` để REVIEW REQUIRED.

Lý do chưa apply: chưa xác định chắc Phoenix `FLD_JOB`/pet type và metadata combat.

### Job14

DB hiện có:

```text
750100–750103, FLD_JOB=14
```

V24 executable chỉ có 13 slot; V25 executable có `jobinfo_icon14` reference.

Chưa đủ bằng chứng model/resource/job14 playable end-to-end.

### Skill

Không nhập toàn bộ scan V25. Scan lẫn:

- skill player;
- NPC;
- event/system;
- DBP;
- khu tu luyện;
- effect.

---

## 8. Capture Hiệp Khách Free

### Endpoint

Monitor xác định:

```text
LoginServer: hkf.myvnc.com:29904
GameServer: 14.180.187.230:29901
```

Launcher/API:

```text
104.21.81.10:80
104.21.81.10:443
```

### Capture file

```text
tools/v25_session_a.pcapng
tools/v25_session_a_monitor.jsonl
tools/captures/v25_session_a_remote/
```

### Flow LoginServer

```text
Client → LS 0x8000 49 B
Client → LS 0x8051 38 B
Client → LS 0x800C 13 B
LS → Client 0x8001
LS → Client 0x8017
LS → Client 0x8064
```

### Flow GameServer

```text
Client → GS 0x055F 309 B
GS → Client 0x0560 309 B
GS → Client 0x0002 72 B
GS → Client 0x2015 34 B
GS → Client 0x0169 16 B
Client → GS 0x1606
GS → Client 0x0004
Client → GS 0x0010
GS → Client 0x0011 3491 B
Client → GS 0x0038
GS → Client 0x0039 42 B
Client → GS 0x0014
```

Sau vào map:

```text
0x00C0
0x0071
0x0212
0x0007
0x00B0
0x001A
0x003A
0x0066
0x0079
0x0105/0x100B
```

### Packet tạo nhân vật

Server thật:

```text
0x0038 → 0x0039 → 0x0014
```

`0x0038` là kiểm tra tên; response `0x0039` server thật dài 42B; sau đó Client gửi `0x0014` là create thật.

---

## 9. GS fixes đã thực hiện

### Fix 1 — V25 handshake

`Players.cs` thêm xử lý `0x055F`.

Do `NetState.HandleReceive` bỏ 2 byte inner length trước dispatch, handler phải nhận 307B và khôi phục thành 309B.

GS trả:

```text
0x0560
0x0002
0x2015
0x0169
```

### Fix 2 — Character list rỗng

V24 fallback cũ trả 19B. V25 cần full template khoảng 3903B/3491B tùy dialect.

Đã thay nhánh rỗng để dùng full legacy character template.

### Fix 3 — Name-check response

Response V25 phải là raw frame 42B. Không dùng `NetState.Send()` vì wrapper V24 làm hỏng frame.

Đã dùng:

```csharp
base.Client.SendFullPacket_V22(array);
```

Template được dựng bằng offset:

```text
frame length = 42
sequence = 0x0000014B
opcode = 0x0039
payload length = 0x0014
status = 1
name offset = 18
terminator = 55 AA
```

### Fix 4 — CP936 name parsing

Tên trong `检查人物是否存在` và `创建人物` dùng:

```csharp
Encoding.GetEncoding(936)
```

Có telemetry:

```text
V25NAMECHECK
V25CREATE
```

### Fix 5 — LS 0x800C

Đọc u32 zone/channel thay vì byte thấp, validate bounds.

---

## 10. Blocker hiện tại

### A. Local 0039 còn khác remote

Sau fix gần nhất log local:

```text
GS2C CMD=0x0039 LEN=42
```

Client không còn treo cứng như trước, nhưng chưa gửi `0x0014` trong một số lượt.

Cần so sánh chính xác:

```text
Remote 0039:
AA55 2400 4B010000 3900 1400 01000000 [name] ... 55AA

Local phải giống hoàn toàn:
sequence = 4B 01 00 00
name bắt đầu offset 18
```

### B. Character login/map

Sau khi character list pass, local Client V25 gửi:

```text
0x0016
0x0180
0x008F
0x0005
```

Local GS trả `0x0020` rồi có thể disconnect. Server thật tiếp tục trả:

```text
0x00C0
0x0071
0x0212
```

Cần trace `人物登陆()` và các hàm post-login để xác định exception/state/packet thiếu.

### C. Font hook

Chưa có bằng chứng thiếu font hook gây blocker. Client V25 đã load `font.dll` qua PE và vượt handshake. Chỉ xử lý hook sau khi packet/message đã đúng.

---

## 11. Build/test đã chạy

- GS Debug: 0 error, 133 warning legacy.
- GS Release: 0 error, 133 warning legacy.
- LS Debug: 0 error, 3 warning legacy.
- LS Release: 0 error, 3 warning legacy.
- Launcher tests: 10/10 PASS.
- YBi V24/V25/type2 round-trip: PASS.
- SQL Phoenix schema dry-run: tạo record staging `COUNT=1`, rollback hoàn tất.
- V25 `0x055F → 0x0560` raw vector: PASS.

---

## 12. Cách chạy runtime local

Khởi động LS/GS mới:

```powershell
powershell -ExecutionPolicy Bypass -File `
  "D:\V24 cu\Truyen_ky\V24_China\tools\start_v25_target.ps1"
```

Kiểm tra port:

```powershell
netstat -ano | Select-String '1303|1445|1991|9911|9001'
```

Chạy Client V25 bằng launcher chính:

```powershell
python "D:\V24 cu\Truyen_ky\V24_China\tools\ygame_launcher.py" `
  --client-profile v25 `
  --log-file "D:\V24 cu\Truyen_ky\V24_China\tools\runtime_v25_test.log"
```

Vì Client yêu cầu Administrator, người dùng cần bấm UAC và nút Đăng nhập.

Log:

```text
tools/runtime_v25_test.log
tools/captures/session_*/events.jsonl
GS/bin/Debug/net461/logs/封包_*.txt
GS/bin/Debug/net461/logs/登陆日志_*.log
GS/bin/Debug/net461/logs/错误日志_*.log
GS/bin/Debug/net461/logs/BugLog_*.txt
```

---

## 13. Cách tiếp tục cho AI tiếp nhận

### Bước 1 — Chốt 0039

- Đọc raw local `GS2C CMD=0x0039`.
- So byte-by-byte với remote frame trong:
  ```text
  GS/hkfree_frames_20260905/
  ```
- Đảm bảo 42B, sequence 0x14B, name offset 18.
- Xác nhận Client gửi `0x0014`.

### Bước 2 — Chốt create local

- Bắt packet `0x0014` từ Client V25.
- Đối chiếu offset:
  - name;
  - face;
  - job;
  - gender;
  - hair/color/sound;
  - response success/error.
- Sửa handler `创建人物` nếu field offset khác.
- Test DB `TBL_XWWL_Char` sau insert.

### Bước 3 — Chốt character login/map

- Instrument `人物登陆()` theo biến `num`.
- Xác định exception hoặc điều kiện disconnect.
- So packet đầu tiên sau `0x0020` với server thật.
- Không gửi packet hard-code nếu chưa xác định ID/field động.

### Bước 4 — Chốt inventory/skill

- So `0x0071` và `0x0212` remote/local.
- Kiểm tra item wire vẫn 77B hay cần version branch.
- Không đổi `World.数据库单个物品大小` khi chưa có evidence.

### Bước 5 — DB migration

Chỉ sau khi login/map local pass:

1. Phoenix KONGFU 790100–103.
2. Gumiho/Tam Vĩ.
3. Item chọn lọc.
4. Skill có metadata/effect.
5. Job14 nếu model/resource/packet đủ.

Mỗi migration phải có:

- backup;
- preflight;
- transaction;
- verify;
- reload GS;
- runtime test;
- rollback;
- commit riêng.

---

## 14. Không được làm

- Không gọi V25 là client Trung Quốc.
- Không copy nguyên `YBi.cfg` V25 sang V24.
- Không nhập toàn bộ 460 item mới.
- Không nhập toàn bộ 735 type2 PID.
- Không nhập toàn bộ skill scan.
- Không tạo bảng PET/MOUNT mới theo tên đoán.
- Không inject font.dll lần hai khi chưa có evidence.
- Không đổi global `Encoding.Default`.
- Không đổi item wire 77B thành layout khác khi chưa có capture.
- Không apply Phoenix migration đang để `FLD_JOB=0 REVIEW REQUIRED`.
- Không coi build pass là runtime pass.

---

## 15. Trạng thái bàn giao

### Đã đạt

- [x] Xác định V24/V25 đều MGame Korea.
- [x] Launcher project chạy full Client V25.
- [x] LS handshake V25.
- [x] GS handshake 055F/0560.
- [x] ACK 0002/2015/0169.
- [x] Character list V25 hiển thị.
- [x] Capture server Hiệp Khách Free hai chiều.
- [x] Capture create 0038/0039/0014.
- [x] YBi V25 decode/round-trip.
- [x] YBi type2 decode/round-trip.
- [x] DB/schema audit.
- [x] Font/DLL import audit.
- [x] GS Debug/Release build pass.
- [x] LS Debug/Release build pass.

### Chưa đạt

- [ ] Tạo nhân vật Client V25 trên GS local.
- [ ] Vào map bằng Client V25 trên GS local.
- [ ] Đồng bộ character login post-0020.
- [ ] Đồng bộ inventory 0x0071.
- [ ] Đồng bộ skill 0x0212.
- [ ] Apply Phoenix DB migration.
- [ ] Apply Gumiho migration.
- [ ] Port item/type2 chọn lọc.
- [ ] Port job14 end-to-end.
- [ ] Runtime acceptance đầy đủ.

**Điểm dừng chính xác:** Client V25 đã nói chuyện được với LS/GS local và hiện danh sách nhân vật; bước tiếp theo là sửa response/flow tạo nhân vật và post-login map, chưa phải migration DB nội dung.
