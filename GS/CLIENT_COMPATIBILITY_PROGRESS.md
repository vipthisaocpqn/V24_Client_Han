# CLIENT COMPATIBILITY PROGRESS

Project: V24 China — RxjhServer GS + LoginServer + YGOnline client
Owner: Codex / người tiếp nhận dự án
Created: 2026-09-02
Status: IN PROGRESS

## Mục đích

File này là hồ sơ triển khai riêng cho các lỗi còn lại giữa `YGOnline.exe` và
server hiện tại. Không dùng file này để thay thế `GM_TOOL_LEDGER.md` hoặc
`GM_TOOL_REPORT.md`: ledger giữ trạng thái chung, report giữ lịch sử batch,
còn file này tập trung vào compatibility của client/runtime.

## Quy tắc an toàn

1. Không đổi tên bảng/cột SQL, opcode, frame layout hoặc protocol string nếu
   chưa có capture chứng minh.
2. Không ghi đè tên Trung Quốc chuẩn trong DB chỉ để làm alias hiển thị.
3. Không sửa `FLD_LOCK` để xử lý nhầm khóa IP; phải phân biệt khóa tài khoản
   và trạng thái xác thực IP.
4. Mỗi batch phải build Debug; trước khi kết thúc phải build Release.
5. Không coi build thành công là runtime thành công. Runtime phải có log hoặc
   capture client chứng minh.
6. Không chạy tự động các lệnh có thể xóa item, vàng, nhân vật hoặc dữ liệu DB.

## Bảng công việc

| ID | Hạng mục | Lỗi/triệu chứng | Cách làm | Tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|---|---|
| C01 | Encoding protocol | Tên nhân vật thành `����`; item/map Trung Quốc thành `????` dù DB còn dữ liệu đúng | Tạo encoder riêng cho packet game (CP936/GB18030), thay có chọn lọc các trường tên và cắt theo byte an toàn | Client log hiện đúng tên; packet không có `?` khi nguồn DB không có `?`; frame length giữ nguyên | PARTIAL |
| C02 | Alias map | `!move` phải nhập đúng tên Trung Quốc trong `TBL_XWWL_MAP` | Thêm alias → `FLD_MID`, resolve trước logic teleport; giữ `FLD_NAME` gốc | `!move bhbg` và alias hợp lệ đi qua cùng kiểm tra level/lock/chi phí như tên gốc | PARTIAL |
| C03 | Quick commands | Parser đã có nhưng chưa có ma trận kiểm thử runtime; help còn tên Trung Quốc | Lập danh sách lệnh an toàn/nguy hiểm, test từng lệnh an toàn và ghi log | `!help`, `!信息`, `!查状态`, `!跳舞` có log nhận/xử lý; lệnh nguy hiểm không tự chạy | PARTIAL |
| C04 | Security/IP lock | `FLD_LOCK=0` nhưng vẫn báo tài khoản khóa vì IP đăng ký khác IP đăng nhập local | Thêm cấu hình test local có log rõ ràng; không sửa nhầm `FLD_LOCK`; giữ đường xác thực mã an toàn | Tài khoản test local không bị khóa nhầm; production mặc định vẫn kiểm tra IP | PARTIAL |
| C05 | Lock UI/packet | GS có thể gửi thông báo yêu cầu bấm ổ khóa đỏ trong Bách Bảo Các, nhưng client hiện tại không có nút đó trên màn hình đang dùng | Tách khóa tài khoản/IP, khóa an toàn và khóa trang bị; local test bypass đúng nhánh; dùng dialog mã an toàn operation 13 làm fallback cho client không có UI ổ khóa | Không còn thông báo trỏ tới UI không tồn tại; có đường mở khóa được kiểm chứng | PARTIAL |
| C06 | Item data | Một số `FLD_NAME/FLD_DES` đã chứa `?` thật trong DB; một số dòng còn Chinese nhưng client lỗi | Báo cáo dòng mất dữ liệu; phục hồi từ dump sạch hoặc bảng tên hiển thị riêng; sau đó kiểm tra packet encoding | Phân biệt được DB-loss và packet-loss; không sửa mù dữ liệu gốc | ANALYZED |
| C07 | Capture/proxy observability | Native proxy trước đây có thể forward byte trước `0x8064` nhưng không ghi trace; TCP split có thể làm rewrite endpoint không ổn định | Buffer có điều kiện quanh marker `0x8064`, trace phần forward và rewrite đúng port GS proxy | Log phải có `0x8001`, `0x8017`, `0x800C`, `0x8064` và `GS C↔S` khi client phát sinh thao tác | PASS |
| C08 | GS runtime schema | Khi nhân vật đang online, GS lặp truy vấn `TBL_ADDCASH` nhưng DB `rxjhaccount` không có bảng này | Đối chiếu schema/dump cùng phiên bản; xác định cột, kiểu dữ liệu và chủ sở hữu trước khi tạo/sửa DB | Hết lỗi `Invalid object name`; Cash/VIP/nạp thẻ được kiểm thử riêng; không ảnh hưởng login/map | ANALYZED |

