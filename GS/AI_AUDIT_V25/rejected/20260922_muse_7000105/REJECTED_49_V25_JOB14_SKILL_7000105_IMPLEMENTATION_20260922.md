# 49 — Triển khai skill `7000105` Huyết Vũ Nguyệt Quang (đánh đơn cận chiến)

Ngày: 2026-09-22. Trạng thái: source/DB/test/build/startup PASS; gameplay PENDING.

## Bằng chứng đầu vào (không đoán)

- YBi client: rec 391, lv15/jl1; mugong 3 cấp (15/1200/MP2/dmg202;
  40/40000/MP5/dmg285; 60/130000/MP10/dmg360); icon MUGONG + `.amd`/`_H`
  đầy đủ; remote `0x0045` học + 12 phát `0x0009` đơn mục tiêu
  (`C0/000A` 141B + `0x0561` 64B mỗi phát) trên quái full HP.
- Behavior 9 KHÔNG phải gate kết liễu cho đòn thường (quái full HP vẫn
  trúng). Triển khai dạng đánh đơn cận chiến bình thường, cho phép boss
  tới khi có bằng chứng ngược. Không ép `FLD_TYPE=9`, không dùng range 200.

## Thay đổi

DB (`migrations/20260922_v25_job14_skill_7000105.sql` + rollback):
`7000105, job=4 (namespace tương thích), lv15/exp1200/jl1, eff=205,
idx=5, wtype=0, atkN=1, dmg 202;285;360, maxlv=3`, timing 1000.
Contract check + marker + readback; count 1379 -> 1380.

GS (`Players.cs`): native catalog + progression (40/40000, 60/130000) +
MP (2/5/10) + 2 wire gate; KHÔNG vào area policy.

Test: `Test-V25Job14NativeMartialCatalog.ps1` mở rộng (7 assert mới);
sửa 1 assert chuỗi 5 PID trong CombatWire; sửa 2 regex CJK hỏng sẵn
trong AreaSkillPolicy (thiếu ngoặc + pattern `?` do mất byte CJK).
Cả 5 suite PASS.

Build VS2022 0 lỗi; GS PID 31584 (binary 11:21:18); startup
`dbRows=1380`; LS 50796.

## Test gameplay bắt buộc (user)

1. Relog Job14; học `7000105` (đủ exp), cộng lên nếu được.
2. Đánh quái: 1 phát đúng 1 mục tiêu, MP 2/5/10.
3. Relog: skill còn. 4. Hồi quy 7000101–7000104 + đánh thường.
Marker: `V25JOB14_SKILL_LEARN_APPLY/PERSIST/COMBAT`, `phase=000A/0561`.
