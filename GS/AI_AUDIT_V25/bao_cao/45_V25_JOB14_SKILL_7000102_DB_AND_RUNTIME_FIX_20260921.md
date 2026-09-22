# 45 — V25 Job14: khôi phục skill `7000102` và lỗi không cộng được điểm

Ngày: 2026-09-21

> Bổ sung 2026-09-22: `7000102` là võ công quần công. Hàng DB ban đầu khôi phục theo dạng đánh đơn đã được sửa thành `FLD_TYPE=4`, `FLD_攻击数量=3`; runtime dùng giới hạn theo cấp `3/3/4`. Xem báo cáo 50.

## Triệu chứng

Client V25 hiển thị skill Job14 nhưng khi bấm dấu cộng, GS không cộng điểm.
Log GS ghi rõ:

```text
V25JOB14_SKILL_LEARN_REJECT|phase=lookup|skillPid=7000102|reason=missing_TBL_XWWL_KONGFU_row
```

Đây là lỗi thiếu catalog DB, không phải lỗi nút UI hoặc mất packet.

## Bằng chứng đối chiếu

- `V25_RESOURCE_CFG_ROWS.csv` / `Client/mugong.cfg` có đủ 3 cấp của `7000102`:
  - cấp nhân vật: `15, 25, 35`;
  - luyện: `700, 1500, 10000`;
  - MP: `8, 12, 20`;
  - sát thương: `90, 100, 110`;
  - cấp tối đa: `3`;
  - target max: `3`.
- YBi có PID `7000102`, tên hiển thị `Huyết Vũ Đạn - Bạo`, và client có effect
  `7000102.amd`, `7000102_H.amd`, `7000102_sh.amd`.
- Trước migration, query `TBL_XWWL_KONGFU` không trả dòng `7000102`.
- Sau migration, GS startup ghi `V25JOB14_SKILL_CATALOG|dbRows=1377|missingFamilies=0`.

## Thay đổi

1. Thêm `migrations/20260921_v25_job14_skill_7000102.sql` và rollback tương ứng.
2. Insert có điều kiện, không overwrite row khác hợp đồng:
   - `FLD_JOB=4` là namespace tương thích đã dùng cho Job14;
   - `FLD_EFFERT=202`, `FLD_武功类型=0`, `FLD_INDEX=2`;
   - `FLD_LEVEL=15`, `FLD_NEEDEXP=700`, `FLD_武功最高级别=3`;
   - `FLD_每级危害='90;100;110'`.
3. Mở rộng policy V25 Job14 native martial skill để nhận `7000102`.
4. Thêm progression chính xác từ `mugong.cfg`: L1→L2 cần level 25/1500,
   L2→L3 cần level 35/10000.
5. Thêm MP chính xác: `8/12/20`.

## Xác minh đã thực hiện

- Migration chạy thành công; DB trả:
  `7000102|Huyết Vũ Đạn - Bạo|15|700|4|202|2|0|90;100;110|3`.
- Build canonical `Debug|Any CPU`: PASS, 0 lỗi; chỉ còn cảnh báo legacy.
- GS canonical đã restart với binary mới, PID `55064`:
  `D:\V24 cu\Truyen_ky\V24_China\GS\bin\Debug\net461\RxjhServer.exe`.
- Listener GS đang mở: `1991`, `9001`, `9911`; LS `1303` vẫn mở.

## Còn cần test runtime

1. Đăng nhập Job14, dùng sách/item tương ứng để học `7000102` hoặc bấm dấu cộng
   khi skill đã có trong trạng thái client.
2. Kiểm tra log có `V25JOB14_SKILL_LEARN_APPLY` và `V25JOB14_SKILL_PERSIST`.
3. Relog, xác nhận `FLD_KONGFU` còn PID `7000102` và level.
4. Đánh quái: xác nhận marker combat và MP `8/12/20`.

## Cập nhật runtime cuối ngày 2026-09-22

Các bước học/cộng, lưu, relog và combat của `7000102` đã PASS. Sau khi sửa thêm
contract quần công, log canonical còn xác nhận skill cấp 3 chọn đúng giới hạn 4
mục tiêu và phát `C0/000A` riêng cho bốn entity, sau đó có bốn xác nhận `0x0561`:

```text
10:09:09 V25JOB14_AOE_SELECT ... skillPid=7000102 ... resolvedTargets=4
10:09:09 V25JOB14_AOE_WIRE ... targetCount=4 ... route=C0_000A_per_target
10:09:10-11 V25JOB14_COMBAT_WIRE ... phase=0561 ... target=10323/10322/10372/10373
```

Người dùng đã xác nhận trực tiếp sát thương/hiệu ứng đánh lan hoạt động đúng.
Chi tiết nguyên nhân `FLD_TYPE=0/count=1`, migration `4/3`, policy cấp `3/3/4`
và hai lần runtime lặp lại khác nằm trong báo cáo 50.
