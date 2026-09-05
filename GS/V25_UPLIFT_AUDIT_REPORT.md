# V25 Uplift Audit — Client V24 + Client V25 + GS + DB + LS

- **Mục tiêu:** nâng cấp nội dung Client V24 đang chạy với GS/LS local theo dữ liệu mới của Client V25; đồng bộ những phần thiếu giữa client, GS source, DB và LS khi thật sự cần.
- **Ngày audit:** 2026-09-05.
- **Phạm vi:** read-only đối với binary/client và SQL; chưa INSERT/UPDATE/DELETE dữ liệu nội dung mới trong batch audit này.
- **Nguyên tắc:** mọi kết luận phải có bằng chứng tĩnh, wire, source hoặc SQL; không copy nguyên file YBi V25 sang V24; không nhập toàn bộ PID scan khi chưa phân loại.

## 0.1 Audit font/DLL hook

Artifact: `GS/client_hook_audit.json`, tool: `tools/audit_client_hooks.py`.

Kết quả:

- Client V24 `YGOnline.exe` import trực tiếp `font.dll`, `ddraw.dll`, `IMM32`, `WS2_32`; không cần launcher inject lại để socket/font loader khởi động.
- Full Client V25 `YGOnline.exe` cũng import trực tiếp `font.dll`/`ddraw.dll`/`IMM32`/`WS2_32` theo cùng mô hình PE dependency.
- `D:\HKV25\HKF_V25_2\Launcher.exe` import/có chuỗi API `CreateRemoteThread`, `WriteProcessMemory`, `VirtualAllocEx`, nên launcher Hiệp Khách Free có khả năng inject/patch module; nhưng chưa có bằng chứng module nào được inject trong runtime.
- Không tự inject DLL từ launcher dự án: Client V25 đã tự load dependency qua PE, và launcher dự án đã vượt LS/GS handshake mà không inject.
- Lỗi message tạo nhân vật hiện chưa được quy kết cho thiếu font hook; cần đối chiếu packet/message trước khi thay font.

## 0. Xác định nguồn/biến thể client

Audit trực tiếp executable cho thấy **Client V24 và Client V25 đều là client Hàn Quốc của MGame/Yulgang**, không phải client Trung Quốc.

Bằng chứng trong cả hai executable:

- `MMALL_YULGANG`, `MMALL_YULGANG3`;
- `www.yulgang.com`;
- `sign.mgame.gamemania.co.kr`;
- đường dẫn build Korea của MGame;
- Client V25 thêm `yulgang.mgame.com`, `yulgang.gamemania.co.kr`, `korea.mp3`, `korea2.mp3` và `2_KOREA_EMERGENCY`.

`V24_China`, `HKF_V25_2` và “Hiệp Khách Free” chỉ là tên workspace/private-server/đóng gói local, không phải nguồn phát hành binary. Các asset như `Marriage_Map_China.bmp` tồn tại song song với `Marriage_Map_Korea.bmp` và không đủ để kết luận bản Trung Quốc.

Hệ quả: mục tiêu đúng là **đưa full Client V25 Korea vào chạy với GS/LS local**, sau đó điều chỉnh GS/DB theo wire/data contract của build V25 Korea. Không được dùng giả định “V25 là client Trung Quốc” để chọn encoding, opcode hoặc schema.

## 1. Artifact và cách tái chạy

| Artifact | Vai trò |
|---|---|
| `tools/v25_uplift_audit.py` | Tool audit read-only: inventory, hash, YBi metadata, slot icon, source markers, DB schema/count/PID |
| `GS/v25_uplift_audit.json` | Kết quả audit tự động của phiên này |
| `GS/v25_audit_file_diff.json` | Chi tiết file chỉ có ở V25/chung đổi size |
| `GS/v25_content_diff.json` | Diff PID item/skill/kongfu từ YBi đã decode |
| `GS/v25_kongfu_skill_diff.json` | Scan tinh chỉnh vùng võ công/khí công |
| `GS/CLIENT_COMPATIBILITY_PROGRESS.md` | Hồ sơ protocol/runtime V24-LS/GS đã xác minh trước đó |
| `tools/CLIENT_DEEP_MAP.md` | Phân tích PE, command-line, LS protocol, GS framing của client V24 |

