# Nghiên Cứu Các Cạm Bẫy: PhoneShop

**Lĩnh vực:** Hệ thống Quản lý Bán hàng Điện thoại Di động (POS + Tồn kho + Báo cáo)
**Nghiên cứu:** 26-03-2026
**Độ tin cậy:** TRUNG BÌNH-CAO

## Tóm Tắt Điều Hành

PhoneShop là hệ thống quản lý bán lẻ điện thoại di động Việt Nam kết hợp POS, tồn kho, dịch vụ bảo hành/sửa chữa và Crystal Reports cho báo cáo. Lĩnh vực này có những cạm bẫy đặc biệt về theo dõi IMEI/serial, tuân thủ thuế Việt Nam (hóa đơn điện tử theo Nghị định 70/2025), và định dạng tiền tệ (Đồng Việt Nam với dấu chấm phân cách). Tính đồng thời của database và toàn vẹn transaction là rất quan trọng do cập nhật tồn kho thời gian thực trong quá trình bán hàng.

---

## Các Cạm Bẫy Nghiêm Trọng

### Cạm Bẫy 1: Lỗi Theo Dõi IMEI/Serial Number

**Điều gì sai:**
- Mục IMEI trùng lặp gây không chính xác tồn kho
- IMEI đã bán vẫn còn "trong kho" vì giao dịch không được ghi đúng cách
- IMEI được gán cho sai sản phẩm hoặc sai khách hàng
- IMEI không được validate against carrier blacklists trước khi bán

**Tại sao xảy ra:**
- Nhập IMEI thủ công (số 15 chữ số dễ sai)
- Không có validation layer để ngăn nhập trùng lặp
- Transaction và cập nhật tồn kho không nguyên tử (giao dịch thành công nhưng stock không giảm)
- Khoảng trống đào tạo nhân viên về quy trình serialization

**Cách tránh:**
- Triển khai quét barcode/QR code để nhập IMEI — không bao giờ nhập tay cho SKU khối lượng cao
- Sử dụng unique constraint trên trường IMEI ở cấp database
- Validate định dạng IMEI (15 chữ số, Luhn checksum) trước khi chấp nhận
- Tích hợp kiểm tra IMEI blacklist against carrier databases
- Yêu cầu chọn IMEI tại POS trước khi hoàn thành giao dịch (ngăn "đã bán" không có serial)

**Dấu hiệu cảnh báo:**
- Nhiều đơn vị hiển thị cùng IMEI trong báo cáo
- Số lượng tồn kho không khớp với stock thực tế sau khi bán
- Khiếu nại bảo hành với IMEI không tìm thấy trong hệ thống
- Trả hàng mà không thể xác minh IMEI gốc

**Giai đoạn giải quyết:** Module tồn kho (Giai đoạn 2) — phải là nền tảng

---

### Cạm Bẫy 2: Khấu Trừ Tồn Kho Không Nguyên Tử

**Điều gì sai:**
- Bán quá: Sản phẩm hiển thị "còn hàng" sau khi bán nhưng tồn kho thực tế đã hết
- "Stock ma": Tồn kho hiển thị có hàng nhưng đã hỏng/mất/trộm
- Số lượng tồn kho âm sau khi trả hàng hoặc điều chỉnh
- Bản ghi tồn kho và bán hàng không đối chiếu được

**Tại sao xảy ra:**
- Khấu trừ stock xảy ra trong operation riêng biệt với việc tạo đơn hàng
- Không có pessimistic locking trong checkout đồng thời cao
- Race conditions khi nhiều người dùng xử lý bán hàng cùng lúc
- Điều chỉnh stock không được log với reason codes

**Cách tránh:**
- Sử dụng database transactions nguyên tử: tạo đơn hàng + khấu trừ tồn kho
- Triển khai pessimistic locking (`SELECT ... WITH (UPDLOCK, ROWLOCK)`) cho cập nhật tồn kho trong bán hàng
- Thêm cột `RowVersion` cho optimistic concurrency detection
- Triển khai mẫu stock reservation: giữ stock khi item được thêm vào cart, commit/trừ khi thanh toán
- Log tất cả thay đổi tồn kho với timestamp, user, reason code, và reference (order/warranty/return)

