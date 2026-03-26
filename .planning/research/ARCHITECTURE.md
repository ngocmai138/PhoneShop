# Nghiên Cứu Kiến Trúc

**Lĩnh vực:** Hệ thống Quản lý Bán hàng Điện thoại Di động (Bán lẻ/Tồn kho)
**Nghiên cứu:** 26 tháng 3, 2026
**Độ tin cậy:** TRUNG BÌNH-CAO

## Kiến Trúc Chuẩn

### Tổng Quan Hệ Thống

Đối với hệ thống quản lý bán hàng điện thoại di động Việt Nam với ASP.NET Core 9.0 MVC, SQL Server và Crystal Reports, kiến trúc được khuyến nghị là **Kiến trúc Phân lớp với mẫu Service/Repository**, được điều chỉnh để xử lý phụ thuộc .NET Framework của Crystal Reports thông qua cách tiếp cận proxy.

```
┌─────────────────────────────────────────────────────────────────────┐
│                        Tầng Trình Bày (Presentation Layer)          │
├─────────────────────────────────────────────────────────────────────┤
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐│
│  │ Controllers │  │   Views     │  │  ViewModels │  │   Báo Cáo   ││
│  │  (MVC)      │  │  (Razor)    │  │             │  │  (Crystal)  ││
│  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘│
├─────────┴────────────────┴────────────────┴───────────────────────┤
│                        Tầng Dịch Vụ (Service Layer)                  │
├─────────────────────────────────────────────────────────────────────┤
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │         Dịch Vụ Ứng Dụng (Business Logic & Điều phối)       │   │
│  │  InventoryService | SalesService | ServiceService | ReportService │ │
│  └──────────────────────────┬──────────────────────────────────┘    │
├──────────────────────────────┴───────────────────────────────────────┤
│                        Tầng Truy Cập Dữ Liệu (Data Access Layer)     │
├─────────────────────────────────────────────────────────────────────┤
│  ┌──────────────────┐  ┌───────────────────────────────────────┐   │
│  │  Đơn Vị Công Việc │  │         Repository Interfaces          │   │
│  │  (Transaction)   │  │  IProductRepo | IOrderRepo | etc.     │   │
│  └────────┬─────────┘  └───────────────────┬───────────────────┘   │
│           │                                  │                        │
│  ┌────────┴─────────────────────────────────┴─────────┐              │
│  │              EF Core DbContext (SQL Server)       │              │
│  └───────────────────────────────────────────────────┘              │
├─────────────────────────────────────────────────────────────────────┤
│                        Tầng Miền (Domain Layer)                     │
├─────────────────────────────────────────────────────────────────────┤
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐               │
│  │  Entities    │  │  Value Objs  │  │  Aggregates  │               │
│  │  Product     │  │  Money       │  │  Inventory   │               │
│  │  Order       │  │  PhoneNumber │  │  Sales       │               │
│  │  Customer    │  │  Address     │  │  Service     │               │
│  └──────────────┘  └──────────────┘  └──────────────┘               │
└─────────────────────────────────────────────────────────────────────┘
```

### Trách Nhiệm Các Thành Phần

| Thành phần | Trách nhiệm | Triển khai điển hình |
|------------|-------------|------------------------|
| Controllers | Xử lý HTTP request, routing, chọn view | ASP.NET Core MVC Controllers |
| ViewModels | Trạng thái UI, validation, chuyển dữ liệu đến views | POCO classes với DataAnnotations |
| Application Services | Điều phối business logic, quản lý transaction | Service classes với business rules |
| Repositories | Trừu tượng hóa truy cập dữ liệu, CRUD operations | Generic + specific repositories |
| Unit of Work | Điều phối transaction qua các repositories | DbContext wrapper |
| Domain Entities | Đối tượng nghiệp vụ với behavior | Classes với navigation properties |
| Report Service | Tạo báo cáo, tích hợp Crystal Reports | Proxy đến .NET Framework service |

## Cấu Trúc Dự Án Được Khuyến Nghị

Cho ASP.NET Core 9.0 MVC với tích hợp Crystal Reports:

