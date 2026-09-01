# CODEBASE MAP — Bản đồ tra cứu mã nguồn server V24 China
Mục đích: **tìm đúng chỗ cần sửa trong vài phút thay vì đọc file hàng nghìn dòng.**
Đối tượng: người mới (hoặc AI) tiếp nhận project.
Cập nhật: 2026-08-30

---

## 0. ĐỌC TRƯỚC KHI LÀM BẤT CỨ GÌ

Bộ 3 tài liệu của project — luôn dùng cả 3:

| File | Vai trò | Khi nào đọc |
|---|---|---|
| `CODEBASE_MAP.md` (file này) | Bản đồ: hệ thống nào ở file/hàm/mảng/bảng nào | Khi cần TÌM chỗ sửa |
| `GM_TOOL_LEDGER.md` | Trạng thái hiện tại + QUY TẮC + **CẤM ĐỔI** + việc tiếp theo | Trước khi SỬA |
| `GM_TOOL_REPORT.md` | Nhật ký từng batch: sửa gì, GIỮ gì và TẠI SAO | Khi cần hiểu quyết định cũ |

**Nguyên tắc số 1: KHÔNG đọc file tuần tự.** `Players.cs` = 2.675 KB / 81.950 dòng.
Luôn đi: **triệu chứng → từ khóa nghiệp vụ → grep → đọc 50 dòng quanh kết quả**.

---

## 1. BẢN ĐỒ FILE (theo kích thước = mức độ quan trọng)

| File | KB | Nội dung |
|---|---|---|
| `Players.cs` | 2.675 | **Lõi nhân vật**: item, kho, chỉ số, kỹ năng, tổ đội, kết hôn, shop, CDK, sự kiện |
| `PlayersBes.cs` | 643 | Lớp cơ sở nhân vật: khai báo mảng kho, tính chỉ số, hiệu ứng trang bị |
| `World.cs` | 506 | **Trạng thái toàn server**: danh sách online, nạp dữ liệu từ DB (`Set*`), map, NPC |
| `TMTool\HPHCreateItem.cs` | 207 | Tool Add Item GM (đã nâng cấp nhiều) |
| `RWSXB.cs` | 173 | Quản lý nhân vật (GM) |
| `Form1.cs` | 143 | UI chính + `WriteLine` (router log) + menu công cụ GM |
| `GMGJ.cs` | 132 | Công cụ GM phiên bản mới |
| `LoaiVatPham.cs` | 126 | **Cấu trúc 1 vật phẩm** (đọc/ghi byte: MAGIC0-4, tỉnh ngộ, khóa...) |
| `NpcClass.cs` | 119 | NPC/quái |
| `SendItem.cs` | 96 | Tool gửi vật phẩm |
| `RxjhClass.cs` | 72 | Hàm dùng chung (IP, chuỗi, tiện ích) |
| `RxjhServer.Network\NetState.cs` | — | **Kết nối client**: nhận/gửi packet, logout, offline |
| `RxjhServer.DbClss\DBA.cs` | — | Truy cập DB (`ExeSqlCommand`, `GetDBToDataTable`) |
| `logo.cs` | — | 26 kênh ghi log ra file |

---

## 2. NEO TRA CỨU (business anchors) — grep các từ này trước tiên

| Muốn tìm... | Grep từ khóa | Nơi tập trung |
|---|---|---|
| Nhận/mất item (mọi kho) | `增加物品带属性` · `RemoveItem` · `AddItemWithAttributes` | Players.cs, HPHCreateItem.cs |
| Vị trí ô trống đúng túi | `GetInventoryEmptySlotPosition` | PlayersBes.cs (đừng dùng DUOC_KIEN_HANG_RONG_VI_TRI cũ) |
| Lưu nhân vật | `LuuDuLieuNhanVat` | Players.cs (103 refs) |
| 14 mảng kho | `TuiOTrangBi` · `TrangBiDaMacTrongO` · `TrangBiONgoc` · `TuiBaLo` · `TuiBaLoHangTapHoa` · `TuiNgocTinhThan` · `TuiPet` | PlayersBes.cs (khai báo) |
| Thông báo tới client | `系统提示` · `ThongBaoHeThong` | Players.cs, GMGJ.cs |
| Nạp config/DB khi khởi động | `public void Set` | World.cs 4879–7547 (Set公告, Set兑换码, SetItme...) |
| Gửi packet | `Client.Send(` · `SendPak(` · `发送(` | NetState.cs, 发包类.cs |
| Truy vấn SQL | `ExeSqlCommand(` · `GetDBToDataTable(` | DBA.cs (269/187 refs toàn project) |
| Log GM tool | `logo.GMToolLog(` | HPHCreateItem.cs (18 điểm) |
| Timers sự kiện | `new System.Timers.Timer(` | Wedding.cs, *系统.cs (mỗi hệ thống 1 chuỗi timer) |

