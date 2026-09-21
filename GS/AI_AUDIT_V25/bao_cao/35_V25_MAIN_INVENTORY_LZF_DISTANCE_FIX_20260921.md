# V25 main inventory C0/0071 LZF distance fix (2026-09-21)

## Triệu chứng

- DB và log GS vẫn có đủ item trong `FLD_ITEM`, `FLD_HNITEM` và đồ đang mặc.
- Client vào world nhưng túi chính không render; các biểu tượng túi event/phụ/áo choàng cũng không hiện.
- Client ghi nhiều dòng `packet count error : 0`.

## Bằng chứng wire

Hai trace launcher mới được tách lại theo frame `AA55..55AA`. Chuỗi đăng nhập V25 vẫn đi hết world-ready và các frame sau đều giải nén được:

- `C0/009E`, body 5525 (áo choàng)
- `C0/053D`, body 2213 (event/misc)
- `C0/0081`, body 724 (quest items)
- `C0/00A0`, body 4192 (đồ đang mặc)
- plain `0x0071`, body 553 (túi phụ)

Riêng frame main inventory ở sequence 21 có:

```text
outer=0x00C0
wireLen=500
packed=472
expanded=8845
compressed tail=... EA FF F6 EB FF FE ED FF 06 EE FF 0E EF FF 16 F0 FF 1E ... E2 66
```

`E2` là control LZF kiểu match mở rộng. Sau byte length `66` bắt buộc còn một byte offset thấp, nhưng `packed=472` kết thúc ngay tại `66`; mười byte zero kế tiếp nằm ngoài packed stream và là padding. Decoder chuẩn vì vậy báo `LZF missing back-reference offset` và client bỏ snapshot inventory.

## Nguyên nhân

`NpcClass.LzfCompress()` tìm match trong cửa sổ 32768 byte, nhưng định dạng LZF chỉ mang offset 13 bit:

```text
5 bit ở control + 8 bit offset thấp = tối đa 8192 byte
```

Khi payload inventory dài 8845 byte, compressor có thể chọn distance lớn hơn 8192. Các bit offset thừa làm hỏng ba bit length của control, khiến decoder mất đồng bộ. Những C0 nhỏ hơn vẫn giải nén được nên lỗi chỉ lộ rõ ở main inventory.

## Sửa V25

1. Giới hạn cửa sổ tìm kiếm LZF từ 32768 xuống 8192 ở cả nhánh match và literal look-ahead.
2. `BuildV25C0Frame()` tự giải nén round-trip và so từng byte trước khi trả frame.
3. Nếu compressor tối ưu không round-trip, GS dùng LZF literal-only hợp lệ và ghi `V25C0_COMPRESS_FALLBACK`.
4. Marker inventory thêm `lzfRoundTrip=pass`.

Không sửa DB, không đổi slot/item, không đổi opcode/body/order, và không thay logic V24.

## Build/runtime

- Build canonical: PASS, 0 error (các warning legacy giữ nguyên).
- Binary: `GS/bin/Debug/net461/RxjhServer.exe`
- Timestamp: `2026-09-21 14:24:55`
- SHA-256: `D52D153F7365F27C5B76B358816241F9C3300273A5009BBEE5BDD534149FED1A`
- GS mới: PID `67892`, listener `1991`, `9001`, `9911`.
- LS giữ nguyên: PID `50796`.

## Xác minh runtime cuối ngày 2026-09-21

Người kiểm thử đã đăng nhập/relog và xác nhận trực tiếp:

- item trong túi chính render đầy đủ;
- dữ liệu item không còn biến mất do client bỏ frame `C0/0071`;
- các thao tác mặc/tháo và lần đăng nhập kế tiếp tiếp tục nhìn thấy item;
- không phát hiện bản sao item giữa túi và trang bị trong chu kỳ kiểm thử cuối.

Trạng thái: **RUNTIME PASS** cho luồng nén và render túi chính V25. Mốc chấp nhận
vẫn giữ nguyên điều kiện kỹ thuật `lzfRoundTrip=pass`; literal fallback chỉ là cơ chế
an toàn và không thay thế việc sửa compressor.
