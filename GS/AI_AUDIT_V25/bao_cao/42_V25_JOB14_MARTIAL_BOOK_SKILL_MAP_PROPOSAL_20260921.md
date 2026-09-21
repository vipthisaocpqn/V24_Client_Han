# 42 v2 — Map sách võ Job14 → skill (khớp số, chờ duyệt, chưa đụng DB/code)

Ngày: 2026-09-21 (v2 thay thế v1 suy theo tên). Nguồn: `TBL_XWWL_KONGFU`
(level/jobLevel/ZX), YBi武功 decode, `MUGONG/` icons.

## Phát hiện quyết định

Skill thăng thiên job 4 đi theo **triple mỗi cấp**: 2 skill cùng phe
(`43xxxx` = ZX 1 chính, `44xxxx` = ZX 2 tà). Cấp sách khớp tuyệt đối
cấp skill, rank sách (TT1..7) khớp `FLD_JOBLEVEL` (6..12):

| Sách | Lv | Rank | Skill chính | Skill tà | Bằng chứng |
|---|---|---|---|---|---|
| 2211 Đằng Thiên | 65 | 3 | 7000405 (jl3/lv65) | — (1 skill) | level-exact |
| 2212 Bão Phong-Phá | 90 | 4 | 7000406 (jl4/lv90) | — | level-exact |
| 2213 Bão Phong-Cường | 100 | 5 | 7000407 (jl5/lv100) | — | level-exact |
| 2214 Thiên Ma Huyết | 115 | 6 | 7000601 (jl6/lv115) | 7000602 (jl6/lv115) | level-exact; 2 ứng viên (tên không khớp hẳn, 7000600 đúng tên nhưng chưa có row DB) |
| 2215 Sát Nhất | 110 | 6 | **?** (không có triple lv110) | **?** | thiếu: ứng viên 7000100 (YBi "Đệ Nhất Quyết", chưa row DB) |
| 2216 Sát Nhị | 120 | 7 | 430201/430202 (jl7/lv120) | 440201/440202 | level+rank+faction khớp |
| 2217 Sát Tam | 130 | 8 | 430301/430302 | 440301/440302 | như trên |
| 2218 Tỏa | 140 | 9 | 430401/430402 | 440401/440402 | như trên |
| 2219 Thâm | 150 | 10 | 430501/430502 | 440501/440502 | như trên |
| 2220 Vũ | 160 | 11 | 436101/436102 | 446101/446102 | như trên |
| 2221 Hồn | 170 | 12 | 436201/436202 | 446201/446202 | như trên |

Tất cả PID trên đều có entry YBi武功 + icon MUGONG. Đã kiểm tra từng cái.

## Điểm phải quyết (không đoán thay)

1. Sách 2214: giữ `7000601` (có row, đúng cấp) hay tạo row native `7000600`
   (đúng tên, phải dựng stat)? Đề xuất: giữ 7000601, ghi nợ 7000600.
2. Sách 2215: không có triple lv110 — tạo row native cho `7000100`
   (lấy stat khung từ 7000405: jl6, lv110) hay tái dùng skill khác?
3. Sách 2216–2221: mỗi sách 1 PID nhưng skill chia 2 phe → handler
   `TryUseV25MartialBook` **phải rẽ nhánh theo `Player_ZX`** (43 chính /
   44 tà). Trong mỗi phe còn 2 PID (VD 430201 vs 430202): cần thêm 1 chữ
   nữa để chọn (xem `FLD_武功类型`/mô tả YBi ở vòng sau).
4. Native thuần (`FLD_JOB=14`) hay tái dùng row job 4: các row trên đều
   là job 4. Nếu muốn native, INSERT bản sao `FLD_JOB=14` + sửa lookup
   thử 14 trước. Nếu chấp nhận tái dùng, chỉ sửa map + rẽ ZX.

## Việc sau duyệt

1. Chốt 3 điểm trên.
2. INSERT row thiếu (nếu đi native) / sửa map + rẽ ZX (nếu tái dùng).
3. Bổ icon nếu PID mới thiếu (hiện đủ).
4. Test từng rank: dùng sách → học → đánh → relog.

## Runtime correction — khí công cơ bản Job14 (2026-09-21 19:47)

