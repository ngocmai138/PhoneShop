# Architecture Research

**Domain:** Mobile Phone Sales Management System (Retail/Inventory)
**Researched:** March 26, 2026
**Confidence:** MEDIUM-HIGH

## Standard Architecture

### System Overview

For a Vietnamese mobile phone sales management system with ASP.NET Core 9.0 MVC, SQL Server, and Crystal Reports, the recommended architecture is a **Layered Architecture with Service/Repository patterns**, adapted to handle Crystal Reports' .NET Framework dependency through a proxy approach.

```
┌─────────────────────────────────────────────────────────────────────┐
│                        Presentation Layer                            │
├─────────────────────────────────────────────────────────────────────┤
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐│
│  │ Controllers │  │   Views     │  │  ViewModels │  │   Reports   ││
│  │  (MVC)      │  │  (Razor)    │  │             │  │  (Crystal)  ││
│  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘  └──────┬──────┘│
├─────────┴────────────────┴────────────────┴───────────────────────┤
│                        Service Layer                                 │
├─────────────────────────────────────────────────────────────────────┤
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │         Application Services (Business Logic & Orchestration) │   │
│  │  InventoryService | SalesService | ServiceService | ReportService │ │
│  └──────────────────────────┬──────────────────────────────────┘    │
├──────────────────────────────┴───────────────────────────────────────┤
│                        Data Access Layer                              │
├─────────────────────────────────────────────────────────────────────┤
│  ┌──────────────────┐  ┌───────────────────────────────────────┐   │
│  │  Unit of Work     │  │         Repository Interfaces         │   │
│  │  (Transaction)   │  │  IProductRepo | IOrderRepo | etc.     │   │
│  └────────┬─────────┘  └───────────────────┬───────────────────┘   │
│           │                                  │                        │
│  ┌────────┴─────────────────────────────────┴─────────┐              │
│  │              EF Core DbContext (SQL Server)       │              │
│  └───────────────────────────────────────────────────┘              │
├─────────────────────────────────────────────────────────────────────┤
│                        Domain Layer                                  │
├─────────────────────────────────────────────────────────────────────┤
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐               │
│  │  Entities    │  │  Value Objs  │  │  Aggregates  │               │
│  │  Product     │  │  Money       │  │  Inventory   │               │
│  │  Order       │  │  PhoneNumber │  │  Sales       │               │
│  │  Customer    │  │  Address     │  │  Service     │               │
│  └──────────────┘  └──────────────┘  └──────────────┘               │
└─────────────────────────────────────────────────────────────────────┘
```

### Component Responsibilities

| Component | Responsibility | Typical Implementation |
|-----------|----------------|------------------------|
| Controllers | HTTP request handling, routing, view selection | ASP.NET Core MVC Controllers |
| ViewModels | UI state, validation, data transfer to views | POCO classes with DataAnnotations |
| Application Services | Business logic orchestration, transaction management | Service classes with business rules |
| Repositories | Data access abstraction, CRUD operations | Generic + specific repositories |
| Unit of Work | Transaction coordination across repositories | DbContext wrapper |
| Domain Entities | Business objects with behavior | Classes with navigation properties |
| Report Service | Report generation, Crystal Reports integration | Proxy to .NET Framework service |

## Recommended Project Structure

For ASP.NET Core 9.0 MVC with Crystal Reports integration:

```
PhoneShop/
├── PhoneShop.sln
│
├── src/
│   └── PhoneShop.Web/                    # Main MVC Application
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
│       ├── ViewModels/                     # DTOs for Views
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

### Structure Rationale

- **PhoneShop.Web/Controllers/**: ASP.NET Core MVC controllers handle HTTP requests and return views/API responses. Keeping controllers thin (routing + view selection) is essential.
- **PhoneShop.Web/Models/Entities/**: Domain entities representing business objects. These map 1:1 to database tables but contain domain behavior.
- **PhoneShop.Web/Services/**: Application services encapsulate business logic. Controllers depend on services, not repositories.
- **PhoneShop.Web/Data/Repositories/**: Repository pattern abstracts EF Core, enabling testability and future database changes.
- **PhoneShop.Web/Data/UnitOfWork/**: Coordinates transactions across multiple repositories.
- **PhoneShop.Web/Reports/**: Crystal Reports .rpt files stored here.
- **PhoneShop.Reports/**: Separate .NET Framework project to handle Crystal Reports (due to .NET Core incompatibility).

## Architectural Patterns

### Pattern 1: MVC (Model-View-Controller)

**What:** Architectural pattern separating user interface (Views), business logic (Controllers/Services), and data (Models).

**When to use:** Standard web applications with server-rendered UI. ASP.NET Core MVC is the foundation.

**Trade-offs:**
- Pros: Clear separation, built-in routing, Razor views, mature ecosystem
- Cons: View state management, postback model can feel dated compared to SPAs

**Example:**
```csharp
// Controller - handles HTTP, delegates to service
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

