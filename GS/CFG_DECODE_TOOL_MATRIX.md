# CFG Decode Tool Matrix

Ngày kiểm tra: 2026-09-05

Mục tiêu: tránh dùng nhầm tool giải mã cho Client V24, patch 2081 và full Client V25.

| Tool | Đúng phạm vi | Đã chạy | Kết quả | Giới hạn |
|---|---|---:|---|---|
| `GS/ybi_tool.py` | YBi-family: YBi, YBdrop, SetItem | Có | Decode/encode round-trip đã xác minh | Không giải `resource*.cfg`/`resource_mob.cfg` |
| `GS/decode_2081.py` | Patch 2081 overlay cũ | Có | Chạy được; với file patch cũ trả 1 item theo hard-code 852 | **Không dùng cho full V25 HKF_V25_2**, vì full V25 dùng stride item 876 |
| `GS/kungfu_2081.py` | Scan vùng YBi 2081 đã decode | Có | Trích tên CP949 | Scan heuristic, bắt lẫn record không phải KONGFU; phải lọc DB/section |
| `GS/classify_cfg.py` | Phân loại 59 cfg V24 bằng header/thử 4KB | Có | Nhận diện YBi/XML/resource-enc | Chỉ phân loại, không phải decoder resource |
| `GS/v25_audit.py` | Decode YBi V24/V25 đã chuẩn bị + diff PID | Có | V25 stride 876, item/KONGFU/SKILL diff | Scan skill còn cần lọc metadata |
| `tools/resource_delta_audit.py` | Hash/header resource V24/V25 | Có | Ghi delta/hash | Không giải mã resource |
| `tools/v25_uplift_audit.py` | Audit read-only tổng hợp | Có | DB/schema/source/hash/inventory | YBi count phải đọc decoded companion |

## Kết quả áp dụng thực tế

1. **YBi V24:** dùng `GS/ybi_tool.py`, stride 852.
2. **YBi full V25 (`D:\HKV25\HKF_V25_2\Client\YBi.cfg`):** dùng `GS/ybi_tool.py` để decode, sau đó parser V25 stride 876 trong `tools/v25_audit.py`.
3. **YBi patch 2081 cũ:** `GS/decode_2081.py` vẫn dùng được, nhưng chỉ khi source đúng overlay cũ và phải ghi rõ stride 852.
4. **resource_pet/resource_soulpet/resource_weapon/resource_mob:** hiện chỉ có phân loại/hash; các thử nghiệm YbiDecrypt trước đây không tạo plaintext hợp lệ. Cần reverse routine đọc resource trong executable trước khi chỉnh.
5. **Không dùng `kungfu_2081.py` làm migration generator:** output của nó là candidate names, không phải DB rows hoàn chỉnh.
6. **`ybi_type2.cfg` V25:** `ybi_tool.py` giải mã và encode round-trip 100%; bản V25 có decoded header PID/count `0x2633` (9779) và item stride 852. Client V24 executable có tham chiếu `ybi_type2`, nhưng V24 không có file type2 tương ứng trong inventory. Audit PID đã tìm 3.306 PID duy nhất, trong đó 735 chưa có trong `PublicDB.TBL_XWWL_ITEM`; phần lớn thuộc nhóm 169/269xxxx. Chưa copy/INSERT tự động vì có thể là variant/event/resource-only.

## Quy tắc trước khi commit migration

- Xác định đúng client/source file.
- Xác định layout/stride/header.
- Decode trên bản sao, giữ hash nguồn.
- Đối chiếu PID với DB và asset.
- Có rollback SQL.
- Chạy dry-run transaction.
- Chỉ sau đó mới apply staging/production.