Chạy lại:

```powershell
python tools\v25_uplift_audit.py
python -m py_compile tools\v25_uplift_audit.py
```

Tool không thực hiện SQL ghi dữ liệu.

## 2. Baseline binary và cây file

### 2.1 Executable

| Thành phần | V24 | V25 | Kết luận |
|---|---:|---:|---|
| `YGOnline.exe` | 12,217,856 B | 15,878,032 B | V25 là executable khác đáng kể, không thể thay thế trực tiếp mà không audit protocol/runtime |
| SHA-256 V24 | `45fccb817281e6efb6e0231afcacdb895e3b80bc2e1d261a34a64b8ebd7c9e7f` | — | Hash đã khóa trong `CLIENT_DEEP_MAP.md` |
| SHA-256 V25 | — | `036eebc5b54a66b2297a56f486454ba81f64ca030bf8f7036b9f8b42a7bbaefb` | Binary đã nhận diện đúng từ full client |

### 2.2 Character slot

- V24 chứa `jobinfo_icon1`…`jobinfo_icon13`, không có tham chiếu `jobinfo_icon14` trong executable.
- V25 chứa `jobinfo_icon1`…`jobinfo_icon14` và có tham chiếu `jobinfo_icon14`.
- V25 có file `datas/interface/DATA/character_select/jobinfo_icon14.bmp` và bản `DATA-old`.
- V24 có một file icon14 trong cây dữ liệu cũ, nhưng executable V24 không tham chiếu nó.

**Kết luận:** V25 có hỗ trợ executable/UI cho slot 14; V24 không đủ chỉ bằng cách copy icon. Cần port executable hoặc một patch binary có kiểm chứng; không được kết luận job14 playable end-to-end chỉ từ icon.

### 2.3 Inventory dữ liệu

V25 có thêm các CFG quan trọng không xuất hiện trong Client V24:

- `resource_weapon_match.cfg`: resource mapping vũ khí mới.
- `ybi_type2.cfg`: YBi-family type2, giải mã/encode round-trip thành công bằng `ybi_tool.py`; decoded header có PID/count `0x2633` = 9779 và layout item stride 852.
- `ybmsg-new.cfg`: message table mới.
- `ybopt2_vipthisao.cfg`: cấu hình XML riêng của client V25.
- `ygdel.cfg`: file rỗng.

`ybi_type2.cfg` là candidate cần kiểm tra tiếp vì Client V24 không có file tương ứng. V24 executable thực tế có tham chiếu `ybi_type2`, nhưng chưa có file type2 trong cây Client. Decode/encode round-trip đã PASS. Audit `GS/ybi_type2_db_diff.json` xác định 3.306 PID duy nhất; 2.571 PID đã có trong `PublicDB.TBL_XWWL_ITEM`, 735 PID thiếu, phần lớn nhóm 169/269xxxx. Không INSERT tự động vì đây có thể là variant/event/resource-only.

So sánh `Client/` và `datas/` tương ứng:

- Client tree: V24 966 file, V25 298 file theo thư mục client đã bàn giao; chênh lệch chịu ảnh hưởng V25 có ít file phụ trợ hơn và nhiều dữ liệu nằm ở root/datas.
- Datas tree: V24 151.764 file, V25 118.681 file.
- V25-only trong `datas`: **4.245 file**.
- V25-only chủ yếu:
  - 3.067 BMP
  - 438 D2S
  - 227 SKIN
  - 111 ANI
  - 72 AMD
  - 61 DXT
  - 51 PTH
  - 19 FXM
- 206/119 file chung khác size tùy phạm vi inventory; các file đổi size phải được kiểm tra theo nhóm, không copy toàn bộ mù.

Nhóm UI V25-only rất lớn: pet UI, raid, castle war, autosell, bingo/minigame, honor, khu tu luyện, item preview. Đây là các update hệ thống; cần tách batch, không gộp vào batch Phoenix/Gumiho.

## 3. YBi: cấu trúc và rủi ro tương thích

Cả hai file dùng cùng họ mã hóa `YbiDecrypt` đã được xác minh round-trip trong `GS/ybi_tool.py`, nhưng layout item đã đổi:

| Bản | Kích thước mã hóa | Stride item đã xác minh |
|---|---:|---:|
| V24 | 47.187.776 B | 852 B |
| V25 | 47.967.812 B | 876 B |

