# PhoneShop

## Mô Tả Dự Án

Hệ thống quản lý bán hàng điện thoại di động toàn diện, xử lý toàn bộ hoạt động kinh doanh bao gồm quản lý kho hàng, bán buôn/bán lẻ, dịch vụ bảo hành/sửa chữa, xử lý đổi trả và theo dõi chi phí. Bao gồm khả năng báo cáo cho hoạt động đại lý (tồn kho, hàng xuất) và báo cáo toàn công ty (bán hàng theo nhân viên, doanh thu theo kỳ).

## Giá Trị Cốt Lõi

Cho phép quản lý hiệu quả toàn bộ hoạt động bán hàng điện thoại di động từ mua hàng đến dịch vụ sau bán hàng, với báo cáo tài chính rõ ràng phục vụ ra quyết định kinh doanh.

## Yêu Cầu

### Đã Xác Nhận

(Chưa có — cần triển khai để xác nhận)

### Đang Thực Hiện

- [ ] Xác thực người dùng (đăng nhập/đăng xuất, quản lý tài khoản)
- [ ] Quản lý danh mục sản phẩm (điện thoại, phụ kiện)
- [ ] Quản lý nhập hàng (đơn hàng nhà cung cấp, nhập kho)
- [ ] Quản lý bán buôn
- [ ] Quản lý bán lẻ
- [ ] Quản lý dịch vụ bảo hành
- [ ] Quản lý dịch vụ sửa chữa
- [ ] Xử lý đổi trả
- [ ] Theo dõi chi phí phụ
- [ ] Báo cáo đại lý (hàng xuất, mức tồn kho)
- [ ] Báo cáo công ty (nhập/xuất theo sản phẩm, bán theo ngày/nhân viên)
- [ ] Báo cáo doanh thu theo ngày/tháng/năm có khả năng in

### Ngoài Phạm Vi

- Cảnh báo tồn kho thời gian thực — kiểm tra kho thủ công là đủ cho v1
- Chương trình khách hàng thân thiết — thêm trong các giai đoạn tới
- Hỗ trợ đa cửa hàng/kho — chỉ một địa điểm
- Tích hợp cổng thanh toán — chỉ giao dịch tiền mặt/chéque

## Bối Cảnh

- **Dự án hiện có**: ASP.NET Core 9.0 MVC boilerplate đã được tạo tại D:\PhoneShop
- **Ngôn ngữ**: Tài liệu yêu cầu kinh doanh tiếng Việt đã cung cấp
- **Phạm vi**: Quản lý cửa hàng đơn, hướng đến doanh nghiệp bán lẻ điện thoại vừa và nhỏ tại Việt Nam

## Ràng Buộc

- **Tech Stack**: C#, ASP.NET Core 9.0, SQL Server, Crystal Report
- **Cơ sở dữ liệu**: SQL Server theo yêu cầu đề tài
- **Báo cáo**: Crystal Report cho tất cả thiết kế báo cáo

## Quyết Định Quan Trọng

| Quyết định | Lý do | Kết quả |
|------------|-------|---------|
| ASP.NET Core 9.0 MVC | Boilerplate hiện có, hỗ trợ các tính năng cần thiết | — Đang chờ |
| SQL Server | Theo yêu cầu đề tài | — Đang chờ |
| Crystal Report | Cho sinh báo cáo | — Đang chờ |

---
*Cập nhật lần cuối: 26-03-2026 sau khởi tạo*
