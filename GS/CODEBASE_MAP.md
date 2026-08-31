# CODEBASE MAP — Bản đồ tra cứu mã nguồn server V24 China
Mục đích: **tìm đúng chỗ cần sửa trong vài phút thay vì đọc file hàng nghìn dòng.**
Đối tượng: người mới (hoặc AI) tiếp nhận project.
Cập nhật: 2026-08-30

---

## 0. ĐỌC TRƯỚC KHI LÀM BẤT CỨ GÌ

Bộ 3 tài liệu của project — luôn dùng cả 3:

| File | Vai trò | Khi nào đọc |
|---|---|---|
| `CODEBASE_MAP.md` (file này) | Bản đồ: hệ thống nào ở file/hàm/mảng/bảng nào | Khi cần TÌM chỗ sửa |
| `GM_TOOL_LEDGER.md` | Trạng thái hiện tại + QUY TẮC + **CẤM ĐỔI** + việc tiếp theo | Trước khi SỬA |
| `GM_TOOL_REPORT.md` | Nhật ký từng batch: sửa gì, GIỮ gì và TẠI SAO | Khi cần hiểu quyết định cũ |

**Nguyên tắc số 1: KHÔNG đọc file tuần tự.** `Players.cs` = 2.675 KB / 81.950 dòng.
Luôn đi: **triệu chứng → từ khóa nghiệp vụ → grep → đọc 50 dòng quanh kết quả**.

---

## 1. BẢN ĐỒ FILE (theo kích thước = mức độ quan trọng)

| File | KB | Nội dung |
|---|---|---|
| `Players.cs` | 2.675 | **Lõi nhân vật**: item, kho, chỉ số, kỹ năng, tổ đội, kết hôn, shop, CDK, sự kiện |
| `PlayersBes.cs` | 643 | Lớp cơ sở nhân vật: khai báo mảng kho, tính chỉ số, hiệu ứng trang bị |
| `World.cs` | 506 | **Trạng thái toàn server**: danh sách online, nạp dữ liệu từ DB (`Set*`), map, NPC |
| `TMTool\HPHCreateItem.cs` | 207 | Tool Add Item GM (đã nâng cấp nhiều) |
| `RWSXB.cs` | 173 | Quản lý nhân vật (GM) |
| `Form1.cs` | 143 | UI chính + `WriteLine` (router log) + menu công cụ GM |
| `GMGJ.cs` | 132 | Công cụ GM phiên bản mới |
| `LoaiVatPham.cs` | 126 | **Cấu trúc 1 vật phẩm** (đọc/ghi byte: MAGIC0-4, tỉnh ngộ, khóa...) |
| `NpcClass.cs` | 119 | NPC/quái |
| `SendItem.cs` | 96 | Tool gửi vật phẩm |
| `RxjhClass.cs` | 72 | Hàm dùng chung (IP, chuỗi, tiện ích) |
| `RxjhServer.Network\NetState.cs` | — | **Kết nối client**: nhận/gửi packet, logout, offline |
| `RxjhServer.DbClss\DBA.cs` | — | Truy cập DB (`ExeSqlCommand`, `GetDBToDataTable`) |
| `logo.cs` | — | 26 kênh ghi log ra file |