### Pattern 2: Repository + Unit of Work

**What:** Repository pattern abstracts data access; Unit of Work coordinates transactions across repositories.

**When to use:** Any application using EF Core where you want testability and abstraction over DbContext.

**Trade-offs:**
- Pros: Testability, database-agnostic data access, transaction management
- Cons: Can be overkill for simple CRUD; EF Core is already an abstraction

**Example:**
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

### Pattern 3: Domain-Driven Design Aggregates

**What:** Organize related entities into aggregates with a root entity controlling access.

**When to use:** Complex business domains with transactional consistency requirements. Inventory and Sales are natural aggregates.

**Trade-offs:**
- Pros: Enforces business invariants, clear transactional boundaries, rich domain model
- Cons: Requires upfront domain modeling, can be complex for simple CRUD

**Example:**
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

### Pattern 4: Service Layer (Application Services)

**What:** Application services orchestrate use cases, coordinate between repositories, and contain business logic that doesn't belong in entities.

**When to use:** Always in layered architecture. Services are the entry point for business logic after controllers.

**Trade-offs:**
- Pros: Keeps controllers thin, encapsulates complex operations, transaction boundaries
- Cons: Can become "god services" if not properly scoped

**Example:**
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

### Pattern 5: Crystal Reports Proxy Architecture

**What:** Due to Crystal Reports incompatibility with .NET Core, use a .NET Framework 4.x service as a proxy for report generation.

**When to use:** When you must use existing Crystal Reports or prefer it over alternatives.

**Trade-offs:**
- Pros: Can use existing .rpt files, familiar Crystal Reports development experience
- Cons: Requires separate service, adds infrastructure complexity, Windows-only deployment

**Implementation Options:**

1. **Separate Web API Service (.NET Framework 4.x)**
```
┌─────────────────┐      ┌─────────────────────────────┐
│   PhoneShop.Web  │─────▶│   PhoneShop.Reports.API    │
│   (.NET 9 MVC)  │ HTTP │   (.NET Framework 4.x)    │
│                  │      │   - Crystal Reports SDK    │
│                  │      │   - Report generation      │
└─────────────────┘      └─────────────────────────────┘
```

2. **Report Service Interface (in MVC app)**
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

## Data Flow

### Request Flow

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

### Key Data Flows

1. **Sales Creation Flow:**
   ```
   POST /Sales/Create → SalesController.Create() 
       → SalesService.CreateSaleAsync()
           → UnitOfWork.Sales.AddAsync(sale)
           → UnitOfWork.Inventory.ReserveStock()
           → UnitOfWork.SaveChangesAsync()
           → UnitOfWork.CommitTransactionAsync()
   ```

2. **Report Generation Flow:**
   ```
   POST /Reports/SalesReport → ReportsController.Generate()
       → ReportService.GenerateReportAsync()
           → HTTP POST to PhoneShop.Reports.API
               → Crystal Reports processing
               → Export to PDF/Excel
           → Return PDF/Excel bytes
   ```

3. **Inventory Import Flow:**
   ```
   POST /Inventory/Import → InventoryController.Import()
       → InventoryService.ProcessImportAsync()
           → Create Import record
           → Update Product stock (Quantity += amount)
           → UnitOfWork.SaveChangesAsync()
   ```

## Scaling Considerations

| Scale | Architecture Adjustments |
|-------|-------------------------|
| 0-100 users | Standard layered architecture is sufficient. Single SQL Server instance. |
| 100-1K users | Add read replicas for reporting. Consider caching frequently accessed data. |
| 1K-10K users | Implement query optimization. Add database indexing strategy. Consider CQRS for reports. |
| 10K+ users | Separate read/write databases (CQRS). Consider microservices decomposition. |

### Scaling Priorities

1. **First bottleneck:** Database queries (N+1, missing indexes)
   - Fix: Add AsNoTracking(), proper includes, database indexes

2. **Second bottleneck:** Report generation blocking requests
   - Fix: Background job processing for large reports, separate report service