YBi V25 được decode thành `GS/YBi_V25_decoded.bin`; V24 thành `GS/YBi_V24_decoded.bin`.

- Parser V25 xác định 5.105 record theo layout 876 B.
- Parser V24 xác định 4.731 record theo layout 852 B.
- Đây là số record parser nhận diện trong vùng khảo sát, **không gọi là tổng số item tuyệt đối** nếu chưa chốt toàn bộ section boundary.
- V25 có khoảng 460 PID item mới so với tập PID V24 trong `v25_content_diff.json`.

**Không được làm:** copy nguyên `YBi.cfg` V25 đè lên Client V24. Parser V24 sẽ đọc sai record vì stride khác.

**Phương pháp port item an toàn:**

1. Chọn PID theo DB/asset thực tế, không lấy toàn bộ 460 PID.
2. Decode V25 và V24.
3. Chuyển record V25 876 B sang record V24 852 B theo field map đã xác minh.
4. Giữ cấu trúc/section/key V24.
5. Encode lại bằng `ybi_tool.py`.
6. So sánh byte/round-trip và test client với từng nhóm PID.
7. Chỉ sau khi client đọc ổn mới bổ sung DB/asset tương ứng.

## 4. Nội dung mới theo PID

### 4.1 KONGFU

V25 có bộ mới chắc chắn nhất:

| PID | Tên V25 | DB hiện tại |
|---:|---|---|
| 790100 | Thần Phượng Điều Luyện | thiếu |
| 790101 | Lạc Phượng Thần Công | thiếu |
| 790102 | Phong Trảm Thần Công | thiếu |
| 790103 | Phượng Hậu Thần Công | thiếu |

DB `PublicDB.dbo.TBL_XWWL_KONGFU` hiện có 1.370 dòng. Đã có:

- Gumiho/Tam Vĩ không đồng nhất hoàn toàn theo PID scan; Tam Vĩ `700200-700203` đang có trong DB và gán `FLD_JOB=6`.
- Job14 đang có võ công `750100-750103`, gán `FLD_JOB=14`.
- Job20/21/22 đã có 4 võ công mỗi nhóm.
- Phoenix `790100-790103` chưa có.

**Kết luận batch:** Phoenix là ứng viên port đầu tiên. Chưa ghi DB trong batch audit.

### 4.4 Resource mã hóa của V25

Các file `resource.cfg`, `resource_weapon.cfg`, `resource_pet.cfg`, `resource_soulpet.cfg` dùng họ mã hóa riêng (header `7D 85 84 F2`), không thể áp dụng `YbiDecrypt`. So sánh header cho thấy V25 có thêm record/section:

| File | V24 | V25 | Chênh lệch |
|---|---:|---:|---:|
| `resource_pet.cfg` | 15.804 B | 20.356 B | +4.552 B |
| `resource_soulpet.cfg` | 16.300 B | 18.960 B | +2.660 B |
| `resource_weapon.cfg` | 77.485 B | 105.219 B | +27.734 B |
| `resource_weapon_match.cfg` | không có | 823 B | mới ở V25 |
| `resource_mob.cfg` | 98.748 B | 120.995 B | +22.247 B |

Byte count trong header tăng ở V25, nhưng record mapping chưa được giải mã. Vì vậy chưa thể khẳng định resource mới là model job14 hay chỉ là pet/weapon/map bổ sung. Đây là blocker kỹ thuật trước khi port job14; không được đổi resource mã hóa bằng hex đoán.

### 4.2 SKILL

DB `PublicDB.dbo.TBL_XWWL_SKILL` hiện có 168 dòng. Scan YBi V25 cho thấy nhiều PID mới nhưng lẫn:

- skill player;
- NPC/system/event;
- hiệu ứng combat;
- DBP/khu tu luyện;
- tên quản lý NPC.

Không được nhập cả danh sách scan vào DB. Nhóm PID 553–580 có dấu hiệu liên quan Quyền Sư/DBP, nhưng cần mapping source và metadata trước khi port. Nhóm 815–883 phần lớn là NPC/quản lý khu tu luyện, không phải skill player.

**Cổng kiểm tra trước khi thêm skill:**

