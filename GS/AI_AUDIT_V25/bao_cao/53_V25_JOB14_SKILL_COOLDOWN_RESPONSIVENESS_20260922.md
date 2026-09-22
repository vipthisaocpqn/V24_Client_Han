# Báo cáo 53 — V25 Job14: giảm bấm hụt do cổng cooldown nền

Ngày: 2026-09-22

## Triệu chứng

Sau khi phục hồi đúng `Client/YBi.cfg`, hiệu ứng võ công đã trở lại và độ lag giảm rõ rệt, nhưng thao tác liên tiếp vẫn có cảm giác chậm hoặc thỉnh thoảng bấm không ra đòn.

## Bằng chứng và phân loại delay

Hai cơ chế khác nhau đã được tách riêng:

1. GS chấp nhận `0x0009` và gửi `C0/000A` ngay trong cùng giây. Packet xác nhận/hiệu ứng `0x0561` được gửi từ timer khoảng một giây sau.
2. Capture remote `CAP_04_JOB14_ONE_SKILL_20260917` có độ trễ `0x0561` từ khoảng 1.010 đến 1.092 giây. Vì vậy timer hiệu ứng một giây là protocol đã được chứng minh, không được giảm.
3. Trước bản sửa này, `Players.攻击(...)` còn một cổng cứng 1.500 ms chạy trước `TBL_KONGFU.FLD_TIME`. Log local cho thấy client gửi `7000104` lại sau 1.068 ms nhưng bị GS loại với `reason=base_cooldown|requiredMs=1500`, dù DB của skill này quy định `FLD_TIME=1000`.

Kết luận: cảm giác bấm hụt không phải do GS chậm gửi packet mở hiệu ứng; nó đến từ cổng 1.500 ms cũ che mất cooldown riêng của skill.

## Thay đổi

- Thêm `V25Job14SkillPolicy.ResolveBaseAttackCooldownMs(...)`.
- Chỉ native martial skill của Job14 trên client V25 dùng cổng nền 1.000 ms.
- Sau cổng nền, kiểm tra `FLD_TIME` hiện hữu vẫn giữ nguyên. Cooldown hiệu dụng hiện là:
  - `7000101`: 1.250 ms.
  - `7000102`: 1.320 ms.
  - `7000103`: 1.000 ms.
  - `7000104`: 1.000 ms.
- V24, nghề khác và skill không thuộc native Job14 vẫn giữ cổng nền 1.500 ms.
- Không thay `SendPack(..., 1000)`, `C0/000A`, `0x0561`, damage, AOE hoặc DB.
- Marker từ chối `V25JOB14_SKILL_COMBAT_REJECT` nay ghi `requiredMs` thực tế.

## Kiểm chứng

- `Test-V25Job14SkillPolicy.ps1`: PASS, bao gồm bốn nhánh cooldown mới và các guard pet/auto-learn cũ.
- `Test-V25Job14NativeMartialCatalog.ps1`: PASS.
- `Test-V25Job14CombatWire.ps1`: PASS.
- `Test-V25Job14CombatRangePolicy.ps1`: PASS.
- `Test-V25Job14AreaSkillPolicy.ps1`: các assertion policy/wire trước điểm lỗi đều PASS; script dừng ở regex CJK mojibake có sẵn, không liên quan thay đổi cooldown.
- Build VS2022 Community: PASS, 0 error; chỉ còn warning legacy.
- Binary canonical: `GS/bin/Debug/net461/RxjhServer.exe`.
- SHA256: `9AA6573CA1D028BE09ED1AAECF7E21B7A5ED84EF839685BF454F438B3D39C903`.
- GS mới chạy có UI: PID `45728`, start `14:14:06`.
- LS vẫn chạy: PID `50796`.

## Trạng thái chưa được tuyên bố PASS

Gameplay cần được test lại sau khi đăng nhập mới. Kỳ vọng: `7000103/7000104` không còn bị loại khi khoảng cách giữa hai request đã vượt 1.000 ms; `7000101/7000102` vẫn bị giới hạn theo `FLD_TIME` 1.250/1.320 ms. Hiệu ứng `0x0561` vẫn xuất hiện khoảng một giây sau đòn đánh như remote.

Các dòng `MugongH source over` trong client là vấn đề resource/index riêng; bản sửa này không che giấu và chưa tuyên bố xử lý xong lỗi đó.

## Cập nhật runtime (cùng ngày)

Đã xác minh sau relog: `7000103`/`7000104` liên tục **không còn bị loại** ở
khoảng cách ≥1.000 ms; 3 reject duy nhất đều là bấm dồn <1.000 ms với
`requiredMs=1000`. Chi tiết: báo cáo 54. Kết quả: CONFIRMED.
