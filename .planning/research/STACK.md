# Technology Stack

**Domain:** Vietnamese Mobile Phone Retail POS + Inventory + Reporting System
**Researched:** 2026-03-26
**Confidence:** HIGH

## Recommended Stack

### Core Framework

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| ASP.NET Core | 9.0 | Web framework | Already in use, modern .NET, long-term support |
| Entity Framework Core | 9.0.x | ORM | Native SQL Server support, code-first migrations, temporal tables |
| SQL Server | 2019+ | Database | Your existing infrastructure, ACID compliance for financial data |
| Bootstrap | 5.x | UI Framework | Built-in ASP.NET Core scaffolding, responsive, familiar |

### Data Access Layer

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.x | SQL Server provider | Optimized for SQL Server, connection resilience built-in |
| Microsoft.EntityFrameworkCore.Design | 9.0.x | Migrations/tooling | Required for `dotnet ef` commands |
| Microsoft.EntityFrameworkCore.Tools | 9.0.x | Package Manager commands | Scaffold-DbContext, migrations |

### Reporting (Critical Decision Point)

| Technology | Version | Purpose | Why Recommended |
|------------|---------|---------|-----------------|
| **Option A:** FastReport.OpenSource | Latest | Report generation | Free, .NET Core compatible, open-source |
| **Option B:** SSRS2.NETCore | Latest | RDLC rendering | 100% RDLC compatible, if you have existing RDLC files |
| **Option C:** CrystalReportsRunner | 1.0.x | Crystal Reports bridge | If you MUST keep existing .rpt files |

**IMPORTANT:** Crystal Reports does NOT support .NET Core. SAP has no plans to add support. See "Crystal Reports Reality" section below.

### Supporting Libraries

| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| AutoMapper | 13.x | Object mapping | DTO to Entity conversions |
| FluentValidation | 11.x | Input validation | All user input validation |
| Serilog.AspNetCore | 8.x | Structured logging | Production logging |
| Microsoft.Extensions.Caching.SqlServer | 9.0.x | Output caching | Performance optimization |

### Development Tools

| Tool | Purpose | Notes |
|------|---------|-------|
| Visual Studio 2022/2023 | IDE | Ensure .NET 9 workload installed |
| SQL Server Management Studio | DB management | For manual queries, backups |
| dotnet-ef | CLI migrations | `dotnet tool install --global dotnet-ef` |

---

## Crystal Reports Reality

**SAP Crystal Reports does NOT support .NET Core/.NET 5+.**

This is a hard constraint from SAP. They use COM components incompatible with modern .NET.

### Your Options (Ranked by Budget-Conscious Approach)

| Option | Effort | Cost | Notes |
|--------|--------|------|-------|
| **1. Migrate to FastReport** | Medium | Free | Rewrite reports; best long-term path |
| **2. Use SSRS2.NETCore** | Low | Paid | If you have RDLC files (ReportViewer format) |
| **3. CrystalReportsRunner** | Low | Free (limited) | Windows-only; separate process + named pipes |
| **4. Keep separate .NET 4.8 API** | High | Free | Reverse proxy; overkill for budget projects |

**Recommendation for Budget Profile:** Start with **FastReport.OpenSource**. It's free, actively maintained, and designed for .NET Core. You will need to recreate existing Crystal Reports as FastReport templates.

If you have existing `.rpt` files and cannot rewrite them:
- Use **CrystalReportsRunner** as a bridge (Windows-only, uses external process)
- Or maintain a small .NET Framework 4.8 app for report generation only

---

## Installation

```bash
# Core packages (already in ASP.NET Core 9 template)
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design

# Supporting packages
dotnet add package AutoMapper
dotnet add package FluentValidation.AspNetCore
dotnet add package Serilog.AspNetCore
dotnet add package Microsoft.Extensions.Caching.SqlServer

# REPORTS - Choose ONE:
# Option A: FastReport (RECOMMENDED)
dotnet add package FastReport.OpenSource
dotnet add package FastReport.OpenSource.Export.Pdf

# Option B: If you must use Crystal Reports
dotnet add package CrystalReportsRunner
```

---

## Alternatives Considered

| Category | Recommended | Alternative | When to Use Alternative |
|----------|-------------|-------------|------------------------|
| ORM | EF Core | Dapper | Only if you need raw SQL performance for reports |
| Reports | FastReport.OpenSource | DevExpress Reports | Only if budget allows ($1k+/dev) and need full Crystal migration tool |
| Reports | FastReport.OpenSource | Stimulsoft | Only if you need cross-platform designer tool |
| Logging | Serilog | Application Insights | Only if already Azure-hosted |
| Validation | FluentValidation | Data Annotations | Stick with FluentValidation for complex POS rules |

