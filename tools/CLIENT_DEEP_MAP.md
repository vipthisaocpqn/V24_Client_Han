# Bản đồ chuyên sâu client YGOnline V24

Ngày chốt phân tích: 2026-09-01  
Mục tiêu: dùng launcher tối giản để `YGOnline.exe` tự đăng nhập LoginServer và chuyển sang GameServer, không phụ thuộc launcher web gốc và không đoán dựa trên tên DLL.

## 1. Quy ước mức độ bằng chứng

- **XÁC NHẬN TĨNH**: đọc trực tiếp PE, import/export, xref, disassembly hoặc IL của đúng hash binary.
- **XÁC NHẬN WIRE**: có byte thật trong capture `kr_capture.pcapng` hoặc stream đã tách.
- **XÁC NHẬN SOURCE**: đối chiếu trực tiếp `LS/loginServer/Player.cs` hoặc source GS.
- **XÁC NHẬN TEST**: có unit/integration test chạy thành công.
- **SUY LUẬN CÓ CƠ SỞ**: chuỗi gọi đã đủ mạnh nhưng chưa dừng debugger tại runtime.
- **CHƯA CHỐT**: cần breakpoint/capture mới; không được dùng làm lý do sửa protocol.

`logchat2.txt` chỉ là biên bản lịch sử. Trong đó có giả thuyết cũ “`0x8051` phải nhận `0x8052`”. Capture đầy đủ sau đó bác bỏ giả thuyết này: server gốc không gửi `0x8052`; nó push thẳng hai packet `0x8017`.

## 2. Kết luận kỹ thuật quan trọng nhất

1. **Network nằm trong `YGOnline.exe`, không nằm trong DLL inject.** Client import trực tiếp `WS2_32!socket/connect/send/recv/WSAAsyncSelect` và có lớp `CUT_WSClient` riêng.
2. **`font.dll` được Windows PE loader nạp trước `WinMain`.** `YGOnline.exe` import ordinal 1 của DLL này; việc inject lại sau 3 giây không kích hoạt login.
3. **Bốn inline hook của `font.dll` chỉ đổi cách hiển thị số có dấu phẩy hàng nghìn.** Không hook socket, `connect`, `send`, `recv`, WinInet hoặc parser command line.
4. **`ddraw.dll` là FontMod/DirectDraw proxy.** Nó thay font qua GDI; không có import network.
5. **Không có custom `imm32.dll` trong bộ client.** `.Launcher.dat` vẫn thử inject đường dẫn này nhưng không kiểm tra file tồn tại và không xác nhận `LoadLibraryA` thành công. Thiếu file này không giải thích việc server gốc chạy bình thường.
6. **`s.cfg` là integrity ticket tạm, không phải module network.** Nó là PE32 chỉ hiện MessageBox nếu chạy trực tiếp; `font.dll` chỉ lấy CRC của nó.
7. **Lý do server gốc vào bình thường còn LS local cũ đứng/thoát là khác phương ngữ login:**
   - server gốc trả `0x8001` layout mới, session đúng 20 byte và field cuối `mode=10`;
   - client nhận `mode=10` rồi gửi `0x8051`;
   - server gốc push `0x8017`, không gửi `0x8052`;
   - LS local cũ trả packet 26 byte có marker `0x33`, thiếu session/mode và trước đây disconnect khi gặp `0x8051`.
8. **Launcher đúng không cần login trước bằng socket Python.** Chỉ cần stage `s.cfg`, đặt cwd/env, rồi chạy:

   ```text
   YGOnline.exe <LS_IP> <LS_PORT> 0 1000 <USER> <PASSWORD_OR_TOKEN>
   ```

## 3. Binary được khóa theo hash

