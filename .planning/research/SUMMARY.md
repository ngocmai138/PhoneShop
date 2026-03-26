# Project Research Summary

**Project:** PhoneShop
**Domain:** Vietnamese Mobile Phone Retail POS + Inventory + Reporting System
**Researched:** 2026-03-26
**Confidence:** MEDIUM-HIGH

---

## Executive Summary

PhoneShop is a Vietnamese mobile phone retail management system combining POS, inventory, IMEI tracking, warranty/repair services, and Crystal Reports-based reporting. Expert-built systems in this domain use layered ASP.NET Core architecture with tight inventory-transaction coordination, first-class IMEI tracking for serialized products, and Vietnamese-specific localization (VND currency formatting, e-invoice compliance under Decree 70/2025).

**CRITICAL FINDING: Crystal Reports does NOT support .NET Core.** SAP Crystal Reports uses COM components incompatible with .NET Core/.NET 5+. This is a hard constraint with no planned fix. The project must either: (1) use FastReport.OpenSource as a free replacement and rewrite reports, (2) maintain a separate .NET Framework 4.8 service as a proxy for Crystal Reports, or (3) use CrystalReportsRunner (Windows-only bridge). **Decision on reporting strategy is required before Phase 5 begins.**

The recommended approach: ASP.NET Core 9 MVC with EF Core 9, SQL Server 2019+, layered architecture (Controllers → Services → Repositories → DbContext), and FastReport.OpenSource for new development. Key risks include non-atomic inventory deduction causing overselling, IMEI tracking errors, and Vietnamese e-invoice compliance—each addressable through proper transaction design and Phase 4 compliance work.

---

## Key Findings

### Recommended Stack

**Summary:** Modern .NET 9 stack with SQL Server, EF Core for data access, and FastReport.OpenSource for reporting (not Crystal Reports). Layered architecture keeps controllers thin and business logic in services.

**Core technologies:**
- **ASP.NET Core 9.0** — Already in use; long-term support, modern .NET
- **Entity Framework Core 9.0** — Native SQL Server support, code-first migrations, temporal tables
- **SQL Server 2019+** — Existing infrastructure, ACID compliance for financial POS data
- **FastReport.OpenSource** — Free, actively maintained, .NET Core compatible (REPLACES Crystal Reports)
- **Bootstrap 5.x** — Built-in scaffolding, responsive UI
- **FluentValidation + Serilog** — Input validation and structured logging

**Supporting libraries:**
- AutoMapper 13.x — DTO to Entity conversions
- Microsoft.Extensions.Caching.SqlServer — Output caching for performance

**Crystal Reports Decision Required:**
| Option | Effort | Cost | Notes |
|--------|--------|------|-------|
| FastReport.OpenSource | Medium | Free | Best long-term path; rewrite reports |
| SSRS2.NETCore | Low | Paid | 100% RDLC compatibility |
| CrystalReportsRunner | Low | Free (limited) | Windows-only; external process |

---

### Expected Features

**Must have (table stakes):**
- **User Authentication** — Role-based access (owner/admin vs. staff), staff accountability critical for Vietnamese phone retail
- **Product Catalog** — Phones (IMEI-tracked) and accessories (quantity-tracked); brand, model, color, storage, RAM, supplier, cost, price
- **Import/Purchase Management** — Supplier orders, incoming inventory, IMEI assignment on import
- **Retail Sales** — Quick checkout, IMEI selection for phones, cash payment, receipt printing
- **Wholesale Sales** — B2B pricing, bulk quantities, business customer selection
- **Inventory Tracking** — Real-time stock levels, automatic deduction, low stock visibility
- **Basic Reporting** — Sales summaries (day/period), inventory status, revenue reports

**Should have (competitive differentiation):**
- **IMEI-Level Phone Tracking** — First-class device tracking from import → sale → warranty. Scan IMEI at checkout, link to customer for warranty claims. Critical differentiator vs. general POS systems.
- **Employee Commission Tracking** — Sales attribution per employee, configurable commission rules. Common in Vietnamese phone stores.
- **Cost & Profit Tracking** — Landing costs (freight, duties), margin calculation per transaction

**Defer to v2+:**
- **Repair/Service Management** — Job tickets, technician assignment, parts tracking (HIGH complexity)
- **Customer Loyalty Programs** — Adds complexity to every transaction
- **Multi-Store Support** — Requires significant architectural changes
- **Payment Gateway Integration** — PCI compliance, VNPay/MoMo/ZaloPay as future phase

**Feature Dependencies:**
- Sales → Product Catalog + Inventory (tightly coupled, must develop together)
- IMEI Tracking enhances Sales + Inventory (optional for accessories)
- Employee tracking requires Authentication (for commission attribution)

---

### Architecture Approach

**Recommended:** Layered Architecture with MVC pattern (Controllers thin, business logic in Services), Repository + Unit of Work for data access abstraction, and DDD Aggregates for Inventory and Sales (enforces transactional boundaries).