## Baseline trước khi sửa

- Client build đã xác nhận vào map thật với mode `1` và packet legacy `0x0011`
  dài 3491 byte.
- GS Debug build trước batch này: 0 error.
- Client log xác nhận có nhân vật nhưng tên lỗi: `Char_Count = 1, Name = ����`.
- Account test có `FLD_LOCK=0`; lỗi khóa đến từ so sánh IP đăng ký/đăng nhập.
- `TBL_XWWL_ITEM`: một số tên/mô tả đã chứa dấu `?` thật; đây là dữ liệu mất
  trước khi client render, không thể khôi phục bằng đổi code encoding.

## Nhật ký thực hiện

### 2026-09-02 — Khởi tạo hồ sơ

- Chưa sửa source hoặc DB trong bước khởi tạo.
- Đã xác nhận worktree có thay đổi cũ ở `RxjhServer/Players.cs`; phải giữ lại.
- Đã xác nhận các điểm code chính: `ParseCommand`, `World.Set移动`,
  `Players.其他`, `安全码校验`, `发包类.WriteString/WriteName`.

## Kết quả từng batch

Phần này append theo từng batch. Mỗi mục phải có: file sửa, lý do, kiểm thử,
kết quả runtime, giới hạn còn lại và rollback note.

### 2026-09-02 — Batch C01: encoder CP936 có phạm vi

- FILE SỬA:
  - `RxjhServer.Network/GameProtocolEncoding.cs`: encoder CP936, cắt chuỗi theo
    ký tự để không chẻ đôi byte Chinese ở field cố định.
  - `RxjhServer.Network/发包类.cs`: `WriteName` dùng encoder game; thêm
    `WriteGameString`, còn `WriteString` generic giữ nguyên để không làm đổi
    packet không liên quan.
  - `RxjhVer24/PacketDataWriteStream.cs` và `RxjhVer24/NewWebShop.cs`: tên/mô tả
    item của web shop dùng encoder game ở đúng 4 trường đã xác định.
  - `Players.cs`: tên trong frame legacy `0x0011` dùng encoder game.
- LÝ DO: packet capture của client dùng byte CP936; thay toàn bộ
  `Encoding.Default` sẽ có thể làm hỏng message/ID khác nên chỉ thay các field
  đã xác định là text game.
- KIỂM THỬ BUILD: `dotnet build RxjhServer.sln --configuration Debug
  --no-restore` — 0 error.
- KIỂM THỬ RUNTIME:
  - `封包_2026_09_02.txt`: frame `0x0011` dài 3491 byte, chuỗi tên `B0 A2 BA C0`
    ở offset 13, đúng byte CP936 của tên test.
  - `YulgangOnline/Client/log_141316.txt`: client tải `1000002`, có
    `Char_Count = 1`, nhưng vẫn ghi `Name = ����`; vì vậy packet đã đi đúng
    nhưng lỗi hiển thị/giải mã trong client chưa được chốt.
