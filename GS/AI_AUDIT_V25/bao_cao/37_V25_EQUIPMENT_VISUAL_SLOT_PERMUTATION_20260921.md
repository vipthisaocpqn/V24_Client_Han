# V25: đồng bộ slot trang bị nghiệp vụ và slot hiển thị

Ngày: 2026-09-21  
Phạm vi: GS canonical, chỉ nhánh client V25

## Trạng thái trước bản sửa

Người kiểm thử xác nhận:

- item túi chính render: PASS;
- ba biểu tượng event, túi phụ và túi áo choàng: PASS;
- lưu/relog không tạo bản sao item trong túi: PASS;
- vị trí trang bị: FAIL. Có item mặc/tháo không render hoặc đổi sang ô khác sau
  relog; trường hợp rõ nhất là áo xuất hiện tại ô chân.

## Bằng chứng nguyên nhân

DB/runtime giữ áo PID `910304001`, `FLD_RESIDE2=1` đúng ở
`TrangBiDaMacTrongO[0]`. Snapshot `C0/00A0` cũ lại chép slot GS 0 vào record 0
của vùng 40 record. Remote golden trace chứng minh vùng này không bắt đầu từ
slot trang bị 0:

- vũ khí slot canonical 3 nằm ở record riêng tại `body+420`;
- áo choàng ở record 11 của `0x0076` lại nằm ở record 7 của `0x00A0`;
- trang bị mở rộng ở record 30 của `0x0076` lại nằm ở record 26 của `0x00A0`.

Suy ra vùng 40 record của `0x00A0` là thứ tự trang bị sau khi bỏ bốn record
đầu: slot canonical `4..14` phải vào record `0..10`. Bốn slot `0..3` không bị
loại khỏi packet; chúng là bốn record 92 byte đứng trước vùng 40 record, lần
lượt tại `body+144`, `+236`, `+328`, `+420`. Vì code cũ ghi áo slot 0 vào
record 0 tại `body+512` nên client hiểu record đó là slot canonical 4
(chân/giày), đúng với triệu chứng áo xuất hiện ở chân sau relog.

Phiên local 15:35 cung cấp bằng chứng quyết định: DB/runtime có năm món ở các
slot `0,1,3,4,5`, nhưng A0 chỉ báo `nonEmptyRecords=3` và chỉ gửi slot `3,4,5`.
Slot 0 và 1 bị code bỏ hoàn toàn nên client lúc hiện lúc mất. Sau correction,
A0 phải báo năm record không rỗng cho đúng state này.

Ngược lại, các snapshot remote `0x0076` có bộ trang bị đầy đủ chứng minh packet
này giữ nguyên thứ tự semantic: áo=0, tay=1/2, vũ khí=3, chân=4, inner armor=5,
..., áo choàng=11. Vì vậy không được dùng chung ánh xạ `0x00A0` cho `0x0076`.

Ở đường thao tác, inner armor `FLD_RESIDE2=6` được client mặc qua action slot 1
nhưng GS phải lưu ở slot canonical 5. Điều này chứng minh action-slot của UI,
slot runtime/DB và record của từng packet là ba không gian chỉ số khác nhau.

## Bản sửa

1. `PlayersBes.GetV25MainWearA0Record()` định nghĩa riêng layout `0x00A0`:

```text
server 0     -> leading record body+144
server 1     -> leading record body+236
server 2     -> leading record body+328
server 3     -> leading record body+420 (vũ khí)
server 4..14 -> record 0..10 (serverSlot - 4)
server 15    -> record 26
server 17    -> record 27
server 16    -> record 28
server 18    -> record 29
support 0..14 -> record 11..25
gem           -> record 30..35
```

2. `PlayersBes.GetV25MainWearEffectRecord()` định nghĩa riêng layout `0x0076`:

```text
server 0..14 -> record cùng chỉ số
server 15    -> record 30
server 17    -> record 31
server 16    -> record 32
server 18    -> record 33
gem          -> record 34..39
```

3. Cả bản `C0/0076` 42x92 và bootstrap 3072 dùng layout `0x0076` identity;
   không còn áp dụng nhầm phép dịch `-4` của `0x00A0`.
4. Request mặc/tháo giữ lại source/destination slot gốc của client trước khi
   remap sang slot nghiệp vụ. ACK `0x001B` trả lại slot hiển thị gốc, còn thao
   tác runtime và lưu DB tiếp tục dùng slot canonical.
5. Sau một lần mặc thành công, GS ghi nhớ `action slot -> canonical slot` trong
   đúng phiên kết nối. Nếu client tháo ngay item đó bằng action slot cũ, GS tra
   mapping phiên để lấy đúng record canonical; mapping không được dùng để đoán
   toàn bộ bảng slot và bị xóa sau khi tháo.
6. Log mới `V25EQUIP_WIRE_MAP`, `V25ITEM_SLOT_REMAP|phase=equip_session_map`,
   `V25ITEM_SLOT_REMAP|phase=unequip_session_map` và log mở rộng
   `V25ITEM_ACTION|phase=send_change`
   ghi đồng thời `canonical*Slot` và `wire*Slot`.

Không đổi schema DB, không di chuyển blob item và không đổi nhánh V24.

## Build/runtime

- VS2022 MSBuild `Debug|Any CPU`: PASS, 0 lỗi; warning legacy giữ nguyên.
- Binary: `GS/bin/Debug/net461/RxjhServer.exe`.
- SHA-256: `81B97D6B51313E16A9DDEE9D9206EF4E7CAC0E605A5A1941F4C83C1F39A81BAB`.
- GS mới: PID `68856`, `Responding=True`, listeners `1991,9001,9911`.
- LS giữ nguyên: PID `50796`.

## Xác minh runtime cuối ngày 2026-09-21

Người kiểm thử đã thực hiện lại chu kỳ mặc/tháo/relog và xác nhận:

1. Trang bị đang mặc render đúng ô; không còn hiện áo ở ô chân hoặc món lúc
   hiện lúc mất.
2. Vũ khí và các item đã thử vẫn render sau relog.
3. Item chỉ tồn tại ở một container sau relog; không còn bản sao trong túi khi
   item đang mặc.
4. Túi chính, túi event, túi phụ và túi áo choàng/thời trang cùng item bên trong
   đều render đúng trong phiên xác minh cuối.

Trạng thái: **RUNTIME/UI PASS**.

Nguyên nhân cuối cùng không phải một phép hoán vị slot dùng chung. Ba contract
phải được tách riêng:

- `0x00A0`: bốn record đầu ở `body+144/+236/+328/+420`, sau đó vùng 40 record
  bắt đầu tại `body+512`;
- `0x0076`: dùng semantic identity cho main slot `0..14`, cộng mapping riêng
  cho extra/gem;
- `0x001A/0x001B`: dùng action slot của client, nhưng runtime/DB luôn giữ
  canonical slot của GS.

Lỗi cuối trước khi PASS là builder `0x00A0` chỉ ghi record dẫn đầu của vũ khí
(slot 3) và bỏ các slot canonical `0..2`. Bản sửa hiện tại ghi đủ bốn leading
records, chỉ commit action-slot mapping sau một thao tác mặc/swap thành công và
giữ V24 trên đường cũ.

Binary được người kiểm thử xác nhận là bản canonical có SHA-256:
`81B97D6B51313E16A9DDEE9D9206EF4E7CAC0E605A5A1941F4C83C1F39A81BAB`.
