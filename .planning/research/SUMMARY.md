# Tóm Tắt Nghiên Cứu Dự Án

**Dự án:** PhoneShop
**Lĩnh vực:** Hệ Thống POS Bán Lẻ Điện Thoại Di Động Việt Nam + Quản Lý Kho + Báo Cáo
**Nghiên cứu:** 26-03-2026
**Độ tin cậy:** TRUNG BÌNH-CAO

---

## Tóm Tắt Điều Hành

PhoneShop là hệ thống quản lý bán lẻ điện thoại di động Việt Nam kết hợp POS, quản lý kho, theo dõi IMEI, dịch vụ bảo hành/sửa chữa và báo cáo dựa trên Crystal Reports. Các hệ thống được chuyên gia xây dựng trong lĩnh vực này sử dụng kiến trúc phân lớp ASP.NET Core với sự phối hợp chặt chẽ giữa kho hàng-giao dịch, theo dõi IMEI hạng nhất cho các sản phẩm được serial hóa, và bản địa hóa dành riêng cho Việt Nam (định dạng tiền tệ VND, tuân thủ hóa đơn điện tử theo Nghị định 70/2025).

**PHÁT HIỆN QUAN TRỌNG: Crystal Reports KHÔNG hỗ trợ .NET Core.** SAP Crystal Reports sử dụng các thành phần COM không tương thích với .NET Core/.NET 5+. Đây là ràng buộc cứng không có kế hoạch sửa chữa. Dự án phải: (1) sử dụng FastReport.OpenSource thay thế miễn phí và viết lại báo cáo, (2) duy trì dịch vụ .NET Framework 4.8 riêng biệt làm proxy cho Crystal Reports, hoặc (3) sử dụng CrystalReportsRunner (cầu nối chỉ Windows). **Quyết định về chiến lược báo cáo là bắt buộc trước khi Phase 5 bắt đầu.**

Cách tiếp cận được khuyến nghị: ASP.NET Core 9 MVC với EF Core 9, SQL Server 2019+, kiến trúc phân lớp (Controllers → Services → Repositories → DbContext), và FastReport.OpenSource cho phát triển mới. Các rủi ro chính bao gồm khấu trừ kho không nguyên tử gây bán quá, lỗi theo dõi IMEI, và tuân thủ hóa đơn điện tử Việt Nam—mỗi cái có thể được giải quyết thông qua thiết kế giao dịch đúng cách và công việc tuân thủ Phase 4.

---

## Kết Quả Chính

### Ngăn Xếp Đề Xuất

**Tóm tắt:** Ngăn xếp .NET 9 hiện đại với SQL Server, EF Core cho truy cập dữ liệu, và FastReport.OpenSource cho báo cáo (không phải Crystal Reports). Kiến trúc phân lớp giữ controllers mỏng và logic nghiệp vụ trong services.

**Công nghệ cốt lõi:**
- **ASP.NET Core 9.0** — Đang sử dụng; hỗ trợ dài hạn, .NET hiện đại
- **Entity Framework Core 9.0** — Hỗ trợ SQL Server gốc, migrations code-first, bảng tạm thời
- **SQL Server 2019+** — Cơ sở hạ tầng hiện có, tuân thủ ACID cho dữ liệu POS tài chính
- **FastReport.OpenSource** — Miễn phí, được duy trì tích cực, tương thích .NET Core (THAY THẾ Crystal Reports)
- **Bootstrap 5.x** — Tạo sẵn, UI đáp ứng
- **FluentValidation + Serilog** — Xác thực đầu vào và ghi log có cấu trúc

**Thư viện hỗ trợ:**
- AutoMapper 13.x — Chuyển đổi DTO sang Entity
- Microsoft.Extensions.Caching.SqlServer — Bộ nhớ đệm đầu ra để cải thiện hiệu suất

**Quyết định Crystal Reports bắt buộc:**
| Tùy chọn | Công sức | Chi phí | Ghi chú |
|----------|---------|---------|---------|
| FastReport.OpenSource | Trung bình | Miễn phí | Con đường tốt nhất dài hạn; viết lại báo cáo |
| SSRS2.NETCore | Thấp | Trả phí | Tương thích 100% RDLC |
| CrystalReportsRunner | Thấp | Miễn phí (giới hạn) | Chỉ Windows; tiến trình bên ngoài |

---

### Tính Năng Mong Đợi