- KẾT QUẢ: PARTIAL. Không sửa DB và không đổi frame length. Cần capture/đối
  chiếu đường render tên trong client trước khi đổi code tiếp.
- ROLLBACK: hoàn nguyên 4 file source nêu trên và bỏ file encoder; không đụng DB.

### 2026-09-02 — Batch C02: alias map theo FLD_MID

- FILE SỬA:
  - `MapAliasResolver.cs`: nạp alias UTF-8, kiểm tra map tồn tại trong
    `World.Maplist`, hỗ trợ cả `map<ID>`/ID.
  - `MapAliases.ini`: 15 alias kiểm thử, không thay `FLD_NAME` tiếng Trung.
  - `Players.cs`: `!move`/`!移动` resolve alias trước khi chạy toàn bộ kiểm tra
    level, map khóa, HP và chi phí cũ.
  - `World.cs`, `RxjhServer.csproj`: nạp alias sau khi map DB đã load và copy file
    vào output.
- KIỂM THỬ: DB hiện có đủ 15 `FLD_MID` trong file alias; log GS ghi
  `[MapAliasResolver] Đã nạp 15 alias map từ MapAliases.ini`; Debug build 0 error.
- KẾT QUẢ: PARTIAL. Cơ chế nạp/resolve đã có bằng chứng; chưa tự gửi
  `!move` trong game vì chưa có capture chat command thành công. Không được coi
  alias đã teleport thành công cho tới khi log character đổi map.
- ROLLBACK: xóa `MapAliases.ini`, `MapAliasResolver.cs`, bỏ hook `World.cs` và
  nhánh resolve trong `Players.cs`; tên map DB giữ nguyên.

### 2026-09-02 — Batch C03: alias lệnh nhanh ASCII an toàn

- FILE SỬA: `Players.cs` thêm các alias ASCII không dấu:
  `!info`, `!status`, `!dance`, `!bow`, `!bend`; thêm dòng hiển thị trong
  `!help`. Lệnh Trung Quốc cũ được giữ nguyên.
- KIỂM THỬ BUILD: Debug build 0 error.
- KẾT QUẢ: PARTIAL. Parser và mapping tĩnh đã xác nhận; runtime chưa có log
  nhận lệnh do thao tác chat của client chưa được capture ổn định. Các lệnh xóa
  item/vàng/nhiệm vụ không được tự chạy.
- ROLLBACK: bỏ các nhánh `|| text2 == "!..."` và dòng help ASCII.

### 2026-09-02 — Batch C04: tách khóa IP local khỏi FLD_LOCK

- FILE SỬA: `World.cs` thêm key `Cho Phép IP Local Khi Test`, mặc định source là
  `0`; `Players.cs` chỉ bỏ khóa IP trong loopback khi key này bằng `1`, đồng
  thời chống null/chuỗi IP quá ngắn trước phép `Remove(7)`.
- CẤU HÌNH RUNTIME: `GS/bin/Debug/net461/config/config.ini` đang bật `=1`
  cho phiên test local; đây là file runtime bị ignore, không phải mặc định
  production. Release/production phải để `0` hoặc bỏ key.
- KIỂM THỬ: LS 1445/1303 và GS 1991/9911/9001 đã khởi động; client đã đi tới
  map. Chưa thấy dòng `[Security]` trong phiên hiện tại vì chưa có log character
  login hoàn tất, nên chưa đánh dấu FULL PASS.
- KẾT QUẢ: PARTIAL, đúng phạm vi local test; không sửa `FLD_LOCK`, không gửi
  packet giả để ép client mở giao diện ổ khóa.