| Module | Kiểu | ImageBase | SHA-256 | Vai trò đã xác nhận |
|---|---:|---:|---|---|
| `Client\YGOnline.exe` | PE32 x86 | `0x00400000` | `45fccb817281e6efb6e0231afcacdb895e3b80bc2e1d261a34a64b8ebd7c9e7f` | Client, parser args, LS/GS network |
| `Client\font.dll` | PE32 DLL x86 | preferred `0x10000000` | `0fc2e754517e14242f48fde68acacb85c6f3bb3969634672556cdb0af2deb617` | CRC gate + 4 hook định dạng số |
| `Client\font.dll.bak` | PE32 DLL x86 | preferred `0x10000000` | `1a94bacee0f642e09be30c71585bdd7360729905e9f44e347db5c3e21b4384f8` | Baseline trước khi NOP nhánh CRC thứ hai |
| `Client\ddraw.dll` | PE32 DLL x86 | preferred `0x10000000` | `273b34c267e82301b72e2e16d276f84558fc0464a33df804415b4fe45c616297` | DirectDraw/FontMod proxy |
| `YulgangLogin.exe` | PE32+ x64 | `0x140000000` | `aa4d484d8cadd3f2bdc606dfe9101082b468ae816953fe41be79f867a371937d` | Launcher web gốc, LoginService, extract `s.cfg` |
| `.Launcher.dat` | .NET Framework 4.6.2 x86 | `0x00400000` | `73df70b4ea2bdc8d2f7065ea9febd88df6299ebdc525ee0b91e9bab891f08f54` | Chạy client, đặt env, inject tùy chọn, embed window |
| `.Launcher.exe` | giống hệt `.Launcher.dat` | `0x00400000` | cùng hash | Bản sao byte-for-byte |
| resource `s.cfg` | PE32 x86 | `0x00400000` | `da083f1537f8ceb9f52a00abf1a7baf2acbc1f88d6b7ef83adb9f0c513294ad3` | Integrity ticket; warning MessageBox |
| root `Launcher.exe` | PE32+ x64 | `0x140000000` | `982a2796ea954d9792cb7f0ca0b84289deded4aea25d687b2f363445d77b396f` | Launcher lab/custom khác chuỗi gốc |

`YGOnline.exe` không bật `DYNAMIC_BASE`, nên VA trong bảng ổn định khi binary được nạp tại `0x00400000`. `font.dll` và `ddraw.dll` có thể bị relocate; khi debug nên đặt breakpoint bằng `module + RVA`, không giả định luôn ở `0x10000000`.

Toàn bộ 157 điểm có VA/RVA/RAW/hex nằm trong `CLIENT_OFFSETS.csv`. File này được sinh lại từ binary và dừng ngay nếu hash lệch.

## 4. Chuỗi khởi động thật

```text
YulgangLogin.exe (launcher web gốc)
  ├─ HTTP LoginService.asmx/Login
  │    └─ nhận TokenPassword 12 ký tự
  ├─ extract RT_RCDATA #500 -> ROOT\datas\fx\s.cfg
  └─ chạy .Launcher.dat: <host> <port> <user> <TokenPassword>
        └─ Process.Start Client\YGOnline.exe
             args: host port 0 1000 user credential
             cwd : ROOT\Client
             env : LRCodePage=1258, LRLCID=1066
             │
             ├─ Windows loader nạp import font.dll trước WinMain
             │    ├─ CRC Welcome.bmp
             │    ├─ CRC ROOT\datas\fx\s.cfg
             │    └─ cài 4 hook định dạng số
             │
             ├─ WinMain parse command line
             ├─ CUT_WSClient nối LoginServer
             ├─ 8000 -> 8001 -> 8051 -> 8017 -> người dùng chọn -> 800C -> 8064
             └─ event 0x439 chuyển endpoint sang main/UI thread -> bước nối GameServer

.Launcher.dat, sau khi client đã chạy 3000 ms
  ├─ thử inject font.dll
  ├─ thử inject imm32.dll
  ├─ WaitForInputIdle / FindWindow("YGOnline") / SetParent
  └─ WaitForExit
```

Đường inject nằm **sau** `Process.Start` và `Sleep(3000)`. Nó không thể là tác nhân cần thiết để parser command line hoặc socket LS bắt đầu hoạt động.