**Dấu hiệu cảnh báo:**
- Bán hàng đồng thời gây sai lệch stock
- Số lượng tồn kho âm xuất hiện
- Stock đã bán = 10, đơn đặt hàng = 15 (kịch bản bán quá)
- Khiếu nại "hết hàng" thường xuyên cho items hiển thị có sẵn

**Giai đoạn giải quyết:** Module POS/Bán hàng (Giai đoạn 3) — phải phối hợp với Tồn kho

---

### Cạm Bẫy 3: Không Tuân Thủ Hóa Đơn Điện Tử Việt Nam

**Điều gì sai:**
- Không truyền dữ liệu hóa đơn đến Tổng cục Thuế (GDT)
- Định dạng/nội dung hóa đơn không đúng theo yêu cầu Nghị định 70/2025/NĐ-CP
- Thiếu các trường bắt buộc: mã số thuế người mua, nhận dạng người bán, chi tiết VAT
- Đánh số hóa đơn điện tử không tuân thủ định dạng mới (mã tham chiếu 6 ký tự + số hiệu mẫu)

**Tại sao xảy ra:**
- Hệ thống không tích hợp với nền tảng hóa đơn điện tử Việt Nam (cổng thông tin cơ quan thuế)
- Định dạng hóa đơn hardcoded không qua review tuân thủ
- POS cash register không kết nối để truyền dữ liệu thuế real-time
- Nhân viên không biết về timeline hóa đơn điện tử bắt buộc (hàng hóa xuất khẩu: ngày làm việc tiếp theo sau khi hải quan)

**Cách tránh:**
- Nghiên cứu và tích hợp với API hóa đơn điện tử của GDT hoặc sử dụng nhà cung cấp giải pháp hóa đơn điện tử được chứng nhận
- Validate tất cả nội dung hóa đơn theo Nghị định 70/2025 và Thông tư 32/2025/TT-BTC
- Triển khai mã cơ quan thuế/QR code generation để người mua truy cập
- Đối với doanh nghiệp có doanh thu VND 1 tỷ+: đảm bảo POS cash registers kết nối với cơ quan thuế
- Sử dụng phương pháp khấu trừ VAT: hiển thị giá bán không VAT, thuế suất VAT, số tiền VAT, tổng cộng có VAT
- Lưu tất cả hóa đơn bằng tiếng Việt (ngôn ngữ khác là bổ sung)

**Dấu hiệu cảnh báo:**
- Tạo hóa đơn thủ công không tích hợp hệ thống
- Số hóa đơn không khớp với định dạng cơ quan thuế
- Thiếu nhận dạng người mua trên hóa đơn
- Lỗi tính VAT (thuế suất 10% tiêu chuẩn không được áp dụng đúng)
- Hủy hóa đơn thay vì quy trình sửa chữa đúng

**Giai đoạn giải quyết:** Thanh toán/Hóa đơn (Giai đoạn 4) — tuân thủ quy định rất quan trọng

---

### Cạm Bẫy 4: Định Dạng Tiền Tệ cho Đồng Việt Nam

**Điều gì sai:**
- Số tiền hiển thị là `$1.234.567` thay vì `1.234.567 ₫`
- Mất độ chính xác thập phân (VND không có thập phân — 0 vị trí thập phân)
- Lỗi parse khi người dùng nhập số tiền có dấu phân cách
- Báo cáo hiển thị tổng sai do không khớp định dạng

**Tại sao xảy ra:**
- Sử dụng culture mặc định (`en-US`) thay vì `vi-VN`
- Lưu trữ giá trị tiền tệ dưới dạng `float` hoặc `double` thay vì `decimal`
- Trộn lẫn định dạng culture-specific trong database vs. display layer
- Người dùng nhập số tiền với quy ước dấu phân cách sai

**Cách tránh:**
- Luôn lưu giá trị tiền tệ dưới dạng `decimal(19,4)` trong SQL Server, không bao giờ `float/double`
- Sử dụng `CultureInfo.GetCultureInfo("vi-VN")` cho định dạng hiển thị
- Định dạng Đồng Việt Nam: `1.234.567 ₫` (dấu chấm phân cách nghìn, ký hiệu ₫)
- VND có 0 vị trí thập phân — không bao giờ hiển thị `.00`
- Parse input của người dùng chấp nhận cả `,` và `.` làm dấu phân cách (normalize trước khi lưu)
- Sử dụng `string.Format(culture, "{0:c}", amount)` cho hiển thị nhất quán