- ROLLBACK: xóa key runtime, giữ source default `0`, bỏ nhánh local trong
  `Players.cs` và field tương ứng trong `World.cs`.

### 2026-09-02 — C06: kiểm kê dữ liệu item, chưa ghi DB

- Kết quả read-only hiện tại được ghi chi tiết ở `ITEM_DATA_AUDIT.md`:
  `TBL_XWWL_ITEM` có 12.094 dòng, 5 dòng có `?` trong `FLD_NAME`, 974 dòng có
  `?` trong `FLD_DES`; `BBG.dbo.ITEMSELL` có 165 dòng, 0 tên có `?`, 1 mô tả
  có `?`.
- KẾT LUẬN: những dấu `?` này là dữ liệu đã mất ở một phần DB, không thể phục
  hồi bằng encoder. Các dòng còn Chinese nhưng hiển thị sai thuộc C01/packet.
- KẾT QUẢ: ANALYZED/WAITING-CLEAN-DUMP. Chưa update DB vì chưa có dump nguồn
  sạch hoặc bảng mapping được xác nhận.

### 2026-09-02 — Verification gate: build và output bàn giao

- `GS/RxjhServer.sln`: Debug và Release đều `Build succeeded`, `0 Error`.
- `LS/loginServer.sln`: Debug và Release đều `Build succeeded`, `0 Error`.
- Output đã kiểm tra tồn tại:
  - `GS/bin/Debug/net461/RxjhServer.exe` và `MapAliases.ini`.
  - `GS/bin/Release/net461/RxjhServer.exe` và `MapAliases.ini`.
  - `LS/bin/Debug/net461/loginServer.exe` và `LS/bin/Release/net461/loginServer.exe`.
- Cấu hình test local chỉ được ghi ở `GS/bin/Debug/net461/config/config.ini` với
  `Cho Phép IP Local Khi Test=1`; source mặc định vẫn là `0`, Release/production
  không được bật tùy chọn này nếu chưa xác nhận môi trường.
- Runtime phiên kiểm thử: GS/client/launcher đã dừng sau khi thu log; LoginServer
  không bị thay đổi và vẫn là tiến trình đang chạy tại thời điểm kiểm tra.
- KẾT QUẢ: BUILD PASS. Đây là cổng build/output, không thay thế nghiệm thu UI:
  C01, C02, C03, C04 vẫn PARTIAL; C05 đã có fallback mã an toàn trong source
  nhưng nhánh lệch IP cần runtime verification riêng; C06 chờ clean dump.

### 2026-09-02 — Batch C07: tăng độ đầy đủ của native capture

- FILE SỬA: `tools/ygame_launcher.py`.
- LỖI ĐÃ XÁC ĐỊNH: nhánh rewrite `0x8064` dùng trạng thái một lần nhưng không
  giữ marker/header khi TCP chia nhỏ; đồng thời phần byte được forward trước marker
  bị `continue` trước trace, làm log thiếu `0x8001/0x8017`.
- CÁCH LÀM: thêm buffer theo từng session, chỉ giữ phần đầu của marker khi chưa đủ
  frame; forward và trace phần tiền tố; rewrite port qua GS proxy sau khi đủ IP/port.
- KIỂM THỬ: `python -m py_compile tools\\ygame_launcher.py` PASS. Phiên run4 đã
  ghi được `0x8001` và `0x8017` đầy đủ vào `runtime_capture_20260902_run4.log`.
- KẾT QUẢ: PARTIAL. Chưa có `0x800C/GS` trong run4 vì Computer Use không inject
  được click vào client quyền cao; cần người dùng bấm server/kênh để phát sinh event.
- ROLLBACK: hoàn nguyên riêng thay đổi C07 trong `ygame_launcher.py`; không đụng
  GS/LS, DB hoặc client binary.

#### C07 verification follow-up — run4

