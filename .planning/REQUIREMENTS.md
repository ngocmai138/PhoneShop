# Yêu Cầu: PhoneShop

**Định nghĩa:** 26-03-2026
**Giá trị cốt lõi:** Cho phép quản lý hiệu quả toàn bộ hoạt động bán hàng điện thoại di động từ mua hàng đến dịch vụ sau bán hàng, với báo cáo tài chính rõ ràng phục vụ ra quyết định kinh doanh.

## Yêu Cầu v1

### Xác Thực

- [ ] **AUTH-01**: Người dùng có thể đăng nhập bằng tên đăng nhập/mật khẩu
- [ ] **AUTH-02**: Người dùng có thể đăng xuất từ bất kỳ trang nào
- [ ] **AUTH-03**: Phiên người dùng được duy trì khi làm mới trình duyệt
- [ ] **AUTH-04**: Quản lý tài khoản người dùng (tạo, sửa, xóa người dùng)

### Danh Mục Sản Phẩm

- [ ] **PROD-01**: Người dùng có thể thêm sản phẩm (điện thoại, phụ kiện)
- [ ] **PROD-02**: Người dùng có thể chỉnh sửa thông tin sản phẩm
- [ ] **PROD-03**: Người dùng có thể xem danh sách sản phẩm với tìm kiếm/lọc
- [ ] **PROD-04**: Người dùng có thể đặt giá sản phẩm (giá mua, giá bán)
- [ ] **PROD-05**: Theo dõi IMEI cho điện thoại (số serial duy nhất cho mỗi thiết bị)

### Quản Lý Nhập Hàng

- [ ] **IMPT-01**: Người dùng có thể tạo đơn nhập hàng từ nhà cung cấp
- [ ] **IMPT-02**: Người dùng có thể thêm serial IMEI vào đơn nhập hàng
- [ ] **IMPT-03**: Người dùng có thể xem lịch sử nhập hàng
- [ ] **IMPT-04**: Nhập hàng tự động tăng tồn kho

### Kho Hàng

- [ ] **INV-01**: Người dùng có thể xem mức tồn kho hiện tại
- [ ] **INV-02**: Người dùng có thể xem tồn kho theo sản phẩm
- [ ] **INV-03**: Người dùng có thể xem trạng thái IMEI/serial (khả dụng, đã bán, bảo hành)
- [ ] **INV-04**: Hệ thống ngăn chặn trùng lặp IMEI
- [ ] **INV-05**: Nhật ký kiểm toán cho tất cả chuyển động kho hàng

### Bán Buôn

- [ ] **WSAL-01**: Người dùng có thể tạo đơn hàng bán buôn
- [ ] **WSAL-02**: Người dùng có thể tìm kiếm sản phẩm và thêm vào đơn bán buôn
- [ ] **WSAL-03**: Áp dụng giá bán buôn dựa trên các bậc số lượng
- [ ] **WSAL-04**: Tồn kho được trừ nguyên tử khi xác nhận đơn bán buôn
- [ ] **WSAL-05**: Người dùng có thể in/xuất hóa đơn bán buôn

### Bán Lẻ

- [ ] **RSAL-01**: Người dùng có thể tạo giao dịch bán lẻ (POS)
- [ ] **RSAL-02**: Người dùng có thể quét/tìm kiếm sản phẩm để bán lẻ
- [ ] **RSAL-03**: Người dùng có thể gán IMEI cho đơn bán lẻ (cho điện thoại)
- [ ] **RSAL-04**: Hóa đơn được tạo cho giao dịch bán lẻ
- [ ] **RSAL-05**: Giao dịch bán lẻ cập nhật kho nguyên tử
- [ ] **RSAL-06**: Người dùng có thể xử lý thanh toán tiền mặt

### Đổi Trả

- [ ] **RTN-01**: Người dùng có thể xử lý đổi trả sản phẩm
- [ ] **RTN-02**: Lý do đổi trả được ghi nhận và theo dõi
- [ ] **RTN-03**: Sản phẩm đổi trả được khôi phục vào kho
- [ ] **RTN-04**: Người dùng có thể xem lịch sử đổi trả

### Chi Phí Phụ

- [ ] **COST-01**: Người dùng có thể ghi nhận chi phí phụ (tiền thuê, điện nước, v.v.)
- [ ] **COST-02**: Chi phí được phân loại để báo cáo
- [ ] **COST-03**: Người dùng có thể xem lịch sử chi phí

### Báo Cáo Đại Lý

- [ ] **ARPT-01**: Người dùng có thể xem báo cáo hàng xuất
- [ ] **ARPT-02**: Người dùng có thể xem báo cáo tình trạng tồn kho
- [ ] **ARPT-03**: Báo cáo có thể được in

### Báo Cáo Công Ty

- [ ] **CRPT-01**: Người dùng có thể xem báo cáo nhập/xuất theo sản phẩm
- [ ] **CRPT-02**: Người dùng có thể xem báo cáo bán hàng theo ngày
- [ ] **CRPT-03**: Người dùng có thể xem báo cáo bán hàng theo nhân viên
- [ ] **CRPT-04**: Người dùng có thể xem báo cáo doanh thu theo ngày
- [ ] **CRPT-05**: Người dùng có thể xem báo cáo doanh thu theo tháng
- [ ] **CRPT-06**: Người dùng có thể xem báo cáo doanh thu theo năm
- [ ] **CRPT-07**: Báo cáo có thể được in

## Yêu Cầu v2

### Bảo Hành & Dịch Vụ

