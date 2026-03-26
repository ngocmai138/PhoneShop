# Nghiên Cứu Tính Năng

**Lĩnh vực:** Hệ Thống POS Bán Lẻ Điện Thoại Di Động + Quản Lý Kho + Báo Cáo
**Nghiên cứu:** 26-03-2026
**Độ tin cậy:** TRUNG BÌNH

> **Ghi chú nghiên cứu:** Thông tin được tổng hợp từ phân tích thị trường POS Việt Nam (iBOS, PosApp, KiotViet, Viindoo), hệ thống POS chuyên về điện thoại (Cellivo, cellSmart POS, RepairDesk, GoFinicky MobileShop POS), và tiêu chuẩn tính năng POS toàn cầu. Các hiểu biết cụ thể thị trường Việt Nam đã được xác minh qua nhiều nguồn.

---

## Bức Tranh Tính Năng

### Tiêu Chuẩn Cơ Bản (Người Dùng Mong Đợi)

Tính năng người dùng giả định tồn tại. Thiếu những thứ này = sản phẩm cảm thấy không đầy đủ hoặc không sử dụng được cho bán lẻ điện thoại Việt Nam.

| Tính năng | Tại sao Mong đợi | Độ phức tạp | Ghi chú |
|-----------|-------------------|--------------|---------|
| **Xác thực người dùng** | Kiểm soát truy cập an toàn, trách nhiệm nhân viên | THẤP | Đăng nhập/đăng xuất, quản lý mật khẩu, truy cập dựa trên vai trò. Quan trọng cho theo dõi hành động nhân viên và ngăn gian lận. |
| **Quản lý danh mục sản phẩm** | Cốt lõi cho mọi hoạt động | TRUNG BÌNH | Hỗ trợ điện thoại (theo dõi IMEI) và phụ kiện (theo dõi số lượng). Thuộc tính: tên, thương hiệu, model, màu, bộ nhớ, RAM, nhà cung cấp, giá vốn, giá bán. |
| **Quản lý nhập hàng/mua hàng** | Bổ sung kho | TRUNG BÌNH | Ghi đơn nhà cung cấp, nhập kho. Gán số IMEI cho đơn mua. Theo dõi chi phí đến (vận chuyển, thuế). |
| **Bán lẻ** | Loại giao dịch cốt lõi | TRUNG BÌNH | Thanh toán nhanh, chọn IMEI cho điện thoại, quét phụ kiện. In biên nhận. Liên kết với hồ sơ khách hàng. |
| **Bán buôn** | Loại giao dịch cốt lõi | TRUNG BÌNH | Bậc giá riêng, hỗ trợ số lượng lớn, tạo hóa đơn B2B. Thường yêu cầu xử lý thuế khác. |
| **Xử lý thanh toán tiền mặt** | Phương thức thanh toán chính tại Việt Nam | THẤP | Thu tiền, tính tiền thừa, đối soát tiền mặt cuối ngày. |
| **Theo dõi kho** | Hiển thị kho | TRUNG BÌNH | Mức tồn kho thời gian thực, khấu trừ tự động khi bán. Cảnh báo kho thấp. Khả năng điều chỉnh kho. |
| **Báo cáo cơ bản** | Hiển thị kinh doanh | TRUNG BÌNH | Bán theo ngày/kỳ, tình trạng kho, tóm tắt doanh thu. Có thể xuất để xem lại. |
| **In biên nhận/hóa đơn** | Kỳ vọng khách hàng, lưu trữ hồ sơ | THẤP | In biên nhận tại điểm bán. Crystal Report theo yêu cầu. |
| **Lưu trữ dữ liệu** | Liên tục kinh doanh | THẤP | Lưu SQL Server, khả năng backup. |

### Tính Năng Khác Biệt (Lợi Thế Cạnh Tranh)

Tính năng tạo sự khác biệt cho sản phẩm. Không bắt buộc, nhưng có giá trị để cạnh tranh trong thị trường Việt Nam.