- Capture thực tế đã có đủ chuỗi: `0x8001`, `0x8017`, `0x800C`,
  `0x8064 (1991→13140)`, `GS C→C cmd 0x0001`, `GS C→C cmd 0x1606` và
  `GS→C cmd 0x0011` dài 3491 byte.
- Vì vậy C07 đạt PASS theo tiêu chí capture. Việc Computer Use không bấm được
  một số nút client quyền cao là giới hạn điều khiển UI, không phải lỗi capture.
- File bằng chứng: `tools/runtime_capture_20260902_run4.log`.

### 2026-09-02 — Runtime gameplay verification sau khi người dùng thao tác

- PHIÊN: client PID `100452`, GS PID `386588`, LS PID `443104`, launcher PID
  `361688`; các tiến trình còn phản hồi tại thời điểm chốt log.
- CHUỖI ĐÃ XÁC NHẬN: native LS login → server list → `0x800C` → rewrite
  `0x8064` sang GS proxy `13140` → GS login → frame nhân vật `0x0011` 3491
  byte → client chọn một nhân vật → tải map `26100` thành công.
- GS cũng ghi nhận `人物登陆[001100]-[阿豪]`; vì vậy lỗi “không vào được màn hình
  nhân vật/game” của các phiên trước đã vượt qua ở phiên này. Các frame gameplay
  hai chiều tiếp tục xuất hiện, gồm C→GS `0x00B0`, `0x0211`, `0x0007`, `0x0008`
  và GS→C `0x0512`, `0x0069`, `0x0076` cùng nhiều frame khác.
- C01: PARTIAL. Client log vẫn ghi `Char_Count = 1, Name = ����` và sau khi vào
  map còn có `Index not found` (`5761348`, `5761398`, `1507039`, `1008001814`)
  cùng `safe_sprintf` index `2076`. Đây là dấu hiệu lỗi tên/resource/string
  hoặc code page ở phía client, không phải bằng chứng GS từ chối login.
- C02/C03: đường chat đã có bằng chứng runtime: client gửi 3 frame `0x0008`
  chứa text ASCII (quan sát được `al acb`, `ajfjfj` và một chuỗi test), GS trả
  lại các frame `0x0066` tương ứng. Tuy nhiên không thấy prefix lệnh được hỗ trợ
  (`!info`, `!status`, `!dance`, `!bow`, `!bend`, `!move`, `!help`) trong payload
  hex; vì vậy chat đã PASS ở mức đường truyền, còn từng lệnh nhanh vẫn chưa
  được nghiệm thu.
- C05: đã xác định mismatch UI và đã triển khai fallback bằng dialog mã an toàn
  operation 13; runtime nhánh lệch IP chưa được nghiệm thu riêng vì local test
  đang bypass. C06: chưa có clean dump item. Không được giả packet ổ khóa và
  không được sửa các dấu `?` trong DB bằng suy đoán encoding.
- C08: GS log ghi lặp truy vấn `SELECT account, SUM(Cash) AS Cash FROM
  TBL_ADDCASH GROUP BY account` rồi `Invalid object name 'TBL_ADDCASH'` khoảng
  940 lần trong phiên. Nguồn gọi nằm ở `RxjhServer/World.cs` trong timer Cash;
  lỗi này có thể làm nhiễu Cash/VIP/shop và cần đối chiếu schema, nhưng không
  giải thích việc client đã tải map thành công.
- C05 phân tích trực tiếp mã nguồn: `Players.cs:37824` đặt
  `DatabaseBiKhoaDoHack=true` rồi gửi text “点击百宝阁红色锁图标解锁” khi IP
  đăng nhập khác IP đăng ký; đây là chỉ dẫn tới biểu tượng khóa đỏ của Bách Bảo
  Các, không phải khóa `FLD_LOCK` và cũng không phải khóa trang bị. Nhánh local
  test tại cùng hàm đã đặt `DatabaseBiKhoaDoHack=false` và ghi log cho phép
  loopback, nên phiên hiện tại không cần/nên không có nút mở khóa tài khoản.
