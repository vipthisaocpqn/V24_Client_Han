# V25 Job14 — audit võ công, khí công và phản khí công

Ngày: 2026-09-21  
Phạm vi: `TBL_XWWL_KONGFU`, `TBL_XWWL_SKILL`, `升天气功`, `TBL_XWWL_FZQG`, `TBL_XWWL_Char`, YBi/mugong và loader GS.

## Kết quả đối chiếu dữ liệu

| Nhánh | Bằng chứng hiện tại | Trạng thái |
|---|---|---|
| Võ công Job14 | `mugong.cfg` có 5 family được 11 sách V25 trỏ tới: `7000405`, `7000406`, `7000407`, `7000601`, `7000602`; DB có đủ các family và startup log `missingFamilies=0` | Dữ liệu catalog đủ; chưa chứng minh học → lưu blob → relog |
| Khí công cơ bản | `TBL_XWWL_SKILL` có 12 hàng `FLD_JOB=14`, PID/index/trị số trùng hàng Job4; resolver mới ưu tiên hàng Job14, chỉ fallback Job4 nếu DB cũ thiếu | Có dữ liệu tương thích; công thức Job14 riêng chưa được chứng minh, phần hiệu ứng vẫn giữ nhánh tương thích đã có |
| Khí công thăng thiên V25 | YBi chứng minh 11 skill rawJob=23, item `1000002200..1000002210`, DB có đủ 11 cặp, startup log `missingItems=0`; các cờ nghề cũ 1..13 đều bằng 0 | Dữ liệu đủ; loader relog cũ làm rơi bản ghi Job14 |
| Phản khí công | DB có đủ 27 PID `2001..2027`, GS đã nạp vào `World.反制气功List`; character blob hiện chưa có bản ghi | Catalog dùng chung đủ; Job14/faction và điều kiện rank cần test riêng, chưa tự cấp điểm |

## Lỗi đã sửa trong đợt này

`PlayersBes.读出人物数据()` trước đây dùng chung nhánh `case 4/case 14` và chỉ chấp nhận `人物职业4 == 1`. 11 hàng khí công V25 cố ý để toàn bộ cờ nghề legacy bằng 0, vì nghề client là rawJob 23. Vì vậy:

```text
học sách V25 → NangCapKhiCongThangThien có bản ghi
relog → loader thấy cờ nghề 4 = 0 → bỏ bản ghi
```

Đã thêm nhánh V25-only: Job14 + client V25 + item PID nằm trong đúng `1000002200..1000002210` thì được nạp lại từ `FLD_升天气功`. V24 và các item ngoài dải không đổi. Thêm marker:

```text
V25JOB14_QIGONG|phase=load_blob|itemPid=...|skillPid=...|rawJob=23|source=exact_v25_item_range
```

Ngoài ra, `得到气功ID()` không còn ghi nhận sai là luôn fallback Job4. Resolver mới kiểm tra sự tồn tại của hàng `FLD_JOB=14`: DB hiện tại sẽ ghi `source=exact_job14_rows`; DB legacy không có hàng này mới ghi `source=legacy_job4_fallback`. Resolver võ công vẫn tách riêng và tiếp tục dùng Job4 cho năm family `7000xxx`.

## Build/runtime

- GS cũ đã dừng trước build.
- Rebuild `RxjhServer.sln`: thành công, 0 lỗi; chỉ còn cảnh báo legacy hiện hữu.
- Binary canonical: `GS/bin/Debug/net461/RxjhServer.exe`
- SHA256 sau resolver qigong: `225F971A5036A880F1BA548AC1A0FC22E36E3EACAE1CEB19B55AAD5F2EE3747B`
- GS mới PID `12640`; LS vẫn PID `50796`.
- Startup log xác nhận `KONGFU dbRows=1375 missingFamilies=0` và `qigong dbRows=147 missingItems=0`.

## Chưa kết luận / không tự sửa

1. `bachphongdan` hiện có `FLD_KONGFU=0`, `FLD_升天气功=0`, `FLD_反制气功=0`; đó là character chưa có bản ghi học, không phải bằng chứng DB hỏng.
2. Không đổi `ResolveV25SkillJob(14 → 4)` trong đợt này: DB hiện có hàng Job4/Job14 trùng nhau, còn công thức class23 riêng chưa có bằng chứng runtime đủ.
3. Không chèn lại hàng SQL; các migration trước đã báo `missingBeforeApply=0`.
4. Không sửa thăng chức, `FLD_ZX`, rank hoặc phát điểm phản khí công trong đợt skill/qigong này.

## Test tiếp theo

1. Dùng tool GM thêm **một** sách khí công `1000002200` vào túi Job14, dùng sách, kiểm tra marker `V25JOB14_QIGONG|phase=learn_gate` và item bị trừ đúng một lần.
2. Ghi nhận điểm khí công, relog, kiểm tra marker `phase=load_blob`, `FLD_升天气功` khác 0 và khí công vẫn nằm trong giao diện.
3. Sau khi test pass, lặp một sách võ công `1000002211`; kiểm tra `V25JOB14_MARTIAL_BOOK|phase=learned`, `FLD_KONGFU` và relog.
4. Chỉ khi hai nhánh trên pass mới test phản khí công ở nhân vật đủ rank/điểm; không dùng lệnh thăng chức để tạo điều kiện test.