---

## What NOT to Use

| Avoid | Why | Use Instead |
|-------|-----|-------------|
| CrystalDecisions.CrystalReports.* | No .NET Core support, Windows-only COM dependencies, 500MB+ runtime | FastReport.OpenSource |
| System.Drawing (GDI+) | Cross-platform issues, memory leaks | SkiaSharp or HTML-to-PDF (IronPDF) |
| Microsoft.EntityFrameworkCore.InMemory | Not suitable for production POS data | SQL Server LocalDB for dev |
| ADO.NET raw queries (for CRUD) | Loses EF Core benefits | EF Core with AsNoTracking() for reads |
| Session state for data | Doesn't scale | Database-backed state or Redis |
| ViewBag/ViewData | Not type-safe | Strongly-typed ViewModels |

---

## Stack Patterns by Variant

**If you must keep existing Crystal Reports (.rpt files):**
- Use CrystalReportsRunner (Windows-only)
- Accept additional deployment complexity
- Consider long-term migration path

**If starting fresh (greenfield):**
- Use FastReport.OpenSource from day one
- Design reports as code or use FastReport Designer Community Edition
- Export to PDF for print

**If you have existing RDLC/ReportViewer reports:**
- Use SSRS2.NETCore for 100% compatibility
- Paid but zero report rewriting

---

## Version Compatibility

| Package | Compatible With | Notes |
|---------|-----------------|-------|
| EF Core 9.0.x | .NET 9 | Current LTS stack |
| Microsoft.EntityFrameworkCore.SqlServer 9.0.x | EF Core 9.0.x | Use exact version match |
| AutoMapper 13.x | .NET 6+ | Works with .NET 9 |
| FluentValidation 11.x | .NET 6+ | Works with .NET 9 |
| FastReport.OpenSource | .NET 6+ | Works with .NET 9 |
| CrystalReportsRunner 1.0.x | .NET Framework 4.8 (external) + .NET Core | Windows-only |

---

## Vietnamese Localization Considerations

For Vietnamese business software, add these packages:

| Package | Purpose |
|---------|---------|
| Built-in IStringLocalizer | UI string localization |
| System.Globalization | Vietnamese number/currency formats (VND) |
| NodaTime (optional) | Time zone handling if needed |

```csharp
// appsettings.json - Vietnamese Vietnam culture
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

## Architecture Patterns for POS/Inventory

### Recommended: Simple Layered Architecture (Budget-Friendly)

```
PhoneShop/
├── Controllers/          # Presentation (thin)
├── Models/               # Domain entities
├── Data/                 # DbContext, configurations
├── Services/             # Business logic
├── ViewModels/           # DTOs for views
├── Reports/              # FastReport templates
└── wwwroot/
```

### Key Patterns

1. **Repository Pattern (Optional for Budget)**
   - Direct DbContext injection is acceptable for small teams
   - Add repositories only if you have multiple consumers of same entities

2. **Concurrency Control for Inventory**
   - Use optimistic concurrency with `[Timestamp]` or `IsRowVersion()`
   - Critical for multi-user POS scenarios

3. **Transactional Boundaries**
   - Use explicit transactions for sales that affect inventory
   - EF Core `Database.BeginTransaction()` pattern

---

## Sources

- [EF Core 9 Documentation](https://learn.microsoft.com/en-us/ef/core/) — Entity Framework Core patterns
- [EF Core Query Performance](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying) — Optimization guide
- [Crystal Reports .NET Core Limitation](https://learn.microsoft.com/en-us/answers/questions/480438/asp-net-core-crystal-reports-integration) — Official confirmation
- [CrystalReportsRunner GitHub](https://github.com/gerardo-lijs/CrystalReportsRunner) — .NET Core bridge solution
- [FastReport Open Source](https://fastreports.github.io/FastReport/) — Free .NET Core alternative
- [Inventory Management System Sample](https://github.com/3laaerfan/InventorySystem) — .NET 9 + EF Core patterns
- [FluentPOS](https://github.com/chhinsras/fluentpos) — Modular POS architecture reference

---

*Stack research for: Vietnamese Mobile Phone Retail POS + Inventory + Reporting*
*Researched: 2026-03-26*
*Confidence: HIGH*
