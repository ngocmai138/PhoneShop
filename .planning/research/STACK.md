# Nghiên Cứu Ngăn Xếp Công Nghệ

**Lĩnh vực:** Hệ Thống POS Bán Lẻ Điện Thoại Di Động Việt Nam + Quản Lý Kho + Báo Cáo
**Nghiên cứu:** 26-03-2026
**Độ tin cậy:** CAO

## Ngăn Xếp Đề Xuất

### Framework Cốt Lõi

| Công nghệ | Phiên bản | Mục đích | Lý do đề xuất |
|------------|-----------|-----------|----------------|
| ASP.NET Core | 9.0 | Web framework | Đang sử dụng, .NET hiện đại, hỗ trợ dài hạn |
| Entity Framework Core | 9.0.x | ORM | Hỗ trợ SQL Server gốc, migrations code-first, bảng tạm thời |
| SQL Server | 2019+ | Cơ sở dữ liệu | Cơ sở hạ tầng hiện có, tuân thủ ACID cho dữ liệu tài chính |
| Bootstrap | 5.x | UI Framework | Tạo sẵn với ASP.NET Core, responsive, quen thuộc |

### Tầng Truy Cập Dữ Liệu

| Công nghệ | Phiên bản | Mục đích | Lý do đề xuất |
|------------|-----------|-----------|----------------|
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.x | SQL Server provider | Tối ưu cho SQL Server, khả năng phục hồi kết nối tích hợp |
| Microsoft.EntityFrameworkCore.Design | 9.0.x | Migrations/tooling | Cần thiết cho lệnh `dotnet ef` |
| Microsoft.EntityFrameworkCore.Tools | 9.0.x | Package Manager commands | Scaffold-DbContext, migrations |

### Báo Cáo (Quyết Định Quan Trọng)

| Công nghệ | Phiên bản | Mục đích | Lý do đề xuất |
|------------|-----------|-----------|----------------|
| **Tùy chọn A:** FastReport.OpenSource | Mới nhất | Tạo báo cáo | Miễn phí, tương thích .NET Core, mã nguồn mở |
| **Tùy chọn B:** SSRS2.NETCore | Mới nhất | Kết xuất RDLC | Tương thích 100% RDLC, nếu có RDLC files |
| **Tùy chọn C:** CrystalReportsRunner | 1.0.x | Cầu nối Crystal Reports | Nếu BẮT BUỘC giữ .rpt files |

**QUAN TRỌNG:** Crystal Reports KHÔNG hỗ trợ .NET Core. SAP không có kế hoạch hỗ trợ. Xem phần "Thực tế Crystal Reports" bên dưới.

### Thư Viện Hỗ Trợ

| Thư viện | Phiên bản | Mục đích | Khi nào sử dụng |
|-----------|-----------|-----------|------------------|
| AutoMapper | 13.x | Ánh xạ đối tượng | Chuyển đổi DTO sang Entity |
| FluentValidation | 11.x | Xác thực đầu vào | Tất cả xác thực đầu vào người dùng |
| Serilog.AspNetCore | 8.x | Ghi log có cấu trúc | Ghi log production |
| Microsoft.Extensions.Caching.SqlServer | 9.0.x | Bộ nhớ đệm đầu ra | Tối ưu hiệu suất |

### Công Cụ Phát Triển

| Công cụ | Mục đích | Ghi chú |
|---------|-----------|---------|
| Visual Studio 2022/2023 | IDE | Đảm bảo cài workload .NET 9 |
| SQL Server Management Studio | Quản lý DB | Cho truy vấn thủ công, backup |
| dotnet-ef | CLI migrations | `dotnet tool install --global dotnet-ef` |

---

## Thực Tế Crystal Reports

**SAP Crystal Reports KHÔNG hỗ trợ .NET Core/.NET 5+.**

Đây là ràng buộc cứng từ SAP. Họ sử dụng các thành phần COM không tương thích với .NET hiện đại.

### Các Tùy Chọn Của Bạn (Được Xếp Hạng Theo Chi Phí)