## 5. Command line contract

### Điểm mã

| Chức năng | VA | RVA | RAW | Hex đầu |
|---|---:|---:|---:|---|
| WinMain | `0x006E6160` | `0x002E6160` | `0x002E5560` | `55 8B EC 83 E4 F0...` |
| gọi `sscanf` | `0x006E68B1` | `0x002E68B1` | `0x002E5CB1` | `E8 3A 40 ED FF` |
| format 9 chuỗi `%s` | `0x00ED467C` | `0x00AD467C` | xem CSV | `%s %s ...` |
| gate field bắt buộc | `0x00962277` | `0x00562277` | `0x00561677` | kiểm 5 global token |

### Mapping token

| Token | Đích runtime | Ý nghĩa |
|---:|---:|---|
| 1 | `0x0312CFA8` | host/IP LS |
| 2 | `0x0312CF58` | port LS |
| 3 | `0x0312CF08` | chuỗi `0` |
| 4 | `0x0312CDB8` | chuỗi `1000` |
| 5 | `0x0312CC98` | username |
| 6 | `0x0312CE08` | password hoặc TokenPassword; client coi là chuỗi opaque |
| 7 | `0x00FBE510` | tùy chọn |
| 8 | `0x0312CD68` | tùy chọn |
| 9 | stack local | tùy chọn |

Gate tại `0x00962277` chỉ yêu cầu token 1, 2, 3, 5 và 6 khác rỗng. Hợp đồng đã xác nhận là:

```text
YGOnline.exe 127.0.0.1 1303 0 1000 001100 <password>
```

Thứ tự cũ `IP PORT USER PASS 0 1000` là sai với build hash này.

## 6. Network engine trong client

### Import socket

| API | IAT VA |
|---|---:|
| `connect` | `0x00DFD7EC` |
| `socket` | `0x00DFD7F0` |
| `gethostbyname` | `0x00DFD7F8` |
| `inet_addr` | `0x00DFD800` |
| `htons` | `0x00DFD804` |
| `closesocket` | `0x00DFD808` |
| `WSAAsyncSelect` | `0x00DFD84C` |
| `send` | `0x00DFD87C` |
| `recv` | `0x00DFD884` |
| `WSAStartup` | `0x00DFD88C` |

### Hàm lõi

| Chức năng | VA | RVA | RAW | Ghi chú |
|---|---:|---:|---:|---|
| ctor `CUT_WSClient` | `0x00B436C0` | `0x007436C0` | `0x00742AC0` | vtable `0x00F01D1C` |
| bật LS plain mode | `0x00B437EA` | `0x007437EA` | `0x00742BEA` | `this+0x1591 = 0` |
| connect wrapper | `0x00B44200` | `0x00744200` | xem CSV | gọi base socket connect |
| base connect | `0x00B3ECE0` | `0x0073ECE0` | `0x0073E0E0` | resolve host/port |
| gọi `socket` | `0x00B3EDA6` | `0x0073EDA6` | xem CSV | WS2_32 |
| gọi `connect` | `0x00B3EED3` | `0x0073EED3` | `0x0073E2D3` | `FF 15 EC D7 DF 00` |
| `WSAAsyncSelect` | `0x00B3EE63` | `0x0073EE63` | xem CSV | message `0x480`, mask `0x3F` |
| receive pump | `0x00B3F420` | `0x0073F420` | xem CSV | `FIONREAD`, chunk `0x2000` |
| send queue | `0x00B3F730` | `0x0073F730` | xem CSV | cuối cùng gọi `send` |
| frame sender | `0x00B44370` | `0x00744370` | `0x00743770` | plain hoặc AA55 theo `+0x1591` |
| receive callback | `0x00B43AA0` | `0x00743AA0` | `0x00742EA0` | đưa packet vào dispatcher |
| LS dispatcher | `0x00B44590` | `0x00744590` | `0x00743990` | switch opcode u16 |