| Tính năng | Đề xuất giá trị | Độ phức tạp | Ghi chú |
|-----------|------------------|--------------|---------|
| **Theo dõi cấp IMEI cho điện thoại** | Mỗi điện thoại được nhận diện duy nhất, ngăn gian lận | CAO | Theo dõi từng thiết bị từ nhập qua bán đến bảo hành. Quét IMEI tại thanh toán. Liên kết với khách hàng cho yêu cầu bảo hành. Quan trọng cho bán lẻ điện thoại. |
| **Quản lý bảo hành** | Giảm ma sát dịch vụ khách hàng | TRUNG BÌNH | Theo dõi thời gian bảo hành theo thiết bị (IMEI), yêu cầu bảo hành, lịch sử sửa chữa. Cảnh báo hết hạn bảo hành. |
| **Quản lý sửa chữa/dịch vụ** | Dòng doanh thu ngoài bán hàng | CAO | Phiếu công việc, nhận/trả thiết bị, gán kỹ thuật, theo dõi trạng thái sửa, kho phụ tùng, ước tính chi phí, thông báo khách hàng. |
| **Theo dõi hoa hồng nhân viên** | Động lực và trách nhiệm | TRUNG BÌNH | Theo dõi bán theo nhân viên, tính hoa hồng dựa trên quy tắc cấu hình được. Báo cáo hoa hồng. Phổ biến trong cửa hàng điện thoại Việt Nam. |
| **Theo dõi chi phí & lợi nhuận** | Ra quyết định kinh doanh | TRUNG BÌNH | Theo dõi giá mua, giá bán, tính biên lợi nhuận mỗi giao dịch/sản phẩm. Hỗ trợ chi phí nhập + chi phí phụ (vận chuyển, phụ kiện đi kèm). |
| **Báo cáo bán theo nhân viên** | Quản lý hiệu suất | THẤP | Theo yêu cầu: báo cáo bán theo nhân viên. Cần thiết để xác nhận hoa hồng và đánh giá hiệu suất. |
| **Xử lý đổi trả** | Dịch vụ khách hàng, ngăn gian lận | TRUNG BÌNH | Xử lý đổi trả, liên kết với đơn bán ban đầu, cập nhật kho. Chính sách đổi trả theo thời gian. Theo dõi đổi trả IMEI cho điện thoại. |
| **Theo dõi chi phí phụ** | Bức tranh chi phí đầy đủ | THẤP | Theo dõi chi phí vận hành ngoài giá vốn: tiền thuê, điện nước, lương, marketing. Cần thiết cho tính lợi nhuận thực. |

### Tính Năng Chống (Thường Được Yêu Cầu, Thường Gây Vấn Đề)

Tính năng nghe có vẻ tốt nhưng tạo vấn đề.

| Tính năng | Tại sao Được Yêu Cầu | Tại sao Vấn đề | Thay thế |
|-----------|----------------------|-----------------|----------|
| **Cảnh báo kho thời gian thực** | Quản lý kho chủ động | Tạo mệt mỏi thông báo, yêu cầu theo dõi liên tục. Kiểm tra kho thủ công đủ cho cửa hàng đơn. | Báo cáo kho theo yêu cầu. Thêm cảnh báo chỉ khi người dùng yêu cầu sau ra mắt. |
| **Hỗ trợ đa cửa hàng** | Mở rộng kinh doanh | Tăng độ phức tạp đáng kể. Đồng bộ dữ liệu, quản lý quyền, báo cáo hợp nhất. Ngoài phạm vi theo yêu cầu. | Thiết kế cho đa cửa hàng tương lai nhưng chỉ triển khai cửa hàng đơn. |
| **Tích hợp cổng thanh toán** | Chấp nhận thanh toán hiện đại | Phức tạp tuân thủ PCI, phí giao dịch, bảo trì tích hợp. Chỉ tiền mặt/chéque theo yêu cầu. | Hỗ trợ tiền mặt/chéque. Cân nhắc mã QR ví điện tử (VNPay, MoMo, ZaloPay) như phase tương lai. |
| **Chương trình khách hàng thân thiết** | Giữ chân và lặp lại mua hàng | Làm phức tạp mọi giao dịch. Có thể không được sử dụng bởi SME cửa hàng đơn. | Theo dõi lịch sử mua khách hàng thay vì. Thêm thân thiết như phase tương lai. |
| **Đồng bộ đám mây thời gian thực** | Truy cập từ mọi nơi | Phụ thuộc internet, xung đột đồng bộ, chi phí hạ tầng. Cửa hàng đơn có thể chạy cục bộ. | Ưu tiên cục bộ với backup thủ công. Đồng bộ đám mây như tính năng tương lai. |
| **Định giá theo bậc phức tạp** | Giảm giá số lượng, khuyến mãi | Phức tạp quy tắc, trường hợp biên, chi phí cấu hình. | Giảm phần trăm hoặc cố định đơn giản cho v1. |
| **Tự động đặt hàng lại** | Tránh hết kho | Yêu cầu tích hợp nhà cung cấp, dự báo nhu cầu, dữ liệu tối thiểu khả thi. Đơn mua theo yêu cầu là đủ. | Tạo đơn mua theo yêu cầu. |