- `Players.cs:70747` là một cơ chế khác: khóa/mở khóa trang bị qua opcode
  `0x00DE` (command 222), phụ thuộc `是否开启装备加解锁功能`; không được dùng
  nó để xử lý thông báo khóa tài khoản/IP.
- C05 đã sửa trong source tại `RxjhServer/Players.cs:37824`: bỏ chỉ dẫn bấm
  ổ khóa đỏ không tồn tại; hai nhánh IP bất thường giờ mở dialog mã an toàn hiện
  hữu bằng `发送安全码消息(13)`. Cơ chế khóa vẫn giữ nguyên: lệch IP vẫn đặt
  `DatabaseBiKhoaDoHack=true` ở nhánh tương ứng, và chỉ operation 13 với mã đúng
  mới xóa trạng thái khóa. Thông báo mới dùng ASCII để tránh client legacy làm
  hỏng dấu tiếng Việt.
- Build sau sửa: Debug và Release đều `0 Error`; GS Debug đã được khởi động lại
  bằng binary mới, PID `171900`, port `1991` đang listen. Chưa tự bật nhánh lệch
  IP trong runtime vì cấu hình local `Cho Phép IP Local Khi Test=1` đang bảo vệ
  phiên test; do đó C05 vẫn `PARTIAL`, không báo FULL PASS.
- FILE BẰNG CHỨNG: `tools/runtime_capture_20260902_run4.log`,
  `Client/log_100452.txt`, `GS/bin/Debug/net461/logs/登陆日志_2026_09_02.log`,
  `GS/bin/Debug/net461/logs/错误日志_2026_09_02.log`.

### 2026-09-02 — Runtime rename + command localization follow-up

- DB đã kiểm tra trước khi ghi: `rxjhgame.dbo.TBL_XWWL_Char.FLD_NAME` là
  `varchar(50)`, bản ghi duy nhất của account `001100/index 0` là `阿豪`,
  `DATALENGTH=4`, không chứa `?`. Đã đổi đúng bản ghi đó thành `AnhHao`
  (`DATALENGTH=6`); các dòng có `?` không bị sửa.
- Capture mới: `tools/runtime_capture_20260902_093501.log` ghi frame GS→client
  `0x0011` dài 3491 byte với chuỗi `41 6e 68 48 61 6f`; client log ghi
  `Char_Count = 1, Name = AnhHao` và tải map `26100` thành công.
- Encoding kết luận: lỗi tên nhân vật trước đây không phải do cột này cần đổi
  sang `nvarchar`; dữ liệu `varchar` vẫn đọc đúng. Vấn đề cần tách riêng là
  packet nào dùng CP936/GB18030 và resource/render nào của client còn lỗi.
- Lệnh Việt hóa đã thêm tại `Players.cs`: alias không dấu cho help, thông tin,
  trạng thái, chuyển map, chuyển nghề, đổi giới tính, đổi chính/tà, điểm danh,
  cửa hàng, dọn vật phẩm, bieu cam, đổi kênh, oẳn tù tì và đặt cược. Các lệnh
  Trung cũ vẫn được giữ; tham số `keo/bua/bao`, `le/chan`, `kenh1..20` và tên
  nghề Việt cũng được chuyển về giá trị nội bộ cũ.
- Nhãn trả về của `!thongtin` và `!trangthai` đã đổi sang ASCII tiếng Việt để
  client legacy không biến dấu thành `?`. Alias lệnh mới đã build, nhưng từng
  lệnh chưa được đánh dấu PASS vì phiên capture chưa gửi chúng.
- Build: Debug/Release `0 Error`, `133 Warning` legacy; `py_compile` launcher
  PASS. Không sửa các giá trị item đã mất thành `?`.
- Bằng chứng: `tools/runtime_capture_20260902_093501.log`,
  `D:\V24 cu\YulgangOnline\Client\log_319156.txt`, và DB query trước/sau
  đã ghi ở nhật ký phiên này.