```
PhoneShop/
├── PhoneShop.sln
│
├── src/
│   └── PhoneShop.Web/                    # Ứng Dụng MVC Chính
│       ├── Controllers/                   # MVC Controllers
│       │   ├── HomeController.cs
│       │   ├── ProductsController.cs
│       │   ├── SalesController.cs
│       │   ├── InventoryController.cs
│       │   ├── ServicesController.cs
│       │   └── ReportsController.cs
│       │
│       ├── Models/                        # Domain Entities
│       │   ├── Entities/
│       │   │   ├── Product.cs
│       │   │   ├── Stock.cs
│       │   │   ├── Import.cs
│       │   │   ├── Sale.cs
│       │   │   ├── SaleDetail.cs
│       │   │   ├── Service.cs
│       │   │   ├── ServiceDetail.cs
│       │   │   ├── Return.cs
│       │   │   ├── Customer.cs
│       │   │   └── User.cs
│       │   │
│       │   └── ValueObjects/
│       │       ├── Money.cs
│       │       ├── PhoneNumber.cs
│       │       └── Address.cs
│       │
│       ├── ViewModels/                     # DTOs cho Views
│       │   ├── ProductViewModel.cs
│       │   ├── SaleViewModel.cs
│       │   └── ReportViewModel.cs
│       │
│       ├── Services/                      # Application Services
│       │   ├── Interfaces/
│       │   │   ├── IProductService.cs
│       │   │   ├── IInventoryService.cs
│       │   │   ├── ISalesService.cs
│       │   │   ├── IServiceManagementService.cs
│       │   │   └── IReportService.cs
│       │   │
│       │   └── Implementations/
│       │       ├── ProductService.cs
│       │       ├── InventoryService.cs
│       │       ├── SalesService.cs
│       │       ├── ServiceManagementService.cs
│       │       └── ReportService.cs
│       │
│       ├── Data/                          # Data Access Layer
│       │   ├── PhoneShopDbContext.cs
│       │   │
│       │   ├── Repositories/
│       │   │   ├── Interfaces/
│       │   │   │   ├── IGenericRepository.cs
│       │   │   │   ├── IProductRepository.cs
│       │   │   │   └── ISaleRepository.cs
│       │   │   │
│       │   │   └── Implementations/
│       │   │       ├── GenericRepository.cs
│       │   │       ├── ProductRepository.cs
│       │   │       └── SaleRepository.cs
│       │   │
│       │   └── UnitOfWork/
│       │       ├── IUnitOfWork.cs
│       │       └── UnitOfWork.cs
│       │
│       ├── Views/                         # Razor Views
│       │   ├── Home/
│       │   ├── Products/
│       │   ├── Sales/
│       │   ├── Inventory/
│       │   ├── Services/
│       │   └── Reports/
│       │
│       ├── Reports/                       # Crystal Reports
│       │   ├── SalesReport.rpt
│       │   ├── InventoryReport.rpt
│       │   └── ServiceReport.rpt
│       │
│       ├── Middleware/                    # Custom Middleware
│       │
│       ├── Program.cs                     # App configuration
│       │
│       └── appsettings.json
│
├── tests/
│   └── PhoneShop.Tests/
│       ├── Services/
│       └── Repositories/
│
└── PhoneShop.Reports/                     # .NET Framework 4.x Report Service
    ├── ReportService.cs                    # Crystal Reports generation
    └── Controllers/
        └── ReportApiController.cs          # Web API for report delivery
```

### Lý Do Cấu Trúc Này