```csharp
// Xử lý tiền tệ đúng
var culture = CultureInfo.GetCultureInfo("vi-VN");
decimal amount = 1234567m;
string display = amount.ToString("N0", culture); // "1.234.567 ₫"

// Parse input người dùng linh hoạt
string input = "1.234.567"; // hoặc "1234567"
decimal amount = decimal.Parse(input.Replace(".", "").Replace(",", ""));
```

**Dấu hiệu cảnh báo:**
- Giá hiển thị ký hiệu `$` thay vì `₫`
- Định dạng không nhất quán trong báo cáo (một số đúng, một số sai)
- Người dùng phàn nàn về "sai giá"
- Tổng tiền tệ không khớp với giá trị mong đợi trong tính toán

**Giai đoạn giải quyết:** Nền tảng/Thanh toán (Giai đoạn 1-2)

---

### Cạm Bẫy 5: Tích Hợp Crystal Reports với ASP.NET Core 9

**Điều gì sai:**
- Báo cáo crash hoặc không render sau khi upgrade .NET
- Crystal Reports runtime không được cài đặt trên production servers
- Report viewer không hiển thị (xung đột DLL 32-bit vs 64-bit)
- Export sang PDF fail cho một số ký tự (dấu tiếng Việt)
- Xung đột phiên bản giữa Crystal Reports designer và runtime

**Tại sao xảy ra:**
- Crystal Reports không hỗ trợ .NET Core (chỉ .NET Framework 4.8)
- Mixed 32-bit/64-bit assemblies gây loader errors
- SAP Crystal Reports 2020/2025 là 64-bit yêu cầu 64-bit drivers
- Report files tham chiếu phiên bản runtime cũ hơn
- Tích hợp Visual Studio 2026 bị trì hoãn (SP40 dự kiến thêm hỗ trợ)

**Cách tránh:**
- Sử dụng .NET Framework 4.8 cho Crystal Reports hosting, hoặc
- Tạo .NET 4.8 Web API service riêng cho việc tạo báo cáo
- Export báo cáo server-side sang PDF, stream đến ASP.NET Core frontend
- Đảm bảo Crystal Reports runtime (phiên bản phù hợp) được cài đặt trên tất cả deployment targets
- Sử dụng `SAP Crystal Reports, version for Visual Studio SP39+` cho development
- Test báo cáo trên môi trường target (không chỉ development machine)
- Cho VS 2026: đợi SP40 hoặc sử dụng VS 2022 cho Crystal Reports development

**Mẫu kiến trúc:**
```
ASP.NET Core Frontend → API → .NET 4.8 Report Service → Crystal Reports Engine → PDF Export
```

**Dấu hiệu cảnh báo:**
- `FileNotFoundException` cho `crdb_adoplus.dll`
- `TypeInitializationException` cho `ReportDocument`
- Xung đột phiên bản assembly trong Event Viewer
- Báo cáo hoạt động trong dev nhưng fail trong production

**Giai đoạn giải quyết:** Module báo cáo (Giai đoạn 5) — cần service riêng hoặc .NET 4.8

---

### Cạm Bẫy 6: Schema Database cho Bán lẻ (Lỗi First Normal Form)

**Điều gì sai:**
- Tổng đơn hàng tính toán on-the-fly gây không nhất quán
- Giá sản phẩm được lưu với mỗi đơn hàng (giá thay đổi phá vỡ bản ghi lịch sử)
- Không có audit trail cho các điều chỉnh tồn kho
- Đệ quy sâu trong các truy vấn category phân cấp

**Tại sao xảy ra:**
- Denormalizing cho "performance" mà không hiểu tradeoffs
- Lưu trữ calculated values thay vì source data
- Thiếu timestamp columns cho change tracking
- Over-normalizing categories (25+ joins cho product tree)

**Cách tránh:**
- Lưu order line items với unit price tại thời điểm bán (snapshot)
- Tính tổng từ line items: không bao giờ lưu `Order.Total` trực tiếp
- Sử dụng `DECIMAL(19,4)` cho giá, `DECIMAL(19,0)` cho VND
- Thêm `CreatedAt`, `UpdatedAt`, `CreatedBy` vào tất cả các bảng
- Tạo audit table cho các movement tồn kho: `InventoryMovement(ProductId, Quantity, Type, ReferenceId, UserId, Timestamp)`
- Triển khai 3NF baseline, denormalize chỉ cho báo cáo (materialized views)
- Sử dụng adjacency list với cột `Path` cho category hierarchies

