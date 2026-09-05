# Capture Client V25 với server Hiệp Khách Free

## Mục tiêu

Thu traffic hai chiều của phiên Client V25 được phép kiểm thử để đối chiếu với GS local. Phạm vi đợt này không gồm pet/thần thú.

## Tool capture Python đầy đủ

Dùng tool này thay cho các lệnh PowerShell rời:

```powershell
# Mở PowerShell 7 bằng Run as administrator trước
cd "D:\V24 cu\Truyen_ky\V24_China"
python tools\capture_hkfree_gs.py
```

Tool sẽ:

- kiểm tra quyền Administrator;
- lọc TCP GameServer `14.180.187.230:29901,29904` bằng pktmon;
- ghi ETL và tự convert PCAPNG khi nhấn `Ctrl+C`;
- ghi process/endpoint snapshot mỗi 2 giây;
- không kill process, không gửi packet, không replay packet.

Output mặc định:

```text
tools/hkfree_capture.etl
tools/hkfree_capture.pcapng
tools/hkfree_capture_monitor.jsonl
```

Nếu endpoint/port thay đổi:

```powershell
python tools\capture_hkfree_gs.py --ip 14.180.187.230 --ports 29901,29904
```

## Tool giám sát

Chạy PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File tools\monitor_hkfree.ps1 `
  -Output tools\hkfree_monitor.jsonl
```

Tool chỉ đọc:

- PID/process name;
- executable path;
- command line;
- TCP local/remote endpoint;
- state `Established/Listen/CloseWait`.

Tool không kill process, không sửa file, không gửi packet.

## Packet capture

Có thể dùng pktmon sẵn trong Windows bằng script:

```powershell
powershell -ExecutionPolicy Bypass -File tools\capture_hkfree_gs.ps1
```

Script lọc TCP ports `29901,29904`, ghi `tools/hkfree_gs_capture.etl` và tự convert sang `tools/hkfree_gs_capture.pcapng` khi dừng. Cần chạy PowerShell Administrator. Nếu endpoint/port thay đổi, truyền lại:

```powershell
powershell -ExecutionPolicy Bypass -File tools\capture_hkfree_gs.ps1 -RemoteIp 14.180.187.230 -Ports 29901,29904
```

Ưu tiên Wireshark hoặc pktmon chạy với quyền Administrator. Lọc TCP theo endpoint GS mà monitor phát hiện. Không chỉ lọc port 443/HTTP launcher.

Có thể dùng capture proxy nếu launcher/server cho phép cấu hình proxy. Không bật rewrite endpoint khi cần dữ liệu nguyên gốc.

## Flow cần thao tác

Ghi thời điểm bắt đầu/kết thúc từng flow vào file ghi chú hoặc terminal:

1. **LOGIN** — mở launcher, đăng nhập, chọn server/channel.
2. **CHARACTER_LIST** — mở danh sách nhân vật.
3. **CREATE_CHARACTER** — tạo nhân vật mới nếu server cho phép.
4. **CHARACTER_LOGIN_MAP** — chọn nhân vật, vào map.
5. **INVENTORY_OPEN_CLOSE** — mở và đóng túi.
6. **ITEM_MOVE** — di chuyển item trong túi.
7. **ITEM_USE** — sử dụng một item an toàn.
8. **ITEM_EQUIP** — chỉ nếu có item thử nghiệm phù hợp.

Không cần thao tác pet/thần thú trong đợt này.

## Dữ liệu cần giữ

- PCAP/PCAPNG hoặc raw TCP stream hai chiều.
- `tools/hkfree_monitor.jsonl`.
- Client log tương ứng.
- Thời gian và tên flow.
- Remote GS IP/port.
- Client V25 hash.

Không gửi mật khẩu hoặc token trong báo cáo. Nếu PCAP chứa login credentials, giữ file cục bộ hoặc che phần login trước khi chia sẻ.

## Tiêu chí đủ dữ liệu

Một flow đủ khi có cả:

```text
Client → GS
GS → Client
```

và frame có thể tái tạo:

```text
AA55 | length | sequence/reserved | opcode | payload | 55AA
```

Đặc biệt cần response của command đầu tiên V25 `0x055F`, character list/login và các packet item sau thao tác túi.

## Phân tích sau capture

```powershell
python tools\analyze_pcap.py <file.pcapng> --dump tools\captures\hkfree_gs
```

Sau đó lập bảng opcode/length/field offset và so sánh với:

- `GS/RxjhServer/Connect.cs`;
- `GS/RxjhServer/Players.cs`;
- `GS/RxjhServer/PlayersBes.cs`;
- `GS/RxjhServer/SendItem.cs`;
- `GS/RxjhServer/ItemInfo.cs`.