**Phải có (tiêu chuẩn cơ bản):**
- **Xác thực người dùng** — Truy cập dựa trên vai trò (chủ sở hữu/quản trị vs. nhân viên), trách nhiệm nhân viên quan trọng cho bán lẻ điện thoại Việt Nam
- **Danh mục sản phẩm** — Điện thoại (theo dõi IMEI) và phụ kiện (theo dõi số lượng); thương hiệu, model, màu sắc, bộ nhớ, RAM, nhà cung cấp, giá vốn, giá bán
- **Quản lý nhập hàng/mua hàng** — Đơn đặt hàng nhà cung cấp, nhập kho, gán IMEI khi nhập
- **Bán lẻ** — Thanh toán nhanh, chọn IMEI cho điện thoại, thanh toán tiền mặt, in biên nhận
- **Bán buôn** — Giá B2B, số lượng lớn, chọn khách hàng doanh nghiệp
- **Theo dõi kho** — Mức tồn kho thời gian thực, khấu trừ tự động, hiển thị kho thấp
- **Báo cáo cơ bản** — Tóm tắt bán hàng (ngày/kỳ), trạng thái kho, báo cáo doanh thu

**Nên có (khác biệt cạnh tranh):**
- **Theo dõi điện thoại cấp độ IMEI** — Theo dõi thiết bị hạng nhất từ nhập → bán → bảo hành. Quét IMEI tại thanh toán, liên kết với khách hàng để yêu cầu bảo hành. Khác biệt quan trọng so với hệ thống POS chung.
- **Theo dõi hoa hồng nhân viên** — Gán doanh số theo nhân viên, quy tắc hoa hồng có thể cấu hình. Phổ biến trong cửa hàng điện thoại Việt Nam.
- **Theo dõi chi phí & lợi nhuận** — Chi phí đến (vận chuyển, thuế), tính biên lợi nhuận mỗi giao dịch

**Hoãn sang v2+:**
- **Quản lý sửa chữa/dịch vụ** — Phiếu công việc, gán kỹ thuật, theo dõi phụ tùng (Độ phức tạp CAO)
- **Chương trình khách hàng thân thiết** — Làm phức tạp mọi giao dịch
- **Hỗ trợ đa cửa hàng** — Yêu cầu thay đổi kiến trúc đáng kể
- **Tích hợp cổng thanh toán** — Tuân thủ PCI, VNPay/MoMo/ZaloPay như phase tương lai

**Phụ thuộc tính năng:**
- Bán hàng → Danh mục sản phẩm + Kho (liên kết chặt chẽ, phải phát triển cùng nhau)
- Theo dõi IMEI tăng cường Bán hàng + Kho (tùy chọn cho phụ kiện)
- Theo dõi nhân viên yêu cầu Xác thực (để gán hoa hồng)

---

### Cách Tiếp Cận Kiến Trúc

**Khuyến nghị:** Kiến trúc phân lớp với mẫu MVC (Controllers mỏng, logic nghiệp vụ trong Services), Repository + Unit of Work cho trừu tượng truy cập dữ liệu, và DDD Aggregates cho Kho và Bán hàng (thực thi ranh giới giao dịch).

**Các thành phần chính:**
1. **Presentation Layer** — ASP.NET Core MVC Controllers + Razor Views + ViewModels
2. **Service Layer** — Application Services (logic nghiệp vụ, quản lý giao dịch)
3. **Data Access Layer** — Repositories + Unit of Work + EF Core DbContext
4. **Domain Layer** — Entities, Value Objects (Money, PhoneNumber cho vi-VN), Aggregates
5. **Report Service** — FastReport.OpenSource (hoặc Crystal Reports Proxy nếu giữ .rpt files)

**Các mẫu kiến trúc chính:**
- Kiểm soát đồng thời qua `[Timestamp]`/`IsRowVersion()` cho cập nhật kho đa người dùng
- Giao dịch rõ ràng cho bán hàng ảnh hưởng đến kho
- Mẫu đặt trước kho: giữ kho khi thêm vào giỏ, xác nhận/trừ khi thanh toán

**Kiến trúc Crystal Reports Proxy** (nếu giữ .rpt files hiện có):
```
PhoneShop.Web (.NET 9) → HTTP → PhoneShop.Reports.API (.NET Framework 4.8) → Crystal Reports Engine → PDF Export
```

---

### Các Cạm Bẫy Quan Trọng