```sql
-- Đúng: Lưu snapshot của giá tại thời điểm bán
CREATE TABLE OrderItems (
    OrderItemId INT PRIMARY KEY,
    OrderId INT,
    ProductId INT,
    Quantity INT,
    UnitPriceAtSale DECIMAL(19,4), -- Snapshot, không phải reference
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- Đúng: Audit trail cho tồn kho
CREATE TABLE InventoryMovements (
    MovementId INT IDENTITY PRIMARY KEY,
    ProductId INT,
    Quantity INT, -- Dương=vào, Âm=ra
    MovementType VARCHAR(20), -- 'SALE', 'RETURN', 'ADJUSTMENT', 'IMPORT'
    ReferenceId INT, -- OrderId, WarrantyId, etc.
    UserId INT,
    Timestamp DATETIME2 DEFAULT GETUTCDATE(),
    Note NVARCHAR(500)
);
```

**Dấu hiệu cảnh báo:**
- `Order.Total` không bằng `SUM(OrderItems.Quantity * UnitPrice)`
- Thay đổi giá ảnh hưởng đến hóa đơn lịch sử
- Câu hỏi "Ai đã thay đổi điều này?" không trả lời được
- Category queries gây timeout trên catalogs lớn

**Giai đoạn giải quyết:** Thiết kế database (Giai đoạn 1) — nền tảng rất quan trọng

---

## Các Mẫu Technical Debt

| Phím tắt | Lợi ích Tức thì | Chi phí Dài hạn | Khi nào Chấp Nhận |
|----------|------------------|-----------------|-------------------|
| Bỏ qua RowVersion trên tồn kho | Writes nhanh hơn | Bán quá during concurrent sales | Không bao giờ |
| Lưu giá dưới dạng VARCHAR | "Dễ" hiển thị | Lỗi số học, vấn đề sorting | Không bao giờ |
| Single transaction cho nhiều sales | Code đơn giản hơn | Partial failures, data inconsistency | Không bao giờ |
| Nhập IMEI thủ công | Không cần scanner | Lỗi duplicate/typo | Chỉ cho <10 units/ngày |
| Bỏ qua audit tables | Phát triển nhanh hơn | Không truy vết được inventory issues | MVP thôi, thêm trước prod |
| Hardcode định dạng hóa đơn | Build ban đầu nhanh | Vi phạm compliance | Không bao giờ cho Việt Nam |

---

## Các Integration Gotchas

| Tích hợp | Sai Lầm Thường Gặp | Cách Tiếp Cận Đúng |
|----------|---------------------|---------------------|
| Crystal Reports + ASP.NET Core | .NET Core runtime được chọn | Sử dụng .NET 4.8 host hoặc server-side export |
| SQL Server + EF Core | Float cho tiền tệ | Sử dụng `decimal` với precision rõ ràng |
| E-invoice API | Bỏ qua specs cơ quan thuế | Đọc Nghị định 70/2025 + Thông tư 32/2025 |
| POS + Tồn kho | Separate systems với sync lag | Single transaction, real-time updates |
| IMEI Scanner | Barcode format mismatch | Hỗ trợ Code 128, QR, DataMatrix |

---

## Các Performance Traps

| Trap | Triệu chứng | Phòng ngừa | Khi nào Bị vỡ |
|------|-------------|------------|---------------|
| Full inventory scan per sale | Checkout chậm under load | Index on ProductId + Status | >50 bán hàng đồng thời |
| Không có connection pooling | Database connection exhaustion | Configure `MinPoolSize` | >100 users |
| Invoice data per-report query | Report generation timeout | Pre-aggregate in views | >10K đơn hàng |
| Category recursion không tối ưu | Category tree chậm | Sử dụng Path column hoặc CTE với index | >100 categories |
| Thiếu covering index | SELECT * inventory lookups | Thêm covering indexes | >10K sản phẩm |

---

## Các Sai Lầm Bảo Mật