Tại `0x00B443E0`, sender ghi field length của packet plain bằng `total_size - 4`. Tại `0x00B4442E`, nếu `this+0x1591 != 0`, nó vào nhánh framed; `0x00B4448F` ghi `AA 55`. LS ctor đặt flag bằng 0, nên LS dùng plaintext header `opcode + length`. Capture GS xác nhận nhánh game dùng `AA55 ... 55AA`.

## 7. LoginServer protocol thật của build này

Mọi integer bên dưới là little-endian.

### 7.1 State machine chuẩn từ capture gốc

```text
C -> LS  0x8000 login
LS -> C  0x8001 login reply mới, cuối packet mode=10
C -> LS  0x8051 device digest 32 byte
LS -> C  0x8017 server list #1
LS -> C  0x8017 server list #2
C -> LS  0x800C chọn server/kênh
LS -> C  0x8064 IP:port GameServer
```

Không có `0x800A`, `0x8016` hoặc `0x8052` trong capture gốc 103 byte C→S / 226 byte S→C.

### 7.2 `0x8000` login request

Builder: `0x00B46810`; send: `0x00B46B08`.

```text
offset  size  field
0x00    2     opcode = 00 80
0x02    2     payload_len = total - 4
0x04    2     username_len
0x06    U     username, GB18030/ASCII
...     2     credential_len
...     P     password hoặc TokenPassword
...     2     constant 4
...     4     machine_id
...     2     token3_len, thường 1
...     T     ASCII "0"
...     12    zero padding
```

Capture có tổng 52 byte và `payload_len=0x30`. Username/password trong file capture là test credential nên launcher mới luôn che các byte này khỏi log.

### 7.3 `0x8001` login reply mới

Handler: `0x00B44A90`; đọc mode tại `0x00B44E43`.

```text
01 80
20 00                   length marker quan sát; không bằng total-4
00 00                   status A = 0
00 00                   status B = 0
E8 03                   service/version = 1000
[u16 U][username U]
[u16 P][credential P]
14 00                   session_len = 20 decimal
"KRN60B" + yyyyMMddHHmmss
0A 00                   mode = 10, field bắt buộc
```

Với capture gốc, packet dài 61 byte vì username dài 11 và credential dài 12. Với account local `001100/963963`, packet đúng dài 50 byte; không được hardcode tổng 61 byte.

`mode=10` đưa state machine vào state 3 tại `0x00B44EBA`; dispatcher state tại `0x00B44930` gọi builder `0x8051` qua `0x00B44A46`. Thiếu `0A 00` khiến client không đi tiếp dù SQL đã xác thực.

### 7.4 `0x8051` device digest

Builder: `0x00B43D00`; fingerprint helper: `0x00969490`; send: `0x00B43F45`.

```text
51 80 22 00 20 00 [digest 32 byte]
```

Tổng 38 byte. Capture digest:

```text
8E D9 E4 B1 F2 D9 E4 B4 F7 DC E2 B3 F5 D0 E8 B6
F7 D8 E0 B3 F5 DA E4 BB F0 DF E7 B3 F3 D8 E1 B3
```

Helper có liên hệ SID/dữ liệu local, nhưng thuật toán fingerprint hoàn chỉnh chưa cần để tương thích: server gốc trong capture không gửi phản hồi riêng và source local hiện chỉ cần nhận packet sau login rồi push server list.

### 7.5 `0x8017` server list push

Handler: `0x00B45F30`.

Capture nhận hai packet, mỗi packet 62 byte:

```text
17 80 38 00 01 00 ...56 byte body...
```

Field `0x0038` là 56 byte body sau header 6 byte, nên tổng là `56 + 6 = 62`. Đây là một ví dụ rõ rằng length semantics của protocol LS không đồng nhất giữa opcode.

### 7.6 `0x800C` chọn server/kênh

Capture chính xác:

```text
0C 80 09 00
01 00 00 00             server index, 1-based
01 00 00 00             channel index, 1-based
E8                      trailing byte
```