1. **Lỗi theo dõi số IMEI/Serial** — IMEI trùng lặp gây không chính xác kho, IMEI đã bán vẫn "còn kho"
   - **Tránh:** Ràng buộc cơ sở dữ liệu duy nhất, quét mã vạch (không bao giờ nhập thủ công), xác thực định dạng IMEI (15 chữ số, tổng kiểm Luhn), giao dịch nguyên tử cho bán + khấu trừ kho

2. **Khấu trừ kho không nguyên tử** — Bán quá, điều kiện chạy đua trong thanh toán đồng thời
   - **Tránh:** Giao dịch cơ sở dữ liệu nguyên tử tạo đơn + khấu trừ kho, khóa bi quan (`SELECT ... WITH UPDLOCK`), RowVersion cho phát hiện đồng thời tối ưu, mẫu đặt trước kho

3. **Không tuân thủ hóa đơn điện tử Việt Nam** — Không truyền đến GDT, định dạng không đúng theo Nghị định 70/2025/NĐ-CP
   - **Tránh:** Nghiên cứu yêu cầu API hóa đơn điện tử GDT, xác thực định dạng hóa đơn theo Nghị định 70/2025 + Thông tư 32/2025, bao gồm mã/c QR cơ quan thuế, phương pháp khấu trừ VAT

4. **Định dạng tiền tệ cho VND** — `$1,234,567` thay vì `1.234.567 ₫`, mất độ chính xác thập phân
   - **Tránh:** Luôn sử dụng `decimal(19,4)` trong SQL Server, không bao giờ `float/double`, sử dụng `CultureInfo.GetCultureInfo("vi-VN")` để hiển thị, VND có 0 chữ số thập phân

5. **Tích hợp Crystal Reports với ASP.NET Core 9** — Sự cố runtime, xung đột 32/64-bit, SAP không có hỗ trợ .NET Core
   - **Tránh:** Sử dụng .NET Framework 4.8 để host Crystal Reports, hoặc di chuyển sang FastReport.OpenSource, hoặc sử dụng CrystalReportsRunner như cầu nối chỉ Windows

6. **Lược đồ cơ sở dữ liệu cho bán lẻ** — Lưu tổng tính toán, thay đổi giá ảnh hưởng bản ghi lịch sử, thiếu nhật ký kiểm toán
   - **Tránh:** Lưu snapshot giá mặt hàng, tính tổng từ các mặt hàng, thêm `CreatedAt/UpdatedAt/CreatedBy` vào tất cả các bảng, tạo bảng kiểm toán `InventoryMovement`

---

## Hàm Ý cho Lộ Trình

Dựa trên nghiên cứu, cấu trúc phase tự nhiên theo các phụ thuộc tính năng đã khám phá:

### Phase 1: Nền Tảng & Xác Thực
**Lý do:** Tất cả các tính năng khác phụ thuộc vào xác thực người dùng để trách nhiệm nhân viên và theo dõi nhân viên. Thiết kế lược đồ cơ sở dữ liệu ngăn refactoring tốn kém sau này.

**Cung cấp:**
- Xác thực người dùng với kiểm soát truy cập dựa trên vai trò (chủ sở hữu/quản trị/nhân viên)
- Thiết kế lược đồ cơ sở dữ liệu (Products, Stock, Import, Sale, Customer tables)
- Cấu hình văn hóa Việt Nam (vi-VN cho tiền tệ VND, ngày DD/MM/yyyy)
- EF Core migrations với kiểm soát đồng thời (cột [Timestamp])

**Thực hiện:** Mẫu MVC, cấu trúc Repository + Unit of Work

**Tránh:** Các cạm bẫy lược đồ cơ sở dữ liệu, vấn đề định dạng tiền tệ, mô hình miền nghèo

**Cờ nghiên cứu:** Không — mẫu tiêu chuẩn, được ghi chép rõ ràng

---

### Phase 2: Kho Hàng & Quản Lý IMEI
**Lý do:** Cốt lõi cho tất cả hoạt động bán hàng. Theo dõi IMEI phải được xây dựng đúng—ngăn chặn trùng lặp và hoạt động nguyên tử rất quan trọng cho bán lẻ điện thoại.

**Cung cấp:**
- Quản lý danh mục sản phẩm (điện thoại với IMEI, phụ kiện với số lượng)
- Quản lý nhập hàng/mua hàng với gán IMEI
- Theo dõi kho với mức tồn kho thời gian thực
- Xác thực IMEI (kiểm tra định dạng, ngăn chặn trùng lặp)
- Nhật ký kiểm toán cho tất cả chuyển động kho

**Sử dụng:** EF Core với khóa bi quan, ràng buộc duy nhất

