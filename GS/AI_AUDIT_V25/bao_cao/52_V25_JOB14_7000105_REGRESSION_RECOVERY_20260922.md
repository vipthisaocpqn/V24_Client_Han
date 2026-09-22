# 52 — Phục hồi regression Job14 do rollout `7000105` chưa được chứng minh

Ngày: 2026-09-22

Trạng thái: source/DB/regression/build/startup **PASS**; kiểm tra hình ảnh chiến đấu bằng client sạch **PENDING**.

## Triệu chứng

Sau khi rollout thử `7000105`, mọi skill và đánh thường vẫn được GS tính sát thương
nhưng client không còn render hiệu ứng ổn định, thao tác đánh gây lag và lần đăng
nhập sau có thể treo lâu.

Client ghi trực tiếp trong `Client/log_28972.txt`:

```text
7000105
7000104
MugongH source over : 9062
MugongH source over : 8954
MugongH source over : 8961
MugongH source over : 9090
MugongH source over : 8939
```

Trong cùng phiên, log GS vẫn có `V25ATTACK_APPLY`, `C0/000A` và `0x0561` cho
`7000102`, `7000104`, `7000105` và đánh thường. Vì vậy lỗi không phải mất socket
hay thiếu toàn bộ combat response; client đã lỗi bảng nguồn võ công/effect sau
khi nạp trạng thái skill.

## Sai lệch so với baseline đã xác nhận

Commit chuẩn trước regression: `cb96a5443513b4138f59f1e909b978ec5dd153d4`.

Báo cáo 51 đã khóa quy tắc: `7000105` có behavior `9`, khác
`7000101..7000104`; không được clone thẳng vào family direct-skill nếu chưa audit
riêng/capture đủ.

Rollout lỗi đã:

1. thêm `7000105` vào native catalog;
2. thêm progression và MP cost suy diễn;
3. cho `7000105` đi thẳng qua `C0/000A + 0x0561`;
4. chèn row `TBL_XWWL_KONGFU` với `FLD_TYPE=0`;
5. lưu `7000105:3` vào `FLD_KONGFU`.

Bằng chứng lịch sử:

- phiên tốt lúc 10:08–10:55: `FLD_KONGFU=80 byte`, `martialCount=10`;
- phiên lỗi: `FLD_KONGFU=88 byte`, `martialCount=11`;
- record tăng thêm tại byte `32..39` là `7000105:3`;
- bảng `V25_BISECT_BACKUP_bachphongdan_20260922` cũng chứa chính blob lỗi 88
  byte, nên không phải backup trước regression.

## Phục hồi đã thực hiện

1. Dừng đúng canonical GS trước khi sửa DB để tránh autosave ghi đè.
2. Sao lưu full blob lỗi vào
   `rxjhgame.dbo.V25_RECOVERY_BACKUP_bachphongdan_20260922`.
3. Loại đúng một record 8 byte `7000105:3`; blob trở lại 80 byte. Giữ nguyên:
   `7000101..7000104`, `7000405..7000407`, `601101..601103`.
4. Xóa row catalog `7000105` chỉ khi marker
   `V25_JOB14_SKILL_7000105_20260922` tồn tại; xóa cùng marker. Catalog trở lại
   1379 dòng.
5. Phục hồi `Players.cs` và ba regression về đúng commit chuẩn. File test bị
   đổi encoding/mojibake cũng được trả về nguyên bản.
6. Chuyển report/migration thử nghiệm sang
   `AI_AUDIT_V25/rejected/20260922_muse_7000105`; không xóa bằng chứng nhưng
   không được áp dụng lại.

## Xác minh

- 5 suite Job14: PASS.
- VS2022 Community MSBuild `Debug|Any CPU`: PASS, 0 lỗi.
- Canonical binary: `GS/bin/Debug/net461/RxjhServer.exe`.
- SHA256: `E406C32E68677A7FFF5349CD47E9712C117F3E506203D3152B1C11D398DB9C80`.
- GS PID `77852`, lắng nghe `1991/9001/9911`.
- LS PID `50796` vẫn chạy.
- Startup marker: `dbRows=1379`, `missingFamilies=0`.

## Test runtime bắt buộc

Phải đóng toàn bộ `YGOnline.exe` cũ và mở lại client sạch, sau đó:

1. xác nhận login không còn `MugongH source over` mới;
2. đánh thường;
3. đánh `7000101`, `7000102`, `7000103`, `7000104`;
4. xác nhận effect, độ mượt, damage và AOE của `7000102/7000104` vẫn đúng.

Không triển khai lại `7000105` cho tới khi chứng minh được behavior `9`, vị trí
trong skill-state và contract client sau relog. Một trace combat đơn lẻ không đủ
để chứng minh layout trạng thái đăng nhập.

## Bổ sung: phục hồi tài nguyên client `YBi.cfg`

Kiểm tra sau khi source/DB đã trở về baseline cho thấy GS vẫn nhận và xử lý đúng
`7000101..7000104`, gửi đủ `C0/000A` và `0x0561`, nhưng client sạch vẫn lag/mất
effect. `Client/YBi.cfg` có thời điểm sửa `2026-09-22 10:57:46`, ngay sau mốc
runtime tốt, và SHA-256 đã đổi từ hash lịch sử
`2A56FCFDFF495298ADB302A8DD2B9C6F047D1AFE8539F90BEE90486846D9F6E9` thành
`0C237C352332841299FE4BC48BB564FE2F0705912CAC2B981D81CA90B192E34C`.

Không copy nhầm plaintext decode vào Client. Quy trình phục hồi đã dùng đúng hai
bảng bit-permutation trong `RxjhTool/YbiForm.cs`:

1. decode file live lỗi và re-encode lại, thu đúng hash `0C237C...`;
2. re-encode snapshot plaintext tốt ngày 2026-09-06, thu đúng hash lịch sử
   `2A56FC...`;
3. decode lại output và xác nhận byte-for-byte bằng snapshot plaintext tốt;
4. đóng đúng `YGOnline.exe` PID `78020`, sao lưu file lỗi thành
   `Client/YBi.cfg.bad_20260922_105746_sha_0C237C35.bak`;
5. thay `Client/YBi.cfg` bằng bản encoded tốt đã xác minh.

`YBi_type2.cfg` không bị thay đổi: bản decode hiện tại trùng SHA-256 snapshot tốt
`616E557A9EE53D52F0D0F8F2EC7ED5F358D11FCA6E191A902E2B526F0A55BF8F`.
Script tái lập/kiểm chứng là `D:/HKV25/HKF_V25_2/v25_encode_ybi.py`.

Trạng thái sau phục hồi: source GS, DB skill và tài nguyên `YBi.cfg` đều trở về
baseline trước regression. Cần mở lại client qua Launcher rồi kiểm tra đánh
thường và `7000101..7000104`; không được gọi gameplay PASS trước kiểm tra hình
ảnh/effect thực tế.