1. PID có record hợp lệ trong YBi V25 ở đúng section skill.
2. Có tên/description/metadata tương ứng.
3. Có tham chiếu trong executable hoặc packet runtime.
4. Có mapping job/index trong DB.
5. GS có logic áp dụng effect; nếu không, chỉ thêm DB sẽ tạo skill “có tên nhưng không hoạt động”.

### 4.3 ITEM

DB `PublicDB.dbo.TBL_XWWL_ITEM` có 12.094 dòng. V25 có khoảng 460 PID item mới theo diff parser, gồm item event, thời trang, cưỡi, kỷ niệm và item liên quan thần thú.

Cần phân loại theo:

- item có trong DB V25 nhưng thiếu DB V24;
- item có YBi nhưng thiếu asset/icon;
- item có asset nhưng không có item DB;
- item chỉ là event/unused;
- item có model `.d2s` mới và cần copy asset.

Không được dùng tên để join; phải dùng `FLD_PID`/ID. Không được dùng các dòng `?` hiện có trong DB làm nguồn dịch ngược.

Ma trận chi tiết `GS/v25_item_port_matrix.json` cho thấy trong 460 PID V25-only:

- 432 PID là nhóm fashion/visual (chủ yếu 169/269xxxx).
- 14 PID là mount/motor nam-nữ.
- 14 PID là event/MLC/type marker.
- Chỉ 18 PID đã có record DB do overlap/định danh khác.

Vì vậy batch item tiếp theo phải chọn theo gameplay cụ thể; không đồng bộ 460 PID hàng loạt.

## 5. Thần thú, thú cưỡi và asset

### 5.1 Phoenix

V25 có bộ hoàn chỉnh:

- 12 animation `Phoenix_*.ani`;
- `BonePhoenix.bon`;
- 25 mesh `Body_*Phoenix_*.skin` / `Head_*Phoenix_*.skin`;
- 25 texture `.d2s`;
- 5 biến thể Dark/Fire/Ice/Thunder/Wind;
- hiệu ứng `.amd`, `.fxm`;
- icon pet Phoenix.

V24 chỉ có một số asset Phoenix cũ như `phoenix.fxm`; thiếu bộ mesh/texture/animation đầy đủ.

### 5.2 Gumiho

Patch 2081 đã có asset Gumiho/BabyGumiho, animation và icon; V24 không có đủ bộ. Võ công liên quan được xác định trước là `710200-710203`. Cần kiểm tra lại DB/item PID chính xác trước khi ghi.

### 5.3 Tam Vĩ

DB đã có `700200-700203`, nhưng asset riêng chưa xác định đầy đủ trong patch. Không copy/đăng ký thêm asset nếu chưa có file model/animation tương ứng.

### 5.4 Database pet/mount

Không tìm thấy bảng riêng tên PET/MOUNT trong các DB hiện tại. Kiến trúc hiện tại biểu diễn nội dung qua:

- `PublicDB.dbo.TBL_XWWL_ITEM`;
- `PublicDB.dbo.TBL_XWWL_KONGFU`;
- resource/asset phía client;
- logic GS.

Không tạo bảng PET/MOUNT mới theo phỏng đoán. Cần trace source GS để xác định field item/pet đang được dùng.

## 6. GS và LS compatibility

### 6.0 Source map đã xác minh

- `GS/RxjhServer/PlayersBes.cs:7459-7462`: khởi tạo `人物灵兽` từ dữ liệu nhân vật.
- `GS/RxjhServer/PlayersBes.cs:9349-9449`: đọc/khôi phục mảng khí công từ `FLD_SKILLS`; ID khí công được tính theo `Player_Job`.
- `GS/RxjhServer/PlayersBes.cs:9537-9617`: đọc/khôi phục mảng võ công từ `FLD_KONGFU`, lọc theo job/zx/job-level/level.
- `GS/RxjhServer/PlayersBes.cs:20715-20753`: packet thông tin pet gửi tên, level, job, và PID võ công pet trực tiếp.
- `GS/RxjhServer/PlayersBes.cs:18983`: dữ liệu KONGFU nhân vật được lưu dạng `varbinary(1404)`; không thể mở rộng tùy ý mà chưa kiểm tra layout client.
- `GS/RxjhServer/ItemInfo.cs:812-814` và `ItemStorageResolver.cs:43`: pet equipment dùng `人物灵兽.宠物装备栏`, không có bảng PET riêng.
- `GS/RxjhServer/NpcClass.cs:3198-3207`: pet nhận kinh nghiệm khi đánh quái; cấp tối đa hiện tại và công thức nằm trong GS.
- `GS/RxjhServer/MissionClass.cs:127-323`: tiến cấp pet theo các mốc level/job-level hard-code.
- `GS/RxjhServer/Form1.cs:1005,1131,1777,2165,2417`: GS có reload KONGFU/ITEM/SKILL runtime.
- `GS/RxjhServer/Players.cs:1497-1515,23935-24556`: dispatcher xử lý command character list/create/delete/login/exists.