**Tránh:** Lỗi theo dõi IMEI (Phase 2), khấu trừ kho không nguyên tử (xử lý ở đây cho Phase 3)

**Cờ nghiên cứu:** Không — mẫu được thiết lập từ nghiên cứu ngành POS

---

### Phase 3: POS & Hoạt Động Bán Hàng
**Lý do:** Bán hàng yêu cầu cả Danh mục sản phẩm + Kho (kết hợp chặt chẽ). Phải thực hiện giao dịch nguyên tử—tạo đơn bán + khấu trừ kho trong một giao dịch.

**Cung cấp:**
- Thanh toán bán lẻ với chọn IMEI
- Bán buôn với giá B2B
- Xử lý thanh toán tiền mặt với tính tiền thừa
- Xử lý đổi trả (khôi phục kho, liên kết với đơn ban đầu)
- Đặt trước kho trong thanh toán (xác nhận khi thanh toán)

**Sử dụng:** Quản lý giao dịch, kiểm soát đồng thời từ Phase 1-2

**Tránh:** Khấu trừ kho không nguyên tử (quan trọng), bán quá trong bán hàng đồng thời

**Cờ nghiên cứu:** Không — mẫu POS/Bán hàng tiêu chuẩn

---

### Phase 4: Hóa Đơn & Tuân Thủ
**Lý do:** Tuân thủ hóa đơn điện tử Việt Nam theo Nghị định 70/2025 là yêu cầu pháp lý. Phải được giải quyết trước khi sử dụng sản xuất.

**Cung cấp:**
- Tạo hóa đơn theo yêu cầu Nghị định 70/2025
- Tính VAT (8% thuế suất tiêu chuẩn)
- Tạo mã/c QR cơ quan thuế
- Báo cáo doanh thu theo ngày/tháng/năm
- Quản lý khách hàng (hồ sơ cơ bản cho B2B)

**Sử dụng:** Logic nghiệp vụ dành riêng cho Việt Nam (VAT, định dạng hóa đơn điện tử)

**Tránh:** Cạm bẫy không tuân thủ hóa đơn điện tử Việt Nam

**Cờ nghiên cứu:** **Phase 4 cần nghiên cứu sâu hơn** — chi tiết tích hợp API hóa đơn điện tử Việt Nam, yêu cầu cổng GDT, các bước xác minh tuân thủ

---

### Phase 5: Báo Cáo & Hoàn Thiện
**Lý do:** Phase cuối cùng sau khi các tính năng giao dịch cốt lõi ổn định. Quyết định báo cáo (FastReport vs. Crystal Proxy) phải được thực hiện trước phase này.

**Cung cấp:**
- In biên nhận (mẫu FastReport hoặc Crystal Proxy)
- Báo cáo doanh thu với khả năng in/xuất
- Báo cáo bán hàng theo nhân viên (theo dõi hoa hồng)
- Báo cáo theo dõi chi phí & lợi nhuận

**Sử dụng:** FastReport.OpenSource HOẶC Kiến trúc Crystal Reports Proxy

**Tránh:** Cạm bẫy tích hợp Crystal Reports (quyết định kiến trúc đúng trong Phase 1)

**Cờ nghiên cứu:** **Phase 5 cần nghiên cứu sâu hơn** — mẫu di chuyển FastReport HOẶC chi tiết triển khai Crystal Proxy (nếu giữ .rpt files)

---

### Lý Do Sắp Xếp Phase

1. **Nền tảng → Kho → Bán hàng** tuân theo chuỗi phụ thuộc tự nhiên (Xác thực → Sản phẩm → Giao dịch)
2. **Kho trước Bán hàng** vì theo dõi IMEI và quản lý kho là điều kiện tiên quyết cho thanh toán POS
3. **Bán hàng trước Báo cáo** vì báo cáo tổng hợp dữ liệu giao dịch—ghi giao dịch sạch cho phép tất cả báo cáo
4. **Hóa đơn/Tuân thủ sau Bán hàng** vì hóa đơn được tạo từ giao dịch bán hàng
5. **Báo cáo cuối cùng** vì nó phụ thuộc vào tất cả các phase trước và quyết định Crystal Reports

---

### Cờ Nghiên Cứu

**Cần `/gsd-research-phase` trong quá trình lập kế hoạch:**
- **Phase 4 (Hóa đơn/Tuân thủ):** Tích hợp API hóa đơn điện tử Việt Nam, yêu cầu cổng GDT, thông số kỹ thuật Nghị định 70/2025
- **Phase 5 (Báo cáo):** Mẫu di chuyển FastReport HOẶC chi tiết kiến trúc Crystal Proxy