## Phụ Thuộc Tính Năng

```
[Xác thực người dùng]
    └──bắt buộc cho──> [Tất cả hoạt động kinh doanh]

[Danh mục sản phẩm]
    └──bắt buộc cho──> [Quản lý nhập hàng]
    └──bắt buộc cho──> [Bán lẻ]
    └──bắt buộc cho──> [Bán buôn]
    └──bắt buộc cho──> [Theo dõi kho]

[Quản lý nhập hàng]
    └──nuôi──> [Theo dõi kho]
    └──liên kết với──> [Danh mục sản phẩm (gán IMEI)]

[Bán lẻ]
    └──yêu cầu──> [Danh mục sản phẩm]
    └──yêu cầu──> [Theo dõi kho]
    └──cập nhật──> [Kho (trừ)]
    └──tạo──> [Báo cáo bán hàng]

[Bán buôn]
    └──yêu cầu──> [Danh mục sản phẩm]
    └──yêu cầu──> [Theo dõi kho]
    └──có──> [Bậc giá riêng]

[Theo dõi kho]
    └──bắt buộc bởi──> [Báo cáo đại lý (hàng xuất, mức kho)]
    └──bắt buộc bởi──> [Báo cáo cơ bản (trạng thái kho)]

[Xử lý đổi trả]
    └──yêu cầu──> [Đơn bán ban đầu]
    └──khôi phục──> [Kho]
    └──yêu cầu──> [Theo dõi IMEI (cho điện thoại)]

[Quản lý bảo hành]
    └──liên kết với──> [Thiết bị đã bán (IMEI)]
    └──liên kết với──> [Hồ sơ khách hàng]
    └──có thể tạo──> [Phiếu sửa chữa]

[Sửa chữa/dịch vụ]
    └──quy trình riêng từ──> [Bán hàng]
    └──sử dụng──> [Danh mục sản phẩm (phụ tùng)]
    └──theo dõi──> [Hiệu suất kỹ thuật]

[Bán theo nhân viên]
    └──yêu cầu──> [Xác thực người dùng (nhận diện nhân viên)]
    └──bắt buộc bởi──> [Theo dõi hoa hồng nhân viên]

[Theo dõi chi phí]
    └──nuôi──> [Báo cáo lợi nhuận]
    └──yêu cầu──> [Bản ghi nhập]
    └──bao gồm──> [Nhập chi phí phụ]

[Báo cáo doanh thu]
    └──tổng hợp──> [Giao dịch bán hàng]
    └──lọc──> [Theo ngày/tháng/năm]
    └──yêu cầu──> [Dữ liệu chi phí]
```

### Ghi Chú Phụ Thuộc

- **Bán hàng yêu cầu Danh mục sản phẩm và Kho:** Mỗi đơn bán phải tham chiếu sản phẩm tồn tại và cập nhật kho. Ba cái này liên kết chặt chẽ.
- **Theo dõi IMEI tăng cường Bán hàng và Kho:** Cung cấp chi tiết cấp thiết bị nhưng thêm độ phức tạp. Cân nhắc làm IMEI tùy chọn cho phụ kiện.
- **Bảo hành liên kết Bán hàng với Sửa chữa:** Yêu cầu bảo hành đến từ thiết bị đã bán. Phiếu sửa chữa có thể tạo bản ghi bảo hành.
- **Theo dõi nhân viên yêu cầu Xác thực:** Nhân viên phải đăng nhập để gán bán hàng cho cá nhân cho hoa hồng.
- **Báo cáo tổng hợp dữ liệu giao dịch:** Ghi giao dịch sạch cho phép tất cả tính năng báo cáo.

