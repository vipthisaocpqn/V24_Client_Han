# LỆNH NHÂN VẬT — ALIAS TIẾNG VIỆT

Ngày cập nhật: 2026-09-02  
Mục tiêu: người chơi nhập lệnh Việt không dấu; server chuyển về command nội bộ
cũ để giữ nguyên logic, database và tương thích với lệnh Trung Quốc.

## Cách hoạt động

- Alias được chuẩn hóa tại `RxjhServer/Players.cs`, hàm
  `NormalizeVietnameseCommandAlias` trước khi chạy `ParseCommand`.
- Tham số được chuẩn hóa tại `NormalizeVietnameseCommandArguments`.
- Lệnh Trung Quốc cũ vẫn hoạt động; không đổi giá trị command trong database hay
  các key cấu hình `World.Lenh...`.
- Tên nhân vật/map/item không được dùng làm command mới nếu chưa có mapping ID
  rõ ràng. Map dùng `MapAliases.ini`.

## Alias đã thêm

| Lệnh Việt không dấu | Chức năng | Tham số Việt | Trạng thái |
|---|---|---|---|
| `!giup` | Hiện trợ giúp | — | Đã build, chưa test runtime |
| `!thongtin` | Xem thuộc tính nhân vật | — | Đã build, chưa test runtime |
| `!trangthai` | Xem trạng thái nhân vật | — | Đã build, chưa test runtime |
| `!chuyenmap` | Dịch chuyển map | tên/alias trong `MapAliases.ini` | Đã có alias map, chưa test lệnh |
| `!nhay` | Nhảy | — | Đã build, chưa test runtime |
| `!cui` | Cúi | — | Đã build, chưa test runtime |
| `!gapnguoi` | Gập người | — | Đã build, chưa test runtime |
| `!truysat` | Truy sát | tên nhân vật | Chức năng cấu hình, chưa test |
| `!phucthu` | Phục thù | — | Đã build, chưa test runtime |
| `!chuyensinh` | Chuyển sinh | — | Chức năng cấu hình, chưa test |
| `!chuyennghe` | Chuyển nghề | tên nghề Việt | Đã đổi tham số, chưa test |
| `!doigioitinh` | Đổi giới tính | — | Chức năng cấu hình, chưa test |
| `!chuyenchinhta` | Đổi chính/tà | — | Chức năng cấu hình, chưa test |
| `!diemdanh` | Điểm danh | — | Đã build, chưa test runtime |
| `!phucloi` | Nhận phúc lợi | — | Chức năng cấu hình, chưa test |
| `!nhanlotphi` | Nhận lộ phí | — | Chức năng cấu hình, chưa test |
| `!xemmatma` | Xem mã an toàn | thông tin xác thực theo logic cũ | Chưa test |
| `!doimatma` | Đổi mã an toàn | mã mới | Chưa test |
| `!xoanhiemvu` | Xóa nhiệm vụ | — | Có ghi DB, phải test riêng |
| `!xoahieudanhvo` | Xóa danh hiệu võ huân | — | Có thay đổi trạng thái, phải test |
| `!xoadanhhieudauthan` | Xóa danh hiệu đấu thần | — | Có thay đổi trạng thái, phải test |
| `!doivohoangbi` | Đổi võ hoàng bối | số lượng | Có trừ tài nguyên, phải test |
| `!giaidongtatca` | Giải đóng toàn bộ | — | Có thay đổi item, phải test |
| `!giaidong` | Giải đóng cho nhân vật | tên nhân vật | Có thay đổi item, phải test |
| `!xembietthu` | Xem biệt thự | — | Chưa test |
| `!moivaobietthu` | Mời vào biệt thự | tên nhân vật | Chưa test |
| `!cuahangnguyenbao` | Mở shop Nguyên Bảo | — | Chưa test |
| `!cuahangvang` | Mở shop tiền vàng | — | Chưa test |
| `!batautoanthuoc` / `!tatautoanthuoc` | Bật/tắt auto ăn thuốc | — | Chưa test |
| `!batkhingcong` / `!tatkhingcong` | Bật/tắt auto khinh công | — | Chưa test |
| `!batautogoipet` / `!tatautogoipet` | Bật/tắt tự gọi pet | — | Chưa test |
| `!batbaopk` / `!tatbaopk` | Bật/tắt báo PK | — | Chưa test |
| `!batbaorotdo` / `!tatbaorotdo` | Bật/tắt báo rơi đồ | — | Chưa test |
| `!batbaomo` / `!tatbaomo` | Bật/tắt báo mở hộp | — | Chưa test |
| `!xoaphu` | Xóa phù | — | Có thay đổi trạng thái, phải test |
| `!xoathuoc` | Xóa thuốc | — | Có thay đổi trạng thái, phải test |
| `!xoatien` | Xóa tiền | — | Có xóa tài nguyên, không tự chạy |
| `!tukhoacuuthan` | Tự cứu kẹt tài khoản | — | Chưa test |
| `!lyhon` | Ly hôn | — | Có ghi DB/đăng xuất, không tự chạy |
| `!chedoantoan` / `!thoatchedoantoan` | Bật/tắt chế độ an toàn | — | Chưa test |
| `!datcuoc` | Đặt cược | `le` hoặc `chan` | Đã đổi tham số, chưa test |
| `!phathongbao` | Phát lì xì | số tiền, số gói | Có trừ tài nguyên, không tự chạy |
| `!nhanphongbao` | Nhận lì xì | — | Chưa test |
| `!thuhoitem` | Thu hồi vật phẩm | theo logic cũ | Chưa test |
| `!tanghoachominh` | Tặng hoa cho bản thân | — | Chưa test |
| `!doikenh` | Đổi kênh | `1..20` hoặc `kenh1..kenh20` | Đã đổi tham số, chưa test |
| `!suho` | Sư tử hống/kênh chat | nội dung | Chưa test |
| `!oantuti` | Oẳn tù tì | `keo`, `bua`, `bao`, số tiền | Đã đổi tham số, chưa test |
| `!phuhon` | Phụ hồn | theo logic cũ | Chưa test |
| `!xoavukhihero` | Xóa vũ khí hero | — | Có thay đổi item, không tự chạy |
| `!xoaitem` | Xóa vật phẩm theo ô | số ô | Có xóa item, không tự chạy |

## Tên nghề dùng với `!chuyennghe`

`daokhach`, `kiemkhach`, `thuongkhach`, `cungthu`, `daiphu`, `satthu`,
`camsu`, `hanphiquan`, `damhoalinh`, `quyensu`, `maulieu`, `lophonglang`,
`donglangthannu`.

## Quy tắc test

1. Chỉ test lệnh đọc trước: `!giup`, `!thongtin`, `!trangthai`.
2. Mỗi lần chỉ gửi một lệnh, lưu raw capture và log GS.
3. Lệnh có `xoa`, `doi`, `lyhon`, `phat`, `cuoc` không được tự chạy trong smoke
   test vì có thể thay đổi item, tiền hoặc dữ liệu nhân vật.
4. Chỉ đánh dấu PASS sau khi thấy cả log nhận lệnh và kết quả đúng trong client.