**Mẫu tiêu chuẩn (bỏ qua research-phase):**
- **Phase 1:** Mẫu ASP.NET Core + EF Core tiêu chuẩn
- **Phase 2:** Theo dõi IMEI được ghi chép rõ ràng trong ngành POS điện thoại
- **Phase 3:** Mẫu giao dịch POS/Bán hàng tiêu chuẩn

---

## Đánh Giá Độ Tin Cậy

| Lĩnh vực | Độ tin cậy | Ghi chú |
|----------|------------|---------|
| Ngăn xếp | CAO | Tài liệu Microsoft chính thức + xác minh tương thích .NET 9; Không tương thích Crystal Reports được xác nhận qua nhiều nguồn |
| Tính năng | TRUNG BÌNH | Nghiên cứu thị trường từ hệ thống POS Việt Nam (KiotViet, iBOS, Cellivo); một số tính năng suy luận từ yêu cầu |
| Kiến trúc | TRUNG BÌNH-CAO | Mẫu phân lớp tiêu chuẩn được ghi chép rõ ràng; Kiến trúc Crystal Proxy ít phổ biến hơn |
| Cạm bẫy | TRUNG BÌNH-CAO | Cạm bẫy IMEI/kho/đồng thời từ chuyên môn miền bán lẻ; yêu cầu hóa đơn điện tử Việt Nam từ nghị định chính thức |

**Độ tin cậy tổng thể:** TRUNG BÌNH-CAO

### Khoảng trống cần giải quyết

- **Quyết định Crystal Reports:** Có .rpt files hiện có? Công sức di chuyển có thể chấp nhận được? Quyết định bắt buộc trước Phase 5
- **API hóa đơn điện tử Việt Nam:** Chi tiết tích hợp cổng GDT cần xác minh với tài liệu API thực tế
- **Kiểm tra danh sách đen IMEI:** Tích hợp cơ sở dữ liệu nhà mạng không được nghiên cứu — có thể là phụ thuộc bên ngoài
- **Quy trình sửa chữa/dịch vụ:** Miền phức tạp (phiếu công việc, kỹ thuật, phụ tùng) — hoãn v1 đơn giản hóa được khuyến nghị

---

## Nguồn

### Chính (Độ tin cậy CAO)
- [Microsoft EF Core 9 Documentation](https://learn.microsoft.com/en-us/ef/core/) — Mẫu Entity Framework Core, tối ưu hóa truy vấn
- [Crystal Reports .NET Core Limitation - Microsoft Q&A](https://learn.microsoft.com/en-us/answers/questions/480438/asp-net-core-crystal-reports-integration) — Xác nhận chính thức không tương thích
- [Vietnam E-Invoicing Decree 70/2025](https://www.vatcalc.com/vietnam/vietnam-e-invoicing-updates-june-2025/) — Yêu cầu pháp lý
- [Vietnam E-Invoice Circular 32/2025](https://en.expertis.vn/kb/kb-thue/thong-tu-32-2025-tt-btc) — Thông số kỹ thuật

### Thứ cấp (Độ tin cậy TRUNG BÌNH)
- [FastReport Open Source](https://fastreports.github.io/FastReport/) — Thay thế .NET Core miễn phí
- [CrystalReportsRunner GitHub](https://github.com/gerardo-lijs/CrystalReportsRunner) — Giải pháp cầu nối .NET Core
- [iBOS - Top 15+ POS Software in Vietnam](https://ibos.io/top-15-pos-software-in-vietnam/) — Phân tích tính năng thị trường
- [CellSmart POS - IMEI Tracking](https://www.cellsmartpos.com/blog/imei-tracking-inventory-management-software) — Thực hành tốt cho bán lẻ điện thoại
- [FluentPOS - Modular POS Architecture](https://github.com/chhinsras/fluentpos) — Kiến trúc tham chiếu

### Thứ ba (Độ tin cậy THẤP)
- [SumCloud POS - Mobile Store POS Software](https://www.sumcloudpos.com/mobile-store-pos-software.html) — Danh sách tính năng, cần xác minh
- [6WResearch - Vietnam POS Software Market](https://www.6wresearch.com/industry-report/vietnam-pos-software-market) — Dự báo thị trường, xu hướng chung

---

*Nghiên cứu hoàn thành: 26-03-2026*
*Sẵn sàng cho lộ trình: có*