Tổng 13 byte.

### 7.7 `0x8064` endpoint GameServer

Handler: `0x00B45D40`.

```text
64 80 [length u16]
[ip_len u16]
[ip ASCII]
[port u16]
[opaque tail, handler hiện tại không cần]
```

Capture gốc trả `42.96.13.210:5801`, tổng 41 byte. Parser tại `0x00B45DB8..0x00B45DE6` chỉ cần chuỗi IP và u16 port. Không nên buộc tail vào một cấu trúc “tên kênh” khi chưa có xref chứng minh.

Sau parse:

- `0x00B45DE9`: đích lưu IP là `CUT_WSClient + 0x450`;
- `0x00B45E60`: lưu port tại `CUT_WSClient + 0x4A0`;
- `0x00B45EB8`: lấy slot ring queue, stride `0x4018`;
- `0x00B45EC1`: ghi event code `0x439`;
- `0x0079FE68`: main thread đọc queue;
- `0x0079FEB8`: tra handler table `0x0314CD50` rồi gọi virtual function `+4`.

Đây là ranh giới đã xác nhận giữa parser LS và logic UI/main-thread chuẩn bị chuyển sang GS. Hàm handler cụ thể nhận event `0x439` chưa được đặt breakpoint runtime, nên chưa gán tên giả cho nó.

### 7.8 Nhánh compatibility, không phải flow gốc

Client có handler `0x8052`:

- compare opcode tại `0x00B44820`;
- đọc u16 payload tại `0x00B44895`;
- nếu bằng 1, gọi `0x00B47070` để gửi `16 80 00 00` (`0x8016`).

Nhánh này tồn tại trong mã nhưng **không xuất hiện trong capture server gốc**. Launcher chỉ dùng nó ở chế độ `legacy` để nối LS cũ; mode mặc định `native` không sinh packet này.

## 8. Tại sao server gốc hoạt động còn local cũ không hoạt động

| Giai đoạn | Server gốc | LS local cũ | Tác động lên client |
|---|---|---|---|
| login reply | layout mới, session 20 byte, `mode=10` | 26 byte, marker `33 00` | local không kích hoạt state 3 |
| sau login | client gửi `0x8051` | trước đây default → `Dispose()` | socket bị đóng im lặng |
| server list | LS tự push từng `0x8017` | chỉ trả khi client hỏi `0x8016` | khác state machine |
| endpoint | format mới `ip_len u16 + ip + port u16` | format cũ dài hơn/khác tail | parser mới chỉ chắc IP+port |

Patch source local hiện có:

- `World.新协议` mặc định bằng 1;
- source cũ từng ghi nhầm `case 33105` dù chú thích `0x8051`; thực tế
  `33105 = 0x8151`, còn `0x8051 = 32849`. Trace thật vì vậy thấy RX `0x8051`
  state 1 rồi rơi xuống `Dispose()`;
- đã đổi sang literal `case 0x8051` và push từng packet `0x8017`, tránh lỗi đổi
  opcode hex sang thập phân lần nữa;
- header mỗi `0x8017` dùng `length=arrayPush.Length`, `count=1`, đúng capture;
- reply `0x8001` dùng session `KRN60B + yyyyMMddHHmmss` đúng 20 byte;
- append bắt buộc `u16 mode=10`;
- `0x8064` mới bắt đầu bằng `u16 ip_len`, IP ASCII và port u16.

Live socket probe ngày 1/9, chạy với LS/GS/SQL thật:

```text
LOGIN      opcode=0x8001 bytes=50  mode=10
SERVERLIST opcode=0x8017 packets=1 bytes=359
SELECT     opcode=0x8064 bytes=31  endpoint=127.0.0.1:1991
LIVE_LS_PROBE=PASS
```

Kích thước khác capture server gốc vì cấu hình local có một phân khu chứa 20
kênh; framing/opcode/state và endpoint vẫn cùng phương ngữ.