## Định Nghĩa MVP

### Ra Mắt Với (v1)

Sản phẩm khả thi tối thiểu — những gì cần thiết để xác nhận khái niệm cho cửa hàng điện thoại đơn lẻ Việt Nam.

- [ ] **Xác thực người dùng** — Bắt buộc cho mọi hoạt động. Đăng nhập/đăng xuất, quyền dựa trên vai trò (chủ sở hữu/quản trị vs. nhân viên).
- [ ] **Danh mục sản phẩm** — Quản lý điện thoại (với IMEI) và phụ kiện. Thuộc tính cơ bản: tên, thương hiệu, model, giá vốn, giá bán, số lượng kho.
- [ ] **Quản lý nhập hàng** — Ghi nhận nhập kho từ nhà cung cấp. Gán số IMEI cho điện thoại nhập.
- [ ] **Bán lẻ** — Thanh toán POS với chọn IMEI cho điện thoại, in biên nhận. Xử lý thanh toán tiền mặt.
- [ ] **Bán buôn** — Bán B2B với giá riêng. Chọn khách hàng doanh nghiệp.
- [ ] **Theo dõi kho** — Mức tồn kho thời gian thực, khấu trừ tự động khi bán, khả năng điều chỉnh thủ công.
- [ ] **Xử lý đổi trả** — Xử lý đổi trả, khôi phục kho, liên kết với đơn bán.
- [ ] **Báo cáo cơ bản** — Tóm tắt bán (ngày/kỳ), trạng thái kho, báo cáo hàng xuất.
- [ ] **Báo cáo doanh thu** — Doanh thu theo ngày, tháng, năm. Khả năng in qua Crystal Report.

### Thêm Sau Xác Nhận (v1.x)

Tính năng để thêm sau khi cốt lõi hoạt động và người dùng yêu cầu.

- [ ] **Quản lý bảo hành** — Theo dõi thời gian bảo hành theo thiết bị, xử lý yêu cầu. *Kích hoạt: Người dùng báo cáo khó khăn theo dõi yêu cầu bảo hành.*
- [ ] **Theo dõi hoa hồng nhân viên** — Gán doanh số cho nhân viên, tính hoa hồng. *Kích hoạt: Người dùng hỏi về hiệu suất nhân viên hoặc hoa hồng.*
- [ ] **Theo dõi chi phí & lợi nhuận** — Theo dõi chi phí chi tiết bao gồm chi phí phụ, báo cáo biên lợi nhuận. *Kích hoạt: Người dùng cần phân tích lợi nhuận ngoài doanh thu đơn giản.*
- [ ] **Báo cáo bán theo nhân viên** — Báo cáo hiệu suất theo nhân viên. *Kích hoạt: Nhiều nhân viên và cần hiển thị hiệu suất.*

### Cân Nhắc Tương Lai (v2+)

Tính năng để hoãn cho đến khi phù hợp sản phẩm-thị trường được thiết lập.

- [ ] **Quản lý sửa chữa/dịch vụ** — Phiếu công việc, gán kỹ thuật, theo dõi phụ tùng. Độ phức tạp cao, yêu cầu thiết kế quy trình riêng.
- [ ] **Quản lý khách hàng (CRM)** — Hồ sơ khách hàng, lịch sử mua, thông tin liên hệ. Xây dựng trên bản ghi giao dịch cơ bản.
- [ ] **Chương trình thân thiết** — Điểm, thưởng, khuyến mãi. Làm phức tạp mọi giao dịch.
- [ ] **Hỗ trợ đa cửa hàng** — Mở rộng đến nhiều địa điểm. Yêu cầu thay đổi kiến trúc đáng kể.
- [ ] **Tích hợp cổng thanh toán** — Thanh toán thẻ/ví điện tử. Tuân thủ PCI, độ phức tạp tích hợp.
- [ ] **Đồng bộ đám mây / Truy cập từ xa** — Truy cập từ mọi nơi. Độ phức tạp hạ tầng và đồng bộ.
- [ ] **Cảnh báo kho thấp** — Thông báo tự động. Yêu cầu tùy chọn thông báo và ngưỡng người dùng.

## Ma Trận Ưu Tiên Tính Năng