## Anti-Patterns

### Anti-Pattern 1: Fat Controllers

**What people do:** Put business logic directly in controller actions.

**Why it's wrong:** Controllers become hard to test, business logic gets duplicated, violates single responsibility.

**Do this instead:**
```csharp
// BAD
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

// GOOD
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

**What people do:** Create repository for every entity with full CRUD when EF Core is sufficient.

**Why it's wrong:** Adds complexity without benefit; EF Core IS a repository.

**Do this instead:** Use generic repository only if you need:
- Swappable data sources (EF Core ↔ MongoDB)
- Testability with in-memory data
- Complex query abstraction beyond IQueryable

For simple CRUD, use DbContext directly in services.

### Anti-Pattern 3: Anemic Domain Model

**What people do:** Entities are just data containers with no behavior.

**Why it's wrong:** Business logic scattered in services, invariants not enforced, anemic domain.

**Do this instead:**
```csharp
// BAD - Anemic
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

// GOOD - Rich Domain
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

**What people do:** Try to add Crystal Reports NuGet package directly to .NET Core project.

**Why it's wrong:** Crystal Reports SDK is not compatible with .NET Core. Will cause runtime errors or missing dependencies.

**Do this instead:** Use the proxy architecture (separate .NET Framework service) or migrate to alternatives like:
- DevExpress Reporting (native .NET Core support)
- Stimulsoft Reports
- SQL Server Reporting Services (SSRS) via web API
- RDLC Reports

## Integration Points

### External Services

| Service | Integration Pattern | Notes |
|---------|---------------------|-------|
| Crystal Reports | HTTP API Proxy | Separate .NET Framework 4.x service |
| SMS Gateway | REST API Client | For service status notifications |
| Payment Gateway | REST API + Webhooks | For payment processing |
| Printer | System Print API | Direct printing for receipts/reports |

### Internal Boundaries

| Boundary | Communication | Notes |
|----------|---------------|-------|
| Controller → Service | Dependency Injection | Controllers get service via constructor |
| Service → Repository | Dependency Injection | Services use IUnitOfWork |
| MVC → Reports API | HTTP Client | Report generation happens in separate service |
| Domain Events | In-process events | For cross-aggregate communication |

## Vietnamese Business Context Considerations

### Multi-Currency Support
```csharp
public class Money
{
    public decimal Amount { get; }
    public string Currency { get; } // VND, USD
    
    public static Money VND(decimal amount) => new(amount, "VND");
    public static Money USD(decimal amount) => new(amount, "USD");
}
```

### Vietnamese Tax (VAT)
```csharp
public class Invoice
{
    public decimal SubTotal { get; }
    public decimal VatRate { get; } // Typically 0.08 for 8% VAT
    public decimal VatAmount => SubTotal * VatRate;
    public decimal Total => SubTotal + VatAmount;
}
```

### Vietnamese Phone Number Validation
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
        // 10-digit numbers starting with 0, or 11-digit starting with +84
        return Regex.IsMatch(phone, @"^(0\d{9}|84\d{9,10})$");
    }
}
```

## Sources

- **ASP.NET Core MVC Architecture:** [C# Corner - Layered Architecture in .NET Core](https://www.c-sharpcorner.com/article/layered-architecture-in-net-core-a-practical-guide/)
- **Repository + Unit of Work:** [C# Corner - Unit of Work Pattern in ASP.NET Core](https://www.c-sharpcorner.com/article/implementing-unit-of-work-and-repository-pattern-in-asp-net-core-with-ef-core-fo/)
- **Clean Architecture:** [C# Corner - Clean Architecture in ASP.NET Core](https://www.c-sharpcorner.com/article/clean-architecture-in-asp-net-co-core-concept-and-guide/)
- **DDD Aggregates:** [Medium - Building a Real-World DDD E-Commerce System](https://medium.com/@bhargavkoya56/building-a-real-world-ddd-e-commerce-system-760772a17f06)
- **Crystal Reports .NET Core:** [Microsoft Q&A - ASP.NET Core Crystal Reports](https://learn.microsoft.com/en-us/answers/questions/480438/asp-net-core-crystal-reports-integration)
- **DDD Modelling:** [Dan Does Code - DDD Modelling Aggregates vs Entities](https://www.dandoescode.com/blog/ddd-modelling-aggregates-vs-entities)

---
*Architecture research for: PhoneShop - Mobile Phone Sales Management*
*Researched: March 26, 2026*