| Sai lầm | Rủi ro | Phòng ngừa |
|---------|--------|------------|
| Lưu dữ liệu thẻ tín dụng | Vi phạm PCI DSS | Không bao giờ lưu PAN; sử dụng payment gateway |
| Không có role-based access on voids | Gian lận nhân viên | Yêu cầu manager approval cho refunds/voids |
| Logging IMEI + customer phone | Vi phạm GDPR/VN PDPD | Ẩn danh PII trong logs; giới hạn retention |
| Không có audit trail on price changes | Rò rỉ doanh thu | Log tất cả modifications về giá |
| SQL injection trong IMEI search | Compromised database | Chỉ parameterized queries |

---

## Các UX Pitfalls

| Cạm bẫy | Tác động lên User | Cách Tiếp Cận Tốt Hơn |
|---------|------------------|----------------------|
| Nhập IMEI như free text | 15 chữ số typos, checkout chậm | Barcode scanner với visual feedback |
| Không có offline mode | Không thể xử lý bán hàng khi mất internet | Queue transactions locally, sync sau |
| Return flow phức tạp | Staff tránh returns, policy violations | Guided wizard với reason codes |
| Date picker chung | Nhầm lẫn DD/MM vs MM/DD | Sử dụng `vi-VN` culture nhất quán |
| Hóa đơn chỉ bằng tiếng Anh | Khách hàng Việt phàn nàn | Hóa đơn tiếng Việt mặc định |

---

## Checklist "Trông Như Xong Nhưng Không"

- [ ] **Theo dõi IMEI:** Hệ thống chấp nhận IMEI trùng lặp — test với cùng IMEI nhập hai lần
- [ ] **Tồn kho:** Bán hàng đồng thời của item cuối cùng — race hai sales với quantity=1 khi stock=1
- [ ] **Tiền tệ:** `1234567.89` được parse đúng — không mất precision trên số lớn
- [ ] **Hóa đơn điện tử:** Truyền đến GDT thành công — verify trên cổng thông tin cơ quan thuế
- [ ] **Báo cáo:** Crystal Reports render trên clean server install — không chỉ dev machine
- [ ] **Trả hàng:** IMEI gốc được xác minh trước khi chấp nhận — ngăn gian lận
- [ ] **Đồng thời:** 10 bán hàng đồng thời cùng sản phẩm — không stock âm
- [ ] **Định dạng ngày:** `01/02/2026` được interpret đúng — test cả DD/MM và MM/DD

---

## Các Chiến Lược Phục Hồi

| Cạm bẫy | Chi phí Phục hồi | Các Bước Phục hồi |
|---------|------------------|-------------------|
| IMEI trùng lặp trong database | TRUNG BÌNH | Identify affected records, merge or delete, implement constraint |
| Bán quá tồn kho | CAO | Manual reconciliation, contact supplier, customer compensation |
| Hóa đơn không tuân thủ | CAO | Issue corrected invoices theo Nghị định 70/2025, potentially retax |
| Lỗi tính tiền tệ | TRUNG BÌNH | Recalculate tất cả transactions, issue corrected documents |
| Crystal Reports crash | THẤP | Verify runtime version, reinstall, check 32/64-bit match |
| Thiếu audit trail | CAO | Implement ngay bây giờ (không thể làm retrospective), establish baseline |

---

## Mapping Cạm Bẫy đến Giai đoạn

| Cạm bẫy | Giai đoạn Phòng ngừa | Xác minh |
|---------|----------------------|----------|
| Theo dõi IMEI/Serial | Giai đoạn 2: Tồn kho | Test duplicate prevention, blacklist check |
| Tồn kho nguyên tử | Giai đoạn 3: POS Bán hàng | Concurrent sale stress test |
| Tuân thủ hóa đơn điện tử | Giai đoạn 4: Thanh toán | Submit test invoice đến GDT sandbox |
| Định dạng tiền tệ | Giai đoạn 1: Nền tảng | Visual inspection của tất cả currency displays |
| Tích hợp Crystal Reports | Giai đoạn 5: Báo cáo | Clean server install test |
| Schema database | Giai đoạn 1: Nền tảng | Schema review, constraint verification |
| Audit trails | Giai đoạn 2: Tồn kho | Query audit table, verify tất cả movements logged |

---