Phiên local mới không phát `0x0043`; mọi lần bấm đều phát `0x0045` với
PID `7000101`, sau đó bị từ chối vì `TBL_XWWL_KONGFU` chưa có row này.
Đồng thời `V25JOB14_SKILL_STATE` chứng minh GS đang gửi sai bộ khí công
Job4 (`40,41,42,44,45,48,184,46,47,43,49,140`) dù nhân vật còn 324
điểm khí công.

Đã đối chiếu 8 bản ghi remote `C0/006B` và bảng YBi class 23. Cả hai
nguồn độc lập cùng chứng minh thứ tự 12 khí công cơ bản Job14 là:

```text
470,471,472,473,474,194,475,476,477,478,479,480
```

Đã sửa V25-only:

- `PlayersBes.得到气功ID()` trả đúng dãy class 23 cho Job14.
- Handler `0x0043` công nhận các ID native này là khí công cơ bản.
- Không đổi V24, không chèn hệ số suy đoán vào DB; nhánh hiệu ứng hiện
  vẫn dùng công thức tương thích cũ cho tới khi từng hiệu ứng được phục dựng.

Build canonical PASS: 0 lỗi, 134 cảnh báo legacy; SHA256
`849AAD56D71EE76733A681C6BE3A523BD93025C5FD7FBAC6217DFAD92E37287D`.
GS PID `44328`, LS PID `50796`. Cần relog để client nhận status mới rồi
bấm đúng một dấu cộng; tiêu chí PASS là log có `V25QIGONG_RX`,
`V25QIGONG_APPLY`, `V25QIGONG_TX` và điểm giảm sau relog.

### Runtime PASS 19:57

Người dùng đã xác nhận cộng được khí công cơ bản. Log GS chứng minh đầy đủ:

- Client phát `0x0043` cho các PID native `470`, `471`, `478`.
- GS ghi `V25QIGONG_APPLY|kind=base`, trả `C0/0044` qua
  `V25QIGONG_TX`.
- Điểm còn lại giảm liên tục từ 299 xuống 285; PID 470 tăng tới 20,
  PID 471 tăng tới 7 và PID 478 tăng tới 3.
- `V25JOB14_SKILL_STATE` sau mỗi lần cộng giữ đúng dãy class 23.

Kết luận: contract **khí công cơ bản Job14 V25 đã PASS runtime**. Khí công
học bằng sách và phản khí công chưa được đánh dấu PASS vì chưa có item/bản
ghi học để test. Phần võ công native `7000101` vẫn là blocker kế tiếp do
thiếu row `TBL_XWWL_KONGFU`.

## Công thức row DB để client đọc được skill (đã xác minh)

Chuỗi đọc của client: `VoCongMoi[wtype,index]` → packet trạng thái
(`[0,32)/[1,28)/[2,15]`, skill thăng thiên qua replay `0212`) →
client tra định nghĩa YBi武功 + icon `MUGONG/<pid>.d2s` theo PID.

- Ô slot = (col15 `武功类型`, `FLD_INDEX`): base dùng type 0/1/2,
  thăng thiên dùng **type 3**; `INDEX=-1` nghĩa là thụ động/không ô
  (VD 750100, 320700). Row native phải mirror đúng `(wtype,index)`
  của counterpart: jl7 → (3,4)/(3,5); jl11 → (3,16)/(3,17);
  jl6 → (3,18)/(3,19); base 7000405-407 → (0,11/12/13).
- Cột bắt buộc: `FLD_PID` mới (client phải có entry + icon),
  `FLD_JOB=14`, `FLD_ZX` (0 chung / 1 chính / 2 tà — sách 1 PID nên
  handler rẽ theo `Player_Zx`), `FLD_JOBLEVEL` + `FLD_LEVEL` khớp sách,
  các cột combat clone từ counterpart gần nhất
  (AT/MP/NEEDEXP/`1290;1350;...` damage theo cấp/TIME/CDTIME/max cấp).
- Ví dụ mẫu đã đo: `7000406` = (job4, jl4, lv90, zx0, wtype0, idx12),
  `430201` = (job4, jl7, lv120, zx1, wtype3, idx4),
  `750101` = (job14, jl1, lv15, zx0, wtype0, idx1).