---

## 3. LOGGING — Cách khiến lỗi "tự tố giác"

### 3.1 `Form1.WriteLine(type, msg)` (Form1.cs ~2689) — router chính của GS

Cần `World.AlWorldlog == true`; kênh 1–8 chỉ ghi khi `World.jllog == 1`.

| type | File log (thư mục `logs/`) | Dùng khi nào |
|---|---|---|
| 1 | `错误日志_*.log` | Lỗi chung (kênh chuẩn khi không chắc) |
| 2 | `CQLog_*.log` | Truyền kỳ/čet point |
| 3 | `登陆日志_*.log` | Đăng nhập |
| 4 | `DropItme_*.log` | Rơi đồ |
| 5 | `ItmeLog_*.log` | Thêm/xóa item |
| 6 | `BugLog_*.txt` | **Kênh catch-rỗng đã điền (136 chỗ) — xem lỗi runtime ở đây** |
| 7 | `封包_*.txt` | Packet |
| 8 | `存档_*.txt` | Lưu nhân vật |
| 9–88 | (zhtf/zhjs/jshd/ljcz/bbcj/delete/sjhd/cfz/pz) | Log sự kiện chuyên dụng |
| 99 | `错误日志` (không cần jllog) | Lỗi nền |
| 100/101 | 错误日志/外挂检测 + hiện UI | Cần thấy ngay trên form |

Cả **LS** cũng có `loginServer.Form1.WriteLine` riêng (kênh 1/5/6/99 → FileTxtLog/1/2/3).

### 3.2 Catch rỗng — trạng thái (phiên 31/8)

- **Đã điền `Form1.WriteLine(6, "[File.Method] " + exLog.Message)` vào 136/138 catch rỗng**:
  Players.cs (67, phiên trước), 讨伐战队伍类 (20), Wedding (15), 势力战系统 (6), PlayersBes (9),
  Form1 (8), RWSXB (15), World GS (2), + 21 file nhỏ GS (41), + 13 file LS (48).
- **Giữ nguyên 2 catch rỗng CÓ CHỦ ĐÍCH** trong `灵兽类.cs` (@1332 得到兽灵丹属性, @1422 GetFLD_KONGFUCodes):
  catch bảo vệ từng phần tử trong vòng lặp — log sẽ spam khi pet lỗi hàng loạt.
- Mẫu điền: **inline 1 dòng** (batch sau) hoặc 3 dòng (Players.cs batch trước) — cả hai đều chuẩn.

### 3.3 Kỹ thuật tạm thời

Khi bí: chèn `Form1.WriteLine(6, "DEBUG: bien X = " + X)` vào nhánh nghi ngờ → chạy → đọc
`logs\BugLog_*.txt` → xóa. **Sau khi có git, dùng `git diff` để soi debug-in rồi gỡ sạch.**

---

## 4. BA MẪU LỖI LẶP LẠI NHẤT (nhận ra mẫu = fix trong vài phút)

**Mẫu A — thao tác nhầm mảng kho.** 14 mảng kho; lấy slot của mảng này áp vào mảng kia
→ đồ "biến mất"/đè đồ. Dấu hiệu: mất đồ trong kho pet/扩展. Grep `GetInventoryEmptySlotPosition`
+ tên kho trong stack; đối chiếu LoaiKho 0–14 trong HPHCreateItem.

**Mẫu B — điều kiện WHERE lấy từ ô nhập thay vì dòng đang chọn.** Đã fix ở 游戏公告
(DELETE WHERE TXT='<ô nhập>' → WHERE ID=). Còn gặp ở form khác: grep `DELETE FROM` /
`UPDATE ` + `.Text` cùng dòng. Quy tắc: mọi DELETE/UPDATE phải theo khóa chính của dòng
đang chọn, không theo nội dung nhập tay.

