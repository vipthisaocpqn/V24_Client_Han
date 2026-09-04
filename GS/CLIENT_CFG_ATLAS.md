# CLIENT CFG ATLAS — Bản đồ toàn bộ 59 file .cfg của client Yulgang V24

Ngày: 2026-09-04 (round-13). Mục tiêu: nắm được cấu trúc mọi file dữ liệu client để **thêm/sửa item, skill, NPC, map... và edit được**.

Client: `D:\V24 cu\YulgangOnline\Client\` (YGOnline.exe 12MB).

---

## 1. Ba nhóm mã hóa đã xác định

### NHÓM A — YBi-family (giải mã TRỌN VẸN, đọc+ghi được)
Thuật toán: **YbiDecrypt** — bit-scatter theo bảng `key[64]` hard-code (nguồn gốc: `GS/RxjhTool/YbiForm.cs:1101`). 4 byte đầu header giữ nguyên, decrypt từng uint32 LE.

| File | Size | Nội dung | Cấu trúc sau giải mã |
|---|---|---|---|
| **YBi.cfg** | 45MB | **Bảng dữ liệu trung tâm**: item, võ công, khí công, danh hiệu, tên map, NPC event | 8B header → 20.000 slot item × **852B** (PID@0, tên cp1258@8 (64B), ZX@73, RESIDE1@74, level i16@76, mô tả@156) → KEY 64B → võ công 6736 slot (PID@rec+0, tên sau 4B — theo **đúng hệ PID server KONGFU**) → khí công 1388 slot (PID <500, khớp **TBL_XWWL_SKILL**) → danh hiệu 72×128 → 屏蔽 → **tên map/client-locale** `[4B ID][tên cp1258]` (770 mục: 'Huyền Bột Phái', 'Tam Tà Quan'...) |
| **YBdrop.cfg** | 2.2MB | Model 3D/hiệu ứng rơi theo item | `[4B record][tên model .mdl 'ACS012.mdl'...]` |
| **SetItem.cfg** | 794KB | **207 set trang bị** + tên set | 234 text run: `Bá Vương nội giáp (Nam)...` |

**ĐÃ VERIFY 100%**: `encode(decode(file)) == file` nguyên vẹn trên cả 45MB YBi.cfg (byte-byte). Tool dùng chung: **`GS/ybi_tool.py`**:
```
python ybi_tool.py decode <file.cfg> <out.bin>   # đọc
python ybi_tool.py encode <in.bin>  <out.cfg>    # ghi lại sau khi sửa
```
Encode tên tiếng Việt theo chuẩn client (cp1258): vowel precomposed `ê=0xEA ơ=0xF5 ư=0xFD đ=0xF0 â=0xE2 ă=0xE3 ô=0xF4` + dấu rời `huyền=0xCC hook=0xD2 ngã=0xDE sắc=0xEC nặng=0xF2` (đối chứng byte thật `Khuyên Tử Diệm = 4b 68 75 79 ea 6e`).

### NHÓM B — Plaintext (đọc/sửa trực tiếp bằng notepad)

| File | Size | Nội dung |
|---|---|---|
| **ybmsg.cfg** | 4MB | 6.154 thông điệp hệ thống tiếng Việt cp1258 ('Đang kết nối', 'Xin chờ giây lát'...) |
| **YBq.cfg / YBq_type2.cfg** | 2.3MB | Header `vietnam 20200114` + text **obfuscate nhẹ** (byte 0x04 chen làm nhiễu — bỏ 0x04 là đọc được phần ASCII; chữ có dấu ở bảng glyph riêng, chưa cần thiết thì để sau) |
| **ybopt2*.cfg** (12 file) | nhỏ | **XML plaintext** — cấu hình client (option theo user: ybopt2_vipthisaocp.cfg...) |
| **A.dd32** | 10MB | JSON metadata (command line + crash comment — không phải dữ liệu game) |

### NHÓM C — RESOURCE-ENC (chưa giải được — cần reverse exe)
Header magic `7D 85 84 F2` (+ `E5 1D A5 6B` hoặc `28 D1 A9 6B` — 2 version). Đã thử và **loại**: YbiDecrypt (cả keyA/keyB), SBox `byte_1A24628` (2 chiều), XOR magic/delta-8, SUB-i. Chưa có magic trong exe (sinh runtime). Muốn giải phải RE routine đọc file trong YGOnline.exe (tham chiếu: string `CHECK %I64d npcid in resource_mob.cfg` @ offset 11282692 → resource_mob là **bảng NPC theo npcid int64**).

| File | Size | Nội dung (suy đoán từ tên + string exe) |
|---|---|---|
| resource_mob.cfg | 98KB | **Bảng NPC/monster client theo npcid** — file quan trọng nhất nhóm C (tên quai hiển thị in-game) |
| resource*.cfg (7 file) | 0.8–1.1MB | Bảng tài nguyên đồ họa hiển thị (icon/effect theo item); resource3 vs resource4 chỉ khác 1 byte (2 bản song song) |
| resource_weapon / murim_resource_user_weapon | | vũ khí hiển thị |
| resource_pet / resource_soulpet | | pet/linh thú |
| ybnpcinfo.cfg | 19KB | thông tin NPC hiển thị |
| mugong / yospeech / mark / emoticon / CoolTime / Auction / Riding_Attack / transformation / ASCategory / ExpansionOption / GuideLinkList / Text / AbuseName / return_instruction / ybnpcmail | nhỏ | phụ kiện UI/bảng bảng |

### Nhóm D — bảng nhị phân tự mô tả (int count + records, chưa cần sửa)
GradeText.cfg (273 item UI grade), SpeechInfo.cfg (395), Intermsg.cfg (2×81), ybplayer.cfg, YBc/YBpos3/YBopt.cfg (nhỏ), Fotune.cfg (mã hóa riêng 129KB).

---

## 2. Để THÊM ITEM MỚI vào client cần đụng file nào?

1. **YBi.cfg** (bắt buộc): append record 852B vào cuối section item (trước slot PID=0) — POC đã chạy thành công round trước (5 item inject + roundtrip OK). Cần: PID + tên (encode cp1258 chuẩn client) + level + RESIDE.
2. **YBdrop.cfg**: model rơi/hiệu ứng (nếu muốn model riêng).
3. **resource*.cfg (NHÓM C)**: icon/hiển thị chi tiết — hiện CHƯA giải được; item mới có thể mượn icon item cũ (resource tham chiếu theo PID — nếu client không tìm thấy sẽ dùng default/blank).
4. DB server: `TBL_XWWL_ITEM` (đã NVARCHAR tiếng Việt) — server gọi được, client hiển thị theo YBi.

→ **Kết luận thực tế: có thể thêm item mới ngay hôm nay** bằng YBi.cfg + DB server (đã có pipeline đầy đủ: decode → inject → encode → verify → replace file + restart). Icon có thể tái dùng. Nhóm C chỉ cần khi muốn icon/model hoàn toàn mới hoặc sửa tên quái trong game.

## 3. Việc còn treo (đề xuất thứ tự ưu tiên)

1. **Reverse RESOURCE-ENC** (đặc biệt resource_mob.cfg = tên NPC in-game): cần debug/RE YGOnline.exe routine đọc file (~1 phiên riêng). Lợi ích: đổi tên quái hiển thị in-game + icon mới.
2. YBq.cfg decode bảng glyph (text dài 2.3MB kiểu log/nội dung) — ưu tiên thấp.