**Hệ quả:** port pet/thần thú không chỉ là copy mesh. Cần xác định PID KONGFU, item pet, job-level và packet pet trước; nếu V25 có thêm mốc/field, phải audit packet và varbinary trước khi sửa GS.

### 6.1 GS

GS hiện dùng các command đã xác minh:

- command 1: connection login;
- command 16: character list;
- command 5: character login;
- command 20: create character;
- command 30: delete character;
- command 56: character exists;
- command 211/218: channel switching.

Client V24 runtime đã xác minh với packet legacy `0x0011` dài 3.491 B. Job14 trước đây gây crash vì:

1. packet gửi job14 mà executable V24 chỉ có 13 slot;
2. clone KONGFU PID 751100–751103 không tồn tại trong YBi client;
3. client nhận job/UI một kiểu nhưng PID võ công một kiểu khác.

Quy tắc bắt buộc cho mọi batch:

- mọi job gửi client phải được executable/UI client nhận diện;
- mọi PID võ công/khí công gửi trong packet phải có trong YBi client tương ứng;
- UI, model, weapon, skill và job mapping phải cùng một hệ;
- DB có thể giữ giá trị mở rộng, nhưng packet phải map an toàn nếu client chưa hỗ trợ.

### 6.2 LS

LS local đã được sửa/kiểm chứng cho phương ngữ protocol client V24:

```text
0x8000 → 0x8001(mode=10) → 0x8051 → 0x8017 → 0x800C → 0x8064
```

LS chỉ cần rà lại khi:

- client V25 executable được thử trực tiếp;
- V25 phát sinh opcode/state khác V24;
- server list/channel endpoint thay đổi.

Không port LS theo suy đoán trước khi có capture V25. Hồ sơ protocol chi tiết nằm trong `tools/CLIENT_DEEP_MAP.md` và `GS/CLIENT_COMPATIBILITY_PROGRESS.md`.

## 7. Ma trận ưu tiên port

| Hạng mục | Bằng chứng | DB thiếu | Client V24 thiếu | GS cần sửa | Trạng thái |
|---|---|---:|---:|---:|---|
| Phoenix asset | file mesh/ani/texture/fx/icon đầy đủ ở V25 | — | Có | Có thể cần mapping | **Ưu tiên 1** |
| Phoenix KONGFU 790100–103 | PID + tên trong YBi V25 | Có | Có | Có thể cần mapping | **Ưu tiên 1** |
| Gumiho asset | patch 2081 có bộ vật lý | Có thể thiếu item/KONGFU | Có | Cần rà pet logic | **Ưu tiên 2** |
| Tam Vĩ KONGFU 700200–203 | DB đã có | Không | Chưa đủ asset | Cần kiểm tra mapping | **Ưu tiên 2** |
| 460 item V25-only | diff PID | Chưa phân loại | Có | Tùy loại item | **Ưu tiên 3** |
| Skill V25-only | scan lẫn nhiều loại | Chưa lọc | Có | Gần như chắc chắn | **Ưu tiên 4** |
| Job14 UI | V25 exe có icon14 reference | Có một phần | V24 exe thiếu | Cần executable/model/packet | **Ưu tiên 5** |
| UI raid/castlewar/autosell | hàng nghìn asset V25-only | Có thể cần bảng/event | Có | Có thể cần nhiều code | Tách batch |

## 8. Kế hoạch các commit tiếp theo

### Commit A — audit baseline (batch hiện tại)