Vì vậy câu “server gốc chạy được nên phải có DLL bí mật kích hoạt client” không phù hợp bằng chứng. Khác biệt quyết định nằm ở byte reply LS.

## 9. GameServer framing

Capture GS xác nhận format:

```text
AA 55
[length u16]             = total_frame - 6
[sequence u32]
[opcode u16]
[payload]
55 AA
```

Packet C→GS đầu tiên bắt đầu:

```text
AA 55 80 00 00 00 00 00 01 00 ... 55 AA
```

Tổng packet là 134 byte; `0x0080 + 6 = 134`. Opcode đầu là `0x0001` (connection login). Packet S→C đầu bắt đầu:

```text
AA 55 40 00 2C 01 00 00 02 00 ... 55 AA
```

Source GS xác nhận command đáng chú ý:

| Command | Ý nghĩa source GS |
|---:|---|
| 1 | connection login; GS hỏi lại LS để xác nhận account/session |
| 16 | character list |
| 5 | character login |
| 20 | create character |
| 30 | delete character |
| 56 | character exists |
| 211/218 | channel switching |

Do client trước đây chưa vượt hoàn chỉnh LS, GS không phải blocker đầu tiên. Sau khi runtime nhận `0x8064`, cần bắt tiếp socket mới đến port 1991 để xác nhận command 1 local.

## 10. `font.dll`: CRC và hook thật sự

### CRC gate

| Điểm | VA | RVA | RAW | Hex/ý nghĩa |
|---|---:|---:|---:|---|
| CRC routine | `0x100013E0` | `0x13E0` | `0x07E0` | đọc file theo chunk `0x400` |
| CRC Welcome call | `0x1000192E` | `0x192E` | `0x0D2E` | expected `F79A83B8` |
| CRC s.cfg call | `0x1000194A` | `0x194A` | `0x0D4A` | expected `645D8DE0` |
| first branch | `0x10001955` | `0x1955` | `0x0D55` | đã là `90` × 6 cả active và backup |
| second branch active | `0x10001960` | `0x1960` | `0x0D60` | `66 0F 1F 44 00 00` |
| second branch backup | cùng offset | cùng | cùng | `0F 85 C8 03 00 00` → failure |
| failure path | `0x10001D2E` | `0x1D2E` | `0x112E` | `CreateThread` |
| delay | `0x10001D43` | `0x1D43` | `0x1143` | `push 0x1388` = 5000 ms |
| exit | `0x10001D50` | `0x1D50` | `0x1150` | `ExitProcess(0)` |

Chuỗi “thoát đúng khoảng 5 giây, exit code 0” đã được giải thích hoàn toàn bởi path này. Với `font.dll` active hiện tại, cả hai JNE CRC đều không còn nhảy. Launcher vẫn stage `s.cfg` đúng hash để giữ hành vi gần launcher gốc và tránh phụ thuộc vào patch.

### Bốn detour

| Target trong YGOnline | Bytes bị ghi | Stub font.dll | Resume | Chức năng |
|---:|---:|---:|---:|---|
| `0x008A5A20` | 7 | `0x10002970` | `0x008A5A2E` | thay `%I64d` bằng chuỗi có dấu phẩy |
| `0x008A593E` | 9 | `0x100029A0` | `0x008A5949` | thay `%d` bằng chuỗi có dấu phẩy |
| `0x0094BB9A` | 5 | `0x100029D0` | `0x0094BBA6` | đổi argument renderer `%s%m` |
| `0x009874E3` | 8 | `0x100029F0` | `0x0098752A` | format `[edi+0x2C]` |

Helper chung `0x10002630` chuyển integer signed sang decimal, `0x10002777` chèn dấu phẩy mỗi 3 chữ số, output tại `0x1000FA20`. Không có đường gọi nào từ các stub này đến network IAT.

## 11. `ddraw.dll`, `.Launcher.dat`, `s.cfg`, `imm32.dll`

### `ddraw.dll`