**Major components:**
1. **Presentation Layer** — ASP.NET Core MVC Controllers + Razor Views + ViewModels
2. **Service Layer** — Application Services (business logic, transaction management)
3. **Data Access Layer** — Repositories + Unit of Work + EF Core DbContext
4. **Domain Layer** — Entities, Value Objects (Money, PhoneNumber for vi-VN), Aggregates
5. **Report Service** — FastReport.OpenSource (or Crystal Reports Proxy if keeping .rpt files)

**Key architectural patterns:**
- Concurrency control via `[Timestamp]`/`IsRowVersion()` for multi-user inventory updates
- Explicit transactions for sales affecting inventory
- Stock reservation pattern: hold stock on cart add, commit/deduct on payment

**Crystal Reports Proxy Architecture** (if keeping existing .rpt files):
```
PhoneShop.Web (.NET 9) → HTTP → PhoneShop.Reports.API (.NET Framework 4.8) → Crystal Reports Engine → PDF Export
```

---

### Critical Pitfalls

1. **IMEI/Serial Number Tracking Errors** — Duplicate IMEIs causing inventory inaccuracy, sold IMEIs remaining "in stock"
   - **Avoid:** Unique database constraint, barcode scanning (never manual entry), IMEI format validation (15 digits, Luhn checksum), atomic transaction for sale + stock deduction

2. **Non-Atomic Inventory Deduction** — Overselling, race conditions during concurrent checkout
   - **Avoid:** Database transactions atomically create order + deduct inventory, pessimistic locking (`SELECT ... WITH UPDLOCK`), RowVersion for optimistic concurrency detection, stock reservation pattern

3. **Vietnamese E-Invoice Non-Compliance** — Failure to transmit to GDT, incorrect format under Decree 70/2025/ND-CP
   - **Avoid:** Research GDT e-invoice API requirements, validate invoice format against Decree 70/2025 + Circular 32/2025, include tax authority QR codes, VAT deduction method (price excl. VAT, rate, amount, total)

4. **Currency Formatting for VND** — `$1,234,567` instead of `1.234.567 ₫`, decimal precision loss
   - **Avoid:** Always use `decimal(19,4)` in SQL Server, never `float/double`, use `CultureInfo.GetCultureInfo("vi-VN")` for display, VND has 0 decimal places

5. **Crystal Reports Integration with ASP.NET Core 9** — Runtime crashes, 32/64-bit conflicts, SAP has no .NET Core support planned
   - **Avoid:** Use .NET Framework 4.8 for Crystal Reports hosting, or migrate to FastReport.OpenSource, or use CrystalReportsRunner as Windows-only bridge

6. **Database Schema for Retail** — Storing calculated totals, price changes affecting historical records, missing audit trails
   - **Avoid:** Store line item price snapshots, calculate totals from line items, add `CreatedAt/UpdatedAt/CreatedBy` to all tables, create `InventoryMovement` audit table

---

## Implications for Roadmap

Based on research, the natural phase structure follows the feature dependencies discovered:

### Phase 1: Foundation & Authentication
**Rationale:** All other features depend on user authentication for staff accountability and employee tracking. Database schema foundation prevents costly refactoring later.

**Delivers:**
- User authentication with role-based access (owner/admin/staff)
- Database schema design (Products, Stock, Import, Sale, Customer tables)
- Vietnamese culture configuration (vi-VN for VND currency, DD/MM/yyyy dates)
- EF Core migrations with concurrency control ([Timestamp] columns)

**Implements:** MVC pattern, Repository + Unit of Work structure

**Avoids:** Database schema pitfalls, currency formatting issues, anemic domain model

**Research Flag:** None — standard patterns, well-documented

---

### Phase 2: Inventory & IMEI Management
**Rationale:** Core to all sales operations. IMEI tracking must be built right—duplicate prevention and atomic operations are critical for phone retail.

**Delivers:**
- Product catalog management (phones with IMEI, accessories with quantity)
- Import/purchase management with IMEI assignment
- Inventory tracking with real-time stock levels
- IMEI validation (format check, duplicate prevention)
- Audit trail for all inventory movements

**Uses:** EF Core with pessimistic locking, unique constraints

**Avoids:** IMEI tracking errors (Phase 2), non-atomic inventory deduction (handled here for Phase 3)

**Research Flag:** None — established patterns from POS industry research

---

### Phase 3: POS & Sales Operations
**Rationale:** Sales require both Product Catalog + Inventory (tight coupling). Must implement atomic transactions—sale creation + inventory deduction in single transaction.

**Delivers:**
- Retail sales checkout with IMEI selection
- Wholesale sales with B2B pricing
- Cash payment handling with change calculation
- Returns handling (restore inventory, link to original sale)
- Stock reservation during checkout (commit on payment)

**Uses:** Transaction management, concurrency control from Phase 1-2

**Avoids:** Non-atomic inventory deduction (critical), overselling during concurrent sales

**Research Flag:** None — standard POS patterns

---

### Phase 4: Billing & Compliance
**Rationale:** Vietnamese e-invoice compliance under Decree 70/2025 is regulatory requirement. Must be addressed before production use.