**Mẫu C — chuỗi TQ vừa hiển thị vừa so sánh logic.** `TinhGiaTriThuocTinh` (RWSXB) so sánh
`txt.Length` + `txt[2]` — sửa text UI là vỡ tính năng. Danh sách chuỗi CẤM dịch xem
LEDGER mục CẤM ĐỔI (攻击增加... , 动态称号, 19 loại vật phẩm...).

---

## 5. QUY TRÌNH DEBUG 4 BƯỚC (áp dụng cứng)

```
1. TÁI HIỆN    — ghi chính xác: ai, làm gì, kho nào, ô số mấy
2. KHOANH VÙNG — grep từ khóa nghiệp vụ (mục 2), không grep biến chung chung
3. ĐỌC HẸP     — đọc hàm đó + hàm GỌI nó (grep tên hàm tìm caller)
4. SỬA+VERIFY  — build Debug 0 lỗi (xem chú ý exit-code bên dưới) → commit → append REPORT
```

Lệnh build chuẩn (pipeline Select-String 'Build succeeded' bị warning lấn át → exit code sai,
LUÔN kiểm theo 2 lệnh dưới):
```
dotnet build GS\RxjhServer.csproj -c Debug --nologo 2>&1 | Select-String ': error'
dotnet build GS\RxjhServer.csproj -c Debug --nologo 2>&1 | Select-Object -Last 4
```

Với lỗi dữ liệu: xem DB trước (`DB\*.BAK` = backup SQL Server, restore rồi tra schema —
schema cho biết ý nghĩa cột nhanh hơn đọc 500 dòng code).

---

## 5B. CLIENT MOD + LAUNCHER (phân tích 31/8 — thư mục `D:\V24 cu\YulgangOnline`)

Client mod Việt hóa của server lậu — **cùng dòng protocol với src V24 (chứng minh bằng pcap)**.

### Cấu trúc thư mục client
| Path | Vai trò |
|---|---|
| `Launcher.exe` (227KB) | Launcher native x64 custom/lab; có WebView2, WinInet, WS2_32 và test credential hardcode; không phải bằng chứng chuẩn cho chuỗi gốc |
| `YulgangLogin.exe` (3MB) | Launcher web gốc → HTTP 8080 LoginService; extract resource #500 thành `datas\fx\s.cfg` |
| `Client\YGOnline.exe` (12MB) | **Client game/network thật** — nhận `IP PORT 0 1000 USER CREDENTIAL` |
| `Client\font.dll` + `ddraw.dll` + `FontMod.yaml` | `font.dll`: CRC + format số; `ddraw.dll`: DirectDraw/FontMod proxy. Cả hai không chứa network path |
| `.Launcher.dat` (9.7KB, ẩn) | **Injector .NET** (`YGOnline.Program`) — decompile được (dotnet-ildasm) |
| `Session.cfg` | Serverlist China gốc (client **KHÔNG đọc** — chỉ để tham khảo) |
| `launcher.ini` | `game_exe`, `auto_start_after_patch`, `last_user` |
| `Msg.txt`, `ServerInfo.txt` | Text TQ của launcher (GBK) |

### Chuỗi khởi động client (đã decode, hiệu chỉnh 1/9)
```
YulgangLogin.exe → HTTP POST 42.96.13.210:8080 /LoginService.asmx/Login
    body: user=X&password=Y&token=<MAC> → XML TokenPassword (12 ký tự Base62)
    + extract RT_RCDATA #500 → ROOT\datas\fx\s.cfg (CRC32 645D8DE0)
→ .Launcher.dat launch: YGOnline.exe "<IP> <LS_PORT> 0 1000 <user> <TokenPassword>"
    + env LRCodePage=1258, LRLCID=1066
    + sau 3 giây thử inject font.dll/imm32.dll (không phải điều kiện network)
    + SetParent(game → launcher)
→ YGOnline tự: 0x8000 → 0x8001(mode=10) → 0x8051 → LS push 0x8017
    → người dùng chọn → 0x800C
    → LS trả IP:port GS (0x8064) → nối GS (AA55) → vào game
```