- `tools/v25_uplift_audit.py`
- `GS/v25_uplift_audit.json`
- `GS/V25_UPLIFT_AUDIT_REPORT.md`

Chỉ read-only, không thay đổi DB/client runtime.

### Commit B — Phoenix data package

Chỉ thực hiện sau khi hoàn tất mapping item/PID:

- migration SQL có backup và transaction;
- 4 KONGFU Phoenix;
- item liên quan Phoenix nếu có đủ record V25;
- asset package riêng;
- YBi V24 record conversion 876→852;
- unit test round-trip và kiểm tra packet.

### Commit C — Gumiho/Tam Vĩ

- kiểm tra PID DB hiện hữu;
- bổ sung phần thiếu thật sự;
- copy asset cần thiết;
- test triệu hồi, animation, skill và logout/crash.

### Commit D — item event/thời trang/cưỡi

- nhóm theo PID và asset;
- không đưa item unused/event vào production nếu chưa có yêu cầu gameplay;
- test GM add item, inventory, equip, shop, packet.

### Commit E — job14

Chỉ làm khi đã xác định đủ:

- executable/UI;
- resource/model/weapon;
- skill/KONGFU;
- create/login/select packet;
- GS switch/job formulas;
- LS không bị ảnh hưởng.

## 9. Bug đã gặp và phương thức phòng tránh

### Bug 1 — client crash do job14

**Nguyên nhân:** V24 executable không có slot icon14 nhưng GS gửi job14.

**Fix đã có:** map hiển thị an toàn ở V24; giữ DB job14 để không mất dữ liệu. Muốn hiển thị job14 thật phải dùng executable có hỗ trợ, không sửa packet đơn lẻ.

### Bug 2 — client crash do PID KONGFU clone

**Nguyên nhân:** GS gửi PID `751100–751103`, nhưng YBi V24 không có các PID này.

**Fix đã có:** xóa clone, dùng PID client biết (`750100–750103`) và mapping job phù hợp.

### Bug 3 — đọc sai YBi V25 bằng stride V24

**Nguyên nhân:** V25 record 876 B, V24 record 852 B.

**Phòng tránh:** conversion field-level; không copy nguyên YBi.

### Bug 4 — nhập toàn bộ skill scan

**Nguyên nhân:** scan `[PID][name]` bắt cả NPC/system/event.

**Phòng tránh:** phải đối chiếu section, DB metadata, executable reference và runtime packet.

### Bug 5 — tạo bảng pet/mount theo tên đoán

**Nguyên nhân:** không có bảng PET/MOUNT riêng trong schema hiện tại.

**Phòng tránh:** trace field/logic đang dùng trong ITEM/KONGFU/GS trước khi thay đổi schema.

### Bug 6 — coi build thành công là runtime pass

**Nguyên nhân:** binary build được nhưng client có thể crash do packet/resource.

**Phòng tránh:** mỗi batch phải có Debug/Release build, log GS/LS, packet capture và test runtime riêng.

## 10. Batch Phoenix — đã chuẩn bị, chưa apply production

Ngày 2026-09-05 đã tạo:

- `GS/migrations/20260905_phoenix_kongfu.sql`: migration transactional có backup table, guard `IF NOT EXISTS`, và `ROLLBACK TRANSACTION` mặc định.
- `GS/migrations/20260905_phoenix_assets.manifest.txt`: 89 asset Phoenix có path tương đối, kích thước và SHA-256 nguồn V25.
- `tools/generate_phoenix_migration.py`: generator tái tạo migration.

Kiểm tra:

- Generator chạy thành công.
- SQL chứa đủ PID `790100-790103`.
- Probe schema SQL trong transaction staging tạo được record mẫu và trả `COUNT=1`; transaction đã rollback hoàn toàn.
- Migration mặc định rollback, chưa thay đổi DB production.
- GS Debug build: 0 error, 133 warning legacy.
- GS Release build: 0 error, 133 warning legacy.

**Chưa apply vì:** YBi đã xác nhận PID/tên nhưng chưa có field map đầy đủ từ record YBi V25 sang toàn bộ metadata `TBL_XWWL_KONGFU`; đặc biệt `FLD_JOB` của Phoenix chưa được xác nhận. Migration generator hiện để `FLD_JOB=0` và ghi rõ REVIEW REQUIRED, không được coi là dữ liệu production hoàn chỉnh.