- **WARR-01**: Người dùng có thể tạo yêu cầu bảo hành
- **WARR-02**: Người dùng có thể theo dõi trạng thái bảo hành
- **WARR-03**: Người dùng có thể quản lý đơn sửa chữa
- **WARR-04**: Yêu cầu bảo hành được liên kết với đơn bán ban đầu (qua IMEI)

### Quản Lý Khách Hàng

- **CUST-01**: Người dùng có thể quản lý cơ sở dữ liệu khách hàng
- **CUST-02**: Lịch sử mua hàng của khách hàng được theo dõi
- **CUST-03**: Thông tin liên hệ khách hàng được lưu trữ

### Quản Lý Nhân Viên

- **EMPM-01**: Người dùng có thể quản lý hồ sơ nhân viên
- **EMPM-02**: Theo dõi hoa hồng nhân viên
- **EMPM-03**: Gán doanh số cho nhân viên

### Tuân Thủ Hóa Đơn Điện Tử

- **EINV-01**: Tích hợp với cơ quan thuế Việt Nam (Tổng cục Thuế)
- **EINV-02**: Truyền hóa đơn điện tử theo thời gian thực
- **EINV-03**: Xác thực và theo dõi trạng thái hóa đơn điện tử

## Ngoài Phạm Vi

| Tính năng | Lý do |
|-----------|-------|
| Hỗ trợ đa cửa hàng/kho | Một địa điểm theo yêu cầu |
| Tích hợp cổng thanh toán | Chỉ giao dịch tiền mặt cho v1 |
| Cửa hàng trực tuyến/thương mại điện tử | Tập trung cửa hàng bán lẻ thực |
| Ứng dụng di động | Giao diện web là đủ |
| Cảnh báo tồn kho thời gian thực | Kiểm tra kho thủ công cho v1 |
| Chương trình khách hàng thân thiết | Thêm trong các giai đoạn tới |

## Truy Vết

| Yêu cầu | Giai đoạn | Trạng thái |
|----------|-----------|-------------|
| AUTH-01 | Giai đoạn 1 | Đang chờ |
| AUTH-02 | Giai đoạn 1 | Đang chờ |
| AUTH-03 | Giai đoạn 1 | Đang chờ |
| AUTH-04 | Giai đoạn 1 | Đang chờ |
| PROD-01 | Giai đoạn 2 | Đang chờ |
| PROD-02 | Giai đoạn 2 | Đang chờ |
| PROD-03 | Giai đoạn 2 | Đang chờ |
| PROD-04 | Giai đoạn 2 | Đang chờ |
| PROD-05 | Giai đoạn 2 | Đang chờ |
| IMPT-01 | Giai đoạn 2 | Đang chờ |
| IMPT-02 | Giai đoạn 2 | Đang chờ |
| IMPT-03 | Giai đoạn 2 | Đang chờ |
| IMPT-04 | Giai đoạn 2 | Đang chờ |
| INV-01 | Giai đoạn 2 | Đang chờ |
| INV-02 | Giai đoạn 2 | Đang chờ |
| INV-03 | Giai đoạn 2 | Đang chờ |
| INV-04 | Giai đoạn 2 | Đang chờ |
| INV-05 | Giai đoạn 2 | Đang chờ |
| WSAL-01 | Giai đoạn 3 | ✅ Hoàn thành |
| WSAL-02 | Giai đoạn 3 | ✅ Hoàn thành |
| WSAL-03 | Giai đoạn 3 | ✅ Hoàn thành |
| WSAL-04 | Giai đoạn 3 | ✅ Hoàn thành |
| WSAL-05 | Giai đoạn 3 | ✅ Hoàn thành |
| RSAL-01 | Giai đoạn 3 | ✅ Hoàn thành |
| RSAL-02 | Giai đoạn 3 | ✅ Hoàn thành |
| RSAL-03 | Giai đoạn 3 | ✅ Hoàn thành |
| RSAL-04 | Giai đoạn 3 | ✅ Hoàn thành |
| RSAL-05 | Giai đoạn 3 | ✅ Hoàn thành |
| RSAL-06 | Giai đoạn 3 | ✅ Hoàn thành |
| RTN-01 | Giai đoạn 3 | ✅ Hoàn thành |
| RTN-02 | Giai đoạn 3 | ✅ Hoàn thành |
| RTN-03 | Giai đoạn 3 | ✅ Hoàn thành |
| RTN-04 | Giai đoạn 3 | ✅ Hoàn thành |
| COST-01 | Giai đoạn 4 | Đang chờ |
| COST-02 | Giai đoạn 4 | Đang chờ |
| COST-03 | Giai đoạn 4 | Đang chờ |
| ARPT-01 | Giai đoạn 4 | Đang chờ |
| ARPT-02 | Giai đoạn 4 | Đang chờ |
| ARPT-03 | Giai đoạn 4 | Đang chờ |
| CRPT-01 | Giai đoạn 4 | Đang chờ |
| CRPT-02 | Giai đoạn 4 | Đang chờ |
| CRPT-03 | Giai đoạn 4 | Đang chờ |
| CRPT-04 | Giai đoạn 4 | Đang chờ |
| CRPT-05 | Giai đoạn 4 | Đang chờ |
| CRPT-06 | Giai đoạn 4 | Đang chờ |
| CRPT-07 | Giai đoạn 4 | Đang chờ |

**Phạm vi:**
- Yêu cầu v1: 41 tổng cộng
- Ánh xạ đến giai đoạn: 41
- Chưa ánh xạ: 0 ✓

---
*Yêu cầu định nghĩa: 26-03-2026*
*Cập nhật lần cuối: 26-03-2026 sau tổng hợp nghiên cứu*