| Tùy chọn | Công sức | Chi phí | Ghi chú |
|----------|-----------|---------|----------|
| **1. Di chuyển sang FastReport** | Trung bình | Miễn phí | Con đường tốt nhất dài hạn; viết lại báo cáo |
| **2. Sử dụng SSRS2.NETCore** | Thấp | Trả phí | Nếu có files RDLC (định dạng ReportViewer) |
| **3. CrystalReportsRunner** | Thấp | Miễn phí (giới hạn) | Chỉ Windows; tiến trình riêng biệt + named pipes |
| **4. Giữ .NET 4.8 API riêng** | Cao | Miễn phí | Reverse proxy; quá mức cho dự án tiết kiệm |

**Khuyến nghị cho Hồ Sơ Tiết Kiệm:** Bắt đầu với **FastReport.OpenSource**. Nó miễn phí, được duy trì tích cực và được thiết kế cho .NET Core. Bạn sẽ cần tạo lại các Crystal Reports hiện có dưới dạng mẫu FastReport.

---

## Cài Đặt

```bash
# Gói cốt lõi (đã có trong ASP.NET Core 9 template)
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design

# Gói hỗ trợ
dotnet add package AutoMapper
dotnet add package FluentValidation.AspNetCore
dotnet add package Serilog.AspNetCore
dotnet add package Microsoft.Extensions.Caching.SqlServer

# BÁO CÁO - Chọn MỘT:
# Tùy chọn A: FastReport (ĐỀ XUẤT)
dotnet add package FastReport.OpenSource
dotnet add package FastReport.OpenSource.Export.Pdf

# Tùy chọn B: Nếu bạn bắt buộc dùng Crystal Reports
dotnet add package CrystalReportsRunner
```

---

## Các Phương Án Thay Thế

| Danh mục | Đề xuất | Thay thế | Khi nào dùng thay thế |
|----------|----------|-----------|------------------------|
| ORM | EF Core | Dapper | Chỉ khi cần SQL thuần cho báo cáo |
| Báo cáo | FastReport.OpenSource | DevExpress Reports | Chỉ khi ngân sách cho phép ($1k+/dev) |
| Báo cáo | FastReport.OpenSource | Stimulsoft | Chỉ khi cần công cụ thiết kế cross-platform |
| Ghi log | Serilog | Application Insights | Chỉ khi đã host trên Azure |
| Xác thực | FluentValidation | Data Annotations | Dùng FluentValidation cho quy tắc POS phức tạp |

---

## Không Nên Sử Dụng

| Tránh | Tại sao | Sử dụng thay thế |
|--------|---------|-------------------|
| CrystalDecisions.CrystalReports.* | Không hỗ trợ .NET Core, phụ thuộc COM 32-bit, runtime 500MB+ | FastReport.OpenSource |
| System.Drawing (GDI+) | Vấn đề cross-platform, rò rỉ bộ nhớ | SkiaSharp hoặc HTML-to-PDF (IronPDF) |
| Microsoft.EntityFrameworkCore.InMemory | Không phù hợp cho dữ liệu POS production | SQL Server LocalDB cho dev |
| Truy vấn ADO.NET thuần (cho CRUD) | Mất lợi ích EF Core | EF Core với AsNoTracking() cho đọc |
| Session state cho dữ liệu | Không mở rộng được | Database-backed state hoặc Redis |
| ViewBag/ViewData | Không type-safe | ViewModels strongly-typed |

---

## Mẫu Ngăn Xếp Theo Biến Thể

**Nếu phải giữ Crystal Reports hiện có (.rpt files):**
- Sử dụng CrystalReportsRunner (chỉ Windows)
- Chấp nhận thêm độ phức tạp triển khai
- Cân nhắc con đường di chuyển dài hạn

**Nếu bắt đầu mới (greenfield):**
- Sử dụng FastReport.OpenSource từ đầu
- Thiết kế báo cáo dưới dạng code hoặc dùng FastReport Designer Community Edition
- Xuất ra PDF để in