## Tham Khảo Locale Việt Nam

### Vietnamese Culture: `vi-VN`

| Element | Format | Ví dụ |
|---------|--------|-------|
| Tiền tệ | Symbol suffix, dot separator | `1.234.567 ₫` |
| Ngày (ngắn) | DD/MM/yyyy | `26/03/2026` |
| Ngày (dài) | dd MMMM yyyy | `26 tháng 3 2026` |
| Thập phân | Comma separator | `1234,56` |
| Nghìn | Dot separator | `1.234.567` |

### Các Sai Lầm Thường Gặp

```csharp
// SAI: Sử dụng system culture
string price = total.ToString("c"); // Có thể là "$1,234.56"

// ĐÚNG: Vietnamese culture
var culture = CultureInfo.GetCultureInfo("vi-VN");
string price = total.ToString("c", culture); // "1.234.567 ₫"

// SAI: Float cho tiền
decimal price = 1234.56f; // Mất precision!

// ĐÚNG: Decimal với precision đủ
decimal price = 1234.56m;
```

### Các Quy Tắc Riêng của VND

- VND có **0 vị trí thập phân**
- Luôn hiển thị dưới dạng số nguyên: `1.234.567 ₫` không phải `1.234.567,00 ₫`
- Không bao giờ sử dụng cents/subunits
- Làm tròn đến 100 VND gần nhất cho giao dịch tiền mặt (thực tế phổ biến)

---

## Nguồn

- [Inventory Management Mistakes - Finale Inventory](https://www.finaleinventory.com/blog/inventory-management/5-inventory-management-mistakes-to-avoid) (2025-12)
- [Serialized Inventory for Cell Phone Stores - CellSmart POS](https://www.cellsmartpos.com/blog/cell-phone-serialized-inventory) (2024-05)
- [IMEI Based Inventory - Logic ERP](https://www.logicerp.com/blog/imei-based-inventory-and-billing-management-complete-step-by-step-tutorial/) (2026-01)
- [POS System Mistakes - CashierPOS](https://cashierpos.io/10-common-point-of-sale-system-mistakes/) (2026-03)
- [Database Schema for POS - DEV Community](https://dev.to/kamal_deeppareek_f5bb5d8/database-schema-design-for-pos-systems-5c9c) (2026-02)
- [Retail Database in SQL Server - Medium](https://medium.com/@bhargavakoya56/building-a-rock-solid-retail-database-from-zero-to-production-ready-in-sql-server-855baba3dd6e) (2025-08)
- [Crystal Reports .NET Core Integration - LinkedIn](https://www.linkedin.com/pulse/overcoming-net-core-limitations-integrating-crystal-reports-md-bayzid-qr0zf) (2024-07)
- [Crystal Reports 64-bit Issues - SAP Community](https://community.sap.com/t5/technology-q-a/problems-with-sap-crystal-reports-2025/qaq-p/14315102) (2026-01)
- [Vietnam E-Invoicing Decree 70/2025 - VATcalc](https://www.vatcalc.com/vietnam/vietnam-e-invoicing-updates-june-2025/) (2025-04)
- [Vietnam E-Invoice Updates - KTC Vietnam](https://ktcvietnam.com/news/important-changes-regarding-electronic-invoices-from-01-june-2025/) (2025-05)
- [Vietnam E-Invoice Circular 32/2025 - Expertis](https://en.expertis.vn/kb/kb-thue/thong-tu-32-2025-tt-btc) (2025-06)
- [Concurrency in EF Core - Developer's Voice](https://developersvoice.com/blog/database/ef-core-concurrency-architects-deep-dive/) (2025)
- [Optimistic vs Pessimistic Concurrency - Developer's Voice](https://developersvoice.com/blog/database/ef-core-concurrency-architects-deep-dive/) (2025)
- [Vietnamese Currency Formatting - Stack Overflow](https://stackoverflow.com/questions/12225182/how-to-format-a-string-as-vietnamese-currency) (2012-09)
- [Culture-Specific Formatting .NET - Toxigon](https://toxigon.com/culture-specific-formatting-in-net) (2025-03)

---

*Cạm bẫy nghiên cứu cho: PhoneShop - Hệ thống Quản lý Bán lẻ Điện thoại Di động Việt Nam*
*Nghiên cứu: 26-03-2026*