| Tính năng | Giá trị người dùng | Chi phí triển khai | Ưu tiên |
|-----------|---------------------|-------------------|----------|
| Xác thực người dùng | CAO | THẤP | P1 |
| Danh mục sản phẩm | CAO | TRUNG BÌNH | P1 |
| Quản lý nhập hàng | CAO | TRUNG BÌNH | P1 |
| Bán lẻ | CAO | TRUNG BÌNH | P1 |
| Bán buôn | CAO | TRUNG BÌNH | P1 |
| Theo dõi kho | CAO | TRUNG BÌNH | P1 |
| Xử lý đổi trả | TRUNG BÌNH | TRUNG BÌNH | P1 |
| Báo cáo cơ bản | CAO | THẤP | P1 |
| Báo cáo doanh thu (Ngày/Tháng/Năm) | CAO | TRUNG BÌNH | P1 |
| In biên nhận (Crystal Report) | CAO | THẤP | P1 |
| Theo dõi IMEI cấp điện thoại | CAO | CAO | P1 |
| Quản lý bảo hành | TRUNG BÌNH | TRUNG BÌNH | P2 |
| Theo dõi hoa hồng nhân viên | TRUNG BÌNH | TRUNG BÌNH | P2 |
| Theo dõi chi phí & lợi nhuận | TRUNG BÌNH | TRUNG BÌNH | P2 |
| Báo cáo bán theo nhân viên | TRUNG BÌNH | THẤP | P2 |
| Quản lý sửa chữa/dịch vụ | TRUNG BÌNH | CAO | P3 |
| Quản lý khách hàng | THẤP | TRUNG BÌNH | P3 |
| Chương trình thân thiết | THẤP | TRUNG BÌNH | P3 |
| Hỗ trợ đa cửa hàng | THẤP | CAO | P3 |
| Cổng thanh toán | THẤP | CAO | P3 |

**Khóa ưu tiên:**
- P1: Phải có để ra mắt
- P2: Nên có, thêm khi có thể
- P3: Có thể có, cân nhắc tương lai

## Phân Tích Tính Năng Đối Thủ

| Tính năng | KiotViet (Việt) | PosApp (Việt) | iBOS (Việt) | Cellivo/SumCloud (Chuyên điện thoại) | Cách tiếp cận của chúng tôi |
|-----------|-----------------|----------------|--------------|---------------------------------------|------------------------------|
| **POS cốt lõi** | POS bán lẻ tiêu chuẩn | POS bán lẻ tiêu chuẩn | POS doanh nghiệp | POS chuyên về điện thoại | Tập trung quy trình bán lẻ điện thoại |
| **Theo dõi IMEI** | Cơ bản (tùy chọn) | Cơ bản | Có | **Tính năng cốt lõi** | Hỗ trợ IMEI hạng nhất cho điện thoại |
| **Quản lý bảo hành** | Cơ bản | Cơ bản | Có | **Có, với cảnh báo** | Bao gồm với theo dõi hết hạn |
| **Theo dõi sửa chữa** | Không | Không | Mô-đun tùy chọn | **Tính năng cốt lõi** | Hoãn sang v2 (độ phức tạp cao) |
| **Hoa hồng nhân viên** | Có | Có | Có | **Có** | Bao gồm trong v1 |
| **Đa chi nhánh** | Có | Có | Có | Giới hạn | Chỉ cửa hàng đơn cho v1 |
| **Ngôn ngữ Việt** | Bản địa | Bản địa | Bản địa | Tiếng Anh | Bản địa (quan trọng cho thị trường) |
| **Thanh toán địa phương** | MoMo, ZaloPay, VNPay | MoMo, ZaloPay, VNPay | Nhiều | Giới hạn | Chỉ tiền mặt/chéque v1 |
| **Hóa đơn điện tử (Thuế Việt)** | Có | Có | Có | Không | Hoãn (phức tạp tuân thủ) |
| **Theo dõi chi phí/lợi nhuận** | Cơ bản | Cơ bản | Có | Có | Bao gồm trong v1 |
| **Báo cáo** | Tiêu chuẩn | Tiêu chuẩn | Nâng cao | Có | Theo yêu cầu (Crystal Report) |

### Các Điểm Khác Biệt Chính Cho PhoneShop