**Nếu có RDLC/ReportViewer reports hiện có:**
- Sử dụng SSRS2.NETCore cho tương thích 100%
- Trả phí nhưng không cần viết lại báo cáo

---

## Tương Thích Phiên Bản

| Gói | Tương thích với | Ghi chú |
|------|------------------|---------|
| EF Core 9.0.x | .NET 9 | Ngăn xếp LTS hiện tại |
| Microsoft.EntityFrameworkCore.SqlServer 9.0.x | EF Core 9.0.x | Dùng phiên bản khớp chính xác |
| AutoMapper 13.x | .NET 6+ | Hoạt động với .NET 9 |
| FluentValidation 11.x | .NET 6+ | Hoạt động với .NET 9 |
| FastReport.OpenSource | .NET 6+ | Hoạt động với .NET 9 |
| CrystalReportsRunner 1.0.x | .NET Framework 4.8 (bên ngoài) + .NET Core | Chỉ Windows |

---

## Cân Nhắc Bản Địa Hóa Việt Nam

Cho phần mềm kinh doanh Việt Nam, thêm các gói này:

| Gói | Mục đích |
|------|-----------|
| IStringLocalizer tích hợp | Bản địa hóa chuỗi UI |
| System.Globalization | Định dạng số/tiền tệ Việt Nam (VND) |

```csharp
// appsettings.json - Văn hóa Việt Nam
{
  "Cultures": {
    "vi-VN": {
      "NumberFormat": {
        "CurrencyDecimalDigits": 0,
        "CurrencySymbol": "₫"
      }
    }
  }
}
```

---

## Mẫu Kiến Trúc Cho POS/Kho

### Đề xuất: Kiến Trúc Phân Lớp Đơn Giản (Tiết Kiệm)

```
PhoneShop/
├── Controllers/          # Presentation (mỏng)
├── Models/               # Domain entities
├── Data/                 # DbContext, cấu hình
├── Services/             # Logic nghiệp vụ
├── ViewModels/           # DTOs cho views
├── Reports/              # FastReport templates
└── wwwroot/
```

### Các Mẫu Quan Trọng

1. **Mẫu Repository (Tùy chọn cho Tiết Kiệm)**
   - Inject DbContext trực tiếp có thể chấp nhận được cho nhóm nhỏ
   - Thêm repositories chỉ khi có nhiều consumers của cùng entities

2. **Kiểm Soát Đồng Thời Cho Kho**
   - Dùng đồng thời lạc quan với `[Timestamp]` hoặc `IsRowVersion()`
   - Quan trọng cho kịch bản POS đa người dùng

3. **Ranh Giới Giao Dịch**
   - Dùng giao dịch rõ ràng cho bán hàng ảnh hưởng đến kho
   - Mẫu `Database.BeginTransaction()` của EF Core

---

## Nguồn

- [EF Core 9 Documentation](https://learn.microsoft.com/en-us/ef/core/) — Mẫu Entity Framework Core
- [EF Core Query Performance](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying) — Hướng dẫn tối ưu
- [Crystal Reports .NET Core Limitation](https://learn.microsoft.com/en-us/answers/questions/480438/asp-net-core-crystal-reports-integration) — Xác nhận chính thức
- [CrystalReportsRunner GitHub](https://github.com/gerardo-lijs/CrystalReportsRunner) — Giải pháp cầu nối .NET Core
- [FastReport Open Source](https://fastreports.github.io/FastReport/) — Thay thế .NET Core miễn phí
- [Inventory Management System Sample](https://github.com/3laaerfan/InventorySystem) — Mẫu .NET 9 + EF Core
- [FluentPOS](https://github.com/chhinsras/fluentpos) — Tham chiếu kiến trúc POS mô-đun

---

*Nghiên cứu ngăn xếp cho: Hệ Thống POS Bán Lẻ Điện Thoại Di Động Việt Nam + Quản Lý Kho + Báo Cáo*
*Nghiên cứu: 26-03-2026*
*Độ tin cậy: CAO*
