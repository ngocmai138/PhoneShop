# AGENTS.md - PhoneShop Development Guide

This document provides guidance for AI agents working in this codebase.

## Project Overview

**PhoneShop** is an ASP.NET Core 9.0 MVC web application.

## Build Commands

```bash
# Build the project
dotnet build

# Build Release configuration
dotnet build --configuration Release

# Clean and rebuild
dotnet clean && dotnet build

# Run the application
dotnet run

# Run with specific URL
dotnet run --urls "http://localhost:5000"
```

## Test Commands

```bash
# Run all tests (if test project exists)
dotnet test

# Run a single test
dotnet test --filter "FullyQualifiedName~TestClassName.TestMethodName"

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run tests in Release mode
dotnet test --configuration Release
```

## Code Style Guidelines

### General Conventions

- Target Framework: .NET 9.0
- Language version: Latest (implicit)
- Nullable: Enabled (`<Nullable>enable</Nullable>`)
- Implicit Usings: Enabled

### File Organization

- Controllers: `Controllers/` directory
- Models: `Models/` directory
- Views: `Views/` directory
- Static assets: `wwwroot/` directory

### Naming Conventions

| Element | Convention | Example |
|---------|------------|---------|
| Classes | PascalCase | `HomeController`, `ErrorViewModel` |
| Properties | PascalCase | `RequestId`, `ShowRequestId` |
| Methods | PascalCase | `Index()`, `Privacy()` |
| Private fields | _camelCase with underscore | `_logger` |
| Parameters | camelCase | `ILogger<T> logger` |
| Namespaces | PascalCase | `PhoneShop.Controllers` |
| Files | Match class name | `HomeController.cs` |

### C# Formatting

- Use file-scoped namespaces (no braces around namespace)
- Braces on new line for classes/methods
- Use expression-bodied members where appropriate
- Avoid `this.` qualifier

```csharp
// CORRECT
namespace PhoneShop.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
}

// AVOID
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

- Use `?` for nullable reference types
- Use null-coalescing and null-conditional operators where safe
- Initialize collection properties with empty collections, not null

```csharp
// CORRECT
public string? RequestId { get; set; }

// CORRECT - property with expression body
public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
```

### Dependency Injection

- Use constructor injection for services
- Use `ILogger<T>` for logging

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

- Follow standard MVC naming: `{Controller}/{Action}/{id?}`
- Use controller attributes for routing and HTTP methods
- Return `IActionResult` or specific result types
- Use view models for strongly-typed views

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

### Error Handling

- Use try-catch for expected exceptions
- Log errors using `ILogger`
- Use `ProblemDetails` or custom error views
- Handle both development and production environments

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
```

### Using Statements

- Rely on implicit usings from `Microsoft.NET.Sdk.Web`
- Explicitly import only non-implicit namespaces
- Use global usings for frequently used namespaces if needed

### Razor Views

- Use strongly-typed models (`@model`, `@model Type`)
- Prefer tag helpers over HTML helpers
- Use ViewImports for namespace imports

```csharp
@using PhoneShop
@using PhoneShop.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

### Attributes

- Use appropriate attributes for caching, authorization, routing
- Apply `[ResponseCache]` for response caching behavior

```csharp
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult Error()
{
    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
```

## Quality Checks

After making changes, run:

```bash
# Build to verify no compilation errors
dotnet build

# Format code
dotnet format

# Run analyzer (if configured)
dotnet build
```

## Common Patterns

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
- Use `IConfiguration` or `IOptions<T>` pattern for settings
