# V25 all-job combat effect wire — 2026-09-24

## Kết luận dữ liệu

- Capture Job1 xác nhận client gửi đúng PID `146201`; GS nhận, tính damage và áp dụng HP bình thường.
- GS cũ trả outer `0x000A` dài 155 byte cho `146201`, nhưng không phát outer `0x0561`. Đây là khác biệt trực tiếp với Job14 đã render EF thành công bằng `0x00C0/0x000A`, sau đó `0x0561`.
- `datas/EFFECT/fxIndex.txt` có đủ `140101..146202`; file AMD cho `146201` (`BMCK0341.amd`) và `146202` (`BMCK0342.amd`) đều tồn tại.
- Vì dialect phụ thuộc phiên bản client V25, không phụ thuộc job, không được ánh xạ Job1 sang Job14 hoặc đổi PID.

## Thay đổi nguồn

- `Players.IsV25CombatSession()` chỉ kiểm tra kết nối V25.
- Mọi job trên V25 dùng `C0/000A` cho attack confirmation và `0x0561` cho effect confirmation; V24 giữ nguyên outer packet legacy.
- Gói `0x0561` giữ nguyên `skillPid` và `effectId` lấy từ catalog/cast hiện tại. Test byte xác nhận Job1 giữ `skillPid=146201`, `effectId=341`.
- AOE của V25 đi qua serializer single-target đã được chứng minh cho từng target thay vì legacy `0x002F`. Chính sách chọn số target riêng của Job14 vẫn giữ nguyên và không lan sang job khác.

## Xác minh

- `Test-V25Job14CombatWire.ps1`: PASS, bao gồm contract all-job và Job1 PID/effect preservation.
- `Test-V25Job14AreaSkillPolicy.ps1`: PASS.
- `Test-V25Job14RankWireSlots.ps1`: PASS.
- Targeted `git diff --check`: PASS.
- VS2022 Community MSBuild Debug: PASS, 0 errors; legacy warnings only.
- Deployed SHA256: `2588E22AD041270E06BC72AF820A172BB9163C29D6C6F730192ED2FABC1E8A93`.
- Runtime GS PID `30180`, visible/Responding, listeners `1991/9001/9911`; LS PID `22508`, connection `1445` established.

## Chưa được phép gọi là gameplay PASS

- Cần đăng nhập Job14 và xác nhận `7000601/7000602` hiển thị rank từ wire slots `19/20` bằng capture mới.
- Cần cast `146201` (và ít nhất một skill thường Job1) để thấy marker `V25COMBAT_WIRE` cho cả `phase=000A` và `phase=0561`, đồng thời xác nhận EF thực tế trên client.
- Giữ thay đổi chưa commit cho tới khi có hai bằng chứng UI/runtime trên.