**Cổng nghiệm thu trước khi apply:** xác định mapping Phoenix job/pet bằng resource/client hoặc capture; xác nhận 4 record DB với owner; chạy SQL trên backup/staging; reload `SetKONGFU`; copy asset theo manifest; test triệu hồi/animation/skill; kiểm tra packet client không chứa PID ngoài YBi V24.


- [x] Inventory Client V24/V25.
- [x] Hash executable V24/V25.
- [x] Xác nhận V25 có `jobinfo_icon14` reference.
- [x] Xác nhận YBi dùng cùng key nhưng stride item khác.
- [x] Đếm DB/schema PublicDB, rxjhgame, rxjhaccount, bbg.
- [x] Xác nhận Phoenix asset đầy đủ ở V25.
- [x] Xác nhận Phoenix KONGFU 790100–103 thiếu trong DB.
- [x] Xác nhận DB không có bảng PET/MOUNT riêng.
- [x] Ghi rõ LS chỉ rà tiếp khi có capture V25.
- [ ] Chưa ghi DB nội dung mới.
- [ ] Chưa copy asset vào Client V24.
- [ ] Chưa thay YBi V24.
- [ ] Chưa port job14.
- [ ] Chưa gọi runtime upgrade thành công.

## 10.3 Endpoint Hiệp Khách Free đã xác định

Phiên test ngày 2026-09-05 đã xác định bằng monitor read-only:

- launcher web/API: `104.21.81.10:80` và `104.21.81.10:443`;
- Client V25 GameServer sockets: `14.180.187.230:29904` và `14.180.187.230:29901`;
- PID quan sát: `YGOnline.exe`/launcher process group `294508` trong snapshot Windows.

Artifact: `GS/hkfree_runtime_endpoint_20260905.json`.

Monitor chỉ lấy process/endpoint, **không bắt payload packet**. Vì vậy chưa thể dùng snapshot này để viết GS handler. Cần một capture được phép bằng Wireshark/pktmon hoặc transparent proxy cho hai port `29904/29901`, có cả Client→Server và Server→Client.


Baseline V25 và parser LS đã được commit ở `e1679d1c`.

- `GS/v25_runtime_baseline.json`: hash executable/CFG V25 và snapshot config runtime.
- `tools/test_ls_v25_select.py`: regression vectors cho request `0x800C` V25 (`u32 zone`, `u32 channel`, trailing `E8`).
- `LS/loginServer/Player.cs`: handler `0x800C` hiện đọc u32 và validate bounds thay vì đọc byte thấp; response `0x8064` giữ nguyên.
- LS Release build pass; LS Debug build bị khóa bởi process `loginServer` đang chạy nên chưa copy được output Debug mới.
- Unit tests launcher: 5/5 pass; regression `0x800C`: pass.

Chưa có runtime evidence Client V25 → LS/GS local. Cần restart LS/GS bằng binary mới, chạy Client V25 với endpoint local và lưu capture 8000/8001/8051/8017/800C/8064 trước khi chỉnh GS/DB gameplay.

Sau đó đã build lại cả Debug và Release:

- LS Debug/Release: 0 error, 3 warning legacy.
- GS Debug/Release: 0 error, 133 warning legacy.
- `tools/test_launcher_compat.py`: 5/5 PASS.
- `tools/test_ls_v25_select.py`: PASS.

## 10.1 Phoenix staging package

Đã tạo staging package tại `GS/staging/phoenix_datas/` gồm 89 asset Phoenix được copy nguyên trạng từ Client V25 và kiểm tra SHA-256 trong `MANIFEST.json`.

- Chỉ dùng để staging; **chưa copy vào Client V24**.
- Không thay đổi DB, YBi, GS binary hoặc LS.
- Dùng package này làm nguồn triển khai sau khi chốt resource pet/YBi conversion.

**Kết luận:** batch này hoàn thành phần kiểm kê và nền tảng kỹ thuật. Bước triển khai đầu tiên nên là Phoenix theo một migration/package riêng, vì đây là nội dung mới có bằng chứng đầy đủ nhất và ít phụ thuộc hơn job14. Mọi thay đổi DB/client tiếp theo phải tạo commit riêng, kèm rollback và bằng chứng runtime.