1. **Thiết kế lấy điện thoại làm trung tâm** — Không giống POS Việt Nam chung (KiotViet, PosApp), PhoneShop được xây dựng cho cửa hàng bán lẻ điện thoại từ đầu. Theo dõi IMEI là hạng nhất, không phải addon.

2. **Tích hợp IMEI + Bán hàng + Bảo hành** — Đối thủ như Cellivo tách riêng những thứ này. PhoneShop tích hợp: IMEI tại nhập → bán → bảo hành → sửa chữa (v2).

3. **Tập trung SME Việt Nam** — Không giống POS điện thoại quốc tế (RepairDesk, cellSmart), PhoneShop được xây dựng cho thực hành kinh doanh Việt Nam, ngôn ngữ Việt, và yêu cầu báo cáo địa phương (Crystal Report).

4. **Hoa hồng-Đầu tiên** — Cửa hàng điện thoại Việt Nam thường dùng lương theo hoa hồng. PhoneShop bao gồm theo dõi hoa hồng trong v1, nơi đối thủ thường làm phức tạp hoặc tính phí addon.

## Nguồn

### Nghiên Cứu Thị Trường
- [iBOS - Top 15+ POS Software in Vietnam (2025)](https://ibos.io/top-15-pos-software-in-vietnam/) — Tổng quan thị trường, bức tranh cạnh tranh
- [PosApp - Streamline Your Business](https://posapp.vn/en/) — Phân tích tính năng, yêu cầu thị trường Việt Nam
- [6WResearch - Vietnam POS Software Market](https://www.6wresearch.com/industry-report/vietnam-pos-software-market) — Quy mô và xu hướng thị trường
- [Vietnam Touch Screen POS Systems Market (LinkedIn)](https://www.linkedin.com/pulse/vietnam-touch-screen-pos-systems-market-scope-application-vfzqc) — Dự báo thị trường

### POS Chuyên Điện Thoại
- [SumCloud POS - Mobile Store POS Software](https://www.sumcloudpos.com/mobile-store-pos-software.html) — Theo dõi IMEI, tính năng quản lý bảo hành
- [Cellivo - Cloud POS for Phone Shop](https://cellivo.com/) — Quản lý sửa chữa, theo dõi IMEI
- [CellSmart POS - IMEI Tracking](https://www.cellsmartpos.com/blog/imei-tracking-inventory-management-software) — Thực hành tốt IMEI
- [GoFinicky MobileShop POS](https://www.yuvaasoft.com/gofinicky_mobileshop_pos/) — Quy trình bán lẻ điện thoại
- [MobiBiz POS - 10 Must-Have Features](https://darkorange-ibis-837209.hostingersite.com/10-must-have-pos-features-for-mobile-phone-retailers/) — Danh sách tính năng
- [Phoneo - Top 9 Features](https://seller.phoneo.in/blogs/b4/top-mobile-shop-software-features-2025) — Yêu cầu cửa hàng di động

### Quản Lý Sửa Chữa
- [RepairDesk - Wireless Retail & Repair](https://www.repairdesk.co/wireless-repair-shop-software/) — Tính năng POS sửa chữa
- [CellStore - Repair Management](https://www.cellstoredev.com/features.php) — Tính năng quy trình sửa chữa

### Theo Dõi Hoa Hồng
- [STORIS - Commission Management](https://www.storis.com/educational-content/sales-team-commission-management/) — Cách tiếp cận tính hoa hồng
- [iQmetrix - Employee Commission](https://www.iqmetrix.com/interconnected-commerce/workforce-productivity/employee-commission-and-incentives) — Mẫu theo dõi hoa hồng

### POS Chung
- [VTI - Best POS System Vietnam](https://vti.com.vn/choose-your-best-pos-system) — Tiêu chí chọn POS
- [ClockGoGo - Best POS Vietnam 2026](https://www.clockgogo.com/blog/top-10-best-pos-system-vietnam-2026) — Tổng quan thị trường
- [Gitnux - Best Cell Phone Store POS 2026](https://gitnux.org/best/cell-phone-store-pos-software/) — So sánh đối thủ

---

*Nghiên cứu tính năng cho: PhoneShop - Hệ Thống POS Bán Lẻ Điện Thoại Di Động Việt Nam*
*Nghiên cứu: 26-03-2026*