- export `DirectDrawCreateEx`: VA preferred `0x10024DD2`, RVA `0x24DD2`, RAW `0x241D2`;
- `YGOnline.exe` gọi import này tại `0x006E639C`;
- gọi `CreateFontIndirectW` tại RVA `0x619E` và `0x61F3`;
- chứa `FontMod.yaml`, `SimSun`, `Microsoft YaHei`;
- imports chỉ KERNEL32/USER32/GDI32; không có WS2_32/WinInet.

### `.Launcher.dat`

IL được dump trực tiếp bằng `dotnet-ildasm`:

| Method/block | RVA | RAW | Bằng chứng |
|---|---:|---:|---|
| `Program.Main` | `0x2050` | `0x250` | code size `0x288` |
| `Sleep(3000)` block | `0x21D3` | `0x3D3` | IL `ldc.i4 3000; Thread.Sleep` |
| inject font | `0x2222` | `0x422` | `InjectDll(hProcess, fontPath)` |
| inject imm32 | `0x224D` | `0x44D` | gọi dù không check file trước |
| `Program.InjectDll` | `0x2300` | `0x500` | code size `0x90` |

Lỗi kỹ thuật của injector:

- `Encoding.ASCII.GetBytes(dllName)` không append `\0`;
- `CreateRemoteThread != 0` đã được coi là thành công;
- không `WaitForSingleObject`, không `GetExitCodeThread`, không kiểm return của `LoadLibraryA`;
- không giải phóng remote memory/handle;
- chỉ `font.dll` được `File.Exists` trước khi chạy client; `imm32.dll` không được check.

Các lỗi này giải thích log inject không đáng tin, không chứng minh client cần inject để đăng nhập.

### `s.cfg`

- nằm trong `YulgangLogin.exe`, RT_RCDATA type 10, id 500;
- raw resource trong launcher: `0x2ECA78`, size `0xE800` = 59.392 byte;
- launcher extract bằng `CreateFileW/WriteFile/FlushFileBuffers`, sau game gọi `DeleteFileW`;
- PE entry RVA `0x1100A`; body RVA `0x11760`;
- product logic duy nhất đã thấy là `MessageBoxW` tại RVA `0x117A2` với title `HKGH.VN`;
- không import socket/WinInet và không được `font.dll` LoadLibrary/CreateProcess.

### `imm32.dll`

- recursive inventory trong `D:\V24 cu` không có custom file này;
- `YGOnline.exe` vẫn import system IMM32 bình thường cho IME;
- không có bằng chứng file custom là precondition của LS network;
- không được phép dùng sự vắng mặt của nó làm blocker nếu chưa có breakpoint chứng minh.

## 12. Launcher local đã sửa

`ygame_launcher.py` có hai mode tách biệt:

1. **native** — mặc định: proxy chỉ forward nguyên byte và ghi trace. Không parse để sửa packet, không sinh `0x8052`, không login bằng socket thứ hai.
2. **legacy** — fallback: LS cũ xác thực `0x8000`, launcher chuẩn hóa reply sang layout mới, rồi dùng handler compatibility `0x8052(1) -> 0x8016`.

Credential trong `0x8000/0x8001` luôn bị che khỏi log. Unit test kiểm tra native mode giữ đúng chuỗi `0x8000 → 0x8051 → 0x800C` và byte reply không đổi.

## 13. Breakpoint plan để chốt runtime

### Breakpoint tối thiểu trong x32dbg