### Protocol LS native của client (capture gốc 103 B C→S / 226 B S→C)
| Opcode (wire 2B LE) | Ý nghĩa | Frame gửi | Reply |
|---|---|---|---|
| `00 80` (0x8000) | Login | `[op][payloadLen2][ulen2][user][plen2][credential][u16=4][machine u32][tlen2]['0'][12×00]` | `0x8001`: status 0, service 1000, user, credential, session 20 B, cuối `0A 00` |
| `51 80` (0x8051) | Device digest | `[51 80][22 00][20 00][digest32]` | Không reply riêng; LS push từng `0x8017` |
| `17 80` (0x8017) | Server list | server push | Capture: 2 packet, mỗi packet 62 B |
| `0c 80` (0x800C) | Chọn server | `[0c 80][09 00][sidx u32][chidx u32][e8]` | `64 80 [len2][ip_len2][ip][port u16][tail]` |

`0x800A`, `0x8016`, `0x8052` là nhánh compatibility với LS cũ, **không xuất hiện trong capture native**.
Length field không đồng nhất theo opcode; proxy native mới chỉ forward nguyên byte và không dựa vào length để sửa stream.

### Công cụ đã có
| Tool | Dùng |
|---|---|
| `tools/ygame_launcher.py` | Launcher: mode `native` forward nguyên byte (mặc định) + mode `legacy` bridge LS cũ |
| `tools/CLIENT_DEEP_MAP.md` | Bản đồ RE 510 dòng: hash, VA/RVA/RAW/hex, launcher/DLL, LS/GS state machine, breakpoint plan |
| `tools/CLIENT_OFFSETS.csv` | 157 điểm offset được sinh trực tiếp từ binary và khóa SHA-256 |
| `tools/proxy_logger.py` | TCP proxy log 2 chiều (độc lập) |
| `tools/analyze_pcap.py` | Phân tích pcapng/pcap — framing AA55, streams, dump |
| `tools/capture_kr.bat` | pktmon capture (sửa filter tùy nhu cầu) |
| `tools/test_ls_sim.py` + `tools/test_e2e.py` | LS giả + test e2e 4/4 flow |
| `streams_kr/*.bin`, `kr_capture*.pcapng` | Reference protocol thật từ server lậu |

### Việc đang dở (trạng thái hiệu chỉnh 1/9)
Thoát sau ~5 giây đã xác định là CRC failure worker của `font.dll` (`Sleep(5000) → ExitProcess(0)`),
không phải `imm32.dll` hay Kaspersky. CRC gate hiện đã được xử lý và `s.cfg` được stage đúng hash.
LS đã sửa reply `0x8001` với session 20 byte + `mode=10`, xử lý `0x8051` và `0x8064` mới; Debug/Release build 0 error.
Một lỗi source quyết định được bắt bằng trace thật: handler từng viết `case 33105` dù chú
thích `0x8051`; `33105` là `0x8151`, còn `0x8051` là `32849`, nên packet thật rơi xuống
`Dispose()`. Đã đổi sang literal `case 0x8051`, đồng thời sửa length/count của packet `0x8017`.
Runtime 1/9 xác nhận thêm: LS từng chết trước listener do resource yêu cầu
`System.Resources.Extensions 4.0.0.0` nhưng output chứa `8.0.0.0`; `LS/App.config` nay redirect
`0.0.0.0-8.0.0.0 -> 8.0.0.0`, `Program.cs` ghi `startup_crash.log`. Sau sửa, LS nghe
`1303/1445`, GS nghe `1991` và kết nối xác thực LS `1445` ở trạng thái Established.
`tools/live_ls_probe.py` đã chạy vào LS/SQL thật và PASS toàn chuỗi
`8000→8001(mode=10)→8051→8017→800C→8064(127.0.0.1:1991)`.
Việc còn lại là runtime E2E phía client: xác nhận nhận `0x8017`, chọn server, nhận `0x8064`,
nối GS local và gửi AA55 command 1.

---

## 6. GIT (điểm khác biệt sau phiên 31/8)

- Repo **riêng** tại `V24_China/` (origin chưa cấu hình — commit local).
- Repo ngoài `D:/V24 cu` có một bản copy RxjhServer KHÁC (hash khác) — **đừng nhầm**.
- Commit mốc: `f417324` baseline → 4 commit log catch → (tiếp theo là commit tài liệu).
- Sau mỗi batch: `git add -A; git commit -m '<mô tả>'` — git history thay thế dần vai trò file .bak.