**Delivers:**
- Invoice generation per Decree 70/2025 requirements
- VAT calculations (8% standard rate)
- Tax authority code/QR code generation
- Revenue reports by day/month/year
- Customer management (basic profiles for B2B)

**Uses:** Vietnam-specific business logic (VAT, e-invoice format)

**Avoids:** Vietnamese e-invoice non-compliance pitfall

**Research Flag:** **Phase 4 needs deeper research** — Vietnamese e-invoice API integration specifics, GDT portal requirements, compliance verification steps

---

### Phase 5: Reporting & Polish
**Rationale:** Final phase after core transactional features stable. Reporting decision (FastReport vs. Crystal Proxy) must be made before this phase.

**Delivers:**
- Receipt printing (FastReport template or Crystal Proxy)
- Revenue reports with print/export capability
- Sales by employee reports (commission tracking)
- Cost & profit tracking reports

**Uses:** FastReport.OpenSource OR Crystal Reports Proxy architecture

**Avoids:** Crystal Reports integration pitfalls (proper architecture decision in Phase 1)

**Research Flag:** **Phase 5 needs deeper research** — FastReport template migration patterns OR Crystal Proxy deployment (if keeping .rpt files)

---

### Phase Ordering Rationale

1. **Foundation → Inventory → Sales** follows natural dependency chain (Authentication → Products → Transactions)
2. **Inventory before Sales** because IMEI tracking and stock management are prerequisites for POS checkout
3. **Sales before Reporting** because reports aggregate transactional data—clean transaction recording enables all reporting
4. **Billing/Compliance after Sales** because invoices are generated from sales transactions
5. **Reporting last** because it depends on all prior phases and the Crystal Reports decision

---

### Research Flags

**Needs `/gsd-research-phase` during planning:**
- **Phase 4 (Billing/Compliance):** Vietnamese e-invoice API integration, GDT portal requirements, Decree 70/2025 technical specs
- **Phase 5 (Reporting):** FastReport template migration OR Crystal Proxy architecture details

**Standard patterns (skip research-phase):**
- **Phase 1:** Standard ASP.NET Core + EF Core patterns
- **Phase 2:** IMEI tracking well-documented in phone POS domain
- **Phase 3:** Standard POS/Sales transaction patterns

---

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | HIGH | Official Microsoft docs + verified .NET 9 compatibility; Crystal Reports incompatibility confirmed via multiple sources |
| Features | MEDIUM | Market research from Vietnamese POS systems (KiotViet, iBOS, Cellivo); some features inferred from requirements |
| Architecture | MEDIUM-HIGH | Standard layered patterns well-documented; Crystal Proxy architecture less common |
| Pitfalls | MEDIUM-HIGH | IMEI/inventory/concurrency pitfalls from retail domain expertise; Vietnamese e-invoice requirements from official decrees |

**Overall confidence:** MEDIUM-HIGH

### Gaps to Address

- **Crystal Reports Decision:** Existing .rpt files? Migration effort acceptable? Decision required before Phase 5
- **Vietnamese E-Invoice API:** GDT portal integration specifics need verification with actual API documentation
- **IMEI Blacklist Checking:** Carrier database integration not researched — may be external dependency
- **Repair/Service Workflow:** Complex domain (job tickets, technicians, parts) — simplified v1 deferral recommended

---

## Sources

### Primary (HIGH confidence)
- [Microsoft EF Core 9 Documentation](https://learn.microsoft.com/en-us/ef/core/) — Entity Framework Core patterns, query optimization
- [Crystal Reports .NET Core Limitation - Microsoft Q&A](https://learn.microsoft.com/en-us/answers/questions/480438/asp-net-core-crystal-reports-integration) — Official confirmation of incompatibility
- [Vietnam E-Invoicing Decree 70/2025](https://www.vatcalc.com/vietnam/vietnam-e-invoicing-updates-june-2025/) — Regulatory requirements
- [Vietnam E-Invoice Circular 32/2025](https://en.expertis.vn/kb/kb-thue/thong-tu-32-2025-tt-btc) — Technical specifications

### Secondary (MEDIUM confidence)
- [FastReport Open Source](https://fastreports.github.io/FastReport/) — Free .NET Core alternative
- [CrystalReportsRunner GitHub](https://github.com/gerardo-lijs/CrystalReportsRunner) — .NET Core bridge solution
- [iBOS - Top 15+ POS Software in Vietnam](https://ibos.io/top-15-pos-software-in-vietnam/) — Market feature analysis
- [CellSmart POS - IMEI Tracking](https://www.cellsmartpos.com/blog/imei-tracking-inventory-management-software) — Phone retail best practices
- [FluentPOS - Modular POS Architecture](https://github.com/chhinsras/fluentpos) — Reference architecture

### Tertiary (LOW confidence)
- [SumCloud POS - Mobile Store POS Software](https://www.sumcloudpos.com/mobile-store-pos-software.html) — Feature list, needs verification
- [6WResearch - Vietnam POS Software Market](https://www.6wresearch.com/industry-report/vietnam-pos-software-market) — Market projections, broad trends

---
*Research completed: 2026-03-26*
*Ready for roadmap: yes*