| Breakpoint | Mục đích | Điều cần quan sát |
|---|---|---|
| `font.dll + 0x1D50` | bắt CRC exit | không được hit với active DLL |
| `KERNEL32!ExitProcess` | quy nguồn mọi exit | return address/module gọi |
| `YGOnline.exe + 0x73EED3` | trước `connect` | sockaddr/IP/port LS hoặc GS |
| `YGOnline.exe + 0x746B08` | gửi `0x8000` | buffer login đúng args |
| `YGOnline.exe + 0x744A90` | vào handler `0x8001` | packet reply mới |
| `YGOnline.exe + 0x744E43` | đọc mode | AX phải thành 10 |
| `YGOnline.exe + 0x743F45` | gửi `0x8051` | frame 38 byte |
| `YGOnline.exe + 0x745F30` | nhận `0x8017` | hit từng packet push |
| `YGOnline.exe + 0x745D40` | nhận `0x8064` | IP/port local |
| `YGOnline.exe + 0x745EC1` | enqueue event | event code `0x439` |
| `YGOnline.exe + 0x39FEB8` | dispatch event | handler object/vtable thực |
| `WS2_32!connect` | bắt socket GS | lần connect tiếp theo phải tới `127.0.0.1:1991` |

Vì YGOnline fixed-base, địa chỉ debugger là `0x00400000 + RVA`. Với DLL, dùng `module + RVA`.

### Tiêu chí hoàn thành E2E

Không được chỉ kết luận từ “client sống 30 giây”. Một lần chạy đạt phải có đủ bằng chứng:

1. client gửi `0x8000`;
2. local LS trả `0x8001` có `mode=10`;
3. client gửi `0x8051`;
4. local LS push ít nhất một `0x8017`;
5. thao tác chọn server tạo `0x800C`;
6. client nhận `0x8064` local endpoint;
7. có socket mới nối `127.0.0.1:1991`;
8. GS nhận frame `AA55` opcode 1;
9. character list hiện hoặc GS log xác nhận login command.

## 14. Cách tái tạo map và test

Chạy từ `D:\V24 cu\Truyen_ky\V24_China\tools`:

```powershell
$env:PYTHONPATH = (Resolve-Path '.\.analysis-deps').Path
python .\build_client_offsets.py
python -m py_compile .\ygame_launcher.py .\auto_e2e.py .\test_launcher_compat.py
python -m unittest -v .\test_launcher_compat.py
```

Probe LS/SQL/GS endpoint thật (credential chỉ đi qua biến môi trường và không
được in ra):

```powershell
$env:V24_USER = '<test-user>'
$env:V24_PASS = '<test-password>'
python .\live_ls_probe.py
```

Disassemble một điểm bất kỳ:

```powershell
$env:PYTHONPATH = (Resolve-Path '.\.analysis-deps').Path
python .\pe_slice.py 'D:\V24 cu\YulgangOnline\Client\YGOnline.exe' --va 0x00B45D40 --size 0x1F0
```

Dump IL launcher injector:

```powershell
dotnet-ildasm 'D:\V24 cu\YulgangOnline\.Launcher.dat'
```

## 15. Trạng thái xác minh hiện tại

| Hạng mục | Trạng thái |
|---|---|
| Hash/PE/import/xref/disassembly | **XÁC NHẬN** |
| Command-line args | **XÁC NHẬN TĨNH + khớp launcher IL** |
| Capture LS gốc 103/226 byte | **XÁC NHẬN WIRE** |
| Không có `0x8052` trong flow gốc | **XÁC NHẬN WIRE** |
| `font.dll` hook chỉ format số | **XÁC NHẬN TĨNH** |
| `s.cfg` chỉ CRC ticket | **XÁC NHẬN TĨNH** |
| LS source reply session 20 byte + mode 10 | **ĐÃ SỬA, BUILD PASS** |
| LS/GS local startup và listener 1303/1445/1991 | **XÁC NHẬN RUNTIME** |
| Socket thật `8000→8001→8051→8017→800C→8064` | **LIVE_LS_PROBE PASS** |
| Native transparent proxy | **4 unit/integration tests PASS** |
| Chính `YGOnline.exe` local nhận 0x8017/8064 | **CHƯA XÁC NHẬN GUI do UAC chưa được chấp nhận** |
| Client nối GS local và hiện character list | **CHƯA XÁC NHẬN RUNTIME** |

Điểm chưa xác nhận runtime được ghi rõ để người tiếp tục không nhầm build/test tĩnh với “đã vào game”.
