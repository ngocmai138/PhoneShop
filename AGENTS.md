# AGENTS.md - Hướng Dẫn Phát Triển PhoneShop

Tài liệu này cung cấp hướng dẫn cho các AI agents làm việc trong codebase này.

## Tổng Quan Dự Án

**PhoneShop** là ứng dụng web ASP.NET Core 9.0 MVC.

## Các Lệnh Build

```bash
# Build project
dotnet build

# Build cấu hình Release
dotnet build --configuration Release

# Clean và rebuild
dotnet clean && dotnet build

# Chạy ứng dụng
dotnet run

# Chạy với URL cụ thể
dotnet run --urls "http://localhost:5000"
```

## Các Lệnh Test

```bash
# Chạy tất cả tests (nếu có test project)
dotnet test

# Chạy một test duy nhất
dotnet test --filter "FullyQualifiedName~TestClassName.TestMethodName"

# Chạy tests với coverage
dotnet test --collect:"XPlat Code Coverage"

# Chạy tests ở chế độ Release
dotnet test --configuration Release
```

## Quy Tắc Viết Code

### Quy Ước Chung

- Target Framework: .NET 9.0
- Ngôn ngữ: Latest (implicit)
- Nullable: Bật (`<Nullable>enable</Nullable>`)
- Implicit Usings: Bật

### Tổ Chức File

- Controllers: thư mục `Controllers/`
- Models: thư mục `Models/`
- Views: thư mục `Views/`
- Static assets: thư mục `wwwroot/`

### Quy Ước Đặt Tên

| Element | Quy ước | Ví dụ |
|---------|----------|-------|
| Classes | PascalCase | `HomeController`, `ErrorViewModel` |
| Properties | PascalCase | `RequestId`, `ShowRequestId` |
| Methods | PascalCase | `Index()`, `Privacy()` |
| Private fields | _camelCase với dấu gạch dưới | `_logger` |
| Parameters | camelCase | `ILogger<T> logger` |
| Namespaces | PascalCase | `PhoneShop.Controllers` |
| Files | Giống tên class | `HomeController.cs` |

### Định Dạng C#

- Sử dụng file-scoped namespaces (không có dấu ngoặc nhọn quanh namespace)
- Dấu ngoặc nhọn trên dòng mới cho classes/methods
- Sử dụng expression-bodied members khi phù hợp
- Tránh qualifier `this.`

```csharp
// ĐÚNG
namespace PhoneShop.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
}

// TRÁNH
namespace PhoneShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> logger;
        public HomeController(ILogger<HomeController> logger)
        {
            this.logger = logger;
        }
    }
}
```

### Nullable Reference Types

- Sử dụng `?` cho nullable reference types
- Sử dụng null-coalescing và null-conditional operators khi an toàn
- Khởi tạo collection properties với empty collections, không phải null

```csharp
// ĐÚNG
public string? RequestId { get; set; }

// ĐÚNG - property với expression body
public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
```

### Dependency Injection

- Sử dụng constructor injection cho services
- Sử dụng `ILogger<T>` cho logging

```csharp
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
}
```

### ASP.NET Core MVC Patterns

- Tuân theo MVC naming chuẩn: `{Controller}/{Action}/{id?}`
- Sử dụng controller attributes cho routing và HTTP methods
- Trả về `IActionResult` hoặc result types cụ thể
- Sử dụng view models cho strongly-typed views

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

### Xử Lý Lỗi

- Sử dụng try-catch cho expected exceptions
- Log errors sử dụng `ILogger`
- Sử dụng `ProblemDetails` hoặc custom error views
- Xử lý cả development và production environments

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
```

### Using Statements

- Dựa vào implicit usings từ `Microsoft.NET.Sdk.Web`
- Chỉ import rõ ràng các namespaces không implicit
- Sử dụng global usings cho các namespaces thường dùng nếu cần

### Razor Views

- Sử dụng strongly-typed models (`@model`, `@model Type`)
- Ưu tiên tag helpers hơn HTML helpers
- Sử dụng ViewImports cho namespace imports

```csharp
@using PhoneShop
@using PhoneShop.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

### Attributes

- Sử dụng attributes phù hợp cho caching, authorization, routing
- Áp dụng `[ResponseCache]` cho response caching behavior

```csharp
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult Error()
{
    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
```

## Kiểm Tra Chất Lượng

Sau khi thay đổi, chạy:

```bash
# Build để xác minh không có lỗi compilation
dotnet build

# Format code
dotnet format

# Chạy analyzer (nếu được cấu hình)
dotnet build
```

## Các Mẫu Phổ Biến

### View Model Pattern

```csharp
namespace PhoneShop.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
```

### Logging Pattern

```csharp
_logger.LogInformation("Action {ActionName} executed", nameof(Index));
_logger.LogError(exception, "Error in {Method}", nameof(MyMethod));
```

### Environment-Specific Configuration

- Development: `appsettings.Development.json`
- Production: `appsettings.json`
- Sử dụng `IConfiguration` hoặc `IOptions<T>` pattern cho settings