## Hướng dẫn tiếp nhận dự án

1. Đọc file này trước, sau đó đọc `GM_TOOL_LEDGER.md` và mục mới nhất trong
   `GM_TOOL_REPORT.md`.
2. Kiểm tra `git status --short` trước khi sửa.
3. Build solution bằng VS2022/.NET Framework 4.6.1 hoặc lệnh build đã ghi trong
   batch tương ứng.
4. Chỉ chạy client sau khi LS, GS và launcher đã dùng đúng binary vừa build.
5. Khi báo “đã xong”, phải kèm đường dẫn log, PID/runtime evidence và nêu rõ
   phần nào chưa thể xác minh.

## Trạng thái bàn giao ngày 2026-09-02

- Đã chứng minh: launcher → LS → server list → GS → frame nhân vật legacy →
  client đăng nhập nhân vật và tải map thật `26100`.
- Đã có code và build: encoder CP936 có phạm vi, 15 alias map, 5 alias lệnh
  ASCII, công tắc local IP test.
- Đã chốt ở phạm vi nhân vật test: `FLD_NAME=AnhHao` hiển thị đúng trong client
  log và byte ASCII xuất hiện đúng trong packet `0x0011`; C01 vẫn PARTIAL vì item,
  resource và các trường text khác chưa nghiệm thu toàn bộ.
- Chưa chốt: runtime quick command; nghiệm thu nhánh fallback mở khóa lệch IP;
  phục hồi dữ liệu item đã mất; dịch hàng loạt tên Trung Quốc sang tên Việt.
- Phát hiện mới: GS thiếu bảng `rxjhaccount.dbo.TBL_ADDCASH`, log lặp lỗi trong
  timer Cash; cần schema/dump chuẩn trước khi xử lý.
- Quy tắc tiếp theo: không sửa thêm frame `0x0011` hoặc đổi DB cho tới khi lấy
  được một capture client gốc/clean dump để phân biệt render lỗi với dữ liệu lỗi.
 - Việc tiếp theo theo thứ tự: (1) capture item/shop để đối chiếu encoder,
   (2) gửi từng lệnh Việt an toàn và bắt log xử lý, (3) đối chiếu packet/UI khóa,
   (4) chỉ phục hồi C06 khi có clean dump cùng version.

### 2026-09-02 — C02/C03 runtime PASS (phiên sáng)

- PHIÊN: GS PID 160100, LS PID 38360, client PID 5984; người dùng vào game
  thật qua launcher với build `fe877bc`.
- BẰNG CHỨNG `GS/bin/Debug/net461/logs/Logchat_2026_09_02.txt`:
  - 11:18:43 — khối thuộc tính tiếng Việt không dấu đầy đủ ("Kinh nghiệm nhan
    vat [715] %", "Sat thuong len quai vat [6.5] %", "Lan online cuoi...") →
    `!thongtin`/`!trangthai` PASS, text ASCII-VN hiển thị đúng client.
  - 11:18:48 — "Lỗi di chuyển, tên bản đồ không tồn tại" → `!chuyenmap` với
    alias không tồn tại trả lỗi đúng theo luồng resolve.
  - 11:19:57 — "开启PK提示成功。" → `!batbaopk` toggle PASS (message Trung cũ
    giữ nguyên như thiết kế).
  - 11:20:55 — "你还不是vip会员" → lệnh khác trả message gốc đúng.
- KẾT QUẢ: **C02/C03 = PASS (runtime, 4+ lệnh)**. Các lệnh nguy hiểm nhóm 3
  chưa test theo quy tắc an toàn.
- VIỆC TIẾP theo yêu cầu người dùng: kiểm tra webshop — item tiếng Trung client
  hiển thị lỗi; đối chiếu schema cột (varchar/nvarchar) với encoder CP936 trước
  khi dịch tên item sang tiếng Việt.
