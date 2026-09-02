# ITEM DATA AUDIT

Ngày kiểm kê: 2026-09-02  
Phạm vi: SQL read-only, không `UPDATE`, `DELETE` hoặc ghi lại dữ liệu.

## Kết quả hiện tại

| Database/table | Tổng dòng | `?` trong tên | `?` trong mô tả | Ý nghĩa |
|---|---:|---:|---:|---|
| `PublicDB.dbo.TBL_XWWL_ITEM` | 12.094 | 5 | 974 | Một phần dữ liệu mô tả đã mất thật |
| `bbg.dbo.ITEMSELL` | 165 | 0 | 1 | Tên shop không mất theo kiểm kê này |

## Cách phân biệt lỗi

1. Nếu SQL trả về ký tự `?` thật, encoder không thể phục hồi ký tự gốc. Cần
   dump sạch hoặc bảng mapping đã được xác nhận bởi chủ dữ liệu.
2. Nếu SQL còn ký tự Chinese nhưng packet có byte `3F`, lỗi nằm ở đường đọc/
   encode packet.
3. Nếu packet còn byte CP936 đúng nhưng client vẫn hiện `����`, lỗi nằm ở
   decoder/render/font của client hoặc ở log viewer; phải lấy capture và log
   cùng một phiên để phân biệt.

## Query kiểm tra read-only

```sql
SELECT COUNT(*) AS TotalRows,
       SUM(CASE WHEN ISNULL(FLD_NAME, '') LIKE '%?%' THEN 1 ELSE 0 END) AS NameQuestion,
       SUM(CASE WHEN ISNULL(FLD_DES, '') LIKE '%?%' THEN 1 ELSE 0 END) AS DescQuestion
FROM PublicDB.dbo.TBL_XWWL_ITEM;

SELECT COUNT(*) AS TotalRows,
       SUM(CASE WHEN ISNULL(FLD_NAME, '') LIKE '%?%' THEN 1 ELSE 0 END) AS NameQuestion,
       SUM(CASE WHEN ISNULL(FLD_DESC, '') LIKE '%?%' THEN 1 ELSE 0 END) AS DescQuestion
FROM bbg.dbo.ITEMSELL;
```

## Không được làm khi chưa có dữ liệu đối chiếu

- Không thay hàng loạt `?` bằng chuỗi đoán.
- Không đổi collation/schema chỉ để hết lỗi hiển thị.
- Không dịch `FLD_NAME` gốc nếu chưa có bảng mapping ID → tên hiển thị.
- Không đánh dấu C06 hoàn thành chỉ vì server build thành công.

## Việc cần để đóng C06

1. Lấy backup/dump sạch của `TBL_XWWL_ITEM` và `ITEMSELL` từ bản client/server
   gốc cùng version.
2. So sánh theo ID (`FLD_PID`/khóa item), không so sánh theo tên.
3. Khôi phục có backup và kiểm tra lại bằng đúng hai query trên.
4. Mở web shop/NPC shop bằng client, capture packet và xác nhận byte text trước
   khi ghi `C06 = PASS`.