- **PhoneShop.Web/Controllers/**: ASP.NET Core MVC controllers xử lý HTTP requests và trả về views/API responses. Giữ controllers mỏng (routing + chọn view) là điều thiết yếu.
- **PhoneShop.Web/Models/Entities/**: Domain entities đại diện cho đối tượng nghiệp vụ. Ánh xạ 1:1 với database tables nhưng chứa domain behavior.
- **PhoneShop.Web/Services/**: Application services đóng gói business logic. Controllers phụ thuộc vào services, không phải repositories.
- **PhoneShop.Web/Data/Repositories/**: Repository pattern trừu tượng hóa EF Core, cho phép testability và thay đổi database trong tương lai.
- **PhoneShop.Web/Data/UnitOfWork/**: Điều phối transactions qua nhiều repositories.
- **PhoneShop.Web/Reports/**: Crystal Reports .rpt files được lưu ở đây.
- **PhoneShop.Reports/**: Project .NET Framework riêng biệt để xử lý Crystal Reports (do không tương thích .NET Core).

## Các Mẫu Kiến Trúc

### Mẫu 1: MVC (Model-View-Controller)

**Là gì:** Mẫu kiến trúc tách biệt giao diện người dùng (Views), logic nghiệp vụ (Controllers/Services), và dữ liệu (Models).

**Khi nào dùng:** Ứng dụng web tiêu chuẩn với UI render phía server. ASP.NET Core MVC là nền tảng.

**Trade-offs:**
- Ưu điểm: Phân tách rõ ràng, routing có sẵn, Razor views, hệ sinh thái trưởng thành
- Nhược điểm: Quản lý view state, mô hình postback có thể cảm thấy lỗi thời so với SPAs

**Ví dụ:**
```csharp
// Controller - xử lý HTTP, ủy thác cho service
public class SalesController : Controller
{
    private readonly ISalesService _salesService;

    public SalesController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _salesService.PrepareSaleViewModelAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SaleViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _salesService.CreateSaleAsync(model);
        return RedirectToAction(nameof(Index));
    }
}
```

### Mẫu 2: Repository + Unit of Work

**Là gì:** Repository pattern trừu tượng hóa truy cập dữ liệu; Unit of Work điều phối transactions qua các repositories.

**Khi nào dùng:** Bất kỳ ứng dụng nào sử dụng EF Core nơi bạn muốn testability và trừu tượng hóa DbContext.

**Trade-offs:**
- Ưu điểm: Testability, truy cập dữ liệu độc lập database, quản lý transaction
- Nhược điểm: Có thể là quá mức cho simple CRUD; EF Core đã là một abstraction

**Ví dụ:**
```csharp
// Generic Repository Interface
public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}

// Unit of Work Interface
public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    ISaleRepository Sales { get; }
    IStockRepository Stock { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

// Implementation
public class UnitOfWork : IUnitOfWork
{
    private readonly PhoneShopDbContext _context;
    private IProductRepository? _products;
    private ISaleRepository? _sales;

    public UnitOfWork(PhoneShopDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products => 
        _products ??= new ProductRepository(_context);

    public ISaleRepository Sales => 
        _sales ??= new SaleRepository(_context);

    public async Task<int> SaveChangesAsync() => 
        await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync() => 
        await _context.Database.BeginTransactionAsync();
}
```

### Mẫu 3: Domain-Driven Design Aggregates

**Là gì:** Tổ chức các entities liên quan thành aggregates với root entity kiểm soát truy cập.

**Khi nào dùng:** Miền nghiệp vụ phức tạp với yêu cầu nhất quán transaction. Inventory và Sales là các aggregates tự nhiên.

**Trade-offs:**
- Ưu điểm: Thực thi business invariants, ranh giới transaction rõ ràng, rich domain model
- Nhược điểm: Yêu cầu domain modeling trước, có thể phức tạp cho simple CRUD

**Ví dụ:**
```csharp
// Inventory Aggregate Root
public class Inventory : BaseEntity
{
    public int ProductId { get; private set; }
    public Product Product { get; private set; } = null!;
    public int Quantity { get; private set; }
    public int ReservedQuantity { get; private set; }
    
    public int AvailableQuantity => Quantity - ReservedQuantity;

    public void Import(int quantity, decimal unitCost)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Import quantity must be positive");
            
        Quantity += quantity;
        AddDomainEvent(new InventoryImportedEvent(ProductId, quantity, unitCost));
    }

    public bool Reserve(int quantity)
    {
        if (quantity > AvailableQuantity)
            return false;
            
        ReservedQuantity += quantity;
        return true;
    }

    public void CommitReservation(int quantity)
    {
        ReservedQuantity -= quantity;
        Quantity -= quantity;
    }
}

// Sales Order Aggregate Root
public class Sale : BaseEntity
{
    public Guid Id { get; private set; }
    public int CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public SaleStatus Status { get; private set; }
    public List<SaleDetail> Details { get; private set; } = new();
    public decimal TotalAmount => Details.Sum(d => d.LineTotal);

    public void AddLine(int productId, int quantity, decimal unitPrice)
    {
        if (Status != SaleStatus.Draft)
            throw new InvalidOperationException("Can only modify draft sales");

        var detail = new SaleDetail(productId, quantity, unitPrice);
        Details.Add(detail);
    }

    public void Confirm(IInventoryService inventory)
    {
        foreach (var detail in Details)
        {
            if (!inventory.ReserveStock(detail.ProductId, detail.Quantity))
                throw new InsufficientStockException(detail.ProductId);
        }
        Status = SaleStatus.Confirmed;
    }
}
```

### Mẫu 4: Service Layer (Application Services)

**Là gì:** Application services điều phối use cases, phối hợp giữa các repositories, và chứa business logic không thuộc về entities.

**Khi nào dùng:** Luôn luôn trong kiến trúc phân lớp. Services là entry point cho business logic sau controllers.

**Trade-offs:**
- Ưu điểm: Giữ controllers mỏng, đóng gói các operations phức tạp, ranh giới transaction
- Nhược điểm: Có thể trở thành "god services" nếu không được scope đúng cách

**Ví dụ:**
```csharp
public class SalesService : ISalesService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public SalesService(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<SaleDto> CreateSaleAsync(CreateSaleRequest request)
    {
        await _unitOfWork.BeginTransactionAsync();
        
        try
        {
            var sale = new Sale(_currentUser.UserId, request.CustomerId);
            
            foreach (var item in request.Items)
            {
                sale.AddLine(item.ProductId, item.Quantity, item.UnitPrice);
            }

            await _unitOfWork.Sales.AddAsync(sale);
            
            // Update stock
            var inventory = await _unitOfWork.Inventory.GetByProductIdAsync(request.Items.First().ProductId);
            inventory.CommitReservation(request.Items.Sum(i => i.Quantity));

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return MapToDto(sale);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
```

### Mẫu 5: Crystal Reports Proxy Architecture

**Là gì:** Do Crystal Reports không tương thích với .NET Core, sử dụng một .NET Framework 4.x service làm proxy cho việc tạo báo cáo.

**Khi nào dùng:** Khi bạn phải sử dụng Crystal Reports hiện có hoặc ưa thích nó hơn các alternatives.

**Trade-offs:**
- Ưu điểm: Có thể sử dụng .rpt files hiện có, kinh nghiệm phát triển Crystal Reports quen thuộc
- Nhược điểm: Yêu cầu service riêng, thêm complexity về infrastructure, chỉ Windows deployment

**Các Tùy Chọn Triển Khai:**

1. **Separate Web API Service (.NET Framework 4.x)**
```
┌─────────────────┐      ┌─────────────────────────────┐
│   PhoneShop.Web  │─────▶│   PhoneShop.Reports.API    │
│   (.NET 9 MVC)  │ HTTP │   (.NET Framework 4.x)    │
│                  │      │   - Crystal Reports SDK    │
│                  │      │   - Report generation      │
└─────────────────┘      └─────────────────────────────┘
```

2. **Report Service Interface (trong MVC app)**
```csharp
public interface IReportService
{
    Task<byte[]> GenerateReportAsync(ReportRequest request);
}

public class ReportService : IReportService
{
    private readonly HttpClient _reportApiClient;

    public ReportService(HttpClient reportApiClient)
    {
        _reportApiClient = reportApiClient;
    }

    public async Task<byte[]> GenerateReportAsync(ReportRequest request)
    {
        var response = await _reportApiClient.PostAsJsonAsync(
            "/api/reports/generate", request);
        return await response.Content.ReadAsByteArrayAsync();
    }
}

// Report API Controller (.NET Framework)
public class ReportApiController : ApiController
{
    [Route("api/reports/generate")]
    public HttpResponseMessage Generate(ReportRequest request)
    {
        var reportPath = GetReportPath(request.ReportName);
        var report = new ReportDocument();
        report.Load(reportPath);
        
        // Set parameters, data source
        report.SetDataSource(GetReportData(request));
        
        var format = GetExportFormat(request.Format);
        var stream = report.ExportToStream(format);
        
        return new HttpResponseMessage()
        {
            Content = new StreamContent(stream)
        };
    }
}
```

## Luồng Dữ Liệu

### Luồng Request

```
[User Browser]
    │
    ▼
[ASP.NET Core MVC Controller]
    │  - Route matching
    │  - Authentication/Authorization
    │  - Model binding
    ▼
[Application Service]
    │  - Business logic validation
    │  - Transaction management
    │  - Domain operations
    ▼
[Unit of Work]
    │  - Begin transaction
    │  - Coordinate repositories
    ▼
[Repository]
    │  - EF Core queries
    │  - Change tracking
    ▼
[DbContext → SQL Server]
    │
    ▼
[Response Path]
    ◀── [ViewModel] ◀── [Service] ◀── [Repository]
    │
    ▼
[Razor View → HTML Response]
```

### Các Luồng Dữ Liệu Chính

1. **Luồng Tạo Đơn Hàng:**
   ```
   POST /Sales/Create → SalesController.Create() 
       → SalesService.CreateSaleAsync()
           → UnitOfWork.Sales.AddAsync(sale)
           → UnitOfWork.Inventory.ReserveStock()
           → UnitOfWork.SaveChangesAsync()
           → UnitOfWork.CommitTransactionAsync()
   ```

2. **Luồng Tạo Báo Cáo:**
   ```
   POST /Reports/SalesReport → ReportsController.Generate()
       → ReportService.GenerateReportAsync()
           → HTTP POST to PhoneShop.Reports.API
               → Crystal Reports processing
               → Export to PDF/Excel
           → Return PDF/Excel bytes
   ```

3. **Luồng Nhập Kho:**
   ```
   POST /Inventory/Import → InventoryController.Import()
       → InventoryService.ProcessImportAsync()
           → Create Import record
           → Update Product stock (Quantity += amount)
           → UnitOfWork.SaveChangesAsync()
   ```

## Cân Nhắc Mở Rộng

| Quy mô | Điều chỉnh kiến trúc |
|--------|---------------------|
| 0-100 users | Kiến trúc phân lớp tiêu chuẩn là đủ. Single SQL Server instance. |
| 100-1K users | Thêm read replicas cho báo cáo. Cân nhắc caching dữ liệu thường xuyên truy cập. |
| 1K-10K users | Triển khai tối ưu hóa query. Thêm chiến lược database indexing. Cân nhắc CQRS cho báo cáo. |
| 10K+ users | Tách biệt read/write databases (CQRS). Cân nhắc phân rã microservices. |

### Ưu tiên Mở Rộng

1. **Bottle neck đầu tiên:** Database queries (N+1, missing indexes)
   - Sửa: Thêm AsNoTracking(), includes đúng cách, database indexes

2. **Bottle neck thứ hai:** Report generation blocking requests
   - Sửa: Background job processing cho large reports, tách report service

## Các Anti-Patterns

### Anti-Pattern 1: Fat Controllers

**Những gì người ta làm:** Đặt business logic trực tiếp trong controller actions.

**Tại sao sai:** Controllers trở nên khó test, business logic bị trùng lặp, vi phạm single responsibility.

**Làm thế này thay vì:**
```csharp
// SAI
public class SalesController : Controller
{
    public async Task<IActionResult> Create(SaleViewModel model)
    {
        var sale = new Sale();
        sale.CustomerId = model.CustomerId;
        foreach (var item in model.Items)
        {
            var product = _context.Products.Find(item.ProductId);
            if (product.Stock < item.Quantity)
                return BadRequest("Insufficient stock");
            // ... more logic
        }
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();
        return View();
    }
}

// ĐÚNG
public class SalesController : Controller
{
    private readonly ISalesService _salesService;
    
    public async Task<IActionResult> Create(SaleViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
            
        await _salesService.CreateSaleAsync(model);
        return RedirectToAction(nameof(Index));
    }
}
```

### Anti-Pattern 2: Repository Over-Engineering

**Những gì người ta làm:** Tạo repository cho mọi entity với full CRUD khi EF Core là đủ.

**Tại sao sai:** Thêm complexity không có lợi ích; EF Core BẢN THÂN nó là một repository.

**Làm thế này thay vì:** Chỉ sử dụng generic repository nếu bạn cần:
- Thay đổi được data sources (EF Core ↔ MongoDB)
- Testability với in-memory data
- Query abstraction phức tạp vượt quá IQueryable

Cho simple CRUD, sử dụng DbContext trực tiếp trong services.

### Anti-Pattern 3: Anemic Domain Model

**Những gì người ta làm:** Entities chỉ là data containers không có behavior.

**Tại sao sai:** Business logic phân tán trong services, invariants không được thực thi, anemic domain.

**Làm thế này thay vì:**
```csharp
// SAI - Anemic
public class Sale
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<SaleDetail> Details { get; set; }
}
public class SaleService
{
    public void ConfirmSale(Sale sale)
    {
        if (sale.Details.Sum(d => d.Quantity) == 0)
            throw new Exception("Empty sale");
        sale.Status = SaleStatus.Confirmed;
    }
}

// ĐÚNG - Rich Domain
public class Sale
{
    public SaleStatus Status { get; private set; }
    public List<SaleDetail> Details { get; private set; }
    
    public void Confirm()
    {
        if (!Details.Any())
            throw new InvalidOperationException("Cannot confirm empty sale");
        Status = SaleStatus.Confirmed;
    }
}
```

### Anti-Pattern 4: Crystal Reports Direct Integration Attempt

**Những gì người ta làm:** Cố thêm Crystal Reports NuGet package trực tiếp vào .NET Core project.

**Tại sao sai:** Crystal Reports SDK không tương thích với .NET Core. Sẽ gây runtime errors hoặc missing dependencies.

**Làm thế này thay vì:** Sử dụng kiến trúc proxy (separate .NET Framework service) hoặc chuyển sang alternatives như:
- DevExpress Reporting (native .NET Core support)
- Stimulsoft Reports
- SQL Server Reporting Services (SSRS) via web API
- RDLC Reports

## Các Điểm Tích Hợp

### Các Dịch Vụ Bên Ngoài

| Dịch vụ | Mẫu Tích Hợp | Ghi chú |
|---------|--------------|---------|
| Crystal Reports | HTTP API Proxy | Separate .NET Framework 4.x service |
| SMS Gateway | REST API Client | Cho thông báo trạng thái dịch vụ |
| Payment Gateway | REST API + Webhooks | Cho xử lý thanh toán |
| Printer | System Print API | In trực tiếp hóa đơn/báo cáo |

### Các Ranh Giới Nội Bộ

| Ranh giới | Giao tiếp | Ghi chú |
|-----------|-----------|---------|
| Controller → Service | Dependency Injection | Controllers nhận service qua constructor |
| Service → Repository | Dependency Injection | Services sử dụng IUnitOfWork |
| MVC → Reports API | HTTP Client | Tạo báo cáo xảy ra trong service riêng |
| Domain Events | In-process events | Cho cross-aggregate communication |

## Cân Nhắc Bối Cảnh Nghiệp Vụ Việt Nam

### Hỗ Trợ Đa Tiền Tệ
```csharp
public class Money
{
    public decimal Amount { get; }
    public string Currency { get; } // VND, USD
    
    public static Money VND(decimal amount) => new(amount, "VND");
    public static Money USD(decimal amount) => new(amount, "USD");
}
```

### Thuế Việt Nam (VAT)
```csharp
public class Invoice
{
    public decimal SubTotal { get; }
    public decimal VatRate { get; } // Thường là 0.08 cho VAT 8%
    public decimal VatAmount => SubTotal * VatRate;
    public decimal Total => SubTotal + VatAmount;
}
```

### Validation Số Điện Thoại Việt Nam
```csharp
public record PhoneNumber
{
    public string Value { get; }
    public PhoneNumber(string value)
    {
        if (!IsValidVietnamesePhone(value))
            throw new ArgumentException("Invalid Vietnamese phone number");
        Value = value;
    }
    
    private static bool IsValidVietnamesePhone(string phone)
    {
        // Số 10 chữ số bắt đầu bằng 0, hoặc 11 chữ số bắt đầu bằng +84
        return Regex.IsMatch(phone, @"^(0\d{9}|84\d{9,10})$");
    }
}
```

## Nguồn

- **ASP.NET Core MVC Architecture:** [C# Corner - Layered Architecture in .NET Core](https://www.c-sharpcorner.com/article/layered-architecture-in-net-core-a-practical-guide/)
- **Repository + Unit of Work:** [C# Corner - Unit of Work Pattern in ASP.NET Core](https://www.c-sharpcorner.com/article/implementing-unit-of-work-and-repository-pattern-in-asp-net-core-with-ef-core-fo/)
- **Clean Architecture:** [C# Corner - Clean Architecture in ASP.NET Core](https://www.c-sharpcorner.com/article/clean-architecture-in-asp-net-co-core-concept-and-guide/)
- **DDD Aggregates:** [Medium - Building a Real-World DDD E-Commerce System](https://medium.com/@bhargavkoya56/building-a-real-world-ddd-e-commerce-system-760772a17f06)
- **Crystal Reports .NET Core:** [Microsoft Q&A - ASP.NET Core Crystal Reports](https://learn.microsoft.com/en-us/answers/questions/480438/asp-net-core-crystal-reports-integration)
- **DDD Modelling:** [Dan Does Code - DDD Modelling Aggregates vs Entities](https://www.dandoescode.com/blog/ddd-modelling-aggregates-vs-entities)

---
*Architecture research cho: PhoneShop - Hệ thống Quản lý Bán hàng Điện thoại Di động*
*Nghiên cứu: 26 tháng 3, 2026*
